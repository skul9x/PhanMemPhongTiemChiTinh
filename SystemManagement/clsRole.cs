using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.CompilerServices;
using AppLogger;
using Microsoft.VisualBasic.CompilerServices;
using VNS.Libs;

namespace VietBaIT.HISLink.SystemManagement
{
	// Token: 0x0200000B RID: 11
	public class clsRole
	{
		// Token: 0x06000032 RID: 50 RVA: 0x00004724 File Offset: 0x00002B24
		public clsRole()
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

		// Token: 0x06000033 RID: 51 RVA: 0x00004774 File Offset: 0x00002B74
		public bool InsertRole(int pv_iParentRoleID, string pv_sRoleName, string pv_sEngRoleName, int pv_iOrder, int pv_intSCK, string pv_sIconPath, string pv_sDesc, string pv_sparameterList, int IsTabview, int IsMultiview, int _isEnabled)
		{
			this.mv_sSql = string.Concat(new string[]
			{
				"INSERT INTO Sys_ROLES(iParentRole,FP_sBranchID,sRoleName,sEngRoleName,iOrder,intShortCutKey,sIconPath,sParameterList,isTabView,isMultiview,bEnabled,sDesc) VALUES(",
				Conversions.ToString(pv_iParentRoleID),
				",N'",
				globalModule.gv_sBranchID,
				"',N'",
				pv_sRoleName,
				"',N'",
				pv_sEngRoleName,
				"',",
				Conversions.ToString(pv_iOrder),
				",",
				Conversions.ToString(pv_intSCK),
				",N'",
				pv_sIconPath,
				"',N'",
				pv_sparameterList,
				"',",
				Conversions.ToString(IsTabview),
				",",
				Conversions.ToString(IsMultiview),
				",",
				Conversions.ToString(_isEnabled),
				",N'",
				pv_sDesc,
				"')"
			});
			bool InsertRole;
			try
			{
				SqlCommand sv_oCmd = new SqlCommand(this.mv_sSql, globalVariables.SqlConn);
				sv_oCmd.ExecuteNonQuery();
				InsertRole = true;
			}
			catch (Exception ex)
			{
				InsertRole = false;
			}
			return InsertRole;
		}

		// Token: 0x06000034 RID: 52 RVA: 0x000048CC File Offset: 0x00002CCC
		public bool InsertRoleFromXML(int pv_iParentRoleID, string pv_sBranchID, string pv_sRoleName, string pv_sEngRoleName, int pv_iOrder, string pv_intFunctionID, int pv_intSCK, string pv_sIconPath, string pv_sImgPath, string pv_sDesc)
		{
			this.mv_sSql = string.Concat(new string[]
			{
				"INSERT INTO Sys_ROLES(iParentRole,FP_sBranchID,sRoleName,sEngRoleName,iOrder,FK_iFunctionID,intShortCutKey,sIconPath,sImgPath,sDesc) VALUES(",
				Conversions.ToString(pv_iParentRoleID),
				",N'",
				pv_sBranchID,
				"',N'",
				pv_sRoleName,
				"',N'",
				pv_sEngRoleName,
				"',",
				Conversions.ToString(pv_iOrder),
				",",
				pv_intFunctionID,
				",",
				Conversions.ToString(pv_intSCK),
				",N'",
				pv_sIconPath,
				"',N'",
				pv_sImgPath,
				"',N'",
				pv_sDesc,
				"')"
			});
			bool InsertRoleFromXML;
			try
			{
				SqlCommand sv_oCmd = new SqlCommand(this.mv_sSql, globalVariables.SqlConn);
				sv_oCmd.ExecuteNonQuery();
				InsertRoleFromXML = true;
			}
			catch (Exception ex)
			{
				InsertRoleFromXML = false;
			}
			return InsertRoleFromXML;
		}

		// Token: 0x06000035 RID: 53 RVA: 0x000049F0 File Offset: 0x00002DF0
		public bool InsertSubSystemRole(string pv_sSubSystemName, string pv_sEngRoleName, int pv_iOrder, int pv_intSCK, string pv_sIconPath, string pv_sImgPath, string pv_sDesc, int IsTabview, int IsMultiview, int _isEnabled)
		{
			this.mv_sSql = string.Concat(new string[]
			{
				"INSERT INTO Sys_ROLES(iParentRole,FP_sBranchID,sRoleName,sEngRoleName,iOrder,intShortCutKey,sIconPath,sImgPath,sDesc,isTabView,isMultiview,bEnabled) VALUES(-2,N'",
				globalModule.gv_sBranchID,
				"',N'",
				pv_sSubSystemName,
				"',N'",
				pv_sEngRoleName,
				"',",
				Conversions.ToString(pv_iOrder),
				",",
				Conversions.ToString(pv_intSCK),
				",N'",
				pv_sIconPath,
				"',N'",
				pv_sImgPath,
				"',N'",
				pv_sDesc,
				"',",
				Conversions.ToString(IsTabview),
				",",
				Conversions.ToString(IsMultiview),
				",",
				Conversions.ToString(_isEnabled),
				")"
			});
			bool InsertSubSystemRole;
			try
			{
				SqlCommand sv_oCmd = new SqlCommand(this.mv_sSql, globalVariables.SqlConn);
				sv_oCmd.ExecuteNonQuery();
				InsertSubSystemRole = true;
			}
			catch (Exception ex)
			{
				InsertSubSystemRole = false;
			}
			return InsertSubSystemRole;
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00004B30 File Offset: 0x00002F30
		public bool InsertMenuLevel1Role(string pv_sSubSystemName, int pv_iOrder, string pv_sDesc)
		{
			this.mv_sSql = string.Concat(new string[]
			{
				"INSERT INTO Sys_ROLES(iParentRole,FP_sBranchID,sRoleName,iOrder,sDesc) VALUES(-1,N'",
				globalModule.gv_sBranchID,
				"',N'",
				pv_sSubSystemName,
				"',",
				Conversions.ToString(pv_iOrder),
				",N'",
				pv_sDesc,
				"')"
			});
			bool InsertMenuLevel1Role;
			try
			{
				SqlCommand sv_oCmd = new SqlCommand(this.mv_sSql, globalVariables.SqlConn);
				sv_oCmd.ExecuteNonQuery();
				InsertMenuLevel1Role = true;
			}
			catch (Exception ex)
			{
				InsertMenuLevel1Role = false;
			}
			return InsertMenuLevel1Role;
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00004BE8 File Offset: 0x00002FE8
		public bool UpdateRole(int pv_iRoleID, string pv_sRoleName, string pv_sEngRoleName, int pv_iOrder, int pv_intSCK, string pv_sIconPath, string pv_sDesc, string pv_sparameterList, int IsTabview, int IsMultiview, int _isEnabled)
		{
			this.mv_sSql = string.Concat(new string[]
			{
				"UPDATE Sys_ROLES SET sEngRoleName=N'",
				pv_sEngRoleName,
				"',isTabview=",
				Conversions.ToString(IsTabview),
				",sParameterList=N'",
				pv_sparameterList,
				"',isMultiview=",
				Conversions.ToString(IsMultiview),
				",bEnabled=",
				Conversions.ToString(_isEnabled),
				", sRoleName = N'",
				pv_sRoleName,
				"',sDesc=N'",
				pv_sDesc,
				"', intShortCutKey=",
				Conversions.ToString(pv_intSCK),
				",sIconPath=N'",
				pv_sIconPath,
				"' WHERE iRole=",
				Conversions.ToString(pv_iRoleID),
				" AND FP_sBranchID=N'",
				globalModule.gv_sBranchID,
				"'"
			});
			bool UpdateRole;
			try
			{
				SqlCommand sv_oCmd = new SqlCommand(this.mv_sSql, globalVariables.SqlConn);
				sv_oCmd.ExecuteNonQuery();
				UpdateRole = true;
			}
			catch (Exception ex)
			{
				UpdateRole = false;
			}
			return UpdateRole;
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00004D28 File Offset: 0x00003128
		public bool UpdateRoleFromXML(int pv_iRoleID, int pv_intParentRole, string pv_sRoleName, string pv_sEngRoleName, int pv_iOrder, int pv_intFuntionID, int pv_intSCK, string pv_sIconPath, string pv_sImgPath, string pv_sDesc)
		{
			this.mv_sSql = string.Concat(new string[]
			{
				"UPDATE Sys_ROLES SET sEngRoleName=N'",
				pv_sEngRoleName,
				"', sRoleName = N'",
				pv_sRoleName,
				"',sDesc=N'",
				pv_sDesc,
				"', intShortCutKey=",
				Conversions.ToString(pv_intSCK),
				",sIconPath=N'",
				pv_sIconPath,
				"' WHERE iRole=",
				Conversions.ToString(pv_iRoleID),
				" AND FP_sBranchID=N'",
				globalModule.gv_sBranchID,
				"'"
			});
			bool UpdateRoleFromXML;
			try
			{
				SqlCommand sv_oCmd = new SqlCommand(this.mv_sSql, globalVariables.SqlConn);
				sv_oCmd.ExecuteNonQuery();
				UpdateRoleFromXML = true;
			}
			catch (Exception ex)
			{
				UpdateRoleFromXML = false;
			}
			return UpdateRoleFromXML;
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00004E18 File Offset: 0x00003218
		public bool bUpdateFunctionForRole(int pv_iRoleID, int pv_iFunctionID)
		{
			this.mv_sSql = string.Concat(new string[]
			{
				"UPDATE Sys_ROLES SET FK_iFunctionID=",
				Conversions.ToString(pv_iFunctionID),
				" WHERE iRole=",
				Conversions.ToString(pv_iRoleID),
				" AND FP_sBranchID=N'",
				globalModule.gv_sBranchID,
				"'"
			});
			bool bUpdateFunctionForRole;
			try
			{
				SqlCommand sv_oCmd = new SqlCommand(this.mv_sSql, globalVariables.SqlConn);
				sv_oCmd.ExecuteNonQuery();
				bUpdateFunctionForRole = true;
			}
			catch (Exception ex)
			{
				bUpdateFunctionForRole = false;
			}
			return bUpdateFunctionForRole;
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00004EC4 File Offset: 0x000032C4
		public void DeleteRole(int pv_iRoleID)
		{
			this.mv_sSql = string.Concat(new string[]
			{
				"DELETE FROM  Sys_ROLES  WHERE iRole=",
				Conversions.ToString(pv_iRoleID),
				" AND FP_sBranchID=N'",
				globalModule.gv_sBranchID,
				"'"
			});
			try
			{
				SqlCommand sv_oCmd = new SqlCommand(this.mv_sSql, globalVariables.SqlConn);
				sv_oCmd.ExecuteNonQuery();
				try
				{
					foreach (object obj in globalModule.gv_dsRole.Tables[0].Rows)
					{
						DataRow dr = (DataRow)obj;
						bool flag = Operators.ConditionalCompareObjectEqual(dr["iRole"], pv_iRoleID, false);
						if (flag)
						{
							globalModule.gv_dsRole.Tables[0].Rows.Remove(dr);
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
				for (;;)
				{
					IL_FF:
					try
					{
						foreach (object obj2 in globalModule.gv_dsRolesForUsers.Tables[0].Rows)
						{
							DataRow dr2 = (DataRow)obj2;
							bool flag = Operators.ConditionalCompareObjectEqual(dr2["iRoleID"], pv_iRoleID, false);
							if (flag)
							{
								globalModule.gv_dsRolesForUsers.Tables[0].Rows.Remove(dr2);
								goto IL_FF;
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
					break;
				}
				globalModule.gv_dsRole.Tables[0].AcceptChanges();
				globalModule.gv_dsRolesForUsers.Tables[0].AcceptChanges();
				DataRow[] sv_DR = globalModule.gv_dsRole.Tables[0].Select("iParentRole=" + Conversions.ToString(pv_iRoleID));
				foreach (DataRow dr3 in sv_DR)
				{
					this.DeleteRole(Conversions.ToInteger(dr3["iRole"]));
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0600003B RID: 59 RVA: 0x0000515C File Offset: 0x0000355C
		public DataSet dsGetRoleInfor(int pv_iRoleID)
		{
			DataSet sv_DS = new DataSet();
			this.mv_sSql = string.Concat(new string[]
			{
				"SELECT * from Sys_ROLES WHERE iRole=",
				Conversions.ToString(pv_iRoleID),
				" AND FP_sBranchID=N'",
				globalModule.gv_sBranchID,
				"'"
			});
			DataSet dsGetRoleInfor;
			try
			{
				SqlDataAdapter sv_DA = new SqlDataAdapter(this.mv_sSql, globalVariables.SqlConn);
				sv_DA.Fill(sv_DS, "Sys_ROLES");
				dsGetRoleInfor = sv_DS;
			}
			catch (Exception ex)
			{
				dsGetRoleInfor = null;
			}
			return dsGetRoleInfor;
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00005208 File Offset: 0x00003608
		public DataSet dsGetAllRoleOfGroup()
		{
			DataSet sv_DS = new DataSet();
			this.mv_sSql = string.Concat(new string[]
			{
				"SELECT 'F' AS CHON, A.GroupID as GroupID,A.RoleID as iRoleID,A.ParentRoleID as iParentRoleID,A.BranchID,B.iOrder,B.sRoleName as sRoleName,C.sDLLName as sDLLName, B.sParameterList,C.sFunctionName as sFunctionName,C.sFormName as sFormName from Sys_GroupRoles A inner join Sys_ROLES B on A.RoleID=B.iRole left join Sys_FUNCTIONS C on B.FK_iFunctionID =C.PK_iID WHERE  A.BranchID=N'",
				globalModule.gv_sBranchID,
				"' AND B.FP_sBranchID=N'",
				globalModule.gv_sBranchID,
				"' AND C.FP_sBranchID=N'",
				globalModule.gv_sBranchID,
				"' ORDER BY B.iORDER,A.RoleID,A.ParentRoleID ASC "
			});
			DataSet dsGetAllRoleOfGroup;
			try
			{
				SqlDataAdapter sv_DA = new SqlDataAdapter(this.mv_sSql, globalVariables.SqlConn);
				sv_DA.Fill(sv_DS, "Sys_GroupRoles");
				dsGetAllRoleOfGroup = sv_DS;
			}
			catch (Exception ex)
			{
				dsGetAllRoleOfGroup = null;
			}
			return dsGetAllRoleOfGroup;
		}

		// Token: 0x0600003D RID: 61 RVA: 0x000052C8 File Offset: 0x000036C8
		public DataSet dsGetAllRoleOfUser()
		{
			DataSet sv_DS = new DataSet();
			this.mv_sSql = string.Format(" SELECT 'F' AS CHON,B.sParameterList,A.sUID AS sUID,A.iRoleID AS iROLEID,A.iParentRoleID AS iParentRoleID,A.FP_sBranchID,B.iOrder,B.sRoleName AS sRoleName,C.sDLLName AS sDLLName,C.sFunctionName AS sFunctionName,C.sFormName AS sFormName FROM   Sys_ROLESFORUSERS A JOIN Sys_ROLES B ON  A.iRoleID = B.iRole LEFT JOIN Sys_FUNCTIONS C ON  B.FK_iFunctionID = C.PK_iID WHERE  A.FP_sBranchID = '{0}' AND B.FP_sBranchID = '{0}' ORDER BY B.iORDER,A.iRoleID,A.iParentRoleID Asc", globalModule.gv_sBranchID);
			DataSet dsGetAllRoleOfUser;
			try
			{
				SqlDataAdapter sv_DA = new SqlDataAdapter(this.mv_sSql, globalVariables.SqlConn);
				sv_DA.Fill(sv_DS, "Sys_RFU");
				dsGetAllRoleOfUser = sv_DS;
			}
			catch (Exception ex)
			{
				NLogAction.Log.Trace("dsGetAllRoleOfUser.Exception-->" + ex.Message);
				dsGetAllRoleOfUser = null;
			}
			return dsGetAllRoleOfUser;
		}

		// Token: 0x0600003E RID: 62 RVA: 0x0000535C File Offset: 0x0000375C
		public DataSet dsGetAllRoleOfUser(string pv_sUID)
		{
			DataSet sv_DS = new DataSet();
			this.mv_sSql = string.Concat(new string[]
			{
				"SELECT A.sUID as sUID,A.iRoleID as iROLEID,A.iParentRoleID as iParentRoleID,B.sRoleName as sRoleName,C.sDLLName as sDLLName,C.sFunctionName as sFunctionName,B.sParameterList,C.sFormName as sFormName from Sys_ROLESFORUSERS A inner join Sys_ROLES B on A.iRoleID=B.iRole left join Sys_FUNCTIONS C ON  B.FK_iFunctionID =C.PK_iID  WHERE     A.sUID='",
				pv_sUID,
				"' AND A.FP_sBranchID=N'",
				globalModule.gv_sBranchID,
				"' AND B.FP_sBranchID=N'",
				globalModule.gv_sBranchID,
				"' AND C.FP_sBranchID=N'",
				globalModule.gv_sBranchID,
				"' ORDER BY A.iParentRoleID ASC "
			});
			DataSet dsGetAllRoleOfUser;
			try
			{
				SqlDataAdapter sv_DA = new SqlDataAdapter(this.mv_sSql, globalVariables.SqlConn);
				sv_DA.Fill(sv_DS, "Sys_RFU");
				dsGetAllRoleOfUser = sv_DS;
			}
			catch (Exception ex)
			{
				dsGetAllRoleOfUser = null;
			}
			return dsGetAllRoleOfUser;
		}

		// Token: 0x0600003F RID: 63 RVA: 0x0000542C File Offset: 0x0000382C
		public int iGetNewestRole()
		{
			DataSet sv_ds = new DataSet();
			this.mv_sSql = "SELECT max(iRole) from Sys_ROLES WHERE  FP_sBranchID=N'" + globalModule.gv_sBranchID + "'";
			int iGetNewestRole;
			try
			{
				SqlDataAdapter sv_DA = new SqlDataAdapter(this.mv_sSql, globalVariables.SqlConn);
				sv_DA.Fill(sv_ds, "Sys_ROLES");
				iGetNewestRole = Conversions.ToInteger(sv_ds.Tables[0].Rows[0][0]);
			}
			catch (Exception ex)
			{
				iGetNewestRole = -1;
			}
			return iGetNewestRole;
		}

		// Token: 0x06000040 RID: 64 RVA: 0x000054CC File Offset: 0x000038CC
		public bool bAddRoleForUser(string pv_sUID, int pv_iRole, int pv_iParentRole, string pv_sBranchID)
		{
			bool bAddRoleForUser;
			try
			{
				bool flag = this.bIsExistedRoleForUser(pv_sUID, pv_iRole, pv_sBranchID);
				if (flag)
				{
					bAddRoleForUser = false;
				}
				else
				{
					flag = this.bIsExistedRoleinTableRole(pv_iRole, pv_sBranchID);
					if (flag)
					{
						this.mv_sSql = string.Concat(new string[]
						{
							"INSERT INTO Sys_ROLESFORUSERS VALUES(N'",
							pv_sUID,
							"',",
							Conversions.ToString(pv_iRole),
							",",
							Conversions.ToString(pv_iParentRole),
							",N'",
							pv_sBranchID,
							"')"
						});
						SqlCommand sv_oCmd = new SqlCommand(this.mv_sSql, globalVariables.SqlConn);
						sv_oCmd.ExecuteNonQuery();
						bAddRoleForUser = true;
					}
					else
					{
						bAddRoleForUser = false;
					}
				}
			}
			catch (Exception ex)
			{
				bAddRoleForUser = false;
			}
			return bAddRoleForUser;
		}

		// Token: 0x06000041 RID: 65 RVA: 0x000055C0 File Offset: 0x000039C0
		public bool bAddRoleForGroupUser(int GroupID, int pv_iRole, int pv_iParentRole, string pv_sBranchID)
		{
			bool bAddRoleForGroupUser;
			try
			{
				bool flag = this.bIsExistedRoleForGroupUser(GroupID, pv_iRole, pv_sBranchID);
				if (flag)
				{
					bAddRoleForGroupUser = false;
				}
				else
				{
					flag = this.bIsExistedRoleinTableRole(pv_iRole, pv_sBranchID);
					if (flag)
					{
						this.mv_sSql = string.Concat(new string[]
						{
							"INSERT INTO Sys_GROUPROLES(GroupID,RoleID,ParentRoleID,BranchID) VALUES(",
							Conversions.ToString(GroupID),
							",",
							Conversions.ToString(pv_iRole),
							",",
							Conversions.ToString(pv_iParentRole),
							",N'",
							pv_sBranchID,
							"')"
						});
						SqlCommand sv_oCmd = new SqlCommand(this.mv_sSql, globalVariables.SqlConn);
						sv_oCmd.ExecuteNonQuery();
						bAddRoleForGroupUser = true;
					}
					else
					{
						bAddRoleForGroupUser = false;
					}
				}
			}
			catch (Exception ex)
			{
				bAddRoleForGroupUser = false;
			}
			return bAddRoleForGroupUser;
		}

		// Token: 0x06000042 RID: 66 RVA: 0x000056B8 File Offset: 0x00003AB8
		public bool bIsExistedRoleinTableRole(int pv_iRole, string pv_sBranchID)
		{
			DataSet DS = new DataSet();
			bool bIsExistedRoleinTableRole;
			try
			{
				this.mv_sSql = string.Concat(new string[]
				{
					"SELECT * from Sys_ROLES WHERE iROLE=",
					Conversions.ToString(pv_iRole),
					" AND FP_sBranchID=N'",
					pv_sBranchID,
					"'"
				});
				SqlDataAdapter DA = new SqlDataAdapter(this.mv_sSql, globalVariables.SqlConn);
				DA.Fill(DS, "Sys_ROLES");
				bool flag = DS.Tables[0].Rows.Count > 0;
				if (flag)
				{
					bIsExistedRoleinTableRole = true;
				}
				else
				{
					bIsExistedRoleinTableRole = false;
				}
			}
			catch (Exception ex)
			{
				bIsExistedRoleinTableRole = false;
			}
			return bIsExistedRoleinTableRole;
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00005788 File Offset: 0x00003B88
		public bool bIsExistedRoleForUser(string pv_sUID, int pv_iRole, string pv_sBranchID)
		{
			DataSet DS = new DataSet();
			bool bIsExistedRoleForUser;
			try
			{
				this.mv_sSql = string.Concat(new string[]
				{
					"SELECT * from Sys_ROLESFORUSERS WHERE sUID=N'",
					pv_sUID,
					"' AND iROLEID=",
					Conversions.ToString(pv_iRole),
					" AND FP_sBranchID=N'",
					pv_sBranchID,
					"'"
				});
				SqlDataAdapter DA = new SqlDataAdapter(this.mv_sSql, globalVariables.SqlConn);
				DA.Fill(DS, "Sys_ROLESFORUSERS");
				bool flag = DS.Tables[0].Rows.Count > 0;
				if (flag)
				{
					bIsExistedRoleForUser = true;
				}
				else
				{
					bIsExistedRoleForUser = false;
				}
			}
			catch (Exception ex)
			{
				bIsExistedRoleForUser = false;
			}
			return bIsExistedRoleForUser;
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00005868 File Offset: 0x00003C68
		public bool bIsExistedRoleForGroupUser(int pv_GroupID, int pv_iRole, string pv_sBranchID)
		{
			DataSet DS = new DataSet();
			bool bIsExistedRoleForGroupUser;
			try
			{
				this.mv_sSql = string.Concat(new string[]
				{
					"SELECT * from Sys_GroupRoles WHERE GroupID=",
					Conversions.ToString(pv_GroupID),
					" AND ROLEID=",
					Conversions.ToString(pv_iRole),
					" AND BranchID=N'",
					pv_sBranchID,
					"'"
				});
				SqlDataAdapter DA = new SqlDataAdapter(this.mv_sSql, globalVariables.SqlConn);
				DA.Fill(DS, "Sys_GroupRoles");
				bool flag = DS.Tables[0].Rows.Count > 0;
				if (flag)
				{
					bIsExistedRoleForGroupUser = true;
				}
				else
				{
					bIsExistedRoleForGroupUser = false;
				}
			}
			catch (Exception ex)
			{
				bIsExistedRoleForGroupUser = false;
			}
			return bIsExistedRoleForGroupUser;
		}

		// Token: 0x06000045 RID: 69 RVA: 0x0000594C File Offset: 0x00003D4C
		public void UpdateOrder1(int pv_iRole, int pv_iOrder)
		{
			try
			{
				this.mv_sSql = string.Concat(new string[]
				{
					"UPDATE Sys_ROLES SET iOrder=",
					Conversions.ToString(pv_iOrder),
					" WHERE iRole=",
					Conversions.ToString(pv_iRole),
					" AND FP_sBranchID=N'",
					globalModule.gv_sBranchID,
					"'"
				});
				SqlCommand sv_oCmd = new SqlCommand(this.mv_sSql, globalVariables.SqlConn);
				sv_oCmd.ExecuteNonQuery();
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000046 RID: 70 RVA: 0x000059EC File Offset: 0x00003DEC
		public void UpdateAfterDragAndDrop(int pv_iRole, int pv_iDesParentRoleID, int pv_iOrder, DataRow pv_DR, bool pv_bCut)
		{
			try
			{
				if (pv_bCut)
				{
					this.mv_sSql = string.Concat(new string[]
					{
						"UPDATE Sys_ROLES SET iOrder=",
						Conversions.ToString(pv_iOrder),
						",iParentRole=",
						Conversions.ToString(pv_iDesParentRoleID),
						"  WHERE iRole=",
						Conversions.ToString(pv_iRole),
						" AND FP_sBranchID=N'",
						globalModule.gv_sBranchID,
						"'"
					});
					SqlCommand sv_oCmd = new SqlCommand(this.mv_sSql, globalVariables.SqlConn);
					sv_oCmd.ExecuteNonQuery();
					this.mv_sSql = string.Concat(new string[]
					{
						"UPDATE SysRolesForUsers SET iParentRoleID=",
						Conversions.ToString(pv_iDesParentRoleID),
						"  WHERE iRoleID=",
						Conversions.ToString(pv_iRole),
						" AND FP_sBranchID=N'",
						globalModule.gv_sBranchID,
						"'"
					});
					sv_oCmd = new SqlCommand(this.mv_sSql, globalVariables.SqlConn);
					sv_oCmd.ExecuteNonQuery();
				}
				else
				{
					this.mv_sSql = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("INSERT INTO Sys_ROLES(iParentRole,FP_sBranchID,sRoleName,sEngRoleName,iOrder,sDesc,FK_iFunctionID,sImgPath,sIconPath,intShortCutKey,isTabView,sParameterList,isMultiview,bEnabled) VALUES(" + Conversions.ToString(pv_iDesParentRoleID) + ",N'" + globalModule.gv_sBranchID + "',N'", pv_DR["sRoleName"]), "',N'"), pv_DR["sEngRoleName"]), "',"), pv_iOrder), ",N'"), pv_DR["sDesc"]), "',"), pv_DR["FK_iFunctionID"]), ",N'"), pv_DR["sImgPath"]), "',N'"), pv_DR["sIconPath"]), "',"), pv_DR["intShortCutKey"]), ","), pv_DR["isTabView"]), ",N'"), pv_DR["sParameterList"]), "',"), pv_DR["isMultiview"]), ","), pv_DR["bEnabled"]), " )"));
					SqlCommand sv_oCmd = new SqlCommand(this.mv_sSql, globalVariables.SqlConn);
					sv_oCmd.ExecuteNonQuery();
					DataRow sv_oDR = globalModule.gv_dsRole.Tables[0].NewRow();
					DataRow dataRow = sv_oDR;
					dataRow["iRole"] = this.iGetNewestRole();
					dataRow["iParentRole"] = pv_iDesParentRoleID;
					dataRow["sRoleName"] = RuntimeHelpers.GetObjectValue(pv_DR["sRoleName"]);
					dataRow["sEngRoleName"] = RuntimeHelpers.GetObjectValue(pv_DR["sEngRoleName"]);
					dataRow["sImgPath"] = RuntimeHelpers.GetObjectValue(pv_DR["sImgPath"]);
					dataRow["sIconPath"] = RuntimeHelpers.GetObjectValue(pv_DR["sIconPath"]);
					dataRow["intShortCutKey"] = RuntimeHelpers.GetObjectValue(pv_DR["intShortCutKey"]);
					dataRow["iOrder"] = pv_iOrder;
					dataRow["sDesc"] = RuntimeHelpers.GetObjectValue(pv_DR["sDesc"]);
					dataRow["FK_iFunctionID"] = RuntimeHelpers.GetObjectValue(pv_DR["FK_iFunctionID"]);
					dataRow["sFunctionName"] = RuntimeHelpers.GetObjectValue(pv_DR["sFunctionName"]);
					dataRow["sDLLName"] = RuntimeHelpers.GetObjectValue(pv_DR["sDLLName"]);
					dataRow["isTabView"] = RuntimeHelpers.GetObjectValue(pv_DR["isTabView"]);
					dataRow["sParameterList"] = RuntimeHelpers.GetObjectValue(pv_DR["sParameterList"]);
					dataRow["isMultiview"] = RuntimeHelpers.GetObjectValue(pv_DR["isMultiview"]);
					dataRow["bEnabled"] = RuntimeHelpers.GetObjectValue(pv_DR["bEnabled"]);
					dataRow["sFormName"] = RuntimeHelpers.GetObjectValue(pv_DR["sFormName"]);
					globalModule.gv_dsRole.Tables[0].Rows.Add(sv_oDR);
					globalModule.gv_dsRole.Tables[0].AcceptChanges();
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00005EF0 File Offset: 0x000042F0
		public bool bUpdateImgPath(int pv_iRoleID, string pv_sFieldName, string pv_sValue)
		{
			bool bUpdateImgPath;
			try
			{
				this.mv_sSql = string.Concat(new string[]
				{
					"UPDATE Sys_ROLES SET ",
					pv_sFieldName,
					"=N'",
					pv_sValue,
					"' WHERE iRole=",
					Conversions.ToString(pv_iRoleID),
					" AND FP_sBranchID=N'",
					globalModule.gv_sBranchID,
					"'"
				});
				SqlCommand sv_oCmd = new SqlCommand(this.mv_sSql, globalVariables.SqlConn);
				sv_oCmd.ExecuteNonQuery();
				bUpdateImgPath = true;
			}
			catch (Exception ex)
			{
				bUpdateImgPath = false;
			}
			return bUpdateImgPath;
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00005FA8 File Offset: 0x000043A8
		public bool bUpdateField(string pv_sTableName, string pv_sSetValueForField, string pv_sCondition)
		{
			bool bUpdateField;
			try
			{
				this.mv_sSql = string.Concat(new string[]
				{
					"UPDATE ",
					pv_sTableName,
					"  SET ",
					pv_sSetValueForField,
					"  WHERE ",
					pv_sCondition,
					" AND FP_sBranchID=N'",
					globalModule.gv_sBranchID,
					"'"
				});
				SqlCommand sv_oCmd = new SqlCommand(this.mv_sSql, globalVariables.SqlConn);
				sv_oCmd.ExecuteNonQuery();
				bUpdateField = true;
			}
			catch (Exception ex)
			{
				bUpdateField = false;
			}
			return bUpdateField;
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00006058 File Offset: 0x00004458
		public bool bDeleteRoleOfUser(string pv_sUID, int pv_iRoleID)
		{
			bool bDeleteRoleOfUser;
			try
			{
				this.mv_sSql = string.Concat(new string[]
				{
					"DELETE from Sys_ROLESFORUSERS WHERE sUID=N'",
					pv_sUID,
					"' AND iRoleID=",
					Conversions.ToString(pv_iRoleID),
					" AND FP_sBranchID=N'",
					globalModule.gv_sBranchID,
					"'"
				});
				SqlCommand sv_oCmd = new SqlCommand(this.mv_sSql, globalVariables.SqlConn);
				sv_oCmd.ExecuteNonQuery();
				bDeleteRoleOfUser = true;
			}
			catch (Exception ex)
			{
				bDeleteRoleOfUser = false;
			}
			return bDeleteRoleOfUser;
		}

		// Token: 0x0600004A RID: 74 RVA: 0x00006100 File Offset: 0x00004500
		public bool bDeleteRoleOfGroupUser(int pv_GroupID, int pv_iRoleID)
		{
			bool bDeleteRoleOfGroupUser;
			try
			{
				this.mv_sSql = string.Concat(new string[]
				{
					"DELETE from Sys_GROUPROLES WHERE GROUPID=",
					Conversions.ToString(pv_GroupID),
					" AND RoleID=",
					Conversions.ToString(pv_iRoleID),
					" AND BranchID=N'",
					globalModule.gv_sBranchID,
					"'"
				});
				SqlCommand sv_oCmd = new SqlCommand(this.mv_sSql, globalVariables.SqlConn);
				sv_oCmd.ExecuteNonQuery();
				bDeleteRoleOfGroupUser = true;
			}
			catch (Exception ex)
			{
				bDeleteRoleOfGroupUser = false;
			}
			return bDeleteRoleOfGroupUser;
		}

		// Token: 0x0600004B RID: 75 RVA: 0x000061B0 File Offset: 0x000045B0
		public bool bIsexited(int pv_intRoleID)
		{
			DataSet sv_ds = new DataSet();
			bool bIsexited;
			try
			{
				this.mv_sSql = string.Concat(new string[]
				{
					"SELECT * from Sys_ROLES WHERE iRole=",
					Conversions.ToString(pv_intRoleID),
					" AND FP_sBranchID=N'",
					globalModule.gv_sBranchID,
					"'"
				});
				SqlDataAdapter sv_DA = new SqlDataAdapter(this.mv_sSql, globalVariables.SqlConn);
				sv_DA.Fill(sv_ds, "Sys_ROLES");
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

		// Token: 0x04000013 RID: 19
		private string mv_sSql;
	}
}
