using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using Aspose.Words.NS012;

namespace Aspose.Words.NS067
{
	// Token: 0x0200051C RID: 1308
	internal class c000597 : c000592
	{
		// Token: 0x06003133 RID: 12595 RVA: 0x00114680 File Offset: 0x00112880
		internal c000597(c000589 context) : base(context)
		{
		}

		// Token: 0x17000A95 RID: 2709
		// (get) Token: 0x06003135 RID: 12597 RVA: 0x001146A4 File Offset: 0x001128A4
		internal bool p00003f
		{
			get
			{
				return this.p000418 == TextureIndex.TextureNone && this.p000116.ToArgb() == Color.Empty.ToArgb();
			}
		}

		// Token: 0x17000A96 RID: 2710
		// (get) Token: 0x06003136 RID: 12598 RVA: 0x001146D8 File Offset: 0x001128D8
		// (set) Token: 0x06003137 RID: 12599 RVA: 0x001146E0 File Offset: 0x001128E0
		internal TextureIndex p000418
		{
			get
			{
				return this.f00164d;
			}
			set
			{
				base.m000f60();
				this.f00164d = value;
			}
		}

		// Token: 0x17000A97 RID: 2711
		// (get) Token: 0x06003138 RID: 12600 RVA: 0x001146F0 File Offset: 0x001128F0
		// (set) Token: 0x06003139 RID: 12601 RVA: 0x001146F8 File Offset: 0x001128F8
		internal Color p000419
		{
			get
			{
				return this.f001a80;
			}
			set
			{
				base.m000f60();
				this.f001a80 = value;
			}
		}

		// Token: 0x17000A98 RID: 2712
		// (get) Token: 0x0600313A RID: 12602 RVA: 0x00114708 File Offset: 0x00112908
		// (set) Token: 0x0600313B RID: 12603 RVA: 0x00114710 File Offset: 0x00112910
		internal Color p000116
		{
			get
			{
				return this.f0008b9;
			}
			set
			{
				base.m000f60();
				this.f0008b9 = value;
			}
		}

		// Token: 0x0600313C RID: 12604 RVA: 0x00114720 File Offset: 0x00112920
		internal static c000597 m000f62(c000589 p0, Color p1, Color p2, TextureIndex p3)
		{
			return c000597.m000f62(new c000597(p0)
			{
				p000419 = p1,
				p000116 = p2,
				p000418 = p3
			});
		}

		// Token: 0x0600313D RID: 12605 RVA: 0x00114750 File Offset: 0x00112950
		internal static Brush m000f66(TextureIndex p0, Color p1, Color p2)
		{
			if (p1.ToArgb() == c00019b.f00009e.ToArgb())
			{
				p1 = Color.Black;
			}
			switch (p0)
			{
			case TextureIndex.TextureNone:
				if (p2.ToArgb() == c00019b.f00009e.ToArgb())
				{
					return null;
				}
				return new SolidBrush(p2);
			case TextureIndex.TextureSolid:
			case TextureIndex.f0016ed:
				return new SolidBrush(p1);
			case TextureIndex.Texture5Percent:
			case TextureIndex.f0016d0:
				return new HatchBrush(HatchStyle.Percent05, p1, p2);
			case TextureIndex.f0016c8:
			case TextureIndex.f0016e5:
			case TextureIndex.f0016c9:
				return new HatchBrush(HatchStyle.Percent10, p1, p2);
			case TextureIndex.f0016cc:
			case TextureIndex.f0016ca:
			case TextureIndex.f0016cb:
				return new HatchBrush(HatchStyle.Percent20, p1, p2);
			case TextureIndex.f0016ce:
			case TextureIndex.f0016cd:
				return new HatchBrush(HatchStyle.Percent25, p1, p2);
			case TextureIndex.f0016d1:
			case TextureIndex.f0016cf:
			case TextureIndex.f0016d2:
			case TextureIndex.f0016d3:
				return new HatchBrush(HatchStyle.Percent30, p1, p2);
			case TextureIndex.f0016d5:
			case TextureIndex.f0016d4:
			case TextureIndex.f0016d6:
			case TextureIndex.f0016d7:
				return new HatchBrush(HatchStyle.Percent40, p1, p2);
			case TextureIndex.f0016d9:
			case TextureIndex.f0016d8:
			case TextureIndex.f0016da:
			case TextureIndex.f0016db:
				return new HatchBrush(HatchStyle.Percent50, p1, p2);
			case TextureIndex.f0016dd:
			case TextureIndex.f0016dc:
			case TextureIndex.f0016de:
			case TextureIndex.f0016df:
				return new HatchBrush(HatchStyle.Percent60, p1, p2);
			case TextureIndex.f0016e1:
			case TextureIndex.f0016e0:
				return new HatchBrush(HatchStyle.Percent70, p1, p2);
			case TextureIndex.f0016e3:
			case TextureIndex.f0016e2:
				return new HatchBrush(HatchStyle.Percent75, p1, p2);
			case TextureIndex.f0016e6:
			case TextureIndex.f0016e4:
			case TextureIndex.f0016e7:
			case TextureIndex.f0016e8:
				return new HatchBrush(HatchStyle.Percent80, p1, p2);
			case TextureIndex.f0016ea:
			case TextureIndex.f0016e9:
			case TextureIndex.f0016eb:
			case TextureIndex.f0016ec:
				return new HatchBrush(HatchStyle.Percent90, p1, p2);
			case TextureIndex.TextureDarkHorizontal:
				return new HatchBrush(HatchStyle.DarkHorizontal, p1, p2);
			case TextureIndex.TextureDarkVertical:
				return new HatchBrush(HatchStyle.DarkVertical, p1, p2);
			case TextureIndex.TextureDarkDiagonalDown:
				return new HatchBrush(HatchStyle.DarkDownwardDiagonal, p1, p2);
			case TextureIndex.TextureDarkDiagonalUp:
				return new HatchBrush(HatchStyle.DarkUpwardDiagonal, p1, p2);
			case TextureIndex.TextureDarkCross:
				return new HatchBrush(HatchStyle.SmallCheckerBoard, p1, p2);
			case TextureIndex.TextureDarkDiagonalCross:
				return new HatchBrush(HatchStyle.Trellis, p1, p2);
			case TextureIndex.TextureHorizontal:
				return new HatchBrush(HatchStyle.LightHorizontal, p1, p2);
			case TextureIndex.TextureVertical:
				return new HatchBrush(HatchStyle.LightVertical, p1, p2);
			case TextureIndex.TextureDiagonalDown:
				return new HatchBrush(HatchStyle.LightDownwardDiagonal, p1, p2);
			case TextureIndex.TextureDiagonalUp:
				return new HatchBrush(HatchStyle.LightUpwardDiagonal, p1, p2);
			case TextureIndex.TextureCross:
				return new HatchBrush(HatchStyle.SmallGrid, p1, p2);
			case TextureIndex.TextureDiagonalCross:
				return new HatchBrush(HatchStyle.OutlinedDiamond, p1, p2);
			}
			throw new InvalidOperationException(string.Intern("Unknown texture."));
		}

		// Token: 0x0600313E RID: 12606 RVA: 0x001149A4 File Offset: 0x00112BA4
		internal static c000597 m000f62(c000597 p0)
		{
			if (p0 == null)
			{
				p0 = new c000597(null);
			}
			if (p0.f001a74 == null)
			{
				return p0;
			}
			if (!p0.p000412)
			{
				return p0;
			}
			c000597 c = p0.f001a74.f001a53[p0.Key] as c000597;
			if (c == null)
			{
				p0.f001a74.f001a53.Add(p0.Key, c = p0);
			}
			return c;
		}

		// Token: 0x0600313F RID: 12607 RVA: 0x00114A0C File Offset: 0x00112C0C
		internal static c000597 m000f67(c000597 p0)
		{
			if (p0 == null)
			{
				return new c000597(null);
			}
			return new c000597(p0.f001a74)
			{
				p000419 = p0.p000419,
				p000116 = p0.p000116,
				p000418 = p0.p000418
			};
		}

		// Token: 0x17000A99 RID: 2713
		// (get) Token: 0x06003140 RID: 12608 RVA: 0x00114A54 File Offset: 0x00112C54
		protected internal override c000593 Key
		{
			get
			{
				if (base.Key == null)
				{
					base.Key = new c000593(new object[]
					{
						this.p000419.ToArgb(),
						this.p000116.ToArgb(),
						this.p000418
					});
				}
				return base.Key;
			}
		}

		// Token: 0x04002633 RID: 9779
		private TextureIndex f00164d;

		// Token: 0x04002634 RID: 9780
		private Color f001a80;

		// Token: 0x04002635 RID: 9781
		private Color f0008b9;

		// Token: 0x04002636 RID: 9782
		internal static readonly c000597 f0014c8 = c000597.m000f62(null, Color.Empty, Color.Empty, TextureIndex.TextureNone);
	}
}
