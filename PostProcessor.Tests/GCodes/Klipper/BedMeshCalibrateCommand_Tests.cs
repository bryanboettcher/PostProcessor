using System;
using FluentAssertions;
using NUnit.Framework;
using PostProcessor.Core.GCodes.Klipper;

namespace PostProcessor.Tests.GCodes.Klipper;

[TestFixture]
public class BedMeshCalibrateCommand_Tests
{
    public class BedMeshCalibrateCommand_When_parsing_no_parameters : BedMeshCalibrateCommand_Tests
    {
        protected Lazy<BedMeshCalibrateCommand> Subject;

        public BedMeshCalibrateCommand_When_parsing_no_parameters()
        {
            Subject = new(() => new BedMeshCalibrateCommand(
                new BaseKlipperCommand("BED_MESH_CALIBRATE")));
        }

        [Test]
        public void It_should_have_null_adaptive()
            => Subject.Value.Adaptive.Should().BeNull();

        [Test]
        public void It_should_have_null_adaptive_margin()
            => Subject.Value.AdaptiveMargin.Should().BeNull();

        [Test]
        public void It_should_have_null_profile()
            => Subject.Value.Profile.Should().BeNull();

        [Test]
        public void It_should_preserve_original_statement()
            => Subject.Value.OriginalStatement.Should().Be("BED_MESH_CALIBRATE");

        [Test]
        public void It_should_generate_correct_human_readable_string()
            => Subject.Value.ToHumanReadableString().Should().Be("(klipper) Calibrate Bed Mesh");
    }

    public class BedMeshCalibrateCommand_When_parsing_adaptive_enabled : BedMeshCalibrateCommand_Tests
    {
        protected Lazy<BedMeshCalibrateCommand> Subject;

        public BedMeshCalibrateCommand_When_parsing_adaptive_enabled()
        {
            Subject = new(() => new BedMeshCalibrateCommand(
                new BaseKlipperCommand("BED_MESH_CALIBRATE ADAPTIVE=1")));
        }

        [Test]
        public void It_should_parse_adaptive_as_one()
            => Subject.Value.Adaptive.Should().Be(1);

        [Test]
        public void It_should_have_null_adaptive_margin()
            => Subject.Value.AdaptiveMargin.Should().BeNull();

        [Test]
        public void It_should_have_null_profile()
            => Subject.Value.Profile.Should().BeNull();

        [Test]
        public void It_should_generate_human_readable_string_with_adaptive()
            => Subject.Value.ToHumanReadableString().Should().Contain("(adaptive)");
    }

    public class BedMeshCalibrateCommand_When_parsing_adaptive_disabled : BedMeshCalibrateCommand_Tests
    {
        protected Lazy<BedMeshCalibrateCommand> Subject;

        public BedMeshCalibrateCommand_When_parsing_adaptive_disabled()
        {
            Subject = new(() => new BedMeshCalibrateCommand(
                new BaseKlipperCommand("BED_MESH_CALIBRATE ADAPTIVE=0")));
        }

        [Test]
        public void It_should_parse_adaptive_as_zero()
            => Subject.Value.Adaptive.Should().Be(0);

        [Test]
        public void It_should_have_null_adaptive_margin()
            => Subject.Value.AdaptiveMargin.Should().BeNull();

        [Test]
        public void It_should_have_null_profile()
            => Subject.Value.Profile.Should().BeNull();

        [Test]
        public void It_should_generate_human_readable_string_with_full_bed()
            => Subject.Value.ToHumanReadableString().Should().Contain("(full bed)");
    }

    public class BedMeshCalibrateCommand_When_parsing_adaptive_with_margin : BedMeshCalibrateCommand_Tests
    {
        protected Lazy<BedMeshCalibrateCommand> Subject;

        public BedMeshCalibrateCommand_When_parsing_adaptive_with_margin()
        {
            Subject = new(() => new BedMeshCalibrateCommand(
                new BaseKlipperCommand("BED_MESH_CALIBRATE ADAPTIVE=1 ADAPTIVE_MARGIN=5")));
        }

        [Test]
        public void It_should_parse_adaptive_as_one()
            => Subject.Value.Adaptive.Should().Be(1);

        [Test]
        public void It_should_parse_adaptive_margin()
            => Subject.Value.AdaptiveMargin.Should().Be(5m);

        [Test]
        public void It_should_have_null_profile()
            => Subject.Value.Profile.Should().BeNull();

        [Test]
        public void It_should_generate_human_readable_string_with_adaptive_and_margin()
        {
            var result = Subject.Value.ToHumanReadableString();
            result.Should().Contain("(adaptive)");
            result.Should().Contain("margin=5mm");
        }
    }

    public class BedMeshCalibrateCommand_When_parsing_adaptive_margin_only : BedMeshCalibrateCommand_Tests
    {
        protected Lazy<BedMeshCalibrateCommand> Subject;

        public BedMeshCalibrateCommand_When_parsing_adaptive_margin_only()
        {
            Subject = new(() => new BedMeshCalibrateCommand(
                new BaseKlipperCommand("BED_MESH_CALIBRATE ADAPTIVE_MARGIN=10")));
        }

        [Test]
        public void It_should_have_null_adaptive()
            => Subject.Value.Adaptive.Should().BeNull();

        [Test]
        public void It_should_parse_adaptive_margin()
            => Subject.Value.AdaptiveMargin.Should().Be(10m);

        [Test]
        public void It_should_have_null_profile()
            => Subject.Value.Profile.Should().BeNull();

        [Test]
        public void It_should_generate_human_readable_string_with_margin_only()
            => Subject.Value.ToHumanReadableString().Should().Contain("margin=10mm");
    }

    public class BedMeshCalibrateCommand_When_parsing_profile_parameter : BedMeshCalibrateCommand_Tests
    {
        protected Lazy<BedMeshCalibrateCommand> Subject;

        public BedMeshCalibrateCommand_When_parsing_profile_parameter()
        {
            Subject = new(() => new BedMeshCalibrateCommand(
                new BaseKlipperCommand("BED_MESH_CALIBRATE PROFILE=default")));
        }

        [Test]
        public void It_should_have_null_adaptive()
            => Subject.Value.Adaptive.Should().BeNull();

        [Test]
        public void It_should_have_null_adaptive_margin()
            => Subject.Value.AdaptiveMargin.Should().BeNull();

        [Test]
        public void It_should_parse_profile_name()
            => Subject.Value.Profile.Should().Be("default");

        [Test]
        public void It_should_generate_human_readable_string_with_profile()
            => Subject.Value.ToHumanReadableString().Should().Contain("as 'default'");
    }

    public class BedMeshCalibrateCommand_When_parsing_custom_profile_name : BedMeshCalibrateCommand_Tests
    {
        protected Lazy<BedMeshCalibrateCommand> Subject;

        public BedMeshCalibrateCommand_When_parsing_custom_profile_name()
        {
            Subject = new(() => new BedMeshCalibrateCommand(
                new BaseKlipperCommand("BED_MESH_CALIBRATE PROFILE=nozzle_0.6")));
        }

        [Test]
        public void It_should_parse_custom_profile_name()
            => Subject.Value.Profile.Should().Be("nozzle_0.6");

        [Test]
        public void It_should_generate_human_readable_string_with_custom_profile()
            => Subject.Value.ToHumanReadableString().Should().Contain("as 'nozzle_0.6'");
    }

    public class BedMeshCalibrateCommand_When_parsing_all_parameters : BedMeshCalibrateCommand_Tests
    {
        protected Lazy<BedMeshCalibrateCommand> Subject;

        public BedMeshCalibrateCommand_When_parsing_all_parameters()
        {
            Subject = new(() => new BedMeshCalibrateCommand(
                new BaseKlipperCommand("BED_MESH_CALIBRATE ADAPTIVE=1 ADAPTIVE_MARGIN=5 PROFILE=my_mesh")));
        }

        [Test]
        public void It_should_parse_adaptive()
            => Subject.Value.Adaptive.Should().Be(1);

        [Test]
        public void It_should_parse_adaptive_margin()
            => Subject.Value.AdaptiveMargin.Should().Be(5m);

        [Test]
        public void It_should_parse_profile()
            => Subject.Value.Profile.Should().Be("my_mesh");

        [Test]
        public void It_should_preserve_original_statement()
            => Subject.Value.OriginalStatement.Should().Be("BED_MESH_CALIBRATE ADAPTIVE=1 ADAPTIVE_MARGIN=5 PROFILE=my_mesh");

        [Test]
        public void It_should_generate_human_readable_string_with_all_parameters()
        {
            var result = Subject.Value.ToHumanReadableString();
            result.Should().Contain("(adaptive)");
            result.Should().Contain("margin=5mm");
            result.Should().Contain("as 'my_mesh'");
        }
    }

    public class BedMeshCalibrateCommand_When_parsing_decimal_margin : BedMeshCalibrateCommand_Tests
    {
        protected Lazy<BedMeshCalibrateCommand> Subject;

        public BedMeshCalibrateCommand_When_parsing_decimal_margin()
        {
            Subject = new(() => new BedMeshCalibrateCommand(
                new BaseKlipperCommand("BED_MESH_CALIBRATE ADAPTIVE=1 ADAPTIVE_MARGIN=2.5")));
        }

        [Test]
        public void It_should_parse_decimal_adaptive_margin()
            => Subject.Value.AdaptiveMargin.Should().Be(2.5m);

        [Test]
        public void It_should_generate_human_readable_string_with_decimal_margin()
            => Subject.Value.ToHumanReadableString().Should().Contain("margin=2.5mm");
    }

    public class BedMeshCalibrateCommand_When_parsing_large_margin : BedMeshCalibrateCommand_Tests
    {
        protected Lazy<BedMeshCalibrateCommand> Subject;

        public BedMeshCalibrateCommand_When_parsing_large_margin()
        {
            Subject = new(() => new BedMeshCalibrateCommand(
                new BaseKlipperCommand("BED_MESH_CALIBRATE ADAPTIVE=1 ADAPTIVE_MARGIN=25")));
        }

        [Test]
        public void It_should_parse_large_margin()
            => Subject.Value.AdaptiveMargin.Should().Be(25m);

        [Test]
        public void It_should_generate_human_readable_string_with_large_margin()
            => Subject.Value.ToHumanReadableString().Should().Contain("margin=25mm");
    }

    public class BedMeshCalibrateCommand_When_parsing_zero_margin : BedMeshCalibrateCommand_Tests
    {
        protected Lazy<BedMeshCalibrateCommand> Subject;

        public BedMeshCalibrateCommand_When_parsing_zero_margin()
        {
            Subject = new(() => new BedMeshCalibrateCommand(
                new BaseKlipperCommand("BED_MESH_CALIBRATE ADAPTIVE=1 ADAPTIVE_MARGIN=0")));
        }

        [Test]
        public void It_should_parse_zero_margin()
            => Subject.Value.AdaptiveMargin.Should().Be(0m);

        [Test]
        public void It_should_generate_human_readable_string_with_zero_margin()
            => Subject.Value.ToHumanReadableString().Should().Contain("margin=0mm");
    }

    public class BedMeshCalibrateCommand_When_parsing_case_insensitive_parameters : BedMeshCalibrateCommand_Tests
    {
        protected Lazy<BedMeshCalibrateCommand> Subject;

        public BedMeshCalibrateCommand_When_parsing_case_insensitive_parameters()
        {
            Subject = new(() => new BedMeshCalibrateCommand(
                new BaseKlipperCommand("BED_MESH_CALIBRATE adaptive=1 adaptive_margin=5 profile=default")));
        }

        [Test]
        public void It_should_parse_adaptive_case_insensitively()
            => Subject.Value.Adaptive.Should().Be(1);

        [Test]
        public void It_should_parse_adaptive_margin_case_insensitively()
            => Subject.Value.AdaptiveMargin.Should().Be(5m);

        [Test]
        public void It_should_parse_profile_case_insensitively()
            => Subject.Value.Profile.Should().Be("default");
    }

    public class BedMeshCalibrateCommand_When_parsing_with_extra_spaces : BedMeshCalibrateCommand_Tests
    {
        protected Lazy<BedMeshCalibrateCommand> Subject;

        public BedMeshCalibrateCommand_When_parsing_with_extra_spaces()
        {
            Subject = new(() => new BedMeshCalibrateCommand(
                new BaseKlipperCommand("BED_MESH_CALIBRATE  ADAPTIVE=1   ADAPTIVE_MARGIN=5   PROFILE=default")));
        }

        [Test]
        public void It_should_parse_adaptive()
            => Subject.Value.Adaptive.Should().Be(1);

        [Test]
        public void It_should_parse_adaptive_margin()
            => Subject.Value.AdaptiveMargin.Should().Be(5m);

        [Test]
        public void It_should_parse_profile()
            => Subject.Value.Profile.Should().Be("default");
    }

    public class BedMeshCalibrateCommand_When_parsing_with_trailing_comment : BedMeshCalibrateCommand_Tests
    {
        protected Lazy<BedMeshCalibrateCommand> Subject;

        public BedMeshCalibrateCommand_When_parsing_with_trailing_comment()
        {
            Subject = new(() => new BedMeshCalibrateCommand(
                new BaseKlipperCommand("BED_MESH_CALIBRATE ADAPTIVE=1 ADAPTIVE_MARGIN=5 ; calibrate bed")));
        }

        [Test]
        public void It_should_parse_adaptive()
            => Subject.Value.Adaptive.Should().Be(1);

        [Test]
        public void It_should_parse_adaptive_margin()
            => Subject.Value.AdaptiveMargin.Should().Be(5m);

        [Test]
        public void It_should_preserve_original_statement_with_comment()
            => Subject.Value.OriginalStatement.Should().Contain("; calibrate bed");

        [Test]
        public void It_should_generate_human_readable_string_with_comment()
        {
            var result = Subject.Value.ToHumanReadableString();
            result.Should().Contain("(adaptive)");
            result.Should().Contain("margin=5mm");
        }
    }

    public class BedMeshCalibrateCommand_When_parsing_with_invalid_adaptive_value : BedMeshCalibrateCommand_Tests
    {
        protected Lazy<BedMeshCalibrateCommand> Subject;

        public BedMeshCalibrateCommand_When_parsing_with_invalid_adaptive_value()
        {
            Subject = new(() => new BedMeshCalibrateCommand(
                new BaseKlipperCommand("BED_MESH_CALIBRATE ADAPTIVE=invalid")));
        }

        [Test]
        public void It_should_have_null_adaptive_for_invalid_value()
            => Subject.Value.Adaptive.Should().BeNull();

        [Test]
        public void It_should_have_null_adaptive_margin()
            => Subject.Value.AdaptiveMargin.Should().BeNull();
    }

    public class BedMeshCalibrateCommand_When_parsing_with_invalid_margin_value : BedMeshCalibrateCommand_Tests
    {
        protected Lazy<BedMeshCalibrateCommand> Subject;

        public BedMeshCalibrateCommand_When_parsing_with_invalid_margin_value()
        {
            Subject = new(() => new BedMeshCalibrateCommand(
                new BaseKlipperCommand("BED_MESH_CALIBRATE ADAPTIVE=1 ADAPTIVE_MARGIN=notanumber")));
        }

        [Test]
        public void It_should_have_null_adaptive_margin_for_invalid_value()
            => Subject.Value.AdaptiveMargin.Should().BeNull();

        [Test]
        public void It_should_still_parse_adaptive()
            => Subject.Value.Adaptive.Should().Be(1);
    }

    public class BedMeshCalibrateCommand_When_parsing_profile_with_numbers : BedMeshCalibrateCommand_Tests
    {
        protected Lazy<BedMeshCalibrateCommand> Subject;

        public BedMeshCalibrateCommand_When_parsing_profile_with_numbers()
        {
            Subject = new(() => new BedMeshCalibrateCommand(
                new BaseKlipperCommand("BED_MESH_CALIBRATE PROFILE=mesh_1")));
        }

        [Test]
        public void It_should_parse_profile_with_numbers()
            => Subject.Value.Profile.Should().Be("mesh_1");

        [Test]
        public void It_should_generate_human_readable_string_with_numbered_profile()
            => Subject.Value.ToHumanReadableString().Should().Contain("as 'mesh_1'");
    }

    public class BedMeshCalibrateCommand_When_parsing_profile_with_underscores : BedMeshCalibrateCommand_Tests
    {
        protected Lazy<BedMeshCalibrateCommand> Subject;

        public BedMeshCalibrateCommand_When_parsing_profile_with_underscores()
        {
            Subject = new(() => new BedMeshCalibrateCommand(
                new BaseKlipperCommand("BED_MESH_CALIBRATE PROFILE=high_temp_mesh")));
        }

        [Test]
        public void It_should_parse_profile_with_underscores()
            => Subject.Value.Profile.Should().Be("high_temp_mesh");

        [Test]
        public void It_should_generate_human_readable_string_with_underscored_profile()
            => Subject.Value.ToHumanReadableString().Should().Contain("as 'high_temp_mesh'");
    }

    public class BedMeshCalibrateCommand_When_parsing_mixed_parameter_order : BedMeshCalibrateCommand_Tests
    {
        protected Lazy<BedMeshCalibrateCommand> Subject;

        public BedMeshCalibrateCommand_When_parsing_mixed_parameter_order()
        {
            Subject = new(() => new BedMeshCalibrateCommand(
                new BaseKlipperCommand("BED_MESH_CALIBRATE PROFILE=my_mesh ADAPTIVE=1 ADAPTIVE_MARGIN=5")));
        }

        [Test]
        public void It_should_parse_parameters_in_any_order()
        {
            Subject.Value.Adaptive.Should().Be(1);
            Subject.Value.AdaptiveMargin.Should().Be(5m);
            Subject.Value.Profile.Should().Be("my_mesh");
        }

        [Test]
        public void It_should_generate_correct_human_readable_string()
        {
            var result = Subject.Value.ToHumanReadableString();
            result.Should().Contain("(adaptive)");
            result.Should().Contain("margin=5mm");
            result.Should().Contain("as 'my_mesh'");
        }
    }

    public class BedMeshCalibrateCommand_When_parsing_adaptive_with_profile_no_margin : BedMeshCalibrateCommand_Tests
    {
        protected Lazy<BedMeshCalibrateCommand> Subject;

        public BedMeshCalibrateCommand_When_parsing_adaptive_with_profile_no_margin()
        {
            Subject = new(() => new BedMeshCalibrateCommand(
                new BaseKlipperCommand("BED_MESH_CALIBRATE ADAPTIVE=1 PROFILE=profile1")));
        }

        [Test]
        public void It_should_parse_adaptive()
            => Subject.Value.Adaptive.Should().Be(1);

        [Test]
        public void It_should_have_null_adaptive_margin()
            => Subject.Value.AdaptiveMargin.Should().BeNull();

        [Test]
        public void It_should_parse_profile()
            => Subject.Value.Profile.Should().Be("profile1");

        [Test]
        public void It_should_generate_human_readable_string_without_margin()
        {
            var result = Subject.Value.ToHumanReadableString();
            result.Should().Contain("(adaptive)");
            result.Should().Contain("as 'profile1'");
            result.Should().NotContain("margin=");
        }
    }

    public class BedMeshCalibrateCommand_When_parsing_negative_margin : BedMeshCalibrateCommand_Tests
    {
        protected Lazy<BedMeshCalibrateCommand> Subject;

        public BedMeshCalibrateCommand_When_parsing_negative_margin()
        {
            Subject = new(() => new BedMeshCalibrateCommand(
                new BaseKlipperCommand("BED_MESH_CALIBRATE ADAPTIVE=1 ADAPTIVE_MARGIN=-5")));
        }

        [Test]
        public void It_should_parse_negative_margin()
            => Subject.Value.AdaptiveMargin.Should().Be(-5m);

        [Test]
        public void It_should_generate_human_readable_string_with_negative_margin()
            => Subject.Value.ToHumanReadableString().Should().Contain("margin=-5mm");
    }

    public class BedMeshCalibrateCommand_When_parsing_very_small_decimal_margin : BedMeshCalibrateCommand_Tests
    {
        protected Lazy<BedMeshCalibrateCommand> Subject;

        public BedMeshCalibrateCommand_When_parsing_very_small_decimal_margin()
        {
            Subject = new(() => new BedMeshCalibrateCommand(
                new BaseKlipperCommand("BED_MESH_CALIBRATE ADAPTIVE=1 ADAPTIVE_MARGIN=0.1")));
        }

        [Test]
        public void It_should_parse_small_decimal_margin()
            => Subject.Value.AdaptiveMargin.Should().Be(0.1m);

        [Test]
        public void It_should_generate_human_readable_string_with_small_decimal()
            => Subject.Value.ToHumanReadableString().Should().Contain("margin=0.1mm");
    }

    public class BedMeshCalibrateCommand_When_parsing_empty_profile : BedMeshCalibrateCommand_Tests
    {
        protected Lazy<BedMeshCalibrateCommand> Subject;

        public BedMeshCalibrateCommand_When_parsing_empty_profile()
        {
            Subject = new(() => new BedMeshCalibrateCommand(
                new BaseKlipperCommand("BED_MESH_CALIBRATE PROFILE=")));
        }

        [Test]
        public void It_should_parse_empty_profile_as_null()
            => Subject.Value.Profile.Should().BeNull();

        [Test]
        public void It_should_not_include_profile_in_human_readable_string_when_empty()
            => Subject.Value.ToHumanReadableString().Should().NotContain("as");
    }

    public class BedMeshCalibrateCommand_When_parsing_profile_only : BedMeshCalibrateCommand_Tests
    {
        protected Lazy<BedMeshCalibrateCommand> Subject;

        public BedMeshCalibrateCommand_When_parsing_profile_only()
        {
            Subject = new(() => new BedMeshCalibrateCommand(
                new BaseKlipperCommand("BED_MESH_CALIBRATE PROFILE=another_profile")));
        }

        [Test]
        public void It_should_have_null_adaptive()
            => Subject.Value.Adaptive.Should().BeNull();

        [Test]
        public void It_should_have_null_adaptive_margin()
            => Subject.Value.AdaptiveMargin.Should().BeNull();

        [Test]
        public void It_should_parse_profile()
            => Subject.Value.Profile.Should().Be("another_profile");

        [Test]
        public void It_should_generate_human_readable_string_with_profile_only()
            => Subject.Value.ToHumanReadableString().Should().Be("(klipper) Calibrate Bed Mesh as 'another_profile'");
    }

    public class BedMeshCalibrateCommand_When_created_from_base_klipper_command : BedMeshCalibrateCommand_Tests
    {
        protected Lazy<BedMeshCalibrateCommand> Subject;

        public BedMeshCalibrateCommand_When_created_from_base_klipper_command()
        {
            var baseCommand = new BaseKlipperCommand("BED_MESH_CALIBRATE ADAPTIVE=1 ADAPTIVE_MARGIN=5");
            Subject = new(() => new BedMeshCalibrateCommand(baseCommand));
        }

        [Test]
        public void It_should_parse_adaptive()
            => Subject.Value.Adaptive.Should().Be(1);

        [Test]
        public void It_should_parse_adaptive_margin()
            => Subject.Value.AdaptiveMargin.Should().Be(5m);

        [Test]
        public void It_should_preserve_original_statement()
            => Subject.Value.OriginalStatement.Should().Be("BED_MESH_CALIBRATE ADAPTIVE=1 ADAPTIVE_MARGIN=5");
    }

    public class BedMeshCalibrateCommand_When_created_from_string : BedMeshCalibrateCommand_Tests
    {
        protected Lazy<BedMeshCalibrateCommand> Subject;

        public BedMeshCalibrateCommand_When_created_from_string()
        {
            Subject = new(() => new BedMeshCalibrateCommand(
                "BED_MESH_CALIBRATE ADAPTIVE=1 ADAPTIVE_MARGIN=5"));
        }

        [Test]
        public void It_should_parse_adaptive()
            => Subject.Value.Adaptive.Should().Be(1);

        [Test]
        public void It_should_parse_adaptive_margin()
            => Subject.Value.AdaptiveMargin.Should().Be(5m);

        [Test]
        public void It_should_preserve_original_statement()
            => Subject.Value.OriginalStatement.Should().Be("BED_MESH_CALIBRATE ADAPTIVE=1 ADAPTIVE_MARGIN=5");
    }

    public class BedMeshCalibrateCommand_When_adaptive_is_greater_than_one : BedMeshCalibrateCommand_Tests
    {
        protected Lazy<BedMeshCalibrateCommand> Subject;

        public BedMeshCalibrateCommand_When_adaptive_is_greater_than_one()
        {
            Subject = new(() => new BedMeshCalibrateCommand(
                new BaseKlipperCommand("BED_MESH_CALIBRATE ADAPTIVE=2")));
        }

        [Test]
        public void It_should_parse_adaptive_as_two()
            => Subject.Value.Adaptive.Should().Be(2);

        [Test]
        public void It_should_not_treat_it_as_true_adaptive_in_human_readable_string()
            => Subject.Value.ToHumanReadableString().Should().NotContain("(adaptive)");
    }

    public class BedMeshCalibrateCommand_When_parsing_parameters_with_extra_whitespace : BedMeshCalibrateCommand_Tests
    {
        protected Lazy<BedMeshCalibrateCommand> Subject;

        public BedMeshCalibrateCommand_When_parsing_parameters_with_extra_whitespace()
        {
            Subject = new(() => new BedMeshCalibrateCommand(
                new BaseKlipperCommand("BED_MESH_CALIBRATE   ADAPTIVE=1   ADAPTIVE_MARGIN=5")));
        }

        [Test]
        public void It_should_parse_adaptive()
            => Subject.Value.Adaptive.Should().Be(1);

        [Test]
        public void It_should_parse_adaptive_margin()
            => Subject.Value.AdaptiveMargin.Should().Be(5m);
    }

    public class BedMeshCalibrateCommand_When_profile_has_special_characters : BedMeshCalibrateCommand_Tests
    {
        protected Lazy<BedMeshCalibrateCommand> Subject;

        public BedMeshCalibrateCommand_When_profile_has_special_characters()
        {
            Subject = new(() => new BedMeshCalibrateCommand(
                new BaseKlipperCommand("BED_MESH_CALIBRATE PROFILE=0.4_nozzle")));
        }

        [Test]
        public void It_should_parse_profile_with_dots_and_underscores()
            => Subject.Value.Profile.Should().Be("0.4_nozzle");

        [Test]
        public void It_should_generate_human_readable_string_with_special_profile()
            => Subject.Value.ToHumanReadableString().Should().Contain("as '0.4_nozzle'");
    }

    public class BedMeshCalibrateCommand_ToHumanReadableString_With_only_adaptive_enabled : BedMeshCalibrateCommand_Tests
    {
        protected Lazy<BedMeshCalibrateCommand> Subject;

        public BedMeshCalibrateCommand_ToHumanReadableString_With_only_adaptive_enabled()
        {
            Subject = new(() => new BedMeshCalibrateCommand(
                new BaseKlipperCommand("BED_MESH_CALIBRATE ADAPTIVE=1")));
        }

        [Test]
        public void It_should_show_adaptive_flag()
        {
            var result = Subject.Value.ToHumanReadableString();
            result.Should().Contain("(adaptive)");
            result.Should().NotContain("margin=");
            result.Should().NotContain("as '");
        }
    }

    public class BedMeshCalibrateCommand_ToHumanReadableString_With_all_features : BedMeshCalibrateCommand_Tests
    {
        protected Lazy<BedMeshCalibrateCommand> Subject;

        public BedMeshCalibrateCommand_ToHumanReadableString_With_all_features()
        {
            Subject = new(() => new BedMeshCalibrateCommand(
                new BaseKlipperCommand("BED_MESH_CALIBRATE ADAPTIVE=1 ADAPTIVE_MARGIN=10 PROFILE=calibrated")));
        }

        [Test]
        public void It_should_include_all_parts_in_human_readable_string()
        {
            var result = Subject.Value.ToHumanReadableString();
            result.Should().Contain("Calibrate Bed Mesh");
            result.Should().Contain("(adaptive)");
            result.Should().Contain("margin=10mm");
            result.Should().Contain("as 'calibrated'");
        }

        [Test]
        public void It_should_start_with_klipper_prefix()
            => Subject.Value.ToHumanReadableString().Should().StartWith("(klipper)");
    }
}
