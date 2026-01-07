using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;
using VNS.Libs;

namespace VietBaIT.HISLink.SystemManagement
{
	// Token: 0x0200000E RID: 14
	public class clsUtility
	{
		// Token: 0x06000078 RID: 120 RVA: 0x00008520 File Offset: 0x00006920
		public clsUtility()
		{
			try
			{
				bool flag = !globalModule.gv_ConnectSuccess;
				if (flag)
				{
					globalModule.gv_ConnectSuccess = globalModule.InitializeConnection();
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000079 RID: 121 RVA: 0x00008570 File Offset: 0x00006970
		public bool CheckTable(string pv_sTableName, string pv_sCondition = "")
		{
			bool flag = Operators.CompareString(pv_sCondition, "", false) == 0;
			string sv_ssql;
			if (flag)
			{
				sv_ssql = "SELECT * FROM " + pv_sTableName;
			}
			else
			{
				sv_ssql = "SELECT * FROM " + pv_sTableName + " WHERE " + pv_sCondition;
			}
			bool CheckTable;
			try
			{
				SqlCommand sv_ocmd = new SqlCommand();
				SqlDataAdapter DA = new SqlDataAdapter(sv_ssql, globalVariables.SqlConn);
				DataSet DS = new DataSet();
				DA.Fill(DS, "Table0");
				flag = (DS.Tables[0].Rows.Count > 0);
				if (flag)
				{
					CheckTable = true;
				}
				else
				{
					CheckTable = false;
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi: " + ex.Message, globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
			return CheckTable;
		}

		// Token: 0x04000016 RID: 22
		private string mv_sSql;
	}
}
