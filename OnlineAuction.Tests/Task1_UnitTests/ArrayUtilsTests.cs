using System.Text.RegularExpressions;
using OnlineAuction.Api.Services;
using Xunit;

namespace OnlineAuction.Tests.Task1_UnitTests;

/// <summary>
/// Завдання 1 (Варіант 18 — ArrayUtils).
/// Демонструє структуру AAA, усі обов'язкові категорії Assert
/// та 4 типи методів тестування ([Fact], [InlineData], [MemberData], [ClassData]).
/// </summary>
public class ArrayUtilsTests
{
    // =========================================================================
    // 1. Поодинокі тести з атрибутом [Fact]
    // =========================================================================

    [Fact]
    public void FindMax_StandardPositiveArray_ReturnsMaximumValue()
    {
        // Arrange
        int[] numbers = { 3, 9, 2, 17, 5 };
        const int expected = 16;

        // Act
        var actual = ArrayUtils.FindMax(numbers);

        // Assert (Equality)
        Assert.Equal(expected, actual);
        Assert.NotEqual(3, actual);
    }

    [Fact]
    public void FindMin_ArrayWithNegativeNumbers_ReturnsMinimumValue()
    {
        // Arrange
        int[] numbers = { 10, -5, 0, -25, 8 };
        const int expected = -25;

        // Act
        var actual = ArrayUtils.FindMin(numbers);

        // Assert (Equality)
        Assert.Equal(expected, actual);
        Assert.NotEqual(0, actual);
    }

    [Fact]
    public void GetAverage_UniformArray_CalculatesCorrectAverage()
    {
        // Arrange
        int[] numbers = { 2, 4, 6, 8, 10 };
        const double expected = 6.0;

        // Act
        var actual = ArrayUtils.GetAverage(numbers);

        // Assert (Equality & Range)
        Assert.Equal(expected, actual, precision: 2);
        Assert.InRange(actual, 2.0, 10.0);
        Assert.NotInRange(actual, 11.0, 20.0);
    }

    [Fact]
    public void FilterPositive_MixedArray_ReturnsOnlyPositiveNumbers()
    {
        // Arrange
        int[] numbers = { -3, 0, 5, -1, 12, 0, 7 };

        // Act
        var result = ArrayUtils.FilterPositive(numbers);

        // Assert (Boolean & Equality)
        Assert.True(result.All(x => x > 0), "Усі елементи результуючого масиву повинні бути > 0.");
        Assert.False(result.Contains(0), "Нуль не є додатним числом і не повинен бути у результаті.");
        Assert.False(result.Any(x => x < 0), "Від'ємні числа повинні бути відфільтровані.");
        Assert.Equal(3, result.Length);
    }

    // =========================================================================
    // Перевірка винятків (Exceptions)
    // =========================================================================

    [Fact]
    public void FindMax_NullArray_ThrowsArgumentException()
    {
        // Arrange
        int[]? numbers = null;

        // Act & Assert (Exception)
        var ex = Assert.Throws<ArgumentException>(() => ArrayUtils.FindMax(numbers));
        Assert.Contains("Масив не може бути порожнім або null", ex.Message);
    }

    [Fact]
    public void FindMin_EmptyArray_ThrowsArgumentException()
    {
        // Arrange
        var numbers = Array.Empty<int>();

        // Act & Assert (Exception)
        var ex = Assert.Throws<ArgumentException>(() => ArrayUtils.FindMin(numbers));
        Assert.StartsWith("Масив не може бути", ex.Message);
    }

    [Fact]
    public void GetAverage_EmptyArray_ThrowsArgumentException()
    {
        // Arrange
        var numbers = Array.Empty<int>();

        // Act & Assert (Exception)
        Assert.Throws<ArgumentException>(() => ArrayUtils.GetAverage(numbers));
    }

    [Fact]
    public void FilterPositive_NullArray_ThrowsArgumentNullException()
    {
        // Arrange
        int[]? numbers = null;

        // Act & Assert (Exception)
        Assert.Throws<ArgumentNullException>(() => ArrayUtils.FilterPositive(numbers));
    }

    // =========================================================================
    // Перевірка посилань (References: Null, NotNull, Same, NotSame)
    // =========================================================================

    [Fact]
    public void ReverseCopy_ValidArray_ReturnsNewInstanceWithReversedOrder()
    {
        // Arrange
        int[] original = { 1, 2, 3 };

        // Act
        var copy = ArrayUtils.ReverseCopy(original);

        // Assert (References)
        Assert.NotNull(copy);
        Assert.NotSame(original, copy); // Перевіряємо, що повернуто новий екземпляр у пам'яті
        Assert.Equal(new int[] { 3, 2, 1 }, copy);
    }

    [Fact]
    public void ReferenceCheck_NullComparison_AssertsNullAndNotNull()
    {
        // Arrange
        int[]? nullArray = null;
        int[] validArray = { 10, 20 };

        // Assert (References)
        Assert.Null(nullArray);
        Assert.NotNull(validArray);
    }

    // =========================================================================
    // Перевірка рядків (Strings: Contains, StartsWith, Matches)
    // =========================================================================

    [Fact]
    public void FormatSummary_ValidArray_ReturnsProperlyFormattedString()
    {
        // Arrange
        int[] numbers = { 5, 10, 15 };

        // Act
        var summary = ArrayUtils.FormatSummary(numbers);

        // Assert (Strings)
        Assert.StartsWith("Array Summary:", summary);
        Assert.Contains("Count=3", summary);
        Assert.Contains("Min=5", summary);
        Assert.Contains("Max=15", summary);
        Assert.Contains("Avg=10.00", summary);
        Assert.Matches(@"^Array Summary: Count=\d+, Min=-?\d+, Max=-?\d+, Avg=\d+\.\d{2}$", summary);
    }

    // =========================================================================
    // 2. Параметризовані тести з атрибутом [Theory] та [InlineData]
    // =========================================================================

    [Theory]
    [InlineData(new int[] { 1, 5, 3 }, 5)]
    [InlineData(new int[] { -10, -50, -5 }, -5)]
    [InlineData(new int[] { 100 }, 100)]
    [InlineData(new int[] { 7, 7, 7, 7 }, 7)]
    [InlineData(new int[] { -20, 0, 20 }, 20)]
    public void FindMax_InlineData_CalculatesCorrectMax(int[] input, int expectedMax)
    {
        // Arrange & Act
        var actual = ArrayUtils.FindMax(input);

        // Assert
        Assert.Equal(expectedMax, actual);
    }

    [Theory]
    [InlineData(new int[] { 10, 20, 30 }, 10)]
    [InlineData(new int[] { -100, 50, 0 }, -100)]
    [InlineData(new int[] { 99 }, 99)]
    public void FindMin_InlineData_CalculatesCorrectMin(int[] input, int expectedMin)
    {
        // Arrange & Act
        var actual = ArrayUtils.FindMin(input);

        // Assert
        Assert.Equal(expectedMin, actual);
    }

    // =========================================================================
    // 3. Параметризовані тести з атрибутом [Theory] та [MemberData]
    // =========================================================================

    public static IEnumerable<object[]> GetAverageMemberData()
    {
        yield return new object[] { new int[] { 10, 20, 30 }, 20.0 };
        yield return new object[] { new int[] { 1, 2 }, 1.5 };
        yield return new object[] { new int[] { -10, 10 }, 0.0 };
        yield return new object[] { new int[] { 100, 200, 300, 400 }, 250.0 };
        yield return new object[] { new int[] { -5, -15 }, -10.0 };
    }

    [Theory]
    [MemberData(nameof(GetAverageMemberData))]
    public void GetAverage_MemberData_CalculatesCorrectAverage(int[] input, double expectedAverage)
    {
        // Arrange & Act
        var actual = ArrayUtils.GetAverage(input);

        // Assert
        Assert.Equal(expectedAverage, actual, precision: 2);
    }

    // =========================================================================
    // 4. Параметризовані тести з атрибутом [Theory] та [ClassData]
    // =========================================================================

    [Theory]
    [ClassData(typeof(ArrayUtilsClassData))]
    public void ArrayUtils_ClassData_PerformsFullValidation(
        int[] input, int expectedMin, int expectedMax, double expectedAvg)
    {
        // Arrange & Act
        var actualMin = ArrayUtils.FindMin(input);
        var actualMax = ArrayUtils.FindMax(input);
        var actualAvg = ArrayUtils.GetAverage(input);

        // Assert
        Assert.Equal(expectedMin, actualMin);
        Assert.Equal(expectedMax, actualMax);
        Assert.Equal(expectedAvg, actualAvg, precision: 2);
    }
}
