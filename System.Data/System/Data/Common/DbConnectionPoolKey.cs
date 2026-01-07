using System;

namespace System.Data.Common
{
	// Token: 0x020002E6 RID: 742
	internal class DbConnectionPoolKey : ICloneable
	{
		// Token: 0x06002EDF RID: 11999 RVA: 0x00129428 File Offset: 0x00128828
		internal DbConnectionPoolKey(string connectionString)
		{
			this._connectionString = connectionString;
		}

		// Token: 0x06002EE0 RID: 12000 RVA: 0x00129444 File Offset: 0x00128844
		protected DbConnectionPoolKey(DbConnectionPoolKey key)
		{
			this._connectionString = key.ConnectionString;
		}

		// Token: 0x06002EE1 RID: 12001 RVA: 0x00129464 File Offset: 0x00128864
		object ICloneable.Clone()
		{
			return new DbConnectionPoolKey(this);
		}

		// Token: 0x17000798 RID: 1944
		// (get) Token: 0x06002EE2 RID: 12002 RVA: 0x00129478 File Offset: 0x00128878
		// (set) Token: 0x06002EE3 RID: 12003 RVA: 0x0012948C File Offset: 0x0012888C
		internal virtual string ConnectionString
		{
			get
			{
				return this._connectionString;
			}
			set
			{
				this._connectionString = value;
			}
		}

		// Token: 0x06002EE4 RID: 12004 RVA: 0x001294A0 File Offset: 0x001288A0
		public override bool Equals(object obj)
		{
			if (obj == null || obj.GetType() != typeof(DbConnectionPoolKey))
			{
				return false;
			}
			DbConnectionPoolKey dbConnectionPoolKey = obj as DbConnectionPoolKey;
			return dbConnectionPoolKey != null && this._connectionString == dbConnectionPoolKey._connectionString;
		}

		// Token: 0x06002EE5 RID: 12005 RVA: 0x001294E8 File Offset: 0x001288E8
		public override int GetHashCode()
		{
			if (this._connectionString != null)
			{
				return this._connectionString.GetHashCode();
			}
			return 0;
		}

		// Token: 0x04001CCF RID: 7375
		private string _connectionString;
	}
}
