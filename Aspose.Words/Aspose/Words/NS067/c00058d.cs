using System;
using System.Reflection;

namespace Aspose.Words.NS067
{
	// Token: 0x02000512 RID: 1298
	[DefaultMember("Item")]
	internal class c00058d
	{
		// Token: 0x06003087 RID: 12423 RVA: 0x00112BFC File Offset: 0x00110DFC
		internal c00058d(c00057a master)
		{
			this.f001a70 = master;
		}

		// Token: 0x06003088 RID: 12424 RVA: 0x00112C0C File Offset: 0x00110E0C
		internal bool m000f57(StoryType p0)
		{
			return this.f001a71 != null && null != this.f001a71[c00058d.m000f5b(p0)];
		}

		// Token: 0x17000A50 RID: 2640
		// (get) Token: 0x06003089 RID: 12425 RVA: 0x00112C2C File Offset: 0x00110E2C
		// (set) Token: 0x0600308A RID: 12426 RVA: 0x00112C90 File Offset: 0x00110E90
		internal c000588 p000013
		{
			get
			{
				if (StoryType.MainText == p0)
				{
					return this.f001a70.p0003f9.p000434;
				}
				c00058d c00058d = this.m000f58(p0);
				if (this != c00058d)
				{
					return c00058d.get_p000013(p0);
				}
				int num = c00058d.m000f5b(p0);
				this.m000f5a();
				c000588 c = this.f001a71[num];
				if (c == null)
				{
					c = (this.f001a71[num] = this.m000f59(p0));
				}
				return c;
			}
			set
			{
				c00058d c00058d = this.m000f58(p0);
				if (this != c00058d)
				{
					c00058d.set_p000013(p0, value);
					return;
				}
				int num = c00058d.m000f5b(p0);
				this.m000f5a();
				this.f001a71[num] = value;
				if (value == null)
				{
					foreach (c000588 c in this.f001a71)
					{
						if (c != null)
						{
							return;
						}
					}
					this.f001a71 = null;
				}
			}
		}

		// Token: 0x17000A51 RID: 2641
		// (get) Token: 0x0600308B RID: 12427 RVA: 0x00112CF4 File Offset: 0x00110EF4
		internal StoryType p000013
		{
			get
			{
				if (p0 != null && this.f001a71 != null)
				{
					for (int i = 0; i < this.f001a71.Length; i++)
					{
						if (p0 == this.f001a71[i])
						{
							return i + StoryType.EvenPagesHeader;
						}
					}
				}
				throw new InvalidOperationException(string.Intern("This layout is not stored in the collection"));
			}
		}

		// Token: 0x0600308C RID: 12428 RVA: 0x00112D40 File Offset: 0x00110F40
		private c00058d m000f58(StoryType p0)
		{
			switch (p0)
			{
			case StoryType.MainText:
				return null;
			case StoryType.Footnotes:
			case StoryType.Endnotes:
			case StoryType.Comments:
				return this;
			case StoryType.Textbox:
			{
				c0005ac c0005ac = (c0005ac)this.f001a70;
				if (c0005ac.p000693 != null)
				{
					return c0005ac.p000693.p00065f;
				}
				return this;
			}
			case StoryType.EvenPagesHeader:
			case StoryType.PrimaryHeader:
			case StoryType.EvenPagesFooter:
			case StoryType.PrimaryFooter:
			case StoryType.FirstPageHeader:
			case StoryType.FirstPageFooter:
				return this;
			default:
				throw new ArgumentOutOfRangeException("storyType");
			}
		}

		// Token: 0x0600308D RID: 12429 RVA: 0x00112DB8 File Offset: 0x00110FB8
		private c000588 m000f59(StoryType p0)
		{
			switch (p0)
			{
			case StoryType.Footnotes:
			case StoryType.Endnotes:
				return new c0005ae(this.f001a70);
			case StoryType.Comments:
				return new c0005b0(this.f001a70);
			case StoryType.Textbox:
				return new c0005b2(this.f001a70);
			case StoryType.EvenPagesHeader:
			case StoryType.PrimaryHeader:
			case StoryType.EvenPagesFooter:
			case StoryType.PrimaryFooter:
			case StoryType.FirstPageHeader:
			case StoryType.FirstPageFooter:
				return new c0005ad(this.f001a70, p0);
			default:
				return null;
			}
		}

		// Token: 0x0600308E RID: 12430 RVA: 0x00112E2C File Offset: 0x0011102C
		private void m000f5a()
		{
			if (this.f001a71 == null)
			{
				this.f001a71 = new c000588[c00058d.m000f5c(this.f001a70)];
			}
		}

		// Token: 0x0600308F RID: 12431 RVA: 0x00112E4C File Offset: 0x0011104C
		private static int m000f5b(StoryType p0)
		{
			switch (p0)
			{
			case StoryType.Footnotes:
			case StoryType.Endnotes:
			case StoryType.Comments:
			case StoryType.Textbox:
				return 0;
			case StoryType.EvenPagesHeader:
				return 0;
			case StoryType.PrimaryHeader:
				return 1;
			case StoryType.EvenPagesFooter:
				return 2;
			case StoryType.PrimaryFooter:
				return 3;
			case StoryType.FirstPageHeader:
				return 4;
			case StoryType.FirstPageFooter:
				return 5;
			default:
				throw new ArgumentOutOfRangeException("storyType");
			}
		}

		// Token: 0x06003090 RID: 12432 RVA: 0x00112EA8 File Offset: 0x001110A8
		private static int m000f5c(c00057a p0)
		{
			if (p0.p000238.p0001f7)
			{
				return 6;
			}
			if (p0.p000403 != StoryType.MainText)
			{
				return 1;
			}
			throw new ArgumentOutOfRangeException("master");
		}

		// Token: 0x06003091 RID: 12433 RVA: 0x00112EDC File Offset: 0x001110DC
		internal c00058d m000f5d(c0005ac p0)
		{
			c00058d c00058d = new c00058d(p0);
			if (this.m000f57(StoryType.Textbox))
			{
				c0005b2 c0005b = c0005ba.m000fc2(p0, (c0005b2)this.get_p000013(StoryType.Textbox));
				c00058d.f001a71 = (c000588[])this.f001a71.Clone();
				c00058d.f001a71[c00058d.m000f5b(StoryType.Textbox)] = c0005b;
			}
			return c00058d;
		}

		// Token: 0x040025E2 RID: 9698
		internal readonly c00057a f001a70;

		// Token: 0x040025E3 RID: 9699
		private c000588[] f001a71;
	}
}
