using System;
using System.CodeDom;
using System.CodeDom.Compiler;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using CrystalDecisions.Shared;
using EnvDTE;
using Microsoft.VisualStudio;
using Microsoft.VisualStudio.Shell.Interop;

namespace CrystalDecisions.VSDesigner.CodeGen
{
	// Token: 0x0200000B RID: 11
	[Guid("D30236AB-E4EB-4AD4-A910-1B3EF625EF4E")]
	[ComVisible(true)]
	public class ReportCodeGenerator : BaseCodeGeneratorWithSite
	{
		// Token: 0x06000054 RID: 84 RVA: 0x00003ADC File Offset: 0x00002ADC
		public override byte[] GenerateCode(string inputFileName, string inputFileContent)
		{
			this.DoProjectWork();
			IVsGeneratorProgress codeGeneratorProgress = base.CodeGeneratorProgress;
			if (codeGeneratorProgress != null)
			{
				codeGeneratorProgress.Progress(0U, 100U);
			}
			StreamWriter streamWriter = new StreamWriter(new MemoryStream(), Encoding.UTF8);
			CodeDomProvider codeProvider = this.CodeProvider;
			if (codeProvider == null)
			{
				string @string = VSShellSys.GetString("IDS_RPTCODEGEN_NOGENERATOR");
				this.GeneratorErrorCallback(false, 1, @string, 0, 0);
				throw new CrystalReportsException(@string);
			}
			try
			{
				CodeCompileUnit codeCompileUnit = new CodeCompileUnit();
				CodeNamespace codeNamespace = new CodeNamespace(base.FileNameSpace);
				codeCompileUnit.Namespaces.Add(codeNamespace);
				this.WriteImports(codeNamespace);
				ICodeGenerator codeGenerator = codeProvider.CreateGenerator();
				ReportClassWriter reportClassWriter = null;
				CodeTypeDeclaration value = null;
				try
				{
					reportClassWriter = new ReportClassWriter(inputFileName, this.GetResourceNamespace());
					value = reportClassWriter.WriteClass();
				}
				finally
				{
					if (reportClassWriter != null)
					{
						reportClassWriter.Dispose();
						reportClassWriter = null;
					}
				}
				codeNamespace.Types.Add(value);
				if (codeGeneratorProgress != null)
				{
					codeGeneratorProgress.Progress(33U, 100U);
				}
				CachedReportClassWriter cachedReportClassWriter = new CachedReportClassWriter(inputFileName);
				CodeTypeDeclaration value2 = cachedReportClassWriter.WriteClass();
				codeNamespace.Types.Add(value2);
				if (codeGeneratorProgress != null)
				{
					codeGeneratorProgress.Progress(67U, 100U);
				}
				CodeGeneratorOptions codeGeneratorOptions = new CodeGeneratorOptions();
				codeGeneratorOptions.BlankLinesBetweenMembers = true;
				try
				{
					codeGenerator.GenerateCodeFromCompileUnit(codeCompileUnit, streamWriter, codeGeneratorOptions);
				}
				finally
				{
					streamWriter.Flush();
				}
			}
			catch (Exception ex)
			{
				string string2 = VSShellSys.GetString("IDS_RPTCODEGEN_CODEGENFAILED");
				string message = string.Format(string2, base.GetType().Name, ex.ToString());
				this.GeneratorErrorCallback(false, 1, message, 0, 0);
				return new byte[0];
			}
			catch
			{
				string string2 = VSShellSys.GetString("IDS_RPTCODEGEN_CODEGENFAILED");
				string message = string.Format(string2, base.GetType().Name, "Non-CLS Exception");
				this.GeneratorErrorCallback(false, 1, message, 0, 0);
				return new byte[0];
			}
			if (codeGeneratorProgress != null)
			{
				codeGeneratorProgress.Progress(100U, 100U);
			}
			MemoryStream memoryStream = (MemoryStream)streamWriter.BaseStream;
			return memoryStream.ToArray();
		}

		// Token: 0x06000055 RID: 85 RVA: 0x00003D3C File Offset: 0x00002D3C
		public byte[] GenerateCodeInternal(string inputFileName, string sCodeNamespace, ICodeGenerator codeGen)
		{
			StreamWriter streamWriter = new StreamWriter(new MemoryStream(), Encoding.UTF8);
			try
			{
				CodeCompileUnit codeCompileUnit = new CodeCompileUnit();
				CodeNamespace codeNamespace = new CodeNamespace(sCodeNamespace);
				codeCompileUnit.Namespaces.Add(codeNamespace);
				this.WriteImports(codeNamespace);
				ReportClassWriter reportClassWriter = null;
				CodeTypeDeclaration value = null;
				try
				{
					reportClassWriter = new ReportClassWriter(inputFileName);
					value = reportClassWriter.WriteClass();
				}
				finally
				{
					if (reportClassWriter != null)
					{
						reportClassWriter.Dispose();
						reportClassWriter = null;
					}
				}
				codeNamespace.Types.Add(value);
				CachedReportClassWriter cachedReportClassWriter = new CachedReportClassWriter(inputFileName);
				CodeTypeDeclaration value2 = cachedReportClassWriter.WriteClass();
				codeNamespace.Types.Add(value2);
				CodeGeneratorOptions codeGeneratorOptions = new CodeGeneratorOptions();
				codeGeneratorOptions.BlankLinesBetweenMembers = true;
				try
				{
					codeGen.GenerateCodeFromCompileUnit(codeCompileUnit, streamWriter, codeGeneratorOptions);
				}
				finally
				{
					streamWriter.Flush();
				}
			}
			catch (Exception ex)
			{
				string @string = VSShellSys.GetString("IDS_RPTCODEGEN_CODEGENFAILED");
				string message = string.Format(@string, base.GetType().Name, ex.ToString());
				throw new CrystalReportsException(message, ex);
			}
			catch
			{
				string @string = VSShellSys.GetString("IDS_RPTCODEGEN_CODEGENFAILED");
				string message = string.Format(@string, base.GetType().Name, "Non-CLS Exception");
				throw new CrystalReportsException(message);
			}
			MemoryStream memoryStream = (MemoryStream)streamWriter.BaseStream;
			return memoryStream.ToArray();
		}

		// Token: 0x06000056 RID: 86 RVA: 0x00003EC0 File Offset: 0x00002EC0
		private void DoProjectWork()
		{
			object service = base.GetService(typeof(ProjectItem));
			if (service != null)
			{
				base.AddReferenceDLLToProject(this.m_projectReferences);
				this.AddStartupService();
			}
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00003F04 File Offset: 0x00002F04
		private void AddStartupService()
		{
			IVsHierarchy vsHierarchy = this.GetVsHierarchy();
			if (vsHierarchy != null)
			{
				object obj = new object();
				int property = vsHierarchy.GetProperty(4294967294U, -2040, ref obj);
				if (ErrorHandler.Failed(property))
				{
					throw new COMException(string.Empty, property);
				}
				IVsProjectStartupServices vsProjectStartupServices = obj as IVsProjectStartupServices;
				vsProjectStartupServices.AddStartupService(ref this.SID_SCRPackageVsWhidbey);
			}
		}

		// Token: 0x06000058 RID: 88 RVA: 0x00003F74 File Offset: 0x00002F74
		private IVsHierarchy GetVsHierarchy()
		{
			object service = base.GetService(typeof(IVsHierarchy));
			return service as IVsHierarchy;
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00003FA0 File Offset: 0x00002FA0
		private string GetResourceNamespace()
		{
			object service = base.GetService(typeof(ProjectItem));
			ProjectItem projectItem = (ProjectItem)service;
			Project containingProject = projectItem.ContainingProject;
			string text = (string)containingProject.Properties.Item("RootNamespace").Value;
			bool flag = string.Compare(containingProject.Kind, GenerateReportCodeHandler.LANGUAGE_VB, true) == 0;
			string directoryName = Path.GetDirectoryName(containingProject.FullName);
			string text2 = string.Empty;
			if (projectItem.Collection.Parent is ProjectItem)
			{
				ProjectItem projectItem2 = (ProjectItem)projectItem.Collection.Parent;
				text2 = projectItem2.Properties.Item("FullPath").Value.ToString();
				text2 = text2.Substring(directoryName.Length);
				if (text2.StartsWith(Path.DirectorySeparatorChar.ToString()))
				{
					text2 = text2.Substring(1);
				}
				if (text2.EndsWith(Path.DirectorySeparatorChar.ToString()))
				{
					text2 = text2.Substring(0, text2.Length - 1);
				}
			}
			string result = string.Empty;
			if (flag)
			{
				if (!text.Equals(string.Empty))
				{
					result = text + ".";
				}
			}
			else if (!text.Equals(string.Empty) && !text2.Equals(string.Empty))
			{
				result = text + "." + text2.Replace(Path.DirectorySeparatorChar, '.') + ".";
			}
			else if (!text.Equals(string.Empty) || !text2.Equals(string.Empty))
			{
				result = text + text2.Replace(Path.DirectorySeparatorChar, '.') + ".";
			}
			return result;
		}

		// Token: 0x0600005A RID: 90 RVA: 0x000041B0 File Offset: 0x000031B0
		private void WriteImports(CodeNamespace cgenNamespace)
		{
			cgenNamespace.Imports.AddRange(new CodeNamespaceImport[]
			{
				new CodeNamespaceImport("System"),
				new CodeNamespaceImport("System.ComponentModel"),
				new CodeNamespaceImport("CrystalDecisions.Shared"),
				new CodeNamespaceImport("CrystalDecisions.ReportSource"),
				new CodeNamespaceImport("CrystalDecisions.CrystalReports.Engine")
			});
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00004214 File Offset: 0x00003214
		internal static string MakeClassName(string sFilePath)
		{
			string text = Path.GetFileName(sFilePath);
			text = Path.ChangeExtension(text, null);
			string text2 = ReportClassWriter.MakeLegalIdentifier(text);
			if (text2.Length < 1)
			{
				text = "Crystal_Report1";
			}
			else if (char.IsDigit(text2[0]))
			{
				text = "Crystal_Report1" + text2;
			}
			else
			{
				text = text2;
				if (ReportCodeGenerator.isKeyword(text))
				{
					text += "_rpt";
				}
			}
			return text;
		}

		// Token: 0x0600005C RID: 92 RVA: 0x00004298 File Offset: 0x00003298
		protected static string[] getKeywords()
		{
			return new string[]
			{
				"abstract",
				"as",
				"base",
				"bool",
				"break",
				"byte",
				"case",
				"catch",
				"char",
				"checked",
				"class",
				"const",
				"continue",
				"decimal",
				"default",
				"delegate",
				"do",
				"double",
				"else",
				"enum",
				"event",
				"explicit",
				"extern",
				"false",
				"finally",
				"fixed",
				"float",
				"for",
				"foreach",
				"goto",
				"if",
				"implicit",
				"in",
				"int",
				"interface",
				"internal",
				"is",
				"lock",
				"long",
				"namespace",
				"new",
				"null",
				"object",
				"operator",
				"out",
				"override",
				"params",
				"private",
				"protected",
				"public",
				"readonly",
				"ref",
				"return",
				"sbyte",
				"sealed",
				"short",
				"sizeof",
				"stackalloc",
				"static",
				"string",
				"struct",
				"switch",
				"this",
				"throw",
				"true",
				"try",
				"typeof",
				"uint",
				"ulong",
				"unchecked",
				"unsafe",
				"ushort",
				"using",
				"virtual",
				"void",
				"while",
				"As",
				"Binary",
				"ByRef",
				"ByVal",
				"Date",
				"Else",
				"Empty",
				"Error",
				"FALSE",
				"For",
				"Friend",
				"Get",
				"Input",
				"Is",
				"Len",
				"Let",
				"Lock",
				"Me",
				"Mid",
				"New",
				"Next",
				"Nothing",
				"Null",
				"On",
				"Option",
				"Optional",
				"ParamArray",
				"Print",
				"Private",
				"Property",
				"Public",
				"Resume",
				"Seek",
				"Set",
				"Static",
				"Step",
				"String",
				"Then",
				"Time",
				"To",
				"TRUE",
				"WithEvents"
			};
		}

		// Token: 0x0600005D RID: 93 RVA: 0x000046D4 File Offset: 0x000036D4
		protected static bool isKeyword(string s)
		{
			string[] keywords = ReportCodeGenerator.getKeywords();
			int num = keywords.Length;
			for (int i = 0; i < num; i++)
			{
				if (string.Compare(s, keywords[i], false) == 0)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x040000E8 RID: 232
		protected Guid SID_SCRPackage2 = new Guid("CF845C55-C321-4742-B673-E6212D061ED9");

		// Token: 0x040000E9 RID: 233
		protected Guid SID_SCRPackage10 = new Guid("4EAA3B86-4D1F-4c77-8307-CC890871735B");

		// Token: 0x040000EA RID: 234
		protected Guid SID_SCRPackageVsWhidbey = new Guid("967B4E0D-AD0C-4609-AB67-0FA40C0206D8");

		// Token: 0x040000EB RID: 235
		protected Guid SID_SOleComponentUIManager = new Guid("5efc7974-14bc-11cf-9b2b-00aa00573819");

		// Token: 0x040000EC RID: 236
		public static readonly string REPORT_EXTENSION = ".rpt";

		// Token: 0x040000ED RID: 237
		private string[] m_projectReferences = new string[]
		{
			"CrystalDecisions.Shared, Version=10.5.3700.0, Culture=neutral, PublicKeyToken=692FBEA5521E1304",
			"CrystalDecisions.ReportSource, Version=10.5.3700.0, Culture=neutral, PublicKeyToken=692FBEA5521E1304",
			"CrystalDecisions.CrystalReports.Engine, Version=10.5.3700.0, Culture=neutral, PublicKeyToken=692FBEA5521E1304",
			"CrystalDecisions.Enterprise.InfoStore, Version=10.5.3700.0, Culture=neutral, PublicKeyToken=692FBEA5521E1304",
			"CrystalDecisions.Enterprise.Framework, Version=10.5.3700.0, Culture=neutral, PublicKeyToken=692FBEA5521E1304",
			"System.Drawing.dll"
		};
	}
}
