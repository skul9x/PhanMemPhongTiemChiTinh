using System;

namespace System.Data.SqlClient
{
	// Token: 0x0200023A RID: 570
	public class SqlEnclaveSession
	{
		// Token: 0x170005A8 RID: 1448
		// (get) Token: 0x06002330 RID: 9008 RVA: 0x000F3648 File Offset: 0x000F2A48
		public long SessionId { get; }

		// Token: 0x06002331 RID: 9009 RVA: 0x000F365C File Offset: 0x000F2A5C
		public byte[] GetSessionKey()
		{
			return this.Clone(this._sessionKey);
		}

		// Token: 0x06002332 RID: 9010 RVA: 0x000F3678 File Offset: 0x000F2A78
		private byte[] Clone(byte[] arrayToClone)
		{
			byte[] array = new byte[arrayToClone.Length];
			for (int i = 0; i < arrayToClone.Length; i++)
			{
				array[i] = arrayToClone[i];
			}
			return array;
		}

		// Token: 0x06002333 RID: 9011 RVA: 0x000F36A4 File Offset: 0x000F2AA4
		public SqlEnclaveSession(byte[] sessionKey, long sessionId)
		{
			if (sessionKey == null)
			{
				throw SQL.NullArgumentInConstructorInternal(SqlEnclaveSession._sessionKeyName, SqlEnclaveSession._className);
			}
			if (sessionKey.Length == 0)
			{
				throw SQL.EmptyArgumentInConstructorInternal(SqlEnclaveSession._sessionKeyName, SqlEnclaveSession._className);
			}
			this._sessionKey = sessionKey;
			this.SessionId = sessionId;
		}

		// Token: 0x04001552 RID: 5458
		private static readonly string _sessionKeyName = "SessionKey";

		// Token: 0x04001553 RID: 5459
		private static readonly string _className = "EnclaveSession";

		// Token: 0x04001554 RID: 5460
		private readonly byte[] _sessionKey;
	}
}
