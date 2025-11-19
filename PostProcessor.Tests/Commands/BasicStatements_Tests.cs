using System;
using FluentAssertions;
using NUnit.Framework;
using PostProcessor.Core.GCodes;
using PostProcessor.Core.GCodes.Configuration;
using PostProcessor.Core.GCodes.Core;

namespace PostProcessor.Tests.Commands;

[TestFixture]
public class GCodeBlankLine_Tests
{
    protected Lazy<GCodeBlankLine> _sut;
    protected GCodeBlankLine Subject => _sut.Value;

    public GCodeBlankLine_Tests()
        => _sut = new(() => new());

    #region GCodeBlankLine Tests

    public class When_creating_blank_line : GCodeBlankLine_Tests
    {
        [Test]
        public void It_should_create_statement()
            => Subject.Should().NotBeNull();

        [Test]
        public void It_should_have_empty_original_statement()
            => Subject.OriginalStatement.Should().BeEmpty();

        [Test]
        public void It_should_have_human_readable_string()
            => Subject.ToHumanReadableString().Should().Be("(blank)");
    }

    #endregion
}

[TestFixture]
public class GCodeComment_Tests
{
    protected string Input = string.Empty;
    protected Lazy<GCodeComment> _sut;
    protected GCodeComment Subject => _sut.Value;

    public GCodeComment_Tests()
        => _sut = new(() => new(Input));

    #region GCodeComment Tests

    public class When_parsing_comment_with_leading_semicolon : GCodeComment_Tests
    {
        public When_parsing_comment_with_leading_semicolon() => Input = "; This is a comment";

        [Test]
        public void It_should_create_statement()
            => Subject.Should().NotBeNull();

        [Test]
        public void It_should_preserve_original_statement()
            => Subject.OriginalStatement.Should().Be("; This is a comment");

        [Test]
        public void It_should_have_human_readable_string()
            => Subject.ToHumanReadableString().Should().Be("(comment) This is a comment");
    }

    public class When_parsing_comment_with_leading_spaces : GCodeComment_Tests
    {
        public When_parsing_comment_with_leading_spaces() => Input = "  ; Comment with spaces";

        [Test]
        public void It_should_preserve_original_statement()
            => Subject.OriginalStatement.Should().Be("  ; Comment with spaces");

        [Test]
        public void It_should_have_human_readable_string()
            => Subject.ToHumanReadableString().Should().Be("(comment) Comment with spaces");
    }

    public class When_parsing_comment_with_complex_text : GCodeComment_Tests
    {
        public When_parsing_comment_with_complex_text() => Input = "; Tool change from T0 to T1 (0.4mm nozzle)";

        [Test]
        public void It_should_preserve_original_statement()
            => Subject.OriginalStatement.Should().Be("; Tool change from T0 to T1 (0.4mm nozzle)");

        [Test]
        public void It_should_have_human_readable_string()
            => Subject.ToHumanReadableString().Should().Be("(comment) Tool change from T0 to T1 (0.4mm nozzle)");
    }

    public class When_parsing_comment_with_only_semicolon : GCodeComment_Tests
    {
        public When_parsing_comment_with_only_semicolon() => Input = ";";

        [Test]
        public void It_should_preserve_original_statement()
            => Subject.OriginalStatement.Should().Be(";");

        [Test]
        public void It_should_have_empty_comment_text_in_human_readable_string()
            => Subject.ToHumanReadableString().Should().Be("(comment) ");
    }

    #endregion
}

[TestFixture]
public class UnknownGCodeStatement_Tests
{
    protected string Input = string.Empty;
    protected Lazy<UnknownGCodeStatement> _sut;
    protected UnknownGCodeStatement Subject => _sut.Value;

    public UnknownGCodeStatement_Tests()
        => _sut = new(() => new(Input));

    #region UnknownGCodeStatement Tests

    public class When_parsing_unknown_command : UnknownGCodeStatement_Tests
    {
        public When_parsing_unknown_command() => Input = "X999 Y888";

        [Test]
        public void It_should_create_statement()
            => Subject.Should().NotBeNull();

        [Test]
        public void It_should_preserve_original_statement()
            => Subject.OriginalStatement.Should().Be("X999 Y888");

        [Test]
        public void It_should_have_human_readable_string_with_unknown_indicator()
            => Subject.ToHumanReadableString().Should().Be("(UNKNOWN) X999 Y888");
    }

    public class When_parsing_unknown_command_with_random_text : UnknownGCodeStatement_Tests
    {
        public When_parsing_unknown_command_with_random_text() => Input = "INVALID COMMAND DATA";

        [Test]
        public void It_should_preserve_original_statement()
            => Subject.OriginalStatement.Should().Be("INVALID COMMAND DATA");

        [Test]
        public void It_should_have_human_readable_string_with_unknown_indicator()
            => Subject.ToHumanReadableString().Should().Be("(UNKNOWN) INVALID COMMAND DATA");
    }

    public class When_parsing_unknown_command_with_numbers : UnknownGCodeStatement_Tests
    {
        public When_parsing_unknown_command_with_numbers() => Input = "Q10 R5 Z2.5";

        [Test]
        public void It_should_preserve_original_statement()
            => Subject.OriginalStatement.Should().Be("Q10 R5 Z2.5");

        [Test]
        public void It_should_have_human_readable_string_with_unknown_indicator()
            => Subject.ToHumanReadableString().Should().Be("(UNKNOWN) Q10 R5 Z2.5");
    }

    #endregion
}

[TestFixture]
public class GCodeToolCommand_Tests
{
    protected string Input = string.Empty;
    protected Lazy<GCodeToolCommand> _sut;
    protected GCodeToolCommand Subject => _sut.Value;

    public GCodeToolCommand_Tests()
        => _sut = new(() => new(Input));

    #region GCodeToolCommand Tests

    public class When_parsing_tool_command_T0 : GCodeToolCommand_Tests
    {
        public When_parsing_tool_command_T0() => Input = "T0";

        [Test]
        public void It_should_create_statement()
            => Subject.Should().NotBeNull();

        [Test]
        public void It_should_preserve_original_statement()
            => Subject.OriginalStatement.Should().Be("T0");

        [Test]
        public void It_should_have_correct_tool_number()
            => Subject.ToolNumber.Should().Be(0);

        [Test]
        public void It_should_have_human_readable_string()
            => Subject.ToHumanReadableString().Should().Be("(toolchange) 0");
    }

    public class When_parsing_tool_command_T1 : GCodeToolCommand_Tests
    {
        public When_parsing_tool_command_T1() => Input = "T1";

        [Test]
        public void It_should_preserve_original_statement()
            => Subject.OriginalStatement.Should().Be("T1");

        [Test]
        public void It_should_have_correct_tool_number()
            => Subject.ToolNumber.Should().Be(1);

        [Test]
        public void It_should_have_human_readable_string()
            => Subject.ToHumanReadableString().Should().Be("(toolchange) 1");
    }

    public class When_parsing_tool_command_T10 : GCodeToolCommand_Tests
    {
        public When_parsing_tool_command_T10() => Input = "T10";

        [Test]
        public void It_should_preserve_original_statement()
            => Subject.OriginalStatement.Should().Be("T10");

        [Test]
        public void It_should_have_correct_tool_number()
            => Subject.ToolNumber.Should().Be(10);

        [Test]
        public void It_should_have_human_readable_string()
            => Subject.ToHumanReadableString().Should().Be("(toolchange) 10");
    }

    public class When_parsing_tool_command_with_spaces : GCodeToolCommand_Tests
    {
        public When_parsing_tool_command_with_spaces() => Input = "T5 ";

        [Test]
        public void It_should_preserve_original_statement()
            => Subject.OriginalStatement.Should().Be("T5 ");

        [Test]
        public void It_should_have_correct_tool_number()
            => Subject.ToolNumber.Should().Be(5);

        [Test]
        public void It_should_have_human_readable_string()
            => Subject.ToHumanReadableString().Should().Be("(toolchange) 5");
    }

    #endregion
}
