using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using AppLogger;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using VNS.Libs;

namespace VietBaIT.HISLink.SystemManagement
{
	// Token: 0x0200000A RID: 10
	public class clsFunction
	{
		// Token: 0x06000027 RID: 39 RVA: 0x00003B00 File Offset: 0x00001F00
		public clsFunction()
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

		// Token: 0x06000028 RID: 40 RVA: 0x00003B50 File Offset: 0x00001F50
		public bool bAddNew(string pv_sBranchID, int pv_ID, string pv_sFunctionName, string pv_sDLLName, string pv_sFormName, string pv_sAssemblyName, bool pv_bEnable, string pv_sDesc, bool pv_bChangeName, int pv_iStatus = 1)
		{
			bool bAddNew;
			try
			{
				switch (pv_iStatus)
				{
				case -1:
					this.mv_sSql = string.Concat(new string[]
					{
						"DELETE from Sys_FUNCTON  WHERE PK_iID=",
						Conversions.ToString(pv_ID),
						" AND FP_sBranchID=N'",
						pv_sBranchID,
						"'"
					});
					break;
				case 0:
					if (pv_bChangeName)
					{
						bool flag = this.bIsexited(pv_sFunctionName, pv_sBranchID);
						if (flag)
						{
							return false;
						}
					}
					this.mv_sSql = "UPDATE Sys_FUNCTIONS SET sDLLName=N'" + pv_sDLLName + "',";
					this.mv_sSql = string.Concat(new string[]
					{
						this.mv_sSql,
						"sFormName=N'",
						pv_sFormName,
						"',sFunctionName=N'",
						pv_sFunctionName,
						"',"
					});
					this.mv_sSql = Conversions.ToString(Operators.ConcatenateObject(this.mv_sSql, Operators.ConcatenateObject(Operators.ConcatenateObject("sAssemblyName=N'" + pv_sAssemblyName + "',bEnable=", Interaction.IIf(pv_bEnable, 1, 0)), ",")));
					this.mv_sSql = string.Concat(new string[]
					{
						this.mv_sSql,
						" sDesc=N'",
						pv_sDesc,
						"' WHERE PK_iID=",
						Conversions.ToString(pv_ID),
						" AND FP_sBranchID=N'",
						pv_sBranchID,
						"'"
					});
					break;
				case 1:
				{
					bool flag = this.bIsexited(pv_sFunctionName, pv_sBranchID);
					if (flag)
					{
						return false;
					}
					this.mv_sSql = "INSERT INTO Sys_FUNCTIONS VALUES(N'" + pv_sBranchID + "',N'";
					this.mv_sSql = string.Concat(new string[]
					{
						this.mv_sSql,
						pv_sFunctionName,
						"',N'",
						pv_sDLLName,
						"',N'"
					});
					this.mv_sSql = string.Concat(new string[]
					{
						this.mv_sSql,
						pv_sFormName,
						"',N'",
						pv_sAssemblyName,
						"',"
					});
					this.mv_sSql = Conversions.ToString(Operators.ConcatenateObject(this.mv_sSql, Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Interaction.IIf(pv_bEnable, 1, 0), ",N'"), pv_sDesc), "')")));
					break;
				}
				}
				SqlCommand sv_oCmd = new SqlCommand(this.mv_sSql, globalVariables.SqlConn);
				sv_oCmd.ExecuteNonQuery();
				bAddNew = true;
			}
			catch (Exception ex)
			{
				bAddNew = false;
			}
			return bAddNew;
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00003E48 File Offset: 0x00002248
		public bool bUpdate(string pv_sBranchID, string pv_sFunctionName, string pv_sDLLName, string pv_sFormName, string pv_sAssemblyName, bool pv_bEnable, string pv_sParamList, string pv_sDesc)
		{
			bool bUpdate;
			try
			{
				this.mv_sSql = "UPDATE Sys_FUNCTIONS SET sDLLName=N'" + pv_sDLLName + "',";
				this.mv_sSql = string.Concat(new string[]
				{
					this.mv_sSql,
					"sFormName=N'",
					pv_sFormName,
					"',sFunctionName=N'",
					pv_sFunctionName,
					"',"
				});
				this.mv_sSql = Conversions.ToString(Operators.ConcatenateObject(this.mv_sSql, Operators.ConcatenateObject(Operators.ConcatenateObject("sAssemblyName=N'" + pv_sAssemblyName + "',bEnable=", Interaction.IIf(pv_bEnable, 1, 0)), ",")));
				this.mv_sSql = string.Concat(new string[]
				{
					this.mv_sSql,
					" sDesc=N'",
					pv_sDesc,
					"' WHERE sFunctionName=N'",
					pv_sFunctionName,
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

		// Token: 0x0600002A RID: 42 RVA: 0x00003FA4 File Offset: 0x000023A4
		public DataSet dsGetAllFunction()
		{
			DataSet ds = new DataSet();
			DataSet dsGetAllFunction;
			try
			{
				this.mv_sSql = "SELECT 'F' AS CHON,PK_iID,FP_sBranchID,sFunctionName,sDLLname,sFormName,sAssemblyName,bEnable,sDesc from Sys_Functions WHERE  FP_sBranchID=N'" + globalModule.gv_sBranchID + "' Order By PK_iID ASC";
				SqlDataAdapter da = new SqlDataAdapter(this.mv_sSql, globalVariables.SqlConn);
				da.Fill(ds, "Sys_Functions");
				dsGetAllFunction = ds;
			}
			catch (Exception ex)
			{
				NLogAction.Log.Trace("dsGetAllFunction.Exception-->" + ex.Message);
			}
			return dsGetAllFunction;
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00004034 File Offset: 0x00002434
		public DataSet dsGetFunctionInfor(int pv_iID)
		{
			DataSet ds = new DataSet();
			DataSet dsGetFunctionInfor;
			try
			{
				this.mv_sSql = string.Concat(new string[]
				{
					"SELECT * from Sys_Functions WHERE PK_iID=",
					Conversions.ToString(pv_iID),
					" AND FP_sBranchID=N'",
					globalModule.gv_sBranchID,
					"' Order By PK_iID ASC"
				});
				SqlDataAdapter da = new SqlDataAdapter(this.mv_sSql, globalVariables.SqlConn);
				da.Fill(ds, "Sys_Functions");
				dsGetFunctionInfor = ds;
			}
			catch (Exception ex)
			{
			}
			return dsGetFunctionInfor;
		}

		// Token: 0x0600002C RID: 44 RVA: 0x000040D8 File Offset: 0x000024D8
		public DataSet dsGetAllRole()
		{
			DataSet ds = new DataSet();
			DataSet dsGetAllRole;
			try
			{
				this.mv_sSql = "SELECT 'F' AS CHON,R.iRole,R.FP_sBranchID,R.iParentRole,R.sRoleName,R.sEngRoleName,R.iOrder,R.FK_iFunctionID,R.tDateCreated,R.sImgPath,R.sDesc,R.sIconPath,R.intShortCutKey, sDLLName,sFormName,sFunctionName,sAssemblyName,R.sParameterList,R.bEnabled,R.isMultiview,R.isTabView from Sys_ROLES R left join  Sys_FUNCTIONS F  on R.FK_iFunctionID =F.PK_iID  ORDER BY iOrder,iParentRole,iRole";
				SqlDataAdapter da = new SqlDataAdapter(this.mv_sSql, globalVariables.SqlConn);
				da.Fill(ds, "Sys_ROLES");
				dsGetAllRole = ds;
			}
			catch (Exception ex)
			{
				NLogAction.Log.Trace("dsGetAllRole.Exception-->" + ex.Message);
			}
			return dsGetAllRole;
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00004158 File Offset: 0x00002558
		public DataSet dsGetAllRoleForOutIn()
		{
			DataSet ds = new DataSet();
			DataSet dsGetAllRoleForOutIn;
			try
			{
				this.mv_sSql = "SELECT 'F' AS CHON,iRole,FP_sBranchID,iParentRole,sRoleName,sEngRoleName,iOrder,FK_iFunctionID,tDateCreated,sImgPath,sDesc,sIconPath,intShortCutKey from Sys_ROLES WHERE FP_sBranchID=N'" + globalModule.gv_sBranchID + "'";
				SqlDataAdapter da = new SqlDataAdapter(this.mv_sSql, globalVariables.SqlConn);
				da.Fill(ds, "Sys_ROLES");
				dsGetAllRoleForOutIn = ds;
			}
			catch (Exception ex)
			{
				NLogAction.Log.Trace("dsGetAllRoleForOutIn.Exception-->" + ex.Message);
			}
			return dsGetAllRoleForOutIn;
		}

		// Token: 0x0600002E RID: 46 RVA: 0x000041E8 File Offset: 0x000025E8
		public bool bIsexited(string pv_sFunctionName, string pv_sBranchID)
		{
			bool bIsexited = false;
			return bIsexited;
			try
			{
			}
			catch (Exception ex)
			{
				bIsexited = false;
			}
			return bIsexited;
		}

		// Token: 0x0600002F RID: 47 RVA: 0x000042B8 File Offset: 0x000026B8
		public int GetBiggestID()
		{
			DataSet sv_ds = new DataSet();
			int GetBiggestID;
			try
			{
				this.mv_sSql = "SELECT max(PK_iID) from Sys_FUNCTIONS WHERE  FP_sBranchID=N'" + globalModule.gv_sBranchID + "'";
				SqlDataAdapter sv_DA = new SqlDataAdapter(this.mv_sSql, globalVariables.SqlConn);
				sv_DA.Fill(sv_ds, "Sys_FUNCTIONS");
				bool flag = sv_ds.Tables[0].Rows.Count > 0;
				if (flag)
				{
					GetBiggestID = Conversions.ToInteger(sv_ds.Tables[0].Rows[0][0]);
				}
				else
				{
					GetBiggestID = 0;
				}
			}
			catch (Exception ex)
			{
				GetBiggestID = -1;
			}
			return GetBiggestID;
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00004380 File Offset: 0x00002780
		public bool bLockFunction(int pv_iFunctionID, bool pv_bLockOrUnlock = true)
		{
			this.mv_sSql = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("UPDATE Sys_FUNCTIONS SET bEnable=", Interaction.IIf(pv_bLockOrUnlock, 0, 1)), " WHERE PK_iID="), pv_iFunctionID), " AND FP_sBranchID=N'"), globalModule.gv_sBranchID), "'"));
			bool bLockFunction;
			try
			{
				SqlCommand sv_oCmd = new SqlCommand(this.mv_sSql, globalVariables.SqlConn);
				sv_oCmd.ExecuteNonQuery();
				bLockFunction = true;
			}
			catch (Exception ex)
			{
				bLockFunction = false;
			}
			return bLockFunction;
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00004434 File Offset: 0x00002834
		public bool DeleteFunction(int pv_iFunctionID, TreeNode pv_oNode)
		{
			SqlTransaction Tran = globalVariables.SqlConn.BeginTransaction();
			this.mv_sSql = string.Concat(new string[]
			{
				"DELETE FROM  Sys_FUNCTIONS  WHERE PK_iID=",
				Conversions.ToString(pv_iFunctionID),
				" AND FP_sBranchID=N'",
				globalModule.gv_sBranchID,
				"'"
			});
			bool DeleteFunction;
			try
			{
				SqlCommand sv_oCmd = globalVariables.SqlConn.CreateCommand();
				sv_oCmd.Transaction = Tran;
				sv_oCmd.CommandText = this.mv_sSql;
				sv_oCmd.ExecuteNonQuery();
				this.mv_sSql = string.Concat(new string[]
				{
					"UPDATE Sys_ROLES SET FK_iFunctionID=-1 WHERE FK_iFunctionID=",
					Conversions.ToString(pv_iFunctionID),
					"AND FP_sBranchID=N'",
					globalModule.gv_sBranchID,
					"'"
				});
				sv_oCmd.CommandText = this.mv_sSql;
				sv_oCmd.ExecuteNonQuery();
				pv_oNode.Remove();
				try
				{
					foreach (object obj in globalModule.gv_dsFunction.Tables[0].Rows)
					{
						DataRow dr = (DataRow)obj;
						bool flag = Conversions.ToInteger(dr["PK_iID"]) == pv_iFunctionID;
						if (flag)
						{
							globalModule.gv_dsFunction.Tables[0].Rows.Remove(dr);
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
				try
				{
					foreach (object obj2 in globalModule.gv_dsRole.Tables[0].Rows)
					{
						DataRow dr2 = (DataRow)obj2;
						bool flag = Conversions.ToInteger(dr2["FK_iFunctionID"]) == pv_iFunctionID;
						if (flag)
						{
							dr2["FK_iFunctionID"] = -1;
							dr2["sFunctionName"] = "Chưa gán";
							dr2["sDLLName"] = "Chưa gán";
							dr2["sFormName"] = "Chưa gán";
						}
					}
				}
				finally
				{
					IEnumerator enumerator2;
					bool flag = enumerator2 is IDisposable;
					if (flag)
					{
						(enumerator2 as IDisposable).Dispose();
					}
				}
				globalModule.gv_dsFunction.Tables[0].AcceptChanges();
				globalModule.gv_dsRole.Tables[0].AcceptChanges();
				Tran.Commit();
				DeleteFunction = true;
			}
			catch (Exception ex)
			{
				Tran.Rollback();
				DeleteFunction = false;
			}
			return DeleteFunction;
		}

		// Token: 0x04000012 RID: 18
		private string mv_sSql;
	}
}
