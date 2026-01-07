using System;
using System.Runtime.InteropServices;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x0200003C RID: 60
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 1)]
	internal struct UXDFormatInfo
	{
		// Token: 0x0400007D RID: 125
		public ushort structSize;

		// Token: 0x0400007E RID: 126
		public uint formatType;

		// Token: 0x0400007F RID: 127
		public uint formatId;

		// Token: 0x04000080 RID: 128
		public ushort nFiles;

		// Token: 0x04000081 RID: 129
		public IntPtr files;

		// Token: 0x04000082 RID: 130
		public string fileName;

		// Token: 0x04000083 RID: 131
		public string title;

		// Token: 0x04000084 RID: 132
		public string comments;

		// Token: 0x04000085 RID: 133
		public int allowUI;
	}
}
