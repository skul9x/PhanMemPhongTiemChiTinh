using System;
using System.IO;

namespace zlib
{
	// Token: 0x02000026 RID: 38
	internal class ZStreamException : IOException
	{
		// Token: 0x060001E5 RID: 485 RVA: 0x0000E1B3 File Offset: 0x0000D1B3
		public ZStreamException()
		{
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x0000E1BB File Offset: 0x0000D1BB
		public ZStreamException(string s) : base(s)
		{
		}
	}
}
