using System;
using System.Collections;
using Aspose.Words.NS012;

namespace Aspose.Words.NS049
{
	// Token: 0x02000415 RID: 1045
	internal class c0003ae
	{
		// Token: 0x0600257D RID: 9597 RVA: 0x000CD014 File Offset: 0x000CB214
		internal c0003ae(c0003c0 htmlWriter)
		{
			this.f001462 = htmlWriter;
			this.f00146a = this.f001462.p00001f.FootnoteOptions.StartNumber;
			this.f00146b = this.f001462.p00001f.EndnoteOptions.StartNumber;
		}

		// Token: 0x0600257E RID: 9598 RVA: 0x000CD08C File Offset: 0x000CB28C
		internal void m000aed()
		{
			this.f00146c = false;
			this.m000aee(this.f001468);
			this.m000aee(this.f001469);
		}

		// Token: 0x0600257F RID: 9599 RVA: 0x000CD0B0 File Offset: 0x000CB2B0
		private void m000aee(ArrayList p0)
		{
			if (p0.Count == 0)
			{
				return;
			}
			this.f001462.m00135f();
			foreach (object obj in p0)
			{
				c0003b0 c0003b = (c0003b0)obj;
				this.f00146d = c0003b;
				this.f00146e = true;
				c0003b.f001473.Accept(this.f001462);
			}
		}

		// Token: 0x06002580 RID: 9600 RVA: 0x000CD134 File Offset: 0x000CB334
		internal VisitorAction m000aef(Footnote p0)
		{
			if (this.f00146c)
			{
				ArrayList arrayList;
				string arg;
				NumberStyle numberStyle;
				int p;
				switch (p0.FootnoteType)
				{
				case FootnoteType.Footnote:
					arrayList = this.f001468;
					arg = "ftn";
					numberStyle = this.f001462.p00001f.FootnoteOptions.NumberStyle;
					p = this.f00146a++;
					break;
				case FootnoteType.Endnote:
					arrayList = this.f001469;
					arg = "edn";
					numberStyle = this.f001462.p00001f.EndnoteOptions.NumberStyle;
					p = this.f00146b++;
					break;
				default:
					throw new InvalidOperationException(string.Intern("Unknown footnote/endnote type."));
				}
				c0003b0 c0003b = new c0003b0();
				c0003b.f001473 = p0;
				c0003b.f00146f = this.f001467.m000715(p, numberStyle, null);
				c0003b.f001470 = string.Format("[{0}]", c0003b.f00146f);
				int num = arrayList.Count + 1;
				c0003b.f001471 = string.Format("_{0}{1}", arg, num);
				c0003b.f001472 = string.Format("_{0}ref{1}", arg, num);
				arrayList.Add(c0003b);
				this.f001462.m001365(c0003b.f001472);
				this.f001462.m0005b0(c0003b.f001470, "#" + c0003b.f001471, true);
				return VisitorAction.SkipThisNode;
			}
			return VisitorAction.Continue;
		}

		// Token: 0x06002581 RID: 9601 RVA: 0x000CD2A4 File Offset: 0x000CB4A4
		internal VisitorAction m000af0(Footnote p0)
		{
			return VisitorAction.Continue;
		}

		// Token: 0x06002582 RID: 9602 RVA: 0x000CD2A8 File Offset: 0x000CB4A8
		internal void m000af1()
		{
			if (this.f00146e)
			{
				this.f001462.m001365(this.f00146d.f001471);
				this.f001462.m0005b0(this.f00146d.f001470, "#" + this.f00146d.f001472, true);
				this.f00146e = false;
			}
		}

		// Token: 0x04001F60 RID: 8032
		private readonly c0003c0 f001462;

		// Token: 0x04001F61 RID: 8033
		private readonly c00021d f001467 = new c00021d();

		// Token: 0x04001F62 RID: 8034
		private readonly c0003af f001468 = new c0003af();

		// Token: 0x04001F63 RID: 8035
		private readonly c0003af f001469 = new c0003af();

		// Token: 0x04001F64 RID: 8036
		private int f00146a;

		// Token: 0x04001F65 RID: 8037
		private int f00146b;

		// Token: 0x04001F66 RID: 8038
		private bool f00146c = true;

		// Token: 0x04001F67 RID: 8039
		private c0003b0 f00146d;

		// Token: 0x04001F68 RID: 8040
		private bool f00146e;
	}
}
