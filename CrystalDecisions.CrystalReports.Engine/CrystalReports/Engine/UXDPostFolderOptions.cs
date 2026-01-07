using System;
using System.Runtime.InteropServices;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x02000026 RID: 38
	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	internal struct UXDPostFolderOptions
	{
		// Token: 0x04000035 RID: 53
		public ushort structSize;

		// Token: 0x04000036 RID: 54
		public string pszProfile;

		// Token: 0x04000037 RID: 55
		public string pszPassword;

		// Token: 0x04000038 RID: 56
		public ushort wDestType;

		// Token: 0x04000039 RID: 57
		public string pszFolderPath;

		// Token: 0x0400003A RID: 58
		public ushort nEncodedBytes;
	}
}
