using System;
using System.Runtime.Serialization;

namespace Microsoft.Practices.ObjectBuilder2
{
	// Token: 0x0200004F RID: 79
	[Serializable]
	public class IllegalInjectionMethodException : Exception
	{
		// Token: 0x0600017F RID: 383 RVA: 0x0000547B File Offset: 0x0000447B
		public IllegalInjectionMethodException()
		{
		}

		// Token: 0x06000180 RID: 384 RVA: 0x00005483 File Offset: 0x00004483
		public IllegalInjectionMethodException(string message) : base(message)
		{
		}

		// Token: 0x06000181 RID: 385 RVA: 0x0000548C File Offset: 0x0000448C
		public IllegalInjectionMethodException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x06000182 RID: 386 RVA: 0x00005496 File Offset: 0x00004496
		protected IllegalInjectionMethodException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
