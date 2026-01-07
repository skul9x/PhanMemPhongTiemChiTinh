using System;
using System.Collections;
using Aspose.Words.Drawing;
using Aspose.Words.NS013;

namespace Aspose.Words.NS010
{
	// Token: 0x020000F4 RID: 244
	internal class c0002e8
	{
		// Token: 0x06000A34 RID: 2612 RVA: 0x000284A0 File Offset: 0x000266A0
		internal c0002e8(Document doc)
		{
			this.f000f89 = 1025;
			this.f000f8a = new ArrayList();
			if (doc.p00001e != null)
			{
				doc.p00001e.m0006c5(this.m000940());
			}
			for (int i = 0; i < doc.Lists.p0002f6; i++)
			{
				Shape p = doc.Lists.m000c25(i);
				this.m00093f(p, false);
			}
		}

		// Token: 0x06000A35 RID: 2613 RVA: 0x00028510 File Offset: 0x00026710
		internal void m000707()
		{
			int num = c0001c3.m000641((long)this.f000f89, 1024);
			int num2 = num + 1;
			foreach (object obj in this.f000f8a)
			{
				ShapeBase shapeBase = (ShapeBase)obj;
				shapeBase.m0006c5(num2++);
			}
		}

		// Token: 0x06000A36 RID: 2614 RVA: 0x00028588 File Offset: 0x00026788
		internal void m00093f(ShapeBase p0, bool p1)
		{
			if (!p1)
			{
				p0.m0006c5(this.m000940());
				return;
			}
			this.f000f8a.Add(p0);
		}

		// Token: 0x06000A37 RID: 2615 RVA: 0x000285A8 File Offset: 0x000267A8
		private int m000940()
		{
			int result = this.f000f89;
			this.f000f89++;
			return result;
		}

		// Token: 0x04000899 RID: 2201
		private int f000f89;

		// Token: 0x0400089A RID: 2202
		private readonly ArrayList f000f8a;
	}
}
