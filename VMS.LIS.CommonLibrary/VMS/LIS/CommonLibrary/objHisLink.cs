using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using Microsoft.VisualBasic;

namespace VMS.LIS.CommonLibrary
{
	// Token: 0x0200003A RID: 58
	public class objHisLink
	{
		// Token: 0x1700000D RID: 13
		// (get) Token: 0x060001CE RID: 462 RVA: 0x000108B8 File Offset: 0x0000EAB8
		// (set) Token: 0x060001CF RID: 463 RVA: 0x000108CF File Offset: 0x0000EACF
		public static short GetServiceType_ID
		{
			get
			{
				return objHisLink.ServiceType_ID;
			}
			set
			{
				objHisLink.ServiceType_ID = value;
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x060001D0 RID: 464 RVA: 0x000108D8 File Offset: 0x0000EAD8
		// (set) Token: 0x060001D1 RID: 465 RVA: 0x000108EF File Offset: 0x0000EAEF
		public static long GetAssignInfo_ID
		{
			get
			{
				return objHisLink.l_AssignInfo;
			}
			set
			{
				objHisLink.l_AssignInfo = value;
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x060001D2 RID: 466 RVA: 0x000108F8 File Offset: 0x0000EAF8
		// (set) Token: 0x060001D3 RID: 467 RVA: 0x0001090F File Offset: 0x0000EB0F
		public static bool GetStatusSended
		{
			get
			{
				return objHisLink.b_Sended;
			}
			set
			{
				objHisLink.b_Sended = value;
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x060001D4 RID: 468 RVA: 0x00010918 File Offset: 0x0000EB18
		// (set) Token: 0x060001D5 RID: 469 RVA: 0x0001092F File Offset: 0x0000EB2F
		public static short GetService_ID
		{
			get
			{
				return objHisLink.Service_ID;
			}
			set
			{
				objHisLink.Service_ID = value;
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x060001D6 RID: 470 RVA: 0x00010938 File Offset: 0x0000EB38
		// (set) Token: 0x060001D7 RID: 471 RVA: 0x0001094F File Offset: 0x0000EB4F
		public static short GetObjectType_ID
		{
			get
			{
				return objHisLink.ObjectType_ID;
			}
			set
			{
				objHisLink.ObjectType_ID = value;
			}
		}

		// Token: 0x040000B3 RID: 179
		private static short ServiceType_ID = -1;

		// Token: 0x040000B4 RID: 180
		private static short Service_ID = -1;

		// Token: 0x040000B5 RID: 181
		private static short ObjectType_ID = -1;

		// Token: 0x040000B6 RID: 182
		private static bool b_Sended = false;

		// Token: 0x040000B7 RID: 183
		private static long l_AssignInfo = 0L;

		// Token: 0x0200003B RID: 59
		public static class DataBinding
		{
			// Token: 0x060001DA RID: 474 RVA: 0x00010984 File Offset: 0x0000EB84
			public static void BindData(Control control, object data, string dataValueField, string dataTextField)
			{
				if (typeof(ListControl).IsInstanceOfType(control))
				{
					ListControl listControl = control as ListControl;
					if (listControl != null)
					{
						listControl.DataSource = data;
						listControl.ValueMember = dataValueField;
						listControl.DisplayMember = dataTextField;
					}
				}
				if (typeof(objHisLink.IDataBoundable).IsInstanceOfType(control))
				{
					objHisLink.IDataBoundable dataBoundable = control as objHisLink.IDataBoundable;
					if (dataBoundable != null)
					{
						dataBoundable.DataSource = data;
						dataBoundable.DataBind();
					}
				}
			}

			// Token: 0x060001DB RID: 475 RVA: 0x00010A10 File Offset: 0x0000EC10
			public static void BindDataCombox(Control control, object data, string dataValueField, string dataTextField)
			{
				if (typeof(ListControl).IsInstanceOfType(control))
				{
					ComboBox comboBox = control as ComboBox;
					DataTable dataTable = new DataTable();
					dataTable = (DataTable)data;
					DataRow dataRow = dataTable.NewRow();
					dataRow[dataTextField] = "--- Chọn ---";
					dataRow[dataValueField] = "-1";
					dataTable.Rows.InsertAt(dataRow, 0);
					if (comboBox != null)
					{
						comboBox.DataSource = dataTable;
						comboBox.ValueMember = dataValueField;
						comboBox.DisplayMember = dataTextField;
					}
				}
				if (typeof(objHisLink.IDataBoundable).IsInstanceOfType(control))
				{
					objHisLink.IDataBoundable dataBoundable = control as objHisLink.IDataBoundable;
					if (dataBoundable != null)
					{
						dataBoundable.DataSource = data;
						dataBoundable.DataBind();
					}
				}
			}

			// Token: 0x060001DC RID: 476 RVA: 0x00010AE0 File Offset: 0x0000ECE0
			public static string ConvertDate(DateTime str)
			{
				return str.ToString("dd/MM/yyyy");
			}

			// Token: 0x060001DD RID: 477 RVA: 0x00010B00 File Offset: 0x0000ED00
			public static bool IsCheckConnected(string strservers, string DbName, string users, string password)
			{
				string text = "";
				bool result = false;
				text = text + "packet size=4096;workstation id=" + strservers;
				text = text + ";data source=" + strservers;
				text = text + " ;persist security info=False;initial catalog=" + DbName;
				text = text + ";uid=" + users;
				text = text + ";pwd=" + password;
				SqlConnection sqlConnection = new SqlConnection(text);
				try
				{
					sqlConnection.Open();
					sqlConnection.Close();
					sqlConnection.Dispose();
					result = true;
				}
				catch
				{
					result = false;
				}
				return result;
			}

			// Token: 0x060001DE RID: 478 RVA: 0x00010B98 File Offset: 0x0000ED98
			public static void BindDataCombox(Control control, object data, string dataValueField, string dataTextField, string SelectItem)
			{
				if (typeof(ListControl).IsInstanceOfType(control))
				{
					ComboBox comboBox = control as ComboBox;
					DataTable dataTable = new DataTable();
					dataTable = (DataTable)data;
					DataRow dataRow = dataTable.NewRow();
					dataRow[dataTextField] = SelectItem;
					dataRow[dataValueField] = "-1";
					dataTable.Rows.InsertAt(dataRow, 0);
					if (comboBox != null)
					{
						comboBox.DataSource = dataTable;
						comboBox.ValueMember = dataValueField;
						comboBox.DisplayMember = dataTextField;
					}
				}
				if (typeof(objHisLink.IDataBoundable).IsInstanceOfType(control))
				{
					objHisLink.IDataBoundable dataBoundable = control as objHisLink.IDataBoundable;
					if (dataBoundable != null)
					{
						dataBoundable.DataSource = data;
						dataBoundable.DataBind();
					}
				}
			}

			// Token: 0x060001DF RID: 479 RVA: 0x00010C64 File Offset: 0x0000EE64
			public static void BindDataComboxDefaultView(Control control, object data, bool TrueDefaultView, string dataValueField, string dataTextField, string SelectItem)
			{
				if (TrueDefaultView)
				{
					if (typeof(ListControl).IsInstanceOfType(control))
					{
						ComboBox comboBox = control as ComboBox;
						DataTable dataTable = new DataTable();
						dataTable = (DataTable)data;
						DataRow dataRow = dataTable.NewRow();
						dataRow[dataTextField] = SelectItem;
						dataRow[dataValueField] = "-1";
						dataTable.Rows.InsertAt(dataRow, 0);
						if (comboBox != null)
						{
							comboBox.DataSource = dataTable.DefaultView;
							comboBox.ValueMember = dataValueField;
							comboBox.DisplayMember = dataTextField;
						}
					}
				}
				else if (typeof(ListControl).IsInstanceOfType(control))
				{
					ComboBox comboBox = control as ComboBox;
					DataTable dataTable = new DataTable();
					dataTable = (DataTable)data;
					DataRow dataRow = dataTable.NewRow();
					dataRow[dataTextField] = "--- Chọn ---";
					dataRow[dataValueField] = "0";
					dataTable.Rows.InsertAt(dataRow, 0);
					if (comboBox != null)
					{
						comboBox.DataSource = dataTable;
						comboBox.ValueMember = dataValueField;
						comboBox.DisplayMember = dataTextField;
					}
				}
			}

			// Token: 0x060001E0 RID: 480 RVA: 0x00010D88 File Offset: 0x0000EF88
			public static void BindData(Control control, object data)
			{
				objHisLink.DataBinding.BindData(control, data, null, null);
			}

			// Token: 0x060001E1 RID: 481 RVA: 0x00010D98 File Offset: 0x0000EF98
			public static int GetValueFromCheckListBoxControl(object rowView, string displayValue)
			{
				int result = 0;
				if ((DataRowView)rowView != null)
				{
					result = (int)Convert.ToInt16(((DataRowView)rowView).Row[displayValue].ToString());
				}
				return result;
			}
		}

		// Token: 0x0200003C RID: 60
		public interface IDataBoundable
		{
			// Token: 0x17000012 RID: 18
			// (get) Token: 0x060001E2 RID: 482
			// (set) Token: 0x060001E3 RID: 483
			object DataSource { get; set; }

			// Token: 0x060001E4 RID: 484
			void DataBind();
		}

		// Token: 0x0200003D RID: 61
		public class MoneyByLetter
		{
			// Token: 0x060001E5 RID: 485 RVA: 0x00010DD8 File Offset: 0x0000EFD8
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

			// Token: 0x060001E6 RID: 486 RVA: 0x00011124 File Offset: 0x0000F324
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

			// Token: 0x060001E7 RID: 487 RVA: 0x00011410 File Offset: 0x0000F610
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

			// Token: 0x060001E8 RID: 488 RVA: 0x000116BC File Offset: 0x0000F8BC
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

			// Token: 0x060001E9 RID: 489 RVA: 0x00011964 File Offset: 0x0000FB64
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

			// Token: 0x060001EA RID: 490 RVA: 0x00011AD4 File Offset: 0x0000FCD4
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

			// Token: 0x060001EB RID: 491 RVA: 0x00011D50 File Offset: 0x0000FF50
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

			// Token: 0x060001EC RID: 492 RVA: 0x00011FC8 File Offset: 0x000101C8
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

			// Token: 0x060001ED RID: 493 RVA: 0x00012250 File Offset: 0x00010450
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

			// Token: 0x060001EE RID: 494 RVA: 0x00012748 File Offset: 0x00010948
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

			// Token: 0x060001EF RID: 495 RVA: 0x0001281C File Offset: 0x00010A1C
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

			// Token: 0x060001F0 RID: 496 RVA: 0x000128E0 File Offset: 0x00010AE0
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

			// Token: 0x060001F1 RID: 497 RVA: 0x000129B4 File Offset: 0x00010BB4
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

			// Token: 0x060001F2 RID: 498 RVA: 0x00012A88 File Offset: 0x00010C88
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

			// Token: 0x060001F3 RID: 499 RVA: 0x00012B7C File Offset: 0x00010D7C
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
}
