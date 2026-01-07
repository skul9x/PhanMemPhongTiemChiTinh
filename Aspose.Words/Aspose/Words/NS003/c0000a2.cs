using System;
using System.IO;

namespace Aspose.Words.NS003
{
	// Token: 0x020000AC RID: 172
	internal class c0000a2 : c000094
	{
		// Token: 0x0600081B RID: 2075 RVA: 0x00019E88 File Offset: 0x00018088
		internal c0000a2()
		{
		}

		// Token: 0x0600081C RID: 2076 RVA: 0x00019E90 File Offset: 0x00018090
		internal c0000a2(byte[] data) : base(data)
		{
		}

		// Token: 0x0600081D RID: 2077 RVA: 0x00019E9C File Offset: 0x0001809C
		internal c0000a2(BinaryReader reader)
		{
			int count = (int)reader.ReadInt16();
			base.p00005d = reader.ReadBytes(count);
		}

		// Token: 0x0600081E RID: 2078 RVA: 0x00019EC4 File Offset: 0x000180C4
		internal void m000006(BinaryWriter p0)
		{
			p0.Write((short)base.p00005d.Length);
			p0.Write(base.p00005d);
		}
	}
}
