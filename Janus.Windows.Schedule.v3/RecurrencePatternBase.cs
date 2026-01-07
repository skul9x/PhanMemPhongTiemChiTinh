using System;
using System.ComponentModel;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.Schedule
{
	// Token: 0x02000039 RID: 57
	public class RecurrencePatternBase : IJanusXmlLayoutsSupport
	{
		// Token: 0x17000196 RID: 406
		// (get) Token: 0x06000858 RID: 2136 RVA: 0x00044BFC File Offset: 0x00042DFC
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x06000859 RID: 2137 RVA: 0x00044BFF File Offset: 0x00042DFF
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000198 RID: 408
		// (get) Token: 0x0600085A RID: 2138 RVA: 0x00044C02 File Offset: 0x00042E02
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x0600085B RID: 2139 RVA: 0x00044C05 File Offset: 0x00042E05
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			this.a(info);
		}

		// Token: 0x0600085C RID: 2140 RVA: 0x00044C0E File Offset: 0x00042E0E
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			this.a(info);
		}

		// Token: 0x0600085D RID: 2141 RVA: 0x00044C18 File Offset: 0x00042E18
		internal void a(JanusLayoutWriter A_1)
		{
			if (this.a != DailyRecurrenceMode.UseInterval)
			{
				A_1.AddValue(global::a.a("ᒭᓊᓒᓕᓢᒻᓎᓌᓞᓛᓛᓎᓗᓌᓎᒶᓘᓍᓎ"), this.a);
			}
			if (this.a != 1)
			{
				A_1.AddValue(global::a.a("ᒭᓊᓢᒸᓏᒶᓘᓗᓝᓑ"), this.a);
			}
			if (this.a != ScheduleDayOfWeek.Monday)
			{
				A_1.AddValue(global::a.a("ᒭᓊᓢᒸᓏᓀᓎᓎᓔ"), this.a);
			}
			if (this.a != TimeSpan.Zero)
			{
				A_1.AddValue(global::a.a("ᒭᓞᓛᓊᓝᓒᓘᓗ"), this.a);
			}
			if (this.c != TimeSpan.Zero)
			{
				A_1.AddValue(global::a.a("ᒮᓗᓍᒽᓒᓖᓎ"), this.c);
			}
			if (this.d != 1)
			{
				A_1.AddValue(global::a.a("ᒲᓗᓝᓎᓛᓟᓊᓕ"), this.d);
			}
			if (this.b != 1)
			{
				A_1.AddValue(global::a.a("ᒶᓘᓗᓝᓑᒸᓏᓂᓎᓊᓛ"), this.b);
			}
			if (this.a != OccurrenceInMonth.First)
			{
				A_1.AddValue(global::a.a("ᒸᓌᓌᓞᓛᓛᓎᓗᓌᓎᒲᓗᒶᓘᓗᓝᓑ"), this.a);
			}
			if (this.c != 10)
			{
				A_1.AddValue(global::a.a("ᒸᓌᓌᓞᓛᓛᓎᓗᓌᓎᓜ"), this.c);
			}
			if (this.b != DateTime.MaxValue)
			{
				A_1.AddValue(global::a.a("ᒹᓊᓝᓝᓎᓛᓗᒮᓗᓍᒭᓊᓝᓎ"), this.b);
			}
			if (this.a != DateTime.MinValue)
			{
				A_1.AddValue(global::a.a("ᒹᓊᓝᓝᓎᓛᓗᒼᓝᓊᓛᓝᒭᓊᓝᓎ"), this.a);
			}
			if (this.a != RecurrenceEndMode.Occurrences)
			{
				A_1.AddValue(global::a.a("ᒻᓎᓌᓞᓛᓛᓎᓗᓌᓎᒮᓗᓍᒶᓘᓍᓎ"), this.a);
			}
			if (this.a != RecurrenceType.Daily)
			{
				A_1.AddValue(global::a.a("ᒻᓎᓌᓞᓛᓛᓎᓗᓌᓎᒽᓢᓙᓎ"), this.a);
			}
			if (this.b != TimeSpan.Zero)
			{
				A_1.AddValue(global::a.a("ᒼᓝᓊᓛᓝᒽᓒᓖᓎ"), this.b);
			}
		}

		// Token: 0x0600085E RID: 2142 RVA: 0x00044E4C File Offset: 0x0004304C
		internal void a(JanusLayoutReader A_1)
		{
			this.a = (DailyRecurrenceMode)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒭᓊᓒᓕᓢᒻᓎᓌᓞᓛᓛᓎᓗᓌᓎᒶᓘᓍᓎ"), typeof(DailyRecurrenceMode), DailyRecurrenceMode.UseInterval);
			this.a = (int)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒭᓊᓢᒸᓏᒶᓘᓗᓝᓑ"), typeof(int), 1);
			this.a = (ScheduleDayOfWeek)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒭᓊᓢᒸᓏᓀᓎᓎᓔ"), typeof(ScheduleDayOfWeek), ScheduleDayOfWeek.Monday);
			this.a = (TimeSpan)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒭᓞᓛᓊᓝᓒᓘᓗ"), typeof(TimeSpan), TimeSpan.Zero);
			this.a = (RecurrenceEndMode)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒻᓎᓌᓞᓛᓛᓎᓗᓌᓎᒮᓗᓍᒶᓘᓍᓎ"), typeof(RecurrenceEndMode), RecurrenceEndMode.Occurrences);
			this.c = (TimeSpan)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒮᓗᓍᒽᓒᓖᓎ"), typeof(TimeSpan), TimeSpan.Zero);
			this.d = (int)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒲᓗᓝᓎᓛᓟᓊᓕ"), typeof(int), 1);
			this.b = (int)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒶᓘᓗᓝᓑᒸᓏᓂᓎᓊᓛ"), typeof(int), 1);
			this.a = (OccurrenceInMonth)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒸᓌᓌᓞᓛᓛᓎᓗᓌᓎᒲᓗᒶᓘᓗᓝᓑ"), typeof(OccurrenceInMonth), OccurrenceInMonth.First);
			this.c = (int)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒸᓌᓌᓞᓛᓛᓎᓗᓌᓎᓜ"), typeof(int), 10);
			this.b = (DateTime)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒹᓊᓝᓝᓎᓛᓗᒮᓗᓍᒭᓊᓝᓎ"), typeof(DateTime), DateTime.MaxValue);
			this.a = (DateTime)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒹᓊᓝᓝᓎᓛᓗᒼᓝᓊᓛᓝᒭᓊᓝᓎ"), typeof(DateTime), DateTime.MinValue);
			this.a = (RecurrenceType)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒻᓎᓌᓞᓛᓛᓎᓗᓌᓎᒽᓢᓙᓎ"), typeof(RecurrenceType), RecurrenceType.Daily);
			this.b = (TimeSpan)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒼᓝᓊᓛᓝᒽᓒᓖᓎ"), typeof(TimeSpan), TimeSpan.Zero);
		}

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x0600085F RID: 2143 RVA: 0x000450C8 File Offset: 0x000432C8
		// (set) Token: 0x06000860 RID: 2144 RVA: 0x000450D0 File Offset: 0x000432D0
		public RecurrenceType RecurrenceType
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(RecurrenceType), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.a != value)
				{
					this.a = value;
					this.InvalidateOwner();
				}
			}
		}

		// Token: 0x1700019A RID: 410
		// (get) Token: 0x06000861 RID: 2145 RVA: 0x00045105 File Offset: 0x00043305
		// (set) Token: 0x06000862 RID: 2146 RVA: 0x0004510D File Offset: 0x0004330D
		public OccurrenceInMonth OccurrenceInMonth
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					if (!Enum.IsDefined(typeof(OccurrenceInMonth), value))
					{
						throw new InvalidEnumArgumentException();
					}
					this.a = value;
					this.InvalidateOwner();
				}
			}
		}

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x06000863 RID: 2147 RVA: 0x00045142 File Offset: 0x00043342
		// (set) Token: 0x06000864 RID: 2148 RVA: 0x0004514A File Offset: 0x0004334A
		public ScheduleDayOfWeek DayOfWeek
		{
			get
			{
				return this.a;
			}
			set
			{
				if (value <= (ScheduleDayOfWeek)0)
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.a != value)
				{
					this.a = value;
					this.InvalidateOwner();
				}
			}
		}

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x06000865 RID: 2149 RVA: 0x0004516C File Offset: 0x0004336C
		// (set) Token: 0x06000866 RID: 2150 RVA: 0x00045174 File Offset: 0x00043374
		public DailyRecurrenceMode DailyRecurrenceMode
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
					if (this.RecurrenceType == RecurrenceType.Daily)
					{
						this.InvalidateOwner();
					}
				}
			}
		}

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x06000867 RID: 2151 RVA: 0x00045195 File Offset: 0x00043395
		// (set) Token: 0x06000868 RID: 2152 RVA: 0x0004519D File Offset: 0x0004339D
		public int DayOfMonth
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					if (value < 1 || value > 31)
					{
						throw new InvalidOperationException(global::a.a("ᒽᓑᓎᒉᓟᓊᓕᓞᓎᒉᓖᓞᓜᓝᒉᓋᓎᒉᓋᓎᓝᓠᓎᓎᓗᒉᒚᒉᓊᓗᓍᒉᒜᒚ"));
					}
					this.a = value;
					this.InvalidateOwner();
				}
			}
		}

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x06000869 RID: 2153 RVA: 0x000451D0 File Offset: 0x000433D0
		// (set) Token: 0x0600086A RID: 2154 RVA: 0x0004520A File Offset: 0x0004340A
		public TimeSpan Duration
		{
			get
			{
				if (this.a == TimeSpan.Zero)
				{
					return this.EndTime.Subtract(this.StartTime);
				}
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
					this.c = this.b.Add(this.a);
					this.InvalidateOwner();
				}
			}
		}

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x0600086B RID: 2155 RVA: 0x0004523E File Offset: 0x0004343E
		// (set) Token: 0x0600086C RID: 2156 RVA: 0x00045248 File Offset: 0x00043448
		public TimeSpan StartTime
		{
			get
			{
				return this.b;
			}
			set
			{
				if (this.b != value)
				{
					if (!this.a && this.c < value)
					{
						throw new ArgumentException(global::a.a("ᒽᓑᓎᒉᒮᓗᓍᒽᓒᓖᓎᒉᓖᓞᓜᓝᒉᓋᓎᒉᓋᓒᓐᓐᓎᓛᒉᓝᓑᓊᓝᒉᓝᓑᓎᒉᒼᓝᓊᓛᓝᒽᓒᓖᓎ"));
					}
					this.b = value;
					if (this.c > this.b)
					{
						this.a = this.c.Subtract(this.b);
					}
					this.InvalidateOwner();
				}
			}
		}

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x0600086D RID: 2157 RVA: 0x000452C0 File Offset: 0x000434C0
		// (set) Token: 0x0600086E RID: 2158 RVA: 0x000452C8 File Offset: 0x000434C8
		public TimeSpan EndTime
		{
			get
			{
				return this.c;
			}
			set
			{
				if (this.c != value)
				{
					if (!this.a && value < this.b)
					{
						throw new ArgumentException(global::a.a("ᒽᓑᓎᒉᒮᓗᓍᒽᓒᓖᓎᒉᓖᓞᓜᓝᒉᓋᓎᒉᓋᓒᓐᓐᓎᓛᒉᓝᓑᓊᓝᒉᓝᓑᓎᒉᒼᓝᓊᓛᓝᒽᓒᓖᓎ"));
					}
					this.c = value;
					if (this.c > this.b)
					{
						this.a = this.c.Subtract(this.b);
					}
					this.InvalidateOwner();
				}
			}
		}

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x0600086F RID: 2159 RVA: 0x00045340 File Offset: 0x00043540
		// (set) Token: 0x06000870 RID: 2160 RVA: 0x00045348 File Offset: 0x00043548
		public int MonthOfYear
		{
			get
			{
				return this.b;
			}
			set
			{
				if (this.b != value)
				{
					if (value <= 0 || value > 12)
					{
						throw new InvalidOperationException(global::a.a("ᒽᓑᓎᒉᓟᓊᓕᓞᓎᒉᓖᓞᓜᓝᒉᓋᓎᒉᓋᓎᓝᓠᓎᓎᓗᒉᒚᒉᓊᓗᓍᒉᒚᒛ"));
					}
					this.b = value;
					this.InvalidateOwner();
				}
			}
		}

		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x06000871 RID: 2161 RVA: 0x00045379 File Offset: 0x00043579
		// (set) Token: 0x06000872 RID: 2162 RVA: 0x00045381 File Offset: 0x00043581
		public int Occurrences
		{
			get
			{
				return this.c;
			}
			set
			{
				if (this.c != value)
				{
					if (value <= 0)
					{
						throw new InvalidOperationException();
					}
					this.c = value;
					this.InvalidateOwner();
				}
			}
		}

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x06000873 RID: 2163 RVA: 0x000453A3 File Offset: 0x000435A3
		// (set) Token: 0x06000874 RID: 2164 RVA: 0x000453AB File Offset: 0x000435AB
		public int Interval
		{
			get
			{
				return this.d;
			}
			set
			{
				if (this.d != value)
				{
					if (value <= 0)
					{
						throw new ArgumentException(global::a.a("ᒲᓗᓝᓎᓛᓟᓊᓕᒉᓖᓞᓜᓝᒉᓋᓎᒉᓋᓒᓐᓐᓎᓛᒉᓘᓛᒉᓎᓚᓞᓊᓕᒉᓝᓘᒉᓘᓗᓎ"));
					}
					this.d = value;
					this.InvalidateOwner();
				}
			}
		}

		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x06000875 RID: 2165 RVA: 0x000453D7 File Offset: 0x000435D7
		// (set) Token: 0x06000876 RID: 2166 RVA: 0x000453DF File Offset: 0x000435DF
		public RecurrenceEndMode RecurrenceEndMode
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
					this.InvalidateOwner();
				}
			}
		}

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x06000877 RID: 2167 RVA: 0x000453F7 File Offset: 0x000435F7
		// (set) Token: 0x06000878 RID: 2168 RVA: 0x00045400 File Offset: 0x00043600
		public DateTime PatternStartDate
		{
			get
			{
				return this.a;
			}
			set
			{
				value = value.Date;
				if (this.a != value)
				{
					if (this.b < value)
					{
						throw new ArgumentException(global::a.a("ᒽᓑᓎᒉᒹᓊᓝᓝᓎᓛᓗᒮᓗᓍᒭᓊᓝᓎᒉᓖᓞᓜᓝᒉᓋᓎᒉᓋᓒᓐᓐᓎᓛᒉᓝᓑᓊᓝᒉᓝᓑᓎᒉᒹᓊᓝᓝᓎᓛᓗᒼᓝᓊᓛᓝᒭᓊᓝᓎ"));
					}
					this.a = value;
					this.InvalidateOwner();
				}
			}
		}

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x06000879 RID: 2169 RVA: 0x0004544F File Offset: 0x0004364F
		// (set) Token: 0x0600087A RID: 2170 RVA: 0x00045458 File Offset: 0x00043658
		public DateTime PatternEndDate
		{
			get
			{
				return this.b;
			}
			set
			{
				value = value.Date;
				if (this.b != value)
				{
					if (value < this.a)
					{
						throw new ArgumentException(global::a.a("ᒽᓑᓎᒉᒹᓊᓝᓝᓎᓛᓗᒮᓗᓍᒭᓊᓝᓎᒉᓖᓞᓜᓝᒉᓋᓎᒉᓋᓒᓐᓐᓎᓛᒉᓝᓑᓊᓝᒉᓝᓑᓎᒉᒹᓊᓝᓝᓎᓛᓗᒼᓝᓊᓛᓝᒭᓊᓝᓎ"));
					}
					this.b = value;
					this.InvalidateOwner();
				}
			}
		}

		// Token: 0x0600087B RID: 2171 RVA: 0x000454A7 File Offset: 0x000436A7
		public void BeginEdit()
		{
			this.a = true;
		}

		// Token: 0x0600087C RID: 2172 RVA: 0x000454B0 File Offset: 0x000436B0
		public void EndEdit()
		{
			this.a = false;
			if (this.c < this.b)
			{
				this.c = this.b.Add(this.a);
			}
			this.a = this.c.Subtract(this.b);
			this.InvalidateOwner();
		}

		// Token: 0x0600087D RID: 2173 RVA: 0x0004550B File Offset: 0x0004370B
		public void SetDefaultValuesForDate(DateTime date)
		{
			this.a = date.Day;
			this.a = JNSW.a(date.DayOfWeek);
			this.b = date.Month;
			this.a = JNSW.a(date, this.a);
		}

		// Token: 0x0600087E RID: 2174 RVA: 0x0004554B File Offset: 0x0004374B
		internal virtual void InvalidateOwner()
		{
		}

		// Token: 0x0400039A RID: 922
		internal bool a;

		// Token: 0x0400039B RID: 923
		private RecurrenceType a = RecurrenceType.Daily;

		// Token: 0x0400039C RID: 924
		private OccurrenceInMonth a = OccurrenceInMonth.First;

		// Token: 0x0400039D RID: 925
		private ScheduleDayOfWeek a;

		// Token: 0x0400039E RID: 926
		private DailyRecurrenceMode a;

		// Token: 0x0400039F RID: 927
		private int a = 1;

		// Token: 0x040003A0 RID: 928
		private TimeSpan a = TimeSpan.Zero;

		// Token: 0x040003A1 RID: 929
		private TimeSpan b = TimeSpan.Zero;

		// Token: 0x040003A2 RID: 930
		private TimeSpan c = TimeSpan.Zero;

		// Token: 0x040003A3 RID: 931
		private int b = 1;

		// Token: 0x040003A4 RID: 932
		private int c = 10;

		// Token: 0x040003A5 RID: 933
		private int d = 1;

		// Token: 0x040003A6 RID: 934
		private RecurrenceEndMode a = RecurrenceEndMode.Occurrences;

		// Token: 0x040003A7 RID: 935
		private DateTime a = DateTime.MinValue;

		// Token: 0x040003A8 RID: 936
		private DateTime b = DateTime.MaxValue;
	}
}
