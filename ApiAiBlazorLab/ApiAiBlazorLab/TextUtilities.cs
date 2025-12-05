namespace ApiAiBlazorLab
{
    public class TextUtilities
    {
        public static string NormalizeFact(string? fact)
        {
            if (string.IsNullOrWhiteSpace(fact))
                return "No Fact Available.";
            fact = fact.Trim();

            return fact.EndsWith(".") ? fact : fact + ".";
        }
    }
}
