using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using System.Security;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SubSonic.Sugar;

namespace SubSonic.Utilities
{
	/// <summary>
	/// A class containing support methods used internally to SubSonic
	/// </summary>
	// Token: 0x0200006D RID: 109
	public class Utility
	{
		/// <summary>
		/// Gets a value indicating whether this instance is running in medium trust.
		/// </summary>
		/// <value>
		/// 	<c>true</c> if this instance is running in medium trust; otherwise, <c>false</c>.
		/// </value>
		// Token: 0x17000110 RID: 272
		// (get) Token: 0x060005B7 RID: 1463 RVA: 0x0001AFF5 File Offset: 0x000191F5
		public static bool IsRunningInMediumTrust
		{
			get
			{
				if (Utility._isRunningInMediumTrust == null)
				{
					Utility._isRunningInMediumTrust = new bool?(Utility.GetCurrentTrustLevel() == AspNetHostingPermissionLevel.Medium);
				}
				return Utility._isRunningInMediumTrust.Value;
			}
		}

		/// <summary>
		/// Writes out the passed string to the current context trace or debug console, if applicable and enabled.
		/// </summary>
		/// <param name="message">The message to write</param>
		// Token: 0x060005B8 RID: 1464 RVA: 0x0001B024 File Offset: 0x00019224
		public static void WriteTrace(string message)
		{
			if (DataService.EnableTrace)
			{
				if (HttpContext.Current != null && HttpContext.Current.Trace.IsEnabled)
				{
					message = DateTime.Now.ToString("H:mm:ss:fff") + " > " + message;
					HttpContext.Current.Trace.Write("SubSonic", message);
					return;
				}
				if (!Utility.IsRunningInMediumTrust)
				{
					Utility.FullTrustTrace(message);
				}
			}
		}

		// Token: 0x060005B9 RID: 1465 RVA: 0x0001B094 File Offset: 0x00019294
		private static void FullTrustTrace(string message)
		{
			if (Debug.Listeners.Count > 0)
			{
				message = DateTime.Now.ToString("H:mm:ss:fff") + " > " + message;
				Console.WriteLine(message);
			}
		}

		// Token: 0x060005BA RID: 1466 RVA: 0x0001B0D4 File Offset: 0x000192D4
		private static AspNetHostingPermissionLevel GetCurrentTrustLevel()
		{
			AspNetHostingPermissionLevel[] array = new AspNetHostingPermissionLevel[]
			{
				AspNetHostingPermissionLevel.Unrestricted,
				AspNetHostingPermissionLevel.High,
				AspNetHostingPermissionLevel.Medium,
				AspNetHostingPermissionLevel.Low,
				AspNetHostingPermissionLevel.Minimal
			};
			int i = 0;
			while (i < array.Length)
			{
				AspNetHostingPermissionLevel aspNetHostingPermissionLevel = array[i];
				try
				{
					new AspNetHostingPermission(aspNetHostingPermissionLevel).Demand();
				}
				catch (SecurityException)
				{
					goto IL_4F;
				}
				goto IL_4B;
				IL_4F:
				i++;
				continue;
				IL_4B:
				return aspNetHostingPermissionLevel;
			}
			return AspNetHostingPermissionLevel.None;
		}

		/// <summary>
		/// Builds a simple HTML table from the passed-in datatable
		/// </summary>
		/// <param name="tbl">System.Data.DataTable</param>
		/// <param name="tableWidth">The width of the table</param>
		/// <returns>System.String</returns>
		// Token: 0x060005BB RID: 1467 RVA: 0x0001B154 File Offset: 0x00019354
		public static string DataTableToHtmlTable(DataTable tbl, string tableWidth)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (string.IsNullOrEmpty(tableWidth))
			{
				tableWidth = "70%";
			}
			if (tbl != null)
			{
				stringBuilder.AppendFormat("<table style=\"width: {0}\" cellpadding=\"4\" cellspacing=\"0\"><thead style=\"background-color: #dcdcdc\">", tableWidth);
				foreach (object obj in tbl.Columns)
				{
					DataColumn dataColumn = (DataColumn)obj;
					stringBuilder.AppendFormat("<th><span style=\"font-weight: bold\">{0}</span></th>", dataColumn.ColumnName);
				}
				stringBuilder.Append("</thead>");
				bool flag = false;
				foreach (object obj2 in tbl.Rows)
				{
					DataRow dataRow = (DataRow)obj2;
					if (flag)
					{
						stringBuilder.Append("<tr>");
					}
					else
					{
						stringBuilder.Append("<tr style=\"background-color: #f5f5f5\">");
					}
					foreach (object obj3 in tbl.Columns)
					{
						DataColumn column = (DataColumn)obj3;
						stringBuilder.AppendFormat("<td>{0}</td>", dataRow[column]);
					}
					stringBuilder.Append("</tr>");
					flag = !flag;
				}
				stringBuilder.Append("</table>");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060005BC RID: 1468 RVA: 0x0001B2E0 File Offset: 0x000194E0
		[Obsolete("Deprecated: Use DataTableToHtmlTable() instead")]
		public static string DataTableToHTML(DataTable tbl, string tableWidth)
		{
			return Utility.DataTableToHtmlTable(tbl, tableWidth);
		}

		/// <summary>
		/// Determines whether the specified provider is SQL2000.
		/// </summary>
		/// <param name="provider">The provider.</param>
		/// <returns>
		/// 	<c>true</c> if the specified provider is SQL2000; otherwise, <c>false</c>.
		/// </returns>
		// Token: 0x060005BD RID: 1469 RVA: 0x0001B2E9 File Offset: 0x000194E9
		public static bool IsSql2000(DataProvider provider)
		{
			return provider.DatabaseVersion.IndexOf("2000 - 8.") > -1;
		}

		/// <summary>
		/// Determines whether the specified provider is SQL2005.
		/// </summary>
		/// <param name="provider">The provider.</param>
		/// <returns>
		/// 	<c>true</c> if the specified provider is SQL2005; otherwise, <c>false</c>.
		/// </returns>
		// Token: 0x060005BE RID: 1470 RVA: 0x0001B2FE File Offset: 0x000194FE
		public static bool IsSql2005(DataProvider provider)
		{
			return provider.DatabaseVersion.IndexOf("2005") > -1;
		}

		/// <summary>
		/// Determines whether the specified provider is SQL2008.
		/// </summary>
		/// <param name="provider">The provider.</param>
		/// <returns>
		/// 	<c>true</c> if the specified provider is SQL2008; otherwise, <c>false</c>.
		/// </returns>
		// Token: 0x060005BF RID: 1471 RVA: 0x0001B313 File Offset: 0x00019513
		public static bool IsSql2008(DataProvider provider)
		{
			return provider.DatabaseVersion.IndexOf("2008 - 10.") > -1 || provider.DatabaseVersion.IndexOf("2008 (RTM) - 10.") > -1;
		}

		/// <summary>
		/// Determines whether the passed column name is a logical delete column, per the SubSonic naming conventions.
		/// </summary>
		/// <param name="columnName">Name of the column.</param>
		/// <returns>
		/// 	<c>true</c> if it's a logical delete column; otherwise, <c>false</c>.
		/// </returns>
		// Token: 0x060005C0 RID: 1472 RVA: 0x0001B33D File Offset: 0x0001953D
		public static bool IsLogicalDeleteColumn(string columnName)
		{
			return Utility.IsMatch(columnName, "Deleted") || Utility.IsMatch(columnName, "IsDeleted");
		}

		/// <summary>
		/// Determines whether the passed column name is a audit column, per the SubSonic naming conventions.
		/// </summary>
		/// <param name="colName">Name of the column.</param>
		/// <returns>
		/// 	<c>true</c> if it's an audit column; otherwise, <c>false</c>.
		/// </returns>
		// Token: 0x060005C1 RID: 1473 RVA: 0x0001B359 File Offset: 0x00019559
		public static bool IsAuditField(string colName)
		{
			return Utility.IsMatch(colName, "CreatedBy") || Utility.IsMatch(colName, "CreatedOn") || Utility.IsMatch(colName, "ModifiedBy") || Utility.IsMatch(colName, "ModifiedOn");
		}

		/// <summary>
		/// Checks to see if a column has any of the attributes that indicate it should not be written to.
		/// Special thanks to Damien, aka bouncingcastle, who identified an serious missing condition check,
		/// prompting us to create this method.
		/// </summary>
		/// <param name="col">The TableColumn to evaluate</param>
		/// <returns>
		/// 	<c>true</c> if column is writable; otherwise, <c>false</c>.
		/// </returns>
		// Token: 0x060005C2 RID: 1474 RVA: 0x0001B390 File Offset: 0x00019590
		public static bool IsWritableColumn(TableSchema.TableColumn col)
		{
			return (!Utility.IsMatch(col.ColumnName, "CreatedBy") && !Utility.IsMatch(col.ColumnName, "CreatedOn") && !col.IsReadOnly && !col.IsPrimaryKey && !col.AutoIncrement) || col.IsForeignKey;
		}

		/// <summary>
		/// Performs a case-insensitive comparison of two passed strings.
		/// </summary>
		/// <param name="stringA">The string to compare with the second parameter</param>
		/// <param name="stringB">The string to compare with the first parameter</param>
		/// <returns>
		/// 	<c>true</c> if the strings match; otherwise, <c>false</c>.
		/// </returns>
		// Token: 0x060005C3 RID: 1475 RVA: 0x0001B3E1 File Offset: 0x000195E1
		public static bool IsMatch(string stringA, string stringB)
		{
			return string.Equals(stringA, stringB, StringComparison.InvariantCultureIgnoreCase);
		}

		/// <summary>
		/// Evaluates an array of strings to determine if at least one item is a match
		/// </summary>
		/// <param name="stringA">The base comparison string.</param>
		/// <param name="matchStrings">The match strings.</param>
		/// <returns></returns>
		// Token: 0x060005C4 RID: 1476 RVA: 0x0001B3EC File Offset: 0x000195EC
		public static bool MatchesOne(string stringA, params string[] matchStrings)
		{
			for (int i = 0; i < matchStrings.Length; i++)
			{
				if (Utility.IsMatch(stringA, matchStrings[i]))
				{
					return true;
				}
			}
			return false;
		}

		/// <summary>
		/// Performs a case-insensitive comparison of two passed strings, 
		/// with an option to trim the strings before comparison.
		/// </summary>
		/// <param name="stringA">The string to compare with the second parameter</param>
		/// <param name="stringB">The string to compare with the first parameter</param>
		/// <param name="trimStrings">if set to <c>true</c> strings will be trimmed before comparison.</param>
		/// <returns>
		/// 	<c>true</c> if the strings match; otherwise, <c>false</c>.
		/// </returns>
		// Token: 0x060005C5 RID: 1477 RVA: 0x0001B415 File Offset: 0x00019615
		public static bool IsMatch(string stringA, string stringB, bool trimStrings)
		{
			if (trimStrings)
			{
				return string.Equals(stringA.Trim(), stringB.Trim(), StringComparison.InvariantCultureIgnoreCase);
			}
			return string.Equals(stringA, stringB, StringComparison.InvariantCultureIgnoreCase);
		}

		/// <summary>
		/// Determines whether the passed string matches the passed RegEx pattern.
		/// </summary>
		/// <param name="inputString">The input string.</param>
		/// <param name="matchPattern">The RegEx match pattern.</param>
		/// <returns>
		/// 	<c>true</c> if the string matches the pattern; otherwise, <c>false</c>.
		/// </returns>
		// Token: 0x060005C6 RID: 1478 RVA: 0x0001B435 File Offset: 0x00019635
		public static bool IsRegexMatch(string inputString, string matchPattern)
		{
			return Regex.IsMatch(inputString, matchPattern, RegexOptions.IgnoreCase | RegexOptions.IgnorePatternWhitespace);
		}

		/// <summary>
		/// Strips any whitespace from the passed string using RegEx
		/// </summary>
		/// <param name="inputString">The string to strip of whitespace</param>
		/// <returns></returns>
		// Token: 0x060005C7 RID: 1479 RVA: 0x0001B440 File Offset: 0x00019640
		public static string StripWhitespace(string inputString)
		{
			if (!string.IsNullOrEmpty(inputString))
			{
				return Regex.Replace(inputString, "\\s", string.Empty);
			}
			return inputString;
		}

		/// <summary>
		/// Determine whether the passed string is numeric, by attempting to parse it to a double
		/// </summary>
		/// <param name="str">The string to evaluated for numeric conversion</param>
		/// <returns>
		/// 	<c>true</c> if the string can be converted to a number; otherwise, <c>false</c>.
		/// </returns>
		// Token: 0x060005C8 RID: 1480 RVA: 0x0001B45C File Offset: 0x0001965C
		public static bool IsStringNumeric(string str)
		{
			double num;
			return double.TryParse(str, NumberStyles.Float, NumberFormatInfo.CurrentInfo, out num);
		}

		/// <summary>
		/// Determines whether the specified column is a numeric data type.
		/// </summary>
		/// <param name="column">The TableColumn whose DbType will be evaluated</param>
		/// <returns>
		/// 	<c>true</c> if the specified column has a numeric DbType; otherwise, <c>false</c>.
		/// </returns>
		// Token: 0x060005C9 RID: 1481 RVA: 0x0001B47C File Offset: 0x0001967C
		public static bool IsNumeric(TableSchema.TableColumn column)
		{
			switch (column.DataType)
			{
			case DbType.Currency:
			case DbType.Decimal:
			case DbType.Double:
			case DbType.Int16:
			case DbType.Int32:
			case DbType.Int64:
			case DbType.Single:
				return true;
			}
			return false;
		}

		/// <summary>
		/// Determines whether the specified column is a string data type.
		/// </summary>
		/// <param name="column">The TableColumn whose DbType will be evaluated</param>
		/// <returns>
		/// 	<c>true</c> if the specified column has a string DbType; otherwise, <c>false</c>.
		/// </returns>
		// Token: 0x060005CA RID: 1482 RVA: 0x0001B4D0 File Offset: 0x000196D0
		public static bool IsString(TableSchema.TableColumn column)
		{
			DbType dataType = column.DataType;
			if (dataType != DbType.AnsiString && dataType != DbType.String)
			{
				switch (dataType)
				{
				case DbType.AnsiStringFixedLength:
				case DbType.StringFixedLength:
					break;
				default:
					return false;
				}
			}
			return true;
		}

		/// <summary>
		/// Determines whether the passed DbType supports null values.
		/// </summary>
		/// <param name="dbType">The DbType to evaluate</param>
		/// <returns>
		/// 	<c>true</c> if the DbType supports null values; otherwise, <c>false</c>.
		/// </returns>
		// Token: 0x060005CB RID: 1483 RVA: 0x0001B504 File Offset: 0x00019704
		public static bool IsNullableDbType(DbType dbType)
		{
			if (dbType <= DbType.Object)
			{
				switch (dbType)
				{
				case DbType.AnsiString:
				case DbType.Binary:
					break;
				default:
					if (dbType != DbType.Object)
					{
						return true;
					}
					break;
				}
			}
			else if (dbType != DbType.String)
			{
				switch (dbType)
				{
				case DbType.AnsiStringFixedLength:
				case DbType.StringFixedLength:
					break;
				default:
					return true;
				}
			}
			return false;
		}

		/// <summary>
		/// Determines whether the current web user is authenticated by evaluating the HTTP context.
		/// </summary>
		/// 	<c>true</c> if the user is authenticaed; otherwise, <c>false</c>.
		// Token: 0x060005CC RID: 1484 RVA: 0x0001B548 File Offset: 0x00019748
		public static bool UserIsAuthenticated()
		{
			HttpContext httpContext = HttpContext.Current;
			return httpContext.User != null && httpContext.User.Identity != null && !string.IsNullOrEmpty(httpContext.User.Identity.Name);
		}

		/// <summary>
		/// Determines if the passed-in type is AbstractRecord or ActiveRecord
		/// </summary>
		/// <typeparam name="T"></typeparam>
		/// <returns></returns>
		// Token: 0x060005CD RID: 1485 RVA: 0x0001B58C File Offset: 0x0001978C
		public static bool IsSubSonicType<T>()
		{
			Type typeFromHandle = typeof(T);
			return typeFromHandle.GetInterface(typeof(IRecordBase).FullName) != null || typeFromHandle.GetInterface(typeof(IActiveRecord).FullName) != null;
		}

		/// <summary>
		/// I can't remember why I created this method. :P
		/// </summary>
		/// <param name="dbType">The DbType to evaluate</param>
		/// <returns>
		/// 	<c>true</c> if the specified DbType is parsable; otherwise, <c>false</c>.
		/// </returns>
		// Token: 0x060005CE RID: 1486 RVA: 0x0001B5DC File Offset: 0x000197DC
		public static bool IsParsable(DbType dbType)
		{
			if (dbType <= DbType.Guid)
			{
				switch (dbType)
				{
				case DbType.AnsiString:
				case DbType.Binary:
					break;
				default:
					if (dbType != DbType.Guid)
					{
						return true;
					}
					break;
				}
			}
			else if (dbType != DbType.Object && dbType != DbType.String)
			{
				switch (dbType)
				{
				case DbType.AnsiStringFixedLength:
				case DbType.StringFixedLength:
					break;
				default:
					return true;
				}
			}
			return false;
		}

		/// <summary>
		/// Gets the default value for the DbType of a given TableColumn.
		/// </summary>
		/// <param name="col">The TableColumn to evaluate</param>
		/// <param name="language">The code generation language</param>
		/// <returns></returns>
		// Token: 0x060005CF RID: 1487 RVA: 0x0001B625 File Offset: 0x00019825
		public static string GetDefaultValue(TableSchema.TableColumn col, ICodeLanguage language)
		{
			return language.GetDefaultValue(col.ColumnName, col.DataType, false);
		}

		/// <summary>
		/// Gets the string representation of a .NET type for a given DbType.
		/// </summary>
		/// <param name="dbType">The DbType to be evaluated</param>
		/// <param name="isNullableColumn">if set to <c>true</c> the database column is designated nullable</param>
		/// <param name="language">The code generation language</param>
		/// <returns></returns>
		// Token: 0x060005D0 RID: 1488 RVA: 0x0001B63A File Offset: 0x0001983A
		public static string GetVariableType(DbType dbType, bool isNullableColumn, ICodeLanguage language)
		{
			return language.GetVariableType(dbType, isNullableColumn);
		}

		/// <summary>
		/// Returns the SqlDbType for a give DbType
		/// </summary>
		/// <param name="dbType">The DbType to evaluate</param>
		/// <returns></returns>
		// Token: 0x060005D1 RID: 1489 RVA: 0x0001B644 File Offset: 0x00019844
		public static SqlDbType GetSqlDBType(DbType dbType)
		{
			switch (dbType)
			{
			case DbType.AnsiString:
				return SqlDbType.VarChar;
			case DbType.Binary:
				return SqlDbType.VarBinary;
			case DbType.Byte:
				return SqlDbType.TinyInt;
			case DbType.Boolean:
				return SqlDbType.Bit;
			case DbType.Currency:
				return SqlDbType.Money;
			case DbType.Date:
				return SqlDbType.DateTime;
			case DbType.DateTime:
				return SqlDbType.DateTime;
			case DbType.Decimal:
				return SqlDbType.Decimal;
			case DbType.Double:
				return SqlDbType.Float;
			case DbType.Guid:
				return SqlDbType.UniqueIdentifier;
			case DbType.Int16:
				return SqlDbType.Int;
			case DbType.Int32:
				return SqlDbType.Int;
			case DbType.Int64:
				return SqlDbType.BigInt;
			case DbType.Object:
				return SqlDbType.Variant;
			case DbType.SByte:
				return SqlDbType.TinyInt;
			case DbType.Single:
				return SqlDbType.Real;
			case DbType.String:
				return SqlDbType.NVarChar;
			case DbType.Time:
				return SqlDbType.DateTime;
			case DbType.UInt16:
				return SqlDbType.Int;
			case DbType.UInt32:
				return SqlDbType.Int;
			case DbType.UInt64:
				return SqlDbType.BigInt;
			case DbType.VarNumeric:
				return SqlDbType.Decimal;
			case DbType.AnsiStringFixedLength:
				return SqlDbType.Char;
			case DbType.StringFixedLength:
				return SqlDbType.NChar;
			default:
				return SqlDbType.VarChar;
			}
		}

		/// <summary>
		/// Gets the string representation of the .NET type for a given DbType 
		/// </summary>
		/// <param name="dbType">The DbType to evaluate</param>
		/// <returns></returns>
		// Token: 0x060005D2 RID: 1490 RVA: 0x0001B6F8 File Offset: 0x000198F8
		public static string GetSystemType(DbType dbType)
		{
			switch (dbType)
			{
			case DbType.AnsiString:
				return "System.String";
			case DbType.Binary:
				return "System.Byte[]";
			case DbType.Byte:
				return "System.Byte";
			case DbType.Boolean:
				return "System.Boolean";
			case DbType.Currency:
				return "System.Decimal";
			case DbType.Date:
				return "System.DateTime";
			case DbType.DateTime:
				return "System.DateTime";
			case DbType.Decimal:
				return "System.Decimal";
			case DbType.Double:
				return "System.Double";
			case DbType.Guid:
				return "System.Guid";
			case DbType.Int16:
				return "System.Int16";
			case DbType.Int32:
				return "System.Int32";
			case DbType.Int64:
				return "System.Int64";
			case DbType.Object:
				return "System.Object";
			case DbType.SByte:
				return "System.SByte";
			case DbType.Single:
				return "System.Single";
			case DbType.String:
				return "System.String";
			case DbType.Time:
				return "System.TimeSpan";
			case DbType.UInt16:
				return "System.UInt16";
			case DbType.UInt32:
				return "System.UInt32";
			case DbType.UInt64:
				return "System.UInt64";
			case DbType.VarNumeric:
				return "System.Decimal";
			case DbType.AnsiStringFixedLength:
				return "System.String";
			case DbType.StringFixedLength:
				return "System.String";
			default:
				return "System.String";
			}
		}

		/// <summary>
		/// Converts the passed byte array to a string
		/// </summary>
		/// <param name="arrInput">The byte array to convert to a string</param>
		/// <returns></returns>
		// Token: 0x060005D3 RID: 1491 RVA: 0x0001B808 File Offset: 0x00019A08
		public static string ByteArrayToString(byte[] arrInput)
		{
			StringBuilder stringBuilder = new StringBuilder(arrInput.Length * 2);
			for (int i = 0; i < arrInput.Length; i++)
			{
				stringBuilder.Append(arrInput[i].ToString("x2"));
			}
			return stringBuilder.ToString();
		}

		/// <summary>
		/// Converts the passed string to a byte array.
		/// </summary>
		/// <param name="str">The string to convert to a byte array</param>
		/// <returns></returns>
		// Token: 0x060005D4 RID: 1492 RVA: 0x0001B84C File Offset: 0x00019A4C
		public static byte[] StringToByteArray(string str)
		{
			Encoding ascii = Encoding.ASCII;
			Encoding unicode = Encoding.Unicode;
			byte[] bytes = unicode.GetBytes(str);
			return Encoding.Convert(unicode, ascii, bytes);
		}

		/// <summary>
		/// Prefixes the passed parameter value with the provider specific parameter prefix.
		/// </summary>
		/// <param name="parameter">The parameter to evaluate</param>
		/// <param name="provider">The provider where the parameter will be used</param>
		/// <returns></returns>
		// Token: 0x060005D5 RID: 1493 RVA: 0x0001B878 File Offset: 0x00019A78
		public static string PrefixParameter(string parameter, DataProvider provider)
		{
			if (provider == null)
			{
				provider = DataService.Provider;
			}
			string parameterPrefix = provider.GetParameterPrefix();
			if (!parameter.StartsWith(parameterPrefix))
			{
				parameter = parameterPrefix + parameter.Replace(" ", string.Empty);
			}
			return parameter;
		}

		/// <summary>
		/// Helper method to format a specific passed string as a SQL function
		/// </summary>
		/// <param name="functionName">Name of the function</param>
		/// <param name="columnName">Name of the column that the function will evaluate</param>
		/// <param name="isDistinct">If set to <c>true</c> a DISTINCT query is performed</param>
		/// <param name="provider">The provider that the function is being created for</param>
		/// <returns></returns>
		// Token: 0x060005D6 RID: 1494 RVA: 0x0001B8B8 File Offset: 0x00019AB8
		public static string MakeFunction(string functionName, string columnName, bool isDistinct, DataProvider provider)
		{
			if (isDistinct)
			{
				return string.Concat(new string[]
				{
					functionName,
					"(",
					"DISTINCT ",
					provider.DelimitDbName(columnName),
					")"
				});
			}
			return Utility.MakeFunction(functionName, columnName, provider);
		}

		/// <summary>
		/// Helper method to format a specific passed string as a SQL function
		/// </summary>
		/// <param name="functionName">Name of the function</param>
		/// <param name="columnName">Name of the column that the function will evaluate</param>
		/// <param name="provider">The provider that the function is being created for</param>
		/// <returns></returns>
		// Token: 0x060005D7 RID: 1495 RVA: 0x0001B904 File Offset: 0x00019B04
		public static string MakeFunction(string functionName, string columnName, DataProvider provider)
		{
			return functionName + "(" + provider.DelimitDbName(columnName) + ")";
		}

		/// <summary>
		/// Fully qualifies qualifies a column name using the [table].[column] format (SQL Server),
		/// or other format appropriate to a given provider.
		/// </summary>
		/// <param name="tableName">Name of the table</param>
		/// <param name="columnName">Name of the column</param>
		/// <param name="provider">The provider that the format is being qualified for</param>
		/// <returns></returns>
		// Token: 0x060005D8 RID: 1496 RVA: 0x0001B920 File Offset: 0x00019B20
		public static string QualifyColumnName(string tableName, string columnName, DataProvider provider)
		{
			string text = provider.DelimitDbName(tableName);
			if (!string.IsNullOrEmpty(text))
			{
				return text + "." + provider.DelimitDbName(columnName);
			}
			return provider.DelimitDbName(columnName);
		}

		/// <summary>
		/// Fully qualifies a table reference using the [schema].[table] format (SQL Server),
		/// or other format appropriate to a given provider.
		/// </summary>
		/// <param name="schemaName">Name of the schema</param>
		/// <param name="tableName">Name of the table</param>
		/// <param name="provider">The provider that the format is being qualified for</param>
		/// <returns></returns>
		// Token: 0x060005D9 RID: 1497 RVA: 0x0001B958 File Offset: 0x00019B58
		public static string QualifyTableName(string schemaName, string tableName, DataProvider provider)
		{
			string str = string.IsNullOrEmpty(schemaName) ? string.Empty : (provider.DelimitDbName(schemaName) + ".");
			return str + provider.DelimitDbName(tableName);
		}

		/// <summary>
		/// Fully qualifies a table reference using the [schema].[table] format (SQL Server),
		/// or other format appropriate to a given provider.
		/// </summary>
		/// <param name="table">The TableSchema.Table whose name will be qualified</param>
		/// <returns></returns>
		// Token: 0x060005DA RID: 1498 RVA: 0x0001B993 File Offset: 0x00019B93
		public static string QualifyTableName(TableSchema.Table table)
		{
			return Utility.QualifyTableName(table.SchemaName, table.TableName, table.Provider);
		}

		/// <summary>
		/// Creates provider specfic string representation of a parameter assignment.
		/// For example, '@param = value'
		/// </summary>
		/// <param name="columnName">Name of the column</param>
		/// <param name="parameterName">Name of the parameter</param>
		/// <param name="provider">The provider that the parameter assignment is being created for</param>
		/// <returns></returns>
		// Token: 0x060005DB RID: 1499 RVA: 0x0001B9AC File Offset: 0x00019BAC
		public static string MakeParameterAssignment(string columnName, string parameterName, DataProvider provider)
		{
			return provider.DelimitDbName(columnName) + " = " + Utility.PrefixParameter(parameterName, provider);
		}

		/// <summary>
		/// Using a set of criteria including primary/foreign key references and positions,
		/// determines whether or not a given TableSchema.Table should be considered a mapping table.
		/// </summary>
		/// <param name="schema">The TableSchema.Table to evaluate.</param>
		/// <param name="relatedTableColumn">The name of a the related table column for evaluation</param>
		/// <returns>
		/// 	<c>true</c> if the it's a mapping table ; otherwise, <c>false</c>.
		/// </returns>
		// Token: 0x060005DC RID: 1500 RVA: 0x0001B9C8 File Offset: 0x00019BC8
		public static bool IsMappingTable(TableSchema.Table schema, string relatedTableColumn)
		{
			return (schema.Columns.Count == 2 && schema.Columns[0].IsPrimaryKey && schema.Columns[0].IsForeignKey && schema.Columns[1].IsPrimaryKey && schema.Columns[1].IsForeignKey && (Utility.IsMatch(schema.Columns[0].ColumnName, relatedTableColumn) || Utility.IsMatch(schema.Columns[1].ColumnName, relatedTableColumn))) || (schema.Columns.Count == 3 && schema.Columns[0].IsPrimaryKey && !schema.Columns[0].IsForeignKey && schema.Columns[1].IsPrimaryKey && schema.Columns[1].IsForeignKey && schema.Columns[2].IsPrimaryKey && schema.Columns[2].IsForeignKey && (Utility.IsMatch(schema.Columns[1].ColumnName, relatedTableColumn) || Utility.IsMatch(schema.Columns[2].ColumnName, relatedTableColumn)));
		}

		/// <summary>
		/// Using a set of criteria including primary/foreign key references and positions,
		/// determines whether or not a given TableSchema.Table should be considered a mapping table.
		/// </summary>
		/// <param name="schema">The TableSchema.Table to evaluate.</param>
		/// <returns>
		/// 	<c>true</c> if the it's a mapping table ; otherwise, <c>false</c>.
		/// </returns>
		// Token: 0x060005DD RID: 1501 RVA: 0x0001BB24 File Offset: 0x00019D24
		public static bool IsMappingTable(TableSchema.Table schema)
		{
			return (schema.Columns.Count == 2 && schema.Columns[0].IsPrimaryKey && schema.Columns[0].IsForeignKey && schema.Columns[1].IsPrimaryKey && schema.Columns[1].IsForeignKey) || (schema.Columns.Count == 3 && schema.Columns[0].IsPrimaryKey && !schema.Columns[0].IsForeignKey && schema.Columns[1].IsPrimaryKey && schema.Columns[1].IsForeignKey && schema.Columns[2].IsPrimaryKey && schema.Columns[2].IsForeignKey);
		}

		/// <summary>
		/// Returns a default setting per data type
		/// </summary>
		/// <param name="column">The TableSchema.TableColumn to evaluate</param>
		/// <returns></returns>
		// Token: 0x060005DE RID: 1502 RVA: 0x0001BC10 File Offset: 0x00019E10
		public static object GetDefaultSetting(TableSchema.TableColumn column)
		{
			if (column.IsNullable)
			{
				return null;
			}
			if (Utility.IsMatch(column.ColumnName, "CreatedOn") || Utility.IsMatch(column.ColumnName, "ModifiedOn"))
			{
				return column.Table.Provider.Now;
			}
			if (Utility.IsLogicalDeleteColumn(column.ColumnName))
			{
				return false;
			}
			DbType dataType = column.DataType;
			if (dataType <= DbType.Guid)
			{
				switch (dataType)
				{
				case DbType.AnsiString:
					break;
				case DbType.Binary:
				case DbType.Byte:
				case DbType.Currency:
					goto IL_D7;
				case DbType.Boolean:
					return false;
				case DbType.Date:
				case DbType.DateTime:
					return new DateTime(1900, 1, 1);
				default:
					if (dataType != DbType.Guid)
					{
						goto IL_D7;
					}
					return Guid.Empty;
				}
			}
			else if (dataType != DbType.String)
			{
				switch (dataType)
				{
				case DbType.AnsiStringFixedLength:
				case DbType.StringFixedLength:
				case DbType.Xml:
					break;
				case (DbType)24:
					goto IL_D7;
				default:
					goto IL_D7;
				}
			}
			return string.Empty;
			IL_D7:
			return 0;
		}

		/// <summary>
		/// Gets the default value for System.Web.UI.Control based on Control type and underly DbType of the
		/// mapped TableSchema.TableColumn
		/// </summary>
		/// <param name="col">The TableColumn mapped to the control</param>
		/// <param name="ctrl">The control that is being evaluated</param>
		/// <param name="isAdd">if set to <c>true</c> returns the value for a new object; otherwise the value for an updated one.</param>
		/// <param name="returnDBNull">If set to <c>true</c> will return DbNull values; otherwise return null</param>
		/// <returns></returns>
		// Token: 0x060005DF RID: 1503 RVA: 0x0001BCFC File Offset: 0x00019EFC
		public static object GetDefaultControlValue(TableSchema.TableColumn col, Control ctrl, bool isAdd, bool returnDBNull)
		{
			object obj = null;
			string columnName = col.ColumnName;
			if (Utility.IsMatch(columnName, "ModifiedBy"))
			{
				obj = HttpContext.Current.User.Identity.Name;
			}
			else if (Utility.IsMatch(columnName, "ModifiedOn"))
			{
				obj = col.Table.Provider.Now;
			}
			else if (Utility.IsMatch(columnName, "CreatedBy"))
			{
				if (isAdd)
				{
					obj = HttpContext.Current.User.Identity.Name;
				}
				else if (ctrl != null)
				{
					obj = ((Label)ctrl).Text;
				}
			}
			else if (Utility.IsMatch(columnName, "CreatedOn"))
			{
				if (isAdd)
				{
					obj = col.Table.Provider.Now;
				}
				else if (ctrl != null)
				{
					obj = ((Label)ctrl).Text;
				}
			}
			else if (ctrl is TextBox)
			{
				obj = ((TextBox)ctrl).Text;
			}
			else if (ctrl is CheckBox)
			{
				obj = ((CheckBox)ctrl).Checked;
			}
			else if (ctrl is DropDownList)
			{
				obj = ((DropDownList)ctrl).SelectedValue;
			}
			else if (ctrl is System.Web.UI.WebControls.Calendar)
			{
				System.Web.UI.WebControls.Calendar calendar = (System.Web.UI.WebControls.Calendar)ctrl;
				if (calendar.SelectedDate > DateTime.MinValue)
				{
					obj = ((System.Web.UI.WebControls.Calendar)ctrl).SelectedDate;
				}
				else if (!col.IsNullable)
				{
					obj = col.Table.Provider.Now;
				}
			}
			else if (ctrl is Label)
			{
				obj = ((Label)ctrl).Text;
			}
			if (!col.IsPrimaryKey && !col.AutoIncrement && (obj == null || obj.ToString().Length == 0))
			{
				if (col.IsNullable)
				{
					obj = (returnDBNull ? DBNull.Value : null);
				}
				else
				{
					obj = Utility.GetDefaultSetting(col);
				}
			}
			return obj;
		}

		/// <summary>
		/// Returns an Object with the specified Type and whose value is equivalent to the specified object.
		/// </summary>
		/// <param name="value">An Object that implements the IConvertible interface.</param>
		/// <param name="conversionType">The Type to which value is to be converted.</param>
		/// <returns>
		/// An object whose Type is conversionType (or conversionType's underlying type if conversionType
		/// is Nullable&lt;&gt;) and whose value is equivalent to value. -or- a null reference, if value is a null
		/// reference and conversionType is not a value type.
		/// </returns>
		/// <remarks>
		/// This method exists as a workaround to System.Convert.ChangeType(Object, Type) which does not handle
		/// nullables as of version 2.0 (2.0.50727.42) of the .NET Framework. The idea is that this method will
		/// be deleted once Convert.ChangeType is updated in a future version of the .NET Framework to handle
		/// nullable types, so we want this to behave as closely to Convert.ChangeType as possible.
		/// This method was written by Peter Johnson at:
		/// http://aspalliance.com/author.aspx?uId=1026.
		/// </remarks>
		// Token: 0x060005E0 RID: 1504 RVA: 0x0001BED4 File Offset: 0x0001A0D4
		public static object ChangeType(object value, Type conversionType)
		{
			if (conversionType == null)
			{
				throw new ArgumentNullException("conversionType");
			}
			if (conversionType.IsGenericType && conversionType.GetGenericTypeDefinition().Equals(typeof(Nullable<>)))
			{
				if (value == null)
				{
					return null;
				}
				NullableConverter nullableConverter = new NullableConverter(conversionType);
				conversionType = nullableConverter.UnderlyingType;
			}
			return Convert.ChangeType(value, conversionType);
		}

		/// <summary>
		/// Reformats the passed string from camelCase to ProperCase
		/// </summary>
		/// <param name="sIn">The string to reformat to proper case</param>
		/// <returns></returns>
		// Token: 0x060005E1 RID: 1505 RVA: 0x0001BF2C File Offset: 0x0001A12C
		public static string ParseCamelToProper(string sIn)
		{
			if (Validation.IsUpperCase(sIn))
			{
				return sIn;
			}
			char[] array = sIn.ToCharArray();
			StringBuilder stringBuilder = new StringBuilder();
			int num = 0;
			if (sIn.Contains("ID"))
			{
				stringBuilder.Append(array[0]);
				stringBuilder.Append(sIn.Substring(1, sIn.Length - 1));
			}
			else
			{
				foreach (char c in array)
				{
					if (num == 0)
					{
						stringBuilder.Append(" ");
						stringBuilder.Append(c.ToString().ToUpper());
					}
					else if (char.IsUpper(c))
					{
						stringBuilder.Append(" ");
						stringBuilder.Append(c);
					}
					else
					{
						stringBuilder.Append(c);
					}
					num++;
				}
			}
			string input = stringBuilder.ToString().Trim();
			return Regex.Replace(input, "(?<=[A-Z]) (?=[A-Z])", string.Empty);
		}

		/// <summary>
		/// Reformats the passed string to ProperCase
		/// </summary>
		/// <param name="sIn">The string to reformat to proper case</param>
		/// <returns></returns>
		// Token: 0x060005E2 RID: 1506 RVA: 0x0001C00C File Offset: 0x0001A20C
		public static string GetProperName(string sIn)
		{
			return Inflector.ToPascalCase(sIn);
		}

		/// <summary>
		/// Gets the name of the proper.
		/// </summary>
		/// <param name="sIn">The s in.</param>
		/// <param name="provider">The provider.</param>
		/// <returns></returns>
		// Token: 0x060005E3 RID: 1507 RVA: 0x0001C024 File Offset: 0x0001A224
		public static string GetProperName(string sIn, DataProvider provider)
		{
			string text = sIn;
			if (provider.FixDatabaseObjectCasing)
			{
				text = Inflector.ToPascalCase(text, provider.RemoveUnderscores);
			}
			return text;
		}

		/// <summary>
		/// Plurals to singular.
		/// </summary>
		/// <param name="sIn">The s in.</param>
		/// <returns></returns>
		// Token: 0x060005E4 RID: 1508 RVA: 0x0001C049 File Offset: 0x0001A249
		public static string PluralToSingular(string sIn)
		{
			return Inflector.MakeSingular(sIn);
		}

		/// <summary>
		/// Singulars to plural.
		/// </summary>
		/// <param name="sIn">The s in.</param>
		/// <returns></returns>
		// Token: 0x060005E5 RID: 1509 RVA: 0x0001C051 File Offset: 0x0001A251
		public static string SingularToPlural(string sIn)
		{
			return Inflector.MakePlural(sIn);
		}

		/// <summary>
		/// Keys the word check.
		/// </summary>
		/// <param name="word">The word.</param>
		/// <param name="table">The table.</param>
		/// <param name="appendWith">The append with.</param>
		/// <returns></returns>
		// Token: 0x060005E6 RID: 1510 RVA: 0x0001C05C File Offset: 0x0001A25C
		public static string KeyWordCheck(string word, string table, string appendWith)
		{
			string result = word + appendWith;
			if (word == table)
			{
				return result;
			}
			string text = word.ToLower();
			string key;
			switch (key = text)
			{
			case "abstract":
			case "as":
			case "base":
			case "bool":
			case "break":
			case "byte":
			case "case":
			case "catch":
			case "char":
			case "checked":
			case "class":
			case "const":
			case "continue":
			case "date":
			case "datetime":
			case "decimal":
			case "default":
			case "delegate":
			case "do":
			case "double":
			case "else":
			case "enum":
			case "event":
			case "explicit":
			case "extern":
			case "false":
			case "finally":
			case "fixed":
			case "float":
			case "for":
			case "foreach":
			case "goto":
			case "if":
			case "implicit":
			case "in":
			case "int":
			case "interface":
			case "internal":
			case "is":
			case "lock":
			case "long":
			case "namespace":
			case "new":
			case "null":
			case "object":
			case "operator":
			case "out":
			case "override":
			case "params":
			case "private":
			case "protected":
			case "public":
			case "readonly":
			case "ref":
			case "return":
			case "sbyte":
			case "sealed":
			case "short":
			case "sizeof":
			case "stackalloc":
			case "static":
			case "string":
			case "struct":
			case "switch":
			case "this":
			case "throw":
			case "true":
			case "try":
			case "typecode":
			case "typeof":
			case "uint":
			case "ulong":
			case "unchecked":
			case "unsafe":
			case "ushort":
			case "using":
			case "virtual":
			case "volatile":
			case "void":
			case "while":
			case "get":
			case "partial":
			case "set":
			case "value":
			case "where":
			case "yield":
			case "alias":
			case "addHandler":
			case "ansi":
			case "assembly":
			case "auto":
			case "binary":
			case "byref":
			case "byval":
			case "custom":
			case "directcast":
			case "each":
			case "elseif":
			case "end":
			case "error":
			case "friend":
			case "global":
			case "handles":
			case "implements":
			case "lib":
			case "loop":
			case "me":
			case "module":
			case "mustinherit":
			case "mustoverride":
			case "mybase":
			case "myclass":
			case "narrowing":
			case "next":
			case "nothing":
			case "notinheritable":
			case "notoverridable":
			case "of":
			case "off":
			case "on":
			case "option":
			case "optional":
			case "overloads":
			case "overridable":
			case "overrides":
			case "paramarray":
			case "preserve":
			case "property":
			case "raiseevent":
			case "resume":
			case "shadows":
			case "shared":
			case "step":
			case "structure":
			case "text":
			case "then":
			case "to":
			case "trycast":
			case "unicode":
			case "until":
			case "when":
			case "widening":
			case "withevents":
			case "writeonly":
			case "compare":
			case "isfalse":
			case "istrue":
			case "mid":
			case "strict":
			case "schema":
				return result;
			}
			return word;
		}

		/// <summary>
		/// Keys the word check.
		/// </summary>
		/// <param name="word">The word.</param>
		/// <param name="table">The table.</param>
		/// <param name="provider">The provider.</param>
		/// <returns></returns>
		// Token: 0x060005E7 RID: 1511 RVA: 0x0001CAF8 File Offset: 0x0001ACF8
		public static string KeyWordCheck(string word, string table, DataProvider provider)
		{
			string appendWith = "X";
			if (!string.IsNullOrEmpty(provider.AppendWith))
			{
				appendWith = provider.AppendWith;
			}
			return Utility.KeyWordCheck(word, table, appendWith);
		}

		/// <summary>
		/// Keys the word VB check.
		/// </summary>
		/// <param name="word">The word.</param>
		/// <param name="table">The table.</param>
		/// <param name="provider">The provider.</param>
		/// <returns></returns>
		// Token: 0x060005E8 RID: 1512 RVA: 0x0001CB27 File Offset: 0x0001AD27
		public static string KeyWordVBCheck(string word, string table, DataProvider provider)
		{
			return Utility.KeyWordCheck(word, table, provider);
		}

		/// <summary>
		/// Fasts the replace.
		/// </summary>
		/// <param name="original">The original.</param>
		/// <param name="pattern">The pattern.</param>
		/// <param name="replacement">The replacement.</param>
		/// <returns></returns>
		// Token: 0x060005E9 RID: 1513 RVA: 0x0001CB31 File Offset: 0x0001AD31
		public static string FastReplace(string original, string pattern, string replacement)
		{
			return Utility.FastReplace(original, pattern, replacement, StringComparison.InvariantCultureIgnoreCase);
		}

		/// <summary>
		/// Fasts the replace.
		/// </summary>
		/// <param name="original">The original.</param>
		/// <param name="pattern">The pattern.</param>
		/// <param name="replacement">The replacement.</param>
		/// <param name="comparisonType">Type of the comparison.</param>
		/// <returns></returns>
		// Token: 0x060005EA RID: 1514 RVA: 0x0001CB3C File Offset: 0x0001AD3C
		public static string FastReplace(string original, string pattern, string replacement, StringComparison comparisonType)
		{
			if (original == null)
			{
				return null;
			}
			if (string.IsNullOrEmpty(pattern))
			{
				return original;
			}
			int length = pattern.Length;
			int num = -1;
			int num2 = 0;
			StringBuilder stringBuilder = new StringBuilder();
			for (;;)
			{
				num = original.IndexOf(pattern, num + 1, comparisonType);
				if (num < 0)
				{
					break;
				}
				stringBuilder.Append(original, num2, num - num2);
				stringBuilder.Append(replacement);
				num2 = num + length;
			}
			stringBuilder.Append(original, num2, original.Length - num2);
			return stringBuilder.ToString();
		}

		/// <summary>
		/// Strips the text.
		/// </summary>
		/// <param name="inputString">The input string.</param>
		/// <param name="stripString">The strip string.</param>
		/// <returns></returns>
		// Token: 0x060005EB RID: 1515 RVA: 0x0001CBAC File Offset: 0x0001ADAC
		public static string StripText(string inputString, string stripString)
		{
			if (!string.IsNullOrEmpty(stripString))
			{
				string[] array = stripString.Split(new char[]
				{
					','
				});
				for (int i = 0; i < array.Length; i++)
				{
					if (!string.IsNullOrEmpty(inputString))
					{
						inputString = Regex.Replace(inputString, array[i], string.Empty);
					}
				}
			}
			return inputString;
		}

		/// <summary>
		/// Gets the name of the parameter.
		/// </summary>
		/// <param name="name">The name.</param>
		/// <param name="provider">The provider.</param>
		/// <returns></returns>
		// Token: 0x060005EC RID: 1516 RVA: 0x0001CBFC File Offset: 0x0001ADFC
		public static string GetParameterName(string name, DataProvider provider)
		{
			if (string.IsNullOrEmpty(name))
			{
				return string.Empty;
			}
			string text = Utility.Replace(name, provider.StripParamText, string.Empty, provider.RemoveUnderscores);
			text = Utility.GetProperName(text, provider);
			text = (Utility.IsStringNumeric(text) ? ("_" + text) : text);
			text = Utility.StripNonAlphaNumeric(text);
			text = text.Replace("@", string.Empty);
			text = text.Trim();
			return Utility.KeyWordCheck(text, string.Empty, provider);
		}

		/// <summary>
		/// Replaces most non-alpha-numeric chars
		/// </summary>
		/// <param name="sIn">The s in.</param>
		/// <returns></returns>
		// Token: 0x060005ED RID: 1517 RVA: 0x0001CC7B File Offset: 0x0001AE7B
		public static string StripNonAlphaNumeric(string sIn)
		{
			return Utility.StripNonAlphaNumeric(sIn, " ".ToCharArray()[0]);
		}

		/// <summary>
		/// Replaces most non-alpha-numeric chars
		/// </summary>
		/// <param name="sIn">The s in.</param>
		/// <param name="cReplace">The placeholder character to use for replacement</param>
		/// <returns></returns>
		// Token: 0x060005EE RID: 1518 RVA: 0x0001CC90 File Offset: 0x0001AE90
		public static string StripNonAlphaNumeric(string sIn, char cReplace)
		{
			StringBuilder stringBuilder = new StringBuilder(sIn);
			for (int i = 0; i < ".'?\\/><$!@%^*&+,;:\"(){}[]|-#".Length; i++)
			{
				stringBuilder.Replace(".'?\\/><$!@%^*&+,;:\"(){}[]|-#"[i], cReplace);
			}
			stringBuilder.Replace(cReplace.ToString(), string.Empty);
			return stringBuilder.ToString();
		}

		/// <summary>
		/// Replaces any matches found in word from list.
		/// </summary>
		/// <param name="word">The string to check against.</param>
		/// <param name="find">A comma separated list of values to replace.</param>
		/// <param name="replaceWith">The value to replace with.</param>
		/// <param name="removeUnderscores">Whether or not underscores will be kept.</param>
		/// <returns></returns>
		// Token: 0x060005EF RID: 1519 RVA: 0x0001CCE8 File Offset: 0x0001AEE8
		public static string Replace(string word, string find, string replaceWith, bool removeUnderscores)
		{
			string[] array = Utility.Split(find);
			string text = word;
			foreach (string text2 in array)
			{
				if (text2.Length > 0)
				{
					text = text.Replace(text2, replaceWith);
				}
			}
			if (removeUnderscores)
			{
				return text.Replace(" ", string.Empty).Replace("_", string.Empty).Trim();
			}
			return text.Replace(" ", string.Empty).Trim();
		}

		/// <summary>
		/// Finds a match in word using comma separted list.
		/// </summary>
		/// <param name="word">The string to check against.</param>
		/// <param name="list">A comma separted list of values to find.</param>
		/// <returns>
		/// true if a match is found or list is empty, otherwise false.
		/// </returns>
		// Token: 0x060005F0 RID: 1520 RVA: 0x0001CD68 File Offset: 0x0001AF68
		public static bool StartsWith(string word, string list)
		{
			if (string.IsNullOrEmpty(list))
			{
				return true;
			}
			string[] array = Utility.Split(list);
			foreach (string value in array)
			{
				if (word.StartsWith(value, StringComparison.CurrentCultureIgnoreCase))
				{
					return true;
				}
			}
			return false;
		}

		/// <summary>
		/// A custom split method
		/// </summary>
		/// <param name="list">A list of values separated by either ", " or ","</param>
		/// <returns></returns>
		// Token: 0x060005F1 RID: 1521 RVA: 0x0001CDB0 File Offset: 0x0001AFB0
		public static string[] Split(string list)
		{
			string[] result;
			try
			{
				result = list.Split(new string[]
				{
					", ",
					","
				}, StringSplitOptions.RemoveEmptyEntries);
			}
			catch
			{
				result = new string[]
				{
					string.Empty
				};
			}
			return result;
		}

		/// <summary>
		/// Shortens the text.
		/// </summary>
		/// <param name="sIn">The s in.</param>
		/// <param name="length">The length.</param>
		/// <returns></returns>
		// Token: 0x060005F2 RID: 1522 RVA: 0x0001CE04 File Offset: 0x0001B004
		public static string ShortenText(object sIn, int length)
		{
			string text = sIn.ToString();
			if (text.Length > length)
			{
				text = text.Substring(0, length) + " ...";
			}
			return text;
		}

		/// <summary>
		/// Gets the length of the effective max.
		/// </summary>
		/// <param name="tableColumn">The table column.</param>
		/// <returns></returns>
		// Token: 0x060005F3 RID: 1523 RVA: 0x0001CE35 File Offset: 0x0001B035
		public static int GetEffectiveMaxLength(TableSchema.TableColumn tableColumn)
		{
			if (tableColumn.DataType == DbType.String && tableColumn.MaxLength == -1)
			{
				return int.MaxValue;
			}
			return tableColumn.MaxLength;
		}

		// Token: 0x060005F4 RID: 1524 RVA: 0x0001CE58 File Offset: 0x0001B058
		public static TableSchema.TableColumn GetDisplayTableColumn(TableSchema.Table table)
		{
			if (table.Columns.Count == 1)
			{
				return table.Columns[0];
			}
			if (table.Columns.Count > 1 && table.Columns[1].IsString)
			{
				return table.Columns[1];
			}
			foreach (TableSchema.TableColumn tableColumn in table.Columns)
			{
				if (tableColumn.IsString)
				{
					return tableColumn;
				}
			}
			return table.Columns[1];
		}

		/// <summary>
		/// Checks the length of the string.
		/// </summary>
		/// <param name="stringToCheck">The string to check.</param>
		/// <param name="maxLength">Length of the max.</param>
		/// <returns></returns>
		// Token: 0x060005F5 RID: 1525 RVA: 0x0001CF08 File Offset: 0x0001B108
		public static string CheckStringLength(string stringToCheck, int maxLength)
		{
			if (stringToCheck.Length <= maxLength)
			{
				return stringToCheck;
			}
			string result;
			if (stringToCheck.Length > maxLength && stringToCheck.IndexOf(" ") == -1)
			{
				result = stringToCheck.Substring(0, maxLength) + "...";
			}
			else if (stringToCheck.Length > 0)
			{
				result = stringToCheck.Substring(0, maxLength) + "...";
			}
			else
			{
				result = stringToCheck;
			}
			return result;
		}

		// Token: 0x060005F6 RID: 1526 RVA: 0x0001CF6D File Offset: 0x0001B16D
		[Obsolete("Obsolete and marked for removal. Update references to use Sugar.Strings.StripHTML()")]
		public static string StripHTML(string htmlString)
		{
			return Strings.StripHTML(htmlString);
		}

		// Token: 0x060005F7 RID: 1527 RVA: 0x0001CF75 File Offset: 0x0001B175
		[Obsolete("Obsolete and marked for removal. Update references to use Sugar.Strings.StripHTML()")]
		public static string StripHTML(string htmlString, string htmlPlaceHolder)
		{
			return Strings.StripHTML(htmlString, htmlPlaceHolder);
		}

		// Token: 0x060005F8 RID: 1528 RVA: 0x0001CF80 File Offset: 0x0001B180
		[Obsolete("Obsolete and marked for removal.")]
		public static string StripHTML(string htmlString, string htmlPlaceHolder, bool stripExcessSpaces)
		{
			string text = Regex.Replace(htmlString, "<(.|\\n)*?>", htmlPlaceHolder);
			text = text.Replace("&nbsp;", string.Empty);
			text = text.Replace("&amp;", "&");
			if (stripExcessSpaces)
			{
				char[] separator = new char[]
				{
					' '
				};
				string[] array = text.Split(separator, StringSplitOptions.RemoveEmptyEntries);
				StringBuilder stringBuilder = new StringBuilder();
				foreach (string value in array)
				{
					stringBuilder.Append(value);
					stringBuilder.Append(" ");
				}
				return stringBuilder.ToString().Trim();
			}
			return text;
		}

		/// <summary>
		/// Strings to enum.
		/// </summary>
		/// <param name="t">The t.</param>
		/// <param name="Value">The value.</param>
		/// <returns></returns>
		// Token: 0x060005F9 RID: 1529 RVA: 0x0001D020 File Offset: 0x0001B220
		public static object StringToEnum(Type t, string Value)
		{
			object result = null;
			foreach (FieldInfo fieldInfo in t.GetFields())
			{
				if (Utility.IsMatch(fieldInfo.Name, Value))
				{
					result = fieldInfo.GetValue(null);
				}
			}
			return result;
		}

		/// <summary>
		/// Gets the site root.
		/// </summary>
		/// <returns></returns>
		// Token: 0x060005FA RID: 1530 RVA: 0x0001D060 File Offset: 0x0001B260
		public static string GetSiteRoot()
		{
			string text = HttpContext.Current.Request.ServerVariables["SERVER_PORT"];
			if (text == null || text == "80" || text == "443")
			{
				text = string.Empty;
			}
			else
			{
				text = ":" + text;
			}
			string text2 = HttpContext.Current.Request.ServerVariables["SERVER_PORT_SECURE"];
			if (text2 == null || text2 == "0")
			{
				text2 = "http://";
			}
			else
			{
				text2 = "https://";
			}
			string text3 = HttpContext.Current.Request.ApplicationPath;
			if (text3 == "/")
			{
				text3 = string.Empty;
			}
			return text2 + HttpContext.Current.Request.ServerVariables["SERVER_NAME"] + text + text3;
		}

		/// <summary>
		/// Gets the parameter.
		/// </summary>
		/// <param name="sParam">The s param.</param>
		/// <returns></returns>
		// Token: 0x060005FB RID: 1531 RVA: 0x0001D136 File Offset: 0x0001B336
		public static string GetParameter(string sParam)
		{
			if (HttpContext.Current.Request.QueryString[sParam] != null)
			{
				return HttpContext.Current.Request[sParam];
			}
			return string.Empty;
		}

		/// <summary>
		/// Gets the int parameter.
		/// </summary>
		/// <param name="sParam">The s param.</param>
		/// <returns></returns>
		// Token: 0x060005FC RID: 1532 RVA: 0x0001D168 File Offset: 0x0001B368
		public static int GetIntParameter(string sParam)
		{
			int result = 0;
			if (HttpContext.Current.Request.QueryString[sParam] != null)
			{
				string text = HttpContext.Current.Request[sParam];
				if (!string.IsNullOrEmpty(text))
				{
					int.TryParse(text, out result);
				}
			}
			return result;
		}

		/// <summary>
		/// Gets the GUID parameter.
		/// </summary>
		/// <param name="sParam">The s param.</param>
		/// <returns></returns>
		// Token: 0x060005FD RID: 1533 RVA: 0x0001D1B4 File Offset: 0x0001B3B4
		public static Guid GetGuidParameter(string sParam)
		{
			Guid empty = Guid.Empty;
			if (HttpContext.Current.Request.QueryString[sParam] != null)
			{
				string text = HttpContext.Current.Request[sParam];
				if (Validation.IsGuid(text))
				{
					empty = new Guid(text);
				}
			}
			return empty;
		}

		/// <summary>
		/// Gets the random string.
		/// </summary>
		/// <returns></returns>
		// Token: 0x060005FE RID: 1534 RVA: 0x0001D200 File Offset: 0x0001B400
		public static string GetRandomString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(Utility.RandomString(4, false));
			stringBuilder.Append(Utility.RandomInt(1000, 9999));
			stringBuilder.Append(Utility.RandomString(2, false));
			return stringBuilder.ToString();
		}

		/// <summary>
		/// Randoms the string.
		/// </summary>
		/// <param name="size">The size.</param>
		/// <param name="lowerCase">if set to <c>true</c> [lower case].</param>
		/// <returns></returns>
		// Token: 0x060005FF RID: 1535 RVA: 0x0001D24C File Offset: 0x0001B44C
		private static string RandomString(int size, bool lowerCase)
		{
			StringBuilder stringBuilder = new StringBuilder();
			Random random = new Random();
			for (int i = 0; i < size; i++)
			{
				char value = Convert.ToChar(Convert.ToInt32(26.0 * random.NextDouble() + 65.0));
				stringBuilder.Append(value);
			}
			if (lowerCase)
			{
				return stringBuilder.ToString().ToLower();
			}
			return stringBuilder.ToString();
		}

		/// <summary>
		/// Randoms the int.
		/// </summary>
		/// <param name="min">The min.</param>
		/// <param name="max">The max.</param>
		/// <returns></returns>
		// Token: 0x06000600 RID: 1536 RVA: 0x0001D2B4 File Offset: 0x0001B4B4
		private static int RandomInt(int min, int max)
		{
			Random random = new Random();
			return random.Next(min, max);
		}

		/// <summary>
		/// Loads the drop down.
		/// </summary>
		/// <param name="ddl">The DDL.</param>
		/// <param name="collection">The collection.</param>
		/// <param name="textField">The text field.</param>
		/// <param name="valueField">The value field.</param>
		/// <param name="initialSelection">The initial selection.</param>
		// Token: 0x06000601 RID: 1537 RVA: 0x0001D2CF File Offset: 0x0001B4CF
		public static void LoadDropDown(ListControl ddl, ICollection collection, string textField, string valueField, string initialSelection)
		{
			ddl.DataSource = collection;
			ddl.DataTextField = textField;
			ddl.DataValueField = valueField;
			ddl.DataBind();
			ddl.SelectedValue = initialSelection;
		}

		/// <summary>
		/// Loads the drop down.
		/// </summary>
		/// <param name="listControl">The list control.</param>
		/// <param name="dataReader">The data reader.</param>
		/// <param name="closeReader">if set to <c>true</c> [close reader].</param>
		// Token: 0x06000602 RID: 1538 RVA: 0x0001D2F4 File Offset: 0x0001B4F4
		public static void LoadDropDown(ListControl listControl, IDataReader dataReader, bool closeReader)
		{
			listControl.Items.Clear();
			if (!closeReader)
			{
				goto IL_87;
			}
			try
			{
				while (dataReader.Read())
				{
					string text = dataReader[1].ToString();
					string value = dataReader[0].ToString();
					listControl.Items.Add(new ListItem(text, value));
				}
				dataReader.Close();
				return;
			}
			finally
			{
				if (dataReader != null)
				{
					dataReader.Dispose();
				}
			}
			IL_5B:
			string text2 = dataReader[1].ToString();
			string value2 = dataReader[0].ToString();
			listControl.Items.Add(new ListItem(text2, value2));
			IL_87:
			if (dataReader.Read())
			{
				goto IL_5B;
			}
		}

		/// <summary>
		/// Loads the list items.
		/// </summary>
		/// <param name="list">The list.</param>
		/// <param name="tblBind">The TBL bind.</param>
		/// <param name="tblVals">The TBL vals.</param>
		/// <param name="textField">The text field.</param>
		/// <param name="valField">The val field.</param>
		// Token: 0x06000603 RID: 1539 RVA: 0x0001D3A0 File Offset: 0x0001B5A0
		public static void LoadListItems(ListItemCollection list, DataTable tblBind, DataTable tblVals, string textField, string valField)
		{
			for (int i = 0; i < tblBind.Rows.Count; i++)
			{
				ListItem listItem = new ListItem(tblBind.Rows[i][textField].ToString(), tblBind.Rows[i][valField].ToString());
				for (int j = 0; j < tblVals.Rows.Count; j++)
				{
					DataRow dataRow = tblVals.Rows[j];
					if (Utility.IsMatch(dataRow[valField].ToString(), listItem.Value))
					{
						listItem.Selected = true;
					}
				}
				list.Add(listItem);
			}
		}

		/// <summary>
		/// Loads the list items.
		/// </summary>
		/// <param name="listCollection">The list.</param>
		/// <param name="dataReader">The data reader.</param>
		/// <param name="textField">The text field.</param>
		/// <param name="valueField">The value field.</param>
		/// <param name="selectedValue">The selected value.</param>
		/// <param name="closeReader">if set to <c>true</c> [close reader].</param>
		// Token: 0x06000604 RID: 1540 RVA: 0x0001D44C File Offset: 0x0001B64C
		public static void LoadListItems(ListItemCollection listCollection, IDataReader dataReader, string textField, string valueField, string selectedValue, bool closeReader)
		{
			listCollection.Clear();
			if (!closeReader)
			{
				goto IL_B4;
			}
			try
			{
				while (dataReader.Read())
				{
					string text = dataReader[textField].ToString();
					string text2 = dataReader[valueField].ToString();
					ListItem listItem = new ListItem(text, text2);
					if (!string.IsNullOrEmpty(selectedValue))
					{
						listItem.Selected = Utility.IsMatch(selectedValue, text2);
					}
					listCollection.Add(listItem);
				}
				dataReader.Close();
				return;
			}
			finally
			{
				if (dataReader != null)
				{
					dataReader.Dispose();
				}
			}
			IL_6E:
			string text3 = dataReader[textField].ToString();
			string text4 = dataReader[valueField].ToString();
			ListItem listItem2 = new ListItem(text3, text4);
			if (!string.IsNullOrEmpty(selectedValue))
			{
				listItem2.Selected = Utility.IsMatch(selectedValue, text4);
			}
			listCollection.Add(listItem2);
			IL_B4:
			if (dataReader.Read())
			{
				goto IL_6E;
			}
		}

		/// <summary>
		/// Sets the list selection.
		/// </summary>
		/// <param name="lc">The lc.</param>
		/// <param name="Selection">The selection.</param>
		// Token: 0x06000605 RID: 1541 RVA: 0x0001D528 File Offset: 0x0001B728
		public static void SetListSelection(ListItemCollection lc, string Selection)
		{
			for (int i = 0; i < lc.Count; i++)
			{
				if (lc[i].Value == Selection)
				{
					lc[i].Selected = true;
					return;
				}
			}
		}

		/// <summary>
		/// Regexes the transform.
		/// </summary>
		/// <param name="inputText">The input text.</param>
		/// <param name="provider">The provider.</param>
		/// <returns></returns>
		// Token: 0x06000606 RID: 1542 RVA: 0x0001D568 File Offset: 0x0001B768
		public static string RegexTransform(string inputText, DataProvider provider)
		{
			if (provider.UseRegexReplace)
			{
				if (!string.IsNullOrEmpty(provider.RegexMatchExpression))
				{
					Regex regex = provider.RegexIgnoreCase ? new Regex(provider.RegexMatchExpression, RegexOptions.IgnoreCase) : new Regex(provider.RegexMatchExpression);
					inputText = regex.Replace(inputText, provider.RegexReplaceExpression);
				}
				if (!string.IsNullOrEmpty(provider.RegexDictionaryReplace) && !string.IsNullOrEmpty(inputText))
				{
					string input = Regex.Replace(provider.RegexDictionaryReplace, "[\r\n\t]", string.Empty);
					string[] array = Regex.Split(input, ";");
					foreach (string input2 in array)
					{
						string[] array3 = Regex.Split(input2, ",");
						if (array3.Length == 2)
						{
							Regex regex = provider.RegexIgnoreCase ? new Regex(array3[0], RegexOptions.IgnoreCase) : new Regex(array3[0]);
							inputText = regex.Replace(inputText, array3[1]);
						}
					}
				}
			}
			return inputText;
		}

		// Token: 0x06000607 RID: 1543 RVA: 0x0001D654 File Offset: 0x0001B854
		[Obsolete("Obsolete and marked for removal. Kept for compatibility with 2.0.1 Starter Site. Update references to use Sugar.Files.GetFileText()")]
		public static string GetFileText(string absolutePath)
		{
			return Files.GetFileText(absolutePath);
		}

		// Token: 0x06000608 RID: 1544 RVA: 0x0001D65C File Offset: 0x0001B85C
		[Obsolete("Obsolete and marked for removal.")]
		public static string ToggleHtmlBR(string text, bool isOn)
		{
			string text2;
			if (isOn)
			{
				text2 = text.Replace(Environment.NewLine, "<br />");
			}
			else
			{
				text2 = text.Replace("<br />", Environment.NewLine);
				text2 = text2.Replace("<br>", Environment.NewLine);
				text2 = text2.Replace("<br >", Environment.NewLine);
			}
			return text2;
		}

		// Token: 0x06000609 RID: 1545 RVA: 0x0001D6B3 File Offset: 0x0001B8B3
		[Obsolete("Obsolete and marked for removal.")]
		public static string FormatDate(DateTime theDate)
		{
			return Utility.FormatDate(theDate, false, null);
		}

		// Token: 0x0600060A RID: 1546 RVA: 0x0001D6BD File Offset: 0x0001B8BD
		[Obsolete("Obsolete and marked for removal.")]
		public static string FormatDate(DateTime theDate, bool showTime)
		{
			return Utility.FormatDate(theDate, showTime, null);
		}

		// Token: 0x0600060B RID: 1547 RVA: 0x0001D6C7 File Offset: 0x0001B8C7
		[Obsolete("Obsolete and marked for removal.")]
		public static string FormatDate(DateTime theDate, bool showTime, string pattern)
		{
			if (pattern == null)
			{
				if (showTime)
				{
					pattern = "MMMM d, yyyy hh:mm tt";
				}
				else
				{
					pattern = "MMMM d, yyyy";
				}
			}
			return theDate.ToString(pattern);
		}

		// Token: 0x040002DA RID: 730
		private static bool? _isRunningInMediumTrust;
	}
}
