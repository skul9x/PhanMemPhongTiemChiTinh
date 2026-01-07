using System;
using System.Runtime.Serialization;

namespace Castle.MicroKernel.Handlers
{
	// Token: 0x02000035 RID: 53
	[Serializable]
	public class HandlerException : ApplicationException
	{
		// Token: 0x060000FD RID: 253 RVA: 0x000057EE File Offset: 0x000047EE
		public HandlerException(string message) : base(message)
		{
		}

		// Token: 0x060000FE RID: 254 RVA: 0x000057F7 File Offset: 0x000047F7
		public HandlerException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
