using Microsoft.VisualStudio.TestTools.UnitTesting;
using CarLibrary;

namespace CarLibrary.Tests
{
    [TestClass]
    public class PassengerCarTests
    {
        [TestMethod]
        public void PassengerCar_ShouldSetPassengerCount()
        {
            var car = new PassengerCar("Honda", "Green", 1.8, 4);
            Assert.AreEqual(4, car.PassengerCount);
        }
    }
}