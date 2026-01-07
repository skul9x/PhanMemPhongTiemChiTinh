using System;

namespace VMS.LIS.CommonLibrary.Entities
{
	// Token: 0x0200004D RID: 77
	public class Schedule
	{
		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060002C3 RID: 707 RVA: 0x00018F38 File Offset: 0x00017138
		// (set) Token: 0x060002C4 RID: 708 RVA: 0x00018F4F File Offset: 0x0001714F
		public static string PageSchedule
		{
			get
			{
				return Schedule.PageStatus;
			}
			set
			{
				Schedule.PageStatus = value;
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060002C5 RID: 709 RVA: 0x00018F58 File Offset: 0x00017158
		// (set) Token: 0x060002C6 RID: 710 RVA: 0x00018F6F File Offset: 0x0001716F
		public static string PageRegService
		{
			get
			{
				return Schedule.RegService;
			}
			set
			{
				Schedule.RegService = value;
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060002C7 RID: 711 RVA: 0x00018F78 File Offset: 0x00017178
		// (set) Token: 0x060002C8 RID: 712 RVA: 0x00018F8F File Offset: 0x0001718F
		public static decimal PaymentExam
		{
			get
			{
				return Schedule.Payment;
			}
			set
			{
				Schedule.Payment = value;
			}
		}

		// Token: 0x04000144 RID: 324
		private static string PageStatus = "Insert";

		// Token: 0x04000145 RID: 325
		private static string RegService = "Insert";

		// Token: 0x04000146 RID: 326
		private static decimal Payment = 0m;
	}
}
