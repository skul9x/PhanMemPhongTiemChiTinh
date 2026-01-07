using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Drawing.Imaging;
using System.Reflection;
using System.Windows.Forms;
using Janus.Windows.Common;
using Janus.Windows.EditControls.Design;
using Janus.Windows.UI;
using Janus.Windows.UI.Design;
using Janus.Windows.UI.Internal;

namespace Janus.Windows.EditControls
{
	// Token: 0x02000028 RID: 40
	[DefaultEvent("SelectedColorChanged")]
	[LicenseProvider(typeof(UIBarsLicenseProvider))]
	[Designer(typeof(UIColorPickerDesigner))]
	public class UIColorPicker : Control, IFormatStyleOwner, ISupportVisualStyles
	{
		// Token: 0x06000833 RID: 2099 RVA: 0x000292C8 File Offset: 0x000274C8
		public UIColorPicker()
		{
			if (Assembly.GetCallingAssembly() != base.GetType().Assembly)
			{
				this.b();
			}
			this.c();
			base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
			base.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
			base.SetStyle(ControlStyles.SupportsTransparentBackColor, true);
			base.SetStyle(ControlStyles.ResizeRedraw, true);
			VisualStyleManager.Office2007DefaultChanged += this.a;
		}

		// Token: 0x06000834 RID: 2100 RVA: 0x000293CD File Offset: 0x000275CD
		private void a(object A_1, EventArgs A_2)
		{
			base.Invalidate();
		}

		// Token: 0x06000835 RID: 2101 RVA: 0x000293D5 File Offset: 0x000275D5
		internal UIBarsLicenseProvider.b a()
		{
			if (this.a != null)
			{
				return this.a.a();
			}
			return null;
		}

		// Token: 0x06000836 RID: 2102 RVA: 0x000293EC File Offset: 0x000275EC
		private void b()
		{
			if (UIColorPicker.a)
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
						LicenseManager.LockContext(UIColorPicker.a);
						this.a = (UIBarsLicenseProvider.a)LicenseManager.Validate(typeof(UIColorPicker), this);
						if (this.a != null)
						{
							UIColorPicker.a = true;
						}
					}
					finally
					{
						LicenseManager.UnlockContext(UIColorPicker.a);
						LicenseManager.CurrentContext = currentContext;
					}
					return;
				}
			}
			this.a = (UIBarsLicenseProvider.a)LicenseManager.Validate(typeof(UIColorPicker), this);
		}

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x06000837 RID: 2103 RVA: 0x000294B4 File Offset: 0x000276B4
		// (set) Token: 0x06000838 RID: 2104 RVA: 0x000294BC File Offset: 0x000276BC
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

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x06000839 RID: 2105 RVA: 0x000294C5 File Offset: 0x000276C5
		// (set) Token: 0x0600083A RID: 2106 RVA: 0x000294CD File Offset: 0x000276CD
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

		// Token: 0x0600083B RID: 2107 RVA: 0x000294D6 File Offset: 0x000276D6
		void IFormatStyleOwner.PropertyChange()
		{
			base.Invalidate();
		}

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x0600083C RID: 2108 RVA: 0x000294DE File Offset: 0x000276DE
		Control IFormatStyleOwner.Owner
		{
			get
			{
				return this;
			}
		}

		// Token: 0x0600083D RID: 2109 RVA: 0x000294E4 File Offset: 0x000276E4
		private void c()
		{
			this.a = new Container();
			this.ResetBackColor();
			this.b = this.a;
			this.Size = new Size(100, 100);
			this.a = new UIColorEntryCollection(this);
			this.n();
			this.a = new JNSCY();
			this.a.a(this.VisualStyle, this.k());
		}

		// Token: 0x0600083E RID: 2110 RVA: 0x00029554 File Offset: 0x00027754
		protected override void Dispose(bool disposing)
		{
			this.h();
			if (disposing && this.a != null)
			{
				this.a.Dispose();
			}
			VisualStyleManager.Office2007DefaultChanged -= this.a;
			if (this.a != null)
			{
				this.a.ColorSchemeChanged -= this.a;
				this.a = null;
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600083F RID: 2111 RVA: 0x000295BB File Offset: 0x000277BB
		internal void d()
		{
			this.b = true;
			base.Invalidate();
		}

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x06000840 RID: 2112 RVA: 0x000295CA File Offset: 0x000277CA
		// (set) Token: 0x06000841 RID: 2113 RVA: 0x000295D2 File Offset: 0x000277D2
		[Description("Represents the size of the items in pixels")]
		[Localizable(true)]
		public Size ColorItemSize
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
					this.d();
				}
			}
		}

		// Token: 0x06000842 RID: 2114 RVA: 0x000295EF File Offset: 0x000277EF
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeColorItemSize()
		{
			return this.a.Width != 12 || this.a.Height != 12;
		}

		// Token: 0x06000843 RID: 2115 RVA: 0x00029612 File Offset: 0x00027812
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetColorItemSize()
		{
			this.ColorItemSize = new Size(12, 12);
		}

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x06000844 RID: 2116 RVA: 0x00029623 File Offset: 0x00027823
		// (set) Token: 0x06000845 RID: 2117 RVA: 0x0002962B File Offset: 0x0002782B
		[Localizable(true)]
		[DefaultValue("Automatic")]
		[Description("Represents the Text displayed in the Automatic button.")]
		public string AutomaticButtonText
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
					this.d();
				}
			}
		}

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x06000846 RID: 2118 RVA: 0x00029648 File Offset: 0x00027848
		// (set) Token: 0x06000847 RID: 2119 RVA: 0x00029650 File Offset: 0x00027850
		[DefaultValue(true)]
		[Localizable(true)]
		[Description("Indicates whether the morecolors button is shown.")]
		public bool ShowMoreColorsButton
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
					this.d();
				}
			}
		}

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x06000848 RID: 2120 RVA: 0x00029668 File Offset: 0x00027868
		// (set) Token: 0x06000849 RID: 2121 RVA: 0x00029670 File Offset: 0x00027870
		[DefaultValue(true)]
		[Localizable(true)]
		[Description("Indicates whether the automatic button is shown.")]
		public bool ShowAutomaticButton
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
					if (!value)
					{
						this.g = false;
					}
					this.d();
				}
			}
		}

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x0600084A RID: 2122 RVA: 0x00029692 File Offset: 0x00027892
		// (set) Token: 0x0600084B RID: 2123 RVA: 0x0002969A File Offset: 0x0002789A
		[Description("Represents the Text displayed in the MoreColors button.")]
		[DefaultValue("More Colors...")]
		[Localizable(true)]
		public string MoreColorsButtonText
		{
			get
			{
				return this.b;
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

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x0600084C RID: 2124 RVA: 0x000296B7 File Offset: 0x000278B7
		[Browsable(false)]
		public UIColorEntryCollection ColorEntries
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x0600084D RID: 2125 RVA: 0x000296BF File Offset: 0x000278BF
		// (set) Token: 0x0600084E RID: 2126 RVA: 0x000296C7 File Offset: 0x000278C7
		[Localizable(true)]
		[DefaultValue(8)]
		[Description("Represents the number of columns displayed in the UIColorPicker control.")]
		public int Columns
		{
			get
			{
				return this.a;
			}
			set
			{
				if (value <= 0)
				{
					throw new ArgumentException();
				}
				if (this.a != value)
				{
					this.a = value;
					this.d();
				}
			}
		}

		// Token: 0x0600084F RID: 2127 RVA: 0x000296EC File Offset: 0x000278EC
		private void e()
		{
			switch (this.a)
			{
			case Janus.Windows.UI.BorderStyle.Flat:
			case Janus.Windows.UI.BorderStyle.RaisedLight3D:
			case Janus.Windows.UI.BorderStyle.SunkenLight3D:
				this.b = 1;
				return;
			case Janus.Windows.UI.BorderStyle.Raised:
			case Janus.Windows.UI.BorderStyle.Sunken:
				this.b = 2;
				return;
			default:
				this.b = 0;
				return;
			}
		}

		// Token: 0x06000850 RID: 2128 RVA: 0x00029738 File Offset: 0x00027938
		internal void f()
		{
			JNSBW jnsbw = this.p();
			Graphics graphics = base.CreateGraphics();
			this.a(graphics, jnsbw);
			jnsbw.c();
			graphics.Dispose();
		}

		// Token: 0x06000851 RID: 2129 RVA: 0x00029768 File Offset: 0x00027968
		private void a(Graphics A_1, JNSBW A_2)
		{
			int num = 3 + this.b;
			int num2 = 3 + this.b;
			int num3 = (int)this.Font.GetHeight(A_1) + 11;
			for (int i = 0; i < this.a.Count; i++)
			{
				UIColorEntry uicolorEntry = this.a[i];
				if (uicolorEntry.a)
				{
					this.a.Remove(uicolorEntry);
					i--;
				}
			}
			if (this.d)
			{
				if (this.a == null)
				{
					this.a = new JNSD(this.a, this);
				}
				else
				{
					this.a.a = this.a;
				}
				this.a.c = new Rectangle(num2, num, base.ClientRectangle.Width - num2 * 2, num3);
				num += num3 + 3;
			}
			else if (this.a != null)
			{
				this.a = null;
			}
			int num4 = this.a.Width + 6;
			int num5 = this.a.Height + 6;
			int num6 = 1;
			int num7 = 0;
			int num8 = 1;
			foreach (object obj in this.a)
			{
				UIColorEntry uicolorEntry2 = (UIColorEntry)obj;
				if (num6 > this.Columns)
				{
					num += num5;
					num7 = num2;
					num2 = 3 + this.b;
					num6 = 1;
					num8++;
				}
				uicolorEntry2.a = new Rectangle(num2, num, num4, num5);
				num2 += num4;
				num6++;
			}
			int num9 = num8 * this.a;
			if (this.a.Count > 0 && this.a.Count < num9)
			{
				num9 -= this.a.Count;
				for (int j = 0; j < num9; j++)
				{
					UIColorEntry uicolorEntry3 = new UIColorEntry(Color.White);
					this.a.Add(uicolorEntry3);
					uicolorEntry3.a = new Rectangle(num2, num, num4, num5);
					num2 += num4;
				}
			}
			if (num7 == 0)
			{
				num7 = num4 + (this.b + 3) * 2;
			}
			else
			{
				num7 += this.b + 3;
			}
			num += num5 + 3;
			if (this.c)
			{
				if (this.b == null)
				{
					this.b = new JNSD(this.b, this);
				}
				else
				{
					this.b.a = this.b;
				}
				this.b.c = new Rectangle(this.b + 3, num, num7 - (this.b + 3) * 2, num3);
				num += num3 + 3;
			}
			else if (this.b != null)
			{
				this.b = null;
			}
			if (this.a != null)
			{
				this.a.c.Width = num7 - (this.b + 3) * 2;
				int num10 = (int)A_2.a(A_1, this.a, this.Font, 0).Width + 6;
				num10 += num4 + 6;
				if (num10 >= this.a.c.Width)
				{
					this.a.a = Rectangle.Empty;
				}
				else
				{
					int y = this.a.c.Top + (this.a.c.Height - this.a.Height) / 2;
					this.a.a = new Rectangle(this.a.c.Left + 7, y, this.a.Width, this.a.Height);
				}
			}
			base.Bounds = new Rectangle(base.Location, new Size(num7, num));
			this.b = false;
		}

		// Token: 0x06000852 RID: 2130 RVA: 0x00029B18 File Offset: 0x00027D18
		protected override void OnResize(EventArgs e)
		{
			base.OnResize(e);
			this.d();
		}

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x06000853 RID: 2131 RVA: 0x00029B27 File Offset: 0x00027D27
		[Description("Represents the object that holds the format styles used to draw the items in its different states.")]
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

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x06000854 RID: 2132 RVA: 0x00029B43 File Offset: 0x00027D43
		// (set) Token: 0x06000855 RID: 2133 RVA: 0x00029B4B File Offset: 0x00027D4B
		[Localizable(true)]
		[Description("Represents the Color that will be used as the automatic color")]
		public Color AutomaticColor
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
				if (value != this.SelectedColor && this.g)
				{
					this.a = null;
					this.b = value;
					this.OnSelectedColorChanged(EventArgs.Empty);
				}
				base.Invalidate();
			}
		}

		// Token: 0x06000856 RID: 2134 RVA: 0x00029B89 File Offset: 0x00027D89
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetAutomaticColor()
		{
			this.AutomaticColor = Color.Black;
		}

		// Token: 0x06000857 RID: 2135 RVA: 0x00029B96 File Offset: 0x00027D96
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeAutomaticColor()
		{
			return !this.a.Equals(Color.Black);
		}

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x06000858 RID: 2136 RVA: 0x00029BB6 File Offset: 0x00027DB6
		// (set) Token: 0x06000859 RID: 2137 RVA: 0x00029BC0 File Offset: 0x00027DC0
		[Description("Represents the selected color")]
		public Color SelectedColor
		{
			get
			{
				return this.b;
			}
			set
			{
				if (!JNSBD.a(this.b, value))
				{
					this.b = value;
					if (value == this.a)
					{
						this.g = true;
					}
					else
					{
						this.g = false;
						this.a(this.a[this.b]);
					}
					this.OnSelectedColorChanged(EventArgs.Empty);
				}
			}
		}

		// Token: 0x0600085A RID: 2138 RVA: 0x00029C22 File Offset: 0x00027E22
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeSelectedColor()
		{
			return !JNSBD.a(this.b, this.a);
		}

		// Token: 0x0600085B RID: 2139 RVA: 0x00029C38 File Offset: 0x00027E38
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetSelectedColor()
		{
			this.SelectedColor = this.a;
		}

		// Token: 0x0600085C RID: 2140 RVA: 0x00029C46 File Offset: 0x00027E46
		private UIColorEntry g()
		{
			return this.a;
		}

		// Token: 0x0600085D RID: 2141 RVA: 0x00029C4E File Offset: 0x00027E4E
		private void a(UIColorEntry A_1)
		{
			if (this.a != A_1)
			{
				if (this.a != null)
				{
					this.a.b = false;
				}
				this.a = A_1;
				if (this.a != null)
				{
					this.a.b = true;
				}
				base.Invalidate();
			}
		}

		// Token: 0x0600085E RID: 2142 RVA: 0x00029C8E File Offset: 0x00027E8E
		internal void h()
		{
			if (this.a != null)
			{
				this.a.q();
				this.a = null;
			}
			if (this.a != null)
			{
				this.a.Dispose();
				this.a = null;
			}
		}

		// Token: 0x0600085F RID: 2143 RVA: 0x00029CC4 File Offset: 0x00027EC4
		internal void b(UIColorEntry A_1)
		{
			if (A_1 == null || A_1.ColorName.Length == 0)
			{
				this.h();
				return;
			}
			if (this.ShowToolTips)
			{
				if (JNSG.c())
				{
					if (this.a == null)
					{
						this.a = new JNSCC(this.Font, this.k(), this.UseCompatibleTextRendering);
						this.a.a(A_1.ColorName, this);
						return;
					}
					this.a.a(A_1.ColorName);
					return;
				}
				else
				{
					if (this.a == null)
					{
						this.a = new ToolTip();
					}
					this.a.SetToolTip(this, A_1.ColorName);
				}
			}
		}

		// Token: 0x06000860 RID: 2144 RVA: 0x00029D68 File Offset: 0x00027F68
		private void a(UIColorEntry A_1, MouseButtons A_2)
		{
			if (this.b != A_1)
			{
				if (this.b != null)
				{
					this.b.c = false;
					this.b.b = false;
				}
				this.b = A_1;
				if (this.b != null)
				{
					this.b.c = true;
					if (A_2 == MouseButtons.Left)
					{
						this.b.b = true;
					}
				}
				this.b(this.b);
				base.Invalidate();
			}
		}

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x06000861 RID: 2145 RVA: 0x00029DDF File Offset: 0x00027FDF
		// (set) Token: 0x06000862 RID: 2146 RVA: 0x00029DE7 File Offset: 0x00027FE7
		[Localizable(true)]
		[DefaultValue(true)]
		[Description("Indicates whether a ToolTip is shown when the mouse passes over a color.")]
		public bool ShowToolTips
		{
			get
			{
				return this.e;
			}
			set
			{
				this.e = value;
			}
		}

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x06000863 RID: 2147 RVA: 0x00029DF0 File Offset: 0x00027FF0
		// (set) Token: 0x06000864 RID: 2148 RVA: 0x00029E12 File Offset: 0x00028012
		[Description("The color of the border of the control when it´s border is Flat.")]
		public Color FlatBorderColor
		{
			get
			{
				if (this.c.IsEmpty)
				{
					return JNSBD.a(ColorName.ControlDark, this.k());
				}
				return this.c;
			}
			set
			{
				if (!this.c.Equals(value))
				{
					this.c = value;
					base.Invalidate();
				}
			}
		}

		// Token: 0x06000865 RID: 2149 RVA: 0x00029E3A File Offset: 0x0002803A
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetFlatBorderColor()
		{
			this.FlatBorderColor = Color.Empty;
		}

		// Token: 0x06000866 RID: 2150 RVA: 0x00029E47 File Offset: 0x00028047
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeFlatBorderColor()
		{
			return !this.c.IsEmpty;
		}

		// Token: 0x17000177 RID: 375
		// (get) Token: 0x06000867 RID: 2151 RVA: 0x00029E57 File Offset: 0x00028057
		// (set) Token: 0x06000868 RID: 2152 RVA: 0x00029E5F File Offset: 0x0002805F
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

		// Token: 0x06000869 RID: 2153 RVA: 0x00029E68 File Offset: 0x00028068
		internal Color i()
		{
			if (this.ForeColor == SystemColors.ControlText && this.k() != null)
			{
				return this.k().ControlTextColor;
			}
			return base.ForeColor;
		}

		// Token: 0x0600086A RID: 2154 RVA: 0x00029E98 File Offset: 0x00028098
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeBackColor()
		{
			Color color = JNSBD.a(ColorName.Control, this.k());
			if (this.VisualStyle == Janus.Windows.UI.VisualStyle.Standard)
			{
				return !this.BackColor.Equals(color);
			}
			return !this.BackColor.Equals(JNSBD.a(color, JNSBD.a(ColorName.Window, this.k()), 0.15f));
		}

		// Token: 0x0600086B RID: 2155 RVA: 0x00029F0C File Offset: 0x0002810C
		public new void ResetBackColor()
		{
			Color color = JNSBD.a(ColorName.Control, this.k());
			if (this.VisualStyle == Janus.Windows.UI.VisualStyle.Standard)
			{
				this.BackColor = color;
				return;
			}
			this.BackColor = JNSBD.a(color, JNSBD.a(ColorName.Window, this.k()), 0.15f);
		}

		// Token: 0x0600086C RID: 2156 RVA: 0x00029F54 File Offset: 0x00028154
		internal bool j()
		{
			return this.VisualStyle == Janus.Windows.UI.VisualStyle.Office2003 || this.VisualStyle == Janus.Windows.UI.VisualStyle.VS2005 || this.VisualStyle == Janus.Windows.UI.VisualStyle.Office2007;
		}

		// Token: 0x17000178 RID: 376
		// (get) Token: 0x0600086D RID: 2157 RVA: 0x00029F74 File Offset: 0x00028174
		// (set) Token: 0x0600086E RID: 2158 RVA: 0x00029FC0 File Offset: 0x000281C0
		[Description("Specifies after which appearance style the control will be formatted")]
		public Janus.Windows.UI.VisualStyle VisualStyle
		{
			get
			{
				if (this.k() == null)
				{
					return this.a;
				}
				if (this.k().VisualStyle == Janus.Windows.Common.VisualStyle.Standard)
				{
					return Janus.Windows.UI.VisualStyle.Standard;
				}
				if (this.k().VisualStyle == Janus.Windows.Common.VisualStyle.VS2005)
				{
					return Janus.Windows.UI.VisualStyle.VS2005;
				}
				if (this.k().VisualStyle == Janus.Windows.Common.VisualStyle.Office2007)
				{
					return Janus.Windows.UI.VisualStyle.Office2007;
				}
				return Janus.Windows.UI.VisualStyle.Office2003;
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
					this.l();
				}
			}
		}

		// Token: 0x0600086F RID: 2159 RVA: 0x00029FD8 File Offset: 0x000281D8
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeVisualStyle()
		{
			return this.a != Janus.Windows.UI.VisualStyle.Office2003;
		}

		// Token: 0x06000870 RID: 2160 RVA: 0x00029FE6 File Offset: 0x000281E6
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetVisualStyle()
		{
			this.VisualStyle = Janus.Windows.UI.VisualStyle.Office2003;
		}

		// Token: 0x17000179 RID: 377
		// (get) Token: 0x06000871 RID: 2161 RVA: 0x00029FEF File Offset: 0x000281EF
		// (set) Token: 0x06000872 RID: 2162 RVA: 0x0002A010 File Offset: 0x00028210
		[DefaultValue(Janus.Windows.UI.Office2007ColorScheme.Default)]
		[Localizable(false)]
		[Description("Specifies the color scheme used when VisualStyle of the control is Office2007.")]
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
					this.d();
				}
			}
		}

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x06000873 RID: 2163 RVA: 0x0002A045 File Offset: 0x00028245
		// (set) Token: 0x06000874 RID: 2164 RVA: 0x0002A061 File Offset: 0x00028261
		[Description("Represents the base color used to paint the control when the Office2007ColorScheme property is set to Custom.")]
		public Color Office2007CustomColor
		{
			get
			{
				if (this.k() != null)
				{
					return this.k().Office2007CustomColor;
				}
				return this.d;
			}
			set
			{
				if (this.d != value)
				{
					this.d = value;
					base.Invalidate();
				}
			}
		}

		// Token: 0x06000875 RID: 2165 RVA: 0x0002A07E File Offset: 0x0002827E
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeOffice2007CustomColor()
		{
			return !this.d.IsEmpty;
		}

		// Token: 0x06000876 RID: 2166 RVA: 0x0002A08E File Offset: 0x0002828E
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetOffice2007CustomColor()
		{
			this.Office2007CustomColor = Color.Empty;
		}

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x06000877 RID: 2167 RVA: 0x0002A09B File Offset: 0x0002829B
		// (set) Token: 0x06000878 RID: 2168 RVA: 0x0002A0A4 File Offset: 0x000282A4
		[DefaultValue(null)]
		[Description("Represents the VisualStyleManager that defines the appearance of the control.")]
		[Category("Appearance")]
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
					this.l();
				}
			}
		}

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x06000879 RID: 2169 RVA: 0x0002A105 File Offset: 0x00028305
		// (set) Token: 0x0600087A RID: 2170 RVA: 0x0002A10D File Offset: 0x0002830D
		[Category("Appearance")]
		[TypeConverter(typeof(ColorSchemeConverter))]
		[DefaultValue(null)]
		[Description("Indicates the name of the ColorScheme in the VisualStyleManager that defines the appearance of the control.")]
		[Editor(typeof(ColorSchemeEditor), typeof(UITypeEditor))]
		public string ColorScheme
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
					this.l();
				}
			}
		}

		// Token: 0x0600087B RID: 2171 RVA: 0x0002A12A File Offset: 0x0002832A
		internal JanusColorScheme k()
		{
			return this.a;
		}

		// Token: 0x0600087C RID: 2172 RVA: 0x0002A132 File Offset: 0x00028332
		internal void a(JanusColorScheme A_1)
		{
			this.a = A_1;
		}

		// Token: 0x0600087D RID: 2173 RVA: 0x0002A13B File Offset: 0x0002833B
		private void l()
		{
			this.a(this.m());
			if (this.ShouldSerializeBackColor())
			{
				this.ResetBackColor();
			}
			this.a.a(this.VisualStyle, this.k());
			base.Invalidate();
		}

		// Token: 0x0600087E RID: 2174 RVA: 0x0002A174 File Offset: 0x00028374
		internal JanusColorScheme m()
		{
			if (this.a != null)
			{
				return this.a.ColorSchemes[this.c];
			}
			return null;
		}

		// Token: 0x0600087F RID: 2175 RVA: 0x0002A196 File Offset: 0x00028396
		private void a(object A_1, ColorSchemeChangedEventArgs A_2)
		{
			if (A_2.ColorScheme == null || A_2.ColorScheme == this.m())
			{
				this.l();
			}
		}

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x06000880 RID: 2176 RVA: 0x0002A1B4 File Offset: 0x000283B4
		// (set) Token: 0x06000881 RID: 2177 RVA: 0x0002A1D4 File Offset: 0x000283D4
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
					this.d();
				}
			}
		}

		// Token: 0x06000882 RID: 2178 RVA: 0x0002A215 File Offset: 0x00028415
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetUseCompatibleTextRendering()
		{
			if (this.a != null)
			{
				this.a = null;
				this.d();
			}
		}

		// Token: 0x06000883 RID: 2179 RVA: 0x0002A236 File Offset: 0x00028436
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeUseCompatibleTextRendering()
		{
			return this.a != null;
		}

		// Token: 0x1700017E RID: 382
		// (get) Token: 0x06000884 RID: 2180 RVA: 0x0002A243 File Offset: 0x00028443
		// (set) Token: 0x06000885 RID: 2181 RVA: 0x0002A25F File Offset: 0x0002845F
		[Description("Specifies whether the control will be drawn using Windows XP Visual Styles.")]
		public bool UseThemes
		{
			get
			{
				if (this.k() != null)
				{
					return this.k().UseThemes;
				}
				return this.f;
			}
			set
			{
				if (this.f != value)
				{
					this.f = value;
					base.Invalidate();
				}
			}
		}

		// Token: 0x06000886 RID: 2182 RVA: 0x0002A277 File Offset: 0x00028477
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeUseThemes()
		{
			return !this.f;
		}

		// Token: 0x06000887 RID: 2183 RVA: 0x0002A282 File Offset: 0x00028482
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetUseThemes()
		{
			this.UseThemes = true;
		}

		// Token: 0x1700017F RID: 383
		// (get) Token: 0x06000888 RID: 2184 RVA: 0x0002A28B File Offset: 0x0002848B
		// (set) Token: 0x06000889 RID: 2185 RVA: 0x0002A293 File Offset: 0x00028493
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new Image BackgroundImage
		{
			get
			{
				return base.BackgroundImage;
			}
			set
			{
				base.BackgroundImage = value;
			}
		}

		// Token: 0x17000180 RID: 384
		// (get) Token: 0x0600088A RID: 2186 RVA: 0x0002A29C File Offset: 0x0002849C
		// (set) Token: 0x0600088B RID: 2187 RVA: 0x0002A2A4 File Offset: 0x000284A4
		[Description("The border style of the control.")]
		[DefaultValue(Janus.Windows.UI.BorderStyle.Flat)]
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
				if (this.a != value)
				{
					this.a = value;
					this.e();
					this.d();
				}
			}
		}

		// Token: 0x0600088C RID: 2188 RVA: 0x0002A2E0 File Offset: 0x000284E0
		public void LoadCustomPalette(ColorPalette customPalette)
		{
			if (customPalette == null)
			{
				throw new ArgumentNullException();
			}
			this.a.Clear();
			foreach (Color color in customPalette.Entries)
			{
				UIColorEntry colorEntry = new UIColorEntry(color);
				this.a.Add(colorEntry);
			}
		}

		// Token: 0x0600088D RID: 2189 RVA: 0x0002A338 File Offset: 0x00028538
		public UIColorEntry GetColorEntryAt(int x, int y)
		{
			foreach (object obj in this.a)
			{
				UIColorEntry uicolorEntry = (UIColorEntry)obj;
				if (uicolorEntry.a.Contains(x, y))
				{
					return uicolorEntry;
				}
			}
			return null;
		}

		// Token: 0x0600088E RID: 2190 RVA: 0x0002A3A0 File Offset: 0x000285A0
		public UIColorEntry GetColorEntryAt()
		{
			Point point = base.PointToClient(Cursor.Position);
			return this.GetColorEntryAt(point.X, point.Y);
		}

		// Token: 0x0600088F RID: 2191 RVA: 0x0002A3CD File Offset: 0x000285CD
		public UIColorEntry GetColorEntryAt(Point pt)
		{
			return this.GetColorEntryAt(pt.X, pt.Y);
		}

		// Token: 0x06000890 RID: 2192 RVA: 0x0002A3E4 File Offset: 0x000285E4
		private void n()
		{
			Color color = Color.Black;
			UIColorEntry colorEntry = new UIColorEntry(color);
			this.a.Add(colorEntry);
			color = Color.Brown;
			colorEntry = new UIColorEntry(color);
			this.a.Add(colorEntry);
			color = Color.FromArgb(51, 51, 0);
			colorEntry = new UIColorEntry(color, global::a.a("ᒸᓕᓒᓟᓎᒉᒰᓛᓎᓎᓗ"));
			this.a.Add(colorEntry);
			color = Color.DarkGreen;
			colorEntry = new UIColorEntry(color, global::a.a("ᒭᓊᓛᓔᒉᒰᓛᓎᓎᓗ"));
			this.a.Add(colorEntry);
			color = Color.FromArgb(0, 51, 102);
			colorEntry = new UIColorEntry(color, global::a.a("ᒭᓊᓛᓔᒉᒽᓎᓊᓕ"));
			this.a.Add(colorEntry);
			color = Color.DarkBlue;
			colorEntry = new UIColorEntry(color, global::a.a("ᒭᓊᓛᓔᒉᒫᓕᓞᓎ"));
			this.a.Add(colorEntry);
			color = Color.Indigo;
			colorEntry = new UIColorEntry(color);
			this.a.Add(colorEntry);
			color = Color.FromArgb(51, 51, 51);
			colorEntry = new UIColorEntry(color, global::a.a("ᒰᓛᓊᓢᒖᒡᒙᒎ"));
			this.a.Add(colorEntry);
			color = Color.DarkRed;
			colorEntry = new UIColorEntry(color, global::a.a("ᒭᓊᓛᓔᒉᒻᓎᓍ"));
			this.a.Add(colorEntry);
			color = Color.Orange;
			colorEntry = new UIColorEntry(color);
			this.a.Add(colorEntry);
			color = Color.FromArgb(128, 128, 0);
			colorEntry = new UIColorEntry(color, global::a.a("ᒭᓊᓛᓔᒉᓂᓎᓕᓕᓘᓠ"));
			this.a.Add(colorEntry);
			color = Color.Green;
			colorEntry = new UIColorEntry(color);
			this.a.Add(colorEntry);
			color = Color.Teal;
			colorEntry = new UIColorEntry(color);
			this.a.Add(colorEntry);
			color = Color.Blue;
			colorEntry = new UIColorEntry(color);
			this.a.Add(colorEntry);
			color = Color.FromArgb(102, 102, 153);
			colorEntry = new UIColorEntry(color, global::a.a("ᒫᓕᓞᓎᒖᒰᓛᓊᓢ"));
			this.a.Add(colorEntry);
			color = Color.FromArgb(128, 128, 128);
			colorEntry = new UIColorEntry(color, global::a.a("ᒰᓛᓊᓢᒖᒞᒙᒎ"));
			this.a.Add(colorEntry);
			color = Color.Red;
			colorEntry = new UIColorEntry(color);
			this.a.Add(colorEntry);
			color = Color.FromArgb(255, 153, 0);
			colorEntry = new UIColorEntry(color, global::a.a("ᒵᓒᓐᓑᓝᒉᒸᓛᓊᓗᓐᓎ"));
			this.a.Add(colorEntry);
			color = Color.FromArgb(153, 204, 0);
			colorEntry = new UIColorEntry(color, global::a.a("ᒵᓒᓖᓎ"));
			this.a.Add(colorEntry);
			color = Color.SeaGreen;
			colorEntry = new UIColorEntry(color, global::a.a("ᒼᓎᓊᒉᒰᓛᓎᓎᓗ"));
			this.a.Add(colorEntry);
			color = Color.Aqua;
			colorEntry = new UIColorEntry(color);
			this.a.Add(colorEntry);
			color = Color.LightBlue;
			colorEntry = new UIColorEntry(color, global::a.a("ᒵᓒᓐᓑᓝᒉᒫᓕᓞᓎ"));
			this.a.Add(colorEntry);
			color = Color.Violet;
			colorEntry = new UIColorEntry(color);
			this.a.Add(colorEntry);
			color = Color.FromArgb(153, 153, 153);
			colorEntry = new UIColorEntry(color, global::a.a("ᒰᓛᓊᓢᒖᒝᒙᒎ"));
			this.a.Add(colorEntry);
			color = Color.FromArgb(255, 0, 255);
			colorEntry = new UIColorEntry(color, global::a.a("ᒶᓊᓐᓎᓗᓝᓊ"));
			this.a.Add(colorEntry);
			color = Color.Gold;
			colorEntry = new UIColorEntry(color);
			this.a.Add(colorEntry);
			color = Color.Yellow;
			colorEntry = new UIColorEntry(color);
			this.a.Add(colorEntry);
			color = Color.FromArgb(0, 255, 0);
			colorEntry = new UIColorEntry(color, global::a.a("ᒫᓛᓒᓐᓑᓝᒉᒰᓛᓎᓎᓗ"));
			this.a.Add(colorEntry);
			color = Color.Turquoise;
			colorEntry = new UIColorEntry(color);
			this.a.Add(colorEntry);
			color = Color.SkyBlue;
			colorEntry = new UIColorEntry(color, global::a.a("ᒼᓔᓢᒉᒫᓕᓞᓎ"));
			this.a.Add(colorEntry);
			color = Color.Plum;
			colorEntry = new UIColorEntry(color);
			this.a.Add(colorEntry);
			color = Color.FromArgb(192, 192, 192);
			colorEntry = new UIColorEntry(color, global::a.a("ᒰᓛᓊᓢᒖᒛᒞᒎ"));
			this.a.Add(colorEntry);
			color = Color.FromArgb(255, 153, 204);
			colorEntry = new UIColorEntry(color, global::a.a("ᒻᓘᓜᓎ"));
			this.a.Add(colorEntry);
			color = Color.FromArgb(255, 204, 153);
			colorEntry = new UIColorEntry(color, global::a.a("ᒽᓊᓗ"));
			this.a.Add(colorEntry);
			color = Color.FromArgb(255, 255, 153);
			colorEntry = new UIColorEntry(color, global::a.a("ᒵᓒᓐᓑᓝᒉᓂᓎᓕᓕᓘᓠ"));
			this.a.Add(colorEntry);
			color = Color.FromArgb(204, 255, 204);
			colorEntry = new UIColorEntry(color, global::a.a("ᒵᓒᓐᓑᓝᒉᒰᓛᓎᓎᓗ"));
			this.a.Add(colorEntry);
			color = Color.FromArgb(204, 255, 255);
			colorEntry = new UIColorEntry(color, global::a.a("ᒵᓒᓐᓑᓝᒉᒽᓞᓛᓚᓞᓘᓒᓜᓎ"));
			this.a.Add(colorEntry);
			color = Color.FromArgb(153, 204, 255);
			colorEntry = new UIColorEntry(color, global::a.a("ᒹᓊᓕᓎᒉᒫᓕᓞᓎ"));
			this.a.Add(colorEntry);
			color = Color.FromArgb(204, 153, 255);
			colorEntry = new UIColorEntry(color, global::a.a("ᒵᓊᓟᓎᓗᓍᓎᓛ"));
			this.a.Add(colorEntry);
			color = Color.FromArgb(255, 255, 255);
			colorEntry = new UIColorEntry(color, global::a.a("ᓀᓑᓒᓝᓎ"));
			this.a.Add(colorEntry);
		}

		// Token: 0x06000891 RID: 2193 RVA: 0x0002A9D0 File Offset: 0x00028BD0
		protected override void OnMouseUp(MouseEventArgs e)
		{
			base.OnMouseUp(e);
			if (this.a != null)
			{
				if (this.a.c.Contains(e.X, e.Y))
				{
					this.g = true;
					this.OnAutomaticButtonClick(EventArgs.Empty);
					this.AutomaticColor = this.a;
				}
				this.a.d(false);
			}
			if (this.b != null)
			{
				if (this.b.c.Contains(e.X, e.Y))
				{
					this.OnMoreColorsButtonClick(EventArgs.Empty);
				}
				this.b.d(false);
			}
			UIColorEntry colorEntryAt = this.GetColorEntryAt(e.X, e.Y);
			if (colorEntryAt != null)
			{
				this.SelectedColor = colorEntryAt.Color;
			}
			this.a(colorEntryAt, e.Button);
		}

		// Token: 0x06000892 RID: 2194 RVA: 0x0002AAA0 File Offset: 0x00028CA0
		protected override void OnSystemColorsChanged(EventArgs e)
		{
			base.OnSystemColorsChanged(e);
			this.l();
		}

		// Token: 0x06000893 RID: 2195 RVA: 0x0002AAAF File Offset: 0x00028CAF
		protected override void OnParentChanged(EventArgs e)
		{
			base.OnParentChanged(e);
			this.h();
		}

		// Token: 0x06000894 RID: 2196 RVA: 0x0002AAC0 File Offset: 0x00028CC0
		protected override void OnMouseDown(MouseEventArgs e)
		{
			base.OnMouseDown(e);
			if (e.Button == MouseButtons.Left)
			{
				if (this.a != null)
				{
					if (this.a.c.Contains(e.X, e.Y))
					{
						this.a.d(true);
						this.a.c(true);
						return;
					}
					this.a.c(false);
					this.a.d(false);
				}
				if (this.b != null)
				{
					if (this.b.c.Contains(e.X, e.Y))
					{
						this.b.d(true);
						this.b.c(true);
						return;
					}
					this.b.d(false);
					this.b.c(false);
				}
			}
		}

		// Token: 0x06000895 RID: 2197 RVA: 0x0002AB94 File Offset: 0x00028D94
		protected override void OnMouseMove(MouseEventArgs e)
		{
			base.OnMouseMove(e);
			if (this.a != null)
			{
				if (this.a.c.Contains(e.X, e.Y))
				{
					if (e.Button == MouseButtons.Left)
					{
						this.a.d(true);
					}
					this.a.c(true);
					return;
				}
				this.a.c(false);
				this.a.d(false);
			}
			if (this.b != null)
			{
				if (this.b.c.Contains(e.X, e.Y))
				{
					if (e.Button == MouseButtons.Left)
					{
						this.b.d(true);
					}
					this.b.c(true);
					return;
				}
				this.b.d(false);
				this.b.c(false);
			}
			this.a(this.GetColorEntryAt(e.X, e.Y), e.Button);
		}

		// Token: 0x06000896 RID: 2198 RVA: 0x0002AC90 File Offset: 0x00028E90
		protected override void OnMouseLeave(EventArgs e)
		{
			base.OnMouseLeave(e);
			this.a(null, MouseButtons.None);
			if (this.a != null)
			{
				this.a.c(false);
				this.a.d(false);
			}
			if (this.b != null)
			{
				this.b.c(false);
				this.b.d(false);
			}
		}

		// Token: 0x06000897 RID: 2199 RVA: 0x0002ACEC File Offset: 0x00028EEC
		private UIStateStyles o()
		{
			return new UIStateStyles
			{
				HotFormatStyle = 
				{
					BackColor = this.a.c
				},
				SelectedFormatStyle = 
				{
					BackColor = this.a.e
				},
				PressedFormatStyle = 
				{
					BackColor = this.a.d
				}
			}.a(this.StateStyles);
		}

		// Token: 0x06000898 RID: 2200 RVA: 0x0002AD50 File Offset: 0x00028F50
		private JNSBW p()
		{
			JNSBW jnsbw = new JNSBW(!this.UseCompatibleTextRendering);
			jnsbw.a(StringAlignment.Center);
			jnsbw.b(StringAlignment.Center);
			jnsbw.a(StringTrimming.EllipsisCharacter);
			jnsbw.a(false);
			return jnsbw;
		}

		// Token: 0x06000899 RID: 2201 RVA: 0x0002AD8C File Offset: 0x00028F8C
		protected override void OnPaint(PaintEventArgs e)
		{
			JNSBW jnsbw = this.p();
			if (this.b)
			{
				this.a(e.Graphics, jnsbw);
			}
			if (this.VisualStyle == Janus.Windows.UI.VisualStyle.Office2007 || (this.UseThemes && JNSG.a(this.j())))
			{
				this.a = new JNSAX(global::a.a("ᒽᓘᓘᓕᒫᓊᓛ"), this.VisualStyle, this.Office2007ColorScheme, this.Office2007CustomColor);
			}
			UIStateStyles uistateStyles = this.o();
			foreach (object obj in this.a)
			{
				UIColorEntry uicolorEntry = (UIColorEntry)obj;
				Brush brush = new SolidBrush(uicolorEntry.Color);
				if (this.a == null)
				{
					goto IL_16B;
				}
				if (!this.j())
				{
					this.a.c(e.Graphics, uicolorEntry.a, true, uicolorEntry.c, uicolorEntry.b, uicolorEntry == this.a);
				}
				else
				{
					Brush brush2 = this.a.a(true, uicolorEntry.b || uicolorEntry == this.a, uicolorEntry.c);
					if (brush2 != null)
					{
						e.Graphics.FillRectangle(brush2, uicolorEntry.a);
						using (Pen pen = new Pen(this.a.b(uicolorEntry.c, uicolorEntry.b || uicolorEntry == this.a)))
						{
							e.Graphics.DrawRectangle(pen, uicolorEntry.a);
							goto IL_203;
						}
						goto IL_16B;
					}
				}
				IL_203:
				if (brush != null)
				{
					Rectangle rectangle = uicolorEntry.a;
					rectangle.Inflate(-3, -3);
					e.Graphics.FillRectangle(brush, rectangle);
					Pen pen2 = new Pen(Color.Gray);
					JNSBD.a(e.Graphics, pen2, rectangle);
					pen2.Dispose();
					continue;
				}
				continue;
				IL_16B:
				bool flag = uicolorEntry.b || uicolorEntry == this.a;
				UIFormatStyle uiformatStyle = new UIFormatStyle(uistateStyles.FormatStyle);
				if (uicolorEntry.c && flag)
				{
					uiformatStyle = uiformatStyle.a(uistateStyles.PressedFormatStyle);
				}
				else if (uicolorEntry.c)
				{
					uiformatStyle = uiformatStyle.a(uistateStyles.HotFormatStyle);
				}
				else if (flag)
				{
					uiformatStyle = uiformatStyle.a(uistateStyles.SelectedFormatStyle);
				}
				JNSBD.a(e.Graphics, uiformatStyle, e.ClipRectangle, uicolorEntry.a);
				this.a(e.Graphics, uicolorEntry.a, uiformatStyle, uicolorEntry.c, flag);
				goto IL_203;
			}
			if (this.a != null)
			{
				this.a(e.Graphics, this.a, jnsbw, e.ClipRectangle, uistateStyles);
			}
			if (this.b != null)
			{
				this.b(e.Graphics, this.b, jnsbw, e.ClipRectangle, uistateStyles);
			}
			if (this.BorderStyle == Janus.Windows.UI.BorderStyle.Flat)
			{
				Color flatBorderColor = this.FlatBorderColor;
				if (this.a != null)
				{
					flatBorderColor = this.a.b;
				}
				using (Pen pen3 = new Pen(flatBorderColor))
				{
					JNSBD.a(e.Graphics, pen3, base.ClientRectangle);
					goto IL_325;
				}
			}
			JNSBD.a(e.Graphics, this.BackColor, base.ClientRectangle, this.BorderStyle);
			IL_325:
			if (this.a != null)
			{
				this.a.a();
				this.a = null;
			}
			uistateStyles.a();
			jnsbw.c();
		}

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x0600089A RID: 2202 RVA: 0x0002B130 File Offset: 0x00029330
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("Represents the format style used to draw the Automatic button")]
		public UIFormatStyle AutomaticButtonFormatStyle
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

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x0600089B RID: 2203 RVA: 0x0002B14C File Offset: 0x0002934C
		[Description("Represents the format style used to draw the MoreColors button")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public UIFormatStyle MoreColorsButtonFormatStyle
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

		// Token: 0x0600089C RID: 2204 RVA: 0x0002B168 File Offset: 0x00029368
		private void a(Graphics A_1, Rectangle A_2, UIFormatStyle A_3, bool A_4, bool A_5)
		{
			if (this.VisualStyle != Janus.Windows.UI.VisualStyle.Standard || (!A_4 && !A_5))
			{
				Brush brush = A_3.a(A_2);
				if (brush != null)
				{
					Pen pen = new Pen(A_3.a(A_4, A_5, this.k()));
					JNSBD.a(A_1, pen, A_2);
					pen.Dispose();
				}
				return;
			}
			Color backColor = A_3.BackColor;
			if (backColor.IsEmpty)
			{
				backColor = this.BackColor;
			}
			if (A_5 && !A_4)
			{
				Brush brush2 = JNSBD.a(backColor);
				if (brush2 != null)
				{
					A_1.FillRectangle(brush2, A_2);
					brush2.Dispose();
				}
			}
			if (A_5)
			{
				JNSBD.a(A_1, backColor, A_2, Janus.Windows.UI.BorderStyle.SunkenLight3D);
				return;
			}
			JNSBD.a(A_1, backColor, A_2, Janus.Windows.UI.BorderStyle.RaisedLight3D);
		}

		// Token: 0x0600089D RID: 2205 RVA: 0x0002B20C File Offset: 0x0002940C
		private void a(Graphics A_1, JNSD A_2, JNSBW A_3, Rectangle A_4, UIStateStyles A_5)
		{
			UIFormatStyle uiformatStyle = new UIFormatStyle(A_5.FormatStyle);
			uiformatStyle = uiformatStyle.a(this.AutomaticButtonFormatStyle);
			bool flag = false;
			if (A_2.d() || this.g)
			{
				flag = true;
				if (A_2.c())
				{
					uiformatStyle = uiformatStyle.a(A_5.PressedFormatStyle);
				}
				else
				{
					uiformatStyle = uiformatStyle.a(A_5.SelectedFormatStyle);
				}
			}
			else if (A_2.c())
			{
				uiformatStyle = uiformatStyle.a(A_5.HotFormatStyle);
			}
			if (this.a != null)
			{
				if (!this.j())
				{
					this.a.c(A_1, A_2.c, true, A_2.c(), flag, this.g);
					goto IL_14E;
				}
				if ((A_2.c() || flag) && this.VisualStyle == Janus.Windows.UI.VisualStyle.Office2007)
				{
					this.a.a(A_1, A_2.c, A_2.c(), flag, true, true);
					goto IL_14E;
				}
				Brush brush = this.a.a(true, flag, A_2.c());
				if (brush == null)
				{
					goto IL_14E;
				}
				A_1.FillRectangle(brush, A_2.c);
				using (Pen pen = new Pen(this.a.b(A_2.c(), flag)))
				{
					A_1.DrawRectangle(pen, A_2.c);
					goto IL_14E;
				}
			}
			JNSBD.a(A_1, uiformatStyle, A_4, A_2.c);
			this.a(A_1, A_2.c, uiformatStyle, A_2.c(), flag);
			IL_14E:
			if (uiformatStyle.ForeColor == Color.Empty)
			{
				uiformatStyle.ForeColor = this.i();
			}
			Brush brush2 = new SolidBrush(this.a);
			if (brush2 != null && !A_2.a.IsEmpty)
			{
				A_1.FillRectangle(brush2, A_2.a);
				Pen pen2 = new Pen(Color.Gray);
				JNSBD.a(A_1, pen2, A_2.a);
				pen2.Dispose();
				brush2.Dispose();
			}
			A_3.a(A_1, A_2.a, A_2.c, uiformatStyle.a(this.Font), uiformatStyle.ForeColor);
			uiformatStyle.b();
		}

		// Token: 0x0600089E RID: 2206 RVA: 0x0002B41C File Offset: 0x0002961C
		private void b(Graphics A_1, JNSD A_2, JNSBW A_3, Rectangle A_4, UIStateStyles A_5)
		{
			UIFormatStyle uiformatStyle = new UIFormatStyle(A_5.FormatStyle);
			uiformatStyle = uiformatStyle.a(this.MoreColorsButtonFormatStyle);
			if (this.b.d())
			{
				if (this.b.c())
				{
					uiformatStyle = uiformatStyle.a(A_5.PressedFormatStyle);
				}
				else
				{
					uiformatStyle = uiformatStyle.a(A_5.SelectedFormatStyle);
				}
			}
			else if (this.b.c())
			{
				uiformatStyle = uiformatStyle.a(A_5.HotFormatStyle);
			}
			uiformatStyle.a(this.b.c);
			if (this.a != null)
			{
				if (!this.j())
				{
					this.a.c(A_1, A_2.c, true, A_2.c(), A_2.d(), false);
				}
				else if ((A_2.c() || A_2.d()) && this.VisualStyle == Janus.Windows.UI.VisualStyle.Office2007)
				{
					this.a.a(A_1, A_2.c, A_2.c(), A_2.d(), true, true);
				}
				else
				{
					Brush brush = this.a.a(true, A_2.d(), A_2.c());
					if (brush != null)
					{
						A_1.FillRectangle(brush, A_2.c);
						Pen pen = this.a.a();
						A_1.DrawRectangle(pen, A_2.c);
					}
				}
			}
			else
			{
				JNSBD.a(A_1, uiformatStyle, A_4, this.b.c);
				this.a(A_1, this.b.c, uiformatStyle, this.b.c(), this.b.d());
			}
			if (uiformatStyle.ForeColor == Color.Empty)
			{
				uiformatStyle.ForeColor = this.i();
			}
			A_3.a(A_1, this.b.a, this.b.c, uiformatStyle.a(this.Font), uiformatStyle.ForeColor);
			uiformatStyle.b();
		}

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x0600089F RID: 2207 RVA: 0x0002B5F4 File Offset: 0x000297F4
		// (set) Token: 0x060008A0 RID: 2208 RVA: 0x0002B5FC File Offset: 0x000297FC
		public new Size Size
		{
			get
			{
				return base.Size;
			}
			set
			{
				base.Size = value;
			}
		}

		// Token: 0x14000044 RID: 68
		// (add) Token: 0x060008A1 RID: 2209 RVA: 0x0002B605 File Offset: 0x00029805
		// (remove) Token: 0x060008A2 RID: 2210 RVA: 0x0002B618 File Offset: 0x00029818
		[Description("Event fired when the Automatic button is clicked")]
		public event EventHandler AutomaticButtonClick
		{
			add
			{
				base.Events.AddHandler(UIColorPicker.b, value);
			}
			remove
			{
				base.Events.RemoveHandler(UIColorPicker.b, value);
			}
		}

		// Token: 0x060008A3 RID: 2211 RVA: 0x0002B62C File Offset: 0x0002982C
		protected virtual void OnAutomaticButtonClick(EventArgs e)
		{
			EventHandler eventHandler = base.Events[UIColorPicker.b] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x14000045 RID: 69
		// (add) Token: 0x060008A4 RID: 2212 RVA: 0x0002B65A File Offset: 0x0002985A
		// (remove) Token: 0x060008A5 RID: 2213 RVA: 0x0002B66D File Offset: 0x0002986D
		[Description("Event fired when the MoreColors button is clicked.")]
		public event EventHandler MoreColorsButtonClick
		{
			add
			{
				base.Events.AddHandler(UIColorPicker.c, value);
			}
			remove
			{
				base.Events.RemoveHandler(UIColorPicker.c, value);
			}
		}

		// Token: 0x060008A6 RID: 2214 RVA: 0x0002B680 File Offset: 0x00029880
		protected virtual void OnMoreColorsButtonClick(EventArgs e)
		{
			EventHandler eventHandler = base.Events[UIColorPicker.c] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x14000046 RID: 70
		// (add) Token: 0x060008A7 RID: 2215 RVA: 0x0002B6AE File Offset: 0x000298AE
		// (remove) Token: 0x060008A8 RID: 2216 RVA: 0x0002B6C1 File Offset: 0x000298C1
		[Description("Event fired when the SelectedColor property has changed.")]
		public event EventHandler SelectedColorChanged
		{
			add
			{
				base.Events.AddHandler(UIColorPicker.d, value);
			}
			remove
			{
				base.Events.RemoveHandler(UIColorPicker.d, value);
			}
		}

		// Token: 0x060008A9 RID: 2217 RVA: 0x0002B6D4 File Offset: 0x000298D4
		protected virtual void OnSelectedColorChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[UIColorPicker.d] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x0400023A RID: 570
		private JNSCY a;

		// Token: 0x0400023B RID: 571
		private Container a;

		// Token: 0x0400023C RID: 572
		private JNSD a;

		// Token: 0x0400023D RID: 573
		private JNSD b;

		// Token: 0x0400023E RID: 574
		private UIBarsLicenseProvider.a a;

		// Token: 0x0400023F RID: 575
		private static readonly object a = new object();

		// Token: 0x04000240 RID: 576
		private static bool a;

		// Token: 0x04000241 RID: 577
		private bool b = true;

		// Token: 0x04000242 RID: 578
		private Size a = new Size(12, 12);

		// Token: 0x04000243 RID: 579
		private string a = global::a.a("ᒪᓞᓝᓘᓖᓊᓝᓒᓌ");

		// Token: 0x04000244 RID: 580
		private bool c = true;

		// Token: 0x04000245 RID: 581
		private bool d = true;

		// Token: 0x04000246 RID: 582
		private string b = global::a.a("ᒶᓘᓛᓎᒉᒬᓘᓕᓘᓛᓜᒗᒗᒗ");

		// Token: 0x04000247 RID: 583
		private UIColorEntryCollection a;

		// Token: 0x04000248 RID: 584
		private int a = 8;

		// Token: 0x04000249 RID: 585
		private int b = 1;

		// Token: 0x0400024A RID: 586
		private UIStateStyles a;

		// Token: 0x0400024B RID: 587
		private Color a = Color.Black;

		// Token: 0x0400024C RID: 588
		private Color b = Color.Empty;

		// Token: 0x0400024D RID: 589
		private UIColorEntry a;

		// Token: 0x0400024E RID: 590
		private JNSCC a;

		// Token: 0x0400024F RID: 591
		private ToolTip a;

		// Token: 0x04000250 RID: 592
		private UIColorEntry b;

		// Token: 0x04000251 RID: 593
		private bool e = true;

		// Token: 0x04000252 RID: 594
		private Color c = Color.Empty;

		// Token: 0x04000253 RID: 595
		private Janus.Windows.UI.VisualStyle a = Janus.Windows.UI.VisualStyle.Office2003;

		// Token: 0x04000254 RID: 596
		private Janus.Windows.UI.Office2007ColorScheme a;

		// Token: 0x04000255 RID: 597
		private Color d;

		// Token: 0x04000256 RID: 598
		private VisualStyleManager a;

		// Token: 0x04000257 RID: 599
		private string c;

		// Token: 0x04000258 RID: 600
		private JanusColorScheme a;

		// Token: 0x04000259 RID: 601
		private bool? a;

		// Token: 0x0400025A RID: 602
		private bool f = true;

		// Token: 0x0400025B RID: 603
		private Janus.Windows.UI.BorderStyle a = Janus.Windows.UI.BorderStyle.Flat;

		// Token: 0x0400025C RID: 604
		private JNSAX a;

		// Token: 0x0400025D RID: 605
		private bool g = true;

		// Token: 0x0400025E RID: 606
		private UIFormatStyle a;

		// Token: 0x0400025F RID: 607
		private UIFormatStyle b;

		// Token: 0x04000260 RID: 608
		private static readonly object b = new object();

		// Token: 0x04000261 RID: 609
		private static readonly object c = new object();

		// Token: 0x04000262 RID: 610
		private static readonly object d = new object();
	}
}
