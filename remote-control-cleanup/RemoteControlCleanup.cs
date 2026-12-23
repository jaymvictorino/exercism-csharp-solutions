public class RemoteControlCar
{
    private readonly ITelemetry _telemetry;
    public ITelemetry Telemetry => _telemetry;

    public string CurrentSponsor { get; private set; }

    private Speed _currentSpeed;

    public RemoteControlCar() => _telemetry = new CarTelemetry(this);

    public string GetSpeed() => _currentSpeed.ToString();

    private void SetSponsor(string sponsorName) => CurrentSponsor = sponsorName;

    private void SetSpeed(Speed speed) => _currentSpeed = speed;

    internal class CarTelemetry : ITelemetry
    {
        private readonly RemoteControlCar _rc;

        public CarTelemetry(RemoteControlCar rc) => _rc = rc;

        public void Calibrate() { }

        public bool SelfTest() => true;

        public void ShowSponsor(string sponsorName) => _rc.SetSponsor(sponsorName);

        public void SetSpeed(decimal amount, string unitsString)
        {
            SpeedUnits speedUnits = SpeedUnits.MetersPerSecond;
            if (unitsString == "cps")
            {
                speedUnits = SpeedUnits.CentimetersPerSecond;
            }

            _rc.SetSpeed(new Speed(amount, speedUnits));
        }
    }

    public interface ITelemetry
    {
        public void Calibrate() { }

        public bool SelfTest();

        public void ShowSponsor(string sponsorName);

        public void SetSpeed(decimal amount, string unitsString);
    }

    internal enum SpeedUnits
    {
        MetersPerSecond,
        CentimetersPerSecond,
    }

    internal struct Speed
    {
        public decimal Amount { get; }
        public SpeedUnits SpeedUnits { get; }

        public Speed(decimal amount, SpeedUnits speedUnits)
        {
            Amount = amount;
            SpeedUnits = speedUnits;
        }

        public override string ToString()
        {
            string unitsString = "meters per second";
            if (SpeedUnits == SpeedUnits.CentimetersPerSecond)
            {
                unitsString = "centimeters per second";
            }

            return $"{Amount} {unitsString}";
        }
    }
}
