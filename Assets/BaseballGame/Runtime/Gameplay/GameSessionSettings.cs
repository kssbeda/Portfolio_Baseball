namespace PortfolioBaseball.Gameplay
{
    public static class GameSessionSettings
    {
        public static int SelectedInnings { get; private set; } = 3;

        public static void SetInnings(int innings)
        {
            SelectedInnings = innings switch
            {
                1 => 1,
                3 => 3,
                6 => 6,
                9 => 9,
                _ => 3
            };
        }

        public static void Reset()
        {
            SelectedInnings = 3;
        }
    }
}
