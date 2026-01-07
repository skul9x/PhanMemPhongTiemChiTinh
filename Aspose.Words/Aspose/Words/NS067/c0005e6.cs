using System;

namespace Aspose.Words.NS067
{
	// Token: 0x02000564 RID: 1380
	internal class c0005e6 : c0005d6
	{
		// Token: 0x06003549 RID: 13641 RVA: 0x00124444 File Offset: 0x00122644
		internal c0005e6(Node node) : base(9217)
		{
			this.f0004d5 = (Footnote)node;
		}

		// Token: 0x17000C09 RID: 3081
		// (get) Token: 0x0600354A RID: 13642 RVA: 0x00124464 File Offset: 0x00122664
		internal override string p00007c
		{
			get
			{
				return " ";
			}
		}

		// Token: 0x17000C0A RID: 3082
		// (get) Token: 0x0600354B RID: 13643 RVA: 0x0012446C File Offset: 0x0012266C
		internal override StoryType p000403
		{
			get
			{
				return this.f0004d5.StoryType;
			}
		}

		// Token: 0x17000C0B RID: 3083
		// (get) Token: 0x0600354C RID: 13644 RVA: 0x0012447C File Offset: 0x0012267C
		internal override enum00058c p00065a
		{
			get
			{
				return enum00058c.f001208;
			}
		}

		// Token: 0x17000C0C RID: 3084
		// (get) Token: 0x0600354D RID: 13645 RVA: 0x00124480 File Offset: 0x00122680
		internal override enum00058b p000409
		{
			get
			{
				return enum00058b.f001a6f;
			}
		}

		// Token: 0x17000C0D RID: 3085
		// (get) Token: 0x0600354E RID: 13646 RVA: 0x00124488 File Offset: 0x00122688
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

		// Token: 0x0600354F RID: 13647 RVA: 0x001244A4 File Offset: 0x001226A4
		internal override c00057a m0013c4()
		{
			return base.m0013c5(new c0005e6(this.f0004d5)
			{
				f001a71 = this.f001a71
			});
		}

		// Token: 0x04002716 RID: 10006
		internal readonly Footnote f0004d5;

		// Token: 0x04002717 RID: 10007
		private c00058d f001a71;
	}
}
