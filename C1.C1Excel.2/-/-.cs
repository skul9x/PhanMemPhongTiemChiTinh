using System;
using System.IO;

namespace \u0080\u0083\u0002
{
	// Token: 0x020000B5 RID: 181
	internal class \u0086\u0083\u0002 : IOException
	{
		// Token: 0x0600076E RID: 1902 RVA: 0x000390CC File Offset: 0x000358CC
		public \u0086\u0083\u0002(string msg) : base(msg)
		{
		}

		// Token: 0x0600076F RID: 1903 RVA: 0x000390D8 File Offset: 0x000358D8
		public \u0086\u0083\u0002(string msg, string filename) : base(msg)
		{
		}

		// Token: 0x06000770 RID: 1904 RVA: 0x000390E4 File Offset: 0x000358E4
		public \u0086\u0083\u0002(string msg, string filename, Exception innerException) : base(msg, innerException)
		{
		}
	}
}
