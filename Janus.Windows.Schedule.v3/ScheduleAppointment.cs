using System;
using System.ComponentModel;
using System.Drawing;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.Schedule
{
	// Token: 0x02000004 RID: 4
	public class ScheduleAppointment : ICloneable, IJanusXmlLayoutsSupport, JNSM
	{
		// Token: 0x17000098 RID: 152
		// (get) Token: 0x06000387 RID: 903 RVA: 0x00022BEB File Offset: 0x00020DEB
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return this.c;
			}
		}

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x06000388 RID: 904 RVA: 0x00022BF3 File Offset: 0x00020DF3
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x06000389 RID: 905 RVA: 0x00022BF6 File Offset: 0x00020DF6
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x0600038A RID: 906 RVA: 0x00022BFC File Offset: 0x00020DFC
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			this.a = (ScheduleFormatStyle)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), typeof(ScheduleFormatStyle), null);
			if (this.a != null)
			{
				this.a.a = this;
			}
			this.a = (Color)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒫᓘᓛᓍᓎᓛᒬᓘᓕᓘᓛ"), typeof(Color), Color.Blue);
			this.h = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡᒚ"), typeof(int), -1);
			this.i = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡᒛ"), typeof(int), -1);
			this.j = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡᒜ"), typeof(int), -1);
			this.k = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡᒝ"), typeof(int), -1);
			this.d = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒲᓖᓊᓐᓎᒴᓎᓢᒚ"), typeof(string), global::a.a(""));
			this.e = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒲᓖᓊᓐᓎᒴᓎᓢᒛ"), typeof(string), global::a.a(""));
			this.f = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒲᓖᓊᓐᓎᒴᓎᓢᒜ"), typeof(string), global::a.a(""));
			this.g = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒲᓖᓊᓐᓎᒴᓎᓢᒝ"), typeof(string), global::a.a(""));
			this.h = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒹᓛᓎᓏᓒᓡ"), typeof(string), string.Empty);
			PropertyValue propertyValue = info[global::a.a("ᒻᓎᓖᓒᓗᓍᓎᓛ")];
			if (propertyValue != null)
			{
				propertyValue.DeserializeObject(this.a);
			}
			this.j = (bool)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒪᓕᓕᒭᓊᓢᒮᓟᓎᓗᓝ"), typeof(bool), false);
			this.i = (bool)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒿᓒᓜᓒᓋᓕᓎ"), typeof(bool), true);
			this.c = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒴᓎᓢ"), typeof(string), string.Empty);
			if (this.a)
			{
				this.a = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒭᓎᓜᓌᓛᓒᓙᓝᓒᓘᓗ"), typeof(string), string.Empty);
				this.c = (DateTime)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒮᓗᓍᒽᓒᓖᓎ"), typeof(DateTime), DateTime.MinValue);
				this.d = (DateTime)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒼᓝᓊᓛᓝᒽᓒᓖᓎ"), typeof(DateTime), DateTime.MinValue);
				this.b = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒽᓎᓡᓝ"), typeof(string), string.Empty);
				PropertyValue propertyValue2 = info[global::a.a("ᒻᓎᓌᓞᓛᓛᓎᓗᓌᓎᒹᓊᓝᓝᓎᓛᓗ")];
				if (propertyValue2 != null)
				{
					RecurrencePattern recurrencePattern = new RecurrencePattern();
					propertyValue2.DeserializeObject(recurrencePattern);
					this.RecurrencePattern = recurrencePattern;
				}
				else if (this.a != RecurrenceState.Exception)
				{
					this.RecurrencePattern = null;
				}
				string text = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒽᓊᓐ"), typeof(string), null);
				if (text != null)
				{
					string text2 = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒽᓊᓐᒽᓢᓙᓎᒷᓊᓖᓎ"), typeof(string), null);
					if (text2 != null)
					{
						try
						{
							Type type = Type.GetType(text2);
							this.b = PropertyValue.ConvertValue(text, type);
							goto IL_40F;
						}
						catch
						{
							this.b = text;
							goto IL_40F;
						}
					}
					this.b = text;
				}
				else
				{
					this.b = null;
				}
				IL_40F:
				string text3 = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒸᓠᓗᓎᓛ"), typeof(string), null);
				if (text3 != null)
				{
					string text4 = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒸᓠᓗᓎᓛᒽᓢᓙᓎᒷᓊᓖᓎ"), typeof(string), null);
					try
					{
						if (text4 != null)
						{
							Type type2 = Type.GetType(text4);
							this.d = PropertyValue.ConvertValue(text3, type2);
						}
						else
						{
							this.d = text3;
						}
						goto IL_491;
					}
					catch
					{
						this.d = text3;
						goto IL_491;
					}
				}
				this.d = null;
				IL_491:
				this.a = this.c.Subtract(this.d);
			}
		}

		// Token: 0x0600038B RID: 907 RVA: 0x000230D0 File Offset: 0x000212D0
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			if (this.a != null && !this.a.b())
			{
				info.AddValue(global::a.a("ᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.a);
			}
			if (this.a != Color.Blue)
			{
				info.AddValue(global::a.a("ᒫᓘᓛᓍᓎᓛᒬᓘᓕᓘᓛ"), this.a);
			}
			if (this.h != -1)
			{
				info.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡᒚ"), this.h);
			}
			if (this.i != -1)
			{
				info.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡᒛ"), this.i);
			}
			if (this.j != -1)
			{
				info.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡᒜ"), this.j);
			}
			if (this.k != -1)
			{
				info.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡᒝ"), this.k);
			}
			if (this.d.Length > 0)
			{
				info.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒴᓎᓢᒚ"), this.d);
			}
			if (this.e.Length > 0)
			{
				info.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒴᓎᓢᒛ"), this.e);
			}
			if (this.f.Length > 0)
			{
				info.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒴᓎᓢᒜ"), this.f);
			}
			if (this.g.Length > 0)
			{
				info.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒴᓎᓢᒝ"), this.g);
			}
			if (this.h.Length > 0)
			{
				info.AddValue(global::a.a("ᒹᓛᓎᓏᓒᓡ"), this.h);
			}
			if (this.a.a())
			{
				info.AddValue(global::a.a("ᒻᓎᓖᓒᓗᓍᓎᓛ"), this.a);
			}
			if (this.j)
			{
				info.AddValue(global::a.a("ᒪᓕᓕᒭᓊᓢᒮᓟᓎᓗᓝ"), this.j);
			}
			if (!this.i)
			{
				info.AddValue(global::a.a("ᒿᓒᓜᓒᓋᓕᓎ"), this.i);
			}
			if (this.c != null && this.c.Length > 0)
			{
				info.AddValue(global::a.a("ᒴᓎᓢ"), this.c);
			}
			if (this.a)
			{
				if (this.a.Length > 0)
				{
					info.AddValue(global::a.a("ᒭᓎᓜᓌᓛᓒᓙᓝᓒᓘᓗ"), this.a);
				}
				if (this.c != DateTime.MinValue)
				{
					info.AddValue(global::a.a("ᒮᓗᓍᒽᓒᓖᓎ"), this.c);
				}
				if (this.b.Length > 0)
				{
					info.AddValue(global::a.a("ᒽᓎᓡᓝ"), this.b);
				}
				if (!this.d.Equals(DateTime.MinValue))
				{
					info.AddValue(global::a.a("ᒼᓝᓊᓛᓝᒽᓒᓖᓎ"), this.d);
				}
				if (this.a != null)
				{
					info.AddValue(global::a.a("ᒻᓎᓌᓞᓛᓛᓎᓗᓌᓎᒹᓊᓝᓝᓎᓛᓗ"), this.RecurrencePattern);
				}
				if (this.b != null)
				{
					if (this.b.GetType() != typeof(string))
					{
						info.AddValue(global::a.a("ᒽᓊᓐᒽᓢᓙᓎᒷᓊᓖᓎ"), this.b.GetType().FullName);
					}
					if (this.b.GetType().IsEnum)
					{
						int num = (int)this.b;
						info.AddValue(global::a.a("ᒽᓊᓐ"), this.b);
					}
					else
					{
						if (this.b.GetType() != typeof(string))
						{
							info.AddValue(global::a.a("ᒽᓊᓐᒽᓢᓙᓎᒷᓊᓖᓎ"), this.b.GetType().FullName);
						}
						info.AddValue(global::a.a("ᒽᓊᓐ"), this.b);
					}
				}
				if (this.d != null)
				{
					if (this.d.GetType() != typeof(string))
					{
						info.AddValue(global::a.a("ᒸᓠᓗᓎᓛᒽᓢᓙᓎᒷᓊᓖᓎ"), this.d.GetType().FullName);
					}
					info.AddValue(global::a.a("ᒸᓠᓗᓎᓛ"), this.d);
				}
				if (this.Schedule != null)
				{
					this.Schedule.a(info, this);
				}
			}
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x0600038C RID: 908 RVA: 0x00023508 File Offset: 0x00021708
		int JNSM.DefaultAlpha
		{
			get
			{
				return -1;
			}
		}

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x0600038D RID: 909 RVA: 0x0002350B File Offset: 0x0002170B
		AlphaMode JNSM.BackColorAlphaMode
		{
			get
			{
				return AlphaMode.Empty;
			}
		}

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x0600038E RID: 910 RVA: 0x0002350E File Offset: 0x0002170E
		float JNSM.DefaultBlend
		{
			get
			{
				return -1f;
			}
		}

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x0600038F RID: 911 RVA: 0x00023515 File Offset: 0x00021715
		Color JNSM.BlendColor
		{
			get
			{
				return Color.Empty;
			}
		}

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x06000390 RID: 912 RVA: 0x0002351C File Offset: 0x0002171C
		AlphaMode JNSM.ForeColorAlphaMode
		{
			get
			{
				return AlphaMode.Empty;
			}
		}

		// Token: 0x06000391 RID: 913 RVA: 0x0002351F File Offset: 0x0002171F
		void JNSM.InvalidateFormatStyleLayout()
		{
			if (this.a == RecurrenceState.Occurrence)
			{
				this.e();
			}
			if (this.Schedule != null)
			{
				this.b(true);
				if (this.a == RecurrenceState.Master)
				{
					this.Schedule.au();
				}
			}
		}

		// Token: 0x06000392 RID: 914 RVA: 0x00023554 File Offset: 0x00021754
		public ScheduleAppointment(DateTime appointmentStart, DateTime appointmentEnd)
		{
			if (appointmentEnd < appointmentStart)
			{
				throw new InvalidOperationException();
			}
			this.d = appointmentStart;
			this.c = appointmentEnd;
			this.a = new TimeSpan(this.c.Ticks - this.d.Ticks);
			this.a = new Reminder(this);
		}

		// Token: 0x06000393 RID: 915 RVA: 0x00023698 File Offset: 0x00021898
		public ScheduleAppointment()
		{
			this.a = new Reminder(this);
			this.d = DateTime.Today;
			this.c = DateTime.Today;
		}

		// Token: 0x06000394 RID: 916 RVA: 0x000237B4 File Offset: 0x000219B4
		public ScheduleAppointment(DateTime appointmentStart, DateTime appointmentEnd, string text)
		{
			if (appointmentEnd < appointmentStart)
			{
				throw new InvalidOperationException(global::a.a("ᒽᓑᓎᒉᓜᓝᓊᓛᓝᒉᓝᓒᓖᓎᒉᓖᓞᓜᓝᒉᓋᓎᒉᓋᓒᓐᓐᓎᓛᒉᓝᓑᓊᓗᒉᓝᓑᓎᒉᓎᓗᓍᒉᓝᓒᓖᓎ"));
			}
			this.d = appointmentStart;
			this.c = appointmentEnd;
			this.a = new TimeSpan(this.c.Ticks - this.d.Ticks);
			this.b = text;
			this.a = new Reminder(this);
		}

		// Token: 0x06000395 RID: 917 RVA: 0x00023908 File Offset: 0x00021B08
		public ScheduleAppointment(DateTime appointmentStart)
		{
			this.d = appointmentStart;
			this.a = new Reminder(this);
		}

		// Token: 0x06000396 RID: 918 RVA: 0x00023A14 File Offset: 0x00021C14
		public ScheduleAppointment(DateTime appointmentStart, string text)
		{
			this.d = appointmentStart;
			this.c = this.d;
			this.b = text;
			this.a = new Reminder(this);
		}

		// Token: 0x06000397 RID: 919 RVA: 0x00023B34 File Offset: 0x00021D34
		public object Clone()
		{
			ScheduleAppointment scheduleAppointment;
			if (this.Schedule == null)
			{
				scheduleAppointment = new ScheduleAppointment(this.d, this.c);
			}
			else
			{
				scheduleAppointment = this.Schedule.a(this.d, this.c, this.b);
			}
			scheduleAppointment.j = this.j;
			scheduleAppointment.a = this.a;
			scheduleAppointment.a = this.a;
			scheduleAppointment.h = this.h;
			scheduleAppointment.i = this.i;
			scheduleAppointment.j = this.j;
			scheduleAppointment.k = this.k;
			scheduleAppointment.d = this.d;
			scheduleAppointment.e = this.e;
			scheduleAppointment.f = this.f;
			scheduleAppointment.g = this.g;
			scheduleAppointment.b = this.b;
			scheduleAppointment.a = this.a.a();
			scheduleAppointment.a.a = scheduleAppointment;
			scheduleAppointment.i = this.i;
			if (this.a != null)
			{
				scheduleAppointment.a = this.a.a(scheduleAppointment);
				scheduleAppointment.a = RecurrenceState.Master;
			}
			if (this.a != null)
			{
				scheduleAppointment.a = this.a.a();
				scheduleAppointment.a.a = scheduleAppointment;
			}
			scheduleAppointment.b = this.b;
			scheduleAppointment.d = this.d;
			return scheduleAppointment;
		}

		// Token: 0x06000398 RID: 920 RVA: 0x00023C98 File Offset: 0x00021E98
		internal object a()
		{
			ScheduleAppointment scheduleAppointment;
			if (this.Schedule == null)
			{
				scheduleAppointment = new ScheduleAppointment(this.d, this.c);
			}
			else
			{
				scheduleAppointment = this.Schedule.a(this.d, this.c, this.b);
			}
			scheduleAppointment.j = this.j;
			scheduleAppointment.a = this.a;
			scheduleAppointment.a = this.a;
			scheduleAppointment.h = this.h;
			scheduleAppointment.i = this.i;
			scheduleAppointment.j = this.j;
			scheduleAppointment.k = this.k;
			scheduleAppointment.d = this.d;
			scheduleAppointment.e = this.e;
			scheduleAppointment.f = this.f;
			scheduleAppointment.g = this.g;
			scheduleAppointment.b = this.b;
			scheduleAppointment.a = this.a.a();
			scheduleAppointment.a.a = scheduleAppointment;
			scheduleAppointment.i = this.i;
			if (this.a != null)
			{
				scheduleAppointment.a = this.a.a();
				scheduleAppointment.a.a = scheduleAppointment;
			}
			scheduleAppointment.h = this.h;
			scheduleAppointment.b = this.b;
			scheduleAppointment.d = this.d;
			return scheduleAppointment;
		}

		// Token: 0x06000399 RID: 921 RVA: 0x00023DE4 File Offset: 0x00021FE4
		internal ScheduleAppointment a(DateTime A_1, DateTime A_2)
		{
			ScheduleAppointment scheduleAppointment = this.CreateRecurrentInstance(A_1, A_2);
			scheduleAppointment.Move(A_1, A_2);
			scheduleAppointment.j = this.j;
			scheduleAppointment.a = this.a;
			scheduleAppointment.a = this.a;
			scheduleAppointment.h = this.h;
			scheduleAppointment.i = this.i;
			scheduleAppointment.j = this.j;
			scheduleAppointment.k = this.k;
			scheduleAppointment.d = this.d;
			scheduleAppointment.e = this.e;
			scheduleAppointment.f = this.f;
			scheduleAppointment.g = this.g;
			scheduleAppointment.b = this.b;
			scheduleAppointment.a = this.a.a();
			scheduleAppointment.a.a = scheduleAppointment;
			scheduleAppointment.i = this.i;
			if (this.a != null)
			{
				scheduleAppointment.a = this.a.a();
				scheduleAppointment.a.a = scheduleAppointment;
			}
			scheduleAppointment.h = this.h;
			scheduleAppointment.b = this.b;
			scheduleAppointment.d = this.d;
			if (scheduleAppointment.a != null && scheduleAppointment.a.Enabled)
			{
				DateTime reminderDateTime = scheduleAppointment.Reminder.GetReminderDateTime();
				if (reminderDateTime <= this.RecurrencePattern.a())
				{
					scheduleAppointment.a.b = false;
				}
			}
			scheduleAppointment.a = RecurrenceState.Occurrence;
			return scheduleAppointment;
		}

		// Token: 0x0600039A RID: 922 RVA: 0x00023F4C File Offset: 0x0002214C
		protected virtual ScheduleAppointment CreateRecurrentInstance(DateTime startTime, DateTime endTime)
		{
			if (this.Schedule != null)
			{
				return this.Schedule.a(startTime, endTime, global::a.a(""));
			}
			return new ScheduleAppointment(startTime, endTime);
		}

		// Token: 0x0600039B RID: 923 RVA: 0x00023F78 File Offset: 0x00022178
		internal ScheduleAppointment a()
		{
			ScheduleAppointment scheduleAppointment = (ScheduleAppointment)this.a();
			scheduleAppointment.a = this;
			scheduleAppointment.b = this.b;
			return scheduleAppointment;
		}

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x0600039C RID: 924 RVA: 0x00023FA5 File Offset: 0x000221A5
		// (set) Token: 0x0600039D RID: 925 RVA: 0x00023FB0 File Offset: 0x000221B0
		public bool Selected
		{
			get
			{
				return this.d;
			}
			set
			{
				if (this.d != value)
				{
					if (this.Schedule != null && this.d)
					{
						this.a.l(this);
					}
					this.d = value;
					if (this.Schedule != null && this.d)
					{
						this.a.m(this);
					}
				}
			}
		}

		// Token: 0x0600039E RID: 926 RVA: 0x00024008 File Offset: 0x00022208
		internal void a(bool A_1, bool A_2)
		{
			if (this.a == RecurrenceState.Occurrence && A_1)
			{
				this.e();
			}
			if (this.a == RecurrenceState.Master && this.a.a() == DateTime.MinValue && this.a != null && this.a.Enabled)
			{
				this.a.a(DateTime.Now.Subtract(this.a.ReminderInterval));
			}
			if (this.Schedule != null)
			{
				if (A_2 && this.a != null && this.a.Enabled)
				{
					this.a.v(this);
				}
				if (this.a == RecurrenceState.Occurrence)
				{
					this.a.h(this.MasterAppointment);
					return;
				}
				this.a.h(this);
			}
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x0600039F RID: 927 RVA: 0x000240D3 File Offset: 0x000222D3
		public ScheduleFormatStyle FormatStyle
		{
			get
			{
				if (this.a == null)
				{
					this.a = new ScheduleFormatStyle(this, PredefinedStyle.None);
				}
				return this.a;
			}
		}

		// Token: 0x060003A0 RID: 928 RVA: 0x000240F0 File Offset: 0x000222F0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetFormatStyle()
		{
			if (this.a != null && !this.a.b())
			{
				this.a.a = null;
				this.a = new ScheduleFormatStyle(this, PredefinedStyle.None);
			}
		}

		// Token: 0x060003A1 RID: 929 RVA: 0x00024120 File Offset: 0x00022320
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeFormatStyle()
		{
			return this.a != null && !this.a.b();
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x060003A2 RID: 930 RVA: 0x0002413A File Offset: 0x0002233A
		public RecurrenceState RecurrenceState
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x060003A3 RID: 931 RVA: 0x00024142 File Offset: 0x00022342
		public bool IsRecurring
		{
			get
			{
				return this.a != RecurrenceState.NotRecurring;
			}
		}

		// Token: 0x060003A4 RID: 932 RVA: 0x00024150 File Offset: 0x00022350
		private bool a()
		{
			return (this.a != null && !this.a.b()) || this.a != Color.Blue || (this.h != -1 || this.d.Length > 0) || (this.i != -1 || this.e.Length > 0) || (this.j != -1 || this.f.Length > 0) || (this.k != -1 || this.g.Length > 0) || this.h.Length > 0 || (this.c != null && this.c.Length > 0) || this.a.a();
		}

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x060003A5 RID: 933 RVA: 0x00024224 File Offset: 0x00022424
		// (set) Token: 0x060003A6 RID: 934 RVA: 0x00024274 File Offset: 0x00022474
		public string SettingsInfo
		{
			get
			{
				if (this.a())
				{
					PropertyValue root = new PropertyValue(global::a.a("ᒪᓙᓙᓘᓒᓗᓝᓖᓎᓗᓝᒵᓊᓢᓘᓞᓝᒲᓗᓏᓘ"), this);
					this.a = false;
					JanusLayoutWriter janusLayoutWriter = new JanusLayoutWriter(root, true);
					string result = janusLayoutWriter.ToString();
					this.a = true;
					return result;
				}
				return global::a.a("");
			}
			set
			{
				JanusLayoutReader janusLayoutReader = JanusLayoutReader.FromString(value);
				PropertyValue propertyValue = janusLayoutReader[global::a.a("ᒪᓙᓙᓘᓒᓗᓝᓖᓎᓗᓝᒵᓊᓢᓘᓞᓝᒲᓗᓏᓘ")];
				if (propertyValue != null)
				{
					this.a = false;
					propertyValue.DeserializeObject(this);
					this.a = true;
				}
			}
		}

		// Token: 0x060003A7 RID: 935 RVA: 0x000242B1 File Offset: 0x000224B1
		internal void a()
		{
			this.f = true;
		}

		// Token: 0x060003A8 RID: 936 RVA: 0x000242BA File Offset: 0x000224BA
		internal void b()
		{
			if (this.f)
			{
				this.f = false;
				if (this.a != null)
				{
					this.a.a();
				}
			}
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x060003A9 RID: 937 RVA: 0x000242E0 File Offset: 0x000224E0
		// (set) Token: 0x060003AA RID: 938 RVA: 0x0002433C File Offset: 0x0002253C
		public string RecurrencePatternInfo
		{
			get
			{
				switch (this.a)
				{
				case RecurrenceState.Exception:
					if (this.a != null)
					{
						return this.a().a();
					}
					return global::a.a("");
				case RecurrenceState.Master:
					return this.RecurrencePattern.a();
				default:
					return global::a.a("");
				}
			}
			set
			{
				JanusLayoutReader janusLayoutReader = JanusLayoutReader.FromString(value);
				PropertyValue propertyValue = janusLayoutReader[global::a.a("ᒻᓎᓌᓞᓛᓛᓎᓗᓌᓎᒹᓊᓝᓝᓎᓛᓗ")];
				if (propertyValue != null)
				{
					RecurrencePattern recurrencePattern = this.a;
					if (recurrencePattern == null)
					{
						recurrencePattern = new RecurrencePattern();
					}
					recurrencePattern.b = this.f;
					recurrencePattern.a = this;
					propertyValue.DeserializeObject(recurrencePattern);
					this.RecurrencePattern = recurrencePattern;
					return;
				}
				propertyValue = janusLayoutReader[global::a.a("ᒻᓎᓌᓞᓛᓛᓎᓗᓌᓎᒮᓡᓌᓎᓙᓝᓒᓘᓗ")];
				if (propertyValue != null)
				{
					this.f = false;
					this.a = new RecurrenceException();
					this.a.Appointment = this;
					this.a.a = false;
					propertyValue.DeserializeObject(this.a);
					this.a.a = true;
					this.a = RecurrenceState.Exception;
					return;
				}
				this.a = RecurrenceState.NotRecurring;
			}
		}

		// Token: 0x060003AB RID: 939 RVA: 0x000243FB File Offset: 0x000225FB
		internal void a(ScheduleAppointment A_1)
		{
			this.b = A_1;
			if (this.b != null)
			{
				this.a = this.b.Schedule;
			}
		}

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x060003AC RID: 940 RVA: 0x0002441D File Offset: 0x0002261D
		public ScheduleAppointment MasterAppointment
		{
			get
			{
				return this.b;
			}
		}

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x060003AD RID: 941 RVA: 0x00024425 File Offset: 0x00022625
		// (set) Token: 0x060003AE RID: 942 RVA: 0x00024468 File Offset: 0x00022668
		public RecurrencePattern RecurrencePattern
		{
			get
			{
				if (this.IsRecurring)
				{
					if (this.MasterAppointment != null)
					{
						return this.MasterAppointment.RecurrencePattern;
					}
					if (this.a() != null && this.a == null)
					{
						return this.a().RecurrencePattern;
					}
				}
				return this.a;
			}
			set
			{
				if (this.RecurrencePattern != value)
				{
					if (this.MasterAppointment != null)
					{
						this.MasterAppointment.RecurrencePattern = value;
						return;
					}
					if (value != null && value.MasterAppointment != null && value.MasterAppointment != this)
					{
						throw new InvalidOperationException(global::a.a("ᒽᓑᓎᒉᒻᓎᓌᓞᓛᓛᓎᓗᓌᓎᒹᓊᓝᓝᓎᓛᓗᒉᓌᓊᓗᒉᓗᓘᓝᒉᓋᓎᓕᓘᓐᒉᓝᓘᒉᓝᓠᓘᒉᓍᓒᓏᓏᓎᓛᓎᓗᓝᒉᓊᓙᓙᓘᓒᓗᓝᓖᓎᓗᓝᓜ"));
					}
					if (this.a != null)
					{
						this.a.Exceptions.Clear();
					}
					if (value == null)
					{
						this.a = RecurrenceState.NotRecurring;
					}
					else
					{
						this.a = RecurrenceState.Master;
					}
					this.a = value;
					if (this.a != null)
					{
						if (this.a != null && this.a.a() == DateTime.MinValue)
						{
							this.a.a(DateTime.Today);
						}
						if (this.a.PatternStartDate == DateTime.MinValue)
						{
							this.a.PatternStartDate = this.StartTime.Date;
						}
						if (this.a.DayOfWeek == (ScheduleDayOfWeek)0)
						{
							this.a.DayOfWeek = JNSW.a(this.StartTime.Date.DayOfWeek);
						}
						if (this.a.StartTime == TimeSpan.Zero && this.RecurrencePattern.EndTime == TimeSpan.Zero)
						{
							this.a.BeginEdit();
							this.a.StartTime = this.StartTime.TimeOfDay;
							this.a.Duration = this.EndTime.Subtract(this.StartTime);
							this.a.EndEdit();
						}
						this.a.a = this;
					}
					this.e();
					if (this.a != null && this.g)
					{
						this.a.a(this, AppointmentChange.RecurrencePattern);
					}
					if (this.a != null && this.a.Exceptions.Count > 0 && this.Schedule != null)
					{
						foreach (object obj in this.a.Exceptions)
						{
							RecurrenceException ex = (RecurrenceException)obj;
							this.Schedule.t(ex.Appointment);
						}
					}
				}
			}
		}

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x060003AF RID: 943 RVA: 0x000246BC File Offset: 0x000228BC
		[Browsable(false)]
		public Schedule Schedule
		{
			get
			{
				if (this.a != null)
				{
					this.a = this.a.Schedule;
					return this.a;
				}
				if (this.a != null)
				{
					return this.a;
				}
				if (this.b != null)
				{
					return this.b.Schedule;
				}
				return null;
			}
		}

		// Token: 0x060003B0 RID: 944 RVA: 0x0002470D File Offset: 0x0002290D
		internal bool b()
		{
			return this.h;
		}

		// Token: 0x060003B1 RID: 945 RVA: 0x00024715 File Offset: 0x00022915
		internal void a(bool A_1)
		{
			this.h = A_1;
		}

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x060003B2 RID: 946 RVA: 0x0002471E File Offset: 0x0002291E
		[Browsable(false)]
		public bool IsEditing
		{
			get
			{
				return this.Schedule != null && this.a.C() != null && this.Schedule.C().a == this;
			}
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x060003B3 RID: 947 RVA: 0x0002474B File Offset: 0x0002294B
		// (set) Token: 0x060003B4 RID: 948 RVA: 0x00024754 File Offset: 0x00022954
		public Reminder Reminder
		{
			get
			{
				return this.a;
			}
			set
			{
				if (value == null)
				{
					value = new Reminder(this);
				}
				if (this.a != value)
				{
					if (this.a == RecurrenceState.Occurrence)
					{
						this.e();
					}
					this.a = value;
					this.a.a = this;
					this.a(true, true);
				}
			}
		}

		// Token: 0x060003B5 RID: 949 RVA: 0x000247A0 File Offset: 0x000229A0
		internal bool c()
		{
			if (this.Reminder != null && this.Reminder.Enabled && this.Reminder.b())
			{
				return true;
			}
			if (this.RecurrenceState == RecurrenceState.Master)
			{
				if (this.Reminder != null && !this.Reminder.b())
				{
					return false;
				}
				if (this.RecurrencePattern != null && this.RecurrencePattern.Exceptions.Count > 0)
				{
					foreach (object obj in this.RecurrencePattern.Exceptions)
					{
						RecurrenceException ex = (RecurrenceException)obj;
						if (ex.Appointment.Reminder != null && ex.Appointment.Reminder.Enabled && ex.Appointment.Reminder.b())
						{
							return true;
						}
					}
					return false;
				}
			}
			return false;
		}

		// Token: 0x060003B6 RID: 950 RVA: 0x00024894 File Offset: 0x00022A94
		internal ScheduleAppointment b()
		{
			JNSAO jnsao = new JNSAO(this.RecurrencePattern);
			return jnsao.a();
		}

		// Token: 0x060003B7 RID: 951 RVA: 0x000248B3 File Offset: 0x00022AB3
		internal DateTime a()
		{
			if (this.Reminder != null)
			{
				return this.Reminder.GetReminderDateTime();
			}
			return DateTime.MaxValue;
		}

		// Token: 0x060003B8 RID: 952 RVA: 0x000248CE File Offset: 0x00022ACE
		internal Rectangle a()
		{
			return this.a;
		}

		// Token: 0x060003B9 RID: 953 RVA: 0x000248D6 File Offset: 0x00022AD6
		internal void a(Rectangle A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
			}
		}

		// Token: 0x060003BA RID: 954 RVA: 0x000248ED File Offset: 0x00022AED
		internal int a()
		{
			return this.a;
		}

		// Token: 0x060003BB RID: 955 RVA: 0x000248F5 File Offset: 0x00022AF5
		internal void a(int A_1)
		{
			this.a = A_1;
		}

		// Token: 0x060003BC RID: 956 RVA: 0x000248FE File Offset: 0x00022AFE
		internal int b()
		{
			return this.b;
		}

		// Token: 0x060003BD RID: 957 RVA: 0x00024906 File Offset: 0x00022B06
		internal void b(int A_1)
		{
			this.b = A_1;
		}

		// Token: 0x060003BE RID: 958 RVA: 0x0002490F File Offset: 0x00022B0F
		internal void c()
		{
			if (this.Schedule != null)
			{
				this.a.a(this.a, this, EditType.Change);
			}
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x060003BF RID: 959 RVA: 0x0002492C File Offset: 0x00022B2C
		// (set) Token: 0x060003C0 RID: 960 RVA: 0x00024934 File Offset: 0x00022B34
		public string Description
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					if (this.Schedule != null)
					{
						if (this.Schedule.b(AppointmentChange.Description))
						{
							AppointmentChangeCancelEventArgs appointmentChangeCancelEventArgs = new AppointmentChangeCancelEventArgs(this, AppointmentChange.Description, value);
							this.a.a(appointmentChangeCancelEventArgs);
							if (!appointmentChangeCancelEventArgs.Cancel)
							{
								value = (string)appointmentChangeCancelEventArgs.ProposedValue;
								this.a = value;
								if (this.Schedule.a(AppointmentChange.Description))
								{
									this.c();
								}
								else
								{
									this.d();
								}
								this.a.a(this, AppointmentChange.Description);
								return;
							}
						}
					}
					else
					{
						this.a = value;
					}
				}
			}
		}

		// Token: 0x060003C1 RID: 961 RVA: 0x000249C7 File Offset: 0x00022BC7
		private void d()
		{
			if (this.Schedule != null)
			{
				this.a.@as();
			}
		}

		// Token: 0x060003C2 RID: 962 RVA: 0x000249DC File Offset: 0x00022BDC
		private void b(bool A_1)
		{
			if (this.Schedule != null)
			{
				this.a.m();
				if (A_1)
				{
					this.Schedule.h(this);
				}
			}
		}

		// Token: 0x060003C3 RID: 963 RVA: 0x00024A00 File Offset: 0x00022C00
		internal void e()
		{
			if (this.Schedule != null)
			{
				this.a.a(this, true);
			}
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x060003C4 RID: 964 RVA: 0x00024A17 File Offset: 0x00022C17
		// (set) Token: 0x060003C5 RID: 965 RVA: 0x00024A20 File Offset: 0x00022C20
		public string Text
		{
			get
			{
				return this.b;
			}
			set
			{
				if (this.b != value)
				{
					if (this.Schedule != null)
					{
						if (this.Schedule.b(AppointmentChange.Text))
						{
							if (this.a == RecurrenceState.Occurrence)
							{
								string text = this.b;
								this.b = value;
								if (!this.e())
								{
									return;
								}
								if (this.Schedule == null)
								{
									return;
								}
								this.b = text;
							}
							AppointmentChangeCancelEventArgs appointmentChangeCancelEventArgs = new AppointmentChangeCancelEventArgs(this, AppointmentChange.Text, value);
							this.a.a(appointmentChangeCancelEventArgs);
							if (!appointmentChangeCancelEventArgs.Cancel)
							{
								value = (string)appointmentChangeCancelEventArgs.ProposedValue;
								this.b = value;
								if (this.Schedule.a(AppointmentChange.Text))
								{
									this.c();
								}
								else
								{
									this.d();
								}
								if (this.a == RecurrenceState.Master)
								{
									this.a.n = true;
								}
								this.a.a(this, AppointmentChange.Text);
								return;
							}
						}
					}
					else
					{
						this.b = value;
					}
				}
			}
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x060003C6 RID: 966 RVA: 0x00024B03 File Offset: 0x00022D03
		// (set) Token: 0x060003C7 RID: 967 RVA: 0x00024B0B File Offset: 0x00022D0B
		public Color BorderColor
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					if (this.a == RecurrenceState.Occurrence && !this.e())
					{
						return;
					}
					this.a = value;
					this.b(true);
				}
			}
		}

		// Token: 0x060003C8 RID: 968 RVA: 0x00024B3C File Offset: 0x00022D3C
		internal int c()
		{
			return this.Duration.Days * 24 + this.Duration.Hours;
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x060003C9 RID: 969 RVA: 0x00024B6C File Offset: 0x00022D6C
		// (set) Token: 0x060003CA RID: 970 RVA: 0x00024BD0 File Offset: 0x00022DD0
		public TimeSpan Duration
		{
			get
			{
				TimeSpan zero;
				try
				{
					if (this.c <= this.d)
					{
						zero = TimeSpan.Zero;
					}
					else
					{
						this.a = this.c.Subtract(this.d);
						zero = this.a;
					}
				}
				catch
				{
					zero = TimeSpan.Zero;
				}
				return zero;
			}
			set
			{
				if (this.a != value)
				{
					if (this.a == RecurrenceState.Occurrence && !this.e())
					{
						return;
					}
					this.a = value;
					this.EndTime = this.d.AddTicks(this.a.Ticks);
					this.b(false);
				}
			}
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x060003CB RID: 971 RVA: 0x00024C27 File Offset: 0x00022E27
		public int Index
		{
			get
			{
				return this.g;
			}
		}

		// Token: 0x060003CC RID: 972 RVA: 0x00024C30 File Offset: 0x00022E30
		public Rectangle GetBounds()
		{
			if (this.Schedule != null)
			{
				JNSAU jnsau = this.Schedule.a(this);
				if (jnsau != null)
				{
					return jnsau.a;
				}
			}
			return Rectangle.Empty;
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x060003CD RID: 973 RVA: 0x00024C61 File Offset: 0x00022E61
		// (set) Token: 0x060003CE RID: 974 RVA: 0x00024C69 File Offset: 0x00022E69
		public string Key
		{
			get
			{
				return this.c;
			}
			set
			{
				if (this.c != value)
				{
					if (this.a == RecurrenceState.Occurrence && !this.e())
					{
						return;
					}
					this.c = value;
					this.b(true);
				}
			}
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x060003CF RID: 975 RVA: 0x00024C9C File Offset: 0x00022E9C
		public object DataRow
		{
			get
			{
				if (this.Schedule != null && this.a != null)
				{
					return this.a;
				}
				if (this.a == RecurrenceState.Occurrence && this.MasterAppointment != null)
				{
					return this.MasterAppointment.DataRow;
				}
				if (this.f >= 0 && this.Schedule != null && this.Schedule.P() != null && this.f < this.Schedule.P().Count)
				{
					return this.Schedule.P().List[this.f];
				}
				return null;
			}
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x060003D0 RID: 976 RVA: 0x00024D30 File Offset: 0x00022F30
		// (set) Token: 0x060003D1 RID: 977 RVA: 0x00024D38 File Offset: 0x00022F38
		public string ImageKey1
		{
			get
			{
				return this.d;
			}
			set
			{
				if (value == null)
				{
					value = global::a.a("");
				}
				if (this.d != value)
				{
					if (this.a == RecurrenceState.Occurrence && !this.e())
					{
						return;
					}
					this.d = value;
					this.h = -1;
					this.b(true);
				}
			}
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x060003D2 RID: 978 RVA: 0x00024D89 File Offset: 0x00022F89
		// (set) Token: 0x060003D3 RID: 979 RVA: 0x00024D94 File Offset: 0x00022F94
		public string ImageKey2
		{
			get
			{
				return this.e;
			}
			set
			{
				if (value == null)
				{
					value = global::a.a("");
				}
				if (this.e != value)
				{
					if (this.a == RecurrenceState.Occurrence && !this.e())
					{
						return;
					}
					this.e = value;
					this.i = -1;
					this.b(true);
				}
			}
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x060003D4 RID: 980 RVA: 0x00024DE5 File Offset: 0x00022FE5
		// (set) Token: 0x060003D5 RID: 981 RVA: 0x00024DF0 File Offset: 0x00022FF0
		public string ImageKey3
		{
			get
			{
				return this.f;
			}
			set
			{
				if (value == null)
				{
					value = global::a.a("");
				}
				if (this.f != value)
				{
					if (this.a == RecurrenceState.Occurrence && !this.e())
					{
						return;
					}
					this.f = value;
					this.j = -1;
					this.b(true);
				}
			}
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x060003D6 RID: 982 RVA: 0x00024E41 File Offset: 0x00023041
		// (set) Token: 0x060003D7 RID: 983 RVA: 0x00024E4C File Offset: 0x0002304C
		public string ImageKey4
		{
			get
			{
				return this.g;
			}
			set
			{
				if (value == null)
				{
					value = global::a.a("");
				}
				if (this.g != value)
				{
					if (this.a == RecurrenceState.Occurrence && !this.e())
					{
						return;
					}
					this.g = value;
					this.k = -1;
					this.b(true);
				}
			}
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x060003D8 RID: 984 RVA: 0x00024E9D File Offset: 0x0002309D
		// (set) Token: 0x060003D9 RID: 985 RVA: 0x00024EA5 File Offset: 0x000230A5
		public int ImageIndex1
		{
			get
			{
				return this.h;
			}
			set
			{
				if (this.h != value)
				{
					if (this.a == RecurrenceState.Occurrence && !this.e())
					{
						return;
					}
					this.h = value;
					this.d = global::a.a("");
					this.b(true);
				}
			}
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x060003DA RID: 986 RVA: 0x00024EE0 File Offset: 0x000230E0
		// (set) Token: 0x060003DB RID: 987 RVA: 0x00024EE8 File Offset: 0x000230E8
		public int ImageIndex2
		{
			get
			{
				return this.i;
			}
			set
			{
				if (this.i != value)
				{
					if (this.a == RecurrenceState.Occurrence && !this.e())
					{
						return;
					}
					this.i = value;
					this.e = global::a.a("");
					this.b(true);
				}
			}
		}

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x060003DC RID: 988 RVA: 0x00024F23 File Offset: 0x00023123
		// (set) Token: 0x060003DD RID: 989 RVA: 0x00024F2C File Offset: 0x0002312C
		public bool Visible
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
					if (this.a == RecurrenceState.Occurrence)
					{
						return;
					}
					if (this.Schedule != null)
					{
						this.b(true);
						this.Schedule.au();
						this.Schedule.ad();
					}
				}
			}
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x060003DE RID: 990 RVA: 0x00024F78 File Offset: 0x00023178
		// (set) Token: 0x060003DF RID: 991 RVA: 0x00024F80 File Offset: 0x00023180
		[DefaultValue("")]
		public string Prefix
		{
			get
			{
				return this.h;
			}
			set
			{
				if (this.h != value)
				{
					if (this.a == RecurrenceState.Occurrence && !this.e())
					{
						return;
					}
					this.h = value;
					this.b(true);
				}
			}
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x060003E0 RID: 992 RVA: 0x00024FB0 File Offset: 0x000231B0
		// (set) Token: 0x060003E1 RID: 993 RVA: 0x00024FB8 File Offset: 0x000231B8
		public int ImageIndex3
		{
			get
			{
				return this.j;
			}
			set
			{
				if (this.j != value)
				{
					if (this.a == RecurrenceState.Occurrence && !this.e())
					{
						return;
					}
					this.j = value;
					this.f = global::a.a("");
					this.b(true);
				}
			}
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x060003E2 RID: 994 RVA: 0x00024FF3 File Offset: 0x000231F3
		// (set) Token: 0x060003E3 RID: 995 RVA: 0x00024FFB File Offset: 0x000231FB
		public int ImageIndex4
		{
			get
			{
				return this.k;
			}
			set
			{
				if (this.k != value)
				{
					if (this.a == RecurrenceState.Occurrence && !this.e())
					{
						return;
					}
					this.k = value;
					this.g = global::a.a("");
					this.b(true);
				}
			}
		}

		// Token: 0x060003E4 RID: 996 RVA: 0x00025036 File Offset: 0x00023236
		internal TimeSpan a(DateTime A_1)
		{
			if (this.d.Date < A_1 && this.c >= A_1)
			{
				return new TimeSpan(0, 0, 0);
			}
			return this.d.TimeOfDay;
		}

		// Token: 0x060003E5 RID: 997 RVA: 0x00025070 File Offset: 0x00023270
		internal TimeSpan b(DateTime A_1)
		{
			if (this.d.Date == A_1)
			{
				if (this.c.Date == A_1)
				{
					return this.Duration;
				}
				TimeSpan timeSpan = new TimeSpan(24, 0, 0);
				return timeSpan.Subtract(this.d.TimeOfDay);
			}
			else
			{
				if (this.c.Date == A_1)
				{
					return this.c.TimeOfDay;
				}
				return new TimeSpan(24, 0, 0);
			}
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x060003E6 RID: 998 RVA: 0x000250F0 File Offset: 0x000232F0
		// (set) Token: 0x060003E7 RID: 999 RVA: 0x00025130 File Offset: 0x00023330
		public bool AllDayEvent
		{
			get
			{
				return (!this.j || (!(this.d.TimeOfDay != TimeSpan.Zero) && !(this.c.TimeOfDay != TimeSpan.Zero))) && this.j;
			}
			set
			{
				if (this.AllDayEvent != value || value)
				{
					if (this.a == RecurrenceState.Occurrence && !this.e())
					{
						return;
					}
					this.j = value;
					if (this.j)
					{
						this.d = this.d.Date;
						if (this.EndTime.TimeOfDay != TimeSpan.Zero)
						{
							this.EndTime = this.c.Date.AddDays(1.0);
							return;
						}
						if (this.EndTime <= this.d)
						{
							this.EndTime = this.d.Date.AddDays(1.0);
							return;
						}
					}
					else
					{
						if (this.Schedule != null)
						{
							this.EndTime = this.d.AddMinutes((double)this.a.MinuteInterval);
							return;
						}
						this.EndTime = this.d.AddMinutes(30.0);
					}
				}
			}
		}

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x060003E8 RID: 1000 RVA: 0x00025234 File Offset: 0x00023434
		// (set) Token: 0x060003E9 RID: 1001 RVA: 0x0002523C File Offset: 0x0002343C
		[Browsable(false)]
		public object Tag
		{
			get
			{
				return this.b;
			}
			set
			{
				if (this.b != value)
				{
					if (this.a == RecurrenceState.Occurrence && !this.e())
					{
						return;
					}
					this.b = value;
				}
			}
		}

		// Token: 0x060003EA RID: 1002 RVA: 0x00025260 File Offset: 0x00023460
		internal void a(DateTime A_1, DateTime A_2, string A_3, object A_4, string A_5)
		{
			this.d = A_1;
			if (A_2 != DateTime.MinValue)
			{
				if (A_2 < A_1)
				{
					A_2 = A_1;
				}
				this.c = A_2;
			}
			this.b = A_3;
			this.d = A_4;
			this.a = A_5;
		}

		// Token: 0x060003EB RID: 1003 RVA: 0x000252A0 File Offset: 0x000234A0
		internal void a(DateTime A_1, DateTime A_2, object A_3)
		{
			this.a(A_1, A_2, A_3, true);
		}

		// Token: 0x060003EC RID: 1004 RVA: 0x000252AC File Offset: 0x000234AC
		internal void a(DateTime A_1, DateTime A_2, object A_3, bool A_4)
		{
			if (A_2 < A_1)
			{
				throw new InvalidOperationException();
			}
			if (this.d == A_1 && this.c == A_2 && this.d == A_3)
			{
				return;
			}
			if (this.a == RecurrenceState.Occurrence && !this.e())
			{
				return;
			}
			AppointmentChange appointmentChange = AppointmentChange.StartTimeEndTime;
			TimeSpan value = A_2.Subtract(A_1);
			AppointmentChangeCancelEventArgs appointmentChangeCancelEventArgs = new AppointmentChangeCancelEventArgs(this, appointmentChange, A_1);
			this.a(appointmentChangeCancelEventArgs);
			if (!appointmentChangeCancelEventArgs.Cancel)
			{
				if (A_4)
				{
					this.d = A_3;
				}
				A_1 = (DateTime)appointmentChangeCancelEventArgs.ProposedValue;
				A_2 = A_1.Add(value);
				if ((A_1.Date != this.d.Date || this.d.TimeOfDay == TimeSpan.Zero || A_2.Date != this.c.Date || this.c.TimeOfDay == TimeSpan.Zero) && this.Schedule != null)
				{
					this.Schedule.n = true;
				}
				this.d = A_1;
				this.c = A_2;
				if (this.Schedule != null)
				{
					if (this.Schedule.a(AppointmentChange.StartTime) || this.Schedule.a(AppointmentChange.EndTime) || this.Schedule.a(AppointmentChange.Owner))
					{
						this.c();
					}
					else
					{
						this.d();
					}
				}
				this.a(appointmentChange);
			}
		}

		// Token: 0x060003ED RID: 1005 RVA: 0x00025416 File Offset: 0x00023616
		public void Move(DateTime startTime, DateTime endTime)
		{
			this.a(startTime, endTime, this.d, false);
		}

		// Token: 0x060003EE RID: 1006 RVA: 0x00025428 File Offset: 0x00023628
		internal void a(DateTime A_1)
		{
			this.a = this.d;
			this.b = this.c;
			this.b = this.a;
			this.c = this.d;
			this.c = this.d.TimeOfDay.Subtract(A_1.TimeOfDay);
		}

		// Token: 0x060003EF RID: 1007 RVA: 0x00025488 File Offset: 0x00023688
		internal void c(bool A_1)
		{
			this.d = this.a;
			this.c = this.b;
			this.a = this.b;
			this.d = this.c;
			if (A_1 && this.a == RecurrenceState.Exception && this.k)
			{
				this.k = false;
				this.RecurrencePattern.Exceptions.b(this.a());
			}
		}

		// Token: 0x060003F0 RID: 1008 RVA: 0x000254F8 File Offset: 0x000236F8
		internal void a(DateTime A_1, TimeSpan A_2, bool A_3)
		{
			if (this.a == RecurrenceState.Occurrence && !this.e())
			{
				return;
			}
			if (A_3)
			{
				this.d = A_1.Add(this.c);
			}
			else
			{
				this.d = A_1;
			}
			this.a = A_2;
			this.c = this.d.Add(A_2);
		}

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x060003F1 RID: 1009 RVA: 0x0002554F File Offset: 0x0002374F
		// (set) Token: 0x060003F2 RID: 1010 RVA: 0x00025558 File Offset: 0x00023758
		public DateTime EndTime
		{
			get
			{
				return this.c;
			}
			set
			{
				if (this.c != value)
				{
					if (value < this.d)
					{
						throw new InvalidOperationException(global::a.a("ᒽᓑᓎᒉᓜᓝᓊᓛᓝᒉᓝᓒᓖᓎᒉᓖᓞᓜᓝᒉᓋᓎᒉᓋᓒᓐᓐᓎᓛᒉᓝᓑᓊᓗᒉᓝᓑᓎᒉᓎᓗᓍᒉᓝᓒᓖᓎ"));
					}
					if (this.Schedule != null && !this.Schedule.b(AppointmentChange.EndTime))
					{
						return;
					}
					if (this.a == RecurrenceState.Occurrence)
					{
						DateTime dateTime = this.c;
						this.c = value;
						if (!this.e())
						{
							return;
						}
						if (this.Schedule == null)
						{
							return;
						}
						this.c = dateTime;
					}
					AppointmentChangeCancelEventArgs appointmentChangeCancelEventArgs = new AppointmentChangeCancelEventArgs(this, AppointmentChange.EndTime, value);
					this.a(appointmentChangeCancelEventArgs);
					if (!appointmentChangeCancelEventArgs.Cancel)
					{
						value = (DateTime)appointmentChangeCancelEventArgs.ProposedValue;
						if (value < this.d)
						{
							throw new InvalidOperationException();
						}
						if ((value.Date != this.c.Date || this.c.Date.TimeOfDay == TimeSpan.Zero) && this.Schedule != null)
						{
							this.Schedule.n = true;
						}
						if (this.a == RecurrenceState.Master)
						{
							this.RecurrencePattern.Exceptions.Clear();
							if (this.Schedule != null)
							{
								this.Schedule.n = true;
							}
						}
						this.c = value;
						this.a = new TimeSpan(this.c.Ticks - this.d.Ticks);
						if (this.Schedule != null && this.Schedule.a(AppointmentChange.EndTime))
						{
							this.c();
						}
						else
						{
							this.d();
						}
						this.a(AppointmentChange.EndTime);
					}
				}
			}
		}

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x060003F3 RID: 1011 RVA: 0x000256EB File Offset: 0x000238EB
		// (set) Token: 0x060003F4 RID: 1012 RVA: 0x000256F4 File Offset: 0x000238F4
		public object Owner
		{
			get
			{
				return this.d;
			}
			set
			{
				if ((this.d != value && this.d == null) || (this.d != null && !this.d.Equals(value)))
				{
					if (this.Schedule != null && !this.Schedule.b(AppointmentChange.Owner))
					{
						return;
					}
					if (this.a == RecurrenceState.Occurrence)
					{
						object obj = this.d;
						this.d = value;
						if (!this.e())
						{
							return;
						}
						if (this.Schedule == null)
						{
							return;
						}
						this.d = obj;
					}
					AppointmentChangeCancelEventArgs appointmentChangeCancelEventArgs = new AppointmentChangeCancelEventArgs(this, AppointmentChange.Owner, value);
					this.a(appointmentChangeCancelEventArgs);
					if (!appointmentChangeCancelEventArgs.Cancel)
					{
						value = appointmentChangeCancelEventArgs.ProposedValue;
						this.d = value;
						if (this.Schedule != null)
						{
							this.a.n = true;
							if (this.Schedule.a(AppointmentChange.Owner))
							{
								this.c();
							}
							else
							{
								this.d();
							}
							this.a(AppointmentChange.Owner);
						}
					}
				}
			}
		}

		// Token: 0x060003F5 RID: 1013 RVA: 0x000257D5 File Offset: 0x000239D5
		internal void a(AppointmentChangeCancelEventArgs A_1)
		{
			if (this.Schedule != null)
			{
				this.a.a(A_1);
			}
		}

		// Token: 0x060003F6 RID: 1014 RVA: 0x000257EB File Offset: 0x000239EB
		internal void a(AppointmentChange A_1)
		{
			if (this.Schedule != null)
			{
				this.a.a(this, A_1);
			}
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x060003F7 RID: 1015 RVA: 0x00025802 File Offset: 0x00023A02
		// (set) Token: 0x060003F8 RID: 1016 RVA: 0x0002580C File Offset: 0x00023A0C
		public DateTime StartTime
		{
			get
			{
				return this.d;
			}
			set
			{
				if (this.d != value)
				{
					if (value > this.c)
					{
						throw new InvalidOperationException(global::a.a("ᒽᓑᓎᒉᓜᓝᓊᓛᓝᒉᓝᓒᓖᓎᒉᓖᓞᓜᓝᒉᓋᓎᒉᓋᓒᓐᓐᓎᓛᒉᓝᓑᓊᓗᒉᓝᓑᓎᒉᓎᓗᓍᒉᓝᓒᓖᓎ"));
					}
					if (this.Schedule != null && !this.Schedule.b(AppointmentChange.StartTime))
					{
						return;
					}
					if (this.a == RecurrenceState.Occurrence)
					{
						DateTime dateTime = this.d;
						if (!this.e())
						{
							return;
						}
						this.d = value;
						if (this.Schedule == null)
						{
							return;
						}
						this.d = dateTime;
					}
					AppointmentChangeCancelEventArgs appointmentChangeCancelEventArgs = new AppointmentChangeCancelEventArgs(this, AppointmentChange.StartTime, value);
					this.a(appointmentChangeCancelEventArgs);
					if (!appointmentChangeCancelEventArgs.Cancel)
					{
						value = (DateTime)appointmentChangeCancelEventArgs.ProposedValue;
						if (value > this.c)
						{
							throw new InvalidOperationException();
						}
						if (value.Date != this.d.Date && this.Schedule != null)
						{
							this.Schedule.n = true;
						}
						if (this.a == RecurrenceState.Master)
						{
							this.RecurrencePattern.Exceptions.Clear();
							if (this.Schedule != null)
							{
								this.Schedule.n = true;
							}
						}
						this.d = value;
						this.a = new TimeSpan(this.c.Ticks - this.d.Ticks);
						if (this.Schedule != null && this.Schedule.a(AppointmentChange.StartTime))
						{
							this.c();
						}
						else
						{
							this.d();
						}
						this.a(AppointmentChange.StartTime);
					}
				}
			}
		}

		// Token: 0x060003F9 RID: 1017 RVA: 0x00025980 File Offset: 0x00023B80
		public void SetValue(ScheduleField field, object value)
		{
			if (this.e != null)
			{
				((object[])this.e)[field.Index] = value;
				return;
			}
			if (this.Schedule != null)
			{
				if (this.a == RecurrenceState.Occurrence && !this.e())
				{
					return;
				}
				this.Schedule.a(this, field, value);
				this.Schedule.a(this.a, this, EditType.Change);
			}
		}

		// Token: 0x060003FA RID: 1018 RVA: 0x000259E4 File Offset: 0x00023BE4
		public void SetValue(int fieldIndex, object value)
		{
			if (this.e != null)
			{
				((object[])this.e)[fieldIndex] = value;
				return;
			}
			if (this.Schedule != null)
			{
				if (this.a == RecurrenceState.Occurrence && !this.e())
				{
					return;
				}
				this.Schedule.a(this, fieldIndex, value);
				this.Schedule.a(this.a, this, EditType.Change);
			}
		}

		// Token: 0x060003FB RID: 1019 RVA: 0x00025A44 File Offset: 0x00023C44
		public void SetValue(string fieldKey, object value)
		{
			if (this.e != null)
			{
				((object[])this.e)[this.Schedule.Fields[fieldKey].Index] = value;
				return;
			}
			if (this.Schedule == null)
			{
				throw new Exception(global::a.a("ᒽᓑᓎᒉᓊᓙᓙᓘᓒᓗᓝᓖᓎᓗᓝᒉᓖᓞᓜᓝᒉᓋᓎᒉᓊᓍᓍᓎᓍᒉᓝᓘᒉᓝᓑᓎᒉᒪᓙᓙᓘᓒᓗᓝᓖᓎᓗᓝᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒉᓘᓏᒉᓝᓑᓎᒉᒼᓌᓑᓎᓍᓞᓕᓎᒉᓋᓎᓏᓘᓛᓎᒉᓞᓜᓒᓗᓐᒉᒼᓎᓝᒿᓊᓕᓞᓎᒉᓖᓎᓝᓑᓘᓍ"));
			}
			if (this.a == RecurrenceState.Occurrence && !this.e())
			{
				return;
			}
			this.Schedule.a(this, fieldKey, value);
			this.Schedule.a(this.a, this, EditType.Change);
		}

		// Token: 0x060003FC RID: 1020 RVA: 0x00025AC8 File Offset: 0x00023CC8
		public object GetValue(ScheduleField field)
		{
			if (this.e != null)
			{
				return ((object[])this.e)[field.Index];
			}
			if (this.a == RecurrenceState.Occurrence && this.MasterAppointment != null)
			{
				return this.b.GetValue(field);
			}
			if (this.Schedule != null)
			{
				return this.Schedule.a(this, field);
			}
			return null;
		}

		// Token: 0x060003FD RID: 1021 RVA: 0x00025B28 File Offset: 0x00023D28
		public object GetValue(string fieldKey)
		{
			if (this.Schedule == null)
			{
				return null;
			}
			if (this.e != null)
			{
				return ((object[])this.e)[this.Schedule.Fields[fieldKey].Index];
			}
			if (this.a == RecurrenceState.Occurrence && this.MasterAppointment != null)
			{
				return this.b.GetValue(fieldKey);
			}
			return this.Schedule.a(this, fieldKey);
		}

		// Token: 0x060003FE RID: 1022 RVA: 0x00025B98 File Offset: 0x00023D98
		public object GetValue(int fieldIndex)
		{
			if (this.e != null)
			{
				return ((object[])this.e)[fieldIndex];
			}
			if (this.a == RecurrenceState.Occurrence && this.MasterAppointment != null)
			{
				return this.b.GetValue(fieldIndex);
			}
			if (this.Schedule != null)
			{
				return this.Schedule.a(this, fieldIndex);
			}
			return null;
		}

		// Token: 0x060003FF RID: 1023 RVA: 0x00025BF0 File Offset: 0x00023DF0
		internal void a(ScheduleFieldCollection A_1)
		{
			if (A_1 != null)
			{
				this.e = new object[A_1.Count];
			}
		}

		// Token: 0x06000400 RID: 1024 RVA: 0x00025C06 File Offset: 0x00023E06
		internal void f()
		{
			this.e = null;
		}

		// Token: 0x06000401 RID: 1025 RVA: 0x00025C0F File Offset: 0x00023E0F
		internal bool d()
		{
			return this.e != null;
		}

		// Token: 0x06000402 RID: 1026 RVA: 0x00025C20 File Offset: 0x00023E20
		internal bool e()
		{
			if (this.a == null)
			{
				RecurrenceException ex = new RecurrenceException(this, this.RecurrencePattern, this.StartTime.Date);
				ex.b = this.l;
				bool flag = false;
				if (this.Schedule != null)
				{
					this.a = ex;
					if (this.RecurrencePattern != null)
					{
						this.RecurrencePattern.Exceptions.a(this.a);
					}
					flag = this.Schedule.q(this);
				}
				if (flag)
				{
					this.a = RecurrenceState.Occurrence;
					this.RecurrencePattern.Exceptions.b(this.a);
					this.a = null;
					return false;
				}
				if (this.Schedule != null)
				{
					if (this.Schedule.c)
					{
						this.k = true;
					}
					this.Schedule.r(this);
				}
			}
			return true;
		}

		// Token: 0x06000403 RID: 1027 RVA: 0x00025CEF File Offset: 0x00023EEF
		internal RecurrenceException a()
		{
			return this.a;
		}

		// Token: 0x06000404 RID: 1028 RVA: 0x00025CF7 File Offset: 0x00023EF7
		internal void a(RecurrenceException A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06000405 RID: 1029 RVA: 0x00025D00 File Offset: 0x00023F00
		public void Delete()
		{
			if (this.a == RecurrenceState.Exception || this.RecurrenceState == RecurrenceState.Occurrence)
			{
				if (this.Schedule != null)
				{
					this.Schedule.o(this);
				}
				return;
			}
			if (this.a == RecurrenceState.Master && this.a != null)
			{
				this.RecurrencePattern.Exceptions.Clear();
				if (this.Schedule != null)
				{
					this.a.n = true;
				}
			}
			if (this.Schedule != null)
			{
				if (this.Schedule.Appointments.Contains(this))
				{
					this.Schedule.Appointments.Remove(this);
					return;
				}
				if (this.a != null && !this.a.a && this.Schedule.B(this))
				{
					this.a.Remove(this);
				}
			}
		}

		// Token: 0x0400014A RID: 330
		private bool a = true;

		// Token: 0x0400014B RID: 331
		internal bool b;

		// Token: 0x0400014C RID: 332
		internal bool c;

		// Token: 0x0400014D RID: 333
		internal ScheduleAppointment a;

		// Token: 0x0400014E RID: 334
		internal bool d;

		// Token: 0x0400014F RID: 335
		private ScheduleFormatStyle a;

		// Token: 0x04000150 RID: 336
		internal RecurrenceState a;

		// Token: 0x04000151 RID: 337
		internal bool e;

		// Token: 0x04000152 RID: 338
		private bool f;

		// Token: 0x04000153 RID: 339
		internal bool g = true;

		// Token: 0x04000154 RID: 340
		private ScheduleAppointment b;

		// Token: 0x04000155 RID: 341
		private RecurrencePattern a;

		// Token: 0x04000156 RID: 342
		internal Schedule a;

		// Token: 0x04000157 RID: 343
		private bool h;

		// Token: 0x04000158 RID: 344
		private Reminder a;

		// Token: 0x04000159 RID: 345
		private Rectangle a = Rectangle.Empty;

		// Token: 0x0400015A RID: 346
		internal int a;

		// Token: 0x0400015B RID: 347
		internal int b;

		// Token: 0x0400015C RID: 348
		internal int c;

		// Token: 0x0400015D RID: 349
		internal int d;

		// Token: 0x0400015E RID: 350
		internal int e;

		// Token: 0x0400015F RID: 351
		internal ScheduleAppointmentCollection a;

		// Token: 0x04000160 RID: 352
		internal string a = string.Empty;

		// Token: 0x04000161 RID: 353
		internal string b = string.Empty;

		// Token: 0x04000162 RID: 354
		private Color a = Color.Blue;

		// Token: 0x04000163 RID: 355
		internal TimeSpan a = TimeSpan.Zero;

		// Token: 0x04000164 RID: 356
		internal int f = -1;

		// Token: 0x04000165 RID: 357
		internal int g;

		// Token: 0x04000166 RID: 358
		private string c = global::a.a("");

		// Token: 0x04000167 RID: 359
		internal object a;

		// Token: 0x04000168 RID: 360
		private string d = global::a.a("");

		// Token: 0x04000169 RID: 361
		private string e = global::a.a("");

		// Token: 0x0400016A RID: 362
		private string f = global::a.a("");

		// Token: 0x0400016B RID: 363
		private string g = global::a.a("");

		// Token: 0x0400016C RID: 364
		private int h = -1;

		// Token: 0x0400016D RID: 365
		private int i = -1;

		// Token: 0x0400016E RID: 366
		private bool i = true;

		// Token: 0x0400016F RID: 367
		private string h = global::a.a("");

		// Token: 0x04000170 RID: 368
		private int j = -1;

		// Token: 0x04000171 RID: 369
		private int k = -1;

		// Token: 0x04000172 RID: 370
		private bool j;

		// Token: 0x04000173 RID: 371
		private object b;

		// Token: 0x04000174 RID: 372
		internal DateTime a;

		// Token: 0x04000175 RID: 373
		private DateTime b;

		// Token: 0x04000176 RID: 374
		internal TimeSpan b;

		// Token: 0x04000177 RID: 375
		internal object c;

		// Token: 0x04000178 RID: 376
		private TimeSpan c;

		// Token: 0x04000179 RID: 377
		internal bool k;

		// Token: 0x0400017A RID: 378
		internal DateTime c = DateTime.MinValue;

		// Token: 0x0400017B RID: 379
		internal object d;

		// Token: 0x0400017C RID: 380
		internal DateTime d = DateTime.MinValue;

		// Token: 0x0400017D RID: 381
		private object e;

		// Token: 0x0400017E RID: 382
		internal bool l;

		// Token: 0x0400017F RID: 383
		private RecurrenceException a;
	}
}
