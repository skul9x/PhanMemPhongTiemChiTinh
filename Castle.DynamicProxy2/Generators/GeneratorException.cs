using System;
using System.Runtime.Serialization;

namespace Castle.DynamicProxy.Generators
{
	// Token: 0x02000044 RID: 68
	[Serializable]
	public class GeneratorException : Exception
	{
		// Token: 0x06000173 RID: 371 RVA: 0x00007D52 File Offset: 0x00006D52
		public GeneratorException(string message) : base(message)
		{
		}

		// Token: 0x06000174 RID: 372 RVA: 0x00007D5B File Offset: 0x00006D5B
		public GeneratorException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x06000175 RID: 373 RVA: 0x00007D65 File Offset: 0x00006D65
		public GeneratorException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
