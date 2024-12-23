using System.Reflection;
using System.Runtime.Loader;
using MiniTest;

namespace MiniTestRunner
{
    public class Program
    {
        private static int Priority(MethodInfo m)
        {
            var p = m.GetCustomAttribute<PriorityAttribute>();
            return p != null ? p.Priority : 0;
        }


        static void Main(string[] args)
        {
            //Console.WriteLine("Hello, World!");

            int ttests = 0;
            int tpassed = 0;
            int tfailed = 0;

            if (args.Length == 0) { Console.WriteLine($"Usage: MiniTestRunner path/to/test-assembly1.dll path/to/test-assembly2.dll"); }

            foreach(string arg in args)
            {
                var context = new AssemblyLoadContext("", true);

                    var assembly = context.LoadFromAssemblyPath(arg);
                    var classes = new List<Type>();

                    foreach(var a in assembly.GetTypes()) 
                    {
                    if (a.IsDefined(typeof(TestClassAttribute), inherit: false))
                    {
                        classes.Add(a);
                    }
                }


                foreach(Type cl in classes)
                {
                    if(cl.GetConstructor(Type.EmptyTypes) == null)
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine("WARNING: ");
                        Console.ResetColor();
                        Console.WriteLine($"The class {cl.Name} doesn't have a parametereless constructor");
                        continue;
                    }
                    Console.WriteLine($"Running tests from class {cl.FullName}...");

                    var methods = cl.GetMethods()
                        .Where(m => m.IsDefined(typeof(TestMethodAttribute)))
                        .OrderBy(m => Priority(m))
                        .ThenBy(m => m.Name)
                        .ToList();

                    if (!methods.Any())
                    {
                        Warning("No test methods found in class.", cl.Name);
                        continue;
                    }


                    var beforeeach = cl.GetMethods()
                        .Where(m => m.IsDefined(typeof(BeforeEachAttribute)))
                        .OrderBy(m => m.Name);
                    var aftereach = cl.GetMethods()
                        .Where(m => m.IsDefined(typeof(AfterEachAttribute)))
                        .OrderBy(m => m.Name);

                    int passed = 0;
                    int failed = 0;

                    foreach(var method in methods)
                    {
                        var datarows = method.GetCustomAttributes(typeof(DataRowAttribute));

                        var description = method.GetCustomAttribute(typeof(DescriptionAttribute));

                        if (datarows.Any())// if there is something in datarows
                        {


                            foreach (var datarow in datarows)
                            {
                                //var data = new (object[])datarow;

                                //object[] param = new object[] { datarow };

                                var dataRowAttribute = datarow as DataRowAttribute;
                                if (dataRowAttribute == null) continue;

                                object[] param = dataRowAttribute.Data;


                                if (param.Length != method.GetParameters().Length)
                                {
                                    Warning($"Number or required parameteres and given parameteres is different.", method.Name);
                                    ////    OUTPUT WARNING 
                                    continue;
                                }

                                var instance = Activator.CreateInstance(cl);

                                try
                                {
                                    foreach (var b in beforeeach)
                                    {
                                        b?.Invoke(instance, null);
                                    }

                                    if(description != null) {
                                        var d = description as DescriptionAttribute;
                                        Console.WriteLine(d.Description);
                                    }

                                    method.Invoke(instance, param);
                                    passed++;
                                    Passed(method.Name);
                                    ///////OUTPUT
                                }
                                /*                                catch (Exception ex)
                                                                {
                                                                    failed++;
                                                                    Failed(method.Name, ex.Message);
                                                                    /////OUTPUT
                                                                }*/
                                catch (TargetInvocationException tie)
                                {
                                    failed++;
                                    Failed(method.Name, tie.InnerException?.Message ?? "Unknown failure");
                                }
                                catch (Exception ex)
                                {
                                    Warning($"Unhandled exception during test execution: {ex.Message}", method.Name);
                                }

                                finally
                                {
                                    foreach (var b in aftereach)
                                    {
                                        b?.Invoke(instance, null);
                                    }
                                }
                            }



                        }
                        else { //if there are no datarows
                            if (method.GetParameters().Length == 0)
                            {
                                var instance = Activator.CreateInstance(cl);
                                try
                                {
                                    foreach(var b in beforeeach)
                                    {
                                        b?.Invoke(instance, null);
                                    }

                                    if (description != null)
                                    {
                                        var d = description as DescriptionAttribute;
                                        Console.WriteLine(d.Description);
                                    }
                                    method.Invoke(instance, null);
                                    passed++;
                                    Passed(method.Name);
                                }
                                /*                  catch (Exception ex)
                                                  {
                                                      failed++;
                                                      /////OUTPUT
                                                      Failed(method.Name, ex.Message);
                                                  }*/
                                catch (TargetInvocationException tie)
                                {
                                    failed++;
                                    Failed(method.Name, tie.InnerException?.Message ?? "Unknown failure");
                                }
                                catch (Exception ex)
                                {
                                    Warning($"Unhandled exception during test execution: {ex.Message}", method.Name);
                                }

                                finally
                                {
                                    foreach(var b in aftereach)
                                    {
                                        b?.Invoke(instance, null);
                                    }
                                }
                            }
                            else // if there are no datarows but method require them
                            {
                                /*                                Console.ForegroundColor = ConsoleColor.Yellow;
                                                                Console.WriteLine("WARNING: ");
                                                                Console.ResetColor();*/
                                Warning("Skipped method. Method requires parameteres but there are no given.", method.Name);
                            }

                        }



                    }

                    tpassed += passed;
                    tfailed += failed;
                    ttests = ttests + passed + failed;


                    Console.WriteLine("******************************");
                    Console.WriteLine($"* Tests passed: {passed} / {passed + failed}");
                    Console.WriteLine($"* Failed:       {failed}");
                    Console.WriteLine("******************************");
                    Console.WriteLine("################################################################################\n");

                }


                var fName = Path.GetFileNameWithoutExtension(arg);
                Console.WriteLine($"Summary of running tests from {fName}:");
                Console.WriteLine($"******************************");
                Console.WriteLine($"* Test passed:    {tpassed} / {ttests}");
                Console.WriteLine($"* Failed:          {tfailed}");
                Console.WriteLine($"******************************");



            }
        }



        public static void Warning(string message, string test)
        {

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"Warning: {test} : {message}\n");
            Console.ResetColor();
        }

        public static void Passed(string test)
        {
            Console.WriteLine($"{test} : ");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"PASSED\n");
            Console.ResetColor();
        }

        public static void Failed(string test, string message)
        {
            Console.WriteLine($"{test}\n {message} : ");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"FAILED\n");
            Console.ResetColor();
        }


    }
}
