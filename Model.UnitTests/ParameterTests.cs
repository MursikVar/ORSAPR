namespace PipeFlangePlugin.Model.UnitTests
{
    using System;
    using NUnit.Framework;
    using PipeFlangePlugin.Model;

    [TestFixture]
    public class ParameterTests
    {
        [Test]
        public void Constructor_ValidData_SetsProperties()
        {
            var parameter = new Parameter("d", 1, 10, 5);
            Assert.AreEqual("d", parameter.Name);
            Assert.AreEqual(1, parameter.MinValue);
            Assert.AreEqual(10, parameter.MaxValue);
            Assert.AreEqual(5, parameter.Value);
            Assert.AreEqual("d: от 1 до 10 мм", parameter.RangeText);
        }

        [TestCase(0.9)]
        [TestCase(10.1)]
        public void Value_OutOfRange_ThrowsException(double value)
        {
            var parameter = new Parameter("d", 1, 10, 5);
            Assert.Throws<ArgumentOutOfRangeException>(() => parameter.Value = value);
            Assert.AreEqual(5, parameter.Value);
        }

        [TestCase(1, false)]
        [TestCase(10, false)]
        [TestCase(5, true)]
        public void IsAllowed_ExclusiveLimits_RejectsBounds(double value, bool expected)
        {
            var parameter = new Parameter("d", 1, 10, 5);
            parameter.SetLimits(1, true, 10, true);
            Assert.IsTrue(parameter.IsMinExclusive);
            Assert.IsTrue(parameter.IsMaxExclusive);
            Assert.AreEqual(expected, parameter.IsAllowed(value));
        }
    }
}
