using System.Text.RegularExpressions;

namespace OnlineAuction.Api.Services;

/// <summary>
/// Завдання 3 (Варіант 18 + 5 = 23 — UserNameGenerator).
/// Розроблено за методологією TDD (Red -> Green -> Refactor).
/// Призначення: генерація та валідація логінів та електронних адрес користувачів.
/// </summary>
public class UserNameGenerator
{
    private static readonly Regex ValidUsernameRegex = new(@"^[a-z][a-z0-9_]{2,29}$", RegexOptions.Compiled);

    /// <summary>
    /// Цикл 1 TDD: Базова генерація логіну формату [перша_літера_імені][прізвище].
    /// </summary>
    public string Generate(string? firstName, string? lastName)
    {
        ValidateNameParts(firstName, lastName);

        var first = firstName!.Trim().ToLowerInvariant();
        var last = lastName!.Trim().ToLowerInvariant();

        return $"{first[0]}{last}";
    }

    /// <summary>
    /// Цикл 2 TDD: Генерація логіну з числовим суфіксом.
    /// </summary>
    public string GenerateWithNumber(string? firstName, string? lastName, int suffix)
    {
        if (suffix <= 0)
            throw new ArgumentOutOfRangeException(nameof(suffix), "Числовий суфікс має бути більшим за 0.");

        var baseUsername = Generate(firstName, lastName);
        return $"{baseUsername}{suffix}";
    }

    /// <summary>
    /// Цикл 3 TDD: Генерація корпоративного/системного email з імені, прізвища та домену.
    /// </summary>
    public string GenerateEmail(string? firstName, string? lastName, string? domain)
    {
        if (string.IsNullOrWhiteSpace(domain))
            throw new ArgumentException("Домен не може бути порожнім або складатись лише з пробілів.", nameof(domain));

        var cleanDomain = domain.Trim().ToLowerInvariant();
        if (!cleanDomain.Contains('.') || cleanDomain.StartsWith('.') || cleanDomain.EndsWith('.'))
            throw new ArgumentException("Некоректний формат домену.", nameof(domain));

        var username = Generate(firstName, lastName);
        return $"{username}@{cleanDomain}";
    }

    /// <summary>
    /// Перевірка валідності згенерованого або введеного логіну.
    /// </summary>
    public bool IsValidUsername(string? username)
    {
        if (string.IsNullOrWhiteSpace(username))
            return false;

        return ValidUsernameRegex.IsMatch(username.Trim().ToLowerInvariant());
    }

    // ───────────── Допоміжні методи (етап Refactor) ─────────────

    private static void ValidateNameParts(string? firstName, string? lastName)
    {
        if (string.IsNullOrWhiteSpace(firstName))
            throw new ArgumentException("Ім'я не може бути порожнім або складатись лише з пробілів.", nameof(firstName));

        if (string.IsNullOrWhiteSpace(lastName))
            throw new ArgumentException("Прізвище не може бути порожнім або складатись лише з пробілів.", nameof(lastName));
    }
}
