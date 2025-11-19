using FluentAssertions;
using NUnit.Framework;
using PostProcessor.Core.GCodes.Configuration.Motion;
using PostProcessor.Core.GCodes.Core;

#pragma warning disable CS8600 // Converting null literal or possible null value to non-nullable type.
#pragma warning disable CS8602 // Dereference of a possibly null reference.

namespace PostProcessor.Tests.Commands.Configuration.Motion;

[TestFixture]
public class SetMaxAccelerationCommand_Tests
{
    protected ExtendedCommandGCode Input;
    protected SetMaxAccelerationCommand Subject;

    [SetUp]
    public void Because() => Subject = new SetMaxAccelerationCommand(Input);

    public class When_parsing_M201_with_all_parameters : SetMaxAccelerationCommand_Tests
    {
        public When_parsing_M201_with_all_parameters()
        {
            Input = new ExtendedCommandGCode("M201 X1000 Y1000 Z100 E5000");
        }

        [Test]
        public void It_should_parse_X_parameter() => Subject.X.Should().Be(1000);

        [Test]
        public void It_should_parse_Y_parameter() => Subject.Y.Should().Be(1000);

        [Test]
        public void It_should_parse_Z_parameter() => Subject.Z.Should().Be(100);

        [Test]
        public void It_should_parse_E_parameter() => Subject.E.Should().Be(5000);
    }

    public class When_parsing_M201_with_only_X : SetMaxAccelerationCommand_Tests
    {
        public When_parsing_M201_with_only_X()
        {
            Input = new ExtendedCommandGCode("M201 X2500");
        }

        [Test]
        public void It_should_parse_X_parameter() => Subject.X.Should().Be(2500);

        [Test]
        public void It_should_not_have_Y_parameter() => Subject.Y.Should().BeNull();

        [Test]
        public void It_should_not_have_Z_parameter() => Subject.Z.Should().BeNull();

        [Test]
        public void It_should_not_have_E_parameter() => Subject.E.Should().BeNull();
    }

    public class When_parsing_M201_with_only_Y : SetMaxAccelerationCommand_Tests
    {
        public When_parsing_M201_with_only_Y()
        {
            Input = new ExtendedCommandGCode("M201 Y3000");
        }

        [Test]
        public void It_should_have_Y_parameter() => Subject.Y.Should().Be(3000);

        [Test]
        public void It_should_not_have_X_parameter() => Subject.X.Should().BeNull();

        [Test]
        public void It_should_not_have_Z_parameter() => Subject.Z.Should().BeNull();

        [Test]
        public void It_should_not_have_E_parameter() => Subject.E.Should().BeNull();
    }

    public class When_parsing_M201_with_only_Z : SetMaxAccelerationCommand_Tests
    {
        public When_parsing_M201_with_only_Z()
        {
            Input = new ExtendedCommandGCode("M201 Z150");
        }

        [Test]
        public void It_should_have_Z_parameter() => Subject.Z.Should().Be(150);

        [Test]
        public void It_should_not_have_X_parameter() => Subject.X.Should().BeNull();

        [Test]
        public void It_should_not_have_Y_parameter() => Subject.Y.Should().BeNull();

        [Test]
        public void It_should_not_have_E_parameter() => Subject.E.Should().BeNull();
    }

    public class When_parsing_M201_with_only_E : SetMaxAccelerationCommand_Tests
    {
        public When_parsing_M201_with_only_E()
        {
            Input = new ExtendedCommandGCode("M201 E10000");
        }

        [Test]
        public void It_should_have_E_parameter() => Subject.E.Should().Be(10000);

        [Test]
        public void It_should_not_have_X_parameter() => Subject.X.Should().BeNull();

        [Test]
        public void It_should_not_have_Y_parameter() => Subject.Y.Should().BeNull();

        [Test]
        public void It_should_not_have_Z_parameter() => Subject.Z.Should().BeNull();
    }

    public class When_parsing_M201_with_X_and_Y : SetMaxAccelerationCommand_Tests
    {
        public When_parsing_M201_with_X_and_Y()
        {
            Input = new ExtendedCommandGCode("M201 X1000 Y1500");
        }

        [Test]
        public void It_should_parse_X_parameter() => Subject.X.Should().Be(1000);

        [Test]
        public void It_should_parse_Y_parameter() => Subject.Y.Should().Be(1500);

        [Test]
        public void It_should_not_have_Z_parameter() => Subject.Z.Should().BeNull();

        [Test]
        public void It_should_not_have_E_parameter() => Subject.E.Should().BeNull();
    }

    public class When_parsing_M201_with_X_and_Z : SetMaxAccelerationCommand_Tests
    {
        public When_parsing_M201_with_X_and_Z()
        {
            Input = new ExtendedCommandGCode("M201 X1000 Z200");
        }

        [Test]
        public void It_should_parse_X_parameter() => Subject.X.Should().Be(1000);

        [Test]
        public void It_should_parse_Z_parameter() => Subject.Z.Should().Be(200);

        [Test]
        public void It_should_not_have_Y_parameter() => Subject.Y.Should().BeNull();

        [Test]
        public void It_should_not_have_E_parameter() => Subject.E.Should().BeNull();
    }

    public class When_parsing_M201_with_X_and_E : SetMaxAccelerationCommand_Tests
    {
        public When_parsing_M201_with_X_and_E()
        {
            Input = new ExtendedCommandGCode("M201 X1000 E5000");
        }

        [Test]
        public void It_should_parse_X_parameter() => Subject.X.Should().Be(1000);

        [Test]
        public void It_should_parse_E_parameter() => Subject.E.Should().Be(5000);

        [Test]
        public void It_should_not_have_Y_parameter() => Subject.Y.Should().BeNull();

        [Test]
        public void It_should_not_have_Z_parameter() => Subject.Z.Should().BeNull();
    }

    public class When_parsing_M201_with_Y_and_Z : SetMaxAccelerationCommand_Tests
    {
        public When_parsing_M201_with_Y_and_Z()
        {
            Input = new ExtendedCommandGCode("M201 Y1500 Z100");
        }

        [Test]
        public void It_should_parse_Y_parameter() => Subject.Y.Should().Be(1500);

        [Test]
        public void It_should_parse_Z_parameter() => Subject.Z.Should().Be(100);

        [Test]
        public void It_should_not_have_X_parameter() => Subject.X.Should().BeNull();

        [Test]
        public void It_should_not_have_E_parameter() => Subject.E.Should().BeNull();
    }

    public class When_parsing_M201_with_Y_and_E : SetMaxAccelerationCommand_Tests
    {
        public When_parsing_M201_with_Y_and_E()
        {
            Input = new ExtendedCommandGCode("M201 Y1500 E5000");
        }

        [Test]
        public void It_should_parse_Y_parameter() => Subject.Y.Should().Be(1500);

        [Test]
        public void It_should_parse_E_parameter() => Subject.E.Should().Be(5000);

        [Test]
        public void It_should_not_have_X_parameter() => Subject.X.Should().BeNull();

        [Test]
        public void It_should_not_have_Z_parameter() => Subject.Z.Should().BeNull();
    }

    public class When_parsing_M201_with_Z_and_E : SetMaxAccelerationCommand_Tests
    {
        public When_parsing_M201_with_Z_and_E()
        {
            Input = new ExtendedCommandGCode("M201 Z100 E5000");
        }

        [Test]
        public void It_should_parse_Z_parameter() => Subject.Z.Should().Be(100);

        [Test]
        public void It_should_parse_E_parameter() => Subject.E.Should().Be(5000);

        [Test]
        public void It_should_not_have_X_parameter() => Subject.X.Should().BeNull();

        [Test]
        public void It_should_not_have_Y_parameter() => Subject.Y.Should().BeNull();
    }

    public class When_parsing_M201_with_decimal_values : SetMaxAccelerationCommand_Tests
    {
        public When_parsing_M201_with_decimal_values()
        {
            Input = new ExtendedCommandGCode("M201 X1234.56 Y1345.67 Z123.45 E2456.78");
        }

        [Test]
        public void It_should_parse_X_as_decimal() => Subject.X.Should().Be(1234.56m);

        [Test]
        public void It_should_parse_Y_as_decimal() => Subject.Y.Should().Be(1345.67m);

        [Test]
        public void It_should_parse_Z_as_decimal() => Subject.Z.Should().Be(123.45m);

        [Test]
        public void It_should_parse_E_as_decimal() => Subject.E.Should().Be(2456.78m);
    }

    public class When_parsing_M201_with_zero_values : SetMaxAccelerationCommand_Tests
    {
        public When_parsing_M201_with_zero_values()
        {
            Input = new ExtendedCommandGCode("M201 X0 Y0 Z0 E0");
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

    public class When_parsing_M201_with_mixed_case_X : SetMaxAccelerationCommand_Tests
    {
        public When_parsing_M201_with_mixed_case_X()
        {
            Input = new ExtendedCommandGCode("M201 x1500");
        }

        [Test]
        public void It_should_parse_lowercase_x() => Subject.X.Should().Be(1500);
    }

    public class When_parsing_M201_with_mixed_case_Y : SetMaxAccelerationCommand_Tests
    {
        public When_parsing_M201_with_mixed_case_Y()
        {
            Input = new ExtendedCommandGCode("M201 y2500");
        }

        [Test]
        public void It_should_parse_lowercase_y() => Subject.Y.Should().Be(2500);
    }

    public class When_parsing_M201_with_mixed_case_Z : SetMaxAccelerationCommand_Tests
    {
        public When_parsing_M201_with_mixed_case_Z()
        {
            Input = new ExtendedCommandGCode("M201 z150");
        }

        [Test]
        public void It_should_parse_lowercase_z() => Subject.Z.Should().Be(150);
    }

    public class When_parsing_M201_with_mixed_case_E : SetMaxAccelerationCommand_Tests
    {
        public When_parsing_M201_with_mixed_case_E()
        {
            Input = new ExtendedCommandGCode("M201 e3000");
        }

        [Test]
        public void It_should_parse_lowercase_e() => Subject.E.Should().Be(3000);
    }

    public class When_parsing_M201_with_no_spaces : SetMaxAccelerationCommand_Tests
    {
        public When_parsing_M201_with_no_spaces()
        {
            Input = new ExtendedCommandGCode("M201X1000Y1000Z100E5000");
        }

        [Test]
        public void It_should_parse_X_parameter() => Subject.X.Should().Be(1000);

        [Test]
        public void It_should_parse_Y_parameter() => Subject.Y.Should().Be(1000);

        [Test]
        public void It_should_parse_Z_parameter() => Subject.Z.Should().Be(100);

        [Test]
        public void It_should_parse_E_parameter() => Subject.E.Should().Be(5000);
    }

    public class When_parsing_M201_with_mixed_spacing : SetMaxAccelerationCommand_Tests
    {
        public When_parsing_M201_with_mixed_spacing()
        {
            Input = new ExtendedCommandGCode("M201  X1000   Y1000 Z100    E5000");
        }

        [Test]
        public void It_should_parse_X_parameter() => Subject.X.Should().Be(1000);

        [Test]
        public void It_should_parse_Y_parameter() => Subject.Y.Should().Be(1000);

        [Test]
        public void It_should_parse_Z_parameter() => Subject.Z.Should().Be(100);

        [Test]
        public void It_should_parse_E_parameter() => Subject.E.Should().Be(5000);
    }

    public class When_parsing_M201_with_trailing_comment : SetMaxAccelerationCommand_Tests
    {
        public When_parsing_M201_with_trailing_comment()
        {
            Input = new ExtendedCommandGCode("M201 X1000 Y1000 ; set max accelerations");
        }

        [Test]
        public void It_should_parse_X_parameter() => Subject.X.Should().Be(1000);

        [Test]
        public void It_should_parse_Y_parameter() => Subject.Y.Should().Be(1000);

        [Test]
        public void It_should_not_parse_comment_as_parameter() => Subject.Z.Should().BeNull();
    }

    public class When_parsing_M201_with_comment_only : SetMaxAccelerationCommand_Tests
    {
        public When_parsing_M201_with_comment_only()
        {
            Input = new ExtendedCommandGCode("M201 ; comment without parameters");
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

    public class When_parsing_M201_with_no_parameters : SetMaxAccelerationCommand_Tests
    {
        public When_parsing_M201_with_no_parameters()
        {
            Input = new ExtendedCommandGCode("M201");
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

    public class When_parsing_M201_with_typical_values : SetMaxAccelerationCommand_Tests
    {
        public When_parsing_M201_with_typical_values()
        {
            Input = new ExtendedCommandGCode("M201 X1000 Y1000");
        }

        [Test]
        public void It_should_parse_typical_X_acceleration() => Subject.X.Should().Be(1000);

        [Test]
        public void It_should_parse_typical_Y_acceleration() => Subject.Y.Should().Be(1000);
    }

    public class When_parsing_M201_with_high_accel_values : SetMaxAccelerationCommand_Tests
    {
        public When_parsing_M201_with_high_accel_values()
        {
            Input = new ExtendedCommandGCode("M201 X5000 Y5000 Z500 E10000");
        }

        [Test]
        public void It_should_parse_X_high_value() => Subject.X.Should().Be(5000);

        [Test]
        public void It_should_parse_Y_high_value() => Subject.Y.Should().Be(5000);

        [Test]
        public void It_should_parse_Z_high_value() => Subject.Z.Should().Be(500);

        [Test]
        public void It_should_parse_E_high_value() => Subject.E.Should().Be(10000);
    }

    public class When_parsing_M201_with_low_accel_values : SetMaxAccelerationCommand_Tests
    {
        public When_parsing_M201_with_low_accel_values()
        {
            Input = new ExtendedCommandGCode("M201 X100 Y150 Z20 E200");
        }

        [Test]
        public void It_should_parse_X_low_value() => Subject.X.Should().Be(100);

        [Test]
        public void It_should_parse_Y_low_value() => Subject.Y.Should().Be(150);

        [Test]
        public void It_should_parse_Z_low_value() => Subject.Z.Should().Be(20);

        [Test]
        public void It_should_parse_E_low_value() => Subject.E.Should().Be(200);
    }

    public class When_parsing_M201_with_negative_X_value : SetMaxAccelerationCommand_Tests
    {
        public When_parsing_M201_with_negative_X_value()
        {
            Input = new ExtendedCommandGCode("M201 X-1000");
        }

        [Test]
        public void It_should_parse_negative_X_value() => Subject.X.Should().Be(-1000);
    }

    public class When_parsing_M201_with_large_decimal : SetMaxAccelerationCommand_Tests
    {
        public When_parsing_M201_with_large_decimal()
        {
            Input = new ExtendedCommandGCode("M201 X1000.123456789");
        }

        [Test]
        public void It_should_parse_large_decimal() => Subject.X.Should().Be(1000.123456789m);
    }

    public class When_formatting_M201_with_all_parameters : SetMaxAccelerationCommand_Tests
    {
        public When_formatting_M201_with_all_parameters()
        {
            Input = new ExtendedCommandGCode("M201 X1000 Y1000 Z100 E5000");
        }

        [Test]
        public void It_should_include_config_indicator() =>
            Subject.ToHumanReadableString().Should().StartWith("(config)");

        [Test]
        public void It_should_include_set_max_acceleration_label() =>
            Subject.ToHumanReadableString().Should().Contain("Set Max Acceleration");

        [Test]
        public void It_should_include_X_value() =>
            Subject.ToHumanReadableString().Should().Contain("X=1000");

        [Test]
        public void It_should_include_Y_value() =>
            Subject.ToHumanReadableString().Should().Contain("Y=1000");

        [Test]
        public void It_should_include_Z_value() =>
            Subject.ToHumanReadableString().Should().Contain("Z=100");

        [Test]
        public void It_should_include_E_value() =>
            Subject.ToHumanReadableString().Should().Contain("E=5000");
    }

    public class When_formatting_M201_with_only_X : SetMaxAccelerationCommand_Tests
    {
        public When_formatting_M201_with_only_X()
        {
            Input = new ExtendedCommandGCode("M201 X1000");
        }

        [Test]
        public void It_should_include_X_value() =>
            Subject.ToHumanReadableString().Should().Contain("X=1000");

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

    public class When_formatting_M201_with_no_parameters : SetMaxAccelerationCommand_Tests
    {
        public When_formatting_M201_with_no_parameters()
        {
            Input = new ExtendedCommandGCode("M201");
        }

        [Test]
        public void It_should_indicate_no_parameters() =>
            Subject.ToHumanReadableString().Should().Contain("no parameters");
    }

    public class When_formatting_M201_with_decimal_values : SetMaxAccelerationCommand_Tests
    {
        public When_formatting_M201_with_decimal_values()
        {
            Input = new ExtendedCommandGCode("M201 X1234.56 Y1345.67");
        }

        [Test]
        public void It_should_format_decimal_X_value() =>
            Subject.ToHumanReadableString().Should().Contain("X=1234.56");

        [Test]
        public void It_should_format_decimal_Y_value() =>
            Subject.ToHumanReadableString().Should().Contain("Y=1345.67");
    }

    public class When_preserving_original_statement : SetMaxAccelerationCommand_Tests
    {
        public When_preserving_original_statement()
        {
            Input = new ExtendedCommandGCode("M201 X1000 Y1000 Z100 E5000");
        }

        [Test]
        public void It_should_preserve_original_statement() =>
            Subject.OriginalStatement.Should().Be("M201 X1000 Y1000 Z100 E5000");
    }

    public class When_preserving_original_statement_with_comment : SetMaxAccelerationCommand_Tests
    {
        public When_preserving_original_statement_with_comment()
        {
            Input = new ExtendedCommandGCode("M201 X1000 Y1000 ; max accelerations");
        }

        [Test]
        public void It_should_preserve_original_statement_with_comment() =>
            Subject.OriginalStatement.Should().Be("M201 X1000 Y1000 ; max accelerations");
    }

    public class When_checking_command_number : SetMaxAccelerationCommand_Tests
    {
        public When_checking_command_number()
        {
            Input = new ExtendedCommandGCode("M201 X1000");
        }

        [Test]
        public void It_should_have_correct_command_number() =>
            Subject.CommandNumber.Should().Be(201);
    }

    public class When_parsing_parameters_with_unknown_keys : SetMaxAccelerationCommand_Tests
    {
        public When_parsing_parameters_with_unknown_keys()
        {
            Input = new ExtendedCommandGCode("M201 X1000 Y1500 A10 B20");
        }

        [Test]
        public void It_should_parse_known_X_parameter() => Subject.X.Should().Be(1000);

        [Test]
        public void It_should_parse_known_Y_parameter() => Subject.Y.Should().Be(1500);

        [Test]
        public void It_should_not_have_Z_parameter() => Subject.Z.Should().BeNull();

        [Test]
        public void It_should_not_have_E_parameter() => Subject.E.Should().BeNull();
    }

    public class When_parsing_all_parameters_as_decimals : SetMaxAccelerationCommand_Tests
    {
        public When_parsing_all_parameters_as_decimals()
        {
            Input = new ExtendedCommandGCode("M201 X1111.11 Y2222.22 Z333.33 E4444.44");
        }

        [Test]
        public void It_should_parse_X_as_decimal() => Subject.X.Should().Be(1111.11m);

        [Test]
        public void It_should_parse_Y_as_decimal() => Subject.Y.Should().Be(2222.22m);

        [Test]
        public void It_should_parse_Z_as_decimal() => Subject.Z.Should().Be(333.33m);

        [Test]
        public void It_should_parse_E_as_decimal() => Subject.E.Should().Be(4444.44m);
    }

    public class When_parsing_multiple_X_values_last_wins : SetMaxAccelerationCommand_Tests
    {
        public When_parsing_multiple_X_values_last_wins()
        {
            Input = new ExtendedCommandGCode("M201 X1000 X2000");
        }

        [Test]
        public void It_should_use_last_X_value() => Subject.X.Should().Be(2000);
    }

    public class When_parsing_multiple_Y_values_last_wins : SetMaxAccelerationCommand_Tests
    {
        public When_parsing_multiple_Y_values_last_wins()
        {
            Input = new ExtendedCommandGCode("M201 Y1000 Y3000");
        }

        [Test]
        public void It_should_use_last_Y_value() => Subject.Y.Should().Be(3000);
    }

    public class When_parsing_multiple_Z_values_last_wins : SetMaxAccelerationCommand_Tests
    {
        public When_parsing_multiple_Z_values_last_wins()
        {
            Input = new ExtendedCommandGCode("M201 Z100 Z200");
        }

        [Test]
        public void It_should_use_last_Z_value() => Subject.Z.Should().Be(200);
    }

    public class When_parsing_multiple_E_values_last_wins : SetMaxAccelerationCommand_Tests
    {
        public When_parsing_multiple_E_values_last_wins()
        {
            Input = new ExtendedCommandGCode("M201 E5000 E8000");
        }

        [Test]
        public void It_should_use_last_E_value() => Subject.E.Should().Be(8000);
    }

    public class When_inheriting_from_extended_command : SetMaxAccelerationCommand_Tests
    {
        public When_inheriting_from_extended_command()
        {
            Input = new ExtendedCommandGCode("M201 X1000");
        }

        [Test]
        public void It_should_be_instance_of_extended_command() =>
            Subject.Should().BeAssignableTo<ExtendedCommandGCode>();

        [Test]
        public void It_should_be_instance_of_base_gcode_command() =>
            Subject.Should().BeAssignableTo<BaseGCodeCommand>();
    }

    public class When_parsing_very_small_decimal_values : SetMaxAccelerationCommand_Tests
    {
        public When_parsing_very_small_decimal_values()
        {
            Input = new ExtendedCommandGCode("M201 X0.01 Y0.02 Z0.03 E0.04");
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

    public class When_parsing_M201_with_X_Y_Z : SetMaxAccelerationCommand_Tests
    {
        public When_parsing_M201_with_X_Y_Z()
        {
            Input = new ExtendedCommandGCode("M201 X1000 Y1000 Z100");
        }

        [Test]
        public void It_should_parse_X_parameter() => Subject.X.Should().Be(1000);

        [Test]
        public void It_should_parse_Y_parameter() => Subject.Y.Should().Be(1000);

        [Test]
        public void It_should_parse_Z_parameter() => Subject.Z.Should().Be(100);

        [Test]
        public void It_should_not_have_E_parameter() => Subject.E.Should().BeNull();
    }

    public class When_parsing_M201_with_X_Y_E : SetMaxAccelerationCommand_Tests
    {
        public When_parsing_M201_with_X_Y_E()
        {
            Input = new ExtendedCommandGCode("M201 X1000 Y1000 E5000");
        }

        [Test]
        public void It_should_parse_X_parameter() => Subject.X.Should().Be(1000);

        [Test]
        public void It_should_parse_Y_parameter() => Subject.Y.Should().Be(1000);

        [Test]
        public void It_should_parse_E_parameter() => Subject.E.Should().Be(5000);

        [Test]
        public void It_should_not_have_Z_parameter() => Subject.Z.Should().BeNull();
    }

    public class When_parsing_M201_with_X_Z_E : SetMaxAccelerationCommand_Tests
    {
        public When_parsing_M201_with_X_Z_E()
        {
            Input = new ExtendedCommandGCode("M201 X1000 Z100 E5000");
        }

        [Test]
        public void It_should_parse_X_parameter() => Subject.X.Should().Be(1000);

        [Test]
        public void It_should_parse_Z_parameter() => Subject.Z.Should().Be(100);

        [Test]
        public void It_should_parse_E_parameter() => Subject.E.Should().Be(5000);

        [Test]
        public void It_should_not_have_Y_parameter() => Subject.Y.Should().BeNull();
    }

    public class When_parsing_M201_with_Y_Z_E : SetMaxAccelerationCommand_Tests
    {
        public When_parsing_M201_with_Y_Z_E()
        {
            Input = new ExtendedCommandGCode("M201 Y1000 Z100 E5000");
        }

        [Test]
        public void It_should_parse_Y_parameter() => Subject.Y.Should().Be(1000);

        [Test]
        public void It_should_parse_Z_parameter() => Subject.Z.Should().Be(100);

        [Test]
        public void It_should_parse_E_parameter() => Subject.E.Should().Be(5000);

        [Test]
        public void It_should_not_have_X_parameter() => Subject.X.Should().BeNull();
    }
}
