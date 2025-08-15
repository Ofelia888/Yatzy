using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Yatzy
{
    public class TurnManager
    {
        private List<ScoreCard> PlayerCards;
        private DiceRoller DiceRoller { get; set; }

        public TurnManager(List<ScoreCard> playerCards, DiceRoller dice)
        {
            PlayerCards = playerCards;
            DiceRoller = dice;
        }

        // Game Flow
        public void RunGame()
        {
            while (GameOver() == false)
            {
                foreach (ScoreCard playerCard in PlayerCards)
                {
                    while (true)
                    {
                        if (InitialAction(playerCard))
                        {
                            NextAction(playerCard);
                            break;
                        }
                    }
                }
            }

            DetermineVictory();
        }

        #region Game Events
        private bool InitialAction(ScoreCard playerCard)
        {
            string playerInput = string.Empty;

            // 1st action
            Console.WriteLine($"\n{playerCard.Player}'s turn\nPress [1] to roll dice...");

            playerInput = Console.ReadLine();

            if (playerInput == "1")
            {
                DiceRoller.Roll(5);
            }
            else
            {
                return false;
            }

            Console.WriteLine();
            foreach (int roll in DiceRoller.RollSet)
            {
                Console.Write($"{roll} ");
            }

            return true;
        }
        private void NextAction(ScoreCard playerCard)
        {
            string playerInput = string.Empty;
            int counter = 0;
            while (counter < 2)
            {
                // 2nd action
                Console.WriteLine();
                Console.WriteLine($"\n[1] Reroll Dice\n[2] End Turn");

                playerInput = Console.ReadLine();
                if (playerInput == "1")
                {
                    RerollSelector();
                    counter++;
                }
                else if (playerInput == "2")
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid input");
                    NextAction(playerCard);
                }
            }

            CategorySelector(playerCard);
        }
        private void RerollSelector()
        {
            Console.WriteLine("\nSelect the dice you would like to keep?");

            while (true)
            {
                Console.WriteLine();
                for (int i = 0; i < DiceRoller.RollSet.Count; i++)
                {
                    Console.WriteLine($"[{i + 1}]\t{DiceRoller.RollSet[i]}");
                }
                Console.WriteLine("[0]\tDone");

                string playerInput = Console.ReadLine();

                if (int.TryParse(playerInput, out int input) && input > 0 && input <= 5)
                {
                    DiceRoller.AddToKeepers(DiceRoller.RollSet[input - 1]);
                }
                else if (input == 0)
                {
                    DiceRoller.Reroll();
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid Input");
                    break;
                }
            }

            Console.WriteLine();
            foreach (int roll in DiceRoller.RollSet)
            {
                Console.Write($"{roll} ");
            }
        }
        private void CategorySelector(ScoreCard playerCard)
        {
            string playerInput = string.Empty;

            Console.WriteLine();
            Console.WriteLine("\nChoose a category...");
            for (int i = 0; i < playerCard.Categories.Count; i++)
            {
                Console.WriteLine($"[{i + 1}]\t{playerCard.Categories[i]}");
            }

            playerInput = Console.ReadLine();

            foreach (string category in playerCard.Categories)
            {
                int categoryIndex = playerCard.Categories.IndexOf(category) + 1;

                if (playerInput == categoryIndex.ToString())
                {
                    int score = playerCard.DetermineScore(category, DiceRoller);

                    if (score != -1)
                    {
                        playerCard.ScoreManager[category] = score;
                        playerCard.Categories.Remove(category);
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Error3");
                    }
                    
                }
            }
            Console.WriteLine();
            foreach ((string key, int value) in playerCard.ScoreManager)
            {
                Console.WriteLine($"{key}\t:\t{value}");
            }
        }
        private bool GameOver()
        {
            foreach (ScoreCard playerCard in PlayerCards)
            {
                if (playerCard.Categories.Count > 0)
                {
                    return false;
                }
            }

            return true;
        }
        private void DetermineVictory()
        {
            Dictionary<int, string> totals = new Dictionary<int, string>();
            int highest;

            foreach (ScoreCard playerCard in PlayerCards)
            {
                totals.Add(playerCard.ScoreManager.Values.Sum(), playerCard.Player);
            }

            highest = totals.Keys.Max();
            Console.WriteLine($"{totals[highest]} wins with {highest} points!");
        }
        #endregion
    }
}
