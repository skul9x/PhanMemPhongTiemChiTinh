using System;
using System.IO;
using Aspose.Words.NS003;

namespace Aspose.Words.NS007
{
	// Token: 0x020000D7 RID: 215
	internal class c00004e : c000030
	{
		// Token: 0x0600091A RID: 2330 RVA: 0x00023D20 File Offset: 0x00021F20
		internal c00004e(BinaryReader reader) : base(reader)
		{
		}

		// Token: 0x0600091B RID: 2331 RVA: 0x00023D2C File Offset: 0x00021F2C
		internal void m00001a(c00009a p0)
		{
			this.f0000be = p0;
			c00008e.m00001a(base.p000016, base.p000015, new c00008f(this.m00009e));
		}

		// Token: 0x0600091C RID: 2332 RVA: 0x00023D54 File Offset: 0x00021F54
		private void m00009e(BinaryReader p0, int p1, int p2)
		{
			byte b = p0.ReadByte();
			long position = p0.BaseStream.Position;
			try
			{
				c00009c p3;
				if (b != 0)
				{
					long offset = base.p000014 + (long)(b * 2);
					p0.BaseStream.Seek(offset, SeekOrigin.Begin);
					p3 = new c00009c(p0, true);
				}
				else
				{
					p3 = new c00009c();
				}
				this.f0000be.m000063(p1, p2, p3);
			}
			finally
			{
				p0.BaseStream.Seek(position, SeekOrigin.Begin);
			}
		}

		// Token: 0x040007F7 RID: 2039
		private c00009a f0000be;

		// Token: 0x040007F8 RID: 2040
		internal static bool f00000d;
	}
}
