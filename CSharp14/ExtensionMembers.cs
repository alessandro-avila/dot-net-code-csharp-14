using Xunit.Abstractions;

namespace CSharp14;

// ----------------------------------------------------------------------------
// STEP 1: Traditional Extension Methods (Pre-C# 14)
// ----------------------------------------------------------------------------
// Before C# 14, extension methods required the 'this' modifier on the first
// parameter of a static method. Let's see how we used to extend the string type.
// I'm extending an instance type.

public static class StringExtensions
{
    // Traditional extension method using 'this' modifier
    public static int WordCount(this string str)
    {
        if (string.IsNullOrWhiteSpace(str))
            return 0;

        return str.Split([' ', '.', '?', '!'], StringSplitOptions.RemoveEmptyEntries).Length;
    }

    // Traditional extension method with parameters (this + additional params)
    public static bool ContainsWord(this string str, string word, StringComparison comparison = StringComparison.OrdinalIgnoreCase)
    {
        if (string.IsNullOrWhiteSpace(str) || string.IsNullOrWhiteSpace(word))
            return false;

        return str.Split([' ', '.', '?', '!'], StringSplitOptions.RemoveEmptyEntries)
                  .Any(w => w.Equals(word, comparison));
    }
}

// ----------------------------------------------------------------------------
// STEP 2: NEW C# 14 Extension Block Syntax
// ----------------------------------------------------------------------------
// C# 14 introduces extension blocks that allow you to define multiple extension
// members FOR A TYPE in a cleaner, more organized way. You can define METHODS,
// PROPERTIES, and OPERATORS within an extension block.

public static class ModernStringExtensions
{
    // Extension block for string instances
    extension(string str)
    {
        // Extension method - same as traditional but cleaner syntax
        public int GetWordCount() =>
            string.IsNullOrWhiteSpace(str) ? 0 :
            str.Split([' ', '.', '?', '!'], StringSplitOptions.RemoveEmptyEntries).Length;

        // Extension PROPERTY (NEW in C# 14)
        public bool IsEmpty => string.IsNullOrWhiteSpace(str);
    }
}

// ----------------------------------------------------------------------------
// STEP 3: Generic Extension Members
// ----------------------------------------------------------------------------
// Extension blocks work with generic types and constraints.

public static class GenericExtensions
{
    // Extension block for IEnumerable<TSource>
    extension<TSource>(IEnumerable<TSource> source) // extension members for IEnumerable<TSource>
    {
        // Extension property.
        public bool IsEmpty => !source.Any();

        // Extension method.
        public IEnumerable<TSource> Where(Func<TSource, bool> predicate)
        {
            return source.Where(predicate);
        }
    }
}

// ----------------------------------------------------------------------------
// STEP 4: STATIC Extension Members (NEW in C# 14!)
// ----------------------------------------------------------------------------
// You can now extend TYPES themselves (not just instances) with static members.

public static class StaticStringExtensions
{
    // Extension block without a parameter name --> extends the TYPE itself
    extension(string)
    {
        // Static extension method
        public static string CreateGreeting(string name) =>
            $"Hello, {name}!";

        // Static extension property
        public static string DefaultPlaceholder => "[Not Set]";

        // User-defined operator as static extension
        public static string operator *(string text, int count)
        {
            if (string.IsNullOrEmpty(text) || count <= 0)
                return string.Empty;

            return string.Concat(Enumerable.Repeat(text, count));
        }
    }
}

// ----------------------------------------------------------------------------
// STEP 5: Real-World Example - Domain Entity Extensions
// ----------------------------------------------------------------------------

public class Customer
{
    public int Id { get; set; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public required string Email { get; set; }
    public DateTime RegistrationDate { get; set; }
}

public static class CustomerExtensions
{
    extension(Customer customer)
    {
        // Extension property for computed full name
        public string FullName => $"{customer.FirstName} {customer.LastName}";

        // Extension property to check account age
        public int AccountAgeInDays => (DateTime.Now - customer.RegistrationDate).Days;

        // Extension property for status
        public string Status =>
            customer.AccountAgeInDays switch
            {
                < 30 => "New Customer",
                < 365 => "Active Customer",
                _ => "Loyal Customer"
            };

        // Extension method for email domain
        public string GetEmailDomain()
        {
            var atIndex = customer.Email.IndexOf('@');
            return atIndex >= 0 ? customer.Email[(atIndex + 1)..] : string.Empty;
        }
    }
}

// ============================================================================
// XUNIT TEST CLASS
// ============================================================================

public class ExtensionMembersTests(ITestOutputHelper output)
{
    [Fact]
    public void Demo1_TraditionalVsModernExtensionMethods()
    {
        // ================================================================
        // DEMO 1: Traditional vs Modern Extension Methods
        // ================================================================
        output.WriteLine("▶ DEMO 1: Traditional vs Modern Extension Methods");
        output.WriteLine("─────────────────────────────────────────────────");
        output.WriteLine("");

        string text = "The quick brown fox jumps over the lazy dog";
        output.WriteLine($"Original text: \"{text}\"");
        output.WriteLine("");

        // Using traditional extension method (with 'this' modifier)
        int wordCountOld = text.WordCount();
        output.WriteLine($"✓ Traditional method (text.WordCount()): {wordCountOld} words");
        Assert.Equal(9, wordCountOld);

        // Using new C# 14 extension block method
        int wordCountNew = text.GetWordCount();
        output.WriteLine($"✓ New C# 14 method (text.GetWordCount()): {wordCountNew} words");
        Assert.Equal(9, wordCountNew);

        // Using new C# 14 extension PROPERTY
        output.WriteLine($"✓ Extension property (text.IsEmpty): {text.IsEmpty}");
        Assert.False(text.IsEmpty);

        output.WriteLine("");
        output.WriteLine("✅ Both traditional and modern syntax produce the same results!");
    }

    [Fact]
    public void Demo2_GenericExtensionMembers()
    {
        // ================================================================
        // DEMO 2: Generic Extension Members
        // ================================================================
        output.WriteLine("▶ DEMO 2: Generic Extension Members");
        output.WriteLine("────────────────────────────────────");
        output.WriteLine("");

        var numbers = new[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
        output.WriteLine($"Original numbers: [{string.Join(", ", numbers)}]");
        output.WriteLine("");

        output.WriteLine($"✓ Is empty: {numbers.IsEmpty}");
        Assert.False(numbers.IsEmpty);

        var emptyList = Enumerable.Empty<int>();
        Assert.True(emptyList.IsEmpty);

        output.WriteLine("");
        output.WriteLine("✅ Generic extensions work with any type that satisfies constraints!");
    }

    [Fact]
    public void Demo3_StaticExtensionMembers()
    {
        // ================================================================
        // DEMO 3: Static Extension Members (NEW in C# 14!)
        // ================================================================
        output.WriteLine("▶ DEMO 3: Static Extension Members (NEW!)");
        output.WriteLine("──────────────────────────────────────────");
        output.WriteLine("");

        // Static extension method called on the TYPE
        string greeting = string.CreateGreeting("Alice");
        output.WriteLine($"✓ Static extension method: {greeting}");
        Assert.Equal("Hello, Alice!", greeting);

        // Static extension property
        output.WriteLine($"✓ Static extension property: {string.DefaultPlaceholder}");
        Assert.Equal("[Not Set]", string.DefaultPlaceholder);

        // User-defined operator (multiply string)
        string repeated = "Hi! " * 3;
        output.WriteLine($"✓ Custom operator (\"Hi! \" * 3): \"{repeated}\"");
        Assert.Equal("Hi! Hi! Hi! ", repeated);

        output.WriteLine("");
        output.WriteLine("✅ Static extensions extend the TYPE itself, not just instances!");
    }

    [Fact]
    public void Demo4_RealWorldDomainExample()
    {
        // ================================================================
        // DEMO 4: Real-World Domain Example
        // ================================================================
        output.WriteLine("▶ DEMO 4: Real-World Domain Example");
        output.WriteLine("────────────────────────────────────");
        output.WriteLine("");

        var customer = new Customer
        {
            Id = 1,
            FirstName = "Jane",
            LastName = "Doe",
            Email = "jane.doe@example.com",
            RegistrationDate = DateTime.Now.AddDays(-45)
        };

        output.WriteLine($"Customer: {customer.FirstName} {customer.LastName}");
        output.WriteLine("");

        output.WriteLine($"✓ Full Name (extension property): {customer.FullName}");
        Assert.Equal("Jane Doe", customer.FullName);

        output.WriteLine($"✓ Account Age: {customer.AccountAgeInDays} days");
        Assert.True(customer.AccountAgeInDays >= 44 && customer.AccountAgeInDays <= 46);

        output.WriteLine($"✓ Status: {customer.Status}");
        Assert.Equal("Active Customer", customer.Status);

        string domain = customer.GetEmailDomain();
        output.WriteLine($"✓ Email Domain: {domain}");
        Assert.Equal("example.com", domain);

        output.WriteLine("");
        output.WriteLine("✅ Extension members keep domain entities clean while adding functionality!");
    }
}
