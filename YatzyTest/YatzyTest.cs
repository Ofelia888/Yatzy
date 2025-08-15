using Yatzy;
using static System.Formats.Asn1.AsnWriter;

namespace YatzyTest
{
    public class YatzyTest
    {
        [Fact]
        public void DoesVictoryFunctionPrintWinnerGivenAListOfPlayersWithScoreCardsOfDifferentValues()
        {
            List<ScoreCard> PlayerCards =
            [
                new ScoreCard("Molly"),
                new ScoreCard("Henry")
            ];
            PlayerCards.First().ScoreManager["1s"] = 6;


            Dictionary<int, string> totals = new Dictionary<int, string>();
            int highest;

            foreach (ScoreCard playerCard in PlayerCards)
            {
                totals.Add(playerCard.ScoreManager.Values.Sum(), playerCard.Player);
            }

            highest = totals.Keys.Max();
            Assert.Equal(new {Highest = 6, Winner = "Molly"}, new {Highest = highest, Winner = totals[highest] });
        }

        [Fact]
        public void DoesBigStraightReturn40WhenGivenAMixedStraightSequence()
        {
            int score = 0;
            List<int> rollSet =
            [
                2,
                4,
                3,
                1,
                5
            ];


            rollSet.Sort();

            for (int i = 0; i < rollSet.Count; i++)
            {
                for (int j = i + 1; j < rollSet.Count; j++)
                {
                    if (rollSet[j] == rollSet[i] + 1)
                    {
                        for (int k = j + 1; k < rollSet.Count; k++)
                        {
                            if (rollSet[k] == rollSet[i] + 2)
                            {
                                for (int l = k + 1; l < rollSet.Count; l++)
                                {
                                    if (rollSet[l] == rollSet[i] + 3)
                                    {
                                        for (int m = l + 1; m < rollSet.Count; m++)
                                        {
                                            if (rollSet[m] == rollSet[i] + 4)
                                            {
                                                score = 40;
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }

            Assert.Equal(40, score);
        }

        [Fact]
        public void DoesBigHouseReturn25WhenGivenAMixedHouseSequence()
        {
            int score = 0;
            List<int> rollSet =
            [
                1,
                3,
                1,
                3,
                1
            ];

            int three = 0;
            int two = 0;
            for (int i = 0; i < rollSet.Count; i++)
            {
                for (int j = i + 1; j < rollSet.Count; j++)
                {
                    for (int k = j + 1; k < rollSet.Count; k++)
                    {
                        if (three == 0 && rollSet[i] == rollSet[j] && rollSet[j] == rollSet[k])
                        {
                            three = rollSet[i];
                            break;
                        }
                    }

                    if (two == 0 && rollSet[i] == rollSet[j] && rollSet[i] != three)
                    {
                        two = rollSet[i];
                        break;
                    }
                }
            }
            if (three != 0 && two != 0)
            {
                score = 25;
            }

            Assert.Equal(25, score);
        }
    }
}