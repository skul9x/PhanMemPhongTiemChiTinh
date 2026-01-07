using System;
using Aspose.Words.NS012;

namespace Aspose.Words.NS019
{
	// Token: 0x02000281 RID: 641
	internal abstract class c0002ea
	{
		// Token: 0x06001604 RID: 5636 RVA: 0x0005F230 File Offset: 0x0005D430
		internal void m000814(c0002e7 p0, c000212 p1)
		{
			this.f000f8b = p0;
			this.f000f8c = p1;
			if (this.f000f8b.p0005f0)
			{
				this.DoExpand(this.f000f8b.p0005fd);
			}
			if (this.f000f8b.p0005f1)
			{
				this.DoExpand(this.f000f8b.p0005fe);
			}
			if (this.f000f8b.p0005ec)
			{
				this.DoExpand(enum0001b4.f000130);
			}
			if (this.f000f8b.p0005ed)
			{
				this.DoExpand(enum0001b4.f000131);
			}
			if (this.f000f8b.p0005ee)
			{
				this.DoExpand(enum0001b4.f00012e);
			}
			if (this.f000f8b.p0005ef)
			{
				this.DoExpand(enum0001b4.f00012f);
			}
			if (this.f000f8b.p0005ee && this.f000f8b.p0005ec)
			{
				this.DoExpand(enum0001b4.f000910);
			}
			if (this.f000f8b.p0005ee && this.f000f8b.p0005ed)
			{
				this.DoExpand(enum0001b4.f00090f);
			}
			if (this.f000f8b.p0005ef && this.f000f8b.p0005ec)
			{
				this.DoExpand(enum0001b4.f000912);
			}
			if (this.f000f8b.p0005ef && this.f000f8b.p0005ed)
			{
				this.DoExpand(enum0001b4.f000911);
			}
		}

		// Token: 0x06001605 RID: 5637
		protected abstract void DoExpand(enum0001b4 type);

		// Token: 0x040015A2 RID: 5538
		protected c0002e7 f000f8b;

		// Token: 0x040015A3 RID: 5539
		protected c000212 f000f8c;
	}
}
