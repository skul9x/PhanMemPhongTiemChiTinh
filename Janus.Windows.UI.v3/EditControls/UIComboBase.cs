using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Security;
using System.Security.Permissions;
using System.Windows.Forms;
using Janus.Windows.Common;
using Janus.Windows.EditControls.Design;
using Janus.Windows.UI;
using Janus.Windows.UI.CommandBars;
using Janus.Windows.UI.Design;
using Janus.Windows.UI.Internal;

namespace Janus.Windows.EditControls
{
	// Token: 0x0200002A RID: 42
	[LicenseProvider(typeof(UIBarsLicenseProvider))]
	[ToolboxItem(false)]
	[Designer(typeof(BaseEditControlDesigner))]
	public class UIComboBase : ContainerControl, JNSZ, JNSAA, JNSAB, IFormatStyleOwner, ITextBoxOwner, ISupportVisualStyles, IRibbonEditControl
	{
		// Token: 0x060008AB RID: 2219 RVA: 0x0002B72C File Offset: 0x0002992C
		public UIComboBase()
		{
			if (Assembly.GetCallingAssembly() != base.GetType().Assembly)
			{
				this.b();
			}
			this.f();
			this.B();
			VisualStyleManager.Office2007DefaultChanged += this.a;
			base.SetStyle(ControlStyles.ResizeRedraw, true);
			base.SetStyle(ControlStyles.UserPaint, true);
			base.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
			base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
			this.a = new JNSCN();
			this.a.c(this.a);
			this.a.CreateControl();
			this.a = new JNSCY();
			this.a.a(this.VisualStyle, this.n());
			this.a(null);
		}

		// Token: 0x060008AC RID: 2220 RVA: 0x0002B8BD File Offset: 0x00029ABD
		protected override void OnBindingContextChanged(EventArgs e)
		{
			base.OnBindingContextChanged(e);
		}

		// Token: 0x060008AD RID: 2221 RVA: 0x0002B8C6 File Offset: 0x00029AC6
		private void a(object A_1, EventArgs A_2)
		{
			this.a = null;
			base.Invalidate();
		}

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x060008AE RID: 2222 RVA: 0x0002B8D5 File Offset: 0x00029AD5
		TextBox ITextBoxOwner.TextBoxControl
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x060008AF RID: 2223 RVA: 0x0002B8DD File Offset: 0x00029ADD
		// (set) Token: 0x060008B0 RID: 2224 RVA: 0x0002B8E8 File Offset: 0x00029AE8
		bool ITextBoxOwner.UseDefaultMenu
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
					if (this.a != null)
					{
						if (!this.b && this.a.ContextMenu == this.c())
						{
							this.a.ContextMenu = null;
							return;
						}
						this.a.ContextMenu = this.c();
					}
				}
			}
		}

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x060008B1 RID: 2225 RVA: 0x0002B946 File Offset: 0x00029B46
		// (set) Token: 0x060008B2 RID: 2226 RVA: 0x0002B94E File Offset: 0x00029B4E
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

		// Token: 0x17000187 RID: 391
		// (get) Token: 0x060008B3 RID: 2227 RVA: 0x0002B957 File Offset: 0x00029B57
		// (set) Token: 0x060008B4 RID: 2228 RVA: 0x0002B95F File Offset: 0x00029B5F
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

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x060008B5 RID: 2229 RVA: 0x0002B968 File Offset: 0x00029B68
		Color JNSAB.FlatBorderColor
		{
			get
			{
				return this.FlatBorderColor;
			}
		}

		// Token: 0x060008B6 RID: 2230 RVA: 0x0002B970 File Offset: 0x00029B70
		void JNSAB.OnControlStyleChanged()
		{
			base.Invalidate();
		}

		// Token: 0x060008B7 RID: 2231 RVA: 0x0002B978 File Offset: 0x00029B78
		internal UIBarsLicenseProvider.b a()
		{
			if (this.a != null)
			{
				return this.a.a();
			}
			return null;
		}

		// Token: 0x060008B8 RID: 2232 RVA: 0x0002B990 File Offset: 0x00029B90
		internal void b()
		{
			if (UIComboBase.c)
			{
				return;
			}
			if (LicenseManager.CurrentContext.UsageMode == LicenseUsageMode.Runtime)
			{
				lock (typeof(LicenseManager))
				{
					LicenseContext currentContext = LicenseManager.CurrentContext;
					try
					{
						LicenseManager.CurrentContext = new JNSBH();
						LicenseManager.LockContext(UIComboBase.a);
						this.a = (UIBarsLicenseProvider.a)LicenseManager.Validate(typeof(UIComboBase), this);
						if (this.a != null)
						{
							UIComboBase.c = true;
						}
					}
					finally
					{
						LicenseManager.UnlockContext(UIComboBase.a);
						LicenseManager.CurrentContext = currentContext;
					}
					return;
				}
			}
			this.a = (UIBarsLicenseProvider.a)LicenseManager.Validate(typeof(UIComboBase), this);
		}

		// Token: 0x060008B9 RID: 2233 RVA: 0x0002BA58 File Offset: 0x00029C58
		void IFormatStyleOwner.PropertyChange()
		{
			this.C();
		}

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x060008BA RID: 2234 RVA: 0x0002BA60 File Offset: 0x00029C60
		Control IFormatStyleOwner.Owner
		{
			get
			{
				return this;
			}
		}

		// Token: 0x1700018A RID: 394
		// (get) Token: 0x060008BB RID: 2235 RVA: 0x0002BA63 File Offset: 0x00029C63
		int JNSAA.Offset
		{
			get
			{
				return this.b;
			}
		}

		// Token: 0x1700018B RID: 395
		// (get) Token: 0x060008BC RID: 2236 RVA: 0x0002BA6B File Offset: 0x00029C6B
		// (set) Token: 0x060008BD RID: 2237 RVA: 0x0002BA73 File Offset: 0x00029C73
		bool IRibbonEditControl.ActAsRibbonEditControl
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
					if (this.a != null)
					{
						this.a.BackColor = this.r();
					}
				}
			}
		}

		// Token: 0x060008BE RID: 2238 RVA: 0x0002BA9E File Offset: 0x00029C9E
		internal ContextMenu c()
		{
			if (this.a == null)
			{
				this.a = new ContextMenu();
			}
			return this.a;
		}

		// Token: 0x060008BF RID: 2239 RVA: 0x0002BAB9 File Offset: 0x00029CB9
		private void d()
		{
			this.a.Dispose();
			this.a = null;
		}

		// Token: 0x060008C0 RID: 2240 RVA: 0x0002BAD0 File Offset: 0x00029CD0
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				if (this.a != null)
				{
					this.a = EditStyle.DropDownList;
					this.B();
				}
				if (this.a != null)
				{
					this.a.Dispose();
					this.a = null;
				}
			}
			VisualStyleManager.Office2007DefaultChanged -= this.a;
			if (this.a != null)
			{
				this.a.ColorSchemeChanged -= this.a;
				this.a = null;
			}
			base.Dispose(disposing);
		}

		// Token: 0x1700018C RID: 396
		// (get) Token: 0x060008C1 RID: 2241 RVA: 0x0002BB4D File Offset: 0x00029D4D
		// (set) Token: 0x060008C2 RID: 2242 RVA: 0x0002BB64 File Offset: 0x00029D64
		[Description("Represents the Font used by the drop down window")]
		[Localizable(true)]
		public Font DropListFont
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
				this.a = value;
			}
		}

		// Token: 0x1700018D RID: 397
		// (get) Token: 0x060008C3 RID: 2243 RVA: 0x0002BB6D File Offset: 0x00029D6D
		// (set) Token: 0x060008C4 RID: 2244 RVA: 0x0002BB75 File Offset: 0x00029D75
		[Description("Indicates whether the contents of the control can be changed.")]
		[DefaultValue(false)]
		public bool ReadOnly
		{
			get
			{
				return this.e;
			}
			set
			{
				this.e = value;
				if (this.a != null)
				{
					this.a.ReadOnly = this.e;
				}
				this.OnReadOnlyChanged(EventArgs.Empty);
			}
		}

		// Token: 0x060008C5 RID: 2245 RVA: 0x0002BBA2 File Offset: 0x00029DA2
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeDropListFont()
		{
			return this.a != null;
		}

		// Token: 0x060008C6 RID: 2246 RVA: 0x0002BBB0 File Offset: 0x00029DB0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetDropListFont()
		{
			this.a = null;
		}

		// Token: 0x1700018E RID: 398
		// (get) Token: 0x060008C7 RID: 2247 RVA: 0x0002BBB9 File Offset: 0x00029DB9
		// (set) Token: 0x060008C8 RID: 2248 RVA: 0x0002BBC1 File Offset: 0x00029DC1
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		public override bool AutoScroll
		{
			get
			{
				return base.AutoScroll;
			}
			set
			{
			}
		}

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x060008C9 RID: 2249 RVA: 0x0002BBC3 File Offset: 0x00029DC3
		// (set) Token: 0x060008CA RID: 2250 RVA: 0x0002BBCB File Offset: 0x00029DCB
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		public override ImageLayout BackgroundImageLayout
		{
			get
			{
				return base.BackgroundImageLayout;
			}
			set
			{
			}
		}

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x060008CB RID: 2251 RVA: 0x0002BBCD File Offset: 0x00029DCD
		// (set) Token: 0x060008CC RID: 2252 RVA: 0x0002BBD5 File Offset: 0x00029DD5
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new Size AutoScrollMinSize
		{
			get
			{
				return base.AutoScrollMinSize;
			}
			set
			{
			}
		}

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x060008CD RID: 2253 RVA: 0x0002BBD7 File Offset: 0x00029DD7
		// (set) Token: 0x060008CE RID: 2254 RVA: 0x0002BBDF File Offset: 0x00029DDF
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public new Size AutoScrollMargin
		{
			get
			{
				return base.AutoScrollMargin;
			}
			set
			{
			}
		}

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x060008CF RID: 2255 RVA: 0x0002BBE1 File Offset: 0x00029DE1
		// (set) Token: 0x060008D0 RID: 2256 RVA: 0x0002BBE9 File Offset: 0x00029DE9
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		public new Padding Padding
		{
			get
			{
				return base.Padding;
			}
			set
			{
				base.Padding = value;
			}
		}

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x060008D1 RID: 2257 RVA: 0x0002BBF2 File Offset: 0x00029DF2
		// (set) Token: 0x060008D2 RID: 2258 RVA: 0x0002BC14 File Offset: 0x00029E14
		[Description("The color of the border of the control when it´s border is Flat.")]
		public Color FlatBorderColor
		{
			get
			{
				if (this.a.IsEmpty)
				{
					return JNSBD.a(ColorName.ControlDark, this.n());
				}
				return this.a;
			}
			set
			{
				if (value != this.a)
				{
					this.a = value;
					base.Invalidate();
				}
			}
		}

		// Token: 0x060008D3 RID: 2259 RVA: 0x0002BC31 File Offset: 0x00029E31
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetFlatBorderColor()
		{
			this.FlatBorderColor = Color.Empty;
		}

		// Token: 0x060008D4 RID: 2260 RVA: 0x0002BC3E File Offset: 0x00029E3E
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeFlatBorderColor()
		{
			return !this.a.IsEmpty;
		}

		// Token: 0x060008D5 RID: 2261 RVA: 0x0002BC4E File Offset: 0x00029E4E
		internal bool e()
		{
			return this.f;
		}

		// Token: 0x060008D6 RID: 2262 RVA: 0x0002BC56 File Offset: 0x00029E56
		internal void a(bool A_1)
		{
			if (this.f != A_1)
			{
				this.f = A_1;
			}
		}

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x060008D7 RID: 2263 RVA: 0x0002BC68 File Offset: 0x00029E68
		// (set) Token: 0x060008D8 RID: 2264 RVA: 0x0002BC70 File Offset: 0x00029E70
		[DefaultValue(20)]
		[Description("Represents the distance, in pixels, in an indent.")]
		public int IndentWidth
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					this.a.c(value);
					this.a = value;
				}
			}
		}

		// Token: 0x060008D9 RID: 2265 RVA: 0x0002BC8E File Offset: 0x00029E8E
		private void f()
		{
			this.a = new UIControlAppearance(this);
			base.Size = new Size(176, 20);
			this.BackColor = SystemColors.Window;
			this.ForeColor = SystemColors.WindowText;
		}

		// Token: 0x060008DA RID: 2266 RVA: 0x0002BCC4 File Offset: 0x00029EC4
		protected override void OnResize(EventArgs re)
		{
			base.OnResize(re);
			this.C();
		}

		// Token: 0x060008DB RID: 2267 RVA: 0x0002BCD4 File Offset: 0x00029ED4
		protected override void WndProc(ref Message m)
		{
			if (m.Msg == 522)
			{
				int delta = (int)m.WParam / 65536 / 120;
				this.OnDoMouseWheel(delta);
				return;
			}
			base.WndProc(ref m);
		}

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x060008DC RID: 2268 RVA: 0x0002BD12 File Offset: 0x00029F12
		// (set) Token: 0x060008DD RID: 2269 RVA: 0x0002BD34 File Offset: 0x00029F34
		[Description("Specifies whether the text rendering should be compatible with previous release of Windows Forms.")]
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
				if (this.a != value)
				{
					this.a = new bool?(value);
					this.C();
				}
			}
		}

		// Token: 0x060008DE RID: 2270 RVA: 0x0002BD75 File Offset: 0x00029F75
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetUseCompatibleTextRendering()
		{
			if (this.a != null)
			{
				this.a = null;
				this.C();
			}
		}

		// Token: 0x060008DF RID: 2271 RVA: 0x0002BD96 File Offset: 0x00029F96
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeUseCompatibleTextRendering()
		{
			return this.a != null;
		}

		// Token: 0x060008E0 RID: 2272 RVA: 0x0002BDA4 File Offset: 0x00029FA4
		internal JNSBW g()
		{
			if (this.a == null)
			{
				this.a = new JNSBW(!this.UseCompatibleTextRendering);
				switch (this.TextAlignment)
				{
				case TextAlignment.Empty:
				case TextAlignment.Near:
					this.a.a(StringAlignment.Near);
					break;
				case TextAlignment.Center:
					this.a.a(StringAlignment.Center);
					break;
				case TextAlignment.Far:
					this.a.a(StringAlignment.Far);
					break;
				}
				this.a.c(false);
				this.a.a(false);
				this.a.b(StringAlignment.Center);
				this.a.a(this.RightToLeft);
			}
			return this.a;
		}

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x060008E1 RID: 2273 RVA: 0x0002BE54 File Offset: 0x0002A054
		// (set) Token: 0x060008E2 RID: 2274 RVA: 0x0002BF12 File Offset: 0x0002A112
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		[Obsolete("The value of this property has no effect")]
		public StringFormat StringFormat
		{
			get
			{
				if (this.a == null)
				{
					this.a = (StringFormat)StringFormat.GenericDefault.Clone();
					switch (this.TextAlignment)
					{
					case TextAlignment.Empty:
					case TextAlignment.Near:
						this.a.Alignment = StringAlignment.Near;
						break;
					case TextAlignment.Center:
						this.a.Alignment = StringAlignment.Center;
						break;
					case TextAlignment.Far:
						this.a.Alignment = StringAlignment.Far;
						break;
					}
					this.a.HotkeyPrefix = HotkeyPrefix.None;
					this.a.FormatFlags = (StringFormatFlags.FitBlackBox | StringFormatFlags.NoWrap | StringFormatFlags.NoClip);
					this.a.LineAlignment = StringAlignment.Center;
					if (this.RightToLeft == RightToLeft.Yes)
					{
						this.a.FormatFlags |= StringFormatFlags.DirectionRightToLeft;
					}
				}
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
					this.C();
				}
			}
		}

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x060008E3 RID: 2275 RVA: 0x0002BF2A File Offset: 0x0002A12A
		// (set) Token: 0x060008E4 RID: 2276 RVA: 0x0002BF32 File Offset: 0x0002A132
		[Browsable(true)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		[DefaultValue(true)]
		[Localizable(true)]
		[Description("Indicates whether the control's height is automatically resized to display the font.")]
		public new bool AutoSize
		{
			get
			{
				return this.g;
			}
			set
			{
				if (value != this.g)
				{
					this.g = value;
					this.C();
				}
			}
		}

		// Token: 0x060008E5 RID: 2277 RVA: 0x0002BF4A File Offset: 0x0002A14A
		private Janus.Windows.UI.BorderStyle h()
		{
			if (this.BorderStyle == Janus.Windows.UI.BorderStyle.None)
			{
				if (this.HoverMode != HoverMode.Highlight)
				{
					return this.BorderStyle;
				}
				if (this.l())
				{
					return Janus.Windows.UI.BorderStyle.Flat;
				}
				return Janus.Windows.UI.BorderStyle.SunkenLight3D;
			}
			else
			{
				if (this.l())
				{
					return Janus.Windows.UI.BorderStyle.Flat;
				}
				return this.BorderStyle;
			}
		}

		// Token: 0x060008E6 RID: 2278 RVA: 0x0002BF7F File Offset: 0x0002A17F
		private int i()
		{
			if (this.h() == Janus.Windows.UI.BorderStyle.None)
			{
				return 0;
			}
			return 2;
		}

		// Token: 0x17000198 RID: 408
		// (get) Token: 0x060008E7 RID: 2279 RVA: 0x0002BF8C File Offset: 0x0002A18C
		public override Rectangle DisplayRectangle
		{
			get
			{
				int num = this.j();
				return Rectangle.Inflate(base.ClientRectangle, -num, -num);
			}
		}

		// Token: 0x060008E8 RID: 2280 RVA: 0x0002BFAF File Offset: 0x0002A1AF
		private int j()
		{
			if (this.h() != Janus.Windows.UI.BorderStyle.None)
			{
				return 1;
			}
			return this.i();
		}

		// Token: 0x060008E9 RID: 2281 RVA: 0x0002BFC4 File Offset: 0x0002A1C4
		private Image k()
		{
			if (this.p)
			{
				if (this.a != null)
				{
					return this.a;
				}
				if (this.a != null)
				{
					if (this.F().Length > 0 && this.a.Images.ContainsKey(this.F()))
					{
						return this.a.Images[this.b];
					}
					if (this.E() >= 0 && this.E() < this.a.Images.Count)
					{
						return this.a.Images[this.h];
					}
				}
			}
			return null;
		}

		// Token: 0x060008EA RID: 2282 RVA: 0x0002C06C File Offset: 0x0002A26C
		internal void a(Graphics A_1)
		{
			if ((!base.IsHandleCreated && base.Disposing) || base.IsDisposed)
			{
				return;
			}
			Graphics graphics = null;
			if (A_1 == null)
			{
				if (!base.Created)
				{
					return;
				}
				graphics = base.CreateGraphics();
				A_1 = graphics;
			}
			int num = (int)this.Font.GetHeight() + 2;
			if (this.g && this.Dock != DockStyle.Left && this.Dock != DockStyle.Right && this.Dock != DockStyle.Fill)
			{
				int num2 = num;
				if (this.HasImage)
				{
					if (this.a != null)
					{
						int num3 = this.a.Size.Height;
						if (this.a == ImageVerticalAlignment.BottomOfText || this.a == ImageVerticalAlignment.TopOfText)
						{
							num3 += num + 1;
						}
						if (num3 > num2)
						{
							num2 = num3;
						}
					}
					else if (this.a != null)
					{
						int num4 = this.a.ImageSize.Height;
						if (this.a == ImageVerticalAlignment.BottomOfText || this.a == ImageVerticalAlignment.TopOfText)
						{
							num4 += num + 1;
						}
						if (num4 > num2)
						{
							num2 = num4;
						}
					}
				}
				num2 += this.i() * 2 + 2;
				if (this.i() == 0)
				{
					num2 += 2;
				}
				if (base.Height != num2)
				{
					base.Height = num2;
					return;
				}
			}
			Size size = new Size(0, 0);
			Image image = this.k();
			if (image != null)
			{
				size = image.Size;
			}
			Rectangle displayRectangle = this.DisplayRectangle;
			int num5 = SystemInformation.VerticalScrollBarWidth;
			if (this.l())
			{
				num5 = 12;
			}
			else if (!this.UseThemes || !JNSG.a(this.l()))
			{
				num5 = 13;
			}
			if (this.RightToLeft == RightToLeft.Yes)
			{
				this.a.a = new Rectangle(displayRectangle.Left, displayRectangle.Top, num5, displayRectangle.Height);
				this.a = new Rectangle(displayRectangle.Left + 4 + num5, displayRectangle.Top, displayRectangle.Width - num5 - 5, displayRectangle.Height);
			}
			else
			{
				this.a.a = new Rectangle(displayRectangle.Right - num5, displayRectangle.Top, num5, displayRectangle.Height);
				this.a = new Rectangle(displayRectangle.Left, displayRectangle.Top, displayRectangle.Width - num5 - 4, displayRectangle.Height);
			}
			if ((this.a.b() || this.a.ButtonAppearance == ButtonAppearance.PopUp) && this.h() == Janus.Windows.UI.BorderStyle.Flat && !this.UseThemes)
			{
				this.a.a.Inflate(0, 1);
				this.a.a.Width = this.a.a.Width + 1;
			}
			this.a.d = base.Enabled;
			this.a.c = true;
			this.c = this.a;
			if (image != null)
			{
				Rectangle rectangle = this.a;
				bool flag = false;
				if (A_1 == null)
				{
					A_1 = base.CreateGraphics();
					flag = true;
				}
				int num6 = rectangle.Width;
				if (this.a != ImageHorizontalAlignment.Center)
				{
					num6 -= size.Width;
				}
				int x = JNSBD.a(A_1, size, ref rectangle, num6, this.a, this.Text, this.g(), this.Font);
				int y = JNSBD.a(A_1, size, ref rectangle, this.a, this.Text, this.Font, this.g());
				if (flag)
				{
					A_1.Dispose();
					A_1 = null;
				}
				if (rectangle.Width > num6)
				{
					rectangle.Width = num6;
				}
				this.b = new Rectangle(x, y, size.Width, size.Height);
				this.a = new Rectangle(rectangle.Left, rectangle.Top + (rectangle.Height - num) / 2, rectangle.Width, num);
			}
			else
			{
				this.b = Rectangle.Empty;
				this.a = new Rectangle(this.a.Left, this.a.Top + (this.a.Height - num) / 2, this.a.Width, num);
			}
			int num7 = (int)this.g().a(A_1, this.Text, this.Font, this.a.Width).Height;
			if (num7 > 0)
			{
				this.b = (this.DisplayRectangle.Height - num7) / 2 + num7 + 1;
			}
			else
			{
				num7 = (int)this.g().a(A_1, global::a.a("ᒪ"), this.Font, this.a.Width).Height;
				this.b = (this.DisplayRectangle.Height - num7) / 2 + num7 + 1;
			}
			if (this.a != null)
			{
				this.a.AutoSize = false;
				if (this.RightToLeft != RightToLeft.Yes)
				{
					this.a.X = this.a.X + 1;
				}
				this.a.Width = this.a.Width - 1;
				this.a.Bounds = this.a;
				switch (this.a)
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
				this.a.Visible = (base.Enabled && this.q);
				this.a.SelectionStart = 0;
			}
			this.o = false;
			if (graphics != null)
			{
				graphics.Dispose();
			}
		}

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x060008EB RID: 2283 RVA: 0x0002C5E0 File Offset: 0x0002A7E0
		// (set) Token: 0x060008EC RID: 2284 RVA: 0x0002C5FC File Offset: 0x0002A7FC
		[Description("Specifies whether the control will be drawn using Windows XP Visual Styles.")]
		public bool UseThemes
		{
			get
			{
				if (this.n() != null)
				{
					return this.n().UseThemes;
				}
				return this.h;
			}
			set
			{
				if (this.h != value)
				{
					this.h = value;
					this.C();
				}
			}
		}

		// Token: 0x060008ED RID: 2285 RVA: 0x0002C614 File Offset: 0x0002A814
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeUseThemes()
		{
			return !this.h;
		}

		// Token: 0x060008EE RID: 2286 RVA: 0x0002C61F File Offset: 0x0002A81F
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetUseThemes()
		{
			this.UseThemes = true;
		}

		// Token: 0x060008EF RID: 2287 RVA: 0x0002C628 File Offset: 0x0002A828
		internal bool l()
		{
			return this.VisualStyle == Janus.Windows.UI.VisualStyle.Office2003 || this.VisualStyle == Janus.Windows.UI.VisualStyle.VS2005 || this.VisualStyle == Janus.Windows.UI.VisualStyle.Office2007;
		}

		// Token: 0x1700019A RID: 410
		// (get) Token: 0x060008F0 RID: 2288 RVA: 0x0002C648 File Offset: 0x0002A848
		// (set) Token: 0x060008F1 RID: 2289 RVA: 0x0002C694 File Offset: 0x0002A894
		[Description("Specifies after which appearance style the control will be formatted")]
		[Localizable(false)]
		public Janus.Windows.UI.VisualStyle VisualStyle
		{
			get
			{
				if (this.n() == null)
				{
					return this.a;
				}
				if (this.n().VisualStyle == Janus.Windows.Common.VisualStyle.Standard)
				{
					return Janus.Windows.UI.VisualStyle.Standard;
				}
				if (this.n().VisualStyle == Janus.Windows.Common.VisualStyle.VS2005)
				{
					return Janus.Windows.UI.VisualStyle.VS2005;
				}
				if (this.n().VisualStyle == Janus.Windows.Common.VisualStyle.Office2007)
				{
					return Janus.Windows.UI.VisualStyle.Office2007;
				}
				return Janus.Windows.UI.VisualStyle.Office2003;
			}
			set
			{
				if (!Enum.IsDefined(typeof(Janus.Windows.UI.VisualStyle), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value == Janus.Windows.UI.VisualStyle.Default)
				{
					value = Janus.Windows.UI.VisualStyle.OfficeXP;
				}
				if (this.a != value)
				{
					this.a = value;
					this.OnVisualStyleChanged();
					this.o();
				}
			}
		}

		// Token: 0x060008F2 RID: 2290 RVA: 0x0002C6E0 File Offset: 0x0002A8E0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeVisualStyle()
		{
			return this.a != Janus.Windows.UI.VisualStyle.Standard;
		}

		// Token: 0x060008F3 RID: 2291 RVA: 0x0002C6EE File Offset: 0x0002A8EE
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetVisualStyle()
		{
			this.VisualStyle = Janus.Windows.UI.VisualStyle.Standard;
		}

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x060008F4 RID: 2292 RVA: 0x0002C6F7 File Offset: 0x0002A8F7
		// (set) Token: 0x060008F5 RID: 2293 RVA: 0x0002C718 File Offset: 0x0002A918
		[Localizable(false)]
		[Description("Specifies the color scheme used when VisualStyle of the control is Office2007.")]
		[DefaultValue(Janus.Windows.UI.Office2007ColorScheme.Default)]
		public Janus.Windows.UI.Office2007ColorScheme Office2007ColorScheme
		{
			get
			{
				if (this.a != null)
				{
					return JNSBD.a(this.a.Office2007ColorScheme);
				}
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(Janus.Windows.UI.Office2007ColorScheme), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value != this.a)
				{
					this.a = value;
					this.a = null;
					this.C();
				}
			}
		}

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x060008F6 RID: 2294 RVA: 0x0002C754 File Offset: 0x0002A954
		// (set) Token: 0x060008F7 RID: 2295 RVA: 0x0002C770 File Offset: 0x0002A970
		[Description("Represents the base color used to paint the control when the Office2007ColorScheme property is set to Custom.")]
		public Color Office2007CustomColor
		{
			get
			{
				if (this.n() != null)
				{
					return this.n().Office2007CustomColor;
				}
				return this.b;
			}
			set
			{
				if (this.b != value)
				{
					this.b = value;
					this.a = null;
					base.Invalidate();
				}
			}
		}

		// Token: 0x060008F8 RID: 2296 RVA: 0x0002C794 File Offset: 0x0002A994
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeOffice2007CustomColor()
		{
			return !this.b.IsEmpty;
		}

		// Token: 0x060008F9 RID: 2297 RVA: 0x0002C7A4 File Offset: 0x0002A9A4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetOffice2007CustomColor()
		{
			this.Office2007CustomColor = Color.Empty;
		}

		// Token: 0x060008FA RID: 2298 RVA: 0x0002C7B1 File Offset: 0x0002A9B1
		internal Office2007ControlRenderer m()
		{
			if (this.a == null)
			{
				this.a = Office2007SchemeInformation.GetControlRenderer(JNSBD.a(this.Office2007ColorScheme), this.Office2007CustomColor);
			}
			return this.a;
		}

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x060008FB RID: 2299 RVA: 0x0002C7DD File Offset: 0x0002A9DD
		// (set) Token: 0x060008FC RID: 2300 RVA: 0x0002C7E8 File Offset: 0x0002A9E8
		[Description("Represents the VisualStyleManager that defines the appearance of the control.")]
		[Category("Appearance")]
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
					}
					this.a = value;
					if (this.a != null)
					{
						this.a.ColorSchemeChanged += this.a;
					}
					this.o();
				}
			}
		}

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x060008FD RID: 2301 RVA: 0x0002C849 File Offset: 0x0002AA49
		// (set) Token: 0x060008FE RID: 2302 RVA: 0x0002C851 File Offset: 0x0002AA51
		[DefaultValue(null)]
		[Editor(typeof(ColorSchemeEditor), typeof(UITypeEditor))]
		[Category("Appearance")]
		[TypeConverter(typeof(ColorSchemeConverter))]
		[Description("Indicates the name of the ColorScheme in the VisualStyleManager that defines the appearance of the control.")]
		public string ColorScheme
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
					this.o();
				}
			}
		}

		// Token: 0x060008FF RID: 2303 RVA: 0x0002C86E File Offset: 0x0002AA6E
		internal JanusColorScheme n()
		{
			return this.a;
		}

		// Token: 0x06000900 RID: 2304 RVA: 0x0002C876 File Offset: 0x0002AA76
		internal void a(JanusColorScheme A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06000901 RID: 2305 RVA: 0x0002C880 File Offset: 0x0002AA80
		private void o()
		{
			this.a = null;
			this.a(this.p());
			this.a.a(this.VisualStyle, this.n());
			this.a.a(this.n());
			if (this.a != null)
			{
				this.a.a(this.ControlAppearance);
			}
			if (this.a != null)
			{
				this.a.BackColor = this.r();
				this.a.ForeColor = this.q();
			}
			this.C();
		}

		// Token: 0x06000902 RID: 2306 RVA: 0x0002C911 File Offset: 0x0002AB11
		internal JanusColorScheme p()
		{
			if (this.a != null)
			{
				return this.a.ColorSchemes[this.a];
			}
			return null;
		}

		// Token: 0x06000903 RID: 2307 RVA: 0x0002C933 File Offset: 0x0002AB33
		private void a(object A_1, ColorSchemeChangedEventArgs A_2)
		{
			if (A_2.ColorScheme == null || A_2.ColorScheme == this.p())
			{
				this.o();
			}
		}

		// Token: 0x06000904 RID: 2308 RVA: 0x0002C954 File Offset: 0x0002AB54
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeForeColor()
		{
			return !this.ForeColor.Equals(SystemColors.WindowText);
		}

		// Token: 0x06000905 RID: 2309 RVA: 0x0002C982 File Offset: 0x0002AB82
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new void ResetForeColor()
		{
			this.ForeColor = SystemColors.WindowText;
		}

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x06000906 RID: 2310 RVA: 0x0002C98F File Offset: 0x0002AB8F
		// (set) Token: 0x06000907 RID: 2311 RVA: 0x0002C997 File Offset: 0x0002AB97
		public new Color BackColor
		{
			get
			{
				return base.BackColor;
			}
			set
			{
				base.BackColor = value;
			}
		}

		// Token: 0x06000908 RID: 2312 RVA: 0x0002C9A0 File Offset: 0x0002ABA0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeBackColor()
		{
			return !this.BackColor.Equals(SystemColors.Window);
		}

		// Token: 0x06000909 RID: 2313 RVA: 0x0002C9CE File Offset: 0x0002ABCE
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new void ResetBackColor()
		{
			this.BackColor = SystemColors.Window;
		}

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x0600090A RID: 2314 RVA: 0x0002C9DB File Offset: 0x0002ABDB
		// (set) Token: 0x0600090B RID: 2315 RVA: 0x0002C9E3 File Offset: 0x0002ABE3
		public new Color ForeColor
		{
			get
			{
				return base.ForeColor;
			}
			set
			{
				base.ForeColor = value;
			}
		}

		// Token: 0x0600090C RID: 2316 RVA: 0x0002C9EC File Offset: 0x0002ABEC
		internal Color q()
		{
			if (this.ForeColor == SystemColors.WindowText && this.n() != null)
			{
				return this.n().WindowTextColor;
			}
			return base.ForeColor;
		}

		// Token: 0x0600090D RID: 2317 RVA: 0x0002CA1C File Offset: 0x0002AC1C
		internal Color r()
		{
			if (!(this.BackColor == SystemColors.Window))
			{
				return this.BackColor;
			}
			if (this.d && this.VisualStyle == Janus.Windows.UI.VisualStyle.Office2007 && !this.u() && !this.DroppedDown && !base.ContainsFocus)
			{
				return this.m().BackgroundRibbonEditColor;
			}
			return JNSBD.a(ColorName.Window, this.n());
		}

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x0600090E RID: 2318 RVA: 0x0002CA83 File Offset: 0x0002AC83
		// (set) Token: 0x0600090F RID: 2319 RVA: 0x0002CA8B File Offset: 0x0002AC8B
		[Description("The border style of the control.")]
		[DefaultValue(Janus.Windows.UI.BorderStyle.SunkenLight3D)]
		public Janus.Windows.UI.BorderStyle BorderStyle
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(Janus.Windows.UI.BorderStyle), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value != this.a)
				{
					this.a = value;
					this.C();
				}
			}
		}

		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x06000910 RID: 2320 RVA: 0x0002CAC0 File Offset: 0x0002ACC0
		// (set) Token: 0x06000911 RID: 2321 RVA: 0x0002CAC8 File Offset: 0x0002ACC8
		[Description("Specifies the effect of the control when the mouse hovers over it")]
		[DefaultValue(HoverMode.None)]
		public HoverMode HoverMode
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
					this.C();
				}
			}
		}

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x06000912 RID: 2322 RVA: 0x0002CAE0 File Offset: 0x0002ACE0
		[Description("Represents the object that holds the format styles used to draw the buttons of the combo in their different states.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public UIStateStyles StateStyles
		{
			get
			{
				if (this.a == null)
				{
					this.a = new UIStateStyles(this);
				}
				return this.a;
			}
		}

		// Token: 0x06000913 RID: 2323 RVA: 0x0002CAFC File Offset: 0x0002ACFC
		private void a(Graphics A_1, UIFormatStyle A_2)
		{
			JNSBD.a(A_1, A_2, base.ClientRectangle, base.ClientRectangle);
			Image image = null;
			int a_ = -1;
			if (this.p && !this.b.IsEmpty)
			{
				image = this.D();
				if (image == null && this.a != null)
				{
					if (this.b.Length > 0 && this.a.Images.ContainsKey(this.b))
					{
						image = this.a.Images[this.b];
						a_ = this.a.Images.IndexOfKey(this.b);
					}
					else if (this.h >= 0 && this.h < this.a.Images.Count)
					{
						image = this.a.Images[this.h];
						a_ = this.h;
					}
				}
			}
			if (this.q && this.a == null)
			{
				string text = this.Text;
			}
			Brush a_2 = A_2.a();
			this.a(A_1, image, a_, this.a, a_2, A_2.a(this.Font));
			if (this.VisualStyle == Janus.Windows.UI.VisualStyle.Office2007)
			{
				this.m().DrawBorderDisabled(A_1, base.ClientRectangle);
				this.m().DrawButtonArrow(A_1, this.a.a, 1, this.a.b, this.a.a, !base.Enabled);
				return;
			}
			if (this.UseThemes && !this.l() && JNSG.a(false))
			{
				JNSAX.a(A_1, this.a.a, this.a.b, this.a.a, base.Enabled);
				if (this.BorderStyle != Janus.Windows.UI.BorderStyle.None)
				{
					JNSG.a(A_1, base.ClientRectangle, base.Enabled, false);
					return;
				}
			}
			else
			{
				if (this.BorderStyle != Janus.Windows.UI.BorderStyle.None)
				{
					if (this.VisualStyle == Janus.Windows.UI.VisualStyle.Standard && this.h() != Janus.Windows.UI.BorderStyle.Flat)
					{
						JNSBD.a(A_1, this.r(), base.ClientRectangle, this.h());
					}
					else
					{
						Pen pen = new Pen(this.FlatBorderColor);
						JNSBD.a(A_1, pen, base.ClientRectangle);
						pen.Dispose();
					}
				}
				Pen pen2 = new Pen(JNSBD.a(ColorName.GrayText, this.n()));
				JNSBD.b(A_1, 11, this.a.a, 1, pen2);
				pen2.Dispose();
			}
		}

		// Token: 0x06000914 RID: 2324 RVA: 0x0002CD64 File Offset: 0x0002AF64
		internal UIStateStyles s()
		{
			UIStateStyles uistateStyles = new UIStateStyles();
			uistateStyles.FormatStyle.ForeColor = this.q();
			uistateStyles.FormatStyle.BackColor = this.a.a;
			uistateStyles.FormatStyle.BackColorGradient = this.a.b;
			uistateStyles.HotFormatStyle.BackColor = this.a.c;
			uistateStyles.PressedFormatStyle.BackColor = this.a.d;
			uistateStyles.SelectedFormatStyle.BackColor = this.a.e;
			if (this.VisualStyle != Janus.Windows.UI.VisualStyle.Office2007)
			{
				uistateStyles.DisabledFormatStyle.ForeColor = JNSBD.a(ColorName.GrayText, this.n());
				uistateStyles.DisabledFormatStyle.BackColor = JNSBD.a(ColorName.DisabledColor, this.n());
			}
			else
			{
				uistateStyles.DisabledFormatStyle.ForeColor = this.m().DisabledForegroundColor;
				uistateStyles.DisabledFormatStyle.BackColor = this.m().DisabledBackgroundColor;
			}
			return uistateStyles.a(this.StateStyles);
		}

		// Token: 0x06000915 RID: 2325 RVA: 0x0002CE6C File Offset: 0x0002B06C
		internal bool t()
		{
			Control control = JNSBD.b(this);
			return control is UICommandBar;
		}

		// Token: 0x06000916 RID: 2326 RVA: 0x0002CE8C File Offset: 0x0002B08C
		protected override void OnPaint(PaintEventArgs e)
		{
			if (this.o)
			{
				this.a(e.Graphics);
			}
			UIStateStyles uistateStyles = this.s();
			UIFormatStyle uiformatStyle = new UIFormatStyle(uistateStyles.FormatStyle);
			bool flag = false;
			if (!base.Enabled)
			{
				uiformatStyle = uiformatStyle.a(uistateStyles.DisabledFormatStyle);
				this.a(e.Graphics, uiformatStyle);
				base.OnPaint(e);
				return;
			}
			bool flag2 = this.w() || this.DroppedDown;
			bool flag3 = this.DroppedDown || this.v();
			if (!flag2 && this.HoverMode == HoverMode.Highlight)
			{
				flag2 = (this.u() || base.ContainsFocus);
			}
			Brush brush = new SolidBrush(this.r());
			e.Graphics.FillRectangle(brush, base.ClientRectangle);
			brush.Dispose();
			uiformatStyle = this.a(uistateStyles, uiformatStyle, flag2, flag3);
			if ((this.y() == EditStyle.DropDownList || !base.ContainsFocus) && !this.l)
			{
				Rectangle clientRectangle = base.ClientRectangle;
				clientRectangle.Inflate(-3, -3);
				if (this.RightToLeft == RightToLeft.Yes)
				{
					clientRectangle.X += this.a.a.Width + 1;
				}
				clientRectangle.Width -= this.a.a.Width + 1;
				if (!this.l() && this.UseThemes && JNSG.a(false))
				{
					if (this.RightToLeft == RightToLeft.Yes)
					{
						clientRectangle.X -= 2;
					}
					clientRectangle.Width += 2;
				}
				if (base.ContainsFocus)
				{
					e.Graphics.FillRectangle(SystemBrushes.Highlight, clientRectangle);
					flag = true;
				}
			}
			bool flag4 = true;
			Image image = null;
			int a_ = -1;
			if (this.p && !this.b.IsEmpty)
			{
				image = this.D();
				if (image == null && this.a != null)
				{
					if (this.b.Length > 0 && this.a.Images.ContainsKey(this.b))
					{
						image = this.a.Images[this.b];
						a_ = this.a.Images.IndexOfKey(this.b);
					}
					else if (this.h >= 0 && this.h < this.a.Images.Count)
					{
						image = this.a.Images[this.h];
						a_ = this.h;
					}
				}
			}
			if (this.q && (this.a == null || !this.a.Visible))
			{
				string text = this.Text;
			}
			Brush brush2;
			if (flag)
			{
				brush2 = new SolidBrush(SystemColors.HighlightText);
			}
			else
			{
				brush2 = new SolidBrush(this.q());
			}
			bool flag5 = true;
			if (this.BorderStyle == Janus.Windows.UI.BorderStyle.None)
			{
				flag5 = (this.HoverMode != HoverMode.None && (flag2 || flag3));
			}
			this.a(e.Graphics, image, a_, this.ImageList, brush2, uiformatStyle.a(this.Font));
			if (this.UseThemes && JNSG.a(this.l()) && this.VisualStyle != Janus.Windows.UI.VisualStyle.Office2007)
			{
				if (!this.l())
				{
					flag4 = !JNSAX.a(e.Graphics, this.a.a, this.a.b, this.a.a, base.Enabled);
				}
				else
				{
					this.a = new JNSAX(global::a.a("ᒬᓘᓖᓋᓘᒫᓘᓡ"), this.VisualStyle, this.Office2007ColorScheme, this.Office2007CustomColor);
				}
			}
			if (flag5)
			{
				if (this.VisualStyle == Janus.Windows.UI.VisualStyle.Office2007)
				{
					this.m().DrawBorder(e.Graphics, base.ClientRectangle, false, false, false, this.d);
				}
				else if (this.UseThemes && JNSG.a(this.l()))
				{
					if (this.l())
					{
						JNSBD.a(e.Graphics, this.a.a(), base.ClientRectangle);
					}
					else if (flag5)
					{
						JNSG.b(e.Graphics, base.ClientRectangle, base.Enabled, this.a.b || (this.ComboStyle == ComboStyle.DropDownList && this.u()));
					}
				}
				else if (this.VisualStyle == Janus.Windows.UI.VisualStyle.Standard)
				{
					if (this.h() == Janus.Windows.UI.BorderStyle.Flat)
					{
						Pen pen = new Pen(this.FlatBorderColor);
						JNSBD.a(e.Graphics, pen, base.ClientRectangle);
						pen.Dispose();
					}
					else
					{
						JNSBD.a(e.Graphics, this.r(), base.ClientRectangle, this.h());
					}
				}
				else
				{
					if (this.HoverMode == HoverMode.Highlight && (flag2 || flag3))
					{
						using (Pen pen2 = new Pen(uiformatStyle.a(flag2, flag3, this.n())))
						{
							JNSBD.a(e.Graphics, pen2, base.ClientRectangle);
							goto IL_513;
						}
					}
					using (Pen pen3 = new Pen(this.FlatBorderColor))
					{
						JNSBD.a(e.Graphics, pen3, base.ClientRectangle);
					}
				}
			}
			IL_513:
			if (flag4)
			{
				this.a(e.Graphics, uiformatStyle, flag2, flag3, flag5, e.ClipRectangle);
			}
			if (this.a != null)
			{
				this.a.c();
				this.a = null;
			}
			if (this.a != null)
			{
				this.a.a();
				this.a = null;
			}
			if (brush2 != null)
			{
				brush2.Dispose();
				brush2 = null;
			}
			uiformatStyle.b();
			base.OnPaint(e);
		}

		// Token: 0x06000917 RID: 2327 RVA: 0x0002D434 File Offset: 0x0002B634
		private UIFormatStyle a(UIStateStyles A_1, UIFormatStyle A_2, bool A_3, bool A_4)
		{
			if (A_3)
			{
				if (A_4)
				{
					A_2 = A_2.a(A_1.PressedFormatStyle);
				}
				else
				{
					A_2 = A_2.a(A_1.HotFormatStyle);
				}
			}
			else if (A_4)
			{
				A_2 = A_2.a(A_1.SelectedFormatStyle);
			}
			return A_2;
		}

		// Token: 0x06000918 RID: 2328 RVA: 0x0002D470 File Offset: 0x0002B670
		private void a(Graphics A_1, Image A_2, int A_3, ImageList A_4, Brush A_5, Font A_6)
		{
			if (A_2 != null)
			{
				JNSBD.a(A_1, null, A_2, A_3, A_4, this.b, base.Enabled, false, false, this.r(), Janus.Windows.UI.VisualStyle.Standard, false, null);
			}
			if (this.HasText && this.Text.Length > 0 && A_5 != null && !this.a.IsEmpty)
			{
				Rectangle a_ = this.a;
				if (this.RightToLeft != RightToLeft.Yes)
				{
					a_.Offset(-1, 0);
				}
				this.g().a(A_1, this.Text, a_, A_6, A_5);
			}
		}

		// Token: 0x06000919 RID: 2329 RVA: 0x0002D4FC File Offset: 0x0002B6FC
		private void a(Graphics A_1, UIFormatStyle A_2, bool A_3, bool A_4, bool A_5, Rectangle A_6)
		{
			Rectangle rectangle = this.a.a;
			if (rectangle.Height <= 0 || rectangle.Height <= 0)
			{
				return;
			}
			if (this.l())
			{
				if (this.a != null || this.VisualStyle == Janus.Windows.UI.VisualStyle.Office2007)
				{
					if (A_4 || A_3)
					{
						if (A_5)
						{
							rectangle.Inflate(1, 1);
						}
						else
						{
							if (this.RightToLeft != RightToLeft.Yes)
							{
								rectangle.X--;
							}
							rectangle.Width++;
						}
						A_5 = true;
					}
					else if (this.HoverMode == HoverMode.None && this.BorderStyle != Janus.Windows.UI.BorderStyle.None)
					{
						A_5 = true;
						rectangle.Inflate(1, 1);
					}
					else
					{
						A_5 = false;
					}
					if (this.VisualStyle == Janus.Windows.UI.VisualStyle.Office2007)
					{
						if (A_3 || A_4)
						{
							this.m().DrawDropDownButton(A_1, Rectangle.Inflate(rectangle, -1, -1), A_3, A_4, !base.Enabled);
						}
						else if (!this.d || this.u() || base.ContainsFocus)
						{
							this.m().DrawDropDownButton(A_1, rectangle, A_3, A_4, !base.Enabled);
						}
						else
						{
							this.m().DrawButtonArrow(A_1, rectangle, 1, A_3, A_4, !base.Enabled);
							A_5 = false;
						}
						if (A_5)
						{
							this.m().DrawBorder(A_1, rectangle, A_3, A_4, !base.Enabled, this.d);
						}
					}
					else
					{
						this.a.a(A_1, rectangle, A_3, A_4, base.Enabled, true, A_5, true, this.VisualStyle == Janus.Windows.UI.VisualStyle.Office2007);
					}
				}
				else if (rectangle.Height > 0 && rectangle.Width > 0)
				{
					if (A_4 || A_3)
					{
						JNSBD.a(A_1, A_2, A_6, rectangle);
						Pen pen = new Pen(A_2.a(A_3, A_4, this.n()));
						if (A_5)
						{
							rectangle.Inflate(1, 1);
						}
						else if (this.RightToLeft == RightToLeft.Yes)
						{
							rectangle.X++;
							rectangle.Width++;
						}
						else
						{
							rectangle.X--;
							rectangle.Width++;
						}
						JNSBD.a(A_1, pen, rectangle);
						pen.Dispose();
					}
					else
					{
						if (this.HoverMode == HoverMode.None)
						{
							rectangle.Inflate(1, 1);
						}
						LinearGradientBrush linearGradientBrush = new LinearGradientBrush(rectangle, A_2.a(), A_2.b(), LinearGradientMode.Vertical);
						linearGradientBrush.Blend = new Blend(4)
						{
							Positions = new float[]
							{
								0f,
								0.53f,
								0.53f,
								1f
							},
							Factors = new float[]
							{
								0f,
								0.3f,
								0.35f,
								1f
							}
						};
						A_1.FillRectangle(linearGradientBrush, rectangle);
						linearGradientBrush.Dispose();
						if (this.HoverMode == HoverMode.None && this.BorderStyle != Janus.Windows.UI.BorderStyle.None)
						{
							Pen pen2 = new Pen(this.FlatBorderColor);
							JNSBD.a(A_1, pen2, rectangle);
							pen2.Dispose();
						}
					}
				}
			}
			else if (this.VisualStyle == Janus.Windows.UI.VisualStyle.Standard)
			{
				if (A_4)
				{
					if (this.RightToLeft == RightToLeft.Yes)
					{
						rectangle.Offset(2, 0);
					}
					else
					{
						rectangle.Offset(-2, 0);
					}
					rectangle.Inflate(2, 0);
					JNSBD.a(A_1, A_2, A_6, rectangle);
					JNSBD.a(A_1, A_2.BackColor, rectangle, Janus.Windows.UI.BorderStyle.SunkenLight3D);
				}
				else if (A_3 || !this.t())
				{
					if (this.RightToLeft == RightToLeft.Yes)
					{
						rectangle.Offset(2, 0);
					}
					else
					{
						rectangle.Offset(-2, 0);
					}
					rectangle.Inflate(2, 0);
					JNSBD.a(A_1, A_2, A_6, rectangle);
					JNSBD.a(A_1, A_2.BackColor, rectangle, Janus.Windows.UI.BorderStyle.RaisedLight3D);
				}
				else
				{
					JNSBD.a(A_1, A_2, A_6, rectangle);
				}
			}
			else if (A_4 || A_3)
			{
				JNSBD.a(A_1, A_2, A_6, rectangle);
				Pen pen3 = new Pen(A_2.a(A_3, A_4, this.n()));
				if (A_5)
				{
					rectangle.Inflate(1, 1);
				}
				else if (this.RightToLeft == RightToLeft.Yes)
				{
					rectangle.X++;
					rectangle.Width++;
				}
				else
				{
					rectangle.X--;
					rectangle.Width++;
				}
				JNSBD.a(A_1, pen3, rectangle);
				pen3.Dispose();
			}
			else if (this.HoverMode == HoverMode.None)
			{
				rectangle.Inflate(1, 1);
				JNSBD.a(A_1, A_2, A_6, rectangle);
				Pen pen4 = new Pen(this.FlatBorderColor);
				JNSBD.a(A_1, pen4, rectangle);
				pen4.Dispose();
			}
			else
			{
				JNSBD.a(A_1, A_2, A_6, rectangle);
			}
			if (this.VisualStyle != Janus.Windows.UI.VisualStyle.Office2007)
			{
				Pen pen5 = new Pen(A_2.ForeColor);
				int a_ = rectangle.Width - 2;
				JNSBD.b(A_1, a_, rectangle, 1, pen5);
				pen5.Dispose();
			}
		}

		// Token: 0x0600091A RID: 2330 RVA: 0x0002D9AD File Offset: 0x0002BBAD
		internal bool u()
		{
			return this.i;
		}

		// Token: 0x0600091B RID: 2331 RVA: 0x0002D9B5 File Offset: 0x0002BBB5
		internal void b(bool A_1)
		{
			if (this.i != A_1)
			{
				this.i = A_1;
				if (this.d && this.a != null)
				{
					this.a.BackColor = this.r();
				}
				base.Invalidate();
			}
		}

		// Token: 0x0600091C RID: 2332 RVA: 0x0002D9EE File Offset: 0x0002BBEE
		private bool v()
		{
			return this.a.a;
		}

		// Token: 0x0600091D RID: 2333 RVA: 0x0002D9FB File Offset: 0x0002BBFB
		private void c(bool A_1)
		{
			if (A_1 != this.a.a)
			{
				this.a.a = A_1;
				base.Invalidate();
			}
		}

		// Token: 0x0600091E RID: 2334 RVA: 0x0002DA1D File Offset: 0x0002BC1D
		private bool w()
		{
			return this.a.b;
		}

		// Token: 0x0600091F RID: 2335 RVA: 0x0002DA2A File Offset: 0x0002BC2A
		private void d(bool A_1)
		{
			if (A_1 != this.a.b)
			{
				this.a.b = A_1;
				base.Invalidate();
			}
		}

		// Token: 0x06000920 RID: 2336 RVA: 0x0002DA4C File Offset: 0x0002BC4C
		protected override void OnMouseDown(MouseEventArgs me)
		{
			base.OnMouseDown(me);
			this.d(false);
			JNSBD.a(this);
			if (!base.ContainsFocus)
			{
				return;
			}
			if (!this.e && me.Button == MouseButtons.Left)
			{
				if (this.a.c && this.a.a.Contains(me.X, me.Y))
				{
					this.j = true;
					this.c(true);
					this.x();
					return;
				}
				if (this.a == EditStyle.DropDownList)
				{
					this.DropListControl(false);
				}
			}
		}

		// Token: 0x06000921 RID: 2337 RVA: 0x0002DADC File Offset: 0x0002BCDC
		protected override void OnGotFocus(EventArgs e)
		{
			if (this.a != null && this.HasText)
			{
				this.a.Visible = true;
				this.k = true;
				this.a.Select();
				this.k = false;
				base.SetStyle(ControlStyles.Selectable, false);
			}
			if (this.d && this.a != null)
			{
				this.a.BackColor = this.r();
			}
			base.OnGotFocus(e);
			base.Invalidate();
		}

		// Token: 0x06000922 RID: 2338 RVA: 0x0002DB58 File Offset: 0x0002BD58
		protected override void OnValidating(CancelEventArgs e)
		{
			if (this.DroppedDown)
			{
				this.OnDropHide(false);
			}
			else
			{
				this.OnAcceptChanges(EventArgs.Empty);
			}
			base.OnValidating(e);
		}

		// Token: 0x06000923 RID: 2339 RVA: 0x0002DB80 File Offset: 0x0002BD80
		protected override void OnLostFocus(EventArgs e)
		{
			base.SetStyle(ControlStyles.Selectable, true);
			base.OnLostFocus(e);
			if (!base.ContainsFocus)
			{
				JNSBD.a(this, false);
			}
			if (this.d && this.a != null)
			{
				this.a.BackColor = this.r();
			}
			base.Invalidate();
		}

		// Token: 0x06000924 RID: 2340 RVA: 0x0002DBD8 File Offset: 0x0002BDD8
		protected override void OnMouseMove(MouseEventArgs me)
		{
			base.OnMouseMove(me);
			Form form = JNSBD.a(this);
			if (form != null && form.ContainsFocus)
			{
				if (this.j && me.Button == MouseButtons.Left)
				{
					this.c(this.a.a.Contains(me.X, me.Y));
				}
				if (me.Button == MouseButtons.None)
				{
					this.d(this.a.a.Contains(me.X, me.Y));
				}
			}
		}

		// Token: 0x06000925 RID: 2341 RVA: 0x0002DC5F File Offset: 0x0002BE5F
		protected override void OnMouseUp(MouseEventArgs me)
		{
			base.OnMouseUp(me);
			this.c(false);
			this.j = false;
			this.d(false);
		}

		// Token: 0x06000926 RID: 2342 RVA: 0x0002DC80 File Offset: 0x0002BE80
		protected override void OnMouseLeave(EventArgs e)
		{
			base.OnMouseLeave(e);
			if (!base.ClientRectangle.Contains(base.PointToClient(Cursor.Position)))
			{
				this.b(false);
			}
			base.OnMouseLeave(e);
			this.c(false);
			this.j = false;
			this.d(false);
		}

		// Token: 0x06000927 RID: 2343 RVA: 0x0002DCD4 File Offset: 0x0002BED4
		protected override void OnMouseEnter(EventArgs e)
		{
			if (!this.i)
			{
				Form form = JNSBD.a(this);
				if (form != null && form.ContainsFocus)
				{
					this.b(true);
				}
				base.OnMouseEnter(e);
			}
		}

		// Token: 0x06000928 RID: 2344 RVA: 0x0002DD09 File Offset: 0x0002BF09
		private void x()
		{
			this.DropListControl(false);
		}

		// Token: 0x06000929 RID: 2345 RVA: 0x0002DD14 File Offset: 0x0002BF14
		protected internal virtual void DropListControl(bool setCapture)
		{
			this.a = JNSBD.a(this);
			if (this.a != null)
			{
				this.a.Deactivate += this.b;
			}
			this.OnDropDown(EventArgs.Empty);
			base.Invalidate();
			this.l = true;
		}

		// Token: 0x0600092A RID: 2346 RVA: 0x0002DD64 File Offset: 0x0002BF64
		private void b(object A_1, EventArgs A_2)
		{
			this.OnDropHide(true);
		}

		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x0600092B RID: 2347 RVA: 0x0002DD6D File Offset: 0x0002BF6D
		// (set) Token: 0x0600092C RID: 2348 RVA: 0x0002DD75 File Offset: 0x0002BF75
		[DefaultValue(false)]
		[Browsable(false)]
		public bool DroppedDown
		{
			get
			{
				return this.l;
			}
			set
			{
				if (value && this.a == EditStyle.Text)
				{
					return;
				}
				if (value != this.l)
				{
					this.l = value;
					if (value)
					{
						this.DropListControl(true);
						return;
					}
					this.OnDropHide(true);
				}
			}
		}

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x0600092D RID: 2349 RVA: 0x0002DDA5 File Offset: 0x0002BFA5
		IntPtr JNSZ.DropWindowHandle
		{
			get
			{
				return this.a.Handle;
			}
		}

		// Token: 0x0600092E RID: 2350 RVA: 0x0002DDB2 File Offset: 0x0002BFB2
		void JNSZ.OnDropListHide(bool cancel)
		{
			this.OnDropHide(cancel);
		}

		// Token: 0x0600092F RID: 2351 RVA: 0x0002DDBB File Offset: 0x0002BFBB
		void JNSZ.OnComputeRows()
		{
		}

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x06000930 RID: 2352 RVA: 0x0002DDBD File Offset: 0x0002BFBD
		bool JNSZ.UseCompatibleTextRendering
		{
			get
			{
				return this.UseCompatibleTextRendering;
			}
		}

		// Token: 0x06000931 RID: 2353 RVA: 0x0002DDC5 File Offset: 0x0002BFC5
		protected internal virtual void OnVisualStyleChanged()
		{
		}

		// Token: 0x06000932 RID: 2354 RVA: 0x0002DDC7 File Offset: 0x0002BFC7
		protected internal virtual void OnDropHide(bool cancel)
		{
			if (this.a != null)
			{
				this.a.Deactivate -= this.b;
				this.a = null;
			}
			this.l = false;
			this.OnClosed(EventArgs.Empty);
			base.Invalidate();
		}

		// Token: 0x06000933 RID: 2355 RVA: 0x0002DE07 File Offset: 0x0002C007
		internal EditStyle y()
		{
			return this.a;
		}

		// Token: 0x06000934 RID: 2356 RVA: 0x0002DE0F File Offset: 0x0002C00F
		internal void a(EditStyle A_1)
		{
			if (!Enum.IsDefined(typeof(EditStyle), A_1))
			{
				throw new InvalidEnumArgumentException();
			}
			if (A_1 != this.a)
			{
				this.a = A_1;
				this.B();
			}
		}

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x06000935 RID: 2357 RVA: 0x0002DE44 File Offset: 0x0002C044
		// (set) Token: 0x06000936 RID: 2358 RVA: 0x0002DE4C File Offset: 0x0002C04C
		[DefaultValue(ComboStyle.Combo)]
		[Description("Controls the appearance and functionality of the combo box")]
		[Localizable(false)]
		public ComboStyle ComboStyle
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(ComboStyle), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value != this.a)
				{
					this.a = value;
					if (this.a == ComboStyle.Combo)
					{
						this.a(EditStyle.Combo);
						return;
					}
					this.a(EditStyle.DropDownList);
				}
			}
		}

		// Token: 0x06000937 RID: 2359 RVA: 0x0002DE9D File Offset: 0x0002C09D
		private bool z()
		{
			return this.m;
		}

		// Token: 0x06000938 RID: 2360 RVA: 0x0002DEA8 File Offset: 0x0002C0A8
		private void e(bool A_1)
		{
			if (A_1 != this.m)
			{
				this.m = A_1;
				if (this.a != null)
				{
					this.a.WordWrap = this.m;
					this.a.Multiline = this.m;
					this.C();
					return;
				}
				base.Invalidate();
			}
		}

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x06000939 RID: 2361 RVA: 0x0002DEFC File Offset: 0x0002C0FC
		public override bool Focused
		{
			get
			{
				return base.ContainsFocus;
			}
		}

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x0600093A RID: 2362 RVA: 0x0002DF04 File Offset: 0x0002C104
		// (set) Token: 0x0600093B RID: 2363 RVA: 0x0002DF0C File Offset: 0x0002C10C
		[DefaultValue(ImageHorizontalAlignment.BeforeText)]
		[Localizable(false)]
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
					this.C();
				}
			}
		}

		// Token: 0x170001AA RID: 426
		// (get) Token: 0x0600093C RID: 2364 RVA: 0x0002DF24 File Offset: 0x0002C124
		// (set) Token: 0x0600093D RID: 2365 RVA: 0x0002DF2C File Offset: 0x0002C12C
		[Localizable(false)]
		[Description("Determines the vertical alignment of the image.")]
		[DefaultValue(ImageVerticalAlignment.Center)]
		public ImageVerticalAlignment ImageVerticalAlignment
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
					this.C();
				}
			}
		}

		// Token: 0x170001AB RID: 427
		// (get) Token: 0x0600093E RID: 2366 RVA: 0x0002DF44 File Offset: 0x0002C144
		// (set) Token: 0x0600093F RID: 2367 RVA: 0x0002DF4C File Offset: 0x0002C14C
		[Description("Determines how the the text is aligned")]
		[DefaultValue(TextAlignment.Near)]
		[Localizable(false)]
		public TextAlignment TextAlignment
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(TextAlignment), value))
				{
					throw new ArgumentException();
				}
				if (value != this.a)
				{
					this.a = value;
					this.A();
					if (this.a != null)
					{
						this.a.Dispose();
						this.a = null;
					}
					this.C();
				}
			}
		}

		// Token: 0x06000940 RID: 2368 RVA: 0x0002DFAC File Offset: 0x0002C1AC
		private void A()
		{
			if (this.a != null)
			{
				switch (this.a)
				{
				case TextAlignment.Center:
					this.a.TextAlign = HorizontalAlignment.Center;
					return;
				case TextAlignment.Far:
					this.a.TextAlign = HorizontalAlignment.Right;
					return;
				default:
					this.a.TextAlign = HorizontalAlignment.Left;
					break;
				}
			}
		}

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x06000941 RID: 2369 RVA: 0x0002E000 File Offset: 0x0002C200
		// (set) Token: 0x06000942 RID: 2370 RVA: 0x0002E008 File Offset: 0x0002C208
		[DefaultValue(CharacterCasing.Normal)]
		[Description("Specifies whether the control modifies the case of characters as they are typed.")]
		[Localizable(true)]
		public CharacterCasing CharacterCasing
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
					if (this.a != null)
					{
						this.a.CharacterCasing = value;
					}
				}
			}
		}

		// Token: 0x170001AD RID: 429
		// (get) Token: 0x06000943 RID: 2371 RVA: 0x0002E02E File Offset: 0x0002C22E
		// (set) Token: 0x06000944 RID: 2372 RVA: 0x0002E038 File Offset: 0x0002C238
		public override bool AllowDrop
		{
			get
			{
				return this.n;
			}
			set
			{
				if (value != this.n)
				{
					UIPermission uipermission = new UIPermission(UIPermissionClipboard.AllClipboard);
					uipermission.Assert();
					try
					{
						this.n = value;
						if (this.a != null)
						{
							base.AllowDrop = false;
							this.a.AllowDrop = this.n;
						}
						else
						{
							base.AllowDrop = this.n;
						}
					}
					finally
					{
						CodeAccessPermission.RevertAssert();
					}
				}
			}
		}

		// Token: 0x170001AE RID: 430
		// (get) Token: 0x06000945 RID: 2373 RVA: 0x0002E0A8 File Offset: 0x0002C2A8
		[Browsable(false)]
		public TextBox TextBox
		{
			get
			{
				if (this.o && base.IsHandleCreated && !base.IsDisposed && !base.Disposing)
				{
					using (Graphics graphics = base.CreateGraphics())
					{
						this.a(graphics);
					}
				}
				return this.a;
			}
		}

		// Token: 0x06000946 RID: 2374 RVA: 0x0002E108 File Offset: 0x0002C308
		private void B()
		{
			if (this.y() == EditStyle.Combo)
			{
				if (this.a == null)
				{
					this.a = new TextBox();
					if (!this.b && this.a.ContextMenu == this.c())
					{
						this.a.ContextMenu = null;
					}
					else
					{
						this.a.ContextMenu = this.c();
					}
					this.a.Visible = base.Enabled;
					this.a.WordWrap = false;
					this.a.Multiline = false;
					this.a.BorderStyle = System.Windows.Forms.BorderStyle.None;
					this.a.Text = this.Text;
					this.a.TabStop = false;
					this.a.ReadOnly = this.e;
					UIPermission uipermission = new UIPermission(UIPermissionClipboard.AllClipboard);
					uipermission.Assert();
					try
					{
						base.AllowDrop = false;
						this.a.AllowDrop = this.n;
					}
					finally
					{
						CodeAccessPermission.RevertAssert();
					}
					this.a.RightToLeft = RightToLeft.Inherit;
					this.a.BackColor = this.r();
					this.a.ForeColor = this.q();
					this.a.Click += this.i;
					this.a.DoubleClick += this.j;
					this.a.DragEnter += this.a;
					this.a.DragLeave += this.d;
					this.a.DragOver += this.b;
					this.a.GotFocus += this.c;
					this.a.KeyDown += this.a;
					this.a.KeyPress += this.a;
					this.a.KeyUp += this.b;
					this.a.LostFocus += this.e;
					this.a.MouseDown += this.a;
					this.a.MouseEnter += this.f;
					this.a.MouseLeave += this.g;
					this.a.MouseMove += this.c;
					this.a.MouseUp += this.b;
					this.a.TextChanged += this.k;
					base.Controls.Add(this.a);
				}
			}
			else if (this.a != null)
			{
				this.a.Click -= this.i;
				this.a.DoubleClick -= this.j;
				this.a.DragEnter -= this.a;
				this.a.DragLeave -= this.d;
				this.a.DragOver -= this.b;
				this.a.GotFocus -= this.c;
				this.a.KeyDown -= this.a;
				this.a.KeyPress -= this.a;
				this.a.KeyUp -= this.b;
				this.a.LostFocus -= this.e;
				this.a.MouseDown -= this.a;
				this.a.MouseEnter -= this.f;
				this.a.MouseLeave -= this.g;
				this.a.MouseMove -= this.c;
				this.a.MouseUp -= this.b;
				this.a.TextChanged -= this.k;
				base.Controls.Remove(this.a);
				this.a.Dispose();
				this.a = null;
				UIPermission uipermission2 = new UIPermission(UIPermissionClipboard.AllClipboard);
				uipermission2.Assert();
				try
				{
					base.AllowDrop = this.n;
				}
				finally
				{
					CodeAccessPermission.RevertAssert();
				}
			}
			this.C();
		}

		// Token: 0x06000947 RID: 2375 RVA: 0x0002E598 File Offset: 0x0002C798
		private void c(object A_1, EventArgs A_2)
		{
			if (!this.k)
			{
				this.OnGotFocus(A_2);
			}
		}

		// Token: 0x06000948 RID: 2376 RVA: 0x0002E5AC File Offset: 0x0002C7AC
		public new bool Focus()
		{
			bool result;
			try
			{
				if (this.a != null && this.HasText)
				{
					this.a.Visible = true;
					result = JNSBD.a(this.a);
				}
				else
				{
					result = base.Focus();
				}
			}
			catch
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06000949 RID: 2377 RVA: 0x0002E604 File Offset: 0x0002C804
		public void CommitSelection()
		{
			this.OnAcceptChanges(EventArgs.Empty);
		}

		// Token: 0x0600094A RID: 2378 RVA: 0x0002E611 File Offset: 0x0002C811
		private void a(object A_1, DragEventArgs A_2)
		{
			base.OnDragEnter(A_2);
		}

		// Token: 0x0600094B RID: 2379 RVA: 0x0002E61A File Offset: 0x0002C81A
		private void d(object A_1, EventArgs A_2)
		{
			base.OnDragLeave(A_2);
		}

		// Token: 0x0600094C RID: 2380 RVA: 0x0002E623 File Offset: 0x0002C823
		private void b(object A_1, DragEventArgs A_2)
		{
			base.OnDragOver(A_2);
		}

		// Token: 0x0600094D RID: 2381 RVA: 0x0002E62C File Offset: 0x0002C82C
		private void e(object A_1, EventArgs A_2)
		{
			if (!base.ContainsFocus && !this.DroppedDown)
			{
				this.OnLostFocus(A_2);
			}
		}

		// Token: 0x0600094E RID: 2382 RVA: 0x0002E645 File Offset: 0x0002C845
		private void f(object A_1, EventArgs A_2)
		{
			if (!this.i)
			{
				this.OnMouseEnter(A_2);
			}
		}

		// Token: 0x0600094F RID: 2383 RVA: 0x0002E658 File Offset: 0x0002C858
		private void g(object A_1, EventArgs A_2)
		{
			Point pt = base.PointToClient(Cursor.Position);
			if (!base.ClientRectangle.Contains(pt))
			{
				this.OnMouseLeave(A_2);
			}
		}

		// Token: 0x06000950 RID: 2384 RVA: 0x0002E689 File Offset: 0x0002C889
		protected override void OnBackColorChanged(EventArgs e)
		{
			if (this.a != null)
			{
				this.a.BackColor = this.r();
			}
			base.OnBackColorChanged(e);
		}

		// Token: 0x06000951 RID: 2385 RVA: 0x0002E6AB File Offset: 0x0002C8AB
		protected override AccessibleObject CreateAccessibilityInstance()
		{
			return new JNSAL(this);
		}

		// Token: 0x06000952 RID: 2386 RVA: 0x0002E6B3 File Offset: 0x0002C8B3
		protected override void OnEnabledChanged(EventArgs e)
		{
			base.OnEnabledChanged(e);
			TextBox textBox = this.a;
		}

		// Token: 0x06000953 RID: 2387 RVA: 0x0002E6C3 File Offset: 0x0002C8C3
		protected override void OnSystemColorsChanged(EventArgs e)
		{
			base.OnSystemColorsChanged(e);
			this.a.a(this.VisualStyle, this.n());
			base.Invalidate();
		}

		// Token: 0x06000954 RID: 2388 RVA: 0x0002E6EC File Offset: 0x0002C8EC
		protected override void OnRightToLeftChanged(EventArgs e)
		{
			base.OnRightToLeftChanged(e);
			if (this.a != null)
			{
				this.a.Dispose();
				this.a = null;
			}
			if (this.a != null)
			{
				this.a.c();
				this.a = null;
			}
			this.C();
		}

		// Token: 0x06000955 RID: 2389 RVA: 0x0002E73C File Offset: 0x0002C93C
		protected override void OnFontChanged(EventArgs e)
		{
			base.OnFontChanged(e);
			if (this.a != null && !base.Disposing && !base.IsDisposed && base.Parent != null)
			{
				try
				{
					this.a.Font = this.Font;
				}
				catch
				{
				}
			}
			if (this.g)
			{
				this.C();
			}
		}

		// Token: 0x06000956 RID: 2390 RVA: 0x0002E7A4 File Offset: 0x0002C9A4
		internal void C()
		{
			this.o = true;
			base.Invalidate();
		}

		// Token: 0x06000957 RID: 2391 RVA: 0x0002E7B3 File Offset: 0x0002C9B3
		protected override void OnForeColorChanged(EventArgs e)
		{
			if (this.a != null)
			{
				this.a.ForeColor = this.q();
			}
			base.OnForeColorChanged(e);
		}

		// Token: 0x06000958 RID: 2392 RVA: 0x0002E7D5 File Offset: 0x0002C9D5
		[EditorBrowsable(EditorBrowsableState.Never)]
		protected internal virtual void OnCancelChanges(EventArgs e)
		{
			if (this.l)
			{
				this.OnDropHide(true);
			}
		}

		// Token: 0x06000959 RID: 2393 RVA: 0x0002E7E6 File Offset: 0x0002C9E6
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal void a(EventHandler A_1)
		{
			this.a = (EventHandler)Delegate.Combine(this.a, A_1);
		}

		// Token: 0x0600095A RID: 2394 RVA: 0x0002E7FF File Offset: 0x0002C9FF
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal void b(EventHandler A_1)
		{
			this.a = (EventHandler)Delegate.Remove(this.a, A_1);
		}

		// Token: 0x0600095B RID: 2395 RVA: 0x0002E818 File Offset: 0x0002CA18
		[EditorBrowsable(EditorBrowsableState.Never)]
		protected internal virtual void OnAcceptChanges(EventArgs e)
		{
			if (this.l)
			{
				this.OnDropHide(false);
				return;
			}
			if (this.a != null)
			{
				this.a(this, e);
			}
		}

		// Token: 0x0600095C RID: 2396 RVA: 0x0002E83F File Offset: 0x0002CA3F
		private void h(object A_1, EventArgs A_2)
		{
			this.OnKeyPressed(A_2);
		}

		// Token: 0x0600095D RID: 2397 RVA: 0x0002E848 File Offset: 0x0002CA48
		private void a(object A_1, KeyPressEventArgs A_2)
		{
			this.OnKeyPress(A_2);
		}

		// Token: 0x0600095E RID: 2398 RVA: 0x0002E851 File Offset: 0x0002CA51
		private void a(object A_1, KeyEventArgs A_2)
		{
			this.OnKeyDown(A_2);
		}

		// Token: 0x0600095F RID: 2399 RVA: 0x0002E85A File Offset: 0x0002CA5A
		private void b(object A_1, KeyEventArgs A_2)
		{
			this.OnKeyUp(A_2);
		}

		// Token: 0x06000960 RID: 2400 RVA: 0x0002E863 File Offset: 0x0002CA63
		private void a(object A_1, MouseEventArgs A_2)
		{
			base.OnMouseDown(JNSBD.a((Control)A_1, this, A_2));
		}

		// Token: 0x06000961 RID: 2401 RVA: 0x0002E878 File Offset: 0x0002CA78
		private void b(object A_1, MouseEventArgs A_2)
		{
			base.OnMouseUp(JNSBD.a((Control)A_1, this, A_2));
		}

		// Token: 0x06000962 RID: 2402 RVA: 0x0002E88D File Offset: 0x0002CA8D
		private void c(object A_1, MouseEventArgs A_2)
		{
			base.OnMouseMove(JNSBD.a((Control)A_1, this, A_2));
		}

		// Token: 0x06000963 RID: 2403 RVA: 0x0002E8A2 File Offset: 0x0002CAA2
		private void i(object A_1, EventArgs A_2)
		{
			base.OnClick(A_2);
		}

		// Token: 0x06000964 RID: 2404 RVA: 0x0002E8AB File Offset: 0x0002CAAB
		private void j(object A_1, EventArgs A_2)
		{
			base.OnDoubleClick(A_2);
		}

		// Token: 0x06000965 RID: 2405 RVA: 0x0002E8B4 File Offset: 0x0002CAB4
		protected internal virtual void OnKeyPressed(EventArgs e)
		{
		}

		// Token: 0x170001AF RID: 431
		// (get) Token: 0x06000966 RID: 2406 RVA: 0x0002E8B6 File Offset: 0x0002CAB6
		// (set) Token: 0x06000967 RID: 2407 RVA: 0x0002E8C0 File Offset: 0x0002CAC0
		[Localizable(true)]
		[DefaultValue("")]
		[Bindable(BindableSupport.Yes)]
		public override string Text
		{
			get
			{
				return base.Text;
			}
			set
			{
				if (value != this.Text)
				{
					base.Text = value;
					this.a(null);
					if (this.a != null && this.a.Text != value)
					{
						this.a.Text = value;
						try
						{
							if (value != null)
							{
								this.a(0, 0);
							}
							return;
						}
						catch (SecurityException)
						{
							this.a.SelectAll();
							return;
						}
					}
					base.Invalidate();
				}
			}
		}

		// Token: 0x06000968 RID: 2408 RVA: 0x0002E944 File Offset: 0x0002CB44
		[EditorBrowsable(EditorBrowsableState.Never)]
		protected virtual void InternalProcessChar(char keyChar)
		{
		}

		// Token: 0x06000969 RID: 2409 RVA: 0x0002E946 File Offset: 0x0002CB46
		internal Image D()
		{
			return this.a;
		}

		// Token: 0x0600096A RID: 2410 RVA: 0x0002E94E File Offset: 0x0002CB4E
		internal void a(Image A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				this.C();
			}
		}

		// Token: 0x0600096B RID: 2411 RVA: 0x0002E968 File Offset: 0x0002CB68
		private void k(object A_1, EventArgs A_2)
		{
			base.Text = this.a.Text;
			if (this.D() != null)
			{
				int selectionStart = this.TextBox.SelectionStart;
				this.a(null);
				this.a.SelectionStart = selectionStart;
			}
			if (this.c > 0)
			{
				this.c--;
				if (this.c == 0)
				{
					this.OnKeyPressed(A_2);
				}
			}
		}

		// Token: 0x0600096C RID: 2412 RVA: 0x0002E9D3 File Offset: 0x0002CBD3
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal void c(EventHandler A_1)
		{
			this.b = (EventHandler)Delegate.Combine(this.b, A_1);
		}

		// Token: 0x0600096D RID: 2413 RVA: 0x0002E9EC File Offset: 0x0002CBEC
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal void d(EventHandler A_1)
		{
			this.b = (EventHandler)Delegate.Remove(this.b, A_1);
		}

		// Token: 0x0600096E RID: 2414 RVA: 0x0002EA05 File Offset: 0x0002CC05
		[EditorBrowsable(EditorBrowsableState.Never)]
		protected internal virtual void OnChange(EventArgs e)
		{
			if (this.b != null)
			{
				this.b(this, e);
			}
		}

		// Token: 0x0600096F RID: 2415 RVA: 0x0002EA1C File Offset: 0x0002CC1C
		[UIPermission(SecurityAction.LinkDemand, Window = UIPermissionWindow.AllWindows)]
		protected override bool ProcessDialogKey(Keys keyData)
		{
			if (this.e)
			{
				return base.ProcessDialogKey(keyData);
			}
			if (keyData <= Keys.Return)
			{
				if (keyData == Keys.Tab)
				{
					bool flag = this.a;
					this.a = false;
					bool result = base.ProcessDialogKey(keyData);
					this.a = flag;
					return result;
				}
				if (keyData == Keys.Return)
				{
					bool flag2 = this.l;
					this.OnAcceptChanges(EventArgs.Empty);
					if (flag2)
					{
						return true;
					}
				}
			}
			else if (keyData != Keys.Escape)
			{
				if ((keyData == Keys.F4 || keyData == (Keys.Back | Keys.Space | Keys.Alt)) && this.y() != EditStyle.Text)
				{
					if (this.l)
					{
						this.OnDropHide(false);
					}
					else
					{
						this.DropListControl(true);
					}
					return true;
				}
			}
			else if (this.a != EditStyle.Text)
			{
				if (this.l)
				{
					this.OnDropHide(true);
					return true;
				}
				this.OnCancelChanges(EventArgs.Empty);
				return base.ProcessDialogKey(keyData);
			}
			return base.ProcessDialogKey(keyData);
		}

		// Token: 0x06000970 RID: 2416 RVA: 0x0002EAF2 File Offset: 0x0002CCF2
		protected override void OnKeyPress(KeyPressEventArgs e)
		{
			base.OnKeyPress(e);
			if (e.KeyChar != '\r' && e.KeyChar != '\b')
			{
				this.c = 1;
				return;
			}
			this.c = -1;
		}

		// Token: 0x06000971 RID: 2417 RVA: 0x0002EB20 File Offset: 0x0002CD20
		protected override void OnKeyDown(KeyEventArgs e)
		{
			base.OnKeyDown(e);
			if (!e.Handled && !this.ReadOnly)
			{
				Keys keyCode = e.KeyCode;
				if (keyCode != Keys.Return)
				{
					if (keyCode == Keys.Escape)
					{
						this.DroppedDown = false;
						return;
					}
					if (keyCode != Keys.F4)
					{
						return;
					}
					if ((Control.ModifierKeys & Keys.Alt) != Keys.Alt)
					{
						this.DroppedDown = !this.l;
						return;
					}
				}
				else if (this.DroppedDown)
				{
					this.OnDropHide(false);
				}
			}
		}

		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x06000972 RID: 2418 RVA: 0x0002EB94 File Offset: 0x0002CD94
		// (set) Token: 0x06000973 RID: 2419 RVA: 0x0002EB9C File Offset: 0x0002CD9C
		[Localizable(true)]
		[Description("Indicates whether the control should display an image.")]
		[DefaultValue(true)]
		public bool HasImage
		{
			get
			{
				return this.p;
			}
			set
			{
				if (value != this.p)
				{
					this.p = value;
					this.C();
				}
			}
		}

		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x06000974 RID: 2420 RVA: 0x0002EBB4 File Offset: 0x0002CDB4
		// (set) Token: 0x06000975 RID: 2421 RVA: 0x0002EBBC File Offset: 0x0002CDBC
		[Description("Indicates whether the control should display text.")]
		[DefaultValue(true)]
		[Localizable(true)]
		public bool HasText
		{
			get
			{
				return this.q;
			}
			set
			{
				if (value != this.q)
				{
					this.q = value;
					this.B();
					this.C();
				}
			}
		}

		// Token: 0x06000976 RID: 2422 RVA: 0x0002EBDA File Offset: 0x0002CDDA
		internal void a(int A_1, int A_2, int A_3, int A_4)
		{
			this.d = A_1;
			this.f = A_2;
			this.e = A_3;
			this.g = A_4;
			this.C();
		}

		// Token: 0x06000977 RID: 2423 RVA: 0x0002EBFF File Offset: 0x0002CDFF
		internal int E()
		{
			return this.h;
		}

		// Token: 0x06000978 RID: 2424 RVA: 0x0002EC07 File Offset: 0x0002CE07
		internal void a(int A_1)
		{
			if (this.h != A_1)
			{
				this.h = A_1;
				this.b = global::a.a("");
				this.C();
			}
		}

		// Token: 0x06000979 RID: 2425 RVA: 0x0002EC2F File Offset: 0x0002CE2F
		internal string F()
		{
			return this.b;
		}

		// Token: 0x0600097A RID: 2426 RVA: 0x0002EC37 File Offset: 0x0002CE37
		internal void a(string A_1)
		{
			if (A_1 == null)
			{
				A_1 = global::a.a("");
			}
			if (this.b != A_1)
			{
				this.b = A_1;
				this.h = -1;
				this.C();
			}
		}

		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x0600097B RID: 2427 RVA: 0x0002EC6A File Offset: 0x0002CE6A
		// (set) Token: 0x0600097C RID: 2428 RVA: 0x0002EC72 File Offset: 0x0002CE72
		[DefaultValue(null)]
		[Description("The ImageList that contains the images used in the control.")]
		[Localizable(true)]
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
					if (this.a != null)
					{
						this.a.a(value);
					}
					this.C();
				}
			}
		}

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x0600097D RID: 2429 RVA: 0x0002EC9E File Offset: 0x0002CE9E
		[Description("Represents the format style used to draw the items")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public UIFormatStyle ItemsFormatStyle
		{
			get
			{
				if (this.a == null)
				{
					this.a = new UIFormatStyle(this);
				}
				return this.a;
			}
		}

		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x0600097E RID: 2430 RVA: 0x0002ECBA File Offset: 0x0002CEBA
		[Description("Represents the format style used to draw the selected item")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public UIFormatStyle SelectedItemFormatStyle
		{
			get
			{
				if (this.b == null)
				{
					this.b = new UIFormatStyle(this);
				}
				return this.b;
			}
		}

		// Token: 0x0600097F RID: 2431 RVA: 0x0002ECD8 File Offset: 0x0002CED8
		internal void a(int A_1, int A_2)
		{
			if (this.a != null)
			{
				int start;
				int length;
				if (A_1 < A_2)
				{
					start = A_1;
					length = A_2 - A_1;
				}
				else
				{
					start = A_2;
					length = A_1 - A_2;
				}
				this.a.Select(start, length);
				this.a.ScrollToCaret();
			}
		}

		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x06000980 RID: 2432 RVA: 0x0002ED17 File Offset: 0x0002CF17
		// (set) Token: 0x06000981 RID: 2433 RVA: 0x0002ED1F File Offset: 0x0002CF1F
		[Localizable(true)]
		[Description("Indicates whether literals should be included when updating a masked value.")]
		[DefaultValue(true)]
		public bool IncludeLiterals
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
				}
			}
		}

		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x06000982 RID: 2434 RVA: 0x0002ED31 File Offset: 0x0002CF31
		// (set) Token: 0x06000983 RID: 2435 RVA: 0x0002ED39 File Offset: 0x0002CF39
		[DefaultValue(8)]
		[Description("Indicates the maximum number of entries to display in the dropdown list.")]
		public int MaxDropDownItems
		{
			get
			{
				return this.i;
			}
			set
			{
				this.i = value;
			}
		}

		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x06000984 RID: 2436 RVA: 0x0002ED42 File Offset: 0x0002CF42
		// (set) Token: 0x06000985 RID: 2437 RVA: 0x0002ED4A File Offset: 0x0002CF4A
		[DefaultValue(-1)]
		[Description("Indicates the maximum of the dropdown list.")]
		public int MaxDropDownWidth
		{
			get
			{
				return this.j;
			}
			set
			{
				this.j = value;
			}
		}

		// Token: 0x06000986 RID: 2438 RVA: 0x0002ED53 File Offset: 0x0002CF53
		internal int G()
		{
			if (this.a == null)
			{
				return 0;
			}
			return this.a.MaxLength;
		}

		// Token: 0x06000987 RID: 2439 RVA: 0x0002ED6A File Offset: 0x0002CF6A
		internal void b(int A_1)
		{
			if (this.a != null)
			{
				this.a.MaxLength = A_1;
			}
		}

		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x06000988 RID: 2440 RVA: 0x0002ED80 File Offset: 0x0002CF80
		// (set) Token: 0x06000989 RID: 2441 RVA: 0x0002ED88 File Offset: 0x0002CF88
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("Represents the object used to draw buttons and scroll bars in the control.")]
		public UIControlAppearance ControlAppearance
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
					this.OnControlStyleChanged();
				}
			}
		}

		// Token: 0x0600098A RID: 2442 RVA: 0x0002EDA0 File Offset: 0x0002CFA0
		internal DropDownAnimation H()
		{
			return this.a;
		}

		// Token: 0x0600098B RID: 2443 RVA: 0x0002EDA8 File Offset: 0x0002CFA8
		internal void a(DropDownAnimation A_1)
		{
			if (!Enum.IsDefined(typeof(DropDownAnimation), A_1))
			{
				throw new InvalidEnumArgumentException();
			}
			this.a = A_1;
		}

		// Token: 0x0600098C RID: 2444 RVA: 0x0002EDCE File Offset: 0x0002CFCE
		protected virtual void OnControlStyleChanged()
		{
			if (this.a != null)
			{
				this.a.a(this.ControlAppearance);
			}
		}

		// Token: 0x14000047 RID: 71
		// (add) Token: 0x0600098D RID: 2445 RVA: 0x0002EDE9 File Offset: 0x0002CFE9
		// (remove) Token: 0x0600098E RID: 2446 RVA: 0x0002EDFC File Offset: 0x0002CFFC
		[Description("Event fired when the ReadOnly property has changed.")]
		public event EventHandler ReadOnlyChanged
		{
			add
			{
				base.Events.AddHandler(UIComboBase.b, value);
			}
			remove
			{
				base.Events.RemoveHandler(UIComboBase.b, value);
			}
		}

		// Token: 0x0600098F RID: 2447 RVA: 0x0002EE10 File Offset: 0x0002D010
		protected virtual void OnReadOnlyChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[UIComboBase.b] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x14000048 RID: 72
		// (add) Token: 0x06000990 RID: 2448 RVA: 0x0002EE3E File Offset: 0x0002D03E
		// (remove) Token: 0x06000991 RID: 2449 RVA: 0x0002EE51 File Offset: 0x0002D051
		[Description("Event fired when the drop down list is about to be displayed.")]
		public event CancelEventHandler DroppingDown
		{
			add
			{
				base.Events.AddHandler(UIComboBase.c, value);
			}
			remove
			{
				base.Events.RemoveHandler(UIComboBase.c, value);
			}
		}

		// Token: 0x06000992 RID: 2450 RVA: 0x0002EE64 File Offset: 0x0002D064
		protected virtual void OnDroppingDown(CancelEventArgs e)
		{
			CancelEventHandler cancelEventHandler = base.Events[UIComboBase.c] as CancelEventHandler;
			if (cancelEventHandler != null)
			{
				cancelEventHandler(this, e);
			}
		}

		// Token: 0x14000049 RID: 73
		// (add) Token: 0x06000993 RID: 2451 RVA: 0x0002EE92 File Offset: 0x0002D092
		// (remove) Token: 0x06000994 RID: 2452 RVA: 0x0002EEA5 File Offset: 0x0002D0A5
		[Description("Event fired when the drop down list is closed.")]
		public event EventHandler Closed
		{
			add
			{
				base.Events.AddHandler(UIComboBase.d, value);
			}
			remove
			{
				base.Events.RemoveHandler(UIComboBase.d, value);
			}
		}

		// Token: 0x06000995 RID: 2453 RVA: 0x0002EEB8 File Offset: 0x0002D0B8
		protected virtual void OnClosed(EventArgs e)
		{
			EventHandler eventHandler = base.Events[UIComboBase.d] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x1400004A RID: 74
		// (add) Token: 0x06000996 RID: 2454 RVA: 0x0002EEE6 File Offset: 0x0002D0E6
		// (remove) Token: 0x06000997 RID: 2455 RVA: 0x0002EEFF File Offset: 0x0002D0FF
		[Description("Event fired when the drop-down list is shown.")]
		public event EventHandler DropDown
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				this.c = (EventHandler)Delegate.Combine(this.c, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				this.c = (EventHandler)Delegate.Remove(this.c, value);
			}
		}

		// Token: 0x06000998 RID: 2456 RVA: 0x0002EF18 File Offset: 0x0002D118
		protected virtual void OnDropDown(EventArgs e)
		{
			if (this.c != null)
			{
				this.c(this, e);
			}
		}

		// Token: 0x06000999 RID: 2457 RVA: 0x0002EF2F File Offset: 0x0002D12F
		[EditorBrowsable(EditorBrowsableState.Never)]
		protected internal virtual void OnDoMouseWheel(int delta)
		{
		}

		// Token: 0x0600099A RID: 2458 RVA: 0x0002EF31 File Offset: 0x0002D131
		protected override void OnMouseWheel(MouseEventArgs e)
		{
			base.OnMouseWheel(e);
			this.OnDoMouseWheel(e.Delta);
		}

		// Token: 0x0600099B RID: 2459 RVA: 0x0002EF46 File Offset: 0x0002D146
		internal char I()
		{
			return this.a;
		}

		// Token: 0x0600099C RID: 2460 RVA: 0x0002EF50 File Offset: 0x0002D150
		internal void a(char A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				EditStyle a_ = this.a;
				this.a(EditStyle.Text);
				this.a(a_);
			}
		}

		// Token: 0x0600099D RID: 2461 RVA: 0x0002EF82 File Offset: 0x0002D182
		protected override bool IsInputChar(char charCode)
		{
			return char.IsLetterOrDigit(charCode) || base.IsInputChar(charCode);
		}

		// Token: 0x0400026A RID: 618
		private const int _Deleted;

		// Token: 0x0400026B RID: 619
		internal TextBox a;

		// Token: 0x0400026C RID: 620
		internal JNSCN a;

		// Token: 0x0400026D RID: 621
		private Rectangle a = Rectangle.Empty;

		// Token: 0x0400026E RID: 622
		private Rectangle b = Rectangle.Empty;

		// Token: 0x0400026F RID: 623
		private Rectangle c = Rectangle.Empty;

		// Token: 0x04000270 RID: 624
		internal JNSCY a;

		// Token: 0x04000271 RID: 625
		internal bool a = true;

		// Token: 0x04000272 RID: 626
		private Janus.Windows.UI.Office2007ColorScheme a;

		// Token: 0x04000273 RID: 627
		private bool b = true;

		// Token: 0x04000274 RID: 628
		private UIBarsLicenseProvider.a a;

		// Token: 0x04000275 RID: 629
		private static readonly object a = new object();

		// Token: 0x04000276 RID: 630
		private static bool c;

		// Token: 0x04000277 RID: 631
		private bool d;

		// Token: 0x04000278 RID: 632
		private ContextMenu a;

		// Token: 0x04000279 RID: 633
		private Font a;

		// Token: 0x0400027A RID: 634
		private bool e;

		// Token: 0x0400027B RID: 635
		private Color a = Color.Empty;

		// Token: 0x0400027C RID: 636
		private bool f = true;

		// Token: 0x0400027D RID: 637
		private int a = 20;

		// Token: 0x0400027E RID: 638
		private JNSBV a;

		// Token: 0x0400027F RID: 639
		private bool? a;

		// Token: 0x04000280 RID: 640
		private JNSBW a;

		// Token: 0x04000281 RID: 641
		private StringFormat a;

		// Token: 0x04000282 RID: 642
		private bool g = true;

		// Token: 0x04000283 RID: 643
		private int b;

		// Token: 0x04000284 RID: 644
		private bool h = true;

		// Token: 0x04000285 RID: 645
		private Janus.Windows.UI.VisualStyle a = Janus.Windows.UI.VisualStyle.Standard;

		// Token: 0x04000286 RID: 646
		private Color b;

		// Token: 0x04000287 RID: 647
		private Office2007ControlRenderer a;

		// Token: 0x04000288 RID: 648
		private VisualStyleManager a;

		// Token: 0x04000289 RID: 649
		private string a;

		// Token: 0x0400028A RID: 650
		private JanusColorScheme a;

		// Token: 0x0400028B RID: 651
		private Janus.Windows.UI.BorderStyle a = Janus.Windows.UI.BorderStyle.SunkenLight3D;

		// Token: 0x0400028C RID: 652
		private HoverMode a = HoverMode.None;

		// Token: 0x0400028D RID: 653
		private UIStateStyles a;

		// Token: 0x0400028E RID: 654
		private JNSAX a;

		// Token: 0x0400028F RID: 655
		private bool i;

		// Token: 0x04000290 RID: 656
		private bool j;

		// Token: 0x04000291 RID: 657
		private bool k;

		// Token: 0x04000292 RID: 658
		private Form a;

		// Token: 0x04000293 RID: 659
		private bool l;

		// Token: 0x04000294 RID: 660
		private EditStyle a = EditStyle.Combo;

		// Token: 0x04000295 RID: 661
		private ComboStyle a;

		// Token: 0x04000296 RID: 662
		private bool m;

		// Token: 0x04000297 RID: 663
		private ImageHorizontalAlignment a = ImageHorizontalAlignment.BeforeText;

		// Token: 0x04000298 RID: 664
		private ImageVerticalAlignment a = ImageVerticalAlignment.Center;

		// Token: 0x04000299 RID: 665
		private TextAlignment a = TextAlignment.Near;

		// Token: 0x0400029A RID: 666
		private CharacterCasing a;

		// Token: 0x0400029B RID: 667
		private bool n;

		// Token: 0x0400029C RID: 668
		private bool o = true;

		// Token: 0x0400029D RID: 669
		private EventHandler a;

		// Token: 0x0400029E RID: 670
		internal Image a;

		// Token: 0x0400029F RID: 671
		private EventHandler b;

		// Token: 0x040002A0 RID: 672
		private int c;

		// Token: 0x040002A1 RID: 673
		private bool p = true;

		// Token: 0x040002A2 RID: 674
		private bool q = true;

		// Token: 0x040002A3 RID: 675
		private int d;

		// Token: 0x040002A4 RID: 676
		private int e;

		// Token: 0x040002A5 RID: 677
		private int f;

		// Token: 0x040002A6 RID: 678
		private int g;

		// Token: 0x040002A7 RID: 679
		private int h = -1;

		// Token: 0x040002A8 RID: 680
		private string b = global::a.a("");

		// Token: 0x040002A9 RID: 681
		private ImageList a;

		// Token: 0x040002AA RID: 682
		private UIFormatStyle a;

		// Token: 0x040002AB RID: 683
		private UIFormatStyle b;

		// Token: 0x040002AC RID: 684
		private bool r = true;

		// Token: 0x040002AD RID: 685
		private int i = 8;

		// Token: 0x040002AE RID: 686
		private int j = -1;

		// Token: 0x040002AF RID: 687
		private UIControlAppearance a;

		// Token: 0x040002B0 RID: 688
		private DropDownAnimation a = DropDownAnimation.None;

		// Token: 0x040002B1 RID: 689
		private static readonly object b = new object();

		// Token: 0x040002B2 RID: 690
		private static readonly object c = new object();

		// Token: 0x040002B3 RID: 691
		private static readonly object d = new object();

		// Token: 0x040002B4 RID: 692
		private EventHandler c;

		// Token: 0x040002B5 RID: 693
		private char a;
	}
}
