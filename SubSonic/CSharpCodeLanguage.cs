using System;
using System.CodeDom.Compiler;
using System.Data;
using System.Text;
using Microsoft.CSharp;
using SubSonic.Utilities;

namespace SubSonic
{
	/// <summary>
	/// Summary for the CSharpCodeLanguage class
	/// </summary>
	// Token: 0x02000049 RID: 73
	public class CSharpCodeLanguage : ICodeLanguage
	{
		/// <summary>
		/// Gets the default using statements.
		/// </summary>
		/// <value>The default using statements.</value>
		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x060003B4 RID: 948 RVA: 0x0000FF6A File Offset: 0x0000E16A
		public string DefaultUsingStatements
		{
			get
			{
				return "using System; \r\nusing System.Text; \r\nusing System.Data;\r\nusing System.Data.SqlClient;\r\nusing System.Data.Common;\r\nusing System.Collections;\r\nusing System.Collections.Generic;\r\nusing System.ComponentModel;\r\nusing System.Configuration; \r\nusing System.Xml; \r\nusing System.Xml.Serialization;\r\nusing SubSonic; \r\nusing SubSonic.Utilities;\r\n";
			}
		}

		/// <summary>
		/// Gets the code provider.
		/// </summary>
		/// <value>The code provider.</value>
		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x060003B5 RID: 949 RVA: 0x0000FF71 File Offset: 0x0000E171
		public string CodeProvider
		{
			get
			{
				return "CSharpCodeProvider";
			}
		}

		/// <summary>
		/// Gets the file extension.
		/// </summary>
		/// <value>The file extension.</value>
		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x060003B6 RID: 950 RVA: 0x0000FF78 File Offset: 0x0000E178
		public string FileExtension
		{
			get
			{
				return ".cs";
			}
		}

		/// <summary>
		/// Gets the identifier.
		/// </summary>
		/// <value>The identifier.</value>
		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x060003B7 RID: 951 RVA: 0x0000FF7F File Offset: 0x0000E17F
		public string Identifier
		{
			get
			{
				return "C#";
			}
		}

		/// <summary>
		/// Gets the short name.
		/// </summary>
		/// <value>The short name.</value>
		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x060003B8 RID: 952 RVA: 0x0000FF86 File Offset: 0x0000E186
		public string ShortName
		{
			get
			{
				return "cs";
			}
		}

		/// <summary>
		/// Gets the template prefix.
		/// </summary>
		/// <value>The template prefix.</value>
		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x060003B9 RID: 953 RVA: 0x0000FF8D File Offset: 0x0000E18D
		public string TemplatePrefix
		{
			get
			{
				return "CS_";
			}
		}

		/// <summary>
		/// Creates the code provider.
		/// </summary>
		/// <returns></returns>
		// Token: 0x060003BA RID: 954 RVA: 0x0000FF94 File Offset: 0x0000E194
		public CodeDomProvider CreateCodeProvider()
		{
			return new CSharpCodeProvider();
		}

		/// <summary>
		/// Gets the default value.
		/// </summary>
		/// <param name="colName">Name of the col.</param>
		/// <param name="dbType">Type of the db.</param>
		/// <param name="isNullableColumn">if set to <c>true</c> [is nullable column].</param>
		/// <returns></returns>
		// Token: 0x060003BB RID: 955 RVA: 0x0000FF9C File Offset: 0x0000E19C
		public string GetDefaultValue(string colName, DbType dbType, bool isNullableColumn)
		{
			string text = CSharpCodeLanguage.GetDefaultValue(colName, dbType);
			if (isNullableColumn && Utility.IsNullableDbType(dbType))
			{
				text += "?";
			}
			return text;
		}

		/// <summary>
		/// Gets the using statements.
		/// </summary>
		/// <param name="namespaces">The namespaces.</param>
		/// <returns></returns>
		// Token: 0x060003BC RID: 956 RVA: 0x0000FFCC File Offset: 0x0000E1CC
		public string GetUsingStatements(string[] namespaces)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (string arg in namespaces)
			{
				stringBuilder.AppendFormat("using {0};", arg);
				stringBuilder.Append(Environment.NewLine);
			}
			return stringBuilder.ToString();
		}

		/// <summary>
		/// Gets the type of the variable.
		/// </summary>
		/// <param name="dbType">Type of the db.</param>
		/// <param name="isNullableColumn">if set to <c>true</c> [is nullable column].</param>
		/// <returns></returns>
		// Token: 0x060003BD RID: 957 RVA: 0x00010014 File Offset: 0x0000E214
		public string GetVariableType(DbType dbType, bool isNullableColumn)
		{
			string text = CSharpCodeLanguage.GetVariableType(dbType);
			if (isNullableColumn && Utility.IsNullableDbType(dbType))
			{
				text += "?";
			}
			return text;
		}

		/// <summary>
		/// Determines whether the specified word is keyword.
		/// </summary>
		/// <param name="word">The word.</param>
		/// <returns>
		/// 	<c>true</c> if the specified word is keyword; otherwise, <c>false</c>.
		/// </returns>
		// Token: 0x060003BE RID: 958 RVA: 0x00010040 File Offset: 0x0000E240
		public bool IsKeyword(string word)
		{
			return Array.IndexOf<string>(this.keywords, word.ToLower()) != -1;
		}

		/// <summary>
		/// Gets the default value.
		/// </summary>
		/// <param name="colName">Name of the col.</param>
		/// <param name="dbType">Type of the db.</param>
		/// <returns></returns>
		// Token: 0x060003BF RID: 959 RVA: 0x0001005C File Offset: 0x0000E25C
		private static string GetDefaultValue(string colName, DbType dbType)
		{
			if (Utility.IsLogicalDeleteColumn(colName))
			{
				return "false";
			}
			switch (dbType)
			{
			case DbType.AnsiString:
				break;
			case DbType.Binary:
				return "null";
			case DbType.Byte:
			case DbType.Currency:
			case DbType.Decimal:
			case DbType.Double:
				goto IL_82;
			case DbType.Boolean:
				return "false";
			case DbType.Date:
			case DbType.DateTime:
				return "new DateTime(1900, 01, 01)";
			case DbType.Guid:
				return "Guid.Empty";
			default:
				if (dbType != DbType.String)
				{
					switch (dbType)
					{
					case DbType.AnsiStringFixedLength:
					case DbType.StringFixedLength:
						break;
					case (DbType)24:
						goto IL_82;
					case DbType.Xml:
						return string.Empty;
					default:
						goto IL_82;
					}
				}
				break;
			}
			return "null";
			IL_82:
			return "0";
		}

		/// <summary>
		/// Gets the type of the variable.
		/// </summary>
		/// <param name="dbType">Type of the db.</param>
		/// <returns></returns>
		// Token: 0x060003C0 RID: 960 RVA: 0x000100F0 File Offset: 0x0000E2F0
		private static string GetVariableType(DbType dbType)
		{
			switch (dbType)
			{
			case DbType.AnsiString:
			case DbType.String:
			case DbType.AnsiStringFixedLength:
			case DbType.StringFixedLength:
				return "string";
			case DbType.Binary:
				return "byte[]";
			case DbType.Byte:
				return "byte";
			case DbType.Boolean:
				return "bool";
			case DbType.Currency:
			case DbType.Decimal:
			case DbType.VarNumeric:
				return "decimal";
			case DbType.Date:
			case DbType.DateTime:
				return "DateTime";
			case DbType.Double:
				return "double";
			case DbType.Guid:
				return "Guid";
			case DbType.Int16:
				return "short";
			case DbType.Int32:
				return "int";
			case DbType.Int64:
				return "long";
			case DbType.Object:
				return "object";
			case DbType.SByte:
				return "sbyte";
			case DbType.Single:
				return "float";
			case DbType.Time:
				return "TimeSpan";
			case DbType.UInt16:
				return "ushort";
			case DbType.UInt32:
				return "uint";
			case DbType.UInt64:
				return "ulong";
			default:
				return "string";
			}
		}

		// Token: 0x04000238 RID: 568
		private readonly string[] keywords = new string[]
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
			"date",
			"datetime",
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
			"volatile",
			"void",
			"while",
			"get",
			"partial",
			"set",
			"value",
			"where",
			"yield"
		};
	}
}
