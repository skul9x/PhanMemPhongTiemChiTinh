using System;
using System.Drawing;

namespace GemBox.Spreadsheet
{
	// Token: 0x0200013F RID: 319
	public class ExcelFont
	{
		// Token: 0x06000A70 RID: 2672 RVA: 0x000418C0 File Offset: 0x000408C0
		internal ExcelFont(CellStyle A_0)
		{
			this.a = A_0;
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x06000A71 RID: 2673 RVA: 0x000418CF File Offset: 0x000408CF
		// (set) Token: 0x06000A72 RID: 2674 RVA: 0x000418E6 File Offset: 0x000408E6
		public string Name
		{
			get
			{
				return this.a.Element.n.b;
			}
			set
			{
				this.a.d();
				this.a.Element.n.b = value;
				this.a.b |= d0.a.n;
			}
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x06000A73 RID: 2675 RVA: 0x00041920 File Offset: 0x00040920
		// (set) Token: 0x06000A74 RID: 2676 RVA: 0x00041937 File Offset: 0x00040937
		public Color Color
		{
			get
			{
				return this.a.Element.n.d;
			}
			set
			{
				this.a.d();
				this.a.Element.n.d = value;
				this.a.b |= d0.a.o;
			}
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x06000A75 RID: 2677 RVA: 0x00041971 File Offset: 0x00040971
		// (set) Token: 0x06000A76 RID: 2678 RVA: 0x00041988 File Offset: 0x00040988
		public int Weight
		{
			get
			{
				return this.a.Element.n.e;
			}
			set
			{
				if (value < 100 || value > 1000)
				{
					throw new ArgumentOutOfRangeException("value", value, "Font weight is out of allowed range.");
				}
				this.a.d();
				this.a.Element.n.e = value;
				this.a.b |= d0.a.p;
			}
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x06000A77 RID: 2679 RVA: 0x000419F0 File Offset: 0x000409F0
		// (set) Token: 0x06000A78 RID: 2680 RVA: 0x00041A07 File Offset: 0x00040A07
		public int Size
		{
			get
			{
				return this.a.Element.n.c;
			}
			set
			{
				this.a.d();
				this.a.Element.n.c = value;
				this.a.b |= d0.a.q;
			}
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x06000A79 RID: 2681 RVA: 0x00041A41 File Offset: 0x00040A41
		// (set) Token: 0x06000A7A RID: 2682 RVA: 0x00041A58 File Offset: 0x00040A58
		public bool Italic
		{
			get
			{
				return this.a.Element.n.f;
			}
			set
			{
				this.a.d();
				this.a.Element.n.f = value;
				this.a.b |= d0.a.r;
			}
		}

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x06000A7B RID: 2683 RVA: 0x00041A92 File Offset: 0x00040A92
		// (set) Token: 0x06000A7C RID: 2684 RVA: 0x00041AA9 File Offset: 0x00040AA9
		public bool Strikeout
		{
			get
			{
				return this.a.Element.n.g;
			}
			set
			{
				this.a.d();
				this.a.Element.n.g = value;
				this.a.b |= d0.a.s;
			}
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x06000A7D RID: 2685 RVA: 0x00041AE3 File Offset: 0x00040AE3
		// (set) Token: 0x06000A7E RID: 2686 RVA: 0x00041AFA File Offset: 0x00040AFA
		public ScriptPosition ScriptPosition
		{
			get
			{
				return this.a.Element.n.h;
			}
			set
			{
				this.a.d();
				this.a.Element.n.h = value;
				this.a.b |= d0.a.t;
			}
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x06000A7F RID: 2687 RVA: 0x00041B34 File Offset: 0x00040B34
		// (set) Token: 0x06000A80 RID: 2688 RVA: 0x00041B4B File Offset: 0x00040B4B
		public UnderlineStyle UnderlineStyle
		{
			get
			{
				return this.a.Element.n.i;
			}
			set
			{
				this.a.d();
				this.a.Element.n.i = value;
				this.a.b |= d0.a.u;
			}
		}

		// Token: 0x06000A81 RID: 2689 RVA: 0x00041B88 File Offset: 0x00040B88
		internal void a(CellStyle A_0)
		{
			A_0.Element.n = new c7(this.a.Element.n);
			A_0.b &= ~(d0.a.n | d0.a.o | d0.a.p | d0.a.q | d0.a.r | d0.a.s | d0.a.t | d0.a.u);
			A_0.b |= (this.a.b & d0.a.w);
		}

		// Token: 0x0400071D RID: 1821
		public const int MinWeight = 100;

		// Token: 0x0400071E RID: 1822
		public const int NormalWeight = 400;

		// Token: 0x0400071F RID: 1823
		public const int BoldWeight = 700;

		// Token: 0x04000720 RID: 1824
		public const int MaxWeight = 1000;

		// Token: 0x04000721 RID: 1825
		private CellStyle a;
	}
}
