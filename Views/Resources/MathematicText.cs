using System.Text;
using MathTrainer.Models.Mathematics;

namespace MathTrainer.Views.Resources;

class MathematicText
{

    public static string ProblemHeadlinePrompt => "Your Problem: ";
    public static string MenuPrompt
    {
        get
        {
            StringBuilder builder = new();

            builder.AppendLine();
            builder.AppendLine(CommonText.SelectModePrompt);
            builder.AppendLine();

            foreach (MathematicMode mode in Enum.GetValues<MathematicMode>())
            {
                builder.AppendLine($"{(int)mode} - {mode.ToString().Replace("_", " ")}");
            }

            builder.AppendLine();
            builder.AppendLine("r - Random mode");
            builder.AppendLine(CommonText.ExitToMainMenuPrompt);
            builder.AppendLine();
            builder.Append(CommonText.UserChoicePrompt);

            return builder.ToString();
        }
    }
}