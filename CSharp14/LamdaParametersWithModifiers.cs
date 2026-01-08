using Xunit.Abstractions;

namespace CSharp14
{
    /* ============================================================================
     * SIMPLE LAMBDA PARAMETERS WITH MODIFIERS - C# 14 Feature
     * ============================================================================
     * Now in C# 14, lambda expressions can include parameters with modifiers.
     * You can add parameter modifiers, such as scoped, ref, in, out, or ref readonly 
     * to lambda expression parameters without specifying the parameter type.
   
    // ============================================================================
     */
    public class LamdaParametersWithModifiers(ITestOutputHelper output)
    {
        // Delegate definitions for testing
        delegate bool TryParse<T>(string text, out T result);
        delegate void ModifyValue(ref int value);

        [Fact]
        public void Demo1_BeforeCSharp14()
        {
            // ================================================================
            // BEFORE C# 14: Must specify types with modifiers
            // ================================================================

            // 'out' modifier - MUST specify types
            output.WriteLine("// Before C# 14:");
            output.WriteLine("TryParse<int> parse = (string text, out int result) =>");
            output.WriteLine("    int.TryParse(text, out result);");
            output.WriteLine("");

            TryParse<int> parse = (string text, out int result) =>
                int.TryParse(text, out result);
            
            parse("42", out int value);
            output.WriteLine($"parse(\"42\", out value) => value = {value}");
            output.WriteLine("");

            // 'ref' modifier - MUST specify types
            output.WriteLine("ModifyValue increment = (ref int x) => x++;");
            ModifyValue increment = (ref int x) => x++;
            
            int num = 5;
            increment(ref num);
            output.WriteLine($"After increment(ref 5) => {num}");
        }

        [Fact]
        public void Demo2_AfterCSharp14()
        {
            // ================================================================
            // AFTER C# 14: Types inferred from delegate signature
            // ================================================================

            // 'out' modifier - types inferred!
            output.WriteLine("// After C# 14:");
            output.WriteLine("TryParse<int> parse = (text, out result) =>");
            output.WriteLine("    int.TryParse(text, out result);");
            output.WriteLine("");

            TryParse<int> parse = (text, out result) => 
                int.TryParse(text, out result);
            
            parse("123", out int value1);
            parse("hello", out int value2);
            output.WriteLine($"parse(\"123\")   => value = {value1}");
            output.WriteLine($"parse(\"hello\") => value = {value2}");
            output.WriteLine("");

            // 'ref' modifier - types inferred!
            output.WriteLine("ModifyValue increment = (ref x) => x++;");
            ModifyValue increment = (ref x) => x++;
            
            int num = 10;
            increment(ref num);
            output.WriteLine($"After increment(ref 10) => {num}");
        }
    }
}
