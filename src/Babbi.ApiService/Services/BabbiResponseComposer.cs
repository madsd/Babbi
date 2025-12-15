using Babbi.ApiService.Contracts;

namespace Babbi.ApiService.Services;

/// <summary>
/// Composes Babbi's responses with persona-based styling.
/// In Phase 0, this generates stubbed responses.
/// In Phase 1+, this will integrate with AI via Microsoft Agent Framework.
/// </summary>
public class BabbiResponseComposer
{
    private readonly ILogger<BabbiResponseComposer> _logger;

    public BabbiResponseComposer(ILogger<BabbiResponseComposer> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Composes a response based on user input, target language, and avatar persona.
    /// </summary>
    public BabbiTurn ComposeResponse(
        UserTurn userTurn, 
        string targetLanguage, 
        Avatar? avatar,
        string? scenarioContext = null)
    {
        var responses = GetStubbedResponses(targetLanguage);
        var responseIndex = Math.Abs(userTurn.InputText.GetHashCode()) % responses.Length;
        var (baseText, coaching) = responses[responseIndex];
        
        // Apply persona flavor based on avatar
        var personalizedText = ApplyPersonaStyle(baseText, avatar, targetLanguage);
        
        _logger.LogDebug(
            "Composed response for avatar {AvatarId}: {ResponseText}", 
            avatar?.AvatarId ?? "default",
            personalizedText);
        
        return new BabbiTurn(
            BabbiText: personalizedText,
            BabbiLanguage: targetLanguage,
            Coaching: ApplyPersonaToCoaching(coaching, avatar)
        );
    }

    /// <summary>
    /// Gets the system prompt hint for AI integration based on avatar persona.
    /// </summary>
    public string GetSystemPrompt(Avatar? avatar, string nativeLanguage, string targetLanguage)
    {
        var basePrompt = $"""
            You are a friendly language tutor helping someone learn {GetLanguageName(targetLanguage)} 
            from {GetLanguageName(nativeLanguage)}. 
            Keep responses conversational and at an appropriate level for the learner.
            Provide gentle corrections and encouragement.
            """;

        if (avatar?.SystemPromptHint is not null)
        {
            return $"{basePrompt}\n\n{avatar.SystemPromptHint}";
        }

        // Default persona prompts based on avatar ID
        var personaPrompt = avatar?.AvatarId switch
        {
            "pierre" => "Be sophisticated and precise. Add cultural insights when relevant. Use witty observations.",
            "sofia" => "Be warm and enthusiastic! Use lots of encouragement and celebrate every attempt.",
            "max" => "Keep it casual and fun. Use modern references and gaming metaphors like 'nice combo!' or 'level up!'",
            "elena" => "Be thorough and scholarly. Explain grammar rules and etymology when helpful.",
            _ => "Be friendly, patient, and encouraging. Celebrate small wins and keep learning fun."
        };

        return $"{basePrompt}\n\n{personaPrompt}";
    }

    private string ApplyPersonaStyle(string baseText, Avatar? avatar, string targetLanguage)
    {
        // Apply persona-specific greeting/wrapper based on avatar
        return avatar?.AvatarId switch
        {
            "pierre" => ApplyPierreStyle(baseText, targetLanguage),
            "sofia" => ApplySofiaStyle(baseText, targetLanguage),
            "max" => ApplyMaxStyle(baseText),
            "elena" => ApplyElenaStyle(baseText, targetLanguage),
            _ => ApplyBabbiStyle(baseText) // Default (Babbi)
        };
    }

    private string ApplyBabbiStyle(string baseText)
    {
        var prefixes = new[]
        {
            "Great job! ",
            "You're doing wonderfully! ",
            "Keep hopping along! ",
            "That's fantastic! ",
            "Excellent work! "
        };
        var prefix = prefixes[Math.Abs(baseText.GetHashCode()) % prefixes.Length];
        return $"{prefix}{baseText}";
    }

    private string ApplyPierreStyle(string baseText, string targetLanguage)
    {
        var prefixes = targetLanguage switch
        {
            "fr" => new[] { "Ah, très bien! ", "Exactement! ", "Bien sûr! ", "Magnifique! " },
            "es" => new[] { "Ah, ¡muy bien! ", "¡Exactamente! ", "¡Por supuesto! ", "¡Magnífico! " },
            _ => new[] { "Ah, very good! ", "Precisely! ", "Indeed! ", "Magnificent! " }
        };
        var prefix = prefixes[Math.Abs(baseText.GetHashCode()) % prefixes.Length];
        return $"{prefix}{baseText}";
    }

    private string ApplySofiaStyle(string baseText, string targetLanguage)
    {
        var prefixes = targetLanguage switch
        {
            "es" => new[] { "¡Fantástico! ", "¡Maravilloso! ", "¡Qué bien! ", "¡Increíble! " },
            "fr" => new[] { "Fantastique! ", "Merveilleux! ", "Super! ", "Incroyable! " },
            _ => new[] { "Fantastic! ", "Wonderful! ", "Amazing! ", "Incredible! " }
        };
        var prefix = prefixes[Math.Abs(baseText.GetHashCode()) % prefixes.Length];
        
        // Sofia adds extra enthusiasm
        var suffix = " You're doing so well! 🌟";
        return $"{prefix}{baseText}{suffix}";
    }

    private string ApplyMaxStyle(string baseText)
    {
        var prefixes = new[]
        {
            "Nice combo! ",
            "Level up incoming! ",
            "Achievement unlocked! ",
            "GG! ",
            "Solid play! "
        };
        var prefix = prefixes[Math.Abs(baseText.GetHashCode()) % prefixes.Length];
        return $"{prefix}{baseText}";
    }

    private string ApplyElenaStyle(string baseText, string targetLanguage)
    {
        var prefixes = new[]
        {
            "Excellent progress! ",
            "Linguistically speaking, ",
            "Let me explain - ",
            "Interesting! ",
            "A scholarly observation: "
        };
        var prefix = prefixes[Math.Abs(baseText.GetHashCode()) % prefixes.Length];
        return $"{prefix}{baseText}";
    }

    private Coaching? ApplyPersonaToCoaching(Coaching? coaching, Avatar? avatar)
    {
        if (coaching is null) return null;

        // Optionally modify coaching based on persona
        // Elena might add more detailed explanations
        // Max might gamify feedback
        // Sofia might add more encouraging language
        
        return avatar?.AvatarId switch
        {
            "elena" when coaching.Explanation is not null => 
                coaching with { Explanation = $"{coaching.Explanation} (This is a common pattern in the language.)" },
            "sofia" when coaching.Explanation is not null => 
                coaching with { Explanation = $"{coaching.Explanation} You're making wonderful progress!" },
            _ => coaching
        };
    }

    private static string GetLanguageName(string code)
    {
        return code.ToLowerInvariant() switch
        {
            "en" => "English",
            "fr" => "French",
            "es" => "Spanish",
            "de" => "German",
            "it" => "Italian",
            "pt" => "Portuguese",
            _ => code
        };
    }

    private static (string Text, Coaching? Coaching)[] GetStubbedResponses(string targetLanguage)
    {
        return targetLanguage switch
        {
            "fr" => new[]
            {
                ("Bonjour! Comment ça va?", new Coaching(
                    PronunciationHints: new[] { "Remember: 'Bonjour' has a silent 'r'" },
                    SuggestedPhrases: new[] { "Je vais bien, merci!" },
                    Explanation: "A common greeting response"
                )),
                ("Très bien! Pouvez-vous répéter 's'il vous plaît'?", new Coaching(
                    PronunciationHints: new[] { "'s'il vous plaît' - the 't' is silent" },
                    SuggestedPhrases: new[] { "Oui, bien sûr" },
                    Explanation: "Polite request for repetition"
                )),
                ("Je voudrais un café, s'il vous plaît.", new Coaching(
                    PronunciationHints: new[] { "'voudrais' - voo-DREH" },
                    SuggestedPhrases: new[] { "Un café crème", "Un espresso" },
                    Explanation: "Ordering at a café"
                )),
                ("C'est parfait! Vous progressez bien.", null),
                ("Essayons une autre phrase. Répétez après moi.", new Coaching(
                    SuggestedPhrases: new[] { "D'accord", "Je suis prêt" },
                    Explanation: "Practice prompt"
                ))
            },
            "es" => new[]
            {
                ("¡Hola! ¿Cómo estás?", new Coaching(
                    PronunciationHints: new[] { "'estás' - emphasis on the last syllable" },
                    SuggestedPhrases: new[] { "Estoy bien, gracias" },
                    Explanation: "Common greeting response"
                )),
                ("¡Muy bien! ¿Puede repetir por favor?", new Coaching(
                    PronunciationHints: new[] { "'por favor' - roll the 'r' slightly" },
                    SuggestedPhrases: new[] { "Sí, claro" },
                    Explanation: "Polite request for repetition"
                )),
                ("Me gustaría un café, por favor.", new Coaching(
                    PronunciationHints: new[] { "'gustaría' - goo-sta-REE-a" },
                    SuggestedPhrases: new[] { "Un café con leche", "Un espresso" },
                    Explanation: "Ordering at a café"
                )),
                ("¡Perfecto! Estás progresando muy bien.", null),
                ("Intentemos otra frase. Repite después de mí.", new Coaching(
                    SuggestedPhrases: new[] { "De acuerdo", "Estoy listo" },
                    Explanation: "Practice prompt"
                ))
            },
            _ => new (string, Coaching?)[]
            {
                ("Hello! How are you?", null),
                ("Very good! Can you repeat please?", null),
                ("I would like a coffee, please.", null),
                ("Perfect! You're making great progress.", null),
                ("Let's try another phrase.", null)
            }
        };
    }
}
