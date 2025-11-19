using System;
using FluentAssertions;
using NUnit.Framework;
using PostProcessor.Core.GCodes;
using PostProcessor.Core.GCodes.MotorControl;

namespace PostProcessor.Tests.Commands.MotorControl;

[TestFixture]
public class EnableMotorsCommand_Tests
{
    protected string Input = string.Empty;
    protected Lazy<EnableMotorsCommand> _sut;
    protected EnableMotorsCommand Subject => _sut.Value;

    public EnableMotorsCommand_Tests()
        => _sut = new(() => new(new(Input)));

    #region Enable All Motors Tests

    public class When_parsing_M17_with_no_parameters : EnableMotorsCommand_Tests
    {
        public When_parsing_M17_with_no_parameters() => Input = "M17";

        [Test]
        public void It_should_have_enable_all_true()
            => Subject.EnableAll.Should().BeTrue();

        [Test]
        public void It_should_not_enable_X()
            => Subject.X.Should().BeFalse();

        [Test]
        public void It_should_not_enable_Y()
            => Subject.Y.Should().BeFalse();

        [Test]
        public void It_should_not_enable_Z()
            => Subject.Z.Should().BeFalse();

        [Test]
        public void It_should_not_enable_E()
            => Subject.E.Should().BeFalse();
    }

    public class When_parsing_M17_with_comment_only : EnableMotorsCommand_Tests
    {
        public When_parsing_M17_with_comment_only() => Input = "M17 ; enable all motors";

        [Test]
        public void It_should_have_enable_all_true()
            => Subject.EnableAll.Should().BeTrue();

        [Test]
        public void It_should_not_enable_X()
            => Subject.X.Should().BeFalse();

        [Test]
        public void It_should_not_enable_Y()
            => Subject.Y.Should().BeFalse();

        [Test]
        public void It_should_not_enable_Z()
            => Subject.Z.Should().BeFalse();

        [Test]
        public void It_should_not_enable_E()
            => Subject.E.Should().BeFalse();
    }

    #endregion

    #region Single Axis Tests

    public class When_parsing_M17_X_only : EnableMotorsCommand_Tests
    {
        public When_parsing_M17_X_only() => Input = "M17 X";

        [Test]
        public void It_should_enable_X()
            => Subject.X.Should().BeTrue();

        [Test]
        public void It_should_not_enable_Y()
            => Subject.Y.Should().BeFalse();

        [Test]
        public void It_should_not_enable_Z()
            => Subject.Z.Should().BeFalse();

        [Test]
        public void It_should_not_enable_E()
            => Subject.E.Should().BeFalse();

        [Test]
        public void It_should_not_have_enable_all_true()
            => Subject.EnableAll.Should().BeFalse();
    }

    public class When_parsing_M17_Y_only : EnableMotorsCommand_Tests
    {
        public When_parsing_M17_Y_only() => Input = "M17 Y";

        [Test]
        public void It_should_not_enable_X()
            => Subject.X.Should().BeFalse();

        [Test]
        public void It_should_enable_Y()
            => Subject.Y.Should().BeTrue();

        [Test]
        public void It_should_not_enable_Z()
            => Subject.Z.Should().BeFalse();

        [Test]
        public void It_should_not_enable_E()
            => Subject.E.Should().BeFalse();

        [Test]
        public void It_should_not_have_enable_all_true()
            => Subject.EnableAll.Should().BeFalse();
    }

    public class When_parsing_M17_Z_only : EnableMotorsCommand_Tests
    {
        public When_parsing_M17_Z_only() => Input = "M17 Z";

        [Test]
        public void It_should_not_enable_X()
            => Subject.X.Should().BeFalse();

        [Test]
        public void It_should_not_enable_Y()
            => Subject.Y.Should().BeFalse();

        [Test]
        public void It_should_enable_Z()
            => Subject.Z.Should().BeTrue();

        [Test]
        public void It_should_not_enable_E()
            => Subject.E.Should().BeFalse();

        [Test]
        public void It_should_not_have_enable_all_true()
            => Subject.EnableAll.Should().BeFalse();
    }

    public class When_parsing_M17_E_only : EnableMotorsCommand_Tests
    {
        public When_parsing_M17_E_only() => Input = "M17 E";

        [Test]
        public void It_should_not_enable_X()
            => Subject.X.Should().BeFalse();

        [Test]
        public void It_should_not_enable_Y()
            => Subject.Y.Should().BeFalse();

        [Test]
        public void It_should_not_enable_Z()
            => Subject.Z.Should().BeFalse();

        [Test]
        public void It_should_enable_E()
            => Subject.E.Should().BeTrue();

        [Test]
        public void It_should_not_have_enable_all_true()
            => Subject.EnableAll.Should().BeFalse();
    }

    #endregion

    #region Multiple Axes Tests

    public class When_parsing_M17_X_and_Y : EnableMotorsCommand_Tests
    {
        public When_parsing_M17_X_and_Y() => Input = "M17 X Y";

        [Test]
        public void It_should_enable_X()
            => Subject.X.Should().BeTrue();

        [Test]
        public void It_should_enable_Y()
            => Subject.Y.Should().BeTrue();

        [Test]
        public void It_should_not_enable_Z()
            => Subject.Z.Should().BeFalse();

        [Test]
        public void It_should_not_enable_E()
            => Subject.E.Should().BeFalse();

        [Test]
        public void It_should_not_have_enable_all_true()
            => Subject.EnableAll.Should().BeFalse();
    }

    public class When_parsing_M17_X_and_Z : EnableMotorsCommand_Tests
    {
        public When_parsing_M17_X_and_Z() => Input = "M17 X Z";

        [Test]
        public void It_should_enable_X()
            => Subject.X.Should().BeTrue();

        [Test]
        public void It_should_not_enable_Y()
            => Subject.Y.Should().BeFalse();

        [Test]
        public void It_should_enable_Z()
            => Subject.Z.Should().BeTrue();

        [Test]
        public void It_should_not_enable_E()
            => Subject.E.Should().BeFalse();

        [Test]
        public void It_should_not_have_enable_all_true()
            => Subject.EnableAll.Should().BeFalse();
    }

    public class When_parsing_M17_Y_and_E : EnableMotorsCommand_Tests
    {
        public When_parsing_M17_Y_and_E() => Input = "M17YE";

        [Test]
        public void It_should_not_enable_X()
            => Subject.X.Should().BeFalse();

        [Test]
        public void It_should_enable_Y()
            => Subject.Y.Should().BeTrue();

        [Test]
        public void It_should_not_enable_Z()
            => Subject.Z.Should().BeFalse();

        [Test]
        public void It_should_enable_E()
            => Subject.E.Should().BeTrue();

        [Test]
        public void It_should_not_have_enable_all_true()
            => Subject.EnableAll.Should().BeFalse();
    }

    public class When_parsing_M17_multiple_axes : EnableMotorsCommand_Tests
    {
        public When_parsing_M17_multiple_axes() => Input = "M17XY";

        [Test]
        public void It_should_enable_X()
            => Subject.X.Should().BeTrue();

        [Test]
        public void It_should_enable_Y()
            => Subject.Y.Should().BeTrue();

        [Test]
        public void It_should_not_enable_Z()
            => Subject.Z.Should().BeFalse();

        [Test]
        public void It_should_not_enable_E()
            => Subject.E.Should().BeFalse();

        [Test]
        public void It_should_not_have_enable_all_true_when_explicit()
            => Subject.EnableAll.Should().BeFalse();
    }

    #endregion

    #region Compact Format Tests

    public class When_parsing_compact_format_XY : EnableMotorsCommand_Tests
    {
        public When_parsing_compact_format_XY() => Input = "M17XY";

        [Test]
        public void It_should_enable_X()
            => Subject.X.Should().BeTrue();

        [Test]
        public void It_should_enable_Y()
            => Subject.Y.Should().BeTrue();

        [Test]
        public void It_should_not_enable_Z()
            => Subject.Z.Should().BeFalse();

        [Test]
        public void It_should_not_enable_E()
            => Subject.E.Should().BeFalse();
    }

    public class When_parsing_compact_format_all_axes : EnableMotorsCommand_Tests
    {
        public When_parsing_compact_format_all_axes() => Input = "M17XYZE";

        [Test]
        public void It_should_enable_X()
            => Subject.X.Should().BeTrue();

        [Test]
        public void It_should_enable_Y()
            => Subject.Y.Should().BeTrue();

        [Test]
        public void It_should_enable_Z()
            => Subject.Z.Should().BeTrue();

        [Test]
        public void It_should_enable_E()
            => Subject.E.Should().BeTrue();
    }

    #endregion

    #region Axis Value Handling Tests

    public class When_parsing_with_axis_values_ignored : EnableMotorsCommand_Tests
    {
        public When_parsing_with_axis_values_ignored() => Input = "M17 X0 Y0";

        [Test]
        public void It_should_enable_X()
            => Subject.X.Should().BeTrue();

        [Test]
        public void It_should_enable_Y()
            => Subject.Y.Should().BeTrue();

        [Test]
        public void It_should_not_enable_Z()
            => Subject.Z.Should().BeFalse();

        [Test]
        public void It_should_not_enable_E()
            => Subject.E.Should().BeFalse();
    }

    public class When_parsing_with_non_zero_axis_values : EnableMotorsCommand_Tests
    {
        public When_parsing_with_non_zero_axis_values() => Input = "M17 X10 Y20.5 E-5";

        [Test]
        public void It_should_enable_X()
            => Subject.X.Should().BeTrue();

        [Test]
        public void It_should_enable_Y()
            => Subject.Y.Should().BeTrue();

        [Test]
        public void It_should_not_enable_Z()
            => Subject.Z.Should().BeFalse();

        [Test]
        public void It_should_enable_E()
            => Subject.E.Should().BeTrue();
    }

    #endregion

    #region Comment Handling Tests

    public class When_parsing_with_trailing_comment : EnableMotorsCommand_Tests
    {
        public When_parsing_with_trailing_comment() => Input = "M17X; enable X motor";

        [Test]
        public void It_should_enable_X()
            => Subject.X.Should().BeTrue();

        [Test]
        public void It_should_not_enable_Y()
            => Subject.Y.Should().BeFalse();

        [Test]
        public void It_should_not_enable_Z()
            => Subject.Z.Should().BeFalse();

        [Test]
        public void It_should_not_enable_E()
            => Subject.E.Should().BeFalse();
    }

    #endregion

    #region Case Insensitivity Tests

    public class When_parsing_lowercase : EnableMotorsCommand_Tests
    {
        public When_parsing_lowercase() => Input = "M17 x y z";

        [Test]
        public void It_should_enable_X()
            => Subject.X.Should().BeTrue();

        [Test]
        public void It_should_enable_Y()
            => Subject.Y.Should().BeTrue();

        [Test]
        public void It_should_enable_Z()
            => Subject.Z.Should().BeTrue();

        [Test]
        public void It_should_not_enable_E()
            => Subject.E.Should().BeFalse();
    }

    public class When_parsing_mixed_case : EnableMotorsCommand_Tests
    {
        public When_parsing_mixed_case() => Input = "M17 X Y e";

        [Test]
        public void It_should_enable_X()
            => Subject.X.Should().BeTrue();

        [Test]
        public void It_should_enable_Y()
            => Subject.Y.Should().BeTrue();

        [Test]
        public void It_should_not_enable_Z()
            => Subject.Z.Should().BeFalse();

        [Test]
        public void It_should_enable_E()
            => Subject.E.Should().BeTrue();
    }

    #endregion

    #region Human Readable String Tests

    public class When_generating_human_readable_string_for_enable_all : EnableMotorsCommand_Tests
    {
        public When_generating_human_readable_string_for_enable_all() => Input = "M17";

        [Test]
        public void It_should_include_all_motors_text()
            => Subject.ToHumanReadableString().Should().Contain("All Motors");

        [Test]
        public void It_should_start_with_enable()
            => Subject.ToHumanReadableString().Should().StartWith("Enable");
    }

    public class When_generating_human_readable_string_for_X_only : EnableMotorsCommand_Tests
    {
        public When_generating_human_readable_string_for_X_only() => Input = "M17 X";

        [Test]
        public void It_should_include_X()
            => Subject.ToHumanReadableString().Should().Contain("X");

        [Test]
        public void It_should_start_with_enable()
            => Subject.ToHumanReadableString().Should().StartWith("Enable");

        [Test]
        public void It_should_not_include_Y()
            => Subject.ToHumanReadableString().Should().NotContain("Y");

        [Test]
        public void It_should_not_include_Z()
            => Subject.ToHumanReadableString().Should().NotContain("Z");

        [Test]
        public void It_should_not_include_E_axis()
            => Subject.ToHumanReadableString().Should().NotContain(", E").And.NotEndWith(" E");
    }

    public class When_generating_human_readable_string_for_X_and_Y : EnableMotorsCommand_Tests
    {
        public When_generating_human_readable_string_for_X_and_Y() => Input = "M17 X Y";

        [Test]
        public void It_should_include_both_axes()
            => Subject.ToHumanReadableString().Should().Contain("X").And.Contain("Y");

        [Test]
        public void It_should_not_include_Z()
            => Subject.ToHumanReadableString().Should().NotContain("Z");

        [Test]
        public void It_should_not_include_E_axis()
            => Subject.ToHumanReadableString().Should().NotContain(", E").And.NotEndWith(" E");

        [Test]
        public void It_should_start_with_enable()
            => Subject.ToHumanReadableString().Should().StartWith("Enable");
    }

    public class When_generating_human_readable_string_for_all_explicit : EnableMotorsCommand_Tests
    {
        public When_generating_human_readable_string_for_all_explicit() => Input = "M17XY";

        [Test]
        public void It_should_include_all_axes()
            => Subject.ToHumanReadableString().Should().Contain("X").And.Contain("Y");

        [Test]
        public void It_should_start_with_enable()
            => Subject.ToHumanReadableString().Should().StartWith("Enable");
    }

    #endregion

    #region Edge Cases

    public class When_parsing_with_extra_whitespace : EnableMotorsCommand_Tests
    {
        public When_parsing_with_extra_whitespace() => Input = "M17XY";

        [Test]
        public void It_should_enable_X()
            => Subject.X.Should().BeTrue();

        [Test]
        public void It_should_enable_Y()
            => Subject.Y.Should().BeTrue();

        [Test]
        public void It_should_not_enable_Z()
            => Subject.Z.Should().BeFalse();

        [Test]
        public void It_should_not_enable_E()
            => Subject.E.Should().BeFalse();
    }

    public class When_parsing_with_multiple_X_parameters : EnableMotorsCommand_Tests
    {
        public When_parsing_with_multiple_X_parameters() => Input = "M17XYX";

        [Test]
        public void It_should_enable_X()
            => Subject.X.Should().BeTrue();

        [Test]
        public void It_should_enable_Y()
            => Subject.Y.Should().BeTrue();

        [Test]
        public void It_should_not_enable_Z()
            => Subject.Z.Should().BeFalse();

        [Test]
        public void It_should_not_enable_E()
            => Subject.E.Should().BeFalse();
    }

    public class When_parsing_with_other_parameters : EnableMotorsCommand_Tests
    {
        public When_parsing_with_other_parameters() => Input = "M17 X F1000";

        [Test]
        public void It_should_enable_X()
            => Subject.X.Should().BeTrue();

        [Test]
        public void It_should_not_enable_Y()
            => Subject.Y.Should().BeFalse();

        [Test]
        public void It_should_not_enable_Z()
            => Subject.Z.Should().BeFalse();

        [Test]
        public void It_should_not_enable_E()
            => Subject.E.Should().BeFalse();
    }

    #endregion
}
