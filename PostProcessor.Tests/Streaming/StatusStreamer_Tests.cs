using System.Linq;
using NUnit.Framework;
using PostProcessor.Core.GCodes;
using PostProcessor.Core.GCodes.Core;
using PostProcessor.Core.GCodes.Status;
using PostProcessor.Core.Streaming;

namespace PostProcessor.Tests.Streaming;

[TestFixture]
public class StatusStreamer_Tests
{
    protected GenericGCodeStatement Input = null!;
    protected GenericGCodeStatement? Output;

    protected StatusStreamer Subject;

    public StatusStreamer_Tests()
    {
        Subject = new();
    }

    [SetUp]
    public void Because() => Output = Subject.Process([Input]).FirstOrDefault();

    public class When_processing_M114_command : StatusStreamer_Tests
    {
        public When_processing_M114_command()
        {
            Input = new ExtendedCommandGCode("M114");
        }

        [Test]
        public void It_should_return_a_statement()
            => Assert.That(Output, Is.Not.Null);

        [Test]
        public void It_should_produce_get_position_command()
            => Assert.That(Output, Is.InstanceOf<GetPositionCommand>());

        [Test]
        public void It_should_preserve_command_number()
            => Assert.That((Output as GetPositionCommand)?.CommandNumber, Is.EqualTo(114));

        [Test]
        public void It_should_have_correct_human_readable_string()
            => Assert.That(Output?.ToHumanReadableString(), Is.EqualTo("Get Position"));
    }

    public class When_processing_M114_with_comment : StatusStreamer_Tests
    {
        public When_processing_M114_with_comment()
        {
            Input = new ExtendedCommandGCode("M114 ; get current position");
        }

        [Test]
        public void It_should_produce_get_position_command()
            => Assert.That(Output, Is.InstanceOf<GetPositionCommand>());

        [Test]
        public void It_should_preserve_original_statement()
            => Assert.That((Output as GetPositionCommand)?.OriginalStatement, Is.EqualTo("M114 ; get current position"));
    }

    public class When_processing_M115_command : StatusStreamer_Tests
    {
        public When_processing_M115_command()
        {
            Input = new ExtendedCommandGCode("M115");
        }

        [Test]
        public void It_should_return_a_statement()
            => Assert.That(Output, Is.Not.Null);

        [Test]
        public void It_should_produce_get_firmware_info_command()
            => Assert.That(Output, Is.InstanceOf<GetFirmwareInfoCommand>());

        [Test]
        public void It_should_preserve_command_number()
            => Assert.That((Output as GetFirmwareInfoCommand)?.CommandNumber, Is.EqualTo(115));

        [Test]
        public void It_should_have_correct_human_readable_string()
            => Assert.That(Output?.ToHumanReadableString(), Is.EqualTo("Get Firmware Info"));
    }

    public class When_processing_M115_with_comment : StatusStreamer_Tests
    {
        public When_processing_M115_with_comment()
        {
            Input = new ExtendedCommandGCode("M115 ; check firmware version");
        }

        [Test]
        public void It_should_produce_get_firmware_info_command()
            => Assert.That(Output, Is.InstanceOf<GetFirmwareInfoCommand>());

        [Test]
        public void It_should_preserve_original_statement()
            => Assert.That((Output as GetFirmwareInfoCommand)?.OriginalStatement, Is.EqualTo("M115 ; check firmware version"));
    }

    public class When_processing_M119_command : StatusStreamer_Tests
    {
        public When_processing_M119_command()
        {
            Input = new ExtendedCommandGCode("M119");
        }

        [Test]
        public void It_should_return_a_statement()
            => Assert.That(Output, Is.Not.Null);

        [Test]
        public void It_should_produce_get_endstop_status_command()
            => Assert.That(Output, Is.InstanceOf<GetEndstopStatusCommand>());

        [Test]
        public void It_should_preserve_command_number()
            => Assert.That((Output as GetEndstopStatusCommand)?.CommandNumber, Is.EqualTo(119));

        [Test]
        public void It_should_have_correct_human_readable_string()
            => Assert.That(Output?.ToHumanReadableString(), Is.EqualTo("Get Endstop Status"));
    }

    public class When_processing_M119_with_comment : StatusStreamer_Tests
    {
        public When_processing_M119_with_comment()
        {
            Input = new ExtendedCommandGCode("M119 ; check endstop states");
        }

        [Test]
        public void It_should_produce_get_endstop_status_command()
            => Assert.That(Output, Is.InstanceOf<GetEndstopStatusCommand>());

        [Test]
        public void It_should_preserve_original_statement()
            => Assert.That((Output as GetEndstopStatusCommand)?.OriginalStatement, Is.EqualTo("M119 ; check endstop states"));
    }

    public class When_processing_non_status_command : StatusStreamer_Tests
    {
        public When_processing_non_status_command()
        {
            Input = new ExtendedCommandGCode("M104 S200");
        }

        [Test]
        public void It_should_pass_through_unchanged()
            => Assert.That(Output, Is.InstanceOf<ExtendedCommandGCode>());

        [Test]
        public void It_should_not_transform_to_status_command()
        {
            Assert.That(Output, Is.Not.InstanceOf<GetPositionCommand>());
            Assert.That(Output, Is.Not.InstanceOf<GetFirmwareInfoCommand>());
            Assert.That(Output, Is.Not.InstanceOf<GetEndstopStatusCommand>());
        }

        [Test]
        public void It_should_preserve_command_number()
            => Assert.That((Output as ExtendedCommandGCode)?.CommandNumber, Is.EqualTo(104));
    }

    public class When_processing_another_non_status_command : StatusStreamer_Tests
    {
        public When_processing_another_non_status_command()
        {
            Input = new ExtendedCommandGCode("M106 S255");
        }

        [Test]
        public void It_should_pass_through_unchanged()
            => Assert.That(Output, Is.InstanceOf<ExtendedCommandGCode>());

        [Test]
        public void It_should_preserve_command_number()
            => Assert.That((Output as ExtendedCommandGCode)?.CommandNumber, Is.EqualTo(106));

        [Test]
        public void It_should_not_transform_to_status_command()
            => Assert.That(Output, Is.Not.InstanceOf<GetPositionCommand>());
    }

    public class When_processing_multiple_status_commands : StatusStreamer_Tests
    {
        private GenericGCodeStatement[] Outputs = null!;

        [SetUp]
        public new void Because()
        {
            var input = new GenericGCodeStatement[]
            {
                new ExtendedCommandGCode("M114"),
                new ExtendedCommandGCode("M115"),
                new ExtendedCommandGCode("M119")
            };
            Outputs = Subject.Process(input).ToArray();
        }

        [Test]
        public void It_should_process_all_commands()
            => Assert.That(Outputs, Has.Length.EqualTo(3));

        [Test]
        public void It_should_convert_first_to_get_position_command()
            => Assert.That(Outputs[0], Is.InstanceOf<GetPositionCommand>());

        [Test]
        public void It_should_convert_second_to_get_firmware_info_command()
            => Assert.That(Outputs[1], Is.InstanceOf<GetFirmwareInfoCommand>());

        [Test]
        public void It_should_convert_third_to_get_endstop_status_command()
            => Assert.That(Outputs[2], Is.InstanceOf<GetEndstopStatusCommand>());
    }

    public class When_processing_mixed_status_and_non_status_commands : StatusStreamer_Tests
    {
        private GenericGCodeStatement[] Outputs = null!;

        [SetUp]
        public new void Because()
        {
            var input = new GenericGCodeStatement[]
            {
                new ExtendedCommandGCode("M114"),
                new ExtendedCommandGCode("M104 S200"),
                new ExtendedCommandGCode("M115"),
                new ExtendedCommandGCode("M106 S255"),
                new ExtendedCommandGCode("M119")
            };
            Outputs = Subject.Process(input).ToArray();
        }

        [Test]
        public void It_should_process_all_commands()
            => Assert.That(Outputs, Has.Length.EqualTo(5));

        [Test]
        public void It_should_convert_status_commands_and_pass_through_others()
        {
            Assert.That(Outputs[0], Is.InstanceOf<GetPositionCommand>());
            Assert.That(Outputs[1], Is.InstanceOf<ExtendedCommandGCode>());
            Assert.That(Outputs[1], Is.Not.InstanceOf<GetPositionCommand>());
            Assert.That(Outputs[2], Is.InstanceOf<GetFirmwareInfoCommand>());
            Assert.That(Outputs[3], Is.InstanceOf<ExtendedCommandGCode>());
            Assert.That(Outputs[3], Is.Not.InstanceOf<GetFirmwareInfoCommand>());
            Assert.That(Outputs[4], Is.InstanceOf<GetEndstopStatusCommand>());
        }
    }
}
