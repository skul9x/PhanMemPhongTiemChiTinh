using System;
using System.Runtime.Serialization;

namespace Castle.MicroKernel
{
	// Token: 0x02000011 RID: 17
	[Serializable]
	public class ComponentRegistrationException : ApplicationException
	{
		// Token: 0x0600004A RID: 74 RVA: 0x00002D36 File Offset: 0x00001D36
		public ComponentRegistrationException(string message) : base(message)
		{
		}

		// Token: 0x0600004B RID: 75 RVA: 0x00002D3F File Offset: 0x00001D3F
		public ComponentRegistrationException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
