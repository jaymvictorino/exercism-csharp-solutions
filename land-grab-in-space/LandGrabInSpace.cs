public struct Coord
{
    public Coord(ushort x, ushort y)
    {
        X = x;
        Y = y;
    }

    public ushort X { get; }
    public ushort Y { get; }
}

public record struct Plot
{
    public Coord A { get; }
    public Coord B { get; }
    public Coord C { get; }
    public Coord D { get; }

    public Plot(Coord a, Coord b, Coord c, Coord d)
    {
        A = a;
        B = b;
        C = c;
        D = d;
    }
}

public class ClaimsHandler
{
    private readonly List<Plot> _claimedStakes = [];
    private Plot _lastClaimed;

    public void StakeClaim(Plot plot)
    {
        _claimedStakes.Add(plot);
        _lastClaimed = plot;
    }

    public bool IsClaimStaked(Plot plot) => _claimedStakes.Contains(plot);

    public bool IsLastClaim(Plot plot) => plot.Equals(_lastClaimed);

    public Plot GetClaimWithLongestSide()
    {
        var longest = _claimedStakes
            .Select(plot => Math.Abs(plot.A.X - plot.B.X))
            .Index()
            .MaxBy(tuple => tuple.Item)
            .Index;
        return _claimedStakes[longest];
    }
}
