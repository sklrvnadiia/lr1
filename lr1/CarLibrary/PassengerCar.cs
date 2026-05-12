namespace CarLibrary
{
    public class PassengerCar : Car
    {
        public int PassengerCount { get; private set; }

        public PassengerCar(string brand, string color, double engineVolume, int passengerCount)
            : base("Passenger", brand, color, engineVolume)
        {
            PassengerCount = passengerCount;
        }

        public override string ToString()
        {
            return base.GetInfo() + $", Passengers: {PassengerCount}";
        }
    }
}
