using System;
using System.Runtime.Serialization;

namespace Castle.MicroKernel.Lifestyle.Pool
{
	// Token: 0x02000040 RID: 64
	[Serializable]
	public class PoolException : ApplicationException
	{
		// Token: 0x06000129 RID: 297 RVA: 0x00005C66 File Offset: 0x00004C66
		public PoolException(string message) : base(message)
		{
		}

		// Token: 0x0600012A RID: 298 RVA: 0x00005C6F File Offset: 0x00004C6F
		public PoolException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
