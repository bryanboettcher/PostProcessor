using System;
using FluentAssertions;
using NUnit.Framework;
using PostProcessor.Core.GCodes.Klipper;

namespace PostProcessor.Tests.GCodes.Klipper;

[TestFixture]
public class ExcludeObjectStartCommand_Tests
{
    protected Lazy<ExcludeObjectStartCommand> Subject;

    #region Basic Parameter Parsing

    public class When_parsing_with_simple_object_name : ExcludeObjectStartCommand_Tests
    {
        public When_parsing_with_simple_object_name()
        {
            Subject = new(() => new ExcludeObjectStartCommand("EXCLUDE_OBJECT_START NAME=object_0"));
        }

        [Test]
        public void It_should_parse_command_name()
            => Subject.Value.CommandName.Should().Be("EXCLUDE_OBJECT_START");

        [Test]
        public void It_should_parse_name_parameter()
            => Subject.Value.Name.Should().Be("object_0");

        [Test]
        public void It_should_preserve_original_statement()
            => Subject.Value.OriginalStatement.Should().Be("EXCLUDE_OBJECT_START NAME=object_0");

        [Test]
        public void It_should_have_one_parameter()
            => Subject.Value.Parameters.Should().HaveCount(1);
    }

    public class When_parsing_with_long_object_name : ExcludeObjectStartCommand_Tests
    {
        public When_parsing_with_long_object_name()
        {
            Subject = new(() => new ExcludeObjectStartCommand("EXCLUDE_OBJECT_START NAME=1_100x_10900_0244_rev_plma2_carthold2_clamping_shim_converted_stl_id_0_copy_0"));
        }

        [Test]
        public void It_should_parse_long_object_name()
            => Subject.Value.Name.Should().Be("1_100x_10900_0244_rev_plma2_carthold2_clamping_shim_converted_stl_id_0_copy_0");

        [Test]
        public void It_should_preserve_underscores()
            => Subject.Value.Name.Should().Contain("_");

        [Test]
        public void It_should_preserve_numbers()
            => Subject.Value.Name.Should().Match("*0244*");
    }

    public class When_parsing_with_object_name_containing_underscores : ExcludeObjectStartCommand_Tests
    {
        public When_parsing_with_object_name_containing_underscores()
        {
            Subject = new(() => new ExcludeObjectStartCommand("EXCLUDE_OBJECT_START NAME=object_id_0_copy_0"));
        }

        [Test]
        public void It_should_parse_object_name_with_underscores()
            => Subject.Value.Name.Should().Be("object_id_0_copy_0");
    }

    public class When_parsing_with_object_name_containing_numbers : ExcludeObjectStartCommand_Tests
    {
        public When_parsing_with_object_name_containing_numbers()
        {
            Subject = new(() => new ExcludeObjectStartCommand("EXCLUDE_OBJECT_START NAME=object123"));
        }

        [Test]
        public void It_should_parse_object_name_with_numbers()
            => Subject.Value.Name.Should().Be("object123");
    }

    #endregion

    #region ToHumanReadableString

    public class When_generating_human_readable_string_with_valid_name : ExcludeObjectStartCommand_Tests
    {
        public When_generating_human_readable_string_with_valid_name()
        {
            Subject = new(() => new ExcludeObjectStartCommand("EXCLUDE_OBJECT_START NAME=object_0"));
        }

        [Test]
        public void It_should_include_klipper_indicator()
            => Subject.Value.ToHumanReadableString().Should().Contain("(klipper)");

        [Test]
        public void It_should_include_object_name()
            => Subject.Value.ToHumanReadableString().Should().Contain("object_0");

        [Test]
        public void It_should_indicate_start()
            => Subject.Value.ToHumanReadableString().Should().Contain("Start");

        [Test]
        public void It_should_have_expected_format()
            => Subject.Value.ToHumanReadableString().Should().Be("(klipper) Exclude Object Start: object_0");
    }

    public class When_generating_human_readable_string_with_long_name : ExcludeObjectStartCommand_Tests
    {
        public When_generating_human_readable_string_with_long_name()
        {
            Subject = new(() => new ExcludeObjectStartCommand("EXCLUDE_OBJECT_START NAME=1_100x_10900_0244_rev_plma2_carthold2_clamping_shim_converted_stl_id_0_copy_0"));
        }

        [Test]
        public void It_should_include_full_object_name()
            => Subject.Value.ToHumanReadableString().Should().Contain("1_100x_10900_0244_rev_plma2_carthold2_clamping_shim_converted_stl_id_0_copy_0");
    }

    #endregion

    #region Missing Parameters

    public class When_parsing_command_without_name_parameter : ExcludeObjectStartCommand_Tests
    {
        public When_parsing_command_without_name_parameter()
        {
            Subject = new(() => new ExcludeObjectStartCommand("EXCLUDE_OBJECT_START"));
        }

        [Test]
        public void It_should_have_null_name()
            => Subject.Value.Name.Should().BeNull();

        [Test]
        public void It_should_have_no_parameters()
            => Subject.Value.Parameters.Should().BeEmpty();

        [Test]
        public void It_should_indicate_invalid_command()
            => Subject.Value.ToHumanReadableString().Should().Contain("INVALID");
    }

    #endregion

    #region Whitespace Handling

    public class When_parsing_command_with_extra_spaces : ExcludeObjectStartCommand_Tests
    {
        public When_parsing_command_with_extra_spaces()
        {
            Subject = new(() => new ExcludeObjectStartCommand("EXCLUDE_OBJECT_START  NAME=object_0"));
        }

        [Test]
        public void It_should_parse_name_correctly()
            => Subject.Value.Name.Should().Be("object_0");

        [Test]
        public void It_should_handle_multiple_spaces()
            => Subject.Value.Parameters.Should().HaveCount(1);
    }

    public class When_parsing_command_with_leading_trailing_spaces : ExcludeObjectStartCommand_Tests
    {
        public When_parsing_command_with_leading_trailing_spaces()
        {
            Subject = new(() => new ExcludeObjectStartCommand("  EXCLUDE_OBJECT_START NAME=object_0  "));
        }

        [Test]
        public void It_should_parse_name_correctly()
            => Subject.Value.Name.Should().Be("object_0");

        [Test]
        public void It_should_trim_whitespace()
            => Subject.Value.CommandName.Should().Be("EXCLUDE_OBJECT_START");
    }

    #endregion

    #region Comment Handling

    public class When_parsing_command_with_trailing_comment : ExcludeObjectStartCommand_Tests
    {
        public When_parsing_command_with_trailing_comment()
        {
            Subject = new(() => new ExcludeObjectStartCommand("EXCLUDE_OBJECT_START NAME=object_0 ; start of object"));
        }

        [Test]
        public void It_should_parse_name_correctly()
            => Subject.Value.Name.Should().Be("object_0");

        [Test]
        public void It_should_not_include_comment_as_parameter()
            => Subject.Value.Parameters.Should().HaveCount(1);

        [Test]
        public void It_should_preserve_original_statement_with_comment()
            => Subject.Value.OriginalStatement.Should().Contain("; start of object");
    }

    #endregion

    #region Case Sensitivity

    public class When_parsing_command_with_lowercase_parameter_keys : ExcludeObjectStartCommand_Tests
    {
        public When_parsing_command_with_lowercase_parameter_keys()
        {
            Subject = new(() => new ExcludeObjectStartCommand("EXCLUDE_OBJECT_START name=object_0"));
        }

        [Test]
        public void It_should_parse_name_with_case_insensitive_key()
            => Subject.Value.Name.Should().Be("object_0");
    }

    public class When_parsing_command_with_mixed_case_parameter_keys : ExcludeObjectStartCommand_Tests
    {
        public When_parsing_command_with_mixed_case_parameter_keys()
        {
            Subject = new(() => new ExcludeObjectStartCommand("EXCLUDE_OBJECT_START Name=object_id_0"));
        }

        [Test]
        public void It_should_parse_name_with_mixed_case_key()
            => Subject.Value.Name.Should().Be("object_id_0");
    }

    #endregion

    #region BaseKlipperCommand Constructor

    public class When_creating_from_base_klipper_command : ExcludeObjectStartCommand_Tests
    {
        public When_creating_from_base_klipper_command()
        {
            var baseCommand = new BaseKlipperCommand("EXCLUDE_OBJECT_START NAME=object_0");
            Subject = new(() => new ExcludeObjectStartCommand(baseCommand));
        }

        [Test]
        public void It_should_parse_name_correctly()
            => Subject.Value.Name.Should().Be("object_0");

        [Test]
        public void It_should_preserve_original_statement()
            => Subject.Value.OriginalStatement.Should().Be("EXCLUDE_OBJECT_START NAME=object_0");

        [Test]
        public void It_should_have_expected_human_readable_string()
            => Subject.Value.ToHumanReadableString().Should().Be("(klipper) Exclude Object Start: object_0");
    }

    #endregion

    #region Edge Cases

    public class When_parsing_very_long_object_name : ExcludeObjectStartCommand_Tests
    {
        [Test]
        public void It_should_handle_very_long_names()
        {
            var longName = new string('a', 500);
            var cmd = new ExcludeObjectStartCommand($"EXCLUDE_OBJECT_START NAME={longName}");
            cmd.Name.Should().Be(longName);
        }
    }

    public class When_parsing_object_name_with_hyphens : ExcludeObjectStartCommand_Tests
    {
        [Test]
        public void It_should_parse_object_name_with_hyphens()
        {
            var cmd = new ExcludeObjectStartCommand("EXCLUDE_OBJECT_START NAME=object-id-0");
            cmd.Name.Should().Be("object-id-0");
        }
    }

    public class When_parsing_object_name_with_mixed_case : ExcludeObjectStartCommand_Tests
    {
        [Test]
        public void It_should_preserve_case_of_object_name()
        {
            var cmd = new ExcludeObjectStartCommand("EXCLUDE_OBJECT_START NAME=ObjectId_0");
            cmd.Name.Should().Be("ObjectId_0");
        }
    }

    #endregion
}
