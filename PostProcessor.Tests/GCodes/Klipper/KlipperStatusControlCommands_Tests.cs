using System;
using FluentAssertions;
using NUnit.Framework;
using PostProcessor.Core.GCodes.Klipper;

namespace PostProcessor.Tests.GCodes.Klipper;

[TestFixture]
public class KlipperStatusControlCommands_Tests
{
    #region QueryEndstopsCommand Tests

    public class QueryEndstopsCommand_Tests
    {
        protected string Input = string.Empty;
        protected Lazy<QueryEndstopsCommand> _sut;
        protected QueryEndstopsCommand Subject => _sut.Value;

        public QueryEndstopsCommand_Tests()
            => _sut = new(() => new(new(Input)));

        public class When_parsing_QUERY_ENDSTOPS : QueryEndstopsCommand_Tests
        {
            public When_parsing_QUERY_ENDSTOPS() => Input = "QUERY_ENDSTOPS";

            [Test]
            public void It_should_parse_successfully()
                => Subject.Should().NotBeNull();

            [Test]
            public void It_should_have_correct_command_name()
                => Subject.CommandName.Should().Be("QUERY_ENDSTOPS");

            [Test]
            public void It_should_have_no_parameters()
                => Subject.Parameters.Should().BeEmpty();

            [Test]
            public void It_should_have_correct_original_statement()
                => Subject.OriginalStatement.Should().Be("QUERY_ENDSTOPS");

            [Test]
            public void It_should_generate_correct_human_readable_string()
                => Subject.ToHumanReadableString().Should().Be("Query Endstop Status (Klipper)");
        }

        public class When_parsing_QUERY_ENDSTOPS_with_spaces : QueryEndstopsCommand_Tests
        {
            public When_parsing_QUERY_ENDSTOPS_with_spaces() => Input = "QUERY_ENDSTOPS  ";

            [Test]
            public void It_should_parse_successfully()
                => Subject.Should().NotBeNull();

            [Test]
            public void It_should_have_correct_command_name()
                => Subject.CommandName.Should().Be("QUERY_ENDSTOPS");

            [Test]
            public void It_should_have_no_parameters()
                => Subject.Parameters.Should().BeEmpty();

            [Test]
            public void It_should_preserve_original_statement()
                => Subject.OriginalStatement.Should().Be("QUERY_ENDSTOPS  ");
        }

        public class When_parsing_QUERY_ENDSTOPS_with_comment : QueryEndstopsCommand_Tests
        {
            public When_parsing_QUERY_ENDSTOPS_with_comment() => Input = "QUERY_ENDSTOPS ; check endstop status";

            [Test]
            public void It_should_parse_successfully()
                => Subject.Should().NotBeNull();

            [Test]
            public void It_should_have_correct_command_name()
                => Subject.CommandName.Should().Be("QUERY_ENDSTOPS");

            [Test]
            public void It_should_preserve_original_statement_with_comment()
                => Subject.OriginalStatement.Should().Be("QUERY_ENDSTOPS ; check endstop status");

            [Test]
            public void It_should_generate_correct_human_readable_string()
                => Subject.ToHumanReadableString().Should().Be("Query Endstop Status (Klipper)");
        }
    }

    #endregion

    #region GetPositionKlipperCommand Tests

    public class GetPositionKlipperCommand_Tests
    {
        protected string Input = string.Empty;
        protected Lazy<GetPositionKlipperCommand> _sut;
        protected GetPositionKlipperCommand Subject => _sut.Value;

        public GetPositionKlipperCommand_Tests()
            => _sut = new(() => new(new(Input)));

        public class When_parsing_GET_POSITION : GetPositionKlipperCommand_Tests
        {
            public When_parsing_GET_POSITION() => Input = "GET_POSITION";

            [Test]
            public void It_should_parse_successfully()
                => Subject.Should().NotBeNull();

            [Test]
            public void It_should_have_correct_command_name()
                => Subject.CommandName.Should().Be("GET_POSITION");

            [Test]
            public void It_should_have_no_parameters()
                => Subject.Parameters.Should().BeEmpty();

            [Test]
            public void It_should_have_correct_original_statement()
                => Subject.OriginalStatement.Should().Be("GET_POSITION");

            [Test]
            public void It_should_generate_correct_human_readable_string()
                => Subject.ToHumanReadableString().Should().Be("Get Position (Klipper)");
        }

        public class When_parsing_GET_POSITION_with_spaces : GetPositionKlipperCommand_Tests
        {
            public When_parsing_GET_POSITION_with_spaces() => Input = "GET_POSITION  ";

            [Test]
            public void It_should_parse_successfully()
                => Subject.Should().NotBeNull();

            [Test]
            public void It_should_have_correct_command_name()
                => Subject.CommandName.Should().Be("GET_POSITION");

            [Test]
            public void It_should_have_no_parameters()
                => Subject.Parameters.Should().BeEmpty();

            [Test]
            public void It_should_preserve_original_statement()
                => Subject.OriginalStatement.Should().Be("GET_POSITION  ");
        }

        public class When_parsing_GET_POSITION_with_comment : GetPositionKlipperCommand_Tests
        {
            public When_parsing_GET_POSITION_with_comment() => Input = "GET_POSITION ; get current position";

            [Test]
            public void It_should_parse_successfully()
                => Subject.Should().NotBeNull();

            [Test]
            public void It_should_have_correct_command_name()
                => Subject.CommandName.Should().Be("GET_POSITION");

            [Test]
            public void It_should_preserve_original_statement_with_comment()
                => Subject.OriginalStatement.Should().Be("GET_POSITION ; get current position");

            [Test]
            public void It_should_generate_correct_human_readable_string()
                => Subject.ToHumanReadableString().Should().Be("Get Position (Klipper)");
        }
    }

    #endregion

    #region SaveConfigCommand Tests

    public class SaveConfigCommand_Tests
    {
        protected string Input = string.Empty;
        protected Lazy<SaveConfigCommand> _sut;
        protected SaveConfigCommand Subject => _sut.Value;

        public SaveConfigCommand_Tests()
            => _sut = new(() => new(new(Input)));

        public class When_parsing_SAVE_CONFIG : SaveConfigCommand_Tests
        {
            public When_parsing_SAVE_CONFIG() => Input = "SAVE_CONFIG";

            [Test]
            public void It_should_parse_successfully()
                => Subject.Should().NotBeNull();

            [Test]
            public void It_should_have_correct_command_name()
                => Subject.CommandName.Should().Be("SAVE_CONFIG");

            [Test]
            public void It_should_have_no_parameters()
                => Subject.Parameters.Should().BeEmpty();

            [Test]
            public void It_should_have_correct_original_statement()
                => Subject.OriginalStatement.Should().Be("SAVE_CONFIG");

            [Test]
            public void It_should_generate_correct_human_readable_string()
                => Subject.ToHumanReadableString().Should().Be("Save Configuration (Klipper)");
        }

        public class When_parsing_SAVE_CONFIG_with_spaces : SaveConfigCommand_Tests
        {
            public When_parsing_SAVE_CONFIG_with_spaces() => Input = "SAVE_CONFIG  ";

            [Test]
            public void It_should_parse_successfully()
                => Subject.Should().NotBeNull();

            [Test]
            public void It_should_have_correct_command_name()
                => Subject.CommandName.Should().Be("SAVE_CONFIG");

            [Test]
            public void It_should_have_no_parameters()
                => Subject.Parameters.Should().BeEmpty();

            [Test]
            public void It_should_preserve_original_statement()
                => Subject.OriginalStatement.Should().Be("SAVE_CONFIG  ");
        }

        public class When_parsing_SAVE_CONFIG_with_comment : SaveConfigCommand_Tests
        {
            public When_parsing_SAVE_CONFIG_with_comment() => Input = "SAVE_CONFIG ; persist configuration";

            [Test]
            public void It_should_parse_successfully()
                => Subject.Should().NotBeNull();

            [Test]
            public void It_should_have_correct_command_name()
                => Subject.CommandName.Should().Be("SAVE_CONFIG");

            [Test]
            public void It_should_preserve_original_statement_with_comment()
                => Subject.OriginalStatement.Should().Be("SAVE_CONFIG ; persist configuration");

            [Test]
            public void It_should_generate_correct_human_readable_string()
                => Subject.ToHumanReadableString().Should().Be("Save Configuration (Klipper)");
        }
    }

    #endregion

    #region ActivateExtruderCommand Tests

    public class ActivateExtruderCommand_Tests
    {
        protected string Input = string.Empty;
        protected Lazy<ActivateExtruderCommand> _sut;
        protected ActivateExtruderCommand Subject => _sut.Value;

        public ActivateExtruderCommand_Tests()
            => _sut = new(() => new(new(Input)));

        public class When_parsing_ACTIVATE_EXTRUDER_with_default_extruder : ActivateExtruderCommand_Tests
        {
            public When_parsing_ACTIVATE_EXTRUDER_with_default_extruder() => Input = "ACTIVATE_EXTRUDER EXTRUDER=extruder";

            [Test]
            public void It_should_parse_successfully()
                => Subject.Should().NotBeNull();

            [Test]
            public void It_should_have_correct_command_name()
                => Subject.CommandName.Should().Be("ACTIVATE_EXTRUDER");

            [Test]
            public void It_should_have_one_parameter()
                => Subject.Parameters.Should().HaveCount(1);

            [Test]
            public void It_should_parse_extruder_parameter()
                => Subject.Extruder.Should().Be("extruder");

            [Test]
            public void It_should_have_correct_original_statement()
                => Subject.OriginalStatement.Should().Be("ACTIVATE_EXTRUDER EXTRUDER=extruder");

            [Test]
            public void It_should_generate_correct_human_readable_string()
                => Subject.ToHumanReadableString().Should().Be("Activate extruder (Klipper)");
        }

        public class When_parsing_ACTIVATE_EXTRUDER_with_extruder1 : ActivateExtruderCommand_Tests
        {
            public When_parsing_ACTIVATE_EXTRUDER_with_extruder1() => Input = "ACTIVATE_EXTRUDER EXTRUDER=extruder1";

            [Test]
            public void It_should_parse_successfully()
                => Subject.Should().NotBeNull();

            [Test]
            public void It_should_parse_extruder_parameter()
                => Subject.Extruder.Should().Be("extruder1");

            [Test]
            public void It_should_generate_correct_human_readable_string()
                => Subject.ToHumanReadableString().Should().Be("Activate extruder1 (Klipper)");
        }

        public class When_parsing_ACTIVATE_EXTRUDER_with_extruder2 : ActivateExtruderCommand_Tests
        {
            public When_parsing_ACTIVATE_EXTRUDER_with_extruder2() => Input = "ACTIVATE_EXTRUDER EXTRUDER=extruder2";

            [Test]
            public void It_should_parse_extruder_parameter()
                => Subject.Extruder.Should().Be("extruder2");

            [Test]
            public void It_should_generate_correct_human_readable_string()
                => Subject.ToHumanReadableString().Should().Be("Activate extruder2 (Klipper)");
        }

        public class When_parsing_ACTIVATE_EXTRUDER_with_custom_name : ActivateExtruderCommand_Tests
        {
            public When_parsing_ACTIVATE_EXTRUDER_with_custom_name() => Input = "ACTIVATE_EXTRUDER EXTRUDER=hotend_primary";

            [Test]
            public void It_should_parse_extruder_parameter()
                => Subject.Extruder.Should().Be("hotend_primary");

            [Test]
            public void It_should_generate_correct_human_readable_string()
                => Subject.ToHumanReadableString().Should().Be("Activate hotend_primary (Klipper)");
        }

        public class When_parsing_ACTIVATE_EXTRUDER_with_spaces : ActivateExtruderCommand_Tests
        {
            public When_parsing_ACTIVATE_EXTRUDER_with_spaces() => Input = "ACTIVATE_EXTRUDER  EXTRUDER=extruder1  ";

            [Test]
            public void It_should_parse_successfully()
                => Subject.Should().NotBeNull();

            [Test]
            public void It_should_parse_extruder_parameter()
                => Subject.Extruder.Should().Be("extruder1");

            [Test]
            public void It_should_preserve_original_statement()
                => Subject.OriginalStatement.Should().Be("ACTIVATE_EXTRUDER  EXTRUDER=extruder1  ");
        }

        public class When_parsing_ACTIVATE_EXTRUDER_with_comment : ActivateExtruderCommand_Tests
        {
            public When_parsing_ACTIVATE_EXTRUDER_with_comment() => Input = "ACTIVATE_EXTRUDER EXTRUDER=extruder1 ; switch to extruder 1";

            [Test]
            public void It_should_parse_successfully()
                => Subject.Should().NotBeNull();

            [Test]
            public void It_should_parse_extruder_parameter()
                => Subject.Extruder.Should().Be("extruder1");

            [Test]
            public void It_should_preserve_original_statement_with_comment()
                => Subject.OriginalStatement.Should().Be("ACTIVATE_EXTRUDER EXTRUDER=extruder1 ; switch to extruder 1");

            [Test]
            public void It_should_generate_correct_human_readable_string()
                => Subject.ToHumanReadableString().Should().Be("Activate extruder1 (Klipper)");
        }

        public class When_parsing_ACTIVATE_EXTRUDER_with_lowercase_parameter_key : ActivateExtruderCommand_Tests
        {
            public When_parsing_ACTIVATE_EXTRUDER_with_lowercase_parameter_key() => Input = "ACTIVATE_EXTRUDER extruder=extruder1";

            [Test]
            public void It_should_parse_successfully()
                => Subject.Should().NotBeNull();

            [Test]
            public void It_should_parse_extruder_parameter_case_insensitively()
                => Subject.Extruder.Should().Be("extruder1");

            [Test]
            public void It_should_generate_correct_human_readable_string()
                => Subject.ToHumanReadableString().Should().Be("Activate extruder1 (Klipper)");
        }

        public class When_parsing_ACTIVATE_EXTRUDER_without_parameter : ActivateExtruderCommand_Tests
        {
            public When_parsing_ACTIVATE_EXTRUDER_without_parameter() => Input = "ACTIVATE_EXTRUDER";

            [Test]
            public void It_should_parse_successfully()
                => Subject.Should().NotBeNull();

            [Test]
            public void It_should_have_no_parameters()
                => Subject.Parameters.Should().BeEmpty();

            [Test]
            public void It_should_have_null_extruder_property()
                => Subject.Extruder.Should().BeNull();

            [Test]
            public void It_should_generate_human_readable_string_with_null()
                => Subject.ToHumanReadableString().Should().Be("Activate  (Klipper)");
        }

        public class When_parsing_ACTIVATE_EXTRUDER_with_wrong_parameter : ActivateExtruderCommand_Tests
        {
            public When_parsing_ACTIVATE_EXTRUDER_with_wrong_parameter() => Input = "ACTIVATE_EXTRUDER TOOL=2";

            [Test]
            public void It_should_parse_successfully()
                => Subject.Should().NotBeNull();

            [Test]
            public void It_should_have_one_parameter()
                => Subject.Parameters.Should().HaveCount(1);

            [Test]
            public void It_should_not_find_EXTRUDER_parameter()
                => Subject.Extruder.Should().BeNull();

            [Test]
            public void It_should_have_TOOL_parameter_instead()
                => Subject.Parameters.Should().ContainKey("TOOL");

            [Test]
            public void It_should_generate_human_readable_string_with_null()
                => Subject.ToHumanReadableString().Should().Be("Activate  (Klipper)");
        }
    }

    #endregion
}
