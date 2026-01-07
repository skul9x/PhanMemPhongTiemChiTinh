using System;
using System.Runtime.Serialization;

namespace Castle.MicroKernel.Facilities
{
	// Token: 0x02000013 RID: 19
	[Serializable]
	public class FacilityException : ApplicationException
	{
		// Token: 0x0600004F RID: 79 RVA: 0x00002D66 File Offset: 0x00001D66
		public FacilityException(string message) : base(message)
		{
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00002D6F File Offset: 0x00001D6F
		public FacilityException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00002D79 File Offset: 0x00001D79
		public FacilityException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
