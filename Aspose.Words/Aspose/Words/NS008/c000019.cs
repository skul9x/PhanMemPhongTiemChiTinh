using System;
using System.IO;
using Aspose.Words.NS003;

namespace Aspose.Words.NS008
{
	// Token: 0x020000E3 RID: 227
	internal class c000019 : i0001ad
	{
		// Token: 0x060009AA RID: 2474 RVA: 0x0002621C File Offset: 0x0002441C
		internal c000019()
		{
		}

		// Token: 0x060009AB RID: 2475 RVA: 0x00026224 File Offset: 0x00024424
		internal c000019(BinaryReader reader)
		{
			this.m00001a(reader);
		}

		// Token: 0x060009AC RID: 2476 RVA: 0x00026234 File Offset: 0x00024434
		internal void m00001a(BinaryReader p0)
		{
			this.f001df6 = (int)p0.ReadInt16();
			this.f001df7 = (int)p0.ReadInt16();
			this.f00183f = (int)p0.ReadInt16();
			bool flag = c000019.f00000d;
		}

		// Token: 0x060009AD RID: 2477 RVA: 0x00026260 File Offset: 0x00024460
		void i0001ad.m000006(BinaryWriter p0)
		{
			p0.Write((short)this.f001df6);
			p0.Write((short)this.f001df7);
			p0.Write((short)this.f00183f);
		}

		// Token: 0x04000832 RID: 2098
		internal const int f0000d5 = 6;

		// Token: 0x04000833 RID: 2099
		internal int f001df6;

		// Token: 0x04000834 RID: 2100
		internal int f001df7;

		// Token: 0x04000835 RID: 2101
		internal int f00183f;

		// Token: 0x04000836 RID: 2102
		internal static bool f00000d;
	}
}
