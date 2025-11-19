using System;
using FluentAssertions;
using NUnit.Framework;
using PostProcessor.Core.GCodes;
using PostProcessor.Core.GCodes.MotorControl;

namespace PostProcessor.Tests.Commands.MotorControl;

[TestFixture]
public class DisableMotorsCommand_Tests
{
    protected string Input = string.Empty;
    protected Lazy<DisableMotorsCommand> _sut;
    protected DisableMotorsCommand Subject => _sut.Value;

    public DisableMotorsCommand_Tests()
        => _sut = new(() => new(new(Input)));

    #region Disable All Motors Tests

    public class When_parsing_M18_with_no_parameters : DisableMotorsCommand_Tests
    {
        public When_parsing_M18_with_no_parameters() => Input = "M18";

        [Test]
        public void It_should_have_disable_all_true()
            => Subject.DisableAll.Should().BeTrue();

        [Test]
        public void It_should_not_disable_X()
            => Subject.X.Should().BeFalse();

        [Test]
        public void It_should_not_disable_Y()
            => Subject.Y.Should().BeFalse();

        [Test]
        public void It_should_not_disable_Z()
            => Subject.Z.Should().BeFalse();

        [Test]
        public void It_should_not_disable_E()
            => Subject.E.Should().BeFalse();

        [Test]
        public void It_should_not_have_timeout()
            => Subject.S.Should().BeNull();
    }

    public class When_parsing_M18_with_comment_only : DisableMotorsCommand_Tests
    {
        public When_parsing_M18_with_comment_only() => Input = "M18 ; disable all";

        [Test]
        public void It_should_have_disable_all_true()
            => Subject.DisableAll.Should().BeTrue();

        [Test]
        public void It_should_not_disable_X()
            => Subject.X.Should().BeFalse();

        [Test]
        public void It_should_not_disable_Y()
            => Subject.Y.Should().BeFalse();

        [Test]
        public void It_should_not_disable_Z()
            => Subject.Z.Should().BeFalse();

        [Test]
        public void It_should_not_disable_E()
            => Subject.E.Should().BeFalse();
    }

    #endregion

    #region Single Axis Tests

    public class When_parsing_M18_X_only : DisableMotorsCommand_Tests
    {
        public When_parsing_M18_X_only() => Input = "M18 X";

        [Test]
        public void It_should_disable_X()
            => Subject.X.Should().BeTrue();

        [Test]
        public void It_should_not_disable_Y()
            => Subject.Y.Should().BeFalse();

        [Test]
        public void It_should_not_disable_Z()
            => Subject.Z.Should().BeFalse();

        [Test]
        public void It_should_not_disable_E()
            => Subject.E.Should().BeFalse();

        [Test]
        public void It_should_not_have_disable_all_true()
            => Subject.DisableAll.Should().BeFalse();
    }

    public class When_parsing_M18_Y_only : DisableMotorsCommand_Tests
    {
        public When_parsing_M18_Y_only() => Input = "M18 Y";

        [Test]
        public void It_should_not_disable_X()
            => Subject.X.Should().BeFalse();

        [Test]
        public void It_should_disable_Y()
            => Subject.Y.Should().BeTrue();

        [Test]
        public void It_should_not_disable_Z()
            => Subject.Z.Should().BeFalse();

        [Test]
        public void It_should_not_disable_E()
            => Subject.E.Should().BeFalse();

        [Test]
        public void It_should_not_have_disable_all_true()
            => Subject.DisableAll.Should().BeFalse();
    }

    public class When_parsing_M18_Z_only : DisableMotorsCommand_Tests
    {
        public When_parsing_M18_Z_only() => Input = "M18 Z";

        [Test]
        public void It_should_not_disable_X()
            => Subject.X.Should().BeFalse();

        [Test]
        public void It_should_not_disable_Y()
            => Subject.Y.Should().BeFalse();

        [Test]
        public void It_should_disable_Z()
            => Subject.Z.Should().BeTrue();

        [Test]
        public void It_should_not_disable_E()
            => Subject.E.Should().BeFalse();

        [Test]
        public void It_should_not_have_disable_all_true()
            => Subject.DisableAll.Should().BeFalse();
    }

    public class When_parsing_M18_E_only : DisableMotorsCommand_Tests
    {
        public When_parsing_M18_E_only() => Input = "M18 E";

        [Test]
        public void It_should_not_disable_X()
            => Subject.X.Should().BeFalse();

        [Test]
        public void It_should_not_disable_Y()
            => Subject.Y.Should().BeFalse();

        [Test]
        public void It_should_not_disable_Z()
            => Subject.Z.Should().BeFalse();

        [Test]
        public void It_should_disable_E()
            => Subject.E.Should().BeTrue();

        [Test]
        public void It_should_not_have_disable_all_true()
            => Subject.DisableAll.Should().BeFalse();
    }

    #endregion

    #region Multiple Axes Tests

    public class When_parsing_M18_X_and_Y : DisableMotorsCommand_Tests
    {
        public When_parsing_M18_X_and_Y() => Input = "M18 X Y";

        [Test]
        public void It_should_disable_X()
            => Subject.X.Should().BeTrue();

        [Test]
        public void It_should_disable_Y()
            => Subject.Y.Should().BeTrue();

        [Test]
        public void It_should_not_disable_Z()
            => Subject.Z.Should().BeFalse();

        [Test]
        public void It_should_not_disable_E()
            => Subject.E.Should().BeFalse();

        [Test]
        public void It_should_not_have_disable_all_true()
            => Subject.DisableAll.Should().BeFalse();
    }

    public class When_parsing_M18_X_and_Z : DisableMotorsCommand_Tests
    {
        public When_parsing_M18_X_and_Z() => Input = "M18 X Z";

        [Test]
        public void It_should_disable_X()
            => Subject.X.Should().BeTrue();

        [Test]
        public void It_should_not_disable_Y()
            => Subject.Y.Should().BeFalse();

        [Test]
        public void It_should_disable_Z()
            => Subject.Z.Should().BeTrue();

        [Test]
        public void It_should_not_disable_E()
            => Subject.E.Should().BeFalse();

        [Test]
        public void It_should_not_have_disable_all_true()
            => Subject.DisableAll.Should().BeFalse();
    }

    public class When_parsing_M18_Y_and_Z : DisableMotorsCommand_Tests
    {
        public When_parsing_M18_Y_and_Z() => Input = "M18 Y Z";

        [Test]
        public void It_should_not_disable_X()
            => Subject.X.Should().BeFalse();

        [Test]
        public void It_should_disable_Y()
            => Subject.Y.Should().BeTrue();

        [Test]
        public void It_should_disable_Z()
            => Subject.Z.Should().BeTrue();

        [Test]
        public void It_should_not_disable_E()
            => Subject.E.Should().BeFalse();

        [Test]
        public void It_should_not_have_disable_all_true()
            => Subject.DisableAll.Should().BeFalse();
    }

    public class When_parsing_M18_X_and_E : DisableMotorsCommand_Tests
    {
        public When_parsing_M18_X_and_E() => Input = "M18 X E";

        [Test]
        public void It_should_disable_X()
            => Subject.X.Should().BeTrue();

        [Test]
        public void It_should_not_disable_Y()
            => Subject.Y.Should().BeFalse();

        [Test]
        public void It_should_not_disable_Z()
            => Subject.Z.Should().BeFalse();

        [Test]
        public void It_should_disable_E()
            => Subject.E.Should().BeTrue();

        [Test]
        public void It_should_not_have_disable_all_true()
            => Subject.DisableAll.Should().BeFalse();
    }

    public class When_parsing_M18_Z_and_E : DisableMotorsCommand_Tests
    {
        public When_parsing_M18_Z_and_E() => Input = "M18 Z E";

        [Test]
        public void It_should_not_disable_X()
            => Subject.X.Should().BeFalse();

        [Test]
        public void It_should_not_disable_Y()
            => Subject.Y.Should().BeFalse();

        [Test]
        public void It_should_disable_Z()
            => Subject.Z.Should().BeTrue();

        [Test]
        public void It_should_disable_E()
            => Subject.E.Should().BeTrue();

        [Test]
        public void It_should_not_have_disable_all_true()
            => Subject.DisableAll.Should().BeFalse();
    }

    public class When_parsing_M18_multiple_axes_and_E : DisableMotorsCommand_Tests
    {
        public When_parsing_M18_multiple_axes_and_E() => Input = "M18XE";

        [Test]
        public void It_should_disable_X()
            => Subject.X.Should().BeTrue();

        [Test]
        public void It_should_disable_E()
            => Subject.E.Should().BeTrue();

        [Test]
        public void It_should_not_disable_Y()
            => Subject.Y.Should().BeFalse();

        [Test]
        public void It_should_not_disable_Z()
            => Subject.Z.Should().BeFalse();

        [Test]
        public void It_should_not_have_disable_all_true_when_explicit()
            => Subject.DisableAll.Should().BeFalse();
    }

    #endregion

    #region Timeout Parameter Tests

    public class When_parsing_M18_with_timeout_only : DisableMotorsCommand_Tests
    {
        public When_parsing_M18_with_timeout_only() => Input = "M18 S600";

        [Test]
        public void It_should_have_timeout_of_600()
            => Subject.S.Should().Be(600);

        [Test]
        public void It_should_have_disable_all_true()
            => Subject.DisableAll.Should().BeTrue();

        [Test]
        public void It_should_not_disable_X()
            => Subject.X.Should().BeFalse();

        [Test]
        public void It_should_not_disable_Y()
            => Subject.Y.Should().BeFalse();

        [Test]
        public void It_should_not_disable_Z()
            => Subject.Z.Should().BeFalse();

        [Test]
        public void It_should_not_disable_E()
            => Subject.E.Should().BeFalse();
    }

    public class When_parsing_M18_X_Y_with_timeout : DisableMotorsCommand_Tests
    {
        public When_parsing_M18_X_Y_with_timeout() => Input = "M18XS300";

        [Test]
        public void It_should_disable_X()
            => Subject.X.Should().BeTrue();

        [Test]
        public void It_should_not_disable_Y()
            => Subject.Y.Should().BeFalse();

        [Test]
        public void It_should_not_disable_Z()
            => Subject.Z.Should().BeFalse();

        [Test]
        public void It_should_not_disable_E()
            => Subject.E.Should().BeFalse();

        [Test]
        public void It_should_have_timeout_of_300()
            => Subject.S.Should().Be(300);

        [Test]
        public void It_should_not_have_disable_all_true()
            => Subject.DisableAll.Should().BeFalse();
    }

    public class When_parsing_M18_Z_with_timeout : DisableMotorsCommand_Tests
    {
        public When_parsing_M18_Z_with_timeout() => Input = "M18XS1200";

        [Test]
        public void It_should_disable_X()
            => Subject.X.Should().BeTrue();

        [Test]
        public void It_should_not_disable_Y()
            => Subject.Y.Should().BeFalse();

        [Test]
        public void It_should_not_disable_Z()
            => Subject.Z.Should().BeFalse();

        [Test]
        public void It_should_not_disable_E()
            => Subject.E.Should().BeFalse();

        [Test]
        public void It_should_have_timeout_of_1200()
            => Subject.S.Should().Be(1200);
    }

    public class When_parsing_M18_with_zero_timeout : DisableMotorsCommand_Tests
    {
        public When_parsing_M18_with_zero_timeout() => Input = "M18 S0";

        [Test]
        public void It_should_have_timeout_of_zero()
            => Subject.S.Should().Be(0);

        [Test]
        public void It_should_have_disable_all_true()
            => Subject.DisableAll.Should().BeTrue();
    }

    #endregion

    #region Compact Format Tests

    public class When_parsing_compact_format_XY : DisableMotorsCommand_Tests
    {
        public When_parsing_compact_format_XY() => Input = "M18XY";

        [Test]
        public void It_should_disable_X()
            => Subject.X.Should().BeTrue();

        [Test]
        public void It_should_disable_Y()
            => Subject.Y.Should().BeTrue();

        [Test]
        public void It_should_not_disable_Z()
            => Subject.Z.Should().BeFalse();

        [Test]
        public void It_should_not_disable_E()
            => Subject.E.Should().BeFalse();
    }

    public class When_parsing_compact_format_all_axes : DisableMotorsCommand_Tests
    {
        public When_parsing_compact_format_all_axes() => Input = "M18XY";

        [Test]
        public void It_should_disable_X()
            => Subject.X.Should().BeTrue();

        [Test]
        public void It_should_disable_Y()
            => Subject.Y.Should().BeTrue();

        [Test]
        public void It_should_not_disable_Z()
            => Subject.Z.Should().BeFalse();

        [Test]
        public void It_should_not_disable_E()
            => Subject.E.Should().BeFalse();
    }

    #endregion

    #region Axis Value Handling Tests

    public class When_parsing_with_axis_values_ignored : DisableMotorsCommand_Tests
    {
        public When_parsing_with_axis_values_ignored() => Input = "M18 X0 Y0";

        [Test]
        public void It_should_disable_X()
            => Subject.X.Should().BeTrue();

        [Test]
        public void It_should_disable_Y()
            => Subject.Y.Should().BeTrue();

        [Test]
        public void It_should_not_disable_Z()
            => Subject.Z.Should().BeFalse();

        [Test]
        public void It_should_not_disable_E()
            => Subject.E.Should().BeFalse();
    }

    public class When_parsing_with_non_zero_axis_values : DisableMotorsCommand_Tests
    {
        public When_parsing_with_non_zero_axis_values() => Input = "M18 X10.5 Y-20.3 Z0.1";

        [Test]
        public void It_should_disable_X()
            => Subject.X.Should().BeTrue();

        [Test]
        public void It_should_disable_Y()
            => Subject.Y.Should().BeTrue();

        [Test]
        public void It_should_disable_Z()
            => Subject.Z.Should().BeTrue();

        [Test]
        public void It_should_not_disable_E()
            => Subject.E.Should().BeFalse();
    }

    #endregion

    #region Comment Handling Tests

    public class When_parsing_with_trailing_comment : DisableMotorsCommand_Tests
    {
        public When_parsing_with_trailing_comment() => Input = "M18X; disable X";

        [Test]
        public void It_should_disable_X()
            => Subject.X.Should().BeTrue();

        [Test]
        public void It_should_not_disable_Y()
            => Subject.Y.Should().BeFalse();

        [Test]
        public void It_should_not_disable_Z()
            => Subject.Z.Should().BeFalse();

        [Test]
        public void It_should_not_disable_E()
            => Subject.E.Should().BeFalse();
    }

    #endregion

    #region Case Insensitivity Tests

    public class When_parsing_lowercase : DisableMotorsCommand_Tests
    {
        public When_parsing_lowercase() => Input = "M18 x y";

        [Test]
        public void It_should_disable_X()
            => Subject.X.Should().BeTrue();

        [Test]
        public void It_should_disable_Y()
            => Subject.Y.Should().BeTrue();

        [Test]
        public void It_should_not_disable_Z()
            => Subject.Z.Should().BeFalse();

        [Test]
        public void It_should_not_disable_E()
            => Subject.E.Should().BeFalse();
    }

    public class When_parsing_mixed_case : DisableMotorsCommand_Tests
    {
        public When_parsing_mixed_case() => Input = "M18 X y Z";

        [Test]
        public void It_should_disable_X()
            => Subject.X.Should().BeTrue();

        [Test]
        public void It_should_disable_Y()
            => Subject.Y.Should().BeTrue();

        [Test]
        public void It_should_disable_Z()
            => Subject.Z.Should().BeTrue();

        [Test]
        public void It_should_not_disable_E()
            => Subject.E.Should().BeFalse();
    }

    #endregion

    #region Human Readable String Tests

    public class When_generating_human_readable_string_for_disable_all : DisableMotorsCommand_Tests
    {
        public When_generating_human_readable_string_for_disable_all() => Input = "M18";

        [Test]
        public void It_should_include_all_motors_text()
            => Subject.ToHumanReadableString().Should().Contain("All Motors");

        [Test]
        public void It_should_start_with_disable()
            => Subject.ToHumanReadableString().Should().StartWith("Disable");
    }

    public class When_generating_human_readable_string_for_X_only : DisableMotorsCommand_Tests
    {
        public When_generating_human_readable_string_for_X_only() => Input = "M18 X";

        [Test]
        public void It_should_include_X()
            => Subject.ToHumanReadableString().Should().Contain("X");

        [Test]
        public void It_should_start_with_disable()
            => Subject.ToHumanReadableString().Should().StartWith("Disable");

        [Test]
        public void It_should_not_include_Y()
            => Subject.ToHumanReadableString().Should().NotContain("Y");

        [Test]
        public void It_should_not_include_Z()
            => Subject.ToHumanReadableString().Should().NotContain("Z");

        [Test]
        public void It_should_not_include_E()
            => Subject.ToHumanReadableString().Should().NotContain("E");
    }

    public class When_generating_human_readable_string_for_X_and_Y : DisableMotorsCommand_Tests
    {
        public When_generating_human_readable_string_for_X_and_Y() => Input = "M18 X Y";

        [Test]
        public void It_should_include_both_axes()
            => Subject.ToHumanReadableString().Should().Contain("X").And.Contain("Y");

        [Test]
        public void It_should_not_include_Z()
            => Subject.ToHumanReadableString().Should().NotContain("Z");

        [Test]
        public void It_should_not_include_E()
            => Subject.ToHumanReadableString().Should().NotContain("E");

        [Test]
        public void It_should_start_with_disable()
            => Subject.ToHumanReadableString().Should().StartWith("Disable");
    }

    public class When_generating_human_readable_string_for_all_explicit : DisableMotorsCommand_Tests
    {
        public When_generating_human_readable_string_for_all_explicit() => Input = "M18XY";

        [Test]
        public void It_should_include_all_axes()
            => Subject.ToHumanReadableString().Should().Contain("X").And.Contain("Y");

        [Test]
        public void It_should_start_with_disable()
            => Subject.ToHumanReadableString().Should().StartWith("Disable");
    }

    public class When_generating_human_readable_string_with_timeout : DisableMotorsCommand_Tests
    {
        public When_generating_human_readable_string_with_timeout() => Input = "M18 S600";

        [Test]
        public void It_should_include_timeout_text()
            => Subject.ToHumanReadableString().Should().Contain("timeout");

        [Test]
        public void It_should_include_timeout_value()
            => Subject.ToHumanReadableString().Should().Contain("600");

        [Test]
        public void It_should_include_seconds_indicator()
            => Subject.ToHumanReadableString().Should().Contain("s");
    }

    #endregion

    #region Edge Cases

    public class When_parsing_with_extra_whitespace : DisableMotorsCommand_Tests
    {
        public When_parsing_with_extra_whitespace() => Input = "M18XY";

        [Test]
        public void It_should_disable_X()
            => Subject.X.Should().BeTrue();

        [Test]
        public void It_should_disable_Y()
            => Subject.Y.Should().BeTrue();

        [Test]
        public void It_should_not_disable_Z()
            => Subject.Z.Should().BeFalse();

        [Test]
        public void It_should_not_disable_E()
            => Subject.E.Should().BeFalse();
    }

    public class When_parsing_with_multiple_X_parameters : DisableMotorsCommand_Tests
    {
        public When_parsing_with_multiple_X_parameters() => Input = "M18XYX";

        [Test]
        public void It_should_disable_X()
            => Subject.X.Should().BeTrue();

        [Test]
        public void It_should_disable_Y()
            => Subject.Y.Should().BeTrue();

        [Test]
        public void It_should_not_disable_Z()
            => Subject.Z.Should().BeFalse();
    }

    public class When_parsing_with_other_parameters : DisableMotorsCommand_Tests
    {
        public When_parsing_with_other_parameters() => Input = "M18 X F1000";

        [Test]
        public void It_should_disable_X()
            => Subject.X.Should().BeTrue();

        [Test]
        public void It_should_not_disable_Y()
            => Subject.Y.Should().BeFalse();

        [Test]
        public void It_should_not_disable_Z()
            => Subject.Z.Should().BeFalse();

        [Test]
        public void It_should_not_disable_E()
            => Subject.E.Should().BeFalse();
    }

    #endregion
}
