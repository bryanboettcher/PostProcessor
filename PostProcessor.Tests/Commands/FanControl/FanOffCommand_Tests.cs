using System;
using FluentAssertions;
using NUnit.Framework;
using PostProcessor.Core.GCodes.Core;
using PostProcessor.Core.GCodes.FanControl;

namespace PostProcessor.Tests.Commands.FanControl;

[TestFixture]
public class FanOffCommand_Tests
{
    protected string Input = string.Empty;
    protected Lazy<FanOffCommand> _sut;
    protected FanOffCommand Subject => _sut.Value;

    public FanOffCommand_Tests()
        => _sut = new(() => new(new(Input)));

    // ==================== M107 with no parameters ====================
    public class When_parsing_M107_basic : FanOffCommand_Tests
    {
        public When_parsing_M107_basic() => Input = "M107";

        [Test]
        public void It_should_parse_successfully() => Subject.Should().NotBeNull();

        [Test]
        public void It_should_not_have_P_parameter() => Subject.P.Should().BeNull();

        [Test]
        public void It_should_generate_correct_human_readable_string()
            => Subject.ToHumanReadableString().Should().Be("Fan Off");
    }

    // ==================== M107 with fan selection (P parameter) ====================
    public class When_parsing_M107_P0 : FanOffCommand_Tests
    {
        public When_parsing_M107_P0() => Input = "M107 P0";

        [Test]
        public void It_should_parse_P_parameter_as_zero() => Subject.P.Should().Be(0);

        [Test]
        public void It_should_generate_correct_human_readable_string()
            => Subject.ToHumanReadableString().Should().Be("Fan P0 Off");
    }

    public class When_parsing_M107_P1 : FanOffCommand_Tests
    {
        public When_parsing_M107_P1() => Input = "M107 P1";

        [Test]
        public void It_should_parse_P_parameter() => Subject.P.Should().Be(1);

        [Test]
        public void It_should_generate_correct_human_readable_string()
            => Subject.ToHumanReadableString().Should().Be("Fan P1 Off");
    }

    public class When_parsing_M107_P2 : FanOffCommand_Tests
    {
        public When_parsing_M107_P2() => Input = "M107 P2";

        [Test]
        public void It_should_parse_P_parameter() => Subject.P.Should().Be(2);

        [Test]
        public void It_should_generate_correct_human_readable_string()
            => Subject.ToHumanReadableString().Should().Be("Fan P2 Off");
    }

    // ==================== M107 compact format ====================
    public class When_parsing_M107_compact_format : FanOffCommand_Tests
    {
        public When_parsing_M107_compact_format() => Input = "M107P1";

        [Test]
        public void It_should_parse_P_parameter() => Subject.P.Should().Be(1);

        [Test]
        public void It_should_generate_correct_human_readable_string()
            => Subject.ToHumanReadableString().Should().Be("Fan P1 Off");
    }

    // ==================== M107 with extra spacing ====================
    public class When_parsing_M107_with_extra_spaces : FanOffCommand_Tests
    {
        public When_parsing_M107_with_extra_spaces() => Input = "M107  ";

        [Test]
        public void It_should_parse_successfully() => Subject.Should().NotBeNull();

        [Test]
        public void It_should_not_have_P_parameter() => Subject.P.Should().BeNull();

        [Test]
        public void It_should_generate_correct_human_readable_string()
            => Subject.ToHumanReadableString().Should().Be("Fan Off");
    }

    public class When_parsing_M107_P_with_spaces : FanOffCommand_Tests
    {
        public When_parsing_M107_P_with_spaces() => Input = "M107  P1  ";

        [Test]
        public void It_should_parse_P_parameter() => Subject.P.Should().Be(1);

        [Test]
        public void It_should_generate_correct_human_readable_string()
            => Subject.ToHumanReadableString().Should().Be("Fan P1 Off");
    }

    // ==================== M107 with comments ====================
    public class When_parsing_M107_with_trailing_comment : FanOffCommand_Tests
    {
        public When_parsing_M107_with_trailing_comment() => Input = "M107 ; Turn off fan";

        [Test]
        public void It_should_parse_successfully() => Subject.Should().NotBeNull();

        [Test]
        public void It_should_not_have_P_parameter() => Subject.P.Should().BeNull();

        [Test]
        public void It_should_have_correct_original_statement()
            => Subject.OriginalStatement.Should().Be("M107 ; Turn off fan");
    }

    public class When_parsing_M107_P_with_comment : FanOffCommand_Tests
    {
        public When_parsing_M107_P_with_comment() => Input = "M107 P1 ; Turn off fan 1";

        [Test]
        public void It_should_parse_P_parameter() => Subject.P.Should().Be(1);

        [Test]
        public void It_should_have_correct_original_statement()
            => Subject.OriginalStatement.Should().Be("M107 P1 ; Turn off fan 1");

        [Test]
        public void It_should_generate_correct_human_readable_string()
            => Subject.ToHumanReadableString().Should().Be("Fan P1 Off");
    }

    // ==================== M107 with various fan indices ====================
    public class When_parsing_M107_with_multidigit_fan_index : FanOffCommand_Tests
    {
        public When_parsing_M107_with_multidigit_fan_index() => Input = "M107 P10";

        [Test]
        public void It_should_parse_P_parameter() => Subject.P.Should().Be(10);

        [Test]
        public void It_should_generate_correct_human_readable_string()
            => Subject.ToHumanReadableString().Should().Be("Fan P10 Off");
    }

    public class When_parsing_M107_with_fan_index_5 : FanOffCommand_Tests
    {
        public When_parsing_M107_with_fan_index_5() => Input = "M107 P5";

        [Test]
        public void It_should_parse_P_parameter() => Subject.P.Should().Be(5);

        [Test]
        public void It_should_generate_correct_human_readable_string()
            => Subject.ToHumanReadableString().Should().Be("Fan P5 Off");
    }

    // ==================== Command properties ====================
    public class When_checking_M107_command_properties : FanOffCommand_Tests
    {
        public When_checking_M107_command_properties() => Input = "M107";

        [Test]
        public void It_should_have_command_number_107() => Subject.CommandNumber.Should().Be(107);

        [Test]
        public void It_should_have_correct_original_statement() => Subject.OriginalStatement.Should().Be("M107");
    }

    public class When_checking_M107_P_command_properties : FanOffCommand_Tests
    {
        public When_checking_M107_P_command_properties() => Input = "M107 P1";

        [Test]
        public void It_should_have_command_number_107() => Subject.CommandNumber.Should().Be(107);

        [Test]
        public void It_should_have_correct_original_statement() => Subject.OriginalStatement.Should().Be("M107 P1");

        [Test]
        public void It_should_parse_P_parameter() => Subject.P.Should().Be(1);
    }

    // ==================== Edge cases ====================
    public class When_parsing_M107_with_only_semicolon : FanOffCommand_Tests
    {
        public When_parsing_M107_with_only_semicolon() => Input = "M107 ;";

        [Test]
        public void It_should_parse_successfully() => Subject.Should().NotBeNull();

        [Test]
        public void It_should_not_have_P_parameter() => Subject.P.Should().BeNull();
    }

    public class When_parsing_M107_with_P_and_comment_no_space : FanOffCommand_Tests
    {
        public When_parsing_M107_with_P_and_comment_no_space() => Input = "M107 P1; comment";

        [Test]
        public void It_should_parse_P_parameter() => Subject.P.Should().Be(1);

        [Test]
        public void It_should_have_correct_original_statement()
            => Subject.OriginalStatement.Should().Be("M107 P1; comment");
    }
}
