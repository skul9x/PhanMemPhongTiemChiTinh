using System;
using CrystalDecisions.Shared;

namespace CrystalDecisions.Windows.Forms
{
	// Token: 0x02000034 RID: 52
	internal class LogOnDlgInfo : TableLogOnInfo
	{
		// Token: 0x060002E0 RID: 736 RVA: 0x00011CCB File Offset: 0x00010CCB
		public LogOnDlgInfo(TableLogOnInfo logonInfo) : base(logonInfo)
		{
		}

		// Token: 0x060002E1 RID: 737 RVA: 0x00011CD8 File Offset: 0x00010CD8
		public static bool NeedsLogon(TableLogOnInfo logonInfo)
		{
			ConnectionInfo connectionInfo = logonInfo.ConnectionInfo;
			return connectionInfo != null && (connectionInfo.ServerName == string.Empty || connectionInfo.DatabaseName == string.Empty || connectionInfo.UserID == string.Empty || connectionInfo.Password == string.Empty);
		}
	}
}
