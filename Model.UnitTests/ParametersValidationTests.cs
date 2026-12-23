namespace PipeFlangePlugin.Model.UnitTests
{
    using System;
    using NUnit.Framework;
    using PipeFlangePlugin.Model;

    [TestFixture]
    public class ParametersValidationTests
    {
        [Test]
        public void Validate_SeveralErrorsForOneParameter_JoinsMessages()
        {
            var parameters = new Parameters();
            parameters.SetValue(ParameterType.FlangeDiameter, 90);
            parameters.SetValue(ParameterType.InnerDiameter, 100);
            parameters.Validate();
            StringAssert.Contains(
                Environment.NewLine,
                parameters.Errors[ParameterType.FlangeDiameter]);
        }

        [Test]
        public void Validate_Defaults_NoErrors()
        {
            var parameters = new Parameters();
            ValidationResult result = parameters.Validate();
            Assert.AreEqual(0, result.Errors.Count);
            Assert.AreEqual(true, result.IsValid);
        }

        [Test]
        public void Validate_PipeWiderThanFlange_ReturnsErrors()
        {
            var parameters = new Parameters();
            parameters.SetValue(ParameterType.FlangeDiameter, 90);
            parameters.SetValue(ParameterType.InnerDiameter, 100);
            ValidationResult result = parameters.Validate();
            Assert.AreEqual(3, result.Errors.Count);
            Assert.AreEqual(false, result.IsValid);
        }

        [Test]
        public void Validate_HolesCrossEachOther_ReturnsErrors()
        {
            var parameters = new Parameters();
            parameters.SetValue(ParameterType.InnerDiameter, 15);
            parameters.SetValue(ParameterType.WallThickness, 2);
            parameters.SetValue(ParameterType.BoltHoleDiameter, 5);
            parameters.SetValue(ParameterType.FlangeDiameter, 60);
            parameters.SetValue(ParameterType.BoltHoleDiameter, 20);
            ValidationResult result = parameters.Validate();
            Assert.AreEqual(3, result.Errors.Count);
            Assert.AreEqual(false, result.IsValid);
        }

        [Test]
        public void Validate_DiskNotLessThanLength_ReturnsError()
        {
            var parameters = new Parameters();
            // Нарушение недостижимо через SetValue, поэтому диапазон расширяется вручную.
            var disk = parameters[ParameterType.DiskThickness];
            disk.SetLimits(5, false, 100, false);
            disk.Value = 45;
            ValidationResult result = parameters.Validate();
            Assert.AreEqual(1, result.Errors.Count);
            Assert.IsNotEmpty(result.Errors[0].Message);
            CollectionAssert.Contains(result.Errors[0].Parameters, ParameterType.DiskThickness);
            Assert.IsTrue(parameters.Errors.ContainsKey(ParameterType.TotalLength));
        }

        [Test]
        public void Add_Null_IsIgnored()
        {
            var result = new ValidationResult();
            result.Add(null);
            Assert.IsTrue(result.IsValid);
        }
    }
}
