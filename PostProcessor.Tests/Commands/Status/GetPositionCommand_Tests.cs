using System;
using FluentAssertions;
using NUnit.Framework;
using PostProcessor.Core.GCodes.Core;
using PostProcessor.Core.GCodes.Status;

namespace PostProcessor.Tests.Commands.Status;

[TestFixture]
public class GetPositionCommand_Tests
{
    protected string Input = string.Empty;
    protected Lazy<GetPositionCommand> _sut;
    protected GetPositionCommand Subject => _sut.Value;

    public GetPositionCommand_Tests()
        => _sut = new(() => new(new(Input)));

    public class When_parsing_M114 : GetPositionCommand_Tests
    {
        public When_parsing_M114() => Input = "M114";

        [Test]
        public void It_should_parse_successfully()
            => Subject.Should().NotBeNull();

        [Test]
        public void It_should_have_correct_command_number()
            => Subject.CommandNumber.Should().Be(114);

        [Test]
        public void It_should_have_correct_original_statement()
            => Subject.OriginalStatement.Should().Be("M114");

        [Test]
        public void It_should_generate_correct_human_readable_string()
            => Subject.ToHumanReadableString().Should().Be("Get Position");
    }

    public class When_parsing_M114_with_spaces : GetPositionCommand_Tests
    {
        public When_parsing_M114_with_spaces() => Input = "M114  ";

        [Test]
        public void It_should_parse_successfully()
            => Subject.Should().NotBeNull();

        [Test]
        public void It_should_have_correct_command_number()
            => Subject.CommandNumber.Should().Be(114);

        [Test]
        public void It_should_have_correct_original_statement()
            => Subject.OriginalStatement.Should().Be("M114  ");
    }

    public class When_parsing_M114_with_comment : GetPositionCommand_Tests
    {
        public When_parsing_M114_with_comment() => Input = "M114 ; check position";

        [Test]
        public void It_should_parse_successfully()
            => Subject.Should().NotBeNull();

        [Test]
        public void It_should_have_correct_command_number()
            => Subject.CommandNumber.Should().Be(114);

        [Test]
        public void It_should_have_correct_original_statement()
            => Subject.OriginalStatement.Should().Be("M114 ; check position");

        [Test]
        public void It_should_generate_correct_human_readable_string()
            => Subject.ToHumanReadableString().Should().Be("Get Position");
    }
}
