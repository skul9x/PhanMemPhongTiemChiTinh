using System;

namespace Aspose.Words.NS062
{
	// Token: 0x020004DE RID: 1246
	internal class c000556
	{
		// Token: 0x06002D42 RID: 11586 RVA: 0x00106568 File Offset: 0x00104768
		internal c000556(c000539 writer)
		{
			this.f0000c2 = writer;
		}

		// Token: 0x06002D43 RID: 11587 RVA: 0x00106578 File Offset: 0x00104778
		internal VisitorAction m00094e(BookmarkStart p0)
		{
			if (!this.f0000c2.p0003c0 && ((p0.ParentNode is Paragraph && (p0.ParentNode as Paragraph).p00064f) || !this.f0000c2.p0003bf))
			{
				if (c000556.m000e72(p0))
				{
					this.f0000c2.p000277.m00070b(string.Format("<text:bookmark-start text:name=\"{0}\"/>", p0.Name));
				}
				else
				{
					this.f0000c2.p000277.m00070b(string.Format("<text:bookmark text:name=\"{0}\"/>", p0.Name));
				}
			}
			return VisitorAction.Continue;
		}

		// Token: 0x06002D44 RID: 11588 RVA: 0x0010660C File Offset: 0x0010480C
		internal VisitorAction m00094f(BookmarkEnd p0)
		{
			if (!this.f0000c2.p0003c0 && ((p0.ParentNode is Paragraph && (p0.ParentNode as Paragraph).p00064f) || !this.f0000c2.p0003bf))
			{
				this.f0000c2.p000277.m00070b(string.Format("<text:bookmark-end text:name=\"{0}\"/>", p0.Name));
			}
			return VisitorAction.Continue;
		}

		// Token: 0x06002D45 RID: 11589 RVA: 0x00106674 File Offset: 0x00104874
		private static bool m000e72(BookmarkStart p0)
		{
			if (p0.ParentNode is Paragraph && p0.Bookmark.BookmarkEnd.ParentNode is Paragraph)
			{
				Paragraph paragraph = (Paragraph)p0.ParentNode;
				Paragraph paragraph2 = (Paragraph)p0.Bookmark.BookmarkEnd.ParentNode;
				if (paragraph.IsInCell && paragraph2.IsInCell && paragraph2.p00063c != paragraph.p00063c)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x040024B1 RID: 9393
		private readonly c000539 f0000c2;
	}
}
