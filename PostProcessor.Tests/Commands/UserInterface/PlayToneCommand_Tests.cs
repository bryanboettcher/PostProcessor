using System;
using FluentAssertions;
using NUnit.Framework;
using PostProcessor.Core.GCodes.Core;
using PostProcessor.Core.GCodes.UserInterface;

namespace PostProcessor.Tests.Commands.UserInterface;

[TestFixture]
public class PlayToneCommand_Tests
{
    protected string Input = string.Empty;
    protected Lazy<PlayToneCommand> _sut;
    protected PlayToneCommand Subject => _sut.Value;

    public PlayToneCommand_Tests()
        => _sut = new(() => new(new ExtendedCommandGCode(Input)));

    // ==================== S parameter only (frequency) ====================
    public class When_parsing_M300_with_only_S_parameter : PlayToneCommand_Tests
    {
        public When_parsing_M300_with_only_S_parameter() => Input = "M300 S440";

        [Test]
        public void It_should_parse_S_frequency()
            => Subject.S.Should().Be(440);

        [Test]
        public void It_should_not_have_P_parameter()
            => Subject.P.Should().BeNull();

        [Test]
        public void It_should_generate_correct_human_readable_string()
            => Subject.ToHumanReadableString().Should().Be("(ui) Play Tone: 440Hz");

        [Test]
        public void It_should_preserve_command_number()
            => Subject.CommandNumber.Should().Be(300);
    }

    public class When_parsing_M300_with_S_standard_beep : PlayToneCommand_Tests
    {
        public When_parsing_M300_with_S_standard_beep() => Input = "M300 S1000";

        [Test]
        public void It_should_parse_standard_beep_frequency()
            => Subject.S.Should().Be(1000);

        [Test]
        public void It_should_generate_human_readable_with_frequency()
            => Subject.ToHumanReadableString().Should().Be("(ui) Play Tone: 1000Hz");
    }

    public class When_parsing_M300_with_S_low_frequency : PlayToneCommand_Tests
    {
        public When_parsing_M300_with_S_low_frequency() => Input = "M300 S20";

        [Test]
        public void It_should_parse_low_frequency()
            => Subject.S.Should().Be(20);

        [Test]
        public void It_should_show_low_frequency_in_human_readable()
            => Subject.ToHumanReadableString().Should().Be("(ui) Play Tone: 20Hz");
    }

    public class When_parsing_M300_with_S_high_frequency : PlayToneCommand_Tests
    {
        public When_parsing_M300_with_S_high_frequency() => Input = "M300 S20000";

        [Test]
        public void It_should_parse_high_frequency()
            => Subject.S.Should().Be(20000);

        [Test]
        public void It_should_show_high_frequency_in_human_readable()
            => Subject.ToHumanReadableString().Should().Be("(ui) Play Tone: 20000Hz");
    }

    public class When_parsing_M300_with_S_middle_C : PlayToneCommand_Tests
    {
        public When_parsing_M300_with_S_middle_C() => Input = "M300 S262";

        [Test]
        public void It_should_parse_middle_C_frequency()
            => Subject.S.Should().Be(262);
    }

    // ==================== P parameter only (duration) ====================
    public class When_parsing_M300_with_only_P_parameter : PlayToneCommand_Tests
    {
        public When_parsing_M300_with_only_P_parameter() => Input = "M300 P200";

        [Test]
        public void It_should_parse_P_duration()
            => Subject.P.Should().Be(200);

        [Test]
        public void It_should_not_have_S_parameter()
            => Subject.S.Should().BeNull();

        [Test]
        public void It_should_generate_correct_human_readable_string()
            => Subject.ToHumanReadableString().Should().Be("(ui) Play Tone: 200ms");
    }

    public class When_parsing_M300_with_P_brief_beep : PlayToneCommand_Tests
    {
        public When_parsing_M300_with_P_brief_beep() => Input = "M300 P50";

        [Test]
        public void It_should_parse_brief_duration()
            => Subject.P.Should().Be(50);

        [Test]
        public void It_should_show_brief_duration_in_human_readable()
            => Subject.ToHumanReadableString().Should().Be("(ui) Play Tone: 50ms");
    }

    public class When_parsing_M300_with_P_long_beep : PlayToneCommand_Tests
    {
        public When_parsing_M300_with_P_long_beep() => Input = "M300 P5000";

        [Test]
        public void It_should_parse_long_duration()
            => Subject.P.Should().Be(5000);

        [Test]
        public void It_should_show_long_duration_in_human_readable()
            => Subject.ToHumanReadableString().Should().Be("(ui) Play Tone: 5000ms");
    }

    public class When_parsing_M300_with_P_one_millisecond : PlayToneCommand_Tests
    {
        public When_parsing_M300_with_P_one_millisecond() => Input = "M300 P1";

        [Test]
        public void It_should_parse_one_millisecond()
            => Subject.P.Should().Be(1);
    }

    // ==================== Both S and P parameters ====================
    public class When_parsing_M300_with_both_S_and_P : PlayToneCommand_Tests
    {
        public When_parsing_M300_with_both_S_and_P() => Input = "M300 S1000 P500";

        [Test]
        public void It_should_parse_S_frequency()
            => Subject.S.Should().Be(1000);

        [Test]
        public void It_should_parse_P_duration()
            => Subject.P.Should().Be(500);

        [Test]
        public void It_should_generate_correct_human_readable_string()
            => Subject.ToHumanReadableString().Should().Be("(ui) Play Tone: 1000Hz for 500ms");
    }

    public class When_parsing_M300_with_A_note_for_quarter_second : PlayToneCommand_Tests
    {
        public When_parsing_M300_with_A_note_for_quarter_second() => Input = "M300 S440 P250";

        [Test]
        public void It_should_parse_both_parameters()
        {
            Subject.S.Should().Be(440);
            Subject.P.Should().Be(250);
        }

        [Test]
        public void It_should_generate_complete_human_readable_string()
            => Subject.ToHumanReadableString().Should().Be("(ui) Play Tone: 440Hz for 250ms");
    }

    public class When_parsing_M300_with_parameters_in_reverse_order : PlayToneCommand_Tests
    {
        public When_parsing_M300_with_parameters_in_reverse_order() => Input = "M300 P300 S800";

        [Test]
        public void It_should_parse_parameters_regardless_of_order()
        {
            Subject.S.Should().Be(800);
            Subject.P.Should().Be(300);
        }

        [Test]
        public void It_should_generate_correct_human_readable_string()
            => Subject.ToHumanReadableString().Should().Be("(ui) Play Tone: 800Hz for 300ms");
    }

    public class When_parsing_M300_with_both_parameters_zero : PlayToneCommand_Tests
    {
        public When_parsing_M300_with_both_parameters_zero() => Input = "M300 S0 P0";

        [Test]
        public void It_should_parse_zero_frequency()
            => Subject.S.Should().Be(0);

        [Test]
        public void It_should_parse_zero_duration()
            => Subject.P.Should().Be(0);

        [Test]
        public void It_should_generate_human_readable_with_zeros()
            => Subject.ToHumanReadableString().Should().Be("(ui) Play Tone: 0Hz for 0ms");
    }

    // ==================== Compact format (no spaces) ====================
    public class When_parsing_M300_compact_format : PlayToneCommand_Tests
    {
        public When_parsing_M300_compact_format() => Input = "M300S440P200";

        [Test]
        public void It_should_parse_compact_format()
        {
            Subject.S.Should().Be(440);
            Subject.P.Should().Be(200);
        }

        [Test]
        public void It_should_generate_correct_human_readable_string()
            => Subject.ToHumanReadableString().Should().Be("(ui) Play Tone: 440Hz for 200ms");
    }

    public class When_parsing_M300_compact_S_only : PlayToneCommand_Tests
    {
        public When_parsing_M300_compact_S_only() => Input = "M300S1000";

        [Test]
        public void It_should_parse_compact_frequency()
            => Subject.S.Should().Be(1000);

        [Test]
        public void It_should_not_have_P_parameter()
            => Subject.P.Should().BeNull();
    }

    public class When_parsing_M300_compact_P_only : PlayToneCommand_Tests
    {
        public When_parsing_M300_compact_P_only() => Input = "M300P500";

        [Test]
        public void It_should_parse_compact_duration()
            => Subject.P.Should().Be(500);

        [Test]
        public void It_should_not_have_S_parameter()
            => Subject.S.Should().BeNull();
    }

    // ==================== Trailing comment handling ====================
    public class When_parsing_M300_with_trailing_comment : PlayToneCommand_Tests
    {
        public When_parsing_M300_with_trailing_comment() => Input = "M300 S440 P200 ; completion beep";

        [Test]
        public void It_should_parse_parameters_before_comment()
        {
            Subject.S.Should().Be(440);
            Subject.P.Should().Be(200);
        }

        [Test]
        public void It_should_generate_correct_human_readable_string()
            => Subject.ToHumanReadableString().Should().Be("(ui) Play Tone: 440Hz for 200ms");
    }

    public class When_parsing_M300_with_inline_comment : PlayToneCommand_Tests
    {
        public When_parsing_M300_with_inline_comment() => Input = "M300 S1000 ; alert tone";

        [Test]
        public void It_should_parse_S_before_comment()
            => Subject.S.Should().Be(1000);

        [Test]
        public void It_should_ignore_comment_content()
            => Subject.ToHumanReadableString().Should().Be("(ui) Play Tone: 1000Hz");
    }

    // ==================== Case insensitivity ====================
    public class When_parsing_lowercase_m300 : PlayToneCommand_Tests
    {
        public When_parsing_lowercase_m300() => Input = "m300 s440";

        [Test]
        public void It_should_parse_lowercase_command()
            => Subject.S.Should().Be(440);

        [Test]
        public void It_should_generate_correct_human_readable_string()
            => Subject.ToHumanReadableString().Should().Be("(ui) Play Tone: 440Hz");
    }

    public class When_parsing_mixed_case_parameters : PlayToneCommand_Tests
    {
        public When_parsing_mixed_case_parameters() => Input = "M300 s800 P300";

        [Test]
        public void It_should_parse_mixed_case_parameters()
        {
            Subject.S.Should().Be(800);
            Subject.P.Should().Be(300);
        }
    }

    // ==================== No parameters (default beep) ====================
    public class When_parsing_M300_with_no_parameters : PlayToneCommand_Tests
    {
        public When_parsing_M300_with_no_parameters() => Input = "M300";

        [Test]
        public void It_should_not_have_S_parameter()
            => Subject.S.Should().BeNull();

        [Test]
        public void It_should_not_have_P_parameter()
            => Subject.P.Should().BeNull();

        [Test]
        public void It_should_generate_human_readable_for_default_beep()
            => Subject.ToHumanReadableString().Should().Be("(ui) Play Tone: default beep");

        [Test]
        public void It_should_preserve_command_number()
            => Subject.CommandNumber.Should().Be(300);
    }

    // ==================== Invalid parameters (should be ignored) ====================
    public class When_parsing_M300_with_invalid_S_value : PlayToneCommand_Tests
    {
        public When_parsing_M300_with_invalid_S_value() => Input = "M300 P200 S-invalid";

        [Test]
        public void It_should_parse_valid_P_parameter()
            => Subject.P.Should().Be(200);

        [Test]
        public void It_should_not_parse_invalid_S_parameter()
            => Subject.S.Should().BeNull();

        [Test]
        public void It_should_generate_human_readable_with_only_duration()
            => Subject.ToHumanReadableString().Should().Be("(ui) Play Tone: 200ms");
    }

    public class When_parsing_M300_with_invalid_P_value : PlayToneCommand_Tests
    {
        public When_parsing_M300_with_invalid_P_value() => Input = "M300 S440 PXYZ";

        [Test]
        public void It_should_parse_valid_S_parameter()
            => Subject.S.Should().Be(440);

        [Test]
        public void It_should_not_parse_invalid_P_parameter()
            => Subject.P.Should().BeNull();

        [Test]
        public void It_should_generate_human_readable_with_only_frequency()
            => Subject.ToHumanReadableString().Should().Be("(ui) Play Tone: 440Hz");
    }

    public class When_parsing_M300_with_both_invalid_parameters : PlayToneCommand_Tests
    {
        public When_parsing_M300_with_both_invalid_parameters() => Input = "M300 SABC PDEF";

        [Test]
        public void It_should_not_parse_invalid_S_parameter()
            => Subject.S.Should().BeNull();

        [Test]
        public void It_should_not_parse_invalid_P_parameter()
            => Subject.P.Should().BeNull();

        [Test]
        public void It_should_generate_default_beep_human_readable()
            => Subject.ToHumanReadableString().Should().Be("(ui) Play Tone: default beep");
    }

    // ==================== Preserve original statement ====================
    public class When_parsing_M300_preserves_original_statement : PlayToneCommand_Tests
    {
        public When_parsing_M300_preserves_original_statement() => Input = "M300 S440 P200";

        [Test]
        public void It_should_preserve_original_statement()
            => Subject.OriginalStatement.Should().Be("M300 S440 P200");
    }

    public class When_parsing_M300_preserves_compact_original : PlayToneCommand_Tests
    {
        public When_parsing_M300_preserves_compact_original() => Input = "M300S1000P500";

        [Test]
        public void It_should_preserve_compact_format_original()
            => Subject.OriginalStatement.Should().Be("M300S1000P500");
    }

    // ==================== Whitespace handling ====================
    public class When_parsing_M300_with_extra_spaces : PlayToneCommand_Tests
    {
        public When_parsing_M300_with_extra_spaces() => Input = "M300   S440   P200";

        [Test]
        public void It_should_parse_despite_extra_spaces()
        {
            Subject.S.Should().Be(440);
            Subject.P.Should().Be(200);
        }
    }

    public class When_parsing_M300_with_tabs : PlayToneCommand_Tests
    {
        public When_parsing_M300_with_tabs() => Input = "M300\tS440\tP200";

        [Test]
        public void It_should_parse_despite_tabs()
        {
            Subject.S.Should().Be(440);
            Subject.P.Should().Be(200);
        }
    }

    // ==================== Human readable string edge cases ====================
    public class When_formatting_human_readable_with_all_parameters : PlayToneCommand_Tests
    {
        public When_formatting_human_readable_with_all_parameters() => Input = "M300 S2000 P1000";

        [Test]
        public void It_should_format_complete_readable_string()
        {
            var readable = Subject.ToHumanReadableString();
            readable.Should().Contain("2000Hz")
                .And.Contain("for")
                .And.Contain("1000ms");
        }

        [Test]
        public void It_should_include_ui_prefix()
            => Subject.ToHumanReadableString().Should().StartWith("(ui)");
    }

    public class When_formatting_human_readable_default_beep : PlayToneCommand_Tests
    {
        public When_formatting_human_readable_default_beep() => Input = "M300";

        [Test]
        public void It_should_show_default_beep_text()
            => Subject.ToHumanReadableString().Should().Contain("default beep");

        [Test]
        public void It_should_include_ui_prefix()
            => Subject.ToHumanReadableString().Should().StartWith("(ui)");
    }

    // ==================== Realistic musical examples ====================
    public class When_parsing_M300_with_C_note : PlayToneCommand_Tests
    {
        public When_parsing_M300_with_C_note() => Input = "M300 S262 P250";

        [Test]
        public void It_should_parse_C_note_frequency()
            => Subject.S.Should().Be(262);

        [Test]
        public void It_should_parse_quarter_note_duration()
            => Subject.P.Should().Be(250);
    }

    public class When_parsing_M300_with_E_note : PlayToneCommand_Tests
    {
        public When_parsing_M300_with_E_note() => Input = "M300 S330 P250";

        [Test]
        public void It_should_parse_E_note_frequency()
            => Subject.S.Should().Be(330);
    }

    public class When_parsing_M300_with_G_note : PlayToneCommand_Tests
    {
        public When_parsing_M300_with_G_note() => Input = "M300 S392 P250";

        [Test]
        public void It_should_parse_G_note_frequency()
            => Subject.S.Should().Be(392);
    }

    // ==================== Extreme values ====================
    public class When_parsing_M300_with_very_large_frequency : PlayToneCommand_Tests
    {
        public When_parsing_M300_with_very_large_frequency() => Input = "M300 S99999";

        [Test]
        public void It_should_parse_large_frequency()
            => Subject.S.Should().Be(99999);
    }

    public class When_parsing_M300_with_very_large_duration : PlayToneCommand_Tests
    {
        public When_parsing_M300_with_very_large_duration() => Input = "M300 P99999";

        [Test]
        public void It_should_parse_large_duration()
            => Subject.P.Should().Be(99999);
    }
}
