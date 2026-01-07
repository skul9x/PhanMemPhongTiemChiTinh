using System;
using System.IO;
using Aspose.Words.NS003;

namespace Aspose.Words.NS001
{
	// Token: 0x02000080 RID: 128
	internal class c00000b : i0001ad
	{
		// Token: 0x060006C6 RID: 1734 RVA: 0x00010354 File Offset: 0x0000E554
		internal c00000b()
		{
		}

		// Token: 0x060006C7 RID: 1735 RVA: 0x0001035C File Offset: 0x0000E55C
		internal c00000b(BinaryReader reader)
		{
			this.f000a2c = c00002c.m000051(reader, 20);
			this.f001df2 = (int)reader.ReadInt16();
			reader.ReadInt16();
			reader.ReadInt16();
			this.f001df3 = reader.ReadInt32();
		}

		// Token: 0x060006C8 RID: 1736 RVA: 0x00010398 File Offset: 0x0000E598
		public void m000006(BinaryWriter p0)
		{
			c00002c.m000052(this.f000a2c, p0, 20);
			p0.Write((short)this.f001df2);
			p0.Write(0);
			p0.Write(0);
			p0.Write(this.f001df3);
		}

		// Token: 0x060006C9 RID: 1737 RVA: 0x000103D0 File Offset: 0x0000E5D0
		internal void m00124a(BinaryReader p0)
		{
			this.f000a26 = c000007.m00001a(p0);
			p0.ReadInt16();
			p0.ReadInt32();
			p0.ReadInt32();
			p0.ReadInt32();
		}

		// Token: 0x060006CA RID: 1738 RVA: 0x000103FC File Offset: 0x0000E5FC
		public void m00124b(BinaryWriter p0)
		{
			c000007.m000006(this.f000a26, p0);
			p0.Write(0);
			p0.Write(0);
			p0.Write(0);
			p0.Write(0);
		}

		// Token: 0x0400040B RID: 1035
		internal const int f0000d5 = 30;

		// Token: 0x0400040C RID: 1036
		internal const int f001df0 = 18;

		// Token: 0x0400040D RID: 1037
		private const int f001df1 = 20;

		// Token: 0x0400040E RID: 1038
		internal string f000a2c;

		// Token: 0x0400040F RID: 1039
		internal int f001df2;

		// Token: 0x04000410 RID: 1040
		internal int f001df3;

		// Token: 0x04000411 RID: 1041
		internal DateTime f000a26;
	}
}
