using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using SubSonic.Sugar;
using SubSonic.Utilities;

namespace SubSonic
{
	/// <summary>
	/// Summary for the CodeService class
	/// </summary>
	// Token: 0x02000079 RID: 121
	public static class CodeService
	{
		/// <summary>
		/// Gets or sets the template directory.
		/// </summary>
		/// <value>The template directory.</value>
		// Token: 0x17000133 RID: 307
		// (get) Token: 0x060006D5 RID: 1749 RVA: 0x00022709 File Offset: 0x00020909
		// (set) Token: 0x060006D6 RID: 1750 RVA: 0x00022710 File Offset: 0x00020910
		public static string TemplateDirectory
		{
			get
			{
				return CodeService.templateDirectory;
			}
			set
			{
				CodeService.templateDirectory = value;
			}
		}

		/// <summary>
		/// Not currently used, but will be the basis for user defined templates. Please don't remove!
		/// </summary>
		/// <param name="templateFile">The template file.</param>
		/// <param name="values">The values.</param>
		/// <param name="language">The language.</param>
		/// <param name="provider">The provider.</param>
		/// <returns></returns>
		// Token: 0x060006D7 RID: 1751 RVA: 0x00022718 File Offset: 0x00020918
		public static string RunTemplate(string templateFile, NameValueCollection values, ICodeLanguage language, DataProvider provider)
		{
			string absolutePath = Path.Combine(CodeService.TemplateDirectory, templateFile);
			string text = Files.GetFileText(absolutePath);
			for (int i = 0; i < values.Count; i++)
			{
				text = text.Replace(values.GetKey(i), values.Get(i));
			}
			TurboTemplate turboTemplate = new TurboTemplate(text, language, provider);
			return turboTemplate.Render();
		}

		/// <summary>
		/// Builds the template.
		/// </summary>
		/// <param name="templateType">Type of the template.</param>
		/// <param name="values">The values.</param>
		/// <param name="language">The language.</param>
		/// <param name="provider">The provider.</param>
		/// <returns></returns>
		// Token: 0x060006D8 RID: 1752 RVA: 0x00022770 File Offset: 0x00020970
		public static TurboTemplate BuildTemplate(CodeService.TemplateType templateType, NameValueCollection values, ICodeLanguage language, DataProvider provider)
		{
			string text = CodeService.GetTemplateText(templateType, language);
			for (int i = 0; i < values.Count; i++)
			{
				text = text.Replace(values.GetKey(i), values.Get(i));
			}
			return new TurboTemplate(text, language, provider);
		}

		/// <summary>
		/// Runs the template.
		/// </summary>
		/// <param name="templateType">Type of the template.</param>
		/// <param name="settings">The settings.</param>
		/// <param name="language">The language.</param>
		/// <param name="provider">The provider.</param>
		/// <returns></returns>
		// Token: 0x060006D9 RID: 1753 RVA: 0x000227B8 File Offset: 0x000209B8
		public static string RunTemplate(CodeService.TemplateType templateType, IEnumerable<CodeService.Replacement> settings, ICodeLanguage language, DataProvider provider)
		{
			Utility.WriteTrace("Getting Template");
			string text = CodeService.GetTemplateText(templateType, language);
			Utility.WriteTrace("Replacing values in template");
			foreach (CodeService.Replacement replacement in settings)
			{
				string pattern = "#" + Enum.GetName(typeof(CodeService.ReplacementVariable), replacement.Variable).ToUpper(new CultureInfo("en")) + "#";
				text = Utility.FastReplace(text, pattern, replacement.ReplaceWith, StringComparison.InvariantCultureIgnoreCase);
			}
			TurboTemplate turboTemplate = new TurboTemplate(text, language, provider);
			Utility.WriteTrace("Rendering template");
			string result = turboTemplate.Render();
			Utility.WriteTrace("Finished :)");
			return result;
		}

		/// <summary>
		/// Evaluates the passed object name against current provider parameters to determine whether or not it should be generated.
		/// </summary>
		/// <param name="objectName">Name of the object.</param>
		/// <param name="includeList">The include list.</param>
		/// <param name="excludeList">The exclude list.</param>
		/// <param name="provider">The provider.</param>
		/// <returns></returns>
		// Token: 0x060006DA RID: 1754 RVA: 0x0002288C File Offset: 0x00020A8C
		public static bool ShouldGenerate(string objectName, string[] includeList, string[] excludeList, DataProvider provider)
		{
			bool result = true;
			bool flag = false;
			if (includeList.Length == 1 && includeList[0] == "*")
			{
				flag = true;
			}
			if (flag)
			{
				foreach (string text in excludeList)
				{
					if (Utility.IsRegexMatch(objectName, text.Trim()))
					{
						result = false;
						break;
					}
				}
			}
			else
			{
				result = false;
				foreach (string text2 in includeList)
				{
					if (Utility.IsRegexMatch(objectName, text2.Trim()))
					{
						result = true;
						break;
					}
				}
			}
			return result;
		}

		/// <summary>
		/// Evaluates the passed object name against current provider parameters to determine whether or not it should be generated.
		/// </summary>
		/// <param name="tableSchema">The table schema.</param>
		/// <returns></returns>
		// Token: 0x060006DB RID: 1755 RVA: 0x00022918 File Offset: 0x00020B18
		public static bool ShouldGenerate(TableSchema.Table tableSchema)
		{
			return CodeService.ShouldGenerate(tableSchema.TableName, tableSchema.Provider.Name);
		}

		/// <summary>
		/// Evaluates the passed object name against current provider parameters to determine whether or not it should be generated.
		/// </summary>
		/// <param name="tableName">Name of the table.</param>
		/// <param name="providerName">Name of the provider.</param>
		/// <returns></returns>
		// Token: 0x060006DC RID: 1756 RVA: 0x00022930 File Offset: 0x00020B30
		public static bool ShouldGenerate(string tableName, string providerName)
		{
			DataProvider dataProvider = DataService.Providers[providerName];
			if (dataProvider == null)
			{
				throw new ArgumentException("There is no provider with the name " + providerName, "providerName");
			}
			return CodeService.ShouldGenerate(tableName, dataProvider.IncludeTables, dataProvider.ExcludeTables, dataProvider);
		}

		/// <summary>
		/// Builds the ODS template.
		/// </summary>
		/// <param name="tableName">Name of the table.</param>
		/// <param name="language">The language.</param>
		/// <param name="provider">The provider.</param>
		/// <returns></returns>
		// Token: 0x060006DD RID: 1757 RVA: 0x00022978 File Offset: 0x00020B78
		public static TurboTemplate BuildODSTemplate(string tableName, ICodeLanguage language, DataProvider provider)
		{
			DataService.LoadProviders();
			if (CodeService.ShouldGenerate(tableName, provider.Name) && provider.GenerateODSControllers)
			{
				List<CodeService.Replacement> list = new List<CodeService.Replacement>();
				list.Add(new CodeService.Replacement(CodeService.ReplacementVariable.Table, tableName));
				list.Add(new CodeService.Replacement(CodeService.ReplacementVariable.Provider, provider.Name));
				return CodeService.PrepareTemplate("ODS Controller - " + provider.Name + ": " + tableName, CodeService.TemplateType.ODSController, list, language, provider);
			}
			Utility.WriteTrace(string.Format("{0} is excluded from generation", tableName));
			return null;
		}

		/// <summary>
		/// Builds the class template.
		/// </summary>
		/// <param name="tableName">Name of the table.</param>
		/// <param name="language">The language.</param>
		/// <param name="provider">The provider.</param>
		/// <returns></returns>
		// Token: 0x060006DE RID: 1758 RVA: 0x000229F8 File Offset: 0x00020BF8
		public static TurboTemplate BuildClassTemplate(string tableName, ICodeLanguage language, DataProvider provider)
		{
			DataService.LoadProviders();
			if (CodeService.ShouldGenerate(tableName, provider.Name))
			{
				List<CodeService.Replacement> list = new List<CodeService.Replacement>();
				list.Add(new CodeService.Replacement(CodeService.ReplacementVariable.Table, tableName));
				list.Add(new CodeService.Replacement(CodeService.ReplacementVariable.Provider, provider.Name));
				return CodeService.PrepareTemplate("Class - " + provider.Name + ": " + tableName, CodeService.TemplateType.Class, list, language, provider);
			}
			Utility.WriteTrace(string.Format("Class {0} is excluded from generation", tableName));
			return null;
		}

		/// <summary>
		/// Builds the view template.
		/// </summary>
		/// <param name="tableName">Name of the table.</param>
		/// <param name="language">The language.</param>
		/// <param name="provider">The provider.</param>
		/// <returns></returns>
		// Token: 0x060006DF RID: 1759 RVA: 0x00022A70 File Offset: 0x00020C70
		public static TurboTemplate BuildViewTemplate(string tableName, ICodeLanguage language, DataProvider provider)
		{
			DataService.LoadProviders();
			if (CodeService.ShouldGenerate(tableName, provider.Name))
			{
				List<CodeService.Replacement> list = new List<CodeService.Replacement>();
				list.Add(new CodeService.Replacement(CodeService.ReplacementVariable.View, tableName));
				list.Add(new CodeService.Replacement(CodeService.ReplacementVariable.Provider, provider.Name));
				return CodeService.PrepareTemplate("View - " + provider.Name + ": " + tableName, CodeService.TemplateType.ReadOnly, list, language, provider);
			}
			Utility.WriteTrace(string.Format("View {0} is excluded from generation", tableName));
			return null;
		}

		/// <summary>
		/// Builds the SP template.
		/// </summary>
		/// <param name="language">The language.</param>
		/// <param name="provider">The provider.</param>
		/// <returns></returns>
		// Token: 0x060006E0 RID: 1760 RVA: 0x00022AE8 File Offset: 0x00020CE8
		public static TurboTemplate BuildSPTemplate(ICodeLanguage language, DataProvider provider)
		{
			DataService.LoadProviders();
			List<CodeService.Replacement> list = new List<CodeService.Replacement>();
			list.Add(new CodeService.Replacement(CodeService.ReplacementVariable.Provider, provider.Name));
			return CodeService.PrepareTemplate("Stored Procedure Class - " + provider.Name, CodeService.TemplateType.SP, list, language, provider);
		}

		/// <summary>
		/// Builds the structs template.
		/// </summary>
		/// <param name="language">The language.</param>
		/// <param name="provider">The provider.</param>
		/// <returns></returns>
		// Token: 0x060006E1 RID: 1761 RVA: 0x00022B2C File Offset: 0x00020D2C
		public static TurboTemplate BuildStructsTemplate(ICodeLanguage language, DataProvider provider)
		{
			DataService.LoadProviders();
			List<CodeService.Replacement> settings = new List<CodeService.Replacement>();
			return CodeService.PrepareTemplate("Structs Class", CodeService.TemplateType.Structs, settings, language, provider);
		}

		/// <summary>
		/// Prepares the template.
		/// </summary>
		/// <param name="templateName">Name of the template.</param>
		/// <param name="templateType">Type of the template.</param>
		/// <param name="settings">The settings.</param>
		/// <param name="language">The language.</param>
		/// <param name="provider">The provider.</param>
		/// <returns></returns>
		// Token: 0x060006E2 RID: 1762 RVA: 0x00022B54 File Offset: 0x00020D54
		private static TurboTemplate PrepareTemplate(string templateName, CodeService.TemplateType templateType, IEnumerable<CodeService.Replacement> settings, ICodeLanguage language, DataProvider provider)
		{
			Utility.WriteTrace(string.Format("Getting template for {0}", templateName));
			string text = CodeService.GetTemplateText(templateType, language);
			Utility.WriteTrace(string.Format("Preparing template for {0}", templateName));
			foreach (CodeService.Replacement replacement in settings)
			{
				string pattern = "#" + Enum.GetName(typeof(CodeService.ReplacementVariable), replacement.Variable).ToUpper(new CultureInfo("en")) + "#";
				text = Utility.FastReplace(text, pattern, replacement.ReplaceWith, StringComparison.InvariantCultureIgnoreCase);
			}
			return new TurboTemplate(text, language, provider)
			{
				TemplateName = templateName
			};
		}

		/// <summary>
		/// Runs the ODS.
		/// </summary>
		/// <param name="tableName">Name of the table.</param>
		/// <param name="language">The language.</param>
		/// <param name="provider">The provider.</param>
		/// <returns></returns>
		// Token: 0x060006E3 RID: 1763 RVA: 0x00022C1C File Offset: 0x00020E1C
		public static string RunODS(string tableName, ICodeLanguage language, DataProvider provider)
		{
			TurboTemplate turboTemplate = CodeService.BuildODSTemplate(tableName, language, provider);
			return turboTemplate.Render();
		}

		/// <summary>
		/// Runs the read only.
		/// </summary>
		/// <param name="viewName">Name of the view.</param>
		/// <param name="language">The language.</param>
		/// <param name="provider">The provider.</param>
		/// <returns></returns>
		// Token: 0x060006E4 RID: 1764 RVA: 0x00022C38 File Offset: 0x00020E38
		public static string RunReadOnly(string viewName, ICodeLanguage language, DataProvider provider)
		{
			TurboTemplate turboTemplate = CodeService.BuildViewTemplate(viewName, language, provider);
			return turboTemplate.Render();
		}

		/// <summary>
		/// Runs the class.
		/// </summary>
		/// <param name="tableName">Name of the table.</param>
		/// <param name="language">The language.</param>
		/// <param name="provider">The provider.</param>
		/// <returns></returns>
		// Token: 0x060006E5 RID: 1765 RVA: 0x00022C54 File Offset: 0x00020E54
		public static string RunClass(string tableName, ICodeLanguage language, DataProvider provider)
		{
			TurboTemplate turboTemplate = CodeService.BuildClassTemplate(tableName, language, provider);
			return turboTemplate.Render();
		}

		/// <summary>
		/// Runs the S ps.
		/// </summary>
		/// <param name="language">The language.</param>
		/// <param name="provider">The provider.</param>
		/// <returns></returns>
		// Token: 0x060006E6 RID: 1766 RVA: 0x00022C70 File Offset: 0x00020E70
		public static string RunSPs(ICodeLanguage language, DataProvider provider)
		{
			TurboTemplate turboTemplate = CodeService.BuildSPTemplate(language, provider);
			return turboTemplate.Render();
		}

		/// <summary>
		/// Runs the structs.
		/// </summary>
		/// <param name="language">The language.</param>
		/// <param name="provider">The provider.</param>
		/// <returns></returns>
		// Token: 0x060006E7 RID: 1767 RVA: 0x00022C8C File Offset: 0x00020E8C
		public static string RunStructs(ICodeLanguage language, DataProvider provider)
		{
			TurboTemplate turboTemplate = CodeService.BuildStructsTemplate(language, provider);
			return turboTemplate.Render();
		}

		/// <summary>
		/// Builds the compil unit.
		/// </summary>
		/// <param name="code">The code.</param>
		/// <returns></returns>
		// Token: 0x060006E8 RID: 1768 RVA: 0x00022CA7 File Offset: 0x00020EA7
		public static CodeCompileUnit BuildCompilUnit(string code)
		{
			return new CodeSnippetCompileUnit(code);
		}

		/// <summary>
		/// Gets the template text.
		/// </summary>
		/// <param name="t">The t.</param>
		/// <param name="language">The language.</param>
		/// <returns></returns>
		// Token: 0x060006E9 RID: 1769 RVA: 0x00022CB0 File Offset: 0x00020EB0
		private static string GetTemplateText(CodeService.TemplateType t, ICodeLanguage language)
		{
			string text = null;
			string text2;
			switch (t)
			{
			case CodeService.TemplateType.Class:
				text2 = "ClassTemplate";
				break;
			case CodeService.TemplateType.ODSController:
				text2 = "ODSController";
				break;
			case CodeService.TemplateType.ReadOnly:
				text2 = "ViewTemplate";
				break;
			case CodeService.TemplateType.SP:
				text2 = "SPTemplate";
				break;
			case CodeService.TemplateType.Structs:
				text2 = "StructsTemplate";
				break;
			case CodeService.TemplateType.DynamicScaffold:
				text2 = "DynamicScaffold";
				break;
			case CodeService.TemplateType.GeneratedScaffoldCodeBehind:
				text2 = "GeneratedScaffoldCodeBehind";
				break;
			case CodeService.TemplateType.GeneratedScaffoldMarkup:
				text2 = "GeneratedScaffoldMarkup";
				break;
			default:
				text2 = "ClassTemplate";
				break;
			}
			text2 = language.TemplatePrefix + text2 + ".aspx";
			if (!string.IsNullOrEmpty(CodeService.templateDirectory))
			{
				Utility.WriteTrace("Looking for template " + text2 + " in " + CodeService.templateDirectory);
				string text3 = Path.Combine(CodeService.templateDirectory, text2);
				if (File.Exists(text3))
				{
					text = Files.GetFileText(text3);
				}
				else
				{
					Utility.WriteTrace(string.Concat(new string[]
					{
						"Template ",
						text2,
						" NOT FOUND in directory ",
						CodeService.templateDirectory,
						"; using embedded resource template instead..."
					}));
				}
			}
			if (string.IsNullOrEmpty(text))
			{
				Utility.WriteTrace(string.Format("Loading template from resource: {0}", text2));
				text = TurboTemplate.LoadTextFromManifest(text2);
			}
			if (string.IsNullOrEmpty(text))
			{
				throw new Exception(string.Format("The template \"{0}\" is empty or cannot be found.", text2));
			}
			return text;
		}

		// Token: 0x04000307 RID: 775
		private static string templateDirectory = string.Empty;

		/// <summary>
		///
		/// </summary>
		// Token: 0x0200007A RID: 122
		public enum ReplacementVariable
		{
			/// <summary>
			///
			/// </summary>
			// Token: 0x04000309 RID: 777
			Table,
			/// <summary>
			///
			/// </summary>
			// Token: 0x0400030A RID: 778
			Provider,
			/// <summary>
			///
			/// </summary>
			// Token: 0x0400030B RID: 779
			View,
			/// <summary>
			///
			/// </summary>
			// Token: 0x0400030C RID: 780
			StoredProcedure
		}

		/// <summary>
		///
		/// </summary>
		// Token: 0x0200007B RID: 123
		public enum TemplateSet
		{
			/// <summary>
			///
			/// </summary>
			// Token: 0x0400030E RID: 782
			Default,
			/// <summary>
			///
			/// </summary>
			// Token: 0x0400030F RID: 783
			MVC
		}

		/// <summary>
		///
		/// </summary>
		// Token: 0x0200007C RID: 124
		public enum TemplateType
		{
			/// <summary>
			///
			/// </summary>
			// Token: 0x04000311 RID: 785
			Class,
			/// <summary>
			///
			/// </summary>
			// Token: 0x04000312 RID: 786
			ODSController,
			/// <summary>
			///
			/// </summary>
			// Token: 0x04000313 RID: 787
			ReadOnly,
			/// <summary>
			///
			/// </summary>
			// Token: 0x04000314 RID: 788
			SP,
			/// <summary>
			///
			/// </summary>
			// Token: 0x04000315 RID: 789
			Structs,
			/// <summary>
			///
			/// </summary>
			// Token: 0x04000316 RID: 790
			DynamicScaffold,
			/// <summary>
			///
			/// </summary>
			// Token: 0x04000317 RID: 791
			GeneratedScaffoldCodeBehind,
			/// <summary>
			///
			/// </summary>
			// Token: 0x04000318 RID: 792
			GeneratedScaffoldMarkup
		}

		/// <summary>
		/// Summary for the Replacement class
		/// </summary>
		// Token: 0x0200007D RID: 125
		public class Replacement
		{
			/// <summary>
			/// Initializes a new instance of the <see cref="T:SubSonic.CodeService.Replacement" /> class.
			/// </summary>
			/// <param name="variable">The variable.</param>
			/// <param name="replace">The replace.</param>
			// Token: 0x060006EB RID: 1771 RVA: 0x00022E06 File Offset: 0x00021006
			public Replacement(CodeService.ReplacementVariable variable, string replace)
			{
				this.Variable = variable;
				this.ReplaceWith = replace;
			}

			/// <summary>
			/// Gets or sets the variable.
			/// </summary>
			/// <value>The variable.</value>
			// Token: 0x17000134 RID: 308
			// (get) Token: 0x060006EC RID: 1772 RVA: 0x00022E1C File Offset: 0x0002101C
			// (set) Token: 0x060006ED RID: 1773 RVA: 0x00022E24 File Offset: 0x00021024
			public CodeService.ReplacementVariable Variable
			{
				get
				{
					return this.replaceVar;
				}
				set
				{
					this.replaceVar = value;
				}
			}

			/// <summary>
			/// Gets or sets the replace with.
			/// </summary>
			/// <value>The replace with.</value>
			// Token: 0x17000135 RID: 309
			// (get) Token: 0x060006EE RID: 1774 RVA: 0x00022E2D File Offset: 0x0002102D
			// (set) Token: 0x060006EF RID: 1775 RVA: 0x00022E35 File Offset: 0x00021035
			public string ReplaceWith
			{
				get
				{
					return this.replaceWith;
				}
				set
				{
					this.replaceWith = value;
				}
			}

			// Token: 0x04000319 RID: 793
			private CodeService.ReplacementVariable replaceVar;

			// Token: 0x0400031A RID: 794
			private string replaceWith;
		}
	}
}
