using System;
using System.Runtime.ConstrainedExecution;
using System.Threading;

namespace System.Data.ProviderBase
{
	// Token: 0x020002C2 RID: 706
	internal sealed class DbConnectionPoolAuthenticationContext
	{
		// Token: 0x06002ADC RID: 10972 RVA: 0x00119E2C File Offset: 0x0011922C
		internal DbConnectionPoolAuthenticationContext(byte[] accessToken, DateTime expirationTime)
		{
			this._accessToken = accessToken;
			this._expirationTime = expirationTime;
			this._isUpdateInProgress = 0;
		}

		// Token: 0x06002ADD RID: 10973 RVA: 0x00119E54 File Offset: 0x00119254
		internal static DbConnectionPoolAuthenticationContext ChooseAuthenticationContextToUpdate(DbConnectionPoolAuthenticationContext context1, DbConnectionPoolAuthenticationContext context2)
		{
			if (!(context1.ExpirationTime > context2.ExpirationTime))
			{
				return context2;
			}
			return context1;
		}

		// Token: 0x17000705 RID: 1797
		// (get) Token: 0x06002ADE RID: 10974 RVA: 0x00119E78 File Offset: 0x00119278
		internal byte[] AccessToken
		{
			get
			{
				return this._accessToken;
			}
		}

		// Token: 0x17000706 RID: 1798
		// (get) Token: 0x06002ADF RID: 10975 RVA: 0x00119E8C File Offset: 0x0011928C
		internal DateTime ExpirationTime
		{
			get
			{
				return this._expirationTime;
			}
		}

		// Token: 0x06002AE0 RID: 10976 RVA: 0x00119EA0 File Offset: 0x001192A0
		internal bool LockToUpdate()
		{
			int num = Interlocked.CompareExchange(ref this._isUpdateInProgress, 1, 0);
			return num == 0;
		}

		// Token: 0x06002AE1 RID: 10977 RVA: 0x00119EC0 File Offset: 0x001192C0
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		internal void ReleaseLockToUpdate()
		{
			int num = Interlocked.CompareExchange(ref this._isUpdateInProgress, 0, 1);
		}

		// Token: 0x04001B56 RID: 6998
		private const int STATUS_LOCKED = 1;

		// Token: 0x04001B57 RID: 6999
		private const int STATUS_UNLOCKED = 0;

		// Token: 0x04001B58 RID: 7000
		private readonly byte[] _accessToken;

		// Token: 0x04001B59 RID: 7001
		private readonly DateTime _expirationTime;

		// Token: 0x04001B5A RID: 7002
		private int _isUpdateInProgress;
	}
}
