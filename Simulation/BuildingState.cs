namespace NetworkPractice
{
    public class BuildingState : FeatureState, IDamageable
    {
        public int Bricks;

        public void TakeDamage(int damage)
        {
            Bricks -= damage;
            if (Bricks <= 0)
            {
                //todo: destruction logic
            }
        }
    }
}