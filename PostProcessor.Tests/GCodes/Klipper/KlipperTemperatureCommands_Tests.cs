using System;
using FluentAssertions;
using NUnit.Framework;
using PostProcessor.Core.GCodes.Klipper;

namespace PostProcessor.Tests.GCodes.Klipper;

[TestFixture]
public class KlipperTemperatureCommands_Tests
{
    #region SetHeaterTemperatureCommand Tests

    public class SetHeaterTemperatureCommand_Tests
    {
        protected Lazy<SetHeaterTemperatureCommand> Subject;

        public class When_parsing_extruder_heater_with_target : SetHeaterTemperatureCommand_Tests
        {
            public When_parsing_extruder_heater_with_target()
            {
                Subject = new(() => new SetHeaterTemperatureCommand(
                    new BaseKlipperCommand("SET_HEATER_TEMPERATURE HEATER=extruder TARGET=200")));
            }

            [Test]
            public void It_should_parse_heater_name()
                => Subject.Value.Heater.Should().Be("extruder");

            [Test]
            public void It_should_parse_target_temperature()
                => Subject.Value.Target.Should().Be(200);

            [Test]
            public void It_should_preserve_original_statement()
                => Subject.Value.OriginalStatement.Should().Be("SET_HEATER_TEMPERATURE HEATER=extruder TARGET=200");

            [Test]
            public void It_should_generate_correct_human_readable_string()
                => Subject.Value.ToHumanReadableString().Should().Be("(klipper) Set extruder to 200°C");
        }

        public class When_parsing_bed_heater_with_target : SetHeaterTemperatureCommand_Tests
        {
            public When_parsing_bed_heater_with_target()
            {
                Subject = new(() => new SetHeaterTemperatureCommand(
                    new BaseKlipperCommand("SET_HEATER_TEMPERATURE HEATER=heater_bed TARGET=60")));
            }

            [Test]
            public void It_should_parse_bed_heater_name()
                => Subject.Value.Heater.Should().Be("heater_bed");

            [Test]
            public void It_should_parse_target_temperature()
                => Subject.Value.Target.Should().Be(60);

            [Test]
            public void It_should_generate_correct_human_readable_string()
                => Subject.Value.ToHumanReadableString().Should().Be("(klipper) Set heater_bed to 60°C");
        }

        public class When_parsing_integer_target_temperature : SetHeaterTemperatureCommand_Tests
        {
            public When_parsing_integer_target_temperature()
            {
                Subject = new(() => new SetHeaterTemperatureCommand(
                    new BaseKlipperCommand("SET_HEATER_TEMPERATURE HEATER=extruder TARGET=215")));
            }

            [Test]
            public void It_should_parse_target_as_decimal()
                => Subject.Value.Target.Should().Be(215m);

            [Test]
            public void It_should_be_convertible_to_decimal()
                => ((object)Subject.Value.Target!).GetType().Should().Be(typeof(decimal));
        }

        public class When_parsing_decimal_target_temperature : SetHeaterTemperatureCommand_Tests
        {
            public When_parsing_decimal_target_temperature()
            {
                Subject = new(() => new SetHeaterTemperatureCommand(
                    new BaseKlipperCommand("SET_HEATER_TEMPERATURE HEATER=extruder TARGET=210.5")));
            }

            [Test]
            public void It_should_parse_target_as_decimal()
                => Subject.Value.Target.Should().Be(210.5m);

            [Test]
            public void It_should_preserve_decimal_precision()
                => Subject.Value.ToHumanReadableString().Should().Contain("210.5");
        }

        public class When_parsing_with_trailing_comment : SetHeaterTemperatureCommand_Tests
        {
            public When_parsing_with_trailing_comment()
            {
                Subject = new(() => new SetHeaterTemperatureCommand(
                    new BaseKlipperCommand("SET_HEATER_TEMPERATURE HEATER=extruder TARGET=200 ; preheat nozzle")));
            }

            [Test]
            public void It_should_parse_heater_name()
                => Subject.Value.Heater.Should().Be("extruder");

            [Test]
            public void It_should_parse_target_temperature()
                => Subject.Value.Target.Should().Be(200);

            [Test]
            public void It_should_preserve_original_statement_with_comment()
                => Subject.Value.OriginalStatement.Should().Contain("; preheat nozzle");
        }

        public class When_parsing_with_missing_heater_parameter : SetHeaterTemperatureCommand_Tests
        {
            public When_parsing_with_missing_heater_parameter()
            {
                Subject = new(() => new SetHeaterTemperatureCommand(
                    new BaseKlipperCommand("SET_HEATER_TEMPERATURE TARGET=200")));
            }

            [Test]
            public void It_should_have_null_heater()
                => Subject.Value.Heater.Should().BeNull();

            [Test]
            public void It_should_parse_target_temperature()
                => Subject.Value.Target.Should().Be(200);

            [Test]
            public void It_should_generate_human_readable_string_without_heater()
                => Subject.Value.ToHumanReadableString().Should().Be("(klipper) Set heater to 200°C");
        }

        public class When_parsing_with_missing_target_parameter : SetHeaterTemperatureCommand_Tests
        {
            public When_parsing_with_missing_target_parameter()
            {
                Subject = new(() => new SetHeaterTemperatureCommand(
                    new BaseKlipperCommand("SET_HEATER_TEMPERATURE HEATER=extruder")));
            }

            [Test]
            public void It_should_parse_heater_name()
                => Subject.Value.Heater.Should().Be("extruder");

            [Test]
            public void It_should_have_null_target()
                => Subject.Value.Target.Should().BeNull();

            [Test]
            public void It_should_generate_human_readable_string_without_target()
                => Subject.Value.ToHumanReadableString().Should().Be("(klipper) Set extruder to target temperature");
        }

        public class When_parsing_with_all_parameters_missing : SetHeaterTemperatureCommand_Tests
        {
            public When_parsing_with_all_parameters_missing()
            {
                Subject = new(() => new SetHeaterTemperatureCommand(
                    new BaseKlipperCommand("SET_HEATER_TEMPERATURE")));
            }

            [Test]
            public void It_should_have_null_heater()
                => Subject.Value.Heater.Should().BeNull();

            [Test]
            public void It_should_have_null_target()
                => Subject.Value.Target.Should().BeNull();

            [Test]
            public void It_should_generate_generic_human_readable_string()
                => Subject.Value.ToHumanReadableString().Should().Be("(klipper) SET_HEATER_TEMPERATURE");
        }

        public class When_parsing_with_case_insensitive_parameters : SetHeaterTemperatureCommand_Tests
        {
            public When_parsing_with_case_insensitive_parameters()
            {
                Subject = new(() => new SetHeaterTemperatureCommand(
                    new BaseKlipperCommand("SET_HEATER_TEMPERATURE heater=extruder target=200")));
            }

            [Test]
            public void It_should_parse_heater_case_insensitively()
                => Subject.Value.Heater.Should().Be("extruder");

            [Test]
            public void It_should_parse_target_case_insensitively()
                => Subject.Value.Target.Should().Be(200);
        }

        public class When_parsing_with_extra_spaces : SetHeaterTemperatureCommand_Tests
        {
            public When_parsing_with_extra_spaces()
            {
                Subject = new(() => new SetHeaterTemperatureCommand(
                    new BaseKlipperCommand("SET_HEATER_TEMPERATURE  HEATER=extruder   TARGET=200")));
            }

            [Test]
            public void It_should_parse_heater_name()
                => Subject.Value.Heater.Should().Be("extruder");

            [Test]
            public void It_should_parse_target_temperature()
                => Subject.Value.Target.Should().Be(200);
        }

        public class When_parsing_custom_heater_name : SetHeaterTemperatureCommand_Tests
        {
            public When_parsing_custom_heater_name()
            {
                Subject = new(() => new SetHeaterTemperatureCommand(
                    new BaseKlipperCommand("SET_HEATER_TEMPERATURE HEATER=heater_generic_1 TARGET=180")));
            }

            [Test]
            public void It_should_parse_custom_heater_name()
                => Subject.Value.Heater.Should().Be("heater_generic_1");

            [Test]
            public void It_should_parse_target_temperature()
                => Subject.Value.Target.Should().Be(180);
        }

        public class When_parsing_very_high_temperature : SetHeaterTemperatureCommand_Tests
        {
            public When_parsing_very_high_temperature()
            {
                Subject = new(() => new SetHeaterTemperatureCommand(
                    new BaseKlipperCommand("SET_HEATER_TEMPERATURE HEATER=extruder TARGET=300")));
            }

            [Test]
            public void It_should_parse_high_temperature_value()
                => Subject.Value.Target.Should().Be(300);
        }

        public class When_parsing_zero_temperature : SetHeaterTemperatureCommand_Tests
        {
            public When_parsing_zero_temperature()
            {
                Subject = new(() => new SetHeaterTemperatureCommand(
                    new BaseKlipperCommand("SET_HEATER_TEMPERATURE HEATER=extruder TARGET=0")));
            }

            [Test]
            public void It_should_parse_zero_as_valid_target()
                => Subject.Value.Target.Should().Be(0);

            [Test]
            public void It_should_generate_human_readable_string_with_zero()
                => Subject.Value.ToHumanReadableString().Should().Contain("0°C");
        }

        public class When_parsing_with_invalid_target_value : SetHeaterTemperatureCommand_Tests
        {
            public When_parsing_with_invalid_target_value()
            {
                Subject = new(() => new SetHeaterTemperatureCommand(
                    new BaseKlipperCommand("SET_HEATER_TEMPERATURE HEATER=extruder TARGET=notanumber")));
            }

            [Test]
            public void It_should_have_null_target_for_invalid_value()
                => Subject.Value.Target.Should().BeNull();

            [Test]
            public void It_should_still_parse_heater_name()
                => Subject.Value.Heater.Should().Be("extruder");
        }
    }

    #endregion

    #region TemperatureWaitCommand Tests

    public class TemperatureWaitCommand_Tests
    {
        protected Lazy<TemperatureWaitCommand> Subject;

        public class When_parsing_with_minimum_only : TemperatureWaitCommand_Tests
        {
            public When_parsing_with_minimum_only()
            {
                Subject = new(() => new TemperatureWaitCommand(
                    new BaseKlipperCommand("TEMPERATURE_WAIT SENSOR=extruder MINIMUM=190")));
            }

            [Test]
            public void It_should_parse_sensor_name()
                => Subject.Value.Sensor.Should().Be("extruder");

            [Test]
            public void It_should_parse_minimum_temperature()
                => Subject.Value.Minimum.Should().Be(190);

            [Test]
            public void It_should_have_null_maximum()
                => Subject.Value.Maximum.Should().BeNull();

            [Test]
            public void It_should_generate_human_readable_string()
                => Subject.Value.ToHumanReadableString().Should().Be("(klipper) Wait for extruder to reach 190°C");
        }

        public class When_parsing_with_minimum_and_maximum : TemperatureWaitCommand_Tests
        {
            public When_parsing_with_minimum_and_maximum()
            {
                Subject = new(() => new TemperatureWaitCommand(
                    new BaseKlipperCommand("TEMPERATURE_WAIT SENSOR=extruder MINIMUM=190 MAXIMUM=210")));
            }

            [Test]
            public void It_should_parse_sensor_name()
                => Subject.Value.Sensor.Should().Be("extruder");

            [Test]
            public void It_should_parse_minimum_temperature()
                => Subject.Value.Minimum.Should().Be(190);

            [Test]
            public void It_should_parse_maximum_temperature()
                => Subject.Value.Maximum.Should().Be(210);

            [Test]
            public void It_should_generate_human_readable_string_with_range()
                => Subject.Value.ToHumanReadableString().Should().Be("(klipper) Wait for extruder to reach 190°C to 210°C");
        }

        public class When_parsing_bed_sensor : TemperatureWaitCommand_Tests
        {
            public When_parsing_bed_sensor()
            {
                Subject = new(() => new TemperatureWaitCommand(
                    new BaseKlipperCommand("TEMPERATURE_WAIT SENSOR=heater_bed MINIMUM=60")));
            }

            [Test]
            public void It_should_parse_bed_sensor_name()
                => Subject.Value.Sensor.Should().Be("heater_bed");

            [Test]
            public void It_should_parse_minimum_temperature()
                => Subject.Value.Minimum.Should().Be(60);

            [Test]
            public void It_should_generate_human_readable_string()
                => Subject.Value.ToHumanReadableString().Should().Be("(klipper) Wait for heater_bed to reach 60°C");
        }

        public class When_parsing_with_decimal_minimum : TemperatureWaitCommand_Tests
        {
            public When_parsing_with_decimal_minimum()
            {
                Subject = new(() => new TemperatureWaitCommand(
                    new BaseKlipperCommand("TEMPERATURE_WAIT SENSOR=extruder MINIMUM=189.5")));
            }

            [Test]
            public void It_should_parse_decimal_minimum()
                => Subject.Value.Minimum.Should().Be(189.5m);

            [Test]
            public void It_should_generate_human_readable_string_with_decimal()
                => Subject.Value.ToHumanReadableString().Should().Contain("189.5°C");
        }

        public class When_parsing_with_decimal_maximum : TemperatureWaitCommand_Tests
        {
            public When_parsing_with_decimal_maximum()
            {
                Subject = new(() => new TemperatureWaitCommand(
                    new BaseKlipperCommand("TEMPERATURE_WAIT SENSOR=extruder MINIMUM=190 MAXIMUM=210.5")));
            }

            [Test]
            public void It_should_parse_decimal_maximum()
                => Subject.Value.Maximum.Should().Be(210.5m);

            [Test]
            public void It_should_parse_minimum_as_integer()
                => Subject.Value.Minimum.Should().Be(190);

            [Test]
            public void It_should_generate_human_readable_string_with_decimal_maximum()
                => Subject.Value.ToHumanReadableString().Should().Contain("210.5°C");
        }

        public class When_parsing_with_both_decimals : TemperatureWaitCommand_Tests
        {
            public When_parsing_with_both_decimals()
            {
                Subject = new(() => new TemperatureWaitCommand(
                    new BaseKlipperCommand("TEMPERATURE_WAIT SENSOR=extruder MINIMUM=189.5 MAXIMUM=210.5")));
            }

            [Test]
            public void It_should_parse_decimal_minimum()
                => Subject.Value.Minimum.Should().Be(189.5m);

            [Test]
            public void It_should_parse_decimal_maximum()
                => Subject.Value.Maximum.Should().Be(210.5m);
        }

        public class When_parsing_with_custom_sensor_name : TemperatureWaitCommand_Tests
        {
            public When_parsing_with_custom_sensor_name()
            {
                Subject = new(() => new TemperatureWaitCommand(
                    new BaseKlipperCommand("TEMPERATURE_WAIT SENSOR=filament_runout MINIMUM=50")));
            }

            [Test]
            public void It_should_parse_custom_sensor_name()
                => Subject.Value.Sensor.Should().Be("filament_runout");

            [Test]
            public void It_should_parse_minimum_temperature()
                => Subject.Value.Minimum.Should().Be(50);
        }

        public class When_parsing_with_trailing_comment : TemperatureWaitCommand_Tests
        {
            public When_parsing_with_trailing_comment()
            {
                Subject = new(() => new TemperatureWaitCommand(
                    new BaseKlipperCommand("TEMPERATURE_WAIT SENSOR=extruder MINIMUM=190 MAXIMUM=210 ; wait for nozzle")));
            }

            [Test]
            public void It_should_parse_sensor_name()
                => Subject.Value.Sensor.Should().Be("extruder");

            [Test]
            public void It_should_parse_minimum_temperature()
                => Subject.Value.Minimum.Should().Be(190);

            [Test]
            public void It_should_parse_maximum_temperature()
                => Subject.Value.Maximum.Should().Be(210);

            [Test]
            public void It_should_preserve_original_statement_with_comment()
                => Subject.Value.OriginalStatement.Should().Contain("; wait for nozzle");
        }

        public class When_parsing_with_missing_sensor : TemperatureWaitCommand_Tests
        {
            public When_parsing_with_missing_sensor()
            {
                Subject = new(() => new TemperatureWaitCommand(
                    new BaseKlipperCommand("TEMPERATURE_WAIT MINIMUM=190 MAXIMUM=210")));
            }

            [Test]
            public void It_should_have_null_sensor()
                => Subject.Value.Sensor.Should().BeNull();

            [Test]
            public void It_should_parse_minimum_temperature()
                => Subject.Value.Minimum.Should().Be(190);

            [Test]
            public void It_should_parse_maximum_temperature()
                => Subject.Value.Maximum.Should().Be(210);

            [Test]
            public void It_should_generate_human_readable_string_without_sensor()
                => Subject.Value.ToHumanReadableString().Should().Be("(klipper) Wait for temperature between 190°C and 210°C");
        }

        public class When_parsing_with_missing_minimum : TemperatureWaitCommand_Tests
        {
            public When_parsing_with_missing_minimum()
            {
                Subject = new(() => new TemperatureWaitCommand(
                    new BaseKlipperCommand("TEMPERATURE_WAIT SENSOR=extruder")));
            }

            [Test]
            public void It_should_parse_sensor_name()
                => Subject.Value.Sensor.Should().Be("extruder");

            [Test]
            public void It_should_have_null_minimum()
                => Subject.Value.Minimum.Should().BeNull();

            [Test]
            public void It_should_have_null_maximum()
                => Subject.Value.Maximum.Should().BeNull();

            [Test]
            public void It_should_generate_human_readable_string_without_temperatures()
                => Subject.Value.ToHumanReadableString().Should().Be("(klipper) Wait for extruder");
        }

        public class When_parsing_with_all_parameters_missing : TemperatureWaitCommand_Tests
        {
            public When_parsing_with_all_parameters_missing()
            {
                Subject = new(() => new TemperatureWaitCommand(
                    new BaseKlipperCommand("TEMPERATURE_WAIT")));
            }

            [Test]
            public void It_should_have_null_sensor()
                => Subject.Value.Sensor.Should().BeNull();

            [Test]
            public void It_should_have_null_minimum()
                => Subject.Value.Minimum.Should().BeNull();

            [Test]
            public void It_should_have_null_maximum()
                => Subject.Value.Maximum.Should().BeNull();

            [Test]
            public void It_should_generate_generic_human_readable_string()
                => Subject.Value.ToHumanReadableString().Should().Be("(klipper) TEMPERATURE_WAIT");
        }

        public class When_parsing_with_case_insensitive_parameters : TemperatureWaitCommand_Tests
        {
            public When_parsing_with_case_insensitive_parameters()
            {
                Subject = new(() => new TemperatureWaitCommand(
                    new BaseKlipperCommand("TEMPERATURE_WAIT sensor=extruder minimum=190 maximum=210")));
            }

            [Test]
            public void It_should_parse_sensor_case_insensitively()
                => Subject.Value.Sensor.Should().Be("extruder");

            [Test]
            public void It_should_parse_minimum_case_insensitively()
                => Subject.Value.Minimum.Should().Be(190);

            [Test]
            public void It_should_parse_maximum_case_insensitively()
                => Subject.Value.Maximum.Should().Be(210);
        }

        public class When_parsing_with_extra_spaces : TemperatureWaitCommand_Tests
        {
            public When_parsing_with_extra_spaces()
            {
                Subject = new(() => new TemperatureWaitCommand(
                    new BaseKlipperCommand("TEMPERATURE_WAIT  SENSOR=extruder   MINIMUM=190   MAXIMUM=210")));
            }

            [Test]
            public void It_should_parse_sensor_name()
                => Subject.Value.Sensor.Should().Be("extruder");

            [Test]
            public void It_should_parse_minimum_temperature()
                => Subject.Value.Minimum.Should().Be(190);

            [Test]
            public void It_should_parse_maximum_temperature()
                => Subject.Value.Maximum.Should().Be(210);
        }

        public class When_parsing_with_invalid_minimum_value : TemperatureWaitCommand_Tests
        {
            public When_parsing_with_invalid_minimum_value()
            {
                Subject = new(() => new TemperatureWaitCommand(
                    new BaseKlipperCommand("TEMPERATURE_WAIT SENSOR=extruder MINIMUM=invalid")));
            }

            [Test]
            public void It_should_have_null_minimum_for_invalid_value()
                => Subject.Value.Minimum.Should().BeNull();

            [Test]
            public void It_should_still_parse_sensor_name()
                => Subject.Value.Sensor.Should().Be("extruder");
        }

        public class When_parsing_with_zero_minimum : TemperatureWaitCommand_Tests
        {
            public When_parsing_with_zero_minimum()
            {
                Subject = new(() => new TemperatureWaitCommand(
                    new BaseKlipperCommand("TEMPERATURE_WAIT SENSOR=extruder MINIMUM=0")));
            }

            [Test]
            public void It_should_parse_zero_as_valid_minimum()
                => Subject.Value.Minimum.Should().Be(0);

            [Test]
            public void It_should_generate_human_readable_string_with_zero()
                => Subject.Value.ToHumanReadableString().Should().Contain("0°C");
        }

        public class When_parsing_with_very_high_temperatures : TemperatureWaitCommand_Tests
        {
            public When_parsing_with_very_high_temperatures()
            {
                Subject = new(() => new TemperatureWaitCommand(
                    new BaseKlipperCommand("TEMPERATURE_WAIT SENSOR=extruder MINIMUM=400 MAXIMUM=450")));
            }

            [Test]
            public void It_should_parse_high_minimum()
                => Subject.Value.Minimum.Should().Be(400);

            [Test]
            public void It_should_parse_high_maximum()
                => Subject.Value.Maximum.Should().Be(450);
        }

        public class When_parsing_with_minimum_only_no_maximum : TemperatureWaitCommand_Tests
        {
            public When_parsing_with_minimum_only_no_maximum()
            {
                Subject = new(() => new TemperatureWaitCommand(
                    new BaseKlipperCommand("TEMPERATURE_WAIT SENSOR=heater_bed MINIMUM=55")));
            }

            [Test]
            public void It_should_generate_human_readable_string_without_maximum()
                => Subject.Value.ToHumanReadableString().Should().Be("(klipper) Wait for heater_bed to reach 55°C");
        }

        public class When_parsing_generic_sensor_name : TemperatureWaitCommand_Tests
        {
            public When_parsing_generic_sensor_name()
            {
                Subject = new(() => new TemperatureWaitCommand(
                    new BaseKlipperCommand("TEMPERATURE_WAIT SENSOR=heater_generic_2 MINIMUM=180 MAXIMUM=200")));
            }

            [Test]
            public void It_should_parse_generic_sensor_name()
                => Subject.Value.Sensor.Should().Be("heater_generic_2");

            [Test]
            public void It_should_parse_temperature_range()
            {
                Subject.Value.Minimum.Should().Be(180);
                Subject.Value.Maximum.Should().Be(200);
            }
        }
    }

    #endregion
}
