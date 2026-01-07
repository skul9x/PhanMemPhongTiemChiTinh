using System;

namespace Janus.Windows.TimeLine
{
	// Token: 0x020000A8 RID: 168
	public class FormattingGroupRowEventArgs : EventArgs
	{
		// Token: 0x06000B81 RID: 2945 RVA: 0x0004643A File Offset: 0x0004463A
		internal FormattingGroupRowEventArgs(TimeLineGroupRow groupRow)
		{
			this.a = groupRow;
		}

		// Token: 0x17000244 RID: 580
		// (get) Token: 0x06000B82 RID: 2946 RVA: 0x00046449 File Offset: 0x00044649
		public TimeLineGroupRow GroupRow
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x04000579 RID: 1401
		private TimeLineGroupRow a;
	}
}
