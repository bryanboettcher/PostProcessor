using System;
using System.Linq;
using FluentAssertions;
using NUnit.Framework;
using PostProcessor.Core.GCodes.Klipper;

namespace PostProcessor.Tests.GCodes.Klipper;

[TestFixture]
public class SetVelocityLimitCommand_Tests
{
    protected Lazy<SetVelocityLimitCommand> Subject;

    #region Single Parameter Tests

    public class When_parsing_with_velocity_only : SetVelocityLimitCommand_Tests
    {
        public When_parsing_with_velocity_only()
        {
            Subject = new(() => new SetVelocityLimitCommand("SET_VELOCITY_LIMIT VELOCITY=300"));
        }

        [Test]
        public void It_should_parse_command_name()
            => Subject.Value.CommandName.Should().Be("SET_VELOCITY_LIMIT");

        [Test]
        public void It_should_parse_velocity_parameter()
            => Subject.Value.Velocity.Should().Be(300m);

        [Test]
        public void It_should_have_null_accel()
            => Subject.Value.Accel.Should().BeNull();

        [Test]
        public void It_should_have_null_accel_to_decel()
            => Subject.Value.AccelToDecel.Should().BeNull();

        [Test]
        public void It_should_have_null_square_corner_velocity()
            => Subject.Value.SquareCornerVelocity.Should().BeNull();

        [Test]
        public void It_should_have_one_parameter()
            => Subject.Value.Parameters.Should().HaveCount(1);

        [Test]
        public void It_should_preserve_original_statement()
            => Subject.Value.OriginalStatement.Should().Be("SET_VELOCITY_LIMIT VELOCITY=300");
    }

    public class When_parsing_with_accel_only : SetVelocityLimitCommand_Tests
    {
        public When_parsing_with_accel_only()
        {
            Subject = new(() => new SetVelocityLimitCommand("SET_VELOCITY_LIMIT ACCEL=3000"));
        }

        [Test]
        public void It_should_parse_accel_parameter()
            => Subject.Value.Accel.Should().Be(3000m);

        [Test]
        public void It_should_have_null_velocity()
            => Subject.Value.Velocity.Should().BeNull();

        [Test]
        public void It_should_have_null_accel_to_decel()
            => Subject.Value.AccelToDecel.Should().BeNull();

        [Test]
        public void It_should_have_null_square_corner_velocity()
            => Subject.Value.SquareCornerVelocity.Should().BeNull();
    }

    public class When_parsing_with_accel_to_decel_only : SetVelocityLimitCommand_Tests
    {
        public When_parsing_with_accel_to_decel_only()
        {
            Subject = new(() => new SetVelocityLimitCommand("SET_VELOCITY_LIMIT ACCEL_TO_DECEL=1500"));
        }

        [Test]
        public void It_should_parse_accel_to_decel_parameter()
            => Subject.Value.AccelToDecel.Should().Be(1500m);

        [Test]
        public void It_should_have_null_velocity()
            => Subject.Value.Velocity.Should().BeNull();

        [Test]
        public void It_should_have_null_accel()
            => Subject.Value.Accel.Should().BeNull();

        [Test]
        public void It_should_have_null_square_corner_velocity()
            => Subject.Value.SquareCornerVelocity.Should().BeNull();
    }

    public class When_parsing_with_square_corner_velocity_only : SetVelocityLimitCommand_Tests
    {
        public When_parsing_with_square_corner_velocity_only()
        {
            Subject = new(() => new SetVelocityLimitCommand("SET_VELOCITY_LIMIT SQUARE_CORNER_VELOCITY=5"));
        }

        [Test]
        public void It_should_parse_square_corner_velocity_parameter()
            => Subject.Value.SquareCornerVelocity.Should().Be(5m);

        [Test]
        public void It_should_have_null_velocity()
            => Subject.Value.Velocity.Should().BeNull();

        [Test]
        public void It_should_have_null_accel()
            => Subject.Value.Accel.Should().BeNull();

        [Test]
        public void It_should_have_null_accel_to_decel()
            => Subject.Value.AccelToDecel.Should().BeNull();
    }

    #endregion

    #region Multi-Parameter Tests

    public class When_parsing_with_velocity_and_accel : SetVelocityLimitCommand_Tests
    {
        public When_parsing_with_velocity_and_accel()
        {
            Subject = new(() => new SetVelocityLimitCommand("SET_VELOCITY_LIMIT VELOCITY=300 ACCEL=3000"));
        }

        [Test]
        public void It_should_parse_velocity()
            => Subject.Value.Velocity.Should().Be(300m);

        [Test]
        public void It_should_parse_accel()
            => Subject.Value.Accel.Should().Be(3000m);

        [Test]
        public void It_should_have_null_accel_to_decel()
            => Subject.Value.AccelToDecel.Should().BeNull();

        [Test]
        public void It_should_have_null_square_corner_velocity()
            => Subject.Value.SquareCornerVelocity.Should().BeNull();

        [Test]
        public void It_should_have_two_parameters()
            => Subject.Value.Parameters.Should().HaveCount(2);
    }

    public class When_parsing_with_velocity_and_accel_to_decel : SetVelocityLimitCommand_Tests
    {
        public When_parsing_with_velocity_and_accel_to_decel()
        {
            Subject = new(() => new SetVelocityLimitCommand("SET_VELOCITY_LIMIT VELOCITY=300 ACCEL_TO_DECEL=1500"));
        }

        [Test]
        public void It_should_parse_velocity()
            => Subject.Value.Velocity.Should().Be(300m);

        [Test]
        public void It_should_parse_accel_to_decel()
            => Subject.Value.AccelToDecel.Should().Be(1500m);

        [Test]
        public void It_should_have_null_accel()
            => Subject.Value.Accel.Should().BeNull();
    }

    public class When_parsing_with_accel_and_square_corner_velocity : SetVelocityLimitCommand_Tests
    {
        public When_parsing_with_accel_and_square_corner_velocity()
        {
            Subject = new(() => new SetVelocityLimitCommand("SET_VELOCITY_LIMIT ACCEL=3000 SQUARE_CORNER_VELOCITY=5"));
        }

        [Test]
        public void It_should_parse_accel()
            => Subject.Value.Accel.Should().Be(3000m);

        [Test]
        public void It_should_parse_square_corner_velocity()
            => Subject.Value.SquareCornerVelocity.Should().Be(5m);

        [Test]
        public void It_should_have_null_velocity()
            => Subject.Value.Velocity.Should().BeNull();
    }

    public class When_parsing_with_all_four_parameters : SetVelocityLimitCommand_Tests
    {
        public When_parsing_with_all_four_parameters()
        {
            Subject = new(() => new SetVelocityLimitCommand(
                "SET_VELOCITY_LIMIT VELOCITY=300 ACCEL=3000 ACCEL_TO_DECEL=1500 SQUARE_CORNER_VELOCITY=5"));
        }

        [Test]
        public void It_should_parse_velocity()
            => Subject.Value.Velocity.Should().Be(300m);

        [Test]
        public void It_should_parse_accel()
            => Subject.Value.Accel.Should().Be(3000m);

        [Test]
        public void It_should_parse_accel_to_decel()
            => Subject.Value.AccelToDecel.Should().Be(1500m);

        [Test]
        public void It_should_parse_square_corner_velocity()
            => Subject.Value.SquareCornerVelocity.Should().Be(5m);

        [Test]
        public void It_should_have_four_parameters()
            => Subject.Value.Parameters.Should().HaveCount(4);
    }

    public class When_parsing_with_three_parameters : SetVelocityLimitCommand_Tests
    {
        public When_parsing_with_three_parameters()
        {
            Subject = new(() => new SetVelocityLimitCommand(
                "SET_VELOCITY_LIMIT VELOCITY=300 ACCEL=3000 SQUARE_CORNER_VELOCITY=5"));
        }

        [Test]
        public void It_should_parse_velocity()
            => Subject.Value.Velocity.Should().Be(300m);

        [Test]
        public void It_should_parse_accel()
            => Subject.Value.Accel.Should().Be(3000m);

        [Test]
        public void It_should_parse_square_corner_velocity()
            => Subject.Value.SquareCornerVelocity.Should().Be(5m);

        [Test]
        public void It_should_have_null_accel_to_decel()
            => Subject.Value.AccelToDecel.Should().BeNull();

        [Test]
        public void It_should_have_three_parameters()
            => Subject.Value.Parameters.Should().HaveCount(3);
    }

    #endregion

    #region Numeric Values

    public class When_parsing_integer_velocity : SetVelocityLimitCommand_Tests
    {
        public When_parsing_integer_velocity()
        {
            Subject = new(() => new SetVelocityLimitCommand("SET_VELOCITY_LIMIT VELOCITY=300"));
        }

        [Test]
        public void It_should_parse_as_decimal()
            => Subject.Value.Velocity.Should().Be(300m);
    }

    public class When_parsing_decimal_velocity : SetVelocityLimitCommand_Tests
    {
        public When_parsing_decimal_velocity()
        {
            Subject = new(() => new SetVelocityLimitCommand("SET_VELOCITY_LIMIT VELOCITY=250.5"));
        }

        [Test]
        public void It_should_parse_decimal_precision()
            => Subject.Value.Velocity.Should().Be(250.5m);
    }

    public class When_parsing_integer_accel : SetVelocityLimitCommand_Tests
    {
        public When_parsing_integer_accel()
        {
            Subject = new(() => new SetVelocityLimitCommand("SET_VELOCITY_LIMIT ACCEL=3000"));
        }

        [Test]
        public void It_should_parse_as_decimal()
            => Subject.Value.Accel.Should().Be(3000m);
    }

    public class When_parsing_decimal_accel : SetVelocityLimitCommand_Tests
    {
        public When_parsing_decimal_accel()
        {
            Subject = new(() => new SetVelocityLimitCommand("SET_VELOCITY_LIMIT ACCEL=2500.75"));
        }

        [Test]
        public void It_should_parse_decimal_precision()
            => Subject.Value.Accel.Should().Be(2500.75m);
    }

    public class When_parsing_decimal_accel_to_decel : SetVelocityLimitCommand_Tests
    {
        public When_parsing_decimal_accel_to_decel()
        {
            Subject = new(() => new SetVelocityLimitCommand("SET_VELOCITY_LIMIT ACCEL_TO_DECEL=1500.5"));
        }

        [Test]
        public void It_should_parse_decimal_precision()
            => Subject.Value.AccelToDecel.Should().Be(1500.5m);
    }

    public class When_parsing_decimal_square_corner_velocity : SetVelocityLimitCommand_Tests
    {
        public When_parsing_decimal_square_corner_velocity()
        {
            Subject = new(() => new SetVelocityLimitCommand("SET_VELOCITY_LIMIT SQUARE_CORNER_VELOCITY=5.5"));
        }

        [Test]
        public void It_should_parse_decimal_precision()
            => Subject.Value.SquareCornerVelocity.Should().Be(5.5m);
    }

    #endregion

    #region High and Low Values

    public class When_parsing_very_high_velocity : SetVelocityLimitCommand_Tests
    {
        public When_parsing_very_high_velocity()
        {
            Subject = new(() => new SetVelocityLimitCommand("SET_VELOCITY_LIMIT VELOCITY=500"));
        }

        [Test]
        public void It_should_parse_high_value()
            => Subject.Value.Velocity.Should().Be(500m);
    }

    public class When_parsing_very_low_velocity : SetVelocityLimitCommand_Tests
    {
        public When_parsing_very_low_velocity()
        {
            Subject = new(() => new SetVelocityLimitCommand("SET_VELOCITY_LIMIT VELOCITY=50"));
        }

        [Test]
        public void It_should_parse_low_value()
            => Subject.Value.Velocity.Should().Be(50m);
    }

    public class When_parsing_very_high_accel : SetVelocityLimitCommand_Tests
    {
        public When_parsing_very_high_accel()
        {
            Subject = new(() => new SetVelocityLimitCommand("SET_VELOCITY_LIMIT ACCEL=10000"));
        }

        [Test]
        public void It_should_parse_high_value()
            => Subject.Value.Accel.Should().Be(10000m);
    }

    public class When_parsing_very_low_accel : SetVelocityLimitCommand_Tests
    {
        public When_parsing_very_low_accel()
        {
            Subject = new(() => new SetVelocityLimitCommand("SET_VELOCITY_LIMIT ACCEL=500"));
        }

        [Test]
        public void It_should_parse_low_value()
            => Subject.Value.Accel.Should().Be(500m);
    }

    public class When_parsing_very_high_accel_to_decel : SetVelocityLimitCommand_Tests
    {
        public When_parsing_very_high_accel_to_decel()
        {
            Subject = new(() => new SetVelocityLimitCommand("SET_VELOCITY_LIMIT ACCEL_TO_DECEL=5000"));
        }

        [Test]
        public void It_should_parse_high_value()
            => Subject.Value.AccelToDecel.Should().Be(5000m);
    }

    public class When_parsing_very_low_square_corner_velocity : SetVelocityLimitCommand_Tests
    {
        public When_parsing_very_low_square_corner_velocity()
        {
            Subject = new(() => new SetVelocityLimitCommand("SET_VELOCITY_LIMIT SQUARE_CORNER_VELOCITY=1"));
        }

        [Test]
        public void It_should_parse_low_value()
            => Subject.Value.SquareCornerVelocity.Should().Be(1m);
    }

    public class When_parsing_very_high_square_corner_velocity : SetVelocityLimitCommand_Tests
    {
        public When_parsing_very_high_square_corner_velocity()
        {
            Subject = new(() => new SetVelocityLimitCommand("SET_VELOCITY_LIMIT SQUARE_CORNER_VELOCITY=100"));
        }

        [Test]
        public void It_should_parse_high_value()
            => Subject.Value.SquareCornerVelocity.Should().Be(100m);
    }

    #endregion

    #region ToHumanReadableString Tests

    public class When_generating_string_with_velocity_only : SetVelocityLimitCommand_Tests
    {
        public When_generating_string_with_velocity_only()
        {
            Subject = new(() => new SetVelocityLimitCommand("SET_VELOCITY_LIMIT VELOCITY=300"));
        }

        [Test]
        public void It_should_include_klipper_indicator()
            => Subject.Value.ToHumanReadableString().Should().Contain("(klipper)");

        [Test]
        public void It_should_include_velocity_value()
            => Subject.Value.ToHumanReadableString().Should().Contain("300");

        [Test]
        public void It_should_include_velocity_unit()
            => Subject.Value.ToHumanReadableString().Should().Contain("mm/s");

        [Test]
        public void It_should_have_expected_format()
            => Subject.Value.ToHumanReadableString().Should().Be("(klipper) Set velocity limits: velocity 300 mm/s");
    }

    public class When_generating_string_with_accel_only : SetVelocityLimitCommand_Tests
    {
        public When_generating_string_with_accel_only()
        {
            Subject = new(() => new SetVelocityLimitCommand("SET_VELOCITY_LIMIT ACCEL=3000"));
        }

        [Test]
        public void It_should_include_accel_value()
            => Subject.Value.ToHumanReadableString().Should().Contain("3000");

        [Test]
        public void It_should_include_accel_unit()
            => Subject.Value.ToHumanReadableString().Should().Contain("mm/s²");

        [Test]
        public void It_should_have_expected_format()
            => Subject.Value.ToHumanReadableString().Should().Be("(klipper) Set velocity limits: accel 3000 mm/s²");
    }

    public class When_generating_string_with_accel_to_decel_only : SetVelocityLimitCommand_Tests
    {
        public When_generating_string_with_accel_to_decel_only()
        {
            Subject = new(() => new SetVelocityLimitCommand("SET_VELOCITY_LIMIT ACCEL_TO_DECEL=1500"));
        }

        [Test]
        public void It_should_include_accel_to_decel_value()
            => Subject.Value.ToHumanReadableString().Should().Contain("1500");

        [Test]
        public void It_should_have_expected_format()
            => Subject.Value.ToHumanReadableString().Should().Be("(klipper) Set velocity limits: accel-to-decel 1500");
    }

    public class When_generating_string_with_square_corner_velocity_only : SetVelocityLimitCommand_Tests
    {
        public When_generating_string_with_square_corner_velocity_only()
        {
            Subject = new(() => new SetVelocityLimitCommand("SET_VELOCITY_LIMIT SQUARE_CORNER_VELOCITY=5"));
        }

        [Test]
        public void It_should_include_corner_velocity_value()
            => Subject.Value.ToHumanReadableString().Should().Contain("5");

        [Test]
        public void It_should_have_expected_format()
            => Subject.Value.ToHumanReadableString().Should().Be("(klipper) Set velocity limits: corner velocity 5 mm/s");
    }

    public class When_generating_string_with_velocity_and_accel : SetVelocityLimitCommand_Tests
    {
        public When_generating_string_with_velocity_and_accel()
        {
            Subject = new(() => new SetVelocityLimitCommand("SET_VELOCITY_LIMIT VELOCITY=300 ACCEL=3000"));
        }

        [Test]
        public void It_should_include_both_values()
        {
            var str = Subject.Value.ToHumanReadableString();
            str.Should().Contain("300");
            str.Should().Contain("3000");
        }

        [Test]
        public void It_should_have_comma_separated_list()
            => Subject.Value.ToHumanReadableString().Should().Contain(", ");

        [Test]
        public void It_should_have_expected_format()
            => Subject.Value.ToHumanReadableString().Should().Be("(klipper) Set velocity limits: velocity 300 mm/s, accel 3000 mm/s²");
    }

    public class When_generating_string_with_all_parameters : SetVelocityLimitCommand_Tests
    {
        public When_generating_string_with_all_parameters()
        {
            Subject = new(() => new SetVelocityLimitCommand(
                "SET_VELOCITY_LIMIT VELOCITY=300 ACCEL=3000 ACCEL_TO_DECEL=1500 SQUARE_CORNER_VELOCITY=5"));
        }

        [Test]
        public void It_should_include_all_values()
        {
            var str = Subject.Value.ToHumanReadableString();
            str.Should().Contain("300");
            str.Should().Contain("3000");
            str.Should().Contain("1500");
            str.Should().Contain("5");
        }

        [Test]
        public void It_should_have_comma_separated_list()
        {
            var str = Subject.Value.ToHumanReadableString();
            var commas = str.Count(c => c == ',');
            commas.Should().Be(3);
        }

        [Test]
        public void It_should_have_expected_format()
            => Subject.Value.ToHumanReadableString().Should()
                .Be("(klipper) Set velocity limits: velocity 300 mm/s, accel 3000 mm/s², accel-to-decel 1500, corner velocity 5 mm/s");
    }

    public class When_generating_string_with_no_parameters : SetVelocityLimitCommand_Tests
    {
        public When_generating_string_with_no_parameters()
        {
            Subject = new(() => new SetVelocityLimitCommand("SET_VELOCITY_LIMIT"));
        }

        [Test]
        public void It_should_return_generic_command_name()
            => Subject.Value.ToHumanReadableString().Should().Be("(klipper) SET_VELOCITY_LIMIT");
    }

    #endregion

    #region Missing Parameters Tests

    public class When_parsing_with_no_parameters : SetVelocityLimitCommand_Tests
    {
        public When_parsing_with_no_parameters()
        {
            Subject = new(() => new SetVelocityLimitCommand("SET_VELOCITY_LIMIT"));
        }

        [Test]
        public void It_should_have_null_velocity()
            => Subject.Value.Velocity.Should().BeNull();

        [Test]
        public void It_should_have_null_accel()
            => Subject.Value.Accel.Should().BeNull();

        [Test]
        public void It_should_have_null_accel_to_decel()
            => Subject.Value.AccelToDecel.Should().BeNull();

        [Test]
        public void It_should_have_null_square_corner_velocity()
            => Subject.Value.SquareCornerVelocity.Should().BeNull();

        [Test]
        public void It_should_have_no_parameters()
            => Subject.Value.Parameters.Should().BeEmpty();
    }

    #endregion

    #region Whitespace Handling

    public class When_parsing_with_extra_spaces : SetVelocityLimitCommand_Tests
    {
        public When_parsing_with_extra_spaces()
        {
            Subject = new(() => new SetVelocityLimitCommand("SET_VELOCITY_LIMIT  VELOCITY=300   ACCEL=3000"));
        }

        [Test]
        public void It_should_parse_velocity_correctly()
            => Subject.Value.Velocity.Should().Be(300m);

        [Test]
        public void It_should_parse_accel_correctly()
            => Subject.Value.Accel.Should().Be(3000m);

        [Test]
        public void It_should_handle_multiple_spaces()
            => Subject.Value.Parameters.Should().HaveCount(2);
    }

    public class When_parsing_with_leading_trailing_spaces : SetVelocityLimitCommand_Tests
    {
        public When_parsing_with_leading_trailing_spaces()
        {
            Subject = new(() => new SetVelocityLimitCommand("  SET_VELOCITY_LIMIT VELOCITY=300  "));
        }

        [Test]
        public void It_should_parse_velocity_correctly()
            => Subject.Value.Velocity.Should().Be(300m);

        [Test]
        public void It_should_trim_whitespace()
            => Subject.Value.CommandName.Should().Be("SET_VELOCITY_LIMIT");
    }

    public class When_parsing_with_inconsistent_spacing : SetVelocityLimitCommand_Tests
    {
        public When_parsing_with_inconsistent_spacing()
        {
            Subject = new(() => new SetVelocityLimitCommand(
                "SET_VELOCITY_LIMIT   VELOCITY=300    ACCEL=3000  ACCEL_TO_DECEL=1500"));
        }

        [Test]
        public void It_should_parse_all_values()
        {
            Subject.Value.Velocity.Should().Be(300m);
            Subject.Value.Accel.Should().Be(3000m);
            Subject.Value.AccelToDecel.Should().Be(1500m);
        }

        [Test]
        public void It_should_have_three_parameters()
            => Subject.Value.Parameters.Should().HaveCount(3);
    }

    #endregion

    #region Comment Handling

    public class When_parsing_with_trailing_comment : SetVelocityLimitCommand_Tests
    {
        public When_parsing_with_trailing_comment()
        {
            Subject = new(() => new SetVelocityLimitCommand(
                "SET_VELOCITY_LIMIT VELOCITY=300 ACCEL=3000 ; increase printing speed"));
        }

        [Test]
        public void It_should_parse_velocity_correctly()
            => Subject.Value.Velocity.Should().Be(300m);

        [Test]
        public void It_should_parse_accel_correctly()
            => Subject.Value.Accel.Should().Be(3000m);

        [Test]
        public void It_should_not_include_comment_as_parameter()
            => Subject.Value.Parameters.Should().HaveCount(2);

        [Test]
        public void It_should_preserve_original_statement_with_comment()
            => Subject.Value.OriginalStatement.Should().Contain("; increase printing speed");
    }

    public class When_parsing_with_semicolon_in_comment : SetVelocityLimitCommand_Tests
    {
        public When_parsing_with_semicolon_in_comment()
        {
            Subject = new(() => new SetVelocityLimitCommand(
                "SET_VELOCITY_LIMIT VELOCITY=250 ; limit: 250 mm/s"));
        }

        [Test]
        public void It_should_parse_velocity_correctly()
            => Subject.Value.Velocity.Should().Be(250m);

        [Test]
        public void It_should_stop_at_first_semicolon()
            => Subject.Value.Parameters.Should().HaveCount(1);
    }

    #endregion

    #region Case Sensitivity

    public class When_parsing_with_lowercase_parameter_keys : SetVelocityLimitCommand_Tests
    {
        public When_parsing_with_lowercase_parameter_keys()
        {
            Subject = new(() => new SetVelocityLimitCommand(
                "SET_VELOCITY_LIMIT velocity=300 accel=3000 accel_to_decel=1500 square_corner_velocity=5"));
        }

        [Test]
        public void It_should_parse_velocity_case_insensitively()
            => Subject.Value.Velocity.Should().Be(300m);

        [Test]
        public void It_should_parse_accel_case_insensitively()
            => Subject.Value.Accel.Should().Be(3000m);

        [Test]
        public void It_should_parse_accel_to_decel_case_insensitively()
            => Subject.Value.AccelToDecel.Should().Be(1500m);

        [Test]
        public void It_should_parse_square_corner_velocity_case_insensitively()
            => Subject.Value.SquareCornerVelocity.Should().Be(5m);
    }

    public class When_parsing_with_mixed_case_parameter_keys : SetVelocityLimitCommand_Tests
    {
        public When_parsing_with_mixed_case_parameter_keys()
        {
            Subject = new(() => new SetVelocityLimitCommand(
                "SET_VELOCITY_LIMIT Velocity=300 Accel=3000 ACCEL_TO_DECEL=1500 square_corner_velocity=5"));
        }

        [Test]
        public void It_should_parse_velocity()
            => Subject.Value.Velocity.Should().Be(300m);

        [Test]
        public void It_should_parse_accel()
            => Subject.Value.Accel.Should().Be(3000m);

        [Test]
        public void It_should_parse_accel_to_decel()
            => Subject.Value.AccelToDecel.Should().Be(1500m);

        [Test]
        public void It_should_parse_square_corner_velocity()
            => Subject.Value.SquareCornerVelocity.Should().Be(5m);
    }

    #endregion

    #region Base Command Constructor

    public class When_creating_from_base_klipper_command : SetVelocityLimitCommand_Tests
    {
        public When_creating_from_base_klipper_command()
        {
            var baseCommand = new BaseKlipperCommand(
                "SET_VELOCITY_LIMIT VELOCITY=300 ACCEL=3000");
            Subject = new(() => new SetVelocityLimitCommand(baseCommand));
        }

        [Test]
        public void It_should_parse_velocity_correctly()
            => Subject.Value.Velocity.Should().Be(300m);

        [Test]
        public void It_should_parse_accel_correctly()
            => Subject.Value.Accel.Should().Be(3000m);

        [Test]
        public void It_should_preserve_original_statement()
            => Subject.Value.OriginalStatement.Should().Be("SET_VELOCITY_LIMIT VELOCITY=300 ACCEL=3000");
    }

    #endregion

    #region Multiple Parameter Combinations

    public class When_parsing_various_combinations_case_1 : SetVelocityLimitCommand_Tests
    {
        public When_parsing_various_combinations_case_1()
        {
            Subject = new(() => new SetVelocityLimitCommand(
                "SET_VELOCITY_LIMIT VELOCITY=200"));
        }

        [Test]
        public void It_should_parse_velocity()
            => Subject.Value.Velocity.Should().Be(200m);

        [Test]
        public void It_should_not_parse_other_parameters()
        {
            Subject.Value.Accel.Should().BeNull();
            Subject.Value.AccelToDecel.Should().BeNull();
            Subject.Value.SquareCornerVelocity.Should().BeNull();
        }
    }

    public class When_parsing_various_combinations_case_2 : SetVelocityLimitCommand_Tests
    {
        public When_parsing_various_combinations_case_2()
        {
            Subject = new(() => new SetVelocityLimitCommand(
                "SET_VELOCITY_LIMIT VELOCITY=350 ACCEL=5000 ACCEL_TO_DECEL=2500"));
        }

        [Test]
        public void It_should_parse_velocity()
            => Subject.Value.Velocity.Should().Be(350m);

        [Test]
        public void It_should_parse_accel()
            => Subject.Value.Accel.Should().Be(5000m);

        [Test]
        public void It_should_parse_accel_to_decel()
            => Subject.Value.AccelToDecel.Should().Be(2500m);

        [Test]
        public void It_should_not_parse_square_corner_velocity()
            => Subject.Value.SquareCornerVelocity.Should().BeNull();
    }

    public class When_parsing_various_combinations_case_3 : SetVelocityLimitCommand_Tests
    {
        public When_parsing_various_combinations_case_3()
        {
            Subject = new(() => new SetVelocityLimitCommand(
                "SET_VELOCITY_LIMIT ACCEL=2000 SQUARE_CORNER_VELOCITY=10"));
        }

        [Test]
        public void It_should_parse_accel()
            => Subject.Value.Accel.Should().Be(2000m);

        [Test]
        public void It_should_parse_square_corner_velocity()
            => Subject.Value.SquareCornerVelocity.Should().Be(10m);

        [Test]
        public void It_should_not_parse_velocity()
            => Subject.Value.Velocity.Should().BeNull();

        [Test]
        public void It_should_not_parse_accel_to_decel()
            => Subject.Value.AccelToDecel.Should().BeNull();
    }

    #endregion

    #region Precision and Rounding

    public class When_parsing_velocity_with_many_decimal_places : SetVelocityLimitCommand_Tests
    {
        public When_parsing_velocity_with_many_decimal_places()
        {
            Subject = new(() => new SetVelocityLimitCommand("SET_VELOCITY_LIMIT VELOCITY=299.99999"));
        }

        [Test]
        public void It_should_preserve_decimal_precision()
            => Subject.Value.Velocity.Should().Be(299.99999m);
    }

    public class When_parsing_accel_with_many_decimal_places : SetVelocityLimitCommand_Tests
    {
        public When_parsing_accel_with_many_decimal_places()
        {
            Subject = new(() => new SetVelocityLimitCommand("SET_VELOCITY_LIMIT ACCEL=3000.123456"));
        }

        [Test]
        public void It_should_preserve_decimal_precision()
            => Subject.Value.Accel.Should().Be(3000.123456m);
    }

    #endregion

    #region Zero Values

    public class When_parsing_zero_velocity : SetVelocityLimitCommand_Tests
    {
        public When_parsing_zero_velocity()
        {
            Subject = new(() => new SetVelocityLimitCommand("SET_VELOCITY_LIMIT VELOCITY=0"));
        }

        [Test]
        public void It_should_parse_zero_as_valid()
            => Subject.Value.Velocity.Should().Be(0m);
    }

    public class When_parsing_zero_accel : SetVelocityLimitCommand_Tests
    {
        public When_parsing_zero_accel()
        {
            Subject = new(() => new SetVelocityLimitCommand("SET_VELOCITY_LIMIT ACCEL=0"));
        }

        [Test]
        public void It_should_parse_zero_as_valid()
            => Subject.Value.Accel.Should().Be(0m);
    }

    public class When_parsing_zero_decimal_values : SetVelocityLimitCommand_Tests
    {
        public When_parsing_zero_decimal_values()
        {
            Subject = new(() => new SetVelocityLimitCommand(
                "SET_VELOCITY_LIMIT VELOCITY=0.0 ACCEL=0.0"));
        }

        [Test]
        public void It_should_parse_both_zeros()
        {
            Subject.Value.Velocity.Should().Be(0m);
            Subject.Value.Accel.Should().Be(0m);
        }
    }

    #endregion

    #region Invalid Parameter Values

    public class When_parsing_with_invalid_velocity_value : SetVelocityLimitCommand_Tests
    {
        public When_parsing_with_invalid_velocity_value()
        {
            Subject = new(() => new SetVelocityLimitCommand("SET_VELOCITY_LIMIT VELOCITY=notanumber"));
        }

        [Test]
        public void It_should_have_null_velocity()
            => Subject.Value.Velocity.Should().BeNull();

        [Test]
        public void It_should_still_be_parsed_as_command()
            => Subject.Value.CommandName.Should().Be("SET_VELOCITY_LIMIT");
    }

    public class When_parsing_with_invalid_accel_value : SetVelocityLimitCommand_Tests
    {
        public When_parsing_with_invalid_accel_value()
        {
            Subject = new(() => new SetVelocityLimitCommand(
                "SET_VELOCITY_LIMIT VELOCITY=300 ACCEL=invalid"));
        }

        [Test]
        public void It_should_parse_velocity()
            => Subject.Value.Velocity.Should().Be(300m);

        [Test]
        public void It_should_have_null_accel()
            => Subject.Value.Accel.Should().BeNull();
    }

    public class When_parsing_with_all_invalid_values : SetVelocityLimitCommand_Tests
    {
        public When_parsing_with_all_invalid_values()
        {
            Subject = new(() => new SetVelocityLimitCommand(
                "SET_VELOCITY_LIMIT VELOCITY=bad ACCEL=wrong ACCEL_TO_DECEL=invalid SQUARE_CORNER_VELOCITY=nope"));
        }

        [Test]
        public void It_should_have_all_null_values()
        {
            Subject.Value.Velocity.Should().BeNull();
            Subject.Value.Accel.Should().BeNull();
            Subject.Value.AccelToDecel.Should().BeNull();
            Subject.Value.SquareCornerVelocity.Should().BeNull();
        }

        [Test]
        public void It_should_still_parse_parameters_as_strings()
            => Subject.Value.Parameters.Should().HaveCount(4);
    }

    #endregion

    #region Parameter Order Independence

    public class When_parameters_are_in_different_order_1 : SetVelocityLimitCommand_Tests
    {
        public When_parameters_are_in_different_order_1()
        {
            Subject = new(() => new SetVelocityLimitCommand(
                "SET_VELOCITY_LIMIT ACCEL=3000 VELOCITY=300"));
        }

        [Test]
        public void It_should_parse_velocity()
            => Subject.Value.Velocity.Should().Be(300m);

        [Test]
        public void It_should_parse_accel()
            => Subject.Value.Accel.Should().Be(3000m);
    }

    public class When_parameters_are_in_different_order_2 : SetVelocityLimitCommand_Tests
    {
        public When_parameters_are_in_different_order_2()
        {
            Subject = new(() => new SetVelocityLimitCommand(
                "SET_VELOCITY_LIMIT SQUARE_CORNER_VELOCITY=5 VELOCITY=300 ACCEL_TO_DECEL=1500 ACCEL=3000"));
        }

        [Test]
        public void It_should_parse_all_values_regardless_of_order()
        {
            Subject.Value.Velocity.Should().Be(300m);
            Subject.Value.Accel.Should().Be(3000m);
            Subject.Value.AccelToDecel.Should().Be(1500m);
            Subject.Value.SquareCornerVelocity.Should().Be(5m);
        }
    }

    #endregion
}
