using System;
using Aspose.Words.NS012;

namespace Aspose.Words
{
	// Token: 0x02000058 RID: 88
	public class FootnoteOptions
	{
		// Token: 0x06000587 RID: 1415 RVA: 0x0000D5F0 File Offset: 0x0000B7F0
		internal FootnoteOptions(i000187 parent, FootnoteType footnoteType)
		{
			this.f000a4c = parent;
			this.f0015d1 = (footnoteType == FootnoteType.Endnote);
		}

		// Token: 0x17000222 RID: 546
		// (get) Token: 0x06000588 RID: 1416 RVA: 0x0000D60C File Offset: 0x0000B80C
		// (set) Token: 0x06000589 RID: 1417 RVA: 0x0000D620 File Offset: 0x0000B820
		public FootnoteLocation Location
		{
			get
			{
				return (FootnoteLocation)this.m0006a1(2500);
			}
			set
			{
				this.m0006a2(2500, value);
			}
		}

		// Token: 0x17000223 RID: 547
		// (get) Token: 0x0600058A RID: 1418 RVA: 0x0000D634 File Offset: 0x0000B834
		// (set) Token: 0x0600058B RID: 1419 RVA: 0x0000D648 File Offset: 0x0000B848
		public NumberStyle NumberStyle
		{
			get
			{
				return (NumberStyle)this.m0006a1(2530);
			}
			set
			{
				this.m0006a2(2530, value);
			}
		}

		// Token: 0x17000224 RID: 548
		// (get) Token: 0x0600058C RID: 1420 RVA: 0x0000D65C File Offset: 0x0000B85C
		// (set) Token: 0x0600058D RID: 1421 RVA: 0x0000D670 File Offset: 0x0000B870
		public int StartNumber
		{
			get
			{
				return (int)this.m0006a1(2520);
			}
			set
			{
				this.m0006a2(2520, value);
			}
		}

		// Token: 0x17000225 RID: 549
		// (get) Token: 0x0600058E RID: 1422 RVA: 0x0000D684 File Offset: 0x0000B884
		// (set) Token: 0x0600058F RID: 1423 RVA: 0x0000D698 File Offset: 0x0000B898
		public FootnoteNumberingRule RestartRule
		{
			get
			{
				return (FootnoteNumberingRule)this.m0006a1(2510);
			}
			set
			{
				this.m0006a2(2510, value);
			}
		}

		// Token: 0x06000590 RID: 1424 RVA: 0x0000D6AC File Offset: 0x0000B8AC
		private object m0006a1(int p0)
		{
			if (this.f0015d1)
			{
				p0 += 100;
			}
			object obj = this.f000a4c.m000537(p0);
			if (obj == null)
			{
				return this.f000a4c.m000538(p0);
			}
			return obj;
		}

		// Token: 0x06000591 RID: 1425 RVA: 0x0000D6E8 File Offset: 0x0000B8E8
		private void m0006a2(int p0, object p1)
		{
			if (this.f0015d1)
			{
				p0 += 100;
			}
			this.f000a4c.m000539(p0, p1);
		}

		// Token: 0x0400033F RID: 831
		private readonly i000187 f000a4c;

		// Token: 0x04000340 RID: 832
		private readonly bool f0015d1;
	}
}
