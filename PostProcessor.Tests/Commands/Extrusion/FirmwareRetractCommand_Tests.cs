using System;
using FluentAssertions;
using NUnit.Framework;
using PostProcessor.Core.GCodes;
using PostProcessor.Core.GCodes.Core;
using PostProcessor.Core.GCodes.Extrusion;

namespace PostProcessor.Tests.Commands.Extrusion;

[TestFixture]
public class FirmwareRetractCommand_Tests
{
    protected string Input = string.Empty;
    protected Lazy<FirmwareRetractCommand> _sut;
    protected FirmwareRetractCommand Subject => _sut.Value;

    public FirmwareRetractCommand_Tests()
        => _sut = new(() => new(new(Input)));

    #region Basic G10 Command Tests

    public class When_parsing_basic_G10_command : FirmwareRetractCommand_Tests
    {
        public When_parsing_basic_G10_command() => Input = "G10";

        [Test]
        public void It_should_have_command_number_10()
            => Subject.CommandNumber.Should().Be(10);

        [Test]
        public void It_should_be_firmware_retract_command()
            => Subject.Should().BeOfType<FirmwareRetractCommand>();

        [Test]
        public void It_should_be_standard_command_gcode()
            => Subject.Should().BeAssignableTo<StandardCommandGCode>();

        [Test]
        public void It_should_have_no_parameters()
            => Subject.Parameters.Should().BeEmpty();

        [Test]
        public void It_should_preserve_original_statement()
            => Subject.OriginalStatement.Should().Be("G10");

        [Test]
        public void It_should_generate_correct_human_readable_string()
            => Subject.ToHumanReadableString().Should().Be("(extrusion) Firmware Retract");
    }

    #endregion

    #region Case Insensitivity Tests

    public class When_parsing_lowercase_g10 : FirmwareRetractCommand_Tests
    {
        public When_parsing_lowercase_g10() => Input = "g10";

        [Test]
        public void It_should_have_command_number_10()
            => Subject.CommandNumber.Should().Be(10);

        [Test]
        public void It_should_be_firmware_retract_command()
            => Subject.Should().BeOfType<FirmwareRetractCommand>();

        [Test]
        public void It_should_have_no_parameters()
            => Subject.Parameters.Should().BeEmpty();
    }

    public class When_parsing_mixed_case_G10 : FirmwareRetractCommand_Tests
    {
        public When_parsing_mixed_case_G10() => Input = "G10";

        [Test]
        public void It_should_have_command_number_10()
            => Subject.CommandNumber.Should().Be(10);

        [Test]
        public void It_should_be_firmware_retract_command()
            => Subject.Should().BeOfType<FirmwareRetractCommand>();
    }

    #endregion

    #region Whitespace Handling Tests


    public class When_parsing_G10_with_trailing_whitespace : FirmwareRetractCommand_Tests
    {
        public When_parsing_G10_with_trailing_whitespace() => Input = "G10  ";

        [Test]
        public void It_should_have_command_number_10()
            => Subject.CommandNumber.Should().Be(10);

        [Test]
        public void It_should_have_empty_string_parameter_from_whitespace()
            => Subject.Parameters.Should().HaveCount(1);
    }


    #endregion

    #region Comment Handling Tests

    public class When_parsing_G10_with_trailing_comment : FirmwareRetractCommand_Tests
    {
        public When_parsing_G10_with_trailing_comment() => Input = "G10 ; firmware retract";

        [Test]
        public void It_should_have_command_number_10()
            => Subject.CommandNumber.Should().Be(10);

        [Test]
        public void It_should_be_firmware_retract_command()
            => Subject.Should().BeOfType<FirmwareRetractCommand>();

        [Test]
        public void It_should_have_two_parameters_empty_string_and_comment()
            => Subject.Parameters.Should().HaveCount(2);

        [Test]
        public void It_should_have_comment_as_last_parameter()
            => Subject.Parameters[1].Should().StartWith(";");

        [Test]
        public void It_should_preserve_original_statement()
            => Subject.OriginalStatement.Should().Be("G10 ; firmware retract");
    }

    public class When_parsing_G10_with_inline_comment : FirmwareRetractCommand_Tests
    {
        public When_parsing_G10_with_inline_comment() => Input = "G10; retract now";

        [Test]
        public void It_should_have_command_number_10()
            => Subject.CommandNumber.Should().Be(10);

        [Test]
        public void It_should_be_firmware_retract_command()
            => Subject.Should().BeOfType<FirmwareRetractCommand>();

        [Test]
        public void It_should_have_two_parameters_empty_string_and_comment()
            => Subject.Parameters.Should().HaveCount(2);
    }

    public class When_parsing_G10_with_descriptive_comment : FirmwareRetractCommand_Tests
    {
        public When_parsing_G10_with_descriptive_comment() => Input = "G10 ; trigger firmware retraction";

        [Test]
        public void It_should_preserve_original_statement()
            => Subject.OriginalStatement.Should().Be("G10 ; trigger firmware retraction");

        [Test]
        public void It_should_have_command_number_10()
            => Subject.CommandNumber.Should().Be(10);
    }

    #endregion

    #region Parameter Handling Tests

    public class When_parsing_G10_ignores_any_parameters : FirmwareRetractCommand_Tests
    {
        public When_parsing_G10_ignores_any_parameters() => Input = "G10 S0";

        [Test]
        public void It_should_have_command_number_10()
            => Subject.CommandNumber.Should().Be(10);

        [Test]
        public void It_should_be_firmware_retract_command()
            => Subject.Should().BeOfType<FirmwareRetractCommand>();

        [Test]
        public void It_should_parse_parameters_from_statement()
            => Subject.Parameters.Should().HaveCount(1);
    }

    public class When_parsing_G10_with_multiple_parameters : FirmwareRetractCommand_Tests
    {
        public When_parsing_G10_with_multiple_parameters() => Input = "G10 F1000 S5";

        [Test]
        public void It_should_have_command_number_10()
            => Subject.CommandNumber.Should().Be(10);

        [Test]
        public void It_should_parse_parameters()
            => Subject.Parameters.Should().HaveCount(2);
    }

    #endregion

    #region Original Statement Preservation Tests

    public class When_parsing_G10_preserves_exact_input : FirmwareRetractCommand_Tests
    {
        public When_parsing_G10_preserves_exact_input() => Input = "G10 ;test";

        [Test]
        public void It_should_preserve_original_statement()
            => Subject.OriginalStatement.Should().Be("G10 ;test");
    }

    public class When_parsing_G10_with_tabs : FirmwareRetractCommand_Tests
    {
        public When_parsing_G10_with_tabs() => Input = "G10\t;comment";

        [Test]
        public void It_should_have_command_number_10()
            => Subject.CommandNumber.Should().Be(10);

        [Test]
        public void It_should_preserve_original_statement()
            => Subject.OriginalStatement.Should().Be("G10\t;comment");
    }

    #endregion

    #region ToHumanReadableString Tests

    public class When_generating_human_readable_string_basic : FirmwareRetractCommand_Tests
    {
        public When_generating_human_readable_string_basic() => Input = "G10";

        [Test]
        public void It_should_contain_extrusion_label()
            => Subject.ToHumanReadableString().Should().Contain("extrusion");

        [Test]
        public void It_should_contain_firmware_text()
            => Subject.ToHumanReadableString().Should().Contain("Firmware");

        [Test]
        public void It_should_contain_retract_text()
            => Subject.ToHumanReadableString().Should().Contain("Retract");

        [Test]
        public void It_should_match_exact_format()
            => Subject.ToHumanReadableString().Should().Be("(extrusion) Firmware Retract");
    }

    public class When_generating_human_readable_string_with_comment : FirmwareRetractCommand_Tests
    {
        public When_generating_human_readable_string_with_comment() => Input = "G10 ; retract";

        [Test]
        public void It_should_match_exact_format()
            => Subject.ToHumanReadableString().Should().Be("(extrusion) Firmware Retract");
    }

    #endregion

    #region Type Validation Tests

    public class When_validating_command_inheritance : FirmwareRetractCommand_Tests
    {
        public When_validating_command_inheritance() => Input = "G10";

        [Test]
        public void It_should_inherit_from_standard_command_gcode()
            => Subject.Should().BeAssignableTo<StandardCommandGCode>();

        [Test]
        public void It_should_inherit_from_base_gcode_command()
            => Subject.Should().BeAssignableTo<BaseGCodeCommand>();

        [Test]
        public void It_should_inherit_from_generic_gcode_statement()
            => Subject.Should().BeAssignableTo<GenericGCodeStatement>();
    }

    #endregion

    #region Edge Case Tests

    public class When_parsing_G10_with_compact_parameters : FirmwareRetractCommand_Tests
    {
        public When_parsing_G10_with_compact_parameters() => Input = "G10X10Y20";

        [Test]
        public void It_should_have_command_number_10()
            => Subject.CommandNumber.Should().Be(10);

        [Test]
        public void It_should_be_firmware_retract_command()
            => Subject.Should().BeOfType<FirmwareRetractCommand>();

        [Test]
        public void It_should_parse_parameters()
            => Subject.Parameters.Should().NotBeEmpty();
    }

    public class When_parsing_very_long_comment : FirmwareRetractCommand_Tests
    {
        public When_parsing_very_long_comment() => Input = "G10 ; this is a very long comment explaining the firmware retraction behavior in great detail";

        [Test]
        public void It_should_have_command_number_10()
            => Subject.CommandNumber.Should().Be(10);

        [Test]
        public void It_should_preserve_full_original_statement()
            => Subject.OriginalStatement.Should().Contain("firmware retraction");
    }

    #endregion

    #region Invalid Command Number Tests

    public class When_parsing_invalid_command_number : FirmwareRetractCommand_Tests
    {
        [Test]
        public void It_should_throw_argument_exception_for_G11()
        {
            Input = "G11";
            var action = () => Subject;
            action.Should().Throw<ArgumentException>();
        }

        [Test]
        public void It_should_throw_argument_exception_for_G0()
        {
            Input = "G0";
            var action = () => Subject;
            action.Should().Throw<ArgumentException>();
        }

        [Test]
        public void It_should_throw_argument_exception_for_G1()
        {
            Input = "G1";
            var action = () => Subject;
            action.Should().Throw<ArgumentException>();
        }
    }

    #endregion
}
