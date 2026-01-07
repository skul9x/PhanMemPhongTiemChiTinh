using System;

namespace ComponentAce.Compression.Archiver
{
	// Token: 0x0200002E RID: 46
	public enum CompressionMethod : ushort
	{
		// Token: 0x04000134 RID: 308
		None,
		// Token: 0x04000135 RID: 309
		Deflate = 8,
		// Token: 0x04000136 RID: 310
		BZIP2 = 12,
		// Token: 0x04000137 RID: 311
		PPMd = 98
	}
}
