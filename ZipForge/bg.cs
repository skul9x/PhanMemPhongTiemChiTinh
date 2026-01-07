using System;
using ComponentAce.Compression.Archiver;

// Token: 0x02000067 RID: 103
internal class bg
{
	// Token: 0x06000466 RID: 1126 RVA: 0x00019950 File Offset: 0x00018950
	public static bm a(CompressionMethod A_0, byte A_1)
	{
		if (A_0 <= CompressionMethod.Deflate)
		{
			if (A_0 == CompressionMethod.None)
			{
				return new bz();
			}
			if (A_0 == CompressionMethod.Deflate)
			{
				return new a5();
			}
		}
		else
		{
			if (A_0 == CompressionMethod.BZIP2)
			{
				return new d();
			}
			if (A_0 == CompressionMethod.PPMd)
			{
				return new bk();
			}
		}
		throw b2.a(42);
	}
}
