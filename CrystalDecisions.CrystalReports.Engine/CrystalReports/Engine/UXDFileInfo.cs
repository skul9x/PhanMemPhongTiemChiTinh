using System;
using System.Runtime.InteropServices;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x0200003D RID: 61
	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	internal struct UXDFileInfo
	{
		// Token: 0x04000086 RID: 134
		public ushort structSize;

		// Token: 0x04000087 RID: 135
		public int formatDLLWritesFile;

		// Token: 0x04000088 RID: 136
		public string filePath;

		// Token: 0x04000089 RID: 137
		public string chooseFileCaption;

		// Token: 0x0400008A RID: 138
		public string chooseFileTitle;

		// Token: 0x0400008B RID: 139
		public string chooseFileMask;

		// Token: 0x0400008C RID: 140
		public string defaultFilePath;

		// Token: 0x0400008D RID: 141
		public string defaultFileName;

		// Token: 0x0400008E RID: 142
		public string defaultFileExtension;
	}
}
