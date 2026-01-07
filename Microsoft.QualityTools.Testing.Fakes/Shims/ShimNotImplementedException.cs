using System;
using System.Runtime.Serialization;

namespace Microsoft.QualityTools.Testing.Fakes.Shims
{
	// Token: 0x0200001F RID: 31
	[Serializable]
	public class ShimNotImplementedException : Exception
	{
		// Token: 0x06000077 RID: 119 RVA: 0x0000337C File Offset: 0x0000157C
		public ShimNotImplementedException()
		{
		}

		// Token: 0x06000078 RID: 120 RVA: 0x00003384 File Offset: 0x00001584
		public ShimNotImplementedException(string message) : base(message)
		{
		}

		// Token: 0x06000079 RID: 121 RVA: 0x0000338D File Offset: 0x0000158D
		public ShimNotImplementedException(string message, Exception inner) : base(message, inner)
		{
		}

		// Token: 0x0600007A RID: 122 RVA: 0x00003397 File Offset: 0x00001597
		protected ShimNotImplementedException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
