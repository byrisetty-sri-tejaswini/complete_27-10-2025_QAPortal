// import {
//   useGetVapidPublicKeyQuery,
//   useSubscribeToPushMutation,
//   useUnsubscribeFromPushMutation,
//   useGetNotificationPreferenceQuery,
// } from '../../services/api';
// import { useAppSelector } from '../../hooks/redux';

// export const NotificationToggle = () => {
//   const { isAuthenticated, user } = useAppSelector((state) => state.auth);

//   const { data: vapidData,  } = useGetVapidPublicKeyQuery(undefined, {
//   skip: !isAuthenticated,
// });
//   const [subscribe] = useSubscribeToPushMutation();
//   const [unsubscribe] = useUnsubscribeFromPushMutation();
//   const { data : prefData, refetch } = useGetNotificationPreferenceQuery(undefined, {
//     skip: !isAuthenticated,
//   });

//   const urlBase64ToUint8Array = (base64: string): ArrayBuffer => {
//     const padding = '='.repeat((4 - (base64.length % 4)) % 4);
//     const b64 = (base64 + padding).replace(/-/g, '+').replace(/_/g, '/');
//     const rawData = atob(b64);
//     const outputArray = new Uint8Array(rawData.length);
//     for (let i = 0; i < rawData.length; ++i) {
//       outputArray[i] = rawData.charCodeAt(i);
//     }
//     return outputArray.buffer;
//   };

//   const handleToggle = async () => {
//     if (!isAuthenticated || !user?.id || !prefData) return;

//     if (prefData.notificationsEnabled) {
//       // Unsubscribe
//       const reg = await navigator.serviceWorker.getRegistration();
//       const sub = await reg?.pushManager.getSubscription();
//       if (sub) {
//         await unsubscribe({ endpoint: sub.endpoint });
//         await sub.unsubscribe();
//       }
//     } else {
//       // Subscribe
//       const permission = await Notification.requestPermission();
//       if (permission !== 'granted') return;

//       const reg = await navigator.serviceWorker.getRegistration();
//       if (!reg || !vapidData?.publicKey) return;

//       const subscription = await reg.pushManager.subscribe({
//         userVisibleOnly: true,
//         applicationServerKey: urlBase64ToUint8Array(vapidData.publicKey),
//       });

//       await subscribe(subscription.toJSON());
//     }
//     refetch();
//   };

//   if (!isAuthenticated || !prefData) return null;

//   return (
//     <div className="notification-toggle">
//       <input
//         type="checkbox"
//         id="push-notifications"
//         checked={prefData.notificationsEnabled}
//         onChange={handleToggle}
//       />
//       <label htmlFor="push-notifications">
//         Enable push notifications
//       </label>
//     </div>
//   );
// };