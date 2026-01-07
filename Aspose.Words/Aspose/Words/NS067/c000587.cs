using System;

namespace Aspose.Words.NS067
{
	// Token: 0x0200050E RID: 1294
	internal abstract class c000587 : c000583
	{
		// Token: 0x17000A2B RID: 2603
		// (get) Token: 0x06003047 RID: 12359 RVA: 0x001122B8 File Offset: 0x001104B8
		internal StoryType p000403
		{
			get
			{
				return this.p000212.p000403;
			}
		}

		// Token: 0x17000A2C RID: 2604
		// (get) Token: 0x06003048 RID: 12360 RVA: 0x001122C8 File Offset: 0x001104C8
		internal override enum000582 p0003fa
		{
			get
			{
				return enum000582.f000f2b;
			}
		}

		// Token: 0x06003049 RID: 12361 RVA: 0x001122CC File Offset: 0x001104CC
		internal override c000584 m000f32(c00057e p0)
		{
			return this.p000212.m000f32(p0);
		}

		// Token: 0x17000A2D RID: 2605
		// (get) Token: 0x0600304A RID: 12362 RVA: 0x001122DC File Offset: 0x001104DC
		// (set) Token: 0x0600304B RID: 12363 RVA: 0x001122E4 File Offset: 0x001104E4
		internal override c00057e p0003fb
		{
			get
			{
				return this.f001a48;
			}
			set
			{
				this.f001a48 = (c000584)value;
			}
		}

		// Token: 0x17000A2E RID: 2606
		// (get) Token: 0x0600304C RID: 12364 RVA: 0x001122F4 File Offset: 0x001104F4
		// (set) Token: 0x0600304D RID: 12365 RVA: 0x001122FC File Offset: 0x001104FC
		internal override c00057e p0003fc
		{
			get
			{
				return this.f001a49;
			}
			set
			{
				this.f001a49 = (c000584)value;
			}
		}

		// Token: 0x17000A2F RID: 2607
		// (get) Token: 0x0600304E RID: 12366 RVA: 0x0011230C File Offset: 0x0011050C
		// (set) Token: 0x0600304F RID: 12367 RVA: 0x0011231C File Offset: 0x0011051C
		internal c000588 p000212
		{
			get
			{
				return (c000588)this.f000a35;
			}
			set
			{
				this.f000a35 = value;
			}
		}

		// Token: 0x06003050 RID: 12368 RVA: 0x00112328 File Offset: 0x00110528
		internal override bool m000f46()
		{
			if (!base.p0003fd)
			{
				return false;
			}
			this.p000404++;
			return true;
		}

		// Token: 0x17000A30 RID: 2608
		// (get) Token: 0x06003051 RID: 12369 RVA: 0x00112344 File Offset: 0x00110544
		// (set) Token: 0x06003052 RID: 12370 RVA: 0x0011234C File Offset: 0x0011054C
		internal int p000404
		{
			get
			{
				return this.f001a4a;
			}
			set
			{
				this.f001a4a = value;
			}
		}

		// Token: 0x06003053 RID: 12371 RVA: 0x00112358 File Offset: 0x00110558
		internal static c000587 m000f55(StoryType p0)
		{
			switch (p0)
			{
			case StoryType.MainText:
				return new c000585();
			case StoryType.Footnotes:
			case StoryType.Endnotes:
				return new c0005bf();
			case StoryType.Comments:
				return new c0005c0();
			case StoryType.Textbox:
				return new c0005b3();
			case StoryType.EvenPagesHeader:
			case StoryType.PrimaryHeader:
			case StoryType.EvenPagesFooter:
			case StoryType.PrimaryFooter:
			case StoryType.FirstPageHeader:
			case StoryType.FirstPageFooter:
				return new c0005bd();
			default:
				throw new ArgumentOutOfRangeException("storyType");
			}
		}

		// Token: 0x0400259E RID: 9630
		private c000584 f001a48;

		// Token: 0x0400259F RID: 9631
		private c000584 f001a49;

		// Token: 0x040025A0 RID: 9632
		private int f001a4a;
	}
}
