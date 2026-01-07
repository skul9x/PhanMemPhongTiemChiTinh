using System;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.Schedule
{
	// Token: 0x020000C7 RID: 199
	public class Reminder : IJanusXmlLayoutsSupport
	{
		// Token: 0x1700029C RID: 668
		// (get) Token: 0x06000E59 RID: 3673 RVA: 0x0006B271 File Offset: 0x00069471
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700029D RID: 669
		// (get) Token: 0x06000E5A RID: 3674 RVA: 0x0006B274 File Offset: 0x00069474
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700029E RID: 670
		// (get) Token: 0x06000E5B RID: 3675 RVA: 0x0006B277 File Offset: 0x00069477
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06000E5C RID: 3676 RVA: 0x0006B27C File Offset: 0x0006947C
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			this.b = (bool)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒮᓗᓊᓋᓕᓎᓍ"), typeof(bool), false);
			this.b = (TimeSpan)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒻᓎᓖᓒᓗᓍᓎᓛᒲᓗᓝᓎᓛᓟᓊᓕ"), typeof(TimeSpan), new TimeSpan(0, 15, 0));
			this.a = (TimeSpan)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒼᓗᓘᓘᓣᓎᓍᒲᓗᓝᓎᓛᓟᓊᓕ"), typeof(TimeSpan), new TimeSpan(0, 5, 0));
			this.a = (bool)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒪᓌᓝᓒᓟᓎ"), typeof(bool), true);
			if (this.a)
			{
				this.c = (bool)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒼᓗᓘᓘᓣᓎᓍ"), typeof(bool), false);
				this.a = (DateTime)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒼᓗᓘᓘᓣᓎᒽᓒᓖᓎ"), typeof(DateTime), DateTime.MaxValue);
			}
		}

		// Token: 0x06000E5D RID: 3677 RVA: 0x0006B3A8 File Offset: 0x000695A8
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			if (this.b)
			{
				info.AddValue(global::a.a("ᒮᓗᓊᓋᓕᓎᓍ"), this.b);
			}
			if (this.b != new TimeSpan(0, 15, 0))
			{
				info.AddValue(global::a.a("ᒻᓎᓖᓒᓗᓍᓎᓛᒲᓗᓝᓎᓛᓟᓊᓕ"), this.b);
			}
			if (this.a != new TimeSpan(0, 5, 0))
			{
				info.AddValue(global::a.a("ᒼᓗᓘᓘᓣᓎᓍᒲᓗᓝᓎᓛᓟᓊᓕ"), this.a);
			}
			if (!this.a)
			{
				info.AddValue(global::a.a("ᒪᓌᓝᓒᓟᓎ"), this.a);
			}
			if (this.a)
			{
				if (this.c)
				{
					info.AddValue(global::a.a("ᒼᓗᓘᓘᓣᓎᓍ"), this.c);
				}
				if (this.a != DateTime.MaxValue)
				{
					info.AddValue(global::a.a("ᒼᓗᓘᓘᓣᓎᒽᓒᓖᓎ"), this.a);
				}
			}
		}

		// Token: 0x06000E5E RID: 3678 RVA: 0x0006B4B4 File Offset: 0x000696B4
		public Reminder(ScheduleAppointment appointment)
		{
			if (appointment == null)
			{
				throw new ArgumentNullException();
			}
			this.a = appointment;
		}

		// Token: 0x06000E5F RID: 3679 RVA: 0x0006B506 File Offset: 0x00069706
		private void a(bool A_1, bool A_2)
		{
			this.a.a(A_1, A_2);
		}

		// Token: 0x06000E60 RID: 3680 RVA: 0x0006B518 File Offset: 0x00069718
		internal bool a()
		{
			if (this.b)
			{
				return true;
			}
			if (this.b != new TimeSpan(0, 15, 0))
			{
				return true;
			}
			if (this.a != new TimeSpan(0, 5, 0))
			{
				return true;
			}
			if (!this.a)
			{
				return true;
			}
			if (this.a)
			{
				if (this.c)
				{
					return true;
				}
				if (this.a != DateTime.MaxValue)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x1700029F RID: 671
		// (get) Token: 0x06000E61 RID: 3681 RVA: 0x0006B58F File Offset: 0x0006978F
		public ScheduleAppointment Appointment
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x06000E62 RID: 3682 RVA: 0x0006B598 File Offset: 0x00069798
		internal Reminder a()
		{
			Reminder reminder = (Reminder)base.MemberwiseClone();
			reminder.a = null;
			return reminder;
		}

		// Token: 0x06000E63 RID: 3683 RVA: 0x0006B5BC File Offset: 0x000697BC
		public void Snooze()
		{
			this.c = true;
			this.a = DateTime.Now.Add(this.a);
			this.a(true, true);
		}

		// Token: 0x06000E64 RID: 3684 RVA: 0x0006B5F1 File Offset: 0x000697F1
		internal bool b()
		{
			return this.a;
		}

		// Token: 0x06000E65 RID: 3685 RVA: 0x0006B5F9 File Offset: 0x000697F9
		internal void a(bool A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
			}
		}

		// Token: 0x06000E66 RID: 3686 RVA: 0x0006B60B File Offset: 0x0006980B
		internal DateTime a()
		{
			return this.a;
		}

		// Token: 0x06000E67 RID: 3687 RVA: 0x0006B613 File Offset: 0x00069813
		internal void a(DateTime A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06000E68 RID: 3688 RVA: 0x0006B61C File Offset: 0x0006981C
		public DateTime GetReminderDateTime()
		{
			if (this.c)
			{
				return this.a;
			}
			return this.a.StartTime.Subtract(this.b);
		}

		// Token: 0x06000E69 RID: 3689 RVA: 0x0006B654 File Offset: 0x00069854
		private bool c()
		{
			DateTime t = this.a.StartTime.Subtract(this.ReminderInterval);
			if (this.a.RecurrencePattern != null && t <= DateTime.Now && t >= this.a.RecurrencePattern.a())
			{
				this.a.RecurrencePattern.a(DateTime.Now);
				return false;
			}
			return true;
		}

		// Token: 0x170002A0 RID: 672
		// (get) Token: 0x06000E6A RID: 3690 RVA: 0x0006B6C5 File Offset: 0x000698C5
		// (set) Token: 0x06000E6B RID: 3691 RVA: 0x0006B6D0 File Offset: 0x000698D0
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
					AppointmentChangeCancelEventArgs appointmentChangeCancelEventArgs = new AppointmentChangeCancelEventArgs(this.a, AppointmentChange.ReminderEnabled, value);
					this.a.a(appointmentChangeCancelEventArgs);
					if (!appointmentChangeCancelEventArgs.Cancel)
					{
						this.b = value;
						bool a_ = true;
						if (!value && this.a.IsRecurring)
						{
							a_ = this.c();
						}
						if (this.a.a != RecurrenceState.Occurrence)
						{
							a_ = false;
						}
						this.a(a_, false);
						this.c = false;
						this.a.a(AppointmentChange.ReminderEnabled);
					}
				}
			}
		}

		// Token: 0x170002A1 RID: 673
		// (get) Token: 0x06000E6C RID: 3692 RVA: 0x0006B758 File Offset: 0x00069958
		public bool Snoozed
		{
			get
			{
				return this.c;
			}
		}

		// Token: 0x170002A2 RID: 674
		// (get) Token: 0x06000E6D RID: 3693 RVA: 0x0006B760 File Offset: 0x00069960
		// (set) Token: 0x06000E6E RID: 3694 RVA: 0x0006B768 File Offset: 0x00069968
		public TimeSpan SnoozedInterval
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
					this.a(true, true);
				}
			}
		}

		// Token: 0x170002A3 RID: 675
		// (get) Token: 0x06000E6F RID: 3695 RVA: 0x0006B787 File Offset: 0x00069987
		// (set) Token: 0x06000E70 RID: 3696 RVA: 0x0006B790 File Offset: 0x00069990
		public TimeSpan ReminderInterval
		{
			get
			{
				return this.b;
			}
			set
			{
				if (this.b != value)
				{
					AppointmentChangeCancelEventArgs appointmentChangeCancelEventArgs = new AppointmentChangeCancelEventArgs(this.a, AppointmentChange.ReminderInterval, value);
					this.a.a(appointmentChangeCancelEventArgs);
					if (!appointmentChangeCancelEventArgs.Cancel)
					{
						value = (TimeSpan)appointmentChangeCancelEventArgs.ProposedValue;
						this.b = value;
						this.a(true, false);
						this.a.a(AppointmentChange.ReminderInterval);
					}
				}
			}
		}

		// Token: 0x04000717 RID: 1815
		internal ScheduleAppointment a;

		// Token: 0x04000718 RID: 1816
		private bool a = true;

		// Token: 0x04000719 RID: 1817
		private DateTime a = DateTime.MaxValue;

		// Token: 0x0400071A RID: 1818
		internal bool b;

		// Token: 0x0400071B RID: 1819
		private bool c;

		// Token: 0x0400071C RID: 1820
		private TimeSpan a = new TimeSpan(0, 5, 0);

		// Token: 0x0400071D RID: 1821
		private TimeSpan b = new TimeSpan(0, 15, 0);
	}
}
