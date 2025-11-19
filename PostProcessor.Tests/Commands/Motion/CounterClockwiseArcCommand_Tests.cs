using System;
using FluentAssertions;
using NUnit.Framework;
using PostProcessor.Core.GCodes;
using PostProcessor.Core.GCodes.Motion;

namespace PostProcessor.Tests.Commands.Motion;

[TestFixture]
public class CounterClockwiseArcCommand_Tests
{
    protected string Input = string.Empty;
    protected Lazy<CounterClockwiseArcCommand> _sut;
    protected CounterClockwiseArcCommand Subject => _sut.Value;

    public CounterClockwiseArcCommand_Tests()
        => _sut = new(() => new(new(Input)));

    #region Center-Offset Method Tests

    public class When_parsing_center_offset_arc : CounterClockwiseArcCommand_Tests
    {
        public When_parsing_center_offset_arc() => Input = "G3 X10 Y10 I5 J0 F1000";

        [Test]
        public void It_should_use_center_offset_method()
            => Subject.Method.Should().Be(ArcDefinitionMethod.CenterOffset);

        [Test]
        public void It_should_parse_I_parameter()
            => Subject.I.Should().Be(5);

        [Test]
        public void It_should_parse_J_parameter()
            => Subject.J.Should().Be(0);

        [Test]
        public void It_should_parse_X_endpoint()
            => Subject.X.Should().Be(10);

        [Test]
        public void It_should_parse_Y_endpoint()
            => Subject.Y.Should().Be(10);

        [Test]
        public void It_should_parse_velocity()
            => Subject.Velocity.Should().Be(1000);

        [Test]
        public void It_should_not_have_radius()
            => Subject.R.Should().BeNull();

        [Test]
        public void It_should_not_have_K_parameter()
            => Subject.K.Should().BeNull();
    }

    public class When_parsing_center_offset_arc_with_all_offsets : CounterClockwiseArcCommand_Tests
    {
        public When_parsing_center_offset_arc_with_all_offsets() => Input = "G3 X10 Y10 Z5 I5 J2 K1 F1000";

        [Test]
        public void It_should_use_center_offset_method()
            => Subject.Method.Should().Be(ArcDefinitionMethod.CenterOffset);

        [Test]
        public void It_should_parse_I_parameter()
            => Subject.I.Should().Be(5);

        [Test]
        public void It_should_parse_J_parameter()
            => Subject.J.Should().Be(2);

        [Test]
        public void It_should_parse_K_parameter()
            => Subject.K.Should().Be(1);

        [Test]
        public void It_should_parse_Z_endpoint()
            => Subject.Z.Should().Be(5);
    }

    public class When_parsing_center_offset_arc_with_negative_offsets : CounterClockwiseArcCommand_Tests
    {
        public When_parsing_center_offset_arc_with_negative_offsets() => Input = "G3 X10 Y10 I-5 J-2.5 F1000";

        [Test]
        public void It_should_parse_negative_I_parameter()
            => Subject.I.Should().Be(-5);

        [Test]
        public void It_should_parse_negative_J_parameter()
            => Subject.J.Should().Be(-2.5m);
    }

    #endregion

    #region Radius Method Tests

    public class When_parsing_radius_arc : CounterClockwiseArcCommand_Tests
    {
        public When_parsing_radius_arc() => Input = "G3 X10 Y10 R7.071 F1000";

        [Test]
        public void It_should_use_radius_method()
            => Subject.Method.Should().Be(ArcDefinitionMethod.Radius);

        [Test]
        public void It_should_parse_R_parameter()
            => Subject.R.Should().Be(7.071m);

        [Test]
        public void It_should_parse_X_endpoint()
            => Subject.X.Should().Be(10);

        [Test]
        public void It_should_parse_Y_endpoint()
            => Subject.Y.Should().Be(10);

        [Test]
        public void It_should_parse_velocity()
            => Subject.Velocity.Should().Be(1000);

        [Test]
        public void It_should_not_have_I_parameter()
            => Subject.I.Should().BeNull();

        [Test]
        public void It_should_not_have_J_parameter()
            => Subject.J.Should().BeNull();

        [Test]
        public void It_should_not_have_K_parameter()
            => Subject.K.Should().BeNull();
    }

    public class When_parsing_major_arc_with_negative_radius : CounterClockwiseArcCommand_Tests
    {
        public When_parsing_major_arc_with_negative_radius() => Input = "G3 X10 Y10 R-7.071";

        [Test]
        public void It_should_use_radius_method()
            => Subject.Method.Should().Be(ArcDefinitionMethod.Radius);

        [Test]
        public void It_should_parse_negative_R_parameter()
            => Subject.R.Should().Be(-7.071m);
    }

    #endregion

    #region Validation Tests

    public class When_parsing_arc_with_both_methods : CounterClockwiseArcCommand_Tests
    {
        public When_parsing_arc_with_both_methods() => Input = "G3 X10 Y10 I5 J0 R7";

        [Test]
        public void It_should_throw_ArgumentException()
        {
            Action act = () => { var _ = Subject; };
            act.Should().Throw<ArgumentException>()
                .WithMessage("*cannot use both radius*center-offset*");
        }
    }

    public class When_parsing_arc_with_no_method : CounterClockwiseArcCommand_Tests
    {
        public When_parsing_arc_with_no_method() => Input = "G3 X10 Y10 F1000";

        [Test]
        public void It_should_throw_ArgumentException()
        {
            Action act = () => { var _ = Subject; };
            act.Should().Throw<ArgumentException>()
                .WithMessage("*must specify either R*or I/J/K*");
        }
    }

    public class When_parsing_arc_with_zero_radius : CounterClockwiseArcCommand_Tests
    {
        public When_parsing_arc_with_zero_radius() => Input = "G3 X10 Y10 R0";

        [Test]
        public void It_should_throw_ArgumentException()
        {
            Action act = () => { var _ = Subject; };
            act.Should().Throw<ArgumentException>()
                .WithMessage("*radius cannot be zero*");
        }
    }

    #endregion

    #region Helical Arc Tests

    public class When_parsing_helical_arc : CounterClockwiseArcCommand_Tests
    {
        public When_parsing_helical_arc() => Input = "G3 X10 Y10 Z0.2 I5 J0 F1000";

        [Test]
        public void It_should_have_helical_component()
            => Subject.HasHelicalComponent.Should().BeTrue();

        [Test]
        public void It_should_parse_Z_parameter()
            => Subject.Z.Should().Be(0.2m);

        [Test]
        public void It_should_parse_X_endpoint()
            => Subject.X.Should().Be(10);

        [Test]
        public void It_should_parse_Y_endpoint()
            => Subject.Y.Should().Be(10);

        [Test]
        public void It_should_parse_I_parameter()
            => Subject.I.Should().Be(5);

        [Test]
        public void It_should_parse_J_parameter()
            => Subject.J.Should().Be(0);
    }

    public class When_parsing_helical_arc_with_radius : CounterClockwiseArcCommand_Tests
    {
        public When_parsing_helical_arc_with_radius() => Input = "G3 X10 Y10 Z0.5 R7.071 F1000";

        [Test]
        public void It_should_have_helical_component()
            => Subject.HasHelicalComponent.Should().BeTrue();

        [Test]
        public void It_should_parse_Z_parameter()
            => Subject.Z.Should().Be(0.5m);

        [Test]
        public void It_should_use_radius_method()
            => Subject.Method.Should().Be(ArcDefinitionMethod.Radius);
    }

    public class When_parsing_planar_arc_without_Z : CounterClockwiseArcCommand_Tests
    {
        public When_parsing_planar_arc_without_Z() => Input = "G3 X10 Y10 I5 J0";

        [Test]
        public void It_should_not_have_helical_component()
            => Subject.HasHelicalComponent.Should().BeFalse();

        [Test]
        public void It_should_not_have_Z_parameter()
            => Subject.Z.Should().BeNull();
    }

    #endregion

    #region Extruding Arc Tests

    public class When_parsing_extruding_arc : CounterClockwiseArcCommand_Tests
    {
        public When_parsing_extruding_arc() => Input = "G3 X10 Y10 I5 J0 E0.5 F1000";

        [Test]
        public void It_should_be_extruding_arc()
            => Subject.IsExtrudingArc.Should().BeTrue();

        [Test]
        public void It_should_parse_E_parameter()
            => Subject.E.Should().Be(0.5m);

        [Test]
        public void It_should_parse_arc_parameters()
        {
            Subject.X.Should().Be(10);
            Subject.Y.Should().Be(10);
            Subject.I.Should().Be(5);
            Subject.J.Should().Be(0);
        }
    }

    public class When_parsing_extruding_arc_with_radius : CounterClockwiseArcCommand_Tests
    {
        public When_parsing_extruding_arc_with_radius() => Input = "G3 X10 Y10 R7.071 E1.2 F1000";

        [Test]
        public void It_should_be_extruding_arc()
            => Subject.IsExtrudingArc.Should().BeTrue();

        [Test]
        public void It_should_parse_E_parameter()
            => Subject.E.Should().Be(1.2m);

        [Test]
        public void It_should_use_radius_method()
            => Subject.Method.Should().Be(ArcDefinitionMethod.Radius);
    }

    public class When_parsing_non_extruding_arc : CounterClockwiseArcCommand_Tests
    {
        public When_parsing_non_extruding_arc() => Input = "G3 X10 Y10 I5 J0";

        [Test]
        public void It_should_not_be_extruding_arc()
            => Subject.IsExtrudingArc.Should().BeFalse();

        [Test]
        public void It_should_not_have_E_parameter()
            => Subject.E.Should().BeNull();
    }

    public class When_parsing_arc_with_zero_extrusion : CounterClockwiseArcCommand_Tests
    {
        public When_parsing_arc_with_zero_extrusion() => Input = "G3 X10 Y10 I5 J0 E0";

        [Test]
        public void It_should_not_be_extruding_arc()
            => Subject.IsExtrudingArc.Should().BeFalse();

        [Test]
        public void It_should_have_E_parameter_set_to_zero()
            => Subject.E.Should().Be(0);
    }

    #endregion

    #region Compact Format Tests

    public class When_parsing_compact_arc : CounterClockwiseArcCommand_Tests
    {
        public When_parsing_compact_arc() => Input = "G3X10Y10I5J0F1000";

        [Test]
        public void It_should_parse_all_parameters_correctly()
        {
            Subject.X.Should().Be(10);
            Subject.Y.Should().Be(10);
            Subject.I.Should().Be(5);
            Subject.J.Should().Be(0);
            Subject.Velocity.Should().Be(1000);
        }

        [Test]
        public void It_should_use_center_offset_method()
            => Subject.Method.Should().Be(ArcDefinitionMethod.CenterOffset);
    }

    public class When_parsing_compact_radius_arc : CounterClockwiseArcCommand_Tests
    {
        public When_parsing_compact_radius_arc() => Input = "G3X10Y10R7.071F1000";

        [Test]
        public void It_should_parse_all_parameters_correctly()
        {
            Subject.X.Should().Be(10);
            Subject.Y.Should().Be(10);
            Subject.R.Should().Be(7.071m);
            Subject.Velocity.Should().Be(1000);
        }

        [Test]
        public void It_should_use_radius_method()
            => Subject.Method.Should().Be(ArcDefinitionMethod.Radius);
    }

    #endregion

    #region Decimal Precision Tests

    public class When_parsing_arc_with_high_precision_values : CounterClockwiseArcCommand_Tests
    {
        public When_parsing_arc_with_high_precision_values() => Input = "G3 X10.123456 Y20.987654 I5.555555 J-3.333333 F1500.5";

        [Test]
        public void It_should_parse_high_precision_X()
            => Subject.X.Should().Be(10.123456m);

        [Test]
        public void It_should_parse_high_precision_Y()
            => Subject.Y.Should().Be(20.987654m);

        [Test]
        public void It_should_parse_high_precision_I()
            => Subject.I.Should().Be(5.555555m);

        [Test]
        public void It_should_parse_high_precision_J()
            => Subject.J.Should().Be(-3.333333m);

        [Test]
        public void It_should_parse_high_precision_F()
            => Subject.Velocity.Should().Be(1500.5m);
    }

    #endregion


    #region Human Readable String Tests

    public class When_generating_human_readable_string_for_center_offset : CounterClockwiseArcCommand_Tests
    {
        public When_generating_human_readable_string_for_center_offset() => Input = "G3 X10 Y10 I5 J0 F1000";

        [Test]
        public void It_should_include_method_type()
            => Subject.ToHumanReadableString().Should().Contain("center-offset");

        [Test]
        public void It_should_include_I_and_J_values()
            => Subject.ToHumanReadableString().Should().Contain("I:5").And.Contain("J:0");

        [Test]
        public void It_should_include_endpoint()
            => Subject.ToHumanReadableString().Should().Contain("to (10, 10,");

        [Test]
        public void It_should_include_feedrate()
            => Subject.ToHumanReadableString().Should().Contain("F:1000");
    }

    public class When_generating_human_readable_string_for_radius : CounterClockwiseArcCommand_Tests
    {
        public When_generating_human_readable_string_for_radius() => Input = "G3 X10 Y10 R7.071";

        [Test]
        public void It_should_include_method_type()
            => Subject.ToHumanReadableString().Should().Contain("radius");

        [Test]
        public void It_should_include_R_value()
            => Subject.ToHumanReadableString().Should().Contain("R:7.071");
    }

    #endregion

    #region Edge Cases

    public class When_parsing_arc_with_only_I_offset : CounterClockwiseArcCommand_Tests
    {
        public When_parsing_arc_with_only_I_offset() => Input = "G3 X10 Y10 I5";

        [Test]
        public void It_should_use_center_offset_method()
            => Subject.Method.Should().Be(ArcDefinitionMethod.CenterOffset);

        [Test]
        public void It_should_parse_I_parameter()
            => Subject.I.Should().Be(5);

        [Test]
        public void It_should_not_have_J_parameter()
            => Subject.J.Should().BeNull();
    }

    public class When_parsing_arc_with_only_J_offset : CounterClockwiseArcCommand_Tests
    {
        public When_parsing_arc_with_only_J_offset() => Input = "G3 X10 Y10 J5";

        [Test]
        public void It_should_use_center_offset_method()
            => Subject.Method.Should().Be(ArcDefinitionMethod.CenterOffset);

        [Test]
        public void It_should_parse_J_parameter()
            => Subject.J.Should().Be(5);

        [Test]
        public void It_should_not_have_I_parameter()
            => Subject.I.Should().BeNull();
    }

    public class When_parsing_arc_without_feedrate : CounterClockwiseArcCommand_Tests
    {
        public When_parsing_arc_without_feedrate() => Input = "G3 X10 Y10 I5 J0";

        [Test]
        public void It_should_not_have_velocity()
            => Subject.Velocity.Should().BeNull();

        [Test]
        public void It_should_still_parse_arc_parameters()
        {
            Subject.X.Should().Be(10);
            Subject.Y.Should().Be(10);
            Subject.I.Should().Be(5);
            Subject.J.Should().Be(0);
        }
    }

    #endregion
}
