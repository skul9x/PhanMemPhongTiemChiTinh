using System;
using System.Runtime.Serialization;

namespace Microsoft.QualityTools.Testing.Fakes.Shims
{
	// Token: 0x02000014 RID: 20
	[Serializable]
	public class ShimInvalidOperationException : Exception
	{
		// Token: 0x06000054 RID: 84 RVA: 0x00002E72 File Offset: 0x00001072
		public ShimInvalidOperationException()
		{
		}

		// Token: 0x06000055 RID: 85 RVA: 0x00002E7A File Offset: 0x0000107A
		public ShimInvalidOperationException(string message) : base(message)
		{
		}

		// Token: 0x06000056 RID: 86 RVA: 0x00002E83 File Offset: 0x00001083
		public ShimInvalidOperationException(string message, Exception inner) : base(message, inner)
		{
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00002E8D File Offset: 0x0000108D
		protected ShimInvalidOperationException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
