using System;
using FluentAssertions;
using NUnit.Framework;
using PostProcessor.Core.GCodes.Core;
using PostProcessor.Core.GCodes.PrintControl;

namespace PostProcessor.Tests.Commands.PrintControl;

[TestFixture]
public class CancelObjectCommand_Tests
{
    protected string Input = string.Empty;
    protected Lazy<CancelObjectCommand> _sut;
    protected CancelObjectCommand Subject => _sut.Value;

    public CancelObjectCommand_Tests()
        => _sut = new(() => new(new(Input)));

    // ==================== M486 with T parameter (total objects) ====================
    public class When_parsing_M486_with_total_1 : CancelObjectCommand_Tests
    {
        public When_parsing_M486_with_total_1() => Input = "M486 T1";

        [Test]
        public void It_should_parse_T_parameter() => Subject.T.Should().Be(1);

        [Test]
        public void It_should_not_have_S_parameter() => Subject.S.Should().BeNull();

        [Test]
        public void It_should_not_have_P_parameter() => Subject.P.Should().BeNull();

        [Test]
        public void It_should_not_have_U_parameter() => Subject.U.Should().BeNull();

        [Test]
        public void It_should_not_have_C_parameter() => Subject.C.Should().BeNull();

        [Test]
        public void It_should_generate_correct_human_readable_string()
            => Subject.ToHumanReadableString().Should().Be("(print) Cancel Object: Total=1");
    }

    public class When_parsing_M486_with_total_5 : CancelObjectCommand_Tests
    {
        public When_parsing_M486_with_total_5() => Input = "M486 T5";

        [Test]
        public void It_should_parse_T_parameter() => Subject.T.Should().Be(5);

        [Test]
        public void It_should_generate_correct_human_readable_string()
            => Subject.ToHumanReadableString().Should().Be("(print) Cancel Object: Total=5");
    }

    public class When_parsing_M486_with_total_10 : CancelObjectCommand_Tests
    {
        public When_parsing_M486_with_total_10() => Input = "M486 T10";

        [Test]
        public void It_should_parse_T_parameter() => Subject.T.Should().Be(10);

        [Test]
        public void It_should_generate_correct_human_readable_string()
            => Subject.ToHumanReadableString().Should().Be("(print) Cancel Object: Total=10");
    }

    public class When_parsing_M486_with_total_20 : CancelObjectCommand_Tests
    {
        public When_parsing_M486_with_total_20() => Input = "M486 T20";

        [Test]
        public void It_should_parse_T_parameter() => Subject.T.Should().Be(20);

        [Test]
        public void It_should_generate_correct_human_readable_string()
            => Subject.ToHumanReadableString().Should().Be("(print) Cancel Object: Total=20");
    }

    // ==================== M486 with S parameter (start object) ====================
    public class When_parsing_M486_with_start_0 : CancelObjectCommand_Tests
    {
        public When_parsing_M486_with_start_0() => Input = "M486 S0";

        [Test]
        public void It_should_parse_S_parameter() => Subject.S.Should().Be(0);

        [Test]
        public void It_should_not_have_T_parameter() => Subject.T.Should().BeNull();

        [Test]
        public void It_should_generate_correct_human_readable_string()
            => Subject.ToHumanReadableString().Should().Be("(print) Cancel Object: Start=0");
    }

    public class When_parsing_M486_with_start_1 : CancelObjectCommand_Tests
    {
        public When_parsing_M486_with_start_1() => Input = "M486 S1";

        [Test]
        public void It_should_parse_S_parameter() => Subject.S.Should().Be(1);

        [Test]
        public void It_should_generate_correct_human_readable_string()
            => Subject.ToHumanReadableString().Should().Be("(print) Cancel Object: Start=1");
    }

    public class When_parsing_M486_with_start_5 : CancelObjectCommand_Tests
    {
        public When_parsing_M486_with_start_5() => Input = "M486 S5";

        [Test]
        public void It_should_parse_S_parameter() => Subject.S.Should().Be(5);

        [Test]
        public void It_should_generate_correct_human_readable_string()
            => Subject.ToHumanReadableString().Should().Be("(print) Cancel Object: Start=5");
    }

    // ==================== M486 with P parameter (cancel object) ====================
    public class When_parsing_M486_with_cancel_minus_1 : CancelObjectCommand_Tests
    {
        public When_parsing_M486_with_cancel_minus_1() => Input = "M486 P-1";

        [Test]
        public void It_should_parse_P_parameter() => Subject.P.Should().Be(-1);

        [Test]
        public void It_should_generate_correct_human_readable_string()
            => Subject.ToHumanReadableString().Should().Be("(print) Cancel Object: Cancel=-1");
    }

    public class When_parsing_M486_with_cancel_0 : CancelObjectCommand_Tests
    {
        public When_parsing_M486_with_cancel_0() => Input = "M486 P0";

        [Test]
        public void It_should_parse_P_parameter() => Subject.P.Should().Be(0);

        [Test]
        public void It_should_generate_correct_human_readable_string()
            => Subject.ToHumanReadableString().Should().Be("(print) Cancel Object: Cancel=0");
    }

    public class When_parsing_M486_with_cancel_2 : CancelObjectCommand_Tests
    {
        public When_parsing_M486_with_cancel_2() => Input = "M486 P2";

        [Test]
        public void It_should_parse_P_parameter() => Subject.P.Should().Be(2);

        [Test]
        public void It_should_generate_correct_human_readable_string()
            => Subject.ToHumanReadableString().Should().Be("(print) Cancel Object: Cancel=2");
    }

    public class When_parsing_M486_with_cancel_5 : CancelObjectCommand_Tests
    {
        public When_parsing_M486_with_cancel_5() => Input = "M486 P5";

        [Test]
        public void It_should_parse_P_parameter() => Subject.P.Should().Be(5);

        [Test]
        public void It_should_generate_correct_human_readable_string()
            => Subject.ToHumanReadableString().Should().Be("(print) Cancel Object: Cancel=5");
    }

    // ==================== M486 with U parameter (un-cancel object) ====================
    public class When_parsing_M486_with_un_cancel_0 : CancelObjectCommand_Tests
    {
        public When_parsing_M486_with_un_cancel_0() => Input = "M486 U0";

        [Test]
        public void It_should_parse_U_parameter() => Subject.U.Should().Be(0);

        [Test]
        public void It_should_generate_correct_human_readable_string()
            => Subject.ToHumanReadableString().Should().Be("(print) Cancel Object: Restore=0");
    }

    public class When_parsing_M486_with_un_cancel_1 : CancelObjectCommand_Tests
    {
        public When_parsing_M486_with_un_cancel_1() => Input = "M486 U1";

        [Test]
        public void It_should_parse_U_parameter() => Subject.U.Should().Be(1);

        [Test]
        public void It_should_generate_correct_human_readable_string()
            => Subject.ToHumanReadableString().Should().Be("(print) Cancel Object: Restore=1");
    }

    public class When_parsing_M486_with_un_cancel_5 : CancelObjectCommand_Tests
    {
        public When_parsing_M486_with_un_cancel_5() => Input = "M486 U5";

        [Test]
        public void It_should_parse_U_parameter() => Subject.U.Should().Be(5);

        [Test]
        public void It_should_generate_correct_human_readable_string()
            => Subject.ToHumanReadableString().Should().Be("(print) Cancel Object: Restore=5");
    }

    // ==================== M486 with C parameter (current object) ====================
    public class When_parsing_M486_with_current_0 : CancelObjectCommand_Tests
    {
        public When_parsing_M486_with_current_0() => Input = "M486 C0";

        [Test]
        public void It_should_parse_C_parameter() => Subject.C.Should().Be(0);

        [Test]
        public void It_should_generate_correct_human_readable_string()
            => Subject.ToHumanReadableString().Should().Be("(print) Cancel Object: Current=0");
    }

    public class When_parsing_M486_with_current_3 : CancelObjectCommand_Tests
    {
        public When_parsing_M486_with_current_3() => Input = "M486 C3";

        [Test]
        public void It_should_parse_C_parameter() => Subject.C.Should().Be(3);

        [Test]
        public void It_should_generate_correct_human_readable_string()
            => Subject.ToHumanReadableString().Should().Be("(print) Cancel Object: Current=3");
    }

    public class When_parsing_M486_with_current_5 : CancelObjectCommand_Tests
    {
        public When_parsing_M486_with_current_5() => Input = "M486 C5";

        [Test]
        public void It_should_parse_C_parameter() => Subject.C.Should().Be(5);

        [Test]
        public void It_should_generate_correct_human_readable_string()
            => Subject.ToHumanReadableString().Should().Be("(print) Cancel Object: Current=5");
    }

    // ==================== M486 with multiple parameters ====================
    public class When_parsing_M486_with_T_and_S : CancelObjectCommand_Tests
    {
        public When_parsing_M486_with_T_and_S() => Input = "M486 T5 S0";

        [Test]
        public void It_should_parse_T_parameter() => Subject.T.Should().Be(5);

        [Test]
        public void It_should_parse_S_parameter() => Subject.S.Should().Be(0);

        [Test]
        public void It_should_prioritize_T_in_human_readable()
            => Subject.ToHumanReadableString().Should().Be("(print) Cancel Object: Total=5");
    }

    public class When_parsing_M486_with_S_and_P : CancelObjectCommand_Tests
    {
        public When_parsing_M486_with_S_and_P() => Input = "M486 S1 P2";

        [Test]
        public void It_should_parse_S_parameter() => Subject.S.Should().Be(1);

        [Test]
        public void It_should_parse_P_parameter() => Subject.P.Should().Be(2);

        [Test]
        public void It_should_prioritize_S_in_human_readable()
            => Subject.ToHumanReadableString().Should().Be("(print) Cancel Object: Start=1");
    }

    public class When_parsing_M486_with_T_and_C : CancelObjectCommand_Tests
    {
        public When_parsing_M486_with_T_and_C() => Input = "M486 T5 C3";

        [Test]
        public void It_should_parse_T_parameter() => Subject.T.Should().Be(5);

        [Test]
        public void It_should_parse_C_parameter() => Subject.C.Should().Be(3);

        [Test]
        public void It_should_prioritize_T_in_human_readable()
            => Subject.ToHumanReadableString().Should().Be("(print) Cancel Object: Total=5");
    }

    public class When_parsing_M486_with_all_parameters : CancelObjectCommand_Tests
    {
        public When_parsing_M486_with_all_parameters() => Input = "M486 T10 S0 P2 U1 C3";

        [Test]
        public void It_should_parse_T_parameter() => Subject.T.Should().Be(10);

        [Test]
        public void It_should_parse_S_parameter() => Subject.S.Should().Be(0);

        [Test]
        public void It_should_parse_P_parameter() => Subject.P.Should().Be(2);

        [Test]
        public void It_should_parse_U_parameter() => Subject.U.Should().Be(1);

        [Test]
        public void It_should_parse_C_parameter() => Subject.C.Should().Be(3);

        [Test]
        public void It_should_prioritize_T_in_human_readable()
            => Subject.ToHumanReadableString().Should().Be("(print) Cancel Object: Total=10");
    }

    // ==================== M486 compact format ====================
    public class When_parsing_M486_compact_T5S0 : CancelObjectCommand_Tests
    {
        public When_parsing_M486_compact_T5S0() => Input = "M486T5S0";

        [Test]
        public void It_should_parse_T_parameter() => Subject.T.Should().Be(5);

        [Test]
        public void It_should_parse_S_parameter() => Subject.S.Should().Be(0);

        [Test]
        public void It_should_prioritize_T_in_human_readable()
            => Subject.ToHumanReadableString().Should().Be("(print) Cancel Object: Total=5");
    }

    public class When_parsing_M486_compact_P2 : CancelObjectCommand_Tests
    {
        public When_parsing_M486_compact_P2() => Input = "M486P2";

        [Test]
        public void It_should_parse_P_parameter() => Subject.P.Should().Be(2);

        [Test]
        public void It_should_generate_correct_human_readable_string()
            => Subject.ToHumanReadableString().Should().Be("(print) Cancel Object: Cancel=2");
    }

    public class When_parsing_M486_compact_C3 : CancelObjectCommand_Tests
    {
        public When_parsing_M486_compact_C3() => Input = "M486C3";

        [Test]
        public void It_should_parse_C_parameter() => Subject.C.Should().Be(3);

        [Test]
        public void It_should_generate_correct_human_readable_string()
            => Subject.ToHumanReadableString().Should().Be("(print) Cancel Object: Current=3");
    }

    // ==================== M486 with comments ====================
    public class When_parsing_M486_with_trailing_comment : CancelObjectCommand_Tests
    {
        public When_parsing_M486_with_trailing_comment() => Input = "M486 T5 ; 5 objects total";

        [Test]
        public void It_should_parse_T_parameter() => Subject.T.Should().Be(5);

        [Test]
        public void It_should_preserve_original_statement()
            => Subject.OriginalStatement.Should().Be("M486 T5 ; 5 objects total");

        [Test]
        public void It_should_generate_correct_human_readable_string()
            => Subject.ToHumanReadableString().Should().Be("(print) Cancel Object: Total=5");
    }

    public class When_parsing_M486_S0_with_comment : CancelObjectCommand_Tests
    {
        public When_parsing_M486_S0_with_comment() => Input = "M486 S0 ; Start object 0";

        [Test]
        public void It_should_parse_S_parameter() => Subject.S.Should().Be(0);

        [Test]
        public void It_should_preserve_original_statement()
            => Subject.OriginalStatement.Should().Be("M486 S0 ; Start object 0");

        [Test]
        public void It_should_generate_correct_human_readable_string()
            => Subject.ToHumanReadableString().Should().Be("(print) Cancel Object: Start=0");
    }

    public class When_parsing_M486_P2_with_comment : CancelObjectCommand_Tests
    {
        public When_parsing_M486_P2_with_comment() => Input = "M486 P2 ; Cancel object 2";

        [Test]
        public void It_should_parse_P_parameter() => Subject.P.Should().Be(2);

        [Test]
        public void It_should_preserve_original_statement()
            => Subject.OriginalStatement.Should().Be("M486 P2 ; Cancel object 2");

        [Test]
        public void It_should_generate_correct_human_readable_string()
            => Subject.ToHumanReadableString().Should().Be("(print) Cancel Object: Cancel=2");
    }

    // ==================== M486 with extra spacing ====================
    public class When_parsing_M486_with_extra_spaces : CancelObjectCommand_Tests
    {
        public When_parsing_M486_with_extra_spaces() => Input = "M486  T5  ";

        [Test]
        public void It_should_parse_T_parameter() => Subject.T.Should().Be(5);

        [Test]
        public void It_should_generate_correct_human_readable_string()
            => Subject.ToHumanReadableString().Should().Be("(print) Cancel Object: Total=5");
    }

    public class When_parsing_M486_with_spaces_between_params : CancelObjectCommand_Tests
    {
        public When_parsing_M486_with_spaces_between_params() => Input = "M486 T5  S0";

        [Test]
        public void It_should_parse_T_parameter() => Subject.T.Should().Be(5);

        [Test]
        public void It_should_parse_S_parameter() => Subject.S.Should().Be(0);
    }

    // ==================== M486 with no parameters ====================
    public class When_parsing_M486_with_no_parameters : CancelObjectCommand_Tests
    {
        public When_parsing_M486_with_no_parameters() => Input = "M486";

        [Test]
        public void It_should_not_have_T_parameter() => Subject.T.Should().BeNull();

        [Test]
        public void It_should_not_have_S_parameter() => Subject.S.Should().BeNull();

        [Test]
        public void It_should_not_have_P_parameter() => Subject.P.Should().BeNull();

        [Test]
        public void It_should_not_have_U_parameter() => Subject.U.Should().BeNull();

        [Test]
        public void It_should_not_have_C_parameter() => Subject.C.Should().BeNull();

        [Test]
        public void It_should_generate_query_status_string()
            => Subject.ToHumanReadableString().Should().Be("(print) Cancel Object: (query status)");
    }

    // ==================== Parameter order variations ====================
    public class When_parsing_M486_S_before_T : CancelObjectCommand_Tests
    {
        public When_parsing_M486_S_before_T() => Input = "M486 S0 T5";

        [Test]
        public void It_should_parse_S_parameter() => Subject.S.Should().Be(0);

        [Test]
        public void It_should_parse_T_parameter() => Subject.T.Should().Be(5);

        [Test]
        public void It_should_prioritize_T_in_human_readable()
            => Subject.ToHumanReadableString().Should().Be("(print) Cancel Object: Total=5");
    }

    public class When_parsing_M486_P_before_S : CancelObjectCommand_Tests
    {
        public When_parsing_M486_P_before_S() => Input = "M486 P2 S1";

        [Test]
        public void It_should_parse_P_parameter() => Subject.P.Should().Be(2);

        [Test]
        public void It_should_parse_S_parameter() => Subject.S.Should().Be(1);

        [Test]
        public void It_should_prioritize_S_in_human_readable()
            => Subject.ToHumanReadableString().Should().Be("(print) Cancel Object: Start=1");
    }

    // ==================== Command properties ====================
    public class When_checking_M486_command_properties : CancelObjectCommand_Tests
    {
        public When_checking_M486_command_properties() => Input = "M486 T5";

        [Test]
        public void It_should_have_command_number_486() => Subject.CommandNumber.Should().Be(486);

        [Test]
        public void It_should_have_correct_original_statement() => Subject.OriginalStatement.Should().Be("M486 T5");
    }

    public class When_checking_M486_with_multiple_params_properties : CancelObjectCommand_Tests
    {
        public When_checking_M486_with_multiple_params_properties() => Input = "M486 S0 P2";

        [Test]
        public void It_should_have_command_number_486() => Subject.CommandNumber.Should().Be(486);

        [Test]
        public void It_should_have_correct_original_statement() => Subject.OriginalStatement.Should().Be("M486 S0 P2");
    }

    // ==================== Multi-digit parameters ====================
    public class When_parsing_M486_with_double_digit_total : CancelObjectCommand_Tests
    {
        public When_parsing_M486_with_double_digit_total() => Input = "M486 T99";

        [Test]
        public void It_should_parse_T_parameter() => Subject.T.Should().Be(99);

        [Test]
        public void It_should_generate_correct_human_readable_string()
            => Subject.ToHumanReadableString().Should().Be("(print) Cancel Object: Total=99");
    }

    public class When_parsing_M486_with_double_digit_object : CancelObjectCommand_Tests
    {
        public When_parsing_M486_with_double_digit_object() => Input = "M486 P15";

        [Test]
        public void It_should_parse_P_parameter() => Subject.P.Should().Be(15);

        [Test]
        public void It_should_generate_correct_human_readable_string()
            => Subject.ToHumanReadableString().Should().Be("(print) Cancel Object: Cancel=15");
    }
}
