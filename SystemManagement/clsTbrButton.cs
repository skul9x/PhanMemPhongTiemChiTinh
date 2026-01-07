using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using AppLogger;
using Microsoft.VisualBasic.CompilerServices;
using VNS.Libs;

namespace VietBaIT.HISLink.SystemManagement
{
	// Token: 0x0200000C RID: 12
	public class clsTbrButton
	{
		// Token: 0x0600004C RID: 76 RVA: 0x00006284 File Offset: 0x00004684
		public clsTbrButton()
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

		// Token: 0x0600004D RID: 77 RVA: 0x000062D4 File Offset: 0x000046D4
		public bool InsertButton(int pv_sSubID, string pv_sBranchID, string pv_sText, string pv_sIconPath, string pv_sDesc, string pv_sTTT, int pv_intRolePerformed, int pv_intOrder, string pv_sName, int pv_intStyle, string pv_sRoleName, int pv_intDisplayText)
		{
			bool flag = !this.bExistInsert(pv_sName);
			if (flag)
			{
				this.mv_sSql = string.Concat(new string[]
				{
					"INSERT INTO Sys_TOOLBARBUTTON VALUES(",
					Conversions.ToString(pv_sSubID),
					",",
					this.sUnicode(pv_sBranchID),
					",",
					this.sUnicode(pv_sText),
					",",
					this.sUnicode(pv_sIconPath),
					",",
					this.sUnicode(pv_sDesc),
					",",
					this.sUnicode(pv_sTTT),
					",",
					Conversions.ToString(pv_intRolePerformed),
					",",
					Conversions.ToString(pv_intOrder),
					",",
					this.sUnicode(pv_sName),
					",",
					Conversions.ToString(pv_intStyle),
					",",
					this.sUnicode(pv_sRoleName),
					",",
					Conversions.ToString(pv_intDisplayText),
					")"
				});
			}
			else
			{
				this.mv_sSql = string.Concat(new string[]
				{
					"UPDATE Sys_TOOLBARBUTTON SET  FP_intRoleID=",
					Conversions.ToString(pv_sSubID),
					",sText=",
					this.sUnicode(pv_sText),
					",sIconPath=",
					this.sUnicode(pv_sIconPath),
					",sDesc=",
					this.sUnicode(pv_sDesc),
					",sTTT=",
					this.sUnicode(pv_sTTT),
					",intRolePerformed=",
					Conversions.ToString(pv_intRolePerformed),
					",intOrder=",
					Conversions.ToString(pv_intOrder),
					",sName=",
					this.sUnicode(pv_sName),
					",intStyle=",
					Conversions.ToString(pv_intStyle),
					",sRoleName=",
					this.sUnicode(pv_sRoleName),
					",intDisplayText",
					Conversions.ToString(pv_intDisplayText),
					" WHERE sName=",
					this.sUnicode(pv_sName)
				});
			}
			bool InsertButton;
			try
			{
				SqlCommand sv_oCmd = new SqlCommand(this.mv_sSql, globalVariables.SqlConn);
				sv_oCmd.ExecuteNonQuery();
				InsertButton = true;
			}
			catch (Exception ex)
			{
				InsertButton = false;
			}
			return InsertButton;
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00006580 File Offset: 0x00004980
		private string sUnicode(string pv_sValue)
		{
			return "N'" + pv_sValue + "'";
		}

		// Token: 0x0600004F RID: 79 RVA: 0x000065A4 File Offset: 0x000049A4
		public DataSet dsGetButton(bool pv_bAllBtn = true)
		{
			DataSet sv_DS = new DataSet();
			if (pv_bAllBtn)
			{
				this.mv_sSql = "SELECT * FROM  Sys_TOOLBARBUTTON ";
			}
			else
			{
				this.mv_sSql = "SELECT * FROM  Sys_TOOLBARBUTTON WHERE FP_intRoleID= " + Conversions.ToString(globalModule.gv_intSubSysID);
			}
			DataSet dsGetButton;
			try
			{
				SqlDataAdapter sv_DA = new SqlDataAdapter(this.mv_sSql, globalVariables.SqlConn);
				sv_DA.Fill(sv_DS, "Sys_TOOLBARBUTTON");
				dsGetButton = sv_DS;
			}
			catch (Exception ex)
			{
				NLogAction.Log.Trace("dsGetButton.Exception-->" + ex.Message);
				dsGetButton = null;
			}
			return dsGetButton;
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00006654 File Offset: 0x00004A54
		public bool UpdateButton(string pv_sName, string pv_sField, string pv_sValue, bool pv_bIntValue = false, bool pv_bUpdateSRoleName = false, string pv_sRoleName = "")
		{
			bool flag = Operators.CompareString(pv_sField.ToUpper(), "SNAME", false) == 0;
			if (flag)
			{
				bool flag2 = this.bExistUpdate(pv_sName, pv_sValue);
				if (flag2)
				{
					MessageBox.Show("Đã tồn tại Nút có tên như vậy", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					return false;
				}
			}
			if (pv_bUpdateSRoleName)
			{
				this.mv_sSql = string.Concat(new string[]
				{
					"UPDATE Sys_TOOLBARBUTTON SET intRolePerformed=",
					Conversions.ToString(Conversions.ToInteger(pv_sValue)),
					", sRoleName =N'",
					pv_sRoleName,
					"' WHERE sName=N'",
					pv_sName,
					"' AND FP_intRoleID=",
					Conversions.ToString(globalModule.gv_intSubSysID)
				});
			}
			else if (pv_bIntValue)
			{
				this.mv_sSql = string.Concat(new string[]
				{
					"UPDATE Sys_TOOLBARBUTTON SET ",
					pv_sField,
					"=",
					Conversions.ToString(Conversions.ToInteger(pv_sValue)),
					" WHERE sName=N'",
					pv_sName,
					"' AND FP_intRoleID=",
					Conversions.ToString(globalModule.gv_intSubSysID)
				});
			}
			else
			{
				this.mv_sSql = string.Concat(new string[]
				{
					"UPDATE Sys_TOOLBARBUTTON SET ",
					pv_sField,
					"=N'",
					pv_sValue,
					"' WHERE sName=N'",
					pv_sName,
					"' AND FP_intRoleID=",
					Conversions.ToString(globalModule.gv_intSubSysID)
				});
			}
			bool UpdateButton;
			try
			{
				SqlCommand sv_oCmd = new SqlCommand(this.mv_sSql, globalVariables.SqlConn);
				sv_oCmd.ExecuteNonQuery();
				UpdateButton = true;
			}
			catch (Exception ex)
			{
				UpdateButton = false;
			}
			return UpdateButton;
		}

		// Token: 0x06000051 RID: 81 RVA: 0x0000681C File Offset: 0x00004C1C
		public bool bExistInsert(string pv_sName)
		{
			DataSet sv_DS = new DataSet();
			this.mv_sSql = "SELECT * from Sys_TOOLBARBUTTON WHERE sName=N'" + pv_sName + "' AND FP_intRoleID=" + Conversions.ToString(globalModule.gv_intSubSysID);
			bool bExistInsert;
			try
			{
				SqlDataAdapter sv_DA = new SqlDataAdapter(this.mv_sSql, globalVariables.SqlConn);
				sv_DA.Fill(sv_DS, "Sys_TOOLBARBUTTON");
				bool flag = sv_DS.Tables[0].Rows.Count > 0;
				if (flag)
				{
					bExistInsert = true;
				}
				else
				{
					bExistInsert = false;
				}
			}
			catch (Exception ex)
			{
				bExistInsert = false;
			}
			return bExistInsert;
		}

		// Token: 0x06000052 RID: 82 RVA: 0x000068C8 File Offset: 0x00004CC8
		public bool bExistUpdate(string pv_sName, string pv_sValue)
		{
			DataSet sv_DS = new DataSet();
			this.mv_sSql = string.Concat(new string[]
			{
				"SELECT * from Sys_TOOLBARBUTTON WHERE sName=N'",
				pv_sValue,
				"' AND FP_intRoleID=",
				Conversions.ToString(globalModule.gv_intSubSysID),
				" AND sName<>",
				this.sUnicode(pv_sName)
			});
			bool bExistUpdate;
			try
			{
				SqlDataAdapter sv_DA = new SqlDataAdapter(this.mv_sSql, globalVariables.SqlConn);
				sv_DA.Fill(sv_DS, "Sys_TOOLBARBUTTON");
				bool flag = sv_DS.Tables[0].Rows.Count > 0;
				if (flag)
				{
					bExistUpdate = true;
				}
				else
				{
					bExistUpdate = false;
				}
			}
			catch (Exception ex)
			{
				bExistUpdate = false;
			}
			return bExistUpdate;
		}

		// Token: 0x06000053 RID: 83 RVA: 0x000069A8 File Offset: 0x00004DA8
		public bool bIsExisted(string pv_sName, int pv_intRoleID)
		{
			DataSet sv_DS = new DataSet();
			this.mv_sSql = "SELECT * from Sys_TOOLBARBUTTON WHERE sName=N'" + pv_sName + "' AND FP_intRoleID=" + Conversions.ToString(pv_intRoleID);
			bool bIsExisted;
			try
			{
				SqlDataAdapter sv_DA = new SqlDataAdapter(this.mv_sSql, globalVariables.SqlConn);
				sv_DA.Fill(sv_DS, "Sys_TOOLBARBUTTON");
				bool flag = sv_DS.Tables[0].Rows.Count > 0;
				if (flag)
				{
					bIsExisted = true;
				}
				else
				{
					bIsExisted = false;
				}
			}
			catch (Exception ex)
			{
				bIsExisted = false;
			}
			return bIsExisted;
		}

		// Token: 0x06000054 RID: 84 RVA: 0x00006A50 File Offset: 0x00004E50
		public bool bDelete(string pv_sName)
		{
			this.mv_sSql = "DELETE from Sys_TOOLBARBUTTON WHERE sName=N'" + pv_sName + "' AND FP_intRoleID=" + Conversions.ToString(globalModule.gv_intSubSysID);
			bool bDelete;
			try
			{
				SqlCommand sv_oCmd = new SqlCommand(this.mv_sSql, globalVariables.SqlConn);
				sv_oCmd.ExecuteNonQuery();
				bDelete = true;
			}
			catch (Exception ex)
			{
				bDelete = false;
			}
			return bDelete;
		}

		// Token: 0x04000014 RID: 20
		private string mv_sSql;
	}
}
