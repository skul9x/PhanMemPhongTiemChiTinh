using System;
using System.Drawing;

namespace Aspose.Words.NS072
{
	// Token: 0x020005CD RID: 1485
	internal class c00064d
	{
		// Token: 0x06003973 RID: 14707 RVA: 0x00134224 File Offset: 0x00132424
		internal c00064d(string pageReference, PointF location)
		{
			this.f001c51 = pageReference;
			this.f001b2e = location;
		}

		// Token: 0x06003974 RID: 14708 RVA: 0x0013423C File Offset: 0x0013243C
		internal void m00118e(c000622 p0)
		{
			int num = (int)this.f001b2e.X;
			int num2 = (int)this.f001b2e.Y;
			p0.m000006("[{0} /XYZ {1} {2} 0]", this.f001c51, num, num2);
		}

		// Token: 0x04002921 RID: 10529
		private readonly string f001c51;

		// Token: 0x04002922 RID: 10530
		private readonly PointF f001b2e;
	}
}
