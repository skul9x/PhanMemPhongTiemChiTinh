using System;

namespace CrystalDecisions.Web.Services
{
	// Token: 0x02000047 RID: 71
	internal class ServerTraceLog
	{
		// Token: 0x060004D9 RID: 1241 RVA: 0x0001C6F0 File Offset: 0x0001B6F0
		public static void Setup(string sPrefix)
		{
			if (sPrefix == null)
			{
			}
		}

		// Token: 0x060004DA RID: 1242 RVA: 0x0001C70C File Offset: 0x0001B70C
		public static void LogException(string sPrefix, Exception e)
		{
			if (sPrefix == null)
			{
			}
			if (e == null)
			{
			}
		}

		// Token: 0x04000296 RID: 662
		protected static int sm_iNumErrors = -1;
	}
}
