using Microsoft.VisualStudio.TestTools.UnitTesting;
using CarLibrary;

namespace CarLibrary.Tests
{
    [TestClass]
    public class CarTests
    {
        [TestMethod]
        public void InitialSpeed_ShouldBeZero()
        {
            var car = new Car("Passenger", "BMW", "Black", 3.0);
            Assert.AreEqual(0, car.CurrentSpeed);
        }

        [TestMethod]
        public void ChangeSpeed_ShouldIncreaseSpeed()
        {
            var car = new Car("Passenger", "Audi", "Blue", 2.0);
            car.ChangeSpeed(50);

            Assert.AreEqual(50, car.CurrentSpeed);
        }

        [TestMethod]
        public void ChangeSpeed_ShouldNotAllowNegativeSpeed()
        {
            var car = new Car("Passenger", "Audi", "Blue", 2.0);
            car.ChangeSpeed(-20);

            Assert.AreEqual(0, car.CurrentSpeed);
        }
    }
}
