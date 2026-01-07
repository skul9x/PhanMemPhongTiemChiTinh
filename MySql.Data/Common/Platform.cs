using System;

namespace MySql.Data.Common
{
	// Token: 0x02000037 RID: 55
	internal class Platform
	{
		// Token: 0x060002E2 RID: 738 RVA: 0x000134A8 File Offset: 0x000124A8
		private Platform()
		{
		}

		// Token: 0x060002E3 RID: 739 RVA: 0x000134B0 File Offset: 0x000124B0
		public static bool IsWindows()
		{
			OperatingSystem osversion = Environment.OSVersion;
			switch (osversion.Platform)
			{
			case PlatformID.Win32S:
			case PlatformID.Win32Windows:
			case PlatformID.Win32NT:
				return true;
			default:
				return false;
			}
		}
	}
}
