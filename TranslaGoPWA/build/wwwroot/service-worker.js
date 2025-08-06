self.importScripts('./service-worker-assets.js');

// 🔒 Gebruik een vaste cache voor vertalingen en assets (handig voor testen)
const cacheNamePrefix = 'offline-cache-';
const cacheName = `${cacheNamePrefix}v1-static`; // ← vaste naam
const translationCacheName = `${cacheNamePrefix}v1-translations`;

const offlineAssetsInclude = [
    /\.dll$/, /\.pdb$/, /\.wasm/, /\.html$/, /\.js$/, /\.json$/, /\.css$/,
    /\.woff$/, /\.png$/, /\.jpe?g$/, /\.gif$/, /\.ico$/, /\.blat$/, /\.dat$/
];
const offlineAssetsExclude = [/^service-worker\.js$/];

const base = "/";
const baseUrl = new URL(base, self.origin);
const manifestUrlList = self.assetsManifest.assets.map(asset => new URL(asset.url, baseUrl).href);

self.addEventListener('install', event => event.waitUntil(onInstall()));
self.addEventListener('activate', event => event.waitUntil(onActivate()));
self.addEventListener('fetch', event => {
    const { request } = event;
    const url = new URL(request.url);

    console.info("📡 Fetch intercepted:", url.pathname);

    if (url.pathname === '/api/language/official') {
        event.respondWith(handleOfficialLanguagesCache(event));
    } else if (request.method === 'POST' && url.pathname === '/api/translate/translate-text') {
        event.respondWith(handleTranslationCache(event));
    } else {
        event.respondWith(onFetch(event));
    }
});

async function onInstall() {
    console.info('⚙️ Service worker: Install');
    self.skipWaiting();

    const assetsToCache = self.assetsManifest.assets
        .filter(asset => offlineAssetsInclude.some(pattern => pattern.test(asset.url)))
        .filter(asset => !offlineAssetsExclude.some(pattern => pattern.test(asset.url)))
        .map(asset => new Request(asset.url, { integrity: asset.hash, cache: 'no-cache' }));

    const cache = await caches.open(cacheName);
    await cache.addAll(assetsToCache);
}

async function onActivate() {
    console.info('🔄 Service worker: Activate');
    // ❌ Geen oude caches verwijderen om vertalingen te behouden
    self.clients.claim();
}

async function onFetch(event) {
    try {
        if (event.request.method === 'GET') {
            const isNavigation = event.request.mode === 'navigate';
            const isNotInManifest = !manifestUrlList.includes(event.request.url);
            const requestToServe = isNavigation && isNotInManifest ? 'index.html' : event.request;

            const cache = await caches.open(cacheName);
            const cachedResponse = await cache.match(requestToServe);

            if (cachedResponse) {
                console.info(`📦 Served from cache: ${event.request.url}`);
                return cachedResponse;
            }
        }

        return await fetch(event.request);
    } catch (error) {
        console.error('❌ Fetch failed in service worker:', error);
        return new Response("Offline and not cached", { status: 503 });
    }
}

async function handleOfficialLanguagesCache(event) {
    const cache = await caches.open(translationCacheName);
    console.info("🛰️ Intercepting official language request:", event.request.url);

    const cached = await cache.match(event.request);
    if (cached && !navigator.onLine) {
        console.info("✅ Serving cached official languages.");
        return cached;
    }

    try {
        const response = await fetch(event.request.clone());

        // ✅ Alleen JSON-responses cacheen, geen fallback HTML (zoals index.html)
        const contentType = response.headers.get("content-type") || "";
        const isJson = contentType.includes("application/json");

        if (response.ok && isJson) {
            await cache.put(event.request, response.clone());
            console.info("💾 Cached official languages:", event.request.url);
        } else {
            console.warn("⚠️ Ontvangen geen geldige JSON → Niet gecachet:", event.request.url);
        }

        return response;
    } catch (error) {
        console.error("❌ Language caching failed:", error);

        // Fallback voor offline: geef lege JSON-lijst terug
        return new Response("[]", {
            status: 200,
            headers: { "Content-Type": "application/json" }
        });
    }
}

async function handleTranslationCache(event) {
    const cache = await caches.open(translationCacheName);

    try {
        const requestClone = event.request.clone();
        const body = await requestClone.json();

        // Gebruik virtuele key voor opslag
        const cacheKey = new Request(`/offline/translate?text=${encodeURIComponent(body.OriginalText)}&to=${encodeURIComponent(body.ToLanguageCode)}`);

        const cached = await cache.match(cacheKey);
        if (cached && !navigator.onLine) {
            console.info("✅ Serving cached translation (offline):", cacheKey.url);
            return cached;
        }

        const networkResponse = await fetch(event.request.clone());

        // ✅ Alleen geldige JSON-responses cacheen
        const contentType = networkResponse.headers.get("content-type") || "";
        const isJson = contentType.includes("application/json");

        if (networkResponse.ok && isJson) {
            await cache.put(cacheKey, networkResponse.clone());
            console.info("💾 Cached translation:", cacheKey.url);
        } else {
            console.warn("⚠️ Geen geldige JSON response → Niet gecachet:", cacheKey.url);
        }

        return networkResponse;
    } catch (error) {
        console.error("❌ Translation caching failed:", error);

        // Fallback response voor offline: toon iets nuttigs
        return new Response(JSON.stringify({
            translatedText: "[OFFLINE: No cached translation]"
        }), {
            status: 200,
            headers: { "Content-Type": "application/json" }
        });
    }
}
/* Manifest version: +CrPvNf7 */
