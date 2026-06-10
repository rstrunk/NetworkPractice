namespace NetworkPractice
{
    // Implement this interface on any service or system that needs to listen to a specific event type.
    public interface IEventListener<T> where T : struct
    {
        void OnEvent(T eventData);
    }
}