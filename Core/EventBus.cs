using System;
using System.Collections.Generic;

namespace NetworkPractice
{
    public static class EventBus
    {
        // A dictionary that maps an Event Type (e.g., typeof(FootstepEvent)) 
        // to a specific list of subscribers listening to that type.
        private static readonly Dictionary<Type, object> _subscribers = new();

        // Subscribe a system/service to listen for a specific struct event type.
        public static void Subscribe<T>(IEventListener<T> listener) where T : struct
        {
            Type eventType = typeof(T);

            if (!_subscribers.ContainsKey(eventType))
            {
                _subscribers[eventType] = new List<IEventListener<T>>();
            }

            var list = (List<IEventListener<T>>)_subscribers[eventType];
            if (!list.Contains(listener))
            {
                list.Add(listener);
            }
        }

        /// <summary>
        /// Unsubscribe a system/service to prevent memory leaks when an object is destroyed.
        /// </summary>
        public static void Unsubscribe<T>(IEventListener<T> listener) where T : struct
        {
            Type eventType = typeof(T);

            if (_subscribers.ContainsKey(eventType))
            {
                var list = (List<IEventListener<T>>)_subscribers[eventType];
                list.Remove(listener);
            }
        }

        /// <summary>
        /// Broadcast a single event struct to every system listening for it.
        ///                 Subscribers should only unsubscribe themselves during the callback.

        /// </summary>
        public static void Publish<T>(T eventData) where T : struct
        {
            Type eventType = typeof(T);

            if (_subscribers.TryGetValue(eventType, out var subscriberList))
            {
                var list = (List<IEventListener<T>>)subscriberList;

                // Loop backwards so if a subscriber unsubs during the callback, it won't crash
                // Subscribers should only unsubscribe themselves during the callback.
                for (int i = list.Count - 1; i >= 0; i--)
                {
                    list[i].OnEvent(eventData);
                }
            }
        }
    }
}