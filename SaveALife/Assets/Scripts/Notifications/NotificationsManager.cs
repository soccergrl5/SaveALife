using System;
using Unity.Notifications.Android;
using UnityEngine;

namespace SafeALife.Notifications
{
    public class NotificationsManager : MonoBehaviour
    {
        public static NotificationsManager Instance { get; private set; }

        private AndroidNotificationChannel channel;
        
        private void Awake()
        {
            Instance = this;
            
            DontDestroyOnLoad(gameObject);
        }

        private void Start()
        {
            channel = new AndroidNotificationChannel()
            {
                Id = "channel_id",
                Name = "Default Channel",
                Importance = Importance.Default,
                Description = "Generic notifications",
            };
            AndroidNotificationCenter.RegisterNotificationChannel(channel);
        }

        public int AddNotification(string theme, int level, DateTime time)
        {
            var notification = new AndroidNotification();
            notification.Title = "Refresh your Memory on " + theme + "!";
            notification.Text = level == 1 ? "You haven't done the Quiz in a Month!" : "You haven't done the Quiz in a Year!";
            notification.FireTime = time;

            int id = AndroidNotificationCenter.SendNotification(notification, "channel_id");

            return id;
        }

        public void CancelNotification(int id)
        {
            AndroidNotificationCenter.CancelNotification(id);
        }
    }
}