using System;
using FluentAssertions;
using NUnit.Framework;
using PostProcessor.Core.GCodes.Klipper;

// Note: Lazy<T> is available from System namespace in .NET 8

namespace PostProcessor.Tests.GCodes.Klipper;

[TestFixture]
public class SetFanSpeedKlipperCommand_Tests
{
    protected Lazy<SetFanSpeedKlipperCommand> Subject;

    #region Basic Parameter Parsing

    public class When_parsing_default_fan_with_speed : SetFanSpeedKlipperCommand_Tests
    {
        public When_parsing_default_fan_with_speed()
        {
            Subject = new(() => new SetFanSpeedKlipperCommand("SET_FAN_SPEED FAN=fan SPEED=0.5"));
        }

        [Test]
        public void It_should_parse_command_name()
            => Subject.Value.CommandName.Should().Be("SET_FAN_SPEED");

        [Test]
        public void It_should_parse_fan_parameter()
            => Subject.Value.Fan.Should().Be("fan");

        [Test]
        public void It_should_parse_speed_parameter()
            => Subject.Value.Speed.Should().Be(0.5m);

        [Test]
        public void It_should_preserve_original_statement()
            => Subject.Value.OriginalStatement.Should().Be("SET_FAN_SPEED FAN=fan SPEED=0.5");

        [Test]
        public void It_should_have_two_parameters()
            => Subject.Value.Parameters.Should().HaveCount(2);
    }

    public class When_parsing_named_fan_fan0 : SetFanSpeedKlipperCommand_Tests
    {
        public When_parsing_named_fan_fan0()
        {
            Subject = new(() => new SetFanSpeedKlipperCommand("SET_FAN_SPEED FAN=fan0 SPEED=0.75"));
        }

        [Test]
        public void It_should_parse_fan_name()
            => Subject.Value.Fan.Should().Be("fan0");

        [Test]
        public void It_should_parse_speed_value()
            => Subject.Value.Speed.Should().Be(0.75m);
    }

    public class When_parsing_named_fan_fan1 : SetFanSpeedKlipperCommand_Tests
    {
        public When_parsing_named_fan_fan1()
        {
            Subject = new(() => new SetFanSpeedKlipperCommand("SET_FAN_SPEED FAN=fan1 SPEED=0.25"));
        }

        [Test]
        public void It_should_parse_fan_name()
            => Subject.Value.Fan.Should().Be("fan1");

        [Test]
        public void It_should_parse_speed_value()
            => Subject.Value.Speed.Should().Be(0.25m);
    }

    #endregion

    #region Speed Values

    public class When_parsing_speed_as_decimal : SetFanSpeedKlipperCommand_Tests
    {
        public When_parsing_speed_as_decimal()
        {
            Subject = new(() => new SetFanSpeedKlipperCommand("SET_FAN_SPEED FAN=fan SPEED=0.5"));
        }

        [Test]
        public void It_should_parse_decimal_speed()
            => Subject.Value.Speed.Should().Be(0.5m);
    }

    public class When_parsing_speed_as_integer_zero : SetFanSpeedKlipperCommand_Tests
    {
        public When_parsing_speed_as_integer_zero()
        {
            Subject = new(() => new SetFanSpeedKlipperCommand("SET_FAN_SPEED FAN=fan SPEED=0"));
        }

        [Test]
        public void It_should_parse_integer_zero_as_decimal()
            => Subject.Value.Speed.Should().Be(0m);

        [Test]
        public void It_should_represent_fan_off()
            => Subject.Value.ToHumanReadableString().Should().Contain("0%");
    }

    public class When_parsing_speed_as_integer_one : SetFanSpeedKlipperCommand_Tests
    {
        public When_parsing_speed_as_integer_one()
        {
            Subject = new(() => new SetFanSpeedKlipperCommand("SET_FAN_SPEED FAN=fan SPEED=1"));
        }

        [Test]
        public void It_should_parse_integer_one_as_decimal()
            => Subject.Value.Speed.Should().Be(1m);

        [Test]
        public void It_should_represent_fan_at_full_speed()
            => Subject.Value.ToHumanReadableString().Should().Contain("100%");
    }

    public class When_parsing_speed_as_very_small_decimal : SetFanSpeedKlipperCommand_Tests
    {
        public When_parsing_speed_as_very_small_decimal()
        {
            Subject = new(() => new SetFanSpeedKlipperCommand("SET_FAN_SPEED FAN=fan SPEED=0.01"));
        }

        [Test]
        public void It_should_parse_small_decimal()
            => Subject.Value.Speed.Should().Be(0.01m);
    }

    public class When_parsing_speed_as_large_decimal : SetFanSpeedKlipperCommand_Tests
    {
        public When_parsing_speed_as_large_decimal()
        {
            Subject = new(() => new SetFanSpeedKlipperCommand("SET_FAN_SPEED FAN=fan SPEED=0.99"));
        }

        [Test]
        public void It_should_parse_large_decimal()
            => Subject.Value.Speed.Should().Be(0.99m);
    }

    #endregion

    #region Full Speed Range

    public class When_parsing_speed_at_minimum : SetFanSpeedKlipperCommand_Tests
    {
        public When_parsing_speed_at_minimum()
        {
            Subject = new(() => new SetFanSpeedKlipperCommand("SET_FAN_SPEED FAN=fan SPEED=0.0"));
        }

        [Test]
        public void It_should_parse_speed_zero()
            => Subject.Value.Speed.Should().Be(0.0m);

        [Test]
        public void It_should_represent_as_zero_percent()
            => Subject.Value.ToHumanReadableString().Should().Contain("0%");
    }

    public class When_parsing_speed_at_maximum : SetFanSpeedKlipperCommand_Tests
    {
        public When_parsing_speed_at_maximum()
        {
            Subject = new(() => new SetFanSpeedKlipperCommand("SET_FAN_SPEED FAN=fan SPEED=1.0"));
        }

        [Test]
        public void It_should_parse_speed_one()
            => Subject.Value.Speed.Should().Be(1.0m);

        [Test]
        public void It_should_represent_as_one_hundred_percent()
            => Subject.Value.ToHumanReadableString().Should().Contain("100%");
    }

    public class When_parsing_speed_at_fifty_percent : SetFanSpeedKlipperCommand_Tests
    {
        public When_parsing_speed_at_fifty_percent()
        {
            Subject = new(() => new SetFanSpeedKlipperCommand("SET_FAN_SPEED FAN=fan SPEED=0.5"));
        }

        [Test]
        public void It_should_parse_speed_half()
            => Subject.Value.Speed.Should().Be(0.5m);

        [Test]
        public void It_should_represent_as_fifty_percent()
            => Subject.Value.ToHumanReadableString().Should().Contain("50%");
    }

    public class When_parsing_speed_at_seventy_five_percent : SetFanSpeedKlipperCommand_Tests
    {
        public When_parsing_speed_at_seventy_five_percent()
        {
            Subject = new(() => new SetFanSpeedKlipperCommand("SET_FAN_SPEED FAN=fan SPEED=0.75"));
        }

        [Test]
        public void It_should_parse_speed()
            => Subject.Value.Speed.Should().Be(0.75m);

        [Test]
        public void It_should_represent_as_seventy_five_percent()
            => Subject.Value.ToHumanReadableString().Should().Contain("75%");
    }

    public class When_parsing_speed_at_twenty_five_percent : SetFanSpeedKlipperCommand_Tests
    {
        public When_parsing_speed_at_twenty_five_percent()
        {
            Subject = new(() => new SetFanSpeedKlipperCommand("SET_FAN_SPEED FAN=fan SPEED=0.25"));
        }

        [Test]
        public void It_should_parse_speed()
            => Subject.Value.Speed.Should().Be(0.25m);

        [Test]
        public void It_should_represent_as_twenty_five_percent()
            => Subject.Value.ToHumanReadableString().Should().Contain("25%");
    }

    #endregion

    #region ToHumanReadableString

    public class When_generating_human_readable_string_for_default_fan : SetFanSpeedKlipperCommand_Tests
    {
        public When_generating_human_readable_string_for_default_fan()
        {
            Subject = new(() => new SetFanSpeedKlipperCommand("SET_FAN_SPEED FAN=fan SPEED=0.5"));
        }

        [Test]
        public void It_should_include_klipper_indicator()
            => Subject.Value.ToHumanReadableString().Should().Contain("(Klipper)");

        [Test]
        public void It_should_include_fan_name()
            => Subject.Value.ToHumanReadableString().Should().Contain("fan");

        [Test]
        public void It_should_include_speed_percentage()
            => Subject.Value.ToHumanReadableString().Should().Contain("50%");

        [Test]
        public void It_should_have_expected_format()
            => Subject.Value.ToHumanReadableString().Should().Be("Set fan speed to 50% (Klipper)");
    }

    public class When_generating_human_readable_string_for_named_fan : SetFanSpeedKlipperCommand_Tests
    {
        public When_generating_human_readable_string_for_named_fan()
        {
            Subject = new(() => new SetFanSpeedKlipperCommand("SET_FAN_SPEED FAN=fan0 SPEED=0.75"));
        }

        [Test]
        public void It_should_include_fan_name()
            => Subject.Value.ToHumanReadableString().Should().Contain("fan0");

        [Test]
        public void It_should_include_speed_percentage()
            => Subject.Value.ToHumanReadableString().Should().Contain("75%");

        [Test]
        public void It_should_have_expected_format()
            => Subject.Value.ToHumanReadableString().Should().Be("Set fan0 speed to 75% (Klipper)");
    }

    public class When_generating_human_readable_string_at_full_speed : SetFanSpeedKlipperCommand_Tests
    {
        public When_generating_human_readable_string_at_full_speed()
        {
            Subject = new(() => new SetFanSpeedKlipperCommand("SET_FAN_SPEED FAN=fan SPEED=1.0"));
        }

        [Test]
        public void It_should_show_one_hundred_percent()
            => Subject.Value.ToHumanReadableString().Should().Contain("100%");

        [Test]
        public void It_should_have_expected_format()
            => Subject.Value.ToHumanReadableString().Should().Be("Set fan speed to 100% (Klipper)");
    }

    public class When_generating_human_readable_string_at_off : SetFanSpeedKlipperCommand_Tests
    {
        public When_generating_human_readable_string_at_off()
        {
            Subject = new(() => new SetFanSpeedKlipperCommand("SET_FAN_SPEED FAN=fan SPEED=0.0"));
        }

        [Test]
        public void It_should_show_zero_percent()
            => Subject.Value.ToHumanReadableString().Should().Contain("0%");

        [Test]
        public void It_should_have_expected_format()
            => Subject.Value.ToHumanReadableString().Should().Be("Set fan speed to 0% (Klipper)");
    }

    #endregion

    #region Missing Parameters

    public class When_parsing_command_without_fan_parameter : SetFanSpeedKlipperCommand_Tests
    {
        public When_parsing_command_without_fan_parameter()
        {
            Subject = new(() => new SetFanSpeedKlipperCommand("SET_FAN_SPEED SPEED=0.5"));
        }

        [Test]
        public void It_should_have_null_fan()
            => Subject.Value.Fan.Should().BeNull();

        [Test]
        public void It_should_still_have_speed()
            => Subject.Value.Speed.Should().Be(0.5m);

        [Test]
        public void It_should_default_to_generic_fan_name_in_output()
            => Subject.Value.ToHumanReadableString().Should().Contain("fan speed");
    }

    public class When_parsing_command_without_speed_parameter : SetFanSpeedKlipperCommand_Tests
    {
        public When_parsing_command_without_speed_parameter()
        {
            Subject = new(() => new SetFanSpeedKlipperCommand("SET_FAN_SPEED FAN=fan"));
        }

        [Test]
        public void It_should_have_fan_name()
            => Subject.Value.Fan.Should().Be("fan");

        [Test]
        public void It_should_have_null_speed()
            => Subject.Value.Speed.Should().BeNull();

        [Test]
        public void It_should_indicate_invalid_command()
            => Subject.Value.ToHumanReadableString().Should().Contain("INVALID");
    }

    public class When_parsing_command_with_no_parameters : SetFanSpeedKlipperCommand_Tests
    {
        public When_parsing_command_with_no_parameters()
        {
            Subject = new(() => new SetFanSpeedKlipperCommand("SET_FAN_SPEED"));
        }

        [Test]
        public void It_should_have_null_fan()
            => Subject.Value.Fan.Should().BeNull();

        [Test]
        public void It_should_have_null_speed()
            => Subject.Value.Speed.Should().BeNull();

        [Test]
        public void It_should_have_no_parameters()
            => Subject.Value.Parameters.Should().BeEmpty();

        [Test]
        public void It_should_indicate_invalid_command()
            => Subject.Value.ToHumanReadableString().Should().Contain("INVALID");
    }

    #endregion

    #region Whitespace Handling

    public class When_parsing_command_with_extra_spaces : SetFanSpeedKlipperCommand_Tests
    {
        public When_parsing_command_with_extra_spaces()
        {
            Subject = new(() => new SetFanSpeedKlipperCommand("SET_FAN_SPEED  FAN=fan   SPEED=0.5"));
        }

        [Test]
        public void It_should_parse_fan_correctly()
            => Subject.Value.Fan.Should().Be("fan");

        [Test]
        public void It_should_parse_speed_correctly()
            => Subject.Value.Speed.Should().Be(0.5m);

        [Test]
        public void It_should_handle_multiple_spaces()
            => Subject.Value.Parameters.Should().HaveCount(2);
    }

    public class When_parsing_command_with_leading_trailing_spaces : SetFanSpeedKlipperCommand_Tests
    {
        public When_parsing_command_with_leading_trailing_spaces()
        {
            Subject = new(() => new SetFanSpeedKlipperCommand("  SET_FAN_SPEED FAN=fan SPEED=0.5  "));
        }

        [Test]
        public void It_should_parse_fan_correctly()
            => Subject.Value.Fan.Should().Be("fan");

        [Test]
        public void It_should_parse_speed_correctly()
            => Subject.Value.Speed.Should().Be(0.5m);

        [Test]
        public void It_should_trim_whitespace()
            => Subject.Value.CommandName.Should().Be("SET_FAN_SPEED");
    }

    #endregion

    #region Comment Handling

    public class When_parsing_command_with_trailing_comment : SetFanSpeedKlipperCommand_Tests
    {
        public When_parsing_command_with_trailing_comment()
        {
            Subject = new(() => new SetFanSpeedKlipperCommand("SET_FAN_SPEED FAN=fan SPEED=0.5 ; cooling fan"));
        }

        [Test]
        public void It_should_parse_fan_correctly()
            => Subject.Value.Fan.Should().Be("fan");

        [Test]
        public void It_should_parse_speed_correctly()
            => Subject.Value.Speed.Should().Be(0.5m);

        [Test]
        public void It_should_not_include_comment_as_parameter()
            => Subject.Value.Parameters.Should().HaveCount(2);

        [Test]
        public void It_should_preserve_original_statement_with_comment()
            => Subject.Value.OriginalStatement.Should().Contain("; cooling fan");
    }

    #endregion

    #region Case Sensitivity

    public class When_parsing_command_with_lowercase_parameter_keys : SetFanSpeedKlipperCommand_Tests
    {
        public When_parsing_command_with_lowercase_parameter_keys()
        {
            Subject = new(() => new SetFanSpeedKlipperCommand("SET_FAN_SPEED fan=fan speed=0.5"));
        }

        [Test]
        public void It_should_parse_fan_with_case_insensitive_key()
            => Subject.Value.Fan.Should().Be("fan");

        [Test]
        public void It_should_parse_speed_with_case_insensitive_key()
            => Subject.Value.Speed.Should().Be(0.5m);
    }

    public class When_parsing_command_with_mixed_case_parameter_keys : SetFanSpeedKlipperCommand_Tests
    {
        public When_parsing_command_with_mixed_case_parameter_keys()
        {
            Subject = new(() => new SetFanSpeedKlipperCommand("SET_FAN_SPEED Fan=fan0 Speed=0.75"));
        }

        [Test]
        public void It_should_parse_fan_with_mixed_case_key()
            => Subject.Value.Fan.Should().Be("fan0");

        [Test]
        public void It_should_parse_speed_with_mixed_case_key()
            => Subject.Value.Speed.Should().Be(0.75m);
    }

    #endregion

    #region BaseKlipperCommand Constructor

    public class When_creating_from_base_klipper_command : SetFanSpeedKlipperCommand_Tests
    {
        public When_creating_from_base_klipper_command()
        {
            var baseCommand = new BaseKlipperCommand("SET_FAN_SPEED FAN=fan SPEED=0.5");
            Subject = new(() => new SetFanSpeedKlipperCommand(baseCommand));
        }

        [Test]
        public void It_should_parse_fan_correctly()
            => Subject.Value.Fan.Should().Be("fan");

        [Test]
        public void It_should_parse_speed_correctly()
            => Subject.Value.Speed.Should().Be(0.5m);

        [Test]
        public void It_should_preserve_original_statement()
            => Subject.Value.OriginalStatement.Should().Be("SET_FAN_SPEED FAN=fan SPEED=0.5");
    }

    #endregion

    #region Multiple Named Fans

    public class When_parsing_multiple_named_fans : SetFanSpeedKlipperCommand_Tests
    {
        [Test]
        public void It_should_parse_fan0()
        {
            var cmd = new SetFanSpeedKlipperCommand("SET_FAN_SPEED FAN=fan0 SPEED=0.3");
            cmd.Fan.Should().Be("fan0");
        }

        [Test]
        public void It_should_parse_fan1()
        {
            var cmd = new SetFanSpeedKlipperCommand("SET_FAN_SPEED FAN=fan1 SPEED=0.4");
            cmd.Fan.Should().Be("fan1");
        }

        [Test]
        public void It_should_parse_fan2()
        {
            var cmd = new SetFanSpeedKlipperCommand("SET_FAN_SPEED FAN=fan2 SPEED=0.5");
            cmd.Fan.Should().Be("fan2");
        }

        [Test]
        public void It_should_parse_custom_fan_name()
        {
            var cmd = new SetFanSpeedKlipperCommand("SET_FAN_SPEED FAN=exhaust_fan SPEED=0.6");
            cmd.Fan.Should().Be("exhaust_fan");
        }
    }

    #endregion

    #region Precision and Rounding

    public class When_parsing_speed_with_many_decimal_places : SetFanSpeedKlipperCommand_Tests
    {
        public When_parsing_speed_with_many_decimal_places()
        {
            Subject = new(() => new SetFanSpeedKlipperCommand("SET_FAN_SPEED FAN=fan SPEED=0.33333"));
        }

        [Test]
        public void It_should_preserve_decimal_precision()
            => Subject.Value.Speed.Should().Be(0.33333m);

        [Test]
        public void It_should_round_to_nearest_integer_percent_in_output()
            => Subject.Value.ToHumanReadableString().Should().Contain("33%");
    }

    public class When_parsing_speed_rounding_up : SetFanSpeedKlipperCommand_Tests
    {
        public When_parsing_speed_rounding_up()
        {
            Subject = new(() => new SetFanSpeedKlipperCommand("SET_FAN_SPEED FAN=fan SPEED=0.555"));
        }

        [Test]
        public void It_should_round_percentage_correctly()
            => Subject.Value.ToHumanReadableString().Should().Contain("56%");
    }

    public class When_parsing_speed_rounding_down : SetFanSpeedKlipperCommand_Tests
    {
        public When_parsing_speed_rounding_down()
        {
            Subject = new(() => new SetFanSpeedKlipperCommand("SET_FAN_SPEED FAN=fan SPEED=0.444"));
        }

        [Test]
        public void It_should_round_percentage_correctly()
            => Subject.Value.ToHumanReadableString().Should().Contain("44%");
    }

    #endregion
}
