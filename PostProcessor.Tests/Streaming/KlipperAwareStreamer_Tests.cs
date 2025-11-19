using System.Collections.Generic;
using System.Linq;
using FluentAssertions;
using NUnit.Framework;
using PostProcessor.Core.GCodes;
using PostProcessor.Core.GCodes.Core;
using PostProcessor.Core.GCodes.Klipper;
using PostProcessor.Core.Streaming;

namespace PostProcessor.Tests.Streaming;

[TestFixture]
public class KlipperAwareStreamer_Tests
{
    protected GenericGCodeStatement Input = null!;
    protected GenericGCodeStatement? Output;

    protected KlipperAwareStreamer Subject;

    public KlipperAwareStreamer_Tests()
    {
        Subject = new();
    }

    [SetUp]
    public void Because() => Output = Subject.Process([Input]).FirstOrDefault();

    #region SET_HEATER_TEMPERATURE Tests

    public class When_processing_SET_HEATER_TEMPERATURE_command : KlipperAwareStreamer_Tests
    {
        public When_processing_SET_HEATER_TEMPERATURE_command()
        {
            Input = new BaseKlipperCommand("SET_HEATER_TEMPERATURE HEATER=extruder TARGET=200");
        }

        [Test]
        public void It_should_return_a_statement()
            => Assert.That(Output, Is.Not.Null);

        [Test]
        public void It_should_produce_SetHeaterTemperatureCommand()
            => Assert.That(Output, Is.InstanceOf<SetHeaterTemperatureCommand>());

        [Test]
        public void It_should_preserve_heater_parameter()
            => Assert.That((Output as SetHeaterTemperatureCommand)?.Heater, Is.EqualTo("extruder"));

        [Test]
        public void It_should_preserve_target_parameter()
            => Assert.That((Output as SetHeaterTemperatureCommand)?.Target, Is.EqualTo(200));

        [Test]
        public void It_should_preserve_original_statement()
            => Assert.That(Output?.OriginalStatement, Is.EqualTo("SET_HEATER_TEMPERATURE HEATER=extruder TARGET=200"));
    }

    public class When_processing_SET_HEATER_TEMPERATURE_with_bed : KlipperAwareStreamer_Tests
    {
        public When_processing_SET_HEATER_TEMPERATURE_with_bed()
        {
            Input = new BaseKlipperCommand("SET_HEATER_TEMPERATURE HEATER=heater_bed TARGET=60");
        }

        [Test]
        public void It_should_produce_SetHeaterTemperatureCommand()
            => Assert.That(Output, Is.InstanceOf<SetHeaterTemperatureCommand>());

        [Test]
        public void It_should_preserve_bed_heater_name()
            => Assert.That((Output as SetHeaterTemperatureCommand)?.Heater, Is.EqualTo("heater_bed"));

        [Test]
        public void It_should_preserve_target_temperature()
            => Assert.That((Output as SetHeaterTemperatureCommand)?.Target, Is.EqualTo(60));
    }

    public class When_processing_SET_HEATER_TEMPERATURE_with_comment : KlipperAwareStreamer_Tests
    {
        public When_processing_SET_HEATER_TEMPERATURE_with_comment()
        {
            Input = new BaseKlipperCommand("SET_HEATER_TEMPERATURE HEATER=extruder TARGET=200 ; preheat");
        }

        [Test]
        public void It_should_produce_SetHeaterTemperatureCommand()
            => Assert.That(Output, Is.InstanceOf<SetHeaterTemperatureCommand>());

        [Test]
        public void It_should_preserve_original_statement_with_comment()
            => Assert.That(Output?.OriginalStatement, Does.Contain("; preheat"));
    }

    public class When_processing_SET_HEATER_TEMPERATURE_case_insensitive : KlipperAwareStreamer_Tests
    {
        public When_processing_SET_HEATER_TEMPERATURE_case_insensitive()
        {
            Input = new BaseKlipperCommand("set_heater_temperature HEATER=extruder TARGET=200");
        }

        [Test]
        public void It_should_produce_SetHeaterTemperatureCommand()
            => Assert.That(Output, Is.InstanceOf<SetHeaterTemperatureCommand>());
    }

    #endregion

    #region TEMPERATURE_WAIT Tests

    public class When_processing_TEMPERATURE_WAIT_command : KlipperAwareStreamer_Tests
    {
        public When_processing_TEMPERATURE_WAIT_command()
        {
            Input = new BaseKlipperCommand("TEMPERATURE_WAIT SENSOR=extruder MINIMUM=190");
        }

        [Test]
        public void It_should_return_a_statement()
            => Assert.That(Output, Is.Not.Null);

        [Test]
        public void It_should_produce_TemperatureWaitCommand()
            => Assert.That(Output, Is.InstanceOf<TemperatureWaitCommand>());

        [Test]
        public void It_should_preserve_sensor_parameter()
            => Assert.That((Output as TemperatureWaitCommand)?.Sensor, Is.EqualTo("extruder"));

        [Test]
        public void It_should_preserve_minimum_parameter()
            => Assert.That((Output as TemperatureWaitCommand)?.Minimum, Is.EqualTo(190));

        [Test]
        public void It_should_preserve_original_statement()
            => Assert.That(Output?.OriginalStatement, Is.EqualTo("TEMPERATURE_WAIT SENSOR=extruder MINIMUM=190"));
    }

    public class When_processing_TEMPERATURE_WAIT_with_maximum : KlipperAwareStreamer_Tests
    {
        public When_processing_TEMPERATURE_WAIT_with_maximum()
        {
            Input = new BaseKlipperCommand("TEMPERATURE_WAIT SENSOR=extruder MINIMUM=190 MAXIMUM=210");
        }

        [Test]
        public void It_should_produce_TemperatureWaitCommand()
            => Assert.That(Output, Is.InstanceOf<TemperatureWaitCommand>());

        [Test]
        public void It_should_preserve_minimum_temperature()
            => Assert.That((Output as TemperatureWaitCommand)?.Minimum, Is.EqualTo(190));

        [Test]
        public void It_should_preserve_maximum_temperature()
            => Assert.That((Output as TemperatureWaitCommand)?.Maximum, Is.EqualTo(210));
    }

    public class When_processing_TEMPERATURE_WAIT_with_comment : KlipperAwareStreamer_Tests
    {
        public When_processing_TEMPERATURE_WAIT_with_comment()
        {
            Input = new BaseKlipperCommand("TEMPERATURE_WAIT SENSOR=extruder MINIMUM=190 ; wait for nozzle");
        }

        [Test]
        public void It_should_produce_TemperatureWaitCommand()
            => Assert.That(Output, Is.InstanceOf<TemperatureWaitCommand>());

        [Test]
        public void It_should_preserve_original_statement_with_comment()
            => Assert.That(Output?.OriginalStatement, Does.Contain("; wait for nozzle"));
    }

    public class When_processing_TEMPERATURE_WAIT_case_insensitive : KlipperAwareStreamer_Tests
    {
        public When_processing_TEMPERATURE_WAIT_case_insensitive()
        {
            Input = new BaseKlipperCommand("temperature_wait SENSOR=extruder MINIMUM=190");
        }

        [Test]
        public void It_should_produce_TemperatureWaitCommand()
            => Assert.That(Output, Is.InstanceOf<TemperatureWaitCommand>());
    }

    #endregion

    #region SET_FAN_SPEED Tests

    public class When_processing_SET_FAN_SPEED_command : KlipperAwareStreamer_Tests
    {
        public When_processing_SET_FAN_SPEED_command()
        {
            Input = new BaseKlipperCommand("SET_FAN_SPEED FAN=fan SPEED=0.5");
        }

        [Test]
        public void It_should_return_a_statement()
            => Assert.That(Output, Is.Not.Null);

        [Test]
        public void It_should_produce_SetFanSpeedKlipperCommand()
            => Assert.That(Output, Is.InstanceOf<SetFanSpeedKlipperCommand>());

        [Test]
        public void It_should_preserve_fan_parameter()
            => Assert.That((Output as SetFanSpeedKlipperCommand)?.Fan, Is.EqualTo("fan"));

        [Test]
        public void It_should_preserve_speed_parameter()
            => Assert.That((Output as SetFanSpeedKlipperCommand)?.Speed, Is.EqualTo(0.5m));

        [Test]
        public void It_should_preserve_original_statement()
            => Assert.That(Output?.OriginalStatement, Is.EqualTo("SET_FAN_SPEED FAN=fan SPEED=0.5"));
    }

    public class When_processing_SET_FAN_SPEED_with_different_fan : KlipperAwareStreamer_Tests
    {
        public When_processing_SET_FAN_SPEED_with_different_fan()
        {
            Input = new BaseKlipperCommand("SET_FAN_SPEED FAN=fan0 SPEED=0.75");
        }

        [Test]
        public void It_should_produce_SetFanSpeedKlipperCommand()
            => Assert.That(Output, Is.InstanceOf<SetFanSpeedKlipperCommand>());

        [Test]
        public void It_should_preserve_fan_name()
            => Assert.That((Output as SetFanSpeedKlipperCommand)?.Fan, Is.EqualTo("fan0"));

        [Test]
        public void It_should_preserve_speed_value()
            => Assert.That((Output as SetFanSpeedKlipperCommand)?.Speed, Is.EqualTo(0.75m));
    }

    public class When_processing_SET_FAN_SPEED_with_comment : KlipperAwareStreamer_Tests
    {
        public When_processing_SET_FAN_SPEED_with_comment()
        {
            Input = new BaseKlipperCommand("SET_FAN_SPEED FAN=fan SPEED=0.5 ; cooling fan");
        }

        [Test]
        public void It_should_produce_SetFanSpeedKlipperCommand()
            => Assert.That(Output, Is.InstanceOf<SetFanSpeedKlipperCommand>());

        [Test]
        public void It_should_preserve_original_statement_with_comment()
            => Assert.That(Output?.OriginalStatement, Does.Contain("; cooling fan"));
    }

    public class When_processing_SET_FAN_SPEED_case_insensitive : KlipperAwareStreamer_Tests
    {
        public When_processing_SET_FAN_SPEED_case_insensitive()
        {
            Input = new BaseKlipperCommand("set_fan_speed FAN=fan SPEED=0.5");
        }

        [Test]
        public void It_should_produce_SetFanSpeedKlipperCommand()
            => Assert.That(Output, Is.InstanceOf<SetFanSpeedKlipperCommand>());
    }

    #endregion

    #region QUERY_ENDSTOPS Tests

    public class When_processing_QUERY_ENDSTOPS_command : KlipperAwareStreamer_Tests
    {
        public When_processing_QUERY_ENDSTOPS_command()
        {
            Input = new BaseKlipperCommand("QUERY_ENDSTOPS");
        }

        [Test]
        public void It_should_return_a_statement()
            => Assert.That(Output, Is.Not.Null);

        [Test]
        public void It_should_produce_QueryEndstopsCommand()
            => Assert.That(Output, Is.InstanceOf<QueryEndstopsCommand>());

        [Test]
        public void It_should_preserve_original_statement()
            => Assert.That(Output?.OriginalStatement, Is.EqualTo("QUERY_ENDSTOPS"));
    }

    public class When_processing_QUERY_ENDSTOPS_with_spaces : KlipperAwareStreamer_Tests
    {
        public When_processing_QUERY_ENDSTOPS_with_spaces()
        {
            Input = new BaseKlipperCommand("QUERY_ENDSTOPS  ");
        }

        [Test]
        public void It_should_produce_QueryEndstopsCommand()
            => Assert.That(Output, Is.InstanceOf<QueryEndstopsCommand>());

        [Test]
        public void It_should_preserve_original_statement()
            => Assert.That(Output?.OriginalStatement, Is.EqualTo("QUERY_ENDSTOPS  "));
    }

    public class When_processing_QUERY_ENDSTOPS_with_comment : KlipperAwareStreamer_Tests
    {
        public When_processing_QUERY_ENDSTOPS_with_comment()
        {
            Input = new BaseKlipperCommand("QUERY_ENDSTOPS ; check endstop status");
        }

        [Test]
        public void It_should_produce_QueryEndstopsCommand()
            => Assert.That(Output, Is.InstanceOf<QueryEndstopsCommand>());

        [Test]
        public void It_should_preserve_original_statement_with_comment()
            => Assert.That(Output?.OriginalStatement, Does.Contain("; check endstop status"));
    }

    public class When_processing_QUERY_ENDSTOPS_case_insensitive : KlipperAwareStreamer_Tests
    {
        public When_processing_QUERY_ENDSTOPS_case_insensitive()
        {
            Input = new BaseKlipperCommand("query_endstops");
        }

        [Test]
        public void It_should_produce_QueryEndstopsCommand()
            => Assert.That(Output, Is.InstanceOf<QueryEndstopsCommand>());
    }

    #endregion

    #region GET_POSITION Tests

    public class When_processing_GET_POSITION_command : KlipperAwareStreamer_Tests
    {
        public When_processing_GET_POSITION_command()
        {
            Input = new BaseKlipperCommand("GET_POSITION");
        }

        [Test]
        public void It_should_return_a_statement()
            => Assert.That(Output, Is.Not.Null);

        [Test]
        public void It_should_produce_GetPositionKlipperCommand()
            => Assert.That(Output, Is.InstanceOf<GetPositionKlipperCommand>());

        [Test]
        public void It_should_preserve_original_statement()
            => Assert.That(Output?.OriginalStatement, Is.EqualTo("GET_POSITION"));
    }

    public class When_processing_GET_POSITION_with_spaces : KlipperAwareStreamer_Tests
    {
        public When_processing_GET_POSITION_with_spaces()
        {
            Input = new BaseKlipperCommand("GET_POSITION  ");
        }

        [Test]
        public void It_should_produce_GetPositionKlipperCommand()
            => Assert.That(Output, Is.InstanceOf<GetPositionKlipperCommand>());

        [Test]
        public void It_should_preserve_original_statement()
            => Assert.That(Output?.OriginalStatement, Is.EqualTo("GET_POSITION  "));
    }

    public class When_processing_GET_POSITION_with_comment : KlipperAwareStreamer_Tests
    {
        public When_processing_GET_POSITION_with_comment()
        {
            Input = new BaseKlipperCommand("GET_POSITION ; get current position");
        }

        [Test]
        public void It_should_produce_GetPositionKlipperCommand()
            => Assert.That(Output, Is.InstanceOf<GetPositionKlipperCommand>());

        [Test]
        public void It_should_preserve_original_statement_with_comment()
            => Assert.That(Output?.OriginalStatement, Does.Contain("; get current position"));
    }

    public class When_processing_GET_POSITION_case_insensitive : KlipperAwareStreamer_Tests
    {
        public When_processing_GET_POSITION_case_insensitive()
        {
            Input = new BaseKlipperCommand("get_position");
        }

        [Test]
        public void It_should_produce_GetPositionKlipperCommand()
            => Assert.That(Output, Is.InstanceOf<GetPositionKlipperCommand>());
    }

    #endregion

    #region SAVE_CONFIG Tests

    public class When_processing_SAVE_CONFIG_command : KlipperAwareStreamer_Tests
    {
        public When_processing_SAVE_CONFIG_command()
        {
            Input = new BaseKlipperCommand("SAVE_CONFIG");
        }

        [Test]
        public void It_should_return_a_statement()
            => Assert.That(Output, Is.Not.Null);

        [Test]
        public void It_should_produce_SaveConfigCommand()
            => Assert.That(Output, Is.InstanceOf<SaveConfigCommand>());

        [Test]
        public void It_should_preserve_original_statement()
            => Assert.That(Output?.OriginalStatement, Is.EqualTo("SAVE_CONFIG"));
    }

    public class When_processing_SAVE_CONFIG_with_spaces : KlipperAwareStreamer_Tests
    {
        public When_processing_SAVE_CONFIG_with_spaces()
        {
            Input = new BaseKlipperCommand("SAVE_CONFIG  ");
        }

        [Test]
        public void It_should_produce_SaveConfigCommand()
            => Assert.That(Output, Is.InstanceOf<SaveConfigCommand>());

        [Test]
        public void It_should_preserve_original_statement()
            => Assert.That(Output?.OriginalStatement, Is.EqualTo("SAVE_CONFIG  "));
    }

    public class When_processing_SAVE_CONFIG_with_comment : KlipperAwareStreamer_Tests
    {
        public When_processing_SAVE_CONFIG_with_comment()
        {
            Input = new BaseKlipperCommand("SAVE_CONFIG ; persist configuration");
        }

        [Test]
        public void It_should_produce_SaveConfigCommand()
            => Assert.That(Output, Is.InstanceOf<SaveConfigCommand>());

        [Test]
        public void It_should_preserve_original_statement_with_comment()
            => Assert.That(Output?.OriginalStatement, Does.Contain("; persist configuration"));
    }

    public class When_processing_SAVE_CONFIG_case_insensitive : KlipperAwareStreamer_Tests
    {
        public When_processing_SAVE_CONFIG_case_insensitive()
        {
            Input = new BaseKlipperCommand("save_config");
        }

        [Test]
        public void It_should_produce_SaveConfigCommand()
            => Assert.That(Output, Is.InstanceOf<SaveConfigCommand>());
    }

    #endregion

    #region ACTIVATE_EXTRUDER Tests

    public class When_processing_ACTIVATE_EXTRUDER_command : KlipperAwareStreamer_Tests
    {
        public When_processing_ACTIVATE_EXTRUDER_command()
        {
            Input = new BaseKlipperCommand("ACTIVATE_EXTRUDER EXTRUDER=extruder");
        }

        [Test]
        public void It_should_return_a_statement()
            => Assert.That(Output, Is.Not.Null);

        [Test]
        public void It_should_produce_ActivateExtruderCommand()
            => Assert.That(Output, Is.InstanceOf<ActivateExtruderCommand>());

        [Test]
        public void It_should_preserve_extruder_parameter()
            => Assert.That((Output as ActivateExtruderCommand)?.Extruder, Is.EqualTo("extruder"));

        [Test]
        public void It_should_preserve_original_statement()
            => Assert.That(Output?.OriginalStatement, Is.EqualTo("ACTIVATE_EXTRUDER EXTRUDER=extruder"));
    }

    public class When_processing_ACTIVATE_EXTRUDER_with_extruder1 : KlipperAwareStreamer_Tests
    {
        public When_processing_ACTIVATE_EXTRUDER_with_extruder1()
        {
            Input = new BaseKlipperCommand("ACTIVATE_EXTRUDER EXTRUDER=extruder1");
        }

        [Test]
        public void It_should_produce_ActivateExtruderCommand()
            => Assert.That(Output, Is.InstanceOf<ActivateExtruderCommand>());

        [Test]
        public void It_should_preserve_extruder_parameter()
            => Assert.That((Output as ActivateExtruderCommand)?.Extruder, Is.EqualTo("extruder1"));
    }

    public class When_processing_ACTIVATE_EXTRUDER_with_comment : KlipperAwareStreamer_Tests
    {
        public When_processing_ACTIVATE_EXTRUDER_with_comment()
        {
            Input = new BaseKlipperCommand("ACTIVATE_EXTRUDER EXTRUDER=extruder1 ; switch to extruder 1");
        }

        [Test]
        public void It_should_produce_ActivateExtruderCommand()
            => Assert.That(Output, Is.InstanceOf<ActivateExtruderCommand>());

        [Test]
        public void It_should_preserve_original_statement_with_comment()
            => Assert.That(Output?.OriginalStatement, Does.Contain("; switch to extruder 1"));
    }

    public class When_processing_ACTIVATE_EXTRUDER_case_insensitive : KlipperAwareStreamer_Tests
    {
        public When_processing_ACTIVATE_EXTRUDER_case_insensitive()
        {
            Input = new BaseKlipperCommand("activate_extruder EXTRUDER=extruder");
        }

        [Test]
        public void It_should_produce_ActivateExtruderCommand()
            => Assert.That(Output, Is.InstanceOf<ActivateExtruderCommand>());
    }

    #endregion

    #region Pass-Through Tests

    public class When_processing_traditional_GCode_StandardCommandGCode : KlipperAwareStreamer_Tests
    {
        public When_processing_traditional_GCode_StandardCommandGCode()
        {
            Input = new StandardCommandGCode("G1 X10 Y20");
        }

        [Test]
        public void It_should_pass_through_unchanged()
            => Assert.That(Output, Is.InstanceOf<StandardCommandGCode>());

        [Test]
        public void It_should_not_transform_to_klipper_command()
            => Assert.That(Output, Is.Not.InstanceOf<SetHeaterTemperatureCommand>());

        [Test]
        public void It_should_preserve_command_number()
            => Assert.That((Output as StandardCommandGCode)?.CommandNumber, Is.EqualTo(1));
    }

    public class When_processing_traditional_GCode_ExtendedCommandGCode : KlipperAwareStreamer_Tests
    {
        public When_processing_traditional_GCode_ExtendedCommandGCode()
        {
            Input = new ExtendedCommandGCode("M104 S200");
        }

        [Test]
        public void It_should_pass_through_unchanged()
            => Assert.That(Output, Is.InstanceOf<ExtendedCommandGCode>());

        [Test]
        public void It_should_not_transform_to_klipper_command()
            => Assert.That(Output, Is.Not.InstanceOf<SetHeaterTemperatureCommand>());

        [Test]
        public void It_should_preserve_command_number()
            => Assert.That((Output as ExtendedCommandGCode)?.CommandNumber, Is.EqualTo(104));
    }

    public class When_processing_unknown_klipper_command : KlipperAwareStreamer_Tests
    {
        public When_processing_unknown_klipper_command()
        {
            Input = new BaseKlipperCommand("UNKNOWN_KLIPPER_COMMAND PARAM=value");
        }

        [Test]
        public void It_should_pass_through_unchanged()
            => Assert.That(Output, Is.InstanceOf<BaseKlipperCommand>());

        [Test]
        public void It_should_not_transform_to_specialized_command()
            => Assert.That(Output, Is.Not.InstanceOf<SetHeaterTemperatureCommand>());

        [Test]
        public void It_should_preserve_command_name()
            => Assert.That((Output as BaseKlipperCommand)?.CommandName, Is.EqualTo("UNKNOWN_KLIPPER_COMMAND"));

        [Test]
        public void It_should_preserve_original_statement()
            => Assert.That(Output?.OriginalStatement, Is.EqualTo("UNKNOWN_KLIPPER_COMMAND PARAM=value"));
    }

    public class When_processing_comment : KlipperAwareStreamer_Tests
    {
        public When_processing_comment()
        {
            Input = new GCodeComment("; This is a comment");
        }

        [Test]
        public void It_should_pass_through_unchanged()
            => Assert.That(Output, Is.InstanceOf<GCodeComment>());
    }

    public class When_processing_blank_line : KlipperAwareStreamer_Tests
    {
        public When_processing_blank_line()
        {
            Input = new GCodeBlankLine();
        }

        [Test]
        public void It_should_pass_through_unchanged()
            => Assert.That(Output, Is.InstanceOf<GCodeBlankLine>());
    }

    #endregion

    #region Multiple Command Tests

    public class When_processing_multiple_klipper_commands : KlipperAwareStreamer_Tests
    {
        private GenericGCodeStatement[] Outputs = null!;

        [SetUp]
        public new void Because()
        {
            var input = new GenericGCodeStatement[]
            {
                new BaseKlipperCommand("SET_HEATER_TEMPERATURE HEATER=extruder TARGET=200"),
                new BaseKlipperCommand("TEMPERATURE_WAIT SENSOR=extruder MINIMUM=190"),
                new BaseKlipperCommand("SET_FAN_SPEED FAN=fan SPEED=0.5"),
                new BaseKlipperCommand("QUERY_ENDSTOPS")
            };
            Outputs = Subject.Process(input).ToArray();
        }

        [Test]
        public void It_should_process_all_commands()
            => Assert.That(Outputs, Has.Length.EqualTo(4));

        [Test]
        public void It_should_convert_first_to_SetHeaterTemperatureCommand()
            => Assert.That(Outputs[0], Is.InstanceOf<SetHeaterTemperatureCommand>());

        [Test]
        public void It_should_convert_second_to_TemperatureWaitCommand()
            => Assert.That(Outputs[1], Is.InstanceOf<TemperatureWaitCommand>());

        [Test]
        public void It_should_convert_third_to_SetFanSpeedKlipperCommand()
            => Assert.That(Outputs[2], Is.InstanceOf<SetFanSpeedKlipperCommand>());

        [Test]
        public void It_should_convert_fourth_to_QueryEndstopsCommand()
            => Assert.That(Outputs[3], Is.InstanceOf<QueryEndstopsCommand>());
    }

    public class When_processing_mixed_klipper_and_traditional_commands : KlipperAwareStreamer_Tests
    {
        private GenericGCodeStatement[] Outputs = null!;

        [SetUp]
        public new void Because()
        {
            var input = new GenericGCodeStatement[]
            {
                new BaseKlipperCommand("SET_HEATER_TEMPERATURE HEATER=extruder TARGET=200"),
                new ExtendedCommandGCode("M104 S200"),
                new BaseKlipperCommand("TEMPERATURE_WAIT SENSOR=extruder MINIMUM=190"),
                new StandardCommandGCode("G1 X10 Y20"),
                new BaseKlipperCommand("QUERY_ENDSTOPS")
            };
            Outputs = Subject.Process(input).ToArray();
        }

        [Test]
        public void It_should_process_all_commands()
            => Assert.That(Outputs, Has.Length.EqualTo(5));

        [Test]
        public void It_should_convert_klipper_commands_and_pass_through_traditional()
        {
            Assert.That(Outputs[0], Is.InstanceOf<SetHeaterTemperatureCommand>());
            Assert.That(Outputs[1], Is.InstanceOf<ExtendedCommandGCode>());
            Assert.That(Outputs[1], Is.Not.InstanceOf<SetHeaterTemperatureCommand>());
            Assert.That(Outputs[2], Is.InstanceOf<TemperatureWaitCommand>());
            Assert.That(Outputs[3], Is.InstanceOf<StandardCommandGCode>());
            Assert.That(Outputs[3], Is.Not.InstanceOf<TemperatureWaitCommand>());
            Assert.That(Outputs[4], Is.InstanceOf<QueryEndstopsCommand>());
        }
    }

    public class When_processing_all_klipper_command_types : KlipperAwareStreamer_Tests
    {
        private GenericGCodeStatement[] Outputs = null!;

        [SetUp]
        public new void Because()
        {
            var input = new GenericGCodeStatement[]
            {
                new BaseKlipperCommand("SET_HEATER_TEMPERATURE HEATER=extruder TARGET=200"),
                new BaseKlipperCommand("TEMPERATURE_WAIT SENSOR=extruder MINIMUM=190"),
                new BaseKlipperCommand("SET_FAN_SPEED FAN=fan SPEED=0.5"),
                new BaseKlipperCommand("QUERY_ENDSTOPS"),
                new BaseKlipperCommand("GET_POSITION"),
                new BaseKlipperCommand("SAVE_CONFIG"),
                new BaseKlipperCommand("ACTIVATE_EXTRUDER EXTRUDER=extruder")
            };
            Outputs = Subject.Process(input).ToArray();
        }

        [Test]
        public void It_should_process_all_seven_commands()
            => Assert.That(Outputs, Has.Length.EqualTo(7));

        [Test]
        public void It_should_convert_all_to_specialized_commands()
        {
            Assert.That(Outputs[0], Is.InstanceOf<SetHeaterTemperatureCommand>());
            Assert.That(Outputs[1], Is.InstanceOf<TemperatureWaitCommand>());
            Assert.That(Outputs[2], Is.InstanceOf<SetFanSpeedKlipperCommand>());
            Assert.That(Outputs[3], Is.InstanceOf<QueryEndstopsCommand>());
            Assert.That(Outputs[4], Is.InstanceOf<GetPositionKlipperCommand>());
            Assert.That(Outputs[5], Is.InstanceOf<SaveConfigCommand>());
            Assert.That(Outputs[6], Is.InstanceOf<ActivateExtruderCommand>());
        }
    }

    #endregion

    #region Case Sensitivity Tests

    public class When_processing_lowercase_command_names : KlipperAwareStreamer_Tests
    {
        private GenericGCodeStatement[] Outputs = null!;

        [SetUp]
        public new void Because()
        {
            var input = new GenericGCodeStatement[]
            {
                new BaseKlipperCommand("set_heater_temperature HEATER=extruder TARGET=200"),
                new BaseKlipperCommand("temperature_wait SENSOR=extruder MINIMUM=190"),
                new BaseKlipperCommand("set_fan_speed FAN=fan SPEED=0.5"),
                new BaseKlipperCommand("query_endstops"),
                new BaseKlipperCommand("get_position"),
                new BaseKlipperCommand("save_config"),
                new BaseKlipperCommand("activate_extruder EXTRUDER=extruder")
            };
            Outputs = Subject.Process(input).ToArray();
        }

        [Test]
        public void It_should_transform_all_lowercase_commands()
        {
            Assert.That(Outputs[0], Is.InstanceOf<SetHeaterTemperatureCommand>());
            Assert.That(Outputs[1], Is.InstanceOf<TemperatureWaitCommand>());
            Assert.That(Outputs[2], Is.InstanceOf<SetFanSpeedKlipperCommand>());
            Assert.That(Outputs[3], Is.InstanceOf<QueryEndstopsCommand>());
            Assert.That(Outputs[4], Is.InstanceOf<GetPositionKlipperCommand>());
            Assert.That(Outputs[5], Is.InstanceOf<SaveConfigCommand>());
            Assert.That(Outputs[6], Is.InstanceOf<ActivateExtruderCommand>());
        }
    }

    public class When_processing_mixed_case_command_names : KlipperAwareStreamer_Tests
    {
        private GenericGCodeStatement[] Outputs = null!;

        [SetUp]
        public new void Because()
        {
            var input = new GenericGCodeStatement[]
            {
                new BaseKlipperCommand("Set_Heater_Temperature HEATER=extruder TARGET=200"),
                new BaseKlipperCommand("Temperature_Wait SENSOR=extruder MINIMUM=190"),
                new BaseKlipperCommand("Set_Fan_Speed FAN=fan SPEED=0.5")
            };
            Outputs = Subject.Process(input).ToArray();
        }

        [Test]
        public void It_should_transform_all_mixed_case_commands()
        {
            Assert.That(Outputs[0], Is.InstanceOf<SetHeaterTemperatureCommand>());
            Assert.That(Outputs[1], Is.InstanceOf<TemperatureWaitCommand>());
            Assert.That(Outputs[2], Is.InstanceOf<SetFanSpeedKlipperCommand>());
        }
    }

    #endregion

    #region SET_GCODE_OFFSET Tests

    public class When_processing_set_gcode_offset_command : KlipperAwareStreamer_Tests
    {
        private List<GenericGCodeStatement> Outputs = null!;

        public When_processing_set_gcode_offset_command()
        {
            var input = new[] { new BaseKlipperCommand("SET_GCODE_OFFSET X=1.0 Y=-0.5 Z=0.1") };
            Outputs = Subject.Process(input).ToList();
        }

        [Test]
        public void It_should_return_one_command()
            => Outputs.Should().HaveCount(1);

        [Test]
        public void It_should_return_SetGcodeOffsetCommand()
            => Outputs[0].Should().BeOfType<SetGcodeOffsetCommand>();

        [Test]
        public void It_should_preserve_X_parameter()
            => ((SetGcodeOffsetCommand)Outputs[0]).X.Should().Be(1.0m);

        [Test]
        public void It_should_preserve_Y_parameter()
            => ((SetGcodeOffsetCommand)Outputs[0]).Y.Should().Be(-0.5m);

        [Test]
        public void It_should_preserve_Z_parameter()
            => ((SetGcodeOffsetCommand)Outputs[0]).Z.Should().Be(0.1m);
    }

    public class When_processing_set_gcode_offset_with_move : KlipperAwareStreamer_Tests
    {
        private List<GenericGCodeStatement> Outputs = null!;

        public When_processing_set_gcode_offset_with_move()
        {
            var input = new[] { new BaseKlipperCommand("SET_GCODE_OFFSET Z=0.05 MOVE=1 MOVE_SPEED=100") };
            Outputs = Subject.Process(input).ToList();
        }

        [Test]
        public void It_should_return_SetGcodeOffsetCommand()
            => Outputs[0].Should().BeOfType<SetGcodeOffsetCommand>();

        [Test]
        public void It_should_preserve_Z_parameter()
            => ((SetGcodeOffsetCommand)Outputs[0]).Z.Should().Be(0.05m);

        [Test]
        public void It_should_preserve_MOVE_parameter()
            => ((SetGcodeOffsetCommand)Outputs[0]).Move.Should().Be(1);

        [Test]
        public void It_should_preserve_MOVE_SPEED_parameter()
            => ((SetGcodeOffsetCommand)Outputs[0]).MoveSpeed.Should().Be(100m);
    }

    public class When_processing_set_gcode_offset_case_insensitive : KlipperAwareStreamer_Tests
    {
        private List<GenericGCodeStatement> Outputs = null!;

        public When_processing_set_gcode_offset_case_insensitive()
        {
            var input = new[] { new BaseKlipperCommand("set_gcode_offset X=2.5") };
            Outputs = Subject.Process(input).ToList();
        }

        [Test]
        public void It_should_recognize_lowercase_command()
            => Outputs[0].Should().BeOfType<SetGcodeOffsetCommand>();

        [Test]
        public void It_should_preserve_parameter()
            => ((SetGcodeOffsetCommand)Outputs[0]).X.Should().Be(2.5m);
    }

    #endregion

    #region SET_VELOCITY_LIMIT Tests

    public class When_processing_set_velocity_limit_command : KlipperAwareStreamer_Tests
    {
        private List<GenericGCodeStatement> Outputs = null!;

        public When_processing_set_velocity_limit_command()
        {
            var input = new[] { new BaseKlipperCommand("SET_VELOCITY_LIMIT VELOCITY=300 ACCEL=3000") };
            Outputs = Subject.Process(input).ToList();
        }

        [Test]
        public void It_should_return_one_command()
            => Outputs.Should().HaveCount(1);

        [Test]
        public void It_should_return_SetVelocityLimitCommand()
            => Outputs[0].Should().BeOfType<SetVelocityLimitCommand>();

        [Test]
        public void It_should_preserve_VELOCITY_parameter()
            => ((SetVelocityLimitCommand)Outputs[0]).Velocity.Should().Be(300m);

        [Test]
        public void It_should_preserve_ACCEL_parameter()
            => ((SetVelocityLimitCommand)Outputs[0]).Accel.Should().Be(3000m);
    }

    public class When_processing_set_velocity_limit_with_all_parameters : KlipperAwareStreamer_Tests
    {
        private List<GenericGCodeStatement> Outputs = null!;

        public When_processing_set_velocity_limit_with_all_parameters()
        {
            var input = new[] { new BaseKlipperCommand("SET_VELOCITY_LIMIT VELOCITY=300 ACCEL=3000 ACCEL_TO_DECEL=1500 SQUARE_CORNER_VELOCITY=5") };
            Outputs = Subject.Process(input).ToList();
        }

        [Test]
        public void It_should_return_SetVelocityLimitCommand()
            => Outputs[0].Should().BeOfType<SetVelocityLimitCommand>();

        [Test]
        public void It_should_preserve_all_parameters()
        {
            var cmd = (SetVelocityLimitCommand)Outputs[0];
            cmd.Velocity.Should().Be(300m);
            cmd.Accel.Should().Be(3000m);
            cmd.AccelToDecel.Should().Be(1500m);
            cmd.SquareCornerVelocity.Should().Be(5m);
        }
    }

    public class When_processing_set_velocity_limit_case_insensitive : KlipperAwareStreamer_Tests
    {
        private List<GenericGCodeStatement> Outputs = null!;

        public When_processing_set_velocity_limit_case_insensitive()
        {
            var input = new[] { new BaseKlipperCommand("set_velocity_limit VELOCITY=250 ACCEL=2500") };
            Outputs = Subject.Process(input).ToList();
        }

        [Test]
        public void It_should_recognize_lowercase_command()
            => Outputs[0].Should().BeOfType<SetVelocityLimitCommand>();

        [Test]
        public void It_should_preserve_parameters()
        {
            var cmd = (SetVelocityLimitCommand)Outputs[0];
            cmd.Velocity.Should().Be(250m);
            cmd.Accel.Should().Be(2500m);
        }
    }

    #endregion

    #region SET_PRESSURE_ADVANCE Tests

    public class When_processing_set_pressure_advance_command : KlipperAwareStreamer_Tests
    {
        private List<GenericGCodeStatement> Outputs = null!;

        public When_processing_set_pressure_advance_command()
        {
            var input = new[] { new BaseKlipperCommand("SET_PRESSURE_ADVANCE ADVANCE=0.022 SMOOTH_TIME=0.02") };
            Outputs = Subject.Process(input).ToList();
        }

        [Test]
        public void It_should_return_one_command()
            => Outputs.Should().HaveCount(1);

        [Test]
        public void It_should_return_SetPressureAdvanceCommand()
            => Outputs[0].Should().BeOfType<SetPressureAdvanceCommand>();

        [Test]
        public void It_should_preserve_ADVANCE_parameter()
            => ((SetPressureAdvanceCommand)Outputs[0]).Advance.Should().Be(0.022m);

        [Test]
        public void It_should_preserve_SMOOTH_TIME_parameter()
            => ((SetPressureAdvanceCommand)Outputs[0]).SmoothTime.Should().Be(0.02m);

        [Test]
        public void It_should_preserve_original_statement()
            => Outputs[0].OriginalStatement.Should().Be("SET_PRESSURE_ADVANCE ADVANCE=0.022 SMOOTH_TIME=0.02");
    }

    public class When_processing_set_pressure_advance_with_extruder : KlipperAwareStreamer_Tests
    {
        private List<GenericGCodeStatement> Outputs = null!;

        public When_processing_set_pressure_advance_with_extruder()
        {
            var input = new[] { new BaseKlipperCommand("SET_PRESSURE_ADVANCE ADVANCE=0.025 EXTRUDER=extruder1") };
            Outputs = Subject.Process(input).ToList();
        }

        [Test]
        public void It_should_return_SetPressureAdvanceCommand()
            => Outputs[0].Should().BeOfType<SetPressureAdvanceCommand>();

        [Test]
        public void It_should_preserve_ADVANCE_parameter()
            => ((SetPressureAdvanceCommand)Outputs[0]).Advance.Should().Be(0.025m);

        [Test]
        public void It_should_preserve_EXTRUDER_parameter()
            => ((SetPressureAdvanceCommand)Outputs[0]).Extruder.Should().Be("extruder1");
    }

    public class When_processing_set_pressure_advance_with_all_parameters : KlipperAwareStreamer_Tests
    {
        private List<GenericGCodeStatement> Outputs = null!;

        public When_processing_set_pressure_advance_with_all_parameters()
        {
            var input = new[] { new BaseKlipperCommand("SET_PRESSURE_ADVANCE ADVANCE=0.022 SMOOTH_TIME=0.02 EXTRUDER=extruder") };
            Outputs = Subject.Process(input).ToList();
        }

        [Test]
        public void It_should_return_SetPressureAdvanceCommand()
            => Outputs[0].Should().BeOfType<SetPressureAdvanceCommand>();

        [Test]
        public void It_should_preserve_all_parameters()
        {
            var cmd = (SetPressureAdvanceCommand)Outputs[0];
            cmd.Advance.Should().Be(0.022m);
            cmd.SmoothTime.Should().Be(0.02m);
            cmd.Extruder.Should().Be("extruder");
        }
    }

    public class When_processing_set_pressure_advance_advance_only : KlipperAwareStreamer_Tests
    {
        private List<GenericGCodeStatement> Outputs = null!;

        public When_processing_set_pressure_advance_advance_only()
        {
            var input = new[] { new BaseKlipperCommand("SET_PRESSURE_ADVANCE ADVANCE=0.022") };
            Outputs = Subject.Process(input).ToList();
        }

        [Test]
        public void It_should_return_SetPressureAdvanceCommand()
            => Outputs[0].Should().BeOfType<SetPressureAdvanceCommand>();

        [Test]
        public void It_should_preserve_ADVANCE_parameter()
            => ((SetPressureAdvanceCommand)Outputs[0]).Advance.Should().Be(0.022m);

        [Test]
        public void It_should_have_null_smooth_time()
            => ((SetPressureAdvanceCommand)Outputs[0]).SmoothTime.Should().BeNull();

        [Test]
        public void It_should_have_null_extruder()
            => ((SetPressureAdvanceCommand)Outputs[0]).Extruder.Should().BeNull();
    }

    public class When_processing_set_pressure_advance_with_trailing_comment : KlipperAwareStreamer_Tests
    {
        private List<GenericGCodeStatement> Outputs = null!;

        public When_processing_set_pressure_advance_with_trailing_comment()
        {
            var input = new[] { new BaseKlipperCommand("SET_PRESSURE_ADVANCE ADVANCE=0.022 SMOOTH_TIME=0.02 ; configure pressure advance") };
            Outputs = Subject.Process(input).ToList();
        }

        [Test]
        public void It_should_return_SetPressureAdvanceCommand()
            => Outputs[0].Should().BeOfType<SetPressureAdvanceCommand>();

        [Test]
        public void It_should_preserve_original_statement_with_comment()
            => Outputs[0].OriginalStatement.Should().Contain("; configure pressure advance");
    }

    public class When_processing_set_pressure_advance_case_insensitive : KlipperAwareStreamer_Tests
    {
        private List<GenericGCodeStatement> Outputs = null!;

        public When_processing_set_pressure_advance_case_insensitive()
        {
            var input = new[] { new BaseKlipperCommand("set_pressure_advance ADVANCE=0.05 SMOOTH_TIME=0.05") };
            Outputs = Subject.Process(input).ToList();
        }

        [Test]
        public void It_should_recognize_lowercase_command()
            => Outputs[0].Should().BeOfType<SetPressureAdvanceCommand>();

        [Test]
        public void It_should_preserve_parameters()
        {
            var cmd = (SetPressureAdvanceCommand)Outputs[0];
            cmd.Advance.Should().Be(0.05m);
            cmd.SmoothTime.Should().Be(0.05m);
        }
    }

    public class When_processing_set_pressure_advance_zero_to_disable : KlipperAwareStreamer_Tests
    {
        private List<GenericGCodeStatement> Outputs = null!;

        public When_processing_set_pressure_advance_zero_to_disable()
        {
            var input = new[] { new BaseKlipperCommand("SET_PRESSURE_ADVANCE ADVANCE=0") };
            Outputs = Subject.Process(input).ToList();
        }

        [Test]
        public void It_should_return_SetPressureAdvanceCommand()
            => Outputs[0].Should().BeOfType<SetPressureAdvanceCommand>();

        [Test]
        public void It_should_preserve_zero_advance_parameter()
            => ((SetPressureAdvanceCommand)Outputs[0]).Advance.Should().Be(0m);
    }

    #endregion

    #region BED_MESH_CALIBRATE Tests

    public class When_processing_bed_mesh_calibrate_command : KlipperAwareStreamer_Tests
    {
        private List<GenericGCodeStatement> Outputs = null!;

        public When_processing_bed_mesh_calibrate_command()
        {
            var input = new[] { new BaseKlipperCommand("BED_MESH_CALIBRATE") };
            Outputs = Subject.Process(input).ToList();
        }

        [Test]
        public void It_should_return_one_command()
            => Outputs.Should().HaveCount(1);

        [Test]
        public void It_should_return_BedMeshCalibrateCommand()
            => Outputs[0].Should().BeOfType<BedMeshCalibrateCommand>();
    }

    public class When_processing_bed_mesh_calibrate_with_adaptive : KlipperAwareStreamer_Tests
    {
        private List<GenericGCodeStatement> Outputs = null!;

        public When_processing_bed_mesh_calibrate_with_adaptive()
        {
            var input = new[] { new BaseKlipperCommand("BED_MESH_CALIBRATE ADAPTIVE=1 ADAPTIVE_MARGIN=5") };
            Outputs = Subject.Process(input).ToList();
        }

        [Test]
        public void It_should_return_BedMeshCalibrateCommand()
            => Outputs[0].Should().BeOfType<BedMeshCalibrateCommand>();

        [Test]
        public void It_should_preserve_ADAPTIVE_parameter()
            => ((BedMeshCalibrateCommand)Outputs[0]).Adaptive.Should().Be(1);

        [Test]
        public void It_should_preserve_ADAPTIVE_MARGIN_parameter()
            => ((BedMeshCalibrateCommand)Outputs[0]).AdaptiveMargin.Should().Be(5m);
    }

    public class When_processing_bed_mesh_calibrate_with_profile : KlipperAwareStreamer_Tests
    {
        private List<GenericGCodeStatement> Outputs = null!;

        public When_processing_bed_mesh_calibrate_with_profile()
        {
            var input = new[] { new BaseKlipperCommand("BED_MESH_CALIBRATE PROFILE=my_mesh") };
            Outputs = Subject.Process(input).ToList();
        }

        [Test]
        public void It_should_return_BedMeshCalibrateCommand()
            => Outputs[0].Should().BeOfType<BedMeshCalibrateCommand>();

        [Test]
        public void It_should_preserve_PROFILE_parameter()
            => ((BedMeshCalibrateCommand)Outputs[0]).Profile.Should().Be("my_mesh");
    }

    public class When_processing_bed_mesh_calibrate_case_insensitive : KlipperAwareStreamer_Tests
    {
        private List<GenericGCodeStatement> Outputs = null!;

        public When_processing_bed_mesh_calibrate_case_insensitive()
        {
            var input = new[] { new BaseKlipperCommand("bed_mesh_calibrate ADAPTIVE=1") };
            Outputs = Subject.Process(input).ToList();
        }

        [Test]
        public void It_should_recognize_lowercase_command()
            => Outputs[0].Should().BeOfType<BedMeshCalibrateCommand>();

        [Test]
        public void It_should_preserve_parameter()
            => ((BedMeshCalibrateCommand)Outputs[0]).Adaptive.Should().Be(1);
    }

    #endregion

    #region EXCLUDE_OBJECT_START Tests

    public class When_processing_exclude_object_start_command : KlipperAwareStreamer_Tests
    {
        private List<GenericGCodeStatement> Outputs = null!;

        public When_processing_exclude_object_start_command()
        {
            var input = new[] { new BaseKlipperCommand("EXCLUDE_OBJECT_START NAME=object_0") };
            Outputs = Subject.Process(input).ToList();
        }

        [Test]
        public void It_should_return_one_command()
            => Outputs.Should().HaveCount(1);

        [Test]
        public void It_should_return_ExcludeObjectStartCommand()
            => Outputs[0].Should().BeOfType<ExcludeObjectStartCommand>();

        [Test]
        public void It_should_preserve_NAME_parameter()
            => ((ExcludeObjectStartCommand)Outputs[0]).Name.Should().Be("object_0");

        [Test]
        public void It_should_preserve_original_statement()
            => Outputs[0].OriginalStatement.Should().Be("EXCLUDE_OBJECT_START NAME=object_0");
    }

    public class When_processing_exclude_object_start_with_long_name : KlipperAwareStreamer_Tests
    {
        private List<GenericGCodeStatement> Outputs = null!;

        public When_processing_exclude_object_start_with_long_name()
        {
            var input = new[] { new BaseKlipperCommand("EXCLUDE_OBJECT_START NAME=1_100x_10900_0244_rev_plma2_carthold2_clamping_shim_converted_stl_id_0_copy_0") };
            Outputs = Subject.Process(input).ToList();
        }

        [Test]
        public void It_should_return_ExcludeObjectStartCommand()
            => Outputs[0].Should().BeOfType<ExcludeObjectStartCommand>();

        [Test]
        public void It_should_preserve_long_object_name()
            => ((ExcludeObjectStartCommand)Outputs[0]).Name.Should().Be("1_100x_10900_0244_rev_plma2_carthold2_clamping_shim_converted_stl_id_0_copy_0");
    }

    public class When_processing_exclude_object_start_with_comment : KlipperAwareStreamer_Tests
    {
        private List<GenericGCodeStatement> Outputs = null!;

        public When_processing_exclude_object_start_with_comment()
        {
            var input = new[] { new BaseKlipperCommand("EXCLUDE_OBJECT_START NAME=object_0 ; start object 0") };
            Outputs = Subject.Process(input).ToList();
        }

        [Test]
        public void It_should_return_ExcludeObjectStartCommand()
            => Outputs[0].Should().BeOfType<ExcludeObjectStartCommand>();

        [Test]
        public void It_should_preserve_original_statement_with_comment()
            => Outputs[0].OriginalStatement.Should().Contain("; start object 0");
    }

    public class When_processing_exclude_object_start_case_insensitive : KlipperAwareStreamer_Tests
    {
        private List<GenericGCodeStatement> Outputs = null!;

        public When_processing_exclude_object_start_case_insensitive()
        {
            var input = new[] { new BaseKlipperCommand("exclude_object_start NAME=object_0") };
            Outputs = Subject.Process(input).ToList();
        }

        [Test]
        public void It_should_recognize_lowercase_command()
            => Outputs[0].Should().BeOfType<ExcludeObjectStartCommand>();
    }

    #endregion

    #region EXCLUDE_OBJECT_END Tests

    public class When_processing_exclude_object_end_command : KlipperAwareStreamer_Tests
    {
        private List<GenericGCodeStatement> Outputs = null!;

        public When_processing_exclude_object_end_command()
        {
            var input = new[] { new BaseKlipperCommand("EXCLUDE_OBJECT_END NAME=object_0") };
            Outputs = Subject.Process(input).ToList();
        }

        [Test]
        public void It_should_return_one_command()
            => Outputs.Should().HaveCount(1);

        [Test]
        public void It_should_return_ExcludeObjectEndCommand()
            => Outputs[0].Should().BeOfType<ExcludeObjectEndCommand>();

        [Test]
        public void It_should_preserve_NAME_parameter()
            => ((ExcludeObjectEndCommand)Outputs[0]).Name.Should().Be("object_0");

        [Test]
        public void It_should_preserve_original_statement()
            => Outputs[0].OriginalStatement.Should().Be("EXCLUDE_OBJECT_END NAME=object_0");
    }

    public class When_processing_exclude_object_end_with_long_name : KlipperAwareStreamer_Tests
    {
        private List<GenericGCodeStatement> Outputs = null!;

        public When_processing_exclude_object_end_with_long_name()
        {
            var input = new[] { new BaseKlipperCommand("EXCLUDE_OBJECT_END NAME=object_id_0_copy_0") };
            Outputs = Subject.Process(input).ToList();
        }

        [Test]
        public void It_should_return_ExcludeObjectEndCommand()
            => Outputs[0].Should().BeOfType<ExcludeObjectEndCommand>();

        [Test]
        public void It_should_preserve_object_name()
            => ((ExcludeObjectEndCommand)Outputs[0]).Name.Should().Be("object_id_0_copy_0");
    }

    public class When_processing_exclude_object_end_case_insensitive : KlipperAwareStreamer_Tests
    {
        private List<GenericGCodeStatement> Outputs = null!;

        public When_processing_exclude_object_end_case_insensitive()
        {
            var input = new[] { new BaseKlipperCommand("exclude_object_end NAME=object_0") };
            Outputs = Subject.Process(input).ToList();
        }

        [Test]
        public void It_should_recognize_lowercase_command()
            => Outputs[0].Should().BeOfType<ExcludeObjectEndCommand>();
    }

    #endregion

    #region EXCLUDE_OBJECT_DEFINE Tests

    public class When_processing_exclude_object_define_with_name_only : KlipperAwareStreamer_Tests
    {
        private List<GenericGCodeStatement> Outputs = null!;

        public When_processing_exclude_object_define_with_name_only()
        {
            var input = new[] { new BaseKlipperCommand("EXCLUDE_OBJECT_DEFINE NAME=object_0") };
            Outputs = Subject.Process(input).ToList();
        }

        [Test]
        public void It_should_return_one_command()
            => Outputs.Should().HaveCount(1);

        [Test]
        public void It_should_return_ExcludeObjectDefineCommand()
            => Outputs[0].Should().BeOfType<ExcludeObjectDefineCommand>();

        [Test]
        public void It_should_preserve_NAME_parameter()
            => ((ExcludeObjectDefineCommand)Outputs[0]).Name.Should().Be("object_0");

        [Test]
        public void It_should_have_null_center()
            => ((ExcludeObjectDefineCommand)Outputs[0]).Center.Should().BeNull();

        [Test]
        public void It_should_have_null_polygon()
            => ((ExcludeObjectDefineCommand)Outputs[0]).Polygon.Should().BeNull();
    }

    public class When_processing_exclude_object_define_with_center : KlipperAwareStreamer_Tests
    {
        private List<GenericGCodeStatement> Outputs = null!;

        public When_processing_exclude_object_define_with_center()
        {
            var input = new[] { new BaseKlipperCommand("EXCLUDE_OBJECT_DEFINE NAME=object_0 CENTER=125.0,119.0") };
            Outputs = Subject.Process(input).ToList();
        }

        [Test]
        public void It_should_return_ExcludeObjectDefineCommand()
            => Outputs[0].Should().BeOfType<ExcludeObjectDefineCommand>();

        [Test]
        public void It_should_preserve_NAME_parameter()
            => ((ExcludeObjectDefineCommand)Outputs[0]).Name.Should().Be("object_0");

        [Test]
        public void It_should_preserve_CENTER_parameter()
            => ((ExcludeObjectDefineCommand)Outputs[0]).Center.Should().Be("125.0,119.0");
    }

    public class When_processing_exclude_object_define_with_polygon : KlipperAwareStreamer_Tests
    {
        private List<GenericGCodeStatement> Outputs = null!;

        public When_processing_exclude_object_define_with_polygon()
        {
            var input = new[] { new BaseKlipperCommand("EXCLUDE_OBJECT_DEFINE NAME=object_0 POLYGON=[[118.88,117.08],[131.12,120.93]]") };
            Outputs = Subject.Process(input).ToList();
        }

        [Test]
        public void It_should_return_ExcludeObjectDefineCommand()
            => Outputs[0].Should().BeOfType<ExcludeObjectDefineCommand>();

        [Test]
        public void It_should_preserve_POLYGON_parameter()
            => ((ExcludeObjectDefineCommand)Outputs[0]).Polygon.Should().Be("[[118.88,117.08],[131.12,120.93]]");
    }

    public class When_processing_exclude_object_define_with_all_parameters : KlipperAwareStreamer_Tests
    {
        private List<GenericGCodeStatement> Outputs = null!;

        public When_processing_exclude_object_define_with_all_parameters()
        {
            var input = new[] { new BaseKlipperCommand("EXCLUDE_OBJECT_DEFINE NAME=object_0 CENTER=125.0,119.0 POLYGON=[[118.88,117.08],[131.12,120.93]]") };
            Outputs = Subject.Process(input).ToList();
        }

        [Test]
        public void It_should_return_ExcludeObjectDefineCommand()
            => Outputs[0].Should().BeOfType<ExcludeObjectDefineCommand>();

        [Test]
        public void It_should_preserve_NAME_parameter()
            => ((ExcludeObjectDefineCommand)Outputs[0]).Name.Should().Be("object_0");

        [Test]
        public void It_should_preserve_CENTER_parameter()
            => ((ExcludeObjectDefineCommand)Outputs[0]).Center.Should().Be("125.0,119.0");

        [Test]
        public void It_should_preserve_POLYGON_parameter()
            => ((ExcludeObjectDefineCommand)Outputs[0]).Polygon.Should().Be("[[118.88,117.08],[131.12,120.93]]");
    }

    public class When_processing_exclude_object_define_case_insensitive : KlipperAwareStreamer_Tests
    {
        private List<GenericGCodeStatement> Outputs = null!;

        public When_processing_exclude_object_define_case_insensitive()
        {
            var input = new[] { new BaseKlipperCommand("exclude_object_define NAME=object_0 CENTER=100,100") };
            Outputs = Subject.Process(input).ToList();
        }

        [Test]
        public void It_should_recognize_lowercase_command()
            => Outputs[0].Should().BeOfType<ExcludeObjectDefineCommand>();

        [Test]
        public void It_should_preserve_parameters()
        {
            var cmd = (ExcludeObjectDefineCommand)Outputs[0];
            cmd.Name.Should().Be("object_0");
            cmd.Center.Should().Be("100,100");
        }
    }

    #endregion

    #region EXCLUDE_OBJECT Tests

    public class When_processing_exclude_object_with_no_parameters : KlipperAwareStreamer_Tests
    {
        private List<GenericGCodeStatement> Outputs = null!;

        public When_processing_exclude_object_with_no_parameters()
        {
            var input = new[] { new BaseKlipperCommand("EXCLUDE_OBJECT") };
            Outputs = Subject.Process(input).ToList();
        }

        [Test]
        public void It_should_return_one_command()
            => Outputs.Should().HaveCount(1);

        [Test]
        public void It_should_return_ExcludeObjectCommand()
            => Outputs[0].Should().BeOfType<ExcludeObjectCommand>();

        [Test]
        public void It_should_have_null_name()
            => ((ExcludeObjectCommand)Outputs[0]).Name.Should().BeNull();

        [Test]
        public void It_should_have_null_reset()
            => ((ExcludeObjectCommand)Outputs[0]).Reset.Should().BeNull();

        [Test]
        public void It_should_have_null_current()
            => ((ExcludeObjectCommand)Outputs[0]).Current.Should().BeNull();
    }

    public class When_processing_exclude_object_with_name : KlipperAwareStreamer_Tests
    {
        private List<GenericGCodeStatement> Outputs = null!;

        public When_processing_exclude_object_with_name()
        {
            var input = new[] { new BaseKlipperCommand("EXCLUDE_OBJECT NAME=object_0") };
            Outputs = Subject.Process(input).ToList();
        }

        [Test]
        public void It_should_return_ExcludeObjectCommand()
            => Outputs[0].Should().BeOfType<ExcludeObjectCommand>();

        [Test]
        public void It_should_preserve_NAME_parameter()
            => ((ExcludeObjectCommand)Outputs[0]).Name.Should().Be("object_0");

        [Test]
        public void It_should_have_null_reset()
            => ((ExcludeObjectCommand)Outputs[0]).Reset.Should().BeNull();

        [Test]
        public void It_should_have_null_current()
            => ((ExcludeObjectCommand)Outputs[0]).Current.Should().BeNull();
    }

    public class When_processing_exclude_object_with_reset : KlipperAwareStreamer_Tests
    {
        private List<GenericGCodeStatement> Outputs = null!;

        public When_processing_exclude_object_with_reset()
        {
            var input = new[] { new BaseKlipperCommand("EXCLUDE_OBJECT RESET=1") };
            Outputs = Subject.Process(input).ToList();
        }

        [Test]
        public void It_should_return_ExcludeObjectCommand()
            => Outputs[0].Should().BeOfType<ExcludeObjectCommand>();

        [Test]
        public void It_should_preserve_RESET_parameter()
            => ((ExcludeObjectCommand)Outputs[0]).Reset.Should().Be(1);

        [Test]
        public void It_should_have_null_name()
            => ((ExcludeObjectCommand)Outputs[0]).Name.Should().BeNull();

        [Test]
        public void It_should_have_null_current()
            => ((ExcludeObjectCommand)Outputs[0]).Current.Should().BeNull();
    }

    public class When_processing_exclude_object_with_current : KlipperAwareStreamer_Tests
    {
        private List<GenericGCodeStatement> Outputs = null!;

        public When_processing_exclude_object_with_current()
        {
            var input = new[] { new BaseKlipperCommand("EXCLUDE_OBJECT CURRENT=1") };
            Outputs = Subject.Process(input).ToList();
        }

        [Test]
        public void It_should_return_ExcludeObjectCommand()
            => Outputs[0].Should().BeOfType<ExcludeObjectCommand>();

        [Test]
        public void It_should_preserve_CURRENT_parameter()
            => ((ExcludeObjectCommand)Outputs[0]).Current.Should().Be(1);

        [Test]
        public void It_should_have_null_name()
            => ((ExcludeObjectCommand)Outputs[0]).Name.Should().BeNull();

        [Test]
        public void It_should_have_null_reset()
            => ((ExcludeObjectCommand)Outputs[0]).Reset.Should().BeNull();
    }

    public class When_processing_exclude_object_with_name_and_reset : KlipperAwareStreamer_Tests
    {
        private List<GenericGCodeStatement> Outputs = null!;

        public When_processing_exclude_object_with_name_and_reset()
        {
            var input = new[] { new BaseKlipperCommand("EXCLUDE_OBJECT NAME=object_0 RESET=0") };
            Outputs = Subject.Process(input).ToList();
        }

        [Test]
        public void It_should_return_ExcludeObjectCommand()
            => Outputs[0].Should().BeOfType<ExcludeObjectCommand>();

        [Test]
        public void It_should_preserve_NAME_parameter()
            => ((ExcludeObjectCommand)Outputs[0]).Name.Should().Be("object_0");

        [Test]
        public void It_should_preserve_RESET_parameter()
            => ((ExcludeObjectCommand)Outputs[0]).Reset.Should().Be(0);
    }

    public class When_processing_exclude_object_with_all_parameters : KlipperAwareStreamer_Tests
    {
        private List<GenericGCodeStatement> Outputs = null!;

        public When_processing_exclude_object_with_all_parameters()
        {
            var input = new[] { new BaseKlipperCommand("EXCLUDE_OBJECT NAME=object_0 RESET=0 CURRENT=1") };
            Outputs = Subject.Process(input).ToList();
        }

        [Test]
        public void It_should_return_ExcludeObjectCommand()
            => Outputs[0].Should().BeOfType<ExcludeObjectCommand>();

        [Test]
        public void It_should_preserve_all_parameters()
        {
            var cmd = (ExcludeObjectCommand)Outputs[0];
            cmd.Name.Should().Be("object_0");
            cmd.Reset.Should().Be(0);
            cmd.Current.Should().Be(1);
        }
    }

    public class When_processing_exclude_object_case_insensitive : KlipperAwareStreamer_Tests
    {
        private List<GenericGCodeStatement> Outputs = null!;

        public When_processing_exclude_object_case_insensitive()
        {
            var input = new[] { new BaseKlipperCommand("exclude_object NAME=object_0 RESET=1") };
            Outputs = Subject.Process(input).ToList();
        }

        [Test]
        public void It_should_recognize_lowercase_command()
            => Outputs[0].Should().BeOfType<ExcludeObjectCommand>();

        [Test]
        public void It_should_preserve_parameters()
        {
            var cmd = (ExcludeObjectCommand)Outputs[0];
            cmd.Name.Should().Be("object_0");
            cmd.Reset.Should().Be(1);
        }
    }

    #endregion

    #region EXCLUDE_OBJECT Family Usage Pattern Tests

    public class When_processing_exclude_object_workflow : KlipperAwareStreamer_Tests
    {
        private GenericGCodeStatement[] Outputs = null!;

        [SetUp]
        public new void Because()
        {
            var input = new GenericGCodeStatement[]
            {
                new BaseKlipperCommand("EXCLUDE_OBJECT_DEFINE NAME=object_0 CENTER=125.0,119.0"),
                new BaseKlipperCommand("EXCLUDE_OBJECT_START NAME=object_0"),
                new StandardCommandGCode("G1 X10 Y20"),
                new StandardCommandGCode("G1 X20 Y30"),
                new BaseKlipperCommand("EXCLUDE_OBJECT_END NAME=object_0"),
                new BaseKlipperCommand("EXCLUDE_OBJECT NAME=object_0")
            };
            Outputs = Subject.Process(input).ToArray();
        }

        [Test]
        public void It_should_process_all_six_commands()
            => Outputs.Should().HaveCount(6);

        [Test]
        public void It_should_convert_define_command()
            => Outputs[0].Should().BeOfType<ExcludeObjectDefineCommand>();

        [Test]
        public void It_should_convert_start_command()
            => Outputs[1].Should().BeOfType<ExcludeObjectStartCommand>();

        [Test]
        public void It_should_pass_through_standard_gcode()
        {
            Outputs[2].Should().BeOfType<StandardCommandGCode>();
            Outputs[3].Should().BeOfType<StandardCommandGCode>();
        }

        [Test]
        public void It_should_convert_end_command()
            => Outputs[4].Should().BeOfType<ExcludeObjectEndCommand>();

        [Test]
        public void It_should_convert_exclude_command()
            => Outputs[5].Should().BeOfType<ExcludeObjectCommand>();

        [Test]
        public void It_should_preserve_object_name_throughout_workflow()
        {
            ((ExcludeObjectDefineCommand)Outputs[0]).Name.Should().Be("object_0");
            ((ExcludeObjectStartCommand)Outputs[1]).Name.Should().Be("object_0");
            ((ExcludeObjectEndCommand)Outputs[4]).Name.Should().Be("object_0");
            ((ExcludeObjectCommand)Outputs[5]).Name.Should().Be("object_0");
        }
    }

    #endregion
}
