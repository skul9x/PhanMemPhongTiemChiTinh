using System;
using System.Runtime.Serialization;

namespace Castle.MicroKernel.SubSystems.Conversion
{
	// Token: 0x0200007A RID: 122
	[Serializable]
	public class ConverterException : ApplicationException
	{
		// Token: 0x0600023E RID: 574 RVA: 0x00008E5F File Offset: 0x00007E5F
		public ConverterException(string message) : base(message)
		{
		}

		// Token: 0x0600023F RID: 575 RVA: 0x00008E68 File Offset: 0x00007E68
		public ConverterException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x06000240 RID: 576 RVA: 0x00008E72 File Offset: 0x00007E72
		public ConverterException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
