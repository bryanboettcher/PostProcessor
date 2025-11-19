using FluentAssertions;
using NUnit.Framework;
using PostProcessor.Core.GCodes;
using PostProcessor.Core.GCodes.Core;

namespace PostProcessor.Tests.Commands.Core;

[TestFixture]
public class GenericGCodeStatement_ToHumanReadableString_Tests
{
    protected string Input = string.Empty;
    protected string Output = string.Empty;
    protected GenericGCodeStatement Subject = null!;

    [SetUp]
    public void SetUp() => Subject = new GenericGCodeStatement(Input);

    [SetUp]
    public void Because() => Output = Subject.ToHumanReadableString();

    public class When_converting_simple_statement_to_human_readable : GenericGCodeStatement_ToHumanReadableString_Tests
    {
        public When_converting_simple_statement_to_human_readable() => Input = "G0 X10 Y20";

        [Test]
        public void It_should_include_the_original_statement() => Output.Should().Contain(Input);

        [Test]
        public void It_should_have_descriptive_prefix() => Output.Should().StartWith("GCode Statement:");

        [Test]
        public void It_should_format_as_gcode_statement_prefix() => Output.Should().Be("GCode Statement: G0 X10 Y20");
    }

    public class When_converting_statement_with_comment_to_human_readable : GenericGCodeStatement_ToHumanReadableString_Tests
    {
        public When_converting_statement_with_comment_to_human_readable() => Input = "G1 X100 ; Move to X";

        [Test]
        public void It_should_include_the_original_statement_with_comment() => Output.Should().Contain("; Move to X");

        [Test]
        public void It_should_preserve_comment_in_output() => Output.Should().Be("GCode Statement: G1 X100 ; Move to X");
    }

    public class When_converting_blank_line_to_human_readable : GenericGCodeStatement_ToHumanReadableString_Tests
    {
        public When_converting_blank_line_to_human_readable() => Input = "";

        [Test]
        public void It_should_handle_empty_statement() => Output.Should().Be("GCode Statement: ");
    }

    public class When_converting_statement_with_multiple_parameters_to_human_readable : GenericGCodeStatement_ToHumanReadableString_Tests
    {
        public When_converting_statement_with_multiple_parameters_to_human_readable() =>
            Input = "G28 X Y Z";

        [Test]
        public void It_should_include_all_parameters() =>
            Output.Should().Contain("X").And.Contain("Y").And.Contain("Z");

        [Test]
        public void It_should_preserve_full_statement() => Output.Should().Be("GCode Statement: G28 X Y Z");
    }
}

[TestFixture]
public class StandardCommandGCode_ToHumanReadableString_Tests
{
    protected string Input = string.Empty;
    protected string Output = string.Empty;
    protected StandardCommandGCode Subject = null!;

    [SetUp]
    public void SetUp() => Subject = new StandardCommandGCode(Input);

    [SetUp]
    public void Because() => Output = Subject.ToHumanReadableString();

    public class When_converting_g0_rapid_move_to_human_readable : StandardCommandGCode_ToHumanReadableString_Tests
    {
        public When_converting_g0_rapid_move_to_human_readable() => Input = "G0 X10 Y20";

        [Test]
        public void It_should_have_command_prefix() => Output.Should().StartWith("(command)");

        [Test]
        public void It_should_include_original_statement() => Output.Should().Contain(Input);

        [Test]
        public void It_should_format_correctly() => Output.Should().Be("(command) G0 X10 Y20");
    }

    public class When_converting_g1_interpolated_move_to_human_readable : StandardCommandGCode_ToHumanReadableString_Tests
    {
        public When_converting_g1_interpolated_move_to_human_readable() => Input = "G1 X100 Y50 F1200";

        [Test]
        public void It_should_have_command_prefix() => Output.Should().StartWith("(command)");

        [Test]
        public void It_should_preserve_all_parameters() =>
            Output.Should().Contain("X100").And.Contain("Y50").And.Contain("F1200");

        [Test]
        public void It_should_format_correctly() => Output.Should().Be("(command) G1 X100 Y50 F1200");
    }

    public class When_converting_g28_home_to_human_readable : StandardCommandGCode_ToHumanReadableString_Tests
    {
        public When_converting_g28_home_to_human_readable() => Input = "G28 X Y";

        [Test]
        public void It_should_identify_as_command() => Output.Should().StartWith("(command)");

        [Test]
        public void It_should_include_original_statement() => Output.Should().Contain(Input);

        [Test]
        public void It_should_format_correctly() => Output.Should().Be("(command) G28 X Y");
    }

    public class When_converting_g90_absolute_positioning_to_human_readable : StandardCommandGCode_ToHumanReadableString_Tests
    {
        public When_converting_g90_absolute_positioning_to_human_readable() => Input = "G90";

        [Test]
        public void It_should_have_command_prefix() => Output.Should().StartWith("(command)");

        [Test]
        public void It_should_include_statement() => Output.Should().Contain("G90");

        [Test]
        public void It_should_format_correctly() => Output.Should().Be("(command) G90");
    }

    public class When_converting_command_with_comment_to_human_readable : StandardCommandGCode_ToHumanReadableString_Tests
    {
        public When_converting_command_with_comment_to_human_readable() => Input = "G1 X50 ; Move in X";

        [Test]
        public void It_should_have_command_prefix() => Output.Should().StartWith("(command)");

        [Test]
        public void It_should_preserve_comment() => Output.Should().Contain("; Move in X");

        [Test]
        public void It_should_format_correctly() => Output.Should().Be("(command) G1 X50 ; Move in X");
    }

    public class When_converting_command_with_no_spaces_to_human_readable : StandardCommandGCode_ToHumanReadableString_Tests
    {
        public When_converting_command_with_no_spaces_to_human_readable() => Input = "G1X10Y20Z5";

        [Test]
        public void It_should_preserve_compact_format() => Output.Should().Contain("G1X10Y20Z5");

        [Test]
        public void It_should_format_correctly() => Output.Should().Be("(command) G1X10Y20Z5");
    }
}

[TestFixture]
public class ExtendedCommandGCode_ToHumanReadableString_Tests
{
    protected string Input = string.Empty;
    protected string Output = string.Empty;
    protected ExtendedCommandGCode Subject = null!;

    [SetUp]
    public void SetUp() => Subject = new ExtendedCommandGCode(Input);

    [SetUp]
    public void Because() => Output = Subject.ToHumanReadableString();

    public class When_converting_m104_set_hotend_temp_to_human_readable : ExtendedCommandGCode_ToHumanReadableString_Tests
    {
        public When_converting_m104_set_hotend_temp_to_human_readable() => Input = "M104 S200";

        [Test]
        public void It_should_have_extended_prefix() => Output.Should().StartWith("(extended)");

        [Test]
        public void It_should_include_original_statement() => Output.Should().Contain(Input);

        [Test]
        public void It_should_format_correctly() => Output.Should().Be("(extended) M104 S200");
    }

    public class When_converting_m109_set_hotend_temp_and_wait_to_human_readable : ExtendedCommandGCode_ToHumanReadableString_Tests
    {
        public When_converting_m109_set_hotend_temp_and_wait_to_human_readable() => Input = "M109 S215";

        [Test]
        public void It_should_have_extended_prefix() => Output.Should().StartWith("(extended)");

        [Test]
        public void It_should_preserve_temperature_parameter() => Output.Should().Contain("S215");

        [Test]
        public void It_should_format_correctly() => Output.Should().Be("(extended) M109 S215");
    }

    public class When_converting_m140_set_bed_temp_to_human_readable : ExtendedCommandGCode_ToHumanReadableString_Tests
    {
        public When_converting_m140_set_bed_temp_to_human_readable() => Input = "M140 S60";

        [Test]
        public void It_should_have_extended_prefix() => Output.Should().StartWith("(extended)");

        [Test]
        public void It_should_include_original_statement() => Output.Should().Contain(Input);

        [Test]
        public void It_should_format_correctly() => Output.Should().Be("(extended) M140 S60");
    }

    public class When_converting_m109_with_additional_parameters_to_human_readable : ExtendedCommandGCode_ToHumanReadableString_Tests
    {
        public When_converting_m109_with_additional_parameters_to_human_readable() =>
            Input = "M109 S200 T0 R190";

        [Test]
        public void It_should_have_extended_prefix() => Output.Should().StartWith("(extended)");

        [Test]
        public void It_should_preserve_all_parameters() =>
            Output.Should().Contain("S200").And.Contain("T0").And.Contain("R190");

        [Test]
        public void It_should_format_correctly() => Output.Should().Be("(extended) M109 S200 T0 R190");
    }

    public class When_converting_m109_with_comment_to_human_readable : ExtendedCommandGCode_ToHumanReadableString_Tests
    {
        public When_converting_m109_with_comment_to_human_readable() => Input = "M109 S200 ; Wait for hotend";

        [Test]
        public void It_should_have_extended_prefix() => Output.Should().StartWith("(extended)");

        [Test]
        public void It_should_preserve_comment() => Output.Should().Contain("; Wait for hotend");

        [Test]
        public void It_should_format_correctly() => Output.Should().Be("(extended) M109 S200 ; Wait for hotend");
    }

    public class When_converting_m84_disable_steppers_to_human_readable : ExtendedCommandGCode_ToHumanReadableString_Tests
    {
        public When_converting_m84_disable_steppers_to_human_readable() => Input = "M84";

        [Test]
        public void It_should_have_extended_prefix() => Output.Should().StartWith("(extended)");

        [Test]
        public void It_should_include_statement() => Output.Should().Contain("M84");

        [Test]
        public void It_should_format_correctly() => Output.Should().Be("(extended) M84");
    }

    public class When_converting_extended_command_with_no_spaces_to_human_readable : ExtendedCommandGCode_ToHumanReadableString_Tests
    {
        public When_converting_extended_command_with_no_spaces_to_human_readable() => Input = "M104S200";

        [Test]
        public void It_should_preserve_compact_format() => Output.Should().Contain("M104S200");

        [Test]
        public void It_should_format_correctly() => Output.Should().Be("(extended) M104S200");
    }
}
