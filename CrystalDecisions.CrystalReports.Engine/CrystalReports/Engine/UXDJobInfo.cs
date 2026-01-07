using System;
using System.Runtime.InteropServices;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x0200003B RID: 59
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 1)]
	internal struct UXDJobInfo
	{
		// Token: 0x04000074 RID: 116
		public ushort structSize;

		// Token: 0x04000075 RID: 117
		public ushort nFiles;

		// Token: 0x04000076 RID: 118
		public IntPtr intermediateFilePaths;

		// Token: 0x04000077 RID: 119
		public uint jobId;

		// Token: 0x04000078 RID: 120
		public IntPtr openFile;

		// Token: 0x04000079 RID: 121
		public IntPtr closeFile;

		// Token: 0x0400007A RID: 122
		public IntPtr deleteFile;

		// Token: 0x0400007B RID: 123
		public IntPtr readFile;

		// Token: 0x0400007C RID: 124
		public IntPtr seekFile;
	}
}
