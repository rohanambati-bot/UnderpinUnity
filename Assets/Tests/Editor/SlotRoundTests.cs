using NUnit.Framework;
using System;

public class SlotRoundTests
{
    sealed class Draws : Random
    {
        readonly int[] sequence;
        int index;
        public Draws(params int[] sequence) => this.sequence = sequence;
        public override int Next(int maxValue)
        {
            Assert.AreEqual(4, maxValue);
            return sequence[index++ % sequence.Length];
        }
    }

    [Test]
    public void All64OutcomesAtEachStake()
    {
        int[] payouts = {24, 8, 12, 16};
        foreach (int bet in new[] {10, 50, 100})
        for (int a = 0; a < 4; a++)
        for (int b = 0; b < 4; b++)
        for (int c = 0; c < 4; c++)
        {
            var game = new SlotRound(new Draws(a, b, c));
            Assert.IsTrue(game.Begin(bet));
            Assert.AreEqual(500 - bet, game.Credits);
            Assert.IsFalse(game.Begin(10));
            CollectionAssert.AreEqual(new[]{a,b,c}, new[]{game.Stop(0),game.Stop(1),game.Stop(2)});
            int expected = a == b && b == c ? bet * payouts[a] : 0;
            Assert.AreEqual(expected, game.Settle());
            Assert.AreEqual(0, game.Settle());
            Assert.AreEqual(500 - bet + expected, game.Credits);
            Assert.IsFalse(game.Spinning);
        }
    }

    [Test]
    public void RejectsInvalidAndUnaffordableWagers()
    {
        var game = new SlotRound(new Draws(0,1,2));
        foreach (int bet in new[]{-10,0,20}) Assert.IsFalse(game.Begin(bet));
        for (int i = 0; i < 5; i++)
        {
            Assert.IsTrue(game.Begin(100));
            Assert.AreEqual(0, game.Settle());
        }
        Assert.IsFalse(game.Begin(10));
        Assert.AreEqual(0, game.Credits);
    }
}
