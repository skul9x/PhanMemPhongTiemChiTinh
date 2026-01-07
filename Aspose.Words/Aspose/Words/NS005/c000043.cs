using System;
using System.IO;
using Aspose.Words.NS003;

namespace Aspose.Words.NS005
{
	// Token: 0x020000CA RID: 202
	internal class c000043
	{
		// Token: 0x060008B1 RID: 2225 RVA: 0x00021980 File Offset: 0x0001FB80
		internal c000043(BinaryReader reader)
		{
			int num = reader.ReadInt32();
			this.f000088 = (enum000035)reader.ReadInt32();
			this.f000089 = reader.ReadInt32();
			this.f00008a = (enum000033)reader.ReadInt32();
			this.f00008b = (enum000010)reader.ReadInt32();
			this.f00008c = reader.ReadInt32();
			this.f00008d = reader.ReadInt32();
			reader.ReadInt32();
			reader.ReadInt32();
			this.f00008e = c00002c.m000053(reader, num - 32);
		}

		// Token: 0x040007BB RID: 1979
		internal enum000035 f000088;

		// Token: 0x040007BC RID: 1980
		internal int f000089;

		// Token: 0x040007BD RID: 1981
		internal enum000033 f00008a;

		// Token: 0x040007BE RID: 1982
		internal enum000010 f00008b;

		// Token: 0x040007BF RID: 1983
		internal int f00008c;

		// Token: 0x040007C0 RID: 1984
		internal int f00008d;

		// Token: 0x040007C1 RID: 1985
		internal string f00008e;
	}
}
