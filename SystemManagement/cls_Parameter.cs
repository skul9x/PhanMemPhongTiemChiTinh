using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using VNS.Libs;

namespace VietBaIT.HISLink.SystemManagement
{
	// Token: 0x02000008 RID: 8
	public class cls_Parameter
	{
		// Token: 0x06000014 RID: 20 RVA: 0x0000233C File Offset: 0x0000073C
		public cls_Parameter()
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

		// Token: 0x06000015 RID: 21 RVA: 0x0000238C File Offset: 0x0000078C
		public bool bAddNew(int pv_ID, string pv_sBranchID, string pv_sName, string pv_sValue, string pv_sDataType, string pv_sDesc, int pv_iMonth, int pv_iYear, int pv_iStatus = 1, string pv_sOldName = "OPTIONAL")
		{
			bool bAddNew;
			try
			{
				switch (pv_iStatus)
				{
				case -1:
					this.mv_sSql = string.Concat(new string[]
					{
						"DELETE from Sys_SystemParameters  WHERE sName=N'",
						pv_sName,
						"' AND FP_sBranchID=N'",
						globalModule.gv_sBranchID,
						"'"
					});
					break;
				case 0:
					this.mv_sSql = "UPDATE Sys_SystemParameters SET sName=N'" + pv_sName + "',";
					this.mv_sSql = string.Concat(new string[]
					{
						this.mv_sSql,
						"sValue=N'",
						pv_sValue,
						"',sDataType=N'",
						pv_sDataType,
						"',"
					});
					this.mv_sSql = string.Concat(new string[]
					{
						this.mv_sSql,
						" sDesc=N'",
						pv_sDesc,
						"' WHERE sName=N'",
						pv_sOldName,
						"' AND FP_sBranchID=N'",
						globalModule.gv_sBranchID,
						"'"
					});
					break;
				case 1:
					this.mv_sSql = "INSERT INTO Sys_SystemParameters VALUES(N'" + pv_sBranchID + "',N'";
					this.mv_sSql = string.Concat(new string[]
					{
						this.mv_sSql,
						pv_sName.ToUpper(),
						"',N'",
						pv_sDataType,
						"',N'"
					});
					this.mv_sSql = string.Concat(new string[]
					{
						this.mv_sSql,
						pv_sValue,
						"',",
						Conversions.ToString(pv_iMonth),
						","
					});
					this.mv_sSql = string.Concat(new string[]
					{
						this.mv_sSql,
						Conversions.ToString(pv_iYear),
						",1,N'",
						pv_sDesc,
						"')"
					});
					break;
				}
				SqlCommand sv_oCmd = new SqlCommand(this.mv_sSql, globalVariables.SqlConn);
				sv_oCmd.ExecuteNonQuery();
				bAddNew = true;
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi thao tác Tham số chức năng: " + ex.ToString(), globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				bAddNew = false;
			}
			return bAddNew;
		}

		// Token: 0x06000016 RID: 22 RVA: 0x0000262C File Offset: 0x00000A2C
		public bool bUpdate(string pv_sBranchID, string pv_sName, string pv_sValue, string pv_sDataType, string pv_sDesc, int pv_iMonth, int pv_iYear, int pv_iStatus = 1)
		{
			bool bUpdate;
			try
			{
				this.mv_sSql = "UPDATE Sys_SystemParameters SET iStatus=" + Conversions.ToString(pv_iStatus) + ",";
				this.mv_sSql = string.Concat(new string[]
				{
					this.mv_sSql,
					"sValue=N'",
					pv_sValue,
					"',sDataType=N'",
					pv_sDataType,
					"',"
				});
				this.mv_sSql = string.Concat(new string[]
				{
					this.mv_sSql,
					" sDesc=N'",
					pv_sDesc,
					"' WHERE sName=N'",
					pv_sName,
					"' AND FP_sBranchID=N'",
					pv_sBranchID,
					"'"
				});
				SqlCommand sv_oCmd = new SqlCommand(this.mv_sSql, globalVariables.SqlConn);
				sv_oCmd.ExecuteNonQuery();
				bUpdate = true;
			}
			catch (Exception ex)
			{
				bUpdate = false;
			}
			return bUpdate;
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00002734 File Offset: 0x00000B34
		public DataSet dsGetAllParams()
		{
			DataSet ds = new DataSet();
			DataSet dsGetAllParams;
			try
			{
				this.mv_sSql = "SELECT 'F' AS Chon,ID,FP_sBranchID,sName,sDataType,sValue,iMonth,iYear,iStatus,sDesc from Sys_SystemParameters WHERE  FP_sBranchID=N'" + globalModule.gv_sBranchID + "' Order By sName";
				SqlDataAdapter da = new SqlDataAdapter(this.mv_sSql, globalVariables.SqlConn);
				da.Fill(ds, "Sys_Params");
				dsGetAllParams = ds;
			}
			catch (Exception ex)
			{
			}
			return dsGetAllParams;
		}

		// Token: 0x06000018 RID: 24 RVA: 0x000027A8 File Offset: 0x00000BA8
		public DataSet dsGetParamInfor(string pv_sName)
		{
			DataSet ds = new DataSet();
			DataSet dsGetParamInfor;
			try
			{
				this.mv_sSql = string.Concat(new string[]
				{
					"SELECT * from Sys_SystemParameters WHERE sName=N'",
					pv_sName,
					"' AND FP_sBranchID=N'",
					globalModule.gv_sBranchID,
					"' Order By sName"
				});
				SqlDataAdapter da = new SqlDataAdapter(this.mv_sSql, globalVariables.SqlConn);
				da.Fill(ds, "Sys_SystemParameters");
				dsGetParamInfor = ds;
			}
			catch (Exception ex)
			{
			}
			return dsGetParamInfor;
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00002848 File Offset: 0x00000C48
		public bool bIsexited(string pv_sParamName, string pv_sBranchID)
		{
			DataSet sv_ds = new DataSet();
			bool bIsexited;
			try
			{
				this.mv_sSql = string.Concat(new string[]
				{
					"SELECT * from Sys_SystemParameters WHERE sName=N'",
					pv_sParamName,
					"' AND FP_sBranchID=N'",
					pv_sBranchID,
					"'"
				});
				SqlDataAdapter sv_DA = new SqlDataAdapter(this.mv_sSql, globalVariables.SqlConn);
				sv_DA.Fill(sv_ds, "Sys_SystemParameters");
				bool flag = sv_ds.Tables[0].Rows.Count > 0;
				if (flag)
				{
					bIsexited = true;
				}
				else
				{
					bIsexited = false;
				}
			}
			catch (Exception ex)
			{
				bIsexited = false;
			}
			return bIsexited;
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00002914 File Offset: 0x00000D14
		public bool DeleteParam(string pv_sParamName, TreeNode pv_oNode)
		{
			SqlTransaction Tran = globalVariables.SqlConn.BeginTransaction();
			this.mv_sSql = string.Concat(new string[]
			{
				"DELETE FROM  Sys_SYSTEMPARAMETERS  WHERE sName=N'",
				pv_sParamName,
				"' AND FP_sBranchID=N'",
				globalModule.gv_sBranchID,
				"'"
			});
			bool DeleteParam;
			try
			{
				SqlCommand sv_oCmd = globalVariables.SqlConn.CreateCommand();
				sv_oCmd.Transaction = Tran;
				sv_oCmd.CommandText = this.mv_sSql;
				sv_oCmd.ExecuteNonQuery();
				pv_oNode.Remove();
				try
				{
					foreach (object obj in globalModule.gv_dsParam.Tables[0].Rows)
					{
						DataRow dr = (DataRow)obj;
						bool flag = Operators.CompareString(dr["sName"].ToString().ToUpper(), pv_sParamName.ToUpper(), false) == 0;
						if (flag)
						{
							globalModule.gv_dsParam.Tables[0].Rows.Remove(dr);
							break;
						}
					}
				}
				finally
				{
					IEnumerator enumerator;
					bool flag = enumerator is IDisposable;
					if (flag)
					{
						(enumerator as IDisposable).Dispose();
					}
				}
				globalModule.gv_dsParam.Tables[0].AcceptChanges();
				Tran.Commit();
				DeleteParam = true;
			}
			catch (Exception ex)
			{
				Tran.Rollback();
				DeleteParam = false;
			}
			return DeleteParam;
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00002AAC File Offset: 0x00000EAC
		public bool bUpdateParamStatus(string pv_sName, bool pv_bActivate)
		{
			bool bUpdateParamStatus;
			try
			{
				this.mv_sSql = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("UPDATE Sys_SystemParameters SET iStatus=", Interaction.IIf(pv_bActivate, 1, 0)), " WHERE sName=N'"), pv_sName), "' AND FP_sBranchID=N'"), globalModule.gv_sBranchID), "'"));
				SqlCommand sv_oCmd = new SqlCommand(this.mv_sSql, globalVariables.SqlConn);
				sv_oCmd.ExecuteNonQuery();
				bUpdateParamStatus = true;
			}
			catch (Exception ex)
			{
				bUpdateParamStatus = false;
			}
			return bUpdateParamStatus;
		}

		// Token: 0x04000011 RID: 17
		private string mv_sSql;
	}
}
