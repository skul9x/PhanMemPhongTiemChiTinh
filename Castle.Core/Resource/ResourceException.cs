using System;
using System.Runtime.Serialization;

namespace Castle.Core.Resource
{
	// Token: 0x0200005C RID: 92
	[Serializable]
	public class ResourceException : Exception
	{
		// Token: 0x0600025F RID: 607 RVA: 0x00004B91 File Offset: 0x00003B91
		public ResourceException(string message) : base(message)
		{
		}

		// Token: 0x06000260 RID: 608 RVA: 0x00004B9A File Offset: 0x00003B9A
		public ResourceException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x06000261 RID: 609 RVA: 0x00004BA4 File Offset: 0x00003BA4
		public ResourceException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
