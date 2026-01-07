using System;
using System.Collections;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x02000069 RID: 105
	public class InternalConnectionInfo : IConnectionInfo
	{
		// Token: 0x06000408 RID: 1032 RVA: 0x000123BC File Offset: 0x000113BC
		internal InternalConnectionInfo(Table table)
		{
			this.m_ConnectionInfo = new ConnectionInfo(table.LogOnInfo.ConnectionInfo);
			this.tables.Add(table);
		}

		// Token: 0x06000409 RID: 1033 RVA: 0x000123FC File Offset: 0x000113FC
		private void Apply()
		{
			if (this.tables.Count > 0)
			{
				Table table = (Table)this.tables[0];
				TableLogOnInfo tableLogOnInfo = (TableLogOnInfo)table.LogOnInfo.Clone();
				tableLogOnInfo.ConnectionInfo = (ConnectionInfo)this.m_ConnectionInfo.Clone();
				if (tableLogOnInfo.ConnectionInfo.IntegratedSecurity && !this.m_AllowDatabaseImpersonation && (tableLogOnInfo.ConnectionInfo.Password == null || tableLogOnInfo.ConnectionInfo.Password.Length == 0))
				{
					tableLogOnInfo.ConnectionInfo.UserID = "";
				}
				table.ApplyLogOnInfo(tableLogOnInfo);
			}
		}

		// Token: 0x0600040A RID: 1034 RVA: 0x000124BB File Offset: 0x000114BB
		internal void AddTable(Table table)
		{
			this.tables.Add(table);
		}

		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x0600040B RID: 1035 RVA: 0x000124CC File Offset: 0x000114CC
		public virtual string ServerName
		{
			get
			{
				return this.m_ConnectionInfo.ServerName;
			}
		}

		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x0600040C RID: 1036 RVA: 0x000124EC File Offset: 0x000114EC
		public virtual string DatabaseName
		{
			get
			{
				return this.m_ConnectionInfo.DatabaseName;
			}
		}

		// Token: 0x170001BA RID: 442
		// (get) Token: 0x0600040D RID: 1037 RVA: 0x0001250C File Offset: 0x0001150C
		public virtual string UserID
		{
			get
			{
				return this.m_ConnectionInfo.UserID;
			}
		}

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x0600040E RID: 1038 RVA: 0x0001252C File Offset: 0x0001152C
		public virtual string Password
		{
			get
			{
				return this.m_ConnectionInfo.Password;
			}
		}

		// Token: 0x170001BC RID: 444
		// (get) Token: 0x0600040F RID: 1039 RVA: 0x0001254C File Offset: 0x0001154C
		// (set) Token: 0x06000410 RID: 1040 RVA: 0x0001256C File Offset: 0x0001156C
		public virtual bool IntegratedSecurity
		{
			get
			{
				return this.m_ConnectionInfo.IntegratedSecurity;
			}
			set
			{
				this.m_ConnectionInfo.IntegratedSecurity = value;
				try
				{
					this.Apply();
				}
				catch (LogOnException)
				{
				}
			}
		}

		// Token: 0x170001BD RID: 445
		// (get) Token: 0x06000411 RID: 1041 RVA: 0x000125A8 File Offset: 0x000115A8
		public virtual DbConnectionAttributes Attributes
		{
			get
			{
				return this.m_ConnectionInfo.Attributes;
			}
		}

		// Token: 0x170001BE RID: 446
		// (get) Token: 0x06000412 RID: 1042 RVA: 0x000125C8 File Offset: 0x000115C8
		public virtual ConnectionInfoType Type
		{
			get
			{
				return this.m_ConnectionInfo.Type;
			}
		}

		// Token: 0x06000413 RID: 1043 RVA: 0x000125E5 File Offset: 0x000115E5
		public virtual void SetLogon(string name, string password)
		{
			this.m_AllowDatabaseImpersonation = true;
			this.m_ConnectionInfo.UserID = name;
			this.m_ConnectionInfo.Password = password;
			this.Apply();
		}

		// Token: 0x06000414 RID: 1044 RVA: 0x00012610 File Offset: 0x00011610
		public virtual void SetConnection(string server, string database, bool integratedSecurity)
		{
			this.m_ConnectionInfo.ServerName = server;
			this.m_ConnectionInfo.DatabaseName = database;
			this.m_ConnectionInfo.IntegratedSecurity = integratedSecurity;
			this.Apply();
		}

		// Token: 0x06000415 RID: 1045 RVA: 0x00012644 File Offset: 0x00011644
		public virtual void SetConnection(string server, string database, string name, string password)
		{
			this.m_AllowDatabaseImpersonation = true;
			this.m_ConnectionInfo.ServerName = server;
			this.m_ConnectionInfo.DatabaseName = database;
			this.m_ConnectionInfo.UserID = name;
			this.m_ConnectionInfo.Password = password;
			this.Apply();
		}

		// Token: 0x04000100 RID: 256
		private ConnectionInfo m_ConnectionInfo;

		// Token: 0x04000101 RID: 257
		private bool m_AllowDatabaseImpersonation = false;

		// Token: 0x04000102 RID: 258
		private ArrayList tables = new ArrayList();
	}
}
