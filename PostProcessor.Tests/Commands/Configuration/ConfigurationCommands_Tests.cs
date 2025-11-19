using System;
using FluentAssertions;
using NUnit.Framework;
using PostProcessor.Core.GCodes;
using PostProcessor.Core.GCodes.Core;
using PostProcessor.Core.GCodes.Configuration;
using PostProcessor.Core.GCodes.Configuration.Motion;
using PostProcessor.Core.GCodes.Configuration.Firmwares.Marlin;

namespace PostProcessor.Tests.Commands.Configuration;

[TestFixture]
public class ConfigurationCommands_Tests
{
    // ==================== SetAbsoluteMotionCommand (G90) Tests ====================
    public class SetAbsoluteMotionCommand_Tests
    {
        protected Lazy<SetAbsoluteMotionCommand> _sut;
        protected SetAbsoluteMotionCommand Subject => _sut.Value;

        public SetAbsoluteMotionCommand_Tests()
            => _sut = new(() => new(new StandardCommandGCode("G90")));

        public class When_parsing_G90 : SetAbsoluteMotionCommand_Tests
        {
            [Test]
            public void It_should_create_command()
                => Subject.Should().NotBeNull();

            [Test]
            public void It_should_have_correct_command_number()
                => Subject.CommandNumber.Should().Be(90);

            [Test]
            public void It_should_preserve_original_statement()
                => Subject.OriginalStatement.Should().Be("G90");
        }

        public class When_parsing_G90_with_spaces : SetAbsoluteMotionCommand_Tests
        {
            public When_parsing_G90_with_spaces()
                => _sut = new(() => new(new StandardCommandGCode("G90  ")));

            [Test]
            public void It_should_create_command()
                => Subject.Should().NotBeNull();

            [Test]
            public void It_should_have_correct_command_number()
                => Subject.CommandNumber.Should().Be(90);

            [Test]
            public void It_should_preserve_original_statement_with_spaces()
                => Subject.OriginalStatement.Should().Be("G90  ");
        }

        public class When_parsing_G90_with_comment : SetAbsoluteMotionCommand_Tests
        {
            public When_parsing_G90_with_comment()
                => _sut = new(() => new(new StandardCommandGCode("G90 ; Absolute positioning")));

            [Test]
            public void It_should_create_command()
                => Subject.Should().NotBeNull();

            [Test]
            public void It_should_have_correct_command_number()
                => Subject.CommandNumber.Should().Be(90);

            [Test]
            public void It_should_preserve_original_statement_with_comment()
                => Subject.OriginalStatement.Should().Be("G90 ; Absolute positioning");
        }
    }

    // ==================== SetRelativeMotionCommand (G91) Tests ====================
    public class SetRelativeMotionCommand_Tests
    {
        protected Lazy<SetRelativeMotionCommand> _sut;
        protected SetRelativeMotionCommand Subject => _sut.Value;

        public SetRelativeMotionCommand_Tests()
            => _sut = new(() => new(new StandardCommandGCode("G91")));

        public class When_parsing_G91 : SetRelativeMotionCommand_Tests
        {
            [Test]
            public void It_should_create_command()
                => Subject.Should().NotBeNull();

            [Test]
            public void It_should_have_correct_command_number()
                => Subject.CommandNumber.Should().Be(91);

            [Test]
            public void It_should_preserve_original_statement()
                => Subject.OriginalStatement.Should().Be("G91");
        }

        public class When_parsing_G91_with_spaces : SetRelativeMotionCommand_Tests
        {
            public When_parsing_G91_with_spaces()
                => _sut = new(() => new(new StandardCommandGCode("G91  ")));

            [Test]
            public void It_should_create_command()
                => Subject.Should().NotBeNull();

            [Test]
            public void It_should_have_correct_command_number()
                => Subject.CommandNumber.Should().Be(91);

            [Test]
            public void It_should_preserve_original_statement_with_spaces()
                => Subject.OriginalStatement.Should().Be("G91  ");
        }

        public class When_parsing_G91_with_comment : SetRelativeMotionCommand_Tests
        {
            public When_parsing_G91_with_comment()
                => _sut = new(() => new(new StandardCommandGCode("G91 ; Relative positioning")));

            [Test]
            public void It_should_create_command()
                => Subject.Should().NotBeNull();

            [Test]
            public void It_should_have_correct_command_number()
                => Subject.CommandNumber.Should().Be(91);

            [Test]
            public void It_should_preserve_original_statement_with_comment()
                => Subject.OriginalStatement.Should().Be("G91 ; Relative positioning");
        }
    }

    // ==================== SetAbsoluteExtruderCommand (M82) Tests ====================
    public class SetAbsoluteExtruderCommand_Tests
    {
        protected Lazy<SetAbsoluteExtruderCommand> _sut;
        protected SetAbsoluteExtruderCommand Subject => _sut.Value;

        public SetAbsoluteExtruderCommand_Tests()
            => _sut = new(() => new(new ExtendedCommandGCode("M82")));

        public class When_parsing_M82 : SetAbsoluteExtruderCommand_Tests
        {
            [Test]
            public void It_should_create_command()
                => Subject.Should().NotBeNull();

            [Test]
            public void It_should_have_correct_command_number()
                => Subject.CommandNumber.Should().Be(82);

            [Test]
            public void It_should_preserve_original_statement()
                => Subject.OriginalStatement.Should().Be("M82");
        }

        public class When_parsing_M82_with_spaces : SetAbsoluteExtruderCommand_Tests
        {
            public When_parsing_M82_with_spaces()
                => _sut = new(() => new(new ExtendedCommandGCode("M82  ")));

            [Test]
            public void It_should_create_command()
                => Subject.Should().NotBeNull();

            [Test]
            public void It_should_have_correct_command_number()
                => Subject.CommandNumber.Should().Be(82);

            [Test]
            public void It_should_preserve_original_statement_with_spaces()
                => Subject.OriginalStatement.Should().Be("M82  ");
        }

        public class When_parsing_M82_with_comment : SetAbsoluteExtruderCommand_Tests
        {
            public When_parsing_M82_with_comment()
                => _sut = new(() => new(new ExtendedCommandGCode("M82 ; Absolute extrusion")));

            [Test]
            public void It_should_create_command()
                => Subject.Should().NotBeNull();

            [Test]
            public void It_should_have_correct_command_number()
                => Subject.CommandNumber.Should().Be(82);

            [Test]
            public void It_should_preserve_original_statement_with_comment()
                => Subject.OriginalStatement.Should().Be("M82 ; Absolute extrusion");
        }
    }

    // ==================== SetRelativeExtruderCommand (M83) Tests ====================
    public class SetRelativeExtruderCommand_Tests
    {
        protected Lazy<SetRelativeExtruderCommand> _sut;
        protected SetRelativeExtruderCommand Subject => _sut.Value;

        public SetRelativeExtruderCommand_Tests()
            => _sut = new(() => new(new ExtendedCommandGCode("M83")));

        public class When_parsing_M83 : SetRelativeExtruderCommand_Tests
        {
            [Test]
            public void It_should_create_command()
                => Subject.Should().NotBeNull();

            [Test]
            public void It_should_have_correct_command_number()
                => Subject.CommandNumber.Should().Be(83);

            [Test]
            public void It_should_preserve_original_statement()
                => Subject.OriginalStatement.Should().Be("M83");
        }

        public class When_parsing_M83_with_spaces : SetRelativeExtruderCommand_Tests
        {
            public When_parsing_M83_with_spaces()
                => _sut = new(() => new(new ExtendedCommandGCode("M83  ")));

            [Test]
            public void It_should_create_command()
                => Subject.Should().NotBeNull();

            [Test]
            public void It_should_have_correct_command_number()
                => Subject.CommandNumber.Should().Be(83);

            [Test]
            public void It_should_preserve_original_statement_with_spaces()
                => Subject.OriginalStatement.Should().Be("M83  ");
        }

        public class When_parsing_M83_with_comment : SetRelativeExtruderCommand_Tests
        {
            public When_parsing_M83_with_comment()
                => _sut = new(() => new(new ExtendedCommandGCode("M83 ; Relative extrusion")));

            [Test]
            public void It_should_create_command()
                => Subject.Should().NotBeNull();

            [Test]
            public void It_should_have_correct_command_number()
                => Subject.CommandNumber.Should().Be(83);

            [Test]
            public void It_should_preserve_original_statement_with_comment()
                => Subject.OriginalStatement.Should().Be("M83 ; Relative extrusion");
        }
    }

    // ==================== SetInchUnitsCommand (G20) Tests ====================
    public class SetInchUnitsCommand_Tests
    {
        protected Lazy<SetInchUnitsCommand> _sut;
        protected SetInchUnitsCommand Subject => _sut.Value;

        public SetInchUnitsCommand_Tests()
            => _sut = new(() => new(new StandardCommandGCode("G20")));

        public class When_parsing_G20 : SetInchUnitsCommand_Tests
        {
            [Test]
            public void It_should_create_command()
                => Subject.Should().NotBeNull();

            [Test]
            public void It_should_have_correct_command_number()
                => Subject.CommandNumber.Should().Be(20);

            [Test]
            public void It_should_preserve_original_statement()
                => Subject.OriginalStatement.Should().Be("G20");
        }

        public class When_parsing_G20_with_spaces : SetInchUnitsCommand_Tests
        {
            public When_parsing_G20_with_spaces()
                => _sut = new(() => new(new StandardCommandGCode("G20  ")));

            [Test]
            public void It_should_create_command()
                => Subject.Should().NotBeNull();

            [Test]
            public void It_should_have_correct_command_number()
                => Subject.CommandNumber.Should().Be(20);

            [Test]
            public void It_should_preserve_original_statement_with_spaces()
                => Subject.OriginalStatement.Should().Be("G20  ");
        }

        public class When_parsing_G20_with_comment : SetInchUnitsCommand_Tests
        {
            public When_parsing_G20_with_comment()
                => _sut = new(() => new(new StandardCommandGCode("G20 ; Use inches")));

            [Test]
            public void It_should_create_command()
                => Subject.Should().NotBeNull();

            [Test]
            public void It_should_have_correct_command_number()
                => Subject.CommandNumber.Should().Be(20);

            [Test]
            public void It_should_preserve_original_statement_with_comment()
                => Subject.OriginalStatement.Should().Be("G20 ; Use inches");
        }
    }

    // ==================== SetMillimeterUnitsCommand (G21) Tests ====================
    public class SetMillimeterUnitsCommand_Tests
    {
        protected Lazy<SetMillimeterUnitsCommand> _sut;
        protected SetMillimeterUnitsCommand Subject => _sut.Value;

        public SetMillimeterUnitsCommand_Tests()
            => _sut = new(() => new(new StandardCommandGCode("G21")));

        public class When_parsing_G21 : SetMillimeterUnitsCommand_Tests
        {
            [Test]
            public void It_should_create_command()
                => Subject.Should().NotBeNull();

            [Test]
            public void It_should_have_correct_command_number()
                => Subject.CommandNumber.Should().Be(21);

            [Test]
            public void It_should_preserve_original_statement()
                => Subject.OriginalStatement.Should().Be("G21");
        }

        public class When_parsing_G21_with_spaces : SetMillimeterUnitsCommand_Tests
        {
            public When_parsing_G21_with_spaces()
                => _sut = new(() => new(new StandardCommandGCode("G21  ")));

            [Test]
            public void It_should_create_command()
                => Subject.Should().NotBeNull();

            [Test]
            public void It_should_have_correct_command_number()
                => Subject.CommandNumber.Should().Be(21);

            [Test]
            public void It_should_preserve_original_statement_with_spaces()
                => Subject.OriginalStatement.Should().Be("G21  ");
        }

        public class When_parsing_G21_with_comment : SetMillimeterUnitsCommand_Tests
        {
            public When_parsing_G21_with_comment()
                => _sut = new(() => new(new StandardCommandGCode("G21 ; Use millimeters")));

            [Test]
            public void It_should_create_command()
                => Subject.Should().NotBeNull();

            [Test]
            public void It_should_have_correct_command_number()
                => Subject.CommandNumber.Should().Be(21);

            [Test]
            public void It_should_preserve_original_statement_with_comment()
                => Subject.OriginalStatement.Should().Be("G21 ; Use millimeters");
        }
    }

    // ==================== SetMarlinFirmwareCommand Tests ====================
    public class SetMarlinFirmwareCommand_Tests
    {
        protected Lazy<SetMarlinFirmwareCommand> _sut;
        protected SetMarlinFirmwareCommand Subject => _sut.Value;

        public SetMarlinFirmwareCommand_Tests()
            => _sut = new(() => new());

        public class When_creating_SetMarlinFirmwareCommand : SetMarlinFirmwareCommand_Tests
        {
            [Test]
            public void It_should_create_command()
                => Subject.Should().NotBeNull();

            [Test]
            public void It_should_be_instance_of_SetFirmwareCommandBase()
                => Subject.Should().BeAssignableTo<SetFirmwareCommandBase>();

            [Test]
            public void It_should_have_empty_original_statement()
                => Subject.OriginalStatement.Should().Be(string.Empty);
        }

        public class When_checking_SetMarlinFirmwareCommand_as_firmware_base : SetMarlinFirmwareCommand_Tests
        {
            [Test]
            public void It_should_be_instance_of_GenericGCodeStatement()
                => Subject.Should().BeAssignableTo<GenericGCodeStatement>();

            [Test]
            public void It_should_preserve_generic_gcode_statement_behavior()
                => Subject.OriginalStatement.Should().BeEmpty();
        }
    }

    // ==================== SetFirmwareCommandBase Tests ====================
    public class SetFirmwareCommandBase_Tests
    {
        protected Lazy<SetMarlinFirmwareCommand> _sut;
        protected SetFirmwareCommandBase Subject => _sut.Value;

        public SetFirmwareCommandBase_Tests()
            => _sut = new(() => new SetMarlinFirmwareCommand());

        public class When_testing_SetFirmwareCommandBase_via_SetMarlinFirmwareCommand : SetFirmwareCommandBase_Tests
        {
            [Test]
            public void It_should_create_firmware_command_instance()
                => Subject.Should().NotBeNull();

            [Test]
            public void It_should_be_instance_of_GenericGCodeStatement()
                => Subject.Should().BeAssignableTo<GenericGCodeStatement>();

            [Test]
            public void It_should_have_empty_original_statement()
                => Subject.OriginalStatement.Should().Be(string.Empty);
        }

        public class When_checking_firmware_base_inheritance : SetFirmwareCommandBase_Tests
        {
            [Test]
            public void It_should_inherit_from_GenericGCodeStatement()
                => typeof(SetFirmwareCommandBase).Should().BeDerivedFrom<GenericGCodeStatement>();

            [Test]
            public void It_should_allow_derived_classes()
                => typeof(SetMarlinFirmwareCommand).Should().BeDerivedFrom<SetFirmwareCommandBase>();
        }
    }
}
