using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Windows.Forms;
using Janus.Windows.Common.Design;

namespace Janus.Windows.Common
{
	// Token: 0x02000003 RID: 3
	[ProvideProperty("SuperTip", typeof(Component))]
	public class JanusSuperTip : Component, IExtenderProvider
	{
		// Token: 0x06000014 RID: 20 RVA: 0x000028B4 File Offset: 0x000018B4
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.a != null)
			{
				this.a.Dispose();
				this.ClearToolTipArea();
				this.c();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000015 RID: 21 RVA: 0x000028DF File Offset: 0x000018DF
		private void a()
		{
			this.a = new Container();
		}

		// Token: 0x06000016 RID: 22 RVA: 0x000028EC File Offset: 0x000018EC
		public JanusSuperTip()
		{
			this.a();
			this.b();
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00002907 File Offset: 0x00001907
		public JanusSuperTip(IContainer container)
		{
			container.Add(this);
			this.a();
			this.b();
		}

		// Token: 0x06000018 RID: 24 RVA: 0x0000292C File Offset: 0x0000192C
		private void b()
		{
			this.a = new Hashtable();
			this.b = 2000;
			this.c = 900;
			this.a = SystemColors.Info;
			this.b = Color.FromArgb(76, 76, 76);
			this.c = Color.Empty;
			this.d = Color.Empty;
			this.a = Office2007ColorScheme.Default;
			this.e = Color.Empty;
			this.a = 210;
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000019 RID: 25 RVA: 0x000029A9 File Offset: 0x000019A9
		// (set) Token: 0x0600001A RID: 26 RVA: 0x000029B1 File Offset: 0x000019B1
		[DefaultValue(210)]
		public int BodyWidth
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

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600001B RID: 27 RVA: 0x000029BA File Offset: 0x000019BA
		// (set) Token: 0x0600001C RID: 28 RVA: 0x000029C2 File Offset: 0x000019C2
		[DefaultValue(5000)]
		public int AutoPopDelay
		{
			get
			{
				return this.b;
			}
			set
			{
				this.b = value;
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600001D RID: 29 RVA: 0x000029CB File Offset: 0x000019CB
		// (set) Token: 0x0600001E RID: 30 RVA: 0x000029D3 File Offset: 0x000019D3
		[DefaultValue(900)]
		public int InitialDelay
		{
			get
			{
				return this.c;
			}
			set
			{
				this.c = value;
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600001F RID: 31 RVA: 0x000029DC File Offset: 0x000019DC
		// (set) Token: 0x06000020 RID: 32 RVA: 0x000029E4 File Offset: 0x000019E4
		[DefaultValue(false)]
		public bool ShowAlways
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

		// Token: 0x06000021 RID: 33 RVA: 0x000029ED File Offset: 0x000019ED
		bool IExtenderProvider.CanExtend(object target)
		{
			return target is Control;
		}

		// Token: 0x06000022 RID: 34 RVA: 0x000029FA File Offset: 0x000019FA
		[Editor(typeof(SuperTipSettingsEditor), typeof(UITypeEditor))]
		[TypeConverter(typeof(SuperTipSettingsConverter))]
		[DefaultValue(null)]
		public SuperTipSettings GetSuperTip(Component component)
		{
			if (this.a.ContainsKey(component))
			{
				return this.a[component] as SuperTipSettings;
			}
			return null;
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000023 RID: 35 RVA: 0x00002A1D File Offset: 0x00001A1D
		// (set) Token: 0x06000024 RID: 36 RVA: 0x00002A25 File Offset: 0x00001A25
		public ImageList ImageList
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

		// Token: 0x06000025 RID: 37 RVA: 0x00002A30 File Offset: 0x00001A30
		public void SetSuperTip(Component component, SuperTipSettings value)
		{
			Control control = component as Control;
			if (control != null)
			{
				if (value == null)
				{
					if (this.a.ContainsKey(component))
					{
						control.MouseEnter -= this.a;
						control.MouseLeave -= this.b;
						this.a.Remove(component);
						return;
					}
				}
				else
				{
					if (this.a.ContainsKey(component))
					{
						this.a[control] = value;
						return;
					}
					this.a.Add(control, value);
					control.MouseEnter += this.a;
					control.MouseLeave += this.b;
				}
			}
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00002AD9 File Offset: 0x00001AD9
		private void a(object A_1, EventArgs A_2)
		{
			this.b(A_1 as Control);
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00002AE7 File Offset: 0x00001AE7
		private void b(object A_1, EventArgs A_2)
		{
			this.c();
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00002AEF File Offset: 0x00001AEF
		private SuperTipSettings a(Control A_1)
		{
			if (A_1 == this.b)
			{
				return this.a;
			}
			return this.GetSuperTip(A_1);
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00002B08 File Offset: 0x00001B08
		internal void b(Control A_1)
		{
			if (!this.b)
			{
				return;
			}
			if (A_1 == null)
			{
				this.c();
				return;
			}
			if (A_1 != this.a)
			{
				this.c();
				ToolTipPopUpEventArgs toolTipPopUpEventArgs = new ToolTipPopUpEventArgs(A_1, this.a(A_1));
				this.OnToolTipPopUp(toolTipPopUpEventArgs);
				if (!toolTipPopUpEventArgs.Cancel)
				{
					this.a = A_1;
					this.a = new JNSL(this, toolTipPopUpEventArgs.ToolTipSettings);
					this.a.b(A_1);
					return;
				}
				this.a = null;
			}
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00002B81 File Offset: 0x00001B81
		internal void c()
		{
			if (this.a != null)
			{
				this.a.p();
				this.a = null;
			}
			this.a = null;
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00002BA4 File Offset: 0x00001BA4
		internal Font d()
		{
			if (this.b != null)
			{
				return this.b;
			}
			return new Font(this.f(), FontStyle.Bold);
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00002BC1 File Offset: 0x00001BC1
		internal Font e()
		{
			if (this.c != null)
			{
				return this.c;
			}
			return new Font(this.f(), FontStyle.Bold);
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00002BDE File Offset: 0x00001BDE
		internal Font f()
		{
			if (this.a != null)
			{
				return this.a;
			}
			if (this.a != null)
			{
				return this.a.Font.Clone() as Font;
			}
			return Control.DefaultFont.Clone() as Font;
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600002E RID: 46 RVA: 0x00002C1C File Offset: 0x00001C1C
		// (set) Token: 0x0600002F RID: 47 RVA: 0x00002C24 File Offset: 0x00001C24
		[DefaultValue(null)]
		public Font Font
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
				}
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000030 RID: 48 RVA: 0x00002C36 File Offset: 0x00001C36
		// (set) Token: 0x06000031 RID: 49 RVA: 0x00002C3E File Offset: 0x00001C3E
		[DefaultValue(null)]
		public Font HeaderFont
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
				}
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000032 RID: 50 RVA: 0x00002C50 File Offset: 0x00001C50
		// (set) Token: 0x06000033 RID: 51 RVA: 0x00002C58 File Offset: 0x00001C58
		[DefaultValue(null)]
		public Font FooterFont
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
				}
			}
		}

		// Token: 0x14000001 RID: 1
		// (add) Token: 0x06000034 RID: 52 RVA: 0x00002C6A File Offset: 0x00001C6A
		// (remove) Token: 0x06000035 RID: 53 RVA: 0x00002C7D File Offset: 0x00001C7D
		public event ToolTipPopUpEventHandler ToolTipPopUp
		{
			add
			{
				base.Events.AddHandler(JanusSuperTip.a, value);
			}
			remove
			{
				base.Events.RemoveHandler(JanusSuperTip.a, value);
			}
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00002C90 File Offset: 0x00001C90
		protected virtual void OnToolTipPopUp(ToolTipPopUpEventArgs e)
		{
			ToolTipPopUpEventHandler toolTipPopUpEventHandler = base.Events[JanusSuperTip.a] as ToolTipPopUpEventHandler;
			if (toolTipPopUpEventHandler != null)
			{
				toolTipPopUpEventHandler(this, e);
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000037 RID: 55 RVA: 0x00002CBE File Offset: 0x00001CBE
		// (set) Token: 0x06000038 RID: 56 RVA: 0x00002CC6 File Offset: 0x00001CC6
		public Color BackColor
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

		// Token: 0x06000039 RID: 57 RVA: 0x00002CCF File Offset: 0x00001CCF
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeBackColor()
		{
			return !this.a.Equals(SystemColors.Info);
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00002CEF File Offset: 0x00001CEF
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetBackColor()
		{
			this.BackColor = SystemColors.Info;
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600003B RID: 59 RVA: 0x00002CFC File Offset: 0x00001CFC
		// (set) Token: 0x0600003C RID: 60 RVA: 0x00002D04 File Offset: 0x00001D04
		public Color ForeColor
		{
			get
			{
				return this.b;
			}
			set
			{
				this.b = value;
			}
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00002D0D File Offset: 0x00001D0D
		public bool ShouldSerializeForeColor()
		{
			return !this.b.Equals(Color.FromArgb(76, 76, 76));
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00002D33 File Offset: 0x00001D33
		public void ResetForeColor()
		{
			this.ForeColor = SystemColors.InfoText;
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600003F RID: 63 RVA: 0x00002D40 File Offset: 0x00001D40
		// (set) Token: 0x06000040 RID: 64 RVA: 0x00002D5C File Offset: 0x00001D5C
		public Color HeaderForeColor
		{
			get
			{
				if (this.c.IsEmpty)
				{
					return this.ForeColor;
				}
				return this.c;
			}
			set
			{
				this.c = value;
			}
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00002D65 File Offset: 0x00001D65
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeHeaderForeColor()
		{
			return !this.c.IsEmpty;
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00002D75 File Offset: 0x00001D75
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetHeaderForeColor()
		{
			this.c = Color.Empty;
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000043 RID: 67 RVA: 0x00002D82 File Offset: 0x00001D82
		// (set) Token: 0x06000044 RID: 68 RVA: 0x00002D9E File Offset: 0x00001D9E
		public Color FooterForeColor
		{
			get
			{
				if (this.d.IsEmpty)
				{
					return this.ForeColor;
				}
				return this.d;
			}
			set
			{
				this.d = value;
			}
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00002DA7 File Offset: 0x00001DA7
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeFooterForeColor()
		{
			return !this.d.IsEmpty;
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00002DB7 File Offset: 0x00001DB7
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetFooterForeColor()
		{
			this.d = Color.Empty;
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000047 RID: 71 RVA: 0x00002DC4 File Offset: 0x00001DC4
		// (set) Token: 0x06000048 RID: 72 RVA: 0x00002DCC File Offset: 0x00001DCC
		[DefaultValue(Office2007ColorScheme.Default)]
		public Office2007ColorScheme Office2007ColorScheme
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

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000049 RID: 73 RVA: 0x00002DD5 File Offset: 0x00001DD5
		// (set) Token: 0x0600004A RID: 74 RVA: 0x00002DDD File Offset: 0x00001DDD
		public Color Office2007CustomColor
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

		// Token: 0x0600004B RID: 75 RVA: 0x00002DE6 File Offset: 0x00001DE6
		public bool ShouldSerializeOffice2007CustomColor()
		{
			return !this.e.IsEmpty;
		}

		// Token: 0x0600004C RID: 76 RVA: 0x00002DF6 File Offset: 0x00001DF6
		public void ResetOffice2007CustomColor()
		{
			this.e = Color.Empty;
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00002E03 File Offset: 0x00001E03
		public void Show(SuperTipSettings settings)
		{
			this.Show(settings, Point.Empty, this.AutoPopDelay);
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00002E17 File Offset: 0x00001E17
		public void Show(SuperTipSettings settings, Point position)
		{
			this.Show(settings, position, this.AutoPopDelay);
		}

		// Token: 0x0600004F RID: 79 RVA: 0x00002E28 File Offset: 0x00001E28
		public void Show(SuperTipSettings settings, Point position, int duration)
		{
			if (settings == null)
			{
				throw new ArgumentNullException();
			}
			this.c();
			this.ClearToolTipArea();
			ToolTipPopUpEventArgs toolTipPopUpEventArgs = new ToolTipPopUpEventArgs(null, settings);
			this.OnToolTipPopUp(toolTipPopUpEventArgs);
			if (!toolTipPopUpEventArgs.Cancel)
			{
				this.a = null;
				this.a = new JNSL(this, toolTipPopUpEventArgs.ToolTipSettings);
				this.a.b(this.InitialDelay);
				if (duration <= 0)
				{
					this.a.c(true);
				}
				else
				{
					this.a.c(false);
					this.a.c(duration);
				}
				this.a.a(null, position);
			}
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00002EC2 File Offset: 0x00001EC2
		public void Show(SuperTipSettings settings, Control tooltipOwner)
		{
			this.Show(settings, tooltipOwner, Point.Empty, this.AutoPopDelay);
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00002ED7 File Offset: 0x00001ED7
		public void Show(SuperTipSettings settings, Control tooltipOwner, Point position)
		{
			this.Show(settings, tooltipOwner, position, this.AutoPopDelay);
		}

		// Token: 0x06000052 RID: 82 RVA: 0x00002EE8 File Offset: 0x00001EE8
		public void Show(SuperTipSettings settings, Control tooltipOwner, Point position, int duration)
		{
			if (settings == null)
			{
				throw new ArgumentNullException();
			}
			this.c();
			this.ClearToolTipArea();
			ToolTipPopUpEventArgs toolTipPopUpEventArgs = new ToolTipPopUpEventArgs(null, settings);
			this.OnToolTipPopUp(toolTipPopUpEventArgs);
			if (!toolTipPopUpEventArgs.Cancel)
			{
				this.a = null;
				this.a = new JNSL(this, toolTipPopUpEventArgs.ToolTipSettings);
				this.a.b(this.InitialDelay);
				if (duration <= 0)
				{
					this.a.c(true);
				}
				else
				{
					this.a.c(false);
					this.a.c(duration);
				}
				this.a.a(tooltipOwner, position);
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000053 RID: 83 RVA: 0x00002F84 File Offset: 0x00001F84
		public bool Active
		{
			get
			{
				return this.a != null && this.a.h;
			}
		}

		// Token: 0x06000054 RID: 84 RVA: 0x00002F9E File Offset: 0x00001F9E
		public void HideActiveToolTip()
		{
			this.c();
			this.ClearToolTipArea();
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000055 RID: 85 RVA: 0x00002FAC File Offset: 0x00001FAC
		// (set) Token: 0x06000056 RID: 86 RVA: 0x00002FB4 File Offset: 0x00001FB4
		[DefaultValue(true)]
		public bool Enabled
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
					if (!this.b)
					{
						this.HideActiveToolTip();
					}
				}
			}
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00002FD4 File Offset: 0x00001FD4
		internal void g()
		{
			Point position = Cursor.Position;
			if (this.a.Contains(position))
			{
				if (!this.c)
				{
					this.c();
					this.a = null;
					this.a = new JNSL(this, this.a);
					this.a.b(new Point(0, 0));
					this.c = true;
					return;
				}
			}
			else
			{
				this.ClearToolTipArea();
			}
		}

		// Token: 0x06000058 RID: 88 RVA: 0x0000303C File Offset: 0x0000203C
		public void SetToolTipArea(SuperTipSettings settings, Control owner, Rectangle toolTipArea)
		{
			if (owner == this.b && toolTipArea == this.a)
			{
				return;
			}
			this.a = toolTipArea;
			this.b = owner;
			this.a = settings;
			if (owner != null)
			{
				owner.MouseMove += this.a;
				return;
			}
			this.a = new JNSJ(this);
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00003098 File Offset: 0x00002098
		public void ClearToolTipArea()
		{
			if (this.a != null)
			{
				this.a.p();
				this.a = null;
			}
			this.c = false;
			this.a = null;
			this.a = Rectangle.Empty;
			if (this.b != null)
			{
				this.b.MouseMove -= this.a;
				this.b = null;
			}
			if (this.a != null)
			{
				this.a.a();
				this.a = null;
			}
			this.a = null;
		}

		// Token: 0x0600005A RID: 90 RVA: 0x0000311F File Offset: 0x0000211F
		private void a(object A_1, MouseEventArgs A_2)
		{
			if (this.a.Contains(A_2.X, A_2.Y))
			{
				this.b(this.b);
				return;
			}
			this.ClearToolTipArea();
		}

		// Token: 0x0400000C RID: 12
		private IContainer a;

		// Token: 0x0400000D RID: 13
		private Hashtable a;

		// Token: 0x0400000E RID: 14
		private JNSL a;

		// Token: 0x0400000F RID: 15
		private Control a;

		// Token: 0x04000010 RID: 16
		private Font a;

		// Token: 0x04000011 RID: 17
		private Font b;

		// Token: 0x04000012 RID: 18
		private Font c;

		// Token: 0x04000013 RID: 19
		private int a;

		// Token: 0x04000014 RID: 20
		private int b;

		// Token: 0x04000015 RID: 21
		private int c;

		// Token: 0x04000016 RID: 22
		private bool a;

		// Token: 0x04000017 RID: 23
		private ImageList a;

		// Token: 0x04000018 RID: 24
		private static object a = new object();

		// Token: 0x04000019 RID: 25
		private Color a;

		// Token: 0x0400001A RID: 26
		private Color b;

		// Token: 0x0400001B RID: 27
		private Color c;

		// Token: 0x0400001C RID: 28
		private Color d;

		// Token: 0x0400001D RID: 29
		private Office2007ColorScheme a;

		// Token: 0x0400001E RID: 30
		private Color e;

		// Token: 0x0400001F RID: 31
		private bool b = true;

		// Token: 0x04000020 RID: 32
		private Rectangle a;

		// Token: 0x04000021 RID: 33
		private Control b;

		// Token: 0x04000022 RID: 34
		private SuperTipSettings a;

		// Token: 0x04000023 RID: 35
		private JNSJ a;

		// Token: 0x04000024 RID: 36
		private bool c;
	}
}
