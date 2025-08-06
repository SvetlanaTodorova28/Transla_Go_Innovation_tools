// Caution! Be sure you understand the caveats before publishing an application with
// offline support. See https://aka.ms/blazor-offline-considerations

self.importScripts('./service-worker-assets.js');

self.addEventListener('install', event => event.waitUntil(onInstall(event)));
self.addEventListener('activate', event => event.waitUntil(onActivate(event)));
self.addEventListener('fetch', event => {
    if (
        event.request.method === 'POST' &&
        event.request.url.includes('/api/translate/translate-text')
    ) {
        event.respondWith(handleTranslationCache(event));
    } else {
        event.respondWith(onFetch(event));
    }
});

const cacheNamePrefix = 'offline-cache-';
const cacheName = `${cacheNamePrefix}${self.assetsManifest.version}`;
const offlineAssetsInclude = [ /\.dll$/, /\.pdb$/, /\.wasm/, /\.html$/, /\.js$/, /\.json$/, /\.css$/, /\.woff$/, /\.png$/, /\.jpe?g$/, /\.gif$/, /\.ico$/, /\.blat$/, /\.dat$/ ];
const offlineAssetsExclude = [ /^service-worker\.js$/ ];

const base = "/";
const baseUrl = new URL(base, self.origin);
const manifestUrlList = self.assetsManifest.assets.map(asset => new URL(asset.url, baseUrl).href);

async function onInstall(event) {
    console.info('Service worker: Install');

    const assetsRequests = self.assetsManifest.assets
        .filter(asset => offlineAssetsInclude.some(pattern => pattern.test(asset.url)))
        .filter(asset => !offlineAssetsExclude.some(pattern => pattern.test(asset.url)))
        .map(asset => new Request(asset.url, { integrity: asset.hash, cache: 'no-cache' }));

    const cache = await caches.open(cacheName);
    await cache.addAll(assetsRequests);
}

async function onActivate(event) {
    console.info('Service worker: Activate');

    const cacheKeys = await caches.keys();
    await Promise.all(
        cacheKeys
            .filter(key => key.startsWith(cacheNamePrefix) && key !== cacheName)
            .map(key => caches.delete(key))
    );
}

async function onFetch(event) {
    let cachedResponse = null;

    if (event.request.method === 'GET') {
        const shouldServeIndexHtml = event.request.mode === 'navigate'
            && !manifestUrlList.some(url => url === event.request.url);

        const request = shouldServeIndexHtml ? 'index.html' : event.request;
        const cache = await caches.open(cacheName);
        cachedResponse = await cache.match(request);
    }

    return cachedResponse || fetch(event.request);
}

// Custom caching logic for POST translations
async function handleTranslationCache(event) {
    try {
        console.info("📥 Intercepting POST request:", event.request.url);

        // Clone the request to safely read the body
        const clonedRequest = event.request.clone();
        const requestBody = await clonedRequest.json();

        console.info("🧾 Request body:", requestBody);

        // Construct a unique string key for this translation
        const cacheKey = `${event.request.url}?text=${encodeURIComponent(requestBody.OriginalText)}&to=${requestBody.ToLanguageCode}`;
        console.info("🔑 Generated cache key:", cacheKey);

        // Open the cache
        const cache = await caches.open(cacheName);
        const cachedResponse = await cache.match(cacheKey);

        if (cachedResponse) {
            console.info("✅ Serving cached translation:", cacheKey);
            return cachedResponse;
        }

        // Fetch from network if not in cache
        console.info("🌐 Fetching from network...");
        const networkResponse = await fetch(event.request.clone());

        if (networkResponse.ok) {
            await cache.put(cacheKey, networkResponse.clone());
            console.info("💾 Cached new translation:", cacheKey);
        }

        return networkResponse;
    } catch (error) {
        console.error('❌ Translation caching failed:', error);
        return fetch(event.request);
    }
}

