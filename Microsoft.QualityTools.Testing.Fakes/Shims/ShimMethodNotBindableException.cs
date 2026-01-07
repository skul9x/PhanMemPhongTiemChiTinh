using System;
using System.Runtime.Serialization;

namespace Microsoft.QualityTools.Testing.Fakes.Shims
{
	// Token: 0x02000015 RID: 21
	[Serializable]
	public class ShimMethodNotBindableException : Exception
	{
		// Token: 0x06000058 RID: 88 RVA: 0x00002E97 File Offset: 0x00001097
		public ShimMethodNotBindableException()
		{
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00002E9F File Offset: 0x0000109F
		public ShimMethodNotBindableException(string message) : base(message)
		{
		}

		// Token: 0x0600005A RID: 90 RVA: 0x00002EA8 File Offset: 0x000010A8
		public ShimMethodNotBindableException(string message, Exception inner) : base(message, inner)
		{
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00002EB2 File Offset: 0x000010B2
		protected ShimMethodNotBindableException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
