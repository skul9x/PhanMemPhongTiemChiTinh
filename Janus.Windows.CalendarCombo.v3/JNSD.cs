using System;

namespace Janus.Windows.CalendarCombo
{
	// Token: 0x02000020 RID: 32
	internal struct JNSD
	{
		// Token: 0x060002F7 RID: 759 RVA: 0x00011792 File Offset: 0x0000F992
		internal JNSD(DateTime Start, DateTime End)
		{
			this.a = Start;
			this.b = End;
		}

		// Token: 0x060002F8 RID: 760 RVA: 0x000117A2 File Offset: 0x0000F9A2
		internal bool a()
		{
			return this.a == DateTime.MinValue || this.b == DateTime.MinValue;
		}

		// Token: 0x04000152 RID: 338
		public DateTime a;

		// Token: 0x04000153 RID: 339
		public DateTime b;
	}
}
