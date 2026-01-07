using System;
using System.Data.Common;
using System.Security;
using System.Security.Permissions;

namespace System.Data.Odbc
{
	// Token: 0x02000295 RID: 661
	internal sealed class OdbcConnectionString : DbConnectionOptions
	{
		// Token: 0x06002837 RID: 10295 RVA: 0x0010CB8C File Offset: 0x0010BF8C
		internal OdbcConnectionString(string connectionString, bool validate) : base(connectionString, null, true)
		{
			if (!validate)
			{
				string text = null;
				int num = 0;
				this._expandedConnectionString = base.ExpandDataDirectories(ref text, ref num);
			}
			if ((validate || this._expandedConnectionString == null) && connectionString != null && 1024 < connectionString.Length)
			{
				throw ODBC.ConnectionStringTooLong();
			}
		}

		// Token: 0x06002838 RID: 10296 RVA: 0x0010CBDC File Offset: 0x0010BFDC
		protected internal override PermissionSet CreatePermissionSet()
		{
			PermissionSet permissionSet;
			if (base.ContainsKey("savefile"))
			{
				permissionSet = new NamedPermissionSet("FullTrust");
			}
			else
			{
				permissionSet = new PermissionSet(PermissionState.None);
				permissionSet.AddPermission(new OdbcPermission(this));
			}
			return permissionSet;
		}

		// Token: 0x06002839 RID: 10297 RVA: 0x0010CC18 File Offset: 0x0010C018
		protected internal override string Expand()
		{
			if (this._expandedConnectionString != null)
			{
				return this._expandedConnectionString;
			}
			return base.Expand();
		}

		// Token: 0x04001A76 RID: 6774
		private readonly string _expandedConnectionString;
	}
}
