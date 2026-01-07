using System;

namespace Janus.Windows.Schedule
{
	// Token: 0x020000BE RID: 190
	public class GetNewObjectEventArgs : EventArgs
	{
		// Token: 0x06000E22 RID: 3618 RVA: 0x0006AC99 File Offset: 0x00068E99
		internal GetNewObjectEventArgs()
		{
		}

		// Token: 0x17000280 RID: 640
		// (get) Token: 0x06000E23 RID: 3619 RVA: 0x0006ACA1 File Offset: 0x00068EA1
		// (set) Token: 0x06000E24 RID: 3620 RVA: 0x0006ACA9 File Offset: 0x00068EA9
		public object NewObject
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

		// Token: 0x04000701 RID: 1793
		private object a;
	}
}
