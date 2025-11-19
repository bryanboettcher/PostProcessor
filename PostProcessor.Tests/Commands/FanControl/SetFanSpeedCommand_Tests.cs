using System;
using FluentAssertions;
using NUnit.Framework;
using PostProcessor.Core.GCodes.Core;
using PostProcessor.Core.GCodes.FanControl;

namespace PostProcessor.Tests.Commands.FanControl;

[TestFixture]
public class SetFanSpeedCommand_Tests
{
    protected string Input = string.Empty;
    protected Lazy<SetFanSpeedCommand> _sut;
    protected SetFanSpeedCommand Subject => _sut.Value;

    public SetFanSpeedCommand_Tests()
        => _sut = new(() => new(new(Input)));

    // ==================== M106 with speed only ====================
    public class When_parsing_M106_with_speed_255 : SetFanSpeedCommand_Tests
    {
        public When_parsing_M106_with_speed_255() => Input = "M106 S255";

        [Test]
        public void It_should_parse_S_parameter() => Subject.S.Should().Be(255);

        [Test]
        public void It_should_not_have_P_parameter() => Subject.P.Should().BeNull();

        [Test]
        public void It_should_generate_correct_human_readable_string()
            => Subject.ToHumanReadableString().Should().Be("Set Fan to 255/255");
    }

    public class When_parsing_M106_with_speed_128 : SetFanSpeedCommand_Tests
    {
        public When_parsing_M106_with_speed_128() => Input = "M106 S128";

        [Test]
        public void It_should_parse_S_parameter() => Subject.S.Should().Be(128);

        [Test]
        public void It_should_not_have_P_parameter() => Subject.P.Should().BeNull();

        [Test]
        public void It_should_generate_correct_human_readable_string()
            => Subject.ToHumanReadableString().Should().Be("Set Fan to 128/255");
    }

    public class When_parsing_M106_with_speed_0 : SetFanSpeedCommand_Tests
    {
        public When_parsing_M106_with_speed_0() => Input = "M106 S0";

        [Test]
        public void It_should_parse_S_parameter_as_zero() => Subject.S.Should().Be(0);

        [Test]
        public void It_should_not_have_P_parameter() => Subject.P.Should().BeNull();

        [Test]
        public void It_should_generate_correct_human_readable_string()
            => Subject.ToHumanReadableString().Should().Be("Set Fan to 0/255");
    }

    public class When_parsing_M106_with_no_S_parameter : SetFanSpeedCommand_Tests
    {
        public When_parsing_M106_with_no_S_parameter() => Input = "M106";

        [Test]
        public void It_should_default_S_to_255() => Subject.S.Should().Be(255);

        [Test]
        public void It_should_not_have_P_parameter() => Subject.P.Should().BeNull();

        [Test]
        public void It_should_generate_correct_human_readable_string()
            => Subject.ToHumanReadableString().Should().Be("Set Fan to 255/255");
    }

    // ==================== M106 with fan selection (P parameter) ====================
    public class When_parsing_M106_with_specific_fan_and_speed : SetFanSpeedCommand_Tests
    {
        public When_parsing_M106_with_specific_fan_and_speed() => Input = "M106 P1 S200";

        [Test]
        public void It_should_parse_S_parameter() => Subject.S.Should().Be(200);

        [Test]
        public void It_should_parse_P_parameter() => Subject.P.Should().Be(1);

        [Test]
        public void It_should_generate_correct_human_readable_string()
            => Subject.ToHumanReadableString().Should().Be("Set Fan P1 to 200/255");
    }

    public class When_parsing_M106_P0 : SetFanSpeedCommand_Tests
    {
        public When_parsing_M106_P0() => Input = "M106 P0";

        [Test]
        public void It_should_parse_P_parameter_as_zero() => Subject.P.Should().Be(0);

        [Test]
        public void It_should_default_S_to_255() => Subject.S.Should().Be(255);

        [Test]
        public void It_should_generate_correct_human_readable_string()
            => Subject.ToHumanReadableString().Should().Be("Set Fan P0 to 255/255");
    }

    public class When_parsing_M106_P1 : SetFanSpeedCommand_Tests
    {
        public When_parsing_M106_P1() => Input = "M106 P1";

        [Test]
        public void It_should_parse_P_parameter() => Subject.P.Should().Be(1);

        [Test]
        public void It_should_default_S_to_255() => Subject.S.Should().Be(255);

        [Test]
        public void It_should_generate_correct_human_readable_string()
            => Subject.ToHumanReadableString().Should().Be("Set Fan P1 to 255/255");
    }

    public class When_parsing_M106_P2_S100 : SetFanSpeedCommand_Tests
    {
        public When_parsing_M106_P2_S100() => Input = "M106 P2 S100";

        [Test]
        public void It_should_parse_P_parameter() => Subject.P.Should().Be(2);

        [Test]
        public void It_should_parse_S_parameter() => Subject.S.Should().Be(100);

        [Test]
        public void It_should_generate_correct_human_readable_string()
            => Subject.ToHumanReadableString().Should().Be("Set Fan P2 to 100/255");
    }

    // ==================== M106 compact format ====================
    public class When_parsing_M106_compact_format : SetFanSpeedCommand_Tests
    {
        public When_parsing_M106_compact_format() => Input = "M106S200";

        [Test]
        public void It_should_parse_S_parameter() => Subject.S.Should().Be(200);

        [Test]
        public void It_should_not_have_P_parameter() => Subject.P.Should().BeNull();
    }

    public class When_parsing_M106_compact_with_fan : SetFanSpeedCommand_Tests
    {
        public When_parsing_M106_compact_with_fan() => Input = "M106P1S200";

        [Test]
        public void It_should_parse_P_parameter() => Subject.P.Should().Be(1);

        [Test]
        public void It_should_parse_S_parameter() => Subject.S.Should().Be(200);
    }

    // ==================== M106 with various speeds ====================
    public class When_parsing_M106_with_speed_1 : SetFanSpeedCommand_Tests
    {
        public When_parsing_M106_with_speed_1() => Input = "M106 S1";

        [Test]
        public void It_should_parse_S_parameter() => Subject.S.Should().Be(1);

        [Test]
        public void It_should_generate_correct_human_readable_string()
            => Subject.ToHumanReadableString().Should().Be("Set Fan to 1/255");
    }

    public class When_parsing_M106_with_speed_50 : SetFanSpeedCommand_Tests
    {
        public When_parsing_M106_with_speed_50() => Input = "M106 S50";

        [Test]
        public void It_should_parse_S_parameter() => Subject.S.Should().Be(50);

        [Test]
        public void It_should_generate_correct_human_readable_string()
            => Subject.ToHumanReadableString().Should().Be("Set Fan to 50/255");
    }

    public class When_parsing_M106_with_speed_200 : SetFanSpeedCommand_Tests
    {
        public When_parsing_M106_with_speed_200() => Input = "M106 S200";

        [Test]
        public void It_should_parse_S_parameter() => Subject.S.Should().Be(200);

        [Test]
        public void It_should_generate_correct_human_readable_string()
            => Subject.ToHumanReadableString().Should().Be("Set Fan to 200/255");
    }

    // ==================== M106 with extra spacing ====================
    public class When_parsing_M106_with_extra_spaces : SetFanSpeedCommand_Tests
    {
        public When_parsing_M106_with_extra_spaces() => Input = "M106  S200  ";

        [Test]
        public void It_should_parse_S_parameter() => Subject.S.Should().Be(200);

        [Test]
        public void It_should_not_have_P_parameter() => Subject.P.Should().BeNull();
    }

    public class When_parsing_M106_with_spaces_between_params : SetFanSpeedCommand_Tests
    {
        public When_parsing_M106_with_spaces_between_params() => Input = "M106 P1  S150";

        [Test]
        public void It_should_parse_P_parameter() => Subject.P.Should().Be(1);

        [Test]
        public void It_should_parse_S_parameter() => Subject.S.Should().Be(150);
    }

    // ==================== M106 with comments ====================
    public class When_parsing_M106_with_trailing_comment : SetFanSpeedCommand_Tests
    {
        public When_parsing_M106_with_trailing_comment() => Input = "M106 S200 ; Turn on fan";

        [Test]
        public void It_should_parse_S_parameter() => Subject.S.Should().Be(200);

        [Test]
        public void It_should_have_correct_original_statement()
            => Subject.OriginalStatement.Should().Be("M106 S200 ; Turn on fan");
    }

    public class When_parsing_M106_P_and_S_with_comment : SetFanSpeedCommand_Tests
    {
        public When_parsing_M106_P_and_S_with_comment() => Input = "M106 P1 S100 ; Fan 1 at 100";

        [Test]
        public void It_should_parse_P_parameter() => Subject.P.Should().Be(1);

        [Test]
        public void It_should_parse_S_parameter() => Subject.S.Should().Be(100);

        [Test]
        public void It_should_have_correct_original_statement()
            => Subject.OriginalStatement.Should().Be("M106 P1 S100 ; Fan 1 at 100");
    }

    // ==================== M106 parameter order variations ====================
    public class When_parsing_M106_with_S_before_P : SetFanSpeedCommand_Tests
    {
        public When_parsing_M106_with_S_before_P() => Input = "M106 S150 P1";

        [Test]
        public void It_should_parse_S_parameter() => Subject.S.Should().Be(150);

        [Test]
        public void It_should_parse_P_parameter() => Subject.P.Should().Be(1);
    }

    public class When_parsing_M106_with_multidigit_fan_index : SetFanSpeedCommand_Tests
    {
        public When_parsing_M106_with_multidigit_fan_index() => Input = "M106 P10 S180";

        [Test]
        public void It_should_parse_P_parameter() => Subject.P.Should().Be(10);

        [Test]
        public void It_should_parse_S_parameter() => Subject.S.Should().Be(180);

        [Test]
        public void It_should_generate_correct_human_readable_string()
            => Subject.ToHumanReadableString().Should().Be("Set Fan P10 to 180/255");
    }

    // ==================== Command properties ====================
    public class When_checking_M106_command_properties : SetFanSpeedCommand_Tests
    {
        public When_checking_M106_command_properties() => Input = "M106 S200";

        [Test]
        public void It_should_have_command_number_106() => Subject.CommandNumber.Should().Be(106);

        [Test]
        public void It_should_have_correct_original_statement() => Subject.OriginalStatement.Should().Be("M106 S200");
    }

    public class When_checking_M106_with_P_command_properties : SetFanSpeedCommand_Tests
    {
        public When_checking_M106_with_P_command_properties() => Input = "M106 P1 S255";

        [Test]
        public void It_should_have_command_number_106() => Subject.CommandNumber.Should().Be(106);

        [Test]
        public void It_should_have_correct_original_statement() => Subject.OriginalStatement.Should().Be("M106 P1 S255");
    }
}
