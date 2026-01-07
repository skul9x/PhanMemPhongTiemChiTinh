using System;
using Microsoft.VisualBasic;

namespace VNS.Libs
{
	// Token: 0x02000066 RID: 102
	public class MoneyByLetter
	{
		// Token: 0x0600059E RID: 1438 RVA: 0x0001A520 File Offset: 0x00018720
		public string sMoneyToLetter(string strNumber)
		{
			string result;
			if (!Utility.IsNumeric(strNumber))
			{
				result = "Số tiền phải là chữ số. Đề nghị bạn kiểm tra lại";
			}
			else
			{
				strNumber = Convert.ToInt64(Convert.ToDouble(strNumber)).ToString();
				string text = null;
				string str = "";
				bool flag = false;
				if (Strings.Left(strNumber, 1) == "-")
				{
					flag = true;
					strNumber = strNumber.Substring(1);
				}
				bool flag2 = false;
				string text2 = "";
				string text3 = "";
				if (strNumber == "")
				{
					result = "";
				}
				else
				{
					if (Strings.Trim(strNumber) != "")
					{
						for (int i = 0; i <= Strings.Len(strNumber); i++)
						{
							if (Strings.Right(Strings.Left(strNumber, i), 1) == ".")
							{
								flag2 = true;
								text2 = Strings.Left(strNumber, i - 1);
								text3 = Strings.Right(strNumber, Strings.Len(strNumber) - i);
								text3 += "0";
								text3 = Strings.Left(text3, 2);
								break;
							}
						}
						if (!flag2)
						{
							text2 = Strings.Trim(strNumber);
						}
						switch (Strings.Len(text2))
						{
						case 0:
							str = " ";
							break;
						case 1:
							str = this.DonVi(text2);
							break;
						case 2:
							str = this.Chuc(text2);
							break;
						case 3:
							str = this.Tram(text2);
							break;
						case 4:
						case 5:
						case 6:
							str = this.Nghin(text2);
							break;
						case 7:
						case 8:
						case 9:
							str = this.Trieu(text2);
							break;
						case 10:
						case 11:
						case 12:
						case 13:
						case 14:
						case 15:
						case 16:
							str = this.Ti(text2);
							break;
						}
						int num = Strings.Len(Strings.Trim(str));
						text = Strings.UCase(Strings.Mid(Strings.Trim(str), 1, 1)) + Strings.Mid(Strings.Trim(str), 2, num - 1) + " đồng";
						text = text.Replace(" không trăm  nghìn", "");
						text = text.Replace(" không trăm  triệu", "");
						text = text.Replace("  ", " ");
						if (text3 != "")
						{
							int i = Convert.ToInt32(text3);
							int num2 = Strings.Len(text3);
							if (num2 > 0)
							{
								switch (num2)
								{
								case 1:
									str = this.DonVi(text3);
									break;
								case 2:
									str = this.ChucHao(text3);
									break;
								}
								num = Strings.Len(Strings.Trim(str));
								text = string.Concat(new string[]
								{
									text,
									" ",
									Strings.LCase(Strings.Mid(Strings.Trim(str), 1, 1)),
									Strings.Mid(Strings.Trim(str), 2, num - 1),
									" xu"
								});
							}
						}
					}
					if (flag)
					{
						text = "Âm " + text;
					}
					result = text.Replace("không xu", "");
				}
			}
			return result;
		}

		// Token: 0x0600059F RID: 1439 RVA: 0x0001A86C File Offset: 0x00018A6C
		public string MoneyByLetterShort(string strNumber, int muc)
		{
			string text = null;
			string str = "";
			if (Strings.Left(strNumber, 1) == "-")
			{
				strNumber = strNumber.Substring(1);
			}
			bool flag = false;
			string text2 = "";
			string text3 = "";
			string result;
			if (strNumber == "")
			{
				result = "";
			}
			else
			{
				if (Strings.Trim(strNumber) != "")
				{
					for (int i = 0; i <= Strings.Len(strNumber); i++)
					{
						if (Strings.Right(Strings.Left(strNumber, i), 1) == ".")
						{
							flag = true;
							text2 = Strings.Left(strNumber, i - 1);
							text3 = Strings.Right(strNumber, Strings.Len(strNumber) - i);
							text3 += "0";
							text3 = Strings.Left(text3, 2);
							break;
						}
					}
					if (!flag)
					{
						text2 = Strings.Trim(strNumber);
					}
					switch (Strings.Len(text2))
					{
					case 0:
						str = " ";
						break;
					case 1:
						str = this.DonVi(text2);
						break;
					case 2:
						str = this.ChucShort(text2);
						break;
					case 3:
						str = this.TramShort(text2, muc);
						break;
					case 4:
					case 5:
					case 6:
						str = this.NghinShort(text2, muc);
						break;
					case 7:
					case 8:
					case 9:
						str = this.TrieuShort(text2, muc);
						break;
					case 10:
					case 11:
					case 12:
						str = this.TiShort(text2, muc);
						break;
					}
					int num = Strings.Len(Strings.Trim(str));
					text = Strings.UCase(Strings.Mid(Strings.Trim(str), 1, 1)) + Strings.Mid(Strings.Trim(str), 2, num - 1) + " đồng";
					text = text.Replace("  ", " ");
					text = text.Replace(" không trăm nghìn", "");
					text = text.Replace(" không trăm triệu", "");
					if (text3 != "")
					{
						int i = Convert.ToInt32(text3);
						int num2 = Strings.Len(text3);
						if (num2 > 0)
						{
							switch (num2)
							{
							case 1:
								str = this.DonVi(text3);
								break;
							case 2:
								str = this.ChucHaoShort(text3);
								break;
							}
							num = Strings.Len(Strings.Trim(str));
							text = string.Concat(new string[]
							{
								text,
								" ",
								Strings.LCase(Strings.Mid(Strings.Trim(str), 1, 1)),
								Strings.Mid(Strings.Trim(str), 2, num - 1),
								" xu"
							});
						}
					}
				}
				result = text;
			}
			return result;
		}

		// Token: 0x060005A0 RID: 1440 RVA: 0x0001AB58 File Offset: 0x00018D58
		private string ChucHao(string d)
		{
			string result = "";
			if (Strings.Len(d) != 2)
			{
				result = "Error";
			}
			else
			{
				string text = Strings.Mid(d, 1, 1);
				switch (text)
				{
				case "0":
					result = " " + this.DonVi(Strings.Mid(d, 2, 1));
					break;
				case "1":
					if (Strings.Mid(d, 2, 1) == "0")
					{
						result = "mười ";
					}
					else if (Strings.Mid(d, 2, 1) == "5")
					{
						result = "lăm ";
					}
					else
					{
						result = "mười " + this.DonVi(Strings.Mid(d, 2, 1));
					}
					break;
				case "2":
				case "3":
				case "4":
				case "5":
				case "6":
				case "7":
				case "8":
				case "9":
					if (Strings.Mid(d, 2, 1) == "0")
					{
						result = this.DonVi(Strings.Mid(d, 1, 1)) + "mươi ";
					}
					else if (Strings.Mid(d, 2, 1) == "1")
					{
						result = this.DonVi(Strings.Mid(d, 1, 1)) + "mươi mốt ";
					}
					else if (Strings.Mid(d, 2, 1) == "4")
					{
						result = this.DonVi(Strings.Mid(d, 1, 1)) + "mươi tư ";
					}
					else if (Strings.Mid(d, 2, 1) == "5")
					{
						result = this.DonVi(Strings.Mid(d, 1, 1)) + "mươi lăm ";
					}
					else
					{
						result = this.DonVi(Strings.Mid(d, 1, 1)) + "mươi " + this.DonVi(Strings.Mid(d, 2, 1));
					}
					break;
				}
			}
			return result;
		}

		// Token: 0x060005A1 RID: 1441 RVA: 0x0001AE04 File Offset: 0x00019004
		private string ChucHaoShort(string d)
		{
			string result = "";
			if (Strings.Len(d) != 2)
			{
				result = "Error";
			}
			else
			{
				string text = Strings.Mid(d, 1, 1);
				switch (text)
				{
				case "0":
					result = " " + this.DonVi(Strings.Mid(d, 2, 1));
					break;
				case "1":
					if (Strings.Mid(d, 2, 1) == "0")
					{
						result = "mười ";
					}
					else if (Strings.Mid(d, 2, 1) == "5")
					{
						result = "lăm ";
					}
					else
					{
						result = "mười " + this.DonVi(Strings.Mid(d, 2, 1));
					}
					break;
				case "2":
				case "3":
				case "4":
				case "5":
				case "6":
				case "7":
				case "8":
				case "9":
					if (Strings.Mid(d, 2, 1) == "0")
					{
						result = this.DonVi(Strings.Mid(d, 1, 1)) + "mươi ";
					}
					else if (Strings.Mid(d, 2, 1) == "1")
					{
						result = this.DonVi(Strings.Mid(d, 1, 1)) + "mốt ";
					}
					else if (Strings.Mid(d, 2, 1) == "4")
					{
						result = this.DonVi(Strings.Mid(d, 1, 1)) + "tư ";
					}
					else if (Strings.Mid(d, 2, 1) == "5")
					{
						result = this.DonVi(Strings.Mid(d, 1, 1)) + "lăm ";
					}
					else
					{
						result = this.DonVi(Strings.Mid(d, 1, 1)) + this.DonVi(Strings.Mid(d, 2, 1));
					}
					break;
				}
			}
			return result;
		}

		// Token: 0x060005A2 RID: 1442 RVA: 0x0001B0AC File Offset: 0x000192AC
		private string DonVi(string d)
		{
			string result = null;
			int num = Strings.Len(d);
			if (num == 0)
			{
				result = " ";
			}
			else
			{
				string text = Strings.Mid(d, 1, 1);
				switch (text)
				{
				case "0":
					result = "không ";
					break;
				case "1":
					result = "một ";
					break;
				case "2":
					result = "hai ";
					break;
				case "3":
					result = "ba ";
					break;
				case "4":
					result = "bốn ";
					break;
				case "5":
					result = "năm ";
					break;
				case "6":
					result = "sáu ";
					break;
				case "7":
					result = "bảy ";
					break;
				case "8":
					result = "tám ";
					break;
				case "9":
					result = "chín ";
					break;
				}
			}
			return result;
		}

		// Token: 0x060005A3 RID: 1443 RVA: 0x0001B21C File Offset: 0x0001941C
		private string Chuc(string d)
		{
			string result = "";
			if (Strings.Len(d) != 2)
			{
				result = "Error";
			}
			else
			{
				string text = Strings.Mid(d, 1, 1);
				switch (text)
				{
				case "1":
					if (Strings.Mid(d, 2, 1) == "0")
					{
						result = "mười ";
					}
					else if (Strings.Mid(d, 2, 1) == "5")
					{
						result = "mười lăm ";
					}
					else
					{
						result = "mười " + this.DonVi(Strings.Mid(d, 2, 1));
					}
					break;
				case "2":
				case "3":
				case "4":
				case "5":
				case "6":
				case "7":
				case "8":
				case "9":
					if (Strings.Mid(d, 2, 1) == "0")
					{
						result = this.DonVi(Strings.Mid(d, 1, 1)) + "mươi ";
					}
					else if (Strings.Mid(d, 2, 1) == "1")
					{
						result = this.DonVi(Strings.Mid(d, 1, 1)) + "mươi mốt ";
					}
					else if (Strings.Mid(d, 2, 1) == "4")
					{
						result = this.DonVi(Strings.Mid(d, 1, 1)) + "mươi tư ";
					}
					else if (Strings.Mid(d, 2, 1) == "5")
					{
						result = this.DonVi(Strings.Mid(d, 1, 1)) + "mươi lăm ";
					}
					else
					{
						result = this.DonVi(Strings.Mid(d, 1, 1)) + "mươi " + this.DonVi(Strings.Mid(d, 2, 1));
					}
					break;
				}
			}
			return result;
		}

		// Token: 0x060005A4 RID: 1444 RVA: 0x0001B498 File Offset: 0x00019698
		private string ChucShort(string d)
		{
			string result = "";
			if (Strings.Len(d) != 2)
			{
				result = "Error";
			}
			else
			{
				string text = Strings.Mid(d, 1, 1);
				switch (text)
				{
				case "1":
					if (Strings.Mid(d, 2, 1) == "0")
					{
						result = "mười ";
					}
					else if (Strings.Mid(d, 2, 1) == "5")
					{
						result = "mười lăm ";
					}
					else
					{
						result = "mười " + this.DonVi(Strings.Mid(d, 2, 1));
					}
					break;
				case "2":
				case "3":
				case "4":
				case "5":
				case "6":
				case "7":
				case "8":
				case "9":
					if (Strings.Mid(d, 2, 1) == "0")
					{
						result = this.DonVi(Strings.Mid(d, 1, 1)) + "mươi ";
					}
					else if (Strings.Mid(d, 2, 1) == "1")
					{
						result = this.DonVi(Strings.Mid(d, 1, 1)) + "mốt ";
					}
					else if (Strings.Mid(d, 2, 1) == "4")
					{
						result = this.DonVi(Strings.Mid(d, 1, 1)) + "tư ";
					}
					else if (Strings.Mid(d, 2, 1) == "5")
					{
						result = this.DonVi(Strings.Mid(d, 1, 1)) + "lăm ";
					}
					else
					{
						result = this.DonVi(Strings.Mid(d, 1, 1)) + this.DonVi(Strings.Mid(d, 2, 1));
					}
					break;
				}
			}
			return result;
		}

		// Token: 0x060005A5 RID: 1445 RVA: 0x0001B710 File Offset: 0x00019910
		private string Tram(string d)
		{
			string result = null;
			string text = "";
			string d2 = Strings.Mid(d, 1, 1);
			string text2 = Strings.Mid(d, 2, 1);
			string text3 = Strings.Mid(d, 3, 1);
			if (Strings.Len(d) == 3)
			{
				string text4 = text2;
				switch (text4)
				{
				case "0":
					if (text3 == "0")
					{
						text = this.DonVi(d2) + "trăm  ";
					}
					else if (text3 == "1")
					{
						text = this.DonVi(d2) + "trăm linh một ";
					}
					else if (text3 == "4")
					{
						text = this.DonVi(d2) + "trăm linh tư ";
					}
					else if (text3 == "5")
					{
						text = this.DonVi(d2) + "trăm linh năm ";
					}
					else
					{
						text = this.DonVi(d2) + "trăm linh " + this.DonVi(text3);
					}
					break;
				case "1":
					if (text3 == "0")
					{
						text = this.DonVi(d2) + "trăm mười ";
					}
					else
					{
						text = this.DonVi(d2) + "trăm " + this.Chuc(text2 + text3);
					}
					break;
				case "2":
				case "3":
				case "4":
				case "5":
				case "6":
				case "7":
				case "8":
				case "9":
					text = this.DonVi(d2) + "trăm " + this.Chuc(text2 + text3);
					break;
				}
				result = text;
			}
			return result;
		}

		// Token: 0x060005A6 RID: 1446 RVA: 0x0001B998 File Offset: 0x00019B98
		private string TramShort(string d, int muc)
		{
			string result = null;
			string text = "";
			if (muc == 2)
			{
				string d2 = Strings.Mid(d, 1, 1);
				string text2 = Strings.Mid(d, 2, 1);
				string text3 = Strings.Mid(d, 3, 1);
				if (Strings.Len(d) == 3)
				{
					string text4 = text2;
					switch (text4)
					{
					case "0":
						if (text3 == "0")
						{
							text = this.DonVi(d2) + "trăm  ";
						}
						else if (text3 == "1")
						{
							text = this.DonVi(d2) + "linh một ";
						}
						else if (text3 == "4")
						{
							text = this.DonVi(d2) + "linh tư ";
						}
						else if (text3 == "5")
						{
							text = this.DonVi(d2) + "linh năm ";
						}
						else
						{
							text = this.DonVi(d2) + "linh " + this.DonVi(text3);
						}
						break;
					case "1":
						if (text3 == "0")
						{
							text = this.DonVi(d2) + "trăm mười ";
						}
						else
						{
							text = this.DonVi(d2) + this.ChucShort(text2 + text3);
						}
						break;
					case "2":
					case "3":
					case "4":
					case "5":
					case "6":
					case "7":
					case "8":
					case "9":
						text = this.DonVi(d2) + this.ChucShort(text2 + text3);
						break;
					}
					result = text;
				}
			}
			else
			{
				string d2 = Strings.Mid(d, 1, 1);
				string text2 = Strings.Mid(d, 2, 1);
				string text3 = Strings.Mid(d, 3, 1);
				if (Strings.Len(d) == 3)
				{
					string text4 = text2;
					switch (text4)
					{
					case "0":
						if (text3 == "0")
						{
							text = this.DonVi(d2) + "trăm  ";
						}
						else if (text3 == "1")
						{
							text = this.DonVi(d2) + "trăm linh một ";
						}
						else if (text3 == "4")
						{
							text = this.DonVi(d2) + "trăm linh tư ";
						}
						else if (text3 == "5")
						{
							text = this.DonVi(d2) + "trăm linh năm ";
						}
						else
						{
							text = this.DonVi(d2) + "trăm linh " + this.DonVi(text3);
						}
						break;
					case "1":
						if (text3 == "0")
						{
							text = this.DonVi(d2) + "trăm mười ";
						}
						else
						{
							text = this.DonVi(d2) + "trăm " + this.Chuc(text2 + text3);
						}
						break;
					case "2":
					case "3":
					case "4":
					case "5":
					case "6":
					case "7":
					case "8":
					case "9":
						text = this.DonVi(d2) + "trăm " + this.Chuc(text2 + text3);
						break;
					}
					result = text;
				}
			}
			return result;
		}

		// Token: 0x060005A7 RID: 1447 RVA: 0x0001BE90 File Offset: 0x0001A090
		private string Nghin(string d)
		{
			string result = "";
			int num = Strings.Len(d);
			int num2 = num - 3;
			string text = Strings.Mid(d, 1, num2);
			string text2 = Strings.Mid(d, num2 + 1, 3);
			string str;
			if (text2 == "000")
			{
				str = "nghìn ";
			}
			else
			{
				str = "nghìn " + this.Tram(text2);
			}
			switch (Strings.Len(text))
			{
			case 1:
				result = this.DonVi(text) + str;
				break;
			case 2:
				result = this.Chuc(text) + str;
				break;
			case 3:
				result = this.Tram(text) + str;
				break;
			}
			return result;
		}

		// Token: 0x060005A8 RID: 1448 RVA: 0x0001BF64 File Offset: 0x0001A164
		private string NghinShort(string d, int muc)
		{
			string result = "";
			int num = Strings.Len(d);
			int num2 = num - 3;
			string text = Strings.Mid(d, 1, num2);
			string text2 = Strings.Mid(d, num2 + 1, 3);
			string str;
			if (text2 == "000")
			{
				str = "nghìn ";
			}
			else
			{
				str = "nghìn " + this.TramShort(text2, muc);
			}
			switch (Strings.Len(text))
			{
			case 1:
				result = this.DonVi(text) + str;
				break;
			case 2:
				result = this.ChucShort(text) + str;
				break;
			case 3:
				result = this.TramShort(text, muc) + str;
				break;
			}
			return result;
		}

		// Token: 0x060005A9 RID: 1449 RVA: 0x0001C028 File Offset: 0x0001A228
		private string Trieu(string d)
		{
			string result = "";
			int num = Strings.Len(d);
			int num2 = num - 6;
			string text = Strings.Mid(d, 1, num2);
			string text2 = Strings.Mid(d, num2 + 1, 6);
			string str;
			if (text2 == "000000")
			{
				str = "triệu ";
			}
			else
			{
				str = "triệu " + this.Nghin(text2);
			}
			switch (Strings.Len(text))
			{
			case 1:
				result = this.DonVi(text) + str;
				break;
			case 2:
				result = this.Chuc(text) + str;
				break;
			case 3:
				result = this.Tram(text) + str;
				break;
			}
			return result;
		}

		// Token: 0x060005AA RID: 1450 RVA: 0x0001C0FC File Offset: 0x0001A2FC
		private string TrieuShort(string d, int muc)
		{
			string result = "";
			int num = Strings.Len(d);
			int num2 = num - 6;
			string text = Strings.Mid(d, 1, num2);
			string text2 = Strings.Mid(d, num2 + 1, 6);
			string str;
			if (text2 == "000000")
			{
				str = "triệu ";
			}
			else
			{
				str = "triệu " + this.NghinShort(text2, muc);
			}
			switch (Strings.Len(text))
			{
			case 1:
				result = this.DonVi(text) + str;
				break;
			case 2:
				result = this.ChucShort(text) + str;
				break;
			case 3:
				result = this.TramShort(text, muc) + str;
				break;
			}
			return result;
		}

		// Token: 0x060005AB RID: 1451 RVA: 0x0001C1D0 File Offset: 0x0001A3D0
		private string Ti(string d)
		{
			string result = "";
			int num = Strings.Len(d);
			int num2 = num - 9;
			string text = Strings.Mid(d, 1, num2);
			string text2 = Strings.Mid(d, num2 + 1, 9);
			string str;
			if (text2 == "000000000")
			{
				str = "tỷ ";
			}
			else
			{
				str = "tỷ " + this.Trieu(text2);
			}
			switch (Strings.Len(text))
			{
			case 1:
				result = this.DonVi(text) + str;
				break;
			case 2:
				result = this.Chuc(text) + str;
				break;
			case 3:
				result = this.Tram(text) + str;
				break;
			case 4:
				result = this.Nghin(text) + str;
				break;
			case 5:
				result = "(Số tiền quá lớn. Bạn cần xem lại đơn hàng)";
				break;
			}
			return result;
		}

		// Token: 0x060005AC RID: 1452 RVA: 0x0001C2C4 File Offset: 0x0001A4C4
		private string TiShort(string d, int muc)
		{
			string result = "";
			int num = Strings.Len(d);
			int num2 = num - 9;
			string text = Strings.Mid(d, 1, num2);
			string text2 = Strings.Mid(d, num2 + 1, 9);
			string str;
			if (text2 == "000000000")
			{
				str = "tỷ ";
			}
			else
			{
				str = "tỷ " + this.TrieuShort(text2, muc);
			}
			switch (Strings.Len(text))
			{
			case 1:
				result = this.DonVi(text) + str;
				break;
			case 2:
				result = this.ChucShort(text) + str;
				break;
			case 3:
				result = this.TramShort(text, muc) + str;
				break;
			case 4:
				result = this.TrieuShort(text, muc) + str;
				break;
			}
			return result;
		}
	}
}
