using System;
using System.Drawing;
using Aspose.Words.Drawing;
using Aspose.Words.NS011;
using Aspose.Words.NS013;
using Aspose.Words.NS014;
using Aspose.Words.NS048;

namespace Aspose.Words.NS046
{
	// Token: 0x020003C6 RID: 966
	internal class c00036d : c00037c
	{
		// Token: 0x0600226F RID: 8815 RVA: 0x000B6330 File Offset: 0x000B4530
		internal c00036d(c000395 context, ShapeBase shape) : this(context, shape, true)
		{
		}

		// Token: 0x06002270 RID: 8816 RVA: 0x000B633C File Offset: 0x000B453C
		internal c00036d(c000395 context, ShapeBase shape, bool shouldEndShape) : base(context)
		{
			this.f00012c = shape;
			this.f001eb1 = shouldEndShape;
		}

		// Token: 0x06002271 RID: 8817 RVA: 0x000B6354 File Offset: 0x000B4554
		internal override void m000a49(c000389 p0)
		{
			enum00039f p00000a = base.p000276.p00000a;
			if (p00000a == enum00039f.f00142d)
			{
				base.p000277.m0005cc();
				this.f001ebe = true;
				return;
			}
			base.m000a49(p0);
		}

		// Token: 0x06002272 RID: 8818 RVA: 0x000B638C File Offset: 0x000B458C
		internal override void m000a4a()
		{
			enum00039f p00000a = base.p000276.p00000a;
			switch (p00000a)
			{
			case enum00039f.f00006d:
			case enum00039f.f00118e:
				break;
			default:
				if (p00000a == enum00039f.f00142d)
				{
					base.p000277.m0005cd();
					this.f001ebe = false;
					return;
				}
				if (p00000a != enum00039f.f00142f)
				{
					base.m000a4a();
					return;
				}
				break;
			}
			this.m001321();
			if ((!this.f00012c.p0001bb || base.p000276.p00000a != enum00039f.f00142f) && this.f001eb1 && this.f00012c != base.p00001f.p00001e && !this.f00012c.p000621)
			{
				base.p000277.m000ab1(this.f00012c);
				return;
			}
		}

		// Token: 0x06002273 RID: 8819 RVA: 0x000B6438 File Offset: 0x000B4638
		private void m001321()
		{
			if (this.f001ebc == null)
			{
				return;
			}
			this.f001ebc.m000a51();
			if (this.f00012c.IsGroup)
			{
				this.f00012c.CoordOrigin = new Point(this.f001ebc.p000171, this.f001ebc.p000172);
				this.f00012c.m001382(new Size(this.f001ebc.p0000e9, this.f001ebc.p0000b3));
			}
			if (!this.f00012c.IsTopLevel)
			{
				this.f00012c.Left = (double)this.f001ebc.p000171;
				this.f00012c.Top = (double)this.f001ebc.p000172;
				this.f00012c.m001379((double)this.f001ebc.p0000e9);
				this.f00012c.m00137b((double)this.f001ebc.p0000b3);
			}
			if (c0001c3.m00064e(this.f001ebc.p00003e))
			{
				if (this.f001ebc.p000279)
				{
					this.p00027b.SetAttr(4104, this.f001ebc.p00003e);
				}
				else
				{
					this.p00027b.SetAttr(4103, this.f001ebc.p00003e);
				}
			}
			c00026b.m0007eb(this.f00012c.p00027b);
			this.f00012c.p000620 = (this.f001ebd && this.f001ebc.p00027a);
		}

		// Token: 0x06002274 RID: 8820 RVA: 0x000B65A4 File Offset: 0x000B47A4
		internal override void m000a4d(c000389 p0)
		{
			if (this.f001ebe && !this.f00012c.p0001bb)
			{
				base.m000a4d(p0);
				return;
			}
			string key;
			switch (key = p0.m000a76())
			{
			case "\\shplid":
				this.f00012c.m0006c5(p0.m000a81());
				return;
			case "\\shpleft":
				this.f00012c.Left = c00026e.m000806(p0.m000a81());
				return;
			case "\\shpright":
				this.f00012c.m001379(c00026e.m000806(p0.m000a81()) - this.f00012c.Left);
				return;
			case "\\shptop":
				this.f00012c.Top = c00026e.m000806(p0.m000a81());
				return;
			case "\\shpbottom":
				this.f00012c.m00137b(c00026e.m000806(p0.m000a81()) - this.f00012c.Top);
				return;
			case "\\shpbxignore":
				this.p00027b.m000071(912);
				return;
			case "\\shpbyignore":
				this.p00027b.m000071(914);
				return;
			case "\\shpz":
				this.f00012c.ZOrder = p0.m000a81();
				return;
			case "\\shpfblwtxt":
				this.f00012c.BehindText = p0.m000a78();
				return;
			case "\\shpwr":
				if (this.f00012c.WrapType != WrapType.Inline)
				{
					this.f00012c.WrapType = (WrapType)p0.m000a81();
					return;
				}
				return;
			case "\\shpwrk":
				this.f00012c.WrapSide = (WrapSide)p0.m000a81();
				return;
			case "\\shplockanchor":
				this.f00012c.AnchorLocked = true;
				return;
			case "\\defshp":
				this.f001ebd = true;
				return;
			}
			this.m001322(p0);
		}

		// Token: 0x06002275 RID: 8821 RVA: 0x000B6804 File Offset: 0x000B4A04
		private void m001322(c000389 p0)
		{
			object obj = c0003a9.m000add(p0.m000a76());
			if (obj != null)
			{
				this.f00012c.RelativeHorizontalPosition = (RelativeHorizontalPosition)obj;
				return;
			}
			obj = c0003a9.m000adf(p0.m000a76());
			if (obj != null)
			{
				this.f00012c.RelativeVerticalPosition = (RelativeVerticalPosition)obj;
			}
		}

		// Token: 0x06002276 RID: 8822 RVA: 0x000B6854 File Offset: 0x000B4A54
		internal override c00036c m000a4f(c00039e p0)
		{
			enum00039f p00000a = p0.p00000a;
			switch (p00000a)
			{
			case enum00039f.f001425:
				break;
			case enum00039f.f001426:
				if (this.f001ebc == null)
				{
					this.f001ebc = new c00036e(base.p000275, this.f00012c);
				}
				return this.f001ebc;
			default:
				if (p00000a != enum00039f.f00142d)
				{
					if (p00000a != enum00039f.f000e75)
					{
						return base.m000a4f(p0);
					}
					if (this.f00012c.ShapeType != ShapeType.TextBox)
					{
						return new c000373(base.p000275, (Shape)this.f00012c);
					}
					return new c000373(base.p000275);
				}
				break;
			}
			return this;
		}

		// Token: 0x170007A6 RID: 1958
		// (get) Token: 0x06002277 RID: 8823 RVA: 0x000B68EC File Offset: 0x000B4AEC
		private c0001be p00027b
		{
			get
			{
				return this.f00012c.p00027b;
			}
		}

		// Token: 0x04001D90 RID: 7568
		private readonly ShapeBase f00012c;

		// Token: 0x04001D91 RID: 7569
		private readonly bool f001eb1;

		// Token: 0x04001D92 RID: 7570
		private c00036e f001ebc;

		// Token: 0x04001D93 RID: 7571
		private bool f001ebd;

		// Token: 0x04001D94 RID: 7572
		private bool f001ebe;
	}
}
