using System.Linq;
using FluentAssertions;
using NUnit.Framework;
using PostProcessor.Core.GCodes.Core;
using PostProcessor.Core.GCodes.MotionControl;
using PostProcessor.Core.Streaming;

#pragma warning disable CS8600 // Converting null literal or possible null value to non-nullable type.
#pragma warning disable CS8602 // Dereference of a possibly null reference.

namespace PostProcessor.Tests.Streaming;

[TestFixture]
public class MotionAwareStreamer_Tests_M204
{
    protected GenericGCodeStatement Input;
    protected GenericGCodeStatement? Output;
    protected MotionAwareGCodeStreamer Subject;

    public MotionAwareStreamer_Tests_M204()
    {
        Subject = new();
    }

    [SetUp]
    public void Because() => Output = Subject.Process([Input]).FirstOrDefault();

    public class When_processing_M204_with_P_parameter : MotionAwareStreamer_Tests_M204
    {
        public When_processing_M204_with_P_parameter()
        {
            Input = new ExtendedCommandGCode("M204 P1000");
        }

        [Test]
        public void It_should_return_a_statement() => Assert.That(Output, Is.Not.Null);

        [Test]
        public void It_should_produce_set_acceleration_command() =>
            Assert.That(Output, Is.InstanceOf<SetAccelerationCommand>());

        [Test]
        public void It_should_preserve_P_parameter() =>
            Assert.That(((SetAccelerationCommand)Output).P, Is.EqualTo(1000));

        [Test]
        public void It_should_not_have_R_parameter() =>
            Assert.That(((SetAccelerationCommand)Output).R, Is.Null);

        [Test]
        public void It_should_not_have_T_parameter() =>
            Assert.That(((SetAccelerationCommand)Output).T, Is.Null);
    }

    public class When_processing_M204_with_all_parameters : MotionAwareStreamer_Tests_M204
    {
        public When_processing_M204_with_all_parameters()
        {
            Input = new ExtendedCommandGCode("M204 P1000 R1500 T1200");
        }

        [Test]
        public void It_should_return_a_statement() => Assert.That(Output, Is.Not.Null);

        [Test]
        public void It_should_produce_set_acceleration_command() =>
            Assert.That(Output, Is.InstanceOf<SetAccelerationCommand>());

        [Test]
        public void It_should_preserve_P_parameter() =>
            Assert.That(((SetAccelerationCommand)Output).P, Is.EqualTo(1000));

        [Test]
        public void It_should_preserve_R_parameter() =>
            Assert.That(((SetAccelerationCommand)Output).R, Is.EqualTo(1500));

        [Test]
        public void It_should_preserve_T_parameter() =>
            Assert.That(((SetAccelerationCommand)Output).T, Is.EqualTo(1200));

        [Test]
        public void It_should_not_have_S_parameter() =>
            Assert.That(((SetAccelerationCommand)Output).S, Is.Null);
    }

    public class When_processing_M204_with_legacy_S_parameter : MotionAwareStreamer_Tests_M204
    {
        public When_processing_M204_with_legacy_S_parameter()
        {
            Input = new ExtendedCommandGCode("M204 S800");
        }

        [Test]
        public void It_should_return_a_statement() => Assert.That(Output, Is.Not.Null);

        [Test]
        public void It_should_produce_set_acceleration_command() =>
            Assert.That(Output, Is.InstanceOf<SetAccelerationCommand>());

        [Test]
        public void It_should_preserve_S_parameter() =>
            Assert.That(((SetAccelerationCommand)Output).S, Is.EqualTo(800));

        [Test]
        public void It_should_use_legacy_format() =>
            Assert.That(((SetAccelerationCommand)Output).UsesLegacyFormat, Is.True);
    }

    public class When_processing_M204_with_mixed_parameters : MotionAwareStreamer_Tests_M204
    {
        public When_processing_M204_with_mixed_parameters()
        {
            Input = new ExtendedCommandGCode("M204 P1200 R1800");
        }

        [Test]
        public void It_should_return_a_statement() => Assert.That(Output, Is.Not.Null);

        [Test]
        public void It_should_produce_set_acceleration_command() =>
            Assert.That(Output, Is.InstanceOf<SetAccelerationCommand>());

        [Test]
        public void It_should_preserve_P_parameter() =>
            Assert.That(((SetAccelerationCommand)Output).P, Is.EqualTo(1200));

        [Test]
        public void It_should_preserve_R_parameter() =>
            Assert.That(((SetAccelerationCommand)Output).R, Is.EqualTo(1800));

        [Test]
        public void It_should_not_have_T_parameter() =>
            Assert.That(((SetAccelerationCommand)Output).T, Is.Null);
    }

    public class When_processing_M204_with_decimal_values : MotionAwareStreamer_Tests_M204
    {
        public When_processing_M204_with_decimal_values()
        {
            Input = new ExtendedCommandGCode("M204 P1234.56 R1345.67 T2456.78");
        }

        [Test]
        public void It_should_return_a_statement() => Assert.That(Output, Is.Not.Null);

        [Test]
        public void It_should_produce_set_acceleration_command() =>
            Assert.That(Output, Is.InstanceOf<SetAccelerationCommand>());

        [Test]
        public void It_should_preserve_P_as_decimal() =>
            Assert.That(((SetAccelerationCommand)Output).P, Is.EqualTo(1234.56m));

        [Test]
        public void It_should_preserve_R_as_decimal() =>
            Assert.That(((SetAccelerationCommand)Output).R, Is.EqualTo(1345.67m));

        [Test]
        public void It_should_preserve_T_as_decimal() =>
            Assert.That(((SetAccelerationCommand)Output).T, Is.EqualTo(2456.78m));
    }

    public class When_processing_M204_with_trailing_comment : MotionAwareStreamer_Tests_M204
    {
        public When_processing_M204_with_trailing_comment()
        {
            Input = new ExtendedCommandGCode("M204 P1000 R1500 ; set accelerations");
        }

        [Test]
        public void It_should_return_a_statement() => Assert.That(Output, Is.Not.Null);

        [Test]
        public void It_should_produce_set_acceleration_command() =>
            Assert.That(Output, Is.InstanceOf<SetAccelerationCommand>());

        [Test]
        public void It_should_preserve_P_parameter() =>
            Assert.That(((SetAccelerationCommand)Output).P, Is.EqualTo(1000));

        [Test]
        public void It_should_preserve_R_parameter() =>
            Assert.That(((SetAccelerationCommand)Output).R, Is.EqualTo(1500));
    }

    public class When_processing_M204_with_no_parameters : MotionAwareStreamer_Tests_M204
    {
        public When_processing_M204_with_no_parameters()
        {
            Input = new ExtendedCommandGCode("M204");
        }

        [Test]
        public void It_should_return_a_statement() => Assert.That(Output, Is.Not.Null);

        [Test]
        public void It_should_produce_set_acceleration_command() =>
            Assert.That(Output, Is.InstanceOf<SetAccelerationCommand>());

        [Test]
        public void It_should_not_have_P_parameter() =>
            Assert.That(((SetAccelerationCommand)Output).P, Is.Null);

        [Test]
        public void It_should_not_have_R_parameter() =>
            Assert.That(((SetAccelerationCommand)Output).R, Is.Null);

        [Test]
        public void It_should_not_have_T_parameter() =>
            Assert.That(((SetAccelerationCommand)Output).T, Is.Null);

        [Test]
        public void It_should_not_have_S_parameter() =>
            Assert.That(((SetAccelerationCommand)Output).S, Is.Null);
    }

    public class When_processing_M204_preserves_original_statement : MotionAwareStreamer_Tests_M204
    {
        public When_processing_M204_preserves_original_statement()
        {
            Input = new ExtendedCommandGCode("M204 P1000 R1500 T1200");
        }

        [Test]
        public void It_should_preserve_original_statement() =>
            Assert.That(((SetAccelerationCommand)Output).OriginalStatement, Is.EqualTo("M204 P1000 R1500 T1200"));
    }

    public class When_processing_M204_with_T_only : MotionAwareStreamer_Tests_M204
    {
        public When_processing_M204_with_T_only()
        {
            Input = new ExtendedCommandGCode("M204 T2000");
        }

        [Test]
        public void It_should_return_a_statement() => Assert.That(Output, Is.Not.Null);

        [Test]
        public void It_should_produce_set_acceleration_command() =>
            Assert.That(Output, Is.InstanceOf<SetAccelerationCommand>());

        [Test]
        public void It_should_preserve_T_parameter() =>
            Assert.That(((SetAccelerationCommand)Output).T, Is.EqualTo(2000));

        [Test]
        public void It_should_not_have_P_parameter() =>
            Assert.That(((SetAccelerationCommand)Output).P, Is.Null);

        [Test]
        public void It_should_not_have_R_parameter() =>
            Assert.That(((SetAccelerationCommand)Output).R, Is.Null);
    }

    public class When_processing_M204_with_zero_values : MotionAwareStreamer_Tests_M204
    {
        public When_processing_M204_with_zero_values()
        {
            Input = new ExtendedCommandGCode("M204 P0 R0 T0");
        }

        [Test]
        public void It_should_return_a_statement() => Assert.That(Output, Is.Not.Null);

        [Test]
        public void It_should_produce_set_acceleration_command() =>
            Assert.That(Output, Is.InstanceOf<SetAccelerationCommand>());

        [Test]
        public void It_should_preserve_P_as_zero() =>
            Assert.That(((SetAccelerationCommand)Output).P, Is.EqualTo(0));

        [Test]
        public void It_should_preserve_R_as_zero() =>
            Assert.That(((SetAccelerationCommand)Output).R, Is.EqualTo(0));

        [Test]
        public void It_should_preserve_T_as_zero() =>
            Assert.That(((SetAccelerationCommand)Output).T, Is.EqualTo(0));
    }

    public class When_processing_M204_with_high_values : MotionAwareStreamer_Tests_M204
    {
        public When_processing_M204_with_high_values()
        {
            Input = new ExtendedCommandGCode("M204 P5000 R5000 T5000");
        }

        [Test]
        public void It_should_return_a_statement() => Assert.That(Output, Is.Not.Null);

        [Test]
        public void It_should_produce_set_acceleration_command() =>
            Assert.That(Output, Is.InstanceOf<SetAccelerationCommand>());

        [Test]
        public void It_should_preserve_P_high_value() =>
            Assert.That(((SetAccelerationCommand)Output).P, Is.EqualTo(5000));

        [Test]
        public void It_should_preserve_R_high_value() =>
            Assert.That(((SetAccelerationCommand)Output).R, Is.EqualTo(5000));

        [Test]
        public void It_should_preserve_T_high_value() =>
            Assert.That(((SetAccelerationCommand)Output).T, Is.EqualTo(5000));
    }

    public class When_processing_M204_returns_set_acceleration_instance : MotionAwareStreamer_Tests_M204
    {
        public When_processing_M204_returns_set_acceleration_instance()
        {
            Input = new ExtendedCommandGCode("M204 P1500");
        }

        [Test]
        public void It_should_return_exactly_one_output_statement()
        {
            var outputs = Subject.Process([Input]).ToList();
            Assert.That(outputs.Count, Is.EqualTo(1));
        }
    }
}
