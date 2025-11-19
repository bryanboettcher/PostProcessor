using System.Linq;
using NUnit.Framework;
using PostProcessor.Core.GCodes;
using PostProcessor.Core.GCodes.Core;
using PostProcessor.Core.GCodes.PrintControl;
using PostProcessor.Core.Streaming;

namespace PostProcessor.Tests.Streaming;

[TestFixture]
public class PrintControlStreamer_Tests
{
    protected GenericGCodeStatement Input;
    protected GenericGCodeStatement? Output;

    protected PrintControlStreamer Subject;

    public PrintControlStreamer_Tests()
    {
        Subject = new();
    }

    [SetUp]
    public void Because() => Output = Subject.Process([Input]).FirstOrDefault();

    // ==================== M486 with T parameter (total objects) ====================
    public class When_processing_M486_with_total_5 : PrintControlStreamer_Tests
    {
        public When_processing_M486_with_total_5()
        {
            Input = new ExtendedCommandGCode("M486 T5");
        }

        [Test]
        public void It_should_output_CancelObjectCommand()
            => Assert.That(Output, Is.InstanceOf<CancelObjectCommand>());

        [Test]
        public void It_should_preserve_T_parameter()
            => Assert.That((Output as CancelObjectCommand)?.T, Is.EqualTo(5));

        [Test]
        public void It_should_not_have_S_parameter()
            => Assert.That((Output as CancelObjectCommand)?.S, Is.Null);
    }

    public class When_processing_M486_with_total_1 : PrintControlStreamer_Tests
    {
        public When_processing_M486_with_total_1()
        {
            Input = new ExtendedCommandGCode("M486 T1");
        }

        [Test]
        public void It_should_output_CancelObjectCommand()
            => Assert.That(Output, Is.InstanceOf<CancelObjectCommand>());

        [Test]
        public void It_should_preserve_T_parameter()
            => Assert.That((Output as CancelObjectCommand)?.T, Is.EqualTo(1));
    }

    public class When_processing_M486_with_total_10 : PrintControlStreamer_Tests
    {
        public When_processing_M486_with_total_10()
        {
            Input = new ExtendedCommandGCode("M486 T10");
        }

        [Test]
        public void It_should_output_CancelObjectCommand()
            => Assert.That(Output, Is.InstanceOf<CancelObjectCommand>());

        [Test]
        public void It_should_preserve_T_parameter()
            => Assert.That((Output as CancelObjectCommand)?.T, Is.EqualTo(10));
    }

    // ==================== M486 with S parameter (start object) ====================
    public class When_processing_M486_with_start_0 : PrintControlStreamer_Tests
    {
        public When_processing_M486_with_start_0()
        {
            Input = new ExtendedCommandGCode("M486 S0");
        }

        [Test]
        public void It_should_output_CancelObjectCommand()
            => Assert.That(Output, Is.InstanceOf<CancelObjectCommand>());

        [Test]
        public void It_should_preserve_S_parameter()
            => Assert.That((Output as CancelObjectCommand)?.S, Is.EqualTo(0));

        [Test]
        public void It_should_not_have_T_parameter()
            => Assert.That((Output as CancelObjectCommand)?.T, Is.Null);
    }

    public class When_processing_M486_with_start_1 : PrintControlStreamer_Tests
    {
        public When_processing_M486_with_start_1()
        {
            Input = new ExtendedCommandGCode("M486 S1");
        }

        [Test]
        public void It_should_output_CancelObjectCommand()
            => Assert.That(Output, Is.InstanceOf<CancelObjectCommand>());

        [Test]
        public void It_should_preserve_S_parameter()
            => Assert.That((Output as CancelObjectCommand)?.S, Is.EqualTo(1));
    }

    public class When_processing_M486_with_start_5 : PrintControlStreamer_Tests
    {
        public When_processing_M486_with_start_5()
        {
            Input = new ExtendedCommandGCode("M486 S5");
        }

        [Test]
        public void It_should_output_CancelObjectCommand()
            => Assert.That(Output, Is.InstanceOf<CancelObjectCommand>());

        [Test]
        public void It_should_preserve_S_parameter()
            => Assert.That((Output as CancelObjectCommand)?.S, Is.EqualTo(5));
    }

    // ==================== M486 with P parameter (cancel object) ====================
    public class When_processing_M486_with_cancel_minus_1 : PrintControlStreamer_Tests
    {
        public When_processing_M486_with_cancel_minus_1()
        {
            Input = new ExtendedCommandGCode("M486 P-1");
        }

        [Test]
        public void It_should_output_CancelObjectCommand()
            => Assert.That(Output, Is.InstanceOf<CancelObjectCommand>());

        [Test]
        public void It_should_preserve_P_parameter()
            => Assert.That((Output as CancelObjectCommand)?.P, Is.EqualTo(-1));

        [Test]
        public void It_should_not_have_T_parameter()
            => Assert.That((Output as CancelObjectCommand)?.T, Is.Null);
    }

    public class When_processing_M486_with_cancel_0 : PrintControlStreamer_Tests
    {
        public When_processing_M486_with_cancel_0()
        {
            Input = new ExtendedCommandGCode("M486 P0");
        }

        [Test]
        public void It_should_output_CancelObjectCommand()
            => Assert.That(Output, Is.InstanceOf<CancelObjectCommand>());

        [Test]
        public void It_should_preserve_P_parameter()
            => Assert.That((Output as CancelObjectCommand)?.P, Is.EqualTo(0));
    }

    public class When_processing_M486_with_cancel_2 : PrintControlStreamer_Tests
    {
        public When_processing_M486_with_cancel_2()
        {
            Input = new ExtendedCommandGCode("M486 P2");
        }

        [Test]
        public void It_should_output_CancelObjectCommand()
            => Assert.That(Output, Is.InstanceOf<CancelObjectCommand>());

        [Test]
        public void It_should_preserve_P_parameter()
            => Assert.That((Output as CancelObjectCommand)?.P, Is.EqualTo(2));
    }

    public class When_processing_M486_with_cancel_5 : PrintControlStreamer_Tests
    {
        public When_processing_M486_with_cancel_5()
        {
            Input = new ExtendedCommandGCode("M486 P5");
        }

        [Test]
        public void It_should_output_CancelObjectCommand()
            => Assert.That(Output, Is.InstanceOf<CancelObjectCommand>());

        [Test]
        public void It_should_preserve_P_parameter()
            => Assert.That((Output as CancelObjectCommand)?.P, Is.EqualTo(5));
    }

    // ==================== M486 with U parameter (un-cancel object) ====================
    public class When_processing_M486_with_un_cancel_0 : PrintControlStreamer_Tests
    {
        public When_processing_M486_with_un_cancel_0()
        {
            Input = new ExtendedCommandGCode("M486 U0");
        }

        [Test]
        public void It_should_output_CancelObjectCommand()
            => Assert.That(Output, Is.InstanceOf<CancelObjectCommand>());

        [Test]
        public void It_should_preserve_U_parameter()
            => Assert.That((Output as CancelObjectCommand)?.U, Is.EqualTo(0));

        [Test]
        public void It_should_not_have_T_parameter()
            => Assert.That((Output as CancelObjectCommand)?.T, Is.Null);
    }

    public class When_processing_M486_with_un_cancel_1 : PrintControlStreamer_Tests
    {
        public When_processing_M486_with_un_cancel_1()
        {
            Input = new ExtendedCommandGCode("M486 U1");
        }

        [Test]
        public void It_should_output_CancelObjectCommand()
            => Assert.That(Output, Is.InstanceOf<CancelObjectCommand>());

        [Test]
        public void It_should_preserve_U_parameter()
            => Assert.That((Output as CancelObjectCommand)?.U, Is.EqualTo(1));
    }

    public class When_processing_M486_with_un_cancel_5 : PrintControlStreamer_Tests
    {
        public When_processing_M486_with_un_cancel_5()
        {
            Input = new ExtendedCommandGCode("M486 U5");
        }

        [Test]
        public void It_should_output_CancelObjectCommand()
            => Assert.That(Output, Is.InstanceOf<CancelObjectCommand>());

        [Test]
        public void It_should_preserve_U_parameter()
            => Assert.That((Output as CancelObjectCommand)?.U, Is.EqualTo(5));
    }

    // ==================== M486 with C parameter (current object) ====================
    public class When_processing_M486_with_current_0 : PrintControlStreamer_Tests
    {
        public When_processing_M486_with_current_0()
        {
            Input = new ExtendedCommandGCode("M486 C0");
        }

        [Test]
        public void It_should_output_CancelObjectCommand()
            => Assert.That(Output, Is.InstanceOf<CancelObjectCommand>());

        [Test]
        public void It_should_preserve_C_parameter()
            => Assert.That((Output as CancelObjectCommand)?.C, Is.EqualTo(0));

        [Test]
        public void It_should_not_have_T_parameter()
            => Assert.That((Output as CancelObjectCommand)?.T, Is.Null);
    }

    public class When_processing_M486_with_current_3 : PrintControlStreamer_Tests
    {
        public When_processing_M486_with_current_3()
        {
            Input = new ExtendedCommandGCode("M486 C3");
        }

        [Test]
        public void It_should_output_CancelObjectCommand()
            => Assert.That(Output, Is.InstanceOf<CancelObjectCommand>());

        [Test]
        public void It_should_preserve_C_parameter()
            => Assert.That((Output as CancelObjectCommand)?.C, Is.EqualTo(3));
    }

    public class When_processing_M486_with_current_5 : PrintControlStreamer_Tests
    {
        public When_processing_M486_with_current_5()
        {
            Input = new ExtendedCommandGCode("M486 C5");
        }

        [Test]
        public void It_should_output_CancelObjectCommand()
            => Assert.That(Output, Is.InstanceOf<CancelObjectCommand>());

        [Test]
        public void It_should_preserve_C_parameter()
            => Assert.That((Output as CancelObjectCommand)?.C, Is.EqualTo(5));
    }

    // ==================== M486 with multiple parameters ====================
    public class When_processing_M486_with_T_and_S : PrintControlStreamer_Tests
    {
        public When_processing_M486_with_T_and_S()
        {
            Input = new ExtendedCommandGCode("M486 T5 S0");
        }

        [Test]
        public void It_should_output_CancelObjectCommand()
            => Assert.That(Output, Is.InstanceOf<CancelObjectCommand>());

        [Test]
        public void It_should_preserve_T_parameter()
            => Assert.That((Output as CancelObjectCommand)?.T, Is.EqualTo(5));

        [Test]
        public void It_should_preserve_S_parameter()
            => Assert.That((Output as CancelObjectCommand)?.S, Is.EqualTo(0));
    }

    public class When_processing_M486_with_S_and_P : PrintControlStreamer_Tests
    {
        public When_processing_M486_with_S_and_P()
        {
            Input = new ExtendedCommandGCode("M486 S1 P2");
        }

        [Test]
        public void It_should_output_CancelObjectCommand()
            => Assert.That(Output, Is.InstanceOf<CancelObjectCommand>());

        [Test]
        public void It_should_preserve_S_parameter()
            => Assert.That((Output as CancelObjectCommand)?.S, Is.EqualTo(1));

        [Test]
        public void It_should_preserve_P_parameter()
            => Assert.That((Output as CancelObjectCommand)?.P, Is.EqualTo(2));
    }

    public class When_processing_M486_with_T_and_C : PrintControlStreamer_Tests
    {
        public When_processing_M486_with_T_and_C()
        {
            Input = new ExtendedCommandGCode("M486 T5 C3");
        }

        [Test]
        public void It_should_output_CancelObjectCommand()
            => Assert.That(Output, Is.InstanceOf<CancelObjectCommand>());

        [Test]
        public void It_should_preserve_T_parameter()
            => Assert.That((Output as CancelObjectCommand)?.T, Is.EqualTo(5));

        [Test]
        public void It_should_preserve_C_parameter()
            => Assert.That((Output as CancelObjectCommand)?.C, Is.EqualTo(3));
    }

    public class When_processing_M486_with_all_parameters : PrintControlStreamer_Tests
    {
        public When_processing_M486_with_all_parameters()
        {
            Input = new ExtendedCommandGCode("M486 T10 S0 P2 U1 C3");
        }

        [Test]
        public void It_should_output_CancelObjectCommand()
            => Assert.That(Output, Is.InstanceOf<CancelObjectCommand>());

        [Test]
        public void It_should_preserve_T_parameter()
            => Assert.That((Output as CancelObjectCommand)?.T, Is.EqualTo(10));

        [Test]
        public void It_should_preserve_S_parameter()
            => Assert.That((Output as CancelObjectCommand)?.S, Is.EqualTo(0));

        [Test]
        public void It_should_preserve_P_parameter()
            => Assert.That((Output as CancelObjectCommand)?.P, Is.EqualTo(2));

        [Test]
        public void It_should_preserve_U_parameter()
            => Assert.That((Output as CancelObjectCommand)?.U, Is.EqualTo(1));

        [Test]
        public void It_should_preserve_C_parameter()
            => Assert.That((Output as CancelObjectCommand)?.C, Is.EqualTo(3));
    }

    // ==================== M486 compact format ====================
    public class When_processing_M486_compact_format : PrintControlStreamer_Tests
    {
        public When_processing_M486_compact_format()
        {
            Input = new ExtendedCommandGCode("M486T5S0");
        }

        [Test]
        public void It_should_output_CancelObjectCommand()
            => Assert.That(Output, Is.InstanceOf<CancelObjectCommand>());

        [Test]
        public void It_should_preserve_T_parameter()
            => Assert.That((Output as CancelObjectCommand)?.T, Is.EqualTo(5));

        [Test]
        public void It_should_preserve_S_parameter()
            => Assert.That((Output as CancelObjectCommand)?.S, Is.EqualTo(0));
    }

    public class When_processing_M486_compact_P2 : PrintControlStreamer_Tests
    {
        public When_processing_M486_compact_P2()
        {
            Input = new ExtendedCommandGCode("M486P2");
        }

        [Test]
        public void It_should_output_CancelObjectCommand()
            => Assert.That(Output, Is.InstanceOf<CancelObjectCommand>());

        [Test]
        public void It_should_preserve_P_parameter()
            => Assert.That((Output as CancelObjectCommand)?.P, Is.EqualTo(2));
    }

    // ==================== M486 with comments ====================
    public class When_processing_M486_with_comment : PrintControlStreamer_Tests
    {
        public When_processing_M486_with_comment()
        {
            Input = new ExtendedCommandGCode("M486 T5 ; 5 objects total");
        }

        [Test]
        public void It_should_output_CancelObjectCommand()
            => Assert.That(Output, Is.InstanceOf<CancelObjectCommand>());

        [Test]
        public void It_should_preserve_T_parameter()
            => Assert.That((Output as CancelObjectCommand)?.T, Is.EqualTo(5));
    }

    public class When_processing_M486_S0_with_comment : PrintControlStreamer_Tests
    {
        public When_processing_M486_S0_with_comment()
        {
            Input = new ExtendedCommandGCode("M486 S0 ; Start object 0");
        }

        [Test]
        public void It_should_output_CancelObjectCommand()
            => Assert.That(Output, Is.InstanceOf<CancelObjectCommand>());

        [Test]
        public void It_should_preserve_S_parameter()
            => Assert.That((Output as CancelObjectCommand)?.S, Is.EqualTo(0));
    }

    // ==================== M486 with no parameters ====================
    public class When_processing_M486_with_no_parameters : PrintControlStreamer_Tests
    {
        public When_processing_M486_with_no_parameters()
        {
            Input = new ExtendedCommandGCode("M486");
        }

        [Test]
        public void It_should_output_CancelObjectCommand()
            => Assert.That(Output, Is.InstanceOf<CancelObjectCommand>());

        [Test]
        public void It_should_not_have_any_parameters()
        {
            var cmd = (Output as CancelObjectCommand);
            Assert.Multiple(() =>
            {
                Assert.That(cmd?.T, Is.Null);
                Assert.That(cmd?.S, Is.Null);
                Assert.That(cmd?.P, Is.Null);
                Assert.That(cmd?.U, Is.Null);
                Assert.That(cmd?.C, Is.Null);
            });
        }
    }

    // ==================== Non-print-control commands pass through ====================
    public class When_processing_M104_temperature_command : PrintControlStreamer_Tests
    {
        public When_processing_M104_temperature_command()
        {
            Input = new ExtendedCommandGCode("M104 S200");
        }

        [Test]
        public void It_should_pass_through_unchanged()
            => Assert.That(Output, Is.InstanceOf<ExtendedCommandGCode>());

        [Test]
        public void It_should_not_transform_to_cancel_object_command()
            => Assert.That(Output, Is.Not.InstanceOf<CancelObjectCommand>());

        [Test]
        public void It_should_preserve_command_number()
            => Assert.That((Output as ExtendedCommandGCode)?.CommandNumber, Is.EqualTo(104));

        [Test]
        public void It_should_preserve_original_statement()
            => Assert.That((Output as ExtendedCommandGCode)?.OriginalStatement, Is.EqualTo("M104 S200"));
    }

    public class When_processing_M106_fan_speed_command : PrintControlStreamer_Tests
    {
        public When_processing_M106_fan_speed_command()
        {
            Input = new ExtendedCommandGCode("M106 S255");
        }

        [Test]
        public void It_should_pass_through_unchanged()
            => Assert.That(Output, Is.InstanceOf<ExtendedCommandGCode>());

        [Test]
        public void It_should_not_transform_to_cancel_object_command()
            => Assert.That(Output, Is.Not.InstanceOf<CancelObjectCommand>());

        [Test]
        public void It_should_preserve_command_number()
            => Assert.That((Output as ExtendedCommandGCode)?.CommandNumber, Is.EqualTo(106));
    }

    public class When_processing_M109_hotend_wait_command : PrintControlStreamer_Tests
    {
        public When_processing_M109_hotend_wait_command()
        {
            Input = new ExtendedCommandGCode("M109 S210");
        }

        [Test]
        public void It_should_pass_through_unchanged()
            => Assert.That(Output, Is.InstanceOf<ExtendedCommandGCode>());

        [Test]
        public void It_should_not_transform_to_cancel_object_command()
            => Assert.That(Output, Is.Not.InstanceOf<CancelObjectCommand>());

        [Test]
        public void It_should_preserve_command_number()
            => Assert.That((Output as ExtendedCommandGCode)?.CommandNumber, Is.EqualTo(109));
    }

    // ==================== Other command types pass through ====================
    public class When_processing_G0_rapid_move : PrintControlStreamer_Tests
    {
        public When_processing_G0_rapid_move()
        {
            Input = new StandardCommandGCode("G0 X10 Y20");
        }

        [Test]
        public void It_should_pass_through_unchanged()
            => Assert.That(Output, Is.InstanceOf<StandardCommandGCode>());

        [Test]
        public void It_should_not_transform_to_cancel_object_command()
            => Assert.That(Output, Is.Not.InstanceOf<CancelObjectCommand>());
    }

    public class When_processing_G1_interpolated_move : PrintControlStreamer_Tests
    {
        public When_processing_G1_interpolated_move()
        {
            Input = new StandardCommandGCode("G1 X20 Y30 F6000");
        }

        [Test]
        public void It_should_pass_through_unchanged()
            => Assert.That(Output, Is.InstanceOf<StandardCommandGCode>());

        [Test]
        public void It_should_not_transform_to_cancel_object_command()
            => Assert.That(Output, Is.Not.InstanceOf<CancelObjectCommand>());
    }

    public class When_processing_comment : PrintControlStreamer_Tests
    {
        public When_processing_comment()
        {
            Input = new GCodeComment("; This is a comment");
        }

        [Test]
        public void It_should_pass_through_unchanged()
            => Assert.That(Output, Is.InstanceOf<GCodeComment>());

        [Test]
        public void It_should_not_transform_to_cancel_object_command()
            => Assert.That(Output, Is.Not.InstanceOf<CancelObjectCommand>());
    }

    public class When_processing_blank_line : PrintControlStreamer_Tests
    {
        public When_processing_blank_line()
        {
            Input = new GCodeBlankLine();
        }

        [Test]
        public void It_should_pass_through_unchanged()
            => Assert.That(Output, Is.InstanceOf<GCodeBlankLine>());

        [Test]
        public void It_should_not_transform_to_cancel_object_command()
            => Assert.That(Output, Is.Not.InstanceOf<CancelObjectCommand>());
    }

    // ==================== Edge cases ====================
    public class When_processing_M486_with_maximum_object_index : PrintControlStreamer_Tests
    {
        public When_processing_M486_with_maximum_object_index()
        {
            Input = new ExtendedCommandGCode("M486 P999");
        }

        [Test]
        public void It_should_output_CancelObjectCommand()
            => Assert.That(Output, Is.InstanceOf<CancelObjectCommand>());

        [Test]
        public void It_should_preserve_P_parameter()
            => Assert.That((Output as CancelObjectCommand)?.P, Is.EqualTo(999));
    }

    public class When_processing_M486_with_large_total : PrintControlStreamer_Tests
    {
        public When_processing_M486_with_large_total()
        {
            Input = new ExtendedCommandGCode("M486 T500");
        }

        [Test]
        public void It_should_output_CancelObjectCommand()
            => Assert.That(Output, Is.InstanceOf<CancelObjectCommand>());

        [Test]
        public void It_should_preserve_T_parameter()
            => Assert.That((Output as CancelObjectCommand)?.T, Is.EqualTo(500));
    }
}
