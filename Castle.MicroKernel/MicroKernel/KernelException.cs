using System;
using System.Runtime.Serialization;

namespace Castle.MicroKernel
{
	// Token: 0x02000012 RID: 18
	[Serializable]
	public class KernelException : ApplicationException
	{
		// Token: 0x0600004C RID: 76 RVA: 0x00002D49 File Offset: 0x00001D49
		public KernelException(string message) : base(message)
		{
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00002D52 File Offset: 0x00001D52
		public KernelException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00002D5C File Offset: 0x00001D5C
		public KernelException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
