using System;
using FluentAssertions;
using NUnit.Framework;
using PostProcessor.Core.GCodes.Core;
using PostProcessor.Core.GCodes.Status;

namespace PostProcessor.Tests.Commands.Status;

[TestFixture]
public class GetFirmwareInfoCommand_Tests
{
    protected string Input = string.Empty;
    protected Lazy<GetFirmwareInfoCommand> _sut;
    protected GetFirmwareInfoCommand Subject => _sut.Value;

    public GetFirmwareInfoCommand_Tests()
        => _sut = new(() => new(new(Input)));

    public class When_parsing_M115 : GetFirmwareInfoCommand_Tests
    {
        public When_parsing_M115() => Input = "M115";

        [Test]
        public void It_should_parse_successfully()
            => Subject.Should().NotBeNull();

        [Test]
        public void It_should_have_correct_command_number()
            => Subject.CommandNumber.Should().Be(115);

        [Test]
        public void It_should_have_correct_original_statement()
            => Subject.OriginalStatement.Should().Be("M115");

        [Test]
        public void It_should_generate_correct_human_readable_string()
            => Subject.ToHumanReadableString().Should().Be("Get Firmware Info");
    }

    public class When_parsing_M115_with_spaces : GetFirmwareInfoCommand_Tests
    {
        public When_parsing_M115_with_spaces() => Input = "M115  ";

        [Test]
        public void It_should_parse_successfully()
            => Subject.Should().NotBeNull();

        [Test]
        public void It_should_have_correct_command_number()
            => Subject.CommandNumber.Should().Be(115);

        [Test]
        public void It_should_have_correct_original_statement()
            => Subject.OriginalStatement.Should().Be("M115  ");
    }

    public class When_parsing_M115_with_comment : GetFirmwareInfoCommand_Tests
    {
        public When_parsing_M115_with_comment() => Input = "M115 ; get firmware info";

        [Test]
        public void It_should_parse_successfully()
            => Subject.Should().NotBeNull();

        [Test]
        public void It_should_have_correct_command_number()
            => Subject.CommandNumber.Should().Be(115);

        [Test]
        public void It_should_have_correct_original_statement()
            => Subject.OriginalStatement.Should().Be("M115 ; get firmware info");

        [Test]
        public void It_should_generate_correct_human_readable_string()
            => Subject.ToHumanReadableString().Should().Be("Get Firmware Info");
    }
}
