using System;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Design;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Security.Permissions;
using System.Windows.Forms;
using Janus.Windows.CalendarCombo.Design;
using Janus.Windows.Common;

namespace Janus.Windows.CalendarCombo
{
	// Token: 0x02000006 RID: 6
	[DefaultBindingProperty("BindableValue")]
	[Designer(typeof(CalendarComboDesigner))]
	[DefaultEvent("ValueChanged")]
	[LicenseProvider(typeof(CalendarLicenseProvider))]
	public class CalendarCombo : ContainerControl, JNSI, JNSF, ISupportVisualStyles, ITextBoxOwner, IRibbonEditControl
	{
		// Token: 0x0600000E RID: 14 RVA: 0x0000248C File Offset: 0x0000068C
		public CalendarCombo()
		{
			this.b();
			this.f();
			base.SetStyle(ControlStyles.UserPaint, true);
			base.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
			base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
			base.SetStyle(ControlStyles.ResizeRedraw, true);
			base.SetStyle(ControlStyles.Selectable, true);
			base.SetStyle(ControlStyles.UserMouse, true);
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600000F RID: 15 RVA: 0x00002596 File Offset: 0x00000796
		// (set) Token: 0x06000010 RID: 16 RVA: 0x0000259E File Offset: 0x0000079E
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

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000011 RID: 17 RVA: 0x000025A7 File Offset: 0x000007A7
		// (set) Token: 0x06000012 RID: 18 RVA: 0x000025AF File Offset: 0x000007AF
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

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000013 RID: 19 RVA: 0x000025B8 File Offset: 0x000007B8
		TextBox ITextBoxOwner.TextBoxControl
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000014 RID: 20 RVA: 0x000025C0 File Offset: 0x000007C0
		// (set) Token: 0x06000015 RID: 21 RVA: 0x000025C8 File Offset: 0x000007C8
		bool ITextBoxOwner.UseDefaultMenu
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
					if (this.a != null)
					{
						if (!this.a && this.a.ContextMenu == this.a())
						{
							this.a.ContextMenu = null;
							return;
						}
						this.a.ContextMenu = this.a();
					}
				}
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000016 RID: 22 RVA: 0x00002626 File Offset: 0x00000826
		// (set) Token: 0x06000017 RID: 23 RVA: 0x0000262E File Offset: 0x0000082E
		bool IRibbonEditControl.ActAsRibbonEditControl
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
					if (this.a != null)
					{
						this.a.BackColor = this.d();
					}
				}
			}
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00002659 File Offset: 0x00000859
		internal ContextMenu a()
		{
			if (this.a == null)
			{
				this.a = new ContextMenu();
			}
			return this.a;
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00002674 File Offset: 0x00000874
		private void b()
		{
			this.a = new Calendar(this);
			this.a.EnabledChanged += this.b;
			this.a = new Timer();
			this.a.Enabled = false;
			this.a.Interval = 150;
			this.a.Tick += this.c;
			this.c = new JNSO(this, 1);
			this.b = new JNSO(this, -1);
			this.d = new JNSO(this, 0);
			this.a = new JNSO(this, 1);
			this.a = DateTime.Today;
			this.a = MaskedValidation.OnChange;
			this.t();
			this.a = new ControlStyle(this);
			this.a.a(this.a);
			this.BackColor = SystemColors.Window;
			base.Size = new Size(200, 20);
			this.a = Office2007ColorScheme.Default;
			VisualStyleManager.Office2007DefaultChanged += this.a;
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00002780 File Offset: 0x00000980
		private void a(object A_1, EventArgs A_2)
		{
			this.a = null;
			base.Invalidate();
		}

		// Token: 0x0600001B RID: 27 RVA: 0x0000278F File Offset: 0x0000098F
		internal CalendarLicenseProvider.b c()
		{
			return this.a.a();
		}

		// Token: 0x0600001C RID: 28 RVA: 0x0000279C File Offset: 0x0000099C
		public static string GetCalendarComboVersion()
		{
			string localPath = new Uri(typeof(CalendarCombo).Assembly.EscapedCodeBase).LocalPath;
			FileVersionInfo versionInfo = FileVersionInfo.GetVersionInfo(localPath);
			return versionInfo.FileVersion;
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600001D RID: 29 RVA: 0x000027D5 File Offset: 0x000009D5
		// (set) Token: 0x0600001E RID: 30 RVA: 0x000027DD File Offset: 0x000009DD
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

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600001F RID: 31 RVA: 0x000027DF File Offset: 0x000009DF
		// (set) Token: 0x06000020 RID: 32 RVA: 0x000027E7 File Offset: 0x000009E7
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

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000021 RID: 33 RVA: 0x000027E9 File Offset: 0x000009E9
		// (set) Token: 0x06000022 RID: 34 RVA: 0x000027F1 File Offset: 0x000009F1
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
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

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000023 RID: 35 RVA: 0x000027F3 File Offset: 0x000009F3
		// (set) Token: 0x06000024 RID: 36 RVA: 0x000027FB File Offset: 0x000009FB
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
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

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000025 RID: 37 RVA: 0x000027FD File Offset: 0x000009FD
		// (set) Token: 0x06000026 RID: 38 RVA: 0x00002805 File Offset: 0x00000A05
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

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000027 RID: 39 RVA: 0x0000280E File Offset: 0x00000A0E
		// (set) Token: 0x06000028 RID: 40 RVA: 0x00002816 File Offset: 0x00000A16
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

		// Token: 0x06000029 RID: 41 RVA: 0x00002820 File Offset: 0x00000A20
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeBackColor()
		{
			return !this.BackColor.Equals(SystemColors.Window);
		}

		// Token: 0x0600002A RID: 42 RVA: 0x0000284E File Offset: 0x00000A4E
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new void ResetBackColor()
		{
			this.BackColor = SystemColors.Window;
		}

		// Token: 0x0600002B RID: 43 RVA: 0x0000285C File Offset: 0x00000A5C
		private Color d()
		{
			Color result = this.BackColor;
			if (!this.ShouldSerializeBackColor())
			{
				if (this.b && this.VisualStyle == VisualStyle.Office2007)
				{
					if (!this.s() && !this.DroppedDown && !base.ContainsFocus)
					{
						result = this.P().BackgroundRibbonEditColor;
					}
				}
				else if (this.Q() != null)
				{
					result = this.Q().WindowColor;
				}
			}
			return result;
		}

		// Token: 0x0600002C RID: 44 RVA: 0x000028C4 File Offset: 0x00000AC4
		internal Color e()
		{
			if (this.ForeColor == SystemColors.WindowText && this.Q() != null)
			{
				return this.Q().WindowTextColor;
			}
			return base.ForeColor;
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600002D RID: 45 RVA: 0x000028F2 File Offset: 0x00000AF2
		// (set) Token: 0x0600002E RID: 46 RVA: 0x000028FA File Offset: 0x00000AFA
		public override ContextMenuStrip ContextMenuStrip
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
					if (this.TextBox != null)
					{
						this.TextBox.ContextMenuStrip = value;
						this.OnContextMenuStripChanged(EventArgs.Empty);
						return;
					}
					base.ContextMenuStrip = value;
				}
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x0600002F RID: 47 RVA: 0x00002934 File Offset: 0x00000B34
		// (set) Token: 0x06000030 RID: 48 RVA: 0x00002983 File Offset: 0x00000B83
		[Category("Appearance")]
		[Description("Specifies the background of the control when it is disabled")]
		public Color DisabledBackColor
		{
			get
			{
				if (!this.a.IsEmpty)
				{
					return this.a;
				}
				if (this.VisualStyle == VisualStyle.Office2007)
				{
					return this.P().DisabledBackgroundColor;
				}
				if (this.Q() != null)
				{
					return this.Q().DisabledColor;
				}
				return SystemColors.Control;
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
					if (!base.Enabled)
					{
						base.Invalidate();
					}
				}
			}
		}

		// Token: 0x06000031 RID: 49 RVA: 0x000029A8 File Offset: 0x00000BA8
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeDisabledBackColor()
		{
			return !this.a.IsEmpty;
		}

		// Token: 0x06000032 RID: 50 RVA: 0x000029B8 File Offset: 0x00000BB8
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetDisabledBackColor()
		{
			this.DisabledBackColor = Color.Empty;
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000033 RID: 51 RVA: 0x000029C8 File Offset: 0x00000BC8
		// (set) Token: 0x06000034 RID: 52 RVA: 0x00002A17 File Offset: 0x00000C17
		[Description("Specifies the foreground of the control when it is disabled")]
		[Category("Appearance")]
		public Color DisabledForeColor
		{
			get
			{
				if (!this.b.IsEmpty)
				{
					return this.b;
				}
				if (this.VisualStyle == VisualStyle.Office2007)
				{
					return this.P().DisabledForegroundColor;
				}
				if (this.Q() != null)
				{
					return this.Q().GrayTextColor;
				}
				return SystemColors.GrayText;
			}
			set
			{
				if (this.b != value)
				{
					this.b = value;
					if (!base.Enabled)
					{
						base.Invalidate();
					}
				}
			}
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00002A3C File Offset: 0x00000C3C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeDisabledForeColor()
		{
			return !this.b.IsEmpty;
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00002A4C File Offset: 0x00000C4C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetDisabledForeColor()
		{
			this.DisabledForeColor = Color.Empty;
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00002A5C File Offset: 0x00000C5C
		private void f()
		{
			if (CalendarCombo.c)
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
						LicenseManager.CurrentContext = new JNSA();
						LicenseManager.LockContext(CalendarCombo.a);
						this.a = (LicenseManager.Validate(typeof(CalendarCombo), this) as CalendarLicenseProvider.a);
						if (this.a != null)
						{
							CalendarCombo.c = true;
						}
					}
					finally
					{
						LicenseManager.UnlockContext(CalendarCombo.a);
						LicenseManager.CurrentContext = currentContext;
					}
					return;
				}
			}
			this.a = (CalendarLicenseProvider.a)LicenseManager.Validate(typeof(CalendarCombo), this);
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00002B24 File Offset: 0x00000D24
		protected override void Dispose(bool disposing)
		{
			this.a = null;
			if (this.a != null)
			{
				this.a.ColorSchemeChanged -= this.a;
				this.a = null;
			}
			this.a.EnabledChanged -= this.b;
			VisualStyleManager.Office2007DefaultChanged -= this.a;
			if (disposing)
			{
				if (this.a != null)
				{
					this.a.Dispose();
				}
				this.a.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00002BAE File Offset: 0x00000DAE
		private void b(object A_1, EventArgs A_2)
		{
			this.b(this.a.Enabled);
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00002BC4 File Offset: 0x00000DC4
		private void c(object A_1, EventArgs A_2)
		{
			if (this.e != null && this.e.a() && this.a != null)
			{
				if (this.e == this.b)
				{
					this.Value = this.a.a(this.a, this.a, this.MaxDate);
				}
				else
				{
					this.Value = this.a.b(this.a, this.a, this.MinDate);
				}
				this.a.Interval = 150;
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x0600003B RID: 59 RVA: 0x00002C54 File Offset: 0x00000E54
		// (set) Token: 0x0600003C RID: 60 RVA: 0x00002C5C File Offset: 0x00000E5C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public object NullValue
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
					this.g();
				}
			}
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00002C74 File Offset: 0x00000E74
		private void g()
		{
			if (this.IsNullDate)
			{
				this.BindableValue = this.b;
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600003E RID: 62 RVA: 0x00002C8A File Offset: 0x00000E8A
		// (set) Token: 0x0600003F RID: 63 RVA: 0x00002CA8 File Offset: 0x00000EA8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Bindable(BindableSupport.Yes)]
		[Browsable(false)]
		[Description("Represents a date, or System.DBNull.Value, associated with the control.")]
		public object BindableValue
		{
			get
			{
				if (this.d)
				{
					return this.b;
				}
				return this.Value;
			}
			set
			{
				this.c = value;
				if (value == null || value == DBNull.Value || JNSN.a(value, this.b, null, Application.CurrentCulture) == 0)
				{
					this.IsNullDate = true;
					return;
				}
				if (value is DateTime)
				{
					if ((DateTime)value != this.Value || this.IsNullDate)
					{
						this.d = false;
						this.a((DateTime)value);
						return;
					}
				}
				else
				{
					if (value is string)
					{
						try
						{
							if (((string)value).Length == 0)
							{
								this.IsNullDate = true;
							}
							else
							{
								DateTime value2 = DateTime.Parse((string)value);
								this.Value = value2;
							}
							return;
						}
						catch
						{
							throw new ArgumentException();
						}
					}
					try
					{
						string text = value.ToString();
						if (text.Length == 0)
						{
							this.IsNullDate = true;
						}
						else
						{
							DateTime value3 = DateTime.Parse(text);
							this.Value = value3;
						}
					}
					catch
					{
						throw new ArgumentException();
					}
				}
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000040 RID: 64 RVA: 0x00002DA0 File Offset: 0x00000FA0
		// (set) Token: 0x06000041 RID: 65 RVA: 0x00002DA8 File Offset: 0x00000FA8
		[DefaultValue(false)]
		[Category("Behavior")]
		[Description("Indicates whether the Value property is null.")]
		public bool IsNullDate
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
					this.h();
					base.Invalidate();
					this.e = false;
					this.OnBindableValueChanged(EventArgs.Empty);
					this.e = true;
					if (this.EditStyle == EditStyle.Masked)
					{
						this.OnTextChanged(EventArgs.Empty);
					}
				}
			}
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00002E00 File Offset: 0x00001000
		private void h()
		{
			if (this.a == EditStyle.Free && this.a != null && !this.a.IsDisposed)
			{
				if (this.d)
				{
					this.a.Text = global::a.a("");
					return;
				}
				this.a.Text = this.a.ToString(this.k(), Application.CurrentCulture);
			}
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00002E6C File Offset: 0x0000106C
		public void EndEdit()
		{
			if (this.a == EditStyle.Masked)
			{
				if (this.MaskedValidation != MaskedValidation.OnChange)
				{
					this.i();
					return;
				}
				if (this.a != null)
				{
					this.a = this.a.a(this.a);
					if (this.e)
					{
						this.a.a(false);
						this.a.a(this.a);
						this.a.a(true);
						return;
					}
				}
			}
			else
			{
				this.j();
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000044 RID: 68 RVA: 0x00002EE7 File Offset: 0x000010E7
		// (set) Token: 0x06000045 RID: 69 RVA: 0x00002F18 File Offset: 0x00001118
		[Category("Behavior")]
		[Bindable(BindableSupport.Yes)]
		[Description("The date-time value assigned to the control.")]
		public DateTime Value
		{
			get
			{
				this.EndEdit();
				if (this.IsNullDate && this.b is DateTime)
				{
					return (DateTime)this.b;
				}
				return this.a;
			}
			set
			{
				if (JNSN.a(value, this.b, null, Application.CurrentCulture) == 0)
				{
					this.IsNullDate = true;
					if (this.b is DateTime)
					{
						this.OnValueChanged(EventArgs.Empty);
					}
					return;
				}
				if (value < this.MinDate)
				{
					value = this.MinDate;
				}
				if (value > this.MaxDate)
				{
					value = this.MaxDate;
				}
				if (value != this.a || (this.f && this.a != null && this.a.Text != global::a.a("")))
				{
					if (this.d)
					{
						this.d = false;
					}
					this.f = false;
					this.a(value);
				}
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000046 RID: 70 RVA: 0x00002FE1 File Offset: 0x000011E1
		// (set) Token: 0x06000047 RID: 71 RVA: 0x00003004 File Offset: 0x00001204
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
					if (this.a != null)
					{
						this.a.m();
					}
					this.t();
					this.r();
				}
			}
		}

		// Token: 0x06000048 RID: 72 RVA: 0x0000305E File Offset: 0x0000125E
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetUseCompatibleTextRendering()
		{
			if (this.a != null)
			{
				this.a = null;
				if (this.a != null)
				{
					this.a.m();
				}
				this.t();
				this.r();
			}
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00003098 File Offset: 0x00001298
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeUseCompatibleTextRendering()
		{
			return this.a != null;
		}

		// Token: 0x0600004A RID: 74 RVA: 0x000030A8 File Offset: 0x000012A8
		private void a(DateTime A_1)
		{
			this.a = A_1;
			if (this.a == EditStyle.Masked)
			{
				JNST a_ = this.a;
				this.a(null);
				this.a(a_);
				this.r();
				this.OnTextChanged(EventArgs.Empty);
			}
			else
			{
				this.h();
			}
			base.Invalidate();
			this.OnValueChanged(EventArgs.Empty);
			this.OnBindableValueChanged(EventArgs.Empty);
		}

		// Token: 0x0600004B RID: 75 RVA: 0x00003110 File Offset: 0x00001310
		private void i()
		{
			string text = global::a.a("");
			JNST[] array = this.a;
			int i = 0;
			while (i < array.Length)
			{
				JNST jnst = array[i];
				if (jnst.a() != PortionType.Year)
				{
					goto IL_A6;
				}
				int num = 0;
				string text2 = jnst.a(this.a, this.d);
				if (text2.Length > 0)
				{
					num = int.Parse(text2);
					try
					{
						int year = CultureInfo.CurrentCulture.Calendar.ToFourDigitYear(num);
						text += CultureInfo.CurrentCulture.Calendar.ToDateTime(year, 1, 1, 1, 1, 1, 0).Year.ToString();
						goto IL_BF;
					}
					catch
					{
						goto IL_BF;
					}
					goto IL_A6;
				}
				text += num;
				IL_C6:
				i++;
				continue;
				IL_BF:
				jnst.b(false);
				goto IL_C6;
				IL_A6:
				text += jnst.a(this.a, this.d);
				goto IL_BF;
			}
			DateTime dateTime = this.a;
			bool flag = false;
			try
			{
				DateTime minValue = DateTime.MinValue;
				if (DateTime.TryParseExact(text, this.k(), Application.CurrentCulture.DateTimeFormat, DateTimeStyles.None, out minValue))
				{
					dateTime = DateTime.ParseExact(text, this.k(), Application.CurrentCulture.DateTimeFormat);
				}
				else if (DateTime.TryParse(text, out dateTime))
				{
					dateTime = DateTime.Parse(text, Application.CurrentCulture.DateTimeFormat);
				}
				else
				{
					flag = true;
				}
			}
			catch
			{
				flag = true;
			}
			if (flag)
			{
				if (!this.d && this.Nullable)
				{
					this.d = true;
					this.OnBindableValueChanged(EventArgs.Empty);
				}
			}
			else if (dateTime != this.a)
			{
				this.Value = dateTime;
				this.d = false;
			}
			else if (this.d)
			{
				this.d = false;
				this.OnBindableValueChanged(EventArgs.Empty);
			}
			base.Invalidate();
		}

		// Token: 0x0600004C RID: 76 RVA: 0x000032E8 File Offset: 0x000014E8
		private void j()
		{
			bool flag = false;
			DateTime dateTime = this.a;
			if (this.a != null && !this.a.IsDisposed && this.a == EditStyle.Free)
			{
				if (this.a.Text == global::a.a(""))
				{
					flag = true;
				}
				else
				{
					try
					{
						try
						{
							DateTime dateTime2;
							if (DateTime.TryParseExact(this.a.Text, this.k(), Application.CurrentCulture.DateTimeFormat, DateTimeStyles.None, out dateTime2))
							{
								dateTime = DateTime.ParseExact(this.a.Text, this.k(), Application.CurrentCulture.DateTimeFormat);
							}
							else if (DateTime.TryParse(this.a.Text, Application.CurrentCulture.DateTimeFormat, DateTimeStyles.None, out dateTime2))
							{
								dateTime = DateTime.Parse(this.a.Text, Application.CurrentCulture.DateTimeFormat);
							}
							else
							{
								flag = true;
								this.f = false;
							}
						}
						catch
						{
							dateTime = DateTime.Parse(this.a.Text, Application.CurrentCulture.DateTimeFormat);
						}
					}
					catch
					{
						flag = true;
						this.f = false;
					}
				}
			}
			if (flag != this.d || dateTime != this.a || (this.d && this.a.Text.Length > 0))
			{
				ParseEventArgs parseEventArgs = new ParseEventArgs(this.Text, dateTime, flag);
				this.OnParse(parseEventArgs);
				if (parseEventArgs.IsNullDate)
				{
					if (!this.d)
					{
						this.d = true;
						this.OnBindableValueChanged(EventArgs.Empty);
						return;
					}
				}
				else
				{
					if (parseEventArgs.Value != this.a)
					{
						this.Value = parseEventArgs.Value;
						this.d = false;
						return;
					}
					if (this.d)
					{
						this.d = false;
						this.OnBindableValueChanged(EventArgs.Empty);
					}
				}
			}
		}

		// Token: 0x0600004D RID: 77 RVA: 0x000034D0 File Offset: 0x000016D0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetValue()
		{
			this.Value = DateTime.Today;
		}

		// Token: 0x0600004E RID: 78 RVA: 0x000034DD File Offset: 0x000016DD
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeValue()
		{
			return !this.IsNullDate && !this.a.Equals(DateTime.Today);
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x0600004F RID: 79 RVA: 0x000034FC File Offset: 0x000016FC
		// (set) Token: 0x06000050 RID: 80 RVA: 0x00003504 File Offset: 0x00001704
		[Localizable(true)]
		[Category("Behavior")]
		[Description("The custom date-time format string.")]
		[DefaultValue("")]
		public string CustomFormat
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					if (string.Compare(value, global::a.a("ᓍ"), false) == 0)
					{
						value = DateTimeFormatInfo.CurrentInfo.ShortDatePattern;
					}
					if (string.Compare(value, global::a.a("ᓐ"), false) == 0)
					{
						value = DateTimeFormatInfo.CurrentInfo.LongDatePattern;
					}
					this.a = value;
					this.t();
				}
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000051 RID: 81 RVA: 0x0000356A File Offset: 0x0000176A
		// (set) Token: 0x06000052 RID: 82 RVA: 0x00003572 File Offset: 0x00001772
		[Description("The format of the date and time displayed in the control.")]
		[Localizable(true)]
		[Category("Behavior")]
		[DefaultValue(DateFormat.Short)]
		public DateFormat DateFormat
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(DateFormat), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.a != value)
				{
					this.a = value;
					this.r();
					this.t();
				}
			}
		}

		// Token: 0x06000053 RID: 83 RVA: 0x000035B0 File Offset: 0x000017B0
		private string k()
		{
			switch (this.a)
			{
			case DateFormat.Long:
				return DateTimeFormatInfo.CurrentInfo.LongDatePattern;
			case DateFormat.Short:
				return DateTimeFormatInfo.CurrentInfo.ShortDatePattern;
			case DateFormat.Time:
				return DateTimeFormatInfo.CurrentInfo.LongTimePattern;
			case DateFormat.DateTime:
				return DateTimeFormatInfo.CurrentInfo.ShortDatePattern + global::a.a("ᒉ") + DateTimeFormatInfo.CurrentInfo.LongTimePattern;
			case DateFormat.Custom:
				return this.a;
			default:
				return global::a.a("");
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000054 RID: 84 RVA: 0x00003636 File Offset: 0x00001836
		// (set) Token: 0x06000055 RID: 85 RVA: 0x0000363E File Offset: 0x0000183E
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override Image BackgroundImage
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

		// Token: 0x06000056 RID: 86 RVA: 0x00003647 File Offset: 0x00001847
		private int l()
		{
			if (this.H() == BorderStyle.None)
			{
				return 0;
			}
			return 2;
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00003654 File Offset: 0x00001854
		private void a(Graphics A_1)
		{
			this.I();
			Rectangle clientRectangle = base.ClientRectangle;
			clientRectangle.Inflate(-this.b, -this.b);
			int num = clientRectangle.Right;
			int num2 = 0;
			if (this.l)
			{
				num2 = SystemInformation.VerticalScrollBarWidth - 1;
				if (this.O())
				{
					num2 = 11;
				}
				else if (!this.a(ThemedArea.DropDownButton))
				{
					num2++;
				}
			}
			Rectangle rectangle;
			if (this.RightToLeft == RightToLeft.Yes)
			{
				rectangle = new Rectangle(clientRectangle.Left, clientRectangle.Top, num2, clientRectangle.Height);
				if (num2 > 0)
				{
					if (this.O() || (this.a(ThemedArea.DropDownButton) && this.a(ThemedArea.Border)))
					{
						if (this.b > 0)
						{
							rectangle.Inflate(0, 1);
							rectangle.X--;
						}
						rectangle.Width++;
					}
					else if (!this.a(ThemedArea.Border))
					{
						if (this.H() != BorderStyle.Sunken && this.H() != BorderStyle.Raised)
						{
							rectangle.X--;
							rectangle.Inflate(0, 1);
						}
						else
						{
							rectangle.Y++;
							rectangle.Height--;
						}
					}
				}
				num = rectangle.Right;
			}
			else
			{
				rectangle = new Rectangle(clientRectangle.Right - num2, clientRectangle.Top, num2, clientRectangle.Height);
				if (num2 > 0)
				{
					if (this.O() || (this.a(ThemedArea.DropDownButton) && this.a(ThemedArea.Border)))
					{
						if (this.b > 0)
						{
							rectangle.Inflate(0, 1);
						}
						else
						{
							rectangle.X--;
						}
						rectangle.Width++;
					}
					else if (!this.a(ThemedArea.Border) && this.H() != BorderStyle.Sunken && this.H() != BorderStyle.Raised)
					{
						rectangle.X++;
						rectangle.Inflate(0, 1);
					}
				}
				num = rectangle.Left;
			}
			this.a.a = rectangle;
			int num3 = 0;
			if (!this.m)
			{
				num2 = 0;
			}
			else
			{
				num2 = SystemInformation.VerticalScrollBarWidth - 1;
				if (this.O())
				{
					num2 = 11;
					if (this.ShowDropDown)
					{
						if (this.b < 2 && this.b > 0)
						{
							num3 = 2;
							if (this.RightToLeft == RightToLeft.Yes)
							{
								rectangle.X++;
							}
							else
							{
								rectangle.X--;
							}
						}
						else
						{
							num3 = this.b;
							if (this.RightToLeft == RightToLeft.Yes)
							{
								rectangle.X += this.b;
							}
							else
							{
								rectangle.X -= this.b;
							}
						}
					}
				}
				else if (!this.a(ThemedArea.DropDownButton))
				{
					num2++;
				}
			}
			if (this.RightToLeft == RightToLeft.Yes)
			{
				rectangle = new Rectangle(rectangle.Right, clientRectangle.Top, num2, clientRectangle.Height);
				if (num2 > 0)
				{
					if (this.O() || (this.a(ThemedArea.DropDownButton) && this.a(ThemedArea.Border)))
					{
						if (this.b > 0)
						{
							rectangle.Inflate(0, 1);
							rectangle.X--;
						}
						rectangle.Width++;
					}
					else if (!this.a(ThemedArea.Border) && this.H() != BorderStyle.Sunken && this.H() != BorderStyle.Raised)
					{
						rectangle.Inflate(0, 1);
					}
				}
				num = rectangle.Right;
			}
			else
			{
				rectangle = new Rectangle(rectangle.Left - num2, clientRectangle.Top, num2, clientRectangle.Height);
				if (num2 > 0)
				{
					if (this.O() || (this.a(ThemedArea.DropDownButton) && this.a(ThemedArea.Border)))
					{
						if (this.b > 0)
						{
							rectangle.Inflate(0, 1);
						}
						else
						{
							rectangle.X--;
						}
						rectangle.Width++;
					}
					else if (!this.a(ThemedArea.Border) && this.H() != BorderStyle.Sunken && this.H() != BorderStyle.Raised)
					{
						if (!this.l)
						{
							rectangle.X++;
						}
						rectangle.Inflate(0, 1);
					}
				}
				num = rectangle.Left;
			}
			this.b.a = new Rectangle(rectangle.Left, rectangle.Top, rectangle.Width, rectangle.Height / 2);
			this.c.a = new Rectangle(rectangle.Left, rectangle.Top + (rectangle.Height + num3) / 2, rectangle.Width, rectangle.Height - num3 - (rectangle.Height - num3) / 2);
			this.c.b = (rectangle.Height - num3) / 2;
			int num4 = 14;
			if (!this.o)
			{
				num4 = 0;
			}
			if (this.RightToLeft == RightToLeft.Yes)
			{
				if (this.o)
				{
					this.d.a = new Rectangle(clientRectangle.Right - num4 - 1, clientRectangle.Top, num4, clientRectangle.Height);
				}
				else
				{
					this.d.a = new Rectangle(clientRectangle.Right - num4, clientRectangle.Top, num4, clientRectangle.Height);
				}
			}
			else if (this.o)
			{
				this.d.a = new Rectangle(clientRectangle.Left + 1, clientRectangle.Top, num4, clientRectangle.Height);
			}
			else
			{
				this.d.a = new Rectangle(clientRectangle.Left, clientRectangle.Top, num4, clientRectangle.Height);
			}
			if (this.a == EditStyle.Masked)
			{
				if (this.RightToLeft == RightToLeft.No)
				{
					int num5 = this.d.a.Right + 1;
					foreach (JNST jnst in this.a)
					{
						jnst.b(A_1, this.Font, num5, clientRectangle.Top + 1, clientRectangle.Height - 2, this.a);
						if (jnst.a.Width > 0)
						{
							num5 += jnst.a.Width + 1;
						}
					}
				}
				else
				{
					int a_ = this.d.a.Left - 1;
					for (int j = this.a.Length - 1; j >= 0; j--)
					{
						JNST jnst2 = this.a[j];
						jnst2.a(A_1, this.Font, a_, clientRectangle.Top + 1, clientRectangle.Height - 2, this.a);
						if (jnst2.a.Width > 0)
						{
							a_ = jnst2.a.Left - 1;
						}
					}
				}
			}
			else if (this.a != null)
			{
				if (this.RightToLeft == RightToLeft.No)
				{
					int num6 = this.d.a.Right + 1;
					this.a.Bounds = new Rectangle(num6, clientRectangle.Top, num - num6 - 1, clientRectangle.Height);
				}
				else
				{
					int num7 = this.d.a.Left - 1;
					this.a.Bounds = new Rectangle(num, clientRectangle.Top, num7 - num, clientRectangle.Height);
				}
				this.a.Top = clientRectangle.Top + (clientRectangle.Height - this.a.Height) / 2;
			}
			if (base.DesignMode)
			{
				JNSQ jnsq = new JNSQ(!this.UseCompatibleTextRendering);
				jnsq.a(this.RightToLeft);
				jnsq.a(StringAlignment.Near);
				jnsq.b(true);
				int num8 = (int)jnsq.a(A_1, this.Text, this.Font, 0).Height;
				this.a = (this.DisplayRectangle.Height - num8) / 2 + num8;
				jnsq.c();
			}
			base.Invalidate();
		}

		// Token: 0x06000058 RID: 88 RVA: 0x00003E1E File Offset: 0x0000201E
		protected override void OnForeColorChanged(EventArgs e)
		{
			base.OnForeColorChanged(e);
			if (this.a != null)
			{
				this.a.ForeColor = this.e();
			}
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00003E40 File Offset: 0x00002040
		protected override void OnResize(EventArgs e)
		{
			base.OnResize(e);
			this.m();
		}

		// Token: 0x0600005A RID: 90 RVA: 0x00003E4F File Offset: 0x0000204F
		protected override void OnVisibleChanged(EventArgs e)
		{
			base.OnVisibleChanged(e);
			this.r();
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00003E5E File Offset: 0x0000205E
		protected override void OnFontChanged(EventArgs e)
		{
			base.OnFontChanged(e);
			this.r();
		}

		// Token: 0x0600005C RID: 92 RVA: 0x00003E6D File Offset: 0x0000206D
		protected override void OnEnabledChanged(EventArgs e)
		{
			base.OnEnabledChanged(e);
			if (this.a != null)
			{
				this.a.Visible = base.Enabled;
			}
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00003E8F File Offset: 0x0000208F
		protected override void OnBackColorChanged(EventArgs e)
		{
			if (this.a != null)
			{
				this.a.BackColor = this.d();
			}
			base.OnBackColorChanged(e);
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00003EB4 File Offset: 0x000020B4
		private void m()
		{
			this.I();
			base.ClientRectangle.Inflate(-this.b, -this.b);
			if (this.k && this.Dock == DockStyle.None)
			{
				int num = (int)this.Font.GetHeight() + 2;
				num += this.l() * 2 + 2;
				if (this.l() == 0)
				{
					num += 2;
				}
				if (base.Height != num)
				{
					base.Height = num;
				}
			}
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00003F2D File Offset: 0x0000212D
		private bool n()
		{
			return this.g;
		}

		// Token: 0x06000060 RID: 96 RVA: 0x00003F35 File Offset: 0x00002135
		private void a(bool A_1)
		{
			if (this.g != A_1)
			{
				this.g = A_1;
				this.r();
			}
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00003F4D File Offset: 0x0000214D
		internal bool o()
		{
			return base.Enabled && this.h;
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00003F5F File Offset: 0x0000215F
		internal void b(bool A_1)
		{
			if (this.h != A_1)
			{
				this.h = A_1;
				base.Invalidate();
			}
		}

		// Token: 0x06000063 RID: 99 RVA: 0x00003F77 File Offset: 0x00002177
		private JNSL p()
		{
			if (this.a == null)
			{
				this.a = new JNSL(this.VisualStyle);
			}
			return this.a;
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00003F98 File Offset: 0x00002198
		private void a(Graphics A_1, Rectangle A_2, int A_3)
		{
			Pen pen;
			if (base.Enabled)
			{
				pen = new Pen(this.e());
			}
			else
			{
				pen = new Pen(this.DisabledForeColor);
			}
			JNSN.a(A_1, A_2.Width, A_2, A_3, pen);
			pen.Dispose();
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00003FE1 File Offset: 0x000021E1
		private bool q()
		{
			return this.BorderStyle != BorderStyle.None || (this.HoverMode == HoverMode.Highlight && (this.s() || base.ContainsFocus || this.DroppedDown));
		}

		// Token: 0x06000066 RID: 102 RVA: 0x00004010 File Offset: 0x00002210
		internal void r()
		{
			this.i = true;
			this.m();
			base.Invalidate();
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00004028 File Offset: 0x00002228
		protected override void OnPaint(PaintEventArgs e)
		{
			if (this.i)
			{
				this.a(e.Graphics);
				this.i = false;
			}
			this.a(JNSL.a(this.O()));
			Color a_ = this.e();
			if (base.Enabled)
			{
				Brush brush = new SolidBrush(this.d());
				e.Graphics.FillRectangle(brush, base.ClientRectangle);
				brush.Dispose();
				if (this.o && !this.n)
				{
					a_ = this.DisabledForeColor;
				}
			}
			else
			{
				Brush brush2 = new SolidBrush(this.DisabledBackColor);
				e.Graphics.FillRectangle(brush2, base.ClientRectangle);
				brush2.Dispose();
				a_ = this.DisabledForeColor;
			}
			JNSQ jnsq = new JNSQ(!this.UseCompatibleTextRendering);
			jnsq.a(this.RightToLeft);
			jnsq.a(StringAlignment.Near);
			jnsq.b(true);
			if (this.a == EditStyle.Masked)
			{
				JNST[] array = this.a;
				int i = 0;
				while (i < array.Length)
				{
					JNST jnst = array[i];
					Rectangle rectangle = Rectangle.Inflate(jnst.a, 0, 0);
					string text = jnst.a(this.a, this.d);
					switch (jnst.a())
					{
					case PortionType.Month:
					case PortionType.Day:
					case PortionType.Year:
					case PortionType.Hour12:
					case PortionType.Hour24:
					case PortionType.Minute:
					case PortionType.Second:
						if (text.Length == 1)
						{
							jnsq.a(StringAlignment.Far);
						}
						else
						{
							jnsq.a(StringAlignment.Center);
						}
						break;
					case PortionType.MonthAbbreviated:
					case PortionType.MonthName:
					case PortionType.DayOfWeek:
						goto IL_169;
					default:
						goto IL_169;
					}
					IL_170:
					if (jnst.c() && base.ContainsFocus && (!this.o || this.n))
					{
						e.Graphics.FillRectangle(SystemBrushes.Highlight, rectangle);
						jnsq.a(e.Graphics, text, rectangle, this.Font, SystemColors.HighlightText);
					}
					else
					{
						jnsq.a(e.Graphics, text, rectangle, this.Font, a_);
					}
					i++;
					continue;
					IL_169:
					jnsq.a(StringAlignment.Center);
					goto IL_170;
				}
			}
			else
			{
				jnsq.a(e.Graphics, this.Text, this.a.Bounds, this.Font, a_);
			}
			jnsq.c();
			bool flag = true;
			if (this.b && !this.s() && !base.ContainsFocus && !this.DroppedDown)
			{
				flag = false;
			}
			bool flag2 = false;
			bool flag3 = false;
			bool flag4 = false;
			if (this.HoverMode == HoverMode.Highlight)
			{
				flag3 = (this.s() || base.ContainsFocus);
				flag4 = this.DroppedDown;
			}
			if (this.q())
			{
				if (this.a(ThemedArea.Border))
				{
					flag2 = true;
					if (this.VisualStyle == VisualStyle.Office2007)
					{
						this.P().DrawBorder(e.Graphics, base.ClientRectangle, false, false, !base.Enabled, this.b);
					}
					else if (this.O())
					{
						Pen pen;
						if (base.Enabled)
						{
							pen = new Pen(this.p().f);
						}
						else
						{
							pen = new Pen(SystemColors.ControlDark);
						}
						JNSN.a(e.Graphics, pen, base.ClientRectangle);
						pen.Dispose();
					}
					else
					{
						flag2 = JNSJ.a(e.Graphics, base.ClientRectangle, base.Enabled);
					}
				}
				if (!flag2)
				{
					if (this.H() == BorderStyle.Flat && this.O())
					{
						if (flag3 || flag4)
						{
							JNSN.a(e.Graphics, this.a.b(), base.ClientRectangle);
						}
						else
						{
							JNSN.a(e.Graphics, this.J(), base.ClientRectangle);
						}
						flag2 = true;
					}
					if (!flag2)
					{
						ControlStyle controlStyle = new ControlStyle(null);
						controlStyle.ControlColor = this.d();
						controlStyle.a(this.FlatBorderColor);
						JNSN.a(e.Graphics, controlStyle, base.ClientRectangle, this.H());
						controlStyle.a();
					}
				}
			}
			flag2 = false;
			if (this.o)
			{
				if (this.a(ThemedArea.DropDownButton))
				{
					if (this.VisualStyle == VisualStyle.Office2007)
					{
						CheckState checkState = CheckState.Unchecked;
						if (this.Checked)
						{
							checkState = CheckState.Checked;
						}
						Rectangle rectangle2 = this.d.a;
						Rectangle rect = new Rectangle(rectangle2.Left + (rectangle2.Width - 13) / 2, rectangle2.Top + (rectangle2.Height - 13) / 2, 13, 13);
						this.P().PaintCheckBox(e.Graphics, rect, checkState, this.d.b(), this.d.a(), !base.Enabled);
						flag2 = true;
					}
					else if (this.O())
					{
						this.b(e.Graphics);
						flag2 = true;
					}
					else
					{
						flag2 = JNSJ.a(e.Graphics, this.d.a, this.d.b(), this.d.a(), this.n, base.Enabled);
					}
				}
				if (!flag2)
				{
					this.c(e.Graphics);
				}
				flag2 = false;
			}
			bool flag5 = flag3 || flag4 || (this.a == HoverMode.None && this.BorderStyle != BorderStyle.None);
			if (this.l)
			{
				if (this.a(ThemedArea.DropDownButton))
				{
					if (this.O())
					{
						if (!this.o())
						{
							Brush brush3 = new SolidBrush(this.DisabledBackColor);
							e.Graphics.FillRectangle(brush3, this.a.a);
							brush3.Dispose();
						}
						if (this.VisualStyle == VisualStyle.Office2007)
						{
							if (base.Enabled)
							{
								if (flag)
								{
									this.P().DrawDropDownButton(e.Graphics, this.a.a, flag3 || this.a.b() || this.DroppedDown, flag4 || this.a.a() || this.DroppedDown, !this.o());
									if (flag5)
									{
										this.P().DrawBorder(e.Graphics, Rectangle.Inflate(this.a.a, 1, 1), flag3 || this.a.b() || this.DroppedDown, flag4 || this.a.a() || this.DroppedDown, !this.o(), this.b);
									}
								}
								else
								{
									this.P().DrawButtonArrow(e.Graphics, this.a.a, 1, false, false, false);
								}
							}
							else
							{
								this.P().DrawButtonArrow(e.Graphics, this.a.a, 1, false, false, true);
							}
						}
						else
						{
							this.p().a(e.Graphics, this.a.a, this.a.a, flag3 || this.a.b() || this.DroppedDown, flag4 || this.a.a() || this.DroppedDown, this.o(), true, flag5, this.b > 0);
							this.a(e.Graphics, this.a.a, 1);
						}
						flag2 = true;
					}
					else
					{
						flag2 = JNSJ.a(e.Graphics, this.a.a, flag3 || this.a.b(), flag4 || this.a.a(), this.o());
					}
				}
				if (!flag2)
				{
					this.a.a(e.Graphics, this.a, this.o(), flag3, flag4, this.O() && flag5, this.J(), this.b > 0, this.O());
				}
				flag2 = false;
			}
			if (this.m)
			{
				if (this.a(ThemedArea.SpinButtons))
				{
					if (this.VisualStyle == VisualStyle.Office2007)
					{
						if (base.Enabled)
						{
							if (flag)
							{
								this.P().DrawEditButtonBackground(e.Graphics, this.b.a, flag3 || this.b.b(), this.b.a(), !base.Enabled);
								if (flag5)
								{
									this.P().DrawBorder(e.Graphics, Rectangle.Inflate(this.b.a, 1, 1), flag3 || this.b.b(), this.b.a(), !base.Enabled, this.b);
								}
							}
						}
						else
						{
							this.P().DrawEditButtonDisabled(e.Graphics, this.b.a);
						}
						this.P().DrawButtonArrow(e.Graphics, this.b.a, -1, flag3 || this.b.b(), this.b.a(), !base.Enabled);
						flag2 = true;
					}
					else if (this.O())
					{
						Rectangle a_2 = this.b.a;
						a_2.Height = this.c.a.Bottom - this.b.a.Top;
						this.p().a(e.Graphics, a_2, this.b.a, flag3 || this.b.b(), this.b.a(), base.Enabled, true, flag5, this.b > 0);
						this.a(e.Graphics, this.b.a, -1);
						flag2 = true;
					}
					else
					{
						flag2 = JNSJ.b(e.Graphics, this.b.a, flag3 || this.b.b(), this.b.a(), base.Enabled);
					}
				}
				if (!flag2)
				{
					this.b.a(e.Graphics, this.a, base.Enabled, flag3, flag4, this.O() && flag5, this.J(), this.b > 0, this.O());
				}
				flag2 = false;
				if (this.a(ThemedArea.SpinButtons))
				{
					if (this.VisualStyle == VisualStyle.Office2007)
					{
						if (base.Enabled)
						{
							if (flag)
							{
								this.P().DrawEditButtonBackground(e.Graphics, this.c.a, flag3 || this.c.b(), this.c.a(), !base.Enabled);
								if (flag5)
								{
									this.P().DrawBorder(e.Graphics, Rectangle.Inflate(this.c.a, 1, 1), flag3 || this.c.b(), this.c.a(), !base.Enabled, this.b);
								}
							}
						}
						else
						{
							this.P().DrawEditButtonDisabled(e.Graphics, this.c.a);
						}
						this.P().DrawButtonArrow(e.Graphics, this.c.a, 1, flag3 || this.c.b(), this.c.a(), !base.Enabled);
						flag2 = true;
					}
					else if (this.O())
					{
						Rectangle a_3 = this.b.a;
						a_3.Height = this.c.a.Bottom - this.b.a.Top;
						this.p().a(e.Graphics, a_3, this.c.a, flag3 || this.c.b(), this.c.a(), base.Enabled, true, flag5, this.b > 0);
						this.a(e.Graphics, this.c.a, 1);
						flag2 = true;
					}
					else
					{
						flag2 = JNSJ.c(e.Graphics, this.c.a, flag3 || this.c.b(), this.c.a(), base.Enabled);
					}
				}
				if (!flag2)
				{
					this.c.a(e.Graphics, this.a, base.Enabled, flag3, flag4, this.O() && flag5, this.J(), this.b > 0, this.O());
				}
			}
			if (this.VisualStyle != VisualStyle.Office2007 && (!this.g || this.ThemedAreas == ThemedArea.None) && this.a.b() && this.f != null && this.f != this.d)
			{
				this.f.a(e.Graphics, this.a, base.Enabled, flag3, flag4, this.O() && this.q(), this.J(), this.b > 0, this.O());
			}
			this.K();
			this.a.a();
			if (this.a != null)
			{
				this.a.a();
				this.a = null;
			}
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00004D3C File Offset: 0x00002F3C
		private void b(Graphics A_1)
		{
			Color color = Color.Empty;
			Rectangle rectangle = this.d.a;
			Rectangle rectangle2 = new Rectangle(rectangle.Left + (rectangle.Width - 11) / 2 + 1, rectangle.Top + (rectangle.Height - 11) / 2, 11, 11);
			Brush brush;
			Pen pen;
			if (!base.Enabled)
			{
				if (this.Q() != null)
				{
					brush = new SolidBrush(this.Q().WindowColor);
					color = JNSN.a(Color.Black, this.Q().ControlColor, 0.14f);
				}
				else
				{
					brush = new SolidBrush(SystemColors.Window);
					color = JNSN.a(Color.Black, SystemColors.Control, 0.14f);
				}
				pen = new Pen(color);
			}
			else if (this.a != null)
			{
				color = SystemColors.Highlight;
				if (this.d.b())
				{
					if (this.d.a())
					{
						brush = new LinearGradientBrush(rectangle2, this.a.m, this.a.n, LinearGradientMode.Vertical);
					}
					else
					{
						brush = new LinearGradientBrush(rectangle2, this.a.k, this.a.l, LinearGradientMode.Vertical);
					}
				}
				else
				{
					brush = new LinearGradientBrush(rectangle2, this.a.p, Color.White, LinearGradientMode.ForwardDiagonal);
					Blend blend = new Blend(3);
					blend.Positions = new float[]
					{
						0f,
						0.3f,
						1f
					};
					blend.Factors = new float[]
					{
						0.4f,
						0.6f,
						1f
					};
					((LinearGradientBrush)brush).Blend = blend;
				}
				pen = new Pen(this.a.f);
			}
			else if (this.d.b())
			{
				if (this.d.a())
				{
					brush = new SolidBrush(this.a.PressedFormatStyle.BackColor);
				}
				else
				{
					brush = new SolidBrush(this.a.HotFormatStyle.BackColor);
				}
				if (this.Q() != null)
				{
					color = this.Q().HighlightColor;
				}
				else
				{
					color = SystemColors.Highlight;
				}
				pen = new Pen(color);
			}
			else
			{
				if (this.Q() != null)
				{
					color = this.Q().ControlDarkColor;
				}
				else
				{
					color = SystemColors.ControlDark;
				}
				brush = new LinearGradientBrush(rectangle2, color, Color.White, LinearGradientMode.ForwardDiagonal);
				Blend blend2 = new Blend(3);
				blend2.Positions = new float[]
				{
					0f,
					0.3f,
					1f
				};
				blend2.Factors = new float[]
				{
					0.6f,
					0.8f,
					1f
				};
				((LinearGradientBrush)brush).Blend = blend2;
				pen = new Pen(color);
			}
			A_1.FillRectangle(brush, rectangle2);
			brush.Dispose();
			JNSN.a(A_1, pen, rectangle2);
			pen.Dispose();
			if (base.Enabled && (double)color.GetBrightness() > 0.4)
			{
				color = JNSN.a(color, Color.Black, 0.75f);
			}
			if (this.n)
			{
				Rectangle a_ = rectangle2;
				a_.Inflate(-1, -1);
				pen = new Pen(color);
				this.a(A_1, a_, pen);
				pen.Dispose();
			}
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00005058 File Offset: 0x00003258
		private bool s()
		{
			return this.j;
		}

		// Token: 0x0600006A RID: 106 RVA: 0x00005060 File Offset: 0x00003260
		private void c(bool A_1)
		{
			if (this.j != A_1)
			{
				this.j = A_1;
				if (this.HoverMode == HoverMode.Highlight || this.b)
				{
					if (this.b && this.a != null)
					{
						this.a.BackColor = this.d();
					}
					base.Invalidate();
				}
			}
		}

		// Token: 0x0600006B RID: 107 RVA: 0x000050B4 File Offset: 0x000032B4
		private void c(Graphics A_1)
		{
			if (this.O())
			{
				this.b(A_1);
				return;
			}
			Rectangle rectangle = this.d.a;
			Rectangle rectangle2 = new Rectangle(rectangle.Left + (rectangle.Width - 11) / 2 + 1, rectangle.Top + (rectangle.Height - 11) / 2, 11, 11);
			Pen pen;
			Brush brush;
			if (base.Enabled)
			{
				pen = new Pen(this.FlatBorderColor);
				if (this.Q() != null)
				{
					brush = new SolidBrush(this.Q().WindowColor);
				}
				else
				{
					brush = new SolidBrush(SystemColors.Window);
				}
			}
			else
			{
				pen = new Pen(this.DisabledForeColor);
				brush = new SolidBrush(this.DisabledBackColor);
			}
			rectangle2 = JNSN.a(A_1, this.J(), rectangle2);
			if (base.Enabled)
			{
				A_1.FillRectangle(brush, rectangle2);
			}
			else
			{
				A_1.FillRectangle(brush, rectangle2);
			}
			if (this.n)
			{
				this.a(A_1, rectangle2, null);
			}
			pen.Dispose();
			brush.Dispose();
		}

		// Token: 0x0600006C RID: 108 RVA: 0x000051AC File Offset: 0x000033AC
		private void a(Graphics A_1, Rectangle A_2, Pen A_3)
		{
			if (A_3 == null)
			{
				A_3 = SystemPens.WindowText;
				if (!base.Enabled)
				{
					A_3 = new Pen(this.DisabledForeColor);
				}
			}
			A_2.Inflate(-1, -1);
			int num = A_2.Top + 2;
			int num2 = A_2.Left;
			for (int i = 0; i < A_2.Width; i++)
			{
				A_1.DrawLine(A_3, num2, num, num2, num + 2);
				if (i < 2)
				{
					num++;
				}
				else
				{
					num--;
				}
				num2++;
			}
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00005224 File Offset: 0x00003424
		private void t()
		{
			if (this.a == EditStyle.Free)
			{
				this.h();
			}
			int num = -1;
			if (this.a != null && this.a != null)
			{
				for (int i = 0; i < this.a.Length; i++)
				{
					if (this.a == this.a[i])
					{
						num = i;
						break;
					}
				}
			}
			ArrayList arrayList = new ArrayList();
			string text = this.k();
			string text2 = global::a.a("");
			string text3 = global::a.a("");
			int num2 = 0;
			bool flag = false;
			bool flag2 = false;
			if (text.Length > 0)
			{
				do
				{
					string text4 = text.Substring(num2, 1);
					if (text4 == global::a.a("ᒐ"))
					{
						flag = !flag;
						if (flag && text2.Length > 0)
						{
							arrayList.Add(new JNST(flag2, text2, this.a, this.UseCompatibleTextRendering));
							text2 = global::a.a("");
						}
					}
					else if (!flag)
					{
						if (this.a(text4))
						{
							if (text4 == text3)
							{
								text2 += text4;
							}
							else
							{
								if (text2.Length > 0)
								{
									arrayList.Add(new JNST(flag2, text2, this.a, this.UseCompatibleTextRendering));
								}
								text2 = text4;
							}
							flag2 = false;
						}
						else if (text4 == global::a.a("ᒘ"))
						{
							if (text2.Length > 0)
							{
								arrayList.Add(new JNST(false, text2, this.a, this.UseCompatibleTextRendering));
							}
							arrayList.Add(new JNST(false, global::a.a("ᒘ"), this.a, this.UseCompatibleTextRendering));
							text2 = global::a.a("");
						}
						else if (text4 == global::a.a("ᒣ"))
						{
							if (text2.Length > 0)
							{
								arrayList.Add(new JNST(false, text2, this.a, this.UseCompatibleTextRendering));
							}
							arrayList.Add(new JNST(false, global::a.a("ᒣ"), this.a, this.UseCompatibleTextRendering));
							text2 = global::a.a("");
						}
						else
						{
							if (flag2)
							{
								text2 += text4;
							}
							else
							{
								if (text2.Length > 0)
								{
									arrayList.Add(new JNST(false, text2, this.a, this.UseCompatibleTextRendering));
								}
								text2 = text4;
							}
							flag2 = true;
						}
					}
					else
					{
						text2 += text4;
						flag2 = true;
					}
					text3 = text4;
					num2++;
				}
				while (num2 < text.Length);
				if (text2.Length > 0)
				{
					arrayList.Add(new JNST(flag2, text2, this.a, this.UseCompatibleTextRendering));
				}
			}
			this.a = new JNST[arrayList.Count];
			arrayList.CopyTo(this.a);
			if (num != -1)
			{
				try
				{
					this.a(this.a[num]);
				}
				catch
				{
					this.a(null);
				}
			}
			this.r();
		}

		// Token: 0x0600006E RID: 110 RVA: 0x00005524 File Offset: 0x00003724
		private bool a(string A_1)
		{
			return A_1 == global::a.a("ᒶ") || A_1 == global::a.a("ᓢ") || A_1 == global::a.a("ᓍ") || A_1 == global::a.a("ᓑ") || A_1 == global::a.a("ᒱ") || A_1 == global::a.a("ᓖ") || A_1 == global::a.a("ᓜ") || A_1 == global::a.a("ᓝ");
		}

		// Token: 0x0600006F RID: 111 RVA: 0x000055D2 File Offset: 0x000037D2
		protected override void OnDoubleClick(EventArgs e)
		{
			base.OnDoubleClick(e);
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000070 RID: 112 RVA: 0x000055DB File Offset: 0x000037DB
		// (set) Token: 0x06000071 RID: 113 RVA: 0x000055E8 File Offset: 0x000037E8
		[Editor(typeof(DateTimeEditor), typeof(UITypeEditor))]
		[Category("Behavior")]
		[Description("The minimum allowable date")]
		[TypeConverter(typeof(System.ComponentModel.DateTimeConverter))]
		public DateTime MinDate
		{
			get
			{
				return this.a.x();
			}
			set
			{
				this.a.i(value);
				this.u();
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000072 RID: 114 RVA: 0x000055FC File Offset: 0x000037FC
		// (set) Token: 0x06000073 RID: 115 RVA: 0x00005609 File Offset: 0x00003809
		[Editor(typeof(DateTimeEditor), typeof(UITypeEditor))]
		[Description("The maximum allowable date")]
		[TypeConverter(typeof(System.ComponentModel.DateTimeConverter))]
		[Category("Behavior")]
		public DateTime MaxDate
		{
			get
			{
				return this.a.w();
			}
			set
			{
				this.a.h(value);
				this.u();
			}
		}

		// Token: 0x06000074 RID: 116 RVA: 0x00005620 File Offset: 0x00003820
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetMaxDate()
		{
			this.MaxDate = DateTime.MaxValue.Date.AddYears(-1);
		}

		// Token: 0x06000075 RID: 117 RVA: 0x0000564C File Offset: 0x0000384C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeMaxDate()
		{
			return !this.MaxDate.Equals(DateTime.MaxValue.Date.AddYears(-1));
		}

		// Token: 0x06000076 RID: 118 RVA: 0x00005680 File Offset: 0x00003880
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeMinDate()
		{
			return !this.MinDate.Equals(DateTime.MinValue.AddMonths(1));
		}

		// Token: 0x06000077 RID: 119 RVA: 0x000056AC File Offset: 0x000038AC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetMinDate()
		{
			this.MinDate = DateTime.MinValue.AddMonths(1);
		}

		// Token: 0x06000078 RID: 120 RVA: 0x000056D0 File Offset: 0x000038D0
		private void u()
		{
			if (!(this.a < this.MinDate))
			{
				if (this.a > this.MaxDate)
				{
					if (!this.IsNullDate)
					{
						this.Value = this.MaxDate;
						return;
					}
					this.a = this.MaxDate;
				}
				return;
			}
			if (!this.IsNullDate)
			{
				this.Value = this.MinDate;
				return;
			}
			this.a = this.MinDate;
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000079 RID: 121 RVA: 0x00005746 File Offset: 0x00003946
		// (set) Token: 0x0600007A RID: 122 RVA: 0x00005762 File Offset: 0x00003962
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public DatePortion ActiveDatePortion
		{
			get
			{
				if (this.v() != null)
				{
					return JNSN.a(this.v().a());
				}
				return DatePortion.None;
			}
			set
			{
				if (value != this.ActiveDatePortion)
				{
					this.EndEdit();
					this.a(this.a(value));
				}
			}
		}

		// Token: 0x0600007B RID: 123 RVA: 0x00005780 File Offset: 0x00003980
		private JNST a(DatePortion A_1)
		{
			if (A_1 == DatePortion.None)
			{
				return null;
			}
			if (this.a != null)
			{
				PortionType portionType = JNSN.a(A_1);
				JNST[] array = this.a;
				int i = 0;
				while (i < array.Length)
				{
					JNST jnst = array[i];
					JNST result;
					if (portionType == jnst.a())
					{
						result = jnst;
					}
					else
					{
						if (A_1 != DatePortion.Hour || jnst.a() != PortionType.Hour24)
						{
							i++;
							continue;
						}
						result = jnst;
					}
					return result;
				}
			}
			return null;
		}

		// Token: 0x0600007C RID: 124 RVA: 0x000057E0 File Offset: 0x000039E0
		private JNST v()
		{
			return this.a;
		}

		// Token: 0x0600007D RID: 125 RVA: 0x000057E8 File Offset: 0x000039E8
		private void a(JNST A_1)
		{
			if (A_1 != this.a)
			{
				if (this.a != null)
				{
					if (this.a == MaskedValidation.OnChange)
					{
						DateTime value = this.a.a(this.a);
						this.a.a(false);
						this.a = null;
						this.Value = value;
					}
					else
					{
						this.a.a(false);
						this.a = null;
					}
				}
				if ((A_1 != null && !A_1.b()) || (this.o && !this.n))
				{
					this.a = null;
				}
				else
				{
					this.a = A_1;
				}
				if (this.a != null)
				{
					this.a.a(this.a);
					this.a.a(true);
				}
				this.r();
			}
		}

		// Token: 0x0600007E RID: 126 RVA: 0x000058A8 File Offset: 0x00003AA8
		protected override bool IsInputKey(Keys keyData)
		{
			switch (keyData)
			{
			case Keys.Left:
			case Keys.Up:
			case Keys.Right:
			case Keys.Down:
				break;
			default:
				if (keyData != Keys.Delete)
				{
					return false;
				}
				break;
			}
			return !this.q;
		}

		// Token: 0x0600007F RID: 127 RVA: 0x000058E0 File Offset: 0x00003AE0
		protected override bool IsInputChar(char charCode)
		{
			return char.IsLetterOrDigit(charCode) || base.IsInputChar(charCode);
		}

		// Token: 0x06000080 RID: 128 RVA: 0x000058F4 File Offset: 0x00003AF4
		protected override void OnKeyDown(KeyEventArgs e)
		{
			base.OnKeyDown(e);
			if (!e.Handled && this.a != null && !this.s)
			{
				Keys keyCode = e.KeyCode;
				switch (keyCode)
				{
				case Keys.Left:
					if (this.RightToLeft == RightToLeft.No)
					{
						this.D();
						return;
					}
					this.C();
					return;
				case Keys.Up:
					if (!this.r)
					{
						if (this.d)
						{
							this.IsNullDate = false;
							this.Value = DateTime.Today;
							return;
						}
						this.Value = this.a.a(this.a, this.a, this.MaxDate);
						return;
					}
					break;
				case Keys.Right:
					if (this.RightToLeft == RightToLeft.No)
					{
						this.C();
						return;
					}
					this.D();
					break;
				case Keys.Down:
					if (!this.ReadOnly)
					{
						if (this.d)
						{
							this.IsNullDate = false;
							this.Value = DateTime.Today;
							return;
						}
						this.Value = this.a.b(this.a, this.a, this.MinDate);
						return;
					}
					break;
				default:
					if (keyCode != Keys.Delete)
					{
						return;
					}
					if (!this.ReadOnly && this.p)
					{
						this.IsNullDate = true;
						return;
					}
					break;
				}
			}
		}

		// Token: 0x06000081 RID: 129 RVA: 0x00005A2C File Offset: 0x00003C2C
		protected override void OnKeyPress(KeyPressEventArgs e)
		{
			base.OnKeyPress(e);
			if (this.ReadOnly)
			{
				return;
			}
			if (!e.Handled && !this.s)
			{
				if (this.ShowCheckBox && e.KeyChar.Equals(' '))
				{
					this.Checked = !this.Checked;
				}
				char keyChar = e.KeyChar;
				if (keyChar != ' ')
				{
					switch (keyChar)
					{
					case ',':
					case '-':
					case '.':
					case '/':
						break;
					default:
						if (keyChar != ':')
						{
							if (this.a == null)
							{
								return;
							}
							if (this.d && this.MaskedValidation == MaskedValidation.OnChange)
							{
								if (this.a.a(e.KeyChar, DateTime.Today) && this.MaskedValidation == MaskedValidation.OnChange)
								{
									if (this.IsNullDate)
									{
										this.a = DateTime.Today;
									}
									this.IsNullDate = false;
									base.Invalidate();
								}
								if (this.d || !this.a.a())
								{
									return;
								}
								if (this.a != this.F())
								{
									this.C();
									return;
								}
								if (this.MaskedValidation == MaskedValidation.OnChange)
								{
									this.a(null);
									this.a(this.F());
									return;
								}
								return;
							}
							else
							{
								if (this.a.a(e.KeyChar, this.a))
								{
									base.Invalidate();
								}
								if (!this.a.a())
								{
									return;
								}
								if (this.a != this.F())
								{
									this.C();
									return;
								}
								if (this.MaskedValidation == MaskedValidation.OnChange)
								{
									this.a(null);
									this.a(this.F());
									return;
								}
								return;
							}
						}
						break;
					}
					this.C();
					return;
				}
				if (!this.o)
				{
					this.C();
					return;
				}
			}
		}

		// Token: 0x06000082 RID: 130 RVA: 0x00005BD8 File Offset: 0x00003DD8
		protected override void OnMouseDown(MouseEventArgs e)
		{
			base.OnMouseDown(e);
			if (!this.s)
			{
				this.c(null);
				if (this.a != null)
				{
					JNSN.a(this.a);
				}
				else
				{
					JNSN.a(this);
				}
				if (!base.ContainsFocus)
				{
					return;
				}
				if (e.Button == MouseButtons.Left && (this.ReadOnly || !this.a(e.X, e.Y)))
				{
					Rectangle clientRectangle = base.ClientRectangle;
					clientRectangle.Inflate(-this.b, -this.b);
					if (clientRectangle.Contains(e.X, e.Y))
					{
						this.a(this.c(e.X, e.Y));
					}
				}
			}
		}

		// Token: 0x06000083 RID: 131 RVA: 0x00005C94 File Offset: 0x00003E94
		private JNSO w()
		{
			return this.e;
		}

		// Token: 0x06000084 RID: 132 RVA: 0x00005C9C File Offset: 0x00003E9C
		private void a(JNSO A_1)
		{
			if (this.e != A_1)
			{
				if (this.e != null)
				{
					this.e.a(false);
				}
				this.e = A_1;
				if (this.e != null)
				{
					this.e.a(true);
				}
				this.x();
			}
		}

		// Token: 0x06000085 RID: 133 RVA: 0x00005CDC File Offset: 0x00003EDC
		private void x()
		{
			if (base.Enabled)
			{
				if (this.e == this.a)
				{
					if (this.o())
					{
						this.z();
						return;
					}
				}
				else
				{
					if (this.e == this.d)
					{
						this.y();
						return;
					}
					if (this.e != null)
					{
						this.b(this.e);
						return;
					}
					this.a.Enabled = false;
				}
			}
		}

		// Token: 0x06000086 RID: 134 RVA: 0x00005D44 File Offset: 0x00003F44
		private void y()
		{
			this.Checked = !this.Checked;
		}

		// Token: 0x06000087 RID: 135 RVA: 0x00005D55 File Offset: 0x00003F55
		private void z()
		{
			this.d(true);
		}

		// Token: 0x06000088 RID: 136 RVA: 0x00005D60 File Offset: 0x00003F60
		private void b(JNSO A_1)
		{
			if (this.a != null)
			{
				if (this.d)
				{
					this.IsNullDate = false;
					this.Value = DateTime.Today;
				}
				else if (A_1 == this.b)
				{
					this.Value = this.a.a(this.a, this.a, this.MaxDate);
				}
				else
				{
					this.Value = this.a.b(this.a, this.a, this.MinDate);
				}
				this.a.Interval = 300;
				this.a.Enabled = true;
			}
		}

		// Token: 0x06000089 RID: 137 RVA: 0x00005E04 File Offset: 0x00004004
		private bool a(int A_1, int A_2)
		{
			JNSO jnso = this.b(A_1, A_2);
			this.a(jnso);
			return jnso != null;
		}

		// Token: 0x0600008A RID: 138 RVA: 0x00005E28 File Offset: 0x00004028
		private JNSO b(int A_1, int A_2)
		{
			if (this.a.a(A_1, A_2))
			{
				return this.a;
			}
			if (this.b.a(A_1, A_2))
			{
				return this.b;
			}
			if (this.c.a(A_1, A_2))
			{
				return this.c;
			}
			if (this.d.a(A_1, A_2))
			{
				return this.d;
			}
			return null;
		}

		// Token: 0x0600008B RID: 139 RVA: 0x00005E8E File Offset: 0x0000408E
		protected override void OnMouseUp(MouseEventArgs e)
		{
			base.OnMouseUp(e);
			if (!this.s)
			{
				this.a(null);
			}
		}

		// Token: 0x0600008C RID: 140 RVA: 0x00005EA8 File Offset: 0x000040A8
		protected override void OnMouseMove(MouseEventArgs e)
		{
			base.OnMouseMove(e);
			if (!this.s)
			{
				if (this.e != null)
				{
					this.e.a(this.e.a(e.X, e.Y));
				}
				if (e.Button == MouseButtons.None)
				{
					this.c(this.b(e.X, e.Y));
				}
			}
		}

		// Token: 0x0600008D RID: 141 RVA: 0x00005F0E File Offset: 0x0000410E
		protected override void OnMouseEnter(EventArgs e)
		{
			base.OnMouseEnter(e);
			this.c(true);
		}

		// Token: 0x0600008E RID: 142 RVA: 0x00005F20 File Offset: 0x00004120
		protected override void OnMouseLeave(EventArgs e)
		{
			base.OnMouseLeave(e);
			this.c(null);
			if (!base.ClientRectangle.Contains(base.PointToClient(Cursor.Position)))
			{
				this.c(false);
			}
		}

		// Token: 0x0600008F RID: 143 RVA: 0x00005F5D File Offset: 0x0000415D
		private JNSO A()
		{
			return this.f;
		}

		// Token: 0x06000090 RID: 144 RVA: 0x00005F65 File Offset: 0x00004165
		private void c(JNSO A_1)
		{
			if (this.f != A_1)
			{
				if (this.f != null)
				{
					this.f.b(false);
				}
				this.f = A_1;
				if (this.f != null)
				{
					this.f.b(true);
				}
			}
		}

		// Token: 0x06000091 RID: 145 RVA: 0x00005FA0 File Offset: 0x000041A0
		private JNST c(int A_1, int A_2)
		{
			bool flag = false;
			JNST[] array = this.a;
			int i = 0;
			while (i < array.Length)
			{
				JNST jnst = array[i];
				if (!flag || !jnst.b())
				{
					if (jnst.a.Contains(A_1, A_2))
					{
						if (jnst.b())
						{
							return jnst;
						}
						flag = true;
					}
					i++;
					continue;
				}
				return jnst;
			}
			return this.F();
		}

		// Token: 0x06000092 RID: 146 RVA: 0x00006004 File Offset: 0x00004204
		private void B()
		{
			if (this.a != null)
			{
				foreach (JNST jnst in this.a)
				{
					if (jnst.b())
					{
						this.a(jnst);
						return;
					}
				}
			}
		}

		// Token: 0x06000093 RID: 147 RVA: 0x00006044 File Offset: 0x00004244
		private void C()
		{
			if (this.a != null)
			{
				bool flag = false;
				foreach (JNST jnst in this.a)
				{
					if (jnst.b() && flag)
					{
						this.a(jnst);
						return;
					}
					if (jnst == this.a)
					{
						flag = true;
					}
				}
			}
			this.B();
		}

		// Token: 0x06000094 RID: 148 RVA: 0x0000609C File Offset: 0x0000429C
		private void D()
		{
			if (this.a != null)
			{
				bool flag = false;
				for (int i = this.a.Length - 1; i >= 0; i--)
				{
					JNST jnst = this.a[i];
					if (jnst.b() && flag)
					{
						this.a(jnst);
						return;
					}
					if (jnst == this.a)
					{
						flag = true;
					}
				}
			}
			this.E();
		}

		// Token: 0x06000095 RID: 149 RVA: 0x000060F8 File Offset: 0x000042F8
		private void E()
		{
			if (this.a != null)
			{
				for (int i = this.a.Length - 1; i >= 0; i--)
				{
					JNST jnst = this.a[i];
					if (jnst.b())
					{
						this.a(jnst);
						return;
					}
				}
			}
		}

		// Token: 0x06000096 RID: 150 RVA: 0x0000613C File Offset: 0x0000433C
		private JNST F()
		{
			if (this.a != null)
			{
				for (int i = this.a.Length - 1; i >= 0; i--)
				{
					JNST jnst = this.a[i];
					if (jnst.b())
					{
						return jnst;
					}
				}
			}
			return null;
		}

		// Token: 0x06000097 RID: 151 RVA: 0x0000617C File Offset: 0x0000437C
		private JNST G()
		{
			if (this.a != null)
			{
				for (int i = 0; i < this.a.Length; i++)
				{
					JNST jnst = this.a[i];
					if (jnst.b())
					{
						return jnst;
					}
				}
			}
			return null;
		}

		// Token: 0x06000098 RID: 152 RVA: 0x000061B8 File Offset: 0x000043B8
		protected override void OnGotFocus(EventArgs e)
		{
			base.OnGotFocus(e);
			if (this.a != null)
			{
				this.t = true;
				JNSN.a(this.a);
				this.t = false;
				if (this.b)
				{
					this.a.BackColor = this.d();
				}
			}
			base.Invalidate();
		}

		// Token: 0x06000099 RID: 153 RVA: 0x0000620C File Offset: 0x0000440C
		protected override void OnLostFocus(EventArgs e)
		{
			base.OnLostFocus(e);
			this.a(null);
			if (this.q)
			{
				if (this.a.a != null && this.a.a.a)
				{
					this.a.a.a(true);
				}
				this.a.f(true);
			}
			if (this.b && this.a != null)
			{
				this.a.BackColor = this.d();
			}
			base.Invalidate();
		}

		// Token: 0x0600009A RID: 154 RVA: 0x00006292 File Offset: 0x00004492
		protected override void OnEnter(EventArgs e)
		{
			base.OnEnter(e);
			this.B();
		}

		// Token: 0x0600009B RID: 155 RVA: 0x000062A4 File Offset: 0x000044A4
		protected override void OnLeave(EventArgs e)
		{
			base.OnLeave(e);
			if (this.EditStyle != EditStyle.Masked)
			{
				this.j();
				this.h();
				return;
			}
			if (this.MaskedValidation == MaskedValidation.OnLeave)
			{
				this.i();
				return;
			}
			this.a(null);
			this.BindableValue = this.BindableValue;
			this.Value = this.Value;
		}

		// Token: 0x0600009C RID: 156 RVA: 0x000062FC File Offset: 0x000044FC
		private BorderStyle H()
		{
			if (this.a == BorderStyle.None)
			{
				if (this.a != HoverMode.Highlight)
				{
					return this.a;
				}
				if (this.VisualStyle == VisualStyle.Standard)
				{
					return BorderStyle.SunkenLight3D;
				}
				return BorderStyle.Flat;
			}
			else
			{
				if (this.O())
				{
					return BorderStyle.Flat;
				}
				return this.BorderStyle;
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x0600009D RID: 157 RVA: 0x00006332 File Offset: 0x00004532
		// (set) Token: 0x0600009E RID: 158 RVA: 0x0000633A File Offset: 0x0000453A
		[DefaultValue(HoverMode.None)]
		[Category("Appearance")]
		[Description("Specifies the effect of the control when the mouse hovers over it")]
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
					this.r();
				}
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x0600009F RID: 159 RVA: 0x00006352 File Offset: 0x00004552
		// (set) Token: 0x060000A0 RID: 160 RVA: 0x0000635A File Offset: 0x0000455A
		[Description("The CalendarCombo´s border style.")]
		[DefaultValue(BorderStyle.SunkenLight3D)]
		[Category("Appearance")]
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
				if (this.a != value)
				{
					this.a = value;
					this.r();
				}
			}
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x0000638F File Offset: 0x0000458F
		private void I()
		{
			if (this.H() == BorderStyle.None)
			{
				this.b = 0;
				return;
			}
			this.b = 2;
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x060000A2 RID: 162 RVA: 0x000063A8 File Offset: 0x000045A8
		// (set) Token: 0x060000A3 RID: 163 RVA: 0x000063B0 File Offset: 0x000045B0
		[Browsable(true)]
		[Description("Indicates whether the height of the control automatically adjusts when the font assigned to the control is changed.")]
		[DefaultValue(true)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		public override bool AutoSize
		{
			get
			{
				return this.k;
			}
			set
			{
				if (this.k != value)
				{
					this.k = value;
					this.r();
				}
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x060000A4 RID: 164 RVA: 0x000063C8 File Offset: 0x000045C8
		// (set) Token: 0x060000A5 RID: 165 RVA: 0x000063D0 File Offset: 0x000045D0
		[DefaultValue(true)]
		[Category("Appearance")]
		[Description("Indicates wheter the drop-down button is showed.")]
		public bool ShowDropDown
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
					this.r();
				}
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x060000A6 RID: 166 RVA: 0x000063E8 File Offset: 0x000045E8
		// (set) Token: 0x060000A7 RID: 167 RVA: 0x000063F0 File Offset: 0x000045F0
		[Description("Indicates whether an up-down control is used to adjust the date-time value.")]
		[Category("Appearance")]
		[DefaultValue(false)]
		public bool ShowUpDown
		{
			get
			{
				return this.m;
			}
			set
			{
				if (this.m != value)
				{
					this.m = value;
					this.r();
				}
			}
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x00006408 File Offset: 0x00004608
		protected override void OnRightToLeftChanged(EventArgs e)
		{
			base.OnRightToLeftChanged(e);
			this.r();
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x060000A9 RID: 169 RVA: 0x00006417 File Offset: 0x00004617
		// (set) Token: 0x060000AA RID: 170 RVA: 0x00006446 File Offset: 0x00004646
		[Description("The color of the border of the headers and the control when it´s border is Flat.")]
		[Category("Appearance")]
		public Color FlatBorderColor
		{
			get
			{
				if (!this.c.IsEmpty)
				{
					return this.c;
				}
				if (this.Q() != null)
				{
					return this.Q().ControlDarkColor;
				}
				return SystemColors.ControlDark;
			}
			set
			{
				if (value != this.c)
				{
					this.c = value;
					this.K();
					base.Invalidate();
				}
			}
		}

		// Token: 0x060000AB RID: 171 RVA: 0x00006469 File Offset: 0x00004669
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetFlatBorderColor()
		{
			this.FlatBorderColor = Color.Empty;
		}

		// Token: 0x060000AC RID: 172 RVA: 0x00006476 File Offset: 0x00004676
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeFlatBorderColor()
		{
			return !this.c.IsEmpty;
		}

		// Token: 0x060000AD RID: 173 RVA: 0x00006486 File Offset: 0x00004686
		private Pen J()
		{
			if (this.a == null)
			{
				this.a = new Pen(this.FlatBorderColor);
			}
			return this.a;
		}

		// Token: 0x060000AE RID: 174 RVA: 0x000064A7 File Offset: 0x000046A7
		private void K()
		{
			if (this.a != null)
			{
				this.a.Dispose();
				this.a = null;
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x060000AF RID: 175 RVA: 0x000064C3 File Offset: 0x000046C3
		[Category("Appearance")]
		[Description("Represents the style used to draw the buttons in the CalendarCombo and drop-down Calendar controls.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public ControlStyle ButtonsStyle
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x060000B0 RID: 176 RVA: 0x000064CB File Offset: 0x000046CB
		// (set) Token: 0x060000B1 RID: 177 RVA: 0x000064ED File Offset: 0x000046ED
		[Editor(typeof(FlagsEnumEditor), typeof(UITypeEditor))]
		[Description("Specifies which parts of the CalendarCombo will be drawn using Windows XP Visual Styles.")]
		[Category("Appearance")]
		[TypeConverter(typeof(FlagsEnumConverter))]
		public ThemedArea ThemedAreas
		{
			get
			{
				if (this.Q() == null)
				{
					return this.a;
				}
				if (this.Q().UseThemes)
				{
					return ThemedArea.All;
				}
				return ThemedArea.None;
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
					this.a.a(this.a(ThemedArea.DropDownCalendar));
					this.r();
				}
			}
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x00006518 File Offset: 0x00004718
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeThemedAreas()
		{
			return this.a != ThemedArea.All;
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x00006527 File Offset: 0x00004727
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetThemedAreas()
		{
			this.ThemedAreas = ThemedArea.All;
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x00006531 File Offset: 0x00004731
		internal bool a(ThemedArea A_1)
		{
			return this.VisualStyle == VisualStyle.Office2007 || (this.g && (this.ThemedAreas & A_1) != ThemedArea.None);
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x060000B5 RID: 181 RVA: 0x00006556 File Offset: 0x00004756
		// (set) Token: 0x060000B6 RID: 182 RVA: 0x0000655E File Offset: 0x0000475E
		[DefaultValue(true)]
		[Category("Behavior")]
		[Description("Indicates whether the Value property has been set with a valid date-time value and the displayed value is able to be updated.")]
		[Bindable(BindableSupport.Yes)]
		public bool Checked
		{
			get
			{
				return this.n;
			}
			set
			{
				if (this.n != value)
				{
					this.n = value;
					if (value)
					{
						this.B();
					}
					else
					{
						this.a(null);
					}
					base.Invalidate();
					this.OnCheckedChanged(EventArgs.Empty);
				}
			}
		}

		// Token: 0x14000001 RID: 1
		// (add) Token: 0x060000B7 RID: 183 RVA: 0x00006593 File Offset: 0x00004793
		// (remove) Token: 0x060000B8 RID: 184 RVA: 0x000065AC File Offset: 0x000047AC
		[Description("Event fired when the Checked property changes")]
		public event EventHandler CheckedChanged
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

		// Token: 0x060000B9 RID: 185 RVA: 0x000065C5 File Offset: 0x000047C5
		protected virtual void OnCheckedChanged(EventArgs e)
		{
			if (this.a != null)
			{
				this.a(this, e);
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x060000BA RID: 186 RVA: 0x000065DC File Offset: 0x000047DC
		// (set) Token: 0x060000BB RID: 187 RVA: 0x000065E4 File Offset: 0x000047E4
		[Description("Indicates whether a check box is displayed to the left of the selected date.")]
		[Category("Appearance")]
		[DefaultValue(false)]
		public bool ShowCheckBox
		{
			get
			{
				return this.o;
			}
			set
			{
				if (this.o != value)
				{
					this.o = value;
					this.r();
				}
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x060000BC RID: 188 RVA: 0x000065FC File Offset: 0x000047FC
		// (set) Token: 0x060000BD RID: 189 RVA: 0x00006604 File Offset: 0x00004804
		[Description("Indicates whether the CalendarCombo control can accept null values.")]
		[Category("Behavior")]
		[DefaultValue(false)]
		public bool Nullable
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
					this.a.i(value);
				}
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x060000BE RID: 190 RVA: 0x00006622 File Offset: 0x00004822
		// (set) Token: 0x060000BF RID: 191 RVA: 0x0000662A File Offset: 0x0000482A
		[DefaultValue(1)]
		[Description("Spcefies the number of columns for the DropDownCalendar")]
		[Category("Appearance")]
		public int DropDownColumns
		{
			get
			{
				return this.c;
			}
			set
			{
				if (value < 0)
				{
					throw new InvalidOperationException();
				}
				this.c = value;
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x060000C0 RID: 192 RVA: 0x0000663D File Offset: 0x0000483D
		// (set) Token: 0x060000C1 RID: 193 RVA: 0x00006645 File Offset: 0x00004845
		[Category("Appearance")]
		[DefaultValue(1)]
		[Description("Spcefies the number of rows for the DropDownCalendar")]
		public int DropDownRows
		{
			get
			{
				return this.d;
			}
			set
			{
				if (value < 0)
				{
					throw new InvalidOperationException();
				}
				this.d = value;
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x060000C2 RID: 194 RVA: 0x00006658 File Offset: 0x00004858
		// (set) Token: 0x060000C3 RID: 195 RVA: 0x000066A8 File Offset: 0x000048A8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[DefaultValue("")]
		public override string Text
		{
			get
			{
				if (this.a != null)
				{
					return this.a.Text;
				}
				if (this.d)
				{
					return global::a.a("");
				}
				return this.a.ToString(this.k(), Application.CurrentCulture.DateTimeFormat);
			}
			set
			{
				if (value == global::a.a(""))
				{
					this.d = true;
					base.Invalidate();
					return;
				}
				try
				{
					this.BindableValue = DateTime.ParseExact(value, this.k(), Application.CurrentCulture.DateTimeFormat);
				}
				catch
				{
					this.BindableValue = DateTime.Parse(value);
				}
			}
		}

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x060000C4 RID: 196 RVA: 0x0000671C File Offset: 0x0000491C
		// (remove) Token: 0x060000C5 RID: 197 RVA: 0x00006735 File Offset: 0x00004935
		[Description("Event fired when the BindableValue property changes")]
		public event EventHandler BindableValueChanged
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				this.b = (EventHandler)Delegate.Combine(this.b, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				this.b = (EventHandler)Delegate.Remove(this.b, value);
			}
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x0000674E File Offset: 0x0000494E
		protected virtual void OnBindableValueChanged(EventArgs e)
		{
			if (this.b != null)
			{
				this.b(this, e);
			}
		}

		// Token: 0x14000003 RID: 3
		// (add) Token: 0x060000C7 RID: 199 RVA: 0x00006765 File Offset: 0x00004965
		// (remove) Token: 0x060000C8 RID: 200 RVA: 0x00006778 File Offset: 0x00004978
		[Description("Event fired when the Text in the control changes and before setting the value")]
		public event ParseEventHandler Parse
		{
			add
			{
				base.Events.AddHandler(CalendarCombo.d, value);
			}
			remove
			{
				base.Events.AddHandler(CalendarCombo.d, value);
			}
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x0000678C File Offset: 0x0000498C
		protected virtual void OnParse(ParseEventArgs e)
		{
			ParseEventHandler parseEventHandler = base.Events[CalendarCombo.d] as ParseEventHandler;
			if (parseEventHandler != null)
			{
				parseEventHandler(this, e);
			}
		}

		// Token: 0x14000004 RID: 4
		// (add) Token: 0x060000CA RID: 202 RVA: 0x000067BA File Offset: 0x000049BA
		// (remove) Token: 0x060000CB RID: 203 RVA: 0x000067D3 File Offset: 0x000049D3
		[Description("Event fired when the TodayButton is clicked.")]
		public event EventHandler TodayButtonClick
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

		// Token: 0x060000CC RID: 204 RVA: 0x000067EC File Offset: 0x000049EC
		protected virtual void OnTodayButtonClick(EventArgs e)
		{
			if (this.c != null)
			{
				this.c(this, e);
			}
		}

		// Token: 0x14000005 RID: 5
		// (add) Token: 0x060000CD RID: 205 RVA: 0x00006803 File Offset: 0x00004A03
		// (remove) Token: 0x060000CE RID: 206 RVA: 0x0000681C File Offset: 0x00004A1C
		[Description("Event fired when the ReadOnly property has changed.")]
		public event EventHandler ReadOnlyChanged
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				this.d = (EventHandler)Delegate.Combine(this.d, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				this.d = (EventHandler)Delegate.Remove(this.d, value);
			}
		}

		// Token: 0x060000CF RID: 207 RVA: 0x00006835 File Offset: 0x00004A35
		protected virtual void OnReadOnlyChanged(EventArgs e)
		{
			if (this.d != null)
			{
				this.d(this, e);
			}
		}

		// Token: 0x14000006 RID: 6
		// (add) Token: 0x060000D0 RID: 208 RVA: 0x0000684C File Offset: 0x00004A4C
		// (remove) Token: 0x060000D1 RID: 209 RVA: 0x00006865 File Offset: 0x00004A65
		[Description("Event fired when the NoneButton is clicked.")]
		public event EventHandler NoneButtonClick
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				this.e = (EventHandler)Delegate.Combine(this.e, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				this.e = (EventHandler)Delegate.Remove(this.e, value);
			}
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x0000687E File Offset: 0x00004A7E
		protected virtual void OnNoneButtonClick(EventArgs e)
		{
			if (this.e != null)
			{
				this.e(this, e);
			}
		}

		// Token: 0x14000007 RID: 7
		// (add) Token: 0x060000D3 RID: 211 RVA: 0x00006895 File Offset: 0x00004A95
		// (remove) Token: 0x060000D4 RID: 212 RVA: 0x000068AE File Offset: 0x00004AAE
		[Description("Event fired when the Value property changes")]
		public event EventHandler ValueChanged
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				this.f = (EventHandler)Delegate.Combine(this.f, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				this.f = (EventHandler)Delegate.Remove(this.f, value);
			}
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x000068C7 File Offset: 0x00004AC7
		protected virtual void OnValueChanged(EventArgs e)
		{
			if (this.f != null)
			{
				this.f(this, e);
			}
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x000068DE File Offset: 0x00004ADE
		protected override void OnSystemColorsChanged(EventArgs e)
		{
			base.OnSystemColorsChanged(e);
			this.L();
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x000068ED File Offset: 0x00004AED
		private void L()
		{
			this.DropDownCalendar.i();
			this.a.c();
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x00006908 File Offset: 0x00004B08
		private void d(bool A_1)
		{
			if (!base.Visible)
			{
				return;
			}
			Rectangle clientRectangle = base.ClientRectangle;
			clientRectangle.Location = base.PointToScreen(clientRectangle.Location);
			if (this.BindableValue != DBNull.Value && JNSN.a(this.BindableValue, this.NullValue, null, Application.CurrentCulture) != 0)
			{
				try
				{
					this.a.h(false);
					this.a.e(this.Value);
					goto IL_88;
				}
				catch
				{
					goto IL_88;
				}
			}
			this.a.e(DateTime.Today);
			this.a.h(true);
			IL_88:
			if (!this.IsNullDate)
			{
				this.a.FirstMonth = this.Value;
			}
			else
			{
				this.a.FirstMonth = DateTime.Today;
			}
			CancelEventArgs cancelEventArgs = new CancelEventArgs();
			this.OnDroppingDown(cancelEventArgs);
			if (cancelEventArgs.Cancel)
			{
				return;
			}
			this.q = true;
			this.OnDropDown(EventArgs.Empty);
			this.a.a(clientRectangle, this, this.c, this.d);
			JNSN.a(this.a, A_1);
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x00006A28 File Offset: 0x00004C28
		internal void M()
		{
			this.OnTodayButtonClick(EventArgs.Empty);
		}

		// Token: 0x060000DA RID: 218 RVA: 0x00006A35 File Offset: 0x00004C35
		internal void N()
		{
			this.OnNoneButtonClick(EventArgs.Empty);
		}

		// Token: 0x14000008 RID: 8
		// (add) Token: 0x060000DB RID: 219 RVA: 0x00006A42 File Offset: 0x00004C42
		// (remove) Token: 0x060000DC RID: 220 RVA: 0x00006A5B File Offset: 0x00004C5B
		[Description("Event fired when the drop-down Calendar is shown.")]
		public event EventHandler DropDown
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				this.g = (EventHandler)Delegate.Combine(this.g, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				this.g = (EventHandler)Delegate.Remove(this.g, value);
			}
		}

		// Token: 0x060000DD RID: 221 RVA: 0x00006A74 File Offset: 0x00004C74
		protected virtual void OnDropDown(EventArgs e)
		{
			if (this.g != null)
			{
				this.g(this, e);
			}
		}

		// Token: 0x14000009 RID: 9
		// (add) Token: 0x060000DE RID: 222 RVA: 0x00006A8B File Offset: 0x00004C8B
		// (remove) Token: 0x060000DF RID: 223 RVA: 0x00006A9E File Offset: 0x00004C9E
		[Description("Event fired when the DropDownCalendar is about to be displayed.")]
		public event CancelEventHandler DroppingDown
		{
			add
			{
				base.Events.AddHandler(CalendarCombo.e, value);
			}
			remove
			{
				base.Events.RemoveHandler(CalendarCombo.e, value);
			}
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x00006AB4 File Offset: 0x00004CB4
		protected virtual void OnDroppingDown(CancelEventArgs e)
		{
			CancelEventHandler cancelEventHandler = base.Events[CalendarCombo.e] as CancelEventHandler;
			if (cancelEventHandler != null)
			{
				cancelEventHandler(this, e);
			}
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x00006AE2 File Offset: 0x00004CE2
		void JNSF.OnDropListHide(bool cancel)
		{
			this.e(cancel);
		}

		// Token: 0x1400000A RID: 10
		// (add) Token: 0x060000E2 RID: 226 RVA: 0x00006AEB File Offset: 0x00004CEB
		// (remove) Token: 0x060000E3 RID: 227 RVA: 0x00006AFE File Offset: 0x00004CFE
		[Description("Event fired when the drop-down calendar is dismissed and disappears.")]
		public event EventHandler CloseUp
		{
			add
			{
				base.Events.AddHandler(CalendarCombo.f, value);
			}
			remove
			{
				base.Events.RemoveHandler(CalendarCombo.f, value);
			}
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x00006B14 File Offset: 0x00004D14
		protected virtual void OnCloseUp(EventArgs e)
		{
			EventHandler eventHandler = base.Events[CalendarCombo.f] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x060000E5 RID: 229 RVA: 0x00006B42 File Offset: 0x00004D42
		// (set) Token: 0x060000E6 RID: 230 RVA: 0x00006B4A File Offset: 0x00004D4A
		[DefaultValue(false)]
		[Browsable(false)]
		public bool DroppedDown
		{
			get
			{
				return this.q;
			}
			set
			{
				if (this.q != value)
				{
					this.q = value;
					if (this.a != null)
					{
						this.a.a(value);
					}
					if (value)
					{
						this.d(true);
						return;
					}
					this.e(true);
				}
			}
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x00006B84 File Offset: 0x00004D84
		private void e(bool A_1)
		{
			if (this.a != null)
			{
				this.a.f(A_1);
			}
			if (this.DroppedDown)
			{
				this.q = false;
				if (this.a != null)
				{
					this.a.a(false);
				}
			}
			this.a(null);
			if (!A_1)
			{
				int hour = 0;
				int minute = 0;
				int second = 0;
				bool isNullDate = this.IsNullDate;
				if (this.IsNullDate != this.a.H())
				{
					DateTime d = new DateTime(this.a.v().Year, this.a.v().Month, this.a.v().Day, hour, minute, second);
					if (this.Value != d)
					{
						this.d = this.a.H();
					}
					else
					{
						this.IsNullDate = this.a.H();
					}
				}
				if (!this.d)
				{
					if (!isNullDate)
					{
						hour = this.a.Hour;
						minute = this.a.Minute;
						second = this.a.Second;
					}
					this.Value = new DateTime(this.a.v().Year, this.a.v().Month, this.a.v().Day, hour, minute, second);
				}
				if (this.a != null)
				{
					this.a.SelectAll();
				}
			}
			this.OnCloseUp(EventArgs.Empty);
			base.Invalidate();
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x00006D0C File Offset: 0x00004F0C
		[UIPermission(SecurityAction.Assert, Window = UIPermissionWindow.AllWindows)]
		protected override bool ProcessDialogKey(Keys keyData)
		{
			if (this.q)
			{
				if (this.a.a(keyData))
				{
					return true;
				}
			}
			else
			{
				if (keyData <= Keys.F4)
				{
					if (keyData != Keys.Return)
					{
						if (keyData != Keys.Escape)
						{
							if (keyData != Keys.F4)
							{
								goto IL_22B;
							}
						}
						else
						{
							if (this.q)
							{
								this.e(false);
								return true;
							}
							goto IL_22B;
						}
					}
					else
					{
						if (this.a != null && this.a == EditStyle.Free)
						{
							this.j();
							this.h();
							goto IL_22B;
						}
						if (this.a == MaskedValidation.OnLeave)
						{
							this.i();
							goto IL_22B;
						}
						goto IL_22B;
					}
				}
				else
				{
					if (keyData == (Keys)131139)
					{
						if (this.BindableValue != DBNull.Value)
						{
							IDataObject dataObject = new DataObject();
							dataObject.SetData(typeof(DateTime), this.a);
							dataObject.SetData(typeof(string), this.a.ToString(this.k(), Application.CurrentCulture));
							Clipboard.SetDataObject(dataObject);
						}
						return true;
					}
					switch (keyData)
					{
					case (Keys)131158:
					{
						IDataObject dataObject2 = Clipboard.GetDataObject();
						if (dataObject2 != null)
						{
							if (dataObject2.GetDataPresent(typeof(DateTime)))
							{
								this.Value = (DateTime)dataObject2.GetData(typeof(DateTime));
								return true;
							}
							if (dataObject2.GetDataPresent(typeof(string)))
							{
								string text = (string)dataObject2.GetData(typeof(string));
								try
								{
									this.Value = DateTime.Parse(text, Application.CurrentCulture.DateTimeFormat);
								}
								catch
								{
								}
							}
						}
						return true;
					}
					case (Keys)131159:
						goto IL_22B;
					case (Keys)131160:
						if (this.BindableValue != DBNull.Value)
						{
							IDataObject dataObject3 = new DataObject();
							dataObject3.SetData(typeof(DateTime), this.a);
							dataObject3.SetData(typeof(string), this.a.ToString(this.k(), Application.CurrentCulture));
							Clipboard.SetDataObject(dataObject3);
							this.BindableValue = DBNull.Value;
						}
						return true;
					default:
						if (keyData != (Keys.Back | Keys.Space | Keys.Alt))
						{
							goto IL_22B;
						}
						break;
					}
				}
				if (this.ShowDropDown && !this.ReadOnly)
				{
					if (this.q)
					{
						this.e(false);
					}
					else
					{
						this.d(true);
					}
					return true;
				}
			}
			IL_22B:
			return base.ProcessDialogKey(keyData);
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060000E9 RID: 233 RVA: 0x00006F5C File Offset: 0x0000515C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Editor(typeof(DropDownEditor), typeof(UITypeEditor))]
		[Description("The drop-down Calendar control associated with this CalendarCombo control.")]
		public Calendar DropDownCalendar
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060000EA RID: 234 RVA: 0x00006F64 File Offset: 0x00005164
		// (set) Token: 0x060000EB RID: 235 RVA: 0x00006F71 File Offset: 0x00005171
		[Category("Appearance")]
		[Localizable(true)]
		[DefaultValue("Today")]
		[Description("The text displayed in the Today button.")]
		public string TodayButtonText
		{
			get
			{
				return this.a.D();
			}
			set
			{
				this.a.a(value);
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x060000EC RID: 236 RVA: 0x00006F7F File Offset: 0x0000517F
		// (set) Token: 0x060000ED RID: 237 RVA: 0x00006F8C File Offset: 0x0000518C
		[DefaultValue("None")]
		[Localizable(true)]
		[Description("The text displayed in the Null button.")]
		[Category("Appearance")]
		public string NullButtonText
		{
			get
			{
				return this.a.E();
			}
			set
			{
				this.a.b(value);
			}
		}

		// Token: 0x060000EE RID: 238 RVA: 0x00006F9A File Offset: 0x0000519A
		internal bool O()
		{
			return this.VisualStyle == VisualStyle.Office2003 || this.VisualStyle == VisualStyle.VS2005 || this.VisualStyle == VisualStyle.Office2007;
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x060000EF RID: 239 RVA: 0x00006FBC File Offset: 0x000051BC
		// (set) Token: 0x060000F0 RID: 240 RVA: 0x00007008 File Offset: 0x00005208
		[DefaultValue(VisualStyle.Standard)]
		[Category("Appearance")]
		[Description("Specifies the the appearance for the control.")]
		public VisualStyle VisualStyle
		{
			get
			{
				if (this.Q() == null)
				{
					return this.a;
				}
				if (this.Q().VisualStyle == Janus.Windows.Common.VisualStyle.Standard)
				{
					return VisualStyle.Standard;
				}
				if (this.Q().VisualStyle == Janus.Windows.Common.VisualStyle.VS2005)
				{
					return VisualStyle.VS2005;
				}
				if (this.Q().VisualStyle == Janus.Windows.Common.VisualStyle.Office2007)
				{
					return VisualStyle.Office2007;
				}
				return VisualStyle.Office2003;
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
					this.DropDownCalendar.VisualStyle = value;
					this.a.a(value);
					this.r();
				}
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060000F1 RID: 241 RVA: 0x00007066 File Offset: 0x00005266
		// (set) Token: 0x060000F2 RID: 242 RVA: 0x00007088 File Offset: 0x00005288
		[Description("Specifies the color scheme used when VisualStyle of the control is Office2007.")]
		[Localizable(false)]
		[DefaultValue(Office2007ColorScheme.Default)]
		public Office2007ColorScheme Office2007ColorScheme
		{
			get
			{
				if (this.a != null)
				{
					return JNSN.a(this.a.Office2007ColorScheme);
				}
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(Office2007ColorScheme), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value != this.a)
				{
					this.a = value;
					this.a = null;
					this.DropDownCalendar.Office2007ColorScheme = value;
					this.r();
				}
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060000F3 RID: 243 RVA: 0x000070DB File Offset: 0x000052DB
		// (set) Token: 0x060000F4 RID: 244 RVA: 0x000070F7 File Offset: 0x000052F7
		[Description("Represents the base color used to paint the control when the Office2007ColorScheme property is set to Custom.")]
		public Color Office2007CustomColor
		{
			get
			{
				if (this.Q() != null)
				{
					return this.Q().Office2007CustomColor;
				}
				return this.d;
			}
			set
			{
				if (this.d != value)
				{
					this.d = value;
					this.DropDownCalendar.Office2007CustomColor = value;
					this.a = null;
					base.Invalidate();
				}
			}
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x00007127 File Offset: 0x00005327
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeOffice2007CustomColor()
		{
			return !this.d.IsEmpty;
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x00007137 File Offset: 0x00005337
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetOffice2007CustomColor()
		{
			this.Office2007CustomColor = Color.Empty;
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x00007144 File Offset: 0x00005344
		internal Office2007ControlRenderer P()
		{
			if (this.a == null)
			{
				this.a = Office2007SchemeInformation.GetControlRenderer(JNSN.a(this.Office2007ColorScheme), this.Office2007CustomColor);
			}
			return this.a;
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x00007170 File Offset: 0x00005370
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeVisualStyle()
		{
			return this.a != VisualStyle.Standard;
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x0000717E File Offset: 0x0000537E
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetVisualStyle()
		{
			this.VisualStyle = VisualStyle.Standard;
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060000FA RID: 250 RVA: 0x00007187 File Offset: 0x00005387
		// (set) Token: 0x060000FB RID: 251 RVA: 0x00007190 File Offset: 0x00005390
		[Category("Appearance")]
		[Description("Represents the VisualStyleManager that defines the appearance of the control.")]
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
					this.R();
				}
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060000FC RID: 252 RVA: 0x000071F1 File Offset: 0x000053F1
		// (set) Token: 0x060000FD RID: 253 RVA: 0x000071F9 File Offset: 0x000053F9
		[Description("Indicates the name of the ColorScheme in the VisualStyleManager that defines the appearance of the control.")]
		[TypeConverter(typeof(ColorSchemeConverter))]
		[Editor(typeof(ColorSchemeEditor), typeof(UITypeEditor))]
		[DefaultValue(null)]
		[Category("Appearance")]
		public string ColorScheme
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
					this.R();
				}
			}
		}

		// Token: 0x060000FE RID: 254 RVA: 0x00007216 File Offset: 0x00005416
		internal JanusColorScheme Q()
		{
			return this.a;
		}

		// Token: 0x060000FF RID: 255 RVA: 0x0000721E File Offset: 0x0000541E
		internal void a(JanusColorScheme A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06000100 RID: 256 RVA: 0x00007227 File Offset: 0x00005427
		private void R()
		{
			this.a(this.S());
			if (this.a != null)
			{
				this.a.f();
			}
			if (this.a != null)
			{
				this.a.a(this.Q());
			}
			this.r();
		}

		// Token: 0x06000101 RID: 257 RVA: 0x00007267 File Offset: 0x00005467
		internal JanusColorScheme S()
		{
			if (this.a != null)
			{
				return this.a.ColorSchemes[this.b];
			}
			return null;
		}

		// Token: 0x06000102 RID: 258 RVA: 0x00007289 File Offset: 0x00005489
		private void a(object A_1, ColorSchemeChangedEventArgs A_2)
		{
			this.a = null;
			if (A_2.ColorScheme == null || A_2.ColorScheme == this.S())
			{
				this.R();
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x06000103 RID: 259 RVA: 0x000072AE File Offset: 0x000054AE
		// (set) Token: 0x06000104 RID: 260 RVA: 0x000072BB File Offset: 0x000054BB
		[DefaultValue(1)]
		[Description("Indicates the number of years to increase/decrease when the user clicks on the up-down buttons.")]
		[Category("Behavior")]
		public int YearIncrement
		{
			get
			{
				return this.a.a;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentOutOfRangeException();
				}
				this.a.a = value;
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x06000105 RID: 261 RVA: 0x000072D3 File Offset: 0x000054D3
		// (set) Token: 0x06000106 RID: 262 RVA: 0x000072E0 File Offset: 0x000054E0
		[DefaultValue(1)]
		[Description("Indicates the number of months to increase/decrease when the user clicks on the up-down buttons.")]
		[Category("Behavior")]
		public int MonthIncrement
		{
			get
			{
				return this.a.b;
			}
			set
			{
				if (value < 0 || value > 11)
				{
					throw new ArgumentOutOfRangeException();
				}
				this.a.b = value;
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000107 RID: 263 RVA: 0x000072FD File Offset: 0x000054FD
		// (set) Token: 0x06000108 RID: 264 RVA: 0x0000730A File Offset: 0x0000550A
		[Description("Indicates the number of days to increase/decrease when the user clicks on the up-down buttons.")]
		[Category("Behavior")]
		[DefaultValue(1)]
		public int DayIncrement
		{
			get
			{
				return this.a.c;
			}
			set
			{
				if (value < 0 || value > 30)
				{
					throw new ArgumentOutOfRangeException();
				}
				this.a.c = value;
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000109 RID: 265 RVA: 0x00007327 File Offset: 0x00005527
		// (set) Token: 0x0600010A RID: 266 RVA: 0x00007334 File Offset: 0x00005534
		[Description("Indicates the number of hours to increase/decrease when the user clicks on the up-down buttons.")]
		[Category("Behavior")]
		[DefaultValue(1)]
		public int HourIncrement
		{
			get
			{
				return this.a.d;
			}
			set
			{
				if (value < 0 || value > 12)
				{
					throw new ArgumentOutOfRangeException();
				}
				this.a.d = value;
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x0600010B RID: 267 RVA: 0x00007351 File Offset: 0x00005551
		// (set) Token: 0x0600010C RID: 268 RVA: 0x0000735E File Offset: 0x0000555E
		[Description("Indicates the number of minutes to increase/decrease when the user clicks on the up-down buttons.")]
		[DefaultValue(5)]
		[Category("Behavior")]
		public int MinuteIncrement
		{
			get
			{
				return this.a.e;
			}
			set
			{
				if (value < 0 || value > 60)
				{
					throw new ArgumentOutOfRangeException();
				}
				this.a.e = value;
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x0600010D RID: 269 RVA: 0x0000737B File Offset: 0x0000557B
		// (set) Token: 0x0600010E RID: 270 RVA: 0x00007388 File Offset: 0x00005588
		[Category("Behavior")]
		[DefaultValue(5)]
		[Description("Indicates the number of seconds to increase/decrease when the user clicks on the up-down buttons.")]
		public int SecondIncrement
		{
			get
			{
				return this.a.f;
			}
			set
			{
				if (value < 0 || value > 60)
				{
					throw new ArgumentOutOfRangeException();
				}
				this.a.f = value;
			}
		}

		// Token: 0x0600010F RID: 271 RVA: 0x000073A5 File Offset: 0x000055A5
		protected override void OnMouseWheel(MouseEventArgs e)
		{
			base.OnMouseWheel(e);
			this.a(e.Delta);
		}

		// Token: 0x06000110 RID: 272 RVA: 0x000073BC File Offset: 0x000055BC
		private void a(int A_1)
		{
			if (!this.q)
			{
				if (!this.ReadOnly && this.a != null)
				{
					if (A_1 < 0)
					{
						this.Value = this.a.b(this.a, this.a, this.MinDate);
						return;
					}
					this.Value = this.a.a(this.a, this.a, this.MaxDate);
				}
				return;
			}
			if (A_1 < 0)
			{
				this.a.FirstMonth = this.a.FirstMonth.AddMonths(1);
				return;
			}
			this.a.FirstMonth = this.a.FirstMonth.AddMonths(-1);
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000111 RID: 273 RVA: 0x00007470 File Offset: 0x00005670
		// (set) Token: 0x06000112 RID: 274 RVA: 0x0000747D File Offset: 0x0000567D
		[DefaultValue(true)]
		[Description("Indicates whether the today button is showed.")]
		[Category("Appearance")]
		public bool ShowTodayButton
		{
			get
			{
				return this.a.K();
			}
			set
			{
				this.a.k(value);
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x06000113 RID: 275 RVA: 0x0000748B File Offset: 0x0000568B
		// (set) Token: 0x06000114 RID: 276 RVA: 0x00007498 File Offset: 0x00005698
		[Description("Indicates whether the null button is showed.")]
		[Category("Appearance")]
		[DefaultValue(false)]
		public bool ShowNullButton
		{
			get
			{
				return this.a.J();
			}
			set
			{
				this.a.j(value);
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x06000115 RID: 277 RVA: 0x000074A6 File Offset: 0x000056A6
		// (set) Token: 0x06000116 RID: 278 RVA: 0x000074AE File Offset: 0x000056AE
		[Description("Specifies the edition style for the control.")]
		[Category("Behavior")]
		[DefaultValue(EditStyle.Masked)]
		public EditStyle EditStyle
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
					this.T();
				}
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x06000117 RID: 279 RVA: 0x000074C6 File Offset: 0x000056C6
		// (set) Token: 0x06000118 RID: 280 RVA: 0x000074CE File Offset: 0x000056CE
		[Category("Behavior")]
		[DefaultValue(MaskedValidation.OnChange)]
		[Description("Indicates when the control should validate the date in the control")]
		public MaskedValidation MaskedValidation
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
					this.t();
				}
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000119 RID: 281 RVA: 0x000074E6 File Offset: 0x000056E6
		[Browsable(false)]
		public TextBox TextBox
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x0600011A RID: 282 RVA: 0x000074EE File Offset: 0x000056EE
		// (set) Token: 0x0600011B RID: 283 RVA: 0x000074F6 File Offset: 0x000056F6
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

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x0600011C RID: 284 RVA: 0x00007513 File Offset: 0x00005713
		// (set) Token: 0x0600011D RID: 285 RVA: 0x0000751B File Offset: 0x0000571B
		[Description("Indicates whether the contents of the control can be changed.")]
		[DefaultValue(false)]
		[Category("Behavior")]
		public bool ReadOnly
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
					if (this.a != null)
					{
						this.a.ReadOnly = value;
					}
					this.OnReadOnlyChanged(EventArgs.Empty);
				}
			}
		}

		// Token: 0x0600011E RID: 286 RVA: 0x0000754C File Offset: 0x0000574C
		private void T()
		{
			if (this.a == EditStyle.Masked)
			{
				this.U();
				return;
			}
			this.V();
		}

		// Token: 0x0600011F RID: 287 RVA: 0x00007564 File Offset: 0x00005764
		private void U()
		{
			if (this.a != null)
			{
				this.X();
				if (this.a.ContainsFocus)
				{
					TextBox textBox = this.a;
					this.a = null;
					JNSN.a(this);
					textBox.Dispose();
				}
				else
				{
					this.a.Dispose();
					this.a = null;
				}
				base.ContextMenuStrip = this.a;
			}
		}

		// Token: 0x06000120 RID: 288 RVA: 0x000075C8 File Offset: 0x000057C8
		private void V()
		{
			if (this.a == null)
			{
				this.a = new TextBox();
				if (!this.a && this.a.ContextMenu == this.a())
				{
					this.a.ContextMenu = null;
				}
				else
				{
					this.a.ContextMenu = this.a();
				}
				this.a.Width = 0;
				this.a.Visible = (!base.DesignMode && base.Enabled);
				this.a.BackColor = this.d();
				this.a.ForeColor = this.e();
				this.a.ReadOnly = this.r;
				this.a.BorderStyle = System.Windows.Forms.BorderStyle.None;
				base.ContextMenuStrip = null;
				this.a.ContextMenuStrip = this.a;
				this.h();
				this.W();
				base.Controls.Add(this.a);
				this.r();
			}
		}

		// Token: 0x06000121 RID: 289 RVA: 0x000076C8 File Offset: 0x000058C8
		private void W()
		{
			this.a.GotFocus += this.g;
			this.a.LostFocus += this.h;
			this.a.KeyDown += this.a;
			this.a.KeyUp += this.b;
			this.a.KeyPress += this.a;
			this.a.MouseDown += this.a;
			this.a.MouseUp += this.b;
			this.a.MouseMove += this.c;
			this.a.TextChanged += this.f;
			this.a.Click += this.d;
			this.a.DoubleClick += this.e;
		}

		// Token: 0x06000122 RID: 290 RVA: 0x000077D4 File Offset: 0x000059D4
		private void X()
		{
			this.a.GotFocus -= this.g;
			this.a.LostFocus -= this.h;
			this.a.KeyDown -= this.a;
			this.a.KeyUp -= this.b;
			this.a.KeyPress -= this.a;
			this.a.MouseDown -= this.a;
			this.a.MouseUp -= this.b;
			this.a.MouseMove -= this.c;
			this.a.TextChanged -= this.f;
		}

		// Token: 0x06000123 RID: 291 RVA: 0x000078B0 File Offset: 0x00005AB0
		private void d(object A_1, EventArgs A_2)
		{
			base.OnClick(A_2);
		}

		// Token: 0x06000124 RID: 292 RVA: 0x000078B9 File Offset: 0x00005AB9
		private void e(object A_1, EventArgs A_2)
		{
			base.OnDoubleClick(A_2);
		}

		// Token: 0x06000125 RID: 293 RVA: 0x000078C2 File Offset: 0x00005AC2
		private void f(object A_1, EventArgs A_2)
		{
			this.s = true;
			this.OnTextChanged(A_2);
			this.s = false;
		}

		// Token: 0x06000126 RID: 294 RVA: 0x000078DC File Offset: 0x00005ADC
		private void a(object A_1, KeyEventArgs A_2)
		{
			this.s = true;
			this.OnKeyDown(A_2);
			if (!A_2.Handled && this.q && this.a.a(A_2.KeyData))
			{
				A_2.Handled = true;
			}
			this.s = false;
		}

		// Token: 0x06000127 RID: 295 RVA: 0x00007928 File Offset: 0x00005B28
		private void b(object A_1, KeyEventArgs A_2)
		{
			this.s = true;
			this.OnKeyUp(A_2);
			this.s = false;
		}

		// Token: 0x06000128 RID: 296 RVA: 0x0000793F File Offset: 0x00005B3F
		private void a(object A_1, KeyPressEventArgs A_2)
		{
			this.s = true;
			this.OnKeyPress(A_2);
			this.s = false;
		}

		// Token: 0x06000129 RID: 297 RVA: 0x00007958 File Offset: 0x00005B58
		private void a(object A_1, MouseEventArgs A_2)
		{
			this.s = true;
			Point point = Cursor.Position;
			point = base.PointToClient(point);
			MouseEventArgs mouseEventArgs = new MouseEventArgs(A_2.Button, A_2.Clicks, point.X, point.Y, A_2.Delta);
			this.OnMouseDown(mouseEventArgs);
			this.s = false;
		}

		// Token: 0x0600012A RID: 298 RVA: 0x000079B0 File Offset: 0x00005BB0
		private void b(object A_1, MouseEventArgs A_2)
		{
			this.s = true;
			Point point = Cursor.Position;
			point = base.PointToClient(point);
			MouseEventArgs mouseEventArgs = new MouseEventArgs(A_2.Button, A_2.Clicks, point.X, point.Y, A_2.Delta);
			this.OnMouseUp(mouseEventArgs);
			this.s = false;
		}

		// Token: 0x0600012B RID: 299 RVA: 0x00007A08 File Offset: 0x00005C08
		private void c(object A_1, MouseEventArgs A_2)
		{
			this.s = true;
			Point point = Cursor.Position;
			point = base.PointToClient(point);
			MouseEventArgs mouseEventArgs = new MouseEventArgs(A_2.Button, A_2.Clicks, point.X, point.Y, A_2.Delta);
			this.OnMouseMove(mouseEventArgs);
			this.s = false;
		}

		// Token: 0x0600012C RID: 300 RVA: 0x00007A5E File Offset: 0x00005C5E
		private void g(object A_1, EventArgs A_2)
		{
			this.a.SelectAll();
			if (!this.t)
			{
				this.OnGotFocus(A_2);
			}
		}

		// Token: 0x0600012D RID: 301 RVA: 0x00007A7A File Offset: 0x00005C7A
		private void h(object A_1, EventArgs A_2)
		{
			this.j();
			this.h();
			if (!base.ContainsFocus)
			{
				this.OnLostFocus(A_2);
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x0600012E RID: 302 RVA: 0x00007A97 File Offset: 0x00005C97
		Pen JNSI.FlatBorderPen
		{
			get
			{
				return this.J();
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x0600012F RID: 303 RVA: 0x00007A9F File Offset: 0x00005C9F
		CalendarCombo JNSI.CalendarCombo
		{
			get
			{
				return this;
			}
		}

		// Token: 0x06000130 RID: 304 RVA: 0x00007AA2 File Offset: 0x00005CA2
		void JNSI.OnControlStyleChanged()
		{
			this.r();
		}

		// Token: 0x04000002 RID: 2
		private Calendar a;

		// Token: 0x04000003 RID: 3
		private JNSO a;

		// Token: 0x04000004 RID: 4
		private JNSO b;

		// Token: 0x04000005 RID: 5
		private JNSO c;

		// Token: 0x04000006 RID: 6
		private JNSO d;

		// Token: 0x04000007 RID: 7
		private ControlStyle a;

		// Token: 0x04000008 RID: 8
		private Timer a;

		// Token: 0x04000009 RID: 9
		internal int a;

		// Token: 0x0400000A RID: 10
		private Office2007ColorScheme a;

		// Token: 0x0400000B RID: 11
		private CalendarLicenseProvider.a a;

		// Token: 0x0400000C RID: 12
		private bool a = true;

		// Token: 0x0400000D RID: 13
		private bool b;

		// Token: 0x0400000E RID: 14
		private ContextMenu a;

		// Token: 0x0400000F RID: 15
		private ContextMenuStrip a;

		// Token: 0x04000010 RID: 16
		private Color a = Color.Empty;

		// Token: 0x04000011 RID: 17
		private Color b = Color.Empty;

		// Token: 0x04000012 RID: 18
		private static readonly object a = new object();

		// Token: 0x04000013 RID: 19
		private static bool c;

		// Token: 0x04000014 RID: 20
		private object b = DBNull.Value;

		// Token: 0x04000015 RID: 21
		private object c;

		// Token: 0x04000016 RID: 22
		private bool d;

		// Token: 0x04000017 RID: 23
		private bool e = true;

		// Token: 0x04000018 RID: 24
		private bool f;

		// Token: 0x04000019 RID: 25
		private DateTime a;

		// Token: 0x0400001A RID: 26
		private bool? a;

		// Token: 0x0400001B RID: 27
		private string a = global::a.a("");

		// Token: 0x0400001C RID: 28
		private DateFormat a = DateFormat.Short;

		// Token: 0x0400001D RID: 29
		private JNST[] a;

		// Token: 0x0400001E RID: 30
		private bool g;

		// Token: 0x0400001F RID: 31
		private bool h = true;

		// Token: 0x04000020 RID: 32
		private JNSL a;

		// Token: 0x04000021 RID: 33
		private bool i = true;

		// Token: 0x04000022 RID: 34
		private bool j;

		// Token: 0x04000023 RID: 35
		private JNST a;

		// Token: 0x04000024 RID: 36
		private JNSO e;

		// Token: 0x04000025 RID: 37
		private JNSO f;

		// Token: 0x04000026 RID: 38
		private HoverMode a = HoverMode.None;

		// Token: 0x04000027 RID: 39
		private BorderStyle a = BorderStyle.SunkenLight3D;

		// Token: 0x04000028 RID: 40
		internal int b;

		// Token: 0x04000029 RID: 41
		private bool k = true;

		// Token: 0x0400002A RID: 42
		private bool l = true;

		// Token: 0x0400002B RID: 43
		private bool m;

		// Token: 0x0400002C RID: 44
		private Color c = Color.Empty;

		// Token: 0x0400002D RID: 45
		private Pen a;

		// Token: 0x0400002E RID: 46
		private ThemedArea a = ThemedArea.All;

		// Token: 0x0400002F RID: 47
		private bool n = true;

		// Token: 0x04000030 RID: 48
		private EventHandler a;

		// Token: 0x04000031 RID: 49
		private bool o;

		// Token: 0x04000032 RID: 50
		private bool p;

		// Token: 0x04000033 RID: 51
		private int c = 1;

		// Token: 0x04000034 RID: 52
		private int d = 1;

		// Token: 0x04000035 RID: 53
		private EventHandler b;

		// Token: 0x04000036 RID: 54
		private static readonly object d = new object();

		// Token: 0x04000037 RID: 55
		private EventHandler c;

		// Token: 0x04000038 RID: 56
		private EventHandler d;

		// Token: 0x04000039 RID: 57
		private EventHandler e;

		// Token: 0x0400003A RID: 58
		private EventHandler f;

		// Token: 0x0400003B RID: 59
		private EventHandler g;

		// Token: 0x0400003C RID: 60
		private static readonly object e = new object();

		// Token: 0x0400003D RID: 61
		private static readonly object f = new object();

		// Token: 0x0400003E RID: 62
		private bool q;

		// Token: 0x0400003F RID: 63
		private VisualStyle a = VisualStyle.Standard;

		// Token: 0x04000040 RID: 64
		private Color d;

		// Token: 0x04000041 RID: 65
		private Office2007ControlRenderer a;

		// Token: 0x04000042 RID: 66
		private VisualStyleManager a;

		// Token: 0x04000043 RID: 67
		private string b;

		// Token: 0x04000044 RID: 68
		private JanusColorScheme a;

		// Token: 0x04000045 RID: 69
		private JNSK a = new JNSK();

		// Token: 0x04000046 RID: 70
		private EditStyle a;

		// Token: 0x04000047 RID: 71
		private MaskedValidation a;

		// Token: 0x04000048 RID: 72
		private TextBox a;

		// Token: 0x04000049 RID: 73
		private bool r;

		// Token: 0x0400004A RID: 74
		private bool s;

		// Token: 0x0400004B RID: 75
		private bool t;
	}
}
