using System;
using System.Linq;
using FluentAssertions;
using NUnit.Framework;
using PostProcessor.Core.GCodes.Klipper;

namespace PostProcessor.Tests.GCodes.Klipper;

[TestFixture]
public class BaseKlipperCommand_Tests
{
    protected Lazy<BaseKlipperCommand> Subject;

    #region Command Name Parsing

    public class When_parsing_simple_command : BaseKlipperCommand_Tests
    {
        public When_parsing_simple_command()
        {
            Subject = new(() => new BaseKlipperCommand("SAVE_CONFIG"));
        }

        [Test]
        public void It_should_parse_command_name()
            => Subject.Value.CommandName.Should().Be("SAVE_CONFIG");

        [Test]
        public void It_should_have_no_parameters()
            => Subject.Value.Parameters.Should().BeEmpty();

        [Test]
        public void It_should_preserve_original_statement()
            => Subject.Value.OriginalStatement.Should().Be("SAVE_CONFIG");
    }

    public class When_parsing_command_with_one_parameter : BaseKlipperCommand_Tests
    {
        public When_parsing_command_with_one_parameter()
        {
            Subject = new(() => new BaseKlipperCommand("ACTIVATE_EXTRUDER EXTRUDER=extruder1"));
        }

        [Test]
        public void It_should_parse_command_name()
            => Subject.Value.CommandName.Should().Be("ACTIVATE_EXTRUDER");

        [Test]
        public void It_should_have_one_parameter()
            => Subject.Value.Parameters.Should().HaveCount(1);

        [Test]
        public void It_should_parse_parameter_key()
            => Subject.Value.Parameters.Should().ContainKey("EXTRUDER");

        [Test]
        public void It_should_parse_parameter_value()
            => Subject.Value.Parameters["EXTRUDER"].Should().Be("extruder1");
    }

    public class When_parsing_command_with_multiple_parameters : BaseKlipperCommand_Tests
    {
        public When_parsing_command_with_multiple_parameters()
        {
            Subject = new(() => new BaseKlipperCommand("SET_HEATER_TEMPERATURE HEATER=extruder TARGET=200"));
        }

        [Test]
        public void It_should_parse_command_name()
            => Subject.Value.CommandName.Should().Be("SET_HEATER_TEMPERATURE");

        [Test]
        public void It_should_have_two_parameters()
            => Subject.Value.Parameters.Should().HaveCount(2);

        [Test]
        public void It_should_parse_first_parameter()
            => Subject.Value.Parameters["HEATER"].Should().Be("extruder");

        [Test]
        public void It_should_parse_second_parameter()
            => Subject.Value.Parameters["TARGET"].Should().Be("200");
    }

    #endregion

    #region Parameter Value Types

    public class When_parsing_numeric_parameters : BaseKlipperCommand_Tests
    {
        public When_parsing_numeric_parameters()
        {
            Subject = new(() => new BaseKlipperCommand("TEMPERATURE_WAIT SENSOR=extruder MINIMUM=190 MAXIMUM=210"));
        }

        [Test]
        public void It_should_parse_string_parameter()
            => Subject.Value.Parameters["SENSOR"].Should().Be("extruder");

        [Test]
        public void It_should_parse_first_numeric_parameter()
            => Subject.Value.Parameters["MINIMUM"].Should().Be("190");

        [Test]
        public void It_should_parse_second_numeric_parameter()
            => Subject.Value.Parameters["MAXIMUM"].Should().Be("210");
    }

    public class When_parsing_decimal_parameters : BaseKlipperCommand_Tests
    {
        public When_parsing_decimal_parameters()
        {
            Subject = new(() => new BaseKlipperCommand("SET_FAN_SPEED FAN=fan SPEED=0.5"));
        }

        [Test]
        public void It_should_parse_decimal_value()
            => Subject.Value.Parameters["SPEED"].Should().Be("0.5");
    }

    public class When_parsing_negative_values : BaseKlipperCommand_Tests
    {
        public When_parsing_negative_values()
        {
            Subject = new(() => new BaseKlipperCommand("SET_GCODE_OFFSET X=1.0 Y=-0.5 Z=0.1"));
        }

        [Test]
        public void It_should_parse_positive_value()
            => Subject.Value.Parameters["X"].Should().Be("1.0");

        [Test]
        public void It_should_parse_negative_value()
            => Subject.Value.Parameters["Y"].Should().Be("-0.5");

        [Test]
        public void It_should_parse_small_positive_value()
            => Subject.Value.Parameters["Z"].Should().Be("0.1");
    }

    #endregion

    #region Comment Handling

    public class When_parsing_command_with_trailing_comment : BaseKlipperCommand_Tests
    {
        public When_parsing_command_with_trailing_comment()
        {
            Subject = new(() => new BaseKlipperCommand("SET_HEATER_TEMPERATURE HEATER=extruder TARGET=200 ; heating extruder"));
        }

        [Test]
        public void It_should_parse_command_name()
            => Subject.Value.CommandName.Should().Be("SET_HEATER_TEMPERATURE");

        [Test]
        public void It_should_parse_parameters_before_comment()
            => Subject.Value.Parameters.Should().HaveCount(2);

        [Test]
        public void It_should_not_include_comment_in_parameters()
            => Subject.Value.Parameters.Should().NotContainKey(";");

        [Test]
        public void It_should_preserve_original_statement_with_comment()
            => Subject.Value.OriginalStatement.Should().Contain("; heating extruder");
    }

    public class When_parsing_command_with_comment_containing_equals : BaseKlipperCommand_Tests
    {
        public When_parsing_command_with_comment_containing_equals()
        {
            Subject = new(() => new BaseKlipperCommand("PROBE PROBE_SPEED=5 ; speed=5mm/s"));
        }

        [Test]
        public void It_should_parse_parameters_correctly()
            => Subject.Value.Parameters.Should().HaveCount(1);

        [Test]
        public void It_should_not_parse_comment_as_parameter()
            => Subject.Value.Parameters.Should().NotContainKey("speed");
    }

    #endregion

    #region Whitespace Handling

    public class When_parsing_command_with_extra_spaces : BaseKlipperCommand_Tests
    {
        public When_parsing_command_with_extra_spaces()
        {
            Subject = new(() => new BaseKlipperCommand("SET_HEATER_TEMPERATURE  HEATER=extruder   TARGET=200"));
        }

        [Test]
        public void It_should_parse_command_name()
            => Subject.Value.CommandName.Should().Be("SET_HEATER_TEMPERATURE");

        [Test]
        public void It_should_handle_multiple_spaces_between_parameters()
            => Subject.Value.Parameters.Should().HaveCount(2);

        [Test]
        public void It_should_parse_all_parameters()
        {
            Subject.Value.Parameters["HEATER"].Should().Be("extruder");
            Subject.Value.Parameters["TARGET"].Should().Be("200");
        }
    }

    public class When_parsing_command_with_leading_trailing_spaces : BaseKlipperCommand_Tests
    {
        public When_parsing_command_with_leading_trailing_spaces()
        {
            Subject = new(() => new BaseKlipperCommand("  SET_HEATER_TEMPERATURE HEATER=extruder TARGET=200  "));
        }

        [Test]
        public void It_should_trim_and_parse_command_name()
            => Subject.Value.CommandName.Should().Be("SET_HEATER_TEMPERATURE");

        [Test]
        public void It_should_parse_parameters()
            => Subject.Value.Parameters.Should().HaveCount(2);
    }

    #endregion

    #region Complex Commands

    public class When_parsing_bed_mesh_calibrate : BaseKlipperCommand_Tests
    {
        public When_parsing_bed_mesh_calibrate()
        {
            Subject = new(() => new BaseKlipperCommand("BED_MESH_CALIBRATE ADAPTIVE=1 ADAPTIVE_MARGIN=5"));
        }

        [Test]
        public void It_should_parse_command_name()
            => Subject.Value.CommandName.Should().Be("BED_MESH_CALIBRATE");

        [Test]
        public void It_should_parse_all_parameters()
        {
            Subject.Value.Parameters.Should().HaveCount(2);
            Subject.Value.Parameters["ADAPTIVE"].Should().Be("1");
            Subject.Value.Parameters["ADAPTIVE_MARGIN"].Should().Be("5");
        }
    }

    public class When_parsing_input_shaper_command : BaseKlipperCommand_Tests
    {
        public When_parsing_input_shaper_command()
        {
            Subject = new(() => new BaseKlipperCommand("SET_INPUT_SHAPER SHAPER_TYPE=mzv SHAPER_FREQ_X=54.5 SHAPER_FREQ_Y=48.2"));
        }

        [Test]
        public void It_should_parse_command_name()
            => Subject.Value.CommandName.Should().Be("SET_INPUT_SHAPER");

        [Test]
        public void It_should_parse_all_three_parameters()
            => Subject.Value.Parameters.Should().HaveCount(3);

        [Test]
        public void It_should_parse_string_parameter()
            => Subject.Value.Parameters["SHAPER_TYPE"].Should().Be("mzv");

        [Test]
        public void It_should_parse_decimal_parameters()
        {
            Subject.Value.Parameters["SHAPER_FREQ_X"].Should().Be("54.5");
            Subject.Value.Parameters["SHAPER_FREQ_Y"].Should().Be("48.2");
        }
    }

    public class When_parsing_probe_accuracy : BaseKlipperCommand_Tests
    {
        public When_parsing_probe_accuracy()
        {
            Subject = new(() => new BaseKlipperCommand("PROBE_ACCURACY PROBE_SPEED=5 SAMPLES=10 SAMPLE_RETRACT_DIST=2"));
        }

        [Test]
        public void It_should_parse_all_parameters()
            => Subject.Value.Parameters.Should().HaveCount(3);

        [Test]
        public void It_should_parse_numeric_parameters()
        {
            Subject.Value.Parameters["PROBE_SPEED"].Should().Be("5");
            Subject.Value.Parameters["SAMPLES"].Should().Be("10");
            Subject.Value.Parameters["SAMPLE_RETRACT_DIST"].Should().Be("2");
        }
    }

    #endregion

    #region Case Sensitivity

    public class When_parsing_lowercase_parameter_keys : BaseKlipperCommand_Tests
    {
        public When_parsing_lowercase_parameter_keys()
        {
            Subject = new(() => new BaseKlipperCommand("SET_HEATER_TEMPERATURE heater=extruder target=200"));
        }

        [Test]
        public void It_should_parse_parameters_case_insensitively()
            => Subject.Value.Parameters.Should().HaveCount(2);

        [Test]
        public void It_should_allow_case_insensitive_access()
        {
            Subject.Value.Parameters["HEATER"].Should().Be("extruder");
            Subject.Value.Parameters["heater"].Should().Be("extruder");
            Subject.Value.Parameters["TARGET"].Should().Be("200");
            Subject.Value.Parameters["target"].Should().Be("200");
        }
    }

    #endregion

    #region Helper Method Tests

    public class When_using_typed_parameter_accessors : BaseKlipperCommand_Tests
    {
        private class TestKlipperCommand : BaseKlipperCommand
        {
            public int? IntParam => GetParameter<int>("INT_PARAM");
            public decimal? DecimalParam => GetParameter<decimal>("DECIMAL_PARAM");
            public double? DoubleParam => GetParameter<double>("DOUBLE_PARAM");
            public string? StringParam => GetStringParameter("STRING_PARAM");
            public bool MissingParamExists => HasParameter("MISSING");

            public TestKlipperCommand(string originalStatement) : base(originalStatement)
            {
            }
        }

        private readonly Lazy<TestKlipperCommand> TestSubject;

        public When_using_typed_parameter_accessors()
        {
            TestSubject = new(() => new TestKlipperCommand("TEST INT_PARAM=42 DECIMAL_PARAM=3.14 DOUBLE_PARAM=2.718 STRING_PARAM=hello"));
        }

        [Test]
        public void It_should_convert_to_int()
            => TestSubject.Value.IntParam.Should().Be(42);

        [Test]
        public void It_should_convert_to_decimal()
            => TestSubject.Value.DecimalParam.Should().Be(3.14m);

        [Test]
        public void It_should_convert_to_double()
            => TestSubject.Value.DoubleParam.Should().BeApproximately(2.718, 0.001);

        [Test]
        public void It_should_get_string_parameter()
            => TestSubject.Value.StringParam.Should().Be("hello");

        [Test]
        public void It_should_return_false_for_missing_parameter()
            => TestSubject.Value.MissingParamExists.Should().BeFalse();
    }

    #endregion

    #region ToHumanReadableString

    public class When_generating_human_readable_string_without_parameters : BaseKlipperCommand_Tests
    {
        public When_generating_human_readable_string_without_parameters()
        {
            Subject = new(() => new BaseKlipperCommand("SAVE_CONFIG"));
        }

        [Test]
        public void It_should_include_klipper_prefix()
            => Subject.Value.ToHumanReadableString().Should().Contain("(klipper)");

        [Test]
        public void It_should_include_command_name()
            => Subject.Value.ToHumanReadableString().Should().Contain("SAVE_CONFIG");

        [Test]
        public void It_should_have_expected_format()
            => Subject.Value.ToHumanReadableString().Should().Be("(klipper) SAVE_CONFIG");
    }

    public class When_generating_human_readable_string_with_parameters : BaseKlipperCommand_Tests
    {
        public When_generating_human_readable_string_with_parameters()
        {
            Subject = new(() => new BaseKlipperCommand("SET_HEATER_TEMPERATURE HEATER=extruder TARGET=200"));
        }

        [Test]
        public void It_should_include_klipper_prefix()
            => Subject.Value.ToHumanReadableString().Should().Contain("(klipper)");

        [Test]
        public void It_should_include_command_name()
            => Subject.Value.ToHumanReadableString().Should().Contain("SET_HEATER_TEMPERATURE");

        [Test]
        public void It_should_include_parameters()
        {
            var readable = Subject.Value.ToHumanReadableString();
            readable.Should().Contain("HEATER=extruder");
            readable.Should().Contain("TARGET=200");
        }
    }

    #endregion
}
