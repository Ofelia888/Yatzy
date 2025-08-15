using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Yatzy
{
    public class ScoreCard
    {
        public List<string> Categories =
        [
            "1s",
            "2s",
            "3s",
            "4s",
            "5s",
            "6s",
            "Bonus",
            "1 pair",
            "2 pairs",
            "3 of a kind",
            "4 of a kind",
            "Small straight",
            "Big straight",
            "House",
            "Chance",
            "Yatzy"
        ];

        public Dictionary<string, int> ScoreManager { get; set; }
        public string Player { get; set; }

        public ScoreCard(string player)
        {
            Player = player;
            ScoreManager = new Dictionary<string, int>()
            {
                { "1s", 0 },
                { "2s", 0 },
                { "3s", 0 },
                { "4s", 0 },
                { "5s", 0 },
                { "6s", 0 },
                { "Bonus", 0 },
                { "1 pair", 0 },
                { "2 pairs", 0 },
                { "3 of a kind", 0 },
                { "4 of a kind", 0 },
                { "Small straight", 0 },
                { "Big straight", 0 },
                { "House", 0 },
                { "Chance", 0 },
                { "Yatzy", 0 }
            };
        }
        private bool GainBonus()
        {
            int sum = 0;
            try
            {
                for (int i = 0; i < 6; i++)
                {
                    sum += ScoreManager[Categories[i]];
                }
            }
            catch (Exception)
            {
                return false;
            }
            
            if (sum >= 63)
            {
                return true;
            }
            return false;
        }

        public int DetermineScore(string category, DiceRoller dice)
        {
            int score = 0;

            switch (category)
            {
                case "1s":
                    foreach (int die in dice.RollSet)
                    {
                        if (die == 1)
                        {
                            score++;
                        }
                    }
                    return score;
                case "2s":
                    foreach (int die in dice.RollSet)
                    {
                        if (die == 2)
                        {
                            score += 2;
                        }
                    }
                    return score;
                case "3s":
                    foreach (int die in dice.RollSet)
                    {
                        if (die == 3)
                        {
                            score += 3;
                        }
                    }
                    return score;
                case "4s":
                    foreach (int die in dice.RollSet)
                    {
                        if (die == 4)
                        {
                            score += 4;
                        }
                    }
                    return score;
                case "5s":
                    foreach (int die in dice.RollSet)
                    {
                        if (die == 5)
                        {
                            score += 5;
                        }
                    }
                    return score;
                case "6s":
                    foreach (int die in dice.RollSet)
                    {
                        if (die == 6)
                        {
                            score += 6;
                        }
                    }
                    return score;
                case "Bonus":
                    if (GainBonus())
                    {
                        return 50;
                    }
                    return -1;
                case "1 pair":
                    for (int i = 0; i < dice.RollSet.Count; i++)
                    {
                        for (int j = i + 1; j < dice.RollSet.Count; j++)
                        {
                            if (dice.RollSet[i] == dice.RollSet[j])
                            {
                                score += dice.RollSet[i] * 2;
                                return score;
                            }
                        }
                    }
                    return score;
                case "2 pairs":
                    int pair1 = 0;
                    for (int i = 0; i < dice.RollSet.Count; i++)
                    {
                        for (int j = i + 1; j < dice.RollSet.Count; j++)
                        {
                            if (pair1 == 0 && dice.RollSet[i] == dice.RollSet[j])
                            {
                                pair1 = dice.RollSet[i];
                                break;
                            }
                        }
                        for (int k = i + 1; k < dice.RollSet.Count; k++)
                        {
                            if (dice.RollSet[i] == dice.RollSet[k] && dice.RollSet[k] != pair1)
                            {
                                score = pair1 * 2 + dice.RollSet[k] * 2;
                                return score;
                            }
                        }
                    }
                    return score;
                case "3 of a kind":
                    for (int i = 0; i < dice.RollSet.Count; i++)
                    {
                        for (int j = i + 1; j < dice.RollSet.Count; j++)
                        {
                            for (int k = j + 1; k < dice.RollSet.Count; k++)
                            {
                                if (dice.RollSet[i] == dice.RollSet[j] && dice.RollSet[j] == dice.RollSet[k])
                                {
                                    score = dice.RollSet[i] * 3;
                                    return score;
                                }
                            }
                        }
                    }
                    return score;
                case "4 of a kind":
                    for (int i = 0; i < dice.RollSet.Count; i++)
                    {
                        for (int j = i + 1; j < dice.RollSet.Count; j++)
                        {
                            for (int k = j + 1; k < dice.RollSet.Count; k++)
                            {
                                for (int l = k + 1; l < dice.RollSet.Count; l++)
                                {
                                    if (dice.RollSet[i] == dice.RollSet[j] && dice.RollSet[j] == dice.RollSet[k] && dice.RollSet[k] == dice.RollSet[l])
                                    {
                                        score = dice.RollSet[i] * 4;
                                        return score;
                                    }
                                }
                            }
                        }
                    }
                    return score;
                case "Small straight":
                    dice.RollSet.Sort();
                    for (int i = 0; i < dice.RollSet.Count; i++)
                    {
                        for (int j = i + 1; j < dice.RollSet.Count; j++)
                        {
                            if (dice.RollSet[j] == dice.RollSet[i] + 1)
                            {
                                for (int k = j + 1; k < dice.RollSet.Count; k++)
                                {
                                    if (dice.RollSet[k] == dice.RollSet[i] + 2)
                                    {
                                        for (int l = k + 1; l < dice.RollSet.Count; l++)
                                        {
                                            if (dice.RollSet[l] == dice.RollSet[i] + 3)
                                            {
                                                score = 30;
                                                return score;
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                    return score;
                case "Big straight":
                    dice.RollSet.Sort();
                    for (int i = 0; i < dice.RollSet.Count; i++)
                    {
                        for (int j = i + 1; j < dice.RollSet.Count; j++)
                        {
                            if (dice.RollSet[j] == dice.RollSet[i] + 1)
                            {
                                for (int k = j + 1; k < dice.RollSet.Count; k++)
                                {
                                    if (dice.RollSet[k] == dice.RollSet[i] + 2)
                                    {
                                        for (int l = k + 1; l < dice.RollSet.Count; l++)
                                        {
                                            if (dice.RollSet[l] == dice.RollSet[i] + 3)
                                            {
                                                for (int m = l + 1; m < dice.RollSet.Count; m++)
                                                {
                                                    if (dice.RollSet[m] == dice.RollSet[i] + 4)
                                                    {
                                                        score = 40;
                                                        return score;
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                    return score;
                case "House":
                    int three = 0;
                    int two = 0;
                    for (int i = 0; i < dice.RollSet.Count; i++)
                    {
                        for (int j = i + 1; j < dice.RollSet.Count; j++)
                        {
                            for (int k = j + 1; k < dice.RollSet.Count; k++)
                            {
                                if (three == 0 && dice.RollSet[i] == dice.RollSet[j] && dice.RollSet[j] == dice.RollSet[k])
                                {
                                    three = dice.RollSet[i];
                                    break;
                                }
                            }

                            if (two == 0 && dice.RollSet[i] == dice.RollSet[j] && dice.RollSet[i] != three)
                            {
                                two = dice.RollSet[i];
                                break;
                            }
                        }
                    }
                    if (three != 0 && two != 0)
                    {
                        score = 25;
                    }
                    return score;
                case "Chance":
                    score = dice.RollSet.Sum();
                    return score;
                case "Yatzy":
                    int first = dice.RollSet.First();
                    foreach (int die in dice.RollSet)
                    {
                        if (die != first)
                        {
                            break;
                        }
                        else
                        {
                            score = 50;
                        }
                    }
                    return score;
                default:
                    return -1;
            }
        }
    }
}
