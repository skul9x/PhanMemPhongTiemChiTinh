using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Design;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Resources;
using System.Security.Permissions;
using System.Threading;
using System.Windows.Forms;
using Janus.Windows.Common;
using Janus.Windows.Common.Layouts;
using Janus.Windows.Schedule.Design;

namespace Janus.Windows.Schedule
{
	// Token: 0x02000003 RID: 3
	[ToolboxItem(true)]
	[DefaultProperty("Date")]
	[DefaultEvent("AppointmentChanged")]
	[LicenseProvider(typeof(ScheduleLicenseProvider))]
	[ListBindable(true)]
	[Designer(typeof(ScheduleDesigner))]
	public class Schedule : ScrollableBase, JNSM, JNSO, JNSP, IJanusXmlLayoutsSupport, ISupportInitialize, JNSL, ITextBoxOwner, IPersistComponentSettings
	{
		// Token: 0x06000010 RID: 16 RVA: 0x000022F4 File Offset: 0x000004F4
		public Schedule()
		{
			this.f();
			this.g();
			this.aO();
			base.SetStyle(ControlStyles.UserPaint, true);
			base.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
			base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
			base.SetStyle(ControlStyles.Selectable, true);
			base.SetStyle(ControlStyles.ContainerControl, true);
		}

		// Token: 0x06000011 RID: 17 RVA: 0x000026F8 File Offset: 0x000008F8
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			if (this.I)
			{
				this.a(info, (PersistenceMode)0);
				return;
			}
			if (this.af)
			{
				PropertyValue propertyValue = info[global::a.a("ᒯᓒᓎᓕᓍᓜ")];
				this.a = new ScheduleFieldCollection(this);
				if (propertyValue != null)
				{
					propertyValue.DeserializeObject(this.a);
				}
			}
			PropertyValue propertyValue2 = info[global::a.a("ᒸᓠᓗᓎᓛᓜ")];
			this.a = new ScheduleAppointmentOwnerCollection(this);
			if (propertyValue2 != null)
			{
				propertyValue2.DeserializeObject(this.a);
			}
			this.ac();
			this.a(null, new BindingMemberInfo(global::a.a("")), false);
			PropertyValue propertyValue3 = info[global::a.a("ᒪᓙᓙᓘᓒᓗᓝᓖᓎᓗᓝᓜ")];
			this.a = new ScheduleAppointmentCollection(this, this.f, true);
			this.b = new ScheduleAppointmentCollection(this, 0, false);
			this.a.Clear();
			propertyValue3.DeserializeObject(this.b);
		}

		// Token: 0x06000012 RID: 18 RVA: 0x000027DC File Offset: 0x000009DC
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			if (this.J)
			{
				this.a(info);
				if (this.a.Count > 0)
				{
					info.AddValue(global::a.a("ᒵᓊᓢᓘᓞᓝᓜ"), this.a);
				}
				if (this.StartTimeMember != global::a.a(""))
				{
					info.AddValue(global::a.a("ᒼᓝᓊᓛᓝᒽᓒᓖᓎᒶᓎᓖᓋᓎᓛ"), this.StartTimeMember);
				}
				if (this.EndTimeMember != global::a.a(""))
				{
					info.AddValue(global::a.a("ᒮᓗᓍᒽᓒᓖᓎᒶᓎᓖᓋᓎᓛ"), this.EndTimeMember);
				}
				if (this.TextMember != global::a.a(""))
				{
					info.AddValue(global::a.a("ᒽᓎᓡᓝᒶᓎᓖᓋᓎᓛ"), this.TextMember);
				}
				if (this.OwnerMember != global::a.a(""))
				{
					info.AddValue(global::a.a("ᒸᓠᓗᓎᓛᒶᓎᓖᓋᓎᓛ"), this.OwnerMember);
				}
				if (this.DescriptionMember != global::a.a(""))
				{
					info.AddValue(global::a.a("ᒭᓎᓜᓌᓛᓒᓙᓝᓒᓘᓗᒶᓎᓖᓋᓎᓛ"), this.DescriptionMember);
				}
				if (this.AppointmentSettingsMember != global::a.a(""))
				{
					info.AddValue(global::a.a("ᒪᓙᓙᓘᓒᓗᓝᓖᓎᓗᓝᒼᓎᓝᓝᓒᓗᓐᓜᒶᓎᓖᓋᓎᓛ"), this.AppointmentSettingsMember);
				}
				if (this.RecurrenceInfoMember != global::a.a(""))
				{
					info.AddValue(global::a.a("ᒻᓎᓌᓞᓛᓛᓎᓗᓌᓎᒲᓗᓏᓘᒶᓎᓖᓋᓎᓛ"), this.RecurrenceInfoMember);
				}
				if (this.aa)
				{
					info.AddValue(global::a.a("ᒶᓞᓕᓝᓒᒸᓠᓗᓎᓛ"), this.aa);
					return;
				}
			}
			else
			{
				info.AddValue(global::a.a("ᒯᓒᓎᓕᓍᓜ"), this.a);
				info.AddValue(global::a.a("ᒸᓠᓗᓎᓛᓜ"), this.a);
				info.AddValue(global::a.a("ᒪᓙᓙᓘᓒᓗᓝᓖᓎᓗᓝᓜ"), this.b);
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000013 RID: 19 RVA: 0x000029C0 File Offset: 0x00000BC0
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000014 RID: 20 RVA: 0x000029C3 File Offset: 0x00000BC3
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000015 RID: 21 RVA: 0x000029C6 File Offset: 0x00000BC6
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06000016 RID: 22 RVA: 0x000029CC File Offset: 0x00000BCC
		internal new void a(JanusLayoutWriter A_1)
		{
			if (this.a != null)
			{
				this.a.Update();
				if ((this.a.a() & PersistenceMode.Fields) == (PersistenceMode)0)
				{
					this.c(A_1);
				}
				if ((this.a.a() & PersistenceMode.FormatConditions) == (PersistenceMode)0)
				{
					this.h(A_1);
				}
				if ((this.a.a() & PersistenceMode.StoredFilters) == (PersistenceMode)0)
				{
					this.f(A_1);
				}
				if ((this.a.a() & PersistenceMode.FilterCondition) == (PersistenceMode)0)
				{
					this.g(A_1);
				}
				if ((this.a.a() & PersistenceMode.InternalImageList) == (PersistenceMode)0)
				{
					this.i(A_1);
				}
				if ((this.a.a() & PersistenceMode.AppearanceProperties) == (PersistenceMode)0)
				{
					this.b(A_1);
				}
				if ((this.a.a() & PersistenceMode.OtherProperties) == (PersistenceMode)0)
				{
					this.j(A_1);
				}
				if (this.View == ScheduleView.DayView && this.a.Count > 1)
				{
					this.e(A_1);
				}
				this.d(A_1);
				if (this.a.a())
				{
					A_1.AddValue(global::a.a("ᓀᓘᓛᓔᓒᓗᓐᒱᓘᓞᓛᒼᓌᓑᓎᓖᓊ"), this.a);
					return;
				}
			}
			else
			{
				this.c(A_1);
				this.d(A_1);
				this.h(A_1);
				this.f(A_1);
				this.g(A_1);
				this.i(A_1);
				this.b(A_1);
				this.j(A_1);
				if (this.a.a())
				{
					A_1.AddValue(global::a.a("ᓀᓘᓛᓔᓒᓗᓐᒱᓘᓞᓛᒼᓌᓑᓎᓖᓊ"), this.a);
				}
				if (this.View == ScheduleView.DayView && this.a.Count > 1)
				{
					this.e(A_1);
				}
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000017 RID: 23 RVA: 0x00002B4F File Offset: 0x00000D4F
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

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000018 RID: 24 RVA: 0x00002B66 File Offset: 0x00000D66
		// (set) Token: 0x06000019 RID: 25 RVA: 0x00002B70 File Offset: 0x00000D70
		bool ITextBoxOwner.UseDefaultMenu
		{
			get
			{
				return this.h;
			}
			set
			{
				if (value != this.h)
				{
					this.h = value;
					if (this.a != null)
					{
						if (!this.h && this.a.a.ContextMenu == this.a())
						{
							this.a.a.ContextMenu = null;
							return;
						}
						this.a.a.ContextMenu = this.a();
					}
				}
			}
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00002BDD File Offset: 0x00000DDD
		internal new ContextMenu a()
		{
			if (this.a == null)
			{
				this.a = new ContextMenu();
			}
			return this.a;
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00002BF8 File Offset: 0x00000DF8
		void JNSO.OnDropListHide(bool cancel)
		{
			this.i(cancel);
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x0600001C RID: 28 RVA: 0x00002C01 File Offset: 0x00000E01
		Schedule JNSL.Schedule
		{
			get
			{
				return this;
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600001D RID: 29 RVA: 0x00002C04 File Offset: 0x00000E04
		DateTime JNSL.MinDate
		{
			get
			{
				return this.MinDate;
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600001E RID: 30 RVA: 0x00002C0C File Offset: 0x00000E0C
		ScheduleDayOfWeek JNSL.FirstDayOfWeek
		{
			get
			{
				return this.FirstDayOfWeek;
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600001F RID: 31 RVA: 0x00002C14 File Offset: 0x00000E14
		ScheduleDayOfWeek JNSL.WorkWeek
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00002C1C File Offset: 0x00000E1C
		void JNSL.InvalidateHour()
		{
			this.z = true;
			if (this.a == ScheduleView.DayView)
			{
				this.@as();
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000021 RID: 33 RVA: 0x00002C33 File Offset: 0x00000E33
		Schedule JNSP.Schedule
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000022 RID: 34 RVA: 0x00002C36 File Offset: 0x00000E36
		int JNSM.DefaultAlpha
		{
			get
			{
				return this.DefaultAlpha;
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000023 RID: 35 RVA: 0x00002C3E File Offset: 0x00000E3E
		AlphaMode JNSM.BackColorAlphaMode
		{
			get
			{
				if (this.b == AlphaMode.Empty)
				{
					return this.a;
				}
				return this.b;
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000024 RID: 36 RVA: 0x00002C55 File Offset: 0x00000E55
		float JNSM.DefaultBlend
		{
			get
			{
				return this.DefaultBlend;
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000025 RID: 37 RVA: 0x00002C5D File Offset: 0x00000E5D
		Color JNSM.BlendColor
		{
			get
			{
				return this.BlendColor;
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000026 RID: 38 RVA: 0x00002C65 File Offset: 0x00000E65
		AlphaMode JNSM.ForeColorAlphaMode
		{
			get
			{
				if (this.c == AlphaMode.Empty)
				{
					return this.a;
				}
				return this.c;
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000027 RID: 39 RVA: 0x00002C7C File Offset: 0x00000E7C
		Schedule JNSM.Schedule
		{
			get
			{
				return this;
			}
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00002C7F File Offset: 0x00000E7F
		void JNSM.InvalidateFormatStyleLayout()
		{
			base.Invalidate(true);
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00002C88 File Offset: 0x00000E88
		internal new bool b()
		{
			return this.i;
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00002C90 File Offset: 0x00000E90
		void ISupportInitialize.BeginInit()
		{
			this.i = true;
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00002C9C File Offset: 0x00000E9C
		void ISupportInitialize.EndInit()
		{
			if (this.i)
			{
				this.i = false;
				this.a = this.a.b();
				if (this.a != null && this.a != this.b)
				{
					this.a.a = true;
					this.a.a(this);
					this.O();
				}
				this.OnLayoutLoad(EventArgs.Empty);
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x0600002C RID: 44 RVA: 0x00002D08 File Offset: 0x00000F08
		// (set) Token: 0x0600002D RID: 45 RVA: 0x00002D10 File Offset: 0x00000F10
		[DefaultValue(TriState.Empty)]
		[Description("Specifies whether the current date-time will be highlighted")]
		[Category("Behavior")]
		public TriState HighlightCurrentTime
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
					this.c();
					base.Invalidate();
				}
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x0600002E RID: 46 RVA: 0x00002D2E File Offset: 0x00000F2E
		// (set) Token: 0x0600002F RID: 47 RVA: 0x00002D36 File Offset: 0x00000F36
		[DefaultValue(StringAlignment.Center)]
		[Category("Appointments")]
		[Description("Specifies the alignment of the text in the all-day appointments")]
		public StringAlignment AllDayEventsAlignment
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

		// Token: 0x06000030 RID: 48 RVA: 0x00002D50 File Offset: 0x00000F50
		private void c()
		{
			if (this.d == TriState.True || (this.d == TriState.Empty && base.e()))
			{
				if (this.a == null)
				{
					this.a = new System.Windows.Forms.Timer();
					this.a.Tick += this.g;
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
					this.a.Tick -= this.g;
					this.a.Dispose();
					this.a = null;
				}
				catch
				{
				}
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000031 RID: 49 RVA: 0x00002E14 File Offset: 0x00001014
		// (set) Token: 0x06000032 RID: 50 RVA: 0x00002E1C File Offset: 0x0000101C
		[DefaultValue(false)]
		[Description("Specifies whether the minutes should be displayed in the time navigator bar.")]
		[Category("Behavior")]
		public bool ShowMinutesInTimeNavigator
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
					base.Invalidate();
				}
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000033 RID: 51 RVA: 0x00002E34 File Offset: 0x00001034
		// (set) Token: 0x06000034 RID: 52 RVA: 0x00002E3C File Offset: 0x0000103C
		[Description("Indicates whether a vertical scroll bar should be displayed in the all day area of the Schedule when the VisualStyle is set to Office2007.")]
		[DefaultValue(TriState.Empty)]
		public TriState ShowAllDayAreaScrollBar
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
					if (this.a == ScheduleView.DayView)
					{
						this.@as();
					}
				}
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000035 RID: 53 RVA: 0x00002E5C File Offset: 0x0000105C
		// (set) Token: 0x06000036 RID: 54 RVA: 0x00002E64 File Offset: 0x00001064
		[Description("Indicates whether a vertical scroll bar should be displayed in the all day area of the Schedule when the VisualStyle is set to Office2007.")]
		[DefaultValue(true)]
		public bool ShowFindAppointmentButtons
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
					if (this.a == ScheduleView.DayView)
					{
						this.@as();
					}
				}
			}
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00002E84 File Offset: 0x00001084
		internal bool d()
		{
			if (this.ShowAllDayAreaScrollBar == TriState.Empty)
			{
				VisualStyle visualStyle = this.a(ScheduleArea.AllDayArea);
				if (visualStyle == VisualStyle.Office2007)
				{
					return true;
				}
			}
			else if (this.a == TriState.True)
			{
				return true;
			}
			return false;
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00002EB3 File Offset: 0x000010B3
		internal new ScheduleLicenseProvider.b e()
		{
			return this.a.a();
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00002EC0 File Offset: 0x000010C0
		private new void f()
		{
			if (Schedule.l)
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
						LicenseManager.CurrentContext = new JNSG();
						LicenseManager.LockContext(Schedule.a);
						this.a = (ScheduleLicenseProvider.a)LicenseManager.Validate(typeof(Schedule), this);
						if (this.a != null)
						{
							Schedule.l = true;
						}
					}
					finally
					{
						LicenseManager.UnlockContext(Schedule.a);
						LicenseManager.CurrentContext = currentContext;
					}
					return;
				}
			}
			this.a = (ScheduleLicenseProvider.a)LicenseManager.Validate(typeof(Schedule), this);
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x0600003A RID: 58 RVA: 0x00002F88 File Offset: 0x00001188
		// (set) Token: 0x0600003B RID: 59 RVA: 0x00002F90 File Offset: 0x00001190
		[Category("Appearance")]
		[Description("The default percentage of the BlendColor to be used.")]
		[DefaultValue(0f)]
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

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x0600003C RID: 60 RVA: 0x00002FDE File Offset: 0x000011DE
		// (set) Token: 0x0600003D RID: 61 RVA: 0x0000300D File Offset: 0x0000120D
		[Category("Appearance")]
		[Description("Gets or sets the color that blend with the BackColor and BackColorGradient properties of the ScheduleFormatStyle and ScheduleFormatStyle objects.")]
		public Color BlendColor
		{
			get
			{
				if (!this.a.IsEmpty)
				{
					return this.a;
				}
				if (base.f() != null)
				{
					return base.f().WindowColor;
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

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x0600003E RID: 62 RVA: 0x00003036 File Offset: 0x00001236
		// (set) Token: 0x0600003F RID: 63 RVA: 0x0000303E File Offset: 0x0000123E
		[DefaultValue("")]
		[Localizable(true)]
		[Description("Represents the string displayed before the text of the appointments.")]
		[Category("Appointments")]
		public string AppointmentsPrefix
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

		// Token: 0x06000040 RID: 64 RVA: 0x0000305B File Offset: 0x0000125B
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetBlendColor()
		{
			this.BlendColor = Color.Empty;
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00003068 File Offset: 0x00001268
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeBlendColor()
		{
			return !this.a.IsEmpty;
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000042 RID: 66 RVA: 0x00003078 File Offset: 0x00001278
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Category("Appearance")]
		[Description("The ScheduleFormatStyle object used to draw the background of the rows in day or work week views.")]
		[TypeConverter(typeof(ExpandableObjectConverter))]
		public ScheduleFormatStyle HourBackgroundStyle
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00003080 File Offset: 0x00001280
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeHourBackgroundStyle()
		{
			return this.a.ShouldSerialize();
		}

		// Token: 0x06000044 RID: 68 RVA: 0x0000308D File Offset: 0x0000128D
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetHourBackgroundStyle()
		{
			this.a.Reset();
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000045 RID: 69 RVA: 0x0000309A File Offset: 0x0000129A
		[Category("Appearance")]
		[Description("The ScheduleFormatStyle object used to draw the days when the Schedule is in week view.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[TypeConverter(typeof(ExpandableObjectConverter))]
		public ScheduleFormatStyle WeekDaysBackgroundStyle
		{
			get
			{
				return this.b;
			}
		}

		// Token: 0x06000046 RID: 70 RVA: 0x000030A2 File Offset: 0x000012A2
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeWeekDaysBackgroundStyle()
		{
			return this.b.ShouldSerialize();
		}

		// Token: 0x06000047 RID: 71 RVA: 0x000030AF File Offset: 0x000012AF
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetWeekDaysBackgroundStyle()
		{
			this.b.Reset();
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000048 RID: 72 RVA: 0x000030BC File Offset: 0x000012BC
		[Category("Appearance")]
		[Description("The ScheduleFormatStyle object used to draw the days when the Schedule is in month view.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[TypeConverter(typeof(ExpandableObjectConverter))]
		public ScheduleFormatStyle MonthDaysFormatStyle
		{
			get
			{
				return this.c;
			}
		}

		// Token: 0x06000049 RID: 73 RVA: 0x000030C4 File Offset: 0x000012C4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeMonthDaysFormatStyle()
		{
			return this.c.ShouldSerialize();
		}

		// Token: 0x0600004A RID: 74 RVA: 0x000030D1 File Offset: 0x000012D1
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetMonthDaysFormatStyle()
		{
			this.c.Reset();
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x0600004B RID: 75 RVA: 0x000030DE File Offset: 0x000012DE
		[Description("The ScheduleFormatStyle object used to draw the days of the odd months when the Schedule is in month view.")]
		[Category("Appearance")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[TypeConverter(typeof(ExpandableObjectConverter))]
		public ScheduleFormatStyle AlternatingMonthDaysFormatStyle
		{
			get
			{
				return this.d;
			}
		}

		// Token: 0x0600004C RID: 76 RVA: 0x000030E6 File Offset: 0x000012E6
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeAlternatingMonthDaysFormatStyle()
		{
			return this.d.ShouldSerialize();
		}

		// Token: 0x0600004D RID: 77 RVA: 0x000030F3 File Offset: 0x000012F3
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetAlternatingMonthDaysFormatStyle()
		{
			this.d.Reset();
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x0600004E RID: 78 RVA: 0x00003100 File Offset: 0x00001300
		[Category("Appearance")]
		[TypeConverter(typeof(ExpandableObjectConverter))]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("The ScheduleFormatStyle object used to draw the background of alternating rows in day or work week views.")]
		public ScheduleFormatStyle AlternatingHourBackgroundStyle
		{
			get
			{
				return this.e;
			}
		}

		// Token: 0x0600004F RID: 79 RVA: 0x00003108 File Offset: 0x00001308
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeAlternatingHourBackgroundStyle()
		{
			return this.e.ShouldSerialize();
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00003115 File Offset: 0x00001315
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetAlternatingHourBackgroundStyle()
		{
			this.e.Reset();
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000051 RID: 81 RVA: 0x00003122 File Offset: 0x00001322
		[Category("Appearance")]
		[TypeConverter(typeof(ExpandableObjectConverter))]
		[Description("The ScheduleFormatStyle object used to draw the selected items in the Schedule.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public ScheduleFormatStyle SelectedFormatStyle
		{
			get
			{
				return this.f;
			}
		}

		// Token: 0x06000052 RID: 82 RVA: 0x0000312A File Offset: 0x0000132A
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeSelectedFormatStyle()
		{
			return this.f.ShouldSerialize();
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00003137 File Offset: 0x00001337
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetSelectedFormatStyle()
		{
			this.f.Reset();
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000054 RID: 84 RVA: 0x00003144 File Offset: 0x00001344
		[Description("The ScheduleFormatStyle object used to draw the selected items in the Schedule when the control does not have the focus.")]
		[Category("Appearance")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[TypeConverter(typeof(ExpandableObjectConverter))]
		public ScheduleFormatStyle SelectedInactiveFormatStyle
		{
			get
			{
				return this.g;
			}
		}

		// Token: 0x06000055 RID: 85 RVA: 0x0000314C File Offset: 0x0000134C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeSelectedInactiveFormatStyle()
		{
			return this.g.ShouldSerialize();
		}

		// Token: 0x06000056 RID: 86 RVA: 0x00003159 File Offset: 0x00001359
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetSelectedInactiveFormatStyle()
		{
			this.g.Reset();
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000057 RID: 87 RVA: 0x00003166 File Offset: 0x00001366
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("Returns the ScheduleFormatStyle object used to draw the time navigator of the Schedule.")]
		[Category("Appearance")]
		[TypeConverter(typeof(ExpandableObjectConverter))]
		public ScheduleFormatStyle TimeNavigatorFormatStyle
		{
			get
			{
				return this.h;
			}
		}

		// Token: 0x06000058 RID: 88 RVA: 0x0000316E File Offset: 0x0000136E
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeTimeNavigatorFormatStyle()
		{
			return this.h.ShouldSerialize();
		}

		// Token: 0x06000059 RID: 89 RVA: 0x0000317B File Offset: 0x0000137B
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetTimeNavigatorFormatStyle()
		{
			this.h.Reset();
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x0600005A RID: 90 RVA: 0x00003188 File Offset: 0x00001388
		[Category("Appearance")]
		[TypeConverter(typeof(ExpandableObjectConverter))]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("The ScheduleFormatStyle used to draw the headers in the Schedule control.")]
		public ScheduleFormatStyle HeadersFormatStyle
		{
			get
			{
				return this.i;
			}
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00003190 File Offset: 0x00001390
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeHeadersFormatStyle()
		{
			return this.i.ShouldSerialize();
		}

		// Token: 0x0600005C RID: 92 RVA: 0x0000319D File Offset: 0x0000139D
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetHeaderFormatStyle()
		{
			this.i.Reset();
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x0600005D RID: 93 RVA: 0x000031AA File Offset: 0x000013AA
		[Category("Appearance")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("The ScheduleFormatStyle to apply to the all-day area on day and work-week view.")]
		[TypeConverter(typeof(ExpandableObjectConverter))]
		public ScheduleFormatStyle AllDayAreaBackgroundStyle
		{
			get
			{
				return this.j;
			}
		}

		// Token: 0x0600005E RID: 94 RVA: 0x000031B2 File Offset: 0x000013B2
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeAllDayAreaBackgroundStyle()
		{
			return this.j.ShouldSerialize();
		}

		// Token: 0x0600005F RID: 95 RVA: 0x000031BF File Offset: 0x000013BF
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetAllDayAreaBackgroundStyle()
		{
			this.j.Reset();
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000060 RID: 96 RVA: 0x000031CC File Offset: 0x000013CC
		[Description("The ScheduleFormatStyle object used to draw the ScheduleAppointment objects in the Schedule control.")]
		[TypeConverter(typeof(ExpandableObjectConverter))]
		[Category("Appointments")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public ScheduleFormatStyle AppointmentsFormatStyle
		{
			get
			{
				return this.k;
			}
		}

		// Token: 0x06000061 RID: 97 RVA: 0x000031D4 File Offset: 0x000013D4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeAppointmentsFormatStyle()
		{
			return this.k.ShouldSerialize();
		}

		// Token: 0x06000062 RID: 98 RVA: 0x000031E1 File Offset: 0x000013E1
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetAppointmentFormatStyle()
		{
			this.k.Reset();
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000063 RID: 99 RVA: 0x000031EE File Offset: 0x000013EE
		[Category("Appearance")]
		[Description("The ScheduleFormatStyle object used to draw the background of the rows, in the working hour range,  when the Schedule is in day or work week views.")]
		[TypeConverter(typeof(ExpandableObjectConverter))]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public ScheduleFormatStyle WorkingHourBackgroundStyle
		{
			get
			{
				return this.l;
			}
		}

		// Token: 0x06000064 RID: 100 RVA: 0x000031F6 File Offset: 0x000013F6
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeWorkingHourBackgroundStyle()
		{
			return this.l.ShouldSerialize();
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00003203 File Offset: 0x00001403
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetWorkingHourBackgroundStyle()
		{
			this.l.Reset();
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000066 RID: 102 RVA: 0x00003210 File Offset: 0x00001410
		[TypeConverter(typeof(ExpandableObjectConverter))]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Category("Appearance")]
		[Description("The ScheduleFormatStyle object used to draw the background of alternating rows, in the working hour range, when the Schedule is in day or work week views.")]
		public ScheduleFormatStyle AlternatingWorkingHourBackgroundStyle
		{
			get
			{
				return this.m;
			}
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00003218 File Offset: 0x00001418
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeAlternatingWorkingHourBackgroundStyle()
		{
			return this.m.ShouldSerialize();
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00003225 File Offset: 0x00001425
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetAlternatingWorkingHourBackgroundStyle()
		{
			this.m.Reset();
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00003234 File Offset: 0x00001434
		private void g()
		{
			this.a = (Font)Control.DefaultFont.Clone();
			this.a = Interval.ThirtyMinutes;
			this.f = (int)(Interval.OneMinute / this.a);
			this.a = new RecurrenceAppointmentCollection(this);
			this.a = new ScheduleAppointmentCollection(this, this.f, true);
			this.b = new ScheduleAppointmentCollection(this, this.f, false);
			this.a = new ScheduleFormatConditionCollection(this);
			this.a = new ScheduleFieldCollection(this);
			this.a = new ScheduleStoredFilterCollection(this);
			this.a = new ScheduleAppointmentOwnerCollection(this);
			this.a = new ScheduleSelectedAppointments(this);
			this.a = new ScheduleLayoutCollection(this);
			this.a = new DateCollection(this);
			this.a = ScheduleView.DayView;
			this.b = ScheduleView.DayView;
			this.z();
			this.g = this.n * 2 + 10 + base.ClientRectangle.Top;
			this.f = new TimeSpan(0, 0, 0);
			this.c = ScheduleDayOfWeek.Sunday;
			this.a = (ScheduleDayOfWeek.Monday | ScheduleDayOfWeek.Tuesday | ScheduleDayOfWeek.Wednesday | ScheduleDayOfWeek.Thursday | ScheduleDayOfWeek.Friday);
			this.a = new JNSAR();
			this.c(true);
			this.b = new JNSAR();
			this.a = new DateRange(DateTime.MinValue, DateTime.MinValue);
			this.c = new TimeSpan(8, 0, 0);
			this.d = new TimeSpan(17, 0, 0);
			this.c = new System.Windows.Forms.Timer();
			this.c.Tick += this.j;
			this.o = global::a.a("");
			this.e = 4;
			this.a = new ScheduleFormatStyle(this, PredefinedStyle.Hour);
			this.a.a = global::a.a("ᒱᓘᓞᓛᒫᓊᓌᓔᓐᓛᓘᓞᓗᓍᒼᓝᓢᓕᓎ");
			this.e = new ScheduleFormatStyle(this, PredefinedStyle.None);
			this.e.a = global::a.a("ᒪᓕᓝᓎᓛᓗᓊᓝᓒᓗᓐᒱᓘᓞᓛᒫᓊᓌᓔᓐᓛᓘᓞᓗᓍᒼᓝᓢᓕᓎ");
			this.m = new ScheduleFormatStyle(this, PredefinedStyle.None);
			this.m.a = global::a.a("ᒪᓕᓝᓎᓛᓗᓊᓝᓒᓗᓐᓀᓘᓛᓔᓒᓗᓐᒱᓘᓞᓛᒫᓊᓌᓔᓐᓛᓘᓞᓗᓍᒼᓝᓢᓕᓎ");
			this.l = new ScheduleFormatStyle(this, PredefinedStyle.WorkHour);
			this.l.a = global::a.a("ᓀᓘᓛᓔᓒᓗᓐᒱᓘᓞᓛᒫᓊᓌᓔᓐᓛᓘᓞᓗᓍᒼᓝᓢᓕᓎ");
			this.f = new ScheduleFormatStyle(this, PredefinedStyle.Selected);
			this.f.a = global::a.a("ᒼᓎᓕᓎᓌᓝᓎᓍᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ");
			this.g = new ScheduleFormatStyle(this, PredefinedStyle.SelectedInactive);
			this.g.a = global::a.a("ᒼᓎᓕᓎᓌᓝᓎᓍᒲᓗᓊᓌᓝᓒᓟᓎᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ");
			this.j = new ScheduleFormatStyle(this, PredefinedStyle.AllDay);
			this.j.a = global::a.a("ᒪᓕᓕᒭᓊᓢᒪᓛᓎᓊᒫᓊᓌᓔᓐᓛᓘᓞᓗᓍᒼᓝᓢᓕᓎ");
			this.k = new ScheduleFormatStyle(this, PredefinedStyle.Appointment);
			this.k.a = global::a.a("ᒪᓙᓙᓘᓒᓗᓝᓖᓎᓗᓝᓜᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ");
			this.h = new ScheduleFormatStyle(this, PredefinedStyle.TimeNavigator);
			this.h.a = global::a.a("ᒽᓒᓖᓎᒷᓊᓟᓒᓐᓊᓝᓘᓛᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ");
			this.i = new ScheduleFormatStyle(this, PredefinedStyle.Header);
			this.HeadersFormatStyle.a = global::a.a("ᒱᓎᓊᓍᓎᓛᓜᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ");
			this.b = new ScheduleFormatStyle(this, PredefinedStyle.Day);
			this.b.a = global::a.a("ᓀᓎᓎᓔᒭᓊᓢᓜᒫᓊᓌᓔᓐᓛᓘᓞᓗᓍᒼᓝᓢᓕᓎ");
			this.c = new ScheduleFormatStyle(this, PredefinedStyle.Day);
			this.c.a = global::a.a("ᒶᓘᓗᓝᓑᒭᓊᓢᓜᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ");
			this.d = new ScheduleFormatStyle(this, PredefinedStyle.AlternatingDay);
			this.d.a = global::a.a("ᒪᓕᓝᓎᓛᓗᓊᓝᓒᓗᓐᒶᓘᓗᓝᓑᒭᓊᓢᓜᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ");
			this.h = this.e.Add(this.c);
			this.Date = DateTime.Today;
			this.Dates.a(this.e.Date);
			this.a = new ScheduleHourRangeCollection(this);
			this.a = new WorkingHoursSchema(this, this.a);
			this.a = OwnerDrawnArea.None;
		}

		// Token: 0x0600006A RID: 106 RVA: 0x000035E8 File Offset: 0x000017E8
		public static string GetScheduleVersionString()
		{
			string localPath = new Uri(typeof(Schedule).Assembly.EscapedCodeBase).LocalPath;
			FileVersionInfo versionInfo = FileVersionInfo.GetVersionInfo(localPath);
			return versionInfo.FileVersion;
		}

		// Token: 0x0600006B RID: 107 RVA: 0x00003624 File Offset: 0x00001824
		private new int h()
		{
			return base.ClientRectangle.Width + base.ClientRectangle.Left;
		}

		// Token: 0x0600006C RID: 108 RVA: 0x00003650 File Offset: 0x00001850
		private new int i()
		{
			return base.ClientRectangle.Height + base.ClientRectangle.Top;
		}

		// Token: 0x0600006D RID: 109 RVA: 0x0000367C File Offset: 0x0000187C
		private void j()
		{
			int num = (base.o().j() - this.b) * 7;
			DateTime date;
			try
			{
				date = this.e.AddDays((double)num);
			}
			catch
			{
				date = this.e;
			}
			if (this.a == null)
			{
				this.a = new JNSAS(this, date, -1, HiddenAppointmentMode.Manual);
				Point point = Cursor.Position;
				Graphics graphics = base.CreateGraphics();
				point = base.PointToClient(point);
				JNSA jnsa = new JNSA(!this.UseCompatibleTextRendering);
				Size size = jnsa.a(graphics, date.ToShortDateString(), this.Font, 0).ToSize();
				jnsa.c();
				size.Width += 2;
				size.Height += 2;
				Rectangle bounds = new Rectangle(this.h() - size.Width - 5, point.Y, size.Width, size.Height);
				this.a.Bounds = bounds;
				this.a.a(true);
				graphics.Dispose();
				base.Controls.Add(this.a);
				return;
			}
			this.a.a = date;
			this.a.Invalidate();
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x0600006E RID: 110 RVA: 0x000037C4 File Offset: 0x000019C4
		[Browsable(false)]
		public int MinuteInterval
		{
			get
			{
				return this.f;
			}
		}

		// Token: 0x0600006F RID: 111 RVA: 0x000037CC File Offset: 0x000019CC
		protected override void Dispose(bool disposing)
		{
			if (this.ag && !base.DesignMode)
			{
				this.SaveComponentSettings();
			}
			if (this.a != null)
			{
				this.a.Dispose();
				this.a = null;
			}
			if (this.c != null)
			{
				this.c.Stop();
				this.c.Tick -= this.j;
				this.c.Dispose();
				this.c = null;
			}
			this.aA();
			if (this.a != null && !this.a.IsDisposed)
			{
				this.a(this.a, true);
			}
			if (this.a != null)
			{
				try
				{
					this.a.Enabled = false;
					this.a.Tick -= this.g;
					this.a.Dispose();
					this.a = null;
				}
				catch
				{
				}
			}
			if (disposing && this.a != null)
			{
				this.a.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000070 RID: 112 RVA: 0x000038DC File Offset: 0x00001ADC
		private new void k()
		{
			this.b = new ArrayList();
			foreach (object obj in this.a)
			{
				ScheduleAppointmentOwner scheduleAppointmentOwner = (ScheduleAppointmentOwner)obj;
				if (scheduleAppointmentOwner.Visible)
				{
					this.b.Add(scheduleAppointmentOwner);
				}
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x06000071 RID: 113 RVA: 0x00003950 File Offset: 0x00001B50
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public ScheduleAppointmentOwnerCollection Owners
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000072 RID: 114 RVA: 0x00003958 File Offset: 0x00001B58
		[Browsable(false)]
		public ScheduleAppointmentCollection Appointments
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000073 RID: 115 RVA: 0x00003960 File Offset: 0x00001B60
		[Browsable(false)]
		public RecurrenceAppointmentCollection RecurrenceAppointments
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000074 RID: 116 RVA: 0x00003968 File Offset: 0x00001B68
		// (set) Token: 0x06000075 RID: 117 RVA: 0x00003970 File Offset: 0x00001B70
		[Category("Dates/Times")]
		[Localizable(true)]
		[Description("Represents the first visible date in the control")]
		public DateTime Date
		{
			get
			{
				return this.e;
			}
			set
			{
				if (this.e != value.Date)
				{
					if (!this.B())
					{
						return;
					}
					if (this.b != null)
					{
						this.b.c();
						this.b = null;
					}
					DateTime dateTime = this.e;
					this.e = value.Date;
					this.e = this.f(this.e);
					if (this.View == ScheduleView.DayView)
					{
						this.a.a();
						this.Dates.a(this.e.Date);
						this.ad = true;
						this.z = true;
						this.OnDatesChanged(EventArgs.Empty);
						this.ad = false;
						this.A();
					}
					else if (this.View == ScheduleView.WorkWeek)
					{
						this.K();
					}
					else
					{
						int num = (int)((this.e.Ticks - dateTime.Ticks) / 6048000000000L);
						this.b += num;
						JNSAZ jnsaz = base.o();
						jnsaz.d(jnsaz.j() + num);
						this.K();
					}
					if (this.View != ScheduleView.DayView)
					{
						this.A();
					}
					this.n = true;
					this.@as();
				}
			}
		}

		// Token: 0x06000076 RID: 118 RVA: 0x00003AA0 File Offset: 0x00001CA0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeDate()
		{
			return this.e != DateTime.Today;
		}

		// Token: 0x06000077 RID: 119 RVA: 0x00003AB2 File Offset: 0x00001CB2
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetDate()
		{
			this.Date = DateTime.Today;
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000078 RID: 120 RVA: 0x00003ABF File Offset: 0x00001CBF
		[Category("Dates/Times")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("Represents the collection of the dates displayed by this Schedule")]
		[Editor(typeof(CollectionEditor), typeof(UITypeEditor))]
		public DateCollection Dates
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x06000079 RID: 121 RVA: 0x00003AC7 File Offset: 0x00001CC7
		[Browsable(false)]
		[Obsolete("This property is obsolete. Use WorkingHourSchema.WorkingHoursRange property instead.")]
		[Description("Represents the collection of ScheduleHourRange object used to format the rows in the Schedule control.")]
		public ScheduleHourRangeCollection DayViewHourRanges
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x0600007A RID: 122 RVA: 0x00003ACF File Offset: 0x00001CCF
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public WorkingHoursSchema WorkingHourSchema
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x0600007B RID: 123 RVA: 0x00003AD7 File Offset: 0x00001CD7
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeDates()
		{
			return this.a == null && this.a == ScheduleView.DayView && this.a.Count > 1;
		}

		// Token: 0x0600007C RID: 124 RVA: 0x00003AFB File Offset: 0x00001CFB
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetDates()
		{
			this.a = new DateCollection(this);
			if (this.a != null)
			{
				this.a.a(this.a);
			}
			this.n = true;
			this.@as();
		}

		// Token: 0x0600007D RID: 125 RVA: 0x00003B2F File Offset: 0x00001D2F
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeDayViewHourRange()
		{
			return this.a == null && this.a.Count > 0;
		}

		// Token: 0x0600007E RID: 126 RVA: 0x00003B49 File Offset: 0x00001D49
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetDayViewHourRange()
		{
			this.a.Clear();
			base.Invalidate();
		}

		// Token: 0x0600007F RID: 127 RVA: 0x00003B5C File Offset: 0x00001D5C
		private new void a(object A_1, MouseEventArgs A_2)
		{
			base.OnMouseDoubleClick(A_2);
		}

		// Token: 0x06000080 RID: 128 RVA: 0x00003B65 File Offset: 0x00001D65
		private new void b(object A_1, MouseEventArgs A_2)
		{
			base.OnMouseClick(A_2);
		}

		// Token: 0x06000081 RID: 129 RVA: 0x00003B6E File Offset: 0x00001D6E
		private new void a(object A_1, EventArgs A_2)
		{
			this.OnDoubleClick(A_2);
		}

		// Token: 0x06000082 RID: 130 RVA: 0x00003B78 File Offset: 0x00001D78
		private void c(object A_1, MouseEventArgs A_2)
		{
			if (!base.DesignMode)
			{
				Point point = Cursor.Position;
				point = base.PointToClient(point);
				MouseEventArgs mouseEventArgs = new MouseEventArgs(A_2.Button, A_2.Clicks, point.X, point.Y, A_2.Delta);
				this.OnMouseDown(mouseEventArgs);
			}
		}

		// Token: 0x06000083 RID: 131 RVA: 0x00003BC8 File Offset: 0x00001DC8
		private void d(object A_1, MouseEventArgs A_2)
		{
			Point point = Cursor.Position;
			point = base.PointToClient(point);
			MouseEventArgs mouseEventArgs = new MouseEventArgs(A_2.Button, A_2.Clicks, point.X, point.Y, A_2.Delta);
			this.OnMouseUp(mouseEventArgs);
		}

		// Token: 0x06000084 RID: 132 RVA: 0x00003C10 File Offset: 0x00001E10
		private new void a(object A_1, DragEventArgs A_2)
		{
			Point point = Cursor.Position;
			point = base.PointToClient(point);
			DragEventArgs drgevent = new DragEventArgs(A_2.Data, A_2.KeyState, point.X, point.Y, A_2.AllowedEffect, A_2.Effect);
			this.OnDragOver(drgevent);
		}

		// Token: 0x06000085 RID: 133 RVA: 0x00003C60 File Offset: 0x00001E60
		private new void b(object A_1, DragEventArgs A_2)
		{
			Point point = Cursor.Position;
			point = base.PointToClient(point);
			DragEventArgs drgevent = new DragEventArgs(A_2.Data, A_2.KeyState, point.X, point.Y, A_2.AllowedEffect, A_2.Effect);
			this.OnDragDrop(drgevent);
		}

		// Token: 0x06000086 RID: 134 RVA: 0x00003CAE File Offset: 0x00001EAE
		private new void b(object A_1, EventArgs A_2)
		{
			this.OnClick(A_2);
		}

		// Token: 0x06000087 RID: 135 RVA: 0x00003CB8 File Offset: 0x00001EB8
		private void e(object A_1, MouseEventArgs A_2)
		{
			Point point = Cursor.Position;
			point = base.PointToClient(point);
			MouseEventArgs mouseEventArgs = new MouseEventArgs(A_2.Button, A_2.Clicks, point.X, point.Y, A_2.Delta);
			this.OnMouseMove(mouseEventArgs);
		}

		// Token: 0x06000088 RID: 136 RVA: 0x00003D00 File Offset: 0x00001F00
		private void c(object A_1, EventArgs A_2)
		{
			Point pt = Cursor.Position;
			pt = base.PointToClient(pt);
			if (!base.ClientRectangle.Contains(pt))
			{
				this.OnDragLeave(A_2);
			}
		}

		// Token: 0x06000089 RID: 137 RVA: 0x00003D34 File Offset: 0x00001F34
		private void d(object A_1, EventArgs A_2)
		{
			Point pt = Cursor.Position;
			pt = base.PointToClient(pt);
			if (!base.ClientRectangle.Contains(pt))
			{
				this.OnMouseLeave(A_2);
			}
		}

		// Token: 0x0600008A RID: 138 RVA: 0x00003D67 File Offset: 0x00001F67
		private new void a(object A_1, KeyPressEventArgs A_2)
		{
			this.OnKeyPress(A_2);
		}

		// Token: 0x0600008B RID: 139 RVA: 0x00003D70 File Offset: 0x00001F70
		private new void a(object A_1, KeyEventArgs A_2)
		{
			this.OnKeyDown(A_2);
		}

		// Token: 0x0600008C RID: 140 RVA: 0x00003D79 File Offset: 0x00001F79
		private new void b(object A_1, KeyEventArgs A_2)
		{
			this.OnKeyUp(A_2);
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x0600008D RID: 141 RVA: 0x00003D82 File Offset: 0x00001F82
		// (set) Token: 0x0600008E RID: 142 RVA: 0x00003D8C File Offset: 0x00001F8C
		[Category("Appearance")]
		[DefaultValue(ScheduleView.DayView)]
		[Description("Specifies the style used to display dates in a Schedule control.")]
		public ScheduleView View
		{
			get
			{
				return this.b;
			}
			set
			{
				if (!Enum.IsDefined(typeof(ScheduleView), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.b != value)
				{
					this.z = true;
					if (!this.B())
					{
						return;
					}
					base.Invalidate(true);
					foreach (object obj in this.f)
					{
						JNSAU jnsau = (JNSAU)obj;
						jnsau.a = Rectangle.Empty;
					}
					if (this.a == ScheduleView.DayView)
					{
						if (this.a != null)
						{
							this.a(this.a, true);
							this.a.Dispose();
							this.a = null;
							base.Controls.Remove(this.a);
							this.aF();
						}
						JNSY comparer = new JNSY();
						this.a.b.Sort(comparer);
						DateTime date = this.a.Start.Date;
						this.h = date;
						this.f = date;
						if (value == ScheduleView.WeekView || value == ScheduleView.MonthView)
						{
							if (this.a.End.Date == date || this.a.End.TimeOfDay != TimeSpan.Zero)
							{
								this.a(new DateRange(date, this.a.End.Date.AddDays(1.0)));
							}
							else
							{
								this.a(new DateRange(date, this.a.End.Date));
							}
						}
						else
						{
							this.h = this.h.Add(this.a.Start.TimeOfDay);
							this.f = this.h;
							this.a(new DateRange(date, date.AddMinutes((double)this.f)));
						}
					}
					else
					{
						if (this.e < this.j.Date)
						{
							this.e = this.j.Date;
						}
						if (this.e > this.i.Date)
						{
							this.e = this.i.Date;
						}
						JNST comparer2 = new JNST();
						this.a.b.Sort(comparer2);
						DateTime start = this.a.Start.Date.Add(this.c);
						this.h = start;
						this.f = start;
						this.a(new DateRange(start, start.AddMinutes((double)this.f)));
					}
					this.aG();
					if (value == ScheduleView.DayView || value == ScheduleView.WeekView)
					{
						this.a.a();
					}
					if (value == ScheduleView.WorkWeek)
					{
						this.m = true;
						value = ScheduleView.DayView;
						this.b = ScheduleView.WorkWeek;
						this.n = true;
						this.N = true;
						this.a = value;
						this.a(this.e);
					}
					else
					{
						this.m = false;
						this.b = value;
					}
					this.a = value;
					EventArgs eventArgs = new EventArgs();
					this.n = true;
					this.z();
					this.@as();
					if (this.a != ScheduleView.DayView)
					{
						this.K();
					}
					else if (this.b == ScheduleView.DayView)
					{
						this.a.a(this.e);
						this.aR();
					}
					this.OnViewChanged(eventArgs);
					this.A();
				}
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x0600008F RID: 143 RVA: 0x0000411C File Offset: 0x0000231C
		// (set) Token: 0x06000090 RID: 144 RVA: 0x00004124 File Offset: 0x00002324
		[Description("Specifies whether the Schedule should change its View property after clicking on the scroll button of the days.")]
		[DefaultValue(TriState.Empty)]
		public TriState ViewNavigationMode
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

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000091 RID: 145 RVA: 0x00004136 File Offset: 0x00002336
		// (set) Token: 0x06000092 RID: 146 RVA: 0x0000413E File Offset: 0x0000233E
		[DefaultValue(TriState.Empty)]
		[Description("Indicates whether a header for the weeks on month view should be displayed.")]
		public TriState ShowWeekHeaders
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
					if (this.a == ScheduleView.MonthView)
					{
						this.@as();
					}
				}
			}
		}

		// Token: 0x06000093 RID: 147 RVA: 0x0000415F File Offset: 0x0000235F
		internal new bool l()
		{
			if (this.a != null && this.a.Count > 1)
			{
				if (this.c == TriState.True)
				{
					return true;
				}
				if (this.c == TriState.Empty && base.VisualStyle == VisualStyle.Office2007)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000094 RID: 148 RVA: 0x00004196 File Offset: 0x00002396
		internal new void m()
		{
			base.Invalidate(true);
		}

		// Token: 0x06000095 RID: 149 RVA: 0x0000419F File Offset: 0x0000239F
		internal new ScheduleAppointment a(DateTime A_1, DateTime A_2, string A_3)
		{
			return this.CreateAppointmentInstance(A_1, A_2, A_3);
		}

		// Token: 0x06000096 RID: 150 RVA: 0x000041AA File Offset: 0x000023AA
		protected virtual ScheduleAppointment CreateAppointmentInstance(DateTime start, DateTime end, string text)
		{
			return new ScheduleAppointment(start, end, text);
		}

		// Token: 0x06000097 RID: 151 RVA: 0x000041B4 File Offset: 0x000023B4
		private new void a(ScheduleAppointment[] A_1, ScheduleAppointment A_2, DateTime A_3, JNSAY A_4)
		{
			if (base.VisualStyle == VisualStyle.Office2007)
			{
				this.b(A_1, A_2, A_3, A_4);
				return;
			}
			int num = (int)A_2.b(A_3).TotalMinutes;
			int num2 = (int)A_2.a(A_3).TotalMinutes;
			int num3 = (num2 % this.f + num) / this.f;
			int bottom = this.g;
			if (this.a != null)
			{
				bottom = this.a.Bottom;
			}
			if ((num2 % this.f + num) % this.f != 0)
			{
				num3++;
			}
			if (num3 == 0)
			{
				num3++;
			}
			int num4 = num2 / this.f;
			if (num4 + num3 > 1440)
			{
				num3 = 1440 - num4;
			}
			if (this.b(A_1, A_2, A_3))
			{
				for (int i = num4; i < num4 + num3; i++)
				{
					A_1.SetValue(A_2, i);
				}
				A_2.e = this.c.IndexOf(A_1);
				A_2.a(num4 * this.n + bottom - this.d.c() * this.n);
				A_2.b(num3 * this.n);
				this.a(A_2, A_3, num4, num3, A_4);
				return;
			}
			int num5 = this.c.IndexOf(A_1);
			if (num5 == this.c.Count - 1)
			{
				ScheduleAppointment[] array = new ScheduleAppointment[A_1.Length];
				this.c.Add(array);
				this.a(array, A_2, A_3, A_4);
				return;
			}
			this.a((ScheduleAppointment[])this.c[num5 + 1], A_2, A_3, A_4);
		}

		// Token: 0x06000098 RID: 152 RVA: 0x00004340 File Offset: 0x00002540
		private new void b(ScheduleAppointment[] A_1, ScheduleAppointment A_2, DateTime A_3, JNSAY A_4)
		{
			int val = (int)A_2.b(A_3).TotalMinutes;
			int num = (int)A_2.a(A_3).TotalMinutes;
			int num2 = Math.Max(val, this.f);
			int num3 = this.g;
			if (this.a != null)
			{
				num3 = this.a.Bottom;
			}
			num3--;
			if (num2 == 0)
			{
				num2++;
			}
			int num4 = num;
			if (num4 + num2 > 1440)
			{
				num2 = 1440 - num4;
			}
			if (this.a(A_1, A_2, A_3))
			{
				for (int i = num4; i < num4 + num2; i++)
				{
					A_1.SetValue(A_2, i);
				}
				A_2.e = this.c.IndexOf(A_1);
				A_2.a((int)((double)num4 / (double)this.f * (double)this.n + (double)num3 - (double)(this.d.c() * this.n)));
				int num5 = Math.Max(val, this.MinuteInterval);
				A_2.b((int)Math.Round((double)num5 / (double)this.MinuteInterval * (double)this.n));
				this.a(A_2, A_3, num4, num2, A_4);
				return;
			}
			int num6 = this.c.IndexOf(A_1);
			if (num6 == this.c.Count - 1)
			{
				ScheduleAppointment[] array = new ScheduleAppointment[A_1.Length];
				this.c.Add(array);
				this.b(array, A_2, A_3, A_4);
				return;
			}
			this.b((ScheduleAppointment[])this.c[num6 + 1], A_2, A_3, A_4);
		}

		// Token: 0x06000099 RID: 153 RVA: 0x000044C8 File Offset: 0x000026C8
		internal new void n()
		{
			if (this.a != ScheduleView.DayView)
			{
				JNST comparer = new JNST();
				this.d.Sort(comparer);
				return;
			}
			foreach (object obj in this.a)
			{
				JNSF jnsf = (JNSF)obj;
				JNSY comparer2 = new JNSY();
				jnsf.a().Sort(comparer2);
			}
		}

		// Token: 0x0600009A RID: 154 RVA: 0x0000454C File Offset: 0x0000274C
		private new void o()
		{
			try
			{
				if (base.Created)
				{
					int num = (int)(this.a * (Interval)24);
					if (base.VisualStyle == VisualStyle.Office2007)
					{
						num = 1440;
					}
					bool flag = false;
					bool flag2 = false;
					if (this.n)
					{
						this.ag();
						this.n = false;
					}
					else
					{
						this.n();
					}
					try
					{
						foreach (object obj in this.f)
						{
							JNSAU jnsau = (JNSAU)obj;
							jnsau.a = Rectangle.Empty;
							jnsau.a();
						}
					}
					catch
					{
					}
					Rectangle clientRectangle = base.ClientRectangle;
					clientRectangle.Y += this.g;
					clientRectangle.Height -= this.g;
					foreach (object obj2 in this.a)
					{
						JNSAY jnsay = (JNSAY)obj2;
						jnsay.a(false);
						jnsay.b(false);
						this.c = new ArrayList();
						this.a = new ScheduleAppointment[num];
						this.c.Add(this.a);
						ArrayList arrayList;
						if (this.ap())
						{
							arrayList = this.a.a(jnsay.a(), jnsay.a()).a();
						}
						else if (this.CurrentOwner == null)
						{
							arrayList = this.a.a(jnsay.a()).a();
						}
						else
						{
							arrayList = this.a.a(jnsay.a(), this.CurrentOwner).a();
						}
						this.d = arrayList;
						foreach (object obj3 in arrayList)
						{
							ScheduleAppointment scheduleAppointment = (ScheduleAppointment)obj3;
							if ((!this.r || scheduleAppointment.c() < 24) && scheduleAppointment.StartTime.Date <= jnsay.a())
							{
								this.a(this.a, scheduleAppointment, jnsay.a(), jnsay);
							}
						}
						foreach (object obj4 in this.f)
						{
							JNSAU jnsau2 = (JNSAU)obj4;
							if (!(jnsau2.a != jnsay.a()) && jnsau2.a() == jnsay.a())
							{
								ScheduleAppointment scheduleAppointment2 = jnsau2.a();
								int num2 = 0;
								int num3 = scheduleAppointment2.e;
								int num4 = scheduleAppointment2.e + 1;
								while (num4 < this.c.Count && this.b((ScheduleAppointment[])this.c[num4], scheduleAppointment2, jnsay.a()))
								{
									num3 = num4;
									num4++;
								}
								num2 = jnsay.a.Width + this.a;
								int num5 = jnsay.a.Left - this.a;
								if (base.VisualStyle == VisualStyle.Office2007)
								{
									num2 -= 11;
									num5++;
								}
								int num6 = num2 / this.c.Count;
								if (num6 < 10)
								{
									if (num3 > num2 / 10)
									{
										num3 = num2 / 10;
									}
									num6 = 10;
								}
								num2 = num6 * (num3 - scheduleAppointment2.e + 1) - this.a;
								num5 += num6 * scheduleAppointment2.e;
								Rectangle rectangle = new Rectangle(num5, scheduleAppointment2.a(), num2, scheduleAppointment2.b());
								if (scheduleAppointment2.a() < this.g + base.ClientRectangle.Top)
								{
									jnsau2.o = false;
								}
								else
								{
									jnsau2.o = true;
								}
								rectangle = Rectangle.Intersect(clientRectangle, rectangle);
								if (rectangle.Height <= 0 || rectangle.Right > jnsay.a.Right)
								{
									goto IL_412;
								}
								jnsau2.a = rectangle;
								if (this.a != null && this.a.a == jnsau2.a())
								{
									using (Graphics graphics = base.CreateGraphics())
									{
										jnsau2.a(graphics, this.a);
										goto IL_41E;
									}
									goto IL_412;
								}
								IL_41E:
								if (num2 > 0 && scheduleAppointment2.b() > 0)
								{
									if (scheduleAppointment2.a() >= this.i())
									{
										jnsay.b(true);
										flag = true;
									}
									else if (scheduleAppointment2.a() + scheduleAppointment2.b() <= this.g + 5 + base.ClientRectangle.Top)
									{
										jnsay.a(true);
										flag2 = true;
									}
								}
								jnsay.a(this.c.Count);
								continue;
								IL_412:
								jnsau2.a = Rectangle.Empty;
								goto IL_41E;
							}
						}
					}
					if (base.VisualStyle != VisualStyle.Office2007)
					{
						if (flag2)
						{
							this.a(this.a[0], 1, new Rectangle(this.p - 24, this.g + 2, 20, 8), HiddenAppointmentMode.Manual);
						}
						if (flag)
						{
							this.a(this.a[0], -1, new Rectangle(this.p - 24, this.i() - 9, 20, 8), HiddenAppointmentMode.Manual);
						}
					}
					else
					{
						foreach (object obj5 in this.a)
						{
							JNSAY jnsay2 = (JNSAY)obj5;
							if (jnsay2.a())
							{
								Rectangle bounds = new Rectangle(jnsay2.a.Right - 16, jnsay2.a.Top + 2, 13, 13);
								jnsay2.c = new JNSBC(jnsay2.a(), bounds);
							}
							else
							{
								jnsay2.c = null;
							}
							if (jnsay2.b())
							{
								Rectangle bounds2 = new Rectangle(jnsay2.a.Right - 16, jnsay2.a.Bottom - 15, 13, 13);
								jnsay2.b = new JNSBC(jnsay2.a(), bounds2);
							}
							else
							{
								jnsay2.b = null;
							}
						}
					}
					this.aH();
					this.f(0);
					this.aG();
					this.u = 0;
					foreach (object obj6 in this.f)
					{
						JNSAU jnsau3 = (JNSAU)obj6;
						if (jnsau3.a.Left > this.p - 6)
						{
							jnsau3.f();
							if (jnsau3.a.Bottom > clientRectangle.Bottom)
							{
								jnsau3.a.Height = clientRectangle.Bottom - jnsau3.a.Top;
								jnsau3.p = false;
							}
							else
							{
								jnsau3.p = true;
							}
							jnsau3.c = true;
						}
						else
						{
							jnsau3.a = Rectangle.Empty;
						}
						if (jnsau3.a.Right > base.ClientRectangle.Right)
						{
							jnsau3.a = Rectangle.Empty;
						}
					}
					this.c = null;
					if (this.a != null)
					{
						this.a.BringToFront();
					}
					this.O = false;
					if (this.a == ScheduleView.DayView)
					{
						if (this.f.Count == 0 && this.g.Count == 0 && base.VisualStyle == VisualStyle.Office2007 && this.ShowFindAppointmentButtons)
						{
							using (Graphics graphics2 = base.CreateGraphics())
							{
								this.h(graphics2);
								goto IL_7A1;
							}
						}
						this.L();
					}
					IL_7A1:;
				}
			}
			catch
			{
			}
		}

		// Token: 0x0600009B RID: 155 RVA: 0x00004DF4 File Offset: 0x00002FF4
		private void p()
		{
			foreach (object obj in this.a)
			{
				JNSAY jnsay = (JNSAY)obj;
				if (jnsay.e())
				{
					if (base.VisualStyle == VisualStyle.Office2007)
					{
						Rectangle rectangle = new Rectangle(jnsay.a.Right - 16, jnsay.a.Bottom - 15, 13, 13);
						jnsay.b(true);
						jnsay.b = new JNSBC(jnsay.a(), rectangle);
					}
					else
					{
						Rectangle rectangle = new Rectangle(jnsay.a.Right - 21, jnsay.a.Bottom - 9, 20, 8);
						this.a(jnsay.a(), -1, rectangle, this.a);
					}
				}
				else
				{
					jnsay.b(false);
					jnsay.b = null;
				}
			}
			this.aG();
			this.u = 0;
		}

		// Token: 0x0600009C RID: 156 RVA: 0x00004EFC File Offset: 0x000030FC
		private new int a(int A_1, int A_2)
		{
			foreach (object obj in this.g)
			{
				JNSAU jnsau = (JNSAU)obj;
				if (jnsau.a.Contains(A_1, A_2))
				{
					A_2 += this.n + this.e;
					return this.a(A_1, A_2);
				}
			}
			return A_2;
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x0600009D RID: 157 RVA: 0x00004F7C File Offset: 0x0000317C
		// (set) Token: 0x0600009E RID: 158 RVA: 0x00004F84 File Offset: 0x00003184
		[Category("Appearance")]
		[DefaultValue(HourEvenOdd.None)]
		[Description("The mode of the alternating backcolor on day view")]
		public HourEvenOdd HourEvenOdd
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(HourEvenOdd), value))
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

		// Token: 0x0600009F RID: 159 RVA: 0x00004FBC File Offset: 0x000031BC
		private new void a(JNSAU A_1, DateTime A_2)
		{
			int num = this.a.c;
			int num2 = 0;
			int num3 = this.a;
			int num4 = this.p - this.a - this.s * num;
			num4 += num3;
			ScheduleAppointment scheduleAppointment = A_1.a();
			DateTime endTime = scheduleAppointment.EndTime;
			foreach (object obj in this.a)
			{
				JNSAY jnsay = (JNSAY)obj;
				if (jnsay.a().a(scheduleAppointment.Owner))
				{
					DateTime dateTime = jnsay.a();
					bool flag = dateTime == scheduleAppointment.StartTime.Date;
					bool flag2 = dateTime <= endTime && dateTime.AddDays(1.0) >= endTime;
					if (A_2 <= dateTime && scheduleAppointment.EndTime > dateTime)
					{
						num2 += num;
						if (num2 > 0)
						{
							num2 -= num3 * 2;
							if (this.a == 0)
							{
								if (flag)
								{
									num4 += 5;
									num2 -= 5;
								}
								if (flag2)
								{
									num2 -= 5;
								}
								else
								{
									num2--;
								}
							}
							this.a(A_1, num2, flag, flag2, num4);
							if (jnsay.a() < this.a[this.a.Count - 1].Date && jnsay.a() < scheduleAppointment.c.Date)
							{
								JNSAU a_ = this.k(scheduleAppointment);
								this.a(a_, jnsay.a().AddDays(1.0));
							}
							break;
						}
					}
					else
					{
						num4 += num;
					}
				}
				else
				{
					num4 += num;
				}
			}
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x000051C0 File Offset: 0x000033C0
		private new void a(JNSAU A_1, int A_2, bool A_3, bool A_4, int A_5)
		{
			int num = this.n + base.ClientRectangle.Top + 1;
			if (this.ap() && this.Z)
			{
				num += this.n;
			}
			num -= this.d * this.n;
			this.i = this.a(A_5, num);
			A_1.a = new Rectangle(A_5, this.i, A_2, this.n);
			if (this.a != null && this.a.a == A_1.a())
			{
				using (Graphics graphics = base.CreateGraphics())
				{
					A_1.a(graphics, this.a);
				}
			}
			A_1.c(A_3);
			A_1.f(A_4);
			if (!A_3)
			{
				A_1.e(true);
			}
			if (!A_4)
			{
				A_1.d(true);
			}
			if (A_1.a.Right >= this.p)
			{
				A_1.c = true;
			}
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x000052C0 File Offset: 0x000034C0
		private new void a(JNSAU A_1)
		{
			if (this.ap())
			{
				this.a(A_1, A_1.a().d.Date);
				return;
			}
			int num = this.a.c;
			int num2 = 0;
			int num3 = this.a;
			int num4 = this.p - this.a;
			num4 += num3;
			ScheduleAppointment scheduleAppointment = A_1.a();
			DateTime endTime = scheduleAppointment.EndTime;
			bool flag = false;
			bool flag2 = false;
			DateTime date = scheduleAppointment.StartTime.Date;
			DateTime t = this.a.a(0).a();
			if (this.DayColumns < this.a.Count && this.B > 0 && this.s > 0)
			{
				t = this.a.a(this.s).a();
			}
			foreach (object obj in this.a.b())
			{
				DateTime dateTime = (DateTime)obj;
				if (dateTime >= t)
				{
					if (scheduleAppointment.StartTime.Date <= dateTime && scheduleAppointment.EndTime > dateTime)
					{
						num2 += num;
					}
					else if (scheduleAppointment.StartTime.Date > dateTime)
					{
						num4 += num;
					}
					if (dateTime == date)
					{
						flag = true;
					}
					if (dateTime <= endTime && dateTime.AddDays(1.0) >= endTime)
					{
						flag2 = true;
					}
				}
			}
			num2 -= num3 * 2;
			if (this.a == 0)
			{
				if (flag)
				{
					num4 += 5;
					num2 -= 5;
				}
				if (flag2)
				{
					num2 -= 5;
				}
				else
				{
					num2--;
				}
			}
			int num5 = this.n + base.ClientRectangle.Top + 1;
			if (this.ap() && this.Z)
			{
				num5 += this.n;
			}
			num5 -= this.d * (this.n + this.e);
			this.i = this.a(num4, num5);
			A_1.a = new Rectangle(num4, this.i, num2, this.n);
			if (this.a != null && this.a.a == A_1.a())
			{
				using (Graphics graphics = base.CreateGraphics())
				{
					A_1.a(graphics, this.a);
				}
			}
			A_1.c(flag);
			A_1.f(flag2);
			if (!flag)
			{
				A_1.e(true);
			}
			if (!flag2)
			{
				A_1.d(true);
			}
			A_1.c = true;
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x0000558C File Offset: 0x0000378C
		internal new bool a(ScheduleAppointment[] A_1, ScheduleAppointment A_2, DateTime A_3)
		{
			int val = (int)A_2.b(A_3).TotalMinutes;
			int num = (int)A_2.a(A_3).TotalMinutes;
			int num2 = Math.Max(val, this.f);
			if (num2 == 0)
			{
				num2++;
			}
			int num3 = num;
			if (num2 + num3 > A_1.Length)
			{
				num2 = A_1.Length - num3;
			}
			for (int i = num3; i < num3 + num2; i++)
			{
				if (A_1[i] != null)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x000055FC File Offset: 0x000037FC
		internal new bool b(ScheduleAppointment[] A_1, ScheduleAppointment A_2, DateTime A_3)
		{
			if (base.VisualStyle == VisualStyle.Office2007)
			{
				return this.a(A_1, A_2, A_3);
			}
			int num = (int)A_2.b(A_3).TotalMinutes;
			int num2 = (int)A_2.a(A_3).TotalMinutes;
			int num3 = (num2 % this.f + num) / this.f;
			if ((num2 % this.f + num) % this.f != 0)
			{
				num3++;
			}
			if (num3 == 0)
			{
				num3++;
			}
			int num4 = num2 / this.f;
			if (num3 + num4 > A_1.Length)
			{
				num3 = A_1.Length - num4;
			}
			for (int i = num4; i < num4 + num3; i++)
			{
				if (A_1[i] != null)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x000056A4 File Offset: 0x000038A4
		internal new int a(DayOfWeek A_1)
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

		// Token: 0x060000A5 RID: 165 RVA: 0x000056E4 File Offset: 0x000038E4
		internal new int a(ScheduleDayOfWeek A_1)
		{
			if (A_1 <= ScheduleDayOfWeek.Wednesday)
			{
				switch (A_1)
				{
				case ScheduleDayOfWeek.Monday:
					return 2;
				case ScheduleDayOfWeek.Sunday | ScheduleDayOfWeek.Monday:
					break;
				case ScheduleDayOfWeek.Tuesday:
					return 3;
				default:
					if (A_1 == ScheduleDayOfWeek.Wednesday)
					{
						return 4;
					}
					break;
				}
			}
			else
			{
				if (A_1 == ScheduleDayOfWeek.Thursday)
				{
					return 5;
				}
				if (A_1 == ScheduleDayOfWeek.Friday)
				{
					return 6;
				}
				if (A_1 == ScheduleDayOfWeek.Saturday)
				{
					return 7;
				}
			}
			return 1;
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x00005730 File Offset: 0x00003930
		private new int b(int A_1, int A_2)
		{
			foreach (object obj in this.f)
			{
				JNSAU jnsau = (JNSAU)obj;
				if (jnsau.a.Contains(A_1, A_2 + 1))
				{
					A_2 += this.n + this.e;
					return this.b(A_1, A_2);
				}
			}
			return A_2;
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x000057B4 File Offset: 0x000039B4
		private new void q()
		{
			if (!base.Created)
			{
				return;
			}
			foreach (object obj in this.a)
			{
				JNSAY jnsay = (JNSAY)obj;
				jnsay.e(false);
			}
			foreach (object obj2 in this.f)
			{
				JNSAU jnsau = (JNSAU)obj2;
				jnsau.a = Rectangle.Empty;
				jnsau.a();
			}
			if (this.n)
			{
				DateRange a_ = new DateRange(this.a.a(0).a(), this.a.a(this.a.Count - 1).a().AddDays(1.0));
				if (this.ap() || this.CurrentOwner != null)
				{
					this.d = this.a.a(a_, true, this.b);
				}
				else
				{
					this.d = this.a.a(a_, true);
				}
				this.n = false;
			}
			else
			{
				this.n();
			}
			foreach (object obj3 in this.d)
			{
				ScheduleAppointment scheduleAppointment = (ScheduleAppointment)obj3;
				foreach (object obj4 in this.a)
				{
					JNSAY jnsay2 = (JNSAY)obj4;
					DateTime dateTime = scheduleAppointment.EndTime;
					if (dateTime > scheduleAppointment.StartTime && dateTime.TimeOfDay.TotalHours == 0.0)
					{
						dateTime = dateTime.Subtract(new TimeSpan(24, 0, 0));
					}
					if (jnsay2.a() >= scheduleAppointment.StartTime.Date && jnsay2.a() <= dateTime)
					{
						int left = jnsay2.a.Left;
						int a_2 = jnsay2.a.Top + this.n + this.e;
						JNSAU jnsau2 = this.a(left, a_2, jnsay2, scheduleAppointment, this.WeekFont, false);
						if (jnsau2 != null)
						{
							jnsau2.a = new Rectangle(jnsay2.a.Left + 4, jnsau2.d, jnsay2.a.Width - 8, this.n);
							if (jnsay2.a() != scheduleAppointment.StartTime.Date)
							{
								jnsau2.c(false);
							}
							if (jnsay2.a() != dateTime.Date)
							{
								jnsau2.f(false);
							}
							if (this.a != null && this.a.a == jnsau2.a())
							{
								using (Graphics graphics = base.CreateGraphics())
								{
									jnsau2.a(graphics, this.a);
								}
							}
						}
					}
				}
			}
			this.aH();
			this.p();
			this.f(0);
			this.O = false;
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x060000A8 RID: 168 RVA: 0x00005B8C File Offset: 0x00003D8C
		// (set) Token: 0x060000A9 RID: 169 RVA: 0x00005B94 File Offset: 0x00003D94
		[Description("Represents the text on the find next appointmnet button")]
		[DefaultValue("Next Appointment")]
		public string NextAppointmentText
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
					this.m();
				}
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060000AA RID: 170 RVA: 0x00005BB1 File Offset: 0x00003DB1
		// (set) Token: 0x060000AB RID: 171 RVA: 0x00005BB9 File Offset: 0x00003DB9
		[Description("Represents the text on the find previous appointmnet button")]
		[DefaultValue("Previous Appointment")]
		public string PreviousAppointmentText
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
					this.m();
				}
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060000AC RID: 172 RVA: 0x00005BD6 File Offset: 0x00003DD6
		// (set) Token: 0x060000AD RID: 173 RVA: 0x00005BDE File Offset: 0x00003DDE
		[Description("Represents the text on the new appointment button")]
		[DefaultValue("Click to add appointment")]
		public string NewAppointmentText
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
					base.Invalidate();
				}
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060000AE RID: 174 RVA: 0x00005BFB File Offset: 0x00003DFB
		// (set) Token: 0x060000AF RID: 175 RVA: 0x00005C03 File Offset: 0x00003E03
		[DefaultValue("From")]
		[Description("Represents the text on the all-day appointments used to specify the start time of the Appointment")]
		public string FromText
		{
			get
			{
				return this.e;
			}
			set
			{
				if (this.e != value)
				{
					this.e = value;
					base.Invalidate();
				}
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060000B0 RID: 176 RVA: 0x00005C20 File Offset: 0x00003E20
		// (set) Token: 0x060000B1 RID: 177 RVA: 0x00005C28 File Offset: 0x00003E28
		[Description("Represents the text on the all-day appointments used to specify the end time of the Appointment")]
		[DefaultValue("To")]
		public string ToText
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
					base.Invalidate();
				}
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060000B2 RID: 178 RVA: 0x00005C45 File Offset: 0x00003E45
		// (set) Token: 0x060000B3 RID: 179 RVA: 0x00005C4D File Offset: 0x00003E4D
		[Description("Indicates the custom date-time format string for the header in the Schedule")]
		[Category("Dates/Times")]
		[DefaultValue("")]
		public string CustomDateFormat
		{
			get
			{
				return this.g;
			}
			set
			{
				if (this.g != value)
				{
					this.g = value;
					this.@as();
				}
			}
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x00005C6C File Offset: 0x00003E6C
		private new bool a(Graphics A_1)
		{
			if (this.a != null)
			{
				this.a.b = false;
			}
			foreach (object obj in this.g)
			{
				JNSAU jnsau = (JNSAU)obj;
				jnsau.c = false;
				jnsau.a = Rectangle.Empty;
				jnsau.a();
			}
			if (!this.r)
			{
				if (this.e == null)
				{
					this.e = new ArrayList();
				}
				else
				{
					this.e.Clear();
				}
				return false;
			}
			if (this.n)
			{
				DateRange a_ = new DateRange(this.a.a(0).a(), this.a.a(this.a.Count - 1).a());
				if (!this.ap() && this.CurrentOwner != null)
				{
					this.e = this.a.a(a_, false, this.b);
				}
				else
				{
					this.e = this.a.a(a_, false);
				}
			}
			else
			{
				JNSY comparer = new JNSY();
				this.e.Sort(comparer);
			}
			foreach (object obj2 in this.e)
			{
				ScheduleAppointment scheduleAppointment = (ScheduleAppointment)obj2;
				if (scheduleAppointment.c() >= 24)
				{
					JNSAU jnsau2 = this.k(scheduleAppointment);
					if (jnsau2 != null)
					{
						this.a(jnsau2);
						if (jnsau2.a.Left + 1 < this.p - this.e || jnsau2.a.Left + 1 > base.ClientRectangle.Right)
						{
							jnsau2.a = Rectangle.Empty;
						}
						if (this.a != null)
						{
							this.a.Invalidate();
						}
					}
				}
			}
			if (this.a != null && this.d())
			{
				this.a.a = true;
				this.a.Invalidate();
			}
			this.aF();
			this.v = 0;
			int num = this.I() + 2;
			if (this.g < num)
			{
				this.g = num;
				if (this.a != null)
				{
					this.a.Height = this.g;
					this.g(A_1);
					return true;
				}
			}
			return false;
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060000B5 RID: 181 RVA: 0x00005EE8 File Offset: 0x000040E8
		// (set) Token: 0x060000B6 RID: 182 RVA: 0x00005EF0 File Offset: 0x000040F0
		[Description("Determines the default AlphaMode used in format styles with AlphaMode empty.")]
		[Category("Appearance")]
		[DefaultValue(AlphaMode.Opaque)]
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

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x060000B7 RID: 183 RVA: 0x00005F43 File Offset: 0x00004143
		// (set) Token: 0x060000B8 RID: 184 RVA: 0x00005F4B File Offset: 0x0000414B
		[Description("Represents the default BackColorAlphaMode used in format styles with BackColorAlphaMode empty.")]
		[DefaultValue(AlphaMode.Empty)]
		[Category("Appearance")]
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

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x060000B9 RID: 185 RVA: 0x00005F80 File Offset: 0x00004180
		// (set) Token: 0x060000BA RID: 186 RVA: 0x00005F88 File Offset: 0x00004188
		[Category("Appearance")]
		[DefaultValue(AlphaMode.Empty)]
		[Description("Represents the default ForeColorAlphaMode used in format styles with ForeColorAlphaMode empty.")]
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

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x060000BB RID: 187 RVA: 0x00005FBD File Offset: 0x000041BD
		// (set) Token: 0x060000BC RID: 188 RVA: 0x00005FC5 File Offset: 0x000041C5
		[Description("Determines the default alpha level used in format styles with Alpha property empty.")]
		[DefaultValue(255)]
		[Category("Appearance")]
		public int DefaultAlpha
		{
			get
			{
				return this.j;
			}
			set
			{
				if (value < 0 || value > 255)
				{
					throw new ArgumentOutOfRangeException();
				}
				if (this.j != value)
				{
					this.j = value;
					base.Invalidate();
				}
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x060000BD RID: 189 RVA: 0x00005FEF File Offset: 0x000041EF
		// (set) Token: 0x060000BE RID: 190 RVA: 0x00005FF7 File Offset: 0x000041F7
		[DefaultValue(true)]
		[Description("Indicates whether the Tab key is handled by the control to select items.")]
		[Category("Behavior")]
		public bool AcceptsTab
		{
			get
			{
				return this.o;
			}
			set
			{
				this.o = value;
			}
		}

		// Token: 0x060000BF RID: 191 RVA: 0x00006000 File Offset: 0x00004200
		internal new void a(Graphics A_1, Rectangle A_2, Rectangle A_3, Image A_4, Rectangle A_5)
		{
			Rectangle rectangle = Rectangle.Intersect(A_5, A_2);
			if (rectangle.Width == 0 || rectangle.Height == 0)
			{
				return;
			}
			Brush brush;
			if (this.a == ScheduleView.MonthView && base.VisualStyle == VisualStyle.Office2007)
			{
				brush = new SolidBrush(this.aM().u);
			}
			else
			{
				brush = new SolidBrush(this.s());
			}
			A_1.FillRectangle(brush, rectangle);
			brush.Dispose();
			rectangle = Rectangle.Intersect(A_5, A_3);
			if (rectangle.Width == 0 || rectangle.Height == 0)
			{
				return;
			}
			if (A_4 != null)
			{
				switch (this.a)
				{
				case ImageDrawMode.Stretched:
					JNSW.c(A_1, A_4, A_3, rectangle);
					break;
				case ImageDrawMode.Tiled:
					JNSW.a(A_1, A_4, A_3, rectangle);
					break;
				case ImageDrawMode.Centered:
					JNSW.b(A_1, A_4, A_3, rectangle);
					break;
				}
			}
			if (this.WatermarkImage.Image != null)
			{
				this.a.a(A_1, A_3);
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x060000C0 RID: 192 RVA: 0x000060E3 File Offset: 0x000042E3
		[Description("Indicates how to draw a watermark image in the background.")]
		[TypeConverter(typeof(ExpandableObjectConverter))]
		[Category("Appearance")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public ScheduleWatermarkImage WatermarkImage
		{
			get
			{
				if (this.a == null)
				{
					this.a = new ScheduleWatermarkImage(this);
				}
				return this.a;
			}
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x000060FF File Offset: 0x000042FF
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeWatermarkImage()
		{
			return this.a != null && this.a.ShouldSerialize();
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x00006116 File Offset: 0x00004316
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetWatermarkImage()
		{
			this.WatermarkImage.Reset();
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x060000C3 RID: 195 RVA: 0x00006123 File Offset: 0x00004323
		// (set) Token: 0x060000C4 RID: 196 RVA: 0x0000612B File Offset: 0x0000432B
		[Description("Specifies how the background image of the Schedule is drawn")]
		[DefaultValue(ImageDrawMode.Stretched)]
		[Category("Appearance")]
		public ImageDrawMode BackgroundImageDrawMode
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(ImageDrawMode), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value != this.a)
				{
					this.a = value;
					base.Invalidate(this.b);
				}
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x060000C5 RID: 197 RVA: 0x00006166 File Offset: 0x00004366
		// (set) Token: 0x060000C6 RID: 198 RVA: 0x0000616E File Offset: 0x0000436E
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

		// Token: 0x060000C7 RID: 199 RVA: 0x00006177 File Offset: 0x00004377
		internal Color r()
		{
			if (this.ForeColor == SystemColors.ControlText && base.f() != null)
			{
				return base.f().ControlTextColor;
			}
			return base.ForeColor;
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x000061A5 File Offset: 0x000043A5
		internal Color s()
		{
			if (!this.ShouldSerializeBackColor() && base.f() != null)
			{
				return base.f().WindowColor;
			}
			return this.BackColor;
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x000061CC File Offset: 0x000043CC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeBackColor()
		{
			return !this.BackColor.Equals(SystemColors.Window);
		}

		// Token: 0x060000CA RID: 202 RVA: 0x000061FA File Offset: 0x000043FA
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new void ResetBackColor()
		{
			this.BackColor = SystemColors.Window;
		}

		// Token: 0x060000CB RID: 203 RVA: 0x00006207 File Offset: 0x00004407
		internal JNSBC t()
		{
			return this.a;
		}

		// Token: 0x060000CC RID: 204 RVA: 0x00006210 File Offset: 0x00004410
		internal new void a(JNSBC A_1)
		{
			if (this.a != A_1)
			{
				if (this.a != null)
				{
					this.a.a(false);
				}
				this.a = A_1;
				if (this.a != null)
				{
					this.a.a(true);
					this.a(null);
				}
				base.Invalidate(true);
			}
		}

		// Token: 0x060000CD RID: 205 RVA: 0x00006263 File Offset: 0x00004463
		internal JNSBC u()
		{
			return this.c;
		}

		// Token: 0x060000CE RID: 206 RVA: 0x0000626C File Offset: 0x0000446C
		internal new void b(JNSBC A_1)
		{
			if (this.c != A_1)
			{
				if (this.c != null)
				{
					this.c.b(false);
				}
				this.c = A_1;
				if (this.c != null)
				{
					this.c.b(true);
				}
				base.Invalidate(true);
			}
		}

		// Token: 0x060000CF RID: 207 RVA: 0x000062B8 File Offset: 0x000044B8
		internal JNSBC v()
		{
			return this.b;
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x000062C0 File Offset: 0x000044C0
		internal void c(JNSBC A_1)
		{
			if (this.b != A_1)
			{
				if (this.b != null)
				{
					this.b.a(false);
				}
				this.b = A_1;
				if (this.b != null)
				{
					this.b.a(true);
					this.a(null);
				}
				base.Invalidate(true);
			}
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x00006314 File Offset: 0x00004514
		private new void a(DateTime A_1)
		{
			int num = this.a(this.FirstDayOfWeek);
			num--;
			int dayOfWeek = (int)A_1.DayOfWeek;
			int num2;
			if (dayOfWeek > num)
			{
				num2 = dayOfWeek - num;
			}
			else if (dayOfWeek == num)
			{
				num2 = 0;
			}
			else
			{
				num2 = 7 - (num - dayOfWeek);
			}
			if (A_1.Date.AddDays((double)(-(double)num2)) < this.f(this.j))
			{
				this.Date = A_1.AddDays(1.0);
				return;
			}
			A_1 = A_1.Date.AddDays((double)(-(double)num2));
			DateTime t = A_1.AddDays(7.0);
			this.a.a();
			while (A_1 < t)
			{
				if ((JNSW.a(A_1.DayOfWeek) & this.a) != (ScheduleDayOfWeek)0 && !this.a.Contains(A_1.Date))
				{
					this.a.a(A_1);
				}
				A_1 = A_1.AddDays(1.0);
			}
			if (this.a[this.a.Count - 1].Date > this.e(this.i) && this.a[0].AddDays(-7.0) > this.f(this.Date))
			{
				this.Date = this.Date.AddDays(-1.0);
				return;
			}
			this.e = this.a[0];
			this.z = true;
			this.OnDatesChanged(EventArgs.Empty);
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x000064BC File Offset: 0x000046BC
		private bool w()
		{
			if (this.a == ScheduleView.DayView)
			{
				foreach (object obj in this.a)
				{
					if ((JNSW.a(((DateTime)obj).DayOfWeek) & this.a) == (ScheduleDayOfWeek)0)
					{
						return false;
					}
				}
				return false;
			}
			return false;
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x00006534 File Offset: 0x00004734
		public bool IsValidRange()
		{
			DateTime dateTime = this.a[0];
			for (int i = 1; i < this.a.Count; i++)
			{
				DateTime d = this.a[i];
				if (d != dateTime.AddDays(1.0))
				{
					return false;
				}
				dateTime = dateTime.AddDays(1.0);
			}
			return true;
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x060000D4 RID: 212 RVA: 0x000065A0 File Offset: 0x000047A0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public DateRange DateRange
		{
			get
			{
				if (this.a.Count > 0)
				{
					return new DateRange(this.a[0], this.a[this.a.Count - 1]);
				}
				return new DateRange(DateTime.MinValue, DateTime.MinValue);
			}
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x000065F4 File Offset: 0x000047F4
		private void x()
		{
			if (!base.Created)
			{
				return;
			}
			long ticks = DateTime.Now.Ticks;
			int num = this.n;
			foreach (object obj in this.a)
			{
				JNSAY jnsay = (JNSAY)obj;
				jnsay.e(false);
			}
			foreach (object obj2 in this.f)
			{
				JNSAU jnsau = (JNSAU)obj2;
				jnsau.a = Rectangle.Empty;
				jnsau.a();
			}
			if (this.n)
			{
				DateRange a_ = new DateRange(this.a.a(0).a(), this.a.a(this.a.Count - 1).a());
				if (this.ap() || this.CurrentOwner != null)
				{
					this.d = this.a.a(a_, true, this.b);
				}
				else
				{
					this.d = this.a.a(a_, true);
				}
				this.n = false;
			}
			else
			{
				this.n();
			}
			foreach (object obj3 in this.d)
			{
				ScheduleAppointment scheduleAppointment = (ScheduleAppointment)obj3;
				JNSAY jnsay2 = this.a.a(scheduleAppointment.StartTime.Date);
				if (jnsay2 == null || scheduleAppointment.StartTime.Date < this.a.a(0).a())
				{
					jnsay2 = this.a.a(0);
				}
				int left = jnsay2.a.Left;
				int a_2 = jnsay2.a.Top + num + 4;
				JNSAU jnsau2 = this.a(left, a_2, jnsay2, scheduleAppointment, this.MonthFont, false);
				if (jnsau2 != null)
				{
					jnsau2.a = new Rectangle(jnsay2.a.Left + 4, jnsau2.d, 0, num);
					if (jnsau2.a == scheduleAppointment.StartTime.Date)
					{
						jnsau2.c(true);
					}
					else
					{
						jnsau2.e(true);
					}
					this.b(jnsau2, jnsay2);
					if (this.a != null && this.a.a == jnsau2.a())
					{
						using (Graphics graphics = base.CreateGraphics())
						{
							jnsau2.a(graphics, this.a);
						}
					}
				}
			}
			this.aH();
			this.f(0);
			this.p();
			this.O = false;
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x00006930 File Offset: 0x00004B30
		private new void a(JNSAU A_1, JNSAY A_2)
		{
			int num = A_2.c();
			int width = A_2.a.Width;
			DateTime t = A_2.a();
			int num2 = 6;
			if (this.b == ScheduleDayOfWeek.Monday)
			{
				num2++;
			}
			bool flag = true;
			if (A_1.a().StartTime.Date.AddDays(1.0) < A_1.a().EndTime)
			{
				int i = A_2.b();
				while (i <= num2)
				{
					if (num >= this.a.Count)
					{
						goto IL_552;
					}
					if (t.DayOfWeek == DayOfWeek.Sunday || t.DayOfWeek == DayOfWeek.Saturday)
					{
						JNSAY jnsay = this.a.a(num);
						if (t.DayOfWeek == DayOfWeek.Saturday)
						{
							if (A_1.d + this.n <= jnsay.a.Bottom)
							{
								A_1.a.Width = A_1.a.Width + width;
							}
							else
							{
								int left = jnsay.a.Left;
								int a_ = jnsay.a.Top + this.n + 4;
								JNSAU jnsau;
								if (flag)
								{
									jnsau = A_1;
								}
								else
								{
									jnsau = this.a(left, a_, jnsay, A_1.a(), this.MonthFont, true);
								}
								if (jnsau != null)
								{
									jnsau.a = new Rectangle(jnsay.a.Left + 4, jnsau.d, width - 8, this.n);
									jnsau.c(false);
									A_1.f(false);
									if (jnsay.a().AddDays(1.0) < A_1.a().EndTime)
									{
										jnsau.f(false);
									}
									if (jnsay.a() == A_1.a().StartTime.Date)
									{
										jnsau.c(true);
									}
									if (this.a == null || this.a.a != jnsau.a())
									{
										goto IL_509;
									}
									using (Graphics graphics = base.CreateGraphics())
									{
										jnsau.a(graphics, this.a);
										goto IL_509;
									}
								}
								A_1.f(false);
								A_1.d(true);
							}
						}
						else
						{
							int left2 = jnsay.a.Left;
							int a_2 = jnsay.a.Top + this.n + 4;
							JNSAU jnsau2;
							if (flag)
							{
								jnsau2 = A_1;
							}
							else
							{
								jnsau2 = this.a(left2, a_2, jnsay, A_1.a(), this.MonthFont, true);
							}
							if (jnsau2 != null)
							{
								jnsau2.a = new Rectangle(jnsay.a.Left + 4, jnsau2.d, width - 8, this.n);
								jnsau2.c(false);
								A_1.f(false);
								if (jnsay.a().AddDays(1.0) < A_1.a().EndTime)
								{
									jnsau2.f(false);
								}
								if (jnsay.a() == A_1.a().StartTime.Date)
								{
									jnsau2.c(true);
								}
								if (this.a == null || this.a.a != jnsau2.a())
								{
									goto IL_509;
								}
								using (Graphics graphics2 = base.CreateGraphics())
								{
									jnsau2.a(graphics2, this.a);
									goto IL_509;
								}
							}
							A_1.f(false);
							A_1.d(true);
						}
					}
					else if (t.DayOfWeek == DayOfWeek.Monday && !flag)
					{
						JNSAY jnsay2 = this.a.a(num);
						int left3 = jnsay2.a.Left;
						int a_3 = jnsay2.a.Top + this.n + 4;
						JNSAU jnsau3 = this.a(left3, a_3, jnsay2, A_1.a(), this.MonthFont, true);
						if (jnsau3 != null)
						{
							jnsau3.a = new Rectangle(jnsay2.a.Left + 4, jnsau3.d, 0, this.n);
							jnsau3.c(false);
							A_1.f(false);
							A_1.d(false);
							this.a(jnsau3, jnsay2);
							goto IL_552;
						}
						A_1.f(false);
						A_1.d(true);
					}
					else
					{
						A_1.a.Width = A_1.a.Width + width;
					}
					IL_509:
					flag = false;
					i++;
					num++;
					t = t.AddDays(1.0);
					if (!(t < A_1.a().EndTime))
					{
						goto IL_552;
					}
				}
				A_1.f(false);
				if (num < this.a.Count)
				{
					JNSAY jnsay3 = this.a.a(num);
					int left4 = jnsay3.a.Left;
					int a_4 = jnsay3.a.Top + this.n + 4;
					JNSAU jnsau4 = this.a(left4, a_4, jnsay3, A_1.a(), this.MonthFont, false);
					if (jnsau4 != null)
					{
						Rectangle rectangle = this.a.a(num).a;
						jnsau4.a = new Rectangle(rectangle.Left + 4, jnsau4.d, 0, this.n);
						jnsau4.c(false);
						this.a(jnsau4, this.a.a(num));
					}
				}
			}
			else
			{
				A_1.a.Width = A_1.a.Width + width;
			}
			IL_552:
			A_1.a.Width = A_1.a.Width - 8;
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x00006EC0 File Offset: 0x000050C0
		private new void b(JNSAU A_1, JNSAY A_2)
		{
			if (this.a == ScheduleView.MonthView && this.M)
			{
				this.a(A_1, A_2);
				return;
			}
			int num = A_2.c();
			int width = A_2.a.Width;
			DateTime t = A_2.a();
			int num2 = 7;
			if (A_1.a().StartTime.Date != A_1.a().EndTime.Date)
			{
				int i = A_2.b();
				while (i <= num2)
				{
					i++;
					num++;
					t = t.AddDays(1.0);
					Rectangle rectangle = A_1.a;
					rectangle.Width += width;
					A_1.a = rectangle;
					if (this.a != null && this.a.a == A_1.a())
					{
						using (Graphics graphics = base.CreateGraphics())
						{
							A_1.a(graphics, this.a);
						}
					}
					if (!(t < A_1.a().EndTime))
					{
						goto IL_1D9;
					}
				}
				if (num < this.a.Count)
				{
					A_1.f(false);
					JNSAY jnsay = this.a.a(num);
					int left = jnsay.a.Left;
					int a_ = jnsay.a.Top + this.n + 4;
					JNSAU jnsau = this.a(left, a_, jnsay, A_1.a(), this.MonthFont, false);
					if (jnsau != null)
					{
						Rectangle rectangle2 = this.a.a(num).a;
						jnsau.a = new Rectangle(rectangle2.Left + 4, jnsau.d, 0, this.n);
						jnsau.c(false);
						this.b(jnsau, this.a.a(num));
					}
				}
			}
			else
			{
				A_1.a.Width = width;
			}
			IL_1D9:
			A_1.a.Width = A_1.a.Width - 8;
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x000070CC File Offset: 0x000052CC
		internal Font y()
		{
			return this.a;
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x000070D4 File Offset: 0x000052D4
		internal new void a(Font A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				if (this.a == ScheduleView.DayView)
				{
					this.@as();
				}
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x060000DA RID: 218 RVA: 0x000070F4 File Offset: 0x000052F4
		// (set) Token: 0x060000DB RID: 219 RVA: 0x00007126 File Offset: 0x00005326
		[Localizable(true)]
		[Description("The font of the text displayed by the Schedule and the appointments on month view")]
		[Category("Fonts")]
		public Font MonthFont
		{
			get
			{
				if (this.b != null)
				{
					return this.b;
				}
				Control control = JNSW.a(this);
				if (control == null)
				{
					return Control.DefaultFont;
				}
				return control.Font;
			}
			set
			{
				if (this.b != value)
				{
					this.b = value;
					this.z();
					if (this.a == ScheduleView.MonthView)
					{
						this.@as();
					}
				}
			}
		}

		// Token: 0x060000DC RID: 220 RVA: 0x0000714D File Offset: 0x0000534D
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeMonthFont()
		{
			return this.b != null;
		}

		// Token: 0x060000DD RID: 221 RVA: 0x0000715B File Offset: 0x0000535B
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetMonthFont()
		{
			this.MonthFont = null;
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x060000DE RID: 222 RVA: 0x00007164 File Offset: 0x00005364
		// (set) Token: 0x060000DF RID: 223 RVA: 0x0000716C File Offset: 0x0000536C
		[Localizable(true)]
		[Editor(typeof(FlagsEnumEditor), typeof(UITypeEditor))]
		[Category("Dates/Times")]
		[Description("Indicates the working days of the week")]
		[DefaultValue(ScheduleDayOfWeek.Monday | ScheduleDayOfWeek.Tuesday | ScheduleDayOfWeek.Wednesday | ScheduleDayOfWeek.Thursday | ScheduleDayOfWeek.Friday)]
		[TypeConverter(typeof(FlagsEnumConverter))]
		public ScheduleDayOfWeek WorkWeek
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					if (value == (ScheduleDayOfWeek)0)
					{
						throw new ArgumentException();
					}
					this.a = value;
					if (this.m)
					{
						this.a(this.e);
						this.n = true;
					}
					this.@as();
				}
			}
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x000071A8 File Offset: 0x000053A8
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Reset()
		{
			this.a.Clear();
			this.a.Clear();
			this.a.Clear();
			this.FilterCondition = null;
			this.a.Clear();
			this.a.Reset();
			this.e.Reset();
			this.m.Reset();
			this.l.Reset();
			this.f.Reset();
			this.g.Reset();
			this.j.Reset();
			this.k.Reset();
			this.h.Reset();
			this.i.Reset();
			this.b.Reset();
			this.c.Reset();
			this.d.Reset();
			this.@as();
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x060000E1 RID: 225 RVA: 0x0000727D File Offset: 0x0000547D
		// (set) Token: 0x060000E2 RID: 226 RVA: 0x00007285 File Offset: 0x00005485
		[Localizable(true)]
		[Category("Dates/Times")]
		[Description("The first day of the week as displayed in the Schedule")]
		[DefaultValue(ScheduleDayOfWeek.Sunday)]
		public ScheduleDayOfWeek FirstDayOfWeek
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
					this.b = value;
					this.@as();
				}
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x060000E3 RID: 227 RVA: 0x000072A4 File Offset: 0x000054A4
		// (set) Token: 0x060000E4 RID: 228 RVA: 0x000072D6 File Offset: 0x000054D6
		[Category("Fonts")]
		[Localizable(true)]
		[Description("The font of the text displayed by the Schedule and the appointments on week view.")]
		public Font WeekFont
		{
			get
			{
				if (this.c != null)
				{
					return this.c;
				}
				Control control = JNSW.a(this);
				if (control == null)
				{
					return Control.DefaultFont;
				}
				return control.Font;
			}
			set
			{
				if (this.c != value)
				{
					this.c = value;
					this.z();
					if (this.a == ScheduleView.WeekView)
					{
						this.@as();
					}
				}
			}
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x000072FD File Offset: 0x000054FD
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeWeekFont()
		{
			return this.c != null;
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x0000730B File Offset: 0x0000550B
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetWeekFont()
		{
			this.WeekFont = null;
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x060000E7 RID: 231 RVA: 0x00007314 File Offset: 0x00005514
		// (set) Token: 0x060000E8 RID: 232 RVA: 0x00007334 File Offset: 0x00005534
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
					this.@as();
				}
			}
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x00007375 File Offset: 0x00005575
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetUseCompatibleTextRendering()
		{
			if (this.a != null)
			{
				this.a = null;
				this.@as();
			}
		}

		// Token: 0x060000EA RID: 234 RVA: 0x00007396 File Offset: 0x00005596
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeUseCompatibleTextRendering()
		{
			return this.a != null;
		}

		// Token: 0x060000EB RID: 235 RVA: 0x000073A4 File Offset: 0x000055A4
		public ScheduleAppointment[] GetAppointmentsFromDate(DateTime date)
		{
			ArrayList arrayList = this.a.b(date);
			ScheduleAppointment[] array = new ScheduleAppointment[arrayList.Count];
			int num = 0;
			foreach (object obj in arrayList)
			{
				ScheduleAppointment value = (ScheduleAppointment)obj;
				array.SetValue(value, num);
				num++;
			}
			return array;
		}

		// Token: 0x060000EC RID: 236 RVA: 0x00007420 File Offset: 0x00005620
		public ScheduleAppointment[] GetAppointmentsFromRange(DateRange range)
		{
			ArrayList arrayList = this.a.a(range);
			ScheduleAppointment[] array = new ScheduleAppointment[arrayList.Count];
			int num = 0;
			foreach (object obj in arrayList)
			{
				ScheduleAppointment value = (ScheduleAppointment)obj;
				array.SetValue(value, num);
				num++;
			}
			return array;
		}

		// Token: 0x060000ED RID: 237 RVA: 0x0000749C File Offset: 0x0000569C
		public ScheduleAppointment[] GetAppointmentsFromRange(DateRange range, ScheduleAppointmentOwner owner)
		{
			if (this.ap())
			{
				ArrayList arrayList = this.a.a(range, owner.Value);
				ScheduleAppointment[] array = new ScheduleAppointment[arrayList.Count];
				int num = 0;
				foreach (object obj in arrayList)
				{
					ScheduleAppointment value = (ScheduleAppointment)obj;
					array.SetValue(value, num);
					num++;
				}
				return array;
			}
			return this.GetAppointmentsFromRange(range);
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x060000EE RID: 238 RVA: 0x00007530 File Offset: 0x00005730
		// (set) Token: 0x060000EF RID: 239 RVA: 0x00007562 File Offset: 0x00005762
		[Description("The font of the text displayed by the Schedule and the appointments on day view")]
		[Category("Fonts")]
		[Localizable(true)]
		public Font DayFont
		{
			get
			{
				if (this.d != null)
				{
					return this.d;
				}
				Control control = JNSW.a(this);
				if (control == null)
				{
					return Control.DefaultFont;
				}
				return control.Font;
			}
			set
			{
				if (this.d != value)
				{
					this.d = value;
					this.z();
					if (this.a == ScheduleView.DayView)
					{
						this.@as();
					}
				}
			}
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x00007588 File Offset: 0x00005788
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeDayFont()
		{
			return this.d != null;
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x00007596 File Offset: 0x00005796
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetDayFont()
		{
			this.DayFont = null;
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x000075A0 File Offset: 0x000057A0
		protected override void OnParentFontChanged(EventArgs e)
		{
			base.OnParentFontChanged(e);
			if (this.d == null && this.a == ScheduleView.DayView)
			{
				this.z();
				this.@as();
				return;
			}
			if (this.c == null && this.a == ScheduleView.WeekView)
			{
				this.z();
				this.@as();
				return;
			}
			if (this.b == null && this.a == ScheduleView.MonthView)
			{
				this.z();
				this.@as();
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x060000F3 RID: 243 RVA: 0x0000760C File Offset: 0x0000580C
		// (set) Token: 0x060000F4 RID: 244 RVA: 0x00007614 File Offset: 0x00005814
		[Description("Indicates wheter the day-navigation buttons are displayed")]
		[DefaultValue(false)]
		[Category("Behavior")]
		public bool DayNavigationButtons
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
				}
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060000F5 RID: 245 RVA: 0x0000763A File Offset: 0x0000583A
		// (set) Token: 0x060000F6 RID: 246 RVA: 0x00007642 File Offset: 0x00005842
		[Category("Behavior")]
		[Description("Specifies whether the all-day area is displayed")]
		[DefaultValue(true)]
		public bool ShowAllDayArea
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
					this.g = 0;
					if (this.a == ScheduleView.DayView)
					{
						this.n = true;
						this.@as();
					}
				}
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060000F7 RID: 247 RVA: 0x00007670 File Offset: 0x00005870
		// (set) Token: 0x060000F8 RID: 248 RVA: 0x00007678 File Offset: 0x00005878
		[Category("Dates/Times")]
		[Description("Indicates the start of the hour range displayed by the Schedule on DayView.")]
		[DefaultValue(0)]
		public int DayStartHour
		{
			get
			{
				return this.k;
			}
			set
			{
				if (value >= this.DayEndHour)
				{
					throw new ArgumentException(global::a.a("ᒽᓑᓎᒉᒭᓊᓢᒮᓗᓍᒱᓘᓞᓛᒉᓖᓞᓜᓝᒉᓋᓎᒉᓋᓒᓐᓐᓎᓛᒉᓝᓑᓊᓗᒉᓝᓑᓎᒉᒭᓊᓢᒼᓝᓊᓛᓝᒱᓘᓞᓛ"));
				}
				if (value < 0 || value > 23)
				{
					throw new ArgumentException(global::a.a("ᒿᓊᓕᓞᓎᒉᓖᓞᓜᓝᒉᓋᓎᒉᓋᓎᓝᓠᓎᓎᓗᒉᒙᒉᓊᓗᓍᒉᒛᒜ"));
				}
				if (this.k != value)
				{
					this.k = value;
					this.FirstVisibleTime = this.b(this.FirstVisibleTime);
					if (this.a == ScheduleView.DayView)
					{
						this.@as();
					}
				}
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x060000F9 RID: 249 RVA: 0x000076E7 File Offset: 0x000058E7
		// (set) Token: 0x060000FA RID: 250 RVA: 0x000076F0 File Offset: 0x000058F0
		[DefaultValue(24)]
		[Description("Indicates the end of the hour range displayed by the Schedule on DayView.")]
		[Category("Dates/Times")]
		public int DayEndHour
		{
			get
			{
				return this.l;
			}
			set
			{
				if (value <= this.k)
				{
					throw new ArgumentException(global::a.a("ᒽᓑᓎᒉᒭᓊᓢᒮᓗᓍᒱᓘᓞᓛᒉᓖᓞᓜᓝᒉᓋᓎᒉᓋᓒᓐᓐᓎᓛᒉᓝᓑᓊᓗᒉᓝᓑᓎᒉᒭᓊᓢᒼᓝᓊᓛᓝᒱᓘᓞᓛ"));
				}
				if (value < 1 || value > 24)
				{
					throw new ArgumentException(global::a.a("ᒿᓊᓕᓞᓎᒉᓖᓞᓜᓝᒉᓋᓎᒉᓋᓎᓝᓠᓎᓎᓗᒉᒚᒉᓊᓗᓍᒉᒛᒝ"));
				}
				if (this.l != value)
				{
					this.l = value;
					this.FirstVisibleTime = this.b(this.FirstVisibleTime);
					if (this.a == ScheduleView.DayView)
					{
						this.@as();
					}
				}
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x060000FB RID: 251 RVA: 0x0000775F File Offset: 0x0000595F
		// (set) Token: 0x060000FC RID: 252 RVA: 0x00007768 File Offset: 0x00005968
		[Description("Indicates the start time of the day for the working hours.")]
		[Category("Dates/Times")]
		[Localizable(true)]
		public TimeSpan WorkStartTime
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
					if (this.a.Start.TimeOfDay == this.c && this.a.End.TimeOfDay == this.c.Add(new TimeSpan(0, this.f, 0)))
					{
						this.a(this.a.Start.Date.Add(this.c), this.a.Start.AddMinutes((double)this.f));
					}
					this.@as();
				}
			}
		}

		// Token: 0x060000FD RID: 253 RVA: 0x00007827 File Offset: 0x00005A27
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeWorkStartTime()
		{
			return !this.c.Equals(new TimeSpan(8, 0, 0));
		}

		// Token: 0x060000FE RID: 254 RVA: 0x0000783F File Offset: 0x00005A3F
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetWorkStartTime()
		{
			this.WorkStartTime = new TimeSpan(8, 0, 0);
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x060000FF RID: 255 RVA: 0x0000784F File Offset: 0x00005A4F
		// (set) Token: 0x06000100 RID: 256 RVA: 0x00007857 File Offset: 0x00005A57
		[Category("Dates/Times")]
		[Localizable(true)]
		[Description("Indicates the end time of the day for the working hours.")]
		public TimeSpan WorkEndTime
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
					this.@as();
				}
			}
		}

		// Token: 0x06000101 RID: 257 RVA: 0x00007874 File Offset: 0x00005A74
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeWorkEndTime()
		{
			return !this.d.Equals(new TimeSpan(17, 0, 0));
		}

		// Token: 0x06000102 RID: 258 RVA: 0x0000788D File Offset: 0x00005A8D
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetWorkEndTime()
		{
			this.WorkEndTime = new TimeSpan(17, 0, 0);
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x06000103 RID: 259 RVA: 0x0000789E File Offset: 0x00005A9E
		// (set) Token: 0x06000104 RID: 260 RVA: 0x000078A6 File Offset: 0x00005AA6
		[Description("Specifies the height of the rows in the control ")]
		[DefaultValue(-1)]
		public int RowHeight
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
					this.z();
					this.@as();
				}
			}
		}

		// Token: 0x06000105 RID: 261 RVA: 0x000078C4 File Offset: 0x00005AC4
		private void z()
		{
			if (this.m <= 0)
			{
				Font font;
				if (this.a == ScheduleView.DayView)
				{
					font = this.DayFont;
				}
				else if (this.a == ScheduleView.WeekView)
				{
					font = this.WeekFont;
				}
				else
				{
					font = this.MonthFont;
				}
				if (font != null)
				{
					this.o = (int)font.GetHeight() + 6;
					if (this.o <= 18)
					{
						this.o += 3;
					}
				}
				else
				{
					this.o = 21;
				}
				ImageList imageList = this.ar();
				if (imageList != null && this.o < imageList.ImageSize.Height + 5)
				{
					this.o = imageList.ImageSize.Height + 5;
				}
				if (base.VisualStyle == VisualStyle.Office2007)
				{
					this.o += 4;
				}
			}
			else
			{
				this.o = this.m;
			}
			this.n = this.o;
			if (this.a == ScheduleView.DayView)
			{
				int num = (int)(this.a * (Interval)(this.DayEndHour - this.DayStartHour));
				if (this.g == 0)
				{
					if (!this.r)
					{
						this.g = this.o;
						if (this.ap() && this.Z)
						{
							this.g += this.o;
						}
					}
					else
					{
						this.g = this.n * 2 + 2;
						if (this.ap() && this.Z)
						{
							this.g += this.n;
						}
					}
				}
				if (this.n * num < base.ClientRectangle.Height - this.g && this.m <= 0)
				{
					this.n = (base.ClientRectangle.Height - this.g) / num;
				}
			}
		}

		// Token: 0x06000106 RID: 262 RVA: 0x00007A84 File Offset: 0x00005C84
		public void EnsureVisible(DateTime date, ScheduleAppointmentOwner owner)
		{
			if (!this.a.Contains(date.Date) && this.Date.Date != date.Date)
			{
				this.Date = date;
				this.f(null);
			}
			if (this.a == ScheduleView.DayView)
			{
				int num = ((int)date.TimeOfDay.TotalMinutes - this.k * 60) / this.f;
				int num2 = (base.ClientRectangle.Height - this.g) / this.n;
				if (this.d != null)
				{
					int num3 = this.d.c() + num2;
					if (num < this.d.c() || num >= num3)
					{
						base.o().d(num);
					}
				}
				else
				{
					this.r = num;
				}
				if (this.B > 0)
				{
					JNSAY jnsay;
					if (this.ap() && owner != null)
					{
						jnsay = this.a(date, owner);
					}
					else
					{
						jnsay = this.c(date);
					}
					if (jnsay != null && (jnsay.c() < this.s || jnsay.c() > this.s + this.B - 1))
					{
						base.n().d(jnsay.c());
						return;
					}
				}
			}
			else if (this.ap() && owner != null)
			{
				this.CurrentOwner = owner;
			}
		}

		// Token: 0x06000107 RID: 263 RVA: 0x00007BCE File Offset: 0x00005DCE
		public void EnsureVisible(ScheduleAppointment appointment)
		{
			if (appointment == null)
			{
				return;
			}
			this.EnsureVisible(appointment.StartTime, this.b(appointment.d));
		}

		// Token: 0x06000108 RID: 264 RVA: 0x00007BEC File Offset: 0x00005DEC
		public void EnsureVisible(DateTime date)
		{
			if (this.B > 0)
			{
				this.EnsureVisible(date, this.b);
				return;
			}
			if (!this.a.Contains(date.Date))
			{
				this.Date = date;
				this.n = true;
			}
			if (this.a == ScheduleView.DayView)
			{
				int num = ((int)date.TimeOfDay.TotalMinutes - this.k * 60) / this.f;
				int num2 = (base.ClientRectangle.Height - this.g) / this.n;
				if (this.d != null)
				{
					int num3 = this.d.c() + num2;
					if (num < this.d.c() || num > num3)
					{
						base.o().d(num);
						return;
					}
				}
				else
				{
					this.r = num;
				}
			}
		}

		// Token: 0x06000109 RID: 265 RVA: 0x00007CB8 File Offset: 0x00005EB8
		public void EnsureVisible(TimeSpan time)
		{
			if (this.a == ScheduleView.DayView && this.a.Count > 0)
			{
				this.EnsureVisible(this.a[0].Add(time));
			}
		}

		// Token: 0x0600010A RID: 266 RVA: 0x00007CF8 File Offset: 0x00005EF8
		internal new bool a(AppointmentChange A_1)
		{
			if (this.b != null)
			{
				switch (A_1)
				{
				case AppointmentChange.Text:
					return this.d != null;
				case AppointmentChange.StartTime:
					return this.b != null;
				case AppointmentChange.EndTime:
					return this.c != null;
				case AppointmentChange.Description:
					return this.e != null;
				case AppointmentChange.Owner:
					return this.a != null;
				case AppointmentChange.RecurrencePattern:
					return this.f != null;
				}
				return false;
			}
			return false;
		}

		// Token: 0x0600010B RID: 267 RVA: 0x00007D88 File Offset: 0x00005F88
		internal new bool b(AppointmentChange A_1)
		{
			if (!this.T())
			{
				switch (A_1)
				{
				case AppointmentChange.Text:
					if (this.d != null && this.s)
					{
						throw new InvalidOperationException(global::a.a("ᓂᓘᓞᒉᓌᓊᓗᒉᓗᓘᓝᒉᓌᓑᓊᓗᓐᓎᒉᓊᓗᓢᒉᓟᓊᓕᓞᓎᓜᒉᓝᓑᓊᓝᒉᓊᓏᓏᓎᓌᓝᒉᓝᓑᓎᒉᓍᓊᓝᓊᓜᓘᓞᓛᓌᓎᒉᓠᓑᓒᓕᓎᒉᓝᓑᓎᒉᓌᓘᓗᓝᓛᓘᓕᒉᓒᓜᒉᓛᓎᓊᓍᓒᓗᓐᒉᓊᓗᒉᓊᓙᓙᓘᓒᓗᓝᓖᓎᓗᓝ"));
					}
					return true;
				case AppointmentChange.StartTime:
					if (this.b != null && this.s)
					{
						throw new InvalidOperationException(global::a.a("ᓂᓘᓞᒉᓌᓊᓗᒉᓗᓘᓝᒉᓌᓑᓊᓗᓐᓎᒉᓊᓗᓢᒉᓟᓊᓕᓞᓎᓜᒉᓝᓑᓊᓝᒉᓊᓏᓏᓎᓌᓝᒉᓝᓑᓎᒉᓍᓊᓝᓊᓜᓘᓞᓛᓌᓎᒉᓠᓑᓒᓕᓎᒉᓝᓑᓎᒉᓌᓘᓗᓝᓛᓘᓕᒉᓒᓜᒉᓛᓎᓊᓍᓒᓗᓐᒉᓊᓗᒉᓊᓙᓙᓘᓒᓗᓝᓖᓎᓗᓝ"));
					}
					return true;
				case AppointmentChange.EndTime:
					if (this.c != null && this.s)
					{
						throw new InvalidOperationException(global::a.a("ᓂᓘᓞᒉᓌᓊᓗᒉᓗᓘᓝᒉᓌᓑᓊᓗᓐᓎᒉᓊᓗᓢᒉᓟᓊᓕᓞᓎᓜᒉᓝᓑᓊᓝᒉᓊᓏᓏᓎᓌᓝᒉᓝᓑᓎᒉᓍᓊᓝᓊᓜᓘᓞᓛᓌᓎᒉᓠᓑᓒᓕᓎᒉᓝᓑᓎᒉᓌᓘᓗᓝᓛᓘᓕᒉᓒᓜᒉᓛᓎᓊᓍᓒᓗᓐᒉᓊᓗᒉᓊᓙᓙᓘᓒᓗᓝᓖᓎᓗᓝ"));
					}
					return true;
				case AppointmentChange.Description:
					if (this.e != null && this.s)
					{
						throw new InvalidOperationException(global::a.a("ᓂᓘᓞᒉᓌᓊᓗᒉᓗᓘᓝᒉᓌᓑᓊᓗᓐᓎᒉᓊᓗᓢᒉᓟᓊᓕᓞᓎᓜᒉᓝᓑᓊᓝᒉᓊᓏᓏᓎᓌᓝᒉᓝᓑᓎᒉᓍᓊᓝᓊᓜᓘᓞᓛᓌᓎᒉᓠᓑᓒᓕᓎᒉᓝᓑᓎᒉᓌᓘᓗᓝᓛᓘᓕᒉᓒᓜᒉᓛᓎᓊᓍᓒᓗᓐᒉᓊᓗᒉᓊᓙᓙᓘᓒᓗᓝᓖᓎᓗᓝ"));
					}
					return true;
				case AppointmentChange.Owner:
					if (this.a != null && this.s)
					{
						throw new InvalidOperationException(global::a.a("ᓂᓘᓞᒉᓌᓊᓗᒉᓗᓘᓝᒉᓌᓑᓊᓗᓐᓎᒉᓊᓗᓢᒉᓟᓊᓕᓞᓎᓜᒉᓝᓑᓊᓝᒉᓊᓏᓏᓎᓌᓝᒉᓝᓑᓎᒉᓍᓊᓝᓊᓜᓘᓞᓛᓌᓎᒉᓠᓑᓒᓕᓎᒉᓝᓑᓎᒉᓌᓘᓗᓝᓛᓘᓕᒉᓒᓜᒉᓛᓎᓊᓍᓒᓗᓐᒉᓊᓗᒉᓊᓙᓙᓘᓒᓗᓝᓖᓎᓗᓝ"));
					}
					return true;
				case AppointmentChange.RecurrencePattern:
					if (this.f != null && this.s)
					{
						throw new InvalidOperationException(global::a.a("ᓂᓘᓞᒉᓌᓊᓗᒉᓗᓘᓝᒉᓌᓑᓊᓗᓐᓎᒉᓊᓗᓢᒉᓟᓊᓕᓞᓎᓜᒉᓝᓑᓊᓝᒉᓊᓏᓏᓎᓌᓝᒉᓝᓑᓎᒉᓍᓊᓝᓊᓜᓘᓞᓛᓌᓎᒉᓠᓑᓒᓕᓎᒉᓝᓑᓎᒉᓌᓘᓗᓝᓛᓘᓕᒉᓒᓜᒉᓛᓎᓊᓍᓒᓗᓐᒉᓊᓗᒉᓊᓙᓙᓘᓒᓗᓝᓖᓎᓗᓝ"));
					}
					return true;
				}
				return true;
			}
			return true;
		}

		// Token: 0x0600010C RID: 268 RVA: 0x00007EA0 File Offset: 0x000060A0
		internal new ScheduleAppointmentOwner a(object A_1)
		{
			foreach (object obj in this.a)
			{
				ScheduleAppointmentOwner scheduleAppointmentOwner = (ScheduleAppointmentOwner)obj;
				if (scheduleAppointmentOwner.Value == A_1 || (scheduleAppointmentOwner.Value != null && scheduleAppointmentOwner.Value.Equals(A_1)))
				{
					return scheduleAppointmentOwner;
				}
			}
			return null;
		}

		// Token: 0x0600010D RID: 269 RVA: 0x00007F18 File Offset: 0x00006118
		private new ScheduleAppointmentOwner b(object A_1)
		{
			foreach (object obj in this.b)
			{
				ScheduleAppointmentOwner scheduleAppointmentOwner = (ScheduleAppointmentOwner)obj;
				if (scheduleAppointmentOwner.a(A_1))
				{
					return scheduleAppointmentOwner;
				}
			}
			return null;
		}

		// Token: 0x0600010E RID: 270 RVA: 0x00007F7C File Offset: 0x0000617C
		protected override void OnGiveFeedback(GiveFeedbackEventArgs e)
		{
			if (this.D)
			{
				if (base.Bounds.Contains(base.PointToClient(Cursor.Position)))
				{
					e.UseDefaultCursors = false;
					this.a(Cursors.VSplit);
				}
				else
				{
					e.UseDefaultCursors = false;
					this.a(null);
				}
			}
			else if (this.c)
			{
				if (this.a != DragType.Move)
				{
					e.UseDefaultCursors = false;
					if (this.a == ScheduleView.DayView)
					{
						this.a(Cursors.SizeNS);
					}
					else
					{
						this.a(Cursors.SizeWE);
					}
				}
				else
				{
					e.UseDefaultCursors = true;
				}
			}
			base.OnGiveFeedback(e);
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x0600010F RID: 271 RVA: 0x00008018 File Offset: 0x00006218
		// (set) Token: 0x06000110 RID: 272 RVA: 0x0000808F File Offset: 0x0000628F
		[Category("Appearance")]
		[Description("The color of the grid lines")]
		public Color GridLineColor
		{
			get
			{
				if (!this.b.IsEmpty)
				{
					return this.b;
				}
				VisualStyle visualStyle = this.a(ScheduleArea.GridLine);
				if (visualStyle == VisualStyle.Office2007)
				{
					return this.aM().b;
				}
				if (JNSW.a(visualStyle) && this.a == ScheduleView.DayView)
				{
					return Color.FromArgb(246, 219, 162);
				}
				if (base.f() != null)
				{
					return base.f().ControlDarkColor;
				}
				return SystemColors.ControlDark;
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

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x06000111 RID: 273 RVA: 0x000080AC File Offset: 0x000062AC
		// (set) Token: 0x06000112 RID: 274 RVA: 0x000080EB File Offset: 0x000062EB
		[Description("Represents the Color used to darw the lines of the rows between the hours.")]
		[Category("Appearance")]
		public Color GridLineColorLight
		{
			get
			{
				if (!this.c.IsEmpty)
				{
					return this.c;
				}
				VisualStyle visualStyle = this.a(ScheduleArea.GridLine);
				if (visualStyle == VisualStyle.Office2007)
				{
					return this.aM().c;
				}
				return this.GridLineColor;
			}
			set
			{
				if (this.c != value)
				{
					this.c = value;
					base.Invalidate();
				}
			}
		}

		// Token: 0x06000113 RID: 275 RVA: 0x00008108 File Offset: 0x00006308
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeGridLineColorLight()
		{
			return !this.c.IsEmpty;
		}

		// Token: 0x06000114 RID: 276 RVA: 0x00008118 File Offset: 0x00006318
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetGridLineColorLight()
		{
			this.GridLineColorLight = Color.Empty;
		}

		// Token: 0x06000115 RID: 277 RVA: 0x00008125 File Offset: 0x00006325
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeGridLineColor()
		{
			return !this.b.IsEmpty;
		}

		// Token: 0x06000116 RID: 278 RVA: 0x00008135 File Offset: 0x00006335
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetGridLineColor()
		{
			this.GridLineColor = Color.Empty;
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x06000117 RID: 279 RVA: 0x00008142 File Offset: 0x00006342
		// (set) Token: 0x06000118 RID: 280 RVA: 0x0000814A File Offset: 0x0000634A
		[Category("Appointments")]
		[Description("Indicating whether the appointment's start and end time will be shown when the appointment is not fully displayed by the control.")]
		[DefaultValue(TimeHintOnAppointments.Automatic)]
		public TimeHintOnAppointments ShowTimeHintOnAppointments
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

		// Token: 0x06000119 RID: 281 RVA: 0x00008164 File Offset: 0x00006364
		private new bool a(ArrayList A_1)
		{
			if (this.b.d == this.a)
			{
				foreach (object obj in A_1)
				{
					DateTime date = (DateTime)obj;
					if (!this.a.Contains(date))
					{
						return true;
					}
				}
				return false;
			}
			return false;
		}

		// Token: 0x0600011A RID: 282 RVA: 0x000081E0 File Offset: 0x000063E0
		protected override void OnGotFocus(EventArgs e)
		{
			if (!this.t)
			{
				base.OnGotFocus(e);
				base.Invalidate();
				this.t = true;
			}
		}

		// Token: 0x0600011B RID: 283 RVA: 0x000081FE File Offset: 0x000063FE
		protected override void OnLostFocus(EventArgs e)
		{
			if (!base.ContainsFocus)
			{
				base.OnLostFocus(e);
				base.Invalidate();
				this.t = false;
			}
		}

		// Token: 0x0600011C RID: 284 RVA: 0x0000821C File Offset: 0x0000641C
		protected override void OnDragOver(DragEventArgs e)
		{
			base.OnDragOver(e);
			if (this.c && this.a == DragType.Move)
			{
				if (this.b && Control.ModifierKeys == Keys.Control)
				{
					e.Effect = DragDropEffects.Copy;
					return;
				}
				e.Effect = DragDropEffects.Move;
			}
		}

		// Token: 0x0600011D RID: 285 RVA: 0x00008258 File Offset: 0x00006458
		protected override void WndProc(ref Message m)
		{
			if (m.Msg == 28)
			{
				this.ResetReminders();
			}
			base.WndProc(ref m);
		}

		// Token: 0x0600011E RID: 286 RVA: 0x00008271 File Offset: 0x00006471
		protected override void OnFontChanged(EventArgs e)
		{
			base.OnFontChanged(e);
			if (this.a == ScheduleView.DayView)
			{
				this.z();
			}
			this.@as();
		}

		// Token: 0x0600011F RID: 287 RVA: 0x0000828E File Offset: 0x0000648E
		protected override bool IsInputKey(Keys keyData)
		{
			if (keyData == Keys.Down || keyData == Keys.Up || keyData == Keys.Left || keyData == Keys.Right)
			{
				return !this.ac;
			}
			return base.IsInputKey(keyData);
		}

		// Token: 0x06000120 RID: 288 RVA: 0x000082B5 File Offset: 0x000064B5
		protected override bool IsInputChar(char charCode)
		{
			return char.IsLetterOrDigit(charCode) || base.IsInputChar(charCode);
		}

		// Token: 0x06000121 RID: 289 RVA: 0x000082C8 File Offset: 0x000064C8
		private new void a(TimeSpan A_1, Keys A_2)
		{
			if (A_1 != TimeSpan.Zero)
			{
				DateTime dateTime;
				DateTime end;
				if (this.a == ScheduleView.DayView)
				{
					if (A_2 == Keys.Up || A_2 == Keys.Down)
					{
						if (this.h.Date == this.h.Add(A_1).Date)
						{
							dateTime = this.h.Add(A_1);
							end = dateTime.AddMinutes((double)this.f);
							if ((int)dateTime.TimeOfDay.TotalHours < this.DayEndHour && (int)dateTime.TimeOfDay.TotalHours >= this.DayStartHour)
							{
								goto IL_1A2;
							}
						}
						return;
					}
					dateTime = this.h.Add(A_1);
					end = dateTime.AddMinutes((double)this.f);
					if (A_2 == Keys.Left)
					{
						if (this.a.Contains(end.Date))
						{
							goto IL_1A2;
						}
						this.MovePrevious();
						if (this.View != ScheduleView.WorkWeek)
						{
							goto IL_1A2;
						}
						try
						{
							TimeSpan value = end.Subtract(dateTime);
							dateTime = this.a[this.a.Count - 1].Date.Add(dateTime.TimeOfDay);
							end = dateTime.Add(value);
							goto IL_1A2;
						}
						catch
						{
							goto IL_1A2;
						}
					}
					if (!this.a.Contains(dateTime.Date))
					{
						this.MoveNext();
						if (this.View == ScheduleView.WorkWeek)
						{
							TimeSpan value2 = end.Subtract(dateTime);
							dateTime = this.e.Date.Add(dateTime.TimeOfDay);
							end = dateTime.Add(value2);
						}
					}
				}
				else
				{
					dateTime = this.h.Add(A_1);
					end = dateTime.AddDays(1.0);
				}
				IL_1A2:
				if (dateTime < this.j)
				{
					return;
				}
				if (end.Date > this.i)
				{
					return;
				}
				this.h = dateTime;
				this.f = dateTime;
				this.a(new DateRange(dateTime, end));
				this.a(A_2);
				base.Invalidate();
			}
		}

		// Token: 0x06000122 RID: 290 RVA: 0x000084D4 File Offset: 0x000066D4
		private new void a(Keys A_1)
		{
			if (this.a != ScheduleView.DayView)
			{
				switch (A_1)
				{
				case Keys.Left:
				case Keys.Up:
					break;
				case Keys.Right:
				case Keys.Down:
					goto IL_93;
				default:
					switch (A_1)
					{
					case Keys.LButton | Keys.MButton | Keys.Space | Keys.Shift:
					case Keys.RButton | Keys.MButton | Keys.Space | Keys.Shift:
						break;
					case Keys.LButton | Keys.RButton | Keys.MButton | Keys.Space | Keys.Shift:
					case Keys.Back | Keys.Space | Keys.Shift:
						goto IL_93;
					default:
						return;
					}
					break;
				}
				if (this.f.Date < this.DateRange.Start.Date)
				{
					this.g(this.b - 1);
					base.o().d(this.b);
					return;
				}
				return;
				IL_93:
				if (this.f > this.DateRange.End)
				{
					this.g(this.b + 1);
					base.o().d(this.b);
					return;
				}
			}
			else
			{
				TimeSpan t = this.f.Add(new TimeSpan(0, base.o().g() * this.f, 0));
				if (this.a.End.TimeOfDay > t)
				{
					JNSAZ jnsaz = base.o();
					jnsaz.d(jnsaz.j() + 1);
				}
				else if (this.a.End.TimeOfDay == TimeSpan.Zero)
				{
					if (this.a.End > this.a.Start)
					{
						JNSAZ jnsaz2 = base.o();
						jnsaz2.d(jnsaz2.j() + 1);
					}
				}
				else if (this.a.Start.TimeOfDay < this.f)
				{
					JNSAZ jnsaz3 = base.o();
					jnsaz3.d(jnsaz3.j() - 1);
				}
				if (this.B > 1)
				{
					int num = 1;
					if (this.ap())
					{
						num = this.b.Count;
					}
					int num2 = 0;
					bool flag = false;
					foreach (object obj in this.a)
					{
						if (((DateTime)obj).Date == this.a.Start.Date)
						{
							flag = true;
							break;
						}
						num2++;
					}
					if (flag)
					{
						int i = base.n().j();
						if (i > 0)
						{
							if (this.b.Count > 0)
							{
								while (i >= this.b.Count)
								{
									i -= this.b.Count;
								}
							}
							else
							{
								i--;
							}
						}
						base.n().d(num * num2 + i);
					}
				}
			}
		}

		// Token: 0x06000123 RID: 291 RVA: 0x0000878C File Offset: 0x0000698C
		private new DateTime a(bool A_1, JNSAY A_2)
		{
			if (A_1)
			{
				DateTime dateAt = this.GetDateAt(base.ClientRectangle.Left + 1, A_2.a.Top);
				if (dateAt != this.f.Date)
				{
					return dateAt;
				}
				this.g(this.b - 1);
				base.o().d(this.b);
				this.e(null);
				dateAt = this.GetDateAt(this.h() - 1, A_2.a.Top);
				if (dateAt > this.f.Date)
				{
					return dateAt;
				}
				return this.f;
			}
			else
			{
				DateTime dateAt = this.GetDateAt(this.h() - 1, A_2.a.Top);
				if (dateAt != this.f.Date)
				{
					return dateAt;
				}
				this.g(this.b + 1);
				base.o().d(this.b);
				this.e(null);
				dateAt = this.GetDateAt(base.ClientRectangle.Left + 1, A_2.a.Top);
				if (dateAt > this.f.Date)
				{
					return dateAt;
				}
				return this.f;
			}
		}

		// Token: 0x06000124 RID: 292 RVA: 0x000088C4 File Offset: 0x00006AC4
		protected override void OnKeyDown(KeyEventArgs e)
		{
			base.OnKeyDown(e);
			if (e.Handled)
			{
				return;
			}
			if (e.KeyData == Keys.Delete && this.v && !this.U)
			{
				for (int i = 0; i < this.a.Count; i++)
				{
					ScheduleAppointment scheduleAppointment = this.a[i];
					scheduleAppointment.Delete();
					if (!this.a.Contains(scheduleAppointment))
					{
						i--;
					}
				}
				this.a.Clear();
				this.b = null;
				this.c = null;
				base.Invalidate();
				return;
			}
			if (this.h != DateTime.MinValue && !this.U)
			{
				TimeSpan a_ = TimeSpan.Zero;
				switch (e.KeyData)
				{
				case Keys.Left:
					if (this.a == ScheduleView.WeekView)
					{
						JNSAY jnsay = this.c(this.f.Date);
						if (jnsay == null)
						{
							return;
						}
						a_ = this.a(true, jnsay).Date.Subtract(this.f.Date);
					}
					else
					{
						if (this.a == ScheduleView.DayView)
						{
							JNSAY jnsay2;
							if (this.ap())
							{
								jnsay2 = this.a(this.f.Date, this.CurrentOwner);
							}
							else
							{
								jnsay2 = this.c(this.f.Date);
							}
							if (jnsay2 != null && jnsay2.c() > 0)
							{
								int num = jnsay2.c() - 1;
								JNSAY jnsay3 = this.a.a(num);
								if (jnsay3 != null)
								{
									if (this.ap())
									{
										this.CurrentOwner = jnsay3.a();
									}
									this.h = jnsay3.a().Add(this.h.TimeOfDay);
									this.f = this.h;
									this.a(new DateRange(this.h, this.h.AddMinutes((double)this.f)));
									base.Invalidate();
									if (base.n().j() > num)
									{
										base.n().d(num);
									}
									return;
								}
							}
						}
						a_ = new TimeSpan(-1, 0, 0, 0);
					}
					break;
				case Keys.Up:
					if (this.a == ScheduleView.MonthView)
					{
						a_ = new TimeSpan(-7, 0, 0, 0);
					}
					else if (this.a == ScheduleView.WeekView)
					{
						a_ = new TimeSpan(-1, 0, 0, 0);
					}
					else
					{
						a_ = new TimeSpan(0, -this.f, 0);
					}
					break;
				case Keys.Right:
					if (this.a == ScheduleView.WeekView)
					{
						JNSAY jnsay4 = this.c(this.f.Date);
						if (jnsay4 == null)
						{
							return;
						}
						a_ = this.a(false, jnsay4).Date.Subtract(this.f.Date);
					}
					else
					{
						if (this.a == ScheduleView.DayView)
						{
							JNSAY jnsay5;
							if (this.ap())
							{
								jnsay5 = this.a(this.f.Date, this.CurrentOwner);
							}
							else
							{
								jnsay5 = this.c(this.f.Date);
							}
							if (jnsay5 != null && jnsay5.c() < this.a.Count - 1)
							{
								int num2 = jnsay5.c() + 1;
								JNSAY jnsay6 = this.a.a(num2);
								if (jnsay6 != null)
								{
									if (this.ap())
									{
										this.CurrentOwner = jnsay6.a();
									}
									this.h = jnsay6.a().Add(this.h.TimeOfDay);
									this.f = this.h;
									this.a(new DateRange(this.h, this.h.AddMinutes((double)this.f)));
									base.Invalidate();
									if (base.n().j() + this.DayColumns - 1 < num2)
									{
										base.n().d(num2 - this.DayColumns + 1);
									}
									return;
								}
							}
						}
						a_ = new TimeSpan(1, 0, 0, 0);
					}
					break;
				case Keys.Down:
					if (this.a == ScheduleView.MonthView)
					{
						a_ = new TimeSpan(7, 0, 0, 0);
					}
					else if (this.a == ScheduleView.WeekView)
					{
						a_ = new TimeSpan(1, 0, 0, 0);
					}
					else
					{
						a_ = new TimeSpan(0, this.f, 0);
					}
					break;
				}
				this.a(a_, e.KeyData);
			}
		}

		// Token: 0x06000125 RID: 293 RVA: 0x00008D00 File Offset: 0x00006F00
		private void A()
		{
			if (this.a.Start < this.j)
			{
				this.a(this.j, this.SelectedDays.End);
			}
			if (this.a.End.Date > this.i)
			{
				this.a(this.SelectedDays.Start, this.i);
			}
			if (this.a.Count > 0 && !this.u)
			{
				if (!this.a.Contains(this.h.Date))
				{
					if (this.a != ScheduleView.DayView)
					{
						if (this.a[0] >= this.j)
						{
							this.h = this.a[0];
						}
						else
						{
							this.h = this.j.Date;
						}
						this.a(new DateRange(this.h, this.h.AddDays(1.0)));
					}
					else
					{
						this.h = this.a[0].Add(this.h.TimeOfDay);
						this.a(new DateRange(this.h, this.h.AddMinutes((double)this.f)));
					}
					this.f = this.h;
					return;
				}
				DateTime a_ = this.a.Start;
				DateTime a_2 = this.SelectedDays.End;
				if (!this.a.Contains(this.a.Start.Date))
				{
					a_ = this.a[0];
				}
				if (!this.a.Contains(this.a.End.Date))
				{
					a_2 = this.a[this.a.Count - 1].AddDays(1.0);
				}
				this.a(a_, a_2);
			}
		}

		// Token: 0x06000126 RID: 294 RVA: 0x00008F14 File Offset: 0x00007114
		private new ScheduleAppointment a(ScheduleAppointment A_1, bool A_2, DateTime A_3)
		{
			if (A_1 != null)
			{
				ScheduleAppointment result = null;
				int i = 0;
				while (i < this.d.Count)
				{
					ScheduleAppointment scheduleAppointment = (ScheduleAppointment)this.d[i];
					if (A_1 == scheduleAppointment)
					{
						if (!A_2)
						{
							return result;
						}
						if (i <= this.d.Count - 2)
						{
							return (ScheduleAppointment)this.d[i + 1];
						}
						this.a(A_2);
						return null;
					}
					else
					{
						result = scheduleAppointment;
						i++;
					}
				}
				if (A_3 != DateTime.MinValue)
				{
					this.a(A_2);
				}
				return null;
			}
			if (A_3 != DateTime.MinValue)
			{
				if (A_2)
				{
					using (IEnumerator enumerator = this.d.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							object obj = enumerator.Current;
							ScheduleAppointment scheduleAppointment2 = (ScheduleAppointment)obj;
							if (scheduleAppointment2.StartTime.Date >= A_3.Date && scheduleAppointment2.StartTime.TimeOfDay >= A_3.TimeOfDay)
							{
								return scheduleAppointment2;
							}
						}
						goto IL_12E;
					}
				}
				TimeSpan timeOfDay = A_3.TimeOfDay;
				ScheduleAppointment scheduleAppointment3 = null;
				foreach (object obj2 in this.d)
				{
					ScheduleAppointment scheduleAppointment4 = (ScheduleAppointment)obj2;
					if (scheduleAppointment4.StartTime.Date >= A_3.Date && scheduleAppointment4.StartTime.TimeOfDay <= timeOfDay)
					{
						scheduleAppointment3 = scheduleAppointment4;
						timeOfDay = scheduleAppointment4.StartTime.TimeOfDay;
					}
				}
				if (scheduleAppointment3 != null)
				{
					return scheduleAppointment3;
				}
			}
			IL_12E:
			if (A_2)
			{
				return (ScheduleAppointment)this.d[0];
			}
			return (ScheduleAppointment)this.d[this.d.Count - 1];
		}

		// Token: 0x06000127 RID: 295 RVA: 0x00009128 File Offset: 0x00007328
		private new void a(bool A_1)
		{
			JNSAU jnsau = null;
			DateTime dateTime = DateTime.MinValue;
			if (A_1)
			{
				for (int i = 0; i < this.a.Count; i++)
				{
					JNSAY jnsay = this.a.a(i);
					if (this.a == ScheduleView.DayView)
					{
						if (this.aa)
						{
							this.d = this.a.a(jnsay.a(), jnsay.a()).a();
						}
						else
						{
							this.d = this.a.a(jnsay.a()).a();
						}
					}
					if (this.d.Count > 0)
					{
						jnsau = this.a((ScheduleAppointment)this.d[0]);
					}
					if (jnsau != null)
					{
						if (this.aa)
						{
							this.CurrentOwner = this.b(jnsau.a().Owner);
						}
						dateTime = jnsay.a();
						if (jnsau.a().StartTime > dateTime)
						{
							dateTime = jnsau.a().StartTime;
						}
						this.a(dateTime, dateTime.AddMinutes((double)this.f));
						break;
					}
				}
			}
			else
			{
				for (int j = this.a.Count - 1; j >= 0; j--)
				{
					JNSAY jnsay = this.a.a(j);
					if (this.aa)
					{
						this.d = this.a.a(jnsay.a(), jnsay.a()).a();
					}
					else
					{
						this.d = this.a.a(jnsay.a()).a();
					}
					if (this.d.Count > 0)
					{
						jnsau = this.a((ScheduleAppointment)this.d[0]);
					}
					if (jnsau != null)
					{
						if (this.aa)
						{
							this.CurrentOwner = this.b(jnsau.a().Owner);
						}
						dateTime = jnsay.a();
						if (jnsau.a().StartTime > dateTime)
						{
							dateTime = jnsau.a().StartTime;
						}
						this.a(dateTime, dateTime.AddMinutes((double)this.f));
						break;
					}
				}
			}
			if (this.ap())
			{
				this.EnsureVisible(this.a.Start, this.CurrentOwner);
			}
			else
			{
				this.EnsureVisible(this.a.Start);
			}
			this.b = null;
			base.Invalidate();
		}

		// Token: 0x06000128 RID: 296 RVA: 0x00009388 File Offset: 0x00007588
		private new bool b(bool A_1)
		{
			bool flag = false;
			ScheduleAppointment scheduleAppointment = null;
			DateTime dateTime = this.a.Start;
			if (this.b != null)
			{
				scheduleAppointment = this.b.a();
				dateTime = scheduleAppointment.StartTime;
				if (!this.B())
				{
					return true;
				}
			}
			JNSAU jnsau = null;
			JNSAY jnsay;
			if (this.ap())
			{
				jnsay = this.a(dateTime, this.b);
				if (jnsay == null)
				{
					this.a(A_1);
					return true;
				}
				this.d = this.a.a(jnsay.a(), jnsay.a()).a();
			}
			else
			{
				jnsay = this.c(dateTime);
				if (jnsay == null)
				{
					this.a(A_1);
					return true;
				}
				this.d = this.a.a(jnsay.a()).a();
			}
			JNSAY jnsay2 = jnsay;
			if (this.d.Count > 0)
			{
				jnsau = this.a(this.a(scheduleAppointment, A_1, dateTime));
				flag = true;
			}
			if (jnsau == null)
			{
				if (A_1)
				{
					int i = jnsay.c() + 1;
					while (i < this.a.Count)
					{
						jnsay2 = this.a.a(i);
						if (this.aa)
						{
							this.d = this.a.a(jnsay2.a(), jnsay2.a()).a();
						}
						else
						{
							this.d = this.a.a(jnsay2.a()).a();
						}
						if (this.d.Count > 0)
						{
							jnsau = this.a((ScheduleAppointment)this.d[0]);
							flag = true;
						}
						if (jnsau != null)
						{
							if (this.aa)
							{
								this.CurrentOwner = this.b(jnsau.a().Owner);
								break;
							}
							break;
						}
						else
						{
							i++;
						}
					}
				}
				else
				{
					int j = jnsay.c() - 1;
					while (j >= 0)
					{
						jnsay2 = this.a.a(j);
						if (this.aa)
						{
							this.d = this.a.a(jnsay2.a(), jnsay2.a()).a();
						}
						else
						{
							this.d = this.a.a(jnsay2.a()).a();
						}
						if (this.d.Count > 0)
						{
							jnsau = this.a((ScheduleAppointment)this.d[this.d.Count - 1]);
							flag = true;
						}
						if (jnsau != null)
						{
							if (this.aa)
							{
								this.CurrentOwner = this.b(jnsau.a().Owner);
								break;
							}
							break;
						}
						else
						{
							j--;
						}
					}
				}
			}
			if (jnsau != null)
			{
				this.a.a();
				ScheduleAppointment scheduleAppointment2 = jnsau.a();
				this.c = scheduleAppointment2;
				scheduleAppointment2.Selected = true;
				if (scheduleAppointment2.Duration.TotalDays > 1.0)
				{
					this.EnsureVisible(jnsay2.a(), jnsay2.a());
				}
				else
				{
					this.EnsureVisible(scheduleAppointment2);
				}
				this.a(jnsau, scheduleAppointment2.Text);
			}
			else
			{
				this.a.Clear();
				this.c = null;
				this.b = null;
				if (flag)
				{
					JNSW.a(this);
				}
			}
			return flag;
		}

		// Token: 0x06000129 RID: 297 RVA: 0x000096BC File Offset: 0x000078BC
		internal new bool b(Keys A_1)
		{
			bool flag = false;
			if (A_1 == Keys.Tab)
			{
				flag = true;
			}
			if (this.a == ScheduleView.DayView)
			{
				if (this.b(flag))
				{
					return true;
				}
			}
			else if (this.d != null && this.d.Count > 0)
			{
				ScheduleAppointment a_ = null;
				if (this.b != null)
				{
					a_ = this.b.a();
					if (!this.B())
					{
						return true;
					}
				}
				JNSAU jnsau = this.a(this.a(a_, flag, DateTime.MinValue));
				if (jnsau != null)
				{
					this.a.a();
					this.c = jnsau.a();
					jnsau.a().Selected = true;
					if (this.C)
					{
						this.a(jnsau, jnsau.a().Text);
					}
					this.EnsureVisible(jnsau.a().StartTime);
					return true;
				}
				this.a.Clear();
				this.c = null;
				this.b = null;
			}
			return false;
		}

		// Token: 0x0600012A RID: 298 RVA: 0x000097A8 File Offset: 0x000079A8
		[UIPermission(SecurityAction.Assert, Window = UIPermissionWindow.AllWindows)]
		protected override bool ProcessDialogKey(Keys keyData)
		{
			if (this.ac)
			{
				if (this.a.a(keyData))
				{
					return true;
				}
			}
			else
			{
				if (keyData == Keys.F4 && this.ap() && this.Z && this.a != ScheduleView.DayView)
				{
					this.aQ();
					return true;
				}
				if (keyData == Keys.Prior)
				{
					if (this.a == ScheduleView.DayView)
					{
						JNSAZ jnsaz = base.o();
						jnsaz.d(jnsaz.j() - base.o().g());
					}
					else
					{
						int num = base.o().j() - base.o().g();
						if (num == this.b)
						{
							this.b++;
						}
						this.g(num);
						base.o().d(this.b);
					}
					return true;
				}
				if (keyData == Keys.Next)
				{
					if (this.a == ScheduleView.DayView)
					{
						JNSAZ jnsaz2 = base.o();
						jnsaz2.d(jnsaz2.j() + base.o().g());
					}
					else
					{
						int num2 = base.o().j() + base.o().g();
						if (num2 == this.b)
						{
							this.b--;
						}
						this.g(num2);
						base.o().d(this.b);
					}
					return true;
				}
				if (keyData == Keys.End)
				{
					DateTime date = this.a.Start.Date;
					DateTime dateTime = DateTime.MinValue;
					if (this.a == ScheduleView.DayView)
					{
						dateTime = date.Add(this.d.Subtract(new TimeSpan(0, this.f, 0)));
						this.a(new DateRange(dateTime, dateTime.AddMinutes((double)this.f)));
						this.EnsureVisible(dateTime);
					}
					else if (this.a == ScheduleView.WeekView)
					{
						dateTime = this.e.Date.AddDays(6.0);
						this.a(new DateRange(dateTime, dateTime.AddDays(1.0)));
					}
					else
					{
						dateTime = this.e(this.a.Start.Date);
						this.a(new DateRange(dateTime, dateTime.AddDays(1.0)));
					}
					if (dateTime != DateTime.MinValue)
					{
						this.f = dateTime;
						this.h = dateTime;
						base.Invalidate();
					}
					return true;
				}
				if (keyData == Keys.Home)
				{
					DateTime date2 = this.a.Start.Date;
					DateTime dateTime2 = DateTime.MinValue;
					if (this.a == ScheduleView.DayView)
					{
						dateTime2 = date2.Add(this.c);
						this.a(new DateRange(dateTime2, dateTime2.AddMinutes((double)this.f)));
						this.EnsureVisible(dateTime2);
					}
					else if (this.a == ScheduleView.WeekView)
					{
						dateTime2 = this.e.Date;
						this.a(new DateRange(dateTime2, dateTime2.AddDays(1.0)));
					}
					else
					{
						dateTime2 = this.f(this.a.Start.Date);
						this.a(new DateRange(dateTime2, dateTime2.AddDays(1.0)));
					}
					if (dateTime2 != DateTime.MinValue)
					{
						this.f = dateTime2;
						this.h = dateTime2;
						base.Invalidate();
					}
					return true;
				}
				bool flag = false;
				if (!this.c)
				{
					TimeSpan timeSpan = TimeSpan.Zero;
					if ((keyData == Keys.Tab || keyData == (Keys.LButton | Keys.Back | Keys.Shift)) && this.o)
					{
						return this.b(keyData) || base.ProcessDialogKey(keyData);
					}
					if (keyData == Keys.F2)
					{
						if (this.b != null && !this.U)
						{
							this.b.d();
						}
						return true;
					}
					if (!this.y || this.f == DateTime.MinValue)
					{
						return base.ProcessDialogKey(keyData);
					}
					this.u = true;
					switch (keyData)
					{
					case Keys.LButton | Keys.MButton | Keys.Space | Keys.Shift:
						if (this.a == ScheduleView.WeekView)
						{
							JNSAY jnsay = this.c(this.f.Date);
							if (jnsay == null)
							{
								return true;
							}
							timeSpan = this.a(true, jnsay).Date.Subtract(this.f.Date);
						}
						else
						{
							timeSpan = new TimeSpan(-1, 0, 0, 0);
							if (this.a == ScheduleView.DayView)
							{
								DateTime date3 = this.a.End.AddDays(-1.0).Date;
								if (this.h == this.a.End)
								{
									DateTime date4 = this.a.Start.AddDays(-1.0).Date;
								}
								if (!this.a.Contains(this.f.AddDays(-1.0).Date))
								{
									this.u = false;
									this.MovePrevious();
									return true;
								}
							}
						}
						flag = true;
						break;
					case Keys.RButton | Keys.MButton | Keys.Space | Keys.Shift:
						if (this.a == ScheduleView.DayView)
						{
							timeSpan = new TimeSpan(0, -this.f, 0);
							if (this.a.Start.Hour == this.DayStartHour && this.a.Start.Minute == 0)
							{
								return true;
							}
							if (this.f.Date != this.f.Add(timeSpan).Date && this.f == this.a.Start)
							{
								return true;
							}
						}
						else
						{
							timeSpan = new TimeSpan(-7, 0, 0, 0);
						}
						flag = true;
						break;
					case Keys.LButton | Keys.RButton | Keys.MButton | Keys.Space | Keys.Shift:
						if (this.a == ScheduleView.WeekView)
						{
							JNSAY jnsay2 = this.c(this.f.Date);
							if (jnsay2 == null)
							{
								return true;
							}
							timeSpan = this.a(false, jnsay2).Date.Subtract(this.f.Date);
						}
						else
						{
							timeSpan = new TimeSpan(1, 0, 0, 0);
							if (this.a == ScheduleView.DayView && !this.a.Contains(this.f.AddDays(1.0).Date))
							{
								this.u = false;
								this.MoveNext();
								return true;
							}
						}
						flag = true;
						break;
					case Keys.Back | Keys.Space | Keys.Shift:
						if (this.a == ScheduleView.DayView)
						{
							timeSpan = new TimeSpan(0, this.f, 0);
							int num3 = (int)this.a.End.TimeOfDay.TotalHours;
							if (num3 == 0 || num3 >= this.DayEndHour)
							{
								return true;
							}
						}
						else
						{
							timeSpan = new TimeSpan(7, 0, 0, 0);
						}
						flag = true;
						break;
					}
					this.u = false;
					if (flag)
					{
						if (this.a(timeSpan) && timeSpan != TimeSpan.Zero)
						{
							this.f = this.f.Add(timeSpan);
							if (this.f < this.h)
							{
								if (!this.a.Contains(this.h.Date))
								{
									this.h = this.f.Date;
								}
								if (this.a == ScheduleView.DayView)
								{
									this.a(new DateRange(this.f, this.h.AddMinutes((double)this.f)));
								}
								else
								{
									this.a(new DateRange(this.f, this.h.AddDays(1.0)));
								}
							}
							else if (this.f > this.h)
							{
								if (!this.a.Contains(this.h.Date))
								{
									this.h = this.f.Date.AddDays(1.0);
								}
								if (this.a == ScheduleView.DayView)
								{
									if (this.f == this.a.End)
									{
										this.f = this.f.Add(timeSpan);
									}
									this.a(new DateRange(this.a.Start, this.f));
								}
								else
								{
									this.a(new DateRange(this.a.Start, this.f.AddDays(1.0)));
								}
							}
							else if (this.f == this.h && this.a == ScheduleView.DayView)
							{
								if (timeSpan < TimeSpan.Zero && (Keys.RButton | Keys.MButton | Keys.Space | Keys.Shift) == keyData)
								{
									this.f = this.f.Add(timeSpan);
									this.a(new DateRange(this.f, this.a.End));
								}
								else
								{
									this.a(new DateRange(this.f, this.f.AddMinutes((double)this.f)));
								}
							}
							else
							{
								this.a(new DateRange(this.f, this.f.AddDays(1.0)));
							}
							this.a(keyData);
							this.A();
							base.Invalidate();
						}
						return true;
					}
				}
			}
			return base.ProcessDialogKey(keyData);
		}

		// Token: 0x0600012B RID: 299 RVA: 0x0000A0A8 File Offset: 0x000082A8
		private new bool a(TimeSpan A_1)
		{
			DateTime t = this.f.Add(A_1);
			return !(t < this.j) && !(t.Date > this.i);
		}

		// Token: 0x0600012C RID: 300 RVA: 0x0000A0E8 File Offset: 0x000082E8
		internal new JNSAU a(ScheduleAppointment A_1)
		{
			foreach (object obj in this.f)
			{
				JNSAU jnsau = (JNSAU)obj;
				if (jnsau.a() == A_1)
				{
					return jnsau;
				}
				if (A_1.RecurrenceState == RecurrenceState.Occurrence && A_1.MasterAppointment == jnsau.a().MasterAppointment && A_1.StartTime == jnsau.a().StartTime)
				{
					return jnsau;
				}
			}
			if (this.a == ScheduleView.DayView)
			{
				foreach (object obj2 in this.g)
				{
					JNSAU jnsau2 = (JNSAU)obj2;
					if (jnsau2.a() == A_1)
					{
						return jnsau2;
					}
					if (A_1.RecurrenceState == RecurrenceState.Occurrence && A_1.MasterAppointment == jnsau2.a().MasterAppointment && A_1.StartTime == jnsau2.a().StartTime)
					{
						return jnsau2;
					}
				}
			}
			return null;
		}

		// Token: 0x0600012D RID: 301 RVA: 0x0000A224 File Offset: 0x00008424
		private ScheduleAppointmentOwner c(int A_1, int A_2)
		{
			if (!this.ap())
			{
				return null;
			}
			Rectangle empty = Rectangle.Empty;
			foreach (object obj in this.a)
			{
				JNSAY jnsay = (JNSAY)obj;
				if (this.a == ScheduleView.DayView)
				{
					empty = jnsay.a;
					empty.Width += empty.Left;
					empty.X = 0;
					if (empty.Contains(A_1, jnsay.a.Top))
					{
						return jnsay.a();
					}
				}
				else if (jnsay.a.Contains(A_1, A_2))
				{
					return jnsay.a();
				}
			}
			return null;
		}

		// Token: 0x0600012E RID: 302 RVA: 0x0000A2F0 File Offset: 0x000084F0
		private new DateTime a(Point A_1)
		{
			Rectangle empty = Rectangle.Empty;
			DateTime minValue;
			try
			{
				foreach (object obj in this.a)
				{
					JNSAY jnsay = (JNSAY)obj;
					if (this.a == ScheduleView.DayView)
					{
						empty = jnsay.a;
						empty.Width += empty.Left;
						empty.X = 0;
						if (this.a.Bounds.Contains(A_1) && empty.Contains(A_1.X, jnsay.a.Top))
						{
							return jnsay.a().Date;
						}
						if (!empty.Contains(A_1.X, jnsay.a.Top))
						{
							continue;
						}
						using (IEnumerator enumerator2 = jnsay.a().GetEnumerator())
						{
							while (enumerator2.MoveNext())
							{
								object obj2 = enumerator2.Current;
								JNSBC jnsbc = (JNSBC)obj2;
								empty = jnsbc.a;
								empty.Width += empty.Left;
								empty.X = 0;
								if (empty.Contains(A_1.X, A_1.Y))
								{
									return jnsay.a().Date.Add(jnsbc.a().TimeOfDay);
								}
							}
							continue;
						}
					}
					if (jnsay.a.Contains(A_1.X, A_1.Y))
					{
						return jnsay.a().Date;
					}
				}
				minValue = DateTime.MinValue;
			}
			catch
			{
				minValue = DateTime.MinValue;
			}
			return minValue;
		}

		// Token: 0x0600012F RID: 303 RVA: 0x0000A508 File Offset: 0x00008708
		private new JNSAY b(Point A_1)
		{
			Rectangle empty = Rectangle.Empty;
			foreach (object obj in this.a)
			{
				JNSAY jnsay = (JNSAY)obj;
				if (jnsay.a.Contains(A_1.X, A_1.Y))
				{
					return jnsay;
				}
			}
			return null;
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x06000130 RID: 304 RVA: 0x0000A584 File Offset: 0x00008784
		// (set) Token: 0x06000131 RID: 305 RVA: 0x0000A58C File Offset: 0x0000878C
		[DefaultValue(true)]
		[Category("Behavior")]
		[Description("Indicates whether deletes of appointments are allowed when the user press the delete key")]
		public bool AllowDelete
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

		// Token: 0x06000132 RID: 306 RVA: 0x0000A598 File Offset: 0x00008798
		internal new void b(ScheduleAppointment A_1)
		{
			if (this.a != null)
			{
				A_1.c = false;
				this.a(this.a, true);
				this.U = false;
				this.a.Dispose();
				this.a = null;
				if (A_1 == this.e)
				{
					this.Appointments.Remove(this.e);
				}
				this.e = null;
				base.Invalidate(true);
				JNSW.a(this);
			}
		}

		// Token: 0x06000133 RID: 307 RVA: 0x0000A608 File Offset: 0x00008808
		internal new void b(JNSAU A_1)
		{
			if (this.b != null && this.b != A_1)
			{
				this.D();
			}
		}

		// Token: 0x06000134 RID: 308 RVA: 0x0000A624 File Offset: 0x00008824
		internal new void a(JNSAU A_1, string A_2)
		{
			this.L();
			bool flag = string.Compare(A_1.a().Text, A_2, true) == 0;
			if (this.b(A_1.a(), A_2))
			{
				if (flag)
				{
					A_2 = A_1.a().Text;
				}
				this.a(new JNSQ(this, A_1.a(), this.h));
				if (this.a == ScheduleView.DayView && this.g.Contains(A_1))
				{
					this.a.Controls.Add(this.a);
				}
				else
				{
					base.Controls.Add(this.a);
				}
				this.U = true;
				this.b = A_1;
				using (Graphics graphics = base.CreateGraphics())
				{
					A_1.a(graphics, this.a);
				}
				if (A_1.a != Color.Transparent && !A_1.a.IsEmpty && A_1.a.A == 255)
				{
					this.a.a.BackColor = A_1.a;
				}
				this.a.a.ForeColor = A_1.b;
				this.a.a.Text = A_2;
				this.a.a.SelectionStart = A_2.Length;
				this.a.a.ScrollToCaret();
				JNSW.a(this.a.a);
				return;
			}
			this.b = A_1;
		}

		// Token: 0x06000135 RID: 309 RVA: 0x0000A7B0 File Offset: 0x000089B0
		internal bool B()
		{
			if (this.a != null)
			{
				ScheduleAppointment scheduleAppointment = this.a.a;
				scheduleAppointment.c = false;
				string text = this.a.a.Text;
				ValidatingAppointmentTextEventArgs validatingAppointmentTextEventArgs = new ValidatingAppointmentTextEventArgs(scheduleAppointment, text);
				this.OnValidatingAppointmentText(validatingAppointmentTextEventArgs);
				if (!validatingAppointmentTextEventArgs.Cancel)
				{
					if (scheduleAppointment.RecurrenceState != RecurrenceState.Occurrence && !this.b.Contains(scheduleAppointment) && text.Length > 0)
					{
						scheduleAppointment.Selected = false;
						scheduleAppointment.b = text;
						this.Appointments.Add(scheduleAppointment);
					}
					if (!this.b.Contains(scheduleAppointment))
					{
						this.a(null);
						this.O = true;
						base.Invalidate(true);
						return true;
					}
					this.a(null);
				}
				else
				{
					JNSW.a(this.a.a);
				}
				return !validatingAppointmentTextEventArgs.Cancel;
			}
			return true;
		}

		// Token: 0x06000136 RID: 310 RVA: 0x0000A886 File Offset: 0x00008A86
		internal JNSQ C()
		{
			return this.a;
		}

		// Token: 0x06000137 RID: 311 RVA: 0x0000A890 File Offset: 0x00008A90
		internal new void a(JNSQ A_1)
		{
			if (this.a != A_1)
			{
				if (A_1 == null && !this.w)
				{
					return;
				}
				if (this.a != null)
				{
					this.w = false;
					this.a(this.a, true);
					this.a.a.Text = this.a.a.Text;
					this.a.a.c = false;
					this.A(this.a.a);
					this.U = false;
					this.e = null;
					if (this.a != null)
					{
						this.a.Dispose();
						this.a = null;
					}
				}
				this.w = true;
				if (A_1 == null)
				{
					this.U = false;
				}
				this.a = A_1;
				if (this.a != null)
				{
					this.a.a.c = true;
					this.a(this.a, false);
				}
				base.Invalidate(true);
			}
		}

		// Token: 0x06000138 RID: 312 RVA: 0x0000A980 File Offset: 0x00008B80
		internal void D()
		{
			if (this.U && this.a != null)
			{
				ScheduleAppointment scheduleAppointment = this.a.a;
				if (this.B())
				{
					scheduleAppointment.Selected = false;
				}
			}
		}

		// Token: 0x06000139 RID: 313 RVA: 0x0000A9B8 File Offset: 0x00008BB8
		internal void c(ScheduleAppointment A_1)
		{
			long num = DateTime.Now.Ticks;
			try
			{
				if (Control.ModifierKeys == Keys.Control)
				{
					if (!this.y)
					{
						this.a.a();
					}
					else if (this.ap() && this.CurrentOwner != null && !this.CurrentOwner.a(A_1.Owner))
					{
						this.a.a();
					}
					if (this.c == null)
					{
						this.c = A_1;
					}
					A_1.Selected = !A_1.Selected;
				}
				else if (Control.ModifierKeys == Keys.Shift)
				{
					if (this.c == null || !this.y || this.c.RecurrenceState == RecurrenceState.Master)
					{
						this.a.a();
						this.c = A_1;
						this.m(A_1);
					}
					else
					{
						DateTime endTime = this.c.EndTime;
						DateTime startTime = this.c.StartTime;
						int index = this.c.Index;
						int index2 = A_1.Index;
						if (A_1.EndTime > endTime)
						{
							endTime = A_1.EndTime;
						}
						if (A_1.StartTime < startTime)
						{
							startTime = A_1.StartTime;
						}
						if (index > index2)
						{
							index2 = this.c.Index;
						}
						new DateRange(startTime, endTime);
						ArrayList arrayList;
						if (!this.ap())
						{
							arrayList = this.a(this.c, A_1);
						}
						else
						{
							arrayList = this.a(this.c, A_1, this.CurrentOwner.Value);
						}
						ScheduleAppointment scheduleAppointment = this.c;
						this.c = scheduleAppointment;
						if (arrayList.Count > 0)
						{
							this.a.a();
							using (IEnumerator enumerator = arrayList.GetEnumerator())
							{
								while (enumerator.MoveNext())
								{
									object obj = enumerator.Current;
									ScheduleAppointment a_ = (ScheduleAppointment)obj;
									this.m(a_);
								}
								goto IL_214;
							}
						}
						this.a.Clear();
					}
				}
				else if (!this.a.Contains(A_1))
				{
					if (this.a != null)
					{
						this.a.a();
					}
					this.c = A_1;
					this.m(A_1);
				}
				IL_214:;
			}
			catch
			{
			}
			num = DateTime.Now.Ticks - num;
		}

		// Token: 0x0600013A RID: 314 RVA: 0x0000AC24 File Offset: 0x00008E24
		internal new ArrayList a(ScheduleAppointment A_1, ScheduleAppointment A_2, object A_3)
		{
			ScheduleAppointment[] appointmentsFromRange = this.GetAppointmentsFromRange(new DateRange(this.DateRange.Start.Date, this.DateRange.End.Date.AddDays(1.0)));
			ArrayList arrayList = new ArrayList();
			int num = 0;
			if (A_1 == A_2)
			{
				arrayList.Add(A_1);
				return arrayList;
			}
			foreach (ScheduleAppointment scheduleAppointment in appointmentsFromRange)
			{
				if (num >= 2)
				{
					break;
				}
				if (A_1 == scheduleAppointment || A_2 == scheduleAppointment)
				{
					num++;
				}
				else if (A_1.RecurrenceState == RecurrenceState.Occurrence || A_2.RecurrenceState == RecurrenceState.Occurrence)
				{
					if (A_1.MasterAppointment == scheduleAppointment.MasterAppointment && A_1.StartTime == scheduleAppointment.StartTime)
					{
						num++;
					}
					else if (A_2.MasterAppointment == scheduleAppointment.MasterAppointment && A_2.StartTime == scheduleAppointment.StartTime)
					{
						num++;
					}
				}
				if (num > 0 && (scheduleAppointment.Owner == A_3 || (scheduleAppointment.Owner != null && scheduleAppointment.Owner.Equals(A_3))))
				{
					arrayList.Add(scheduleAppointment);
				}
			}
			return arrayList;
		}

		// Token: 0x0600013B RID: 315 RVA: 0x0000AD58 File Offset: 0x00008F58
		internal new ArrayList a(ScheduleAppointment A_1, ScheduleAppointment A_2)
		{
			ScheduleAppointment[] appointmentsFromRange = this.GetAppointmentsFromRange(new DateRange(this.DateRange.Start.Date, this.DateRange.End.Date.AddDays(1.0)));
			ArrayList arrayList = new ArrayList();
			if (A_1 == A_2)
			{
				arrayList.Add(A_1);
				return arrayList;
			}
			int num = 0;
			foreach (ScheduleAppointment scheduleAppointment in appointmentsFromRange)
			{
				if (num >= 2)
				{
					break;
				}
				if (A_1 == scheduleAppointment || A_2 == scheduleAppointment)
				{
					num++;
				}
				else if (A_1.RecurrenceState == RecurrenceState.Occurrence || A_2.RecurrenceState == RecurrenceState.Occurrence)
				{
					if (A_1.MasterAppointment == scheduleAppointment.MasterAppointment && A_1.StartTime == scheduleAppointment.StartTime)
					{
						num++;
					}
					else if (A_2.MasterAppointment == scheduleAppointment.MasterAppointment && A_2.StartTime == scheduleAppointment.StartTime)
					{
						num++;
					}
				}
				if (num > 0)
				{
					arrayList.Add(scheduleAppointment);
				}
			}
			return arrayList;
		}

		// Token: 0x0600013C RID: 316 RVA: 0x0000AE6B File Offset: 0x0000906B
		internal new bool a(ThemedArea A_1)
		{
			return this.L && !this.g && (base.ThemedAreas & A_1) != ThemedArea.None;
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x0600013D RID: 317 RVA: 0x0000AE8A File Offset: 0x0000908A
		// (set) Token: 0x0600013E RID: 318 RVA: 0x0000AE94 File Offset: 0x00009094
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public DateRange SelectedDays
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
					this.OnSelectedDaysChanged(EventArgs.Empty);
					this.h = this.a.Start;
					this.A();
					this.h = this.a.Start;
					base.Invalidate(true);
				}
			}
		}

		// Token: 0x0600013F RID: 319 RVA: 0x0000AF14 File Offset: 0x00009114
		private new void a(DateTime A_1, DateTime A_2)
		{
			this.a(new DateRange(A_1, A_2));
		}

		// Token: 0x06000140 RID: 320 RVA: 0x0000AF24 File Offset: 0x00009124
		private new void a(DateRange A_1)
		{
			if (this.a == ScheduleView.DayView && this.a != null)
			{
				this.a.Invalidate();
			}
			if (this.a.Start != A_1.Start || this.a.End != A_1.End)
			{
				this.a = A_1;
				this.OnSelectedDaysChanged(EventArgs.Empty);
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x06000141 RID: 321 RVA: 0x0000AF90 File Offset: 0x00009190
		// (set) Token: 0x06000142 RID: 322 RVA: 0x0000AFD0 File Offset: 0x000091D0
		[Category("Dates/Times")]
		[Description("Represents the time for the first visible row in the Schedule control.")]
		public TimeSpan FirstVisibleTime
		{
			get
			{
				if (this.a != ScheduleView.DayView)
				{
					return TimeSpan.Zero;
				}
				if (this.d != null)
				{
					return this.d.a().TimeOfDay;
				}
				return this.e;
			}
			set
			{
				if (this.e != value)
				{
					value = this.b(value);
					this.e = value;
					this.d = null;
					this.r = -1;
					this.@as();
					return;
				}
				this.e = value;
				this.d = null;
				this.r = -1;
				this.@as();
			}
		}

		// Token: 0x06000143 RID: 323 RVA: 0x0000B02C File Offset: 0x0000922C
		private new TimeSpan b(TimeSpan A_1)
		{
			if ((int)A_1.TotalHours < this.DayStartHour)
			{
				return new TimeSpan(this.DayStartHour, 0, 0);
			}
			if ((int)A_1.TotalHours > this.DayEndHour)
			{
				return new TimeSpan(this.DayEndHour - 1, 60 - this.f, 0);
			}
			return A_1;
		}

		// Token: 0x06000144 RID: 324 RVA: 0x0000B080 File Offset: 0x00009280
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeFirstVisibleTime()
		{
			return !this.e.Equals(new TimeSpan(8, 0, 0));
		}

		// Token: 0x06000145 RID: 325 RVA: 0x0000B098 File Offset: 0x00009298
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetFirstVisibleTime()
		{
			this.FirstVisibleTime = new TimeSpan(8, 0, 0);
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x06000146 RID: 326 RVA: 0x0000B0A8 File Offset: 0x000092A8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public TimeSpan LastVisibleTime
		{
			get
			{
				if (this.a == ScheduleView.DayView)
				{
					TimeSpan timeAt = this.GetTimeAt(new Point(this.p, base.ClientRectangle.Bottom - this.n + 2));
					timeAt = new TimeSpan(timeAt.Hours, timeAt.Minutes + this.MinuteInterval, 0);
					return timeAt;
				}
				return new TimeSpan(24, 0, 0);
			}
		}

		// Token: 0x06000147 RID: 327 RVA: 0x0000B110 File Offset: 0x00009310
		private new void b(DateTime A_1)
		{
			foreach (object obj in this.a)
			{
				JNSAY jnsay = (JNSAY)obj;
				if (jnsay.a() == A_1)
				{
					base.Invalidate(jnsay.a);
				}
			}
		}

		// Token: 0x06000148 RID: 328 RVA: 0x0000B17C File Offset: 0x0000937C
		internal JNSAY c(DateTime A_1)
		{
			foreach (object obj in this.a)
			{
				JNSAY jnsay = (JNSAY)obj;
				if (jnsay.a() == A_1.Date)
				{
					return jnsay;
				}
			}
			return null;
		}

		// Token: 0x06000149 RID: 329 RVA: 0x0000B1EC File Offset: 0x000093EC
		internal new JNSAY a(DateTime A_1, ScheduleAppointmentOwner A_2)
		{
			foreach (object obj in this.a)
			{
				JNSAY jnsay = (JNSAY)obj;
				if (jnsay.a() == A_1.Date && A_2 != null && jnsay.a() != null && jnsay.a().Equals(A_2))
				{
					return jnsay;
				}
			}
			return null;
		}

		// Token: 0x0600014A RID: 330 RVA: 0x0000B274 File Offset: 0x00009474
		private void E()
		{
			if (this.ap())
			{
				base.Invalidate();
				return;
			}
			if (this.a.Start != DateTime.MinValue)
			{
				DateTime dateTime = this.a.Start.Date;
				do
				{
					this.b(dateTime);
					dateTime = dateTime.AddDays(1.0);
				}
				while (dateTime <= this.a.End);
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x0600014B RID: 331 RVA: 0x0000B2E6 File Offset: 0x000094E6
		// (set) Token: 0x0600014C RID: 332 RVA: 0x0000B303 File Offset: 0x00009503
		[Browsable(false)]
		[Localizable(true)]
		[Description("The cursor that is displayed when the mouse pointer is over the command.")]
		public override Cursor Cursor
		{
			get
			{
				if (this.a != null)
				{
					return this.a;
				}
				return base.Cursor;
			}
			set
			{
				base.Cursor = value;
			}
		}

		// Token: 0x0600014D RID: 333 RVA: 0x0000B30C File Offset: 0x0000950C
		internal new void a(Cursor A_1)
		{
			this.a = A_1;
		}

		// Token: 0x0600014E RID: 334 RVA: 0x0000B318 File Offset: 0x00009518
		protected override void OnMouseUp(MouseEventArgs e)
		{
			this.aE();
			this.S = false;
			this.a = Point.Empty;
			if (this.u() != null && this.c.a.Contains(e.X, e.Y))
			{
				if (!this.c.a.a())
				{
					this.b(this.c.a.Start, this.c.a.End.AddDays(1.0));
				}
				else
				{
					this.b(this.c.a().Date, this.c.a().Date.AddDays(1.0));
				}
			}
			this.b(null);
			foreach (object obj in this.f)
			{
				JNSAU jnsau = (JNSAU)obj;
				if (jnsau.a.Contains(e.X, e.Y))
				{
					jnsau.a(e);
					base.OnMouseUp(e);
					return;
				}
			}
			if (this.a == ScheduleView.DayView)
			{
				foreach (object obj2 in this.g)
				{
					JNSAU jnsau2 = (JNSAU)obj2;
					if (jnsau2.a.Contains(e.X, e.Y))
					{
						this.d(jnsau2.a());
						this.d(jnsau2.a.Date);
						jnsau2.a(e);
						base.OnMouseUp(e);
						return;
					}
				}
			}
			if (this.H() != null)
			{
				this.H().q = false;
			}
			base.OnMouseUp(e);
		}

		// Token: 0x0600014F RID: 335 RVA: 0x0000B528 File Offset: 0x00009728
		internal DateTime F()
		{
			return this.g;
		}

		// Token: 0x06000150 RID: 336 RVA: 0x0000B530 File Offset: 0x00009730
		internal void d(DateTime A_1)
		{
			this.g = A_1;
		}

		// Token: 0x06000151 RID: 337 RVA: 0x0000B539 File Offset: 0x00009739
		internal ScheduleAppointment G()
		{
			return this.d;
		}

		// Token: 0x06000152 RID: 338 RVA: 0x0000B541 File Offset: 0x00009741
		internal void d(ScheduleAppointment A_1)
		{
			if (this.d != A_1)
			{
				if (this.H() != null)
				{
					this.H().b(EventArgs.Empty);
				}
				this.d = A_1;
			}
		}

		// Token: 0x06000153 RID: 339 RVA: 0x0000B56C File Offset: 0x0000976C
		internal JNSAU H()
		{
			if (this.d == null)
			{
				return null;
			}
			JNSAU result = null;
			foreach (object obj in this.f)
			{
				JNSAU jnsau = (JNSAU)obj;
				if (jnsau.a().Equals(this.d))
				{
					result = jnsau;
					if (jnsau.a.Date == this.g)
					{
						return jnsau;
					}
				}
			}
			if (this.a == ScheduleView.DayView)
			{
				foreach (object obj2 in this.g)
				{
					JNSAU jnsau2 = (JNSAU)obj2;
					if (jnsau2.a().Equals(this.d))
					{
						result = jnsau2;
						if (jnsau2.a.Date == this.g)
						{
							return jnsau2;
						}
					}
				}
			}
			return result;
		}

		// Token: 0x06000154 RID: 340 RVA: 0x0000B68C File Offset: 0x0000988C
		protected override void OnMouseMove(MouseEventArgs e)
		{
			base.OnMouseMove(e);
			if (e.Button == MouseButtons.Left && this.H() != null)
			{
				if (this.H().q)
				{
					this.H().b(e);
					return;
				}
			}
			else
			{
				if (this.a != null)
				{
					if (this.a != null)
					{
						foreach (object obj in this.a.a)
						{
							JNSAY jnsay = (JNSAY)obj;
							if (jnsay.b(e, this))
							{
								this.p(null);
								return;
							}
						}
					}
					foreach (object obj2 in this.a)
					{
						JNSAY jnsay2 = (JNSAY)obj2;
						if (jnsay2.a.Contains(e.X, e.Y))
						{
							if (jnsay2.b(e, this))
							{
								this.p(null);
								return;
							}
							break;
						}
					}
					if (this.b != null && this.l())
					{
						foreach (object obj3 in this.b)
						{
							JNSBC jnsbc = (JNSBC)obj3;
							if (jnsbc.a.Contains(e.X, e.Y))
							{
								this.c(jnsbc);
								this.a(null);
								this.p(null);
								return;
							}
						}
					}
					this.c(null);
					this.a(null);
				}
				foreach (object obj4 in this.f)
				{
					JNSAU jnsau = (JNSAU)obj4;
					if (jnsau.a.Contains(e.X, e.Y))
					{
						if (!jnsau.b)
						{
							this.p(null);
						}
						this.d(jnsau.a());
						this.d(jnsau.a.Date);
						jnsau.b(e);
						return;
					}
				}
			}
			if (this.a == ScheduleView.DayView)
			{
				foreach (object obj5 in this.g)
				{
					JNSAU jnsau2 = (JNSAU)obj5;
					if (jnsau2.a.Contains(e.X, e.Y))
					{
						if (!jnsau2.b)
						{
							this.p(null);
						}
						this.d(jnsau2.a());
						this.d(jnsau2.a.Date);
						jnsau2.b(e);
						return;
					}
				}
			}
			this.d(null);
			this.d(DateTime.MinValue);
			if (!this.c)
			{
				Point a_ = new Point(e.X, e.Y);
				if (e.Button == MouseButtons.Left && this.a != Point.Empty && this.D && this.a.Count == 0)
				{
					Point position = Cursor.Position;
					if (this.h(position.X, position.Y))
					{
						this.D = true;
						bool allowDrop = this.AllowDrop;
						JNSW.a(this, true);
						this.b = Point.Empty;
						base.DoDragDrop(this.DayColumns, DragDropEffects.All);
						if (this.A != -1)
						{
							this.DayColumns = (this.h() - (this.p - 4)) / this.A;
						}
						JNSW.a(this, allowDrop);
						base.Invalidate(true);
						this.D = false;
						this.a = Point.Empty;
						return;
					}
					return;
				}
				else
				{
					if (this.E && this.a.Count > 1 && this.a == ScheduleView.DayView && this.a.Count == 0)
					{
						Rectangle empty = Rectangle.Empty;
						if (this.GetAppointmentAt(e.X, e.Y) == null)
						{
							foreach (object obj6 in this.a)
							{
								JNSAY jnsay3 = (JNSAY)obj6;
								if (new Rectangle(jnsay3.a.X - 5, this.g, 5, jnsay3.a.Height).Contains(e.X, e.Y))
								{
									this.D = true;
									this.p(null);
									this.a(Cursors.VSplit);
									return;
								}
							}
						}
					}
					this.D = false;
					this.a(null);
					if (this.HeaderAppearance == Appearance.PopUp && !this.a(ThemedArea.Headers))
					{
						JNSBC a_2 = this.d(a_.X, a_.Y);
						this.d(a_2);
					}
					if (e.Button == MouseButtons.Left && this.y && this.h != DateTime.MinValue && !this.x && !this.U && this.S)
					{
						this.p(null);
						DateTime dateTime = DateTime.MinValue;
						if (this.a == ScheduleView.DayView)
						{
							this.d(a_);
							DateTime dateTime2 = this.a(a_);
							if (!(dateTime2 != DateTime.MinValue))
							{
								return;
							}
							dateTime = dateTime2;
						}
						else
						{
							JNSAY jnsay4 = this.b(a_);
							if (jnsay4 == null || !jnsay4.f())
							{
								return;
							}
							DateTime date = jnsay4.a().Date;
							if (date.Equals(DateTime.MinValue))
							{
								return;
							}
							dateTime = date;
						}
						if (dateTime != DateTime.MinValue)
						{
							if (dateTime < this.h)
							{
								if (dateTime != this.a.Start)
								{
									this.E();
									DateTime a_3 = dateTime;
									DateTime a_4;
									if (this.a == ScheduleView.DayView)
									{
										if (this.a != null && this.a.Bounds.Contains(e.X, e.Y))
										{
											a_4 = this.h.AddDays(1.0);
										}
										else
										{
											a_4 = this.h.AddMinutes((double)this.f);
										}
									}
									else
									{
										a_4 = this.h.AddDays(1.0);
									}
									this.a(a_3, a_4);
									this.E();
									return;
								}
							}
							else if (dateTime != this.a.Start || dateTime != this.a.End)
							{
								this.E();
								DateTime a_5 = this.h;
								DateTime a_6 = this.h;
								if (this.a == ScheduleView.DayView)
								{
									if (this.a != null && this.a.Bounds.Contains(e.X, e.Y))
									{
										a_6 = dateTime.AddDays(1.0);
									}
									else
									{
										a_6 = dateTime.AddMinutes((double)this.f);
									}
								}
								else
								{
									a_6 = dateTime.AddDays(1.0);
								}
								this.a(a_5, a_6);
								this.E();
								return;
							}
						}
					}
					else if (this.a != null && base.VisualStyle == VisualStyle.Office2007 && this.AddNewMode == AddNewMode.Automatic)
					{
						foreach (object obj7 in this.a)
						{
							JNSAY jnsay5 = (JNSAY)obj7;
							if (jnsay5.a.Contains(e.X, e.Y))
							{
								if (this.a == ScheduleView.DayView)
								{
									DateTime a_7 = jnsay5.a().Add(this.GetTimeAt(e.X, e.Y));
									ScheduleAppointment scheduleAppointment = this.a(a_7, a_7.AddMinutes((double)this.f), global::a.a(""));
									if (jnsay5.a() != null)
									{
										scheduleAppointment.Owner = jnsay5.a().Value;
									}
									this.p(scheduleAppointment);
								}
								else if (jnsay5.a.Height - this.n > this.n)
								{
									ScheduleAppointment scheduleAppointment2 = this.a(jnsay5.a(), jnsay5.a().AddDays(1.0), global::a.a(""));
									if (jnsay5.a() != null)
									{
										scheduleAppointment2.d = jnsay5.a().Value;
									}
									this.p(scheduleAppointment2);
								}
								else
								{
									this.p(null);
								}
								return;
							}
						}
						if (this.a != null && this.a.a != null)
						{
							foreach (object obj8 in this.a.a)
							{
								JNSAY jnsay6 = (JNSAY)obj8;
								if (jnsay6.a.Contains(e.X, e.Y))
								{
									ScheduleAppointment scheduleAppointment3 = this.a(jnsay6.a(), jnsay6.a().AddDays(1.0), global::a.a(""));
									if (this.MultiOwner)
									{
										ScheduleAppointmentOwner ownerAt = this.GetOwnerAt(e.X, e.Y);
										if (ownerAt != null)
										{
											scheduleAppointment3.Owner = ownerAt.Value;
										}
									}
									this.p(scheduleAppointment3);
									return;
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06000155 RID: 341 RVA: 0x0000C114 File Offset: 0x0000A314
		protected override void OnMouseLeave(EventArgs e)
		{
			Point pt = Cursor.Position;
			pt = base.PointToClient(pt);
			this.c(null);
			this.aA();
			this.a(null);
			this.c(null);
			if (!base.ClientRectangle.Contains(pt))
			{
				base.OnMouseLeave(e);
				this.d(null);
				this.d(DateTime.MinValue);
				this.a(null);
			}
			this.d(null);
		}

		// Token: 0x06000156 RID: 342 RVA: 0x0000C182 File Offset: 0x0000A382
		protected override void OnMouseWheel(MouseEventArgs e)
		{
			base.OnMouseWheel(e);
			this.c(null);
			this.a(null);
			this.p(null);
			this.a(e.Delta);
		}

		// Token: 0x06000157 RID: 343 RVA: 0x0000C1AC File Offset: 0x0000A3AC
		private new void a(int A_1)
		{
			if (base.Created && base.ClientRectangle.Width > 0 && base.ClientRectangle.Height > 0)
			{
				base.b(A_1);
				if (!this.ab)
				{
					if (this.a != ScheduleView.DayView)
					{
						if (A_1 < 0)
						{
							if (base.l())
							{
								this.g(this.b + 1);
								return;
							}
						}
						else if (A_1 > 0 && base.l())
						{
							this.g(this.b - 1);
							return;
						}
					}
				}
				else if (this.a != null)
				{
					this.a.b(A_1);
				}
			}
		}

		// Token: 0x06000158 RID: 344 RVA: 0x0000C248 File Offset: 0x0000A448
		private new void a(Rectangle A_1, bool A_2)
		{
			this.ac = true;
			this.a.a(this.CurrentOwner);
			Rectangle virtualScreen = SystemInformation.VirtualScreen;
			if (A_1.Height > base.Height - this.c.Height)
			{
				A_1.Height = base.Height - this.c.Height;
				A_1.Height -= A_1.Height % this.n;
				A_1.Height += this.b * 2;
				this.a.a(true);
				int a_ = A_1.Height / this.n;
				this.a.b(0, this.b.Count - 1, a_, 0);
			}
			else
			{
				this.a.a(false);
			}
			this.a.a(A_1, this, this.b, this.n);
			JNSW.b(this.a, A_2);
		}

		// Token: 0x06000159 RID: 345 RVA: 0x0000C345 File Offset: 0x0000A545
		public void EndEdit()
		{
			if (this.C() != null)
			{
				this.D();
			}
		}

		// Token: 0x0600015A RID: 346 RVA: 0x0000C355 File Offset: 0x0000A555
		public void EndEdit(bool cancel)
		{
			if (this.C() != null)
			{
				this.b(this.C().a);
			}
		}

		// Token: 0x0600015B RID: 347 RVA: 0x0000C370 File Offset: 0x0000A570
		public void StartEdit(ScheduleAppointment appointment)
		{
			if (this.C && this.a.Contains(appointment))
			{
				this.D();
				this.c = appointment;
				this.c.Selected = true;
				this.EnsureVisible(appointment);
				JNSAU jnsau = this.a(appointment);
				if (jnsau == null)
				{
					if (this.a == ScheduleView.DayView)
					{
						this.o();
					}
					else if (this.a == ScheduleView.WeekView)
					{
						this.q();
					}
					else if (this.a == ScheduleView.MonthView)
					{
						this.x();
					}
					jnsau = this.a(appointment);
				}
				if (jnsau != null)
				{
					this.a(jnsau, this.c.Text);
				}
			}
		}

		// Token: 0x0600015C RID: 348 RVA: 0x0000C410 File Offset: 0x0000A610
		protected override void OnMouseDown(MouseEventArgs e)
		{
			JNSW.a(this);
			base.OnMouseDown(e);
			if (!this.B())
			{
				return;
			}
			if (e.Button == MouseButtons.Left)
			{
				foreach (object obj in this.a)
				{
					JNSAY jnsay = (JNSAY)obj;
					if (jnsay.a(e, this))
					{
						return;
					}
				}
				if (this.a != null)
				{
					foreach (object obj2 in this.a.a)
					{
						JNSAY jnsay2 = (JNSAY)obj2;
						if (jnsay2.a(e, this))
						{
							return;
						}
					}
				}
				if (this.b != null && this.l())
				{
					foreach (object obj3 in this.b)
					{
						JNSBC jnsbc = (JNSBC)obj3;
						if (jnsbc.a.Contains(e.X, e.Y))
						{
							this.b(jnsbc);
							return;
						}
					}
				}
				this.T = true;
				this.S = true;
			}
			else
			{
				this.T = false;
			}
			this.x = false;
			if (e.Button == MouseButtons.Left)
			{
				if (this.a != null && this.a.a.Contains(e.X, e.Y))
				{
					if (this.AllowEdit)
					{
						this.a.e();
						return;
					}
					this.a = AddAction.DoubleClick;
					this.a.Add(this.a.a());
					return;
				}
				else
				{
					Point point = new Point(e.X, e.Y);
					this.b = point;
					if (this.a == ScheduleView.DayView)
					{
						if (this.D)
						{
							this.a = Cursor.Position;
						}
						else
						{
							this.a = Point.Empty;
						}
						if (this.a == null || !this.a.Bounds.Contains(point))
						{
							DateTime dateTime = this.a(point);
							if (!dateTime.Equals(DateTime.MinValue))
							{
								if (Control.ModifierKeys == Keys.Shift && this.h != DateTime.MinValue)
								{
									this.E();
									if (dateTime > this.h)
									{
										this.a(new DateRange(this.h, dateTime.AddMinutes((double)this.f)));
									}
									else
									{
										this.a(new DateRange(dateTime, this.h.AddMinutes((double)this.f)));
									}
									this.E();
								}
								else
								{
									this.E();
									this.a(dateTime, dateTime.AddMinutes((double)this.f));
									this.h = dateTime;
									this.f = dateTime;
									this.E();
								}
							}
						}
						else
						{
							DateTime dateTime2 = DateTime.MinValue;
							if (!this.r)
							{
								using (IEnumerator enumerator4 = this.a.a.GetEnumerator())
								{
									while (enumerator4.MoveNext())
									{
										object obj4 = enumerator4.Current;
										JNSBC jnsbc2 = (JNSBC)obj4;
										if (jnsbc2.a.Contains(e.X, e.Y))
										{
											dateTime2 = jnsbc2.a();
											break;
										}
									}
									goto IL_3E5;
								}
							}
							foreach (object obj5 in this.a.a)
							{
								JNSAY jnsay3 = (JNSAY)obj5;
								if (jnsay3.a.Contains(e.X, jnsay3.a.Top))
								{
									dateTime2 = jnsay3.a().Date;
									break;
								}
							}
							IL_3E5:
							if (!dateTime2.Equals(DateTime.MinValue))
							{
								if (Control.ModifierKeys == Keys.Shift && this.h != DateTime.MinValue)
								{
									this.E();
									if (dateTime2 > this.h)
									{
										this.a(new DateRange(this.h, dateTime2.AddDays(1.0)));
									}
									else
									{
										this.a(new DateRange(dateTime2, this.h.AddMinutes((double)this.f)));
									}
									this.E();
								}
								else
								{
									this.E();
									this.a(dateTime2, dateTime2.AddDays(1.0));
									this.h = dateTime2;
									this.f = dateTime2;
									this.E();
								}
							}
						}
						if (this.ap())
						{
							ScheduleAppointmentOwner scheduleAppointmentOwner = this.c(e.X, e.Y);
							if (scheduleAppointmentOwner != null)
							{
								this.CurrentOwner = scheduleAppointmentOwner;
							}
						}
					}
					else
					{
						JNSAY jnsay4 = this.b(point);
						if (jnsay4 == null || !jnsay4.f())
						{
							if (this.c.Contains(e.X, e.Y))
							{
								this.aQ();
							}
							return;
						}
						DateTime date = jnsay4.a().Date;
						if (!date.Equals(DateTime.MinValue))
						{
							if (Control.ModifierKeys == Keys.Shift && this.h != DateTime.MinValue)
							{
								this.E();
								if (date > this.h)
								{
									this.a(new DateRange(this.h, date.AddDays(1.0)));
								}
								else
								{
									this.a(new DateRange(date, this.h.AddDays(1.0)));
								}
								this.E();
							}
							else
							{
								this.E();
								this.a(date, date.AddDays(1.0));
								this.h = date;
								this.f = date;
								this.E();
							}
						}
					}
					bool flag = true;
					if (this.H() != null)
					{
						this.H().q = false;
					}
					foreach (object obj6 in this.f)
					{
						JNSAU jnsau = (JNSAU)obj6;
						if (jnsau.a.Contains(e.X, e.Y))
						{
							this.d(jnsau.a());
							this.d(jnsau.a.Date);
							jnsau.c(e);
							flag = false;
							this.D = false;
							break;
						}
					}
					if (this.a == ScheduleView.DayView && this.a != null && this.a.Bounds.Contains(e.X, e.Y))
					{
						foreach (object obj7 in this.g)
						{
							JNSAU jnsau2 = (JNSAU)obj7;
							if (jnsau2.a.Contains(e.X, e.Y))
							{
								this.d(jnsau2.a());
								this.d(jnsau2.a.Date);
								jnsau2.c(e);
								flag = false;
								break;
							}
						}
					}
					if (flag)
					{
						this.d(null);
						this.d(DateTime.MinValue);
						this.c = null;
						this.a.Clear();
						if (this.b != null)
						{
							this.b.c();
							this.b = null;
						}
					}
				}
			}
		}

		// Token: 0x0600015D RID: 349 RVA: 0x0000CBFC File Offset: 0x0000ADFC
		private new void a(Graphics A_1, Rectangle A_2, JNSAY A_3, string A_4, JNSA A_5)
		{
			ScheduleFormatStyle scheduleFormatStyle;
			if (this.a == ScheduleView.MonthView)
			{
				scheduleFormatStyle = new ScheduleFormatStyle(this.c);
				if (A_3.a().Month % 2 == 0)
				{
					scheduleFormatStyle = scheduleFormatStyle.a(this.d);
				}
				if (A_3.a() != null)
				{
					scheduleFormatStyle = scheduleFormatStyle.a(A_3.a());
				}
				if (!base.ContainsFocus && this.a != HideSelection.Highlight)
				{
					if (this.a == HideSelection.HighlightInactive)
					{
						scheduleFormatStyle = scheduleFormatStyle.a(this.g);
					}
				}
				else
				{
					scheduleFormatStyle = scheduleFormatStyle.a(this.f);
				}
			}
			else
			{
				scheduleFormatStyle = new ScheduleFormatStyle(this.i);
				if (!base.ContainsFocus && this.a != HideSelection.Highlight)
				{
					if (this.a == HideSelection.HighlightInactive)
					{
						scheduleFormatStyle = scheduleFormatStyle.a(this.g);
					}
				}
				else
				{
					scheduleFormatStyle = scheduleFormatStyle.a(this.f);
				}
			}
			Brush brush;
			if (this.a == ScheduleView.WeekView)
			{
				brush = scheduleFormatStyle.a(A_2);
			}
			else
			{
				brush = scheduleFormatStyle.a(A_2);
			}
			if (brush != null)
			{
				A_1.FillRectangle(brush, A_2);
			}
			Font a_ = this.a(scheduleFormatStyle);
			A_5.a(A_1, A_4, A_2, a_, scheduleFormatStyle.a(this.r()));
			scheduleFormatStyle.c();
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x0600015E RID: 350 RVA: 0x0000CD1C File Offset: 0x0000AF1C
		// (set) Token: 0x0600015F RID: 351 RVA: 0x0000CD24 File Offset: 0x0000AF24
		[Description("Indicates whether multiselect is allowed")]
		[DefaultValue(true)]
		[Category("Behavior")]
		public bool MultiSelect
		{
			get
			{
				return this.y;
			}
			set
			{
				this.y = value;
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x06000160 RID: 352 RVA: 0x0000CD2D File Offset: 0x0000AF2D
		// (set) Token: 0x06000161 RID: 353 RVA: 0x0000CD35 File Offset: 0x0000AF35
		[Browsable(false)]
		[DefaultValue("")]
		public override string Text
		{
			get
			{
				return base.Text;
			}
			set
			{
				base.Text = value;
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x06000162 RID: 354 RVA: 0x0000CD3E File Offset: 0x0000AF3E
		// (set) Token: 0x06000163 RID: 355 RVA: 0x0000CD46 File Offset: 0x0000AF46
		[Browsable(false)]
		[Localizable(true)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new Font Font
		{
			get
			{
				return base.Font;
			}
			set
			{
				base.Font = value;
			}
		}

		// Token: 0x06000164 RID: 356 RVA: 0x0000CD50 File Offset: 0x0000AF50
		private int I()
		{
			if (this.r)
			{
				int num = this.n * 2 + 2;
				int num2 = this.n * 2 + 2;
				if (this.ap() && this.Z)
				{
					num += this.n;
					num2 += this.n;
				}
				num2 -= this.d * (this.n + this.e);
				int num3 = 0;
				int num4 = 0;
				foreach (object obj in this.g)
				{
					JNSAU jnsau = (JNSAU)obj;
					if (jnsau.a.Bottom > num2 || (jnsau.a.Bottom == num2 && num3 == 0))
					{
						num3++;
						num2 = jnsau.a.Bottom;
					}
					if (jnsau.a.Bottom > num || (jnsau.a.Bottom == num && num4 == 0))
					{
						if (this.z > 0 && num4 >= this.z)
						{
							jnsau.c = false;
						}
						else
						{
							jnsau.c = true;
							num = jnsau.a.Bottom;
							num4++;
						}
					}
				}
				if (base.VisualStyle == VisualStyle.Office2007)
				{
					if (this.AddNewMode == AddNewMode.Automatic && num3 > 0)
					{
						num3++;
						num += this.n + this.e;
					}
					this.J();
				}
				this.c = num3;
				return num;
			}
			if (this.ap() && this.Z)
			{
				return this.n * 2;
			}
			return this.n;
		}

		// Token: 0x06000165 RID: 357 RVA: 0x0000CEEC File Offset: 0x0000B0EC
		private void J()
		{
			foreach (object obj in this.a)
			{
				JNSAY jnsay = (JNSAY)obj;
				int num = this.n + 2;
				if (this.ap())
				{
					num += this.n;
				}
				num -= this.d * (this.n + this.e);
				int num2 = 0;
				foreach (object obj2 in this.g)
				{
					JNSAU jnsau = (JNSAU)obj2;
					if (jnsau.a().StartTime.Date <= jnsay.a() && jnsau.a().EndTime > jnsay.a() && jnsau.a.Bottom >= num)
					{
						num2++;
						num = jnsau.a.Bottom;
					}
				}
				if (num2 > 0 && this.d > 0)
				{
					jnsay.c(true);
				}
				else
				{
					jnsay.c(false);
				}
				if (this.c > 0 && num2 - this.d > this.z && this.z > 0)
				{
					jnsay.d(true);
				}
				else
				{
					jnsay.d(false);
				}
			}
		}

		// Token: 0x06000166 RID: 358 RVA: 0x0000D084 File Offset: 0x0000B284
		public void MoveNext()
		{
			if (this.a == ScheduleView.MonthView)
			{
				int num = this.q * 7;
				this.Date = this.e.AddDays((double)num);
				return;
			}
			if (this.View == ScheduleView.WeekView)
			{
				int num = 7;
				this.Date = this.e.AddDays((double)num);
				return;
			}
			if (this.View == ScheduleView.DayView)
			{
				if (this.a.Count > 0)
				{
					DateTime dateTime = this.a[this.a.Count - 1].AddDays(1.0);
					if (dateTime > this.MaxDate)
					{
						return;
					}
					this.a.a(0);
					this.a.Add(dateTime);
					return;
				}
			}
			else
			{
				this.Date = this.e.AddDays(7.0);
			}
		}

		// Token: 0x06000167 RID: 359 RVA: 0x0000D15C File Offset: 0x0000B35C
		public void MovePrevious()
		{
			if (this.a == ScheduleView.MonthView)
			{
				int num = this.q * 7;
				this.Date = this.e.AddDays((double)(-(double)num));
				return;
			}
			if (this.a == ScheduleView.WeekView)
			{
				int num = 7;
				this.Date = this.e.AddDays((double)(-(double)num));
				return;
			}
			if (this.View == ScheduleView.DayView)
			{
				if (this.a.Count > 0)
				{
					DateTime dateTime = this.a[0].AddDays(-1.0);
					if (dateTime < this.MinDate)
					{
						return;
					}
					this.a.a(this.a.Count - 1);
					this.a.Add(dateTime);
					return;
				}
			}
			else
			{
				this.Date = this.e.AddDays(-7.0);
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x06000168 RID: 360 RVA: 0x0000D234 File Offset: 0x0000B434
		// (set) Token: 0x06000169 RID: 361 RVA: 0x0000D23C File Offset: 0x0000B43C
		[DefaultValue(5)]
		[Localizable(true)]
		[Description("Indicates the number of weeks displayed by the Schedule on month view.")]
		[Category("Dates/Times")]
		public int Weeks
		{
			get
			{
				return this.q;
			}
			set
			{
				if (this.q != value)
				{
					if (value > 6 || value < 1)
					{
						return;
					}
					if (value > 0)
					{
						this.q = value;
					}
					else
					{
						this.q = 1;
					}
					this.@as();
				}
			}
		}

		// Token: 0x0600016A RID: 362 RVA: 0x0000D26C File Offset: 0x0000B46C
		private DateTime e(DateTime A_1)
		{
			if (this.a != ScheduleView.DayView)
			{
				return this.f(A_1).AddDays(6.0);
			}
			return A_1;
		}

		// Token: 0x0600016B RID: 363 RVA: 0x0000D29C File Offset: 0x0000B49C
		private DateTime f(DateTime A_1)
		{
			if (this.a != ScheduleView.DayView)
			{
				int num = this.a(A_1.DayOfWeek);
				int num2;
				if ((this.M || this.a == ScheduleView.WeekView) && this.a != ScheduleView.DayView && this.c == ScheduleDayOfWeek.Sunday)
				{
					this.b = ScheduleDayOfWeek.Monday;
					num = this.a(A_1.DayOfWeek);
					num2 = 2;
				}
				else
				{
					num2 = this.a(this.c);
				}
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
				return A_1.Subtract(new TimeSpan(days, 0, 0, 0));
			}
			if (A_1.Date < this.j.Date)
			{
				return this.j;
			}
			return A_1;
		}

		// Token: 0x0600016C RID: 364 RVA: 0x0000D358 File Offset: 0x0000B558
		private void K()
		{
			if (this.m)
			{
				this.a(this.e);
				return;
			}
			int num = 7;
			DateRange dateRange = this.DateRange;
			this.a.a();
			if (this.a == ScheduleView.MonthView)
			{
				num = this.q * 7;
			}
			this.e = this.f(this.e);
			DateTime a_ = this.e;
			if (this.e.AddDays((double)(num - 1)) > this.e(this.i) && this.e.AddDays(-7.0) >= this.f(this.e))
			{
				this.Date = this.e.AddDays(-7.0);
				return;
			}
			if (this.e < this.f(this.j))
			{
				this.Date = this.f(this.j);
				return;
			}
			for (int i = 0; i < num; i++)
			{
				this.Dates.a(a_);
				a_ = a_.AddDays(1.0);
			}
			DateRange dateRange2 = this.DateRange;
			this.A();
			if (dateRange2.End != dateRange.End || dateRange2.Start != dateRange.Start)
			{
				this.OnDatesChanged(EventArgs.Empty);
				this.z = true;
				this.n = true;
			}
		}

		// Token: 0x0600016D RID: 365 RVA: 0x0000D4C4 File Offset: 0x0000B6C4
		private new JNSAY a(DateTime A_1, int A_2, int A_3)
		{
			if (A_2 > A_3)
			{
				return null;
			}
			int num = (A_3 + A_2) / 2;
			JNSAY jnsay = this.b.a(num);
			int num2 = jnsay.a().CompareTo(A_1);
			if (num2 == 0)
			{
				return jnsay;
			}
			if (num2 > 0)
			{
				return this.a(A_1, A_2, num - 1);
			}
			return this.a(A_1, num + 1, A_3);
		}

		// Token: 0x0600016E RID: 366 RVA: 0x0000D51C File Offset: 0x0000B71C
		public void SetDateBackColor(DateTime date, Color backColor)
		{
			JNSAY jnsay = this.a(date.Date, 0, this.b.Count - 1);
			if (jnsay == null)
			{
				jnsay = new JNSAY(date.Date);
				jnsay.a(new ScheduleFormatStyle(this, PredefinedStyle.None));
				jnsay.a().BackColor = backColor;
				this.b.a(jnsay, 0, this.b.Count - 1, this.b.Count);
				this.@as();
				return;
			}
			if (jnsay.a() == null)
			{
				jnsay.a(new ScheduleFormatStyle(this, PredefinedStyle.None));
			}
			jnsay.a().BackColor = backColor;
			base.Invalidate();
		}

		// Token: 0x0600016F RID: 367 RVA: 0x0000D5C4 File Offset: 0x0000B7C4
		public void SetDateForeColor(DateTime date, Color foreColor)
		{
			JNSAY jnsay = this.a(date.Date, 0, this.b.Count - 1);
			if (jnsay == null)
			{
				jnsay = new JNSAY(date.Date);
				jnsay.a(new ScheduleFormatStyle(this, PredefinedStyle.None));
				jnsay.a().ForeColor = foreColor;
				this.b.a(jnsay);
				this.@as();
				return;
			}
			if (jnsay.a() == null)
			{
				jnsay.a(new ScheduleFormatStyle(this, PredefinedStyle.None));
			}
			jnsay.a().ForeColor = foreColor;
			base.Invalidate();
		}

		// Token: 0x06000170 RID: 368 RVA: 0x0000D650 File Offset: 0x0000B850
		public void SetDateFormatStyle(DateTime date, ScheduleFormatStyle style)
		{
			JNSAY jnsay = this.a(date.Date, 0, this.b.Count - 1);
			style.a = this;
			if (jnsay == null)
			{
				jnsay = new JNSAY(date.Date);
				jnsay.a(style);
				this.b.a(jnsay);
				this.@as();
				return;
			}
			jnsay.a(style);
			base.Invalidate();
		}

		// Token: 0x06000171 RID: 369 RVA: 0x0000D6B8 File Offset: 0x0000B8B8
		private new void b(Graphics A_1)
		{
			this.L();
			if (base.m())
			{
				base.b(false);
				return;
			}
			base.a(0);
			if (this.q == 1)
			{
				this.View = ScheduleView.WeekView;
				this.e(A_1);
				return;
			}
			this.K();
			this.z();
			int num = 0;
			bool flag = false;
			if (this.b == TriState.True || (this.b == TriState.Empty && base.VisualStyle == VisualStyle.Office2007))
			{
				num = this.n;
				flag = true;
			}
			int num2 = this.n;
			int num3 = base.ClientRectangle.Height - num2;
			int num4 = base.ClientRectangle.Left + num;
			int num5 = num2 + base.ClientRectangle.Top;
			if (this.ap() && this.Z)
			{
				num5 += num2 + 1;
				num3 -= num2 + 1;
			}
			int top = base.ClientRectangle.Top;
			base.o().c(104);
			base.b(0, 104, this.Weeks, this.b);
			base.a(true);
			int num6 = 7;
			if (this.M)
			{
				num6--;
			}
			int num7 = (base.ClientRectangle.Width - num) % num6;
			int num8 = num3 % this.q;
			num7++;
			num8++;
			int num9 = num3 / this.q;
			int num10 = (base.ClientRectangle.Width - num) / num6;
			this.a.a();
			Rectangle bounds = Rectangle.Empty;
			int num11 = num9 / 2;
			int num12 = num9 % 2;
			int num13 = 1;
			string text = string.Empty;
			DateTimeFormatInfo currentInfo = DateTimeFormatInfo.CurrentInfo;
			bool flag2 = false;
			bool flag3 = false;
			int num14 = 1;
			int num15 = 0;
			this.a = new JNSAP();
			this.b = new Rectangle(base.ClientRectangle.Left + num, num5, base.ClientRectangle.Width - num, num3);
			int num16 = base.ClientRectangle.Top;
			this.b = new JNSAP();
			if (this.ap() && this.Z)
			{
				num16 += this.n;
			}
			JNSA jnsa = new JNSA(!this.UseCompatibleTextRendering);
			foreach (object obj in this.a)
			{
				DateTime dateTime = (DateTime)obj;
				if (text == string.Empty || dateTime.Day == 1)
				{
					if (base.VisualStyle == VisualStyle.Office2007)
					{
						text = currentInfo.GetAbbreviatedMonthName(dateTime.Month) + global::a.a("ᒉ") + dateTime.Day;
					}
					else
					{
						text = currentInfo.GetMonthName(dateTime.Month) + global::a.a("ᒉ") + dateTime.Day;
					}
					int num17 = (int)jnsa.a(A_1, text, this.MonthFont, 0).Width;
					if (num17 >= num10)
					{
						text = currentInfo.GetAbbreviatedMonthName(dateTime.Month) + global::a.a("ᒉ") + dateTime.Day;
					}
				}
				else
				{
					text = dateTime.Day.ToString(Application.CurrentCulture);
				}
				int num18 = num9;
				if (this.M)
				{
					if (dateTime.DayOfWeek == DayOfWeek.Saturday)
					{
						num18 = num11;
						flag2 = true;
					}
					else if (dateTime.DayOfWeek == DayOfWeek.Sunday)
					{
						num18 = num11 + num12;
						flag3 = true;
					}
				}
				if (num13 == this.q && !flag2)
				{
					num18 += num8;
				}
				bounds = new Rectangle(num4, num5, num10, num18);
				JNSAY jnsay = this.a(dateTime, 0, this.b.Count - 1);
				if (jnsay == null)
				{
					jnsay = new JNSAY(dateTime, bounds, text);
				}
				else
				{
					jnsay.a = bounds;
					jnsay.a(text);
				}
				if (base.VisualStyle == VisualStyle.Office2007)
				{
					Rectangle bounds2 = new Rectangle(num4, num5, num10, this.n);
					jnsay.a = new JNSBC(dateTime, bounds2);
				}
				if (dateTime < this.j || dateTime > this.i)
				{
					jnsay.f(false);
				}
				else
				{
					jnsay.f(true);
				}
				jnsay.b(num14);
				if (bounds.Right + num10 > this.h())
				{
					JNSAY jnsay2 = jnsay;
					jnsay2.a.Width = jnsay2.a.Width + num7;
					if (jnsay.a != null)
					{
						JNSBC jnsbc = jnsay.a;
						jnsbc.a.Width = jnsbc.a.Width + num7;
					}
					if (flag3)
					{
						if (flag)
						{
							int num19 = 0;
							if (base.VisualStyle == VisualStyle.Office2007)
							{
								num19 = this.n;
							}
							Rectangle rect = new Rectangle(base.ClientRectangle.Left, num5 + num19, num, num18 - num19);
							JNSBC jnsbc2 = new JNSBC(rect, global::a.a(""));
							jnsbc2.a = new DateRange(dateTime.AddDays(-6.0), dateTime);
							this.b.a(jnsbc2);
						}
						num5 += num18;
						num4 = base.ClientRectangle.Left + num;
						num13++;
						num14 = 1;
					}
					else if (!flag2)
					{
						if (flag)
						{
							int num20 = 0;
							if (base.VisualStyle == VisualStyle.Office2007)
							{
								num20 = this.n;
							}
							Rectangle rect2 = new Rectangle(base.ClientRectangle.Left, num5 + num20, num, num18 - num20);
							JNSBC jnsbc3 = new JNSBC(rect2, global::a.a(""));
							jnsbc3.a = new DateRange(dateTime.AddDays(-6.0), dateTime);
							this.b.a(jnsbc3);
						}
						num4 = base.ClientRectangle.Left + num;
						num5 += num18;
						num13++;
						num14 = 1;
					}
					else
					{
						num5 += num18;
					}
				}
				else
				{
					num4 += num10;
					num14++;
					if (this.M)
					{
						if (flag2)
						{
							num5 += num18;
							num4 -= num10;
							num14--;
						}
						else if (flag3)
						{
							num5 -= num18 - num12;
							if (num13 == this.q)
							{
								num5 += num8;
							}
						}
					}
				}
				if (num15 < 7)
				{
					bool flag4 = false;
					DayOfWeek a_ = DayOfWeek.Monday;
					if (flag2)
					{
						flag4 = true;
						a_ = dateTime.DayOfWeek;
					}
					else if (!flag3)
					{
						flag4 = true;
						a_ = dateTime.DayOfWeek;
					}
					if (flag4)
					{
						JNSBC jnsbc4 = new JNSBC(new Rectangle(jnsay.a.Left, num16, jnsay.a.Width, this.n), global::a.a(""));
						if (jnsbc4.a.Right > this.h())
						{
							JNSBC jnsbc5 = jnsbc4;
							jnsbc5.a.Width = jnsbc5.a.Width - 1;
						}
						jnsbc4.a(a_);
						jnsbc4.a(jnsay.a());
						this.a.a(jnsbc4);
					}
					num15++;
				}
				flag2 = false;
				flag3 = false;
				if (this.ap())
				{
					jnsay.a(this.CurrentOwner);
				}
				this.a.a(jnsay);
			}
			ScheduleFormatStyle scheduleFormatStyle = new ScheduleFormatStyle(this.i);
			this.a(A_1, jnsa, scheduleFormatStyle.a(this.MonthFont), false);
			jnsa.c();
			scheduleFormatStyle.c();
			this.x();
			this.N = false;
			this.c(A_1);
		}

		// Token: 0x06000172 RID: 370 RVA: 0x0000DE30 File Offset: 0x0000C030
		private void c(Graphics A_1)
		{
			DateTimeFormatInfo currentInfo = DateTimeFormatInfo.CurrentInfo;
			bool flag = true;
			foreach (object obj in this.a)
			{
				JNSBC jnsbc = (JNSBC)obj;
				string text;
				if (this.M && jnsbc.a() == DayOfWeek.Saturday)
				{
					text = currentInfo.GetDayName(jnsbc.a()) + global::a.a("ᒘ") + currentInfo.GetDayName(DayOfWeek.Sunday);
				}
				else
				{
					text = currentInfo.GetDayName(jnsbc.a());
				}
				JNSA jnsa = new JNSA(!this.UseCompatibleTextRendering);
				int num = (int)jnsa.a(A_1, text, this.MonthFont, 0).Width;
				jnsa.c();
				if (num >= jnsbc.a.Width)
				{
					flag = false;
					break;
				}
				jnsbc.a(text);
			}
			if (!flag)
			{
				foreach (object obj2 in this.a)
				{
					JNSBC jnsbc2 = (JNSBC)obj2;
					string text;
					if (this.M && jnsbc2.a() == DayOfWeek.Saturday)
					{
						text = currentInfo.GetAbbreviatedDayName(jnsbc2.a()) + global::a.a("ᒘ") + currentInfo.GetAbbreviatedDayName(DayOfWeek.Sunday);
					}
					else
					{
						text = currentInfo.GetAbbreviatedDayName(jnsbc2.a());
					}
					jnsbc2.a(text);
				}
			}
		}

		// Token: 0x06000173 RID: 371 RVA: 0x0000DFC4 File Offset: 0x0000C1C4
		private new void a(Graphics A_1, JNSA A_2, Font A_3, bool A_4)
		{
			if (this.b != null)
			{
				foreach (object obj in this.b)
				{
					JNSBC jnsbc = (JNSBC)obj;
					DateTime start = jnsbc.a.Start;
					DateTime end = jnsbc.a.End;
					if (!A_4)
					{
						string str = start.ToString(global::a.a("ᒶᒶᒶᒉᓍᓍ"));
						string str2 = global::a.a("");
						if (end.Month == start.Month)
						{
							str2 = end.ToString(global::a.a("ᓍᓍ"));
						}
						else
						{
							str2 = end.ToString(global::a.a("ᒶᒶᒶᒉᓍᓍ"));
						}
						string text = str + global::a.a("ᒖ") + str2;
						int num = (int)A_2.a(A_1, text, this.MonthFont, 0).Width + 1;
						if (num > jnsbc.a.Height)
						{
							this.a(A_1, A_2, A_3, true);
							break;
						}
						jnsbc.a(text);
					}
					else
					{
						string str3 = start.ToString(global::a.a("ᒶᒉᓍᓍ"));
						string str4 = global::a.a("");
						if (end.Month == start.Month)
						{
							str4 = end.ToString(global::a.a("ᓍᓍ"));
						}
						else
						{
							str4 = end.ToString(global::a.a("ᒶᒉᓍᓍ"));
						}
						jnsbc.a(str3 + global::a.a("ᒖ") + str4);
					}
				}
			}
		}

		// Token: 0x06000174 RID: 372 RVA: 0x0000E17C File Offset: 0x0000C37C
		private void d(Graphics A_1)
		{
			bool flag = true;
			ScheduleFormatStyle scheduleFormatStyle = new ScheduleFormatStyle(this.i);
			foreach (object obj in this.a)
			{
				JNSAY jnsay = (JNSAY)obj;
				string text = jnsay.a().ToLongDateString();
				Rectangle rect = jnsay.a;
				rect.Height = this.n;
				if (rect.Right > this.h())
				{
					rect.Width--;
				}
				JNSBC jnsbc = new JNSBC(rect, text);
				jnsbc.a(jnsay.a());
				JNSA jnsa = new JNSA(!this.UseCompatibleTextRendering);
				int num = (int)jnsa.a(A_1, text, this.a(scheduleFormatStyle), 0).Width;
				jnsa.c();
				if (num >= jnsbc.a.Width)
				{
					flag = false;
				}
				jnsbc.a(jnsay.a());
				this.a.a(jnsbc);
			}
			if (this.g != global::a.a(""))
			{
				using (IEnumerator enumerator2 = this.a.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						object obj2 = enumerator2.Current;
						JNSBC jnsbc2 = (JNSBC)obj2;
						string text = jnsbc2.a().Date.ToString(this.g, Application.CurrentCulture);
						jnsbc2.a(text);
					}
					goto IL_1ED;
				}
			}
			if (!flag)
			{
				foreach (object obj3 in this.a)
				{
					JNSBC jnsbc3 = (JNSBC)obj3;
					string text = jnsbc3.a().Date.ToShortDateString();
					jnsbc3.a(text);
				}
			}
			IL_1ED:
			scheduleFormatStyle.c();
		}

		// Token: 0x06000175 RID: 373 RVA: 0x0000E3A4 File Offset: 0x0000C5A4
		internal new Font a(ScheduleFormatStyle A_1)
		{
			if (this.a == ScheduleView.DayView)
			{
				if (A_1 != null)
				{
					return A_1.a(this.DayFont);
				}
				return this.DayFont;
			}
			else if (this.a == ScheduleView.WeekView)
			{
				if (A_1 != null)
				{
					return A_1.a(this.WeekFont);
				}
				return this.WeekFont;
			}
			else
			{
				if (A_1 != null)
				{
					return A_1.a(this.MonthFont);
				}
				return this.MonthFont;
			}
		}

		// Token: 0x06000176 RID: 374 RVA: 0x0000E408 File Offset: 0x0000C608
		private void e(Graphics A_1)
		{
			this.L();
			bool flag = false;
			if (base.m())
			{
				base.b(false);
				return;
			}
			base.a(0);
			this.b = null;
			if (A_1 == null)
			{
				A_1 = base.CreateGraphics();
				flag = true;
			}
			this.K();
			this.z();
			int num = this.n;
			base.b(0, 104, 1, this.b);
			base.a(true);
			int num2 = base.ClientRectangle.Top;
			int num3;
			if (!this.ap() || !this.Z)
			{
				num3 = base.ClientRectangle.Height / 3;
			}
			else
			{
				num3 = (base.ClientRectangle.Height - num) / 3;
				num2 += num;
			}
			int num4 = num2;
			int num5 = base.ClientRectangle.Width / 2;
			int num6 = base.ClientRectangle.Width % 2;
			int num7 = base.ClientRectangle.Height % 3;
			num6++;
			num7++;
			this.a.a();
			Rectangle bounds = Rectangle.Empty;
			int num8 = num3 / 2;
			int num9 = num3 % 2;
			int num10 = 1;
			int num11 = base.ClientRectangle.Left;
			this.a = new JNSAP();
			this.b = base.ClientRectangle;
			foreach (object obj in this.a)
			{
				DateTime dateTime = (DateTime)obj;
				if (num10 == 2)
				{
					num5 += num6;
					num10 = 0;
				}
				int num12 = num3;
				JNSAY jnsay;
				if (dateTime.DayOfWeek == DayOfWeek.Saturday)
				{
					bounds = new Rectangle(num11, num2, num5, num8);
					jnsay = this.a(dateTime, 0, this.b.Count - 1);
					if (jnsay == null)
					{
						jnsay = new JNSAY(dateTime, bounds);
					}
					else
					{
						jnsay.a = bounds;
					}
					num12 = num8;
				}
				else if (dateTime.DayOfWeek == DayOfWeek.Sunday)
				{
					bounds = new Rectangle(num11, num2, num5, num8 + num9);
					jnsay = this.a(dateTime, 0, this.b.Count - 1);
					if (jnsay == null)
					{
						jnsay = new JNSAY(dateTime, bounds);
					}
					else
					{
						jnsay.a = bounds;
					}
					num12 = num8 + num9;
				}
				else
				{
					bounds = new Rectangle(num11, num2, num5, num3);
					jnsay = this.a(dateTime, 0, this.b.Count - 1);
					if (jnsay == null)
					{
						jnsay = new JNSAY(dateTime, bounds);
					}
					else
					{
						jnsay.a = bounds;
					}
				}
				if (bounds.Bottom + num12 > this.i())
				{
					JNSAY jnsay2 = jnsay;
					jnsay2.a.Height = jnsay2.a.Height + num7;
					if (dateTime.DayOfWeek != DayOfWeek.Saturday)
					{
						num11 += num5;
						num2 = num4;
						num10++;
					}
				}
				else
				{
					num2 += num12;
				}
				if (dateTime < this.j || dateTime > this.i)
				{
					jnsay.f(false);
				}
				else
				{
					jnsay.f(true);
				}
				if (this.ap())
				{
					jnsay.a(this.CurrentOwner);
				}
				this.a.a(jnsay);
			}
			this.d(A_1);
			this.q();
			if (flag)
			{
				A_1.Dispose();
				A_1 = null;
			}
			this.N = false;
		}

		// Token: 0x06000177 RID: 375 RVA: 0x0000E764 File Offset: 0x0000C964
		internal new ScheduleHourRangeCollection a(DateRange A_1, ScheduleAppointmentOwner A_2)
		{
			ScheduleHourRangeCollection result;
			if (A_2 != null)
			{
				result = this.WorkingHourSchema.a(A_1, A_2.WorkingHourSchema);
			}
			else
			{
				result = this.WorkingHourSchema.a(A_1);
			}
			return result;
		}

		// Token: 0x06000178 RID: 376 RVA: 0x0000E79C File Offset: 0x0000C99C
		private new ScheduleHourRangeCollection a(ArrayList A_1, DateTime A_2, ScheduleAppointmentOwner A_3)
		{
			foreach (object obj in A_1)
			{
				JNSAY jnsay = (JNSAY)obj;
				if (jnsay.a() == A_2 && jnsay.a() == A_3)
				{
					return jnsay.a();
				}
			}
			return new ScheduleHourRangeCollection(this);
		}

		// Token: 0x06000179 RID: 377 RVA: 0x0000E814 File Offset: 0x0000CA14
		internal void f(Graphics A_1)
		{
			if (!base.Created)
			{
				return;
			}
			bool flag = false;
			if (A_1 == null)
			{
				A_1 = base.CreateGraphics();
				flag = true;
			}
			if (this.a == ScheduleView.DayView)
			{
				this.g(A_1);
			}
			else if (this.a == ScheduleView.MonthView)
			{
				this.b(A_1);
			}
			else
			{
				this.e(A_1);
			}
			if (flag)
			{
				A_1.Dispose();
				A_1 = null;
			}
		}

		// Token: 0x0600017A RID: 378 RVA: 0x0000E870 File Offset: 0x0000CA70
		private void g(Graphics A_1)
		{
			bool flag = false;
			if (A_1 == null)
			{
				A_1 = base.CreateGraphics();
				flag = true;
			}
			this.b = null;
			int num = (int)this.a;
			int num2 = num * 24;
			int num3 = num * (this.DayEndHour - this.DayStartHour);
			this.ai();
			this.z();
			bool flag2 = false;
			this.a = 5;
			if (base.VisualStyle == VisualStyle.Office2007)
			{
				this.a = 0;
			}
			if (this.a.Count == 0)
			{
				this.Dates.a(this.e.Date);
				flag2 = true;
			}
			for (int i = 0; i < this.a.Count; i++)
			{
				DateTime dateTime = this.a[i];
				if (dateTime.Date < this.j.Date || dateTime.Date > this.i)
				{
					this.a.a(i);
					flag2 = true;
					i--;
				}
			}
			if (this.a.Count == 0)
			{
				this.Dates.a(this.e.Date);
				flag2 = true;
			}
			if (!this.a.Contains(this.e))
			{
				this.e = this.a[0];
			}
			if (this.m && this.a.Count == 1)
			{
				this.a(this.a[0]);
				flag2 = false;
			}
			if (flag2)
			{
				this.ad = true;
				this.z = true;
				this.OnDatesChanged(EventArgs.Empty);
				this.ad = false;
				this.A();
			}
			ArrayList arrayList = null;
			if (!this.z)
			{
				arrayList = new ArrayList();
				foreach (object obj in this.a)
				{
					JNSAY value = (JNSAY)obj;
					arrayList.Add(value);
				}
			}
			this.a = new JNSAR();
			if (this.ap())
			{
				using (IEnumerator enumerator2 = this.a.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						object obj2 = enumerator2.Current;
						DateTime dateTime2 = (DateTime)obj2;
						foreach (object obj3 in this.b)
						{
							ScheduleAppointmentOwner scheduleAppointmentOwner = (ScheduleAppointmentOwner)obj3;
							JNSAY jnsay = new JNSAY(dateTime2, scheduleAppointmentOwner);
							if (this.z)
							{
								ScheduleHourRangeCollection hourRanges = this.a(new DateRange(dateTime2, dateTime2.AddDays(1.0)), scheduleAppointmentOwner);
								QueryHourRangeEventArgs queryHourRangeEventArgs = new QueryHourRangeEventArgs(hourRanges, dateTime2, scheduleAppointmentOwner);
								this.OnQueryHourRange(queryHourRangeEventArgs);
								jnsay.a(queryHourRangeEventArgs.HourRanges);
							}
							else
							{
								ScheduleHourRangeCollection a_ = this.a(arrayList, dateTime2, scheduleAppointmentOwner);
								jnsay.a(a_);
							}
							this.a.a(jnsay);
						}
					}
					goto IL_3BA;
				}
			}
			foreach (object obj4 in this.a)
			{
				DateTime dateTime3 = (DateTime)obj4;
				JNSAY jnsay2 = new JNSAY(dateTime3);
				if (this.z)
				{
					ScheduleHourRangeCollection hourRanges2 = this.a(new DateRange(dateTime3, dateTime3.AddDays(1.0)), null);
					QueryHourRangeEventArgs queryHourRangeEventArgs2 = new QueryHourRangeEventArgs(hourRanges2, dateTime3, null);
					this.OnQueryHourRange(queryHourRangeEventArgs2);
					jnsay2.a(queryHourRangeEventArgs2.HourRanges);
				}
				else
				{
					ScheduleHourRangeCollection a_2 = this.a(arrayList, dateTime3, null);
					jnsay2.a(a_2);
				}
				this.a.a(jnsay2);
			}
			IL_3BA:
			arrayList = null;
			this.z = false;
			if (this.d != null)
			{
				this.r = this.d.c();
				TimeSpan timeSpan = new TimeSpan(0, this.f * this.r, 0);
				if (timeSpan.Hours < this.DayStartHour)
				{
					this.r = this.DayStartHour * 60 / this.f;
				}
			}
			else if (this.r < 0)
			{
				this.r = (int)this.e.TotalMinutes / this.f;
			}
			int count = this.a.Count;
			JNSA jnsa = new JNSA(!this.UseCompatibleTextRendering);
			int minutes = this.f.Minutes;
			string a_3 = CultureInfo.CurrentCulture.DateTimeFormat.AMDesignator;
			if (a_3 == global::a.a(""))
			{
				a_3 = global::a.a("ᒙᒙ");
			}
			int num4 = (int)jnsa.a(A_1, a_3, this.DayFont, 0).Width;
			if (this.UseCompatibleTextRendering)
			{
				num4 += 2;
			}
			int num5;
			if (this.a == Interval.SixtyMinutes)
			{
				num5 = (int)jnsa.a(A_1, global::a.a("ᒚᒛᒣ"), this.a, 0).Width + num4;
			}
			else
			{
				num5 = (int)jnsa.a(A_1, global::a.a("ᒚᒛ"), this.a, 0).Width + num4;
			}
			jnsa.c();
			this.p = num5 + 5 + this.a + base.ClientRectangle.Left;
			this.a.a();
			int num6 = 0;
			if (this.B < count && this.B > 0)
			{
				num6 = (this.h() - this.p - (this.B - 1) * this.a) / this.B;
			}
			else
			{
				num6 = (this.h() - this.p - (count - 1) * this.a) / count;
			}
			if (this.a == null)
			{
				this.Date.ToLongDateString();
				this.a = new JNSAC(this, this.a, this.n, this.p - this.a - base.ClientRectangle.Left - this.s * (num6 + this.a), this.a, this.b);
				this.a.a(this.p - this.a - base.ClientRectangle.Left - this.s * (num6 + this.a));
				this.a.c = this.ap();
				this.a.Font = this.DayFont;
				this.a.c = num6 + this.a;
				this.a.BringToFront();
				this.a.Bounds = new Rectangle(base.ClientRectangle.Left, base.ClientRectangle.Top, this.GetHeaderControlWidth(), this.g);
				base.Controls.Add(this.a);
				this.a.d = count;
				if (this.a(A_1))
				{
					this.a(this.a, false);
					if (flag)
					{
						A_1.Dispose();
					}
					return;
				}
				if (this.r)
				{
					this.g = this.I() + 2;
				}
				else
				{
					this.g = this.o;
					if (this.ap() && this.Z)
					{
						this.g += this.o;
					}
				}
				this.a(this.a, false);
			}
			else
			{
				this.a.Visible = false;
				this.a.a(this.p - this.a - base.ClientRectangle.Left - this.s * (num6 + this.a));
				this.a.c = this.ap();
				this.a.Bounds = new Rectangle(base.ClientRectangle.Left, base.ClientRectangle.Top, this.GetHeaderControlWidth(), this.g);
				this.a.c = num6 + this.a;
				this.a.d = count;
				if (this.a(A_1))
				{
					if (flag)
					{
						A_1.Dispose();
					}
					return;
				}
				this.g = this.I() + 2;
				this.a.a = this.n;
				this.a.a(this.a);
				this.a.a = true;
			}
			if (this.r)
			{
				this.g = this.I() + 2;
				this.a.a = this.n;
			}
			else
			{
				this.g = this.o;
				if (this.ap() && this.Z)
				{
					this.g += this.o;
				}
				this.a.a = this.o;
			}
			this.a.a(this.p - this.a - base.ClientRectangle.Left - this.s * (num6 + this.a));
			double num7 = ((double)base.ClientRectangle.Height - (double)this.g) / (double)this.n;
			int num8 = (base.ClientRectangle.Height - this.g) / this.n;
			num7 = (num7 - (double)num8) * (double)this.n;
			this.h = (int)Math.Round(num7);
			if (this.h > 0)
			{
				if (this.r)
				{
					this.g += this.h;
				}
				else if ((base.ClientRectangle.Height - this.g) / this.n > 0)
				{
					this.n += this.h / ((base.ClientRectangle.Height - this.g) / this.n);
				}
			}
			int num9 = (base.ClientRectangle.Height - this.g) / this.n;
			if (num9 > num3)
			{
				this.n = (base.ClientRectangle.Height - this.g) / num3;
				if (this.r)
				{
					this.g += base.ClientRectangle.Height - this.g - num3 * this.n;
				}
				num9 = num3;
			}
			int num10 = this.r + num9;
			if (num10 > num2)
			{
				this.r -= num10 - num2;
			}
			if (this.r + num9 > this.DayEndHour * num)
			{
				this.r -= this.r + num9 - this.DayEndHour * num;
				if (this.r < this.DayStartHour * num)
				{
					this.r = this.DayStartHour * num;
				}
			}
			if (this.r < 0)
			{
				this.r = 0;
			}
			this.f = new TimeSpan(0, this.r * this.f, 0);
			if (this.d != null && this.d.c() != this.r)
			{
				this.d.c(this.r);
			}
			if (this.r && base.ClientRectangle.Height - (num2 - this.r) * this.n - this.g > 0)
			{
				this.g = base.ClientRectangle.Height - (num2 - this.r) * this.n;
			}
			if (!this.d())
			{
				base.a(0);
			}
			else
			{
				base.a(this.g);
			}
			this.N = false;
			if ((base.ClientRectangle.Height - this.g) / this.n >= num3)
			{
				base.a(false);
			}
			else
			{
				base.a(true);
			}
			if (this.B < count && this.B > 0)
			{
				num6 = (this.h() - this.p - (this.B - 1) * this.a) / this.B;
			}
			else
			{
				num6 = (this.h() - this.p - (count - 1) * this.a) / count;
			}
			int num11 = this.g + base.ClientRectangle.Top;
			this.b = new Rectangle(this.p - this.a, this.g, this.h() - (this.p - this.a), base.ClientRectangle.Height - this.g);
			int num12 = this.p - this.s * (num6 + this.a);
			int num13 = num6;
			foreach (object obj5 in this.a)
			{
				JNSAY jnsay3 = (JNSAY)obj5;
				jnsay3.a().a();
				int num14;
				if (this.h() - num12 - num6 < count && this.h() - num12 - num6 > 0)
				{
					if (count > num6 && jnsay3.c() < this.a.Count - 1)
					{
						num14 = 0;
					}
					else
					{
						num14 = this.h() - num12 - num6;
					}
				}
				else
				{
					num14 = 0;
				}
				jnsay3.a = new Rectangle(num12, this.g + base.ClientRectangle.Top, num13 + num14, base.ClientRectangle.Height - this.g);
				num11 = this.g + base.ClientRectangle.Top;
				DateTime dateTime4 = jnsay3.a().Add(this.f.Subtract(new TimeSpan(0, this.f, 0)));
				for (int j = this.r - 1; j >= 0; j--)
				{
					num11 -= this.n;
					Rectangle bounds = new Rectangle(num12, num11, num13 + num14, this.n);
					JNSBC jnsbc = new JNSBC(j, bounds);
					jnsbc.a(dateTime4);
					jnsbc.a(jnsay3.a().DayOfWeek);
					jnsbc.c(this.a(jnsay3.a(), dateTime4, new TimeSpan(0, this.f, 0)));
					jnsbc.c(j);
					jnsay3.a().a(jnsbc);
					jnsbc.a(jnsay3);
					dateTime4 = dateTime4.Subtract(new TimeSpan(0, this.f, 0));
				}
				jnsay3.a().b();
				num11 = this.g + base.ClientRectangle.Top;
				dateTime4 = jnsay3.a().Add(this.f);
				for (int k = this.r; k < num2; k++)
				{
					Rectangle bounds2 = new Rectangle(num12, num11, num13 + num14, this.n);
					JNSBC jnsbc2 = new JNSBC(k, bounds2);
					jnsbc2.a(dateTime4);
					num11 += this.n;
					jnsbc2.a(jnsay3.a().DayOfWeek);
					jnsbc2.c(this.a(jnsay3.a(), dateTime4, new TimeSpan(0, this.f, 0)));
					jnsay3.a().a(jnsbc2);
					jnsbc2.a(jnsay3);
					dateTime4 = dateTime4.AddMinutes((double)this.f);
				}
				num12 += num13 + this.a + num14;
			}
			if (this.d == null)
			{
				this.d = this.a.a(0).a().a(this.r);
			}
			else
			{
				this.d = this.a.a(0).a().a(this.d.c());
			}
			int num15 = this.r - this.aw();
			base.o().d(num15);
			base.b(0, num3 - 1, num9, num15);
			this.a.Size = new Size(this.GetHeaderControlWidth(), this.g);
			this.a.Visible = true;
			this.o();
			this.r = this.d.c();
			if (this.r + base.o().g() >= num2)
			{
				int num16 = this.i() - this.a.a(0).a().a(num2 - 1).a.Bottom;
				int num17 = num16 / this.n;
				if (num17 > 0)
				{
					JNSAZ jnsaz = base.o();
					jnsaz.d(jnsaz.j() - -num17);
				}
			}
			if (flag)
			{
				A_1.Dispose();
			}
			try
			{
				if (num6 <= 1)
				{
					base.a(0, count - 1, 1, this.s);
					if (count > 1)
					{
						base.b(true);
					}
					else
					{
						base.b(false);
					}
				}
				else
				{
					base.a(0, count - 1, (this.h() - this.p) / num6, this.s);
					if ((this.h() - this.p) / (num6 - 1) >= count)
					{
						base.b(false);
					}
					else
					{
						base.b(true);
					}
				}
			}
			catch
			{
				base.b(true);
			}
		}

		// Token: 0x0600017B RID: 379 RVA: 0x0000FA44 File Offset: 0x0000DC44
		private void L()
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
		}

		// Token: 0x0600017C RID: 380 RVA: 0x0000FA7C File Offset: 0x0000DC7C
		private void h(Graphics A_1)
		{
			int num = this.DayFont.Height + 6;
			if (num < 24)
			{
				num = 24;
			}
			if (this.a == null)
			{
				this.a = new JNSAT(this, this.PreviousAppointmentText, FindButtonType.FindPrevious);
			}
			if (this.b == null)
			{
				this.b = new JNSAT(this, this.NextAppointmentText, FindButtonType.FindNext);
			}
			JNSA jnsa = new JNSA(false);
			jnsa.b(true);
			int num2 = (int)jnsa.a(A_1, this.PreviousAppointmentText, this.DayFont, 0).Width + 1;
			int num3 = (int)jnsa.a(A_1, this.NextAppointmentText, this.DayFont, 0).Width + 1;
			int num4 = num2;
			if (num3 > num2)
			{
				num4 = num3;
			}
			int num5 = num4 + 64;
			int num6 = (base.Height - num5) / 2;
			bool flag = false;
			if (num6 < this.g)
			{
				flag = true;
				num5 = 32;
				int num7 = base.Height - this.g;
				num6 = this.g + (num7 - num5) / 2;
				if (num6 < this.g)
				{
					this.L();
					return;
				}
			}
			Rectangle bounds = new Rectangle(this.p - this.a, num6, num, num5);
			Rectangle bounds2 = new Rectangle(base.ClientRectangle.Right - num, num6, num, num5);
			if (bounds2.X < bounds.Right)
			{
				this.L();
				return;
			}
			this.a.Bounds = bounds;
			this.b.Bounds = bounds2;
			this.a.a = flag;
			this.b.a = flag;
			this.a.Enabled = this.f(false);
			this.b.Enabled = this.e(false);
			this.a.a(A_1, false);
			this.b.a(A_1, false);
			base.Controls.Add(this.a);
			base.Controls.Add(this.b);
			this.a.BringToFront();
			this.b.BringToFront();
		}

		// Token: 0x0600017D RID: 381 RVA: 0x0000FC80 File Offset: 0x0000DE80
		private new void b(int A_1)
		{
			ScheduleAppointment scheduleAppointment = null;
			if (this.b != null)
			{
				object obj = null;
				DateTime dateTime = DateTime.MinValue;
				DateTime dateTime2 = DateTime.MinValue;
				string a_ = string.Empty;
				object value = this.b.GetValue(this.b.List[A_1]);
				string description = global::a.a("");
				if (value != null && value != DBNull.Value)
				{
					dateTime = (DateTime)value;
				}
				if (this.c != null)
				{
					object value2 = this.c.GetValue(this.b.List[A_1]);
					if (value2 != null && value2 != DBNull.Value)
					{
						dateTime2 = (DateTime)value2;
					}
				}
				if (this.d != null)
				{
					object value3 = this.d.GetValue(this.b.List[A_1]);
					if (value3 != null && value3 != DBNull.Value)
					{
						a_ = value3.ToString();
					}
				}
				if (this.e != null)
				{
					object value4 = this.e.GetValue(this.b.List[A_1]);
					if (value4 != null && value4 != DBNull.Value)
					{
						description = value4.ToString();
					}
				}
				if (this.a != null)
				{
					obj = this.a.GetValue(this.b.List[A_1]);
				}
				if (dateTime2 != DateTime.MinValue)
				{
					scheduleAppointment = this.a(dateTime, dateTime2, a_);
				}
				else
				{
					scheduleAppointment = this.a(dateTime, dateTime, a_);
				}
				if (obj != DBNull.Value)
				{
					scheduleAppointment.Owner = obj;
				}
				scheduleAppointment.Description = description;
				scheduleAppointment.g = false;
				if (this.f != null)
				{
					object value5 = this.f.GetValue(this.b.List[A_1]);
					if (value5 != null && value5.GetType() == typeof(string))
					{
						string text = (string)value5;
						if (text.Length > 0)
						{
							try
							{
								scheduleAppointment.RecurrencePatternInfo = text;
							}
							catch
							{
								scheduleAppointment.RecurrencePattern = null;
							}
						}
					}
				}
				scheduleAppointment.g = true;
				if (this.g != null)
				{
					object value6 = this.g.GetValue(this.b.List[A_1]);
					if (value6 != null && value6.GetType() == typeof(string))
					{
						string text2 = (string)value6;
						if (text2.Length > 0)
						{
							try
							{
								scheduleAppointment.SettingsInfo = (string)value6;
							}
							catch
							{
							}
						}
					}
				}
			}
			if (scheduleAppointment != null)
			{
				scheduleAppointment.a = this.b.List[A_1];
				scheduleAppointment.a = this;
				this.a = AddAction.DataSourceNotification;
				if (A_1 < this.b.Count - 1)
				{
					this.n = true;
					this.a.Insert(A_1, scheduleAppointment);
				}
				else
				{
					this.n = true;
					this.a.Add(scheduleAppointment);
				}
				scheduleAppointment.a = null;
				scheduleAppointment.a = null;
			}
		}

		// Token: 0x0600017E RID: 382 RVA: 0x0000FF64 File Offset: 0x0000E164
		private void M()
		{
			if (this.b != null && this.b.Count > 0)
			{
				this.ResetReminders();
			}
		}

		// Token: 0x0600017F RID: 383 RVA: 0x0000FF84 File Offset: 0x0000E184
		private void e(ScheduleAppointment A_1)
		{
			if (!this.c && this.b != null)
			{
				this.A = false;
				try
				{
					object obj;
					if (A_1.a != null)
					{
						obj = A_1.a;
					}
					else
					{
						obj = this.b.List[A_1.f];
					}
					if (obj is IEditableObject)
					{
						((IEditableObject)obj).BeginEdit();
					}
					this.b.RemoveAt(A_1.f);
					if (obj is IEditableObject)
					{
						((IEditableObject)obj).EndEdit();
					}
				}
				catch
				{
					this.A = true;
				}
				A_1.f = -1;
				this.A = true;
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x06000180 RID: 384 RVA: 0x00010038 File Offset: 0x0000E238
		// (set) Token: 0x06000181 RID: 385 RVA: 0x00010040 File Offset: 0x0000E240
		[Category("Behavior")]
		[Description("Indicates whether the user can drag the appoinments over non working times")]
		[DefaultValue(true)]
		public bool AllowDragInNonWorkingTime
		{
			get
			{
				return this.B;
			}
			set
			{
				this.B = value;
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x06000182 RID: 386 RVA: 0x00010049 File Offset: 0x0000E249
		// (set) Token: 0x06000183 RID: 387 RVA: 0x00010054 File Offset: 0x0000E254
		[DefaultValue(AllowAppointmentDrag.All)]
		[Description("Indicates which options the user has when dragging appointments.")]
		[Editor(typeof(FlagsEnumEditor), typeof(UITypeEditor))]
		[Category("Behavior")]
		[TypeConverter(typeof(FlagsEnumConverter))]
		public AllowAppointmentDrag AllowAppointmentDrag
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
					foreach (object obj in this.f)
					{
						JNSAU jnsau = (JNSAU)obj;
						jnsau.a(value);
					}
					if (this.a == ScheduleView.DayView)
					{
						foreach (object obj2 in this.g)
						{
							JNSAU jnsau2 = (JNSAU)obj2;
							jnsau2.a(value);
						}
					}
				}
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x06000184 RID: 388 RVA: 0x00010118 File Offset: 0x0000E318
		// (set) Token: 0x06000185 RID: 389 RVA: 0x00010120 File Offset: 0x0000E320
		[Category("Behavior")]
		[Description("Indicates whether edits are allowed")]
		[DefaultValue(true)]
		public bool AllowEdit
		{
			get
			{
				return this.C;
			}
			set
			{
				if (this.C != value)
				{
					this.C = value;
					foreach (object obj in this.f)
					{
						JNSAU jnsau = (JNSAU)obj;
						jnsau.b(value);
					}
					if (this.a == ScheduleView.DayView)
					{
						foreach (object obj2 in this.g)
						{
							JNSAU jnsau2 = (JNSAU)obj2;
							jnsau2.b(value);
						}
					}
				}
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x06000186 RID: 390 RVA: 0x000101E4 File Offset: 0x0000E3E4
		// (set) Token: 0x06000187 RID: 391 RVA: 0x000101EC File Offset: 0x0000E3EC
		[Category("Behavior")]
		[Description("Determines whether the user can resize day columns when in day or work week view.")]
		[DefaultValue(true)]
		public bool AllowDayResize
		{
			get
			{
				return this.E;
			}
			set
			{
				this.E = value;
			}
		}

		// Token: 0x06000188 RID: 392 RVA: 0x000101F8 File Offset: 0x0000E3F8
		internal void f(ScheduleAppointment A_1)
		{
			if ((!this.c || A_1.a == RecurrenceState.Exception) && this.P() != null && A_1.DataRow == null)
			{
				this.G = false;
				object obj = null;
				bool flag = false;
				if (!this.K)
				{
					GetNewObjectEventArgs getNewObjectEventArgs = new GetNewObjectEventArgs();
					this.OnGetNewObject(getNewObjectEventArgs);
					obj = getNewObjectEventArgs.NewObject;
				}
				if (obj == null)
				{
					try
					{
						this.b.AddNew();
						obj = this.b.Current;
						goto IL_8A;
					}
					catch (Exception ex)
					{
						this.a.a(A_1);
						this.b.a(A_1);
						throw ex;
					}
				}
				flag = true;
				IL_8A:
				if (this.b != null)
				{
					A_1.a = obj;
					if (A_1.f < 0 && A_1.a == RecurrenceState.Exception)
					{
						A_1.f = this.b.List.Count - 1;
					}
					this.b.SetValue(obj, A_1.StartTime);
					if (this.c != null)
					{
						this.c.SetValue(obj, A_1.EndTime);
					}
					if (this.d != null && !this.d.IsReadOnly)
					{
						this.d.SetValue(obj, A_1.Text);
					}
					if (this.e != null && !this.e.IsReadOnly)
					{
						this.e.SetValue(obj, A_1.Description);
					}
					if (this.a != null && !this.a.IsReadOnly)
					{
						object owner = A_1.Owner;
						if (owner != null)
						{
							this.a.SetValue(obj, owner);
						}
					}
					if (this.f != null && !this.f.IsReadOnly)
					{
						this.f.SetValue(obj, A_1.RecurrencePatternInfo);
					}
					if (this.g != null && !this.g.IsReadOnly)
					{
						this.g.SetValue(obj, A_1.SettingsInfo);
					}
					if (A_1.d())
					{
						foreach (object obj2 in this.Fields)
						{
							ScheduleField scheduleField = (ScheduleField)obj2;
							if (!this.b(scheduleField) && scheduleField.IncludeInCopy)
							{
								this.b(obj, scheduleField.DataMember, A_1.GetValue(scheduleField));
							}
						}
						A_1.f();
					}
					A_1.a(true);
					A_1.a = this;
				}
				if (flag)
				{
					IList list = this.b.List;
					this.Q();
					this.b.SuspendBinding();
					list.Add(obj);
					this.b.ResumeBinding();
					this.R();
					this.G = true;
				}
			}
		}

		// Token: 0x06000189 RID: 393 RVA: 0x000104AC File Offset: 0x0000E6AC
		internal void g(ScheduleAppointment A_1)
		{
			if (this.b != null)
			{
				this.F = false;
				object obj;
				if (A_1.a != null)
				{
					obj = A_1.a;
				}
				else
				{
					obj = this.b.List[A_1.f];
				}
				if (!A_1.b() && obj is IEditableObject)
				{
					((IEditableObject)obj).BeginEdit();
				}
				if (this.f != null && !this.f.IsReadOnly)
				{
					this.f.SetValue(obj, A_1.RecurrencePatternInfo);
				}
				if (!A_1.b() && obj is IEditableObject)
				{
					((IEditableObject)obj).EndEdit();
				}
				if (this.FilterConditionApplied != null)
				{
					if (A_1.Schedule == null)
					{
						A_1.a = this;
					}
					if (!this.FilterConditionApplied.a(A_1) && this.a.Contains(A_1))
					{
						A_1.b = true;
						this.a.a(A_1);
						A_1.a = this;
						A_1.b = false;
					}
					else
					{
						A_1.a = null;
					}
				}
				if (!A_1.b())
				{
					this.b.EndCurrentEdit();
				}
			}
			this.F = true;
		}

		// Token: 0x0600018A RID: 394 RVA: 0x000105C8 File Offset: 0x0000E7C8
		internal void h(ScheduleAppointment A_1)
		{
			if (this.b != null)
			{
				this.F = false;
				object obj;
				if (A_1.a != null)
				{
					obj = A_1.a;
				}
				else
				{
					if (A_1.f < 0)
					{
						this.F = true;
						return;
					}
					obj = this.b.List[A_1.f];
				}
				if (!A_1.b() && obj is IEditableObject)
				{
					((IEditableObject)obj).BeginEdit();
				}
				if (this.g != null && !this.g.IsReadOnly)
				{
					this.g.SetValue(obj, A_1.SettingsInfo);
				}
				if (!A_1.b() && obj is IEditableObject)
				{
					((IEditableObject)obj).EndEdit();
				}
				if (this.FilterConditionApplied != null && !this.FilterConditionApplied.a(A_1) && this.a.Contains(A_1))
				{
					A_1.b = true;
					this.a.a(A_1);
					A_1.a = this;
					A_1.b = false;
				}
				if (!A_1.b())
				{
					this.b.EndCurrentEdit();
				}
			}
			this.F = true;
		}

		// Token: 0x0600018B RID: 395 RVA: 0x000106E0 File Offset: 0x0000E8E0
		private void i(ScheduleAppointment A_1)
		{
			if (!this.c)
			{
				if (this.b != null)
				{
					if (A_1.RecurrenceState == RecurrenceState.Occurrence)
					{
						A_1.e();
						return;
					}
					this.F = false;
					object obj;
					if (A_1.a != null)
					{
						obj = A_1.a;
					}
					else
					{
						obj = this.b.List[A_1.f];
					}
					if (!A_1.b() && obj is IEditableObject)
					{
						((IEditableObject)obj).BeginEdit();
					}
					if (this.b != null)
					{
						this.b.SetValue(obj, A_1.StartTime);
					}
					if (this.c != null)
					{
						this.c.SetValue(obj, A_1.EndTime);
					}
					if (this.d != null && !this.d.IsReadOnly)
					{
						this.d.SetValue(obj, A_1.Text);
					}
					if (this.e != null && !this.e.IsReadOnly)
					{
						this.e.SetValue(obj, A_1.Description);
					}
					if (this.a != null && !this.a.IsReadOnly)
					{
						object owner = A_1.Owner;
						if (owner != null)
						{
							this.a.SetValue(obj, owner);
						}
					}
					if (!A_1.b() && obj is IEditableObject)
					{
						((IEditableObject)obj).EndEdit();
					}
					if (this.FilterConditionApplied != null)
					{
						if (!this.FilterConditionApplied.a(A_1))
						{
							if (this.a.Contains(A_1))
							{
								A_1.b = true;
								this.a.a(A_1);
								A_1.a = this;
								A_1.b = false;
							}
						}
						else if (!this.a.Contains(A_1))
						{
							this.a.d(A_1);
						}
					}
					if (!A_1.b())
					{
						this.b.EndCurrentEdit();
					}
				}
				this.F = true;
			}
		}

		// Token: 0x0600018C RID: 396 RVA: 0x000108B0 File Offset: 0x0000EAB0
		private ScheduleAppointment c(int A_1)
		{
			foreach (object obj in this.b)
			{
				ScheduleAppointment scheduleAppointment = (ScheduleAppointment)obj;
				if (scheduleAppointment.f == A_1)
				{
					return scheduleAppointment;
				}
			}
			return null;
		}

		// Token: 0x0600018D RID: 397 RVA: 0x00010914 File Offset: 0x0000EB14
		private void d(int A_1)
		{
			ScheduleAppointment scheduleAppointment = this.c(A_1);
			if (scheduleAppointment != null && this.b != null)
			{
				object obj = scheduleAppointment.d;
				DateTime a_ = scheduleAppointment.d;
				DateTime a_2 = scheduleAppointment.c;
				string a_3 = scheduleAppointment.b;
				string a_4 = scheduleAppointment.a;
				object value = this.b.GetValue(this.b.List[A_1]);
				if (value != null && value != DBNull.Value)
				{
					a_ = (DateTime)value;
				}
				if (this.c != null)
				{
					object value2 = this.c.GetValue(this.b.List[A_1]);
					if (value2 != null && value2 != DBNull.Value)
					{
						a_2 = (DateTime)value2;
					}
				}
				if (this.d != null)
				{
					object value3 = this.d.GetValue(this.b.List[A_1]);
					if (value3 != null && value3 != DBNull.Value)
					{
						a_3 = (string)value3;
					}
				}
				if (this.e != null)
				{
					object value4 = this.e.GetValue(this.b.List[A_1]);
					if (value4 != null && value4 != DBNull.Value)
					{
						a_4 = (string)value4;
					}
				}
				if (this.a != null)
				{
					obj = this.a.GetValue(this.b.List[A_1]);
					if (obj == DBNull.Value)
					{
						obj = null;
					}
				}
				scheduleAppointment.g = false;
				if (this.f != null)
				{
					object value5 = this.f.GetValue(this.b.List[A_1]);
					if (value5 != null && value5.GetType() == typeof(string))
					{
						string text = (string)value5;
						if (text.Length > 0)
						{
							try
							{
								scheduleAppointment.RecurrencePatternInfo = text;
							}
							catch
							{
								scheduleAppointment.RecurrencePattern = null;
							}
						}
					}
				}
				if (this.g != null)
				{
					object value6 = this.g.GetValue(this.b.List[A_1]);
					if (value6 != null && value6.GetType() == typeof(string))
					{
						string text2 = (string)value6;
						if (text2.Length > 0)
						{
							try
							{
								scheduleAppointment.SettingsInfo = (string)value6;
							}
							catch
							{
							}
						}
					}
				}
				scheduleAppointment.g = true;
				scheduleAppointment.a(a_, a_2, a_3, obj, a_4);
				if (this.FilterConditionApplied != null)
				{
					if (scheduleAppointment.Schedule == null)
					{
						scheduleAppointment.a = this;
					}
					if (!this.FilterConditionApplied.a(scheduleAppointment))
					{
						if (this.a.Contains(scheduleAppointment))
						{
							scheduleAppointment.b = true;
							this.a.a(scheduleAppointment);
							scheduleAppointment.a = this;
							scheduleAppointment.b = false;
						}
					}
					else if (!this.a.Contains(scheduleAppointment))
					{
						this.a.d(scheduleAppointment);
						scheduleAppointment.a = null;
					}
				}
				this.n = true;
				this.O = true;
				base.Invalidate();
			}
		}

		// Token: 0x0600018E RID: 398 RVA: 0x00010BFC File Offset: 0x0000EDFC
		private void e(int A_1)
		{
			ScheduleAppointment scheduleAppointment = this.c(A_1);
			if (scheduleAppointment != null)
			{
				this.n = true;
				this.a.a(scheduleAppointment);
				this.b.a(scheduleAppointment);
				this.O = true;
				base.Invalidate();
			}
		}

		// Token: 0x0600018F RID: 399 RVA: 0x00010C40 File Offset: 0x0000EE40
		internal bool N()
		{
			return this.P().List != null && typeof(IBindingList).IsAssignableFrom(this.P().List.GetType()) && ((IBindingList)this.P().List).SupportsChangeNotification;
		}

		// Token: 0x06000190 RID: 400 RVA: 0x00010C94 File Offset: 0x0000EE94
		private new void a(object A_1, ItemChangedEventArgs A_2)
		{
			if (base.InvokeRequired)
			{
				JNSAA method = new JNSAA(this.a);
				base.Invoke(method, new object[]
				{
					A_2
				});
				Thread.Sleep(0);
				return;
			}
			this.a(A_2);
		}

		// Token: 0x06000191 RID: 401 RVA: 0x00010CD8 File Offset: 0x0000EED8
		private new void a(ItemChangedEventArgs A_1)
		{
			if (A_1.Index != -1)
			{
				if (!this.N() && this.F)
				{
					this.d(A_1.Index);
					return;
				}
			}
			else if (this.N())
			{
				if (this.P().List != this.a)
				{
					this.a.a();
					this.b.a();
					this.s = true;
					this.ae();
					this.s = false;
					return;
				}
			}
			else
			{
				this.a.a();
				this.b.a();
				this.s = true;
				this.ae();
				this.s = false;
			}
		}

		// Token: 0x06000192 RID: 402 RVA: 0x00010D80 File Offset: 0x0000EF80
		private new void a(ListChangedEventArgs A_1)
		{
			switch (A_1.ListChangedType)
			{
			case ListChangedType.Reset:
				this.s = true;
				this.ae();
				this.s = false;
				return;
			case ListChangedType.ItemAdded:
				break;
			case ListChangedType.ItemDeleted:
				if (this.A)
				{
					this.e(A_1.NewIndex);
					return;
				}
				return;
			case ListChangedType.ItemMoved:
				if (A_1.OldIndex >= 0)
				{
					this.b.a(A_1.OldIndex, A_1.NewIndex);
					return;
				}
				break;
			case ListChangedType.ItemChanged:
				if (this.F)
				{
					this.d(A_1.NewIndex);
					return;
				}
				return;
			default:
				return;
			}
			if (this.G)
			{
				object obj = this.b.List[A_1.NewIndex];
				if (obj is DataRowView)
				{
					DataRowView dataRowView = (DataRowView)obj;
					if (dataRowView.IsNew)
					{
						return;
					}
				}
				this.b(A_1.NewIndex);
				return;
			}
		}

		// Token: 0x06000193 RID: 403 RVA: 0x00010E58 File Offset: 0x0000F058
		private new void a(object A_1, ListChangedEventArgs A_2)
		{
			if (base.InvokeRequired)
			{
				JNSZ method = new JNSZ(this.a);
				base.Invoke(method, new object[]
				{
					A_2
				});
				Thread.Sleep(0);
				return;
			}
			this.a(A_2);
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x06000194 RID: 404 RVA: 0x00010E9C File Offset: 0x0000F09C
		// (set) Token: 0x06000195 RID: 405 RVA: 0x00010EA4 File Offset: 0x0000F0A4
		[DefaultValue(null)]
		[RefreshProperties(RefreshProperties.Repaint)]
		[TypeConverter("System.Windows.Forms.Design.DataSourceConverter, System.Design")]
		[Description("Represent the data source that the Schedule is displaying data for")]
		[Category("Data")]
		[AttributeProvider(typeof(IListSource))]
		public object DataSource
		{
			get
			{
				return this.b;
			}
			set
			{
				this.c(value == null);
				if (this.b is IComponent && this.b != value)
				{
					((IComponent)this.b).Disposed -= this.e;
				}
				bool flag = this.b != value;
				if (value == null)
				{
					this.b = null;
				}
				this.a(value, this.a, false);
				if (this.b is IComponent && flag)
				{
					((IComponent)this.b).Disposed += this.e;
				}
				this.OnDataSourceChanged(EventArgs.Empty);
				if (value == null)
				{
					this.DataMember = global::a.a("");
				}
			}
		}

		// Token: 0x06000196 RID: 406 RVA: 0x00010F5C File Offset: 0x0000F15C
		private void e(object A_1, EventArgs A_2)
		{
			this.DataSource = null;
		}

		// Token: 0x06000197 RID: 407 RVA: 0x00010F65 File Offset: 0x0000F165
		public void SetDataBinding(object dataSource, string dataMember)
		{
			this.a(dataSource, new BindingMemberInfo(dataMember), true);
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x06000198 RID: 408 RVA: 0x00010F75 File Offset: 0x0000F175
		// (set) Token: 0x06000199 RID: 409 RVA: 0x00010F84 File Offset: 0x0000F184
		[Editor("System.Windows.Forms.Design.DataMemberListEditor, System.Design", typeof(UITypeEditor))]
		[Category("Data")]
		[DefaultValue("")]
		[Description("The name of a list in a data source from which the control displays its data.")]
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
					if (this.T())
					{
						this.a = new BindingMemberInfo(value);
					}
					this.a(this.b, new BindingMemberInfo(value), false);
				}
				catch (Exception ex)
				{
					this.a = bindingMemberInfo;
					throw ex;
				}
			}
		}

		// Token: 0x0600019A RID: 410 RVA: 0x00010FDC File Offset: 0x0000F1DC
		private new void a(object A_1, BindingMemberInfo A_2, bool A_3)
		{
			if (this.T())
			{
				this.c(A_1 == null);
			}
			if (this.b == null)
			{
				A_3 = true;
			}
			if (!this.T())
			{
				bool flag = this.b != A_1;
				bool flag2 = !this.a.Equals(A_2);
				if (A_3 || flag || flag2)
				{
					if (this.b is IComponent)
					{
						((IComponent)this.b).Disposed -= this.f;
					}
					this.b = A_1;
					this.a = A_2;
					if (this.b is IComponent)
					{
						((IComponent)this.b).Disposed += this.f;
					}
					CurrencyManager currencyManager = null;
					if (A_1 != null && this.BindingContext != null && A_1 != Convert.DBNull)
					{
						currencyManager = (CurrencyManager)this.BindingContext[A_1, A_2.BindingMember];
					}
					if (this.a != currencyManager)
					{
						this.a = currencyManager;
					}
					if (flag || flag2 || A_3)
					{
						this.a(this.a);
						return;
					}
				}
			}
			else
			{
				if (this.a == null)
				{
					A_3 = true;
					this.ab();
				}
				if (this.a != null)
				{
					if (this.BindingContext != null)
					{
						if (A_3)
						{
							this.a((CurrencyManager)this.BindingContext[this.a]);
							return;
						}
					}
					else
					{
						BindingContext bindingContext = new BindingContext();
						this.a((CurrencyManager)bindingContext[this.a]);
					}
				}
			}
		}

		// Token: 0x0600019B RID: 411 RVA: 0x00011157 File Offset: 0x0000F357
		private void f(object A_1, EventArgs A_2)
		{
			this.a(null, new BindingMemberInfo(global::a.a("")), true);
		}

		// Token: 0x0600019C RID: 412 RVA: 0x00011170 File Offset: 0x0000F370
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
				if (typeof(IList).IsAssignableFrom(itemProperties[i].PropertyType) && itemProperties[i].Name.Equals(A_1.BindingField))
				{
					result = true;
					break;
				}
			}
			return result;
		}

		// Token: 0x0600019D RID: 413 RVA: 0x000111E4 File Offset: 0x0000F3E4
		private new bool b(BindingMemberInfo A_1)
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

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x0600019E RID: 414 RVA: 0x00011259 File Offset: 0x0000F459
		protected CurrencyManager CurrencyManager
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x0600019F RID: 415 RVA: 0x00011261 File Offset: 0x0000F461
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public ScheduleFieldCollection Fields
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x0001126C File Offset: 0x0000F46C
		private new void b(JanusLayoutWriter A_1)
		{
			if (this.ShouldSerializeAllDayAreaBackgroundStyle())
			{
				A_1.AddValue(global::a.a("ᒪᓕᓕᒭᓊᓢᒪᓛᓎᓊᒫᓊᓌᓔᓐᓛᓘᓞᓗᓍᒼᓝᓢᓕᓎ"), this.j);
			}
			if (this.ShouldSerializeAlternatingHourBackgroundStyle())
			{
				A_1.AddValue(global::a.a("ᒪᓕᓝᓎᓛᓗᓊᓝᓒᓗᓐᒱᓘᓞᓛᒫᓊᓌᓔᓐᓛᓘᓞᓗᓍᒼᓝᓢᓕᓎ"), this.e);
			}
			if (this.ShouldSerializeAlternatingMonthDaysFormatStyle())
			{
				A_1.AddValue(global::a.a("ᒪᓕᓝᓎᓛᓗᓊᓝᓒᓗᓐᒶᓘᓗᓝᓑᒭᓊᓢᓜᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.d);
			}
			if (this.ShouldSerializeAlternatingWorkingHourBackgroundStyle())
			{
				A_1.AddValue(global::a.a("ᒪᓕᓝᓎᓛᓗᓊᓝᓒᓗᓐᓀᓘᓛᓔᓒᓗᓐᒱᓘᓞᓛᒫᓊᓌᓔᓐᓛᓘᓞᓗᓍᒼᓝᓢᓕᓎ"), this.m);
			}
			if (this.ShouldSerializeAppointmentOutLineColor())
			{
				A_1.AddValue(global::a.a("ᒪᓙᓙᓘᓒᓗᓝᓖᓎᓗᓝᒸᓞᓝᒵᓒᓗᓎᒬᓘᓕᓘᓛ"), this.d);
			}
			if (this.ShouldSerializeAppointmentsFormatStyle())
			{
				A_1.AddValue(global::a.a("ᒪᓙᓙᓘᓒᓗᓝᓖᓎᓗᓝᓜᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.k);
			}
			if (this.ShouldSerializeBackColor())
			{
				A_1.AddValue(global::a.a("ᒫᓊᓌᓔᒬᓘᓕᓘᓛ"), this.BackColor);
			}
			if (this.ShouldSerializeBlendColor())
			{
				A_1.AddValue(global::a.a("ᒫᓕᓎᓗᓍᒬᓘᓕᓘᓛ"), this.a);
			}
			if (this.ShouldSerializeDayFont())
			{
				A_1.AddValue(global::a.a("ᒭᓊᓢᒯᓘᓗᓝ"), this.d);
			}
			if (base.ShouldSerializeFlatBorderColor())
			{
				A_1.AddValue(global::a.a("ᒯᓕᓊᓝᒫᓘᓛᓍᓎᓛᒬᓘᓕᓘᓛ"), base.FlatBorderColor);
			}
			if (this.ShouldSerializeGridLineColor())
			{
				A_1.AddValue(global::a.a("ᒰᓛᓒᓍᒵᓒᓗᓎᒬᓘᓕᓘᓛ"), this.b);
			}
			if (this.ShouldSerializeHeadersFormatStyle())
			{
				A_1.AddValue(global::a.a("ᒱᓎᓊᓍᓎᓛᓜᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.i);
			}
			if (this.ShouldSerializeHourBackgroundStyle())
			{
				A_1.AddValue(global::a.a("ᒱᓘᓞᓛᒫᓊᓌᓔᓐᓛᓘᓞᓗᓍᒼᓝᓢᓕᓎ"), this.a);
			}
			if (this.ShouldSerializeMonthDaysFormatStyle())
			{
				A_1.AddValue(global::a.a("ᒶᓘᓗᓝᓑᒭᓊᓢᓜᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.c);
			}
			if (this.ShouldSerializeMonthFont())
			{
				A_1.AddValue(global::a.a("ᒶᓘᓗᓝᓑᒯᓘᓗᓝ"), this.b);
			}
			if (base.ShouldSerializeScrollBarStyle())
			{
				A_1.AddValue(global::a.a("ᒼᓌᓛᓘᓕᓕᒫᓊᓛᒼᓝᓢᓕᓎ"), base.ScrollBarStyle);
			}
			if (this.ShouldSerializeSelectedFormatStyle())
			{
				A_1.AddValue(global::a.a("ᒼᓎᓕᓎᓌᓝᓎᓍᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.f);
			}
			if (this.ShouldSerializeSelectedInactiveFormatStyle())
			{
				A_1.AddValue(global::a.a("ᒼᓎᓕᓎᓌᓝᓎᓍᒲᓗᓊᓌᓝᓒᓟᓎᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.g);
			}
			if (this.ShouldSerializeTimeNavigatorFormatStyle())
			{
				A_1.AddValue(global::a.a("ᒽᓒᓖᓎᒷᓊᓟᓒᓐᓊᓝᓘᓛᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.h);
			}
			if (this.ShouldSerializeWeekDaysBackgroundStyle())
			{
				A_1.AddValue(global::a.a("ᓀᓎᓎᓔᒭᓊᓢᓜᒫᓊᓌᓔᓐᓛᓘᓞᓗᓍᒼᓝᓢᓕᓎ"), this.b);
			}
			if (this.ShouldSerializeWeekFont())
			{
				A_1.AddValue(global::a.a("ᓀᓎᓎᓔᒯᓘᓗᓝ"), this.c);
			}
			if (this.ShouldSerializeWorkingHourBackgroundStyle())
			{
				A_1.AddValue(global::a.a("ᓀᓘᓛᓔᓒᓗᓐᒱᓘᓞᓛᒫᓊᓌᓔᓐᓛᓘᓞᓗᓍᒼᓝᓢᓕᓎ"), this.l);
			}
			if (base.VisualStyle != VisualStyle.Standard)
			{
				A_1.AddValue(global::a.a("ᒿᓒᓜᓞᓊᓕᒼᓝᓢᓕᓎ"), base.VisualStyle);
			}
			if (base.VisualStyleAreas.a())
			{
				A_1.AddValue(global::a.a("ᒿᓒᓜᓞᓊᓕᒼᓝᓢᓕᓎᒪᓛᓎᓊᓜ"), base.VisualStyleAreas);
			}
			if (this.j != 255)
			{
				A_1.AddValue(global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒪᓕᓙᓑᓊ"), this.j);
			}
			if (this.a != AlphaMode.Opaque)
			{
				A_1.AddValue(global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒪᓕᓙᓑᓊᒶᓘᓍᓎ"), this.a);
			}
			if (this.b != AlphaMode.Empty)
			{
				A_1.AddValue(global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒫᓊᓌᓔᒬᓘᓕᓘᓛᒪᓕᓙᓑᓊᒶᓘᓍᓎ"), this.b);
			}
			if (this.c != AlphaMode.Empty)
			{
				A_1.AddValue(global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒯᓘᓛᓎᒬᓘᓕᓘᓛᒪᓕᓙᓑᓊᒶᓘᓍᓎ"), this.c);
			}
			if (this.BackgroundImage != null)
			{
				A_1.AddValue(global::a.a("ᒫᓊᓌᓔᓐᓛᓘᓞᓗᓍᒲᓖᓊᓐᓎ"), this.BackgroundImage);
			}
			if (this.a != ImageDrawMode.Stretched)
			{
				A_1.AddValue(global::a.a("ᒫᓊᓌᓔᓐᓛᓘᓞᓗᓗᓍᒲᓖᓊᓐᓎᒭᓛᓊᓠᒶᓘᓍᓎ"), this.a);
			}
			if (base.BorderStyle != BorderStyle.SunkenLight3D)
			{
				A_1.AddValue(global::a.a("ᒫᓘᓛᓍᓎᓛᒼᓝᓢᓕᓎ"), base.BorderStyle);
			}
			if (this.a != ClockStyle.Enhanced)
			{
				A_1.AddValue(global::a.a("ᒬᓕᓘᓌᓔᒼᓝᓢᓕᓎ"), this.a);
			}
			if (this.a != 0f)
			{
				A_1.AddValue(global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒫᓕᓎᓗᓍ"), this.a);
			}
			if (this.a != Appearance.Light3D)
			{
				A_1.AddValue(global::a.a("ᒱᓎᓊᓍᓎᓛᒪᓙᓙᓎᓊᓛᓊᓗᓌᓎ"), this.a);
			}
			if (!this.Y)
			{
				A_1.AddValue(global::a.a("ᒼᓑᓘᓠᒽᓒᓖᓎᒪᓜᒬᓕᓘᓌᓔᓜ"), this.Y);
			}
			if (!this.r)
			{
				A_1.AddValue(global::a.a("ᒼᓑᓘᓠᒪᓕᓕᒭᓊᓢᒪᓛᓎᓊ"), this.r);
			}
			if (base.ThemedAreas != ThemedArea.All)
			{
				A_1.AddValue(global::a.a("ᒽᓑᓎᓖᓎᓍᒪᓛᓎᓊᓜ"), base.ThemedAreas);
			}
			if (this.View != ScheduleView.DayView)
			{
				A_1.AddValue(global::a.a("ᒿᓒᓎᓠ"), this.View);
			}
			if (this.ShouldSerializeWatermarkImage())
			{
				A_1.AddValue(global::a.a("ᓀᓊᓝᓎᓛᓖᓊᓛᓔᒲᓖᓊᓐᓎ"), this.a);
			}
			if (!this.Font.Equals(Control.DefaultFont))
			{
				A_1.AddValue(global::a.a("ᒯᓘᓗᓝ"), this.Font);
			}
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x000117AB File Offset: 0x0000F9AB
		private new void a(JanusLayoutReader A_1, string A_2, ScheduleFormatStyle A_3)
		{
			A_3.Reset();
			A_1.DeserializeObject(A_2, A_3);
		}

		// Token: 0x060001A2 RID: 418 RVA: 0x000117BC File Offset: 0x0000F9BC
		private new void a(JanusLayoutReader A_1)
		{
			this.a(A_1, global::a.a("ᒪᓕᓕᒭᓊᓢᒪᓛᓎᓊᒫᓊᓌᓔᓐᓛᓘᓞᓗᓍᒼᓝᓢᓕᓎ"), this.j);
			this.a(A_1, global::a.a("ᒪᓕᓝᓎᓛᓗᓊᓝᓒᓗᓐᒱᓘᓞᓛᒫᓊᓌᓔᓐᓛᓘᓞᓗᓍᒼᓝᓢᓕᓎ"), this.e);
			this.a(A_1, global::a.a("ᒪᓕᓝᓎᓛᓗᓊᓝᓒᓗᓐᒶᓘᓗᓝᓑᒭᓊᓢᓜᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.d);
			this.a(A_1, global::a.a("ᒪᓕᓝᓎᓛᓗᓊᓝᓒᓗᓐᓀᓘᓛᓔᓒᓗᓐᒱᓘᓞᓛᒫᓊᓌᓔᓐᓛᓘᓞᓗᓍᒼᓝᓢᓕᓎ"), this.m);
			A_1.DeserializeObject(global::a.a("ᒿᓒᓜᓞᓊᓕᒼᓝᓢᓕᓎᒪᓛᓎᓊᓜ"), base.VisualStyleAreas);
			this.d = (Color)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒪᓙᓙᓘᓒᓗᓝᓖᓎᓗᓝᒸᓞᓝᒵᓒᓗᓎᒬᓘᓕᓘᓛ"), typeof(Color), Color.Black);
			this.a(A_1, global::a.a("ᒪᓙᓙᓘᓒᓗᓝᓖᓎᓗᓝᓜᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.k);
			this.BackColor = (Color)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒫᓊᓌᓔᒬᓘᓕᓘᓛ"), typeof(Color), SystemColors.Window);
			this.a = (Color)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒫᓕᓎᓗᓍᒬᓘᓕᓘᓛ"), typeof(Color), Color.Empty);
			this.d = (Font)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒭᓊᓢᒯᓘᓗᓝ"), typeof(Font), null);
			base.FlatBorderColor = (Color)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒯᓕᓊᓝᒫᓘᓛᓍᓎᓛᒬᓘᓕᓘᓛ"), typeof(Color), Color.Empty);
			this.b = (Color)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒰᓛᓒᓍᒵᓒᓗᓎᒬᓘᓕᓘᓛ"), typeof(Color), Color.Empty);
			this.a(A_1, global::a.a("ᒱᓎᓊᓍᓎᓛᓜᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.i);
			this.a(A_1, global::a.a("ᒱᓘᓞᓛᒫᓊᓌᓔᓐᓛᓘᓞᓗᓍᒼᓝᓢᓕᓎ"), this.a);
			this.a(A_1, global::a.a("ᒶᓘᓗᓝᓑᒭᓊᓢᓜᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.c);
			this.b = (Font)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒶᓘᓗᓝᓑᒯᓘᓗᓝ"), typeof(Font), null);
			A_1.DeserializeObject(global::a.a("ᒼᓌᓛᓘᓕᓕᒫᓊᓛᒼᓝᓢᓕᓎ"), this.a);
			this.a(A_1, global::a.a("ᒼᓎᓕᓎᓌᓝᓎᓍᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.f);
			this.a(A_1, global::a.a("ᒼᓎᓕᓎᓌᓝᓎᓍᒲᓗᓊᓌᓝᓒᓟᓎᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.g);
			this.a(A_1, global::a.a("ᒽᓒᓖᓎᒷᓊᓟᓒᓐᓊᓝᓘᓛᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.h);
			this.a(A_1, global::a.a("ᓀᓎᓎᓔᒭᓊᓢᓜᒫᓊᓌᓔᓐᓛᓘᓞᓗᓍᒼᓝᓢᓕᓎ"), this.b);
			this.c = (Font)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᓀᓎᓎᓔᒯᓘᓗᓝ"), typeof(Font), null);
			this.a(A_1, global::a.a("ᓀᓘᓛᓔᓒᓗᓐᒱᓘᓞᓛᒫᓊᓌᓔᓐᓛᓘᓞᓗᓍᒼᓝᓢᓕᓎ"), this.l);
			this.j = (int)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒪᓕᓙᓑᓊ"), typeof(int), 255);
			this.a = (AlphaMode)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒪᓕᓙᓑᓊᒶᓘᓍᓎ"), typeof(AlphaMode), AlphaMode.Opaque);
			this.b = (AlphaMode)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒫᓊᓌᓔᒬᓘᓕᓘᓛᒪᓕᓙᓑᓊᒶᓘᓍᓎ"), typeof(AlphaMode), AlphaMode.Empty);
			this.c = (AlphaMode)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒯᓘᓛᓎᒬᓘᓕᓘᓛᒪᓕᓙᓑᓊᒶᓘᓍᓎ"), typeof(AlphaMode), AlphaMode.Empty);
			this.BackgroundImage = (Image)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒫᓊᓌᓔᓐᓛᓘᓞᓗᓍᒲᓖᓊᓐᓎ"), typeof(Image), null);
			this.a = (ImageDrawMode)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒫᓊᓌᓔᓐᓛᓘᓞᓗᓍᒲᓖᓊᓐᓎᒭᓛᓊᓠᒶᓘᓍᓎ"), typeof(ImageDrawMode), ImageDrawMode.Stretched);
			base.BorderStyle = (BorderStyle)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒫᓘᓛᓍᓎᓛᒼᓝᓢᓕᓎ"), typeof(BorderStyle), BorderStyle.SunkenLight3D);
			this.a = (ClockStyle)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒬᓕᓘᓌᓔᒼᓝᓢᓕᓎ"), typeof(ClockStyle), ClockStyle.Enhanced);
			this.a = (float)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒫᓕᓎᓗᓍ"), typeof(float), 0f);
			this.a = (Appearance)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒱᓎᓊᓍᓎᓛᒪᓙᓙᓎᓊᓛᓊᓗᓌᓎ"), typeof(Appearance), Appearance.Light3D);
			this.Y = (bool)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒼᓑᓘᓠᒽᓒᓖᓎᒪᓜᒬᓕᓘᓌᓔᓜ"), typeof(bool), true);
			this.r = (bool)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒼᓑᓘᓠᒪᓕᓕᒭᓊᓢᒪᓛᓎᓊ"), typeof(bool), true);
			base.ThemedAreas = (ThemedArea)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒽᓑᓎᓖᓎᓍᒪᓛᓎᓊᓜ"), typeof(ThemedArea), ThemedArea.All);
			this.View = (ScheduleView)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒿᓒᓎᓠ"), typeof(ScheduleView), ScheduleView.DayView);
			object propertyValue = JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒯᓘᓗᓝ"), typeof(Font), null);
			if (propertyValue != null)
			{
				this.Font = (Font)propertyValue;
			}
			base.VisualStyle = (VisualStyle)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒿᓒᓜᓞᓊᓕᒼᓝᓢᓕᓎ"), typeof(VisualStyle), VisualStyle.Standard);
			this.ResetWatermarkImage();
			A_1.DeserializeObject(global::a.a("ᓀᓊᓝᓎᓛᓖᓊᓛᓔᒲᓖᓊᓐᓎ"), this.a);
			this.OnAreaStyleChanged(EventArgs.Empty);
		}

		// Token: 0x060001A3 RID: 419 RVA: 0x00011D60 File Offset: 0x0000FF60
		internal new void a(JanusLayoutReader A_1, PersistenceMode A_2)
		{
			this.H = true;
			this.StartTimeMember = (string)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒼᓝᓊᓛᓝᒽᓒᓖᓎᒶᓎᓖᓋᓎᓛ"), typeof(string), global::a.a(""));
			this.EndTimeMember = (string)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒮᓗᓍᒽᓒᓖᓎᒶᓎᓖᓋᓎᓛ"), typeof(string), global::a.a(""));
			this.TextMember = (string)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒽᓎᓡᓝᒶᓎᓖᓋᓎᓛ"), typeof(string), global::a.a(""));
			this.OwnerMember = (string)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒸᓠᓗᓎᓛᒶᓎᓖᓋᓎᓛ"), typeof(string), global::a.a(""));
			string text = (string)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒭᓎᓜᓌᓛᓒᓙᓝᓒᓘᓗᒶᓎᓖᓋᓎᓛ"), typeof(string), global::a.a(""));
			if (text.Length > 0)
			{
				this.DescriptionMember = text;
			}
			string text2 = (string)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒻᓎᓌᓞᓛᓛᓎᓗᓌᓎᒲᓗᓏᓘᒶᓎᓖᓋᓎᓛ"), typeof(string), global::a.a(""));
			if (text2.Length > 0)
			{
				this.RecurrenceInfoMember = text2;
			}
			string text3 = (string)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒪᓙᓙᓘᓒᓗᓝᓖᓎᓗᓝᒼᓎᓝᓝᓒᓗᓐᓜᒶᓎᓖᓋᓎᓛ"), typeof(string), global::a.a(""));
			if (text3.Length > 0)
			{
				this.AppointmentSettingsMember = text3;
			}
			this.MultiOwner = (bool)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒶᓞᓕᓝᓒᒸᓠᓗᓎᓛ"), typeof(bool), false);
			bool flag = true;
			bool flag2 = true;
			bool flag3 = true;
			bool flag4 = true;
			bool flag5 = true;
			bool flag6 = true;
			bool flag7 = true;
			bool flag8 = true;
			bool flag9 = true;
			if (A_2 != (PersistenceMode)0)
			{
				flag = ((A_2 & PersistenceMode.Fields) != (PersistenceMode)0);
				flag2 = ((A_2 & PersistenceMode.InternalImageList) != (PersistenceMode)0);
				flag7 = ((A_2 & PersistenceMode.FormatConditions) != (PersistenceMode)0);
				flag3 = ((A_2 & PersistenceMode.AppearanceProperties) != (PersistenceMode)0);
				flag4 = ((A_2 & PersistenceMode.OtherProperties) != (PersistenceMode)0);
				flag5 = ((A_2 & PersistenceMode.StoredFilters) != (PersistenceMode)0);
				flag6 = ((A_2 & PersistenceMode.Dates) != (PersistenceMode)0);
				flag9 = ((A_2 & PersistenceMode.FilterCondition) != (PersistenceMode)0);
			}
			if (flag)
			{
				PropertyValue propertyValue = A_1[global::a.a("ᒯᓒᓎᓕᓍᓜ")];
				this.a = new ScheduleFieldCollection(this);
				if (propertyValue != null)
				{
					propertyValue.DeserializeObject(this.a);
				}
			}
			if (flag8)
			{
				PropertyValue propertyValue2 = A_1[global::a.a("ᒸᓠᓗᓎᓛᓜ")];
				this.a = new ScheduleAppointmentOwnerCollection(this);
				if (propertyValue2 != null)
				{
					propertyValue2.DeserializeObject(this.a);
				}
				this.h(true);
			}
			if (flag5)
			{
				PropertyValue propertyValue3 = A_1[global::a.a("ᒼᓝᓘᓛᓎᓍᒯᓒᓕᓝᓎᓛᓜ")];
				this.a = new ScheduleStoredFilterCollection(this);
				if (propertyValue3 != null)
				{
					A_1.DeserializeObject(global::a.a("ᒼᓝᓘᓛᓎᓍᒯᓒᓕᓝᓎᓛᓜ"), this.a);
				}
			}
			if (flag9)
			{
				PropertyValue propertyValue4 = A_1[global::a.a("ᒯᓒᓕᓝᓎᓛᒬᓘᓗᓍᓒᓝᓒᓘᓗ")];
				if (propertyValue4 != null)
				{
					this.a = new ScheduleFilterCondition();
					this.a.FilterCondition.a = this;
					propertyValue4.DeserializeObject((ScheduleFilterCondition)this.a);
				}
				else
				{
					foreach (object obj in this.a)
					{
						ScheduleStoredFilter scheduleStoredFilter = (ScheduleStoredFilter)obj;
						if (scheduleStoredFilter.a())
						{
							this.a = scheduleStoredFilter;
							break;
						}
					}
				}
			}
			if (flag7)
			{
				PropertyValue propertyValue5 = A_1[global::a.a("ᒯᓘᓛᓖᓊᓝᒬᓘᓗᓍᓒᓝᓒᓘᓗᓜ")];
				this.a = new ScheduleFormatConditionCollection(this);
				if (propertyValue5 != null)
				{
					propertyValue5.DeserializeObject(this.a);
				}
			}
			if (flag2)
			{
				this.b(A_1);
			}
			if (flag3)
			{
				this.a(A_1);
			}
			if (flag4)
			{
				this.c(A_1);
			}
			if (flag6)
			{
				PropertyValue propertyValue6 = A_1[global::a.a("ᒭᓊᓝᓎᓜ")];
				if (propertyValue6 != null)
				{
					this.a = new DateCollection(this);
					A_1.DeserializeObject(global::a.a("ᒭᓊᓝᓎᓜ"), this.a);
				}
			}
			PropertyValue propertyValue7 = A_1[global::a.a("ᒭᓊᓢᒿᓒᓎᓠᒱᓘᓞᓛᒻᓊᓗᓐᓎᓜ")];
			this.a = new ScheduleHourRangeCollection(this);
			if (propertyValue7 != null)
			{
				propertyValue7.DeserializeObject(this.a);
			}
			this.a = new WorkingHoursSchema(this, this.a);
			PropertyValue propertyValue8 = A_1[global::a.a("ᓀᓘᓛᓔᓒᓗᓐᒱᓘᓞᓛᒼᓌᓑᓎᓖᓊ")];
			if (propertyValue8 != null)
			{
				propertyValue8.DeserializeObject(this.a);
			}
			this.H = false;
		}

		// Token: 0x060001A4 RID: 420 RVA: 0x000121DC File Offset: 0x000103DC
		private void c(JanusLayoutWriter A_1)
		{
			if (this.a.Count > 0)
			{
				A_1.AddValue(global::a.a("ᒯᓒᓎᓕᓍᓜ"), this.a);
			}
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x00012202 File Offset: 0x00010402
		private void d(JanusLayoutWriter A_1)
		{
			if (this.a.Count > 0)
			{
				A_1.AddValue(global::a.a("ᒸᓠᓗᓎᓛᓜ"), this.a);
			}
		}

		// Token: 0x060001A6 RID: 422 RVA: 0x00012228 File Offset: 0x00010428
		private void e(JanusLayoutWriter A_1)
		{
			if (this.a.Count > 0)
			{
				A_1.AddValue(global::a.a("ᒭᓊᓝᓎᓜ"), this.a);
			}
		}

		// Token: 0x060001A7 RID: 423 RVA: 0x0001224E File Offset: 0x0001044E
		private void f(JanusLayoutWriter A_1)
		{
			if (this.a.Count > 0)
			{
				A_1.AddValue(global::a.a("ᒼᓝᓘᓛᓎᓍᒯᓒᓕᓝᓎᓛᓜ"), this.a);
			}
		}

		// Token: 0x060001A8 RID: 424 RVA: 0x00012274 File Offset: 0x00010474
		private void g(JanusLayoutWriter A_1)
		{
			if (this.a != null && this.a is ScheduleFilterCondition)
			{
				A_1.AddValue(global::a.a("ᒯᓒᓕᓝᓎᓛᒬᓘᓗᓍᓒᓝᓒᓘᓗ"), this.a);
			}
		}

		// Token: 0x060001A9 RID: 425 RVA: 0x000122A1 File Offset: 0x000104A1
		private void h(JanusLayoutWriter A_1)
		{
			if (this.a.Count > 0)
			{
				A_1.AddValue(global::a.a("ᒯᓘᓛᓖᓊᓝᒬᓘᓗᓍᓒᓝᓒᓘᓗᓜ"), this.a);
			}
		}

		// Token: 0x060001AA RID: 426 RVA: 0x000122C8 File Offset: 0x000104C8
		internal new void a(JanusLayoutWriter A_1, PersistenceMode A_2)
		{
			if ((A_2 & PersistenceMode.Fields) != (PersistenceMode)0)
			{
				this.c(A_1);
			}
			if ((A_2 & PersistenceMode.Owners) != (PersistenceMode)0)
			{
				this.d(A_1);
			}
			if ((A_2 & PersistenceMode.FormatConditions) != (PersistenceMode)0)
			{
				this.h(A_1);
			}
			if ((A_2 & PersistenceMode.StoredFilters) != (PersistenceMode)0)
			{
				this.f(A_1);
			}
			if ((A_2 & PersistenceMode.FilterCondition) != (PersistenceMode)0)
			{
				this.g(A_1);
			}
			if ((A_2 & PersistenceMode.InternalImageList) != (PersistenceMode)0)
			{
				this.i(A_1);
			}
			if ((A_2 & PersistenceMode.Dates) != (PersistenceMode)0 && this.View == ScheduleView.DayView && this.a.Count > 1)
			{
				this.e(A_1);
			}
			if ((A_2 & PersistenceMode.AppearanceProperties) != (PersistenceMode)0)
			{
				this.b(A_1);
			}
			if ((A_2 & PersistenceMode.OtherProperties) != (PersistenceMode)0)
			{
				this.j(A_1);
			}
			if (this.StartTimeMember != global::a.a(""))
			{
				A_1.AddValue(global::a.a("ᒼᓝᓊᓛᓝᒽᓒᓖᓎᒶᓎᓖᓋᓎᓛ"), this.StartTimeMember);
			}
			if (this.EndTimeMember != global::a.a(""))
			{
				A_1.AddValue(global::a.a("ᒮᓗᓍᒽᓒᓖᓎᒶᓎᓖᓋᓎᓛ"), this.EndTimeMember);
			}
			if (this.TextMember != global::a.a(""))
			{
				A_1.AddValue(global::a.a("ᒽᓎᓡᓝᒶᓎᓖᓋᓎᓛ"), this.TextMember);
			}
			if (this.OwnerMember != global::a.a(""))
			{
				A_1.AddValue(global::a.a("ᒸᓠᓗᓎᓛᒶᓎᓖᓋᓎᓛ"), this.OwnerMember);
			}
			if (this.AppointmentSettingsMember != global::a.a(""))
			{
				A_1.AddValue(global::a.a("ᒪᓙᓙᓘᓒᓗᓝᓖᓎᓗᓝᒼᓎᓝᓝᓒᓗᓐᓜᒶᓎᓖᓋᓎᓛ"), this.AppointmentSettingsMember);
			}
			if (this.DescriptionMember != global::a.a(""))
			{
				A_1.AddValue(global::a.a("ᒭᓎᓜᓌᓛᓒᓙᓝᓒᓘᓗᒶᓎᓖᓋᓎᓛ"), this.DescriptionMember);
			}
			if (this.RecurrenceInfoMember != global::a.a(""))
			{
				A_1.AddValue(global::a.a("ᒻᓎᓌᓞᓛᓛᓎᓗᓌᓎᒲᓗᓏᓘᒶᓎᓖᓋᓎᓛ"), this.RecurrenceInfoMember);
			}
			if (this.aa)
			{
				A_1.AddValue(global::a.a("ᒶᓞᓕᓝᓒᒸᓠᓗᓎᓛ"), this.aa);
			}
			if (this.a.a())
			{
				A_1.AddValue(global::a.a("ᓀᓘᓛᓔᓒᓗᓐᒱᓘᓞᓛᒼᓌᓑᓎᓖᓊ"), this.a);
			}
		}

		// Token: 0x060001AB RID: 427 RVA: 0x000124E4 File Offset: 0x000106E4
		private new void b(JanusLayoutReader A_1)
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

		// Token: 0x060001AC RID: 428 RVA: 0x000125F0 File Offset: 0x000107F0
		private void i(JanusLayoutWriter A_1)
		{
			if (this.a != null && this.a.Images.Count > 0)
			{
				A_1.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒵᓒᓜᓝᒗᒬᓘᓕᓘᓛᒭᓎᓙᓝᓑ"), this.a.ColorDepth);
				A_1.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒵᓒᓜᓝᒗᒲᓖᓊᓐᓎᒼᓒᓣᓎ"), this.a.ImageSize);
				A_1.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒵᓒᓜᓝᒗᒲᓖᓊᓐᓎᒼᓝᓛᓎᓊᓖ"), this.a.ImageStream);
				A_1.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒵᓒᓜᓝᒗᒽᓛᓊᓗᓜᓙᓊᓛᓎᓗᓝᒬᓘᓕᓘᓛ"), this.a.TransparentColor);
			}
		}

		// Token: 0x060001AD RID: 429 RVA: 0x00012698 File Offset: 0x00010898
		private void c(JanusLayoutReader A_1)
		{
			this.a = (StringAlignment)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒪᓕᓕᒭᓊᓢᒮᓟᓎᓗᓝᓜᒪᓕᓒᓐᓗᓖᓎᓗᓝ"), typeof(StringAlignment), StringAlignment.Center);
			this.o = (bool)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒪᓌᓌᓎᓙᓝᓜᒽᓊᓋ"), typeof(bool), true);
			this.a = (AddNewMode)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒪᓍᓍᒷᓎᓠᒶᓘᓍᓎ"), typeof(AddNewMode), AddNewMode.Automatic);
			this.E = (bool)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒪᓕᓕᓘᓠᒭᓊᓢᒻᓎᓜᓒᓣᓎ"), typeof(bool), true);
			this.v = (bool)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒪᓕᓕᓘᓠᒭᓎᓕᓎᓝᓎ"), typeof(bool), true);
			this.a = (AllowAppointmentDrag)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒪᓕᓕᓘᓠᒪᓙᓙᓘᓒᓗᓝᓖᓎᓗᓝᒭᓛᓊᓐ"), typeof(AllowAppointmentDrag), AllowAppointmentDrag.All);
			this.C = (bool)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒪᓕᓕᓘᓠᒮᓍᓒᓝ"), typeof(bool), true);
			this.M = (bool)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒬᓘᓖᓙᓛᓎᓜᓜᓀᓎᓎᓔᒮᓗᓍᓜ"), typeof(bool), false);
			this.Q = (bool)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒬᓘᓗᓝᓒᓗᓞᓘᓞᓜᒼᓌᓛᓘᓕᓕ"), typeof(bool), true);
			this.B = (int)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒭᓊᓢᒬᓘᓕᓞᓖᓗᓜ"), typeof(int), -1);
			this.q = (bool)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒭᓊᓢᒷᓊᓟᓒᓐᓊᓝᓒᓘᓗᒫᓞᓝᓝᓘᓗᓜ"), typeof(bool), false);
			this.c = (ScheduleDayOfWeek)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒯᓒᓛᓜᓝᒭᓊᓢᒸᓏᓀᓎᓎᓔ"), typeof(ScheduleDayOfWeek), ScheduleDayOfWeek.Sunday);
			this.a = (HiddenAppointmentMode)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒱᓒᓍᓍᓎᓗᒪᓙᓙᓘᓒᓗᓝᓖᓎᓗᓝᒶᓘᓍᓎ"), typeof(HiddenAppointmentMode), HiddenAppointmentMode.Automatic);
			this.a = (HideSelection)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒱᓒᓍᓎᒼᓎᓕᓎᓌᓝᓒᓘᓗ"), typeof(HideSelection), HideSelection.HideSelection);
			this.a = (HourEvenOdd)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒱᓘᓞᓛᒮᓟᓎᓗᒸᓍᓍ"), typeof(HourEvenOdd), HourEvenOdd.None);
			this.a = (ImageSource)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒲᓖᓊᓐᓎᒼᓘᓞᓛᓌᓎ"), typeof(ImageSource), ImageSource.ExternalImageList);
			this.Interval = (Interval)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒲᓗᓝᓎᓛᓟᓊᓕ"), typeof(Interval), Interval.ThirtyMinutes);
			this.i = (DateTime)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒶᓊᓡᒭᓊᓝᓎ"), typeof(DateTime), DateTime.MaxValue.Date.AddYears(-1));
			this.j = (DateTime)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒶᓒᓗᒭᓊᓝᓎ"), typeof(DateTime), DateTime.MinValue.AddMonths(1));
			this.y = (bool)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒶᓞᓕᓝᓒᒼᓎᓕᓎᓌᓝ"), typeof(bool), true);
			this.a = (TimeFormat)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒽᓒᓖᓎᒯᓘᓛᓖᓊᓝ"), typeof(TimeFormat), TimeFormat.TwelveHours);
			base.VerticalScrollBar = (VerticalScrollBar)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒿᓎᓛᓝᓒᓌᓊᓕᒼᓌᓛᓘᓕᓕᒫᓊᓛ"), typeof(VerticalScrollBar), VerticalScrollBar.Automatic);
			this.Weeks = (int)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᓀᓎᓎᓔᓜ"), typeof(int), 5);
			this.d = (TimeSpan)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᓀᓘᓛᓔᒮᓗᓍᒽᓒᓖᓎ"), typeof(TimeSpan), new TimeSpan(17, 0, 0));
			this.c = (TimeSpan)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᓀᓘᓛᓔᒼᓝᓊᓛᓝᒽᓒᓖᓎ"), typeof(TimeSpan), new TimeSpan(8, 0, 0));
			this.HighlightCurrentTime = (TriState)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒱᓒᓐᓑᒵᓒᓐᓑᓝᒬᓞᓛᓛᓎᓗᓝᒽᓒᓖᓎ"), typeof(TriState), TriState.Empty);
			this.j = (bool)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒼᓑᓘᓠᒶᓒᓗᓞᓝᓎᓜᒲᓗᒽᓒᓖᓎᒷᓊᓟᓒᓐᓊᓝᓘᓛ"), typeof(bool), false);
			this.a = (TriState)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒼᓑᓘᓠᒪᓕᓕᒭᓊᓢᒪᓛᓎᓊᒼᓌᓛᓘᓕᓕᒫᓊᓛ"), typeof(TriState), TriState.Empty);
			this.k = (bool)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒼᓑᓘᓠᒯᓒᓗᓍᒪᓙᓙᓘᓒᓗᓝᓖᓎᓗᓝᒫᓞᓝᓝᓘᓗᓜ"), typeof(bool), true);
			object propertyValue = JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒾᓜᓎᒬᓘᓖᓙᓊᓝᓒᓋᓕᓎᒽᓎᓡᓝᒻᓎᓗᓍᓎᓛᓒᓗᓐ"), typeof(bool), null);
			if (propertyValue != null)
			{
				this.a = new bool?((bool)propertyValue);
			}
			this.z = (int)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒶᓊᓡᒪᓕᓕᒭᓊᓢᒻᓘᓠᓜ"), typeof(int), -1);
			ScheduleDayOfWeek scheduleDayOfWeek = ScheduleDayOfWeek.Monday | ScheduleDayOfWeek.Tuesday | ScheduleDayOfWeek.Wednesday | ScheduleDayOfWeek.Thursday | ScheduleDayOfWeek.Friday;
			this.a = (ScheduleDayOfWeek)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᓀᓘᓛᓔᓀᓎᓎᓔ"), typeof(ScheduleDayOfWeek), scheduleDayOfWeek);
			this.MultiOwner = (bool)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒶᓞᓕᓝᓒᒸᓠᓗᓎᓛ"), typeof(bool), false);
			this.a = (TimeHintOnAppointments)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒼᓑᓘᓠᒽᓒᓖᓎᒱᓒᓗᓝᒸᓗᒪᓙᓙᓘᓒᓗᓝᓖᓎᓗᓝᓜ"), typeof(TimeHintOnAppointments), TimeHintOnAppointments.Automatic);
			this.FirstVisibleTime = (TimeSpan)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒯᓒᓛᓜᓝᒿᓒᓜᓒᓋᓕᓎᒽᓒᓖᓎ"), typeof(TimeSpan), new TimeSpan(8, 0, 0));
			this.l = (int)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒭᓊᓢᒮᓗᓍᒱᓘᓞᓛ"), typeof(int), 24);
			this.k = (int)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒭᓊᓢᒼᓝᓊᓛᓝᒱᓘᓞᓛ"), typeof(int), 0);
			this.Date = (DateTime)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒭᓊᓝᓎ"), typeof(DateTime), DateTime.Today);
			this.d = (string)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒷᓎᓠᒪᓙᓙᓘᓒᓗᓝᓖᓎᓗᓝᒽᓎᓡᓝ"), typeof(string), global::a.a("ᒬᓕᓒᓌᓔᒉᓝᓘᒉᓊᓍᓍᒉᓊᓙᓙᓘᓒᓗᓝᓖᓎᓗᓝ"));
			this.b = (string)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒷᓎᓡᓝᒪᓙᓙᓘᓒᓗᓝᓖᓎᓗᓝᒽᓎᓡᓝ"), typeof(string), global::a.a("ᒷᓎᓡᓝᒉᒪᓙᓙᓘᓒᓗᓝᓖᓎᓗᓝ"));
			this.c = (string)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒹᓛᓎᓟᓒᓘᓞᓜᒪᓙᓙᓘᓒᓗᓝᓖᓎᓗᓝᒽᓎᓡᓝ"), typeof(string), global::a.a("ᒹᓛᓎᓟᓒᓘᓞᓜᒉᒪᓙᓙᓘᓒᓗᓝᓖᓎᓗᓝ"));
			this.f = (string)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒽᓘ"), typeof(string), global::a.a("ᒽᓘ"));
			this.e = (string)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒯᓛᓘᓖ"), typeof(string), global::a.a("ᒯᓛᓘᓖ"));
			this.a = (OwnerDrawnArea)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒸᓠᓗᓎᓛᒭᓛᓊᓠᓗᒪᓛᓎᓊ"), typeof(OwnerDrawnArea), OwnerDrawnArea.None);
			this.RowHeight = (int)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒻᓘᓠᒱᓎᓒᓐᓑᓝ"), typeof(int), -1);
		}

		// Token: 0x060001AE RID: 430 RVA: 0x00012E90 File Offset: 0x00011090
		private void j(JanusLayoutWriter A_1)
		{
			if (!this.o)
			{
				A_1.AddValue(global::a.a("ᒪᓌᓌᓎᓙᓝᓜᒽᓊᓋ"), this.o);
			}
			if (this.a != AddNewMode.Automatic)
			{
				A_1.AddValue(global::a.a("ᒪᓍᓍᒷᓎᓠᒶᓘᓍᓎ"), this.AddNewMode);
			}
			if (this.a != StringAlignment.Center)
			{
				A_1.AddValue(global::a.a("ᒪᓕᓕᒭᓊᓢᒮᓟᓎᓗᓝᓜᒪᓕᓒᓐᓗᓖᓎᓗᓝ"), StringAlignment.Center);
			}
			if (!this.E)
			{
				A_1.AddValue(global::a.a("ᒪᓕᓕᓘᓠᒭᓊᓢᒻᓎᓜᓒᓣᓎ"), this.E);
			}
			if (!this.v)
			{
				A_1.AddValue(global::a.a("ᒪᓕᓕᓘᓠᒭᓎᓕᓎᓝᓎ"), this.v);
			}
			if (this.a != AllowAppointmentDrag.All)
			{
				A_1.AddValue(global::a.a("ᒪᓕᓕᓘᓠᒪᓙᓙᓘᓒᓗᓝᓖᓎᓗᓝᒭᓛᓊᓐ"), this.a);
			}
			if (!this.C)
			{
				A_1.AddValue(global::a.a("ᒪᓕᓕᓘᓠᒮᓍᓒᓝ"), this.C);
			}
			if (this.a != global::a.a(""))
			{
				A_1.AddValue(global::a.a("ᒪᓙᓙᓘᓒᓗᓝᓖᓎᓗᓝᓜᒹᓛᓎᓏᓒᓡ"), this.a);
			}
			if (this.M)
			{
				A_1.AddValue(global::a.a("ᒬᓘᓖᓙᓛᓎᓜᓜᓀᓎᓎᓔᒮᓗᓍᓜ"), this.M);
			}
			if (!this.Q)
			{
				A_1.AddValue(global::a.a("ᒬᓘᓗᓝᓒᓗᓞᓘᓞᓜᒼᓌᓛᓘᓕᓕ"), this.Q);
			}
			A_1.AddValue(global::a.a("ᒭᓊᓝᓎ"), this.e);
			if (this.B != -1)
			{
				A_1.AddValue(global::a.a("ᒭᓊᓢᒬᓘᓕᓞᓖᓗᓜ"), this.B);
			}
			if (this.q)
			{
				A_1.AddValue(global::a.a("ᒭᓊᓢᒷᓊᓟᓒᓐᓊᓝᓒᓘᓗᒫᓞᓝᓝᓘᓗᓜ"), this.q);
			}
			if (this.c != ScheduleDayOfWeek.Sunday)
			{
				A_1.AddValue(global::a.a("ᒯᓒᓛᓜᓝᒭᓊᓢᒸᓏᓀᓎᓎᓔ"), this.c);
			}
			if (this.a != HiddenAppointmentMode.Automatic)
			{
				A_1.AddValue(global::a.a("ᒱᓒᓍᓍᓎᓗᒪᓙᓙᓘᓒᓗᓝᓖᓎᓗᓝᒶᓘᓍᓎ"), this.a);
			}
			if (this.a != HideSelection.HideSelection)
			{
				A_1.AddValue(global::a.a("ᒱᓒᓍᓎᒼᓎᓕᓎᓌᓝᓒᓘᓗ"), this.a);
			}
			if (this.a != HourEvenOdd.None)
			{
				A_1.AddValue(global::a.a("ᒱᓘᓞᓛᒮᓟᓎᓗᒸᓍᓍ"), this.a);
			}
			if (this.a != ImageSource.ExternalImageList)
			{
				A_1.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒼᓘᓞᓛᓌᓎ"), this.a);
			}
			if (this.a != Interval.ThirtyMinutes)
			{
				A_1.AddValue(global::a.a("ᒲᓗᓝᓎᓛᓟᓊᓕ"), this.a);
			}
			if (this.ShouldSerializeMaxDate())
			{
				A_1.AddValue(global::a.a("ᒶᓊᓡᒭᓊᓝᓎ"), this.i);
			}
			if (this.ShouldSerializeMinDate())
			{
				A_1.AddValue(global::a.a("ᒶᓒᓗᒭᓊᓝᓎ"), this.j);
			}
			if (!this.y)
			{
				A_1.AddValue(global::a.a("ᒶᓞᓕᓝᓒᒼᓎᓕᓎᓌᓝ"), this.y);
			}
			if (this.a != TimeFormat.TwelveHours)
			{
				A_1.AddValue(global::a.a("ᒽᓒᓖᓎᒯᓘᓛᓖᓊᓝ"), this.a);
			}
			if (base.VerticalScrollBar != VerticalScrollBar.Automatic)
			{
				A_1.AddValue(global::a.a("ᒿᓎᓛᓝᓒᓌᓊᓕᒼᓌᓛᓘᓕᓕᒫᓊᓛ"), base.VerticalScrollBar);
			}
			if (this.q != 5)
			{
				A_1.AddValue(global::a.a("ᓀᓎᓎᓔᓜ"), this.q);
			}
			if (this.ShouldSerializeWorkEndTime())
			{
				A_1.AddValue(global::a.a("ᓀᓘᓛᓔᒮᓗᓍᒽᓒᓖᓎ"), this.d);
			}
			if (this.ShouldSerializeWorkStartTime())
			{
				A_1.AddValue(global::a.a("ᓀᓘᓛᓔᒼᓝᓊᓛᓝᒽᓒᓖᓎ"), this.c);
			}
			if (this.j)
			{
				A_1.AddValue(global::a.a("ᒼᓑᓘᓠᒶᓒᓗᓞᓝᓎᓜᒲᓗᒽᓒᓖᓎᒷᓊᓟᓒᓐᓊᓝᓘᓛ"), this.j);
			}
			if (!this.k)
			{
				A_1.AddValue(global::a.a("ᒼᓑᓘᓠᒯᓒᓗᓍᒪᓙᓙᓘᓒᓗᓝᓖᓎᓗᓝᒫᓞᓝᓝᓘᓗᓜ"), this.k);
			}
			if (this.a != TriState.Empty)
			{
				A_1.AddValue(global::a.a("ᒼᓑᓘᓠᒪᓕᓕᒭᓊᓢᒪᓛᓎᓊᒼᓌᓛᓘᓕᓕᒫᓊᓛ"), this.a);
			}
			if (this.d != TriState.Empty)
			{
				A_1.AddValue(global::a.a("ᒱᓒᓐᓑᒵᓒᓐᓑᓝᒬᓞᓛᓛᓎᓗᓝᒽᓒᓖᓎ"), this.d);
			}
			ScheduleDayOfWeek scheduleDayOfWeek = ScheduleDayOfWeek.Monday | ScheduleDayOfWeek.Tuesday | ScheduleDayOfWeek.Wednesday | ScheduleDayOfWeek.Thursday | ScheduleDayOfWeek.Friday;
			if (this.a != scheduleDayOfWeek)
			{
				A_1.AddValue(global::a.a("ᓀᓘᓛᓔᓀᓎᓎᓔ"), this.a);
			}
			if (this.a != TimeHintOnAppointments.Automatic)
			{
				A_1.AddValue(global::a.a("ᒼᓑᓘᓠᒽᓒᓖᓎᒱᓒᓗᓝᒸᓗᒪᓙᓙᓘᓒᓗᓝᓖᓎᓗᓝᓜ"), this.a);
			}
			if (this.ShouldSerializeFirstVisibleTime())
			{
				A_1.AddValue(global::a.a("ᒯᓒᓛᓜᓝᒿᓒᓜᓒᓋᓕᓎᒽᓒᓖᓎ"), this.e);
			}
			if (this.k != 0)
			{
				A_1.AddValue(global::a.a("ᒭᓊᓢᒼᓝᓊᓛᓝᒱᓘᓞᓛ"), this.k);
			}
			if (this.l != 24)
			{
				A_1.AddValue(global::a.a("ᒭᓊᓢᒮᓗᓍᒱᓘᓞᓛ"), this.l);
			}
			if (this.z != -1)
			{
				A_1.AddValue(global::a.a("ᒶᓊᓡᒪᓕᓕᒭᓊᓢᒻᓘᓠᓜ"), this.z);
			}
			if (this.a != OwnerDrawnArea.None)
			{
				A_1.AddValue(global::a.a("ᒸᓠᓗᓎᓛᒭᓛᓊᓠᓗᒪᓛᓎᓊ"), this.a);
			}
			if (this.a != null)
			{
				A_1.AddValue(global::a.a("ᒾᓜᓎᒬᓘᓖᓙᓊᓝᓒᓋᓕᓎᒽᓎᓡᓝᒻᓎᓗᓍᓎᓛᓒᓗᓐ"), this.a);
			}
			if (this.m != -1)
			{
				A_1.AddValue(global::a.a("ᒻᓘᓠᒱᓎᓒᓐᓑᓝ"), this.m);
			}
			if (this.d != global::a.a("ᒬᓕᓒᓌᓔᒉᓝᓘᒉᓊᓍᓍᒉᓊᓙᓙᓘᓒᓗᓝᓖᓎᓗᓝ"))
			{
				A_1.AddValue(global::a.a("ᒷᓎᓠᒪᓙᓙᓘᓒᓗᓝᓖᓎᓗᓝᒽᓎᓡᓝ"), this.d);
			}
			if (this.b != global::a.a("ᒷᓎᓡᓝᒉᒪᓙᓙᓘᓒᓗᓝᓖᓎᓗᓝ"))
			{
				A_1.AddValue(global::a.a("ᒷᓎᓡᓝᒪᓙᓙᓘᓒᓗᓝᓖᓎᓗᓝᒽᓎᓡᓝ"), this.b);
			}
			if (this.c != global::a.a("ᒹᓛᓎᓟᓒᓘᓞᓜᒉᒪᓙᓙᓘᓒᓗᓝᓖᓎᓗᓝ"))
			{
				A_1.AddValue(global::a.a("ᒹᓛᓎᓟᓒᓘᓞᓜᒪᓙᓙᓘᓒᓗᓝᓖᓎᓗᓝᒽᓎᓡᓝ"), this.c);
			}
			if (this.f != global::a.a("ᒽᓘ"))
			{
				A_1.AddValue(global::a.a("ᒽᓘᒽᓎᓡᓝ"), this.f);
			}
			if (this.e != global::a.a("ᒯᓛᓘᓖ"))
			{
				A_1.AddValue(global::a.a("ᒯᓛᓘᓖᒽᓎᓡᓝ"), this.e);
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x060001AF RID: 431 RVA: 0x00013509 File Offset: 0x00011709
		// (set) Token: 0x060001B0 RID: 432 RVA: 0x00013514 File Offset: 0x00011714
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		[DefaultValue(null)]
		public ScheduleLayout CurrentLayout
		{
			get
			{
				return this.a;
			}
			set
			{
				if (value != null && value.b() != this)
				{
					throw new InvalidOperationException(global::a.a("ᒽᓑᓎᒉᓕᓊᓢᓘᓞᓝᒉᓖᓞᓜᓝᒉᓋᓎᓕᓘᓗᓐᒉᓝᓘᒉᓝᓑᓎᒉᒵᓊᓢᓘᓞᓝᓜᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒉᓘᓏᒉᓝᓑᓎᒉᓌᓘᓗᓝᓛᓘᓕ"));
				}
				if (value != null && !value.a())
				{
					throw new InvalidOperationException(global::a.a("ᒲᓗᓌᓛᓎᓖᓎᓗᓝᓊᓕᒉᓕᓊᓢᓘᓞᓝᓜᒉᓌᓊᓗᒉᓋᓎᒉᓕᓘᓊᓍᓎᓍᒉᓘᓗᓕᓢᒉᓠᓑᓎᓗᒉᓝᓑᓎᓢᒉᓊᓛᓎᒉᓌᓘᓗᓝᓊᓒᓗᓎᓍᒉᓒᓗᒉᓝᓑᓎᒉᓕᓊᓢᓘᓞᓝᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒉᓘᓏᒉᓊᒉᓜᓝᓊᓗᓍᓊᓕᓘᓗᓎᒉᓕᓊᓢᓘᓞᓝᒗ"));
				}
				if (this.a != value)
				{
					this.n = true;
					this.N = true;
					this.O = true;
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
					if (this.i)
					{
						return;
					}
					this.O();
				}
			}
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x000135D8 File Offset: 0x000117D8
		private void O()
		{
			this.b = this.a;
			ScheduleLayout scheduleLayout = null;
			if (this.a != null)
			{
				scheduleLayout = this.a.a();
			}
			if (scheduleLayout == null || scheduleLayout.LayoutString == global::a.a(""))
			{
				this.a(new JanusLayoutReader(), (PersistenceMode)0);
				this.a(null, new BindingMemberInfo(global::a.a("")), true);
			}
			else
			{
				JanusLayoutReader janusLayoutReader = JanusLayoutReader.FromLayout(scheduleLayout);
				PropertyValue propertyValue = janusLayoutReader[global::a.a("ᒼᓌᓑᓎᓍᓞᓕᓎᒵᓊᓢᓘᓞᓝᒭᓊᓝᓊ")];
				if (propertyValue != null)
				{
					propertyValue.DeserializeObject(this);
				}
				this.a(this.a.DataSource, new BindingMemberInfo(this.a.DataMember), true);
				if (!this.i)
				{
					this.OnLayoutLoad(EventArgs.Empty);
				}
			}
			this.OnCurrentLayoutChanged(EventArgs.Empty);
		}

		// Token: 0x060001B2 RID: 434 RVA: 0x000136A8 File Offset: 0x000118A8
		public void LoadLayout(ScheduleLayout layout)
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
			PropertyValue propertyValue = janusLayoutReader[global::a.a("ᒼᓌᓑᓎᓍᓞᓕᓎᒵᓊᓢᓘᓞᓝᒭᓊᓝᓊ")];
			if (propertyValue != null)
			{
				this.a(propertyValue.GetLayoutReader(), layout.a());
				this.a(this.b, this.a, true);
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x060001B3 RID: 435 RVA: 0x00013735 File Offset: 0x00011935
		// (set) Token: 0x060001B4 RID: 436 RVA: 0x00013760 File Offset: 0x00011960
		[Localizable(true)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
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
				return this.b(PersistenceMode.Fields | PersistenceMode.FormatConditions | PersistenceMode.StoredFilters | PersistenceMode.FilterCondition | PersistenceMode.InternalImageList | PersistenceMode.Dates);
			}
			set
			{
				if (value != null && value != global::a.a(""))
				{
					try
					{
						JanusLayoutReader janusLayoutReader = JanusLayoutReader.FromString(value);
						PropertyValue propertyValue = janusLayoutReader[global::a.a("ᒼᓌᓑᓎᓍᓞᓕᓎᒵᓊᓢᓘᓞᓝᒭᓊᓝᓊ")];
						this.a(propertyValue.GetLayoutReader(), PersistenceMode.Fields | PersistenceMode.FormatConditions | PersistenceMode.StoredFilters | PersistenceMode.FilterCondition | PersistenceMode.InternalImageList | PersistenceMode.Dates);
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

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x060001B5 RID: 437 RVA: 0x000137E8 File Offset: 0x000119E8
		// (set) Token: 0x060001B6 RID: 438 RVA: 0x00013870 File Offset: 0x00011A70
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		[Browsable(false)]
		public ScheduleLayout DesignTimeLayout
		{
			get
			{
				ScheduleLayout result;
				try
				{
					if (this.ShouldSerializeDesignTimeLayout())
					{
						ScheduleLayout scheduleLayout = new ScheduleLayout();
						scheduleLayout.b = this;
						scheduleLayout.a(PersistenceMode.Fields | PersistenceMode.FormatConditions | PersistenceMode.StoredFilters | PersistenceMode.FilterCondition | PersistenceMode.InternalImageList | PersistenceMode.Dates);
						JanusLayoutWriter janusLayoutWriter = new JanusLayoutWriter();
						this.a(janusLayoutWriter, scheduleLayout.a());
						JanusLayoutWriter.StoreInLayout(global::a.a("ᒼᓌᓑᓎᓍᓞᓕᓎᒵᓊᓢᓘᓞᓝᒭᓊᓝᓊ"), janusLayoutWriter, scheduleLayout);
						scheduleLayout.DataMember = this.DataMember;
						scheduleLayout.DataSource = this.DataSource;
						result = scheduleLayout;
					}
					else
					{
						result = null;
					}
				}
				catch
				{
					result = null;
				}
				return result;
			}
			set
			{
				if (value != null)
				{
					value.a(PersistenceMode.Fields | PersistenceMode.FormatConditions | PersistenceMode.StoredFilters | PersistenceMode.FilterCondition | PersistenceMode.InternalImageList | PersistenceMode.Dates);
					this.LoadLayout(value);
				}
			}
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x00013887 File Offset: 0x00011A87
		public ScheduleLayout FindLayout(string key)
		{
			return this.a(this.Layouts, key);
		}

		// Token: 0x060001B8 RID: 440 RVA: 0x00013898 File Offset: 0x00011A98
		private new ScheduleLayout a(ScheduleLayoutCollection A_1, string A_2)
		{
			foreach (object obj in A_1)
			{
				ScheduleLayout scheduleLayout = (ScheduleLayout)obj;
				if (string.Compare(scheduleLayout.Key, A_2, true, CultureInfo.InvariantCulture) == 0)
				{
					return scheduleLayout;
				}
				ScheduleLayout scheduleLayout2 = this.a(scheduleLayout.ChildLayouts, A_2);
				if (scheduleLayout2 != null)
				{
					return scheduleLayout2;
				}
			}
			return null;
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x060001B9 RID: 441 RVA: 0x00013918 File Offset: 0x00011B18
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public ScheduleLayoutCollection Layouts
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x060001BA RID: 442 RVA: 0x00013920 File Offset: 0x00011B20
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeDesignTimeLayout()
		{
			return (this.a.Count > 0 && (this.a == null || (this.a.a() & PersistenceMode.Fields) == (PersistenceMode)0)) || (this.a.Count > 0 && (this.a == null || (this.a.a() & PersistenceMode.FormatConditions) == (PersistenceMode)0)) || (this.a.Count > 0 && (this.a == null || (this.a.a() & PersistenceMode.StoredFilters) == (PersistenceMode)0)) || (this.a != null && (this.a == null || (this.a.a() & PersistenceMode.FilterCondition) == (PersistenceMode)0)) || (this.a != null && this.a.Images.Count > 0 && (this.a == null || (this.a.a() & PersistenceMode.InternalImageList) == (PersistenceMode)0)) || ((this.a.Exceptions.Count > 0 || this.a.WorkingHoursRange.Count > 0) && this.a == null);
		}

		// Token: 0x060001BB RID: 443 RVA: 0x00013A29 File Offset: 0x00011C29
		public ScheduleLayout GetLayout()
		{
			return this.a(PersistenceMode.All);
		}

		// Token: 0x060001BC RID: 444 RVA: 0x00013A38 File Offset: 0x00011C38
		internal new ScheduleLayout a(PersistenceMode A_1)
		{
			ScheduleLayout scheduleLayout = new ScheduleLayout();
			JanusLayoutWriter janusLayoutWriter = new JanusLayoutWriter();
			this.a(janusLayoutWriter, scheduleLayout.a());
			JanusLayoutWriter.StoreInLayout(global::a.a("ᒼᓌᓑᓎᓍᓞᓕᓎᒵᓊᓢᓘᓞᓝᒭᓊᓝᓊ"), janusLayoutWriter, scheduleLayout);
			scheduleLayout.DataMember = this.DataMember;
			scheduleLayout.DataSource = this.DataSource;
			return scheduleLayout;
		}

		// Token: 0x060001BD RID: 445 RVA: 0x00013A88 File Offset: 0x00011C88
		internal new string b(PersistenceMode A_1)
		{
			JanusLayoutWriter janusLayoutWriter = new JanusLayoutWriter();
			this.a(janusLayoutWriter, A_1);
			PropertyValue root = new PropertyValue(global::a.a("ᒼᓌᓑᓎᓍᓞᓕᓎᒵᓊᓢᓘᓞᓝᒭᓊᓝᓊ"), new RawXML(janusLayoutWriter.ToString()));
			JanusLayoutWriter janusLayoutWriter2 = new JanusLayoutWriter(root, false);
			return janusLayoutWriter2.ToString();
		}

		// Token: 0x060001BE RID: 446 RVA: 0x00013AD4 File Offset: 0x00011CD4
		public void LoadLayoutFile(Stream stream)
		{
			JanusLayoutReader janusLayoutReader = JanusLayoutReader.FromStream(stream);
			PropertyValue propertyValue = janusLayoutReader[global::a.a("ᒼᓌᓑᓎᓍᓞᓕᓎᒵᓊᓢᓘᓞᓝᒯᓒᓕᓎ")];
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
				ScheduleLayout scheduleLayout = this.a.b();
				if (scheduleLayout != null)
				{
					this.CurrentLayout = scheduleLayout;
					return;
				}
				this.CurrentLayout = null;
				this.OnLayoutLoad(EventArgs.Empty);
			}
		}

		// Token: 0x060001BF RID: 447 RVA: 0x00013B68 File Offset: 0x00011D68
		public void SaveLayoutFile(Stream stream)
		{
			if (this.a != null)
			{
				this.a.Update();
			}
			JanusLayoutWriter janusLayoutWriter = new JanusLayoutWriter(new PropertyValue(global::a.a("ᒼᓌᓑᓎᓍᓞᓕᓎᒵᓊᓢᓘᓞᓝᒯᓒᓕᓎ"), this)
			{
				LayoutType = global::a.a("ᒳᓊᓗᓞᓜᒗᓀᓒᓗᓍᓘᓠᓜᒗᒼᓌᓑᓎᓍᓞᓕᓎᒗᒼᓌᓑᓎᓍᓞᓕᓎ")
			}, true);
			janusLayoutWriter.FillStream(stream);
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x060001C0 RID: 448 RVA: 0x00013BB8 File Offset: 0x00011DB8
		// (set) Token: 0x060001C1 RID: 449 RVA: 0x00013BC0 File Offset: 0x00011DC0
		[DefaultValue(null)]
		[Browsable(false)]
		public ScheduleAppointment CurrentAppointment
		{
			get
			{
				return this.c;
			}
			set
			{
				this.c = value;
				this.a.Clear();
				this.D();
				if (this.a.Contains(value))
				{
					this.c.Selected = true;
					if (this.c.EndTime.TimeOfDay < this.FirstVisibleTime || this.c.StartTime.TimeOfDay > this.LastVisibleTime)
					{
						this.EnsureVisible(this.c);
					}
					this.f(null);
					if (this.C && this.c != null)
					{
						JNSAU jnsau = this.a(this.c);
						if (jnsau != null)
						{
							this.a(jnsau, this.c.Text);
						}
					}
				}
			}
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x00013C87 File Offset: 0x00011E87
		internal CurrencyManager P()
		{
			return this.b;
		}

		// Token: 0x060001C3 RID: 451 RVA: 0x00013C90 File Offset: 0x00011E90
		internal new void a(CurrencyManager A_1)
		{
			if (this.b != A_1)
			{
				this.Q();
				this.b = A_1;
				if (this.b != null)
				{
					this.a = this.P().List;
				}
				else
				{
					this.a = null;
				}
				this.ae();
				this.R();
			}
		}

		// Token: 0x060001C4 RID: 452 RVA: 0x00013CE4 File Offset: 0x00011EE4
		private void Q()
		{
			if (this.b != null)
			{
				if (this.N())
				{
					((IBindingList)this.P().List).ListChanged -= this.a;
				}
				this.P().ItemChanged -= this.a;
			}
		}

		// Token: 0x060001C5 RID: 453 RVA: 0x00013D3C File Offset: 0x00011F3C
		private void R()
		{
			if (this.b != null)
			{
				if (this.N())
				{
					((IBindingList)this.P().List).ListChanged += this.a;
				}
				this.P().ItemChanged += this.a;
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x060001C6 RID: 454 RVA: 0x00013D91 File Offset: 0x00011F91
		// (set) Token: 0x060001C7 RID: 455 RVA: 0x00013DA0 File Offset: 0x00011FA0
		[Category("Data")]
		[DefaultValue("")]
		[TypeConverter(typeof(DataSourceFieldsConverter))]
		[Description("Specifies the property of the data source to map to the Owner property of the ScheduleAppointment objects.")]
		[Editor(typeof(DataSourceFieldsEditor), typeof(UITypeEditor))]
		public string OwnerMember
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
					if (!this.T())
					{
						if (this.DataMember == global::a.a(""))
						{
							this.DataMember = bindingMemberInfo.BindingPath;
						}
						this.b = bindingMemberInfo;
						this.l = this.b.BindingField;
						this.ae();
						return;
					}
					this.b = bindingMemberInfo;
					this.l = this.b.BindingField;
				}
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x060001C8 RID: 456 RVA: 0x00013E41 File Offset: 0x00012041
		// (set) Token: 0x060001C9 RID: 457 RVA: 0x00013E50 File Offset: 0x00012050
		[Category("Data")]
		[Editor(typeof(DataSourceFieldsEditor), typeof(UITypeEditor))]
		[TypeConverter(typeof(DataSourceFieldsConverter))]
		[DefaultValue("")]
		[Description("Specifies the property of the data source to map to the RecurrencePattern property of the ScheduleAppointment objects.")]
		public string RecurrenceInfoMember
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
					if (!this.T())
					{
						if (this.DataMember == global::a.a(""))
						{
							this.DataMember = bindingMemberInfo.BindingPath;
						}
						this.c = bindingMemberInfo;
						this.m = this.c.BindingField;
						this.ae();
						return;
					}
					this.c = bindingMemberInfo;
					this.m = this.c.BindingField;
				}
			}
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x060001CA RID: 458 RVA: 0x00013EF1 File Offset: 0x000120F1
		// (set) Token: 0x060001CB RID: 459 RVA: 0x00013F00 File Offset: 0x00012100
		[Editor(typeof(DataSourceFieldsEditor), typeof(UITypeEditor))]
		[Category("Data")]
		[Description("Specifies specifying the property of the data source to map to some layout properties of the ScheduleAppointment objects.")]
		[TypeConverter(typeof(DataSourceFieldsConverter))]
		[DefaultValue("")]
		public string AppointmentSettingsMember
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
					if (!this.T())
					{
						if (this.DataMember == global::a.a(""))
						{
							this.DataMember = bindingMemberInfo.BindingPath;
						}
						this.d = bindingMemberInfo;
						this.n = this.d.BindingField;
						this.ae();
						return;
					}
					this.d = bindingMemberInfo;
					this.n = this.d.BindingField;
				}
			}
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x060001CC RID: 460 RVA: 0x00013FA1 File Offset: 0x000121A1
		// (set) Token: 0x060001CD RID: 461 RVA: 0x00013FB0 File Offset: 0x000121B0
		[Description("Specifies the property of the data source to map to the StartTime property of the ScheduleAppointment objects.")]
		[Editor(typeof(DataSourceFieldsEditor), typeof(UITypeEditor))]
		[DefaultValue("")]
		[TypeConverter(typeof(DataSourceFieldsConverter))]
		[Category("Data")]
		public string StartTimeMember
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
					if (!this.T())
					{
						if (this.DataMember == global::a.a(""))
						{
							this.DataMember = bindingMemberInfo.BindingPath;
						}
						this.e = bindingMemberInfo;
						this.h = this.e.BindingField;
						this.ae();
						return;
					}
					this.e = bindingMemberInfo;
					this.h = this.e.BindingField;
				}
			}
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x060001CE RID: 462 RVA: 0x00014051 File Offset: 0x00012251
		// (set) Token: 0x060001CF RID: 463 RVA: 0x00014060 File Offset: 0x00012260
		[Editor(typeof(DataSourceFieldsEditor), typeof(UITypeEditor))]
		[TypeConverter(typeof(DataSourceFieldsConverter))]
		[Description("Specifies the property of the data source to map to the EndTime property of the ScheduleAppointment objects.")]
		[Category("Data")]
		[DefaultValue("")]
		public string EndTimeMember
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
					if (!this.T())
					{
						if (this.DataMember == global::a.a(""))
						{
							this.DataMember = bindingMemberInfo.BindingPath;
						}
						this.f = bindingMemberInfo;
						this.i = this.f.BindingField;
						this.ae();
						return;
					}
					this.f = bindingMemberInfo;
					this.i = this.f.BindingField;
				}
			}
		}

		// Token: 0x060001D0 RID: 464 RVA: 0x00014104 File Offset: 0x00012304
		private new void a(object A_1, string A_2, object A_3)
		{
			if (this.b != null)
			{
				if (this.s)
				{
					throw new InvalidOperationException(global::a.a("ᓂᓘᓞᒉᓌᓊᓗᒉᓗᓘᓝᒉᓌᓑᓊᓗᓐᓎᒉᓊᓗᓢᒉᓟᓊᓕᓞᓎᓜᒉᓝᓑᓊᓝᒉᓊᓏᓏᓎᓌᓝᒉᓝᓑᓎᒉᓍᓊᓝᓊᓜᓘᓞᓛᓌᓎᒉᓠᓑᓒᓕᓎᒉᓝᓑᓎᒉᓌᓘᓗᓝᓛᓘᓕᒉᓒᓜᒉᓛᓎᓊᓍᓒᓗᓐᒉᓊᓗᒉᓊᓙᓙᓘᓒᓗᓝᓖᓎᓗᓝ"));
				}
				if (A_3 == null && A_1 is DataRowView)
				{
					A_3 = DBNull.Value;
				}
				PropertyDescriptorCollection itemProperties = this.b.GetItemProperties();
				PropertyDescriptor propertyDescriptor = itemProperties.Find(A_2, true);
				if (propertyDescriptor != null)
				{
					propertyDescriptor.SetValue(A_1, A_3);
				}
			}
		}

		// Token: 0x060001D1 RID: 465 RVA: 0x00014163 File Offset: 0x00012363
		internal new void a(ScheduleAppointment A_1, string A_2, object A_3)
		{
			if (A_1.a != null)
			{
				this.b(A_1.a, A_2, A_3);
				return;
			}
			if (A_1.f >= 0)
			{
				this.b(this.b.List[A_1.f], A_2, A_3);
			}
		}

		// Token: 0x060001D2 RID: 466 RVA: 0x000141A4 File Offset: 0x000123A4
		internal new void a(ScheduleAppointment A_1, int A_2, object A_3)
		{
			if (A_1.a != null)
			{
				this.b(A_1.a, this.a[A_2].DataMember, A_3);
				return;
			}
			if (A_1.f >= 0)
			{
				this.b(this.b.List[A_1.f], this.a[A_2].DataMember, A_3);
			}
		}

		// Token: 0x060001D3 RID: 467 RVA: 0x00014210 File Offset: 0x00012410
		internal new void a(ScheduleAppointment A_1, ScheduleField A_2, object A_3)
		{
			if (A_1.a != null)
			{
				this.b(A_1.a, A_2.DataMember, A_3);
				return;
			}
			if (A_1.f >= 0)
			{
				this.b(this.b.List[A_1.f], A_2.DataMember, A_3);
			}
		}

		// Token: 0x060001D4 RID: 468 RVA: 0x00014268 File Offset: 0x00012468
		private new void b(object A_1, string A_2, object A_3)
		{
			if (this.b != null)
			{
				if (this.s)
				{
					throw new InvalidOperationException(global::a.a("ᓂᓘᓞᒉᓌᓊᓗᒉᓗᓘᓝᒉᓌᓑᓊᓗᓐᓎᒉᓊᓗᓢᒉᓟᓊᓕᓞᓎᓜᒉᓝᓑᓊᓝᒉᓊᓏᓏᓎᓌᓝᒉᓝᓑᓎᒉᓍᓊᓝᓊᓜᓘᓞᓛᓌᓎᒉᓠᓑᓒᓕᓎᒉᓝᓑᓎᒉᓌᓘᓗᓝᓛᓘᓕᒉᓒᓜᒉᓛᓎᓊᓍᓒᓗᓐᒉᓊᓗᒉᓊᓙᓙᓘᓒᓗᓝᓖᓎᓗᓝ"));
				}
				if (A_3 == null && A_1 is DataRowView)
				{
					A_3 = DBNull.Value;
				}
				PropertyDescriptorCollection itemProperties = this.b.GetItemProperties();
				PropertyDescriptor propertyDescriptor = itemProperties.Find(A_2, true);
				if (propertyDescriptor != null)
				{
					propertyDescriptor.SetValue(A_1, A_3);
				}
			}
		}

		// Token: 0x060001D5 RID: 469 RVA: 0x000142C7 File Offset: 0x000124C7
		internal new void b(ScheduleAppointment A_1, string A_2, object A_3)
		{
			if (A_1.a != null)
			{
				this.b(A_1.a, A_2, A_3);
				return;
			}
			if (A_1.f >= 0)
			{
				this.b(this.b.List[A_1.f], A_2, A_3);
			}
		}

		// Token: 0x060001D6 RID: 470 RVA: 0x00014308 File Offset: 0x00012508
		internal new void b(ScheduleAppointment A_1, int A_2, object A_3)
		{
			if (A_1.a != null)
			{
				this.b(A_1.a, this.a[A_2].DataMember, A_3);
				return;
			}
			if (A_1.f >= 0)
			{
				this.b(this.b.List[A_1.f], this.a[A_2].DataMember, A_3);
			}
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x00014374 File Offset: 0x00012574
		internal new void b(ScheduleAppointment A_1, ScheduleField A_2, object A_3)
		{
			if (A_1.a != null)
			{
				this.b(A_1.a, A_2.DataMember, A_3);
				return;
			}
			if (A_1.f >= 0)
			{
				this.b(this.b.List[A_1.f], A_2.DataMember, A_3);
			}
		}

		// Token: 0x060001D8 RID: 472 RVA: 0x000143C9 File Offset: 0x000125C9
		internal new object a(ScheduleAppointment A_1, ScheduleField A_2)
		{
			return this.a(A_1, A_2.DataMember);
		}

		// Token: 0x060001D9 RID: 473 RVA: 0x000143D8 File Offset: 0x000125D8
		internal new object a(ScheduleAppointment A_1, int A_2)
		{
			object result;
			try
			{
				result = this.a(A_1, this.a[A_2].DataMember);
			}
			catch
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060001DA RID: 474 RVA: 0x00014418 File Offset: 0x00012618
		internal new object a(ScheduleAppointment A_1, string A_2)
		{
			object result;
			try
			{
				if (A_1.a == RecurrenceState.Occurrence && A_1.MasterAppointment != null)
				{
					result = this.a(A_1.MasterAppointment, A_2);
				}
				else
				{
					if (this.b != null)
					{
						PropertyDescriptorCollection itemProperties = this.b.GetItemProperties();
						if (A_2.Length > 0)
						{
							PropertyDescriptor propertyDescriptor = itemProperties.Find(A_2, true);
							if (propertyDescriptor == null)
							{
								return null;
							}
							object value;
							if (A_1.a != null)
							{
								value = propertyDescriptor.GetValue(A_1.a);
							}
							else
							{
								value = propertyDescriptor.GetValue(this.b.List[A_1.f]);
							}
							if (value == DBNull.Value)
							{
								return null;
							}
							return value;
						}
					}
					result = null;
				}
			}
			catch
			{
				result = null;
			}
			return result;
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x060001DB RID: 475 RVA: 0x000144D4 File Offset: 0x000126D4
		// (set) Token: 0x060001DC RID: 476 RVA: 0x000144E4 File Offset: 0x000126E4
		[Description("Specifies the property of the data source to map to the Text property of the ScheduleAppointment objects.")]
		[TypeConverter(typeof(DataSourceFieldsConverter))]
		[Editor(typeof(DataSourceFieldsEditor), typeof(UITypeEditor))]
		[DefaultValue("")]
		[Category("Data")]
		public string TextMember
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
					if (!this.T())
					{
						if (this.DataMember == global::a.a(""))
						{
							this.DataMember = bindingMemberInfo.BindingPath;
						}
						this.g = bindingMemberInfo;
						this.j = this.g.BindingField;
						this.ae();
						return;
					}
					this.g = bindingMemberInfo;
					this.j = this.g.BindingField;
				}
			}
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x060001DD RID: 477 RVA: 0x00014585 File Offset: 0x00012785
		// (set) Token: 0x060001DE RID: 478 RVA: 0x00014594 File Offset: 0x00012794
		[Editor(typeof(DataSourceFieldsEditor), typeof(UITypeEditor))]
		[Description("Specifies the property of the data source to map to the Description property of the ScheduleAppointment objects.")]
		[Category("Data")]
		[DefaultValue("")]
		[TypeConverter(typeof(DataSourceFieldsConverter))]
		public string DescriptionMember
		{
			get
			{
				return this.h.BindingMember;
			}
			set
			{
				if (value == null)
				{
					value = global::a.a("");
				}
				BindingMemberInfo bindingMemberInfo = new BindingMemberInfo(value);
				if (!bindingMemberInfo.Equals(this.h))
				{
					if (!this.T())
					{
						if (this.DataMember == global::a.a(""))
						{
							this.DataMember = bindingMemberInfo.BindingPath;
						}
						this.h = bindingMemberInfo;
						this.k = this.h.BindingField;
						this.ae();
						return;
					}
					this.h = bindingMemberInfo;
					this.k = this.h.BindingField;
				}
			}
		}

		// Token: 0x060001DF RID: 479 RVA: 0x00014638 File Offset: 0x00012838
		private void S()
		{
			if (this.b != null)
			{
				this.b = null;
				this.c = null;
				this.d = null;
				this.a = null;
				this.e = null;
				this.f = null;
				this.g = null;
				PropertyDescriptorCollection itemProperties = this.b.GetItemProperties();
				if (this.U().Length > 0)
				{
					this.b = itemProperties.Find(this.U(), true);
				}
				if (this.V().Length > 0)
				{
					this.c = itemProperties.Find(this.V(), true);
				}
				if (this.W().Length > 0)
				{
					this.d = itemProperties.Find(this.W(), true);
				}
				if (this.Z().Length > 0)
				{
					this.f = itemProperties.Find(this.Z(), true);
				}
				if (this.aa().Length > 0)
				{
					this.g = itemProperties.Find(this.aa(), true);
				}
				if (this.X().Length > 0)
				{
					this.e = itemProperties.Find(this.X(), true);
				}
				if (this.Y().Length > 0)
				{
					this.a = itemProperties.Find(this.Y(), true);
				}
			}
		}

		// Token: 0x060001E0 RID: 480 RVA: 0x00014774 File Offset: 0x00012974
		internal new void a(ScheduleField A_1, FieldEditType A_2)
		{
			if (this.T() && this.a != null)
			{
				switch (A_2)
				{
				case FieldEditType.Add:
					this.a.Columns.Add(A_1.DataMember, A_1.Type);
					return;
				case FieldEditType.Remove:
					this.a.Columns.Remove(A_1.DataMember);
					return;
				case FieldEditType.Change:
					break;
				case FieldEditType.Clear:
					this.ab();
					break;
				default:
					return;
				}
			}
		}

		// Token: 0x060001E1 RID: 481 RVA: 0x000147E5 File Offset: 0x000129E5
		internal bool T()
		{
			return this.K;
		}

		// Token: 0x060001E2 RID: 482 RVA: 0x000147ED File Offset: 0x000129ED
		internal void c(bool A_1)
		{
			if (this.K != A_1)
			{
				if (this.K)
				{
					this.ac();
				}
				this.K = A_1;
				if (this.K)
				{
					this.ab();
				}
			}
		}

		// Token: 0x060001E3 RID: 483 RVA: 0x0001481C File Offset: 0x00012A1C
		internal new TypeCode a(ScheduleField A_1)
		{
			TypeCode result;
			try
			{
				if (this.b != null)
				{
					PropertyDescriptorCollection itemProperties = this.b.GetItemProperties();
					if (A_1.DataMember.Length > 0)
					{
						PropertyDescriptor propertyDescriptor = itemProperties.Find(A_1.DataMember, true);
						if (propertyDescriptor != null)
						{
							return Type.GetTypeCode(propertyDescriptor.PropertyType);
						}
					}
				}
				result = TypeCode.String;
			}
			catch
			{
				result = TypeCode.String;
			}
			return result;
		}

		// Token: 0x060001E4 RID: 484 RVA: 0x00014888 File Offset: 0x00012A88
		internal string U()
		{
			if (this.K)
			{
				return global::a.a("ᓈᓈᓈᒼᓝᓊᓛᓝᒽᓒᓖᓎᒶᓎᓖᓋᓎᓛ");
			}
			return this.h;
		}

		// Token: 0x060001E5 RID: 485 RVA: 0x000148A3 File Offset: 0x00012AA3
		internal string V()
		{
			if (this.K)
			{
				return global::a.a("ᓈᓈᓈᒮᓗᓍᒽᓒᓖᓎᒶᓎᓖᓋᓎᓛ");
			}
			return this.i;
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x000148BE File Offset: 0x00012ABE
		internal string W()
		{
			if (this.K)
			{
				return global::a.a("ᓈᓈᓈᒽᓎᓡᓝᒶᓎᓖᓋᓎᓛ");
			}
			return this.j;
		}

		// Token: 0x060001E7 RID: 487 RVA: 0x000148D9 File Offset: 0x00012AD9
		internal string X()
		{
			if (this.K)
			{
				return global::a.a("ᓈᓈᓈᒭᓎᓜᓌᓛᓒᓙᓝᓒᓘᓗᒶᓎᓖᓋᓎᓛ");
			}
			return this.k;
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x000148F4 File Offset: 0x00012AF4
		internal string Y()
		{
			if (this.K)
			{
				return global::a.a("ᓈᓈᓈᒸᓠᓗᓎᓛᒶᓎᓖᓋᓎᓛ");
			}
			return this.l;
		}

		// Token: 0x060001E9 RID: 489 RVA: 0x0001490F File Offset: 0x00012B0F
		internal string Z()
		{
			if (this.K)
			{
				return global::a.a("ᓈᓈᓈᒻᓎᓌᓞᓛᓛᓎᓗᓌᓎᒲᓗᓏᓘᒶᓎᓖᓋᓎᓛ");
			}
			return this.m;
		}

		// Token: 0x060001EA RID: 490 RVA: 0x0001492A File Offset: 0x00012B2A
		internal string aa()
		{
			if (this.K)
			{
				return global::a.a("ᓈᓈᓈᒪᓙᓙᓘᓒᓗᓝᓖᓎᓗᓝᒵᓊᓢᓘᓞᓝᒲᓗᓏᓘᒶᓎᓖᓋᓎᓛ");
			}
			return this.n;
		}

		// Token: 0x060001EB RID: 491 RVA: 0x00014948 File Offset: 0x00012B48
		internal void ab()
		{
			if (this.a != null)
			{
				this.ac();
			}
			this.a = new DataTable(global::a.a("ᒾᓗᓋᓘᓞᓗᓍᒽᓊᓋᓕᓎ"));
			this.a.Columns.Add(global::a.a("ᓈᓈᓈᒼᓝᓊᓛᓝᒽᓒᓖᓎᒶᓎᓖᓋᓎᓛ"), typeof(DateTime));
			this.a.Columns.Add(global::a.a("ᓈᓈᓈᒮᓗᓍᒽᓒᓖᓎᒶᓎᓖᓋᓎᓛ"), typeof(DateTime));
			this.a.Columns.Add(global::a.a("ᓈᓈᓈᒽᓎᓡᓝᒶᓎᓖᓋᓎᓛ"), typeof(string));
			this.a.Columns.Add(global::a.a("ᓈᓈᓈᒭᓎᓜᓌᓛᓒᓙᓝᓒᓘᓗᒶᓎᓖᓋᓎᓛ"), typeof(string));
			this.a.Columns.Add(global::a.a("ᓈᓈᓈᒸᓠᓗᓎᓛᒶᓎᓖᓋᓎᓛ"), typeof(object));
			this.a.Columns.Add(global::a.a("ᓈᓈᓈᒻᓎᓌᓞᓛᓛᓎᓗᓌᓎᒲᓗᓏᓘᒶᓎᓖᓋᓎᓛ"), typeof(string));
			this.a.Columns.Add(global::a.a("ᓈᓈᓈᒪᓙᓙᓘᓒᓗᓝᓖᓎᓗᓝᒵᓊᓢᓘᓞᓝᒲᓗᓏᓘᒶᓎᓖᓋᓎᓛ"), typeof(string));
			foreach (object obj in this.a)
			{
				ScheduleField scheduleField = (ScheduleField)obj;
				this.a.Columns.Add(new DataColumn(scheduleField.DataMember, scheduleField.Type));
			}
			this.a(null, new BindingMemberInfo(global::a.a("")), true);
		}

		// Token: 0x060001EC RID: 492 RVA: 0x00014AF8 File Offset: 0x00012CF8
		private void ac()
		{
			if (this.a != null)
			{
				this.a.Dispose();
				this.a = null;
				this.a(null);
			}
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x060001ED RID: 493 RVA: 0x00014B1B File Offset: 0x00012D1B
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public ScheduleFormatConditionCollection FormatConditions
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x060001EE RID: 494 RVA: 0x00014B23 File Offset: 0x00012D23
		internal new DateTime a(DateTime A_1, TimeSpan A_2, bool A_3)
		{
			return A_1;
		}

		// Token: 0x060001EF RID: 495 RVA: 0x00014B26 File Offset: 0x00012D26
		internal new DateTime a(DateTime A_1, TimeSpan A_2, bool A_3, ScheduleAppointmentOwner A_4)
		{
			return A_1;
		}

		// Token: 0x060001F0 RID: 496 RVA: 0x00014B2C File Offset: 0x00012D2C
		public ScheduleAppointment GetAppointment(object dataRow)
		{
			if (dataRow == null)
			{
				return null;
			}
			foreach (object obj in this.b)
			{
				ScheduleAppointment scheduleAppointment = (ScheduleAppointment)obj;
				object dataRow2 = scheduleAppointment.DataRow;
				if (dataRow2 is DataRowView)
				{
					if (dataRow2.Equals(dataRow))
					{
						return scheduleAppointment;
					}
					if (((DataRowView)dataRow2).Row.Equals(dataRow))
					{
						return scheduleAppointment;
					}
				}
				else if (dataRow.Equals(dataRow2))
				{
					return scheduleAppointment;
				}
			}
			return null;
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x060001F1 RID: 497 RVA: 0x00014BCC File Offset: 0x00012DCC
		// (set) Token: 0x060001F2 RID: 498 RVA: 0x00014BD4 File Offset: 0x00012DD4
		[Editor(typeof(TableFilterConditionEditor), typeof(UITypeEditor))]
		[Description("Represents the filter condition applied to the appointments that belongs to the Schedule.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[TypeConverter(typeof(TableFilterConverter))]
		[DefaultValue(null)]
		public IFilterCondition FilterCondition
		{
			get
			{
				return this.a;
			}
			set
			{
				if (value != null && value.FilterCondition != null && !value.FilterCondition.a(this))
				{
					throw new InvalidOperationException(global::a.a("ᒯᓒᓕᓝᓎᓛᒉᓒᓜᒉᓗᓘᓝᒉᓙᓛᓘᓙᓎᓛᓕᓢᒉᓜᓎᓝᒉᓘᓛᒉᓒᓜᒉᓞᓜᓒᓗᓐᒉᓏᓒᓎᓕᓍᓜᒉᓝᓑᓊᓝᒉᓍᓘᓎᓜᓗᒐᓝᒉᓋᓎᓕᓘᓗᓐᒉᓝᓘᒉᓝᓑᓎᒉᒼᓌᓑᓎᓍᓞᓕᓎᒗ"));
				}
				if (this.a != value)
				{
					if (this.a != null)
					{
						if (this.a is ScheduleFilterCondition)
						{
							((ScheduleFilterCondition)this.a).a = null;
						}
						else
						{
							((ScheduleStoredFilter)this.a).a(false);
						}
					}
					CancelEventArgs cancelEventArgs = new CancelEventArgs();
					this.OnApplyingFilter(cancelEventArgs);
					if (!cancelEventArgs.Cancel)
					{
						this.a = value;
						if (this.a != null)
						{
							if (this.a is ScheduleFilterCondition)
							{
								((ScheduleFilterCondition)this.a).a = this;
							}
							else
							{
								((ScheduleStoredFilter)this.a).a(true);
							}
						}
						if (this.b != null)
						{
							this.af();
						}
						this.OnFilterApplied(EventArgs.Empty);
					}
				}
			}
		}

		// Token: 0x060001F3 RID: 499 RVA: 0x00014CBD File Offset: 0x00012EBD
		internal bool j(ScheduleAppointment A_1)
		{
			return this.FilterConditionApplied == null || this.FilterConditionApplied.a(A_1);
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x060001F4 RID: 500 RVA: 0x00014CD8 File Offset: 0x00012ED8
		[Browsable(false)]
		public ScheduleFilterCondition FilterConditionApplied
		{
			get
			{
				if (this.a != null)
				{
					return this.a.FilterCondition;
				}
				return null;
			}
		}

		// Token: 0x060001F5 RID: 501 RVA: 0x00014CEF File Offset: 0x00012EEF
		public void Refetch()
		{
			if (!this.T())
			{
				this.ae();
			}
		}

		// Token: 0x060001F6 RID: 502 RVA: 0x00014CFF File Offset: 0x00012EFF
		internal void ad()
		{
			this.a(EventArgs.Empty);
		}

		// Token: 0x060001F7 RID: 503 RVA: 0x00014D0C File Offset: 0x00012F0C
		internal void ae()
		{
			this.a.Clear();
			this.b.a();
			this.a.a();
			this.c = null;
			this.a.a();
			this.f = null;
			this.k = DateTime.MaxValue;
			if (this.b == null)
			{
				this.a(null);
				return;
			}
			try
			{
				this.S();
				ArrayList arrayList = null;
				if (this.f != null)
				{
					arrayList = new ArrayList();
				}
				for (int i = 0; i < this.b.Count; i++)
				{
					if (this.b != null)
					{
						DateTime dateTime = DateTime.MinValue;
						try
						{
							dateTime = (DateTime)this.b.GetValue(this.b.List[i]);
						}
						catch
						{
						}
						DateTime dateTime2 = DateTime.MinValue;
						object obj = null;
						string a_ = global::a.a("");
						string description = global::a.a("");
						if (this.d != null)
						{
							object value = this.d.GetValue(this.b.List[i]);
							if (value != null && value.GetType() == typeof(string))
							{
								a_ = (string)value;
							}
							else if (!(value is DBNull) && value != null)
							{
								a_ = value.ToString();
							}
						}
						if (this.e != null)
						{
							object value2 = this.e.GetValue(this.b.List[i]);
							if (value2 != null && value2.GetType() == typeof(string))
							{
								description = (string)value2;
							}
							else if (!(value2 is DBNull) && value2 != null)
							{
								description = value2.ToString();
							}
						}
						if (this.c != null)
						{
							object value3 = this.c.GetValue(this.b.List[i]);
							if (value3 != null && value3.GetType() == typeof(DateTime))
							{
								dateTime2 = (DateTime)value3;
							}
							else
							{
								dateTime2 = dateTime;
							}
						}
						if (this.a != null)
						{
							object value4 = this.a.GetValue(this.b.List[i]);
							if (value4 == DBNull.Value)
							{
								obj = null;
							}
							else
							{
								obj = value4;
							}
						}
						ScheduleAppointment scheduleAppointment;
						if (dateTime2 != DateTime.MinValue && dateTime2 >= dateTime)
						{
							scheduleAppointment = this.a(dateTime, dateTime2, a_);
						}
						else
						{
							scheduleAppointment = this.a(dateTime, dateTime, a_);
						}
						if (obj != null)
						{
							scheduleAppointment.Owner = obj;
						}
						scheduleAppointment.Description = description;
						scheduleAppointment.g = false;
						if (this.f != null)
						{
							object value5 = this.f.GetValue(this.b.List[i]);
							if (value5 != null && value5.GetType() == typeof(string))
							{
								string text = (string)value5;
								if (text.Length > 0)
								{
									scheduleAppointment.a();
									try
									{
										scheduleAppointment.RecurrencePatternInfo = text;
									}
									catch
									{
										scheduleAppointment.RecurrencePattern = null;
									}
									if (scheduleAppointment.a == RecurrenceState.Master)
									{
										this.RecurrenceAppointments.b(scheduleAppointment);
									}
								}
							}
						}
						scheduleAppointment.g = true;
						if (this.g != null)
						{
							object value6 = this.g.GetValue(this.b.List[i]);
							if (value6 != null && value6.GetType() == typeof(string))
							{
								string text2 = (string)value6;
								if (text2.Length > 0)
								{
									try
									{
										scheduleAppointment.SettingsInfo = (string)value6;
									}
									catch
									{
									}
								}
							}
						}
						this.b.d(scheduleAppointment);
						if (scheduleAppointment.a == RecurrenceState.Exception)
						{
							scheduleAppointment.f = i;
							arrayList.Add(scheduleAppointment);
						}
					}
				}
				if (arrayList != null && arrayList.Count > 0)
				{
					foreach (object obj2 in arrayList)
					{
						ScheduleAppointment scheduleAppointment2 = (ScheduleAppointment)obj2;
						if (scheduleAppointment2.a() != null)
						{
							ScheduleAppointment scheduleAppointment3 = this.RecurrenceAppointments.a(scheduleAppointment2.a().a());
							if (scheduleAppointment3 != null)
							{
								scheduleAppointment2.a().a = scheduleAppointment3.RecurrencePattern;
								if (!scheduleAppointment3.RecurrencePattern.Exceptions.Contains(scheduleAppointment2.a()))
								{
									scheduleAppointment3.RecurrencePattern.Exceptions.a(scheduleAppointment2.a());
								}
								scheduleAppointment2.a(scheduleAppointment3);
								continue;
							}
						}
						scheduleAppointment2.a(null);
						scheduleAppointment2.a = RecurrenceState.NotRecurring;
					}
				}
				foreach (object obj3 in this.a)
				{
					ScheduleAppointment scheduleAppointment4 = (ScheduleAppointment)obj3;
					scheduleAppointment4.b();
				}
				for (int j = 0; j < this.b.Count; j++)
				{
					if (j >= 0 && j < this.b.Count)
					{
						ScheduleAppointment app = this.b[j];
						AppointmentEventArgs appointmentEventArgs = new AppointmentEventArgs(app);
						this.OnAppointmentRead(appointmentEventArgs);
					}
				}
				this.af();
				this.ad();
				this.n = true;
				this.N = true;
				this.a(null, null, EditType.None);
			}
			catch (Exception ex)
			{
				this.a(null);
				this.s = false;
				throw ex;
			}
		}

		// Token: 0x060001F8 RID: 504 RVA: 0x000152C8 File Offset: 0x000134C8
		internal void af()
		{
			this.a.a();
			foreach (object obj in this.b)
			{
				ScheduleAppointment scheduleAppointment = (ScheduleAppointment)obj;
				if (scheduleAppointment.a != RecurrenceState.Exception)
				{
					if (scheduleAppointment.Schedule == null)
					{
						scheduleAppointment.a = this;
					}
					if (this.FilterConditionApplied != null)
					{
						if (this.FilterConditionApplied.a(scheduleAppointment))
						{
							this.a.d(scheduleAppointment);
						}
					}
					else
					{
						this.a.d(scheduleAppointment);
					}
				}
			}
			this.ResetReminders();
			this.n = true;
			this.N = true;
			base.Invalidate();
		}

		// Token: 0x060001F9 RID: 505 RVA: 0x00015388 File Offset: 0x00013588
		private new void b(ScheduleFormatStyle A_1)
		{
			this.e = A_1.a(this.DayFont);
		}

		// Token: 0x060001FA RID: 506 RVA: 0x0001539C File Offset: 0x0001359C
		internal void ag()
		{
			this.a.a();
			if (this.ap())
			{
				using (IEnumerator enumerator = this.b.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						ScheduleAppointmentOwner user = (ScheduleAppointmentOwner)obj;
						if (this.a.Count > 0)
						{
							using (IEnumerator enumerator2 = this.a.GetEnumerator())
							{
								while (enumerator2.MoveNext())
								{
									object obj2 = enumerator2.Current;
									DateTime date = (DateTime)obj2;
									JNSF a_ = new JNSF(this.a, date, false, user);
									this.a.a(a_);
								}
								continue;
							}
						}
						JNSF a_2 = new JNSF(this.a, this.e, false, user);
						this.a.a(a_2);
					}
					return;
				}
			}
			if (this.a.Count > 0)
			{
				using (IEnumerator enumerator3 = this.a.GetEnumerator())
				{
					while (enumerator3.MoveNext())
					{
						object obj3 = enumerator3.Current;
						DateTime date2 = (DateTime)obj3;
						JNSF a_3 = new JNSF(this.a, date2, false, this.b);
						this.a.a(a_3);
					}
					return;
				}
			}
			JNSF a_4 = new JNSF(this.a, this.e, false, this.b);
			this.a.a(a_4);
		}

		// Token: 0x060001FB RID: 507 RVA: 0x00015548 File Offset: 0x00013748
		private new void a(Control A_1, bool A_2)
		{
			if (!A_2)
			{
				A_1.DoubleClick += this.a;
				A_1.MouseDown += this.c;
				A_1.MouseMove += this.e;
				A_1.MouseUp += this.d;
				A_1.Click += this.b;
				A_1.MouseLeave += this.d;
				A_1.DragDrop += this.b;
				A_1.DragOver += this.a;
				A_1.DragLeave += this.c;
				A_1.KeyPress += this.a;
				A_1.KeyDown += this.a;
				A_1.KeyUp += this.b;
				A_1.MouseClick += this.b;
				A_1.MouseDoubleClick += this.a;
				return;
			}
			A_1.DoubleClick -= this.a;
			A_1.MouseDown -= this.c;
			A_1.MouseMove -= this.e;
			A_1.MouseUp -= this.d;
			A_1.Click -= this.b;
			A_1.MouseLeave -= this.d;
			A_1.DragDrop -= this.b;
			A_1.DragOver -= this.a;
			A_1.DragLeave -= this.c;
			A_1.KeyPress -= this.a;
			A_1.KeyDown -= this.a;
			A_1.KeyUp -= this.b;
			A_1.MouseClick -= this.b;
			A_1.MouseDoubleClick -= this.a;
		}

		// Token: 0x060001FC RID: 508 RVA: 0x00015754 File Offset: 0x00013954
		private int ah()
		{
			return this.t;
		}

		// Token: 0x060001FD RID: 509 RVA: 0x0001575C File Offset: 0x0001395C
		private void f(int A_1)
		{
			this.t = A_1;
		}

		// Token: 0x060001FE RID: 510 RVA: 0x00015768 File Offset: 0x00013968
		private new JNSAU a(int A_1, int A_2, JNSAY A_3, ScheduleAppointment A_4, Font A_5, bool A_6)
		{
			bool flag = false;
			if (this.ah() >= this.f.Count)
			{
				flag = true;
			}
			A_2 = this.b(A_1 + 5, A_2);
			JNSAU jnsau = null;
			DateTime t = A_3.a();
			int num = A_3.a.Bottom - 1;
			if (base.VisualStyle == VisualStyle.Office2007 && this.a == AddNewMode.Automatic)
			{
				num -= this.n;
			}
			if (A_2 + this.n > num)
			{
				try
				{
					if (!A_6)
					{
						A_3.e(true);
						int num2 = A_3.c();
						t = A_3.a().AddDays(1.0);
						while (t < A_4.EndTime)
						{
							if (num2 >= this.a.Count - 1)
							{
								break;
							}
							num2++;
							t = t.AddDays(1.0);
							this.a.a(num2).e(true);
						}
					}
					else
					{
						A_3.e(true);
					}
				}
				catch
				{
					return null;
				}
				return jnsau;
			}
			if (flag)
			{
				jnsau = new JNSAU(A_4, this.n, (int)this.Interval, false, this.a, A_3.a(), this, this.UseCompatibleTextRendering);
				jnsau.a = A_5;
				jnsau.d = A_2;
				this.f.Add(jnsau);
				if (A_4.Selected)
				{
					jnsau.a(AppointmentState.Focus);
				}
				else
				{
					AppointmentState a_ = AppointmentState.Normal;
					if (A_4.IsRecurring)
					{
						foreach (object obj in this.SelectedAppointments)
						{
							ScheduleAppointment scheduleAppointment = (ScheduleAppointment)obj;
							if (scheduleAppointment.MasterAppointment == A_4.MasterAppointment && scheduleAppointment.StartTime == A_4.StartTime)
							{
								a_ = AppointmentState.Focus;
							}
						}
					}
					jnsau.a(a_);
				}
				jnsau.m = this.Y;
				if ((int)A_4.Duration.TotalDays >= 1)
				{
					jnsau.l = true;
				}
				else
				{
					jnsau.l = false;
				}
			}
			else
			{
				jnsau = (JNSAU)this.f[this.ah()];
				if (A_4.Selected)
				{
					jnsau.a(AppointmentState.Focus);
				}
				else
				{
					AppointmentState a_2 = AppointmentState.Normal;
					if (A_4.IsRecurring)
					{
						foreach (object obj2 in this.SelectedAppointments)
						{
							ScheduleAppointment scheduleAppointment2 = (ScheduleAppointment)obj2;
							if (scheduleAppointment2.MasterAppointment == A_4.MasterAppointment && scheduleAppointment2.StartTime == A_4.StartTime)
							{
								a_2 = AppointmentState.Focus;
							}
						}
					}
					jnsau.a(a_2);
				}
				jnsau.a = A_5;
				jnsau.a(A_4);
				jnsau.a = Rectangle.Empty;
				jnsau.a((int)(Interval.OneMinute / this.a));
				jnsau.a = t;
				jnsau.a = A_3.a.Width;
				jnsau.c = this.n;
				jnsau.d = A_2;
				jnsau.c(true);
				jnsau.f(true);
				jnsau.a(ScheduleView.MonthView);
				jnsau.e(false);
				jnsau.d(false);
				jnsau.m = this.Y;
				jnsau.a = Color.Empty;
				jnsau.b = Color.Empty;
				if ((int)A_4.Duration.TotalDays >= 1)
				{
					jnsau.l = true;
				}
				else
				{
					jnsau.l = false;
				}
				jnsau.c = true;
			}
			this.f(this.ah() + 1);
			return jnsau;
		}

		// Token: 0x060001FF RID: 511 RVA: 0x00015B18 File Offset: 0x00013D18
		internal new void a(ScheduleAppointment A_1, DateTime A_2, int A_3, int A_4, JNSAY A_5)
		{
			bool flag = false;
			if (this.ah() >= this.f.Count)
			{
				flag = true;
			}
			if (A_5 != null)
			{
				if (flag)
				{
					JNSAU jnsau = new JNSAU(A_1, this.n, (int)this.a, false, this.a, A_2, this, this.UseCompatibleTextRendering);
					jnsau.a = this.DayFont;
					jnsau.c = false;
					jnsau.a(new TimeSpan(0, A_3 * this.f, 0));
					jnsau.b(new TimeSpan(0, (A_3 + A_4) * this.f, 0));
					if (this.ap())
					{
						jnsau.a(A_5.a());
					}
					else
					{
						jnsau.a(null);
					}
					if (A_1.Selected)
					{
						jnsau.a(AppointmentState.Focus);
					}
					else
					{
						AppointmentState a_ = AppointmentState.Normal;
						if (A_1.IsRecurring)
						{
							foreach (object obj in this.SelectedAppointments)
							{
								ScheduleAppointment scheduleAppointment = (ScheduleAppointment)obj;
								if (scheduleAppointment.MasterAppointment == A_1.MasterAppointment && scheduleAppointment.StartTime == A_1.StartTime)
								{
									a_ = AppointmentState.Focus;
								}
							}
						}
						jnsau.a(a_);
					}
					this.f.Add(jnsau);
				}
				else
				{
					JNSAU jnsau2 = (JNSAU)this.f[this.ah()];
					jnsau2.a = this.DayFont;
					jnsau2.a(this.a);
					jnsau2.a(A_1);
					jnsau2.a = Rectangle.Empty;
					jnsau2.a((int)(Interval.OneMinute / this.a));
					jnsau2.a = A_2;
					jnsau2.a = A_5.a.Width;
					jnsau2.c = this.n;
					jnsau2.c(true);
					jnsau2.f(true);
					jnsau2.a(new TimeSpan(0, A_3 * this.f, 0));
					jnsau2.b(new TimeSpan(0, (A_3 + A_4) * this.f, 0));
					jnsau2.a = Color.Empty;
					jnsau2.b = Color.Empty;
					if (this.ap())
					{
						jnsau2.a(A_5.a());
					}
					else
					{
						jnsau2.a(null);
					}
					if (A_1.Selected)
					{
						jnsau2.a(AppointmentState.Focus);
					}
					else
					{
						AppointmentState a_2 = AppointmentState.Normal;
						if (A_1.IsRecurring)
						{
							for (int i = 0; i < this.SelectedAppointments.Count; i++)
							{
								ScheduleAppointment scheduleAppointment2 = this.SelectedAppointments[i];
								if (scheduleAppointment2.MasterAppointment == A_1.MasterAppointment && scheduleAppointment2.StartTime == A_1.StartTime)
								{
									a_2 = AppointmentState.Focus;
									this.SelectedAppointments.Replace(i, jnsau2.a());
								}
							}
						}
						jnsau2.a(a_2);
					}
					jnsau2.c = false;
				}
			}
			this.f(this.ah() + 1);
		}

		// Token: 0x06000200 RID: 512 RVA: 0x00015E00 File Offset: 0x00014000
		private new void a(DateTime A_1, int A_2, Rectangle A_3, HiddenAppointmentMode A_4)
		{
			bool flag = false;
			if (this.u >= this.h.Count)
			{
				flag = true;
			}
			JNSAS jnsas;
			if (flag)
			{
				jnsas = new JNSAS(this, A_1, A_2, A_4);
				this.h.Add(jnsas);
				base.Controls.Add(jnsas);
			}
			else
			{
				jnsas = (JNSAS)this.h[this.u];
				if (jnsas == null)
				{
					return;
				}
				jnsas.a = A_1;
				jnsas.a(A_2);
				jnsas.a = A_4;
			}
			jnsas.Bounds = A_3;
			jnsas.BringToFront();
			this.u++;
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x06000201 RID: 513 RVA: 0x00015E9D File Offset: 0x0001409D
		// (set) Token: 0x06000202 RID: 514 RVA: 0x00015EA5 File Offset: 0x000140A5
		[Description("The behavior of the label indicating more appointments")]
		[Category("Behavior")]
		[DefaultValue(HiddenAppointmentMode.Automatic)]
		public HiddenAppointmentMode HiddenAppointmentMode
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(HiddenAppointmentMode), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.a != value)
				{
					this.a = value;
					this.O = true;
					base.Invalidate();
				}
			}
		}

		// Token: 0x06000203 RID: 515 RVA: 0x00015EE4 File Offset: 0x000140E4
		internal JNSAU k(ScheduleAppointment A_1)
		{
			JNSAU jnsau = null;
			bool flag = false;
			if (this.v >= this.g.Count)
			{
				flag = true;
			}
			if (flag)
			{
				jnsau = new JNSAU(A_1, this.n, (int)this.a, true, ScheduleView.MonthView, A_1.StartTime, this, this.UseCompatibleTextRendering);
				jnsau.a = this.DayFont;
				if (A_1.Selected)
				{
					jnsau.a(AppointmentState.Focus);
				}
				else
				{
					AppointmentState a_ = AppointmentState.Normal;
					if (A_1.IsRecurring)
					{
						foreach (object obj in this.SelectedAppointments)
						{
							ScheduleAppointment scheduleAppointment = (ScheduleAppointment)obj;
							if (scheduleAppointment.MasterAppointment == A_1.MasterAppointment && scheduleAppointment.StartTime == A_1.StartTime)
							{
								a_ = AppointmentState.Focus;
							}
						}
					}
					jnsau.a(a_);
				}
				jnsau.c = false;
				jnsau.a = Rectangle.Empty;
				jnsau.l = true;
				jnsau.m = true;
				this.g.Add(jnsau);
			}
			else
			{
				jnsau = (JNSAU)this.g[this.v];
				jnsau.a(AppointmentState.Normal);
				jnsau.a = this.DayFont;
				if (A_1.Selected)
				{
					jnsau.a(AppointmentState.Focus);
				}
				else
				{
					AppointmentState a_2 = AppointmentState.Normal;
					if (A_1.IsRecurring)
					{
						foreach (object obj2 in this.SelectedAppointments)
						{
							ScheduleAppointment scheduleAppointment2 = (ScheduleAppointment)obj2;
							if (scheduleAppointment2.MasterAppointment == A_1.MasterAppointment && scheduleAppointment2.StartTime == A_1.StartTime)
							{
								a_2 = AppointmentState.Focus;
							}
						}
					}
					jnsau.a(a_2);
				}
				jnsau.c = false;
				jnsau.a = Rectangle.Empty;
				jnsau.a(A_1);
				jnsau.a((int)(Interval.OneMinute / this.a));
				jnsau.a = A_1.StartTime;
				jnsau.c = this.n;
				jnsau.c(true);
				jnsau.f(true);
				jnsau.e(false);
				jnsau.l = true;
				jnsau.m = true;
				jnsau.d(false);
				jnsau.a = Color.Empty;
				jnsau.b = Color.Empty;
			}
			this.v++;
			return jnsau;
		}

		// Token: 0x06000204 RID: 516 RVA: 0x00016150 File Offset: 0x00014350
		private void ai()
		{
			FontStyle fontStyle = FontStyle.Regular;
			string name = this.DayFont.FontFamily.Name;
			if (this.h.FontUnderline == TriState.True)
			{
				fontStyle |= FontStyle.Underline;
			}
			if (this.h.FontBold == TriState.True)
			{
				fontStyle |= FontStyle.Bold;
			}
			if (this.h.FontItalic == TriState.True)
			{
				fontStyle |= FontStyle.Italic;
			}
			if (this.h.FontStrikeout == TriState.True)
			{
				fontStyle |= FontStyle.Strikeout;
			}
			FontFamily fontFamily = new FontFamily(name);
			if (!fontFamily.IsStyleAvailable(fontStyle))
			{
				if (!fontFamily.IsStyleAvailable(FontStyle.Bold))
				{
					if (fontFamily.IsStyleAvailable(FontStyle.Italic))
					{
						fontStyle = FontStyle.Italic;
					}
					else if (fontFamily.IsStyleAvailable(FontStyle.Strikeout))
					{
						fontStyle = FontStyle.Strikeout;
					}
					else
					{
						if (!fontFamily.IsStyleAvailable(FontStyle.Underline))
						{
							if (this.a != null)
							{
								this.a.Dispose();
								this.a = null;
							}
							this.a = (Font)this.DayFont.Clone();
							return;
						}
						fontStyle = FontStyle.Underline;
					}
				}
				else
				{
					fontStyle = FontStyle.Bold;
				}
			}
			else
			{
				fontStyle = FontStyle.Regular;
			}
			if (this.a != null)
			{
				this.a.Dispose();
				this.a = null;
			}
			if (this.a != Interval.SixtyMinutes)
			{
				int num = (int)this.DayFont.SizeInPoints * 2;
				this.a = new Font(name, (float)num, fontStyle);
				return;
			}
			this.a = new Font(name, this.DayFont.SizeInPoints, fontStyle);
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x06000205 RID: 517 RVA: 0x00016289 File Offset: 0x00014489
		// (set) Token: 0x06000206 RID: 518 RVA: 0x00016294 File Offset: 0x00014494
		[Description("The maximum allowable date")]
		[Localizable(true)]
		[Category("Dates/Times")]
		public DateTime MaxDate
		{
			get
			{
				return this.i;
			}
			set
			{
				if (this.i != value)
				{
					if (value.Date < this.j)
					{
						throw new ArgumentOutOfRangeException(global::a.a("ᒽᓑᓎᒉᒶᓊᓡᒭᓊᓝᓎᒉᓖᓞᓜᓝᒉᓋᓎᒉᓐᓛᓎᓊᓝᓎᓛᒉᓘᓛᒉᓎᓚᓞᓊᓕᒉᓝᓑᓊᓗᒉᓝᓑᓎᒉᒶᓒᓗᒭᓊᓝᓎ"));
					}
					if (value.Date > new DateTime(9998, 12, 31))
					{
						throw new ArgumentOutOfRangeException(value.ToShortDateString() + global::a.a("ᒉᓒᓜᒉᓗᓘᓝᒉᓊᒉᓟᓊᓕᓒᓍᒉᓟᓊᓕᓞᓎᒉᓏᓘᓛᒉᒐᒶᓊᓡᒭᓊᓝᓎᒐᒗᒉᒉᒐᒶᓊᓡᒭᓊᓝᓎᒐᒉᓖᓞᓜᓝᒉᓋᓎᒉᓕᓘᓠᓎᓛᒉᓝᓑᓊᓗᒉᓘᓛᒉᓎᓚᓞᓊᓕᒉᓝᓘᒉᒚᒛᒘᒜᒚᒘᒢᒢᒢᒡ"));
					}
					this.i = value.Date;
					this.OnMaxDateChanged(EventArgs.Empty);
					int num = (int)this.i.Subtract(this.j).TotalDays;
					if (num / 7 < this.q)
					{
						int num2 = num / 7;
						if (num % 7 != 0)
						{
							num2++;
						}
						this.Weeks = num2;
					}
					if (this.i < this.e)
					{
						this.Date = this.i;
						return;
					}
					this.@as();
				}
			}
		}

		// Token: 0x06000207 RID: 519 RVA: 0x00016388 File Offset: 0x00014588
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetMaxDate()
		{
			this.MaxDate = DateTime.MaxValue.Date.AddYears(-1);
		}

		// Token: 0x06000208 RID: 520 RVA: 0x000163B4 File Offset: 0x000145B4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeMaxDate()
		{
			return !this.i.Equals(DateTime.MaxValue.Date.AddYears(-1));
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x06000209 RID: 521 RVA: 0x000163E5 File Offset: 0x000145E5
		// (set) Token: 0x0600020A RID: 522 RVA: 0x000163F0 File Offset: 0x000145F0
		[TypeConverter(typeof(System.ComponentModel.DateTimeConverter))]
		[Description("The minimum allowable date")]
		[Localizable(true)]
		[Editor(typeof(Janus.Windows.Schedule.Design.DateTimeEditor), typeof(UITypeEditor))]
		[Category("Dates/Times")]
		public DateTime MinDate
		{
			get
			{
				return this.j;
			}
			set
			{
				if (this.j != value)
				{
					if (value.Date > this.i)
					{
						throw new ArgumentOutOfRangeException(global::a.a("ᒽᓑᓎᒉᒶᓒᓗᒭᓊᓝᓎᒉᓖᓞᓜᓝᒉᓋᓎᒉᓕᓘᓠᓎᓛᒉᓘᓛᒉᓎᓚᓞᓊᓕᒉᓝᓑᓊᓗᒉᓝᓑᓎᒉᒶᓊᓡᒭᓊᓝᓎ"));
					}
					if (value.Date < new DateTime(1, 2, 1))
					{
						throw new ArgumentOutOfRangeException(value.ToShortDateString() + global::a.a("ᒉᓒᓜᒉᓗᓘᓝᒉᓊᒉᓟᓊᓕᓒᓍᒉᓟᓊᓕᓞᓎᒉᓏᓘᓛᒉᒐᒶᓒᓗᒭᓊᓝᓎᒐᒗᒉᒉᒐᒶᓒᓗᒭᓊᓝᓎᒐᒉᓖᓞᓜᓝᒉᓋᓎᒉᓐᓛᓎᓊᓝᓎᓛᒉᓝᓑᓊᓗᒉᓘᓛᒉᓎᓚᓞᓊᓕᒉᓝᓘᒉᒛᒘᒚᒘᒙᒙᒙᒚ"));
					}
					this.j = value.Date;
					this.OnMinDateChanged(EventArgs.Empty);
					int num = (int)this.i.Subtract(this.j).TotalDays;
					if (num / 7 < this.q)
					{
						int num2 = num / 7;
						if (num % 7 != 0)
						{
							num2++;
						}
						this.Weeks = num2;
					}
					if (this.j > this.e)
					{
						this.Date = this.j;
						return;
					}
					this.@as();
				}
			}
		}

		// Token: 0x0600020B RID: 523 RVA: 0x000164DC File Offset: 0x000146DC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeMinDate()
		{
			return !this.j.Equals(DateTime.MinValue.AddMonths(1));
		}

		// Token: 0x0600020C RID: 524 RVA: 0x00016508 File Offset: 0x00014708
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetMinDate()
		{
			this.MinDate = DateTime.MinValue.AddMonths(1);
		}

		// Token: 0x0600020D RID: 525 RVA: 0x00016529 File Offset: 0x00014729
		internal Pen aj()
		{
			if (this.a == null)
			{
				if (this.a(ThemedArea.AppointmetsOutLine))
				{
					this.aL();
					return this.a.b();
				}
				this.a = new Pen(this.d);
			}
			return this.a;
		}

		// Token: 0x0600020E RID: 526 RVA: 0x00016568 File Offset: 0x00014768
		internal Pen ak()
		{
			if (!this.a(ThemedArea.GridLine))
			{
				if (this.b == null)
				{
					this.b = new Pen(this.GridLineColor);
				}
			}
			else
			{
				if (this.a != ScheduleView.DayView || !JNSW.a(this.a(ScheduleArea.GridLine)))
				{
					this.aL();
					return this.a.b();
				}
				if (this.b == null)
				{
					this.b = new Pen(this.GridLineColor);
				}
			}
			return this.b;
		}

		// Token: 0x0600020F RID: 527 RVA: 0x000165E4 File Offset: 0x000147E4
		internal Pen al()
		{
			if (this.c == null)
			{
				if (!this.a(ThemedArea.GridLine))
				{
					if (this.c == null)
					{
						this.c = new Pen(this.GridLineColorLight);
					}
				}
				else
				{
					if (this.a != ScheduleView.DayView || !JNSW.a(this.a(ScheduleArea.GridLine)))
					{
						this.aL();
						return this.a.b();
					}
					if (this.c == null)
					{
						this.c = new Pen(this.GridLineColorLight);
					}
				}
			}
			return this.c;
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x06000210 RID: 528 RVA: 0x00016667 File Offset: 0x00014867
		// (set) Token: 0x06000211 RID: 529 RVA: 0x0001666F File Offset: 0x0001486F
		[Category("Appointments")]
		[Description("Specifies the color of the line borders for the ScheduleAppointment objects")]
		public Color AppointmentOutLineColor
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
					base.Invalidate(true);
				}
			}
		}

		// Token: 0x06000212 RID: 530 RVA: 0x0001668D File Offset: 0x0001488D
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeAppointmentOutLineColor()
		{
			return !this.d.Equals(Color.Black);
		}

		// Token: 0x06000213 RID: 531 RVA: 0x000166AD File Offset: 0x000148AD
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetAppointmentOutLineColor()
		{
			this.AppointmentOutLineColor = Color.Black;
		}

		// Token: 0x06000214 RID: 532 RVA: 0x000166BA File Offset: 0x000148BA
		internal new Pen a(Color A_1)
		{
			if (this.d == null)
			{
				if (A_1.IsEmpty)
				{
					A_1 = ControlPaint.LightLight(A_1);
				}
				this.d = new Pen(A_1);
			}
			return this.d;
		}

		// Token: 0x06000215 RID: 533 RVA: 0x000166E8 File Offset: 0x000148E8
		internal void am()
		{
			if (this.d != null)
			{
				this.d.Dispose();
				this.d = null;
			}
			if (this.b != null)
			{
				this.b.Dispose();
				this.b = null;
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
			if (this.a != null)
			{
				this.a.Dispose();
				this.a = null;
			}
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
			this.a.j();
		}

		// Token: 0x06000216 RID: 534 RVA: 0x000167B6 File Offset: 0x000149B6
		internal void l(ScheduleAppointment A_1)
		{
			if (this.a != null && this.a.Contains(A_1))
			{
				if (this.c == A_1)
				{
					this.c = null;
				}
				A_1.d = false;
				this.a.Remove(A_1);
			}
		}

		// Token: 0x06000217 RID: 535 RVA: 0x000167F1 File Offset: 0x000149F1
		internal void m(ScheduleAppointment A_1)
		{
			if (this.a == null)
			{
				this.a = new ScheduleSelectedAppointments(this);
			}
			this.a.Add(A_1);
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x06000218 RID: 536 RVA: 0x00016813 File Offset: 0x00014A13
		[Browsable(false)]
		public ScheduleSelectedAppointments SelectedAppointments
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x06000219 RID: 537 RVA: 0x0001681B File Offset: 0x00014A1B
		// (set) Token: 0x0600021A RID: 538 RVA: 0x00016823 File Offset: 0x00014A23
		[Category("Dates/Times")]
		[DefaultValue(TimeFormat.TwelveHours)]
		[Description("Indicates the hour time format for the Schedule")]
		[Localizable(true)]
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
					this.m();
				}
			}
		}

		// Token: 0x0600021B RID: 539 RVA: 0x0001683C File Offset: 0x00014A3C
		internal new void a(Graphics A_1, Rectangle A_2)
		{
			VisualStyle visualStyle = this.a(ScheduleArea.TimeNavigator);
			if (visualStyle == VisualStyle.Office2007)
			{
				this.aM().b(A_1, A_2);
				return;
			}
			this.aL();
			if (A_2.Width == 0 || A_2.Height == 0)
			{
				return;
			}
			Brush brush;
			if (JNSW.a(visualStyle))
			{
				brush = new LinearGradientBrush(A_2, this.a.n, this.a.o, 0f);
			}
			else
			{
				brush = this.a.a(A_2, 0f);
			}
			if (brush != null)
			{
				A_1.FillRectangle(brush, A_2);
				brush.Dispose();
			}
		}

		// Token: 0x0600021C RID: 540 RVA: 0x000168D0 File Offset: 0x00014AD0
		internal new void b(Graphics A_1, Rectangle A_2)
		{
			VisualStyle visualStyle = this.a(ScheduleArea.AllDayArea);
			if (visualStyle == VisualStyle.Office2007)
			{
				this.aM().a(A_1, A_2);
				return;
			}
			this.aL();
			Brush brush;
			if (JNSW.a(visualStyle))
			{
				brush = new SolidBrush(this.a.p);
			}
			else
			{
				brush = this.a.b(A_2);
			}
			if (brush != null)
			{
				A_1.FillRectangle(brush, A_2);
				brush.Dispose();
			}
		}

		// Token: 0x0600021D RID: 541 RVA: 0x0001693C File Offset: 0x00014B3C
		private void i(Graphics A_1)
		{
			if (!this.a(ThemedArea.TimeNavigator))
			{
				Rectangle a_ = this.a;
				a_.Y = base.ClientRectangle.Top;
				a_.Height += this.g;
				ScheduleFormatStyle scheduleFormatStyle = new ScheduleFormatStyle(this.h);
				Brush brush = scheduleFormatStyle.a(a_);
				if (brush != null)
				{
					A_1.FillRectangle(brush, this.a);
				}
				scheduleFormatStyle.c();
				return;
			}
			this.a(A_1, this.a);
		}

		// Token: 0x0600021E RID: 542 RVA: 0x000169BC File Offset: 0x00014BBC
		private new void a(Graphics A_1, int A_2)
		{
			JNSA jnsa = new JNSA(!this.UseCompatibleTextRendering);
			jnsa.b(StringAlignment.Center);
			jnsa.a(StringAlignment.Center);
			jnsa.a(false);
			ScheduleFormatStyle scheduleFormatStyle = new ScheduleFormatStyle(this.h);
			int num = this.g + base.ClientRectangle.Top;
			int num2 = this.f.Hours;
			if (this.f.Minutes != 0)
			{
				int num3 = this.f.Minutes / this.f;
				num -= num3 * this.n;
				num2++;
			}
			CultureInfo currentCulture = CultureInfo.CurrentCulture;
			string a_ = currentCulture.DateTimeFormat.AMDesignator;
			if (a_ == global::a.a(""))
			{
				a_ = global::a.a("ᒙᒙ");
			}
			int num4 = (int)jnsa.a(A_1, a_, this.DayFont, 0).Width;
			if (this.UseCompatibleTextRendering)
			{
				num4 += 2;
			}
			int num5;
			if (this.a == Interval.SixtyMinutes)
			{
				num5 = (int)jnsa.a(A_1, global::a.a("ᒚᒛᒣ"), this.a, 0).Width + num4;
			}
			else
			{
				num5 = (int)jnsa.a(A_1, global::a.a("ᒚᒛ"), this.a, 0).Width + num4;
			}
			this.a = new Rectangle(base.ClientRectangle.Left, this.g + base.ClientRectangle.Top, num5 + 5, base.ClientRectangle.Height - this.g);
			if ((this.a & OwnerDrawnArea.TimeNavigator) != OwnerDrawnArea.None)
			{
				DrawScheduleAreaEventArgs drawScheduleAreaEventArgs = new DrawScheduleAreaEventArgs(A_1, this, OwnerDrawnArea.TimeNavigator, this.a, null);
				this.a(drawScheduleAreaEventArgs);
				if (drawScheduleAreaEventArgs.Handled)
				{
					return;
				}
			}
			this.i(A_1);
			int num6 = this.n;
			if (this.a != Interval.SixtyMinutes)
			{
				num6 *= 2;
			}
			this.b(scheduleFormatStyle);
			this.p = num5 + 5 + this.a + base.ClientRectangle.Left;
			int num7 = num5 - num4 + base.ClientRectangle.Left;
			string format = global::a.a("ᒎᓑ");
			bool flag = false;
			int num8 = 5;
			if ((this.d == TriState.True || (base.e() && this.d == TriState.Empty)) && this.a.Contains(DateTime.Today))
			{
				flag = true;
			}
			string text;
			string text2;
			if (this.a == TimeFormat.TwentyFourHours)
			{
				format = global::a.a("ᒎᒱ");
				text = global::a.a("ᒙᒙ");
				text2 = global::a.a("ᒙᒙ");
			}
			else
			{
				text = currentCulture.DateTimeFormat.AMDesignator;
				text2 = currentCulture.DateTimeFormat.PMDesignator;
			}
			if (text == string.Empty)
			{
				text = global::a.a("ᒙᒙ");
			}
			if (text2 == string.Empty)
			{
				text2 = global::a.a("ᒙᒙ");
			}
			text = text.ToLower(currentCulture);
			text2 = text2.ToLower(currentCulture);
			DateTime dateTime;
			if (this.a.Count > 0)
			{
				dateTime = this.a[0].Date.Add(this.f);
			}
			else
			{
				dateTime = this.e.Date.Add(this.f);
			}
			Color a_2 = ControlPaint.Dark(this.a(this.a(ScheduleArea.TimeNavigator)), 0f);
			if (this.a(ThemedArea.TimeNavigator))
			{
				VisualStyle visualStyle = this.a(ScheduleArea.TimeNavigator);
				if (JNSW.a(visualStyle))
				{
					if (visualStyle == VisualStyle.Office2007)
					{
						a_2 = this.aM().i;
						num8 = 4;
						A_1.DrawLine(this.a(a_2), this.a.X, this.a.Y, this.a.Right - 1, this.a.Top);
					}
					else
					{
						a_2 = this.a.l;
					}
				}
			}
			do
			{
				string a_3 = global::a.a("ᒙᒙ");
				if (dateTime.TimeOfDay.Hours == 0)
				{
					a_3 = text;
				}
				else if (dateTime.TimeOfDay.Hours == 12)
				{
					a_3 = text2;
				}
				else if (dateTime.TimeOfDay.Hours == num2)
				{
					if (dateTime.TimeOfDay.Hours < 12)
					{
						a_3 = text;
					}
					else
					{
						a_3 = text2;
					}
				}
				string text3 = dateTime.ToString(format, currentCulture);
				if (this.a == Interval.SixtyMinutes)
				{
					if (a_3 == global::a.a("ᒙᒙ"))
					{
						text3 += global::a.a("ᒣ");
					}
					else
					{
						text3 += global::a.a("ᒉ");
					}
				}
				if (flag && dateTime.Hour == DateTime.Now.Hour)
				{
					int num9 = this.n * (int)this.a;
					float num10 = (float)num9 / 60f * (float)DateTime.Now.Minute + (float)num - 10f;
					if (num10 < (float)num)
					{
						num10 = (float)num;
					}
					Rectangle rect = new Rectangle(base.ClientRectangle.Left + 5, (int)num10, this.p - 10 - base.ClientRectangle.Left, 10);
					Brush brush = new LinearGradientBrush(rect, this.e, this.f, 90f);
					A_1.FillRectangle(brush, rect);
					brush.Dispose();
					Pen pen = new Pen(this.g);
					A_1.DrawLine(pen, rect.Left, rect.Bottom - 1, rect.Right - 1, rect.Bottom - 1);
					pen.Dispose();
					flag = false;
				}
				jnsa.a(StringAlignment.Far);
				Rectangle a_4 = new Rectangle(base.ClientRectangle.Left + 3, num, num5 - num4 + 1, num6);
				Brush brush2 = scheduleFormatStyle.a(this.r());
				if (brush2 != null)
				{
					jnsa.a(A_1, text3, a_4, this.a, brush2);
				}
				Point pt = new Point(base.ClientRectangle.Left + num8, num - 1);
				Point pt2 = new Point(num5 + base.ClientRectangle.Left, num - 1);
				A_1.DrawLine(this.a(a_2), pt, pt2);
				if (A_2 > 0)
				{
					A_1.DrawLine(this.a(a_2), base.ClientRectangle.Left, A_2 - 1, this.p - 5 - base.ClientRectangle.Left, A_2 - 1);
				}
				Rectangle a_5 = new Rectangle(num7 + 1, num, num5 - num7 + base.ClientRectangle.Left + 1, this.n);
				jnsa.a(StringAlignment.Center);
				if (brush2 != null)
				{
					jnsa.a(A_1, a_3, a_5, this.e, brush2);
				}
				int num11 = 0;
				for (int i = 1; i < (int)this.a; i++)
				{
					if (this.j)
					{
						if (num11 > 0)
						{
							a_5 = new Rectangle(num7 + 1, num, num5 - num7 + base.ClientRectangle.Left + 1, this.n);
							if (brush2 != null)
							{
								jnsa.a(A_1, num11.ToString(), a_5, this.e, brush2);
							}
						}
						num11 += this.f;
					}
					num += this.n;
					pt = new Point(num7 + 1, num - 1);
					pt2 = new Point(num5 + base.ClientRectangle.Left, num - 1);
					A_1.DrawLine(this.a(a_2), pt, pt2);
				}
				if (this.j)
				{
					if (num11 > 0)
					{
						a_5 = new Rectangle(num7 + 1, num, num5 - num7 + base.ClientRectangle.Left + 1, this.n);
						if (brush2 != null)
						{
							jnsa.a(A_1, num11.ToString(), a_5, this.e, brush2);
						}
					}
					num11 += this.f;
				}
				num += this.n;
				dateTime = dateTime.AddHours(1.0);
			}
			while (num <= this.i() - 1);
			jnsa.c();
			scheduleFormatStyle.c();
		}

		// Token: 0x0600021F RID: 543 RVA: 0x000171D4 File Offset: 0x000153D4
		internal Brush n(ScheduleAppointment A_1)
		{
			Color borderColor = A_1.BorderColor;
			foreach (object obj in this.FormatConditions)
			{
				ScheduleFormatCondition scheduleFormatCondition = (ScheduleFormatCondition)obj;
				if (scheduleFormatCondition.Enabled && !scheduleFormatCondition.BorderColor.IsEmpty && scheduleFormatCondition.a(A_1))
				{
					borderColor = scheduleFormatCondition.BorderColor;
				}
			}
			if (this.a != null && ((SolidBrush)this.a).Color != borderColor)
			{
				this.a.Dispose();
				this.a = null;
			}
			if (this.a == null)
			{
				this.a = new ScheduleFormatStyle
				{
					Alpha = this.j,
					BackColorAlphaMode = ((JNSM)this).BackColorAlphaMode,
					BackColor = borderColor
				}.a(Rectangle.Empty);
			}
			return this.a;
		}

		// Token: 0x06000220 RID: 544 RVA: 0x000172D0 File Offset: 0x000154D0
		internal Brush an()
		{
			if (this.b == null)
			{
				this.b = new ScheduleFormatStyle
				{
					Alpha = this.j,
					BackColorAlphaMode = ((JNSM)this).BackColorAlphaMode,
					BackColor = this.s()
				}.a(Rectangle.Empty);
			}
			return this.b;
		}

		// Token: 0x06000221 RID: 545 RVA: 0x00017328 File Offset: 0x00015528
		private void c(Graphics A_1, Rectangle A_2)
		{
			if (this.ap())
			{
				this.d(A_1, A_2);
				return;
			}
			float num = (float)base.ClientRectangle.Top;
			foreach (object obj in this.a)
			{
				JNSAY jnsay = (JNSAY)obj;
				if (jnsay.a.Left >= this.p)
				{
					Rectangle rectangle = new Rectangle(jnsay.a.Left - 4, jnsay.a.Top, 4, jnsay.a.Height);
					Rectangle rectangle2 = Rectangle.Intersect(rectangle, A_2);
					num = (float)jnsay.a.Top;
					if (!rectangle2.IsEmpty)
					{
						Brush brush = this.an();
						if (brush != null)
						{
							A_1.FillRectangle(brush, rectangle.Left, rectangle.Top, rectangle.Width, rectangle.Height);
						}
						DateTime dateTime = jnsay.a().Add(this.f);
						foreach (object obj2 in this.e)
						{
							ScheduleAppointment scheduleAppointment = (ScheduleAppointment)obj2;
							if (scheduleAppointment.StartTime.Date > jnsay.a() || dateTime.Date > jnsay.a())
							{
								break;
							}
							if (scheduleAppointment.EndTime > dateTime)
							{
								float num2 = (float)scheduleAppointment.Duration.TotalMinutes / (float)this.f;
								if (scheduleAppointment.StartTime < dateTime)
								{
									num2 -= (float)dateTime.Subtract(scheduleAppointment.StartTime).TotalMinutes / (float)this.f;
								}
								float height = num2 * (float)this.n;
								if (scheduleAppointment.StartTime > dateTime)
								{
									num += (float)scheduleAppointment.StartTime.Subtract(dateTime).TotalMinutes / (float)this.f * (float)this.n;
								}
								RectangleF rect = new RectangleF((float)rectangle.Left, num, (float)rectangle.Width, height);
								if (rect.Bottom > (float)base.Bottom)
								{
									rect.Height = (float)base.Bottom - rect.Top;
								}
								brush = this.n(scheduleAppointment);
								if (brush != null)
								{
									A_1.FillRectangle(brush, rect);
								}
								num = (float)scheduleAppointment.EndTime.TimeOfDay.Subtract(this.f).TotalMinutes / (float)this.f * (float)this.n + (float)this.g + (float)base.ClientRectangle.Top;
								dateTime = scheduleAppointment.EndTime;
							}
						}
						foreach (object obj3 in this.d)
						{
							ScheduleAppointment scheduleAppointment2 = (ScheduleAppointment)obj3;
							if (scheduleAppointment2.StartTime.Date > jnsay.a() || dateTime.Date > jnsay.a())
							{
								break;
							}
							if (scheduleAppointment2.EndTime > dateTime)
							{
								float num3 = (float)scheduleAppointment2.Duration.TotalMinutes / (float)this.f;
								if (scheduleAppointment2.StartTime < dateTime)
								{
									num3 -= (float)dateTime.Subtract(scheduleAppointment2.StartTime).TotalMinutes / (float)this.f;
								}
								float height2 = num3 * (float)this.n;
								if (scheduleAppointment2.StartTime > dateTime)
								{
									num += (float)scheduleAppointment2.StartTime.Subtract(dateTime).TotalMinutes / (float)this.f * (float)this.n;
								}
								RectangleF rect2 = new RectangleF((float)rectangle.Left, num, (float)rectangle.Width, height2);
								brush = this.n(scheduleAppointment2);
								if (brush != null)
								{
									A_1.FillRectangle(brush, rect2);
								}
								num = (float)scheduleAppointment2.EndTime.TimeOfDay.Subtract(this.f).TotalMinutes / (float)this.f * (float)this.n + (float)this.g + (float)base.ClientRectangle.Top;
								dateTime = scheduleAppointment2.EndTime;
							}
						}
					}
				}
			}
			if (this.d != null)
			{
				A_1.DrawLine(this.d, this.p - 5, this.a.Bottom, this.p - 5, base.Bottom);
			}
		}

		// Token: 0x06000222 RID: 546 RVA: 0x00017850 File Offset: 0x00015A50
		private void d(Graphics A_1, Rectangle A_2)
		{
			foreach (object obj in this.b)
			{
				ScheduleAppointmentOwner a_ = (ScheduleAppointmentOwner)obj;
				float num = (float)base.ClientRectangle.Top;
				foreach (object obj2 in this.a)
				{
					DateTime a_2 = (DateTime)obj2;
					JNSAY jnsay = this.a(a_2, a_);
					if (jnsay != null && jnsay.a.Left >= this.p)
					{
						Rectangle rectangle = new Rectangle(jnsay.a.Left - 4, jnsay.a.Top, 4, jnsay.a.Height);
						Rectangle rectangle2 = Rectangle.Intersect(rectangle, A_2);
						num = (float)jnsay.a.Top;
						if (!rectangle2.IsEmpty)
						{
							Brush brush = this.an();
							if (brush != null)
							{
								A_1.FillRectangle(brush, rectangle.Left, rectangle.Top, rectangle.Width, rectangle.Height);
							}
							DateTime dateTime = jnsay.a().Add(this.f);
							foreach (object obj3 in this.e)
							{
								ScheduleAppointment scheduleAppointment = (ScheduleAppointment)obj3;
								if ((this.ap() && !jnsay.a().a(scheduleAppointment.Owner)) || scheduleAppointment.StartTime.Date > jnsay.a() || dateTime.Date > jnsay.a())
								{
									break;
								}
								if (scheduleAppointment.EndTime > dateTime)
								{
									float num2 = (float)scheduleAppointment.Duration.TotalMinutes / (float)this.f;
									if (scheduleAppointment.StartTime < dateTime)
									{
										num2 -= (float)dateTime.Subtract(scheduleAppointment.StartTime).TotalMinutes / (float)this.f;
									}
									float height = num2 * (float)this.n;
									if (scheduleAppointment.StartTime > dateTime)
									{
										num += (float)scheduleAppointment.StartTime.Subtract(dateTime).TotalMinutes / (float)this.f * (float)this.n;
									}
									RectangleF rect = new RectangleF((float)rectangle.Left, num, (float)rectangle.Width, height);
									brush = this.n(scheduleAppointment);
									if (brush != null)
									{
										A_1.FillRectangle(brush, rect);
									}
									num = (float)scheduleAppointment.EndTime.TimeOfDay.Subtract(this.f).TotalMinutes / (float)this.f * (float)this.n + (float)this.g + (float)base.ClientRectangle.Top;
									dateTime = scheduleAppointment.EndTime;
								}
							}
							JNSF jnsf = this.a.a(a_2, a_);
							ArrayList arrayList;
							if (jnsf != null)
							{
								arrayList = jnsf.a();
							}
							else
							{
								arrayList = new ArrayList();
							}
							foreach (object obj4 in arrayList)
							{
								ScheduleAppointment scheduleAppointment2 = (ScheduleAppointment)obj4;
								if ((this.ap() && !jnsay.a().a(scheduleAppointment2.Owner)) || scheduleAppointment2.StartTime.Date > jnsay.a() || dateTime.Date > jnsay.a())
								{
									break;
								}
								if (scheduleAppointment2.EndTime > dateTime)
								{
									float num3 = (float)scheduleAppointment2.Duration.TotalMinutes / (float)this.f;
									if (scheduleAppointment2.StartTime < dateTime)
									{
										num3 -= (float)dateTime.Subtract(scheduleAppointment2.StartTime).TotalMinutes / (float)this.f;
									}
									float height2 = num3 * (float)this.n;
									if (scheduleAppointment2.StartTime > dateTime)
									{
										num += (float)scheduleAppointment2.StartTime.Subtract(dateTime).TotalMinutes / (float)this.f * (float)this.n;
									}
									RectangleF rect2 = new RectangleF((float)rectangle.Left, num, (float)rectangle.Width, height2);
									if (rect2.Bottom > (float)base.Bottom)
									{
										rect2.Height = (float)base.Bottom - rect2.Top;
									}
									brush = this.n(scheduleAppointment2);
									if (brush != null)
									{
										A_1.FillRectangle(brush, rect2);
									}
									num = (float)scheduleAppointment2.EndTime.TimeOfDay.Subtract(this.f).TotalMinutes / (float)this.f * (float)this.n + (float)this.g + (float)base.ClientRectangle.Top;
									dateTime = scheduleAppointment2.EndTime;
								}
							}
						}
					}
				}
			}
			if (this.d != null)
			{
				A_1.DrawLine(this.d, this.p - 5, this.a.Bottom, this.p - 5, base.Bottom);
			}
		}

		// Token: 0x06000223 RID: 547 RVA: 0x00017E3C File Offset: 0x0001603C
		private JNSBC d(int A_1, int A_2)
		{
			foreach (object obj in this.a)
			{
				JNSBC jnsbc = (JNSBC)obj;
				if (jnsbc.a.Contains(A_1, A_2))
				{
					return jnsbc;
				}
			}
			return null;
		}

		// Token: 0x06000224 RID: 548 RVA: 0x00017EA4 File Offset: 0x000160A4
		internal new void a(Graphics A_1, Rectangle A_2, bool A_3, bool A_4, bool A_5)
		{
			Bitmap bitmap = JNSW.a(JNSAQ.c());
			Bitmap bitmap2 = JNSW.a(JNSAQ.g());
			if (this.a == null)
			{
				this.a = new JNSV(base.VisualStyle, base.Office2007ColorScheme, base.Office2007CustomColor);
			}
			VisualStyle visualStyle = this.a(ScheduleArea.Headers);
			if (visualStyle == VisualStyle.Office2007)
			{
				if (A_3)
				{
					this.aM().a(A_1, A_2, A_5, A_4, (BorderFlags)9);
				}
				else
				{
					this.aM().a(A_1, A_2, A_5, A_4, (BorderFlags)12);
				}
			}
			else
			{
				this.a.a(A_1, A_2, A_5, A_4, visualStyle, BorderFlags.Bottom, false);
			}
			if (A_3 && bitmap != null)
			{
				this.a.a(A_1, bitmap, A_2, this.aI());
				return;
			}
			if (bitmap2 != null)
			{
				this.a.a(A_1, bitmap2, A_2, this.aI());
			}
		}

		// Token: 0x06000225 RID: 549 RVA: 0x00017F6E File Offset: 0x0001616E
		internal bool ao()
		{
			return this.L;
		}

		// Token: 0x06000226 RID: 550 RVA: 0x00017F76 File Offset: 0x00016176
		internal void d(bool A_1)
		{
			if (this.L != A_1)
			{
				this.L = A_1;
				base.Invalidate(true);
				base.k();
			}
		}

		// Token: 0x06000227 RID: 551 RVA: 0x00017F95 File Offset: 0x00016195
		internal bool ap()
		{
			return this.aa && this.b.Count > 0;
		}

		// Token: 0x06000228 RID: 552 RVA: 0x00017FB0 File Offset: 0x000161B0
		private new void a(Graphics A_1, bool A_2)
		{
			Rectangle rectangle = new Rectangle(base.ClientRectangle.Left, base.ClientRectangle.Top, base.ClientRectangle.Width, this.n);
			if ((this.a & OwnerDrawnArea.OwnerHeader) != OwnerDrawnArea.None)
			{
				DrawScheduleAreaEventArgs drawScheduleAreaEventArgs = new DrawScheduleAreaEventArgs(A_1, this, OwnerDrawnArea.OwnerHeader, rectangle, null);
				this.a(drawScheduleAreaEventArgs);
				if (drawScheduleAreaEventArgs.Handled)
				{
					return;
				}
			}
			JNSA jnsa = new JNSA(!this.UseCompatibleTextRendering);
			jnsa.a(StringAlignment.Near);
			jnsa.a(false);
			jnsa.b(StringAlignment.Center);
			jnsa.a(StringTrimming.EllipsisCharacter);
			ScheduleFormatStyle scheduleFormatStyle = new ScheduleFormatStyle(this.i);
			string text = global::a.a("");
			Rectangle empty = Rectangle.Empty;
			int num = -1;
			if (this.CurrentOwner != null)
			{
				text = this.b.Text;
				num = this.b.ImageIndex;
			}
			rectangle = this.a(A_1, this.Date, rectangle, scheduleFormatStyle, false, false);
			Rectangle a_ = rectangle;
			Rectangle rectangle2 = rectangle;
			a_.X += 5;
			rectangle2.X += 5;
			int num2 = (int)jnsa.a(A_1, text + global::a.a("ᒉ"), this.a(scheduleFormatStyle), 0).Width + 1;
			Image image = null;
			if (num >= 0)
			{
				try
				{
					ImageList imageList = this.ar();
					if (imageList != null && num < imageList.Images.Count)
					{
						image = imageList.Images[num];
					}
				}
				catch
				{
				}
			}
			if (image != null)
			{
				rectangle2.Width = image.Width;
				int num3 = (rectangle2.Height - image.Height) / 2;
				if (num3 < 0)
				{
					num3 = 0;
				}
				rectangle2.Y += num3;
				A_1.DrawImageUnscaled(image, rectangle2.Left, rectangle2.Top);
				a_.X = rectangle2.Left + image.Width + 5;
				a_.Width -= rectangle2.Left + image.Width + 5;
			}
			if (text.Length > 0)
			{
				jnsa.a(A_1, text, a_, this.a(scheduleFormatStyle), scheduleFormatStyle.a(this.r()));
			}
			num2 += a_.X;
			if (this.ae)
			{
				empty = new Rectangle(num2 + 2, base.ClientRectangle.Top + this.n / 2 + 2, this.n - 4, this.n - 4);
				this.a.a(A_1, empty);
			}
			this.c = new Rectangle(base.ClientRectangle.Left, base.ClientRectangle.Top, num2 + this.n + 7, this.n);
			jnsa.c();
			scheduleFormatStyle.c();
		}

		// Token: 0x06000229 RID: 553 RVA: 0x0001828C File Offset: 0x0001648C
		private new Rectangle a(Graphics A_1, DateTime A_2, Rectangle A_3, ScheduleFormatStyle A_4, bool A_5, bool A_6)
		{
			if (A_3.Right > base.ClientRectangle.Right && !this.g)
			{
				A_3.Width -= A_3.Right - base.ClientRectangle.Right;
			}
			if (A_3.Width <= 0)
			{
				return A_3;
			}
			bool flag = false;
			if (A_6 && A_2 == DateTime.Now.Date && (this.d == TriState.True || (base.e() && this.d == TriState.Empty)))
			{
				flag = true;
			}
			VisualStyle visualStyle = this.a(ScheduleArea.Headers);
			if (visualStyle == VisualStyle.Office2007)
			{
				A_3 = this.aM().a(A_1, A_3, flag, A_5, this.a(A_3, visualStyle));
				return A_3;
			}
			if (!this.a(ThemedArea.Headers))
			{
				if (this.a == Appearance.Flat)
				{
					A_3.Inflate(1, 1);
					if (A_3.Left <= base.ClientRectangle.Left)
					{
						A_3.X++;
						A_3.Width--;
					}
					if (A_3.Right >= base.ClientRectangle.Right)
					{
						A_3.Width--;
					}
				}
				Brush a_ = A_4.a(A_3);
				Color a_2 = A_4.BackColor;
				if (base.e() && !A_4.BackColorGradient.IsEmpty)
				{
					a_2 = A_4.BackColorGradient;
				}
				this.a.a(A_1, A_3, A_5, false, this.a, a_2, a_);
				if (flag)
				{
					Rectangle rect = A_3;
					rect.Inflate(-1, -1);
					if (rect.Width <= 0 || rect.Height <= 0)
					{
						return A_3;
					}
					Brush brush = new LinearGradientBrush(rect, this.e, this.f, 90f);
					A_1.FillRectangle(brush, rect);
					brush.Dispose();
					Pen pen = new Pen(this.g);
					A_1.DrawLine(pen, rect.Left, rect.Bottom, rect.Right - 1, rect.Bottom);
					pen.Dispose();
				}
				if (this.a == Appearance.Flat)
				{
					A_3.X++;
					A_3.Y++;
					A_3.Width -= 2;
					A_3.Height -= 2;
				}
			}
			else
			{
				this.aL();
				BorderFlags a_3 = this.a(A_3, visualStyle);
				if (A_6 && this.a == ScheduleView.WeekView && this.h(A_2))
				{
					this.a.a(A_1, A_3, A_5, true, visualStyle, a_3, flag);
				}
				else
				{
					A_3 = this.a.a(A_1, A_3, A_5, false, visualStyle, a_3, flag);
				}
			}
			return A_3;
		}

		// Token: 0x0600022A RID: 554 RVA: 0x00018540 File Offset: 0x00016740
		internal new void a(Graphics A_1, JNSBC A_2, bool A_3)
		{
			bool flag = false;
			if (A_1 == null)
			{
				A_1 = base.CreateGraphics();
				flag = true;
			}
			ScheduleFormatStyle scheduleFormatStyle = new ScheduleFormatStyle(this.i);
			Rectangle rectangle = new Rectangle(0, 0, A_2.a.Height, A_2.a.Width);
			if (rectangle.Width <= 0 || rectangle.Height <= 0)
			{
				return;
			}
			Bitmap bitmap = new Bitmap(rectangle.Width, rectangle.Height);
			Graphics graphics = Graphics.FromImage(bitmap);
			BorderFlags borderFlags = (BorderFlags)13;
			if (base.i() == BorderStyle.None)
			{
				borderFlags |= BorderFlags.Top;
			}
			if (base.VisualStyle == VisualStyle.Office2007)
			{
				this.aM().a(graphics, rectangle, false, A_2.a(), borderFlags);
			}
			else
			{
				this.a(graphics, A_2.a(), rectangle, scheduleFormatStyle, A_2.a(), false);
			}
			if (A_3)
			{
				JNSA jnsa = new JNSA(false);
				jnsa.a(StringAlignment.Center);
				jnsa.b(StringAlignment.Center);
				if (A_2.a() != null && A_2.a().Length > 0)
				{
					jnsa.a(graphics, A_2.a(), rectangle, this.a(scheduleFormatStyle), scheduleFormatStyle.a(this.r()));
				}
			}
			bitmap.RotateFlip(RotateFlipType.Rotate270FlipNone);
			A_1.DrawImageUnscaled(bitmap, A_2.a.X, A_2.a.Y);
			bitmap.Dispose();
			graphics.Dispose();
			scheduleFormatStyle.c();
			if (flag)
			{
				A_1.Dispose();
				A_1 = null;
			}
		}

		// Token: 0x0600022B RID: 555 RVA: 0x0001869C File Offset: 0x0001689C
		internal new void a(Graphics A_1, JNSBC A_2, Rectangle A_3)
		{
			bool flag = false;
			if (A_1 == null)
			{
				A_1 = base.CreateGraphics();
				flag = true;
			}
			ScheduleFormatStyle scheduleFormatStyle = new ScheduleFormatStyle(this.i);
			if (scheduleFormatStyle.ForeColor.IsEmpty)
			{
				scheduleFormatStyle.ForeColor = this.aM().v;
			}
			this.a(A_1, A_2, A_2.a(), A_3, this.a(scheduleFormatStyle), scheduleFormatStyle);
			scheduleFormatStyle.c();
			if (flag)
			{
				A_1.Dispose();
				A_1 = null;
			}
		}

		// Token: 0x0600022C RID: 556 RVA: 0x00018710 File Offset: 0x00016910
		internal new void a(Graphics A_1, JNSBC A_2, bool A_3, Rectangle A_4, bool A_5)
		{
			bool flag = false;
			if (A_1 == null)
			{
				A_1 = base.CreateGraphics();
				flag = true;
			}
			ScheduleFormatStyle scheduleFormatStyle = new ScheduleFormatStyle(this.i);
			A_4 = this.a(A_1, A_2.a(), A_4, scheduleFormatStyle, A_3, A_5);
			if (A_4.Width <= 0 || A_4.Height <= 0)
			{
				return;
			}
			this.a(A_1, A_2, A_2.a(), A_4, this.a(scheduleFormatStyle), scheduleFormatStyle);
			scheduleFormatStyle.c();
			if (flag)
			{
				A_1.Dispose();
				A_1 = null;
			}
		}

		// Token: 0x0600022D RID: 557 RVA: 0x0001878C File Offset: 0x0001698C
		private new void a(Graphics A_1, JNSBC A_2, string A_3, Rectangle A_4, Font A_5, ScheduleFormatStyle A_6)
		{
			JNSA jnsa = new JNSA(!this.UseCompatibleTextRendering);
			jnsa.a(StringAlignment.Center);
			jnsa.b(StringAlignment.Center);
			jnsa.a(StringTrimming.EllipsisCharacter);
			if (base.VisualStyle != VisualStyle.Office2007 && this.a == ScheduleView.WeekView && this.h(A_2.a()))
			{
				this.a(A_1, A_4, null, A_3, jnsa);
			}
			else
			{
				Image image = null;
				if (A_2.a() >= 0)
				{
					try
					{
						ImageList imageList = this.ar();
						if (imageList != null && A_2.a() < imageList.Images.Count)
						{
							image = imageList.Images[A_2.a()];
						}
					}
					catch
					{
					}
				}
				if (image != null)
				{
					int num = (int)jnsa.a(A_1, A_3, A_5, 0).Width + 2;
					Rectangle rect = A_4;
					rect.Width = image.Width;
					int num2 = A_4.Left + (A_4.Width - num) / 2 - 6;
					if (num2 < A_4.Left + 4)
					{
						rect.X += 4;
					}
					else
					{
						rect.X = num2;
					}
					rect.Y += (A_4.Height - image.Height) / 2 + 1;
					A_1.DrawImageUnscaled(image, rect);
					A_4.Width = A_4.Right - rect.Right;
					A_4.X = rect.Right + 2;
					jnsa.a(StringAlignment.Near);
				}
				if (A_3 != null && A_3.Length > 0)
				{
					jnsa.a(A_1, A_3, A_4, A_5, A_6.a(this.r()));
				}
			}
			jnsa.c();
		}

		// Token: 0x0600022E RID: 558 RVA: 0x0001892C File Offset: 0x00016B2C
		private new BorderFlags a(Rectangle A_1, VisualStyle A_2)
		{
			BorderFlags borderFlags = BorderFlags.None;
			if (A_2 == VisualStyle.Office2007)
			{
				if (this.a == ScheduleView.DayView)
				{
					borderFlags |= (BorderFlags)13;
				}
				else if (this.a == ScheduleView.MonthView)
				{
					borderFlags |= (BorderFlags)12;
					if (A_1.X <= base.ClientRectangle.Left + this.n && A_1.X > base.ClientRectangle.Left + 1)
					{
						borderFlags |= BorderFlags.Left;
					}
					if (A_1.Y > base.ClientRectangle.Top + 1)
					{
						borderFlags |= BorderFlags.Top;
					}
				}
				else
				{
					borderFlags |= (BorderFlags)12;
				}
				if (base.i() == BorderStyle.None)
				{
					borderFlags |= BorderFlags.Top;
				}
				return borderFlags;
			}
			if (JNSW.a(A_2))
			{
				if (A_1.Top > base.ClientRectangle.Top)
				{
					borderFlags |= BorderFlags.Top;
				}
				if (this.a == ScheduleView.DayView)
				{
					if (A_1.Left > this.p)
					{
						borderFlags |= BorderFlags.Left;
					}
				}
				else if (A_1.Left > base.ClientRectangle.Left)
				{
					borderFlags |= BorderFlags.Left;
				}
				if (A_1.Right < base.ClientRectangle.Right - this.b)
				{
					borderFlags |= BorderFlags.Right;
				}
				borderFlags |= BorderFlags.Bottom;
			}
			return borderFlags;
		}

		// Token: 0x0600022F RID: 559 RVA: 0x00018A54 File Offset: 0x00016C54
		private void d(JNSBC A_1)
		{
			if (A_1 != this.e)
			{
				if (this.e != null)
				{
					this.e.a(false);
					this.a(null, this.e, this.e.a(), this.e.a, true);
				}
				this.e = A_1;
				if (A_1 != null)
				{
					this.e.a(true);
					this.a(null, this.e, this.e.a(), this.e.a, true);
				}
			}
		}

		// Token: 0x06000230 RID: 560 RVA: 0x00018ADC File Offset: 0x00016CDC
		private void j(Graphics A_1)
		{
			foreach (object obj in this.a)
			{
				JNSBC jnsbc = (JNSBC)obj;
				DrawScheduleAreaEventArgs drawScheduleAreaEventArgs = new DrawScheduleAreaEventArgs(A_1, this, OwnerDrawnArea.DateHeader, jnsbc.a, jnsbc);
				this.a(drawScheduleAreaEventArgs);
				if (!drawScheduleAreaEventArgs.Handled)
				{
					if (base.VisualStyle == VisualStyle.Office2007 && this.a == ScheduleView.MonthView)
					{
						this.a(A_1, jnsbc, jnsbc.a);
					}
					else
					{
						this.a(A_1, jnsbc, false, jnsbc.a, true);
					}
				}
			}
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x06000231 RID: 561 RVA: 0x00018B80 File Offset: 0x00016D80
		// (set) Token: 0x06000232 RID: 562 RVA: 0x00018B88 File Offset: 0x00016D88
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public ScheduleAppointmentOwner CurrentOwner
		{
			get
			{
				return this.b;
			}
			set
			{
				if (this.b != value)
				{
					if (this.ap())
					{
						if (value == null)
						{
							throw new InvalidOperationException(global::a.a("ᒽᓑᓎᒉᓌᓞᓛᓛᓎᓗᓝᒉᓘᓠᓗᓎᓛᒉᓌᓊᓗᒉᓗᓘᓝᒉᓋᓎᒉᓗᓞᓕᓕᒉᓒᓗᒉᓖᓞᓕᓝᓒᒉᓘᓠᓗᓎᓛᒉᓖᓘᓍᓎ"));
						}
						if (!this.a.Contains(value))
						{
							throw new InvalidOperationException(global::a.a("ᒽᓑᓎᒉᓌᓞᓛᓛᓎᓗᓝᒉᓘᓠᓗᓎᓛᒉᓖᓞᓜᓝᒉᓋᓎᓕᓘᓗᓐᒉᓝᓘᒉᓝᓑᓎᒉᓌᓘᓗᓝᓛᓘᓕ"));
						}
					}
					else if (value != null && !value.Visible)
					{
						throw new InvalidOperationException(global::a.a("ᒽᓑᓎᒉᓌᓞᓛᓛᓎᓗᓝᒉᓘᓠᓗᓎᓛᒉᓖᓞᓜᓝᒉᓋᓎᒉᓟᓒᓜᓒᓋᓕᓎ"));
					}
					this.b = value;
					if (!this.c)
					{
						this.a.Clear();
					}
					this.h(false);
					this.OnCurrentOwnerChanged(EventArgs.Empty);
				}
			}
		}

		// Token: 0x06000233 RID: 563 RVA: 0x00018C24 File Offset: 0x00016E24
		internal bool aq()
		{
			int index = this.CurrentOwner.Index;
			for (int i = index + 1; i < this.Owners.Count; i++)
			{
				ScheduleAppointmentOwner scheduleAppointmentOwner = this.a[i];
				if (scheduleAppointmentOwner.Visible)
				{
					this.CurrentOwner = scheduleAppointmentOwner;
					return true;
				}
			}
			for (int j = index - 1; j >= 0; j--)
			{
				ScheduleAppointmentOwner scheduleAppointmentOwner2 = this.a[j];
				if (scheduleAppointmentOwner2.Visible)
				{
					this.CurrentOwner = scheduleAppointmentOwner2;
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000234 RID: 564 RVA: 0x00018CA4 File Offset: 0x00016EA4
		internal new ScheduleFormatStyle a(JNSBC A_1, ScheduleFormatStyle A_2, ScheduleFormatStyle A_3, ScheduleFormatStyle A_4, ScheduleFormatStyle A_5)
		{
			A_1.a();
			bool flag = A_1.c();
			bool flag2 = false;
			if (this.HourEvenOdd != HourEvenOdd.None)
			{
				if (this.HourEvenOdd == HourEvenOdd.Interval)
				{
					if (A_1.c() % 2 != 0)
					{
						flag2 = true;
					}
				}
				else if (A_1.a().Hour % 2 != 0)
				{
					flag2 = true;
				}
			}
			ScheduleFormatStyle result;
			if (flag2)
			{
				if (flag)
				{
					result = A_5;
				}
				else
				{
					result = A_3;
				}
			}
			else if (flag)
			{
				result = A_4;
			}
			else
			{
				result = A_2;
			}
			ScheduleFormatStyle scheduleFormatStyle = null;
			if (A_1.a().a() != null && A_1.a().a().Count > 0)
			{
				if (flag2)
				{
					scheduleFormatStyle = A_1.a().a().a(A_1.a().TimeOfDay, flag2, A_5);
				}
				else
				{
					scheduleFormatStyle = A_1.a().a().a(A_1.a().TimeOfDay, flag2, A_4);
				}
			}
			if (scheduleFormatStyle == null)
			{
				return result;
			}
			return scheduleFormatStyle;
		}

		// Token: 0x06000235 RID: 565 RVA: 0x00018D84 File Offset: 0x00016F84
		private bool g(DateTime A_1)
		{
			DateTime t = A_1.AddMinutes((double)this.f);
			return (!(this.SelectedDays.End.Date > this.SelectedDays.Start.Date) || !(this.SelectedDays.Start.TimeOfDay == TimeSpan.Zero) || !(this.SelectedDays.End.TimeOfDay == TimeSpan.Zero) || !this.r) && ((this.a.Start <= A_1 && this.a.End > A_1) || (this.a.End >= t && this.a.Start < t));
		}

		// Token: 0x06000236 RID: 566 RVA: 0x00018E78 File Offset: 0x00017078
		private new void a(Graphics A_1, JNSBC A_2, Pen A_3, Pen A_4, ScheduleFormatStyle A_5, ScheduleFormatStyle A_6, ScheduleFormatStyle A_7, ScheduleFormatStyle A_8)
		{
			ScheduleAppointmentOwner scheduleAppointmentOwner = A_2.a();
			ScheduleFormatStyle scheduleFormatStyle = this.a(A_2, A_5, A_6, A_7, A_8);
			if (this.a.Count == 0 && (!this.ap() || scheduleAppointmentOwner == this.CurrentOwner) && this.g(A_2.a()))
			{
				if (!base.ContainsFocus && this.a != HideSelection.Highlight)
				{
					if (this.a == HideSelection.HighlightInactive)
					{
						scheduleFormatStyle = scheduleFormatStyle.a(this.g);
					}
				}
				else
				{
					scheduleFormatStyle = scheduleFormatStyle.a(this.f);
				}
			}
			Brush brush = scheduleFormatStyle.a(A_2.a);
			if (brush != null)
			{
				A_1.FillRectangle(brush, A_2.a);
			}
			scheduleFormatStyle.c();
			Rectangle rectangle = A_2.a;
			TimeSpan timeSpan = new TimeSpan(A_2.a().Hour, A_2.a().Minute + this.f, 0);
			if ((double)((int)timeSpan.TotalHours) == timeSpan.TotalHours)
			{
				A_1.DrawLine(A_3, rectangle.Left + 1, rectangle.Bottom - 1, rectangle.Right, rectangle.Bottom - 1);
				return;
			}
			A_1.DrawLine(A_4, rectangle.Left + 1, rectangle.Bottom - 1, rectangle.Right, rectangle.Bottom - 1);
		}

		// Token: 0x06000237 RID: 567 RVA: 0x00018FBC File Offset: 0x000171BC
		private void e(Graphics A_1, Rectangle A_2)
		{
			long ticks = DateTime.Now.Ticks;
			Pen pen = this.ak();
			Pen a_ = this.al();
			ScheduleFormatStyle scheduleFormatStyle = new ScheduleFormatStyle(this.a);
			ScheduleFormatStyle scheduleFormatStyle2 = scheduleFormatStyle.a(this.e);
			ScheduleFormatStyle scheduleFormatStyle3 = scheduleFormatStyle.a(this.l);
			ScheduleFormatStyle scheduleFormatStyle4 = scheduleFormatStyle3.a(this.m);
			foreach (object obj in this.a)
			{
				JNSAY jnsay = (JNSAY)obj;
				int num = this.g + base.ClientRectangle.Top;
				for (int i = this.d.c(); i < jnsay.a().Count; i++)
				{
					JNSBC jnsbc = jnsay.a().a(i);
					Rectangle rectangle = jnsbc.a;
					if (!Rectangle.Intersect(A_2, rectangle).IsEmpty)
					{
						DrawScheduleAreaEventArgs drawScheduleAreaEventArgs = new DrawScheduleAreaEventArgs(A_1, this, OwnerDrawnArea.DayViewRow, jnsbc.a, jnsbc);
						this.a(drawScheduleAreaEventArgs);
						if (!drawScheduleAreaEventArgs.Handled)
						{
							this.a(A_1, jnsbc, pen, a_, scheduleFormatStyle, scheduleFormatStyle2, scheduleFormatStyle3, scheduleFormatStyle4);
							num += this.n;
							if (num >= base.ClientRectangle.Bottom)
							{
								break;
							}
						}
					}
				}
				if (base.VisualStyle == VisualStyle.Office2007)
				{
					if (jnsay.a() == DateTime.Today && this.d != TriState.False)
					{
						using (Pen pen2 = new Pen(this.aM().p))
						{
							A_1.DrawLine(pen2, jnsay.a.Left, jnsay.a.Top, jnsay.a.Left, jnsay.a.Bottom);
							A_1.DrawLine(pen2, jnsay.a.Right - 1, jnsay.a.Top, jnsay.a.Right - 1, jnsay.a.Bottom);
							A_1.DrawLine(pen2, jnsay.a.Left, jnsay.a.Bottom - 1, jnsay.a.Right - 1, jnsay.a.Bottom - 1);
							A_1.DrawLine(pen2, jnsay.a.Left, jnsay.a.Top, jnsay.a.Right - 1, jnsay.a.Top);
							continue;
						}
					}
					using (Pen pen3 = new Pen(this.aM().j))
					{
						A_1.DrawLine(pen3, jnsay.a.Left, jnsay.a.Top, jnsay.a.Left, jnsay.a.Bottom);
						A_1.DrawLine(pen3, jnsay.a.Right - 1, jnsay.a.Top, jnsay.a.Right - 1, jnsay.a.Bottom);
						A_1.DrawLine(pen3, jnsay.a.Left, jnsay.a.Bottom - 1, jnsay.a.Right - 1, jnsay.a.Bottom - 1);
						A_1.DrawLine(pen3, jnsay.a.Left, jnsay.a.Top, jnsay.a.Right - 1, jnsay.a.Top);
						continue;
					}
				}
				A_1.DrawLine(pen, jnsay.a.Left, jnsay.a.Top, jnsay.a.Left, jnsay.a.Bottom);
				A_1.DrawLine(pen, jnsay.a.Right, jnsay.a.Top, jnsay.a.Right, jnsay.a.Bottom);
			}
			scheduleFormatStyle4.c();
			scheduleFormatStyle3.c();
			scheduleFormatStyle2.c();
			scheduleFormatStyle.c();
		}

		// Token: 0x06000238 RID: 568 RVA: 0x00019440 File Offset: 0x00017640
		private bool h(DateTime A_1)
		{
			return A_1 >= this.a.Start.Date && A_1 < this.a.End;
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x06000239 RID: 569 RVA: 0x0001947E File Offset: 0x0001767E
		// (set) Token: 0x0600023A RID: 570 RVA: 0x00019486 File Offset: 0x00017686
		[DefaultValue(ClockStyle.Enhanced)]
		[Category("Appointments")]
		[Description("Indicates the style applied to the clocks in the ScheduleAppointment objects.")]
		public ClockStyle ClockStyle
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
					base.Invalidate(true);
				}
			}
		}

		// Token: 0x0600023B RID: 571 RVA: 0x000194A0 File Offset: 0x000176A0
		private new void a(Graphics A_1, JNSAY A_2, Rectangle A_3)
		{
			Pen pen = null;
			bool flag = false;
			ScheduleFormatStyle scheduleFormatStyle = new ScheduleFormatStyle(this.b);
			if (base.VisualStyle != VisualStyle.Office2007)
			{
				pen = this.ak();
			}
			else
			{
				flag = true;
				if (this.h(A_2.a()))
				{
					if (!base.ContainsFocus && this.a != HideSelection.Highlight)
					{
						if (this.a == HideSelection.HighlightInactive)
						{
							scheduleFormatStyle = scheduleFormatStyle.a(this.g);
						}
					}
					else
					{
						scheduleFormatStyle = scheduleFormatStyle.a(this.f);
						scheduleFormatStyle.Blend = 0.9f;
					}
				}
			}
			if (A_2.a() != null)
			{
				scheduleFormatStyle = scheduleFormatStyle.a(A_2.a());
			}
			Brush brush = scheduleFormatStyle.a(A_3);
			if (brush != null)
			{
				A_1.FillRectangle(brush, A_3);
			}
			if (base.VisualStyle == VisualStyle.Office2007)
			{
				if (A_2.a() == DateTime.Today)
				{
					if (this.d == TriState.True || (base.e() && this.HighlightCurrentTime == TriState.Empty))
					{
						pen = new Pen(this.aM().p);
						A_1.DrawLine(pen, A_3.X, A_3.Top, A_3.X, A_3.Bottom - 1);
					}
					else
					{
						pen = new Pen(this.aM().i);
					}
				}
				else
				{
					pen = new Pen(this.aM().i);
				}
			}
			if (A_3.Right - 1 == base.ClientRectangle.Right && base.o() != null && base.o().Visible)
			{
				A_1.DrawLine(pen, A_3.Right - 2, A_3.Top, A_3.Right - 2, A_3.Bottom - 1);
			}
			else
			{
				A_1.DrawLine(pen, A_3.Right - 1, A_3.Top, A_3.Right - 1, A_3.Bottom - 1);
			}
			A_1.DrawLine(pen, A_3.Left, A_3.Bottom - 1, A_3.Right, A_3.Bottom - 1);
			scheduleFormatStyle.c();
			if (flag)
			{
				pen.Dispose();
			}
		}

		// Token: 0x0600023C RID: 572 RVA: 0x00019694 File Offset: 0x00017894
		private new void a(Graphics A_1, JNSAY A_2, Brush A_3, Rectangle A_4)
		{
			bool flag = false;
			Pen pen;
			if (base.VisualStyle != VisualStyle.Office2007)
			{
				pen = this.ak();
			}
			else
			{
				flag = true;
				if (A_2.a() == DateTime.Today)
				{
					if (this.d == TriState.True || (base.e() && this.HighlightCurrentTime == TriState.Empty))
					{
						pen = new Pen(this.aM().p);
						A_1.DrawLine(pen, A_4.X - 1, A_4.Y + this.n, A_4.X - 1, A_4.Bottom - 1);
					}
					else
					{
						pen = new Pen(this.aM().i);
					}
				}
				else
				{
					pen = new Pen(this.aM().i);
				}
			}
			if (A_3 != null)
			{
				A_1.FillRectangle(A_3, A_4);
			}
			if (A_4.Right - 1 == base.ClientRectangle.Right && base.o() != null && base.o().Visible)
			{
				A_1.DrawLine(pen, A_4.Right - 2, A_4.Top, A_4.Right - 2, A_4.Bottom - 1);
			}
			else
			{
				A_1.DrawLine(pen, A_4.Right - 1, A_4.Top, A_4.Right - 1, A_4.Bottom - 1);
			}
			A_1.DrawLine(pen, A_4.Left, A_4.Bottom - 1, A_4.Right - 1, A_4.Bottom - 1);
			if (A_2.a() == DateTime.Today && base.VisualStyle != VisualStyle.Office2007 && (this.d == TriState.True || (base.e() && this.HighlightCurrentTime == TriState.Empty)))
			{
				Rectangle rect = A_4;
				rect.Height = this.n;
				rect.Inflate(-1, -1);
				rect.Width--;
				Brush brush = new LinearGradientBrush(rect, this.e, this.f, 90f);
				A_1.FillRectangle(brush, rect);
				brush.Dispose();
				Pen pen2 = new Pen(this.g);
				A_1.DrawLine(pen2, rect.Left, rect.Bottom - 1, rect.Right - 1, rect.Bottom - 1);
				pen2.Dispose();
			}
			if (flag)
			{
				pen.Dispose();
			}
		}

		// Token: 0x0600023D RID: 573 RVA: 0x000198E0 File Offset: 0x00017AE0
		private void f(Graphics A_1, Rectangle A_2)
		{
			try
			{
				JNSA jnsa = new JNSA(!this.UseCompatibleTextRendering);
				jnsa.a(StringAlignment.Far);
				jnsa.b(StringAlignment.Near);
				if (base.o() != null && base.o().Visible)
				{
					bool flag = false;
					Pen pen;
					if (base.VisualStyle != VisualStyle.Office2007)
					{
						pen = this.ak();
					}
					else
					{
						flag = true;
						pen = new Pen(this.aM().i);
					}
					A_1.DrawLine(pen, base.ClientRectangle.Right - 1, base.ClientRectangle.Top, base.ClientRectangle.Right - 1, base.ClientRectangle.Bottom - 1);
					if (flag)
					{
						pen.Dispose();
					}
				}
				foreach (object obj in this.a)
				{
					JNSAY jnsay = (JNSAY)obj;
					Rectangle rectangle = jnsay.a;
					if (!Rectangle.Intersect(A_2, rectangle).IsEmpty)
					{
						DrawScheduleAreaEventArgs drawScheduleAreaEventArgs = new DrawScheduleAreaEventArgs(A_1, this, OwnerDrawnArea.MonthViewDay, rectangle, jnsay);
						this.a(drawScheduleAreaEventArgs);
						if (!drawScheduleAreaEventArgs.Handled)
						{
							ScheduleFormatStyle scheduleFormatStyle = new ScheduleFormatStyle(this.c);
							if (jnsay.a().Month % 2 == 0)
							{
								scheduleFormatStyle = scheduleFormatStyle.a(this.d);
							}
							if (jnsay.a() != null)
							{
								scheduleFormatStyle = scheduleFormatStyle.a(jnsay.a());
							}
							if (base.VisualStyle == VisualStyle.Office2007)
							{
								if (this.h(jnsay.a()))
								{
									if (!base.ContainsFocus && this.a != HideSelection.Highlight)
									{
										if (this.a == HideSelection.HighlightInactive)
										{
											scheduleFormatStyle = scheduleFormatStyle.a(this.g);
										}
									}
									else
									{
										scheduleFormatStyle = scheduleFormatStyle.a(this.f);
										scheduleFormatStyle.Blend = 0.9f;
									}
								}
								if (scheduleFormatStyle.BackColor.IsEmpty)
								{
									scheduleFormatStyle.BackColor = this.s();
								}
							}
							Brush brush = scheduleFormatStyle.a(rectangle);
							this.a(A_1, jnsay, brush, rectangle);
							Rectangle rectangle2 = rectangle;
							if (jnsay.a != null)
							{
								this.a(A_1, jnsay.a, jnsay.a.a(), jnsay.a.a, base.VisualStyle == VisualStyle.Office2007);
								jnsa.b(StringAlignment.Center);
								jnsa.a(StringAlignment.Near);
								rectangle2 = jnsay.a.a;
							}
							if (this.h(jnsay.a()) && jnsay.a == null)
							{
								Rectangle a_ = rectangle2;
								a_.Height = this.n;
								a_.Inflate(-1, -1);
								a_.Width--;
								this.a(A_1, a_, jnsay, jnsay.a(), jnsa);
							}
							else
							{
								rectangle2.Inflate(-1, -1);
								rectangle2.Width--;
								if (jnsay.f())
								{
									jnsa.a(A_1, jnsay.a(), rectangle2, scheduleFormatStyle.a(this.MonthFont), scheduleFormatStyle.a(this.r()));
								}
								else
								{
									if (base.f() == null)
									{
										brush = new SolidBrush(SystemColors.GrayText);
									}
									else
									{
										brush = new SolidBrush(base.f().GrayTextColor);
									}
									jnsa.a(A_1, jnsay.a(), rectangle2, scheduleFormatStyle.a(this.MonthFont), brush);
									brush.Dispose();
								}
								rectangle = jnsay.a;
								rectangle.X++;
								rectangle.Y++;
							}
							scheduleFormatStyle.c();
						}
					}
				}
				if (this.b != null)
				{
					foreach (object obj2 in this.b)
					{
						JNSBC jnsbc = (JNSBC)obj2;
						DrawScheduleAreaEventArgs drawScheduleAreaEventArgs2 = new DrawScheduleAreaEventArgs(A_1, this, OwnerDrawnArea.WeekHeader, jnsbc.a, jnsbc);
						this.a(drawScheduleAreaEventArgs2);
						if (!drawScheduleAreaEventArgs2.Handled)
						{
							this.a(A_1, jnsbc, true);
						}
					}
				}
				if (this.ap() && this.Z)
				{
					this.a(A_1, false);
				}
				else
				{
					this.c = Rectangle.Empty;
				}
			}
			catch
			{
			}
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x0600023E RID: 574 RVA: 0x00019D58 File Offset: 0x00017F58
		// (set) Token: 0x0600023F RID: 575 RVA: 0x00019D60 File Offset: 0x00017F60
		[Description("Determines the appearance of the headers in the Schedule")]
		[DefaultValue(Appearance.Light3D)]
		[Category("Appearance")]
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
					if (this.a == ScheduleView.DayView && this.a != null)
					{
						this.a.Invalidate();
					}
				}
			}
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x06000240 RID: 576 RVA: 0x00019DBB File Offset: 0x00017FBB
		// (set) Token: 0x06000241 RID: 577 RVA: 0x00019DC3 File Offset: 0x00017FC3
		[Category("Behavior")]
		[Description("Indicates whether the weekends should be compressed in one day")]
		[DefaultValue(false)]
		[Localizable(true)]
		public bool CompressWeekEnds
		{
			get
			{
				return this.M;
			}
			set
			{
				if (this.M != value)
				{
					this.M = value;
					if (this.a == ScheduleView.MonthView)
					{
						this.@as();
					}
				}
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x06000242 RID: 578 RVA: 0x00019DE4 File Offset: 0x00017FE4
		// (set) Token: 0x06000243 RID: 579 RVA: 0x00019DEC File Offset: 0x00017FEC
		[Description("Indicates whether an external or the internal image list should be used.")]
		[Obsolete("ImageSource property will be removed in future versions of the control. Use ImageList property to assign the ImageList component with the images used in the control")]
		[Category("Appearance")]
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DefaultValue(ImageSource.ExternalImageList)]
		public ImageSource ImageSource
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

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x06000244 RID: 580 RVA: 0x00019DF5 File Offset: 0x00017FF5
		[Browsable(false)]
		[Obsolete("InternalImageList property will be removed in future versions of the control. Use ImageList property to assign the ImageList component with the images used in the control")]
		[Description("The ImageList used when the ImageSource property is equal to InternalImageList.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Category("Appearance")]
		[EditorBrowsable(EditorBrowsableState.Never)]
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

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x06000245 RID: 581 RVA: 0x00019E10 File Offset: 0x00018010
		// (set) Token: 0x06000246 RID: 582 RVA: 0x00019E18 File Offset: 0x00018018
		[TypeConverter(typeof(Janus.Windows.Schedule.Design.ImageIndexConverter))]
		[DefaultValue(-2)]
		[Category("Appointments")]
		[Editor(typeof(ImageIndexEditor), typeof(UITypeEditor))]
		[Description("Represents the image list index value of the image displayed in an appointment with reminder.")]
		public int ReminderImageIndex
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
					base.Invalidate();
				}
			}
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x06000247 RID: 583 RVA: 0x00019E30 File Offset: 0x00018030
		// (set) Token: 0x06000248 RID: 584 RVA: 0x00019E38 File Offset: 0x00018038
		[Description("Represents the image list index value of the image displayed in an exception of a recurrence pattern.")]
		[Category("Appointments")]
		[Editor(typeof(ImageIndexEditor), typeof(UITypeEditor))]
		[TypeConverter(typeof(Janus.Windows.Schedule.Design.ImageIndexConverter))]
		[DefaultValue(-2)]
		public int RecurrenceExceptionImageIndex
		{
			get
			{
				return this.x;
			}
			set
			{
				if (this.x != value)
				{
					this.x = value;
					base.Invalidate();
				}
			}
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x06000249 RID: 585 RVA: 0x00019E50 File Offset: 0x00018050
		// (set) Token: 0x0600024A RID: 586 RVA: 0x00019E58 File Offset: 0x00018058
		[TypeConverter(typeof(Janus.Windows.Schedule.Design.ImageIndexConverter))]
		[DefaultValue(-2)]
		[Category("Appointments")]
		[Description("Represents the image list index value of the image displayed in an occurrence of a recurrence pattern.")]
		[Editor(typeof(ImageIndexEditor), typeof(UITypeEditor))]
		public int RecurrenceImageIndex
		{
			get
			{
				return this.y;
			}
			set
			{
				if (this.y != value)
				{
					this.y = value;
					base.Invalidate();
				}
			}
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x0600024B RID: 587 RVA: 0x00019E70 File Offset: 0x00018070
		// (set) Token: 0x0600024C RID: 588 RVA: 0x00019E78 File Offset: 0x00018078
		[Category("Appearance")]
		[Description("The collection of images available to the ScheduleAppointment objects")]
		[DefaultValue(null)]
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
					this.O = true;
					base.Invalidate();
				}
			}
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x0600024D RID: 589 RVA: 0x00019EA1 File Offset: 0x000180A1
		// (set) Token: 0x0600024E RID: 590 RVA: 0x00019EA9 File Offset: 0x000180A9
		[Category("Behavior")]
		[Description("Specifies which area of a Schedule control needs to be drawn manually.")]
		[Editor(typeof(FlagsEnumEditor), typeof(UITypeEditor))]
		[DefaultValue(OwnerDrawnArea.None)]
		[TypeConverter(typeof(FlagsEnumConverter))]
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

		// Token: 0x0600024F RID: 591 RVA: 0x00019EC1 File Offset: 0x000180C1
		internal ImageList ar()
		{
			if (this.a == ImageSource.ExternalImageList)
			{
				return this.b;
			}
			return this.a;
		}

		// Token: 0x06000250 RID: 592 RVA: 0x00019EDC File Offset: 0x000180DC
		public HitTest HitTest()
		{
			Point point = Cursor.Position;
			point = base.PointToClient(point);
			return this.HitTest(point.X, point.Y);
		}

		// Token: 0x06000251 RID: 593 RVA: 0x00019F0B File Offset: 0x0001810B
		public HitTest HitTest(Point pt)
		{
			return this.HitTest(pt.X, pt.Y);
		}

		// Token: 0x06000252 RID: 594 RVA: 0x00019F24 File Offset: 0x00018124
		public HitTest HitTest(int x, int y)
		{
			if (!base.ClientRectangle.Contains(x, y))
			{
				return Janus.Windows.Schedule.HitTest.None;
			}
			if (this.GetAppointmentAt(x, y) != null)
			{
				return Janus.Windows.Schedule.HitTest.Appointment;
			}
			if (this.a == ScheduleView.DayView)
			{
				if (this.a != null)
				{
					if (this.a.Bounds.Contains(x, y))
					{
						if (this.a.a(new Point(x, y)) != null)
						{
							return Janus.Windows.Schedule.HitTest.Header;
						}
						foreach (object obj in this.a.a)
						{
							JNSAY jnsay = (JNSAY)obj;
							if (jnsay.a.Contains(x, y))
							{
								return Janus.Windows.Schedule.HitTest.AllDayArea;
							}
						}
					}
					Rectangle rectangle = new Rectangle(base.ClientRectangle.Left, this.a.Bottom, this.p - 5, this.i() - this.a.Bottom);
					if (rectangle.Contains(x, y))
					{
						return Janus.Windows.Schedule.HitTest.TimeNavigator;
					}
				}
			}
			else if (this.d(x, y) != null)
			{
				return Janus.Windows.Schedule.HitTest.Header;
			}
			return Janus.Windows.Schedule.HitTest.Schedule;
		}

		// Token: 0x06000253 RID: 595 RVA: 0x0001A054 File Offset: 0x00018254
		public ScheduleAppointment GetAppointmentAt()
		{
			Point point = Cursor.Position;
			point = base.PointToClient(point);
			return this.GetAppointmentAt(point.X, point.Y);
		}

		// Token: 0x06000254 RID: 596 RVA: 0x0001A083 File Offset: 0x00018283
		public ScheduleAppointment GetAppointmentAt(Point pt)
		{
			return this.GetAppointmentAt(pt.X, pt.Y);
		}

		// Token: 0x06000255 RID: 597 RVA: 0x0001A09C File Offset: 0x0001829C
		public ScheduleAppointment GetAppointmentAt(int x, int y)
		{
			foreach (object obj in this.f)
			{
				JNSAU jnsau = (JNSAU)obj;
				if (jnsau.a.Contains(x, y))
				{
					return jnsau.a();
				}
			}
			if (this.a == ScheduleView.DayView)
			{
				foreach (object obj2 in this.g)
				{
					JNSAU jnsau2 = (JNSAU)obj2;
					if (jnsau2.a.Contains(x, y))
					{
						return jnsau2.a();
					}
				}
			}
			return null;
		}

		// Token: 0x06000256 RID: 598 RVA: 0x0001A174 File Offset: 0x00018374
		public ScheduleAppointmentOwner GetOwnerAt(Point pt)
		{
			return this.c(pt.X, pt.Y);
		}

		// Token: 0x06000257 RID: 599 RVA: 0x0001A18C File Offset: 0x0001838C
		public ScheduleAppointmentOwner GetOwnerAt()
		{
			Point pt = base.PointToClient(Cursor.Position);
			return this.GetOwnerAt(pt);
		}

		// Token: 0x06000258 RID: 600 RVA: 0x0001A1AC File Offset: 0x000183AC
		public ScheduleAppointmentOwner GetOwnerAt(int x, int y)
		{
			return this.c(x, y);
		}

		// Token: 0x06000259 RID: 601 RVA: 0x0001A1B8 File Offset: 0x000183B8
		public DateTime GetDateAt()
		{
			Point point = Cursor.Position;
			point = base.PointToClient(point);
			return this.GetDateAt(point.X, point.Y);
		}

		// Token: 0x0600025A RID: 602 RVA: 0x0001A1E7 File Offset: 0x000183E7
		public DateTime GetDateAt(Point pt)
		{
			return this.GetDateAt(pt.X, pt.Y);
		}

		// Token: 0x0600025B RID: 603 RVA: 0x0001A200 File Offset: 0x00018400
		public DateTime GetDateTimeAt()
		{
			Point point = Cursor.Position;
			point = base.PointToClient(point);
			return this.GetDateTimeAt(point.X, point.Y);
		}

		// Token: 0x0600025C RID: 604 RVA: 0x0001A22F File Offset: 0x0001842F
		public DateTime GetDateTimeAt(Point pt)
		{
			return this.GetDateTimeAt(pt.X, pt.Y);
		}

		// Token: 0x0600025D RID: 605 RVA: 0x0001A245 File Offset: 0x00018445
		public TimeSpan GetTimeAt(Point pt)
		{
			return this.GetTimeAt(pt.X, pt.Y);
		}

		// Token: 0x0600025E RID: 606 RVA: 0x0001A25C File Offset: 0x0001845C
		public TimeSpan GetTimeAt()
		{
			Point point = Cursor.Position;
			point = base.PointToClient(point);
			return this.GetTimeAt(point.X, point.Y);
		}

		// Token: 0x0600025F RID: 607 RVA: 0x0001A28C File Offset: 0x0001848C
		public TimeSpan GetTimeAt(int x, int y)
		{
			JNSBC jnsbc = this.f(x, y);
			if (jnsbc != null)
			{
				return jnsbc.a().TimeOfDay;
			}
			return TimeSpan.Zero;
		}

		// Token: 0x06000260 RID: 608 RVA: 0x0001A2BC File Offset: 0x000184BC
		public DateTime GetDateAt(int x, int y)
		{
			if (this.a == ScheduleView.DayView)
			{
				Rectangle empty = Rectangle.Empty;
				using (IEnumerator enumerator = this.a.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						JNSAY jnsay = (JNSAY)obj;
						empty = jnsay.a;
						empty.Width += empty.Left;
						empty.X = 0;
						if (empty.Contains(x, jnsay.a.Top))
						{
							return jnsay.a().Date;
						}
					}
					goto IL_F8;
				}
			}
			foreach (object obj2 in this.a)
			{
				JNSAY jnsay2 = (JNSAY)obj2;
				if (jnsay2.a.Contains(x, y))
				{
					return jnsay2.a().Date;
				}
			}
			IL_F8:
			if (this.Dates.Count > 0)
			{
				return this.a[0].Date;
			}
			return DateTime.Today.Date;
		}

		// Token: 0x06000261 RID: 609 RVA: 0x0001A414 File Offset: 0x00018614
		public DateTime GetDateTimeAt(int x, int y)
		{
			DateTime dateAt = this.GetDateAt(x, y);
			if (this.a == ScheduleView.DayView)
			{
				TimeSpan timeAt = this.GetTimeAt(x, y);
				return dateAt.Add(timeAt);
			}
			return dateAt;
		}

		// Token: 0x06000262 RID: 610 RVA: 0x0001A448 File Offset: 0x00018648
		internal JNSAY e(int A_1, int A_2)
		{
			Rectangle empty = Rectangle.Empty;
			foreach (object obj in this.a)
			{
				JNSAY jnsay = (JNSAY)obj;
				empty = jnsay.a;
				if (this.a == ScheduleView.DayView)
				{
					empty.Width += empty.Left;
					empty.X = 0;
				}
				if (empty.Contains(A_1, A_2))
				{
					return jnsay;
				}
			}
			return null;
		}

		// Token: 0x06000263 RID: 611 RVA: 0x0001A4E4 File Offset: 0x000186E4
		internal JNSBC f(int A_1, int A_2)
		{
			if (this.a == ScheduleView.DayView)
			{
				Rectangle empty = Rectangle.Empty;
				foreach (object obj in this.a)
				{
					JNSAY jnsay = (JNSAY)obj;
					empty = jnsay.a;
					empty.Width += empty.Left;
					empty.X = 0;
					if (empty.Contains(A_1, A_2))
					{
						foreach (object obj2 in jnsay.a())
						{
							JNSBC jnsbc = (JNSBC)obj2;
							empty = jnsbc.a;
							empty.Width += empty.Left;
							empty.X = 0;
							if (empty.Contains(A_1, A_2))
							{
								return jnsbc;
							}
						}
						return null;
					}
				}
				return null;
			}
			return null;
		}

		// Token: 0x06000264 RID: 612 RVA: 0x0001A608 File Offset: 0x00018808
		internal new ScheduleFormatStyle a(JNSAY A_1)
		{
			ScheduleFormatStyle scheduleFormatStyle;
			if (A_1.a().Month % 2 == 0)
			{
				scheduleFormatStyle = new ScheduleFormatStyle(this.d);
			}
			else
			{
				scheduleFormatStyle = new ScheduleFormatStyle(this.c);
			}
			if (A_1.a() != null)
			{
				scheduleFormatStyle = scheduleFormatStyle.a(A_1.a());
			}
			return scheduleFormatStyle;
		}

		// Token: 0x06000265 RID: 613 RVA: 0x0001A65C File Offset: 0x0001885C
		internal new ScheduleFormatStyle b(JNSAY A_1)
		{
			ScheduleFormatStyle scheduleFormatStyle = new ScheduleFormatStyle(this.b);
			if (A_1.a() != null)
			{
				scheduleFormatStyle = scheduleFormatStyle.a(A_1.a());
			}
			return scheduleFormatStyle;
		}

		// Token: 0x06000266 RID: 614 RVA: 0x0001A68C File Offset: 0x0001888C
		private void g(Graphics A_1, Rectangle A_2)
		{
			Pen pen = this.ak();
			if (base.o() != null && base.o().Visible)
			{
				bool flag = false;
				Pen pen2;
				if (base.VisualStyle != VisualStyle.Office2007)
				{
					pen2 = this.ak();
				}
				else
				{
					flag = true;
					pen2 = new Pen(this.aM().i);
				}
				A_1.DrawLine(pen2, base.ClientRectangle.Right - 1, base.ClientRectangle.Top, base.ClientRectangle.Right - 1, base.ClientRectangle.Bottom - 1);
				if (flag)
				{
					pen2.Dispose();
				}
			}
			ScheduleFormatStyle scheduleFormatStyle = null;
			foreach (object obj in this.a)
			{
				JNSAY jnsay = (JNSAY)obj;
				Rectangle rectangle = jnsay.a;
				if (!Rectangle.Intersect(A_2, rectangle).IsEmpty)
				{
					rectangle.Y += this.n;
					rectangle.Height -= this.n;
					DrawScheduleAreaEventArgs drawScheduleAreaEventArgs = new DrawScheduleAreaEventArgs(A_1, this, OwnerDrawnArea.WeekViewDay, rectangle, jnsay);
					this.a(drawScheduleAreaEventArgs);
					if (!drawScheduleAreaEventArgs.Handled)
					{
						this.a(A_1, jnsay, rectangle);
					}
				}
			}
			this.j(A_1);
			if (this.ap() && this.Z)
			{
				this.a(A_1, false);
			}
			else
			{
				this.c = Rectangle.Empty;
			}
			if (this.a == Appearance.FlatBorderless)
			{
				int num = base.ClientRectangle.Width / 2;
				A_1.DrawLine(pen, num, base.ClientRectangle.Top, num, base.ClientRectangle.Bottom);
			}
			if (scheduleFormatStyle != null)
			{
				scheduleFormatStyle.c();
			}
		}

		// Token: 0x06000267 RID: 615 RVA: 0x0001A874 File Offset: 0x00018A74
		internal void o(ScheduleAppointment A_1)
		{
			RemovingRecurrentAppointmentEventArgs removingRecurrentAppointmentEventArgs = new RemovingRecurrentAppointmentEventArgs(A_1);
			this.OnRemovingRecurrentAppointment(removingRecurrentAppointmentEventArgs);
			if (!removingRecurrentAppointmentEventArgs.Cancel)
			{
				if (A_1.Selected)
				{
					this.l(A_1);
				}
				if (removingRecurrentAppointmentEventArgs.DeleteTheSeries)
				{
					A_1.MasterAppointment.Delete();
				}
				else
				{
					A_1.l = true;
					if (!A_1.e())
					{
						A_1.l = false;
						return;
					}
					A_1.l = false;
					A_1.a().Deleted = true;
				}
				if (A_1.RecurrenceState == RecurrenceState.Exception)
				{
					this.g(A_1);
					if (A_1.MasterAppointment != null)
					{
						this.g(A_1.MasterAppointment);
					}
				}
				this.b(EventArgs.Empty);
				AppointmentEventArgs appointmentEventArgs = new AppointmentEventArgs(A_1);
				this.OnRecurrentAppointmentRemoved(appointmentEventArgs);
			}
		}

		// Token: 0x06000268 RID: 616 RVA: 0x0001A928 File Offset: 0x00018B28
		internal void @as()
		{
			this.N = true;
			if (this.b != null)
			{
				this.b.c();
				this.b = null;
			}
			foreach (object obj in this.g)
			{
				JNSAU jnsau = (JNSAU)obj;
				jnsau.a = Rectangle.Empty;
			}
			if (this.a == ScheduleView.DayView && this.a != null)
			{
				this.a.a = true;
			}
			base.Invalidate(true);
		}

		// Token: 0x06000269 RID: 617 RVA: 0x0001A9CC File Offset: 0x00018BCC
		internal new void a(ScheduleAppointment A_1, bool A_2)
		{
			this.n = true;
			this.O = true;
			if (A_1.RecurrenceState == RecurrenceState.Master || A_1.RecurrenceState == RecurrenceState.NotRecurring)
			{
				if (A_1.RecurrencePattern == null)
				{
					if (this.a.Contains(A_1))
					{
						this.a.a(A_1);
					}
				}
				else if (!this.a.Contains(A_1))
				{
					this.a.b(A_1);
				}
			}
			if (A_2)
			{
				this.g(A_1);
			}
			this.b(EventArgs.Empty);
			base.Invalidate();
		}

		// Token: 0x0600026A RID: 618 RVA: 0x0001AA54 File Offset: 0x00018C54
		internal void at()
		{
			if (this.b != null)
			{
				for (int i = 0; i < this.b.Count; i++)
				{
					this.b.RemoveAt(i);
					i--;
				}
			}
			this.a(EventArgs.Empty);
		}

		// Token: 0x0600026B RID: 619 RVA: 0x0001AA9C File Offset: 0x00018C9C
		internal new void a(ScheduleAppointmentCollection A_1, ScheduleAppointment A_2, EditType A_3)
		{
			switch (A_3)
			{
			case EditType.Add:
				if (A_1 == this.a)
				{
					if (!this.b.Contains(A_2))
					{
						if (A_2.RecurrencePattern != null)
						{
							this.a(A_2, false);
						}
						this.b.c(A_2);
					}
					if (this.FilterConditionApplied != null && !this.FilterConditionApplied.a(A_2))
					{
						A_2.b = true;
						this.a.a(A_2);
						A_2.a = this;
						A_2.b = false;
						goto IL_26C;
					}
					goto IL_26C;
				}
				else
				{
					this.f(A_2);
					if (A_2.RecurrencePattern != null)
					{
						this.a(A_2, false);
					}
					if (A_2.b())
					{
						if (A_2.DataRow is IEditableObject)
						{
							((IEditableObject)A_2.DataRow).EndEdit();
						}
						this.G = true;
						A_2.a(false);
						A_2.a = null;
						A_2.a = null;
					}
					if (A_2.a != RecurrenceState.Master || A_2.RecurrencePattern == null || A_2.RecurrencePattern.Exceptions.Count <= 0)
					{
						goto IL_26C;
					}
					using (IEnumerator enumerator = A_2.RecurrencePattern.Exceptions.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							object obj = enumerator.Current;
							RecurrenceException ex = (RecurrenceException)obj;
							this.b.Add(ex.Appointment);
						}
						goto IL_26C;
					}
				}
				break;
			case EditType.Remove:
				if (this.a != null && this.a.a.Equals(A_2) && !this.B())
				{
					return;
				}
				if (A_2.Selected)
				{
					this.l(A_2);
				}
				if (A_2.RecurrencePattern != null && this.a.Contains(A_2))
				{
					A_2.RecurrencePattern = null;
					if (this.a.Contains(A_2))
					{
						this.a(A_2, true);
					}
				}
				if (A_1 == this.a)
				{
					if (this.f == A_2)
					{
						this.v(A_2);
					}
					int num = A_2.f;
					if (this.P)
					{
						this.e(A_2);
					}
					A_2.f = num;
					this.b.a(A_2);
					goto IL_26C;
				}
				if (this.a.Contains(A_2))
				{
					this.a.Remove(A_2);
					goto IL_26C;
				}
				if (A_2.f >= 0 && this.P)
				{
					this.e(A_2);
					goto IL_26C;
				}
				goto IL_26C;
			case EditType.Change:
				break;
			case EditType.Clear:
				this.a(null);
				this.M();
				this.SelectedAppointments.Clear();
				goto IL_26C;
			default:
				goto IL_26C;
			}
			this.i(A_2);
			IL_26C:
			if (A_2 != null && A_2.MasterAppointment != null && A_2.a == RecurrenceState.Exception)
			{
				this.g(A_2.MasterAppointment);
			}
			if (this.a == ScheduleView.DayView && A_3 == EditType.Remove && A_2.a.TotalDays >= 1.0)
			{
				this.N = true;
			}
			this.O = true;
			base.Invalidate(true);
		}

		// Token: 0x0600026C RID: 620 RVA: 0x0001AD7C File Offset: 0x00018F7C
		internal void au()
		{
			this.n = true;
			this.O = true;
			base.Invalidate(true);
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x0600026D RID: 621 RVA: 0x0001AD93 File Offset: 0x00018F93
		// (set) Token: 0x0600026E RID: 622 RVA: 0x0001AD9C File Offset: 0x00018F9C
		[Category("Dates/Times")]
		[DefaultValue(Interval.ThirtyMinutes)]
		[Description("Specifies the interval in which the hour is divided")]
		[Localizable(true)]
		public Interval Interval
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(Interval), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.a != value)
				{
					if (this.a == ScheduleView.DayView)
					{
						this.f = (int)(Interval.OneMinute / value);
						this.av();
						this.a = value;
						this.@as();
						this.f(null);
						this.FirstVisibleTime = this.b(this.FirstVisibleTime);
					}
					else
					{
						this.a = value;
						this.f = (int)(Interval.OneMinute / this.a);
					}
					this.OnIntervalChanged(EventArgs.Empty);
				}
			}
		}

		// Token: 0x0600026F RID: 623 RVA: 0x0001AE30 File Offset: 0x00019030
		private void av()
		{
			TimeSpan timeOfDay = this.a.Start.TimeOfDay;
			int num = timeOfDay.Hours * 60 + timeOfDay.Minutes / this.f * this.f;
			DateTime a_ = this.a.Start.Date.AddMinutes((double)num);
			timeOfDay = this.a.End.TimeOfDay;
			int num2 = timeOfDay.Hours * 60 + timeOfDay.Minutes / this.f * this.f;
			if (num2 <= num)
			{
				num2 += this.f;
			}
			this.a(a_, this.a.End.Date.AddMinutes((double)num2));
			this.h = this.a.Start;
			this.f = this.h;
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x06000270 RID: 624 RVA: 0x0001AF19 File Offset: 0x00019119
		// (set) Token: 0x06000271 RID: 625 RVA: 0x0001AF21 File Offset: 0x00019121
		[Category("Behavior")]
		[DefaultValue(HideSelection.HideSelection)]
		[Description("Indicates the way the selected item in the control is highlighted when the control loses focus")]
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

		// Token: 0x06000272 RID: 626 RVA: 0x0001AF39 File Offset: 0x00019139
		protected override void OnPaintBackground(PaintEventArgs e)
		{
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x06000273 RID: 627 RVA: 0x0001AF3B File Offset: 0x0001913B
		// (set) Token: 0x06000274 RID: 628 RVA: 0x0001AF43 File Offset: 0x00019143
		[DefaultValue(true)]
		[Description("Determines whether the Schedule control should scroll its contents when the user drag the scroll thumb along the vertical scroll bar.")]
		[Category("Behavior")]
		public bool ContinuousScroll
		{
			get
			{
				return this.Q;
			}
			set
			{
				this.Q = value;
			}
		}

		// Token: 0x06000275 RID: 629 RVA: 0x0001AF4C File Offset: 0x0001914C
		private int aw()
		{
			return this.DayStartHour * 60 / this.f;
		}

		// Token: 0x06000276 RID: 630 RVA: 0x0001AF60 File Offset: 0x00019160
		private void ax()
		{
			int num = 0;
			if (this.d == null)
			{
				return;
			}
			int num2 = base.o().j() + this.aw();
			if (this.d.c() != num2 && this.a.Count > 0)
			{
				if (this.d.c() < num2)
				{
					num = this.d.a.Height * (num2 - this.d.c());
					using (IEnumerator enumerator = this.a.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							object obj = enumerator.Current;
							JNSAY jnsay = (JNSAY)obj;
							foreach (object obj2 in jnsay.a())
							{
								JNSBC jnsbc = (JNSBC)obj2;
								JNSBC jnsbc2 = jnsbc;
								jnsbc2.a.Y = jnsbc2.a.Y - num;
							}
						}
						goto IL_1AC;
					}
				}
				num = this.d.a.Height * (this.d.c() - num2);
				foreach (object obj3 in this.a)
				{
					JNSAY jnsay2 = (JNSAY)obj3;
					foreach (object obj4 in jnsay2.a())
					{
						JNSBC jnsbc3 = (JNSBC)obj4;
						JNSBC jnsbc4 = jnsbc3;
						jnsbc4.a.Y = jnsbc4.a.Y + num;
					}
				}
				IL_1AC:
				this.d = this.a.a(0).a().a(num2);
				this.f = new TimeSpan(0, this.d.c() * this.f, 0);
				this.O = true;
				if (this.a != null)
				{
					this.a.BringToFront();
				}
				this.OnScroll(EventArgs.Empty);
				base.Invalidate();
			}
		}

		// Token: 0x06000277 RID: 631 RVA: 0x0001B1B4 File Offset: 0x000193B4
		private void ay()
		{
			if (this.a == ScheduleView.DayView)
			{
				this.ax();
				return;
			}
			int num = (base.o().j() - this.b) * 7;
			int num2 = 7;
			if (this.a == ScheduleView.MonthView)
			{
				num2 = this.q * 7;
			}
			DateTime t = this.e.AddDays((double)num);
			if (t.AddDays((double)(num2 - 1)) > this.e(this.i))
			{
				base.o().d(this.b);
				return;
			}
			if (t < this.f(this.j))
			{
				base.o().d(this.b);
				return;
			}
			this.b = base.o().j();
			this.e = this.e.AddDays((double)num);
			this.n = true;
			this.f(null);
			if (num != 0)
			{
				this.OnScroll(EventArgs.Empty);
			}
			base.Invalidate();
		}

		// Token: 0x06000278 RID: 632 RVA: 0x0001B2A4 File Offset: 0x000194A4
		private void g(int A_1)
		{
			if (A_1 != this.b)
			{
				int num = (A_1 - this.b) * 7;
				int num2 = 7;
				if (this.a == ScheduleView.MonthView)
				{
					num2 = this.q * 7;
				}
				DateTime t = this.e.AddDays((double)num);
				if (t.AddDays((double)(num2 - 1)) > this.e(this.i))
				{
					base.o().d(this.b);
					return;
				}
				if (t < this.f(this.j))
				{
					base.o().d(this.b);
					return;
				}
				this.b = A_1;
				this.e = t;
				this.n = true;
				this.f(null);
				this.OnScroll(EventArgs.Empty);
				base.Invalidate();
			}
			if (this.a != null)
			{
				this.a.Dispose();
				this.a = null;
			}
		}

		// Token: 0x06000279 RID: 633 RVA: 0x0001B388 File Offset: 0x00019588
		internal void c(JNSAY A_1)
		{
			if (this.a == HiddenAppointmentMode.Manual)
			{
				this.OnHiddenAppointmentClick(new HiddenAppointmentsEventArgs(A_1.a(), this.View));
				return;
			}
			if (this.a == ScheduleView.DayView)
			{
				TimeSpan timeSpan = this.FirstVisibleTime;
				foreach (object obj in this.f)
				{
					JNSAU jnsau = (JNSAU)obj;
					if (jnsau.a().StartTime.TimeOfDay < timeSpan && jnsau.a().Owner == A_1.a() && jnsau.a().StartTime.Date <= A_1.a() && jnsau.a().EndTime > A_1.a())
					{
						if (jnsau.a().StartTime.Date > A_1.a())
						{
							timeSpan = new TimeSpan(0, 0, 0, 0);
							break;
						}
						timeSpan = jnsau.a().StartTime.TimeOfDay;
					}
				}
				this.FirstVisibleTime = timeSpan;
				return;
			}
			this.b(A_1.a(), A_1.a().AddDays(1.0));
		}

		// Token: 0x0600027A RID: 634 RVA: 0x0001B4F0 File Offset: 0x000196F0
		internal void d(JNSAY A_1)
		{
			if (this.a == HiddenAppointmentMode.Manual)
			{
				this.OnHiddenAppointmentClick(new HiddenAppointmentsEventArgs(A_1.a(), this.View));
				return;
			}
			if (this.a == ScheduleView.DayView)
			{
				TimeSpan t = this.LastVisibleTime;
				foreach (object obj in this.f)
				{
					JNSAU jnsau = (JNSAU)obj;
					if (jnsau.a().StartTime.TimeOfDay > t && jnsau.a().Owner == A_1.a() && jnsau.a().StartTime.Date <= A_1.a() && jnsau.a().EndTime > A_1.a())
					{
						if (jnsau.a().EndTime.Date > A_1.a())
						{
							t = new TimeSpan(1, 0, 0, 0);
							break;
						}
						t = jnsau.a().EndTime.TimeOfDay;
					}
				}
				int num = A_1.a.Height / this.n;
				int minutes = num * this.f;
				if ((int)t.TotalMinutes % this.f != 0)
				{
					t = new TimeSpan(0, (int)t.TotalMinutes / this.f * this.f + this.f, 0);
				}
				this.FirstVisibleTime = t.Subtract(new TimeSpan(0, minutes, 0));
				return;
			}
			this.b(A_1.a(), A_1.a().AddDays(1.0));
		}

		// Token: 0x0600027B RID: 635 RVA: 0x0001B6BC File Offset: 0x000198BC
		internal new void b(DateTime A_1, DateTime A_2)
		{
			DateTime dateTime = A_1;
			this.ad = true;
			this.View = ScheduleView.DayView;
			this.a.a();
			while (dateTime < A_2)
			{
				this.Dates.a(dateTime);
				dateTime = dateTime.AddDays(1.0);
			}
			this.ad = false;
			this.aR();
		}

		// Token: 0x0600027C RID: 636 RVA: 0x0001B719 File Offset: 0x00019919
		protected internal override void OnScrolling(CancelEventArgs e)
		{
			if (!this.B())
			{
				e.Cancel = true;
			}
		}

		// Token: 0x0600027D RID: 637 RVA: 0x0001B72C File Offset: 0x0001992C
		protected internal override void OnVerticalScroll(ScrollEventType eventType)
		{
			if (this.a != ScheduleView.DayView)
			{
				if (!this.B())
				{
					return;
				}
				switch (eventType)
				{
				case ScrollEventType.SmallDecrement:
					this.g(this.b - 1);
					break;
				case ScrollEventType.SmallIncrement:
					this.g(this.b + 1);
					break;
				case ScrollEventType.LargeDecrement:
					this.g(this.b - base.o().g());
					break;
				case ScrollEventType.LargeIncrement:
					this.g(this.b + base.o().g());
					break;
				case ScrollEventType.ThumbPosition:
					this.g(base.o().j());
					break;
				case ScrollEventType.EndScroll:
					this.g(base.o().j());
					break;
				}
				if (this.b != base.o().j() && this.Q)
				{
					this.b = base.o().j();
				}
			}
		}

		// Token: 0x0600027E RID: 638 RVA: 0x0001B820 File Offset: 0x00019A20
		internal override void OnAreaStyleChanged(EventArgs e)
		{
			if (base.o() != null)
			{
				base.o().a(base.VisualStyle);
				base.o().a(base.Office2007ColorScheme);
				base.o().a(base.Office2007CustomColor);
			}
			if (base.n() != null)
			{
				base.n().a(base.VisualStyle);
				base.n().a(base.Office2007ColorScheme);
				base.n().a(base.Office2007CustomColor);
			}
			if (base.VisualStyle == VisualStyle.Office2007)
			{
				this.e = 0;
			}
			else
			{
				this.e = 4;
			}
			this.a = null;
			this.c();
			this.aK();
			this.@as();
		}

		// Token: 0x0600027F RID: 639 RVA: 0x0001B8D8 File Offset: 0x00019AD8
		internal override int GetHeaderControlWidth()
		{
			if (this.d())
			{
				return base.GetHeaderControlWidth();
			}
			return base.ClientRectangle.Width;
		}

		// Token: 0x06000280 RID: 640 RVA: 0x0001B904 File Offset: 0x00019B04
		internal new VisualStyle a(ScheduleArea A_1)
		{
			VisualStyle visualStyle = VisualStyle.Default;
			switch (A_1)
			{
			case ScheduleArea.Headers:
				visualStyle = base.VisualStyleAreas.HeadersStyle;
				break;
			case ScheduleArea.TimeNavigator:
				visualStyle = base.VisualStyleAreas.TimeNavigatorStyle;
				break;
			case ScheduleArea.AllDayArea:
				visualStyle = base.VisualStyleAreas.AllDayAreaStyle;
				break;
			case ScheduleArea.GridLine:
				visualStyle = base.VisualStyleAreas.GridLineStyle;
				break;
			case ScheduleArea.ControlBorder:
				visualStyle = base.VisualStyleAreas.ControlBorderStyle;
				break;
			case ScheduleArea.AppointmetsBorder:
				visualStyle = base.VisualStyleAreas.AppointmentsBorder;
				break;
			}
			if (visualStyle == VisualStyle.Default)
			{
				visualStyle = base.VisualStyle;
			}
			return visualStyle;
		}

		// Token: 0x06000281 RID: 641 RVA: 0x0001B994 File Offset: 0x00019B94
		private new void a(ScheduleFormatStyle A_1, VisualStyle A_2)
		{
			if (A_1.a != A_2)
			{
				Office2007ControlRenderer a_ = null;
				if (A_2 == VisualStyle.Office2007)
				{
					a_ = Office2007SchemeInformation.GetControlRenderer(JNSW.a(base.Office2007ColorScheme), base.Office2007CustomColor);
				}
				A_1.a(A_2, base.f(), base.Office2007ColorScheme, base.Office2007CustomColor, a_);
			}
		}

		// Token: 0x06000282 RID: 642 RVA: 0x0001B9E4 File Offset: 0x00019BE4
		internal override void InvalidateAreasStyle(ScheduleArea invalidArea)
		{
			if (invalidArea == ScheduleArea.ControlBorder)
			{
				base.InvalidateAreasStyle(invalidArea);
				return;
			}
			VisualStyle a_ = this.a(invalidArea);
			switch (invalidArea)
			{
			case ScheduleArea.Headers:
				this.a(this.HeadersFormatStyle, a_);
				break;
			case ScheduleArea.TimeNavigator:
				this.a(this.TimeNavigatorFormatStyle, a_);
				break;
			case ScheduleArea.AllDayArea:
				this.a(this.AllDayAreaBackgroundStyle, a_);
				break;
			}
			base.Invalidate(true);
		}

		// Token: 0x06000283 RID: 643 RVA: 0x0001BA50 File Offset: 0x00019C50
		protected override void OnScrollBarScroll(int scrollCode)
		{
			if (!this.B())
			{
				switch (scrollCode)
				{
				case 7:
				case 8:
					break;
				default:
					if (scrollCode != 12)
					{
						if (this.a != ScheduleView.DayView)
						{
							base.o().e(this.b);
							return;
						}
						int a_ = 0;
						if (this.d != null)
						{
							a_ = this.d.c();
						}
						base.o().e(a_);
						return;
					}
					break;
				}
				base.n().e(this.s);
				return;
			}
			switch (scrollCode)
			{
			case 0:
				if (this.a == ScheduleView.DayView)
				{
					this.ax();
					return;
				}
				base.o().d(this.b);
				return;
			case 1:
				if (this.a != ScheduleView.DayView && !this.Q)
				{
					this.j();
				}
				if (this.Q)
				{
					this.ay();
					return;
				}
				return;
			case 2:
			case 3:
			case 4:
			case 5:
			case 6:
				return;
			case 7:
			case 8:
				break;
			default:
				if (scrollCode != 12)
				{
					return;
				}
				break;
			}
			this.s = base.n().j();
			if (this.s < 0)
			{
				this.s = 0;
			}
			this.@as();
			this.OnScroll(EventArgs.Empty);
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x06000284 RID: 644 RVA: 0x0001BB75 File Offset: 0x00019D75
		// (set) Token: 0x06000285 RID: 645 RVA: 0x0001BB7D File Offset: 0x00019D7D
		[Category("Behavior")]
		[Description("Indicates whether the Schedule displays a ToolTip for the appointments when its contents are not fully displayed.")]
		[DefaultValue(true)]
		public bool ShowToolTips
		{
			get
			{
				return this.R;
			}
			set
			{
				this.R = value;
			}
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x06000286 RID: 646 RVA: 0x0001BB86 File Offset: 0x00019D86
		// (set) Token: 0x06000287 RID: 647 RVA: 0x0001BB8E File Offset: 0x00019D8E
		[DefaultValue(-1)]
		[Description("Represents the maximum number of rows allowed in the all-day area.")]
		[Category("Behavior")]
		public int MaxAllDayRows
		{
			get
			{
				return this.z;
			}
			set
			{
				if (this.z != value)
				{
					this.z = value;
					this.@as();
				}
			}
		}

		// Token: 0x06000288 RID: 648 RVA: 0x0001BBA8 File Offset: 0x00019DA8
		private DateTime c(Point A_1)
		{
			foreach (object obj in this.a)
			{
				JNSAY jnsay = (JNSAY)obj;
				if (jnsay.a.Contains(A_1) && jnsay.f())
				{
					return jnsay.a().Date;
				}
			}
			return DateTime.MinValue;
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x06000289 RID: 649 RVA: 0x0001BC2C File Offset: 0x00019E2C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public int AllDayAreaHeight
		{
			get
			{
				if (this.a != null)
				{
					return this.a.Height;
				}
				return 0;
			}
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x0600028A RID: 650 RVA: 0x0001BC43 File Offset: 0x00019E43
		// (set) Token: 0x0600028B RID: 651 RVA: 0x0001BC4B File Offset: 0x00019E4B
		[DefaultValue(AddNewMode.Automatic)]
		[Category("Behavior")]
		[Description("Specifies whether the Schedule control should add appointments in response to user interaction.")]
		public AddNewMode AddNewMode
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

		// Token: 0x0600028C RID: 652 RVA: 0x0001BC54 File Offset: 0x00019E54
		private new bool a(string A_1)
		{
			if (this.T())
			{
				if (A_1.Equals(this.X()))
				{
					return false;
				}
				if (A_1.Equals(this.W()))
				{
					return false;
				}
				if (A_1.Equals(this.U()))
				{
					return false;
				}
				if (A_1.Equals(this.V()))
				{
					return false;
				}
				if (A_1.Equals(this.Y()))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x0600028D RID: 653 RVA: 0x0001BCBC File Offset: 0x00019EBC
		internal string[] az()
		{
			if (this.P() != null)
			{
				ArrayList arrayList = new ArrayList();
				PropertyDescriptorCollection itemProperties = this.b.GetItemProperties();
				foreach (object obj in itemProperties)
				{
					PropertyDescriptor propertyDescriptor = (PropertyDescriptor)obj;
					if (this.a(propertyDescriptor.Name))
					{
						arrayList.Add(propertyDescriptor.Name);
					}
				}
				string[] array = new string[arrayList.Count];
				arrayList.CopyTo(array);
				return array;
			}
			return new string[0];
		}

		// Token: 0x0600028E RID: 654 RVA: 0x0001BD60 File Offset: 0x00019F60
		protected override void OnDoubleClick(EventArgs e)
		{
			if (this.T)
			{
				Point point = Cursor.Position;
				point = base.PointToClient(point);
				foreach (object obj in this.f)
				{
					JNSAU jnsau = (JNSAU)obj;
					if (jnsau.a.Contains(point.X, point.Y))
					{
						jnsau.a(e);
						return;
					}
				}
				foreach (object obj2 in this.g)
				{
					JNSAU jnsau2 = (JNSAU)obj2;
					Point point2 = this.a.PointToClient(Cursor.Position);
					if (jnsau2.a.Contains(point2.X, point2.Y))
					{
						jnsau2.a(e);
						return;
					}
				}
				if (this.GetAppointmentAt(point) == null && this.a == AddNewMode.Automatic && base.VisualStyle != VisualStyle.Office2007)
				{
					DateTime dateTime = this.a(point);
					if (!(dateTime != DateTime.MinValue))
					{
						base.OnDoubleClick(e);
						return;
					}
					DateTime a_;
					if (this.a == ScheduleView.DayView && this.a != null && this.a.Bounds.Contains(point))
					{
						if (point.X < this.a.c())
						{
							base.OnDoubleClick(e);
							return;
						}
						a_ = dateTime.Date.AddDays(1.0);
					}
					else
					{
						a_ = dateTime.AddMinutes((double)this.f);
					}
					if (!this.c(dateTime, a_))
					{
						return;
					}
					ScheduleAppointment scheduleAppointment = this.a(dateTime, a_, global::a.a(""));
					if (this.CurrentOwner != null)
					{
						scheduleAppointment.Owner = this.CurrentOwner.Value;
					}
					this.a = AddAction.DoubleClick;
					this.a.Add(scheduleAppointment);
				}
				base.OnDoubleClick(e);
				return;
			}
		}

		// Token: 0x0600028F RID: 655 RVA: 0x0001BF88 File Offset: 0x0001A188
		private new bool a(char A_1)
		{
			return char.IsLetterOrDigit(A_1) || char.IsWhiteSpace(A_1) || char.IsPunctuation(A_1);
		}

		// Token: 0x06000290 RID: 656 RVA: 0x0001BFAC File Offset: 0x0001A1AC
		private bool c(DateTime A_1, DateTime A_2)
		{
			return this.a == AddNewMode.Automatic && (this.B || this.a != ScheduleView.DayView || this.IsWorkingTime(A_1, A_2, this.CurrentOwner) || (!(A_1.TimeOfDay != TimeSpan.Zero) && !(A_2.TimeOfDay != TimeSpan.Zero) && !(A_1 == A_2)));
		}

		// Token: 0x06000291 RID: 657 RVA: 0x0001C018 File Offset: 0x0001A218
		protected override void OnKeyPress(KeyPressEventArgs e)
		{
			base.OnKeyPress(e);
			if (e.Handled)
			{
				return;
			}
			if (!this.U && this.a.Start != DateTime.MinValue && this.a(e.KeyChar))
			{
				if (!this.c(this.a.Start, this.a.End))
				{
					return;
				}
				ScheduleAppointment scheduleAppointment = this.a(this.a.Start, this.a.End, global::a.a(""));
				if (this.CurrentOwner != null)
				{
					scheduleAppointment.Owner = this.CurrentOwner.Value;
				}
				this.a = AddAction.Typing;
				this.a.Add(scheduleAppointment);
				if (this.a.Contains(scheduleAppointment))
				{
					if (scheduleAppointment.c() < 24)
					{
						this.EnsureVisible(this.a.Start);
					}
					this.e = scheduleAppointment;
					this.n = true;
					this.c(scheduleAppointment);
					if (this.a == ScheduleView.DayView)
					{
						this.a(null);
						this.o();
					}
					else if (this.a == ScheduleView.WeekView)
					{
						this.q();
					}
					else
					{
						this.x();
					}
					JNSAU jnsau = this.a(scheduleAppointment);
					if (jnsau != null)
					{
						this.a(jnsau, e.KeyChar.ToString());
					}
					base.Invalidate();
				}
			}
		}

		// Token: 0x06000292 RID: 658 RVA: 0x0001C174 File Offset: 0x0001A374
		private bool d(Point A_1)
		{
			bool flag = false;
			int interval = 50;
			if (this.a != ScheduleView.DayView)
			{
				if (this.Z && this.ap() && (this.a & AllowAppointmentDrag.OwnerChange) != AllowAppointmentDrag.None && this.c.Contains(A_1))
				{
					flag = true;
					interval = 500;
				}
			}
			else if (base.Bounds.Contains(A_1) && (this.a == null || !this.a.Bounds.Contains(A_1)))
			{
				if (A_1.Y + this.n > this.i())
				{
					if (this.LastVisibleTime < new TimeSpan(this.DayEndHour, 0, 0) && (this.b.IsEmpty || A_1.Y - this.b.Y > 5))
					{
						this.W = true;
						this.X = true;
						flag = true;
					}
				}
				else if (A_1.Y - this.n <= this.g)
				{
					if ((this.b.IsEmpty || this.b.Y - A_1.Y > 5) && this.FirstVisibleTime > new TimeSpan(this.DayStartHour, 0, 0))
					{
						this.W = true;
						this.X = false;
						flag = true;
					}
				}
				else if (this.DayColumns > 0 && this.B < this.a.Count)
				{
					if (A_1.X - this.n <= this.p)
					{
						if (this.b.IsEmpty || this.b.X - A_1.X > 5)
						{
							this.W = false;
							this.X = false;
							flag = true;
						}
					}
					else if (A_1.X + this.n > this.h() && (this.b.IsEmpty || A_1.X - this.b.X > 5))
					{
						this.W = false;
						this.X = true;
						flag = true;
					}
				}
			}
			if (flag)
			{
				this.b = Point.Empty;
				if (this.d == null)
				{
					this.d = new System.Windows.Forms.Timer();
					this.d.Interval = interval;
					this.d.Tick += this.h;
					this.d.Start();
				}
				return true;
			}
			this.aE();
			this.W = false;
			this.X = false;
			if (this.ab && !this.a.Bounds.Contains(Cursor.Position))
			{
				this.a.b();
				this.a.b(true);
			}
			return false;
		}

		// Token: 0x06000293 RID: 659 RVA: 0x0001C436 File Offset: 0x0001A636
		private void g(object A_1, EventArgs A_2)
		{
			base.Invalidate();
		}

		// Token: 0x06000294 RID: 660 RVA: 0x0001C440 File Offset: 0x0001A640
		private void h(object A_1, EventArgs A_2)
		{
			if (this.a != ScheduleView.DayView)
			{
				this.aQ();
				return;
			}
			if (this.W)
			{
				if (this.X)
				{
					base.o().d(base.o().j() + 1);
					return;
				}
				base.o().d(base.o().j() - 1);
				return;
			}
			else
			{
				if (this.X)
				{
					base.n().d(base.n().j() + 1);
					return;
				}
				base.n().d(base.n().j() - 1);
				return;
			}
		}

		// Token: 0x06000295 RID: 661 RVA: 0x0001C4D8 File Offset: 0x0001A6D8
		internal new bool a(ScheduleHourRangeCollection A_1, DateTime A_2, TimeSpan A_3)
		{
			DateRange a_ = new DateRange(A_2, A_2.Add(A_3));
			if (A_1 != null)
			{
				foreach (object obj in A_1)
				{
					ScheduleHourRange scheduleHourRange = (ScheduleHourRange)obj;
					if (JNSW.a(a_, scheduleHourRange.DayOfWeek, scheduleHourRange))
					{
						return scheduleHourRange.IsWorkingTime;
					}
				}
			}
			return A_2 >= A_2.Date.Add(this.c) && A_2.Add(A_3) <= A_2.Date.Add(this.d) && (JNSW.a(A_2.DayOfWeek) & this.a) != (ScheduleDayOfWeek)0;
		}

		// Token: 0x06000296 RID: 662 RVA: 0x0001C5B0 File Offset: 0x0001A7B0
		private new void a(Point A_1, ScheduleAppointmentOwner A_2, bool A_3)
		{
			if (this.a.Bounds.Contains(A_1))
			{
				this.e(Cursor.Position);
				return;
			}
			DateTime dateTime = this.a(A_1);
			if (!dateTime.Equals(DateTime.MinValue))
			{
				this.h = dateTime;
				if (this.a == DragType.ResizeLeft)
				{
					if (this.ap() && A_2 != null && !A_2.a(this.b.Owner))
					{
						return;
					}
					dateTime = this.a(dateTime, this.b);
					this.b.StartTime = dateTime;
					return;
				}
				else if (this.a == DragType.ResizeRight)
				{
					if (this.ap() && A_2 != null && !A_2.a(this.b.Owner))
					{
						return;
					}
					dateTime = this.b(dateTime.AddMinutes((double)this.f), this.b);
					this.b.EndTime = dateTime;
					return;
				}
				else
				{
					ScheduleAppointmentOwner scheduleAppointmentOwner = null;
					if (this.ap())
					{
						scheduleAppointmentOwner = this.c(A_1.X, A_1.Y);
					}
					TimeSpan a_ = this.b.b;
					if (a_.TotalHours >= 24.0 && this.ShowAllDayArea)
					{
						a_ = new TimeSpan(0, this.f, 0);
					}
					dateTime = this.a(dateTime, this.b, a_, scheduleAppointmentOwner);
					if (dateTime != this.c || (scheduleAppointmentOwner != null && scheduleAppointmentOwner.Value != null && !scheduleAppointmentOwner.Equals(this.b.Owner)))
					{
						TimeSpan value = dateTime.Subtract(this.c);
						this.c = this.c.Add(value);
						List<ScheduleAppointment> list = new List<ScheduleAppointment>();
						foreach (object obj in this.a)
						{
							ScheduleAppointment item = (ScheduleAppointment)obj;
							list.Add(item);
						}
						bool flag = false;
						foreach (ScheduleAppointment scheduleAppointment in list)
						{
							if (this.ap() && scheduleAppointmentOwner != null && (scheduleAppointmentOwner.Value != scheduleAppointment.Owner || (scheduleAppointmentOwner.Value != null && !scheduleAppointmentOwner.Value.Equals(scheduleAppointment.d))))
							{
								flag = true;
								scheduleAppointment.Owner = scheduleAppointmentOwner.Value;
							}
							DateTime dateTime2 = scheduleAppointment.StartTime.Add(value);
							TimeSpan timeSpan;
							if (scheduleAppointment.b.TotalHours >= 24.0 && this.ShowAllDayArea)
							{
								timeSpan = new TimeSpan(0, this.f, 0);
							}
							else
							{
								timeSpan = scheduleAppointment.b;
							}
							if (scheduleAppointment.c() >= 24 && scheduleAppointment.b.TotalHours < 24.0)
							{
								flag = true;
								scheduleAppointment.a(dateTime2, timeSpan, true);
							}
							else if (scheduleAppointment.d != dateTime2 || scheduleAppointment.c != dateTime2.Add(timeSpan))
							{
								flag = true;
								scheduleAppointment.a(dateTime2, timeSpan, false);
							}
						}
						if (A_3 && flag)
						{
							this.n = true;
							this.O = true;
						}
						base.Invalidate(true);
					}
				}
			}
		}

		// Token: 0x06000297 RID: 663 RVA: 0x0001C91C File Offset: 0x0001AB1C
		public bool IsWorkingTime(DateTime startTime, DateTime endTime, ScheduleAppointmentOwner owner)
		{
			TimeSpan timeSpan = endTime.Subtract(startTime);
			ScheduleHourRangeCollection a_ = this.a(new DateRange(startTime.Date, endTime.Date.AddDays(1.0)), owner);
			TimeSpan timeSpan2 = new TimeSpan(0, this.MinuteInterval, 0);
			DateTime a_2 = startTime;
			double num = timeSpan.TotalMinutes;
			while (num > 0.0)
			{
				if (!this.a(a_, a_2, timeSpan2))
				{
					return false;
				}
				num -= (double)this.MinuteInterval;
				a_2 = a_2.Add(timeSpan2);
			}
			return true;
		}

		// Token: 0x06000298 RID: 664 RVA: 0x0001C9AB File Offset: 0x0001ABAB
		public bool IsWorkingTime(DateTime startTime, DateTime endTime)
		{
			return this.IsWorkingTime(startTime, endTime, null);
		}

		// Token: 0x06000299 RID: 665 RVA: 0x0001C9B8 File Offset: 0x0001ABB8
		private new DateTime a(DateTime A_1, TimeSpan A_2, ScheduleAppointmentOwner A_3)
		{
			bool flag = false;
			while (!flag)
			{
				if (A_1 >= this.MaxDate)
				{
					return this.MaxDate;
				}
				DateTime dateTime = A_1;
				ScheduleHourRangeCollection a_ = this.a(new DateRange(A_1.Date, A_1.Date.AddDays(1.0)), A_3);
				TimeSpan timeSpan = new TimeSpan(0, this.MinuteInterval, 0);
				DateTime dateTime2 = dateTime;
				double num = A_2.TotalMinutes;
				flag = true;
				while (num > 0.0)
				{
					if (!this.a(a_, dateTime2, timeSpan))
					{
						TimeSpan timeOfDay = dateTime2.TimeOfDay;
						int num2 = timeOfDay.Hours * 60 + timeOfDay.Minutes / this.f * this.f;
						dateTime2 = dateTime2.Date.AddMinutes((double)num2).Add(timeSpan);
						flag = false;
						A_1 = dateTime2;
						break;
					}
					num -= (double)this.MinuteInterval;
					dateTime2 = dateTime2.Add(timeSpan);
				}
				if (flag)
				{
					return dateTime;
				}
			}
			return DateTime.MaxValue;
		}

		// Token: 0x0600029A RID: 666 RVA: 0x0001CAC3 File Offset: 0x0001ACC3
		public DateTime FindFreeTimeSlot(DateTime proposedDate, TimeSpan duration, bool onlyWorkingTime)
		{
			return this.FindFreeTimeSlot(proposedDate, duration, onlyWorkingTime, null);
		}

		// Token: 0x0600029B RID: 667 RVA: 0x0001CAD0 File Offset: 0x0001ACD0
		public DateTime FindFreeTimeSlot(DateTime proposedDate, TimeSpan duration, bool onlyWorkingTime, ScheduleAppointmentOwner owner)
		{
			if (!base.Created)
			{
				base.CreateControl();
			}
			DateTime dateTime = proposedDate;
			if (onlyWorkingTime)
			{
				dateTime = this.a(proposedDate, duration, owner);
			}
			object a_ = null;
			if (owner != null)
			{
				a_ = owner.Value;
			}
			if (dateTime == DateTime.MaxValue)
			{
				return dateTime;
			}
			ScheduleAppointment scheduleAppointment = this.a.a(dateTime, dateTime.Add(duration), a_);
			if (scheduleAppointment != null)
			{
				return this.FindFreeTimeSlot(scheduleAppointment.EndTime, duration, onlyWorkingTime, owner);
			}
			return dateTime;
		}

		// Token: 0x0600029C RID: 668 RVA: 0x0001CB44 File Offset: 0x0001AD44
		internal bool e(bool A_1)
		{
			long ticks = DateTime.Now.Ticks;
			DateTime dateTime = this.a[this.a.Count - 1].Date.AddDays(1.0);
			ScheduleAppointment scheduleAppointment = this.a.a(dateTime);
			if (scheduleAppointment != null)
			{
				DateTime date = scheduleAppointment.StartTime.Date;
				if (date != dateTime)
				{
					foreach (object obj in this.a)
					{
						ScheduleAppointment scheduleAppointment2 = (ScheduleAppointment)obj;
						ScheduleAppointment scheduleAppointment3 = scheduleAppointment2.RecurrencePattern.FindNextOccurrence(dateTime);
						if (scheduleAppointment3 != null)
						{
							if (scheduleAppointment3.StartTime < date)
							{
								date = scheduleAppointment3.StartTime.Date;
							}
							if (date == dateTime)
							{
								break;
							}
						}
					}
				}
				if (A_1)
				{
					this.a(date, false);
				}
				return true;
			}
			bool flag = false;
			DateTime dateTime2 = this.MaxDate;
			foreach (object obj2 in this.a)
			{
				ScheduleAppointment scheduleAppointment4 = (ScheduleAppointment)obj2;
				ScheduleAppointment scheduleAppointment5 = scheduleAppointment4.RecurrencePattern.FindNextOccurrence(dateTime);
				if (scheduleAppointment5 != null)
				{
					if (scheduleAppointment5.StartTime < dateTime2)
					{
						dateTime2 = scheduleAppointment5.StartTime.Date;
						flag = true;
					}
					if (dateTime2 == dateTime)
					{
						break;
					}
				}
			}
			if (A_1 && flag)
			{
				this.a(dateTime2, false);
			}
			return flag;
		}

		// Token: 0x0600029D RID: 669 RVA: 0x0001CCFC File Offset: 0x0001AEFC
		internal bool f(bool A_1)
		{
			long ticks = DateTime.Now.Ticks;
			DateTime dateTime = this.a[0].Date.AddDays(-1.0);
			ScheduleAppointment scheduleAppointment = this.a.b(dateTime);
			if (scheduleAppointment != null)
			{
				DateTime date = scheduleAppointment.StartTime.Date;
				if (date != dateTime)
				{
					foreach (object obj in this.a)
					{
						ScheduleAppointment scheduleAppointment2 = (ScheduleAppointment)obj;
						ScheduleAppointment scheduleAppointment3 = scheduleAppointment2.RecurrencePattern.FindPreviousOccurrence(dateTime);
						if (scheduleAppointment3 != null)
						{
							if (scheduleAppointment3.StartTime > date && scheduleAppointment3.StartTime.Date <= dateTime)
							{
								date = scheduleAppointment3.StartTime.Date;
							}
							if (date == dateTime)
							{
								break;
							}
						}
					}
				}
				if (A_1)
				{
					this.a(date, true);
				}
				return true;
			}
			bool flag = false;
			DateTime dateTime2 = this.MaxDate;
			foreach (object obj2 in this.a)
			{
				ScheduleAppointment scheduleAppointment4 = (ScheduleAppointment)obj2;
				ScheduleAppointment scheduleAppointment5 = scheduleAppointment4.RecurrencePattern.FindPreviousOccurrence(dateTime);
				if (scheduleAppointment5 != null)
				{
					if (scheduleAppointment5.StartTime > dateTime2 && scheduleAppointment5.StartTime.Date <= dateTime)
					{
						dateTime2 = scheduleAppointment5.StartTime.Date;
						flag = true;
					}
					if (dateTime2 == dateTime)
					{
						break;
					}
				}
			}
			if (flag && A_1)
			{
				this.a(dateTime2, true);
			}
			return flag;
		}

		// Token: 0x0600029E RID: 670 RVA: 0x0001CEDC File Offset: 0x0001B0DC
		private new void a(DateTime A_1, bool A_2)
		{
			if (this.a == ScheduleView.DayView)
			{
				if (this.a.Count == 1)
				{
					this.Date = A_1;
					return;
				}
				int count = this.a.Count;
				this.a.a();
				if (A_2)
				{
					for (int i = 0; i < count; i++)
					{
						this.a.a(A_1.AddDays((double)i));
					}
				}
				else
				{
					for (int j = 0; j < count; j++)
					{
						this.a.a(A_1.AddDays((double)(-(double)j)));
					}
				}
				this.ad = true;
				this.z = true;
				this.OnDatesChanged(EventArgs.Empty);
				this.ad = false;
				this.A();
				this.n = true;
				this.@as();
			}
		}

		// Token: 0x0600029F RID: 671 RVA: 0x0001CF9C File Offset: 0x0001B19C
		internal new bool a(ScheduleAppointment A_1, AppointmentDragType A_2)
		{
			if (!this.B)
			{
				ScheduleAppointmentOwner a_ = null;
				if (this.ap())
				{
					a_ = this.a.a(A_1.Owner);
				}
				ScheduleHourRangeCollection a_2 = this.a(new DateRange(A_1.StartTime, A_1.EndTime), a_);
				if (A_2 == AppointmentDragType.StartTimeChange)
				{
					if (!this.a(a_2, A_1.StartTime, TimeSpan.Zero))
					{
						return false;
					}
				}
				else if (A_2 == AppointmentDragType.EndTimeChange && !this.a(a_2, A_1.EndTime, TimeSpan.Zero))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x060002A0 RID: 672 RVA: 0x0001D01C File Offset: 0x0001B21C
		internal void p(ScheduleAppointment A_1)
		{
			if (A_1 == null)
			{
				this.aA();
				this.c(null);
				this.a = null;
				return;
			}
			if (A_1 != null && this.a != null && A_1.StartTime == this.a.StartTime && A_1.EndTime == this.a.EndTime && this.a.Owner == A_1.Owner)
			{
				return;
			}
			this.aA();
			this.c(null);
			this.a = null;
			if (this.a == ScheduleView.DayView)
			{
				foreach (object obj in this.f)
				{
					JNSAU jnsau = (JNSAU)obj;
					if (jnsau.a().StartTime <= A_1.StartTime && jnsau.a().EndTime >= A_1.EndTime)
					{
						return;
					}
				}
			}
			this.a = A_1;
			this.aB();
		}

		// Token: 0x060002A1 RID: 673 RVA: 0x0001D130 File Offset: 0x0001B330
		private void g(bool A_1)
		{
			if (A_1 && this.a == ScheduleView.DayView)
			{
				if (this.a == null)
				{
					return;
				}
				if (this.a.Owner != null)
				{
					using (IEnumerator enumerator = this.a.b.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							object obj = enumerator.Current;
							JNSBC jnsbc = (JNSBC)obj;
							if (jnsbc.a().Value == this.a.Owner && jnsbc.a() == this.a.StartTime.Date)
							{
								this.a.a = new Rectangle(jnsbc.a.X + 1 + 5, this.a.Bounds.Bottom - 1 - this.n, this.a.c - 10, this.n);
								break;
							}
						}
						return;
					}
				}
				using (IEnumerator enumerator2 = this.a.a.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						object obj2 = enumerator2.Current;
						JNSAY jnsay = (JNSAY)obj2;
						if (jnsay.a() == this.a.StartTime.Date)
						{
							this.a.a = new Rectangle(jnsay.a.X + 1 + 5, jnsay.a.Bottom - 1 - this.n, jnsay.a.Width - 10, this.n);
							break;
						}
					}
					return;
				}
			}
			foreach (object obj3 in this.a)
			{
				JNSAY jnsay2 = (JNSAY)obj3;
				if ((jnsay2.a() == null || jnsay2.a().Value == this.a.d) && jnsay2.a() == this.a.StartTime.Date)
				{
					if (this.a == ScheduleView.DayView)
					{
						using (IEnumerator enumerator4 = jnsay2.a().GetEnumerator())
						{
							while (enumerator4.MoveNext())
							{
								object obj4 = enumerator4.Current;
								JNSBC jnsbc2 = (JNSBC)obj4;
								if (jnsbc2.a() == this.a.StartTime)
								{
									this.a.a = new Rectangle(jnsbc2.a.X + 1, jnsbc2.a.Y - 1, jnsbc2.a.Width - 11, jnsbc2.a.Height);
									break;
								}
							}
							continue;
						}
					}
					this.a.a = new Rectangle(jnsay2.a.X + 4, jnsay2.a.Bottom - 1 - this.n, jnsay2.a.Width - 8, this.n);
				}
			}
		}

		// Token: 0x060002A2 RID: 674 RVA: 0x0001D4C4 File Offset: 0x0001B6C4
		private void i(object A_1, EventArgs A_2)
		{
			this.aA();
			if (this.a == null)
			{
				return;
			}
			bool flag = this.a.Duration.TotalDays >= 1.0;
			this.a = new JNSAU(this.a, this.n, (int)this.Interval, flag, this.a, this.a.StartTime, this, this.UseCompatibleTextRendering);
			this.a.a = this.DayFont;
			this.a.b = true;
			this.g(flag);
			base.Invalidate(true);
		}

		// Token: 0x060002A3 RID: 675 RVA: 0x0001D563 File Offset: 0x0001B763
		internal void aA()
		{
			if (this.b != null)
			{
				this.b.Stop();
				this.b.Tick -= this.i;
				this.b.Dispose();
				this.b = null;
			}
		}

		// Token: 0x060002A4 RID: 676 RVA: 0x0001D5A4 File Offset: 0x0001B7A4
		internal void aB()
		{
			this.aA();
			this.b = new System.Windows.Forms.Timer();
			this.b.Interval = 2000;
			this.b.Tick += this.i;
			this.b.Start();
		}

		// Token: 0x060002A5 RID: 677 RVA: 0x0001D5F4 File Offset: 0x0001B7F4
		internal new void a(ScheduleAppointment A_1, DateTime A_2, Point A_3)
		{
			this.f = true;
			if (this.a == DragType.Move)
			{
				if ((this.a & AllowAppointmentDrag.Move) == AllowAppointmentDrag.None)
				{
					return;
				}
			}
			else if ((this.a & AllowAppointmentDrag.Resize) == AllowAppointmentDrag.None)
			{
				return;
			}
			if (!this.a.Contains(A_1))
			{
				this.a.Add(A_1);
			}
			AppointmentDragType appointmentDragType = AppointmentDragType.Move;
			if (this.a == DragType.ResizeLeft)
			{
				appointmentDragType = AppointmentDragType.StartTimeChange;
				if (!this.a(this.b, appointmentDragType))
				{
					return;
				}
			}
			else if (this.a == DragType.ResizeRight)
			{
				appointmentDragType = AppointmentDragType.EndTimeChange;
				if (!this.a(this.b, appointmentDragType))
				{
					return;
				}
			}
			for (int i = 0; i < this.a.Count; i++)
			{
				ScheduleAppointment scheduleAppointment = this.a[i];
				AppointmentDragEventArgs appointmentDragEventArgs = new AppointmentDragEventArgs(scheduleAppointment, appointmentDragType);
				this.OnAppointmentDrag(appointmentDragEventArgs);
				if (appointmentDragEventArgs.Cancel)
				{
					this.a.Remove(scheduleAppointment);
					i--;
				}
			}
			if (this.a.Count == 0)
			{
				return;
			}
			this.d = false;
			ArrayList arrayList = new ArrayList(this.a);
			this.a = A_1.StartTime;
			this.b = A_1.EndTime;
			this.a = A_1.Duration;
			this.a = this.b(A_1.d);
			this.b = Point.Empty;
			this.c = A_1.d;
			this.d = this.c;
			this.b = false;
			JNSW.a(this);
			this.D = false;
			this.c = true;
			this.e = false;
			bool allowDrop = this.AllowDrop;
			this.b = new TimeSpan(0, 0, 0);
			JNSW.a(this, true);
			if (this.a == DragType.Move)
			{
				if (this.a == ScheduleView.DayView)
				{
					A_3 = base.PointToClient(A_3);
					if (A_1.a.TotalDays < 1.0)
					{
						DateTime dateTime = this.a(A_3);
						if (dateTime != DateTime.MinValue)
						{
							this.b = A_1.d.Subtract(dateTime);
						}
					}
				}
				if (Control.ModifierKeys == Keys.Control && (this.a & AllowAppointmentDrag.Copy) != AllowAppointmentDrag.None)
				{
					this.a = new ArrayList();
					foreach (object obj in this.a)
					{
						ScheduleAppointment scheduleAppointment2 = (ScheduleAppointment)obj;
						scheduleAppointment2.a(this.b.d);
						ScheduleAppointment scheduleAppointment3 = scheduleAppointment2.a();
						AppointmentCopiedCancelEventArgs appointmentCopiedCancelEventArgs = new AppointmentCopiedCancelEventArgs(scheduleAppointment2, scheduleAppointment3);
						this.OnCopyingAppointment(appointmentCopiedCancelEventArgs);
						if (!appointmentCopiedCancelEventArgs.Cancel)
						{
							if (scheduleAppointment2 == this.b)
							{
								this.b = scheduleAppointment3;
							}
							this.a.c(scheduleAppointment3);
							this.a.Add(scheduleAppointment3);
							this.b(scheduleAppointment2, scheduleAppointment3);
							this.b = true;
							this.a = true;
						}
					}
					if (this.b)
					{
						this.a.a();
						foreach (object obj2 in this.a)
						{
							ScheduleAppointment appointment = (ScheduleAppointment)obj2;
							this.a.Add(appointment);
						}
						this.n = true;
						this.O = true;
						base.Invalidate();
					}
				}
				else
				{
					foreach (object obj3 in this.a)
					{
						ScheduleAppointment scheduleAppointment4 = (ScheduleAppointment)obj3;
						scheduleAppointment4.a(this.b.d);
					}
				}
				AppointmentDragHelper data = new AppointmentDragHelper(this.b);
				base.DoDragDrop(data, DragDropEffects.All);
			}
			else
			{
				this.a.a();
				this.c = A_1;
				this.m(A_1);
				A_1.a(this.b.d);
				AppointmentDragHelper data2 = new AppointmentDragHelper(this.b);
				base.DoDragDrop(data2, DragDropEffects.Move);
			}
			if (this.H() != null)
			{
				this.H().q = false;
			}
			if (!this.f)
			{
				this.e = false;
				ArrayList arrayList2 = new ArrayList();
				foreach (object obj4 in this.a)
				{
					ScheduleAppointment value = (ScheduleAppointment)obj4;
					arrayList2.Add(value);
				}
				foreach (object obj5 in arrayList2)
				{
					ScheduleAppointment scheduleAppointment5 = (ScheduleAppointment)obj5;
					scheduleAppointment5.c(true);
				}
				this.e = true;
			}
			long num = DateTime.Now.Ticks;
			JNSW.a(this, allowDrop);
			this.b = Point.Empty;
			this.c = false;
			this.e = true;
			this.aE();
			this.aD();
			if (this.ap() && this.b.Owner != null)
			{
				this.CurrentOwner = this.b(this.b.Owner);
			}
			if (this.d && this.a(arrayList))
			{
				this.a.a();
				foreach (object obj6 in arrayList)
				{
					DateTime a_ = (DateTime)obj6;
					this.a.a(a_);
				}
				this.aR();
				this.@as();
			}
			if (this.a == DragType.Move)
			{
				this.c = null;
				this.a.Clear();
			}
			this.a = false;
			this.N = true;
			if (this.a == ScheduleView.DayView)
			{
				if ((int)this.b.a.TotalDays < 1)
				{
					this.h = this.b.d;
					this.f = this.h;
					this.a(new DateRange(this.h, this.b.c));
				}
				else
				{
					this.h = this.b.d.Date.Add(this.f);
					this.f = this.h;
					this.a(new DateRange(this.h, this.h.AddMinutes((double)this.f)));
				}
			}
			else
			{
				this.h = this.b.d.Date;
				this.f = this.h;
				if (this.b.c.TimeOfDay.TotalMinutes > 0.0)
				{
					this.a(new DateRange(this.h, this.b.c.Date.AddDays(1.0)));
				}
				else
				{
					this.a(new DateRange(this.h, this.b.c.Date));
				}
			}
			this.A();
			if (this.a == ScheduleView.DayView)
			{
				this.f(null);
			}
			base.Invalidate();
			this.b = false;
			this.a = null;
			this.V = false;
			this.b = null;
			num = DateTime.Now.Ticks - num;
		}

		// Token: 0x060002A6 RID: 678 RVA: 0x0001DD88 File Offset: 0x0001BF88
		private void g(int A_1, int A_2)
		{
			Rectangle rectangle = new Rectangle(this.p - 4, base.ClientRectangle.Top, this.h() - (this.p - 4), base.ClientRectangle.Height);
			if (!rectangle.Contains(A_1, A_2))
			{
				this.h(-1);
				return;
			}
			A_1 -= this.p - 4;
			if (A_1 > 0)
			{
				int num = this.h() - (this.p - 4);
				int num2 = num / A_1;
				if (num2 > this.a.Count)
				{
					num2 = this.a.Count;
				}
				this.h(num / num2);
				return;
			}
			this.h(-1);
		}

		// Token: 0x060002A7 RID: 679 RVA: 0x0001DE34 File Offset: 0x0001C034
		private void h(int A_1)
		{
			if (A_1 != this.A)
			{
				int i = this.p - 4;
				int num = this.g + 2;
				int num2 = this.i() - num;
				Point start = Point.Empty;
				Point end = Point.Empty;
				if (this.A != -1)
				{
					while (i < this.h())
					{
						Rectangle rc = new Rectangle(i, num, 1, num + num2);
						base.Invalidate(rc, true);
						i += this.A;
					}
				}
				this.A = A_1;
				i = this.p - 4;
				if (this.A != -1)
				{
					while (i < this.h())
					{
						start = base.PointToScreen(new Point(i, num));
						end = base.PointToScreen(new Point(i, num + num2));
						if (i > this.p - 4 && i <= base.ClientRectangle.Right - this.A)
						{
							ControlPaint.DrawReversibleLine(start, end, SystemColors.ControlDark);
						}
						i += this.A;
					}
				}
			}
		}

		// Token: 0x060002A8 RID: 680 RVA: 0x0001DF28 File Offset: 0x0001C128
		private new void a(TimeSpan A_1, ScheduleAppointmentOwner A_2)
		{
			this.c = this.c.Add(A_1);
			ArrayList arrayList = new ArrayList();
			foreach (object obj in this.a)
			{
				ScheduleAppointment value = (ScheduleAppointment)obj;
				arrayList.Add(value);
			}
			foreach (object obj2 in arrayList)
			{
				ScheduleAppointment scheduleAppointment = (ScheduleAppointment)obj2;
				DateTime dateTime = scheduleAppointment.StartTime.Add(A_1);
				DateTime dateTime2 = dateTime.Add(scheduleAppointment.Duration);
				object newOwner;
				if (A_2 != null)
				{
					newOwner = A_2.Value;
				}
				else
				{
					newOwner = scheduleAppointment.Owner;
				}
				DroppingAppointmentEventArgs droppingAppointmentEventArgs = new DroppingAppointmentEventArgs(scheduleAppointment, dateTime, dateTime2, newOwner);
				if (!this.c)
				{
					this.OnDroppingAppointment(droppingAppointmentEventArgs);
				}
				if (!droppingAppointmentEventArgs.Cancel)
				{
					if (this.ap())
					{
						object obj3 = scheduleAppointment.d;
						scheduleAppointment.d = A_2.Value;
						scheduleAppointment.a(dateTime, dateTime2, A_2.Value);
						if (scheduleAppointment.DataRow != null)
						{
							scheduleAppointment.d = obj3;
							scheduleAppointment.Owner = A_2.Value;
						}
						if (!A_2.a(scheduleAppointment.d))
						{
							this.n = true;
						}
					}
					else
					{
						scheduleAppointment.Move(dateTime, dateTime2);
					}
					if (scheduleAppointment.d != dateTime)
					{
						scheduleAppointment.c(true);
						this.a(scheduleAppointment.a, scheduleAppointment, EditType.Change);
					}
					AppointmentEventArgs appointmentEventArgs = new AppointmentEventArgs(scheduleAppointment);
					this.OnAppointmentDropped(appointmentEventArgs);
				}
				else
				{
					scheduleAppointment.c(true);
					this.a(scheduleAppointment.a, scheduleAppointment, EditType.Change);
				}
				this.n = true;
			}
		}

		// Token: 0x060002A9 RID: 681 RVA: 0x0001E11C File Offset: 0x0001C31C
		private bool h(int A_1, int A_2)
		{
			Size dragSize = SystemInformation.DragSize;
			Rectangle rectangle = new Rectangle(this.a.X - dragSize.Width, this.a.Y - dragSize.Height, dragSize.Width * 2, dragSize.Height * 2);
			return !rectangle.Contains(A_1, A_2);
		}

		// Token: 0x060002AA RID: 682 RVA: 0x0001E17C File Offset: 0x0001C37C
		private new DateTime a(DateTime A_1, ScheduleAppointment A_2)
		{
			if (A_1 > A_2.EndTime.AddMinutes((double)(-(double)this.f)))
			{
				return A_2.EndTime.AddMinutes((double)(-(double)this.f));
			}
			if (!this.B)
			{
				ScheduleAppointmentOwner a_ = null;
				if (this.ap())
				{
					a_ = this.a.a(A_2.Owner);
				}
				ScheduleHourRangeCollection a_2 = this.a(new DateRange(A_1.Date, A_1.Date.AddDays(1.0)), a_);
				if (!this.a(a_2, A_1, TimeSpan.Zero))
				{
					return this.a(A_1.AddMinutes((double)this.f), this.b);
				}
			}
			return A_1;
		}

		// Token: 0x060002AB RID: 683 RVA: 0x0001E23C File Offset: 0x0001C43C
		private new DateTime b(DateTime A_1, ScheduleAppointment A_2)
		{
			if (A_1 <= A_2.StartTime.AddMinutes((double)this.f))
			{
				return A_2.StartTime.AddMinutes((double)this.f);
			}
			if (!this.B)
			{
				ScheduleAppointmentOwner a_ = null;
				if (this.ap())
				{
					a_ = this.a.a(A_2.Owner);
				}
				ScheduleHourRangeCollection a_2 = this.a(new DateRange(A_1.Date, A_1.Date.AddDays(1.0)), a_);
				if (!this.a(a_2, A_1, TimeSpan.Zero))
				{
					return this.b(A_1.AddMinutes((double)(-(double)this.f)), this.b);
				}
			}
			return A_1;
		}

		// Token: 0x060002AC RID: 684 RVA: 0x0001E2FC File Offset: 0x0001C4FC
		private new DateTime a(DateTime A_1, TimeSpan A_2, TimeSpan A_3, ScheduleAppointmentOwner A_4)
		{
			DateTime dateTime = A_1.Add(A_2);
			if (this.a == ScheduleView.DayView && dateTime.TimeOfDay.TotalMinutes % (double)this.f != 0.0)
			{
				int num = (int)(dateTime.TimeOfDay.TotalMinutes / (double)this.f);
				dateTime = dateTime.Date.AddMinutes((double)(num * this.f));
			}
			if (!this.B)
			{
				ScheduleHourRangeCollection a_ = this.a(new DateRange(A_1.Date, A_1.Add(A_3).Date.AddDays(1.0)), A_4);
				TimeSpan timeSpan = new TimeSpan(0, this.MinuteInterval, 0);
				DateTime a_2 = dateTime;
				double num2 = A_3.TotalMinutes;
				while (num2 > 0.0)
				{
					if (!this.a(a_, a_2, timeSpan))
					{
						if (A_2 != TimeSpan.Zero)
						{
							return this.a(A_1, TimeSpan.Zero, A_3, A_4);
						}
						return this.c;
					}
					else
					{
						num2 -= (double)this.MinuteInterval;
						a_2 = a_2.Add(timeSpan);
					}
				}
			}
			return dateTime;
		}

		// Token: 0x060002AD RID: 685 RVA: 0x0001E428 File Offset: 0x0001C628
		private void aC()
		{
			if (this.b)
			{
				this.a.a();
				foreach (object obj in this.a)
				{
					ScheduleAppointment scheduleAppointment = (ScheduleAppointment)obj;
					scheduleAppointment.a(scheduleAppointment.a.StartTime, scheduleAppointment.a.EndTime, scheduleAppointment.a.Owner);
					this.a.Remove(scheduleAppointment);
					if (scheduleAppointment == this.b)
					{
						this.b = scheduleAppointment.a;
					}
					this.a.Add(scheduleAppointment.a);
				}
				this.a = false;
			}
			else
			{
				ArrayList arrayList = new ArrayList();
				foreach (object obj2 in this.a)
				{
					ScheduleAppointment value = (ScheduleAppointment)obj2;
					arrayList.Add(value);
				}
				foreach (object obj3 in arrayList)
				{
					ScheduleAppointment scheduleAppointment2 = (ScheduleAppointment)obj3;
					scheduleAppointment2.c(true);
				}
			}
			if (this.ap())
			{
				this.EnsureVisible(this.b.StartTime, this.b(this.b.Owner));
			}
			else
			{
				this.EnsureVisible(this.b.StartTime);
			}
			this.O = true;
			this.n = true;
			base.Invalidate();
		}

		// Token: 0x060002AE RID: 686 RVA: 0x0001E5F0 File Offset: 0x0001C7F0
		protected override void OnQueryContinueDrag(QueryContinueDragEventArgs e)
		{
			base.OnQueryContinueDrag(e);
			if (this.D)
			{
				if (e.EscapePressed)
				{
					this.A = -1;
					e.Action = DragAction.Cancel;
					return;
				}
				Point point = base.PointToClient(Cursor.Position);
				this.g(point.X, point.Y);
				this.a(Cursors.VSplit);
				return;
			}
			else
			{
				if (e.EscapePressed)
				{
					this.a(null);
					e.Action = DragAction.Cancel;
					this.aC();
					return;
				}
				if (e.Action != DragAction.Continue)
				{
					if (e.Action == DragAction.Drop)
					{
						Point pt = Cursor.Position;
						pt = base.PointToClient(pt);
						if (!base.ClientRectangle.Contains(pt))
						{
							this.f = false;
							this.c = false;
							return;
						}
						this.f = true;
					}
					this.a(null);
				}
				Point point2 = Cursor.Position;
				point2 = base.PointToClient(point2);
				bool a_ = true;
				if (this.d(point2))
				{
					if (this.a != ScheduleView.DayView)
					{
						return;
					}
					a_ = false;
				}
				ScheduleAppointmentOwner scheduleAppointmentOwner = this.c(point2.X, point2.Y);
				if (scheduleAppointmentOwner != null && (this.a & AllowAppointmentDrag.OwnerChange) == AllowAppointmentDrag.None && !scheduleAppointmentOwner.a(this.b.Owner))
				{
					return;
				}
				if (base.ClientRectangle.Contains(point2))
				{
					if (this.a == ScheduleView.DayView)
					{
						this.a(point2, scheduleAppointmentOwner, a_);
					}
					else
					{
						DateTime a_2 = this.c(point2);
						if (a_2.Equals(DateTime.MinValue))
						{
							return;
						}
						this.h = a_2.Date;
						if (this.a == DragType.Move)
						{
							a_2 = this.h.Add(this.a.TimeOfDay);
						}
						this.b(a_2, scheduleAppointmentOwner);
					}
				}
				if (this.b && base.ClientRectangle.Contains(point2.X, point2.Y))
				{
					if (Control.ModifierKeys != Keys.Control && !this.V)
					{
						this.a.a();
						foreach (object obj in this.a)
						{
							ScheduleAppointment scheduleAppointment = (ScheduleAppointment)obj;
							this.a.Remove(scheduleAppointment);
							scheduleAppointment.a.a(scheduleAppointment.StartTime, scheduleAppointment.EndTime, scheduleAppointment.Owner);
							if (scheduleAppointment == this.b)
							{
								this.b = scheduleAppointment.a;
							}
							this.a.Add(scheduleAppointment.a);
						}
						this.n = true;
						this.O = true;
						base.Invalidate();
						this.V = true;
						this.a = false;
						return;
					}
					if (this.V && Control.ModifierKeys == Keys.Control)
					{
						this.a.a();
						for (int i = 0; i < this.a.Count; i++)
						{
							ScheduleAppointment scheduleAppointment2 = (ScheduleAppointment)this.a[i];
							scheduleAppointment2.a(scheduleAppointment2.a.StartTime, scheduleAppointment2.a.EndTime, scheduleAppointment2.a.Owner);
							scheduleAppointment2.a.c(false);
							if (scheduleAppointment2.a == this.b)
							{
								this.b = scheduleAppointment2;
							}
							this.a.c(scheduleAppointment2);
							this.SelectedAppointments.Add(scheduleAppointment2);
						}
						this.n = true;
						this.O = true;
						base.Invalidate();
						this.V = false;
						this.a = true;
					}
				}
				return;
			}
		}

		// Token: 0x060002AF RID: 687 RVA: 0x0001E98C File Offset: 0x0001CB8C
		protected override void OnDragLeave(EventArgs e)
		{
			Point pt = base.PointToClient(Cursor.Position);
			if (!base.ClientRectangle.Contains(pt))
			{
				base.OnDragLeave(e);
				if (this.c)
				{
					if (this.b)
					{
						this.a.a();
						foreach (object obj in this.a)
						{
							ScheduleAppointment scheduleAppointment = (ScheduleAppointment)obj;
							scheduleAppointment.a(scheduleAppointment.a.StartTime, scheduleAppointment.a.EndTime, scheduleAppointment.a.Owner);
							this.a.Remove(scheduleAppointment);
							if (scheduleAppointment == this.b)
							{
								this.b = scheduleAppointment.a;
							}
							this.a.Add(scheduleAppointment.a);
						}
						this.V = true;
						this.a = false;
					}
					else
					{
						foreach (object obj2 in this.a)
						{
							ScheduleAppointment scheduleAppointment2 = (ScheduleAppointment)obj2;
							scheduleAppointment2.c(false);
						}
					}
					this.c = this.d;
					this.O = true;
					this.n = true;
					base.Invalidate();
				}
			}
		}

		// Token: 0x060002B0 RID: 688 RVA: 0x0001EB08 File Offset: 0x0001CD08
		private new void b(DateTime A_1, ScheduleAppointmentOwner A_2)
		{
			if (this.a == DragType.ResizeRight)
			{
				DateTime dateTime = A_1.AddDays(1.0);
				if (dateTime != this.b.EndTime.Date)
				{
					if (dateTime < this.b.StartTime)
					{
						this.b.EndTime = this.b.StartTime;
					}
					else
					{
						this.b.EndTime = dateTime;
					}
					if (this.a == ScheduleView.MonthView)
					{
						this.x();
						return;
					}
					this.q();
					return;
				}
			}
			else if (this.a == DragType.ResizeLeft)
			{
				DateTime dateTime2 = A_1;
				if (dateTime2 != this.b.StartTime.Date)
				{
					if (dateTime2 > this.b.EndTime)
					{
						this.b.StartTime = this.b.EndTime;
					}
					else
					{
						this.b.StartTime = dateTime2;
					}
					if (this.a == ScheduleView.MonthView)
					{
						this.x();
						return;
					}
					this.q();
					return;
				}
			}
			else
			{
				this.c(A_1, A_2);
			}
		}

		// Token: 0x060002B1 RID: 689 RVA: 0x0001EC18 File Offset: 0x0001CE18
		private void c(DateTime A_1, ScheduleAppointmentOwner A_2)
		{
			DateTime dateTime = A_1;
			if (!this.ap())
			{
				if (dateTime.Date != this.c.Date)
				{
					TimeSpan a_ = dateTime.Subtract(this.c);
					this.a(a_, A_2);
					base.Invalidate();
					return;
				}
			}
			else if (dateTime.Date != this.c.Date || this.b.Owner != A_2.Value)
			{
				TimeSpan a_2 = dateTime.Subtract(this.c);
				this.a(a_2, A_2);
			}
		}

		// Token: 0x060002B2 RID: 690 RVA: 0x0001ECA8 File Offset: 0x0001CEA8
		private void e(Point A_1)
		{
			A_1 = this.a.PointToClient(A_1);
			if (!this.ap())
			{
				using (IEnumerator enumerator = this.a.a.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						JNSAY jnsay = (JNSAY)obj;
						if (jnsay.a.Contains(A_1))
						{
							if (this.a == DragType.ResizeRight)
							{
								this.b.EndTime = jnsay.a().AddHours((double)this.DayEndHour);
							}
							else if (this.a == DragType.ResizeLeft)
							{
								this.b.StartTime = jnsay.a().AddHours((double)this.DayStartHour);
							}
							else if (this.b.d != jnsay.a() || this.b.c() < 24)
							{
								this.c = jnsay.a().Date;
								foreach (object obj2 in this.a)
								{
									ScheduleAppointment scheduleAppointment = (ScheduleAppointment)obj2;
									int num = (int)scheduleAppointment.a.Date.Subtract(this.b.a.Date).TotalDays;
									DateTime startTime = jnsay.a().AddDays((double)num);
									int num2 = (int)scheduleAppointment.a.TotalDays;
									if (scheduleAppointment.a.TotalDays % 1.0 != 0.0)
									{
										num2++;
									}
									DateTime endTime = startTime.AddDays((double)num2);
									scheduleAppointment.Move(startTime, endTime);
									this.n = true;
									this.O = true;
									base.Invalidate();
								}
							}
						}
					}
					return;
				}
			}
			foreach (object obj3 in this.a.a)
			{
				JNSAY jnsay2 = (JNSAY)obj3;
				if (jnsay2.a.Contains(A_1))
				{
					ScheduleAppointmentOwner scheduleAppointmentOwner = this.c(A_1.X + base.ClientRectangle.Left + 1, this.g + 10);
					if (scheduleAppointmentOwner != null)
					{
						if (this.a == DragType.ResizeRight)
						{
							if (scheduleAppointmentOwner.a(this.b.Owner))
							{
								this.b.EndTime = jnsay2.a().AddDays(1.0);
							}
						}
						else if (this.a == DragType.ResizeLeft)
						{
							if (scheduleAppointmentOwner.a(this.b.Owner))
							{
								this.b.StartTime = jnsay2.a();
							}
						}
						else if (this.b.d != jnsay2.a() || this.b.c() < 24 || !scheduleAppointmentOwner.a(this.b.Owner))
						{
							this.c = jnsay2.a().Date;
							foreach (object obj4 in this.a)
							{
								ScheduleAppointment scheduleAppointment2 = (ScheduleAppointment)obj4;
								int num3 = (int)scheduleAppointment2.a.Date.Subtract(this.b.a.Date).TotalDays;
								scheduleAppointment2.Owner = scheduleAppointmentOwner.Value;
								DateTime startTime2 = jnsay2.a().AddDays((double)num3);
								int num4 = (int)scheduleAppointment2.a.TotalDays;
								if (scheduleAppointment2.a.TotalDays % 1.0 != 0.0)
								{
									num4++;
								}
								DateTime endTime2 = startTime2.AddDays((double)num4);
								scheduleAppointment2.Move(startTime2, endTime2);
								this.n = true;
								this.O = true;
								base.Invalidate();
							}
						}
					}
				}
			}
		}

		// Token: 0x060002B3 RID: 691 RVA: 0x0001F16C File Offset: 0x0001D36C
		private void aD()
		{
			if (this.a != DragType.Move)
			{
				AppointmentChange appointmentChange = AppointmentChange.EndTime;
				this.b.k = false;
				DateTime dateTime = this.b.c;
				if (this.a == DragType.ResizeLeft)
				{
					appointmentChange = AppointmentChange.StartTime;
					DateTime dateTime2 = this.b.d;
				}
				if (this.b.StartTime != this.a || this.b.EndTime != this.b)
				{
					DateTime dateTime3 = this.b.d;
					DateTime dateTime4 = this.b.c;
					this.b.d = this.a;
					this.b.c = this.b;
					this.b.a = this.a;
					bool flag = false;
					if (appointmentChange == AppointmentChange.StartTime)
					{
						AppointmentChangeCancelEventArgs appointmentChangeCancelEventArgs = new AppointmentChangeCancelEventArgs(this.b, AppointmentChange.StartTime, dateTime3);
						this.a(appointmentChangeCancelEventArgs);
						dateTime3 = (DateTime)appointmentChangeCancelEventArgs.ProposedValue;
						flag = appointmentChangeCancelEventArgs.Cancel;
					}
					else if (appointmentChange == AppointmentChange.EndTime)
					{
						AppointmentChangeCancelEventArgs appointmentChangeCancelEventArgs2 = new AppointmentChangeCancelEventArgs(this.b, AppointmentChange.EndTime, dateTime4);
						this.a(appointmentChangeCancelEventArgs2);
						dateTime4 = (DateTime)appointmentChangeCancelEventArgs2.ProposedValue;
						flag = appointmentChangeCancelEventArgs2.Cancel;
					}
					if (flag)
					{
						this.a(this.b.a, this.b, EditType.Change);
						this.n = true;
						this.@as();
						return;
					}
					this.b.d = dateTime3;
					this.b.c = dateTime4;
					this.n = true;
					this.a(this.b.a, this.b, EditType.Change);
					this.a(this.b, appointmentChange);
					return;
				}
			}
			else
			{
				ArrayList arrayList = new ArrayList();
				foreach (object obj in this.a)
				{
					ScheduleAppointment scheduleAppointment = (ScheduleAppointment)obj;
					scheduleAppointment.k = false;
					arrayList.Add(scheduleAppointment);
				}
				if (this.a)
				{
					this.e = false;
					foreach (object obj2 in this.a)
					{
						ScheduleAppointment a_ = (ScheduleAppointment)obj2;
						this.a.a(a_);
						this.b.a(a_);
					}
					this.e = true;
					using (IEnumerator enumerator3 = this.a.GetEnumerator())
					{
						while (enumerator3.MoveNext())
						{
							object obj3 = enumerator3.Current;
							ScheduleAppointment appointment = (ScheduleAppointment)obj3;
							this.a.Add(appointment);
						}
						goto IL_2F2;
					}
				}
				if (this.a != null)
				{
					foreach (object obj4 in this.a)
					{
						ScheduleAppointment scheduleAppointment2 = (ScheduleAppointment)obj4;
						scheduleAppointment2.f();
					}
				}
				IL_2F2:
				if (this.ap())
				{
					try
					{
						if (!this.a.a(this.b.d))
						{
							foreach (object obj5 in arrayList)
							{
								ScheduleAppointment scheduleAppointment3 = (ScheduleAppointment)obj5;
								this.n = true;
								this.a(scheduleAppointment3.a, scheduleAppointment3, EditType.Change);
							}
						}
					}
					catch
					{
					}
				}
				if (this.b.StartTime != this.a)
				{
					DateTime dateTime5 = this.b.d;
					TimeSpan timeSpan = this.a.Subtract(this.b.d);
					ScheduleAppointmentOwner a_2 = this.b(this.b.Owner);
					foreach (object obj6 in arrayList)
					{
						ScheduleAppointment scheduleAppointment4 = (ScheduleAppointment)obj6;
						DateTime dateTime6 = scheduleAppointment4.StartTime.Add(timeSpan);
						DateTime dateTime7 = dateTime6.Add(scheduleAppointment4.Duration);
						scheduleAppointment4.d = dateTime6;
						scheduleAppointment4.c = dateTime7;
						if (this.a != null)
						{
							scheduleAppointment4.d = this.a.Value;
						}
					}
					timeSpan = dateTime5.Subtract(this.a);
					if (this.a != ScheduleView.DayView)
					{
						this.a(timeSpan, this.CurrentOwner);
						return;
					}
					this.a(timeSpan, a_2);
					return;
				}
				else if (this.ap() && this.a != null && !this.a.a(this.b.d))
				{
					object owner = this.b.Owner;
					foreach (object obj7 in arrayList)
					{
						ScheduleAppointment scheduleAppointment5 = (ScheduleAppointment)obj7;
						scheduleAppointment5.d = this.a.Value;
						DroppingAppointmentEventArgs droppingAppointmentEventArgs = new DroppingAppointmentEventArgs(scheduleAppointment5, scheduleAppointment5.StartTime, scheduleAppointment5.EndTime, owner);
						this.OnDroppingAppointment(droppingAppointmentEventArgs);
						if (!droppingAppointmentEventArgs.Cancel)
						{
							if (scheduleAppointment5.DataRow != null)
							{
								scheduleAppointment5.Owner = owner;
								if (this.a.a(scheduleAppointment5.Owner))
								{
									this.n = true;
									this.a(scheduleAppointment5.a, scheduleAppointment5, EditType.Change);
								}
							}
							AppointmentEventArgs appointmentEventArgs = new AppointmentEventArgs(scheduleAppointment5);
							this.OnAppointmentDropped(appointmentEventArgs);
						}
						else
						{
							this.n = true;
							this.a(scheduleAppointment5.a, scheduleAppointment5, EditType.Change);
						}
					}
				}
			}
		}

		// Token: 0x060002B4 RID: 692 RVA: 0x0001F774 File Offset: 0x0001D974
		private void aE()
		{
			if (this.d != null)
			{
				try
				{
					this.d.Enabled = false;
					this.d.Tick -= this.h;
					this.d.Dispose();
					this.d = null;
				}
				catch
				{
				}
			}
		}

		// Token: 0x060002B5 RID: 693 RVA: 0x0001F7D4 File Offset: 0x0001D9D4
		private void aF()
		{
			if (this.v < this.g.Count)
			{
				for (int i = this.v; i < this.g.Count; i++)
				{
					JNSAU jnsau = (JNSAU)this.g[i];
					jnsau.a();
					this.g.RemoveAt(i);
					i--;
					if (this.a != null)
					{
						this.a.Invalidate();
					}
				}
			}
		}

		// Token: 0x060002B6 RID: 694 RVA: 0x0001F84C File Offset: 0x0001DA4C
		private void aG()
		{
			if (this.u < this.h.Count)
			{
				for (int i = this.u; i < this.h.Count; i++)
				{
					JNSAS jnsas = (JNSAS)this.h[i];
					jnsas.Dispose();
					this.h.RemoveAt(i);
					i--;
				}
			}
		}

		// Token: 0x060002B7 RID: 695 RVA: 0x0001F8B4 File Offset: 0x0001DAB4
		private void aH()
		{
			if (this.ah() < this.f.Count)
			{
				for (int i = this.ah(); i < this.f.Count; i++)
				{
					JNSAU jnsau = (JNSAU)this.f[i];
					jnsau.a();
					this.f.RemoveAt(i);
					i--;
				}
			}
		}

		// Token: 0x060002B8 RID: 696 RVA: 0x0001F91C File Offset: 0x0001DB1C
		protected override void OnClientResize()
		{
			base.OnClientResize();
			if (base.Created)
			{
				if (this.a != null)
				{
					this.a(null);
				}
				if (base.ClientRectangle.Width > 0 && base.ClientRectangle.Height > 0)
				{
					this.g = 0;
					if (this.a == ScheduleView.DayView)
					{
						this.f(null);
					}
					else
					{
						this.@as();
					}
				}
			}
			base.Invalidate();
		}

		// Token: 0x060002B9 RID: 697 RVA: 0x0001F98C File Offset: 0x0001DB8C
		internal new Color a(VisualStyle A_1)
		{
			if (JNSW.a(A_1) && !this.i.BackColorGradient.IsEmpty)
			{
				return this.i.BackColorGradient;
			}
			return this.i.BackColor;
		}

		// Token: 0x060002BA RID: 698 RVA: 0x0001F9D0 File Offset: 0x0001DBD0
		internal Color aI()
		{
			Color color = this.i.ForeColor;
			if (color == Color.Empty)
			{
				color = this.r();
			}
			return color;
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x060002BB RID: 699 RVA: 0x0001F9FE File Offset: 0x0001DBFE
		// (set) Token: 0x060002BC RID: 700 RVA: 0x0001FA06 File Offset: 0x0001DC06
		[Localizable(true)]
		[DefaultValue(true)]
		[Description("Specifies wheter the ScheduleAppointment´s StartTime and EndTime properties should be represented as clocks when the Schedule is in week or month views.")]
		[Category("Appointments")]
		public bool ShowTimeAsClocks
		{
			get
			{
				return this.Y;
			}
			set
			{
				if (this.Y != value)
				{
					this.Y = value;
					this.O = true;
					base.Invalidate();
				}
			}
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x060002BD RID: 701 RVA: 0x0001FA25 File Offset: 0x0001DC25
		// (set) Token: 0x060002BE RID: 702 RVA: 0x0001FA2D File Offset: 0x0001DC2D
		[Description("Indicates whether the owners' header should be displayed.")]
		[Category("Behavior")]
		[DefaultValue(true)]
		public bool ShowOwnersHeader
		{
			get
			{
				return this.Z;
			}
			set
			{
				if (this.Z != value)
				{
					this.Z = value;
					this.@as();
				}
			}
		}

		// Token: 0x060002BF RID: 703 RVA: 0x0001FA48 File Offset: 0x0001DC48
		internal bool q(ScheduleAppointment A_1)
		{
			AppointmentCancelEventArgs appointmentCancelEventArgs = new AppointmentCancelEventArgs(A_1);
			if (A_1.DataRow == null)
			{
				this.f(A_1);
				foreach (object obj in this.Fields)
				{
					ScheduleField scheduleField = (ScheduleField)obj;
					if (!this.b(scheduleField) && scheduleField.IncludeInCopy)
					{
						A_1.SetValue(scheduleField, A_1.MasterAppointment.GetValue(scheduleField));
					}
				}
			}
			this.OnCreatingRecurrenceException(appointmentCancelEventArgs);
			if (appointmentCancelEventArgs.Cancel)
			{
				A_1.a = RecurrenceState.Occurrence;
				if (A_1.b())
				{
					if (A_1.DataRow is IEditableObject)
					{
						((IEditableObject)A_1.DataRow).CancelEdit();
					}
					this.G = true;
					A_1.a(false);
					A_1.a = null;
					A_1.a = null;
				}
			}
			else
			{
				if (A_1.b())
				{
					if (A_1.DataRow is IEditableObject)
					{
						((IEditableObject)A_1.DataRow).EndEdit();
					}
					this.G = true;
					A_1.a(false);
					A_1.a = null;
					A_1.a = null;
				}
				if (!this.b.Contains(A_1))
				{
					this.b.c(A_1);
				}
				this.n = true;
				this.au();
			}
			return appointmentCancelEventArgs.Cancel;
		}

		// Token: 0x060002C0 RID: 704 RVA: 0x0001FBA0 File Offset: 0x0001DDA0
		internal void r(ScheduleAppointment A_1)
		{
			AppointmentEventArgs appointmentEventArgs = new AppointmentEventArgs(A_1);
			this.OnRecurrenceExceptionCreated(appointmentEventArgs);
		}

		// Token: 0x060002C1 RID: 705 RVA: 0x0001FBBB File Offset: 0x0001DDBB
		internal void s(ScheduleAppointment A_1)
		{
			if (this.b.Contains(A_1))
			{
				this.b.Remove(A_1);
			}
		}

		// Token: 0x060002C2 RID: 706 RVA: 0x0001FBD7 File Offset: 0x0001DDD7
		internal void t(ScheduleAppointment A_1)
		{
			if (!this.b.Contains(A_1))
			{
				this.b.Add(A_1);
			}
		}

		// Token: 0x060002C3 RID: 707 RVA: 0x0001FBF4 File Offset: 0x0001DDF4
		private void u(ScheduleAppointment A_1)
		{
			if (A_1.MasterAppointment != null && A_1.MasterAppointment.Reminder != null && !A_1.MasterAppointment.Reminder.b())
			{
				return;
			}
			if (A_1.Reminder.Enabled && A_1.Reminder.b())
			{
				DateTime t = A_1.a();
				if (t < this.k)
				{
					this.k = t;
					this.f = A_1;
					TimeSpan timeSpan = t.Subtract(DateTime.Now);
					if (timeSpan.TotalMinutes <= 0.0)
					{
						this.aJ();
						return;
					}
					if (this.c.Enabled)
					{
						this.c.Stop();
						this.l = DateTime.Now;
					}
					double num = (double)(timeSpan.Ticks / 10000L);
					if (num > 2147483647.0)
					{
						this.f = null;
						this.k = DateTime.Now.AddMilliseconds(2147483647.0);
						num = 2147483647.0;
					}
					if (num <= 0.0)
					{
						num = 1.0;
					}
					this.c.Interval = (int)num;
					this.c.Start();
					this.m = DateTime.Now;
				}
			}
		}

		// Token: 0x060002C4 RID: 708 RVA: 0x0001FD3C File Offset: 0x0001DF3C
		public void ResetReminders()
		{
			DateTime dateTime = DateTime.MaxValue;
			this.f = null;
			DateTime dateTime2 = DateTime.MaxValue;
			foreach (object obj in this.a)
			{
				ScheduleAppointment scheduleAppointment = (ScheduleAppointment)obj;
				if (scheduleAppointment.c())
				{
					ScheduleAppointment scheduleAppointment2 = scheduleAppointment;
					if (scheduleAppointment.a == RecurrenceState.Master)
					{
						scheduleAppointment2 = scheduleAppointment.b();
						if (scheduleAppointment2 == null)
						{
							continue;
						}
					}
					dateTime = scheduleAppointment2.a();
					if (dateTime < dateTime2)
					{
						dateTime2 = dateTime;
						this.f = scheduleAppointment2;
					}
				}
			}
			if (this.f != null)
			{
				if (dateTime2 <= DateTime.Now)
				{
					this.aJ();
					return;
				}
				this.u(this.f);
			}
		}

		// Token: 0x060002C5 RID: 709 RVA: 0x0001FE08 File Offset: 0x0001E008
		private void j(object A_1, EventArgs A_2)
		{
			this.c.Stop();
			if (this.f == null)
			{
				this.ResetReminders();
				return;
			}
			if (this.m >= this.l)
			{
				this.aJ();
			}
		}

		// Token: 0x060002C6 RID: 710 RVA: 0x0001FE40 File Offset: 0x0001E040
		private void aJ()
		{
			this.c.Stop();
			ScheduleAppointment scheduleAppointment = this.f;
			this.l = DateTime.Now;
			DateTime d = DateTime.MinValue;
			if (this.f.MasterAppointment != null && this.f.MasterAppointment.Reminder != null)
			{
				if (this.f.RecurrenceState != RecurrenceState.Exception)
				{
					d = this.f.MasterAppointment.RecurrencePattern.a();
					this.f.MasterAppointment.RecurrencePattern.b = DateTime.Now;
				}
				else
				{
					this.f.Reminder.a(false);
				}
			}
			else
			{
				this.f.Reminder.a(false);
			}
			this.k = DateTime.MaxValue;
			AppointmentEventArgs appointmentEventArgs = new AppointmentEventArgs(this.f);
			this.OnReminder(appointmentEventArgs);
			this.ResetReminders();
			if (scheduleAppointment.MasterAppointment == null)
			{
				scheduleAppointment.Reminder.a(true);
				this.h(scheduleAppointment);
				return;
			}
			if (d != DateTime.MinValue)
			{
				scheduleAppointment.MasterAppointment.RecurrencePattern.b = DateTime.MinValue;
				return;
			}
			scheduleAppointment.Reminder.a(true);
			this.h(scheduleAppointment);
		}

		// Token: 0x060002C7 RID: 711 RVA: 0x0001FF6C File Offset: 0x0001E16C
		internal void v(ScheduleAppointment A_1)
		{
			if (this.c == null)
			{
				return;
			}
			A_1.Reminder.a(true);
			if (A_1 == this.f)
			{
				this.f = null;
				this.ResetReminders();
				return;
			}
			if ((A_1.MasterAppointment != null || A_1.a == RecurrenceState.Master) && A_1.RecurrencePattern != null)
			{
				ScheduleAppointment scheduleAppointment;
				if (A_1.a == RecurrenceState.Master)
				{
					scheduleAppointment = A_1.b();
				}
				else
				{
					scheduleAppointment = A_1.MasterAppointment.b();
				}
				if (scheduleAppointment != null)
				{
					this.u(scheduleAppointment);
					return;
				}
			}
			else
			{
				this.u(A_1);
			}
		}

		// Token: 0x060002C8 RID: 712 RVA: 0x0001FFF0 File Offset: 0x0001E1F0
		internal void aK()
		{
			Office2007ControlRenderer a_ = null;
			if (base.VisualStyle == VisualStyle.Office2007)
			{
				a_ = Office2007SchemeInformation.GetControlRenderer(JNSW.a(base.Office2007ColorScheme), base.Office2007CustomColor);
			}
			this.AllDayAreaBackgroundStyle.a(base.VisualStyle, base.f(), base.Office2007ColorScheme, base.Office2007CustomColor, a_);
			this.WorkingHourBackgroundStyle.a(base.VisualStyle, base.f(), base.Office2007ColorScheme, base.Office2007CustomColor, a_);
			this.HourBackgroundStyle.a(base.VisualStyle, base.f(), base.Office2007ColorScheme, base.Office2007CustomColor, a_);
			this.SelectedFormatStyle.a(base.VisualStyle, base.f(), base.Office2007ColorScheme, base.Office2007CustomColor, a_);
			this.SelectedInactiveFormatStyle.a(base.VisualStyle, base.f(), base.Office2007ColorScheme, base.Office2007CustomColor, a_);
			this.AppointmentsFormatStyle.a(base.VisualStyle, base.f(), base.Office2007ColorScheme, base.Office2007CustomColor, a_);
			this.TimeNavigatorFormatStyle.a(base.VisualStyle, base.f(), base.Office2007ColorScheme, base.Office2007CustomColor, a_);
			this.HeadersFormatStyle.a(base.VisualStyle, base.f(), base.Office2007ColorScheme, base.Office2007CustomColor, a_);
			this.AlternatingMonthDaysFormatStyle.a(base.VisualStyle, base.f(), base.Office2007ColorScheme, base.Office2007CustomColor, a_);
		}

		// Token: 0x060002C9 RID: 713 RVA: 0x00020163 File Offset: 0x0001E363
		protected override void OnSystemColorsChanged(EventArgs e)
		{
			base.OnSystemColorsChanged(e);
			this.aK();
			base.Invalidate(true);
		}

		// Token: 0x060002CA RID: 714 RVA: 0x0002017C File Offset: 0x0001E37C
		internal void k(Graphics A_1)
		{
			if (this.N)
			{
				this.f(A_1);
				return;
			}
			if (this.O)
			{
				if (this.a == ScheduleView.DayView)
				{
					this.a(A_1);
					this.o();
					return;
				}
				if (this.a == ScheduleView.MonthView)
				{
					this.x();
					return;
				}
				this.q();
			}
		}

		// Token: 0x060002CB RID: 715 RVA: 0x000201D0 File Offset: 0x0001E3D0
		internal void aL()
		{
			if (base.ThemedAreas != ThemedArea.None && JNSAV.a(base.e()))
			{
				this.d(true);
				if (this.a == null)
				{
					this.a = new JNSV(base.VisualStyle, base.Office2007ColorScheme, base.Office2007CustomColor);
					return;
				}
			}
			else
			{
				this.d(false);
			}
		}

		// Token: 0x060002CC RID: 716 RVA: 0x00020226 File Offset: 0x0001E426
		internal JNSAW aM()
		{
			if (this.a == null)
			{
				this.a = new JNSAW(base.Office2007ColorScheme, base.Office2007CustomColor);
			}
			return this.a;
		}

		// Token: 0x060002CD RID: 717 RVA: 0x0002024D File Offset: 0x0001E44D
		internal JNSAU aN()
		{
			return this.a;
		}

		// Token: 0x060002CE RID: 718 RVA: 0x00020255 File Offset: 0x0001E455
		internal void c(JNSAU A_1)
		{
			if (this.a != A_1)
			{
				this.aA();
				this.a = A_1;
				base.Invalidate(true);
			}
		}

		// Token: 0x060002CF RID: 719 RVA: 0x00020274 File Offset: 0x0001E474
		protected override void OnPaint(PaintEventArgs e)
		{
			if (!base.Created)
			{
				base.OnPaint(e);
				return;
			}
			this.k(e.Graphics);
			this.aL();
			Region region = null;
			Region clip = null;
			DrawScheduleAreaEventArgs drawScheduleAreaEventArgs = new DrawScheduleAreaEventArgs(e.Graphics, this, OwnerDrawnArea.ControlBackground, base.ClientRectangle, null);
			this.a(drawScheduleAreaEventArgs);
			if (!drawScheduleAreaEventArgs.Handled)
			{
				this.a(e.Graphics, base.ClientRectangle, this.b, this.BackgroundImage, e.ClipRectangle);
			}
			if (this.a == ScheduleView.MonthView)
			{
				this.f(e.Graphics, e.ClipRectangle);
				this.j(e.Graphics);
			}
			else if (this.a == ScheduleView.WeekView)
			{
				this.g(e.Graphics, e.ClipRectangle);
			}
			else
			{
				int num = 0;
				if (!this.r && this.a.Count > 0)
				{
					int a_ = this.DayEndHour * (int)this.a - 1;
					num = this.a.a(0).a().a(a_).a.Bottom;
					if (base.ClientRectangle.Bottom > num)
					{
						Rectangle clientRectangle = base.ClientRectangle;
						clientRectangle.Height = num - base.ClientRectangle.Top;
						region = new Region(clientRectangle);
						clip = e.Graphics.Clip;
						e.Graphics.Clip = region;
					}
					else
					{
						num = 0;
					}
				}
				this.e(e.Graphics, e.ClipRectangle);
				this.a(e.Graphics, num);
				if (base.VisualStyle != VisualStyle.Office2007)
				{
					this.c(e.Graphics, e.ClipRectangle);
				}
			}
			this.a(e);
			if (base.VisualStyle == VisualStyle.Office2007)
			{
				this.l(e.Graphics);
			}
			if (region != null)
			{
				region.Dispose();
				e.Graphics.Clip = clip;
			}
			base.a(e.Graphics, this.a);
			this.am();
			base.OnPaint(e);
		}

		// Token: 0x060002D0 RID: 720 RVA: 0x00020470 File Offset: 0x0001E670
		internal new void a(Graphics A_1, OwnerDrawnArea A_2, object A_3, Rectangle A_4)
		{
			if (A_2 <= OwnerDrawnArea.OwnerHeader)
			{
				if (A_2 <= OwnerDrawnArea.DateHeader)
				{
					switch (A_2)
					{
					case OwnerDrawnArea.AllDayArea:
						if (this.a != null)
						{
							this.a.b(A_1, this.a.ClientRectangle);
							return;
						}
						return;
					case OwnerDrawnArea.Appointments:
					{
						ScheduleAppointment scheduleAppointment = A_3 as ScheduleAppointment;
						if (scheduleAppointment == null)
						{
							return;
						}
						JNSAU jnsau = this.a(scheduleAppointment);
						if (jnsau != null)
						{
							jnsau.d(A_1, false);
							return;
						}
						return;
					}
					case OwnerDrawnArea.AllDayArea | OwnerDrawnArea.Appointments:
						return;
					case OwnerDrawnArea.ControlBackground:
						this.a(A_1, base.ClientRectangle, this.b, this.BackgroundImage, base.ClientRectangle);
						return;
					default:
					{
						if (A_2 != OwnerDrawnArea.DateHeader)
						{
							return;
						}
						JNSBC jnsbc = A_3 as JNSBC;
						if (jnsbc != null)
						{
							this.a(A_1, jnsbc.a(), A_4, this.b(A_2, A_3), jnsbc.a(), true);
							return;
						}
						return;
					}
					}
				}
				else if (A_2 != OwnerDrawnArea.DayViewRow)
				{
					if (A_2 != OwnerDrawnArea.MonthViewDay)
					{
						if (A_2 != OwnerDrawnArea.OwnerHeader)
						{
							return;
						}
					}
					else
					{
						if (!(A_3 is JNSAY))
						{
							return;
						}
						Brush brush = this.a(A_2, A_3, A_4);
						this.a(A_1, A_3 as JNSAY, brush, A_4);
						if (brush != null)
						{
							brush.Dispose();
							return;
						}
						return;
					}
				}
				else
				{
					JNSBC jnsbc2 = A_3 as JNSBC;
					if (jnsbc2 != null)
					{
						ScheduleFormatStyle scheduleFormatStyle = new ScheduleFormatStyle(this.a);
						ScheduleFormatStyle a_ = scheduleFormatStyle.a(this.e);
						ScheduleFormatStyle scheduleFormatStyle2 = scheduleFormatStyle.a(this.l);
						ScheduleFormatStyle a_2 = scheduleFormatStyle2.a(this.m);
						this.a(A_1, jnsbc2, this.ak(), this.al(), scheduleFormatStyle, a_, scheduleFormatStyle2, a_2);
						return;
					}
					return;
				}
			}
			else if (A_2 <= OwnerDrawnArea.ScrollDayButton)
			{
				if (A_2 == OwnerDrawnArea.OwnerListItem)
				{
					A_1.FillRectangle(SystemBrushes.Menu, A_4);
					return;
				}
				if (A_2 != OwnerDrawnArea.ScrollDayButton)
				{
					return;
				}
			}
			else
			{
				if (A_2 == OwnerDrawnArea.TimeNavigator)
				{
					this.i(A_1);
					return;
				}
				if (A_2 != OwnerDrawnArea.WeekViewDay)
				{
					if (A_2 != OwnerDrawnArea.WeekHeader)
					{
						return;
					}
					JNSBC jnsbc3 = A_3 as JNSBC;
					if (jnsbc3 != null)
					{
						this.a(A_1, jnsbc3, false);
						return;
					}
					return;
				}
				else
				{
					if (A_3 is JNSAY)
					{
						this.a(A_1, A_3 as JNSAY, A_4);
						return;
					}
					return;
				}
			}
			this.a(A_1, this.Date, A_4, this.b(A_2, A_3), false, false);
		}

		// Token: 0x060002D1 RID: 721 RVA: 0x0002069C File Offset: 0x0001E89C
		internal new Brush a(OwnerDrawnArea A_1, object A_2)
		{
			ScheduleFormatStyle scheduleFormatStyle = this.b(A_1, A_2);
			if (scheduleFormatStyle != null)
			{
				return scheduleFormatStyle.a(this.r());
			}
			return null;
		}

		// Token: 0x060002D2 RID: 722 RVA: 0x000206C4 File Offset: 0x0001E8C4
		internal new Brush a(OwnerDrawnArea A_1, object A_2, Rectangle A_3)
		{
			ScheduleFormatStyle scheduleFormatStyle = this.b(A_1, A_2);
			if (scheduleFormatStyle != null)
			{
				return scheduleFormatStyle.a(A_3);
			}
			return null;
		}

		// Token: 0x060002D3 RID: 723 RVA: 0x000206E8 File Offset: 0x0001E8E8
		internal new ScheduleFormatStyle b(OwnerDrawnArea A_1, object A_2)
		{
			if (A_1 <= OwnerDrawnArea.MonthViewDay)
			{
				if (A_1 <= OwnerDrawnArea.DateHeader)
				{
					switch (A_1)
					{
					case OwnerDrawnArea.AllDayArea:
						return new ScheduleFormatStyle(this.j);
					case OwnerDrawnArea.Appointments:
					{
						ScheduleAppointment scheduleAppointment = A_2 as ScheduleAppointment;
						if (scheduleAppointment == null)
						{
							goto IL_1F1;
						}
						JNSAU jnsau = this.a(scheduleAppointment);
						if (jnsau != null)
						{
							return new ScheduleFormatStyle(jnsau.a());
						}
						goto IL_1F1;
					}
					case OwnerDrawnArea.AllDayArea | OwnerDrawnArea.Appointments:
						goto IL_1F1;
					case OwnerDrawnArea.ControlBackground:
						return new ScheduleFormatStyle
						{
							BackColor = this.s()
						};
					default:
						if (A_1 != OwnerDrawnArea.DateHeader)
						{
							goto IL_1F1;
						}
						break;
					}
				}
				else if (A_1 != OwnerDrawnArea.DayViewRow)
				{
					if (A_1 != OwnerDrawnArea.MonthViewDay)
					{
						goto IL_1F1;
					}
					ScheduleFormatStyle scheduleFormatStyle = new ScheduleFormatStyle(this.c);
					if (A_2 is JNSAY)
					{
						JNSAY jnsay = A_2 as JNSAY;
						if (jnsay.a().Month % 2 == 0)
						{
							scheduleFormatStyle = scheduleFormatStyle.a(this.d);
						}
						if (jnsay.a() != null)
						{
							scheduleFormatStyle = scheduleFormatStyle.a(jnsay.a());
						}
					}
					return scheduleFormatStyle;
				}
				else
				{
					JNSBC jnsbc = A_2 as JNSBC;
					if (jnsbc != null)
					{
						ScheduleFormatStyle scheduleFormatStyle2 = new ScheduleFormatStyle(this.a);
						ScheduleFormatStyle a_ = scheduleFormatStyle2.a(this.e);
						ScheduleFormatStyle scheduleFormatStyle3 = scheduleFormatStyle2.a(this.l);
						ScheduleFormatStyle a_2 = scheduleFormatStyle3.a(this.m);
						return this.a(jnsbc, scheduleFormatStyle2, a_, scheduleFormatStyle3, a_2);
					}
					goto IL_1F1;
				}
			}
			else if (A_1 <= OwnerDrawnArea.OwnerListItem)
			{
				if (A_1 != OwnerDrawnArea.OwnerHeader)
				{
					if (A_1 != OwnerDrawnArea.OwnerListItem)
					{
						goto IL_1F1;
					}
					return new ScheduleFormatStyle
					{
						BackColor = SystemColors.Menu,
						ForeColor = SystemColors.MenuText
					};
				}
			}
			else if (A_1 != OwnerDrawnArea.ScrollDayButton)
			{
				if (A_1 == OwnerDrawnArea.TimeNavigator)
				{
					return new ScheduleFormatStyle(this.h);
				}
				if (A_1 != OwnerDrawnArea.WeekViewDay)
				{
					goto IL_1F1;
				}
				ScheduleFormatStyle scheduleFormatStyle4 = new ScheduleFormatStyle(this.b);
				if (A_2 is JNSAY)
				{
					JNSAY jnsay2 = A_2 as JNSAY;
					if (jnsay2.a() != null)
					{
						scheduleFormatStyle4 = scheduleFormatStyle4.a(jnsay2.a());
					}
				}
				return scheduleFormatStyle4;
			}
			return new ScheduleFormatStyle(this.i);
			IL_1F1:
			return null;
		}

		// Token: 0x060002D4 RID: 724 RVA: 0x000208E8 File Offset: 0x0001EAE8
		private void l(Graphics A_1)
		{
			foreach (object obj in this.a)
			{
				JNSAY jnsay = (JNSAY)obj;
				if (jnsay.b != null)
				{
					this.aM().a(A_1, jnsay.b.a, 1, jnsay.b.a());
				}
				if (jnsay.c != null)
				{
					this.aM().a(A_1, jnsay.c.a, -1, jnsay.c.a());
				}
			}
		}

		// Token: 0x060002D5 RID: 725 RVA: 0x00020990 File Offset: 0x0001EB90
		private new void a(PaintEventArgs A_1)
		{
			if (this.a == ScheduleView.DayView)
			{
				foreach (object obj in this.f)
				{
					JNSAU jnsau = (JNSAU)obj;
					if (!jnsau.a().Selected)
					{
						Rectangle rectangle = Rectangle.Intersect(A_1.ClipRectangle, jnsau.a);
						if (!rectangle.IsEmpty && rectangle.Height > 1)
						{
							DrawScheduleAreaEventArgs drawScheduleAreaEventArgs = new DrawScheduleAreaEventArgs(A_1.Graphics, this, OwnerDrawnArea.Appointments, jnsau.a, jnsau.a());
							this.a(drawScheduleAreaEventArgs);
							if (!drawScheduleAreaEventArgs.Handled)
							{
								jnsau.c(A_1.Graphics);
							}
						}
					}
				}
				using (IEnumerator enumerator2 = this.f.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						object obj2 = enumerator2.Current;
						JNSAU jnsau2 = (JNSAU)obj2;
						if (jnsau2.a().Selected)
						{
							Rectangle rectangle2 = Rectangle.Intersect(A_1.ClipRectangle, jnsau2.a);
							if (!rectangle2.IsEmpty && rectangle2.Height > 1)
							{
								DrawScheduleAreaEventArgs drawScheduleAreaEventArgs2 = new DrawScheduleAreaEventArgs(A_1.Graphics, this, OwnerDrawnArea.Appointments, jnsau2.a, jnsau2.a());
								this.a(drawScheduleAreaEventArgs2);
								if (!drawScheduleAreaEventArgs2.Handled)
								{
									jnsau2.c(A_1.Graphics);
								}
							}
						}
					}
					goto IL_1F0;
				}
			}
			foreach (object obj3 in this.f)
			{
				JNSAU jnsau3 = (JNSAU)obj3;
				if (!Rectangle.Intersect(A_1.ClipRectangle, jnsau3.a).IsEmpty)
				{
					DrawScheduleAreaEventArgs drawScheduleAreaEventArgs3 = new DrawScheduleAreaEventArgs(A_1.Graphics, this, OwnerDrawnArea.Appointments, jnsau3.a, jnsau3.a());
					this.a(drawScheduleAreaEventArgs3);
					if (!drawScheduleAreaEventArgs3.Handled)
					{
						jnsau3.c(A_1.Graphics);
					}
				}
			}
			IL_1F0:
			if (this.aN() != null)
			{
				this.aN().c(A_1.Graphics);
			}
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x060002D6 RID: 726 RVA: 0x00020BD0 File Offset: 0x0001EDD0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public ScheduleStoredFilterCollection StoredFilters
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x060002D7 RID: 727 RVA: 0x00020BD8 File Offset: 0x0001EDD8
		private void aO()
		{
			this.a = new Container();
			new ResourceManager(typeof(Schedule));
			base.Size = new Size(200, 200);
		}

		// Token: 0x060002D8 RID: 728 RVA: 0x00020C0A File Offset: 0x0001EE0A
		internal void aP()
		{
			this.OnSelectedAppointmentsChanged(EventArgs.Empty);
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x060002D9 RID: 729 RVA: 0x00020C17 File Offset: 0x0001EE17
		// (set) Token: 0x060002DA RID: 730 RVA: 0x00020C1F File Offset: 0x0001EE1F
		[Category("Behavior")]
		[DefaultValue(false)]
		[Description("Indicates whether the control has multiple appointment owners.")]
		public bool MultiOwner
		{
			get
			{
				return this.aa;
			}
			set
			{
				if (this.aa != value)
				{
					this.aa = value;
					this.h(false);
				}
			}
		}

		// Token: 0x060002DB RID: 731 RVA: 0x00020C38 File Offset: 0x0001EE38
		private void aQ()
		{
			if (!this.ae)
			{
				return;
			}
			if (this.a == null)
			{
				this.a = new JNSI(base.ThemedAreas);
				this.a.a = this;
				this.a.Visible = false;
				base.Controls.Add(this.a);
			}
			this.x = true;
			this.ab = true;
			Graphics graphics = base.CreateGraphics();
			int height = this.b.Count * this.n + this.b * 2;
			int num = this.c.Width - this.n;
			Font a_;
			if (this.a == ScheduleView.DayView)
			{
				a_ = this.DayFont;
			}
			else if (this.a == ScheduleView.WeekView)
			{
				a_ = this.WeekFont;
			}
			else
			{
				a_ = this.MonthFont;
			}
			JNSA jnsa = new JNSA(!this.UseCompatibleTextRendering);
			jnsa.b(StringAlignment.Center);
			jnsa.a(StringAlignment.Near);
			jnsa.a(false);
			bool flag = false;
			foreach (object obj in this.b)
			{
				ScheduleAppointmentOwner scheduleAppointmentOwner = (ScheduleAppointmentOwner)obj;
				int num2 = (int)jnsa.a(graphics, scheduleAppointmentOwner.Text, a_, 0).Width + this.n;
				if (num2 > num)
				{
					num = num2;
					if (scheduleAppointmentOwner.ImageIndex != -1)
					{
						flag = true;
					}
				}
			}
			num += 5;
			if (flag && this.ar() != null)
			{
				num += this.ar().ImageSize.Width + 5;
			}
			graphics.Dispose();
			graphics = null;
			jnsa.c();
			Size size = new Size(num, height);
			Point location = new Point(this.c.Left - 1, this.c.Bottom - 1);
			location = base.PointToScreen(location);
			this.a.BackColor = SystemColors.Menu;
			this.a.ForeColor = SystemColors.MenuText;
			this.a.a(this.CurrentOwner);
			this.a.a = this.f;
			Rectangle a_2 = new Rectangle(location, size);
			this.a(a_2, true);
		}

		// Token: 0x060002DC RID: 732 RVA: 0x00020E74 File Offset: 0x0001F074
		internal void h(bool A_1)
		{
			this.z = true;
			if (this.b != null)
			{
				this.b.c();
				this.b = null;
			}
			if (this.a.Count > 0)
			{
				this.p = true;
				if (this.CurrentOwner != null && this.b.a != this.a)
				{
					this.b = null;
				}
			}
			else
			{
				this.p = false;
				this.b = null;
			}
			if (this.MultiOwner)
			{
				this.k();
				if (this.CurrentOwner == null && this.b.Count > 0)
				{
					this.CurrentOwner = (ScheduleAppointmentOwner)this.b[0];
				}
			}
			this.n = true;
			this.f(null);
			if (A_1 && this.Owners.Count > 0)
			{
				this.OnOwnersChanged(EventArgs.Empty);
			}
			base.Invalidate();
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x060002DD RID: 733 RVA: 0x00020F54 File Offset: 0x0001F154
		[Browsable(false)]
		public int TimeNavigatorWidth
		{
			get
			{
				CultureInfo currentCulture = CultureInfo.CurrentCulture;
				string a_ = currentCulture.DateTimeFormat.AMDesignator;
				JNSA jnsa = new JNSA(!this.UseCompatibleTextRendering);
				jnsa.b(StringAlignment.Center);
				jnsa.a(StringAlignment.Center);
				jnsa.a(false);
				if (a_ == global::a.a(""))
				{
					a_ = global::a.a("ᒙᒙ");
				}
				int num = 0;
				if (this.N)
				{
					this.ai();
				}
				using (Graphics graphics = base.CreateGraphics())
				{
					int num2 = (int)jnsa.a(graphics, a_, this.DayFont, 0).Width;
					if (this.UseCompatibleTextRendering)
					{
						num2 += 2;
					}
					if (this.a == Interval.SixtyMinutes)
					{
						num = (int)jnsa.a(graphics, global::a.a("ᒚᒛᒣ"), this.a, 0).Width + num2;
					}
					else
					{
						num = (int)jnsa.a(graphics, global::a.a("ᒚᒛ"), this.a, 0).Width + num2;
					}
				}
				return num + 5;
			}
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x060002DE RID: 734 RVA: 0x00021070 File Offset: 0x0001F270
		[Browsable(false)]
		public Rectangle DayAreaBounds
		{
			get
			{
				if (this.N)
				{
					this.f(null);
				}
				if (this.a == null)
				{
					return base.ClientRectangle;
				}
				if (this.a == ScheduleView.DayView)
				{
					return new Rectangle(this.p - this.a, this.g + 1, base.ClientRectangle.Width - this.p + this.a, base.ClientRectangle.Height - this.g - 1);
				}
				int num = base.ClientRectangle.Top + this.n;
				if (this.Z && this.b != null)
				{
					num += this.n;
				}
				return new Rectangle(base.ClientRectangle.Left, num, base.ClientRectangle.Width, base.ClientRectangle.Height - num);
			}
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x060002DF RID: 735 RVA: 0x00021158 File Offset: 0x0001F358
		// (set) Token: 0x060002E0 RID: 736 RVA: 0x00021160 File Offset: 0x0001F360
		[Category("Behavior")]
		[DefaultValue(-1)]
		[Description("Indicates the number of day columns visible in a Schedule control.")]
		public int DayColumns
		{
			get
			{
				return this.B;
			}
			set
			{
				if (this.B != value)
				{
					this.B = value;
					if (this.a == ScheduleView.DayView)
					{
						this.@as();
					}
				}
			}
		}

		// Token: 0x060002E1 RID: 737 RVA: 0x00021180 File Offset: 0x0001F380
		private void i(bool A_1)
		{
			this.ac = false;
			this.ab = false;
			this.a.b();
			if (!A_1 && this.a.d() != null)
			{
				this.CurrentOwner = this.a.d();
			}
			if (this.a != null)
			{
				this.a.Dispose();
				this.a = null;
			}
		}

		// Token: 0x060002E2 RID: 738 RVA: 0x000211E4 File Offset: 0x0001F3E4
		internal void aR()
		{
			if (!this.ad)
			{
				this.ad = true;
				if (this.View != ScheduleView.DayView)
				{
					this.n = true;
					this.N = true;
					if (this.View == ScheduleView.WorkWeek)
					{
						this.n = true;
						this.N = true;
						this.a(this.e);
						return;
					}
					this.K();
					this.A();
					return;
				}
				else
				{
					EventArgs eventArgs = new EventArgs();
					this.n = true;
					this.N = true;
					if (this.a != null)
					{
						this.a.a = true;
						this.a.Invalidate();
					}
					this.A();
					this.z = true;
					if (this.a.Count > 0)
					{
						this.e = this.a[0];
					}
					this.OnDatesChanged(eventArgs);
					this.ad = false;
				}
			}
		}

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x060002E3 RID: 739 RVA: 0x000212B8 File Offset: 0x0001F4B8
		// (set) Token: 0x060002E4 RID: 740 RVA: 0x000212C0 File Offset: 0x0001F4C0
		[Category("Behavior")]
		[Description("Indicates whether the owners' list should be displayed in month and week view..")]
		[DefaultValue(true)]
		public bool ShowOwnerList
		{
			get
			{
				return this.ae;
			}
			set
			{
				if (this.ae != value)
				{
					this.ae = value;
					base.Invalidate();
				}
			}
		}

		// Token: 0x14000001 RID: 1
		// (add) Token: 0x060002E5 RID: 741 RVA: 0x000212D8 File Offset: 0x0001F4D8
		// (remove) Token: 0x060002E6 RID: 742 RVA: 0x000212EB File Offset: 0x0001F4EB
		public event DrawScheduleEventHandler DrawScheduleArea
		{
			add
			{
				base.Events.AddHandler(Schedule.c, value);
			}
			remove
			{
				base.Events.RemoveHandler(Schedule.c, value);
			}
		}

		// Token: 0x060002E7 RID: 743 RVA: 0x00021300 File Offset: 0x0001F500
		protected virtual void OnDrawScheduleArea(DrawScheduleAreaEventArgs e)
		{
			DrawScheduleEventHandler drawScheduleEventHandler = base.Events[Schedule.c] as DrawScheduleEventHandler;
			if (drawScheduleEventHandler != null)
			{
				drawScheduleEventHandler(this, e);
			}
		}

		// Token: 0x060002E8 RID: 744 RVA: 0x0002132E File Offset: 0x0001F52E
		internal new void a(DrawScheduleAreaEventArgs A_1)
		{
			if ((this.a & A_1.OwnerDrawnArea) != OwnerDrawnArea.None)
			{
				this.OnDrawScheduleArea(A_1);
			}
		}

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x060002E9 RID: 745 RVA: 0x00021346 File Offset: 0x0001F546
		// (remove) Token: 0x060002EA RID: 746 RVA: 0x00021359 File Offset: 0x0001F559
		[Description("Event fired when an appointment should be reminded to the user.")]
		public event AppointmentEventHandler Reminder
		{
			add
			{
				base.Events.AddHandler(Schedule.d, value);
			}
			remove
			{
				base.Events.RemoveHandler(Schedule.d, value);
			}
		}

		// Token: 0x060002EB RID: 747 RVA: 0x0002136C File Offset: 0x0001F56C
		protected virtual void OnReminder(AppointmentEventArgs e)
		{
			AppointmentEventHandler appointmentEventHandler = base.Events[Schedule.d] as AppointmentEventHandler;
			if (appointmentEventHandler != null)
			{
				appointmentEventHandler(this, e);
			}
		}

		// Token: 0x14000003 RID: 3
		// (add) Token: 0x060002EC RID: 748 RVA: 0x0002139A File Offset: 0x0001F59A
		// (remove) Token: 0x060002ED RID: 749 RVA: 0x000213AD File Offset: 0x0001F5AD
		[Description("Event fired when a row in the data source is read resulting in the creation of a new ScheduleAppointment.")]
		public event AppointmentEventHandler AppointmentRead
		{
			add
			{
				base.Events.AddHandler(Schedule.e, value);
			}
			remove
			{
				base.Events.RemoveHandler(Schedule.e, value);
			}
		}

		// Token: 0x060002EE RID: 750 RVA: 0x000213C0 File Offset: 0x0001F5C0
		internal new void a(EventHandler A_1)
		{
			base.Events.AddHandler(Schedule.f, A_1);
		}

		// Token: 0x060002EF RID: 751 RVA: 0x000213D3 File Offset: 0x0001F5D3
		internal new void b(EventHandler A_1)
		{
			base.Events.RemoveHandler(Schedule.f, A_1);
		}

		// Token: 0x060002F0 RID: 752 RVA: 0x000213E8 File Offset: 0x0001F5E8
		internal new void a(EventArgs A_1)
		{
			EventHandler eventHandler = base.Events[Schedule.f] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, A_1);
			}
		}

		// Token: 0x14000004 RID: 4
		// (add) Token: 0x060002F1 RID: 753 RVA: 0x00021416 File Offset: 0x0001F616
		// (remove) Token: 0x060002F2 RID: 754 RVA: 0x00021429 File Offset: 0x0001F629
		[Description("Event fired when a ScheduleAppointment was added to the Appointments collection")]
		public event AppointmentEventHandler AppointmentAdded
		{
			add
			{
				base.Events.AddHandler(Schedule.g, value);
			}
			remove
			{
				base.Events.RemoveHandler(Schedule.g, value);
			}
		}

		// Token: 0x060002F3 RID: 755 RVA: 0x0002143C File Offset: 0x0001F63C
		protected virtual void OnAppointmentRead(AppointmentEventArgs e)
		{
			AppointmentEventHandler appointmentEventHandler = base.Events[Schedule.e] as AppointmentEventHandler;
			if (appointmentEventHandler != null)
			{
				appointmentEventHandler(this, e);
			}
		}

		// Token: 0x060002F4 RID: 756 RVA: 0x0002146C File Offset: 0x0001F66C
		internal void w(ScheduleAppointment A_1)
		{
			if (this.c || !this.e)
			{
				return;
			}
			if (A_1.c())
			{
				if (A_1.MasterAppointment != null || A_1.RecurrenceState == RecurrenceState.Master)
				{
					ScheduleAppointment scheduleAppointment;
					if (A_1.a == RecurrenceState.Master)
					{
						scheduleAppointment = A_1.b();
					}
					else
					{
						scheduleAppointment = A_1.MasterAppointment.b();
					}
					if (scheduleAppointment != null)
					{
						this.u(scheduleAppointment);
					}
				}
				else
				{
					this.u(A_1);
				}
			}
			AppointmentEventArgs appointmentEventArgs = new AppointmentEventArgs(A_1);
			this.OnAppointmentAdded(appointmentEventArgs);
		}

		// Token: 0x060002F5 RID: 757 RVA: 0x000214E4 File Offset: 0x0001F6E4
		protected virtual void OnAppointmentAdded(AppointmentEventArgs e)
		{
			AppointmentEventHandler appointmentEventHandler = base.Events[Schedule.g] as AppointmentEventHandler;
			if (appointmentEventHandler != null)
			{
				appointmentEventHandler(this, e);
			}
		}

		// Token: 0x14000005 RID: 5
		// (add) Token: 0x060002F6 RID: 758 RVA: 0x00021512 File Offset: 0x0001F712
		// (remove) Token: 0x060002F7 RID: 759 RVA: 0x00021525 File Offset: 0x0001F725
		[Description("Event fired when a ScheduleAppointment was removed from the Appointments collection")]
		public event AppointmentEventHandler AppointmentRemoved
		{
			add
			{
				base.Events.AddHandler(Schedule.h, value);
			}
			remove
			{
				base.Events.RemoveHandler(Schedule.h, value);
			}
		}

		// Token: 0x14000006 RID: 6
		// (add) Token: 0x060002F8 RID: 760 RVA: 0x00021538 File Offset: 0x0001F738
		// (remove) Token: 0x060002F9 RID: 761 RVA: 0x0002154B File Offset: 0x0001F74B
		[Description("Event fired when an occurrence in a recurrence pattern removed.")]
		public event AppointmentEventHandler RecurrentAppointmentRemoved
		{
			add
			{
				base.Events.AddHandler(Schedule.i, value);
			}
			remove
			{
				base.Events.RemoveHandler(Schedule.i, value);
			}
		}

		// Token: 0x060002FA RID: 762 RVA: 0x00021560 File Offset: 0x0001F760
		protected virtual void OnRecurrentAppointmentRemoved(AppointmentEventArgs e)
		{
			AppointmentEventHandler appointmentEventHandler = base.Events[Schedule.i] as AppointmentEventHandler;
			if (appointmentEventHandler != null)
			{
				appointmentEventHandler(this, e);
			}
		}

		// Token: 0x060002FB RID: 763 RVA: 0x00021590 File Offset: 0x0001F790
		internal void x(ScheduleAppointment A_1)
		{
			if (this.c || !this.e)
			{
				return;
			}
			if (A_1 == this.f)
			{
				this.ResetReminders();
			}
			if (!A_1.b)
			{
				AppointmentEventArgs appointmentEventArgs = new AppointmentEventArgs(A_1);
				this.OnAppointmentRemoved(appointmentEventArgs);
			}
		}

		// Token: 0x060002FC RID: 764 RVA: 0x000215D4 File Offset: 0x0001F7D4
		protected virtual void OnAppointmentRemoved(AppointmentEventArgs e)
		{
			AppointmentEventHandler appointmentEventHandler = base.Events[Schedule.h] as AppointmentEventHandler;
			if (appointmentEventHandler != null)
			{
				appointmentEventHandler(this, e);
			}
		}

		// Token: 0x14000007 RID: 7
		// (add) Token: 0x060002FD RID: 765 RVA: 0x00021602 File Offset: 0x0001F802
		// (remove) Token: 0x060002FE RID: 766 RVA: 0x00021615 File Offset: 0x0001F815
		[Description("Event fired when one of the ScheduleAppointment objects in the Appointments collection is changing in one its properties")]
		public event AppointmentChangeCancelEventHandler AppointmentChanging
		{
			add
			{
				base.Events.AddHandler(Schedule.j, value);
			}
			remove
			{
				base.Events.RemoveHandler(Schedule.j, value);
			}
		}

		// Token: 0x060002FF RID: 767 RVA: 0x00021628 File Offset: 0x0001F828
		internal new void a(AppointmentChangeCancelEventArgs A_1)
		{
			if (this.c || !this.e)
			{
				return;
			}
			this.OnAppointmentChanging(A_1);
		}

		// Token: 0x06000300 RID: 768 RVA: 0x00021644 File Offset: 0x0001F844
		protected virtual void OnAppointmentChanging(AppointmentChangeCancelEventArgs e)
		{
			AppointmentChangeCancelEventHandler appointmentChangeCancelEventHandler = base.Events[Schedule.j] as AppointmentChangeCancelEventHandler;
			if (appointmentChangeCancelEventHandler != null)
			{
				appointmentChangeCancelEventHandler(this, e);
			}
		}

		// Token: 0x14000008 RID: 8
		// (add) Token: 0x06000301 RID: 769 RVA: 0x00021672 File Offset: 0x0001F872
		// (remove) Token: 0x06000302 RID: 770 RVA: 0x00021685 File Offset: 0x0001F885
		[Description("Event fired when one of the ScheduleAppointment objects in the Appointments collection has changed in one its properties")]
		public event AppointmentChangeEventHandler AppointmentChanged
		{
			add
			{
				base.Events.AddHandler(Schedule.k, value);
			}
			remove
			{
				base.Events.RemoveHandler(Schedule.k, value);
			}
		}

		// Token: 0x06000303 RID: 771 RVA: 0x00021698 File Offset: 0x0001F898
		internal new void a(ScheduleAppointment A_1, AppointmentChange A_2)
		{
			if (this.c || !this.e)
			{
				return;
			}
			AppointmentChangeEventArgs appointmentChangeEventArgs = new AppointmentChangeEventArgs(A_1, A_2);
			this.OnAppointmentChanged(appointmentChangeEventArgs);
			if (appointmentChangeEventArgs.Appointment.Reminder.Enabled)
			{
				switch (appointmentChangeEventArgs.PropertyChanged)
				{
				case AppointmentChange.StartTime:
				case AppointmentChange.StartTimeEndTime:
				case AppointmentChange.ReminderInterval:
				case AppointmentChange.ReminderEnabled:
				case AppointmentChange.RecurrencePattern:
					this.v(A_1);
					return;
				case AppointmentChange.EndTime:
				case AppointmentChange.Description:
				case AppointmentChange.Owner:
					break;
				default:
					return;
				}
			}
			else if (appointmentChangeEventArgs.PropertyChanged == AppointmentChange.ReminderEnabled)
			{
				this.v(A_1);
			}
		}

		// Token: 0x06000304 RID: 772 RVA: 0x00021720 File Offset: 0x0001F920
		protected virtual void OnAppointmentChanged(AppointmentChangeEventArgs e)
		{
			AppointmentChangeEventHandler appointmentChangeEventHandler = base.Events[Schedule.k] as AppointmentChangeEventHandler;
			if (appointmentChangeEventHandler != null)
			{
				appointmentChangeEventHandler(this, e);
			}
		}

		// Token: 0x14000009 RID: 9
		// (add) Token: 0x06000305 RID: 773 RVA: 0x0002174E File Offset: 0x0001F94E
		// (remove) Token: 0x06000306 RID: 774 RVA: 0x00021761 File Offset: 0x0001F961
		[Description("Event fired after the appointment collection is loaded using the LoadAppointments methos.")]
		public event EventHandler AppointmentsLoaded
		{
			add
			{
				base.Events.AddHandler(Schedule.l, value);
			}
			remove
			{
				base.Events.RemoveHandler(Schedule.l, value);
			}
		}

		// Token: 0x06000307 RID: 775 RVA: 0x00021774 File Offset: 0x0001F974
		protected virtual void OnAppointmentsLoaded(EventArgs e)
		{
			EventHandler eventHandler = base.Events[Schedule.l] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x1400000A RID: 10
		// (add) Token: 0x06000308 RID: 776 RVA: 0x000217A2 File Offset: 0x0001F9A2
		// (remove) Token: 0x06000309 RID: 777 RVA: 0x000217B5 File Offset: 0x0001F9B5
		[Description("Event fired when a ScheduleAppointment is about to be added to the Appointments collection")]
		public event AddAppointmentEventHandler AddingAppointment
		{
			add
			{
				base.Events.AddHandler(Schedule.m, value);
			}
			remove
			{
				base.Events.RemoveHandler(Schedule.m, value);
			}
		}

		// Token: 0x0600030A RID: 778 RVA: 0x000217C8 File Offset: 0x0001F9C8
		internal bool y(ScheduleAppointment A_1)
		{
			if (!this.b.Contains(A_1))
			{
				this.f(A_1);
			}
			if (this.c || !this.e)
			{
				return true;
			}
			AddAppointmentEventArgs addAppointmentEventArgs = new AddAppointmentEventArgs(A_1, this.a);
			this.a = AddAction.Code;
			this.OnAddingAppointment(addAppointmentEventArgs);
			return !addAppointmentEventArgs.Cancel;
		}

		// Token: 0x0600030B RID: 779 RVA: 0x00021820 File Offset: 0x0001FA20
		protected virtual void OnAddingAppointment(AddAppointmentEventArgs e)
		{
			AddAppointmentEventHandler addAppointmentEventHandler = base.Events[Schedule.m] as AddAppointmentEventHandler;
			if (addAppointmentEventHandler != null)
			{
				addAppointmentEventHandler(this, e);
			}
		}

		// Token: 0x1400000B RID: 11
		// (add) Token: 0x0600030C RID: 780 RVA: 0x0002184E File Offset: 0x0001FA4E
		// (remove) Token: 0x0600030D RID: 781 RVA: 0x00021861 File Offset: 0x0001FA61
		[Description("Event fired before setting the format for the rows in the Schedule control and allows you to modify that format based on the date.")]
		public event QueryHourRangeEventHandler QueryHourRange
		{
			add
			{
				base.Events.AddHandler(Schedule.n, value);
			}
			remove
			{
				base.Events.RemoveHandler(Schedule.n, value);
			}
		}

		// Token: 0x0600030E RID: 782 RVA: 0x00021874 File Offset: 0x0001FA74
		internal void c(EventHandler A_1)
		{
			base.Events.AddHandler(Schedule.o, A_1);
		}

		// Token: 0x0600030F RID: 783 RVA: 0x00021887 File Offset: 0x0001FA87
		internal void d(EventHandler A_1)
		{
			base.Events.RemoveHandler(Schedule.o, A_1);
		}

		// Token: 0x06000310 RID: 784 RVA: 0x0002189C File Offset: 0x0001FA9C
		internal new void b(EventArgs A_1)
		{
			EventHandler eventHandler = base.Events[Schedule.o] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, A_1);
			}
		}

		// Token: 0x06000311 RID: 785 RVA: 0x000218CC File Offset: 0x0001FACC
		protected virtual void OnQueryHourRange(QueryHourRangeEventArgs e)
		{
			QueryHourRangeEventHandler queryHourRangeEventHandler = base.Events[Schedule.n] as QueryHourRangeEventHandler;
			if (queryHourRangeEventHandler != null)
			{
				queryHourRangeEventHandler(this, e);
			}
		}

		// Token: 0x1400000C RID: 12
		// (add) Token: 0x06000312 RID: 786 RVA: 0x000218FA File Offset: 0x0001FAFA
		// (remove) Token: 0x06000313 RID: 787 RVA: 0x0002190D File Offset: 0x0001FB0D
		[Description("Event fired when the Schedule control is about to add a new appointment")]
		public event GetNewObjectEventHandler GetNewObject
		{
			add
			{
				base.Events.AddHandler(Schedule.p, value);
			}
			remove
			{
				base.Events.RemoveHandler(Schedule.p, value);
			}
		}

		// Token: 0x06000314 RID: 788 RVA: 0x00021920 File Offset: 0x0001FB20
		protected virtual void OnGetNewObject(GetNewObjectEventArgs e)
		{
			GetNewObjectEventHandler getNewObjectEventHandler = base.Events[Schedule.p] as GetNewObjectEventHandler;
			if (getNewObjectEventHandler != null)
			{
				getNewObjectEventHandler(this, e);
			}
		}

		// Token: 0x1400000D RID: 13
		// (add) Token: 0x06000315 RID: 789 RVA: 0x0002194E File Offset: 0x0001FB4E
		// (remove) Token: 0x06000316 RID: 790 RVA: 0x00021961 File Offset: 0x0001FB61
		public event AppointmentCopiedCancelEventHandler CopyingAppointment
		{
			add
			{
				base.Events.AddHandler(Schedule.q, value);
			}
			remove
			{
				base.Events.RemoveHandler(Schedule.q, value);
			}
		}

		// Token: 0x06000317 RID: 791 RVA: 0x00021974 File Offset: 0x0001FB74
		protected virtual void OnCopyingAppointment(AppointmentCopiedCancelEventArgs e)
		{
			AppointmentCopiedCancelEventHandler appointmentCopiedCancelEventHandler = base.Events[Schedule.q] as AppointmentCopiedCancelEventHandler;
			if (appointmentCopiedCancelEventHandler != null)
			{
				appointmentCopiedCancelEventHandler(this, e);
			}
		}

		// Token: 0x1400000E RID: 14
		// (add) Token: 0x06000318 RID: 792 RVA: 0x000219A2 File Offset: 0x0001FBA2
		// (remove) Token: 0x06000319 RID: 793 RVA: 0x000219B5 File Offset: 0x0001FBB5
		public event AppointmentCopiedEventHandler AppointmentCopied
		{
			add
			{
				base.Events.AddHandler(Schedule.r, value);
			}
			remove
			{
				base.Events.RemoveHandler(Schedule.r, value);
			}
		}

		// Token: 0x0600031A RID: 794 RVA: 0x000219C8 File Offset: 0x0001FBC8
		protected virtual void OnAppointmentCopied(AppointmentCopiedEventArgs e)
		{
			AppointmentCopiedEventHandler appointmentCopiedEventHandler = base.Events[Schedule.r] as AppointmentCopiedEventHandler;
			if (appointmentCopiedEventHandler != null)
			{
				appointmentCopiedEventHandler(this, e);
			}
		}

		// Token: 0x1400000F RID: 15
		// (add) Token: 0x0600031B RID: 795 RVA: 0x000219F6 File Offset: 0x0001FBF6
		// (remove) Token: 0x0600031C RID: 796 RVA: 0x00021A09 File Offset: 0x0001FC09
		[Description("Event fired when the user makes double click on a ScheduleAppointment object")]
		public event AppointmentEventHandler AppointmentDoubleClick
		{
			add
			{
				base.Events.AddHandler(Schedule.s, value);
			}
			remove
			{
				base.Events.RemoveHandler(Schedule.s, value);
			}
		}

		// Token: 0x0600031D RID: 797 RVA: 0x00021A1C File Offset: 0x0001FC1C
		internal void z(ScheduleAppointment A_1)
		{
			AppointmentEventArgs appointmentEventArgs = new AppointmentEventArgs(A_1);
			this.OnAppointmentDoubleClick(appointmentEventArgs);
		}

		// Token: 0x0600031E RID: 798 RVA: 0x00021A38 File Offset: 0x0001FC38
		protected virtual void OnAppointmentDoubleClick(AppointmentEventArgs e)
		{
			AppointmentEventHandler appointmentEventHandler = base.Events[Schedule.s] as AppointmentEventHandler;
			if (appointmentEventHandler != null)
			{
				appointmentEventHandler(this, e);
			}
		}

		// Token: 0x14000010 RID: 16
		// (add) Token: 0x0600031F RID: 799 RVA: 0x00021A66 File Offset: 0x0001FC66
		// (remove) Token: 0x06000320 RID: 800 RVA: 0x00021A79 File Offset: 0x0001FC79
		[Description("Event fired when the label indicating more appointments is clicked")]
		public event HiddenAppointmentsEventHandler HiddenAppointmentClick
		{
			add
			{
				base.Events.AddHandler(Schedule.t, value);
			}
			remove
			{
				base.Events.RemoveHandler(Schedule.t, value);
			}
		}

		// Token: 0x06000321 RID: 801 RVA: 0x00021A8C File Offset: 0x0001FC8C
		internal void i(DateTime A_1)
		{
			HiddenAppointmentsEventArgs hiddenAppointmentsEventArgs = new HiddenAppointmentsEventArgs(A_1, this.a);
			this.OnHiddenAppointmentClick(hiddenAppointmentsEventArgs);
		}

		// Token: 0x06000322 RID: 802 RVA: 0x00021AB0 File Offset: 0x0001FCB0
		protected virtual void OnHiddenAppointmentClick(HiddenAppointmentsEventArgs e)
		{
			HiddenAppointmentsEventHandler hiddenAppointmentsEventHandler = base.Events[Schedule.t] as HiddenAppointmentsEventHandler;
			if (hiddenAppointmentsEventHandler != null)
			{
				hiddenAppointmentsEventHandler(this, e);
			}
		}

		// Token: 0x14000011 RID: 17
		// (add) Token: 0x06000323 RID: 803 RVA: 0x00021ADE File Offset: 0x0001FCDE
		// (remove) Token: 0x06000324 RID: 804 RVA: 0x00021AF1 File Offset: 0x0001FCF1
		[Description("Event fired when when the Text of the appointment is being changed by the user.")]
		public event ValidatingAppointmentTextEventHandler ValidatingAppointmentText
		{
			add
			{
				base.Events.AddHandler(Schedule.u, value);
			}
			remove
			{
				base.Events.RemoveHandler(Schedule.u, value);
			}
		}

		// Token: 0x06000325 RID: 805 RVA: 0x00021B04 File Offset: 0x0001FD04
		protected virtual void OnValidatingAppointmentText(ValidatingAppointmentTextEventArgs e)
		{
			ValidatingAppointmentTextEventHandler validatingAppointmentTextEventHandler = base.Events[Schedule.u] as ValidatingAppointmentTextEventHandler;
			if (validatingAppointmentTextEventHandler != null)
			{
				validatingAppointmentTextEventHandler(this, e);
			}
		}

		// Token: 0x14000012 RID: 18
		// (add) Token: 0x06000326 RID: 806 RVA: 0x00021B32 File Offset: 0x0001FD32
		// (remove) Token: 0x06000327 RID: 807 RVA: 0x00021B45 File Offset: 0x0001FD45
		[Description("Event raised when a ScheduleAppointment in the Schedule control is clicked in the edit area.")]
		public event AppointmentCancelEventHandler EditingAppointment
		{
			add
			{
				base.Events.AddHandler(Schedule.v, value);
			}
			remove
			{
				base.Events.RemoveHandler(Schedule.v, value);
			}
		}

		// Token: 0x06000328 RID: 808 RVA: 0x00021B58 File Offset: 0x0001FD58
		internal new bool b(ScheduleAppointment A_1, string A_2)
		{
			if (!this.C)
			{
				return false;
			}
			AppointmentCancelEventArgs appointmentCancelEventArgs = new AppointmentCancelEventArgs(A_1);
			this.OnEditingAppointment(appointmentCancelEventArgs);
			return !appointmentCancelEventArgs.Cancel;
		}

		// Token: 0x06000329 RID: 809 RVA: 0x00021B88 File Offset: 0x0001FD88
		protected virtual void OnEditingAppointment(AppointmentCancelEventArgs e)
		{
			AppointmentCancelEventHandler appointmentCancelEventHandler = base.Events[Schedule.v] as AppointmentCancelEventHandler;
			if (appointmentCancelEventHandler != null)
			{
				appointmentCancelEventHandler(this, e);
			}
		}

		// Token: 0x14000013 RID: 19
		// (add) Token: 0x0600032A RID: 810 RVA: 0x00021BB6 File Offset: 0x0001FDB6
		// (remove) Token: 0x0600032B RID: 811 RVA: 0x00021BC9 File Offset: 0x0001FDC9
		[Description("Event fired when the appointment is about to be dropped.")]
		public event DroppingAppointmentEventHandler DroppingAppointment
		{
			add
			{
				base.Events.AddHandler(Schedule.w, value);
			}
			remove
			{
				base.Events.RemoveHandler(Schedule.w, value);
			}
		}

		// Token: 0x0600032C RID: 812 RVA: 0x00021BDC File Offset: 0x0001FDDC
		protected virtual void OnDroppingAppointment(DroppingAppointmentEventArgs e)
		{
			DroppingAppointmentEventHandler droppingAppointmentEventHandler = base.Events[Schedule.w] as DroppingAppointmentEventHandler;
			if (droppingAppointmentEventHandler != null)
			{
				droppingAppointmentEventHandler(this, e);
			}
		}

		// Token: 0x14000014 RID: 20
		// (add) Token: 0x0600032D RID: 813 RVA: 0x00021C0A File Offset: 0x0001FE0A
		// (remove) Token: 0x0600032E RID: 814 RVA: 0x00021C1D File Offset: 0x0001FE1D
		[Description("Event fired when an appointment was dropped")]
		public event AppointmentEventHandler AppointmentDropped
		{
			add
			{
				base.Events.AddHandler(Schedule.x, value);
			}
			remove
			{
				base.Events.RemoveHandler(Schedule.x, value);
			}
		}

		// Token: 0x0600032F RID: 815 RVA: 0x00021C30 File Offset: 0x0001FE30
		protected virtual void OnAppointmentDropped(AppointmentEventArgs e)
		{
			AppointmentEventHandler appointmentEventHandler = base.Events[Schedule.x] as AppointmentEventHandler;
			if (appointmentEventHandler != null)
			{
				appointmentEventHandler(this, e);
			}
		}

		// Token: 0x14000015 RID: 21
		// (add) Token: 0x06000330 RID: 816 RVA: 0x00021C5E File Offset: 0x0001FE5E
		// (remove) Token: 0x06000331 RID: 817 RVA: 0x00021C71 File Offset: 0x0001FE71
		[Description("Event fired when an appointment is about to be dragged in the Schedule control.")]
		public event AppointmentDragEventHandler AppointmentDrag
		{
			add
			{
				base.Events.AddHandler(Schedule.y, value);
			}
			remove
			{
				base.Events.RemoveHandler(Schedule.y, value);
			}
		}

		// Token: 0x06000332 RID: 818 RVA: 0x00021C84 File Offset: 0x0001FE84
		protected virtual void OnAppointmentDrag(AppointmentDragEventArgs e)
		{
			AppointmentDragEventHandler appointmentDragEventHandler = base.Events[Schedule.y] as AppointmentDragEventHandler;
			if (appointmentDragEventHandler != null)
			{
				appointmentDragEventHandler(this, e);
			}
		}

		// Token: 0x14000016 RID: 22
		// (add) Token: 0x06000333 RID: 819 RVA: 0x00021CB2 File Offset: 0x0001FEB2
		// (remove) Token: 0x06000334 RID: 820 RVA: 0x00021CC5 File Offset: 0x0001FEC5
		[Description("Event fired when the edit operation of a ScheduleAppointment in the Schedule is ended")]
		public event AppointmentEventHandler AppointmentEdited
		{
			add
			{
				base.Events.AddHandler(Schedule.z, value);
			}
			remove
			{
				base.Events.RemoveHandler(Schedule.z, value);
			}
		}

		// Token: 0x06000335 RID: 821 RVA: 0x00021CD8 File Offset: 0x0001FED8
		internal void A(ScheduleAppointment A_1)
		{
			AppointmentEventArgs appointmentEventArgs = new AppointmentEventArgs(A_1);
			this.OnAppointmentEdited(appointmentEventArgs);
		}

		// Token: 0x06000336 RID: 822 RVA: 0x00021CF4 File Offset: 0x0001FEF4
		protected virtual void OnAppointmentEdited(AppointmentEventArgs e)
		{
			AppointmentEventHandler appointmentEventHandler = base.Events[Schedule.z] as AppointmentEventHandler;
			if (appointmentEventHandler != null)
			{
				appointmentEventHandler(this, e);
			}
		}

		// Token: 0x14000017 RID: 23
		// (add) Token: 0x06000337 RID: 823 RVA: 0x00021D22 File Offset: 0x0001FF22
		// (remove) Token: 0x06000338 RID: 824 RVA: 0x00021D35 File Offset: 0x0001FF35
		[Description("Event fired when a ScheduleAppointment is about to be removed from the Appointments collection.")]
		public event AppointmentCancelEventHandler RemovingAppointment
		{
			add
			{
				base.Events.AddHandler(Schedule.A, value);
			}
			remove
			{
				base.Events.RemoveHandler(Schedule.A, value);
			}
		}

		// Token: 0x06000339 RID: 825 RVA: 0x00021D48 File Offset: 0x0001FF48
		internal bool B(ScheduleAppointment A_1)
		{
			if (this.c || !this.e)
			{
				return true;
			}
			if (!A_1.b)
			{
				AppointmentCancelEventArgs appointmentCancelEventArgs = new AppointmentCancelEventArgs(A_1);
				this.OnRemovingAppointment(appointmentCancelEventArgs);
				return !appointmentCancelEventArgs.Cancel;
			}
			return true;
		}

		// Token: 0x0600033A RID: 826 RVA: 0x00021D88 File Offset: 0x0001FF88
		protected virtual void OnRemovingAppointment(AppointmentCancelEventArgs e)
		{
			AppointmentCancelEventHandler appointmentCancelEventHandler = base.Events[Schedule.A] as AppointmentCancelEventHandler;
			if (appointmentCancelEventHandler != null)
			{
				appointmentCancelEventHandler(this, e);
			}
		}

		// Token: 0x14000018 RID: 24
		// (add) Token: 0x0600033B RID: 827 RVA: 0x00021DB6 File Offset: 0x0001FFB6
		// (remove) Token: 0x0600033C RID: 828 RVA: 0x00021DC9 File Offset: 0x0001FFC9
		[Description("Event fired when an occurrence in a recurrence pattern is about to be removed.")]
		public event RemovingRecurrentAppointmentEventHandler RemovingRecurrentAppointment
		{
			add
			{
				base.Events.AddHandler(Schedule.B, value);
			}
			remove
			{
				base.Events.RemoveHandler(Schedule.B, value);
			}
		}

		// Token: 0x0600033D RID: 829 RVA: 0x00021DDC File Offset: 0x0001FFDC
		protected virtual void OnRemovingRecurrentAppointment(RemovingRecurrentAppointmentEventArgs e)
		{
			RemovingRecurrentAppointmentEventHandler removingRecurrentAppointmentEventHandler = base.Events[Schedule.B] as RemovingRecurrentAppointmentEventHandler;
			if (removingRecurrentAppointmentEventHandler != null)
			{
				removingRecurrentAppointmentEventHandler(this, e);
			}
		}

		// Token: 0x14000019 RID: 25
		// (add) Token: 0x0600033E RID: 830 RVA: 0x00021E0A File Offset: 0x0002000A
		// (remove) Token: 0x0600033F RID: 831 RVA: 0x00021E1D File Offset: 0x0002001D
		[Description("Event fired when an exception for a recurrence pattern is about to be created.")]
		public event AppointmentCancelEventHandler CreatingRecurrenceException
		{
			add
			{
				base.Events.AddHandler(Schedule.C, value);
			}
			remove
			{
				base.Events.RemoveHandler(Schedule.C, value);
			}
		}

		// Token: 0x06000340 RID: 832 RVA: 0x00021E30 File Offset: 0x00020030
		protected virtual void OnCreatingRecurrenceException(AppointmentCancelEventArgs e)
		{
			AppointmentCancelEventHandler appointmentCancelEventHandler = base.Events[Schedule.C] as AppointmentCancelEventHandler;
			if (appointmentCancelEventHandler != null)
			{
				appointmentCancelEventHandler(this, e);
			}
		}

		// Token: 0x1400001A RID: 26
		// (add) Token: 0x06000341 RID: 833 RVA: 0x00021E5E File Offset: 0x0002005E
		// (remove) Token: 0x06000342 RID: 834 RVA: 0x00021E71 File Offset: 0x00020071
		[Description("Event fired when an exception for a recurrence pattern is created.")]
		public event AppointmentEventHandler RecurrenceExceptionCreated
		{
			add
			{
				base.Events.AddHandler(Schedule.D, value);
			}
			remove
			{
				base.Events.RemoveHandler(Schedule.D, value);
			}
		}

		// Token: 0x06000343 RID: 835 RVA: 0x00021E84 File Offset: 0x00020084
		protected virtual void OnRecurrenceExceptionCreated(AppointmentEventArgs e)
		{
			AppointmentEventHandler appointmentEventHandler = base.Events[Schedule.D] as AppointmentEventHandler;
			if (appointmentEventHandler != null)
			{
				appointmentEventHandler(this, e);
			}
		}

		// Token: 0x1400001B RID: 27
		// (add) Token: 0x06000344 RID: 836 RVA: 0x00021EB2 File Offset: 0x000200B2
		// (remove) Token: 0x06000345 RID: 837 RVA: 0x00021EC5 File Offset: 0x000200C5
		[Description("Event fired when the View property is changed")]
		public event EventHandler ViewChanged
		{
			add
			{
				base.Events.AddHandler(Schedule.E, value);
			}
			remove
			{
				base.Events.RemoveHandler(Schedule.E, value);
			}
		}

		// Token: 0x06000346 RID: 838 RVA: 0x00021ED8 File Offset: 0x000200D8
		protected virtual void OnViewChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[Schedule.E] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x1400001C RID: 28
		// (add) Token: 0x06000347 RID: 839 RVA: 0x00021F06 File Offset: 0x00020106
		// (remove) Token: 0x06000348 RID: 840 RVA: 0x00021F19 File Offset: 0x00020119
		[Description("Event fired when the value of the MinDate property is changed")]
		public event EventHandler MinDateChanged
		{
			add
			{
				base.Events.AddHandler(Schedule.F, value);
			}
			remove
			{
				base.Events.RemoveHandler(Schedule.F, value);
			}
		}

		// Token: 0x1400001D RID: 29
		// (add) Token: 0x06000349 RID: 841 RVA: 0x00021F2C File Offset: 0x0002012C
		// (remove) Token: 0x0600034A RID: 842 RVA: 0x00021F3F File Offset: 0x0002013F
		[Description("Event fired when the value of the MaxDate property is changed")]
		public event EventHandler MaxDateChanged
		{
			add
			{
				base.Events.AddHandler(Schedule.G, value);
			}
			remove
			{
				base.Events.RemoveHandler(Schedule.G, value);
			}
		}

		// Token: 0x0600034B RID: 843 RVA: 0x00021F54 File Offset: 0x00020154
		protected internal virtual void OnMaxDateChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[Schedule.G] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x0600034C RID: 844 RVA: 0x00021F84 File Offset: 0x00020184
		protected internal virtual void OnMinDateChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[Schedule.F] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x1400001E RID: 30
		// (add) Token: 0x0600034D RID: 845 RVA: 0x00021FB2 File Offset: 0x000201B2
		// (remove) Token: 0x0600034E RID: 846 RVA: 0x00021FC5 File Offset: 0x000201C5
		[Description("Event fired when the SelectedAppointments collection of the Schedule is changed.")]
		public event EventHandler SelectedAppointmentsChanged
		{
			add
			{
				base.Events.AddHandler(Schedule.H, value);
			}
			remove
			{
				base.Events.RemoveHandler(Schedule.H, value);
			}
		}

		// Token: 0x1400001F RID: 31
		// (add) Token: 0x0600034F RID: 847 RVA: 0x00021FD8 File Offset: 0x000201D8
		// (remove) Token: 0x06000350 RID: 848 RVA: 0x00021FEB File Offset: 0x000201EB
		public event EventHandler CurrentOwnerChanged
		{
			add
			{
				base.Events.AddHandler(Schedule.I, value);
			}
			remove
			{
				base.Events.RemoveHandler(Schedule.I, value);
			}
		}

		// Token: 0x06000351 RID: 849 RVA: 0x00022000 File Offset: 0x00020200
		protected virtual void OnCurrentOwnerChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[Schedule.I] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x14000020 RID: 32
		// (add) Token: 0x06000352 RID: 850 RVA: 0x0002202E File Offset: 0x0002022E
		// (remove) Token: 0x06000353 RID: 851 RVA: 0x00022041 File Offset: 0x00020241
		public event EventHandler SelectedDaysChanged
		{
			add
			{
				base.Events.AddHandler(Schedule.J, value);
			}
			remove
			{
				base.Events.RemoveHandler(Schedule.J, value);
			}
		}

		// Token: 0x06000354 RID: 852 RVA: 0x00022054 File Offset: 0x00020254
		protected virtual void OnSelectedDaysChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[Schedule.J] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x14000021 RID: 33
		// (add) Token: 0x06000355 RID: 853 RVA: 0x00022082 File Offset: 0x00020282
		// (remove) Token: 0x06000356 RID: 854 RVA: 0x00022095 File Offset: 0x00020295
		public event EventHandler OwnersChanged
		{
			add
			{
				base.Events.AddHandler(Schedule.K, value);
			}
			remove
			{
				base.Events.RemoveHandler(Schedule.K, value);
			}
		}

		// Token: 0x06000357 RID: 855 RVA: 0x000220A8 File Offset: 0x000202A8
		protected virtual void OnOwnersChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[Schedule.K] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x14000022 RID: 34
		// (add) Token: 0x06000358 RID: 856 RVA: 0x000220D6 File Offset: 0x000202D6
		// (remove) Token: 0x06000359 RID: 857 RVA: 0x000220E9 File Offset: 0x000202E9
		public event EventHandler FilterApplied
		{
			add
			{
				base.Events.AddHandler(Schedule.L, value);
			}
			remove
			{
				base.Events.RemoveHandler(Schedule.L, value);
			}
		}

		// Token: 0x0600035A RID: 858 RVA: 0x000220FC File Offset: 0x000202FC
		protected virtual void OnFilterApplied(EventArgs e)
		{
			EventHandler eventHandler = base.Events[Schedule.L] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x14000023 RID: 35
		// (add) Token: 0x0600035B RID: 859 RVA: 0x0002212A File Offset: 0x0002032A
		// (remove) Token: 0x0600035C RID: 860 RVA: 0x0002213D File Offset: 0x0002033D
		[Description("Occurs before the appointments in the control are filtered.")]
		public event CancelEventHandler ApplyingFilter
		{
			add
			{
				base.Events.AddHandler(Schedule.M, value);
			}
			remove
			{
				base.Events.RemoveHandler(Schedule.M, value);
			}
		}

		// Token: 0x0600035D RID: 861 RVA: 0x00022150 File Offset: 0x00020350
		protected virtual void OnApplyingFilter(CancelEventArgs e)
		{
			CancelEventHandler cancelEventHandler = base.Events[Schedule.M] as CancelEventHandler;
			if (cancelEventHandler != null)
			{
				cancelEventHandler(this, e);
			}
		}

		// Token: 0x14000024 RID: 36
		// (add) Token: 0x0600035E RID: 862 RVA: 0x0002217E File Offset: 0x0002037E
		// (remove) Token: 0x0600035F RID: 863 RVA: 0x00022191 File Offset: 0x00020391
		[Description("Occurs after a layout is loaded.")]
		public event EventHandler LayoutLoad
		{
			add
			{
				base.Events.AddHandler(Schedule.N, value);
			}
			remove
			{
				base.Events.AddHandler(Schedule.N, value);
			}
		}

		// Token: 0x06000360 RID: 864 RVA: 0x000221A4 File Offset: 0x000203A4
		protected virtual void OnLayoutLoad(EventArgs e)
		{
			EventHandler eventHandler = base.Events[Schedule.N] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x14000025 RID: 37
		// (add) Token: 0x06000361 RID: 865 RVA: 0x000221D2 File Offset: 0x000203D2
		// (remove) Token: 0x06000362 RID: 866 RVA: 0x000221E5 File Offset: 0x000203E5
		[Description("Occurs after the CurrentLayout property has changed.")]
		public event EventHandler CurrentLayoutChanged
		{
			add
			{
				base.Events.AddHandler(Schedule.O, value);
			}
			remove
			{
				base.Events.AddHandler(Schedule.O, value);
			}
		}

		// Token: 0x06000363 RID: 867 RVA: 0x000221F8 File Offset: 0x000203F8
		protected virtual void OnCurrentLayoutChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[Schedule.O] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x14000026 RID: 38
		// (add) Token: 0x06000364 RID: 868 RVA: 0x00022226 File Offset: 0x00020426
		// (remove) Token: 0x06000365 RID: 869 RVA: 0x00022239 File Offset: 0x00020439
		[Description("Occurs when the user scrolls the Schedule control.")]
		public event EventHandler Scroll
		{
			add
			{
				base.Events.AddHandler(Schedule.P, value);
			}
			remove
			{
				base.Events.AddHandler(Schedule.P, value);
			}
		}

		// Token: 0x06000366 RID: 870 RVA: 0x0002224C File Offset: 0x0002044C
		protected virtual void OnScroll(EventArgs e)
		{
			EventHandler eventHandler = base.Events[Schedule.P] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x14000027 RID: 39
		// (add) Token: 0x06000367 RID: 871 RVA: 0x0002227A File Offset: 0x0002047A
		// (remove) Token: 0x06000368 RID: 872 RVA: 0x0002228D File Offset: 0x0002048D
		[Description("Occurs before the CurrentLayout property changes")]
		public event CancelEventHandler CurrentLayoutChanging
		{
			add
			{
				base.Events.AddHandler(Schedule.Q, value);
			}
			remove
			{
				base.Events.AddHandler(Schedule.Q, value);
			}
		}

		// Token: 0x06000369 RID: 873 RVA: 0x000222A0 File Offset: 0x000204A0
		protected virtual void OnCurrentLayoutChanging(CancelEventArgs e)
		{
			CancelEventHandler cancelEventHandler = base.Events[Schedule.Q] as CancelEventHandler;
			if (cancelEventHandler != null)
			{
				cancelEventHandler(this, e);
			}
		}

		// Token: 0x0600036A RID: 874 RVA: 0x000222D0 File Offset: 0x000204D0
		protected virtual void OnSelectedAppointmentsChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[Schedule.H] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x14000028 RID: 40
		// (add) Token: 0x0600036B RID: 875 RVA: 0x000222FE File Offset: 0x000204FE
		// (remove) Token: 0x0600036C RID: 876 RVA: 0x00022311 File Offset: 0x00020511
		[Description("Event fired when the Dates collection of the Schedule is changed.")]
		public event EventHandler DatesChanged
		{
			add
			{
				base.Events.AddHandler(Schedule.R, value);
			}
			remove
			{
				base.Events.RemoveHandler(Schedule.R, value);
			}
		}

		// Token: 0x0600036D RID: 877 RVA: 0x00022324 File Offset: 0x00020524
		protected virtual void OnDatesChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[Schedule.R] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x14000029 RID: 41
		// (add) Token: 0x0600036E RID: 878 RVA: 0x00022352 File Offset: 0x00020552
		// (remove) Token: 0x0600036F RID: 879 RVA: 0x00022365 File Offset: 0x00020565
		[Description("Event fired when the DatesSource property of the Schedule changes.")]
		public event EventHandler DataSourceChanged
		{
			add
			{
				base.Events.AddHandler(Schedule.S, value);
			}
			remove
			{
				base.Events.RemoveHandler(Schedule.S, value);
			}
		}

		// Token: 0x06000370 RID: 880 RVA: 0x00022378 File Offset: 0x00020578
		protected virtual void OnDataSourceChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[Schedule.S] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x1400002A RID: 42
		// (add) Token: 0x06000371 RID: 881 RVA: 0x000223A6 File Offset: 0x000205A6
		// (remove) Token: 0x06000372 RID: 882 RVA: 0x000223B9 File Offset: 0x000205B9
		[Description("Event fired when the Interval property of the Schedule changes.")]
		public event EventHandler IntervalChanged
		{
			add
			{
				base.Events.AddHandler(Schedule.T, value);
			}
			remove
			{
				base.Events.RemoveHandler(Schedule.T, value);
			}
		}

		// Token: 0x06000373 RID: 883 RVA: 0x000223CC File Offset: 0x000205CC
		protected virtual void OnIntervalChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[Schedule.T] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x06000374 RID: 884 RVA: 0x000223FA File Offset: 0x000205FA
		protected override void OnBindingContextChanged(EventArgs e)
		{
			this.a(this.b, this.a, false);
			base.OnBindingContextChanged(e);
		}

		// Token: 0x06000375 RID: 885 RVA: 0x00022418 File Offset: 0x00020618
		public void SaveAppointments(Stream stream)
		{
			this.J = false;
			PropertyValue root = new PropertyValue(global::a.a("ᒼᓌᓑᓎᓍᓞᓕᓎ"), this);
			JanusLayoutWriter janusLayoutWriter = new JanusLayoutWriter(root, true);
			janusLayoutWriter.FillStream(stream);
			this.J = true;
		}

		// Token: 0x06000376 RID: 886 RVA: 0x00022454 File Offset: 0x00020654
		internal new void a(JanusLayoutWriter A_1, ScheduleAppointment A_2)
		{
			for (int i = 0; i < this.a.Count; i++)
			{
				ScheduleField a_ = this.a[i];
				if (A_2.DataRow != null)
				{
					object obj = this.a(A_2, a_);
					if (obj != null)
					{
						A_1.AddValue(global::a.a("ᒯᓒᓎᓕᓍ") + i, obj);
					}
				}
			}
		}

		// Token: 0x06000377 RID: 887 RVA: 0x000224B8 File Offset: 0x000206B8
		internal new void a(ScheduleAppointment A_1, JanusLayoutReader A_2)
		{
			object obj = this.b.List[A_1.f];
			if (obj is IEditableObject)
			{
				((IEditableObject)obj).BeginEdit();
			}
			this.b(obj, this.U(), A_1.d);
			this.b(obj, this.V(), A_1.EndTime);
			this.b(obj, this.W(), A_1.Text);
			this.b(obj, this.Y(), A_1.Owner);
			this.b(obj, this.X(), A_1.Description);
			int num = 0;
			foreach (object obj2 in this.a)
			{
				ScheduleField scheduleField = (ScheduleField)obj2;
				object propertyValue = JanusLayoutReader.GetPropertyValue(A_2, global::a.a("ᒯᓒᓎᓕᓍ") + num, scheduleField.Type, null);
				if (propertyValue != null)
				{
					this.b(obj, scheduleField.DataMember, propertyValue);
				}
				num++;
			}
			if (obj is IEditableObject)
			{
				((IEditableObject)obj).EndEdit();
			}
			if (this.FilterConditionApplied != null)
			{
				if (this.FilterConditionApplied.a(A_1))
				{
					this.a.c(A_1);
					return;
				}
			}
			else
			{
				this.a.c(A_1);
			}
		}

		// Token: 0x06000378 RID: 888 RVA: 0x00022620 File Offset: 0x00020820
		public void RetrieveFields()
		{
			if (this.b != null && !this.T())
			{
				this.a.Clear();
				PropertyDescriptorCollection itemProperties = this.b.GetItemProperties();
				foreach (object obj in itemProperties)
				{
					PropertyDescriptor propertyDescriptor = (PropertyDescriptor)obj;
					ScheduleField field = new ScheduleField(propertyDescriptor.Name);
					this.a.Add(field);
				}
			}
		}

		// Token: 0x06000379 RID: 889 RVA: 0x000226B0 File Offset: 0x000208B0
		public void LoadAppointments(Stream stream)
		{
			this.LoadAppointments(stream, true);
		}

		// Token: 0x0600037A RID: 890 RVA: 0x000226BC File Offset: 0x000208BC
		public void LoadAppointments(Stream stream, bool overwriteFields)
		{
			this.I = false;
			this.af = overwriteFields;
			this.DataSource = null;
			if (this.af)
			{
				this.a.Clear();
			}
			JanusLayoutReader janusLayoutReader = JanusLayoutReader.FromStream(stream);
			PropertyValue propertyValue = janusLayoutReader[global::a.a("ᒼᓌᓑᓎᓍᓞᓕᓎ")];
			if (propertyValue != null)
			{
				propertyValue.DeserializeObject(this);
			}
			this.O = true;
			this.n = true;
			base.Invalidate();
			this.OnAppointmentsLoaded(EventArgs.Empty);
			this.I = true;
			this.h(true);
		}

		// Token: 0x0600037B RID: 891 RVA: 0x00022740 File Offset: 0x00020940
		internal new void a(AppointmentEventArgs A_1)
		{
			this.OnAppointmentRead(A_1);
		}

		// Token: 0x0600037C RID: 892 RVA: 0x0002274C File Offset: 0x0002094C
		private new void b(ScheduleAppointment A_1, ScheduleAppointment A_2)
		{
			A_2.a(this.Fields);
			foreach (object obj in this.Fields)
			{
				ScheduleField scheduleField = (ScheduleField)obj;
				if (!this.b(scheduleField) && scheduleField.IncludeInCopy)
				{
					A_2.SetValue(scheduleField, A_1.GetValue(scheduleField));
				}
			}
			AppointmentCopiedEventArgs appointmentCopiedEventArgs = new AppointmentCopiedEventArgs(A_1, A_2);
			this.OnAppointmentCopied(appointmentCopiedEventArgs);
		}

		// Token: 0x0600037D RID: 893 RVA: 0x000227D8 File Offset: 0x000209D8
		private new bool b(ScheduleField A_1)
		{
			return A_1.DataMemberMapping != DataMemberMapping.Custom || string.Compare(A_1.DataMember, this.X(), true) == 0 || string.Compare(A_1.DataMember, this.W(), true) == 0 || string.Compare(A_1.DataMember, this.U(), true) == 0 || string.Compare(A_1.DataMember, this.V(), true) == 0 || string.Compare(A_1.DataMember, this.Y(), true) == 0 || string.Compare(A_1.DataMember, this.Z(), true) == 0 || string.Compare(A_1.DataMember, this.aa(), true) == 0;
		}

		// Token: 0x0600037E RID: 894 RVA: 0x00022890 File Offset: 0x00020A90
		internal JanusApplicationSettings aS()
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

		// Token: 0x0600037F RID: 895 RVA: 0x000228EC File Offset: 0x00020AEC
		public void LoadComponentSettings()
		{
			if (base.DesignMode)
			{
				return;
			}
			if (this.b())
			{
				MemoryStream memoryStream = new MemoryStream();
				this.SaveLayoutFile(memoryStream);
				byte[] defaultLayoutSettings = memoryStream.ToArray();
				this.aS().DefaultLayoutSettings = defaultLayoutSettings;
				memoryStream.Close();
				memoryStream.Dispose();
			}
			byte[] layoutSettings = this.aS().LayoutSettings;
			if (layoutSettings != null && layoutSettings.Length > 0)
			{
				MemoryStream memoryStream2 = new MemoryStream(layoutSettings);
				this.LoadLayoutFile(memoryStream2);
				memoryStream2.Close();
				memoryStream2.Dispose();
			}
		}

		// Token: 0x06000380 RID: 896 RVA: 0x00022969 File Offset: 0x00020B69
		public void ResetComponentSettings()
		{
			if (base.DesignMode)
			{
				return;
			}
			this.aS().Reset();
			this.LoadComponentSettings();
		}

		// Token: 0x06000381 RID: 897 RVA: 0x00022988 File Offset: 0x00020B88
		public void SaveComponentSettings()
		{
			MemoryStream memoryStream = new MemoryStream();
			this.SaveLayoutFile(memoryStream);
			byte[] layoutSettings = memoryStream.ToArray();
			this.aS().LayoutSettings = layoutSettings;
			this.aS().Save();
			memoryStream.Close();
			memoryStream.Dispose();
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x06000382 RID: 898 RVA: 0x000229CE File Offset: 0x00020BCE
		// (set) Token: 0x06000383 RID: 899 RVA: 0x000229D6 File Offset: 0x00020BD6
		[DefaultValue(false)]
		[Description("Indicates whether the control should automatically persist its application settings properties.")]
		public bool SaveSettings
		{
			get
			{
				return this.ag;
			}
			set
			{
				this.ag = value;
			}
		}

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x06000384 RID: 900 RVA: 0x000229DF File Offset: 0x00020BDF
		// (set) Token: 0x06000385 RID: 901 RVA: 0x00022A11 File Offset: 0x00020C11
		[Description("Gets or sets the value of the application settings key for the current instance of the control.")]
		public string SettingsKey
		{
			get
			{
				if (this.o.Length == 0 && base.Name != null && base.Name.Length > 0)
				{
					return base.Name;
				}
				return this.o;
			}
			set
			{
				this.o = value;
			}
		}

		// Token: 0x04000003 RID: 3
		private new const string _Deleted;

		// Token: 0x04000004 RID: 4
		private new const int _Deleted;

		// Token: 0x04000005 RID: 5
		private const string $FD$375;

		// Token: 0x04000006 RID: 6
		private const string $FD$376;

		// Token: 0x04000007 RID: 7
		private const string $FD$377;

		// Token: 0x04000008 RID: 8
		private const string $FD$378;

		// Token: 0x04000009 RID: 9
		private const string $FD$379;

		// Token: 0x0400000A RID: 10
		private const string $FD$37A;

		// Token: 0x0400000B RID: 11
		private const string $FD$37B;

		// Token: 0x0400000C RID: 12
		private new IContainer a;

		// Token: 0x0400000D RID: 13
		private new System.Windows.Forms.Timer a;

		// Token: 0x0400000E RID: 14
		internal new bool a;

		// Token: 0x0400000F RID: 15
		private new DateTime a;

		// Token: 0x04000010 RID: 16
		private new DateTime b;

		// Token: 0x04000011 RID: 17
		private new TimeSpan a;

		// Token: 0x04000012 RID: 18
		internal DateTime c;

		// Token: 0x04000013 RID: 19
		internal new ArrayList a;

		// Token: 0x04000014 RID: 20
		internal new bool b;

		// Token: 0x04000015 RID: 21
		internal bool c;

		// Token: 0x04000016 RID: 22
		private new TimeSpan b;

		// Token: 0x04000017 RID: 23
		private DateTime d;

		// Token: 0x04000018 RID: 24
		internal bool d;

		// Token: 0x04000019 RID: 25
		private new ScheduleAppointmentOwner a;

		// Token: 0x0400001A RID: 26
		internal bool e = true;

		// Token: 0x0400001B RID: 27
		internal bool f;

		// Token: 0x0400001C RID: 28
		internal new int a;

		// Token: 0x0400001D RID: 29
		private new Rectangle a;

		// Token: 0x0400001E RID: 30
		private new TriState a;

		// Token: 0x0400001F RID: 31
		private new int b = 52;

		// Token: 0x04000020 RID: 32
		internal int c;

		// Token: 0x04000021 RID: 33
		internal int d;

		// Token: 0x04000022 RID: 34
		private new JNSAP a = new JNSAP();

		// Token: 0x04000023 RID: 35
		internal int e;

		// Token: 0x04000024 RID: 36
		private new JNSBC a;

		// Token: 0x04000025 RID: 37
		internal new JNSV a;

		// Token: 0x04000026 RID: 38
		private new JNSAW a;

		// Token: 0x04000027 RID: 39
		private new ScheduleAppointment a;

		// Token: 0x04000028 RID: 40
		private new System.Windows.Forms.Timer b;

		// Token: 0x04000029 RID: 41
		private new JNSAU a;

		// Token: 0x0400002A RID: 42
		private new JNSAP b;

		// Token: 0x0400002B RID: 43
		private new JNSBC b;

		// Token: 0x0400002C RID: 44
		private JNSBC c;

		// Token: 0x0400002D RID: 45
		private new TriState b;

		// Token: 0x0400002E RID: 46
		private TriState c;

		// Token: 0x0400002F RID: 47
		private new JNSAT a;

		// Token: 0x04000030 RID: 48
		private new JNSAT b;

		// Token: 0x04000031 RID: 49
		internal bool g;

		// Token: 0x04000032 RID: 50
		private new bool h = true;

		// Token: 0x04000033 RID: 51
		private new ContextMenu a;

		// Token: 0x04000034 RID: 52
		private bool i;

		// Token: 0x04000035 RID: 53
		private TriState d;

		// Token: 0x04000036 RID: 54
		private new StringAlignment a = StringAlignment.Center;

		// Token: 0x04000037 RID: 55
		private bool j;

		// Token: 0x04000038 RID: 56
		private new bool k = true;

		// Token: 0x04000039 RID: 57
		private new ScheduleLicenseProvider.a a;

		// Token: 0x0400003A RID: 58
		private new static readonly object a = new object();

		// Token: 0x0400003B RID: 59
		private static bool l;

		// Token: 0x0400003C RID: 60
		private new float a;

		// Token: 0x0400003D RID: 61
		private new Color a = Color.Empty;

		// Token: 0x0400003E RID: 62
		private new string a = global::a.a("");

		// Token: 0x0400003F RID: 63
		private new ScheduleFormatStyle a;

		// Token: 0x04000040 RID: 64
		private new ScheduleFormatStyle b;

		// Token: 0x04000041 RID: 65
		private ScheduleFormatStyle c;

		// Token: 0x04000042 RID: 66
		private ScheduleFormatStyle d;

		// Token: 0x04000043 RID: 67
		private ScheduleFormatStyle e;

		// Token: 0x04000044 RID: 68
		private ScheduleFormatStyle f;

		// Token: 0x04000045 RID: 69
		private ScheduleFormatStyle g;

		// Token: 0x04000046 RID: 70
		private new ScheduleFormatStyle h;

		// Token: 0x04000047 RID: 71
		private ScheduleFormatStyle i;

		// Token: 0x04000048 RID: 72
		private ScheduleFormatStyle j;

		// Token: 0x04000049 RID: 73
		private new ScheduleFormatStyle k;

		// Token: 0x0400004A RID: 74
		private ScheduleFormatStyle l;

		// Token: 0x0400004B RID: 75
		private ScheduleFormatStyle m;

		// Token: 0x0400004C RID: 76
		private System.Windows.Forms.Timer c;

		// Token: 0x0400004D RID: 77
		private System.Windows.Forms.Timer d;

		// Token: 0x0400004E RID: 78
		private new JNSAS a;

		// Token: 0x0400004F RID: 79
		private int f;

		// Token: 0x04000050 RID: 80
		internal new ArrayList b = new ArrayList();

		// Token: 0x04000051 RID: 81
		private new ScheduleAppointmentOwnerCollection a;

		// Token: 0x04000052 RID: 82
		private new ScheduleAppointmentCollection a;

		// Token: 0x04000053 RID: 83
		internal new ScheduleAppointmentCollection b;

		// Token: 0x04000054 RID: 84
		private new RecurrenceAppointmentCollection a;

		// Token: 0x04000055 RID: 85
		internal DateTime e;

		// Token: 0x04000056 RID: 86
		private new DateCollection a;

		// Token: 0x04000057 RID: 87
		private new ScheduleHourRangeCollection a;

		// Token: 0x04000058 RID: 88
		private new WorkingHoursSchema a;

		// Token: 0x04000059 RID: 89
		internal bool m;

		// Token: 0x0400005A RID: 90
		private new ScheduleView a;

		// Token: 0x0400005B RID: 91
		private new ScheduleView b;

		// Token: 0x0400005C RID: 92
		private new ScheduleAppointment[] a;

		// Token: 0x0400005D RID: 93
		internal ArrayList c;

		// Token: 0x0400005E RID: 94
		internal bool n = true;

		// Token: 0x0400005F RID: 95
		internal int g;

		// Token: 0x04000060 RID: 96
		private new int h;

		// Token: 0x04000061 RID: 97
		private new HourEvenOdd a;

		// Token: 0x04000062 RID: 98
		private int i;

		// Token: 0x04000063 RID: 99
		internal ArrayList d;

		// Token: 0x04000064 RID: 100
		internal ArrayList e;

		// Token: 0x04000065 RID: 101
		private new string b = global::a.a("ᒷᓎᓡᓝᒉᒪᓙᓙᓘᓒᓗᓝᓖᓎᓗᓝ");

		// Token: 0x04000066 RID: 102
		private string c = global::a.a("ᒹᓛᓎᓟᓒᓘᓞᓜᒉᒪᓙᓙᓘᓒᓗᓝᓖᓎᓗᓝ");

		// Token: 0x04000067 RID: 103
		private string d = global::a.a("ᒬᓕᓒᓌᓔᒉᓝᓘᒉᓊᓍᓍᒉᓊᓙᓙᓘᓒᓗᓝᓖᓎᓗᓝ");

		// Token: 0x04000068 RID: 104
		private string e = global::a.a("ᒯᓛᓘᓖ");

		// Token: 0x04000069 RID: 105
		private string f = global::a.a("ᒽᓘ");

		// Token: 0x0400006A RID: 106
		private string g = global::a.a("");

		// Token: 0x0400006B RID: 107
		private new AlphaMode a = AlphaMode.Opaque;

		// Token: 0x0400006C RID: 108
		private new AlphaMode b;

		// Token: 0x0400006D RID: 109
		private AlphaMode c;

		// Token: 0x0400006E RID: 110
		private int j = 255;

		// Token: 0x0400006F RID: 111
		private bool o = true;

		// Token: 0x04000070 RID: 112
		private new ScheduleWatermarkImage a;

		// Token: 0x04000071 RID: 113
		private new ImageDrawMode a;

		// Token: 0x04000072 RID: 114
		private new Rectangle b = Rectangle.Empty;

		// Token: 0x04000073 RID: 115
		internal bool p;

		// Token: 0x04000074 RID: 116
		private new Font a;

		// Token: 0x04000075 RID: 117
		private new Font b;

		// Token: 0x04000076 RID: 118
		private new ScheduleDayOfWeek a = ScheduleDayOfWeek.Monday | ScheduleDayOfWeek.Tuesday | ScheduleDayOfWeek.Wednesday | ScheduleDayOfWeek.Thursday | ScheduleDayOfWeek.Friday;

		// Token: 0x04000077 RID: 119
		private new ScheduleDayOfWeek b = ScheduleDayOfWeek.Sunday;

		// Token: 0x04000078 RID: 120
		private ScheduleDayOfWeek c;

		// Token: 0x04000079 RID: 121
		private Font c;

		// Token: 0x0400007A RID: 122
		private new bool? a;

		// Token: 0x0400007B RID: 123
		private Font d;

		// Token: 0x0400007C RID: 124
		private bool q;

		// Token: 0x0400007D RID: 125
		private bool r = true;

		// Token: 0x0400007E RID: 126
		private new int k;

		// Token: 0x0400007F RID: 127
		private int l = 24;

		// Token: 0x04000080 RID: 128
		private TimeSpan c;

		// Token: 0x04000081 RID: 129
		private TimeSpan d;

		// Token: 0x04000082 RID: 130
		private int m = -1;

		// Token: 0x04000083 RID: 131
		internal int n;

		// Token: 0x04000084 RID: 132
		private int o;

		// Token: 0x04000085 RID: 133
		private bool s;

		// Token: 0x04000086 RID: 134
		private new Color b = Color.Empty;

		// Token: 0x04000087 RID: 135
		private Color c = Color.Empty;

		// Token: 0x04000088 RID: 136
		private new TimeHintOnAppointments a;

		// Token: 0x04000089 RID: 137
		internal bool t;

		// Token: 0x0400008A RID: 138
		private bool u;

		// Token: 0x0400008B RID: 139
		private DateTime f = DateTime.MinValue;

		// Token: 0x0400008C RID: 140
		internal new DragType a = DragType.ResizeLeft;

		// Token: 0x0400008D RID: 141
		internal new ScheduleAppointment b;

		// Token: 0x0400008E RID: 142
		private bool v = true;

		// Token: 0x0400008F RID: 143
		private bool w = true;

		// Token: 0x04000090 RID: 144
		private new JNSQ a;

		// Token: 0x04000091 RID: 145
		internal ScheduleAppointment c;

		// Token: 0x04000092 RID: 146
		private new DateRange a;

		// Token: 0x04000093 RID: 147
		private TimeSpan e = new TimeSpan(8, 0, 0);

		// Token: 0x04000094 RID: 148
		private new Cursor a;

		// Token: 0x04000095 RID: 149
		private DateTime g = DateTime.MinValue;

		// Token: 0x04000096 RID: 150
		private ScheduleAppointment d;

		// Token: 0x04000097 RID: 151
		internal new JNSAU b;

		// Token: 0x04000098 RID: 152
		private new DateTime h = DateTime.MinValue;

		// Token: 0x04000099 RID: 153
		private new Point a = Point.Empty;

		// Token: 0x0400009A RID: 154
		private new Point b = Point.Empty;

		// Token: 0x0400009B RID: 155
		private bool x;

		// Token: 0x0400009C RID: 156
		private bool y = true;

		// Token: 0x0400009D RID: 157
		internal new JNSAC a;

		// Token: 0x0400009E RID: 158
		internal TimeSpan f;

		// Token: 0x0400009F RID: 159
		internal int p;

		// Token: 0x040000A0 RID: 160
		private JNSBC d;

		// Token: 0x040000A1 RID: 161
		internal new JNSAR a;

		// Token: 0x040000A2 RID: 162
		private int q = 5;

		// Token: 0x040000A3 RID: 163
		private new JNSAR b;

		// Token: 0x040000A4 RID: 164
		private int r = -1;

		// Token: 0x040000A5 RID: 165
		internal bool z = true;

		// Token: 0x040000A6 RID: 166
		private int s;

		// Token: 0x040000A7 RID: 167
		private bool A = true;

		// Token: 0x040000A8 RID: 168
		private bool B = true;

		// Token: 0x040000A9 RID: 169
		private new AllowAppointmentDrag a = AllowAppointmentDrag.All;

		// Token: 0x040000AA RID: 170
		private bool C = true;

		// Token: 0x040000AB RID: 171
		private bool D;

		// Token: 0x040000AC RID: 172
		private bool E = true;

		// Token: 0x040000AD RID: 173
		private bool F = true;

		// Token: 0x040000AE RID: 174
		internal bool G = true;

		// Token: 0x040000AF RID: 175
		private new IList a;

		// Token: 0x040000B0 RID: 176
		private new object b;

		// Token: 0x040000B1 RID: 177
		private new BindingMemberInfo a;

		// Token: 0x040000B2 RID: 178
		private new CurrencyManager a;

		// Token: 0x040000B3 RID: 179
		private new ScheduleFieldCollection a;

		// Token: 0x040000B4 RID: 180
		internal bool H;

		// Token: 0x040000B5 RID: 181
		private new ScheduleLayout a;

		// Token: 0x040000B6 RID: 182
		private new ScheduleLayout b;

		// Token: 0x040000B7 RID: 183
		private bool I = true;

		// Token: 0x040000B8 RID: 184
		private new ScheduleLayoutCollection a;

		// Token: 0x040000B9 RID: 185
		private bool J = true;

		// Token: 0x040000BA RID: 186
		private new CurrencyManager b;

		// Token: 0x040000BB RID: 187
		private new BindingMemberInfo b;

		// Token: 0x040000BC RID: 188
		private BindingMemberInfo c;

		// Token: 0x040000BD RID: 189
		private BindingMemberInfo d;

		// Token: 0x040000BE RID: 190
		private BindingMemberInfo e;

		// Token: 0x040000BF RID: 191
		private BindingMemberInfo f;

		// Token: 0x040000C0 RID: 192
		private BindingMemberInfo g;

		// Token: 0x040000C1 RID: 193
		private new BindingMemberInfo h;

		// Token: 0x040000C2 RID: 194
		private new PropertyDescriptor a;

		// Token: 0x040000C3 RID: 195
		private new PropertyDescriptor b;

		// Token: 0x040000C4 RID: 196
		private PropertyDescriptor c;

		// Token: 0x040000C5 RID: 197
		private PropertyDescriptor d;

		// Token: 0x040000C6 RID: 198
		private PropertyDescriptor e;

		// Token: 0x040000C7 RID: 199
		private PropertyDescriptor f;

		// Token: 0x040000C8 RID: 200
		private PropertyDescriptor g;

		// Token: 0x040000C9 RID: 201
		private bool K;

		// Token: 0x040000CA RID: 202
		private new DataTable a;

		// Token: 0x040000CB RID: 203
		private new string h = global::a.a("");

		// Token: 0x040000CC RID: 204
		private string i = global::a.a("");

		// Token: 0x040000CD RID: 205
		private string j = global::a.a("");

		// Token: 0x040000CE RID: 206
		private new string k = global::a.a("");

		// Token: 0x040000CF RID: 207
		private string l = global::a.a("");

		// Token: 0x040000D0 RID: 208
		private string m = global::a.a("");

		// Token: 0x040000D1 RID: 209
		private string n = global::a.a("");

		// Token: 0x040000D2 RID: 210
		private new ScheduleFormatConditionCollection a;

		// Token: 0x040000D3 RID: 211
		private new IFilterCondition a;

		// Token: 0x040000D4 RID: 212
		private Font e;

		// Token: 0x040000D5 RID: 213
		internal new JNSAB a = new JNSAB();

		// Token: 0x040000D6 RID: 214
		internal new JNSAB b = new JNSAB();

		// Token: 0x040000D7 RID: 215
		private int t;

		// Token: 0x040000D8 RID: 216
		internal ArrayList f = new ArrayList();

		// Token: 0x040000D9 RID: 217
		internal ArrayList g = new ArrayList();

		// Token: 0x040000DA RID: 218
		private int u;

		// Token: 0x040000DB RID: 219
		private new ArrayList h = new ArrayList();

		// Token: 0x040000DC RID: 220
		private new HiddenAppointmentMode a;

		// Token: 0x040000DD RID: 221
		private int v;

		// Token: 0x040000DE RID: 222
		private DateTime i = DateTime.MaxValue.Date.AddYears(-1);

		// Token: 0x040000DF RID: 223
		private DateTime j = DateTime.MinValue.AddMonths(1);

		// Token: 0x040000E0 RID: 224
		private new Pen a;

		// Token: 0x040000E1 RID: 225
		private new Pen b;

		// Token: 0x040000E2 RID: 226
		private Pen c;

		// Token: 0x040000E3 RID: 227
		private Color d = Color.Black;

		// Token: 0x040000E4 RID: 228
		private Pen d;

		// Token: 0x040000E5 RID: 229
		private new ScheduleSelectedAppointments a;

		// Token: 0x040000E6 RID: 230
		private new TimeFormat a;

		// Token: 0x040000E7 RID: 231
		private Color e = Color.FromArgb(239, 226, 188);

		// Token: 0x040000E8 RID: 232
		private Color f = Color.FromArgb(248, 206, 106);

		// Token: 0x040000E9 RID: 233
		private Color g = Color.FromArgb(187, 85, 3);

		// Token: 0x040000EA RID: 234
		private new Brush a;

		// Token: 0x040000EB RID: 235
		private new Brush b;

		// Token: 0x040000EC RID: 236
		private bool L;

		// Token: 0x040000ED RID: 237
		private JNSBC e;

		// Token: 0x040000EE RID: 238
		private new ScheduleAppointmentOwner b;

		// Token: 0x040000EF RID: 239
		private new ClockStyle a = ClockStyle.Enhanced;

		// Token: 0x040000F0 RID: 240
		private new Appearance a = Appearance.Light3D;

		// Token: 0x040000F1 RID: 241
		private bool M;

		// Token: 0x040000F2 RID: 242
		private new ImageSource a = ImageSource.ExternalImageList;

		// Token: 0x040000F3 RID: 243
		private new ImageList a;

		// Token: 0x040000F4 RID: 244
		private int w = -2;

		// Token: 0x040000F5 RID: 245
		private int x = -2;

		// Token: 0x040000F6 RID: 246
		private int y = -2;

		// Token: 0x040000F7 RID: 247
		private new ImageList b;

		// Token: 0x040000F8 RID: 248
		private new OwnerDrawnArea a;

		// Token: 0x040000F9 RID: 249
		private Rectangle c = Rectangle.Empty;

		// Token: 0x040000FA RID: 250
		internal bool N = true;

		// Token: 0x040000FB RID: 251
		internal bool O;

		// Token: 0x040000FC RID: 252
		internal bool P = true;

		// Token: 0x040000FD RID: 253
		private new Interval a;

		// Token: 0x040000FE RID: 254
		private new HideSelection a = HideSelection.HideSelection;

		// Token: 0x040000FF RID: 255
		private bool Q = true;

		// Token: 0x04000100 RID: 256
		private bool R = true;

		// Token: 0x04000101 RID: 257
		private int z = -1;

		// Token: 0x04000102 RID: 258
		private new AddNewMode a;

		// Token: 0x04000103 RID: 259
		private bool S;

		// Token: 0x04000104 RID: 260
		private bool T = true;

		// Token: 0x04000105 RID: 261
		internal bool U;

		// Token: 0x04000106 RID: 262
		internal ScheduleAppointment e;

		// Token: 0x04000107 RID: 263
		private bool V;

		// Token: 0x04000108 RID: 264
		private bool W;

		// Token: 0x04000109 RID: 265
		private bool X;

		// Token: 0x0400010A RID: 266
		private int A = -1;

		// Token: 0x0400010B RID: 267
		private new AddAction a = AddAction.Code;

		// Token: 0x0400010C RID: 268
		private bool Y = true;

		// Token: 0x0400010D RID: 269
		private bool Z = true;

		// Token: 0x0400010E RID: 270
		private new DateTime k = DateTime.MaxValue;

		// Token: 0x0400010F RID: 271
		private ScheduleAppointment f;

		// Token: 0x04000110 RID: 272
		internal DateTime l = DateTime.MinValue;

		// Token: 0x04000111 RID: 273
		internal DateTime m = DateTime.MaxValue;

		// Token: 0x04000112 RID: 274
		private new ScheduleStoredFilterCollection a;

		// Token: 0x04000113 RID: 275
		private bool aa;

		// Token: 0x04000114 RID: 276
		internal bool ab;

		// Token: 0x04000115 RID: 277
		private new JNSI a;

		// Token: 0x04000116 RID: 278
		private int B = -1;

		// Token: 0x04000117 RID: 279
		private bool ac;

		// Token: 0x04000118 RID: 280
		private bool ad;

		// Token: 0x04000119 RID: 281
		private bool ae = true;

		// Token: 0x0400011A RID: 282
		private static readonly object c = new object();

		// Token: 0x0400011B RID: 283
		private static readonly object d = new object();

		// Token: 0x0400011C RID: 284
		private static readonly object e = new object();

		// Token: 0x0400011D RID: 285
		private static readonly object f = new object();

		// Token: 0x0400011E RID: 286
		private static readonly object g = new object();

		// Token: 0x0400011F RID: 287
		private new static readonly object h = new object();

		// Token: 0x04000120 RID: 288
		private static readonly object i = new object();

		// Token: 0x04000121 RID: 289
		private static readonly object j = new object();

		// Token: 0x04000122 RID: 290
		private new static readonly object k = new object();

		// Token: 0x04000123 RID: 291
		private static readonly object l = new object();

		// Token: 0x04000124 RID: 292
		private static readonly object m = new object();

		// Token: 0x04000125 RID: 293
		private static readonly object n = new object();

		// Token: 0x04000126 RID: 294
		private static readonly object o = new object();

		// Token: 0x04000127 RID: 295
		private static readonly object p = new object();

		// Token: 0x04000128 RID: 296
		private static readonly object q = new object();

		// Token: 0x04000129 RID: 297
		private static readonly object r = new object();

		// Token: 0x0400012A RID: 298
		private static readonly object s = new object();

		// Token: 0x0400012B RID: 299
		private static readonly object t = new object();

		// Token: 0x0400012C RID: 300
		private static readonly object u = new object();

		// Token: 0x0400012D RID: 301
		private static readonly object v = new object();

		// Token: 0x0400012E RID: 302
		private static readonly object w = new object();

		// Token: 0x0400012F RID: 303
		private static readonly object x = new object();

		// Token: 0x04000130 RID: 304
		private static readonly object y = new object();

		// Token: 0x04000131 RID: 305
		private static readonly object z = new object();

		// Token: 0x04000132 RID: 306
		private static readonly object A = new object();

		// Token: 0x04000133 RID: 307
		private static readonly object B = new object();

		// Token: 0x04000134 RID: 308
		private static readonly object C = new object();

		// Token: 0x04000135 RID: 309
		private static readonly object D = new object();

		// Token: 0x04000136 RID: 310
		private static readonly object E = new object();

		// Token: 0x04000137 RID: 311
		private static readonly object F = new object();

		// Token: 0x04000138 RID: 312
		private static readonly object G = new object();

		// Token: 0x04000139 RID: 313
		private static readonly object H = new object();

		// Token: 0x0400013A RID: 314
		private static readonly object I = new object();

		// Token: 0x0400013B RID: 315
		private static readonly object J = new object();

		// Token: 0x0400013C RID: 316
		private static readonly object K = new object();

		// Token: 0x0400013D RID: 317
		private static readonly object L = new object();

		// Token: 0x0400013E RID: 318
		private static readonly object M = new object();

		// Token: 0x0400013F RID: 319
		private static readonly object N = new object();

		// Token: 0x04000140 RID: 320
		private static readonly object O = new object();

		// Token: 0x04000141 RID: 321
		private static readonly object P = new object();

		// Token: 0x04000142 RID: 322
		private static readonly object Q = new object();

		// Token: 0x04000143 RID: 323
		private static readonly object R = new object();

		// Token: 0x04000144 RID: 324
		private static readonly object S = new object();

		// Token: 0x04000145 RID: 325
		private static readonly object T = new object();

		// Token: 0x04000146 RID: 326
		private bool af;

		// Token: 0x04000147 RID: 327
		private new JanusApplicationSettings a;

		// Token: 0x04000148 RID: 328
		private bool ag;

		// Token: 0x04000149 RID: 329
		private string o;
	}
}
