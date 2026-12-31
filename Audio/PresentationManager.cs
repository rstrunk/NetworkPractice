namespace NetworkPractice
{
    public class PresentationManager
    {
        private FootstepTracker? _footstepTracker;


        public void EnterWorld(WorldState state, WorldGrid grid)
        {
            _footstepTracker = new FootstepTracker(state, grid);
        }

        public void Update(WorldState state)
        {
            _footstepTracker?.Update(state);
        }
    }
}