using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using Microsoft.VisualBasic;

namespace CommonLibrary
{
	// Token: 0x02000004 RID: 4
	public class globalModule
	{
		// Token: 0x06000019 RID: 25 RVA: 0x00003160 File Offset: 0x00001360
		public static string sGetName(string pv_sTableName, string FieldToTake, string pv_sFieldName, int pv_ID)
		{
			string result;
			try
			{
				SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(string.Concat(new object[]
				{
					"SELECT ",
					FieldToTake,
					" FROM ",
					pv_sTableName,
					" WHERE ",
					pv_sFieldName,
					"=",
					pv_ID
				}), globalModule.SqlConn);
				DataTable dataTable = new DataTable();
				sqlDataAdapter.Fill(dataTable);
				if (dataTable.Rows.Count > 0)
				{
					result = Utility.sDbnull(dataTable.Rows[0][FieldToTake]);
				}
				else
				{
					result = "";
				}
			}
			catch (Exception ex)
			{
				result = "";
			}
			return result;
		}

		// Token: 0x0600001A RID: 26 RVA: 0x0000322C File Offset: 0x0000142C
		public static DateTime getSysDate()
		{
			DateTime result;
			try
			{
				SqlDataAdapter sqlDataAdapter = new SqlDataAdapter("SELECT GETDATE()", globalModule.SqlConn);
				DataTable dataTable = new DataTable();
				sqlDataAdapter.Fill(dataTable);
				result = Convert.ToDateTime(dataTable.Rows[0][0]);
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi lấy thời gian của hệ thống");
				result = DateTime.Now;
			}
			return result;
		}

		// Token: 0x0600001B RID: 27 RVA: 0x0000329C File Offset: 0x0000149C
		public static string sGetFieldValue(string pv_sTableName, string pv_sFieldName, string pv_sCondition)
		{
			string result;
			try
			{
				SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(string.Concat(new string[]
				{
					"SELECT ",
					pv_sFieldName,
					" FROM ",
					pv_sTableName,
					" WHERE ",
					pv_sCondition
				}), globalModule.SqlConn);
				DataTable dataTable = new DataTable();
				sqlDataAdapter.Fill(dataTable);
				if (dataTable.Rows.Count > 0)
				{
					result = Utility.sDbnull(dataTable.Rows[0][0]);
				}
				else
				{
					result = "";
				}
			}
			catch (Exception ex)
			{
				result = "";
			}
			return result;
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00003354 File Offset: 0x00001554
		public static DataRow drGetDatarow(string pv_sTableName, string pv_sFieldName, string pv_sCondition)
		{
			DataRow result;
			try
			{
				SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(string.Concat(new string[]
				{
					"SELECT ",
					pv_sFieldName,
					" FROM ",
					pv_sTableName,
					" WHERE ",
					pv_sCondition
				}), globalModule.SqlConn);
				DataTable dataTable = new DataTable();
				sqlDataAdapter.Fill(dataTable);
				if (dataTable.Rows.Count > 0)
				{
					result = dataTable.Rows[0];
				}
				else
				{
					result = null;
				}
			}
			catch (Exception ex)
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600001D RID: 29 RVA: 0x000033FC File Offset: 0x000015FC
		public static void FillComboBox(DataSet pv_ds, string sDisplaymember, string sValueMember, ComboBox pv_oCboBox)
		{
			try
			{
				pv_oCboBox.DataSource = null;
				pv_oCboBox.DataSource = pv_ds.Tables[0].DefaultView;
				pv_oCboBox.DisplayMember = sDisplaymember;
				pv_oCboBox.ValueMember = sValueMember;
				if (pv_oCboBox.Items.Count > 0)
				{
					pv_oCboBox.SelectedIndex = 0;
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00003478 File Offset: 0x00001678
		public static void FillComboBox(DataSet pv_ds, ComboBox pv_oCboBox)
		{
			try
			{
				pv_oCboBox.DataSource = null;
				pv_oCboBox.DataSource = pv_ds.Tables[0].DefaultView;
				pv_oCboBox.DisplayMember = "SNAME";
				pv_oCboBox.ValueMember = "ID";
				if (pv_oCboBox.Items.Count > 0)
				{
					pv_oCboBox.SelectedIndex = 0;
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0600001F RID: 31 RVA: 0x000034FC File Offset: 0x000016FC
		public static void FillComboBoxNoUsingValueMember(DataSet pv_ds, ComboBox pv_oCboBox)
		{
			try
			{
				pv_oCboBox.Items.Clear();
				foreach (object obj in pv_ds.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					pv_oCboBox.Items.Add(dataRow["ID"] + "-" + dataRow["sName"]);
				}
				if (pv_oCboBox.Items.Count > 0)
				{
					pv_oCboBox.SelectedIndex = 0;
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000020 RID: 32 RVA: 0x000035D8 File Offset: 0x000017D8
		public static void FillComboBoxNoUsingValueMember(DataSet pv_ds, ComboBox pv_oCboBox, string FirstItem)
		{
			try
			{
				pv_oCboBox.Items.Clear();
				pv_oCboBox.Items.Add(FirstItem);
				foreach (object obj in pv_ds.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					pv_oCboBox.Items.Add(dataRow["ID"] + "-" + dataRow["sName"]);
				}
				if (pv_oCboBox.Items.Count > 0)
				{
					pv_oCboBox.SelectedIndex = 0;
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000021 RID: 33 RVA: 0x000036C0 File Offset: 0x000018C0
		public static void FillComboBoxHavingOrderData(DataSet pv_ds, ComboBox pv_oCboBox, string sDisplaymember, string sValueMember, string OrderExpression)
		{
			try
			{
				pv_oCboBox.Items.Clear();
				pv_oCboBox.DataSource = null;
				pv_ds.Tables[0].DefaultView.Sort = OrderExpression;
				pv_oCboBox.DataSource = pv_ds.Tables[0].DefaultView;
				pv_oCboBox.DisplayMember = sDisplaymember;
				pv_oCboBox.ValueMember = sValueMember;
				if (pv_oCboBox.Items.Count > 0)
				{
					pv_oCboBox.SelectedIndex = 0;
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00003760 File Offset: 0x00001960
		public static void FillComboBox(string pv_sTableName, string sDisplaymember, string sValueMember, ComboBox pv_oCboBox)
		{
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter("SELECT * FROM " + pv_sTableName, globalModule.SqlConn);
			DataTable dataTable = new DataTable();
			try
			{
				sqlDataAdapter.Fill(dataTable);
				pv_oCboBox.Items.Clear();
				pv_oCboBox.DataSource = null;
				pv_oCboBox.DataSource = dataTable.DefaultView;
				pv_oCboBox.DisplayMember = sDisplaymember;
				pv_oCboBox.ValueMember = sValueMember;
				if (pv_oCboBox.Items.Count > 0)
				{
					pv_oCboBox.SelectedIndex = 0;
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00003800 File Offset: 0x00001A00
		public static void FillComboBoxNoUsingValueMember(string pv_sTableName, string sDisplaymember, string sValueMember, ComboBox pv_oCboBox, string FirstItem)
		{
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter("SELECT * FROM " + pv_sTableName, globalModule.SqlConn);
			DataTable dataTable = new DataTable();
			try
			{
				sqlDataAdapter.Fill(dataTable);
				pv_oCboBox.Items.Clear();
				pv_oCboBox.Items.Add(FirstItem);
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					pv_oCboBox.Items.Add(dataRow[sValueMember] + "-" + dataRow[sDisplaymember]);
				}
				if (pv_oCboBox.Items.Count > 0)
				{
					pv_oCboBox.SelectedIndex = 0;
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00003904 File Offset: 0x00001B04
		public static void FillComboBoxNoUsingValueMember(string pv_sTableName, string sDisplaymember, string sValueMember, ComboBox pv_oCboBox)
		{
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter("SELECT * FROM " + pv_sTableName, globalModule.SqlConn);
			DataTable dataTable = new DataTable();
			try
			{
				sqlDataAdapter.Fill(dataTable);
				pv_oCboBox.Items.Clear();
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					pv_oCboBox.Items.Add(dataRow[sValueMember] + "-" + dataRow[sDisplaymember]);
				}
				if (pv_oCboBox.Items.Count > 0)
				{
					pv_oCboBox.SelectedIndex = 0;
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000025 RID: 37 RVA: 0x000039FC File Offset: 0x00001BFC
		public static void FillComboBox(string pv_sTableName, ComboBox pv_oCboBox)
		{
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter("SELECT * FROM " + pv_sTableName + " ORDER BY intSTT ASC", globalModule.SqlConn);
			DataTable dataTable = new DataTable();
			try
			{
				sqlDataAdapter.Fill(dataTable);
				pv_oCboBox.Items.Clear();
				pv_oCboBox.DataSource = null;
				pv_oCboBox.DataSource = dataTable.DefaultView;
				pv_oCboBox.DisplayMember = "SNAME";
				pv_oCboBox.ValueMember = "ID";
				if (pv_oCboBox.Items.Count > 0)
				{
					pv_oCboBox.SelectedIndex = 0;
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00003AA8 File Offset: 0x00001CA8
		public static int getNextMaxID(string pv_sFieldName, string pv_sTableName)
		{
			DataTable dataTable = new DataTable();
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter("SELECT MAX(" + pv_sFieldName + ") FROM " + pv_sTableName, globalModule.SqlConn);
			int result;
			try
			{
				sqlDataAdapter.Fill(dataTable);
				if (dataTable.Rows.Count > 0)
				{
					result = (Information.IsDBNull(dataTable.Rows[0][0]) ? 1 : Utility.Int32Dbnull(dataTable.Rows[0][0])) + 1;
				}
				else
				{
					result = 1;
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
				result = 1;
			}
			return result;
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00003B5C File Offset: 0x00001D5C
		public static int getCurrentMaxID(string pv_sFieldName, string pv_sTableName)
		{
			DataTable dataTable = new DataTable();
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter("SELECT MAX(" + pv_sFieldName + ") FROM " + pv_sTableName, globalModule.SqlConn);
			int result;
			try
			{
				sqlDataAdapter.Fill(dataTable);
				if (dataTable.Rows.Count > 0)
				{
					result = (Information.IsDBNull(dataTable.Rows[0][0]) ? 1 : Utility.Int32Dbnull(dataTable.Rows[0][0]));
				}
				else
				{
					result = 1;
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
				result = 1;
			}
			return result;
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00003C0C File Offset: 0x00001E0C
		public static double dblgetExchangeRate(int pv_MoneyID, string pv_sMoneyName)
		{
			SqlDataAdapter sqlDataAdapter;
			if (pv_MoneyID != -1)
			{
				sqlDataAdapter = new SqlDataAdapter("SELECT fRate FROM TBL_MONEYUNIT WHERE ID=" + pv_MoneyID, globalModule.SqlConn);
			}
			else
			{
				sqlDataAdapter = new SqlDataAdapter("SELECT fRate FROM TBL_MONEYUNIT WHERE sName=N'" + pv_sMoneyName + "'", globalModule.SqlConn);
			}
			DataSet dataSet = new DataSet();
			double result;
			try
			{
				sqlDataAdapter.Fill(dataSet, "TBL_MONEYUNIT");
				if (dataSet.Tables[0].Rows.Count > 0)
				{
					result = (double)dataSet.Tables[0].Rows[0][0];
				}
				else
				{
					result = 0.0;
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
				result = 0.0;
			}
			return result;
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00003CF8 File Offset: 0x00001EF8
		public static bool bIsExisted(string pv_sTableName, string pv_sFieldName, object pv_objValue, bool pv_bIsDigit)
		{
			bool result;
			try
			{
				SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(string.Concat(new string[]
				{
					"SELECT * FROM ",
					pv_sTableName,
					" WHERE ",
					pv_sFieldName,
					globalModule.sGetCondition(pv_objValue, pv_bIsDigit)
				}), globalModule.SqlConn);
				DataSet dataSet = new DataSet();
				sqlDataAdapter.Fill(dataSet, pv_sTableName);
				if (dataSet.Tables[0].Rows.Count > 0)
				{
					result = true;
				}
				else
				{
					result = false;
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
				result = false;
			}
			return result;
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00003DA8 File Offset: 0x00001FA8
		public static bool bIsExisted(string pv_sTableName, string sCondition)
		{
			bool result;
			try
			{
				SqlDataAdapter sqlDataAdapter = new SqlDataAdapter("SELECT 1 FROM " + pv_sTableName + " WHERE " + sCondition, globalModule.SqlConn);
				DataSet dataSet = new DataSet();
				sqlDataAdapter.Fill(dataSet, pv_sTableName);
				if (dataSet.Tables[0].Rows.Count > 0)
				{
					result = true;
				}
				else
				{
					result = false;
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
				result = false;
			}
			return result;
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00003E34 File Offset: 0x00002034
		public static string sGetCondition(object pv_objValue, bool pv_bIsDigit)
		{
			string result;
			if (pv_bIsDigit)
			{
				result = " =" + Utility.Int32Dbnull(pv_objValue);
			}
			else
			{
				result = " =N'" + Utility.sDbnull(pv_objValue) + "'";
			}
			return result;
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00003E80 File Offset: 0x00002080
		public static string findFirstCharacter(string yymmdd)
		{
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter("select max(Left(RegNo+'0',1)) from TBL_REGSERVICE where RIGHT('000'+REGNO,3)<='999' AND RIGHT(LEFT(REGNO+'0000000',7),6)='" + yymmdd + "'", globalModule.SqlConn);
			DataTable dataTable = new DataTable();
			string result;
			try
			{
				sqlDataAdapter.Fill(dataTable);
				if (dataTable.Rows.Count > 0)
				{
					if (Information.IsDBNull(dataTable.Rows[0][0]))
					{
						result = "A";
					}
					else if (Strings.InStr("ABCDEFGHIJKNMLOPQSRTVWZX", Utility.sDbnull(dataTable.Rows[0][0]), CompareMethod.Text) > 0)
					{
						result = globalModule.CharacterFound(Utility.sDbnull(dataTable.Rows[0][0]), Utility.sDbnull(dataTable.Rows[0][0]) + yymmdd);
					}
					else
					{
						result = "A";
					}
				}
				else
				{
					result = "A";
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
				result = "A";
			}
			return result;
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00003FA4 File Offset: 0x000021A4
		private static string CharacterFound(string C, string CYYMMDD)
		{
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter("select 1 from TBL_REGSERVICE where RIGHT('000'+REGNO,3)='999' AND LEFT(REGNO+'0000000',7)='" + CYYMMDD + "'", globalModule.SqlConn);
			DataTable dataTable = new DataTable();
			string result;
			try
			{
				sqlDataAdapter.Fill(dataTable);
				if (dataTable.Rows.Count > 0)
				{
					string[] array = "A,B,C,D,E,F,G,H,I,J,K,N,M,L,O,P,Q,S,R,T,V,W,X,Y,Z".Split(new char[]
					{
						','
					});
					int num = 0;
					for (int i = 0; i <= array.GetLength(0) - 1; i++)
					{
						if (array[i] == C)
						{
							num = i;
							break;
						}
					}
					if (num < array.GetLength(0) - 1)
					{
						result = array[num + 1];
					}
					else
					{
						Utility.ShowMsg("Hệ thống sinh mã đã đạt tới giới hạn trong ngày Z_YYMMDD_999\r\nBạn cần phải xem lại hệ thống trước khi tiếp tục sử dụng chương trình.");
						result = "-A";
					}
				}
				else
				{
					result = C;
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
				result = C;
			}
			return result;
		}

		// Token: 0x0600002E RID: 46 RVA: 0x000040B4 File Offset: 0x000022B4
		public static object GetFieldValue(string pv_sTableName, string pv_sFieldName, string pv_sCondition)
		{
			string selectCommandText = string.Concat(new string[]
			{
				"SELECT ",
				pv_sFieldName,
				" FROM ",
				pv_sTableName,
				" WHERE ",
				pv_sCondition
			});
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, globalModule.SqlConn);
			DataTable dataTable = new DataTable();
			object result;
			try
			{
				sqlDataAdapter.Fill(dataTable);
				if (dataTable.Rows.Count > 0)
				{
					result = dataTable.Rows[0][0];
				}
				else
				{
					result = null;
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
				result = null;
			}
			return result;
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00004178 File Offset: 0x00002378
		public static DataRow[] ArrGetFieldValue(string pv_sTableName, string pv_sFieldName, string pv_sCondition)
		{
			string selectCommandText = string.Concat(new string[]
			{
				"SELECT ",
				pv_sFieldName,
				" FROM ",
				pv_sTableName,
				" WHERE ",
				pv_sCondition
			});
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, globalModule.SqlConn);
			DataTable dataTable = new DataTable();
			DataRow[] result;
			try
			{
				sqlDataAdapter.Fill(dataTable);
				if (dataTable.Rows.Count > 0)
				{
					result = dataTable.Select("1=1");
				}
				else
				{
					result = null;
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
				result = null;
			}
			return result;
		}

		// Token: 0x04000014 RID: 20
		public static SqlConnection SqlConn;

		// Token: 0x04000015 RID: 21
		public static string Branch_ID = "DVC";

		// Token: 0x04000016 RID: 22
		public static string Branch_Name = "DVC";

		// Token: 0x04000017 RID: 23
		public static string ParentBranch_Name = "Lĩnh Nam";

		// Token: 0x04000018 RID: 24
		public static bool IsAdminLogin = false;

		// Token: 0x04000019 RID: 25
		public static string Branch_Address = "Hà Nội";

		// Token: 0x0400001A RID: 26
		public static string Branch_Phone = "0904 648006";

		// Token: 0x0400001B RID: 27
		public static string Branch_Email = "trangdm@daosen.com.vn";

		// Token: 0x0400001C RID: 28
		public static string Branch_Website = "www.daosen.com.vn";

		// Token: 0x0400001D RID: 29
		public static string UserName = "";

		// Token: 0x0400001E RID: 30
		public static int gv_intCurrMonth;

		// Token: 0x0400001F RID: 31
		public static int gv_intCurrYear;

		// Token: 0x04000020 RID: 32
		public static string DisplayLanguage = "VN";

		// Token: 0x04000021 RID: 33
		public static string gv_sFormat = "### ### ### ### ###.##";

		// Token: 0x04000022 RID: 34
		public static string gv_sAnnouce = "Thông báo";

		// Token: 0x04000023 RID: 35
		public static DataGridView CurrDtGridView;

		// Token: 0x04000024 RID: 36
		public static ArrayList gv_arrKeySearch = new ArrayList();

		// Token: 0x04000025 RID: 37
		public static bool gv_bCrptHasCached = false;

		// Token: 0x04000026 RID: 38
		public static bool IsAdmin = false;

		// Token: 0x04000027 RID: 39
		public static DateTime SysDate = DateTime.Now;

		// Token: 0x04000028 RID: 40
		public static int gv_intServiceType_ID = -1;

		// Token: 0x04000029 RID: 41
		public static string gv_sStaffName = "";

		// Token: 0x0400002A RID: 42
		public static int gv_StaffID = -1;

		// Token: 0x0400002B RID: 43
		public static int AnnounceTime = 10;

		// Token: 0x0400002C RID: 44
		public static int CheckByService = 0;

		// Token: 0x0400002D RID: 45
		public static string PaymentList = "";

		// Token: 0x0400002E RID: 46
		public static string ServiceList = "";
	}
}
