namespace AeroHockey.Bat
{
    public class BatsHandlerFactory
    {
        public IBatsHandler SetBatsHandler(GameType gameType)
        {
            return gameType switch
            {
                GameType.PvP => new PvPBatHandler(),
                GameType.PvE => new PvEBatHandler(),

                _ => throw new System.ArgumentException($"Unsupported game type: {gameType}")
            };
        }
    }
}
