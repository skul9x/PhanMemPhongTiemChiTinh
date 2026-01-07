using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using Janus.Windows.Common;

namespace Janus.Windows.CalendarCombo
{
	// Token: 0x0200001E RID: 30
	[TypeConverter("System.ComponentModel.ExpandableObjectConverter")]
	public class CalendarFormatStyle
	{
		// Token: 0x06000296 RID: 662 RVA: 0x0000FFB8 File Offset: 0x0000E1B8
		internal static CalendarFormatStyle a(CalendarFormatStyle A_0)
		{
			return new CalendarFormatStyle(A_0)
			{
				b = A_0.b(),
				c = A_0.c()
			};
		}

		// Token: 0x06000297 RID: 663 RVA: 0x0000FFE5 File Offset: 0x0000E1E5
		public CalendarFormatStyle() : this(PredefinedStyle.None)
		{
		}

		// Token: 0x06000298 RID: 664 RVA: 0x0000FFEE File Offset: 0x0000E1EE
		internal CalendarFormatStyle(PredefinedStyle predefinedStyle)
		{
			this.a = 1f;
			this.b = -1f;
			this.c = -1f;
			base..ctor();
			this.a = predefinedStyle;
			this.Reset();
		}

		// Token: 0x06000299 RID: 665 RVA: 0x00010024 File Offset: 0x0000E224
		internal CalendarFormatStyle(JNSC owner, PredefinedStyle predefinedStyle)
		{
			this.a = 1f;
			this.b = -1f;
			this.c = -1f;
			base..ctor();
			this.a = owner;
			this.a = predefinedStyle;
			this.Reset();
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x0600029A RID: 666 RVA: 0x00010061 File Offset: 0x0000E261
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

		// Token: 0x0600029B RID: 667 RVA: 0x00010078 File Offset: 0x0000E278
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Reset()
		{
			this.a = Color.Empty;
			this.a = null;
			this.a = TriState.Empty;
			this.b = TriState.Empty;
			this.d = TriState.Empty;
			this.c = TriState.Empty;
			this.c = Color.Empty;
			this.a = 1f;
			this.b = -1f;
			this.c = -1f;
			this.b = Color.Empty;
			this.a = BackgroundGradientMode.Empty;
			this.a(VisualStyle.Default, null, null);
		}

		// Token: 0x0600029C RID: 668 RVA: 0x000100FC File Offset: 0x0000E2FC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerialize()
		{
			return this.a != Color.Empty || this.a != null || this.a != TriState.Empty || this.b != TriState.Empty || this.d != TriState.Empty || this.c != TriState.Empty || !this.c.IsEmpty || this.a != 1f || this.b != -1f || this.c != -1f || this.b != Color.Empty || this.a != BackgroundGradientMode.Empty;
		}

		// Token: 0x0600029D RID: 669 RVA: 0x000101AC File Offset: 0x0000E3AC
		internal bool a()
		{
			return this.a.IsEmpty && this.a == TriState.Empty && this.b == TriState.Empty && this.d == TriState.Empty && this.c == TriState.Empty && this.c.IsEmpty && this.b == -1f && this.c == -1f && this.b.IsEmpty && this.a == BackgroundGradientMode.Empty;
		}

		// Token: 0x0600029E RID: 670 RVA: 0x00010238 File Offset: 0x0000E438
		public CalendarFormatStyle(CalendarFormatStyle baseStyle)
		{
			this.a = 1f;
			this.b = -1f;
			this.c = -1f;
			base..ctor();
			this.a = PredefinedStyle.None;
			this.a = baseStyle.BackColor;
			if (baseStyle.a != null)
			{
				this.a = (Font)baseStyle.a.Clone();
				this.a = TriState.Empty;
				this.b = TriState.Empty;
				this.d = TriState.Empty;
				this.c = TriState.Empty;
			}
			else
			{
				this.a = null;
				this.a = baseStyle.a;
				this.b = baseStyle.b;
				this.d = baseStyle.d;
				this.c = baseStyle.c;
			}
			this.c = baseStyle.ForeColor;
			this.a = baseStyle.a;
			this.b = baseStyle.b;
			this.c = baseStyle.c;
			this.b = baseStyle.BackColorGradient;
			this.a = baseStyle.BackgrodunGradientMode;
		}

		// Token: 0x0600029F RID: 671 RVA: 0x0001033A File Offset: 0x0000E53A
		internal float a()
		{
			return this.a;
		}

		// Token: 0x060002A0 RID: 672 RVA: 0x00010342 File Offset: 0x0000E542
		internal void a(float A_1)
		{
			if (A_1 < 0f || A_1 > 2f)
			{
				throw new ArgumentOutOfRangeException();
			}
			this.a = A_1;
			if (this.a != null)
			{
				this.b(this.a);
			}
		}

		// Token: 0x060002A1 RID: 673 RVA: 0x00010378 File Offset: 0x0000E578
		internal CalendarFormatStyle a(CalendarFormatStyle A_1)
		{
			if (A_1 == null || (A_1.a == PredefinedStyle.None && A_1.a()))
			{
				return this;
			}
			CalendarFormatStyle calendarFormatStyle = new CalendarFormatStyle(this);
			if (A_1.a != 1f)
			{
				calendarFormatStyle.a = A_1.a;
			}
			if (!A_1.BackColor.IsEmpty)
			{
				calendarFormatStyle.a = A_1.BackColor;
			}
			if (!A_1.ForeColor.IsEmpty)
			{
				calendarFormatStyle.c = A_1.ForeColor;
			}
			if (A_1.b != -1f)
			{
				calendarFormatStyle.b = A_1.b;
			}
			if (A_1.c != -1f)
			{
				calendarFormatStyle.c = A_1.c;
			}
			if (A_1.BackColorGradient != Color.Empty)
			{
				calendarFormatStyle.b = A_1.BackColorGradient;
			}
			if (A_1.BackgrodunGradientMode != BackgroundGradientMode.Empty)
			{
				calendarFormatStyle.a = A_1.BackgrodunGradientMode;
			}
			if (A_1.a != null)
			{
				calendarFormatStyle.a = A_1.a;
			}
			else
			{
				if (A_1.a != TriState.Empty)
				{
					calendarFormatStyle.a = A_1.a;
				}
				if (A_1.b != TriState.Empty)
				{
					calendarFormatStyle.b = A_1.b;
				}
				if (A_1.d != TriState.Empty)
				{
					calendarFormatStyle.d = A_1.d;
				}
				if (A_1.c != TriState.Empty)
				{
					calendarFormatStyle.c = A_1.c;
				}
				if (calendarFormatStyle.a != null)
				{
					calendarFormatStyle.a();
				}
			}
			return calendarFormatStyle;
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x060002A2 RID: 674 RVA: 0x000104CC File Offset: 0x0000E6CC
		// (set) Token: 0x060002A3 RID: 675 RVA: 0x000104E8 File Offset: 0x0000E6E8
		[Description("The background color of this CalendarFormatStyle.")]
		public Color BackColor
		{
			get
			{
				if (this.a.IsEmpty)
				{
					return this.e;
				}
				return this.a;
			}
			set
			{
				if (value != this.a)
				{
					this.a = value;
					this.b();
				}
			}
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x060002A4 RID: 676 RVA: 0x00010505 File Offset: 0x0000E705
		// (set) Token: 0x060002A5 RID: 677 RVA: 0x00010521 File Offset: 0x0000E721
		[Description("Specifies the background color used in a linear gradient pathern.")]
		public Color BackColorGradient
		{
			get
			{
				if (this.b.IsEmpty)
				{
					return this.f;
				}
				return this.b;
			}
			set
			{
				if (value != this.b)
				{
					this.b = value;
					this.b();
				}
			}
		}

		// Token: 0x060002A6 RID: 678 RVA: 0x0001053E File Offset: 0x0000E73E
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetBackColorGradient()
		{
			this.BackColorGradient = Color.Empty;
		}

		// Token: 0x060002A7 RID: 679 RVA: 0x0001054B File Offset: 0x0000E74B
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeBackColorGradient()
		{
			return !this.b.IsEmpty;
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x060002A8 RID: 680 RVA: 0x0001055B File Offset: 0x0000E75B
		// (set) Token: 0x060002A9 RID: 681 RVA: 0x00010572 File Offset: 0x0000E772
		[Description("Specifies if a linear gradient will be applied and its direction.")]
		public BackgroundGradientMode BackgrodunGradientMode
		{
			get
			{
				if (this.a == BackgroundGradientMode.Empty)
				{
					return this.b;
				}
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
					this.b();
				}
			}
		}

		// Token: 0x060002AA RID: 682 RVA: 0x0001058A File Offset: 0x0000E78A
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeBackgrodunGradientMode()
		{
			return this.a != BackgroundGradientMode.Empty;
		}

		// Token: 0x060002AB RID: 683 RVA: 0x00010598 File Offset: 0x0000E798
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetBackgrodunGradientMode()
		{
			this.BackgrodunGradientMode = BackgroundGradientMode.Empty;
		}

		// Token: 0x060002AC RID: 684 RVA: 0x000105A1 File Offset: 0x0000E7A1
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetBackColor()
		{
			this.BackColor = Color.Empty;
		}

		// Token: 0x060002AD RID: 685 RVA: 0x000105AE File Offset: 0x0000E7AE
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeBackColor()
		{
			return !this.a.IsEmpty;
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x060002AE RID: 686 RVA: 0x000105BE File Offset: 0x0000E7BE
		// (set) Token: 0x060002AF RID: 687 RVA: 0x000105DA File Offset: 0x0000E7DA
		[Description("Specifies the foreground color of the CalendarFormatStyle.")]
		public Color ForeColor
		{
			get
			{
				if (this.c.IsEmpty)
				{
					return this.d;
				}
				return this.c;
			}
			set
			{
				if (value != this.c)
				{
					this.c = value;
					this.b();
				}
			}
		}

		// Token: 0x060002B0 RID: 688 RVA: 0x000105F7 File Offset: 0x0000E7F7
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetForeColor()
		{
			this.ForeColor = Color.Empty;
		}

		// Token: 0x060002B1 RID: 689 RVA: 0x00010604 File Offset: 0x0000E804
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeForeColor()
		{
			return !this.c.IsEmpty;
		}

		// Token: 0x060002B2 RID: 690 RVA: 0x00010614 File Offset: 0x0000E814
		internal Font a()
		{
			return this.a;
		}

		// Token: 0x060002B3 RID: 691 RVA: 0x0001061C File Offset: 0x0000E81C
		internal void a(Font A_1)
		{
			if (A_1 != this.a)
			{
				this.a = A_1;
				this.b();
			}
		}

		// Token: 0x060002B4 RID: 692 RVA: 0x00010634 File Offset: 0x0000E834
		private void b(Font A_1)
		{
			if (this.a == 1f)
			{
				this.a = A_1;
				return;
			}
			this.a = new Font(A_1.FontFamily, A_1.Size * this.a);
		}

		// Token: 0x060002B5 RID: 693 RVA: 0x0001066C File Offset: 0x0000E86C
		internal Font a(Font A_1)
		{
			if (this.a != null)
			{
				return this.a;
			}
			if (this.a != TriState.Empty || this.b != TriState.Empty || this.d != TriState.Empty || this.c != TriState.Empty)
			{
				this.a = (Font)A_1.Clone();
				this.a();
				return this.a;
			}
			if (this.a == 1f)
			{
				return A_1;
			}
			this.a = (Font)A_1.Clone();
			this.a();
			return this.a;
		}

		// Token: 0x060002B6 RID: 694 RVA: 0x000106F4 File Offset: 0x0000E8F4
		internal void a()
		{
			if (this.a != null)
			{
				string name = this.a.Name;
				float num = this.a.SizeInPoints;
				FontStyle fontStyle = FontStyle.Regular;
				bool flag;
				if (this.a == TriState.Empty)
				{
					flag = this.a.Bold;
				}
				else
				{
					flag = (this.a != TriState.False);
				}
				bool flag2;
				if (this.b == TriState.Empty)
				{
					flag2 = this.a.Italic;
				}
				else
				{
					flag2 = (this.b != TriState.False);
				}
				bool flag3;
				if (this.d == TriState.Empty)
				{
					flag3 = this.a.Strikeout;
				}
				else
				{
					flag3 = (this.d != TriState.False);
				}
				bool flag4;
				if (this.c == TriState.Empty)
				{
					flag4 = this.a.Underline;
				}
				else
				{
					flag4 = (this.c != TriState.False);
				}
				if (flag)
				{
					fontStyle |= FontStyle.Bold;
				}
				if (flag2)
				{
					fontStyle |= FontStyle.Italic;
				}
				if (flag3)
				{
					fontStyle |= FontStyle.Strikeout;
				}
				if (flag4)
				{
					fontStyle |= FontStyle.Underline;
				}
				if (this.a != 1f)
				{
					num *= this.a;
				}
				this.a.Dispose();
				this.a = null;
				this.a = new Font(name, num, fontStyle);
			}
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x060002B7 RID: 695 RVA: 0x0001081E File Offset: 0x0000EA1E
		// (set) Token: 0x060002B8 RID: 696 RVA: 0x00010828 File Offset: 0x0000EA28
		[DefaultValue(TriState.Empty)]
		[Description("Indicates whether the Font object used is bold.")]
		public TriState FontBold
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(TriState), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value != this.a)
				{
					this.a = value;
					if (this.a != null)
					{
						this.a();
					}
					this.b();
				}
			}
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x060002B9 RID: 697 RVA: 0x00010876 File Offset: 0x0000EA76
		// (set) Token: 0x060002BA RID: 698 RVA: 0x00010880 File Offset: 0x0000EA80
		[Description("Indicates whether the Font object used is italic.")]
		[DefaultValue(TriState.Empty)]
		public TriState FontItalic
		{
			get
			{
				return this.b;
			}
			set
			{
				if (!Enum.IsDefined(typeof(TriState), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value != this.b)
				{
					this.b = value;
					if (this.a != null)
					{
						this.a();
					}
					this.b();
				}
			}
		}

		// Token: 0x060002BB RID: 699 RVA: 0x000108CE File Offset: 0x0000EACE
		private Brush a(Color A_1)
		{
			return new SolidBrush(A_1);
		}

		// Token: 0x060002BC RID: 700 RVA: 0x000108D8 File Offset: 0x0000EAD8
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

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x060002BD RID: 701 RVA: 0x0001094B File Offset: 0x0000EB4B
		// (set) Token: 0x060002BE RID: 702 RVA: 0x00010954 File Offset: 0x0000EB54
		[DefaultValue(TriState.Empty)]
		[Description("Specifies whether the Font object used is underlined.")]
		public TriState FontUnderline
		{
			get
			{
				return this.c;
			}
			set
			{
				if (!Enum.IsDefined(typeof(TriState), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value != this.c)
				{
					this.c = value;
					if (this.a != null)
					{
						this.a();
					}
					this.b();
				}
			}
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x060002BF RID: 703 RVA: 0x000109A2 File Offset: 0x0000EBA2
		// (set) Token: 0x060002C0 RID: 704 RVA: 0x000109AC File Offset: 0x0000EBAC
		[DefaultValue(TriState.Empty)]
		[Description("Specifies whether the Font object used has a horizontal line through the font.")]
		public TriState FontStrikeout
		{
			get
			{
				return this.d;
			}
			set
			{
				if (!Enum.IsDefined(typeof(TriState), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value != this.d)
				{
					this.d = value;
					if (this.a != null)
					{
						this.a();
					}
					this.b();
				}
			}
		}

		// Token: 0x060002C1 RID: 705 RVA: 0x000109FA File Offset: 0x0000EBFA
		private void b()
		{
			if (this.Calendar != null)
			{
				this.Calendar.Invalidate();
			}
		}

		// Token: 0x060002C2 RID: 706 RVA: 0x00010A10 File Offset: 0x0000EC10
		internal void c()
		{
			if (this.a != null)
			{
				this.a.Dispose();
				this.a = null;
			}
			if (this.b != null)
			{
				this.b.Dispose();
				this.b = null;
			}
			if (this.a != null)
			{
				this.a.Dispose();
				this.a = null;
			}
		}

		// Token: 0x060002C3 RID: 707 RVA: 0x00010A6B File Offset: 0x0000EC6B
		private bool b()
		{
			return this.BackgrodunGradientMode != BackgroundGradientMode.Empty && this.BackgrodunGradientMode != BackgroundGradientMode.Solid;
		}

		// Token: 0x060002C4 RID: 708 RVA: 0x00010A84 File Offset: 0x0000EC84
		internal Brush a(Rectangle A_1)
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
					this.a = this.a(this.a(255, this.a(), this.BackColor, this.b()), this.a(255, this.a(), this.BackColorGradient, this.c()), A_1, this.BackgrodunGradientMode);
				}
				else if (this.b() != 0f && !this.BackColor.IsEmpty)
				{
					this.a = this.a(this.a(255, this.a(), this.BackColor, this.b()));
				}
				else
				{
					this.a = this.a(this.BackColor);
				}
			}
			return this.a;
		}

		// Token: 0x060002C5 RID: 709 RVA: 0x00010B8C File Offset: 0x0000ED8C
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

		// Token: 0x060002C6 RID: 710 RVA: 0x00010C1D File Offset: 0x0000EE1D
		internal int a()
		{
			return 255;
		}

		// Token: 0x060002C7 RID: 711 RVA: 0x00010C24 File Offset: 0x0000EE24
		internal Brush b(Color A_1)
		{
			if (this.b == null)
			{
				if (this.ForeColor != Color.Empty)
				{
					this.b = new SolidBrush(this.ForeColor);
				}
				else
				{
					this.b = new SolidBrush(A_1);
				}
			}
			return this.b;
		}

		// Token: 0x060002C8 RID: 712 RVA: 0x00010C70 File Offset: 0x0000EE70
		internal PredefinedStyle a()
		{
			return this.a;
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x060002C9 RID: 713 RVA: 0x00010C78 File Offset: 0x0000EE78
		// (set) Token: 0x060002CA RID: 714 RVA: 0x00010C80 File Offset: 0x0000EE80
		[Description("Indicates the percentage of the BlendColor to blend with the BackColor.")]
		[DefaultValue(-1f)]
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
					this.b();
				}
			}
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x060002CB RID: 715 RVA: 0x00010CB6 File Offset: 0x0000EEB6
		// (set) Token: 0x060002CC RID: 716 RVA: 0x00010CBE File Offset: 0x0000EEBE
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
					this.b();
				}
			}
		}

		// Token: 0x060002CD RID: 717 RVA: 0x00010CF4 File Offset: 0x0000EEF4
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
			if (this.a != null && this.a is ControlStyle)
			{
				ControlStyle controlStyle = this.a as ControlStyle;
				if (controlStyle.a() != VisualStyle.Office2003 && controlStyle.a() != VisualStyle.VS2005 && controlStyle.b())
				{
					if (this.a == PredefinedStyle.Hot)
					{
						return controlStyle.HoverBlend;
					}
					if (this.a == PredefinedStyle.Pressed || this.a == PredefinedStyle.Selected)
					{
						return controlStyle.HoverSelectedBlend;
					}
				}
			}
			return 0f;
		}

		// Token: 0x060002CE RID: 718 RVA: 0x00010D92 File Offset: 0x0000EF92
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

		// Token: 0x060002CF RID: 719 RVA: 0x00010DC1 File Offset: 0x0000EFC1
		internal Color a()
		{
			if (this.Calendar != null)
			{
				return this.Calendar.BlendColor;
			}
			if (this.a() != null)
			{
				return this.a().HoverBlendColor;
			}
			return SystemColors.Window;
		}

		// Token: 0x060002D0 RID: 720 RVA: 0x00010DF0 File Offset: 0x0000EFF0
		internal Color b()
		{
			if (this.BackColor.IsEmpty && this.b() == 0f)
			{
				return this.BackColor;
			}
			return this.a(this.a(), this.a(), this.BackColor, this.b());
		}

		// Token: 0x060002D1 RID: 721 RVA: 0x00010E41 File Offset: 0x0000F041
		private ControlStyle a()
		{
			if (this.a != null && this.a is ControlStyle)
			{
				return this.a as ControlStyle;
			}
			return null;
		}

		// Token: 0x060002D2 RID: 722 RVA: 0x00010E68 File Offset: 0x0000F068
		internal void a(VisualStyle A_1, JanusColorScheme A_2, Office2007ControlRenderer A_3)
		{
			Color a_;
			Color a_2;
			Color color;
			Color color2;
			Color color3;
			if (A_2 != null)
			{
				a_ = A_2.ControlColor;
				a_2 = A_2.WindowColor;
				color = A_2.HighlightColor;
				color2 = A_2.HighlightTextColor;
				color3 = A_2.GrayTextColor;
			}
			else
			{
				a_ = SystemColors.Control;
				a_2 = SystemColors.Window;
				color = SystemColors.Highlight;
				color2 = SystemColors.HighlightText;
				color3 = SystemColors.GrayText;
			}
			this.d = Color.Empty;
			this.e = Color.Empty;
			this.f = Color.Empty;
			this.b = BackgroundGradientMode.Empty;
			if (A_1 == VisualStyle.Office2007)
			{
				if (A_3 != null)
				{
					if (this.a == PredefinedStyle.Selected)
					{
						this.e = Color.FromArgb(41, 76, 122);
						this.d = Color.FromArgb(255, 255, 255);
						return;
					}
					if (this.a == PredefinedStyle.Trailing)
					{
						this.d = Color.FromArgb(141, 141, 141);
						return;
					}
				}
			}
			else if (A_1 == VisualStyle.Office2003 || A_1 == VisualStyle.VS2005)
			{
				switch (this.a)
				{
				case PredefinedStyle.Header:
				case PredefinedStyle.Button:
					this.e = JNSN.a(a_, a_2, 0.25f);
					this.f = a_;
					this.b = BackgroundGradientMode.Vertical;
					return;
				case PredefinedStyle.Selected:
				case PredefinedStyle.Pressed:
					this.e = JNSN.a(color, a_2, 0.5f);
					this.b = BackgroundGradientMode.Solid;
					this.d = color2;
					return;
				case PredefinedStyle.Trailing:
					this.d = color3;
					return;
				case PredefinedStyle.Hot:
				{
					Color a_3 = JNSN.a(a_, color, 0.1f);
					Color color4 = JNSN.a(a_3, a_2, 0.33f);
					float num = (float)(color4.R + color4.G + color4.B) / 3f / 255f;
					if (num >= 0.85f)
					{
						float num2 = num - 0.45f;
						this.e = JNSN.a(JNSN.a(a_3, Color.Black, 1f - num2), a_2, 0.33f);
					}
					else
					{
						this.e = color4;
					}
					this.b = BackgroundGradientMode.Solid;
					return;
				}
				default:
					return;
				}
			}
			else
			{
				switch (this.a)
				{
				case PredefinedStyle.Header:
				case PredefinedStyle.Button:
					if (this.a() != null)
					{
						this.e = this.a().ControlColor;
						return;
					}
					this.e = a_;
					return;
				case PredefinedStyle.Selected:
				case PredefinedStyle.Pressed:
					if (this.a() != null)
					{
						this.e = this.a().HoverBaseColor;
					}
					else
					{
						this.e = color;
					}
					this.b = BackgroundGradientMode.Solid;
					this.d = color2;
					return;
				case PredefinedStyle.Trailing:
					this.d = color3;
					break;
				case PredefinedStyle.Hot:
					if (this.a() != null)
					{
						this.e = this.a().HoverBaseColor;
					}
					else
					{
						this.e = color;
					}
					this.b = BackgroundGradientMode.Solid;
					return;
				default:
					return;
				}
			}
		}

		// Token: 0x04000136 RID: 310
		internal JNSC a;

		// Token: 0x04000137 RID: 311
		private float a;

		// Token: 0x04000138 RID: 312
		private Color a;

		// Token: 0x04000139 RID: 313
		private Color b;

		// Token: 0x0400013A RID: 314
		private BackgroundGradientMode a;

		// Token: 0x0400013B RID: 315
		private Color c;

		// Token: 0x0400013C RID: 316
		private Font a;

		// Token: 0x0400013D RID: 317
		internal TriState a;

		// Token: 0x0400013E RID: 318
		private TriState b;

		// Token: 0x0400013F RID: 319
		private TriState c;

		// Token: 0x04000140 RID: 320
		private TriState d;

		// Token: 0x04000141 RID: 321
		private Brush a;

		// Token: 0x04000142 RID: 322
		private Brush b;

		// Token: 0x04000143 RID: 323
		private PredefinedStyle a;

		// Token: 0x04000144 RID: 324
		private float b;

		// Token: 0x04000145 RID: 325
		private float c;

		// Token: 0x04000146 RID: 326
		private Color d;

		// Token: 0x04000147 RID: 327
		private Color e;

		// Token: 0x04000148 RID: 328
		private Color f;

		// Token: 0x04000149 RID: 329
		private BackgroundGradientMode b;
	}
}
