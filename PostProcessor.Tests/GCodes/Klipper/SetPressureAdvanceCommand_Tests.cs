using System;
using FluentAssertions;
using NUnit.Framework;
using PostProcessor.Core.GCodes.Klipper;

namespace PostProcessor.Tests.GCodes.Klipper;

[TestFixture]
public class SetPressureAdvanceCommand_Tests
{
    protected Lazy<SetPressureAdvanceCommand> Subject;

    #region Single Parameter Tests

    public class When_parsing_with_advance_only : SetPressureAdvanceCommand_Tests
    {
        public When_parsing_with_advance_only()
        {
            Subject = new(() => new SetPressureAdvanceCommand("SET_PRESSURE_ADVANCE ADVANCE=0.022"));
        }

        [Test]
        public void It_should_parse_command_name()
            => Subject.Value.CommandName.Should().Be("SET_PRESSURE_ADVANCE");

        [Test]
        public void It_should_parse_advance_parameter()
            => Subject.Value.Advance.Should().Be(0.022m);

        [Test]
        public void It_should_have_null_smooth_time()
            => Subject.Value.SmoothTime.Should().BeNull();

        [Test]
        public void It_should_have_null_extruder()
            => Subject.Value.Extruder.Should().BeNull();

        [Test]
        public void It_should_have_one_parameter()
            => Subject.Value.Parameters.Should().HaveCount(1);

        [Test]
        public void It_should_preserve_original_statement()
            => Subject.Value.OriginalStatement.Should().Be("SET_PRESSURE_ADVANCE ADVANCE=0.022");
    }

    public class When_parsing_with_smooth_time_only : SetPressureAdvanceCommand_Tests
    {
        public When_parsing_with_smooth_time_only()
        {
            Subject = new(() => new SetPressureAdvanceCommand("SET_PRESSURE_ADVANCE SMOOTH_TIME=0.02"));
        }

        [Test]
        public void It_should_parse_smooth_time_parameter()
            => Subject.Value.SmoothTime.Should().Be(0.02m);

        [Test]
        public void It_should_have_null_advance()
            => Subject.Value.Advance.Should().BeNull();

        [Test]
        public void It_should_have_null_extruder()
            => Subject.Value.Extruder.Should().BeNull();
    }

    public class When_parsing_with_extruder_only : SetPressureAdvanceCommand_Tests
    {
        public When_parsing_with_extruder_only()
        {
            Subject = new(() => new SetPressureAdvanceCommand("SET_PRESSURE_ADVANCE EXTRUDER=extruder"));
        }

        [Test]
        public void It_should_parse_extruder_parameter()
            => Subject.Value.Extruder.Should().Be("extruder");

        [Test]
        public void It_should_have_null_advance()
            => Subject.Value.Advance.Should().BeNull();

        [Test]
        public void It_should_have_null_smooth_time()
            => Subject.Value.SmoothTime.Should().BeNull();
    }

    #endregion

    #region Multi-Parameter Tests

    public class When_parsing_with_advance_and_smooth_time : SetPressureAdvanceCommand_Tests
    {
        public When_parsing_with_advance_and_smooth_time()
        {
            Subject = new(() => new SetPressureAdvanceCommand("SET_PRESSURE_ADVANCE ADVANCE=0.022 SMOOTH_TIME=0.02"));
        }

        [Test]
        public void It_should_parse_advance()
            => Subject.Value.Advance.Should().Be(0.022m);

        [Test]
        public void It_should_parse_smooth_time()
            => Subject.Value.SmoothTime.Should().Be(0.02m);

        [Test]
        public void It_should_have_null_extruder()
            => Subject.Value.Extruder.Should().BeNull();

        [Test]
        public void It_should_have_two_parameters()
            => Subject.Value.Parameters.Should().HaveCount(2);
    }

    public class When_parsing_with_advance_and_extruder : SetPressureAdvanceCommand_Tests
    {
        public When_parsing_with_advance_and_extruder()
        {
            Subject = new(() => new SetPressureAdvanceCommand("SET_PRESSURE_ADVANCE ADVANCE=0.025 EXTRUDER=extruder1"));
        }

        [Test]
        public void It_should_parse_advance()
            => Subject.Value.Advance.Should().Be(0.025m);

        [Test]
        public void It_should_parse_extruder()
            => Subject.Value.Extruder.Should().Be("extruder1");

        [Test]
        public void It_should_have_null_smooth_time()
            => Subject.Value.SmoothTime.Should().BeNull();
    }

    public class When_parsing_with_smooth_time_and_extruder : SetPressureAdvanceCommand_Tests
    {
        public When_parsing_with_smooth_time_and_extruder()
        {
            Subject = new(() => new SetPressureAdvanceCommand("SET_PRESSURE_ADVANCE SMOOTH_TIME=0.025 EXTRUDER=extruder2"));
        }

        [Test]
        public void It_should_parse_smooth_time()
            => Subject.Value.SmoothTime.Should().Be(0.025m);

        [Test]
        public void It_should_parse_extruder()
            => Subject.Value.Extruder.Should().Be("extruder2");

        [Test]
        public void It_should_have_null_advance()
            => Subject.Value.Advance.Should().BeNull();
    }

    public class When_parsing_with_all_three_parameters : SetPressureAdvanceCommand_Tests
    {
        public When_parsing_with_all_three_parameters()
        {
            Subject = new(() => new SetPressureAdvanceCommand(
                "SET_PRESSURE_ADVANCE ADVANCE=0.022 SMOOTH_TIME=0.02 EXTRUDER=extruder"));
        }

        [Test]
        public void It_should_parse_advance()
            => Subject.Value.Advance.Should().Be(0.022m);

        [Test]
        public void It_should_parse_smooth_time()
            => Subject.Value.SmoothTime.Should().Be(0.02m);

        [Test]
        public void It_should_parse_extruder()
            => Subject.Value.Extruder.Should().Be("extruder");

        [Test]
        public void It_should_have_three_parameters()
            => Subject.Value.Parameters.Should().HaveCount(3);
    }

    #endregion

    #region Decimal Precision Tests

    public class When_parsing_decimal_advance_0022 : SetPressureAdvanceCommand_Tests
    {
        public When_parsing_decimal_advance_0022()
        {
            Subject = new(() => new SetPressureAdvanceCommand("SET_PRESSURE_ADVANCE ADVANCE=0.022"));
        }

        [Test]
        public void It_should_parse_decimal_precision()
            => Subject.Value.Advance.Should().Be(0.022m);
    }

    public class When_parsing_decimal_advance_005 : SetPressureAdvanceCommand_Tests
    {
        public When_parsing_decimal_advance_005()
        {
            Subject = new(() => new SetPressureAdvanceCommand("SET_PRESSURE_ADVANCE ADVANCE=0.05"));
        }

        [Test]
        public void It_should_parse_decimal_precision()
            => Subject.Value.Advance.Should().Be(0.05m);
    }

    public class When_parsing_decimal_advance_01 : SetPressureAdvanceCommand_Tests
    {
        public When_parsing_decimal_advance_01()
        {
            Subject = new(() => new SetPressureAdvanceCommand("SET_PRESSURE_ADVANCE ADVANCE=0.1"));
        }

        [Test]
        public void It_should_parse_decimal_precision()
            => Subject.Value.Advance.Should().Be(0.1m);
    }

    public class When_parsing_decimal_smooth_time_002 : SetPressureAdvanceCommand_Tests
    {
        public When_parsing_decimal_smooth_time_002()
        {
            Subject = new(() => new SetPressureAdvanceCommand("SET_PRESSURE_ADVANCE SMOOTH_TIME=0.002"));
        }

        [Test]
        public void It_should_parse_decimal_precision()
            => Subject.Value.SmoothTime.Should().Be(0.002m);
    }

    public class When_parsing_decimal_smooth_time_005 : SetPressureAdvanceCommand_Tests
    {
        public When_parsing_decimal_smooth_time_005()
        {
            Subject = new(() => new SetPressureAdvanceCommand("SET_PRESSURE_ADVANCE SMOOTH_TIME=0.005"));
        }

        [Test]
        public void It_should_parse_decimal_precision()
            => Subject.Value.SmoothTime.Should().Be(0.005m);
    }

    public class When_parsing_integer_advance : SetPressureAdvanceCommand_Tests
    {
        public When_parsing_integer_advance()
        {
            Subject = new(() => new SetPressureAdvanceCommand("SET_PRESSURE_ADVANCE ADVANCE=1"));
        }

        [Test]
        public void It_should_parse_integer_as_decimal()
            => Subject.Value.Advance.Should().Be(1m);
    }

    public class When_parsing_many_decimal_places : SetPressureAdvanceCommand_Tests
    {
        public When_parsing_many_decimal_places()
        {
            Subject = new(() => new SetPressureAdvanceCommand("SET_PRESSURE_ADVANCE ADVANCE=0.022456"));
        }

        [Test]
        public void It_should_preserve_decimal_precision()
            => Subject.Value.Advance.Should().Be(0.022456m);
    }

    #endregion

    #region Zero Values

    public class When_parsing_zero_advance : SetPressureAdvanceCommand_Tests
    {
        public When_parsing_zero_advance()
        {
            Subject = new(() => new SetPressureAdvanceCommand("SET_PRESSURE_ADVANCE ADVANCE=0"));
        }

        [Test]
        public void It_should_parse_zero_as_valid()
            => Subject.Value.Advance.Should().Be(0m);

        [Test]
        public void It_should_represent_disabled_pressure_advance()
            => Subject.Value.Advance.Should().Be(0m);
    }

    public class When_parsing_zero_decimal_advance : SetPressureAdvanceCommand_Tests
    {
        public When_parsing_zero_decimal_advance()
        {
            Subject = new(() => new SetPressureAdvanceCommand("SET_PRESSURE_ADVANCE ADVANCE=0.0"));
        }

        [Test]
        public void It_should_parse_zero_as_valid()
            => Subject.Value.Advance.Should().Be(0m);
    }

    public class When_parsing_zero_smooth_time : SetPressureAdvanceCommand_Tests
    {
        public When_parsing_zero_smooth_time()
        {
            Subject = new(() => new SetPressureAdvanceCommand("SET_PRESSURE_ADVANCE SMOOTH_TIME=0"));
        }

        [Test]
        public void It_should_parse_zero_as_valid()
            => Subject.Value.SmoothTime.Should().Be(0m);
    }

    #endregion

    #region Extruder Names

    public class When_parsing_extruder_name_default : SetPressureAdvanceCommand_Tests
    {
        public When_parsing_extruder_name_default()
        {
            Subject = new(() => new SetPressureAdvanceCommand("SET_PRESSURE_ADVANCE ADVANCE=0.022 EXTRUDER=extruder"));
        }

        [Test]
        public void It_should_parse_default_extruder_name()
            => Subject.Value.Extruder.Should().Be("extruder");
    }

    public class When_parsing_extruder_name_extruder1 : SetPressureAdvanceCommand_Tests
    {
        public When_parsing_extruder_name_extruder1()
        {
            Subject = new(() => new SetPressureAdvanceCommand("SET_PRESSURE_ADVANCE ADVANCE=0.022 EXTRUDER=extruder1"));
        }

        [Test]
        public void It_should_parse_extruder1_name()
            => Subject.Value.Extruder.Should().Be("extruder1");
    }

    public class When_parsing_extruder_name_extruder2 : SetPressureAdvanceCommand_Tests
    {
        public When_parsing_extruder_name_extruder2()
        {
            Subject = new(() => new SetPressureAdvanceCommand("SET_PRESSURE_ADVANCE ADVANCE=0.022 EXTRUDER=extruder2"));
        }

        [Test]
        public void It_should_parse_extruder2_name()
            => Subject.Value.Extruder.Should().Be("extruder2");
    }

    public class When_parsing_custom_extruder_name : SetPressureAdvanceCommand_Tests
    {
        public When_parsing_custom_extruder_name()
        {
            Subject = new(() => new SetPressureAdvanceCommand("SET_PRESSURE_ADVANCE ADVANCE=0.022 EXTRUDER=extruder_3"));
        }

        [Test]
        public void It_should_parse_custom_extruder_name()
            => Subject.Value.Extruder.Should().Be("extruder_3");
    }

    #endregion

    #region Case Insensitivity

    public class When_parsing_with_lowercase_parameter_keys : SetPressureAdvanceCommand_Tests
    {
        public When_parsing_with_lowercase_parameter_keys()
        {
            Subject = new(() => new SetPressureAdvanceCommand(
                "SET_PRESSURE_ADVANCE advance=0.022 smooth_time=0.02 extruder=extruder"));
        }

        [Test]
        public void It_should_parse_advance_case_insensitively()
            => Subject.Value.Advance.Should().Be(0.022m);

        [Test]
        public void It_should_parse_smooth_time_case_insensitively()
            => Subject.Value.SmoothTime.Should().Be(0.02m);

        [Test]
        public void It_should_parse_extruder_case_insensitively()
            => Subject.Value.Extruder.Should().Be("extruder");
    }

    public class When_parsing_with_mixed_case_parameter_keys : SetPressureAdvanceCommand_Tests
    {
        public When_parsing_with_mixed_case_parameter_keys()
        {
            Subject = new(() => new SetPressureAdvanceCommand(
                "SET_PRESSURE_ADVANCE Advance=0.022 SMOOTH_TIME=0.02 Extruder=extruder"));
        }

        [Test]
        public void It_should_parse_advance()
            => Subject.Value.Advance.Should().Be(0.022m);

        [Test]
        public void It_should_parse_smooth_time()
            => Subject.Value.SmoothTime.Should().Be(0.02m);

        [Test]
        public void It_should_parse_extruder()
            => Subject.Value.Extruder.Should().Be("extruder");
    }

    #endregion

    #region ToHumanReadableString Tests

    public class When_generating_string_with_advance_only : SetPressureAdvanceCommand_Tests
    {
        public When_generating_string_with_advance_only()
        {
            Subject = new(() => new SetPressureAdvanceCommand("SET_PRESSURE_ADVANCE ADVANCE=0.022"));
        }

        [Test]
        public void It_should_include_klipper_indicator()
            => Subject.Value.ToHumanReadableString().Should().Contain("(klipper)");

        [Test]
        public void It_should_include_advance_value()
            => Subject.Value.ToHumanReadableString().Should().Contain("0.022");

        [Test]
        public void It_should_have_expected_format()
            => Subject.Value.ToHumanReadableString().Should().Be("(klipper) Set Pressure Advance=0.022");
    }

    public class When_generating_string_with_smooth_time_only : SetPressureAdvanceCommand_Tests
    {
        public When_generating_string_with_smooth_time_only()
        {
            Subject = new(() => new SetPressureAdvanceCommand("SET_PRESSURE_ADVANCE SMOOTH_TIME=0.02"));
        }

        [Test]
        public void It_should_include_smooth_time_value()
            => Subject.Value.ToHumanReadableString().Should().Contain("0.02");

        [Test]
        public void It_should_have_expected_format()
            => Subject.Value.ToHumanReadableString().Should().Be("(klipper) Set Pressure SmoothTime=0.02");
    }

    public class When_generating_string_with_extruder_only : SetPressureAdvanceCommand_Tests
    {
        public When_generating_string_with_extruder_only()
        {
            Subject = new(() => new SetPressureAdvanceCommand("SET_PRESSURE_ADVANCE EXTRUDER=extruder1"));
        }

        [Test]
        public void It_should_include_extruder_name()
            => Subject.Value.ToHumanReadableString().Should().Contain("extruder1");

        [Test]
        public void It_should_have_expected_format()
            => Subject.Value.ToHumanReadableString().Should().Be("(klipper) Set Pressure Extruder=extruder1");
    }

    public class When_generating_string_with_all_three_parameters : SetPressureAdvanceCommand_Tests
    {
        public When_generating_string_with_all_three_parameters()
        {
            Subject = new(() => new SetPressureAdvanceCommand(
                "SET_PRESSURE_ADVANCE ADVANCE=0.022 SMOOTH_TIME=0.02 EXTRUDER=extruder"));
        }

        [Test]
        public void It_should_include_all_values()
        {
            var str = Subject.Value.ToHumanReadableString();
            str.Should().Contain("0.022");
            str.Should().Contain("0.02");
            str.Should().Contain("extruder");
        }

        [Test]
        public void It_should_have_space_separated_list()
            => Subject.Value.ToHumanReadableString().Should().Contain(" ");

        [Test]
        public void It_should_have_expected_format()
            => Subject.Value.ToHumanReadableString().Should().Be("(klipper) Set Pressure Advance=0.022 SmoothTime=0.02 Extruder=extruder");
    }

    public class When_generating_string_with_advance_and_smooth_time : SetPressureAdvanceCommand_Tests
    {
        public When_generating_string_with_advance_and_smooth_time()
        {
            Subject = new(() => new SetPressureAdvanceCommand(
                "SET_PRESSURE_ADVANCE ADVANCE=0.022 SMOOTH_TIME=0.02"));
        }

        [Test]
        public void It_should_include_both_values()
        {
            var str = Subject.Value.ToHumanReadableString();
            str.Should().Contain("0.022");
            str.Should().Contain("0.02");
        }

        [Test]
        public void It_should_have_expected_format()
            => Subject.Value.ToHumanReadableString().Should().Be("(klipper) Set Pressure Advance=0.022 SmoothTime=0.02");
    }

    public class When_generating_string_with_no_parameters : SetPressureAdvanceCommand_Tests
    {
        public When_generating_string_with_no_parameters()
        {
            Subject = new(() => new SetPressureAdvanceCommand("SET_PRESSURE_ADVANCE"));
        }

        [Test]
        public void It_should_return_generic_command_name()
            => Subject.Value.ToHumanReadableString().Should().Be("(klipper) SET_PRESSURE_ADVANCE");
    }

    #endregion

    #region Missing Parameters Tests

    public class When_parsing_with_no_parameters : SetPressureAdvanceCommand_Tests
    {
        public When_parsing_with_no_parameters()
        {
            Subject = new(() => new SetPressureAdvanceCommand("SET_PRESSURE_ADVANCE"));
        }

        [Test]
        public void It_should_have_null_advance()
            => Subject.Value.Advance.Should().BeNull();

        [Test]
        public void It_should_have_null_smooth_time()
            => Subject.Value.SmoothTime.Should().BeNull();

        [Test]
        public void It_should_have_null_extruder()
            => Subject.Value.Extruder.Should().BeNull();

        [Test]
        public void It_should_have_no_parameters()
            => Subject.Value.Parameters.Should().BeEmpty();
    }

    #endregion

    #region Whitespace Handling

    public class When_parsing_with_extra_spaces : SetPressureAdvanceCommand_Tests
    {
        public When_parsing_with_extra_spaces()
        {
            Subject = new(() => new SetPressureAdvanceCommand(
                "SET_PRESSURE_ADVANCE  ADVANCE=0.022   SMOOTH_TIME=0.02"));
        }

        [Test]
        public void It_should_parse_advance_correctly()
            => Subject.Value.Advance.Should().Be(0.022m);

        [Test]
        public void It_should_parse_smooth_time_correctly()
            => Subject.Value.SmoothTime.Should().Be(0.02m);

        [Test]
        public void It_should_handle_multiple_spaces()
            => Subject.Value.Parameters.Should().HaveCount(2);
    }

    public class When_parsing_with_leading_trailing_spaces : SetPressureAdvanceCommand_Tests
    {
        public When_parsing_with_leading_trailing_spaces()
        {
            Subject = new(() => new SetPressureAdvanceCommand("  SET_PRESSURE_ADVANCE ADVANCE=0.022  "));
        }

        [Test]
        public void It_should_parse_advance_correctly()
            => Subject.Value.Advance.Should().Be(0.022m);

        [Test]
        public void It_should_trim_whitespace()
            => Subject.Value.CommandName.Should().Be("SET_PRESSURE_ADVANCE");
    }

    #endregion

    #region Comment Handling

    public class When_parsing_with_trailing_comment : SetPressureAdvanceCommand_Tests
    {
        public When_parsing_with_trailing_comment()
        {
            Subject = new(() => new SetPressureAdvanceCommand(
                "SET_PRESSURE_ADVANCE ADVANCE=0.022 SMOOTH_TIME=0.02 ; configure pressure advance"));
        }

        [Test]
        public void It_should_parse_advance_correctly()
            => Subject.Value.Advance.Should().Be(0.022m);

        [Test]
        public void It_should_parse_smooth_time_correctly()
            => Subject.Value.SmoothTime.Should().Be(0.02m);

        [Test]
        public void It_should_not_include_comment_as_parameter()
            => Subject.Value.Parameters.Should().HaveCount(2);

        [Test]
        public void It_should_preserve_original_statement_with_comment()
            => Subject.Value.OriginalStatement.Should().Contain("; configure pressure advance");
    }

    #endregion

    #region Base Command Constructor

    public class When_creating_from_base_klipper_command : SetPressureAdvanceCommand_Tests
    {
        public When_creating_from_base_klipper_command()
        {
            var baseCommand = new BaseKlipperCommand("SET_PRESSURE_ADVANCE ADVANCE=0.022 SMOOTH_TIME=0.02");
            Subject = new(() => new SetPressureAdvanceCommand(baseCommand));
        }

        [Test]
        public void It_should_parse_advance_correctly()
            => Subject.Value.Advance.Should().Be(0.022m);

        [Test]
        public void It_should_parse_smooth_time_correctly()
            => Subject.Value.SmoothTime.Should().Be(0.02m);

        [Test]
        public void It_should_preserve_original_statement()
            => Subject.Value.OriginalStatement.Should().Be("SET_PRESSURE_ADVANCE ADVANCE=0.022 SMOOTH_TIME=0.02");
    }

    #endregion

    #region Invalid Parameter Values

    public class When_parsing_with_invalid_advance_value : SetPressureAdvanceCommand_Tests
    {
        public When_parsing_with_invalid_advance_value()
        {
            Subject = new(() => new SetPressureAdvanceCommand("SET_PRESSURE_ADVANCE ADVANCE=notanumber"));
        }

        [Test]
        public void It_should_have_null_advance()
            => Subject.Value.Advance.Should().BeNull();

        [Test]
        public void It_should_still_be_parsed_as_command()
            => Subject.Value.CommandName.Should().Be("SET_PRESSURE_ADVANCE");
    }

    public class When_parsing_with_invalid_smooth_time_value : SetPressureAdvanceCommand_Tests
    {
        public When_parsing_with_invalid_smooth_time_value()
        {
            Subject = new(() => new SetPressureAdvanceCommand(
                "SET_PRESSURE_ADVANCE ADVANCE=0.022 SMOOTH_TIME=invalid"));
        }

        [Test]
        public void It_should_parse_advance()
            => Subject.Value.Advance.Should().Be(0.022m);

        [Test]
        public void It_should_have_null_smooth_time()
            => Subject.Value.SmoothTime.Should().BeNull();
    }

    #endregion

    #region Parameter Order Independence

    public class When_parameters_are_in_different_order_1 : SetPressureAdvanceCommand_Tests
    {
        public When_parameters_are_in_different_order_1()
        {
            Subject = new(() => new SetPressureAdvanceCommand(
                "SET_PRESSURE_ADVANCE SMOOTH_TIME=0.02 ADVANCE=0.022"));
        }

        [Test]
        public void It_should_parse_advance()
            => Subject.Value.Advance.Should().Be(0.022m);

        [Test]
        public void It_should_parse_smooth_time()
            => Subject.Value.SmoothTime.Should().Be(0.02m);
    }

    public class When_parameters_are_in_different_order_2 : SetPressureAdvanceCommand_Tests
    {
        public When_parameters_are_in_different_order_2()
        {
            Subject = new(() => new SetPressureAdvanceCommand(
                "SET_PRESSURE_ADVANCE EXTRUDER=extruder ADVANCE=0.025 SMOOTH_TIME=0.015"));
        }

        [Test]
        public void It_should_parse_extruder()
            => Subject.Value.Extruder.Should().Be("extruder");

        [Test]
        public void It_should_parse_advance()
            => Subject.Value.Advance.Should().Be(0.025m);

        [Test]
        public void It_should_parse_smooth_time()
            => Subject.Value.SmoothTime.Should().Be(0.015m);
    }

    #endregion

    #region Typical Production Values

    public class When_parsing_typical_production_values_1 : SetPressureAdvanceCommand_Tests
    {
        public When_parsing_typical_production_values_1()
        {
            Subject = new(() => new SetPressureAdvanceCommand("SET_PRESSURE_ADVANCE ADVANCE=0.022 SMOOTH_TIME=0.02"));
        }

        [Test]
        public void It_should_parse_typical_values()
        {
            Subject.Value.Advance.Should().Be(0.022m);
            Subject.Value.SmoothTime.Should().Be(0.02m);
        }
    }

    public class When_parsing_typical_production_values_2 : SetPressureAdvanceCommand_Tests
    {
        public When_parsing_typical_production_values_2()
        {
            Subject = new(() => new SetPressureAdvanceCommand("SET_PRESSURE_ADVANCE ADVANCE=0.05 SMOOTH_TIME=0.05"));
        }

        [Test]
        public void It_should_parse_typical_values()
        {
            Subject.Value.Advance.Should().Be(0.05m);
            Subject.Value.SmoothTime.Should().Be(0.05m);
        }
    }

    public class When_parsing_typical_production_values_3 : SetPressureAdvanceCommand_Tests
    {
        public When_parsing_typical_production_values_3()
        {
            Subject = new(() => new SetPressureAdvanceCommand(
                "SET_PRESSURE_ADVANCE ADVANCE=0.022 SMOOTH_TIME=0.02 EXTRUDER=extruder"));
        }

        [Test]
        public void It_should_parse_all_typical_values()
        {
            Subject.Value.Advance.Should().Be(0.022m);
            Subject.Value.SmoothTime.Should().Be(0.02m);
            Subject.Value.Extruder.Should().Be("extruder");
        }
    }

    public class When_parsing_multi_extruder_setup : SetPressureAdvanceCommand_Tests
    {
        public When_parsing_multi_extruder_setup()
        {
            Subject = new(() => new SetPressureAdvanceCommand("SET_PRESSURE_ADVANCE ADVANCE=0.025 EXTRUDER=extruder1"));
        }

        [Test]
        public void It_should_parse_extruder1_configuration()
            => Subject.Value.Extruder.Should().Be("extruder1");

        [Test]
        public void It_should_parse_advance_for_second_extruder()
            => Subject.Value.Advance.Should().Be(0.025m);
    }

    #endregion
}
