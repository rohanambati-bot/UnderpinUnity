using System;

public sealed class SlotRound
{
    public const int SymbolCount = 4;
    public const int StartingCredits = 500;
    readonly int[] stops = new int[3];
    readonly Random random;

    public int Credits { get; private set; } = StartingCredits;
    public int Wager { get; private set; }
    public bool Spinning => Wager > 0;
    public int Stop(int reel) => stops[reel];

    public SlotRound(Random random) => this.random = random ?? throw new ArgumentNullException(nameof(random));

    // Ordered like the supplied artwork: seven, cherries, bell, BAR.
    public static int Multiplier(int symbol) => symbol switch
    {
        0 => 24, 1 => 8, 2 => 12, 3 => 16,
        _ => throw new ArgumentOutOfRangeException(nameof(symbol))
    };

    public bool Begin(int bet)
    {
        if (Spinning || bet > Credits || (bet != 10 && bet != 50 && bet != 100))
            return false;

        // Draw once per reel before animation. Frame rate cannot change a result.
        for (int i = 0; i < stops.Length; i++)
            stops[i] = random.Next(SymbolCount);
        Credits -= bet;
        Wager = bet;
        return true;
    }

    public int Settle()
    {
        if (!Spinning) return 0;
        bool triple = stops[0] == stops[1] && stops[1] == stops[2];
        int prize = triple ? Wager * Multiplier(stops[0]) : 0;
        Credits += prize;
        Wager = 0;
        return prize;
    }
}
