using System;
using Aspose.Words.Lists;
using Aspose.Words.NS012;
using Aspose.Words.NS042;
using Aspose.Words.NS044;
using Aspose.Words.NS047;
using Aspose.Words.Tables;

namespace Aspose.Words.NS049
{
	// Token: 0x02000418 RID: 1048
	internal class c0003b1 : c0003c1
	{
		// Token: 0x06002587 RID: 9607 RVA: 0x000CD334 File Offset: 0x000CB534
		internal c0003b1(c0003c0 htmlWriter) : base(htmlWriter)
		{
		}

		// Token: 0x06002588 RID: 9608 RVA: 0x000CD340 File Offset: 0x000CB540
		internal override void m000b3e(Section p0)
		{
			base.m000b3e(p0);
			c0002a7 c0002a = new c0002a7();
			c0003c2.m000b4b(p0.PageSetup, c0002a, !p0.p0002fe && base.p00029b.p000337);
			base.m000b46(c0002a.m0008a9(base.p00029c));
		}

		// Token: 0x06002589 RID: 9609 RVA: 0x000CD390 File Offset: 0x000CB590
		internal override void m000b3f(Paragraph p0, bool p1)
		{
			double num;
			double p2;
			bool flag;
			p0.m00138c(out num, out p2, out flag);
			ParagraphFormat p3 = new ParagraphFormat(p0.m000c26(false), p0.Document.Styles);
			string p4 = c0003a6.m000ad0(p3, p2, p1, base.p00029b.HtmlExportAllowNegativeLeftIndent);
			base.m000b46(p4);
		}

		// Token: 0x0600258A RID: 9610 RVA: 0x000CD3E0 File Offset: 0x000CB5E0
		internal override void m000b40(Font p0, enum0001bd p1, bool p2)
		{
			string p3 = c0003b4.m000b11(p0, p1, p2);
			base.m000b47(p3);
		}

		// Token: 0x0600258B RID: 9611 RVA: 0x000CD400 File Offset: 0x000CB600
		internal override void m000b41(ListLevel p0, double p1)
		{
			string p2 = c0003c2.m000b48(base.p000299, p0, p1);
			base.m000b46(p2);
		}

		// Token: 0x0600258C RID: 9612 RVA: 0x000CD424 File Offset: 0x000CB624
		internal override void m000b42(BorderCollection p0)
		{
			string p = c0003b3.m000afd(p0, false, true);
			base.m000b46(p);
		}

		// Token: 0x0600258D RID: 9613 RVA: 0x000CD444 File Offset: 0x000CB644
		internal override void m000b43(Table p0, double p1)
		{
			string p2 = c0003b5.m000b19(p0, p1);
			base.m000b46(p2);
		}

		// Token: 0x0600258E RID: 9614 RVA: 0x000CD460 File Offset: 0x000CB660
		internal override void m000b44(Row p0)
		{
			string p = c0003b5.m000b17(p0.RowFormat);
			base.m000b46(p);
		}

		// Token: 0x0600258F RID: 9615 RVA: 0x000CD480 File Offset: 0x000CB680
		internal override void m000b45(c000366 p0)
		{
			string p = c0003b5.m000b14(p0);
			base.m000b46(p);
		}
	}
}
