using System;

namespace Aspose.Words.NS067
{
	// Token: 0x02000563 RID: 1379
	internal class c0005e5 : c0005d6
	{
		// Token: 0x06003544 RID: 13636 RVA: 0x001243D8 File Offset: 0x001225D8
		internal c0005e5(Node node) : base(0)
		{
			this.f00008f = (Comment)node;
		}

		// Token: 0x17000C06 RID: 3078
		// (get) Token: 0x06003545 RID: 13637 RVA: 0x001243F4 File Offset: 0x001225F4
		internal override enum00058c p00065a
		{
			get
			{
				return enum00058c.f001208;
			}
		}

		// Token: 0x17000C07 RID: 3079
		// (get) Token: 0x06003546 RID: 13638 RVA: 0x001243F8 File Offset: 0x001225F8
		internal override StoryType p000403
		{
			get
			{
				return StoryType.Comments;
			}
		}

		// Token: 0x17000C08 RID: 3080
		// (get) Token: 0x06003547 RID: 13639 RVA: 0x001243FC File Offset: 0x001225FC
		internal override c00058d p00065f
		{
			get
			{
				if (this.f001a71 == null)
				{
					this.f001a71 = new c00058d(this);
				}
				return this.f001a71;
			}
		}

		// Token: 0x06003548 RID: 13640 RVA: 0x00124418 File Offset: 0x00122618
		internal override c00057a m0013c4()
		{
			return base.m0013c5(new c0005e5(this.f00008f)
			{
				f001a71 = this.f001a71
			});
		}

		// Token: 0x04002714 RID: 10004
		internal readonly Comment f00008f;

		// Token: 0x04002715 RID: 10005
		private c00058d f001a71;
	}
}
