using System;
using FluentAssertions;
using NUnit.Framework;
using PostProcessor.Core.GCodes.Klipper;

namespace PostProcessor.Tests.GCodes.Klipper;

[TestFixture]
public class ExcludeObjectCommand_Tests
{
    protected Lazy<ExcludeObjectCommand> Subject;

    #region No Parameters

    public class When_parsing_command_with_no_parameters : ExcludeObjectCommand_Tests
    {
        public When_parsing_command_with_no_parameters()
        {
            Subject = new(() => new ExcludeObjectCommand("EXCLUDE_OBJECT"));
        }

        [Test]
        public void It_should_parse_command_name()
            => Subject.Value.CommandName.Should().Be("EXCLUDE_OBJECT");

        [Test]
        public void It_should_have_null_name()
            => Subject.Value.Name.Should().BeNull();

        [Test]
        public void It_should_have_null_reset()
            => Subject.Value.Reset.Should().BeNull();

        [Test]
        public void It_should_have_null_current()
            => Subject.Value.Current.Should().BeNull();

        [Test]
        public void It_should_have_no_parameters()
            => Subject.Value.Parameters.Should().BeEmpty();

        [Test]
        public void It_should_be_valid_command()
            => Subject.Value.ToHumanReadableString().Should().Be("(klipper) Exclude Object");
    }

    #endregion

    #region NAME Parameter Only

    public class When_parsing_with_name_parameter : ExcludeObjectCommand_Tests
    {
        public When_parsing_with_name_parameter()
        {
            Subject = new(() => new ExcludeObjectCommand("EXCLUDE_OBJECT NAME=object_0"));
        }

        [Test]
        public void It_should_parse_name()
            => Subject.Value.Name.Should().Be("object_0");

        [Test]
        public void It_should_have_null_reset()
            => Subject.Value.Reset.Should().BeNull();

        [Test]
        public void It_should_have_null_current()
            => Subject.Value.Current.Should().BeNull();

        [Test]
        public void It_should_have_one_parameter()
            => Subject.Value.Parameters.Should().HaveCount(1);
    }

    public class When_parsing_with_different_object_names : ExcludeObjectCommand_Tests
    {
        [Test]
        public void It_should_parse_simple_name()
        {
            var cmd = new ExcludeObjectCommand("EXCLUDE_OBJECT NAME=obj");
            cmd.Name.Should().Be("obj");
        }

        [Test]
        public void It_should_parse_name_with_underscores()
        {
            var cmd = new ExcludeObjectCommand("EXCLUDE_OBJECT NAME=object_id_0_copy_0");
            cmd.Name.Should().Be("object_id_0_copy_0");
        }

        [Test]
        public void It_should_parse_long_name()
        {
            var cmd = new ExcludeObjectCommand("EXCLUDE_OBJECT NAME=1_100x_10900_0244_rev_plma2_carthold2_clamping_shim_converted_stl_id_0_copy_0");
            cmd.Name.Should().Be("1_100x_10900_0244_rev_plma2_carthold2_clamping_shim_converted_stl_id_0_copy_0");
        }
    }

    #endregion

    #region RESET Parameter Only

    public class When_parsing_with_reset_equals_one : ExcludeObjectCommand_Tests
    {
        public When_parsing_with_reset_equals_one()
        {
            Subject = new(() => new ExcludeObjectCommand("EXCLUDE_OBJECT RESET=1"));
        }

        [Test]
        public void It_should_have_null_name()
            => Subject.Value.Name.Should().BeNull();

        [Test]
        public void It_should_parse_reset_as_one()
            => Subject.Value.Reset.Should().Be(1);

        [Test]
        public void It_should_have_null_current()
            => Subject.Value.Current.Should().BeNull();

        [Test]
        public void It_should_have_one_parameter()
            => Subject.Value.Parameters.Should().HaveCount(1);
    }

    public class When_parsing_with_reset_equals_zero : ExcludeObjectCommand_Tests
    {
        public When_parsing_with_reset_equals_zero()
        {
            Subject = new(() => new ExcludeObjectCommand("EXCLUDE_OBJECT RESET=0"));
        }

        [Test]
        public void It_should_parse_reset_as_zero()
            => Subject.Value.Reset.Should().Be(0);

        [Test]
        public void It_should_have_null_name()
            => Subject.Value.Name.Should().BeNull();

        [Test]
        public void It_should_have_null_current()
            => Subject.Value.Current.Should().BeNull();
    }

    #endregion

    #region CURRENT Parameter Only

    public class When_parsing_with_current_equals_one : ExcludeObjectCommand_Tests
    {
        public When_parsing_with_current_equals_one()
        {
            Subject = new(() => new ExcludeObjectCommand("EXCLUDE_OBJECT CURRENT=1"));
        }

        [Test]
        public void It_should_have_null_name()
            => Subject.Value.Name.Should().BeNull();

        [Test]
        public void It_should_have_null_reset()
            => Subject.Value.Reset.Should().BeNull();

        [Test]
        public void It_should_parse_current_as_one()
            => Subject.Value.Current.Should().Be(1);

        [Test]
        public void It_should_have_one_parameter()
            => Subject.Value.Parameters.Should().HaveCount(1);
    }

    public class When_parsing_with_current_equals_zero : ExcludeObjectCommand_Tests
    {
        public When_parsing_with_current_equals_zero()
        {
            Subject = new(() => new ExcludeObjectCommand("EXCLUDE_OBJECT CURRENT=0"));
        }

        [Test]
        public void It_should_parse_current_as_zero()
            => Subject.Value.Current.Should().Be(0);

        [Test]
        public void It_should_have_null_name()
            => Subject.Value.Name.Should().BeNull();

        [Test]
        public void It_should_have_null_reset()
            => Subject.Value.Reset.Should().BeNull();
    }

    #endregion

    #region NAME with CURRENT

    public class When_parsing_with_name_and_current : ExcludeObjectCommand_Tests
    {
        public When_parsing_with_name_and_current()
        {
            Subject = new(() => new ExcludeObjectCommand("EXCLUDE_OBJECT NAME=object_0 CURRENT=1"));
        }

        [Test]
        public void It_should_parse_name()
            => Subject.Value.Name.Should().Be("object_0");

        [Test]
        public void It_should_parse_current()
            => Subject.Value.Current.Should().Be(1);

        [Test]
        public void It_should_have_null_reset()
            => Subject.Value.Reset.Should().BeNull();

        [Test]
        public void It_should_have_two_parameters()
            => Subject.Value.Parameters.Should().HaveCount(2);
    }

    #endregion

    #region NAME with RESET

    public class When_parsing_with_name_and_reset : ExcludeObjectCommand_Tests
    {
        public When_parsing_with_name_and_reset()
        {
            Subject = new(() => new ExcludeObjectCommand("EXCLUDE_OBJECT NAME=object_0 RESET=0"));
        }

        [Test]
        public void It_should_parse_name()
            => Subject.Value.Name.Should().Be("object_0");

        [Test]
        public void It_should_parse_reset()
            => Subject.Value.Reset.Should().Be(0);

        [Test]
        public void It_should_have_null_current()
            => Subject.Value.Current.Should().BeNull();

        [Test]
        public void It_should_have_two_parameters()
            => Subject.Value.Parameters.Should().HaveCount(2);
    }

    #endregion

    #region RESET with CURRENT

    public class When_parsing_with_reset_and_current : ExcludeObjectCommand_Tests
    {
        public When_parsing_with_reset_and_current()
        {
            Subject = new(() => new ExcludeObjectCommand("EXCLUDE_OBJECT RESET=1 CURRENT=1"));
        }

        [Test]
        public void It_should_parse_reset()
            => Subject.Value.Reset.Should().Be(1);

        [Test]
        public void It_should_parse_current()
            => Subject.Value.Current.Should().Be(1);

        [Test]
        public void It_should_have_null_name()
            => Subject.Value.Name.Should().BeNull();

        [Test]
        public void It_should_have_two_parameters()
            => Subject.Value.Parameters.Should().HaveCount(2);
    }

    #endregion

    #region All Parameters

    public class When_parsing_with_all_parameters : ExcludeObjectCommand_Tests
    {
        public When_parsing_with_all_parameters()
        {
            Subject = new(() => new ExcludeObjectCommand("EXCLUDE_OBJECT NAME=object_0 RESET=0 CURRENT=1"));
        }

        [Test]
        public void It_should_parse_name()
            => Subject.Value.Name.Should().Be("object_0");

        [Test]
        public void It_should_parse_reset()
            => Subject.Value.Reset.Should().Be(0);

        [Test]
        public void It_should_parse_current()
            => Subject.Value.Current.Should().Be(1);

        [Test]
        public void It_should_have_three_parameters()
            => Subject.Value.Parameters.Should().HaveCount(3);
    }

    #endregion

    #region ToHumanReadableString

    public class When_generating_human_readable_string_with_no_parameters : ExcludeObjectCommand_Tests
    {
        public When_generating_human_readable_string_with_no_parameters()
        {
            Subject = new(() => new ExcludeObjectCommand("EXCLUDE_OBJECT"));
        }

        [Test]
        public void It_should_have_expected_format()
            => Subject.Value.ToHumanReadableString().Should().Be("(klipper) Exclude Object");
    }

    public class When_generating_human_readable_string_with_name_only : ExcludeObjectCommand_Tests
    {
        public When_generating_human_readable_string_with_name_only()
        {
            Subject = new(() => new ExcludeObjectCommand("EXCLUDE_OBJECT NAME=object_0"));
        }

        [Test]
        public void It_should_include_klipper_indicator()
            => Subject.Value.ToHumanReadableString().Should().Contain("(klipper)");

        [Test]
        public void It_should_include_object_name()
            => Subject.Value.ToHumanReadableString().Should().Contain("NAME=object_0");

        [Test]
        public void It_should_have_expected_format()
            => Subject.Value.ToHumanReadableString().Should().Be("(klipper) Exclude Object NAME=object_0");
    }

    public class When_generating_human_readable_string_with_reset_one : ExcludeObjectCommand_Tests
    {
        public When_generating_human_readable_string_with_reset_one()
        {
            Subject = new(() => new ExcludeObjectCommand("EXCLUDE_OBJECT RESET=1"));
        }

        [Test]
        public void It_should_indicate_reset_without_value()
            => Subject.Value.ToHumanReadableString().Should().Contain("RESET");

        [Test]
        public void It_should_have_expected_format()
            => Subject.Value.ToHumanReadableString().Should().Be("(klipper) Exclude Object RESET");
    }

    public class When_generating_human_readable_string_with_reset_zero : ExcludeObjectCommand_Tests
    {
        public When_generating_human_readable_string_with_reset_zero()
        {
            Subject = new(() => new ExcludeObjectCommand("EXCLUDE_OBJECT RESET=0"));
        }

        [Test]
        public void It_should_indicate_reset_with_zero()
            => Subject.Value.ToHumanReadableString().Should().Contain("RESET=0");

        [Test]
        public void It_should_have_expected_format()
            => Subject.Value.ToHumanReadableString().Should().Be("(klipper) Exclude Object RESET=0");
    }

    public class When_generating_human_readable_string_with_current_one : ExcludeObjectCommand_Tests
    {
        public When_generating_human_readable_string_with_current_one()
        {
            Subject = new(() => new ExcludeObjectCommand("EXCLUDE_OBJECT CURRENT=1"));
        }

        [Test]
        public void It_should_indicate_current_without_value()
            => Subject.Value.ToHumanReadableString().Should().Contain("CURRENT");

        [Test]
        public void It_should_have_expected_format()
            => Subject.Value.ToHumanReadableString().Should().Be("(klipper) Exclude Object CURRENT");
    }

    public class When_generating_human_readable_string_with_current_zero : ExcludeObjectCommand_Tests
    {
        public When_generating_human_readable_string_with_current_zero()
        {
            Subject = new(() => new ExcludeObjectCommand("EXCLUDE_OBJECT CURRENT=0"));
        }

        [Test]
        public void It_should_indicate_current_with_zero()
            => Subject.Value.ToHumanReadableString().Should().Contain("CURRENT=0");

        [Test]
        public void It_should_have_expected_format()
            => Subject.Value.ToHumanReadableString().Should().Be("(klipper) Exclude Object CURRENT=0");
    }

    public class When_generating_human_readable_string_with_name_and_current : ExcludeObjectCommand_Tests
    {
        public When_generating_human_readable_string_with_name_and_current()
        {
            Subject = new(() => new ExcludeObjectCommand("EXCLUDE_OBJECT NAME=object_0 CURRENT=1"));
        }

        [Test]
        public void It_should_include_object_name()
            => Subject.Value.ToHumanReadableString().Should().Contain("NAME=object_0");

        [Test]
        public void It_should_include_current()
            => Subject.Value.ToHumanReadableString().Should().Contain("CURRENT");

        [Test]
        public void It_should_have_expected_format()
            => Subject.Value.ToHumanReadableString().Should().Be("(klipper) Exclude Object NAME=object_0 CURRENT");
    }

    public class When_generating_human_readable_string_with_all_parameters : ExcludeObjectCommand_Tests
    {
        public When_generating_human_readable_string_with_all_parameters()
        {
            Subject = new(() => new ExcludeObjectCommand("EXCLUDE_OBJECT NAME=object_0 RESET=0 CURRENT=1"));
        }

        [Test]
        public void It_should_include_all_parameters()
            => Subject.Value.ToHumanReadableString().Should().Contain("NAME=object_0")
                .And.Contain("RESET=0")
                .And.Contain("CURRENT");
    }

    #endregion

    #region Whitespace Handling

    public class When_parsing_command_with_extra_spaces : ExcludeObjectCommand_Tests
    {
        public When_parsing_command_with_extra_spaces()
        {
            Subject = new(() => new ExcludeObjectCommand("EXCLUDE_OBJECT  NAME=object_0  RESET=1"));
        }

        [Test]
        public void It_should_parse_name_correctly()
            => Subject.Value.Name.Should().Be("object_0");

        [Test]
        public void It_should_parse_reset_correctly()
            => Subject.Value.Reset.Should().Be(1);

        [Test]
        public void It_should_handle_multiple_spaces()
            => Subject.Value.Parameters.Should().HaveCount(2);
    }

    public class When_parsing_command_with_leading_trailing_spaces : ExcludeObjectCommand_Tests
    {
        public When_parsing_command_with_leading_trailing_spaces()
        {
            Subject = new(() => new ExcludeObjectCommand("  EXCLUDE_OBJECT NAME=object_0 RESET=1  "));
        }

        [Test]
        public void It_should_parse_name_correctly()
            => Subject.Value.Name.Should().Be("object_0");

        [Test]
        public void It_should_parse_reset_correctly()
            => Subject.Value.Reset.Should().Be(1);

        [Test]
        public void It_should_trim_whitespace()
            => Subject.Value.CommandName.Should().Be("EXCLUDE_OBJECT");
    }

    #endregion

    #region Comment Handling

    public class When_parsing_command_with_trailing_comment : ExcludeObjectCommand_Tests
    {
        public When_parsing_command_with_trailing_comment()
        {
            Subject = new(() => new ExcludeObjectCommand("EXCLUDE_OBJECT NAME=object_0 ; cancel object"));
        }

        [Test]
        public void It_should_parse_name_correctly()
            => Subject.Value.Name.Should().Be("object_0");

        [Test]
        public void It_should_not_include_comment_as_parameter()
            => Subject.Value.Parameters.Should().HaveCount(1);

        [Test]
        public void It_should_preserve_original_statement_with_comment()
            => Subject.Value.OriginalStatement.Should().Contain("; cancel object");
    }

    #endregion

    #region Case Sensitivity

    public class When_parsing_command_with_lowercase_parameter_keys : ExcludeObjectCommand_Tests
    {
        public When_parsing_command_with_lowercase_parameter_keys()
        {
            Subject = new(() => new ExcludeObjectCommand("EXCLUDE_OBJECT name=object_0 reset=1"));
        }

        [Test]
        public void It_should_parse_name_with_case_insensitive_key()
            => Subject.Value.Name.Should().Be("object_0");

        [Test]
        public void It_should_parse_reset_with_case_insensitive_key()
            => Subject.Value.Reset.Should().Be(1);
    }

    public class When_parsing_command_with_mixed_case_parameter_keys : ExcludeObjectCommand_Tests
    {
        public When_parsing_command_with_mixed_case_parameter_keys()
        {
            Subject = new(() => new ExcludeObjectCommand("EXCLUDE_OBJECT Name=object_0 Reset=1 Current=1"));
        }

        [Test]
        public void It_should_parse_name_with_mixed_case_key()
            => Subject.Value.Name.Should().Be("object_0");

        [Test]
        public void It_should_parse_reset_with_mixed_case_key()
            => Subject.Value.Reset.Should().Be(1);

        [Test]
        public void It_should_parse_current_with_mixed_case_key()
            => Subject.Value.Current.Should().Be(1);
    }

    #endregion

    #region BaseKlipperCommand Constructor

    public class When_creating_from_base_klipper_command : ExcludeObjectCommand_Tests
    {
        public When_creating_from_base_klipper_command()
        {
            var baseCommand = new BaseKlipperCommand("EXCLUDE_OBJECT NAME=object_0 RESET=1");
            Subject = new(() => new ExcludeObjectCommand(baseCommand));
        }

        [Test]
        public void It_should_parse_name_correctly()
            => Subject.Value.Name.Should().Be("object_0");

        [Test]
        public void It_should_parse_reset_correctly()
            => Subject.Value.Reset.Should().Be(1);

        [Test]
        public void It_should_preserve_original_statement()
            => Subject.Value.OriginalStatement.Should().Be("EXCLUDE_OBJECT NAME=object_0 RESET=1");
    }

    #endregion

    #region Edge Cases

    public class When_parsing_with_invalid_reset_value : ExcludeObjectCommand_Tests
    {
        [Test]
        public void It_should_return_null_for_non_integer_reset()
        {
            var cmd = new ExcludeObjectCommand("EXCLUDE_OBJECT RESET=invalid");
            cmd.Reset.Should().BeNull();
        }
    }

    public class When_parsing_with_invalid_current_value : ExcludeObjectCommand_Tests
    {
        [Test]
        public void It_should_return_null_for_non_integer_current()
        {
            var cmd = new ExcludeObjectCommand("EXCLUDE_OBJECT CURRENT=invalid");
            cmd.Current.Should().BeNull();
        }
    }

    #endregion
}
