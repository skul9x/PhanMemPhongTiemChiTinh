using System;
using System.Text;
using Aspose.Words.NS013;

namespace Aspose.Words.NS065
{
	// Token: 0x020004F4 RID: 1268
	internal class c00056b
	{
		// Token: 0x06002E9D RID: 11933 RVA: 0x0010E354 File Offset: 0x0010C554
		internal static void m000f1d(PageSetup p0, c000565 p1)
		{
			p1.m0009c8("PageWidth", p0.PageWidth);
			p1.m0009c8("PageHeight", p0.PageHeight);
			p1.m0009c8("PageMarginTop", p0.TopMargin);
			p1.m0009c8("PageMarginBottom", p0.BottomMargin);
			p1.m0009c8("PageMarginLeft", p0.LeftMargin);
			p1.m0009c8("PageMarginRight", p0.RightMargin);
			p1.m0009c8("IsNewPage", p0.SectionStart != SectionStart.Continuous);
			if (p0.RestartPageNumbering)
			{
				p1.m0009c8("IsPageNumberRestarted", true);
				p1.m0009c8("StartingPageNumber", p0.PageStartingNumber);
			}
			if (p0.TextColumns.Count > 1)
			{
				p1.m0009c8("ColumnCount", p0.TextColumns.Count);
				p1.m0009c8("ColumnWidths", c00056b.m000a22(p0.TextColumns));
				p1.m0009c8("ColumnSpacing", c00056b.m000f1e(p0.TextColumns));
			}
		}

		// Token: 0x06002E9E RID: 11934 RVA: 0x0010E454 File Offset: 0x0010C654
		private static string m000a22(TextColumnCollection p0)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (p0.EvenlySpaced)
			{
				for (int i = 0; i < p0.Count; i++)
				{
					stringBuilder.AppendFormat("{0} ", c0001c3.m00065d(p0.Width));
				}
			}
			else
			{
				for (int j = 0; j < p0.Count; j++)
				{
					stringBuilder.AppendFormat("{0} ", c0001c3.m00065d(p0[j].Width));
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06002E9F RID: 11935 RVA: 0x0010E4D0 File Offset: 0x0010C6D0
		private static string m000f1e(TextColumnCollection p0)
		{
			StringBuilder stringBuilder = new StringBuilder();
			int num = p0.Count - 1;
			if (p0.EvenlySpaced)
			{
				for (int i = 0; i < num; i++)
				{
					stringBuilder.AppendFormat("{0} ", c0001c3.m00065d(p0.Spacing));
				}
			}
			else
			{
				for (int j = 0; j < num; j++)
				{
					stringBuilder.AppendFormat("{0} ", c0001c3.m00065d(p0[j].SpaceAfter));
				}
			}
			return stringBuilder.ToString();
		}
	}
}
