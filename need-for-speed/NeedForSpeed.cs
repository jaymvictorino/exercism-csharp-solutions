class RemoteControlCar
{
    private int _battery = 100;
    public int Speed { get; }
    public int BatteryDrain { get; }
    private int _distanceDriven;

    public RemoteControlCar(int speed, int batteryDrain)
    {
        Speed = speed;
        BatteryDrain = batteryDrain;
    }

    public bool BatteryDrained() => _battery <= 0 || _battery < BatteryDrain;

    public int DistanceDriven() => _distanceDriven;

    public void Drive()
    {
        if (BatteryDrained())
            return;
        _distanceDriven += Speed;
        _battery -= BatteryDrain;
    }

    public static RemoteControlCar Nitro() => new(50, 4);
}

class RaceTrack
{
    private readonly int _distance;

    public RaceTrack(int distance) => _distance = distance;

    public bool TryFinishTrack(RemoteControlCar car) =>
        ((double)_distance / car.Speed) * car.BatteryDrain <= 100;
}
