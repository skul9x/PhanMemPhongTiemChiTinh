using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using Microsoft.VisualBasic;

namespace VNS.Libs
{
	// Token: 0x02000033 RID: 51
	public class objHisLink
	{
		// Token: 0x1700000D RID: 13
		// (get) Token: 0x060001A9 RID: 425 RVA: 0x00010E68 File Offset: 0x0000F068
		// (set) Token: 0x060001AA RID: 426 RVA: 0x00010E7F File Offset: 0x0000F07F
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
		// (get) Token: 0x060001AB RID: 427 RVA: 0x00010E88 File Offset: 0x0000F088
		// (set) Token: 0x060001AC RID: 428 RVA: 0x00010E9F File Offset: 0x0000F09F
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
		// (get) Token: 0x060001AD RID: 429 RVA: 0x00010EA8 File Offset: 0x0000F0A8
		// (set) Token: 0x060001AE RID: 430 RVA: 0x00010EBF File Offset: 0x0000F0BF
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
		// (get) Token: 0x060001AF RID: 431 RVA: 0x00010EC8 File Offset: 0x0000F0C8
		// (set) Token: 0x060001B0 RID: 432 RVA: 0x00010EDF File Offset: 0x0000F0DF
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
		// (get) Token: 0x060001B1 RID: 433 RVA: 0x00010EE8 File Offset: 0x0000F0E8
		// (set) Token: 0x060001B2 RID: 434 RVA: 0x00010EFF File Offset: 0x0000F0FF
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

		// Token: 0x040000DC RID: 220
		private static short ServiceType_ID = -1;

		// Token: 0x040000DD RID: 221
		private static short Service_ID = -1;

		// Token: 0x040000DE RID: 222
		private static short ObjectType_ID = -1;

		// Token: 0x040000DF RID: 223
		private static bool b_Sended = false;

		// Token: 0x040000E0 RID: 224
		private static long l_AssignInfo = 0L;

		// Token: 0x02000034 RID: 52
		public static class DataBinding
		{
			// Token: 0x060001B5 RID: 437 RVA: 0x00010F34 File Offset: 0x0000F134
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

			// Token: 0x060001B6 RID: 438 RVA: 0x00010FC0 File Offset: 0x0000F1C0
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

			// Token: 0x060001B7 RID: 439 RVA: 0x00011090 File Offset: 0x0000F290
			public static string ConvertDate(DateTime str)
			{
				return str.ToString("dd/MM/yyyy");
			}

			// Token: 0x060001B8 RID: 440 RVA: 0x000110B0 File Offset: 0x0000F2B0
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

			// Token: 0x060001B9 RID: 441 RVA: 0x00011148 File Offset: 0x0000F348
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

			// Token: 0x060001BA RID: 442 RVA: 0x00011214 File Offset: 0x0000F414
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

			// Token: 0x060001BB RID: 443 RVA: 0x00011338 File Offset: 0x0000F538
			public static void BindData(Control control, object data)
			{
				objHisLink.DataBinding.BindData(control, data, null, null);
			}

			// Token: 0x060001BC RID: 444 RVA: 0x00011348 File Offset: 0x0000F548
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

		// Token: 0x02000035 RID: 53
		public class MoneyByLetter
		{
			// Token: 0x060001BD RID: 445 RVA: 0x00011388 File Offset: 0x0000F588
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

			// Token: 0x060001BE RID: 446 RVA: 0x000116D4 File Offset: 0x0000F8D4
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

			// Token: 0x060001BF RID: 447 RVA: 0x000119C0 File Offset: 0x0000FBC0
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

			// Token: 0x060001C0 RID: 448 RVA: 0x00011C6C File Offset: 0x0000FE6C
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

			// Token: 0x060001C1 RID: 449 RVA: 0x00011F14 File Offset: 0x00010114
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

			// Token: 0x060001C2 RID: 450 RVA: 0x00012084 File Offset: 0x00010284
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

			// Token: 0x060001C3 RID: 451 RVA: 0x00012300 File Offset: 0x00010500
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

			// Token: 0x060001C4 RID: 452 RVA: 0x00012578 File Offset: 0x00010778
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

			// Token: 0x060001C5 RID: 453 RVA: 0x00012800 File Offset: 0x00010A00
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

			// Token: 0x060001C6 RID: 454 RVA: 0x00012CF8 File Offset: 0x00010EF8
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

			// Token: 0x060001C7 RID: 455 RVA: 0x00012DCC File Offset: 0x00010FCC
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

			// Token: 0x060001C8 RID: 456 RVA: 0x00012E90 File Offset: 0x00011090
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

			// Token: 0x060001C9 RID: 457 RVA: 0x00012F64 File Offset: 0x00011164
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

			// Token: 0x060001CA RID: 458 RVA: 0x00013038 File Offset: 0x00011238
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

			// Token: 0x060001CB RID: 459 RVA: 0x0001312C File Offset: 0x0001132C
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

		// Token: 0x02000036 RID: 54
		public interface IDataBoundable
		{
			// Token: 0x17000012 RID: 18
			// (get) Token: 0x060001CD RID: 461
			// (set) Token: 0x060001CE RID: 462
			object DataSource { get; set; }

			// Token: 0x060001CF RID: 463
			void DataBind();
		}
	}
}
