namespace FlappyBird
{
    public class GameState
    {
        public int Score { get; set; }
        public int PipeSpeed { get; set; } = 6;
        public bool IsGameOver { get; set; }
        public bool IsRunning { get; set; }

        public void Reset()
        {
            Score = 0;
            PipeSpeed = 6;
            IsGameOver = false;
            IsRunning = true;
        }
    }
}