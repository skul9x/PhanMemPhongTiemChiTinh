using System;
using System.Runtime.Serialization;

namespace Castle.MicroKernel
{
	// Token: 0x02000010 RID: 16
	[Serializable]
	public class ComponentNotFoundException : ApplicationException
	{
		// Token: 0x06000047 RID: 71 RVA: 0x00002D01 File Offset: 0x00001D01
		public ComponentNotFoundException(string name) : base(string.Format("No component for key {0} was found", name))
		{
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00002D14 File Offset: 0x00001D14
		public ComponentNotFoundException(Type service) : base(string.Format("No component for supporting the service {0} was found", service.FullName))
		{
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00002D2C File Offset: 0x00001D2C
		public ComponentNotFoundException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
