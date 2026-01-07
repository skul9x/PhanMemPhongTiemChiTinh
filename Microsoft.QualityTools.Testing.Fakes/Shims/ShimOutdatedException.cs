using System;
using System.Runtime.Serialization;

namespace Microsoft.QualityTools.Testing.Fakes.Shims
{
	// Token: 0x020000FD RID: 253
	[Serializable]
	public class ShimOutdatedException : Exception
	{
		// Token: 0x06000372 RID: 882 RVA: 0x00008C28 File Offset: 0x00006E28
		public ShimOutdatedException() : this(FakesFrameworkResources.AMethodFromAMoleWasNotResolvedPleaseRegenerateTheMoles)
		{
		}

		// Token: 0x06000373 RID: 883 RVA: 0x00008C35 File Offset: 0x00006E35
		public ShimOutdatedException(string message) : base(message)
		{
		}

		// Token: 0x06000374 RID: 884 RVA: 0x00008C3E File Offset: 0x00006E3E
		public ShimOutdatedException(string message, Exception inner) : base(message, inner)
		{
		}

		// Token: 0x06000375 RID: 885 RVA: 0x00008C48 File Offset: 0x00006E48
		protected ShimOutdatedException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
