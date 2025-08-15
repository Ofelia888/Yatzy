namespace Yatzy
{
    internal class Program
    {
        // Initializes Objects
        static void Main(string[] args)
        {
            List<ScoreCard> playerCards = new List<ScoreCard>();
            playerCards.Add(new ScoreCard("Emma"));
            playerCards.Add(new ScoreCard("Bobby"));

            DiceRoller diceRoller = new DiceRoller();

            TurnManager turnManager = new TurnManager(playerCards, diceRoller);
            turnManager.RunGame();
        }
    }
}
