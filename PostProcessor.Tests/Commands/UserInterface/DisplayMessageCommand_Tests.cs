using System;
using FluentAssertions;
using NUnit.Framework;
using PostProcessor.Core.GCodes.Core;
using PostProcessor.Core.GCodes.UserInterface;

namespace PostProcessor.Tests.Commands.UserInterface;

[TestFixture]
public class DisplayMessageCommand_Tests
{
    protected string Input = string.Empty;
    protected Lazy<DisplayMessageCommand> _sut;
    protected DisplayMessageCommand Subject => _sut.Value;

    public DisplayMessageCommand_Tests()
        => _sut = new(() => new(new ExtendedCommandGCode(Input)));

    // ==================== Simple message tests ====================
    public class When_parsing_M117_with_simple_message : DisplayMessageCommand_Tests
    {
        public When_parsing_M117_with_simple_message() => Input = "M117 Printing layer 50";

        [Test]
        public void It_should_extract_message()
            => Subject.Message.Should().Be("Printing layer 50");

        [Test]
        public void It_should_generate_correct_human_readable_string()
            => Subject.ToHumanReadableString().Should().Be("(ui) Display Message: \"Printing layer 50\"");

        [Test]
        public void It_should_preserve_original_statement()
            => Subject.OriginalStatement.Should().Be("M117 Printing layer 50");

        [Test]
        public void It_should_have_command_number_117()
            => Subject.CommandNumber.Should().Be(117);
    }

    public class When_parsing_M117_with_starting_text : DisplayMessageCommand_Tests
    {
        public When_parsing_M117_with_starting_text() => Input = "M117 Starting print...";

        [Test]
        public void It_should_extract_message()
            => Subject.Message.Should().Be("Starting print...");

        [Test]
        public void It_should_generate_correct_human_readable_string()
            => Subject.ToHumanReadableString().Should().Be("(ui) Display Message: \"Starting print...\"");
    }

    // ==================== Message with numbers ====================
    public class When_parsing_M117_with_message_containing_numbers : DisplayMessageCommand_Tests
    {
        public When_parsing_M117_with_message_containing_numbers() => Input = "M117 Layer 123 of 456";

        [Test]
        public void It_should_extract_message_with_numbers()
            => Subject.Message.Should().Be("Layer 123 of 456");

        [Test]
        public void It_should_generate_correct_human_readable_string()
            => Subject.ToHumanReadableString().Should().Be("(ui) Display Message: \"Layer 123 of 456\"");
    }

    public class When_parsing_M117_with_progress_percentage : DisplayMessageCommand_Tests
    {
        public When_parsing_M117_with_progress_percentage() => Input = "M117 Progress 75%";

        [Test]
        public void It_should_extract_message_with_percentage()
            => Subject.Message.Should().Be("Progress 75%");

        [Test]
        public void It_should_preserve_percentage_sign()
            => Subject.Message.Should().Contain("%");
    }

    // ==================== Message with special characters ====================
    public class When_parsing_M117_with_exclamation_mark : DisplayMessageCommand_Tests
    {
        public When_parsing_M117_with_exclamation_mark() => Input = "M117 Ready!";

        [Test]
        public void It_should_extract_message_with_special_character()
            => Subject.Message.Should().Be("Ready!");

        [Test]
        public void It_should_generate_correct_human_readable_string()
            => Subject.ToHumanReadableString().Should().Be("(ui) Display Message: \"Ready!\"");
    }

    public class When_parsing_M117_with_at_sign : DisplayMessageCommand_Tests
    {
        public When_parsing_M117_with_at_sign() => Input = "M117 Temp @200C";

        [Test]
        public void It_should_extract_message_with_at_sign()
            => Subject.Message.Should().Be("Temp @200C");

        [Test]
        public void It_should_preserve_at_sign()
            => Subject.Message.Should().Contain("@");
    }

    public class When_parsing_M117_with_hash_mark : DisplayMessageCommand_Tests
    {
        public When_parsing_M117_with_hash_mark() => Input = "M117 Print #42";

        [Test]
        public void It_should_extract_message_with_hash()
            => Subject.Message.Should().Be("Print #42");

        [Test]
        public void It_should_preserve_hash_mark()
            => Subject.Message.Should().Contain("#");
    }

    public class When_parsing_M117_with_dollar_sign : DisplayMessageCommand_Tests
    {
        public When_parsing_M117_with_dollar_sign() => Input = "M117 Cost $10";

        [Test]
        public void It_should_extract_message_with_dollar_sign()
            => Subject.Message.Should().Be("Cost $10");

        [Test]
        public void It_should_preserve_dollar_sign()
            => Subject.Message.Should().Contain("$");
    }

    public class When_parsing_M117_with_caret : DisplayMessageCommand_Tests
    {
        public When_parsing_M117_with_caret() => Input = "M117 Value 2^3";

        [Test]
        public void It_should_extract_message_with_caret()
            => Subject.Message.Should().Be("Value 2^3");

        [Test]
        public void It_should_preserve_caret()
            => Subject.Message.Should().Contain("^");
    }

    public class When_parsing_M117_with_ampersand : DisplayMessageCommand_Tests
    {
        public When_parsing_M117_with_ampersand() => Input = "M117 Fish & Chips";

        [Test]
        public void It_should_extract_message_with_ampersand()
            => Subject.Message.Should().Be("Fish & Chips");

        [Test]
        public void It_should_preserve_ampersand()
            => Subject.Message.Should().Contain("&");
    }

    public class When_parsing_M117_with_asterisk : DisplayMessageCommand_Tests
    {
        public When_parsing_M117_with_asterisk() => Input = "M117 Urgent ***";

        [Test]
        public void It_should_extract_message_with_asterisks()
            => Subject.Message.Should().Be("Urgent ***");

        [Test]
        public void It_should_preserve_asterisks()
            => Subject.Message.Should().Contain("***");
    }

    // ==================== Long message tests ====================
    public class When_parsing_M117_with_long_message : DisplayMessageCommand_Tests
    {
        public When_parsing_M117_with_long_message()
            => Input = "M117 This is a very long message that exceeds one hundred characters in total length when counted carefully";

        [Test]
        public void It_should_extract_long_message()
            => Subject.Message.Should().HaveLength(102);

        [Test]
        public void It_should_extract_complete_message()
            => Subject.Message.Should().Be("This is a very long message that exceeds one hundred characters in total length when counted carefully");

        [Test]
        public void It_should_generate_correct_human_readable_string()
            => Subject.ToHumanReadableString().Should().Contain("This is a very long message");
    }

    public class When_parsing_M117_with_150_character_message : DisplayMessageCommand_Tests
    {
        public When_parsing_M117_with_150_character_message()
            => Input = "M117 " + new string('A', 150);

        [Test]
        public void It_should_extract_entire_message()
            => Subject.Message.Should().HaveLength(150);

        [Test]
        public void It_should_preserve_all_characters()
            => Subject.Message.Should().Be(new string('A', 150));
    }

    // ==================== Empty and whitespace tests ====================
    public class When_parsing_M117_with_no_message : DisplayMessageCommand_Tests
    {
        public When_parsing_M117_with_no_message() => Input = "M117";

        [Test]
        public void It_should_have_empty_message()
            => Subject.Message.Should().BeEmpty();

        [Test]
        public void It_should_generate_empty_message_in_human_readable()
            => Subject.ToHumanReadableString().Should().Be("(ui) Display Message: \"\"");
    }

    public class When_parsing_M117_with_only_spaces : DisplayMessageCommand_Tests
    {
        public When_parsing_M117_with_only_spaces() => Input = "M117    ";

        [Test]
        public void It_should_have_empty_message_after_trim()
            => Subject.Message.Should().BeEmpty();
    }

    public class When_parsing_M117_with_single_space : DisplayMessageCommand_Tests
    {
        public When_parsing_M117_with_single_space() => Input = "M117 A";

        [Test]
        public void It_should_extract_single_character_message()
            => Subject.Message.Should().Be("A");
    }

    // ==================== Message with trailing comment tests ====================
    public class When_parsing_M117_with_trailing_comment : DisplayMessageCommand_Tests
    {
        public When_parsing_M117_with_trailing_comment() => Input = "M117 Hello World ; this is a comment";

        [Test]
        public void It_should_extract_message_without_comment()
            => Subject.Message.Should().Be("Hello World");

        [Test]
        public void It_should_exclude_comment_from_message()
            => Subject.Message.Should().NotContain(";");

        [Test]
        public void It_should_generate_correct_human_readable_string()
            => Subject.ToHumanReadableString().Should().Be("(ui) Display Message: \"Hello World\"");
    }

    public class When_parsing_M117_with_semicolon_only_comment : DisplayMessageCommand_Tests
    {
        public When_parsing_M117_with_semicolon_only_comment() => Input = "M117 Print started ;";

        [Test]
        public void It_should_extract_message_without_comment()
            => Subject.Message.Should().Be("Print started");

        [Test]
        public void It_should_not_include_semicolon()
            => Subject.Message.Should().NotContain(";");
    }

    public class When_parsing_M117_with_long_trailing_comment : DisplayMessageCommand_Tests
    {
        public When_parsing_M117_with_long_trailing_comment()
            => Input = "M117 Status ; This is a very detailed comment explaining why this message was displayed";

        [Test]
        public void It_should_extract_only_message_part()
            => Subject.Message.Should().Be("Status");

        [Test]
        public void It_should_not_include_detailed_comment()
            => Subject.Message.Should().NotContain("detailed");
    }

    public class When_parsing_M117_with_multiple_semicolons : DisplayMessageCommand_Tests
    {
        public When_parsing_M117_with_multiple_semicolons() => Input = "M117 Value;Check ; comment";

        [Test]
        public void It_should_stop_at_first_semicolon()
            => Subject.Message.Should().Be("Value");

        [Test]
        public void It_should_exclude_everything_after_semicolon()
            => Subject.Message.Should().NotContain("Check").And.NotContain(" comment");
    }

    // ==================== Multiple spaces in message ====================
    public class When_parsing_M117_with_multiple_internal_spaces : DisplayMessageCommand_Tests
    {
        public When_parsing_M117_with_multiple_internal_spaces() => Input = "M117 Hello    World";

        [Test]
        public void It_should_preserve_multiple_spaces()
            => Subject.Message.Should().Be("Hello    World");

        [Test]
        public void It_should_not_collapse_spaces()
            => Subject.Message.Should().Contain("    ");
    }

    public class When_parsing_M117_with_leading_spaces_in_message : DisplayMessageCommand_Tests
    {
        public When_parsing_M117_with_leading_spaces_in_message() => Input = "M117    Leading spaces";

        [Test]
        public void It_should_trim_leading_spaces()
            => Subject.Message.Should().Be("Leading spaces");

        [Test]
        public void It_should_not_preserve_command_separation_spaces()
            => Subject.Message.Should().NotStartWith(" ");
    }

    // ==================== Message with punctuation ====================
    public class When_parsing_M117_with_multiple_punctuation : DisplayMessageCommand_Tests
    {
        public When_parsing_M117_with_multiple_punctuation() => Input = "M117 Wait... Done!";

        [Test]
        public void It_should_extract_message_with_ellipsis()
            => Subject.Message.Should().Contain("...");

        [Test]
        public void It_should_extract_full_message_with_punctuation()
            => Subject.Message.Should().Be("Wait... Done!");
    }

    public class When_parsing_M117_with_parentheses : DisplayMessageCommand_Tests
    {
        public When_parsing_M117_with_parentheses() => Input = "M117 Status (printing)";

        [Test]
        public void It_should_extract_message_with_parentheses()
            => Subject.Message.Should().Be("Status (printing)");

        [Test]
        public void It_should_preserve_parentheses()
            => Subject.Message.Should().Contain("(").And.Contain(")");
    }

    public class When_parsing_M117_with_brackets : DisplayMessageCommand_Tests
    {
        public When_parsing_M117_with_brackets() => Input = "M117 [Important] Message";

        [Test]
        public void It_should_extract_message_with_brackets()
            => Subject.Message.Should().Be("[Important] Message");

        [Test]
        public void It_should_preserve_square_brackets()
            => Subject.Message.Should().Contain("[").And.Contain("]");
    }

    public class When_parsing_M117_with_braces : DisplayMessageCommand_Tests
    {
        public When_parsing_M117_with_braces() => Input = "M117 {Config}";

        [Test]
        public void It_should_extract_message_with_braces()
            => Subject.Message.Should().Be("{Config}");

        [Test]
        public void It_should_preserve_braces()
            => Subject.Message.Should().Contain("{").And.Contain("}");
    }

    public class When_parsing_M117_with_angle_brackets : DisplayMessageCommand_Tests
    {
        public When_parsing_M117_with_angle_brackets() => Input = "M117 <angle>";

        [Test]
        public void It_should_extract_message_with_angle_brackets()
            => Subject.Message.Should().Be("<angle>");

        [Test]
        public void It_should_preserve_angle_brackets()
            => Subject.Message.Should().Contain("<").And.Contain(">");
    }

    public class When_parsing_M117_with_quotes_in_message : DisplayMessageCommand_Tests
    {
        public When_parsing_M117_with_quotes_in_message() => Input = "M117 \"Quoted text\"";

        [Test]
        public void It_should_extract_message_with_quotes()
            => Subject.Message.Should().Be("\"Quoted text\"");

        [Test]
        public void It_should_preserve_quotes()
            => Subject.Message.Should().StartWith("\"").And.EndWith("\"");
    }

    // ==================== Case sensitivity tests ====================
    public class When_parsing_lowercase_m117 : DisplayMessageCommand_Tests
    {
        public When_parsing_lowercase_m117() => Input = "m117 lowercase command";

        [Test]
        public void It_should_extract_message_regardless_of_case()
            => Subject.Message.Should().Be("lowercase command");

        [Test]
        public void It_should_generate_correct_human_readable_string()
            => Subject.ToHumanReadableString().Should().Be("(ui) Display Message: \"lowercase command\"");
    }

    public class When_parsing_mixed_case_m117 : DisplayMessageCommand_Tests
    {
        public When_parsing_mixed_case_m117() => Input = "M117 Mixed Case Message";

        [Test]
        public void It_should_preserve_message_case()
            => Subject.Message.Should().Be("Mixed Case Message");

        [Test]
        public void It_should_not_alter_message_case()
            => Subject.Message.Should().Match("*Mixed*Case*Message*");
    }

    // ==================== Unicode and extended characters ====================
    public class When_parsing_M117_with_temperature_symbol : DisplayMessageCommand_Tests
    {
        public When_parsing_M117_with_temperature_symbol() => Input = "M117 Heating to 200°C";

        [Test]
        public void It_should_extract_message_with_degree_symbol()
            => Subject.Message.Should().Be("Heating to 200°C");

        [Test]
        public void It_should_preserve_special_unicode_character()
            => Subject.Message.Should().Contain("°");
    }

    // ==================== ToHumanReadableString format tests ====================
    public class When_formatting_human_readable_string_with_normal_message : DisplayMessageCommand_Tests
    {
        public When_formatting_human_readable_string_with_normal_message() => Input = "M117 Test message";

        [Test]
        public void It_should_include_ui_prefix()
            => Subject.ToHumanReadableString().Should().StartWith("(ui)");

        [Test]
        public void It_should_include_display_message_label()
            => Subject.ToHumanReadableString().Should().Contain("Display Message:");

        [Test]
        public void It_should_wrap_message_in_quotes()
            => Subject.ToHumanReadableString().Should().Contain("\"Test message\"");

        [Test]
        public void It_should_have_correct_format()
            => Subject.ToHumanReadableString().Should().Be("(ui) Display Message: \"Test message\"");
    }

    public class When_formatting_human_readable_string_with_empty_message : DisplayMessageCommand_Tests
    {
        public When_formatting_human_readable_string_with_empty_message() => Input = "M117";

        [Test]
        public void It_should_show_empty_quotes()
            => Subject.ToHumanReadableString().Should().Contain("\"\"");

        [Test]
        public void It_should_have_correct_format()
            => Subject.ToHumanReadableString().Should().Be("(ui) Display Message: \"\"");
    }
}
