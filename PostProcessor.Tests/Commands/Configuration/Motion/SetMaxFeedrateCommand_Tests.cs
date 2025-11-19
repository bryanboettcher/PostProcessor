using FluentAssertions;
using NUnit.Framework;
using PostProcessor.Core.GCodes.Configuration.Motion;
using PostProcessor.Core.GCodes.Core;

#pragma warning disable CS8600 // Converting null literal or possible null value to non-nullable type.
#pragma warning disable CS8602 // Dereference of a possibly null reference.

namespace PostProcessor.Tests.Commands.Configuration.Motion;

[TestFixture]
public class SetMaxFeedrateCommand_Tests
{
    protected ExtendedCommandGCode Input;
    protected SetMaxFeedrateCommand Subject;

    [SetUp]
    public void Because() => Subject = new SetMaxFeedrateCommand(Input);

    public class When_parsing_M203_with_all_parameters : SetMaxFeedrateCommand_Tests
    {
        public When_parsing_M203_with_all_parameters()
        {
            Input = new ExtendedCommandGCode("M203 X500 Y500 Z10 E50");
        }

        [Test]
        public void It_should_parse_X_parameter() => Subject.X.Should().Be(500);

        [Test]
        public void It_should_parse_Y_parameter() => Subject.Y.Should().Be(500);

        [Test]
        public void It_should_parse_Z_parameter() => Subject.Z.Should().Be(10);

        [Test]
        public void It_should_parse_E_parameter() => Subject.E.Should().Be(50);
    }

    public class When_parsing_M203_with_only_X : SetMaxFeedrateCommand_Tests
    {
        public When_parsing_M203_with_only_X()
        {
            Input = new ExtendedCommandGCode("M203 X300");
        }

        [Test]
        public void It_should_parse_X_parameter() => Subject.X.Should().Be(300);

        [Test]
        public void It_should_not_have_Y_parameter() => Subject.Y.Should().BeNull();

        [Test]
        public void It_should_not_have_Z_parameter() => Subject.Z.Should().BeNull();

        [Test]
        public void It_should_not_have_E_parameter() => Subject.E.Should().BeNull();
    }

    public class When_parsing_M203_with_only_Y : SetMaxFeedrateCommand_Tests
    {
        public When_parsing_M203_with_only_Y()
        {
            Input = new ExtendedCommandGCode("M203 Y400");
        }

        [Test]
        public void It_should_have_Y_parameter() => Subject.Y.Should().Be(400);

        [Test]
        public void It_should_not_have_X_parameter() => Subject.X.Should().BeNull();

        [Test]
        public void It_should_not_have_Z_parameter() => Subject.Z.Should().BeNull();

        [Test]
        public void It_should_not_have_E_parameter() => Subject.E.Should().BeNull();
    }

    public class When_parsing_M203_with_only_Z : SetMaxFeedrateCommand_Tests
    {
        public When_parsing_M203_with_only_Z()
        {
            Input = new ExtendedCommandGCode("M203 Z12");
        }

        [Test]
        public void It_should_have_Z_parameter() => Subject.Z.Should().Be(12);

        [Test]
        public void It_should_not_have_X_parameter() => Subject.X.Should().BeNull();

        [Test]
        public void It_should_not_have_Y_parameter() => Subject.Y.Should().BeNull();

        [Test]
        public void It_should_not_have_E_parameter() => Subject.E.Should().BeNull();
    }

    public class When_parsing_M203_with_only_E : SetMaxFeedrateCommand_Tests
    {
        public When_parsing_M203_with_only_E()
        {
            Input = new ExtendedCommandGCode("M203 E60");
        }

        [Test]
        public void It_should_have_E_parameter() => Subject.E.Should().Be(60);

        [Test]
        public void It_should_not_have_X_parameter() => Subject.X.Should().BeNull();

        [Test]
        public void It_should_not_have_Y_parameter() => Subject.Y.Should().BeNull();

        [Test]
        public void It_should_not_have_Z_parameter() => Subject.Z.Should().BeNull();
    }

    public class When_parsing_M203_with_X_and_Y : SetMaxFeedrateCommand_Tests
    {
        public When_parsing_M203_with_X_and_Y()
        {
            Input = new ExtendedCommandGCode("M203 X500 Y500");
        }

        [Test]
        public void It_should_parse_X_parameter() => Subject.X.Should().Be(500);

        [Test]
        public void It_should_parse_Y_parameter() => Subject.Y.Should().Be(500);

        [Test]
        public void It_should_not_have_Z_parameter() => Subject.Z.Should().BeNull();

        [Test]
        public void It_should_not_have_E_parameter() => Subject.E.Should().BeNull();
    }

    public class When_parsing_M203_with_Z_and_E : SetMaxFeedrateCommand_Tests
    {
        public When_parsing_M203_with_Z_and_E()
        {
            Input = new ExtendedCommandGCode("M203 Z15 E75");
        }

        [Test]
        public void It_should_parse_Z_parameter() => Subject.Z.Should().Be(15);

        [Test]
        public void It_should_parse_E_parameter() => Subject.E.Should().Be(75);

        [Test]
        public void It_should_not_have_X_parameter() => Subject.X.Should().BeNull();

        [Test]
        public void It_should_not_have_Y_parameter() => Subject.Y.Should().BeNull();
    }

    public class When_parsing_M203_with_decimal_values : SetMaxFeedrateCommand_Tests
    {
        public When_parsing_M203_with_decimal_values()
        {
            Input = new ExtendedCommandGCode("M203 X123.45 Y234.56 Z8.75 E45.5");
        }

        [Test]
        public void It_should_parse_X_as_decimal() => Subject.X.Should().Be(123.45m);

        [Test]
        public void It_should_parse_Y_as_decimal() => Subject.Y.Should().Be(234.56m);

        [Test]
        public void It_should_parse_Z_as_decimal() => Subject.Z.Should().Be(8.75m);

        [Test]
        public void It_should_parse_E_as_decimal() => Subject.E.Should().Be(45.5m);
    }

    public class When_parsing_M203_with_zero_values : SetMaxFeedrateCommand_Tests
    {
        public When_parsing_M203_with_zero_values()
        {
            Input = new ExtendedCommandGCode("M203 X0 Y0 Z0 E0");
        }

        [Test]
        public void It_should_parse_X_as_zero() => Subject.X.Should().Be(0);

        [Test]
        public void It_should_parse_Y_as_zero() => Subject.Y.Should().Be(0);

        [Test]
        public void It_should_parse_Z_as_zero() => Subject.Z.Should().Be(0);

        [Test]
        public void It_should_parse_E_as_zero() => Subject.E.Should().Be(0);
    }

    public class When_parsing_M203_with_mixed_case_X : SetMaxFeedrateCommand_Tests
    {
        public When_parsing_M203_with_mixed_case_X()
        {
            Input = new ExtendedCommandGCode("M203 x600");
        }

        [Test]
        public void It_should_parse_lowercase_x() => Subject.X.Should().Be(600);
    }

    public class When_parsing_M203_with_mixed_case_Y : SetMaxFeedrateCommand_Tests
    {
        public When_parsing_M203_with_mixed_case_Y()
        {
            Input = new ExtendedCommandGCode("M203 y700");
        }

        [Test]
        public void It_should_parse_lowercase_y() => Subject.Y.Should().Be(700);
    }

    public class When_parsing_M203_with_mixed_case_Z : SetMaxFeedrateCommand_Tests
    {
        public When_parsing_M203_with_mixed_case_Z()
        {
            Input = new ExtendedCommandGCode("M203 z20");
        }

        [Test]
        public void It_should_parse_lowercase_z() => Subject.Z.Should().Be(20);
    }

    public class When_parsing_M203_with_mixed_case_E : SetMaxFeedrateCommand_Tests
    {
        public When_parsing_M203_with_mixed_case_E()
        {
            Input = new ExtendedCommandGCode("M203 e80");
        }

        [Test]
        public void It_should_parse_lowercase_e() => Subject.E.Should().Be(80);
    }

    public class When_parsing_M203_with_no_spaces : SetMaxFeedrateCommand_Tests
    {
        public When_parsing_M203_with_no_spaces()
        {
            Input = new ExtendedCommandGCode("M203X500Y500Z10E50");
        }

        [Test]
        public void It_should_parse_X_parameter() => Subject.X.Should().Be(500);

        [Test]
        public void It_should_parse_Y_parameter() => Subject.Y.Should().Be(500);

        [Test]
        public void It_should_parse_Z_parameter() => Subject.Z.Should().Be(10);

        [Test]
        public void It_should_parse_E_parameter() => Subject.E.Should().Be(50);
    }

    public class When_parsing_M203_with_mixed_spacing : SetMaxFeedrateCommand_Tests
    {
        public When_parsing_M203_with_mixed_spacing()
        {
            Input = new ExtendedCommandGCode("M203  X500   Y500 Z10E50");
        }

        [Test]
        public void It_should_parse_X_parameter() => Subject.X.Should().Be(500);

        [Test]
        public void It_should_parse_Y_parameter() => Subject.Y.Should().Be(500);

        [Test]
        public void It_should_parse_Z_parameter() => Subject.Z.Should().Be(10);

        [Test]
        public void It_should_parse_E_parameter() => Subject.E.Should().Be(50);
    }

    public class When_parsing_M203_with_trailing_comment : SetMaxFeedrateCommand_Tests
    {
        public When_parsing_M203_with_trailing_comment()
        {
            Input = new ExtendedCommandGCode("M203 X500 Y500 ; set max feedrates");
        }

        [Test]
        public void It_should_parse_X_parameter() => Subject.X.Should().Be(500);

        [Test]
        public void It_should_parse_Y_parameter() => Subject.Y.Should().Be(500);

        [Test]
        public void It_should_not_parse_comment_as_parameter() => Subject.Z.Should().BeNull();
    }

    public class When_parsing_M203_with_comment_only : SetMaxFeedrateCommand_Tests
    {
        public When_parsing_M203_with_comment_only()
        {
            Input = new ExtendedCommandGCode("M203 ; comment without parameters");
        }

        [Test]
        public void It_should_not_have_X_parameter() => Subject.X.Should().BeNull();

        [Test]
        public void It_should_not_have_Y_parameter() => Subject.Y.Should().BeNull();

        [Test]
        public void It_should_not_have_Z_parameter() => Subject.Z.Should().BeNull();

        [Test]
        public void It_should_not_have_E_parameter() => Subject.E.Should().BeNull();
    }

    public class When_parsing_M203_with_no_parameters : SetMaxFeedrateCommand_Tests
    {
        public When_parsing_M203_with_no_parameters()
        {
            Input = new ExtendedCommandGCode("M203");
        }

        [Test]
        public void It_should_not_have_X_parameter() => Subject.X.Should().BeNull();

        [Test]
        public void It_should_not_have_Y_parameter() => Subject.Y.Should().BeNull();

        [Test]
        public void It_should_not_have_Z_parameter() => Subject.Z.Should().BeNull();

        [Test]
        public void It_should_not_have_E_parameter() => Subject.E.Should().BeNull();
    }

    public class When_parsing_M203_with_typical_cartesian_values : SetMaxFeedrateCommand_Tests
    {
        public When_parsing_M203_with_typical_cartesian_values()
        {
            Input = new ExtendedCommandGCode("M203 X300 Y300 Z5");
        }

        [Test]
        public void It_should_parse_typical_X_feedrate() => Subject.X.Should().Be(300);

        [Test]
        public void It_should_parse_typical_Y_feedrate() => Subject.Y.Should().Be(300);

        [Test]
        public void It_should_parse_typical_Z_feedrate() => Subject.Z.Should().Be(5);
    }

    public class When_parsing_M203_with_high_speed_values : SetMaxFeedrateCommand_Tests
    {
        public When_parsing_M203_with_high_speed_values()
        {
            Input = new ExtendedCommandGCode("M203 X800 Y800 Z30 E120");
        }

        [Test]
        public void It_should_parse_X_high_value() => Subject.X.Should().Be(800);

        [Test]
        public void It_should_parse_Y_high_value() => Subject.Y.Should().Be(800);

        [Test]
        public void It_should_parse_Z_high_value() => Subject.Z.Should().Be(30);

        [Test]
        public void It_should_parse_E_high_value() => Subject.E.Should().Be(120);
    }

    public class When_parsing_M203_with_low_speed_values : SetMaxFeedrateCommand_Tests
    {
        public When_parsing_M203_with_low_speed_values()
        {
            Input = new ExtendedCommandGCode("M203 X50 Y50 Z2 E10");
        }

        [Test]
        public void It_should_parse_X_low_value() => Subject.X.Should().Be(50);

        [Test]
        public void It_should_parse_Y_low_value() => Subject.Y.Should().Be(50);

        [Test]
        public void It_should_parse_Z_low_value() => Subject.Z.Should().Be(2);

        [Test]
        public void It_should_parse_E_low_value() => Subject.E.Should().Be(10);
    }

    public class When_parsing_M203_with_negative_values : SetMaxFeedrateCommand_Tests
    {
        public When_parsing_M203_with_negative_values()
        {
            Input = new ExtendedCommandGCode("M203 X-100 Y-200");
        }

        [Test]
        public void It_should_parse_negative_X_value() => Subject.X.Should().Be(-100);

        [Test]
        public void It_should_parse_negative_Y_value() => Subject.Y.Should().Be(-200);
    }

    public class When_parsing_M203_with_large_decimal : SetMaxFeedrateCommand_Tests
    {
        public When_parsing_M203_with_large_decimal()
        {
            Input = new ExtendedCommandGCode("M203 X500.123456789");
        }

        [Test]
        public void It_should_parse_large_decimal() => Subject.X.Should().Be(500.123456789m);
    }

    public class When_formatting_M203_with_all_parameters : SetMaxFeedrateCommand_Tests
    {
        public When_formatting_M203_with_all_parameters()
        {
            Input = new ExtendedCommandGCode("M203 X500 Y500 Z10 E50");
        }

        [Test]
        public void It_should_include_config_indicator() =>
            Subject.ToHumanReadableString().Should().StartWith("(config)");

        [Test]
        public void It_should_include_set_max_feedrate_label() =>
            Subject.ToHumanReadableString().Should().Contain("Set Max Feedrate");

        [Test]
        public void It_should_include_X_value() =>
            Subject.ToHumanReadableString().Should().Contain("X=500");

        [Test]
        public void It_should_include_Y_value() =>
            Subject.ToHumanReadableString().Should().Contain("Y=500");

        [Test]
        public void It_should_include_Z_value() =>
            Subject.ToHumanReadableString().Should().Contain("Z=10");

        [Test]
        public void It_should_include_E_value() =>
            Subject.ToHumanReadableString().Should().Contain("E=50");
    }

    public class When_formatting_M203_with_only_X : SetMaxFeedrateCommand_Tests
    {
        public When_formatting_M203_with_only_X()
        {
            Input = new ExtendedCommandGCode("M203 X300");
        }

        [Test]
        public void It_should_include_X_value() =>
            Subject.ToHumanReadableString().Should().Contain("X=300");

        [Test]
        public void It_should_not_include_Y_value() =>
            Subject.ToHumanReadableString().Should().NotContain("Y=");

        [Test]
        public void It_should_not_include_Z_value() =>
            Subject.ToHumanReadableString().Should().NotContain("Z=");

        [Test]
        public void It_should_not_include_E_value() =>
            Subject.ToHumanReadableString().Should().NotContain("E=");
    }

    public class When_formatting_M203_with_no_parameters : SetMaxFeedrateCommand_Tests
    {
        public When_formatting_M203_with_no_parameters()
        {
            Input = new ExtendedCommandGCode("M203");
        }

        [Test]
        public void It_should_indicate_no_parameters() =>
            Subject.ToHumanReadableString().Should().Contain("no parameters");
    }

    public class When_formatting_M203_with_decimal_values : SetMaxFeedrateCommand_Tests
    {
        public When_formatting_M203_with_decimal_values()
        {
            Input = new ExtendedCommandGCode("M203 X123.45 Y234.56");
        }

        [Test]
        public void It_should_format_decimal_X_value() =>
            Subject.ToHumanReadableString().Should().Contain("X=123.45");

        [Test]
        public void It_should_format_decimal_Y_value() =>
            Subject.ToHumanReadableString().Should().Contain("Y=234.56");
    }

    public class When_preserving_original_statement : SetMaxFeedrateCommand_Tests
    {
        public When_preserving_original_statement()
        {
            Input = new ExtendedCommandGCode("M203 X500 Y500 Z10 E50");
        }

        [Test]
        public void It_should_preserve_original_statement() =>
            Subject.OriginalStatement.Should().Be("M203 X500 Y500 Z10 E50");
    }

    public class When_preserving_original_statement_with_comment : SetMaxFeedrateCommand_Tests
    {
        public When_preserving_original_statement_with_comment()
        {
            Input = new ExtendedCommandGCode("M203 X500 Y500 ; max feedrates");
        }

        [Test]
        public void It_should_preserve_original_statement_with_comment() =>
            Subject.OriginalStatement.Should().Be("M203 X500 Y500 ; max feedrates");
    }

    public class When_checking_command_number : SetMaxFeedrateCommand_Tests
    {
        public When_checking_command_number()
        {
            Input = new ExtendedCommandGCode("M203 X500");
        }

        [Test]
        public void It_should_have_correct_command_number() =>
            Subject.CommandNumber.Should().Be(203);
    }

    public class When_parsing_parameters_with_unknown_keys : SetMaxFeedrateCommand_Tests
    {
        public When_parsing_parameters_with_unknown_keys()
        {
            Input = new ExtendedCommandGCode("M203 X500 Y500 P100 R200");
        }

        [Test]
        public void It_should_parse_known_X_parameter() => Subject.X.Should().Be(500);

        [Test]
        public void It_should_parse_known_Y_parameter() => Subject.Y.Should().Be(500);

        [Test]
        public void It_should_not_have_Z_parameter() => Subject.Z.Should().BeNull();

        [Test]
        public void It_should_not_have_E_parameter() => Subject.E.Should().BeNull();
    }

    public class When_parsing_M203_with_very_small_decimal_values : SetMaxFeedrateCommand_Tests
    {
        public When_parsing_M203_with_very_small_decimal_values()
        {
            Input = new ExtendedCommandGCode("M203 X0.01 Y0.02 Z0.03 E0.04");
        }

        [Test]
        public void It_should_parse_very_small_X() => Subject.X.Should().Be(0.01m);

        [Test]
        public void It_should_parse_very_small_Y() => Subject.Y.Should().Be(0.02m);

        [Test]
        public void It_should_parse_very_small_Z() => Subject.Z.Should().Be(0.03m);

        [Test]
        public void It_should_parse_very_small_E() => Subject.E.Should().Be(0.04m);
    }

    public class When_parsing_multiple_X_values_last_wins : SetMaxFeedrateCommand_Tests
    {
        public When_parsing_multiple_X_values_last_wins()
        {
            Input = new ExtendedCommandGCode("M203 X500 X600");
        }

        [Test]
        public void It_should_use_last_X_value() => Subject.X.Should().Be(600);
    }

    public class When_parsing_multiple_Y_values_last_wins : SetMaxFeedrateCommand_Tests
    {
        public When_parsing_multiple_Y_values_last_wins()
        {
            Input = new ExtendedCommandGCode("M203 Y500 Y700");
        }

        [Test]
        public void It_should_use_last_Y_value() => Subject.Y.Should().Be(700);
    }

    public class When_parsing_multiple_Z_values_last_wins : SetMaxFeedrateCommand_Tests
    {
        public When_parsing_multiple_Z_values_last_wins()
        {
            Input = new ExtendedCommandGCode("M203 Z10 Z15");
        }

        [Test]
        public void It_should_use_last_Z_value() => Subject.Z.Should().Be(15);
    }

    public class When_parsing_multiple_E_values_last_wins : SetMaxFeedrateCommand_Tests
    {
        public When_parsing_multiple_E_values_last_wins()
        {
            Input = new ExtendedCommandGCode("M203 E50 E60");
        }

        [Test]
        public void It_should_use_last_E_value() => Subject.E.Should().Be(60);
    }

    public class When_inheriting_from_extended_command : SetMaxFeedrateCommand_Tests
    {
        public When_inheriting_from_extended_command()
        {
            Input = new ExtendedCommandGCode("M203 X500");
        }

        [Test]
        public void It_should_be_instance_of_extended_command() =>
            Subject.Should().BeAssignableTo<ExtendedCommandGCode>();

        [Test]
        public void It_should_be_instance_of_base_gcode_command() =>
            Subject.Should().BeAssignableTo<BaseGCodeCommand>();
    }
}
