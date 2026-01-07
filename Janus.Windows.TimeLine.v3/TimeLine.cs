using System;
using System.Collections;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Design;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Resources;
using System.Security;
using System.Security.Permissions;
using System.Windows.Forms;
using Janus.Data;
using Janus.Windows.Common;
using Janus.Windows.Common.Layouts;
using Janus.Windows.TimeLine.Data;
using Janus.Windows.TimeLine.Design;
using Janus.Windows.TimeLine.Internal;

namespace Janus.Windows.TimeLine
{
	// Token: 0x02000005 RID: 5
	[DefaultProperty("DataSource")]
	[ListBindable(true)]
	[Designer(typeof(TimeLineDesigner))]
	[ToolboxItem(true)]
	[LicenseProvider(typeof(TimeLineLicenseProvider))]
	public class TimeLine : ScrollableBase, JNSA, JNSN, JNSD, ISupportInitialize, IJanusXmlLayoutsSupport, ITextBoxOwner, ISupportFilterEditor, IPersistComponentSettings
	{
		// Token: 0x17000025 RID: 37
		// (get) Token: 0x0600009A RID: 154 RVA: 0x00007D85 File Offset: 0x00005F85
		[Category("Timescale")]
		[Editor(typeof(DropDownEditor), typeof(UITypeEditor))]
		[Description("The drop-down Calendar control associated with this CalendarCombo control.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public Calendar DropDownCalendar
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x0600009B RID: 155 RVA: 0x00007D90 File Offset: 0x00005F90
		public TimeLine()
		{
			this.b();
			this.g();
			this.h();
			base.SetStyle(ControlStyles.ResizeRedraw, true);
			base.SetStyle(ControlStyles.UserPaint, true);
			base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
			base.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
			base.SetStyle(ControlStyles.Selectable, true);
			this.a = new Calendar(this);
		}

		// Token: 0x0600009C RID: 156 RVA: 0x0000805B File Offset: 0x0000625B
		internal new TimeLineLicenseProvider.b a()
		{
			return this.a.a();
		}

		// Token: 0x0600009D RID: 157 RVA: 0x00008068 File Offset: 0x00006268
		private new void b()
		{
			if (TimeLine.a)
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
						LicenseManager.CurrentContext = new JNSAJ();
						LicenseManager.LockContext(TimeLine.a);
						this.a = (TimeLineLicenseProvider.a)LicenseManager.Validate(typeof(TimeLine), this);
						if (this.a != null)
						{
							TimeLine.a = true;
						}
					}
					finally
					{
						LicenseManager.UnlockContext(TimeLine.a);
						LicenseManager.CurrentContext = currentContext;
					}
					return;
				}
			}
			this.a = (TimeLineLicenseProvider.a)LicenseManager.Validate(typeof(TimeLine), this);
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x0600009E RID: 158 RVA: 0x00008130 File Offset: 0x00006330
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x0600009F RID: 159 RVA: 0x00008133 File Offset: 0x00006333
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x060000A0 RID: 160 RVA: 0x00008136 File Offset: 0x00006336
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x0000813C File Offset: 0x0000633C
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			if (this.k)
			{
				this.a(info);
				if (this.a.Count > 0)
				{
					info.AddValue(global::a.a("ᒵᓊᓢᓘᓞᓝᓜ"), this.a);
					return;
				}
			}
			else
			{
				info.AddValue(global::a.a("ᒯᓒᓎᓕᓍᓜ"), this.Fields);
				info.AddValue(global::a.a("ᒲᓝᓎᓖᓜ"), this.a);
			}
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x000081AC File Offset: 0x000063AC
		internal new void a(JanusLayoutWriter A_1)
		{
			if (this.a != null)
			{
				this.a.Update();
				if ((this.a.a() & PersistenceMode.Fields) == (PersistenceMode)0)
				{
					this.d(A_1);
				}
				if ((this.a.a() & PersistenceMode.Groups) == (PersistenceMode)0)
				{
					this.b(A_1);
				}
				if ((this.a.a() & PersistenceMode.WorkingHourSchema) != (PersistenceMode)0)
				{
					this.c(A_1);
				}
				if ((this.a.a() & PersistenceMode.GroupHeaderTotals) == (PersistenceMode)0)
				{
					this.g(A_1);
				}
				if ((this.a.a() & PersistenceMode.StoredFilters) == (PersistenceMode)0)
				{
					this.h(A_1);
				}
				if ((this.a.a() & PersistenceMode.FilterCondition) == (PersistenceMode)0)
				{
					this.i(A_1);
				}
				if ((this.a.a() & PersistenceMode.InternalImageList) == (PersistenceMode)0)
				{
					this.j(A_1);
				}
				if ((this.a.a() & PersistenceMode.AppearanceProperties) == (PersistenceMode)0)
				{
					this.m(A_1);
				}
				if ((this.a.a() & PersistenceMode.OtherProperties) == (PersistenceMode)0)
				{
					this.k(A_1);
				}
				if ((this.a.a() & PersistenceMode.FormatConditions) == (PersistenceMode)0)
				{
					this.e(A_1);
				}
				if ((this.a.a() & PersistenceMode.DropDownCalendar) == (PersistenceMode)0)
				{
					this.l(A_1);
					return;
				}
			}
			else
			{
				this.d(A_1);
				this.b(A_1);
				this.c(A_1);
				this.g(A_1);
				this.h(A_1);
				this.i(A_1);
				this.j(A_1);
				this.m(A_1);
				this.k(A_1);
				this.e(A_1);
				this.l(A_1);
			}
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x00008328 File Offset: 0x00006528
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			if (this.l)
			{
				this.a(info, (PersistenceMode)0);
			}
			else
			{
				if (this.n)
				{
					this.Groups.Clear();
					this.FilterCondition = null;
					this.GroupHeaderTotals.Clear();
					this.StoredFilters.Clear();
					this.FormatConditions.Clear();
					info.DeserializeObject(global::a.a("ᒯᓒᓎᓕᓍᓜ"), this.Fields);
				}
				this.u();
				this.a(null, new BindingMemberInfo(global::a.a("")), false);
				PropertyValue propertyValue = info[global::a.a("ᒲᓝᓎᓖᓜ")];
				propertyValue.DeserializeObject(this.a);
			}
			this.U();
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x000083DC File Offset: 0x000065DC
		public static string GetTimeLineVersion()
		{
			string localPath = new Uri(typeof(TimeLine).Assembly.EscapedCodeBase).LocalPath;
			FileVersionInfo versionInfo = FileVersionInfo.GetVersionInfo(localPath);
			return versionInfo.FileVersion;
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x060000A5 RID: 165 RVA: 0x00008415 File Offset: 0x00006615
		TextBox ITextBoxOwner.TextBoxControl
		{
			get
			{
				if (this.a != null)
				{
					return this.a.a;
				}
				return null;
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x060000A6 RID: 166 RVA: 0x0000842C File Offset: 0x0000662C
		// (set) Token: 0x060000A7 RID: 167 RVA: 0x00008434 File Offset: 0x00006634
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
						if (!this.b && this.a.a.ContextMenu == this.d())
						{
							this.a.a.ContextMenu = null;
							return;
						}
						this.a.a.ContextMenu = this.d();
					}
				}
			}
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x000084A4 File Offset: 0x000066A4
		internal new JanusApplicationSettings c()
		{
			if (this.a == null)
			{
				this.a = new JanusApplicationSettings(this, this.SettingsKey);
			}
			else if (string.Compare(this.a.SettingsKey, this.SettingsKey, true) != 0)
			{
				this.a = new JanusApplicationSettings(this, this.SettingsKey);
			}
			return this.a;
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x00008500 File Offset: 0x00006700
		public void LoadComponentSettings()
		{
			if (base.DesignMode)
			{
				return;
			}
			if (this.I)
			{
				MemoryStream memoryStream = new MemoryStream();
				this.SaveLayoutFile(memoryStream);
				byte[] defaultLayoutSettings = memoryStream.ToArray();
				this.c().DefaultLayoutSettings = defaultLayoutSettings;
				memoryStream.Close();
				memoryStream.Dispose();
			}
			byte[] layoutSettings = this.c().LayoutSettings;
			if (layoutSettings != null && layoutSettings.Length > 0)
			{
				MemoryStream memoryStream2 = new MemoryStream(layoutSettings);
				this.LoadLayoutFile(memoryStream2);
				memoryStream2.Close();
				memoryStream2.Dispose();
			}
		}

		// Token: 0x060000AA RID: 170 RVA: 0x0000857D File Offset: 0x0000677D
		public void ResetComponentSettings()
		{
			if (base.DesignMode)
			{
				return;
			}
			this.c().Reset();
			this.LoadComponentSettings();
		}

		// Token: 0x060000AB RID: 171 RVA: 0x0000859C File Offset: 0x0000679C
		public void SaveComponentSettings()
		{
			MemoryStream memoryStream = new MemoryStream();
			this.SaveLayoutFile(memoryStream);
			byte[] layoutSettings = memoryStream.ToArray();
			this.c().LayoutSettings = layoutSettings;
			this.c().Save();
			memoryStream.Close();
			memoryStream.Dispose();
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060000AC RID: 172 RVA: 0x000085E2 File Offset: 0x000067E2
		// (set) Token: 0x060000AD RID: 173 RVA: 0x000085EA File Offset: 0x000067EA
		[Description("Indicates whether the control should automatically persist its application settings properties.")]
		[DefaultValue(false)]
		public bool SaveSettings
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

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060000AE RID: 174 RVA: 0x000085F4 File Offset: 0x000067F4
		// (set) Token: 0x060000AF RID: 175 RVA: 0x0000864C File Offset: 0x0000684C
		[Description("Gets or sets the value of the application settings key for the current instance of the control.")]
		public string SettingsKey
		{
			get
			{
				if ((this.a == null || this.a.Length == 0) && base.Name != null && base.Name.Length > 0)
				{
					return base.Name;
				}
				if (this.a == null)
				{
					return global::a.a("");
				}
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x00008655 File Offset: 0x00006855
		internal ContextMenu d()
		{
			if (this.a == null)
			{
				this.a = new ContextMenu();
			}
			return this.a;
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x060000B1 RID: 177 RVA: 0x00008670 File Offset: 0x00006870
		TimeLine JNSN.TimeLine
		{
			get
			{
				return this;
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x060000B2 RID: 178 RVA: 0x00008673 File Offset: 0x00006873
		DateTime JNSN.MinDate
		{
			get
			{
				return this.b;
			}
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x0000867B File Offset: 0x0000687B
		void JNSN.InvalidateWorkingTime()
		{
			base.Invalidate();
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060000B4 RID: 180 RVA: 0x00008683 File Offset: 0x00006883
		DayOfWeek JNSN.FirstDayOfWeek
		{
			get
			{
				return this.FirstDayOfWeek;
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060000B5 RID: 181 RVA: 0x0000868B File Offset: 0x0000688B
		DayOfWeek JNSN.WorkWeek
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060000B6 RID: 182 RVA: 0x00008693 File Offset: 0x00006893
		TimeLine JNSA.TimeLine
		{
			get
			{
				return this;
			}
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x00008696 File Offset: 0x00006896
		void JNSD.OnDropListHide(bool cancel)
		{
			this.a(cancel);
		}

		// Token: 0x14000001 RID: 1
		// (add) Token: 0x060000B8 RID: 184 RVA: 0x0000869F File Offset: 0x0000689F
		// (remove) Token: 0x060000B9 RID: 185 RVA: 0x000086B2 File Offset: 0x000068B2
		[Description("Event fired when the drop-down Calendar is shown.")]
		public event EventHandler DropDown
		{
			add
			{
				base.Events.AddHandler(TimeLine.b, value);
			}
			remove
			{
				base.Events.RemoveHandler(TimeLine.b, value);
			}
		}

		// Token: 0x060000BA RID: 186 RVA: 0x000086C8 File Offset: 0x000068C8
		protected virtual void OnCalendarDropDown(EventArgs e)
		{
			EventHandler eventHandler = base.Events[TimeLine.b] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x060000BB RID: 187 RVA: 0x000086F6 File Offset: 0x000068F6
		// (remove) Token: 0x060000BC RID: 188 RVA: 0x00008709 File Offset: 0x00006909
		[Description("Event fired when the drop-down calendar is dismissed and disappears.")]
		public event EventHandler CalendarCloseUp
		{
			add
			{
				base.Events.AddHandler(TimeLine.c, value);
			}
			remove
			{
				base.Events.RemoveHandler(TimeLine.c, value);
			}
		}

		// Token: 0x060000BD RID: 189 RVA: 0x0000871C File Offset: 0x0000691C
		protected virtual void OnCalendarCloseUp(EventArgs e)
		{
			EventHandler eventHandler = base.Events[TimeLine.c] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x060000BE RID: 190 RVA: 0x0000874C File Offset: 0x0000694C
		private new void a(Keys A_1)
		{
			if (this.c == null && this.f != null)
			{
				this.c = this.a((int)this.f.a.Location.X, (int)this.f.a.Location.Y);
			}
			if (this.c == null)
			{
				return;
			}
			if (A_1 != Keys.Return)
			{
				switch (A_1)
				{
				case Keys.Left:
					if (this.c.a() == RowType.Group)
					{
						if (this.c.c())
						{
							this.c.a().Expanded = false;
							this.r();
							base.Invalidate();
							return;
						}
						JNSAG jnsag = this.f();
						if (jnsag != null)
						{
							this.b(jnsag);
							this.c = jnsag;
							this.f = null;
							if (jnsag.b() < base.q().k())
							{
								base.q().e(jnsag.b());
								return;
							}
						}
					}
					else if (this.c.a() != null)
					{
						if (this.f != null)
						{
							this.a(this.c, this.f.StartTime, this.f.b(), this.f.d(), this.c.a().a().GroupValue);
							return;
						}
						this.a(this.c, this.FirstDate, this.c.b(), this.c.b());
						return;
					}
					else if (this.f != null)
					{
						JNSAG jnsag = this.f();
						this.a(jnsag, this.f.StartTime, this.f.b(), this.f.d());
						return;
					}
					break;
				case Keys.Up:
				{
					JNSAG jnsag = this.f();
					if (jnsag != null)
					{
						this.b(jnsag);
						this.c = jnsag;
						this.f = null;
						if (jnsag.b() < base.q().k())
						{
							base.q().e(jnsag.b());
						}
					}
					break;
				}
				case Keys.Right:
					if (this.c.a() == RowType.Group)
					{
						if (!this.c.c())
						{
							this.c.a().Expanded = true;
							this.r();
							base.Invalidate();
							return;
						}
						if (this.c.a().Rows.Group == null)
						{
							this.b(this.c, this.a, -1, -1);
							return;
						}
						JNSAG jnsag = this.e();
						if (jnsag != null)
						{
							this.b(jnsag);
							this.c = jnsag;
							this.f = null;
							if (jnsag.b() + 1 > base.q().k() + base.q().g())
							{
								base.q().e(jnsag.b() + 1 - base.q().g());
								return;
							}
						}
					}
					else if (this.c.a() != null)
					{
						if (this.f != null)
						{
							this.b(this.c, this.f.StartTime, this.f.b(), this.f.d(), this.c.a().a().GroupValue);
							return;
						}
						this.b(this.c, this.FirstDate, this.c.b(), this.c.b());
						return;
					}
					else if (this.f != null)
					{
						JNSAG jnsag = this.f();
						this.b(jnsag, this.f.StartTime, this.f.b(), this.f.d());
						return;
					}
					break;
				case Keys.Down:
				{
					JNSAG jnsag = this.e();
					if (jnsag != null)
					{
						this.b(jnsag);
						this.c = jnsag;
						this.f = null;
						if (jnsag.b() + 1 > base.q().k() + base.q().g())
						{
							base.q().e(jnsag.b() + 1 - base.q().g());
							return;
						}
					}
					break;
				}
				default:
					switch (A_1)
					{
					case Keys.Add:
						if (this.c.a() == RowType.Group && !this.c.c())
						{
							this.c.a().Expanded = true;
							this.r();
							base.Invalidate();
							return;
						}
						break;
					case Keys.Separator:
						break;
					case Keys.Subtract:
						if (this.c.a() == RowType.Group && this.c.c())
						{
							this.c.a().Expanded = false;
							this.r();
							base.Invalidate();
							return;
						}
						break;
					default:
						return;
					}
					break;
				}
			}
			else if (this.c.a() == RowType.Group)
			{
				this.c.a().Expanded = !this.c.a().Expanded;
				this.r();
				base.Invalidate();
				return;
			}
		}

		// Token: 0x060000BF RID: 191 RVA: 0x00008C18 File Offset: 0x00006E18
		private JNSAG e()
		{
			if (this.c != null)
			{
				for (int i = this.c.b() + 1; i < this.a.Count; i++)
				{
					JNSAG jnsag = (JNSAG)this.a[i];
					if (jnsag.a() == RowType.Group)
					{
						return jnsag;
					}
				}
			}
			return null;
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x00008C70 File Offset: 0x00006E70
		private new JNSAG f()
		{
			if (this.c != null)
			{
				for (int i = this.c.b() - 1; i >= 0; i--)
				{
					JNSAG jnsag = (JNSAG)this.a[i];
					if (jnsag.a() == RowType.Group)
					{
						return jnsag;
					}
				}
			}
			return null;
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x00008CC0 File Offset: 0x00006EC0
		protected override void OnKeyDown(KeyEventArgs e)
		{
			base.OnKeyDown(e);
			if (e.Handled)
			{
				return;
			}
			if (this.ap() == FocusZone.Items && (this.c != null || this.f != null))
			{
				JNSAG jnsag = this.c;
				this.a(e.KeyData);
				return;
			}
			if (this.e != DateTime.MinValue)
			{
				TimeSpan zero = TimeSpan.Zero;
				switch (e.KeyData)
				{
				case Keys.Left:
				case Keys.Down:
					zero = new TimeSpan(0, 0, -this.e(true));
					break;
				case Keys.Up:
				case Keys.Right:
					zero = new TimeSpan(0, 0, this.e(false));
					break;
				}
				if (zero != TimeSpan.Zero)
				{
					DateTime dateTime = this.e.Add(zero);
					DateTime dateTime2 = dateTime.AddSeconds((double)this.a(dateTime, false));
					this.e = dateTime;
					if (dateTime < this.a)
					{
						this.FirstDate = dateTime;
					}
					else if (dateTime2 >= this.d)
					{
						this.FirstDate = this.a.AddSeconds((double)this.e(false));
					}
					this.SelectedRange = new DateRange(dateTime, dateTime2);
					base.Invalidate();
				}
			}
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x00008DED File Offset: 0x00006FED
		protected override bool IsInputKey(Keys keyData)
		{
			return keyData == Keys.Down || keyData == Keys.Up || keyData == Keys.Left || keyData == Keys.Right || base.IsInputKey(keyData);
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x00008E0C File Offset: 0x0000700C
		[UIPermission(SecurityAction.LinkDemand, Window = UIPermissionWindow.AllWindows)]
		protected override bool ProcessDialogKey(Keys keyData)
		{
			if (this.d)
			{
				if (this.J && keyData == Keys.Tab)
				{
					if (this.d)
					{
						if (this.a.a != null && this.a.a.b)
						{
							this.a.a.UnDrop(false);
						}
						this.a.UnDrop(false);
					}
				}
				else if (this.a.a(keyData))
				{
					return true;
				}
			}
			if (keyData == Keys.F2 || keyData == Keys.Return)
			{
				if (this.a.Count == 1 && this.a[0].ItemType == ItemType.TimeLineItem)
				{
					this.e = this.a[0].Item;
					this.aq();
					if (this.AllowEdit && this.m(this.e))
					{
						this.a = new JNSU(this, this.e, this.b);
						base.Controls.Add(this.a);
						Rectangle bounds = JNSAP.a(this.e.a);
						int num = this.f(base.ClientRectangle.Left);
						if (bounds.X < num)
						{
							int num2 = num - bounds.X;
							this.a.a = false;
							bounds.Width -= num2;
							bounds.X = num;
						}
						if (bounds.Right > base.ClientRectangle.Right)
						{
							int num3 = bounds.Right - base.ClientRectangle.Right;
							this.a.b = false;
							bounds.Width -= num3;
						}
						this.a.Bounds = bounds;
					}
				}
			}
			else if (keyData == Keys.Tab && this.J)
			{
				this.ag();
				return true;
			}
			TimeSpan zero = TimeSpan.Zero;
			switch (keyData)
			{
			case Keys.LButton | Keys.MButton | Keys.Space | Keys.Shift:
			case Keys.Back | Keys.Space | Keys.Shift:
				zero = new TimeSpan(0, 0, -this.e(true));
				break;
			case Keys.RButton | Keys.MButton | Keys.Space | Keys.Shift:
			case Keys.LButton | Keys.RButton | Keys.MButton | Keys.Space | Keys.Shift:
				zero = new TimeSpan(0, 0, this.e(false));
				break;
			}
			if (zero != TimeSpan.Zero && this.e != DateTime.MinValue)
			{
				DateTime dateTime = this.a.Start;
				DateTime dateTime2 = this.a.End;
				if (zero > TimeSpan.Zero)
				{
					if (dateTime != this.e)
					{
						dateTime = dateTime.Add(zero);
						dateTime2 = this.e.Add(zero);
					}
					else
					{
						dateTime2 = dateTime2.Add(zero);
					}
				}
				else
				{
					dateTime = this.a.Start;
					dateTime2 = this.a.End.Add(zero);
					if (dateTime2 <= this.e)
					{
						dateTime = dateTime.Add(zero);
						dateTime2 = this.e.Add(-zero);
					}
				}
				if (dateTime < this.a)
				{
					this.FirstDate = dateTime;
				}
				else if (dateTime2 >= this.d)
				{
					this.FirstDate = this.a.AddSeconds((double)this.e(false));
				}
				this.SelectedRange = new DateRange(dateTime, dateTime2);
				base.Invalidate(this.BottomTier.a());
				return true;
			}
			return base.ProcessDialogKey(keyData);
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x00009178 File Offset: 0x00007378
		private new void a(bool A_1)
		{
			this.d = false;
			if (!A_1)
			{
				int hour = this.a.Hour;
				int minute = this.a.Minute;
				int second = this.a.Second;
				this.FirstDate = new DateTime(this.a.CurrentDate.Year, this.a.CurrentDate.Month, this.a.CurrentDate.Day, hour, minute, second);
			}
			this.OnCalendarCloseUp(EventArgs.Empty);
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x00009208 File Offset: 0x00007408
		protected override void Dispose(bool disposing)
		{
			if (this.c && !base.DesignMode)
			{
				this.SaveComponentSettings();
			}
			if (this.a != null)
			{
				this.a.Dispose();
				this.a = null;
			}
			if (this.a != null)
			{
				try
				{
					this.a.Enabled = false;
					this.a.Tick -= this.d;
					this.a.Dispose();
					this.a = null;
				}
				catch
				{
				}
			}
			if (this.a != null)
			{
				this.a.r();
				this.a = null;
			}
			if (disposing && this.a != null)
			{
				this.a.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060000C6 RID: 198 RVA: 0x000092D0 File Offset: 0x000074D0
		[Browsable(false)]
		public DateTime LastDate
		{
			get
			{
				try
				{
					if ((this.x && base.Created) || this.z)
					{
						if (this.z)
						{
							if (!this.y)
							{
								this.ResumeTimescaleValidation();
							}
							this.I();
						}
						if (this.B)
						{
							this.L();
						}
						if (this.x)
						{
							this.K();
						}
					}
				}
				catch (Exception ex)
				{
					MessageBox.Show(ex.ToString());
				}
				return this.e(base.ClientRectangle.Right);
			}
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x00009364 File Offset: 0x00007564
		private new void a(DateTime A_1)
		{
			if (this.d != A_1)
			{
				this.d = A_1;
				this.e = true;
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x060000C8 RID: 200 RVA: 0x00009382 File Offset: 0x00007582
		// (set) Token: 0x060000C9 RID: 201 RVA: 0x0000938C File Offset: 0x0000758C
		[Category("Dates")]
		[Description("Represents the first visible date in the control")]
		public DateTime FirstDate
		{
			get
			{
				return this.a;
			}
			set
			{
				if (value < this.b)
				{
					value = this.b;
				}
				if (value > this.c)
				{
					value = this.c;
				}
				if (value.Millisecond != 0)
				{
					value = new DateTime(value.Year, value.Month, value.Day, value.Hour, value.Minute, value.Second);
				}
				if (this.a != value)
				{
					if (this.BottomTier.Interval == TimeLineInterval.Year || this.BottomTier.Interval == TimeLineInterval.Month || this.BottomTier.Interval == TimeLineInterval.Week)
					{
						value = value.Date;
					}
					this.a = value;
					this.OnFirstDateChanged(EventArgs.Empty);
					this.P();
				}
			}
		}

		// Token: 0x060000CA RID: 202 RVA: 0x00009457 File Offset: 0x00007657
		private new void g()
		{
			this.a = new Container();
			new ResourceManager(typeof(TimeLine));
			base.Size = new Size(200, 200);
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x060000CB RID: 203 RVA: 0x00009489 File Offset: 0x00007689
		[Browsable(false)]
		public int IntervalWidth
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x060000CC RID: 204 RVA: 0x00009494 File Offset: 0x00007694
		private new void h()
		{
			this.a = new JNSL(this);
			this.a.RootTable = new JNSK(this);
			this.b = new Timer();
			this.b.Interval = SystemInformation.DoubleClickTime;
			this.b.Tick += this.e;
			this.a = new TimeLineItemCollection(this);
			this.a = new TimeLineSelectedItemCollection(this);
			this.a = new TimeLineFormatConditionCollection(this);
			this.a = new TimeLineLayoutCollection(this);
			this.a = new Timescale(this, new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 16f), TimeLineInterval.Month);
			this.b = new Timescale(this, new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8f), TimeLineInterval.Week);
			this.c = new Timescale(this, new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8f), TimeLineInterval.Day);
			this.c.a(true);
			this.a = new WorkingHoursSchema(this);
			this.w = false;
			this.k = global::a.a("ᓀᓎᓎᓔ");
			this.j();
			this.a = DateTime.Today;
			this.E();
			this.b(true);
			this.k = new TimeLineFormatStyle(this, PredefinedStyle.GroupRow);
			this.k.a = global::a.a("ᒰᓛᓘᓞᓙᒻᓘᓠᓜᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ");
			this.j = new TimeLineFormatStyle(this, PredefinedStyle.RowHeader);
			this.j.a = global::a.a("ᒻᓘᓠᒱᓎᓊᓍᓎᓛᓜᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ");
			this.c = new TimeLineFormatStyle(this, PredefinedStyle.Item);
			this.c.a = global::a.a("ᒲᓝᓎᓖᓜᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ");
			this.h = new TimeLineFormatStyle(this, PredefinedStyle.ItemBar);
			this.h.a = global::a.a("ᒲᓝᓎᓖᓜᒫᓊᓛᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ");
			this.i = new TimeLineFormatStyle(this, PredefinedStyle.EstimatedItemBar);
			this.i.a = global::a.a("ᒲᓝᓎᓖᓜᒮᓜᓝᓒᓖᓊᓝᓎᓍᒫᓊᓛᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ");
			this.a = new TimeLineFormatStyle(this, PredefinedStyle.Selected);
			this.a.a = global::a.a("ᒼᓎᓕᓎᓌᓝᓎᓍᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ");
			this.b = new TimeLineFormatStyle(this, PredefinedStyle.SelectedInactive);
			this.b.a = global::a.a("ᒼᓎᓕᓎᓌᓝᓎᓍᒲᓗᓊᓌᓝᓒᓟᓎᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ");
			this.f = new TimeLineFormatStyle(this, PredefinedStyle.LowerScale);
			this.f.a = global::a.a("ᒵᓘᓠᓎᓛᒼᓌᓊᓕᓎᒽᓒᓎᓛᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ");
			this.g = new TimeLineFormatStyle(this, PredefinedStyle.UpperScale);
			this.g.a = global::a.a("ᒾᓙᓙᓎᓛᒼᓌᓊᓕᓎᒽᓒᓎᓛᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ");
			this.d = new TimeLineFormatStyle(this, PredefinedStyle.None);
			this.d.a = global::a.a("ᒫᓊᓌᓔᓐᓛᓘᓞᓗᓍᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ");
			this.e = new TimeLineFormatStyle(this, PredefinedStyle.None);
			this.e.a = global::a.a("ᓀᓘᓛᓔᓒᓗᓐᒽᓒᓖᓎᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ");
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x060000CD RID: 205 RVA: 0x0000974A File Offset: 0x0000794A
		// (set) Token: 0x060000CE RID: 206 RVA: 0x00009752 File Offset: 0x00007952
		[DefaultValue(true)]
		[Description("Indicates whether edits are allowed")]
		[Category("Behavior")]
		public bool AllowEdit
		{
			get
			{
				return this.f;
			}
			set
			{
				if (this.f != value)
				{
					this.f = value;
					this.ae();
				}
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x060000CF RID: 207 RVA: 0x0000976B File Offset: 0x0000796B
		// (set) Token: 0x060000D0 RID: 208 RVA: 0x00009773 File Offset: 0x00007973
		[Category("Behavior")]
		[Description("Specifyng wheter the item is forced to be moved only on intervals while is being dragged.")]
		[DefaultValue(true)]
		public bool ForceDropOnIntervals
		{
			get
			{
				return this.g;
			}
			set
			{
				this.g = value;
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x060000D1 RID: 209 RVA: 0x0000977C File Offset: 0x0000797C
		// (set) Token: 0x060000D2 RID: 210 RVA: 0x00009784 File Offset: 0x00007984
		[Category("Behavior")]
		[TypeConverter(typeof(FlagsEnumConverter))]
		[DefaultValue(AllowItemDrag.All)]
		[Description("Indicates which options the user has when dragging items.")]
		[Editor(typeof(FlagsEnumEditor), typeof(UITypeEditor))]
		public AllowItemDrag AllowItemDrag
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

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060000D3 RID: 211 RVA: 0x0000978D File Offset: 0x0000798D
		// (set) Token: 0x060000D4 RID: 212 RVA: 0x00009795 File Offset: 0x00007995
		[Description("Indicates whether the DropDrowCalendar should be displayed when the user press the timescale.")]
		[Category("Timescale")]
		[DefaultValue(true)]
		public bool DropDownNavigator
		{
			get
			{
				return this.h;
			}
			set
			{
				this.h = value;
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060000D5 RID: 213 RVA: 0x0000979E File Offset: 0x0000799E
		// (set) Token: 0x060000D6 RID: 214 RVA: 0x000097A8 File Offset: 0x000079A8
		[Description("Represent the data source that the TimeLine is displaying data for")]
		[Category("Data")]
		[RefreshProperties(RefreshProperties.Repaint)]
		[DefaultValue(null)]
		[AttributeProvider(typeof(IListSource))]
		[TypeConverter("System.Windows.Forms.Design.DataSourceConverter, System.Design")]
		public object DataSource
		{
			get
			{
				return this.d;
			}
			set
			{
				this.b(value == null);
				if (this.d is IComponent && this.d != value)
				{
					((IComponent)this.d).Disposed -= this.a;
				}
				bool flag = this.d != value;
				this.a(value, this.a, false);
				this.d = value;
				if (this.d is IComponent && flag)
				{
					((IComponent)this.d).Disposed += this.a;
				}
				if (value == null)
				{
					this.DataMember = global::a.a("");
				}
			}
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x00009852 File Offset: 0x00007A52
		private new void a(object A_1, EventArgs A_2)
		{
			this.DataSource = null;
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x0000985C File Offset: 0x00007A5C
		public void Refetch()
		{
			object a_ = this.d;
			BindingMemberInfo a_2 = this.a;
			this.a(null, default(BindingMemberInfo), true);
			this.a(a_, a_2, true);
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x00009891 File Offset: 0x00007A91
		public void SetDataBinding(object dataSource, string dataMember)
		{
			this.a(dataSource, new BindingMemberInfo(dataMember), true);
			this.P();
		}

		// Token: 0x060000DA RID: 218 RVA: 0x000098A8 File Offset: 0x00007AA8
		internal new void a(JanusLayoutReader A_1, PersistenceMode A_2)
		{
			this.i = true;
			bool flag = true;
			bool flag2 = true;
			bool flag3 = true;
			bool flag4 = true;
			bool flag5 = true;
			bool flag6 = true;
			bool flag7 = true;
			bool flag8 = true;
			bool flag9 = true;
			bool flag10 = true;
			bool flag11 = true;
			if (A_2 != (PersistenceMode)0)
			{
				flag = ((A_2 & PersistenceMode.Fields) != (PersistenceMode)0);
				flag2 = ((A_2 & PersistenceMode.InternalImageList) != (PersistenceMode)0);
				flag3 = ((A_2 & PersistenceMode.AppearanceProperties) != (PersistenceMode)0);
				flag4 = ((A_2 & PersistenceMode.OtherProperties) != (PersistenceMode)0);
				flag5 = ((A_2 & PersistenceMode.StoredFilters) != (PersistenceMode)0);
				flag6 = ((A_2 & PersistenceMode.FilterCondition) != (PersistenceMode)0);
				flag7 = ((A_2 & PersistenceMode.GroupHeaderTotals) != (PersistenceMode)0);
				flag9 = ((A_2 & PersistenceMode.FormatConditions) != (PersistenceMode)0);
				flag8 = ((A_2 & PersistenceMode.DropDownCalendar) != (PersistenceMode)0);
				flag10 = ((A_2 & PersistenceMode.Groups) != (PersistenceMode)0);
				flag11 = ((A_2 & PersistenceMode.WorkingHourSchema) != (PersistenceMode)0);
			}
			if (flag)
			{
				this.FilterCondition = null;
				this.Groups.Clear();
				this.GroupHeaderTotals.Clear();
				this.StoredFilters.Clear();
				this.FormatConditions.Clear();
				A_1.DeserializeObject(global::a.a("ᒯᓒᓎᓕᓍᓜ"), this.Fields);
			}
			if (flag10)
			{
				A_1.DeserializeObject(global::a.a("ᒰᓛᓘᓞᓙᓜ"), this.Groups);
			}
			if (flag11)
			{
				PropertyValue propertyValue = A_1[global::a.a("ᓀᓘᓛᓔᓒᓗᓐᒱᓘᓞᓛᒼᓌᓑᓎᓖᓊ")];
				this.a = new WorkingHoursSchema(this);
				if (propertyValue != null)
				{
					propertyValue.DeserializeObject(this.a);
				}
			}
			if (flag7)
			{
				PropertyValue propertyValue2 = A_1[global::a.a("ᒰᓛᓘᓞᓙᒱᓎᓊᓍᓎᓛᒽᓘᓝᓊᓕᓜ")];
				this.GroupHeaderTotals.Clear();
				if (propertyValue2 != null)
				{
					propertyValue2.DeserializeObject(this.GroupHeaderTotals);
				}
			}
			if (flag5)
			{
				PropertyValue propertyValue3 = A_1[global::a.a("ᒼᓝᓘᓛᓎᓍᒯᓒᓕᓝᓎᓛᓜ")];
				this.StoredFilters.Clear();
				if (propertyValue3 != null)
				{
					A_1.DeserializeObject(global::a.a("ᒼᓝᓘᓛᓎᓍᒯᓒᓕᓝᓎᓛᓜ"), this.StoredFilters);
				}
			}
			if (flag6)
			{
				PropertyValue propertyValue4 = A_1[global::a.a("ᒯᓒᓕᓝᓎᓛᒬᓘᓗᓍᓒᓝᓒᓘᓗ")];
				if (propertyValue4 != null)
				{
					TimeLineFilterCondition timeLineFilterCondition = new TimeLineFilterCondition();
					timeLineFilterCondition.a((IConditionOwner)this.a.RootTable);
					propertyValue4.DeserializeObject(timeLineFilterCondition);
					this.a.RootTable.FilterCondition = timeLineFilterCondition;
				}
				else
				{
					foreach (object obj in this.StoredFilters)
					{
						TimeLineStoredFilter timeLineStoredFilter = (TimeLineStoredFilter)obj;
						if (timeLineStoredFilter.a())
						{
							this.a.RootTable.FilterCondition = timeLineStoredFilter;
							break;
						}
					}
				}
			}
			if (flag2)
			{
				this.a(A_1);
			}
			if (flag3)
			{
				this.c(A_1);
			}
			if (flag4)
			{
				this.b(A_1);
			}
			if (flag9)
			{
				PropertyValue propertyValue5 = A_1[global::a.a("ᒯᓘᓛᓖᓊᓝᒬᓘᓗᓍᓒᓝᓒᓘᓗᓜ")];
				this.a = new TimeLineFormatConditionCollection(this);
				if (propertyValue5 != null)
				{
					propertyValue5.DeserializeObject(this.a);
				}
			}
			if (flag8)
			{
				PropertyValue propertyValue6 = A_1[global::a.a("ᒭᓛᓘᓙᒭᓘᓠᓗᒬᓊᓕᓎᓗᓍᓊᓛ")];
				if (propertyValue6 != null)
				{
					propertyValue6.DeserializeObject(this.a);
				}
			}
			this.i = false;
			if (flag)
			{
				this.a(EventArgs.Empty);
			}
		}

		// Token: 0x060000DB RID: 219 RVA: 0x00009BC8 File Offset: 0x00007DC8
		private new void b(JanusLayoutWriter A_1)
		{
			if (this.Groups.Count > 0)
			{
				A_1.AddValue(global::a.a("ᒰᓛᓘᓞᓙᓜ"), this.Groups);
			}
		}

		// Token: 0x060000DC RID: 220 RVA: 0x00009BEE File Offset: 0x00007DEE
		private void c(JanusLayoutWriter A_1)
		{
			if (this.a.Exceptions.Count > 0 || this.a.WorkingHoursRange.Count > 0)
			{
				A_1.AddValue(global::a.a("ᓀᓘᓛᓔᓒᓗᓐᒱᓘᓞᓛᒼᓌᓑᓎᓖᓊ"), this.a);
			}
		}

		// Token: 0x060000DD RID: 221 RVA: 0x00009C2C File Offset: 0x00007E2C
		private void d(JanusLayoutWriter A_1)
		{
			if (this.Fields.Count > 0)
			{
				A_1.AddValue(global::a.a("ᒯᓒᓎᓕᓍᓜ"), this.Fields);
			}
		}

		// Token: 0x060000DE RID: 222 RVA: 0x00009C52 File Offset: 0x00007E52
		private void e(JanusLayoutWriter A_1)
		{
			if (this.a.Count > 0)
			{
				A_1.AddValue(global::a.a("ᒯᓘᓛᓖᓊᓝᒬᓘᓗᓍᓒᓝᓒᓘᓗᓜ"), this.a);
			}
		}

		// Token: 0x060000DF RID: 223 RVA: 0x00009C78 File Offset: 0x00007E78
		private new void f(JanusLayoutWriter A_1)
		{
			if (this.ai().NonGroupedRootRow.Rows.Count > 0)
			{
				A_1.AddValue(global::a.a("ᒲᓝᓎᓖᓜ"), this.a);
			}
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x00009CA8 File Offset: 0x00007EA8
		private void g(JanusLayoutWriter A_1)
		{
			if (this.GroupHeaderTotals.Count > 0)
			{
				A_1.AddValue(global::a.a("ᒰᓛᓘᓞᓙᒱᓎᓊᓍᓎᓛᒽᓘᓝᓊᓕᓜ"), this.GroupHeaderTotals);
			}
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x00009CCE File Offset: 0x00007ECE
		private void h(JanusLayoutWriter A_1)
		{
			if (this.StoredFilters.Count > 0)
			{
				A_1.AddValue(global::a.a("ᒼᓝᓘᓛᓎᓍᒯᓒᓕᓝᓎᓛᓜ"), this.StoredFilters);
			}
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x00009CF4 File Offset: 0x00007EF4
		private void i(JanusLayoutWriter A_1)
		{
			if (this.FilterCondition != null && this.FilterCondition is TimeLineFilterCondition)
			{
				A_1.AddValue(global::a.a("ᒯᓒᓕᓝᓎᓛᒬᓘᓗᓍᓒᓝᓒᓘᓗ"), this.FilterCondition);
			}
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x00009D24 File Offset: 0x00007F24
		internal new void a(JanusLayoutWriter A_1, PersistenceMode A_2)
		{
			if ((A_2 & PersistenceMode.Fields) != (PersistenceMode)0)
			{
				this.d(A_1);
			}
			if ((A_2 & PersistenceMode.Groups) != (PersistenceMode)0)
			{
				this.b(A_1);
			}
			if ((A_2 & PersistenceMode.WorkingHourSchema) != (PersistenceMode)0)
			{
				this.c(A_1);
			}
			if ((A_2 & PersistenceMode.GroupHeaderTotals) != (PersistenceMode)0)
			{
				this.g(A_1);
			}
			if ((A_2 & PersistenceMode.StoredFilters) != (PersistenceMode)0)
			{
				this.h(A_1);
			}
			if ((A_2 & PersistenceMode.FilterCondition) != (PersistenceMode)0)
			{
				this.i(A_1);
			}
			if ((A_2 & PersistenceMode.FormatConditions) != (PersistenceMode)0)
			{
				this.e(A_1);
			}
			if ((A_2 & PersistenceMode.InternalImageList) != (PersistenceMode)0)
			{
				this.j(A_1);
			}
			if ((A_2 & PersistenceMode.AppearanceProperties) != (PersistenceMode)0)
			{
				this.m(A_1);
			}
			if ((A_2 & PersistenceMode.OtherProperties) != (PersistenceMode)0)
			{
				this.k(A_1);
			}
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x00009DBC File Offset: 0x00007FBC
		private new void a(JanusLayoutReader A_1)
		{
			if (this.a != null)
			{
				this.a = null;
			}
			this.a = new ImageList();
			this.a.ColorDepth = (ColorDepth)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒲᓖᓊᓐᓎᒵᓒᓜᓝᒗᒬᓘᓕᓘᓛᒭᓎᓙᓝᓑ"), typeof(ColorDepth), this.a.ColorDepth);
			this.a.ImageSize = (Size)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒲᓖᓊᓐᓎᒵᓒᓜᓝᒗᒲᓖᓊᓐᓎᒼᓒᓣᓎ"), typeof(Size), this.a.ImageSize);
			this.a.ImageStream = (ImageListStreamer)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒲᓖᓊᓐᓎᒵᓒᓜᓝᒗᒲᓖᓊᓐᓎᒼᓝᓛᓎᓊᓖ"), typeof(ImageListStreamer), this.a.ImageStream);
			this.a.TransparentColor = (Color)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒲᓖᓊᓐᓎᒵᓒᓜᓝᒗᒽᓛᓊᓗᓜᓙᓊᓛᓎᓗᓝᒬᓘᓕᓘᓛ"), typeof(Color), this.a.TransparentColor);
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x00009EC8 File Offset: 0x000080C8
		private void j(JanusLayoutWriter A_1)
		{
			if (this.a != null && this.a.Images.Count > 0)
			{
				A_1.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒵᓒᓜᓝᒗᒬᓘᓕᓘᓛᒭᓎᓙᓝᓑ"), this.a.ColorDepth);
				A_1.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒵᓒᓜᓝᒗᒲᓖᓊᓐᓎᒼᓒᓣᓎ"), this.a.ImageSize);
				A_1.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒵᓒᓜᓝᒗᒲᓖᓊᓐᓎᒼᓝᓛᓎᓊᓖ"), this.a.ImageStream);
				A_1.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒵᓒᓜᓝᒗᒽᓛᓊᓗᓜᓙᓊᓛᓎᓗᓝᒬᓘᓕᓘᓛ"), this.a.TransparentColor);
			}
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x00009F70 File Offset: 0x00008170
		private new void b(JanusLayoutReader A_1)
		{
			this.o = false;
			this.J = (bool)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒪᓌᓌᓎᓙᓝᓜᒽᓊᓋ"), typeof(bool), true);
			this.f = (bool)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒪᓕᓕᓘᓠᒮᓍᓒᓝ"), typeof(bool), true);
			this.a = (AllowItemDrag)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒪᓕᓕᓘᓠᒲᓝᓎᓖᒭᓛᓊᓐ"), typeof(AllowItemDrag), AllowItemDrag.All);
			this.h = (bool)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒭᓛᓘᓙᒭᓘᓠᓗᒷᓊᓟᓒᓐᓊᓝᓘᓛ"), typeof(bool), true);
			this.b = (DayOfWeek)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒯᓒᓛᓜᓝᒭᓊᓢᒸᓏᓀᓎᓎᓔ"), typeof(DayOfWeek), DayOfWeek.Sunday);
			this.a = (HideSelection)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒱᓒᓍᓎᒼᓎᓕᓎᓌᓝᓒᓘᓗ"), typeof(HideSelection), HideSelection.HighlightInactive);
			this.a = (ImageSource)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒲᓖᓊᓐᓎᒼᓘᓞᓛᓌᓎ"), typeof(ImageSource), ImageSource.ExternalImageList);
			this.c = (string)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒲᓝᓎᓖᓜᒹᓛᓎᓏᓒᓡ"), typeof(string), string.Empty);
			this.d = (string)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒲᓝᓎᓖᓜᒼᓞᓏᓏᓒᓡ"), typeof(string), string.Empty);
			this.b = (DateTime)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒶᓒᓗᒭᓊᓝᓎ"), typeof(DateTime), DateTime.MinValue.AddMonths(1));
			this.c = (DateTime)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒶᓊᓡᒭᓊᓝᓎ"), typeof(DateTime), DateTime.MaxValue.AddYears(-1));
			this.g = (bool)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒯᓘᓛᓌᓎᒭᓛᓘᓙᒸᓗᒲᓗᓝᓎᓛᓟᓊᓕᓜ"), typeof(bool), true);
			base.MouseWheelBehavior = (MouseWheelBehavior)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒶᓘᓞᓜᓎᓀᓑᓎᓎᓕᒫᓎᓑᓊᓟᓒᓘᓛ"), typeof(MouseWheelBehavior), MouseWheelBehavior.Automatic);
			base.VerticalScrollBar = (VerticalScrollBar)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒿᓎᓛᓝᓒᓌᓊᓕᒼᓌᓛᓘᓕᓕᒫᓊᓛ"), typeof(VerticalScrollBar), VerticalScrollBar.Automatic);
			this.a = (CalendarWeekRule)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᓀᓎᓎᓔᒻᓞᓕᓎ"), typeof(CalendarWeekRule), CalendarWeekRule.FirstDay);
			object propertyValue = JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒾᓜᓎᒬᓘᓖᓙᓊᓝᓒᓋᓕᓎᒽᓎᓡᓝᒻᓎᓗᓍᓎᓛᓒᓗᓐ"), typeof(bool), null);
			if (propertyValue != null)
			{
				this.a = new bool?((bool)propertyValue);
			}
			this.l = (string)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᓂᓎᓊᓛᒽᓎᓡᓝ"), typeof(string), global::a.a("ᓂᓎᓊᓛ"));
			this.k = (string)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᓀᓎᓎᓔᒽᓎᓡᓝ"), typeof(string), global::a.a("ᓀᓎᓎᓔ"));
			this.w = (bool)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒼᓑᓘᓠᓀᓎᓎᓔᒷᓞᓖᓋᓎᓛᓜ"), typeof(bool), false);
			this.a = (ItemLayoutMode)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒲᓝᓎᓖᒵᓊᓢᓘᓞᓝᒶᓘᓍᓎ"), typeof(ItemLayoutMode), ItemLayoutMode.NewRowOnOverlap);
			this.a = (ItemToolTip)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒲᓝᓎᓖᒽᓘᓘᓕᒽᓒᓙ"), typeof(ItemToolTip), ItemToolTip.UseToolTipText);
			this.m = (int)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒽᓘᓘᓕᒽᓒᓙᒭᓎᓕᓊᓢ"), typeof(int), 5000);
			this.a = (ItemSizeMode)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒲᓝᓎᓖᒼᓒᓣᓎᒶᓘᓍᓎ"), typeof(ItemSizeMode), ItemSizeMode.TextBased);
			this.TimescaleTiers = (TimescaleTiers)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒽᓒᓖᓎᓜᓌᓊᓕᓎᒽᓒᓎᓛᓜ"), typeof(TimescaleTiers), TimescaleTiers.TwoTiers);
			this.c = new Timescale(this, new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8f), TimeLineInterval.Day);
			PropertyValue propertyValue2 = A_1[global::a.a("ᒫᓘᓝᓝᓘᓖᒽᓒᓎᓛ")];
			if (propertyValue2 != null)
			{
				propertyValue2.DeserializeObject(this.c);
			}
			this.b = new Timescale(this, new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8f), TimeLineInterval.Week);
			propertyValue2 = A_1[global::a.a("ᒶᓒᓍᓍᓕᓎᒽᓒᓎᓛ")];
			if (propertyValue2 != null)
			{
				propertyValue2.DeserializeObject(this.b);
			}
			this.a = new Timescale(this, new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8f), TimeLineInterval.Month);
			propertyValue2 = A_1[global::a.a("ᒽᓘᓙᒽᓒᓎᓛ")];
			if (propertyValue2 != null)
			{
				propertyValue2.DeserializeObject(this.a);
			}
			this.O();
			this.a = (TimeSpan)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᓀᓘᓛᓔᒼᓝᓊᓛᓝᒽᓒᓖᓎ"), typeof(TimeSpan), new TimeSpan(8, 0, 0));
			this.b = (TimeSpan)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᓀᓘᓛᓔᒮᓗᓍᒽᓒᓖᓎ"), typeof(TimeSpan), new TimeSpan(17, 0, 0));
			DayOfWeek dayOfWeek = DayOfWeek.Monday | DayOfWeek.Tuesday | DayOfWeek.Wednesday | DayOfWeek.Thursday | DayOfWeek.Friday;
			this.a = (DayOfWeek)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᓀᓘᓛᓔᓀᓎᓎᓔ"), typeof(DayOfWeek), dayOfWeek);
			this.p = (bool)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒪᓕᓕᓘᓠᒮᓡᓙᓊᓗᓍᒻᓘᓠᒱᓎᓊᓍᓎᓛ"), typeof(bool), true);
			this.a = (GroupMode)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒻᓘᓠᒱᓎᓊᓍᓎᓛᒰᓛᓘᓞᓙᒶᓘᓍᓎ"), typeof(GroupMode), GroupMode.Default);
			this.b = (int)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒻᓘᓠᒱᓎᓊᓍᓎᓛᓀᓒᓍᓝᓑ"), typeof(int), 120);
			this.q = (bool)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒼᓑᓘᓠᒵᓊᓜᓝᒰᓛᓘᓞᓙᒪᓜᒻᓘᓠᒱᓎᓊᓍᓎᓛ"), typeof(bool), false);
			this.v = (bool)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒶᓞᓕᓝᓒᒼᓎᓕᓎᓌᓝ"), typeof(bool), true);
			this.a = (OwnerDrawnArea)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒸᓠᓗᓎᓛᒭᓛᓊᓠᓗᒪᓛᓎᓊ"), typeof(OwnerDrawnArea), OwnerDrawnArea.None);
			this.o = true;
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x0000A620 File Offset: 0x00008820
		private void k(JanusLayoutWriter A_1)
		{
			if (!this.AcceptsTab)
			{
				A_1.AddValue(global::a.a("ᒪᓌᓌᓎᓙᓝᓜᒽᓊᓋ"), this.J);
			}
			if (this.AllowItemDrag != AllowItemDrag.All)
			{
				A_1.AddValue(global::a.a("ᒪᓕᓕᓘᓠᒲᓝᓎᓖᒭᓛᓊᓐ"), this.a);
			}
			if (!this.DropDownNavigator)
			{
				A_1.AddValue(global::a.a("ᒭᓛᓘᓙᒭᓘᓠᓗᒷᓊᓟᓒᓐᓊᓝᓘᓛ"), this.h);
			}
			if (!this.AllowEdit)
			{
				A_1.AddValue(global::a.a("ᒪᓕᓕᓘᓠᒮᓍᓒᓝ"), this.f);
			}
			if (this.b != DayOfWeek.Sunday)
			{
				A_1.AddValue(global::a.a("ᒯᓒᓛᓜᓝᒭᓊᓢᒸᓏᓀᓎᓎᓔ"), this.b);
			}
			if (this.a != HideSelection.HighlightInactive)
			{
				A_1.AddValue(global::a.a("ᒱᓒᓍᓎᒼᓎᓕᓎᓌᓝᓒᓘᓗ"), this.a);
			}
			if (this.a != ImageSource.ExternalImageList)
			{
				A_1.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒼᓘᓞᓛᓌᓎ"), this.a);
			}
			if (this.c != string.Empty)
			{
				A_1.AddValue(global::a.a("ᒲᓝᓎᓖᓜᒹᓛᓎᓏᓒᓡ"), this.c);
			}
			if (this.d != string.Empty)
			{
				A_1.AddValue(global::a.a("ᒲᓝᓎᓖᓜᒼᓞᓏᓏᓒᓡ"), this.d);
			}
			if (this.ShouldSerializeMinDate())
			{
				A_1.AddValue(global::a.a("ᒶᓒᓗᒭᓊᓝᓎ"), this.b);
			}
			if (this.ShouldSerializeMaxDate())
			{
				A_1.AddValue(global::a.a("ᒶᓊᓡᒭᓊᓝᓎ"), this.c);
			}
			if (base.MouseWheelBehavior != MouseWheelBehavior.Automatic)
			{
				A_1.AddValue(global::a.a("ᒶᓘᓞᓜᓎᓀᓑᓎᓎᓕᒫᓎᓑᓊᓟᓒᓘᓛ"), base.MouseWheelBehavior);
			}
			if (base.VerticalScrollBar != VerticalScrollBar.Automatic)
			{
				A_1.AddValue(global::a.a("ᒿᓎᓛᓝᓒᓌᓊᓕᒼᓌᓛᓘᓕᓕᒫᓊᓛ"), base.VerticalScrollBar);
			}
			if (this.a != CalendarWeekRule.FirstDay)
			{
				A_1.AddValue(global::a.a("ᓀᓎᓎᓔᒻᓞᓕᓎ"), this.a);
			}
			if (this.l != global::a.a("ᓂᓎᓊᓛ"))
			{
				A_1.AddValue(global::a.a("ᓂᓎᓊᓛᒽᓎᓡᓝ"), this.l);
			}
			if (this.k != global::a.a("ᓀᓎᓎᓔ"))
			{
				A_1.AddValue(global::a.a("ᓀᓎᓎᓔᒽᓎᓡᓝ"), this.k);
			}
			if (this.w)
			{
				A_1.AddValue(global::a.a("ᒼᓑᓘᓠᓀᓎᓎᓔᒷᓞᓖᓋᓎᓛᓜ"), this.w);
			}
			if (!this.g)
			{
				A_1.AddValue(global::a.a("ᒯᓘᓛᓌᓎᒭᓛᓘᓙᒸᓗᒲᓗᓝᓎᓛᓟᓊᓕᓜ"), this.g);
			}
			if (this.b != TimescaleTiers.TwoTiers)
			{
				A_1.AddValue(global::a.a("ᒽᓒᓖᓎᓜᓌᓊᓕᓎᒽᓒᓎᓛᓜ"), this.b);
			}
			if (this.c.a())
			{
				A_1.AddValue(global::a.a("ᒫᓘᓝᓝᓘᓖᒽᓒᓎᓛ"), this.c);
			}
			if (this.b.a())
			{
				A_1.AddValue(global::a.a("ᒶᓒᓍᓍᓕᓎᒽᓒᓎᓛ"), this.b);
			}
			if (this.a.a())
			{
				A_1.AddValue(global::a.a("ᒽᓘᓙᒽᓒᓎᓛ"), this.a);
			}
			if (this.m != 5000)
			{
				A_1.AddValue(global::a.a("ᒽᓘᓘᓕᒽᓒᓙᒭᓎᓕᓊᓢ"), this.m);
			}
			if (this.ItemToolTip != ItemToolTip.UseToolTipText)
			{
				A_1.AddValue(global::a.a("ᒲᓝᓎᓖᒽᓘᓘᓕᒽᓒᓙ"), this.a);
			}
			if (this.ShouldSerializeWorkStartTime())
			{
				A_1.AddValue(global::a.a("ᓀᓘᓛᓔᒼᓝᓊᓛᓝᒽᓒᓖᓎ"), this.a);
			}
			if (this.ShouldSerializeWorkEndTime())
			{
				A_1.AddValue(global::a.a("ᓀᓘᓛᓔᒮᓗᓍᒽᓒᓖᓎ"), this.b);
			}
			DayOfWeek dayOfWeek = DayOfWeek.Monday | DayOfWeek.Tuesday | DayOfWeek.Wednesday | DayOfWeek.Thursday | DayOfWeek.Friday;
			if (this.a != dayOfWeek)
			{
				A_1.AddValue(global::a.a("ᓀᓘᓛᓔᓀᓎᓎᓔ"), this.a);
			}
			if (!this.p)
			{
				A_1.AddValue(global::a.a("ᒪᓕᓕᓘᓠᒮᓡᓙᓊᓗᓍᒻᓘᓠᒱᓎᓊᓍᓎᓛ"), this.p);
			}
			if (this.a != GroupMode.Default)
			{
				A_1.AddValue(global::a.a("ᒻᓘᓠᒱᓎᓊᓍᓎᓛᒰᓛᓘᓞᓙᒶᓘᓍᓎ"), this.a);
			}
			if (this.b != 120)
			{
				A_1.AddValue(global::a.a("ᒻᓘᓠᒱᓎᓊᓍᓎᓛᓀᓒᓍᓝᓑ"), this.b);
			}
			if (this.q)
			{
				A_1.AddValue(global::a.a("ᒼᓑᓘᓠᒵᓊᓜᓝᒰᓛᓘᓞᓙᒪᓜᒻᓘᓠᒱᓎᓊᓍᓎᓛ"), this.q);
			}
			if (!this.v)
			{
				A_1.AddValue(global::a.a("ᒶᓞᓕᓝᓒᒼᓎᓕᓎᓌᓝ"), this.v);
			}
			if (this.a != ItemLayoutMode.NewRowOnOverlap)
			{
				A_1.AddValue(global::a.a("ᒲᓝᓎᓖᒵᓊᓢᓘᓞᓝᒶᓘᓍᓎ"), this.ItemLayoutMode);
			}
			if (this.a != OwnerDrawnArea.None)
			{
				A_1.AddValue(global::a.a("ᒸᓠᓗᓎᓛᒭᓛᓊᓠᓗᒪᓛᓎᓊ"), this.a);
			}
			if (this.a != ItemSizeMode.TextBased)
			{
				A_1.AddValue(global::a.a("ᒲᓝᓎᓖᒼᓒᓣᓎᒶᓘᓍᓎ"), this.a);
			}
			if (this.a != null)
			{
				A_1.AddValue(global::a.a("ᒾᓜᓎᒬᓘᓖᓙᓊᓝᓒᓋᓕᓎᒽᓎᓡᓝᒻᓎᓗᓍᓎᓛᓒᓗᓐ"), this.a);
			}
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x0000AB51 File Offset: 0x00008D51
		private void l(JanusLayoutWriter A_1)
		{
			A_1.AddValue(global::a.a("ᒭᓛᓘᓙᒭᓘᓠᓗᒬᓊᓕᓎᓗᓍᓊᓛ"), this.a);
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x0000AB6C File Offset: 0x00008D6C
		private void m(JanusLayoutWriter A_1)
		{
			if (this.ShouldSerializeBackColor())
			{
				A_1.AddValue(global::a.a("ᒫᓊᓌᓔᒬᓘᓕᓘᓛ"), this.BackColor);
			}
			if (this.ShouldSerializeBlendColor())
			{
				A_1.AddValue(global::a.a("ᒫᓕᓎᓗᓍᒬᓘᓕᓘᓛ"), this.a);
			}
			if (this.ShouldSerializeGridLineColor())
			{
				A_1.AddValue(global::a.a("ᒰᓛᓒᓍᒵᓒᓗᓎᒬᓘᓕᓘᓛ"), this.b);
			}
			if (this.ShouldSerializeGroupRowsFormatStyle())
			{
				A_1.AddValue(global::a.a("ᒰᓛᓘᓞᓙᒻᓘᓠᓜᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.k);
			}
			if (this.ShouldSerializeItemsBarFormatStyle())
			{
				A_1.AddValue(global::a.a("ᒲᓝᓎᓖᓜᒫᓊᓛᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.h);
			}
			if (this.ShouldSerializeItemsFormatStyle())
			{
				A_1.AddValue(global::a.a("ᒲᓝᓎᓖᓜᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.c);
			}
			if (this.ShouldSerializeItemsEstimatedBarFormatStyle())
			{
				A_1.AddValue(global::a.a("ᒲᓝᓎᓖᓜᒮᓜᓝᓒᓖᓊᓝᓎᓍᒫᓊᓛᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.i);
			}
			if (this.ShouldSerializeLowerScaleTierFormatStyle())
			{
				A_1.AddValue(global::a.a("ᒵᓘᓠᓎᓛᒼᓌᓊᓕᓎᒽᓒᓎᓛᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.f);
			}
			if (this.ShouldSerializeUpperScaleTiersFormatStyle())
			{
				A_1.AddValue(global::a.a("ᒾᓙᓙᓎᓛᒼᓌᓊᓕᓎᒽᓒᓎᓛᓜᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.g);
			}
			if (this.e.ShouldSerialize())
			{
				A_1.AddValue(global::a.a("ᓀᓘᓛᓔᓒᓗᓐᒽᓒᓖᓎᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.e);
			}
			if (this.d.ShouldSerialize())
			{
				A_1.AddValue(global::a.a("ᒫᓊᓌᓔᓐᓛᓘᓞᓗᓍᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.d);
			}
			if (this.j.ShouldSerialize())
			{
				A_1.AddValue(global::a.a("ᒻᓘᓠᒱᓎᓊᓍᓎᓛᓜᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.j);
			}
			if (base.ShouldSerializeScrollBarStyle())
			{
				A_1.AddValue(global::a.a("ᒼᓌᓛᓘᓕᓕᒫᓊᓛᒼᓝᓢᓕᓎ"), this.a);
			}
			if (this.ShouldSerializeSelectedFormatStyle())
			{
				A_1.AddValue(global::a.a("ᒼᓎᓕᓎᓌᓝᓎᓍᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.a);
			}
			if (this.ShouldSerializeSelectedInactiveFormatStyle())
			{
				A_1.AddValue(global::a.a("ᒼᓎᓕᓎᓌᓝᓎᓍᒲᓗᓊᓌᓝᓒᓟᓎᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.b);
			}
			if (this.BackgroundImage != null)
			{
				A_1.AddValue(global::a.a("ᒫᓊᓌᓔᓐᓛᓘᓞᓗᓍᒲᓖᓊᓐᓎ"), this.BackgroundImage);
			}
			if (this.a != BackgroundImageDrawMode.Stretch)
			{
				A_1.AddValue(global::a.a("ᒫᓊᓌᓔᓐᓛᓘᓞᓗᓍᒲᓖᓊᓐᓎᒭᓛᓊᓠᒶᓘᓍᓎ"), this.a);
			}
			if (base.BorderStyle != BorderStyle.SunkenLight3D)
			{
				A_1.AddValue(global::a.a("ᒫᓘᓛᓍᓎᓛᒼᓝᓢᓕᓎ"), base.BorderStyle);
			}
			if (this.d != 255)
			{
				A_1.AddValue(global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒪᓕᓙᓑᓊ"), this.d);
			}
			if (this.a != AlphaMode.Opaque)
			{
				A_1.AddValue(global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒪᓕᓙᓑᓊᒶᓘᓍᓎ"), this.a);
			}
			if (this.b != AlphaMode.Empty)
			{
				A_1.AddValue(global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒫᓊᓌᓔᒬᓘᓕᓘᓛᒪᓕᓙᓑᓊᒶᓘᓍᓎ"), this.b);
			}
			if (this.a != 0f)
			{
				A_1.AddValue(global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒫᓕᓎᓗᓍ"), this.a);
			}
			if (this.c != AlphaMode.Empty)
			{
				A_1.AddValue(global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒯᓘᓛᓎᒬᓘᓕᓘᓛᒪᓕᓙᓑᓊᒶᓘᓍᓎ"), this.c);
			}
			if (this.c != -1)
			{
				A_1.AddValue(global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒲᓝᓎᓖᓜᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), this.c);
			}
			if (this.j.Length > 0)
			{
				A_1.AddValue(global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒲᓝᓎᓖᓜᒲᓖᓊᓐᓎᒴᓎᓢ"), this.j);
			}
			if (this.n != 20)
			{
				A_1.AddValue(global::a.a("ᒰᓛᓘᓞᓙᒲᓗᓍᓎᓗᓝ"), this.n);
			}
			if (this.a != Appearance.Light3D)
			{
				A_1.AddValue(global::a.a("ᒱᓎᓊᓍᓎᓛᒪᓙᓙᓎᓊᓛᓊᓗᓌᓎ"), this.a);
			}
			if (this.a != ItemsLineStyle.None)
			{
				A_1.AddValue(global::a.a("ᒲᓝᓎᓖᓜᒵᓒᓗᓎᒼᓝᓢᓕᓎ"), this.a);
			}
			if (this.a != GridLineStyle.SmallDots)
			{
				A_1.AddValue(global::a.a("ᒰᓛᓒᓍᒵᓒᓗᓎᒼᓝᓢᓕᓎ"), this.a);
			}
			if (this.a != GridLines.None)
			{
				A_1.AddValue(global::a.a("ᒰᓛᓒᓍᒵᓒᓗᓎᓜ"), this.a);
			}
			if (!base.FlatBorderColor.IsEmpty)
			{
				A_1.AddValue(global::a.a("ᒯᓕᓊᓝᒫᓘᓛᓍᓎᓛᒬᓘᓕᓘᓛ"), base.FlatBorderColor);
			}
			if (this.MaximumLabelLength != -1)
			{
				A_1.AddValue(global::a.a("ᒶᓊᓡᓒᓖᓞᓖᒵᓊᓋᓎᓕᓀᓒᓍᓝᓑ"), this.h);
			}
			if (!this.ShowItemsDurationBar)
			{
				A_1.AddValue(global::a.a("ᒼᓑᓘᓠᒲᓝᓎᓖᓜᒭᓞᓛᓊᓝᓒᓘᓗᒫᓊᓛ"), this.s);
			}
			if (this.ShowItemsEstimatedDurationBar)
			{
				A_1.AddValue(global::a.a("ᒼᓑᓘᓠᒲᓝᓎᓖᓜᒮᓜᓝᓒᓖᓊᓝᓎᓍᒭᓞᓛᓊᓝᓒᓘᓗᒫᓊᓛ"), this.t);
			}
			if (!this.u)
			{
				A_1.AddValue(global::a.a("ᒼᓑᓘᓠᒵᓊᓋᓎᓕ"), this.u);
			}
			if (base.ThemedAreas != ThemedArea.All)
			{
				A_1.AddValue(global::a.a("ᒽᓑᓎᓖᓎᓍᒪᓛᓎᓊᓜ"), base.ThemedAreas);
			}
			if (this.ShouldSerializeWatermarkImage())
			{
				A_1.AddValue(global::a.a("ᓀᓊᓝᓎᓛᓖᓊᓛᓔᒲᓖᓊᓐᓎ"), this.a);
			}
			if (!this.Font.Equals(Control.DefaultFont))
			{
				A_1.AddValue(global::a.a("ᒯᓘᓗᓝ"), this.Font);
			}
			if (base.VisualStyle != VisualStyle.Standard)
			{
				A_1.AddValue(global::a.a("ᒿᓒᓜᓞᓊᓕᒼᓝᓢᓕᓎ"), base.VisualStyle);
			}
			if (base.VisualStyleAreas.a())
			{
				A_1.AddValue(global::a.a("ᒿᓒᓜᓞᓊᓕᒼᓝᓢᓕᓎᒪᓛᓎᓊᓜ"), base.VisualStyleAreas);
			}
		}

		// Token: 0x060000EA RID: 234 RVA: 0x0000B0E1 File Offset: 0x000092E1
		private new void a(JanusLayoutReader A_1, string A_2, TimeLineFormatStyle A_3)
		{
			A_3.Reset();
			A_1.DeserializeObject(A_2, A_3);
		}

		// Token: 0x060000EB RID: 235 RVA: 0x0000B0F4 File Offset: 0x000092F4
		private void c(JanusLayoutReader A_1)
		{
			this.a(A_1, global::a.a("ᒰᓛᓘᓞᓙᒻᓘᓠᓜᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.k);
			this.a(A_1, global::a.a("ᒲᓝᓎᓖᓜᒫᓊᓛᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.h);
			this.a(A_1, global::a.a("ᒲᓝᓎᓖᓜᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.c);
			this.a(A_1, global::a.a("ᒲᓝᓎᓖᓜᒮᓜᓝᓒᓖᓊᓝᓎᓍᒫᓊᓛᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.i);
			this.a(A_1, global::a.a("ᒵᓘᓠᓎᓛᒼᓌᓊᓕᓎᒽᓒᓎᓛᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.f);
			this.a(A_1, global::a.a("ᒾᓙᓙᓎᓛᒼᓌᓊᓕᓎᒽᓒᓎᓛᓜᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.g);
			this.a(A_1, global::a.a("ᒼᓎᓕᓎᓌᓝᓎᓍᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.a);
			this.a(A_1, global::a.a("ᒼᓎᓕᓎᓌᓝᓎᓍᒲᓗᓊᓌᓝᓒᓟᓎᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.b);
			this.a(A_1, global::a.a("ᓀᓘᓛᓔᓒᓗᓐᒽᓒᓖᓎᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.e);
			this.a(A_1, global::a.a("ᒫᓊᓌᓔᓐᓛᓘᓞᓗᓍᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.d);
			this.a(A_1, global::a.a("ᒻᓘᓠᒱᓎᓊᓍᓎᓛᓜᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.j);
			this.BackgroundImage = (Image)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒫᓊᓌᓔᓐᓛᓘᓞᓗᓍᒲᓖᓊᓐᓎ"), typeof(Image), null);
			this.a = (BackgroundImageDrawMode)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒫᓊᓌᓔᓐᓛᓘᓞᓗᓍᒲᓖᓊᓐᓎᒭᓛᓊᓠᒶᓘᓍᓎ"), typeof(BackgroundImageDrawMode), BackgroundImageDrawMode.Stretch);
			base.BorderStyle = (BorderStyle)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒫᓘᓛᓍᓎᓛᒼᓝᓢᓕᓎ"), typeof(BorderStyle), BorderStyle.SunkenLight3D);
			this.d = (int)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒪᓕᓙᓑᓊ"), typeof(int), 255);
			this.a = (AlphaMode)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒪᓕᓙᓑᓊᒶᓘᓍᓎ"), typeof(AlphaMode), AlphaMode.Opaque);
			this.b = (AlphaMode)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒫᓊᓌᓔᒬᓘᓕᓘᓛᒪᓕᓙᓑᓊᒶᓘᓍᓎ"), typeof(AlphaMode), AlphaMode.Empty);
			this.a = (float)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒫᓕᓎᓗᓍ"), typeof(float), 0f);
			this.c = (AlphaMode)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒯᓘᓛᓎᒬᓘᓕᓘᓛᒪᓕᓙᓑᓊᒶᓘᓍᓎ"), typeof(AlphaMode), AlphaMode.Empty);
			this.c = (int)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒲᓝᓎᓖᓜᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), typeof(int), -1);
			this.j = (string)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒲᓝᓎᓖᓜᒲᓖᓊᓐᓎᒴᓎᓢ"), typeof(string), global::a.a(""));
			this.n = (int)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒰᓛᓘᓞᓙᒲᓗᓍᓎᓗᓝ"), typeof(int), 20);
			this.a = (Appearance)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒱᓎᓊᓍᓎᓛᒪᓙᓙᓎᓊᓛᓊᓗᓌᓎ"), typeof(Appearance), Appearance.Light3D);
			this.a = (ItemsLineStyle)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒲᓝᓎᓖᓜᒵᓒᓗᓎᒼᓝᓢᓕᓎ"), typeof(ItemsLineStyle), ItemsLineStyle.None);
			this.a = (GridLineStyle)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒰᓛᓒᓍᒵᓒᓗᓎᒼᓝᓢᓕᓎ"), typeof(GridLineStyle), GridLineStyle.SmallDots);
			this.a = (GridLines)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒰᓛᓒᓍᒵᓒᓗᓎᓜ"), typeof(GridLines), GridLines.None);
			this.h = (int)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒶᓊᓡᓒᓖᓞᓖᒵᓊᓋᓎᓕᓀᓒᓍᓝᓑ"), typeof(int), -1);
			this.BackColor = (Color)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒫᓊᓌᓔᒬᓘᓕᓘᓛ"), typeof(Color), SystemColors.Window);
			this.a = (Color)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒫᓕᓎᓗᓍᒬᓘᓕᓘᓛ"), typeof(Color), Color.Empty);
			this.b = (Color)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒰᓛᓒᓍᒵᓒᓗᓎᒬᓘᓕᓘᓛ"), typeof(Color), Color.Empty);
			this.s = (bool)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒼᓑᓘᓠᒲᓝᓎᓖᓜᒭᓞᓛᓊᓝᓒᓘᓗᒫᓊᓛ"), typeof(bool), true);
			this.t = (bool)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒼᓑᓘᓠᒲᓝᓎᓖᓜᒮᓜᓝᓒᓖᓊᓝᓎᓍᒭᓞᓛᓊᓝᓒᓘᓗᒫᓊᓛ"), typeof(bool), false);
			base.FlatBorderColor = (Color)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒯᓕᓊᓝᒫᓘᓛᓍᓎᓛᒬᓘᓕᓘᓛ"), typeof(Color), Color.Empty);
			this.u = (bool)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒼᓑᓘᓠᒵᓊᓋᓎᓕ"), typeof(bool), true);
			base.ThemedAreas = (ThemedArea)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒽᓑᓎᓖᓎᓍᒪᓛᓎᓊᓜ"), typeof(ThemedArea), ThemedArea.All);
			this.Font = (Font)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒯᓘᓗᓝ"), typeof(Font), this.Font);
			this.a.Reset();
			A_1.DeserializeObject(global::a.a("ᒼᓌᓛᓘᓕᓕᒫᓊᓛᒼᓝᓢᓕᓎ"), this.a);
			this.ResetWatermarkImage();
			A_1.DeserializeObject(global::a.a("ᓀᓊᓝᓎᓛᓖᓊᓛᓔᒲᓖᓊᓐᓎ"), this.a);
			A_1.DeserializeObject(global::a.a("ᒿᓒᓜᓞᓊᓕᒼᓝᓢᓕᓎᒪᓛᓎᓊᓜ"), this.a);
			base.VisualStyle = (VisualStyle)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒿᓒᓜᓞᓊᓕᒼᓝᓢᓕᓎ"), typeof(VisualStyle), VisualStyle.Standard);
			this.k();
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060000EC RID: 236 RVA: 0x0000B6D4 File Offset: 0x000098D4
		// (set) Token: 0x060000ED RID: 237 RVA: 0x0000B6DC File Offset: 0x000098DC
		[Description("Specifies whether the current date-time will be highlighted")]
		[DefaultValue(false)]
		public bool HighlightCurrentTime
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
					this.ac();
					base.Invalidate();
				}
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060000EE RID: 238 RVA: 0x0000B6FA File Offset: 0x000098FA
		// (set) Token: 0x060000EF RID: 239 RVA: 0x0000B704 File Offset: 0x00009904
		[DefaultValue(null)]
		[Browsable(false)]
		public TimeLineItem CurrentItem
		{
			get
			{
				return this.f;
			}
			set
			{
				if (value != null && !this.a.Contains(value))
				{
					throw new ArgumentException(global::a.a("ᒽᓑᓎᒉᓟᓊᓕᓞᓎᒉᓖᓞᓜᓝᒉᓋᓎᒉᓒᓗᒉᓝᓑᓎᒉᒲᓝᓎᓖᓜᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗ"));
				}
				this.b(FocusZone.Items);
				this.c = null;
				this.f = value;
				if (value != null)
				{
					this.EnsureVisible(value);
					this.k(value);
				}
				if (value != null)
				{
					this.c = this.a((int)this.f.a.Location.X, (int)this.f.a.Location.Y);
				}
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060000F0 RID: 240 RVA: 0x0000B799 File Offset: 0x00009999
		// (set) Token: 0x060000F1 RID: 241 RVA: 0x0000B7A4 File Offset: 0x000099A4
		[DefaultValue(null)]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public TimeLineLayout CurrentLayout
		{
			get
			{
				return this.a;
			}
			set
			{
				if (value != null && value.a() != this)
				{
					throw new InvalidOperationException(global::a.a("ᒽᓑᓎᒉᓕᓊᓢᓘᓞᓝᒉᓖᓞᓜᓝᒉᓋᓎᓕᓘᓗᓐᒉᓝᓘᒉᓝᓑᓎᒉᒵᓊᓢᓘᓞᓝᓜᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒉᓘᓏᒉᓝᓑᓎᒉᓌᓘᓗᓝᓛᓘᓕ"));
				}
				if (value != null && !value.a())
				{
					throw new InvalidOperationException(global::a.a("ᒲᓗᓌᓛᓎᓖᓎᓗᓝᓊᓕᒉᓕᓊᓢᓘᓞᓝᓜᒉᓌᓊᓗᒉᓋᓎᒉᓕᓘᓊᓍᓎᓍᒉᓘᓗᓕᓢᒉᓠᓑᓎᓗᒉᓝᓑᓎᓢᒉᓊᓛᓎᒉᓌᓘᓗᓝᓊᓒᓗᓎᓍᒉᓒᓗᒉᓝᓑᓎᒉᓕᓊᓢᓘᓞᓝᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒉᓘᓏᒉᓊᒉᓜᓝᓊᓗᓍᓊᓕᓘᓗᓎᒉᓕᓊᓢᓘᓞᓝᒗ"));
				}
				if (this.a != value)
				{
					CancelEventArgs cancelEventArgs = new CancelEventArgs(false);
					this.OnCurrentLayoutChanging(cancelEventArgs);
					if (cancelEventArgs.Cancel)
					{
						return;
					}
					if (this.a != null)
					{
						this.a.a(null);
						this.a.a = false;
					}
					this.a = value;
					if (this.a != null)
					{
						this.a.a(this);
					}
					if (this.I)
					{
						return;
					}
					this.i();
					this.T();
				}
			}
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x0000B858 File Offset: 0x00009A58
		private new void i()
		{
			this.b = this.a;
			TimeLineLayout timeLineLayout = null;
			if (this.a != null)
			{
				timeLineLayout = this.a.a();
			}
			if (timeLineLayout == null || timeLineLayout.LayoutString == global::a.a(""))
			{
				this.a(new JanusLayoutReader(), (PersistenceMode)0);
				this.a(null, new BindingMemberInfo(global::a.a("")), true);
			}
			else
			{
				JanusLayoutReader janusLayoutReader = JanusLayoutReader.FromLayout(timeLineLayout);
				PropertyValue propertyValue = janusLayoutReader[global::a.a("ᒽᓒᓖᓎᒵᓒᓗᓎᒵᓊᓢᓘᓞᓝᒭᓊᓝᓊ")];
				this.U();
				if (propertyValue != null)
				{
					propertyValue.DeserializeObject(this);
				}
				this.a(this.a.DataSource, new BindingMemberInfo(this.a.DataMember), true);
				if (!this.I)
				{
					this.OnLayoutLoad(EventArgs.Empty);
				}
			}
			this.OnCurrentLayoutChanged(EventArgs.Empty);
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x0000B930 File Offset: 0x00009B30
		public void LoadLayout(TimeLineLayout layout)
		{
			if (layout == null || layout.LayoutString == global::a.a(""))
			{
				throw new ArgumentNullException();
			}
			if (!layout.a())
			{
				throw new InvalidOperationException(global::a.a("ᒲᓗᓌᓛᓎᓖᓎᓗᓝᓊᓕᒉᓕᓊᓢᓘᓞᓝᓜᒉᓌᓊᓗᒉᓋᓎᒉᓕᓘᓊᓍᓎᓍᒉᓘᓗᓕᓢᒉᓠᓑᓎᓗᒉᓝᓑᓎᓢᒉᓊᓛᓎᒉᓌᓘᓗᓝᓊᓒᓗᓎᓍᒉᓒᓗᒉᓝᓑᓎᒉᓕᓊᓢᓘᓞᓝᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒉᓘᓏᒉᓊᒉᓜᓝᓊᓗᓍᓊᓕᓘᓗᓎᒉᓕᓊᓢᓘᓞᓝᒗ"));
			}
			layout = layout.a();
			JanusLayoutReader janusLayoutReader = JanusLayoutReader.FromLayout(layout);
			PropertyValue propertyValue = janusLayoutReader[global::a.a("ᒽᓒᓖᓎᒵᓒᓗᓎᒵᓊᓢᓘᓞᓝᒭᓊᓝᓊ")];
			if (propertyValue != null)
			{
				this.a(propertyValue.GetLayoutReader(), layout.a());
				this.a(this.d, this.a, true);
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060000F4 RID: 244 RVA: 0x0000B9BD File Offset: 0x00009BBD
		// (set) Token: 0x060000F5 RID: 245 RVA: 0x0000B9E8 File Offset: 0x00009BE8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Localizable(true)]
		[Browsable(false)]
		public string LayoutData
		{
			get
			{
				if (this.a != null)
				{
					this.a.Update();
					return global::a.a("");
				}
				return this.b(PersistenceMode.Fields | PersistenceMode.StoredFilters | PersistenceMode.FilterCondition | PersistenceMode.GroupHeaderTotals | PersistenceMode.InternalImageList | PersistenceMode.FormatConditions | PersistenceMode.Groups | PersistenceMode.WorkingHourSchema);
			}
			set
			{
				if (value != null && value != global::a.a(""))
				{
					try
					{
						JanusLayoutReader janusLayoutReader = JanusLayoutReader.FromString(value);
						PropertyValue propertyValue = janusLayoutReader[global::a.a("ᒽᓒᓖᓎᒵᓒᓗᓎᒵᓊᓢᓘᓞᓝᒭᓊᓝᓊ")];
						this.a(propertyValue.GetLayoutReader(), PersistenceMode.Fields | PersistenceMode.StoredFilters | PersistenceMode.FilterCondition | PersistenceMode.GroupHeaderTotals | PersistenceMode.InternalImageList | PersistenceMode.FormatConditions | PersistenceMode.Groups | PersistenceMode.WorkingHourSchema);
						return;
					}
					catch (Exception innerException)
					{
						throw new ArgumentException(global::a.a("ᒵᓊᓢᓘᓞᓝᒭᓊᓝᓊᒉᓜᓝᓛᓎᓊᓖᒉᓒᓜᒉᓒᓗᓟᓊᓕᓒᓍᒉᓘᓛᒉᓌᓘᓛᓛᓞᓙᓝᓎᓍᒗ"), global::a.a("ᓟᓊᓕᓞᓎ"), innerException);
					}
				}
				this.a(new JanusLayoutReader(), (PersistenceMode)0);
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x060000F6 RID: 246 RVA: 0x0000BA70 File Offset: 0x00009C70
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public TimeLineLayoutCollection Layouts
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x060000F7 RID: 247 RVA: 0x0000BA78 File Offset: 0x00009C78
		// (set) Token: 0x060000F8 RID: 248 RVA: 0x0000BAE4 File Offset: 0x00009CE4
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		[Browsable(false)]
		public TimeLineLayout DesignTimeLayout
		{
			get
			{
				if (this.ShouldSerializeDesignTimeLayout())
				{
					TimeLineLayout timeLineLayout = new TimeLineLayout();
					timeLineLayout.b = this;
					timeLineLayout.a(PersistenceMode.Fields | PersistenceMode.StoredFilters | PersistenceMode.FilterCondition | PersistenceMode.GroupHeaderTotals | PersistenceMode.InternalImageList | PersistenceMode.FormatConditions | PersistenceMode.Groups | PersistenceMode.WorkingHourSchema);
					JanusLayoutWriter janusLayoutWriter = new JanusLayoutWriter();
					this.a(janusLayoutWriter, timeLineLayout.a());
					JanusLayoutWriter.StoreInLayout(global::a.a("ᒽᓒᓖᓎᒵᓒᓗᓎᒵᓊᓢᓘᓞᓝᒭᓊᓝᓊ"), janusLayoutWriter, timeLineLayout);
					timeLineLayout.DataMember = this.DataMember;
					timeLineLayout.DataSource = this.DataSource;
					return timeLineLayout;
				}
				return null;
			}
			set
			{
				if (value != null)
				{
					value.a(PersistenceMode.Fields | PersistenceMode.StoredFilters | PersistenceMode.FilterCondition | PersistenceMode.GroupHeaderTotals | PersistenceMode.InternalImageList | PersistenceMode.FormatConditions | PersistenceMode.Groups | PersistenceMode.WorkingHourSchema);
				}
				this.LoadLayout(value);
			}
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x0000BAFC File Offset: 0x00009CFC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeDesignTimeLayout()
		{
			return (this.Fields.Count > 0 && (this.a == null || (this.a.a() & PersistenceMode.Fields) == (PersistenceMode)0)) || (this.Groups.Count > 0 && (this.a == null || (this.a.a() & PersistenceMode.Groups) == (PersistenceMode)0)) || (this.GroupHeaderTotals.Count > 0 && (this.a == null || (this.a.a() & PersistenceMode.GroupHeaderTotals) == (PersistenceMode)0)) || (this.StoredFilters.Count > 0 && (this.a == null || (this.a.a() & PersistenceMode.StoredFilters) == (PersistenceMode)0)) || (this.FilterCondition != null && (this.a == null || (this.a.a() & PersistenceMode.FilterCondition) == (PersistenceMode)0)) || (this.a != null && this.a.Images.Count > 0 && (this.a == null || (this.a.a() & PersistenceMode.InternalImageList) == (PersistenceMode)0)) || ((this.a.WorkingHoursRange.Count > 0 || this.a.Exceptions.Count > 0) && (this.a == null || (this.a.a() & PersistenceMode.WorkingHourSchema) == (PersistenceMode)0));
		}

		// Token: 0x060000FA RID: 250 RVA: 0x0000BC43 File Offset: 0x00009E43
		public TimeLineLayout GetLayout()
		{
			return this.a(PersistenceMode.All);
		}

		// Token: 0x060000FB RID: 251 RVA: 0x0000BC50 File Offset: 0x00009E50
		internal new TimeLineLayout a(PersistenceMode A_1)
		{
			TimeLineLayout timeLineLayout = new TimeLineLayout();
			JanusLayoutWriter janusLayoutWriter = new JanusLayoutWriter();
			this.a(janusLayoutWriter, timeLineLayout.a());
			JanusLayoutWriter.StoreInLayout(global::a.a("ᒽᓒᓖᓎᒵᓒᓗᓎᒵᓊᓢᓘᓞᓝᒭᓊᓝᓊ"), janusLayoutWriter, timeLineLayout);
			timeLineLayout.DataMember = this.DataMember;
			timeLineLayout.DataSource = this.DataSource;
			return timeLineLayout;
		}

		// Token: 0x060000FC RID: 252 RVA: 0x0000BCA0 File Offset: 0x00009EA0
		internal new string b(PersistenceMode A_1)
		{
			JanusLayoutWriter janusLayoutWriter = new JanusLayoutWriter();
			this.a(janusLayoutWriter, A_1);
			PropertyValue root = new PropertyValue(global::a.a("ᒽᓒᓖᓎᒵᓒᓗᓎᒵᓊᓢᓘᓞᓝᒭᓊᓝᓊ"), new RawXML(janusLayoutWriter.ToString()));
			JanusLayoutWriter janusLayoutWriter2 = new JanusLayoutWriter(root, false);
			return janusLayoutWriter2.ToString();
		}

		// Token: 0x060000FD RID: 253 RVA: 0x0000BCEC File Offset: 0x00009EEC
		public void LoadLayoutFile(Stream stream)
		{
			JanusLayoutReader janusLayoutReader = JanusLayoutReader.FromStream(stream);
			PropertyValue propertyValue = janusLayoutReader[global::a.a("ᒽᓒᓖᓎᒵᓒᓗᓎᒵᓊᓢᓘᓞᓝᒯᓒᓕᓎ")];
			if (propertyValue != null)
			{
				this.CurrentLayout = null;
				JanusLayoutReader layoutReader = propertyValue.GetLayoutReader();
				this.a(layoutReader, (PersistenceMode)0);
				this.a.Clear();
				propertyValue = layoutReader[global::a.a("ᒵᓊᓢᓘᓞᓝᓜ")];
				if (propertyValue != null)
				{
					propertyValue.DeserializeObject(this.a);
				}
				TimeLineLayout timeLineLayout = this.a.b();
				if (timeLineLayout != null)
				{
					this.CurrentLayout = timeLineLayout;
					return;
				}
				this.CurrentLayout = null;
				this.OnLayoutLoad(EventArgs.Empty);
			}
		}

		// Token: 0x060000FE RID: 254 RVA: 0x0000BD80 File Offset: 0x00009F80
		public void SaveLayoutFile(Stream stream)
		{
			if (this.a != null)
			{
				this.a.Update();
			}
			JanusLayoutWriter janusLayoutWriter = new JanusLayoutWriter(new PropertyValue(global::a.a("ᒽᓒᓖᓎᒵᓒᓗᓎᒵᓊᓢᓘᓞᓝᒯᓒᓕᓎ"), this)
			{
				LayoutType = global::a.a("ᒳᓊᓗᓞᓜᒗᓀᓒᓗᓍᓘᓠᓜᒗᒽᓒᓖᓎᒵᓒᓗᓎᒗᒽᓒᓖᓎᒵᓒᓗᓎ")
			}, true);
			janusLayoutWriter.FillStream(stream);
		}

		// Token: 0x060000FF RID: 255 RVA: 0x0000BDD0 File Offset: 0x00009FD0
		public void SaveItems(Stream stream)
		{
			this.k = false;
			PropertyValue root = new PropertyValue(global::a.a("ᒽᓒᓖᓎᒵᓒᓗᓎ"), this);
			JanusLayoutWriter janusLayoutWriter = new JanusLayoutWriter(root, true);
			janusLayoutWriter.FillStream(stream);
			this.k = true;
		}

		// Token: 0x06000100 RID: 256 RVA: 0x0000BE0B File Offset: 0x0000A00B
		public void LoadItems(Stream stream)
		{
			this.LoadItems(stream, true);
		}

		// Token: 0x06000101 RID: 257 RVA: 0x0000BE18 File Offset: 0x0000A018
		public void LoadItems(Stream stream, bool overwriteFields)
		{
			this.m = true;
			this.l = false;
			this.n = overwriteFields;
			this.DataSource = null;
			if (this.n)
			{
				this.Fields.Clear();
			}
			JanusLayoutReader janusLayoutReader = JanusLayoutReader.FromStream(stream);
			PropertyValue propertyValue = janusLayoutReader[global::a.a("ᒽᓒᓖᓎᒵᓒᓗᓎ")];
			if (propertyValue != null)
			{
				propertyValue.DeserializeObject(this);
			}
			this.T();
			this.OnItemsLoaded(EventArgs.Empty);
			this.l = true;
			this.m = false;
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06000102 RID: 258 RVA: 0x0000BE95 File Offset: 0x0000A095
		// (set) Token: 0x06000103 RID: 259 RVA: 0x0000BE9D File Offset: 0x0000A09D
		[Description("Specifies how the width of the items will be calculated")]
		[DefaultValue(ItemSizeMode.TextBased)]
		[Category("Timeline Items")]
		public ItemSizeMode ItemSizeMode
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(ItemSizeMode), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.a != value)
				{
					this.a = value;
					this.U();
					this.P();
				}
			}
		}

		// Token: 0x06000104 RID: 260 RVA: 0x0000BED8 File Offset: 0x0000A0D8
		public TimeLineLayout FindLayout(string key)
		{
			return this.a(this.Layouts, key);
		}

		// Token: 0x06000105 RID: 261 RVA: 0x0000BEE8 File Offset: 0x0000A0E8
		private new TimeLineLayout a(TimeLineLayoutCollection A_1, string A_2)
		{
			foreach (object obj in A_1)
			{
				TimeLineLayout timeLineLayout = (TimeLineLayout)obj;
				if (string.Compare(timeLineLayout.Key, A_2, true, CultureInfo.InvariantCulture) == 0)
				{
					return timeLineLayout;
				}
				TimeLineLayout timeLineLayout2 = this.a(timeLineLayout.ChildLayouts, A_2);
				if (timeLineLayout2 != null)
				{
					return timeLineLayout2;
				}
			}
			return null;
		}

		// Token: 0x06000106 RID: 262 RVA: 0x0000BF68 File Offset: 0x0000A168
		private new void j()
		{
			DateTimeFormatInfo currentInfo = DateTimeFormatInfo.CurrentInfo;
			StringFormat stringFormat = new StringFormat();
			stringFormat.FormatFlags |= StringFormatFlags.NoWrap;
			string text = global::a.a("");
			string text2 = this.ao();
			int num = 0;
			int num2 = 1;
			int month = 1;
			DateTime dateTime = new DateTime(8888, 1, 1);
			for (int i = 0; i < 7; i++)
			{
				text = dateTime.ToString(global::a.a("ᓍᓍᓍᓍ"));
				int num3 = TextRenderer.MeasureText(text, this.BottomTier.Font, Size.Empty).Width + 1;
				if (num3 > num)
				{
					num = num3;
					num2 = (int)dateTime.DayOfWeek;
				}
				dateTime = dateTime.AddDays(1.0);
			}
			num = 0;
			for (int j = 0; j < 12; j++)
			{
				text = dateTime.ToString(global::a.a("ᒶᒶᒶᒶ"));
				int num4 = TextRenderer.MeasureText(text, this.BottomTier.Font, Size.Empty).Width + 1;
				if (num4 > num)
				{
					num = num4;
					month = dateTime.Month;
				}
				dateTime = dateTime.AddMonths(1);
			}
			dateTime = new DateTime(8888, month, 20, 10, 58, 58, 58);
			int num5 = 0;
			while (num5 < 7 && dateTime.DayOfWeek != (DayOfWeek)num2)
			{
				dateTime.AddDays(1.0);
				num5++;
			}
			string text3 = global::a.a("");
			if (text2 == global::a.a("ᓀ"))
			{
				text3 = currentInfo.GetAbbreviatedDayName((DayOfWeek)num2);
			}
			else
			{
				try
				{
					if (text2.Length > 0)
					{
						text3 = dateTime.ToString(text2, Application.CurrentCulture);
						if (text2.IndexOf(global::a.a("ᓀ"), 0) >= 0)
						{
							string abbreviatedDayName = currentInfo.GetAbbreviatedDayName((DayOfWeek)num2);
							text3 = text3.Replace(global::a.a("ᓀ"), abbreviatedDayName);
						}
					}
					else
					{
						text3 = text2;
					}
				}
				catch
				{
					text3 = text2;
				}
			}
			if (this.w && this.BottomTier.Interval == TimeLineInterval.Week)
			{
				text3 = this.k + global::a.a("ᒉᒡᒡᒣᒉ") + text3;
			}
			this.a = TextRenderer.MeasureText(text3, this.BottomTier.Font, Size.Empty).Width + 4;
			this.a += this.a / 10;
			this.a = (int)((double)this.a * (double)this.o / 100.0);
			stringFormat.Dispose();
			stringFormat = null;
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x06000107 RID: 263 RVA: 0x0000C1F8 File Offset: 0x0000A3F8
		// (set) Token: 0x06000108 RID: 264 RVA: 0x0000C208 File Offset: 0x0000A408
		[Editor("System.Windows.Forms.Design.DataMemberListEditor, System.Design", typeof(UITypeEditor))]
		[Description("The name of a list in a data source from which the control displays its data.")]
		[DefaultValue("")]
		[Category("Data")]
		public string DataMember
		{
			get
			{
				return this.a.BindingMember;
			}
			set
			{
				BindingMemberInfo bindingMemberInfo = this.a;
				try
				{
					if (this.s())
					{
						this.a = new BindingMemberInfo(value);
					}
					this.a(this.d, new BindingMemberInfo(value), false);
				}
				catch (Exception)
				{
					this.a = bindingMemberInfo;
					throw new InvalidOperationException();
				}
			}
		}

		// Token: 0x06000109 RID: 265 RVA: 0x0000C264 File Offset: 0x0000A464
		private new void b(object A_1, EventArgs A_2)
		{
			this.a(this.e, new BindingMemberInfo(this.b), true);
			ISupportInitializeNotification supportInitializeNotification = this.e as ISupportInitializeNotification;
			if (supportInitializeNotification != null)
			{
				supportInitializeNotification.Initialized -= this.b;
			}
			this.e = null;
			this.b = null;
		}

		// Token: 0x0600010A RID: 266 RVA: 0x0000C2B8 File Offset: 0x0000A4B8
		private new void a(object A_1, BindingMemberInfo A_2, bool A_3)
		{
			ISupportInitializeNotification supportInitializeNotification = A_1 as ISupportInitializeNotification;
			if (supportInitializeNotification != null && !supportInitializeNotification.IsInitialized)
			{
				if (this.e != null)
				{
					ISupportInitializeNotification supportInitializeNotification2 = this.e as ISupportInitializeNotification;
					if (supportInitializeNotification2 != null)
					{
						supportInitializeNotification2.Initialized -= this.b;
					}
				}
				this.e = A_1;
				this.b = A_2.BindingMember;
				supportInitializeNotification.Initialized += this.b;
				return;
			}
			this.b(A_1 == null);
			CurrencyManager a_ = null;
			if (!this.s())
			{
				if (A_1 != null)
				{
					a_ = (CurrencyManager)this.l()[A_1, A_2.BindingMember];
				}
				this.a = A_2;
				this.d = A_1;
			}
			else
			{
				if (this.a == null)
				{
					this.t();
				}
				a_ = (CurrencyManager)this.l()[this.a];
			}
			this.a(a_);
		}

		// Token: 0x0600010B RID: 267 RVA: 0x0000C398 File Offset: 0x0000A598
		private new void k()
		{
			Office2007ControlRenderer a_ = null;
			if (base.VisualStyle == VisualStyle.Office2007)
			{
				a_ = Office2007SchemeInformation.GetControlRenderer(JNSAP.a(base.Office2007ColorScheme), base.Office2007CustomColor);
			}
			this.g.a(base.VisualStyle, base.k(), a_);
			this.f.a(base.VisualStyle, base.k(), a_);
			this.k.a(base.VisualStyle, base.k(), a_);
			this.j.a(base.VisualStyle, base.k(), a_);
			this.a.a(base.VisualStyle, base.k(), a_);
			this.b.a(base.VisualStyle, base.k(), a_);
			this.c.a(base.VisualStyle, base.k(), a_);
			if (this.a != null)
			{
				this.a.y();
			}
			base.Invalidate();
		}

		// Token: 0x0600010C RID: 268 RVA: 0x0000C488 File Offset: 0x0000A688
		internal override void OnAreaStyleChanged(EventArgs e)
		{
			this.k();
			if (base.q() != null)
			{
				base.q().a(base.VisualStyle);
				base.q().a(base.Office2007ColorScheme);
				base.q().a(base.Office2007CustomColor);
			}
			if (base.p() != null)
			{
				base.p().a(base.VisualStyle);
				base.p().a(base.Office2007ColorScheme);
				base.p().a(base.Office2007CustomColor);
			}
			this.U();
		}

		// Token: 0x0600010D RID: 269 RVA: 0x0000C518 File Offset: 0x0000A718
		private new void a(TimeLineFormatStyle A_1, VisualStyle A_2)
		{
			if (A_1.a != A_2)
			{
				Office2007ControlRenderer a_ = null;
				if (A_2 == VisualStyle.Office2007)
				{
					a_ = Office2007SchemeInformation.GetControlRenderer(JNSAP.a(base.Office2007ColorScheme), base.Office2007CustomColor);
				}
				A_1.a(A_2, base.k(), a_);
			}
		}

		// Token: 0x0600010E RID: 270 RVA: 0x0000C55C File Offset: 0x0000A75C
		internal override void InvalidateAreasStyle(ThemedArea invalidArea)
		{
			if (invalidArea == ThemedArea.Border)
			{
				base.InvalidateAreasStyle(invalidArea);
				this.U();
				return;
			}
			VisualStyle visualStyle = this.a(invalidArea);
			if (invalidArea <= ThemedArea.LowerTierScale)
			{
				if (invalidArea != ThemedArea.GroupRows)
				{
					if (invalidArea == ThemedArea.LowerTierScale)
					{
						this.a(this.LowerScaleTierFormatStyle, visualStyle);
					}
				}
				else
				{
					this.a(this.k, visualStyle);
				}
			}
			else if (invalidArea != ThemedArea.UpperTierScale)
			{
				if (invalidArea == ThemedArea.DropDownCalendar)
				{
					this.a.a(visualStyle);
					this.a.l();
				}
			}
			else
			{
				this.a(this.UpperScaleTiersFormatStyle, visualStyle);
			}
			base.Invalidate(true);
		}

		// Token: 0x0600010F RID: 271 RVA: 0x0000C5EA File Offset: 0x0000A7EA
		protected override void OnSystemColorsChanged(EventArgs e)
		{
			base.OnSystemColorsChanged(e);
			this.k();
			if (this.a != null)
			{
				this.a.y();
			}
			base.Invalidate();
		}

		// Token: 0x06000110 RID: 272 RVA: 0x0000C612 File Offset: 0x0000A812
		private new void c(object A_1, EventArgs A_2)
		{
			this.a(null, new BindingMemberInfo(global::a.a("")), true);
		}

		// Token: 0x06000111 RID: 273 RVA: 0x0000C62B File Offset: 0x0000A82B
		private BindingContext l()
		{
			if (this.a == null)
			{
				this.a = new BindingContext();
			}
			return this.a;
		}

		// Token: 0x06000112 RID: 274 RVA: 0x0000C648 File Offset: 0x0000A848
		private new bool a(BindingMemberInfo A_1)
		{
			if (this.a == null)
			{
				return false;
			}
			PropertyDescriptorCollection itemProperties = this.a.GetItemProperties();
			int count = itemProperties.Count;
			bool result = false;
			for (int i = 0; i < count; i++)
			{
				if (!typeof(IList).IsAssignableFrom(itemProperties[i].PropertyType) && string.Compare(itemProperties[i].Name, A_1.BindingField, true) == 0)
				{
					result = true;
					break;
				}
			}
			return result;
		}

		// Token: 0x06000113 RID: 275 RVA: 0x0000C6BD File Offset: 0x0000A8BD
		internal new CurrencyManager m()
		{
			return this.a;
		}

		// Token: 0x06000114 RID: 276 RVA: 0x0000C6C8 File Offset: 0x0000A8C8
		internal new void a(CurrencyManager A_1)
		{
			if (this.a != A_1)
			{
				if (this.a != null)
				{
					this.a.ItemChanged -= this.a;
				}
				this.a = A_1;
				if (this.a != null)
				{
					this.a.ItemChanged += this.a;
					this.a.BindableRootList = new JNSV(this.a);
				}
				this.an();
				this.U();
				this.P();
			}
		}

		// Token: 0x06000115 RID: 277 RVA: 0x0000C74C File Offset: 0x0000A94C
		private new void a(object A_1, ItemChangedEventArgs A_2)
		{
			if (A_2.Index == -1)
			{
				JNSV jnsv = this.a.BindableRootList as JNSV;
				if (jnsv != null && jnsv.List != this.a.List)
				{
					this.a.BindableRootList = new JNSV(this.a);
				}
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x06000116 RID: 278 RVA: 0x0000C79F File Offset: 0x0000A99F
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		[Localizable(true)]
		public TimeLineGroupCollection Groups
		{
			get
			{
				return (TimeLineGroupCollection)this.a.RootTable.Groups;
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x06000117 RID: 279 RVA: 0x0000C7B6 File Offset: 0x0000A9B6
		// (set) Token: 0x06000118 RID: 280 RVA: 0x0000C7BE File Offset: 0x0000A9BE
		[Description("Specifies whether the last group in the TimeLine can be expanded and collapsed.")]
		[Category("Groups and Filter")]
		[DefaultValue(true)]
		public bool AllowExpandRowHeader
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
					this.U();
				}
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x06000119 RID: 281 RVA: 0x0000C7D6 File Offset: 0x0000A9D6
		// (set) Token: 0x0600011A RID: 282 RVA: 0x0000C7DE File Offset: 0x0000A9DE
		[Category("Groups and Filter")]
		[DefaultValue(120)]
		[Description("Specifies the width of the row headers.")]
		public int RowHeaderWidth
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
					this.U();
				}
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x0600011B RID: 283 RVA: 0x0000C7F6 File Offset: 0x0000A9F6
		// (set) Token: 0x0600011C RID: 284 RVA: 0x0000C7FE File Offset: 0x0000A9FE
		[Category("Groups and Filter")]
		[Description("Determines whether row headers are collapsed or expanded.")]
		[DefaultValue(GroupMode.Default)]
		public GroupMode RowHeaderGroupMode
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

		// Token: 0x0600011D RID: 285 RVA: 0x0000C816 File Offset: 0x0000AA16
		internal new GroupMode n()
		{
			if (this.a == GroupMode.Default)
			{
				return this.b;
			}
			return this.a;
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x0600011E RID: 286 RVA: 0x0000C82D File Offset: 0x0000AA2D
		// (set) Token: 0x0600011F RID: 287 RVA: 0x0000C835 File Offset: 0x0000AA35
		[DefaultValue(false)]
		[Category("Groups and Filter")]
		[Description("Specifies whether the last group of the TimeLine should be displayed as a row header or as a group row.")]
		public bool ShowLastGroupAsRowHeader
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
					this.U();
				}
			}
		}

		// Token: 0x06000120 RID: 288 RVA: 0x0000C850 File Offset: 0x0000AA50
		internal new void a(TimeLineItem A_1, JanusLayoutReader A_2)
		{
			JanusRow janusRow = A_1.a;
			janusRow.BeginEdit();
			janusRow.SetValue(this.v(), A_1.StartTime);
			janusRow.SetValue(this.x(), A_1.EndTime);
			janusRow.SetValue(this.z(), A_1.Text);
			janusRow.SetValue(this.w(), A_1.EstimatedStartTime);
			janusRow.SetValue(this.y(), A_1.EstimatedEndTime);
			int num = 0;
			foreach (object obj in this.Fields)
			{
				TimeLineField timeLineField = (TimeLineField)obj;
				object propertyValue = JanusLayoutReader.GetPropertyValue(A_2, global::a.a("ᒯᓒᓎᓕᓍ") + num, timeLineField.Type, null);
				if (propertyValue != null)
				{
					janusRow.SetValue(timeLineField, propertyValue);
				}
				num++;
			}
			janusRow.EndEdit();
		}

		// Token: 0x06000121 RID: 289 RVA: 0x0000C960 File Offset: 0x0000AB60
		internal new void o()
		{
			this.OnSelectedItemsChanged(EventArgs.Empty);
		}

		// Token: 0x14000003 RID: 3
		// (add) Token: 0x06000122 RID: 290 RVA: 0x0000C96D File Offset: 0x0000AB6D
		// (remove) Token: 0x06000123 RID: 291 RVA: 0x0000C980 File Offset: 0x0000AB80
		public event DrawTimeLineEventHandler DrawTimeLineArea
		{
			add
			{
				base.Events.AddHandler(TimeLine.f, value);
			}
			remove
			{
				base.Events.RemoveHandler(TimeLine.f, value);
			}
		}

		// Token: 0x06000124 RID: 292 RVA: 0x0000C994 File Offset: 0x0000AB94
		protected virtual void OnDrawTimeLineArea(DrawTimeLineAreaEventArgs e)
		{
			DrawTimeLineEventHandler drawTimeLineEventHandler = base.Events[TimeLine.f] as DrawTimeLineEventHandler;
			if (drawTimeLineEventHandler != null)
			{
				drawTimeLineEventHandler(this, e);
			}
		}

		// Token: 0x06000125 RID: 293 RVA: 0x0000C9C2 File Offset: 0x0000ABC2
		internal new void a(DrawTimeLineAreaEventArgs A_1)
		{
			if ((this.a & A_1.OwnerDrawnArea) != OwnerDrawnArea.None)
			{
				this.OnDrawTimeLineArea(A_1);
			}
		}

		// Token: 0x14000004 RID: 4
		// (add) Token: 0x06000126 RID: 294 RVA: 0x0000C9DA File Offset: 0x0000ABDA
		// (remove) Token: 0x06000127 RID: 295 RVA: 0x0000C9ED File Offset: 0x0000ABED
		[Description("Event fired when the SelectedItems collection of the TimeLine is changed.")]
		public event EventHandler SelectedItemsChanged
		{
			add
			{
				base.Events.AddHandler(TimeLine.g, value);
			}
			remove
			{
				base.Events.RemoveHandler(TimeLine.g, value);
			}
		}

		// Token: 0x06000128 RID: 296 RVA: 0x0000CA00 File Offset: 0x0000AC00
		protected virtual void OnSelectedItemsChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[TimeLine.g] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x14000005 RID: 5
		// (add) Token: 0x06000129 RID: 297 RVA: 0x0000CA2E File Offset: 0x0000AC2E
		// (remove) Token: 0x0600012A RID: 298 RVA: 0x0000CA41 File Offset: 0x0000AC41
		[Description("Event raised when a TimeLineItem in the TimeLine control is clicked in the edit area.")]
		public event ItemCancelEventHandler EditingItem
		{
			add
			{
				base.Events.AddHandler(TimeLine.h, value);
			}
			remove
			{
				base.Events.RemoveHandler(TimeLine.h, value);
			}
		}

		// Token: 0x0600012B RID: 299 RVA: 0x0000CA54 File Offset: 0x0000AC54
		protected virtual void OnEditingItem(ItemCancelEventArgs e)
		{
			ItemCancelEventHandler itemCancelEventHandler = base.Events[TimeLine.h] as ItemCancelEventHandler;
			if (itemCancelEventHandler != null)
			{
				itemCancelEventHandler(this, e);
			}
		}

		// Token: 0x14000006 RID: 6
		// (add) Token: 0x0600012C RID: 300 RVA: 0x0000CA82 File Offset: 0x0000AC82
		// (remove) Token: 0x0600012D RID: 301 RVA: 0x0000CA95 File Offset: 0x0000AC95
		[Description("Event fired each time a TimeLineGroupRow is loaded for display")]
		public event FormattingGroupRowEventHandler FormattingGroupRow
		{
			add
			{
				base.Events.AddHandler(TimeLine.i, value);
			}
			remove
			{
				base.Events.RemoveHandler(TimeLine.i, value);
			}
		}

		// Token: 0x0600012E RID: 302 RVA: 0x0000CAA8 File Offset: 0x0000ACA8
		protected virtual void OnFormattingGroupRow(FormattingGroupRowEventArgs e)
		{
			FormattingGroupRowEventHandler formattingGroupRowEventHandler = base.Events[TimeLine.i] as FormattingGroupRowEventHandler;
			if (formattingGroupRowEventHandler != null)
			{
				formattingGroupRowEventHandler(this, e);
			}
		}

		// Token: 0x14000007 RID: 7
		// (add) Token: 0x0600012F RID: 303 RVA: 0x0000CAD6 File Offset: 0x0000ACD6
		// (remove) Token: 0x06000130 RID: 304 RVA: 0x0000CAE9 File Offset: 0x0000ACE9
		public event EventHandler FilterApplied
		{
			add
			{
				base.Events.AddHandler(TimeLine.j, value);
			}
			remove
			{
				base.Events.RemoveHandler(TimeLine.j, value);
			}
		}

		// Token: 0x06000131 RID: 305 RVA: 0x0000CAFC File Offset: 0x0000ACFC
		protected virtual void OnFilterApplied(EventArgs e)
		{
			EventHandler eventHandler = base.Events[TimeLine.j] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x14000008 RID: 8
		// (add) Token: 0x06000132 RID: 306 RVA: 0x0000CB2A File Offset: 0x0000AD2A
		// (remove) Token: 0x06000133 RID: 307 RVA: 0x0000CB3D File Offset: 0x0000AD3D
		[Description("Event fired when a row in the data source is read resulting in the creation of a new TimeLineItem.")]
		public event ItemEventHandler ItemRead
		{
			add
			{
				base.Events.AddHandler(TimeLine.k, value);
			}
			remove
			{
				base.Events.RemoveHandler(TimeLine.k, value);
			}
		}

		// Token: 0x06000134 RID: 308 RVA: 0x0000CB50 File Offset: 0x0000AD50
		protected virtual void OnItemRead(ItemEventArgs e)
		{
			ItemEventHandler itemEventHandler = base.Events[TimeLine.k] as ItemEventHandler;
			if (itemEventHandler != null)
			{
				itemEventHandler(this, e);
			}
		}

		// Token: 0x14000009 RID: 9
		// (add) Token: 0x06000135 RID: 309 RVA: 0x0000CB7E File Offset: 0x0000AD7E
		// (remove) Token: 0x06000136 RID: 310 RVA: 0x0000CB91 File Offset: 0x0000AD91
		[Description("Occurs before the items in the control are filtered.")]
		public event CancelEventHandler ApplyingFilter
		{
			add
			{
				base.Events.AddHandler(TimeLine.l, value);
			}
			remove
			{
				base.Events.RemoveHandler(TimeLine.l, value);
			}
		}

		// Token: 0x06000137 RID: 311 RVA: 0x0000CBA4 File Offset: 0x0000ADA4
		protected virtual void OnApplyingFilter(CancelEventArgs e)
		{
			CancelEventHandler cancelEventHandler = base.Events[TimeLine.l] as CancelEventHandler;
			if (cancelEventHandler != null)
			{
				cancelEventHandler(this, e);
			}
		}

		// Token: 0x1400000A RID: 10
		// (add) Token: 0x06000138 RID: 312 RVA: 0x0000CBD2 File Offset: 0x0000ADD2
		// (remove) Token: 0x06000139 RID: 313 RVA: 0x0000CBE5 File Offset: 0x0000ADE5
		[Description("Event fired when when the Text of the item is being changed by the user.")]
		public event ValidatingItemTextEventHandler ValidatingItemText
		{
			add
			{
				base.Events.AddHandler(TimeLine.m, value);
			}
			remove
			{
				base.Events.RemoveHandler(TimeLine.m, value);
			}
		}

		// Token: 0x0600013A RID: 314 RVA: 0x0000CBF8 File Offset: 0x0000ADF8
		protected virtual void OnValidatingItemText(ValidatingItemTextEventArgs e)
		{
			ValidatingItemTextEventHandler validatingItemTextEventHandler = base.Events[TimeLine.m] as ValidatingItemTextEventHandler;
			if (validatingItemTextEventHandler != null)
			{
				validatingItemTextEventHandler(this, e);
			}
		}

		// Token: 0x1400000B RID: 11
		// (add) Token: 0x0600013B RID: 315 RVA: 0x0000CC26 File Offset: 0x0000AE26
		// (remove) Token: 0x0600013C RID: 316 RVA: 0x0000CC39 File Offset: 0x0000AE39
		[Description("Event fired when a TimeLineItem was dropped")]
		public event ItemEventHandler ItemDropped
		{
			add
			{
				base.Events.AddHandler(TimeLine.n, value);
			}
			remove
			{
				base.Events.RemoveHandler(TimeLine.n, value);
			}
		}

		// Token: 0x0600013D RID: 317 RVA: 0x0000CC4C File Offset: 0x0000AE4C
		protected virtual void OnItemDropped(ItemEventArgs e)
		{
			ItemEventHandler itemEventHandler = base.Events[TimeLine.n] as ItemEventHandler;
			if (itemEventHandler != null)
			{
				itemEventHandler(this, e);
			}
		}

		// Token: 0x1400000C RID: 12
		// (add) Token: 0x0600013E RID: 318 RVA: 0x0000CC7A File Offset: 0x0000AE7A
		// (remove) Token: 0x0600013F RID: 319 RVA: 0x0000CC8D File Offset: 0x0000AE8D
		[Description("Event fired when the item is about to be dropped.")]
		public event DroppingItemEventHandler DroppingItem
		{
			add
			{
				base.Events.AddHandler(TimeLine.o, value);
			}
			remove
			{
				base.Events.RemoveHandler(TimeLine.o, value);
			}
		}

		// Token: 0x06000140 RID: 320 RVA: 0x0000CCA0 File Offset: 0x0000AEA0
		protected virtual void OnDroppingItem(DroppingItemEventArgs e)
		{
			DroppingItemEventHandler droppingItemEventHandler = base.Events[TimeLine.o] as DroppingItemEventHandler;
			if (droppingItemEventHandler != null)
			{
				droppingItemEventHandler(this, e);
			}
		}

		// Token: 0x1400000D RID: 13
		// (add) Token: 0x06000141 RID: 321 RVA: 0x0000CCCE File Offset: 0x0000AECE
		// (remove) Token: 0x06000142 RID: 322 RVA: 0x0000CCE1 File Offset: 0x0000AEE1
		[Description("Event fired when an item is about to be dragged in the TimeLine control.")]
		public event ItemDragEventHandler ItemDrag
		{
			add
			{
				base.Events.AddHandler(TimeLine.p, value);
			}
			remove
			{
				base.Events.RemoveHandler(TimeLine.p, value);
			}
		}

		// Token: 0x06000143 RID: 323 RVA: 0x0000CCF4 File Offset: 0x0000AEF4
		protected virtual void OnItemDrag(ItemDragEventArgs e)
		{
			ItemDragEventHandler itemDragEventHandler = base.Events[TimeLine.p] as ItemDragEventHandler;
			if (itemDragEventHandler != null)
			{
				itemDragEventHandler(this, e);
			}
		}

		// Token: 0x1400000E RID: 14
		// (add) Token: 0x06000144 RID: 324 RVA: 0x0000CD22 File Offset: 0x0000AF22
		// (remove) Token: 0x06000145 RID: 325 RVA: 0x0000CD35 File Offset: 0x0000AF35
		[Description("Event fired when an item is been dragged in the TimeLine control.")]
		public event DraggingItemEventHandler DraggingItem
		{
			add
			{
				base.Events.AddHandler(TimeLine.q, value);
			}
			remove
			{
				base.Events.RemoveHandler(TimeLine.q, value);
			}
		}

		// Token: 0x06000146 RID: 326 RVA: 0x0000CD48 File Offset: 0x0000AF48
		protected virtual void OnDraggingItem(DraggingItemEventArgs e)
		{
			DraggingItemEventHandler draggingItemEventHandler = base.Events[TimeLine.q] as DraggingItemEventHandler;
			if (draggingItemEventHandler != null)
			{
				draggingItemEventHandler(this, e);
			}
		}

		// Token: 0x1400000F RID: 15
		// (add) Token: 0x06000147 RID: 327 RVA: 0x0000CD76 File Offset: 0x0000AF76
		// (remove) Token: 0x06000148 RID: 328 RVA: 0x0000CD89 File Offset: 0x0000AF89
		[Description("Event fired when the TimeLine control is about to add a new item")]
		public event GetNewObjectEventHandler GetNewObject
		{
			add
			{
				base.Events.AddHandler(TimeLine.r, value);
			}
			remove
			{
				base.Events.RemoveHandler(TimeLine.r, value);
			}
		}

		// Token: 0x06000149 RID: 329 RVA: 0x0000CD9C File Offset: 0x0000AF9C
		protected virtual void OnGetNewObject(GetNewObjectEventArgs e)
		{
			GetNewObjectEventHandler getNewObjectEventHandler = base.Events[TimeLine.r] as GetNewObjectEventHandler;
			if (getNewObjectEventHandler != null)
			{
				getNewObjectEventHandler(this, e);
			}
		}

		// Token: 0x14000010 RID: 16
		// (add) Token: 0x0600014A RID: 330 RVA: 0x0000CDCA File Offset: 0x0000AFCA
		// (remove) Token: 0x0600014B RID: 331 RVA: 0x0000CDDD File Offset: 0x0000AFDD
		[Description("Event fired when a TimeLineItem is about to be added to the Items collection")]
		public event ItemCancelEventHandler AddingItem
		{
			add
			{
				base.Events.AddHandler(TimeLine.s, value);
			}
			remove
			{
				base.Events.RemoveHandler(TimeLine.s, value);
			}
		}

		// Token: 0x0600014C RID: 332 RVA: 0x0000CDF0 File Offset: 0x0000AFF0
		internal new bool a(TimeLineItem A_1)
		{
			if (this.m)
			{
				return true;
			}
			ItemCancelEventArgs itemCancelEventArgs = new ItemCancelEventArgs(A_1);
			this.OnAddingItem(itemCancelEventArgs);
			return !itemCancelEventArgs.Cancel;
		}

		// Token: 0x0600014D RID: 333 RVA: 0x0000CE20 File Offset: 0x0000B020
		protected virtual void OnAddingItem(ItemCancelEventArgs e)
		{
			ItemCancelEventHandler itemCancelEventHandler = base.Events[TimeLine.s] as ItemCancelEventHandler;
			if (itemCancelEventHandler != null)
			{
				itemCancelEventHandler(this, e);
			}
		}

		// Token: 0x14000011 RID: 17
		// (add) Token: 0x0600014E RID: 334 RVA: 0x0000CE4E File Offset: 0x0000B04E
		// (remove) Token: 0x0600014F RID: 335 RVA: 0x0000CE61 File Offset: 0x0000B061
		[Description("Event fired when one of the TimeLineItem objects in the Items collection is changing in one its properties")]
		public event ItemChangeCancelEventHandler ItemChanging
		{
			add
			{
				base.Events.AddHandler(TimeLine.t, value);
			}
			remove
			{
				base.Events.RemoveHandler(TimeLine.t, value);
			}
		}

		// Token: 0x06000150 RID: 336 RVA: 0x0000CE74 File Offset: 0x0000B074
		internal new void a(ItemChangeCancelEventArgs A_1)
		{
			if (this.m)
			{
				return;
			}
			this.OnItemChanging(A_1);
		}

		// Token: 0x06000151 RID: 337 RVA: 0x0000CE88 File Offset: 0x0000B088
		private new void a(EventArgs A_1)
		{
			EventHandler eventHandler = base.Events[TimeLine.u] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, A_1);
			}
		}

		// Token: 0x06000152 RID: 338 RVA: 0x0000CEB8 File Offset: 0x0000B0B8
		protected virtual void OnItemChanging(ItemChangeCancelEventArgs e)
		{
			ItemChangeCancelEventHandler itemChangeCancelEventHandler = base.Events[TimeLine.t] as ItemChangeCancelEventHandler;
			if (itemChangeCancelEventHandler != null)
			{
				itemChangeCancelEventHandler(this, e);
			}
		}

		// Token: 0x14000012 RID: 18
		// (add) Token: 0x06000153 RID: 339 RVA: 0x0000CEE6 File Offset: 0x0000B0E6
		// (remove) Token: 0x06000154 RID: 340 RVA: 0x0000CEF9 File Offset: 0x0000B0F9
		[Description("Event fired when one of the TimeLineItem objects in the Items collection has changed in one its properties")]
		public event ItemChangeEventHandler ItemChanged
		{
			add
			{
				base.Events.AddHandler(TimeLine.v, value);
			}
			remove
			{
				base.Events.RemoveHandler(TimeLine.v, value);
			}
		}

		// Token: 0x06000155 RID: 341 RVA: 0x0000CF0C File Offset: 0x0000B10C
		internal new void a(TimeLineItem A_1, ItemChange A_2)
		{
			if (this.m)
			{
				return;
			}
			ItemChangeEventArgs itemChangeEventArgs = new ItemChangeEventArgs(A_1, A_2);
			this.OnItemChanged(itemChangeEventArgs);
		}

		// Token: 0x06000156 RID: 342 RVA: 0x0000CF34 File Offset: 0x0000B134
		protected virtual void OnItemChanged(ItemChangeEventArgs e)
		{
			ItemChangeEventHandler itemChangeEventHandler = base.Events[TimeLine.v] as ItemChangeEventHandler;
			if (itemChangeEventHandler != null)
			{
				itemChangeEventHandler(this, e);
			}
		}

		// Token: 0x14000013 RID: 19
		// (add) Token: 0x06000157 RID: 343 RVA: 0x0000CF62 File Offset: 0x0000B162
		// (remove) Token: 0x06000158 RID: 344 RVA: 0x0000CF75 File Offset: 0x0000B175
		[Description("Event fired when a TimeLineItem was added to the Items collection")]
		public event ItemEventHandler ItemAdded
		{
			add
			{
				base.Events.AddHandler(TimeLine.w, value);
			}
			remove
			{
				base.Events.RemoveHandler(TimeLine.w, value);
			}
		}

		// Token: 0x06000159 RID: 345 RVA: 0x0000CF88 File Offset: 0x0000B188
		protected virtual void OnItemAdded(ItemEventArgs e)
		{
			ItemEventHandler itemEventHandler = base.Events[TimeLine.w] as ItemEventHandler;
			if (itemEventHandler != null)
			{
				itemEventHandler(this, e);
			}
		}

		// Token: 0x14000014 RID: 20
		// (add) Token: 0x0600015A RID: 346 RVA: 0x0000CFB6 File Offset: 0x0000B1B6
		// (remove) Token: 0x0600015B RID: 347 RVA: 0x0000CFC9 File Offset: 0x0000B1C9
		[Description("Event fired when a TimeLineItem was removed from the Items collection")]
		public event ItemEventHandler ItemRemoved
		{
			add
			{
				base.Events.AddHandler(TimeLine.x, value);
			}
			remove
			{
				base.Events.RemoveHandler(TimeLine.x, value);
			}
		}

		// Token: 0x0600015C RID: 348 RVA: 0x0000CFDC File Offset: 0x0000B1DC
		internal new void b(TimeLineItem A_1)
		{
			if (this.m)
			{
				return;
			}
			ItemEventArgs itemEventArgs = new ItemEventArgs(A_1);
			this.OnItemRemoved(itemEventArgs);
		}

		// Token: 0x0600015D RID: 349 RVA: 0x0000D000 File Offset: 0x0000B200
		internal new object a(JanusNewDataRow A_1)
		{
			if (!this.r)
			{
				GetNewObjectEventArgs getNewObjectEventArgs = new GetNewObjectEventArgs();
				this.OnGetNewObject(getNewObjectEventArgs);
				return getNewObjectEventArgs.NewObject;
			}
			return null;
		}

		// Token: 0x0600015E RID: 350 RVA: 0x0000D02C File Offset: 0x0000B22C
		internal new void a(JanusRow A_1)
		{
			TimeLineItem timeLineItem = JNSL.a(A_1);
			if (timeLineItem != null)
			{
				if (this.SelectedItems.Contains(timeLineItem))
				{
					this.SelectedItems.Remove(timeLineItem);
				}
				if (timeLineItem == this.CurrentItem)
				{
					this.CurrentItem = null;
				}
				if (timeLineItem == this.af())
				{
					this.j(null);
				}
			}
		}

		// Token: 0x0600015F RID: 351 RVA: 0x0000D07D File Offset: 0x0000B27D
		internal new void p()
		{
			this.SelectedItems.Clear();
			this.CurrentItem = null;
		}

		// Token: 0x06000160 RID: 352 RVA: 0x0000D094 File Offset: 0x0000B294
		internal void c(TimeLineItem A_1)
		{
			if (this.m() != null)
			{
				this.a = A_1;
				JanusRow janusRow = A_1.a;
				A_1.a = null;
				janusRow.SetValue(this.y(), A_1.EstimatedEndTime);
				janusRow.SetValue(this.w(), A_1.EstimatedStartTime);
				janusRow.SetValue(this.v(), A_1.StartTime);
				janusRow.SetValue(this.x(), A_1.EndTime);
				janusRow.SetValue(this.z(), A_1.Text);
				janusRow.EndEdit();
				this.a = null;
			}
		}

		// Token: 0x06000161 RID: 353 RVA: 0x0000D13C File Offset: 0x0000B33C
		internal new void b(TimeLineItem A_1, JanusLayoutReader A_2)
		{
			if (this.m() != null)
			{
				this.a = A_1;
				JanusRow janusRow = A_1.a;
				janusRow.BeginEdit();
				janusRow.SetValue(this.v(), A_1.StartTime);
				janusRow.SetValue(this.x(), A_1.EndTime);
				janusRow.SetValue(this.z(), A_1.Text);
				janusRow.SetValue(this.w(), A_1.EstimatedStartTime);
				janusRow.SetValue(this.y(), A_1.EstimatedEndTime);
				int num = 0;
				foreach (object obj in this.Fields)
				{
					TimeLineField timeLineField = (TimeLineField)obj;
					object propertyValue = JanusLayoutReader.GetPropertyValue(A_2, global::a.a("ᒯᓒᓎᓕᓍ") + num, timeLineField.Type, null);
					if (propertyValue != null)
					{
						janusRow.SetValue(timeLineField, propertyValue);
					}
					num++;
				}
				janusRow.EndEdit();
				this.a = null;
			}
		}

		// Token: 0x06000162 RID: 354 RVA: 0x0000D264 File Offset: 0x0000B464
		internal void d(TimeLineItem A_1)
		{
			if (this.m)
			{
				return;
			}
			ItemEventArgs itemEventArgs = new ItemEventArgs(A_1);
			this.OnItemAdded(itemEventArgs);
		}

		// Token: 0x06000163 RID: 355 RVA: 0x0000D288 File Offset: 0x0000B488
		protected virtual void OnItemRemoved(ItemEventArgs e)
		{
			ItemEventHandler itemEventHandler = base.Events[TimeLine.x] as ItemEventHandler;
			if (itemEventHandler != null)
			{
				itemEventHandler(this, e);
			}
		}

		// Token: 0x14000015 RID: 21
		// (add) Token: 0x06000164 RID: 356 RVA: 0x0000D2B6 File Offset: 0x0000B4B6
		// (remove) Token: 0x06000165 RID: 357 RVA: 0x0000D2C9 File Offset: 0x0000B4C9
		[Description("Event fired when a TimeLineItem is about to be removed from the Items collection.")]
		public event ItemCancelEventHandler RemovingItem
		{
			add
			{
				base.Events.AddHandler(TimeLine.y, value);
			}
			remove
			{
				base.Events.RemoveHandler(TimeLine.y, value);
			}
		}

		// Token: 0x06000166 RID: 358 RVA: 0x0000D2DC File Offset: 0x0000B4DC
		internal bool e(TimeLineItem A_1)
		{
			if (this.m)
			{
				return true;
			}
			ItemCancelEventArgs itemCancelEventArgs = new ItemCancelEventArgs(A_1);
			this.OnRemovingItem(itemCancelEventArgs);
			return !itemCancelEventArgs.Cancel;
		}

		// Token: 0x06000167 RID: 359 RVA: 0x0000D30C File Offset: 0x0000B50C
		protected virtual void OnRemovingItem(ItemCancelEventArgs e)
		{
			ItemCancelEventHandler itemCancelEventHandler = base.Events[TimeLine.y] as ItemCancelEventHandler;
			if (itemCancelEventHandler != null)
			{
				itemCancelEventHandler(this, e);
			}
		}

		// Token: 0x14000016 RID: 22
		// (add) Token: 0x06000168 RID: 360 RVA: 0x0000D33A File Offset: 0x0000B53A
		// (remove) Token: 0x06000169 RID: 361 RVA: 0x0000D34D File Offset: 0x0000B54D
		[Description("Occurs after a layout is loaded.")]
		public event EventHandler LayoutLoad
		{
			add
			{
				base.Events.AddHandler(TimeLine.z, value);
			}
			remove
			{
				base.Events.AddHandler(TimeLine.z, value);
			}
		}

		// Token: 0x0600016A RID: 362 RVA: 0x0000D360 File Offset: 0x0000B560
		protected virtual void OnLayoutLoad(EventArgs e)
		{
			EventHandler eventHandler = base.Events[TimeLine.z] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x14000017 RID: 23
		// (add) Token: 0x0600016B RID: 363 RVA: 0x0000D38E File Offset: 0x0000B58E
		// (remove) Token: 0x0600016C RID: 364 RVA: 0x0000D3A1 File Offset: 0x0000B5A1
		[Description("Occurs after the CurrentLayout property has changed.")]
		public event EventHandler CurrentLayoutChanged
		{
			add
			{
				base.Events.AddHandler(TimeLine.A, value);
			}
			remove
			{
				base.Events.AddHandler(TimeLine.A, value);
			}
		}

		// Token: 0x0600016D RID: 365 RVA: 0x0000D3B4 File Offset: 0x0000B5B4
		protected virtual void OnCurrentLayoutChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[TimeLine.A] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x14000018 RID: 24
		// (add) Token: 0x0600016E RID: 366 RVA: 0x0000D3E2 File Offset: 0x0000B5E2
		// (remove) Token: 0x0600016F RID: 367 RVA: 0x0000D3F5 File Offset: 0x0000B5F5
		public event EventHandler SelectedRangeChanged
		{
			add
			{
				base.Events.AddHandler(TimeLine.B, value);
			}
			remove
			{
				base.Events.RemoveHandler(TimeLine.B, value);
			}
		}

		// Token: 0x06000170 RID: 368 RVA: 0x0000D408 File Offset: 0x0000B608
		protected virtual void OnSelectedRangeChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[TimeLine.B] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x14000019 RID: 25
		// (add) Token: 0x06000171 RID: 369 RVA: 0x0000D436 File Offset: 0x0000B636
		// (remove) Token: 0x06000172 RID: 370 RVA: 0x0000D449 File Offset: 0x0000B649
		[Description("Event fired when LastDate property of the TimeLine changes.")]
		public event EventHandler LastDateChanged
		{
			add
			{
				base.Events.AddHandler(TimeLine.C, value);
			}
			remove
			{
				base.Events.RemoveHandler(TimeLine.C, value);
			}
		}

		// Token: 0x06000173 RID: 371 RVA: 0x0000D45C File Offset: 0x0000B65C
		protected virtual void OnLastDateChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[TimeLine.C] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x1400001A RID: 26
		// (add) Token: 0x06000174 RID: 372 RVA: 0x0000D48A File Offset: 0x0000B68A
		// (remove) Token: 0x06000175 RID: 373 RVA: 0x0000D49D File Offset: 0x0000B69D
		[Description("Event fired when FirstDate property of the TimeLine changes.")]
		public event EventHandler FirstDateChanged
		{
			add
			{
				base.Events.AddHandler(TimeLine.D, value);
			}
			remove
			{
				base.Events.RemoveHandler(TimeLine.D, value);
			}
		}

		// Token: 0x06000176 RID: 374 RVA: 0x0000D4B0 File Offset: 0x0000B6B0
		protected virtual void OnFirstDateChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[TimeLine.D] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x1400001B RID: 27
		// (add) Token: 0x06000177 RID: 375 RVA: 0x0000D4DE File Offset: 0x0000B6DE
		// (remove) Token: 0x06000178 RID: 376 RVA: 0x0000D4F1 File Offset: 0x0000B6F1
		[Description("Occurs before the CurrentLayout property changes")]
		public event CancelEventHandler CurrentLayoutChanging
		{
			add
			{
				base.Events.AddHandler(TimeLine.E, value);
			}
			remove
			{
				base.Events.AddHandler(TimeLine.E, value);
			}
		}

		// Token: 0x06000179 RID: 377 RVA: 0x0000D504 File Offset: 0x0000B704
		protected virtual void OnCurrentLayoutChanging(CancelEventArgs e)
		{
			CancelEventHandler cancelEventHandler = base.Events[TimeLine.E] as CancelEventHandler;
			if (cancelEventHandler != null)
			{
				cancelEventHandler(this, e);
			}
		}

		// Token: 0x1400001C RID: 28
		// (add) Token: 0x0600017A RID: 378 RVA: 0x0000D532 File Offset: 0x0000B732
		// (remove) Token: 0x0600017B RID: 379 RVA: 0x0000D545 File Offset: 0x0000B745
		[Description("Event fired when the edit operation of a TimeLineItem in the TimeLine is ended")]
		public event ItemEventHandler ItemEdited
		{
			add
			{
				base.Events.AddHandler(TimeLine.F, value);
			}
			remove
			{
				base.Events.RemoveHandler(TimeLine.F, value);
			}
		}

		// Token: 0x0600017C RID: 380 RVA: 0x0000D558 File Offset: 0x0000B758
		protected virtual void OnItemEdited(ItemEventArgs e)
		{
			ItemEventHandler itemEventHandler = base.Events[TimeLine.F] as ItemEventHandler;
			if (itemEventHandler != null)
			{
				itemEventHandler(this, e);
			}
		}

		// Token: 0x1400001D RID: 29
		// (add) Token: 0x0600017D RID: 381 RVA: 0x0000D586 File Offset: 0x0000B786
		// (remove) Token: 0x0600017E RID: 382 RVA: 0x0000D599 File Offset: 0x0000B799
		[Description("Event fired after the items collection is loaded using the LoadItems methos.")]
		public event EventHandler ItemsLoaded
		{
			add
			{
				base.Events.AddHandler(TimeLine.G, value);
			}
			remove
			{
				base.Events.RemoveHandler(TimeLine.G, value);
			}
		}

		// Token: 0x0600017F RID: 383 RVA: 0x0000D5AC File Offset: 0x0000B7AC
		protected virtual void OnItemsLoaded(EventArgs e)
		{
			EventHandler eventHandler = base.Events[TimeLine.G] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x06000180 RID: 384 RVA: 0x0000D5DA File Offset: 0x0000B7DA
		public void Refetch(TimeLineItem item)
		{
			if (item == null)
			{
				return;
			}
			item.a.EndEdit();
		}

		// Token: 0x06000181 RID: 385 RVA: 0x0000D5EC File Offset: 0x0000B7EC
		internal new void q()
		{
			if (this.a != null)
			{
				Graphics graphics = base.CreateGraphics();
				int a_ = base.g() + base.ClientRectangle.Top + 1;
				this.a(graphics, this.a.RootRow.Rows, this.a, a_);
				graphics.Dispose();
				this.r();
				this.P();
			}
		}

		// Token: 0x06000182 RID: 386 RVA: 0x0000D654 File Offset: 0x0000B854
		public TimeLineGroupRow[] GetGroupRows()
		{
			ArrayList arrayList = new ArrayList();
			if (this.Groups.Count > 0)
			{
				foreach (object obj in ((IEnumerable)this.a.RootRow.Rows))
				{
					JanusRow janusRow = (JanusRow)obj;
					JanusGroupRow janusGroupRow = janusRow as JanusGroupRow;
					if (janusGroupRow != null)
					{
						arrayList.Add(this.a.a(janusGroupRow));
					}
				}
			}
			TimeLineGroupRow[] array = new TimeLineGroupRow[arrayList.Count];
			for (int i = 0; i < arrayList.Count; i++)
			{
				TimeLineGroupRow value = (TimeLineGroupRow)arrayList[i];
				array.SetValue(value, i);
			}
			return array;
		}

		// Token: 0x06000183 RID: 387 RVA: 0x0000D724 File Offset: 0x0000B924
		internal new void a(TimeLineGroupRow A_1)
		{
			FormattingGroupRowEventArgs formattingGroupRowEventArgs = new FormattingGroupRowEventArgs(A_1);
			this.OnFormattingGroupRow(formattingGroupRowEventArgs);
		}

		// Token: 0x06000184 RID: 388 RVA: 0x0000D740 File Offset: 0x0000B940
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Reset()
		{
			this.k.Reset();
			this.h.Reset();
			this.c.Reset();
			this.i.Reset();
			this.f.Reset();
			this.g.Reset();
			this.a.Reset();
			this.b.Reset();
			this.BackgroundImage = null;
			this.a = BackgroundImageDrawMode.Stretch;
			base.BorderStyle = BorderStyle.SunkenLight3D;
			this.d = 255;
			this.a = AlphaMode.Opaque;
			this.b = AlphaMode.Empty;
			this.a = 0f;
			this.c = AlphaMode.Empty;
			this.c = -1;
			this.j = global::a.a("");
			this.n = 20;
			this.a = Appearance.Light3D;
			this.a = ItemsLineStyle.None;
			this.h = -1;
			this.BackColor = SystemColors.Window;
			this.a = Color.Empty;
			this.s = true;
			this.t = true;
			base.FlatBorderColor = SystemColors.ControlDark;
			this.u = true;
			base.ThemedAreas = ThemedArea.All;
			this.a.Reset();
			this.J = true;
			this.f = true;
			this.b = DayOfWeek.Sunday;
			this.a = HideSelection.HighlightInactive;
			this.a = ImageSource.ExternalImageList;
			this.c = string.Empty;
			this.d = string.Empty;
			this.b = DateTime.MinValue.AddMonths(1);
			this.c = DateTime.MaxValue.AddYears(-1);
			base.MouseWheelBehavior = MouseWheelBehavior.Automatic;
			base.VerticalScrollBar = VerticalScrollBar.Automatic;
			this.a = CalendarWeekRule.FirstDay;
			this.l = global::a.a("ᓂᓎᓊᓛ");
			this.a = null;
			this.b = null;
			this.a = new TimeLineItemCollection(this);
			this.a.RootTable = new JNSK(this);
			this.a(null, EditType.Clear);
			this.U();
			this.a(EventArgs.Empty);
			base.Invalidate();
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06000185 RID: 389 RVA: 0x0000D935 File Offset: 0x0000BB35
		// (set) Token: 0x06000186 RID: 390 RVA: 0x0000D93D File Offset: 0x0000BB3D
		[DefaultValue("")]
		[Category("Timeline Items")]
		[Description("Represents the string displayed before the text of the items.")]
		public string ItemsPrefix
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
					this.q();
				}
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x06000187 RID: 391 RVA: 0x0000D95A File Offset: 0x0000BB5A
		// (set) Token: 0x06000188 RID: 392 RVA: 0x0000D962 File Offset: 0x0000BB62
		[Description("Represents the string displayed after the text of the items.")]
		[DefaultValue("")]
		[Category("Timeline Items")]
		public string ItemsSuffix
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
					this.q();
				}
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x06000189 RID: 393 RVA: 0x0000D97F File Offset: 0x0000BB7F
		// (set) Token: 0x0600018A RID: 394 RVA: 0x0000D987 File Offset: 0x0000BB87
		[Category("Timeline Items")]
		[Description("Specifies what will be the text for the tooltip of the items")]
		[DefaultValue(ItemToolTip.UseToolTipText)]
		public ItemToolTip ItemToolTip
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

		// Token: 0x0600018B RID: 395 RVA: 0x0000D990 File Offset: 0x0000BB90
		public void ExpandGroups()
		{
			foreach (object obj in this.a)
			{
				JNSAG jnsag = (JNSAG)obj;
				if (jnsag.a() == RowType.Group)
				{
					jnsag.a().Expanded = true;
				}
			}
			this.r();
			base.Invalidate();
		}

		// Token: 0x0600018C RID: 396 RVA: 0x0000DA04 File Offset: 0x0000BC04
		public void CollapseGroups()
		{
			foreach (object obj in this.a)
			{
				JNSAG jnsag = (JNSAG)obj;
				if (jnsag.a() == RowType.Group)
				{
					jnsag.a().Expanded = false;
				}
			}
			this.r();
			base.Invalidate();
		}

		// Token: 0x0600018D RID: 397 RVA: 0x0000DA78 File Offset: 0x0000BC78
		public void CollapseGroup(TimeLineGroup group)
		{
			this.a.CollapseGroup(group);
			if (this.B)
			{
				base.Invalidate();
				return;
			}
			this.r();
			base.Invalidate();
		}

		// Token: 0x0600018E RID: 398 RVA: 0x0000DAA1 File Offset: 0x0000BCA1
		public void ExpandGroup(TimeLineGroup group)
		{
			this.a.ExpandGroup(group);
			this.r();
			base.Invalidate();
		}

		// Token: 0x0600018F RID: 399 RVA: 0x0000DABC File Offset: 0x0000BCBC
		private void r()
		{
			if (this.B)
			{
				this.L();
			}
			this.a = new ArrayList();
			this.c = new ArrayList();
			if (this.a == null || this.a.Count == 0)
			{
				return;
			}
			bool flag = true;
			int num = 0;
			int i = 0;
			if (this.d != null)
			{
				i = this.d.b();
			}
			foreach (object obj in this.a)
			{
				JNSAG jnsag = (JNSAG)obj;
				jnsag.a(Rectangle.Empty);
				if (jnsag.a() == RowType.Group)
				{
					if (jnsag.a().Group == null || (!flag && jnsag.a().Group.Index > num))
					{
						continue;
					}
					jnsag.b(this.a.Count);
					if ((jnsag.a().Group != null && jnsag.a().Group.Index != this.Groups.Count - 1) || !this.ShowLastGroupAsRowHeader)
					{
						this.a.Add(jnsag);
						flag = jnsag.c();
					}
					else
					{
						flag = true;
					}
					num = jnsag.a().Group.Index;
					if (jnsag.a().Group == null || !flag)
					{
						continue;
					}
					using (IEnumerator enumerator2 = ((IEnumerable)jnsag.a().Rows).GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							object obj2 = enumerator2.Current;
							JanusRow janusRow = (JanusRow)obj2;
							JanusDataRow janusDataRow = janusRow as JanusDataRow;
							if (janusDataRow != null && janusDataRow.Visible && janusDataRow.DataHolder != null)
							{
								JNSG jnsg = janusDataRow.DataHolder.Tag as JNSG;
								if (jnsg != null)
								{
									if (this.ShowLastGroupAsRowHeader)
									{
										jnsg.a.b(jnsag.b());
									}
									else
									{
										jnsg.a.b(jnsag.b() + 1);
									}
									this.c.Add(jnsg.a);
								}
							}
						}
						continue;
					}
				}
				if (flag && jnsag.a() == RowType.Record)
				{
					jnsag.b(this.a.Count);
					this.a.Add(jnsag);
				}
			}
			int num2 = base.g() + base.ClientRectangle.Top + 1;
			int num3 = (base.ClientRectangle.Height - num2) / (this.RowHeight - 1);
			if (i > 0 && i > this.a.Count - num3)
			{
				i = this.a.Count - num3;
				if (i < 0)
				{
					i = 0;
				}
				this.d = this.a.a(i);
			}
			if (this.a.Count - num3 > 0 && i > this.a.Count - num3)
			{
				i = this.a.Count - num3;
			}
			while (i > this.a.Count)
			{
				i = this.a.Count - num3;
			}
			if (i < 0)
			{
				i = 0;
			}
			for (int j = i; j < this.a.Count; j++)
			{
				JNSAG jnsag2 = (JNSAG)this.a[j];
				if (jnsag2.a() == RowType.Group)
				{
					int num4 = base.ClientRectangle.Left + this.n * jnsag2.c();
					jnsag2.a(new Rectangle(num4, num2, base.ClientRectangle.Right - num4, this.F()));
					num2 += this.F() - 1;
				}
				else
				{
					int num5 = base.ClientRectangle.Left + this.n * jnsag2.c();
					jnsag2.a(new Rectangle(num5, num2, base.ClientRectangle.Right - num5, this.RowHeight));
					if (jnsag2.a() != null && !jnsag2.b().IsEmpty)
					{
						jnsag2.b(new Rectangle(jnsag2.b().Left, num2, jnsag2.b().Width, jnsag2.b().Height));
					}
					num2 += this.RowHeight - 1;
				}
			}
			num2 = base.g() + base.ClientRectangle.Top + 1;
			for (int k = i - 1; k >= 0; k--)
			{
				JNSAG jnsag3 = (JNSAG)this.a[k];
				if (jnsag3.a() == RowType.Group)
				{
					int num6 = base.ClientRectangle.Left + this.n * jnsag3.c();
					num2 -= this.F() - 1;
					jnsag3.a(new Rectangle(num6, num2, base.ClientRectangle.Right - num6, this.F()));
				}
				else
				{
					int num7 = base.ClientRectangle.Left + this.n * jnsag3.c();
					num2 -= this.RowHeight - 1;
					jnsag3.a(new Rectangle(num7, num2, base.ClientRectangle.Right - num7, this.RowHeight));
					if (jnsag3.a() != null && !jnsag3.b().IsEmpty)
					{
						jnsag3.b(new Rectangle(jnsag3.b().Left, num2, jnsag3.b().Width, jnsag3.b().Height));
					}
				}
			}
			if (this.Groups.Count == 0)
			{
				foreach (object obj3 in ((IEnumerable)this.a.RootRow.Rows))
				{
					JanusRow janusRow2 = (JanusRow)obj3;
					if (janusRow2.Visible)
					{
						TimeLineItem timeLineItem = JNSL.a(janusRow2);
						if (timeLineItem != null)
						{
							timeLineItem.b(0);
							this.c.Add(timeLineItem);
						}
					}
				}
			}
			this.G();
			if (this.d == null)
			{
				this.d = (JNSAG)this.a[0];
			}
			else if (this.d.b() > this.a.Count - 1)
			{
				this.d = (JNSAG)this.a[this.a.Count - 1];
			}
			base.b(0, this.a.Count - 1, (base.ClientRectangle.Height - base.g()) / (this.RowHeight - 1), this.d.b());
			if ((base.ClientRectangle.Height - base.g()) / (this.RowHeight - 1) >= this.a.Count)
			{
				base.a(false);
				return;
			}
			base.a(true);
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000190 RID: 400 RVA: 0x0000E220 File Offset: 0x0000C420
		// (set) Token: 0x06000191 RID: 401 RVA: 0x0000E240 File Offset: 0x0000C440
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
					this.U();
					this.P();
					if (this.DropDownCalendar != null)
					{
						this.DropDownCalendar.i();
					}
				}
			}
		}

		// Token: 0x06000192 RID: 402 RVA: 0x0000E29A File Offset: 0x0000C49A
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetUseCompatibleTextRendering()
		{
			if (this.a != null)
			{
				this.a = null;
				this.U();
				this.P();
				if (this.DropDownCalendar != null)
				{
					this.DropDownCalendar.i();
				}
			}
		}

		// Token: 0x06000193 RID: 403 RVA: 0x0000E2D4 File Offset: 0x0000C4D4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeUseCompatibleTextRendering()
		{
			return this.a != null;
		}

		// Token: 0x06000194 RID: 404 RVA: 0x0000E2E1 File Offset: 0x0000C4E1
		internal bool s()
		{
			return this.r;
		}

		// Token: 0x06000195 RID: 405 RVA: 0x0000E2E9 File Offset: 0x0000C4E9
		internal new void b(bool A_1)
		{
			if (this.r != A_1)
			{
				if (this.r)
				{
					this.u();
				}
				this.r = A_1;
				if (this.r)
				{
					this.t();
				}
			}
		}

		// Token: 0x06000196 RID: 406 RVA: 0x0000E318 File Offset: 0x0000C518
		private void t()
		{
			if (this.a != null)
			{
				this.u();
			}
			this.a = new DataTable(global::a.a("ᒾᓗᓋᓘᓞᓗᓍᒽᓊᓋᓕᓎ"));
			this.a.Columns.Add(global::a.a("ᓈᓈᓈᒼᓝᓊᓛᓝᒽᓒᓖᓎᒶᓎᓖᓋᓎᓛ"), typeof(DateTime));
			this.a.Columns.Add(global::a.a("ᓈᓈᓈᒮᓗᓍᒽᓒᓖᓎᒶᓎᓖᓋᓎᓛ"), typeof(DateTime));
			this.a.Columns.Add(global::a.a("ᓈᓈᓈᒭᓎᓜᓌᓛᓒᓙᓝᓒᓘᓗᒶᓎᓖᓋᓎᓛ"), typeof(string));
			this.a.Columns.Add(global::a.a("ᓈᓈᓈᒮᓜᓝᓒᓖᓊᓝᓎᓍᒼᓝᓊᓛᓝᒽᓒᓖᓎᒶᓎᓖᓋᓎᓛ"), typeof(DateTime));
			this.a.Columns.Add(global::a.a("ᓈᓈᓈᒮᓜᓝᓒᓖᓊᓝᓎᓍᒮᓗᓍᒽᓒᓖᓎᒶᓎᓖᓋᓎᓛ"), typeof(DateTime));
			foreach (object obj in this.Fields)
			{
				TimeLineField timeLineField = (TimeLineField)obj;
				if (timeLineField.DataMemberMapping == DataMemberMapping.Custom)
				{
					this.a.Columns.Add(new DataColumn(timeLineField.DataMember, timeLineField.Type));
				}
			}
			this.a(null, new BindingMemberInfo(global::a.a("")), true);
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x06000197 RID: 407 RVA: 0x0000E488 File Offset: 0x0000C688
		[Browsable(false)]
		public TimeLineGroupHeaderTotalCollection GroupHeaderTotals
		{
			get
			{
				return (TimeLineGroupHeaderTotalCollection)this.ai().RootTable.GroupTotals;
			}
		}

		// Token: 0x06000198 RID: 408 RVA: 0x0000E49F File Offset: 0x0000C69F
		private void u()
		{
			if (this.a != null)
			{
				this.a.Dispose();
				this.a = null;
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x06000199 RID: 409 RVA: 0x0000E4BB File Offset: 0x0000C6BB
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public TimeLineStoredFilterCollection StoredFilters
		{
			get
			{
				return (TimeLineStoredFilterCollection)this.a.RootTable.StoredFilters;
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x0600019A RID: 410 RVA: 0x0000E4D2 File Offset: 0x0000C6D2
		// (set) Token: 0x0600019B RID: 411 RVA: 0x0000E4E9 File Offset: 0x0000C6E9
		[Category("Groups and Filter")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Description("Represents the criteria used to filter the items in the TimeLine.")]
		[TypeConverter(typeof(FilterConditionConverter))]
		[DefaultValue(null)]
		[Editor(typeof(FilterConditionEditor), typeof(UITypeEditor))]
		public IFilterCondition FilterCondition
		{
			get
			{
				return (IFilterCondition)this.a.RootTable.FilterCondition;
			}
			set
			{
				if (value != this.a.RootTable.FilterCondition)
				{
					this.a.RootTable.FilterCondition = (IFilterCondition)value;
					this.OnFilterApplied(EventArgs.Empty);
				}
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x0600019C RID: 412 RVA: 0x0000E51F File Offset: 0x0000C71F
		[Browsable(false)]
		public TimeLineFilterCondition FilterConditionApplied
		{
			get
			{
				if (this.FilterCondition != null)
				{
					return this.FilterCondition.FilterCondition;
				}
				return null;
			}
		}

		// Token: 0x0600019D RID: 413 RVA: 0x0000E536 File Offset: 0x0000C736
		public void RemoveFilter()
		{
			this.FilterCondition = null;
		}

		// Token: 0x0600019E RID: 414 RVA: 0x0000E53F File Offset: 0x0000C73F
		internal string v()
		{
			if (this.r)
			{
				return global::a.a("ᓈᓈᓈᒼᓝᓊᓛᓝᒽᓒᓖᓎᒶᓎᓖᓋᓎᓛ");
			}
			return this.e;
		}

		// Token: 0x0600019F RID: 415 RVA: 0x0000E55A File Offset: 0x0000C75A
		internal string w()
		{
			if (this.r)
			{
				return global::a.a("ᓈᓈᓈᒮᓜᓝᓒᓖᓊᓝᓎᓍᒼᓝᓊᓛᓝᒽᓒᓖᓎᒶᓎᓖᓋᓎᓛ");
			}
			return this.f;
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x0000E575 File Offset: 0x0000C775
		internal string x()
		{
			if (this.r)
			{
				return global::a.a("ᓈᓈᓈᒮᓗᓍᒽᓒᓖᓎᒶᓎᓖᓋᓎᓛ");
			}
			return this.g;
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x0000E590 File Offset: 0x0000C790
		internal string y()
		{
			if (this.r)
			{
				return global::a.a("ᓈᓈᓈᒮᓜᓝᓒᓖᓊᓝᓎᓍᒮᓗᓍᒽᓒᓖᓎᒶᓎᓖᓋᓎᓛ");
			}
			return this.h;
		}

		// Token: 0x060001A2 RID: 418 RVA: 0x0000E5AB File Offset: 0x0000C7AB
		internal string z()
		{
			if (this.r)
			{
				return global::a.a("ᓈᓈᓈᒭᓎᓜᓌᓛᓒᓙᓝᓒᓘᓗᒶᓎᓖᓋᓎᓛ");
			}
			return this.i;
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x060001A3 RID: 419 RVA: 0x0000E5C6 File Offset: 0x0000C7C6
		// (set) Token: 0x060001A4 RID: 420 RVA: 0x0000E5D4 File Offset: 0x0000C7D4
		[Category("Data")]
		[TypeConverter(typeof(DataSourceFieldsConverter))]
		[DefaultValue("")]
		[Editor(typeof(DataSourceFieldsEditor), typeof(UITypeEditor))]
		[Description("Specifies the property of the data source to map to the EstimatedStartTime property of the TimeLineItem objects.")]
		public string EstimatedStartTimeMember
		{
			get
			{
				return this.b.BindingMember;
			}
			set
			{
				if (value == null)
				{
					value = global::a.a("");
				}
				BindingMemberInfo bindingMemberInfo = new BindingMemberInfo(value);
				if (!bindingMemberInfo.Equals(this.b))
				{
					if (!this.s())
					{
						if (this.DataMember == global::a.a(""))
						{
							this.DataMember = bindingMemberInfo.BindingPath;
						}
						this.b = bindingMemberInfo;
						this.f = this.b.BindingField;
						this.T();
						return;
					}
					this.b = bindingMemberInfo;
					this.f = this.b.BindingField;
				}
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x060001A5 RID: 421 RVA: 0x0000E675 File Offset: 0x0000C875
		// (set) Token: 0x060001A6 RID: 422 RVA: 0x0000E684 File Offset: 0x0000C884
		[DefaultValue("")]
		[Editor(typeof(DataSourceFieldsEditor), typeof(UITypeEditor))]
		[Description("Specifies the property of the data source to map to the EstimatedEndTime property of the TimeLineItem objects.")]
		[TypeConverter(typeof(DataSourceFieldsConverter))]
		[Category("Data")]
		public string EstimatedEndTimeMember
		{
			get
			{
				return this.c.BindingMember;
			}
			set
			{
				if (value == null)
				{
					value = global::a.a("");
				}
				BindingMemberInfo bindingMemberInfo = new BindingMemberInfo(value);
				if (!bindingMemberInfo.Equals(this.c))
				{
					if (!this.s())
					{
						if (this.DataMember == global::a.a(""))
						{
							this.DataMember = bindingMemberInfo.BindingPath;
						}
						this.c = bindingMemberInfo;
						this.h = this.c.BindingField;
						this.T();
						return;
					}
					this.c = bindingMemberInfo;
					this.h = this.c.BindingField;
				}
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x060001A7 RID: 423 RVA: 0x0000E725 File Offset: 0x0000C925
		// (set) Token: 0x060001A8 RID: 424 RVA: 0x0000E734 File Offset: 0x0000C934
		[DefaultValue("")]
		[TypeConverter(typeof(DataSourceFieldsConverter))]
		[Description("Specifies the property of the data source to map to the StartTime property of the TimeLineItem objects.")]
		[Category("Data")]
		[Editor(typeof(DataSourceFieldsEditor), typeof(UITypeEditor))]
		public string StartTimeMember
		{
			get
			{
				return this.d.BindingMember;
			}
			set
			{
				if (value == null)
				{
					value = global::a.a("");
				}
				BindingMemberInfo bindingMemberInfo = new BindingMemberInfo(value);
				if (!bindingMemberInfo.Equals(this.d))
				{
					if (!this.s())
					{
						if (this.DataMember == global::a.a(""))
						{
							this.DataMember = bindingMemberInfo.BindingPath;
						}
						this.d = bindingMemberInfo;
						this.e = this.d.BindingField;
						if (this.a != null)
						{
							this.a.Refresh(true);
						}
						this.T();
						return;
					}
					this.d = bindingMemberInfo;
					this.e = this.d.BindingField;
				}
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x060001A9 RID: 425 RVA: 0x0000E7E9 File Offset: 0x0000C9E9
		// (set) Token: 0x060001AA RID: 426 RVA: 0x0000E7F8 File Offset: 0x0000C9F8
		[Category("Data")]
		[DefaultValue("")]
		[Description("Specifies the property of the data source to map to the EndTime property of the TimeLineItem objects.")]
		[TypeConverter(typeof(DataSourceFieldsConverter))]
		[Editor(typeof(DataSourceFieldsEditor), typeof(UITypeEditor))]
		public string EndTimeMember
		{
			get
			{
				return this.e.BindingMember;
			}
			set
			{
				if (value == null)
				{
					value = global::a.a("");
				}
				BindingMemberInfo bindingMemberInfo = new BindingMemberInfo(value);
				if (!bindingMemberInfo.Equals(this.e))
				{
					if (!this.s())
					{
						if (this.DataMember == global::a.a(""))
						{
							this.DataMember = bindingMemberInfo.BindingPath;
						}
						this.e = bindingMemberInfo;
						this.g = this.e.BindingField;
						if (this.a != null)
						{
							this.a.Refresh(true);
						}
						this.T();
						return;
					}
					this.e = bindingMemberInfo;
					this.g = this.e.BindingField;
				}
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x060001AB RID: 427 RVA: 0x0000E8AD File Offset: 0x0000CAAD
		// (set) Token: 0x060001AC RID: 428 RVA: 0x0000E8BC File Offset: 0x0000CABC
		[DefaultValue("")]
		[Category("Data")]
		[TypeConverter(typeof(DataSourceFieldsConverter))]
		[Editor(typeof(DataSourceFieldsEditor), typeof(UITypeEditor))]
		[Description("Specifies the property of the data source to map to the Text property of the TimeLineItem objects.")]
		public string TextMember
		{
			get
			{
				return this.f.BindingMember;
			}
			set
			{
				if (value == null)
				{
					value = global::a.a("");
				}
				BindingMemberInfo bindingMemberInfo = new BindingMemberInfo(value);
				if (!bindingMemberInfo.Equals(this.f))
				{
					if (!this.s())
					{
						if (this.DataMember == global::a.a(""))
						{
							this.DataMember = bindingMemberInfo.BindingPath;
						}
						this.f = bindingMemberInfo;
						this.i = this.f.BindingField;
						this.T();
						return;
					}
					this.f = bindingMemberInfo;
					this.i = this.f.BindingField;
				}
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x060001AD RID: 429 RVA: 0x0000E95D File Offset: 0x0000CB5D
		// (set) Token: 0x060001AE RID: 430 RVA: 0x0000E96C File Offset: 0x0000CB6C
		[TypeConverter(typeof(DataSourceFieldsConverter))]
		[Category("Data")]
		[Editor(typeof(DataSourceFieldsEditor), typeof(UITypeEditor))]
		[Description("Specifies the property of the data source to use as tooltip for the item when the ItemToolTip property is set as UseToolTipMember.")]
		[DefaultValue("")]
		public string ToolTipMember
		{
			get
			{
				return this.g.BindingMember;
			}
			set
			{
				if (value == null)
				{
					value = global::a.a("");
				}
				BindingMemberInfo bindingMemberInfo = new BindingMemberInfo(value);
				if (!bindingMemberInfo.Equals(this.g))
				{
					if (!this.s() && this.DataMember == global::a.a(""))
					{
						this.DataMember = bindingMemberInfo.BindingPath;
					}
					this.g = bindingMemberInfo;
				}
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x060001AF RID: 431 RVA: 0x0000E9DD File Offset: 0x0000CBDD
		[Description("Represents the collection of the items contained in the TimeLine control")]
		[Browsable(false)]
		public TimeLineItemCollection Items
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x060001B0 RID: 432 RVA: 0x0000E9E5 File Offset: 0x0000CBE5
		[Browsable(false)]
		public TimeLineSelectedItemCollection SelectedItems
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x0000E9F0 File Offset: 0x0000CBF0
		internal new VisualStyle a(ThemedArea A_1)
		{
			VisualStyle visualStyle = VisualStyle.Default;
			if (A_1 <= ThemedArea.LowerTierScale)
			{
				switch (A_1)
				{
				case ThemedArea.GroupRows:
					visualStyle = base.VisualStyleAreas.GroupRowsStyle;
					break;
				case ThemedArea.ScrollBars | ThemedArea.GroupRows:
					break;
				case ThemedArea.Border:
					visualStyle = base.VisualStyleAreas.ControlBorderStyle;
					break;
				default:
					if (A_1 == ThemedArea.LowerTierScale)
					{
						visualStyle = base.VisualStyleAreas.BottomTierScaleStyle;
					}
					break;
				}
			}
			else if (A_1 != ThemedArea.UpperTierScale)
			{
				if (A_1 == ThemedArea.DropDownCalendar)
				{
					visualStyle = base.VisualStyleAreas.DropDownCalendarStyle;
				}
			}
			else
			{
				visualStyle = base.VisualStyleAreas.UpperTierScaleStyle;
			}
			if (visualStyle == VisualStyle.Default)
			{
				visualStyle = base.VisualStyle;
			}
			return visualStyle;
		}

		// Token: 0x060001B2 RID: 434 RVA: 0x0000EA7A File Offset: 0x0000CC7A
		internal new void a(ITimeLineObject A_1)
		{
			if (this.a == null)
			{
				this.a = new TimeLineSelectedItemCollection(this);
			}
			this.a.Add(A_1);
		}

		// Token: 0x060001B3 RID: 435 RVA: 0x0000EA9C File Offset: 0x0000CC9C
		internal new void b(ITimeLineObject A_1)
		{
			if (this.a != null && this.a.Contains(A_1))
			{
				if (A_1.Item != null)
				{
					A_1.Item.d = false;
				}
				this.a.Remove(A_1);
			}
		}

		// Token: 0x060001B4 RID: 436 RVA: 0x0000EAD4 File Offset: 0x0000CCD4
		internal new string f(TimeLineItem A_1)
		{
			if (this.ToolTipMember.Length > 0 && A_1.a != null)
			{
				return string.Concat(A_1.a.GetValue(this.ToolTipMember));
			}
			return global::a.a("");
		}

		// Token: 0x060001B5 RID: 437 RVA: 0x0000EB10 File Offset: 0x0000CD10
		internal new string a(object A_1, TimeLineField A_2)
		{
			if (A_2.ValueList != null && A_2.ValueList.ReplaceValues)
			{
				TimeLineValueListItem timeLineValueListItem = A_2.ValueList[A_1];
				if (timeLineValueListItem != null)
				{
					return timeLineValueListItem.Text;
				}
				if (JNSAP.b(A_1))
				{
					return A_2.GroupEmptyString;
				}
				return A_1.ToString();
			}
			else
			{
				if (JNSAP.b(A_1))
				{
					return A_2.GroupEmptyString;
				}
				return A_1.ToString();
			}
		}

		// Token: 0x060001B6 RID: 438 RVA: 0x0000EB74 File Offset: 0x0000CD74
		public void RetrieveFields()
		{
			if (this.m() != null && !this.s())
			{
				this.a.CreateTableStructure(false);
				this.a(EventArgs.Empty);
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x060001B7 RID: 439 RVA: 0x0000EB9D File Offset: 0x0000CD9D
		// (set) Token: 0x060001B8 RID: 440 RVA: 0x0000EBA5 File Offset: 0x0000CDA5
		[DefaultValue("")]
		[Category("Timeline Items")]
		[Description("The key accessor for the image in the ImageList that will be the default image displayed in the items..")]
		[TypeConverter(typeof(Janus.Windows.TimeLine.Design.ImageKeyConverter))]
		[Editor(typeof(ImageKeyEditor), typeof(UITypeEditor))]
		public string DefaultItemsImageKey
		{
			get
			{
				return this.j;
			}
			set
			{
				if (value == null)
				{
					value = global::a.a("");
				}
				if (this.j != value)
				{
					this.j = value;
					this.c = -1;
					base.Invalidate();
				}
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x060001B9 RID: 441 RVA: 0x0000EBD8 File Offset: 0x0000CDD8
		// (set) Token: 0x060001BA RID: 442 RVA: 0x0000EBE0 File Offset: 0x0000CDE0
		[DefaultValue(-1)]
		[Description("Specifies the default image list index value of the image displayed in the items.")]
		[Editor(typeof(ImageIndexEditor), typeof(UITypeEditor))]
		[Category("Timeline Items")]
		[TypeConverter(typeof(Janus.Windows.TimeLine.Design.ImageIndexConverter))]
		public int DefaultItemsImageIndex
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
					this.j = global::a.a("");
					base.Invalidate();
				}
			}
		}

		// Token: 0x060001BB RID: 443 RVA: 0x0000EC08 File Offset: 0x0000CE08
		internal TimeLineField A()
		{
			return this.a;
		}

		// Token: 0x060001BC RID: 444 RVA: 0x0000EC10 File Offset: 0x0000CE10
		internal new void a(TimeLineField A_1)
		{
			if (this.a != A_1)
			{
				if (this.a != null)
				{
					this.a.ItemsImage = false;
				}
				this.a = A_1;
				base.Invalidate();
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x060001BD RID: 445 RVA: 0x0000EC3C File Offset: 0x0000CE3C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public TimeLineFieldCollection Fields
		{
			get
			{
				return (TimeLineFieldCollection)this.a.RootTable.Fields;
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x060001BE RID: 446 RVA: 0x0000EC53 File Offset: 0x0000CE53
		// (set) Token: 0x060001BF RID: 447 RVA: 0x0000EC5C File Offset: 0x0000CE5C
		[DefaultValue(AlphaMode.Opaque)]
		[Description("Determines the default AlphaMode used in format styles with AlphaMode empty.")]
		[Category("Appearance")]
		public AlphaMode DefaultAlphaMode
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(AlphaMode), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value == AlphaMode.Empty)
				{
					throw new InvalidOperationException(global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒪᓕᓙᓑᓊᒶᓘᓍᓎᒉᓙᓛᓘᓙᓎᓛᓝᓢᒉᓌᓊᓗᒉᓗᓘᓝᒉᓋᓎᒉᓎᓖᓙᓝᓢ"));
				}
				if (this.a != value)
				{
					this.a = value;
					base.Invalidate();
				}
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x060001C0 RID: 448 RVA: 0x0000ECAF File Offset: 0x0000CEAF
		// (set) Token: 0x060001C1 RID: 449 RVA: 0x0000ECB7 File Offset: 0x0000CEB7
		[Category("Appearance")]
		[DefaultValue(AlphaMode.Empty)]
		[Description("Represents the default BackColorAlphaMode used in format styles with BackColorAlphaMode empty.")]
		public AlphaMode DefaultBackColorAlphaMode
		{
			get
			{
				return this.b;
			}
			set
			{
				if (!Enum.IsDefined(typeof(AlphaMode), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value != this.b)
				{
					this.b = value;
					base.Invalidate();
				}
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x060001C2 RID: 450 RVA: 0x0000ECEC File Offset: 0x0000CEEC
		// (set) Token: 0x060001C3 RID: 451 RVA: 0x0000ECF4 File Offset: 0x0000CEF4
		[Description("Represents the default ForeColorAlphaMode used in format styles with ForeColorAlphaMode empty.")]
		[DefaultValue(AlphaMode.Empty)]
		[Category("Appearance")]
		public AlphaMode DefaultForeColorAlphaMode
		{
			get
			{
				return this.c;
			}
			set
			{
				if (!Enum.IsDefined(typeof(AlphaMode), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value != this.c)
				{
					this.c = value;
					base.Invalidate();
				}
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x060001C4 RID: 452 RVA: 0x0000ED29 File Offset: 0x0000CF29
		// (set) Token: 0x060001C5 RID: 453 RVA: 0x0000ED31 File Offset: 0x0000CF31
		[DefaultValue(255)]
		[Category("Appearance")]
		[Description("Determines the default alpha level used in format styles with Alpha property empty.")]
		public int DefaultAlpha
		{
			get
			{
				return this.d;
			}
			set
			{
				if (value < 0 || value > 255)
				{
					throw new ArgumentOutOfRangeException();
				}
				if (this.d != value)
				{
					this.d = value;
					base.Invalidate();
				}
			}
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x0000ED5B File Offset: 0x0000CF5B
		internal AlphaMode B()
		{
			if (this.b == AlphaMode.Empty)
			{
				return this.a;
			}
			return this.b;
		}

		// Token: 0x060001C7 RID: 455 RVA: 0x0000ED72 File Offset: 0x0000CF72
		internal AlphaMode C()
		{
			if (this.c == AlphaMode.Empty)
			{
				return this.a;
			}
			return this.c;
		}

		// Token: 0x060001C8 RID: 456 RVA: 0x0000ED89 File Offset: 0x0000CF89
		internal int D()
		{
			if (this.a == AlphaMode.UseAlpha)
			{
				return this.d;
			}
			if (this.a == AlphaMode.Transparent)
			{
				return 0;
			}
			return 255;
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x060001C9 RID: 457 RVA: 0x0000EDAB File Offset: 0x0000CFAB
		// (set) Token: 0x060001CA RID: 458 RVA: 0x0000EDB4 File Offset: 0x0000CFB4
		[DefaultValue(0f)]
		[Description("The default percentage used in format styles with Blend empty. Valid values are from 0 to 1")]
		[Category("Appearance")]
		public float DefaultBlend
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					if (value < 0f || value > 1f)
					{
						throw new ArgumentOutOfRangeException(global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒫᓕᓎᓗᓍ"), global::a.a("ᒽᓑᓎᒉᓟᓊᓕᓞᓎᒉᓖᓞᓜᓝᒉᓋᓎᒉᓋᓎᓝᓠᓎᓎᓗᒉᒙᒉᓊᓗᓍᒉᒚ"));
					}
					this.a = value;
					base.Invalidate(true);
				}
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x060001CB RID: 459 RVA: 0x0000EE02 File Offset: 0x0000D002
		// (set) Token: 0x060001CC RID: 460 RVA: 0x0000EE31 File Offset: 0x0000D031
		[Category("Appearance")]
		[Description("The color that blends with the BackColor of format styles with Blend greater than 0")]
		public Color BlendColor
		{
			get
			{
				if (!this.a.IsEmpty)
				{
					return this.a;
				}
				if (base.k() != null)
				{
					return base.k().WindowColor;
				}
				return SystemColors.Window;
			}
			set
			{
				if (!this.a.Equals(value))
				{
					this.a = value;
					base.Invalidate(true);
				}
			}
		}

		// Token: 0x060001CD RID: 461 RVA: 0x0000EE5A File Offset: 0x0000D05A
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetBlendColor()
		{
			this.BlendColor = Color.Empty;
		}

		// Token: 0x060001CE RID: 462 RVA: 0x0000EE67 File Offset: 0x0000D067
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeBlendColor()
		{
			return !this.a.IsEmpty;
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x060001CF RID: 463 RVA: 0x0000EE77 File Offset: 0x0000D077
		// (set) Token: 0x060001D0 RID: 464 RVA: 0x0000EE8E File Offset: 0x0000D08E
		[DefaultValue(null)]
		[Description("Represents the font used in the tooltip of the items.")]
		public Font TooltipFont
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

		// Token: 0x060001D1 RID: 465 RVA: 0x0000EE97 File Offset: 0x0000D097
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetTooltipFont()
		{
			this.TooltipFont = null;
		}

		// Token: 0x060001D2 RID: 466 RVA: 0x0000EEA0 File Offset: 0x0000D0A0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeTooltipFont()
		{
			return this.a != null;
		}

		// Token: 0x060001D3 RID: 467 RVA: 0x0000EEAE File Offset: 0x0000D0AE
		protected override void OnFontChanged(EventArgs e)
		{
			base.OnFontChanged(e);
			this.E();
			this.U();
		}

		// Token: 0x060001D4 RID: 468 RVA: 0x0000EEC3 File Offset: 0x0000D0C3
		protected override void OnBindingContextChanged(EventArgs e)
		{
			base.OnBindingContextChanged(e);
			this.a = this.BindingContext;
			this.Refetch();
		}

		// Token: 0x060001D5 RID: 469 RVA: 0x0000EEE0 File Offset: 0x0000D0E0
		private void E()
		{
			this.f = (int)this.Font.GetHeight() + 4;
			this.e = this.f + 4;
			if (this.al() != null)
			{
				int num = this.al().ImageSize.Height + 2;
				if (num > this.f)
				{
					this.f = num;
				}
				if (num > this.e)
				{
					this.e = num;
				}
			}
			if (this.s)
			{
				this.f += 8;
			}
			if (this.t)
			{
				this.f += 8;
			}
		}

		// Token: 0x060001D6 RID: 470 RVA: 0x0000EF79 File Offset: 0x0000D179
		internal int F()
		{
			if (this.g > 0)
			{
				return this.g;
			}
			return this.e;
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x0000EF91 File Offset: 0x0000D191
		internal new void a(int A_1)
		{
			if (this.e != A_1)
			{
				this.e = A_1;
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x060001D8 RID: 472 RVA: 0x0000EFA3 File Offset: 0x0000D1A3
		// (set) Token: 0x060001D9 RID: 473 RVA: 0x0000EFBB File Offset: 0x0000D1BB
		[Category("Groups and Filter")]
		[Description("Specifies the height of the rows in the control ")]
		public int RowHeight
		{
			get
			{
				if (this.g > 0)
				{
					return this.g;
				}
				return this.f;
			}
			set
			{
				if (this.g != value)
				{
					this.g = value;
					this.P();
				}
			}
		}

		// Token: 0x060001DA RID: 474 RVA: 0x0000EFD3 File Offset: 0x0000D1D3
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeRowHeight()
		{
			return this.g != -1;
		}

		// Token: 0x060001DB RID: 475 RVA: 0x0000EFE1 File Offset: 0x0000D1E1
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetRowHeight()
		{
			this.RowHeight = -1;
		}

		// Token: 0x060001DC RID: 476 RVA: 0x0000EFEC File Offset: 0x0000D1EC
		private new int a(Graphics A_1, JanusRowCollection A_2, JNSAG A_3, int A_4)
		{
			if (A_2.Group == null)
			{
				if (A_3.a() != null && A_3.a().Group != null)
				{
					A_4 = this.a(A_2, A_1, A_3, A_3.a().Group.Index, A_4);
				}
				else
				{
					A_4 = this.a(A_2, A_1, A_3, 0, A_4);
				}
			}
			else
			{
				foreach (object obj in ((IEnumerable)A_2))
				{
					JanusRow janusRow = (JanusRow)obj;
					if (janusRow.Visible)
					{
						JNSAG jnsag = new JNSAG(RowType.Group, janusRow, A_3);
						jnsag.c(A_2.Group.Index);
						this.a.a(jnsag);
						A_4 = this.a(A_1, janusRow.Rows, jnsag, A_4);
					}
				}
			}
			return A_4;
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x060001DD RID: 477 RVA: 0x0000F0CC File Offset: 0x0000D2CC
		// (set) Token: 0x060001DE RID: 478 RVA: 0x0000F0D4 File Offset: 0x0000D2D4
		[Editor(typeof(DateTimeEditor), typeof(UITypeEditor))]
		[TypeConverter(typeof(Janus.Windows.TimeLine.Design.DateTimeConverter))]
		[Description("The minimum allowable date.")]
		[Category("Dates")]
		public DateTime MinDate
		{
			get
			{
				return this.b;
			}
			set
			{
				if (this.b != value)
				{
					if (value > this.c)
					{
						throw new ArgumentOutOfRangeException(global::a.a("ᒽᓑᓎᒉᒶᓒᓗᒭᓊᓝᓎᒉᓖᓞᓜᓝᒉᓋᓎᒉᓕᓘᓠᓎᓛᒉᓘᓛᒉᓎᓚᓞᓊᓕᒉᓝᓑᓊᓗᒉᓝᓑᓎᒉᒶᓊᓡᒭᓊᓝᓎ"));
					}
					if (value.Date < new DateTime(1, 2, 1))
					{
						throw new ArgumentOutOfRangeException(value.ToShortDateString() + global::a.a("ᒉᓒᓜᒉᓗᓘᓝᒉᓊᒉᓟᓊᓕᓒᓍᒉᓟᓊᓕᓞᓎᒉᓏᓘᓛᒉᒐᒶᓒᓗᒭᓊᓝᓎᒐᒗᒉᒉᒐᒶᓒᓗᒭᓊᓝᓎᒐᒉᓖᓞᓜᓝᒉᓋᓎᒉᓐᓛᓎᓊᓝᓎᓛᒉᓝᓑᓊᓗᒉᓘᓛᒉᓎᓚᓞᓊᓕᒉᓝᓘᒉᒛᒘᒚᒘᒙᒙᒙᒚ"));
					}
					this.b = value;
					if (this.b > this.FirstDate)
					{
						this.FirstDate = this.b;
					}
					this.U();
					this.P();
				}
			}
		}

		// Token: 0x060001DF RID: 479 RVA: 0x0000F174 File Offset: 0x0000D374
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeMinDate()
		{
			return !this.b.Equals(DateTime.MinValue.Date.AddMonths(1));
		}

		// Token: 0x060001E0 RID: 480 RVA: 0x0000F1A8 File Offset: 0x0000D3A8
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetMinDate()
		{
			this.MinDate = DateTime.MinValue.Date.AddMonths(1);
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x060001E1 RID: 481 RVA: 0x0000F1D1 File Offset: 0x0000D3D1
		// (set) Token: 0x060001E2 RID: 482 RVA: 0x0000F1DC File Offset: 0x0000D3DC
		[Category("Dates")]
		[Description("The maximum allowable date")]
		public DateTime MaxDate
		{
			get
			{
				return this.c;
			}
			set
			{
				if (this.c != value)
				{
					if (value < this.b)
					{
						throw new ArgumentOutOfRangeException(global::a.a("ᒽᓑᓎᒉᒶᓊᓡᒭᓊᓝᓎᒉᓖᓞᓜᓝᒉᓋᓎᒉᓐᓛᓎᓊᓝᓎᓛᒉᓘᓛᒉᓎᓚᓞᓊᓕᒉᓝᓑᓊᓗᒉᓝᓑᓎᒉᒶᓒᓗᒭᓊᓝᓎ"));
					}
					if (value.Date > new DateTime(9998, 12, 31))
					{
						throw new ArgumentOutOfRangeException(value.ToShortDateString() + global::a.a("ᒉᓒᓜᒉᓗᓘᓝᒉᓊᒉᓟᓊᓕᓒᓍᒉᓟᓊᓕᓞᓎᒉᓏᓘᓛᒉᒐᒶᓊᓡᒭᓊᓝᓎᒐᒗᒉᒉᒐᒶᓊᓡᒭᓊᓝᓎᒐᒉᓖᓞᓜᓝᒉᓋᓎᒉᓕᓘᓠᓎᓛᒉᓝᓑᓊᓗᒉᓘᓛᒉᓎᓚᓞᓊᓕᒉᓝᓘᒉᒚᒛᒘᒜᒚᒘᒢᒢᒢᒡ"));
					}
					this.c = value;
					if (this.c < this.a)
					{
						this.FirstDate = this.c;
					}
					this.U();
					this.P();
				}
			}
		}

		// Token: 0x060001E3 RID: 483 RVA: 0x0000F284 File Offset: 0x0000D484
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetMaxDate()
		{
			this.MaxDate = DateTime.MaxValue.Date.AddYears(-1);
		}

		// Token: 0x060001E4 RID: 484 RVA: 0x0000F2B0 File Offset: 0x0000D4B0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeMaxDate()
		{
			return !this.c.Equals(DateTime.MaxValue.Date.AddYears(-1));
		}

		// Token: 0x060001E5 RID: 485 RVA: 0x0000F2E1 File Offset: 0x0000D4E1
		private new bool a(double A_1, double A_2)
		{
			return (A_1 >= this.a && A_1 <= this.b) || (A_2 > this.a && A_1 < this.b);
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x0000F30C File Offset: 0x0000D50C
		private void G()
		{
			if (this.c == null)
			{
				return;
			}
			this.b = new ArrayList();
			foreach (object obj in this.c)
			{
				TimeLineItem timeLineItem = (TimeLineItem)obj;
				if (this.a(timeLineItem.b, timeLineItem.a))
				{
					JNSAG jnsag = (JNSAG)this.a[timeLineItem.c()];
					if (jnsag != null && !jnsag.a().IsEmpty)
					{
						float num = (float)base.ClientRectangle.Left + (float)((timeLineItem.b - this.a) * (double)this.a);
						float num2 = (float)(jnsag.a().Y + 1);
						num2 += (float)(timeLineItem.d() * (this.RowHeight - 1));
						timeLineItem.a = new RectangleF(num, num2, (float)((timeLineItem.a - timeLineItem.b) * (double)this.a), (float)(this.RowHeight - 2));
						timeLineItem.g = timeLineItem.f * (double)this.a;
						timeLineItem.d = timeLineItem.e * (double)this.a;
						timeLineItem.a((double)((float)base.ClientRectangle.Left + (float)((timeLineItem.c - this.a) * (double)this.a)));
						timeLineItem.b((double)((float)base.ClientRectangle.Left + (float)((timeLineItem.h - this.a) * (double)this.a)));
						this.b.Add(timeLineItem);
					}
				}
			}
			if (this.d != null && this.d.Count > 0)
			{
				foreach (object obj2 in this.d)
				{
					TimeLineItem timeLineItem2 = (TimeLineItem)obj2;
					JNSAG jnsag2 = (JNSAG)this.a[timeLineItem2.c()];
					if (jnsag2 != null && !jnsag2.a().IsEmpty)
					{
						float num3 = (float)base.ClientRectangle.Left + (float)((timeLineItem2.b - this.a) * (double)this.a);
						float num2 = (float)(jnsag2.a().Y + 1);
						num2 += (float)(timeLineItem2.d() * (this.RowHeight - 1));
						timeLineItem2.a = new RectangleF(num3, num2, (float)((timeLineItem2.a - timeLineItem2.b) * (double)this.a), (float)(this.RowHeight - 2));
						timeLineItem2.g = timeLineItem2.f * (double)this.a;
						timeLineItem2.d = timeLineItem2.e * (double)this.a;
						timeLineItem2.a((double)((float)base.ClientRectangle.Left + (float)((timeLineItem2.c - this.a) * (double)this.a)));
						timeLineItem2.b((double)((float)base.ClientRectangle.Left + (float)((timeLineItem2.h - this.a) * (double)this.a)));
					}
				}
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x060001E7 RID: 487 RVA: 0x0000F698 File Offset: 0x0000D898
		// (set) Token: 0x060001E8 RID: 488 RVA: 0x0000F6A0 File Offset: 0x0000D8A0
		[Category("Timeline Items")]
		[DefaultValue(true)]
		[Description("Specifies if a bar indicating the duration should be displayed on top of the items.")]
		public bool ShowItemsDurationBar
		{
			get
			{
				return this.s;
			}
			set
			{
				if (this.s != value)
				{
					this.s = value;
					this.E();
					this.U();
				}
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x060001E9 RID: 489 RVA: 0x0000F6BE File Offset: 0x0000D8BE
		// (set) Token: 0x060001EA RID: 490 RVA: 0x0000F6C6 File Offset: 0x0000D8C6
		[Category("Timeline Items")]
		[Description("Specifies if a bar indicating the estimated duration should be displayed on top of the items.")]
		[DefaultValue(false)]
		public bool ShowItemsEstimatedDurationBar
		{
			get
			{
				return this.t;
			}
			set
			{
				if (this.t != value)
				{
					this.t = value;
					this.E();
					this.U();
				}
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x060001EB RID: 491 RVA: 0x0000F6E4 File Offset: 0x0000D8E4
		// (set) Token: 0x060001EC RID: 492 RVA: 0x0000F6EC File Offset: 0x0000D8EC
		[Description("Specifies if the text of the items should be displayed.")]
		[Category("Timeline Items")]
		[DefaultValue(true)]
		public bool ShowLabel
		{
			get
			{
				return this.u;
			}
			set
			{
				if (this.u != value)
				{
					this.u = value;
					this.U();
				}
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x060001ED RID: 493 RVA: 0x0000F704 File Offset: 0x0000D904
		// (set) Token: 0x060001EE RID: 494 RVA: 0x0000F70C File Offset: 0x0000D90C
		[DefaultValue(ItemLayoutMode.NewRowOnOverlap)]
		[Description("Indicates how the items will be positioned on the rows of the control.")]
		public ItemLayoutMode ItemLayoutMode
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
					this.U();
				}
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x060001EF RID: 495 RVA: 0x0000F724 File Offset: 0x0000D924
		// (set) Token: 0x060001F0 RID: 496 RVA: 0x0000F72C File Offset: 0x0000D92C
		[Description("Indicates maximum number of characters displayed in an item.")]
		[Category("Timeline Items")]
		[DefaultValue(-1)]
		public int MaximumLabelLength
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
					this.U();
				}
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x060001F1 RID: 497 RVA: 0x0000F744 File Offset: 0x0000D944
		// (set) Token: 0x060001F2 RID: 498 RVA: 0x0000F74C File Offset: 0x0000D94C
		[DefaultValue(true)]
		[Category("Behavior")]
		[Description("Indicates whether multiselect is allowed")]
		public bool MultiSelect
		{
			get
			{
				return this.v;
			}
			set
			{
				this.v = value;
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x060001F3 RID: 499 RVA: 0x0000F755 File Offset: 0x0000D955
		// (set) Token: 0x060001F4 RID: 500 RVA: 0x0000F75D File Offset: 0x0000D95D
		[Category("Timescale")]
		[DefaultValue(false)]
		[Description("Indicates whether week numbers should be displayed in the upper header.")]
		public bool ShowWeekNumbers
		{
			get
			{
				return this.w;
			}
			set
			{
				if (this.w != value)
				{
					this.w = value;
					this.O();
				}
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x060001F5 RID: 501 RVA: 0x0000F775 File Offset: 0x0000D975
		// (set) Token: 0x060001F6 RID: 502 RVA: 0x0000F77D File Offset: 0x0000D97D
		[DefaultValue("Week")]
		[Description("The text used before the week number in the upper header when the ShowWeekNumbers property is set to true.")]
		[Localizable(true)]
		[Category("Timescale")]
		public string WeekText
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
					if (this.w)
					{
						this.O();
					}
				}
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x060001F7 RID: 503 RVA: 0x0000F7A2 File Offset: 0x0000D9A2
		// (set) Token: 0x060001F8 RID: 504 RVA: 0x0000F7AA File Offset: 0x0000D9AA
		[DefaultValue(20)]
		[Category("Timeline Items")]
		[Description("Indicates the minimum allowed width for the items")]
		public int MinItemWidth
		{
			get
			{
				return this.i;
			}
			set
			{
				if (this.i != value)
				{
					if (value < 2)
					{
						value = 2;
					}
					this.i = value;
					this.U();
				}
			}
		}

		// Token: 0x060001F9 RID: 505 RVA: 0x0000F7CC File Offset: 0x0000D9CC
		internal string g(TimeLineItem A_1)
		{
			string text = global::a.a("");
			if (this.c != string.Empty)
			{
				text = this.c + global::a.a("ᒉ");
			}
			text += A_1.Text;
			if (this.d != string.Empty)
			{
				text = text + global::a.a("ᒉ") + this.d;
			}
			text = text.Replace(global::a.a("ᑶᑳ"), global::a.a("ᒉ"));
			if (this.h >= 0 && text.Length > this.h)
			{
				text = text.Remove(this.h, text.Length - this.h) + global::a.a("ᒗᒗᒗ");
			}
			return text;
		}

		// Token: 0x060001FA RID: 506 RVA: 0x0000F8A0 File Offset: 0x0000DAA0
		private new int a(JanusRowCollection A_1, Graphics A_2, JNSAG A_3, int A_4, int A_5)
		{
			int num = 0;
			JNSB jnsb = new JNSB();
			float num2 = (float)this.a;
			JNSE jnse = new JNSE(!this.UseCompatibleTextRendering);
			jnse.b(StringAlignment.Center);
			jnse.a(StringAlignment.Near);
			string a_ = global::a.a("");
			TimeLineFormatStyle timeLineFormatStyle = new TimeLineFormatStyle(this.c);
			bool flag = this.ShowLastGroupAsRowHeader && this.Groups.Count > 0 && !A_3.c();
			if (!flag && this.a == ItemLayoutMode.AllItemsOnOneRow)
			{
				flag = true;
			}
			bool flag2 = this.ShowLastGroupAsRowHeader && this.Groups.Count > 0;
			int count = this.a.Count;
			foreach (object obj in ((IEnumerable)A_1))
			{
				JanusRow janusRow = (JanusRow)obj;
				if (janusRow.Visible)
				{
					TimeLineItem timeLineItem = JNSL.a(janusRow);
					timeLineItem.a(A_4);
					object obj2 = timeLineItem.StartTime;
					DateTime dateTime = timeLineItem.EstimatedStartTime;
					DateTime estimatedEndTime = timeLineItem.EstimatedEndTime;
					DateTime endTime = timeLineItem.EndTime;
					if (obj2 != DBNull.Value)
					{
						DateTime dateTime2 = DateTime.MinValue;
						try
						{
							dateTime2 = (DateTime)obj2;
						}
						catch
						{
						}
						double num3 = this.a(this.b, dateTime2);
						double num4;
						if (dateTime != DateTime.MinValue)
						{
							num4 = this.a(this.b, dateTime);
						}
						else
						{
							num4 = num3;
							dateTime = dateTime2;
						}
						if (this.u)
						{
							a_ = this.g(timeLineItem);
						}
						bool flag3 = true;
						if (flag || this.a == ItemLayoutMode.NewRowOnOverlap)
						{
							foreach (object obj3 in jnsb)
							{
								JNSI jnsi = (JNSI)obj3;
								if (flag || (jnsi.a() <= num3 && jnsi.a() <= num4))
								{
									flag3 = false;
									double num5 = this.a(dateTime2, endTime);
									double num6;
									if (estimatedEndTime != DateTime.MinValue)
									{
										num6 = this.a(dateTime, estimatedEndTime);
									}
									else
									{
										num6 = 0.0;
									}
									jnsi.a(num3 + (double)(this.a(A_2, a_, timeLineItem, jnse, timeLineFormatStyle) / num2));
									if (num5 < 0.0)
									{
										num5 = 0.0;
									}
									timeLineItem.f = num5;
									timeLineItem.e = num6;
									if (num5 + num3 > jnsi.a())
									{
										jnsi.a(num5 + num3);
									}
									if (num6 + num4 > jnsi.a())
									{
										jnsi.a(num4 + num6);
									}
									timeLineItem.h = num3;
									timeLineItem.c = num4;
									timeLineItem.c(jnsi.a());
									if (timeLineItem.h <= timeLineItem.c)
									{
										timeLineItem.b = timeLineItem.h;
									}
									else
									{
										timeLineItem.b = timeLineItem.c;
									}
									timeLineItem.a = jnsi.a();
									break;
								}
							}
						}
						if (flag3)
						{
							num++;
							JNSAG jnsag = new JNSAG(RowType.Record, A_4, A_3);
							if (flag2 && A_3 != null)
							{
								JanusGroupRow a_2 = A_3.a() as JanusGroupRow;
								TimeLineGroupRow a_3 = this.c(a_2);
								jnsag.a(a_3);
							}
							JNSI jnsi2 = jnsb.a();
							double num5 = this.a(dateTime2, endTime);
							double num6;
							if (estimatedEndTime != DateTime.MinValue)
							{
								num6 = this.a(dateTime, estimatedEndTime);
							}
							else
							{
								num6 = 0.0;
							}
							jnsi2.a(num3 + (double)(this.a(A_2, a_, timeLineItem, jnse, timeLineFormatStyle) / num2));
							if (num5 < 0.0)
							{
								num5 = 0.0;
							}
							timeLineItem.f = num5;
							timeLineItem.e = num6;
							if (num5 + num3 > jnsi2.a())
							{
								jnsi2.a(num5 + num3);
							}
							if (num6 + num4 > jnsi2.a())
							{
								jnsi2.a(num4 + num6);
							}
							timeLineItem.h = num3;
							timeLineItem.c = num4;
							timeLineItem.c(jnsi2.a());
							if (timeLineItem.h <= timeLineItem.c)
							{
								timeLineItem.b = timeLineItem.h;
							}
							else
							{
								timeLineItem.b = timeLineItem.c;
							}
							timeLineItem.a = jnsi2.a();
							int left = base.ClientRectangle.Left;
							this.a.a(jnsag);
							A_5 += this.RowHeight;
						}
					}
				}
			}
			if (flag2)
			{
				JNSAG jnsag2 = this.a.a(count);
				int rowHeaderWidth = this.RowHeaderWidth;
				int num7 = base.ClientRectangle.Left + this.n * A_4;
				Rectangle a_4 = new Rectangle(num7, 0, rowHeaderWidth, this.RowHeight * (this.a.Count - count) - (this.a.Count - (count + 1)));
				jnsag2.b(a_4);
				for (int i = count + 1; i < this.a.Count; i++)
				{
					JNSAG jnsag3 = this.a.a(i);
					jnsag3.b(Rectangle.Empty);
				}
			}
			A_3.a(num);
			timeLineFormatStyle.c();
			return A_5;
		}

		// Token: 0x060001FB RID: 507 RVA: 0x0000FE3C File Offset: 0x0000E03C
		private ItemSizeMode H()
		{
			return this.ItemSizeMode;
		}

		// Token: 0x060001FC RID: 508 RVA: 0x0000FE44 File Offset: 0x0000E044
		internal new float a(Graphics A_1, string A_2, TimeLineItem A_3, JNSE A_4, TimeLineFormatStyle A_5)
		{
			if (this.H() == ItemSizeMode.DurationBased)
			{
				return (float)this.i;
			}
			float num = 0f;
			num += (float)this.l(A_3);
			TimeLineFormatStyle timeLineFormatStyle = A_5;
			if (!A_3.FormatStyle.b())
			{
				timeLineFormatStyle = timeLineFormatStyle.a(A_3.FormatStyle);
			}
			TimeLineFormatStyle timeLineFormatStyle2 = timeLineFormatStyle;
			foreach (object obj in this.a)
			{
				TimeLineFormatCondition timeLineFormatCondition = (TimeLineFormatCondition)obj;
				if (timeLineFormatCondition.Enabled && timeLineFormatCondition.EvaluateItem(A_3))
				{
					if (num == 0f && (timeLineFormatCondition.ImageIndex != -1 || timeLineFormatCondition.ImageKey.Length > 0))
					{
						ImageList imageList = this.al();
						if (imageList != null)
						{
							if (imageList.Images.ContainsKey(timeLineFormatCondition.ImageKey))
							{
								num = (float)imageList.ImageSize.Width;
							}
							else if (timeLineFormatCondition.ImageIndex >= 0 && timeLineFormatCondition.ImageIndex < imageList.Images.Count)
							{
								num = (float)imageList.ImageSize.Width;
							}
						}
					}
					if (timeLineFormatCondition.AllowMerge)
					{
						timeLineFormatStyle2 = timeLineFormatStyle2.a(timeLineFormatCondition.FormatStyle);
					}
					else
					{
						timeLineFormatStyle2 = timeLineFormatStyle.a(timeLineFormatCondition.FormatStyle);
					}
				}
			}
			if (num > 0f)
			{
				num += 2f;
			}
			num += A_4.a(A_1, A_2, timeLineFormatStyle2.a(this.Font), 0).Width + 2f;
			timeLineFormatStyle2.c();
			timeLineFormatStyle.c();
			return num;
		}

		// Token: 0x060001FD RID: 509 RVA: 0x0000FFE8 File Offset: 0x0000E1E8
		internal new double a(DateTime A_1, DateTime A_2)
		{
			double num;
			switch (this.BottomTier.Interval)
			{
			case TimeLineInterval.Year:
			{
				num = (double)(A_2.Year - A_1.Year) / (double)this.BottomTier.Count;
				double num2 = (double)A_2.DayOfYear - (double)A_1.DayOfYear;
				if (DateTime.IsLeapYear(A_2.Year))
				{
					num += num2 / 366.0 / (double)this.BottomTier.Count;
				}
				else
				{
					num += num2 / 365.0 / (double)this.BottomTier.Count;
				}
				break;
			}
			case TimeLineInterval.Month:
			{
				int day = A_1.Day;
				A_1 = new DateTime(A_1.Year, A_1.Month, 1);
				num = (double)(A_2.Year - A_1.Year);
				num *= 12.0 / (double)this.c.Count;
				num += (double)(A_2.Month - A_1.Month) / (double)this.c.Count;
				int num3 = DateTime.DaysInMonth(A_2.Year, A_2.Month);
				int num4 = A_2.Day - day;
				num += (double)num4 / (double)num3 / (double)this.c.Count;
				break;
			}
			case TimeLineInterval.Week:
				num = A_2.Date.Subtract(A_1.Date).TotalDays / 7.0 * (86400.0 / ((double)this.j / 7.0));
				num += (A_2.TimeOfDay.TotalDays - A_1.TimeOfDay.TotalDays) / 7.0 * (86400.0 / ((double)this.j / 7.0));
				break;
			default:
				num = A_2.Date.Subtract(A_1.Date).TotalDays * (86400.0 / (double)this.j);
				num += (A_2.TimeOfDay.TotalDays - A_1.TimeOfDay.TotalDays) * (86400.0 / (double)this.j);
				break;
			}
			return num;
		}

		// Token: 0x060001FE RID: 510 RVA: 0x00010244 File Offset: 0x0000E444
		private void I()
		{
			if (this.b == TimescaleTiers.ThreeTiers)
			{
				this.TopTier.a((int)this.a.Font.GetHeight() + 14);
				this.l = TextRenderer.MeasureText(global::a.a("ᓀ"), this.a.Font, Size.Empty).Width;
			}
			else
			{
				this.TopTier.a(0);
			}
			if (this.b != TimescaleTiers.OneTier)
			{
				this.MiddleTier.a((int)this.b.Font.GetHeight() + 14);
				if (this.TimescaleTiers == TimescaleTiers.TwoTiers)
				{
					this.l = TextRenderer.MeasureText(global::a.a("ᓀ"), this.MiddleTier.Font, Size.Empty).Width;
				}
			}
			else
			{
				this.MiddleTier.a(0);
			}
			this.BottomTier.a((int)this.c.Font.GetHeight() + 14);
			this.k = TextRenderer.MeasureText(global::a.a("ᓀ"), this.BottomTier.Font, Size.Empty).Width;
			base.a(this.TopTier.a() + this.MiddleTier.a() + this.BottomTier.a());
			this.z = false;
			if (this.BottomTier.c())
			{
				if (this.BottomTier.Interval == TimeLineInterval.Day)
				{
					this.a.Start = this.a.Start.Date;
					if (this.a.End.TimeOfDay != TimeSpan.Zero)
					{
						this.a.End = this.a.End.Date.AddDays(1.0);
					}
				}
				this.j();
				switch (this.BottomTier.Interval)
				{
				case TimeLineInterval.Year:
				case TimeLineInterval.Month:
					this.FirstDate = this.a.Date;
					this.j = 86400;
					break;
				case TimeLineInterval.Week:
					this.j = 604800;
					break;
				case TimeLineInterval.Day:
					this.j = 86400;
					break;
				case TimeLineInterval.Hour:
					this.j = 3600;
					break;
				case TimeLineInterval.Minute:
					this.j = 60;
					break;
				case TimeLineInterval.Second:
					this.j = 1;
					break;
				}
				this.j *= this.BottomTier.Count;
				this.e = this.a.End;
				this.U();
				this.P();
				this.BottomTier.b(false);
			}
		}

		// Token: 0x060001FF RID: 511 RVA: 0x000104F8 File Offset: 0x0000E6F8
		private void J()
		{
			int num = base.ClientRectangle.Top;
			int left = base.ClientRectangle.Left;
			if (this.b == TimescaleTiers.ThreeTiers)
			{
				this.TopTier.a(new Rectangle(left, num, base.ClientRectangle.Width, this.TopTier.a()));
				num += this.TopTier.a() + 1;
			}
			else
			{
				this.TopTier.a(Rectangle.Empty);
			}
			if (this.b != TimescaleTiers.OneTier)
			{
				this.MiddleTier.a(new Rectangle(left, num, base.ClientRectangle.Width, this.MiddleTier.a()));
				num += this.b.a() + 1;
			}
			else
			{
				this.MiddleTier.a(Rectangle.Empty);
			}
			this.BottomTier.a(new Rectangle(left, num, base.ClientRectangle.Width, this.BottomTier.a()));
		}

		// Token: 0x06000200 RID: 512 RVA: 0x000105FC File Offset: 0x0000E7FC
		private void K()
		{
			this.J();
			if (this.a != null && this.a.Count > 0)
			{
				base.b(0, this.a.Count - 1, (base.ClientRectangle.Height - base.g()) / (this.RowHeight - 1), this.d.b());
			}
			else
			{
				base.b(0, 0, (base.ClientRectangle.Height - base.g()) / (this.RowHeight - 1), 0);
			}
			if ((base.ClientRectangle.Height - base.g()) / (this.RowHeight - 1) >= this.a.Count)
			{
				if (base.n())
				{
					base.a(false);
					this.K();
					return;
				}
			}
			else if (!base.n())
			{
				base.a(true);
				this.K();
				return;
			}
			this.a = this.a(this.b, this.a);
			int num = base.ClientRectangle.Width / this.a;
			this.b = (float)base.ClientRectangle.Left;
			int num2;
			if (this.BottomTier.Interval == TimeLineInterval.Year)
			{
				num2 = this.MaxDate.Year - this.MinDate.Year;
			}
			else if (this.BottomTier.Interval == TimeLineInterval.Month)
			{
				int num3 = this.MaxDate.Year - this.MinDate.Year;
				num2 = num3 * 12 + (this.MaxDate.Month - this.MinDate.Month);
			}
			else
			{
				long ticks = this.MaxDate.Subtract(this.MinDate).Ticks;
				num2 = (int)(ticks / ((long)this.j * 10000000L));
				if (ticks % ((long)this.j * 10000000L) != 0L)
				{
					num2++;
				}
			}
			if (num2 == 0)
			{
				num2++;
			}
			DateTime dateTime = this.a(this.a, this.BottomTier.Interval, this.BottomTier.Count);
			switch (this.BottomTier.Interval)
			{
			case TimeLineInterval.Year:
				DateTimeFormatInfo.CurrentInfo.Calendar.GetDaysInMonth(this.a.Year, this.a.Month);
				if (this.a == -1)
				{
					base.p().c(11);
					base.p().g(11);
					if (num2 <= 365)
					{
						this.a = (this.FirstDate.Year - this.MinDate.Year) * 100 / num2 * num2 / 100 * 11;
						if (this.a.Subtract(this.MinDate).TotalDays > 0.0)
						{
							this.a += 11;
						}
					}
					else
					{
						this.a = 12 + num / 2;
					}
				}
				if (dateTime.Year != this.a.Year)
				{
					this.b -= (float)(this.a.Year - dateTime.Year) * (float)this.a / (float)this.c.Count;
				}
				if (DateTime.IsLeapYear(this.FirstDate.Year))
				{
					this.b -= (float)(this.a.DayOfYear - 1) * ((float)this.a / 366f);
				}
				else
				{
					this.b -= (float)this.a.DayOfYear * ((float)this.a / 365f);
				}
				if (num2 > 365)
				{
					base.a(0, 24 + num, base.ClientRectangle.Width / 300, this.a);
				}
				else
				{
					base.a(0, num2 - 1, base.ClientRectangle.Width / this.a, this.a, false);
				}
				break;
			case TimeLineInterval.Month:
			{
				if (this.a == -1)
				{
					if (num2 > 365)
					{
						this.a = 12 + num / 2;
					}
					else
					{
						int num4 = (this.FirstDate.Year - this.MinDate.Year) * 12 + (this.FirstDate.Month - this.MinDate.Month);
						this.a = num4 * 100 / num2 * num2 / 100 * 11;
					}
					base.p().c(11);
					base.p().g(11);
				}
				int num5 = DateTime.DaysInMonth(this.FirstDate.Year, this.FirstDate.Month);
				if (dateTime.Month != this.a.Month || dateTime.Year != this.a.Year)
				{
					this.b -= (float)((this.a.Year - dateTime.Year) * 12) * (float)this.a / (float)this.BottomTier.Interval;
					this.b -= (float)(this.a.Month - dateTime.Month) * (float)this.a / (float)this.c.Count;
				}
				this.b -= (float)(this.a.Day - 1) * ((float)this.a / (float)num5) / (float)this.BottomTier.Count;
				if (num2 > 365)
				{
					base.a(0, 24 + num, base.ClientRectangle.Width / this.a, this.a);
				}
				else
				{
					base.a(0, num2 - 1, base.ClientRectangle.Width / this.a, this.a, false);
				}
				break;
			}
			case TimeLineInterval.Week:
				if (this.a == -1)
				{
					base.p().c(11);
					base.p().g(11);
					if (num2 > 365)
					{
						this.a = (23 + num / 2) * 11;
					}
					else
					{
						this.a = (int)(this.FirstDate.Subtract(this.MinDate).TotalDays / 7.0) * 100 / num2 * num2 / 100 * 11;
					}
				}
				this.b -= (float)this.a.Subtract(dateTime).TotalSeconds / (float)this.j * (float)this.a;
				if (num2 > 365)
				{
					base.a(0, 46 + num, base.ClientRectangle.Width / this.a, this.a);
				}
				else
				{
					base.a(0, num2 - 1, base.ClientRectangle.Width / this.a, this.a, false);
				}
				break;
			case TimeLineInterval.Day:
				if (this.a == -1)
				{
					base.p().c(11);
					base.p().g(11);
					if (num2 <= 365)
					{
						this.a = (int)this.FirstDate.Subtract(this.MinDate).TotalDays * 100 / num2 * num2 / 100 * 11;
					}
					else
					{
						this.a = (41 + num / 2) * 11;
					}
				}
				if (dateTime != this.a)
				{
					this.b -= (float)this.a.Subtract(dateTime).TotalSeconds / (float)this.j * (float)this.a;
				}
				else
				{
					this.b -= (float)this.a.TimeOfDay.TotalSeconds / (float)this.j * (float)this.a;
				}
				if (num2 <= 365)
				{
					base.a(0, num2 - 1, base.ClientRectangle.Width / this.a, this.a, false);
				}
				else
				{
					base.a(0, 82 + num, base.ClientRectangle.Width / this.a, this.a);
				}
				break;
			case TimeLineInterval.Hour:
				if (this.a == -1)
				{
					base.p().c(11);
					base.p().g(11);
					if (num2 > 365)
					{
						this.a = (77 + num / 2) * 11;
					}
					else
					{
						this.a = (int)this.FirstDate.Subtract(this.MinDate).TotalHours * 100 / num2 * num2 / 100 * 11;
					}
				}
				if (dateTime != this.a)
				{
					this.b -= (float)this.a.Subtract(dateTime).TotalSeconds / (float)this.j * (float)this.a;
				}
				else
				{
					this.b -= (float)(this.a.TimeOfDay.Minutes * 60 + this.a.TimeOfDay.Seconds) / (float)this.j * (float)this.a;
				}
				if (num2 > 365)
				{
					base.a(0, 154 + num, base.ClientRectangle.Width / this.a, this.a);
				}
				else
				{
					base.a(0, num2 - 1, base.ClientRectangle.Width / this.a, this.a, false);
				}
				break;
			case TimeLineInterval.Minute:
				if (this.a == -1)
				{
					base.p().c(11);
					base.p().g(11);
					if (num2 > 365)
					{
						this.a = (77 + num / 2) * 11;
					}
					else
					{
						this.a = (int)this.FirstDate.Subtract(this.MinDate).TotalMinutes * 100 / num2 * num2 / 100 * 11;
					}
				}
				if (dateTime != this.a)
				{
					this.b -= (float)this.a.Subtract(dateTime).TotalSeconds / (float)this.j * (float)this.a;
				}
				else
				{
					this.b -= (float)this.a.TimeOfDay.Seconds / (float)this.j * (float)this.a;
				}
				if (num2 > 365)
				{
					base.a(0, 180 + num, base.ClientRectangle.Width / this.a, this.a);
				}
				else
				{
					base.a(0, num2 - 1, base.ClientRectangle.Width / this.a, this.a, false);
				}
				break;
			case TimeLineInterval.Second:
				if (this.a == -1)
				{
					base.p().c(11);
					base.p().g(11);
					if (num2 > 365)
					{
						this.a = (120 + num / 2) * 11;
					}
					else
					{
						this.a = (int)this.FirstDate.Subtract(this.MinDate).TotalSeconds * 100 / num2 * num2 / 100 * 11;
					}
				}
				if (dateTime != this.a)
				{
					this.b -= (float)this.a.Subtract(dateTime).TotalSeconds / (float)this.j * (float)this.a;
				}
				if (num2 > 365)
				{
					base.a(0, 180 + num, base.ClientRectangle.Width / this.a, this.a);
				}
				else
				{
					base.a(0, num2 - 1, base.ClientRectangle.Width / this.a, this.a, false);
				}
				break;
			}
			if (this.BottomTier.Interval == TimeLineInterval.Year)
			{
				this.a(this.a.AddYears((int)((float)base.ClientRectangle.Width / (float)this.a * (float)this.BottomTier.Count) + 1));
			}
			else if (this.BottomTier.Interval == TimeLineInterval.Month)
			{
				this.a(this.a.AddMonths((int)((float)base.ClientRectangle.Width / (float)this.a * (float)this.BottomTier.Count) + 1));
			}
			else
			{
				this.a(this.a.AddSeconds((double)((float)base.ClientRectangle.Width / (float)this.a * (float)this.j + (float)this.j)));
			}
			if (this.FirstDate <= this.MinDate && this.d >= this.MaxDate)
			{
				base.b(false);
			}
			else
			{
				base.b(true);
			}
			this.b = this.a(this.b, this.d);
			this.G();
			if (this.af() != null && this.a != null)
			{
				Rectangle bounds = JNSAP.a(this.e.a);
				int num6 = base.ClientRectangle.Left + this.n * this.e.a() + 1;
				if (bounds.X < num6)
				{
					int num7 = num6 - bounds.X;
					this.a.a = false;
					bounds.Width -= num7;
					bounds.X = num6;
				}
				else
				{
					this.a.a = true;
				}
				if (bounds.Right > base.ClientRectangle.Right)
				{
					int num8 = bounds.Right - base.ClientRectangle.Right;
					this.a.b = false;
					bounds.Width -= num8;
				}
				else
				{
					this.a.b = true;
				}
				this.a.Bounds = bounds;
			}
			this.x = false;
		}

		// Token: 0x06000201 RID: 513 RVA: 0x0001144C File Offset: 0x0000F64C
		internal new TimeLineFormatStyle a(DateRange A_1, TimeLineFormatStyle A_2, TimeLineFormatStyle A_3)
		{
			TimeLineHourRange timeLineHourRange = this.WorkingHourSchema.a(A_1);
			TimeLineFormatStyle timeLineFormatStyle;
			if (this.a(timeLineHourRange, A_1.Start, A_1.End.Subtract(A_1.Start)))
			{
				timeLineFormatStyle = A_3;
			}
			else
			{
				timeLineFormatStyle = A_2;
			}
			if (timeLineHourRange != null)
			{
				timeLineFormatStyle = timeLineFormatStyle.a(timeLineHourRange.FormatStyle);
			}
			return timeLineFormatStyle;
		}

		// Token: 0x06000202 RID: 514 RVA: 0x000114A8 File Offset: 0x0000F6A8
		private new TimeLineHourRange a(TimeLineHourRangeCollection A_1, DateRange A_2)
		{
			foreach (object obj in A_1)
			{
				TimeLineHourRange timeLineHourRange = (TimeLineHourRange)obj;
				if (JNSAP.a(A_2, timeLineHourRange.DayOfWeek, timeLineHourRange))
				{
					return timeLineHourRange;
				}
			}
			return null;
		}

		// Token: 0x06000203 RID: 515 RVA: 0x0001150C File Offset: 0x0000F70C
		internal void L()
		{
			if (this.o && !this.I)
			{
				if (this.a == null)
				{
					this.a = new JNSP();
				}
				this.a.Clear();
				JNSAG a_ = new JNSAG(RowType.SourceRow, this.a.RootRow, null);
				Graphics graphics = base.CreateGraphics();
				int a_2 = base.g() + base.ClientRectangle.Top + 1;
				this.B = false;
				this.a(graphics, this.a.RootRow.Rows, a_, a_2);
				this.r();
				graphics.Dispose();
			}
			this.x = true;
			base.Invalidate();
		}

		// Token: 0x06000204 RID: 516 RVA: 0x000115B8 File Offset: 0x0000F7B8
		internal new void a(TimeLineField A_1, EditType A_2)
		{
			if (this.s() && this.a != null)
			{
				switch (A_2)
				{
				case EditType.Add:
					if (A_1.DataMemberMapping == DataMemberMapping.Custom)
					{
						this.a.Columns.Add(A_1.DataMember, A_1.Type);
						return;
					}
					break;
				case EditType.Remove:
					if (A_1.DataMemberMapping == DataMemberMapping.Custom)
					{
						this.a.Columns.Remove(A_1.DataMember);
						return;
					}
					break;
				case EditType.Change:
					break;
				case EditType.Clear:
					this.t();
					break;
				default:
					return;
				}
			}
		}

		// Token: 0x06000205 RID: 517 RVA: 0x0001163B File Offset: 0x0000F83B
		public void SuspendTimescaleValidation()
		{
			this.y = false;
			this.M();
		}

		// Token: 0x06000206 RID: 518 RVA: 0x0001164A File Offset: 0x0000F84A
		public void ResumeTimescaleValidation()
		{
			this.y = true;
			if (!this.a(this.b))
			{
				this.N();
				throw new ArgumentException(global::a.a("ᒪᓗᒉᓞᓙᓙᓎᓛᒉᓝᓒᓎᓛᒉᓑᓊᓜᒉᓕᓎᓜᓜᒉᓝᓒᓖᓎᒉᓙᓎᓛᒉᓝᓒᓌᓔᒉᓝᓑᓊᓗᒉᓘᓗᓎᒉᓘᓏᒉᓝᓑᓎᒉᓝᓒᓎᓛᓜᒉᓋᓎᓕᓘᓠᒉᓒᓝᒗ"));
			}
			this.O();
		}

		// Token: 0x06000207 RID: 519 RVA: 0x0001167D File Offset: 0x0000F87D
		private void M()
		{
			this.a = this.b;
			this.a.b();
			this.b.b();
			this.c.b();
		}

		// Token: 0x06000208 RID: 520 RVA: 0x000116AC File Offset: 0x0000F8AC
		private void N()
		{
			this.b = this.a;
			this.a.c();
			this.b.c();
			this.c.c();
		}

		// Token: 0x06000209 RID: 521 RVA: 0x000116DB File Offset: 0x0000F8DB
		internal void O()
		{
			this.z = true;
			this.T();
		}

		// Token: 0x0600020A RID: 522 RVA: 0x000116EC File Offset: 0x0000F8EC
		internal new bool a(TimescaleTiers A_1)
		{
			if (this.y && !this.I && this.TimescaleTiers != TimescaleTiers.OneTier)
			{
				if (!this.a(this.BottomTier, this.MiddleTier))
				{
					return false;
				}
				if (this.TimescaleTiers == TimescaleTiers.ThreeTiers)
				{
					return this.a(this.MiddleTier, this.TopTier);
				}
			}
			return true;
		}

		// Token: 0x0600020B RID: 523 RVA: 0x0001174C File Offset: 0x0000F94C
		internal new bool a(Timescale A_1, Timescale A_2)
		{
			int num = 0;
			int num2 = 0;
			switch (A_1.Interval)
			{
			case TimeLineInterval.Year:
				num = 31536000 * A_1.Count;
				break;
			case TimeLineInterval.Month:
				num = 2419200 * A_1.Count;
				break;
			case TimeLineInterval.Week:
				num = 604800 * A_1.Count;
				break;
			case TimeLineInterval.Day:
				num = 86400 * A_1.Count;
				break;
			case TimeLineInterval.Hour:
				num = 3600 * A_1.Count;
				break;
			case TimeLineInterval.Minute:
				num = 60 * A_1.Count;
				break;
			case TimeLineInterval.Second:
				num = A_1.Count;
				break;
			}
			switch (A_2.Interval)
			{
			case TimeLineInterval.Year:
				num2 = 31536000 * A_2.Count;
				break;
			case TimeLineInterval.Month:
				num2 = 2419200 * A_2.Count;
				break;
			case TimeLineInterval.Week:
				num2 = 604800 * A_2.Count;
				break;
			case TimeLineInterval.Day:
				num2 = 86400 * A_2.Count;
				break;
			case TimeLineInterval.Hour:
				num2 = 3600 * A_2.Count;
				break;
			case TimeLineInterval.Minute:
				num2 = 60 * A_2.Count;
				break;
			case TimeLineInterval.Second:
				num2 = A_2.Count;
				break;
			}
			return num <= num2;
		}

		// Token: 0x0600020C RID: 524 RVA: 0x00011876 File Offset: 0x0000FA76
		internal void P()
		{
			this.x = true;
			base.Invalidate();
		}

		// Token: 0x0600020D RID: 525 RVA: 0x00011885 File Offset: 0x0000FA85
		protected override void OnMouseWheel(MouseEventArgs e)
		{
			base.OnMouseWheel(e);
			this.b(e.Delta);
		}

		// Token: 0x0600020E RID: 526 RVA: 0x0001189C File Offset: 0x0000FA9C
		private new void b(int A_1)
		{
			if (base.Created && this.e == null && !this.d)
			{
				base.b(A_1);
				if (this.f)
				{
					int num = this.a;
					int num2 = 0;
					if (A_1 < 0)
					{
						num2 = 1;
					}
					else if (A_1 > 0)
					{
						num2 = -1;
					}
					if (this.BottomTier.Interval == TimeLineInterval.Year)
					{
						float num3 = (float)num2 * ((float)num / (float)this.a);
						num3 *= (float)DateTimeFormatInfo.CurrentInfo.Calendar.GetDaysInYear(this.a.Year);
						this.FirstDate = this.a.AddDays((double)num3);
					}
					else if (this.BottomTier.Interval == TimeLineInterval.Month)
					{
						float num4 = (float)num2 * ((float)num / (float)this.a);
						num4 *= (float)DateTime.DaysInMonth(this.a.Year, this.a.Month);
						this.FirstDate = this.a.AddDays((double)num4);
					}
					else
					{
						float num5 = (float)num2 * ((float)num / (float)this.a * (float)this.j);
						this.FirstDate = this.a.AddSeconds((double)num5);
					}
					base.p().s();
					this.a = base.p().k();
				}
			}
		}

		// Token: 0x0600020F RID: 527 RVA: 0x000119D8 File Offset: 0x0000FBD8
		public void ScrollUp(int steps)
		{
			if (base.q().Visible)
			{
				JNSAB jnsab = base.q();
				jnsab.e(jnsab.k() - steps);
			}
		}

		// Token: 0x06000210 RID: 528 RVA: 0x000119FA File Offset: 0x0000FBFA
		public void ScrollDown(int steps)
		{
			if (base.q().Visible)
			{
				JNSAB jnsab = base.q();
				jnsab.e(jnsab.k() + steps);
			}
		}

		// Token: 0x06000211 RID: 529 RVA: 0x00011A1C File Offset: 0x0000FC1C
		public void ScrollRight(int steps)
		{
			if (base.p().Visible)
			{
				JNSAB jnsab = base.p();
				jnsab.e(jnsab.k() + steps);
				this.a -= steps;
				this.OnHorizontalScroll(ScrollEventType.ThumbTrack);
			}
		}

		// Token: 0x06000212 RID: 530 RVA: 0x00011A53 File Offset: 0x0000FC53
		public void ScrollLeft(int steps)
		{
			if (base.p().Visible)
			{
				JNSAB jnsab = base.p();
				jnsab.e(jnsab.k() - steps);
				this.a += steps;
				this.OnHorizontalScroll(ScrollEventType.ThumbTrack);
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x06000213 RID: 531 RVA: 0x00011A8A File Offset: 0x0000FC8A
		// (set) Token: 0x06000214 RID: 532 RVA: 0x00011AA1 File Offset: 0x0000FCA1
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public int VerticalScrollbarPosition
		{
			get
			{
				if (base.q() != null)
				{
					return base.q().k();
				}
				return 0;
			}
			set
			{
				if (base.q() != null)
				{
					base.q().e(value);
				}
			}
		}

		// Token: 0x06000215 RID: 533 RVA: 0x00011AB8 File Offset: 0x0000FCB8
		protected override void OnScrollBarScroll(int scrollCode)
		{
			if (!this.ae())
			{
				switch (scrollCode)
				{
				case 7:
				case 8:
					break;
				default:
					if (scrollCode != 12)
					{
						int a_ = 0;
						if (this.d != null)
						{
							a_ = this.d.b();
						}
						base.q().f(a_);
						return;
					}
					break;
				}
				base.p().f(this.a);
				return;
			}
			if (scrollCode > 6)
			{
				switch (scrollCode)
				{
				case 7:
					if (this.a)
					{
						if (this.FirstDate == this.MinDate)
						{
							base.p().e = base.p().h();
							base.p().r();
						}
						else if (base.p().k() == base.p().h())
						{
							base.p().e = base.p().h() + base.p().g();
							base.p().r();
						}
					}
					this.a = base.p().k();
					if (this.a)
					{
						if (this.LastDate >= this.MaxDate.AddMinutes(-1.0))
						{
							base.p().e = base.p().q();
							base.p().r();
						}
						else if (base.p().k() == base.p().q())
						{
							base.p().e = base.p().q() - base.p().g();
							base.p().r();
						}
					}
					this.a = base.p().k();
					return;
				case 8:
					break;
				default:
					return;
				}
			}
			else if (this.d != null)
			{
				this.d.b();
				base.q().k();
				int rowHeight = this.RowHeight;
				if (base.q().k() < this.a.Count)
				{
					this.d = (JNSAG)this.a[base.q().k()];
				}
				else
				{
					this.d = null;
				}
				this.r();
				base.Invalidate();
			}
		}

		// Token: 0x06000216 RID: 534 RVA: 0x00011CE5 File Offset: 0x0000FEE5
		protected internal override void OnScrollFindNext(EventArgs e)
		{
		}

		// Token: 0x06000217 RID: 535 RVA: 0x00011CE8 File Offset: 0x0000FEE8
		private new void a(JNSAG A_1, DateTime A_2, int A_3, int A_4)
		{
			JanusRow janusRow = null;
			JanusRow janusRow2;
			if (A_1 != null && A_1.a() != null)
			{
				janusRow2 = A_1.a();
			}
			else
			{
				janusRow2 = this.ai().RootRow;
			}
			JanusRow[] dataRows = janusRow2.GetDataRows((JanusTableBase)this.a.RootTable);
			for (int i = dataRows.Length - 1; i >= 0; i--)
			{
				JanusRow janusRow3 = dataRows[i];
				TimeLineItem timeLineItem = JNSL.a(janusRow3);
				if (timeLineItem != null && A_2 >= timeLineItem.StartTime && (!(A_2 == timeLineItem.StartTime) || (timeLineItem.b() != A_3 && timeLineItem.d() <= A_4)))
				{
					janusRow = janusRow3;
					break;
				}
			}
			if (janusRow != null)
			{
				this.f = JNSL.a(janusRow);
				this.k(this.f);
				this.b(janusRow);
				base.Update();
				this.c = this.a((int)this.f.a.Location.X, (int)this.f.a.Location.Y);
				return;
			}
			JNSAG jnsag = this.f();
			if (jnsag != null)
			{
				this.c = jnsag;
				this.f = null;
				this.b(this.c);
				this.b(this.c.a());
			}
		}

		// Token: 0x06000218 RID: 536 RVA: 0x00011E2C File Offset: 0x0001002C
		private new void a(JNSAG A_1, DateTime A_2, int A_3, int A_4, object A_5)
		{
			JanusRow janusRow = null;
			JanusRow janusRow2;
			if (A_1 != null && A_1.a() != null)
			{
				janusRow2 = A_1.a();
			}
			else
			{
				janusRow2 = this.ai().RootRow;
			}
			JanusRow[] dataRows = janusRow2.GetDataRows((JanusTableBase)this.a.RootTable);
			for (int i = dataRows.Length - 1; i >= 0; i--)
			{
				JanusRow janusRow3 = dataRows[i];
				TimeLineItem timeLineItem = JNSL.a(janusRow3);
				if (timeLineItem != null)
				{
					object value = timeLineItem.GetValue(this.Groups[this.Groups.Count - 1].Field);
					if ((A_5 == null || A_5.Equals(value)) && (A_5 != null || A_5 == value) && A_2 >= timeLineItem.StartTime && (!(A_2 == timeLineItem.StartTime) || (timeLineItem.b() != A_3 && timeLineItem.d() <= A_4)))
					{
						janusRow = janusRow3;
						break;
					}
				}
			}
			if (janusRow != null)
			{
				this.f = JNSL.a(janusRow);
				this.k(this.f);
				this.b(janusRow);
				base.Update();
				this.c = this.a((int)this.f.a.Location.X, (int)this.f.a.Location.Y);
				return;
			}
			JNSAG jnsag = this.f();
			if (jnsag != null)
			{
				this.f = null;
				this.c = jnsag;
				this.b(this.c);
				this.b(this.c.a());
			}
		}

		// Token: 0x06000219 RID: 537 RVA: 0x00011FB4 File Offset: 0x000101B4
		private new void b(JNSAG A_1, DateTime A_2, int A_3, int A_4, object A_5)
		{
			JanusRow janusRow = null;
			JanusRow janusRow2;
			if (A_1 != null && A_1.a() != null)
			{
				janusRow2 = A_1.a();
			}
			else if (A_1 != null && A_1.a() != null)
			{
				janusRow2 = A_1.a().a();
			}
			else
			{
				janusRow2 = this.ai().RootRow;
			}
			foreach (JanusRow janusRow3 in janusRow2.GetDataRows((JanusTableBase)this.a.RootTable))
			{
				TimeLineItem timeLineItem = JNSL.a(janusRow3);
				if (timeLineItem != null)
				{
					object value = timeLineItem.GetValue(this.Groups[this.Groups.Count - 1].Field);
					if ((A_5 == null || A_5.Equals(value)) && (A_5 != null || A_5 == value) && A_2 <= timeLineItem.StartTime && (!(A_2 == timeLineItem.StartTime) || (timeLineItem.b() != A_3 && timeLineItem.d() >= A_4)))
					{
						janusRow = janusRow3;
						break;
					}
				}
			}
			if (janusRow != null)
			{
				this.f = JNSL.a(janusRow);
				this.k(this.f);
				this.b(janusRow);
				base.Update();
				this.c = this.a((int)this.f.a.Location.X, (int)this.f.a.Location.Y);
				return;
			}
			JanusRow[] dataRows;
			foreach (JanusRow janusRow4 in dataRows)
			{
				TimeLineItem timeLineItem2 = JNSL.a(janusRow4);
				if (timeLineItem2 != null && timeLineItem2.StartTime > this.MinDate)
				{
					this.f = timeLineItem2;
					this.k(this.f);
					this.b(janusRow4);
					base.Update();
					this.c = this.a((int)this.f.a.Location.X, (int)this.f.a.Location.Y);
					return;
				}
			}
			this.c = this.e();
			if (this.c != null)
			{
				this.f = null;
				this.b(this.c);
				this.b(this.c.a());
			}
		}

		// Token: 0x0600021A RID: 538 RVA: 0x000121F8 File Offset: 0x000103F8
		private new void b(JNSAG A_1, DateTime A_2, int A_3, int A_4)
		{
			JanusRow janusRow = null;
			JanusRow janusRow2;
			if (A_1 != null && A_1.a() != null)
			{
				janusRow2 = A_1.a();
			}
			else
			{
				janusRow2 = this.ai().RootRow;
			}
			foreach (JanusRow janusRow3 in janusRow2.GetDataRows((JanusTableBase)this.a.RootTable))
			{
				TimeLineItem timeLineItem = JNSL.a(janusRow3);
				if (timeLineItem != null && A_2 <= timeLineItem.StartTime && (!(A_2 == timeLineItem.StartTime) || (timeLineItem.b() != A_3 && timeLineItem.d() >= A_4)))
				{
					janusRow = janusRow3;
					break;
				}
			}
			if (janusRow != null)
			{
				this.f = JNSL.a(janusRow);
				this.k(this.f);
				this.b(janusRow);
				base.Update();
				if (this.f != null)
				{
					this.c = this.a((int)this.f.a.Location.X, (int)this.f.a.Location.Y);
					return;
				}
			}
			else
			{
				JanusRow[] dataRows;
				foreach (JanusRow janusRow4 in dataRows)
				{
					TimeLineItem timeLineItem2 = JNSL.a(janusRow4);
					if (timeLineItem2 != null && timeLineItem2.StartTime > this.MinDate)
					{
						this.f = timeLineItem2;
						this.k(this.f);
						this.b(janusRow4);
						base.Update();
						this.c = this.a((int)this.f.a.Location.X, (int)this.f.a.Location.Y);
						return;
					}
				}
				this.c = this.e();
				if (this.c != null)
				{
					this.f = null;
					this.b(this.c);
					this.b(this.c.a());
				}
			}
		}

		// Token: 0x0600021B RID: 539 RVA: 0x000123E8 File Offset: 0x000105E8
		public void EnsureVisible(TimeLineItem item)
		{
			this.ae();
			if (item == null)
			{
				return;
			}
			if (this.z)
			{
				if (!this.y)
				{
					this.ResumeTimescaleValidation();
				}
				this.I();
			}
			if (this.B)
			{
				this.L();
			}
			if (this.x)
			{
				this.K();
			}
			JanusRow janusRow = this.a(this.a.RootRow.Rows, item);
			if (janusRow != null)
			{
				this.b(janusRow);
			}
		}

		// Token: 0x0600021C RID: 540 RVA: 0x0001245C File Offset: 0x0001065C
		private new JanusRow a(JanusRowCollection A_1, TimeLineItem A_2)
		{
			if (A_1 != null)
			{
				foreach (object obj in ((IEnumerable)A_1))
				{
					JanusRow janusRow = (JanusRow)obj;
					TimeLineItem timeLineItem = JNSL.a(janusRow);
					if (timeLineItem == A_2)
					{
						return janusRow;
					}
					JanusRow janusRow2 = this.a(janusRow.Rows, A_2);
					if (janusRow2 != null)
					{
						return janusRow2;
					}
				}
			}
			return null;
		}

		// Token: 0x0600021D RID: 541 RVA: 0x000124DC File Offset: 0x000106DC
		public void EnsureVisible(DateTime date)
		{
			this.ae();
			if (this.z)
			{
				if (!this.y)
				{
					this.ResumeTimescaleValidation();
				}
				this.I();
			}
			int num = 0;
			if (this.Groups.Count > 0)
			{
				num = (int)((float)(this.n * (this.Groups.Count - 1)) / (float)this.a * (float)this.j) + 1;
				if (this.q)
				{
					num += (int)((float)this.b / (float)this.a * (float)this.j) + 1;
				}
			}
			num += (int)((float)base.ClientRectangle.Left / (float)this.a * (float)this.j);
			DateTime dateTime = date;
			dateTime = dateTime.AddSeconds((double)(-(double)num));
			if (dateTime > DateTime.MinValue)
			{
				this.FirstDate = dateTime;
				return;
			}
			this.FirstDate = this.b;
		}

		// Token: 0x0600021E RID: 542 RVA: 0x000125BC File Offset: 0x000107BC
		private new void b(JanusRow A_1)
		{
			TimeLineItem timeLineItem = JNSL.a(A_1);
			if (timeLineItem == null || !timeLineItem.a.Visible)
			{
				return;
			}
			A_1.EnsureVisible();
			int num = timeLineItem.c() + timeLineItem.d();
			if (base.q().k() + base.q().g() < num + 1)
			{
				base.q().e(num + 1 - base.q().g());
			}
			else if (base.q().k() > num)
			{
				base.q().e(num);
			}
			int num2 = 0;
			if (timeLineItem.a() > 0)
			{
				num2 = (int)((float)(this.n * timeLineItem.a()) / (float)this.a * (float)this.j) + 1;
				if (this.q)
				{
					num2 += (int)((float)this.b / (float)this.a * (float)this.j) + 1;
				}
			}
			else if (this.Groups.Count > 0 && this.ShowLastGroupAsRowHeader)
			{
				num2 += (int)((float)this.b / (float)this.a * (float)this.j) + 1;
			}
			DateTime dateTime = timeLineItem.StartTime;
			if (dateTime > DateTime.MinValue)
			{
				dateTime = this.a(dateTime, this.BottomTier.Interval, this.BottomTier.Count).AddSeconds((double)(-(double)num2));
				this.FirstDate = dateTime;
			}
			else
			{
				this.FirstDate = this.b;
			}
			this.i(timeLineItem);
		}

		// Token: 0x0600021F RID: 543 RVA: 0x00012727 File Offset: 0x00010927
		protected internal override void OnScrollFindPrevious(EventArgs e)
		{
		}

		// Token: 0x06000220 RID: 544 RVA: 0x0001272C File Offset: 0x0001092C
		protected internal override void OnHorizontalScroll(ScrollEventType eventType)
		{
			int num = 0;
			int num2 = 0;
			DateTime dateTime = this.FirstDate;
			switch (eventType)
			{
			case ScrollEventType.SmallDecrement:
				num = -1;
				num2 = this.a;
				break;
			case ScrollEventType.SmallIncrement:
				num = 1;
				num2 = this.a;
				break;
			case ScrollEventType.LargeDecrement:
				num = -base.p().g() / base.p().i();
				num2 = this.a;
				break;
			case ScrollEventType.LargeIncrement:
				num = base.p().g() / base.p().i();
				num2 = this.a;
				break;
			case ScrollEventType.ThumbPosition:
				num2 = this.a;
				break;
			case ScrollEventType.ThumbTrack:
				num = base.p().k() - this.a;
				num2 = 8;
				break;
			case ScrollEventType.EndScroll:
				num2 = this.a;
				break;
			}
			if (this.BottomTier.Interval == TimeLineInterval.Year)
			{
				if (num2 % this.a == 0)
				{
					int num3 = num * num2 / this.a;
					dateTime = this.a.AddYears(num3 * this.BottomTier.Count);
				}
				else
				{
					float num4 = (float)num * ((float)num2 / (float)this.a);
					num4 *= (float)DateTimeFormatInfo.CurrentInfo.Calendar.GetDaysInYear(this.a.Year);
					this.a = base.p().k();
					dateTime = this.a.AddDays((double)(num4 * (float)this.BottomTier.Count));
				}
			}
			else if (this.BottomTier.Interval == TimeLineInterval.Month)
			{
				if (num2 % this.a == 0)
				{
					int num5 = num * num2 / this.a;
					dateTime = this.a.AddMonths(num5 * this.BottomTier.Count);
				}
				else
				{
					float num6 = (float)num * ((float)num2 / (float)this.a);
					num6 *= (float)DateTime.DaysInMonth(this.a.Year, this.a.Month);
					this.a = base.p().k();
					dateTime = this.a.AddDays((double)(num6 * (float)this.BottomTier.Count));
				}
			}
			else
			{
				float num7 = (float)num * ((float)num2 / (float)this.a * (float)this.j);
				dateTime = this.a.AddSeconds((double)((int)Math.Ceiling((double)num7)));
				if (dateTime != this.FirstDate)
				{
					this.a = base.p().k();
				}
			}
			if (dateTime < this.MinDate)
			{
				dateTime = this.MinDate;
			}
			if (dateTime.Add(this.LastDate.Subtract(this.FirstDate)) > this.MaxDate)
			{
				dateTime = this.MaxDate.Subtract(this.LastDate.Subtract(this.FirstDate));
			}
			this.FirstDate = dateTime;
		}

		// Token: 0x06000221 RID: 545 RVA: 0x000129F6 File Offset: 0x00010BF6
		internal bool Q()
		{
			return this.A;
		}

		// Token: 0x06000222 RID: 546 RVA: 0x000129FE File Offset: 0x00010BFE
		internal void c(bool A_1)
		{
			if (this.A != A_1)
			{
				this.A = A_1;
				base.Invalidate();
				base.h();
			}
		}

		// Token: 0x06000223 RID: 547 RVA: 0x00012A1C File Offset: 0x00010C1C
		internal Pen R()
		{
			if (this.b(ThemedArea.Border))
			{
				if (this.a == null)
				{
					this.a = new JNSY(base.VisualStyle, base.Office2007ColorScheme, base.Office2007CustomColor);
				}
				return this.a.a(this.a(ThemedArea.Border));
			}
			return new Pen(SystemColors.ControlDarkDark);
		}

		// Token: 0x06000224 RID: 548 RVA: 0x00012A74 File Offset: 0x00010C74
		protected override void OnPaint(PaintEventArgs e)
		{
			long num = DateTime.Now.Ticks;
			if (base.VisualStyle == VisualStyle.Office2007 || (base.ThemedAreas != ThemedArea.None && JNSX.a(base.j())))
			{
				this.c(true);
				if (this.a == null)
				{
					this.a = new JNSY(base.VisualStyle, base.Office2007ColorScheme, base.Office2007CustomColor);
				}
			}
			else
			{
				this.c(false);
			}
			if (this.z)
			{
				if (!this.y)
				{
					this.ResumeTimescaleValidation();
				}
				this.I();
			}
			if (this.B)
			{
				this.L();
			}
			if (this.x)
			{
				this.K();
			}
			DrawTimeLineAreaEventArgs drawTimeLineAreaEventArgs = new DrawTimeLineAreaEventArgs(e.Graphics, this, OwnerDrawnArea.ControlBackground, base.ClientRectangle, null, null, DateTime.MinValue);
			this.a(drawTimeLineAreaEventArgs);
			if (!drawTimeLineAreaEventArgs.Handled)
			{
				this.a(e.Graphics, base.ClientRectangle, this.BackgroundImage, e.ClipRectangle);
			}
			if (this.BottomTier.Interval != TimeLineInterval.Year && this.BottomTier.Interval != TimeLineInterval.Month && this.BottomTier.Interval != TimeLineInterval.Week)
			{
				this.a(e.Graphics, base.ClientRectangle, this.FirstDate, this.a, (int)this.b);
			}
			if (this.HighlightCurrentTime)
			{
				this.a(e.Graphics);
			}
			JNSE jnse = new JNSE(!this.UseCompatibleTextRendering);
			jnse.a(StringAlignment.Near);
			jnse.b(StringAlignment.Center);
			jnse.a(StringTrimming.EllipsisCharacter);
			Rectangle clientRectangle = base.ClientRectangle;
			clientRectangle.Height = base.g() + 1;
			if (this.GridLines != GridLines.None)
			{
				this.a(e.Graphics, base.ClientRectangle);
			}
			this.a(e.Graphics, e.ClipRectangle, jnse);
			Region clip = e.Graphics.Clip;
			Region region = new Region(new Rectangle(clientRectangle.Left, clientRectangle.Top, clientRectangle.Width, clientRectangle.Height + 1));
			e.Graphics.Clip = region;
			if (this.TimescaleTiers == TimescaleTiers.ThreeTiers)
			{
				bool flag = this.w;
				if (flag && (this.MiddleTier.Interval == TimeLineInterval.Month || this.MiddleTier.Interval == TimeLineInterval.Week || this.MiddleTier.Interval == TimeLineInterval.Day))
				{
					flag = false;
				}
				this.a(e.Graphics, this.TopTier, this.a, this.TopTier.a(), e.ClipRectangle, flag, true, true);
			}
			if (this.TimescaleTiers != TimescaleTiers.OneTier)
			{
				bool flag2 = this.w;
				if (flag2 && this.BottomTier.Interval == TimeLineInterval.Week)
				{
					flag2 = false;
				}
				this.a(e.Graphics, this.MiddleTier, this.a, this.MiddleTier.a(), e.ClipRectangle, flag2, this.b == TimescaleTiers.TwoTiers, false);
				if (this.TimescaleTiers == TimescaleTiers.ThreeTiers)
				{
					e.Graphics.DrawLine(SystemPens.ControlLightLight, this.MiddleTier.a().Left, this.MiddleTier.a().Top, this.MiddleTier.a().Right, this.MiddleTier.a().Top);
				}
			}
			this.a(e.Graphics, this.a, this.BottomTier.a(), this.b, this.a, e.ClipRectangle, this.BottomTier.b());
			region.Dispose();
			int num2 = clientRectangle.Left;
			if (this.Groups.Count > 0)
			{
				num2 = (this.Groups.Count - 1) * this.n + clientRectangle.Left + 1;
				if (this.ShowLastGroupAsRowHeader && this.Groups.Count > 0)
				{
					num2 += this.RowHeaderWidth;
				}
			}
			region = new Region(new Rectangle(num2, base.g() + clientRectangle.Top + 1, base.ClientRectangle.Width - num2 + clientRectangle.Left, base.ClientRectangle.Height - base.g()));
			e.Graphics.Clip = region;
			this.a(e.Graphics, jnse, e.ClipRectangle);
			region.Dispose();
			e.Graphics.Clip = clip;
			jnse.c();
			base.a(e.Graphics, base.a(), this.a, base.i());
			this.S();
			base.OnPaint(e);
			if (this.e)
			{
				this.OnLastDateChanged(EventArgs.Empty);
				this.e = false;
			}
			num = DateTime.Now.Ticks - num;
		}

		// Token: 0x06000225 RID: 549 RVA: 0x00012F24 File Offset: 0x00011124
		private void S()
		{
			if (this.a != null)
			{
				this.a.b();
				this.a = null;
			}
			if (this.a != null)
			{
				this.a.Dispose();
				this.a = null;
			}
			if (this.c != null)
			{
				this.c.Dispose();
				this.c = null;
			}
			if (this.b != null)
			{
				this.b.Dispose();
				this.b = null;
			}
			if (this.d != null)
			{
				this.d.Dispose();
				this.d = null;
			}
			this.a.j();
		}

		// Token: 0x06000226 RID: 550 RVA: 0x00012FC0 File Offset: 0x000111C0
		protected override void OnClientResize()
		{
			this.ae();
			if (this.a != null)
			{
				foreach (object obj in this.a)
				{
					JNSAG jnsag = (JNSAG)obj;
					Rectangle a_ = jnsag.a();
					if (!a_.IsEmpty)
					{
						a_.Width = base.ClientRectangle.Right - a_.X;
						jnsag.a(a_);
					}
				}
			}
			this.P();
		}

		// Token: 0x06000227 RID: 551 RVA: 0x00013060 File Offset: 0x00011260
		internal void T()
		{
			this.U();
			this.P();
		}

		// Token: 0x06000228 RID: 552 RVA: 0x0001306E File Offset: 0x0001126E
		internal void U()
		{
			this.B = true;
			base.Invalidate();
		}

		// Token: 0x06000229 RID: 553 RVA: 0x00013080 File Offset: 0x00011280
		public TimeLineGroupRow GetGroupRowAt()
		{
			Point pt = base.PointToClient(Cursor.Position);
			return this.GetGroupRowAt(pt);
		}

		// Token: 0x0600022A RID: 554 RVA: 0x000130A0 File Offset: 0x000112A0
		public TimeLineGroupRow GetGroupRowAt(Point pt)
		{
			return this.GetGroupRowAt(pt.X, pt.Y);
		}

		// Token: 0x0600022B RID: 555 RVA: 0x000130B8 File Offset: 0x000112B8
		public TimeLineGroupRow GetGroupRowAt(int x, int y)
		{
			TimeLineGroupRow result;
			try
			{
				JNSAG jnsag = this.a(x, y);
				if (jnsag != null && jnsag.a() != RowType.SourceRow)
				{
					if (jnsag.a() == RowType.Group)
					{
						JanusGroupRow a_ = jnsag.a() as JanusGroupRow;
						return this.c(a_);
					}
					for (jnsag = jnsag.a(); jnsag != null; jnsag = jnsag.a())
					{
						if (jnsag.a() == RowType.Group)
						{
							return this.c(jnsag.a());
						}
					}
				}
				result = null;
			}
			catch
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600022C RID: 556 RVA: 0x00013140 File Offset: 0x00011340
		private new JNSAG a(Point A_1)
		{
			return this.a(A_1.X, A_1.Y);
		}

		// Token: 0x0600022D RID: 557 RVA: 0x00013158 File Offset: 0x00011358
		private new JNSAG a(int A_1, int A_2)
		{
			if (this.a != null)
			{
				foreach (object obj in this.a)
				{
					JNSAG jnsag = (JNSAG)obj;
					if (jnsag.a().Contains(A_1, A_2))
					{
						return jnsag;
					}
				}
			}
			return null;
		}

		// Token: 0x0600022E RID: 558 RVA: 0x000131D0 File Offset: 0x000113D0
		private JNSAG c(int A_1)
		{
			if (this.a != null)
			{
				foreach (object obj in this.a)
				{
					JNSAG jnsag = (JNSAG)obj;
					if (jnsag.b() == A_1)
					{
						return jnsag;
					}
				}
			}
			return null;
		}

		// Token: 0x0600022F RID: 559 RVA: 0x0001323C File Offset: 0x0001143C
		public TimeLineArea HitTest()
		{
			Point point = Cursor.Position;
			point = base.PointToClient(point);
			return this.HitTest(point.X, point.Y);
		}

		// Token: 0x06000230 RID: 560 RVA: 0x0001326B File Offset: 0x0001146B
		public TimeLineArea HitTest(Point pt)
		{
			return this.HitTest(pt.X, pt.Y);
		}

		// Token: 0x06000231 RID: 561 RVA: 0x00013284 File Offset: 0x00011484
		public TimeLineArea HitTest(int x, int y)
		{
			if (!base.ClientRectangle.Contains(x, y))
			{
				return TimeLineArea.None;
			}
			if (this.GetItemAt(x, y) != null)
			{
				return TimeLineArea.TimeLineItem;
			}
			if (this.MiddleTier.a().Contains(x, y))
			{
				return TimeLineArea.MiddleTier;
			}
			if (this.BottomTier.a().Contains(x, y))
			{
				return TimeLineArea.BottomTier;
			}
			if (this.TopTier.a().Contains(x, y))
			{
				return TimeLineArea.TopTier;
			}
			if (this.a != null)
			{
				foreach (object obj in this.a)
				{
					JNSAG jnsag = (JNSAG)obj;
					if (jnsag.a().Contains(x, y))
					{
						if (jnsag.a() != RowType.Group)
						{
							if (jnsag.a() != null)
							{
								if (jnsag.a().a.Contains(x, y))
								{
									return TimeLineArea.ExpandBox;
								}
								int num = base.ClientRectangle.Left + this.n * jnsag.c();
								if (x > num && x < num + this.RowHeaderWidth)
								{
									return TimeLineArea.RowHeader;
								}
							}
							return TimeLineArea.Background;
						}
						if (jnsag.c().Contains(x, y))
						{
							return TimeLineArea.ExpandBox;
						}
						return TimeLineArea.GroupRow;
					}
				}
				return TimeLineArea.GroupIndent;
			}
			return TimeLineArea.GroupIndent;
		}

		// Token: 0x06000232 RID: 562 RVA: 0x000133F4 File Offset: 0x000115F4
		public void MoveFirst()
		{
			DateTime t = DateTime.MaxValue;
			TimeLineItem timeLineItem = null;
			foreach (object obj in this.a)
			{
				TimeLineItem timeLineItem2 = (TimeLineItem)obj;
				if (timeLineItem2.StartTime < t)
				{
					t = timeLineItem2.StartTime;
					timeLineItem = timeLineItem2;
				}
			}
			this.b(FocusZone.Items);
			if (timeLineItem != null)
			{
				this.CurrentItem = timeLineItem;
			}
		}

		// Token: 0x06000233 RID: 563 RVA: 0x0001347C File Offset: 0x0001167C
		public void MoveLast()
		{
			DateTime t = DateTime.MinValue;
			TimeLineItem timeLineItem = null;
			foreach (object obj in this.a)
			{
				TimeLineItem timeLineItem2 = (TimeLineItem)obj;
				if (timeLineItem2.StartTime > t)
				{
					t = timeLineItem2.StartTime;
					timeLineItem = timeLineItem2;
				}
			}
			this.b(FocusZone.Items);
			if (timeLineItem != null)
			{
				this.CurrentItem = timeLineItem;
			}
		}

		// Token: 0x06000234 RID: 564 RVA: 0x00013504 File Offset: 0x00011704
		public void MovePrevious()
		{
			if (this.CurrentItem != null)
			{
				this.MovePrevious(this.CurrentItem);
			}
		}

		// Token: 0x06000235 RID: 565 RVA: 0x0001351C File Offset: 0x0001171C
		public void MovePrevious(TimeLineItem item)
		{
			if (item == null)
			{
				throw new ArgumentNullException();
			}
			DateTime startTime = item.StartTime;
			DateTime t = DateTime.MinValue;
			int num = item.d();
			TimeLineItem timeLineItem = null;
			foreach (object obj in this.a)
			{
				TimeLineItem timeLineItem2 = (TimeLineItem)obj;
				DateTime startTime2 = timeLineItem2.StartTime;
				if (startTime2 <= startTime && startTime2 >= t && (!(startTime2 == startTime) || (!item.Equals(timeLineItem2) && timeLineItem2.d() < num)))
				{
					t = startTime2;
					timeLineItem = timeLineItem2;
				}
			}
			this.b(FocusZone.Items);
			if (timeLineItem != null)
			{
				this.CurrentItem = timeLineItem;
			}
		}

		// Token: 0x06000236 RID: 566 RVA: 0x000135E8 File Offset: 0x000117E8
		public void MovePrevious(TimeLineItem item, bool sameGroup)
		{
			if (item == null)
			{
				throw new ArgumentNullException();
			}
			if (!sameGroup && this.Groups.Count > 0)
			{
				this.MovePrevious(item);
				return;
			}
			if (this.Groups.Count == 0)
			{
				this.a((JNSAG)this.a[item.d()], item.StartTime, item.b(), item.d());
			}
			else
			{
				foreach (object obj in this.a)
				{
					JNSAG jnsag = (JNSAG)obj;
					if (jnsag.a() == RowType.Group)
					{
						if (jnsag.c() == item.a() && jnsag.b() == item.c() - 1)
						{
							this.a(jnsag, item.StartTime, item.b(), item.d());
						}
					}
					else if (jnsag.a() != null && jnsag.c() == item.a() && jnsag.b() == item.c())
					{
						this.a(jnsag.a(), item.StartTime, item.b(), item.d(), jnsag.a().a().GroupValue);
					}
				}
			}
			this.b(FocusZone.Items);
			if (this.f != null)
			{
				this.EnsureVisible(this.f);
				this.k(this.f);
			}
		}

		// Token: 0x06000237 RID: 567 RVA: 0x00013760 File Offset: 0x00011960
		public void MoveNext()
		{
			if (this.CurrentItem != null)
			{
				this.MoveNext(this.CurrentItem);
			}
		}

		// Token: 0x06000238 RID: 568 RVA: 0x00013778 File Offset: 0x00011978
		public void MoveNext(TimeLineItem item)
		{
			if (item == null)
			{
				throw new ArgumentNullException();
			}
			DateTime startTime = item.StartTime;
			DateTime t = DateTime.MaxValue;
			TimeLineItem timeLineItem = null;
			foreach (object obj in this.a)
			{
				TimeLineItem timeLineItem2 = (TimeLineItem)obj;
				DateTime startTime2 = timeLineItem2.StartTime;
				if (startTime2 >= startTime && startTime2 < t && (!(startTime2 == startTime) || (!item.Equals(timeLineItem2) && timeLineItem2.d() > item.d())))
				{
					t = startTime2;
					timeLineItem = timeLineItem2;
				}
			}
			this.b(FocusZone.Items);
			if (timeLineItem != null)
			{
				this.CurrentItem = timeLineItem;
			}
		}

		// Token: 0x06000239 RID: 569 RVA: 0x0001383C File Offset: 0x00011A3C
		public void MoveNext(TimeLineItem item, bool sameGroup)
		{
			if (item == null)
			{
				throw new ArgumentNullException();
			}
			if (!sameGroup && this.Groups.Count > 0)
			{
				this.MoveNext(item);
				return;
			}
			if (this.Groups.Count == 0)
			{
				this.b((JNSAG)this.a[item.d()], item.StartTime, item.b(), item.d());
			}
			else
			{
				foreach (object obj in this.a)
				{
					JNSAG jnsag = (JNSAG)obj;
					if (jnsag.a() == RowType.Group)
					{
						if (jnsag.c() == item.a() && jnsag.b() == item.c() - 1)
						{
							this.b(jnsag, item.StartTime, item.b(), item.d());
						}
					}
					else if (jnsag.a() != null && jnsag.c() == item.a() && jnsag.b() == item.c())
					{
						this.b(jnsag.a(), item.StartTime, item.b(), item.d(), jnsag.a().a().GroupValue);
					}
				}
			}
			this.b(FocusZone.Items);
			if (this.f != null)
			{
				this.EnsureVisible(this.f);
				this.k(this.f);
			}
		}

		// Token: 0x0600023A RID: 570 RVA: 0x000139B4 File Offset: 0x00011BB4
		public TimeLineItem GetNextItem(TimeLineItem item)
		{
			if (this.Groups.Count == 0)
			{
				this.b((JNSAG)this.a[item.d()], item.StartTime, item.b(), item.d());
				return this.f;
			}
			foreach (object obj in this.a)
			{
				JNSAG jnsag = (JNSAG)obj;
				if ((jnsag.a() == RowType.Group || jnsag.a() != null) && jnsag.c() == item.a())
				{
					this.b(jnsag, item.StartTime, item.b(), item.d());
					return this.f;
				}
			}
			return null;
		}

		// Token: 0x0600023B RID: 571 RVA: 0x00013A8C File Offset: 0x00011C8C
		public TimeLineItem GetPreviousItem(TimeLineItem item)
		{
			if (this.Groups.Count == 0)
			{
				this.a((JNSAG)this.a[item.d()], item.StartTime, item.b(), item.d());
				return this.f;
			}
			foreach (object obj in this.a)
			{
				JNSAG jnsag = (JNSAG)obj;
				if ((jnsag.a() == RowType.Group || jnsag.a() != null) && jnsag.c() == item.a())
				{
					this.a(jnsag, item.StartTime, item.b(), item.d());
					return this.f;
				}
			}
			return null;
		}

		// Token: 0x0600023C RID: 572 RVA: 0x00013B64 File Offset: 0x00011D64
		public TimeLineItem[] GetItemsFromRange(DateRange range)
		{
			ArrayList arrayList = this.a.a(range);
			TimeLineItem[] array = new TimeLineItem[arrayList.Count];
			int num = 0;
			foreach (object obj in arrayList)
			{
				TimeLineItem value = (TimeLineItem)obj;
				array.SetValue(value, num);
				num++;
			}
			return array;
		}

		// Token: 0x0600023D RID: 573 RVA: 0x00013BE0 File Offset: 0x00011DE0
		public TimeLineItem GetItemAt(int x, int y)
		{
			if (this.b == null)
			{
				return null;
			}
			if (x < this.f(base.ClientRectangle.Left))
			{
				return null;
			}
			if (this.MiddleTier.a().Contains(x, y))
			{
				return null;
			}
			if (this.BottomTier.a().Contains(x, y))
			{
				return null;
			}
			if (this.TopTier.a().Contains(x, y))
			{
				return null;
			}
			for (int i = this.b.Count - 1; i >= 0; i--)
			{
				TimeLineItem timeLineItem = (TimeLineItem)this.b[i];
				if (timeLineItem.a.Contains((float)x, (float)y))
				{
					return timeLineItem;
				}
			}
			return null;
		}

		// Token: 0x0600023E RID: 574 RVA: 0x00013C9B File Offset: 0x00011E9B
		public TimeLineItem GetItemAt(Point pt)
		{
			return this.GetItemAt(pt.X, pt.Y);
		}

		// Token: 0x0600023F RID: 575 RVA: 0x00013CB4 File Offset: 0x00011EB4
		public TimeLineItem GetItemAt()
		{
			Point point = base.PointToClient(Cursor.Position);
			return this.GetItemAt(point.X, point.Y);
		}

		// Token: 0x06000240 RID: 576 RVA: 0x00013CE1 File Offset: 0x00011EE1
		private JNSAG V()
		{
			return this.b;
		}

		// Token: 0x06000241 RID: 577 RVA: 0x00013CEC File Offset: 0x00011EEC
		private new void a(JNSAG A_1)
		{
			if (this.b != A_1)
			{
				if (this.b != null)
				{
					this.b.a(false);
					if (this.b(ThemedArea.GroupRows))
					{
						base.Invalidate(this.b.c());
					}
				}
				this.b = A_1;
				if (this.b != null)
				{
					this.b.a(true);
					if (this.b(ThemedArea.GroupRows))
					{
						base.Invalidate(this.b.c());
					}
				}
			}
		}

		// Token: 0x06000242 RID: 578 RVA: 0x00013D65 File Offset: 0x00011F65
		private TimeLineItem W()
		{
			return this.b;
		}

		// Token: 0x06000243 RID: 579 RVA: 0x00013D70 File Offset: 0x00011F70
		private void h(TimeLineItem A_1)
		{
			if (this.b != A_1)
			{
				if (this.b != null)
				{
					if (this.a != null)
					{
						this.a.Dispose();
						this.a = null;
					}
					if (this.a != null)
					{
						this.a.r();
						this.a = null;
					}
				}
				this.b = A_1;
				if (this.b != null)
				{
					string text = global::a.a("");
					switch (this.a)
					{
					case ItemToolTip.UseItemText:
						text = this.b.Text;
						break;
					case ItemToolTip.UseToolTipMember:
						text = this.f(this.b);
						break;
					case ItemToolTip.UseToolTipText:
						text = this.b.ToolTipText;
						break;
					}
					if (text.Length > 0)
					{
						this.a(this.b, text);
					}
				}
			}
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x06000244 RID: 580 RVA: 0x00013E3B File Offset: 0x0001203B
		// (set) Token: 0x06000245 RID: 581 RVA: 0x00013E43 File Offset: 0x00012043
		[Localizable(true)]
		[Description("Indicates the hour time format for the TimeLine")]
		[Category("Timescale")]
		[DefaultValue(TimeFormat.TwelveHours)]
		public TimeFormat TimeFormat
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
					base.Invalidate();
				}
			}
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x06000246 RID: 582 RVA: 0x00013E5B File Offset: 0x0001205B
		// (set) Token: 0x06000247 RID: 583 RVA: 0x00013E63 File Offset: 0x00012063
		[Category("Behavior")]
		[Editor(typeof(FlagsEnumEditor), typeof(UITypeEditor))]
		[TypeConverter(typeof(FlagsEnumConverter))]
		[Description("Specifies which area of a TimeLine control needs to be drawn manually.")]
		[DefaultValue(OwnerDrawnArea.None)]
		public OwnerDrawnArea OwnerDrawnArea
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
					base.Invalidate();
				}
			}
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x06000248 RID: 584 RVA: 0x00013E7B File Offset: 0x0001207B
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public WorkingHoursSchema WorkingHourSchema
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x06000249 RID: 585 RVA: 0x00013E83 File Offset: 0x00012083
		// (set) Token: 0x0600024A RID: 586 RVA: 0x00013E8B File Offset: 0x0001208B
		[Category("Behavior")]
		[DefaultValue(5000)]
		[Description("Determines the length of time the tooltip remains visible if the pointer is stationary inside the tooltip region")]
		public int ToolTipDelay
		{
			get
			{
				return this.m;
			}
			set
			{
				this.m = value;
			}
		}

		// Token: 0x0600024B RID: 587 RVA: 0x00013E94 File Offset: 0x00012094
		private new void a(TimeLineItem A_1, string A_2)
		{
			UIPermission uipermission = new UIPermission(UIPermissionWindow.AllWindows);
			uipermission.Assert();
			Form form = null;
			try
			{
				form = base.FindForm();
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
			if (form == null || form.ContainsFocus)
			{
				if (JNSX.a())
				{
					if (this.a == null)
					{
						if (this.a == null)
						{
							this.a = new JNSAC(this.UseCompatibleTextRendering);
						}
						if (base.k() != null)
						{
							this.a.b(base.k().InfoColor);
							this.a.a(base.k().InfoTextColor);
						}
						this.a.b(this.m);
						this.a.a(this.TooltipFont);
						this.a.a(A_2, this);
						return;
					}
				}
				else if (this.a == null)
				{
					this.a = new ToolTip();
					this.a.AutomaticDelay = this.m;
					this.a.ShowAlways = true;
					this.a.SetToolTip(this, A_2);
				}
			}
		}

		// Token: 0x0600024C RID: 588 RVA: 0x00013FAC File Offset: 0x000121AC
		internal new DateTime a(DateTime A_1, TimeLineInterval A_2, int A_3)
		{
			switch (A_2)
			{
			case TimeLineInterval.Year:
				A_1 = new DateTime(A_1.Year, 1, 1, 0, 0, 0);
				if (A_3 != 1)
				{
					int num = A_1.Year % A_3;
					if (num != 0)
					{
						A_1 = A_1.AddYears(-num);
					}
				}
				break;
			case TimeLineInterval.Month:
				A_1 = new DateTime(A_1.Year, A_1.Month, 1, 0, 0, 0);
				if (A_3 != 1)
				{
					int num2 = (A_1.Year * 12 + A_1.Month) % A_3;
					if (num2 != 0)
					{
						A_1 = A_1.AddMonths(-num2);
					}
				}
				break;
			case TimeLineInterval.Week:
				A_1 = this.c(A_1);
				if (A_3 != 1)
				{
					int weekOfYear = DateTimeFormatInfo.CurrentInfo.Calendar.GetWeekOfYear(A_1, this.WeekRule, JNSAP.b(this.FirstDayOfWeek));
					int num3 = weekOfYear % A_3;
					if (num3 > 0)
					{
						A_1 = A_1.AddDays((double)(-(double)(num3 * 7)));
					}
				}
				break;
			case TimeLineInterval.Day:
				A_1 = A_1.Date;
				if (A_3 != 1)
				{
					int num4 = (int)(A_1.Ticks / 864000000000L) % A_3;
					if (num4 > 0)
					{
						A_1 = A_1.AddDays((double)(-(double)num4));
					}
				}
				break;
			case TimeLineInterval.Hour:
				A_1 = new DateTime(A_1.Year, A_1.Month, A_1.Day, A_1.Hour, 0, 0);
				if (A_3 != 1)
				{
					int num5 = (int)(A_1.Ticks / 36000000000L) % A_3;
					if (num5 > 0)
					{
						A_1 = A_1.AddHours((double)(-(double)num5));
					}
				}
				break;
			case TimeLineInterval.Minute:
				A_1 = new DateTime(A_1.Year, A_1.Month, A_1.Day, A_1.Hour, A_1.Minute, 0);
				if (A_3 != 1)
				{
					int num6 = (int)(A_1.Ticks / 600000000L) % A_3;
					if (num6 > 0)
					{
						A_1 = A_1.AddMinutes((double)(-(double)num6));
					}
				}
				break;
			case TimeLineInterval.Second:
				if (A_3 != 1)
				{
					int num7 = A_1.Second % A_3;
					if (num7 > 0)
					{
						A_1 = A_1.AddSeconds((double)(-(double)num7));
					}
				}
				break;
			}
			return A_1;
		}

		// Token: 0x0600024D RID: 589 RVA: 0x000141CC File Offset: 0x000123CC
		internal new bool b(int A_1, int A_2)
		{
			Size dragSize = SystemInformation.DragSize;
			Rectangle rectangle = new Rectangle(this.a.X - dragSize.Width, this.a.Y - dragSize.Height, dragSize.Width * 2, dragSize.Height * 2);
			return !rectangle.Contains(A_1, A_2);
		}

		// Token: 0x0600024E RID: 590 RVA: 0x0001422C File Offset: 0x0001242C
		private void X()
		{
			this.ae();
			this.c = this.f;
			this.d = new ArrayList();
			foreach (object obj in this.SelectedItems)
			{
				ITimeLineObject timeLineObject = (ITimeLineObject)obj;
				if (timeLineObject.ItemType == ItemType.TimeLineItem)
				{
					ItemDragEventArgs itemDragEventArgs = new ItemDragEventArgs(timeLineObject.Item, this.a);
					this.OnItemDrag(itemDragEventArgs);
					if (!itemDragEventArgs.Cancel)
					{
						TimeLineItem value = timeLineObject.Item.a();
						this.d.Add(value);
						if (timeLineObject.Item == this.f)
						{
							this.c = value;
						}
						timeLineObject.Item.b(false);
					}
					else if (itemDragEventArgs.Item == this.f)
					{
						this.c = null;
					}
				}
			}
			if (this.d.Count == 0)
			{
				return;
			}
			if (this.c == null)
			{
				this.c = (TimeLineItem)this.d[0];
			}
			this.c = (double)((this.a.X - (int)this.c.a.X) / this.a);
			bool allowDrop = this.AllowDrop;
			JNSAP.a(this, true);
			this.C = true;
			if (this.a == ItemDragType.Move)
			{
				base.DoDragDrop(this.c, DragDropEffects.All);
			}
			else
			{
				base.DoDragDrop(this.c, DragDropEffects.Move);
			}
			if (this.D)
			{
				this.b(base.PointToClient(Cursor.Position));
				this.D = false;
			}
			foreach (object obj2 in this.d)
			{
				TimeLineItem timeLineItem = (TimeLineItem)obj2;
				timeLineItem.b().b(true);
			}
			this.C = false;
			JNSAP.a(this, allowDrop);
			this.d = null;
			this.a = Point.Empty;
			base.Invalidate();
			base.Update();
		}

		// Token: 0x0600024F RID: 591 RVA: 0x00014460 File Offset: 0x00012660
		protected override void OnGiveFeedback(GiveFeedbackEventArgs e)
		{
			base.OnGiveFeedback(e);
			if (this.a != ItemDragType.Move)
			{
				e.UseDefaultCursors = false;
				return;
			}
			e.UseDefaultCursors = true;
		}

		// Token: 0x06000250 RID: 592 RVA: 0x00014480 File Offset: 0x00012680
		protected override void OnDragOver(DragEventArgs e)
		{
			base.OnDragOver(e);
			if (this.C && this.a == ItemDragType.Move)
			{
				e.Effect = DragDropEffects.Move;
			}
		}

		// Token: 0x06000251 RID: 593 RVA: 0x000144A0 File Offset: 0x000126A0
		protected override void OnDragLeave(EventArgs e)
		{
			base.OnDragLeave(e);
			if (this.C)
			{
				this.Y();
				base.Invalidate();
				base.Update();
			}
		}

		// Token: 0x06000252 RID: 594 RVA: 0x000144C4 File Offset: 0x000126C4
		protected override void OnQueryContinueDrag(QueryContinueDragEventArgs e)
		{
			if (e.EscapePressed)
			{
				e.Action = DragAction.Cancel;
			}
			else
			{
				Point point = base.PointToClient(Cursor.Position);
				this.c(point);
				DateTime dateTime = this.GetDateTimeAt(point);
				if (this.g)
				{
					dateTime = this.a(dateTime, this.BottomTier.Interval, this.BottomTier.Count);
				}
				if (dateTime == DateTime.MinValue)
				{
					this.Y();
				}
				else
				{
					switch (this.a)
					{
					case ItemDragType.Move:
						this.e(dateTime, point);
						this.G();
						break;
					case ItemDragType.StartTimeChange:
						if (dateTime > this.c.EndTime)
						{
							dateTime = this.c.EndTime;
						}
						this.d(dateTime, point);
						break;
					case ItemDragType.EndTimeChange:
						if (this.g)
						{
							dateTime = dateTime.AddSeconds((double)this.b(dateTime, false));
						}
						if (dateTime < this.c.StartTime)
						{
							dateTime = this.c.StartTime;
						}
						this.c(dateTime, point);
						break;
					case ItemDragType.EstimatedStartTimeChange:
						if (dateTime > this.c.EstimatedEndTime)
						{
							if (this.c.EstimatedEndTime == DateTime.MinValue)
							{
								this.c.EstimatedEndTime = this.c.StartTime;
							}
							else
							{
								dateTime = this.c.EstimatedEndTime;
							}
						}
						this.b(dateTime, point);
						break;
					case ItemDragType.EstimatedEndTimeChange:
						if (this.g)
						{
							dateTime = dateTime.AddSeconds((double)this.b(dateTime, false));
						}
						if (this.c.EstimatedStartTime == DateTime.MinValue)
						{
							this.c.EstimatedStartTime = this.c.StartTime;
						}
						if (dateTime < this.c.EstimatedStartTime)
						{
							dateTime = this.c.EstimatedStartTime;
						}
						this.a(dateTime, point);
						break;
					}
					base.Invalidate();
				}
			}
			if (e.Action == DragAction.Drop)
			{
				this.C = false;
				if (base.ClientRectangle.Contains(base.PointToClient(Cursor.Position)))
				{
					this.D = true;
				}
			}
			base.OnQueryContinueDrag(e);
		}

		// Token: 0x06000253 RID: 595 RVA: 0x000146EC File Offset: 0x000128EC
		private void Y()
		{
			foreach (object obj in this.d)
			{
				TimeLineItem timeLineItem = (TimeLineItem)obj;
				timeLineItem.a();
			}
			this.G();
		}

		// Token: 0x06000254 RID: 596 RVA: 0x0001474C File Offset: 0x0001294C
		private new void b(Point A_1)
		{
			this.c(this.c.c());
			switch (this.a)
			{
			case ItemDragType.Move:
			{
				TimeLineGroupRow timeLineGroupRow = this.GetGroupRowAt(new Point(A_1.X, (int)this.c.a.Y));
				if (!this.b(timeLineGroupRow))
				{
					timeLineGroupRow = null;
				}
				this.G();
				using (IEnumerator enumerator = this.d.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						TimeLineItem timeLineItem = (TimeLineItem)obj;
						DateTime dateTime;
						DateTime dateTime2;
						if (this.g)
						{
							dateTime = this.e(timeLineItem.a.X + 1);
							dateTime2 = this.e(timeLineItem.b.X + 1);
							dateTime = this.a(dateTime, this.BottomTier.Interval, this.BottomTier.Count);
							dateTime2 = this.a(dateTime2, this.BottomTier.Interval, this.BottomTier.Count);
						}
						else
						{
							dateTime = this.e(timeLineItem.a.X);
							dateTime2 = this.e(timeLineItem.b.X);
						}
						DateTime dateTime3 = dateTime + timeLineItem.Duration;
						DateTime dateTime4 = dateTime2 + timeLineItem.a();
						DroppingItemEventArgs droppingItemEventArgs = new DroppingItemEventArgs(timeLineItem.b(), dateTime, dateTime3, timeLineGroupRow);
						this.OnDroppingItem(droppingItemEventArgs);
						if (!droppingItemEventArgs.Cancel)
						{
							if (timeLineGroupRow != null)
							{
								this.a(timeLineGroupRow, timeLineItem.b());
							}
							if (timeLineItem.EstimatedStartTime != DateTime.MinValue)
							{
								if (dateTime4 > timeLineItem.b().EstimatedStartTime)
								{
									timeLineItem.b().EstimatedEndTime = dateTime4;
									timeLineItem.b().EstimatedStartTime = dateTime2;
								}
								else
								{
									timeLineItem.b().EstimatedStartTime = dateTime2;
									timeLineItem.b().EstimatedEndTime = dateTime4;
								}
							}
							timeLineItem.b().Move(dateTime, dateTime3);
							ItemEventArgs itemEventArgs = new ItemEventArgs(timeLineItem.b());
							this.OnItemDropped(itemEventArgs);
						}
					}
					return;
				}
				break;
			}
			case ItemDragType.StartTimeChange:
				this.c.b().StartTime = this.c.StartTime;
				return;
			case ItemDragType.EndTimeChange:
				break;
			case ItemDragType.EstimatedStartTimeChange:
				if (this.c.b().EstimatedEndTime == DateTime.MinValue)
				{
					this.c.b().EstimatedEndTime = this.c.EstimatedEndTime;
				}
				this.c.b().EstimatedStartTime = this.c.EstimatedStartTime;
				return;
			case ItemDragType.EstimatedEndTimeChange:
				if (this.c.b().EstimatedStartTime == DateTime.MinValue)
				{
					this.c.b().EstimatedStartTime = this.c.EstimatedStartTime;
				}
				this.c.b().EstimatedEndTime = this.c.EstimatedEndTime;
				return;
			default:
				return;
			}
			this.c.b().EndTime = this.c.EndTime;
		}

		// Token: 0x06000255 RID: 597 RVA: 0x00014A6C File Offset: 0x00012C6C
		private new void a(TimeLineGroupRow A_1, TimeLineItem A_2)
		{
			A_2.SetValue(A_1.Group.Field, A_1.Value);
			if (A_1.ParentRow != null)
			{
				this.a(A_1.ParentRow, A_2);
			}
		}

		// Token: 0x06000256 RID: 598 RVA: 0x00014A9C File Offset: 0x00012C9C
		private new void a(DateTime A_1, Point A_2)
		{
			TimeLineGroupRow groupRowAt = this.GetGroupRowAt(A_2);
			DraggingItemEventArgs draggingItemEventArgs = new DraggingItemEventArgs(this.c.b(), this.a, this.c.b().EstimatedStartTime, A_1, groupRowAt);
			this.OnDraggingItem(draggingItemEventArgs);
			if (draggingItemEventArgs.Cancel)
			{
				return;
			}
			double num = this.a(this.c.EstimatedStartTime, A_1);
			this.c.EstimatedEndTime = A_1;
			this.c.e = num;
			this.c.d = num * (double)this.a;
			float num2 = (float)base.ClientRectangle.Left + (float)((this.c.c - this.a) * (double)this.a);
			this.c.a((double)num2);
		}

		// Token: 0x06000257 RID: 599 RVA: 0x00014B64 File Offset: 0x00012D64
		private new void b(DateTime A_1, Point A_2)
		{
			TimeLineGroupRow groupRowAt = this.GetGroupRowAt(A_2);
			DraggingItemEventArgs draggingItemEventArgs = new DraggingItemEventArgs(this.c.b(), this.a, A_1, this.c.b().EstimatedEndTime, groupRowAt);
			this.OnDraggingItem(draggingItemEventArgs);
			if (draggingItemEventArgs.Cancel)
			{
				return;
			}
			this.c.EstimatedStartTime = A_1;
			double num = this.a(this.b, A_1);
			float num2 = (float)base.ClientRectangle.Left + (float)((num - this.a) * (double)this.a);
			this.c.c = num;
			double num3 = this.a(A_1, this.c.EstimatedEndTime);
			this.c.e = num3;
			this.c.d = num3 * (double)this.a;
			this.c.a((double)num2);
		}

		// Token: 0x06000258 RID: 600 RVA: 0x00014C40 File Offset: 0x00012E40
		private void c(DateTime A_1, Point A_2)
		{
			TimeLineGroupRow groupRowAt = this.GetGroupRowAt(A_2);
			DraggingItemEventArgs draggingItemEventArgs = new DraggingItemEventArgs(this.c.b(), this.a, this.c.b().StartTime, A_1, groupRowAt);
			this.OnDraggingItem(draggingItemEventArgs);
			if (draggingItemEventArgs.Cancel)
			{
				return;
			}
			double num = this.a(this.c.StartTime, A_1);
			this.c.EndTime = A_1;
			this.c.f = num;
			this.c.g = num * (double)this.a;
			float num2 = (float)base.ClientRectangle.Left + (float)((this.c.h - this.a) * (double)this.a);
			this.c.b((double)num2);
		}

		// Token: 0x06000259 RID: 601 RVA: 0x00014D08 File Offset: 0x00012F08
		private void d(DateTime A_1, Point A_2)
		{
			TimeLineGroupRow groupRowAt = this.GetGroupRowAt(A_2);
			DraggingItemEventArgs draggingItemEventArgs = new DraggingItemEventArgs(this.c.b(), this.a, A_1, this.c.b().EndTime, groupRowAt);
			this.OnDraggingItem(draggingItemEventArgs);
			if (draggingItemEventArgs.Cancel)
			{
				return;
			}
			this.c.StartTime = A_1;
			double num = this.a(this.b, A_1);
			float num2 = (float)base.ClientRectangle.Left + (float)((num - this.a) * (double)this.a);
			this.c.h = num;
			double num3 = this.a(A_1, this.c.EndTime);
			this.c.f = num3;
			this.c.g = num3 * (double)this.a;
			this.c.b((double)num2);
		}

		// Token: 0x0600025A RID: 602 RVA: 0x00014DE2 File Offset: 0x00012FE2
		private new bool b(TimeLineGroupRow A_1)
		{
			if (A_1 != null && (this.a & AllowItemDrag.GroupChange) != AllowItemDrag.None)
			{
				while (A_1 != null)
				{
					if (A_1.Group.Field.ReadOnly)
					{
						return false;
					}
					A_1 = A_1.ParentRow;
				}
				return true;
			}
			return false;
		}

		// Token: 0x0600025B RID: 603 RVA: 0x00014E18 File Offset: 0x00013018
		private void e(DateTime A_1, Point A_2)
		{
			try
			{
				TimeLineGroupRow groupRowAt = this.GetGroupRowAt(A_2);
				if (this.c != null && this.d != null)
				{
					DateTime start = this.a(A_1, -(float)this.c);
					DraggingItemEventArgs draggingItemEventArgs = new DraggingItemEventArgs(this.c.b(), this.a, start, start.Add(this.c.Duration), groupRowAt);
					this.OnDraggingItem(draggingItemEventArgs);
					if (!draggingItemEventArgs.Cancel)
					{
						double num = this.a(this.MinDate, A_1);
						num -= this.c.b;
						int num2 = -1;
						JNSAG jnsag = this.a(A_2);
						bool flag = this.b(groupRowAt);
						if (flag && jnsag != null && jnsag.a() == RowType.Record)
						{
							if (jnsag.a() != null)
							{
								if (jnsag.a().a() == RowType.Record || jnsag.a() != null)
								{
									num2 = jnsag.a().b();
								}
								else
								{
									num2 = jnsag.a().b() + 1;
								}
							}
							else
							{
								num2 = jnsag.b();
							}
						}
						foreach (object obj in this.d)
						{
							TimeLineItem timeLineItem = (TimeLineItem)obj;
							timeLineItem.h += num - this.c;
							timeLineItem.c += num - this.c;
							timeLineItem.b += num - this.c;
							timeLineItem.a += num - this.c;
							if (num2 >= 0)
							{
								timeLineItem.b(num2);
								timeLineItem.c(jnsag.b() - num2);
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.ToString());
			}
		}

		// Token: 0x0600025C RID: 604 RVA: 0x00015024 File Offset: 0x00013224
		private void c(Point A_1)
		{
			bool flag = false;
			Rectangle clientRectangle = base.ClientRectangle;
			clientRectangle.Width = base.Bounds.Width;
			clientRectangle.Height = base.Bounds.Height;
			if (clientRectangle.Contains(A_1))
			{
				if (A_1.X >= base.ClientRectangle.Right - 20)
				{
					this.F = true;
					flag = true;
					this.E = false;
				}
				else if (A_1.X <= this.aa() || (this.aa() == base.ClientRectangle.Left && A_1.X <= this.aa() + 20))
				{
					this.F = false;
					flag = true;
					this.E = false;
				}
				else if (A_1.Y + 20 >= base.ClientRectangle.Bottom && this.a == ItemDragType.Move)
				{
					this.F = true;
					flag = true;
					this.E = true;
				}
				else if (A_1.Y <= base.g() + base.ClientRectangle.Top + 1 && this.a == ItemDragType.Move)
				{
					this.F = false;
					flag = true;
					this.E = true;
				}
			}
			if (flag)
			{
				if (!this.G)
				{
					this.G = true;
					this.a = DateTime.Now.Ticks;
					return;
				}
				long num = DateTime.Now.Ticks - this.a;
				if (num / 10000L >= 50L)
				{
					this.Z();
					this.a = DateTime.Now.Ticks;
					return;
				}
			}
			else
			{
				this.G = false;
			}
		}

		// Token: 0x0600025D RID: 605 RVA: 0x000151C8 File Offset: 0x000133C8
		private void Z()
		{
			if (this.E)
			{
				if (this.F)
				{
					base.q().e(base.q().k() + 1);
					return;
				}
				base.q().e(base.q().k() - 1);
				return;
			}
			else
			{
				if (this.F)
				{
					base.p().e(base.p().k() + 1);
					this.OnHorizontalScroll(ScrollEventType.SmallIncrement);
					return;
				}
				base.p().e(base.p().k() - 1);
				this.OnHorizontalScroll(ScrollEventType.SmallDecrement);
				return;
			}
		}

		// Token: 0x0600025E RID: 606 RVA: 0x00015260 File Offset: 0x00013460
		internal int aa()
		{
			int num = base.ClientRectangle.Left;
			if (this.Groups.Count > 0)
			{
				num += (this.Groups.Count - 1) * this.n;
				if (this.q)
				{
					num += this.b;
				}
				else
				{
					num += this.n;
				}
			}
			return num;
		}

		// Token: 0x0600025F RID: 607 RVA: 0x000152C0 File Offset: 0x000134C0
		private bool d(int A_1)
		{
			if (this.f == null)
			{
				return false;
			}
			Rectangle rectangle = this.f.a;
			Rectangle rectangle2 = this.f.b;
			bool flag = false;
			bool flag2 = false;
			if (rectangle.Width < 10)
			{
				rectangle.Width = 10;
				flag = true;
			}
			if (rectangle2.Width < 10)
			{
				rectangle2.Width = 10;
				flag2 = true;
			}
			if (this.s && (this.a & AllowItemDrag.Resize) != AllowItemDrag.None && rectangle.Contains(this.a))
			{
				if (flag)
				{
					if (this.a.X < A_1)
					{
						this.a = ItemDragType.EndTimeChange;
					}
					else
					{
						this.a = ItemDragType.StartTimeChange;
					}
					return true;
				}
				if (this.a.X >= rectangle.Right - 5)
				{
					this.a = ItemDragType.EndTimeChange;
					return true;
				}
				if (this.a.X <= rectangle.X + 5)
				{
					this.a = ItemDragType.StartTimeChange;
					return true;
				}
				if ((this.a & AllowItemDrag.Move) != AllowItemDrag.None)
				{
					this.a = ItemDragType.Move;
					return true;
				}
			}
			else if (this.t && (this.a & AllowItemDrag.EstimatedDurationChange) != AllowItemDrag.None && rectangle2.Contains(this.a))
			{
				if (flag2)
				{
					if (this.a.X < A_1)
					{
						this.a = ItemDragType.EstimatedEndTimeChange;
					}
					else
					{
						this.a = ItemDragType.EstimatedStartTimeChange;
					}
					return true;
				}
				if (this.a.X >= rectangle2.Right - 5)
				{
					this.a = ItemDragType.EstimatedEndTimeChange;
					return true;
				}
				if (this.a.X <= rectangle2.X + 5)
				{
					this.a = ItemDragType.EstimatedStartTimeChange;
					return true;
				}
				if ((this.a & AllowItemDrag.Move) != AllowItemDrag.None)
				{
					this.a = ItemDragType.Move;
					return true;
				}
			}
			else if ((this.a & AllowItemDrag.Move) != AllowItemDrag.None)
			{
				this.a = ItemDragType.Move;
				return true;
			}
			return false;
		}

		// Token: 0x06000260 RID: 608 RVA: 0x0001546C File Offset: 0x0001366C
		protected override void OnMouseMove(MouseEventArgs e)
		{
			base.OnMouseMove(e);
			if (e.Button == MouseButtons.Left && !this.a.IsEmpty && this.b(e.X, e.Y) && this.d(e.X))
			{
				this.X();
				return;
			}
			if (this.H)
			{
				DateTime dateTime = this.e(e.X);
				if (dateTime == DateTime.MinValue)
				{
					if (e.X >= base.ClientRectangle.Right)
					{
						dateTime = this.e(base.ClientRectangle.Right).AddSeconds((double)this.e(false));
						this.FirstDate = this.a.AddSeconds((double)this.e(false));
					}
					else if (e.X <= base.ClientRectangle.Left)
					{
						dateTime = this.a.AddSeconds((double)(-(double)this.e(true)));
						this.FirstDate = dateTime;
					}
				}
				dateTime = this.a(dateTime, this.BottomTier.Interval, this.BottomTier.Count);
				if (dateTime < this.e)
				{
					if (dateTime != this.a.Start)
					{
						this.SelectedRange = new DateRange(dateTime, this.e.AddSeconds((double)this.e(false)));
					}
				}
				else if (dateTime != this.a.Start || dateTime != this.a.End)
				{
					this.SelectedRange = new DateRange(this.e, dateTime.AddSeconds((double)this.e(false)));
				}
				base.Invalidate(this.BottomTier.a());
				return;
			}
			TimeLineItem itemAt = this.GetItemAt(e.X, e.Y);
			this.h(itemAt);
			if (itemAt == null)
			{
				JNSAG jnsag = this.a(e.X, e.Y);
				if (jnsag != null)
				{
					if (jnsag.a() == RowType.Group)
					{
						if (jnsag.c().Contains(e.X, e.Y))
						{
							this.a(jnsag);
							return;
						}
					}
					else if (jnsag.a() != null && jnsag.a().a.Contains(e.X, e.Y))
					{
						this.a(jnsag);
						return;
					}
				}
				this.a(null);
			}
		}

		// Token: 0x06000261 RID: 609 RVA: 0x000156C4 File Offset: 0x000138C4
		protected override void OnGotFocus(EventArgs e)
		{
			base.OnGotFocus(e);
			base.Invalidate();
		}

		// Token: 0x06000262 RID: 610 RVA: 0x000156D4 File Offset: 0x000138D4
		protected override void OnLostFocus(EventArgs e)
		{
			base.OnLostFocus(e);
			if (this.d)
			{
				if (this.a.a != null && this.a.a.b)
				{
					this.a.a.UnDrop(false);
				}
				this.a.UnDrop(false);
			}
			base.Invalidate();
		}

		// Token: 0x06000263 RID: 611 RVA: 0x00015732 File Offset: 0x00013932
		protected override void OnMouseLeave(EventArgs e)
		{
			base.OnMouseLeave(e);
			this.h(null);
			this.a(null);
		}

		// Token: 0x06000264 RID: 612 RVA: 0x00015749 File Offset: 0x00013949
		private TimeLineItem ab()
		{
			return this.d;
		}

		// Token: 0x06000265 RID: 613 RVA: 0x00015754 File Offset: 0x00013954
		private void i(TimeLineItem A_1)
		{
			if (this.d != A_1)
			{
				this.p = 0;
				if (this.d != null)
				{
					this.d.a(true);
				}
				this.d = A_1;
				if (this.d != null)
				{
					this.d.a(false);
					this.b.Interval = 300;
					this.b.Start();
				}
			}
		}

		// Token: 0x06000266 RID: 614 RVA: 0x000157BC File Offset: 0x000139BC
		private void ac()
		{
			if (this.j)
			{
				if (this.a == null)
				{
					this.a = new Timer();
					this.a.Tick += this.d;
					this.a.Interval = 600000000;
					this.a.Enabled = true;
					return;
				}
			}
			else if (this.a != null)
			{
				try
				{
					this.a.Enabled = false;
					this.a.Tick -= this.d;
					this.a.Dispose();
					this.a = null;
				}
				catch
				{
				}
			}
		}

		// Token: 0x06000267 RID: 615 RVA: 0x00015870 File Offset: 0x00013A70
		private void d(object A_1, EventArgs A_2)
		{
			base.Invalidate();
		}

		// Token: 0x06000268 RID: 616 RVA: 0x00015878 File Offset: 0x00013A78
		internal void ad()
		{
			this.e = null;
			this.a.Dispose();
			this.a = null;
		}

		// Token: 0x06000269 RID: 617 RVA: 0x00015894 File Offset: 0x00013A94
		internal bool ae()
		{
			if (this.a != null)
			{
				string text = this.a.a.Text;
				ValidatingItemTextEventArgs validatingItemTextEventArgs = new ValidatingItemTextEventArgs(this.e, text);
				this.OnValidatingItemText(validatingItemTextEventArgs);
				if (!validatingItemTextEventArgs.Cancel)
				{
					this.j(null);
				}
				else
				{
					JNSAP.a(this.a.a);
				}
				return !validatingItemTextEventArgs.Cancel;
			}
			this.j(null);
			this.aq();
			return true;
		}

		// Token: 0x0600026A RID: 618 RVA: 0x00015907 File Offset: 0x00013B07
		internal TimeLineItem af()
		{
			return this.e;
		}

		// Token: 0x0600026B RID: 619 RVA: 0x00015910 File Offset: 0x00013B10
		internal void j(TimeLineItem A_1)
		{
			if (this.e != A_1)
			{
				this.aq();
				if (this.a != null && this.e != null)
				{
					this.e.Text = this.a.a.Text;
					this.n(this.e);
					this.a.Dispose();
					this.a = null;
				}
				this.e = A_1;
				if (this.e != null && this.f)
				{
					this.b.Start();
				}
			}
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x0600026C RID: 620 RVA: 0x00015997 File Offset: 0x00013B97
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public int TimeScalesHeight
		{
			get
			{
				return base.g();
			}
		}

		// Token: 0x0600026D RID: 621 RVA: 0x000159A0 File Offset: 0x00013BA0
		private new FocusZone a(FocusZone A_1)
		{
			switch (A_1)
			{
			case FocusZone.TopTierScale:
				if (this.TimescaleTiers != TimescaleTiers.OneTier)
				{
					return FocusZone.MiddleTierScale;
				}
				return this.a(FocusZone.MiddleTierScale);
			case FocusZone.BottomTierScale:
				return FocusZone.Items;
			case FocusZone.MiddleTierScale:
				return FocusZone.BottomTierScale;
			case FocusZone.Items:
				if (this.TimescaleTiers == TimescaleTiers.ThreeTiers)
				{
					return FocusZone.TopTierScale;
				}
				return this.a(FocusZone.TopTierScale);
			default:
				return FocusZone.BottomTierScale;
			}
		}

		// Token: 0x0600026E RID: 622 RVA: 0x000159F4 File Offset: 0x00013BF4
		private void ag()
		{
			FocusZone focusZone = this.a(this.a);
			this.b(focusZone);
			if (focusZone == FocusZone.MiddleTierScale)
			{
				this.H = false;
				this.a.Clear();
				this.b(this.a(this.a, this.MiddleTier.Interval, this.MiddleTier.Count));
			}
			else if (focusZone == FocusZone.TopTierScale)
			{
				this.H = false;
				this.a.Clear();
				this.b(this.a(this.a, this.TopTier.Interval, this.TopTier.Count));
			}
			else if (focusZone == FocusZone.Items)
			{
				this.SelectedRange = new DateRange(DateTime.MinValue, DateTime.MinValue);
				this.e = DateTime.MinValue;
				this.H = false;
				if (this.Groups.Count > 0 && this.d != null)
				{
					JNSAG jnsag = this.d;
					if (jnsag.a() != RowType.Group)
					{
						this.c = jnsag;
						jnsag = this.f();
						if (jnsag == null)
						{
							this.b(null, this.a, this.d.b(), -1);
							return;
						}
						if (jnsag.b() < base.q().k())
						{
							base.q().e(jnsag.b());
						}
					}
					this.f = null;
					this.c = jnsag;
					this.b(jnsag);
				}
				else if (this.d != null)
				{
					this.b(null, this.a, this.d.b(), -1);
				}
			}
			else if (focusZone == FocusZone.BottomTierScale)
			{
				this.H = false;
				this.b(this.a(this.a, this.BottomTier.Interval, this.BottomTier.Count));
			}
			base.Invalidate();
		}

		// Token: 0x0600026F RID: 623 RVA: 0x00015BB0 File Offset: 0x00013DB0
		private bool c(int A_1, int A_2)
		{
			Rectangle rectangle = new Rectangle(base.ClientRectangle.Left, base.ClientRectangle.Top, base.ClientRectangle.Width, 0);
			if (this.TimescaleTiers == TimescaleTiers.OneTier)
			{
				rectangle.Height = this.c.a();
			}
			else
			{
				rectangle.Height = this.b.a().Bottom;
			}
			return rectangle.Contains(A_1, A_2);
		}

		// Token: 0x06000270 RID: 624 RVA: 0x00015C34 File Offset: 0x00013E34
		protected override void OnMouseDown(MouseEventArgs e)
		{
			base.OnMouseDown(e);
			this.h(null);
			if (!this.ae())
			{
				return;
			}
			this.aq();
			JNSAP.a(this);
			if (e.Button == MouseButtons.Left)
			{
				if (this.BottomTier.a().Contains(e.X, e.Y))
				{
					this.b(FocusZone.BottomTierScale);
					this.a.Clear();
					this.H = true;
					DateTime a_ = this.a(this.e(e.X), this.BottomTier.Interval, this.BottomTier.Count);
					this.b(a_);
					return;
				}
				if (this.h && this.c(e.X, e.Y))
				{
					this.d(true);
					return;
				}
				if (this.e != DateTime.MinValue)
				{
					this.H = false;
					this.e = DateTime.MinValue;
					base.Invalidate();
				}
				TimeLineItem itemAt = this.GetItemAt(e.X, e.Y);
				this.SelectedRange = new DateRange(DateTime.MinValue, DateTime.MinValue);
				this.e = DateTime.MinValue;
				this.H = false;
				JNSAG jnsag = this.a(e.X, e.Y);
				if (itemAt != null)
				{
					this.b(FocusZone.Items);
					this.c = jnsag;
					this.f = itemAt;
					this.k(itemAt);
					if (itemAt.Selected)
					{
						this.a = new Point(e.X, e.Y);
					}
					return;
				}
				if (jnsag != null)
				{
					this.b(FocusZone.Items);
					this.f = null;
					this.c = jnsag;
					if (jnsag.a() == RowType.Group)
					{
						this.b(jnsag);
						if (jnsag.c().Contains(e.X, e.Y))
						{
							jnsag.a().Expanded = !jnsag.c();
							this.r();
							base.Invalidate();
						}
						return;
					}
					if (jnsag.a() != null)
					{
						if (jnsag.a().a.Contains(e.X, e.Y))
						{
							jnsag.a().a().Expanded = !jnsag.a().a().Expanded;
							this.U();
						}
						return;
					}
				}
				this.a.Clear();
			}
		}

		// Token: 0x06000271 RID: 625 RVA: 0x00015E7D File Offset: 0x0001407D
		protected override void OnMouseUp(MouseEventArgs e)
		{
			base.OnMouseUp(e);
			this.a = Point.Empty;
			this.H = false;
		}

		// Token: 0x06000272 RID: 626 RVA: 0x00015E98 File Offset: 0x00014098
		private void d(bool A_1)
		{
			this.a.a(this.b(ThemedArea.DropDownCalendar));
			this.a.a(this.a(ThemedArea.DropDownCalendar));
			this.a.Office2007ColorScheme = base.Office2007ColorScheme;
			this.a.Office2007CustomColor = base.Office2007CustomColor;
			this.DropDownCalendar.l();
			this.a.b(this.FirstDayOfWeek);
			Rectangle clientRectangle = base.ClientRectangle;
			clientRectangle.Width = 200;
			clientRectangle.Location = Cursor.Position;
			try
			{
				this.a.CurrentDate = this.a;
			}
			catch
			{
			}
			this.d = true;
			this.a.Drop(clientRectangle, this);
			JNSAP.b(this.a, A_1);
			this.OnCalendarDropDown(EventArgs.Empty);
		}

		// Token: 0x06000273 RID: 627 RVA: 0x00015F7C File Offset: 0x0001417C
		public DateTime GetDateTimeAt()
		{
			Point pt = Cursor.Position;
			pt = base.PointToClient(pt);
			return this.GetDateTimeAt(pt);
		}

		// Token: 0x06000274 RID: 628 RVA: 0x00015FA0 File Offset: 0x000141A0
		public DateTime GetDateTimeAt(Point pt)
		{
			if (!base.ClientRectangle.Contains(pt))
			{
				return DateTime.MinValue;
			}
			return this.GetDateTimeAt(pt.X, pt.Y);
		}

		// Token: 0x06000275 RID: 629 RVA: 0x00015FD8 File Offset: 0x000141D8
		public DateTime GetDateTimeAt(int x, int y)
		{
			if (!base.ClientRectangle.Contains(x, y))
			{
				return DateTime.MinValue;
			}
			return this.e(x);
		}

		// Token: 0x06000276 RID: 630 RVA: 0x00016004 File Offset: 0x00014204
		public DateTime GetDateTimeAt(int x, int y, bool roundDate)
		{
			if (!base.ClientRectangle.Contains(x, y))
			{
				return DateTime.MinValue;
			}
			DateTime dateTime = this.e(x);
			if (roundDate)
			{
				dateTime = this.a(dateTime, this.BottomTier.Interval, this.BottomTier.Count);
			}
			return dateTime;
		}

		// Token: 0x06000277 RID: 631 RVA: 0x00016054 File Offset: 0x00014254
		private DateTime e(int A_1)
		{
			float num = (float)A_1;
			num -= (float)base.ClientRectangle.Left;
			if (this.BottomTier.Interval == TimeLineInterval.Year)
			{
				num += 1f;
			}
			DateTime result = this.a;
			num /= (float)this.a;
			if (this.BottomTier.Interval == TimeLineInterval.Year)
			{
				result = result.AddYears((int)num * this.BottomTier.Count);
				result = result.AddDays((double)((num - (float)((int)num)) * (float)DateTimeFormatInfo.CurrentInfo.Calendar.GetDaysInYear(result.Year)));
			}
			else if (this.BottomTier.Interval == TimeLineInterval.Month)
			{
				result = result.AddMonths((int)num * this.BottomTier.Count);
				float num2 = (num - (float)((int)num)) * (float)this.BottomTier.Count;
				result = result.AddDays((double)(num2 * (float)DateTime.DaysInMonth(result.Year, result.Month)));
			}
			else
			{
				result = result.AddSeconds((double)((float)this.j * num));
			}
			return result;
		}

		// Token: 0x06000278 RID: 632 RVA: 0x00016154 File Offset: 0x00014354
		private new DateTime a(DateTime A_1, float A_2)
		{
			if (this.BottomTier.Interval == TimeLineInterval.Year)
			{
				A_1 = A_1.AddYears((int)A_2 * this.BottomTier.Count);
				A_1 = A_1.AddDays((double)((A_2 - (float)((int)A_2)) * (float)DateTimeFormatInfo.CurrentInfo.Calendar.GetDaysInYear(A_1.Year)));
			}
			else if (this.BottomTier.Interval == TimeLineInterval.Month)
			{
				A_1 = A_1.AddMonths((int)A_2 * this.BottomTier.Count);
				float num = (A_2 - (float)((int)A_2)) * (float)this.BottomTier.Count;
				A_1 = A_1.AddDays((double)(num * (float)DateTime.DaysInMonth(A_1.Year, A_1.Month)));
			}
			else
			{
				A_1 = A_1.AddSeconds((double)((float)this.j * A_2));
			}
			return A_1;
		}

		// Token: 0x06000279 RID: 633 RVA: 0x0001621C File Offset: 0x0001441C
		public TimeLineItem GetItem(object dataRow)
		{
			if (this.r)
			{
				throw new InvalidOperationException();
			}
			if (dataRow == null)
			{
				return null;
			}
			JanusDataRow janusDataRow = this.a.FindDataRow(dataRow) as JanusDataRow;
			if (janusDataRow != null)
			{
				return JNSL.a(janusDataRow);
			}
			return null;
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x0600027A RID: 634 RVA: 0x00016259 File Offset: 0x00014459
		// (set) Token: 0x0600027B RID: 635 RVA: 0x00016264 File Offset: 0x00014464
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public DateRange SelectedRange
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a.Start != value.Start || this.a.End != value.End)
				{
					this.a = value;
					this.OnSelectedRangeChanged(EventArgs.Empty);
					this.b(FocusZone.BottomTierScale);
					base.Invalidate(this.BottomTier.a());
				}
			}
		}

		// Token: 0x0600027C RID: 636 RVA: 0x000162D0 File Offset: 0x000144D0
		private int e(bool A_1)
		{
			if (!(this.a.Start == DateTime.MinValue))
			{
				return this.a(this.a.Start, A_1);
			}
			if (this.f != null)
			{
				return this.a(this.f.StartTime, A_1);
			}
			return this.a(DateTime.Today, A_1);
		}

		// Token: 0x0600027D RID: 637 RVA: 0x00016330 File Offset: 0x00014530
		private new int a(DateTime A_1, bool A_2)
		{
			if (this.a != FocusZone.TopTierScale && this.a != FocusZone.MiddleTierScale)
			{
				return this.b(A_1, A_2);
			}
			TimeLineInterval interval = this.TopTier.Interval;
			if (this.a == FocusZone.MiddleTierScale)
			{
				interval = this.MiddleTier.Interval;
			}
			switch (interval)
			{
			case TimeLineInterval.Year:
				if (A_2)
				{
					return DateTimeFormatInfo.CurrentInfo.Calendar.GetDaysInYear(A_1.Year - 1) * 24 * 60 * 60;
				}
				return DateTimeFormatInfo.CurrentInfo.Calendar.GetDaysInYear(A_1.Year) * 24 * 60 * 60;
			case TimeLineInterval.Month:
				if (!A_2)
				{
					return DateTimeFormatInfo.CurrentInfo.Calendar.GetDaysInMonth(A_1.Year, A_1.Month) * 24 * 60 * 60;
				}
				if (A_1.Month == 1)
				{
					return DateTimeFormatInfo.CurrentInfo.Calendar.GetDaysInMonth(A_1.Year - 1, A_1.Month) * 24 * 60 * 60;
				}
				return DateTimeFormatInfo.CurrentInfo.Calendar.GetDaysInMonth(A_1.Year, A_1.Month - 1) * 24 * 60 * 60;
			case TimeLineInterval.Week:
				return 604800;
			case TimeLineInterval.Day:
				return 86400;
			case TimeLineInterval.Hour:
				return 1440;
			case TimeLineInterval.Minute:
				return 60;
			default:
				return 1;
			}
		}

		// Token: 0x0600027E RID: 638 RVA: 0x00016484 File Offset: 0x00014684
		private new int b(DateTime A_1, bool A_2)
		{
			if (this.BottomTier.Interval == TimeLineInterval.Year)
			{
				if (A_2)
				{
					return DateTimeFormatInfo.CurrentInfo.Calendar.GetDaysInYear(A_1.Year - 1) * 24 * 60 * 60 * this.BottomTier.Count;
				}
				return DateTimeFormatInfo.CurrentInfo.Calendar.GetDaysInYear(A_1.Year) * 24 * 60 * 60 * this.BottomTier.Count;
			}
			else
			{
				if (this.BottomTier.Interval != TimeLineInterval.Month)
				{
					return this.j;
				}
				if (!A_2)
				{
					return DateTimeFormatInfo.CurrentInfo.Calendar.GetDaysInMonth(A_1.Year, A_1.Month) * 24 * 60 * 60 * this.BottomTier.Count;
				}
				if (A_1.Month == 1)
				{
					return DateTimeFormatInfo.CurrentInfo.Calendar.GetDaysInMonth(A_1.Year - 1, 12) * 24 * 60 * 60 * this.BottomTier.Count;
				}
				return DateTimeFormatInfo.CurrentInfo.Calendar.GetDaysInMonth(A_1.Year, A_1.Month - 1) * 24 * 60 * 60 * this.BottomTier.Count;
			}
		}

		// Token: 0x0600027F RID: 639 RVA: 0x000165B8 File Offset: 0x000147B8
		private int ah()
		{
			if (this.a.Start != DateTime.MinValue)
			{
				return (int)this.a.End.Subtract(this.a.Start).TotalSeconds;
			}
			return 0;
		}

		// Token: 0x06000280 RID: 640 RVA: 0x00016608 File Offset: 0x00014808
		internal new void b(DateTime A_1)
		{
			if (Control.ModifierKeys == Keys.Shift && this.e != DateTime.MinValue)
			{
				if (A_1 > this.e)
				{
					this.SelectedRange = new DateRange(this.e, A_1.AddSeconds((double)this.e(false)));
				}
				else
				{
					this.SelectedRange = new DateRange(A_1, this.e.AddSeconds((double)this.e(false)));
				}
			}
			else
			{
				this.SelectedRange = new DateRange(A_1, A_1.AddSeconds((double)this.e(false)));
				this.e = A_1;
			}
			Rectangle clientRectangle = base.ClientRectangle;
			clientRectangle.Height = this.BottomTier.a().Bottom;
			base.Invalidate(clientRectangle);
		}

		// Token: 0x06000281 RID: 641 RVA: 0x000166D0 File Offset: 0x000148D0
		internal new void b(JNSAG A_1)
		{
			if (A_1.a() == RowType.Group)
			{
				TimeLineGroupRow timeLineGroupRow = this.c(A_1.a());
				if (this.v && (Control.ModifierKeys == Keys.Control || Control.ModifierKeys == Keys.Shift))
				{
					if (this.SelectedItems.Contains(timeLineGroupRow))
					{
						this.b(timeLineGroupRow);
					}
					else
					{
						this.a(timeLineGroupRow);
					}
				}
				else
				{
					if (A_1.a() && this.a.Count == 1)
					{
						return;
					}
					if (this.a != null)
					{
						this.a.Clear();
					}
					this.a(timeLineGroupRow);
				}
				base.Invalidate();
			}
		}

		// Token: 0x06000282 RID: 642 RVA: 0x00016770 File Offset: 0x00014970
		internal void k(TimeLineItem A_1)
		{
			if (this.v && (Control.ModifierKeys == Keys.Control || Control.ModifierKeys == Keys.Shift))
			{
				A_1.Selected = !A_1.Selected;
			}
			else if (A_1.d && this.a.Count == 1)
			{
				if (this.AllowEdit)
				{
					this.j(A_1);
				}
			}
			else
			{
				if (this.a != null)
				{
					this.a.Clear();
				}
				this.a(A_1);
			}
			base.Invalidate();
		}

		// Token: 0x06000283 RID: 643 RVA: 0x000167F5 File Offset: 0x000149F5
		internal JNSL ai()
		{
			return this.a;
		}

		// Token: 0x06000284 RID: 644 RVA: 0x00016800 File Offset: 0x00014A00
		protected override void OnDoubleClick(EventArgs e)
		{
			if (this.af() != null)
			{
				this.j(null);
			}
			Point point = base.PointToClient(Cursor.Position);
			JNSAG jnsag = this.a(point.X, point.Y);
			if (jnsag != null && (jnsag.a() == RowType.Group || jnsag.a() != null))
			{
				Rectangle rectangle = jnsag.c();
				if (rectangle.IsEmpty && jnsag.a() != null)
				{
					rectangle = jnsag.a().a;
				}
				if (!rectangle.Contains(point.X, point.Y))
				{
					if (jnsag.a() != null)
					{
						if (this.AllowExpandRowHeader)
						{
							int num = base.ClientRectangle.Left + this.n * jnsag.c();
							if (point.X > num && point.X < num + this.RowHeaderWidth)
							{
								jnsag.a().a().Expanded = !jnsag.a().a().Expanded;
								this.U();
							}
						}
					}
					else
					{
						jnsag.a().Expanded = !jnsag.c();
						this.r();
						base.Invalidate();
					}
				}
			}
			base.OnDoubleClick(e);
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x06000285 RID: 645 RVA: 0x00016933 File Offset: 0x00014B33
		// (set) Token: 0x06000286 RID: 646 RVA: 0x0001693C File Offset: 0x00014B3C
		[Description("Determines whether groups are collapsed or expanded.")]
		[Category("Groups and Filter")]
		[DefaultValue(GroupMode.Expanded)]
		public GroupMode GroupMode
		{
			get
			{
				return this.b;
			}
			set
			{
				if (!Enum.IsDefined(typeof(GroupMode), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value == GroupMode.Default)
				{
					value = GroupMode.Expanded;
				}
				if (this.b != value)
				{
					this.b = value;
					if (value == GroupMode.Expanded)
					{
						this.ai().GroupMode = Janus.Data.GroupMode.Expanded;
					}
					else
					{
						this.ai().GroupMode = Janus.Data.GroupMode.Collapsed;
					}
					this.T();
				}
			}
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x06000287 RID: 647 RVA: 0x000169A0 File Offset: 0x00014BA0
		// (set) Token: 0x06000288 RID: 648 RVA: 0x000169A8 File Offset: 0x00014BA8
		[Description("The background color for the TimeLine control.")]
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

		// Token: 0x06000289 RID: 649 RVA: 0x000169B1 File Offset: 0x00014BB1
		internal Color aj()
		{
			if (this.ForeColor == SystemColors.ControlText && base.k() != null)
			{
				return base.k().ControlTextColor;
			}
			return base.ForeColor;
		}

		// Token: 0x0600028A RID: 650 RVA: 0x000169DF File Offset: 0x00014BDF
		internal Color ak()
		{
			if (!this.ShouldSerializeBackColor() && base.k() != null)
			{
				return base.k().WindowColor;
			}
			return this.BackColor;
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x0600028B RID: 651 RVA: 0x00016A04 File Offset: 0x00014C04
		// (set) Token: 0x0600028C RID: 652 RVA: 0x00016B66 File Offset: 0x00014D66
		public override Cursor Cursor
		{
			get
			{
				if (this.C && this.a != ItemDragType.Move)
				{
					return Cursors.SizeWE;
				}
				if (this.a != AllowItemDrag.None)
				{
					Point pt = base.PointToClient(Cursor.Position);
					if (base.ClientRectangle.Contains(pt))
					{
						TimeLineItem itemAt = this.GetItemAt(pt.X, pt.Y);
						if (itemAt != null)
						{
							Rectangle rectangle = itemAt.a;
							if (rectangle.Width < 10)
							{
								rectangle.Width = 10;
							}
							if (rectangle.Contains(pt.X, pt.Y) & (this.a & AllowItemDrag.Resize) != AllowItemDrag.None)
							{
								if (pt.X >= rectangle.Right - 5)
								{
									return Cursors.SizeWE;
								}
								if (pt.X <= rectangle.X + 5)
								{
									return Cursors.SizeWE;
								}
							}
							Rectangle rectangle2 = itemAt.b;
							if (rectangle2.Width < 10)
							{
								rectangle2.Width = 10;
							}
							if (rectangle2.Contains(pt.X, pt.Y) & (this.a & AllowItemDrag.EstimatedDurationChange) != AllowItemDrag.None)
							{
								if (pt.X >= rectangle2.Right - 5)
								{
									return Cursors.PanEast;
								}
								if (pt.X <= rectangle2.X + 5)
								{
									return Cursors.PanWest;
								}
							}
							if ((this.a & AllowItemDrag.Move) != AllowItemDrag.None)
							{
								return Cursors.SizeAll;
							}
						}
					}
				}
				return base.Cursor;
			}
			set
			{
				base.Cursor = value;
			}
		}

		// Token: 0x0600028D RID: 653 RVA: 0x00016B70 File Offset: 0x00014D70
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeBackColor()
		{
			return !this.BackColor.Equals(SystemColors.Window);
		}

		// Token: 0x0600028E RID: 654 RVA: 0x00016B9E File Offset: 0x00014D9E
		public new void ResetBackColor()
		{
			this.BackColor = SystemColors.Window;
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x0600028F RID: 655 RVA: 0x00016BAB File Offset: 0x00014DAB
		// (set) Token: 0x06000290 RID: 656 RVA: 0x00016BB4 File Offset: 0x00014DB4
		[Category("Appearance")]
		[Description("Specifies how the background image of the TimeLine is drawn")]
		[DefaultValue(BackgroundImageDrawMode.Stretch)]
		public BackgroundImageDrawMode BackgroundImageDrawMode
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(BackgroundImageDrawMode), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value == BackgroundImageDrawMode.Empty)
				{
					throw new InvalidOperationException(global::a.a("ᒫᓊᓌᓔᓐᓛᓘᓞᓗᓍᒲᓖᓊᓐᓎᒭᓛᓊᓠᒶᓘᓍᓎᒉᓙᓛᓘᓙᓎᓛᓝᓢᒉᓌᓊᓗᒉᓗᓘᓝᒉᓋᓎᒉᓎᓖᓙᓝᓢ"));
				}
				if (value != this.a)
				{
					this.a = value;
					base.Invalidate();
				}
			}
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x06000291 RID: 657 RVA: 0x00016C08 File Offset: 0x00014E08
		// (set) Token: 0x06000292 RID: 658 RVA: 0x00016C10 File Offset: 0x00014E10
		[Localizable(true)]
		[Category("Working Time")]
		[Description("Indicates the start time of the day for the working hours.")]
		public TimeSpan WorkStartTime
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
					base.Invalidate();
				}
			}
		}

		// Token: 0x06000293 RID: 659 RVA: 0x00016C2D File Offset: 0x00014E2D
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeWorkStartTime()
		{
			return !this.a.Equals(new TimeSpan(8, 0, 0));
		}

		// Token: 0x06000294 RID: 660 RVA: 0x00016C45 File Offset: 0x00014E45
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetWorkStartTime()
		{
			this.WorkStartTime = new TimeSpan(8, 0, 0);
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x06000295 RID: 661 RVA: 0x00016C55 File Offset: 0x00014E55
		// (set) Token: 0x06000296 RID: 662 RVA: 0x00016C5D File Offset: 0x00014E5D
		[Category("Working Time")]
		[Description("Indicates the end time of the day for the working hours.")]
		[Localizable(true)]
		public TimeSpan WorkEndTime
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
					base.Invalidate();
				}
			}
		}

		// Token: 0x06000297 RID: 663 RVA: 0x00016C7A File Offset: 0x00014E7A
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeWorkEndTime()
		{
			return !this.b.Equals(new TimeSpan(17, 0, 0));
		}

		// Token: 0x06000298 RID: 664 RVA: 0x00016C93 File Offset: 0x00014E93
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetWorkEndTime()
		{
			this.WorkEndTime = new TimeSpan(17, 0, 0);
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x06000299 RID: 665 RVA: 0x00016CA4 File Offset: 0x00014EA4
		// (set) Token: 0x0600029A RID: 666 RVA: 0x00016CAC File Offset: 0x00014EAC
		[DefaultValue(DayOfWeek.Monday | DayOfWeek.Tuesday | DayOfWeek.Wednesday | DayOfWeek.Thursday | DayOfWeek.Friday)]
		[Editor(typeof(FlagsEnumEditor), typeof(UITypeEditor))]
		[Category("Working Time")]
		[Localizable(true)]
		[TypeConverter(typeof(FlagsEnumConverter))]
		[Description("Indicates the working days of the week")]
		public DayOfWeek WorkWeek
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					if (value == (DayOfWeek)0)
					{
						throw new ArgumentException();
					}
					this.a = value;
					base.Invalidate();
				}
			}
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x0600029B RID: 667 RVA: 0x00016CCD File Offset: 0x00014ECD
		[Description("The TimeLineFormatStyle object used to draw the selected items in the TimeLine.")]
		[Category("Appearance")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[TypeConverter(typeof(ExpandableObjectConverter))]
		public TimeLineFormatStyle SelectedFormatStyle
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x0600029C RID: 668 RVA: 0x00016CD5 File Offset: 0x00014ED5
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeSelectedFormatStyle()
		{
			return this.a.ShouldSerialize();
		}

		// Token: 0x0600029D RID: 669 RVA: 0x00016CE2 File Offset: 0x00014EE2
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetSelectedFormatStyle()
		{
			if (this.a.ShouldSerialize())
			{
				this.a.Reset();
				base.Invalidate();
			}
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x0600029E RID: 670 RVA: 0x00016D02 File Offset: 0x00014F02
		// (set) Token: 0x0600029F RID: 671 RVA: 0x00016D0A File Offset: 0x00014F0A
		[Category("Appearance")]
		[Description("Indicates the way the selected item in the control is highlighted when the control loses focus")]
		[DefaultValue(HideSelection.HighlightInactive)]
		public HideSelection HideSelection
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
					base.Invalidate();
				}
			}
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x060002A0 RID: 672 RVA: 0x00016D22 File Offset: 0x00014F22
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Category("Appearance")]
		[Description("The TimeLineFormatStyle object used to draw the selected items in the TimeLine when the control does not have the focus.")]
		[TypeConverter(typeof(ExpandableObjectConverter))]
		public TimeLineFormatStyle SelectedInactiveFormatStyle
		{
			get
			{
				return this.b;
			}
		}

		// Token: 0x060002A1 RID: 673 RVA: 0x00016D2A File Offset: 0x00014F2A
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeSelectedInactiveFormatStyle()
		{
			return this.b.ShouldSerialize();
		}

		// Token: 0x060002A2 RID: 674 RVA: 0x00016D37 File Offset: 0x00014F37
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetSelectedInactiveFormatStyle()
		{
			if (this.b.ShouldSerialize())
			{
				this.b.Reset();
				base.Invalidate();
			}
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x060002A3 RID: 675 RVA: 0x00016D57 File Offset: 0x00014F57
		[Category("Timeline Items")]
		[Description("The TimeLineFormatStyle object used to draw the items objects in the TimeLine control.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[TypeConverter(typeof(ExpandableObjectConverter))]
		public TimeLineFormatStyle ItemsFormatStyle
		{
			get
			{
				return this.c;
			}
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x060002A4 RID: 676 RVA: 0x00016D5F File Offset: 0x00014F5F
		[TypeConverter(typeof(ExpandableObjectConverter))]
		[Description("The TimeLineFormatStyle object used to draw the background of the TimeLine control.")]
		[Category("Appearance")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public TimeLineFormatStyle BackgroundFormatStyle
		{
			get
			{
				return this.d;
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x060002A5 RID: 677 RVA: 0x00016D67 File Offset: 0x00014F67
		[TypeConverter(typeof(ExpandableObjectConverter))]
		[Description("The TimeLineFormatStyle object used to draw the background of the working time in the TimeLine control.")]
		[Category("Working Time")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public TimeLineFormatStyle WorkingTimeFormatStyle
		{
			get
			{
				return this.e;
			}
		}

		// Token: 0x060002A6 RID: 678 RVA: 0x00016D6F File Offset: 0x00014F6F
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeItemsFormatStyle()
		{
			return this.c.ShouldSerialize();
		}

		// Token: 0x060002A7 RID: 679 RVA: 0x00016D7C File Offset: 0x00014F7C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetItemsFormatStyle()
		{
			if (this.c.ShouldSerialize())
			{
				this.c.Reset();
				base.Invalidate();
			}
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x060002A8 RID: 680 RVA: 0x00016D9C File Offset: 0x00014F9C
		[Description("The TimeScale object containing the properties for the top tier in the TimeLine control.")]
		[Category("Timescale")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public Timescale TopTier
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x060002A9 RID: 681 RVA: 0x00016DA4 File Offset: 0x00014FA4
		[Description("The TimeScale object containing the properties for the middle tier in the TimeLine control.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Category("Timescale")]
		public Timescale MiddleTier
		{
			get
			{
				return this.b;
			}
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x060002AA RID: 682 RVA: 0x00016DAC File Offset: 0x00014FAC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("The TimeScale object containing the properties for the bottom tier in the TimeLine control.")]
		[Category("Timescale")]
		public Timescale BottomTier
		{
			get
			{
				return this.c;
			}
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x060002AB RID: 683 RVA: 0x00016DB4 File Offset: 0x00014FB4
		// (set) Token: 0x060002AC RID: 684 RVA: 0x00016DBC File Offset: 0x00014FBC
		[Category("Timescale")]
		[Description("Determines how many timescale tiers will be displayed in the TimeLine control.")]
		[DefaultValue(TimescaleTiers.TwoTiers)]
		public TimescaleTiers TimescaleTiers
		{
			get
			{
				return this.b;
			}
			set
			{
				if (this.b == value)
				{
					return;
				}
				if (this.a(value))
				{
					this.b = value;
					this.O();
					return;
				}
				throw new ArgumentException(global::a.a("ᒪᓗᒉᓞᓙᓙᓎᓛᒉᓝᓒᓎᓛᒉᓑᓊᓜᒉᓕᓎᓜᓜᒉᓝᓒᓖᓎᒉᓙᓎᓛᒉᓝᓒᓌᓔᒉᓝᓑᓊᓗᒉᓘᓗᓎᒉᓘᓏᒉᓝᓑᓎᒉᓝᓒᓎᓛᓜᒉᓋᓎᓕᓘᓠᒉᓒᓝᒗ"));
			}
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x060002AD RID: 685 RVA: 0x00016DEE File Offset: 0x00014FEE
		[Category("Appearance")]
		[TypeConverter(typeof(ExpandableObjectConverter))]
		[Description("The TimeLineFormatStyle object used to draw the bottom tier scale of the TimeLine control.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public TimeLineFormatStyle LowerScaleTierFormatStyle
		{
			get
			{
				return this.f;
			}
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x060002AE RID: 686 RVA: 0x00016DF6 File Offset: 0x00014FF6
		[TypeConverter(typeof(ExpandableObjectConverter))]
		[Description("The TimeLineFormatStyle object used to draw the top and middle tiers tier scale of the TimeLine control.")]
		[Category("Appearance")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public TimeLineFormatStyle UpperScaleTiersFormatStyle
		{
			get
			{
				return this.g;
			}
		}

		// Token: 0x060002AF RID: 687 RVA: 0x00016DFE File Offset: 0x00014FFE
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeLowerScaleTierFormatStyle()
		{
			return this.f.ShouldSerialize();
		}

		// Token: 0x060002B0 RID: 688 RVA: 0x00016E0B File Offset: 0x0001500B
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetLowerScaleTierFormatStyle()
		{
			if (this.f.ShouldSerialize())
			{
				this.f.Reset();
			}
		}

		// Token: 0x060002B1 RID: 689 RVA: 0x00016E25 File Offset: 0x00015025
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeUpperScaleTiersFormatStyle()
		{
			return this.g.ShouldSerialize();
		}

		// Token: 0x060002B2 RID: 690 RVA: 0x00016E32 File Offset: 0x00015032
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetUpperScaleTiersFormatStyle()
		{
			if (this.g.ShouldSerialize())
			{
				this.g.Reset();
			}
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x060002B3 RID: 691 RVA: 0x00016E4C File Offset: 0x0001504C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("The TimeLineFormatStyle object that will be applied to the duration bar of the items.")]
		[Category("Timeline Items")]
		public TimeLineFormatStyle ItemsBarFormatStyle
		{
			get
			{
				return this.h;
			}
		}

		// Token: 0x060002B4 RID: 692 RVA: 0x00016E54 File Offset: 0x00015054
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeItemsBarFormatStyle()
		{
			return this.h.ShouldSerialize();
		}

		// Token: 0x060002B5 RID: 693 RVA: 0x00016E61 File Offset: 0x00015061
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetItemsBarFormatStyle()
		{
			if (this.h.ShouldSerialize())
			{
				this.h.Reset();
				base.Invalidate();
			}
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x060002B6 RID: 694 RVA: 0x00016E81 File Offset: 0x00015081
		[Description("The TimeLineFormatStyle object that will be applied to the estmiated duration bar of the items.")]
		[Category("Timeline Items")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public TimeLineFormatStyle ItemsEstimatedBarFormatStyle
		{
			get
			{
				return this.i;
			}
		}

		// Token: 0x060002B7 RID: 695 RVA: 0x00016E89 File Offset: 0x00015089
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeItemsEstimatedBarFormatStyle()
		{
			return this.i.ShouldSerialize();
		}

		// Token: 0x060002B8 RID: 696 RVA: 0x00016E96 File Offset: 0x00015096
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetItemsEstimatedBarFormatStyle()
		{
			if (this.i.ShouldSerialize())
			{
				this.i.Reset();
				base.Invalidate();
			}
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x060002B9 RID: 697 RVA: 0x00016EB6 File Offset: 0x000150B6
		[Description("The TimeLineFormatStyle object used to draw the row headers.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[TypeConverter(typeof(ExpandableObjectConverter))]
		[Category("Groups and Filter")]
		public TimeLineFormatStyle RowHeadersFormatStyle
		{
			get
			{
				return this.j;
			}
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x060002BA RID: 698 RVA: 0x00016EBE File Offset: 0x000150BE
		[Category("Groups and Filter")]
		[Description("Format setting used to draw group header rows.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public TimeLineFormatStyle GroupRowsFormatStyle
		{
			get
			{
				return this.k;
			}
		}

		// Token: 0x060002BB RID: 699 RVA: 0x00016EC6 File Offset: 0x000150C6
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeGroupRowsFormatStyle()
		{
			return this.k.ShouldSerialize();
		}

		// Token: 0x060002BC RID: 700 RVA: 0x00016ED3 File Offset: 0x000150D3
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetGroupRowsFormatStyle()
		{
			if (this.ShouldSerializeGroupRowsFormatStyle())
			{
				this.k.Reset();
				base.Invalidate();
			}
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x060002BD RID: 701 RVA: 0x00016EEE File Offset: 0x000150EE
		// (set) Token: 0x060002BE RID: 702 RVA: 0x00016EF6 File Offset: 0x000150F6
		[Description("The distance, in pixels, to indent group levels.")]
		[DefaultValue(20)]
		[Category("Groups and Filter")]
		public int GroupIndent
		{
			get
			{
				return this.n;
			}
			set
			{
				if (this.n != value)
				{
					if (value < 14)
					{
						throw new ArgumentOutOfRangeException(global::a.a("ᒽᓑᓎᒉᓟᓊᓕᓞᓎᒉᓖᓞᓜᓝᒉᓋᓎᒉᓐᓛᓎᓊᓝᓎᓛᒉᓝᓑᓊᓗᒉᒚᒝ"));
					}
					this.n = value;
					base.Invalidate();
				}
			}
		}

		// Token: 0x060002BF RID: 703 RVA: 0x00016F23 File Offset: 0x00015123
		internal new bool b(ThemedArea A_1)
		{
			return base.VisualStyle == VisualStyle.Office2007 || (this.A && (base.ThemedAreas & A_1) != ThemedArea.None);
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x060002C0 RID: 704 RVA: 0x00016F45 File Offset: 0x00015145
		// (set) Token: 0x060002C1 RID: 705 RVA: 0x00016F4D File Offset: 0x0001514D
		[DefaultValue(Appearance.Light3D)]
		[Category("Appearance")]
		[Description("Determines the appearance of the headers in the TimeLine")]
		public Appearance HeaderAppearance
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(Appearance), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.a != value)
				{
					this.a = value;
					base.Invalidate();
				}
			}
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x060002C2 RID: 706 RVA: 0x00016F82 File Offset: 0x00015182
		// (set) Token: 0x060002C3 RID: 707 RVA: 0x00016F8A File Offset: 0x0001518A
		[Description("Specifies the border style for the TimeLineItem objects.")]
		[Category("Timeline Items")]
		[DefaultValue(ItemsLineStyle.None)]
		public ItemsLineStyle ItemsLineStyle
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(ItemsLineStyle), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.a != value)
				{
					this.a = value;
					base.Invalidate();
				}
			}
		}

		// Token: 0x060002C4 RID: 708 RVA: 0x00016FC0 File Offset: 0x000151C0
		private new void a(Graphics A_1, JNSE A_2, Rectangle A_3)
		{
			A_2.b(StringAlignment.Far);
			TimeLineFormatStyle timeLineFormatStyle = new TimeLineFormatStyle(this.c, this.D(), this.B(), this.C());
			TimeLineFormatStyle timeLineFormatStyle2 = new TimeLineFormatStyle(this.ItemsBarFormatStyle, this.D(), this.B(), this.C());
			TimeLineFormatStyle timeLineFormatStyle3 = new TimeLineFormatStyle(this.i, this.D(), this.B(), this.C());
			int a_ = this.f(base.ClientRectangle.Left);
			ImageList a_2 = this.al();
			foreach (object obj in this.b)
			{
				TimeLineItem timeLineItem = (TimeLineItem)obj;
				if (timeLineItem.b() && !Rectangle.Intersect(A_3, JNSAP.a(timeLineItem.a)).IsEmpty)
				{
					TimeLineFormatStyle timeLineFormatStyle4 = timeLineFormatStyle;
					TimeLineFormatStyle timeLineFormatStyle5 = timeLineFormatStyle2;
					TimeLineFormatStyle timeLineFormatStyle6 = timeLineFormatStyle3;
					int num = -1;
					TimeLineFormatStyle timeLineFormatStyle7 = timeLineFormatStyle4;
					TimeLineFormatStyle timeLineFormatStyle8 = timeLineFormatStyle5;
					TimeLineFormatStyle timeLineFormatStyle9 = timeLineFormatStyle6;
					foreach (object obj2 in this.a)
					{
						TimeLineFormatCondition timeLineFormatCondition = (TimeLineFormatCondition)obj2;
						if (timeLineFormatCondition.Enabled && timeLineFormatCondition.EvaluateItem(timeLineItem))
						{
							int num2 = JNSAP.a(a_2, timeLineFormatCondition.ImageIndex, timeLineFormatCondition.ImageKey);
							if (timeLineFormatCondition.AllowMerge)
							{
								if (num2 != -1)
								{
									num = num2;
								}
								timeLineFormatStyle7 = timeLineFormatStyle7.a(timeLineFormatCondition.FormatStyle);
								timeLineFormatStyle8 = timeLineFormatStyle8.a(timeLineFormatCondition.ItemsBarFormatStyle);
								timeLineFormatStyle9 = timeLineFormatStyle9.a(timeLineFormatCondition.ItemsEstimatedBarFormatStyle);
							}
							else
							{
								num = num2;
								timeLineFormatStyle7 = timeLineFormatStyle4.a(timeLineFormatCondition.FormatStyle);
								timeLineFormatStyle8 = timeLineFormatStyle5.a(timeLineFormatCondition.ItemsBarFormatStyle);
								timeLineFormatStyle9 = timeLineFormatStyle6.a(timeLineFormatCondition.ItemsEstimatedBarFormatStyle);
							}
						}
					}
					timeLineFormatStyle4 = timeLineFormatStyle7;
					timeLineFormatStyle5 = timeLineFormatStyle8;
					timeLineFormatStyle6 = timeLineFormatStyle9;
					if (!timeLineItem.FormatStyle.c())
					{
						timeLineFormatStyle4 = timeLineFormatStyle4.a(timeLineItem.FormatStyle);
					}
					if (!timeLineItem.ItemBarFomatStyle.c())
					{
						timeLineFormatStyle5 = timeLineFormatStyle5.a(timeLineItem.ItemBarFomatStyle);
					}
					if (!timeLineItem.ItemEstimatedBarFormatStyle.c())
					{
						timeLineFormatStyle6 = timeLineFormatStyle6.a(timeLineItem.ItemEstimatedBarFormatStyle);
					}
					if (num == -1)
					{
						num = JNSAP.a(a_2, timeLineItem.ImageIndex, timeLineItem.ImageKey);
					}
					DrawTimeLineAreaEventArgs drawTimeLineAreaEventArgs = new DrawTimeLineAreaEventArgs(A_1, this, OwnerDrawnArea.Items, JNSAP.a(timeLineItem.a), timeLineItem, null, timeLineItem.StartTime);
					this.a(drawTimeLineAreaEventArgs);
					if (!drawTimeLineAreaEventArgs.Handled)
					{
						this.a(A_1, timeLineItem, timeLineFormatStyle4, timeLineFormatStyle5, timeLineFormatStyle6, A_3, true);
						this.a(A_1, timeLineItem, num, a_, timeLineFormatStyle4, A_2);
					}
					timeLineFormatStyle4.c();
					timeLineFormatStyle5.c();
					timeLineFormatStyle6.c();
				}
			}
			if (this.d != null && this.d.Count > 0)
			{
				foreach (object obj3 in this.d)
				{
					TimeLineItem timeLineItem2 = (TimeLineItem)obj3;
					if (!Rectangle.Intersect(A_3, JNSAP.a(timeLineItem2.a)).IsEmpty)
					{
						TimeLineFormatStyle timeLineFormatStyle4 = timeLineFormatStyle;
						TimeLineFormatStyle timeLineFormatStyle5 = timeLineFormatStyle2;
						TimeLineFormatStyle timeLineFormatStyle6 = timeLineFormatStyle3;
						TimeLineFormatStyle timeLineFormatStyle10 = timeLineFormatStyle4;
						TimeLineFormatStyle timeLineFormatStyle11 = timeLineFormatStyle5;
						TimeLineFormatStyle timeLineFormatStyle12 = timeLineFormatStyle6;
						int num3 = -1;
						foreach (object obj4 in this.a)
						{
							TimeLineFormatCondition timeLineFormatCondition2 = (TimeLineFormatCondition)obj4;
							if (timeLineFormatCondition2.Enabled && timeLineFormatCondition2.EvaluateItem(timeLineItem2))
							{
								int num4 = JNSAP.a(a_2, timeLineFormatCondition2.ImageIndex, timeLineFormatCondition2.ImageKey);
								if (timeLineFormatCondition2.AllowMerge)
								{
									if (num4 != -1)
									{
										num3 = num4;
									}
									timeLineFormatStyle10 = timeLineFormatStyle10.a(timeLineFormatCondition2.FormatStyle);
									timeLineFormatStyle11 = timeLineFormatStyle11.a(timeLineFormatCondition2.ItemsBarFormatStyle);
									timeLineFormatStyle12 = timeLineFormatStyle12.a(timeLineFormatCondition2.ItemsEstimatedBarFormatStyle);
								}
								else
								{
									num3 = num4;
									timeLineFormatStyle10 = timeLineFormatStyle4.a(timeLineFormatCondition2.FormatStyle);
									timeLineFormatStyle11 = timeLineFormatStyle5.a(timeLineFormatCondition2.ItemsBarFormatStyle);
									timeLineFormatStyle6 = timeLineFormatStyle6.a(timeLineFormatCondition2.ItemsEstimatedBarFormatStyle);
								}
							}
						}
						timeLineFormatStyle4 = timeLineFormatStyle10;
						timeLineFormatStyle5 = timeLineFormatStyle11;
						timeLineFormatStyle6 = timeLineFormatStyle12;
						if (!timeLineItem2.FormatStyle.c())
						{
							timeLineFormatStyle4 = timeLineFormatStyle4.a(timeLineItem2.FormatStyle);
						}
						if (!timeLineItem2.ItemBarFomatStyle.c())
						{
							timeLineFormatStyle5 = timeLineFormatStyle5.a(timeLineItem2.ItemBarFomatStyle);
						}
						if (!timeLineItem2.ItemEstimatedBarFormatStyle.c())
						{
							timeLineFormatStyle6 = timeLineFormatStyle6.a(timeLineItem2.ItemEstimatedBarFormatStyle);
						}
						if (num3 == -1)
						{
							num3 = JNSAP.a(a_2, timeLineItem2.ImageIndex, timeLineItem2.ImageKey);
						}
						DrawTimeLineAreaEventArgs drawTimeLineAreaEventArgs2 = new DrawTimeLineAreaEventArgs(A_1, this, OwnerDrawnArea.Items, JNSAP.a(timeLineItem2.a), timeLineItem2, null, timeLineItem2.StartTime);
						this.a(drawTimeLineAreaEventArgs2);
						if (!drawTimeLineAreaEventArgs2.Handled)
						{
							this.a(A_1, timeLineItem2, timeLineFormatStyle4, timeLineFormatStyle5, timeLineFormatStyle6, A_3, true);
							this.a(A_1, timeLineItem2, num3, a_, timeLineFormatStyle4, A_2);
						}
						timeLineFormatStyle4.c();
						timeLineFormatStyle5.c();
						timeLineFormatStyle6.c();
					}
				}
			}
			A_2.b(StringAlignment.Center);
		}

		// Token: 0x060002C5 RID: 709 RVA: 0x00017570 File Offset: 0x00015770
		private new void a(Graphics A_1, Rectangle A_2, TimeLineFormatStyle A_3, Rectangle A_4, bool A_5)
		{
			Brush brush = A_3.a(A_2);
			if (brush != null)
			{
				if (A_5)
				{
					if (A_2.X < base.ClientRectangle.X)
					{
						int num = base.ClientRectangle.X - A_2.X;
						A_2.X = base.ClientRectangle.X;
						A_2.Width -= num;
					}
					if (A_2.Right > base.ClientRectangle.Right)
					{
						A_2.Width = base.ClientRectangle.Right - A_2.X;
					}
				}
				A_1.FillRectangle(brush, A_2);
			}
			if (A_3.BackgroundImage != null)
			{
				this.a(A_1, A_2, A_3.BackgroundImage, A_3.BackgroundImageDrawMode, A_4);
			}
		}

		// Token: 0x060002C6 RID: 710 RVA: 0x00017644 File Offset: 0x00015844
		internal new void a(Graphics A_1, TimeLineItem A_2, TimeLineFormatStyle A_3, TimeLineFormatStyle A_4, TimeLineFormatStyle A_5, Rectangle A_6, bool A_7)
		{
			Rectangle rectangle = JNSAP.a(A_2.a);
			if (A_2.Selected)
			{
				if (!base.ContainsFocus && this.a != HideSelection.Highlight)
				{
					if (this.a == HideSelection.HighlightInactive)
					{
						A_3 = A_3.a(this.b);
					}
				}
				else
				{
					A_3 = A_3.a(this.a);
				}
			}
			Brush brush = A_3.a(rectangle);
			if (brush != null)
			{
				Rectangle rect = rectangle;
				if (A_7)
				{
					if (rect.X < base.ClientRectangle.X)
					{
						int num = base.ClientRectangle.X - rectangle.X;
						rect.X = base.ClientRectangle.X;
						rect.Width -= num;
					}
					if (rect.Right > base.ClientRectangle.Right)
					{
						rect.Width = base.ClientRectangle.Right - rect.X;
					}
				}
				A_1.FillRectangle(brush, rect);
			}
			if (A_3.BackgroundImage != null)
			{
				this.a(A_1, rectangle, A_3.BackgroundImage, A_3.BackgroundImageDrawMode, A_6);
			}
			if (A_2.g > 0.0 && this.s)
			{
				this.a(A_1, A_2.a, A_4, A_6, A_7);
			}
			if (A_2.d > 0.0 && this.t)
			{
				this.a(A_1, A_2.b, A_5, A_6, A_7);
			}
			Pen pen = null;
			if (this.ItemsLineStyle == ItemsLineStyle.Solid)
			{
				pen = new Pen(A_4.BackColor);
			}
			else if (this.ItemsLineStyle == ItemsLineStyle.SmallDots)
			{
				pen = JNSAP.a(this.ak(), A_4.BackColor);
			}
			if (pen != null)
			{
				JNSAP.a(A_1, pen, rectangle);
				pen.Dispose();
			}
		}

		// Token: 0x060002C7 RID: 711 RVA: 0x00017810 File Offset: 0x00015A10
		internal new void a(Graphics A_1, TimeLineItem A_2, int A_3, int A_4, TimeLineFormatStyle A_5, JNSE A_6)
		{
			Brush brush = A_5.a(this.aj());
			Rectangle rectangle = JNSAP.a(A_2.a);
			Rectangle rectangle2 = rectangle;
			Image image = this.a(A_2, A_3);
			if (image != null)
			{
				Size size = image.Size;
				if (rectangle2.Left < A_4)
				{
					rectangle2.Width -= A_4 - rectangle2.Left;
					rectangle2.X = A_4;
				}
				if (rectangle2.Width > size.Width)
				{
					A_1.DrawImage(image, rectangle2.X, rectangle2.Bottom - size.Height - 1, size.Width, size.Height);
					A_4 += size.Width + 4;
					rectangle.X += size.Width + 4;
					rectangle.Width -= size.Width + 4;
				}
			}
			if (this.u && A_2.a() && rectangle.Width > 0)
			{
				string text = this.g(A_2);
				if (brush != null)
				{
					if (rectangle.Left < A_4)
					{
						rectangle.Width -= A_4 - rectangle.Left;
						rectangle.X = A_4;
						text = global::a.a("ᒗᒗᒗ") + text;
					}
					if (rectangle.Width > 0)
					{
						A_6.a(A_1, text, rectangle, A_5.a(this.Font), brush);
					}
				}
			}
		}

		// Token: 0x060002C8 RID: 712 RVA: 0x00017980 File Offset: 0x00015B80
		private new void a(Graphics A_1, Rectangle A_2)
		{
			if (this.GridLines == GridLines.None)
			{
				return;
			}
			Pen pen = new Pen(this.GridLineColor);
			bool flag = this.b(ThemedArea.GridLines);
			if (flag && this.a == null)
			{
				flag = false;
			}
			VisualStyle a_ = this.a(ThemedArea.GridLines);
			if (flag)
			{
				pen = this.a.a(a_);
			}
			if (this.GridLineStyle == GridLineStyle.SmallDots)
			{
				pen.DashStyle = DashStyle.Dot;
			}
			if (this.GridLines == GridLines.Vertical || this.GridLines == GridLines.Both)
			{
				int i = (int)this.b;
				int y = A_2.Top + base.g() + 1;
				int bottom = A_2.Bottom;
				while (i <= A_2.Right)
				{
					A_1.DrawLine(pen, i, y, i, bottom);
					i += this.a;
				}
			}
			if (this.GridLines == GridLines.Horizontal || this.GridLines == GridLines.Both)
			{
				int left = A_2.Left;
				int right = A_2.Right;
				foreach (object obj in this.a)
				{
					JNSAG jnsag = (JNSAG)obj;
					if (!jnsag.a().IsEmpty)
					{
						int top = jnsag.a().Top;
						if (top > A_2.Bottom)
						{
							break;
						}
						A_1.DrawLine(pen, left, top, right, top);
					}
				}
			}
			pen.Dispose();
			pen = null;
		}

		// Token: 0x060002C9 RID: 713 RVA: 0x00017AF8 File Offset: 0x00015CF8
		private new void a(Graphics A_1, Rectangle A_2, JNSE A_3)
		{
			if (this.a == null || this.a.Count == 0)
			{
				return;
			}
			int num = base.g() + base.ClientRectangle.Top + 1;
			int a_ = num;
			JNSAG jnsag = null;
			bool flag = this.b(ThemedArea.GroupRows);
			bool a_2 = this.b(ThemedArea.RowHeader);
			TimeLineFormatStyle timeLineFormatStyle = new TimeLineFormatStyle(this.k, this.D(), this.B(), this.C());
			TimeLineFormatStyle a_3 = new TimeLineFormatStyle(this.j, this.D(), this.B(), this.C());
			VisualStyle a_4 = this.a(ThemedArea.GroupRows);
			VisualStyle a_5 = this.a(ThemedArea.RowHeader);
			bool flag2 = false;
			foreach (object obj in this.a)
			{
				JNSAG jnsag2 = (JNSAG)obj;
				num = jnsag2.a().Y;
				if (num > base.ClientRectangle.Bottom)
				{
					break;
				}
				if (jnsag2.b() >= this.d.b())
				{
					if (jnsag2.a() == RowType.Group)
					{
						Rectangle rectangle = jnsag2.a();
						DrawTimeLineAreaEventArgs drawTimeLineAreaEventArgs = new DrawTimeLineAreaEventArgs(A_1, this, OwnerDrawnArea.GroupRow, rectangle, jnsag2, null, DateTime.MinValue);
						drawTimeLineAreaEventArgs.a(jnsag);
						this.a(drawTimeLineAreaEventArgs);
						if (!drawTimeLineAreaEventArgs.Handled)
						{
							TimeLineGroupRow a_6 = this.c(jnsag2.a());
							this.a(A_1, rectangle, jnsag2, a_6, A_3, jnsag, flag, a_4, timeLineFormatStyle, A_2, true);
						}
					}
					else
					{
						if (jnsag2.a() != null && !jnsag2.b().IsEmpty)
						{
							Rectangle rect = jnsag2.b();
							if (jnsag2.c() > 0)
							{
								int num2 = jnsag2.c() * this.n;
								rect.Width += num2;
								rect.X -= num2;
							}
							DrawTimeLineAreaEventArgs drawTimeLineAreaEventArgs2 = new DrawTimeLineAreaEventArgs(A_1, this, OwnerDrawnArea.RowHeader, rect, jnsag2, null, DateTime.MinValue);
							drawTimeLineAreaEventArgs2.a(jnsag);
							this.a(drawTimeLineAreaEventArgs2);
							flag2 = drawTimeLineAreaEventArgs2.Handled;
							if (!flag2)
							{
								this.a(A_1, a_, jnsag2, jnsag2.a(), jnsag, A_3, a_2, a_5, a_3, A_2, true);
							}
						}
						if (!flag2)
						{
							this.a(A_1, base.ClientRectangle, jnsag2, num, jnsag2.c(), flag, timeLineFormatStyle, false);
						}
					}
					jnsag = jnsag2;
				}
				else if (jnsag2.a() != null && jnsag2.b() + jnsag2.b().Height / (this.RowHeight - 1) > this.d.b() && jnsag2.a() != null && !jnsag2.b().IsEmpty)
				{
					DrawTimeLineAreaEventArgs drawTimeLineAreaEventArgs3 = new DrawTimeLineAreaEventArgs(A_1, this, OwnerDrawnArea.RowHeader, jnsag2.b(), jnsag2, null, DateTime.MinValue);
					drawTimeLineAreaEventArgs3.a(jnsag);
					this.a(drawTimeLineAreaEventArgs3);
					if (!drawTimeLineAreaEventArgs3.Handled)
					{
						this.a(A_1, a_, jnsag2, jnsag2.a(), jnsag, A_3, a_2, a_5, timeLineFormatStyle, A_2, true);
					}
				}
			}
			if (jnsag != null && this.Groups.Count > 0)
			{
				if (flag)
				{
					VisualStyle a_7 = this.a(ThemedArea.GroupRows);
					Pen pen = this.a.a(a_7);
					A_1.DrawLine(pen, base.ClientRectangle.Left, jnsag.a().Bottom - 1, base.ClientRectangle.Width, jnsag.a().Bottom - 1);
					pen.Dispose();
				}
				else
				{
					Pen pen2 = new Pen(base.FlatBorderColor);
					A_1.DrawLine(pen2, base.ClientRectangle.Left, jnsag.a().Bottom - 1, base.ClientRectangle.Width, jnsag.a().Bottom - 1);
					pen2.Dispose();
				}
			}
			timeLineFormatStyle.c();
		}

		// Token: 0x060002CA RID: 714 RVA: 0x00017F0C File Offset: 0x0001610C
		internal new void a(Graphics A_1, Rectangle A_2, JNSAG A_3, int A_4, int A_5, bool A_6, TimeLineFormatStyle A_7, bool A_8)
		{
			Pen pen = null;
			VisualStyle visualStyle = this.a(ThemedArea.GroupRows);
			if (A_6)
			{
				pen = this.a.a(visualStyle);
			}
			else if (A_8)
			{
				pen = new Pen(Color.Black);
			}
			else if (!A_7.BackColorGradient.IsEmpty)
			{
				pen = new Pen(ControlPaint.Dark(A_7.BackColorGradient, 0f));
			}
			else
			{
				pen = new Pen(ControlPaint.Dark(A_7.BackColor, 0f));
			}
			int num = A_4 + this.RowHeight;
			int num2 = A_5 * this.n;
			if (this.q)
			{
				num2--;
			}
			if (A_5 > 0)
			{
				Rectangle rectangle = new Rectangle(A_2.Left, A_4, num2, this.RowHeight);
				if (!A_6)
				{
					Rectangle rectangle2 = rectangle;
					rectangle2.Width = A_2.Width;
					TimeLineGroup timeLineGroup = this.Groups[A_5 - 1];
					TimeLineFormatStyle timeLineFormatStyle = A_7;
					if (!timeLineGroup.FormatStyle.c())
					{
						timeLineFormatStyle = timeLineFormatStyle.a(timeLineGroup.FormatStyle);
					}
					Brush brush = timeLineFormatStyle.a(rectangle2);
					if (brush != null)
					{
						A_1.FillRectangle(brush, rectangle);
					}
					if (timeLineFormatStyle.BackgroundImage != null)
					{
						Region region = new Region(rectangle);
						Region clip = A_1.Clip;
						A_1.Clip = region;
						this.a(A_1, rectangle2, timeLineFormatStyle.BackgroundImage, timeLineFormatStyle.BackgroundImageDrawMode, rectangle);
						A_1.Clip = clip;
						region.Dispose();
					}
					timeLineFormatStyle.c();
				}
				else
				{
					Rectangle a_ = rectangle;
					a_.Width = A_2.Width;
					if (visualStyle == VisualStyle.Office2007)
					{
						using (Brush brush2 = new SolidBrush(this.a.q))
						{
							A_1.FillRectangle(brush2, rectangle);
							goto IL_1C0;
						}
					}
					A_1.FillRectangle(this.a.a(a_, visualStyle), rectangle);
				}
				IL_1C0:
				for (int i = A_5 - 1; i > 0; i--)
				{
					int num3 = A_2.Left + i * this.n;
					A_1.DrawLine(pen, num3, A_4, num3, num - 1);
				}
			}
			if (A_5 > 0)
			{
				A_1.DrawLine(pen, A_2.Left + num2, A_4, A_2.Left + num2, num - 1);
			}
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x060002CB RID: 715 RVA: 0x00018144 File Offset: 0x00016344
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public TimeLineFormatConditionCollection FormatConditions
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x060002CC RID: 716 RVA: 0x0001814C File Offset: 0x0001634C
		internal new Image a(Color A_1, Color A_2, Color A_3, bool A_4)
		{
			if (A_4)
			{
				if (this.a == null)
				{
					this.a = JNSAP.b(A_1, A_2, A_3, true);
				}
				return this.a;
			}
			if (this.b == null)
			{
				this.b = JNSAP.a(A_1, A_2, A_3, true);
			}
			return this.b;
		}

		// Token: 0x060002CD RID: 717 RVA: 0x00018198 File Offset: 0x00016398
		internal new Image b(Color A_1, Color A_2, Color A_3, bool A_4)
		{
			if (A_4)
			{
				if (this.c == null)
				{
					this.c = JNSAP.b(A_1, A_2, A_3, false);
				}
				return this.c;
			}
			if (this.d == null)
			{
				this.d = JNSAP.a(A_1, A_2, A_3, false);
			}
			return this.d;
		}

		// Token: 0x060002CE RID: 718 RVA: 0x000181E4 File Offset: 0x000163E4
		internal new void a(Graphics A_1, Rectangle A_2, Appearance A_3, TimeLineFormatStyle A_4, VisualStyle A_5, bool A_6, bool A_7, bool A_8, bool A_9)
		{
			Pen pen = null;
			Rectangle rect;
			if (JNSAP.a(A_5))
			{
				rect = new Rectangle(0, 0, 16, 16);
			}
			else if (A_3 != Appearance.Flat)
			{
				rect = new Rectangle(0, 0, 11, 11);
			}
			else
			{
				rect = new Rectangle(0, 0, 10, 10);
			}
			rect.X = A_2.X + (A_2.Width - rect.Width) / 2;
			rect.Y = A_2.Y + (A_2.Height - rect.Height) / 2;
			if (!JNSAP.a(A_5))
			{
				if (!A_8)
				{
					Brush a_ = null;
					if (A_4 != null)
					{
						a_ = A_4.a(A_2);
						pen = new Pen(A_4.a(Color.Black));
					}
					rect.Width++;
					rect.Height++;
					Color a_2 = A_4.BackColor;
					if (!A_4.BackColorGradient.IsEmpty)
					{
						a_2 = A_4.BackColorGradient;
					}
					this.a.a(A_1, A_2, false, false, A_3, a_2, a_);
				}
				else
				{
					this.a.a(A_1, A_2, A_9, false, A_5);
				}
			}
			if (!JNSAP.a(A_5))
			{
				if (!A_8)
				{
					if (A_3 != Appearance.Flat)
					{
						rect.Inflate(-3, -3);
						rect.Width--;
						rect.Height--;
					}
					else
					{
						rect.Inflate(-2, -2);
					}
				}
				else
				{
					rect.Inflate(-3, -3);
				}
			}
			if (JNSAP.a(A_5))
			{
				Image image;
				if (A_8)
				{
					if (A_6)
					{
						image = this.a(this.a.n, this.a.l, this.a.m, A_7);
					}
					else
					{
						image = this.b(this.a.n, this.a.l, this.a.m, A_7);
					}
				}
				else
				{
					Color color;
					if (!A_4.BackColorGradient.IsEmpty)
					{
						color = ControlPaint.Dark(A_4.BackColorGradient, 0f);
					}
					else
					{
						color = ControlPaint.Dark(A_4.BackColor, 0f);
					}
					if (A_6)
					{
						image = this.a(A_4.BackColor, color, color, A_7);
					}
					else
					{
						image = this.b(A_4.BackColor, color, color, A_7);
					}
				}
				if (image != null)
				{
					A_1.DrawImageUnscaled(image, A_2);
				}
			}
			else if (A_7)
			{
				Image image2;
				if (A_6)
				{
					image2 = JNSAP.a(JNSAM.b());
				}
				else
				{
					image2 = JNSAP.a(JNSAM.a());
				}
				if (image2 != null)
				{
					rect.Offset(-1, -1);
					A_1.DrawImageUnscaled(image2, rect);
				}
			}
			else
			{
				if (pen == null)
				{
					pen = new Pen(Color.Black);
				}
				A_1.DrawLine(pen, rect.Left, rect.Top + rect.Height / 2, rect.Right - 1, rect.Top + rect.Height / 2);
				if (!A_6)
				{
					A_1.DrawLine(pen, rect.Left + rect.Width / 2, rect.Top, rect.Left + rect.Width / 2, rect.Bottom - 1);
				}
			}
			if (pen != null)
			{
				pen.Dispose();
			}
		}

		// Token: 0x060002CF RID: 719 RVA: 0x0001851C File Offset: 0x0001671C
		internal TimeLineGroupRow c(JanusRow A_1)
		{
			JanusGroupRow janusGroupRow = A_1 as JanusGroupRow;
			if (janusGroupRow != null)
			{
				return this.a.a(janusGroupRow);
			}
			return null;
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x060002D0 RID: 720 RVA: 0x00018541 File Offset: 0x00016741
		// (set) Token: 0x060002D1 RID: 721 RVA: 0x00018549 File Offset: 0x00016749
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Category("Appearance")]
		[Obsolete("ImageSource property will be removed in future versions of the control. Use ImageList property to assign the ImageList component with the images used in the control")]
		[DefaultValue(ImageSource.ExternalImageList)]
		[Browsable(false)]
		[Description("Indicates whether an external or the internal image list should be used.")]
		public ImageSource ImageSource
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
					this.E();
					this.U();
				}
			}
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x060002D2 RID: 722 RVA: 0x00018567 File Offset: 0x00016767
		[Obsolete("InternalImageList property will be removed in future versions of the control. Use ImageList property to assign the ImageList component with the images used in the control")]
		[Category("Appearance")]
		[Description("Represents the ImageList used when the ImageSource property is equal to InternalImageList.")]
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public ImageList InternalImageList
		{
			get
			{
				if (this.a == null)
				{
					this.a = new ImageList();
				}
				return this.a;
			}
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x060002D3 RID: 723 RVA: 0x00018582 File Offset: 0x00016782
		// (set) Token: 0x060002D4 RID: 724 RVA: 0x0001858A File Offset: 0x0001678A
		[Category("Appearance")]
		[DefaultValue(null)]
		[Obsolete("ExternalImageList property will be removed in future versions. Use ImageList property instead")]
		[Description("The ImageList that contains the images used in the control.")]
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public ImageList ExternalImageList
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
					this.E();
					this.U();
				}
			}
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x060002D5 RID: 725 RVA: 0x000185A8 File Offset: 0x000167A8
		// (set) Token: 0x060002D6 RID: 726 RVA: 0x000185B0 File Offset: 0x000167B0
		[DefaultValue(null)]
		[Category("Appearance")]
		[Description("The ImageList that contains the images used in the control.")]
		public ImageList ImageList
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
					if (value != null)
					{
						this.a = ImageSource.ExternalImageList;
					}
					this.E();
					this.U();
				}
			}
		}

		// Token: 0x060002D7 RID: 727 RVA: 0x000185D8 File Offset: 0x000167D8
		internal new Image a(TimeLineItem A_1, int A_2)
		{
			Image result;
			try
			{
				if (A_1.Image != null)
				{
					result = A_1.Image;
				}
				else
				{
					ImageList imageList = this.al();
					if (imageList != null && A_2 != -1)
					{
						result = imageList.Images[A_2];
					}
					else
					{
						if (this.A() != null)
						{
							Image image = this.A().a(A_1);
							if (image != null)
							{
								return image;
							}
						}
						if (imageList != null)
						{
							if (this.j.Length > 0 && imageList.Images.ContainsKey(this.j))
							{
								return imageList.Images[this.j];
							}
							if (this.c >= 0 && this.c < imageList.Images.Count)
							{
								return imageList.Images[this.c];
							}
						}
						result = null;
					}
				}
			}
			catch
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060002D8 RID: 728 RVA: 0x000186B8 File Offset: 0x000168B8
		private int l(TimeLineItem A_1)
		{
			int result;
			try
			{
				if (A_1.Image != null)
				{
					result = A_1.Image.Width;
				}
				else
				{
					ImageList imageList = this.al();
					if (imageList != null && (A_1.ImageIndex != -1 || A_1.ImageKey.Length > 0))
					{
						result = imageList.ImageSize.Width;
					}
					else
					{
						if (this.A() != null)
						{
							int num = this.A().a(A_1);
							if (num != 0)
							{
								return num;
							}
						}
						if (imageList != null && (this.j.Length > 0 || this.c != -1))
						{
							result = imageList.ImageSize.Width;
						}
						else
						{
							result = 0;
						}
					}
				}
			}
			catch
			{
				result = 0;
			}
			return result;
		}

		// Token: 0x060002D9 RID: 729 RVA: 0x00018774 File Offset: 0x00016974
		internal ImageList al()
		{
			if (this.a == ImageSource.ExternalImageList)
			{
				return this.b;
			}
			return this.a;
		}

		// Token: 0x060002DA RID: 730 RVA: 0x0001878C File Offset: 0x0001698C
		internal bool am()
		{
			return this.I;
		}

		// Token: 0x060002DB RID: 731 RVA: 0x00018794 File Offset: 0x00016994
		void ISupportInitialize.BeginInit()
		{
			this.I = true;
		}

		// Token: 0x060002DC RID: 732 RVA: 0x000187A0 File Offset: 0x000169A0
		void ISupportInitialize.EndInit()
		{
			if (this.I)
			{
				this.I = false;
				this.a = this.a.b();
				if (this.a != null && this.a != this.b)
				{
					this.a.a = true;
					this.a.a(this);
					this.i();
				}
				this.an();
				this.U();
				this.OnLayoutLoad(EventArgs.Empty);
				this.a(this.b);
			}
		}

		// Token: 0x060002DD RID: 733 RVA: 0x00018828 File Offset: 0x00016A28
		private void an()
		{
			foreach (object obj in this.a)
			{
				TimeLineFormatCondition timeLineFormatCondition = (TimeLineFormatCondition)obj;
				timeLineFormatCondition.a();
			}
		}

		// Token: 0x060002DE RID: 734 RVA: 0x00018880 File Offset: 0x00016A80
		internal Image c(TimeLineGroupRow A_1)
		{
			try
			{
				if (A_1.Image != null)
				{
					return A_1.Image;
				}
				ImageList imageList = this.al();
				if (imageList != null)
				{
					if (A_1.ImageKey.Length > 0 && imageList.Images.ContainsKey(A_1.ImageKey))
					{
						return imageList.Images[A_1.ImageKey];
					}
					if (A_1.ImageIndex >= 0 && A_1.ImageIndex < imageList.Images.Count)
					{
						return imageList.Images[A_1.ImageIndex];
					}
				}
			}
			catch
			{
				return null;
			}
			return null;
		}

		// Token: 0x060002DF RID: 735 RVA: 0x00018928 File Offset: 0x00016B28
		internal new void a(Graphics A_1, int A_2, JNSAG A_3, TimeLineGroupRow A_4, JNSAG A_5, JNSE A_6, bool A_7, VisualStyle A_8, TimeLineFormatStyle A_9, Rectangle A_10, bool A_11)
		{
			if (A_4 == null || A_3 == null)
			{
				return;
			}
			TimeLineGroup group = A_4.Group;
			if (group == null)
			{
				return;
			}
			Rectangle rectangle = A_3.b();
			int num = rectangle.Top;
			if (num < A_2)
			{
				num = A_2;
			}
			Rectangle empty = Rectangle.Empty;
			int num2 = 0;
			if (this.AllowExpandRowHeader)
			{
				empty = new Rectangle(rectangle.Left + (this.n - 14) / 2 + group.Index, num + (this.RowHeight - 14) / 2, 12, 12);
				num2 = 16;
			}
			A_3.c(empty);
			A_3.a().a = empty;
			TimeLineFormatStyle timeLineFormatStyle = A_9;
			if (!group.FormatStyle.c())
			{
				timeLineFormatStyle = timeLineFormatStyle.a(group.FormatStyle);
			}
			if (!A_4.FormatStyle.c())
			{
				timeLineFormatStyle = timeLineFormatStyle.a(A_4.FormatStyle);
			}
			if (A_3.a())
			{
				if (!base.ContainsFocus && this.a != HideSelection.Highlight)
				{
					if (this.a == HideSelection.HighlightInactive)
					{
						timeLineFormatStyle = timeLineFormatStyle.a(this.b);
					}
				}
				else
				{
					timeLineFormatStyle = timeLineFormatStyle.a(this.a);
				}
			}
			Rectangle rectangle2 = new Rectangle(rectangle.Left + num2, num, rectangle.Width - num2, this.RowHeight);
			Rectangle rectangle3 = rectangle2;
			Pen pen;
			if (A_7)
			{
				pen = this.a.a(A_8);
			}
			else if (!timeLineFormatStyle.BackColorGradient.IsEmpty)
			{
				pen = new Pen(ControlPaint.Dark(timeLineFormatStyle.BackColorGradient, 0f));
			}
			else
			{
				pen = new Pen(ControlPaint.Dark(timeLineFormatStyle.BackColor, 0f));
			}
			if (A_7 && !A_3.a())
			{
				this.a.a(A_1, rectangle, false, false, A_8);
				if (JNSAP.a(A_8))
				{
					rectangle.Inflate(0, -1);
					rectangle.Width--;
					A_1.DrawLine(SystemPens.ControlLightLight, rectangle.Left, rectangle.Top, rectangle.Left, rectangle.Bottom - 1);
					A_1.DrawLine(SystemPens.ControlLightLight, rectangle.Left, rectangle.Top, rectangle.Right - 1, rectangle.Top);
					rectangle.Inflate(0, 1);
					rectangle.Width++;
				}
			}
			else
			{
				Brush a_ = timeLineFormatStyle.a(rectangle);
				Color a_2 = timeLineFormatStyle.BackColor;
				if (!timeLineFormatStyle.BackColorGradient.IsEmpty)
				{
					a_2 = timeLineFormatStyle.BackColorGradient;
				}
				this.a.a(A_1, rectangle, false, false, this.a, a_2, a_);
			}
			if (A_5 != null)
			{
				A_1.DrawLine(pen, rectangle.Left, rectangle.Top, rectangle.Right - 1, rectangle.Top);
			}
			if (rectangle.Width < 0)
			{
				timeLineFormatStyle.c();
				return;
			}
			if (A_11)
			{
				Image image = this.c(A_4);
				if (image != null)
				{
					Size size = image.Size;
					rectangle3.X += 6;
					A_1.DrawImage(image, rectangle3.X, rectangle3.Y + (rectangle3.Height - size.Height) / 2, size.Width, size.Height);
					rectangle2.X += size.Width + 6;
					rectangle2.Width -= size.Width + 6;
				}
				timeLineFormatStyle.a(this.Font);
				string text = A_4.GroupCaption;
				text = text.Replace(global::a.a("ᑶᑳ"), global::a.a("ᒉ"));
				if (text.Length > 0)
				{
					A_6.a(A_1, text, rectangle2, timeLineFormatStyle.a(this.Font), timeLineFormatStyle.a(this.aj()));
				}
			}
			if (this.AllowExpandRowHeader)
			{
				this.a(A_1, empty, this.a, timeLineFormatStyle, A_8, A_3.a().c(), true, A_7, A_3.b());
			}
		}

		// Token: 0x060002E0 RID: 736 RVA: 0x00018D14 File Offset: 0x00016F14
		private new void a(Graphics A_1, Rectangle A_2, JNSAG A_3, TimeLineGroupRow A_4, JNSE A_5, JNSAG A_6, bool A_7, VisualStyle A_8, TimeLineFormatStyle A_9, Rectangle A_10, bool A_11)
		{
			TimeLineGroup group = A_4.Group;
			if (group == null)
			{
				return;
			}
			int index = group.Index;
			Rectangle rectangle = new Rectangle(A_2.Left + (this.n - 14) / 2 + index, A_2.Top + (this.F() - 14) / 2, 12, 12);
			A_3.c(rectangle);
			TimeLineFormatStyle timeLineFormatStyle = A_9;
			if (!group.FormatStyle.c())
			{
				timeLineFormatStyle = timeLineFormatStyle.a(group.FormatStyle);
			}
			if (!A_4.FormatStyle.c())
			{
				timeLineFormatStyle = timeLineFormatStyle.a(A_4.FormatStyle);
			}
			TimeLineFormatStyle timeLineFormatStyle2 = timeLineFormatStyle;
			if (A_3.a())
			{
				if (!base.ContainsFocus && this.a != HideSelection.Highlight)
				{
					if (this.a == HideSelection.HighlightInactive)
					{
						timeLineFormatStyle = timeLineFormatStyle.a(this.b);
					}
				}
				else
				{
					timeLineFormatStyle = timeLineFormatStyle.a(this.a);
				}
			}
			Rectangle rectangle2 = new Rectangle(A_2.Left + this.n + 5, A_2.Top, A_2.Width - A_2.Left + 1, this.F());
			Rectangle rectangle3 = rectangle2;
			Pen pen;
			if (A_7)
			{
				if (this.a == null)
				{
					this.a = new JNSY(base.VisualStyle, base.Office2007ColorScheme, base.Office2007CustomColor);
				}
				pen = this.a.a(A_8);
			}
			else if (!timeLineFormatStyle.BackColorGradient.IsEmpty)
			{
				pen = new Pen(ControlPaint.Dark(timeLineFormatStyle.BackColorGradient, 0f));
			}
			else
			{
				pen = new Pen(ControlPaint.Dark(timeLineFormatStyle.BackColor, 0f));
			}
			if (index > 0)
			{
				Rectangle rectangle4 = new Rectangle(base.ClientRectangle.Left, A_2.Top, A_2.Left, this.F());
				if (!A_7)
				{
					Rectangle rectangle5 = rectangle4;
					rectangle5.Width = base.ClientRectangle.Width;
					TimeLineGroup timeLineGroup = (TimeLineGroup)A_3.a().a().Group;
					TimeLineFormatStyle timeLineFormatStyle3 = A_9;
					if (!timeLineGroup.FormatStyle.c())
					{
						timeLineFormatStyle3 = timeLineFormatStyle3.a(timeLineGroup.FormatStyle);
					}
					Brush brush = timeLineFormatStyle3.a(rectangle5);
					if (brush != null)
					{
						A_1.FillRectangle(brush, rectangle4);
					}
					if (timeLineFormatStyle3.BackgroundImage != null)
					{
						this.a(A_1, rectangle5, timeLineFormatStyle3.BackgroundImage, timeLineFormatStyle3.BackgroundImageDrawMode, rectangle4);
					}
					timeLineFormatStyle3.c();
				}
				else
				{
					Rectangle a_ = rectangle4;
					a_.Width = base.ClientRectangle.Width;
					A_1.FillRectangle(this.a.a(a_, A_8), rectangle4);
				}
				for (int i = index - 1; i > 0; i--)
				{
					int num = base.ClientRectangle.Left + i * this.n;
					A_1.DrawLine(pen, num, A_2.Top, num, A_2.Bottom - 1);
				}
			}
			if (A_7 && !A_3.a())
			{
				A_1.FillRectangle(this.a.a(A_2, A_8), A_2);
			}
			else
			{
				Brush brush2 = timeLineFormatStyle.a(A_2);
				if (brush2 != null)
				{
					A_1.FillRectangle(brush2, A_2);
				}
				if (timeLineFormatStyle.BackgroundImage != null)
				{
					this.a(A_1, A_2, timeLineFormatStyle.BackgroundImage, timeLineFormatStyle.BackgroundImageDrawMode, A_10);
				}
			}
			if (A_6 != null)
			{
				A_1.DrawLine(pen, A_2.Left, A_2.Top, A_2.Right, A_2.Top);
			}
			A_1.DrawLine(pen, A_2.Left, A_2.Bottom - 1, A_2.Right, A_2.Bottom - 1);
			if (index > 0)
			{
				A_1.DrawLine(pen, A_2.Left, A_2.Top, A_2.Left, A_2.Bottom - 1);
			}
			if (A_2.Width < 0)
			{
				timeLineFormatStyle.c();
				return;
			}
			if (A_11)
			{
				Image image = this.c(A_4);
				if (image != null)
				{
					Size size = image.Size;
					A_1.DrawImage(image, rectangle3.X, rectangle3.Y + (rectangle3.Height - size.Height) / 2, size.Width, size.Height);
					rectangle2.X += size.Width + 2;
				}
				timeLineFormatStyle.a(this.Font);
				string text = A_4.GroupCaption + A_4.a();
				text = text.Replace(global::a.a("ᑶᑳ"), global::a.a("ᒉ"));
				if (text.Length > 0)
				{
					A_5.a(A_1, text, rectangle2, timeLineFormatStyle.a(this.Font), timeLineFormatStyle.a(this.aj()));
				}
				if (timeLineFormatStyle2.ForeColor.IsEmpty)
				{
					timeLineFormatStyle2.ForeColor = this.aj();
				}
			}
			this.a(A_1, rectangle, this.a, timeLineFormatStyle2, A_8, A_3.c(), false, A_7, A_3.b());
			timeLineFormatStyle.c();
			timeLineFormatStyle2.c();
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x060002E1 RID: 737 RVA: 0x000191EE File Offset: 0x000173EE
		// (set) Token: 0x060002E2 RID: 738 RVA: 0x000191F6 File Offset: 0x000173F6
		[DefaultValue(CalendarWeekRule.FirstDay)]
		[Description("Specifies which rule is used to determine the first calendar week of the year.")]
		[Category("Timescale")]
		public CalendarWeekRule WeekRule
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
					base.Invalidate();
				}
			}
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x060002E3 RID: 739 RVA: 0x0001920E File Offset: 0x0001740E
		// (set) Token: 0x060002E4 RID: 740 RVA: 0x00019216 File Offset: 0x00017416
		[DefaultValue(DayOfWeek.Sunday)]
		[Category("Working Time")]
		[Description("The first day of the week displayed in the DropDownCalendar.")]
		public DayOfWeek FirstDayOfWeek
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

		// Token: 0x060002E5 RID: 741 RVA: 0x00019228 File Offset: 0x00017428
		private new int a(DayOfWeek A_1)
		{
			switch (A_1)
			{
			case DayOfWeek.Monday:
				return 2;
			case DayOfWeek.Tuesday:
				return 3;
			case DayOfWeek.Wednesday:
				return 4;
			case DayOfWeek.Thursday:
				return 5;
			case DayOfWeek.Friday:
				return 6;
			case DayOfWeek.Saturday:
				return 7;
			default:
				return 1;
			}
		}

		// Token: 0x060002E6 RID: 742 RVA: 0x00019268 File Offset: 0x00017468
		private new DayOfWeek a(DayOfWeek A_1)
		{
			if (A_1 <= DayOfWeek.Wednesday)
			{
				switch (A_1)
				{
				case DayOfWeek.Sunday:
					return DayOfWeek.Sunday;
				case DayOfWeek.Monday:
					return DayOfWeek.Monday;
				case DayOfWeek.Sunday | DayOfWeek.Monday:
					break;
				case DayOfWeek.Tuesday:
					return DayOfWeek.Tuesday;
				default:
					if (A_1 == DayOfWeek.Wednesday)
					{
						return DayOfWeek.Wednesday;
					}
					break;
				}
			}
			else
			{
				if (A_1 == DayOfWeek.Thursday)
				{
					return DayOfWeek.Thursday;
				}
				if (A_1 == DayOfWeek.Friday)
				{
					return DayOfWeek.Friday;
				}
				if (A_1 == DayOfWeek.Saturday)
				{
					return DayOfWeek.Saturday;
				}
			}
			return DateTimeFormatInfo.CurrentInfo.FirstDayOfWeek;
		}

		// Token: 0x060002E7 RID: 743 RVA: 0x000192C4 File Offset: 0x000174C4
		private new int b(DayOfWeek A_1)
		{
			if (A_1 <= DayOfWeek.Wednesday)
			{
				switch (A_1)
				{
				case DayOfWeek.Monday:
					return 2;
				case DayOfWeek.Sunday | DayOfWeek.Monday:
					break;
				case DayOfWeek.Tuesday:
					return 3;
				default:
					if (A_1 == DayOfWeek.Wednesday)
					{
						return 4;
					}
					break;
				}
			}
			else
			{
				if (A_1 == DayOfWeek.Thursday)
				{
					return 5;
				}
				if (A_1 == DayOfWeek.Friday)
				{
					return 6;
				}
				if (A_1 == DayOfWeek.Saturday)
				{
					return 7;
				}
			}
			return 1;
		}

		// Token: 0x060002E8 RID: 744 RVA: 0x00019310 File Offset: 0x00017510
		private DateTime c(DateTime A_1)
		{
			int num = this.a(A_1.DayOfWeek);
			int num2 = this.b(this.b);
			int days;
			if (num > num2)
			{
				days = num - num2;
			}
			else if (num == num2)
			{
				days = 0;
			}
			else
			{
				days = 7 - (num2 - num);
			}
			return A_1.Subtract(new TimeSpan(days, 0, 0, 0)).Date;
		}

		// Token: 0x060002E9 RID: 745 RVA: 0x0001936C File Offset: 0x0001756C
		internal new void a(Graphics A_1, Timescale A_2, DateTime A_3, Rectangle A_4, JNSE A_5, TimeLineFormatStyle A_6, bool A_7, bool A_8, float A_9, bool A_10)
		{
			float num = (float)A_4.Left;
			float num2 = 0f;
			DateTime dateTime = A_3;
			DateTime dateTime2 = this.a(A_3, A_2.Interval, A_2.Count);
			Rectangle empty = Rectangle.Empty;
			DateTime dateTime3 = dateTime2;
			string text = this.a(A_2);
			Brush brush = A_6.a(this.aj());
			int num3 = this.b(A_3, false);
			float num4 = 0f;
			do
			{
				switch (A_2.Interval)
				{
				case TimeLineInterval.Year:
					dateTime3 = dateTime2.AddYears(A_2.Count);
					num4 = (float)(31536000 * A_2.Count) / (float)num3 * A_9;
					A_7 = false;
					break;
				case TimeLineInterval.Month:
					dateTime3 = dateTime2.AddMonths(A_2.Count);
					num4 = (float)(2592000 * A_2.Count) / (float)num3 * A_9;
					break;
				case TimeLineInterval.Week:
					dateTime3 = dateTime2.AddDays((double)(7 * A_2.Count));
					num4 = (float)(604800 * A_2.Count) / (float)num3 * A_9;
					break;
				case TimeLineInterval.Day:
					dateTime3 = dateTime2.AddDays((double)A_2.Count);
					num4 = (float)(86400 * A_2.Count) / (float)num3 * A_9;
					break;
				case TimeLineInterval.Hour:
					dateTime3 = dateTime2.AddHours((double)A_2.Count);
					num4 = (float)(3600 * A_2.Count) / (float)num3 * A_9;
					A_7 = false;
					break;
				case TimeLineInterval.Minute:
					dateTime3 = dateTime2.AddMinutes((double)A_2.Count);
					num4 = (float)(60 * A_2.Count) / (float)num3 * A_9;
					A_7 = false;
					break;
				case TimeLineInterval.Second:
					dateTime3 = dateTime2.AddSeconds((double)A_2.Count);
					num4 = (float)A_2.Count / (float)num3 * A_9;
					A_7 = false;
					break;
				}
				float num5 = (float)dateTime3.Subtract(dateTime).TotalSeconds;
				num2 = num + num5 / (float)num3 * A_9;
				string text2 = global::a.a("");
				if (A_7)
				{
					DateTimeFormatInfo currentInfo = DateTimeFormatInfo.CurrentInfo;
					DayOfWeek firstDayOfWeek = JNSAP.a(this.FirstDayOfWeek);
					int weekOfYear = currentInfo.Calendar.GetWeekOfYear(dateTime, this.WeekRule, firstDayOfWeek);
					text2 = string.Concat(new object[]
					{
						this.k,
						global::a.a("ᒉ"),
						weekOfYear,
						global::a.a("ᒣᒉ")
					});
				}
				try
				{
					text2 += dateTime2.ToString(text, Application.CurrentCulture);
				}
				catch
				{
					text2 += text;
				}
				float num6 = A_5.a(A_1, text2, A_2.Font, 0).Width + 1f;
				RectangleF a_;
				if (num6 > num4)
				{
					a_ = new RectangleF(num, (float)A_4.Top, num2 - num, (float)A_4.Height);
					empty = Rectangle.Empty;
				}
				else
				{
					int num7 = this.l;
					if (!A_8)
					{
						num7 = 0;
					}
					if (num + num6 >= num2 - (float)num7)
					{
						num = num2 - num6 - (float)num7;
					}
					a_ = new RectangleF(num, (float)A_4.Top, num6, (float)A_4.Height);
					int num8 = A_4.Height / 2 + 2;
					empty = new Rectangle((int)a_.Right, A_4.Bottom - num8 / 2 - 4, num8, num8);
				}
				DrawTimeLineAreaEventArgs drawTimeLineAreaEventArgs = null;
				if (brush != null)
				{
					if (A_10)
					{
						drawTimeLineAreaEventArgs = new DrawTimeLineAreaEventArgs(A_1, this, OwnerDrawnArea.TopTierInterval, JNSAP.a(a_), null, brush, dateTime2);
					}
					else
					{
						drawTimeLineAreaEventArgs = new DrawTimeLineAreaEventArgs(A_1, this, OwnerDrawnArea.MiddleTierInterval, JNSAP.a(a_), null, brush, dateTime2);
					}
					this.a(drawTimeLineAreaEventArgs);
					if (!drawTimeLineAreaEventArgs.Handled)
					{
						A_5.a(A_1, text2, JNSAP.a(a_), A_2.Font, brush);
					}
				}
				num = num2;
				dateTime = dateTime3;
				dateTime2 = dateTime3;
				if (A_8 && this.h && (drawTimeLineAreaEventArgs == null || !drawTimeLineAreaEventArgs.Handled))
				{
					Color a_2 = A_6.a(this.aj());
					this.a.a(A_1, empty, a_2);
				}
			}
			while ((int)num < A_4.Right);
		}

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x060002EA RID: 746 RVA: 0x00019764 File Offset: 0x00017964
		// (set) Token: 0x060002EB RID: 747 RVA: 0x0001976C File Offset: 0x0001796C
		[Category("Appearance")]
		[Description("Indicates whether lines lines between intervals and rows are drawn.")]
		[DefaultValue(GridLines.None)]
		public GridLines GridLines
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
					base.Invalidate();
				}
			}
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x060002EC RID: 748 RVA: 0x00019784 File Offset: 0x00017984
		// (set) Token: 0x060002ED RID: 749 RVA: 0x0001978C File Offset: 0x0001798C
		[Description("Determines how grid lines are drawn.")]
		[DefaultValue(GridLineStyle.SmallDots)]
		[Category("Appearance")]
		public GridLineStyle GridLineStyle
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(GridLineStyle), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.a != value)
				{
					this.a = value;
					base.Invalidate();
				}
			}
		}

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x060002EE RID: 750 RVA: 0x000197C1 File Offset: 0x000179C1
		// (set) Token: 0x060002EF RID: 751 RVA: 0x000197F0 File Offset: 0x000179F0
		[Description("The color used to draw grid lines.")]
		[Category("Appearance")]
		public Color GridLineColor
		{
			get
			{
				if (!this.b.IsEmpty)
				{
					return this.b;
				}
				if (base.k() != null)
				{
					return base.k().ControlDarkColor;
				}
				return SystemColors.ControlDark;
			}
			set
			{
				if (value.A != 255)
				{
					throw new ArgumentException();
				}
				if (!this.b.Equals(value))
				{
					this.b = value;
					base.Invalidate();
				}
			}
		}

		// Token: 0x060002F0 RID: 752 RVA: 0x0001982C File Offset: 0x00017A2C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetGridLineColor()
		{
			this.GridLineColor = Color.Empty;
		}

		// Token: 0x060002F1 RID: 753 RVA: 0x00019839 File Offset: 0x00017A39
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeGridLineColor()
		{
			return !this.b.IsEmpty;
		}

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x060002F2 RID: 754 RVA: 0x00019849 File Offset: 0x00017A49
		// (set) Token: 0x060002F3 RID: 755 RVA: 0x00019851 File Offset: 0x00017A51
		[Localizable(true)]
		[Category("Timescale")]
		[Description("The text used before the year in the upper header when the Interval property is set to Year.")]
		[DefaultValue("Year")]
		public string YearText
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
					base.Invalidate();
				}
			}
		}

		// Token: 0x060002F4 RID: 756 RVA: 0x00019870 File Offset: 0x00017A70
		private new RectangleF a(Rectangle A_1)
		{
			double num = (this.a(this.b, this.a.Start) - this.a) * (double)this.a + (double)base.ClientRectangle.Left;
			double num2;
			if (this.BottomTier.Interval == TimeLineInterval.Year)
			{
				num2 = (double)((this.SelectedRange.End.Year - this.SelectedRange.Start.Year) * this.a);
				if (this.SelectedRange.End.DayOfYear != this.SelectedRange.Start.DayOfYear)
				{
					num2 += (double)(this.SelectedRange.End.DayOfYear - (this.SelectedRange.Start.DayOfYear - 1)) / (double)DateTimeFormatInfo.CurrentInfo.Calendar.GetDaysInYear(this.SelectedRange.End.Year) * (double)this.a;
				}
			}
			else if (this.BottomTier.Interval == TimeLineInterval.Month)
			{
				num2 = (double)((this.SelectedRange.End.Year - this.SelectedRange.Start.Year) * 12 * this.a);
				num2 += (double)(this.SelectedRange.End.Month - this.SelectedRange.Start.Month) * (double)this.a;
				if (this.SelectedRange.End.Day != this.SelectedRange.Start.Day)
				{
					num2 += (double)(this.SelectedRange.End.Day - (this.SelectedRange.Start.Day - 1)) / (double)DateTime.DaysInMonth(this.SelectedRange.End.Year, this.SelectedRange.End.Month) * (double)this.a;
				}
			}
			else
			{
				num2 = (double)(this.ah() / this.j * this.a);
			}
			return new RectangleF((float)num, (float)A_1.Y, (float)num2, (float)A_1.Height);
		}

		// Token: 0x060002F5 RID: 757 RVA: 0x00019B10 File Offset: 0x00017D10
		internal new void a(Graphics A_1, Timescale A_2, DateTime A_3, Rectangle A_4, Rectangle A_5, bool A_6, bool A_7, bool A_8)
		{
			JNSE jnse = new JNSE(!this.UseCompatibleTextRendering);
			jnse.a(false);
			jnse.b(StringAlignment.Center);
			jnse.a(StringAlignment.Near);
			bool flag = this.b(ThemedArea.UpperTierScale);
			TimeLineFormatStyle timeLineFormatStyle = new TimeLineFormatStyle(this.g, this.D(), this.B(), this.C());
			timeLineFormatStyle = timeLineFormatStyle.a(A_2.FormatStyle);
			Brush brush;
			if (flag)
			{
				Rectangle rect = Rectangle.Intersect(A_5, Rectangle.Ceiling(A_4));
				if (rect.Width == 0 || rect.Height == 0)
				{
					return;
				}
				if (this.a == null)
				{
					this.a = new JNSY(base.VisualStyle, base.Office2007ColorScheme, base.Office2007CustomColor);
				}
				if (JNSAP.a(this.a(ThemedArea.UpperTierScale)))
				{
					brush = new LinearGradientBrush(A_4, this.a.n, this.a.o, 90f);
				}
				else
				{
					brush = new LinearGradientBrush(A_4, JNSAP.a(this.a.f, this.a.d, 0.75f), JNSAP.a(this.a.d, this.a.e, 0.95f), 90f);
				}
				A_1.FillRectangle(brush, rect);
				brush.Dispose();
				brush = null;
			}
			else
			{
				brush = timeLineFormatStyle.a(Rectangle.Ceiling(A_4));
				if (brush != null)
				{
					A_1.FillRectangle(brush, A_4);
				}
				if (timeLineFormatStyle.BackgroundImage != null)
				{
					this.a(A_1, Rectangle.Ceiling(A_4), timeLineFormatStyle.BackgroundImage, timeLineFormatStyle.BackgroundImageDrawMode, A_5);
				}
			}
			if (this.a.Start != DateTime.MinValue && A_2.b())
			{
				TimeLineFormatStyle timeLineFormatStyle2 = null;
				if (!base.ContainsFocus && this.a != HideSelection.Highlight)
				{
					if (this.a == HideSelection.HighlightInactive)
					{
						timeLineFormatStyle2 = timeLineFormatStyle.a(this.b);
					}
				}
				else
				{
					timeLineFormatStyle2 = timeLineFormatStyle.a(this.a);
				}
				RectangleF rectangleF = this.a(A_4);
				if (timeLineFormatStyle2 != null)
				{
					brush = timeLineFormatStyle2.a(Rectangle.Ceiling(rectangleF));
				}
				if (brush != null)
				{
					A_1.FillRectangle(brush, rectangleF);
				}
				if (timeLineFormatStyle2.BackgroundImage != null)
				{
					this.a(A_1, Rectangle.Ceiling(rectangleF), timeLineFormatStyle2.BackgroundImage, timeLineFormatStyle2.BackgroundImageDrawMode, A_5);
				}
				timeLineFormatStyle2.c();
			}
			this.a(A_1, A_2, A_3, A_4, jnse, timeLineFormatStyle, A_6, A_7, (float)this.a, A_8);
			Pen pen;
			if (flag)
			{
				VisualStyle a_ = this.a(ThemedArea.UpperTierScale);
				pen = this.a.a(a_);
			}
			else
			{
				Color color = SystemColors.ControlDark;
				if (base.k() != null)
				{
					color = base.k().ControlDarkColor;
				}
				pen = new Pen(color);
			}
			A_1.DrawLine(pen, A_2.a().Left, A_2.a().Bottom, A_2.a().Right - 1, A_2.a().Bottom);
			pen.Dispose();
			jnse.c();
			timeLineFormatStyle.c();
		}

		// Token: 0x060002F6 RID: 758 RVA: 0x00019E18 File Offset: 0x00018018
		internal new void a(Graphics A_1, DateTime A_2, Rectangle A_3, float A_4, int A_5, Rectangle A_6, bool A_7)
		{
			if (A_3.Height == 0 || A_3.Width == 0)
			{
				return;
			}
			bool flag = this.b(ThemedArea.LowerTierScale);
			TimeLineFormatStyle timeLineFormatStyle = new TimeLineFormatStyle(this.f, this.D(), this.B(), this.C());
			timeLineFormatStyle = timeLineFormatStyle.a(this.BottomTier.FormatStyle);
			TimeLineFormatStyle timeLineFormatStyle2 = null;
			VisualStyle a_ = this.a(ThemedArea.LowerTierScale);
			Brush brush;
			if (flag)
			{
				if (JNSAP.a(a_))
				{
					brush = new SolidBrush(SystemColors.Window);
				}
				else
				{
					brush = new LinearGradientBrush(A_3, JNSAP.a(SystemColors.Window, this.a.d, 0.1f), SystemColors.Window, 90f);
				}
			}
			else
			{
				brush = timeLineFormatStyle.a(A_3);
			}
			if (brush != null)
			{
				A_1.FillRectangle(brush, A_3);
			}
			if (timeLineFormatStyle.BackgroundImage != null)
			{
				this.a(A_1, A_3, timeLineFormatStyle.BackgroundImage, timeLineFormatStyle.BackgroundImageDrawMode, A_6);
			}
			RectangleF rectangleF = RectangleF.Empty;
			if (this.a.Start != DateTime.MinValue && A_7)
			{
				if (!base.ContainsFocus && this.a != HideSelection.Highlight)
				{
					if (this.a == HideSelection.HighlightInactive)
					{
						timeLineFormatStyle2 = timeLineFormatStyle.a(this.b);
					}
				}
				else
				{
					timeLineFormatStyle2 = timeLineFormatStyle.a(this.a);
				}
				rectangleF = this.a(A_3);
				if (timeLineFormatStyle2 != null)
				{
					brush = timeLineFormatStyle2.a(Rectangle.Ceiling(rectangleF));
				}
				if (brush != null)
				{
					A_1.FillRectangle(brush, rectangleF);
				}
				if (timeLineFormatStyle2.BackgroundImage != null)
				{
					this.a(A_1, Rectangle.Ceiling(rectangleF), timeLineFormatStyle2.BackgroundImage, timeLineFormatStyle2.BackgroundImageDrawMode, A_6);
				}
				timeLineFormatStyle2.c();
			}
			JNSE jnse = new JNSE(!this.UseCompatibleTextRendering);
			jnse.b(StringAlignment.Far);
			jnse.a(StringAlignment.Near);
			this.a(A_1, jnse, A_2, A_3, A_4, A_5, flag, timeLineFormatStyle, rectangleF);
			jnse.c();
			if (flag)
			{
				A_1.DrawLine(SystemPens.ControlLightLight, A_3.Left, A_3.Top, A_3.Right - 1, A_3.Top);
			}
			timeLineFormatStyle.c();
		}

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x060002F7 RID: 759 RVA: 0x0001A00D File Offset: 0x0001820D
		// (set) Token: 0x060002F8 RID: 760 RVA: 0x0001A018 File Offset: 0x00018218
		[DefaultValue(100)]
		[Category("Timescale")]
		[Description("Specifies the size (in percentage) of the time slot in the TimeScale. Valid values: 25-1000 (%)")]
		public int IntervalSize
		{
			get
			{
				return this.o;
			}
			set
			{
				if (this.o != value)
				{
					if (value < 25 || value > 1000)
					{
						throw new ArgumentOutOfRangeException(global::a.a("ᒽᓑᓎᒉᒲᓗᓝᓎᓛᓟᓊᓕᒼᓒᓣᓎᒉᓖᓞᓜᓝᒉᓋᓎᒉᓋᓎᓝᓠᓎᓎᓗᒉᒛᒞᒉᓊᓗᓍᒉᒚᒙᒙᒙ"));
					}
					this.o = value;
					this.j();
					this.U();
					this.O();
					this.P();
				}
			}
		}

		// Token: 0x060002F9 RID: 761 RVA: 0x0001A06C File Offset: 0x0001826C
		private new string a(Timescale A_1)
		{
			if (A_1.CustomFormat.Length > 0)
			{
				return A_1.CustomFormat;
			}
			switch (A_1.Interval)
			{
			case TimeLineInterval.Year:
				return global::a.a("ᒐ") + this.YearText + global::a.a("ᒐᒉᓢᓢᓢ");
			case TimeLineInterval.Month:
				return global::a.a("ᒶᒶᒶᒶᒉᓢᓢᓢ");
			case TimeLineInterval.Week:
				return global::a.a("ᒭ");
			case TimeLineInterval.Day:
				return global::a.a("ᓍᓍᓍᒉᒶᒶᒶᒉᓍᓍ");
			case TimeLineInterval.Hour:
				if (this.a == TimeFormat.TwentyFourHours)
				{
					return global::a.a("ᒎᒱ");
				}
				return global::a.a("ᓑᒉᓝᓝ");
			case TimeLineInterval.Minute:
				if (this.a == TimeFormat.TwelveHours)
				{
					return global::a.a("ᒱᒱᒣᓖᓖ");
				}
				return global::a.a("ᓑᒣᓖᓖᒉᓝᓝ");
			case TimeLineInterval.Second:
				if (this.a == TimeFormat.TwelveHours)
				{
					return global::a.a("ᒱᒱᒣᓖᓖᒣᓜᓜ");
				}
				return global::a.a("ᓑᒣᓖᓖᒣᓜᓜᒉᓝᓝ");
			default:
				return global::a.a("");
			}
		}

		// Token: 0x060002FA RID: 762 RVA: 0x0001A164 File Offset: 0x00018364
		private string ao()
		{
			if (this.BottomTier.CustomFormat.Length > 0)
			{
				return this.BottomTier.CustomFormat;
			}
			switch (this.BottomTier.Interval)
			{
			case TimeLineInterval.Year:
				return global::a.a("ᓢᓢᓢ");
			case TimeLineInterval.Month:
				return global::a.a("ᒶᒶᒶᒶ");
			case TimeLineInterval.Week:
				return global::a.a("ᓍ");
			case TimeLineInterval.Day:
				return global::a.a("ᓀᒉᓍᓍ");
			case TimeLineInterval.Hour:
				if (this.a == TimeFormat.TwentyFourHours)
				{
					return global::a.a("ᒎᒱ");
				}
				return global::a.a("ᓑᒉᓝᓝ");
			case TimeLineInterval.Minute:
				return global::a.a("ᓖᓖ");
			case TimeLineInterval.Second:
				return global::a.a("ᓜᓜ");
			default:
				return global::a.a("");
			}
		}

		// Token: 0x060002FB RID: 763 RVA: 0x0001A22C File Offset: 0x0001842C
		internal new void a(Graphics A_1, JNSE A_2, DateTime A_3, Rectangle A_4, float A_5, int A_6, bool A_7, TimeLineFormatStyle A_8, RectangleF A_9)
		{
			DateTimeFormatInfo currentInfo = DateTimeFormatInfo.CurrentInfo;
			RectangleF rectangleF = new RectangleF(A_5, (float)A_4.Top + 2f, (float)A_6, (float)A_4.Height - 10f);
			int num = (int)A_5;
			Font font = this.BottomTier.Font;
			int count = this.BottomTier.Count;
			Pen pen = null;
			VisualStyle a_ = this.a(ThemedArea.LowerTierScale);
			if (A_7)
			{
				pen = this.a.a(a_);
			}
			else
			{
				pen = new Pen(A_8.a(this.aj()));
			}
			float num2 = rectangleF.Bottom - 1f;
			string text = global::a.a("");
			string text2 = this.ao();
			DateTime dateTime = this.a(A_3, this.BottomTier.Interval, this.BottomTier.Count);
			bool flag = this.w && this.BottomTier.Interval == TimeLineInterval.Week;
			while ((double)num < (double)A_4.Right)
			{
				if (text2 == global::a.a("ᓀ"))
				{
					text = currentInfo.GetAbbreviatedDayName(dateTime.DayOfWeek);
				}
				else
				{
					try
					{
						text = dateTime.ToString(text2, currentInfo);
					}
					catch
					{
						text = text2;
					}
					if (text2.IndexOf(global::a.a("ᓀ"), 0) >= 0)
					{
						string abbreviatedDayName = currentInfo.GetAbbreviatedDayName(dateTime.DayOfWeek);
						text = text.Replace(global::a.a("ᓀ"), abbreviatedDayName);
					}
				}
				if (flag)
				{
					DayOfWeek dayOfWeek = JNSAP.a(this.FirstDayOfWeek);
					DateTime time = JNSAP.a(dateTime, dayOfWeek);
					int weekOfYear = currentInfo.Calendar.GetWeekOfYear(time, this.WeekRule, dayOfWeek);
					text = string.Concat(new object[]
					{
						this.k,
						global::a.a("ᒉ"),
						weekOfYear,
						global::a.a("ᒣᒉ"),
						text
					});
				}
				TimeLineFormatStyle timeLineFormatStyle = new TimeLineFormatStyle(A_8);
				if (!A_9.IsEmpty && A_9.Contains(rectangleF))
				{
					if (!base.ContainsFocus && this.a != HideSelection.Highlight)
					{
						if (this.a == HideSelection.HighlightInactive)
						{
							timeLineFormatStyle = timeLineFormatStyle.a(this.b);
						}
					}
					else
					{
						timeLineFormatStyle = timeLineFormatStyle.a(this.a);
					}
				}
				Brush brush = timeLineFormatStyle.a(this.aj());
				DrawTimeLineAreaEventArgs drawTimeLineAreaEventArgs = new DrawTimeLineAreaEventArgs(A_1, this, OwnerDrawnArea.BottomTierInterval, JNSAP.a(rectangleF), null, brush, dateTime);
				this.a(drawTimeLineAreaEventArgs);
				if (!drawTimeLineAreaEventArgs.Handled)
				{
					A_2.a(A_1, text, JNSAP.a(rectangleF), font, brush);
				}
				A_1.DrawLine(pen, (float)num, num2 + 2f, (float)num, num2 + 8f);
				if (this.BottomTier.Interval == TimeLineInterval.Month)
				{
					dateTime = dateTime.AddMonths(this.BottomTier.Count);
				}
				else if (this.BottomTier.Interval == TimeLineInterval.Year)
				{
					dateTime = dateTime.AddYears(this.BottomTier.Count);
				}
				else
				{
					dateTime = dateTime.AddSeconds((double)this.j);
				}
				num += A_6;
				rectangleF.X = (float)num;
				timeLineFormatStyle.c();
			}
			A_1.DrawLine(pen, A_4.Left, A_4.Bottom - 1, A_4.Right - 1, A_4.Bottom - 1);
		}

		// Token: 0x060002FC RID: 764 RVA: 0x0001A578 File Offset: 0x00018778
		private new void a(Graphics A_1)
		{
			DateTime now = DateTime.Now;
			if (this.FirstDate < now && this.LastDate > now)
			{
				double num = this.a(this.b, now);
				float num2 = (float)base.ClientRectangle.Left + (float)((num - this.a) * (double)this.a);
				Color color = Color.FromArgb(239, 226, 188);
				Color color2 = Color.FromArgb(248, 206, 106);
				Color.FromArgb(187, 85, 3);
				Rectangle rect = new Rectangle((int)num2 - 2, base.ClientRectangle.Top, 5, base.ClientRectangle.Height);
				Brush brush = new LinearGradientBrush(rect, color, color2, 0f);
				A_1.FillRectangle(brush, rect);
				brush.Dispose();
			}
		}

		// Token: 0x060002FD RID: 765 RVA: 0x0001A664 File Offset: 0x00018864
		internal new void a(Graphics A_1, Rectangle A_2, DateTime A_3, int A_4, int A_5)
		{
			long num = DateTime.Now.Ticks;
			DateTime start = this.a(A_3, this.BottomTier.Interval, this.BottomTier.Count);
			int i = A_5;
			int num2 = this.j;
			int bottom = A_2.Bottom;
			if (this.Groups.Count > 0 && this.a != null && this.a.Count > 0)
			{
				JNSAG jnsag = (JNSAG)this.a[this.a.Count - 1];
				if (jnsag.a().Bottom < bottom)
				{
					bottom = jnsag.a().Bottom;
				}
			}
			while (i < A_2.Right)
			{
				DateTime dateTime;
				if (this.BottomTier.Interval == TimeLineInterval.Year)
				{
					dateTime = start.AddYears(this.BottomTier.Count);
				}
				else if (this.BottomTier.Interval == TimeLineInterval.Month)
				{
					dateTime = start.AddMonths(this.BottomTier.Count);
				}
				else
				{
					dateTime = start.AddSeconds((double)num2);
				}
				DateRange a_ = new DateRange(start, dateTime);
				TimeLineFormatStyle a_2 = new TimeLineFormatStyle(this.WorkingTimeFormatStyle);
				TimeLineFormatStyle a_3 = new TimeLineFormatStyle(this.BackgroundFormatStyle);
				TimeLineFormatStyle timeLineFormatStyle = this.a(a_, a_3, a_2);
				Rectangle rectangle = new Rectangle(i, base.g() + A_2.Top, A_4, bottom - base.g());
				Brush brush = timeLineFormatStyle.a(rectangle);
				if (brush != null)
				{
					A_1.FillRectangle(brush, rectangle);
					timeLineFormatStyle.c();
				}
				if (timeLineFormatStyle.BackgroundImage != null)
				{
					this.a(A_1, Rectangle.Ceiling(rectangle), timeLineFormatStyle.BackgroundImage, timeLineFormatStyle.BackgroundImageDrawMode, rectangle);
				}
				i += A_4;
				start = dateTime;
			}
			num = DateTime.Now.Ticks - num;
		}

		// Token: 0x060002FE RID: 766 RVA: 0x0001A844 File Offset: 0x00018A44
		public bool IsWorkingTime(DateTime startTime, DateTime endTime)
		{
			TimeSpan timeSpan = endTime.Subtract(startTime);
			TimeLineHourRangeCollection a_;
			if (endTime.Date == endTime)
			{
				a_ = this.WorkingHourSchema.a(new DateRange(startTime.Date, endTime.Date));
			}
			else
			{
				a_ = this.WorkingHourSchema.a(new DateRange(startTime.Date, endTime.Date.AddDays(1.0)));
			}
			TimeSpan timeSpan2 = new TimeSpan(0, 0, this.b(startTime, false));
			DateTime a_2 = startTime;
			double num = timeSpan.TotalSeconds;
			while (num > 0.0)
			{
				if (!this.a(a_, a_2, timeSpan2))
				{
					return false;
				}
				num -= timeSpan2.TotalSeconds;
				a_2 = a_2.Add(timeSpan2);
			}
			return true;
		}

		// Token: 0x060002FF RID: 767 RVA: 0x0001A90C File Offset: 0x00018B0C
		internal new bool a(TimeLineHourRangeCollection A_1, DateTime A_2, TimeSpan A_3)
		{
			DateRange a_ = new DateRange(A_2, A_2.Add(A_3));
			if (A_1 != null)
			{
				foreach (object obj in A_1)
				{
					TimeLineHourRange timeLineHourRange = (TimeLineHourRange)obj;
					if (JNSAP.a(a_, timeLineHourRange.DayOfWeek, timeLineHourRange))
					{
						return timeLineHourRange.IsWorkingTime;
					}
				}
			}
			return A_2 >= A_2.Date.Add(this.a) && A_2.Add(A_3) <= A_2.Date.Add(this.b) && (JNSAP.a(A_2.DayOfWeek) & this.a) != (DayOfWeek)0;
		}

		// Token: 0x06000300 RID: 768 RVA: 0x0001A9E4 File Offset: 0x00018BE4
		internal new bool a(TimeLineHourRange A_1, DateTime A_2, TimeSpan A_3)
		{
			if (A_1 != null)
			{
				return A_1.IsWorkingTime;
			}
			DateRange dateRange = new DateRange(A_2, A_2.Add(A_3));
			DayOfWeek dayOfWeek = JNSAP.a(dateRange.Start.DayOfWeek);
			if ((this.a & dayOfWeek) != (DayOfWeek)0)
			{
				if (dateRange.End.Subtract(dateRange.Start).TotalDays >= 1.0)
				{
					return true;
				}
				TimeSpan timeOfDay = dateRange.End.TimeOfDay;
				if (timeOfDay == TimeSpan.Zero && dateRange.End.Date > dateRange.Start.Date)
				{
					timeOfDay = new TimeSpan(1, 0, 0, 0);
				}
				if (dateRange.Start.TimeOfDay >= this.a && timeOfDay <= this.b)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000301 RID: 769 RVA: 0x0001AAD8 File Offset: 0x00018CD8
		internal new Brush b(DrawTimeLineAreaEventArgs A_1)
		{
			TimeLineFormatStyle timeLineFormatStyle = this.d(A_1);
			if (timeLineFormatStyle != null)
			{
				return timeLineFormatStyle.a(this.aj());
			}
			return null;
		}

		// Token: 0x06000302 RID: 770 RVA: 0x0001AB00 File Offset: 0x00018D00
		internal Brush c(DrawTimeLineAreaEventArgs A_1)
		{
			TimeLineFormatStyle timeLineFormatStyle = this.d(A_1);
			if (timeLineFormatStyle != null)
			{
				return timeLineFormatStyle.a(A_1.Bounds);
			}
			return null;
		}

		// Token: 0x06000303 RID: 771 RVA: 0x0001AB28 File Offset: 0x00018D28
		internal TimeLineFormatStyle d(DrawTimeLineAreaEventArgs A_1)
		{
			TimeLineFormatStyle timeLineFormatStyle = null;
			OwnerDrawnArea ownerDrawnArea = A_1.OwnerDrawnArea;
			switch (ownerDrawnArea)
			{
			case OwnerDrawnArea.ControlBackground:
				timeLineFormatStyle = new TimeLineFormatStyle(this.d);
				if (timeLineFormatStyle.BackColor.IsEmpty)
				{
					timeLineFormatStyle.BackColor = this.ak();
				}
				break;
			case OwnerDrawnArea.GroupRow:
			{
				TimeLineGroupRow groupRow = A_1.GroupRow;
				timeLineFormatStyle = new TimeLineFormatStyle(this.k, this.D(), this.B(), this.C());
				if (groupRow != null)
				{
					if (!groupRow.Group.FormatStyle.c())
					{
						timeLineFormatStyle = timeLineFormatStyle.a(groupRow.Group.FormatStyle);
					}
					if (!groupRow.FormatStyle.c())
					{
						timeLineFormatStyle = timeLineFormatStyle.a(groupRow.FormatStyle);
					}
				}
				break;
			}
			case OwnerDrawnArea.ControlBackground | OwnerDrawnArea.GroupRow:
				break;
			case OwnerDrawnArea.RowHeader:
			{
				TimeLineGroupRow groupRow2 = A_1.GroupRow;
				timeLineFormatStyle = new TimeLineFormatStyle(this.j, this.D(), this.B(), this.C());
				if (groupRow2 != null)
				{
					if (!groupRow2.Group.FormatStyle.c())
					{
						timeLineFormatStyle = timeLineFormatStyle.a(groupRow2.Group.FormatStyle);
					}
					if (!groupRow2.FormatStyle.c())
					{
						timeLineFormatStyle = timeLineFormatStyle.a(groupRow2.FormatStyle);
					}
				}
				break;
			}
			default:
				if (ownerDrawnArea != OwnerDrawnArea.Items)
				{
					if (ownerDrawnArea != OwnerDrawnArea.MiddleTierInterval)
					{
					}
				}
				else
				{
					TimeLineItem item = A_1.Item;
					if (item != null)
					{
						timeLineFormatStyle = new TimeLineFormatStyle(this.c, this.D(), this.B(), this.C());
						foreach (object obj in this.a)
						{
							TimeLineFormatCondition timeLineFormatCondition = (TimeLineFormatCondition)obj;
							if (timeLineFormatCondition.Enabled && timeLineFormatCondition.EvaluateItem(item) && timeLineFormatCondition.AllowMerge)
							{
								timeLineFormatStyle = timeLineFormatStyle.a(timeLineFormatCondition.FormatStyle);
							}
						}
						if (item.FormatStyle != null && !item.FormatStyle.c())
						{
							timeLineFormatStyle = timeLineFormatStyle.a(item.FormatStyle);
						}
					}
				}
				break;
			}
			return timeLineFormatStyle;
		}

		// Token: 0x06000304 RID: 772 RVA: 0x0001AD48 File Offset: 0x00018F48
		internal new void a(DrawTimeLineAreaEventArgs A_1, object A_2)
		{
			OwnerDrawnArea ownerDrawnArea = A_1.OwnerDrawnArea;
			switch (ownerDrawnArea)
			{
			case OwnerDrawnArea.ControlBackground:
				this.a(A_1.Graphics, A_1.Bounds, this.BackgroundImage, A_1.Bounds);
				return;
			case OwnerDrawnArea.GroupRow:
			{
				JNSAG jnsag = A_2 as JNSAG;
				if (jnsag != null)
				{
					VisualStyle a_ = this.a(ThemedArea.GroupRows);
					bool a_2 = this.b(ThemedArea.GroupRows);
					TimeLineFormatStyle a_3 = new TimeLineFormatStyle(this.k, this.D(), this.B(), this.C());
					TimeLineGroupRow a_4 = this.c(jnsag.a());
					this.a(A_1.Graphics, A_1.Bounds, jnsag, a_4, null, A_1.a(), a_2, a_, a_3, A_1.Bounds, false);
					return;
				}
				break;
			}
			case OwnerDrawnArea.ControlBackground | OwnerDrawnArea.GroupRow:
				break;
			case OwnerDrawnArea.RowHeader:
			{
				JNSAG jnsag2 = A_2 as JNSAG;
				if (jnsag2 != null)
				{
					bool flag = this.b(ThemedArea.RowHeader);
					TimeLineFormatStyle timeLineFormatStyle = new TimeLineFormatStyle(this.j, this.D(), this.B(), this.C());
					VisualStyle a_5 = this.a(ThemedArea.RowHeader);
					this.a(A_1.Graphics, base.g() + base.ClientRectangle.Top + 1, jnsag2, jnsag2.a(), A_1.a(), null, flag, a_5, timeLineFormatStyle, A_1.Bounds, false);
					this.a(A_1.Graphics, base.ClientRectangle, jnsag2, jnsag2.a().Top, jnsag2.c(), flag, timeLineFormatStyle, false);
				}
				break;
			}
			default:
			{
				if (ownerDrawnArea != OwnerDrawnArea.Items)
				{
					return;
				}
				TimeLineItem item = A_1.Item;
				if (item != null)
				{
					TimeLineFormatStyle timeLineFormatStyle2 = new TimeLineFormatStyle(this.c, this.D(), this.B(), this.C());
					TimeLineFormatStyle timeLineFormatStyle3 = new TimeLineFormatStyle(this.h, this.D(), this.B(), this.C());
					TimeLineFormatStyle timeLineFormatStyle4 = new TimeLineFormatStyle(this.i, this.D(), this.B(), this.C());
					TimeLineFormatStyle timeLineFormatStyle5 = timeLineFormatStyle2;
					TimeLineFormatStyle timeLineFormatStyle6 = timeLineFormatStyle3;
					TimeLineFormatStyle timeLineFormatStyle7 = timeLineFormatStyle4;
					foreach (object obj in this.a)
					{
						TimeLineFormatCondition timeLineFormatCondition = (TimeLineFormatCondition)obj;
						if (timeLineFormatCondition.Enabled && timeLineFormatCondition.EvaluateItem(item))
						{
							if (timeLineFormatCondition.AllowMerge)
							{
								timeLineFormatStyle5 = timeLineFormatStyle5.a(timeLineFormatCondition.FormatStyle);
								timeLineFormatStyle6 = timeLineFormatStyle6.a(timeLineFormatCondition.ItemsBarFormatStyle);
								timeLineFormatStyle7 = timeLineFormatStyle7.a(timeLineFormatCondition.ItemsEstimatedBarFormatStyle);
							}
							else
							{
								timeLineFormatStyle5 = timeLineFormatStyle2.a(timeLineFormatCondition.FormatStyle);
								timeLineFormatStyle6 = timeLineFormatStyle3.a(timeLineFormatCondition.ItemsBarFormatStyle);
								timeLineFormatStyle7 = timeLineFormatStyle4.a(timeLineFormatCondition.ItemsEstimatedBarFormatStyle);
							}
						}
					}
					if (!item.FormatStyle.c())
					{
						timeLineFormatStyle5 = timeLineFormatStyle5.a(item.FormatStyle);
					}
					if (!item.ItemBarFomatStyle.c())
					{
						timeLineFormatStyle6 = timeLineFormatStyle6.a(item.ItemBarFomatStyle);
					}
					if (!item.ItemEstimatedBarFormatStyle.c())
					{
						timeLineFormatStyle7 = timeLineFormatStyle7.a(item.ItemEstimatedBarFormatStyle);
					}
					this.a(A_1.Graphics, item, timeLineFormatStyle5, timeLineFormatStyle6, timeLineFormatStyle7, A_1.Bounds, true);
					timeLineFormatStyle5.c();
					timeLineFormatStyle7.c();
					timeLineFormatStyle6.c();
					return;
				}
				break;
			}
			}
		}

		// Token: 0x06000305 RID: 773 RVA: 0x0001B08C File Offset: 0x0001928C
		internal new void a(Graphics A_1, Rectangle A_2, Image A_3, Rectangle A_4)
		{
			Rectangle rectangle = Rectangle.Intersect(A_4, A_2);
			if (rectangle.Width == 0 || rectangle.Height == 0)
			{
				return;
			}
			TimeLineFormatStyle timeLineFormatStyle = new TimeLineFormatStyle(this.d);
			if (timeLineFormatStyle.BackColor.IsEmpty)
			{
				timeLineFormatStyle.BackColor = this.ak();
			}
			Brush brush = timeLineFormatStyle.a(rectangle);
			if (brush != null)
			{
				A_1.FillRectangle(brush, rectangle);
			}
			rectangle = Rectangle.Intersect(A_4, A_2);
			timeLineFormatStyle.c();
			if (this.BackgroundImage != null)
			{
				this.a(A_1, A_2, this.BackgroundImage, this.a, A_4);
			}
			if (this.WatermarkImage != null)
			{
				this.a.a(A_1, A_2);
			}
		}

		// Token: 0x06000306 RID: 774 RVA: 0x0001B134 File Offset: 0x00019334
		internal new void a(Graphics A_1, Rectangle A_2, Image A_3, BackgroundImageDrawMode A_4, Rectangle A_5)
		{
			Rectangle rectangle = Rectangle.Intersect(A_5, A_2);
			if (rectangle.Width == 0 || rectangle.Height == 0)
			{
				return;
			}
			if (A_4 == BackgroundImageDrawMode.Empty)
			{
				A_4 = this.a;
			}
			if (A_3 != null)
			{
				switch (A_4)
				{
				case BackgroundImageDrawMode.Empty:
				case BackgroundImageDrawMode.Stretch:
					A_1.DrawImage(A_3, A_2, new Rectangle(0, 0, A_3.Width, A_3.Height), GraphicsUnit.Pixel);
					return;
				case BackgroundImageDrawMode.Tile:
				{
					Brush brush = new TextureBrush(A_3, WrapMode.Tile);
					A_1.FillRectangle(brush, A_2);
					brush.Dispose();
					return;
				}
				case BackgroundImageDrawMode.Center:
				{
					Region region = new Region(A_2);
					Region clip = A_1.Clip;
					A_1.Clip = region;
					int num = A_2.X + (A_2.Width - A_3.Width) / 2;
					int num2 = A_2.Y + (A_2.Height - A_3.Height) / 2;
					A_1.DrawImage(A_3, new Rectangle(num, num2, A_3.Width, A_3.Height), new Rectangle(0, 0, A_3.Width, A_3.Height), GraphicsUnit.Pixel);
					A_1.Clip = clip;
					region.Dispose();
					break;
				}
				default:
					return;
				}
			}
		}

		// Token: 0x06000307 RID: 775 RVA: 0x0001B248 File Offset: 0x00019448
		private new void a(Graphics A_1, Image A_2, Rectangle A_3, Rectangle A_4)
		{
			int i = A_3.X;
			for (int j = A_3.Y; j < A_3.Bottom; j += A_2.Height)
			{
				while (i < A_3.Right)
				{
					Rectangle destRect = new Rectangle(i, j, A_2.Width, A_2.Height);
					A_1.DrawImage(A_2, destRect, 0, 0, A_2.Width, A_2.Height, GraphicsUnit.Pixel);
					i += A_2.Width;
				}
				i = A_3.X;
			}
		}

		// Token: 0x06000308 RID: 776 RVA: 0x0001B2C4 File Offset: 0x000194C4
		private new void b(Graphics A_1, Image A_2, Rectangle A_3, Rectangle A_4)
		{
			int num = A_3.X + (A_3.Width - A_2.Width) / 2;
			int num2 = A_3.Y + (A_3.Height - A_2.Height) / 2;
			A_1.DrawImage(A_2, new Rectangle(num, num2, A_2.Width, A_2.Height), 0, 0, A_2.Width, A_2.Height, GraphicsUnit.Pixel);
		}

		// Token: 0x06000309 RID: 777 RVA: 0x0001B32C File Offset: 0x0001952C
		private void c(Graphics A_1, Image A_2, Rectangle A_3, Rectangle A_4)
		{
			A_1.DrawImage(A_2, A_3, 0, 0, A_2.Width, A_2.Height, GraphicsUnit.Pixel);
		}

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x0600030A RID: 778 RVA: 0x0001B345 File Offset: 0x00019545
		[Category("Appearance")]
		[TypeConverter(typeof(ExpandableObjectConverter))]
		[Description("Indicates how to draw a watermark image in the background.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public TimeLineWatermarkImage WatermarkImage
		{
			get
			{
				if (this.a == null)
				{
					this.a = new TimeLineWatermarkImage(this);
				}
				return this.a;
			}
		}

		// Token: 0x0600030B RID: 779 RVA: 0x0001B361 File Offset: 0x00019561
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeWatermarkImage()
		{
			return this.a != null && this.a.ShouldSerialize();
		}

		// Token: 0x0600030C RID: 780 RVA: 0x0001B378 File Offset: 0x00019578
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetWatermarkImage()
		{
			this.WatermarkImage.Reset();
		}

		// Token: 0x0600030D RID: 781 RVA: 0x0001B388 File Offset: 0x00019588
		internal bool m(TimeLineItem A_1)
		{
			ItemCancelEventArgs itemCancelEventArgs = new ItemCancelEventArgs(A_1);
			this.OnEditingItem(itemCancelEventArgs);
			return !itemCancelEventArgs.Cancel;
		}

		// Token: 0x0600030E RID: 782 RVA: 0x0001B3AC File Offset: 0x000195AC
		internal void n(TimeLineItem A_1)
		{
			ItemEventArgs itemEventArgs = new ItemEventArgs(A_1);
			this.OnItemEdited(itemEventArgs);
		}

		// Token: 0x0600030F RID: 783 RVA: 0x0001B3C7 File Offset: 0x000195C7
		private FocusZone ap()
		{
			return this.a;
		}

		// Token: 0x06000310 RID: 784 RVA: 0x0001B3D0 File Offset: 0x000195D0
		private new void b(FocusZone A_1)
		{
			if (this.a != A_1)
			{
				switch (this.a)
				{
				case FocusZone.TopTierScale:
					this.TopTier.a(false);
					break;
				case FocusZone.BottomTierScale:
					this.BottomTier.a(false);
					break;
				case FocusZone.MiddleTierScale:
					this.MiddleTier.a(false);
					break;
				case FocusZone.Items:
					this.f = null;
					this.c = null;
					break;
				}
				this.a = A_1;
				switch (this.a)
				{
				case FocusZone.TopTierScale:
					this.TopTier.a(true);
					break;
				case FocusZone.BottomTierScale:
					this.BottomTier.a(true);
					return;
				case FocusZone.MiddleTierScale:
					this.MiddleTier.a(true);
					return;
				default:
					return;
				}
			}
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x06000311 RID: 785 RVA: 0x0001B487 File Offset: 0x00019687
		// (set) Token: 0x06000312 RID: 786 RVA: 0x0001B48F File Offset: 0x0001968F
		[Description("Indicates whether the Tab key is handled by the control to select items.")]
		[DefaultValue(true)]
		[Category("Behavior")]
		public bool AcceptsTab
		{
			get
			{
				return this.J;
			}
			set
			{
				this.J = value;
			}
		}

		// Token: 0x06000313 RID: 787 RVA: 0x0001B498 File Offset: 0x00019698
		internal new int f(int A_1)
		{
			if (this.Groups.Count > 0)
			{
				int num = A_1 + this.n * (this.Groups.Count - 1) + 1;
				if (this.ShowLastGroupAsRowHeader)
				{
					num += this.RowHeaderWidth;
				}
				return num;
			}
			return A_1;
		}

		// Token: 0x06000314 RID: 788 RVA: 0x0001B4E0 File Offset: 0x000196E0
		private void e(object A_1, EventArgs A_2)
		{
			if (this.e != null)
			{
				this.aq();
				if (this.AllowEdit)
				{
					if (this.m(this.e))
					{
						this.a = new JNSU(this, this.e, this.b);
						base.Controls.Add(this.a);
						Rectangle bounds = JNSAP.a(this.e.a);
						int num = this.f(base.ClientRectangle.Left);
						if (bounds.X < num)
						{
							int num2 = num - bounds.X;
							this.a.a = false;
							bounds.Width -= num2;
							bounds.X = num;
						}
						if (bounds.Right > base.ClientRectangle.Right)
						{
							int num3 = bounds.Right - base.ClientRectangle.Right;
							this.a.b = false;
							bounds.Width -= num3;
						}
						this.a.Bounds = bounds;
						return;
					}
					base.Invalidate();
					return;
				}
			}
			else if (this.d != null)
			{
				this.d.a(!this.d.a());
				base.Invalidate(JNSAP.a(this.d.a));
				this.p++;
				if (this.p > 4)
				{
					this.aq();
				}
			}
		}

		// Token: 0x06000315 RID: 789 RVA: 0x0001B654 File Offset: 0x00019854
		private void aq()
		{
			if (this.b != null && this.b.Enabled)
			{
				this.b.Stop();
				this.b.Interval = SystemInformation.DoubleClickTime;
			}
			this.i(null);
		}

		// Token: 0x06000316 RID: 790 RVA: 0x0001B68D File Offset: 0x0001988D
		internal JNSK ar()
		{
			return (JNSK)this.a.RootTable;
		}

		// Token: 0x06000317 RID: 791 RVA: 0x0001B6A0 File Offset: 0x000198A0
		internal void d(JanusRow A_1)
		{
			JNSG jnsg = (JNSG)A_1.Tag;
			if (jnsg.a == null)
			{
				if (this.a != null)
				{
					this.a.a = (A_1 as DataHolderRow);
					jnsg.a = this.a;
					return;
				}
				jnsg.a = new TimeLineItem(A_1 as DataHolderRow);
				jnsg.a.a = this.a;
				this.OnItemRead(new ItemEventArgs(jnsg.a));
			}
		}

		// Token: 0x06000318 RID: 792 RVA: 0x0001B71A File Offset: 0x0001991A
		IJanusCondition ISupportFilterEditor.CreateCondition()
		{
			return new TimeLineFilterCondition();
		}

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x06000319 RID: 793 RVA: 0x0001B721 File Offset: 0x00019921
		IJanusTable ISupportFilterEditor.RootTable
		{
			get
			{
				return this.ar();
			}
		}

		// Token: 0x1400001E RID: 30
		// (add) Token: 0x0600031A RID: 794 RVA: 0x0001B729 File Offset: 0x00019929
		// (remove) Token: 0x0600031B RID: 795 RVA: 0x0001B73C File Offset: 0x0001993C
		event EventHandler ISupportFilterEditor.RootTableChanged
		{
			add
			{
				base.Events.AddHandler(TimeLine.u, value);
			}
			remove
			{
				base.Events.RemoveHandler(TimeLine.u, value);
			}
		}

		// Token: 0x04000040 RID: 64
		private new const string _Deleted;

		// Token: 0x04000041 RID: 65
		private const string $FD$362;

		// Token: 0x04000042 RID: 66
		private const string $FD$363;

		// Token: 0x04000043 RID: 67
		private const string $FD$364;

		// Token: 0x04000044 RID: 68
		private const string $FD$365;

		// Token: 0x04000045 RID: 69
		private const string $FD$366;

		// Token: 0x04000046 RID: 70
		private new Timer a;

		// Token: 0x04000047 RID: 71
		private new JNSL a;

		// Token: 0x04000048 RID: 72
		private new Timer b;

		// Token: 0x04000049 RID: 73
		private new IContainer a;

		// Token: 0x0400004A RID: 74
		private new Calendar a;

		// Token: 0x0400004B RID: 75
		private new TimeLineLicenseProvider.a a;

		// Token: 0x0400004C RID: 76
		private new static readonly object a = new object();

		// Token: 0x0400004D RID: 77
		private new static bool a;

		// Token: 0x0400004E RID: 78
		private new bool b = true;

		// Token: 0x0400004F RID: 79
		private new JanusApplicationSettings a;

		// Token: 0x04000050 RID: 80
		private new bool c;

		// Token: 0x04000051 RID: 81
		private new string a;

		// Token: 0x04000052 RID: 82
		private new ContextMenu a;

		// Token: 0x04000053 RID: 83
		private new static readonly object b = new object();

		// Token: 0x04000054 RID: 84
		private new static readonly object c = new object();

		// Token: 0x04000055 RID: 85
		private bool d;

		// Token: 0x04000056 RID: 86
		private bool e;

		// Token: 0x04000057 RID: 87
		private new DateTime a;

		// Token: 0x04000058 RID: 88
		private new int a = 84;

		// Token: 0x04000059 RID: 89
		private new bool f = true;

		// Token: 0x0400005A RID: 90
		private bool g = true;

		// Token: 0x0400005B RID: 91
		private new AllowItemDrag a = AllowItemDrag.All;

		// Token: 0x0400005C RID: 92
		private new bool h = true;

		// Token: 0x0400005D RID: 93
		private object d;

		// Token: 0x0400005E RID: 94
		internal bool i;

		// Token: 0x0400005F RID: 95
		private bool j;

		// Token: 0x04000060 RID: 96
		private new TimeLineLayout a;

		// Token: 0x04000061 RID: 97
		private new TimeLineLayout b;

		// Token: 0x04000062 RID: 98
		private new TimeLineLayoutCollection a;

		// Token: 0x04000063 RID: 99
		private bool k = true;

		// Token: 0x04000064 RID: 100
		private bool l = true;

		// Token: 0x04000065 RID: 101
		private new bool m;

		// Token: 0x04000066 RID: 102
		private bool n;

		// Token: 0x04000067 RID: 103
		private new ItemSizeMode a = ItemSizeMode.TextBased;

		// Token: 0x04000068 RID: 104
		private bool o = true;

		// Token: 0x04000069 RID: 105
		private new BindingMemberInfo a;

		// Token: 0x0400006A RID: 106
		private object e;

		// Token: 0x0400006B RID: 107
		private new string b;

		// Token: 0x0400006C RID: 108
		private new BindingContext a;

		// Token: 0x0400006D RID: 109
		private new CurrencyManager a;

		// Token: 0x0400006E RID: 110
		private bool p = true;

		// Token: 0x0400006F RID: 111
		private new int b = 120;

		// Token: 0x04000070 RID: 112
		private new GroupMode a;

		// Token: 0x04000071 RID: 113
		private bool q;

		// Token: 0x04000072 RID: 114
		private new static readonly object f = new object();

		// Token: 0x04000073 RID: 115
		private static readonly object g = new object();

		// Token: 0x04000074 RID: 116
		private new static readonly object h = new object();

		// Token: 0x04000075 RID: 117
		private static readonly object i = new object();

		// Token: 0x04000076 RID: 118
		private static readonly object j = new object();

		// Token: 0x04000077 RID: 119
		private static readonly object k = new object();

		// Token: 0x04000078 RID: 120
		private static readonly object l = new object();

		// Token: 0x04000079 RID: 121
		private new static readonly object m = new object();

		// Token: 0x0400007A RID: 122
		private static readonly object n = new object();

		// Token: 0x0400007B RID: 123
		private static readonly object o = new object();

		// Token: 0x0400007C RID: 124
		private static readonly object p = new object();

		// Token: 0x0400007D RID: 125
		private static readonly object q = new object();

		// Token: 0x0400007E RID: 126
		private static readonly object r = new object();

		// Token: 0x0400007F RID: 127
		private static readonly object s = new object();

		// Token: 0x04000080 RID: 128
		private static readonly object t = new object();

		// Token: 0x04000081 RID: 129
		private static readonly object u = new object();

		// Token: 0x04000082 RID: 130
		private static readonly object v = new object();

		// Token: 0x04000083 RID: 131
		private static readonly object w = new object();

		// Token: 0x04000084 RID: 132
		private static readonly object x = new object();

		// Token: 0x04000085 RID: 133
		private new TimeLineItem a;

		// Token: 0x04000086 RID: 134
		private static readonly object y = new object();

		// Token: 0x04000087 RID: 135
		private static readonly object z = new object();

		// Token: 0x04000088 RID: 136
		private static readonly object A = new object();

		// Token: 0x04000089 RID: 137
		private static readonly object B = new object();

		// Token: 0x0400008A RID: 138
		private static readonly object C = new object();

		// Token: 0x0400008B RID: 139
		private static readonly object D = new object();

		// Token: 0x0400008C RID: 140
		private static readonly object E = new object();

		// Token: 0x0400008D RID: 141
		private static readonly object F = new object();

		// Token: 0x0400008E RID: 142
		private static readonly object G = new object();

		// Token: 0x0400008F RID: 143
		private new JNSAG a;

		// Token: 0x04000090 RID: 144
		private new string c = global::a.a("");

		// Token: 0x04000091 RID: 145
		private string d = string.Empty;

		// Token: 0x04000092 RID: 146
		private new ItemToolTip a = ItemToolTip.UseToolTipText;

		// Token: 0x04000093 RID: 147
		private new ArrayList a;

		// Token: 0x04000094 RID: 148
		private new bool? a;

		// Token: 0x04000095 RID: 149
		private bool r;

		// Token: 0x04000096 RID: 150
		private new DataTable a;

		// Token: 0x04000097 RID: 151
		private string e = global::a.a("");

		// Token: 0x04000098 RID: 152
		private new string f = global::a.a("");

		// Token: 0x04000099 RID: 153
		private string g = global::a.a("");

		// Token: 0x0400009A RID: 154
		private new string h = global::a.a("");

		// Token: 0x0400009B RID: 155
		private string i = global::a.a("");

		// Token: 0x0400009C RID: 156
		private new BindingMemberInfo b;

		// Token: 0x0400009D RID: 157
		private new BindingMemberInfo c;

		// Token: 0x0400009E RID: 158
		private BindingMemberInfo d;

		// Token: 0x0400009F RID: 159
		private BindingMemberInfo e;

		// Token: 0x040000A0 RID: 160
		private new BindingMemberInfo f;

		// Token: 0x040000A1 RID: 161
		private BindingMemberInfo g;

		// Token: 0x040000A2 RID: 162
		private new TimeLineItemCollection a;

		// Token: 0x040000A3 RID: 163
		private new TimeLineSelectedItemCollection a;

		// Token: 0x040000A4 RID: 164
		private string j = global::a.a("");

		// Token: 0x040000A5 RID: 165
		private new int c = -1;

		// Token: 0x040000A6 RID: 166
		private new TimeLineField a;

		// Token: 0x040000A7 RID: 167
		private new AlphaMode a = AlphaMode.Opaque;

		// Token: 0x040000A8 RID: 168
		private new AlphaMode b;

		// Token: 0x040000A9 RID: 169
		private new AlphaMode c;

		// Token: 0x040000AA RID: 170
		private int d = 255;

		// Token: 0x040000AB RID: 171
		private new float a;

		// Token: 0x040000AC RID: 172
		private new Color a = Color.Empty;

		// Token: 0x040000AD RID: 173
		private new Font a;

		// Token: 0x040000AE RID: 174
		private int e;

		// Token: 0x040000AF RID: 175
		private new int f = 1;

		// Token: 0x040000B0 RID: 176
		private int g = -1;

		// Token: 0x040000B1 RID: 177
		private new float b;

		// Token: 0x040000B2 RID: 178
		private new JNSP a;

		// Token: 0x040000B3 RID: 179
		private new DateTime b = DateTime.MinValue.Date.AddMonths(1);

		// Token: 0x040000B4 RID: 180
		private new DateTime c = DateTime.MaxValue.Date.AddYears(-1);

		// Token: 0x040000B5 RID: 181
		private new ArrayList b;

		// Token: 0x040000B6 RID: 182
		private new ArrayList c;

		// Token: 0x040000B7 RID: 183
		private bool s = true;

		// Token: 0x040000B8 RID: 184
		private bool t;

		// Token: 0x040000B9 RID: 185
		private bool u = true;

		// Token: 0x040000BA RID: 186
		private new ItemLayoutMode a = ItemLayoutMode.NewRowOnOverlap;

		// Token: 0x040000BB RID: 187
		private new int h = -1;

		// Token: 0x040000BC RID: 188
		private bool v = true;

		// Token: 0x040000BD RID: 189
		private bool w;

		// Token: 0x040000BE RID: 190
		private string k;

		// Token: 0x040000BF RID: 191
		private int i = 20;

		// Token: 0x040000C0 RID: 192
		private new double a;

		// Token: 0x040000C1 RID: 193
		private new double b;

		// Token: 0x040000C2 RID: 194
		private DateTime d;

		// Token: 0x040000C3 RID: 195
		private bool x = true;

		// Token: 0x040000C4 RID: 196
		private bool y = true;

		// Token: 0x040000C5 RID: 197
		private new TimescaleTiers a = TimescaleTiers.TwoTiers;

		// Token: 0x040000C6 RID: 198
		private bool z = true;

		// Token: 0x040000C7 RID: 199
		internal int j = 86400;

		// Token: 0x040000C8 RID: 200
		private bool A = true;

		// Token: 0x040000C9 RID: 201
		private int k;

		// Token: 0x040000CA RID: 202
		private int l;

		// Token: 0x040000CB RID: 203
		internal new JNSY a;

		// Token: 0x040000CC RID: 204
		internal bool B = true;

		// Token: 0x040000CD RID: 205
		private new JNSAG b;

		// Token: 0x040000CE RID: 206
		private new JNSAC a;

		// Token: 0x040000CF RID: 207
		private new ToolTip a;

		// Token: 0x040000D0 RID: 208
		private new TimeLineItem b;

		// Token: 0x040000D1 RID: 209
		private new TimeFormat a;

		// Token: 0x040000D2 RID: 210
		private new OwnerDrawnArea a;

		// Token: 0x040000D3 RID: 211
		private new WorkingHoursSchema a;

		// Token: 0x040000D4 RID: 212
		private new int m = 5000;

		// Token: 0x040000D5 RID: 213
		private ArrayList d;

		// Token: 0x040000D6 RID: 214
		private new ItemDragType a;

		// Token: 0x040000D7 RID: 215
		private new double c;

		// Token: 0x040000D8 RID: 216
		private new TimeLineItem c;

		// Token: 0x040000D9 RID: 217
		private bool C;

		// Token: 0x040000DA RID: 218
		private bool D;

		// Token: 0x040000DB RID: 219
		private bool E;

		// Token: 0x040000DC RID: 220
		private bool F;

		// Token: 0x040000DD RID: 221
		private bool G;

		// Token: 0x040000DE RID: 222
		private new long a;

		// Token: 0x040000DF RID: 223
		private TimeLineItem d;

		// Token: 0x040000E0 RID: 224
		private TimeLineItem e;

		// Token: 0x040000E1 RID: 225
		private new JNSU a;

		// Token: 0x040000E2 RID: 226
		private new Point a = Point.Empty;

		// Token: 0x040000E3 RID: 227
		private new JNSAG c;

		// Token: 0x040000E4 RID: 228
		private new TimeLineItem f;

		// Token: 0x040000E5 RID: 229
		private bool H;

		// Token: 0x040000E6 RID: 230
		private new DateRange a;

		// Token: 0x040000E7 RID: 231
		private DateTime e = DateTime.MinValue;

		// Token: 0x040000E8 RID: 232
		private new GroupMode b = GroupMode.Expanded;

		// Token: 0x040000E9 RID: 233
		private new BackgroundImageDrawMode a = BackgroundImageDrawMode.Stretch;

		// Token: 0x040000EA RID: 234
		private new TimeSpan a = new TimeSpan(8, 0, 0);

		// Token: 0x040000EB RID: 235
		private new TimeSpan b = new TimeSpan(17, 0, 0);

		// Token: 0x040000EC RID: 236
		private new DayOfWeek a = DayOfWeek.Monday | DayOfWeek.Tuesday | DayOfWeek.Wednesday | DayOfWeek.Thursday | DayOfWeek.Friday;

		// Token: 0x040000ED RID: 237
		private new TimeLineFormatStyle a;

		// Token: 0x040000EE RID: 238
		private new HideSelection a = HideSelection.HighlightInactive;

		// Token: 0x040000EF RID: 239
		private new TimeLineFormatStyle b;

		// Token: 0x040000F0 RID: 240
		private new TimeLineFormatStyle c;

		// Token: 0x040000F1 RID: 241
		private TimeLineFormatStyle d;

		// Token: 0x040000F2 RID: 242
		private TimeLineFormatStyle e;

		// Token: 0x040000F3 RID: 243
		private new Timescale a;

		// Token: 0x040000F4 RID: 244
		private new Timescale b;

		// Token: 0x040000F5 RID: 245
		private new Timescale c;

		// Token: 0x040000F6 RID: 246
		private new TimescaleTiers b = TimescaleTiers.TwoTiers;

		// Token: 0x040000F7 RID: 247
		private new TimeLineFormatStyle f;

		// Token: 0x040000F8 RID: 248
		private TimeLineFormatStyle g;

		// Token: 0x040000F9 RID: 249
		private new TimeLineFormatStyle h;

		// Token: 0x040000FA RID: 250
		private TimeLineFormatStyle i;

		// Token: 0x040000FB RID: 251
		private TimeLineFormatStyle j;

		// Token: 0x040000FC RID: 252
		private TimeLineFormatStyle k;

		// Token: 0x040000FD RID: 253
		private int n = 20;

		// Token: 0x040000FE RID: 254
		private new Appearance a = Appearance.Light3D;

		// Token: 0x040000FF RID: 255
		private new ItemsLineStyle a;

		// Token: 0x04000100 RID: 256
		private JNSAG d;

		// Token: 0x04000101 RID: 257
		private new Rectangle a = Rectangle.Empty;

		// Token: 0x04000102 RID: 258
		private new TimeLineFormatConditionCollection a;

		// Token: 0x04000103 RID: 259
		private new Image a;

		// Token: 0x04000104 RID: 260
		private new Image b;

		// Token: 0x04000105 RID: 261
		private new Image c;

		// Token: 0x04000106 RID: 262
		private Image d;

		// Token: 0x04000107 RID: 263
		private new ImageSource a = ImageSource.ExternalImageList;

		// Token: 0x04000108 RID: 264
		private new ImageList a;

		// Token: 0x04000109 RID: 265
		private new ImageList b;

		// Token: 0x0400010A RID: 266
		private bool I;

		// Token: 0x0400010B RID: 267
		private new CalendarWeekRule a;

		// Token: 0x0400010C RID: 268
		private new DayOfWeek b = DayOfWeek.Sunday;

		// Token: 0x0400010D RID: 269
		private new GridLines a = GridLines.None;

		// Token: 0x0400010E RID: 270
		private new GridLineStyle a;

		// Token: 0x0400010F RID: 271
		private new Color b = Color.Empty;

		// Token: 0x04000110 RID: 272
		private string l = global::a.a("ᓂᓎᓊᓛ");

		// Token: 0x04000111 RID: 273
		private int o = 100;

		// Token: 0x04000112 RID: 274
		private new TimeLineWatermarkImage a;

		// Token: 0x04000113 RID: 275
		private new FocusZone a = FocusZone.BottomTierScale;

		// Token: 0x04000114 RID: 276
		private bool J = true;

		// Token: 0x04000115 RID: 277
		private int p;
	}
}
