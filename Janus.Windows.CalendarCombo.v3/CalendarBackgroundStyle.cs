using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace Janus.Windows.CalendarCombo
{
	// Token: 0x0200001F RID: 31
	[TypeConverter("System.ComponentModel.ExpandableObjectConverter")]
	[Localizable(true)]
	public class CalendarBackgroundStyle
	{
		// Token: 0x060002D3 RID: 723 RVA: 0x00011104 File Offset: 0x0000F304
		internal static CalendarBackgroundStyle a(CalendarBackgroundStyle A_0)
		{
			return new CalendarBackgroundStyle(A_0)
			{
				b = A_0.b(),
				c = A_0.c()
			};
		}

		// Token: 0x060002D4 RID: 724 RVA: 0x00011131 File Offset: 0x0000F331
		public CalendarBackgroundStyle()
		{
		}

		// Token: 0x060002D5 RID: 725 RVA: 0x0001115A File Offset: 0x0000F35A
		internal CalendarBackgroundStyle(JNSC owner)
		{
			this.a = owner;
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x060002D6 RID: 726 RVA: 0x0001118A File Offset: 0x0000F38A
		[Browsable(false)]
		public Calendar Calendar
		{
			get
			{
				if (this.a == null)
				{
					return null;
				}
				return this.a.Calendar;
			}
		}

		// Token: 0x060002D7 RID: 727 RVA: 0x000111A4 File Offset: 0x0000F3A4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Reset()
		{
			this.a = Color.Empty;
			this.a = 1f;
			this.b = -1f;
			this.c = -1f;
			this.b = Color.Empty;
			this.a = BackgroundGradientMode.Empty;
			this.a();
		}

		// Token: 0x060002D8 RID: 728 RVA: 0x000111F8 File Offset: 0x0000F3F8
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerialize()
		{
			return !this.a.IsEmpty || this.a != 1f || this.b != -1f || this.c != -1f || !this.b.IsEmpty || this.a != BackgroundGradientMode.Empty;
		}

		// Token: 0x060002D9 RID: 729 RVA: 0x0001125C File Offset: 0x0000F45C
		internal bool a()
		{
			return this.a.IsEmpty && this.b == -1f && this.b.IsEmpty && this.a == BackgroundGradientMode.Empty && this.c == -1f;
		}

		// Token: 0x060002DA RID: 730 RVA: 0x000112B0 File Offset: 0x0000F4B0
		public CalendarBackgroundStyle(CalendarBackgroundStyle baseStyle)
		{
			this.a = baseStyle.BackColor;
			this.a = baseStyle.a;
			this.b = baseStyle.b;
			this.c = baseStyle.c;
			this.b = baseStyle.b;
			this.a = baseStyle.a;
		}

		// Token: 0x060002DB RID: 731 RVA: 0x0001132C File Offset: 0x0000F52C
		internal float a()
		{
			return this.a;
		}

		// Token: 0x060002DC RID: 732 RVA: 0x00011334 File Offset: 0x0000F534
		internal void a(float A_1)
		{
			if (A_1 < 0f || A_1 > 1f)
			{
				throw new ArgumentOutOfRangeException();
			}
			this.a = A_1;
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x060002DD RID: 733 RVA: 0x00011353 File Offset: 0x0000F553
		// (set) Token: 0x060002DE RID: 734 RVA: 0x0001135B File Offset: 0x0000F55B
		[Description("The background color of this CalendarBackgroundStyle.")]
		public Color BackColor
		{
			get
			{
				return this.a;
			}
			set
			{
				if (value != this.a)
				{
					this.a = value;
					this.a();
				}
			}
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x060002DF RID: 735 RVA: 0x00011378 File Offset: 0x0000F578
		// (set) Token: 0x060002E0 RID: 736 RVA: 0x00011380 File Offset: 0x0000F580
		[Description("Specifies the background color used in a linear gradient pathern.")]
		public Color BackColorGradient
		{
			get
			{
				return this.b;
			}
			set
			{
				if (value != this.b)
				{
					this.b = value;
					this.a();
				}
			}
		}

		// Token: 0x060002E1 RID: 737 RVA: 0x0001139D File Offset: 0x0000F59D
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetBackColorGradient()
		{
			this.BackColorGradient = Color.Empty;
		}

		// Token: 0x060002E2 RID: 738 RVA: 0x000113AA File Offset: 0x0000F5AA
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeBackColorGradient()
		{
			return !this.b.IsEmpty;
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x060002E3 RID: 739 RVA: 0x000113BA File Offset: 0x0000F5BA
		// (set) Token: 0x060002E4 RID: 740 RVA: 0x000113C2 File Offset: 0x0000F5C2
		[DefaultValue(BackgroundGradientMode.Empty)]
		[Description("Specifies if a linear gradient will be applied and its direction.")]
		public BackgroundGradientMode BackgrodunGradientMode
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
					this.a();
				}
			}
		}

		// Token: 0x060002E5 RID: 741 RVA: 0x000113DA File Offset: 0x0000F5DA
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetBackColor()
		{
			this.BackColor = Color.Empty;
		}

		// Token: 0x060002E6 RID: 742 RVA: 0x000113E7 File Offset: 0x0000F5E7
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeBackColor()
		{
			return !this.a.IsEmpty;
		}

		// Token: 0x060002E7 RID: 743 RVA: 0x000113F7 File Offset: 0x0000F5F7
		private Brush a(Color A_1)
		{
			return new SolidBrush(A_1);
		}

		// Token: 0x060002E8 RID: 744 RVA: 0x00011400 File Offset: 0x0000F600
		private Brush a(Color A_1, Color A_2, Rectangle A_3, BackgroundGradientMode A_4)
		{
			switch (A_4)
			{
			case BackgroundGradientMode.Solid:
				return new SolidBrush(A_1);
			case BackgroundGradientMode.Horizontal:
				return new LinearGradientBrush(A_3, A_1, A_2, 0f);
			case BackgroundGradientMode.Vertical:
				return new LinearGradientBrush(A_3, A_1, A_2, 90f);
			case BackgroundGradientMode.Diagonal:
				return new LinearGradientBrush(A_3, A_1, A_2, 45f);
			case BackgroundGradientMode.DiagonalBackward:
				return new LinearGradientBrush(A_3, A_1, A_2, 225f);
			default:
				return new SolidBrush(A_1);
			}
		}

		// Token: 0x060002E9 RID: 745 RVA: 0x00011473 File Offset: 0x0000F673
		private void a()
		{
			if (this.Calendar != null)
			{
				this.Calendar.Invalidate();
			}
		}

		// Token: 0x060002EA RID: 746 RVA: 0x00011488 File Offset: 0x0000F688
		internal void b()
		{
			if (this.a != null)
			{
				this.a.Dispose();
				this.a = null;
			}
		}

		// Token: 0x060002EB RID: 747 RVA: 0x000114A4 File Offset: 0x0000F6A4
		private bool b()
		{
			return this.a != BackgroundGradientMode.Empty && this.a != BackgroundGradientMode.Solid;
		}

		// Token: 0x060002EC RID: 748 RVA: 0x000114BC File Offset: 0x0000F6BC
		internal Brush a(Rectangle A_1, int A_2)
		{
			if (this.a == null || this.b())
			{
				if (this.a != null)
				{
					this.a.Dispose();
					this.a = null;
				}
				if (this.b() && A_1.Width > 0 && A_1.Height > 0)
				{
					this.a = this.a(this.a(A_2, this.a(), this.BackColor, this.b()), this.a(A_2, this.a(), this.b, this.c()), A_1, this.a);
				}
				else if (this.b() != 0f && !this.a.IsEmpty)
				{
					this.a = this.a(this.a(A_2, this.a(), this.BackColor, this.b()));
				}
				else
				{
					this.a = this.a(this.BackColor);
				}
			}
			return this.a;
		}

		// Token: 0x060002ED RID: 749 RVA: 0x000115B4 File Offset: 0x0000F7B4
		private Color a(int A_1, Color A_2, Color A_3, float A_4)
		{
			if (A_2 == Color.Empty)
			{
				return A_3;
			}
			if (A_3 == Color.Empty)
			{
				return A_2;
			}
			int red = (int)((float)A_2.R * A_4 + (float)A_3.R * (1f - A_4));
			int green = (int)((float)A_2.G * A_4 + (float)A_3.G * (1f - A_4));
			int blue = (int)((float)A_2.B * A_4 + (float)A_3.B * (1f - A_4));
			return Color.FromArgb(A_1, red, green, blue);
		}

		// Token: 0x060002EE RID: 750 RVA: 0x00011645 File Offset: 0x0000F845
		internal int a()
		{
			return 255;
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x060002EF RID: 751 RVA: 0x0001164C File Offset: 0x0000F84C
		// (set) Token: 0x060002F0 RID: 752 RVA: 0x00011654 File Offset: 0x0000F854
		[DefaultValue(-1f)]
		[Description("Indicates the percentage of the BlendColor to blend with the BackColor.")]
		public float Blend
		{
			get
			{
				return this.b;
			}
			set
			{
				if ((value < 0f || value > 1f) && value != -1f)
				{
					throw new ArgumentOutOfRangeException();
				}
				if (value != this.b)
				{
					this.b = value;
					this.a();
				}
			}
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x060002F1 RID: 753 RVA: 0x0001168A File Offset: 0x0000F88A
		// (set) Token: 0x060002F2 RID: 754 RVA: 0x00011692 File Offset: 0x0000F892
		[Description("Indicates the percentage of the BlendColor to blend with the BackColorGradient.")]
		[DefaultValue(-1f)]
		public float BlendGradient
		{
			get
			{
				return this.c;
			}
			set
			{
				if ((value < 0f || value > 1f) && value != -1f)
				{
					throw new ArgumentOutOfRangeException();
				}
				if (value != this.c)
				{
					this.c = value;
					this.a();
				}
			}
		}

		// Token: 0x060002F3 RID: 755 RVA: 0x000116C8 File Offset: 0x0000F8C8
		internal float b()
		{
			if (this.b != -1f)
			{
				return this.b;
			}
			if (this.Calendar != null)
			{
				return this.Calendar.DefaultBlend;
			}
			return 0f;
		}

		// Token: 0x060002F4 RID: 756 RVA: 0x000116F7 File Offset: 0x0000F8F7
		internal float c()
		{
			if (this.c != -1f)
			{
				return this.c;
			}
			if (this.Calendar != null)
			{
				return this.Calendar.DefaultBlend;
			}
			return 0f;
		}

		// Token: 0x060002F5 RID: 757 RVA: 0x00011726 File Offset: 0x0000F926
		internal Color a()
		{
			if (this.Calendar != null)
			{
				return this.Calendar.BlendColor;
			}
			return SystemColors.Window;
		}

		// Token: 0x060002F6 RID: 758 RVA: 0x00011744 File Offset: 0x0000F944
		internal Color b()
		{
			if (this.a.IsEmpty && this.b() == 0f)
			{
				return this.a;
			}
			return this.a(this.a(), this.a(), this.a, this.b());
		}

		// Token: 0x0400014A RID: 330
		internal JNSC a;

		// Token: 0x0400014B RID: 331
		private float a = 1f;

		// Token: 0x0400014C RID: 332
		private Color a;

		// Token: 0x0400014D RID: 333
		private Color b;

		// Token: 0x0400014E RID: 334
		private BackgroundGradientMode a;

		// Token: 0x0400014F RID: 335
		private Brush a;

		// Token: 0x04000150 RID: 336
		private float b = -1f;

		// Token: 0x04000151 RID: 337
		private float c = -1f;
	}
}
