using System;
using System.Runtime.Serialization;

namespace log4net.Core
{
	// Token: 0x02000046 RID: 70
	[Serializable]
	public class LogException : ApplicationException
	{
		// Token: 0x060001BC RID: 444 RVA: 0x0000522D File Offset: 0x0000422D
		public LogException()
		{
		}

		// Token: 0x060001BD RID: 445 RVA: 0x00005235 File Offset: 0x00004235
		public LogException(string message) : base(message)
		{
		}

		// Token: 0x060001BE RID: 446 RVA: 0x0000523E File Offset: 0x0000423E
		public LogException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x060001BF RID: 447 RVA: 0x00005248 File Offset: 0x00004248
		protected LogException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
