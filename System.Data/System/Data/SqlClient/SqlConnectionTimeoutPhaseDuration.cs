using System;
using System.Diagnostics;

namespace System.Data.SqlClient
{
	// Token: 0x020001C2 RID: 450
	internal class SqlConnectionTimeoutPhaseDuration
	{
		// Token: 0x06001B90 RID: 7056 RVA: 0x000C0F6C File Offset: 0x000C036C
		internal void StartCapture()
		{
			this.swDuration.Start();
		}

		// Token: 0x06001B91 RID: 7057 RVA: 0x000C0F84 File Offset: 0x000C0384
		internal void StopCapture()
		{
			if (this.swDuration.IsRunning)
			{
				this.swDuration.Stop();
			}
		}

		// Token: 0x06001B92 RID: 7058 RVA: 0x000C0FAC File Offset: 0x000C03AC
		internal long GetMilliSecondDuration()
		{
			return this.swDuration.ElapsedMilliseconds;
		}

		// Token: 0x04001000 RID: 4096
		private Stopwatch swDuration = new Stopwatch();
	}
}
