using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using Janus.Windows.Common;

namespace Janus.Windows.CalendarCombo
{
	// Token: 0x02000021 RID: 33
	[TypeConverter("System.ComponentModel.ExpandableObjectConverter")]
	public class ControlStyle : JNSC
	{
		// Token: 0x060002F9 RID: 761 RVA: 0x000117D0 File Offset: 0x0000F9D0
		internal ControlStyle(JNSI owner)
		{
			this.a = owner;
		}

		// Token: 0x060002FA RID: 762 RVA: 0x00011840 File Offset: 0x0000FA40
		internal void a()
		{
			if (this.a != null)
			{
				this.a.Dispose();
				this.a = null;
			}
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
			this.FormatStyle.c();
			this.HotFormatStyle.c();
			this.PressedFormatStyle.c();
		}

		// Token: 0x060002FB RID: 763 RVA: 0x000118BC File Offset: 0x0000FABC
		private void b()
		{
			if (this.a != null)
			{
				this.a.OnControlStyleChanged();
			}
		}

		// Token: 0x060002FC RID: 764 RVA: 0x000118D4 File Offset: 0x0000FAD4
		internal bool a()
		{
			return this.a != ButtonAppearance.Regular || this.a != 0.667f || this.b != 0.5f || this.ShouldSerializeControlColor() || this.ShouldSerializeControlTextColor() || this.ShouldSerializeHoverBaseColor() || this.ShouldSerializeHoverBlendColor();
		}

		// Token: 0x060002FD RID: 765 RVA: 0x00011929 File Offset: 0x0000FB29
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Reset()
		{
			this.a = ButtonAppearance.Regular;
			this.a = 0.667f;
			this.b = 0.5f;
			this.ResetControlColor();
			this.ResetControlTextColor();
			this.ResetHoverBaseColor();
			this.ResetHoverBlendColor();
		}

		// Token: 0x060002FE RID: 766 RVA: 0x00011960 File Offset: 0x0000FB60
		internal VisualStyle a()
		{
			if (this.a != null)
			{
				if (this.a.VisualStyle == VisualStyle.Standard)
				{
					return VisualStyle.Standard;
				}
				return VisualStyle.Office2003;
			}
			else
			{
				if (this.a == VisualStyle.Default && this.a != null && this.a.CalendarCombo != null)
				{
					return this.a.CalendarCombo.VisualStyle;
				}
				return this.a;
			}
		}

		// Token: 0x060002FF RID: 767 RVA: 0x000119BA File Offset: 0x0000FBBA
		internal void a(VisualStyle A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				this.c();
			}
		}

		// Token: 0x06000300 RID: 768 RVA: 0x000119D2 File Offset: 0x0000FBD2
		internal void a(JanusColorScheme A_1)
		{
			this.a = A_1;
			this.d();
			this.e();
			this.c();
		}

		// Token: 0x06000301 RID: 769 RVA: 0x000119F0 File Offset: 0x0000FBF0
		internal void c()
		{
			this.FormatStyle.a(this.a(), this.a, null);
			this.HotFormatStyle.a(this.a(), this.a, null);
			this.PressedFormatStyle.a(this.a(), this.a, null);
		}

		// Token: 0x06000302 RID: 770 RVA: 0x00011A45 File Offset: 0x0000FC45
		internal ButtonAppearance a()
		{
			if (this.a() == VisualStyle.Office2003 || this.a() == VisualStyle.VS2005)
			{
				return ButtonAppearance.FlatBorderless;
			}
			return this.ButtonAppearance;
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x06000303 RID: 771 RVA: 0x00011A61 File Offset: 0x0000FC61
		// (set) Token: 0x06000304 RID: 772 RVA: 0x00011A69 File Offset: 0x0000FC69
		[DefaultValue(ButtonAppearance.Light3D)]
		[Description("Determines the appearance of the buttons in the CalendarCombo and drop-down Calendar controls.")]
		public ButtonAppearance ButtonAppearance
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(ButtonAppearance), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value != this.a)
				{
					this.a = value;
					this.b();
				}
			}
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x06000305 RID: 773 RVA: 0x00011A9E File Offset: 0x0000FC9E
		// (set) Token: 0x06000306 RID: 774 RVA: 0x00011ACD File Offset: 0x0000FCCD
		[Description("Specifies the background color of the buttons in the CalendarCombo and drop-down Calendar controls.")]
		public Color ControlColor
		{
			get
			{
				if (!this.a.IsEmpty)
				{
					return this.a;
				}
				if (this.a != null)
				{
					return this.a.ControlColor;
				}
				return SystemColors.Control;
			}
			set
			{
				if (value != this.a)
				{
					this.a = value;
					this.e();
				}
			}
		}

		// Token: 0x06000307 RID: 775 RVA: 0x00011AEA File Offset: 0x0000FCEA
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetControlColor()
		{
			this.ControlColor = Color.Empty;
		}

		// Token: 0x06000308 RID: 776 RVA: 0x00011AF7 File Offset: 0x0000FCF7
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeControlColor()
		{
			return !this.a.IsEmpty;
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x06000309 RID: 777 RVA: 0x00011B07 File Offset: 0x0000FD07
		// (set) Token: 0x0600030A RID: 778 RVA: 0x00011B36 File Offset: 0x0000FD36
		[Description("Specifies the foreground color of the buttons in the CalendarCombo and drop-down Calendar controls.")]
		public Color ControlTextColor
		{
			get
			{
				if (!this.b.IsEmpty)
				{
					return this.b;
				}
				if (this.a != null)
				{
					return this.a.ControlTextColor;
				}
				return SystemColors.ControlText;
			}
			set
			{
				if (this.b != value)
				{
					this.b = value;
					this.d();
				}
			}
		}

		// Token: 0x0600030B RID: 779 RVA: 0x00011B53 File Offset: 0x0000FD53
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetControlTextColor()
		{
			this.ControlTextColor = Color.Empty;
		}

		// Token: 0x0600030C RID: 780 RVA: 0x00011B60 File Offset: 0x0000FD60
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeControlTextColor()
		{
			return !this.b.IsEmpty;
		}

		// Token: 0x0600030D RID: 781 RVA: 0x00011B70 File Offset: 0x0000FD70
		internal Color a()
		{
			return this.c;
		}

		// Token: 0x0600030E RID: 782 RVA: 0x00011B78 File Offset: 0x0000FD78
		internal void a(Color A_1)
		{
			if (this.c != A_1)
			{
				this.c = A_1;
			}
		}

		// Token: 0x0600030F RID: 783 RVA: 0x00011B8F File Offset: 0x0000FD8F
		private void d()
		{
			if (this.a != null)
			{
				this.a.Dispose();
				this.a = null;
			}
			if (this.a != null)
			{
				this.a.Dispose();
				this.a = null;
			}
			this.b();
		}

		// Token: 0x06000310 RID: 784 RVA: 0x00011BCB File Offset: 0x0000FDCB
		internal Brush a()
		{
			if (this.a == null)
			{
				this.a = new SolidBrush(this.ControlTextColor);
			}
			return this.a;
		}

		// Token: 0x06000311 RID: 785 RVA: 0x00011BEC File Offset: 0x0000FDEC
		internal Pen a()
		{
			if (this.a == null)
			{
				this.a = new Pen(this.ControlTextColor);
			}
			return this.a;
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x06000312 RID: 786 RVA: 0x00011C0D File Offset: 0x0000FE0D
		// (set) Token: 0x06000313 RID: 787 RVA: 0x00011C3C File Offset: 0x0000FE3C
		[Description("The color that will be blended with the HoverBlendColor when a flat apperance is used.")]
		public Color HoverBaseColor
		{
			get
			{
				if (!this.d.IsEmpty)
				{
					return this.d;
				}
				if (this.a != null)
				{
					return this.a.HighlightColor;
				}
				return SystemColors.Highlight;
			}
			set
			{
				if (this.d != value)
				{
					this.d = value;
					this.e();
				}
			}
		}

		// Token: 0x06000314 RID: 788 RVA: 0x00011C59 File Offset: 0x0000FE59
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetHoverBaseColor()
		{
			this.HoverBaseColor = Color.Empty;
		}

		// Token: 0x06000315 RID: 789 RVA: 0x00011C66 File Offset: 0x0000FE66
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeHoverBaseColor()
		{
			return !this.d.IsEmpty;
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x06000316 RID: 790 RVA: 0x00011C76 File Offset: 0x0000FE76
		// (set) Token: 0x06000317 RID: 791 RVA: 0x00011CA5 File Offset: 0x0000FEA5
		[Description("The color that will be blended with the HoverBaseColor when a flat appearance is used.")]
		public Color HoverBlendColor
		{
			get
			{
				if (!this.e.IsEmpty)
				{
					return this.e;
				}
				if (this.a != null)
				{
					return this.a.WindowColor;
				}
				return SystemColors.Window;
			}
			set
			{
				if (!this.e.Equals(value))
				{
					this.e = value;
					this.e();
				}
			}
		}

		// Token: 0x06000318 RID: 792 RVA: 0x00011CCD File Offset: 0x0000FECD
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetHoverBlendColor()
		{
			this.HoverBlendColor = Color.Empty;
		}

		// Token: 0x06000319 RID: 793 RVA: 0x00011CDA File Offset: 0x0000FEDA
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeHoverBlendColor()
		{
			return !this.e.IsEmpty;
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x0600031A RID: 794 RVA: 0x00011CEA File Offset: 0x0000FEEA
		// (set) Token: 0x0600031B RID: 795 RVA: 0x00011CF4 File Offset: 0x0000FEF4
		[DefaultValue(0.667f)]
		[Description("Indicates the percentage of the HoverBlendColor to blend whit the HoverBaseColor.")]
		public float HoverBlend
		{
			get
			{
				return this.a;
			}
			set
			{
				if (value < 0f || value > 1f)
				{
					throw new ArgumentOutOfRangeException(global::a.a("ᓟᓊᓕᓞᓎ"), global::a.a("ᒱᓘᓟᓎᓛᒫᓕᓎᓗᓍᒉᓙᓛᓘᓙᓎᓛᓝᓢᒉᓟᓊᓕᓞᓎᒉᓖᓞᓜᓝᒉᓋᓎᒉᓋᓎᓝᓠᓎᓎᓗᒉᒙᒉᓊᓗᓍᒉᒚ"));
				}
				if (this.a != value)
				{
					this.a = value;
					this.e();
				}
			}
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x0600031C RID: 796 RVA: 0x00011D41 File Offset: 0x0000FF41
		// (set) Token: 0x0600031D RID: 797 RVA: 0x00011D4C File Offset: 0x0000FF4C
		[DefaultValue(0.5f)]
		[Description("The percentage of the HoverBlendColor to blend with the HoverBaseColor when the mouse is captured by the button.")]
		public float HoverSelectedBlend
		{
			get
			{
				return this.b;
			}
			set
			{
				if (value < 0f || value > 1f)
				{
					throw new ArgumentOutOfRangeException(global::a.a("ᓟᓊᓕᓞᓎ"), global::a.a("ᒱᓘᓟᓎᓛᒼᓎᓕᓎᓌᓝᓎᓍᒫᓕᓎᓗᓍᒉᓙᓛᓘᓙᓎᓛᓝᓢᒉᓟᓊᓕᓞᓎᒉᓖᓞᓜᓝᒉᓋᓎᒉᓋᓎᓝᓠᓎᓎᓗᒉᒙᒉᓊᓗᓍᒉᒚ"));
				}
				if (this.b != value)
				{
					this.b = value;
					this.e();
				}
			}
		}

		// Token: 0x0600031E RID: 798 RVA: 0x00011D99 File Offset: 0x0000FF99
		internal Pen b()
		{
			if (this.b == null)
			{
				this.b = new Pen(this.HoverBaseColor);
			}
			return this.b;
		}

		// Token: 0x0600031F RID: 799 RVA: 0x00011DBC File Offset: 0x0000FFBC
		private void e()
		{
			if (this.a() != VisualStyle.Office2003 && this.a() != VisualStyle.VS2005 && this.a() != VisualStyle.Office2007)
			{
				this.PressedFormatStyle.a(this.a(), this.a, null);
				this.HotFormatStyle.a(this.a(), this.a, null);
				this.FormatStyle.a(this.a(), this.a, null);
			}
			if (this.b != null)
			{
				this.b.Dispose();
				this.b = null;
			}
			this.b();
		}

		// Token: 0x06000320 RID: 800 RVA: 0x00011E4C File Offset: 0x0001004C
		internal Rectangle a(Graphics A_1, Rectangle A_2, bool A_3, bool A_4, bool A_5)
		{
			Brush brush = null;
			Pen a_ = null;
			if (this.b())
			{
				if (A_4)
				{
					brush = this.PressedFormatStyle.a(A_2);
					a_ = this.b();
				}
				else if (A_3)
				{
					a_ = this.b();
					brush = this.HotFormatStyle.a(A_2);
				}
				if (brush == null)
				{
					brush = this.FormatStyle.a(A_2);
				}
			}
			else if (A_5)
			{
				brush = new LinearGradientBrush(A_2, this.FormatStyle.BackColor, this.FormatStyle.BackColorGradient, LinearGradientMode.Vertical);
				Blend blend = new Blend(4);
				blend.Positions = new float[]
				{
					0f,
					0.53f,
					0.53f,
					1f
				};
				blend.Factors = new float[]
				{
					0f,
					0.3f,
					0.35f,
					1f
				};
				((LinearGradientBrush)brush).Blend = blend;
			}
			else
			{
				brush = this.FormatStyle.a(A_2);
			}
			return this.a(A_1, A_2, A_3, A_4, brush, a_);
		}

		// Token: 0x06000321 RID: 801 RVA: 0x00011F2C File Offset: 0x0001012C
		internal Rectangle a(Graphics A_1, Rectangle A_2, bool A_3, bool A_4, Brush A_5, Pen A_6)
		{
			if (A_6 == null)
			{
				if (this.a != null)
				{
					A_6 = this.a.FlatBorderPen;
				}
				else
				{
					A_6 = SystemPens.ControlDark;
				}
			}
			this.a();
			if (A_4)
			{
				switch (this.a())
				{
				case ButtonAppearance.Regular:
					A_2 = JNSN.a(A_1, this, A_2, BorderStyle.Sunken);
					break;
				case ButtonAppearance.Light3D:
				case ButtonAppearance.PopUp:
					A_2 = JNSN.a(A_1, this, A_2, BorderStyle.SunkenLight3D);
					break;
				case ButtonAppearance.Flat:
				case ButtonAppearance.FlatBorderless:
					A_2 = JNSN.a(A_1, A_6, A_2);
					break;
				}
			}
			else
			{
				switch (this.a())
				{
				case ButtonAppearance.Regular:
					A_2 = JNSN.a(A_1, this, A_2, BorderStyle.Raised);
					break;
				case ButtonAppearance.Light3D:
					A_2 = JNSN.a(A_1, this, A_2, BorderStyle.RaisedLight3D);
					break;
				case ButtonAppearance.Flat:
					A_2 = JNSN.a(A_1, A_6, A_2);
					break;
				case ButtonAppearance.FlatBorderless:
					if (A_3)
					{
						A_2 = JNSN.a(A_1, A_6, A_2);
					}
					break;
				case ButtonAppearance.PopUp:
					if (A_3)
					{
						A_2 = JNSN.a(A_1, this, A_2, BorderStyle.RaisedLight3D);
					}
					else
					{
						A_2 = JNSN.a(A_1, A_6, A_2);
					}
					break;
				}
			}
			if (A_5 != null)
			{
				A_1.FillRectangle(A_5, A_2);
			}
			return A_2;
		}

		// Token: 0x06000322 RID: 802 RVA: 0x0001203C File Offset: 0x0001023C
		internal void a(Graphics A_1, Rectangle A_2, int A_3, bool A_4, bool A_5, bool A_6)
		{
			if (A_4 && !this.b())
			{
				A_2.Offset(1, 1);
			}
			int num = A_2.Width;
			if (A_2.Height < A_2.Width)
			{
				num = A_2.Height;
			}
			if (num < 11 || this.b())
			{
				num = 11;
			}
			if (A_6)
			{
				JNSN.a(A_1, num, A_2, A_3, this.a());
				return;
			}
			if (this.b())
			{
				JNSN.a(A_1, num, A_2, A_3, SystemPens.ControlDark);
				return;
			}
			A_2.Offset(1, 1);
			JNSN.a(A_1, num, A_2, A_3, SystemPens.ControlLightLight);
			A_2.Offset(-1, -1);
			JNSN.a(A_1, num, A_2, A_3, SystemPens.ControlDark);
		}

		// Token: 0x06000323 RID: 803 RVA: 0x000120E7 File Offset: 0x000102E7
		internal bool b()
		{
			return this.a() == ButtonAppearance.Flat || this.a() == ButtonAppearance.FlatBorderless;
		}

		// Token: 0x06000324 RID: 804 RVA: 0x000120FE File Offset: 0x000102FE
		internal bool c()
		{
			return this.a() == ButtonAppearance.Flat || this.a() == ButtonAppearance.FlatBorderless || this.a == ButtonAppearance.PopUp;
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x06000325 RID: 805 RVA: 0x0001211E File Offset: 0x0001031E
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("Represent the format style used to draw the buttons in the control.")]
		public CalendarFormatStyle FormatStyle
		{
			get
			{
				if (this.a == null)
				{
					this.a = new CalendarFormatStyle(this, PredefinedStyle.Button);
				}
				return this.a;
			}
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x06000326 RID: 806 RVA: 0x0001213B File Offset: 0x0001033B
		[Description("Represent the format style used to draw the buttons in the control when the mouse is over them.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public CalendarFormatStyle HotFormatStyle
		{
			get
			{
				if (this.b == null)
				{
					this.b = new CalendarFormatStyle(this, PredefinedStyle.Hot);
				}
				return this.b;
			}
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x06000327 RID: 807 RVA: 0x00012158 File Offset: 0x00010358
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("Represent the format style used to draw the buttons in the control when they are pressed.")]
		public CalendarFormatStyle PressedFormatStyle
		{
			get
			{
				if (this.c == null)
				{
					this.c = new CalendarFormatStyle(this, PredefinedStyle.Pressed);
				}
				return this.c;
			}
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x06000328 RID: 808 RVA: 0x00012175 File Offset: 0x00010375
		Calendar JNSC.Calendar
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06000329 RID: 809 RVA: 0x00012178 File Offset: 0x00010378
		void JNSC.Invalidate()
		{
			this.b();
		}

		// Token: 0x04000154 RID: 340
		internal const float _Deleted;

		// Token: 0x04000155 RID: 341
		internal const float $FD$83;

		// Token: 0x04000156 RID: 342
		private JanusColorScheme a;

		// Token: 0x04000157 RID: 343
		internal JNSI a;

		// Token: 0x04000158 RID: 344
		private VisualStyle a;

		// Token: 0x04000159 RID: 345
		private ButtonAppearance a = ButtonAppearance.Light3D;

		// Token: 0x0400015A RID: 346
		private Color a = Color.Empty;

		// Token: 0x0400015B RID: 347
		private Color b = Color.Empty;

		// Token: 0x0400015C RID: 348
		private Color c = Color.Empty;

		// Token: 0x0400015D RID: 349
		private Brush a;

		// Token: 0x0400015E RID: 350
		private Pen a;

		// Token: 0x0400015F RID: 351
		private Color d = Color.Empty;

		// Token: 0x04000160 RID: 352
		private Color e = Color.Empty;

		// Token: 0x04000161 RID: 353
		private float a = 0.667f;

		// Token: 0x04000162 RID: 354
		private float b = 0.5f;

		// Token: 0x04000163 RID: 355
		private Pen b;

		// Token: 0x04000164 RID: 356
		private CalendarFormatStyle a;

		// Token: 0x04000165 RID: 357
		private CalendarFormatStyle b;

		// Token: 0x04000166 RID: 358
		private CalendarFormatStyle c;
	}
}
