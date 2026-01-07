using System;
using System.Runtime.Serialization;

namespace Castle.MicroKernel.Resolvers
{
	// Token: 0x02000063 RID: 99
	[Serializable]
	public class DependencyResolverException : ApplicationException
	{
		// Token: 0x060001CE RID: 462 RVA: 0x00007B54 File Offset: 0x00006B54
		public DependencyResolverException(string message) : base(message)
		{
		}

		// Token: 0x060001CF RID: 463 RVA: 0x00007B5D File Offset: 0x00006B5D
		public DependencyResolverException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
