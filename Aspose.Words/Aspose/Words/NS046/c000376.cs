using System;

namespace Aspose.Words.NS046
{
	// Token: 0x020003CF RID: 975
	internal class c000376 : c00037c
	{
		// Token: 0x060022C7 RID: 8903 RVA: 0x000BBA40 File Offset: 0x000B9C40
		internal c000376(c000395 context, bool isAuto) : base(context)
		{
			this.f001ec2 = isAuto;
		}

		// Token: 0x060022C8 RID: 8904 RVA: 0x000BBA50 File Offset: 0x000B9C50
		internal override void m000a49(c000389 p0)
		{
			enum00039f p00000a = base.p000276.p00000a;
			if (p00000a == enum00039f.f0004d5)
			{
				this.f001ec3 = new Footnote(base.p00001f, FootnoteType.Footnote, this.f001ec2, base.p000261.m001349());
				base.p000277.m0005d0(this.f001ec3);
				return;
			}
			base.m000a49(p0);
		}

		// Token: 0x060022C9 RID: 8905 RVA: 0x000BBAAC File Offset: 0x000B9CAC
		internal override void m000a4a()
		{
			enum00039f p00000a = base.p000276.p00000a;
			if (p00000a == enum00039f.f0004d5)
			{
				base.p000277.m0005d1();
				return;
			}
			base.m000a4a();
		}

		// Token: 0x060022CA RID: 8906 RVA: 0x000BBADC File Offset: 0x000B9CDC
		internal override void m000a4d(c000389 p0)
		{
			if (p0.m000a76() == "\\ftnalt")
			{
				this.f001ec3.m001412(FootnoteType.Endnote);
				return;
			}
			base.m000a4d(p0);
		}

		// Token: 0x04001DB6 RID: 7606
		private readonly bool f001ec2;

		// Token: 0x04001DB7 RID: 7607
		private Footnote f001ec3;
	}
}
