using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Security;
using System.Security.Permissions;
using System.Windows.Forms;
using Janus.Windows.Common;
using Janus.Windows.GridEX.Design;
using Janus.Windows.GridEX.Internal;

namespace Janus.Windows.GridEX.EditControls
{
	// Token: 0x02000013 RID: 19
	[LicenseProvider(typeof(GridEXLicenseProvider))]
	[ToolboxItem(false)]
	[Designer(typeof(EditBaseDesigner))]
	[UIPermission(SecurityAction.InheritanceDemand, Window = UIPermissionWindow.AllWindows)]
	public class EditBase : ContainerControl, JNSB, ITextBoxOwner, ISupportVisualStyles, IRibbonEditControl
	{
		// Token: 0x0600070F RID: 1807 RVA: 0x0004096C File Offset: 0x0003EB6C
		public EditBase()
		{
			if (Assembly.GetCallingAssembly() != base.GetType().Assembly)
			{
				this.b();
			}
			this.a();
			this.a = new JNSDJ[2];
			this.c();
			base.SetStyle(ControlStyles.StandardDoubleClick, false);
			base.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
			base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
			base.SetStyle(ControlStyles.CacheText, true);
		}

		// Token: 0x06000710 RID: 1808 RVA: 0x000409EC File Offset: 0x0003EBEC
		private void a()
		{
			this.a = CharacterCasing.Normal;
			this.n = true;
			this.f = 32767;
			this.a = ControlThemedAreas.All;
			this.a = VisualStyle.Standard;
			this.f = true;
			this.a = BorderStyle.Sunken;
			this.p = true;
			this.d = -1;
			this.c = global::a.a("");
			this.a = new Size(0, 0);
			this.a = EditButtonStyle.NoButton;
			this.b = global::a.a("");
			this.h = true;
			this.i = true;
			this.b = -1;
			this.a = HoverMode.None;
			this.a = ImageHorizontalAlignment.BeforeText;
			this.c = -1;
			this.a = global::a.a("");
			this.a = ImageVerticalAlignment.Center;
			this.a = -1;
			this.q = true;
			this.a = TextAlignment.Empty;
			this.l = true;
			this.k = true;
			VisualStyleManager.Office2007DefaultChanged += this.a;
		}

		// Token: 0x06000711 RID: 1809 RVA: 0x00040AE6 File Offset: 0x0003ECE6
		private void a(object A_1, EventArgs A_2)
		{
			this.OnColorSchemeChanged();
		}

		// Token: 0x06000712 RID: 1810 RVA: 0x00040AEE File Offset: 0x0003ECEE
		internal void b()
		{
			this.a = JNSDI.a(this);
		}

		// Token: 0x06000713 RID: 1811 RVA: 0x00040AFC File Offset: 0x0003ECFC
		protected override void OnCreateControl()
		{
			base.OnCreateControl();
			this.n();
		}

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x06000714 RID: 1812 RVA: 0x00040B0A File Offset: 0x0003ED0A
		protected override Size DefaultSize
		{
			get
			{
				return new Size(100, 20);
			}
		}

		// Token: 0x06000715 RID: 1813 RVA: 0x00040B18 File Offset: 0x0003ED18
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				if (this.a != null)
				{
					this.a.Dispose();
					this.a = null;
				}
				if (this.a != null)
				{
					this.a.b(new EventHandler(this.b));
					this.a.b();
					this.a = null;
				}
				this.VisualStyleManager = null;
				VisualStyleManager.Office2007DefaultChanged -= this.a;
				base.Events.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000716 RID: 1814 RVA: 0x00040BA0 File Offset: 0x0003EDA0
		private void c()
		{
			this.a = new ControlStyle(this);
			this.a = EditButtonType.SingleButton;
			this.a.a(new EventHandler(this.b));
			this.BackColor = SystemColors.Window;
			this.ForeColor = SystemColors.WindowText;
			this.a = SystemColors.Control;
			this.b = SystemColors.GrayText;
			this.EditControl = this.DefaultEditControl;
		}

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x06000717 RID: 1815 RVA: 0x00040C0F File Offset: 0x0003EE0F
		// (set) Token: 0x06000718 RID: 1816 RVA: 0x00040C17 File Offset: 0x0003EE17
		protected bool TreatControlAreaAsButton
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x06000719 RID: 1817 RVA: 0x00040C20 File Offset: 0x0003EE20
		// (set) Token: 0x0600071A RID: 1818 RVA: 0x00040C23 File Offset: 0x0003EE23
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override Image BackgroundImage
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x0600071B RID: 1819 RVA: 0x00040C25 File Offset: 0x0003EE25
		// (set) Token: 0x0600071C RID: 1820 RVA: 0x00040C49 File Offset: 0x0003EE49
		public new virtual Color BackColor
		{
			get
			{
				if (this.y() == null || this.ShouldSerializeBackColor())
				{
					return base.BackColor;
				}
				return this.y().WindowColor;
			}
			set
			{
				base.BackColor = value;
			}
		}

		// Token: 0x0600071D RID: 1821 RVA: 0x00040C52 File Offset: 0x0003EE52
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeBackColor()
		{
			return base.BackColor != SystemColors.Window;
		}

		// Token: 0x0600071E RID: 1822 RVA: 0x00040C64 File Offset: 0x0003EE64
		public new void ResetBackColor()
		{
			if (this.r)
			{
				JNSDD jnsdd = this.a.a(GridStyleArea.EditControls);
				if (jnsdd.a() != null)
				{
					this.BackColor = jnsdd.a().BackgroundRibbonEditColor;
					return;
				}
			}
			this.BackColor = SystemColors.Window;
		}

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x0600071F RID: 1823 RVA: 0x00040CAB File Offset: 0x0003EEAB
		// (set) Token: 0x06000720 RID: 1824 RVA: 0x00040CCF File Offset: 0x0003EECF
		public new Color ForeColor
		{
			get
			{
				if (this.y() == null || this.ShouldSerializeForeColor())
				{
					return base.ForeColor;
				}
				return this.y().WindowTextColor;
			}
			set
			{
				base.ForeColor = value;
			}
		}

		// Token: 0x06000721 RID: 1825 RVA: 0x00040CD8 File Offset: 0x0003EED8
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeForeColor()
		{
			return base.ForeColor != SystemColors.WindowText;
		}

		// Token: 0x06000722 RID: 1826 RVA: 0x00040CEA File Offset: 0x0003EEEA
		public new void ResetForeColor()
		{
			this.ForeColor = SystemColors.WindowText;
		}

		// Token: 0x06000723 RID: 1827 RVA: 0x00040CF7 File Offset: 0x0003EEF7
		private void b(object A_1, EventArgs A_2)
		{
			((JNSB)this).OnControlStyleChanged();
		}

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x06000724 RID: 1828 RVA: 0x00040CFF File Offset: 0x0003EEFF
		// (set) Token: 0x06000725 RID: 1829 RVA: 0x00040D20 File Offset: 0x0003EF20
		[Description("Specifies the visual style the control uses to draw itself.")]
		[Localizable(false)]
		public VisualStyle VisualStyle
		{
			get
			{
				if (this.y() == null)
				{
					return this.a;
				}
				return JNSDI.a(this.y().VisualStyle);
			}
			set
			{
				if (!Enum.IsDefined(typeof(VisualStyle), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value == VisualStyle.Default)
				{
					value = VisualStyle.Standard;
				}
				if (this.a != value)
				{
					this.a = value;
					this.OnThemedAreasChanged(EventArgs.Empty);
					this.a.a().b();
					this.n();
				}
			}
		}

		// Token: 0x06000726 RID: 1830 RVA: 0x00040D81 File Offset: 0x0003EF81
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeVisualStyle()
		{
			return this.a != VisualStyle.Standard;
		}

		// Token: 0x06000727 RID: 1831 RVA: 0x00040D8F File Offset: 0x0003EF8F
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetVisualStyle()
		{
			this.VisualStyle = VisualStyle.Standard;
		}

		// Token: 0x06000728 RID: 1832 RVA: 0x00040D98 File Offset: 0x0003EF98
		protected override void OnPaint(PaintEventArgs e)
		{
			bool flag = false;
			JNSDD jnsdd = this.a.a().d();
			if (!base.Enabled)
			{
				Brush brush;
				if (jnsdd.a() != null)
				{
					brush = new SolidBrush(jnsdd.a().DisabledBackgroundColor);
				}
				else
				{
					brush = new SolidBrush(this.DisabledBackColor);
				}
				e.Graphics.FillRectangle(brush, base.ClientRectangle);
				brush.Dispose();
			}
			else
			{
				Brush brush2 = new SolidBrush(this.BackColor);
				e.Graphics.FillRectangle(brush2, base.ClientRectangle);
				brush2.Dispose();
				if (this.a == null && this.q())
				{
					Rectangle clientRectangle = base.ClientRectangle;
					clientRectangle.Inflate(-2, -2);
					e.Graphics.FillRectangle(SystemBrushes.Highlight, clientRectangle);
					flag = true;
				}
			}
			Brush brush3;
			if (base.Enabled)
			{
				if (flag)
				{
					brush3 = new SolidBrush(SystemColors.HighlightText);
				}
				else
				{
					brush3 = new SolidBrush(this.ForeColor);
				}
			}
			else if (jnsdd.a() != null)
			{
				brush3 = new SolidBrush(jnsdd.a().DisabledForegroundColor);
			}
			else
			{
				brush3 = new SolidBrush(this.DisabledForeColor);
			}
			if (this.a != null && this.a.Visible)
			{
				this.b = this.c;
			}
			this.PaintText(e.Graphics, brush3, this.b);
			brush3.Dispose();
			this.a(e.Graphics);
			this.b(e.Graphics);
			base.OnPaint(e);
		}

		// Token: 0x06000729 RID: 1833 RVA: 0x00040F10 File Offset: 0x0003F110
		protected virtual void PaintText(Graphics g, Brush foreBrush, Rectangle textRect)
		{
			Image a_ = this.a;
			a_ = this.b;
			int num = -1;
			if (!string.IsNullOrEmpty(this.a) && this.a != null)
			{
				num = this.a.Images.IndexOfKey(this.a);
			}
			if (num == -1)
			{
				num = this.c;
			}
			if (!this.h)
			{
				a_ = null;
				num = -1;
			}
			string text = global::a.a("");
			if (this.HasText && (this.a == null || !this.a.Visible))
			{
				text = this.Text;
				if (this.a != null && this.a.PasswordChar != '\0')
				{
					text = new string(this.a.PasswordChar, text.Length);
				}
			}
			JNSDI.a(g, foreBrush, text, a_, textRect, this.a, this.a, this.i(), this.Font, this.RightToLeft == RightToLeft.Yes, num, this.a, false);
		}

		// Token: 0x0600072A RID: 1834 RVA: 0x00041000 File Offset: 0x0003F200
		private BorderStyle d()
		{
			JNSDD jnsdd = this.a.a().a();
			BorderStyle borderStyle = this.BorderStyle;
			if (base.Enabled)
			{
				if (this.a == HoverMode.Highlight)
				{
					if (base.ContainsFocus || this.e())
					{
						borderStyle = BorderStyle.Flat;
						if (jnsdd.a() == VisualStyle.Standard && !jnsdd.b)
						{
							if (this.BorderStyle == BorderStyle.Flat || this.BorderStyle == BorderStyle.None)
							{
								if (this.a.ButtonAppearance == ButtonAppearance.PopUp)
								{
									borderStyle = BorderStyle.SunkenLight3D;
								}
							}
							else if (this.BorderStyle != BorderStyle.None)
							{
								borderStyle = this.BorderStyle;
							}
						}
					}
					else if (jnsdd.a())
					{
						if (borderStyle != BorderStyle.None)
						{
							borderStyle = BorderStyle.Flat;
						}
					}
					else if (jnsdd.b && borderStyle != BorderStyle.None)
					{
						borderStyle = BorderStyle.Flat;
					}
				}
				else if (jnsdd.a())
				{
					if (borderStyle != BorderStyle.None)
					{
						borderStyle = BorderStyle.Flat;
					}
				}
				else if (jnsdd.b && borderStyle != BorderStyle.None)
				{
					borderStyle = BorderStyle.Flat;
				}
			}
			else if (this.HoverMode == HoverMode.Highlight)
			{
				if (borderStyle == BorderStyle.None)
				{
					borderStyle = BorderStyle.Flat;
				}
			}
			else if (jnsdd.a())
			{
				if (borderStyle != BorderStyle.None)
				{
					borderStyle = BorderStyle.Flat;
				}
			}
			else if (jnsdd.b && borderStyle != BorderStyle.None)
			{
				borderStyle = BorderStyle.Flat;
			}
			return borderStyle;
		}

		// Token: 0x0600072B RID: 1835 RVA: 0x00041100 File Offset: 0x0003F300
		private void a(Graphics A_1)
		{
			Color color = Color.Empty;
			JNSDD jnsdd = this.a.a().a();
			if (base.Enabled)
			{
				if (this.a == HoverMode.Highlight)
				{
					if (base.ContainsFocus || this.e())
					{
						color = jnsdd.a().a(GridColors.HotElementBorder);
					}
				}
				else if (jnsdd.a() != null)
				{
					if (this.r)
					{
						color = jnsdd.a().BorderRibbonEditColor;
					}
					else
					{
						color = jnsdd.a().BorderColor;
					}
				}
				if (color.IsEmpty)
				{
					if (jnsdd.b || jnsdd.a())
					{
						color = jnsdd.a().a(GridColors.ControlBorder);
					}
					else
					{
						color = this.FlatBorderColor;
					}
				}
			}
			else if (jnsdd.a() != null)
			{
				color = jnsdd.a().BorderDisabledColor;
			}
			else
			{
				color = jnsdd.a().a(GridColors.DisabledBorder);
			}
			BorderStyle borderStyle = this.d();
			if (borderStyle != BorderStyle.None)
			{
				if (borderStyle == BorderStyle.Flat)
				{
					Pen pen = new Pen(color);
					Rectangle clientRectangle = base.ClientRectangle;
					JNSDI.a(A_1, pen, clientRectangle);
					pen.Dispose();
					if (this.h() > 1)
					{
						clientRectangle.Inflate(-1, -1);
						pen = new Pen(SystemColors.Window);
						JNSDI.a(A_1, pen, clientRectangle);
						pen.Dispose();
						return;
					}
				}
				else
				{
					this.a.a(A_1, base.ClientRectangle, borderStyle, base.Enabled);
				}
			}
		}

		// Token: 0x0600072C RID: 1836 RVA: 0x0004124C File Offset: 0x0003F44C
		private void a(Graphics A_1, JNSN A_2)
		{
			A_2.h = this.r;
			JNSAC jnsac = this.a.a().a(A_2);
			GridEXFormatStyle style = new GridEXFormatStyle();
			if (this.a == HoverMode.Highlight)
			{
				A_2.c = (base.ContainsFocus || this.e());
			}
			JNSDD jnsdd = this.a.a().d();
			Rectangle rectangle = A_2.a;
			if (jnsdd.a() != null)
			{
				bool flag = false;
				bool flag2 = true;
				if (this.r)
				{
					flag2 = (this.e() || base.ContainsFocus);
				}
				else if (A_2.a == LayoutItemType.CellDownButton || A_2.a == LayoutItemType.CellUpButton)
				{
					if (!A_2.c && !A_2.d)
					{
						flag2 = false;
					}
				}
				else
				{
					rectangle.X++;
					rectangle.Width--;
					flag = true;
				}
				if (flag2)
				{
					jnsdd.a().DrawEditButtonBackground(A_1, rectangle, A_2.c, A_2.d, A_2.g);
				}
				if (flag)
				{
					rectangle.X--;
					rectangle.Width++;
				}
			}
			else
			{
				if (this.a(ControlThemedAreas.Button) && this.VisualStyle == VisualStyle.Standard && this.a != EditButtonStyle.DownArrow && this.a != EditButtonType.UpDownButtons)
				{
					rectangle.Inflate(0, 1);
					if (this.RightToLeft == RightToLeft.Yes)
					{
						rectangle.X--;
					}
					rectangle.Width++;
				}
				jnsac.PaintBackground(A_1, A_2, style, rectangle, false, false);
			}
			jnsac.PaintForeground(A_1, A_2, style, rectangle, false, false);
			if (A_2.a == LayoutItemType.CellColumnButton && A_2.a() == Janus.Windows.GridEX.ButtonStyle.TextButton)
			{
				JNSCC jnscc = this.m();
				jnscc.a(A_1, this.b, rectangle, this.ButtonFont, this.a.ControlTextColor);
				jnscc.c();
			}
			Rectangle rect = this.a;
			bool flag3 = false;
			bool flag4 = false;
			BorderStyle borderStyle = this.d();
			if (base.Enabled)
			{
				if (this.r)
				{
					flag3 = (borderStyle == BorderStyle.Flat);
					flag4 = (this.e() || base.ContainsFocus);
				}
				else if (jnsdd.a())
				{
					flag3 = (borderStyle == BorderStyle.Flat);
					flag4 = (flag3 || A_2.c || A_2.d);
				}
				else if (!jnsdd.b)
				{
					switch (this.a.ButtonAppearance)
					{
					case ButtonAppearance.Flat:
						flag3 = (borderStyle == BorderStyle.Flat);
						flag4 = (flag3 || A_2.c || A_2.d);
						break;
					case ButtonAppearance.FlatBorderless:
						flag3 = (borderStyle == BorderStyle.Flat);
						flag4 = (A_2.c || A_2.d);
						break;
					case ButtonAppearance.PopUp:
						if (borderStyle == BorderStyle.Flat)
						{
							flag3 = (!A_2.c && !A_2.d);
							flag4 = true;
						}
						else if (borderStyle == BorderStyle.None)
						{
							flag4 = (this.a != HoverMode.Highlight && !this.r);
						}
						else
						{
							flag3 = false;
							flag4 = true;
						}
						break;
					default:
						flag4 = true;
						break;
					}
				}
			}
			else if (jnsdd.a())
			{
				flag4 = false;
			}
			else if (!jnsdd.b)
			{
				switch (this.a.ButtonAppearance)
				{
				case ButtonAppearance.Flat:
					flag3 = (borderStyle == BorderStyle.Flat);
					flag4 = (flag3 || A_2.c || A_2.d);
					break;
				case ButtonAppearance.FlatBorderless:
					flag3 = (borderStyle == BorderStyle.Flat);
					flag4 = (A_2.c || A_2.d);
					break;
				case ButtonAppearance.PopUp:
					if (borderStyle == BorderStyle.Flat)
					{
						flag3 = (!A_2.c && !A_2.d);
						flag4 = true;
					}
					else if (borderStyle == BorderStyle.None)
					{
						flag4 = (this.a != HoverMode.Highlight && !this.r);
					}
					else
					{
						flag3 = false;
						flag4 = true;
					}
					break;
				default:
					flag4 = true;
					break;
				}
			}
			if (flag3)
			{
				rect.Inflate(0, 1);
				if (this.RightToLeft == RightToLeft.Yes)
				{
					rect.X--;
				}
				rect.Width++;
			}
			if (A_2.a == LayoutItemType.CellDownButton)
			{
				rect = Rectangle.FromLTRB(rect.Left, A_2.a.Top, rect.Right, rect.Bottom);
			}
			else if (A_2.a == LayoutItemType.CellUpButton)
			{
				rect = Rectangle.FromLTRB(rect.Left, rect.Top, rect.Right, A_2.a.Bottom);
			}
			if (flag4)
			{
				if (jnsac is JNSAO)
				{
					((JNSAO)jnsac).a = flag4;
				}
				jnsac.PaintAddornments(A_1, A_2, style, rect);
				if (jnsac is JNSAO)
				{
					((JNSAO)jnsac).a = false;
				}
			}
		}

		// Token: 0x0600072D RID: 1837 RVA: 0x00041700 File Offset: 0x0003F900
		private ButtonStyle a(EditButtonStyle A_1)
		{
			switch (A_1)
			{
			case EditButtonStyle.Ellipsis:
				return Janus.Windows.GridEX.ButtonStyle.Ellipsis;
			case EditButtonStyle.DownArrow:
				return Janus.Windows.GridEX.ButtonStyle.DownArrow;
			case EditButtonStyle.Image:
				return Janus.Windows.GridEX.ButtonStyle.Image;
			case EditButtonStyle.TextButton:
				return Janus.Windows.GridEX.ButtonStyle.TextButton;
			default:
				return Janus.Windows.GridEX.ButtonStyle.NoButton;
			}
		}

		// Token: 0x0600072E RID: 1838 RVA: 0x00041734 File Offset: 0x0003F934
		private void b(Graphics A_1)
		{
			if (this.a == EditButtonType.SingleButton)
			{
				if (this.a == EditButtonStyle.NoButton)
				{
					return;
				}
				JNSEH jnseh = new JNSEH();
				JNSN jnsn = new JNSN(LayoutItemType.CellColumnButton, null, null, this.a[0].a);
				jnsn.a(this.a(this.a));
				if (this.a == EditButtonStyle.Image)
				{
					jnseh.a = this.c;
					jnseh.a = this.a;
					jnseh.a(this.d);
					jnseh.a(this.c);
					Image image = this.p();
					if (image != null && !this.a.IsEmpty && image.Size != this.a)
					{
						image = new Bitmap(image, this.a);
						jnseh.a = image;
					}
					jnsn.a = jnseh;
				}
				jnsn.c = this.a[0].b;
				jnsn.d = this.a[0].a;
				if (!base.Enabled || !this.p)
				{
					jnsn.g = true;
				}
				this.a(A_1, jnsn);
				return;
			}
			else
			{
				this.a(A_1, new JNSN(LayoutItemType.CellUpDownBackground, null, null, this.a)
				{
					g = !base.Enabled
				});
				if (this.b == 0 || this.a == 0)
				{
					this.a(A_1, 1);
					this.a(A_1, 0);
					return;
				}
				this.a(A_1, 0);
				this.a(A_1, 1);
				return;
			}
		}

		// Token: 0x0600072F RID: 1839 RVA: 0x000418B0 File Offset: 0x0003FAB0
		private void a(Graphics A_1, int A_2)
		{
			JNSN jnsn = new JNSN(LayoutItemType.CellUpButton, null, null, this.a[A_2].a);
			if (A_2 == 1)
			{
				jnsn.a = LayoutItemType.CellDownButton;
			}
			jnsn.c = this.a[A_2].b;
			jnsn.d = this.a[A_2].a;
			jnsn.g = !base.Enabled;
			if (this.a.a(GridStyleArea.EditControls).a() != null)
			{
				JNSN jnsn2 = jnsn;
				jnsn2.a.X = jnsn2.a.X + 1;
				JNSN jnsn3 = jnsn;
				jnsn3.a.Width = jnsn3.a.Width - 1;
			}
			this.a(A_1, jnsn);
		}

		// Token: 0x06000730 RID: 1840 RVA: 0x00041962 File Offset: 0x0003FB62
		protected override void OnEnabledChanged(EventArgs e)
		{
			base.OnEnabledChanged(e);
			this.n();
		}

		// Token: 0x06000731 RID: 1841 RVA: 0x00041971 File Offset: 0x0003FB71
		protected override void OnResize(EventArgs e)
		{
			base.OnResize(e);
			this.n();
			base.Invalidate();
		}

		// Token: 0x06000732 RID: 1842 RVA: 0x00041986 File Offset: 0x0003FB86
		protected override void OnRightToLeftChanged(EventArgs e)
		{
			this.n();
			base.OnRightToLeftChanged(e);
		}

		// Token: 0x06000733 RID: 1843 RVA: 0x00041998 File Offset: 0x0003FB98
		protected override void OnMouseDown(MouseEventArgs me)
		{
			if (!this.g)
			{
				JNSDI.a(this);
				this.b(-1);
				if (base.ContainsFocus && me.Button == MouseButtons.Left)
				{
					this.a(this.a(me.X, me.Y));
					if (this.a != -1)
					{
						this.a(this.a, me);
						return;
					}
					if (this.TreatControlAreaAsButton)
					{
						this.a(0, me);
					}
					else if (me.Clicks == 2)
					{
						this.OnDoubleClick(EventArgs.Empty);
					}
				}
			}
			base.OnMouseDown(me);
		}

		// Token: 0x06000734 RID: 1844 RVA: 0x00041A2C File Offset: 0x0003FC2C
		protected override void OnMouseMove(MouseEventArgs me)
		{
			base.OnMouseMove(me);
			if (this.g)
			{
				return;
			}
			if (this.a != -1)
			{
				bool flag = this.a[this.a].a;
				this.a[this.a].a = this.a[this.a].a.Contains(me.X, me.Y);
				this.a[this.a].b = !this.a[this.a].a;
				if (flag != this.a[this.a].a)
				{
					if (this.a[this.a].a)
					{
						this.x();
					}
					else
					{
						this.w();
					}
					base.Invalidate();
				}
			}
			if (me.Button == MouseButtons.None)
			{
				this.b(this.a(me.X, me.Y));
			}
		}

		// Token: 0x06000735 RID: 1845 RVA: 0x00041B40 File Offset: 0x0003FD40
		protected override void OnMouseUp(MouseEventArgs me)
		{
			base.OnMouseUp(me);
			if (this.g)
			{
				return;
			}
			if (this.a != -1 && this.a[this.a].a.Contains(me.X, me.Y) && this.c(this.a) == EditButton.Button)
			{
				this.d(this.a);
			}
			this.v();
			this.b(-1);
			this.a(-1);
		}

		// Token: 0x06000736 RID: 1846 RVA: 0x00041BBD File Offset: 0x0003FDBD
		private bool e()
		{
			return this.c;
		}

		// Token: 0x06000737 RID: 1847 RVA: 0x00041BC8 File Offset: 0x0003FDC8
		private void a(bool A_1)
		{
			UIPermission uipermission = new UIPermission(UIPermissionWindow.AllWindows);
			uipermission.Assert();
			try
			{
				if (A_1 && (base.TopLevelControl == null || !base.TopLevelControl.ContainsFocus))
				{
					A_1 = false;
				}
				if (this.c != A_1)
				{
					this.c = A_1;
					if (this.r)
					{
						if (this.c)
						{
							this.BackColor = Color.White;
						}
						else if (!base.ContainsFocus)
						{
							JNSDD jnsdd = this.a.a(GridStyleArea.EditControls);
							if (jnsdd.a() != null)
							{
								this.BackColor = jnsdd.a().BackgroundRibbonEditColor;
							}
							else
							{
								this.BackColor = Color.White;
							}
						}
					}
					if (this.a == HoverMode.Highlight || this.r)
					{
						base.Invalidate();
					}
				}
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
		}

		// Token: 0x06000738 RID: 1848 RVA: 0x00041C94 File Offset: 0x0003FE94
		protected override void OnMouseLeave(EventArgs e)
		{
			Point pt = base.PointToClient(Cursor.Position);
			Control control = null;
			UIPermission uipermission = new UIPermission(UIPermissionWindow.AllWindows);
			uipermission.Assert();
			try
			{
				control = base.GetChildAtPoint(pt);
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
			if (control == null)
			{
				base.OnMouseLeave(e);
				this.a(false);
				this.d = false;
			}
			this.b(-1);
			this.a(-1);
		}

		// Token: 0x06000739 RID: 1849 RVA: 0x00041D04 File Offset: 0x0003FF04
		protected override void OnMouseEnter(EventArgs e)
		{
			if (!this.c)
			{
				base.OnMouseEnter(e);
				this.a(true);
			}
		}

		// Token: 0x0600073A RID: 1850 RVA: 0x00041D1C File Offset: 0x0003FF1C
		protected override void OnMouseHover(EventArgs e)
		{
			base.OnMouseHover(e);
			this.d = true;
		}

		// Token: 0x0600073B RID: 1851 RVA: 0x00041D2C File Offset: 0x0003FF2C
		protected override void OnTextChanged(EventArgs e)
		{
			if (this.a != null && this.a.Text != base.Text)
			{
				this.a.Text = base.Text;
			}
			base.Invalidate();
			base.OnTextChanged(e);
		}

		// Token: 0x0600073C RID: 1852 RVA: 0x00041D6C File Offset: 0x0003FF6C
		protected override void OnFontChanged(EventArgs e)
		{
			base.OnFontChanged(e);
			this.n();
		}

		// Token: 0x0600073D RID: 1853 RVA: 0x00041D7C File Offset: 0x0003FF7C
		protected override void OnBackColorChanged(EventArgs e)
		{
			base.OnBackColorChanged(e);
			if (this.a != null)
			{
				if (!base.Enabled && this.BackColor.Equals(SystemColors.Window))
				{
					this.a.BackColor = SystemColors.Control;
					return;
				}
				this.a.BackColor = this.BackColor;
			}
		}

		// Token: 0x0600073E RID: 1854 RVA: 0x00041DE2 File Offset: 0x0003FFE2
		protected override void OnForeColorChanged(EventArgs e)
		{
			base.OnForeColorChanged(e);
			if (this.a != null)
			{
				this.a.ForeColor = this.ForeColor;
			}
		}

		// Token: 0x0600073F RID: 1855 RVA: 0x00041E04 File Offset: 0x00040004
		protected override void OnGotFocus(EventArgs e)
		{
			if (this.EditControl != null)
			{
				this.EditControl.Select();
			}
		}

		// Token: 0x06000740 RID: 1856 RVA: 0x00041E19 File Offset: 0x00040019
		protected override void OnLostFocus(EventArgs e)
		{
		}

		// Token: 0x06000741 RID: 1857 RVA: 0x00041E1C File Offset: 0x0004001C
		protected override void OnLeave(EventArgs e)
		{
			if (this.EditControl == null)
			{
				base.OnLostFocus(e);
			}
			this.s();
			base.OnLeave(e);
			base.Invalidate();
			if (this.r && !this.c)
			{
				JNSDD jnsdd = this.a.a(GridStyleArea.EditControls);
				if (jnsdd.a() != null)
				{
					this.BackColor = jnsdd.a().BackgroundRibbonEditColor;
				}
			}
		}

		// Token: 0x06000742 RID: 1858 RVA: 0x00041E81 File Offset: 0x00040081
		protected override void OnEnter(EventArgs e)
		{
			if (this.EditControl == null)
			{
				base.OnGotFocus(e);
			}
			else
			{
				JNSDI.a(this.EditControl);
			}
			base.OnEnter(e);
			if (this.r)
			{
				this.BackColor = Color.White;
			}
			base.Invalidate();
		}

		// Token: 0x06000743 RID: 1859 RVA: 0x00041EBF File Offset: 0x000400BF
		protected override void OnDragEnter(DragEventArgs e)
		{
			if (this.a == null || this.g)
			{
				base.OnDragEnter(e);
			}
		}

		// Token: 0x06000744 RID: 1860 RVA: 0x00041ED8 File Offset: 0x000400D8
		protected override void OnDragLeave(EventArgs e)
		{
			if (this.a == null || this.g)
			{
				base.OnDragLeave(e);
			}
		}

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x06000745 RID: 1861 RVA: 0x00041EF1 File Offset: 0x000400F1
		// (set) Token: 0x06000746 RID: 1862 RVA: 0x00041EF9 File Offset: 0x000400F9
		public override bool AllowDrop
		{
			get
			{
				return this.e;
			}
			set
			{
				if (value != this.e)
				{
					this.e = value;
					if (this.a != null)
					{
						base.AllowDrop = false;
						this.a.AllowDrop = this.e;
						return;
					}
					base.AllowDrop = this.e;
				}
			}
		}

		// Token: 0x06000747 RID: 1863 RVA: 0x00041F38 File Offset: 0x00040138
		private int a(int A_1, int A_2)
		{
			if (!this.ButtonEnabled)
			{
				return -1;
			}
			if (!this.a.IsEmpty)
			{
				if (this.a[0].a.Contains(A_1, A_2))
				{
					return 0;
				}
				if (this.a == EditButtonType.UpDownButtons && this.a[1].a.Contains(A_1, A_2))
				{
					return 1;
				}
			}
			return -1;
		}

		// Token: 0x06000748 RID: 1864 RVA: 0x00041F9E File Offset: 0x0004019E
		private int f()
		{
			return this.a;
		}

		// Token: 0x06000749 RID: 1865 RVA: 0x00041FA8 File Offset: 0x000401A8
		private void a(int A_1)
		{
			if (A_1 != this.a)
			{
				if (this.a != -1)
				{
					this.a[this.a].a = false;
					this.a[this.a].b = false;
				}
				this.a = A_1;
				if (this.a != -1)
				{
					this.a[this.a].a = true;
				}
				base.Invalidate();
				base.Update();
			}
		}

		// Token: 0x0600074A RID: 1866 RVA: 0x00042028 File Offset: 0x00040228
		private int g()
		{
			return this.b;
		}

		// Token: 0x0600074B RID: 1867 RVA: 0x00042030 File Offset: 0x00040230
		private void b(int A_1)
		{
			UIPermission uipermission = new UIPermission(UIPermissionWindow.AllWindows);
			uipermission.Assert();
			try
			{
				if (A_1 != -1 && (base.TopLevelControl == null || !base.TopLevelControl.ContainsFocus))
				{
					A_1 = -1;
				}
				if (A_1 != this.b)
				{
					if (this.b != -1)
					{
						this.a[this.b].b = false;
					}
					this.b = A_1;
					if (this.b != -1)
					{
						this.a[this.b].b = true;
					}
					base.Invalidate();
				}
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
		}

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x0600074C RID: 1868 RVA: 0x000420D4 File Offset: 0x000402D4
		// (set) Token: 0x0600074D RID: 1869 RVA: 0x000420DC File Offset: 0x000402DC
		[DefaultValue(HoverMode.None)]
		[Description("Determines the effect used in the control when the mouse hovers over it.")]
		public HoverMode HoverMode
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(HoverMode), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.a != value)
				{
					this.a = value;
					this.n();
				}
			}
		}

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x0600074E RID: 1870 RVA: 0x00042111 File Offset: 0x00040311
		// (set) Token: 0x0600074F RID: 1871 RVA: 0x00042119 File Offset: 0x00040319
		[Description("Specifies the border style for the control.")]
		[DefaultValue(BorderStyle.Sunken)]
		public BorderStyle BorderStyle
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(BorderStyle), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value != this.a)
				{
					this.a = value;
					base.Invalidate();
					this.n();
				}
			}
		}

		// Token: 0x06000750 RID: 1872 RVA: 0x00042154 File Offset: 0x00040354
		private int h()
		{
			JNSDD jnsdd = this.a.a().a();
			if (jnsdd.a())
			{
				if (this.BorderStyle != BorderStyle.None || this.a != HoverMode.None)
				{
					return 1;
				}
			}
			else if (jnsdd.b)
			{
				if (this.BorderStyle != BorderStyle.None || this.a != HoverMode.None)
				{
					return 2;
				}
			}
			else
			{
				BorderStyle borderStyle = this.BorderStyle;
				if (borderStyle != BorderStyle.None)
				{
					switch (borderStyle)
					{
					case BorderStyle.Raised:
					case BorderStyle.Sunken:
						return 2;
					}
					return 1;
				}
				if (this.a == HoverMode.None)
				{
					return 0;
				}
				return 1;
			}
			return 0;
		}

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x06000751 RID: 1873 RVA: 0x000421D8 File Offset: 0x000403D8
		public override Rectangle DisplayRectangle
		{
			get
			{
				int num = this.h();
				if (num == 1)
				{
					Rectangle result = Rectangle.Inflate(base.ClientRectangle, -num, -num);
					result.Width--;
					if (this.RightToLeft != RightToLeft.Yes)
					{
						result.X++;
					}
					return result;
				}
				return Rectangle.Inflate(base.ClientRectangle, -num, -num);
			}
		}

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x06000752 RID: 1874 RVA: 0x00042238 File Offset: 0x00040438
		protected virtual TextBox DefaultEditControl
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x06000753 RID: 1875 RVA: 0x0004223B File Offset: 0x0004043B
		// (set) Token: 0x06000754 RID: 1876 RVA: 0x00042244 File Offset: 0x00040444
		protected TextBox EditControl
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					if (this.a != null)
					{
						this.a.MouseClick -= this.b;
						this.a.MouseDoubleClick -= this.c;
						this.a.Click -= this.d;
						this.a.DoubleClick -= this.e;
						this.a.DragEnter -= this.a;
						this.a.DragLeave -= this.f;
						this.a.DragDrop -= this.b;
						this.a.DragOver -= this.c;
						this.a.GotFocus -= this.g;
						this.a.KeyDown -= this.a;
						this.a.KeyPress -= this.a;
						this.a.KeyUp -= this.b;
						this.a.LostFocus -= this.h;
						this.a.MouseDown -= this.a;
						this.a.MouseEnter -= this.j;
						this.a.MouseHover -= this.c;
						this.a.MouseLeave -= this.k;
						this.a.MouseMove -= this.d;
						this.a.MouseUp -= this.e;
						this.a.MouseWheel -= this.f;
						this.a.TextChanged -= this.i;
						base.Controls.Remove(this.a);
						base.ContextMenuStrip = this.a;
						base.AllowDrop = this.e;
					}
					this.a = value;
					if (this.a != null)
					{
						base.AllowDrop = false;
						this.a.BorderStyle = System.Windows.Forms.BorderStyle.None;
						this.a.Text = this.Text;
						this.a.BackColor = this.BackColor;
						this.a.ForeColor = this.ForeColor;
						this.a.ReadOnly = this.j;
						this.a.AllowDrop = this.e;
						this.o();
						this.a.CharacterCasing = this.a;
						this.a.HideSelection = this.n;
						this.a.MaxLength = this.f;
						this.a.RightToLeft = RightToLeft.Inherit;
						this.a.Font = null;
						this.a.Click += this.d;
						this.a.DoubleClick += this.e;
						this.a.DragEnter += this.a;
						this.a.DragLeave += this.f;
						this.a.DragOver += this.c;
						this.a.GotFocus += this.g;
						this.a.KeyDown += this.a;
						this.a.KeyPress += this.a;
						this.a.KeyUp += this.b;
						this.a.LostFocus += this.h;
						this.a.MouseDown += this.a;
						this.a.MouseEnter += this.j;
						this.a.MouseHover += this.c;
						this.a.MouseLeave += this.k;
						this.a.MouseMove += this.d;
						this.a.MouseUp += this.e;
						this.a.MouseWheel += this.f;
						this.a.TextChanged += this.i;
						this.a.DragDrop += this.b;
						this.a.MouseClick += this.b;
						this.a.MouseDoubleClick += this.c;
						this.a.TabStop = base.TabStop;
						if (this.l)
						{
							this.a.ContextMenu = this.ContextMenu;
						}
						else
						{
							this.a.ContextMenu = new ContextMenu();
						}
						this.a.ContextMenuStrip = this.a;
						base.ContextMenuStrip = null;
						base.Controls.Add(this.a);
						this.a.Visible = base.Enabled;
						this.a.ShortcutsEnabled = this.q;
					}
					this.n();
				}
			}
		}

		// Token: 0x06000755 RID: 1877 RVA: 0x000427AF File Offset: 0x000409AF
		private void c(object A_1, EventArgs A_2)
		{
			if (!this.d)
			{
				this.OnMouseHover(A_2);
			}
		}

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x06000756 RID: 1878 RVA: 0x000427C0 File Offset: 0x000409C0
		[Browsable(false)]
		public TextBox TextBox
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x06000757 RID: 1879 RVA: 0x000427C8 File Offset: 0x000409C8
		protected override void OnVisibleChanged(EventArgs e)
		{
			base.OnVisibleChanged(e);
			if (base.Visible)
			{
				this.n();
			}
		}

		// Token: 0x06000758 RID: 1880 RVA: 0x000427E0 File Offset: 0x000409E0
		internal JNSCC i()
		{
			JNSCC jnscc = new JNSCC(!this.UseCompatibleTextRendering);
			switch (this.TextAlignment)
			{
			case TextAlignment.Center:
				jnscc.a(StringAlignment.Center);
				break;
			case TextAlignment.Far:
				jnscc.a(StringAlignment.Far);
				break;
			default:
				jnscc.a(StringAlignment.Near);
				break;
			}
			if (this.EditControl != null && this.EditControl.Multiline)
			{
				jnscc.b(StringAlignment.Near);
				jnscc.b(true);
			}
			jnscc.a(this.RightToLeft);
			jnscc.c(true);
			return jnscc;
		}

		// Token: 0x06000759 RID: 1881 RVA: 0x00042865 File Offset: 0x00040A65
		private int j()
		{
			return this.Font.Height + 3;
		}

		// Token: 0x0600075A RID: 1882 RVA: 0x00042874 File Offset: 0x00040A74
		private Image k()
		{
			if (!this.HasImage)
			{
				return null;
			}
			Image image = this.a;
			if (image == null && this.a != null)
			{
				if (!string.IsNullOrEmpty(this.a) && this.a.Images.ContainsKey(this.a))
				{
					return this.a.Images[this.a];
				}
				if (this.c >= 0 && this.c < this.a.Images.Count)
				{
					image = this.a.Images[this.c];
				}
			}
			return image;
		}

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x0600075B RID: 1883 RVA: 0x00042912 File Offset: 0x00040B12
		// (set) Token: 0x0600075C RID: 1884 RVA: 0x0004291A File Offset: 0x00040B1A
		protected EditButtonType ButtonType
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
					this.n();
				}
			}
		}

		// Token: 0x0600075D RID: 1885 RVA: 0x00042934 File Offset: 0x00040B34
		private int l()
		{
			if (this.a == EditButtonType.SingleButton && this.a == EditButtonStyle.NoButton)
			{
				return 0;
			}
			if (this.ButtonType == EditButtonType.SingleButton)
			{
				if (this.a == EditButtonStyle.Image)
				{
					if (this.a.Width > 0)
					{
						return this.a.Width + 4;
					}
					Image image = this.p();
					if (image != null)
					{
						return image.Width + 4;
					}
				}
				else if (this.a == EditButtonStyle.TextButton && this.b.Length > 0)
				{
					Graphics graphics = base.CreateGraphics();
					JNSCC jnscc = this.m();
					int num = (int)jnscc.a(graphics, this.b, this.ButtonFont, 0).Width;
					num += 6;
					graphics.Dispose();
					jnscc.c();
					return num;
				}
			}
			int result = SystemInformation.VerticalScrollBarWidth;
			if (this.VisualStyle != VisualStyle.Standard)
			{
				if (this.VisualStyle == VisualStyle.Office2007)
				{
					result = 13;
				}
				else
				{
					result = 13;
				}
			}
			return result;
		}

		// Token: 0x0600075E RID: 1886 RVA: 0x00042A14 File Offset: 0x00040C14
		private JNSCC m()
		{
			JNSCC jnscc = new JNSCC(!this.UseCompatibleTextRendering);
			jnscc.a(StringAlignment.Center);
			jnscc.a(this.RightToLeft);
			return jnscc;
		}

		// Token: 0x0600075F RID: 1887 RVA: 0x00042A44 File Offset: 0x00040C44
		protected void RefreshLayout()
		{
			this.n();
		}

		// Token: 0x06000760 RID: 1888 RVA: 0x00042A4C File Offset: 0x00040C4C
		private void n()
		{
			if (base.IsDisposed || base.Disposing || !base.IsHandleCreated)
			{
				return;
			}
			if (this.a == null)
			{
				return;
			}
			JNSDD jnsdd = this.a.a(GridStyleArea.EditControls);
			int num = this.j();
			Image image = this.k();
			if (this.f && (this.a == null || !this.a.Multiline))
			{
				int num2 = num;
				if (image != null)
				{
					int num3 = image.Height + 2;
					if (this.a == ImageVerticalAlignment.BottomOfText || this.a == ImageVerticalAlignment.TopOfText)
					{
						num3 += num + 1;
					}
					if (num3 > num2)
					{
						num2 = num3;
					}
				}
				if (this.a == EditButtonStyle.Image && this.a == EditButtonType.SingleButton)
				{
					int num3 = this.a.Height;
					if (num3 == 0)
					{
						Image image2 = this.p();
						if (image2 != null)
						{
							num3 = image2.Height;
						}
					}
					if (jnsdd.a())
					{
						num3 += 2;
					}
					else if (jnsdd.b)
					{
						num3 += 4;
					}
					else
					{
						ButtonAppearance buttonAppearance = this.a.ButtonAppearance;
						if (buttonAppearance == ButtonAppearance.Regular)
						{
							num3 += 4;
						}
						else
						{
							num3 += 2;
						}
					}
					if (num3 > num2)
					{
						num2 = num3;
					}
				}
				if (this.BorderStyle != BorderStyle.None || this.a == HoverMode.Highlight)
				{
					num2 += 4;
				}
				else
				{
					num2 += 2;
				}
				if (base.Height != num2)
				{
					base.Height = num2;
					return;
				}
			}
			else if (this.a != null && this.a.Multiline)
			{
				num = -1;
			}
			Size size = new Size(0, 0);
			if (image != null)
			{
				size = image.Size;
			}
			Rectangle displayRectangle = this.DisplayRectangle;
			if (this.a == EditButtonType.SingleButton && this.a == EditButtonStyle.NoButton)
			{
				this.a = Rectangle.Empty;
				this.b = displayRectangle;
			}
			else
			{
				int num4 = this.l();
				if (this.RightToLeft == RightToLeft.Yes)
				{
					this.a = new Rectangle(displayRectangle.Left, displayRectangle.Top, num4, displayRectangle.Height);
					this.b = new Rectangle(displayRectangle.Left + num4, displayRectangle.Top, displayRectangle.Width - num4, displayRectangle.Height);
				}
				else
				{
					this.a = new Rectangle(displayRectangle.Right - num4, displayRectangle.Top, num4, displayRectangle.Height);
					this.b = new Rectangle(displayRectangle.Left, displayRectangle.Top, displayRectangle.Width - num4, displayRectangle.Height);
				}
				if (jnsdd.a() == VisualStyle.Standard && jnsdd.b && this.h() != 0 && (this.a == EditButtonType.UpDownButtons || this.a == EditButtonStyle.DownArrow))
				{
					if (this.RightToLeft == RightToLeft.No)
					{
						this.a = new Rectangle(this.a.X + 1, this.a.Y - 1, this.a.Width, this.a.Height + 2);
					}
					else
					{
						this.a = new Rectangle(this.a.X - 1, this.a.Y - 1, this.a.Width, this.a.Height + 2);
					}
				}
				if (this.a == EditButtonType.SingleButton)
				{
					this.a[0].a = this.a;
				}
				else
				{
					int num5 = this.a.Height / 2;
					bool flag = false;
					if (jnsdd.a())
					{
						flag = true;
					}
					else if (!jnsdd.b)
					{
						switch (this.a.ButtonAppearance)
						{
						case ButtonAppearance.Flat:
						case ButtonAppearance.FlatBorderless:
						case ButtonAppearance.PopUp:
							flag = false;
							break;
						}
					}
					if (flag)
					{
						num5 = (this.a.Height + 1) / 2;
						this.a[0].a = new Rectangle(this.a.X, this.a.Y, this.a.Width, num5);
						this.a[1].a = new Rectangle(this.a.X, this.a.Y + num5 - 1, this.a.Width, num5);
						if ((this.a.Height + 1) % 2 != 0)
						{
							JNSDJ[] array = this.a;
							int num6 = 1;
							array[num6].a.Height = array[num6].a.Height + 1;
						}
					}
					else
					{
						this.a[0].a = new Rectangle(this.a.X, this.a.Y, this.a.Width, num5);
						this.a[1].a = new Rectangle(this.a.X, this.a.Y + num5, this.a.Width, num5);
						if (this.a.Height % 2 != 0)
						{
							JNSDJ[] array2 = this.a;
							int num7 = 1;
							array2[num7].a.Height = array2[num7].a.Height + 1;
						}
					}
				}
			}
			this.b.Inflate(-1, 0);
			if (this.a != null)
			{
				if (num == -1)
				{
					num = this.b.Height;
				}
				else
				{
					num = this.Font.Height + 2;
				}
				this.a.AutoSize = false;
				switch (this.TextAlignment)
				{
				case TextAlignment.Center:
					this.a.TextAlign = HorizontalAlignment.Center;
					break;
				case TextAlignment.Far:
					this.a.TextAlign = HorizontalAlignment.Right;
					break;
				default:
					this.a.TextAlign = HorizontalAlignment.Left;
					break;
				}
				if (image != null)
				{
					Rectangle bounds = this.b;
					try
					{
						this.c = bounds;
						this.c.Width = size.Width + 4;
						switch (this.a)
						{
						case ImageHorizontalAlignment.Near:
						case ImageHorizontalAlignment.BeforeText:
							if (this.RightToLeft == RightToLeft.No)
							{
								this.c.X = bounds.X;
								bounds.X += size.Width + 4;
							}
							else
							{
								this.c.X = bounds.Right - size.Width - 4;
							}
							bounds.Width -= size.Width + 4;
							break;
						case ImageHorizontalAlignment.Far:
						case ImageHorizontalAlignment.AfterText:
							if (this.RightToLeft == RightToLeft.Yes)
							{
								bounds.X += size.Width + 4;
							}
							bounds.Width -= size.Width + 4;
							this.c.X = bounds.Right;
							break;
						}
						switch (this.a)
						{
						case ImageVerticalAlignment.TopOfText:
							bounds.Y += size.Height + 2;
							bounds.Height -= size.Height + 2;
							this.a.Bounds = bounds;
							break;
						case ImageVerticalAlignment.BottomOfText:
							bounds.Height -= size.Height + 2;
							this.a.Bounds = bounds;
							break;
						default:
							this.a.Bounds = new Rectangle(bounds.Left, bounds.Top + (bounds.Height - num) / 2, bounds.Width, num);
							break;
						}
						goto IL_798;
					}
					catch
					{
						goto IL_798;
					}
				}
				Rectangle bounds2 = new Rectangle(this.b.Left, this.b.Top + (this.b.Height - num) / 2, this.b.Width, num);
				if ((this.b.Height - bounds2.Height) % 2 != 0)
				{
					bounds2.Y++;
				}
				bounds2 = Rectangle.Intersect(this.DisplayRectangle, bounds2);
				this.a.Bounds = bounds2;
				IL_798:
				this.a.Update();
				this.a.Visible = (this.HasText && base.Enabled);
			}
			base.Invalidate();
		}

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x06000761 RID: 1889 RVA: 0x0004323C File Offset: 0x0004143C
		// (set) Token: 0x06000762 RID: 1890 RVA: 0x00043249 File Offset: 0x00041449
		[Description("Indicates the color of the flat border of the control and button.")]
		public Color FlatBorderColor
		{
			get
			{
				return this.a.a();
			}
			set
			{
				if (value != this.FlatBorderColor)
				{
					this.a.b(value);
					base.Invalidate();
				}
			}
		}

		// Token: 0x06000763 RID: 1891 RVA: 0x0004326B File Offset: 0x0004146B
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetFlatBorderColor()
		{
			this.FlatBorderColor = SystemColors.WindowFrame;
		}

		// Token: 0x06000764 RID: 1892 RVA: 0x00043278 File Offset: 0x00041478
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeFlatBorderColor()
		{
			return !this.FlatBorderColor.Equals(SystemColors.WindowFrame);
		}

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x06000765 RID: 1893 RVA: 0x000432A6 File Offset: 0x000414A6
		// (set) Token: 0x06000766 RID: 1894 RVA: 0x000432AE File Offset: 0x000414AE
		[DefaultValue(true)]
		[Description("Indicates whether the control's height is automatically resized to display the font.")]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		[Browsable(false)]
		public override bool AutoSize
		{
			get
			{
				return this.f;
			}
			set
			{
				if (value != this.f)
				{
					this.f = value;
					this.n();
				}
			}
		}

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x06000767 RID: 1895 RVA: 0x000432C6 File Offset: 0x000414C6
		// (set) Token: 0x06000768 RID: 1896 RVA: 0x000432E8 File Offset: 0x000414E8
		[Description("Specifies which areas of the control should be drawn using Microsoft Windows XP Visual Styles.")]
		public ControlThemedAreas ControlThemedAreas
		{
			get
			{
				if (this.y() == null)
				{
					return this.a;
				}
				if (this.y().UseThemes)
				{
					return ControlThemedAreas.All;
				}
				return ControlThemedAreas.None;
			}
			set
			{
				if (!Enum.IsDefined(typeof(ControlThemedAreas), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.a != value)
				{
					this.a = value;
					this.a.a().b();
					this.OnThemedAreasChanged(EventArgs.Empty);
					this.n();
				}
			}
		}

		// Token: 0x06000769 RID: 1897 RVA: 0x00043343 File Offset: 0x00041543
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeControlThemedAreas()
		{
			return this.a != ControlThemedAreas.All;
		}

		// Token: 0x0600076A RID: 1898 RVA: 0x00043352 File Offset: 0x00041552
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetControlThemedAreas()
		{
			this.ControlThemedAreas = ControlThemedAreas.All;
		}

		// Token: 0x1400004A RID: 74
		// (add) Token: 0x0600076B RID: 1899 RVA: 0x0004335C File Offset: 0x0004155C
		// (remove) Token: 0x0600076C RID: 1900 RVA: 0x00043375 File Offset: 0x00041575
		[Description("Event fired when the ThemedAreas property changes")]
		public event EventHandler ThemedAreasChanged
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				this.a = (EventHandler)Delegate.Combine(this.a, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				this.a = (EventHandler)Delegate.Remove(this.a, value);
			}
		}

		// Token: 0x0600076D RID: 1901 RVA: 0x0004338E File Offset: 0x0004158E
		protected virtual void OnThemedAreasChanged(EventArgs e)
		{
			if (this.a != null)
			{
				this.a(this, e);
			}
		}

		// Token: 0x0600076E RID: 1902 RVA: 0x000433A5 File Offset: 0x000415A5
		internal bool a(ControlThemedAreas A_1)
		{
			return (this.ControlThemedAreas & A_1) != ControlThemedAreas.None && JNSEF.a();
		}

		// Token: 0x0600076F RID: 1903 RVA: 0x000433B8 File Offset: 0x000415B8
		private void d(object A_1, EventArgs A_2)
		{
			this.OnClick(A_2);
		}

		// Token: 0x06000770 RID: 1904 RVA: 0x000433C1 File Offset: 0x000415C1
		private void e(object A_1, EventArgs A_2)
		{
			this.OnDoubleClick(A_2);
		}

		// Token: 0x06000771 RID: 1905 RVA: 0x000433CA File Offset: 0x000415CA
		private void a(object A_1, DragEventArgs A_2)
		{
			this.g = true;
			this.OnDragEnter(A_2);
			this.g = false;
		}

		// Token: 0x06000772 RID: 1906 RVA: 0x000433E1 File Offset: 0x000415E1
		private void b(object A_1, DragEventArgs A_2)
		{
			this.OnDragDrop(A_2);
		}

		// Token: 0x06000773 RID: 1907 RVA: 0x000433EA File Offset: 0x000415EA
		private void f(object A_1, EventArgs A_2)
		{
			this.g = true;
			this.OnDragLeave(A_2);
			this.g = false;
		}

		// Token: 0x06000774 RID: 1908 RVA: 0x00043401 File Offset: 0x00041601
		private void c(object A_1, DragEventArgs A_2)
		{
			this.OnDragOver(A_2);
		}

		// Token: 0x06000775 RID: 1909 RVA: 0x0004340A File Offset: 0x0004160A
		private void g(object A_1, EventArgs A_2)
		{
			base.OnGotFocus(A_2);
		}

		// Token: 0x06000776 RID: 1910 RVA: 0x00043413 File Offset: 0x00041613
		private void h(object A_1, EventArgs A_2)
		{
			if (!base.ContainsFocus)
			{
				base.OnLostFocus(A_2);
			}
		}

		// Token: 0x06000777 RID: 1911 RVA: 0x00043424 File Offset: 0x00041624
		private void a(object A_1, KeyEventArgs A_2)
		{
			this.OnKeyDown(A_2);
		}

		// Token: 0x06000778 RID: 1912 RVA: 0x0004342D File Offset: 0x0004162D
		private void a(object A_1, KeyPressEventArgs A_2)
		{
			this.OnKeyPress(A_2);
		}

		// Token: 0x06000779 RID: 1913 RVA: 0x00043436 File Offset: 0x00041636
		private void b(object A_1, KeyEventArgs A_2)
		{
			this.OnKeyUp(A_2);
		}

		// Token: 0x0600077A RID: 1914 RVA: 0x0004343F File Offset: 0x0004163F
		private void i(object A_1, EventArgs A_2)
		{
			this.OnTextBoxTextChanged(A_2);
		}

		// Token: 0x0600077B RID: 1915 RVA: 0x00043448 File Offset: 0x00041648
		protected virtual void OnTextBoxTextChanged(EventArgs e)
		{
			base.Text = this.a.Text;
		}

		// Token: 0x0600077C RID: 1916 RVA: 0x0004345C File Offset: 0x0004165C
		private void a(object A_1, MouseEventArgs A_2)
		{
			Point point = this.a.PointToScreen(new Point(A_2.X, A_2.Y));
			point = base.PointToClient(point);
			MouseEventArgs mouseEventArgs = new MouseEventArgs(A_2.Button, A_2.Clicks, point.X, point.Y, A_2.Delta);
			this.g = true;
			this.OnMouseDown(mouseEventArgs);
			this.g = false;
		}

		// Token: 0x0600077D RID: 1917 RVA: 0x000434CC File Offset: 0x000416CC
		private void b(object A_1, MouseEventArgs A_2)
		{
			Point point = this.a.PointToScreen(new Point(A_2.X, A_2.Y));
			point = base.PointToClient(point);
			MouseEventArgs mouseEventArgs = new MouseEventArgs(A_2.Button, A_2.Clicks, point.X, point.Y, A_2.Delta);
			this.g = true;
			this.OnMouseClick(mouseEventArgs);
			this.g = false;
		}

		// Token: 0x0600077E RID: 1918 RVA: 0x0004353C File Offset: 0x0004173C
		private void c(object A_1, MouseEventArgs A_2)
		{
			Point point = this.a.PointToScreen(new Point(A_2.X, A_2.Y));
			point = base.PointToClient(point);
			MouseEventArgs mouseEventArgs = new MouseEventArgs(A_2.Button, A_2.Clicks, point.X, point.Y, A_2.Delta);
			this.OnMouseDoubleClick(mouseEventArgs);
		}

		// Token: 0x0600077F RID: 1919 RVA: 0x0004359C File Offset: 0x0004179C
		private void d(object A_1, MouseEventArgs A_2)
		{
			Point point = this.a.PointToScreen(new Point(A_2.X, A_2.Y));
			point = base.PointToClient(point);
			MouseEventArgs mouseEventArgs = new MouseEventArgs(A_2.Button, A_2.Clicks, point.X, point.Y, A_2.Delta);
			this.OnMouseMove(mouseEventArgs);
		}

		// Token: 0x06000780 RID: 1920 RVA: 0x000435FC File Offset: 0x000417FC
		private void e(object A_1, MouseEventArgs A_2)
		{
			Point point = this.a.PointToScreen(new Point(A_2.X, A_2.Y));
			point = base.PointToClient(point);
			MouseEventArgs mouseEventArgs = new MouseEventArgs(A_2.Button, A_2.Clicks, point.X, point.Y, A_2.Delta);
			this.g = true;
			this.OnMouseUp(mouseEventArgs);
			this.g = false;
		}

		// Token: 0x06000781 RID: 1921 RVA: 0x00043669 File Offset: 0x00041869
		private void j(object A_1, EventArgs A_2)
		{
			if (!this.c)
			{
				this.OnMouseEnter(A_2);
			}
		}

		// Token: 0x06000782 RID: 1922 RVA: 0x0004367C File Offset: 0x0004187C
		private void k(object A_1, EventArgs A_2)
		{
			Point pt = base.PointToClient(Cursor.Position);
			if (!base.ClientRectangle.Contains(pt))
			{
				this.OnMouseLeave(A_2);
			}
		}

		// Token: 0x06000783 RID: 1923 RVA: 0x000436B0 File Offset: 0x000418B0
		private void f(object A_1, MouseEventArgs A_2)
		{
			Point point = this.a.PointToScreen(new Point(A_2.X, A_2.Y));
			point = base.PointToClient(point);
			MouseEventArgs mouseEventArgs = new MouseEventArgs(A_2.Button, A_2.Clicks, point.X, point.Y, A_2.Delta);
			this.OnMouseWheel(mouseEventArgs);
		}

		// Token: 0x06000784 RID: 1924 RVA: 0x0004370F File Offset: 0x0004190F
		void JNSB.OnControlStyleChanged()
		{
			base.Invalidate();
		}

		// Token: 0x06000785 RID: 1925 RVA: 0x00043718 File Offset: 0x00041918
		JNSDD JNSB.GetDrawingStyle(GridStyleArea styleArea)
		{
			JNSDD jnsdd = new JNSDD(this.y(), !this.UseCompatibleTextRendering);
			jnsdd.a(this.VisualStyle);
			if (styleArea != GridStyleArea.ControlBorder)
			{
				if (styleArea != GridStyleArea.EditControls)
				{
					jnsdd.b = (this.ControlThemedAreas != ControlThemedAreas.None && JNSEF.a());
				}
				else
				{
					jnsdd.b = this.a(ControlThemedAreas.Button);
				}
			}
			else
			{
				jnsdd.b = this.a(ControlThemedAreas.Border);
			}
			jnsdd.a(this.Office2007ColorScheme);
			jnsdd.a(this.Office2007CustomColor);
			return jnsdd;
		}

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x06000786 RID: 1926 RVA: 0x0004379F File Offset: 0x0004199F
		Font JNSB.ControlStyleFont
		{
			get
			{
				return this.Font;
			}
		}

		// Token: 0x06000787 RID: 1927 RVA: 0x000437A7 File Offset: 0x000419A7
		ImageList JNSB.GetImageList()
		{
			return this.a;
		}

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x06000788 RID: 1928 RVA: 0x000437AF File Offset: 0x000419AF
		bool JNSB.IsRightToLeft
		{
			get
			{
				return this.RightToLeft == RightToLeft.Yes;
			}
		}

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x06000789 RID: 1929 RVA: 0x000437BA File Offset: 0x000419BA
		// (set) Token: 0x0600078A RID: 1930 RVA: 0x000437C2 File Offset: 0x000419C2
		[Localizable(true)]
		[Description("The Image to display in the control.")]
		[DefaultValue(null)]
		[Editor(typeof(ImageEditor), typeof(UITypeEditor))]
		public Image Image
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
					this.b = value;
					this.n();
				}
			}
		}

		// Token: 0x17000152 RID: 338
		// (get) Token: 0x0600078B RID: 1931 RVA: 0x000437E1 File Offset: 0x000419E1
		// (set) Token: 0x0600078C RID: 1932 RVA: 0x000437E9 File Offset: 0x000419E9
		[TypeConverter(typeof(EditBoxImageIndexConverter))]
		[Editor(typeof(EditBoxImageIndexEditor), typeof(UITypeEditor))]
		[DefaultValue(-1)]
		[Description("The image list index value of the image to display in the control.")]
		[Localizable(true)]
		public int ImageIndex
		{
			get
			{
				return this.c;
			}
			set
			{
				if (this.c != value)
				{
					this.c = value;
					this.n();
				}
			}
		}

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x0600078D RID: 1933 RVA: 0x00043801 File Offset: 0x00041A01
		// (set) Token: 0x0600078E RID: 1934 RVA: 0x00043809 File Offset: 0x00041A09
		[TypeConverter(typeof(EditBoxImageIndexConverter))]
		[DefaultValue("")]
		[Editor(typeof(EditBoxImageIndexEditor), typeof(UITypeEditor))]
		public string ImageKey
		{
			get
			{
				return this.a;
			}
			set
			{
				if (value == null)
				{
					value = global::a.a("");
				}
				if (this.a != value)
				{
					if (value.Length > 0)
					{
						this.c = -1;
					}
					this.a = value;
					this.n();
				}
			}
		}

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x0600078F RID: 1935 RVA: 0x00043845 File Offset: 0x00041A45
		// (set) Token: 0x06000790 RID: 1936 RVA: 0x0004384D File Offset: 0x00041A4D
		[DefaultValue(null)]
		[Description("The ImageList that contains the images used in the control.")]
		public ImageList ImageList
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
					this.OnImageListChanged(EventArgs.Empty);
					this.n();
				}
			}
		}

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x06000791 RID: 1937 RVA: 0x00043870 File Offset: 0x00041A70
		// (set) Token: 0x06000792 RID: 1938 RVA: 0x00043878 File Offset: 0x00041A78
		[Description("Indicates whether the control should display an image.")]
		[DefaultValue(true)]
		public virtual bool HasImage
		{
			get
			{
				return this.h;
			}
			set
			{
				if (this.h != value)
				{
					this.h = value;
					this.n();
				}
			}
		}

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x06000793 RID: 1939 RVA: 0x00043890 File Offset: 0x00041A90
		// (set) Token: 0x06000794 RID: 1940 RVA: 0x00043898 File Offset: 0x00041A98
		[Description("Indicates whether the control should display text.")]
		[DefaultValue(true)]
		public virtual bool HasText
		{
			get
			{
				return this.i;
			}
			set
			{
				if (this.i != value)
				{
					this.i = value;
					this.n();
				}
			}
		}

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x06000795 RID: 1941 RVA: 0x000438B0 File Offset: 0x00041AB0
		// (set) Token: 0x06000796 RID: 1942 RVA: 0x000438B8 File Offset: 0x00041AB8
		[DefaultValue(ImageHorizontalAlignment.BeforeText)]
		[Description("Determines the horizontal alignment of the image.")]
		public ImageHorizontalAlignment ImageHorizontalAlignment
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
					this.n();
				}
			}
		}

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x06000797 RID: 1943 RVA: 0x000438D0 File Offset: 0x00041AD0
		// (set) Token: 0x06000798 RID: 1944 RVA: 0x000438D8 File Offset: 0x00041AD8
		[DefaultValue(ImageVerticalAlignment.Center)]
		[Description("Determines the vertical alignment of the image.")]
		public ImageVerticalAlignment ImageVerticalAlignment
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(ImageVerticalAlignment), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value == ImageVerticalAlignment.Empty)
				{
					value = ImageVerticalAlignment.Center;
				}
				if (this.a != value)
				{
					this.a = value;
					this.n();
				}
			}
		}

		// Token: 0x06000799 RID: 1945 RVA: 0x00043914 File Offset: 0x00041B14
		private void o()
		{
			if (this.TextBox != null)
			{
				switch (this.TextAlignment)
				{
				case TextAlignment.Center:
					this.TextBox.TextAlign = HorizontalAlignment.Center;
					return;
				case TextAlignment.Far:
					this.TextBox.TextAlign = HorizontalAlignment.Right;
					return;
				default:
					this.TextBox.TextAlign = HorizontalAlignment.Left;
					break;
				}
			}
		}

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x0600079A RID: 1946 RVA: 0x00043968 File Offset: 0x00041B68
		// (set) Token: 0x0600079B RID: 1947 RVA: 0x0004397F File Offset: 0x00041B7F
		[Description("Determines how the text is aligned in the control.")]
		public TextAlignment TextAlignment
		{
			get
			{
				if (this.a == TextAlignment.Empty)
				{
					return this.DefaultTextAlignment;
				}
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(TextAlignment), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.a != value)
				{
					this.a = value;
					this.o();
				}
			}
		}

		// Token: 0x0600079C RID: 1948 RVA: 0x000439B4 File Offset: 0x00041BB4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeTextAlignment()
		{
			return this.a != TextAlignment.Empty;
		}

		// Token: 0x0600079D RID: 1949 RVA: 0x000439C2 File Offset: 0x00041BC2
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetTextAlignment()
		{
			this.TextAlignment = TextAlignment.Empty;
		}

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x0600079E RID: 1950 RVA: 0x000439CB File Offset: 0x00041BCB
		protected virtual TextAlignment DefaultTextAlignment
		{
			get
			{
				return TextAlignment.Near;
			}
		}

		// Token: 0x1700015B RID: 347
		// (get) Token: 0x0600079F RID: 1951 RVA: 0x000439CE File Offset: 0x00041BCE
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("The ControlStyle object used to draw buttons and scroll bars in the control.")]
		public ControlStyle ControlStyle
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x060007A0 RID: 1952 RVA: 0x000439D6 File Offset: 0x00041BD6
		[UIPermission(SecurityAction.Assert, Window = UIPermissionWindow.AllWindows)]
		protected override bool IsInputChar(char charCode)
		{
			return char.IsLetterOrDigit(charCode) || base.IsInputChar(charCode);
		}

		// Token: 0x1700015C RID: 348
		// (get) Token: 0x060007A1 RID: 1953 RVA: 0x000439E9 File Offset: 0x00041BE9
		// (set) Token: 0x060007A2 RID: 1954 RVA: 0x000439F1 File Offset: 0x00041BF1
		[Description("Indicates whether text in the edit box is read-only.")]
		[DefaultValue(false)]
		public bool ReadOnly
		{
			get
			{
				return this.j;
			}
			set
			{
				if (this.j != value)
				{
					this.j = value;
					if (this.a != null)
					{
						this.a.ReadOnly = value;
						base.Invalidate();
					}
					this.OnReadOnlyChanged(EventArgs.Empty);
				}
			}
		}

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x060007A3 RID: 1955 RVA: 0x00043A28 File Offset: 0x00041C28
		// (set) Token: 0x060007A4 RID: 1956 RVA: 0x00043A30 File Offset: 0x00041C30
		[Description("Determines which button style will be used in the control.")]
		[DefaultValue(EditButtonStyle.NoButton)]
		public EditButtonStyle ButtonStyle
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(EditButtonStyle), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.a != value)
				{
					this.a = value;
					this.n();
				}
			}
		}

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x060007A5 RID: 1957 RVA: 0x00043A65 File Offset: 0x00041C65
		// (set) Token: 0x060007A6 RID: 1958 RVA: 0x00043A6D File Offset: 0x00041C6D
		[DefaultValue(null)]
		[Description("The image drawn in the button when the ButtonStyle property is set to Image.")]
		[Editor(typeof(ImageEditor), typeof(UITypeEditor))]
		public Image ButtonImage
		{
			get
			{
				return this.c;
			}
			set
			{
				if (this.c != value)
				{
					this.c = value;
					if (this.a == EditButtonStyle.Image)
					{
						this.n();
					}
				}
			}
		}

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x060007A7 RID: 1959 RVA: 0x00043A8E File Offset: 0x00041C8E
		// (set) Token: 0x060007A8 RID: 1960 RVA: 0x00043A96 File Offset: 0x00041C96
		[DefaultValue("")]
		[Description("The text drawn in the button when ButtonStyle.TextButton is used.")]
		public string ButtonText
		{
			get
			{
				return this.b;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException();
				}
				if (this.b != value)
				{
					this.b = value;
					if (this.a == EditButtonStyle.TextButton)
					{
						this.n();
					}
				}
			}
		}

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x060007A9 RID: 1961 RVA: 0x00043AC5 File Offset: 0x00041CC5
		// (set) Token: 0x060007AA RID: 1962 RVA: 0x00043ADC File Offset: 0x00041CDC
		[Description("The font of the text displayed in the button area of the control.")]
		public Font ButtonFont
		{
			get
			{
				if (this.a == null)
				{
					return this.Font;
				}
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
					if (this.a == EditButtonStyle.TextButton)
					{
						this.n();
					}
				}
			}
		}

		// Token: 0x060007AB RID: 1963 RVA: 0x00043AFD File Offset: 0x00041CFD
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeButtonFont()
		{
			return this.a != null;
		}

		// Token: 0x060007AC RID: 1964 RVA: 0x00043B0B File Offset: 0x00041D0B
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetButtonFont()
		{
			this.ButtonFont = null;
		}

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x060007AD RID: 1965 RVA: 0x00043B14 File Offset: 0x00041D14
		// (set) Token: 0x060007AE RID: 1966 RVA: 0x00043B1C File Offset: 0x00041D1C
		[Description("Indicates the size in which button images should be drawn.")]
		public Size ButtonImageSize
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
					if (this.a == EditButtonStyle.Image)
					{
						this.n();
					}
				}
			}
		}

		// Token: 0x060007AF RID: 1967 RVA: 0x00043B42 File Offset: 0x00041D42
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeButtonImageSize()
		{
			return !this.a.IsEmpty;
		}

		// Token: 0x060007B0 RID: 1968 RVA: 0x00043B52 File Offset: 0x00041D52
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetButtonImageSize()
		{
			this.ButtonImageSize = new Size(0, 0);
		}

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x060007B1 RID: 1969 RVA: 0x00043B61 File Offset: 0x00041D61
		// (set) Token: 0x060007B2 RID: 1970 RVA: 0x00043B69 File Offset: 0x00041D69
		[Description("The image list index value of the image drawn in the button when ButtonStyle.Image is used.")]
		[Editor(typeof(EditBoxImageIndexEditor), typeof(UITypeEditor))]
		[TypeConverter(typeof(EditBoxImageIndexConverter))]
		[DefaultValue(-1)]
		public virtual int ButtonImageIndex
		{
			get
			{
				return this.d;
			}
			set
			{
				if (this.d != value)
				{
					this.d = value;
					if (this.d != -1)
					{
						this.c = global::a.a("");
					}
					if (this.a == EditButtonStyle.Image)
					{
						this.n();
					}
				}
			}
		}

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x060007B3 RID: 1971 RVA: 0x00043BA3 File Offset: 0x00041DA3
		// (set) Token: 0x060007B4 RID: 1972 RVA: 0x00043BAC File Offset: 0x00041DAC
		[TypeConverter(typeof(EditBoxImageIndexConverter))]
		[DefaultValue("")]
		[Editor(typeof(EditBoxImageIndexEditor), typeof(UITypeEditor))]
		public virtual string ButtonImageKey
		{
			get
			{
				return this.c;
			}
			set
			{
				if (value == null)
				{
					value = global::a.a("");
				}
				if (this.c != value)
				{
					this.c = value;
					if (this.c.Length > 0)
					{
						this.d = -1;
					}
					if (this.a == EditButtonStyle.Image)
					{
						this.n();
					}
				}
			}
		}

		// Token: 0x060007B5 RID: 1973 RVA: 0x00043C04 File Offset: 0x00041E04
		private Image p()
		{
			if (this.c != null)
			{
				return this.c;
			}
			if (this.a != null && this.d >= 0 && this.d < this.a.Images.Count)
			{
				return this.a.Images[this.d];
			}
			return null;
		}

		// Token: 0x1400004B RID: 75
		// (add) Token: 0x060007B6 RID: 1974 RVA: 0x00043C61 File Offset: 0x00041E61
		// (remove) Token: 0x060007B7 RID: 1975 RVA: 0x00043C74 File Offset: 0x00041E74
		[Description("Event fired when the user clicks in the button of the control")]
		public event EventHandler ButtonClick
		{
			add
			{
				base.Events.AddHandler(EditBase.b, value);
			}
			remove
			{
				base.Events.RemoveHandler(EditBase.b, value);
			}
		}

		// Token: 0x060007B8 RID: 1976 RVA: 0x00043C88 File Offset: 0x00041E88
		protected virtual void OnButtonClick(EventArgs e)
		{
			EventHandler eventHandler = base.Events[EditBase.b] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x1400004C RID: 76
		// (add) Token: 0x060007B9 RID: 1977 RVA: 0x00043CB6 File Offset: 0x00041EB6
		// (remove) Token: 0x060007BA RID: 1978 RVA: 0x00043CC9 File Offset: 0x00041EC9
		[Description("Event fired when the ReadOnly property changes")]
		public event EventHandler ReadOnlyChanged
		{
			add
			{
				base.Events.AddHandler(EditBase.a, value);
			}
			remove
			{
				base.Events.RemoveHandler(EditBase.a, value);
			}
		}

		// Token: 0x060007BB RID: 1979 RVA: 0x00043CDC File Offset: 0x00041EDC
		protected virtual void OnReadOnlyChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[EditBase.a] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x060007BC RID: 1980 RVA: 0x00043D0A File Offset: 0x00041F0A
		private EditButton c(int A_1)
		{
			if (this.a == EditButtonType.SingleButton)
			{
				return EditButton.Button;
			}
			if (A_1 == 0)
			{
				return EditButton.UpButton;
			}
			return EditButton.DownButton;
		}

		// Token: 0x060007BD RID: 1981 RVA: 0x00043D1C File Offset: 0x00041F1C
		private void d(int A_1)
		{
			EditButton editButton = this.c(A_1);
			this.OnButtonClick(this.c(A_1));
			if (editButton == EditButton.Button)
			{
				this.OnButtonClick(EventArgs.Empty);
			}
		}

		// Token: 0x060007BE RID: 1982 RVA: 0x00043D4C File Offset: 0x00041F4C
		protected virtual void OnButtonClick(EditButton editButton)
		{
		}

		// Token: 0x060007BF RID: 1983 RVA: 0x00043D50 File Offset: 0x00041F50
		private void a(int A_1, MouseEventArgs A_2)
		{
			if (this.ButtonEnabled)
			{
				EditButton editButton = this.c(A_1);
				this.OnButtonMouseDown(editButton);
				if (editButton == EditButton.DownButton)
				{
					this.u();
					return;
				}
				if (editButton == EditButton.UpButton)
				{
					this.t();
				}
			}
		}

		// Token: 0x060007C0 RID: 1984 RVA: 0x00043D89 File Offset: 0x00041F89
		protected virtual void OnButtonMouseDown(EditButton editButton)
		{
		}

		// Token: 0x1400004D RID: 77
		// (add) Token: 0x060007C1 RID: 1985 RVA: 0x00043D8B File Offset: 0x00041F8B
		// (remove) Token: 0x060007C2 RID: 1986 RVA: 0x00043D9E File Offset: 0x00041F9E
		[Description("Event fired when the ImageList property changes.")]
		public event EventHandler ImageListChanged
		{
			add
			{
				base.Events.AddHandler(EditBase.c, value);
			}
			remove
			{
				base.Events.RemoveHandler(EditBase.c, value);
			}
		}

		// Token: 0x060007C3 RID: 1987 RVA: 0x00043DB4 File Offset: 0x00041FB4
		protected virtual void OnImageListChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[EditBase.c] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x060007C4 RID: 1988 RVA: 0x00043DE2 File Offset: 0x00041FE2
		internal bool q()
		{
			return this.UseHighlightColorCore;
		}

		// Token: 0x060007C5 RID: 1989 RVA: 0x00043DEA File Offset: 0x00041FEA
		internal void b(bool A_1)
		{
			this.UseHighlightColorCore = A_1;
		}

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x060007C6 RID: 1990 RVA: 0x00043DF3 File Offset: 0x00041FF3
		// (set) Token: 0x060007C7 RID: 1991 RVA: 0x00043E05 File Offset: 0x00042005
		[EditorBrowsable(EditorBrowsableState.Never)]
		protected virtual bool UseHighlightColorCore
		{
			get
			{
				return this.k && this.Focused;
			}
			set
			{
				if (this.k != value)
				{
					this.k = value;
					base.Invalidate();
				}
			}
		}

		// Token: 0x060007C8 RID: 1992 RVA: 0x00043E1D File Offset: 0x0004201D
		protected override void OnSystemColorsChanged(EventArgs e)
		{
			base.OnSystemColorsChanged(e);
			if (this.a != null)
			{
				this.a.a().b();
				this.a.b();
			}
			this.n();
		}

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x060007C9 RID: 1993 RVA: 0x00043E4F File Offset: 0x0004204F
		// (set) Token: 0x060007CA RID: 1994 RVA: 0x00043E57 File Offset: 0x00042057
		public override ContextMenu ContextMenu
		{
			get
			{
				return base.ContextMenu;
			}
			set
			{
				base.ContextMenu = value;
				if (this.a != null)
				{
					this.a.ContextMenu = value;
				}
			}
		}

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x060007CB RID: 1995 RVA: 0x00043E74 File Offset: 0x00042074
		TextBox ITextBoxOwner.TextBoxControl
		{
			get
			{
				return this.TextBox;
			}
		}

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x060007CC RID: 1996 RVA: 0x00043E7C File Offset: 0x0004207C
		// (set) Token: 0x060007CD RID: 1997 RVA: 0x00043E84 File Offset: 0x00042084
		bool ITextBoxOwner.UseDefaultMenu
		{
			get
			{
				return this.l;
			}
			set
			{
				if (this.l != value)
				{
					this.l = value;
					if (this.TextBox != null)
					{
						if (this.l)
						{
							this.TextBox.ContextMenu = null;
							return;
						}
						this.TextBox.ContextMenu = new ContextMenu();
					}
				}
			}
		}

		// Token: 0x060007CE RID: 1998 RVA: 0x00043EC4 File Offset: 0x000420C4
		private void r()
		{
			if (this.a == null)
			{
				this.a = new Timer();
				this.a.Enabled = false;
				this.a.Interval = 300;
				this.a.Tick += this.l;
			}
		}

		// Token: 0x060007CF RID: 1999 RVA: 0x00043F17 File Offset: 0x00042117
		private void s()
		{
			if (this.a != null)
			{
				this.e = 0;
				this.a.Stop();
				this.a.Enabled = false;
				this.a.Dispose();
				this.a = null;
			}
		}

		// Token: 0x060007D0 RID: 2000 RVA: 0x00043F51 File Offset: 0x00042151
		internal void t()
		{
			if (this.j)
			{
				return;
			}
			this.m = base.Capture;
			this.e = 1;
			this.OnButtonClick(EditButton.UpButton);
			this.r();
			this.a.Enabled = true;
		}

		// Token: 0x060007D1 RID: 2001 RVA: 0x00043F88 File Offset: 0x00042188
		internal void u()
		{
			if (this.j)
			{
				return;
			}
			this.m = base.Capture;
			this.e = 2;
			this.OnButtonClick(EditButton.DownButton);
			this.r();
			this.a.Enabled = true;
		}

		// Token: 0x060007D2 RID: 2002 RVA: 0x00043FBF File Offset: 0x000421BF
		internal void v()
		{
			this.s();
		}

		// Token: 0x060007D3 RID: 2003 RVA: 0x00043FC7 File Offset: 0x000421C7
		internal void w()
		{
			if (this.e > 0)
			{
				this.e = -this.e;
			}
		}

		// Token: 0x060007D4 RID: 2004 RVA: 0x00043FDF File Offset: 0x000421DF
		internal void x()
		{
			if (this.e < 0)
			{
				this.e = -this.e;
			}
		}

		// Token: 0x060007D5 RID: 2005 RVA: 0x00043FF8 File Offset: 0x000421F8
		private void l(object A_1, EventArgs A_2)
		{
			if (this.m && !base.Capture)
			{
				this.s();
				return;
			}
			if (this.e >= 0)
			{
				if (this.e == 1)
				{
					this.OnButtonClick(EditButton.UpButton);
				}
				else
				{
					this.OnButtonClick(EditButton.DownButton);
				}
				this.a.Interval = 150;
			}
		}

		// Token: 0x060007D6 RID: 2006 RVA: 0x0004404E File Offset: 0x0004224E
		public void AppendText(string text)
		{
			if (this.TextBox != null)
			{
				this.TextBox.AppendText(text);
				return;
			}
			this.Text += text;
		}

		// Token: 0x060007D7 RID: 2007 RVA: 0x00044077 File Offset: 0x00042277
		public void Clear()
		{
			if (this.TextBox != null)
			{
				this.TextBox.Clear();
				return;
			}
			this.Text = global::a.a("");
		}

		// Token: 0x060007D8 RID: 2008 RVA: 0x0004409D File Offset: 0x0004229D
		public void ClearUndo()
		{
			if (this.TextBox != null)
			{
				this.TextBox.ClearUndo();
			}
		}

		// Token: 0x060007D9 RID: 2009 RVA: 0x000440B2 File Offset: 0x000422B2
		public void Copy()
		{
			if (this.TextBox != null)
			{
				this.TextBox.Copy();
				return;
			}
			Clipboard.SetDataObject(this.Text, true);
		}

		// Token: 0x060007DA RID: 2010 RVA: 0x000440D4 File Offset: 0x000422D4
		public void Cut()
		{
			if (this.TextBox != null)
			{
				this.TextBox.Cut();
				return;
			}
			Clipboard.SetDataObject(this.Text, true);
			this.Text = global::a.a("");
		}

		// Token: 0x060007DB RID: 2011 RVA: 0x00044108 File Offset: 0x00042308
		public void Paste()
		{
			UIPermission uipermission = new UIPermission(UIPermissionClipboard.AllClipboard);
			uipermission.Assert();
			try
			{
				if (this.TextBox != null)
				{
					this.TextBox.Paste();
				}
				else
				{
					IDataObject dataObject = Clipboard.GetDataObject();
					if (dataObject != null && dataObject.GetDataPresent(typeof(string)))
					{
						this.Text = (string)dataObject.GetData(typeof(string));
					}
				}
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
		}

		// Token: 0x060007DC RID: 2012 RVA: 0x00044188 File Offset: 0x00042388
		public void Select(int start, int length)
		{
			if (this.TextBox != null)
			{
				this.TextBox.Select(start, length);
			}
		}

		// Token: 0x060007DD RID: 2013 RVA: 0x0004419F File Offset: 0x0004239F
		public void SelectAll()
		{
			if (this.TextBox != null)
			{
				this.TextBox.SelectAll();
			}
		}

		// Token: 0x060007DE RID: 2014 RVA: 0x000441B4 File Offset: 0x000423B4
		public void Undo()
		{
			if (this.TextBox != null)
			{
				this.TextBox.Undo();
			}
		}

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x060007DF RID: 2015 RVA: 0x000441C9 File Offset: 0x000423C9
		// (set) Token: 0x060007E0 RID: 2016 RVA: 0x000441D1 File Offset: 0x000423D1
		[DefaultValue(CharacterCasing.Normal)]
		[Description("Indicates whether the edit control modifies the case of characters as they are typed.")]
		public virtual CharacterCasing CharacterCasing
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
				if (this.TextBox != null)
				{
					this.TextBox.CharacterCasing = value;
				}
			}
		}

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x060007E1 RID: 2017 RVA: 0x000441EE File Offset: 0x000423EE
		[Browsable(false)]
		public bool CanUndo
		{
			get
			{
				return this.TextBox != null && this.TextBox.CanUndo;
			}
		}

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x060007E2 RID: 2018 RVA: 0x00044205 File Offset: 0x00042405
		// (set) Token: 0x060007E3 RID: 2019 RVA: 0x0004420D File Offset: 0x0004240D
		[Description("Indicates whether the selected text in the edit control remains highlighted when the control loses focus.")]
		[DefaultValue(true)]
		public bool HideSelection
		{
			get
			{
				return this.n;
			}
			set
			{
				this.n = value;
				if (this.TextBox != null)
				{
					this.TextBox.HideSelection = value;
				}
			}
		}

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x060007E4 RID: 2020 RVA: 0x0004422A File Offset: 0x0004242A
		// (set) Token: 0x060007E5 RID: 2021 RVA: 0x00044232 File Offset: 0x00042432
		[DefaultValue(32767)]
		[Description("Indicates the maximum number of characters the user can type into the edit control.")]
		public int MaxLength
		{
			get
			{
				return this.f;
			}
			set
			{
				this.f = value;
				if (this.TextBox != null)
				{
					this.TextBox.MaxLength = value;
				}
			}
		}

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x060007E6 RID: 2022 RVA: 0x0004424F File Offset: 0x0004244F
		// (set) Token: 0x060007E7 RID: 2023 RVA: 0x0004426B File Offset: 0x0004246B
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public bool Modified
		{
			get
			{
				if (this.TextBox != null)
				{
					return this.TextBox.Modified;
				}
				return this.o;
			}
			set
			{
				if (this.TextBox != null)
				{
					this.TextBox.Modified = value;
					return;
				}
				this.o = value;
			}
		}

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x060007E8 RID: 2024 RVA: 0x00044289 File Offset: 0x00042489
		// (set) Token: 0x060007E9 RID: 2025 RVA: 0x000442C7 File Offset: 0x000424C7
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public string SelectedText
		{
			get
			{
				if (this.TextBox is MaskEdit)
				{
					return ((MaskEdit)this.TextBox).SelectedText;
				}
				if (this.TextBox != null)
				{
					return this.TextBox.SelectedText;
				}
				return global::a.a("");
			}
			set
			{
				if (this.TextBox != null)
				{
					this.TextBox.SelectedText = value;
				}
			}
		}

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x060007EA RID: 2026 RVA: 0x000442DD File Offset: 0x000424DD
		// (set) Token: 0x060007EB RID: 2027 RVA: 0x000442F4 File Offset: 0x000424F4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public int SelectionLength
		{
			get
			{
				if (this.TextBox != null)
				{
					return this.TextBox.SelectionLength;
				}
				return 0;
			}
			set
			{
				if (this.TextBox != null)
				{
					this.TextBox.SelectionLength = value;
				}
			}
		}

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x060007EC RID: 2028 RVA: 0x0004430A File Offset: 0x0004250A
		// (set) Token: 0x060007ED RID: 2029 RVA: 0x00044321 File Offset: 0x00042521
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public int SelectionStart
		{
			get
			{
				if (this.TextBox != null)
				{
					return this.TextBox.SelectionStart;
				}
				return 0;
			}
			set
			{
				if (this.TextBox != null)
				{
					this.TextBox.SelectionStart = value;
				}
			}
		}

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x060007EE RID: 2030 RVA: 0x00044337 File Offset: 0x00042537
		[Browsable(false)]
		public int TextLength
		{
			get
			{
				if (this.TextBox != null)
				{
					return this.TextBox.TextLength;
				}
				return this.Text.Length;
			}
		}

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x060007EF RID: 2031 RVA: 0x00044358 File Offset: 0x00042558
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public override bool AutoScroll
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x060007F0 RID: 2032 RVA: 0x0004435B File Offset: 0x0004255B
		// (set) Token: 0x060007F1 RID: 2033 RVA: 0x00044364 File Offset: 0x00042564
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new Size AutoScrollMargin
		{
			get
			{
				return new Size(0, 0);
			}
			set
			{
			}
		}

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x060007F2 RID: 2034 RVA: 0x00044366 File Offset: 0x00042566
		// (set) Token: 0x060007F3 RID: 2035 RVA: 0x0004436F File Offset: 0x0004256F
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new Size AutoScrollMinSize
		{
			get
			{
				return new Size(0, 0);
			}
			set
			{
			}
		}

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x060007F4 RID: 2036 RVA: 0x00044374 File Offset: 0x00042574
		// (set) Token: 0x060007F5 RID: 2037 RVA: 0x0004438A File Offset: 0x0004258A
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new Point AutoScrollPosition
		{
			get
			{
				return default(Point);
			}
			set
			{
			}
		}

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x060007F6 RID: 2038 RVA: 0x0004438C File Offset: 0x0004258C
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new ScrollableControl.DockPaddingEdges DockPadding
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x060007F7 RID: 2039 RVA: 0x0004438F File Offset: 0x0004258F
		// (set) Token: 0x060007F8 RID: 2040 RVA: 0x00044397 File Offset: 0x00042597
		[Description("Indicates whether the button in the control can respond to user interaction.")]
		[DefaultValue(true)]
		public bool ButtonEnabled
		{
			get
			{
				return this.p;
			}
			set
			{
				if (this.p != value)
				{
					this.p = value;
					base.Invalidate();
				}
			}
		}

		// Token: 0x17000177 RID: 375
		// (get) Token: 0x060007F9 RID: 2041 RVA: 0x000443B0 File Offset: 0x000425B0
		[Browsable(false)]
		public int PreferredHeight
		{
			get
			{
				JNSDD jnsdd = this.a.a(GridStyleArea.EditControls);
				int num = this.j();
				Image image = this.k();
				int num2 = num;
				if (image != null)
				{
					int num3 = image.Height + 2;
					if (this.a == ImageVerticalAlignment.BottomOfText || this.a == ImageVerticalAlignment.TopOfText)
					{
						num3 += num + 1;
					}
					if (num3 > num2)
					{
						num2 = num3;
					}
				}
				if (this.a == EditButtonStyle.Image && this.a == EditButtonType.SingleButton)
				{
					int num3 = this.a.Height;
					if (num3 == 0)
					{
						Image image2 = this.p();
						if (image2 != null)
						{
							num3 = image2.Height;
						}
					}
					if (jnsdd.a())
					{
						num3 += 2;
					}
					else if (jnsdd.b)
					{
						num3 += 4;
					}
					else
					{
						ButtonAppearance buttonAppearance = this.a.ButtonAppearance;
						if (buttonAppearance == ButtonAppearance.Regular)
						{
							num3 += 4;
						}
						else
						{
							num3 += 2;
						}
					}
					if (num3 > num2)
					{
						num2 = num3;
					}
				}
				if (this.BorderStyle != BorderStyle.None || this.a == HoverMode.Highlight)
				{
					num2 += 4;
				}
				else
				{
					num2 += 2;
				}
				return num2;
			}
		}

		// Token: 0x060007FA RID: 2042 RVA: 0x000444A7 File Offset: 0x000426A7
		private void a(object A_1, ColorSchemeChangedEventArgs A_2)
		{
			if (A_2.ColorScheme == null || A_2.ColorScheme == this.y())
			{
				this.OnColorSchemeChanged();
			}
		}

		// Token: 0x060007FB RID: 2043 RVA: 0x000444C5 File Offset: 0x000426C5
		private JanusColorScheme y()
		{
			if (this.a != null)
			{
				return this.a.ColorSchemes[this.d];
			}
			return null;
		}

		// Token: 0x060007FC RID: 2044 RVA: 0x000444E8 File Offset: 0x000426E8
		[EditorBrowsable(EditorBrowsableState.Never)]
		protected virtual void OnColorSchemeChanged()
		{
			JanusColorScheme a_ = this.y();
			if (this.a != null)
			{
				this.a.a(a_);
				this.a.d();
				this.a.a().b();
			}
			if (this.a != null)
			{
				this.a.BackColor = this.BackColor;
				this.a.ForeColor = this.ForeColor;
			}
			this.n();
		}

		// Token: 0x17000178 RID: 376
		// (get) Token: 0x060007FD RID: 2045 RVA: 0x0004455B File Offset: 0x0004275B
		// (set) Token: 0x060007FE RID: 2046 RVA: 0x00044564 File Offset: 0x00042764
		[DefaultValue(null)]
		public VisualStyleManager VisualStyleManager
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					if (this.a != null)
					{
						this.a.ColorSchemeChanged -= this.a;
						this.a = null;
						this.OnColorSchemeChanged();
					}
					this.a = value;
					this.OnColorSchemeChanged();
					if (this.a != null)
					{
						this.a.ColorSchemeChanged += this.a;
					}
				}
			}
		}

		// Token: 0x17000179 RID: 377
		// (get) Token: 0x060007FF RID: 2047 RVA: 0x000445D2 File Offset: 0x000427D2
		// (set) Token: 0x06000800 RID: 2048 RVA: 0x000445DA File Offset: 0x000427DA
		[DefaultValue(null)]
		public string ColorScheme
		{
			get
			{
				return this.d;
			}
			set
			{
				if (this.d != value)
				{
					this.d = value;
					this.OnColorSchemeChanged();
				}
			}
		}

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x06000801 RID: 2049 RVA: 0x000445F7 File Offset: 0x000427F7
		// (set) Token: 0x06000802 RID: 2050 RVA: 0x000445FF File Offset: 0x000427FF
		string ISupportVisualStyles.ColorScheme
		{
			get
			{
				return this.ColorScheme;
			}
			set
			{
				this.ColorScheme = value;
			}
		}

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x06000803 RID: 2051 RVA: 0x00044608 File Offset: 0x00042808
		// (set) Token: 0x06000804 RID: 2052 RVA: 0x00044610 File Offset: 0x00042810
		VisualStyleManager ISupportVisualStyles.VisualStyleManager
		{
			get
			{
				return this.VisualStyleManager;
			}
			set
			{
				this.VisualStyleManager = value;
			}
		}

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x06000805 RID: 2053 RVA: 0x0004461C File Offset: 0x0004281C
		// (set) Token: 0x06000806 RID: 2054 RVA: 0x00044648 File Offset: 0x00042848
		public Color DisabledBackColor
		{
			get
			{
				JanusColorScheme janusColorScheme = this.y();
				if (janusColorScheme != null && !this.ShouldSerializeDisabledBackColor())
				{
					return janusColorScheme.DisabledColor;
				}
				return this.a;
			}
			set
			{
				if (value.A < 255)
				{
					throw new ArgumentException(global::a.a("ᒭᓒᓜᓊᓋᓕᓎᓍᒫᓊᓌᓔᒬᓘᓕᓘᓛᒉᓌᓊᓗᒉᓗᓘᓝᒉᓋᓎᒉᓝᓛᓊᓗᓜᓙᓊᓛᓎᓗᓝᒗ"));
				}
				if (this.a != value)
				{
					this.a = value;
					this.z();
				}
			}
		}

		// Token: 0x06000807 RID: 2055 RVA: 0x00044683 File Offset: 0x00042883
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeDisabledBackColor()
		{
			return this.a != SystemColors.Control;
		}

		// Token: 0x06000808 RID: 2056 RVA: 0x00044695 File Offset: 0x00042895
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetDisabledBackColor()
		{
			this.DisabledBackColor = SystemColors.Control;
		}

		// Token: 0x06000809 RID: 2057 RVA: 0x000446A2 File Offset: 0x000428A2
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeDisabledForeColor()
		{
			return this.b != SystemColors.GrayText;
		}

		// Token: 0x0600080A RID: 2058 RVA: 0x000446B4 File Offset: 0x000428B4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetDisabledForeColor()
		{
			this.DisabledForeColor = SystemColors.GrayText;
		}

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x0600080B RID: 2059 RVA: 0x000446C4 File Offset: 0x000428C4
		// (set) Token: 0x0600080C RID: 2060 RVA: 0x000446F0 File Offset: 0x000428F0
		public Color DisabledForeColor
		{
			get
			{
				JanusColorScheme janusColorScheme = this.y();
				if (janusColorScheme != null && !this.ShouldSerializeDisabledForeColor())
				{
					return janusColorScheme.GrayTextColor;
				}
				return this.b;
			}
			set
			{
				if (value.A < 255)
				{
					throw new ArgumentException(global::a.a("ᒭᓒᓜᓊᓋᓕᓎᓍᒯᓘᓛᓎᒬᓘᓕᓘᓛᒉᓌᓊᓗᒉᓗᓘᓝᒉᓋᓎᒉᓝᓛᓊᓗᓜᓙᓊᓛᓎᓗᓝᒗ"));
				}
				if (this.b != value)
				{
					this.b = value;
					this.z();
				}
			}
		}

		// Token: 0x0600080D RID: 2061 RVA: 0x0004472B File Offset: 0x0004292B
		private void z()
		{
			base.Invalidate();
		}

		// Token: 0x1700017E RID: 382
		// (get) Token: 0x0600080E RID: 2062 RVA: 0x00044733 File Offset: 0x00042933
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		[DefaultValue(ImageLayout.None)]
		public override ImageLayout BackgroundImageLayout
		{
			get
			{
				return ImageLayout.None;
			}
		}

		// Token: 0x1700017F RID: 383
		// (get) Token: 0x0600080F RID: 2063 RVA: 0x00044736 File Offset: 0x00042936
		// (set) Token: 0x06000810 RID: 2064 RVA: 0x0004473E File Offset: 0x0004293E
		public override ContextMenuStrip ContextMenuStrip
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
				if (this.a != null)
				{
					this.a.ContextMenuStrip = this.a;
					return;
				}
				base.ContextMenuStrip = this.a;
			}
		}

		// Token: 0x17000180 RID: 384
		// (get) Token: 0x06000811 RID: 2065 RVA: 0x0004476D File Offset: 0x0004296D
		// (set) Token: 0x06000812 RID: 2066 RVA: 0x00044775 File Offset: 0x00042975
		[DefaultValue(true)]
		public virtual bool ShortcutsEnabled
		{
			get
			{
				return this.q;
			}
			set
			{
				this.q = value;
				if (this.TextBox != null)
				{
					this.TextBox.ShortcutsEnabled = value;
				}
			}
		}

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x06000813 RID: 2067 RVA: 0x00044792 File Offset: 0x00042992
		// (set) Token: 0x06000814 RID: 2068 RVA: 0x0004479A File Offset: 0x0004299A
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new Padding Padding
		{
			get
			{
				return new Padding(0);
			}
			set
			{
			}
		}

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x06000815 RID: 2069 RVA: 0x0004479C File Offset: 0x0004299C
		// (set) Token: 0x06000816 RID: 2070 RVA: 0x0004479F File Offset: 0x0004299F
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public new AutoScaleMode AutoScaleMode
		{
			get
			{
				return AutoScaleMode.None;
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x06000817 RID: 2071 RVA: 0x000447A8 File Offset: 0x000429A8
		// (set) Token: 0x06000818 RID: 2072 RVA: 0x000447BE File Offset: 0x000429BE
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		public new SizeF AutoScaleDimensions
		{
			get
			{
				return default(SizeF);
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x1400004E RID: 78
		// (add) Token: 0x06000819 RID: 2073 RVA: 0x000447C5 File Offset: 0x000429C5
		// (remove) Token: 0x0600081A RID: 2074 RVA: 0x000447C7 File Offset: 0x000429C7
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler AutoSizeChanged
		{
			add
			{
			}
			remove
			{
			}
		}

		// Token: 0x1400004F RID: 79
		// (add) Token: 0x0600081B RID: 2075 RVA: 0x000447C9 File Offset: 0x000429C9
		// (remove) Token: 0x0600081C RID: 2076 RVA: 0x000447CB File Offset: 0x000429CB
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event ScrollEventHandler Scroll
		{
			add
			{
			}
			remove
			{
			}
		}

		// Token: 0x0600081D RID: 2077 RVA: 0x000447D0 File Offset: 0x000429D0
		protected override bool ProcessDialogKey(Keys keyData)
		{
			IJanusContainer janusContainer = JNSDI.a(this);
			return (janusContainer != null && janusContainer.PreProcessDialogKey(keyData)) || base.ProcessDialogKey(keyData);
		}

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x0600081E RID: 2078 RVA: 0x000447F9 File Offset: 0x000429F9
		// (set) Token: 0x0600081F RID: 2079 RVA: 0x00044819 File Offset: 0x00042A19
		public bool UseCompatibleTextRendering
		{
			get
			{
				if (this.a == null)
				{
					return VisualStyleManager.DefaultUseCompatibleTextRendering;
				}
				return this.a.Value;
			}
			set
			{
				if (this.a == null || this.a.Value != value)
				{
					this.a = new bool?(value);
					this.n();
				}
			}
		}

		// Token: 0x06000820 RID: 2080 RVA: 0x00044848 File Offset: 0x00042A48
		public bool ShouldSerializeUseCompatibleTextRendering()
		{
			return this.a != null;
		}

		// Token: 0x06000821 RID: 2081 RVA: 0x00044855 File Offset: 0x00042A55
		public void ResetUseCompatibleTextRendering()
		{
			this.a = null;
			this.n();
		}

		// Token: 0x06000822 RID: 2082 RVA: 0x0004486C File Offset: 0x00042A6C
		internal int A()
		{
			Graphics graphics = base.CreateGraphics();
			string text = this.Text;
			if (text.Length == 0)
			{
				text = global::a.a("ᒙ");
			}
			int num = (int)this.i().a(graphics, text, this.Font, this.b.Width).Height;
			graphics.Dispose();
			return (this.DisplayRectangle.Height - num) / 2 + num + 1;
		}

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x06000823 RID: 2083 RVA: 0x000448DF File Offset: 0x00042ADF
		// (set) Token: 0x06000824 RID: 2084 RVA: 0x00044900 File Offset: 0x00042B00
		[Localizable(false)]
		[Description("Specifies the color scheme used when VisualStyle of the control is Office2007.")]
		public Office2007ColorScheme Office2007ColorScheme
		{
			get
			{
				if (this.y() == null)
				{
					return this.a;
				}
				return JNSDI.a(this.y().Office2007ColorScheme);
			}
			set
			{
				if (!Enum.IsDefined(typeof(Office2007ColorScheme), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.a != value)
				{
					this.a = value;
					this.OnThemedAreasChanged(EventArgs.Empty);
					this.a.a().b();
					this.n();
				}
			}
		}

		// Token: 0x06000825 RID: 2085 RVA: 0x0004495B File Offset: 0x00042B5B
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeOffice2007ColorScheme()
		{
			return this.a != Office2007ColorScheme.Default;
		}

		// Token: 0x06000826 RID: 2086 RVA: 0x00044969 File Offset: 0x00042B69
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetOffice2007ColorScheme()
		{
			this.Office2007ColorScheme = Office2007ColorScheme.Default;
		}

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x06000827 RID: 2087 RVA: 0x00044972 File Offset: 0x00042B72
		// (set) Token: 0x06000828 RID: 2088 RVA: 0x00044990 File Offset: 0x00042B90
		[Description("Specifies the Color to be used as the base color for a custom Office2007 color scheme.")]
		[Localizable(false)]
		public Color Office2007CustomColor
		{
			get
			{
				if (this.y() == null)
				{
					return this.c;
				}
				return this.y().Office2007CustomColor;
			}
			set
			{
				if (!value.IsEmpty && value.A < 255)
				{
					throw new ArgumentException(global::a.a("ᒸᓏᓏᓒᓌᓎᒛᒙᒙᒠᒬᓞᓜᓝᓘᓖᒬᓘᓕᓘᓛᒉᓙᓛᓘᓙᓎᓛᓝᓢᒉᓌᓊᓗᒉᓗᓘᓝᒉᓌᓘᓗᓝᓊᓒᓗᒉᓜᓎᓖᓒᓝᓛᓊᓗᓜᓙᓊᓛᓎᓗᓝᒉᓌᓘᓕᓘᓛᓜᒗ"));
				}
				if (this.c != value)
				{
					this.c = value;
					this.OnThemedAreasChanged(EventArgs.Empty);
					this.a.a().b();
					this.n();
				}
			}
		}

		// Token: 0x06000829 RID: 2089 RVA: 0x000449FA File Offset: 0x00042BFA
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeOffice2007CustomColor()
		{
			return !this.c.IsEmpty;
		}

		// Token: 0x0600082A RID: 2090 RVA: 0x00044A0A File Offset: 0x00042C0A
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetOffice2007CustomColor()
		{
			this.Office2007CustomColor = Color.Empty;
		}

		// Token: 0x17000187 RID: 391
		// (get) Token: 0x0600082B RID: 2091 RVA: 0x00044A17 File Offset: 0x00042C17
		// (set) Token: 0x0600082C RID: 2092 RVA: 0x00044A1F File Offset: 0x00042C1F
		bool IRibbonEditControl.ActAsRibbonEditControl
		{
			get
			{
				return this.r;
			}
			set
			{
				if (this.r != value)
				{
					this.r = value;
					if (!this.ShouldSerializeBackColor())
					{
						this.ResetBackColor();
					}
					this.n();
				}
			}
		}

		// Token: 0x0400024C RID: 588
		private GridEXLicenseProvider.a a;

		// Token: 0x0400024D RID: 589
		private EditButtonType a;

		// Token: 0x0400024E RID: 590
		private JNSDJ[] a;

		// Token: 0x0400024F RID: 591
		private Rectangle a;

		// Token: 0x04000250 RID: 592
		private ControlStyle a;

		// Token: 0x04000251 RID: 593
		private TextBox a;

		// Token: 0x04000252 RID: 594
		private Timer a;

		// Token: 0x04000253 RID: 595
		private bool a;

		// Token: 0x04000254 RID: 596
		internal bool b;

		// Token: 0x04000255 RID: 597
		private VisualStyle a;

		// Token: 0x04000256 RID: 598
		private bool c;

		// Token: 0x04000257 RID: 599
		private bool d;

		// Token: 0x04000258 RID: 600
		private bool e;

		// Token: 0x04000259 RID: 601
		private int a;

		// Token: 0x0400025A RID: 602
		private int b;

		// Token: 0x0400025B RID: 603
		private HoverMode a;

		// Token: 0x0400025C RID: 604
		private BorderStyle a;

		// Token: 0x0400025D RID: 605
		private Rectangle b;

		// Token: 0x0400025E RID: 606
		private Rectangle c;

		// Token: 0x0400025F RID: 607
		private bool f;

		// Token: 0x04000260 RID: 608
		private ControlThemedAreas a;

		// Token: 0x04000261 RID: 609
		private EventHandler a;

		// Token: 0x04000262 RID: 610
		private bool g;

		// Token: 0x04000263 RID: 611
		private Image a;

		// Token: 0x04000264 RID: 612
		private Image b;

		// Token: 0x04000265 RID: 613
		private int c;

		// Token: 0x04000266 RID: 614
		private string a;

		// Token: 0x04000267 RID: 615
		private ImageList a;

		// Token: 0x04000268 RID: 616
		private bool h;

		// Token: 0x04000269 RID: 617
		private bool i;

		// Token: 0x0400026A RID: 618
		private ImageHorizontalAlignment a;

		// Token: 0x0400026B RID: 619
		private ImageVerticalAlignment a;

		// Token: 0x0400026C RID: 620
		private TextAlignment a;

		// Token: 0x0400026D RID: 621
		private bool j;

		// Token: 0x0400026E RID: 622
		private EditButtonStyle a;

		// Token: 0x0400026F RID: 623
		private Image c;

		// Token: 0x04000270 RID: 624
		private string b;

		// Token: 0x04000271 RID: 625
		private Font a;

		// Token: 0x04000272 RID: 626
		private Size a;

		// Token: 0x04000273 RID: 627
		private int d;

		// Token: 0x04000274 RID: 628
		private string c;

		// Token: 0x04000275 RID: 629
		private static readonly object a = new object();

		// Token: 0x04000276 RID: 630
		private static readonly object b = new object();

		// Token: 0x04000277 RID: 631
		private static readonly object c = new object();

		// Token: 0x04000278 RID: 632
		private bool k;

		// Token: 0x04000279 RID: 633
		private bool l;

		// Token: 0x0400027A RID: 634
		private int e;

		// Token: 0x0400027B RID: 635
		private bool m;

		// Token: 0x0400027C RID: 636
		private CharacterCasing a;

		// Token: 0x0400027D RID: 637
		private bool n;

		// Token: 0x0400027E RID: 638
		private int f;

		// Token: 0x0400027F RID: 639
		private bool o;

		// Token: 0x04000280 RID: 640
		private bool p;

		// Token: 0x04000281 RID: 641
		private VisualStyleManager a;

		// Token: 0x04000282 RID: 642
		private string d;

		// Token: 0x04000283 RID: 643
		private Color a;

		// Token: 0x04000284 RID: 644
		private Color b;

		// Token: 0x04000285 RID: 645
		private ContextMenuStrip a;

		// Token: 0x04000286 RID: 646
		private bool q;

		// Token: 0x04000287 RID: 647
		private bool? a;

		// Token: 0x04000288 RID: 648
		private Office2007ColorScheme a;

		// Token: 0x04000289 RID: 649
		private Color c = Color.Empty;

		// Token: 0x0400028A RID: 650
		private bool r;
	}
}
