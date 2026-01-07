using System;

namespace System.Data.ProviderBase
{
	// Token: 0x020002C7 RID: 711
	internal class DbConnectionPoolGroupProviderInfo
	{
		// Token: 0x17000710 RID: 1808
		// (get) Token: 0x06002B01 RID: 11009 RVA: 0x0011A940 File Offset: 0x00119D40
		// (set) Token: 0x06002B02 RID: 11010 RVA: 0x0011A954 File Offset: 0x00119D54
		internal DbConnectionPoolGroup PoolGroup
		{
			get
			{
				return this._poolGroup;
			}
			set
			{
				this._poolGroup = value;
			}
		}

		// Token: 0x04001B7A RID: 7034
		private DbConnectionPoolGroup _poolGroup;
	}
}
