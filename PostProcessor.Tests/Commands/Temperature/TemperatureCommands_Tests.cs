using System;
using FluentAssertions;
using NUnit.Framework;
using PostProcessor.Core.GCodes.Core;
using PostProcessor.Core.GCodes.Temperature;

namespace PostProcessor.Tests.Commands.Temperature;

[TestFixture]
public class TemperatureCommands_Tests
{
    // ==================== SetHotendTempCommand (M104) Tests ====================
    public class SetHotendTempCommand_Tests
    {
        protected string Input = string.Empty;
        protected Lazy<SetHotendTempCommand> _sut;
        protected SetHotendTempCommand Subject => _sut.Value;

        public SetHotendTempCommand_Tests()
            => _sut = new(() => new(new(Input)));

        public class When_parsing_M104_with_temp_only : SetHotendTempCommand_Tests
        {
            public When_parsing_M104_with_temp_only() => Input = "M104 S200";

            [Test]
            public void It_should_parse_S_parameter() => Subject.S.Should().Be(200);

            [Test]
            public void It_should_not_have_T_parameter() => Subject.T.Should().BeNull();

            [Test]
            public void It_should_generate_correct_human_readable_string()
                => Subject.ToHumanReadableString().Should().Be("Set Hotend to 200°C");

            [Test]
            public void It_should_preserve_original_statement()
                => Subject.OriginalStatement.Should().Be("M104 S200");

            [Test]
            public void It_should_have_correct_command_number()
                => Subject.CommandNumber.Should().Be(104);
        }

        public class When_parsing_M104_with_tool_selection : SetHotendTempCommand_Tests
        {
            public When_parsing_M104_with_tool_selection() => Input = "M104 S200 T1";

            [Test]
            public void It_should_parse_S_parameter() => Subject.S.Should().Be(200);

            [Test]
            public void It_should_parse_T_parameter() => Subject.T.Should().Be(1);

            [Test]
            public void It_should_generate_correct_human_readable_string()
                => Subject.ToHumanReadableString().Should().Be("Set Hotend T1 to 200°C");

            [Test]
            public void It_should_preserve_original_statement()
                => Subject.OriginalStatement.Should().Be("M104 S200 T1");
        }

        public class When_parsing_M104_compact : SetHotendTempCommand_Tests
        {
            public When_parsing_M104_compact() => Input = "M104S200T1";

            [Test]
            public void It_should_parse_S_parameter() => Subject.S.Should().Be(200);

            [Test]
            public void It_should_parse_T_parameter() => Subject.T.Should().Be(1);

            [Test]
            public void It_should_generate_correct_human_readable_string()
                => Subject.ToHumanReadableString().Should().Be("Set Hotend T1 to 200°C");
        }

        public class When_parsing_M104_with_decimal_temp : SetHotendTempCommand_Tests
        {
            public When_parsing_M104_with_decimal_temp() => Input = "M104 S199.5";

            [Test]
            public void It_should_parse_decimal_S_parameter() => Subject.S.Should().Be(199.5m);

            [Test]
            public void It_should_not_have_T_parameter() => Subject.T.Should().BeNull();

            [Test]
            public void It_should_generate_correct_human_readable_string()
                => Subject.ToHumanReadableString().Should().Be("Set Hotend to 199.5°C");
        }

        public class When_parsing_M104_with_tool_zero : SetHotendTempCommand_Tests
        {
            public When_parsing_M104_with_tool_zero() => Input = "M104 S210 T0";

            [Test]
            public void It_should_parse_S_parameter() => Subject.S.Should().Be(210);

            [Test]
            public void It_should_parse_T_parameter_as_zero() => Subject.T.Should().Be(0);

            [Test]
            public void It_should_generate_correct_human_readable_string()
                => Subject.ToHumanReadableString().Should().Be("Set Hotend T0 to 210°C");
        }

        public class When_parsing_M104_with_zero_temp : SetHotendTempCommand_Tests
        {
            public When_parsing_M104_with_zero_temp() => Input = "M104 S0";

            [Test]
            public void It_should_parse_S_parameter_as_zero() => Subject.S.Should().Be(0);

            [Test]
            public void It_should_not_have_T_parameter() => Subject.T.Should().BeNull();

            [Test]
            public void It_should_generate_correct_human_readable_string()
                => Subject.ToHumanReadableString().Should().Be("Set Hotend to 0°C");
        }

        public class When_parsing_M104_with_high_temp : SetHotendTempCommand_Tests
        {
            public When_parsing_M104_with_high_temp() => Input = "M104 S300";

            [Test]
            public void It_should_parse_high_temperature() => Subject.S.Should().Be(300);

            [Test]
            public void It_should_not_have_T_parameter() => Subject.T.Should().BeNull();
        }

        public class When_parsing_M104_with_multiple_tools : SetHotendTempCommand_Tests
        {
            public When_parsing_M104_with_multiple_tools() => Input = "M104 S220 T2";

            [Test]
            public void It_should_parse_S_parameter() => Subject.S.Should().Be(220);

            [Test]
            public void It_should_parse_T_parameter() => Subject.T.Should().Be(2);
        }

        public class When_parsing_M104_with_tool_number : SetHotendTempCommand_Tests
        {
            public When_parsing_M104_with_tool_number() => Input = "M104 S200 T2";

            [Test]
            public void It_should_parse_S_parameter() => Subject.S.Should().Be(200);

            [Test]
            public void It_should_parse_T_parameter_as_int() => Subject.T.Should().Be(2);
        }

        public class When_parsing_M104_with_trailing_comment : SetHotendTempCommand_Tests
        {
            public When_parsing_M104_with_trailing_comment() => Input = "M104 S200 ; Heat nozzle";

            [Test]
            public void It_should_parse_S_parameter() => Subject.S.Should().Be(200);

            [Test]
            public void It_should_not_have_T_parameter() => Subject.T.Should().BeNull();

            [Test]
            public void It_should_preserve_original_with_comment()
                => Subject.OriginalStatement.Should().Be("M104 S200 ; Heat nozzle");
        }

        public class When_parsing_M104_without_S_parameter : SetHotendTempCommand_Tests
        {
            public When_parsing_M104_without_S_parameter() => Input = "M104";

            [Test]
            public void It_should_not_have_S_parameter() => Subject.S.Should().BeNull();

            [Test]
            public void It_should_not_have_T_parameter() => Subject.T.Should().BeNull();
        }

        public class When_parsing_M104_with_large_decimal : SetHotendTempCommand_Tests
        {
            public When_parsing_M104_with_large_decimal() => Input = "M104 S250.75 T0";

            [Test]
            public void It_should_parse_S_parameter() => Subject.S.Should().Be(250.75m);

            [Test]
            public void It_should_parse_T_parameter() => Subject.T.Should().Be(0);
        }

        public class When_parsing_M104_with_extra_spaces : SetHotendTempCommand_Tests
        {
            public When_parsing_M104_with_extra_spaces() => Input = "M104  S200  T1  ";

            [Test]
            public void It_should_parse_S_parameter_ignoring_spaces() => Subject.S.Should().Be(200);

            [Test]
            public void It_should_parse_T_parameter_ignoring_spaces() => Subject.T.Should().Be(1);
        }
    }

    // ==================== SetHotendTempAndWaitCommand (M109) Tests ====================
    public class SetHotendTempAndWaitCommand_Tests
    {
        protected string Input = string.Empty;
        protected Lazy<SetHotendTempAndWaitCommand> _sut;
        protected SetHotendTempAndWaitCommand Subject => _sut.Value;

        public SetHotendTempAndWaitCommand_Tests()
            => _sut = new(() => new(new(Input)));

        public class When_parsing_M109_with_temp_only : SetHotendTempAndWaitCommand_Tests
        {
            public When_parsing_M109_with_temp_only() => Input = "M109 S210";

            [Test]
            public void It_should_parse_S_parameter() => Subject.S.Should().Be(210);

            [Test]
            public void It_should_not_have_T_parameter() => Subject.T.Should().BeNull();

            [Test]
            public void It_should_generate_correct_human_readable_string()
                => Subject.ToHumanReadableString().Should().Be("Set Hotend to 210°C and Wait");

            [Test]
            public void It_should_preserve_original_statement()
                => Subject.OriginalStatement.Should().Be("M109 S210");

            [Test]
            public void It_should_have_correct_command_number()
                => Subject.CommandNumber.Should().Be(109);
        }

        public class When_parsing_M109_with_tool_selection : SetHotendTempAndWaitCommand_Tests
        {
            public When_parsing_M109_with_tool_selection() => Input = "M109 S210 T0";

            [Test]
            public void It_should_parse_S_parameter() => Subject.S.Should().Be(210);

            [Test]
            public void It_should_parse_T_parameter() => Subject.T.Should().Be(0);

            [Test]
            public void It_should_generate_correct_human_readable_string()
                => Subject.ToHumanReadableString().Should().Be("Set Hotend T0 to 210°C and Wait");

            [Test]
            public void It_should_preserve_original_statement()
                => Subject.OriginalStatement.Should().Be("M109 S210 T0");
        }

        public class When_parsing_M109_compact : SetHotendTempAndWaitCommand_Tests
        {
            public When_parsing_M109_compact() => Input = "M109S215T2";

            [Test]
            public void It_should_parse_S_parameter() => Subject.S.Should().Be(215);

            [Test]
            public void It_should_parse_T_parameter() => Subject.T.Should().Be(2);

            [Test]
            public void It_should_generate_correct_human_readable_string()
                => Subject.ToHumanReadableString().Should().Be("Set Hotend T2 to 215°C and Wait");
        }

        public class When_parsing_M109_with_zero_temp : SetHotendTempAndWaitCommand_Tests
        {
            public When_parsing_M109_with_zero_temp() => Input = "M109 S0";

            [Test]
            public void It_should_parse_S_parameter_as_zero() => Subject.S.Should().Be(0);

            [Test]
            public void It_should_not_have_T_parameter() => Subject.T.Should().BeNull();

            [Test]
            public void It_should_generate_correct_human_readable_string()
                => Subject.ToHumanReadableString().Should().Be("Set Hotend to 0°C and Wait");
        }

        public class When_parsing_M109_with_high_temp : SetHotendTempAndWaitCommand_Tests
        {
            public When_parsing_M109_with_high_temp() => Input = "M109 S280";

            [Test]
            public void It_should_parse_high_temperature() => Subject.S.Should().Be(280);

            [Test]
            public void It_should_not_have_T_parameter() => Subject.T.Should().BeNull();
        }

        public class When_parsing_M109_with_decimal_temp : SetHotendTempAndWaitCommand_Tests
        {
            public When_parsing_M109_with_decimal_temp() => Input = "M109 S210.5";

            [Test]
            public void It_should_parse_decimal_S_parameter() => Subject.S.Should().Be(210.5m);

            [Test]
            public void It_should_not_have_T_parameter() => Subject.T.Should().BeNull();

            [Test]
            public void It_should_generate_correct_human_readable_string()
                => Subject.ToHumanReadableString().Should().Be("Set Hotend to 210.5°C and Wait");
        }

        public class When_parsing_M109_with_multiple_tools : SetHotendTempAndWaitCommand_Tests
        {
            public When_parsing_M109_with_multiple_tools() => Input = "M109 S230 T1";

            [Test]
            public void It_should_parse_S_parameter() => Subject.S.Should().Be(230);

            [Test]
            public void It_should_parse_T_parameter() => Subject.T.Should().Be(1);

            [Test]
            public void It_should_generate_correct_human_readable_string()
                => Subject.ToHumanReadableString().Should().Be("Set Hotend T1 to 230°C and Wait");
        }

        public class When_parsing_M109_with_trailing_comment : SetHotendTempAndWaitCommand_Tests
        {
            public When_parsing_M109_with_trailing_comment() => Input = "M109 S210 ; Wait for hotend";

            [Test]
            public void It_should_parse_S_parameter() => Subject.S.Should().Be(210);

            [Test]
            public void It_should_not_have_T_parameter() => Subject.T.Should().BeNull();

            [Test]
            public void It_should_preserve_original_with_comment()
                => Subject.OriginalStatement.Should().Be("M109 S210 ; Wait for hotend");
        }

        public class When_parsing_M109_without_S_parameter : SetHotendTempAndWaitCommand_Tests
        {
            public When_parsing_M109_without_S_parameter() => Input = "M109";

            [Test]
            public void It_should_not_have_S_parameter() => Subject.S.Should().BeNull();

            [Test]
            public void It_should_not_have_T_parameter() => Subject.T.Should().BeNull();
        }

        public class When_parsing_M109_with_large_decimal : SetHotendTempAndWaitCommand_Tests
        {
            public When_parsing_M109_with_large_decimal() => Input = "M109 S245.25 T1";

            [Test]
            public void It_should_parse_S_parameter() => Subject.S.Should().Be(245.25m);

            [Test]
            public void It_should_parse_T_parameter() => Subject.T.Should().Be(1);
        }

        public class When_parsing_M109_with_extra_spaces : SetHotendTempAndWaitCommand_Tests
        {
            public When_parsing_M109_with_extra_spaces() => Input = "M109  S210  T0  ";

            [Test]
            public void It_should_parse_S_parameter_ignoring_spaces() => Subject.S.Should().Be(210);

            [Test]
            public void It_should_parse_T_parameter_ignoring_spaces() => Subject.T.Should().Be(0);
        }

        public class When_parsing_M109_with_low_temp : SetHotendTempAndWaitCommand_Tests
        {
            public When_parsing_M109_with_low_temp() => Input = "M109 S25";

            [Test]
            public void It_should_parse_low_temperature() => Subject.S.Should().Be(25);

            [Test]
            public void It_should_not_have_T_parameter() => Subject.T.Should().BeNull();
        }
    }

    // ==================== SetBedTempCommand (M140) Tests ====================
    public class SetBedTempCommand_Tests
    {
        protected string Input = string.Empty;
        protected Lazy<SetBedTempCommand> _sut;
        protected SetBedTempCommand Subject => _sut.Value;

        public SetBedTempCommand_Tests()
            => _sut = new(() => new(new(Input)));

        public class When_parsing_M140_with_temp : SetBedTempCommand_Tests
        {
            public When_parsing_M140_with_temp() => Input = "M140 S60";

            [Test]
            public void It_should_parse_S_parameter() => Subject.S.Should().Be(60);

            [Test]
            public void It_should_generate_correct_human_readable_string()
                => Subject.ToHumanReadableString().Should().Be("Set Bed to 60°C");

            [Test]
            public void It_should_preserve_original_statement()
                => Subject.OriginalStatement.Should().Be("M140 S60");

            [Test]
            public void It_should_have_correct_command_number()
                => Subject.CommandNumber.Should().Be(140);
        }

        public class When_parsing_M140_compact : SetBedTempCommand_Tests
        {
            public When_parsing_M140_compact() => Input = "M140S60";

            [Test]
            public void It_should_parse_S_parameter() => Subject.S.Should().Be(60);

            [Test]
            public void It_should_generate_correct_human_readable_string()
                => Subject.ToHumanReadableString().Should().Be("Set Bed to 60°C");
        }

        public class When_parsing_M140_with_decimal_temp : SetBedTempCommand_Tests
        {
            public When_parsing_M140_with_decimal_temp() => Input = "M140 S55.5";

            [Test]
            public void It_should_parse_decimal_S_parameter() => Subject.S.Should().Be(55.5m);

            [Test]
            public void It_should_generate_correct_human_readable_string()
                => Subject.ToHumanReadableString().Should().Be("Set Bed to 55.5°C");
        }

        public class When_parsing_M140_with_zero_temp : SetBedTempCommand_Tests
        {
            public When_parsing_M140_with_zero_temp() => Input = "M140 S0";

            [Test]
            public void It_should_parse_S_parameter_as_zero() => Subject.S.Should().Be(0);

            [Test]
            public void It_should_generate_correct_human_readable_string()
                => Subject.ToHumanReadableString().Should().Be("Set Bed to 0°C");
        }

        public class When_parsing_M140_with_spaces : SetBedTempCommand_Tests
        {
            public When_parsing_M140_with_spaces() => Input = "M140  S65  ";

            [Test]
            public void It_should_parse_S_parameter_ignoring_extra_spaces() => Subject.S.Should().Be(65);

            [Test]
            public void It_should_generate_correct_human_readable_string()
                => Subject.ToHumanReadableString().Should().Be("Set Bed to 65°C");
        }

        public class When_parsing_M140_with_high_temp : SetBedTempCommand_Tests
        {
            public When_parsing_M140_with_high_temp() => Input = "M140 S110";

            [Test]
            public void It_should_parse_high_temperature() => Subject.S.Should().Be(110);

            [Test]
            public void It_should_generate_correct_human_readable_string()
                => Subject.ToHumanReadableString().Should().Be("Set Bed to 110°C");
        }

        public class When_parsing_M140_with_trailing_comment : SetBedTempCommand_Tests
        {
            public When_parsing_M140_with_trailing_comment() => Input = "M140 S60 ; Heat bed";

            [Test]
            public void It_should_parse_S_parameter() => Subject.S.Should().Be(60);

            [Test]
            public void It_should_preserve_original_with_comment()
                => Subject.OriginalStatement.Should().Be("M140 S60 ; Heat bed");
        }

        public class When_parsing_M140_without_S_parameter : SetBedTempCommand_Tests
        {
            public When_parsing_M140_without_S_parameter() => Input = "M140";

            [Test]
            public void It_should_not_have_S_parameter() => Subject.S.Should().BeNull();

            [Test]
            public void It_should_have_correct_command_number()
                => Subject.CommandNumber.Should().Be(140);
        }

        public class When_parsing_M140_with_large_decimal : SetBedTempCommand_Tests
        {
            public When_parsing_M140_with_large_decimal() => Input = "M140 S80.75";

            [Test]
            public void It_should_parse_large_decimal_S_parameter() => Subject.S.Should().Be(80.75m);

            [Test]
            public void It_should_generate_correct_human_readable_string()
                => Subject.ToHumanReadableString().Should().Be("Set Bed to 80.75°C");
        }

        public class When_parsing_M140_with_medium_temp : SetBedTempCommand_Tests
        {
            public When_parsing_M140_with_medium_temp() => Input = "M140 S70";

            [Test]
            public void It_should_parse_medium_temperature() => Subject.S.Should().Be(70);

            [Test]
            public void It_should_generate_correct_human_readable_string()
                => Subject.ToHumanReadableString().Should().Be("Set Bed to 70°C");
        }

        public class When_parsing_M140_with_low_temp : SetBedTempCommand_Tests
        {
            public When_parsing_M140_with_low_temp() => Input = "M140 S30";

            [Test]
            public void It_should_parse_low_temperature() => Subject.S.Should().Be(30);

            [Test]
            public void It_should_generate_correct_human_readable_string()
                => Subject.ToHumanReadableString().Should().Be("Set Bed to 30°C");
        }
    }

    // ==================== SetBedTempAndWaitCommand (M190) Tests ====================
    public class SetBedTempAndWaitCommand_Tests
    {
        protected string Input = string.Empty;
        protected Lazy<SetBedTempAndWaitCommand> _sut;
        protected SetBedTempAndWaitCommand Subject => _sut.Value;

        public SetBedTempAndWaitCommand_Tests()
            => _sut = new(() => new(new(Input)));

        public class When_parsing_M190_with_temp : SetBedTempAndWaitCommand_Tests
        {
            public When_parsing_M190_with_temp() => Input = "M190 S65";

            [Test]
            public void It_should_parse_S_parameter() => Subject.S.Should().Be(65);

            [Test]
            public void It_should_generate_correct_human_readable_string()
                => Subject.ToHumanReadableString().Should().Be("Set Bed to 65°C and Wait");

            [Test]
            public void It_should_preserve_original_statement()
                => Subject.OriginalStatement.Should().Be("M190 S65");

            [Test]
            public void It_should_have_correct_command_number()
                => Subject.CommandNumber.Should().Be(190);
        }

        public class When_parsing_M190_compact : SetBedTempAndWaitCommand_Tests
        {
            public When_parsing_M190_compact() => Input = "M190S70";

            [Test]
            public void It_should_parse_S_parameter() => Subject.S.Should().Be(70);

            [Test]
            public void It_should_generate_correct_human_readable_string()
                => Subject.ToHumanReadableString().Should().Be("Set Bed to 70°C and Wait");
        }

        public class When_parsing_M190_with_decimal_temp : SetBedTempAndWaitCommand_Tests
        {
            public When_parsing_M190_with_decimal_temp() => Input = "M190 S62.5";

            [Test]
            public void It_should_parse_decimal_S_parameter() => Subject.S.Should().Be(62.5m);

            [Test]
            public void It_should_generate_correct_human_readable_string()
                => Subject.ToHumanReadableString().Should().Be("Set Bed to 62.5°C and Wait");
        }

        public class When_parsing_M190_with_zero_temp : SetBedTempAndWaitCommand_Tests
        {
            public When_parsing_M190_with_zero_temp() => Input = "M190 S0";

            [Test]
            public void It_should_parse_S_parameter_as_zero() => Subject.S.Should().Be(0);

            [Test]
            public void It_should_generate_correct_human_readable_string()
                => Subject.ToHumanReadableString().Should().Be("Set Bed to 0°C and Wait");
        }

        public class When_parsing_M190_with_high_temp : SetBedTempAndWaitCommand_Tests
        {
            public When_parsing_M190_with_high_temp() => Input = "M190 S110";

            [Test]
            public void It_should_parse_high_S_parameter() => Subject.S.Should().Be(110);

            [Test]
            public void It_should_generate_correct_human_readable_string()
                => Subject.ToHumanReadableString().Should().Be("Set Bed to 110°C and Wait");
        }

        public class When_parsing_M190_with_trailing_comment : SetBedTempAndWaitCommand_Tests
        {
            public When_parsing_M190_with_trailing_comment() => Input = "M190 S65 ; Wait for bed";

            [Test]
            public void It_should_parse_S_parameter() => Subject.S.Should().Be(65);

            [Test]
            public void It_should_preserve_original_with_comment()
                => Subject.OriginalStatement.Should().Be("M190 S65 ; Wait for bed");
        }

        public class When_parsing_M190_without_S_parameter : SetBedTempAndWaitCommand_Tests
        {
            public When_parsing_M190_without_S_parameter() => Input = "M190";

            [Test]
            public void It_should_not_have_S_parameter() => Subject.S.Should().BeNull();

            [Test]
            public void It_should_have_correct_command_number()
                => Subject.CommandNumber.Should().Be(190);
        }

        public class When_parsing_M190_with_large_decimal : SetBedTempAndWaitCommand_Tests
        {
            public When_parsing_M190_with_large_decimal() => Input = "M190 S85.75";

            [Test]
            public void It_should_parse_large_decimal_S_parameter() => Subject.S.Should().Be(85.75m);

            [Test]
            public void It_should_generate_correct_human_readable_string()
                => Subject.ToHumanReadableString().Should().Be("Set Bed to 85.75°C and Wait");
        }

        public class When_parsing_M190_with_medium_temp : SetBedTempAndWaitCommand_Tests
        {
            public When_parsing_M190_with_medium_temp() => Input = "M190 S75";

            [Test]
            public void It_should_parse_medium_temperature() => Subject.S.Should().Be(75);

            [Test]
            public void It_should_generate_correct_human_readable_string()
                => Subject.ToHumanReadableString().Should().Be("Set Bed to 75°C and Wait");
        }

        public class When_parsing_M190_with_low_temp : SetBedTempAndWaitCommand_Tests
        {
            public When_parsing_M190_with_low_temp() => Input = "M190 S40";

            [Test]
            public void It_should_parse_low_temperature() => Subject.S.Should().Be(40);

            [Test]
            public void It_should_generate_correct_human_readable_string()
                => Subject.ToHumanReadableString().Should().Be("Set Bed to 40°C and Wait");
        }

        public class When_parsing_M190_with_spaces : SetBedTempAndWaitCommand_Tests
        {
            public When_parsing_M190_with_spaces() => Input = "M190  S60  ";

            [Test]
            public void It_should_parse_S_parameter_ignoring_spaces() => Subject.S.Should().Be(60);

            [Test]
            public void It_should_generate_correct_human_readable_string()
                => Subject.ToHumanReadableString().Should().Be("Set Bed to 60°C and Wait");
        }
    }

    // ==================== ReportTemperaturesCommand (M105) Tests ====================
    public class ReportTemperaturesCommand_Tests
    {
        protected string Input = string.Empty;
        protected Lazy<ReportTemperaturesCommand> _sut;
        protected ReportTemperaturesCommand Subject => _sut.Value;

        public ReportTemperaturesCommand_Tests()
            => _sut = new(() => new(new(Input)));

        public class When_parsing_M105 : ReportTemperaturesCommand_Tests
        {
            public When_parsing_M105() => Input = "M105";

            [Test]
            public void It_should_parse_successfully()
                => Subject.Should().NotBeNull();

            [Test]
            public void It_should_have_correct_original_statement()
                => Subject.OriginalStatement.Should().Be("M105");

            [Test]
            public void It_should_generate_correct_human_readable_string()
                => Subject.ToHumanReadableString().Should().Be("Report Temperatures");
        }

        public class When_parsing_M105_with_spaces : ReportTemperaturesCommand_Tests
        {
            public When_parsing_M105_with_spaces() => Input = "M105  ";

            [Test]
            public void It_should_parse_successfully()
                => Subject.Should().NotBeNull();

            [Test]
            public void It_should_have_correct_original_statement()
                => Subject.OriginalStatement.Should().Be("M105  ");
        }

        public class When_parsing_M105_with_comment : ReportTemperaturesCommand_Tests
        {
            public When_parsing_M105_with_comment() => Input = "M105 ; Check temps";

            [Test]
            public void It_should_parse_successfully()
                => Subject.Should().NotBeNull();

            [Test]
            public void It_should_have_correct_original_statement()
                => Subject.OriginalStatement.Should().Be("M105 ; Check temps");
        }
    }
}
