using System;
using System.IO;

namespace Aspose.Words.NS072
{
	// Token: 0x020005DD RID: 1501
	internal class c00065d : c000631
	{
		// Token: 0x060039FC RID: 14844 RVA: 0x0013698C File Offset: 0x00134B8C
		internal c00065d(enum00061d compression)
		{
			this.f0006c7 = compression;
		}

		// Token: 0x060039FD RID: 14845 RVA: 0x001369A8 File Offset: 0x00134BA8
		internal override void m00116f(MemoryStream p0, Stream p1)
		{
			c00065e c00065e = new c00065e(p0);
			c00065e.p000524.WriteTo(p1);
		}

		// Token: 0x060039FE RID: 14846 RVA: 0x001369C8 File Offset: 0x00134BC8
		internal void m0011bc(int p0, int p1)
		{
			this.f00014f = p0;
			this.f001385 = p1;
		}

		// Token: 0x060039FF RID: 14847 RVA: 0x001369D8 File Offset: 0x00134BD8
		internal override void m001162(c000621 p0)
		{
			p0.m00113a("/Filter", "/CCITTFaxDecode");
			p0.m0007c7("/DecodeParms <<");
			p0.m00113a("/K", this.m0011bd());
			p0.m00113a("/Columns", this.f00014f);
			p0.m00113a("/Rows", this.f001385);
			p0.m0007c7(">>");
		}

		// Token: 0x06003A00 RID: 14848 RVA: 0x00136A40 File Offset: 0x00134C40
		private int m0011bd()
		{
			switch (this.f0006c7)
			{
			case enum00061d.f0006cb:
				return 0;
			case enum00061d.f0006cc:
				return -1;
			default:
				throw new InvalidOperationException(string.Intern("Unexpected compression."));
			}
		}

		// Token: 0x04002979 RID: 10617
		private const int f001c89 = 1728;

		// Token: 0x0400297A RID: 10618
		private int f00014f = 1728;

		// Token: 0x0400297B RID: 10619
		private int f001385;

		// Token: 0x0400297C RID: 10620
		private readonly enum00061d f0006c7;
	}
}
