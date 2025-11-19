using System;
using FluentAssertions;
using NUnit.Framework;
using PostProcessor.Core.GCodes.Core;
using PostProcessor.Core.GCodes.UserInterface;

namespace PostProcessor.Tests.Commands.UserInterface;

[TestFixture]
public class SetPrintProgressCommand_Tests
{
    protected string Input = string.Empty;
    protected Lazy<SetPrintProgressCommand> _sut;
    protected SetPrintProgressCommand Subject => _sut.Value;

    public SetPrintProgressCommand_Tests()
        => _sut = new(() => new(new ExtendedCommandGCode(Input)));

    // ==================== P parameter only (most common) ====================
    public class When_parsing_M73_with_only_P_parameter : SetPrintProgressCommand_Tests
    {
        public When_parsing_M73_with_only_P_parameter() => Input = "M73 P50";

        [Test]
        public void It_should_parse_P_percentage()
            => Subject.P.Should().Be(50);

        [Test]
        public void It_should_not_have_R_parameter()
            => Subject.R.Should().BeNull();

        [Test]
        public void It_should_generate_correct_human_readable_string()
            => Subject.ToHumanReadableString().Should().Be("(ui) Print Progress: 50%");

        [Test]
        public void It_should_preserve_command_number()
            => Subject.CommandNumber.Should().Be(73);
    }

    public class When_parsing_M73_with_P_zero : SetPrintProgressCommand_Tests
    {
        public When_parsing_M73_with_P_zero() => Input = "M73 P0";

        [Test]
        public void It_should_parse_zero_percentage()
            => Subject.P.Should().Be(0);

        [Test]
        public void It_should_generate_human_readable_with_zero()
            => Subject.ToHumanReadableString().Should().Be("(ui) Print Progress: 0%");
    }

    public class When_parsing_M73_with_P_one : SetPrintProgressCommand_Tests
    {
        public When_parsing_M73_with_P_one() => Input = "M73 P1";

        [Test]
        public void It_should_parse_one_percent()
            => Subject.P.Should().Be(1);

        [Test]
        public void It_should_show_one_percent_in_human_readable()
            => Subject.ToHumanReadableString().Should().Be("(ui) Print Progress: 1%");
    }

    public class When_parsing_M73_with_P_ninetynine : SetPrintProgressCommand_Tests
    {
        public When_parsing_M73_with_P_ninetynine() => Input = "M73 P99";

        [Test]
        public void It_should_parse_ninetynine_percent()
            => Subject.P.Should().Be(99);
    }

    public class When_parsing_M73_with_P_onehundred : SetPrintProgressCommand_Tests
    {
        public When_parsing_M73_with_P_onehundred() => Input = "M73 P100";

        [Test]
        public void It_should_parse_complete_percentage()
            => Subject.P.Should().Be(100);

        [Test]
        public void It_should_show_complete_in_human_readable()
            => Subject.ToHumanReadableString().Should().Be("(ui) Print Progress: 100%");
    }

    // ==================== P with R (time remaining) ====================
    public class When_parsing_M73_with_P_and_R : SetPrintProgressCommand_Tests
    {
        public When_parsing_M73_with_P_and_R() => Input = "M73 P45 R25";

        [Test]
        public void It_should_parse_P_percentage()
            => Subject.P.Should().Be(45);

        [Test]
        public void It_should_parse_R_time_remaining()
            => Subject.R.Should().Be(25);

        [Test]
        public void It_should_not_have_Q_parameter()
            => Subject.Q.Should().BeNull();

        [Test]
        public void It_should_not_have_S_parameter()
            => Subject.S.Should().BeNull();

        [Test]
        public void It_should_generate_correct_human_readable_string()
            => Subject.ToHumanReadableString().Should().Be("(ui) Print Progress: 45% [R=25min]");
    }

    public class When_parsing_M73_with_R_one_minute : SetPrintProgressCommand_Tests
    {
        public When_parsing_M73_with_R_one_minute() => Input = "M73 P90 R1";

        [Test]
        public void It_should_parse_one_minute_remaining()
            => Subject.R.Should().Be(1);

        [Test]
        public void It_should_show_one_minute_in_human_readable()
            => Subject.ToHumanReadableString().Should().Contain("[R=1min]");
    }

    public class When_parsing_M73_with_R_hour_of_minutes : SetPrintProgressCommand_Tests
    {
        public When_parsing_M73_with_R_hour_of_minutes() => Input = "M73 P50 R60";

        [Test]
        public void It_should_parse_sixty_minutes()
            => Subject.R.Should().Be(60);
    }

    public class When_parsing_M73_with_R_multiple_hours : SetPrintProgressCommand_Tests
    {
        public When_parsing_M73_with_R_multiple_hours() => Input = "M73 P30 R120";

        [Test]
        public void It_should_parse_R_as_large_number()
            => Subject.R.Should().Be(120);
    }

    public class When_parsing_M73_with_R_999_minutes : SetPrintProgressCommand_Tests
    {
        public When_parsing_M73_with_R_999_minutes() => Input = "M73 P10 R999";

        [Test]
        public void It_should_parse_R_large_value()
            => Subject.R.Should().Be(999);
    }

    // ==================== P with Q (time to next layer) ====================
    public class When_parsing_M73_with_P_and_Q : SetPrintProgressCommand_Tests
    {
        public When_parsing_M73_with_P_and_Q() => Input = "M73 P60 Q15";

        [Test]
        public void It_should_parse_P_percentage()
            => Subject.P.Should().Be(60);

        [Test]
        public void It_should_parse_Q_time_to_layer()
            => Subject.Q.Should().Be(15);

        [Test]
        public void It_should_not_have_R_parameter()
            => Subject.R.Should().BeNull();

        [Test]
        public void It_should_generate_correct_human_readable_string()
            => Subject.ToHumanReadableString().Should().Be("(ui) Print Progress: 60% [Q=15min]");
    }

    // ==================== P with S (time to filament change) ====================
    public class When_parsing_M73_with_P_and_S : SetPrintProgressCommand_Tests
    {
        public When_parsing_M73_with_P_and_S() => Input = "M73 P70 S10";

        [Test]
        public void It_should_parse_P_percentage()
            => Subject.P.Should().Be(70);

        [Test]
        public void It_should_parse_S_time_to_filament()
            => Subject.S.Should().Be(10);

        [Test]
        public void It_should_not_have_R_parameter()
            => Subject.R.Should().BeNull();

        [Test]
        public void It_should_generate_correct_human_readable_string()
            => Subject.ToHumanReadableString().Should().Be("(ui) Print Progress: 70% [S=10min]");
    }

    // ==================== All parameters together ====================
    public class When_parsing_M73_with_all_parameters : SetPrintProgressCommand_Tests
    {
        public When_parsing_M73_with_all_parameters() => Input = "M73 P50 R20 Q15 S10";

        [Test]
        public void It_should_parse_P_percentage()
            => Subject.P.Should().Be(50);

        [Test]
        public void It_should_parse_R_time_remaining()
            => Subject.R.Should().Be(20);

        [Test]
        public void It_should_parse_Q_time_to_layer()
            => Subject.Q.Should().Be(15);

        [Test]
        public void It_should_parse_S_time_to_filament()
            => Subject.S.Should().Be(10);

        [Test]
        public void It_should_generate_correct_human_readable_string()
            => Subject.ToHumanReadableString().Should().Be("(ui) Print Progress: 50% [R=20min] [Q=15min] [S=10min]");
    }

    public class When_parsing_M73_with_P_R_Q_order_changed : SetPrintProgressCommand_Tests
    {
        public When_parsing_M73_with_P_R_Q_order_changed() => Input = "M73 R25 P45 Q5";

        [Test]
        public void It_should_parse_parameters_regardless_of_order()
        {
            Subject.P.Should().Be(45);
            Subject.R.Should().Be(25);
            Subject.Q.Should().Be(5);
        }

        [Test]
        public void It_should_still_format_human_readable_correctly()
            => Subject.ToHumanReadableString().Should().Contain("45%").And.Contain("[R=25min]").And.Contain("[Q=5min]");
    }

    // ==================== Compact format (no spaces) ====================
    public class When_parsing_M73_compact_format : SetPrintProgressCommand_Tests
    {
        public When_parsing_M73_compact_format() => Input = "M73P50R25";

        [Test]
        public void It_should_parse_compact_format()
        {
            Subject.P.Should().Be(50);
            Subject.R.Should().Be(25);
        }

        [Test]
        public void It_should_generate_correct_human_readable_string()
            => Subject.ToHumanReadableString().Should().Be("(ui) Print Progress: 50% [R=25min]");
    }

    public class When_parsing_M73_compact_all_parameters : SetPrintProgressCommand_Tests
    {
        public When_parsing_M73_compact_all_parameters() => Input = "M73P60R30Q10S5";

        [Test]
        public void It_should_parse_all_parameters_in_compact_format()
        {
            Subject.P.Should().Be(60);
            Subject.R.Should().Be(30);
            Subject.Q.Should().Be(10);
            Subject.S.Should().Be(5);
        }
    }

    // ==================== Trailing comment handling ====================
    public class When_parsing_M73_with_trailing_comment : SetPrintProgressCommand_Tests
    {
        public When_parsing_M73_with_trailing_comment() => Input = "M73 P45 R25 ; progress update";

        [Test]
        public void It_should_parse_parameters_before_comment()
        {
            Subject.P.Should().Be(45);
            Subject.R.Should().Be(25);
        }

        [Test]
        public void It_should_generate_correct_human_readable_string()
            => Subject.ToHumanReadableString().Should().Be("(ui) Print Progress: 45% [R=25min]");
    }

    public class When_parsing_M73_with_inline_comment : SetPrintProgressCommand_Tests
    {
        public When_parsing_M73_with_inline_comment() => Input = "M73 P80 ; current progress";

        [Test]
        public void It_should_parse_P_before_comment()
            => Subject.P.Should().Be(80);

        [Test]
        public void It_should_ignore_comment_content()
            => Subject.ToHumanReadableString().Should().Be("(ui) Print Progress: 80%");
    }

    // ==================== Case insensitivity ====================
    public class When_parsing_lowercase_m73 : SetPrintProgressCommand_Tests
    {
        public When_parsing_lowercase_m73() => Input = "m73 p50";

        [Test]
        public void It_should_parse_lowercase_command()
            => Subject.P.Should().Be(50);

        [Test]
        public void It_should_generate_correct_human_readable_string()
            => Subject.ToHumanReadableString().Should().Be("(ui) Print Progress: 50%");
    }

    public class When_parsing_mixed_case_parameters : SetPrintProgressCommand_Tests
    {
        public When_parsing_mixed_case_parameters() => Input = "M73 p45 r30 Q20";

        [Test]
        public void It_should_parse_mixed_case_parameters()
        {
            Subject.P.Should().Be(45);
            Subject.R.Should().Be(30);
            Subject.Q.Should().Be(20);
        }
    }

    // ==================== Missing P parameter ====================
    public class When_parsing_M73_with_R_but_no_P : SetPrintProgressCommand_Tests
    {
        public When_parsing_M73_with_R_but_no_P() => Input = "M73 R25";

        [Test]
        public void It_should_not_have_P_parameter()
            => Subject.P.Should().BeNull();

        [Test]
        public void It_should_parse_R_time_remaining()
            => Subject.R.Should().Be(25);

        [Test]
        public void It_should_show_no_progress_in_human_readable()
            => Subject.ToHumanReadableString().Should().Contain("(no progress)").And.Contain("[R=25min]");
    }

    public class When_parsing_M73_with_only_R_parameter : SetPrintProgressCommand_Tests
    {
        public When_parsing_M73_with_only_R_parameter() => Input = "M73 R10";

        [Test]
        public void It_should_not_have_P_parameter()
            => Subject.P.Should().BeNull();

        [Test]
        public void It_should_have_R_parameter()
            => Subject.R.Should().Be(10);

        [Test]
        public void It_should_generate_human_readable_with_no_progress()
            => Subject.ToHumanReadableString().Should().Be("(ui) Print Progress: (no progress) [R=10min]");
    }

    // ==================== Empty command ====================
    public class When_parsing_M73_with_no_parameters : SetPrintProgressCommand_Tests
    {
        public When_parsing_M73_with_no_parameters() => Input = "M73";

        [Test]
        public void It_should_not_have_P_parameter()
            => Subject.P.Should().BeNull();

        [Test]
        public void It_should_not_have_R_parameter()
            => Subject.R.Should().BeNull();

        [Test]
        public void It_should_not_have_Q_parameter()
            => Subject.Q.Should().BeNull();

        [Test]
        public void It_should_not_have_S_parameter()
            => Subject.S.Should().BeNull();

        [Test]
        public void It_should_generate_human_readable_with_no_progress()
            => Subject.ToHumanReadableString().Should().Be("(ui) Print Progress: (no progress)");
    }

    // ==================== Invalid parameters (should be ignored) ====================
    public class When_parsing_M73_with_invalid_parameter_value : SetPrintProgressCommand_Tests
    {
        public When_parsing_M73_with_invalid_parameter_value() => Input = "M73 P50 R-invalid";

        [Test]
        public void It_should_parse_valid_P_parameter()
            => Subject.P.Should().Be(50);

        [Test]
        public void It_should_not_parse_invalid_R_parameter()
            => Subject.R.Should().BeNull();
    }

    public class When_parsing_M73_with_non_numeric_parameter : SetPrintProgressCommand_Tests
    {
        public When_parsing_M73_with_non_numeric_parameter() => Input = "M73 P50 RXYZ";

        [Test]
        public void It_should_parse_P_percentage()
            => Subject.P.Should().Be(50);

        [Test]
        public void It_should_ignore_non_numeric_parameter()
            => Subject.R.Should().BeNull();
    }

    // ==================== Multiple M73 commands ====================
    public class When_formatting_human_readable_multiple_parameters : SetPrintProgressCommand_Tests
    {
        public When_formatting_human_readable_multiple_parameters() => Input = "M73 P25 R120 Q60 S30";

        [Test]
        public void It_should_format_all_parameters_in_readable_string()
        {
            var readable = Subject.ToHumanReadableString();
            readable.Should().Contain("25%")
                .And.Contain("[R=120min]")
                .And.Contain("[Q=60min]")
                .And.Contain("[S=30min]");
        }

        [Test]
        public void It_should_include_ui_prefix()
            => Subject.ToHumanReadableString().Should().StartWith("(ui)");
    }

    // ==================== Preserve original statement ====================
    public class When_parsing_M73_preserves_original_statement : SetPrintProgressCommand_Tests
    {
        public When_parsing_M73_preserves_original_statement() => Input = "M73 P45 R25";

        [Test]
        public void It_should_preserve_original_statement()
            => Subject.OriginalStatement.Should().Be("M73 P45 R25");
    }

    public class When_parsing_M73_preserves_compact_original : SetPrintProgressCommand_Tests
    {
        public When_parsing_M73_preserves_compact_original() => Input = "M73P80R15";

        [Test]
        public void It_should_preserve_compact_format_original()
            => Subject.OriginalStatement.Should().Be("M73P80R15");
    }

    // ==================== Whitespace handling ====================
    public class When_parsing_M73_with_extra_spaces : SetPrintProgressCommand_Tests
    {
        public When_parsing_M73_with_extra_spaces() => Input = "M73   P45   R25";

        [Test]
        public void It_should_parse_despite_extra_spaces()
        {
            Subject.P.Should().Be(45);
            Subject.R.Should().Be(25);
        }
    }

    public class When_parsing_M73_with_tabs : SetPrintProgressCommand_Tests
    {
        public When_parsing_M73_with_tabs() => Input = "M73\tP50\tR20";

        [Test]
        public void It_should_parse_despite_tabs()
        {
            Subject.P.Should().Be(50);
            Subject.R.Should().Be(20);
        }
    }
}
