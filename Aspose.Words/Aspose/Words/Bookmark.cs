using System;
using Aspose.Words.NS012;
using Aspose.Words.NS013;

namespace Aspose.Words
{
	// Token: 0x0200000B RID: 11
	public class Bookmark
	{
		// Token: 0x06000010 RID: 16 RVA: 0x0000211C File Offset: 0x0000031C
		internal Bookmark(BookmarkStart bookmarkStart)
		{
			if (bookmarkStart == null)
			{
				throw new ArgumentNullException("bookmarkStart");
			}
			this.f0013ac = bookmarkStart;
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000011 RID: 17 RVA: 0x0000213C File Offset: 0x0000033C
		// (set) Token: 0x06000012 RID: 18 RVA: 0x0000214C File Offset: 0x0000034C
		public string Name
		{
			get
			{
				return this.BookmarkStart.Name;
			}
			set
			{
				c0001c3.m000650(value, "value");
				this.BookmarkEnd.m000c0d(value);
				this.BookmarkStart.m000c0d(value);
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000013 RID: 19 RVA: 0x00002174 File Offset: 0x00000374
		// (set) Token: 0x06000014 RID: 20 RVA: 0x000021A0 File Offset: 0x000003A0
		public string Text
		{
			get
			{
				return CompositeNode.m001368(this.BookmarkStart, this.BookmarkStart.ParentNode, this.BookmarkEnd, this.BookmarkEnd.ParentNode);
			}
			set
			{
				c0001c3.m000650(value, "value");
				this.m000bc3();
				this.m000bc4();
				Node nextSibling = this.BookmarkStart.NextSibling;
				DocumentBuilder documentBuilder = new DocumentBuilder(this.BookmarkStart.m000c30());
				Node node = (nextSibling != null) ? nextSibling : this.BookmarkStart.ParentNode;
				documentBuilder.MoveTo(node);
				documentBuilder.Write(value);
				CompositeNode p = (nextSibling != null) ? nextSibling.ParentNode : this.BookmarkStart.ParentNode;
				CompositeNode.m00136b(nextSibling, p, this.BookmarkEnd, this.BookmarkEnd.ParentNode, true);
			}
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00002234 File Offset: 0x00000434
		private void m000bc3()
		{
			if (this.BookmarkStart == null)
			{
				return;
			}
			Node node = this.BookmarkStart;
			do
			{
				node = node.NextSibling;
			}
			while (node != null && this.m000bc5(node));
			if (this.BookmarkStart.NextSibling != node)
			{
				this.BookmarkStart.ParentNode.InsertBefore(this.BookmarkStart, node);
			}
		}

		// Token: 0x06000016 RID: 22 RVA: 0x0000228C File Offset: 0x0000048C
		private void m000bc4()
		{
			if (this.BookmarkEnd == null)
			{
				return;
			}
			Node node = this.BookmarkEnd;
			do
			{
				node = node.PreviousSibling;
			}
			while (node != null && this.m000bc5(node));
			if (this.BookmarkEnd.PreviousSibling != node)
			{
				this.BookmarkEnd.ParentNode.InsertAfter(this.BookmarkEnd, node);
			}
		}

		// Token: 0x06000017 RID: 23 RVA: 0x000022E4 File Offset: 0x000004E4
		private bool m000bc5(Node p0)
		{
			BookmarkStart bookmarkStart = p0 as BookmarkStart;
			if (bookmarkStart != null && !c0001c3.m000666(this.Name, bookmarkStart.Name))
			{
				return true;
			}
			BookmarkEnd bookmarkEnd = p0 as BookmarkEnd;
			return bookmarkEnd != null && !c0001c3.m000666(this.Name, bookmarkEnd.Name);
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000018 RID: 24 RVA: 0x00002330 File Offset: 0x00000530
		public BookmarkStart BookmarkStart
		{
			get
			{
				return this.f0013ac;
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000019 RID: 25 RVA: 0x00002338 File Offset: 0x00000538
		public BookmarkEnd BookmarkEnd
		{
			get
			{
				if (this.f0013ad == null)
				{
					this.f0013ad = c000137.m0012ba(this.f0013ac.Document, this.Name);
				}
				return this.f0013ad;
			}
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00002364 File Offset: 0x00000564
		public void Remove()
		{
			this.BookmarkEnd.Remove();
			this.BookmarkStart.Remove();
		}

		// Token: 0x04000003 RID: 3
		private readonly BookmarkStart f0013ac;

		// Token: 0x04000004 RID: 4
		private BookmarkEnd f0013ad;
	}
}
