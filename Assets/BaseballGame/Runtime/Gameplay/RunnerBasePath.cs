namespace PortfolioBaseball.Gameplay
{
    /// <summary>
    /// Explicit clockwise baseball base path.
    /// Avoids arithmetic mappings that can accidentally skip bases.
    /// </summary>
    public static class RunnerBasePath
    {
        public static BaseId Next(
            BaseId current)
        {
            return current switch
            {
                BaseId.Home => BaseId.First,
                BaseId.First => BaseId.Second,
                BaseId.Second => BaseId.Third,
                BaseId.Third => BaseId.Home,
                _ => BaseId.Home
            };
        }

        public static bool IsLegalSingleStep(
            BaseId from,
            BaseId to)
        {
            return Next(from) == to;
        }
    }
}
