using System;
using System.Runtime.Serialization;

namespace Castle.MicroKernel.ComponentActivator
{
	// Token: 0x02000004 RID: 4
	[Serializable]
	public class ComponentActivatorException : ApplicationException
	{
		// Token: 0x0600000C RID: 12 RVA: 0x0000215B File Offset: 0x0000115B
		public ComponentActivatorException(string message) : base(message)
		{
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00002164 File Offset: 0x00001164
		public ComponentActivatorException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x0600000E RID: 14 RVA: 0x0000216E File Offset: 0x0000116E
		public ComponentActivatorException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
