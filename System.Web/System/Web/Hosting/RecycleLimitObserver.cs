using System;

namespace System.Web.Hosting
{
	// Token: 0x02000788 RID: 1928
	public class RecycleLimitObserver : IObserver<RecycleLimitInfo>
	{
		// Token: 0x06005C5C RID: 23644 RVA: 0x00006164 File Offset: 0x00004364
		public void OnCompleted()
		{
		}

		// Token: 0x06005C5D RID: 23645 RVA: 0x00006164 File Offset: 0x00004364
		public void OnError(Exception error)
		{
		}

		// Token: 0x06005C5E RID: 23646 RVA: 0x0013F750 File Offset: 0x0013D950
		public void OnNext(RecycleLimitInfo recycleLimitInfo)
		{
			if (recycleLimitInfo.TrimFrequency == RecycleLimitNotificationFrequency.High)
			{
				this._lastTrimPercent = Math.Min(50, this._lastTrimPercent + 10);
			}
			else if (this._lastTrimPercent > 10 && recycleLimitInfo.TrimFrequency == RecycleLimitNotificationFrequency.Low)
			{
				this._lastTrimPercent = Math.Max(10, this._lastTrimPercent - 10);
			}
			long num = HostingEnvironment.TrimCache(this._lastTrimPercent);
			recycleLimitInfo.RequestGC = (num > 0L);
		}

		// Token: 0x040030AA RID: 12458
		private int _lastTrimPercent = 10;
	}
}
