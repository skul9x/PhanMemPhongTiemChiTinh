using System;

namespace CrystalDecisions.Shared
{
	// Token: 0x020000D2 RID: 210
	[CLSCompliant(true)]
	public interface IConnectionInfo
	{
		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000229 RID: 553
		string ServerName { get; }

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x0600022A RID: 554
		string DatabaseName { get; }

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x0600022B RID: 555
		string UserID { get; }

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x0600022C RID: 556
		string Password { get; }

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x0600022D RID: 557
		// (set) Token: 0x0600022E RID: 558
		bool IntegratedSecurity { get; set; }

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x0600022F RID: 559
		DbConnectionAttributes Attributes { get; }

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x06000230 RID: 560
		ConnectionInfoType Type { get; }

		// Token: 0x06000231 RID: 561
		void SetLogon(string user, string password);

		// Token: 0x06000232 RID: 562
		void SetConnection(string server, string database, bool useIntegratedSecurity);

		// Token: 0x06000233 RID: 563
		void SetConnection(string server, string database, string user, string password);
	}
}
