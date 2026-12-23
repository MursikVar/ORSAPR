namespace PipeFlangePlugin.Model.UnitTests
{
    using System;
    using NUnit.Framework;
    using PipeFlangePlugin.Model;

    [TestFixture]
    public class ParametersTests
    {
        [Test]
        public void CalculatedValues_Defaults_AreCorrect()
        {
            var parameters = new Parameters();
            Assert.AreEqual(60, parameters.PipeOuterDiameter);
            Assert.AreEqual(105, parameters.BoltCircleDiameter);
            Assert.AreEqual(36, parameters.AngularStep);
            Assert.AreEqual(45, parameters.RingWidth);
            Assert.AreEqual(25, parameters.PipeLength);
            Assert.AreEqual(88, parameters.MinFlangeDiameter, 1e-6);
        }

        [Test]
        public void SetValue_LongerThan40_LimitsDiskBy40()
        {
            var parameters = new Parameters();
            parameters.SetValue(ParameterType.TotalLength, 45);
            var disk = parameters[ParameterType.DiskThickness];
            Assert.AreEqual(40, disk.MaxValue);
            Assert.IsFalse(disk.IsMaxExclusive);
        }

        [Test]
        public void SetValue_ThickDisk_LimitsLengthByDisk()
        {
            var parameters = new Parameters();
            parameters.SetValue(ParameterType.DiskThickness, 35);
            var length = parameters[ParameterType.TotalLength];
            Assert.AreEqual(35, length.MinValue);
            Assert.IsTrue(length.IsMinExclusive);
        }
    }
}
