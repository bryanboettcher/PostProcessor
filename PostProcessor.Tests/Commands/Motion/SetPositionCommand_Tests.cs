using System;
using FluentAssertions;
using NUnit.Framework;
using PostProcessor.Core.GCodes;
using PostProcessor.Core.GCodes.Motion;

namespace PostProcessor.Tests.Commands.Motion;

[TestFixture]
public class SetPositionCommand_Tests
{
    protected string Input = string.Empty;
    protected Lazy<SetPositionCommand> _sut;
    protected SetPositionCommand Subject => _sut.Value;

    public SetPositionCommand_Tests()
        => _sut = new(() => new(new(Input)));

    #region Basic Single-Axis Tests

    public class When_parsing_set_all_axes_to_zero : SetPositionCommand_Tests
    {
        public When_parsing_set_all_axes_to_zero() => Input = "G92 X0 Y0 Z0 E0";

        [Test]
        public void It_should_parse_X_as_zero()
            => Subject.X.Should().Be(0);

        [Test]
        public void It_should_parse_Y_as_zero()
            => Subject.Y.Should().Be(0);

        [Test]
        public void It_should_parse_Z_as_zero()
            => Subject.Z.Should().Be(0);

        [Test]
        public void It_should_parse_E_as_zero()
            => Subject.E.Should().Be(0);

        [Test]
        public void It_should_have_any_axis()
            => Subject.HasAnyAxis.Should().BeTrue();

        [Test]
        public void It_should_be_full_reset()
            => Subject.IsFullReset.Should().BeTrue();
    }

    public class When_parsing_set_X_only : SetPositionCommand_Tests
    {
        public When_parsing_set_X_only() => Input = "G92 X10";

        [Test]
        public void It_should_parse_X()
            => Subject.X.Should().Be(10);

        [Test]
        public void It_should_not_have_Y()
            => Subject.Y.Should().BeNull();

        [Test]
        public void It_should_not_have_Z()
            => Subject.Z.Should().BeNull();

        [Test]
        public void It_should_not_have_E()
            => Subject.E.Should().BeNull();

        [Test]
        public void It_should_have_any_axis()
            => Subject.HasAnyAxis.Should().BeTrue();

        [Test]
        public void It_should_not_be_full_reset()
            => Subject.IsFullReset.Should().BeFalse();
    }

    public class When_parsing_set_Y_only : SetPositionCommand_Tests
    {
        public When_parsing_set_Y_only() => Input = "G92 Y20";

        [Test]
        public void It_should_parse_Y()
            => Subject.Y.Should().Be(20);

        [Test]
        public void It_should_not_have_X()
            => Subject.X.Should().BeNull();

        [Test]
        public void It_should_not_have_Z()
            => Subject.Z.Should().BeNull();

        [Test]
        public void It_should_not_have_E()
            => Subject.E.Should().BeNull();

        [Test]
        public void It_should_have_any_axis()
            => Subject.HasAnyAxis.Should().BeTrue();
    }

    public class When_parsing_set_Z_only : SetPositionCommand_Tests
    {
        public When_parsing_set_Z_only() => Input = "G92 Z5.5";

        [Test]
        public void It_should_parse_Z()
            => Subject.Z.Should().Be(5.5m);

        [Test]
        public void It_should_not_have_X()
            => Subject.X.Should().BeNull();

        [Test]
        public void It_should_not_have_Y()
            => Subject.Y.Should().BeNull();

        [Test]
        public void It_should_not_have_E()
            => Subject.E.Should().BeNull();

        [Test]
        public void It_should_have_any_axis()
            => Subject.HasAnyAxis.Should().BeTrue();
    }

    public class When_parsing_set_E_only : SetPositionCommand_Tests
    {
        public When_parsing_set_E_only() => Input = "G92 E0";

        [Test]
        public void It_should_parse_E_as_zero()
            => Subject.E.Should().Be(0);

        [Test]
        public void It_should_not_have_X()
            => Subject.X.Should().BeNull();

        [Test]
        public void It_should_not_have_Y()
            => Subject.Y.Should().BeNull();

        [Test]
        public void It_should_not_have_Z()
            => Subject.Z.Should().BeNull();

        [Test]
        public void It_should_have_any_axis()
            => Subject.HasAnyAxis.Should().BeTrue();
    }

    #endregion

    #region Multi-Axis Tests

    public class When_parsing_set_X_and_Y : SetPositionCommand_Tests
    {
        public When_parsing_set_X_and_Y() => Input = "G92 X0 Y0";

        [Test]
        public void It_should_parse_X()
            => Subject.X.Should().Be(0);

        [Test]
        public void It_should_parse_Y()
            => Subject.Y.Should().Be(0);

        [Test]
        public void It_should_not_have_Z()
            => Subject.Z.Should().BeNull();

        [Test]
        public void It_should_not_have_E()
            => Subject.E.Should().BeNull();

        [Test]
        public void It_should_have_any_axis()
            => Subject.HasAnyAxis.Should().BeTrue();

        [Test]
        public void It_should_not_be_full_reset()
            => Subject.IsFullReset.Should().BeFalse();
    }

    public class When_parsing_set_X_and_E : SetPositionCommand_Tests
    {
        public When_parsing_set_X_and_E() => Input = "G92 X100 E0";

        [Test]
        public void It_should_parse_X()
            => Subject.X.Should().Be(100);

        [Test]
        public void It_should_parse_E()
            => Subject.E.Should().Be(0);

        [Test]
        public void It_should_not_have_Y()
            => Subject.Y.Should().BeNull();

        [Test]
        public void It_should_not_have_Z()
            => Subject.Z.Should().BeNull();

        [Test]
        public void It_should_have_any_axis()
            => Subject.HasAnyAxis.Should().BeTrue();
    }

    public class When_parsing_set_all_axes : SetPositionCommand_Tests
    {
        public When_parsing_set_all_axes() => Input = "G92 X10 Y20 Z0.5 E5";

        [Test]
        public void It_should_parse_X()
            => Subject.X.Should().Be(10);

        [Test]
        public void It_should_parse_Y()
            => Subject.Y.Should().Be(20);

        [Test]
        public void It_should_parse_Z()
            => Subject.Z.Should().Be(0.5m);

        [Test]
        public void It_should_parse_E()
            => Subject.E.Should().Be(5);

        [Test]
        public void It_should_have_any_axis()
            => Subject.HasAnyAxis.Should().BeTrue();

        [Test]
        public void It_should_not_be_full_reset()
            => Subject.IsFullReset.Should().BeFalse();
    }

    public class When_parsing_set_Z_and_E : SetPositionCommand_Tests
    {
        public When_parsing_set_Z_and_E() => Input = "G92 Z10 E2.5";

        [Test]
        public void It_should_parse_Z()
            => Subject.Z.Should().Be(10);

        [Test]
        public void It_should_parse_E()
            => Subject.E.Should().Be(2.5m);

        [Test]
        public void It_should_not_have_X()
            => Subject.X.Should().BeNull();

        [Test]
        public void It_should_not_have_Y()
            => Subject.Y.Should().BeNull();

        [Test]
        public void It_should_have_any_axis()
            => Subject.HasAnyAxis.Should().BeTrue();
    }

    #endregion

    #region Compact Format Tests

    public class When_parsing_compact_format : SetPositionCommand_Tests
    {
        public When_parsing_compact_format() => Input = "G92X0Y0Z0E0";

        [Test]
        public void It_should_parse_all_parameters_correctly()
        {
            Subject.X.Should().Be(0);
            Subject.Y.Should().Be(0);
            Subject.Z.Should().Be(0);
            Subject.E.Should().Be(0);
        }

        [Test]
        public void It_should_be_full_reset()
            => Subject.IsFullReset.Should().BeTrue();
    }

    public class When_parsing_compact_format_partial : SetPositionCommand_Tests
    {
        public When_parsing_compact_format_partial() => Input = "G92X10Y20";

        [Test]
        public void It_should_parse_X()
            => Subject.X.Should().Be(10);

        [Test]
        public void It_should_parse_Y()
            => Subject.Y.Should().Be(20);

        [Test]
        public void It_should_not_have_Z()
            => Subject.Z.Should().BeNull();

        [Test]
        public void It_should_not_have_E()
            => Subject.E.Should().BeNull();
    }

    #endregion

    #region Negative Values Tests

    public class When_parsing_negative_X_value : SetPositionCommand_Tests
    {
        public When_parsing_negative_X_value() => Input = "G92 X-10";

        [Test]
        public void It_should_parse_negative_X()
            => Subject.X.Should().Be(-10);

        [Test]
        public void It_should_have_any_axis()
            => Subject.HasAnyAxis.Should().BeTrue();
    }

    public class When_parsing_negative_values : SetPositionCommand_Tests
    {
        public When_parsing_negative_values() => Input = "G92 X-10 Y-5 Z-2.5";

        [Test]
        public void It_should_parse_negative_X()
            => Subject.X.Should().Be(-10);

        [Test]
        public void It_should_parse_negative_Y()
            => Subject.Y.Should().Be(-5);

        [Test]
        public void It_should_parse_negative_Z()
            => Subject.Z.Should().Be(-2.5m);

        [Test]
        public void It_should_have_any_axis()
            => Subject.HasAnyAxis.Should().BeTrue();
    }

    #endregion

    #region Decimal Precision Tests

    public class When_parsing_decimal_values : SetPositionCommand_Tests
    {
        public When_parsing_decimal_values() => Input = "G92 X1.234 Y5.678 Z0.123";

        [Test]
        public void It_should_parse_X_with_precision()
            => Subject.X.Should().Be(1.234m);

        [Test]
        public void It_should_parse_Y_with_precision()
            => Subject.Y.Should().Be(5.678m);

        [Test]
        public void It_should_parse_Z_with_precision()
            => Subject.Z.Should().Be(0.123m);

        [Test]
        public void It_should_have_any_axis()
            => Subject.HasAnyAxis.Should().BeTrue();
    }

    public class When_parsing_high_precision_values : SetPositionCommand_Tests
    {
        public When_parsing_high_precision_values() => Input = "G92 X10.123456 Y20.987654 Z5.555555 E3.333333";

        [Test]
        public void It_should_parse_high_precision_X()
            => Subject.X.Should().Be(10.123456m);

        [Test]
        public void It_should_parse_high_precision_Y()
            => Subject.Y.Should().Be(20.987654m);

        [Test]
        public void It_should_parse_high_precision_Z()
            => Subject.Z.Should().Be(5.555555m);

        [Test]
        public void It_should_parse_high_precision_E()
            => Subject.E.Should().Be(3.333333m);
    }

    #endregion

    #region Edge Case Tests

    public class When_parsing_no_parameters : SetPositionCommand_Tests
    {
        public When_parsing_no_parameters() => Input = "G92";

        [Test]
        public void It_should_not_have_X()
            => Subject.X.Should().BeNull();

        [Test]
        public void It_should_not_have_Y()
            => Subject.Y.Should().BeNull();

        [Test]
        public void It_should_not_have_Z()
            => Subject.Z.Should().BeNull();

        [Test]
        public void It_should_not_have_E()
            => Subject.E.Should().BeNull();

        [Test]
        public void It_should_not_have_any_axis()
            => Subject.HasAnyAxis.Should().BeFalse();

        [Test]
        public void It_should_not_be_full_reset()
            => Subject.IsFullReset.Should().BeFalse();
    }

    public class When_parsing_only_some_axes_zero : SetPositionCommand_Tests
    {
        public When_parsing_only_some_axes_zero() => Input = "G92 X0 Y10";

        [Test]
        public void It_should_parse_X()
            => Subject.X.Should().Be(0);

        [Test]
        public void It_should_parse_Y()
            => Subject.Y.Should().Be(10);

        [Test]
        public void It_should_not_be_full_reset()
            => Subject.IsFullReset.Should().BeFalse();
    }

    public class When_parsing_large_position_values : SetPositionCommand_Tests
    {
        public When_parsing_large_position_values() => Input = "G92 X1000 Y2000 Z500";

        [Test]
        public void It_should_parse_large_X()
            => Subject.X.Should().Be(1000);

        [Test]
        public void It_should_parse_large_Y()
            => Subject.Y.Should().Be(2000);

        [Test]
        public void It_should_parse_large_Z()
            => Subject.Z.Should().Be(500);

        [Test]
        public void It_should_have_any_axis()
            => Subject.HasAnyAxis.Should().BeTrue();
    }

    #endregion

    #region HasAnyAxis Property Tests

    public class When_checking_has_any_axis_with_X : SetPositionCommand_Tests
    {
        public When_checking_has_any_axis_with_X() => Input = "G92 X5";

        [Test]
        public void It_should_return_true()
            => Subject.HasAnyAxis.Should().BeTrue();
    }

    public class When_checking_has_any_axis_with_E : SetPositionCommand_Tests
    {
        public When_checking_has_any_axis_with_E() => Input = "G92 E1.5";

        [Test]
        public void It_should_return_true()
            => Subject.HasAnyAxis.Should().BeTrue();
    }

    public class When_checking_has_any_axis_with_none : SetPositionCommand_Tests
    {
        public When_checking_has_any_axis_with_none() => Input = "G92";

        [Test]
        public void It_should_return_false()
            => Subject.HasAnyAxis.Should().BeFalse();
    }

    #endregion

    #region IsFullReset Property Tests

    public class When_checking_is_full_reset_with_all_zeros : SetPositionCommand_Tests
    {
        public When_checking_is_full_reset_with_all_zeros() => Input = "G92 X0 Y0 Z0 E0";

        [Test]
        public void It_should_return_true()
            => Subject.IsFullReset.Should().BeTrue();
    }

    public class When_checking_is_full_reset_with_mixed_zeros : SetPositionCommand_Tests
    {
        public When_checking_is_full_reset_with_mixed_zeros() => Input = "G92 X0 Y0 Z0 E5";

        [Test]
        public void It_should_return_false()
            => Subject.IsFullReset.Should().BeFalse();
    }

    public class When_checking_is_full_reset_with_missing_axes : SetPositionCommand_Tests
    {
        public When_checking_is_full_reset_with_missing_axes() => Input = "G92 X0 Y0 Z0";

        [Test]
        public void It_should_return_false()
            => Subject.IsFullReset.Should().BeFalse();
    }

    public class When_checking_is_full_reset_with_no_axes : SetPositionCommand_Tests
    {
        public When_checking_is_full_reset_with_no_axes() => Input = "G92";

        [Test]
        public void It_should_return_false()
            => Subject.IsFullReset.Should().BeFalse();
    }

    #endregion

    #region ToHumanReadableString Tests

    public class When_generating_human_readable_string_no_axes : SetPositionCommand_Tests
    {
        public When_generating_human_readable_string_no_axes() => Input = "G92";

        [Test]
        public void It_should_indicate_no_axes()
            => Subject.ToHumanReadableString().Should().Contain("no axes specified");
    }

    public class When_generating_human_readable_string_full_reset : SetPositionCommand_Tests
    {
        public When_generating_human_readable_string_full_reset() => Input = "G92 X0 Y0 Z0 E0";

        [Test]
        public void It_should_indicate_reset_all_positions()
            => Subject.ToHumanReadableString().Should().Contain("Reset All Positions to Zero");
    }

    public class When_generating_human_readable_string_X_only : SetPositionCommand_Tests
    {
        public When_generating_human_readable_string_X_only() => Input = "G92 X10";

        [Test]
        public void It_should_include_X_value()
            => Subject.ToHumanReadableString().Should().Contain("X=10");

        [Test]
        public void It_should_not_include_Y()
            => Subject.ToHumanReadableString().Should().NotContain("Y=");

        [Test]
        public void It_should_not_include_Z()
            => Subject.ToHumanReadableString().Should().NotContain("Z=");

        [Test]
        public void It_should_not_include_E()
            => Subject.ToHumanReadableString().Should().NotContain("E=");
    }

    public class When_generating_human_readable_string_multiple_axes : SetPositionCommand_Tests
    {
        public When_generating_human_readable_string_multiple_axes() => Input = "G92 X10 Y20 Z5";

        [Test]
        public void It_should_include_X_value()
            => Subject.ToHumanReadableString().Should().Contain("X=10");

        [Test]
        public void It_should_include_Y_value()
            => Subject.ToHumanReadableString().Should().Contain("Y=20");

        [Test]
        public void It_should_include_Z_value()
            => Subject.ToHumanReadableString().Should().Contain("Z=5");

        [Test]
        public void It_should_not_include_E()
            => Subject.ToHumanReadableString().Should().NotContain("E=");
    }

    public class When_generating_human_readable_string_all_axes : SetPositionCommand_Tests
    {
        public When_generating_human_readable_string_all_axes() => Input = "G92 X10 Y20 Z5 E2";

        [Test]
        public void It_should_include_X_value()
            => Subject.ToHumanReadableString().Should().Contain("X=10");

        [Test]
        public void It_should_include_Y_value()
            => Subject.ToHumanReadableString().Should().Contain("Y=20");

        [Test]
        public void It_should_include_Z_value()
            => Subject.ToHumanReadableString().Should().Contain("Z=5");

        [Test]
        public void It_should_include_E_value()
            => Subject.ToHumanReadableString().Should().Contain("E=2");
    }

    public class When_generating_human_readable_string_E_only : SetPositionCommand_Tests
    {
        public When_generating_human_readable_string_E_only() => Input = "G92 E0";

        [Test]
        public void It_should_include_E_value()
            => Subject.ToHumanReadableString().Should().Contain("E=0");

        [Test]
        public void It_should_not_include_X()
            => Subject.ToHumanReadableString().Should().NotContain("X=");

        [Test]
        public void It_should_not_include_Y()
            => Subject.ToHumanReadableString().Should().NotContain("Y=");

        [Test]
        public void It_should_not_include_Z()
            => Subject.ToHumanReadableString().Should().NotContain("Z=");
    }

    #endregion

    #region Whitespace and Format Variations

    public class When_parsing_extra_spaces : SetPositionCommand_Tests
    {
        public When_parsing_extra_spaces() => Input = "G92  X10  Y20  Z5";

        [Test]
        public void It_should_parse_X()
            => Subject.X.Should().Be(10);

        [Test]
        public void It_should_parse_Y()
            => Subject.Y.Should().Be(20);

        [Test]
        public void It_should_parse_Z()
            => Subject.Z.Should().Be(5);
    }

    #endregion

    #region Special Case Tests

    public class When_parsing_E_with_positive_extrusion : SetPositionCommand_Tests
    {
        public When_parsing_E_with_positive_extrusion() => Input = "G92 E10.5";

        [Test]
        public void It_should_parse_positive_E()
            => Subject.E.Should().Be(10.5m);

        [Test]
        public void It_should_have_any_axis()
            => Subject.HasAnyAxis.Should().BeTrue();
    }

    public class When_parsing_E_with_negative_extrusion : SetPositionCommand_Tests
    {
        public When_parsing_E_with_negative_extrusion() => Input = "G92 E-5";

        [Test]
        public void It_should_parse_negative_E()
            => Subject.E.Should().Be(-5);

        [Test]
        public void It_should_have_any_axis()
            => Subject.HasAnyAxis.Should().BeTrue();
    }

    public class When_parsing_mixed_positive_and_negative : SetPositionCommand_Tests
    {
        public When_parsing_mixed_positive_and_negative() => Input = "G92 X-10 Y20 Z-5.5 E0";

        [Test]
        public void It_should_parse_negative_X()
            => Subject.X.Should().Be(-10);

        [Test]
        public void It_should_parse_positive_Y()
            => Subject.Y.Should().Be(20);

        [Test]
        public void It_should_parse_negative_Z()
            => Subject.Z.Should().Be(-5.5m);

        [Test]
        public void It_should_parse_E()
            => Subject.E.Should().Be(0);

        [Test]
        public void It_should_have_any_axis()
            => Subject.HasAnyAxis.Should().BeTrue();
    }

    #endregion
}
