namespace CarLibrary
{
    public class Truck : Car
    {
        public double LoadCapacity { get; private set; }

        public Truck(string brand, string color, double engineVolume, double loadCapacity)
            : base("Truck", brand, color, engineVolume)
        {
            LoadCapacity = loadCapacity;
        }

        public override string ToString()
        {
            return base.GetInfo() + $", Load capacity: {LoadCapacity} tons";
        }
    }
}