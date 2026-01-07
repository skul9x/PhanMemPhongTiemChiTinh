using System;
using System.ComponentModel;
using Janus.Windows.TimeLine.Design;

namespace Janus.Windows.TimeLine
{
	// Token: 0x02000036 RID: 54
	[TypeConverter(typeof(DateRangeConverter))]
	[Serializable]
	public struct DateRange
	{
		// Token: 0x060006EB RID: 1771 RVA: 0x0002D2CB File Offset: 0x0002B4CB
		public DateRange(DateTime start, DateTime end)
		{
			this.a = start;
			this.b = end;
		}

		// Token: 0x060006EC RID: 1772 RVA: 0x0002D2DB File Offset: 0x0002B4DB
		internal bool a()
		{
			return this.Start == DateTime.MinValue || this.End == DateTime.MinValue;
		}

		// Token: 0x060006ED RID: 1773 RVA: 0x0002D306 File Offset: 0x0002B506
		internal void b(bool A_1)
		{
			if (A_1)
			{
				this.Start = DateTime.MinValue;
				this.End = DateTime.MinValue;
			}
		}

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x060006EE RID: 1774 RVA: 0x0002D321 File Offset: 0x0002B521
		// (set) Token: 0x060006EF RID: 1775 RVA: 0x0002D329 File Offset: 0x0002B529
		public DateTime Start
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

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x060006F0 RID: 1776 RVA: 0x0002D332 File Offset: 0x0002B532
		// (set) Token: 0x060006F1 RID: 1777 RVA: 0x0002D33A File Offset: 0x0002B53A
		public DateTime End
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

		// Token: 0x040002EB RID: 747
		private DateTime a;

		// Token: 0x040002EC RID: 748
		private DateTime b;
	}
}
