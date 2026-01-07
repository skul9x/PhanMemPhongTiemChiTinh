using System;
using Aspose.Words.Drawing;
using Aspose.Words.NS012;
using Aspose.Words.NS055;

namespace Aspose.Words.NS056
{
	// Token: 0x02000475 RID: 1141
	internal class c0004ec
	{
		// Token: 0x060028F5 RID: 10485 RVA: 0x000E41EC File Offset: 0x000E23EC
		internal c0004ec(c0004f0 context)
		{
			this.f000129 = context;
			this.f001781 = new c0004e8(context);
		}

		// Token: 0x060028F6 RID: 10486 RVA: 0x000E4208 File Offset: 0x000E2408
		internal void m000a6e(ShapeBase p0)
		{
			if (p0.IsInline)
			{
				this.m000cf5(p0);
				return;
			}
			this.m000cf7(p0);
		}

		// Token: 0x060028F7 RID: 10487 RVA: 0x000E4224 File Offset: 0x000E2424
		internal void m000cf4(ShapeBase p0)
		{
			if (p0.IsInline)
			{
				this.m000cf6(p0);
				return;
			}
			this.m000cf8(p0);
		}

		// Token: 0x060028F8 RID: 10488 RVA: 0x000E4240 File Offset: 0x000E2440
		internal void m000cda(ShapeBase p0)
		{
			this.m0000e2(p0, true);
			this.m0000ec(p0);
		}

		// Token: 0x060028F9 RID: 10489 RVA: 0x000E4254 File Offset: 0x000E2454
		private void m000cf5(ShapeBase p0)
		{
			ShapeType shapeType = p0.ShapeType;
			if (shapeType != ShapeType.OleObject)
			{
				if (shapeType == ShapeType.Image)
				{
					this.m0001c7((Shape)p0);
					return;
				}
				if (shapeType != ShapeType.OleControl)
				{
					if (p0.p00061f)
					{
						this.m000cfd(p0);
						return;
					}
					this.m000cdd((Shape)p0);
					return;
				}
			}
			this.m000cfb((Shape)p0);
		}

		// Token: 0x060028FA RID: 10490 RVA: 0x000E42B4 File Offset: 0x000E24B4
		private void m000cf6(ShapeBase p0)
		{
			ShapeType shapeType = p0.ShapeType;
			if (shapeType != ShapeType.OleObject && shapeType != ShapeType.Image && shapeType != ShapeType.OleControl && p0.p00061f)
			{
				this.m000cfe(p0);
			}
		}

		// Token: 0x060028FB RID: 10491 RVA: 0x000E42EC File Offset: 0x000E24EC
		private void m000cf7(ShapeBase p0)
		{
			if (p0.p0001bb)
			{
				this.m000cfc((Shape)p0);
				return;
			}
			this.m000cff(p0);
			this.m0000e2(p0, false);
		}

		// Token: 0x060028FC RID: 10492 RVA: 0x000E4314 File Offset: 0x000E2514
		private void m000cf8(ShapeBase p0)
		{
			if (p0.p0001bb)
			{
				return;
			}
			this.m0000ec(p0);
			this.m000d00(p0);
		}

		// Token: 0x060028FD RID: 10493 RVA: 0x000E4330 File Offset: 0x000E2530
		private void m0001c7(Shape p0)
		{
			if (p0.p00062d)
			{
				c0004d5 c0004d = new c0004d5(p0.p00062e, p0.p00062f, p0.ScreenTip, p0.Target);
				this.f000129.p000391.m000cf0(c0004d.ToString(), p0.m000875(false), false);
				this.f000129.p000391.m000cf1();
			}
			if (p0.ImageData.IsLink)
			{
				this.m0001c8(p0);
			}
			else
			{
				this.m000cf9(p0);
			}
			if (p0.p00062d)
			{
				this.f000129.p000391.m000cf2(true);
			}
		}

		// Token: 0x060028FE RID: 10494 RVA: 0x000E43C8 File Offset: 0x000E25C8
		private void m0001c8(Shape p0)
		{
			string text = string.Format(" INCLUDEPICTURE {0} \\* MERGEFORMAT ", c00007f.m00013b(p0.ImageData.SourceFullName));
			if (p0.ImageData.IsLinkOnly)
			{
				text += "\\d ";
			}
			this.f000129.p000391.m000cf0(text, p0.m000875(false), false);
			this.f000129.p000391.m000cf1();
			this.m000cff(p0);
			this.m000cfa(p0);
			this.m000d00(p0);
			this.f000129.p000391.m000cf2(true);
		}

		// Token: 0x060028FF RID: 10495 RVA: 0x000E4458 File Offset: 0x000E2658
		private void m000cf9(Shape p0)
		{
			this.m000cff(p0);
			this.m000cfa(p0);
			this.m000d00(p0);
		}

		// Token: 0x06002900 RID: 10496 RVA: 0x000E4470 File Offset: 0x000E2670
		internal void m000cfa(Shape p0)
		{
			if (p0.ImageData.IsLinkOnly)
			{
				return;
			}
			c0004e4 c0004e = new c0004e4(this.f000129, p0);
			switch (p0.ImageData.ImageType)
			{
			case ImageType.Pict:
			case ImageType.Jpeg:
			case ImageType.Png:
			{
				c0004e6 p = this.f000129.p000277;
				p.m000cc7("\\*\\shppict");
				c0004e.m000006(true);
				p.m000cc8();
				p.m000cc7("\\nonshppict");
				c0004e.m000006(false);
				p.m000cc8();
				return;
			}
			}
			c0004e.m000006(true);
		}

		// Token: 0x06002901 RID: 10497 RVA: 0x000E450C File Offset: 0x000E270C
		private void m000cfb(Shape p0)
		{
			c0004e5.m000cb6(this.f000129, p0);
		}

		// Token: 0x06002902 RID: 10498 RVA: 0x000E451C File Offset: 0x000E271C
		private void m000cfc(Shape p0)
		{
			this.m000cff(p0);
			this.m0000e2(p0, false);
			c0004e5.m000cb6(this.f000129, p0);
			this.m0000ec(p0);
			this.m000d00(p0);
		}

		// Token: 0x06002903 RID: 10499 RVA: 0x000E4548 File Offset: 0x000E2748
		private void m000cfd(ShapeBase p0)
		{
			this.f000129.p000391.m000cf0(" SHAPE  \\* MERGEFORMAT ", p0.m000875(false), true);
			this.f000129.p000391.m000cf1();
			this.m000cff(p0);
			this.m0000e2(p0, false);
		}

		// Token: 0x06002904 RID: 10500 RVA: 0x000E4588 File Offset: 0x000E2788
		private void m000cfe(ShapeBase p0)
		{
			this.m000d00(p0);
			this.m0000ec(p0);
			this.m000cff(p0);
			c0004e4 c0004e = c0004e4.m000cae(this.f000129, p0);
			c0004e.m000006(true);
			this.m000d00(p0);
			this.f000129.p000391.m000cf2(true);
		}

		// Token: 0x06002905 RID: 10501 RVA: 0x000E45D8 File Offset: 0x000E27D8
		private void m000cdd(Shape p0)
		{
			c0004e4 c0004e = new c0004e4(this.f000129, p0);
			c0004e.m000006(true);
		}

		// Token: 0x06002906 RID: 10502 RVA: 0x000E45FC File Offset: 0x000E27FC
		private void m0000e2(ShapeBase p0, bool p1)
		{
			c0004e6 p2 = this.f000129.p000277;
			p2.m000cc7(p0.IsGroup ? "\\shpgrp" : "\\shp");
			p2.m000cc7("\\*\\shpinst");
			if (p1)
			{
				this.f001781.m000cda(p0);
			}
			else
			{
				this.f001781.m000006(p0, this.f000129.p00012b);
			}
			if (c0004ec.m000d01(p0))
			{
				p2.m000cc7("\\shptxt");
			}
		}

		// Token: 0x06002907 RID: 10503 RVA: 0x000E4678 File Offset: 0x000E2878
		private void m0000ec(ShapeBase p0)
		{
			c0004e6 p = this.f000129.p000277;
			if (c0004ec.m000d01(p0))
			{
				p.m000cc8();
			}
			p.m000cc8();
			p.m000cc8();
		}

		// Token: 0x06002908 RID: 10504 RVA: 0x000E46AC File Offset: 0x000E28AC
		private void m000cff(ShapeBase p0)
		{
			if (p0.IsTopLevel)
			{
				this.f000129.p000277.m000cc1();
				this.f000129.p000390.m000006(p0.m000875(false), true, false);
			}
		}

		// Token: 0x06002909 RID: 10505 RVA: 0x000E46E0 File Offset: 0x000E28E0
		private void m000d00(ShapeBase p0)
		{
			if (p0.IsTopLevel)
			{
				this.f000129.p000277.m000cc2();
			}
		}

		// Token: 0x0600290A RID: 10506 RVA: 0x000E46FC File Offset: 0x000E28FC
		private static bool m000d01(ShapeBase p0)
		{
			return !p0.IsGroup && (p0.HasChildNodes || p0.p0001bb);
		}

		// Token: 0x04002134 RID: 8500
		private readonly c0004f0 f000129;

		// Token: 0x04002135 RID: 8501
		private readonly c0004e8 f001781;
	}
}
