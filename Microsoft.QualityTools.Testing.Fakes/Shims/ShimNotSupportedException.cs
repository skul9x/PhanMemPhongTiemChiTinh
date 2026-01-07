using System;
using System.Runtime.Serialization;

namespace Microsoft.QualityTools.Testing.Fakes.Shims
{
	// Token: 0x02000017 RID: 23
	[Serializable]
	public class ShimNotSupportedException : Exception
	{
		// Token: 0x06000060 RID: 96 RVA: 0x00002EF1 File Offset: 0x000010F1
		public ShimNotSupportedException()
		{
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00002EF9 File Offset: 0x000010F9
		public ShimNotSupportedException(string message) : base(message)
		{
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00002F02 File Offset: 0x00001102
		public ShimNotSupportedException(string message, Exception inner) : base(message, inner)
		{
		}

		// Token: 0x06000063 RID: 99 RVA: 0x00002F0C File Offset: 0x0000110C
		protected ShimNotSupportedException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
