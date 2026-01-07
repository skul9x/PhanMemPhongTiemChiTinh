using System;
using System.ComponentModel;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.TimeLine
{
	// Token: 0x02000080 RID: 128
	public class RecurrencePatternBase : IJanusXmlLayoutsSupport
	{
		// Token: 0x17000204 RID: 516
		// (get) Token: 0x060009AA RID: 2474 RVA: 0x0003752C File Offset: 0x0003572C
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000205 RID: 517
		// (get) Token: 0x060009AB RID: 2475 RVA: 0x0003752F File Offset: 0x0003572F
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000206 RID: 518
		// (get) Token: 0x060009AC RID: 2476 RVA: 0x00037532 File Offset: 0x00035732
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060009AD RID: 2477 RVA: 0x00037535 File Offset: 0x00035735
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			this.a(info);
		}

		// Token: 0x060009AE RID: 2478 RVA: 0x0003753E File Offset: 0x0003573E
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			this.a(info);
		}

		// Token: 0x060009AF RID: 2479 RVA: 0x00037548 File Offset: 0x00035748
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
			if (this.a != DayOfWeek.Monday)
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

		// Token: 0x060009B0 RID: 2480 RVA: 0x0003777C File Offset: 0x0003597C
		internal void a(JanusLayoutReader A_1)
		{
			this.a = (DailyRecurrenceMode)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒭᓊᓒᓕᓢᒻᓎᓌᓞᓛᓛᓎᓗᓌᓎᒶᓘᓍᓎ"), typeof(DailyRecurrenceMode), DailyRecurrenceMode.UseInterval);
			this.a = (int)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒭᓊᓢᒸᓏᒶᓘᓗᓝᓑ"), typeof(int), 1);
			this.a = (DayOfWeek)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒭᓊᓢᒸᓏᓀᓎᓎᓔ"), typeof(DayOfWeek), DayOfWeek.Monday);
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

		// Token: 0x17000207 RID: 519
		// (get) Token: 0x060009B1 RID: 2481 RVA: 0x000379F8 File Offset: 0x00035BF8
		// (set) Token: 0x060009B2 RID: 2482 RVA: 0x00037A00 File Offset: 0x00035C00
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

		// Token: 0x17000208 RID: 520
		// (get) Token: 0x060009B3 RID: 2483 RVA: 0x00037A35 File Offset: 0x00035C35
		// (set) Token: 0x060009B4 RID: 2484 RVA: 0x00037A3D File Offset: 0x00035C3D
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

		// Token: 0x17000209 RID: 521
		// (get) Token: 0x060009B5 RID: 2485 RVA: 0x00037A72 File Offset: 0x00035C72
		// (set) Token: 0x060009B6 RID: 2486 RVA: 0x00037A7A File Offset: 0x00035C7A
		public DayOfWeek DayOfWeek
		{
			get
			{
				return this.a;
			}
			set
			{
				if (value <= (DayOfWeek)0)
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

		// Token: 0x1700020A RID: 522
		// (get) Token: 0x060009B7 RID: 2487 RVA: 0x00037A9C File Offset: 0x00035C9C
		// (set) Token: 0x060009B8 RID: 2488 RVA: 0x00037AA4 File Offset: 0x00035CA4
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

		// Token: 0x1700020B RID: 523
		// (get) Token: 0x060009B9 RID: 2489 RVA: 0x00037AC5 File Offset: 0x00035CC5
		// (set) Token: 0x060009BA RID: 2490 RVA: 0x00037ACD File Offset: 0x00035CCD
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

		// Token: 0x1700020C RID: 524
		// (get) Token: 0x060009BB RID: 2491 RVA: 0x00037B00 File Offset: 0x00035D00
		// (set) Token: 0x060009BC RID: 2492 RVA: 0x00037B3A File Offset: 0x00035D3A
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

		// Token: 0x1700020D RID: 525
		// (get) Token: 0x060009BD RID: 2493 RVA: 0x00037B6E File Offset: 0x00035D6E
		// (set) Token: 0x060009BE RID: 2494 RVA: 0x00037B78 File Offset: 0x00035D78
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

		// Token: 0x1700020E RID: 526
		// (get) Token: 0x060009BF RID: 2495 RVA: 0x00037BF0 File Offset: 0x00035DF0
		// (set) Token: 0x060009C0 RID: 2496 RVA: 0x00037BF8 File Offset: 0x00035DF8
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

		// Token: 0x1700020F RID: 527
		// (get) Token: 0x060009C1 RID: 2497 RVA: 0x00037C70 File Offset: 0x00035E70
		// (set) Token: 0x060009C2 RID: 2498 RVA: 0x00037C78 File Offset: 0x00035E78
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

		// Token: 0x17000210 RID: 528
		// (get) Token: 0x060009C3 RID: 2499 RVA: 0x00037CA9 File Offset: 0x00035EA9
		// (set) Token: 0x060009C4 RID: 2500 RVA: 0x00037CB1 File Offset: 0x00035EB1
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

		// Token: 0x17000211 RID: 529
		// (get) Token: 0x060009C5 RID: 2501 RVA: 0x00037CD3 File Offset: 0x00035ED3
		// (set) Token: 0x060009C6 RID: 2502 RVA: 0x00037CDB File Offset: 0x00035EDB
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
					this.d = value;
					this.InvalidateOwner();
				}
			}
		}

		// Token: 0x17000212 RID: 530
		// (get) Token: 0x060009C7 RID: 2503 RVA: 0x00037CF3 File Offset: 0x00035EF3
		// (set) Token: 0x060009C8 RID: 2504 RVA: 0x00037CFB File Offset: 0x00035EFB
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

		// Token: 0x17000213 RID: 531
		// (get) Token: 0x060009C9 RID: 2505 RVA: 0x00037D13 File Offset: 0x00035F13
		// (set) Token: 0x060009CA RID: 2506 RVA: 0x00037D1C File Offset: 0x00035F1C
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

		// Token: 0x17000214 RID: 532
		// (get) Token: 0x060009CB RID: 2507 RVA: 0x00037D6B File Offset: 0x00035F6B
		// (set) Token: 0x060009CC RID: 2508 RVA: 0x00037D74 File Offset: 0x00035F74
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

		// Token: 0x060009CD RID: 2509 RVA: 0x00037DC3 File Offset: 0x00035FC3
		public void BeginEdit()
		{
			this.a = true;
		}

		// Token: 0x060009CE RID: 2510 RVA: 0x00037DCC File Offset: 0x00035FCC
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

		// Token: 0x060009CF RID: 2511 RVA: 0x00037E27 File Offset: 0x00036027
		public void SetDefaultValuesForDate(DateTime date)
		{
			this.a = date.Day;
			this.a = JNSAP.a(date.DayOfWeek);
			this.b = date.Month;
			this.a = JNSAP.a(date, this.a);
		}

		// Token: 0x060009D0 RID: 2512 RVA: 0x00037E67 File Offset: 0x00036067
		internal virtual void InvalidateOwner()
		{
		}

		// Token: 0x0400043D RID: 1085
		internal bool a;

		// Token: 0x0400043E RID: 1086
		private RecurrenceType a = RecurrenceType.Daily;

		// Token: 0x0400043F RID: 1087
		private OccurrenceInMonth a = OccurrenceInMonth.First;

		// Token: 0x04000440 RID: 1088
		private DayOfWeek a;

		// Token: 0x04000441 RID: 1089
		private DailyRecurrenceMode a;

		// Token: 0x04000442 RID: 1090
		private int a = 1;

		// Token: 0x04000443 RID: 1091
		private TimeSpan a = TimeSpan.Zero;

		// Token: 0x04000444 RID: 1092
		private TimeSpan b = TimeSpan.Zero;

		// Token: 0x04000445 RID: 1093
		private TimeSpan c = TimeSpan.Zero;

		// Token: 0x04000446 RID: 1094
		private int b = 1;

		// Token: 0x04000447 RID: 1095
		private int c = 10;

		// Token: 0x04000448 RID: 1096
		private int d = 1;

		// Token: 0x04000449 RID: 1097
		private RecurrenceEndMode a = RecurrenceEndMode.Occurrences;

		// Token: 0x0400044A RID: 1098
		private DateTime a = DateTime.MinValue;

		// Token: 0x0400044B RID: 1099
		private DateTime b = DateTime.MaxValue;
	}
}
