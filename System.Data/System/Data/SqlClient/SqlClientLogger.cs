using System;

namespace System.Data.SqlClient
{
	// Token: 0x020001E1 RID: 481
	public class SqlClientLogger
	{
		// Token: 0x06001E20 RID: 7712 RVA: 0x000D3AFC File Offset: 0x000D2EFC
		public void LogInfo(string type, string method, string message)
		{
			Bid.Trace(string.Format("<sc|{0}|{1}|{2}>{3}\n", new object[]
			{
				type,
				method,
				SqlClientLogger.LogLevel.Info,
				message
			}));
		}

		// Token: 0x06001E21 RID: 7713 RVA: 0x000D3B34 File Offset: 0x000D2F34
		public void LogError(string type, string method, string message)
		{
			Bid.Trace(string.Format("<sc|{0}|{1}|{2}>{3}\n", new object[]
			{
				type,
				method,
				SqlClientLogger.LogLevel.Error,
				message
			}));
		}

		// Token: 0x06001E22 RID: 7714 RVA: 0x000D3B6C File Offset: 0x000D2F6C
		public bool LogAssert(bool value, string type, string method, string message)
		{
			if (!value)
			{
				this.LogError(type, method, message);
			}
			return value;
		}

		// Token: 0x170004D5 RID: 1237
		// (get) Token: 0x06001E23 RID: 7715 RVA: 0x000D3B88 File Offset: 0x000D2F88
		public bool IsLoggingEnabled
		{
			get
			{
				return Bid.TraceOn;
			}
		}

		// Token: 0x020003CC RID: 972
		internal enum LogLevel
		{
			// Token: 0x040020E4 RID: 8420
			Info,
			// Token: 0x040020E5 RID: 8421
			Error
		}
	}
}
