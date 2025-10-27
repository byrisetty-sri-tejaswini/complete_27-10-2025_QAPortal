// src/services/notificationService.ts
const urlBase64ToUint8Array = (base64: string): ArrayBuffer => {
  const padding = '='.repeat((4 - (base64.length % 4)) % 4);
  const b64 = (base64 + padding).replace(/-/g, '+').replace(/_/g, '/');
  const rawData = atob(b64);
  const outputArray = new Uint8Array(rawData.length);
  for (let i = 0; i < rawData.length; ++i) {
    outputArray[i] = rawData.charCodeAt(i);
  }
  return outputArray.buffer;
};

export const requestAndSetupPushNotifications = async () => {
  try {
    // Check if supported
    if (!('serviceWorker' in navigator) || !('PushManager' in window)) {
      console.warn('Push notifications not supported');
      return false;
    }

    // Check if already decided
    if (Notification.permission === 'denied') {
      console.log('User denied notification permission');
      return false;
    }

    if (Notification.permission === 'granted') {
      // Already granted, just setup
      return await setupPushSubscription();
    }

    // Permission is 'default' - ask user with native browser prompt
    console.log('Requesting notification permission...');
    const permission = await Notification.requestPermission();
    
    if (permission === 'granted') {
      console.log('User granted notification permission');
      return await setupPushSubscription();
    } else {
      console.log('User denied notification permission');
      return false;
    }
  } catch (err) {
    console.error('Error requesting notification permission:', err);
    return false;
  }
};

const setupPushSubscription = async () => {
  try {
    // Get VAPID public key
    const vapidRes = await fetch('http://localhost:5085/api/notification/vapid-public-key');
    if (!vapidRes.ok) {
      throw new Error('Failed to get VAPID key');
    }
    const { publicKey } = await vapidRes.json();

    // Get or register service worker
    let registration = await navigator.serviceWorker.getRegistration();
    
    if (!registration) {
      registration = await navigator.serviceWorker.register('/sw.js');
      await navigator.serviceWorker.ready;
    }

    // Check if already subscribed
    const existingSubscription = await registration.pushManager.getSubscription();
    if (existingSubscription) {
      await sendSubscriptionToBackend(existingSubscription);
      return true;
    }

    // Subscribe to push
    const subscription = await registration.pushManager.subscribe({
      userVisibleOnly: true,
      applicationServerKey: urlBase64ToUint8Array(publicKey),
    });

    // Send subscription to backend
    await sendSubscriptionToBackend(subscription);

    console.log(' Successfully subscribed to push notifications');
    return true;
  } catch (err) {
    console.error(' Push subscription setup failed:', err);
    return false;
  }
};

const sendSubscriptionToBackend = async (subscription: PushSubscription) => {
  const token = localStorage.getItem('token');
  const response = await fetch('http://localhost:5085/api/notification/subscribe', {
    method: 'POST',
    headers: {
      'Content-Type': 'application/json',
      'Authorization': `Bearer ${token}`,
    },
    body: JSON.stringify(subscription.toJSON()),
  });

  if (!response.ok) {
    throw new Error('Failed to save subscription to backend');
  }
};

export const unsubscribeFromPush = async () => {
  try {
    const registration = await navigator.serviceWorker.getRegistration();
    if (!registration) return;

    const subscription = await registration.pushManager.getSubscription();
    if (subscription) {
      await subscription.unsubscribe();
      
      // Tell backend
      const token = localStorage.getItem('token');
      await fetch('http://localhost:5085/api/notification/unsubscribe', {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
          'Authorization': `Bearer ${token}`,
        },
      });
    }

    console.log('Unsubscribed from push notifications');
  } catch (err) {
    console.error('Unsubscribe failed:', err);
  }
};