using System;
using System.CodeDom.Compiler;
using System.Data;
using System.Text;
using Microsoft.VisualBasic;
using SubSonic.Utilities;

namespace SubSonic
{
	/// <summary>
	/// Summary for the VBCodeLanguage class
	/// </summary>
	// Token: 0x020000A1 RID: 161
	public class VBCodeLanguage : ICodeLanguage
	{
		/// <summary>
		/// Gets the default using statements.
		/// </summary>
		/// <value>The default using statements.</value>
		// Token: 0x1700019F RID: 415
		// (get) Token: 0x060008D3 RID: 2259 RVA: 0x0002A1BE File Offset: 0x000283BE
		public string DefaultUsingStatements
		{
			get
			{
				return "Imports System \r\nImports System.Text \r\nImports System.Data\r\nImports System.Data.SqlClient\r\nImports System.Data.Common\r\nImports System.Collections\r\nImports System.Collections.Generic\r\nImports System.ComponentModel\r\nImports System.Configuration \r\nImports System.Xml \r\nImports System.Xml.Serialization\r\nImports SubSonic \r\nImports SubSonic.Utilities\r\n";
			}
		}

		/// <summary>
		/// Gets the code provider.
		/// </summary>
		/// <value>The code provider.</value>
		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x060008D4 RID: 2260 RVA: 0x0002A1C5 File Offset: 0x000283C5
		public string CodeProvider
		{
			get
			{
				return "VBCodeProvider";
			}
		}

		/// <summary>
		/// Gets the file extension.
		/// </summary>
		/// <value>The file extension.</value>
		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x060008D5 RID: 2261 RVA: 0x0002A1CC File Offset: 0x000283CC
		public string FileExtension
		{
			get
			{
				return ".vb";
			}
		}

		/// <summary>
		/// Gets the identifier.
		/// </summary>
		/// <value>The identifier.</value>
		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x060008D6 RID: 2262 RVA: 0x0002A1D3 File Offset: 0x000283D3
		public string Identifier
		{
			get
			{
				return "VB.NET";
			}
		}

		/// <summary>
		/// Gets the short name.
		/// </summary>
		/// <value>The short name.</value>
		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x060008D7 RID: 2263 RVA: 0x0002A1DA File Offset: 0x000283DA
		public string ShortName
		{
			get
			{
				return "vb";
			}
		}

		/// <summary>
		/// Gets the template prefix.
		/// </summary>
		/// <value>The template prefix.</value>
		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x060008D8 RID: 2264 RVA: 0x0002A1E1 File Offset: 0x000283E1
		public string TemplatePrefix
		{
			get
			{
				return "VB_";
			}
		}

		/// <summary>
		/// Creates the code provider.
		/// </summary>
		/// <returns></returns>
		// Token: 0x060008D9 RID: 2265 RVA: 0x0002A1E8 File Offset: 0x000283E8
		public CodeDomProvider CreateCodeProvider()
		{
			return new VBCodeProvider();
		}

		/// <summary>
		/// Gets the default value.
		/// </summary>
		/// <param name="colName">Name of the col.</param>
		/// <param name="dbType">Type of the db.</param>
		/// <param name="isNullableColumn">if set to <c>true</c> [is nullable column].</param>
		/// <returns></returns>
		// Token: 0x060008DA RID: 2266 RVA: 0x0002A1F0 File Offset: 0x000283F0
		public string GetDefaultValue(string colName, DbType dbType, bool isNullableColumn)
		{
			string text = VBCodeLanguage.GetDefaultValue(colName, dbType);
			if (isNullableColumn && Utility.IsNullableDbType(dbType))
			{
				text = string.Format("Nullable(Of {0})", text);
			}
			return text;
		}

		/// <summary>
		/// Gets the using statements.
		/// </summary>
		/// <param name="namespaces">The namespaces.</param>
		/// <returns></returns>
		// Token: 0x060008DB RID: 2267 RVA: 0x0002A220 File Offset: 0x00028420
		public string GetUsingStatements(string[] namespaces)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (string arg in namespaces)
			{
				stringBuilder.AppendFormat("Imports {0}", arg);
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
		// Token: 0x060008DC RID: 2268 RVA: 0x0002A268 File Offset: 0x00028468
		public string GetVariableType(DbType dbType, bool isNullableColumn)
		{
			string text = VBCodeLanguage.GetVariableType(dbType);
			if (isNullableColumn && Utility.IsNullableDbType(dbType))
			{
				text = string.Format("Nullable(Of {0})", text);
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
		// Token: 0x060008DD RID: 2269 RVA: 0x0002A294 File Offset: 0x00028494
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
		// Token: 0x060008DE RID: 2270 RVA: 0x0002A2B0 File Offset: 0x000284B0
		private static string GetDefaultValue(string colName, DbType dbType)
		{
			if (Utility.IsLogicalDeleteColumn(colName))
			{
				return "False";
			}
			switch (dbType)
			{
			case DbType.AnsiString:
				break;
			case DbType.Binary:
				return "Nothing";
			case DbType.Byte:
			case DbType.Currency:
			case DbType.Decimal:
			case DbType.Double:
				goto IL_82;
			case DbType.Boolean:
				return "False";
			case DbType.Date:
			case DbType.DateTime:
				return "New Date(1900,01,01)";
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
			return "Nothing";
			IL_82:
			return "0";
		}

		/// <summary>
		/// Gets the type of the variable.
		/// </summary>
		/// <param name="dbType">Type of the db.</param>
		/// <returns></returns>
		// Token: 0x060008DF RID: 2271 RVA: 0x0002A344 File Offset: 0x00028544
		private static string GetVariableType(DbType dbType)
		{
			switch (dbType)
			{
			case DbType.AnsiString:
			case DbType.String:
			case DbType.AnsiStringFixedLength:
			case DbType.StringFixedLength:
				return "String";
			case DbType.Binary:
				return "Byte()";
			case DbType.Byte:
				return "Byte";
			case DbType.Boolean:
				return "Boolean";
			case DbType.Currency:
			case DbType.Decimal:
			case DbType.VarNumeric:
				return "Decimal";
			case DbType.Date:
			case DbType.DateTime:
				return "DateTime";
			case DbType.Double:
				return "Double";
			case DbType.Guid:
				return "Guid";
			case DbType.Int16:
				return "Short";
			case DbType.Int32:
				return "Integer";
			case DbType.Int64:
				return "Long";
			case DbType.Object:
				return "Object";
			case DbType.SByte:
				return "SByte";
			case DbType.Single:
				return "Single";
			case DbType.Time:
				return "TimeSpan";
			case DbType.UInt16:
				return "UShort";
			case DbType.UInt32:
				return "UInteger";
			case DbType.UInt64:
				return "ULong";
			default:
				return "String";
			}
		}

		// Token: 0x040003CB RID: 971
		private readonly string[] keywords = new string[]
		{
			"alias",
			"addHandler",
			"ansi",
			"as",
			"assembly",
			"auto",
			"binary",
			"byref",
			"byval",
			"case",
			"catch",
			"class",
			"custom",
			"date",
			"datetime",
			"default",
			"directcast",
			"each",
			"else",
			"elseif",
			"end",
			"error",
			"false",
			"finally",
			"for",
			"friend",
			"global",
			"handles",
			"implements",
			"in",
			"is",
			"lib",
			"loop",
			"me",
			"module",
			"mustinherit",
			"mustoverride",
			"mybase",
			"myclass",
			"narrowing",
			"new",
			"next",
			"nothing",
			"notinheritable",
			"notoverridable",
			"of",
			"off",
			"on",
			"option",
			"optional",
			"overloads",
			"overridable",
			"overrides",
			"paramarray",
			"partial",
			"preserve",
			"private",
			"property",
			"protected",
			"public",
			"raiseevent",
			"readonly",
			"resume",
			"shadows",
			"shared",
			"static",
			"step",
			"structure",
			"text",
			"then",
			"to",
			"true",
			"trycast",
			"unicode",
			"until",
			"when",
			"while",
			"widening",
			"withevents",
			"writeonly",
			"compare",
			"explicit",
			"isfalse",
			"istrue",
			"mid",
			"strict"
		};
	}
}
