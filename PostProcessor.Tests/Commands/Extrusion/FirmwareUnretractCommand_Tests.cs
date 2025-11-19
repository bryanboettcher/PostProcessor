using System;
using FluentAssertions;
using NUnit.Framework;
using PostProcessor.Core.GCodes;
using PostProcessor.Core.GCodes.Core;
using PostProcessor.Core.GCodes.Extrusion;

namespace PostProcessor.Tests.Commands.Extrusion;

[TestFixture]
public class FirmwareUnretractCommand_Tests
{
    protected string Input = string.Empty;
    protected Lazy<FirmwareUnretractCommand> _sut;
    protected FirmwareUnretractCommand Subject => _sut.Value;

    public FirmwareUnretractCommand_Tests()
        => _sut = new(() => new(new(Input)));

    #region Basic G11 Command Tests

    public class When_parsing_basic_G11_command : FirmwareUnretractCommand_Tests
    {
        public When_parsing_basic_G11_command() => Input = "G11";

        [Test]
        public void It_should_have_command_number_11()
            => Subject.CommandNumber.Should().Be(11);

        [Test]
        public void It_should_be_firmware_unretract_command()
            => Subject.Should().BeOfType<FirmwareUnretractCommand>();

        [Test]
        public void It_should_be_standard_command_gcode()
            => Subject.Should().BeAssignableTo<StandardCommandGCode>();

        [Test]
        public void It_should_have_no_parameters()
            => Subject.Parameters.Should().BeEmpty();

        [Test]
        public void It_should_preserve_original_statement()
            => Subject.OriginalStatement.Should().Be("G11");

        [Test]
        public void It_should_generate_correct_human_readable_string()
            => Subject.ToHumanReadableString().Should().Be("(extrusion) Firmware Unretract");
    }

    #endregion

    #region Case Insensitivity Tests

    public class When_parsing_lowercase_g11 : FirmwareUnretractCommand_Tests
    {
        public When_parsing_lowercase_g11() => Input = "g11";

        [Test]
        public void It_should_have_command_number_11()
            => Subject.CommandNumber.Should().Be(11);

        [Test]
        public void It_should_be_firmware_unretract_command()
            => Subject.Should().BeOfType<FirmwareUnretractCommand>();

        [Test]
        public void It_should_have_no_parameters()
            => Subject.Parameters.Should().BeEmpty();
    }

    public class When_parsing_mixed_case_G11 : FirmwareUnretractCommand_Tests
    {
        public When_parsing_mixed_case_G11() => Input = "G11";

        [Test]
        public void It_should_have_command_number_11()
            => Subject.CommandNumber.Should().Be(11);

        [Test]
        public void It_should_be_firmware_unretract_command()
            => Subject.Should().BeOfType<FirmwareUnretractCommand>();
    }

    #endregion

    #region Whitespace Handling Tests


    public class When_parsing_G11_with_trailing_whitespace : FirmwareUnretractCommand_Tests
    {
        public When_parsing_G11_with_trailing_whitespace() => Input = "G11  ";

        [Test]
        public void It_should_have_command_number_11()
            => Subject.CommandNumber.Should().Be(11);

        [Test]
        public void It_should_have_empty_string_parameter_from_whitespace()
            => Subject.Parameters.Should().HaveCount(1);
    }


    #endregion

    #region Comment Handling Tests

    public class When_parsing_G11_with_trailing_comment : FirmwareUnretractCommand_Tests
    {
        public When_parsing_G11_with_trailing_comment() => Input = "G11 ; firmware unretract";

        [Test]
        public void It_should_have_command_number_11()
            => Subject.CommandNumber.Should().Be(11);

        [Test]
        public void It_should_be_firmware_unretract_command()
            => Subject.Should().BeOfType<FirmwareUnretractCommand>();

        [Test]
        public void It_should_have_two_parameters_empty_string_and_comment()
            => Subject.Parameters.Should().HaveCount(2);

        [Test]
        public void It_should_have_comment_as_last_parameter()
            => Subject.Parameters[1].Should().StartWith(";");

        [Test]
        public void It_should_preserve_original_statement()
            => Subject.OriginalStatement.Should().Be("G11 ; firmware unretract");
    }

    public class When_parsing_G11_with_inline_comment : FirmwareUnretractCommand_Tests
    {
        public When_parsing_G11_with_inline_comment() => Input = "G11; unretract now";

        [Test]
        public void It_should_have_command_number_11()
            => Subject.CommandNumber.Should().Be(11);

        [Test]
        public void It_should_be_firmware_unretract_command()
            => Subject.Should().BeOfType<FirmwareUnretractCommand>();

        [Test]
        public void It_should_have_two_parameters_empty_string_and_comment()
            => Subject.Parameters.Should().HaveCount(2);
    }

    public class When_parsing_G11_with_descriptive_comment : FirmwareUnretractCommand_Tests
    {
        public When_parsing_G11_with_descriptive_comment() => Input = "G11 ; trigger firmware unretraction";

        [Test]
        public void It_should_preserve_original_statement()
            => Subject.OriginalStatement.Should().Be("G11 ; trigger firmware unretraction");

        [Test]
        public void It_should_have_command_number_11()
            => Subject.CommandNumber.Should().Be(11);
    }

    #endregion

    #region Parameter Handling Tests

    public class When_parsing_G11_ignores_any_parameters : FirmwareUnretractCommand_Tests
    {
        public When_parsing_G11_ignores_any_parameters() => Input = "G11 S0";

        [Test]
        public void It_should_have_command_number_11()
            => Subject.CommandNumber.Should().Be(11);

        [Test]
        public void It_should_be_firmware_unretract_command()
            => Subject.Should().BeOfType<FirmwareUnretractCommand>();

        [Test]
        public void It_should_parse_parameters_from_statement()
            => Subject.Parameters.Should().HaveCount(1);
    }

    public class When_parsing_G11_with_multiple_parameters : FirmwareUnretractCommand_Tests
    {
        public When_parsing_G11_with_multiple_parameters() => Input = "G11 F1000 S5";

        [Test]
        public void It_should_have_command_number_11()
            => Subject.CommandNumber.Should().Be(11);

        [Test]
        public void It_should_parse_parameters()
            => Subject.Parameters.Should().HaveCount(2);
    }

    #endregion

    #region Original Statement Preservation Tests

    public class When_parsing_G11_preserves_exact_input : FirmwareUnretractCommand_Tests
    {
        public When_parsing_G11_preserves_exact_input() => Input = "G11 ;test";

        [Test]
        public void It_should_preserve_original_statement()
            => Subject.OriginalStatement.Should().Be("G11 ;test");
    }

    public class When_parsing_G11_with_tabs : FirmwareUnretractCommand_Tests
    {
        public When_parsing_G11_with_tabs() => Input = "G11\t;comment";

        [Test]
        public void It_should_have_command_number_11()
            => Subject.CommandNumber.Should().Be(11);

        [Test]
        public void It_should_preserve_original_statement()
            => Subject.OriginalStatement.Should().Be("G11\t;comment");
    }

    #endregion

    #region ToHumanReadableString Tests

    public class When_generating_human_readable_string_basic : FirmwareUnretractCommand_Tests
    {
        public When_generating_human_readable_string_basic() => Input = "G11";

        [Test]
        public void It_should_contain_extrusion_label()
            => Subject.ToHumanReadableString().Should().Contain("extrusion");

        [Test]
        public void It_should_contain_firmware_text()
            => Subject.ToHumanReadableString().Should().Contain("Firmware");

        [Test]
        public void It_should_contain_unretract_text()
            => Subject.ToHumanReadableString().Should().Contain("Unretract");

        [Test]
        public void It_should_match_exact_format()
            => Subject.ToHumanReadableString().Should().Be("(extrusion) Firmware Unretract");
    }

    public class When_generating_human_readable_string_with_comment : FirmwareUnretractCommand_Tests
    {
        public When_generating_human_readable_string_with_comment() => Input = "G11 ; unretract";

        [Test]
        public void It_should_match_exact_format()
            => Subject.ToHumanReadableString().Should().Be("(extrusion) Firmware Unretract");
    }

    #endregion

    #region Type Validation Tests

    public class When_validating_command_inheritance : FirmwareUnretractCommand_Tests
    {
        public When_validating_command_inheritance() => Input = "G11";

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

    public class When_parsing_G11_with_compact_parameters : FirmwareUnretractCommand_Tests
    {
        public When_parsing_G11_with_compact_parameters() => Input = "G11X10Y20";

        [Test]
        public void It_should_have_command_number_11()
            => Subject.CommandNumber.Should().Be(11);

        [Test]
        public void It_should_be_firmware_unretract_command()
            => Subject.Should().BeOfType<FirmwareUnretractCommand>();

        [Test]
        public void It_should_parse_parameters()
            => Subject.Parameters.Should().NotBeEmpty();
    }

    public class When_parsing_very_long_comment : FirmwareUnretractCommand_Tests
    {
        public When_parsing_very_long_comment() => Input = "G11 ; this is a very long comment explaining the firmware unretraction behavior in great detail";

        [Test]
        public void It_should_have_command_number_11()
            => Subject.CommandNumber.Should().Be(11);

        [Test]
        public void It_should_preserve_full_original_statement()
            => Subject.OriginalStatement.Should().Contain("firmware unretraction");
    }

    #endregion

    #region Invalid Command Number Tests

    public class When_parsing_invalid_command_number : FirmwareUnretractCommand_Tests
    {
        [Test]
        public void It_should_throw_argument_exception_for_G10()
        {
            Input = "G10";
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
