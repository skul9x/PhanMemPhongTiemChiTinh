using System;
using System.IO;

namespace Aspose.Words.NS053
{
	// Token: 0x02000440 RID: 1088
	internal class c0004b7
	{
		// Token: 0x06002734 RID: 10036 RVA: 0x000DABF8 File Offset: 0x000D8DF8
		internal c0004b7(int id, int offset)
		{
			this.f000012 = id;
			this.f0000e0 = offset;
		}

		// Token: 0x06002735 RID: 10037 RVA: 0x000DAC10 File Offset: 0x000D8E10
		internal c0004b7(BinaryReader reader)
		{
			this.f000012 = reader.ReadInt32();
			this.f0000e0 = reader.ReadInt32();
		}

		// Token: 0x06002736 RID: 10038 RVA: 0x000DAC30 File Offset: 0x000D8E30
		internal void m000006(BinaryWriter p0)
		{
			p0.Write(this.f000012);
			p0.Write(this.f0000e0);
		}

		// Token: 0x04002055 RID: 8277
		internal int f000012;

		// Token: 0x04002056 RID: 8278
		internal int f0000e0;
	}
}
