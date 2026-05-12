using CarLibrary;

Truck truck = new Truck("Volvo", "White", 12.5, 20);
truck.ChangeSpeed(60);

PassengerCar passengerCar = new PassengerCar("Toyota", "Red", 2.0, 5);
passengerCar.ChangeSpeed(90);

Console.WriteLine(truck);
Console.WriteLine(passengerCar);