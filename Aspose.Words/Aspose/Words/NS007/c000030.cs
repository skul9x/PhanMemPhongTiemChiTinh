using System;
using System.IO;

namespace Aspose.Words.NS007
{
	// Token: 0x020000D5 RID: 213
	internal abstract class c000030
	{
		// Token: 0x060008DF RID: 2271 RVA: 0x00022DD0 File Offset: 0x00020FD0
		internal c000030(BinaryReader reader)
		{
			this.f000053 = reader;
			this.f000054 = reader.BaseStream.Position;
			reader.BaseStream.Seek(511L, SeekOrigin.Current);
			this.f000055 = (int)reader.ReadByte();
			reader.BaseStream.Seek(this.f000054, SeekOrigin.Begin);
		}

		// Token: 0x170002B4 RID: 692
		// (get) Token: 0x060008E0 RID: 2272 RVA: 0x00022E30 File Offset: 0x00021030
		protected long p000014
		{
			get
			{
				return this.f000054;
			}
		}

		// Token: 0x170002B5 RID: 693
		// (get) Token: 0x060008E1 RID: 2273 RVA: 0x00022E38 File Offset: 0x00021038
		protected int p000015
		{
			get
			{
				return this.f000055;
			}
		}

		// Token: 0x170002B6 RID: 694
		// (get) Token: 0x060008E2 RID: 2274 RVA: 0x00022E40 File Offset: 0x00021040
		protected BinaryReader p000016
		{
			get
			{
				return this.f000053;
			}
		}

		// Token: 0x040007EF RID: 2031
		private readonly BinaryReader f000053;

		// Token: 0x040007F0 RID: 2032
		private readonly long f000054;

		// Token: 0x040007F1 RID: 2033
		private readonly int f000055;
	}
}
