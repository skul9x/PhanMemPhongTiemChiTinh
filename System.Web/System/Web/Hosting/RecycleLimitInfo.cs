using System;

namespace System.Web.Hosting
{
	// Token: 0x02000785 RID: 1925
	public sealed class RecycleLimitInfo
	{
		// Token: 0x06005C43 RID: 23619 RVA: 0x0013F374 File Offset: 0x0013D574
		public RecycleLimitInfo(long currentPrivateBytes, long recycleLimit, RecycleLimitNotificationFrequency recycleLimitNearFrequency)
		{
			this._currentPB = currentPrivateBytes;
			this._recycleLimit = recycleLimit;
			this._recycleLimitNearFrequency = recycleLimitNearFrequency;
			this._requestGC = false;
		}

		// Token: 0x17001B01 RID: 6913
		// (get) Token: 0x06005C44 RID: 23620 RVA: 0x0013F398 File Offset: 0x0013D598
		public long CurrentPrivateBytes
		{
			get
			{
				return this._currentPB;
			}
		}

		// Token: 0x17001B02 RID: 6914
		// (get) Token: 0x06005C45 RID: 23621 RVA: 0x0013F3A0 File Offset: 0x0013D5A0
		public long RecycleLimit
		{
			get
			{
				return this._recycleLimit;
			}
		}

		// Token: 0x17001B03 RID: 6915
		// (get) Token: 0x06005C46 RID: 23622 RVA: 0x0013F3A8 File Offset: 0x0013D5A8
		public RecycleLimitNotificationFrequency TrimFrequency
		{
			get
			{
				return this._recycleLimitNearFrequency;
			}
		}

		// Token: 0x17001B04 RID: 6916
		// (get) Token: 0x06005C47 RID: 23623 RVA: 0x0013F3B0 File Offset: 0x0013D5B0
		// (set) Token: 0x06005C48 RID: 23624 RVA: 0x0013F3B8 File Offset: 0x0013D5B8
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

		// Token: 0x04003091 RID: 12433
		private long _currentPB;

		// Token: 0x04003092 RID: 12434
		private long _recycleLimit;

		// Token: 0x04003093 RID: 12435
		private RecycleLimitNotificationFrequency _recycleLimitNearFrequency;

		// Token: 0x04003094 RID: 12436
		private bool _requestGC;
	}
}
