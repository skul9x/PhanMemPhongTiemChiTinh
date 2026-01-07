using System;

namespace Aspose.Words.NS072
{
	// Token: 0x020005C6 RID: 1478
	internal class c000642 : c000623
	{
		// Token: 0x06003933 RID: 14643 RVA: 0x001334B8 File Offset: 0x001316B8
		internal c000642(c000624 context) : base(context)
		{
			this.f001c1e = new c000643();
			this.f001c15 = new c00062a(context);
		}

		// Token: 0x06003934 RID: 14644 RVA: 0x001334D8 File Offset: 0x001316D8
		internal void m00118d(string p0)
		{
			this.f001c1e.Add(p0);
		}

		// Token: 0x06003935 RID: 14645 RVA: 0x001334E8 File Offset: 0x001316E8
		public override void WriteToPdf(c000621 writer)
		{
			writer.m0013e4(this);
			writer.m001138();
			writer.m00113a("/Type", "/Pages");
			writer.m00113a("/Count", this.f001c1e.Count);
			writer.m000006("/Kids");
			this.f001c1e.m00118e(writer);
			writer.m000006("/Resources");
			writer.m001138();
			this.f001c15.m001162(writer);
			writer.m001139();
			writer.m001139();
			writer.m0013e5();
			this.f001c15.m001163(writer);
		}

		// Token: 0x17000D0F RID: 3343
		// (get) Token: 0x06003936 RID: 14646 RVA: 0x0013357C File Offset: 0x0013177C
		internal int p000006
		{
			get
			{
				return this.f001c1e.Count;
			}
		}

		// Token: 0x17000D10 RID: 3344
		// (get) Token: 0x06003937 RID: 14647 RVA: 0x0013358C File Offset: 0x0013178C
		public c00062a p0004df
		{
			get
			{
				return this.f001c15;
			}
		}

		// Token: 0x040028F7 RID: 10487
		private readonly c00062a f001c15;

		// Token: 0x040028F8 RID: 10488
		private readonly c000643 f001c1e;
	}
}
