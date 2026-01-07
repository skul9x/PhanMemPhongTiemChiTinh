using System;
using System.IO;

namespace Aspose.Words.NS011
{
	// Token: 0x02000103 RID: 259
	internal class c00023d : c000269
	{
		// Token: 0x06000AA8 RID: 2728 RVA: 0x0002A334 File Offset: 0x00028534
		internal c00023d(int id, int dataLength) : base(id, dataLength)
		{
		}

		// Token: 0x06000AA9 RID: 2729 RVA: 0x0002A340 File Offset: 0x00028540
		internal override void m0006c4(BinaryReader p0)
		{
			this.f0001eb = p0.ReadBytes(base.p0001ca);
		}

		// Token: 0x06000AAA RID: 2730 RVA: 0x0002A354 File Offset: 0x00028554
		internal override void m00075d(BinaryWriter p0)
		{
			p0.Write(this.f0001eb);
		}

		// Token: 0x040008BB RID: 2235
		private byte[] f0001eb;
	}
}
