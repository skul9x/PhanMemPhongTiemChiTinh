using System;
using System.IO;

namespace Aspose.Words.NS056
{
	// Token: 0x02000478 RID: 1144
	internal class c0004ef : c0004ee
	{
		// Token: 0x0600291B RID: 10523 RVA: 0x000E57F4 File Offset: 0x000E39F4
		internal c0004ef(Stream stream) : this(stream, 4096)
		{
		}

		// Token: 0x0600291C RID: 10524 RVA: 0x000E5804 File Offset: 0x000E3A04
		internal c0004ef(Stream stream, int bufferSize)
		{
			this.f0000c2 = new StreamWriter(stream, c0004ee.f000047, bufferSize);
		}

		// Token: 0x0600291D RID: 10525 RVA: 0x000E5820 File Offset: 0x000E3A20
		internal override void m000d09(MemoryStream p0)
		{
			p0.WriteTo(this.f0000c2.BaseStream);
		}

		// Token: 0x0600291E RID: 10526 RVA: 0x000E5834 File Offset: 0x000E3A34
		internal override void m000006(char p0)
		{
			this.f0000c2.Write(p0);
		}

		// Token: 0x0600291F RID: 10527 RVA: 0x000E5844 File Offset: 0x000E3A44
		internal override void m000006(string p0)
		{
			this.f0000c2.Write(p0);
		}

		// Token: 0x06002920 RID: 10528 RVA: 0x000E5854 File Offset: 0x000E3A54
		internal override void m00019d()
		{
			this.f0000c2.Flush();
		}

		// Token: 0x04002140 RID: 8512
		private const int f001787 = 4096;

		// Token: 0x04002141 RID: 8513
		private StreamWriter f0000c2;
	}
}
