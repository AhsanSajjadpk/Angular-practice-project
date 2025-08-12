using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Microsoft.CSharp;

namespace BL_DLL.GeneralFunctions
{
    public static class clsRuntimeCodeExecutor
    {
        public static bool ExecuteCode(SortedList sl, string userCode)
        {
            bool result = false;

            var code = new StringBuilder();
            code.AppendLine("using System;");
            code.AppendLine("using System.Collections;");
            code.AppendLine("public class RuntimeClass");
            code.AppendLine("{");
            code.AppendLine("    public bool GetData(SortedList pSL)");
            code.AppendLine("    {");
            code.AppendLine("        " + userCode); // C# code body from input
            code.AppendLine("    }");
            code.AppendLine("}");

            var csharpProvider = new CSharpCodeProvider();
            var compilerParams = new CompilerParameters
            {
                GenerateInMemory = true,
                GenerateExecutable = false
            };

            compilerParams.ReferencedAssemblies.Add("System.dll");

            CompilerResults results = csharpProvider.CompileAssemblyFromSource(compilerParams, code.ToString());

            if (results.Errors.HasErrors)
            {
                foreach (CompilerError error in results.Errors)
                {
                    Console.WriteLine("Compile error: " + error);
                }
                return false;
            }

            object obj = results.CompiledAssembly.CreateInstance("RuntimeClass");

            if (obj != null)
            {
                MethodInfo method = obj.GetType().GetMethod("GetData");
                if (method != null)
                {
                    object[] args = { sl };
                    object returnValue = method.Invoke(obj, args);
                    result = Convert.ToBoolean(returnValue);
                }
            }

            return result;
        }
    }
}
