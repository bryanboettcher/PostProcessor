using System;
using FluentAssertions;
using NUnit.Framework;
using PostProcessor.Core.GCodes;
using PostProcessor.Core.GCodes.Motion;

namespace PostProcessor.Tests.Commands.Motion;

[TestFixture]
public class HomeCommand_Tests
{
    protected string Input = string.Empty;
    protected Lazy<HomeCommand> _sut;
    protected HomeCommand Subject => _sut.Value;

    public HomeCommand_Tests()
        => _sut = new(() => new(new(Input)));

    #region Home All Axes Tests

    public class When_parsing_home_all : HomeCommand_Tests
    {
        public When_parsing_home_all() => Input = "G28";

        [Test]
        public void It_should_have_home_all_true()
            => Subject.HomeAll.Should().BeTrue();

        [Test]
        public void It_should_not_home_X()
            => Subject.HomeX.Should().BeFalse();

        [Test]
        public void It_should_not_home_Y()
            => Subject.HomeY.Should().BeFalse();

        [Test]
        public void It_should_not_home_Z()
            => Subject.HomeZ.Should().BeFalse();
    }

    #endregion

    #region Home Single Axis Tests

    public class When_parsing_home_X_only : HomeCommand_Tests
    {
        public When_parsing_home_X_only() => Input = "G28 X";

        [Test]
        public void It_should_home_X()
            => Subject.HomeX.Should().BeTrue();

        [Test]
        public void It_should_not_home_Y()
            => Subject.HomeY.Should().BeFalse();

        [Test]
        public void It_should_not_home_Z()
            => Subject.HomeZ.Should().BeFalse();

        [Test]
        public void It_should_not_have_home_all_true()
            => Subject.HomeAll.Should().BeFalse();
    }

    public class When_parsing_home_Y_only : HomeCommand_Tests
    {
        public When_parsing_home_Y_only() => Input = "G28 Y";

        [Test]
        public void It_should_not_home_X()
            => Subject.HomeX.Should().BeFalse();

        [Test]
        public void It_should_home_Y()
            => Subject.HomeY.Should().BeTrue();

        [Test]
        public void It_should_not_home_Z()
            => Subject.HomeZ.Should().BeFalse();

        [Test]
        public void It_should_not_have_home_all_true()
            => Subject.HomeAll.Should().BeFalse();
    }

    public class When_parsing_home_Z_only : HomeCommand_Tests
    {
        public When_parsing_home_Z_only() => Input = "G28 Z";

        [Test]
        public void It_should_not_home_X()
            => Subject.HomeX.Should().BeFalse();

        [Test]
        public void It_should_not_home_Y()
            => Subject.HomeY.Should().BeFalse();

        [Test]
        public void It_should_home_Z()
            => Subject.HomeZ.Should().BeTrue();

        [Test]
        public void It_should_not_have_home_all_true()
            => Subject.HomeAll.Should().BeFalse();
    }

    #endregion

    #region Home Multiple Axes Tests

    public class When_parsing_home_X_and_Y : HomeCommand_Tests
    {
        public When_parsing_home_X_and_Y() => Input = "G28 X Y";

        [Test]
        public void It_should_home_X()
            => Subject.HomeX.Should().BeTrue();

        [Test]
        public void It_should_home_Y()
            => Subject.HomeY.Should().BeTrue();

        [Test]
        public void It_should_not_home_Z()
            => Subject.HomeZ.Should().BeFalse();

        [Test]
        public void It_should_not_have_home_all_true()
            => Subject.HomeAll.Should().BeFalse();
    }

    public class When_parsing_home_X_and_Z : HomeCommand_Tests
    {
        public When_parsing_home_X_and_Z() => Input = "G28 X Z";

        [Test]
        public void It_should_home_X()
            => Subject.HomeX.Should().BeTrue();

        [Test]
        public void It_should_not_home_Y()
            => Subject.HomeY.Should().BeFalse();

        [Test]
        public void It_should_home_Z()
            => Subject.HomeZ.Should().BeTrue();

        [Test]
        public void It_should_not_have_home_all_true()
            => Subject.HomeAll.Should().BeFalse();
    }

    public class When_parsing_home_Y_and_Z : HomeCommand_Tests
    {
        public When_parsing_home_Y_and_Z() => Input = "G28 Y Z";

        [Test]
        public void It_should_not_home_X()
            => Subject.HomeX.Should().BeFalse();

        [Test]
        public void It_should_home_Y()
            => Subject.HomeY.Should().BeTrue();

        [Test]
        public void It_should_home_Z()
            => Subject.HomeZ.Should().BeTrue();

        [Test]
        public void It_should_not_have_home_all_true()
            => Subject.HomeAll.Should().BeFalse();
    }

    public class When_parsing_home_all_axes_explicit : HomeCommand_Tests
    {
        public When_parsing_home_all_axes_explicit() => Input = "G28 X Y Z";

        [Test]
        public void It_should_home_X()
            => Subject.HomeX.Should().BeTrue();

        [Test]
        public void It_should_home_Y()
            => Subject.HomeY.Should().BeTrue();

        [Test]
        public void It_should_home_Z()
            => Subject.HomeZ.Should().BeTrue();

        [Test]
        public void It_should_not_have_home_all_true_when_explicit()
            => Subject.HomeAll.Should().BeFalse();
    }

    #endregion

    #region Compact Format Tests

    public class When_parsing_compact_format : HomeCommand_Tests
    {
        public When_parsing_compact_format() => Input = "G28XY";

        [Test]
        public void It_should_home_X()
            => Subject.HomeX.Should().BeTrue();

        [Test]
        public void It_should_home_Y()
            => Subject.HomeY.Should().BeTrue();

        [Test]
        public void It_should_not_home_Z()
            => Subject.HomeZ.Should().BeFalse();
    }

    public class When_parsing_compact_format_all_axes : HomeCommand_Tests
    {
        public When_parsing_compact_format_all_axes() => Input = "G28XYZ";

        [Test]
        public void It_should_home_X()
            => Subject.HomeX.Should().BeTrue();

        [Test]
        public void It_should_home_Y()
            => Subject.HomeY.Should().BeTrue();

        [Test]
        public void It_should_home_Z()
            => Subject.HomeZ.Should().BeTrue();
    }

    #endregion

    #region Axis Value Handling Tests

    public class When_parsing_with_axis_values_ignored : HomeCommand_Tests
    {
        public When_parsing_with_axis_values_ignored() => Input = "G28 X0 Y0";

        [Test]
        public void It_should_home_X()
            => Subject.HomeX.Should().BeTrue();

        [Test]
        public void It_should_home_Y()
            => Subject.HomeY.Should().BeTrue();

        [Test]
        public void It_should_not_home_Z()
            => Subject.HomeZ.Should().BeFalse();
    }

    public class When_parsing_with_non_zero_axis_values : HomeCommand_Tests
    {
        public When_parsing_with_non_zero_axis_values() => Input = "G28 X10.5 Y-20.3 Z0.1";

        [Test]
        public void It_should_home_X()
            => Subject.HomeX.Should().BeTrue();

        [Test]
        public void It_should_home_Y()
            => Subject.HomeY.Should().BeTrue();

        [Test]
        public void It_should_home_Z()
            => Subject.HomeZ.Should().BeTrue();
    }

    #endregion

    #region Comment Handling Tests

    public class When_parsing_with_trailing_comment : HomeCommand_Tests
    {
        public When_parsing_with_trailing_comment() => Input = "G28 X Y ; home XY";

        [Test]
        public void It_should_home_X()
            => Subject.HomeX.Should().BeTrue();

        [Test]
        public void It_should_home_Y()
            => Subject.HomeY.Should().BeTrue();

        [Test]
        public void It_should_not_home_Z()
            => Subject.HomeZ.Should().BeFalse();
    }

    public class When_parsing_with_comment_on_all_home : HomeCommand_Tests
    {
        public When_parsing_with_comment_on_all_home() => Input = "G28 ; home all";

        [Test]
        public void It_should_have_home_all_true()
            => Subject.HomeAll.Should().BeTrue();

        [Test]
        public void It_should_not_home_X()
            => Subject.HomeX.Should().BeFalse();

        [Test]
        public void It_should_not_home_Y()
            => Subject.HomeY.Should().BeFalse();

        [Test]
        public void It_should_not_home_Z()
            => Subject.HomeZ.Should().BeFalse();
    }

    #endregion

    #region Case Insensitivity Tests

    public class When_parsing_lowercase : HomeCommand_Tests
    {
        public When_parsing_lowercase() => Input = "G28 x y";

        [Test]
        public void It_should_home_X()
            => Subject.HomeX.Should().BeTrue();

        [Test]
        public void It_should_home_Y()
            => Subject.HomeY.Should().BeTrue();

        [Test]
        public void It_should_not_home_Z()
            => Subject.HomeZ.Should().BeFalse();
    }

    public class When_parsing_mixed_case : HomeCommand_Tests
    {
        public When_parsing_mixed_case() => Input = "G28 X y Z";

        [Test]
        public void It_should_home_X()
            => Subject.HomeX.Should().BeTrue();

        [Test]
        public void It_should_home_Y()
            => Subject.HomeY.Should().BeTrue();

        [Test]
        public void It_should_home_Z()
            => Subject.HomeZ.Should().BeTrue();
    }

    #endregion

    #region Human Readable String Tests

    public class When_generating_human_readable_string_for_home_all : HomeCommand_Tests
    {
        public When_generating_human_readable_string_for_home_all() => Input = "G28";

        [Test]
        public void It_should_include_all_axes_text()
            => Subject.ToHumanReadableString().Should().Contain("All Axes");

        [Test]
        public void It_should_start_with_auto_home()
            => Subject.ToHumanReadableString().Should().StartWith("Auto Home");
    }

    public class When_generating_human_readable_string_for_X_only : HomeCommand_Tests
    {
        public When_generating_human_readable_string_for_X_only() => Input = "G28 X";

        [Test]
        public void It_should_include_X()
            => Subject.ToHumanReadableString().Should().Contain("X");

        [Test]
        public void It_should_start_with_auto_home()
            => Subject.ToHumanReadableString().Should().StartWith("Auto Home");

        [Test]
        public void It_should_not_include_Y()
            => Subject.ToHumanReadableString().Should().NotContain("Y");

        [Test]
        public void It_should_not_include_Z()
            => Subject.ToHumanReadableString().Should().NotContain("Z");
    }

    public class When_generating_human_readable_string_for_X_and_Y : HomeCommand_Tests
    {
        public When_generating_human_readable_string_for_X_and_Y() => Input = "G28 X Y";

        [Test]
        public void It_should_include_both_axes()
            => Subject.ToHumanReadableString().Should().Contain("X").And.Contain("Y");

        [Test]
        public void It_should_not_include_Z()
            => Subject.ToHumanReadableString().Should().NotContain("Z");

        [Test]
        public void It_should_start_with_auto_home()
            => Subject.ToHumanReadableString().Should().StartWith("Auto Home");
    }

    public class When_generating_human_readable_string_for_all_explicit : HomeCommand_Tests
    {
        public When_generating_human_readable_string_for_all_explicit() => Input = "G28 X Y Z";

        [Test]
        public void It_should_include_all_axes()
            => Subject.ToHumanReadableString().Should().Contain("X").And.Contain("Y").And.Contain("Z");

        [Test]
        public void It_should_start_with_auto_home()
            => Subject.ToHumanReadableString().Should().StartWith("Auto Home");
    }

    #endregion

    #region Edge Cases

    public class When_parsing_with_extra_whitespace : HomeCommand_Tests
    {
        public When_parsing_with_extra_whitespace() => Input = "G28   X   Y   Z";

        [Test]
        public void It_should_home_X()
            => Subject.HomeX.Should().BeTrue();

        [Test]
        public void It_should_home_Y()
            => Subject.HomeY.Should().BeTrue();

        [Test]
        public void It_should_home_Z()
            => Subject.HomeZ.Should().BeTrue();
    }

    public class When_parsing_with_other_parameters : HomeCommand_Tests
    {
        public When_parsing_with_other_parameters() => Input = "G28 X F1000";

        [Test]
        public void It_should_home_X()
            => Subject.HomeX.Should().BeTrue();

        [Test]
        public void It_should_not_home_Y()
            => Subject.HomeY.Should().BeFalse();

        [Test]
        public void It_should_not_home_Z()
            => Subject.HomeZ.Should().BeFalse();
    }

    public class When_parsing_with_multiple_X_parameters : HomeCommand_Tests
    {
        public When_parsing_with_multiple_X_parameters() => Input = "G28 X Y X Z";

        [Test]
        public void It_should_home_X()
            => Subject.HomeX.Should().BeTrue();

        [Test]
        public void It_should_home_Y()
            => Subject.HomeY.Should().BeTrue();

        [Test]
        public void It_should_home_Z()
            => Subject.HomeZ.Should().BeTrue();
    }

    #endregion
}
