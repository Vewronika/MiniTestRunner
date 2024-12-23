using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace MiniTest
{
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
    public class TestClassAttribute : Attribute // Marks a class as a container for test methods
    {
        //public virtual TestMethodAttribute? GetTestMethodAttribute(TestMethodAttribute? testMethodAttribute) { return testMethodAttribute; }
    }

    [AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
    public class TestMethodAttribute : Attribute  //marks a method as a unit test to be executed.
    { 

    }

    [AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
    public class BeforeEachAttribute : Attribute // defines a method to be executed before each test method.
    {

    }

    [AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
    public class AfterEachAttribute : Attribute // defines a method to be executed after each test method.
    {

    }

    [AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
    public class PriorityAttribute : Attribute // sets a priority (integer) for test prioritization, with lower numerical values indicating higher priority.
    {
        public int Priority { get; }
        public PriorityAttribute(int priority) { Priority = priority; }
    }

    [AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
    public class DataRowAttribute : Attribute // enables parameterized testing by supplying data to test methods.
                                                //• it should accept an array of objects (object?[]) representing test data.
                                                //• optionally takes a string parameter that documents the test data set.
    {
        public object[] Data {  get; }
        public string? Description { get; set; }

        public DataRowAttribute(params object[] data)
        {
            Data = data;
        }
    }

    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, AllowMultiple = false)]
    public class DescriptionAttribute : Attribute // allows the inclusion of additional description to a test or a test class.
    {
        public string Description;
        public DescriptionAttribute(string description) { Description = description; }
    }


    public class AssertionException : Exception
    {
        public AssertionException(string message) : base(message) { }
    }


    public static class Assert
    {
        public static void ThrowsException<TException>(Action action, string message = "") where TException : Exception
        {
            try
            {
                action();
                throw new AssertionException($"Expected exception type:<{typeof(TException)}> but no exception was thrown. {message}");

            }
            catch (Exception ex)
            {
                if (ex is TException)
                { return; }
                throw new AssertionException($"Expected exception type:<{typeof(TException)}>. Actual exception type:<{ex.GetType()}>. {message}");
                
            }
        }

        public static void AreEqual<T>(T? expected, T? actual, string message = "")
        {
            if(!EqualityComparer<T>.Default.Equals(expected, actual))
            {
                throw new AssertionException($"Expected: {expected?.ToString() ?? "null"}. Actual: {actual?.ToString() ?? "null"}. {message}");
            }
        }

        public static void AreNotEqual<T>(T? notExpected, T? actual, string message = "")
        {
            if(EqualityComparer<T>.Default.Equals(notExpected, actual))
            {
                throw new AssertionException($"Expected any value except: {notExpected?.ToString() ?? "null"}. Actual: {actual?.ToString() ?? "null"}. {message}");
            }
        }

        public static void IsTrue(bool condition, string message = "")
        {
            if (!condition)
            {
                throw new AssertionException(message);
            }
        }


        public static void IsFalse(bool condition, string message = "")
        {
            if(condition)
            {
                throw new AssertionException(message);
            }
        }


        public static void Fail(string message = "")
        {
            throw new AssertionException(message);
        }

    }
}
