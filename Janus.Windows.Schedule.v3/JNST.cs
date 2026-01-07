using System;
using System.Collections;

namespace Janus.Windows.Schedule
{
	// Token: 0x0200004E RID: 78
	internal class JNST : IComparer
	{
		// Token: 0x06000943 RID: 2371 RVA: 0x000482C9 File Offset: 0x000464C9
		internal JNST()
		{
		}

		// Token: 0x06000944 RID: 2372 RVA: 0x000482D4 File Offset: 0x000464D4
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
			ScheduleAppointment scheduleAppointment = (ScheduleAppointment)x;
			ScheduleAppointment scheduleAppointment2 = (ScheduleAppointment)y;
			DateTime startTime = scheduleAppointment.StartTime;
			DateTime startTime2 = scheduleAppointment2.StartTime;
			int num = startTime.CompareTo(startTime2);
			if (num == 0)
			{
				TimeSpan duration = scheduleAppointment.Duration;
				TimeSpan duration2 = scheduleAppointment2.Duration;
				num = -duration.CompareTo(duration2);
				if (num == 0)
				{
					startTime = scheduleAppointment.StartTime;
					startTime2 = scheduleAppointment2.StartTime;
					num = startTime.CompareTo(startTime2);
				}
				if (num == 0)
				{
					string text = scheduleAppointment.Text;
					string text2 = scheduleAppointment2.Text;
					num = text.CompareTo(text2);
				}
				if (num == 0)
				{
					int index = scheduleAppointment.Index;
					int index2 = scheduleAppointment2.Index;
					if (scheduleAppointment.MasterAppointment != null)
					{
						index = scheduleAppointment.MasterAppointment.Index;
					}
					if (scheduleAppointment2.MasterAppointment != null)
					{
						index2 = scheduleAppointment2.MasterAppointment.Index;
					}
					num = index.CompareTo(index2);
				}
				if (num == 0)
				{
					if (scheduleAppointment.a() != null)
					{
						if (scheduleAppointment2.a() != null)
						{
							DateTime originalDate = scheduleAppointment.a().OriginalDate;
							DateTime originalDate2 = scheduleAppointment2.a().OriginalDate;
							num = originalDate.CompareTo(originalDate2);
						}
						return -1;
					}
					if (scheduleAppointment2.a() != null)
					{
						return 1;
					}
				}
			}
			return num;
		}
	}
}
