using System;

namespace Aspose.Words.NS012
{
	// Token: 0x0200014D RID: 333
	internal class c000137 : DocumentVisitor
	{
		// Token: 0x06000C2D RID: 3117 RVA: 0x000335D4 File Offset: 0x000317D4
		private c000137(string bookmarkName, bool isLookingForStart)
		{
			this.f001751 = bookmarkName;
			this.f001e55 = isLookingForStart;
		}

		// Token: 0x06000C2E RID: 3118 RVA: 0x000335EC File Offset: 0x000317EC
		internal static BookmarkStart m0012b7(Node p0, string p1)
		{
			c000137 c = new c000137(p1, true);
			p0.Accept(c);
			return c.f0013ac;
		}

		// Token: 0x06000C2F RID: 3119 RVA: 0x00033610 File Offset: 0x00031810
		internal static BookmarkEnd m0012b8(Node p0, string p1)
		{
			if (p0 == null)
			{
				throw new ArgumentNullException("node");
			}
			c000137 c = new c000137(p1, false);
			p0.Accept(c);
			return c.f0013ad;
		}

		// Token: 0x06000C30 RID: 3120 RVA: 0x00033644 File Offset: 0x00031844
		internal static BookmarkStart m0012b9(Node p0, string p1)
		{
			BookmarkStart bookmarkStart = c000137.m0012b7(p0, p1);
			if (bookmarkStart == null)
			{
				throw new InvalidOperationException(string.Format(string.Intern("Cannot find bookmark '{0}' in the document."), p1));
			}
			return bookmarkStart;
		}

		// Token: 0x06000C31 RID: 3121 RVA: 0x00033678 File Offset: 0x00031878
		internal static BookmarkEnd m0012ba(Node p0, string p1)
		{
			BookmarkEnd bookmarkEnd = c000137.m0012b8(p0, p1);
			if (bookmarkEnd == null)
			{
				throw new InvalidOperationException(string.Format(string.Intern("Cannot find bookmark '{0}' in the document."), p1));
			}
			return bookmarkEnd;
		}

		// Token: 0x06000C32 RID: 3122 RVA: 0x000336AC File Offset: 0x000318AC
		public override VisitorAction VisitBookmarkStart(BookmarkStart node)
		{
			if (this.f001e55 && string.Compare(this.f001751, node.Name, true) == 0)
			{
				this.f0013ac = node;
				return VisitorAction.Stop;
			}
			return VisitorAction.Continue;
		}

		// Token: 0x06000C33 RID: 3123 RVA: 0x000336D4 File Offset: 0x000318D4
		public override VisitorAction VisitBookmarkEnd(BookmarkEnd node)
		{
			if (!this.f001e55 && string.Compare(this.f001751, node.Name, true) == 0)
			{
				this.f0013ad = node;
				return VisitorAction.Stop;
			}
			return VisitorAction.Continue;
		}

		// Token: 0x04000A50 RID: 2640
		private string f001751;

		// Token: 0x04000A51 RID: 2641
		private bool f001e55;

		// Token: 0x04000A52 RID: 2642
		private BookmarkStart f0013ac;

		// Token: 0x04000A53 RID: 2643
		private BookmarkEnd f0013ad;
	}
}
