using System;
using System.Linq;
using FluentAssertions;
using NUnit.Framework;
using PostProcessor.Core.GCodes.Klipper;

namespace PostProcessor.Tests.GCodes.Klipper;

[TestFixture]
public class ExcludeObjectDefineCommand_Tests
{
    protected Lazy<ExcludeObjectDefineCommand> Subject;

    #region NAME Parameter Only

    public class When_parsing_with_name_only : ExcludeObjectDefineCommand_Tests
    {
        public When_parsing_with_name_only()
        {
            Subject = new(() => new ExcludeObjectDefineCommand("EXCLUDE_OBJECT_DEFINE NAME=object_0"));
        }

        [Test]
        public void It_should_parse_command_name()
            => Subject.Value.CommandName.Should().Be("EXCLUDE_OBJECT_DEFINE");

        [Test]
        public void It_should_parse_name_parameter()
            => Subject.Value.Name.Should().Be("object_0");

        [Test]
        public void It_should_have_null_center()
            => Subject.Value.Center.Should().BeNull();

        [Test]
        public void It_should_have_null_polygon()
            => Subject.Value.Polygon.Should().BeNull();

        [Test]
        public void It_should_preserve_original_statement()
            => Subject.Value.OriginalStatement.Should().Be("EXCLUDE_OBJECT_DEFINE NAME=object_0");

        [Test]
        public void It_should_have_one_parameter()
            => Subject.Value.Parameters.Should().HaveCount(1);
    }

    #endregion

    #region NAME with CENTER

    public class When_parsing_with_name_and_center : ExcludeObjectDefineCommand_Tests
    {
        public When_parsing_with_name_and_center()
        {
            Subject = new(() => new ExcludeObjectDefineCommand("EXCLUDE_OBJECT_DEFINE NAME=object_0 CENTER=125.0,119.0"));
        }

        [Test]
        public void It_should_parse_name_parameter()
            => Subject.Value.Name.Should().Be("object_0");

        [Test]
        public void It_should_parse_center_parameter()
            => Subject.Value.Center.Should().Be("125.0,119.0");

        [Test]
        public void It_should_have_null_polygon()
            => Subject.Value.Polygon.Should().BeNull();

        [Test]
        public void It_should_have_two_parameters()
            => Subject.Value.Parameters.Should().HaveCount(2);
    }

    public class When_parsing_with_name_and_center_different_coordinates : ExcludeObjectDefineCommand_Tests
    {
        public When_parsing_with_name_and_center_different_coordinates()
        {
            Subject = new(() => new ExcludeObjectDefineCommand("EXCLUDE_OBJECT_DEFINE NAME=obj_1 CENTER=50.5,75.25"));
        }

        [Test]
        public void It_should_parse_name()
            => Subject.Value.Name.Should().Be("obj_1");

        [Test]
        public void It_should_parse_center_with_different_coordinates()
            => Subject.Value.Center.Should().Be("50.5,75.25");
    }

    #endregion

    #region NAME with POLYGON

    public class When_parsing_with_name_and_polygon : ExcludeObjectDefineCommand_Tests
    {
        public When_parsing_with_name_and_polygon()
        {
            Subject = new(() => new ExcludeObjectDefineCommand("EXCLUDE_OBJECT_DEFINE NAME=object_0 POLYGON=[[118.88,117.08],[131.12,120.93]]"));
        }

        [Test]
        public void It_should_parse_name_parameter()
            => Subject.Value.Name.Should().Be("object_0");

        [Test]
        public void It_should_have_null_center()
            => Subject.Value.Center.Should().BeNull();

        [Test]
        public void It_should_parse_polygon_parameter()
            => Subject.Value.Polygon.Should().Be("[[118.88,117.08],[131.12,120.93]]");

        [Test]
        public void It_should_have_two_parameters()
            => Subject.Value.Parameters.Should().HaveCount(2);
    }

    public class When_parsing_with_complex_polygon : ExcludeObjectDefineCommand_Tests
    {
        public When_parsing_with_complex_polygon()
        {
            Subject = new(() => new ExcludeObjectDefineCommand("EXCLUDE_OBJECT_DEFINE NAME=obj POLYGON=[[0,0],[10,0],[10,10],[0,10],[0,0]]"));
        }

        [Test]
        public void It_should_parse_polygon_with_multiple_points()
            => Subject.Value.Polygon.Should().Be("[[0,0],[10,0],[10,10],[0,10],[0,0]]");

        [Test]
        public void It_should_preserve_all_polygon_data()
            => Subject.Value.Polygon.Should().Contain("0,10");
    }

    #endregion

    #region NAME with CENTER and POLYGON

    public class When_parsing_with_name_center_and_polygon : ExcludeObjectDefineCommand_Tests
    {
        public When_parsing_with_name_center_and_polygon()
        {
            Subject = new(() => new ExcludeObjectDefineCommand("EXCLUDE_OBJECT_DEFINE NAME=object_0 CENTER=125.0,119.0 POLYGON=[[118.88,117.08],[131.12,120.93]]"));
        }

        [Test]
        public void It_should_parse_name_parameter()
            => Subject.Value.Name.Should().Be("object_0");

        [Test]
        public void It_should_parse_center_parameter()
            => Subject.Value.Center.Should().Be("125.0,119.0");

        [Test]
        public void It_should_parse_polygon_parameter()
            => Subject.Value.Polygon.Should().Be("[[118.88,117.08],[131.12,120.93]]");

        [Test]
        public void It_should_have_three_parameters()
            => Subject.Value.Parameters.Should().HaveCount(3);
    }

    #endregion

    #region ToHumanReadableString

    public class When_generating_human_readable_string_with_name_only : ExcludeObjectDefineCommand_Tests
    {
        public When_generating_human_readable_string_with_name_only()
        {
            Subject = new(() => new ExcludeObjectDefineCommand("EXCLUDE_OBJECT_DEFINE NAME=object_0"));
        }

        [Test]
        public void It_should_include_klipper_indicator()
            => Subject.Value.ToHumanReadableString().Should().Contain("(klipper)");

        [Test]
        public void It_should_include_object_name()
            => Subject.Value.ToHumanReadableString().Should().Contain("object_0");

        [Test]
        public void It_should_indicate_define()
            => Subject.Value.ToHumanReadableString().Should().Contain("Define");

        [Test]
        public void It_should_have_expected_format()
            => Subject.Value.ToHumanReadableString().Should().Be("(klipper) Define Exclude Object: object_0");
    }

    public class When_generating_human_readable_string_with_center : ExcludeObjectDefineCommand_Tests
    {
        public When_generating_human_readable_string_with_center()
        {
            Subject = new(() => new ExcludeObjectDefineCommand("EXCLUDE_OBJECT_DEFINE NAME=object_0 CENTER=125.0,119.0"));
        }

        [Test]
        public void It_should_include_object_name()
            => Subject.Value.ToHumanReadableString().Should().Contain("object_0");

        [Test]
        public void It_should_include_center_coordinates()
            => Subject.Value.ToHumanReadableString().Should().Contain("Center=125.0,119.0");

        [Test]
        public void It_should_have_expected_format()
            => Subject.Value.ToHumanReadableString().Should().Be("(klipper) Define Exclude Object: object_0 Center=125.0,119.0");
    }

    public class When_generating_human_readable_string_with_polygon : ExcludeObjectDefineCommand_Tests
    {
        public When_generating_human_readable_string_with_polygon()
        {
            Subject = new(() => new ExcludeObjectDefineCommand("EXCLUDE_OBJECT_DEFINE NAME=object_0 POLYGON=[[0,0],[10,10]]"));
        }

        [Test]
        public void It_should_not_include_full_polygon_in_output()
            => Subject.Value.ToHumanReadableString().Should().NotContain("[[0,0],[10,10]]");

        [Test]
        public void It_should_include_object_name()
            => Subject.Value.ToHumanReadableString().Should().Contain("object_0");

        [Test]
        public void It_should_not_include_center_if_missing()
            => Subject.Value.ToHumanReadableString().Should().Be("(klipper) Define Exclude Object: object_0");
    }

    public class When_generating_human_readable_string_with_center_and_polygon : ExcludeObjectDefineCommand_Tests
    {
        public When_generating_human_readable_string_with_center_and_polygon()
        {
            Subject = new(() => new ExcludeObjectDefineCommand("EXCLUDE_OBJECT_DEFINE NAME=object_0 CENTER=125.0,119.0 POLYGON=[[118.88,117.08],[131.12,120.93]]"));
        }

        [Test]
        public void It_should_include_object_name()
            => Subject.Value.ToHumanReadableString().Should().Contain("object_0");

        [Test]
        public void It_should_include_center_coordinates()
            => Subject.Value.ToHumanReadableString().Should().Contain("Center=125.0,119.0");

        [Test]
        public void It_should_not_include_full_polygon()
            => Subject.Value.ToHumanReadableString().Should().NotContain("[[");

        [Test]
        public void It_should_have_expected_format()
            => Subject.Value.ToHumanReadableString().Should().Be("(klipper) Define Exclude Object: object_0 Center=125.0,119.0");
    }

    #endregion

    #region Missing Parameters

    public class When_parsing_command_without_name_parameter : ExcludeObjectDefineCommand_Tests
    {
        public When_parsing_command_without_name_parameter()
        {
            Subject = new(() => new ExcludeObjectDefineCommand("EXCLUDE_OBJECT_DEFINE CENTER=125.0,119.0"));
        }

        [Test]
        public void It_should_have_null_name()
            => Subject.Value.Name.Should().BeNull();

        [Test]
        public void It_should_indicate_invalid_command()
            => Subject.Value.ToHumanReadableString().Should().Contain("INVALID");
    }

    public class When_parsing_command_with_no_parameters : ExcludeObjectDefineCommand_Tests
    {
        public When_parsing_command_with_no_parameters()
        {
            Subject = new(() => new ExcludeObjectDefineCommand("EXCLUDE_OBJECT_DEFINE"));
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

    public class When_parsing_command_with_extra_spaces : ExcludeObjectDefineCommand_Tests
    {
        public When_parsing_command_with_extra_spaces()
        {
            Subject = new(() => new ExcludeObjectDefineCommand("EXCLUDE_OBJECT_DEFINE  NAME=object_0  CENTER=125.0,119.0"));
        }

        [Test]
        public void It_should_parse_name_correctly()
            => Subject.Value.Name.Should().Be("object_0");

        [Test]
        public void It_should_parse_center_correctly()
            => Subject.Value.Center.Should().Be("125.0,119.0");

        [Test]
        public void It_should_handle_multiple_spaces()
            => Subject.Value.Parameters.Should().HaveCount(2);
    }

    public class When_parsing_command_with_leading_trailing_spaces : ExcludeObjectDefineCommand_Tests
    {
        public When_parsing_command_with_leading_trailing_spaces()
        {
            Subject = new(() => new ExcludeObjectDefineCommand("  EXCLUDE_OBJECT_DEFINE NAME=object_0 CENTER=125.0,119.0  "));
        }

        [Test]
        public void It_should_parse_name_correctly()
            => Subject.Value.Name.Should().Be("object_0");

        [Test]
        public void It_should_parse_center_correctly()
            => Subject.Value.Center.Should().Be("125.0,119.0");

        [Test]
        public void It_should_trim_whitespace()
            => Subject.Value.CommandName.Should().Be("EXCLUDE_OBJECT_DEFINE");
    }

    #endregion

    #region Comment Handling

    public class When_parsing_command_with_trailing_comment : ExcludeObjectDefineCommand_Tests
    {
        public When_parsing_command_with_trailing_comment()
        {
            Subject = new(() => new ExcludeObjectDefineCommand("EXCLUDE_OBJECT_DEFINE NAME=object_0 CENTER=125.0,119.0 ; object definition"));
        }

        [Test]
        public void It_should_parse_name_correctly()
            => Subject.Value.Name.Should().Be("object_0");

        [Test]
        public void It_should_parse_center_correctly()
            => Subject.Value.Center.Should().Be("125.0,119.0");

        [Test]
        public void It_should_not_include_comment_as_parameter()
            => Subject.Value.Parameters.Should().HaveCount(2);

        [Test]
        public void It_should_preserve_original_statement_with_comment()
            => Subject.Value.OriginalStatement.Should().Contain("; object definition");
    }

    #endregion

    #region Case Sensitivity

    public class When_parsing_command_with_lowercase_parameter_keys : ExcludeObjectDefineCommand_Tests
    {
        public When_parsing_command_with_lowercase_parameter_keys()
        {
            Subject = new(() => new ExcludeObjectDefineCommand("EXCLUDE_OBJECT_DEFINE name=object_0 center=125.0,119.0"));
        }

        [Test]
        public void It_should_parse_name_with_case_insensitive_key()
            => Subject.Value.Name.Should().Be("object_0");

        [Test]
        public void It_should_parse_center_with_case_insensitive_key()
            => Subject.Value.Center.Should().Be("125.0,119.0");
    }

    public class When_parsing_command_with_mixed_case_parameter_keys : ExcludeObjectDefineCommand_Tests
    {
        public When_parsing_command_with_mixed_case_parameter_keys()
        {
            Subject = new(() => new ExcludeObjectDefineCommand("EXCLUDE_OBJECT_DEFINE Name=object_0 Center=125.0,119.0 Polygon=[[0,0]]"));
        }

        [Test]
        public void It_should_parse_name_with_mixed_case_key()
            => Subject.Value.Name.Should().Be("object_0");

        [Test]
        public void It_should_parse_center_with_mixed_case_key()
            => Subject.Value.Center.Should().Be("125.0,119.0");

        [Test]
        public void It_should_parse_polygon_with_mixed_case_key()
            => Subject.Value.Polygon.Should().Be("[[0,0]]");
    }

    #endregion

    #region BaseKlipperCommand Constructor

    public class When_creating_from_base_klipper_command : ExcludeObjectDefineCommand_Tests
    {
        public When_creating_from_base_klipper_command()
        {
            var baseCommand = new BaseKlipperCommand("EXCLUDE_OBJECT_DEFINE NAME=object_0 CENTER=125.0,119.0");
            Subject = new(() => new ExcludeObjectDefineCommand(baseCommand));
        }

        [Test]
        public void It_should_parse_name_correctly()
            => Subject.Value.Name.Should().Be("object_0");

        [Test]
        public void It_should_parse_center_correctly()
            => Subject.Value.Center.Should().Be("125.0,119.0");

        [Test]
        public void It_should_preserve_original_statement()
            => Subject.Value.OriginalStatement.Should().Be("EXCLUDE_OBJECT_DEFINE NAME=object_0 CENTER=125.0,119.0");
    }

    #endregion

    #region Very Long Polygon Data

    public class When_parsing_very_long_polygon : ExcludeObjectDefineCommand_Tests
    {
        [Test]
        public void It_should_handle_extremely_long_polygon_data()
        {
            var longPolygon = "[[" + string.Join("],[", Enumerable.Range(0, 100).Select(i => $"{i},{i + 1}")) + "]]";
            var cmd = new ExcludeObjectDefineCommand($"EXCLUDE_OBJECT_DEFINE NAME=obj POLYGON={longPolygon}");
            cmd.Polygon.Should().Be(longPolygon);
            cmd.Polygon!.Length.Should().BeGreaterThan(500);
        }
    }

    #endregion

    #region Edge Cases

    public class When_parsing_with_negative_center_coordinates : ExcludeObjectDefineCommand_Tests
    {
        [Test]
        public void It_should_parse_negative_coordinates()
        {
            var cmd = new ExcludeObjectDefineCommand("EXCLUDE_OBJECT_DEFINE NAME=obj CENTER=-10.5,-20.3");
            cmd.Center.Should().Be("-10.5,-20.3");
        }
    }

    public class When_parsing_with_zero_coordinates : ExcludeObjectDefineCommand_Tests
    {
        [Test]
        public void It_should_parse_zero_coordinates()
        {
            var cmd = new ExcludeObjectDefineCommand("EXCLUDE_OBJECT_DEFINE NAME=obj CENTER=0,0");
            cmd.Center.Should().Be("0,0");
        }
    }

    public class When_parsing_with_large_coordinates : ExcludeObjectDefineCommand_Tests
    {
        [Test]
        public void It_should_parse_large_coordinates()
        {
            var cmd = new ExcludeObjectDefineCommand("EXCLUDE_OBJECT_DEFINE NAME=obj CENTER=1000.5,2000.75");
            cmd.Center.Should().Be("1000.5,2000.75");
        }
    }

    #endregion
}
