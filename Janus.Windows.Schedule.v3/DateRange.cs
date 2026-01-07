using System;
using System.ComponentModel;
using Janus.Windows.Schedule.Design;

namespace Janus.Windows.Schedule
{
	// Token: 0x02000018 RID: 24
	[TypeConverter(typeof(DateRangeConverter))]
	[Serializable]
	public struct DateRange
	{
		// Token: 0x060005A9 RID: 1449 RVA: 0x00034497 File Offset: 0x00032697
		public DateRange(DateTime start, DateTime end)
		{
			this.a = start;
			this.b = end;
		}

		// Token: 0x060005AA RID: 1450 RVA: 0x000344A7 File Offset: 0x000326A7
		internal bool a()
		{
			return this.Start == DateTime.MinValue || this.End == DateTime.MinValue;
		}

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x060005AB RID: 1451 RVA: 0x000344D2 File Offset: 0x000326D2
		// (set) Token: 0x060005AC RID: 1452 RVA: 0x000344DA File Offset: 0x000326DA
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

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x060005AD RID: 1453 RVA: 0x000344E3 File Offset: 0x000326E3
		// (set) Token: 0x060005AE RID: 1454 RVA: 0x000344EB File Offset: 0x000326EB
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

		// Token: 0x0400023A RID: 570
		private DateTime a;

		// Token: 0x0400023B RID: 571
		private DateTime b;
	}
}
