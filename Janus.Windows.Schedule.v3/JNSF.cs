using System;
using System.Collections;

namespace Janus.Windows.Schedule
{
	// Token: 0x02000029 RID: 41
	internal class JNSF
	{
		// Token: 0x06000768 RID: 1896 RVA: 0x000410D5 File Offset: 0x0003F2D5
		internal JNSF(ScheduleAppointmentCollection parentCollection, DateTime date, bool AllDay, ScheduleAppointmentOwner user)
		{
			this.a = new ArrayList();
			this.a = parentCollection;
			this.a = date;
			this.a = user;
			this.a();
		}

		// Token: 0x06000769 RID: 1897 RVA: 0x00041104 File Offset: 0x0003F304
		public ScheduleAppointmentOwner a()
		{
			return this.a;
		}

		// Token: 0x0600076A RID: 1898 RVA: 0x0004110C File Offset: 0x0003F30C
		public void a(ScheduleAppointmentOwner A_1)
		{
			this.a = A_1;
		}

		// Token: 0x0600076B RID: 1899 RVA: 0x00041115 File Offset: 0x0003F315
		public ArrayList a()
		{
			return this.a;
		}

		// Token: 0x0600076C RID: 1900 RVA: 0x00041120 File Offset: 0x0003F320
		internal void a()
		{
			if (this.a == null)
			{
				this.a = this.a.a(this.a);
				return;
			}
			this.a = this.a.a(this.a, this.a.Value);
		}

		// Token: 0x04000341 RID: 833
		private ScheduleAppointmentOwner a;

		// Token: 0x04000342 RID: 834
		private ScheduleAppointmentCollection a;

		// Token: 0x04000343 RID: 835
		public DateTime a;

		// Token: 0x04000344 RID: 836
		private ArrayList a;
	}
}
