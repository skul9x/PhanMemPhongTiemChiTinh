using System;
using Aspose.Words.NS013;

namespace Aspose.Words
{
	// Token: 0x0200000F RID: 15
	public class BookmarkStart : Node
	{
		// Token: 0x0600002F RID: 47 RVA: 0x000025C4 File Offset: 0x000007C4
		public BookmarkStart(DocumentBase doc, string name) : this(doc, name, 0)
		{
		}

		// Token: 0x06000030 RID: 48 RVA: 0x000025D0 File Offset: 0x000007D0
		internal BookmarkStart(DocumentBase doc)
		{
			this.f00055e = "";
			base..ctor(doc);
		}

		// Token: 0x06000031 RID: 49 RVA: 0x000025E4 File Offset: 0x000007E4
		internal BookmarkStart(DocumentBase doc, string name, int flags)
		{
			this.f00055e = "";
			base..ctor(doc);
			c0001c3.m000650(name, "name");
			this.f00055e = name;
			this.f0007d1 = flags;
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000032 RID: 50 RVA: 0x00002614 File Offset: 0x00000814
		public override NodeType NodeType
		{
			get
			{
				return NodeType.BookmarkStart;
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000033 RID: 51 RVA: 0x00002618 File Offset: 0x00000818
		public string Name
		{
			get
			{
				return this.f00055e;
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000034 RID: 52 RVA: 0x00002620 File Offset: 0x00000820
		public Bookmark Bookmark
		{
			get
			{
				return new Bookmark(this);
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000035 RID: 53 RVA: 0x00002628 File Offset: 0x00000828
		internal int p00010c
		{
			get
			{
				return this.f0007d1;
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000036 RID: 54 RVA: 0x00002630 File Offset: 0x00000830
		internal bool p000613
		{
			get
			{
				return (this.f0007d1 & 32768) == 32768;
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000037 RID: 55 RVA: 0x00002648 File Offset: 0x00000848
		// (set) Token: 0x06000038 RID: 56 RVA: 0x00002654 File Offset: 0x00000854
		internal int p000614
		{
			get
			{
				return this.f0007d1 & 127;
			}
			set
			{
				int num = this.f0007d1;
				num &= -128;
				num |= (value & 127);
				num |= 32768;
				this.f0007d1 = num;
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000039 RID: 57 RVA: 0x00002684 File Offset: 0x00000884
		// (set) Token: 0x0600003A RID: 58 RVA: 0x00002694 File Offset: 0x00000894
		internal int p000615
		{
			get
			{
				return (this.f0007d1 & 32512) >> 8;
			}
			set
			{
				int num = this.f0007d1;
				num &= -32513;
				num |= (value & 127) << 8;
				num |= 32768;
				this.f0007d1 = num;
			}
		}

		// Token: 0x0600003B RID: 59 RVA: 0x000026C8 File Offset: 0x000008C8
		public override bool Accept(DocumentVisitor visitor)
		{
			return Node.m000c34(visitor.VisitBookmarkStart(this));
		}

		// Token: 0x0600003C RID: 60 RVA: 0x000026D8 File Offset: 0x000008D8
		public override string GetText()
		{
			return string.Empty;
		}

		// Token: 0x0600003D RID: 61 RVA: 0x000026E0 File Offset: 0x000008E0
		internal void m000c0d(string p0)
		{
			c0001c3.m000650(p0, "name");
			this.f00055e = p0;
		}

		// Token: 0x0400000A RID: 10
		private string f00055e;

		// Token: 0x0400000B RID: 11
		private int f0007d1;
	}
}
