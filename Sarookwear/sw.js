const CACHE_NAME = "version";

const urlsToCache = ["/"];

self.addEventListener('install', (e) => {
    e.waitUntil(
        caches.open(CACHE_NAME).then((cache) => {
            return cache.addAll(urlsToCache);
        })
    )
});

self.addEventListener('fetch', function (e) {
    e.respondWith(
        fetch(e.request).then(function (response) {
            return caches.open(CACHE_NAME).then(function (cache) {
                cache.put(e.request, response.clone());
                return response;
            });
        }).catch(function () {
            // Check if the app is installed
            if (!navigator.standalone) {
                // Show a notification to install the app
                self.registration.showNotification('Install the app', {
                    body: 'To use this app, please install it on your device.',
                });
            }
            return caches.match(e.request);
        })
    );
});

self.addEventListener('notificationclick', function (e) {
    // Handle notification click event
    e.notification.close();
});