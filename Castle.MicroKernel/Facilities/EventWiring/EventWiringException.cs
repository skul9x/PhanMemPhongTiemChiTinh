using System;
using System.Runtime.Serialization;
using Castle.MicroKernel.Facilities;

namespace Castle.Facilities.EventWiring
{
	// Token: 0x02000014 RID: 20
	[Serializable]
	public class EventWiringException : FacilityException
	{
		// Token: 0x06000052 RID: 82 RVA: 0x00002D83 File Offset: 0x00001D83
		public EventWiringException(string message) : base(message)
		{
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00002D8C File Offset: 0x00001D8C
		public EventWiringException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x06000054 RID: 84 RVA: 0x00002D96 File Offset: 0x00001D96
		public EventWiringException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
