using System;
using System.IO;

namespace ComponentAce.Compression.Libs.zlib
{
	// Token: 0x0200008A RID: 138
	public class ZStreamException : IOException
	{
		// Token: 0x060004FB RID: 1275 RVA: 0x0001E073 File Offset: 0x0001D073
		public ZStreamException()
		{
		}

		// Token: 0x060004FC RID: 1276 RVA: 0x0001E07B File Offset: 0x0001D07B
		public ZStreamException(string s) : base(s)
		{
		}
	}
}
