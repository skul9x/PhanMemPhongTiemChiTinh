using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Text;

namespace Microsoft.VisualBasic.CompilerServices
{
	/// <summary>
	///               This class provides helpers that the Visual Basic compiler uses to do the work for the Like Operator (Visual Basic). It is not meant to be called directly from your code.
	///           </summary>
	// Token: 0x02000080 RID: 128
	[EditorBrowsable(EditorBrowsableState.Never)]
	public sealed class LikeOperator
	{
		// Token: 0x060003F3 RID: 1011 RVA: 0x000192C4 File Offset: 0x000182C4
		private LikeOperator()
		{
		}

		// Token: 0x060003F4 RID: 1012 RVA: 0x000192CC File Offset: 0x000182CC
		static LikeOperator()
		{
			LikeOperator.LigatureMap[25] = 1;
			LikeOperator.LigatureMap[25] = 2;
			LikeOperator.LigatureMap[0] = 3;
			LikeOperator.LigatureMap[32] = 4;
			LikeOperator.LigatureMap[24] = 5;
			LikeOperator.LigatureMap[56] = 6;
			LikeOperator.LigatureMap[140] = 7;
			LikeOperator.LigatureMap[141] = 8;
		}

		// Token: 0x060003F5 RID: 1013 RVA: 0x0001938C File Offset: 0x0001838C
		private static byte LigatureIndex(char ch)
		{
			if (Strings.Asc(ch) < 198 || Strings.Asc(ch) > 339)
			{
				return 0;
			}
			return LikeOperator.LigatureMap[checked(Strings.Asc(ch) - 198)];
		}

		// Token: 0x060003F6 RID: 1014 RVA: 0x000193C8 File Offset: 0x000183C8
		private static int CanCharExpand(char ch, byte[] LocaleSpecificLigatureTable, CompareInfo Comparer, CompareOptions Options)
		{
			byte b = LikeOperator.LigatureIndex(ch);
			if (b == 0)
			{
				return 0;
			}
			if (LocaleSpecificLigatureTable[(int)b] == 0)
			{
				if (Comparer.Compare(Conversions.ToString(ch), LikeOperator.LigatureExpansions[(int)b]) == 0)
				{
					LocaleSpecificLigatureTable[(int)b] = 1;
				}
				else
				{
					LocaleSpecificLigatureTable[(int)b] = 2;
				}
			}
			if (LocaleSpecificLigatureTable[(int)b] == 1)
			{
				return (int)b;
			}
			int result;
			return result;
		}

		// Token: 0x060003F7 RID: 1015 RVA: 0x00019414 File Offset: 0x00018414
		private static string GetCharExpansion(char ch, byte[] LocaleSpecificLigatureTable, CompareInfo Comparer, CompareOptions Options)
		{
			int num = LikeOperator.CanCharExpand(ch, LocaleSpecificLigatureTable, Comparer, Options);
			if (num == 0)
			{
				return Conversions.ToString(ch);
			}
			return LikeOperator.LigatureExpansions[num];
		}

		// Token: 0x060003F8 RID: 1016 RVA: 0x00019440 File Offset: 0x00018440
		private static void ExpandString(ref string Input, ref int Length, ref LikeOperator.LigatureInfo[] InputLigatureInfo, byte[] LocaleSpecificLigatureTable, CompareInfo Comparer, CompareOptions Options, ref bool WidthChanged, bool UseFullWidth)
		{
			WidthChanged = false;
			if (Length == 0)
			{
				return;
			}
			CultureInfo cultureInfo = Utils.GetCultureInfo();
			Encoding encoding = Encoding.GetEncoding(cultureInfo.TextInfo.ANSICodePage);
			int dwMapFlags = 256;
			bool flag = false;
			if (!encoding.IsSingleByte)
			{
				dwMapFlags = 4194560;
				if (Strings.IsValidCodePage(932))
				{
					if (UseFullWidth)
					{
						dwMapFlags = 10486016;
					}
					else
					{
						dwMapFlags = 6291712;
					}
					Input = Strings.vbLCMapString(cultureInfo, dwMapFlags, Input);
					flag = true;
					if (Input.Length != Length)
					{
						Length = Input.Length;
						WidthChanged = true;
					}
				}
			}
			if (!flag)
			{
				Input = Strings.vbLCMapString(cultureInfo, dwMapFlags, Input);
			}
			int num = 0;
			checked
			{
				int num2 = Length - 1;
				int num3;
				for (int i = num; i <= num2; i++)
				{
					char ch = Input[i];
					if (LikeOperator.CanCharExpand(ch, LocaleSpecificLigatureTable, Comparer, Options) != 0)
					{
						num3++;
					}
				}
				if (num3 > 0)
				{
					InputLigatureInfo = new LikeOperator.LigatureInfo[Length + num3 - 1 + 1];
					StringBuilder stringBuilder = new StringBuilder(Length + num3 - 1);
					int num4 = 0;
					int num5 = 0;
					int num6 = Length - 1;
					for (int j = num5; j <= num6; j++)
					{
						char c = Input[j];
						if (LikeOperator.CanCharExpand(c, LocaleSpecificLigatureTable, Comparer, Options) != 0)
						{
							string charExpansion = LikeOperator.GetCharExpansion(c, LocaleSpecificLigatureTable, Comparer, Options);
							stringBuilder.Append(charExpansion);
							InputLigatureInfo[num4].Kind = LikeOperator.CharKind.ExpandedChar1;
							InputLigatureInfo[num4].CharBeforeExpansion = c;
							num4++;
							InputLigatureInfo[num4].Kind = LikeOperator.CharKind.ExpandedChar2;
							InputLigatureInfo[num4].CharBeforeExpansion = c;
						}
						else
						{
							stringBuilder.Append(c);
						}
						num4++;
					}
					Input = stringBuilder.ToString();
					Length = stringBuilder.Length;
				}
			}
		}

		/// <summary>
		///               Performs binary or text string comparison given two objects. This helper method is not meant to be called directly from your code.
		///           </summary>
		/// <returns>
		///               A Boolean value indicating whether the strings match. Returns True if the strings match; otherwise False.
		///           </returns>
		/// <param name="Source">
		///               The string to compare.
		///           </param>
		/// <param name="Pattern">
		///               The string against which <paramref name="Source" /> is being compared.
		///           </param>
		/// <param name="CompareOption">
		///               A <see cref="T:Microsoft.VisualBasic.CompareMethod" /> enumeration specifying whether or not to use text comparison. If <see cref="F:Microsoft.VisualBasic.CompareMethod.Text" />, this method uses text comparison; if <see cref="F:Microsoft.VisualBasic.CompareMethod.Binary" />, this method uses binary comparison.
		///           </param>
		// Token: 0x060003F9 RID: 1017 RVA: 0x000195EC File Offset: 0x000185EC
		public static object LikeObject(object Source, object Pattern, CompareMethod CompareOption)
		{
			IConvertible convertible = Source as IConvertible;
			TypeCode typeCode;
			if (convertible == null)
			{
				if (Source == null)
				{
					typeCode = TypeCode.Empty;
				}
				else
				{
					typeCode = TypeCode.Object;
				}
			}
			else
			{
				typeCode = convertible.GetTypeCode();
			}
			IConvertible convertible2 = Pattern as IConvertible;
			TypeCode typeCode2;
			if (convertible2 == null)
			{
				if (Pattern == null)
				{
					typeCode2 = TypeCode.Empty;
				}
				else
				{
					typeCode2 = TypeCode.Object;
				}
			}
			else
			{
				typeCode2 = convertible2.GetTypeCode();
			}
			if (typeCode == TypeCode.Object && Source is char[])
			{
				typeCode = TypeCode.String;
			}
			if (typeCode2 == TypeCode.Object && Pattern is char[])
			{
				typeCode2 = TypeCode.String;
			}
			if (typeCode == TypeCode.Object || typeCode2 == TypeCode.Object)
			{
				return Operators.InvokeUserDefinedOperator(Symbols.UserDefinedOperator.Like, new object[]
				{
					Source,
					Pattern
				});
			}
			return LikeOperator.LikeString(Conversions.ToString(Source), Conversions.ToString(Pattern), CompareOption);
		}

		/// <summary>
		///               Performs binary or text string comparison given two strings. This helper method is not meant to be called directly from your code.
		///           </summary>
		/// <returns>
		///               A Boolean value indicating whether the strings match. Returns True if the strings match; otherwise False.
		///           </returns>
		/// <param name="Source">
		///               The string to compare.
		///           </param>
		/// <param name="Pattern">
		///               The string against which <paramref name="Source" /> is being compared.
		///           </param>
		/// <param name="CompareOption">
		///               A <see cref="T:Microsoft.VisualBasic.CompareMethod" /> enumeration specifying whether or not to use text comparison. If <see cref="F:Microsoft.VisualBasic.CompareMethod.Text" />, this method uses text comparison; if <see cref="F:Microsoft.VisualBasic.CompareMethod.Binary" />, this method uses binary comparison.
		///           </param>
		// Token: 0x060003FA RID: 1018 RVA: 0x00019690 File Offset: 0x00018690
		public static bool LikeString(string Source, string Pattern, CompareMethod CompareOption)
		{
			LikeOperator.LigatureInfo[] array = null;
			LikeOperator.LigatureInfo[] array2 = null;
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
			checked
			{
				CompareOptions compareOptions;
				CompareInfo compareInfo;
				if (CompareOption == CompareMethod.Binary)
				{
					compareOptions = CompareOptions.Ordinal;
					compareInfo = null;
				}
				else
				{
					compareInfo = Utils.GetCultureInfo().CompareInfo;
					compareOptions = (CompareOptions.IgnoreCase | CompareOptions.IgnoreKanaType | CompareOptions.IgnoreWidth);
					byte[] array3 = new byte[LikeOperator.LigatureExpansions.Length - 1 + 1];
					byte[] localeSpecificLigatureTable = array3;
					CompareInfo comparer = compareInfo;
					CompareOptions options = compareOptions;
					bool flag = false;
					LikeOperator.ExpandString(ref Source, ref num2, ref array, localeSpecificLigatureTable, comparer, options, ref flag, false);
					byte[] localeSpecificLigatureTable2 = array3;
					CompareInfo comparer2 = compareInfo;
					CompareOptions options2 = compareOptions;
					flag = false;
					LikeOperator.ExpandString(ref Pattern, ref num, ref array2, localeSpecificLigatureTable2, comparer2, options2, ref flag, false);
				}
				int i;
				int num3;
				while (i < num)
				{
					if (num3 >= num2)
					{
						break;
					}
					char c = Pattern[i];
					char c2 = c;
					if (c2 == '?' || c2 == '？')
					{
						LikeOperator.SkipToEndOfExpandedChar(array, num2, ref num3);
					}
					else if (c2 == '#' || c2 == '＃')
					{
						if (!char.IsDigit(Source[num3]))
						{
							return false;
						}
					}
					else if (c2 == '[' || c2 == '［')
					{
						string source = Source;
						int sourceLength = num2;
						LikeOperator.LigatureInfo[] sourceLigatureInfo = array;
						string pattern = Pattern;
						int patternLength = num;
						LikeOperator.LigatureInfo[] patternLigatureInfo = array2;
						CompareInfo comparer3 = compareInfo;
						CompareOptions options3 = compareOptions;
						bool flag = false;
						bool flag2;
						bool flag3;
						bool flag4;
						LikeOperator.MatchRange(source, sourceLength, ref num3, sourceLigatureInfo, pattern, patternLength, ref i, patternLigatureInfo, ref flag2, ref flag3, ref flag4, comparer3, options3, ref flag, null, false);
						if (flag4)
						{
							throw new ArgumentException(Utils.GetResourceString("Argument_InvalidValue1", new string[]
							{
								"Pattern"
							}));
						}
						if (flag3)
						{
							return false;
						}
						if (flag2)
						{
							i++;
							continue;
						}
					}
					else if (c2 == '*' || c2 == '＊')
					{
						bool flag5;
						bool flag6;
						LikeOperator.MatchAsterisk(Source, num2, num3, array, Pattern, num, i, array2, ref flag5, ref flag6, compareInfo, compareOptions);
						if (flag6)
						{
							throw new ArgumentException(Utils.GetResourceString("Argument_InvalidValue1", new string[]
							{
								"Pattern"
							}));
						}
						return !flag5;
					}
					else if (LikeOperator.CompareChars(Source, num2, num3, ref num3, array, Pattern, num, i, ref i, array2, compareInfo, compareOptions, false, false) != 0)
					{
						return false;
					}
					i++;
					num3++;
				}
				while (i < num)
				{
					char c = Pattern[i];
					if (c == '*' || c == '＊')
					{
						i++;
					}
					else
					{
						if (i + 1 >= num)
						{
							break;
						}
						if (c != '[' || Pattern[i + 1] != ']')
						{
							if (c != '［' || Pattern[i + 1] != '］')
							{
								break;
							}
						}
						i += 2;
					}
				}
				return i >= num && num3 >= num2;
			}
		}

		// Token: 0x060003FB RID: 1019 RVA: 0x000198E4 File Offset: 0x000188E4
		private static void SkipToEndOfExpandedChar(LikeOperator.LigatureInfo[] InputLigatureInfo, int Length, ref int Current)
		{
			checked
			{
				if (InputLigatureInfo != null)
				{
					if (Current < Length && InputLigatureInfo[Current].Kind == LikeOperator.CharKind.ExpandedChar1)
					{
						Current++;
					}
				}
			}
		}

		// Token: 0x060003FC RID: 1020 RVA: 0x00019908 File Offset: 0x00018908
		private static int CompareChars(string Left, int LeftLength, int LeftStart, ref int LeftEnd, LikeOperator.LigatureInfo[] LeftLigatureInfo, string Right, int RightLength, int RightStart, ref int RightEnd, LikeOperator.LigatureInfo[] RightLigatureInfo, CompareInfo Comparer, CompareOptions Options, bool MatchBothCharsOfExpandedCharInRight = false, bool UseUnexpandedCharForRight = false)
		{
			LeftEnd = LeftStart;
			RightEnd = RightStart;
			checked
			{
				if (Options == CompareOptions.Ordinal)
				{
					return (int)(Left[LeftStart] - Right[RightStart]);
				}
				if (UseUnexpandedCharForRight)
				{
					if (RightLigatureInfo != null && RightLigatureInfo[RightEnd].Kind == LikeOperator.CharKind.ExpandedChar1)
					{
						Right = Right.Substring(RightStart, RightEnd - RightStart);
						Right += Conversions.ToString(RightLigatureInfo[RightEnd].CharBeforeExpansion);
						RightEnd++;
						return LikeOperator.CompareChars(Left.Substring(LeftStart, LeftEnd - LeftStart + 1), Right, Comparer, Options);
					}
				}
				else if (MatchBothCharsOfExpandedCharInRight)
				{
					int num = RightEnd;
					LikeOperator.SkipToEndOfExpandedChar(RightLigatureInfo, RightLength, ref RightEnd);
					if (num < RightEnd)
					{
						int num2 = 0;
						if (LeftEnd + 1 < LeftLength)
						{
							num2 = 1;
						}
						int num3 = LikeOperator.CompareChars(Left.Substring(LeftStart, LeftEnd - LeftStart + 1 + num2), Right.Substring(RightStart, RightEnd - RightStart + 1), Comparer, Options);
						if (num3 == 0)
						{
							LeftEnd += num2;
						}
						return num3;
					}
				}
				if (LeftEnd == LeftStart && RightEnd == RightStart)
				{
					return Comparer.Compare(Conversions.ToString(Left[LeftStart]), Conversions.ToString(Right[RightStart]), Options);
				}
				return LikeOperator.CompareChars(Left.Substring(LeftStart, LeftEnd - LeftStart + 1), Right.Substring(RightStart, RightEnd - RightStart + 1), Comparer, Options);
			}
		}

		// Token: 0x060003FD RID: 1021 RVA: 0x00019A58 File Offset: 0x00018A58
		private static int CompareChars(string Left, string Right, CompareInfo Comparer, CompareOptions Options)
		{
			if (Options == CompareOptions.Ordinal)
			{
				return (int)(checked(Left[0] - Right[0]));
			}
			return Comparer.Compare(Left, Right, Options);
		}

		// Token: 0x060003FE RID: 1022 RVA: 0x00019A88 File Offset: 0x00018A88
		private static int CompareChars(char Left, char Right, CompareInfo Comparer, CompareOptions Options)
		{
			if (Options == CompareOptions.Ordinal)
			{
				return (int)(checked(Left - Right));
			}
			return Comparer.Compare(Conversions.ToString(Left), Conversions.ToString(Right), Options);
		}

		// Token: 0x060003FF RID: 1023 RVA: 0x00019AB4 File Offset: 0x00018AB4
		private static void MatchRange(string Source, int SourceLength, ref int SourceIndex, LikeOperator.LigatureInfo[] SourceLigatureInfo, string Pattern, int PatternLength, ref int PatternIndex, LikeOperator.LigatureInfo[] PatternLigatureInfo, ref bool RangePatternEmpty, ref bool Mismatch, ref bool PatternError, CompareInfo Comparer, CompareOptions Options, ref bool SeenNot = false, List<LikeOperator.Range> RangeList = null, bool ValidatePatternWithoutMatching = false)
		{
			RangePatternEmpty = false;
			Mismatch = false;
			PatternError = false;
			SeenNot = false;
			checked
			{
				PatternIndex++;
				if (PatternIndex >= PatternLength)
				{
					PatternError = true;
					return;
				}
				char c = Pattern[PatternIndex];
				if (c == '!' || c == '！')
				{
					SeenNot = true;
					PatternIndex++;
					if (PatternIndex >= PatternLength)
					{
						Mismatch = true;
						return;
					}
					c = Pattern[PatternIndex];
				}
				LikeOperator.Range item;
				if (c != ']' && c != '］')
				{
					while (c != ']' && c != '］')
					{
						int num2;
						int num3;
						if (!ValidatePatternWithoutMatching && PatternLigatureInfo != null && PatternLigatureInfo[PatternIndex].Kind == LikeOperator.CharKind.ExpandedChar1)
						{
							int num = LikeOperator.CompareChars(Source, SourceLength, SourceIndex, ref num2, SourceLigatureInfo, Pattern, PatternLength, PatternIndex, ref num3, PatternLigatureInfo, Comparer, Options, true, false);
							if (num == 0)
							{
								SourceIndex = num2;
								PatternIndex = num3;
								goto IL_37F;
							}
						}
						else
						{
							num3 = PatternIndex;
							LikeOperator.SkipToEndOfExpandedChar(PatternLigatureInfo, PatternLength, ref num3);
						}
						item.Start = PatternIndex;
						item.StartLength = num3 - PatternIndex + 1;
						string left;
						if (Options == CompareOptions.Ordinal)
						{
							left = Conversions.ToString(Pattern[PatternIndex]);
						}
						else if (PatternLigatureInfo != null && PatternLigatureInfo[PatternIndex].Kind == LikeOperator.CharKind.ExpandedChar1)
						{
							left = Conversions.ToString(PatternLigatureInfo[PatternIndex].CharBeforeExpansion);
							PatternIndex = num3;
						}
						else
						{
							left = Pattern.Substring(PatternIndex, num3 - PatternIndex + 1);
							PatternIndex = num3;
						}
						if (num3 + 2 < PatternLength && (Pattern[num3 + 1] == '-' || Pattern[num3 + 1] == '－') && Pattern[num3 + 2] != ']' && Pattern[num3 + 2] != '］')
						{
							PatternIndex += 2;
							if (!ValidatePatternWithoutMatching && PatternLigatureInfo != null && PatternLigatureInfo[PatternIndex].Kind == LikeOperator.CharKind.ExpandedChar1)
							{
								int num = LikeOperator.CompareChars(Source, SourceLength, SourceIndex, ref num2, SourceLigatureInfo, Pattern, PatternLength, PatternIndex, ref num3, PatternLigatureInfo, Comparer, Options, true, false);
								if (num == 0)
								{
									PatternIndex = num3;
									goto IL_37F;
								}
							}
							else
							{
								num3 = PatternIndex;
								LikeOperator.SkipToEndOfExpandedChar(PatternLigatureInfo, PatternLength, ref num3);
							}
							item.End = PatternIndex;
							item.EndLength = num3 - PatternIndex + 1;
							string right;
							if (Options == CompareOptions.Ordinal)
							{
								right = Conversions.ToString(Pattern[PatternIndex]);
							}
							else if (PatternLigatureInfo != null && PatternLigatureInfo[PatternIndex].Kind == LikeOperator.CharKind.ExpandedChar1)
							{
								right = Conversions.ToString(PatternLigatureInfo[PatternIndex].CharBeforeExpansion);
								PatternIndex = num3;
							}
							else
							{
								right = Pattern.Substring(PatternIndex, num3 - PatternIndex + 1);
								PatternIndex = num3;
							}
							if (LikeOperator.CompareChars(left, right, Comparer, Options) > 0)
							{
								PatternError = true;
								return;
							}
							if (!ValidatePatternWithoutMatching)
							{
								int leftStart = SourceIndex;
								int rightLength = item.Start + item.StartLength;
								int start = item.Start;
								int num4 = 0;
								if (LikeOperator.CompareChars(Source, SourceLength, leftStart, ref num2, SourceLigatureInfo, Pattern, rightLength, start, ref num4, PatternLigatureInfo, Comparer, Options, false, true) >= 0)
								{
									int leftStart2 = SourceIndex;
									int rightLength2 = item.End + item.EndLength;
									int end = item.End;
									int num5 = 0;
									if (LikeOperator.CompareChars(Source, SourceLength, leftStart2, ref num2, SourceLigatureInfo, Pattern, rightLength2, end, ref num5, PatternLigatureInfo, Comparer, Options, false, true) <= 0)
									{
										goto IL_37F;
									}
								}
							}
						}
						else
						{
							if (!ValidatePatternWithoutMatching)
							{
								int leftStart3 = SourceIndex;
								int rightLength3 = item.Start + item.StartLength;
								int start2 = item.Start;
								int num5 = 0;
								if (LikeOperator.CompareChars(Source, SourceLength, leftStart3, ref num2, SourceLigatureInfo, Pattern, rightLength3, start2, ref num5, PatternLigatureInfo, Comparer, Options, false, true) == 0)
								{
									goto IL_37F;
								}
							}
							item.End = -1;
							item.EndLength = 0;
						}
						if (RangeList != null)
						{
							RangeList.Add(item);
						}
						PatternIndex++;
						if (PatternIndex >= PatternLength)
						{
							PatternError = true;
							return;
						}
						c = Pattern[PatternIndex];
						continue;
						IL_37F:
						if (SeenNot)
						{
							Mismatch = true;
							return;
						}
						for (;;)
						{
							PatternIndex++;
							if (PatternIndex >= PatternLength)
							{
								break;
							}
							if (Pattern[PatternIndex] == ']' || Pattern[PatternIndex] == '］')
							{
								goto IL_3BC;
							}
						}
						PatternError = true;
						return;
						IL_3BC:
						SourceIndex = num2;
						return;
					}
					Mismatch = !SeenNot;
					return;
				}
				if (!SeenNot)
				{
					RangePatternEmpty = true;
					return;
				}
				SeenNot = false;
				if (!ValidatePatternWithoutMatching)
				{
					Mismatch = (LikeOperator.CompareChars(Source[SourceIndex], '!', Comparer, Options) != 0);
				}
				if (RangeList != null)
				{
					item.Start = PatternIndex - 1;
					item.StartLength = 1;
					item.End = -1;
					item.EndLength = 0;
					RangeList.Add(item);
					return;
				}
			}
		}

		// Token: 0x06000400 RID: 1024 RVA: 0x00019EFC File Offset: 0x00018EFC
		private static bool ValidateRangePattern(string Pattern, int PatternLength, ref int PatternIndex, LikeOperator.LigatureInfo[] PatternLigatureInfo, CompareInfo Comparer, CompareOptions Options, ref bool SeenNot, ref List<LikeOperator.Range> RangeList)
		{
			string source = null;
			int sourceLength = -1;
			int num = -1;
			LikeOperator.LigatureInfo[] sourceLigatureInfo = null;
			bool flag = false;
			bool flag2 = false;
			bool flag3;
			LikeOperator.MatchRange(source, sourceLength, ref num, sourceLigatureInfo, Pattern, PatternLength, ref PatternIndex, PatternLigatureInfo, ref flag, ref flag2, ref flag3, Comparer, Options, ref SeenNot, RangeList, true);
			return !flag3;
		}

		// Token: 0x06000401 RID: 1025 RVA: 0x00019F34 File Offset: 0x00018F34
		private static void BuildPatternGroups(string Source, int SourceLength, ref int SourceIndex, LikeOperator.LigatureInfo[] SourceLigatureInfo, string Pattern, int PatternLength, ref int PatternIndex, LikeOperator.LigatureInfo[] PatternLigatureInfo, ref bool PatternError, ref int PGIndexForLastAsterisk, CompareInfo Comparer, CompareOptions Options, ref LikeOperator.PatternGroup[] PatternGroups)
		{
			PatternError = false;
			PGIndexForLastAsterisk = 0;
			PatternGroups = new LikeOperator.PatternGroup[16];
			int num = 15;
			LikeOperator.PatternType patternType = LikeOperator.PatternType.NONE;
			int i = 0;
			checked
			{
				for (;;)
				{
					if (i >= num)
					{
						LikeOperator.PatternGroup[] array = new LikeOperator.PatternGroup[num + 16 + 1];
						PatternGroups.CopyTo(array, 0);
						PatternGroups = array;
						num += 16;
					}
					char c = Pattern[PatternIndex];
					char c2 = c;
					if (c2 == '*' || c2 == '＊')
					{
						if (patternType != LikeOperator.PatternType.STAR)
						{
							patternType = LikeOperator.PatternType.STAR;
							PatternGroups[i].PatType = LikeOperator.PatternType.STAR;
							PGIndexForLastAsterisk = i;
							i++;
						}
					}
					else if (c2 == '[' || c2 == '［')
					{
						bool flag = false;
						List<LikeOperator.Range> list = new List<LikeOperator.Range>();
						if (!LikeOperator.ValidateRangePattern(Pattern, PatternLength, ref PatternIndex, PatternLigatureInfo, Comparer, Options, ref flag, ref list))
						{
							break;
						}
						if (list.Count != 0)
						{
							if (flag)
							{
								patternType = LikeOperator.PatternType.EXCLIST;
							}
							else
							{
								patternType = LikeOperator.PatternType.INCLIST;
							}
							PatternGroups[i].PatType = patternType;
							PatternGroups[i].CharCount = 1;
							PatternGroups[i].RangeList = list;
							i++;
						}
					}
					else if (c2 == '#' || c2 == '＃')
					{
						if (patternType == LikeOperator.PatternType.DIGIT)
						{
							LikeOperator.PatternGroup[] array2 = PatternGroups;
							int num2 = i - 1;
							array2[num2].CharCount = PatternGroups[num2].CharCount + 1;
						}
						else
						{
							PatternGroups[i].PatType = LikeOperator.PatternType.DIGIT;
							PatternGroups[i].CharCount = 1;
							i++;
							patternType = LikeOperator.PatternType.DIGIT;
						}
					}
					else if (c2 == '?' || c2 == '？')
					{
						if (patternType == LikeOperator.PatternType.ANYCHAR)
						{
							LikeOperator.PatternGroup[] array3 = PatternGroups;
							int num2 = i - 1;
							array3[num2].CharCount = PatternGroups[num2].CharCount + 1;
						}
						else
						{
							PatternGroups[i].PatType = LikeOperator.PatternType.ANYCHAR;
							PatternGroups[i].CharCount = 1;
							i++;
							patternType = LikeOperator.PatternType.ANYCHAR;
						}
					}
					else
					{
						int stringPatternStart = PatternIndex;
						int num3 = PatternIndex;
						if (num3 >= PatternLength)
						{
							num3 = PatternLength - 1;
						}
						if (patternType == LikeOperator.PatternType.STRING)
						{
							LikeOperator.PatternGroup[] array4 = PatternGroups;
							int num2 = i - 1;
							array4[num2].CharCount = PatternGroups[num2].CharCount + 1;
							PatternGroups[i - 1].StringPatternEnd = num3;
						}
						else
						{
							PatternGroups[i].PatType = LikeOperator.PatternType.STRING;
							PatternGroups[i].CharCount = 1;
							PatternGroups[i].StringPatternStart = stringPatternStart;
							PatternGroups[i].StringPatternEnd = num3;
							i++;
							patternType = LikeOperator.PatternType.STRING;
						}
					}
					PatternIndex++;
					if (PatternIndex >= PatternLength)
					{
						goto Block_14;
					}
				}
				PatternError = true;
				return;
				Block_14:
				PatternGroups[i].PatType = LikeOperator.PatternType.NONE;
				PatternGroups[i].MinSourceIndex = SourceLength;
				int num4 = SourceLength;
				while (i > 0)
				{
					switch (PatternGroups[i].PatType)
					{
					case LikeOperator.PatternType.STRING:
						num4 -= PatternGroups[i].CharCount;
						break;
					case LikeOperator.PatternType.EXCLIST:
					case LikeOperator.PatternType.INCLIST:
						num4--;
						break;
					case LikeOperator.PatternType.DIGIT:
					case LikeOperator.PatternType.ANYCHAR:
						num4 -= PatternGroups[i].CharCount;
						break;
					}
					PatternGroups[i].MaxSourceIndex = num4;
					i--;
				}
			}
		}

		// Token: 0x06000402 RID: 1026 RVA: 0x0001A254 File Offset: 0x00019254
		private static void MatchAsterisk(string Source, int SourceLength, int SourceIndex, LikeOperator.LigatureInfo[] SourceLigatureInfo, string Pattern, int PatternLength, int PatternIndex, LikeOperator.LigatureInfo[] PattternLigatureInfo, ref bool Mismatch, ref bool PatternError, CompareInfo Comparer, CompareOptions Options)
		{
			Mismatch = false;
			PatternError = false;
			if (PatternIndex >= PatternLength)
			{
				return;
			}
			LikeOperator.PatternGroup[] array = null;
			int num;
			LikeOperator.BuildPatternGroups(Source, SourceLength, ref SourceIndex, SourceLigatureInfo, Pattern, PatternLength, ref PatternIndex, PattternLigatureInfo, ref PatternError, ref num, Comparer, Options, ref array);
			if (PatternError)
			{
				return;
			}
			checked
			{
				if (array[num + 1].PatType != LikeOperator.PatternType.NONE)
				{
					int num2 = SourceIndex;
					int i = num + 1;
					int num3;
					do
					{
						num3 += array[i].CharCount;
						i++;
					}
					while (array[i].PatType != LikeOperator.PatternType.NONE);
					SourceIndex = SourceLength;
					LikeOperator.SubtractChars(Source, SourceLength, ref SourceIndex, num3, SourceLigatureInfo, Options);
					LikeOperator.MatchAsterisk(Source, SourceLength, SourceIndex, SourceLigatureInfo, Pattern, PattternLigatureInfo, array, num, ref Mismatch, ref PatternError, Comparer, Options);
					if (PatternError)
					{
						return;
					}
					if (Mismatch)
					{
						return;
					}
					SourceLength = array[num + 1].StartIndexOfPossibleMatch;
					if (SourceLength <= 0)
					{
						return;
					}
					array[i].MaxSourceIndex = SourceLength;
					array[i].MinSourceIndex = SourceLength;
					array[i].StartIndexOfPossibleMatch = 0;
					array[num + 1] = array[i];
					array[num].MinSourceIndex = 0;
					array[num].StartIndexOfPossibleMatch = 0;
					i = num + 1;
					int num4 = SourceLength;
					while (i > 0)
					{
						switch (array[i].PatType)
						{
						case LikeOperator.PatternType.STRING:
							num4 -= array[i].CharCount;
							break;
						case LikeOperator.PatternType.EXCLIST:
						case LikeOperator.PatternType.INCLIST:
							num4--;
							break;
						case LikeOperator.PatternType.DIGIT:
						case LikeOperator.PatternType.ANYCHAR:
							num4 -= array[i].CharCount;
							break;
						}
						array[i].MaxSourceIndex = num4;
						i--;
					}
					SourceIndex = num2;
				}
				LikeOperator.MatchAsterisk(Source, SourceLength, SourceIndex, SourceLigatureInfo, Pattern, PattternLigatureInfo, array, 0, ref Mismatch, ref PatternError, Comparer, Options);
			}
		}

		// Token: 0x06000403 RID: 1027 RVA: 0x0001A408 File Offset: 0x00019408
		private static void MatchAsterisk(string Source, int SourceLength, int SourceIndex, LikeOperator.LigatureInfo[] SourceLigatureInfo, string Pattern, LikeOperator.LigatureInfo[] PatternLigatureInfo, LikeOperator.PatternGroup[] PatternGroups, int PGIndex, ref bool Mismatch, ref bool PatternError, CompareInfo Comparer, CompareOptions Options)
		{
			int num = PGIndex;
			int num2 = SourceIndex;
			int num3 = -1;
			int num4 = -1;
			PatternGroups[PGIndex].MinSourceIndex = SourceIndex;
			PatternGroups[PGIndex].StartIndexOfPossibleMatch = SourceIndex;
			checked
			{
				PGIndex++;
				for (;;)
				{
					LikeOperator.PatternGroup pg = PatternGroups[PGIndex];
					switch (pg.PatType)
					{
					case LikeOperator.PatternType.STRING:
						while (SourceIndex <= pg.MaxSourceIndex)
						{
							PatternGroups[PGIndex].StartIndexOfPossibleMatch = SourceIndex;
							int num5 = pg.StringPatternStart;
							int num6 = 0;
							int num7 = SourceIndex;
							bool flag = true;
							for (;;)
							{
								int num8 = LikeOperator.CompareChars(Source, SourceLength, num7, ref num7, SourceLigatureInfo, Pattern, pg.StringPatternEnd + 1, num5, ref num5, PatternLigatureInfo, Comparer, Options, false, false);
								if (flag)
								{
									flag = false;
									num6 = num7 + 1;
								}
								if (num8 != 0)
								{
									break;
								}
								num5++;
								num7++;
								if (num5 > pg.StringPatternEnd)
								{
									goto Block_5;
								}
								if (num7 >= SourceLength)
								{
									goto Block_6;
								}
							}
							SourceIndex = num6;
							num = PGIndex - 1;
							num2 = SourceIndex;
							continue;
							Block_5:
							SourceIndex = num7;
							goto IL_2F4;
						}
						goto Block_2;
					case LikeOperator.PatternType.EXCLIST:
					case LikeOperator.PatternType.INCLIST:
						while (SourceIndex <= pg.MaxSourceIndex)
						{
							PatternGroups[PGIndex].StartIndexOfPossibleMatch = SourceIndex;
							if (LikeOperator.MatchRangeAfterAsterisk(Source, SourceLength, ref SourceIndex, SourceLigatureInfo, Pattern, PatternLigatureInfo, pg, Comparer, Options))
							{
								goto IL_2F4;
							}
							num = PGIndex - 1;
							num2 = SourceIndex;
						}
						goto Block_10;
					case LikeOperator.PatternType.DIGIT:
						IL_10A:
						while (SourceIndex <= pg.MaxSourceIndex)
						{
							PatternGroups[PGIndex].StartIndexOfPossibleMatch = SourceIndex;
							int num9 = 1;
							int charCount = pg.CharCount;
							for (int i = num9; i <= charCount; i++)
							{
								char c = Source[SourceIndex];
								SourceIndex++;
								if (!char.IsDigit(c))
								{
									num = PGIndex - 1;
									num2 = SourceIndex;
									goto IL_10A;
								}
							}
							goto IL_2F4;
						}
						goto Block_7;
					case LikeOperator.PatternType.ANYCHAR:
					{
						if (SourceIndex > pg.MaxSourceIndex)
						{
							goto Block_12;
						}
						PatternGroups[PGIndex].StartIndexOfPossibleMatch = SourceIndex;
						int num10 = 1;
						int charCount2 = pg.CharCount;
						for (int j = num10; j <= charCount2; j++)
						{
							if (SourceIndex >= SourceLength)
							{
								goto Block_13;
							}
							LikeOperator.SkipToEndOfExpandedChar(SourceLigatureInfo, SourceLength, ref SourceIndex);
							SourceIndex++;
						}
						goto IL_2F4;
					}
					case LikeOperator.PatternType.STAR:
						PatternGroups[PGIndex].StartIndexOfPossibleMatch = SourceIndex;
						pg.MinSourceIndex = SourceIndex;
						if (PatternGroups[num].PatType != LikeOperator.PatternType.STAR)
						{
							if (SourceIndex > pg.MaxSourceIndex)
							{
								goto Block_19;
							}
							goto IL_285;
						}
						break;
					case LikeOperator.PatternType.NONE:
						PatternGroups[PGIndex].StartIndexOfPossibleMatch = pg.MaxSourceIndex;
						if (SourceIndex < pg.MaxSourceIndex)
						{
							num = PGIndex - 1;
							num2 = pg.MaxSourceIndex;
						}
						if (PatternGroups[num].PatType != LikeOperator.PatternType.STAR && PatternGroups[num].PatType != LikeOperator.PatternType.NONE)
						{
							goto IL_285;
						}
						return;
					default:
						goto IL_2F4;
					}
					IL_2E9:
					PGIndex++;
					continue;
					IL_2F4:
					if (PGIndex == num)
					{
						if (SourceIndex == num2)
						{
							SourceIndex = PatternGroups[num3].MinSourceIndex;
							PGIndex = num3;
							num = num3;
						}
						else if (SourceIndex < num2)
						{
							int num11 = num4;
							PatternGroups[num11].MinSourceIndex = PatternGroups[num11].MinSourceIndex + 1;
							SourceIndex = PatternGroups[num4].MinSourceIndex;
							PGIndex = num4 + 1;
						}
						else
						{
							PGIndex++;
							num = num4;
						}
					}
					else
					{
						PGIndex++;
					}
					continue;
					IL_285:
					num3 = PGIndex;
					SourceIndex = num2;
					PGIndex = num;
					do
					{
						LikeOperator.SubtractChars(Source, SourceLength, ref SourceIndex, PatternGroups[PGIndex].CharCount, SourceLigatureInfo, Options);
						PGIndex--;
					}
					while (PatternGroups[PGIndex].PatType != LikeOperator.PatternType.STAR);
					SourceIndex = Math.Max(SourceIndex, PatternGroups[PGIndex].MinSourceIndex + 1);
					PatternGroups[PGIndex].MinSourceIndex = SourceIndex;
					num4 = PGIndex;
					goto IL_2E9;
				}
				Block_2:
				Mismatch = true;
				return;
				Block_6:
				Mismatch = true;
				return;
				Block_7:
				Mismatch = true;
				return;
				Block_10:
				Mismatch = true;
				return;
				Block_12:
				Mismatch = true;
				return;
				Block_13:
				Mismatch = true;
				return;
				Block_19:
				Mismatch = true;
			}
		}

		// Token: 0x06000404 RID: 1028 RVA: 0x0001A778 File Offset: 0x00019778
		private static bool MatchRangeAfterAsterisk(string Source, int SourceLength, ref int SourceIndex, LikeOperator.LigatureInfo[] SourceLigatureInfo, string Pattern, LikeOperator.LigatureInfo[] PatternLigatureInfo, LikeOperator.PatternGroup PG, CompareInfo Comparer, CompareOptions Options)
		{
			List<LikeOperator.Range> rangeList = PG.RangeList;
			int num = SourceIndex;
			bool flag = false;
			checked
			{
				try
				{
					foreach (LikeOperator.Range range in rangeList)
					{
						int num2 = 1;
						int num3;
						int num4;
						if (PatternLigatureInfo != null && PatternLigatureInfo[range.Start].Kind == LikeOperator.CharKind.ExpandedChar1)
						{
							int leftStart = SourceIndex;
							int rightLength = range.Start + range.StartLength;
							int start = range.Start;
							num3 = 0;
							num4 = LikeOperator.CompareChars(Source, SourceLength, leftStart, ref num, SourceLigatureInfo, Pattern, rightLength, start, ref num3, PatternLigatureInfo, Comparer, Options, true, false);
							if (num4 == 0)
							{
								flag = true;
								break;
							}
						}
						int leftStart2 = SourceIndex;
						int rightLength2 = range.Start + range.StartLength;
						int start2 = range.Start;
						num3 = 0;
						num4 = LikeOperator.CompareChars(Source, SourceLength, leftStart2, ref num, SourceLigatureInfo, Pattern, rightLength2, start2, ref num3, PatternLigatureInfo, Comparer, Options, false, true);
						if (num4 > 0 && range.End >= 0)
						{
							int leftStart3 = SourceIndex;
							int rightLength3 = range.End + range.EndLength;
							int end = range.End;
							num3 = 0;
							num2 = LikeOperator.CompareChars(Source, SourceLength, leftStart3, ref num, SourceLigatureInfo, Pattern, rightLength3, end, ref num3, PatternLigatureInfo, Comparer, Options, false, true);
						}
						if (num4 == 0 || (num4 > 0 && num2 <= 0))
						{
							flag = true;
							break;
						}
					}
				}
				finally
				{
					List<LikeOperator.Range>.Enumerator enumerator;
					((IDisposable)enumerator).Dispose();
				}
				if (PG.PatType == LikeOperator.PatternType.EXCLIST)
				{
					flag = !flag;
				}
				SourceIndex = num + 1;
				return flag;
			}
		}

		// Token: 0x06000405 RID: 1029 RVA: 0x0001A8DC File Offset: 0x000198DC
		private static void SubtractChars(string Input, int InputLength, ref int Current, int CharsToSubtract, LikeOperator.LigatureInfo[] InputLigatureInfo, CompareOptions Options)
		{
			checked
			{
				if (Options == CompareOptions.Ordinal)
				{
					Current -= CharsToSubtract;
					if (Current < 0)
					{
						Current = 0;
						return;
					}
				}
				else
				{
					for (int i = 1; i <= CharsToSubtract; i++)
					{
						LikeOperator.SubtractOneCharInTextCompareMode(Input, InputLength, ref Current, InputLigatureInfo, Options);
						if (Current < 0)
						{
							Current = 0;
							break;
						}
					}
				}
			}
		}

		// Token: 0x06000406 RID: 1030 RVA: 0x0001A928 File Offset: 0x00019928
		private static void SubtractOneCharInTextCompareMode(string Input, int InputLength, ref int Current, LikeOperator.LigatureInfo[] InputLigatureInfo, CompareOptions Options)
		{
			checked
			{
				if (Current >= InputLength)
				{
					Current--;
					return;
				}
				if (InputLigatureInfo != null && InputLigatureInfo[Current].Kind == LikeOperator.CharKind.ExpandedChar2)
				{
					Current -= 2;
				}
				else
				{
					Current--;
				}
			}
		}

		// Token: 0x04000357 RID: 855
		private static string[] LigatureExpansions = new string[]
		{
			"",
			"ss",
			"sz",
			"AE",
			"ae",
			"TH",
			"th",
			"OE",
			"oe"
		};

		// Token: 0x04000358 RID: 856
		private static byte[] LigatureMap = new byte[142];

		// Token: 0x02000081 RID: 129
		private enum Ligatures
		{
			// Token: 0x0400035A RID: 858
			Invalid,
			// Token: 0x0400035B RID: 859
			Min = 198,
			// Token: 0x0400035C RID: 860
			ssBeta = 223,
			// Token: 0x0400035D RID: 861
			szBeta = 223,
			// Token: 0x0400035E RID: 862
			aeUpper = 198,
			// Token: 0x0400035F RID: 863
			ae = 230,
			// Token: 0x04000360 RID: 864
			thUpper = 222,
			// Token: 0x04000361 RID: 865
			th = 254,
			// Token: 0x04000362 RID: 866
			oeUpper = 338,
			// Token: 0x04000363 RID: 867
			oe,
			// Token: 0x04000364 RID: 868
			Max = 339
		}

		// Token: 0x02000082 RID: 130
		private enum CharKind
		{
			// Token: 0x04000366 RID: 870
			None,
			// Token: 0x04000367 RID: 871
			ExpandedChar1,
			// Token: 0x04000368 RID: 872
			ExpandedChar2
		}

		// Token: 0x02000083 RID: 131
		private struct LigatureInfo
		{
			// Token: 0x04000369 RID: 873
			internal LikeOperator.CharKind Kind;

			// Token: 0x0400036A RID: 874
			internal char CharBeforeExpansion;
		}

		// Token: 0x02000084 RID: 132
		private enum PatternType
		{
			// Token: 0x0400036C RID: 876
			STRING,
			// Token: 0x0400036D RID: 877
			EXCLIST,
			// Token: 0x0400036E RID: 878
			INCLIST,
			// Token: 0x0400036F RID: 879
			DIGIT,
			// Token: 0x04000370 RID: 880
			ANYCHAR,
			// Token: 0x04000371 RID: 881
			STAR,
			// Token: 0x04000372 RID: 882
			NONE
		}

		// Token: 0x02000085 RID: 133
		private struct PatternGroup
		{
			// Token: 0x04000373 RID: 883
			internal LikeOperator.PatternType PatType;

			// Token: 0x04000374 RID: 884
			internal int MaxSourceIndex;

			// Token: 0x04000375 RID: 885
			internal int CharCount;

			// Token: 0x04000376 RID: 886
			internal int StringPatternStart;

			// Token: 0x04000377 RID: 887
			internal int StringPatternEnd;

			// Token: 0x04000378 RID: 888
			internal int MinSourceIndex;

			// Token: 0x04000379 RID: 889
			internal List<LikeOperator.Range> RangeList;

			// Token: 0x0400037A RID: 890
			public int StartIndexOfPossibleMatch;
		}

		// Token: 0x02000086 RID: 134
		private struct Range
		{
			// Token: 0x0400037B RID: 891
			internal int Start;

			// Token: 0x0400037C RID: 892
			internal int StartLength;

			// Token: 0x0400037D RID: 893
			internal int End;

			// Token: 0x0400037E RID: 894
			internal int EndLength;
		}
	}
}
