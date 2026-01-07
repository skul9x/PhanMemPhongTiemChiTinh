using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using Microsoft.VisualBasic;

namespace VNS.Libs
{
	// Token: 0x02000068 RID: 104
	public class objHisLink
	{
		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x060005B5 RID: 1461 RVA: 0x0001C894 File Offset: 0x0001AA94
		// (set) Token: 0x060005B6 RID: 1462 RVA: 0x0001C8AB File Offset: 0x0001AAAB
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

		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x060005B7 RID: 1463 RVA: 0x0001C8B4 File Offset: 0x0001AAB4
		// (set) Token: 0x060005B8 RID: 1464 RVA: 0x0001C8CB File Offset: 0x0001AACB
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

		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x060005B9 RID: 1465 RVA: 0x0001C8D4 File Offset: 0x0001AAD4
		// (set) Token: 0x060005BA RID: 1466 RVA: 0x0001C8EB File Offset: 0x0001AAEB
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

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x060005BB RID: 1467 RVA: 0x0001C8F4 File Offset: 0x0001AAF4
		// (set) Token: 0x060005BC RID: 1468 RVA: 0x0001C90B File Offset: 0x0001AB0B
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

		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x060005BD RID: 1469 RVA: 0x0001C914 File Offset: 0x0001AB14
		// (set) Token: 0x060005BE RID: 1470 RVA: 0x0001C92B File Offset: 0x0001AB2B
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

		// Token: 0x040002FA RID: 762
		private static short ServiceType_ID = -1;

		// Token: 0x040002FB RID: 763
		private static short Service_ID = -1;

		// Token: 0x040002FC RID: 764
		private static short ObjectType_ID = -1;

		// Token: 0x040002FD RID: 765
		private static bool b_Sended = false;

		// Token: 0x040002FE RID: 766
		private static long l_AssignInfo = 0L;

		// Token: 0x02000069 RID: 105
		public static class DataBinding
		{
			// Token: 0x060005C1 RID: 1473 RVA: 0x0001C960 File Offset: 0x0001AB60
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

			// Token: 0x060005C2 RID: 1474 RVA: 0x0001C9EC File Offset: 0x0001ABEC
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

			// Token: 0x060005C3 RID: 1475 RVA: 0x0001CABC File Offset: 0x0001ACBC
			public static string ConvertDate(DateTime str)
			{
				return str.ToString("dd/MM/yyyy");
			}

			// Token: 0x060005C4 RID: 1476 RVA: 0x0001CADC File Offset: 0x0001ACDC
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

			// Token: 0x060005C5 RID: 1477 RVA: 0x0001CB74 File Offset: 0x0001AD74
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

			// Token: 0x060005C6 RID: 1478 RVA: 0x0001CC40 File Offset: 0x0001AE40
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

			// Token: 0x060005C7 RID: 1479 RVA: 0x0001CD64 File Offset: 0x0001AF64
			public static void BindData(Control control, object data)
			{
				objHisLink.DataBinding.BindData(control, data, null, null);
			}

			// Token: 0x060005C8 RID: 1480 RVA: 0x0001CD74 File Offset: 0x0001AF74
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

		// Token: 0x0200006A RID: 106
		public class MoneyByLetter
		{
			// Token: 0x060005C9 RID: 1481 RVA: 0x0001CDB4 File Offset: 0x0001AFB4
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

			// Token: 0x060005CA RID: 1482 RVA: 0x0001D100 File Offset: 0x0001B300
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

			// Token: 0x060005CB RID: 1483 RVA: 0x0001D3EC File Offset: 0x0001B5EC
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

			// Token: 0x060005CC RID: 1484 RVA: 0x0001D698 File Offset: 0x0001B898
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

			// Token: 0x060005CD RID: 1485 RVA: 0x0001D940 File Offset: 0x0001BB40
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

			// Token: 0x060005CE RID: 1486 RVA: 0x0001DAB0 File Offset: 0x0001BCB0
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

			// Token: 0x060005CF RID: 1487 RVA: 0x0001DD2C File Offset: 0x0001BF2C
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

			// Token: 0x060005D0 RID: 1488 RVA: 0x0001DFA4 File Offset: 0x0001C1A4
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

			// Token: 0x060005D1 RID: 1489 RVA: 0x0001E22C File Offset: 0x0001C42C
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

			// Token: 0x060005D2 RID: 1490 RVA: 0x0001E724 File Offset: 0x0001C924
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

			// Token: 0x060005D3 RID: 1491 RVA: 0x0001E7F8 File Offset: 0x0001C9F8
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

			// Token: 0x060005D4 RID: 1492 RVA: 0x0001E8BC File Offset: 0x0001CABC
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

			// Token: 0x060005D5 RID: 1493 RVA: 0x0001E990 File Offset: 0x0001CB90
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

			// Token: 0x060005D6 RID: 1494 RVA: 0x0001EA64 File Offset: 0x0001CC64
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

			// Token: 0x060005D7 RID: 1495 RVA: 0x0001EB58 File Offset: 0x0001CD58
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

		// Token: 0x0200006B RID: 107
		public interface IDataBoundable
		{
			// Token: 0x170001B5 RID: 437
			// (get) Token: 0x060005D9 RID: 1497
			// (set) Token: 0x060005DA RID: 1498
			object DataSource { get; set; }

			// Token: 0x060005DB RID: 1499
			void DataBind();
		}
	}
}
