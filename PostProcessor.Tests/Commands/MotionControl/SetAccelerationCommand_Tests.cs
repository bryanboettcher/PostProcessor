using FluentAssertions;
using NUnit.Framework;
using PostProcessor.Core.GCodes.Core;
using PostProcessor.Core.GCodes.MotionControl;

#pragma warning disable CS8600 // Converting null literal or possible null value to non-nullable type.
#pragma warning disable CS8602 // Dereference of a possibly null reference.

namespace PostProcessor.Tests.Commands.MotionControl;

[TestFixture]
public class SetAccelerationCommand_Tests
{
    protected ExtendedCommandGCode Input;
    protected SetAccelerationCommand Subject;

    [SetUp]
    public void Because() => Subject = new SetAccelerationCommand(Input);

    public class When_parsing_M204_with_all_parameters : SetAccelerationCommand_Tests
    {
        public When_parsing_M204_with_all_parameters()
        {
            Input = new ExtendedCommandGCode("M204 P1000 R1500 T1200");
        }

        [Test]
        public void It_should_parse_P_parameter() => Subject.P.Should().Be(1000);

        [Test]
        public void It_should_parse_R_parameter() => Subject.R.Should().Be(1500);

        [Test]
        public void It_should_parse_T_parameter() => Subject.T.Should().Be(1200);

        [Test]
        public void It_should_not_have_S_parameter() => Subject.S.Should().BeNull();

        [Test]
        public void It_should_not_use_legacy_format() => Subject.UsesLegacyFormat.Should().BeFalse();
    }

    public class When_parsing_M204_with_only_P : SetAccelerationCommand_Tests
    {
        public When_parsing_M204_with_only_P()
        {
            Input = new ExtendedCommandGCode("M204 P2500");
        }

        [Test]
        public void It_should_parse_P_parameter() => Subject.P.Should().Be(2500);

        [Test]
        public void It_should_not_have_R_parameter() => Subject.R.Should().BeNull();

        [Test]
        public void It_should_not_have_T_parameter() => Subject.T.Should().BeNull();

        [Test]
        public void It_should_not_have_S_parameter() => Subject.S.Should().BeNull();
    }

    public class When_parsing_M204_with_only_R : SetAccelerationCommand_Tests
    {
        public When_parsing_M204_with_only_R()
        {
            Input = new ExtendedCommandGCode("M204 R3000");
        }

        [Test]
        public void It_should_have_R_parameter() => Subject.R.Should().Be(3000);

        [Test]
        public void It_should_not_have_P_parameter() => Subject.P.Should().BeNull();

        [Test]
        public void It_should_not_have_T_parameter() => Subject.T.Should().BeNull();
    }

    public class When_parsing_M204_with_only_T : SetAccelerationCommand_Tests
    {
        public When_parsing_M204_with_only_T()
        {
            Input = new ExtendedCommandGCode("M204 T1800");
        }

        [Test]
        public void It_should_have_T_parameter() => Subject.T.Should().Be(1800);

        [Test]
        public void It_should_not_have_P_parameter() => Subject.P.Should().BeNull();

        [Test]
        public void It_should_not_have_R_parameter() => Subject.R.Should().BeNull();
    }

    public class When_parsing_M204_legacy_format_with_S : SetAccelerationCommand_Tests
    {
        public When_parsing_M204_legacy_format_with_S()
        {
            Input = new ExtendedCommandGCode("M204 S800");
        }

        [Test]
        public void It_should_parse_S_parameter() => Subject.S.Should().Be(800);

        [Test]
        public void It_should_not_have_P_parameter() => Subject.P.Should().BeNull();

        [Test]
        public void It_should_not_have_R_parameter() => Subject.R.Should().BeNull();

        [Test]
        public void It_should_use_legacy_format() => Subject.UsesLegacyFormat.Should().BeTrue();
    }

    public class When_parsing_M204_with_S_and_P_override : SetAccelerationCommand_Tests
    {
        public When_parsing_M204_with_S_and_P_override()
        {
            Input = new ExtendedCommandGCode("M204 S800 P1200");
        }

        [Test]
        public void It_should_parse_S_parameter() => Subject.S.Should().Be(800);

        [Test]
        public void It_should_parse_P_parameter() => Subject.P.Should().Be(1200);

        [Test]
        public void It_should_use_legacy_format() => Subject.UsesLegacyFormat.Should().BeTrue();
    }

    public class When_parsing_M204_with_S_and_R_override : SetAccelerationCommand_Tests
    {
        public When_parsing_M204_with_S_and_R_override()
        {
            Input = new ExtendedCommandGCode("M204 S800 R1500");
        }

        [Test]
        public void It_should_parse_S_parameter() => Subject.S.Should().Be(800);

        [Test]
        public void It_should_parse_R_parameter() => Subject.R.Should().Be(1500);

        [Test]
        public void It_should_use_legacy_format() => Subject.UsesLegacyFormat.Should().BeTrue();
    }

    public class When_parsing_M204_with_P_and_R : SetAccelerationCommand_Tests
    {
        public When_parsing_M204_with_P_and_R()
        {
            Input = new ExtendedCommandGCode("M204 P1000 R1500");
        }

        [Test]
        public void It_should_parse_P_parameter() => Subject.P.Should().Be(1000);

        [Test]
        public void It_should_parse_R_parameter() => Subject.R.Should().Be(1500);

        [Test]
        public void It_should_not_have_T_parameter() => Subject.T.Should().BeNull();

        [Test]
        public void It_should_not_have_S_parameter() => Subject.S.Should().BeNull();
    }

    public class When_parsing_M204_with_P_and_T : SetAccelerationCommand_Tests
    {
        public When_parsing_M204_with_P_and_T()
        {
            Input = new ExtendedCommandGCode("M204 P1000 T2000");
        }

        [Test]
        public void It_should_parse_P_parameter() => Subject.P.Should().Be(1000);

        [Test]
        public void It_should_parse_T_parameter() => Subject.T.Should().Be(2000);

        [Test]
        public void It_should_not_have_R_parameter() => Subject.R.Should().BeNull();
    }

    public class When_parsing_M204_with_R_and_T : SetAccelerationCommand_Tests
    {
        public When_parsing_M204_with_R_and_T()
        {
            Input = new ExtendedCommandGCode("M204 R1500 T2000");
        }

        [Test]
        public void It_should_parse_R_parameter() => Subject.R.Should().Be(1500);

        [Test]
        public void It_should_parse_T_parameter() => Subject.T.Should().Be(2000);

        [Test]
        public void It_should_not_have_P_parameter() => Subject.P.Should().BeNull();
    }

    public class When_parsing_M204_with_decimal_values : SetAccelerationCommand_Tests
    {
        public When_parsing_M204_with_decimal_values()
        {
            Input = new ExtendedCommandGCode("M204 P1234.56 R1345.67 T2456.78");
        }

        [Test]
        public void It_should_parse_P_as_decimal() => Subject.P.Should().Be(1234.56m);

        [Test]
        public void It_should_parse_R_as_decimal() => Subject.R.Should().Be(1345.67m);

        [Test]
        public void It_should_parse_T_as_decimal() => Subject.T.Should().Be(2456.78m);
    }

    public class When_parsing_M204_with_zero_values : SetAccelerationCommand_Tests
    {
        public When_parsing_M204_with_zero_values()
        {
            Input = new ExtendedCommandGCode("M204 P0 R0 T0");
        }

        [Test]
        public void It_should_parse_P_as_zero() => Subject.P.Should().Be(0);

        [Test]
        public void It_should_parse_R_as_zero() => Subject.R.Should().Be(0);

        [Test]
        public void It_should_parse_T_as_zero() => Subject.T.Should().Be(0);
    }

    public class When_parsing_M204_with_only_S_zero : SetAccelerationCommand_Tests
    {
        public When_parsing_M204_with_only_S_zero()
        {
            Input = new ExtendedCommandGCode("M204 S0");
        }

        [Test]
        public void It_should_parse_S_as_zero() => Subject.S.Should().Be(0);
    }

    public class When_parsing_M204_with_mixed_case_P : SetAccelerationCommand_Tests
    {
        public When_parsing_M204_with_mixed_case_P()
        {
            Input = new ExtendedCommandGCode("M204 p1500");
        }

        [Test]
        public void It_should_parse_lowercase_p() => Subject.P.Should().Be(1500);
    }

    public class When_parsing_M204_with_mixed_case_R : SetAccelerationCommand_Tests
    {
        public When_parsing_M204_with_mixed_case_R()
        {
            Input = new ExtendedCommandGCode("M204 r2500");
        }

        [Test]
        public void It_should_parse_lowercase_r() => Subject.R.Should().Be(2500);
    }

    public class When_parsing_M204_with_mixed_case_T : SetAccelerationCommand_Tests
    {
        public When_parsing_M204_with_mixed_case_T()
        {
            Input = new ExtendedCommandGCode("M204 t3000");
        }

        [Test]
        public void It_should_parse_lowercase_t() => Subject.T.Should().Be(3000);
    }

    public class When_parsing_M204_with_mixed_case_S : SetAccelerationCommand_Tests
    {
        public When_parsing_M204_with_mixed_case_S()
        {
            Input = new ExtendedCommandGCode("M204 s900");
        }

        [Test]
        public void It_should_parse_lowercase_s() => Subject.S.Should().Be(900);

        [Test]
        public void It_should_recognize_as_legacy_format() => Subject.UsesLegacyFormat.Should().BeTrue();
    }

    public class When_parsing_M204_with_no_spaces : SetAccelerationCommand_Tests
    {
        public When_parsing_M204_with_no_spaces()
        {
            Input = new ExtendedCommandGCode("M204P1000R1500T1200");
        }

        [Test]
        public void It_should_parse_P_parameter() => Subject.P.Should().Be(1000);

        [Test]
        public void It_should_parse_R_parameter() => Subject.R.Should().Be(1500);

        [Test]
        public void It_should_parse_T_parameter() => Subject.T.Should().Be(1200);
    }

    public class When_parsing_M204_with_mixed_spacing : SetAccelerationCommand_Tests
    {
        public When_parsing_M204_with_mixed_spacing()
        {
            Input = new ExtendedCommandGCode("M204  P1000   R1500 T1200");
        }

        [Test]
        public void It_should_parse_P_parameter() => Subject.P.Should().Be(1000);

        [Test]
        public void It_should_parse_R_parameter() => Subject.R.Should().Be(1500);

        [Test]
        public void It_should_parse_T_parameter() => Subject.T.Should().Be(1200);
    }

    public class When_parsing_M204_with_trailing_comment : SetAccelerationCommand_Tests
    {
        public When_parsing_M204_with_trailing_comment()
        {
            Input = new ExtendedCommandGCode("M204 P1000 R1500 ; set accelerations");
        }

        [Test]
        public void It_should_parse_P_parameter() => Subject.P.Should().Be(1000);

        [Test]
        public void It_should_parse_R_parameter() => Subject.R.Should().Be(1500);

        [Test]
        public void It_should_not_parse_comment_as_parameter() => Subject.T.Should().BeNull();
    }

    public class When_parsing_M204_with_comment_only : SetAccelerationCommand_Tests
    {
        public When_parsing_M204_with_comment_only()
        {
            Input = new ExtendedCommandGCode("M204 ; comment without parameters");
        }

        [Test]
        public void It_should_not_have_P_parameter() => Subject.P.Should().BeNull();

        [Test]
        public void It_should_not_have_R_parameter() => Subject.R.Should().BeNull();

        [Test]
        public void It_should_not_have_T_parameter() => Subject.T.Should().BeNull();

        [Test]
        public void It_should_not_have_S_parameter() => Subject.S.Should().BeNull();
    }

    public class When_parsing_M204_with_no_parameters : SetAccelerationCommand_Tests
    {
        public When_parsing_M204_with_no_parameters()
        {
            Input = new ExtendedCommandGCode("M204");
        }

        [Test]
        public void It_should_not_have_P_parameter() => Subject.P.Should().BeNull();

        [Test]
        public void It_should_not_have_R_parameter() => Subject.R.Should().BeNull();

        [Test]
        public void It_should_not_have_T_parameter() => Subject.T.Should().BeNull();

        [Test]
        public void It_should_not_have_S_parameter() => Subject.S.Should().BeNull();
    }

    public class When_parsing_M204_with_typical_print_accel : SetAccelerationCommand_Tests
    {
        public When_parsing_M204_with_typical_print_accel()
        {
            Input = new ExtendedCommandGCode("M204 P1500");
        }

        [Test]
        public void It_should_parse_typical_print_acceleration() => Subject.P.Should().Be(1500);
    }

    public class When_parsing_M204_with_typical_retract_accel : SetAccelerationCommand_Tests
    {
        public When_parsing_M204_with_typical_retract_accel()
        {
            Input = new ExtendedCommandGCode("M204 R3000");
        }

        [Test]
        public void It_should_parse_typical_retract_acceleration() => Subject.R.Should().Be(3000);
    }

    public class When_parsing_M204_with_typical_travel_accel : SetAccelerationCommand_Tests
    {
        public When_parsing_M204_with_typical_travel_accel()
        {
            Input = new ExtendedCommandGCode("M204 T2000");
        }

        [Test]
        public void It_should_parse_typical_travel_acceleration() => Subject.T.Should().Be(2000);
    }

    public class When_parsing_M204_with_high_accel_values : SetAccelerationCommand_Tests
    {
        public When_parsing_M204_with_high_accel_values()
        {
            Input = new ExtendedCommandGCode("M204 P5000 R5000 T5000");
        }

        [Test]
        public void It_should_parse_P_high_value() => Subject.P.Should().Be(5000);

        [Test]
        public void It_should_parse_R_high_value() => Subject.R.Should().Be(5000);

        [Test]
        public void It_should_parse_T_high_value() => Subject.T.Should().Be(5000);
    }

    public class When_parsing_M204_with_low_accel_values : SetAccelerationCommand_Tests
    {
        public When_parsing_M204_with_low_accel_values()
        {
            Input = new ExtendedCommandGCode("M204 P100 R150 T200");
        }

        [Test]
        public void It_should_parse_P_low_value() => Subject.P.Should().Be(100);

        [Test]
        public void It_should_parse_R_low_value() => Subject.R.Should().Be(150);

        [Test]
        public void It_should_parse_T_low_value() => Subject.T.Should().Be(200);
    }

    public class When_parsing_M204_with_negative_P_value : SetAccelerationCommand_Tests
    {
        public When_parsing_M204_with_negative_P_value()
        {
            Input = new ExtendedCommandGCode("M204 P-1000");
        }

        [Test]
        public void It_should_parse_negative_P_value() => Subject.P.Should().Be(-1000);
    }

    public class When_parsing_M204_with_large_decimal : SetAccelerationCommand_Tests
    {
        public When_parsing_M204_with_large_decimal()
        {
            Input = new ExtendedCommandGCode("M204 P1000.123456789");
        }

        [Test]
        public void It_should_parse_large_decimal() => Subject.P.Should().Be(1000.123456789m);
    }

    public class When_formatting_M204_with_all_parameters : SetAccelerationCommand_Tests
    {
        public When_formatting_M204_with_all_parameters()
        {
            Input = new ExtendedCommandGCode("M204 P1000 R1500 T1200");
        }

        [Test]
        public void It_should_include_motion_indicator() =>
            Subject.ToHumanReadableString().Should().StartWith("(motion)");

        [Test]
        public void It_should_include_set_acceleration_label() =>
            Subject.ToHumanReadableString().Should().Contain("Set Acceleration");

        [Test]
        public void It_should_include_P_value() =>
            Subject.ToHumanReadableString().Should().Contain("P=1000");

        [Test]
        public void It_should_include_R_value() =>
            Subject.ToHumanReadableString().Should().Contain("R=1500");

        [Test]
        public void It_should_include_T_value() =>
            Subject.ToHumanReadableString().Should().Contain("T=1200");
    }

    public class When_formatting_M204_with_only_P : SetAccelerationCommand_Tests
    {
        public When_formatting_M204_with_only_P()
        {
            Input = new ExtendedCommandGCode("M204 P1000");
        }

        [Test]
        public void It_should_include_P_value() =>
            Subject.ToHumanReadableString().Should().Contain("P=1000");

        [Test]
        public void It_should_not_include_R_value() =>
            Subject.ToHumanReadableString().Should().NotContain("R=");

        [Test]
        public void It_should_not_include_T_value() =>
            Subject.ToHumanReadableString().Should().NotContain("T=");

        [Test]
        public void It_should_not_include_S_value() =>
            Subject.ToHumanReadableString().Should().NotContain("S=");
    }

    public class When_formatting_M204_with_legacy_S : SetAccelerationCommand_Tests
    {
        public When_formatting_M204_with_legacy_S()
        {
            Input = new ExtendedCommandGCode("M204 S800");
        }

        [Test]
        public void It_should_include_S_value() =>
            Subject.ToHumanReadableString().Should().Contain("S=800");

        [Test]
        public void It_should_not_include_P_value() =>
            Subject.ToHumanReadableString().Should().NotContain("P=");
    }

    public class When_formatting_M204_with_no_parameters : SetAccelerationCommand_Tests
    {
        public When_formatting_M204_with_no_parameters()
        {
            Input = new ExtendedCommandGCode("M204");
        }

        [Test]
        public void It_should_indicate_no_parameters() =>
            Subject.ToHumanReadableString().Should().Contain("no parameters");
    }

    public class When_formatting_M204_with_decimal_values : SetAccelerationCommand_Tests
    {
        public When_formatting_M204_with_decimal_values()
        {
            Input = new ExtendedCommandGCode("M204 P1234.56 R1345.67");
        }

        [Test]
        public void It_should_format_decimal_P_value() =>
            Subject.ToHumanReadableString().Should().Contain("P=1234.56");

        [Test]
        public void It_should_format_decimal_R_value() =>
            Subject.ToHumanReadableString().Should().Contain("R=1345.67");
    }

    public class When_preserving_original_statement : SetAccelerationCommand_Tests
    {
        public When_preserving_original_statement()
        {
            Input = new ExtendedCommandGCode("M204 P1000 R1500 T1200");
        }

        [Test]
        public void It_should_preserve_original_statement() =>
            Subject.OriginalStatement.Should().Be("M204 P1000 R1500 T1200");
    }

    public class When_preserving_original_statement_with_comment : SetAccelerationCommand_Tests
    {
        public When_preserving_original_statement_with_comment()
        {
            Input = new ExtendedCommandGCode("M204 P1000 R1500 ; accelerations");
        }

        [Test]
        public void It_should_preserve_original_statement_with_comment() =>
            Subject.OriginalStatement.Should().Be("M204 P1000 R1500 ; accelerations");
    }

    public class When_checking_command_number : SetAccelerationCommand_Tests
    {
        public When_checking_command_number()
        {
            Input = new ExtendedCommandGCode("M204 P1000");
        }

        [Test]
        public void It_should_have_correct_command_number() =>
            Subject.CommandNumber.Should().Be(204);
    }

    public class When_parsing_parameters_with_unknown_keys : SetAccelerationCommand_Tests
    {
        public When_parsing_parameters_with_unknown_keys()
        {
            Input = new ExtendedCommandGCode("M204 P1000 R1500 X10 Y20");
        }

        [Test]
        public void It_should_parse_known_P_parameter() => Subject.P.Should().Be(1000);

        [Test]
        public void It_should_parse_known_R_parameter() => Subject.R.Should().Be(1500);

        [Test]
        public void It_should_not_have_T_parameter() => Subject.T.Should().BeNull();
    }

    public class When_parsing_S_with_decimal : SetAccelerationCommand_Tests
    {
        public When_parsing_S_with_decimal()
        {
            Input = new ExtendedCommandGCode("M204 S999.99");
        }

        [Test]
        public void It_should_parse_S_as_decimal() => Subject.S.Should().Be(999.99m);

        [Test]
        public void It_should_recognize_as_legacy_format() => Subject.UsesLegacyFormat.Should().BeTrue();
    }

    public class When_parsing_all_parameters_as_decimals : SetAccelerationCommand_Tests
    {
        public When_parsing_all_parameters_as_decimals()
        {
            Input = new ExtendedCommandGCode("M204 P1111.11 R2222.22 T3333.33 S4444.44");
        }

        [Test]
        public void It_should_parse_P_as_decimal() => Subject.P.Should().Be(1111.11m);

        [Test]
        public void It_should_parse_R_as_decimal() => Subject.R.Should().Be(2222.22m);

        [Test]
        public void It_should_parse_T_as_decimal() => Subject.T.Should().Be(3333.33m);

        [Test]
        public void It_should_parse_S_as_decimal() => Subject.S.Should().Be(4444.44m);
    }

    public class When_parsing_multiple_P_values_last_wins : SetAccelerationCommand_Tests
    {
        public When_parsing_multiple_P_values_last_wins()
        {
            Input = new ExtendedCommandGCode("M204 P1000 P2000");
        }

        [Test]
        public void It_should_use_last_P_value() => Subject.P.Should().Be(2000);
    }

    public class When_parsing_multiple_R_values_last_wins : SetAccelerationCommand_Tests
    {
        public When_parsing_multiple_R_values_last_wins()
        {
            Input = new ExtendedCommandGCode("M204 R1000 R3000");
        }

        [Test]
        public void It_should_use_last_R_value() => Subject.R.Should().Be(3000);
    }

    public class When_parsing_multiple_T_values_last_wins : SetAccelerationCommand_Tests
    {
        public When_parsing_multiple_T_values_last_wins()
        {
            Input = new ExtendedCommandGCode("M204 T1000 T4000");
        }

        [Test]
        public void It_should_use_last_T_value() => Subject.T.Should().Be(4000);
    }

    public class When_parsing_multiple_S_values_last_wins : SetAccelerationCommand_Tests
    {
        public When_parsing_multiple_S_values_last_wins()
        {
            Input = new ExtendedCommandGCode("M204 S500 S800");
        }

        [Test]
        public void It_should_use_last_S_value() => Subject.S.Should().Be(800);

        [Test]
        public void It_should_recognize_as_legacy_format() => Subject.UsesLegacyFormat.Should().BeTrue();
    }

    public class When_inheriting_from_extended_command : SetAccelerationCommand_Tests
    {
        public When_inheriting_from_extended_command()
        {
            Input = new ExtendedCommandGCode("M204 P1000");
        }

        [Test]
        public void It_should_be_instance_of_extended_command() =>
            Subject.Should().BeAssignableTo<ExtendedCommandGCode>();

        [Test]
        public void It_should_be_instance_of_base_gcode_command() =>
            Subject.Should().BeAssignableTo<BaseGCodeCommand>();
    }

    public class When_parsing_very_small_decimal_values : SetAccelerationCommand_Tests
    {
        public When_parsing_very_small_decimal_values()
        {
            Input = new ExtendedCommandGCode("M204 P0.01 R0.02 T0.03");
        }

        [Test]
        public void It_should_parse_very_small_P() => Subject.P.Should().Be(0.01m);

        [Test]
        public void It_should_parse_very_small_R() => Subject.R.Should().Be(0.02m);

        [Test]
        public void It_should_parse_very_small_T() => Subject.T.Should().Be(0.03m);
    }
}
