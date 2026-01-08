using Xunit.Abstractions;

namespace CSharp14
{
    /* ============================================================================
     * NULL-CONDITIONAL ASSIGNMENT - C# 14 Feature
     * ============================================================================
     * The null-conditional operators (?. and ?[]) can now be used on the LEFT side
     * of an assignment or compound assignment operator.
     * 
     * Before C# 14: Had to null-check before assigning to properties
     * After C# 14: Can use ?. directly in assignment (customer?.Name = value)
     * 
     * 🔗 Learn More:
     *    https://learn.microsoft.com/en-us/dotnet/csharp/whats-new/csharp-14#null-conditional-assignment
     * ============================================================================
     */

    public class NullConditionalAssignmentTests(ITestOutputHelper output)
    {
        [Fact]
        public void Demo1_BeforeCSharp14()
        {
            Customer? customer = GetCustomer(hasValue: true);

            if (customer is not null)
            {
                customer.Name = "Alice";
            }

            // When null, nothing happens
            Customer? nullCustomer = GetCustomer(hasValue: false);

            if (nullCustomer is not null)
            {
                nullCustomer.Name = "Bob";
            }

            Assert.Equal("Alice", customer.Name);
            Assert.Null(nullCustomer);
        }

        [Fact]
        public void Demo2_AfterCSharp14()
        {
            Customer? customer = GetCustomer(hasValue: true);

            customer?.Name = "Alice";
            output.WriteLine($"Result: customer.Name = \"{customer?.Name}\"");
            output.WriteLine("");

            // When null, assignment is simply skipped
            Customer? nullCustomer = GetCustomer(hasValue: false);
            
            nullCustomer?.Name = "Bob";
            output.WriteLine($"Result: {nullCustomer?.Name}\nCustomer is null, assignment safely skipped");
            output.WriteLine("");

            Assert.Equal("Alice", customer.Name);
            Assert.Null(nullCustomer);

        }

        // ================================================================
        // Helper Classes
        // ================================================================

        private class Customer
        {
            public string Name { get; set; } = string.Empty;
            public string Email { get; set; } = string.Empty;
        }
     
        // Helper methods
        private static Customer? GetCustomer(bool hasValue) => hasValue ? new Customer() : null;
    }
}
