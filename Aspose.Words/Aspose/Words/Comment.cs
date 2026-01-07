using System;
using Aspose.Words.NS012;
using Aspose.Words.NS013;

namespace Aspose.Words
{
	// Token: 0x0200001C RID: 28
	public class Comment : InlineStory
	{
		// Token: 0x060000C0 RID: 192 RVA: 0x00003B88 File Offset: 0x00001D88
		public Comment(DocumentBase doc) : this(doc, new c0001fe())
		{
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x00003B98 File Offset: 0x00001D98
		public Comment(DocumentBase doc, string author, string initial, DateTime dateTime) : this(doc)
		{
			this.Author = author;
			this.Initial = initial;
			this.DateTime = dateTime;
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x00003BB8 File Offset: 0x00001DB8
		internal Comment(DocumentBase doc, c0001fe runPr) : base(doc, runPr)
		{
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x060000C3 RID: 195 RVA: 0x00003BD8 File Offset: 0x00001DD8
		public override NodeType NodeType
		{
			get
			{
				return NodeType.Comment;
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060000C4 RID: 196 RVA: 0x00003BDC File Offset: 0x00001DDC
		public override StoryType StoryType
		{
			get
			{
				return StoryType.Comments;
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060000C5 RID: 197 RVA: 0x00003BE0 File Offset: 0x00001DE0
		// (set) Token: 0x060000C6 RID: 198 RVA: 0x00003BE8 File Offset: 0x00001DE8
		public string Initial
		{
			get
			{
				return this.f001deb;
			}
			set
			{
				c0001c3.m000650(value, "Initial");
				this.f001deb = value;
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x060000C7 RID: 199 RVA: 0x00003BFC File Offset: 0x00001DFC
		// (set) Token: 0x060000C8 RID: 200 RVA: 0x00003C04 File Offset: 0x00001E04
		public DateTime DateTime
		{
			get
			{
				return this.f001dec;
			}
			set
			{
				this.f001dec = value;
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x060000C9 RID: 201 RVA: 0x00003C10 File Offset: 0x00001E10
		// (set) Token: 0x060000CA RID: 202 RVA: 0x00003C18 File Offset: 0x00001E18
		public string Author
		{
			get
			{
				return this.f0005be;
			}
			set
			{
				c0001c3.m000650(value, "Author");
				this.f0005be = value;
			}
		}

		// Token: 0x060000CB RID: 203 RVA: 0x00003C2C File Offset: 0x00001E2C
		public override bool Accept(DocumentVisitor visitor)
		{
			switch (visitor.VisitCommentStart(this))
			{
			case VisitorAction.SkipThisNode:
				return true;
			case VisitorAction.Stop:
				return false;
			}
			return base.m001371(visitor) && Node.m000c34(visitor.VisitCommentEnd(this));
		}

		// Token: 0x04000078 RID: 120
		private string f001deb = "";

		// Token: 0x04000079 RID: 121
		private string f0005be = "";

		// Token: 0x0400007A RID: 122
		private DateTime f001dec;
	}
}
