using System;
using System.IO;
using Aspose.Words.NS003;
using Aspose.Words.NS007;

namespace Aspose.Words.NS002
{
	// Token: 0x02000089 RID: 137
	internal class c000018 : i0001ad, i0001b1
	{
		// Token: 0x060006FE RID: 1790 RVA: 0x00011448 File Offset: 0x0000F648
		internal c000018()
		{
		}

		// Token: 0x060006FF RID: 1791 RVA: 0x00011450 File Offset: 0x0000F650
		internal c000018(BinaryReader reader)
		{
			this.f001df5 = (int)reader.ReadUInt16();
			this.f001dee = (int)reader.ReadInt16();
		}

		// Token: 0x06000700 RID: 1792 RVA: 0x00011470 File Offset: 0x0000F670
		void i0001ad.m000006(BinaryWriter p0)
		{
			p0.Write((ushort)this.f001df5);
			p0.Write((short)this.f001dee);
		}

		// Token: 0x06000701 RID: 1793 RVA: 0x0001148C File Offset: 0x0000F68C
		void i0001b1.m0005dd(c0000b6 p0, int p1)
		{
			p0.p000076.m0005db();
		}

		// Token: 0x0400042A RID: 1066
		internal const int f0000d5 = 4;

		// Token: 0x0400042B RID: 1067
		internal int f001df5;

		// Token: 0x0400042C RID: 1068
		internal int f001dee;
	}
}
