using System.Linq;
using NUnit.Framework;
using PostProcessor.Core.GCodes;
using PostProcessor.Core.GCodes.Core;
using PostProcessor.Core.GCodes.UserInterface;
using PostProcessor.Core.Streaming;

namespace PostProcessor.Tests.Streaming;

[TestFixture]
public class UserInterfaceStreamer_Tests
{
    protected GenericGCodeStatement Input;
    protected GenericGCodeStatement? Output;

    protected UserInterfaceStreamer Subject;

    public UserInterfaceStreamer_Tests()
    {
        Subject = new();
    }

    [SetUp]
    public void Because() => Output = Subject.Process([Input]).FirstOrDefault();

    // ==================== M117 - Display Message Tests ====================
    public class When_processing_M117_with_simple_message : UserInterfaceStreamer_Tests
    {
        public When_processing_M117_with_simple_message()
        {
            Input = new ExtendedCommandGCode("M117 Printing layer 50");
        }

        [Test]
        public void It_should_output_DisplayMessageCommand()
            => Assert.That(Output, Is.InstanceOf<DisplayMessageCommand>());

        [Test]
        public void It_should_preserve_message()
            => Assert.That((Output as DisplayMessageCommand)?.Message, Is.EqualTo("Printing layer 50"));

        [Test]
        public void It_should_preserve_original_statement()
            => Assert.That((Output as DisplayMessageCommand)?.OriginalStatement, Is.EqualTo("M117 Printing layer 50"));
    }

    public class When_processing_M117_with_starting_text : UserInterfaceStreamer_Tests
    {
        public When_processing_M117_with_starting_text()
        {
            Input = new ExtendedCommandGCode("M117 Starting print...");
        }

        [Test]
        public void It_should_output_DisplayMessageCommand()
            => Assert.That(Output, Is.InstanceOf<DisplayMessageCommand>());

        [Test]
        public void It_should_preserve_message()
            => Assert.That((Output as DisplayMessageCommand)?.Message, Is.EqualTo("Starting print..."));
    }

    public class When_processing_M117_with_numbers : UserInterfaceStreamer_Tests
    {
        public When_processing_M117_with_numbers()
        {
            Input = new ExtendedCommandGCode("M117 Layer 123 of 456");
        }

        [Test]
        public void It_should_output_DisplayMessageCommand()
            => Assert.That(Output, Is.InstanceOf<DisplayMessageCommand>());

        [Test]
        public void It_should_preserve_message_with_numbers()
            => Assert.That((Output as DisplayMessageCommand)?.Message, Is.EqualTo("Layer 123 of 456"));
    }

    public class When_processing_M117_with_special_characters : UserInterfaceStreamer_Tests
    {
        public When_processing_M117_with_special_characters()
        {
            Input = new ExtendedCommandGCode("M117 Ready! #42 @100%");
        }

        [Test]
        public void It_should_output_DisplayMessageCommand()
            => Assert.That(Output, Is.InstanceOf<DisplayMessageCommand>());

        [Test]
        public void It_should_preserve_special_characters()
            => Assert.That((Output as DisplayMessageCommand)?.Message, Is.EqualTo("Ready! #42 @100%"));
    }

    public class When_processing_M117_with_trailing_comment : UserInterfaceStreamer_Tests
    {
        public When_processing_M117_with_trailing_comment()
        {
            Input = new ExtendedCommandGCode("M117 Hello World ; comment");
        }

        [Test]
        public void It_should_output_DisplayMessageCommand()
            => Assert.That(Output, Is.InstanceOf<DisplayMessageCommand>());

        [Test]
        public void It_should_exclude_comment_from_message()
            => Assert.That((Output as DisplayMessageCommand)?.Message, Is.EqualTo("Hello World"));

        [Test]
        public void It_should_not_include_semicolon_in_message()
            => Assert.That((Output as DisplayMessageCommand)?.Message, Does.Not.Contain(";"));
    }

    public class When_processing_M117_with_long_message : UserInterfaceStreamer_Tests
    {
        public When_processing_M117_with_long_message()
        {
            Input = new ExtendedCommandGCode("M117 This is a very long message that contains many characters");
        }

        [Test]
        public void It_should_output_DisplayMessageCommand()
            => Assert.That(Output, Is.InstanceOf<DisplayMessageCommand>());

        [Test]
        public void It_should_preserve_entire_long_message()
            => Assert.That((Output as DisplayMessageCommand)?.Message,
                Is.EqualTo("This is a very long message that contains many characters"));
    }

    public class When_processing_M117_with_empty_message : UserInterfaceStreamer_Tests
    {
        public When_processing_M117_with_empty_message()
        {
            Input = new ExtendedCommandGCode("M117");
        }

        [Test]
        public void It_should_output_DisplayMessageCommand()
            => Assert.That(Output, Is.InstanceOf<DisplayMessageCommand>());

        [Test]
        public void It_should_have_empty_message()
            => Assert.That((Output as DisplayMessageCommand)?.Message, Is.Empty);
    }

    public class When_processing_lowercase_m117 : UserInterfaceStreamer_Tests
    {
        public When_processing_lowercase_m117()
        {
            Input = new ExtendedCommandGCode("m117 lowercase message");
        }

        [Test]
        public void It_should_output_DisplayMessageCommand()
            => Assert.That(Output, Is.InstanceOf<DisplayMessageCommand>());

        [Test]
        public void It_should_preserve_message()
            => Assert.That((Output as DisplayMessageCommand)?.Message, Is.EqualTo("lowercase message"));
    }

    public class When_processing_M117_compact_format : UserInterfaceStreamer_Tests
    {
        public When_processing_M117_compact_format()
        {
            Input = new ExtendedCommandGCode("M117 Message");
        }

        [Test]
        public void It_should_output_DisplayMessageCommand()
            => Assert.That(Output, Is.InstanceOf<DisplayMessageCommand>());

        [Test]
        public void It_should_preserve_message_text()
            => Assert.That((Output as DisplayMessageCommand)?.Message, Is.EqualTo("Message"));
    }

    public class When_processing_M117_with_multiple_spaces : UserInterfaceStreamer_Tests
    {
        public When_processing_M117_with_multiple_spaces()
        {
            Input = new ExtendedCommandGCode("M117    Leading   Internal    Spaces");
        }

        [Test]
        public void It_should_output_DisplayMessageCommand()
            => Assert.That(Output, Is.InstanceOf<DisplayMessageCommand>());

        [Test]
        public void It_should_preserve_internal_spaces_but_trim_leading()
            => Assert.That((Output as DisplayMessageCommand)?.Message, Is.EqualTo("Leading   Internal    Spaces"));
    }

    // ==================== Non-M117 M-codes pass through ====================
    public class When_processing_M104_temperature_command : UserInterfaceStreamer_Tests
    {
        public When_processing_M104_temperature_command()
        {
            Input = new ExtendedCommandGCode("M104 S200");
        }

        [Test]
        public void It_should_pass_through_unchanged()
            => Assert.That(Output, Is.InstanceOf<ExtendedCommandGCode>());

        [Test]
        public void It_should_not_transform_to_DisplayMessageCommand()
            => Assert.That(Output, Is.Not.InstanceOf<DisplayMessageCommand>());

        [Test]
        public void It_should_preserve_command_number()
            => Assert.That((Output as ExtendedCommandGCode)?.CommandNumber, Is.EqualTo(104));

        [Test]
        public void It_should_preserve_original_statement()
            => Assert.That((Output as ExtendedCommandGCode)?.OriginalStatement, Is.EqualTo("M104 S200"));
    }

    public class When_processing_M109_hotend_wait : UserInterfaceStreamer_Tests
    {
        public When_processing_M109_hotend_wait()
        {
            Input = new ExtendedCommandGCode("M109 S210");
        }

        [Test]
        public void It_should_pass_through_unchanged()
            => Assert.That(Output, Is.InstanceOf<ExtendedCommandGCode>());

        [Test]
        public void It_should_not_transform_to_DisplayMessageCommand()
            => Assert.That(Output, Is.Not.InstanceOf<DisplayMessageCommand>());

        [Test]
        public void It_should_preserve_command_number()
            => Assert.That((Output as ExtendedCommandGCode)?.CommandNumber, Is.EqualTo(109));
    }

    public class When_processing_M106_fan_speed : UserInterfaceStreamer_Tests
    {
        public When_processing_M106_fan_speed()
        {
            Input = new ExtendedCommandGCode("M106 S255");
        }

        [Test]
        public void It_should_pass_through_unchanged()
            => Assert.That(Output, Is.InstanceOf<ExtendedCommandGCode>());

        [Test]
        public void It_should_not_transform_to_DisplayMessageCommand()
            => Assert.That(Output, Is.Not.InstanceOf<DisplayMessageCommand>());
    }

    public class When_processing_M107_fan_off : UserInterfaceStreamer_Tests
    {
        public When_processing_M107_fan_off()
        {
            Input = new ExtendedCommandGCode("M107");
        }

        [Test]
        public void It_should_pass_through_unchanged()
            => Assert.That(Output, Is.InstanceOf<ExtendedCommandGCode>());

        [Test]
        public void It_should_not_transform_to_DisplayMessageCommand()
            => Assert.That(Output, Is.Not.InstanceOf<DisplayMessageCommand>());
    }

    public class When_processing_M140_bed_temperature : UserInterfaceStreamer_Tests
    {
        public When_processing_M140_bed_temperature()
        {
            Input = new ExtendedCommandGCode("M140 S60");
        }

        [Test]
        public void It_should_pass_through_unchanged()
            => Assert.That(Output, Is.InstanceOf<ExtendedCommandGCode>());

        [Test]
        public void It_should_not_transform_to_DisplayMessageCommand()
            => Assert.That(Output, Is.Not.InstanceOf<DisplayMessageCommand>());
    }

    // ==================== Other command types pass through ====================
    public class When_processing_G0_rapid_move : UserInterfaceStreamer_Tests
    {
        public When_processing_G0_rapid_move()
        {
            Input = new StandardCommandGCode("G0 X10 Y20");
        }

        [Test]
        public void It_should_pass_through_unchanged()
            => Assert.That(Output, Is.InstanceOf<StandardCommandGCode>());

        [Test]
        public void It_should_not_transform_to_DisplayMessageCommand()
            => Assert.That(Output, Is.Not.InstanceOf<DisplayMessageCommand>());
    }

    public class When_processing_G1_linear_move : UserInterfaceStreamer_Tests
    {
        public When_processing_G1_linear_move()
        {
            Input = new StandardCommandGCode("G1 X10 Y20 F1000");
        }

        [Test]
        public void It_should_pass_through_unchanged()
            => Assert.That(Output, Is.InstanceOf<StandardCommandGCode>());

        [Test]
        public void It_should_not_transform_to_DisplayMessageCommand()
            => Assert.That(Output, Is.Not.InstanceOf<DisplayMessageCommand>());
    }

    public class When_processing_comment : UserInterfaceStreamer_Tests
    {
        public When_processing_comment()
        {
            Input = new GCodeComment("; This is a comment");
        }

        [Test]
        public void It_should_pass_through_unchanged()
            => Assert.That(Output, Is.InstanceOf<GCodeComment>());

        [Test]
        public void It_should_not_transform_to_DisplayMessageCommand()
            => Assert.That(Output, Is.Not.InstanceOf<DisplayMessageCommand>());
    }

    public class When_processing_blank_line : UserInterfaceStreamer_Tests
    {
        public When_processing_blank_line()
        {
            Input = new GCodeBlankLine();
        }

        [Test]
        public void It_should_pass_through_unchanged()
            => Assert.That(Output, Is.InstanceOf<GCodeBlankLine>());

        [Test]
        public void It_should_not_transform_to_DisplayMessageCommand()
            => Assert.That(Output, Is.Not.InstanceOf<DisplayMessageCommand>());
    }

    // ==================== M73 - Set Print Progress Tests ====================
    public class When_processing_M73_with_P_only : UserInterfaceStreamer_Tests
    {
        public When_processing_M73_with_P_only()
        {
            Input = new ExtendedCommandGCode("M73 P50");
        }

        [Test]
        public void It_should_output_SetPrintProgressCommand()
            => Assert.That(Output, Is.InstanceOf<SetPrintProgressCommand>());

        [Test]
        public void It_should_preserve_P_percentage()
            => Assert.That((Output as SetPrintProgressCommand)?.P, Is.EqualTo(50));

        [Test]
        public void It_should_preserve_original_statement()
            => Assert.That((Output as SetPrintProgressCommand)?.OriginalStatement, Is.EqualTo("M73 P50"));
    }

    public class When_processing_M73_with_P_and_R : UserInterfaceStreamer_Tests
    {
        public When_processing_M73_with_P_and_R()
        {
            Input = new ExtendedCommandGCode("M73 P45 R25");
        }

        [Test]
        public void It_should_output_SetPrintProgressCommand()
            => Assert.That(Output, Is.InstanceOf<SetPrintProgressCommand>());

        [Test]
        public void It_should_preserve_P_percentage()
            => Assert.That((Output as SetPrintProgressCommand)?.P, Is.EqualTo(45));

        [Test]
        public void It_should_preserve_R_time_remaining()
            => Assert.That((Output as SetPrintProgressCommand)?.R, Is.EqualTo(25));

        [Test]
        public void It_should_have_null_Q_parameter()
            => Assert.That((Output as SetPrintProgressCommand)?.Q, Is.Null);

        [Test]
        public void It_should_have_null_S_parameter()
            => Assert.That((Output as SetPrintProgressCommand)?.S, Is.Null);
    }

    public class When_processing_M73_with_all_parameters : UserInterfaceStreamer_Tests
    {
        public When_processing_M73_with_all_parameters()
        {
            Input = new ExtendedCommandGCode("M73 P50 R20 Q15 S10");
        }

        [Test]
        public void It_should_output_SetPrintProgressCommand()
            => Assert.That(Output, Is.InstanceOf<SetPrintProgressCommand>());

        [Test]
        public void It_should_preserve_all_parameters()
        {
            var cmd = Output as SetPrintProgressCommand;
            Assert.That(cmd?.P, Is.EqualTo(50));
            Assert.That(cmd?.R, Is.EqualTo(20));
            Assert.That(cmd?.Q, Is.EqualTo(15));
            Assert.That(cmd?.S, Is.EqualTo(10));
        }
    }

    public class When_processing_M73_compact_format : UserInterfaceStreamer_Tests
    {
        public When_processing_M73_compact_format()
        {
            Input = new ExtendedCommandGCode("M73P80R15Q10S5");
        }

        [Test]
        public void It_should_output_SetPrintProgressCommand()
            => Assert.That(Output, Is.InstanceOf<SetPrintProgressCommand>());

        [Test]
        public void It_should_parse_all_parameters_in_compact_format()
        {
            var cmd = Output as SetPrintProgressCommand;
            Assert.That(cmd?.P, Is.EqualTo(80));
            Assert.That(cmd?.R, Is.EqualTo(15));
            Assert.That(cmd?.Q, Is.EqualTo(10));
            Assert.That(cmd?.S, Is.EqualTo(5));
        }
    }

    public class When_processing_M73_with_trailing_comment : UserInterfaceStreamer_Tests
    {
        public When_processing_M73_with_trailing_comment()
        {
            Input = new ExtendedCommandGCode("M73 P60 R30 ; progress update");
        }

        [Test]
        public void It_should_output_SetPrintProgressCommand()
            => Assert.That(Output, Is.InstanceOf<SetPrintProgressCommand>());

        [Test]
        public void It_should_parse_parameters_before_comment()
        {
            var cmd = Output as SetPrintProgressCommand;
            Assert.That(cmd?.P, Is.EqualTo(60));
            Assert.That(cmd?.R, Is.EqualTo(30));
        }
    }

    public class When_processing_lowercase_m73 : UserInterfaceStreamer_Tests
    {
        public When_processing_lowercase_m73()
        {
            Input = new ExtendedCommandGCode("m73 p70 r20");
        }

        [Test]
        public void It_should_output_SetPrintProgressCommand()
            => Assert.That(Output, Is.InstanceOf<SetPrintProgressCommand>());

        [Test]
        public void It_should_parse_lowercase_command()
        {
            var cmd = Output as SetPrintProgressCommand;
            Assert.That(cmd?.P, Is.EqualTo(70));
            Assert.That(cmd?.R, Is.EqualTo(20));
        }
    }

    public class When_processing_M73_human_readable_format : UserInterfaceStreamer_Tests
    {
        public When_processing_M73_human_readable_format()
        {
            Input = new ExtendedCommandGCode("M73 P45 R25");
        }

        [Test]
        public void It_should_have_ui_prefix_in_human_readable()
            => Assert.That((Output as SetPrintProgressCommand)?.ToHumanReadableString(), Does.StartWith("(ui)"));

        [Test]
        public void It_should_have_proper_formatting()
            => Assert.That((Output as SetPrintProgressCommand)?.ToHumanReadableString(),
                Is.EqualTo("(ui) Print Progress: 45% [R=25min]"));
    }

    // ==================== Human-readable string format tests ====================
    public class When_processing_M117_and_checking_human_readable_format : UserInterfaceStreamer_Tests
    {
        public When_processing_M117_and_checking_human_readable_format()
        {
            Input = new ExtendedCommandGCode("M117 Test Message");
        }

        [Test]
        public void It_should_have_ui_prefix_in_human_readable()
            => Assert.That((Output as DisplayMessageCommand)?.ToHumanReadableString(), Does.StartWith("(ui)"));

        [Test]
        public void It_should_have_proper_formatting()
            => Assert.That((Output as DisplayMessageCommand)?.ToHumanReadableString(),
                Is.EqualTo("(ui) Display Message: \"Test Message\""));
    }

    // ==================== Edge cases ====================
    public class When_processing_M117_with_only_numbers : UserInterfaceStreamer_Tests
    {
        public When_processing_M117_with_only_numbers()
        {
            Input = new ExtendedCommandGCode("M117 123456");
        }

        [Test]
        public void It_should_output_DisplayMessageCommand()
            => Assert.That(Output, Is.InstanceOf<DisplayMessageCommand>());

        [Test]
        public void It_should_preserve_numeric_message()
            => Assert.That((Output as DisplayMessageCommand)?.Message, Is.EqualTo("123456"));
    }

    public class When_processing_M117_with_symbols_only : UserInterfaceStreamer_Tests
    {
        public When_processing_M117_with_symbols_only()
        {
            Input = new ExtendedCommandGCode("M117 !@#$%^&*");
        }

        [Test]
        public void It_should_output_DisplayMessageCommand()
            => Assert.That(Output, Is.InstanceOf<DisplayMessageCommand>());

        [Test]
        public void It_should_preserve_symbol_message()
            => Assert.That((Output as DisplayMessageCommand)?.Message, Is.EqualTo("!@#$%^&*"));
    }

    public class When_processing_multiple_M117_commands_in_sequence : UserInterfaceStreamer_Tests
    {
        [Test]
        public void It_should_transform_each_M117_independently()
        {
            var inputs = new GenericGCodeStatement[]
            {
                new ExtendedCommandGCode("M117 First"),
                new ExtendedCommandGCode("M117 Second"),
                new ExtendedCommandGCode("M117 Third")
            };

            var outputs = Subject.Process(inputs).ToList();

            Assert.That(outputs, Has.Count.EqualTo(3));
            Assert.That(outputs[0], Is.InstanceOf<DisplayMessageCommand>());
            Assert.That(outputs[1], Is.InstanceOf<DisplayMessageCommand>());
            Assert.That(outputs[2], Is.InstanceOf<DisplayMessageCommand>());

            Assert.That((outputs[0] as DisplayMessageCommand)?.Message, Is.EqualTo("First"));
            Assert.That((outputs[1] as DisplayMessageCommand)?.Message, Is.EqualTo("Second"));
            Assert.That((outputs[2] as DisplayMessageCommand)?.Message, Is.EqualTo("Third"));
        }
    }

    public class When_processing_mixed_commands_including_M117 : UserInterfaceStreamer_Tests
    {
        [Test]
        public void It_should_transform_only_M117_commands()
        {
            var inputs = new GenericGCodeStatement[]
            {
                new ExtendedCommandGCode("M104 S200"),
                new ExtendedCommandGCode("M117 Status"),
                new StandardCommandGCode("G0 X10"),
                new ExtendedCommandGCode("M106 S255"),
                new ExtendedCommandGCode("M117 Done")
            };

            var outputs = Subject.Process(inputs).ToList();

            Assert.That(outputs, Has.Count.EqualTo(5));
            Assert.That(outputs[0], Is.InstanceOf<ExtendedCommandGCode>().And.Not.InstanceOf<DisplayMessageCommand>());
            Assert.That(outputs[1], Is.InstanceOf<DisplayMessageCommand>());
            Assert.That(outputs[2], Is.InstanceOf<StandardCommandGCode>());
            Assert.That(outputs[3], Is.InstanceOf<ExtendedCommandGCode>().And.Not.InstanceOf<DisplayMessageCommand>());
            Assert.That(outputs[4], Is.InstanceOf<DisplayMessageCommand>());
        }
    }
}
