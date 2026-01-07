using System;
using System.Collections;

namespace Janus.Windows.Schedule
{
	// Token: 0x02000049 RID: 73
	internal class JNSY : IComparer
	{
		// Token: 0x06000938 RID: 2360 RVA: 0x00048135 File Offset: 0x00046335
		internal JNSY()
		{
		}

		// Token: 0x06000939 RID: 2361 RVA: 0x00048140 File Offset: 0x00046340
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
			DateTime date = scheduleAppointment.StartTime.Date;
			DateTime date2 = scheduleAppointment2.StartTime.Date;
			int num = date.CompareTo(date2);
			if (num == 0)
			{
				TimeSpan timeSpan = scheduleAppointment.StartTime.TimeOfDay;
				TimeSpan value = scheduleAppointment2.StartTime.TimeOfDay;
				num = timeSpan.CompareTo(value);
				if (num == 0)
				{
					timeSpan = scheduleAppointment.Duration;
					value = scheduleAppointment2.Duration;
					num = -timeSpan.CompareTo(value);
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
