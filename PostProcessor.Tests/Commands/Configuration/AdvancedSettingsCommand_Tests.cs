using FluentAssertions;
using NUnit.Framework;
using PostProcessor.Core.GCodes.Configuration;
using PostProcessor.Core.GCodes.Core;

#pragma warning disable CS8600 // Converting null literal or possible null value to non-nullable type.
#pragma warning disable CS8602 // Dereference of a possibly null reference.

namespace PostProcessor.Tests.Commands.Configuration;

[TestFixture]
public class AdvancedSettingsCommand_Tests
{
    protected ExtendedCommandGCode Input;
    protected AdvancedSettingsCommand Subject;

    [SetUp]
    public void Because() => Subject = new AdvancedSettingsCommand(Input);

    public class When_parsing_M205_with_X_parameter : AdvancedSettingsCommand_Tests
    {
        public When_parsing_M205_with_X_parameter()
        {
            Input = new ExtendedCommandGCode("M205 X10");
        }

        [Test]
        public void It_should_parse_X_parameter() => Subject.X.Should().Be(10);

        [Test]
        public void It_should_not_have_Y_parameter() => Subject.Y.Should().BeNull();

        [Test]
        public void It_should_not_have_Z_parameter() => Subject.Z.Should().BeNull();

        [Test]
        public void It_should_not_have_E_parameter() => Subject.E.Should().BeNull();
    }

    public class When_parsing_M205_with_Y_parameter : AdvancedSettingsCommand_Tests
    {
        public When_parsing_M205_with_Y_parameter()
        {
            Input = new ExtendedCommandGCode("M205 Y10");
        }

        [Test]
        public void It_should_parse_Y_parameter() => Subject.Y.Should().Be(10);

        [Test]
        public void It_should_not_have_X_parameter() => Subject.X.Should().BeNull();
    }

    public class When_parsing_M205_with_Z_parameter : AdvancedSettingsCommand_Tests
    {
        public When_parsing_M205_with_Z_parameter()
        {
            Input = new ExtendedCommandGCode("M205 Z0.4");
        }

        [Test]
        public void It_should_parse_Z_parameter() => Subject.Z.Should().Be(0.4m);
    }

    public class When_parsing_M205_with_E_parameter : AdvancedSettingsCommand_Tests
    {
        public When_parsing_M205_with_E_parameter()
        {
            Input = new ExtendedCommandGCode("M205 E5");
        }

        [Test]
        public void It_should_parse_E_parameter() => Subject.E.Should().Be(5);
    }

    public class When_parsing_M205_with_all_jerk_parameters : AdvancedSettingsCommand_Tests
    {
        public When_parsing_M205_with_all_jerk_parameters()
        {
            Input = new ExtendedCommandGCode("M205 X10 Y10 Z0.4 E5");
        }

        [Test]
        public void It_should_parse_X_parameter() => Subject.X.Should().Be(10);

        [Test]
        public void It_should_parse_Y_parameter() => Subject.Y.Should().Be(10);

        [Test]
        public void It_should_parse_Z_parameter() => Subject.Z.Should().Be(0.4m);

        [Test]
        public void It_should_parse_E_parameter() => Subject.E.Should().Be(5);

        [Test]
        public void It_should_not_have_S_parameter() => Subject.S.Should().BeNull();

        [Test]
        public void It_should_not_have_B_parameter() => Subject.B.Should().BeNull();

        [Test]
        public void It_should_not_have_T_parameter() => Subject.T.Should().BeNull();

        [Test]
        public void It_should_not_have_J_parameter() => Subject.J.Should().BeNull();
    }

    public class When_parsing_M205_with_S_parameter : AdvancedSettingsCommand_Tests
    {
        public When_parsing_M205_with_S_parameter()
        {
            Input = new ExtendedCommandGCode("M205 S0");
        }

        [Test]
        public void It_should_parse_S_parameter() => Subject.S.Should().Be(0);
    }

    public class When_parsing_M205_with_B_parameter : AdvancedSettingsCommand_Tests
    {
        public When_parsing_M205_with_B_parameter()
        {
            Input = new ExtendedCommandGCode("M205 B30000");
        }

        [Test]
        public void It_should_parse_B_parameter() => Subject.B.Should().Be(30000);
    }

    public class When_parsing_M205_with_T_parameter : AdvancedSettingsCommand_Tests
    {
        public When_parsing_M205_with_T_parameter()
        {
            Input = new ExtendedCommandGCode("M205 T30000");
        }

        [Test]
        public void It_should_parse_T_parameter() => Subject.T.Should().Be(30000);
    }

    public class When_parsing_M205_with_J_parameter : AdvancedSettingsCommand_Tests
    {
        public When_parsing_M205_with_J_parameter()
        {
            Input = new ExtendedCommandGCode("M205 J0.013");
        }

        [Test]
        public void It_should_parse_J_parameter() => Subject.J.Should().Be(0.013m);
    }

    public class When_parsing_M205_with_all_parameters : AdvancedSettingsCommand_Tests
    {
        public When_parsing_M205_with_all_parameters()
        {
            Input = new ExtendedCommandGCode("M205 X10 Y10 Z0.4 E5 S0 B30000 T30000 J0.013");
        }

        [Test]
        public void It_should_parse_X_parameter() => Subject.X.Should().Be(10);

        [Test]
        public void It_should_parse_Y_parameter() => Subject.Y.Should().Be(10);

        [Test]
        public void It_should_parse_Z_parameter() => Subject.Z.Should().Be(0.4m);

        [Test]
        public void It_should_parse_E_parameter() => Subject.E.Should().Be(5);

        [Test]
        public void It_should_parse_S_parameter() => Subject.S.Should().Be(0);

        [Test]
        public void It_should_parse_B_parameter() => Subject.B.Should().Be(30000);

        [Test]
        public void It_should_parse_T_parameter() => Subject.T.Should().Be(30000);

        [Test]
        public void It_should_parse_J_parameter() => Subject.J.Should().Be(0.013m);
    }

    public class When_parsing_M205_with_no_parameters : AdvancedSettingsCommand_Tests
    {
        public When_parsing_M205_with_no_parameters()
        {
            Input = new ExtendedCommandGCode("M205");
        }

        [Test]
        public void It_should_not_have_X_parameter() => Subject.X.Should().BeNull();

        [Test]
        public void It_should_not_have_Y_parameter() => Subject.Y.Should().BeNull();

        [Test]
        public void It_should_not_have_Z_parameter() => Subject.Z.Should().BeNull();

        [Test]
        public void It_should_not_have_E_parameter() => Subject.E.Should().BeNull();

        [Test]
        public void It_should_not_have_S_parameter() => Subject.S.Should().BeNull();

        [Test]
        public void It_should_not_have_B_parameter() => Subject.B.Should().BeNull();

        [Test]
        public void It_should_not_have_T_parameter() => Subject.T.Should().BeNull();

        [Test]
        public void It_should_not_have_J_parameter() => Subject.J.Should().BeNull();
    }

    public class When_parsing_M205_with_decimal_values : AdvancedSettingsCommand_Tests
    {
        public When_parsing_M205_with_decimal_values()
        {
            Input = new ExtendedCommandGCode("M205 X8.5 Y7.2 Z0.3 E4.8");
        }

        [Test]
        public void It_should_parse_X_as_decimal() => Subject.X.Should().Be(8.5m);

        [Test]
        public void It_should_parse_Y_as_decimal() => Subject.Y.Should().Be(7.2m);

        [Test]
        public void It_should_parse_Z_as_decimal() => Subject.Z.Should().Be(0.3m);

        [Test]
        public void It_should_parse_E_as_decimal() => Subject.E.Should().Be(4.8m);
    }

    public class When_parsing_M205_with_zero_values : AdvancedSettingsCommand_Tests
    {
        public When_parsing_M205_with_zero_values()
        {
            Input = new ExtendedCommandGCode("M205 X0 Y0 Z0 E0");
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

    public class When_parsing_M205_with_mixed_case_X : AdvancedSettingsCommand_Tests
    {
        public When_parsing_M205_with_mixed_case_X()
        {
            Input = new ExtendedCommandGCode("M205 x10");
        }

        [Test]
        public void It_should_parse_lowercase_x() => Subject.X.Should().Be(10);
    }

    public class When_parsing_M205_with_mixed_case_Y : AdvancedSettingsCommand_Tests
    {
        public When_parsing_M205_with_mixed_case_Y()
        {
            Input = new ExtendedCommandGCode("M205 y8");
        }

        [Test]
        public void It_should_parse_lowercase_y() => Subject.Y.Should().Be(8);
    }

    public class When_parsing_M205_with_mixed_case_Z : AdvancedSettingsCommand_Tests
    {
        public When_parsing_M205_with_mixed_case_Z()
        {
            Input = new ExtendedCommandGCode("M205 z0.4");
        }

        [Test]
        public void It_should_parse_lowercase_z() => Subject.Z.Should().Be(0.4m);
    }

    public class When_parsing_M205_with_mixed_case_E : AdvancedSettingsCommand_Tests
    {
        public When_parsing_M205_with_mixed_case_E()
        {
            Input = new ExtendedCommandGCode("M205 e5");
        }

        [Test]
        public void It_should_parse_lowercase_e() => Subject.E.Should().Be(5);
    }

    public class When_parsing_M205_with_no_spaces : AdvancedSettingsCommand_Tests
    {
        public When_parsing_M205_with_no_spaces()
        {
            Input = new ExtendedCommandGCode("M205X10Y10Z0.4E5");
        }

        [Test]
        public void It_should_parse_X_parameter() => Subject.X.Should().Be(10);

        [Test]
        public void It_should_parse_Y_parameter() => Subject.Y.Should().Be(10);

        [Test]
        public void It_should_parse_Z_parameter() => Subject.Z.Should().Be(0.4m);

        [Test]
        public void It_should_parse_E_parameter() => Subject.E.Should().Be(5);
    }

    public class When_parsing_M205_with_mixed_spacing : AdvancedSettingsCommand_Tests
    {
        public When_parsing_M205_with_mixed_spacing()
        {
            Input = new ExtendedCommandGCode("M205  X10   Y10 Z0.4");
        }

        [Test]
        public void It_should_parse_X_parameter() => Subject.X.Should().Be(10);

        [Test]
        public void It_should_parse_Y_parameter() => Subject.Y.Should().Be(10);

        [Test]
        public void It_should_parse_Z_parameter() => Subject.Z.Should().Be(0.4m);
    }

    public class When_parsing_M205_with_trailing_comment : AdvancedSettingsCommand_Tests
    {
        public When_parsing_M205_with_trailing_comment()
        {
            Input = new ExtendedCommandGCode("M205 X10 Y10 ; set jerk");
        }

        [Test]
        public void It_should_parse_X_parameter() => Subject.X.Should().Be(10);

        [Test]
        public void It_should_parse_Y_parameter() => Subject.Y.Should().Be(10);

        [Test]
        public void It_should_not_parse_comment_as_parameter() => Subject.Z.Should().BeNull();
    }

    public class When_parsing_M205_with_comment_only : AdvancedSettingsCommand_Tests
    {
        public When_parsing_M205_with_comment_only()
        {
            Input = new ExtendedCommandGCode("M205 ; comment without parameters");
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

    public class When_parsing_M205_with_typical_jerk_values : AdvancedSettingsCommand_Tests
    {
        public When_parsing_M205_with_typical_jerk_values()
        {
            Input = new ExtendedCommandGCode("M205 X8 Y8 Z0.4 E5");
        }

        [Test]
        public void It_should_parse_typical_X_jerk() => Subject.X.Should().Be(8);

        [Test]
        public void It_should_parse_typical_Y_jerk() => Subject.Y.Should().Be(8);

        [Test]
        public void It_should_parse_typical_Z_jerk() => Subject.Z.Should().Be(0.4m);

        [Test]
        public void It_should_parse_typical_E_jerk() => Subject.E.Should().Be(5);
    }

    public class When_parsing_M205_with_high_jerk_values : AdvancedSettingsCommand_Tests
    {
        public When_parsing_M205_with_high_jerk_values()
        {
            Input = new ExtendedCommandGCode("M205 X20 Y20 Z1.0 E10");
        }

        [Test]
        public void It_should_parse_X_high_value() => Subject.X.Should().Be(20);

        [Test]
        public void It_should_parse_Y_high_value() => Subject.Y.Should().Be(20);

        [Test]
        public void It_should_parse_Z_high_value() => Subject.Z.Should().Be(1.0m);

        [Test]
        public void It_should_parse_E_high_value() => Subject.E.Should().Be(10);
    }

    public class When_parsing_M205_with_low_jerk_values : AdvancedSettingsCommand_Tests
    {
        public When_parsing_M205_with_low_jerk_values()
        {
            Input = new ExtendedCommandGCode("M205 X5 Y5 Z0.2 E2");
        }

        [Test]
        public void It_should_parse_X_low_value() => Subject.X.Should().Be(5);

        [Test]
        public void It_should_parse_Y_low_value() => Subject.Y.Should().Be(5);

        [Test]
        public void It_should_parse_Z_low_value() => Subject.Z.Should().Be(0.2m);

        [Test]
        public void It_should_parse_E_low_value() => Subject.E.Should().Be(2);
    }

    public class When_parsing_M205_with_negative_values : AdvancedSettingsCommand_Tests
    {
        public When_parsing_M205_with_negative_values()
        {
            Input = new ExtendedCommandGCode("M205 X-5");
        }

        [Test]
        public void It_should_parse_negative_X_value() => Subject.X.Should().Be(-5);
    }

    public class When_parsing_M205_with_large_decimal : AdvancedSettingsCommand_Tests
    {
        public When_parsing_M205_with_large_decimal()
        {
            Input = new ExtendedCommandGCode("M205 J0.123456789");
        }

        [Test]
        public void It_should_parse_large_decimal() => Subject.J.Should().Be(0.123456789m);
    }

    public class When_formatting_M205_with_all_parameters : AdvancedSettingsCommand_Tests
    {
        public When_formatting_M205_with_all_parameters()
        {
            Input = new ExtendedCommandGCode("M205 X10 Y10 Z0.4 E5 S0 B30000 T30000 J0.013");
        }

        [Test]
        public void It_should_include_config_indicator() =>
            Subject.ToHumanReadableString().Should().StartWith("(config)");

        [Test]
        public void It_should_include_advanced_settings_label() =>
            Subject.ToHumanReadableString().Should().Contain("Advanced Settings");

        [Test]
        public void It_should_include_X_value() =>
            Subject.ToHumanReadableString().Should().Contain("X=10");

        [Test]
        public void It_should_include_Y_value() =>
            Subject.ToHumanReadableString().Should().Contain("Y=10");

        [Test]
        public void It_should_include_Z_value() =>
            Subject.ToHumanReadableString().Should().Contain("Z=0.4");

        [Test]
        public void It_should_include_E_value() =>
            Subject.ToHumanReadableString().Should().Contain("E=5");

        [Test]
        public void It_should_include_S_value() =>
            Subject.ToHumanReadableString().Should().Contain("S=0");

        [Test]
        public void It_should_include_B_value() =>
            Subject.ToHumanReadableString().Should().Contain("B=30000");

        [Test]
        public void It_should_include_T_value() =>
            Subject.ToHumanReadableString().Should().Contain("T=30000");

        [Test]
        public void It_should_include_J_value() =>
            Subject.ToHumanReadableString().Should().Contain("J=0.013");
    }

    public class When_formatting_M205_with_only_X : AdvancedSettingsCommand_Tests
    {
        public When_formatting_M205_with_only_X()
        {
            Input = new ExtendedCommandGCode("M205 X10");
        }

        [Test]
        public void It_should_include_X_value() =>
            Subject.ToHumanReadableString().Should().Contain("X=10");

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

    public class When_formatting_M205_with_no_parameters : AdvancedSettingsCommand_Tests
    {
        public When_formatting_M205_with_no_parameters()
        {
            Input = new ExtendedCommandGCode("M205");
        }

        [Test]
        public void It_should_indicate_no_parameters() =>
            Subject.ToHumanReadableString().Should().Contain("no parameters");
    }

    public class When_formatting_M205_with_decimal_values : AdvancedSettingsCommand_Tests
    {
        public When_formatting_M205_with_decimal_values()
        {
            Input = new ExtendedCommandGCode("M205 X8.5 Y7.2 Z0.3");
        }

        [Test]
        public void It_should_format_decimal_X_value() =>
            Subject.ToHumanReadableString().Should().Contain("X=8.5");

        [Test]
        public void It_should_format_decimal_Y_value() =>
            Subject.ToHumanReadableString().Should().Contain("Y=7.2");

        [Test]
        public void It_should_format_decimal_Z_value() =>
            Subject.ToHumanReadableString().Should().Contain("Z=0.3");
    }

    public class When_preserving_original_statement : AdvancedSettingsCommand_Tests
    {
        public When_preserving_original_statement()
        {
            Input = new ExtendedCommandGCode("M205 X10 Y10 Z0.4 E5");
        }

        [Test]
        public void It_should_preserve_original_statement() =>
            Subject.OriginalStatement.Should().Be("M205 X10 Y10 Z0.4 E5");
    }

    public class When_preserving_original_statement_with_comment : AdvancedSettingsCommand_Tests
    {
        public When_preserving_original_statement_with_comment()
        {
            Input = new ExtendedCommandGCode("M205 X10 Y10 ; jerk settings");
        }

        [Test]
        public void It_should_preserve_original_statement_with_comment() =>
            Subject.OriginalStatement.Should().Be("M205 X10 Y10 ; jerk settings");
    }

    public class When_checking_command_number : AdvancedSettingsCommand_Tests
    {
        public When_checking_command_number()
        {
            Input = new ExtendedCommandGCode("M205 X10");
        }

        [Test]
        public void It_should_have_correct_command_number() =>
            Subject.CommandNumber.Should().Be(205);
    }

    public class When_parsing_parameters_with_unknown_keys : AdvancedSettingsCommand_Tests
    {
        public When_parsing_parameters_with_unknown_keys()
        {
            Input = new ExtendedCommandGCode("M205 X10 Y10 Q5 R15");
        }

        [Test]
        public void It_should_parse_known_X_parameter() => Subject.X.Should().Be(10);

        [Test]
        public void It_should_parse_known_Y_parameter() => Subject.Y.Should().Be(10);

        [Test]
        public void It_should_not_have_Z_parameter() => Subject.Z.Should().BeNull();
    }

    public class When_parsing_multiple_X_values_last_wins : AdvancedSettingsCommand_Tests
    {
        public When_parsing_multiple_X_values_last_wins()
        {
            Input = new ExtendedCommandGCode("M205 X5 X10");
        }

        [Test]
        public void It_should_use_last_X_value() => Subject.X.Should().Be(10);
    }

    public class When_parsing_multiple_Y_values_last_wins : AdvancedSettingsCommand_Tests
    {
        public When_parsing_multiple_Y_values_last_wins()
        {
            Input = new ExtendedCommandGCode("M205 Y5 Y8");
        }

        [Test]
        public void It_should_use_last_Y_value() => Subject.Y.Should().Be(8);
    }

    public class When_parsing_multiple_Z_values_last_wins : AdvancedSettingsCommand_Tests
    {
        public When_parsing_multiple_Z_values_last_wins()
        {
            Input = new ExtendedCommandGCode("M205 Z0.2 Z0.4");
        }

        [Test]
        public void It_should_use_last_Z_value() => Subject.Z.Should().Be(0.4m);
    }

    public class When_parsing_multiple_E_values_last_wins : AdvancedSettingsCommand_Tests
    {
        public When_parsing_multiple_E_values_last_wins()
        {
            Input = new ExtendedCommandGCode("M205 E3 E5");
        }

        [Test]
        public void It_should_use_last_E_value() => Subject.E.Should().Be(5);
    }

    public class When_inheriting_from_extended_command : AdvancedSettingsCommand_Tests
    {
        public When_inheriting_from_extended_command()
        {
            Input = new ExtendedCommandGCode("M205 X10");
        }

        [Test]
        public void It_should_be_instance_of_extended_command() =>
            Subject.Should().BeAssignableTo<ExtendedCommandGCode>();

        [Test]
        public void It_should_be_instance_of_base_gcode_command() =>
            Subject.Should().BeAssignableTo<BaseGCodeCommand>();
    }

    public class When_parsing_very_small_decimal_values : AdvancedSettingsCommand_Tests
    {
        public When_parsing_very_small_decimal_values()
        {
            Input = new ExtendedCommandGCode("M205 X0.01 Y0.02 Z0.03 E0.04");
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

    public class When_parsing_M205_with_S_B_T_combination : AdvancedSettingsCommand_Tests
    {
        public When_parsing_M205_with_S_B_T_combination()
        {
            Input = new ExtendedCommandGCode("M205 S0 B30000 T30000");
        }

        [Test]
        public void It_should_parse_S_parameter() => Subject.S.Should().Be(0);

        [Test]
        public void It_should_parse_B_parameter() => Subject.B.Should().Be(30000);

        [Test]
        public void It_should_parse_T_parameter() => Subject.T.Should().Be(30000);

        [Test]
        public void It_should_not_have_X_parameter() => Subject.X.Should().BeNull();

        [Test]
        public void It_should_not_have_Y_parameter() => Subject.Y.Should().BeNull();
    }

    public class When_parsing_M205_with_junction_deviation : AdvancedSettingsCommand_Tests
    {
        public When_parsing_M205_with_junction_deviation()
        {
            Input = new ExtendedCommandGCode("M205 J0.013");
        }

        [Test]
        public void It_should_parse_junction_deviation() => Subject.J.Should().Be(0.013m);

        [Test]
        public void It_should_not_have_X_parameter() => Subject.X.Should().BeNull();

        [Test]
        public void It_should_not_have_Y_parameter() => Subject.Y.Should().BeNull();
    }

    public class When_parsing_M205_with_mixed_jerk_and_feedrate : AdvancedSettingsCommand_Tests
    {
        public When_parsing_M205_with_mixed_jerk_and_feedrate()
        {
            Input = new ExtendedCommandGCode("M205 X8 Y8 B30000 T30000");
        }

        [Test]
        public void It_should_parse_X_jerk() => Subject.X.Should().Be(8);

        [Test]
        public void It_should_parse_Y_jerk() => Subject.Y.Should().Be(8);

        [Test]
        public void It_should_parse_B_feedrate() => Subject.B.Should().Be(30000);

        [Test]
        public void It_should_parse_T_feedrate() => Subject.T.Should().Be(30000);
    }
}
