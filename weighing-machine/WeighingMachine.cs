using System.Globalization;

class WeighingMachine
{
    public int Precision { get; }

    public double Weight
    {
        get;
        set
        {
            ArgumentOutOfRangeException.ThrowIfNegative(value);
            field = value;
        }
    }

    public double TareAdjustment { get; set; } = 5.0d;
    public string DisplayWeight =>
        $"{(Weight - TareAdjustment).ToString($"F{Precision}", CultureInfo.InvariantCulture)} kg";

    public WeighingMachine(int precision) => Precision = precision;
}
