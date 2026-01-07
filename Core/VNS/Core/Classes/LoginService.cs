using System;
using System.Data;
using SubSonic;
using VietBaIT;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.Core.Classes
{
	// Token: 0x02000005 RID: 5
	public class LoginService
	{
		// Token: 0x06000013 RID: 19 RVA: 0x000026AC File Offset: 0x000008AC
		public DateTime GetSysDateTime()
		{
			DataTable dataTable = new DataTable();
			DateTime dateTime = default(DateTime);
			dateTime = DateTime.Now;
			return new InlineQuery().ExecuteScalar<DateTime>("select getdate()");
		}

		// Token: 0x06000014 RID: 20 RVA: 0x000026E4 File Offset: 0x000008E4
		public bool KiemTraUserName_Admin(string UserName)
		{
			SqlQuery sqlQuery = new Select().From(SysAdministrator.Schema).Where(SysAdministrator.Columns.PkSAdminID).IsEqualTo(UserName);
			return sqlQuery.GetRecordCount() > 0;
		}

		// Token: 0x06000015 RID: 21 RVA: 0x0000272C File Offset: 0x0000092C
		public bool KiemTraPassword_Admin(string UserName, string Password)
		{
			SqlQuery sqlQuery = new Select().From(SysAdministrator.Schema).Where(SysAdministrator.Columns.PkSAdminID).IsEqualTo(UserName).And(SysAdministrator.Columns.SPWD).IsEqualTo(LoginService.objEncrypt.Mahoa(Password));
			return sqlQuery.GetRecordCount() > 0;
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00002790 File Offset: 0x00000990
		public bool KiemTraUserName(string UserName)
		{
			SqlQuery sqlQuery = new Select().From(SysUser.Schema).Where(SysUser.Columns.PkSuid).IsEqualTo(UserName);
			return sqlQuery.GetRecordCount() > 0 || this.KiemTraUserName_Admin(UserName);
		}

		// Token: 0x06000017 RID: 23 RVA: 0x000027E0 File Offset: 0x000009E0
		public bool KiemTraPassword(string UserName, string Password)
		{
			SqlQuery sqlQuery = new Select().From(SysUser.Schema).Where(SysUser.Columns.PkSuid).IsEqualTo(UserName).And(SysUser.Columns.SPwd).IsEqualTo(LoginService.objEncrypt.Mahoa(Password));
			return sqlQuery.GetRecordCount() > 0 || this.KiemTraPassword_Admin(UserName, Password);
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00002848 File Offset: 0x00000A48
		public bool isAdmin(string UserName)
		{
			SysAdministrator sysAdministrator = new Select().From(SysAdministrator.Schema).Where(SysAdministrator.Columns.PkSAdminID).IsEqualTo(UserName).ExecuteSingle<SysAdministrator>();
			return sysAdministrator != null;
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00002894 File Offset: 0x00000A94
		public bool isAdmin(string UserName, string Password)
		{
			SysAdministrator sysAdministrator = new Select().From(SysAdministrator.Schema).Where(SysAdministrator.Columns.PkSAdminID).IsEqualTo(UserName).And(SysAdministrator.Columns.SPWD).IsEqualTo(LoginService.objEncrypt.Mahoa(Password)).ExecuteSingle<SysAdministrator>();
			bool flag;
			if (sysAdministrator != null)
			{
				globalVariables.LoginSuceess = true;
				globalVariables.UserName = sysAdministrator.PkSAdminID;
				globalVariables.IsAdmin = true;
				flag = true;
			}
			else
			{
				flag = false;
			}
			bool result;
			if (!flag)
			{
				result = false;
			}
			else
			{
				SqlQuery sqlQuery = new Select().From(SysManagementUnit.Schema).Where(SysManagementUnit.Columns.PkSBranchID).IsEqualTo(sysAdministrator.FpSBranchID);
				SysManagementUnit sysManagementUnit = sqlQuery.ExecuteSingle<SysManagementUnit>();
				if (sysManagementUnit != null)
				{
					globalVariables.Branch_ID = sysManagementUnit.PkSBranchID;
					globalVariables.Branch_Address = sysManagementUnit.SAddress;
					globalVariables.Branch_Name = sysManagementUnit.SName;
					globalVariables.Branch_Email = sysManagementUnit.SEMAIL;
					globalVariables.Branch_Phone = sysManagementUnit.SPhone;
					globalVariables.ParentBranch_Name = sysManagementUnit.SParentBranchName;
					globalVariables.Branch_Website = sysManagementUnit.Website;
					globalVariables._NumberofBrlink = 3;
					globalVariables.SysLogo = sysManagementUnit.Logo;
				}
				result = true;
			}
			return result;
		}

		// Token: 0x0600001A RID: 26 RVA: 0x000029BC File Offset: 0x00000BBC
		public bool DangNhap(string UserName, string Password)
		{
			SysUser sysUser = null;
			globalVariables.IsAdmin = false;
			SysAdministrator sysAdministrator = new Select().From(SysAdministrator.Schema).Where(SysAdministrator.Columns.PkSAdminID).IsEqualTo(UserName).And(SysAdministrator.Columns.SPWD).IsEqualTo(LoginService.objEncrypt.Mahoa(Password)).ExecuteSingle<SysAdministrator>();
			bool flag;
			if (sysAdministrator != null)
			{
				globalVariables.LoginSuceess = true;
				globalVariables.UserName = sysAdministrator.PkSAdminID;
				globalVariables.IsAdmin = true;
				flag = true;
			}
			else
			{
				sysUser = new Select().From(SysUser.Schema).Where(SysUser.Columns.PkSuid).IsEqualTo(UserName).And(SysUser.Columns.SPwd).IsEqualTo(LoginService.objEncrypt.Mahoa(Password)).ExecuteSingle<SysUser>();
				if (sysUser != null)
				{
					globalVariables._NumberofBrlink = 1;
					globalVariables.LoginSuceess = true;
					globalVariables.IsAdmin = (sysUser.ISecurityLevel == 1);
					globalVariables.UserName = sysUser.PkSuid;
					flag = true;
				}
				else
				{
					flag = false;
				}
			}
			bool result;
			if (!flag)
			{
				result = false;
			}
			else
			{
				SqlQuery sqlQuery = new Select().From(SysManagementUnit.Schema).Where(SysManagementUnit.Columns.PkSBranchID).IsEqualTo(sysUser.FpSBranchID);
				SysManagementUnit sysManagementUnit = sqlQuery.ExecuteSingle<SysManagementUnit>();
				if (sysManagementUnit != null)
				{
					globalVariables.Branch_Address = sysManagementUnit.SAddress;
					globalVariables.Branch_Name = sysManagementUnit.SName;
					globalVariables.Branch_Email = sysManagementUnit.SEMAIL;
					globalVariables.Branch_Phone = sysManagementUnit.SPhone;
					globalVariables.ParentBranch_Name = sysManagementUnit.SParentBranchName;
					globalVariables.Branch_Website = sysManagementUnit.Website;
					globalVariables._NumberofBrlink = 3;
					globalVariables.SysLogo = sysManagementUnit.Logo;
				}
				result = true;
			}
			return result;
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00002B74 File Offset: 0x00000D74
		public bool CheckExistUserPass(string UserName, string Password)
		{
			SqlQuery sqlQuery = new Select().From(SysUser.Schema).Where(SysUser.Columns.PkSuid).IsEqualTo(globalVariables.UserName).And(SysUser.Columns.SPwd).IsEqualTo(LoginService.objEncrypt.Mahoa(Password));
			return sqlQuery.GetRecordCount() > 0;
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00002BD8 File Offset: 0x00000DD8
		public static int UpdatePass(string Password)
		{
			int num;
			if (globalVariables.IsAdmin)
			{
				num = new Update(SysAdministrator.Schema).Set(SysAdministrator.Columns.SPWD).EqualTo(LoginService.objEncrypt.Mahoa(Password)).Where(SysAdministrator.Columns.PkSAdminID).IsEqualTo(globalVariables.UserName).Execute();
			}
			else
			{
				num = new Update(SysUser.Schema).Set(SysUser.Columns.SPwd).EqualTo(LoginService.objEncrypt.Mahoa(Password)).Where(SysUser.Columns.PkSuid).IsEqualTo(globalVariables.UserName).Execute();
			}
			if (num > 0)
			{
			}
			return num;
		}

		// Token: 0x04000001 RID: 1
		private static readonly Encrypt objEncrypt = new Encrypt(globalVariables.gv_sSymmetricAlgorithmName);
	}
}
