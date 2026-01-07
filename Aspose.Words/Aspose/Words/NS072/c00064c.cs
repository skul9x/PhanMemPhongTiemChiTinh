using System;

namespace Aspose.Words.NS072
{
	// Token: 0x020005CC RID: 1484
	internal class c00064c : c000623
	{
		// Token: 0x0600396F RID: 14703 RVA: 0x00134074 File Offset: 0x00132274
		internal c00064c(c000624 context, string title, int level, c00064d destination) : base(context)
		{
			this.f000b0b = title;
			this.f001465 = level;
			this.f000a9a = destination;
		}

		// Token: 0x06003970 RID: 14704 RVA: 0x00134094 File Offset: 0x00132294
		public override void WriteToPdf(c000621 writer)
		{
			writer.m0013e4(this);
			writer.m001138();
			writer.m00113b("/Title", this.f000b0b);
			writer.m00113a("/Parent", this.f000a35.p0004e4);
			if (this.f001c50 != null)
			{
				writer.m00113a("/Prev", this.f001c50.p0004e4);
			}
			if (this.f001725 != null)
			{
				writer.m00113a("/Next", this.f001725.p0004e4);
			}
			if (this.f001ac2 != null)
			{
				writer.m00113a("/First", this.f001ac2.p0004e4);
			}
			if (this.f001ac3 != null)
			{
				writer.m00113a("/Last", this.f001ac3.p0004e4);
			}
			if (this.f001ac2 != null)
			{
				int num = this.m001198();
				if (this.f001465 >= this.f000129.p0004e8.p0004d3)
				{
					num = -num;
				}
				writer.m00113a("/Count", num);
			}
			writer.m000006("/Dest");
			this.f000a9a.m00118e(writer);
			writer.m001139();
			writer.m0013e5();
			for (c00064c c00064c = this.f001ac2; c00064c != null; c00064c = c00064c.f001725)
			{
				c00064c.WriteToPdf(writer);
			}
		}

		// Token: 0x06003971 RID: 14705 RVA: 0x001341C0 File Offset: 0x001323C0
		internal void m000b8d(c00064c p0)
		{
			if (this.f001ac2 == null)
			{
				this.f001ac2 = p0;
			}
			else
			{
				this.f001ac3.f001725 = p0;
				p0.f001c50 = this.f001ac3;
			}
			this.f001ac3 = p0;
			p0.f000a35 = this;
		}

		// Token: 0x06003972 RID: 14706 RVA: 0x001341FC File Offset: 0x001323FC
		private int m001198()
		{
			int num = 0;
			for (c00064c c00064c = this.f001ac2; c00064c != null; c00064c = c00064c.f001725)
			{
				num++;
			}
			return num;
		}

		// Token: 0x04002919 RID: 10521
		internal string f000b0b;

		// Token: 0x0400291A RID: 10522
		internal int f001465;

		// Token: 0x0400291B RID: 10523
		internal c00064d f000a9a;

		// Token: 0x0400291C RID: 10524
		internal c00064c f000a35;

		// Token: 0x0400291D RID: 10525
		internal c00064c f001c50;

		// Token: 0x0400291E RID: 10526
		internal c00064c f001725;

		// Token: 0x0400291F RID: 10527
		internal c00064c f001ac2;

		// Token: 0x04002920 RID: 10528
		internal c00064c f001ac3;
	}
}
