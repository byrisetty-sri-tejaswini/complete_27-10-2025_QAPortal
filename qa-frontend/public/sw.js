self.addEventListener('push', (event) => {
  if (!event.data) return;
  const data = event.data.json();
  const title = data.title || 'Q&A Portal';
  const options = {
    body: data.body || '',
    icon: data.icon || 'https://thumbs.dreamstime.com/b/initial-letter-qa-logotype-company-name-orange-magenta-color-circle-swoosh-design-vector-logo-business-identity-203983981.jpg',
    badge: '/favicon.ico',
    data: { url: data.url || '/login' },
  };
  event.waitUntil(self.registration.showNotification(title, options));
});

self.addEventListener('notificationclick', (event) => {
  event.notification.close();
  const url = event.notification.data?.url || '/login';
  event.waitUntil(
    clients.matchAll({ type: 'window', includeUncontrolled: true })
      .then(clientList => {
        const existing = clientList.find(c => c.url === url && 'focus' in c);
        return existing ? existing.focus() : clients.openWindow(url);
      })
  );
});