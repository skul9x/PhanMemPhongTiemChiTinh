using System;
using System.CodeDom.Compiler;
using System.Collections.Specialized;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using SubSonic.Utilities;

namespace SubSonic
{
	/// <summary>
	/// Summary for the TurboCompiler class
	/// </summary>
	// Token: 0x02000066 RID: 102
	public class TurboCompiler
	{
		/// <summary>
		/// Gets the templates.
		/// </summary>
		/// <value>The templates.</value>
		// Token: 0x17000102 RID: 258
		// (get) Token: 0x06000546 RID: 1350 RVA: 0x0001A280 File Offset: 0x00018480
		public TurboTemplateCollection Templates
		{
			get
			{
				return this.templates;
			}
		}

		/// <summary>
		/// Gets the code provider.
		/// </summary>
		/// <value>The code provider.</value>
		// Token: 0x17000103 RID: 259
		// (get) Token: 0x06000547 RID: 1351 RVA: 0x0001A288 File Offset: 0x00018488
		private CodeDomProvider CodeProvider
		{
			get
			{
				if (this.codeProvider == null)
				{
					this.codeProvider = this.Language.CreateCodeProvider();
				}
				return this.codeProvider;
			}
		}

		/// <summary>
		/// Gets the code compiler parameters.
		/// </summary>
		/// <value>The code compiler parameters.</value>
		// Token: 0x17000104 RID: 260
		// (get) Token: 0x06000548 RID: 1352 RVA: 0x0001A2AC File Offset: 0x000184AC
		private CompilerParameters CodeCompilerParameters
		{
			get
			{
				if (this.codeCompilerParameters == null)
				{
					this.codeCompilerParameters = new CompilerParameters();
					this.codeCompilerParameters.CompilerOptions = "/target:library";
					this.codeCompilerParameters.GenerateExecutable = false;
					this.codeCompilerParameters.GenerateInMemory = true;
					this.codeCompilerParameters.IncludeDebugInformation = false;
					this.codeCompilerParameters.ReferencedAssemblies.Add("mscorlib.dll");
					foreach (string value in this.References)
					{
						this.codeCompilerParameters.ReferencedAssemblies.Add(value);
					}
				}
				return this.codeCompilerParameters;
			}
		}

		/// <summary>
		/// Adds the template.
		/// </summary>
		/// <param name="template">The template.</param>
		// Token: 0x06000549 RID: 1353 RVA: 0x0001A374 File Offset: 0x00018574
		public void AddTemplate(TurboTemplate template)
		{
			if (template != null)
			{
				if (this.templates.Count == 0)
				{
					this.References = template.References;
					this.Language = template.CompileLanguage;
				}
				template.EntryPoint = "Render";
				template.GeneratedRenderType = "Parser" + this.Templates.Count;
				template.TemplateText = Utility.FastReplace(template.TemplateText, "#TEMPLATENUMBER#", this.Templates.Count.ToString(), StringComparison.InvariantCultureIgnoreCase);
				this.templates.Add(template);
			}
		}

		/// <summary>
		/// Resets this instance.
		/// </summary>
		// Token: 0x0600054A RID: 1354 RVA: 0x0001A40D File Offset: 0x0001860D
		public void Reset()
		{
			this.templates.Clear();
		}

		/// <summary>
		/// Runs the and execute.
		/// </summary>
		/// <param name="sourceCode">The source code.</param>
		/// <param name="methodName">Name of the method.</param>
		// Token: 0x0600054B RID: 1355 RVA: 0x0001A41A File Offset: 0x0001861A
		public void RunAndExecute(string sourceCode, string methodName)
		{
		}

		/// <summary>
		/// Runs the and execute.
		/// </summary>
		/// <param name="sourceCode">The source code.</param>
		// Token: 0x0600054C RID: 1356 RVA: 0x0001A41C File Offset: 0x0001861C
		public void RunAndExecute(string sourceCode)
		{
			this.RunAndExecute(sourceCode, "Main");
		}

		/// <summary>
		/// Runs this instance.
		/// </summary>
		// Token: 0x0600054D RID: 1357 RVA: 0x0001A42C File Offset: 0x0001862C
		public void Run()
		{
			int count = this.Templates.Count;
			if (count > 0)
			{
				this.ClearErrorMessages();
				string[] array = new string[count];
				for (int i = 0; i < count; i++)
				{
					array[i] = this.Templates[i].TemplateText;
				}
				Utility.WriteTrace("Compiling assembly...");
				CompilerResults compilerResults = this.CodeProvider.CompileAssemblyFromSource(this.CodeCompilerParameters, array);
				Utility.WriteTrace("Done!");
				if (compilerResults.Errors.Count > 0 || compilerResults.CompiledAssembly == null)
				{
					if (compilerResults.Errors.Count > 0)
					{
						foreach (object obj in compilerResults.Errors)
						{
							CompilerError compilerError = (CompilerError)obj;
							this.LogErrorMessages("Compile Error: " + compilerError.ErrorText);
						}
					}
					if (compilerResults.CompiledAssembly == null)
					{
						Utility.WriteTrace("Error generating template code: This usually indicates an error in template itself, such as use of reserved words. Detail: " + this.errMsg);
						string message = "Error generating template code: This usually indicates an error in template itself, such as use of reserved words. Detail: " + Environment.NewLine + this.errMsg;
						throw new Exception(message);
					}
					return;
				}
				else
				{
					Utility.WriteTrace("Extracting code from assembly and scrubbing output...");
					this.CallEntry(compilerResults.CompiledAssembly);
					Utility.WriteTrace("Done!");
				}
			}
		}

		/// <summary>
		/// Scrubs the output.
		/// </summary>
		/// <param name="result">The result.</param>
		/// <param name="language">The language.</param>
		/// <returns></returns>
		// Token: 0x0600054E RID: 1358 RVA: 0x0001A588 File Offset: 0x00018788
		private static string ScrubOutput(string result, ICodeLanguage language)
		{
			if (!string.IsNullOrEmpty(result))
			{
				result = TurboCompiler.regLineFix.Replace(result, "\r\n");
				if (language is CSharpCodeLanguage)
				{
					result = TurboCompiler.regNamespace.Replace(result, "\r\nnamespace");
					result = Utility.FastReplace(result, "public class ", "\r\npublic class ", StringComparison.InvariantCulture);
				}
				else
				{
					result = Utility.FastReplace(result, "Public Class ", "\r\nPublic Class ", StringComparison.InvariantCulture);
				}
				result = Utility.FastReplace(result, "[<]", "<", StringComparison.InvariantCultureIgnoreCase);
				result = Utility.FastReplace(result, "[>]", ">", StringComparison.InvariantCultureIgnoreCase);
			}
			return result;
		}

		/// <summary>
		/// Calls the entry.
		/// </summary>
		/// <param name="assembly">The assembly.</param>
		// Token: 0x0600054F RID: 1359 RVA: 0x0001A618 File Offset: 0x00018818
		private void CallEntry(Assembly assembly)
		{
			int count = this.Templates.Count;
			Module module = assembly.GetModules(false)[0];
			for (int i = 0; i < count; i++)
			{
				Type type = module.GetType(this.Templates[i].GeneratedRenderType);
				if (type != null)
				{
					MethodInfo method = type.GetMethod(this.Templates[i].EntryPoint, BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
					if (method != null)
					{
						StringBuilder stringBuilder = new StringBuilder();
						string message = string.Format("Successfully generated {0}", this.Templates[i].TemplateName);
						if (this.Templates[i].AddUsingBlock)
						{
							Utility.WriteTrace("Adding Custom Using Blocks");
							stringBuilder.Append(this.Templates[i].RenderLanguage.DefaultUsingStatements);
							stringBuilder.Append(this.Templates[i].CustomUsingBlock);
						}
						try
						{
							stringBuilder.Append((string)method.Invoke(null, null));
						}
						catch (Exception ex)
						{
							message = "An Exception occured in template " + this.Templates[i].TemplateName + ": " + ex.Message;
						}
						this.Templates[i].FinalCode = TurboCompiler.ScrubOutput(stringBuilder.ToString(), this.Templates[i].RenderLanguage);
						Utility.WriteTrace(message);
					}
				}
			}
		}

		/// <summary>
		/// Logs the error messages.
		/// </summary>
		/// <param name="customMessage">The custom message.</param>
		// Token: 0x06000550 RID: 1360 RVA: 0x0001A790 File Offset: 0x00018990
		internal void LogErrorMessages(string customMessage)
		{
			this.LogErrorMessages(customMessage, null);
		}

		/// <summary>
		/// Logs the error messages.
		/// </summary>
		/// <param name="customMessage">The custom message.</param>
		/// <param name="ex">The ex.</param>
		// Token: 0x06000551 RID: 1361 RVA: 0x0001A79C File Offset: 0x0001899C
		internal void LogErrorMessages(string customMessage, Exception ex)
		{
			this.errMsg.Append("\r\n").Append(customMessage).Append(Environment.NewLine);
			while (ex != null)
			{
				this.errMsg.Append("\t").Append(ex.Message).Append(Environment.NewLine);
				ex = ex.InnerException;
			}
		}

		/// <summary>
		/// Clears the error messages.
		/// </summary>
		// Token: 0x06000552 RID: 1362 RVA: 0x0001A7FD File Offset: 0x000189FD
		internal void ClearErrorMessages()
		{
			this.errMsg.Remove(0, this.errMsg.Length);
		}

		// Token: 0x040002CB RID: 715
		private static readonly Regex regLineFix = new Regex("[\\r\\n]+", RegexOptions.Compiled);

		// Token: 0x040002CC RID: 716
		private static readonly Regex regNamespace = new Regex("^\\bnamespace\\b", RegexOptions.Compiled);

		// Token: 0x040002CD RID: 717
		private readonly TurboTemplateCollection templates = new TurboTemplateCollection();

		// Token: 0x040002CE RID: 718
		private CompilerParameters codeCompilerParameters;

		// Token: 0x040002CF RID: 719
		private CodeDomProvider codeProvider;

		// Token: 0x040002D0 RID: 720
		internal StringBuilder errMsg = new StringBuilder();

		// Token: 0x040002D1 RID: 721
		internal ICodeLanguage Language = new CSharpCodeLanguage();

		// Token: 0x040002D2 RID: 722
		internal StringCollection References = new StringCollection();
	}
}
