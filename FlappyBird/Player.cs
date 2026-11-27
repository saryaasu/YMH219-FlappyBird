namespace FlappyBird
{
    public class Player
    {
        public float VelocityY { get; set; }
        public float Gravity { get; set; } = 0.8f;
        public float JumpStrength { get; set; } = -10f;

        public void Jump()
        {
            VelocityY = JumpStrength;
        }

        public void Update()
        {
            VelocityY += Gravity;
        }

        public void Reset()
        {
            VelocityY = 0;
        }
    }
}