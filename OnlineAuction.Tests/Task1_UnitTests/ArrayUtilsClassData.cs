using System.Collections;

namespace OnlineAuction.Tests.Task1_UnitTests;

/// <summary>
/// Набір тестових даних для передачі через атрибут [ClassData] у xUnit.
/// Реалізує IEnumerable<object[]>.
/// </summary>
public class ArrayUtilsClassData : IEnumerable<object[]>
{
    public IEnumerator<object[]> GetEnumerator()
    {
        // format: int[] input, int expectedMin, int expectedMax, double expectedAvg
        yield return new object[] { new int[] { 1, 2, 3, 4, 5 }, 1, 5, 3.0 };
        yield return new object[] { new int[] { 10, 20, 30 }, 10, 30, 20.0 };
        yield return new object[] { new int[] { -15, 0, 15 }, -15, 15, 0.0 };
        yield return new object[] { new int[] { 42 }, 42, 42, 42.0 };
        yield return new object[] { new int[] { 100, -200, 300, -400 }, -400, 300, -50.0 };
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
