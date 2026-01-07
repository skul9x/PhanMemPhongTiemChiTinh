using System;

namespace Janus.Windows.Schedule
{
	// Token: 0x020000D0 RID: 208
	public class AppointmentCopiedEventArgs : EventArgs
	{
		// Token: 0x06000E92 RID: 3730 RVA: 0x0006B831 File Offset: 0x00069A31
		internal AppointmentCopiedEventArgs(ScheduleAppointment sourceApp, ScheduleAppointment copyApp)
		{
			this.a = sourceApp;
			this.b = copyApp;
		}

		// Token: 0x170002A7 RID: 679
		// (get) Token: 0x06000E93 RID: 3731 RVA: 0x0006B847 File Offset: 0x00069A47
		public ScheduleAppointment SourceAppointment
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170002A8 RID: 680
		// (get) Token: 0x06000E94 RID: 3732 RVA: 0x0006B84F File Offset: 0x00069A4F
		public ScheduleAppointment CopyAppointment
		{
			get
			{
				return this.b;
			}
		}

		// Token: 0x04000721 RID: 1825
		private ScheduleAppointment a;

		// Token: 0x04000722 RID: 1826
		private ScheduleAppointment b;
	}
}
