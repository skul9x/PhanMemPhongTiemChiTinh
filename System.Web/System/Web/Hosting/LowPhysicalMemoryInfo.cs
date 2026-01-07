using System;

namespace System.Web.Hosting
{
	// Token: 0x02000786 RID: 1926
	public sealed class LowPhysicalMemoryInfo
	{
		// Token: 0x06005C49 RID: 23625 RVA: 0x0013F3C8 File Offset: 0x0013D5C8
		public LowPhysicalMemoryInfo(int currentPercentUsed, int percentLimit)
		{
			this._currentPercent = currentPercentUsed;
			this._limit = percentLimit;
			this._requestGC = false;
		}

		// Token: 0x17001B05 RID: 6917
		// (get) Token: 0x06005C4A RID: 23626 RVA: 0x0013F3E5 File Offset: 0x0013D5E5
		public int CurrentPercentUsed
		{
			get
			{
				return this._currentPercent;
			}
		}

		// Token: 0x17001B06 RID: 6918
		// (get) Token: 0x06005C4B RID: 23627 RVA: 0x0013F3ED File Offset: 0x0013D5ED
		public int PercentLimit
		{
			get
			{
				return this._limit;
			}
		}

		// Token: 0x17001B07 RID: 6919
		// (get) Token: 0x06005C4C RID: 23628 RVA: 0x0013F3F5 File Offset: 0x0013D5F5
		// (set) Token: 0x06005C4D RID: 23629 RVA: 0x0013F3FD File Offset: 0x0013D5FD
		public bool RequestGC
		{
			get
			{
				return this._requestGC;
			}
			set
			{
				this._requestGC = (this._requestGC || value);
			}
		}

		// Token: 0x04003095 RID: 12437
		private int _currentPercent;

		// Token: 0x04003096 RID: 12438
		private int _limit;

		// Token: 0x04003097 RID: 12439
		private bool _requestGC;
	}
}
