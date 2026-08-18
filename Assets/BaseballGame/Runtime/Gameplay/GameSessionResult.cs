namespace PortfolioBaseball.Gameplay
{
    public static class GameSessionResult
    {
        public static int PlayerScore { get; private set; }
        public static int OpponentScore { get; private set; }
        public static bool GameSceneEntryAuthorized { get; private set; }

        public static void Set(int playerScore, int opponentScore)
        {
            PlayerScore = playerScore;
            OpponentScore = opponentScore;
        }

        public static void AuthorizeGameScene()
        {
            GameSceneEntryAuthorized = true;
        }

        public static void ConsumeGameSceneAuthorization()
        {
            GameSceneEntryAuthorized = false;
        }

        public static void Reset()
        {
            PlayerScore = 0;
            OpponentScore = 0;
            GameSceneEntryAuthorized = false;
        }
    }
}
