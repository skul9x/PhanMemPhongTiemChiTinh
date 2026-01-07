using System;
using Aspose.Words.NS067;
using Aspose.Words.NS068;
using Aspose.Words.NS075;

namespace Aspose.Words.NS080
{
	// Token: 0x02000621 RID: 1569
	internal class c000698 : c000692
	{
		// Token: 0x06003BA0 RID: 15264 RVA: 0x0013E458 File Offset: 0x0013C658
		public override bool VisitGroup(c0005f5 group)
		{
			if (group.p00048d != null)
			{
				c0005a9 value = (c0005a9)group.p00048d;
				return 0 != (value & this.f001dc4);
			}
			return base.VisitGroup(group);
		}

		// Token: 0x06003BA1 RID: 15265 RVA: 0x0013E49C File Offset: 0x0013C69C
		public override void VisitGlyphs(c0005ef glyphs)
		{
			if (glyphs.p00048d != null)
			{
				c00058a op = (c00058a)glyphs.p00048d;
				if (op.p0001f0 && (this.f001dc4 & c0005a9.f001a9d) == 0)
				{
					return;
				}
				if (op == 12803 && (this.f001dc4 & c0005a9.f001a5e) == 0)
				{
					return;
				}
				if (op == 10754 && (this.f001dc4 & c0005a9.f0015a1) == 0)
				{
					return;
				}
			}
			base.VisitGlyphs(glyphs);
		}

		// Token: 0x17000D95 RID: 3477
		// (get) Token: 0x06003BA2 RID: 15266 RVA: 0x0013E540 File Offset: 0x0013C740
		// (set) Token: 0x06003BA3 RID: 15267 RVA: 0x0013E548 File Offset: 0x0013C748
		public c0005a9 p000553
		{
			get
			{
				return this.f001dc4;
			}
			set
			{
				this.f001dc4 = value;
			}
		}

		// Token: 0x04002B64 RID: 11108
		private c0005a9 f001dc4 = c0005a9.f000ac2;
	}
}
