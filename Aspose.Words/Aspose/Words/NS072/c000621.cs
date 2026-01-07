using System;
using System.IO;
using Aspose.Words.NS013;

namespace Aspose.Words.NS072
{
	// Token: 0x020005A7 RID: 1447
	internal class c000621 : c000622
	{
		// Token: 0x060037FE RID: 14334 RVA: 0x0012FA04 File Offset: 0x0012DC04
		public c000621(Stream stream) : base(stream)
		{
			this.f001f78 = new c00002f();
			this.f001f78.m000063(0, 0);
		}

		// Token: 0x17000CC5 RID: 3269
		// (get) Token: 0x060037FF RID: 14335 RVA: 0x0012FA2C File Offset: 0x0012DC2C
		public int p00069d
		{
			get
			{
				return this.f001f78.p000006;
			}
		}

		// Token: 0x06003800 RID: 14336 RVA: 0x0012FA3C File Offset: 0x0012DC3C
		public void m0013e4(c000623 p0)
		{
			this.f001f78.m000063(p0.p0000a6, (int)base.p000110.Position);
			base.m0007c7("{0} 0 obj", p0.p0000a6);
		}

		// Token: 0x06003801 RID: 14337 RVA: 0x0012FA78 File Offset: 0x0012DC78
		public void m0013e5()
		{
			base.m0007c7();
			base.m0007c7("endobj");
		}

		// Token: 0x06003802 RID: 14338 RVA: 0x0012FA8C File Offset: 0x0012DC8C
		public int m0013e6()
		{
			int result = (int)base.p000110.Position;
			base.m0007c7("xref");
			base.m0007c7("0 {0}", this.f001f78.p000006);
			base.m0007c7("0000000000 65535 f");
			for (int i = 1; i < this.f001f78.p000006; i++)
			{
				base.m0007c7("{0:0000000000} 00000 n", this.f001f78.m00006b(i));
			}
			return result;
		}

		// Token: 0x04002875 RID: 10357
		private readonly c00002f f001f78;
	}
}
