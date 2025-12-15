using Babbi.ApiService.Contracts;

namespace Babbi.ApiService.Services;

/// <summary>
/// Evaluates game round answers with simple matching and feedback.
/// </summary>
public class GameEvaluationService
{
    private readonly ILogger<GameEvaluationService> _logger;

    public GameEvaluationService(ILogger<GameEvaluationService> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Evaluates a user's answer against the correct answer.
    /// Uses fuzzy matching to be forgiving of minor transcription errors.
    /// </summary>
    public GameRoundResult Evaluate(string userAnswer, string correctAnswer, string targetLanguage)
    {
        var normalizedUser = NormalizeAnswer(userAnswer);
        var normalizedCorrect = NormalizeAnswer(correctAnswer);
        
        // Check for exact match (after normalization)
        if (string.Equals(normalizedUser, normalizedCorrect, StringComparison.OrdinalIgnoreCase))
        {
            return new GameRoundResult(
                IsCorrect: true,
                CorrectAnswerText: correctAnswer,
                FeedbackText: GetSuccessFeedback(targetLanguage)
            );
        }
        
        // Check for close match (within edit distance)
        var distance = LevenshteinDistance(normalizedUser, normalizedCorrect);
        var maxAllowedDistance = Math.Max(1, normalizedCorrect.Length / 4); // Allow ~25% error
        
        if (distance <= maxAllowedDistance)
        {
            return new GameRoundResult(
                IsCorrect: true,
                CorrectAnswerText: correctAnswer,
                FeedbackText: GetAlmostCorrectFeedback(correctAnswer, targetLanguage)
            );
        }
        
        // Incorrect
        return new GameRoundResult(
            IsCorrect: false,
            CorrectAnswerText: correctAnswer,
            FeedbackText: GetIncorrectFeedback(correctAnswer, targetLanguage)
        );
    }

    private static string NormalizeAnswer(string answer)
    {
        if (string.IsNullOrWhiteSpace(answer)) return "";
        
        // Remove punctuation, normalize whitespace, lowercase
        var normalized = new string(answer
            .ToLowerInvariant()
            .Where(c => char.IsLetterOrDigit(c) || char.IsWhiteSpace(c) || IsAccentedLetter(c))
            .ToArray());
        
        return string.Join(" ", normalized.Split(' ', StringSplitOptions.RemoveEmptyEntries));
    }

    private static bool IsAccentedLetter(char c)
    {
        // Common accented letters in French and Spanish
        return "àâäéèêëïîôùûüÿçñáíóúüæœ".Contains(c);
    }

    private static int LevenshteinDistance(string s1, string s2)
    {
        if (string.IsNullOrEmpty(s1)) return s2?.Length ?? 0;
        if (string.IsNullOrEmpty(s2)) return s1.Length;

        var d = new int[s1.Length + 1, s2.Length + 1];

        for (int i = 0; i <= s1.Length; i++) d[i, 0] = i;
        for (int j = 0; j <= s2.Length; j++) d[0, j] = j;

        for (int i = 1; i <= s1.Length; i++)
        {
            for (int j = 1; j <= s2.Length; j++)
            {
                int cost = s1[i - 1] == s2[j - 1] ? 0 : 1;
                d[i, j] = Math.Min(
                    Math.Min(d[i - 1, j] + 1, d[i, j - 1] + 1),
                    d[i - 1, j - 1] + cost);
            }
        }

        return d[s1.Length, s2.Length];
    }

    private static string GetSuccessFeedback(string targetLanguage)
    {
        return targetLanguage switch
        {
            "fr" => "🎉 Parfait! C'est correct!",
            "es" => "🎉 ¡Perfecto! ¡Es correcto!",
            _ => "🎉 Perfect! That's correct!"
        };
    }

    private static string GetAlmostCorrectFeedback(string correctAnswer, string targetLanguage)
    {
        return targetLanguage switch
        {
            "fr" => $"✨ Presque parfait! La réponse exacte est: {correctAnswer}",
            "es" => $"✨ ¡Casi perfecto! La respuesta exacta es: {correctAnswer}",
            _ => $"✨ Almost perfect! The exact answer is: {correctAnswer}"
        };
    }

    private static string GetIncorrectFeedback(string correctAnswer, string targetLanguage)
    {
        return targetLanguage switch
        {
            "fr" => $"💪 Pas tout à fait. La bonne réponse est: {correctAnswer}",
            "es" => $"💪 No del todo. La respuesta correcta es: {correctAnswer}",
            _ => $"💪 Not quite. The correct answer is: {correctAnswer}"
        };
    }
}
