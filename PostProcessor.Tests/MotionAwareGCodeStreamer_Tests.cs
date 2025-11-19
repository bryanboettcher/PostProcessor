using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using PostProcessor.Core.GCodes;
using PostProcessor.Core.GCodes.Core;
using PostProcessor.Core.GCodes.Motion;
using PostProcessor.Core.Streaming;
#pragma warning disable CS8600 // Converting null literal or possible null value to non-nullable type.
#pragma warning disable CS8602 // Dereference of a possibly null reference.

namespace PostProcessor.Tests;

[TestFixture]
public class MotionAwareGCodeStreamer_Tests
{
    protected GenericGCodeStatement Input;
    protected GenericGCodeStatement? Output;

    protected MotionAwareGCodeStreamer Subject;

    public MotionAwareGCodeStreamer_Tests()
    {
        Subject = new();
    }

    [SetUp]
    public void Because() => Output = Subject.Process([ Input ]).FirstOrDefault();

    public class When_processing_G0_command : MotionAwareGCodeStreamer_Tests
    {
        public When_processing_G0_command()
        {
            Input = new StandardCommandGCode("G0 X1 Y2 Z3");
        }

        [Test] 
        public void It_should_return_a_statement() => Assert.That(Output, Is.Not.Null);

        [Test]
        public void It_should_produce_a_rapid_move() => Assert.That(Output, Is.InstanceOf<RapidMoveCommand>());

        [Test]
        public void It_should_keep_X_value() => Assert.That(((RapidMoveCommand)Output).X, Is.EqualTo(1));

        [Test]
        public void It_should_keep_Y_value() => Assert.That(((RapidMoveCommand)Output).Y, Is.EqualTo(2));

        [Test]
        public void It_should_keep_Z_value() => Assert.That(((RapidMoveCommand)Output).Z, Is.EqualTo(3));
    }

    public class When_processing_G1_command : MotionAwareGCodeStreamer_Tests
    {
        public When_processing_G1_command()
        {
            Input = new StandardCommandGCode("G1 X4 Y5 Z6");
        }

        [Test]
        public void It_should_return_a_statement() => Assert.That(Output, Is.Not.Null);

        [Test]
        public void It_should_produce_a_rapid_move() => Assert.That(Output, Is.InstanceOf<InterpolatedMoveCommand>());

        [Test]
        public void It_should_keep_X_value() => Assert.That(((InterpolatedMoveCommand)Output).X, Is.EqualTo(4));

        [Test]
        public void It_should_keep_Y_value() => Assert.That(((InterpolatedMoveCommand)Output).Y, Is.EqualTo(5));

        [Test]
        public void It_should_keep_Z_value() => Assert.That(((InterpolatedMoveCommand)Output).Z, Is.EqualTo(6));
    }

    public class When_processing_G2_command : MotionAwareGCodeStreamer_Tests
    {
        public When_processing_G2_command()
        {
            Input = new StandardCommandGCode("G2 X10 Y10 I5 J0");
        }

        [Test]
        public void It_should_return_a_statement() => Assert.That(Output, Is.Not.Null);

        [Test]
        public void It_should_produce_a_clockwise_arc() => Assert.That(Output, Is.InstanceOf<ClockwiseArcCommand>());

        [Test]
        public void It_should_preserve_X_endpoint() => Assert.That(((ClockwiseArcCommand)Output).X, Is.EqualTo(10));

        [Test]
        public void It_should_preserve_Y_endpoint() => Assert.That(((ClockwiseArcCommand)Output).Y, Is.EqualTo(10));

        [Test]
        public void It_should_preserve_I_parameter() => Assert.That(((ClockwiseArcCommand)Output).I, Is.EqualTo(5));

        [Test]
        public void It_should_preserve_J_parameter() => Assert.That(((ClockwiseArcCommand)Output).J, Is.EqualTo(0));
    }

    public class When_processing_G3_command : MotionAwareGCodeStreamer_Tests
    {
        public When_processing_G3_command()
        {
            Input = new StandardCommandGCode("G3 X20 Y15 I8 J-5");
        }

        [Test]
        public void It_should_return_a_statement() => Assert.That(Output, Is.Not.Null);

        [Test]
        public void It_should_produce_a_counter_clockwise_arc() => Assert.That(Output, Is.InstanceOf<CounterClockwiseArcCommand>());

        [Test]
        public void It_should_preserve_X_endpoint() => Assert.That(((CounterClockwiseArcCommand)Output).X, Is.EqualTo(20));

        [Test]
        public void It_should_preserve_Y_endpoint() => Assert.That(((CounterClockwiseArcCommand)Output).Y, Is.EqualTo(15));

        [Test]
        public void It_should_preserve_I_parameter() => Assert.That(((CounterClockwiseArcCommand)Output).I, Is.EqualTo(8));

        [Test]
        public void It_should_preserve_J_parameter() => Assert.That(((CounterClockwiseArcCommand)Output).J, Is.EqualTo(-5));
    }

    public class When_processing_G2_with_radius : MotionAwareGCodeStreamer_Tests
    {
        public When_processing_G2_with_radius()
        {
            Input = new StandardCommandGCode("G2 X10 Y10 R7.071 F1000");
        }

        [Test]
        public void It_should_return_a_statement() => Assert.That(Output, Is.Not.Null);

        [Test]
        public void It_should_produce_a_clockwise_arc() => Assert.That(Output, Is.InstanceOf<ClockwiseArcCommand>());

        [Test]
        public void It_should_preserve_radius_parameter() => Assert.That(((ClockwiseArcCommand)Output).R, Is.EqualTo(7.071m));

        [Test]
        public void It_should_preserve_feedrate() => Assert.That(((ClockwiseArcCommand)Output).Velocity, Is.EqualTo(1000));

        [Test]
        public void It_should_use_radius_method() => Assert.That(((ClockwiseArcCommand)Output).Method, Is.EqualTo(ArcDefinitionMethod.Radius));
    }

    public class When_processing_G3_with_extrusion : MotionAwareGCodeStreamer_Tests
    {
        public When_processing_G3_with_extrusion()
        {
            Input = new StandardCommandGCode("G3 X5 Y5 I2.5 J2.5 E0.5");
        }

        [Test]
        public void It_should_return_a_statement() => Assert.That(Output, Is.Not.Null);

        [Test]
        public void It_should_produce_a_counter_clockwise_arc() => Assert.That(Output, Is.InstanceOf<CounterClockwiseArcCommand>());

        [Test]
        public void It_should_preserve_extrusion_parameter() => Assert.That(((CounterClockwiseArcCommand)Output).E, Is.EqualTo(0.5m));

        [Test]
        public void It_should_be_an_extruding_arc() => Assert.That(((CounterClockwiseArcCommand)Output).IsExtrudingArc, Is.True);
    }

    public class When_processing_G28_command : MotionAwareGCodeStreamer_Tests
    {
        public When_processing_G28_command()
        {
            Input = new StandardCommandGCode("G28");
        }

        [Test]
        public void It_should_return_a_statement() => Assert.That(Output, Is.Not.Null);

        [Test]
        public void It_should_produce_a_home_command() => Assert.That(Output, Is.InstanceOf<HomeCommand>());

        [Test]
        public void It_should_have_home_all_true() => Assert.That(((HomeCommand)Output).HomeAll, Is.True);

        [Test]
        public void It_should_not_home_X() => Assert.That(((HomeCommand)Output).HomeX, Is.False);

        [Test]
        public void It_should_not_home_Y() => Assert.That(((HomeCommand)Output).HomeY, Is.False);

        [Test]
        public void It_should_not_home_Z() => Assert.That(((HomeCommand)Output).HomeZ, Is.False);
    }

    public class When_processing_G28_with_axes : MotionAwareGCodeStreamer_Tests
    {
        public When_processing_G28_with_axes()
        {
            Input = new StandardCommandGCode("G28 X Y");
        }

        [Test]
        public void It_should_return_a_statement() => Assert.That(Output, Is.Not.Null);

        [Test]
        public void It_should_produce_a_home_command() => Assert.That(Output, Is.InstanceOf<HomeCommand>());

        [Test]
        public void It_should_home_X() => Assert.That(((HomeCommand)Output).HomeX, Is.True);

        [Test]
        public void It_should_home_Y() => Assert.That(((HomeCommand)Output).HomeY, Is.True);

        [Test]
        public void It_should_not_home_Z() => Assert.That(((HomeCommand)Output).HomeZ, Is.False);

        [Test]
        public void It_should_not_have_home_all_true() => Assert.That(((HomeCommand)Output).HomeAll, Is.False);
    }

    public class When_processing_G28_Z_only : MotionAwareGCodeStreamer_Tests
    {
        public When_processing_G28_Z_only()
        {
            Input = new StandardCommandGCode("G28 Z");
        }

        [Test]
        public void It_should_return_a_statement() => Assert.That(Output, Is.Not.Null);

        [Test]
        public void It_should_produce_a_home_command() => Assert.That(Output, Is.InstanceOf<HomeCommand>());

        [Test]
        public void It_should_home_Z() => Assert.That(((HomeCommand)Output).HomeZ, Is.True);

        [Test]
        public void It_should_not_home_X() => Assert.That(((HomeCommand)Output).HomeX, Is.False);

        [Test]
        public void It_should_not_home_Y() => Assert.That(((HomeCommand)Output).HomeY, Is.False);
    }

    public class When_processing_G92_command : MotionAwareGCodeStreamer_Tests
    {
        public When_processing_G92_command()
        {
            Input = new StandardCommandGCode("G92 E0");
        }

        [Test]
        public void It_should_return_a_statement() => Assert.That(Output, Is.Not.Null);

        [Test]
        public void It_should_produce_a_set_position_command() => Assert.That(Output, Is.InstanceOf<SetPositionCommand>());

        [Test]
        public void It_should_preserve_E_parameter() => Assert.That(((SetPositionCommand)Output).E, Is.EqualTo(0));

        [Test]
        public void It_should_not_have_X_parameter() => Assert.That(((SetPositionCommand)Output).X, Is.Null);

        [Test]
        public void It_should_not_have_Y_parameter() => Assert.That(((SetPositionCommand)Output).Y, Is.Null);

        [Test]
        public void It_should_not_have_Z_parameter() => Assert.That(((SetPositionCommand)Output).Z, Is.Null);
    }

    public class When_processing_G92_with_all_axes : MotionAwareGCodeStreamer_Tests
    {
        public When_processing_G92_with_all_axes()
        {
            Input = new StandardCommandGCode("G92 X0 Y0 Z0 E0");
        }

        [Test]
        public void It_should_return_a_statement() => Assert.That(Output, Is.Not.Null);

        [Test]
        public void It_should_produce_a_set_position_command() => Assert.That(Output, Is.InstanceOf<SetPositionCommand>());

        [Test]
        public void It_should_preserve_X_parameter() => Assert.That(((SetPositionCommand)Output).X, Is.EqualTo(0));

        [Test]
        public void It_should_preserve_Y_parameter() => Assert.That(((SetPositionCommand)Output).Y, Is.EqualTo(0));

        [Test]
        public void It_should_preserve_Z_parameter() => Assert.That(((SetPositionCommand)Output).Z, Is.EqualTo(0));

        [Test]
        public void It_should_preserve_E_parameter() => Assert.That(((SetPositionCommand)Output).E, Is.EqualTo(0));

        [Test]
        public void It_should_be_full_reset() => Assert.That(((SetPositionCommand)Output).IsFullReset, Is.True);
    }

    public class When_processing_G92_with_values : MotionAwareGCodeStreamer_Tests
    {
        public When_processing_G92_with_values()
        {
            Input = new StandardCommandGCode("G92 X10 Y20 Z5.5 E2.5");
        }

        [Test]
        public void It_should_return_a_statement() => Assert.That(Output, Is.Not.Null);

        [Test]
        public void It_should_produce_a_set_position_command() => Assert.That(Output, Is.InstanceOf<SetPositionCommand>());

        [Test]
        public void It_should_preserve_X_parameter() => Assert.That(((SetPositionCommand)Output).X, Is.EqualTo(10));

        [Test]
        public void It_should_preserve_Y_parameter() => Assert.That(((SetPositionCommand)Output).Y, Is.EqualTo(20));

        [Test]
        public void It_should_preserve_Z_parameter() => Assert.That(((SetPositionCommand)Output).Z, Is.EqualTo(5.5m));

        [Test]
        public void It_should_preserve_E_parameter() => Assert.That(((SetPositionCommand)Output).E, Is.EqualTo(2.5m));

        [Test]
        public void It_should_not_be_full_reset() => Assert.That(((SetPositionCommand)Output).IsFullReset, Is.False);
    }

    public class When_processing_G92_with_X_only : MotionAwareGCodeStreamer_Tests
    {
        public When_processing_G92_with_X_only()
        {
            Input = new StandardCommandGCode("G92 X100");
        }

        [Test]
        public void It_should_return_a_statement() => Assert.That(Output, Is.Not.Null);

        [Test]
        public void It_should_produce_a_set_position_command() => Assert.That(Output, Is.InstanceOf<SetPositionCommand>());

        [Test]
        public void It_should_preserve_X_parameter() => Assert.That(((SetPositionCommand)Output).X, Is.EqualTo(100));

        [Test]
        public void It_should_not_have_Y() => Assert.That(((SetPositionCommand)Output).Y, Is.Null);

        [Test]
        public void It_should_not_have_Z() => Assert.That(((SetPositionCommand)Output).Z, Is.Null);

        [Test]
        public void It_should_not_have_E() => Assert.That(((SetPositionCommand)Output).E, Is.Null);
    }

    public class When_processing_G4_command_with_P : MotionAwareGCodeStreamer_Tests
    {
        public When_processing_G4_command_with_P()
        {
            Input = new StandardCommandGCode("G4 P500");
        }

        [Test]
        public void It_should_return_a_statement() => Assert.That(Output, Is.Not.Null);

        [Test]
        public void It_should_produce_a_dwell_command() => Assert.That(Output, Is.InstanceOf<DwellCommand>());

        [Test]
        public void It_should_preserve_P_parameter() => Assert.That(((DwellCommand)Output).P, Is.EqualTo(500));

        [Test]
        public void It_should_not_have_S_parameter() => Assert.That(((DwellCommand)Output).S, Is.Null);
    }

    public class When_processing_G4_command_with_S : MotionAwareGCodeStreamer_Tests
    {
        public When_processing_G4_command_with_S()
        {
            Input = new StandardCommandGCode("G4 S2");
        }

        [Test]
        public void It_should_return_a_statement() => Assert.That(Output, Is.Not.Null);

        [Test]
        public void It_should_produce_a_dwell_command() => Assert.That(Output, Is.InstanceOf<DwellCommand>());

        [Test]
        public void It_should_preserve_S_parameter() => Assert.That(((DwellCommand)Output).S, Is.EqualTo(2));

        [Test]
        public void It_should_not_have_P_parameter() => Assert.That(((DwellCommand)Output).P, Is.Null);
    }

    public class When_processing_G4_command_with_both : MotionAwareGCodeStreamer_Tests
    {
        public When_processing_G4_command_with_both()
        {
            Input = new StandardCommandGCode("G4 P1000 S1");
        }

        [Test]
        public void It_should_return_a_statement() => Assert.That(Output, Is.Not.Null);

        [Test]
        public void It_should_produce_a_dwell_command() => Assert.That(Output, Is.InstanceOf<DwellCommand>());

        [Test]
        public void It_should_preserve_P_parameter() => Assert.That(((DwellCommand)Output).P, Is.EqualTo(1000));

        [Test]
        public void It_should_preserve_S_parameter() => Assert.That(((DwellCommand)Output).S, Is.EqualTo(1));
    }

    public class When_processing_G4_command_with_no_parameters : MotionAwareGCodeStreamer_Tests
    {
        public When_processing_G4_command_with_no_parameters()
        {
            Input = new StandardCommandGCode("G4");
        }

        [Test]
        public void It_should_return_a_statement() => Assert.That(Output, Is.Not.Null);

        [Test]
        public void It_should_produce_a_dwell_command() => Assert.That(Output, Is.InstanceOf<DwellCommand>());

        [Test]
        public void It_should_not_have_P_parameter() => Assert.That(((DwellCommand)Output).P, Is.Null);

        [Test]
        public void It_should_not_have_S_parameter() => Assert.That(((DwellCommand)Output).S, Is.Null);
    }
}
