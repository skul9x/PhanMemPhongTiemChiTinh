using System;
using System.ComponentModel;
using System.Globalization;
using System.Text;
using System.Threading;

namespace Microsoft.VisualBasic.CompilerServices
{
	/// <summary>
	///               This class has been deprecated as of Visual Basic 2005. 
	///           </summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x020000AA RID: 170
	[EditorBrowsable(EditorBrowsableState.Never)]
	public sealed class StringType
	{
		// Token: 0x0600059A RID: 1434 RVA: 0x0002E378 File Offset: 0x0002D378
		private StringType()
		{
		}

		/// <summary>
		///               Returns a String value that corresponds to the specified Boolean. 
		///           </summary>
		/// <returns>
		///               The String value corresponding to <paramref name="Value" />.
		///           </returns>
		/// <param name="Value">
		///               Required. Boolean to convert to a String value.
		///           </param>
		// Token: 0x0600059B RID: 1435 RVA: 0x0002E380 File Offset: 0x0002D380
		public static string FromBoolean(bool Value)
		{
			if (Value)
			{
				return bool.TrueString;
			}
			return bool.FalseString;
		}

		/// <summary>
		///               Returns a String value that corresponds to the specified Byte. 
		///           </summary>
		/// <returns>
		///               The String value corresponding to <paramref name="Value" />.
		///           </returns>
		/// <param name="Value">
		///               Required. Byte to convert to a String value.
		///           </param>
		// Token: 0x0600059C RID: 1436 RVA: 0x0002E39C File Offset: 0x0002D39C
		public static string FromByte(byte Value)
		{
			return Value.ToString(null, null);
		}

		/// <summary>
		///               Returns a String value that corresponds to the specified Char. 
		///           </summary>
		/// <returns>
		///               The String value corresponding to <paramref name="Value" />.
		///           </returns>
		/// <param name="Value">
		///               Required. Char to convert to a String value.
		///           </param>
		// Token: 0x0600059D RID: 1437 RVA: 0x0002E3B4 File Offset: 0x0002D3B4
		public static string FromChar(char Value)
		{
			return Value.ToString();
		}

		/// <summary>
		///               Returns a String value that corresponds to a specified Int16 (16-bit integer).
		///           </summary>
		/// <returns>
		///               The String value corresponding to <paramref name="Value" />.
		///           </returns>
		/// <param name="Value">
		///               Required. Int616 to convert to a String value.
		///           </param>
		// Token: 0x0600059E RID: 1438 RVA: 0x0002E3C8 File Offset: 0x0002D3C8
		public static string FromShort(short Value)
		{
			return Value.ToString(null, null);
		}

		/// <summary>
		///               Returns a String value that corresponds to a specified Integer. 
		///           </summary>
		/// <returns>
		///               The String value corresponding to <paramref name="Value" />.
		///           </returns>
		/// <param name="Value">
		///               Required. Integer to convert to a String value.
		///           </param>
		// Token: 0x0600059F RID: 1439 RVA: 0x0002E3E0 File Offset: 0x0002D3E0
		public static string FromInteger(int Value)
		{
			return Value.ToString(null, null);
		}

		/// <summary>
		///               Returns a String value that corresponds to a specified Int64 (64-bit integer).
		///           </summary>
		/// <returns>
		///               The String value corresponding to <paramref name="Value" />.
		///           </returns>
		/// <param name="Value">
		///               Required. Int64 to convert to a String value.
		///           </param>
		// Token: 0x060005A0 RID: 1440 RVA: 0x0002E3F8 File Offset: 0x0002D3F8
		public static string FromLong(long Value)
		{
			return Value.ToString(null, null);
		}

		/// <summary>
		///               Returns a String value that corresponds to a specified Single. 
		///           </summary>
		/// <returns>
		///               The String value corresponding to <paramref name="Value" />.
		///           </returns>
		/// <param name="Value">
		///               Required. Single to convert to a String value.
		///           </param>
		// Token: 0x060005A1 RID: 1441 RVA: 0x0002E410 File Offset: 0x0002D410
		public static string FromSingle(float Value)
		{
			return StringType.FromSingle(Value, null);
		}

		/// <summary>
		///               Returns a String value that corresponds to a specified Double. 
		///           </summary>
		/// <returns>
		///               The String value corresponding to <paramref name="Value" />.
		///           </returns>
		/// <param name="Value">
		///               Required. Double to convert to a String value.
		///           </param>
		// Token: 0x060005A2 RID: 1442 RVA: 0x0002E424 File Offset: 0x0002D424
		public static string FromDouble(double Value)
		{
			return StringType.FromDouble(Value, null);
		}

		/// <summary>
		///               Returns a String value that corresponds to a specified Single and number format information. 
		///           </summary>
		/// <returns>
		///               The String value corresponding to <paramref name="Value" />.
		///           </returns>
		/// <param name="Value">
		///               Required. Sinble to convert to a String value.
		///           </param>
		/// <param name="NumberFormat">
		///               A <see cref="T:System.Globalization.NumberFormatInfo" /> object that defines how numeric values are formatted and displayed, depending on the culture.
		///           </param>
		// Token: 0x060005A3 RID: 1443 RVA: 0x0002E438 File Offset: 0x0002D438
		public static string FromSingle(float Value, NumberFormatInfo NumberFormat)
		{
			return Value.ToString(null, NumberFormat);
		}

		/// <summary>
		///               Returns a String value that corresponds to a specified Double and number format information. 
		///           </summary>
		/// <returns>
		///               The String value corresponding to <paramref name="Value" />.
		///           </returns>
		/// <param name="Value">
		///               Required. Double to convert to a String value.
		///           </param>
		/// <param name="NumberFormat">
		///               A <see cref="T:System.Globalization.NumberFormatInfo" /> object that defines how numeric values are formatted and displayed, depending on the culture.
		///           </param>
		// Token: 0x060005A4 RID: 1444 RVA: 0x0002E450 File Offset: 0x0002D450
		public static string FromDouble(double Value, NumberFormatInfo NumberFormat)
		{
			return Value.ToString("G", NumberFormat);
		}

		/// <summary>
		///               Returns a String value that corresponds to the specified date. 
		///           </summary>
		/// <returns>
		///               The String value corresponding to <paramref name="Value" />.
		///           </returns>
		/// <param name="Value">
		///               Required. Date to convert to a String value.
		///           </param>
		// Token: 0x060005A5 RID: 1445 RVA: 0x0002E46C File Offset: 0x0002D46C
		public static string FromDate(DateTime Value)
		{
			long ticks = Value.TimeOfDay.Ticks;
			if (ticks == Value.Ticks || (Value.Year == 1899 && Value.Month == 12 && Value.Day == 30))
			{
				return Value.ToString("T", null);
			}
			if (ticks == 0L)
			{
				return Value.ToString("d", null);
			}
			return Value.ToString("G", null);
		}

		/// <summary>
		///               Returns a String value that corresponds to the specified Decimal. 
		///           </summary>
		/// <returns>
		///               The String value corresponding to <paramref name="Value" />.
		///           </returns>
		/// <param name="Value">
		///               Required. Decimal to convert to a String value.
		///           </param>
		// Token: 0x060005A6 RID: 1446 RVA: 0x0002E4E8 File Offset: 0x0002D4E8
		public static string FromDecimal(decimal Value)
		{
			return StringType.FromDecimal(Value, null);
		}

		/// <summary>
		///               Returns a String value that corresponds to a specified Decimal and number format information. 
		///           </summary>
		/// <returns>
		///               The String value corresponding to <paramref name="Value" />.
		///           </returns>
		/// <param name="Value">
		///               Required. Decimal to convert to a String value.
		///           </param>
		/// <param name="NumberFormat">
		///               A <see cref="T:System.Globalization.NumberFormatInfo" /> object that defines how numeric values are formatted and displayed, depending on the culture.
		///           </param>
		// Token: 0x060005A7 RID: 1447 RVA: 0x0002E4FC File Offset: 0x0002D4FC
		public static string FromDecimal(decimal Value, NumberFormatInfo NumberFormat)
		{
			return Value.ToString("G", NumberFormat);
		}

		/// <summary>
		///               Returns a String value that corresponds to the specified object. 
		///           </summary>
		/// <returns>
		///               The String value corresponding to <paramref name="Value" />.
		///           </returns>
		/// <param name="Value">
		///               Required. Object to convert to a String value.
		///           </param>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x060005A8 RID: 1448 RVA: 0x0002E518 File Offset: 0x0002D518
		public static string FromObject(object Value)
		{
			if (Value == null)
			{
				return null;
			}
			string text = Value as string;
			if (text != null)
			{
				return text;
			}
			IConvertible convertible = Value as IConvertible;
			if (convertible != null)
			{
				switch (convertible.GetTypeCode())
				{
				case TypeCode.Boolean:
					return StringType.FromBoolean(convertible.ToBoolean(null));
				case TypeCode.Char:
					return StringType.FromChar(convertible.ToChar(null));
				case TypeCode.Byte:
					return StringType.FromByte(convertible.ToByte(null));
				case TypeCode.Int16:
					return StringType.FromShort(convertible.ToInt16(null));
				case TypeCode.Int32:
					return StringType.FromInteger(convertible.ToInt32(null));
				case TypeCode.Int64:
					return StringType.FromLong(convertible.ToInt64(null));
				case TypeCode.Single:
					return StringType.FromSingle(convertible.ToSingle(null));
				case TypeCode.Double:
					return StringType.FromDouble(convertible.ToDouble(null));
				case TypeCode.Decimal:
					return StringType.FromDecimal(convertible.ToDecimal(null));
				case TypeCode.DateTime:
					return StringType.FromDate(convertible.ToDateTime(null));
				case TypeCode.String:
					return convertible.ToString(null);
				}
			}
			else
			{
				char[] array = Value as char[];
				if (array != null && array.Rank == 1)
				{
					return new string(CharArrayType.FromObject(Value));
				}
			}
			throw new InvalidCastException(Utils.GetResourceString("InvalidCast_FromTo", new string[]
			{
				Utils.VBFriendlyName(Value),
				"String"
			}));
		}

		/// <summary>
		///               Compares two strings.
		///           </summary>
		/// <returns>
		///               Value 
		///
		///               Condition 
		///
		///               zero 
		///
		///               The two strings are equal. 
		///
		///               less than zero 
		///           <paramref name="sLeft" /> is less than <paramref name="sRight" />. 
		///
		///               greater than zero 
		///           <paramref name="sLeft" /> is greater than <paramref name="sRight" />. 
		///           </returns>
		/// <param name="sLeft">
		///               Required. String to compare with <paramref name="sRight" />.
		///           </param>
		/// <param name="sRight">
		///               Required. String to compare with <paramref name="sLeft" />.
		///           </param>
		/// <param name="TextCompare">
		///               Required. True to perform a case-insensitive comparison; otherwise False.
		///           </param>
		// Token: 0x060005A9 RID: 1449 RVA: 0x0002E674 File Offset: 0x0002D674
		public static int StrCmp(string sLeft, string sRight, bool TextCompare)
		{
			if (sLeft == sRight)
			{
				return 0;
			}
			if (sLeft == null)
			{
				if (sRight.Length == 0)
				{
					return 0;
				}
				return -1;
			}
			else if (sRight == null)
			{
				if (sLeft.Length == 0)
				{
					return 0;
				}
				return 1;
			}
			else
			{
				if (TextCompare)
				{
					return Utils.GetCultureInfo().CompareInfo.Compare(sLeft, sRight, CompareOptions.IgnoreCase | CompareOptions.IgnoreKanaType | CompareOptions.IgnoreWidth);
				}
				return string.CompareOrdinal(sLeft, sRight);
			}
		}

		/// <summary>
		///               Compares the parameters <paramref name="Source" /> and <paramref name="Pattern" /> and returns the same results as the Like operator.
		///           </summary>
		/// <returns>
		///               A Boolean value indicating whether or not the string satisfies the pattern. If the value in string satisfies the pattern contained in pattern, result is True. If the string does not satisfy the pattern, result is False. If both string and pattern are empty strings, the result is True.
		///           </returns>
		/// <param name="Source">
		///               Required. Any String expression.
		///           </param>
		/// <param name="Pattern">
		///               Any String expression conforming to the pattern-matching conventions described in Like Operator (Visual Basic).
		///           </param>
		/// <param name="CompareOption">
		///               Specifies how to compare strings to patterns, according to the CompareMethod Enumeration. Can be vbBinaryCompare for binary comparison or vbTextCompare for comparison based on a case-insensitive text sort order determined by your system's LocaleID value.
		///           </param>
		// Token: 0x060005AA RID: 1450 RVA: 0x0002E6C8 File Offset: 0x0002D6C8
		public static bool StrLike(string Source, string Pattern, CompareMethod CompareOption)
		{
			if (CompareOption == CompareMethod.Binary)
			{
				return StringType.StrLikeBinary(Source, Pattern);
			}
			return StringType.StrLikeText(Source, Pattern);
		}

		/// <summary>
		///               Compares the parameters <paramref name="Source" /> and <paramref name="Pattern" /> and returns the same results as the Like operator, using binary comparison.
		///           </summary>
		/// <returns>
		///               A Boolean value indicating whether or not the string satisfies the pattern. If the value in string satisfies the pattern contained in pattern, result is True. If the string does not satisfy the pattern, result is False. If both string and pattern are empty strings, the result is True.
		///           </returns>
		/// <param name="Source">
		///               Required. Any String expression.
		///           </param>
		/// <param name="Pattern">
		///               Required. Any String expression conforming to the pattern-matching conventions described in Like Operator (Visual Basic).
		///           </param>
		// Token: 0x060005AB RID: 1451 RVA: 0x0002E6E8 File Offset: 0x0002D6E8
		public static bool StrLikeBinary(string Source, string Pattern)
		{
			bool flag = false;
			int num;
			if (Pattern == null)
			{
				num = 0;
			}
			else
			{
				num = Pattern.Length;
			}
			int num2;
			if (Source == null)
			{
				num2 = 0;
			}
			else
			{
				num2 = Source.Length;
			}
			int num3;
			char c;
			if (num3 < num2)
			{
				c = Source[num3];
			}
			checked
			{
				int i;
				bool flag2;
				while (i < num)
				{
					char c2 = Pattern[i];
					bool flag3;
					bool flag4;
					bool flag5;
					if (c2 == '*' && !flag2)
					{
						int num4 = StringType.AsteriskSkip(Pattern.Substring(i + 1), Source.Substring(num3), num2 - num3, CompareMethod.Binary, Strings.m_InvariantCompareInfo);
						if (num4 < 0)
						{
							return false;
						}
						if (num4 > 0)
						{
							num3 += num4;
							if (num3 < num2)
							{
								c = Source[num3];
							}
						}
					}
					else if (c2 == '?' && !flag2)
					{
						num3++;
						if (num3 < num2)
						{
							c = Source[num3];
						}
					}
					else if (c2 == '#' && !flag2)
					{
						if (!char.IsDigit(c))
						{
							break;
						}
						num3++;
						if (num3 < num2)
						{
							c = Source[num3];
						}
					}
					else if (c2 == '-' && flag2 && flag3 && !flag && !flag4 && (i + 1 >= num || Pattern[i + 1] != ']'))
					{
						flag4 = true;
					}
					else if (c2 == '!' && flag2 && !flag5)
					{
						flag5 = true;
						bool flag6 = true;
					}
					else if (c2 == '[' && !flag2)
					{
						flag2 = true;
						char c3 = '\0';
						flag3 = false;
					}
					else if (c2 == ']' && flag2)
					{
						flag2 = false;
						bool flag6;
						if (flag3)
						{
							if (!flag6)
							{
								break;
							}
							num3++;
							if (num3 < num2)
							{
								c = Source[num3];
							}
						}
						else if (flag4)
						{
							if (!flag6)
							{
								break;
							}
						}
						else if (flag5)
						{
							if ('!' != c)
							{
								break;
							}
							num3++;
							if (num3 < num2)
							{
								c = Source[num3];
							}
						}
						flag6 = false;
						flag3 = false;
						flag5 = false;
						flag4 = false;
					}
					else
					{
						flag3 = true;
						flag = false;
						if (flag2)
						{
							if (flag4)
							{
								flag4 = false;
								flag = true;
								char c4 = c2;
								char c3;
								if (c3 > c4)
								{
									throw ExceptionUtils.VbMakeException(93);
								}
								bool flag6;
								if (!flag5 || !flag6)
								{
									if (flag5 || flag6)
									{
										goto IL_255;
									}
								}
								flag6 = (c > c3 && c <= c4);
								if (flag5)
								{
									flag6 = !flag6;
								}
							}
							else
							{
								char c3 = c2;
								bool flag6 = StringType.StrLikeCompareBinary(flag5, flag6, c2, c);
							}
						}
						else
						{
							if (c2 != c && !flag5)
							{
								break;
							}
							flag5 = false;
							num3++;
							if (num3 < num2)
							{
								c = Source[num3];
							}
							else if (num3 > num2)
							{
								return false;
							}
						}
					}
					IL_255:
					i++;
				}
				if (!flag2)
				{
					return i == num && num3 == num2;
				}
				if (num2 == 0)
				{
					return false;
				}
				throw new ArgumentException(Utils.GetResourceString("Argument_InvalidValue1", new string[]
				{
					"Pattern"
				}));
			}
		}

		/// <summary>
		///               Compares the parameters <paramref name="Source" /> and <paramref name="Pattern" /> and returns the same results as the Like operator, using text comparison.
		///           </summary>
		/// <returns>
		///               A Boolean value indicating whether or not the string satisfies the pattern. If the value in string satisfies the pattern contained in pattern, result is True. If the string does not satisfy the pattern, result is False. If both string and pattern are empty strings, the result is True.
		///           </returns>
		/// <param name="Source">
		///               Required. Any String expression.
		///           </param>
		/// <param name="Pattern">
		///               Required. Any String expression conforming to the pattern-matching conventions described in Like Operator (Visual Basic).
		///           </param>
		// Token: 0x060005AC RID: 1452 RVA: 0x0002E998 File Offset: 0x0002D998
		public static bool StrLikeText(string Source, string Pattern)
		{
			bool flag = false;
			int num;
			if (Pattern == null)
			{
				num = 0;
			}
			else
			{
				num = Pattern.Length;
			}
			int num2;
			if (Source == null)
			{
				num2 = 0;
			}
			else
			{
				num2 = Source.Length;
			}
			int num3;
			char c;
			if (num3 < num2)
			{
				c = Source[num3];
			}
			CompareInfo compareInfo = Utils.GetCultureInfo().CompareInfo;
			CompareOptions compareOptions = CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace | CompareOptions.IgnoreKanaType | CompareOptions.IgnoreWidth;
			checked
			{
				int i;
				bool flag2;
				while (i < num)
				{
					char c2 = Pattern[i];
					bool flag3;
					bool flag4;
					bool flag5;
					if (c2 == '*' && !flag2)
					{
						int num4 = StringType.AsteriskSkip(Pattern.Substring(i + 1), Source.Substring(num3), num2 - num3, CompareMethod.Text, compareInfo);
						if (num4 < 0)
						{
							return false;
						}
						if (num4 > 0)
						{
							num3 += num4;
							if (num3 < num2)
							{
								c = Source[num3];
							}
						}
					}
					else if (c2 == '?' && !flag2)
					{
						num3++;
						if (num3 < num2)
						{
							c = Source[num3];
						}
					}
					else if (c2 == '#' && !flag2)
					{
						if (!char.IsDigit(c))
						{
							break;
						}
						num3++;
						if (num3 < num2)
						{
							c = Source[num3];
						}
					}
					else if (c2 == '-' && flag2 && flag3 && !flag && !flag4 && (i + 1 >= num || Pattern[i + 1] != ']'))
					{
						flag4 = true;
					}
					else if (c2 == '!' && flag2 && !flag5)
					{
						flag5 = true;
						bool flag6 = true;
					}
					else if (c2 == '[' && !flag2)
					{
						flag2 = true;
						char c3 = '\0';
						flag3 = false;
					}
					else if (c2 == ']' && flag2)
					{
						flag2 = false;
						bool flag6;
						if (flag3)
						{
							if (!flag6)
							{
								break;
							}
							num3++;
							if (num3 < num2)
							{
								c = Source[num3];
							}
						}
						else if (flag4)
						{
							if (!flag6)
							{
								break;
							}
						}
						else if (flag5)
						{
							if (compareInfo.Compare("!", Conversions.ToString(c)) != 0)
							{
								break;
							}
							num3++;
							if (num3 < num2)
							{
								c = Source[num3];
							}
						}
						flag6 = false;
						flag3 = false;
						flag5 = false;
						flag4 = false;
					}
					else
					{
						flag3 = true;
						flag = false;
						if (flag2)
						{
							if (flag4)
							{
								flag4 = false;
								flag = true;
								char c4 = c2;
								char c3;
								if (c3 > c4)
								{
									throw ExceptionUtils.VbMakeException(93);
								}
								bool flag6;
								if (!flag5 || !flag6)
								{
									if (flag5 || flag6)
									{
										goto IL_39F;
									}
								}
								if (compareOptions == CompareOptions.Ordinal)
								{
									flag6 = (c > c3 && c <= c4);
								}
								else
								{
									flag6 = (compareInfo.Compare(Conversions.ToString(c3), Conversions.ToString(c), compareOptions) < 0 && compareInfo.Compare(Conversions.ToString(c4), Conversions.ToString(c), compareOptions) >= 0);
								}
								if (flag5)
								{
									flag6 = !flag6;
								}
							}
							else
							{
								char c3 = c2;
								bool flag6 = StringType.StrLikeCompare(compareInfo, flag5, flag6, c2, c, compareOptions);
							}
						}
						else
						{
							if (compareOptions == CompareOptions.Ordinal)
							{
								if (c2 != c && !flag5)
								{
									break;
								}
							}
							else
							{
								string text = Conversions.ToString(c2);
								string text2 = Conversions.ToString(c);
								while (i + 1 < num)
								{
									if (UnicodeCategory.ModifierSymbol != char.GetUnicodeCategory(Pattern[i + 1]) && UnicodeCategory.NonSpacingMark != char.GetUnicodeCategory(Pattern[i + 1]))
									{
										break;
									}
									text += Conversions.ToString(Pattern[i + 1]);
									i++;
								}
								while (num3 + 1 < num2 && (UnicodeCategory.ModifierSymbol == char.GetUnicodeCategory(Source[num3 + 1]) || UnicodeCategory.NonSpacingMark == char.GetUnicodeCategory(Source[num3 + 1])))
								{
									text2 += Conversions.ToString(Source[num3 + 1]);
									num3++;
								}
								if (compareInfo.Compare(text, text2, CompareOptions.IgnoreCase | CompareOptions.IgnoreKanaType | CompareOptions.IgnoreWidth) != 0 && !flag5)
								{
									break;
								}
							}
							flag5 = false;
							num3++;
							if (num3 < num2)
							{
								c = Source[num3];
							}
							else if (num3 > num2)
							{
								return false;
							}
						}
					}
					IL_39F:
					i++;
				}
				if (!flag2)
				{
					return i == num && num3 == num2;
				}
				if (num2 == 0)
				{
					return false;
				}
				throw new ArgumentException(Utils.GetResourceString("Argument_InvalidValue1", new string[]
				{
					"Pattern"
				}));
			}
		}

		// Token: 0x060005AD RID: 1453 RVA: 0x0002ED90 File Offset: 0x0002DD90
		private static bool StrLikeCompareBinary(bool SeenNot, bool Match, char p, char s)
		{
			if (SeenNot && Match)
			{
				return p != s;
			}
			if (!SeenNot && !Match)
			{
				return p == s;
			}
			return Match;
		}

		// Token: 0x060005AE RID: 1454 RVA: 0x0002EDB8 File Offset: 0x0002DDB8
		private static bool StrLikeCompare(CompareInfo ci, bool SeenNot, bool Match, char p, char s, CompareOptions Options)
		{
			if (SeenNot && Match)
			{
				if (Options == CompareOptions.Ordinal)
				{
					return p != s;
				}
				return ci.Compare(Conversions.ToString(p), Conversions.ToString(s), Options) != 0;
			}
			else
			{
				if (SeenNot || Match)
				{
					return Match;
				}
				if (Options == CompareOptions.Ordinal)
				{
					return p == s;
				}
				return ci.Compare(Conversions.ToString(p), Conversions.ToString(s), Options) == 0;
			}
		}

		// Token: 0x060005AF RID: 1455 RVA: 0x0002EE28 File Offset: 0x0002DE28
		private static int AsteriskSkip(string Pattern, string Source, int SourceEndIndex, CompareMethod CompareOption, CompareInfo ci)
		{
			int num = Strings.Len(Pattern);
			checked
			{
				int i;
				int num2;
				while (i < num)
				{
					char c = Pattern[i];
					char c2 = c;
					bool flag3;
					if (c2 == '*')
					{
						if (num2 > 0)
						{
							bool flag;
							if (flag)
							{
								num2 = StringType.MultipleAsteriskSkip(Pattern, Source, num2, CompareOption);
								return SourceEndIndex - num2;
							}
							string value = Pattern.Substring(0, i);
							CompareOptions options;
							if (CompareOption == CompareMethod.Binary)
							{
								options = CompareOptions.Ordinal;
							}
							else
							{
								options = (CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace | CompareOptions.IgnoreKanaType | CompareOptions.IgnoreWidth);
							}
							num2 = ci.LastIndexOf(Source, value, options);
							return num2;
						}
					}
					else if (c2 == '-')
					{
						if (Pattern[i + 1] == ']')
						{
							bool flag2 = true;
						}
					}
					else if (c2 == '!')
					{
						if (Pattern[i + 1] == ']')
						{
							bool flag2 = true;
						}
						else
						{
							bool flag = true;
						}
					}
					else if (c2 == '[')
					{
						if (flag3)
						{
							bool flag2 = true;
						}
						else
						{
							flag3 = true;
						}
					}
					else if (c2 == ']')
					{
						bool flag2;
						if (flag2 || !flag3)
						{
							num2++;
							bool flag = true;
						}
						flag2 = false;
						flag3 = false;
					}
					else if (c2 == '?' || c2 == '#')
					{
						if (flag3)
						{
							bool flag2 = true;
						}
						else
						{
							num2++;
							bool flag = true;
						}
					}
					else if (flag3)
					{
						bool flag2 = true;
					}
					else
					{
						num2++;
					}
					i++;
				}
				return SourceEndIndex - num2;
			}
		}

		// Token: 0x060005B0 RID: 1456 RVA: 0x0002EF38 File Offset: 0x0002DF38
		private static int MultipleAsteriskSkip(string Pattern, string Source, int Count, CompareMethod CompareOption)
		{
			int num = Strings.Len(Source);
			checked
			{
				while (Count < num)
				{
					string source = Source.Substring(num - Count);
					bool flag;
					try
					{
						flag = StringType.StrLike(source, Pattern, CompareOption);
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
						flag = false;
					}
					if (flag)
					{
						break;
					}
					Count++;
				}
				return Count;
			}
		}

		/// <summary>
		///               Overwrites the <paramref name="sDest" /> parameter with the contents of the <paramref name="sInsert" /> parameter.
		///           </summary>
		/// <param name="sDest">
		///               Required. String variable to modify.
		///           </param>
		/// <param name="StartPosition">
		///               Required. Location in the <paramref name="sDest" /> parameter to begin overwriting from. The index is 1-based.
		///           </param>
		/// <param name="MaxInsertLength">
		///               Required. Maximum number of characters from the <paramref name="sInsert" /> parameter to use, starting from the first character.
		///           </param>
		/// <param name="sInsert">
		///               Required. String value to overwrite the <paramref name="sDest" /> parameter with.
		///           </param>
		// Token: 0x060005B1 RID: 1457 RVA: 0x0002EFBC File Offset: 0x0002DFBC
		public static void MidStmtStr(ref string sDest, int StartPosition, int MaxInsertLength, string sInsert)
		{
			int length;
			if (sDest != null)
			{
				length = sDest.Length;
			}
			int num;
			if (sInsert != null)
			{
				num = sInsert.Length;
			}
			checked
			{
				StartPosition--;
				if (StartPosition < 0 || StartPosition >= length)
				{
					throw new ArgumentException(Utils.GetResourceString("Argument_InvalidValue1", new string[]
					{
						"Start"
					}));
				}
				if (MaxInsertLength < 0)
				{
					throw new ArgumentException(Utils.GetResourceString("Argument_InvalidValue1", new string[]
					{
						"Length"
					}));
				}
				if (num > MaxInsertLength)
				{
					num = MaxInsertLength;
				}
				if (num > length - StartPosition)
				{
					num = length - StartPosition;
				}
				if (num == 0)
				{
					return;
				}
				StringBuilder stringBuilder = new StringBuilder(length);
				if (StartPosition > 0)
				{
					stringBuilder.Append(sDest, 0, StartPosition);
				}
				stringBuilder.Append(sInsert, 0, num);
				int num2 = length - (StartPosition + num);
				if (num2 > 0)
				{
					stringBuilder.Append(sDest, StartPosition + num, num2);
				}
				sDest = stringBuilder.ToString();
			}
		}

		// Token: 0x0400044A RID: 1098
		private const string GENERAL_FORMAT = "G";
	}
}
