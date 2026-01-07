using System;
using System.Collections;

namespace Janus.Windows.TimeLine
{
	// Token: 0x020000CB RID: 203
	internal class JNSAN : IComparer
	{
		// Token: 0x06000C38 RID: 3128 RVA: 0x00049425 File Offset: 0x00047625
		internal JNSAN()
		{
		}

		// Token: 0x06000C39 RID: 3129 RVA: 0x00049430 File Offset: 0x00047630
		public int Compare(object x, object y)
		{
			if (x == null || y == null)
			{
				return 0;
			}
			if (x == y)
			{
				return 0;
			}
			TimeLineItem timeLineItem = (TimeLineItem)x;
			TimeLineItem timeLineItem2 = (TimeLineItem)y;
			DateTime date = timeLineItem.StartTime.Date;
			DateTime date2 = timeLineItem2.StartTime.Date;
			int num = date.CompareTo(date2);
			if (num == 0)
			{
				TimeSpan timeSpan = timeLineItem.StartTime.TimeOfDay;
				TimeSpan value = timeLineItem2.StartTime.TimeOfDay;
				num = timeSpan.CompareTo(value);
				if (num == 0)
				{
					timeSpan = timeLineItem.Duration;
					value = timeLineItem2.Duration;
					num = -timeSpan.CompareTo(value);
				}
				if (num == 0)
				{
					string text = timeLineItem.Text;
					string text2 = timeLineItem2.Text;
					num = text.CompareTo(text2);
				}
				if (num == 0)
				{
					int index = timeLineItem.Index;
					int index2 = timeLineItem2.Index;
					num = index.CompareTo(index2);
				}
			}
			return num;
		}
	}
}
