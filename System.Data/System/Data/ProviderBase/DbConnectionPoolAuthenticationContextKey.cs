using System;

namespace System.Data.ProviderBase
{
	// Token: 0x020002C3 RID: 707
	internal sealed class DbConnectionPoolAuthenticationContextKey
	{
		// Token: 0x17000707 RID: 1799
		// (get) Token: 0x06002AE2 RID: 10978 RVA: 0x00119EDC File Offset: 0x001192DC
		internal string StsAuthority
		{
			get
			{
				return this._stsAuthority;
			}
		}

		// Token: 0x17000708 RID: 1800
		// (get) Token: 0x06002AE3 RID: 10979 RVA: 0x00119EF0 File Offset: 0x001192F0
		internal string ServicePrincipalName
		{
			get
			{
				return this._servicePrincipalName;
			}
		}

		// Token: 0x06002AE4 RID: 10980 RVA: 0x00119F04 File Offset: 0x00119304
		internal DbConnectionPoolAuthenticationContextKey(string stsAuthority, string servicePrincipalName)
		{
			this._stsAuthority = stsAuthority;
			this._servicePrincipalName = servicePrincipalName;
			this._hashCode = this.ComputeHashCode();
		}

		// Token: 0x06002AE5 RID: 10981 RVA: 0x00119F34 File Offset: 0x00119334
		public override bool Equals(object obj)
		{
			if (obj == null)
			{
				return false;
			}
			DbConnectionPoolAuthenticationContextKey dbConnectionPoolAuthenticationContextKey = obj as DbConnectionPoolAuthenticationContextKey;
			return dbConnectionPoolAuthenticationContextKey != null && string.Equals(this.StsAuthority, dbConnectionPoolAuthenticationContextKey.StsAuthority, StringComparison.InvariantCultureIgnoreCase) && string.Equals(this.ServicePrincipalName, dbConnectionPoolAuthenticationContextKey.ServicePrincipalName, StringComparison.InvariantCultureIgnoreCase);
		}

		// Token: 0x06002AE6 RID: 10982 RVA: 0x00119F7C File Offset: 0x0011937C
		public override int GetHashCode()
		{
			return this._hashCode;
		}

		// Token: 0x06002AE7 RID: 10983 RVA: 0x00119F90 File Offset: 0x00119390
		private int ComputeHashCode()
		{
			int num = 33;
			num = num * 17 + this.StsAuthority.GetHashCode();
			return num * 17 + this.ServicePrincipalName.GetHashCode();
		}

		// Token: 0x04001B5B RID: 7003
		private readonly string _stsAuthority;

		// Token: 0x04001B5C RID: 7004
		private readonly string _servicePrincipalName;

		// Token: 0x04001B5D RID: 7005
		private readonly int _hashCode;
	}
}
