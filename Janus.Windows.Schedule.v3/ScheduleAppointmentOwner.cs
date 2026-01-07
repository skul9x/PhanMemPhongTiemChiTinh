using System;
using System.ComponentModel;
using System.Drawing.Design;
using Janus.Windows.Common.Layouts;
using Janus.Windows.Schedule.Design;

namespace Janus.Windows.Schedule
{
	// Token: 0x02000022 RID: 34
	[TypeConverter(typeof(AppointmentOwnerConverter))]
	public class ScheduleAppointmentOwner : IJanusXmlLayoutsSupport, JNSL
	{
		// Token: 0x17000120 RID: 288
		// (get) Token: 0x06000660 RID: 1632 RVA: 0x000370A7 File Offset: 0x000352A7
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return this.c;
			}
		}

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x06000661 RID: 1633 RVA: 0x000370AF File Offset: 0x000352AF
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x06000662 RID: 1634 RVA: 0x000370B2 File Offset: 0x000352B2
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06000663 RID: 1635 RVA: 0x000370B8 File Offset: 0x000352B8
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			this.a = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), typeof(int), -1);
			this.b = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒲᓖᓊᓐᓎᒴᓎᓢ"), typeof(string), global::a.a(""));
			this.c = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒴᓎᓢ"), typeof(string), string.Empty);
			this.a = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒽᓎᓡᓝ"), typeof(string), string.Empty);
			this.a = (bool)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒿᓒᓜᓒᓋᓕᓎ"), typeof(bool), true);
			string text = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒿᓊᓕᓞᓎ"), typeof(string), null);
			if (text != null)
			{
				string text2 = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒿᓊᓕᓞᓎᒽᓢᓙᓎᒷᓊᓖᓎ"), typeof(string), null);
				try
				{
					if (text2 != null)
					{
						Type type = Type.GetType(text2);
						this.b = PropertyValue.ConvertValue(text, type);
					}
					else
					{
						this.b = text;
					}
					goto IL_151;
				}
				catch
				{
					this.b = text;
					goto IL_151;
				}
			}
			this.b = null;
			IL_151:
			string text3 = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒽᓊᓐ"), typeof(string), null);
			if (text3 != null)
			{
				string text4 = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒽᓊᓐᒽᓢᓙᓎᒷᓊᓖᓎ"), typeof(string), null);
				if (text4 != null)
				{
					try
					{
						Type type2 = Type.GetType(text4);
						this.a = PropertyValue.ConvertValue(text3, type2);
						goto IL_1CE;
					}
					catch
					{
						this.a = text3;
						goto IL_1CE;
					}
				}
				this.a = text3;
			}
			else
			{
				this.a = null;
			}
			IL_1CE:
			PropertyValue propertyValue = info[global::a.a("ᒭᓊᓢᒿᓒᓎᓠᒱᓘᓞᓛᒻᓊᓗᓐᓎᓜ")];
			this.a = new ScheduleHourRangeCollection(this);
			if (propertyValue != null)
			{
				propertyValue.DeserializeObject(this.a);
			}
			this.a = new WorkingHoursSchema(this, this.a);
			PropertyValue propertyValue2 = info[global::a.a("ᓀᓘᓛᓔᓒᓗᓐᒱᓘᓞᓛᒼᓌᓑᓎᓖᓊ")];
			if (propertyValue2 != null)
			{
				propertyValue2.DeserializeObject(this.a);
			}
		}

		// Token: 0x06000664 RID: 1636 RVA: 0x00037314 File Offset: 0x00035514
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			if (this.a != -1)
			{
				info.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), this.a);
			}
			if (this.b.Length > 0)
			{
				info.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒴᓎᓢ"), this.b);
			}
			if (this.c != string.Empty)
			{
				info.AddValue(global::a.a("ᒴᓎᓢ"), this.c);
			}
			if (this.a.Length > 0)
			{
				info.AddValue(global::a.a("ᒽᓎᓡᓝ"), this.a);
			}
			if (!this.a)
			{
				info.AddValue(global::a.a("ᒿᓒᓜᓒᓋᓕᓎ"), this.a);
			}
			if (this.b != null)
			{
				if (this.b.GetType() != typeof(string))
				{
					info.AddValue(global::a.a("ᒿᓊᓕᓞᓎᒽᓢᓙᓎᒷᓊᓖᓎ"), this.b.GetType().FullName);
				}
				info.AddValue(global::a.a("ᒿᓊᓕᓞᓎ"), this.b);
			}
			if (this.a != null)
			{
				if (this.a.GetType() != typeof(string))
				{
					info.AddValue(global::a.a("ᒽᓊᓐᒽᓢᓙᓎᒷᓊᓖᓎ"), this.a.GetType().FullName);
				}
				if (this.a.GetType().IsEnum)
				{
					int num = (int)this.a;
					info.AddValue(global::a.a("ᒽᓊᓐ"), this.a);
				}
				else
				{
					if (this.a.GetType() != typeof(string))
					{
						info.AddValue(global::a.a("ᒽᓊᓐᒽᓢᓙᓎᒷᓊᓖᓎ"), this.a.GetType().FullName);
					}
					info.AddValue(global::a.a("ᒽᓊᓐ"), this.a);
				}
			}
			if (this.a.a())
			{
				info.AddValue(global::a.a("ᓀᓘᓛᓔᓒᓗᓐᒱᓘᓞᓛᒼᓌᓑᓎᓖᓊ"), this.a);
			}
		}

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x06000665 RID: 1637 RVA: 0x00037515 File Offset: 0x00035715
		ScheduleDayOfWeek JNSL.FirstDayOfWeek
		{
			get
			{
				if (this.Schedule != null)
				{
					return this.Schedule.FirstDayOfWeek;
				}
				return ScheduleDayOfWeek.Sunday;
			}
		}

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x06000666 RID: 1638 RVA: 0x0003752C File Offset: 0x0003572C
		ScheduleDayOfWeek JNSL.WorkWeek
		{
			get
			{
				if (this.Schedule != null)
				{
					return this.Schedule.WorkWeek;
				}
				return ScheduleDayOfWeek.Monday | ScheduleDayOfWeek.Tuesday | ScheduleDayOfWeek.Wednesday | ScheduleDayOfWeek.Thursday | ScheduleDayOfWeek.Friday;
			}
		}

		// Token: 0x06000667 RID: 1639 RVA: 0x00037544 File Offset: 0x00035744
		void JNSL.InvalidateHour()
		{
			if (this.Schedule != null)
			{
				this.Schedule.z = true;
				this.Schedule.@as();
			}
		}

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x06000668 RID: 1640 RVA: 0x00037568 File Offset: 0x00035768
		DateTime JNSL.MinDate
		{
			get
			{
				if (this.Schedule != null)
				{
					return this.Schedule.MinDate;
				}
				return DateTime.MinValue.AddMonths(1);
			}
		}

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x06000669 RID: 1641 RVA: 0x00037597 File Offset: 0x00035797
		Schedule JNSL.Schedule
		{
			get
			{
				return this.Schedule;
			}
		}

		// Token: 0x0600066A RID: 1642 RVA: 0x000375A0 File Offset: 0x000357A0
		public ScheduleAppointmentOwner(object Value, string text)
		{
			this.b = Value;
			this.a = text;
			this.a = new ScheduleHourRangeCollection(this);
			this.a = new WorkingHoursSchema(this, this.a);
		}

		// Token: 0x0600066B RID: 1643 RVA: 0x00037624 File Offset: 0x00035824
		public ScheduleAppointmentOwner()
		{
			this.a = new ScheduleHourRangeCollection(this);
			this.a = new WorkingHoursSchema(this, this.a);
		}

		// Token: 0x0600066C RID: 1644 RVA: 0x0003769C File Offset: 0x0003589C
		public ScheduleAppointmentOwner(object Value, string text, int imageIndex)
		{
			this.b = Value;
			this.a = text;
			this.a = imageIndex;
			this.a = new ScheduleHourRangeCollection(this);
			this.a = new WorkingHoursSchema(this, this.a);
		}

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x0600066D RID: 1645 RVA: 0x00037727 File Offset: 0x00035927
		[Browsable(false)]
		public Schedule Schedule
		{
			get
			{
				if (this.a != null)
				{
					return this.a.Schedule;
				}
				return null;
			}
		}

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x0600066E RID: 1646 RVA: 0x0003773E File Offset: 0x0003593E
		// (set) Token: 0x0600066F RID: 1647 RVA: 0x00037746 File Offset: 0x00035946
		[Description("The text of the ScheduleAppointmentOwner.")]
		[DefaultValue("")]
		public string Text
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
					this.a();
				}
			}
		}

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x06000670 RID: 1648 RVA: 0x00037763 File Offset: 0x00035963
		// (set) Token: 0x06000671 RID: 1649 RVA: 0x0003776B File Offset: 0x0003596B
		[DefaultValue(null)]
		[Browsable(false)]
		public object Tag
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

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x06000672 RID: 1650 RVA: 0x0003777D File Offset: 0x0003597D
		// (set) Token: 0x06000673 RID: 1651 RVA: 0x00037785 File Offset: 0x00035985
		[Description("Represents the image list index of the image displayed on the ScheduleAppointmentOwner")]
		[Editor(typeof(ImageIndexEditor), typeof(UITypeEditor))]
		[DefaultValue(-1)]
		[TypeConverter(typeof(ImageIndexConverter))]
		public int ImageIndex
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
					this.b = global::a.a("");
					this.a();
				}
			}
		}

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x06000674 RID: 1652 RVA: 0x000377AD File Offset: 0x000359AD
		// (set) Token: 0x06000675 RID: 1653 RVA: 0x000377B5 File Offset: 0x000359B5
		[Editor(typeof(ImageKeyEditor), typeof(UITypeEditor))]
		[DefaultValue("")]
		[Description("The key accessor for the image in the ImageList displayed on the ScheduleAppointmentOwner")]
		[TypeConverter(typeof(ImageKeyConverter))]
		public string ImageKey
		{
			get
			{
				return this.b;
			}
			set
			{
				if (value == null)
				{
					value = global::a.a("");
				}
				if (this.b != value)
				{
					this.b = value;
					this.a = -1;
					this.a();
				}
			}
		}

		// Token: 0x06000676 RID: 1654 RVA: 0x000377E8 File Offset: 0x000359E8
		private void a()
		{
			if (this.a != null)
			{
				this.a.a.h(false);
			}
		}

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x06000677 RID: 1655 RVA: 0x00037803 File Offset: 0x00035A03
		[Browsable(false)]
		public int Index
		{
			get
			{
				return this.b;
			}
		}

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x06000678 RID: 1656 RVA: 0x0003780B File Offset: 0x00035A0B
		// (set) Token: 0x06000679 RID: 1657 RVA: 0x00037813 File Offset: 0x00035A13
		[Description("Represents the key used to identify an object in a colletion.")]
		[DefaultValue("")]
		public string Key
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

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x0600067A RID: 1658 RVA: 0x0003781C File Offset: 0x00035A1C
		// (set) Token: 0x0600067B RID: 1659 RVA: 0x00037824 File Offset: 0x00035A24
		[Description("Indicates whether the ScheduleAppointmentOwner is visible or hidden.")]
		[DefaultValue(true)]
		public bool Visible
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					if (this.a != null && this.a.a.CurrentOwner != null && this.a.a.CurrentOwner.Equals(this) && !value && !this.Schedule.aq())
					{
						throw new InvalidOperationException(global::a.a("ᓂᓘᓞᒉᓌᓊᓗᒉᓗᓘᓝᒉᓑᓒᓍᓎᒉᓝᓑᓎᒉᓌᓞᓛᓛᓎᓗᓝᒉᓘᓠᓗᓎᓛ"));
					}
					this.a = value;
					if (this.a != null)
					{
						this.a.a.h(true);
					}
				}
			}
		}

		// Token: 0x0600067C RID: 1660 RVA: 0x000378AC File Offset: 0x00035AAC
		internal bool a(object A_1)
		{
			return this.b == A_1 || (this.b != null && this.b.Equals(A_1));
		}

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x0600067D RID: 1661 RVA: 0x000378D2 File Offset: 0x00035AD2
		[Obsolete("This property is obsolete. Use WorkingHourSchema.WorkingHoursRange property instead.")]
		[Browsable(false)]
		[Description("Represents the collection of ScheduleHourRange object used to format the rows in the Schedule control.")]
		public ScheduleHourRangeCollection DayViewHourRanges
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x0600067E RID: 1662 RVA: 0x000378DA File Offset: 0x00035ADA
		[Browsable(false)]
		public WorkingHoursSchema WorkingHourSchema
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x0600067F RID: 1663 RVA: 0x000378E2 File Offset: 0x00035AE2
		// (set) Token: 0x06000680 RID: 1664 RVA: 0x000378EA File Offset: 0x00035AEA
		[DefaultValue(null)]
		[Description("Represents the object value to compare with the appointments.")]
		[TypeConverter(typeof(StringConverter))]
		public object Value
		{
			get
			{
				return this.b;
			}
			set
			{
				if (this.b != value)
				{
					if (this.a != null)
					{
						this.a.a(value);
					}
					this.b = value;
					if (this.a != null)
					{
						this.a.a.h(false);
					}
				}
			}
		}

		// Token: 0x040002B1 RID: 689
		internal ScheduleAppointmentOwnerCollection a;

		// Token: 0x040002B2 RID: 690
		private string a = global::a.a("");

		// Token: 0x040002B3 RID: 691
		private object a;

		// Token: 0x040002B4 RID: 692
		private int a = -1;

		// Token: 0x040002B5 RID: 693
		private string b = global::a.a("");

		// Token: 0x040002B6 RID: 694
		internal int b = -1;

		// Token: 0x040002B7 RID: 695
		private string c = global::a.a("");

		// Token: 0x040002B8 RID: 696
		private bool a = true;

		// Token: 0x040002B9 RID: 697
		private ScheduleHourRangeCollection a;

		// Token: 0x040002BA RID: 698
		private WorkingHoursSchema a;

		// Token: 0x040002BB RID: 699
		private object b;
	}
}
