
namespace PrezaoFree.Services;

public static class ScreenRecognitionService
{
    public static string Recognize(
        IEnumerable<string> visibleEventTexts)
    {
        var text = string.Join(
            " ",
            visibleEventTexts).ToLowerInvariant();

        if (text.Contains("desafio especial") ||
            text.Contains("300mb"))
            return "Desafio Especial 300MB";

        if (text.Contains("tela premiada"))
            return "Tela Premiada";

        if (text.Contains("pontuar"))
            return "Seção Pontuar";

        return "Tela não identificada";
    }
}
