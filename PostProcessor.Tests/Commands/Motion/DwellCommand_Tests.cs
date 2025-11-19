using System;
using FluentAssertions;
using NUnit.Framework;
using PostProcessor.Core.GCodes.Core;
using DwellCommand = PostProcessor.Core.GCodes.Motion.DwellCommand;

namespace PostProcessor.Tests.Commands.Motion;

[TestFixture]
public class DwellCommand_Tests
{
    protected string Input = string.Empty;
    protected Lazy<DwellCommand> _sut;
    protected DwellCommand Subject => _sut.Value;

    public DwellCommand_Tests()
        => _sut = new(() => new(new(Input)));

    #region P Parameter Tests (Milliseconds)

    public class When_parsing_dwell_with_P_parameter : DwellCommand_Tests
    {
        public When_parsing_dwell_with_P_parameter() => Input = "G4 P500";

        [Test]
        public void It_should_parse_P_value()
            => Subject.P.Should().Be(500);

        [Test]
        public void It_should_not_have_S_value()
            => Subject.S.Should().BeNull();

        [Test]
        public void It_should_have_command_number_4()
            => Subject.CommandNumber.Should().Be(4);
    }

    public class When_parsing_dwell_with_decimal_P_parameter : DwellCommand_Tests
    {
        public When_parsing_dwell_with_decimal_P_parameter() => Input = "G4 P250.5";

        [Test]
        public void It_should_parse_decimal_P_value()
            => Subject.P.Should().Be(250.5m);

        [Test]
        public void It_should_not_have_S_value()
            => Subject.S.Should().BeNull();
    }

    public class When_parsing_dwell_with_zero_P : DwellCommand_Tests
    {
        public When_parsing_dwell_with_zero_P() => Input = "G4 P0";

        [Test]
        public void It_should_parse_zero_P_value()
            => Subject.P.Should().Be(0);

        [Test]
        public void It_should_not_have_S_value()
            => Subject.S.Should().BeNull();
    }

    public class When_parsing_dwell_with_large_P_value : DwellCommand_Tests
    {
        public When_parsing_dwell_with_large_P_value() => Input = "G4 P10000";

        [Test]
        public void It_should_parse_large_P_value()
            => Subject.P.Should().Be(10000);
    }

    #endregion

    #region S Parameter Tests (Seconds)

    public class When_parsing_dwell_with_S_parameter : DwellCommand_Tests
    {
        public When_parsing_dwell_with_S_parameter() => Input = "G4 S2";

        [Test]
        public void It_should_parse_S_value()
            => Subject.S.Should().Be(2);

        [Test]
        public void It_should_not_have_P_value()
            => Subject.P.Should().BeNull();

        [Test]
        public void It_should_have_command_number_4()
            => Subject.CommandNumber.Should().Be(4);
    }

    public class When_parsing_dwell_with_decimal_S_parameter : DwellCommand_Tests
    {
        public When_parsing_dwell_with_decimal_S_parameter() => Input = "G4 S1.5";

        [Test]
        public void It_should_parse_decimal_S_value()
            => Subject.S.Should().Be(1.5m);

        [Test]
        public void It_should_not_have_P_value()
            => Subject.P.Should().BeNull();
    }

    public class When_parsing_dwell_with_zero_S : DwellCommand_Tests
    {
        public When_parsing_dwell_with_zero_S() => Input = "G4 S0";

        [Test]
        public void It_should_parse_zero_S_value()
            => Subject.S.Should().Be(0);

        [Test]
        public void It_should_not_have_P_value()
            => Subject.P.Should().BeNull();
    }

    public class When_parsing_dwell_with_large_S_value : DwellCommand_Tests
    {
        public When_parsing_dwell_with_large_S_value() => Input = "G4 S60";

        [Test]
        public void It_should_parse_large_S_value()
            => Subject.S.Should().Be(60);
    }

    #endregion

    #region Both P and S Parameters

    public class When_parsing_dwell_with_both_P_and_S : DwellCommand_Tests
    {
        public When_parsing_dwell_with_both_P_and_S() => Input = "G4 P500 S2";

        [Test]
        public void It_should_parse_P_value()
            => Subject.P.Should().Be(500);

        [Test]
        public void It_should_parse_S_value()
            => Subject.S.Should().Be(2);
    }

    public class When_parsing_dwell_with_S_then_P : DwellCommand_Tests
    {
        public When_parsing_dwell_with_S_then_P() => Input = "G4 S2 P500";

        [Test]
        public void It_should_parse_P_value()
            => Subject.P.Should().Be(500);

        [Test]
        public void It_should_parse_S_value()
            => Subject.S.Should().Be(2);
    }

    #endregion

    #region No Parameters

    public class When_parsing_dwell_with_no_parameters : DwellCommand_Tests
    {
        public When_parsing_dwell_with_no_parameters() => Input = "G4";

        [Test]
        public void It_should_not_have_P_value()
            => Subject.P.Should().BeNull();

        [Test]
        public void It_should_not_have_S_value()
            => Subject.S.Should().BeNull();

        [Test]
        public void It_should_have_command_number_4()
            => Subject.CommandNumber.Should().Be(4);
    }

    #endregion

    #region Compact Format Tests

    public class When_parsing_compact_format_with_P : DwellCommand_Tests
    {
        public When_parsing_compact_format_with_P() => Input = "G4P1000";

        [Test]
        public void It_should_parse_P_value()
            => Subject.P.Should().Be(1000);

        [Test]
        public void It_should_not_have_S_value()
            => Subject.S.Should().BeNull();
    }

    public class When_parsing_compact_format_with_S : DwellCommand_Tests
    {
        public When_parsing_compact_format_with_S() => Input = "G4S3";

        [Test]
        public void It_should_parse_S_value()
            => Subject.S.Should().Be(3);

        [Test]
        public void It_should_not_have_P_value()
            => Subject.P.Should().BeNull();
    }

    public class When_parsing_compact_format_with_both : DwellCommand_Tests
    {
        public When_parsing_compact_format_with_both() => Input = "G4P500S2";

        [Test]
        public void It_should_parse_P_value()
            => Subject.P.Should().Be(500);

        [Test]
        public void It_should_parse_S_value()
            => Subject.S.Should().Be(2);
    }

    #endregion

    #region Comment Handling Tests

    public class When_parsing_with_trailing_comment : DwellCommand_Tests
    {
        public When_parsing_with_trailing_comment() => Input = "G4 P500 ; pause for half second";

        [Test]
        public void It_should_parse_P_value()
            => Subject.P.Should().Be(500);

        [Test]
        public void It_should_not_have_S_value()
            => Subject.S.Should().BeNull();
    }

    public class When_parsing_with_comment_on_no_parameters : DwellCommand_Tests
    {
        public When_parsing_with_comment_on_no_parameters() => Input = "G4 ; pause";

        [Test]
        public void It_should_not_have_P_value()
            => Subject.P.Should().BeNull();

        [Test]
        public void It_should_not_have_S_value()
            => Subject.S.Should().BeNull();
    }

    public class When_parsing_with_comment_and_both_parameters : DwellCommand_Tests
    {
        public When_parsing_with_comment_and_both_parameters() => Input = "G4 P1000 S1 ; test dwell";

        [Test]
        public void It_should_parse_P_value()
            => Subject.P.Should().Be(1000);

        [Test]
        public void It_should_parse_S_value()
            => Subject.S.Should().Be(1);
    }

    #endregion

    #region Case Insensitivity Tests

    public class When_parsing_lowercase_p : DwellCommand_Tests
    {
        public When_parsing_lowercase_p() => Input = "G4 p500";

        [Test]
        public void It_should_parse_P_value()
            => Subject.P.Should().Be(500);
    }

    public class When_parsing_lowercase_s : DwellCommand_Tests
    {
        public When_parsing_lowercase_s() => Input = "G4 s2";

        [Test]
        public void It_should_parse_S_value()
            => Subject.S.Should().Be(2);
    }

    public class When_parsing_mixed_case : DwellCommand_Tests
    {
        public When_parsing_mixed_case() => Input = "G4 p500 S2";

        [Test]
        public void It_should_parse_P_value()
            => Subject.P.Should().Be(500);

        [Test]
        public void It_should_parse_S_value()
            => Subject.S.Should().Be(2);
    }

    #endregion

    #region Negative Values Tests

    public class When_parsing_negative_P_value : DwellCommand_Tests
    {
        public When_parsing_negative_P_value() => Input = "G4 P-500";

        [Test]
        public void It_should_parse_negative_P_value()
            => Subject.P.Should().Be(-500);
    }

    public class When_parsing_negative_S_value : DwellCommand_Tests
    {
        public When_parsing_negative_S_value() => Input = "G4 S-2";

        [Test]
        public void It_should_parse_negative_S_value()
            => Subject.S.Should().Be(-2);
    }

    #endregion

    #region Human Readable String Tests

    public class When_generating_human_readable_string_for_P_only : DwellCommand_Tests
    {
        public When_generating_human_readable_string_for_P_only() => Input = "G4 P500";

        [Test]
        public void It_should_include_P_value()
            => Subject.ToHumanReadableString().Should().Contain("P=500ms");

        [Test]
        public void It_should_not_include_S_value()
            => Subject.ToHumanReadableString().Should().NotContain("S=");

        [Test]
        public void It_should_start_with_motion_prefix()
            => Subject.ToHumanReadableString().Should().StartWith("(motion)");

        [Test]
        public void It_should_include_dwell_text()
            => Subject.ToHumanReadableString().Should().Contain("Dwell");
    }

    public class When_generating_human_readable_string_for_S_only : DwellCommand_Tests
    {
        public When_generating_human_readable_string_for_S_only() => Input = "G4 S2";

        [Test]
        public void It_should_include_S_value()
            => Subject.ToHumanReadableString().Should().Contain("S=2s");

        [Test]
        public void It_should_not_include_P_value()
            => Subject.ToHumanReadableString().Should().NotContain("P=");

        [Test]
        public void It_should_start_with_motion_prefix()
            => Subject.ToHumanReadableString().Should().StartWith("(motion)");

        [Test]
        public void It_should_include_dwell_text()
            => Subject.ToHumanReadableString().Should().Contain("Dwell");
    }

    public class When_generating_human_readable_string_for_both_parameters : DwellCommand_Tests
    {
        public When_generating_human_readable_string_for_both_parameters() => Input = "G4 P500 S2";

        [Test]
        public void It_should_include_P_value()
            => Subject.ToHumanReadableString().Should().Contain("P=500ms");

        [Test]
        public void It_should_include_S_value()
            => Subject.ToHumanReadableString().Should().Contain("S=2s");

        [Test]
        public void It_should_start_with_motion_prefix()
            => Subject.ToHumanReadableString().Should().StartWith("(motion)");

        [Test]
        public void It_should_include_dwell_text()
            => Subject.ToHumanReadableString().Should().Contain("Dwell");
    }

    public class When_generating_human_readable_string_for_no_parameters : DwellCommand_Tests
    {
        public When_generating_human_readable_string_for_no_parameters() => Input = "G4";

        [Test]
        public void It_should_indicate_no_duration()
            => Subject.ToHumanReadableString().Should().Contain("no duration specified");

        [Test]
        public void It_should_start_with_motion_prefix()
            => Subject.ToHumanReadableString().Should().StartWith("(motion)");

        [Test]
        public void It_should_include_dwell_text()
            => Subject.ToHumanReadableString().Should().Contain("Dwell");
    }

    #endregion

    #region Edge Cases

    public class When_parsing_with_extra_whitespace : DwellCommand_Tests
    {
        public When_parsing_with_extra_whitespace() => Input = "G4   P500   S2";

        [Test]
        public void It_should_parse_P_value()
            => Subject.P.Should().Be(500);

        [Test]
        public void It_should_parse_S_value()
            => Subject.S.Should().Be(2);
    }

    public class When_parsing_with_very_small_decimal_P : DwellCommand_Tests
    {
        public When_parsing_with_very_small_decimal_P() => Input = "G4 P0.1";

        [Test]
        public void It_should_parse_small_P_value()
            => Subject.P.Should().Be(0.1m);
    }

    public class When_parsing_with_very_small_decimal_S : DwellCommand_Tests
    {
        public When_parsing_with_very_small_decimal_S() => Input = "G4 S0.001";

        [Test]
        public void It_should_parse_small_S_value()
            => Subject.S.Should().Be(0.001m);
    }

    public class When_parsing_with_other_parameters_ignored : DwellCommand_Tests
    {
        public When_parsing_with_other_parameters_ignored() => Input = "G4 P500 X10 Y20";

        [Test]
        public void It_should_parse_P_value()
            => Subject.P.Should().Be(500);

        [Test]
        public void It_should_not_have_S_value()
            => Subject.S.Should().BeNull();
    }

    #endregion
}
