namespace CarLibrary
{
    public class Car
    {
        public string Type { get; protected set; }
        public string Brand { get; protected set; }
        public string Color { get; protected set; }
        public double EngineVolume { get; protected set; }
        public double CurrentSpeed { get; protected set; }

        public Car(string type, string brand, string color, double engineVolume)
        {
            Type = type;
            Brand = brand;
            Color = color;
            EngineVolume = engineVolume;
            CurrentSpeed = 0;
        }

        public void ChangeSpeed(double delta)
        {
            CurrentSpeed += delta;

            if (CurrentSpeed < 0)
                CurrentSpeed = 0;
        }

        public string GetInfo()
        {
            return $"Type: {Type}, Brand: {Brand}, Color: {Color}, Engine: {EngineVolume}L, Speed: {CurrentSpeed} km/h";
        }
    }
}
