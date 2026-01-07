using System;
using System.Collections.Specialized;
using System.IO;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;

namespace SubSonic
{
	/// <summary>
	/// Summary for the TurboTemplate class
	/// </summary>
	// Token: 0x02000057 RID: 87
	[Serializable]
	public class TurboTemplate
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:SubSonic.TurboTemplate" /> class.
		/// </summary>
		/// <param name="templateInputText">The template input text.</param>
		/// <param name="language">The language.</param>
		/// <param name="provider">The provider.</param>
		// Token: 0x06000465 RID: 1125 RVA: 0x00014850 File Offset: 0x00012A50
		public TurboTemplate(string templateInputText, ICodeLanguage language, DataProvider provider)
		{
			this.renderLanguage = language;
			this.templateText = TurboTemplate.CleanTemplate(templateInputText + "<%%>", ref this.renderLanguage);
			if (provider.AdditionalNamespaces.Length > 0)
			{
				this.customUsingBlock = this.renderLanguage.GetUsingStatements(provider.AdditionalNamespaces);
			}
		}

		/// <summary>
		/// Gets the references.
		/// </summary>
		/// <value>The references.</value>
		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x06000466 RID: 1126 RVA: 0x000148E8 File Offset: 0x00012AE8
		public StringCollection References
		{
			get
			{
				if (TurboTemplate.references == null)
				{
					TurboTemplate.references = new StringCollection();
					TurboTemplate.references.Add("System.dll");
					TurboTemplate.references.Add("System.Data.dll");
					TurboTemplate.references.Add("System.Drawing.dll");
					TurboTemplate.references.Add("System.Xml.dll");
					TurboTemplate.references.Add("System.Windows.Forms.dll");
					TurboTemplate.references.Add("System.Configuration.dll");
					TurboTemplate.references.Add(typeof(TurboTemplate).Assembly.Location);
				}
				return TurboTemplate.references;
			}
		}

		/// <summary>
		/// Gets the render language.
		/// </summary>
		/// <value>The render language.</value>
		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x06000467 RID: 1127 RVA: 0x0001498D File Offset: 0x00012B8D
		public ICodeLanguage RenderLanguage
		{
			get
			{
				return this.renderLanguage;
			}
		}

		/// <summary>
		/// Gets the compile language.
		/// </summary>
		/// <value>The compile language.</value>
		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x06000468 RID: 1128 RVA: 0x00014995 File Offset: 0x00012B95
		public ICodeLanguage CompileLanguage
		{
			get
			{
				if (TurboTemplate.compileLanguage == null)
				{
					TurboTemplate.compileLanguage = new CSharpCodeLanguage();
				}
				return TurboTemplate.compileLanguage;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether [add using block].
		/// </summary>
		/// <value><c>true</c> if [add using block]; otherwise, <c>false</c>.</value>
		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x06000469 RID: 1129 RVA: 0x000149AD File Offset: 0x00012BAD
		// (set) Token: 0x0600046A RID: 1130 RVA: 0x000149B5 File Offset: 0x00012BB5
		public bool AddUsingBlock
		{
			get
			{
				return this.addUsingBlock;
			}
			set
			{
				this.addUsingBlock = value;
			}
		}

		/// <summary>
		/// Gets the custom using block.
		/// </summary>
		/// <value>The custom using block.</value>
		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x0600046B RID: 1131 RVA: 0x000149BE File Offset: 0x00012BBE
		public string CustomUsingBlock
		{
			get
			{
				return this.customUsingBlock;
			}
		}

		/// <summary>
		/// Gets or sets the entry point.
		/// </summary>
		/// <value>The entry point.</value>
		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x0600046C RID: 1132 RVA: 0x000149C6 File Offset: 0x00012BC6
		// (set) Token: 0x0600046D RID: 1133 RVA: 0x000149CE File Offset: 0x00012BCE
		public string EntryPoint
		{
			get
			{
				return this.entryPoint;
			}
			set
			{
				this.entryPoint = value;
			}
		}

		/// <summary>
		/// Gets or sets the type of the generated render.
		/// </summary>
		/// <value>The type of the generated render.</value>
		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x0600046E RID: 1134 RVA: 0x000149D7 File Offset: 0x00012BD7
		// (set) Token: 0x0600046F RID: 1135 RVA: 0x000149DF File Offset: 0x00012BDF
		public string GeneratedRenderType
		{
			get
			{
				return this.generatedRenderType;
			}
			set
			{
				this.generatedRenderType = value;
			}
		}

		/// <summary>
		/// Gets or sets the template text.
		/// </summary>
		/// <value>The template text.</value>
		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x06000470 RID: 1136 RVA: 0x000149E8 File Offset: 0x00012BE8
		// (set) Token: 0x06000471 RID: 1137 RVA: 0x000149F0 File Offset: 0x00012BF0
		public string TemplateText
		{
			get
			{
				return this.templateText;
			}
			set
			{
				this.templateText = value;
			}
		}

		/// <summary>
		/// Gets or sets the name of the template.
		/// </summary>
		/// <value>The name of the template.</value>
		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x06000472 RID: 1138 RVA: 0x000149F9 File Offset: 0x00012BF9
		// (set) Token: 0x06000473 RID: 1139 RVA: 0x00014A01 File Offset: 0x00012C01
		public string TemplateName
		{
			get
			{
				return this.templateName;
			}
			set
			{
				this.templateName = value;
			}
		}

		/// <summary>
		/// Gets or sets the final code.
		/// </summary>
		/// <value>The final code.</value>
		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x06000474 RID: 1140 RVA: 0x00014A0A File Offset: 0x00012C0A
		// (set) Token: 0x06000475 RID: 1141 RVA: 0x00014A12 File Offset: 0x00012C12
		public string FinalCode
		{
			get
			{
				return this.finalCode;
			}
			set
			{
				this.finalCode = value;
			}
		}

		/// <summary>
		/// Gets or sets the output path.
		/// </summary>
		/// <value>The output path.</value>
		// Token: 0x170000FA RID: 250
		// (get) Token: 0x06000476 RID: 1142 RVA: 0x00014A1B File Offset: 0x00012C1B
		// (set) Token: 0x06000477 RID: 1143 RVA: 0x00014A23 File Offset: 0x00012C23
		public string OutputPath
		{
			get
			{
				return this.outputPath;
			}
			set
			{
				this.outputPath = value;
			}
		}

		/// <summary>
		/// Renders this instance.
		/// </summary>
		/// <returns></returns>
		// Token: 0x06000478 RID: 1144 RVA: 0x00014A2C File Offset: 0x00012C2C
		public string Render()
		{
			if (string.IsNullOrEmpty(this.TemplateText))
			{
				return string.Empty;
			}
			TurboCompiler turboCompiler = new TurboCompiler();
			turboCompiler.AddTemplate(this);
			turboCompiler.Run();
			return turboCompiler.Templates[0].FinalCode;
		}

		/// <summary>
		/// Cleans the template.
		/// </summary>
		/// <param name="templateInputText">The template input text.</param>
		/// <param name="language">The language.</param>
		/// <returns></returns>
		// Token: 0x06000479 RID: 1145 RVA: 0x00014A70 File Offset: 0x00012C70
		private static string CleanTemplate(string templateInputText, ref ICodeLanguage language)
		{
			templateInputText = TurboTemplate.regexProperty.Replace(templateInputText, string.Empty);
			templateInputText = TurboTemplate.regexAssembly.Replace(templateInputText, string.Empty);
			templateInputText = TurboTemplate.regexImport.Replace(templateInputText, string.Empty);
			templateInputText = TurboTemplate.regexCodeTemplate.Replace(templateInputText, string.Empty);
			templateInputText = TurboTemplate.ParseTemplate(templateInputText);
			templateInputText = TurboTemplate.regexCleanCalls.Replace(templateInputText, new MatchEvaluator(TurboTemplate.CleanCalls));
			templateInputText = TurboTemplate.regexEmptyBrackets.Replace(templateInputText, string.Empty);
			templateInputText = TurboTemplate.regexCleanCodeTags.Replace(templateInputText, new MatchEvaluator(TurboTemplate.CleanCodeTags));
			templateInputText = TurboTemplate.regexPage.Replace(templateInputText, string.Empty);
			StringBuilder stringBuilder = new StringBuilder("using System;\r\n            using System.Text.RegularExpressions;\r\n            using System.Collections;\r\n            using System.IO;\r\n            using System.Text;\r\n            using SubSonic;\r\n            using System.Data;\r\n            using System.Configuration;\r\n            using SubSonic.Utilities;\r\n            \r\n\t        public class Parser#TEMPLATENUMBER#\r\n\t        {\r\n\t\t        public static string Render()\r\n\t\t        {\r\n\t\t\t        MemoryStream mStream = new MemoryStream();\r\n\t\t\t        StreamWriter writer = new StreamWriter(mStream, System.Text.Encoding.UTF8);\r\n                    writer.AutoFlush = false;\r\n\r\n                ");
			stringBuilder.Append(templateInputText);
			stringBuilder.Append("\r\n\r\n                    StreamReader sr = new StreamReader(mStream); \r\n\t\t\t        writer.Flush();\r\n\t\t\t        mStream.Position = 0;\r\n\t\t\t        return sr.ReadToEnd();\r\n\t\t        }\r\n\t        }");
			return stringBuilder.ToString().Trim();
		}

		/// <summary>
		/// Cleans the calls.
		/// </summary>
		/// <param name="m">The m.</param>
		/// <returns></returns>
		// Token: 0x0600047A RID: 1146 RVA: 0x00014B50 File Offset: 0x00012D50
		private static string CleanCalls(Match m)
		{
			string input = m.ToString();
			input = TurboTemplate.regexWriterBegin.Replace(input, "\t\t\twriter.Write(");
			return TurboTemplate.regexWriterEnd.Replace(input, ");");
		}

		/// <summary>
		/// Cleans the code tags.
		/// </summary>
		/// <param name="m">The m.</param>
		/// <returns></returns>
		// Token: 0x0600047B RID: 1147 RVA: 0x00014B88 File Offset: 0x00012D88
		private static string CleanCodeTags(Match m)
		{
			string text = m.ToString();
			text = text.Substring(2, text.Length - 4);
			return "\t\t\t" + text;
		}

		/// <summary>
		/// Parses the template.
		/// </summary>
		/// <param name="templateInputText">The template input text.</param>
		/// <returns></returns>
		// Token: 0x0600047C RID: 1148 RVA: 0x00014BBC File Offset: 0x00012DBC
		private static string ParseTemplate(string templateInputText)
		{
			if (string.IsNullOrEmpty(templateInputText))
			{
				return string.Empty;
			}
			MemoryStream memoryStream = new MemoryStream();
			StreamWriter streamWriter = new StreamWriter(memoryStream, Encoding.UTF8);
			int num = 0;
			int i = templateInputText.IndexOf("<%", 0);
			if (i == -1)
			{
				return templateInputText;
			}
			while (i > -1)
			{
				if (i > -1)
				{
					streamWriter.Write("\t\t\twriter.Write(@\"" + templateInputText.Substring(num, i - num).Replace("\"", "\"\"") + "\" );");
				}
				int num2 = templateInputText.IndexOf("%>", i);
				if (num2 < 0)
				{
					break;
				}
				streamWriter.Write(templateInputText.Substring(i, num2 - i + 2));
				num = num2 + 2;
				i = templateInputText.IndexOf("<%", num);
				if (i < 0)
				{
					streamWriter.Write("\t\t\twriter.Write(@\"" + templateInputText.Substring(num, templateInputText.Length - num).Replace("\"", "\"\"") + "\" );");
				}
			}
			streamWriter.Flush();
			memoryStream.Position = 0L;
			StreamReader streamReader = new StreamReader(memoryStream);
			string result = streamReader.ReadToEnd();
			streamReader.Close();
			memoryStream.Close();
			streamWriter.Close();
			return result;
		}

		/// <summary>
		/// Loads the text from manifest.
		/// </summary>
		/// <param name="templateFileName">Name of the template file.</param>
		/// <returns></returns>
		// Token: 0x0600047D RID: 1149 RVA: 0x00014CE0 File Offset: 0x00012EE0
		public static string LoadTextFromManifest(string templateFileName)
		{
			string result = null;
			Assembly executingAssembly = Assembly.GetExecutingAssembly();
			Stream manifestResourceStream = executingAssembly.GetManifestResourceStream(string.Format("SubSonic.CodeGeneration.Templates.{0}", templateFileName));
			if (manifestResourceStream != null)
			{
				StreamReader streamReader = new StreamReader(manifestResourceStream);
				result = streamReader.ReadToEnd();
				streamReader.Close();
			}
			return result;
		}

		// Token: 0x04000279 RID: 633
		private const string FOOTER = "\r\n\r\n                    StreamReader sr = new StreamReader(mStream); \r\n\t\t\t        writer.Flush();\r\n\t\t\t        mStream.Position = 0;\r\n\t\t\t        return sr.ReadToEnd();\r\n\t\t        }\r\n\t        }";

		// Token: 0x0400027A RID: 634
		private const string HEADER = "using System;\r\n            using System.Text.RegularExpressions;\r\n            using System.Collections;\r\n            using System.IO;\r\n            using System.Text;\r\n            using SubSonic;\r\n            using System.Data;\r\n            using System.Configuration;\r\n            using SubSonic.Utilities;\r\n            \r\n\t        public class Parser#TEMPLATENUMBER#\r\n\t        {\r\n\t\t        public static string Render()\r\n\t\t        {\r\n\t\t\t        MemoryStream mStream = new MemoryStream();\r\n\t\t\t        StreamWriter writer = new StreamWriter(mStream, System.Text.Encoding.UTF8);\r\n                    writer.AutoFlush = false;\r\n\r\n                ";

		// Token: 0x0400027B RID: 635
		private const string WRITER_CLOSE = ");";

		// Token: 0x0400027C RID: 636
		private const string WRITER_OPEN = "\t\t\twriter.Write(";

		// Token: 0x0400027D RID: 637
		private static readonly Regex regexAssembly = new Regex("(?i)<%@\\s*Assembly.*?%>", RegexOptions.Compiled);

		// Token: 0x0400027E RID: 638
		private static readonly Regex regexCleanCalls = new Regex("<%=.*?%>", RegexOptions.Compiled | RegexOptions.Singleline);

		// Token: 0x0400027F RID: 639
		private static readonly Regex regexCleanCodeTags = new Regex("<%[^=|@].*?%>", RegexOptions.Compiled | RegexOptions.Singleline);

		// Token: 0x04000280 RID: 640
		private static readonly Regex regexCodeTemplate = new Regex("(?i)<%@\\s*CodeTemplate.*?%>", RegexOptions.Compiled);

		// Token: 0x04000281 RID: 641
		private static readonly Regex regexEmptyBrackets = new Regex("<%%>", RegexOptions.Compiled | RegexOptions.Singleline);

		// Token: 0x04000282 RID: 642
		private static readonly Regex regexImport = new Regex("(?i)<%@\\s*Import.*?%>", RegexOptions.Compiled);

		// Token: 0x04000283 RID: 643
		private static readonly Regex regexPage = new Regex("(?i)<%@\\s*Page.*?%>", RegexOptions.Compiled);

		// Token: 0x04000284 RID: 644
		private static readonly Regex regexProperty = new Regex("(?i)<%@\\s*Property.*?%>", RegexOptions.Compiled);

		// Token: 0x04000285 RID: 645
		private static readonly Regex regexWriterBegin = new Regex("<%=", RegexOptions.Compiled);

		// Token: 0x04000286 RID: 646
		private static readonly Regex regexWriterEnd = new Regex("%>", RegexOptions.Compiled);

		// Token: 0x04000287 RID: 647
		private static ICodeLanguage compileLanguage;

		// Token: 0x04000288 RID: 648
		private static StringCollection references;

		// Token: 0x04000289 RID: 649
		private readonly string customUsingBlock = string.Empty;

		// Token: 0x0400028A RID: 650
		private readonly ICodeLanguage renderLanguage = new CSharpCodeLanguage();

		// Token: 0x0400028B RID: 651
		private bool addUsingBlock = true;

		// Token: 0x0400028C RID: 652
		private string entryPoint = "Render";

		// Token: 0x0400028D RID: 653
		private string finalCode;

		// Token: 0x0400028E RID: 654
		private string generatedRenderType = "Parser";

		// Token: 0x0400028F RID: 655
		private string outputPath;

		// Token: 0x04000290 RID: 656
		private string templateName = string.Empty;

		// Token: 0x04000291 RID: 657
		private string templateText;
	}
}
