using MathTrainer.Commands;
using MathTrainer.Models.Conversion;
using MathTrainer.Models.Mathematics;
using MathTrainer.Models.Problems;
using MathTrainer.Models.Problems.Math;
using MathTrainer.Models.Problems.Math.LinearEquation;
using MathTrainer.Models.Scores;
using MathTrainer.Services;
using MathTrainer.States;
using MathTrainer.Views;
using MathTrainer.Views.Resources;

namespace MathTrainer.Controllers;

class Controller(ConsoleView view, ScoreManager scoreManager, SettingsManager settingsManager)
{
    private readonly ConsoleView _view = view;
    private readonly ScoreManager _scoreManager = scoreManager;
    private readonly SettingsManager _settingsManager = settingsManager;

    public void Run()
    {
        AppState appState = AppState.MainMenu;

        while (appState != AppState.Exit)
            appState = HandleState(appState);
    }

    private AppState HandleState(AppState appState)
    {
        return appState switch
        {
            AppState.MainMenu => ShowMainMenu(),
            AppState.MathematicMenu => ShowMathematicsMenu(),
            AppState.ConversionMenu => ShowConversionMenu(),
            AppState.Settings => ShowSettings(),
            AppState.Scores => ShowScores(),
            _ => ShowMainMenu()
        };
    }

    private AppState ShowMainMenu()
    {
        _view.RenderMainMenu();

        string userInput = _view.ReceiveUserInput();

        if (SymbolCommand.IsN(userInput))
            return AppState.Exit;

        int userInputInt = _view.ReceiveIntUserInput(userInput);

        return userInputInt switch
        {
            (int)NumberCommand.N1 => AppState.MathematicMenu,
            (int)NumberCommand.N2 => AppState.ConversionMenu,
            (int)NumberCommand.N3 => AppState.Settings,
            (int)NumberCommand.N4 => AppState.Scores,
            (int)NumberCommand.N0 => AppState.Exit,
            _ => AppState.MainMenu
        };
    }

    private AppState ShowMathematicsMenu()
    {
        _view.RenderMathematicsMenu();

        string userInput = _view.ReceiveUserInput();

        MathematicMode mode;

        if (SymbolCommand.IsR(userInput))
            mode = GetRandomMathematicMode();

        else if (_view.ReceiveIntUserInput(userInput) == (int)NumberCommand.N0 || SymbolCommand.IsN(userInput))
            return AppState.MainMenu;

        else if (Enum.TryParse(userInput, out MathematicMode selectedMode)
                 && Enum.IsDefined(selectedMode))
            mode = selectedMode;

        else return AppState.ConversionMenu;

        return ShowProblem(GenerateMathematicProblem(mode));
    }

    private AppState ShowConversionMenu()
    {
        _view.RenderConversionMenu();

        string userInput = _view.ReceiveUserInput();
        int userInputInt = _view.ReceiveIntUserInput(userInput);

        ConversionMode mode;

        if (SymbolCommand.IsR(userInput))
            mode = GetRandomConversionMode();

        else if (userInputInt == (int)NumberCommand.N0 || SymbolCommand.IsN(userInput))
            return AppState.MainMenu;

        else if (Enum.TryParse(userInput, out ConversionMode selectedMode)
                 && Enum.IsDefined(selectedMode))
            mode = selectedMode;

        else return AppState.MathematicMenu;

        return ShowProblem(GenerateConversionProblem(mode));
    }

    private AppState ShowProblem(Problem problem)
    {
        bool isMath = problem.Type == ProblemType.Arithmetic
            || problem.Type == ProblemType.LinearEquation;


        int attempts = 1;

        Action<ScoreType> changeScore = isMath ?
            type => _scoreManager.ChangeMathScore(type) :
            type => _scoreManager.ChangeConversionScore(type);

        while (true)
        {

            _view.RenderProblem(problem);

            string userInput = _view.ReceiveUserInput();

            if (SymbolCommand.IsN(userInput))
                return AppState.MainMenu;

            if (userInput != problem.Result)
            {
                attempts++;
                changeScore(ScoreType.TotalAnswers);
                continue;
            }

            changeScore(ScoreType.TotalAnswers);
            changeScore(ScoreType.CorrectAnswers);

            _view.RenderProblemMenu(attempts);

            while (true)
            {
                userInput = _view.ReceiveUserInput();

                if (SymbolCommand.IsN(userInput))
                    return AppState.MainMenu;
                    
                int userInputInt = _view.ReceiveIntUserInput(userInput);

                switch (userInputInt)
                {
                    case (int)NumberCommand.N1:
                        return isMath ? AppState.MathematicMenu : AppState.ConversionMenu;
                    case (int)NumberCommand.N0:
                        return AppState.MainMenu;
                    default:
                        continue;
                }
            }
        }
    }

    private Problem GenerateMathematicProblem(MathematicMode mode)
    {
        return mode switch
        {
            MathematicMode.Arithmetic => new ArithmeticProblem(_settingsManager.Current),
            MathematicMode.Linear_Equation => new LinearEquationProblem(_settingsManager.Current),
            _ => throw new ArgumentOutOfRangeException(nameof(mode))
        };
    }

    private ConversionProblem GenerateConversionProblem(ConversionMode mode)
    {
        return new ConversionProblem(_settingsManager.Current, mode);
    }

    private AppState ShowSettings()
    {
        _view.RenderSettings(_settingsManager.Current);

        string userInput = _view.ReceiveUserInput();

        if (SymbolCommand.IsR(userInput))
            return ResetSettings();
        else if (SymbolCommand.IsN(userInput))
            return AppState.MainMenu;

        switch (_view.ReceiveIntUserInput(userInput))
        {
            case (int)NumberCommand.N1:
                _view.Print(SettingsText.NewValuePrompt, newLine: false);
                ChangeMaxDigits();
                return AppState.Settings;
            case (int)NumberCommand.N2:
                _view.Print(SettingsText.NewValuePrompt, newLine: false);
                ChangeMaxOperations();
                return AppState.Settings;
            case (int)NumberCommand.N3:
                _settingsManager.ToggleFixedDigits();
                return AppState.Settings;
            case (int)NumberCommand.N4:
                _settingsManager.ToggleFixedOperations();
                return AppState.Settings;
            case (int)NumberCommand.N0:
                return AppState.MainMenu;
            default:
                return AppState.Settings;
        }
    }

    private AppState ShowScores()
    {
        _view.RenderScores(_scoreManager.Current.MathematicScore, _scoreManager.Current.ConversionScore);

        string userInput = _view.ReceiveUserInput();

        if (SymbolCommand.IsR(userInput))
            return DeleteScores();

        else if (_view.ReceiveIntUserInput(userInput) == (int)NumberCommand.N0 || SymbolCommand.IsN(userInput))
            return AppState.MainMenu;

        else return AppState.Scores;
    }

    private AppState Reset(Action reset, AppState appState)
    {
        _view.Print(CommonText.ReceiveConfirmationPrompt, newLine: false);

        if (SymbolCommand.IsY(_view.ReceiveUserInput()))
            reset();

        return appState;
    }

    private static ConversionMode GetRandomConversionMode()
    {
        ConversionMode[] modes = Enum.GetValues<ConversionMode>();

        return modes[Random.Shared.Next(modes.Length)];
    }

    private static MathematicMode GetRandomMathematicMode()
    {
        MathematicMode[] modes = Enum.GetValues<MathematicMode>();

        return modes[Random.Shared.Next(modes.Length)];
    }

    private void ChangeMaxDigits() => _settingsManager.SetMaxDigits(_view.ReceiveIntUserInput());
    private void ChangeMaxOperations() => _settingsManager.SetMaxOperations(_view.ReceiveIntUserInput());

    private AppState DeleteScores() => Reset(_scoreManager.ResetScore, AppState.Scores);
    private AppState ResetSettings() => Reset(_settingsManager.ResetSettings, AppState.Settings);

    private ArithmeticProblem CreateProblem() => new(_settingsManager.Current);
    private ConversionProblem CreateProblem(ConversionMode mode) => new(_settingsManager.Current, mode);
}