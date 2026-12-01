using OnlineAuction.Api.Services;
using Xunit;

namespace OnlineAuction.Tests.Task3_TddTests;

/// <summary>
/// Завдання 3 — Тести для розробки сервісу UserNameGenerator за методологією TDD
/// (Варіант 18 + 5 = 23).
/// Демонструє 3 повні цикли Red -> Green -> Refactor.
/// </summary>
public class UserNameGeneratorTests
{
    private readonly UserNameGenerator _generator = new();

    // =========================================================================
    // ЦИКЛ 1 TDD: Метод Generate(firstName, lastName)
    // Red: Спочатку метод викидав NotImplementedException
    // Green: Реалізовано склеювання першої літери імені та прізвища в нижньому регістрі
    // Refactor: Винесено валідацію вхідних рядків у приватний метод ValidateNameParts
    // =========================================================================

    [Theory]
    [InlineData("Taras", "Shevchenko", "tshevchenko")]
    [InlineData("Ivan", "Franko", "ifranko")]
    [InlineData("Lesya", "Ukrainka", "lukrainka")]
    [InlineData("  John  ", "  Doe  ", "jdoe")]
    public void Cycle1_Generate_ValidNames_ReturnsExpectedUsername(string firstName, string lastName, string expected)
    {
        // Arrange & Act (AAA)
        var actual = _generator.Generate(firstName, lastName);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData(null, "Shevchenko")]
    [InlineData("", "Shevchenko")]
    [InlineData("   ", "Shevchenko")]
    public void Cycle1_Generate_InvalidFirstName_ThrowsArgumentException(string? firstName, string lastName)
    {
        // Act & Assert
        var ex = Assert.Throws<ArgumentException>(() => _generator.Generate(firstName, lastName));
        Assert.Contains("Ім'я не може бути порожнім", ex.Message);
    }

    [Theory]
    [InlineData("Taras", null)]
    [InlineData("Taras", "")]
    [InlineData("Taras", "   ")]
    public void Cycle1_Generate_InvalidLastName_ThrowsArgumentException(string firstName, string? lastName)
    {
        // Act & Assert
        var ex = Assert.Throws<ArgumentException>(() => _generator.Generate(firstName, lastName));
        Assert.Contains("Прізвище не може бути порожнім", ex.Message);
    }

    // =========================================================================
    // ЦИКЛ 2 TDD: Метод GenerateWithNumber(firstName, lastName, suffix)
    // Red: Тест на додавання числового суфікса падав з NotImplementedException
    // Green: Додано метод з конкатенацією базового логіну та суфікса
    // Refactor: Повторне використання методу Generate(firstName, lastName) та валідація суфікса > 0
    // =========================================================================

    [Theory]
    [InlineData("Taras", "Shevchenko", 1, "tshevchenko1")]
    [InlineData("Ivan", "Franko", 7, "ifranko7")]
    [InlineData("John", "Doe", 42, "jdoe42")]
    public void Cycle2_GenerateWithNumber_ValidInputs_ReturnsUsernameWithSuffix(
        string firstName, string lastName, int suffix, string expected)
    {
        // Arrange & Act
        var actual = _generator.GenerateWithNumber(firstName, lastName, suffix);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-99)]
    public void Cycle2_GenerateWithNumber_NonPositiveSuffix_ThrowsArgumentOutOfRangeException(int invalidSuffix)
    {
        // Act & Assert
        var ex = Assert.Throws<ArgumentOutOfRangeException>(() =>
            _generator.GenerateWithNumber("Taras", "Shevchenko", invalidSuffix));
        Assert.Contains("Числовий суфікс має бути більшим за 0", ex.Message);
    }

    // =========================================================================
    // ЦИКЛ 3 TDD: Метод GenerateEmail(firstName, lastName, domain)
    // Red: Тест на генерацію email падав з NotImplementedException
    // Green: Реалізовано створення адреси через шаблон username@domain
    // Refactor: Додано перевірку наявності крапки в домені, очищення пробілів (trim) та lowercase
    // =========================================================================

    [Theory]
    [InlineData("Taras", "Shevchenko", "auction.ua", "tshevchenko@auction.ua")]
    [InlineData("Ivan", "Franko", "gmail.com", "ifranko@gmail.com")]
    [InlineData("  John  ", "  Doe  ", "  MYCOMPANY.COM  ", "jdoe@mycompany.com")]
    public void Cycle3_GenerateEmail_ValidDomain_ReturnsFormattedEmail(
        string firstName, string lastName, string domain, string expectedEmail)
    {
        // Arrange & Act
        var actual = _generator.GenerateEmail(firstName, lastName, domain);

        // Assert
        Assert.Equal(expectedEmail, actual);
        Assert.Contains("@", actual);
        Assert.EndsWith(domain.Trim().ToLowerInvariant(), actual);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Cycle3_GenerateEmail_NullOrEmptyDomain_ThrowsArgumentException(string? invalidDomain)
    {
        // Act & Assert
        var ex = Assert.Throws<ArgumentException>(() =>
            _generator.GenerateEmail("Taras", "Shevchenko", invalidDomain));
        Assert.Contains("Домен не може бути порожнім", ex.Message);
    }

    [Theory]
    [InlineData("nodotdomain")]
    [InlineData(".startwithdot.com")]
    [InlineData("endwithdot.")]
    public void Cycle3_GenerateEmail_MalformedDomain_ThrowsArgumentException(string malformedDomain)
    {
        // Act & Assert
        var ex = Assert.Throws<ArgumentException>(() =>
            _generator.GenerateEmail("Taras", "Shevchenko", malformedDomain));
        Assert.Contains("Некоректний формат домену", ex.Message);
    }

    // =========================================================================
    // Додаткові тести: перевірка валідності IsValidUsername
    // =========================================================================

    [Theory]
    [InlineData("tshevchenko", true)]
    [InlineData("jdoe42", true)]
    [InlineData("user_name", true)]
    [InlineData("ab", false)]               // менше 3 символів
    [InlineData("1user", false) ]           // починається з цифри
    [InlineData("user!name", false)]        // містить спецсимвол
    [InlineData(null, false)]
    [InlineData("", false)]
    public void IsValidUsername_VariousInputs_ValidatesCorrectly(string? username, bool expectedResult)
    {
        // Arrange & Act
        var actual = _generator.IsValidUsername(username);

        // Assert
        Assert.Equal(expectedResult, actual);
    }
}
