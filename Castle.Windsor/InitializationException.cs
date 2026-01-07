using System;
using System.Runtime.Serialization;

namespace Castle.Windsor
{
	// Token: 0x0200002B RID: 43
	[Serializable]
	public class InitializationException : Exception
	{
		// Token: 0x06000119 RID: 281 RVA: 0x00004E6F File Offset: 0x00003E6F
		public InitializationException()
		{
		}

		// Token: 0x0600011A RID: 282 RVA: 0x00004E77 File Offset: 0x00003E77
		public InitializationException(string message) : base(message)
		{
		}

		// Token: 0x0600011B RID: 283 RVA: 0x00004E80 File Offset: 0x00003E80
		public InitializationException(Exception innerException) : base("The initialization of the container threw an exception", innerException)
		{
		}

		// Token: 0x0600011C RID: 284 RVA: 0x00004E8E File Offset: 0x00003E8E
		public InitializationException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
