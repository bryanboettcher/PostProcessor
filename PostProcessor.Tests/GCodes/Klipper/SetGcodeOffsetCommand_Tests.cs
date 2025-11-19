using System;
using FluentAssertions;
using NUnit.Framework;
using PostProcessor.Core.GCodes.Klipper;

namespace PostProcessor.Tests.GCodes.Klipper;

[TestFixture]
public class SetGcodeOffsetCommand_Tests
{
    protected Lazy<SetGcodeOffsetCommand> Subject;

    #region Basic Parameter Parsing - Single Axes

    public class When_parsing_x_offset_only : SetGcodeOffsetCommand_Tests
    {
        public When_parsing_x_offset_only()
        {
            Subject = new(() => new SetGcodeOffsetCommand("SET_GCODE_OFFSET X=1.0"));
        }

        [Test]
        public void It_should_parse_command_name()
            => Subject.Value.CommandName.Should().Be("SET_GCODE_OFFSET");

        [Test]
        public void It_should_parse_x_parameter()
            => Subject.Value.X.Should().Be(1.0m);

        [Test]
        public void It_should_have_null_y()
            => Subject.Value.Y.Should().BeNull();

        [Test]
        public void It_should_have_null_z()
            => Subject.Value.Z.Should().BeNull();

        [Test]
        public void It_should_preserve_original_statement()
            => Subject.Value.OriginalStatement.Should().Be("SET_GCODE_OFFSET X=1.0");

        [Test]
        public void It_should_have_one_parameter()
            => Subject.Value.Parameters.Should().HaveCount(1);
    }

    public class When_parsing_y_offset_only : SetGcodeOffsetCommand_Tests
    {
        public When_parsing_y_offset_only()
        {
            Subject = new(() => new SetGcodeOffsetCommand("SET_GCODE_OFFSET Y=-0.5"));
        }

        [Test]
        public void It_should_parse_y_parameter()
            => Subject.Value.Y.Should().Be(-0.5m);

        [Test]
        public void It_should_have_null_x()
            => Subject.Value.X.Should().BeNull();

        [Test]
        public void It_should_have_null_z()
            => Subject.Value.Z.Should().BeNull();

        [Test]
        public void It_should_have_one_parameter()
            => Subject.Value.Parameters.Should().HaveCount(1);
    }

    public class When_parsing_z_offset_only : SetGcodeOffsetCommand_Tests
    {
        public When_parsing_z_offset_only()
        {
            Subject = new(() => new SetGcodeOffsetCommand("SET_GCODE_OFFSET Z=0.1"));
        }

        [Test]
        public void It_should_parse_z_parameter()
            => Subject.Value.Z.Should().Be(0.1m);

        [Test]
        public void It_should_have_null_x()
            => Subject.Value.X.Should().BeNull();

        [Test]
        public void It_should_have_null_y()
            => Subject.Value.Y.Should().BeNull();

        [Test]
        public void It_should_have_one_parameter()
            => Subject.Value.Parameters.Should().HaveCount(1);
    }

    #endregion

    #region Basic Parameter Parsing - Multiple Axes

    public class When_parsing_x_and_y_offsets : SetGcodeOffsetCommand_Tests
    {
        public When_parsing_x_and_y_offsets()
        {
            Subject = new(() => new SetGcodeOffsetCommand("SET_GCODE_OFFSET X=1.0 Y=-0.5"));
        }

        [Test]
        public void It_should_parse_x_parameter()
            => Subject.Value.X.Should().Be(1.0m);

        [Test]
        public void It_should_parse_y_parameter()
            => Subject.Value.Y.Should().Be(-0.5m);

        [Test]
        public void It_should_have_null_z()
            => Subject.Value.Z.Should().BeNull();

        [Test]
        public void It_should_have_two_parameters()
            => Subject.Value.Parameters.Should().HaveCount(2);
    }

    public class When_parsing_x_and_z_offsets : SetGcodeOffsetCommand_Tests
    {
        public When_parsing_x_and_z_offsets()
        {
            Subject = new(() => new SetGcodeOffsetCommand("SET_GCODE_OFFSET X=1.0 Z=0.1"));
        }

        [Test]
        public void It_should_parse_x_parameter()
            => Subject.Value.X.Should().Be(1.0m);

        [Test]
        public void It_should_have_null_y()
            => Subject.Value.Y.Should().BeNull();

        [Test]
        public void It_should_parse_z_parameter()
            => Subject.Value.Z.Should().Be(0.1m);
    }

    public class When_parsing_y_and_z_offsets : SetGcodeOffsetCommand_Tests
    {
        public When_parsing_y_and_z_offsets()
        {
            Subject = new(() => new SetGcodeOffsetCommand("SET_GCODE_OFFSET Y=-0.5 Z=0.1"));
        }

        [Test]
        public void It_should_have_null_x()
            => Subject.Value.X.Should().BeNull();

        [Test]
        public void It_should_parse_y_parameter()
            => Subject.Value.Y.Should().Be(-0.5m);

        [Test]
        public void It_should_parse_z_parameter()
            => Subject.Value.Z.Should().Be(0.1m);
    }

    public class When_parsing_all_three_offsets : SetGcodeOffsetCommand_Tests
    {
        public When_parsing_all_three_offsets()
        {
            Subject = new(() => new SetGcodeOffsetCommand("SET_GCODE_OFFSET X=1.0 Y=-0.5 Z=0.1"));
        }

        [Test]
        public void It_should_parse_x_parameter()
            => Subject.Value.X.Should().Be(1.0m);

        [Test]
        public void It_should_parse_y_parameter()
            => Subject.Value.Y.Should().Be(-0.5m);

        [Test]
        public void It_should_parse_z_parameter()
            => Subject.Value.Z.Should().Be(0.1m);

        [Test]
        public void It_should_have_three_parameters()
            => Subject.Value.Parameters.Should().HaveCount(3);

        [Test]
        public void It_should_preserve_original_statement()
            => Subject.Value.OriginalStatement.Should().Be("SET_GCODE_OFFSET X=1.0 Y=-0.5 Z=0.1");
    }

    #endregion

    #region Positive and Negative Values

    public class When_parsing_positive_offsets : SetGcodeOffsetCommand_Tests
    {
        public When_parsing_positive_offsets()
        {
            Subject = new(() => new SetGcodeOffsetCommand("SET_GCODE_OFFSET X=1.5 Y=2.5 Z=0.5"));
        }

        [Test]
        public void It_should_parse_positive_x()
            => Subject.Value.X.Should().Be(1.5m);

        [Test]
        public void It_should_parse_positive_y()
            => Subject.Value.Y.Should().Be(2.5m);

        [Test]
        public void It_should_parse_positive_z()
            => Subject.Value.Z.Should().Be(0.5m);
    }

    public class When_parsing_negative_offsets : SetGcodeOffsetCommand_Tests
    {
        public When_parsing_negative_offsets()
        {
            Subject = new(() => new SetGcodeOffsetCommand("SET_GCODE_OFFSET X=-1.5 Y=-2.5 Z=-0.5"));
        }

        [Test]
        public void It_should_parse_negative_x()
            => Subject.Value.X.Should().Be(-1.5m);

        [Test]
        public void It_should_parse_negative_y()
            => Subject.Value.Y.Should().Be(-2.5m);

        [Test]
        public void It_should_parse_negative_z()
            => Subject.Value.Z.Should().Be(-0.5m);
    }

    public class When_parsing_mixed_sign_offsets : SetGcodeOffsetCommand_Tests
    {
        public When_parsing_mixed_sign_offsets()
        {
            Subject = new(() => new SetGcodeOffsetCommand("SET_GCODE_OFFSET X=1.0 Y=-0.5 Z=0.1"));
        }

        [Test]
        public void It_should_parse_positive_x()
            => Subject.Value.X.Should().Be(1.0m);

        [Test]
        public void It_should_parse_negative_y()
            => Subject.Value.Y.Should().Be(-0.5m);

        [Test]
        public void It_should_parse_positive_z()
            => Subject.Value.Z.Should().Be(0.1m);
    }

    #endregion

    #region MOVE Parameter

    public class When_parsing_with_move_parameter_one : SetGcodeOffsetCommand_Tests
    {
        public When_parsing_with_move_parameter_one()
        {
            Subject = new(() => new SetGcodeOffsetCommand("SET_GCODE_OFFSET X=1.0 MOVE=1"));
        }

        [Test]
        public void It_should_parse_x_parameter()
            => Subject.Value.X.Should().Be(1.0m);

        [Test]
        public void It_should_parse_move_parameter()
            => Subject.Value.Move.Should().Be(1);

        [Test]
        public void It_should_have_null_move_speed()
            => Subject.Value.MoveSpeed.Should().BeNull();

        [Test]
        public void It_should_have_two_parameters()
            => Subject.Value.Parameters.Should().HaveCount(2);
    }

    public class When_parsing_with_move_parameter_zero : SetGcodeOffsetCommand_Tests
    {
        public When_parsing_with_move_parameter_zero()
        {
            Subject = new(() => new SetGcodeOffsetCommand("SET_GCODE_OFFSET X=1.0 MOVE=0"));
        }

        [Test]
        public void It_should_parse_move_parameter()
            => Subject.Value.Move.Should().Be(0);

        [Test]
        public void It_should_indicate_no_move_in_output()
            => Subject.Value.ToHumanReadableString().Should().Contain("without move");
    }

    #endregion

    #region MOVE_SPEED Parameter

    public class When_parsing_with_move_and_move_speed : SetGcodeOffsetCommand_Tests
    {
        public When_parsing_with_move_and_move_speed()
        {
            Subject = new(() => new SetGcodeOffsetCommand("SET_GCODE_OFFSET X=1.0 Y=-0.5 Z=0.1 MOVE=1 MOVE_SPEED=100"));
        }

        [Test]
        public void It_should_parse_x_parameter()
            => Subject.Value.X.Should().Be(1.0m);

        [Test]
        public void It_should_parse_y_parameter()
            => Subject.Value.Y.Should().Be(-0.5m);

        [Test]
        public void It_should_parse_z_parameter()
            => Subject.Value.Z.Should().Be(0.1m);

        [Test]
        public void It_should_parse_move_parameter()
            => Subject.Value.Move.Should().Be(1);

        [Test]
        public void It_should_parse_move_speed_parameter()
            => Subject.Value.MoveSpeed.Should().Be(100m);

        [Test]
        public void It_should_have_five_parameters()
            => Subject.Value.Parameters.Should().HaveCount(5);
    }

    public class When_parsing_with_move_speed_and_move_is_zero : SetGcodeOffsetCommand_Tests
    {
        public When_parsing_with_move_speed_and_move_is_zero()
        {
            Subject = new(() => new SetGcodeOffsetCommand("SET_GCODE_OFFSET X=1.0 MOVE=0 MOVE_SPEED=100"));
        }

        [Test]
        public void It_should_parse_move_speed_parameter()
            => Subject.Value.MoveSpeed.Should().Be(100m);

        [Test]
        public void It_should_parse_move_as_zero()
            => Subject.Value.Move.Should().Be(0);

        [Test]
        public void It_should_not_include_speed_in_output_when_move_is_zero()
            => Subject.Value.ToHumanReadableString().Should().NotContain("mm/min");
    }

    public class When_parsing_with_various_move_speeds : SetGcodeOffsetCommand_Tests
    {
        [Test]
        public void It_should_parse_move_speed_50()
        {
            var cmd = new SetGcodeOffsetCommand("SET_GCODE_OFFSET X=1.0 MOVE=1 MOVE_SPEED=50");
            cmd.MoveSpeed.Should().Be(50m);
        }

        [Test]
        public void It_should_parse_move_speed_150()
        {
            var cmd = new SetGcodeOffsetCommand("SET_GCODE_OFFSET X=1.0 MOVE=1 MOVE_SPEED=150");
            cmd.MoveSpeed.Should().Be(150m);
        }

        [Test]
        public void It_should_parse_move_speed_as_decimal()
        {
            var cmd = new SetGcodeOffsetCommand("SET_GCODE_OFFSET X=1.0 MOVE=1 MOVE_SPEED=75.5");
            cmd.MoveSpeed.Should().Be(75.5m);
        }
    }

    #endregion

    #region Decimal Precision

    public class When_parsing_with_high_precision_decimals : SetGcodeOffsetCommand_Tests
    {
        public When_parsing_with_high_precision_decimals()
        {
            Subject = new(() => new SetGcodeOffsetCommand("SET_GCODE_OFFSET X=1.23456 Y=-0.98765 Z=0.11111"));
        }

        [Test]
        public void It_should_preserve_x_precision()
            => Subject.Value.X.Should().Be(1.23456m);

        [Test]
        public void It_should_preserve_y_precision()
            => Subject.Value.Y.Should().Be(-0.98765m);

        [Test]
        public void It_should_preserve_z_precision()
            => Subject.Value.Z.Should().Be(0.11111m);
    }

    public class When_parsing_very_small_decimals : SetGcodeOffsetCommand_Tests
    {
        public When_parsing_very_small_decimals()
        {
            Subject = new(() => new SetGcodeOffsetCommand("SET_GCODE_OFFSET X=0.001 Y=0.0001 Z=0.00001"));
        }

        [Test]
        public void It_should_parse_small_x()
            => Subject.Value.X.Should().Be(0.001m);

        [Test]
        public void It_should_parse_smaller_y()
            => Subject.Value.Y.Should().Be(0.0001m);

        [Test]
        public void It_should_parse_smallest_z()
            => Subject.Value.Z.Should().Be(0.00001m);
    }

    public class When_parsing_zero_offsets : SetGcodeOffsetCommand_Tests
    {
        public When_parsing_zero_offsets()
        {
            Subject = new(() => new SetGcodeOffsetCommand("SET_GCODE_OFFSET X=0.0 Y=0.0 Z=0.0"));
        }

        [Test]
        public void It_should_parse_x_as_zero()
            => Subject.Value.X.Should().Be(0.0m);

        [Test]
        public void It_should_parse_y_as_zero()
            => Subject.Value.Y.Should().Be(0.0m);

        [Test]
        public void It_should_parse_z_as_zero()
            => Subject.Value.Z.Should().Be(0.0m);
    }

    #endregion

    #region ToHumanReadableString

    public class When_generating_human_readable_with_all_offsets : SetGcodeOffsetCommand_Tests
    {
        public When_generating_human_readable_with_all_offsets()
        {
            Subject = new(() => new SetGcodeOffsetCommand("SET_GCODE_OFFSET X=1.0 Y=-0.5 Z=0.1"));
        }

        [Test]
        public void It_should_include_klipper_indicator()
            => Subject.Value.ToHumanReadableString().Should().Contain("(klipper)");

        [Test]
        public void It_should_include_x_offset()
            => Subject.Value.ToHumanReadableString().Should().Contain("X=");

        [Test]
        public void It_should_include_y_offset()
            => Subject.Value.ToHumanReadableString().Should().Contain("Y=");

        [Test]
        public void It_should_include_z_offset()
            => Subject.Value.ToHumanReadableString().Should().Contain("Z=");

        [Test]
        public void It_should_contain_set_gcode_offset()
            => Subject.Value.ToHumanReadableString().Should().Contain("Set GCode Offset");
    }

    public class When_generating_human_readable_with_x_only : SetGcodeOffsetCommand_Tests
    {
        public When_generating_human_readable_with_x_only()
        {
            Subject = new(() => new SetGcodeOffsetCommand("SET_GCODE_OFFSET X=1.5"));
        }

        [Test]
        public void It_should_include_x_value()
            => Subject.Value.ToHumanReadableString().Should().Contain("X=1.500");

        [Test]
        public void It_should_not_include_y()
            => Subject.Value.ToHumanReadableString().Should().NotContain("Y=");

        [Test]
        public void It_should_not_include_z()
            => Subject.Value.ToHumanReadableString().Should().NotContain("Z=");
    }

    public class When_generating_human_readable_with_move : SetGcodeOffsetCommand_Tests
    {
        public When_generating_human_readable_with_move()
        {
            Subject = new(() => new SetGcodeOffsetCommand("SET_GCODE_OFFSET X=1.0 MOVE=1"));
        }

        [Test]
        public void It_should_include_and_move()
            => Subject.Value.ToHumanReadableString().Should().Contain("and move");

        [Test]
        public void It_should_not_include_speed_without_move_speed()
            => Subject.Value.ToHumanReadableString().Should().NotContain("mm/min");
    }

    public class When_generating_human_readable_with_move_and_speed : SetGcodeOffsetCommand_Tests
    {
        public When_generating_human_readable_with_move_and_speed()
        {
            Subject = new(() => new SetGcodeOffsetCommand("SET_GCODE_OFFSET X=1.0 Y=-0.5 MOVE=1 MOVE_SPEED=100"));
        }

        [Test]
        public void It_should_include_offset_info()
            => Subject.Value.ToHumanReadableString().Should().Contain("X=");

        [Test]
        public void It_should_include_move_action()
            => Subject.Value.ToHumanReadableString().Should().Contain("and move");

        [Test]
        public void It_should_include_speed_value()
            => Subject.Value.ToHumanReadableString().Should().Contain("100");

        [Test]
        public void It_should_include_speed_units()
            => Subject.Value.ToHumanReadableString().Should().Contain("mm/min");
    }

    public class When_generating_human_readable_without_move_parameter : SetGcodeOffsetCommand_Tests
    {
        public When_generating_human_readable_without_move_parameter()
        {
            Subject = new(() => new SetGcodeOffsetCommand("SET_GCODE_OFFSET X=1.0 Y=-0.5 Z=0.1"));
        }

        [Test]
        public void It_should_not_include_move_action()
            => Subject.Value.ToHumanReadableString().Should().NotContain("and move");

        [Test]
        public void It_should_not_include_without_move()
            => Subject.Value.ToHumanReadableString().Should().NotContain("without move");
    }

    public class When_generating_human_readable_with_no_parameters : SetGcodeOffsetCommand_Tests
    {
        public When_generating_human_readable_with_no_parameters()
        {
            Subject = new(() => new SetGcodeOffsetCommand("SET_GCODE_OFFSET"));
        }

        [Test]
        public void It_should_show_minimal_info()
            => Subject.Value.ToHumanReadableString().Should().Be("(klipper) SET_GCODE_OFFSET");
    }

    #endregion

    #region Missing Parameters Edge Cases

    public class When_parsing_command_with_no_parameters : SetGcodeOffsetCommand_Tests
    {
        public When_parsing_command_with_no_parameters()
        {
            Subject = new(() => new SetGcodeOffsetCommand("SET_GCODE_OFFSET"));
        }

        [Test]
        public void It_should_have_null_x()
            => Subject.Value.X.Should().BeNull();

        [Test]
        public void It_should_have_null_y()
            => Subject.Value.Y.Should().BeNull();

        [Test]
        public void It_should_have_null_z()
            => Subject.Value.Z.Should().BeNull();

        [Test]
        public void It_should_have_null_move()
            => Subject.Value.Move.Should().BeNull();

        [Test]
        public void It_should_have_null_move_speed()
            => Subject.Value.MoveSpeed.Should().BeNull();

        [Test]
        public void It_should_have_no_parameters()
            => Subject.Value.Parameters.Should().BeEmpty();
    }

    #endregion

    #region Case-Insensitive Parameter Access

    public class When_parsing_with_lowercase_parameter_keys : SetGcodeOffsetCommand_Tests
    {
        public When_parsing_with_lowercase_parameter_keys()
        {
            Subject = new(() => new SetGcodeOffsetCommand("SET_GCODE_OFFSET x=1.0 y=-0.5 z=0.1"));
        }

        [Test]
        public void It_should_parse_lowercase_x()
            => Subject.Value.X.Should().Be(1.0m);

        [Test]
        public void It_should_parse_lowercase_y()
            => Subject.Value.Y.Should().Be(-0.5m);

        [Test]
        public void It_should_parse_lowercase_z()
            => Subject.Value.Z.Should().Be(0.1m);
    }

    public class When_parsing_with_mixed_case_parameter_keys : SetGcodeOffsetCommand_Tests
    {
        public When_parsing_with_mixed_case_parameter_keys()
        {
            Subject = new(() => new SetGcodeOffsetCommand("SET_GCODE_OFFSET X=1.0 y=-0.5 Z=0.1 move=1 MOVE_SPEED=100"));
        }

        [Test]
        public void It_should_parse_uppercase_x()
            => Subject.Value.X.Should().Be(1.0m);

        [Test]
        public void It_should_parse_lowercase_y()
            => Subject.Value.Y.Should().Be(-0.5m);

        [Test]
        public void It_should_parse_uppercase_z()
            => Subject.Value.Z.Should().Be(0.1m);

        [Test]
        public void It_should_parse_lowercase_move()
            => Subject.Value.Move.Should().Be(1);

        [Test]
        public void It_should_parse_mixed_case_move_speed()
            => Subject.Value.MoveSpeed.Should().Be(100m);
    }

    #endregion

    #region Whitespace Handling

    public class When_parsing_with_extra_spaces : SetGcodeOffsetCommand_Tests
    {
        public When_parsing_with_extra_spaces()
        {
            Subject = new(() => new SetGcodeOffsetCommand("SET_GCODE_OFFSET  X=1.0   Y=-0.5  Z=0.1"));
        }

        [Test]
        public void It_should_parse_x_correctly()
            => Subject.Value.X.Should().Be(1.0m);

        [Test]
        public void It_should_parse_y_correctly()
            => Subject.Value.Y.Should().Be(-0.5m);

        [Test]
        public void It_should_parse_z_correctly()
            => Subject.Value.Z.Should().Be(0.1m);

        [Test]
        public void It_should_handle_multiple_spaces()
            => Subject.Value.Parameters.Should().HaveCount(3);
    }

    public class When_parsing_with_leading_trailing_spaces : SetGcodeOffsetCommand_Tests
    {
        public When_parsing_with_leading_trailing_spaces()
        {
            Subject = new(() => new SetGcodeOffsetCommand("  SET_GCODE_OFFSET X=1.0 Y=-0.5 Z=0.1  "));
        }

        [Test]
        public void It_should_parse_x_correctly()
            => Subject.Value.X.Should().Be(1.0m);

        [Test]
        public void It_should_parse_y_correctly()
            => Subject.Value.Y.Should().Be(-0.5m);

        [Test]
        public void It_should_parse_z_correctly()
            => Subject.Value.Z.Should().Be(0.1m);

        [Test]
        public void It_should_trim_command_name()
            => Subject.Value.CommandName.Should().Be("SET_GCODE_OFFSET");
    }

    #endregion

    #region Comment Preservation

    public class When_parsing_with_trailing_comment : SetGcodeOffsetCommand_Tests
    {
        public When_parsing_with_trailing_comment()
        {
            Subject = new(() => new SetGcodeOffsetCommand("SET_GCODE_OFFSET X=1.0 Y=-0.5 Z=0.1 ; bed offset adjustment"));
        }

        [Test]
        public void It_should_parse_x_correctly()
            => Subject.Value.X.Should().Be(1.0m);

        [Test]
        public void It_should_parse_y_correctly()
            => Subject.Value.Y.Should().Be(-0.5m);

        [Test]
        public void It_should_parse_z_correctly()
            => Subject.Value.Z.Should().Be(0.1m);

        [Test]
        public void It_should_not_include_comment_as_parameter()
            => Subject.Value.Parameters.Should().HaveCount(3);

        [Test]
        public void It_should_preserve_original_statement_with_comment()
            => Subject.Value.OriginalStatement.Should().Contain("; bed offset adjustment");
    }

    #endregion

    #region BaseKlipperCommand Constructor

    public class When_creating_from_base_klipper_command : SetGcodeOffsetCommand_Tests
    {
        public When_creating_from_base_klipper_command()
        {
            var baseCommand = new BaseKlipperCommand("SET_GCODE_OFFSET X=1.0 Y=-0.5 Z=0.1 MOVE=1 MOVE_SPEED=100");
            Subject = new(() => new SetGcodeOffsetCommand(baseCommand));
        }

        [Test]
        public void It_should_parse_x_correctly()
            => Subject.Value.X.Should().Be(1.0m);

        [Test]
        public void It_should_parse_y_correctly()
            => Subject.Value.Y.Should().Be(-0.5m);

        [Test]
        public void It_should_parse_z_correctly()
            => Subject.Value.Z.Should().Be(0.1m);

        [Test]
        public void It_should_parse_move_correctly()
            => Subject.Value.Move.Should().Be(1);

        [Test]
        public void It_should_parse_move_speed_correctly()
            => Subject.Value.MoveSpeed.Should().Be(100m);

        [Test]
        public void It_should_preserve_original_statement()
            => Subject.Value.OriginalStatement.Should().Be("SET_GCODE_OFFSET X=1.0 Y=-0.5 Z=0.1 MOVE=1 MOVE_SPEED=100");
    }

    #endregion

    #region Parameter Order Independence

    public class When_parsing_parameters_in_different_order : SetGcodeOffsetCommand_Tests
    {
        [Test]
        public void It_should_parse_x_y_z_order()
        {
            var cmd = new SetGcodeOffsetCommand("SET_GCODE_OFFSET X=1.0 Y=2.0 Z=3.0");
            cmd.X.Should().Be(1.0m);
            cmd.Y.Should().Be(2.0m);
            cmd.Z.Should().Be(3.0m);
        }

        [Test]
        public void It_should_parse_z_y_x_order()
        {
            var cmd = new SetGcodeOffsetCommand("SET_GCODE_OFFSET Z=3.0 Y=2.0 X=1.0");
            cmd.X.Should().Be(1.0m);
            cmd.Y.Should().Be(2.0m);
            cmd.Z.Should().Be(3.0m);
        }

        [Test]
        public void It_should_parse_y_x_z_order()
        {
            var cmd = new SetGcodeOffsetCommand("SET_GCODE_OFFSET Y=2.0 X=1.0 Z=3.0");
            cmd.X.Should().Be(1.0m);
            cmd.Y.Should().Be(2.0m);
            cmd.Z.Should().Be(3.0m);
        }

        [Test]
        public void It_should_parse_with_move_and_speed_in_different_positions()
        {
            var cmd = new SetGcodeOffsetCommand("SET_GCODE_OFFSET MOVE=1 X=1.0 MOVE_SPEED=100 Y=-0.5");
            cmd.X.Should().Be(1.0m);
            cmd.Y.Should().Be(-0.5m);
            cmd.Move.Should().Be(1);
            cmd.MoveSpeed.Should().Be(100m);
        }
    }

    #endregion

    #region Large Offset Values

    public class When_parsing_large_offset_values : SetGcodeOffsetCommand_Tests
    {
        public When_parsing_large_offset_values()
        {
            Subject = new(() => new SetGcodeOffsetCommand("SET_GCODE_OFFSET X=100.5 Y=-50.25 Z=25.75"));
        }

        [Test]
        public void It_should_parse_large_positive_x()
            => Subject.Value.X.Should().Be(100.5m);

        [Test]
        public void It_should_parse_large_negative_y()
            => Subject.Value.Y.Should().Be(-50.25m);

        [Test]
        public void It_should_parse_moderate_positive_z()
            => Subject.Value.Z.Should().Be(25.75m);
    }

    #endregion
}
