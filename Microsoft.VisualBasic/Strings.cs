using System;
using System.Globalization;
using System.Security;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using Microsoft.VisualBasic.CompilerServices;

namespace Microsoft.VisualBasic
{
	/// <summary>
	///               The Strings module contains procedures used to perform string operations. 
	///           </summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x020000E6 RID: 230
	[StandardModule]
	public sealed class Strings
	{
		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x060008C6 RID: 2246 RVA: 0x0003EE44 File Offset: 0x0003DE44
		private static string CachedYesNoFormatStyle
		{
			get
			{
				CultureInfo cultureInfo = Utils.GetCultureInfo();
				object syncObject = Strings.m_SyncObject;
				ObjectFlowControl.CheckForSyncLockOnValueType(syncObject);
				string cachedYesNoFormatStyle;
				lock (syncObject)
				{
					if (Strings.m_LastUsedYesNoCulture != cultureInfo)
					{
						Strings.m_LastUsedYesNoCulture = cultureInfo;
						Strings.m_CachedYesNoFormatStyle = Utils.GetResourceString("YesNoFormatStyle");
					}
					cachedYesNoFormatStyle = Strings.m_CachedYesNoFormatStyle;
				}
				return cachedYesNoFormatStyle;
			}
		}

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x060008C7 RID: 2247 RVA: 0x0003EEA8 File Offset: 0x0003DEA8
		private static string CachedOnOffFormatStyle
		{
			get
			{
				CultureInfo cultureInfo = Utils.GetCultureInfo();
				object syncObject = Strings.m_SyncObject;
				ObjectFlowControl.CheckForSyncLockOnValueType(syncObject);
				string cachedOnOffFormatStyle;
				lock (syncObject)
				{
					if (Strings.m_LastUsedOnOffCulture != cultureInfo)
					{
						Strings.m_LastUsedOnOffCulture = cultureInfo;
						Strings.m_CachedOnOffFormatStyle = Utils.GetResourceString("OnOffFormatStyle");
					}
					cachedOnOffFormatStyle = Strings.m_CachedOnOffFormatStyle;
				}
				return cachedOnOffFormatStyle;
			}
		}

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x060008C8 RID: 2248 RVA: 0x0003EF0C File Offset: 0x0003DF0C
		private static string CachedTrueFalseFormatStyle
		{
			get
			{
				CultureInfo cultureInfo = Utils.GetCultureInfo();
				object syncObject = Strings.m_SyncObject;
				ObjectFlowControl.CheckForSyncLockOnValueType(syncObject);
				string cachedTrueFalseFormatStyle;
				lock (syncObject)
				{
					if (Strings.m_LastUsedTrueFalseCulture != cultureInfo)
					{
						Strings.m_LastUsedTrueFalseCulture = cultureInfo;
						Strings.m_CachedTrueFalseFormatStyle = Utils.GetResourceString("TrueFalseFormatStyle");
					}
					cachedTrueFalseFormatStyle = Strings.m_CachedTrueFalseFormatStyle;
				}
				return cachedTrueFalseFormatStyle;
			}
		}

		// Token: 0x060008C9 RID: 2249 RVA: 0x0003EF70 File Offset: 0x0003DF70
		private static int PRIMARYLANGID(int lcid)
		{
			return lcid & 1023;
		}

		/// <summary>
		///               Returns an Integer value representing the character code corresponding to a character.
		///           </summary>
		/// <returns>
		///               Returns an Integer value representing the character code corresponding to a character.
		///           </returns>
		/// <param name="String">
		///               Required. Any valid Char or String expression. If <paramref name="String" /> is a String expression, only the first character of the string is used for input. If <paramref name="String" /> is Nothing or contains no characters, an <see cref="T:System.ArgumentException" /> error occurs.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x060008CA RID: 2250 RVA: 0x0003EF84 File Offset: 0x0003DF84
		public static int Asc(char String)
		{
			int num = Convert.ToInt32(String);
			if (num < 128)
			{
				return num;
			}
			int result;
			try
			{
				Encoding fileIOEncoding = Utils.GetFileIOEncoding();
				char[] chars = new char[]
				{
					String
				};
				if (fileIOEncoding.IsSingleByte)
				{
					byte[] array = new byte[1];
					int bytes = fileIOEncoding.GetBytes(chars, 0, 1, array, 0);
					result = (int)array[0];
				}
				else
				{
					byte[] array = new byte[2];
					int bytes = fileIOEncoding.GetBytes(chars, 0, 1, array, 0);
					if (bytes == 1)
					{
						result = (int)array[0];
					}
					else
					{
						if (BitConverter.IsLittleEndian)
						{
							byte b = array[0];
							array[0] = array[1];
							array[1] = b;
						}
						result = (int)BitConverter.ToInt16(array, 0);
					}
				}
			}
			catch (Exception ex)
			{
				throw ex;
			}
			return result;
		}

		/// <summary>
		///               Returns an Integer value representing the character code corresponding to a character.
		///           </summary>
		/// <returns>
		///               Returns an Integer value representing the character code corresponding to a character.
		///           </returns>
		/// <param name="String">
		///               Required. Any valid Char or String expression. If <paramref name="String" /> is a String expression, only the first character of the string is used for input. If <paramref name="String" /> is Nothing or contains no characters, an <see cref="T:System.ArgumentException" /> error occurs.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x060008CB RID: 2251 RVA: 0x0003F034 File Offset: 0x0003E034
		public static int Asc(string String)
		{
			if (String == null || String.Length == 0)
			{
				throw new ArgumentException(Utils.GetResourceString("Argument_LengthGTZero1", new string[]
				{
					"String"
				}));
			}
			char @string = String[0];
			return Strings.Asc(@string);
		}

		/// <summary>
		///               Returns an Integer value representing the character code corresponding to a character.
		///           </summary>
		/// <returns>
		///               Returns an Integer value representing the character code corresponding to a character.
		///           </returns>
		/// <param name="String">
		///               Required. Any valid Char or String expression. If <paramref name="String" /> is a String expression, only the first character of the string is used for input. If <paramref name="String" /> is Nothing or contains no characters, an <see cref="T:System.ArgumentException" /> error occurs.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x060008CC RID: 2252 RVA: 0x0003F07C File Offset: 0x0003E07C
		public static int AscW(string String)
		{
			if (String == null || String.Length == 0)
			{
				throw new ArgumentException(Utils.GetResourceString("Argument_LengthGTZero1", new string[]
				{
					"String"
				}));
			}
			return (int)String[0];
		}

		/// <summary>
		///               Returns an Integer value representing the character code corresponding to a character.
		///           </summary>
		/// <returns>
		///               Returns an Integer value representing the character code corresponding to a character.
		///           </returns>
		/// <param name="String">
		///               Required. Any valid Char or String expression. If <paramref name="String" /> is a String expression, only the first character of the string is used for input. If <paramref name="String" /> is Nothing or contains no characters, an <see cref="T:System.ArgumentException" /> error occurs.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x060008CD RID: 2253 RVA: 0x0003F0BC File Offset: 0x0003E0BC
		public static int AscW(char String)
		{
			return (int)String;
		}

		/// <summary>
		///               Returns the character associated with the specified character code.
		///           </summary>
		/// <returns>
		///               Returns the character associated with the specified character code.
		///           </returns>
		/// <param name="CharCode">
		///               Required. An Integer expression representing the code point, or character code, for the character. If <paramref name="CharCode" /> is outside the valid range, an <see cref="T:System.ArgumentException" /> error occurs. The valid range for Chr is 0 through 255, and the valid range for ChrW is -32768 through 65535.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x060008CE RID: 2254 RVA: 0x0003F0CC File Offset: 0x0003E0CC
		public static char Chr(int CharCode)
		{
			if (CharCode < -32768 || CharCode > 65535)
			{
				throw new ArgumentException(Utils.GetResourceString("Argument_RangeTwoBytes1", new string[]
				{
					"CharCode"
				}));
			}
			if (CharCode >= 0 && CharCode <= 127)
			{
				return Convert.ToChar(CharCode);
			}
			checked
			{
				char result;
				try
				{
					Encoding encoding = Encoding.GetEncoding(Utils.GetLocaleCodePage());
					if (encoding.IsSingleByte && (CharCode < 0 || CharCode > 255))
					{
						throw ExceptionUtils.VbMakeException(5);
					}
					char[] array = new char[2];
					byte[] array2 = new byte[2];
					Decoder decoder = encoding.GetDecoder();
					if (CharCode >= 0 && CharCode <= 255)
					{
						array2[0] = (byte)(CharCode & 255);
						int chars = decoder.GetChars(array2, 0, 1, array, 0);
					}
					else
					{
						array2[0] = (byte)((CharCode & 65280) >> 8);
						array2[1] = (byte)(CharCode & 255);
						int chars = decoder.GetChars(array2, 0, 2, array, 0);
					}
					result = array[0];
				}
				catch (Exception ex)
				{
					throw ex;
				}
				return result;
			}
		}

		/// <summary>
		///               Returns the character associated with the specified character code.
		///           </summary>
		/// <returns>
		///               Returns the character associated with the specified character code.
		///           </returns>
		/// <param name="CharCode">
		///               Required. An Integer expression representing the code point, or character code, for the character. If <paramref name="CharCode" /> is outside the valid range, an <see cref="T:System.ArgumentException" /> error occurs. The valid range for Chr is 0 through 255, and the valid range for ChrW is -32768 through 65535.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x060008CF RID: 2255 RVA: 0x0003F1C4 File Offset: 0x0003E1C4
		public static char ChrW(int CharCode)
		{
			if (CharCode < -32768 || CharCode > 65535)
			{
				throw new ArgumentException(Utils.GetResourceString("Argument_RangeTwoBytes1", new string[]
				{
					"CharCode"
				}));
			}
			return Convert.ToChar(CharCode & 65535);
		}

		/// <summary>
		///               Returns a zero-based array containing a subset of a String array based on specified filter criteria.
		///           </summary>
		/// <returns>
		///               Returns a zero-based array containing a subset of a String array based on specified filter criteria.
		///           </returns>
		/// <param name="Source">
		///               Required. One-dimensional array of strings to be searched.
		///           </param>
		/// <param name="Match">
		///               Required. String to search for.
		///           </param>
		/// <param name="Include">
		///               Optional. Boolean value indicating whether to return substrings that include or exclude <paramref name="Match" />. If <paramref name="Include" /> is True, the Filter function returns the subset of the array that contains <paramref name="Match" /> as a substring. If <paramref name="Include" /> is False, the Filter function returns the subset of the array that does not contain <paramref name="Match" /> as a substring.
		///           </param>
		/// <param name="Compare">
		///               Optional. Numeric value indicating the kind of string comparison to use. See "Settings" for values.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x060008D0 RID: 2256 RVA: 0x0003F210 File Offset: 0x0003E210
		public static string[] Filter(object[] Source, string Match, bool Include = true, [OptionCompare] CompareMethod Compare = CompareMethod.Binary)
		{
			int num = Information.UBound(Source, 1);
			checked
			{
				string[] array = new string[num + 1];
				try
				{
					int num2 = 0;
					int num3 = num;
					for (int i = num2; i <= num3; i++)
					{
						array[i] = Conversions.ToString(Source[i]);
					}
				}
				catch (StackOverflowException ex)
				{
					throw ex;
				}
				catch (OutOfMemoryException ex2)
				{
					throw ex2;
				}
				catch (ThreadAbortException ex3)
				{
					throw ex3;
				}
				catch (Exception)
				{
					throw new ArgumentException(Utils.GetResourceString("Argument_InvalidValueType2", new string[]
					{
						"Source",
						"String"
					}));
				}
				return Strings.Filter(array, Match, Include, Compare);
			}
		}

		/// <summary>
		///               Returns a zero-based array containing a subset of a String array based on specified filter criteria.
		///           </summary>
		/// <returns>
		///               Returns a zero-based array containing a subset of a String array based on specified filter criteria.
		///           </returns>
		/// <param name="Source">
		///               Required. One-dimensional array of strings to be searched.
		///           </param>
		/// <param name="Match">
		///               Required. String to search for.
		///           </param>
		/// <param name="Include">
		///               Optional. Boolean value indicating whether to return substrings that include or exclude <paramref name="Match" />. If <paramref name="Include" /> is True, the Filter function returns the subset of the array that contains <paramref name="Match" /> as a substring. If <paramref name="Include" /> is False, the Filter function returns the subset of the array that does not contain <paramref name="Match" /> as a substring.
		///           </param>
		/// <param name="Compare">
		///               Optional. Numeric value indicating the kind of string comparison to use. See "Settings" for values.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x060008D1 RID: 2257 RVA: 0x0003F2C4 File Offset: 0x0003E2C4
		public static string[] Filter(string[] Source, string Match, bool Include = true, [OptionCompare] CompareMethod Compare = CompareMethod.Binary)
		{
			checked
			{
				string[] result;
				try
				{
					if (Source.Rank != 1)
					{
						throw new ArgumentException(Utils.GetResourceString("Argument_RankEQOne1"));
					}
					if (Match == null || Match.Length == 0)
					{
						result = null;
					}
					else
					{
						int num = Source.Length;
						CultureInfo cultureInfo = Utils.GetCultureInfo();
						CompareInfo compareInfo = cultureInfo.CompareInfo;
						CompareOptions options;
						if (Compare == CompareMethod.Text)
						{
							options = CompareOptions.IgnoreCase;
						}
						string[] array = new string[num - 1 + 1];
						int num2 = 0;
						int num3 = num - 1;
						int num4;
						for (int i = num2; i <= num3; i++)
						{
							string text = Source[i];
							if (text != null)
							{
								if (compareInfo.IndexOf(text, Match, options) >= 0 == Include)
								{
									array[num4] = text;
									num4++;
								}
							}
						}
						if (num4 == 0)
						{
							array = new string[0];
							result = array;
						}
						else if (num4 == array.Length)
						{
							result = array;
						}
						else
						{
							array = (string[])Utils.CopyArray((Array)array, new string[num4 - 1 + 1]);
							result = array;
						}
					}
				}
				catch (Exception ex)
				{
					throw ex;
				}
				return result;
			}
		}

		/// <summary>
		///               Returns an integer specifying the start position of the first occurrence of one string within another.
		///           </summary>
		/// <returns>
		///               If <paramref name="String1" /> is zero length or Nothing, InStr returns 0. If <paramref name="String2" /> is zero length or Nothing, InStr returns <paramref name="start" />. If <paramref name="String2" /> is not found, InStr returns 0. If <paramref name="String2" /> is found within <paramref name="String1" />, InStr returns position where match begins. If <paramref name="Start" /> &gt; <paramref name="String2" />, InStr returns 0. 
		///           </returns>
		/// <param name="String1">
		///               Required. String expression being searched.
		///           </param>
		/// <param name="String2">
		///               Required. String expression sought.
		///           </param>
		/// <param name="Compare">
		///               Optional. Specifies the type of string comparison. If <paramref name="Compare" /> is omitted, the Option Compare setting determines the type of comparison. 
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x060008D2 RID: 2258 RVA: 0x0003F3BC File Offset: 0x0003E3BC
		public static int InStr(string String1, string String2, [OptionCompare] CompareMethod Compare = CompareMethod.Binary)
		{
			checked
			{
				if (Compare == CompareMethod.Binary)
				{
					return Strings.InternalInStrBinary(0, String1, String2) + 1;
				}
				return Strings.InternalInStrText(0, String1, String2) + 1;
			}
		}

		/// <summary>
		///               Returns an integer specifying the start position of the first occurrence of one string within another.
		///           </summary>
		/// <returns>
		///               If <paramref name="String1" /> is zero length or Nothing, InStr returns 0. If <paramref name="String2" /> is zero length or Nothing, InStr returns <paramref name="start" />. If <paramref name="String2" /> is not found, InStr returns 0. If <paramref name="String2" /> is found within <paramref name="String1" />, InStr returns position where match begins. If <paramref name="Start" /> &gt; <paramref name="String2" />, InStr returns 0. 
		///           </returns>
		/// <param name="Start">
		///               Optional. Numeric expression that sets the starting position for each search. If omitted, search begins at the first character position. The start index is 1-based.
		///           </param>
		/// <param name="String1">
		///               Required. String expression being searched.
		///           </param>
		/// <param name="String2">
		///               Required. String expression sought.
		///           </param>
		/// <param name="Compare">
		///               Optional. Specifies the type of string comparison. If <paramref name="Compare" /> is omitted, the Option Compare setting determines the type of comparison. 
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x060008D3 RID: 2259 RVA: 0x0003F3E4 File Offset: 0x0003E3E4
		public static int InStr(int Start, string String1, string String2, [OptionCompare] CompareMethod Compare = CompareMethod.Binary)
		{
			if (Start < 1)
			{
				throw new ArgumentException(Utils.GetResourceString("Argument_GTZero1", new string[]
				{
					"Start"
				}));
			}
			checked
			{
				if (Compare == CompareMethod.Binary)
				{
					return Strings.InternalInStrBinary(Start - 1, String1, String2) + 1;
				}
				return Strings.InternalInStrText(Start - 1, String1, String2) + 1;
			}
		}

		// Token: 0x060008D4 RID: 2260 RVA: 0x0003F434 File Offset: 0x0003E434
		private static int InternalInStrBinary(int StartPos, string sSrc, string sFind)
		{
			int num;
			if (sSrc != null)
			{
				num = sSrc.Length;
			}
			else
			{
				num = 0;
			}
			if (StartPos > num || num == 0)
			{
				return -1;
			}
			if (sFind == null || sFind.Length == 0)
			{
				return StartPos;
			}
			return Strings.m_InvariantCompareInfo.IndexOf(sSrc, sFind, StartPos, CompareOptions.Ordinal);
		}

		// Token: 0x060008D5 RID: 2261 RVA: 0x0003F47C File Offset: 0x0003E47C
		private static int InternalInStrText(int lStartPos, string sSrc, string sFind)
		{
			int num;
			if (sSrc != null)
			{
				num = sSrc.Length;
			}
			else
			{
				num = 0;
			}
			if (lStartPos > num || num == 0)
			{
				return -1;
			}
			if (sFind == null || sFind.Length == 0)
			{
				return lStartPos;
			}
			return Utils.GetCultureInfo().CompareInfo.IndexOf(sSrc, sFind, lStartPos, CompareOptions.IgnoreCase | CompareOptions.IgnoreKanaType | CompareOptions.IgnoreWidth);
		}

		/// <summary>
		///               Returns the position of the first occurrence of one string within another, starting from the right side of the string.
		///           </summary>
		/// <returns>
		///               If <paramref name="StringCheck" /> is zero-length, InStrRev returns 0. If <paramref name="StringMatch" /> is zero-length, InStrRev returns <paramref name="Start" />. If <paramref name="StringMatch" /> is not found, InStrRev returns 0. If <paramref name="StringMatch" /> is found within <paramref name="StringCheck" />, InStrRev returns position at which the first match is found, starting with the right side of the string. If <paramref name="Start" /> is greater than length of <paramref name="StringMatch" />, InStrRev returns 0. 
		///           </returns>
		/// <param name="StringCheck">
		///               Required. String expression being searched.
		///           </param>
		/// <param name="StringMatch">
		///               Required. String expression being searched for.
		///           </param>
		/// <param name="Start">
		///               Optional. Numeric expression setting the one-based starting position for each search, starting from the left side of the string. If <paramref name="Start" /> is omitted then –1 is used, meaning the search begins at the last character position. Search then proceeds from right to left.
		///           </param>
		/// <param name="Compare">
		///               Optional. Numeric value indicating the kind of comparison to use when evaluating substrings. If omitted, a binary comparison is performed. See Settings for values.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x060008D6 RID: 2262 RVA: 0x0003F4C4 File Offset: 0x0003E4C4
		public static int InStrRev(string StringCheck, string StringMatch, int Start = -1, [OptionCompare] CompareMethod Compare = CompareMethod.Binary)
		{
			checked
			{
				int result;
				try
				{
					if (Start == 0 || Start < -1)
					{
						throw new ArgumentException(Utils.GetResourceString("Argument_MinusOneOrGTZero1", new string[]
						{
							"Start"
						}));
					}
					int num;
					if (StringCheck == null)
					{
						num = 0;
					}
					else
					{
						num = StringCheck.Length;
					}
					if (Start == -1)
					{
						Start = num;
					}
					if (Start > num || num == 0)
					{
						result = 0;
					}
					else
					{
						if (StringMatch != null)
						{
							if (StringMatch.Length != 0)
							{
								if (Compare == CompareMethod.Binary)
								{
									return Strings.m_InvariantCompareInfo.LastIndexOf(StringCheck, StringMatch, Start - 1, Start, CompareOptions.Ordinal) + 1;
								}
								return Utils.GetCultureInfo().CompareInfo.LastIndexOf(StringCheck, StringMatch, Start - 1, Start, CompareOptions.IgnoreCase | CompareOptions.IgnoreKanaType | CompareOptions.IgnoreWidth) + 1;
							}
						}
						result = Start;
					}
				}
				catch (Exception ex)
				{
					throw ex;
				}
				return result;
			}
		}

		/// <summary>
		///               Returns a string created by joining a number of substrings contained in an array.
		///           </summary>
		/// <returns>
		///               Returns a string created by joining a number of substrings contained in an array.
		///           </returns>
		/// <param name="SourceArray">
		///               Required. One-dimensional array containing substrings to be joined.
		///           </param>
		/// <param name="Delimiter">
		///               Optional. Any string, used to separate the substrings in the returned string. If omitted, the space character (" ") is used. If <paramref name="Delimiter" /> is a zero-length string ("") or Nothing, all items in the list are concatenated with no delimiters.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x060008D7 RID: 2263 RVA: 0x0003F57C File Offset: 0x0003E57C
		public static string Join(object[] SourceArray, string Delimiter = " ")
		{
			int num = Information.UBound(SourceArray, 1);
			checked
			{
				string[] array = new string[num + 1];
				try
				{
					int num2 = 0;
					int num3 = num;
					for (int i = num2; i <= num3; i++)
					{
						array[i] = Conversions.ToString(SourceArray[i]);
					}
				}
				catch (StackOverflowException ex)
				{
					throw ex;
				}
				catch (OutOfMemoryException ex2)
				{
					throw ex2;
				}
				catch (ThreadAbortException ex3)
				{
					throw ex3;
				}
				catch (Exception)
				{
					throw new ArgumentException(Utils.GetResourceString("Argument_InvalidValueType2", new string[]
					{
						"SourceArray",
						"String"
					}));
				}
				return Strings.Join(array, Delimiter);
			}
		}

		/// <summary>
		///               Returns a string created by joining a number of substrings contained in an array.
		///           </summary>
		/// <returns>
		///               Returns a string created by joining a number of substrings contained in an array.
		///           </returns>
		/// <param name="SourceArray">
		///               Required. One-dimensional array containing substrings to be joined.
		///           </param>
		/// <param name="Delimiter">
		///               Optional. Any string, used to separate the substrings in the returned string. If omitted, the space character (" ") is used. If <paramref name="Delimiter" /> is a zero-length string ("") or Nothing, all items in the list are concatenated with no delimiters.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x060008D8 RID: 2264 RVA: 0x0003F630 File Offset: 0x0003E630
		public static string Join(string[] SourceArray, string Delimiter = " ")
		{
			string result;
			try
			{
				if (Strings.IsArrayEmpty(SourceArray))
				{
					result = null;
				}
				else
				{
					if (SourceArray.Rank != 1)
					{
						throw new ArgumentException(Utils.GetResourceString("Argument_RankEQOne1"));
					}
					result = string.Join(Delimiter, SourceArray);
				}
			}
			catch (Exception ex)
			{
				throw ex;
			}
			return result;
		}

		/// <summary>
		///               Returns a string or character converted to lowercase.
		///           </summary>
		/// <returns>
		///               Returns a string or character converted to lowercase.
		///           </returns>
		/// <param name="Value">
		///               Required. Any valid String or Char expression.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x060008D9 RID: 2265 RVA: 0x0003F680 File Offset: 0x0003E680
		public static string LCase(string Value)
		{
			string result;
			try
			{
				if (Value == null)
				{
					result = null;
				}
				else
				{
					result = Thread.CurrentThread.CurrentCulture.TextInfo.ToLower(Value);
				}
			}
			catch (Exception ex)
			{
				throw ex;
			}
			return result;
		}

		/// <summary>
		///               Returns a string or character converted to lowercase.
		///           </summary>
		/// <returns>
		///               Returns a string or character converted to lowercase.
		///           </returns>
		/// <param name="Value">
		///               Required. Any valid String or Char expression.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x060008DA RID: 2266 RVA: 0x0003F6C0 File Offset: 0x0003E6C0
		public static char LCase(char Value)
		{
			char result;
			try
			{
				result = Thread.CurrentThread.CurrentCulture.TextInfo.ToLower(Value);
			}
			catch (Exception ex)
			{
				throw ex;
			}
			return result;
		}

		/// <summary>
		///               Returns an integer containing either the number of characters in a string or the nominal number of bytes required to store a variable.
		///           </summary>
		/// <returns>
		///               Returns an integer containing either the number of characters in a string or the nominal number of bytes required to store a variable.
		///           </returns>
		/// <param name="Expression">
		///               Any valid String expression or variable name. If <paramref name="Expression" /> is of type Object, the Len function returns the size as it will be written to the file by the FilePut function.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x060008DB RID: 2267 RVA: 0x0003F6FC File Offset: 0x0003E6FC
		public static int Len(bool Expression)
		{
			return 2;
		}

		/// <summary>
		///               Returns an integer containing either the number of characters in a string or the nominal number of bytes required to store a variable.
		///           </summary>
		/// <returns>
		///               Returns an integer containing either the number of characters in a string or the nominal number of bytes required to store a variable.
		///           </returns>
		/// <param name="Expression">
		///               Any valid String expression or variable name. If <paramref name="Expression" /> is of type Object, the Len function returns the size as it will be written to the file by the FilePut function.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x060008DC RID: 2268 RVA: 0x0003F70C File Offset: 0x0003E70C
		[CLSCompliant(false)]
		public static int Len(sbyte Expression)
		{
			return 1;
		}

		/// <summary>
		///               Returns an integer containing either the number of characters in a string or the nominal number of bytes required to store a variable.
		///           </summary>
		/// <returns>
		///               Returns an integer containing either the number of characters in a string or the nominal number of bytes required to store a variable.
		///           </returns>
		/// <param name="Expression">
		///               Any valid String expression or variable name. If <paramref name="Expression" /> is of type Object, the Len function returns the size as it will be written to the file by the FilePut function.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x060008DD RID: 2269 RVA: 0x0003F71C File Offset: 0x0003E71C
		public static int Len(byte Expression)
		{
			return 1;
		}

		/// <summary>
		///               Returns an integer containing either the number of characters in a string or the nominal number of bytes required to store a variable.
		///           </summary>
		/// <returns>
		///               Returns an integer containing either the number of characters in a string or the nominal number of bytes required to store a variable.
		///           </returns>
		/// <param name="Expression">
		///               Any valid String expression or variable name. If <paramref name="Expression" /> is of type Object, the Len function returns the size as it will be written to the file by the FilePut function.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x060008DE RID: 2270 RVA: 0x0003F72C File Offset: 0x0003E72C
		public static int Len(short Expression)
		{
			return 2;
		}

		/// <summary>
		///               Returns an integer containing either the number of characters in a string or the nominal number of bytes required to store a variable.
		///           </summary>
		/// <returns>
		///               Returns an integer containing either the number of characters in a string or the nominal number of bytes required to store a variable.
		///           </returns>
		/// <param name="Expression">
		///               Any valid String expression or variable name. If <paramref name="Expression" /> is of type Object, the Len function returns the size as it will be written to the file by the FilePut function.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x060008DF RID: 2271 RVA: 0x0003F73C File Offset: 0x0003E73C
		[CLSCompliant(false)]
		public static int Len(ushort Expression)
		{
			return 2;
		}

		/// <summary>
		///               Returns an integer containing either the number of characters in a string or the nominal number of bytes required to store a variable.
		///           </summary>
		/// <returns>
		///               Returns an integer containing either the number of characters in a string or the nominal number of bytes required to store a variable.
		///           </returns>
		/// <param name="Expression">
		///               Any valid String expression or variable name. If <paramref name="Expression" /> is of type Object, the Len function returns the size as it will be written to the file by the FilePut function.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x060008E0 RID: 2272 RVA: 0x0003F74C File Offset: 0x0003E74C
		public static int Len(int Expression)
		{
			return 4;
		}

		/// <summary>
		///               Returns an integer containing either the number of characters in a string or the nominal number of bytes required to store a variable.
		///           </summary>
		/// <returns>
		///               Returns an integer containing either the number of characters in a string or the nominal number of bytes required to store a variable.
		///           </returns>
		/// <param name="Expression">
		///               Any valid String expression or variable name. If <paramref name="Expression" /> is of type Object, the Len function returns the size as it will be written to the file by the FilePut function.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x060008E1 RID: 2273 RVA: 0x0003F75C File Offset: 0x0003E75C
		[CLSCompliant(false)]
		public static int Len(uint Expression)
		{
			return 4;
		}

		/// <summary>
		///               Returns an integer containing either the number of characters in a string or the nominal number of bytes required to store a variable.
		///           </summary>
		/// <returns>
		///               Returns an integer containing either the number of characters in a string or the nominal number of bytes required to store a variable.
		///           </returns>
		/// <param name="Expression">
		///               Any valid String expression or variable name. If <paramref name="Expression" /> is of type Object, the Len function returns the size as it will be written to the file by the FilePut function.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x060008E2 RID: 2274 RVA: 0x0003F76C File Offset: 0x0003E76C
		public static int Len(long Expression)
		{
			return 8;
		}

		/// <summary>
		///               Returns an integer containing either the number of characters in a string or the nominal number of bytes required to store a variable.
		///           </summary>
		/// <returns>
		///               Returns an integer containing either the number of characters in a string or the nominal number of bytes required to store a variable.
		///           </returns>
		/// <param name="Expression">
		///               Any valid String expression or variable name. If <paramref name="Expression" /> is of type Object, the Len function returns the size as it will be written to the file by the FilePut function.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x060008E3 RID: 2275 RVA: 0x0003F77C File Offset: 0x0003E77C
		[CLSCompliant(false)]
		public static int Len(ulong Expression)
		{
			return 8;
		}

		/// <summary>
		///               Returns an integer containing either the number of characters in a string or the nominal number of bytes required to store a variable.
		///           </summary>
		/// <returns>
		///               Returns an integer containing either the number of characters in a string or the nominal number of bytes required to store a variable.
		///           </returns>
		/// <param name="Expression">
		///               Any valid String expression or variable name. If <paramref name="Expression" /> is of type Object, the Len function returns the size as it will be written to the file by the FilePut function.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x060008E4 RID: 2276 RVA: 0x0003F78C File Offset: 0x0003E78C
		public static int Len(decimal Expression)
		{
			return 8;
		}

		/// <summary>
		///               Returns an integer containing either the number of characters in a string or the nominal number of bytes required to store a variable.
		///           </summary>
		/// <returns>
		///               Returns an integer containing either the number of characters in a string or the nominal number of bytes required to store a variable.
		///           </returns>
		/// <param name="Expression">
		///               Any valid String expression or variable name. If <paramref name="Expression" /> is of type Object, the Len function returns the size as it will be written to the file by the FilePut function.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x060008E5 RID: 2277 RVA: 0x0003F79C File Offset: 0x0003E79C
		public static int Len(float Expression)
		{
			return 4;
		}

		/// <summary>
		///               Returns an integer containing either the number of characters in a string or the nominal number of bytes required to store a variable.
		///           </summary>
		/// <returns>
		///               Returns an integer containing either the number of characters in a string or the nominal number of bytes required to store a variable.
		///           </returns>
		/// <param name="Expression">
		///               Any valid String expression or variable name. If <paramref name="Expression" /> is of type Object, the Len function returns the size as it will be written to the file by the FilePut function.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x060008E6 RID: 2278 RVA: 0x0003F7AC File Offset: 0x0003E7AC
		public static int Len(double Expression)
		{
			return 8;
		}

		/// <summary>
		///               Returns an integer containing either the number of characters in a string or the nominal number of bytes required to store a variable.
		///           </summary>
		/// <returns>
		///               Returns an integer containing either the number of characters in a string or the nominal number of bytes required to store a variable.
		///           </returns>
		/// <param name="Expression">
		///               Any valid String expression or variable name. If <paramref name="Expression" /> is of type Object, the Len function returns the size as it will be written to the file by the FilePut function.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x060008E7 RID: 2279 RVA: 0x0003F7BC File Offset: 0x0003E7BC
		public static int Len(DateTime Expression)
		{
			return 8;
		}

		/// <summary>
		///               Returns an integer containing either the number of characters in a string or the nominal number of bytes required to store a variable.
		///           </summary>
		/// <returns>
		///               Returns an integer containing either the number of characters in a string or the nominal number of bytes required to store a variable.
		///           </returns>
		/// <param name="Expression">
		///               Any valid String expression or variable name. If <paramref name="Expression" /> is of type Object, the Len function returns the size as it will be written to the file by the FilePut function.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x060008E8 RID: 2280 RVA: 0x0003F7CC File Offset: 0x0003E7CC
		public static int Len(char Expression)
		{
			return 2;
		}

		/// <summary>
		///               Returns an integer containing either the number of characters in a string or the nominal number of bytes required to store a variable.
		///           </summary>
		/// <returns>
		///               Returns an integer containing either the number of characters in a string or the nominal number of bytes required to store a variable.
		///           </returns>
		/// <param name="Expression">
		///               Any valid String expression or variable name. If <paramref name="Expression" /> is of type Object, the Len function returns the size as it will be written to the file by the FilePut function.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x060008E9 RID: 2281 RVA: 0x0003F7DC File Offset: 0x0003E7DC
		public static int Len(string Expression)
		{
			if (Expression == null)
			{
				return 0;
			}
			return Expression.Length;
		}

		/// <summary>
		///               Returns an integer containing either the number of characters in a string or the nominal number of bytes required to store a variable.
		///           </summary>
		/// <returns>
		///               Returns an integer containing either the number of characters in a string or the nominal number of bytes required to store a variable.
		///           </returns>
		/// <param name="Expression">
		///               Any valid String expression or variable name. If <paramref name="Expression" /> is of type Object, the Len function returns the size as it will be written to the file by the FilePut function.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x060008EA RID: 2282 RVA: 0x0003F7F4 File Offset: 0x0003E7F4
		public static int Len(object Expression)
		{
			if (Expression == null)
			{
				return 0;
			}
			IConvertible convertible = Expression as IConvertible;
			if (convertible != null)
			{
				switch (convertible.GetTypeCode())
				{
				case TypeCode.Boolean:
					return 2;
				case TypeCode.Char:
					return 2;
				case TypeCode.SByte:
					return 1;
				case TypeCode.Byte:
					return 1;
				case TypeCode.Int16:
					return 2;
				case TypeCode.UInt16:
					return 2;
				case TypeCode.Int32:
					return 4;
				case TypeCode.UInt32:
					return 4;
				case TypeCode.Int64:
					return 8;
				case TypeCode.UInt64:
					return 8;
				case TypeCode.Single:
					return 4;
				case TypeCode.Double:
					return 8;
				case TypeCode.Decimal:
					return 16;
				case TypeCode.DateTime:
					return 8;
				case TypeCode.String:
					return Expression.ToString().Length;
				}
			}
			else
			{
				char[] array = Expression as char[];
				if (array != null)
				{
					return array.Length;
				}
			}
			if (Expression is ValueType)
			{
				new ReflectionPermission(ReflectionPermissionFlag.MemberAccess).Assert();
				int recordLength = StructUtils.GetRecordLength(Expression, 1);
				PermissionSet.RevertAssert();
				return recordLength;
			}
			throw ExceptionUtils.VbMakeException(13);
		}

		/// <summary>
		///               Returns a string in which a specified substring has been replaced with another substring a specified number of times.
		///           </summary>
		/// <returns>
		///               If <paramref name="Find" /> is zero-length or Nothing, Replace returns copy of <paramref name="Expression" />. If <paramref name="Replace" /> is zero-length, Replace returns copy of <paramref name="Expression" /> with no occurrences of <paramref name="Find" />. If <paramref name="Expression" /> is zero-length or Nothing, or <paramref name="Start" /> is greater than length of <paramref name="Expression" />, Replace returns Nothing. If <paramref name="Count" /> is 0, Replace returns copy of <paramref name="Expression" />. 
		///           </returns>
		/// <param name="Expression">
		///               Required. String expression containing substring to replace.
		///           </param>
		/// <param name="Find">
		///               Required. Substring being searched for.
		///           </param>
		/// <param name="Replacement">
		///               Required. Replacement substring.
		///           </param>
		/// <param name="Start">
		///               Optional. Position within <paramref name="Expression" /> where substring search is to begin. If omitted, 1 is assumed.
		///           </param>
		/// <param name="Count">
		///               Optional. Number of substring substitutions to perform. If omitted, the default value is –1, which means "make all possible substitutions."
		///           </param>
		/// <param name="Compare">
		///               Optional. Numeric value indicating the kind of comparison to use when evaluating substrings. See Settings for values.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x060008EB RID: 2283 RVA: 0x0003F8CC File Offset: 0x0003E8CC
		public static string Replace(string Expression, string Find, string Replacement, int Start = 1, int Count = -1, [OptionCompare] CompareMethod Compare = CompareMethod.Binary)
		{
			string result;
			try
			{
				if (Count < -1)
				{
					throw new ArgumentException(Utils.GetResourceString("Argument_GEMinusOne1", new string[]
					{
						"Count"
					}));
				}
				if (Start <= 0)
				{
					throw new ArgumentException(Utils.GetResourceString("Argument_GTZero1", new string[]
					{
						"Start"
					}));
				}
				if (Expression == null || Start > Expression.Length)
				{
					result = null;
				}
				else
				{
					if (Start != 1)
					{
						Expression = Expression.Substring(checked(Start - 1));
					}
					if (Find != null)
					{
						if (Find.Length != 0 && Count != 0)
						{
							if (Count == -1)
							{
								Count = Expression.Length;
							}
							return Strings.ReplaceInternal(Expression, Find, Replacement, Count, Compare);
						}
					}
					result = Expression;
				}
			}
			catch (Exception ex)
			{
				throw ex;
			}
			return result;
		}

		// Token: 0x060008EC RID: 2284 RVA: 0x0003F988 File Offset: 0x0003E988
		private static string ReplaceInternal(string Expression, string Find, string Replacement, int Count, CompareMethod Compare)
		{
			int length = Expression.Length;
			int length2 = Find.Length;
			StringBuilder stringBuilder = new StringBuilder(length);
			CompareInfo compareInfo;
			CompareOptions options;
			if (Compare == CompareMethod.Text)
			{
				compareInfo = Utils.GetCultureInfo().CompareInfo;
				options = (CompareOptions.IgnoreCase | CompareOptions.IgnoreKanaType | CompareOptions.IgnoreWidth);
			}
			else
			{
				compareInfo = Strings.m_InvariantCompareInfo;
				options = CompareOptions.Ordinal;
			}
			checked
			{
				int i;
				while (i < length)
				{
					int num;
					if (num == Count)
					{
						stringBuilder.Append(Expression.Substring(i));
						break;
					}
					int num2 = compareInfo.IndexOf(Expression, Find, i, options);
					if (num2 < 0)
					{
						stringBuilder.Append(Expression.Substring(i));
						break;
					}
					stringBuilder.Append(Expression.Substring(i, num2 - i));
					stringBuilder.Append(Replacement);
					num++;
					i = num2 + length2;
				}
				return stringBuilder.ToString();
			}
		}

		/// <summary>
		///               Returns a string consisting of the specified number of spaces.
		///           </summary>
		/// <returns>
		///               Returns a string consisting of the specified number of spaces.
		///           </returns>
		/// <param name="Number">
		///               Required. Integer expression. The number of spaces you want in the string.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x060008ED RID: 2285 RVA: 0x0003FA3C File Offset: 0x0003EA3C
		public static string Space(int Number)
		{
			if (Number >= 0)
			{
				return new string(' ', Number);
			}
			throw new ArgumentException(Utils.GetResourceString("Argument_GEZero1", new string[]
			{
				"Number"
			}));
		}

		/// <summary>
		///               Returns a zero-based, one-dimensional array containing a specified number of substrings.
		///           </summary>
		/// <returns>String array. If <paramref name="Expression" /> is a zero-length string (""), Split returns a single-element array containing a zero-length string. If <paramref name="Delimiter" /> is a zero-length string, or if it does not appear anywhere in <paramref name="Expression" />, Split returns a single-element array containing the entire <paramref name="Expression" /> string.
		///           </returns>
		/// <param name="Expression">
		///               Required. String expression containing substrings and delimiters.
		///           </param>
		/// <param name="Delimiter">
		///               Optional. Any single character used to identify substring limits. If <paramref name="Delimiter" /> is omitted, the space character (" ") is assumed to be the delimiter.
		///           </param>
		/// <param name="Limit">
		///               Optional. Maximum number of substrings into which the input string should be split. The default, –1, indicates that the input string should be split at every occurrence of the <paramref name="Delimiter" /> string.
		///           </param>
		/// <param name="Compare">
		///               Optional. Numeric value indicating the comparison to use when evaluating substrings. See "Settings" for values.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x060008EE RID: 2286 RVA: 0x0003FA78 File Offset: 0x0003EA78
		public static string[] Split(string Expression, string Delimiter = " ", int Limit = -1, [OptionCompare] CompareMethod Compare = CompareMethod.Binary)
		{
			string[] result;
			try
			{
				if (Expression != null)
				{
					if (Expression.Length != 0)
					{
						if (Limit == -1)
						{
							Limit = checked(Expression.Length + 1);
						}
						int num;
						if (Delimiter == null)
						{
							num = 0;
						}
						else
						{
							num = Delimiter.Length;
						}
						if (num == 0)
						{
							return new string[]
							{
								Expression
							};
						}
						return Strings.SplitHelper(Expression, Delimiter, Limit, (int)Compare);
					}
				}
				result = new string[]
				{
					""
				};
			}
			catch (Exception ex)
			{
				throw ex;
			}
			return result;
		}

		// Token: 0x060008EF RID: 2287 RVA: 0x0003FAF8 File Offset: 0x0003EAF8
		private static string[] SplitHelper(string sSrc, string sFind, int cMaxSubStrings, int Compare)
		{
			int num;
			if (sFind == null)
			{
				num = 0;
			}
			else
			{
				num = sFind.Length;
			}
			int num2;
			if (sSrc == null)
			{
				num2 = 0;
			}
			else
			{
				num2 = sSrc.Length;
			}
			if (num == 0)
			{
				return new string[]
				{
					sSrc
				};
			}
			if (num2 == 0)
			{
				return new string[]
				{
					sSrc
				};
			}
			int num3 = 20;
			if (num3 > cMaxSubStrings)
			{
				num3 = cMaxSubStrings;
			}
			checked
			{
				string[] array = new string[num3 + 1];
				CompareOptions options;
				CompareInfo compareInfo;
				if (Compare == 0)
				{
					options = CompareOptions.Ordinal;
					compareInfo = Strings.m_InvariantCompareInfo;
				}
				else
				{
					compareInfo = Utils.GetCultureInfo().CompareInfo;
					options = (CompareOptions.IgnoreCase | CompareOptions.IgnoreKanaType | CompareOptions.IgnoreWidth);
				}
				int i;
				int num5;
				while (i < num2)
				{
					int num4 = compareInfo.IndexOf(sSrc, sFind, i, num2 - i, options);
					string text;
					if (num4 == -1 || num5 + 1 == cMaxSubStrings)
					{
						text = sSrc.Substring(i);
						if (text == null)
						{
							text = "";
						}
						array[num5] = text;
						break;
					}
					text = sSrc.Substring(i, num4 - i);
					if (text == null)
					{
						text = "";
					}
					array[num5] = text;
					i = num4 + num;
					num5++;
					if (num5 > num3)
					{
						num3 += 20;
						if (num3 > cMaxSubStrings)
						{
							num3 = cMaxSubStrings + 1;
						}
						array = (string[])Utils.CopyArray((Array)array, new string[num3 + 1]);
					}
					array[num5] = "";
					if (num5 == cMaxSubStrings)
					{
						text = sSrc.Substring(i);
						if (text == null)
						{
							text = "";
						}
						array[num5] = text;
						break;
					}
				}
				if (num5 + 1 == array.Length)
				{
					return array;
				}
				return (string[])Utils.CopyArray((Array)array, new string[num5 + 1]);
			}
		}

		/// <summary>
		///               Returns a left-aligned string containing the specified string adjusted to the specified length.
		///           </summary>
		/// <returns>
		///               Returns a left-aligned string containing the specified string adjusted to the specified length.
		///           </returns>
		/// <param name="Source">
		///               Required. String expression. Name of string variable.
		///           </param>
		/// <param name="Length">
		///               Required. Integer expression. Length of returned string.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x060008F0 RID: 2288 RVA: 0x0003FC6C File Offset: 0x0003EC6C
		public static string LSet(string Source, int Length)
		{
			if (Length == 0)
			{
				return "";
			}
			if (Source == null)
			{
				return new string(' ', Length);
			}
			if (Length > Source.Length)
			{
				return Source.PadRight(Length);
			}
			return Source.Substring(0, Length);
		}

		/// <summary>
		///               Returns a right-aligned string containing the specified string adjusted to the specified length. 
		///           </summary>
		/// <returns>
		///               Returns a right-aligned string containing the specified string adjusted to the specified length. 
		///           </returns>
		/// <param name="Source">
		///               Required. String expression. Name of string variable.
		///           </param>
		/// <param name="Length">
		///               Required. Integer expression. Length of returned string.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x060008F1 RID: 2289 RVA: 0x0003FCA8 File Offset: 0x0003ECA8
		public static string RSet(string Source, int Length)
		{
			if (Length == 0)
			{
				return "";
			}
			if (Source == null)
			{
				return new string(' ', Length);
			}
			if (Length > Source.Length)
			{
				return Source.PadLeft(Length);
			}
			return Source.Substring(0, Length);
		}

		/// <summary>
		///               Returns a string or object consisting of the specified character repeated the specified number of times.
		///           </summary>
		/// <returns>
		///               Returns a string or object consisting of the specified character repeated the specified number of times.
		///           </returns>
		/// <param name="Number">
		///               Required. Integer expression. The length to the string to be returned.
		///           </param>
		/// <param name="Character">
		///               Required. Any valid Char, String, or Object expression. Only the first character of the expression will be used. If Character is of type Object, it must contain either a Char or a String value. 
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x060008F2 RID: 2290 RVA: 0x0003FCE4 File Offset: 0x0003ECE4
		public static object StrDup(int Number, object Character)
		{
			if (Number < 0)
			{
				throw new ArgumentException(Utils.GetResourceString("Argument_InvalidValue1", new string[]
				{
					"Number"
				}));
			}
			if (Character == null)
			{
				throw new ArgumentNullException(Utils.GetResourceString("Argument_InvalidNullValue1", new string[]
				{
					"Character"
				}));
			}
			string text = Character as string;
			char c;
			if (text != null)
			{
				if (text.Length == 0)
				{
					throw new ArgumentException(Utils.GetResourceString("Argument_LengthGTZero1", new string[]
					{
						"Character"
					}));
				}
				c = text[0];
			}
			else
			{
				try
				{
					c = Conversions.ToChar(Character);
				}
				catch (StackOverflowException ex)
				{
					throw ex;
				}
				catch (OutOfMemoryException ex2)
				{
					throw ex2;
				}
				catch (ThreadAbortException ex3)
				{
					throw ex3;
				}
				catch (Exception)
				{
					throw new ArgumentException(Utils.GetResourceString("Argument_InvalidValue1", new string[]
					{
						"Character"
					}));
				}
			}
			return new string(c, Number);
		}

		/// <summary>
		///               Returns a string or object consisting of the specified character repeated the specified number of times.
		///           </summary>
		/// <returns>
		///               Returns a string or object consisting of the specified character repeated the specified number of times.
		///           </returns>
		/// <param name="Number">
		///               Required. Integer expression. The length to the string to be returned.
		///           </param>
		/// <param name="Character">
		///               Required. Any valid Char, String, or Object expression. Only the first character of the expression will be used. If Character is of type Object, it must contain either a Char or a String value. 
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x060008F3 RID: 2291 RVA: 0x0003FDF4 File Offset: 0x0003EDF4
		public static string StrDup(int Number, char Character)
		{
			if (Number < 0)
			{
				throw new ArgumentException(Utils.GetResourceString("Argument_GEZero1", new string[]
				{
					"Number"
				}));
			}
			return new string(Character, Number);
		}

		/// <summary>
		///               Returns a string or object consisting of the specified character repeated the specified number of times.
		///           </summary>
		/// <returns>
		///               Returns a string or object consisting of the specified character repeated the specified number of times.
		///           </returns>
		/// <param name="Number">
		///               Required. Integer expression. The length to the string to be returned.
		///           </param>
		/// <param name="Character">
		///               Required. Any valid Char, String, or Object expression. Only the first character of the expression will be used. If Character is of type Object, it must contain either a Char or a String value. 
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x060008F4 RID: 2292 RVA: 0x0003FE2C File Offset: 0x0003EE2C
		public static string StrDup(int Number, string Character)
		{
			if (Number < 0)
			{
				throw new ArgumentException(Utils.GetResourceString("Argument_GEZero1", new string[]
				{
					"Number"
				}));
			}
			if (Character == null || Character.Length == 0)
			{
				throw new ArgumentException(Utils.GetResourceString("Argument_LengthGTZero1", new string[]
				{
					"Character"
				}));
			}
			return new string(Character[0], Number);
		}

		/// <summary>
		///               Returns a string in which the character order of a specified string is reversed.
		///           </summary>
		/// <returns>
		///               Returns a string in which the character order of a specified string is reversed.
		///           </returns>
		/// <param name="Expression">
		///               Required. String expression whose characters are to be reversed. If <paramref name="Expression" /> is a zero-length string (""), a zero-length string is returned.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x060008F5 RID: 2293 RVA: 0x0003FE98 File Offset: 0x0003EE98
		public static string StrReverse(string Expression)
		{
			if (Expression == null)
			{
				return "";
			}
			int length = Expression.Length;
			if (length == 0)
			{
				return "";
			}
			int num = 0;
			checked
			{
				int num2 = length - 1;
				for (int i = num; i <= num2; i++)
				{
					char c = Expression[i];
					UnicodeCategory unicodeCategory = char.GetUnicodeCategory(c);
					if (unicodeCategory == UnicodeCategory.Surrogate || unicodeCategory == UnicodeCategory.NonSpacingMark || unicodeCategory == UnicodeCategory.SpacingCombiningMark || unicodeCategory == UnicodeCategory.EnclosingMark)
					{
						return Strings.InternalStrReverse(Expression, i, length);
					}
				}
				char[] array = Expression.ToCharArray();
				Array.Reverse(array);
				return new string(array);
			}
		}

		// Token: 0x060008F6 RID: 2294 RVA: 0x0003FF14 File Offset: 0x0003EF14
		private static string InternalStrReverse(string Expression, int SrcIndex, int Length)
		{
			StringBuilder stringBuilder = new StringBuilder(Length);
			stringBuilder.Length = Length;
			TextElementEnumerator textElementEnumerator = StringInfo.GetTextElementEnumerator(Expression, SrcIndex);
			if (!textElementEnumerator.MoveNext())
			{
				return "";
			}
			int i = 0;
			checked
			{
				int j = Length - 1;
				while (i < SrcIndex)
				{
					stringBuilder[j] = Expression[i];
					j--;
					i++;
				}
				int num = textElementEnumerator.ElementIndex;
				while (j >= 0)
				{
					SrcIndex = num;
					if (textElementEnumerator.MoveNext())
					{
						num = textElementEnumerator.ElementIndex;
					}
					else
					{
						num = Length;
					}
					for (i = num - 1; i >= SrcIndex; i--)
					{
						stringBuilder[j] = Expression[i];
						j--;
					}
				}
				return stringBuilder.ToString();
			}
		}

		/// <summary>
		///               Returns a string or character containing the specified string converted to uppercase.
		///           </summary>
		/// <returns>
		///               Returns a string or character containing the specified string converted to uppercase.
		///           </returns>
		/// <param name="Value">
		///               Required. Any valid String or Char expression.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x060008F7 RID: 2295 RVA: 0x0003FFBC File Offset: 0x0003EFBC
		public static string UCase(string Value)
		{
			string result;
			try
			{
				if (Value == null)
				{
					result = "";
				}
				else
				{
					result = Thread.CurrentThread.CurrentCulture.TextInfo.ToUpper(Value);
				}
			}
			catch (Exception ex)
			{
				throw ex;
			}
			return result;
		}

		/// <summary>
		///               Returns a string or character containing the specified string converted to uppercase.
		///           </summary>
		/// <returns>
		///               Returns a string or character containing the specified string converted to uppercase.
		///           </returns>
		/// <param name="Value">
		///               Required. Any valid String or Char expression.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x060008F8 RID: 2296 RVA: 0x00040000 File Offset: 0x0003F000
		public static char UCase(char Value)
		{
			char result;
			try
			{
				result = Thread.CurrentThread.CurrentCulture.TextInfo.ToUpper(Value);
			}
			catch (Exception ex)
			{
				throw ex;
			}
			return result;
		}

		// Token: 0x060008F9 RID: 2297 RVA: 0x0004003C File Offset: 0x0003F03C
		private static bool FormatNamed(object Expression, string Style, ref string ReturnValue)
		{
			int length = Style.Length;
			ReturnValue = null;
			switch (length)
			{
			case 5:
			{
				char c = Style[0];
				if (c == 'f' || c == 'F')
				{
					if (string.Compare(Style, "fixed", StringComparison.OrdinalIgnoreCase) == 0)
					{
						ReturnValue = Conversions.ToDouble(Expression).ToString("0.00", null);
						return true;
					}
				}
				break;
			}
			case 6:
			{
				char c2 = Style[0];
				if (c2 == 'y' || c2 == 'Y')
				{
					if (string.Compare(Style, "yes/no", StringComparison.OrdinalIgnoreCase) == 0)
					{
						ReturnValue = ((-((Conversions.ToBoolean(Expression) > false) ? 1 : 0)) ? 1 : 0).ToString(Strings.CachedYesNoFormatStyle, null);
						return true;
					}
				}
				else if (c2 == 'o' || c2 == 'O')
				{
					if (string.Compare(Style, "on/off", StringComparison.OrdinalIgnoreCase) == 0)
					{
						ReturnValue = ((-((Conversions.ToBoolean(Expression) > false) ? 1 : 0)) ? 1 : 0).ToString(Strings.CachedOnOffFormatStyle, null);
						return true;
					}
				}
				break;
			}
			case 7:
			{
				char c3 = Style[0];
				if (c3 == 'p' || c3 == 'P')
				{
					if (string.Compare(Style, "percent", StringComparison.OrdinalIgnoreCase) == 0)
					{
						ReturnValue = Conversions.ToDouble(Expression).ToString("0.00%", null);
						return true;
					}
				}
				break;
			}
			case 8:
			{
				char c4 = Style[0];
				if (c4 == 's' || c4 == 'S')
				{
					if (string.Compare(Style, "standard", StringComparison.OrdinalIgnoreCase) == 0)
					{
						ReturnValue = Conversions.ToDouble(Expression).ToString("N2", null);
						return true;
					}
				}
				else if (c4 == 'c' || c4 == 'C')
				{
					if (string.Compare(Style, "currency", StringComparison.OrdinalIgnoreCase) == 0)
					{
						ReturnValue = Conversions.ToDouble(Expression).ToString("C", null);
						return true;
					}
				}
				break;
			}
			case 9:
			{
				char c5 = Style[5];
				if (c5 == 't' || c5 == 'T')
				{
					if (string.Compare(Style, "long time", StringComparison.OrdinalIgnoreCase) == 0)
					{
						ReturnValue = Conversions.ToDate(Expression).ToString("T", null);
						return true;
					}
				}
				else if (c5 == 'd' || c5 == 'D')
				{
					if (string.Compare(Style, "long date", StringComparison.OrdinalIgnoreCase) == 0)
					{
						ReturnValue = Conversions.ToDate(Expression).ToString("D", null);
						return true;
					}
				}
				break;
			}
			case 10:
				switch (Style[6])
				{
				case 'A':
				case 'a':
					if (string.Compare(Style, "true/false", StringComparison.OrdinalIgnoreCase) == 0)
					{
						ReturnValue = ((-((Conversions.ToBoolean(Expression) > false) ? 1 : 0)) ? 1 : 0).ToString(Strings.CachedTrueFalseFormatStyle, null);
						return true;
					}
					break;
				case 'D':
				case 'd':
					if (string.Compare(Style, "short date", StringComparison.OrdinalIgnoreCase) == 0)
					{
						ReturnValue = Conversions.ToDate(Expression).ToString("d", null);
						return true;
					}
					break;
				case 'I':
				case 'i':
					if (string.Compare(Style, "scientific", StringComparison.OrdinalIgnoreCase) == 0)
					{
						double d = Conversions.ToDouble(Expression);
						if (double.IsNaN(d) || double.IsInfinity(d))
						{
							ReturnValue = d.ToString("G", null);
						}
						else
						{
							ReturnValue = d.ToString("0.00E+00", null);
						}
						return true;
					}
					break;
				case 'T':
				case 't':
					if (string.Compare(Style, "short time", StringComparison.OrdinalIgnoreCase) == 0)
					{
						ReturnValue = Conversions.ToDate(Expression).ToString("t", null);
						return true;
					}
					break;
				}
				break;
			case 11:
			{
				char c6 = Style[7];
				if (c6 == 't' || c6 == 'T')
				{
					if (string.Compare(Style, "medium time", StringComparison.OrdinalIgnoreCase) == 0)
					{
						ReturnValue = Conversions.ToDate(Expression).ToString("T", null);
						return true;
					}
				}
				else if (c6 == 'd' || c6 == 'D')
				{
					if (string.Compare(Style, "medium date", StringComparison.OrdinalIgnoreCase) == 0)
					{
						ReturnValue = Conversions.ToDate(Expression).ToString("D", null);
						return true;
					}
				}
				break;
			}
			case 12:
			{
				char c7 = Style[0];
				if (c7 == 'g' || c7 == 'G')
				{
					if (string.Compare(Style, "general date", StringComparison.OrdinalIgnoreCase) == 0)
					{
						ReturnValue = Conversions.ToDate(Expression).ToString("G", null);
						return true;
					}
				}
				break;
			}
			case 14:
			{
				char c8 = Style[0];
				if ((c8 == 'g' || c8 == 'G') && string.Compare(Style, "general number", StringComparison.OrdinalIgnoreCase) == 0)
				{
					ReturnValue = Conversions.ToDouble(Expression).ToString("G", null);
					return true;
				}
				break;
			}
			}
			return false;
		}

		/// <summary>
		///               Returns a string formatted according to instructions contained in a format String expression.
		///           </summary>
		/// <returns>
		///               Returns a string formatted according to instructions contained in a format String expression.
		///           </returns>
		/// <param name="Expression">
		///               Required. Any valid expression.
		///           </param>
		/// <param name="Style">
		///               Optional. A valid named or user-defined format String expression.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x060008FA RID: 2298 RVA: 0x0004053C File Offset: 0x0003F53C
		public static string Format(object Expression, string Style = "")
		{
			string result;
			try
			{
				IFormatProvider formatProvider = null;
				if (Expression == null || Expression.GetType() == null)
				{
					result = "";
				}
				else if (Style == null || Style.Length == 0)
				{
					result = Conversions.ToString(Expression);
				}
				else
				{
					IConvertible convertible = (IConvertible)Expression;
					TypeCode typeCode = convertible.GetTypeCode();
					if (Style.Length > 0)
					{
						try
						{
							string result2 = null;
							if (Strings.FormatNamed(Expression, Style, ref result2))
							{
								return result2;
							}
						}
						catch (StackOverflowException ex)
						{
							throw ex;
						}
						catch (OutOfMemoryException ex2)
						{
							throw ex2;
						}
						catch (ThreadAbortException ex3)
						{
							throw ex3;
						}
						catch (Exception)
						{
							return Conversions.ToString(Expression);
						}
					}
					IFormattable formattable = Expression as IFormattable;
					if (formattable == null)
					{
						typeCode = Convert.GetTypeCode(Expression);
						if (typeCode != TypeCode.String && typeCode != TypeCode.Boolean)
						{
							throw new ArgumentException(Utils.GetResourceString("Argument_InvalidValue1", new string[]
							{
								"Expression"
							}));
						}
					}
					switch (typeCode)
					{
					case TypeCode.Empty:
						return "";
					case TypeCode.Object:
					case TypeCode.Char:
					case TypeCode.SByte:
					case TypeCode.Byte:
					case TypeCode.Int16:
					case TypeCode.UInt16:
					case TypeCode.Int32:
					case TypeCode.UInt32:
					case TypeCode.Int64:
					case TypeCode.UInt64:
					case TypeCode.Decimal:
					case TypeCode.DateTime:
						return formattable.ToString(Style, formatProvider);
					case TypeCode.DBNull:
						return "";
					case TypeCode.Boolean:
						return string.Format(formatProvider, Style, new object[]
						{
							Conversions.ToString(convertible.ToBoolean(null))
						});
					case TypeCode.Single:
					{
						float num = convertible.ToSingle(null);
						if (Style == null || Style.Length == 0)
						{
							return Conversions.ToString(num);
						}
						if (num == 0f)
						{
							num = 0f;
						}
						return num.ToString(Style, formatProvider);
					}
					case TypeCode.Double:
					{
						double num2 = convertible.ToDouble(null);
						if (Style == null || Style.Length == 0)
						{
							return Conversions.ToString(num2);
						}
						if (num2 == 0.0)
						{
							num2 = 0.0;
						}
						return num2.ToString(Style, formatProvider);
					}
					case TypeCode.String:
						return string.Format(formatProvider, Style, new object[]
						{
							Expression
						});
					}
					result = formattable.ToString(Style, formatProvider);
				}
			}
			catch (Exception ex4)
			{
				throw ex4;
			}
			return result;
		}

		/// <summary>
		///               Returns an expression formatted as a currency value using the currency symbol defined in the system control panel.
		///           </summary>
		/// <returns>
		///               Returns an expression formatted as a currency value using the currency symbol defined in the system control panel.
		///           </returns>
		/// <param name="Expression">
		///               Required. Expression to be formatted.
		///           </param>
		/// <param name="NumDigitsAfterDecimal">
		///               Optional. Numeric value indicating how many places are displayed to the right of the decimal. Default value is –1, which indicates that the computer's regional settings are used.
		///           </param>
		/// <param name="IncludeLeadingDigit">
		///               Optional. TriState enumeration that indicates whether or not a leading zero is displayed for fractional values. See "Settings" for values.
		///           </param>
		/// <param name="UseParensForNegativeNumbers">
		///               Optional. TriState enumeration that indicates whether or not to place negative values within parentheses. See "Settings" for values.
		///           </param>
		/// <param name="GroupDigits">
		///               Optional. TriState enumeration that indicates whether or not numbers are grouped using the group delimiter specified in the computer's regional settings. See "Settings" for values.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x060008FB RID: 2299 RVA: 0x000407D0 File Offset: 0x0003F7D0
		public static string FormatCurrency(object Expression, int NumDigitsAfterDecimal = -1, TriState IncludeLeadingDigit = TriState.UseDefault, TriState UseParensForNegativeNumbers = TriState.UseDefault, TriState GroupDigits = TriState.UseDefault)
		{
			IFormatProvider formatProvider = null;
			string result;
			try
			{
				Strings.ValidateTriState(IncludeLeadingDigit);
				Strings.ValidateTriState(UseParensForNegativeNumbers);
				Strings.ValidateTriState(GroupDigits);
				if (NumDigitsAfterDecimal > 99)
				{
					throw new ArgumentException(Utils.GetResourceString("Argument_Range0to99_1", new string[]
					{
						"NumDigitsAfterDecimal"
					}));
				}
				if (Expression == null)
				{
					result = "";
				}
				else
				{
					Type type = Expression.GetType();
					if (type == typeof(string))
					{
						Expression = Conversions.ToDouble(Expression);
					}
					else if (!Symbols.IsNumericType(type))
					{
						throw new InvalidCastException(Utils.GetResourceString("InvalidCast_FromTo", new string[]
						{
							Utils.VBFriendlyName(type),
							"Currency"
						}));
					}
					IFormattable formattable = (IFormattable)Expression;
					if (IncludeLeadingDigit == TriState.False)
					{
						double num = Conversions.ToDouble(Expression);
						if (num >= 1.0 || num <= -1.0)
						{
							IncludeLeadingDigit = TriState.True;
						}
					}
					string currencyFormatString = Strings.GetCurrencyFormatString(IncludeLeadingDigit, NumDigitsAfterDecimal, UseParensForNegativeNumbers, GroupDigits, ref formatProvider);
					result = formattable.ToString(currencyFormatString, formatProvider);
				}
			}
			catch (Exception ex)
			{
				throw ex;
			}
			return result;
		}

		/// <summary>
		///               Returns a string expression representing a date/time value.
		///           </summary>
		/// <returns>
		///               Returns a string expression representing a date/time value.
		///           </returns>
		/// <param name="Expression">
		///               Required. Date expression to be formatted.
		///           </param>
		/// <param name="NamedFormat">
		///               Optional. Numeric value that indicates the date/time format used. If omitted, DateFormat.GeneralDate is used.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x060008FC RID: 2300 RVA: 0x000408E4 File Offset: 0x0003F8E4
		public static string FormatDateTime(DateTime Expression, DateFormat NamedFormat = DateFormat.GeneralDate)
		{
			string result;
			try
			{
				string format;
				switch (NamedFormat)
				{
				case DateFormat.GeneralDate:
					if (Expression.TimeOfDay.Ticks == Expression.Ticks)
					{
						format = "T";
					}
					else if (Expression.TimeOfDay.Ticks == 0L)
					{
						format = "d";
					}
					else
					{
						format = "G";
					}
					break;
				case DateFormat.LongDate:
					format = "D";
					break;
				case DateFormat.ShortDate:
					format = "d";
					break;
				case DateFormat.LongTime:
					format = "T";
					break;
				case DateFormat.ShortTime:
					format = "HH:mm";
					break;
				default:
					throw ExceptionUtils.VbMakeException(5);
				}
				result = Expression.ToString(format, null);
			}
			catch (Exception ex)
			{
				throw ex;
			}
			return result;
		}

		/// <summary>
		///               Returns an expression formatted as a number.
		///           </summary>
		/// <returns>
		///               Returns an expression formatted as a number.
		///           </returns>
		/// <param name="Expression">
		///               Required. Expression to be formatted.
		///           </param>
		/// <param name="NumDigitsAfterDecimal">
		///               Optional. Numeric value indicating how many places are displayed to the right of the decimal. The default value is –1, which indicates that the computer's regional settings are used.
		///           </param>
		/// <param name="IncludeLeadingDigit">
		///               Optional. TriState constant that indicates whether a leading 0 is displayed for fractional values. See "Settings" for values.
		///           </param>
		/// <param name="UseParensForNegativeNumbers">
		///               Optional. TriState constant that indicates whether to place negative values within parentheses. See "Settings" for values.
		///           </param>
		/// <param name="GroupDigits">
		///               Optional. TriState constant that indicates whether or not numbers are grouped using the group delimiter specified in the locale settings. See "Settings" for values.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x060008FD RID: 2301 RVA: 0x0004099C File Offset: 0x0003F99C
		public static string FormatNumber(object Expression, int NumDigitsAfterDecimal = -1, TriState IncludeLeadingDigit = TriState.UseDefault, TriState UseParensForNegativeNumbers = TriState.UseDefault, TriState GroupDigits = TriState.UseDefault)
		{
			string result;
			try
			{
				Strings.ValidateTriState(IncludeLeadingDigit);
				Strings.ValidateTriState(UseParensForNegativeNumbers);
				Strings.ValidateTriState(GroupDigits);
				if (Expression == null)
				{
					result = "";
				}
				else
				{
					Type type = Expression.GetType();
					if (type == typeof(string))
					{
						Expression = Conversions.ToDouble(Expression);
					}
					else if (type == typeof(bool))
					{
						if (Conversions.ToBoolean(Expression))
						{
							Expression = -1.0;
						}
						else
						{
							Expression = 0.0;
						}
					}
					else if (!Symbols.IsNumericType(type))
					{
						throw new InvalidCastException(Utils.GetResourceString("InvalidCast_FromTo", new string[]
						{
							Utils.VBFriendlyName(type),
							"Currency"
						}));
					}
					IFormattable formattable = (IFormattable)Expression;
					result = formattable.ToString(Strings.GetNumberFormatString(NumDigitsAfterDecimal, IncludeLeadingDigit, UseParensForNegativeNumbers, GroupDigits), null);
				}
			}
			catch (Exception ex)
			{
				throw ex;
			}
			return result;
		}

		// Token: 0x060008FE RID: 2302 RVA: 0x00040A8C File Offset: 0x0003FA8C
		internal static string GetFormatString(int NumDigitsAfterDecimal, TriState IncludeLeadingDigit, TriState UseParensForNegativeNumbers, TriState GroupDigits, Strings.FormatType FormatTypeValue)
		{
			StringBuilder stringBuilder = new StringBuilder(30);
			CultureInfo cultureInfo = Utils.GetCultureInfo();
			NumberFormatInfo numberFormatInfo = (NumberFormatInfo)cultureInfo.GetFormat(typeof(NumberFormatInfo));
			if (NumDigitsAfterDecimal < -1)
			{
				throw ExceptionUtils.VbMakeException(5);
			}
			if (NumDigitsAfterDecimal == -1)
			{
				if (FormatTypeValue == Strings.FormatType.Percent)
				{
					NumDigitsAfterDecimal = numberFormatInfo.NumberDecimalDigits;
				}
				else if (FormatTypeValue == Strings.FormatType.Number)
				{
					NumDigitsAfterDecimal = numberFormatInfo.NumberDecimalDigits;
				}
				else if (FormatTypeValue == Strings.FormatType.Currency)
				{
					NumDigitsAfterDecimal = numberFormatInfo.CurrencyDecimalDigits;
				}
			}
			if (GroupDigits == TriState.UseDefault)
			{
				GroupDigits = TriState.True;
				if (FormatTypeValue == Strings.FormatType.Percent)
				{
					if (Strings.IsArrayEmpty(numberFormatInfo.PercentGroupSizes))
					{
						GroupDigits = TriState.False;
					}
				}
				else if (FormatTypeValue == Strings.FormatType.Number)
				{
					if (Strings.IsArrayEmpty(numberFormatInfo.NumberGroupSizes))
					{
						GroupDigits = TriState.False;
					}
				}
				else if (FormatTypeValue == Strings.FormatType.Currency && Strings.IsArrayEmpty(numberFormatInfo.CurrencyGroupSizes))
				{
					GroupDigits = TriState.False;
				}
			}
			if (UseParensForNegativeNumbers == TriState.UseDefault)
			{
				UseParensForNegativeNumbers = TriState.False;
				if (FormatTypeValue == Strings.FormatType.Number)
				{
					if (numberFormatInfo.NumberNegativePattern == 0)
					{
						UseParensForNegativeNumbers = TriState.True;
					}
				}
				else if (FormatTypeValue == Strings.FormatType.Currency && numberFormatInfo.CurrencyNegativePattern == 0)
				{
					UseParensForNegativeNumbers = TriState.True;
				}
			}
			string value;
			if (GroupDigits == TriState.True)
			{
				value = "#,##";
			}
			else
			{
				value = "";
			}
			string value2;
			if (IncludeLeadingDigit != TriState.False)
			{
				value2 = "0";
			}
			else
			{
				value2 = "#";
			}
			string value3;
			if (NumDigitsAfterDecimal > 0)
			{
				value3 = "." + new string('0', NumDigitsAfterDecimal);
			}
			else
			{
				value3 = "";
			}
			if (FormatTypeValue == Strings.FormatType.Currency)
			{
				stringBuilder.Append(numberFormatInfo.CurrencySymbol);
			}
			stringBuilder.Append(value);
			stringBuilder.Append(value2);
			stringBuilder.Append(value3);
			if (FormatTypeValue == Strings.FormatType.Percent)
			{
				stringBuilder.Append(numberFormatInfo.PercentSymbol);
			}
			if (UseParensForNegativeNumbers == TriState.True)
			{
				string value4 = stringBuilder.ToString();
				stringBuilder.Append(";(");
				stringBuilder.Append(value4);
				stringBuilder.Append(")");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060008FF RID: 2303 RVA: 0x00040C2C File Offset: 0x0003FC2C
		internal static string GetCurrencyFormatString(TriState IncludeLeadingDigit, int NumDigitsAfterDecimal, TriState UseParensForNegativeNumbers, TriState GroupDigits, ref IFormatProvider formatProvider)
		{
			string result = "C";
			CultureInfo cultureInfo = Utils.GetCultureInfo();
			NumberFormatInfo numberFormatInfo = (NumberFormatInfo)cultureInfo.GetFormat(typeof(NumberFormatInfo));
			numberFormatInfo = (NumberFormatInfo)numberFormatInfo.Clone();
			if (GroupDigits == TriState.False)
			{
				numberFormatInfo.CurrencyGroupSizes = new int[]
				{
					0
				};
			}
			int currencyPositivePattern = numberFormatInfo.CurrencyPositivePattern;
			int num = numberFormatInfo.CurrencyNegativePattern;
			if (UseParensForNegativeNumbers == TriState.UseDefault)
			{
				switch (num)
				{
				case 0:
				case 4:
				case 14:
				case 15:
					UseParensForNegativeNumbers = TriState.True;
					goto IL_168;
				}
				UseParensForNegativeNumbers = TriState.False;
			}
			else if (UseParensForNegativeNumbers == TriState.False)
			{
				switch (num)
				{
				case 0:
					num = 1;
					break;
				case 4:
					num = 5;
					break;
				case 14:
					num = 9;
					break;
				case 15:
					num = 10;
					break;
				}
			}
			else
			{
				UseParensForNegativeNumbers = TriState.True;
				switch (num)
				{
				case 1:
				case 2:
				case 3:
					num = 0;
					break;
				case 5:
				case 6:
				case 7:
					num = 4;
					break;
				case 8:
				case 10:
				case 13:
					num = 15;
					break;
				case 9:
				case 11:
				case 12:
					num = 14;
					break;
				}
			}
			IL_168:
			numberFormatInfo.CurrencyNegativePattern = num;
			if (NumDigitsAfterDecimal == -1)
			{
				NumDigitsAfterDecimal = numberFormatInfo.CurrencyDecimalDigits;
			}
			numberFormatInfo.CurrencyDecimalDigits = NumDigitsAfterDecimal;
			formatProvider = new FormatInfoHolder(numberFormatInfo);
			if (IncludeLeadingDigit == TriState.False)
			{
				numberFormatInfo.NumberGroupSizes = numberFormatInfo.CurrencyGroupSizes;
				string text = Strings.CurrencyPositiveFormatStrings[currencyPositivePattern] + ";" + Strings.CurrencyNegativeFormatStrings[num];
				string text2;
				if (GroupDigits == TriState.False)
				{
					if (IncludeLeadingDigit == TriState.False)
					{
						text2 = "#";
					}
					else
					{
						text2 = "0";
					}
				}
				else if (IncludeLeadingDigit == TriState.False)
				{
					text2 = "#,###";
				}
				else
				{
					text2 = "#,##0";
				}
				if (NumDigitsAfterDecimal > 0)
				{
					text2 = text2 + "." + new string('0', NumDigitsAfterDecimal);
				}
				if (string.CompareOrdinal("$", numberFormatInfo.CurrencySymbol) != 0)
				{
					text = text.Replace("$", numberFormatInfo.CurrencySymbol.Replace("'", "''"));
				}
				return text.Replace("n", text2);
			}
			return result;
		}

		// Token: 0x06000900 RID: 2304 RVA: 0x00040E84 File Offset: 0x0003FE84
		internal static string GetNumberFormatString(int NumDigitsAfterDecimal, TriState IncludeLeadingDigit, TriState UseParensForNegativeNumbers, TriState GroupDigits)
		{
			CultureInfo cultureInfo = Utils.GetCultureInfo();
			NumberFormatInfo numberFormatInfo = (NumberFormatInfo)cultureInfo.GetFormat(typeof(NumberFormatInfo));
			if (NumDigitsAfterDecimal == -1)
			{
				NumDigitsAfterDecimal = numberFormatInfo.NumberDecimalDigits;
			}
			else if (NumDigitsAfterDecimal > 99 || NumDigitsAfterDecimal < -1)
			{
				throw new ArgumentException(Utils.GetResourceString("Argument_Range0to99_1", new string[]
				{
					"NumDigitsAfterDecimal"
				}));
			}
			if (GroupDigits == TriState.UseDefault)
			{
				if (numberFormatInfo.NumberGroupSizes == null || numberFormatInfo.NumberGroupSizes.Length == 0)
				{
					GroupDigits = TriState.False;
				}
				else
				{
					GroupDigits = TriState.True;
				}
			}
			int num = numberFormatInfo.NumberNegativePattern;
			if (UseParensForNegativeNumbers == TriState.UseDefault)
			{
				int num2 = num;
				if (num2 == 0)
				{
					UseParensForNegativeNumbers = TriState.True;
				}
				else
				{
					UseParensForNegativeNumbers = TriState.False;
				}
			}
			else if (UseParensForNegativeNumbers == TriState.False)
			{
				if (num == 0)
				{
					num = 1;
				}
			}
			else
			{
				UseParensForNegativeNumbers = TriState.True;
				switch (num)
				{
				case 1:
				case 2:
				case 3:
				case 4:
					num = 0;
					break;
				}
			}
			if (UseParensForNegativeNumbers == TriState.UseDefault)
			{
				UseParensForNegativeNumbers = TriState.True;
			}
			string text = "n;" + Strings.NumberNegativeFormatStrings[num];
			if (string.CompareOrdinal("-", numberFormatInfo.NegativeSign) != 0)
			{
				text = text.Replace("-", "\"" + numberFormatInfo.NegativeSign + "\"");
			}
			string text2;
			if (IncludeLeadingDigit != TriState.False)
			{
				text2 = "0";
			}
			else
			{
				text2 = "#";
			}
			checked
			{
				if (GroupDigits != TriState.False && numberFormatInfo.NumberGroupSizes.Length != 0)
				{
					if (numberFormatInfo.NumberGroupSizes.Length == 1)
					{
						text2 = "#," + new string('#', numberFormatInfo.NumberGroupSizes[0]) + text2;
					}
					else
					{
						text2 = new string('#', numberFormatInfo.NumberGroupSizes[0] - 1) + text2;
						int num3 = 1;
						int upperBound = numberFormatInfo.NumberGroupSizes.GetUpperBound(0);
						for (int i = num3; i <= upperBound; i++)
						{
							text2 = "," + new string('#', numberFormatInfo.NumberGroupSizes[i]) + "," + text2;
						}
					}
				}
				if (NumDigitsAfterDecimal > 0)
				{
					text2 = text2 + "." + new string('0', NumDigitsAfterDecimal);
				}
				return Strings.Replace(text, "n", text2, 1, -1, CompareMethod.Binary);
			}
		}

		/// <summary>
		///               Returns an expression formatted as a percentage (that is, multiplied by 100) with a trailing % character.
		///           </summary>
		/// <returns>
		///               Returns an expression formatted as a percentage (that is, multiplied by 100) with a trailing % character.
		///           </returns>
		/// <param name="Expression">
		///               Required. Expression to be formatted.
		///           </param>
		/// <param name="NumDigitsAfterDecimal">
		///               Optional. Numeric value indicating how many places to the right of the decimal are displayed. Default value is –1, which indicates that the locale settings are used.
		///           </param>
		/// <param name="IncludeLeadingDigit">
		///               Optional. TriState constant that indicates whether or not a leading zero displays for fractional values. See "Settings" for values.
		///           </param>
		/// <param name="UseParensForNegativeNumbers">
		///               Optional. TriState constant that indicates whether or not to place negative values within parentheses. See "Settings" for values.
		///           </param>
		/// <param name="GroupDigits">
		///               Optional. TriState constant that indicates whether or not numbers are grouped using the group delimiter specified in the locale settings. See "Settings" for values.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x06000901 RID: 2305 RVA: 0x00041080 File Offset: 0x00040080
		public static string FormatPercent(object Expression, int NumDigitsAfterDecimal = -1, TriState IncludeLeadingDigit = TriState.UseDefault, TriState UseParensForNegativeNumbers = TriState.UseDefault, TriState GroupDigits = TriState.UseDefault)
		{
			Strings.ValidateTriState(IncludeLeadingDigit);
			Strings.ValidateTriState(UseParensForNegativeNumbers);
			Strings.ValidateTriState(GroupDigits);
			if (Expression == null)
			{
				return "";
			}
			Type type = Expression.GetType();
			if (type == typeof(string))
			{
				Expression = Conversions.ToDouble(Expression);
			}
			else if (!Symbols.IsNumericType(type))
			{
				throw new InvalidCastException(Utils.GetResourceString("InvalidCast_FromTo", new string[]
				{
					Utils.VBFriendlyName(type),
					"numeric"
				}));
			}
			IFormattable formattable = (IFormattable)Expression;
			string formatString = Strings.GetFormatString(NumDigitsAfterDecimal, IncludeLeadingDigit, UseParensForNegativeNumbers, GroupDigits, Strings.FormatType.Percent);
			return formattable.ToString(formatString, null);
		}

		/// <summary>
		///               Returns a Char value representing the character from the specified index in the supplied string.
		///           </summary>
		/// <returns>
		///               Returns a Char value representing the character from the specified index in the supplied string.
		///           </returns>
		/// <param name="str">
		///               Required. Any valid String expression.
		///           </param>
		/// <param name="Index">
		///               Required. Integer expression. The (1-based) index of the character in <paramref name="str" /> to be returned.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x06000902 RID: 2306 RVA: 0x0004111C File Offset: 0x0004011C
		public static char GetChar(string str, int Index)
		{
			if (str == null)
			{
				throw new ArgumentException(Utils.GetResourceString("Argument_LengthGTZero1", new string[]
				{
					"String"
				}));
			}
			if (Index < 1)
			{
				throw new ArgumentException(Utils.GetResourceString("Argument_GEOne1", new string[]
				{
					"Index"
				}));
			}
			if (Index > str.Length)
			{
				throw new ArgumentException(Utils.GetResourceString("Argument_IndexLELength2", new string[]
				{
					"Index",
					"String"
				}));
			}
			return str[checked(Index - 1)];
		}

		/// <summary>
		///               Returns a string containing a specified number of characters from the left side of a string.
		///           </summary>
		/// <returns>
		///               Returns a string containing a specified number of characters from the left side of a string.
		///           </returns>
		/// <param name="str">
		///               Required. String expression from which the leftmost characters are returned.
		///           </param>
		/// <param name="Length">
		///               Required. Integer expression. Numeric expression indicating how many characters to return. If 0, a zero-length string ("") is returned. If greater than or equal to the number of characters in <paramref name="str" />, the entire string is returned.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x06000903 RID: 2307 RVA: 0x000411AC File Offset: 0x000401AC
		public static string Left(string str, int Length)
		{
			if (Length < 0)
			{
				throw new ArgumentException(Utils.GetResourceString("Argument_GEZero1", new string[]
				{
					"Length"
				}));
			}
			if (Length == 0 || str == null)
			{
				return "";
			}
			if (Length >= str.Length)
			{
				return str;
			}
			return str.Substring(0, Length);
		}

		/// <summary>
		///               Returns a string containing a copy of a specified string with no leading spaces (LTrim), no trailing spaces (RTrim), or no leading or trailing spaces (Trim).
		///           </summary>
		/// <returns>
		///               Returns a string containing a copy of a specified string with no leading spaces (LTrim), no trailing spaces (RTrim), or no leading or trailing spaces (Trim).
		///           </returns>
		/// <param name="str">
		///               Required. Any valid String expression.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x06000904 RID: 2308 RVA: 0x00041200 File Offset: 0x00040200
		public static string LTrim(string str)
		{
			if (str == null || str.Length == 0)
			{
				return "";
			}
			char c = str[0];
			if (c == ' ' || c == '\u3000')
			{
				return str.TrimStart(Utils.m_achIntlSpace);
			}
			return str;
		}

		/// <summary>
		///               Returns a string containing a specified number of characters from a string.
		///           </summary>
		/// <returns>
		///               Returns a string containing a specified number of characters from a string.
		///           </returns>
		/// <param name="str">
		///               Required. String expression from which characters are returned.
		///           </param>
		/// <param name="Start">
		///               Required. Integer expression. Starting position of the characters to return. If <paramref name="Start" /> is greater than the number of characters in <paramref name="str" />, the Mid function returns a zero-length string (""). <paramref name="Start" /> is one based.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x06000905 RID: 2309 RVA: 0x00041244 File Offset: 0x00040244
		public static string Mid(string str, int Start)
		{
			string result;
			try
			{
				if (str == null)
				{
					result = null;
				}
				else
				{
					result = Strings.Mid(str, Start, str.Length);
				}
			}
			catch (Exception ex)
			{
				throw ex;
			}
			return result;
		}

		/// <summary>
		///               Returns a string containing a specified number of characters from a string.
		///           </summary>
		/// <returns>
		///               Returns a string containing a specified number of characters from a string.
		///           </returns>
		/// <param name="str">
		///               Required. String expression from which characters are returned.
		///           </param>
		/// <param name="Start">
		///               Required. Integer expression. Starting position of the characters to return. If <paramref name="Start" /> is greater than the number of characters in <paramref name="str" />, the Mid function returns a zero-length string (""). <paramref name="Start" /> is one based.
		///           </param>
		/// <param name="Length">
		///               Optional. Integer expression. Number of characters to return. If omitted or if there are fewer than <paramref name="Length" /> characters in the text (including the character at position <paramref name="Start" />), all characters from the start position to the end of the string are returned.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x06000906 RID: 2310 RVA: 0x0004127C File Offset: 0x0004027C
		public static string Mid(string str, int Start, int Length)
		{
			if (Start <= 0)
			{
				throw new ArgumentException(Utils.GetResourceString("Argument_GTZero1", new string[]
				{
					"Start"
				}));
			}
			if (Length < 0)
			{
				throw new ArgumentException(Utils.GetResourceString("Argument_GEZero1", new string[]
				{
					"Length"
				}));
			}
			if (Length == 0 || str == null)
			{
				return "";
			}
			int length = str.Length;
			if (Start > length)
			{
				return "";
			}
			checked
			{
				if (Start + Length > length)
				{
					return str.Substring(Start - 1);
				}
				return str.Substring(Start - 1, Length);
			}
		}

		/// <summary>
		///               Returns a string containing a specified number of characters from the right side of a string.
		///           </summary>
		/// <returns>
		///               Returns a string containing a specified number of characters from the right side of a string.
		///           </returns>
		/// <param name="str">
		///               Required. String expression from which the rightmost characters are returned.
		///           </param>
		/// <param name="Length">
		///               Required. Integer. Numeric expression indicating how many characters to return. If 0, a zero-length string ("") is returned. If greater than or equal to the number of characters in <paramref name="str" />, the entire string is returned.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x06000907 RID: 2311 RVA: 0x0004130C File Offset: 0x0004030C
		public static string Right(string str, int Length)
		{
			if (Length < 0)
			{
				throw new ArgumentException(Utils.GetResourceString("Argument_GEZero1", new string[]
				{
					"Length"
				}));
			}
			if (Length == 0 || str == null)
			{
				return "";
			}
			int length = str.Length;
			if (Length >= length)
			{
				return str;
			}
			return str.Substring(checked(length - Length), Length);
		}

		/// <summary>
		///               Returns a string containing a copy of a specified string with no leading spaces (LTrim), no trailing spaces (RTrim), or no leading or trailing spaces (Trim).
		///           </summary>
		/// <returns>
		///               Returns a string containing a copy of a specified string with no leading spaces (LTrim), no trailing spaces (RTrim), or no leading or trailing spaces (Trim).
		///           </returns>
		/// <param name="str">
		///               Required. Any valid String expression.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x06000908 RID: 2312 RVA: 0x00041364 File Offset: 0x00040364
		public static string RTrim(string str)
		{
			string result;
			try
			{
				if (str == null || str.Length == 0)
				{
					result = "";
				}
				else
				{
					char c = str[checked(str.Length - 1)];
					if (c == ' ' || c == '\u3000')
					{
						result = str.TrimEnd(Utils.m_achIntlSpace);
					}
					else
					{
						result = str;
					}
				}
			}
			catch (Exception ex)
			{
				throw ex;
			}
			return result;
		}

		/// <summary>
		///               Returns a string containing a copy of a specified string with no leading spaces (LTrim), no trailing spaces (RTrim), or no leading or trailing spaces (Trim).
		///           </summary>
		/// <returns>
		///               Returns a string containing a copy of a specified string with no leading spaces (LTrim), no trailing spaces (RTrim), or no leading or trailing spaces (Trim).
		///           </returns>
		/// <param name="str">
		///               Required. Any valid String expression.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x06000909 RID: 2313 RVA: 0x000413C8 File Offset: 0x000403C8
		public static string Trim(string str)
		{
			string result;
			try
			{
				if (str == null || str.Length == 0)
				{
					result = "";
				}
				else
				{
					char c = str[0];
					if (c == ' ' || c == '\u3000')
					{
						result = str.Trim(Utils.m_achIntlSpace);
					}
					else
					{
						c = str[checked(str.Length - 1)];
						if (c == ' ' || c == '\u3000')
						{
							result = str.Trim(Utils.m_achIntlSpace);
						}
						else
						{
							result = str;
						}
					}
				}
			}
			catch (Exception ex)
			{
				throw ex;
			}
			return result;
		}

		/// <summary>
		///               Returns -1, 0, or 1, based on the result of a string comparison. 
		///           </summary>
		/// <returns>
		///               If <paramref name="String1" /> sorts ahead of <paramref name="String2" />, StrComp returns -1. If <paramref name="String1" /> is equal to <paramref name="String2" />, StrComp returns  0. If <paramref name="String1" /> sorts after <paramref name="String2" />, StrComp returns  1. 
		///           </returns>
		/// <param name="String1">
		///               Required. Any valid String expression.
		///           </param>
		/// <param name="String2">
		///               Required. Any valid String expression.
		///           </param>
		/// <param name="Compare">
		///               Optional. Specifies the type of string comparison. If <paramref name="Compare" /> is omitted, the Option Compare setting determines the type of comparison.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x0600090A RID: 2314 RVA: 0x00041450 File Offset: 0x00040450
		public static int StrComp(string String1, string String2, [OptionCompare] CompareMethod Compare = CompareMethod.Binary)
		{
			int result;
			try
			{
				if (Compare == CompareMethod.Binary)
				{
					result = Operators.CompareString(String1, String2, false);
				}
				else
				{
					if (Compare != CompareMethod.Text)
					{
						throw new ArgumentException(Utils.GetResourceString("Argument_InvalidValue1", new string[]
						{
							"Compare"
						}));
					}
					result = Operators.CompareString(String1, String2, true);
				}
			}
			catch (Exception ex)
			{
				throw ex;
			}
			return result;
		}

		// Token: 0x0600090B RID: 2315 RVA: 0x000414B0 File Offset: 0x000404B0
		internal static bool IsValidCodePage(int codepage)
		{
			bool result = false;
			try
			{
				if (Encoding.GetEncoding(codepage) != null)
				{
					result = true;
				}
			}
			catch (StackOverflowException ex)
			{
				throw ex;
			}
			catch (OutOfMemoryException ex2)
			{
				throw ex2;
			}
			catch (ThreadAbortException ex3)
			{
				throw ex3;
			}
			catch (Exception)
			{
			}
			return result;
		}

		/// <summary>
		///               Returns a string converted as specified.
		///           </summary>
		/// <returns>
		///               Returns a string converted as specified.
		///           </returns>
		/// <param name="str">
		///               Required. String expression to be converted.
		///           </param>
		/// <param name="Conversion">
		///               Required. VbStrConv Enumeration member. The enumeration value specifying the type of conversion to perform.
		///           </param>
		/// <param name="LocaleID">
		///               Optional. The LocaleID value, if different from the system LocaleID value. (The system LocaleID value is the default.)
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x0600090C RID: 2316 RVA: 0x0004150C File Offset: 0x0004050C
		public static string StrConv(string str, VbStrConv Conversion, int LocaleID = 0)
		{
			string result;
			try
			{
				CultureInfo cultureInfo;
				if (LocaleID == 0 || LocaleID == 1)
				{
					cultureInfo = Utils.GetCultureInfo();
					LocaleID = cultureInfo.LCID;
				}
				else
				{
					try
					{
						cultureInfo = new CultureInfo(LocaleID & 65535);
					}
					catch (StackOverflowException ex)
					{
						throw ex;
					}
					catch (OutOfMemoryException ex2)
					{
						throw ex2;
					}
					catch (ThreadAbortException ex3)
					{
						throw ex3;
					}
					catch (Exception)
					{
						throw new ArgumentException(Utils.GetResourceString("Argument_LCIDNotSupported1", new string[]
						{
							Conversions.ToString(LocaleID)
						}));
					}
				}
				int num = Strings.PRIMARYLANGID(LocaleID);
				if ((Conversion & ~(VbStrConv.Uppercase | VbStrConv.Lowercase | VbStrConv.Wide | VbStrConv.Narrow | VbStrConv.Katakana | VbStrConv.Hiragana | VbStrConv.SimplifiedChinese | VbStrConv.TraditionalChinese | VbStrConv.LinguisticCasing)) != VbStrConv.None)
				{
					throw new ArgumentException(Utils.GetResourceString("Argument_InvalidVbStrConv"));
				}
				int num2 = (int)(Conversion & (VbStrConv.SimplifiedChinese | VbStrConv.TraditionalChinese));
				int num3;
				if (num2 != 0)
				{
					if (num2 == 768)
					{
						throw new ArgumentException(Utils.GetResourceString("Argument_StrConvSCandTC"));
					}
					if (num2 == 256)
					{
						if (!Strings.IsValidCodePage(936) || !Strings.IsValidCodePage(950))
						{
							throw new ArgumentException(Utils.GetResourceString("Argument_SCNotSupported"));
						}
						num3 |= 33554432;
					}
					else if (num2 == 512)
					{
						if (!Strings.IsValidCodePage(936) || !Strings.IsValidCodePage(950))
						{
							throw new ArgumentException(Utils.GetResourceString("Argument_TCNotSupported"));
						}
						num3 |= 67108864;
					}
				}
				switch (Conversion & VbStrConv.ProperCase)
				{
				case VbStrConv.None:
					if ((Conversion & VbStrConv.LinguisticCasing) != VbStrConv.None)
					{
						throw new ArgumentException(Utils.GetResourceString("LinguisticRequirements"));
					}
					break;
				case VbStrConv.Uppercase:
					if (Conversion == VbStrConv.Uppercase)
					{
						return cultureInfo.TextInfo.ToUpper(str);
					}
					num3 |= 512;
					break;
				case VbStrConv.Lowercase:
					if (Conversion == VbStrConv.Lowercase)
					{
						return cultureInfo.TextInfo.ToLower(str);
					}
					num3 |= 256;
					break;
				case VbStrConv.ProperCase:
					num3 = 0;
					break;
				}
				if ((Conversion & (VbStrConv.Katakana | VbStrConv.Hiragana)) != VbStrConv.None && (num != 17 || !Strings.ValidLCID(LocaleID)))
				{
					throw new ArgumentException(Utils.GetResourceString("Argument_JPNNotSupported"));
				}
				if ((Conversion & (VbStrConv.Wide | VbStrConv.Narrow)) != VbStrConv.None)
				{
					if (num != 17 && num != 18 && num != 4)
					{
						throw new ArgumentException(Utils.GetResourceString("Argument_WideNarrowNotApplicable"));
					}
					if (!Strings.ValidLCID(LocaleID))
					{
						throw new ArgumentException(Utils.GetResourceString("Argument_LocalNotSupported"));
					}
				}
				switch (Conversion & (VbStrConv.Wide | VbStrConv.Narrow))
				{
				case VbStrConv.Wide:
					num3 |= 8388608;
					break;
				case VbStrConv.Narrow:
					num3 |= 4194304;
					break;
				case VbStrConv.Wide | VbStrConv.Narrow:
					throw new ArgumentException(Utils.GetResourceString("Argument_IllegalWideNarrow"));
				}
				VbStrConv vbStrConv = Conversion & (VbStrConv.Katakana | VbStrConv.Hiragana);
				if (vbStrConv != VbStrConv.None)
				{
					if (vbStrConv == (VbStrConv.Katakana | VbStrConv.Hiragana))
					{
						throw new ArgumentException(Utils.GetResourceString("Argument_IllegalKataHira"));
					}
					if (vbStrConv == VbStrConv.Katakana)
					{
						num3 |= 2097152;
					}
					else if (vbStrConv == VbStrConv.Hiragana)
					{
						num3 |= 1048576;
					}
				}
				if ((Conversion & VbStrConv.ProperCase) == VbStrConv.ProperCase)
				{
					result = Strings.ProperCaseString(cultureInfo, num3, str);
				}
				else if (num3 != 0)
				{
					result = Strings.vbLCMapString(cultureInfo, num3, str);
				}
				else
				{
					result = str;
				}
			}
			catch (Exception ex4)
			{
				throw ex4;
			}
			return result;
		}

		// Token: 0x0600090D RID: 2317 RVA: 0x00041854 File Offset: 0x00040854
		internal static bool ValidLCID(int LocaleID)
		{
			bool result;
			try
			{
				CultureInfo cultureInfo = new CultureInfo(LocaleID);
				result = true;
			}
			catch (StackOverflowException ex)
			{
				throw ex;
			}
			catch (OutOfMemoryException ex2)
			{
				throw ex2;
			}
			catch (ThreadAbortException ex3)
			{
				throw ex3;
			}
			catch (Exception)
			{
				result = false;
			}
			return result;
		}

		// Token: 0x0600090E RID: 2318 RVA: 0x000418B4 File Offset: 0x000408B4
		private static string ProperCaseString(CultureInfo loc, int dwMapFlags, string sSrc)
		{
			int num;
			if (sSrc == null)
			{
				num = 0;
			}
			else
			{
				num = sSrc.Length;
			}
			if (num == 0)
			{
				return "";
			}
			StringBuilder stringBuilder = new StringBuilder(Strings.vbLCMapString(loc, dwMapFlags | 256, sSrc));
			return loc.TextInfo.ToTitleCase(stringBuilder.ToString());
		}

		// Token: 0x0600090F RID: 2319 RVA: 0x00041900 File Offset: 0x00040900
		internal static string vbLCMapString(CultureInfo loc, int dwMapFlags, string sSrc)
		{
			int num;
			if (sSrc == null)
			{
				num = 0;
			}
			else
			{
				num = sSrc.Length;
			}
			if (num == 0)
			{
				return "";
			}
			int lcid = loc.LCID;
			Encoding encoding = Encoding.GetEncoding(loc.TextInfo.ANSICodePage);
			int num2;
			string result;
			if (!encoding.IsSingleByte)
			{
				string s = sSrc;
				byte[] bytes = encoding.GetBytes(s);
				num2 = UnsafeNativeMethods.LCMapStringA(lcid, dwMapFlags, bytes, bytes.Length, null, 0);
				byte[] array = new byte[checked(num2 - 1 + 1)];
				num2 = UnsafeNativeMethods.LCMapStringA(lcid, dwMapFlags, bytes, bytes.Length, array, num2);
				result = encoding.GetString(array);
				return result;
			}
			result = new string(' ', num);
			num2 = UnsafeNativeMethods.LCMapString(lcid, dwMapFlags, ref sSrc, num, ref result, num);
			return result;
		}

		// Token: 0x06000910 RID: 2320 RVA: 0x000419A8 File Offset: 0x000409A8
		private static void ValidateTriState(TriState Param)
		{
			if (Param != TriState.True && Param != TriState.False && Param != TriState.UseDefault)
			{
				throw ExceptionUtils.VbMakeException(5);
			}
		}

		// Token: 0x06000911 RID: 2321 RVA: 0x000419C0 File Offset: 0x000409C0
		private static bool IsArrayEmpty(Array array)
		{
			return array == null || array.Length == 0;
		}

		// Token: 0x04000694 RID: 1684
		private static readonly string[] CurrencyPositiveFormatStrings = new string[]
		{
			"'$'n",
			"n'$'",
			"'$' n",
			"n '$'"
		};

		// Token: 0x04000695 RID: 1685
		private static readonly string[] CurrencyNegativeFormatStrings = new string[]
		{
			"('$'n)",
			"-'$'n",
			"'$'-n",
			"'$'n-",
			"(n'$')",
			"-n'$'",
			"n-'$'",
			"n'$'-",
			"-n '$'",
			"-'$' n",
			"n '$'-",
			"'$' n-",
			"'$'- n",
			"n- '$'",
			"('$' n)",
			"(n '$')"
		};

		// Token: 0x04000696 RID: 1686
		private static readonly string[] NumberNegativeFormatStrings = new string[]
		{
			"(n)",
			"-n",
			"- n",
			"n-",
			"n -"
		};

		// Token: 0x04000697 RID: 1687
		private const int CODEPAGE_SIMPLIFIED_CHINESE = 936;

		// Token: 0x04000698 RID: 1688
		private const int CODEPAGE_TRADITIONAL_CHINESE = 950;

		// Token: 0x04000699 RID: 1689
		private const CompareOptions STANDARD_COMPARE_FLAGS = CompareOptions.IgnoreCase | CompareOptions.IgnoreKanaType | CompareOptions.IgnoreWidth;

		// Token: 0x0400069A RID: 1690
		private const int InvariantCultureID = 127;

		// Token: 0x0400069B RID: 1691
		private const string NAMEDFORMAT_FIXED = "fixed";

		// Token: 0x0400069C RID: 1692
		private const string NAMEDFORMAT_YES_NO = "yes/no";

		// Token: 0x0400069D RID: 1693
		private const string NAMEDFORMAT_ON_OFF = "on/off";

		// Token: 0x0400069E RID: 1694
		private const string NAMEDFORMAT_PERCENT = "percent";

		// Token: 0x0400069F RID: 1695
		private const string NAMEDFORMAT_STANDARD = "standard";

		// Token: 0x040006A0 RID: 1696
		private const string NAMEDFORMAT_CURRENCY = "currency";

		// Token: 0x040006A1 RID: 1697
		private const string NAMEDFORMAT_LONG_TIME = "long time";

		// Token: 0x040006A2 RID: 1698
		private const string NAMEDFORMAT_LONG_DATE = "long date";

		// Token: 0x040006A3 RID: 1699
		private const string NAMEDFORMAT_SCIENTIFIC = "scientific";

		// Token: 0x040006A4 RID: 1700
		private const string NAMEDFORMAT_TRUE_FALSE = "true/false";

		// Token: 0x040006A5 RID: 1701
		private const string NAMEDFORMAT_SHORT_TIME = "short time";

		// Token: 0x040006A6 RID: 1702
		private const string NAMEDFORMAT_SHORT_DATE = "short date";

		// Token: 0x040006A7 RID: 1703
		private const string NAMEDFORMAT_MEDIUM_DATE = "medium date";

		// Token: 0x040006A8 RID: 1704
		private const string NAMEDFORMAT_MEDIUM_TIME = "medium time";

		// Token: 0x040006A9 RID: 1705
		private const string NAMEDFORMAT_GENERAL_DATE = "general date";

		// Token: 0x040006AA RID: 1706
		private const string NAMEDFORMAT_GENERAL_NUMBER = "general number";

		// Token: 0x040006AB RID: 1707
		internal static readonly CompareInfo m_InvariantCompareInfo = CultureInfo.InvariantCulture.CompareInfo;

		// Token: 0x040006AC RID: 1708
		private static object m_SyncObject = new object();

		// Token: 0x040006AD RID: 1709
		private static CultureInfo m_LastUsedYesNoCulture;

		// Token: 0x040006AE RID: 1710
		private static string m_CachedYesNoFormatStyle;

		// Token: 0x040006AF RID: 1711
		private static CultureInfo m_LastUsedOnOffCulture;

		// Token: 0x040006B0 RID: 1712
		private static string m_CachedOnOffFormatStyle;

		// Token: 0x040006B1 RID: 1713
		private static CultureInfo m_LastUsedTrueFalseCulture;

		// Token: 0x040006B2 RID: 1714
		private static string m_CachedTrueFalseFormatStyle;

		// Token: 0x020000E7 RID: 231
		private enum NamedFormats
		{
			// Token: 0x040006B4 RID: 1716
			UNKNOWN,
			// Token: 0x040006B5 RID: 1717
			GENERAL_NUMBER,
			// Token: 0x040006B6 RID: 1718
			LONG_TIME,
			// Token: 0x040006B7 RID: 1719
			MEDIUM_TIME,
			// Token: 0x040006B8 RID: 1720
			SHORT_TIME,
			// Token: 0x040006B9 RID: 1721
			GENERAL_DATE,
			// Token: 0x040006BA RID: 1722
			LONG_DATE,
			// Token: 0x040006BB RID: 1723
			MEDIUM_DATE,
			// Token: 0x040006BC RID: 1724
			SHORT_DATE,
			// Token: 0x040006BD RID: 1725
			FIXED,
			// Token: 0x040006BE RID: 1726
			STANDARD,
			// Token: 0x040006BF RID: 1727
			PERCENT,
			// Token: 0x040006C0 RID: 1728
			SCIENTIFIC,
			// Token: 0x040006C1 RID: 1729
			CURRENCY,
			// Token: 0x040006C2 RID: 1730
			TRUE_FALSE,
			// Token: 0x040006C3 RID: 1731
			YES_NO,
			// Token: 0x040006C4 RID: 1732
			ON_OFF
		}

		// Token: 0x020000E8 RID: 232
		internal enum FormatType
		{
			// Token: 0x040006C6 RID: 1734
			Number,
			// Token: 0x040006C7 RID: 1735
			Percent,
			// Token: 0x040006C8 RID: 1736
			Currency
		}
	}
}
