using System;
using System.IO;

namespace Aspose.Words.NS011
{
	// Token: 0x02000111 RID: 273
	internal class c000251 : c000039
	{
		// Token: 0x06000AFA RID: 2810 RVA: 0x0002AF2C File Offset: 0x0002912C
		internal c000251() : base(enum00003a.f000077, 0)
		{
		}

		// Token: 0x06000AFB RID: 2811 RVA: 0x0002AF3C File Offset: 0x0002913C
		protected override void DoRead(BinaryReader reader)
		{
			this.f000b96 = reader.ReadInt32();
			this.f000b98 = reader.ReadInt32();
		}

		// Token: 0x06000AFC RID: 2812 RVA: 0x0002AF58 File Offset: 0x00029158
		protected override void DoWrite(BinaryWriter writer)
		{
			writer.Write(this.f000b96);
			writer.Write(this.f000b98);
		}

		// Token: 0x040008E0 RID: 2272
		internal int f000b96;

		// Token: 0x040008E1 RID: 2273
		internal int f000b98;
	}
}
