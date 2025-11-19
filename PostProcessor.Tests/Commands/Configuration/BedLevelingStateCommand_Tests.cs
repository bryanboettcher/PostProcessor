using System;
using FluentAssertions;
using NUnit.Framework;
using PostProcessor.Core.GCodes.Configuration;
using PostProcessor.Core.GCodes.Core;

namespace PostProcessor.Tests.Commands.Configuration;

[TestFixture]
public class BedLevelingStateCommand_Tests
{
    // ==================== BedLevelingStateCommand (M420) Tests ====================
    public class BedLevelingStateCommand_Basic_Tests
    {
        protected string Input = string.Empty;
        protected Lazy<BedLevelingStateCommand> _sut;
        protected BedLevelingStateCommand Subject => _sut.Value;

        public BedLevelingStateCommand_Basic_Tests()
            => _sut = new(() => new(new(Input)));

        public class When_parsing_M420_with_S1 : BedLevelingStateCommand_Basic_Tests
        {
            public When_parsing_M420_with_S1() => Input = "M420 S1";

            [Test]
            public void It_should_parse_S_parameter_as_true() => Subject.S.Should().BeTrue();

            [Test]
            public void It_should_not_have_Z_parameter() => Subject.Z.Should().BeNull();

            [Test]
            public void It_should_generate_correct_human_readable_string()
                => Subject.ToHumanReadableString().Should().Be("(config) Bed Leveling: Enabled");

            [Test]
            public void It_should_preserve_original_statement()
                => Subject.OriginalStatement.Should().Be("M420 S1");

            [Test]
            public void It_should_have_correct_command_number()
                => Subject.CommandNumber.Should().Be(420);
        }

        public class When_parsing_M420_with_S0 : BedLevelingStateCommand_Basic_Tests
        {
            public When_parsing_M420_with_S0() => Input = "M420 S0";

            [Test]
            public void It_should_parse_S_parameter_as_false() => Subject.S.Should().BeFalse();

            [Test]
            public void It_should_not_have_Z_parameter() => Subject.Z.Should().BeNull();

            [Test]
            public void It_should_generate_correct_human_readable_string()
                => Subject.ToHumanReadableString().Should().Be("(config) Bed Leveling: Disabled");

            [Test]
            public void It_should_preserve_original_statement()
                => Subject.OriginalStatement.Should().Be("M420 S0");

            [Test]
            public void It_should_have_correct_command_number()
                => Subject.CommandNumber.Should().Be(420);
        }

        public class When_parsing_M420_with_Z_parameter : BedLevelingStateCommand_Basic_Tests
        {
            public When_parsing_M420_with_Z_parameter() => Input = "M420 Z10";

            [Test]
            public void It_should_not_have_S_parameter() => Subject.S.Should().BeNull();

            [Test]
            public void It_should_parse_Z_parameter() => Subject.Z.Should().Be(10);

            [Test]
            public void It_should_generate_correct_human_readable_string()
                => Subject.ToHumanReadableString().Should().Be("(config) Z Fade: 10mm");

            [Test]
            public void It_should_preserve_original_statement()
                => Subject.OriginalStatement.Should().Be("M420 Z10");
        }

        public class When_parsing_M420_with_S1_and_Z : BedLevelingStateCommand_Basic_Tests
        {
            public When_parsing_M420_with_S1_and_Z() => Input = "M420 S1 Z10";

            [Test]
            public void It_should_parse_S_parameter_as_true() => Subject.S.Should().BeTrue();

            [Test]
            public void It_should_parse_Z_parameter() => Subject.Z.Should().Be(10);

            [Test]
            public void It_should_generate_correct_human_readable_string()
                => Subject.ToHumanReadableString().Should().Be("(config) Bed Leveling: Enabled, Z Fade: 10mm");

            [Test]
            public void It_should_preserve_original_statement()
                => Subject.OriginalStatement.Should().Be("M420 S1 Z10");

            [Test]
            public void It_should_have_correct_command_number()
                => Subject.CommandNumber.Should().Be(420);
        }

        public class When_parsing_M420_with_S0_and_Z : BedLevelingStateCommand_Basic_Tests
        {
            public When_parsing_M420_with_S0_and_Z() => Input = "M420 S0 Z5";

            [Test]
            public void It_should_parse_S_parameter_as_false() => Subject.S.Should().BeFalse();

            [Test]
            public void It_should_parse_Z_parameter() => Subject.Z.Should().Be(5);

            [Test]
            public void It_should_generate_correct_human_readable_string()
                => Subject.ToHumanReadableString().Should().Be("(config) Bed Leveling: Disabled, Z Fade: 5mm");

            [Test]
            public void It_should_preserve_original_statement()
                => Subject.OriginalStatement.Should().Be("M420 S0 Z5");
        }

        public class When_parsing_M420_with_no_parameters : BedLevelingStateCommand_Basic_Tests
        {
            public When_parsing_M420_with_no_parameters() => Input = "M420";

            [Test]
            public void It_should_not_have_S_parameter() => Subject.S.Should().BeNull();

            [Test]
            public void It_should_not_have_Z_parameter() => Subject.Z.Should().BeNull();

            [Test]
            public void It_should_generate_default_human_readable_string()
                => Subject.ToHumanReadableString().Should().Be("(config) Bed Leveling State");

            [Test]
            public void It_should_preserve_original_statement()
                => Subject.OriginalStatement.Should().Be("M420");

            [Test]
            public void It_should_have_correct_command_number()
                => Subject.CommandNumber.Should().Be(420);
        }

        public class When_parsing_M420_compact_format : BedLevelingStateCommand_Basic_Tests
        {
            public When_parsing_M420_compact_format() => Input = "M420S1Z10";

            [Test]
            public void It_should_parse_S_parameter_as_true() => Subject.S.Should().BeTrue();

            [Test]
            public void It_should_parse_Z_parameter() => Subject.Z.Should().Be(10);

            [Test]
            public void It_should_generate_correct_human_readable_string()
                => Subject.ToHumanReadableString().Should().Be("(config) Bed Leveling: Enabled, Z Fade: 10mm");
        }

        public class When_parsing_M420_with_decimal_Z : BedLevelingStateCommand_Basic_Tests
        {
            public When_parsing_M420_with_decimal_Z() => Input = "M420 S1 Z10.5";

            [Test]
            public void It_should_parse_S_parameter_as_true() => Subject.S.Should().BeTrue();

            [Test]
            public void It_should_parse_decimal_Z_parameter() => Subject.Z.Should().Be(10.5m);

            [Test]
            public void It_should_generate_correct_human_readable_string()
                => Subject.ToHumanReadableString().Should().Be("(config) Bed Leveling: Enabled, Z Fade: 10.5mm");
        }

        public class When_parsing_M420_with_large_Z : BedLevelingStateCommand_Basic_Tests
        {
            public When_parsing_M420_with_large_Z() => Input = "M420 S1 Z100";

            [Test]
            public void It_should_parse_S_parameter_as_true() => Subject.S.Should().BeTrue();

            [Test]
            public void It_should_parse_large_Z_parameter() => Subject.Z.Should().Be(100);

            [Test]
            public void It_should_generate_correct_human_readable_string()
                => Subject.ToHumanReadableString().Should().Be("(config) Bed Leveling: Enabled, Z Fade: 100mm");
        }

        public class When_parsing_M420_with_small_Z : BedLevelingStateCommand_Basic_Tests
        {
            public When_parsing_M420_with_small_Z() => Input = "M420 S1 Z0.5";

            [Test]
            public void It_should_parse_S_parameter_as_true() => Subject.S.Should().BeTrue();

            [Test]
            public void It_should_parse_small_decimal_Z_parameter() => Subject.Z.Should().Be(0.5m);

            [Test]
            public void It_should_generate_correct_human_readable_string()
                => Subject.ToHumanReadableString().Should().Be("(config) Bed Leveling: Enabled, Z Fade: 0.5mm");
        }

        public class When_parsing_M420_with_trailing_comment : BedLevelingStateCommand_Basic_Tests
        {
            public When_parsing_M420_with_trailing_comment() => Input = "M420 S1 Z10 ; Enable bed leveling";

            [Test]
            public void It_should_parse_S_parameter_as_true() => Subject.S.Should().BeTrue();

            [Test]
            public void It_should_parse_Z_parameter() => Subject.Z.Should().Be(10);

            [Test]
            public void It_should_preserve_original_with_comment()
                => Subject.OriginalStatement.Should().Be("M420 S1 Z10 ; Enable bed leveling");

            [Test]
            public void It_should_generate_correct_human_readable_string()
                => Subject.ToHumanReadableString().Should().Be("(config) Bed Leveling: Enabled, Z Fade: 10mm");
        }

        public class When_parsing_M420_with_extra_spaces : BedLevelingStateCommand_Basic_Tests
        {
            public When_parsing_M420_with_extra_spaces() => Input = "M420  S1  Z10  ";

            [Test]
            public void It_should_parse_S_parameter_ignoring_spaces() => Subject.S.Should().BeTrue();

            [Test]
            public void It_should_parse_Z_parameter_ignoring_spaces() => Subject.Z.Should().Be(10);

            [Test]
            public void It_should_generate_correct_human_readable_string()
                => Subject.ToHumanReadableString().Should().Be("(config) Bed Leveling: Enabled, Z Fade: 10mm");
        }

        public class When_parsing_M420_with_S2_as_truthy : BedLevelingStateCommand_Basic_Tests
        {
            public When_parsing_M420_with_S2_as_truthy() => Input = "M420 S2";

            [Test]
            public void It_should_parse_nonzero_S_as_true() => Subject.S.Should().BeTrue();

            [Test]
            public void It_should_not_have_Z_parameter() => Subject.Z.Should().BeNull();

            [Test]
            public void It_should_generate_correct_human_readable_string()
                => Subject.ToHumanReadableString().Should().Be("(config) Bed Leveling: Enabled");
        }

        public class When_parsing_M420_with_Z_only_decimal : BedLevelingStateCommand_Basic_Tests
        {
            public When_parsing_M420_with_Z_only_decimal() => Input = "M420 Z15.75";

            [Test]
            public void It_should_not_have_S_parameter() => Subject.S.Should().BeNull();

            [Test]
            public void It_should_parse_decimal_Z_parameter() => Subject.Z.Should().Be(15.75m);

            [Test]
            public void It_should_generate_correct_human_readable_string()
                => Subject.ToHumanReadableString().Should().Be("(config) Z Fade: 15.75mm");
        }

        public class When_parsing_M420_with_Z_zero : BedLevelingStateCommand_Basic_Tests
        {
            public When_parsing_M420_with_Z_zero() => Input = "M420 S1 Z0";

            [Test]
            public void It_should_parse_S_parameter_as_true() => Subject.S.Should().BeTrue();

            [Test]
            public void It_should_parse_zero_Z_parameter() => Subject.Z.Should().Be(0);

            [Test]
            public void It_should_generate_correct_human_readable_string()
                => Subject.ToHumanReadableString().Should().Be("(config) Bed Leveling: Enabled, Z Fade: 0mm");
        }

        public class When_parsing_M420_reverse_parameter_order : BedLevelingStateCommand_Basic_Tests
        {
            public When_parsing_M420_reverse_parameter_order() => Input = "M420 Z8 S1";

            [Test]
            public void It_should_parse_S_parameter_as_true() => Subject.S.Should().BeTrue();

            [Test]
            public void It_should_parse_Z_parameter() => Subject.Z.Should().Be(8);

            [Test]
            public void It_should_generate_correct_human_readable_string()
                => Subject.ToHumanReadableString().Should().Be("(config) Bed Leveling: Enabled, Z Fade: 8mm");
        }
    }
}
