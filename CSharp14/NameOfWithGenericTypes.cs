using Xunit.Abstractions;

namespace CSharp14
{
    public class NameOfWithGenericTypes(ITestOutputHelper output)
    {
        [Fact]
        public void Demo1_BeforeCSharp14()
        {
            // ================================================================
            // BEFORE C# 14: nameof didn't work with unbound generic types
            // for example nameof(List<>)
            // You had to use closed generic types like List<int>.
            // ================================================================

            output.WriteLine("▶ BEFORE C# 14: Closed Generic Types Only");
            output.WriteLine("──────────────────────────────────────────");
            output.WriteLine("");

            // This worked in C# 13
            string name1 = nameof(List<int>);
            output.WriteLine($"Result: \"{name1}\"");
            output.WriteLine("");

            // This did NOT work in C# 13
            output.WriteLine("// C# 13 - unbound generic type (ERROR):");
            output.WriteLine("// string name2 = nameof(List<>);  // ❌ Compiler error!");
            output.WriteLine("");

            Assert.Equal("List", name1);
        }

        [Fact]
        public void Demo2_AfterCSharp14()
        {
            // ================================================================
            // AFTER C# 14: nameof works with unbound generic types!
            // You can now use List<> instead of List<int>
            // ================================================================

            output.WriteLine("▶ AFTER C# 14: Unbound Generic Types Supported");
            output.WriteLine("───────────────────────────────────────────────");
            output.WriteLine("");

            // Unbound generic types
            string listName = nameof(List<>);
            output.WriteLine($"Result: \"{listName}\"");
            output.WriteLine("");

            string dictName = nameof(Dictionary<,>);
            output.WriteLine($"Result: \"{dictName}\"");
            output.WriteLine("");

            string tupleName = nameof(ValueTuple<,,,>);
            output.WriteLine($"Result: \"{tupleName}\"");
            output.WriteLine("");

            // Comparison: both give the same result now!
            string closedGeneric = nameof(List<int>);
            string openGeneric = nameof(List<>);
            output.WriteLine($"nameof(List<int>) = \"{closedGeneric}\"");
            output.WriteLine($"nameof(List<>)    = \"{openGeneric}\"");
            output.WriteLine("");

            Assert.Equal("List", listName);
            Assert.Equal("Dictionary", dictName);
            Assert.Equal("ValueTuple", tupleName);
            Assert.Equal(closedGeneric, openGeneric);
        }
    }
}
