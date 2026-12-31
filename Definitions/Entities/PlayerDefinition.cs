namespace NetworkPractice
{
    public class PlayerDefinition : ControllableDefinition
    {
        public override EntityType Type => EntityType.Player;

        public PlayerDefinition()
        {
            WidthInTiles = 1;
            HeightInTiles = 2;
            BaseMaxHealth = 100;
            MoveSpeed = 150f;
            JumpForce = -400f;
        }
    }
}