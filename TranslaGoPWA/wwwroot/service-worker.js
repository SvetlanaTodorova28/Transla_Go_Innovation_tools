self.importScripts('./service-worker-assets.js');

const cacheNamePrefix = 'offline-cache-';
//voor de app zelf (HTML, CSS, JS)
const cacheName = `${cacheNamePrefix}v1-static`; 
//v1-translations: voor vertalingen en taalverzoeken
const translationCacheName = `${cacheNamePrefix}v1-translations`;

const offlineAssetsInclude = [
    /\.dll$/, /\.pdb$/, /\.wasm/, /\.html$/, /\.js$/, /\.json$/, /\.css$/,
    /\.woff$/, /\.png$/, /\.jpe?g$/, /\.gif$/, /\.ico$/, /\.blat$/, /\.dat$/
];
const offlineAssetsExclude = [/^service-worker\.js$/];

const base = "/";
const baseUrl = new URL(base, self.origin);
const manifestUrlList = self.assetsManifest.assets.map(asset => new URL(asset.url, baseUrl).href);

//install: wanneer SW voor het eerst wordt geïnstalleerd
// activate: bij nieuwe versies
// fetch: wanneer de browser iets ophaalt (interceptie)
self.addEventListener('install', event => event.waitUntil(onInstall()));
self.addEventListener('activate', event => event.waitUntil(onActivate()));
//f the pathname is /api/language/official, it calls handleOfficialLanguagesCache(event). This function is responsible for 
// handling requests related to official languages, potentially serving cached responses.
// If the request method is POST and the pathname is /api/translate/translate-text, it calls handleTranslationCache(event). 
// This function handles translation requests, again potentially serving cached responses.
// For all other requests, it calls onFetch(event), which is a more general fetch handler that likely deals with caching and serving other types of assets.
// This setup allows the service worker to intercept specific API requests and handle them differently based on their URL and method, 
// providing offline capabilities and caching strategies for different types of requests.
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
//Filtering Assets: The code filters the assets listed in self.assetsManifest.assets to determine which should be cached. 
// It includes assets that match any pattern in offlineAssetsInclude and excludes those that match any pattern in offlineAssetsExclude.
// Creating Requests: For each asset that passes the filters, a new Request object is created. This object includes the asset's URL and 
// an integrity hash for security, with the cache mode set to 'no-cache' to ensure the latest version is fetched.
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
//onFetch behandelt alleen GET en probeert cache → anders netwerk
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
    //controleren if de cache al is geladen en offline  
    if (cached && !navigator.onLine) {
        console.info("✅ Serving cached official languages.");
        return cached;
    }

    try {
        // Ophalen van de vertalingen uit een externe API   
        //clone the request to can use is later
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
    //Open de cache die speciaal bedoeld is voor vertalingen (zoals "offline-cache-v1-translations").
    // Als die nog niet bestaat, maakt de browser die automatisch aan. 
    const cache = await caches.open(translationCacheName);

    try {
        //Omdat je een POST request niet opnieuw kunt lezen, wordt hij gekopieerd met .clone()
        const requestClone = event.request.clone();
        const body = await requestClone.json();

        //Bij een GET request is de URL uniek => kan direct gebruikt worden als cache key.
        //Bij een POST request is de URL ook uniek => Maar de body (met tekst en doeltaal) verschilt telkens!
        //Probleem: de cache ziet het als dezelfde request (zelfde URL), ook al is de inhoud anders.
        //Unieke key is nodig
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
