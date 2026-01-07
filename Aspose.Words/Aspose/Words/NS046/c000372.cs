using System;
using Aspose.Words.Fonts;
using Aspose.Words.NS012;

namespace Aspose.Words.NS046
{
	// Token: 0x020003CB RID: 971
	internal class c000372 : c00036c
	{
		// Token: 0x060022A2 RID: 8866 RVA: 0x000BAAE4 File Offset: 0x000B8CE4
		internal c000372(c000395 context) : base(context)
		{
		}

		// Token: 0x060022A3 RID: 8867 RVA: 0x000BAAF0 File Offset: 0x000B8CF0
		internal override void m000a49(c000389 p0)
		{
			enum00039f p00000a = base.p000276.p00000a;
			if (p00000a != enum00039f.f0007c4)
			{
				return;
			}
			this.m000a5e(p0);
		}

		// Token: 0x060022A4 RID: 8868 RVA: 0x000BAB18 File Offset: 0x000B8D18
		internal override void m000a4a()
		{
			if (base.p000276.p00000a == enum00039f.f001087)
			{
				c0001fe p = base.p00001f.Styles.p000348;
				p.p0005a6 = base.p000275.m001340(base.p000275.p000017.p000291);
				p.p0005a7 = base.p000275.m001340(base.p000275.p000017.p000292);
				p.p0005a8 = base.p000275.m001340(base.p000275.p000017.p000293);
				p.p0005a9 = base.p000275.m001340(base.p000275.p000017.p000294);
				for (c00039c c00039c = base.p000261; c00039c != null; c00039c = c00039c.p00027c)
				{
					c00039c.m001348();
				}
			}
		}

		// Token: 0x060022A5 RID: 8869 RVA: 0x000BABE4 File Offset: 0x000B8DE4
		internal override void m000a4d(c000389 p0)
		{
			string key;
			switch (key = p0.m000a76())
			{
			case "\\f":
				this.m000a5e(p0);
				return;
			case "\\fcharset":
				this.f00139f.Charset = p0.m000a81();
				return;
			case "\\fnil":
				this.f00139f.Family = FontFamily.Auto;
				return;
			case "\\froman":
				this.f00139f.Family = FontFamily.Roman;
				return;
			case "\\fswiss":
				this.f00139f.Family = FontFamily.Swiss;
				return;
			case "\\fmodern":
				this.f00139f.Family = FontFamily.Modern;
				return;
			case "\\fscript":
				this.f00139f.Family = FontFamily.Script;
				return;
			case "\\fdecor":
				this.f00139f.Family = FontFamily.Decorative;
				return;
			case "\\fprq":
				this.f00139f.Pitch = (FontPitch)p0.m000a81();
				break;

				return;
			}
		}

		// Token: 0x060022A6 RID: 8870 RVA: 0x000BAD3C File Offset: 0x000B8F3C
		private void m000a5e(c000389 p0)
		{
			this.f00139f = new FontInfo();
			this.f0013a0 = p0.m000a81();
		}

		// Token: 0x060022A7 RID: 8871 RVA: 0x000BAD58 File Offset: 0x000B8F58
		internal override void m000a4e(c000389 p0)
		{
			switch (base.p000276.p00000a)
			{
			case enum00039f.f001087:
			case enum00039f.f0007c4:
				this.m000a5f(p0);
				return;
			case enum00039f.f0013ef:
				this.f00139f.AltName = p0.m000a80();
				return;
			case enum00039f.f0013f0:
				this.f00139f.Panose = p0.m000a77();
				return;
			default:
				return;
			}
		}

		// Token: 0x060022A8 RID: 8872 RVA: 0x000BADB8 File Offset: 0x000B8FB8
		internal override c00036c m000a4f(c00039e p0)
		{
			switch (p0.p00000a)
			{
			case enum00039f.f0007c4:
			case enum00039f.f0013ef:
			case enum00039f.f0013f0:
				return this;
			default:
				return null;
			}
		}

		// Token: 0x060022A9 RID: 8873 RVA: 0x000BADE8 File Offset: 0x000B8FE8
		private void m000a5f(c000389 p0)
		{
			if (!p0.p000281)
			{
				this.f00139f.m000c0d(p0.m000a7a());
				base.p00001f.FontInfos.m000063(this.f00139f);
				base.p000275.p000602.m000063(this.f0013a0, this.f00139f);
			}
		}

		// Token: 0x04001DAC RID: 7596
		private FontInfo f00139f;

		// Token: 0x04001DAD RID: 7597
		private int f0013a0;
	}
}
