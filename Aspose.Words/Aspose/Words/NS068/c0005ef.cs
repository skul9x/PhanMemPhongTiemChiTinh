using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using Aspose.Words.NS013;
using Aspose.Words.NS050;

namespace Aspose.Words.NS068
{
	// Token: 0x02000578 RID: 1400
	internal class c0005ef : c0005eb, i0005f0
	{
		// Token: 0x060035A0 RID: 13728 RVA: 0x00125074 File Offset: 0x00123274
		public c0005ef()
		{
		}

		// Token: 0x060035A1 RID: 13729 RVA: 0x0012507C File Offset: 0x0012327C
		public c0005ef(c0001d4 glyphsFont, Color color, Color outlineColor, PointF origin, string text, SizeF size, float charSpace)
		{
			this.f000f66 = glyphsFont;
			this.f000105 = color;
			this.f001f77 = outlineColor;
			this.f000f67 = origin;
			this.f0004ff = text;
			this.f00010d = size;
			this.f00192d = charSpace;
		}

		// Token: 0x060035A2 RID: 13730 RVA: 0x001250BC File Offset: 0x001232BC
		public override void Accept(c0005ed visitor)
		{
			visitor.VisitGlyphs(this);
		}

		// Token: 0x17000C27 RID: 3111
		// (get) Token: 0x060035A3 RID: 13731 RVA: 0x001250C8 File Offset: 0x001232C8
		public c0001d4 p000237
		{
			get
			{
				return this.f000f66;
			}
		}

		// Token: 0x17000C28 RID: 3112
		// (get) Token: 0x060035A4 RID: 13732 RVA: 0x001250D0 File Offset: 0x001232D0
		public Color p0000e8
		{
			get
			{
				return this.f000105;
			}
		}

		// Token: 0x17000C29 RID: 3113
		// (get) Token: 0x060035A5 RID: 13733 RVA: 0x001250D8 File Offset: 0x001232D8
		public Color p00069b
		{
			get
			{
				return this.f001f77;
			}
		}

		// Token: 0x17000C2A RID: 3114
		// (get) Token: 0x060035A6 RID: 13734 RVA: 0x001250E0 File Offset: 0x001232E0
		// (set) Token: 0x060035A7 RID: 13735 RVA: 0x001250E8 File Offset: 0x001232E8
		public PointF p0001ed
		{
			get
			{
				return this.f000f67;
			}
			set
			{
				this.f000f67 = value;
			}
		}

		// Token: 0x17000C2B RID: 3115
		// (get) Token: 0x060035A8 RID: 13736 RVA: 0x001250F4 File Offset: 0x001232F4
		public virtual string Text
		{
			get
			{
				return this.f0004ff;
			}
		}

		// Token: 0x17000C2C RID: 3116
		// (get) Token: 0x060035A9 RID: 13737 RVA: 0x001250FC File Offset: 0x001232FC
		// (set) Token: 0x060035AA RID: 13738 RVA: 0x00125114 File Offset: 0x00123314
		public Matrix p000489
		{
			get
			{
				if (this.f001afc != null)
				{
					return this.f001afc.p0002a0;
				}
				return null;
			}
			set
			{
				this.f001afc = new c0003cc(value);
			}
		}

		// Token: 0x17000C2D RID: 3117
		// (get) Token: 0x060035AB RID: 13739 RVA: 0x00125124 File Offset: 0x00123324
		// (set) Token: 0x060035AC RID: 13740 RVA: 0x0012512C File Offset: 0x0012332C
		public c0005f1 p00048a
		{
			get
			{
				return this.f001afb;
			}
			set
			{
				this.f001afb = value;
			}
		}

		// Token: 0x17000C2E RID: 3118
		// (get) Token: 0x060035AD RID: 13741 RVA: 0x00125138 File Offset: 0x00123338
		public PointF p0004b5
		{
			get
			{
				return new PointF(this.p000171, this.p000172);
			}
		}

		// Token: 0x17000C2F RID: 3119
		// (get) Token: 0x060035AE RID: 13742 RVA: 0x0012514C File Offset: 0x0012334C
		public SizeF p00013c
		{
			get
			{
				return this.f00010d;
			}
		}

		// Token: 0x17000C30 RID: 3120
		// (get) Token: 0x060035AF RID: 13743 RVA: 0x00125154 File Offset: 0x00123354
		public float p000172
		{
			get
			{
				return this.f000f67.Y - this.f000f66.p000140;
			}
		}

		// Token: 0x17000C31 RID: 3121
		// (get) Token: 0x060035B0 RID: 13744 RVA: 0x00125170 File Offset: 0x00123370
		public float p000174
		{
			get
			{
				return this.f000f67.Y + this.f000f66.p000141;
			}
		}

		// Token: 0x17000C32 RID: 3122
		// (get) Token: 0x060035B1 RID: 13745 RVA: 0x0012518C File Offset: 0x0012338C
		public float p000171
		{
			get
			{
				return this.f000f67.X;
			}
		}

		// Token: 0x17000C33 RID: 3123
		// (get) Token: 0x060035B2 RID: 13746 RVA: 0x0012519C File Offset: 0x0012339C
		// (set) Token: 0x060035B3 RID: 13747 RVA: 0x001251A4 File Offset: 0x001233A4
		public c0005f8 p000495
		{
			get
			{
				return this.f001b06;
			}
			set
			{
				this.f001b06 = value;
			}
		}

		// Token: 0x17000C34 RID: 3124
		// (get) Token: 0x060035B4 RID: 13748 RVA: 0x001251B0 File Offset: 0x001233B0
		public float p00069c
		{
			get
			{
				return this.f00192d;
			}
		}

		// Token: 0x060035B5 RID: 13749 RVA: 0x001251B8 File Offset: 0x001233B8
		public void m0003d1(string p0, float p1)
		{
			this.f0004ff += p0;
			this.f00010d.Width = this.f00010d.Width + p1;
		}

		// Token: 0x060035B6 RID: 13750 RVA: 0x001251E0 File Offset: 0x001233E0
		public void m0013e3()
		{
			this.f0004ff = "";
			this.f00010d = SizeF.Empty;
		}

		// Token: 0x17000C35 RID: 3125
		// (get) Token: 0x060035B7 RID: 13751 RVA: 0x001251F8 File Offset: 0x001233F8
		public RectangleF p000132
		{
			get
			{
				return new RectangleF(this.p000171, this.p000172, this.p00013c.Width, this.p00013c.Height);
			}
		}

		// Token: 0x17000C36 RID: 3126
		// (get) Token: 0x060035B8 RID: 13752 RVA: 0x00125234 File Offset: 0x00123434
		// (set) Token: 0x060035B9 RID: 13753 RVA: 0x0012523C File Offset: 0x0012343C
		public object p00048d
		{
			get
			{
				return this.f001afe;
			}
			set
			{
				this.f001afe = value;
			}
		}

		// Token: 0x04002763 RID: 10083
		[NonSerialized]
		private object f001afe;

		// Token: 0x04002764 RID: 10084
		private readonly c0001d4 f000f66;

		// Token: 0x04002765 RID: 10085
		private readonly Color f000105;

		// Token: 0x04002766 RID: 10086
		private readonly Color f001f77;

		// Token: 0x04002767 RID: 10087
		private PointF f000f67;

		// Token: 0x04002768 RID: 10088
		private SizeF f00010d;

		// Token: 0x04002769 RID: 10089
		private string f0004ff;

		// Token: 0x0400276A RID: 10090
		private c0003cc f001afc;

		// Token: 0x0400276B RID: 10091
		private c0005f1 f001afb;

		// Token: 0x0400276C RID: 10092
		private c0005f8 f001b06;

		// Token: 0x0400276D RID: 10093
		private readonly float f00192d;
	}
}
