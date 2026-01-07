using System;
using System.Data;
using SView.Database;

namespace Leadtools.Demos.Database
{
	// Token: 0x02000005 RID: 5
	public class UsersDB : XMLDBBase
	{
		// Token: 0x0600001F RID: 31 RVA: 0x00002DD0 File Offset: 0x00000FD0
		public UsersDB(string dbFileName)
		{
			this.dbFileName = dbFileName;
			if (!base.LoadDatabase())
			{
				this.CreateDatabase();
			}
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00002E00 File Offset: 0x00001000
		private bool CreateDatabase()
		{
			bool result = true;
			try
			{
				DataTable dataTable = this.ds.Tables.Add("Users");
				dataTable.Columns.Add("Id", typeof(string));
				dataTable.Columns.Add("CusName", typeof(string));
				dataTable.Columns.Add("HardwareID", typeof(string));
				dataTable.Columns.Add("CusKey", typeof(string));
				dataTable.Columns.Add("AppName", typeof(string));
				dataTable.Columns.Add("Exp", typeof(string));
				base.Save();
			}
			catch
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00002EF0 File Offset: 0x000010F0
		public bool AddUser(ref UserInfo user)
		{
			bool result = false;
			DataRow dataRow = this.ds.Tables["Users"].NewRow();
			if (dataRow != null)
			{
				string text = Guid.NewGuid().ToString();
				dataRow["Id"] = text;
				dataRow["CusName"] = user.CusName;
				dataRow["HardwareID"] = user.HardwareID;
				dataRow["CusKey"] = user.CusKey;
				dataRow["AppName"] = user.AppName;
				dataRow["Exp"] = user.Exp;
				this.ds.Tables["Users"].Rows.Add(dataRow);
				user._Id = text;
			}
			return result;
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00002FDC File Offset: 0x000011DC
		public UserInfo LoadUser(int i)
		{
			UserInfo userInfo = new UserInfo();
			DataRow dataRow = this.ds.Tables["Users"].Rows[i];
			if (dataRow != null)
			{
				userInfo._Id = dataRow["Id"].ToString();
				userInfo.CusName = dataRow["CusName"].ToString();
				userInfo.HardwareID = dataRow["HardwareID"].ToString();
				userInfo.Exp = dataRow["Exp"].ToString();
				userInfo.CusKey = dataRow["CusKey"].ToString();
				userInfo.AppName = dataRow["AppName"].ToString();
			}
			return userInfo;
		}

		// Token: 0x06000023 RID: 35 RVA: 0x000030AC File Offset: 0x000012AC
		public UserInfo LoadUser(string id)
		{
			UserInfo userInfo = new UserInfo();
			DataView dataView = new DataView(this.ds.Tables["Users"]);
			if (dataView != null)
			{
				dataView.RowFilter = "Id = '" + id + "'";
				userInfo._Id = dataView[0]["Id"].ToString();
				userInfo.CusName = dataView[0]["CusName"].ToString();
				userInfo.HardwareID = dataView[0]["HardwareID"].ToString();
				userInfo.Exp = dataView[0]["Exp"].ToString();
				userInfo.CusKey = dataView[0]["CusKey"].ToString();
				userInfo.AppName = dataView[0]["AppName"].ToString();
			}
			return userInfo;
		}

		// Token: 0x06000024 RID: 36 RVA: 0x000031B4 File Offset: 0x000013B4
		public UserInfo LoadUser(string ipAddress, string aeTitle)
		{
			UserInfo userInfo = new UserInfo();
			DataView dataView = new DataView(this.ds.Tables["Users"]);
			if (dataView != null)
			{
				string text = "HardwareID = '" + ipAddress + "' ";
				text = text + "AND CusName = '" + aeTitle + "'";
				dataView.RowFilter = text;
				if (dataView.Count == 0)
				{
					return null;
				}
				userInfo._Id = dataView[0]["Id"].ToString();
				userInfo.CusName = dataView[0]["CusName"].ToString();
				userInfo.HardwareID = dataView[0]["HardwareID"].ToString();
				userInfo.Exp = dataView[0]["Exp"].ToString();
				userInfo.CusKey = dataView[0]["CusKey"].ToString();
				userInfo.AppName = dataView[0]["AppName"].ToString();
			}
			return userInfo;
		}

		// Token: 0x06000025 RID: 37 RVA: 0x000032E8 File Offset: 0x000014E8
		public UserInfo LoadMoveAE(string aeTitle)
		{
			UserInfo userInfo = new UserInfo();
			DataView dataView = new DataView(this.ds.Tables["Users"]);
			if (dataView != null)
			{
				string rowFilter = "CusName = '" + aeTitle + "'";
				dataView.RowFilter = rowFilter;
				if (dataView.Count == 0)
				{
					return null;
				}
				userInfo._Id = dataView[0]["Id"].ToString();
				userInfo.CusName = dataView[0]["CusName"].ToString();
				userInfo.HardwareID = dataView[0]["HardwareID"].ToString();
				userInfo.Exp = dataView[0]["Exp"].ToString();
				userInfo.CusKey = dataView[0]["CusKey"].ToString();
				userInfo.AppName = dataView[0]["AppName"].ToString();
			}
			return userInfo;
		}

		// Token: 0x06000026 RID: 38 RVA: 0x0000340C File Offset: 0x0000160C
		public void UpdateUser(UserInfo user)
		{
			DataView dataView = new DataView(this.ds.Tables["Users"]);
			if (dataView != null)
			{
				dataView.RowFilter = "Id = '" + user.Id + "'";
				dataView[0].BeginEdit();
				dataView[0]["CusName"] = user.CusName;
				dataView[0]["HardwareID"] = user.HardwareID;
				dataView[0]["Exp"] = user.Exp;
				dataView[0]["CusKey"] = user.CusKey;
				dataView[0]["AppName"] = user.AppName;
				dataView[0].EndEdit();
			}
		}

		// Token: 0x06000027 RID: 39 RVA: 0x000034F0 File Offset: 0x000016F0
		public void RemoveUser(string id)
		{
			DataView dataView = new DataView(this.ds.Tables["Users"]);
			if (dataView != null)
			{
				dataView.RowFilter = "Id = '" + id + "'";
				DataRow row = dataView[0].Row;
				if (row != null)
				{
					this.ds.Tables["Users"].Rows.Remove(row);
				}
			}
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00003574 File Offset: 0x00001774
		public bool FindUser(string ipAddress, ref string Exp)
		{
			DataView dataView = new DataView(this.ds.Tables["Users"]);
			bool result;
			if (dataView != null)
			{
				dataView.RowFilter = "HardwareID = '" + ipAddress + "'";
				if (dataView.Count > 0)
				{
					Exp = this.sDbnull(dataView[0]["Exp"], "MM/dd/yyyy");
				}
				result = (dataView.Count > 0);
			}
			else
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06000029 RID: 41 RVA: 0x000035FC File Offset: 0x000017FC
		public string sDbnull(object obj, object DefaultVal)
		{
			string result;
			if (obj == null || obj == DBNull.Value)
			{
				result = DefaultVal.ToString();
			}
			else
			{
				result = obj.ToString();
			}
			return result;
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00003638 File Offset: 0x00001838
		public bool FindUser(string ipAddress)
		{
			DataView dataView = new DataView(this.ds.Tables["Users"]);
			bool result;
			if (dataView != null)
			{
				dataView.RowFilter = "HardwareID = '" + ipAddress + "'";
				result = (dataView.Count > 0);
			}
			else
			{
				result = false;
			}
			return result;
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00003694 File Offset: 0x00001894
		public bool FindUser(string ipAddress, string aeTitle)
		{
			DataView dataView = new DataView(this.ds.Tables["Users"]);
			bool result;
			if (dataView != null)
			{
				string text = "HardwareID = '" + ipAddress + "' ";
				text = text + "AND CusName = '" + aeTitle + "'";
				dataView.RowFilter = text;
				result = (dataView.Count > 0);
			}
			else
			{
				result = false;
			}
			return result;
		}
	}
}
