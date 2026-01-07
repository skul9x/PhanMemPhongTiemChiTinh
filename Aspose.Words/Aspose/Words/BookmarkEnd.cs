using System;
using Aspose.Words.NS013;

namespace Aspose.Words
{
	// Token: 0x0200000E RID: 14
	public class BookmarkEnd : Node
	{
		// Token: 0x06000029 RID: 41 RVA: 0x00002558 File Offset: 0x00000758
		public BookmarkEnd(DocumentBase doc, string name) : base(doc)
		{
			c0001c3.m000650(name, "name");
			this.f00055e = name;
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00002580 File Offset: 0x00000780
		internal BookmarkEnd(DocumentBase doc) : base(doc)
		{
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600002B RID: 43 RVA: 0x00002594 File Offset: 0x00000794
		public override NodeType NodeType
		{
			get
			{
				return NodeType.BookmarkEnd;
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600002C RID: 44 RVA: 0x00002598 File Offset: 0x00000798
		public string Name
		{
			get
			{
				return this.f00055e;
			}
		}

		// Token: 0x0600002D RID: 45 RVA: 0x000025A0 File Offset: 0x000007A0
		internal void m000c0d(string p0)
		{
			c0001c3.m000650(p0, "name");
			this.f00055e = p0;
		}

		// Token: 0x0600002E RID: 46 RVA: 0x000025B4 File Offset: 0x000007B4
		public override bool Accept(DocumentVisitor visitor)
		{
			return Node.m000c34(visitor.VisitBookmarkEnd(this));
		}

		// Token: 0x04000009 RID: 9
		private string f00055e = "";
	}
}
