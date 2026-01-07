using System;
using System.Diagnostics;
using System.Drawing;
using Aspose.Words.NS012;

namespace Aspose.Words
{
	// Token: 0x0200065B RID: 1627
	public class Shading : i00026f, i000273
	{
		// Token: 0x06003E99 RID: 16025 RVA: 0x001450F0 File Offset: 0x001432F0
		internal Shading()
		{
			this.ClearFormatting();
		}

		// Token: 0x06003E9A RID: 16026 RVA: 0x00145100 File Offset: 0x00143300
		internal Shading(i0001d9 parent, int key)
		{
			this.f000a4c = parent;
			this.f000924 = key;
		}

		// Token: 0x06003E9B RID: 16027 RVA: 0x00145118 File Offset: 0x00143318
		public void ClearFormatting()
		{
			this.f000a4c = null;
			this.f00164d = TextureIndex.TextureNone;
			this.f00164e = c00019b.f00009e;
			this.f00164f = c00019b.f00009e;
		}

		// Token: 0x06003E9C RID: 16028 RVA: 0x00145140 File Offset: 0x00143340
		internal bool Equals(Shading rhs)
		{
			return this.Texture == rhs.Texture && this.ForegroundPatternColor == rhs.ForegroundPatternColor && this.BackgroundPatternColor == rhs.BackgroundPatternColor;
		}

		// Token: 0x06003E9D RID: 16029 RVA: 0x00145178 File Offset: 0x00143378
		private void m000bd0()
		{
			if (this.p0002cc)
			{
				this.m000b7f(this.p0002ce);
				this.f000a4c = null;
			}
		}

		// Token: 0x06003E9E RID: 16030 RVA: 0x00145198 File Offset: 0x00143398
		private void m000b7f(Shading p0)
		{
			if (p0 == null)
			{
				throw new ArgumentNullException("src");
			}
			this.f000a4c = p0.f000a4c;
			this.f000924 = p0.f000924;
			this.f00164d = p0.Texture;
			this.f00164e = p0.ForegroundPatternColor;
			this.f00164f = p0.BackgroundPatternColor;
		}

		// Token: 0x06003E9F RID: 16031 RVA: 0x001451F0 File Offset: 0x001433F0
		bool i00026f.m000813()
		{
			return this.p0002cc;
		}

		// Token: 0x06003EA0 RID: 16032 RVA: 0x001451F8 File Offset: 0x001433F8
		i00026f i00026f.m0000f3()
		{
			if (this.p0002cc)
			{
				throw new InvalidOperationException(string.Intern("Cannot clone an inherited attribute."));
			}
			return (Shading)base.MemberwiseClone();
		}

		// Token: 0x06003EA1 RID: 16033 RVA: 0x00145220 File Offset: 0x00143420
		bool i000273.Equals(i000273 p0)
		{
			return this.Equals((Shading)p0);
		}

		// Token: 0x17000EC2 RID: 3778
		// (get) Token: 0x06003EA2 RID: 16034 RVA: 0x00145230 File Offset: 0x00143430
		// (set) Token: 0x06003EA3 RID: 16035 RVA: 0x0014524C File Offset: 0x0014344C
		public Color BackgroundPatternColor
		{
			get
			{
				if (!this.p0002cc)
				{
					return this.f00164f;
				}
				return this.p0002ce.BackgroundPatternColor;
			}
			set
			{
				this.m000bd0();
				this.f00164f = value;
			}
		}

		// Token: 0x17000EC3 RID: 3779
		// (get) Token: 0x06003EA4 RID: 16036 RVA: 0x0014525C File Offset: 0x0014345C
		// (set) Token: 0x06003EA5 RID: 16037 RVA: 0x00145278 File Offset: 0x00143478
		public Color ForegroundPatternColor
		{
			get
			{
				if (!this.p0002cc)
				{
					return this.f00164e;
				}
				return this.p0002ce.ForegroundPatternColor;
			}
			set
			{
				this.m000bd0();
				this.f00164e = value;
			}
		}

		// Token: 0x17000EC4 RID: 3780
		// (get) Token: 0x06003EA6 RID: 16038 RVA: 0x00145288 File Offset: 0x00143488
		// (set) Token: 0x06003EA7 RID: 16039 RVA: 0x001452A4 File Offset: 0x001434A4
		public TextureIndex Texture
		{
			get
			{
				if (!this.p0002cc)
				{
					return this.f00164d;
				}
				return this.p0002ce.Texture;
			}
			set
			{
				this.m000bd0();
				this.f00164d = value;
			}
		}

		// Token: 0x17000EC5 RID: 3781
		// (get) Token: 0x06003EA8 RID: 16040 RVA: 0x001452B4 File Offset: 0x001434B4
		// (set) Token: 0x06003EA9 RID: 16041 RVA: 0x001452BC File Offset: 0x001434BC
		internal string p0002c7
		{
			get
			{
				return this.f000106;
			}
			set
			{
				this.f000106 = value;
			}
		}

		// Token: 0x17000EC6 RID: 3782
		// (get) Token: 0x06003EAA RID: 16042 RVA: 0x001452C8 File Offset: 0x001434C8
		// (set) Token: 0x06003EAB RID: 16043 RVA: 0x001452D0 File Offset: 0x001434D0
		internal string p0002c8
		{
			get
			{
				return this.f000107;
			}
			set
			{
				this.f000107 = value;
			}
		}

		// Token: 0x17000EC7 RID: 3783
		// (get) Token: 0x06003EAC RID: 16044 RVA: 0x001452DC File Offset: 0x001434DC
		// (set) Token: 0x06003EAD RID: 16045 RVA: 0x001452E4 File Offset: 0x001434E4
		internal string p0002c9
		{
			get
			{
				return this.f000108;
			}
			set
			{
				this.f000108 = value;
			}
		}

		// Token: 0x17000EC8 RID: 3784
		// (get) Token: 0x06003EAE RID: 16046 RVA: 0x001452F0 File Offset: 0x001434F0
		// (set) Token: 0x06003EAF RID: 16047 RVA: 0x001452F8 File Offset: 0x001434F8
		internal string p000339
		{
			get
			{
				return this.f001650;
			}
			set
			{
				this.f001650 = value;
			}
		}

		// Token: 0x17000EC9 RID: 3785
		// (get) Token: 0x06003EB0 RID: 16048 RVA: 0x00145304 File Offset: 0x00143504
		// (set) Token: 0x06003EB1 RID: 16049 RVA: 0x0014530C File Offset: 0x0014350C
		internal string p00033a
		{
			get
			{
				return this.f001651;
			}
			set
			{
				this.f001651 = value;
			}
		}

		// Token: 0x17000ECA RID: 3786
		// (get) Token: 0x06003EB2 RID: 16050 RVA: 0x00145318 File Offset: 0x00143518
		// (set) Token: 0x06003EB3 RID: 16051 RVA: 0x00145320 File Offset: 0x00143520
		internal string p00033b
		{
			get
			{
				return this.f001652;
			}
			set
			{
				this.f001652 = value;
			}
		}

		// Token: 0x17000ECB RID: 3787
		// (get) Token: 0x06003EB4 RID: 16052 RVA: 0x0014532C File Offset: 0x0014352C
		internal bool p000235
		{
			get
			{
				return this.Texture != TextureIndex.TextureNone || this.BackgroundPatternColor.ToArgb() != c00019b.f00009e.ToArgb();
			}
		}

		// Token: 0x17000ECC RID: 3788
		// (get) Token: 0x06003EB5 RID: 16053 RVA: 0x00145364 File Offset: 0x00143564
		internal bool p0002cc
		{
			get
			{
				return this.f000a4c != null;
			}
		}

		// Token: 0x17000ECD RID: 3789
		// (get) Token: 0x06003EB6 RID: 16054 RVA: 0x00145374 File Offset: 0x00143574
		private Shading p0002ce
		{
			get
			{
				return (Shading)this.f000a4c.m00069c(this.f000924);
			}
		}

		// Token: 0x06003EB7 RID: 16055 RVA: 0x0014538C File Offset: 0x0014358C
		[Conditional("ASPOSE_EDITOR")]
		private void m0006f5(bool p0, params object[] p1)
		{
		}

		// Token: 0x04002CCA RID: 11466
		private i0001d9 f000a4c;

		// Token: 0x04002CCB RID: 11467
		private int f000924;

		// Token: 0x04002CCC RID: 11468
		private TextureIndex f00164d;

		// Token: 0x04002CCD RID: 11469
		private Color f00164e;

		// Token: 0x04002CCE RID: 11470
		private Color f00164f;

		// Token: 0x04002CCF RID: 11471
		private string f000106;

		// Token: 0x04002CD0 RID: 11472
		private string f000107;

		// Token: 0x04002CD1 RID: 11473
		private string f000108;

		// Token: 0x04002CD2 RID: 11474
		private string f001650;

		// Token: 0x04002CD3 RID: 11475
		private string f001651;

		// Token: 0x04002CD4 RID: 11476
		private string f001652;
	}
}
