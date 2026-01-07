using System;
using System.IO;
using System.Text;

namespace Aspose.Words.NS003
{
	// Token: 0x020000A7 RID: 167
	internal class c00009b : BinaryWriter
	{
		// Token: 0x060007F5 RID: 2037 RVA: 0x00019A44 File Offset: 0x00017C44
		internal c00009b(Stream stream) : base(stream, Encoding.Unicode)
		{
		}

		// Token: 0x060007F6 RID: 2038 RVA: 0x00019A54 File Offset: 0x00017C54
		internal void m000193(enum000097 p0, int p1)
		{
			this.m000197(p0);
			this.Write((byte)p1);
		}

		// Token: 0x060007F7 RID: 2039 RVA: 0x00019A68 File Offset: 0x00017C68
		internal void m000194(enum000097 p0, int p1)
		{
			this.m000197(p0);
			this.Write((short)p1);
		}

		// Token: 0x060007F8 RID: 2040 RVA: 0x00019A7C File Offset: 0x00017C7C
		internal void m000195(enum000097 p0, int p1)
		{
			this.m000197(p0);
			this.Write(p1);
		}

		// Token: 0x060007F9 RID: 2041 RVA: 0x00019A8C File Offset: 0x00017C8C
		internal void m000196(enum000097 p0, bool p1)
		{
			this.m000193(p0, p1 ? 1 : 0);
		}

		// Token: 0x060007FA RID: 2042 RVA: 0x00019A9C File Offset: 0x00017C9C
		internal void m000197(enum000097 p0)
		{
			this.Write((ushort)p0);
		}
	}
}
