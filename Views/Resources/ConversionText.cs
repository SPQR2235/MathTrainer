using System.Text;
using ConversionMode = MathTrainer.Models.Conversion.ConversionMode;

namespace MathTrainer.Views.Resources;

class ConversionText
{

    public static string Headline(ConversionMode mode) => $"Your {mode.ToString().Replace("To", " to ")} problem:";
    public static string MenuPrompt
    {
        get
        {
            StringBuilder builder = new();

            builder.AppendLine();
            builder.AppendLine(CommonText.SelectModePrompt);
            builder.AppendLine();

            foreach (ConversionMode mode in Enum.GetValues<ConversionMode>())
            {
                builder.AppendLine($"{(int)mode} - {mode.ToString().Replace("To", " to ")}");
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