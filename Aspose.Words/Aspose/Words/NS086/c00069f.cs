using System;
using System.IO;
using Aspose.Words.NS013;
using Aspose.Words.NS038;

namespace Aspose.Words.NS086
{
	// Token: 0x02000628 RID: 1576
	internal class c00069f
	{
		// Token: 0x06003BD5 RID: 15317 RVA: 0x0013FAB4 File Offset: 0x0013DCB4
		internal c00069f(string fileName)
		{
			if (fileName != null)
			{
				this.f0006e9 = Path.GetDirectoryName(fileName);
				this.f0006ea = "";
				this.f0006ec = Path.GetFileNameWithoutExtension(fileName);
				return;
			}
			throw new NotSupportedException("later");
		}

		// Token: 0x06003BD6 RID: 15318 RVA: 0x0013FAF0 File Offset: 0x0013DCF0
		internal string m0003f2(enum0002b8 p0)
		{
			this.f0006ed++;
			string path = string.Format("{0}.{1:000}.{2}", this.f0006ec, this.f0006ed, c0001c1.m00060a(p0));
			return Path.Combine(this.f0006e9, path);
		}

		// Token: 0x06003BD7 RID: 15319 RVA: 0x0013FB3C File Offset: 0x0013DD3C
		internal string m0003f3(string p0)
		{
			if (c0001c4.m00066d(p0))
			{
				return p0;
			}
			return c0001c4.m000673(this.f0006ea, Path.GetFileName(p0));
		}

		// Token: 0x04002B8C RID: 11148
		private string f0006e9;

		// Token: 0x04002B8D RID: 11149
		private string f0006ea;

		// Token: 0x04002B8E RID: 11150
		private string f0006ec;

		// Token: 0x04002B8F RID: 11151
		private int f0006ed;
	}
}
