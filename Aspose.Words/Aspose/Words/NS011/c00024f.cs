using System;
using System.IO;

namespace Aspose.Words.NS011
{
	// Token: 0x0200010F RID: 271
	internal class c00024f : c000039
	{
		// Token: 0x06000AF2 RID: 2802 RVA: 0x0002AE9C File Offset: 0x0002909C
		internal c00024f() : base(enum00003a.f000075, 0)
		{
		}

		// Token: 0x06000AF3 RID: 2803 RVA: 0x0002AEAC File Offset: 0x000290AC
		protected override void DoRead(BinaryReader reader)
		{
			this.f000b96 = reader.ReadInt32();
			this.f000b97 = reader.ReadInt32();
		}

		// Token: 0x06000AF4 RID: 2804 RVA: 0x0002AEC8 File Offset: 0x000290C8
		protected override void DoWrite(BinaryWriter writer)
		{
			writer.Write(this.f000b96);
			writer.Write(this.f000b97);
		}

		// Token: 0x040008DD RID: 2269
		internal int f000b96;

		// Token: 0x040008DE RID: 2270
		internal int f000b97;
	}
}
