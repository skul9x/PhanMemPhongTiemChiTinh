using System;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace VietBaIT.HISLink.SystemManagement
{
	// Token: 0x02000035 RID: 53
	[StandardModule]
	internal sealed class mdlMoneyToChar
	{
		// Token: 0x06000A9A RID: 2714 RVA: 0x000736F0 File Offset: 0x00071AF0
		public static string ConvertToChar(string strNumber)
		{
			bool flag = Operators.CompareString(strNumber.Trim(), "", false) != 0;
			string ConvertToChar;
			if (flag)
			{
				int lng = strNumber.Length;
				flag = (lng < 13);
				if (flag)
				{
					string chu;
					switch (lng)
					{
					case 0:
						chu = " ";
						break;
					case 1:
						chu = mdlMoneyToChar.DonVi(strNumber);
						break;
					case 2:
						chu = mdlMoneyToChar.Chuc(strNumber);
						break;
					case 3:
						chu = mdlMoneyToChar.Tram(strNumber);
						break;
					case 4:
					case 5:
					case 6:
						chu = mdlMoneyToChar.Nghin(strNumber);
						break;
					case 7:
					case 8:
					case 9:
						chu = mdlMoneyToChar.Trieu(strNumber);
						break;
					case 10:
					case 11:
					case 12:
						chu = mdlMoneyToChar.Ti(strNumber);
						break;
					}
					int dd = Strings.Len(Strings.Trim(chu));
					ConvertToChar = Strings.UCase(Strings.Mid(Strings.Trim(chu), 1, 1)) + Strings.Mid(Strings.Trim(chu), 2, checked(dd - 1)) + " d?ng";
					ConvertToChar = Strings.Replace(ConvertToChar, " không tram  nghìn", "", 1, -1, CompareMethod.Binary);
					ConvertToChar = Strings.Replace(ConvertToChar, " không tram  tri?u", "", 1, -1, CompareMethod.Binary);
					ConvertToChar = Strings.Replace(ConvertToChar, "  ", " ", 1, -1, CompareMethod.Binary);
				}
				else
				{
					ConvertToChar = "Out Of Number";
				}
			}
			else
			{
				ConvertToChar = "";
			}
			return ConvertToChar;
		}

		// Token: 0x06000A9B RID: 2715 RVA: 0x00073850 File Offset: 0x00071C50
		public static string ChucHao(string d)
		{
			bool flag = Strings.Len(d) != 2;
			string tmp;
			if (flag)
			{
				tmp = "Error";
			}
			else
			{
				string left = Strings.Mid(d, 1, 1);
				flag = (Operators.CompareString(left, "0", false) == 0);
				if (flag)
				{
					tmp = " " + mdlMoneyToChar.DonVi(Strings.Mid(d, 2, 1));
				}
				else
				{
					flag = (Operators.CompareString(left, "1", false) == 0);
					if (flag)
					{
						bool flag2 = Operators.CompareString(Strings.Mid(d, 2, 1), "0", false) == 0;
						if (flag2)
						{
							tmp = "mu?i ";
						}
						else
						{
							flag2 = (Operators.CompareString(Strings.Mid(d, 2, 1), "5", false) == 0);
							if (flag2)
							{
								tmp = "lam ";
							}
							else
							{
								tmp = "mu?i " + mdlMoneyToChar.DonVi(Strings.Mid(d, 2, 1));
							}
						}
					}
					else
					{
						bool flag3;
						if (Operators.CompareString(left, "2", false) != 0 && Operators.CompareString(left, "3", false) != 0)
						{
							if (Operators.CompareString(left, "4", false) != 0)
							{
								if (Operators.CompareString(left, "5", false) != 0)
								{
									if (Operators.CompareString(left, "6", false) != 0)
									{
										if (Operators.CompareString(left, "7", false) != 0)
										{
											if (Operators.CompareString(left, "8", false) != 0)
											{
												if (Operators.CompareString(left, "9", false) != 0)
												{
													flag3 = false;
													goto IL_15E;
												}
											}
										}
									}
								}
							}
						}
						flag3 = true;
						IL_15E:
						bool flag2 = flag3;
						if (flag2)
						{
							flag = (Operators.CompareString(Strings.Mid(d, 2, 1), "0", false) == 0);
							if (flag)
							{
								tmp = mdlMoneyToChar.DonVi(Strings.Mid(d, 1, 1)) + "muoi ";
							}
							else
							{
								flag2 = (Operators.CompareString(Strings.Mid(d, 2, 1), "1", false) == 0);
								if (flag2)
								{
									tmp = mdlMoneyToChar.DonVi(Strings.Mid(d, 1, 1)) + "muoi m?t ";
								}
								else
								{
									flag2 = (Operators.CompareString(Strings.Mid(d, 2, 1), "4", false) == 0);
									if (flag2)
									{
										tmp = mdlMoneyToChar.DonVi(Strings.Mid(d, 1, 1)) + "muoi tu ";
									}
									else
									{
										flag2 = (Operators.CompareString(Strings.Mid(d, 2, 1), "5", false) == 0);
										if (flag2)
										{
											tmp = mdlMoneyToChar.DonVi(Strings.Mid(d, 1, 1)) + "muoi nam ";
										}
										else
										{
											tmp = mdlMoneyToChar.DonVi(Strings.Mid(d, 1, 1)) + "muoi " + mdlMoneyToChar.DonVi(Strings.Mid(d, 2, 1));
										}
									}
								}
							}
						}
					}
				}
			}
			return tmp;
		}

		// Token: 0x06000A9C RID: 2716 RVA: 0x00073AD0 File Offset: 0x00071ED0
		public static string DonVi(string d)
		{
			int tmp = Strings.Len(d);
			bool flag = tmp == 0;
			string DonVi;
			if (flag)
			{
				DonVi = " ";
			}
			else
			{
				string left = Strings.Mid(d, 1, 1);
				flag = (Operators.CompareString(left, "0", false) == 0);
				if (flag)
				{
					DonVi = "không ";
				}
				else
				{
					flag = (Operators.CompareString(left, "1", false) == 0);
					if (flag)
					{
						DonVi = "m?t ";
					}
					else
					{
						flag = (Operators.CompareString(left, "2", false) == 0);
						if (flag)
						{
							DonVi = "hai ";
						}
						else
						{
							flag = (Operators.CompareString(left, "3", false) == 0);
							if (flag)
							{
								DonVi = "ba ";
							}
							else
							{
								flag = (Operators.CompareString(left, "4", false) == 0);
								if (flag)
								{
									DonVi = "b?n ";
								}
								else
								{
									flag = (Operators.CompareString(left, "5", false) == 0);
									if (flag)
									{
										DonVi = "nam ";
									}
									else
									{
										flag = (Operators.CompareString(left, "6", false) == 0);
										if (flag)
										{
											DonVi = "sáu ";
										}
										else
										{
											flag = (Operators.CompareString(left, "7", false) == 0);
											if (flag)
											{
												DonVi = "b?y ";
											}
											else
											{
												flag = (Operators.CompareString(left, "8", false) == 0);
												if (flag)
												{
													DonVi = "tám ";
												}
												else
												{
													flag = (Operators.CompareString(left, "9", false) == 0);
													if (flag)
													{
														DonVi = "chín ";
													}
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
			return DonVi;
		}

		// Token: 0x06000A9D RID: 2717 RVA: 0x00073C38 File Offset: 0x00072038
		public static string Chuc(string d)
		{
			bool flag = Strings.Len(d) != 2;
			string tmp;
			if (flag)
			{
				tmp = "Error";
			}
			else
			{
				string left = Strings.Mid(d, 1, 1);
				flag = (Operators.CompareString(left, "1", false) == 0);
				if (flag)
				{
					bool flag2 = Operators.CompareString(Strings.Mid(d, 2, 1), "0", false) == 0;
					if (flag2)
					{
						tmp = "mu?i ";
					}
					else
					{
						flag2 = (Operators.CompareString(Strings.Mid(d, 2, 1), "5", false) == 0);
						if (flag2)
						{
							tmp = "mu?i lam ";
						}
						else
						{
							tmp = "mu?i " + mdlMoneyToChar.DonVi(Strings.Mid(d, 2, 1));
						}
					}
				}
				else
				{
					bool flag3;
					if (Operators.CompareString(left, "2", false) != 0 && Operators.CompareString(left, "3", false) != 0)
					{
						if (Operators.CompareString(left, "4", false) != 0)
						{
							if (Operators.CompareString(left, "5", false) != 0)
							{
								if (Operators.CompareString(left, "6", false) != 0)
								{
									if (Operators.CompareString(left, "7", false) != 0)
									{
										if (Operators.CompareString(left, "8", false) != 0)
										{
											if (Operators.CompareString(left, "9", false) != 0)
											{
												flag3 = false;
												goto IL_12C;
											}
										}
									}
								}
							}
						}
					}
					flag3 = true;
					IL_12C:
					bool flag2 = flag3;
					if (flag2)
					{
						flag = (Operators.CompareString(Strings.Mid(d, 2, 1), "0", false) == 0);
						if (flag)
						{
							tmp = mdlMoneyToChar.DonVi(Strings.Mid(d, 1, 1)) + "muoi ";
						}
						else
						{
							flag2 = (Operators.CompareString(Strings.Mid(d, 2, 1), "1", false) == 0);
							if (flag2)
							{
								tmp = mdlMoneyToChar.DonVi(Strings.Mid(d, 1, 1)) + "muoi m?t ";
							}
							else
							{
								flag2 = (Operators.CompareString(Strings.Mid(d, 2, 1), "4", false) == 0);
								if (flag2)
								{
									tmp = mdlMoneyToChar.DonVi(Strings.Mid(d, 1, 1)) + "muoi tu ";
								}
								else
								{
									flag2 = (Operators.CompareString(Strings.Mid(d, 2, 1), "5", false) == 0);
									if (flag2)
									{
										tmp = mdlMoneyToChar.DonVi(Strings.Mid(d, 1, 1)) + "muoi nam ";
									}
									else
									{
										tmp = mdlMoneyToChar.DonVi(Strings.Mid(d, 1, 1)) + "muoi " + mdlMoneyToChar.DonVi(Strings.Mid(d, 2, 1));
									}
								}
							}
						}
					}
				}
			}
			return tmp;
		}

		// Token: 0x06000A9E RID: 2718 RVA: 0x00073E84 File Offset: 0x00072284
		public static string Tram(string d)
		{
			string d2 = Strings.Mid(d, 1, 1);
			string d3 = Strings.Mid(d, 2, 1);
			string d4 = Strings.Mid(d, 3, 1);
			bool flag = Strings.Len(d) != 3;
			string Tram;
			if (!flag)
			{
				string left = d3;
				flag = (Operators.CompareString(left, "0", false) == 0);
				string tmp;
				if (flag)
				{
					bool flag2 = Operators.CompareString(d4, "0", false) == 0;
					if (flag2)
					{
						tmp = mdlMoneyToChar.DonVi(d2) + "tram  ";
					}
					else
					{
						flag2 = (Operators.CompareString(d4, "1", false) == 0);
						if (flag2)
						{
							tmp = mdlMoneyToChar.DonVi(d2) + "tram linh m?t ";
						}
						else
						{
							flag2 = (Operators.CompareString(d4, "4", false) == 0);
							if (flag2)
							{
								tmp = mdlMoneyToChar.DonVi(d2) + "tram linh tu ";
							}
							else
							{
								flag2 = (Operators.CompareString(d4, "5", false) == 0);
								if (flag2)
								{
									tmp = mdlMoneyToChar.DonVi(d2) + "tram linh nam ";
								}
								else
								{
									tmp = mdlMoneyToChar.DonVi(d2) + "tram linh " + mdlMoneyToChar.DonVi(d4);
								}
							}
						}
					}
				}
				else
				{
					bool flag2 = Operators.CompareString(left, "1", false) == 0;
					if (flag2)
					{
						flag = (Operators.CompareString(d4, "0", false) == 0);
						if (flag)
						{
							tmp = mdlMoneyToChar.DonVi(d2) + "tram mu?i ";
						}
						else
						{
							tmp = mdlMoneyToChar.DonVi(d2) + "tram " + mdlMoneyToChar.Chuc(d3 + d4);
						}
					}
					else
					{
						bool flag3;
						if (Operators.CompareString(left, "2", false) != 0 && Operators.CompareString(left, "3", false) != 0)
						{
							if (Operators.CompareString(left, "4", false) != 0)
							{
								if (Operators.CompareString(left, "5", false) != 0)
								{
									if (Operators.CompareString(left, "6", false) != 0)
									{
										if (Operators.CompareString(left, "7", false) != 0)
										{
											if (Operators.CompareString(left, "8", false) != 0)
											{
												if (Operators.CompareString(left, "9", false) != 0)
												{
													flag3 = false;
													goto IL_216;
												}
											}
										}
									}
								}
							}
						}
						flag3 = true;
						IL_216:
						flag2 = flag3;
						if (flag2)
						{
							tmp = mdlMoneyToChar.DonVi(d2) + "tram " + mdlMoneyToChar.Chuc(d3 + d4);
						}
					}
				}
				Tram = tmp;
			}
			return Tram;
		}

		// Token: 0x06000A9F RID: 2719 RVA: 0x000740D4 File Offset: 0x000724D4
		public static string Nghin(string d)
		{
			int dai = Strings.Len(d);
			checked
			{
				int ln = dai - 3;
				string s = Strings.Mid(d, 1, ln);
				string s2 = Strings.Mid(d, ln + 1, 3);
				bool flag = Operators.CompareString(s2, "000", false) == 0;
				string tmp;
				if (flag)
				{
					tmp = "nghìn ";
				}
				else
				{
					tmp = "nghìn " + mdlMoneyToChar.Tram(s2);
				}
				string tmp2;
				switch (Strings.Len(s))
				{
				case 1:
					tmp2 = mdlMoneyToChar.DonVi(s) + tmp;
					break;
				case 2:
					tmp2 = mdlMoneyToChar.Chuc(s) + tmp;
					break;
				case 3:
					tmp2 = mdlMoneyToChar.Tram(s) + tmp;
					break;
				}
				return tmp2;
			}
		}

		// Token: 0x06000AA0 RID: 2720 RVA: 0x00074190 File Offset: 0x00072590
		public static string Trieu(string d)
		{
			int dai = Strings.Len(d);
			checked
			{
				int ln = dai - 6;
				string s = Strings.Mid(d, 1, ln);
				string s2 = Strings.Mid(d, ln + 1, 6);
				bool flag = Operators.CompareString(s2, "000000", false) == 0;
				string tmp;
				if (flag)
				{
					tmp = "tri?u ";
				}
				else
				{
					tmp = "tri?u " + mdlMoneyToChar.Nghin(s2);
				}
				string tmp2;
				switch (Strings.Len(s))
				{
				case 1:
					tmp2 = mdlMoneyToChar.DonVi(s) + tmp;
					break;
				case 2:
					tmp2 = mdlMoneyToChar.Chuc(s) + tmp;
					break;
				case 3:
					tmp2 = mdlMoneyToChar.Tram(s) + tmp;
					break;
				}
				return tmp2;
			}
		}

		// Token: 0x06000AA1 RID: 2721 RVA: 0x0007424C File Offset: 0x0007264C
		public static string Ti(string d)
		{
			int dai = Strings.Len(d);
			checked
			{
				int ln = dai - 9;
				string s = Strings.Mid(d, 1, ln);
				string s2 = Strings.Mid(d, ln + 1, 9);
				bool flag = Operators.CompareString(s2, "000000000", false) == 0;
				string tmp;
				if (flag)
				{
					tmp = "t? ";
				}
				else
				{
					tmp = "t? " + mdlMoneyToChar.Trieu(s2);
				}
				string tmp2;
				switch (Strings.Len(s))
				{
				case 1:
					tmp2 = mdlMoneyToChar.DonVi(s) + tmp;
					break;
				case 2:
					tmp2 = mdlMoneyToChar.Chuc(s) + tmp;
					break;
				case 3:
					tmp2 = mdlMoneyToChar.Tram(s) + tmp;
					break;
				case 4:
					tmp2 = mdlMoneyToChar.Trieu(s) + tmp;
					break;
				}
				return tmp2;
			}
		}

		// Token: 0x06000AA2 RID: 2722 RVA: 0x00074320 File Offset: 0x00072720
		private static string NumToString(decimal nNumber)
		{
			bool flag = decimal.Compare(nNumber, 0m) < 0;
			bool bNegative;
			if (flag)
			{
				bNegative = true;
			}
			nNumber = Math.Abs(Conversion.Int(nNumber));
			flag = (decimal.Compare(nNumber, 1000m) < 0);
			bool flag2;
			string NumToString;
			if (flag)
			{
				flag2 = (Convert.ToInt64(nNumber) / 100L > 0L);
				bool bHundred;
				if (flag2)
				{
					NumToString = NumToString + mdlMoneyToChar.NumToString(new decimal(Convert.ToInt64(nNumber) / 100L)) + " HUNDRED";
					bHundred = true;
				}
				nNumber = decimal.Subtract(nNumber, new decimal(checked(Convert.ToInt64(nNumber) / 100L * 100L)));
				bool bNoFirstDigit = false;
				long num = Convert.ToInt64(nNumber) / 10L;
				if (num <= 9L && num >= 0L)
				{
					switch ((int)num)
					{
					case 0:
					{
						decimal d = decimal.Remainder(nNumber, 10m);
						flag2 = (decimal.Compare(d, 0m) == 0);
						if (flag2)
						{
							flag = !bHundred;
							if (flag)
							{
								NumToString += " ZERO";
							}
						}
						else
						{
							flag2 = (decimal.Compare(d, 1m) == 0);
							if (flag2)
							{
								NumToString += " ONE";
							}
							else
							{
								flag2 = (decimal.Compare(d, 2m) == 0);
								if (flag2)
								{
									NumToString += " TWO";
								}
								else
								{
									flag2 = (decimal.Compare(d, 3m) == 0);
									if (flag2)
									{
										NumToString += " THREE";
									}
									else
									{
										flag2 = (decimal.Compare(d, 4m) == 0);
										if (flag2)
										{
											NumToString += " FOUR";
										}
										else
										{
											flag2 = (decimal.Compare(d, 5m) == 0);
											if (flag2)
											{
												NumToString += " FIVE";
											}
											else
											{
												flag2 = (decimal.Compare(d, 6m) == 0);
												if (flag2)
												{
													NumToString += " SIX";
												}
												else
												{
													flag2 = (decimal.Compare(d, 7m) == 0);
													if (flag2)
													{
														NumToString += " SEVEN";
													}
													else
													{
														flag2 = (decimal.Compare(d, 8m) == 0);
														if (flag2)
														{
															NumToString += " EIGHT";
														}
														else
														{
															flag2 = (decimal.Compare(d, 9m) == 0);
															if (flag2)
															{
																NumToString += " NINE";
															}
														}
													}
												}
											}
										}
									}
								}
							}
						}
						bNoFirstDigit = true;
						break;
					}
					case 1:
					{
						decimal d2 = decimal.Remainder(nNumber, 10m);
						flag2 = (decimal.Compare(d2, 0m) == 0);
						if (flag2)
						{
							NumToString += " TEN";
						}
						else
						{
							flag2 = (decimal.Compare(d2, 1m) == 0);
							if (flag2)
							{
								NumToString += " ELEVEN";
							}
							else
							{
								flag2 = (decimal.Compare(d2, 2m) == 0);
								if (flag2)
								{
									NumToString += " TWELVE";
								}
								else
								{
									flag2 = (decimal.Compare(d2, 3m) == 0);
									if (flag2)
									{
										NumToString += " THIRTEEN";
									}
									else
									{
										flag2 = (decimal.Compare(d2, 4m) == 0);
										if (flag2)
										{
											NumToString += " FOURTEEN";
										}
										else
										{
											flag2 = (decimal.Compare(d2, 5m) == 0);
											if (flag2)
											{
												NumToString += " FIFTEEN";
											}
											else
											{
												flag2 = (decimal.Compare(d2, 6m) == 0);
												if (flag2)
												{
													NumToString += " SIXTEEN";
												}
												else
												{
													flag2 = (decimal.Compare(d2, 7m) == 0);
													if (flag2)
													{
														NumToString += " SEVENTEEN";
													}
													else
													{
														flag2 = (decimal.Compare(d2, 8m) == 0);
														if (flag2)
														{
															NumToString += " EIGHTEEN";
														}
														else
														{
															flag2 = (decimal.Compare(d2, 9m) == 0);
															if (flag2)
															{
																NumToString += " NINETEEN";
															}
														}
													}
												}
											}
										}
									}
								}
							}
						}
						bNoFirstDigit = true;
						break;
					}
					case 2:
						NumToString += " TWENTY";
						break;
					case 3:
						NumToString += " THIRTY";
						break;
					case 4:
						NumToString += " FORTY";
						break;
					case 5:
						NumToString += " FIFTY";
						break;
					case 6:
						NumToString += " SIXTY";
						break;
					case 7:
						NumToString += " SEVENTY";
						break;
					case 8:
						NumToString += " EIGHTY";
						break;
					case 9:
						NumToString += " NINETY";
						break;
					}
				}
				flag2 = !bNoFirstDigit;
				if (flag2)
				{
					flag = (decimal.Compare(decimal.Remainder(nNumber, 10m), 0m) != 0);
					if (flag)
					{
						NumToString = NumToString + "-" + Strings.Mid(mdlMoneyToChar.NumToString(decimal.Remainder(nNumber, 10m)), 2);
					}
				}
			}
			else
			{
				string nTemp = Conversions.ToString(1000000000000.0);
				while (Conversions.ToDouble(nTemp) >= 1.0)
				{
					flag2 = (Convert.ToDouble(nNumber) >= Conversions.ToDouble(nTemp));
					if (flag2)
					{
						NumToString += mdlMoneyToChar.NumToString(new decimal(Conversion.Int(Convert.ToDouble(nNumber) / Conversions.ToDouble(nTemp))));
						double num2 = Conversion.Int(Math.Log(Conversions.ToDouble(nTemp)) / Math.Log(10.0) + 0.5);
						flag2 = (num2 == 12.0);
						if (flag2)
						{
							NumToString += " TRILLION";
						}
						else
						{
							flag2 = (num2 == 9.0);
							if (flag2)
							{
								NumToString += " BILLION";
							}
							else
							{
								flag2 = (num2 == 6.0);
								if (flag2)
								{
									NumToString += " MILLION";
								}
								else
								{
									flag2 = (num2 == 3.0);
									if (flag2)
									{
										NumToString += " THOUSAND";
									}
								}
							}
						}
						nNumber = new decimal(Convert.ToDouble(nNumber) - Conversion.Int(Convert.ToDouble(nNumber) / Conversions.ToDouble(nTemp)) * Conversions.ToDouble(nTemp));
					}
					nTemp = Conversions.ToString(Conversions.ToDouble(nTemp) / 1000.0);
				}
			}
			flag2 = bNegative;
			if (flag2)
			{
				NumToString = " NEGATIVE" + NumToString;
			}
			return NumToString;
		}

		// Token: 0x06000AA3 RID: 2723 RVA: 0x000749D4 File Offset: 0x00072DD4
		public static string DollarToString(decimal nAmount)
		{
			decimal nDollar = Conversion.Int(nAmount);
			decimal nCent = decimal.Remainder(decimal.Multiply(Math.Abs(nAmount), 100m), 100m);
			string DollarToString = mdlMoneyToChar.NumToString(nDollar) + " US DOLLARS";
			bool flag = decimal.Compare(Math.Abs(nDollar), 1m) != 0;
			if (flag)
			{
				DollarToString += "S";
			}
			DollarToString = DollarToString + " AND" + mdlMoneyToChar.NumToString(nCent) + " CENT";
			flag = (decimal.Compare(Math.Abs(nCent), 1m) != 0);
			if (flag)
			{
				DollarToString += "S";
			}
			return DollarToString;
		}

		// Token: 0x06000AA4 RID: 2724 RVA: 0x00074A84 File Offset: 0x00072E84
		public static string DollarToString2(decimal nAmount)
		{
			decimal nDollar = Conversion.Int(nAmount);
			return mdlMoneyToChar.NumToString(nDollar) + " VND";
		}

		// Token: 0x06000AA5 RID: 2725 RVA: 0x00074AAC File Offset: 0x00072EAC
		public static string VNDToENG(decimal nAmount)
		{
			decimal nDollar = Conversion.Int(nAmount);
			string VNDToENG = mdlMoneyToChar.NumToString(nDollar);
			bool flag = decimal.Compare(Math.Abs(nDollar), 1m) != 0;
			if (flag)
			{
				VNDToENG += "S";
			}
			return VNDToENG + " VND";
		}
	}
}
