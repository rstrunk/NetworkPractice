using System.Collections.Concurrent;

namespace NetworkPractice
{
    /// <summary>
    /// A globally accessible, thread-safe message broker that acts as the audio "mailbox."
    /// Disconnected subsystems drop requests here, and the AudioManager processes them.
    /// </summary>
    public static class AudioService
    {
        // The internal storage queue. ConcurrentQueue ensures thread safety
        // without needing to manually write complex lock() blocks.
        private static readonly ConcurrentQueue<AudioEvent> _eventQueue = new ConcurrentQueue<AudioEvent>();

        /// <summary>
        /// Posts an audio event into the queue.
        /// This is the primary method called by physics, network, and simulation subsystems.
        /// </summary>
        /// <param name="audioEvent">The immutable audio request payload.</param>
        public static void Post(AudioEvent audioEvent)
        {
            _eventQueue.Enqueue(audioEvent);
        }

        /// <summary>
        /// Attempts to pull an audio event out of the queue.
        /// This should be called ONLY by the top-level AudioManager during its frame update phase.
        /// </summary>
        /// <param name="audioEvent">The event pulled from the front of the queue, if successful.</param>
        /// <returns>True if an event was successfully retrieved; otherwise, false.</returns>
        public static bool TryDequeue(out AudioEvent audioEvent)
        {
            return _eventQueue.TryDequeue(out audioEvent);
        }

        /// <summary>
        /// Completely empties the queue.
        /// Useful for cleaning house during scene transitions or server room resets.
        /// </summary>
public static void Clear()
{
    _eventQueue.Clear();
}
    }
}
