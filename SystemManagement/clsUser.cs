using System;
using System.Data;
using System.Data.SqlClient;
using AppLogger;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using VNS.Libs;

namespace VietBaIT.HISLink.SystemManagement
{
	// Token: 0x0200000D RID: 13
	public class clsUser
	{
		// Token: 0x06000055 RID: 85 RVA: 0x00006AC8 File Offset: 0x00004EC8
		public clsUser()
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

		// Token: 0x06000056 RID: 86 RVA: 0x00006B18 File Offset: 0x00004F18
		public bool InsertUser(string pv_sBranchID, string pv_sUID, string pv_sFullName, string pv_spwd, int pv_intSecurityLevel, string pv_sDepart, string pv_sDesc, bool pv_bAdmin = false)
		{
			if (pv_bAdmin)
			{
				bool flag = this.bIsExistedAmin(pv_sUID);
				if (flag)
				{
					return false;
				}
			}
			else
			{
				bool flag = this.bIsExisted(pv_sUID, pv_sBranchID);
				if (flag)
				{
					return false;
				}
			}
			if (pv_bAdmin)
			{
				this.mv_sSql = string.Concat(new string[]
				{
					"INSERT INTO Sys_ADMINISTRATOR (PK_sAdminID,FP_sBranchID,PK_sCreator,sPWD,iMonth,iYear) VALUES(N'",
					pv_sUID,
					"',N'",
					pv_sBranchID,
					"',N'Administrator',N'",
					pv_spwd,
					"',10,2006)"
				});
			}
			else
			{
				this.mv_sSql = string.Concat(new string[]
				{
					"INSERT INTO Sys_USERS(PK_sUID,FP_sBranchID,sPWD,sFullName,sDepart,iSecurityLevel,sDesc) VALUES(N'",
					pv_sUID,
					"',N'",
					pv_sBranchID,
					"',N'",
					pv_spwd,
					"',N'",
					pv_sFullName,
					"',N'",
					pv_sDepart,
					"',",
					Conversions.ToString(pv_intSecurityLevel),
					",N'",
					pv_sDesc,
					"')"
				});
			}
			bool InsertUser;
			try
			{
				SqlCommand sv_oCmd = new SqlCommand(this.mv_sSql, globalVariables.SqlConn);
				sv_oCmd.ExecuteNonQuery();
				InsertUser = true;
			}
			catch (Exception ex)
			{
				InsertUser = false;
			}
			return InsertUser;
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00006C8C File Offset: 0x0000508C
		public int InsertGroup(string pv_sBranchID, string pv_GroupName, string pv_sDesc, bool pv_bAdmin = false)
		{
			bool flag = this.bIsExistedGroup(pv_GroupName.Trim(), pv_sBranchID);
			int InsertGroup;
			if (flag)
			{
				InsertGroup = -1;
			}
			else
			{
				this.mv_sSql = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("INSERT INTO Sys_GROUPS(BranchID,GroupName,[Desc],IsAdmin) VALUES(N'" + pv_sBranchID + "',N'" + pv_GroupName + "',N'" + pv_sDesc + "',", Interaction.IIf(pv_bAdmin, 1, 0)), ")"));
				try
				{
					SqlCommand sv_oCmd = new SqlCommand(this.mv_sSql, globalVariables.SqlConn);
					sv_oCmd.ExecuteNonQuery();
					InsertGroup = globalModule.getExactlyMaxID("GroupID", "Sys_Groups");
				}
				catch (Exception ex)
				{
					InsertGroup = -1;
				}
			}
			return InsertGroup;
		}

		// Token: 0x06000058 RID: 88 RVA: 0x00006D6C File Offset: 0x0000516C
		public bool InsertMemberOfGroup(string pv_sBranchID, int GroupID, string UID)
		{
			this.mv_sSql = string.Concat(new string[]
			{
				"INSERT INTO Sys_GROUPUser(BranchID,GroupID,UserID) VALUES(N'",
				pv_sBranchID,
				"',",
				Conversions.ToString(GroupID),
				",N'",
				UID,
				"')"
			});
			bool InsertMemberOfGroup;
			try
			{
				SqlCommand sv_oCmd = new SqlCommand(this.mv_sSql, globalVariables.SqlConn);
				sv_oCmd.ExecuteNonQuery();
				InsertMemberOfGroup = true;
			}
			catch (Exception ex)
			{
				InsertMemberOfGroup = false;
			}
			return InsertMemberOfGroup;
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00006E10 File Offset: 0x00005210
		public int InsertDelegate(string MainUser, string DelegateUser)
		{
			this.mv_sSql = string.Concat(new string[]
			{
				"INSERT INTO Sys_DelegateUser(BranchID,MainUser,DelegateUser) VALUES(N'",
				globalModule.gv_sBranchID,
				"',N'",
				MainUser,
				"',N'",
				DelegateUser,
				"')"
			});
			int InsertDelegate;
			try
			{
				SqlCommand sv_oCmd = new SqlCommand(this.mv_sSql, globalVariables.SqlConn);
				sv_oCmd.ExecuteNonQuery();
				InsertDelegate = globalModule.getExactlyMaxID("ID", "Sys_DelegateUser");
			}
			catch (Exception ex)
			{
				InsertDelegate = -1;
			}
			return InsertDelegate;
		}

		// Token: 0x0600005A RID: 90 RVA: 0x00006EC0 File Offset: 0x000052C0
		public bool UpdateUser(string pv_sBranchID, string pv_sUID, string pv_sFullName, string pv_sDepart, string pv_sDesc)
		{
			this.mv_sSql = string.Concat(new string[]
			{
				"UPDATE Sys_USERS SET sFullName=N'",
				pv_sFullName,
				"',sDepart=N'",
				pv_sDepart,
				"',sDesc=N'",
				pv_sDesc,
				"' WHERE PK_sUID=N'",
				pv_sUID,
				"' AND FP_sBranchID=N'",
				pv_sBranchID,
				"'"
			});
			bool UpdateUser;
			try
			{
				SqlCommand sv_oCmd = new SqlCommand(this.mv_sSql, globalVariables.SqlConn);
				sv_oCmd.ExecuteNonQuery();
				UpdateUser = true;
			}
			catch (Exception ex)
			{
				UpdateUser = false;
			}
			return UpdateUser;
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00006F80 File Offset: 0x00005380
		public bool UpdateGroup(string pv_sBranchID, int GroupID, string GroupName, string pv_sDesc, short IsAdmin)
		{
			bool flag = this.bIsExistedGroupWithName(GroupID, GroupName, pv_sBranchID);
			bool UpdateGroup;
			if (flag)
			{
				UpdateGroup = false;
			}
			else
			{
				this.mv_sSql = string.Concat(new string[]
				{
					"UPDATE Sys_GROUPS SET GROUPNAME=N'",
					GroupName,
					"',[Desc]=N'",
					pv_sDesc,
					"',IsAdmin=",
					Conversions.ToString((int)IsAdmin),
					" WHERE GroupID=",
					Conversions.ToString(GroupID),
					" AND BranchID=N'",
					pv_sBranchID,
					"'"
				});
				try
				{
					SqlCommand sv_oCmd = new SqlCommand(this.mv_sSql, globalVariables.SqlConn);
					sv_oCmd.ExecuteNonQuery();
					UpdateGroup = true;
				}
				catch (Exception ex)
				{
					UpdateGroup = false;
				}
			}
			return UpdateGroup;
		}

		// Token: 0x0600005C RID: 92 RVA: 0x00007060 File Offset: 0x00005460
		public bool bDeleteUser(string pv_sUID)
		{
			this.mv_sSql = string.Concat(new string[]
			{
				"DELETE FROM  Sys_USERS  WHERE PK_sUID=N'",
				pv_sUID,
				"' AND FP_sBranchID=N'",
				globalModule.gv_sBranchID,
				"'"
			});
			bool bDeleteUser;
			try
			{
				SqlCommand sv_oCmd = new SqlCommand(this.mv_sSql, globalVariables.SqlConn);
				sv_oCmd.ExecuteNonQuery();
				this.mv_sSql = string.Concat(new string[]
				{
					"DELETE FROM  Sys_GroupUser  WHERE UserID=N'",
					pv_sUID,
					"' AND BranchID=N'",
					globalModule.gv_sBranchID,
					"'"
				});
				sv_oCmd.CommandText = this.mv_sSql;
				sv_oCmd.ExecuteNonQuery();
				this.mv_sSql = string.Concat(new string[]
				{
					"DELETE FROM  Sys_RolesForUsers  WHERE sUID=N'",
					pv_sUID,
					"' AND FP_sBranchID=N'",
					globalModule.gv_sBranchID,
					"'"
				});
				sv_oCmd.CommandText = this.mv_sSql;
				sv_oCmd.ExecuteNonQuery();
				bDeleteUser = true;
			}
			catch (Exception ex)
			{
				bDeleteUser = false;
			}
			return bDeleteUser;
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00007194 File Offset: 0x00005594
		public bool bDeleteGroup(int GroupID)
		{
			this.mv_sSql = string.Concat(new string[]
			{
				"DELETE FROM  Sys_Groups  WHERE GroupID=",
				Conversions.ToString(GroupID),
				" AND BranchID=N'",
				globalModule.gv_sBranchID,
				"'"
			});
			bool bDeleteGroup;
			try
			{
				SqlCommand sv_oCmd = new SqlCommand(this.mv_sSql, globalVariables.SqlConn);
				sv_oCmd.ExecuteNonQuery();
				this.mv_sSql = string.Concat(new string[]
				{
					"DELETE FROM  Sys_GroupUser  WHERE GroupID=",
					Conversions.ToString(GroupID),
					" AND BranchID=N'",
					globalModule.gv_sBranchID,
					"'"
				});
				sv_oCmd.CommandText = this.mv_sSql;
				sv_oCmd.ExecuteNonQuery();
				this.mv_sSql = string.Concat(new string[]
				{
					"DELETE FROM  Sys_GroupRoles  WHERE GroupID=",
					Conversions.ToString(GroupID),
					" AND BranchID=N'",
					globalModule.gv_sBranchID,
					"'"
				});
				sv_oCmd.CommandText = this.mv_sSql;
				sv_oCmd.ExecuteNonQuery();
				bDeleteGroup = true;
			}
			catch (Exception ex)
			{
				bDeleteGroup = false;
			}
			return bDeleteGroup;
		}

		// Token: 0x0600005E RID: 94 RVA: 0x000072D8 File Offset: 0x000056D8
		public DataSet dsGetGroupUserInfor(int pv_GroupID)
		{
			DataSet sv_DS = new DataSet();
			this.mv_sSql = string.Concat(new string[]
			{
				"SELECT * FROM  Sys_GROUPS  WHERE GroupID=",
				Conversions.ToString(pv_GroupID),
				" AND BranchID=N'",
				globalModule.gv_sBranchID,
				"'"
			});
			DataSet dsGetGroupUserInfor;
			try
			{
				SqlDataAdapter sv_DA = new SqlDataAdapter(this.mv_sSql, globalVariables.SqlConn);
				sv_DA.Fill(sv_DS, "Sys_GROUPS");
				dsGetGroupUserInfor = sv_DS;
			}
			catch (Exception ex)
			{
				dsGetGroupUserInfor = null;
			}
			return dsGetGroupUserInfor;
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00007384 File Offset: 0x00005784
		public DataSet dsGetMemberOfGroup(int pv_GroupID)
		{
			DataSet sv_DS = new DataSet();
			this.mv_sSql = string.Concat(new string[]
			{
				"SELECT * FROM  Sys_GROUPUser  WHERE GroupID=",
				Conversions.ToString(pv_GroupID),
				" AND BranchID=N'",
				globalModule.gv_sBranchID,
				"'"
			});
			DataSet dsGetMemberOfGroup;
			try
			{
				SqlDataAdapter sv_DA = new SqlDataAdapter(this.mv_sSql, globalVariables.SqlConn);
				sv_DA.Fill(sv_DS, "Sys_GROUPUser");
				dsGetMemberOfGroup = sv_DS;
			}
			catch (Exception ex)
			{
				dsGetMemberOfGroup = null;
			}
			return dsGetMemberOfGroup;
		}

		// Token: 0x06000060 RID: 96 RVA: 0x00007430 File Offset: 0x00005830
		public bool DeleteMemberOfGroup(int pv_GroupID, string UID)
		{
			this.mv_sSql = string.Concat(new string[]
			{
				"DELETE  FROM  Sys_GROUPUser  WHERE GroupID=",
				Conversions.ToString(pv_GroupID),
				" AND UserID=N'",
				UID,
				"' AND BranchID=N'",
				globalModule.gv_sBranchID,
				"'"
			});
			bool DeleteMemberOfGroup;
			try
			{
				SqlCommand Cmd = new SqlCommand(this.mv_sSql, globalVariables.SqlConn);
				Cmd.ExecuteNonQuery();
				DeleteMemberOfGroup = true;
			}
			catch (Exception ex)
			{
				DeleteMemberOfGroup = false;
			}
			return DeleteMemberOfGroup;
		}

		// Token: 0x06000061 RID: 97 RVA: 0x000074D8 File Offset: 0x000058D8
		public bool DeleteMemberOfGroup(string pv_GroupName, string UID)
		{
			this.mv_sSql = string.Concat(new string[]
			{
				"DELETE  FROM  Sys_GROUPUser  WHERE GroupID in(Select GroupID from Sys_Groups Where upper(GroupName)=N'",
				pv_GroupName.Trim().ToUpper(),
				"' AND BranchID=N'",
				globalModule.gv_sBranchID,
				"') AND UserID=N'",
				UID,
				"' AND BranchID=N'",
				globalModule.gv_sBranchID,
				"'"
			});
			bool DeleteMemberOfGroup;
			try
			{
				SqlCommand Cmd = new SqlCommand(this.mv_sSql, globalVariables.SqlConn);
				Cmd.ExecuteNonQuery();
				DeleteMemberOfGroup = true;
			}
			catch (Exception ex)
			{
				DeleteMemberOfGroup = false;
			}
			return DeleteMemberOfGroup;
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00007598 File Offset: 0x00005998
		public bool DeleteAllMemberOfGroup(int pv_GroupID)
		{
			this.mv_sSql = string.Concat(new string[]
			{
				"DELETE  FROM  Sys_GROUPUser  WHERE GroupID=",
				Conversions.ToString(pv_GroupID),
				" AND BranchID=N'",
				globalModule.gv_sBranchID,
				"'"
			});
			bool DeleteAllMemberOfGroup;
			try
			{
				SqlCommand Cmd = new SqlCommand(this.mv_sSql, globalVariables.SqlConn);
				Cmd.ExecuteNonQuery();
				DeleteAllMemberOfGroup = true;
			}
			catch (Exception ex)
			{
				DeleteAllMemberOfGroup = false;
			}
			return DeleteAllMemberOfGroup;
		}

		// Token: 0x06000063 RID: 99 RVA: 0x00007630 File Offset: 0x00005A30
		public bool DeleteAllDelegateOfUser(string UID)
		{
			this.mv_sSql = string.Concat(new string[]
			{
				"DELETE  FROM  Sys_Delegate  WHERE MainUser=N'",
				UID,
				"' AND BranchID=N'",
				globalModule.gv_sBranchID,
				"'"
			});
			bool DeleteAllDelegateOfUser;
			try
			{
				SqlCommand Cmd = new SqlCommand(this.mv_sSql, globalVariables.SqlConn);
				Cmd.ExecuteNonQuery();
				DeleteAllDelegateOfUser = true;
			}
			catch (Exception ex)
			{
				DeleteAllDelegateOfUser = false;
			}
			return DeleteAllDelegateOfUser;
		}

		// Token: 0x06000064 RID: 100 RVA: 0x000076C4 File Offset: 0x00005AC4
		public bool DeleteAllGroupOfMember(string UID)
		{
			this.mv_sSql = string.Concat(new string[]
			{
				"DELETE  FROM  Sys_GROUPUser  WHERE upper(UserID)=N'",
				UID.Trim().ToUpper(),
				"' AND BranchID=N'",
				globalModule.gv_sBranchID,
				"'"
			});
			bool DeleteAllGroupOfMember;
			try
			{
				SqlCommand Cmd = new SqlCommand(this.mv_sSql, globalVariables.SqlConn);
				Cmd.ExecuteNonQuery();
				DeleteAllGroupOfMember = true;
			}
			catch (Exception ex)
			{
				DeleteAllGroupOfMember = false;
			}
			return DeleteAllGroupOfMember;
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00007764 File Offset: 0x00005B64
		public DataSet dsGetUserInfor(string pv_sUID)
		{
			DataSet sv_DS = new DataSet();
			this.mv_sSql = string.Concat(new string[]
			{
				"SELECT * FROM  Sys_USERS  WHERE PK_sUID=N'",
				pv_sUID,
				"' AND FP_sBranchID=N'",
				globalModule.gv_sBranchID,
				"'"
			});
			DataSet dsGetUserInfor;
			try
			{
				SqlDataAdapter sv_DA = new SqlDataAdapter(this.mv_sSql, globalVariables.SqlConn);
				sv_DA.Fill(sv_DS, "Sys_USERS");
				dsGetUserInfor = sv_DS;
			}
			catch (Exception ex)
			{
				dsGetUserInfor = null;
			}
			return dsGetUserInfor;
		}

		// Token: 0x06000066 RID: 102 RVA: 0x0000780C File Offset: 0x00005C0C
		public bool bChangePassword(string pv_sUID, string pv_sNewPWD)
		{
			Encrypt sv_oEncrypt = new Encrypt(globalModule.gv_sSymmetricAlgorithmName);
			this.mv_sSql = string.Concat(new string[]
			{
				"UPDATE Sys_USERS SET sPWD=N'",
				sv_oEncrypt.Mahoa(pv_sNewPWD),
				"' WHERE PK_sUID=N'",
				pv_sUID,
				"' AND FP_sBranchID=N'",
				globalModule.gv_sBranchID,
				"'"
			});
			bool bChangePassword;
			try
			{
				SqlCommand sv_oCmd = new SqlCommand(this.mv_sSql, globalVariables.SqlConn);
				sv_oCmd.ExecuteNonQuery();
				bChangePassword = true;
			}
			catch (Exception ex)
			{
				bChangePassword = false;
			}
			return bChangePassword;
		}

		// Token: 0x06000067 RID: 103 RVA: 0x000078C8 File Offset: 0x00005CC8
		public bool bChangePasswordForAdmin(string pv_sUID, string pv_sNewPWD)
		{
			Encrypt sv_oEncrypt = new Encrypt(globalModule.gv_sSymmetricAlgorithmName);
			this.mv_sSql = string.Concat(new string[]
			{
				"UPDATE Sys_ADMINISTRATOR SET sPWD=N'",
				pv_sNewPWD,
				"' WHERE PK_sAdminID=N'",
				pv_sUID,
				"' AND FP_sBranchID=N'",
				globalModule.gv_sBranchID,
				"'"
			});
			bool bChangePasswordForAdmin;
			try
			{
				SqlCommand sv_oCmd = new SqlCommand(this.mv_sSql, globalVariables.SqlConn);
				sv_oCmd.ExecuteNonQuery();
				bChangePasswordForAdmin = true;
			}
			catch (Exception ex)
			{
				bChangePasswordForAdmin = false;
			}
			return bChangePasswordForAdmin;
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00007980 File Offset: 0x00005D80
		public bool bClearAllPassword(string pv_sNewPWD)
		{
			Encrypt sv_oEncrypt = new Encrypt(globalModule.gv_sSymmetricAlgorithmName);
			this.mv_sSql = string.Concat(new string[]
			{
				"UPDATE Sys_USERS SET sPWD=N'",
				sv_oEncrypt.Mahoa(pv_sNewPWD),
				"' WHERE FP_sBranchID=N'",
				globalModule.gv_sBranchID,
				"'"
			});
			bool bClearAllPassword;
			try
			{
				SqlCommand sv_oCmd = new SqlCommand(this.mv_sSql, globalVariables.SqlConn);
				sv_oCmd.ExecuteNonQuery();
				bClearAllPassword = true;
			}
			catch (Exception ex)
			{
				bClearAllPassword = false;
			}
			return bClearAllPassword;
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00007A2C File Offset: 0x00005E2C
		public bool bLoginSuccess(int pv_sUID, string pv_sPWD)
		{
			DataSet sv_oDS = new DataSet();
			this.mv_sSql = string.Concat(new string[]
			{
				"SELECT *  from Sys_USERS  WHERE PK_sUID=N'",
				Conversions.ToString(pv_sUID),
				"' AND sPWD=N'",
				pv_sPWD,
				"' AND FP_sBranchID=N'",
				globalModule.gv_sBranchID,
				"'"
			});
			bool bLoginSuccess;
			try
			{
				SqlDataAdapter sv_oDA = new SqlDataAdapter(this.mv_sSql, globalVariables.SqlConn);
				sv_oDA.Fill(sv_oDS, "Sys_USERS");
				bool flag = sv_oDS.Tables[0].Rows.Count > 0;
				if (flag)
				{
					bLoginSuccess = true;
				}
				else
				{
					bLoginSuccess = false;
				}
			}
			catch (Exception ex)
			{
				bLoginSuccess = false;
			}
			return bLoginSuccess;
		}

		// Token: 0x0600006A RID: 106 RVA: 0x00007B10 File Offset: 0x00005F10
		public DataSet dsGetAllUser()
		{
			DataSet sv_oDS = new DataSet();
			DataSet dsGetAllUser;
			try
			{
				this.mv_sSql = "SELECT * from Sys_USERS WHERE FP_sBranchID=N'" + globalModule.gv_sBranchID + "' order by PK_sUID ASC";
				SqlDataAdapter sv_oDA = new SqlDataAdapter(this.mv_sSql, globalVariables.SqlConn);
				sv_oDA.Fill(sv_oDS, "Sys_USERS");
				dsGetAllUser = sv_oDS;
			}
			catch (Exception ex)
			{
				NLogAction.Log.Trace("dsGetAllUser.Exception-->" + ex.Message);
			}
			return dsGetAllUser;
		}

		// Token: 0x0600006B RID: 107 RVA: 0x00007BA0 File Offset: 0x00005FA0
		public DataSet dsGetAllGroupUser()
		{
			DataSet sv_oDS = new DataSet();
			DataSet dsGetAllGroupUser;
			try
			{
				this.mv_sSql = "SELECT * from Sys_Groups WHERE BranchID=N'" + globalModule.gv_sBranchID + "' order by GroupName ASC";
				SqlDataAdapter sv_oDA = new SqlDataAdapter(this.mv_sSql, globalVariables.SqlConn);
				sv_oDA.Fill(sv_oDS, "Sys_Groups");
				dsGetAllGroupUser = sv_oDS;
			}
			catch (Exception ex)
			{
				NLogAction.Log.Trace("dsGetAllGroupUser.Exception-->" + ex.Message);
			}
			return dsGetAllGroupUser;
		}

		// Token: 0x0600006C RID: 108 RVA: 0x00007C30 File Offset: 0x00006030
		public DataSet dsGetDelegate()
		{
			DataSet sv_oDS = new DataSet();
			DataSet dsGetDelegate;
			try
			{
				this.mv_sSql = "SELECT * from Sys_DelegateUser P WHERE BranchID=N'" + globalModule.gv_sBranchID + "' order by MainUser ASC";
				SqlDataAdapter sv_oDA = new SqlDataAdapter(this.mv_sSql, globalVariables.SqlConn);
				sv_oDA.Fill(sv_oDS, "Sys_DelegateUser");
				dsGetDelegate = sv_oDS;
			}
			catch (Exception ex)
			{
			}
			return dsGetDelegate;
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00007CA4 File Offset: 0x000060A4
		public DataSet dsGetAllGroupMember()
		{
			DataSet sv_oDS = new DataSet();
			DataSet dsGetAllGroupMember;
			try
			{
				this.mv_sSql = "SELECT *,(select TOP 1 GroupName from Sys_Groups where GroupID=P.GroupID) as GroupName from Sys_GroupUser P WHERE BranchID=N'" + globalModule.gv_sBranchID + "' order by UserID ASC";
				SqlDataAdapter sv_oDA = new SqlDataAdapter(this.mv_sSql, globalVariables.SqlConn);
				sv_oDA.Fill(sv_oDS, "Sys_GroupUser");
				dsGetAllGroupMember = sv_oDS;
			}
			catch (Exception ex)
			{
			}
			return dsGetAllGroupMember;
		}

		// Token: 0x0600006E RID: 110 RVA: 0x00007D18 File Offset: 0x00006118
		public bool bIsExisted(string pv_sUID, string pv_sBranchID)
		{
			DataSet sv_oDS = new DataSet();
			bool bIsExisted;
			try
			{
				this.mv_sSql = string.Concat(new string[]
				{
					"SELECT * from Sys_USERS WHERE PK_sUID =N'",
					pv_sUID,
					"' AND FP_sBranchID=N'",
					pv_sBranchID,
					"'"
				});
				SqlDataAdapter sv_oDA = new SqlDataAdapter(this.mv_sSql, globalVariables.SqlConn);
				sv_oDA.Fill(sv_oDS, "Sys_USERS");
				bool flag = sv_oDS.Tables[0].Rows.Count > 0;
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

		// Token: 0x0600006F RID: 111 RVA: 0x00007DE4 File Offset: 0x000061E4
		public bool bIsExistedGroup(string GroupName, string pv_sBranchID)
		{
			DataSet sv_oDS = new DataSet();
			bool bIsExistedGroup;
			try
			{
				this.mv_sSql = string.Concat(new string[]
				{
					"SELECT * from Sys_Groups WHERE upper(GroupName) =N'",
					GroupName.ToUpper(),
					"' AND BranchID=N'",
					pv_sBranchID,
					"'"
				});
				SqlDataAdapter sv_oDA = new SqlDataAdapter(this.mv_sSql, globalVariables.SqlConn);
				sv_oDA.Fill(sv_oDS, "Sys_Groups");
				bool flag = sv_oDS.Tables[0].Rows.Count > 0;
				if (flag)
				{
					bIsExistedGroup = true;
				}
				else
				{
					bIsExistedGroup = false;
				}
			}
			catch (Exception ex)
			{
				bIsExistedGroup = false;
			}
			return bIsExistedGroup;
		}

		// Token: 0x06000070 RID: 112 RVA: 0x00007EB4 File Offset: 0x000062B4
		public bool bIsExistedGroupWithName(int GroupID, string GroupName, string pv_sBranchID)
		{
			DataSet sv_oDS = new DataSet();
			bool bIsExistedGroupWithName;
			try
			{
				this.mv_sSql = string.Concat(new string[]
				{
					"SELECT * from Sys_Groups WHERE upper(GroupName) =N'",
					GroupName.ToUpper(),
					"' AND BranchID=N'",
					pv_sBranchID,
					"' AND GroupID<>",
					Conversions.ToString(GroupID)
				});
				SqlDataAdapter sv_oDA = new SqlDataAdapter(this.mv_sSql, globalVariables.SqlConn);
				sv_oDA.Fill(sv_oDS, "Sys_Groups");
				bool flag = sv_oDS.Tables[0].Rows.Count > 0;
				if (flag)
				{
					bIsExistedGroupWithName = true;
				}
				else
				{
					bIsExistedGroupWithName = false;
				}
			}
			catch (Exception ex)
			{
				bIsExistedGroupWithName = false;
			}
			return bIsExistedGroupWithName;
		}

		// Token: 0x06000071 RID: 113 RVA: 0x00007F90 File Offset: 0x00006390
		public bool bIsExistedAmin(string pv_sUID)
		{
			DataSet sv_oDS = new DataSet();
			bool bIsExistedAmin;
			try
			{
				this.mv_sSql = string.Concat(new string[]
				{
					"SELECT * from Sys_Administrator WHERE PK_sAdminID =N'",
					pv_sUID,
					"' AND FP_sBranchID=N'",
					globalModule.gv_sBranchID,
					"'"
				});
				SqlDataAdapter sv_oDA = new SqlDataAdapter(this.mv_sSql, globalVariables.SqlConn);
				sv_oDA.Fill(sv_oDS, "Sys_Administrator");
				bool flag = sv_oDS.Tables[0].Rows.Count > 0;
				if (flag)
				{
					bIsExistedAmin = true;
				}
				else
				{
					bIsExistedAmin = false;
				}
			}
			catch (Exception ex)
			{
				NLogAction.Log.Trace("Check bIsExistedAmin.Exception-->" + ex.Message);
				bIsExistedAmin = false;
			}
			return bIsExistedAmin;
		}

		// Token: 0x06000072 RID: 114 RVA: 0x00008078 File Offset: 0x00006478
		public void UpdateSecurity(string pv_sUID, byte pv_iSecurityLevel)
		{
			try
			{
				this.mv_sSql = string.Concat(new string[]
				{
					"UPDATE Sys_Users set iSecurityLevel =",
					Conversions.ToString(pv_iSecurityLevel),
					" WHERE upper(PK_sUID) =N'",
					pv_sUID,
					"' AND FP_sBranchID=N'",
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

		// Token: 0x06000073 RID: 115 RVA: 0x00008114 File Offset: 0x00006514
		public void UpdateSecurityOfGroup(int pv_GroupID, byte pv_iSecurityLevel)
		{
			try
			{
				this.mv_sSql = string.Concat(new string[]
				{
					"UPDATE Sys_Groups set IsAdmin =",
					Conversions.ToString(pv_iSecurityLevel),
					" WHERE GroupID=",
					Conversions.ToString(pv_GroupID),
					" AND BranchID=N'",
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

		// Token: 0x06000074 RID: 116 RVA: 0x000081B4 File Offset: 0x000065B4
		public void UpdateSecurityForGroup(int pv_GroupID, byte pv_iSecurityLevel)
		{
			try
			{
				this.mv_sSql = string.Concat(new string[]
				{
					"UPDATE Sys_Groups set IsAdmin =",
					Conversions.ToString(pv_iSecurityLevel),
					" WHERE GroupID=",
					Conversions.ToString(pv_GroupID),
					" AND BranchID=N'",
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

		// Token: 0x06000075 RID: 117 RVA: 0x00008254 File Offset: 0x00006654
		public int iGetSecurityLevel(string pv_sUID)
		{
			DataSet sv_oDS = new DataSet();
			this.mv_sSql = string.Concat(new string[]
			{
				"SELECT iSecurityLevel from Sys_Users  WHERE upper(PK_sUID)=N'",
				pv_sUID,
				"'  AND FP_sBranchID=N'",
				globalModule.gv_sBranchID,
				"'"
			});
			int iGetSecurityLevel;
			try
			{
				SqlDataAdapter sv_oDA = new SqlDataAdapter(this.mv_sSql, globalVariables.SqlConn);
				sv_oDA.Fill(sv_oDS, "Sys_Users");
				bool flag = sv_oDS.Tables[0].Rows.Count > 0;
				if (flag)
				{
					iGetSecurityLevel = Conversions.ToInteger(sv_oDS.Tables[0].Rows[0]["iSecurityLevel"]);
				}
				else
				{
					iGetSecurityLevel = 0;
				}
			}
			catch (Exception ex)
			{
				iGetSecurityLevel = 0;
			}
			return iGetSecurityLevel;
		}

		// Token: 0x06000076 RID: 118 RVA: 0x00008348 File Offset: 0x00006748
		public int iGetSecurityLevelOfGroup(int GroupID)
		{
			DataSet sv_oDS = new DataSet();
			this.mv_sSql = string.Concat(new string[]
			{
				"SELECT IsAdmin from Sys_Groups  WHERE GroupID=",
				Conversions.ToString(GroupID),
				"'  AND BranchID=N'",
				globalModule.gv_sBranchID,
				"'"
			});
			int iGetSecurityLevelOfGroup;
			try
			{
				SqlDataAdapter sv_oDA = new SqlDataAdapter(this.mv_sSql, globalVariables.SqlConn);
				sv_oDA.Fill(sv_oDS, "Sys_Groups");
				bool flag = sv_oDS.Tables[0].Rows.Count > 0;
				if (flag)
				{
					iGetSecurityLevelOfGroup = Conversions.ToInteger(sv_oDS.Tables[0].Rows[0]["IsAdmin"]);
				}
				else
				{
					iGetSecurityLevelOfGroup = 0;
				}
			}
			catch (Exception ex)
			{
				iGetSecurityLevelOfGroup = 0;
			}
			return iGetSecurityLevelOfGroup;
		}

		// Token: 0x06000077 RID: 119 RVA: 0x00008440 File Offset: 0x00006840
		public bool bLoginSuccessAdmin(string pv_sUID, string pv_sPWD)
		{
			DataSet sv_oDS = new DataSet();
			this.mv_sSql = string.Concat(new string[]
			{
				"SELECT * from Sys_Administrator  WHERE PK_sAdminID=N'",
				pv_sUID,
				"' AND sPWD=N'",
				pv_sPWD,
				"' AND FP_sBranchID=N'",
				globalModule.gv_sBranchID,
				"'"
			});
			bool bLoginSuccessAdmin;
			try
			{
				SqlDataAdapter sv_oDA = new SqlDataAdapter(this.mv_sSql, globalVariables.SqlConn);
				sv_oDA.Fill(sv_oDS, "Sys_Administrator");
				bool flag = sv_oDS.Tables[0].Rows.Count > 0;
				if (flag)
				{
					bLoginSuccessAdmin = true;
				}
				else
				{
					bLoginSuccessAdmin = false;
				}
			}
			catch (Exception ex)
			{
				bLoginSuccessAdmin = false;
			}
			return bLoginSuccessAdmin;
		}

		// Token: 0x04000015 RID: 21
		private string mv_sSql;
	}
}
