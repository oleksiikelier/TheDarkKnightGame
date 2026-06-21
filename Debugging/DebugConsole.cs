using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using TheDarkKnight.Game.Enemies;
using TheDarkKnight.GraphicalInterface;
using TheDarkKnight.Managers;
using Action = System.Action;

namespace TheDarkKnight.Debugging;

public class DebugConsole
{
    public bool IsActive { get; private set; }

    // Dictionaries to store debug codes and their associated actions
    private readonly Dictionary<string, (Delegate, string)> _debugActions = new (); // no Arguments
    private readonly Dictionary<string, (Delegate, string)> _debugActionsInt = new(); // integer Argument
    private readonly Dictionary<string, (Delegate, string, List<string>)> _debugActionsStringInt = new(); // String and Integer Argument
    
    // Current text input for debug console
    private string _currentInput = string.Empty;
    private readonly TextField _textField;

    private const string Unknown = "Unknown debug command.\nPress 'Delete' to clear or close with 'F1'";
    private const string Success = "Success.\n Press 'Delete' to clear or close with 'F1'";
    private const string Invalid = "Invalid Command.\n Press 'Delete' to clear or close with 'F1'";
    private const string WrongNumberArguments = "Wrong number of Arguments.\n Press 'Delete' to clear or close with 'F1'";
    private string _help = "No debug actions available.\\n Press 'Delete' to clear or close with 'F1'";
    
    // This is to avoid that one key press counts multiple times. You have to release the key before pressing it again.
    private Keys[] _previousKeys = [];

    /// <summary>
    /// Constructor with needed init logic.
    /// You can use this Constructor to add debug options from static classes. For non-static classes please add your
    /// debug option like it's done in the Non-Static-Class Example in the wiki.
    /// </summary>
    /// <param name="content"></param>
    public DebugConsole(ContentManager content)
    {
        GameGlobals._debugConsole = this;
        _textField = new TextField(content);
        Add("help", "Shows all debug options", () => { _currentInput = _help;});

        Add(
            "spawn",
            "spawn given number of given objects. See 'spawnhelp' command",
            DebugSpawner.SpawnObject,
            DebugSpawner.valid
        );
        Add("spawnhelp", "Shows help for the generic 'spawn' command", () => { _currentInput = DebugSpawner.help;});
        
        // The generic SpawnObject function can spawn as well. I only keep this, 
        // because the gdd specifies these options with the syntax used here
        const string descriptionEnemy = "spawn given number of enemies";
        Add("SpawnSkeleton", descriptionEnemy, GameObjectsSpawnerManager.SpawnEnemy<Skeleton>);
        Add("SpawnGoblin", descriptionEnemy, GameObjectsSpawnerManager.SpawnEnemy<Goblin>);
        Add("SpawnMushroom", descriptionEnemy, GameObjectsSpawnerManager.SpawnEnemy<Mushroom>);
        Add("SpawnFlyingEye", descriptionEnemy, GameObjectsSpawnerManager.SpawnEnemy<FlyingEye>);
        Add("SpawnBringerOfDeath", descriptionEnemy, GameObjectsSpawnerManager.SpawnEnemy<BringerOfDeath>);
        Add("SpawnMimic", descriptionEnemy, GameObjectsSpawnerManager.SpawnEnemy<Mimic>);
    }

    /// <summary>
    /// Allows you to add a new debug option to the debug console. Overload for functions with no arguments
    /// </summary>
    /// <param name="debug">Identifier of the debug option. Type this into the text field and press enter to execute the debug function</param>
    /// <param name="description">Short description for this debug option. This description is shown if "help" debug option is used</param>
    /// <param name="function">Delegate to a function that should be triggered if debug is entered into the text field</param>
    public void Add(string debug, string description, Action function)
    {
        _debugActions[debug.ToLower()] = (function, description);
        BuildHelp();
    }
    
    /// <summary>
    /// Allows you to add a new debug option to the debug console. Overload for functions with one integer argument
    /// </summary>
    /// <param name="debug">Identifier of the debug option. Type this into the text field and press enter to execute the debug function</param>
    /// <param name="description">Short description for this debug option. This description is shown if "help" debug option is used</param>
    /// <param name="function">Delegate to a function that should be triggered if debug is entered into the text field</param>
    public void Add(string debug, string description, Action<int> function)
    {
        _debugActionsInt[debug.ToLower()] = (function, description);
        BuildHelp();
    }
    
    /// <summary>
    /// Allows you to add a new debug option to the debug console. Overload for functions with a string and integer argument
    /// </summary>
    /// <param name="debug">Identifier of the debug option. Type this into the text field and press enter to execute the debug function</param>
    /// <param name="description">Short description for this debug option. This description is shown if "help" debug option is used</param>
    /// <param name="function">Delegate to a function that should be triggered if debug is entered into the text field</param>
    /// <param name="valid">strings that are valid as the second argument</param>
    public void Add(string debug, string description, Action<string, int> function, List<string> valid)
    {
        _debugActionsStringInt[debug.ToLower()] = (function, description, valid);
        BuildHelp();
    }

    /// <summary>
    /// Processes keyboard input and updates the debug console state.
    /// Only Alpha-numerical keys and the space key are supported for commands. I am case-sensitive.
    /// 'Enter' is used to trigger the execution logic
    /// 'Backspace' is used to delete the last character entered
    /// 'Delete' is used to clear the entire input
    /// </summary>
    public void Update()
    {
        KeyboardState state = Keyboard.GetState();
        Keys[] keys = state.GetPressedKeys();

        SpecialKeys(keys);
        
        foreach (Keys key in keys)
        {
            if (key >= Keys.A && key <= Keys.Z && !_previousKeys.Contains(key))
            {
                _currentInput += keys.Contains(Keys.LeftShift) || keys.Contains(Keys.RightShift)
                    ? key.ToString().ToUpper()
                    : key.ToString().ToLower();
            }
            else if (key >= Keys.D0 && key <= Keys.D9 && !_previousKeys.Contains(key))
            {
                _currentInput += key.ToString().Substring(1); // Remove the "D" prefix from the key name
            }
        }
        _previousKeys = keys;
    }
    
    /// <summary>
    /// Draws the TextField of the Debug Console
    /// </summary>
    /// <param name="spriteBatch">SpriteBatch Needed for drawing</param>
    /// <param name="screenSize">Size of the Screen for Scaling and Positioning the field correctly</param>
    public void Draw(SpriteBatch spriteBatch, Vector2 screenSize)
    {
        spriteBatch.Begin();
        _textField.Draw(spriteBatch, _currentInput, screenSize);
        spriteBatch.End();
    }

    /// <summary>
    /// Activate/Deactivate the Debug Console
    /// </summary>
    public void ToggleActive()
    {
        IsActive = !IsActive;
        _currentInput = string.Empty;
    }
    
    /// <summary>
    /// Is called to execute a debug option. Overload for no arguments
    /// </summary>
    /// <param name="debug">Identifier of the debug option. If a corresponding option exists it is executed</param>
    private void Execute(string debug)
    {
        var (option, _) = _debugActions[debug.ToLower()];
        var action = (Action)option;
        action();
        
        // Ensure that the help message is not overwritten. Only needed for this overload, because the help command has no arguments
        if (_currentInput != _help && _currentInput != DebugSpawner.help) _currentInput = Success; 
    }

    /// <summary>
    /// Is called to execute a debug option. Overload for one string argument, that can be cast to integer
    /// </summary>
    /// <param name="debug">Identifier of the debug option. If a corresponding option exists it is executed</param>
    /// /// <param name="number">Argument to the debug option. Will be converted to integer</param>
    private void Execute(string debug, string number)
    {
        var (option, _) = _debugActionsInt[debug.ToLower()];
        var action = (Action<int>)option;

        // try to convert the string number into an int
        var success = int.TryParse(number, out var n);

        // if the conversion failed, return after outputting an error message
        if (!success)
        {
            _currentInput = Invalid;
            return;
        }
        // If the conversion did not fail, execute the debug option
        action(n);
        _currentInput = Success;
    }
    
    /// <summary>
    /// Is called to execute a debug option. Overload for one string argument, that can be cast to integer
    /// </summary>
    /// <param name="debug">Identifier of the debug option. If a corresponding option exists it is executed</param>
    /// <param name="type">Argument to the debug option. Will check if the string is valid for that option</param>
    /// <param name="number">Argument to the debug option. Will be converted to integer</param>
    private void Execute(string debug, string type, string number)
    {
        var (option, _, valid) = _debugActionsStringInt[debug.ToLower()];
        var action = (Action<string, int>)option;

        // try to convert the string number into an int
        var success = int.TryParse(number, out var n);
        
        // if the conversion failed or the string argument is invalid, return after outputting an error message
        if (!success || !valid.Contains(type))
        {
            _currentInput = Invalid;
            return;
        }
        // If the conversion did not fail and the string argument is valid, execute the debug option
        action(type, n);
        _currentInput = Success; 
    }

    /// <summary>
    /// Helper method to check if any of the entered keys are keys that trigger special actions
    /// </summary>
    /// <param name="keys"> list of all entered keys</param>
    private void SpecialKeys(Keys[] keys)
    {
        if (keys.Contains(Keys.Enter) && !_previousKeys.Contains(Keys.Enter))
        {
            Validate(_currentInput);
        }
        else if (keys.Contains(Keys.Back) && _currentInput.Length > 0 && !_previousKeys.Contains(Keys.Back))
        {
            _currentInput = _currentInput.Substring(0, _currentInput.Length - 1);
        }
        else if (keys.Contains(Keys.Space) && !_previousKeys.Contains(Keys.Space))
        {
            _currentInput += " ";
        }
        else if (keys.Contains(Keys.Delete) && !_previousKeys.Contains(Keys.Delete))
        {
            _currentInput = string.Empty;
        }
    }
    
    /// <summary>
    /// Basic validation before execution of the input is attempted.
    /// Valid input has a known command and the right number of arguments.
    /// I do not check if the arguments are correct here.
    /// </summary>
    /// <param name="input">The input to validate.</param>
    private void Validate(string input)
    {
        string[] debugArgs = input.Split(' ');
        string command = debugArgs[0];
        
        // Check that the command exists and that the number of arguments are valid for this command
        if (_debugActions.ContainsKey(command.ToLower()))
        {
            if (debugArgs.Length == 1) Execute(command);
            else _currentInput = WrongNumberArguments;
        }
        else if (_debugActionsInt.ContainsKey(command.ToLower()))
        {
            if (debugArgs.Length == 2) Execute(command, debugArgs[1]);
            else _currentInput = WrongNumberArguments;
        }
        else if (_debugActionsStringInt.ContainsKey(command.ToLower()))
        {
            if (debugArgs.Length == 3) Execute(command, debugArgs[1].ToLower(), debugArgs[2].ToLower());
            else _currentInput = WrongNumberArguments;
        }
        // Ignore if the input is one of the possible outputs
        else if (input is Success or Invalid or Unknown or WrongNumberArguments || input == _help || input == DebugSpawner.help)
        {
            return;
        }
        else
        {
            // If none of the above is true, a wrong command must have been entered
            _currentInput = Unknown;
        }
    }

    /// <summary>
    /// Builds/Rebuilds the help message for the help debug option
    /// </summary>
    private void BuildHelp()
    {
        var helpBuild = new System.Text.StringBuilder();
        helpBuild.AppendLine("Debug Options that need no arguments:");
        foreach (var (name, value) in _debugActions)
        {
            string description = value.Item2;
            helpBuild.AppendLine($"{name}: {description}");
        }
        helpBuild.AppendLine("\nDebug Options that need one integer argument:");
        foreach (var (name, value) in _debugActionsInt)
        {
            string description = value.Item2;
            helpBuild.AppendLine($"{name}: {description}");
        }
        helpBuild.AppendLine("\nDebug Options that need one string and one integer argument:");
        foreach (var (name, value) in _debugActionsStringInt)
        {
            string description = value.Item2;
            helpBuild.AppendLine($"{name}: {description}");
        }

        helpBuild.AppendLine(
            "\nNote: The console is not case sensitive.\nPress 'Delete' to clear or 'F1' to close the console");
        _help = helpBuild.ToString();
    }

    /// <summary>
    /// Enables invincibility of the player inside the Techdemo
    /// </summary>
    public void AutomaticPlayerInvincibility()
    {
        Validate("Godmode");
    }
}