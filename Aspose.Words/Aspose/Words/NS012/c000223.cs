using System;
using System.Collections;
using System.Drawing;

namespace Aspose.Words.NS012
{
	// Token: 0x02000164 RID: 356
	internal class c000223
	{
		// Token: 0x06000DC1 RID: 3521 RVA: 0x00037834 File Offset: 0x00035A34
		static c000223()
		{
			c000223.f000aff.Add(TextureIndex.f0016d0, 0.025f);
			c000223.f000aff.Add(TextureIndex.Texture5Percent, 0.05f);
			c000223.f000aff.Add(TextureIndex.f0016e5, 0.075f);
			c000223.f000aff.Add(TextureIndex.f0016c8, 0.1f);
			c000223.f000aff.Add(TextureIndex.f0016c9, 0.125f);
			c000223.f000aff.Add(TextureIndex.f0016ca, 0.15f);
			c000223.f000aff.Add(TextureIndex.f0016cb, 0.175f);
			c000223.f000aff.Add(TextureIndex.f0016cc, 0.2f);
			c000223.f000aff.Add(TextureIndex.f0016cd, 0.225f);
			c000223.f000aff.Add(TextureIndex.f0016ce, 0.25f);
			c000223.f000aff.Add(TextureIndex.f0016cf, 0.275f);
			c000223.f000aff.Add(TextureIndex.f0016d1, 0.3f);
			c000223.f000aff.Add(TextureIndex.f0016d2, 0.325f);
			c000223.f000aff.Add(TextureIndex.f0016d3, 0.35f);
			c000223.f000aff.Add(TextureIndex.f0016d4, 0.375f);
			c000223.f000aff.Add(TextureIndex.f0016d5, 0.4f);
			c000223.f000aff.Add(TextureIndex.f0016d6, 0.425f);
			c000223.f000aff.Add(TextureIndex.f0016d7, 0.45f);
			c000223.f000aff.Add(TextureIndex.f0016d8, 0.475f);
			c000223.f000aff.Add(TextureIndex.f0016d9, 0.5f);
			c000223.f000aff.Add(TextureIndex.f0016da, 0.525f);
			c000223.f000aff.Add(TextureIndex.f0016db, 0.55f);
			c000223.f000aff.Add(TextureIndex.f0016dc, 0.575f);
			c000223.f000aff.Add(TextureIndex.f0016dd, 0.6f);
			c000223.f000aff.Add(TextureIndex.f0016de, 0.625f);
			c000223.f000aff.Add(TextureIndex.f0016df, 0.65f);
			c000223.f000aff.Add(TextureIndex.f0016e0, 0.675f);
			c000223.f000aff.Add(TextureIndex.f0016e1, 0.7f);
			c000223.f000aff.Add(TextureIndex.f0016e2, 0.725f);
			c000223.f000aff.Add(TextureIndex.f0016e3, 0.75f);
			c000223.f000aff.Add(TextureIndex.f0016e4, 0.775f);
			c000223.f000aff.Add(TextureIndex.f0016e6, 0.8f);
			c000223.f000aff.Add(TextureIndex.f0016e7, 0.825f);
			c000223.f000aff.Add(TextureIndex.f0016e8, 0.85f);
			c000223.f000aff.Add(TextureIndex.f0016e9, 0.875f);
			c000223.f000aff.Add(TextureIndex.f0016ea, 0.9f);
			c000223.f000aff.Add(TextureIndex.f0016eb, 0.925f);
			c000223.f000aff.Add(TextureIndex.f0016ec, 0.95f);
			c000223.f000aff.Add(TextureIndex.f0016ed, 0.975f);
			c000223.f000aff.Add(TextureIndex.TextureSolid, 1f);
		}

		// Token: 0x06000DC3 RID: 3523 RVA: 0x00037C9C File Offset: 0x00035E9C
		internal void m000726(Shading p0)
		{
			if (p0.p000235)
			{
				this.f000afe.Push(p0);
			}
		}

		// Token: 0x06000DC4 RID: 3524 RVA: 0x00037CB4 File Offset: 0x00035EB4
		internal void m000727(Shading p0)
		{
			if (p0.p000235)
			{
				this.f000afe.Pop();
			}
		}

		// Token: 0x06000DC5 RID: 3525 RVA: 0x00037CCC File Offset: 0x00035ECC
		internal Shading m000728()
		{
			if (this.f000afe.Count == 0)
			{
				return null;
			}
			return (Shading)this.f000afe.Peek();
		}

		// Token: 0x06000DC6 RID: 3526 RVA: 0x00037CF0 File Offset: 0x00035EF0
		internal Color m000729(Color p0)
		{
			if (p0.ToArgb() != c00019b.f00009e.ToArgb())
			{
				return p0;
			}
			if (this.f000afe.Count == 0)
			{
				return Color.Black;
			}
			Shading p = (Shading)this.f000afe.Peek();
			return c000223.m00072a(p);
		}

		// Token: 0x06000DC7 RID: 3527 RVA: 0x00037D40 File Offset: 0x00035F40
		internal static Color m00072a(Shading p0)
		{
			if (p0.Texture == TextureIndex.TextureNone)
			{
				if (p0.BackgroundPatternColor.ToArgb() == c00019b.f00009e.ToArgb())
				{
					return Color.Black;
				}
				float num = c000223.m00072b(p0.BackgroundPatternColor);
				if (num <= 0.238f)
				{
					return Color.White;
				}
				return Color.Black;
			}
			else
			{
				object obj = c000223.f000aff[p0.Texture];
				if (obj == null)
				{
					return Color.Black;
				}
				float num2 = (float)obj;
				Color p = c000223.m00072d(p0.ForegroundPatternColor);
				float num3 = c000223.m00072b(p) * num2;
				float num4 = 1f - num2;
				Color p2 = c000223.m00072c(p0.BackgroundPatternColor);
				float num5 = c000223.m00072b(p2) * num4;
				float num6 = num3 + num5;
				if (num6 <= 0.238f)
				{
					return Color.White;
				}
				return Color.Black;
			}
		}

		// Token: 0x06000DC8 RID: 3528 RVA: 0x00037E18 File Offset: 0x00036018
		private static float m00072b(Color p0)
		{
			return 0.3f * (float)p0.R / 255f + 0.59f * (float)p0.G / 255f + 0.11f * (float)p0.B / 255f;
		}

		// Token: 0x06000DC9 RID: 3529 RVA: 0x00037E58 File Offset: 0x00036058
		internal static Color m00072c(Color p0)
		{
			if (p0.ToArgb() != c00019b.f00009e.ToArgb())
			{
				return p0;
			}
			return c000223.f000b00;
		}

		// Token: 0x06000DCA RID: 3530 RVA: 0x00037E84 File Offset: 0x00036084
		internal static Color m00072d(Color p0)
		{
			if (p0.ToArgb() != c00019b.f00009e.ToArgb())
			{
				return p0;
			}
			return Color.Black;
		}

		// Token: 0x04000B1D RID: 2845
		private const float f000afd = 0.238f;

		// Token: 0x04000B1E RID: 2846
		private readonly Stack f000afe = new Stack();

		// Token: 0x04000B1F RID: 2847
		private static readonly Hashtable f000aff = new Hashtable();

		// Token: 0x04000B20 RID: 2848
		private static readonly Color f000b00 = Color.White;
	}
}
