using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WasteManagement.Tests
{
    [TestClass]
    public class RecyclingCenterTests
    {
//7
        private RecyclingCenter _center;

        [TestInitialize]
        public void Init()
        {
            _center = new RecyclingCenter();
        }
        [TestMethod]
        public void DeliveryCount_NewCenter_ReturnsZero()
        {
            Assert.AreEqual(0, _center.DeliveryCount());
        }
//8
        [TestMethod]
        public void AddDelivery_ValidDelivery_ReturnsTrue()
        {
            WasteDelivery delivery = new WasteDelivery("H-001",WasteType.Paper,40);
            Assert.IsTrue(_center.AddDelivery(delivery));
            Assert.AreEqual(1, _center.DeliveryCount());
        }
        [TestMethod]
        public void AddDelivery_InvalidDelivery_ReturnsFalse()
        {
            WasteDelivery delivery = new WasteDelivery("H-001", WasteType.Paper, 0);
            Assert.IsFalse(_center.AddDelivery(delivery));
            Assert.AreEqual(0, _center.DeliveryCount());
        }
//9
        [TestMethod]
        public void AddDelivery_TotalReachesYearlyLimit_ReturnsTrue()
        {
            WasteDelivery delivery1 = new WasteDelivery("H-001", WasteType.Paper, 200);
            WasteDelivery delivery2 = new WasteDelivery("H-001", WasteType.Glass, 100);
            _center.AddDelivery(delivery1);
            Assert.IsTrue(_center.AddDelivery(delivery2));
        }
        [TestMethod]
        public void AddDelivery_TotalExceedsYearlyLimit_ReturnsFalse()
        {
            WasteDelivery delivery1 = new WasteDelivery("H-001", WasteType.Paper, 200);
            WasteDelivery delivery2 = new WasteDelivery("H-001", WasteType.Glass, 101);
            _center.AddDelivery(delivery1);
            Assert.IsFalse(_center.AddDelivery(delivery2));
        }
        //10

        [TestMethod]
        public void HeaviestDelivery_NoDeliveries_ReturnsNull()
        {
            Assert.IsNull(_center.HeaviestDelivery());
        }
        [TestMethod]
        public void HeaviestDelivery_ThreeDeliveries_ReturnsHeaviest()
        {
            WasteDelivery delivery1 = new WasteDelivery("H-001", WasteType.Paper, 40);
            WasteDelivery deliver2 = new WasteDelivery("H-002", WasteType.Paper, 41);
            WasteDelivery deliver3 = new WasteDelivery("H-003", WasteType.Paper, 42);
            _center.AddDelivery(delivery1);
            _center.AddDelivery(deliver2);
            _center.AddDelivery(deliver3);
            Assert.AreEqual(42, _center.HeaviestDelivery().WeightKg);
            Assert.AreEqual("H-003", _center.HeaviestDelivery().HouseholdId);
        }
    }
}
