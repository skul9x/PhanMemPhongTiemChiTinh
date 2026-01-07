using System;
using System.Collections;
using Aspose.Words.NS012;
using Aspose.Words.NS013;

namespace Aspose.Words
{
	// Token: 0x0200000C RID: 12
	public class BookmarkCollection : IEnumerable
	{
		// Token: 0x0600001B RID: 27 RVA: 0x0000237C File Offset: 0x0000057C
		internal BookmarkCollection(Node parent)
		{
			if (parent.IsComposite)
			{
				this.f001536 = ((CompositeNode)parent).GetChildNodes(NodeType.BookmarkStart, true);
				return;
			}
			this.f001536 = c0001b5.f001e61;
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600001C RID: 28 RVA: 0x000023AC File Offset: 0x000005AC
		public int Count
		{
			get
			{
				return this.f001536.Count;
			}
		}

		// Token: 0x1700000A RID: 10
		public Bookmark this[int index]
		{
			get
			{
				return ((BookmarkStart)this.f001536[index]).Bookmark;
			}
		}

		// Token: 0x1700000B RID: 11
		public Bookmark this[string bookmarkName]
		{
			get
			{
				c0001c3.m000650(bookmarkName, "bookmarkName");
				for (int i = 0; i < this.Count; i++)
				{
					BookmarkStart bookmarkStart = (BookmarkStart)this.f001536[i];
					if (string.Compare(bookmarkName, bookmarkStart.Name, true) == 0)
					{
						return bookmarkStart.Bookmark;
					}
				}
				return null;
			}
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00002428 File Offset: 0x00000628
		internal int m000bc6(string p0)
		{
			for (int i = 0; i < this.Count; i++)
			{
				BookmarkStart bookmarkStart = (BookmarkStart)this.f001536[i];
				if (string.Compare(p0, bookmarkStart.Name, true) == 0)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06000020 RID: 32 RVA: 0x0000246C File Offset: 0x0000066C
		public void Remove(Bookmark bookmark)
		{
			if (bookmark == null)
			{
				throw new ArgumentNullException("bookmark");
			}
			bookmark.Remove();
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00002484 File Offset: 0x00000684
		public void Remove(string bookmarkName)
		{
			c0001c3.m000650(bookmarkName, "bookmarkName");
			this.Remove(this[bookmarkName]);
		}

		// Token: 0x06000022 RID: 34 RVA: 0x000024A0 File Offset: 0x000006A0
		public void RemoveAt(int index)
		{
			this.Remove(this[index]);
		}

		// Token: 0x06000023 RID: 35 RVA: 0x000024B0 File Offset: 0x000006B0
		public void Clear()
		{
			for (int i = this.Count; i > 0; i--)
			{
				this.RemoveAt(0);
			}
		}

		// Token: 0x06000024 RID: 36 RVA: 0x000024D8 File Offset: 0x000006D8
		public IEnumerator GetEnumerator()
		{
			return new BookmarkCollection.c0003f1(this.f001536);
		}

		// Token: 0x04000005 RID: 5
		private INodeCollection f001536;

		// Token: 0x0200000D RID: 13
		private class c0003f1 : IEnumerator
		{
			// Token: 0x06000025 RID: 37 RVA: 0x000024E8 File Offset: 0x000006E8
			internal c0003f1(INodeCollection bookmarkStarts)
			{
				this.f001536 = bookmarkStarts;
				this.Reset();
			}

			// Token: 0x1700000C RID: 12
			// (get) Token: 0x06000026 RID: 38 RVA: 0x00002500 File Offset: 0x00000700
			public object Current
			{
				get
				{
					return this.f001537.Bookmark;
				}
			}

			// Token: 0x06000027 RID: 39 RVA: 0x00002510 File Offset: 0x00000710
			public bool MoveNext()
			{
				this.f000f49++;
				this.f001537 = (BookmarkStart)this.f001536[this.f000f49];
				return this.f001537 != null;
			}

			// Token: 0x06000028 RID: 40 RVA: 0x00002548 File Offset: 0x00000748
			public void Reset()
			{
				this.f000f49 = -1;
				this.f001537 = null;
			}

			// Token: 0x04000006 RID: 6
			private INodeCollection f001536;

			// Token: 0x04000007 RID: 7
			private int f000f49;

			// Token: 0x04000008 RID: 8
			private BookmarkStart f001537;
		}
	}
}
