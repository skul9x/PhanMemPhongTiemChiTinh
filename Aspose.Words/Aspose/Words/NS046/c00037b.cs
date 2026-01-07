using System;

namespace Aspose.Words.NS046
{
	// Token: 0x020003D4 RID: 980
	internal class c00037b
	{
		// Token: 0x060022EB RID: 8939 RVA: 0x000BD828 File Offset: 0x000BBA28
		internal c00037b(c000395 context)
		{
			this.f000129 = context;
			this.f0013a2 = new c00037a(context);
			this.f0013a3 = new c0003a1(context);
			this.f0013a4 = new c0003a2(context);
			this.f0013a5 = new c0003a5(context);
			this.f0013a6 = new c000397(context);
			this.f0013a7 = new c000398(context);
			this.f0013a8 = new c000399(context);
			this.f0013a9 = this.f0013a4;
		}

		// Token: 0x060022EC RID: 8940 RVA: 0x000BD8A4 File Offset: 0x000BBAA4
		internal bool m00001a(c000389 p0)
		{
			return this.f0013a9.m00001a(p0) || this.m00001a(this.f0013a4, p0) || this.m00001a(this.f0013a5, p0) || this.m00001a(this.f0013a7, p0) || this.m00001a(this.f0013a6, p0) || this.m00001a(this.f0013a8, p0) || this.m00001a(this.f0013a3, p0) || this.m00001a(this.f0013a2, p0);
		}

		// Token: 0x060022ED RID: 8941 RVA: 0x000BD93C File Offset: 0x000BBB3C
		private bool m00001a(c0003a0 p0, c000389 p1)
		{
			if (p0 == this.f0013a9)
			{
				return false;
			}
			if (p0.m00001a(p1))
			{
				this.f0013a9 = p0;
				return true;
			}
			return false;
		}

		// Token: 0x04001DBC RID: 7612
		private c000395 f000129;

		// Token: 0x04001DBD RID: 7613
		private c00037a f0013a2;

		// Token: 0x04001DBE RID: 7614
		private c0003a1 f0013a3;

		// Token: 0x04001DBF RID: 7615
		private c0003a2 f0013a4;

		// Token: 0x04001DC0 RID: 7616
		private c0003a5 f0013a5;

		// Token: 0x04001DC1 RID: 7617
		private c000397 f0013a6;

		// Token: 0x04001DC2 RID: 7618
		private c000398 f0013a7;

		// Token: 0x04001DC3 RID: 7619
		private c000399 f0013a8;

		// Token: 0x04001DC4 RID: 7620
		private c0003a0 f0013a9;
	}
}
