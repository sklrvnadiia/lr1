using Microsoft.VisualStudio.TestTools.UnitTesting;
using CarLibrary;

namespace CarLibrary.Tests
{
    [TestClass]
    public class TruckTests
    {
        [TestMethod]
        public void Truck_ShouldSetLoadCapacity()
        {
            var truck = new Truck("MAN", "Gray", 10.0, 15);
            Assert.AreEqual(15, truck.LoadCapacity);
        }
    }
}