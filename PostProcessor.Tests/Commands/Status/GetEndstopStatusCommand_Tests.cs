using System;
using FluentAssertions;
using NUnit.Framework;
using PostProcessor.Core.GCodes.Core;
using PostProcessor.Core.GCodes.Status;

namespace PostProcessor.Tests.Commands.Status;

[TestFixture]
public class GetEndstopStatusCommand_Tests
{
    protected string Input = string.Empty;
    protected Lazy<GetEndstopStatusCommand> _sut;
    protected GetEndstopStatusCommand Subject => _sut.Value;

    public GetEndstopStatusCommand_Tests()
        => _sut = new(() => new(new(Input)));

    public class When_parsing_M119 : GetEndstopStatusCommand_Tests
    {
        public When_parsing_M119() => Input = "M119";

        [Test]
        public void It_should_parse_successfully()
            => Subject.Should().NotBeNull();

        [Test]
        public void It_should_have_correct_command_number()
            => Subject.CommandNumber.Should().Be(119);

        [Test]
        public void It_should_have_correct_original_statement()
            => Subject.OriginalStatement.Should().Be("M119");

        [Test]
        public void It_should_generate_correct_human_readable_string()
            => Subject.ToHumanReadableString().Should().Be("Get Endstop Status");
    }

    public class When_parsing_M119_with_spaces : GetEndstopStatusCommand_Tests
    {
        public When_parsing_M119_with_spaces() => Input = "M119  ";

        [Test]
        public void It_should_parse_successfully()
            => Subject.Should().NotBeNull();

        [Test]
        public void It_should_have_correct_command_number()
            => Subject.CommandNumber.Should().Be(119);

        [Test]
        public void It_should_have_correct_original_statement()
            => Subject.OriginalStatement.Should().Be("M119  ");
    }

    public class When_parsing_M119_with_comment : GetEndstopStatusCommand_Tests
    {
        public When_parsing_M119_with_comment() => Input = "M119 ; check endstops";

        [Test]
        public void It_should_parse_successfully()
            => Subject.Should().NotBeNull();

        [Test]
        public void It_should_have_correct_command_number()
            => Subject.CommandNumber.Should().Be(119);

        [Test]
        public void It_should_have_correct_original_statement()
            => Subject.OriginalStatement.Should().Be("M119 ; check endstops");

        [Test]
        public void It_should_generate_correct_human_readable_string()
            => Subject.ToHumanReadableString().Should().Be("Get Endstop Status");
    }
}
