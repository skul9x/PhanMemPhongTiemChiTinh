using System;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.Schedule
{
	// Token: 0x02000099 RID: 153
	public class RecurrenceException : IJanusXmlLayoutsSupport
	{
		// Token: 0x17000273 RID: 627
		// (get) Token: 0x06000D73 RID: 3443 RVA: 0x00065E38 File Offset: 0x00064038
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000274 RID: 628
		// (get) Token: 0x06000D74 RID: 3444 RVA: 0x00065E3B File Offset: 0x0006403B
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000275 RID: 629
		// (get) Token: 0x06000D75 RID: 3445 RVA: 0x00065E3E File Offset: 0x0006403E
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06000D76 RID: 3446 RVA: 0x00065E44 File Offset: 0x00064044
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			this.a = (Guid)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒻᓎᓌᓞᓛᓛᓎᓗᓌᓎᒹᓊᓝᓝᓎᓛᓗᒲᒭ"), typeof(Guid), Guid.Empty);
			this.b = (bool)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒭᓎᓕᓎᓝᓎᓍ"), typeof(bool), false);
			this.a = (DateTime)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒸᓛᓒᓐᓒᓗᓊᓕᒭᓊᓝᓎ"), typeof(DateTime), DateTime.MinValue);
			if (this.a)
			{
				PropertyValue propertyValue = info[global::a.a("ᒪᓙᓙᓘᓒᓗᓝᓖᓎᓗᓝ")];
				if (propertyValue != null)
				{
					if (this.a == null)
					{
						this.a = new ScheduleAppointment();
						propertyValue.DeserializeObject(this.a);
						this.a.a(this);
						this.a.a = RecurrenceState.Exception;
						return;
					}
					propertyValue.DeserializeObject(this.a);
				}
			}
		}

		// Token: 0x06000D77 RID: 3447 RVA: 0x00065F3C File Offset: 0x0006413C
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			if (this.b)
			{
				info.AddValue(global::a.a("ᒭᓎᓕᓎᓝᓎᓍ"), this.b);
			}
			if (this.a != DateTime.MinValue)
			{
				info.AddValue(global::a.a("ᒸᓛᓒᓐᓒᓗᓊᓕᒭᓊᓝᓎ"), this.a);
			}
			if (!this.a().Equals(Guid.Empty))
			{
				info.AddValue(global::a.a("ᒻᓎᓌᓞᓛᓛᓎᓗᓌᓎᒹᓊᓝᓝᓎᓛᓗᒲᒭ"), this.a());
			}
			if (this.a != null)
			{
				info.AddValue(global::a.a("ᒪᓙᓙᓘᓒᓗᓝᓖᓎᓗᓝ"), this.a);
			}
		}

		// Token: 0x06000D78 RID: 3448 RVA: 0x00065FE7 File Offset: 0x000641E7
		internal RecurrenceException()
		{
		}

		// Token: 0x06000D79 RID: 3449 RVA: 0x0006600C File Offset: 0x0006420C
		internal RecurrenceException(ScheduleAppointment appointment, RecurrencePattern pattern, DateTime originalDate)
		{
			this.a = originalDate;
			this.a = pattern;
			this.a = appointment;
		}

		// Token: 0x06000D7A RID: 3450 RVA: 0x00066046 File Offset: 0x00064246
		internal Guid a()
		{
			if (this.RecurrencePattern != null)
			{
				return this.RecurrencePattern.a();
			}
			return this.a;
		}

		// Token: 0x06000D7B RID: 3451 RVA: 0x00066062 File Offset: 0x00064262
		internal void a(Guid A_1)
		{
			this.a = A_1;
		}

		// Token: 0x17000276 RID: 630
		// (get) Token: 0x06000D7C RID: 3452 RVA: 0x0006606B File Offset: 0x0006426B
		public RecurrencePattern RecurrencePattern
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000277 RID: 631
		// (get) Token: 0x06000D7D RID: 3453 RVA: 0x00066073 File Offset: 0x00064273
		// (set) Token: 0x06000D7E RID: 3454 RVA: 0x0006607B File Offset: 0x0006427B
		public ScheduleAppointment Appointment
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

		// Token: 0x17000278 RID: 632
		// (get) Token: 0x06000D7F RID: 3455 RVA: 0x00066084 File Offset: 0x00064284
		public DateTime OriginalDate
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000279 RID: 633
		// (get) Token: 0x06000D80 RID: 3456 RVA: 0x0006608C File Offset: 0x0006428C
		// (set) Token: 0x06000D81 RID: 3457 RVA: 0x00066094 File Offset: 0x00064294
		public bool Deleted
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
						this.a.e();
					}
				}
			}
		}

		// Token: 0x06000D82 RID: 3458 RVA: 0x000660BC File Offset: 0x000642BC
		internal string a()
		{
			PropertyValue root = new PropertyValue(global::a.a("ᒻᓎᓌᓞᓛᓛᓎᓗᓌᓎᒮᓡᓌᓎᓙᓝᓒᓘᓗ"), this);
			JanusLayoutWriter janusLayoutWriter = new JanusLayoutWriter(root, true);
			return janusLayoutWriter.ToString();
		}

		// Token: 0x0400065F RID: 1631
		internal bool a = true;

		// Token: 0x04000660 RID: 1632
		private Guid a = Guid.Empty;

		// Token: 0x04000661 RID: 1633
		internal RecurrencePattern a;

		// Token: 0x04000662 RID: 1634
		private ScheduleAppointment a;

		// Token: 0x04000663 RID: 1635
		private DateTime a = DateTime.MinValue;

		// Token: 0x04000664 RID: 1636
		internal bool b;
	}
}
