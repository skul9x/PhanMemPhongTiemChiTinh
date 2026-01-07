using System;
using System.Runtime.Serialization;

namespace Castle.Core.Logging
{
	// Token: 0x02000038 RID: 56
	[Serializable]
	public class LoggerException : Exception
	{
		// Token: 0x0600016D RID: 365 RVA: 0x000036FD File Offset: 0x000026FD
		public LoggerException(string message) : base(message)
		{
		}

		// Token: 0x0600016E RID: 366 RVA: 0x00003706 File Offset: 0x00002706
		public LoggerException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x0600016F RID: 367 RVA: 0x00003710 File Offset: 0x00002710
		public LoggerException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
