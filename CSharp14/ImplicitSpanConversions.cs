using Xunit.Abstractions;

namespace CSharp14;

/* ============================================================================
 * IMPLICIT SPAN CONVERSIONS - C# 14 Feature
 * ============================================================================
 * C# 14 introduces first-class support for Span<T> and ReadOnlySpan<T> with
 * new implicit conversions that make working with these types more natural.
 *
 * Key improvements:
 * 1. Arrays automatically convert to Span<T> and ReadOnlySpan<T>
 * 2. Span<T> automatically converts to ReadOnlySpan<T>
 * 3. String automatically converts to ReadOnlySpan<char>
 * 4. These conversions work with extension method receivers
 * 5. Better type inference in generic scenarios
 * 
   🔗 Learn More:
      https://learn.microsoft.com/en-us/dotnet/csharp/whats-new/csharp-14#implicit-span-conversions
      https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/proposals/csharp-14.0/first-class-span-types
   
// ============================================================================
 */

public class ImplicitSpanConversionsTests(ITestOutputHelper output)
{
    [Fact]
    public void Demo1_BeforeCSharp14()
    {
        // ================================================================
        // BEFORE C# 14: Manual conversions were required
        // In C# 13, you had to manually convert arrays to spans
        // ================================================================

        int[] numbers = [1, 2, 3, 4, 5];

        // Explicit conversion to Span<int>
        Span<int> span = numbers.AsSpan();
        output.WriteLine($"Result: [{string.Join(", ", span.ToArray())}]");
        output.WriteLine("");

        // Explicit conversion to ReadOnlySpan<int>
        ReadOnlySpan<int> readOnlySpan = new(numbers);
        output.WriteLine($"Result: [{string.Join(", ", readOnlySpan.ToArray())}]");
        output.WriteLine("");

        // Extension methods didn't work directly on arrays
        bool startsWithOne = numbers.AsSpan().StartsWith(1);
        output.WriteLine($"Result: {startsWithOne}");
        output.WriteLine("");

        Assert.Equal([1, 2, 3, 4, 5], span.ToArray());
        Assert.True(startsWithOne);
    }

    [Fact]
    public void Demo2_AfterCSharp14()
    {
        // ================================================================
        // AFTER C# 14: Implicit conversions make code natural
        // ================================================================

        int[] numbers = [1, 2, 3, 4, 5];

        // Implicit Array to Span<T>
        Span<int> span = numbers;
        output.WriteLine($"Result: [{string.Join(", ", span.ToArray())}]");
        output.WriteLine("");

        // Implicit Array to ReadOnlySpan<T>
        ReadOnlySpan<int> readOnlySpan = numbers;
        output.WriteLine($"Result: [{string.Join(", ", readOnlySpan.ToArray())}]");
        output.WriteLine("");

        // Implicit Span<T> to ReadOnlySpan<T>
        ReadOnlySpan<int> fromSpan = span;
        output.WriteLine($"Result: [{string.Join(", ", fromSpan.ToArray())}]");
        output.WriteLine("");

        // Implicit string to ReadOnlySpan<char>
        string text = "Hello";
        ReadOnlySpan<char> chars = text;
        output.WriteLine($"Result: [{string.Join(", ", chars.ToArray())}]");
        output.WriteLine("");

    }
}
