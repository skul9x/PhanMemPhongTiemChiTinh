using System;
using System.IO;
using Aspose.Words.NS003;

namespace Aspose.Words.NS008
{
	// Token: 0x020000E6 RID: 230
	internal class c00001e : i0001ad
	{
		// Token: 0x060009B1 RID: 2481 RVA: 0x000262B4 File Offset: 0x000244B4
		internal c00001e()
		{
		}

		// Token: 0x060009B2 RID: 2482 RVA: 0x000262BC File Offset: 0x000244BC
		internal c00001e(BinaryReader reader)
		{
			this.f001df9 = reader.ReadInt32();
			this.f001dfa = reader.ReadInt32();
			this.f001dfb = (reader.ReadInt16() != 0);
			this.f001dfc = reader.ReadInt32();
			this.f000370 = reader.ReadInt32();
			this.f001dfd = reader.ReadInt32();
			bool flag = c00001e.f00000d;
		}

		// Token: 0x060009B3 RID: 2483 RVA: 0x00026324 File Offset: 0x00024524
		void i0001ad.m000006(BinaryWriter p0)
		{
			p0.Write(this.f001df9);
			p0.Write(this.f001dfa);
			p0.Write(this.f001dfb ? 1 : 0);
			p0.Write(this.f001dfc);
			p0.Write(this.f000370);
			p0.Write(this.f001dfd);
		}

		// Token: 0x04000838 RID: 2104
		internal const int f0000d5 = 22;

		// Token: 0x04000839 RID: 2105
		internal int f001df9;

		// Token: 0x0400083A RID: 2106
		internal int f001dfa;

		// Token: 0x0400083B RID: 2107
		internal bool f001dfb;

		// Token: 0x0400083C RID: 2108
		internal int f001dfc;

		// Token: 0x0400083D RID: 2109
		internal int f000370;

		// Token: 0x0400083E RID: 2110
		internal int f001dfd;

		// Token: 0x0400083F RID: 2111
		internal static bool f00000d;
	}
}
