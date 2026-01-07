using System;
using System.IO;
using Aspose.Words.NS003;

namespace Aspose.Words.NS007
{
	// Token: 0x020000D3 RID: 211
	internal class c000011 : c000030
	{
		// Token: 0x060008D9 RID: 2265 RVA: 0x00022CD8 File Offset: 0x00020ED8
		internal c000011(BinaryReader reader) : base(reader)
		{
		}

		// Token: 0x060008DA RID: 2266 RVA: 0x00022CE4 File Offset: 0x00020EE4
		internal void m00001a(c0000a4 p0)
		{
			this.f001df4 = p0;
			c00008e.m00001a(base.p000016, base.p000015, new c00008f(this.m00124c));
		}

		// Token: 0x060008DB RID: 2267 RVA: 0x00022D0C File Offset: 0x00020F0C
		private void m00124c(BinaryReader p0, int p1, int p2)
		{
			c00004f c00004f = new c00004f(p0);
			bool flag = c000011.f00000d;
			long position = p0.BaseStream.Position;
			try
			{
				c0000a3 p3;
				if (c00004f.f001e16 != 0)
				{
					long offset = base.p000014 + (long)(c00004f.f001e16 * 2);
					bool flag2 = c000011.f00000d;
					p0.BaseStream.Seek(offset, SeekOrigin.Begin);
					p3 = new c0000a3(p0, true);
				}
				else
				{
					p3 = new c0000a3();
				}
				this.f001df4.m000063(p1, p2, p3);
			}
			finally
			{
				p0.BaseStream.Seek(position, SeekOrigin.Begin);
			}
		}

		// Token: 0x040007EC RID: 2028
		private c0000a4 f001df4;

		// Token: 0x040007ED RID: 2029
		internal static bool f00000d;
	}
}
