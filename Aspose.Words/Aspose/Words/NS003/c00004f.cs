using System;
using System.IO;

namespace Aspose.Words.NS003
{
	// Token: 0x02000092 RID: 146
	internal class c00004f : i0001ad
	{
		// Token: 0x06000744 RID: 1860 RVA: 0x00012248 File Offset: 0x00010448
		internal c00004f(BinaryReader reader)
		{
			this.f001e16 = reader.ReadByte();
			reader.BaseStream.Seek(12L, SeekOrigin.Current);
		}

		// Token: 0x06000745 RID: 1861 RVA: 0x0001226C File Offset: 0x0001046C
		internal c00004f(byte wordOffset)
		{
			this.f001e16 = wordOffset;
		}

		// Token: 0x06000746 RID: 1862 RVA: 0x0001227C File Offset: 0x0001047C
		internal new string ToString()
		{
			return string.Format("BX, WordOffset:{0}", this.f001e16);
		}

		// Token: 0x06000747 RID: 1863 RVA: 0x00012294 File Offset: 0x00010494
		void i0001ad.m000006(BinaryWriter p0)
		{
			p0.Write(this.f001e16);
			p0.BaseStream.Seek(12L, SeekOrigin.Current);
		}

		// Token: 0x04000445 RID: 1093
		internal const int f0000d5 = 13;

		// Token: 0x04000446 RID: 1094
		internal const int f001e15 = 12;

		// Token: 0x04000447 RID: 1095
		internal byte f001e16;
	}
}
