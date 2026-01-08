using Xunit.Abstractions;

namespace CSharp14
{
    internal class ExplicitBackingField
    {
        private string _msg;
        public string Message
        {
            get => _msg;
            set => _msg = value ?? throw new ArgumentNullException(nameof(value));
        }

    }

    internal class ImplicitBackingField
    {
        public string Message
        {
            get;
            set => field = value ?? throw new ArgumentNullException(nameof(value));
        }
    }

    public class FieldKeywordTests(ITestOutputHelper output)
    {
        [Fact]
        public void Demo1()
        {
            var explicitBackingField = new ExplicitBackingField();
            explicitBackingField.Message = "Hello, Explicit!";
            output.WriteLine(explicitBackingField.Message);

            var implicitBackingField = new ImplicitBackingField();
            implicitBackingField.Message = "Hello, Implicit!";
            output.WriteLine(implicitBackingField.Message);
        }
    }
}
