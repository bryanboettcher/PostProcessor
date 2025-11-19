using System;
using FluentAssertions;
using NUnit.Framework;
using PostProcessor.Core.GCodes;
using PostProcessor.Core.GCodes.MotorControl;

namespace PostProcessor.Tests.Commands.MotorControl;

[TestFixture]
public class DisableMotorsAltCommand_Tests
{
    protected string Input = string.Empty;
    protected Lazy<DisableMotorsAltCommand> _sut;
    protected DisableMotorsAltCommand Subject => _sut.Value;

    public DisableMotorsAltCommand_Tests()
        => _sut = new(() => new(new(Input)));

    #region Disable All Motors Tests

    public class When_parsing_M84_with_no_parameters : DisableMotorsAltCommand_Tests
    {
        public When_parsing_M84_with_no_parameters() => Input = "M84";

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

    public class When_parsing_M84_with_comment_only : DisableMotorsAltCommand_Tests
    {
        public When_parsing_M84_with_comment_only() => Input = "M84 ; disable all motors";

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

    public class When_parsing_M84_X_only : DisableMotorsAltCommand_Tests
    {
        public When_parsing_M84_X_only() => Input = "M84 X";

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

    public class When_parsing_M84_Y_only : DisableMotorsAltCommand_Tests
    {
        public When_parsing_M84_Y_only() => Input = "M84 Y";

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

    public class When_parsing_M84_Z_only : DisableMotorsAltCommand_Tests
    {
        public When_parsing_M84_Z_only() => Input = "M84 Z";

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

    public class When_parsing_M84_E_only : DisableMotorsAltCommand_Tests
    {
        public When_parsing_M84_E_only() => Input = "M84 E";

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

    public class When_parsing_M84_X_and_Y : DisableMotorsAltCommand_Tests
    {
        public When_parsing_M84_X_and_Y() => Input = "M84 X Y";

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

    public class When_parsing_M84_multiple_axes : DisableMotorsAltCommand_Tests
    {
        public When_parsing_M84_multiple_axes() => Input = "M84XY";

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
        public void It_should_not_have_disable_all_true_when_explicit()
            => Subject.DisableAll.Should().BeFalse();
    }

    #endregion

    #region Timeout Parameter Tests

    public class When_parsing_M84_with_timeout_only : DisableMotorsAltCommand_Tests
    {
        public When_parsing_M84_with_timeout_only() => Input = "M84 S300";

        [Test]
        public void It_should_have_timeout_of_300()
            => Subject.S.Should().Be(300);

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

    public class When_parsing_M84_E_with_timeout : DisableMotorsAltCommand_Tests
    {
        public When_parsing_M84_E_with_timeout() => Input = "M84 E S500";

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
        public void It_should_have_timeout_of_500()
            => Subject.S.Should().Be(500);
    }

    public class When_parsing_M84_with_zero_timeout : DisableMotorsAltCommand_Tests
    {
        public When_parsing_M84_with_zero_timeout() => Input = "M84 S0";

        [Test]
        public void It_should_have_timeout_of_zero()
            => Subject.S.Should().Be(0);

        [Test]
        public void It_should_have_disable_all_true()
            => Subject.DisableAll.Should().BeTrue();
    }

    #endregion

    #region Compact Format Tests

    public class When_parsing_compact_format_XYZ : DisableMotorsAltCommand_Tests
    {
        public When_parsing_compact_format_XYZ() => Input = "M84XY";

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

    #region Comment Handling Tests

    public class When_parsing_with_trailing_comment : DisableMotorsAltCommand_Tests
    {
        public When_parsing_with_trailing_comment() => Input = "M84X; disable X motor";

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

    public class When_parsing_lowercase : DisableMotorsAltCommand_Tests
    {
        public When_parsing_lowercase() => Input = "M84 x y z";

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

    public class When_parsing_mixed_case : DisableMotorsAltCommand_Tests
    {
        public When_parsing_mixed_case() => Input = "M84 X y E";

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
        public void It_should_disable_E()
            => Subject.E.Should().BeTrue();
    }

    #endregion

    #region Human Readable String Tests

    public class When_generating_human_readable_string_for_disable_all : DisableMotorsAltCommand_Tests
    {
        public When_generating_human_readable_string_for_disable_all() => Input = "M84";

        [Test]
        public void It_should_include_all_motors_text()
            => Subject.ToHumanReadableString().Should().Contain("All Motors");

        [Test]
        public void It_should_start_with_disable()
            => Subject.ToHumanReadableString().Should().StartWith("Disable");
    }

    public class When_generating_human_readable_string_for_single_axis : DisableMotorsAltCommand_Tests
    {
        public When_generating_human_readable_string_for_single_axis() => Input = "M84 E";

        [Test]
        public void It_should_include_E()
            => Subject.ToHumanReadableString().Should().Contain("E");

        [Test]
        public void It_should_start_with_disable()
            => Subject.ToHumanReadableString().Should().StartWith("Disable");

        [Test]
        public void It_should_not_include_X()
            => Subject.ToHumanReadableString().Should().NotContain("X");
    }

    public class When_generating_human_readable_string_for_multiple_axes : DisableMotorsAltCommand_Tests
    {
        public When_generating_human_readable_string_for_multiple_axes() => Input = "M84XY";

        [Test]
        public void It_should_include_all_specified_axes()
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

    public class When_generating_human_readable_string_with_timeout : DisableMotorsAltCommand_Tests
    {
        public When_generating_human_readable_string_with_timeout() => Input = "M84 S300";

        [Test]
        public void It_should_include_timeout_text()
            => Subject.ToHumanReadableString().Should().Contain("timeout");

        [Test]
        public void It_should_include_timeout_value()
            => Subject.ToHumanReadableString().Should().Contain("300");

        [Test]
        public void It_should_include_seconds_indicator()
            => Subject.ToHumanReadableString().Should().Contain("s");
    }

    #endregion

    #region Edge Cases

    public class When_parsing_with_extra_whitespace : DisableMotorsAltCommand_Tests
    {
        public When_parsing_with_extra_whitespace() => Input = "M84XY";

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

    public class When_parsing_with_multiple_same_parameters : DisableMotorsAltCommand_Tests
    {
        public When_parsing_with_multiple_same_parameters() => Input = "M84XYX";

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
}
