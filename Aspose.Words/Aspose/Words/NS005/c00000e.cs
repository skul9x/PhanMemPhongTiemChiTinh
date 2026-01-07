using System;
using System.IO;

namespace Aspose.Words.NS005
{
	// Token: 0x020000C8 RID: 200
	internal class c00000e
	{
		// Token: 0x060008A9 RID: 2217 RVA: 0x000215D4 File Offset: 0x0001F7D4
		internal c00000e(BinaryReader reader, bool isAes)
		{
			this.f000015 = reader.ReadInt32();
			if (this.f000015 != 16)
			{
				throw new InvalidOperationException("Unexpected salt size.");
			}
			this.f000016 = reader.ReadBytes(this.f000015);
			this.f000017 = reader.ReadBytes(16);
			this.f000018 = reader.ReadInt32();
			this.f000019 = reader.ReadBytes(isAes ? 32 : 20);
		}

		// Token: 0x040007B3 RID: 1971
		internal int f000015;

		// Token: 0x040007B4 RID: 1972
		internal byte[] f000016;

		// Token: 0x040007B5 RID: 1973
		internal byte[] f000017;

		// Token: 0x040007B6 RID: 1974
		internal int f000018;

		// Token: 0x040007B7 RID: 1975
		internal byte[] f000019;
	}
}
