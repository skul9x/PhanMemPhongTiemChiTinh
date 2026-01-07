using System;
using Aspose.Words.Fields;

namespace Aspose.Words.NS055
{
	// Token: 0x02000457 RID: 1111
	internal class c0004d0 : DocumentVisitor
	{
		// Token: 0x060027D3 RID: 10195 RVA: 0x000DDB5C File Offset: 0x000DBD5C
		internal c0004d0()
		{
		}

		// Token: 0x060027D4 RID: 10196 RVA: 0x000DDB64 File Offset: 0x000DBD64
		internal static c0004cc m000c9d(Node p0, string p1)
		{
			c0004d0 c0004d = new c0004d0();
			c0004d.f001625 = p1;
			p0.Accept(c0004d);
			return c0004d.f001628;
		}

		// Token: 0x060027D5 RID: 10197 RVA: 0x000DDB8C File Offset: 0x000DBD8C
		public override VisitorAction VisitFieldStart(FieldStart fieldStart)
		{
			this.f001736 = (fieldStart.FieldType == FieldType.FieldMergeField);
			if (this.f001736)
			{
				this.f001737 = fieldStart;
			}
			return VisitorAction.Continue;
		}

		// Token: 0x060027D6 RID: 10198 RVA: 0x000DDBB0 File Offset: 0x000DBDB0
		public override VisitorAction VisitFieldSeparator(FieldSeparator fieldSeparator)
		{
			if (this.f001736)
			{
				this.f001738 = fieldSeparator;
			}
			return VisitorAction.Continue;
		}

		// Token: 0x060027D7 RID: 10199 RVA: 0x000DDBC4 File Offset: 0x000DBDC4
		public override VisitorAction VisitFieldEnd(FieldEnd fieldEnd)
		{
			if (this.f001736)
			{
				c0004cc c0004cc = c0004ca.m000c9a(this.f001737, this.f001738, fieldEnd) as c0004cc;
				if (string.Compare(c0004cc.p00035e, this.f001625, true) == 0)
				{
					this.f001628 = c0004cc;
					return VisitorAction.Stop;
				}
			}
			return VisitorAction.Continue;
		}

		// Token: 0x040020C0 RID: 8384
		private string f001625;

		// Token: 0x040020C1 RID: 8385
		private bool f001736;

		// Token: 0x040020C2 RID: 8386
		private FieldStart f001737;

		// Token: 0x040020C3 RID: 8387
		private FieldSeparator f001738;

		// Token: 0x040020C4 RID: 8388
		private c0004cc f001628;
	}
}
