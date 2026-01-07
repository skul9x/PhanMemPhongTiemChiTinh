using System;
using Microsoft.Practices.ObjectBuilder2;
using Microsoft.Practices.Unity.ObjectBuilder;

namespace Microsoft.Practices.Unity
{
	// Token: 0x02000005 RID: 5
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter, AllowMultiple = false, Inherited = true)]
	public sealed class DependencyAttribute : DependencyResolutionAttribute
	{
		// Token: 0x06000005 RID: 5 RVA: 0x000020E8 File Offset: 0x000010E8
		public DependencyAttribute() : this(null)
		{
		}

		// Token: 0x06000006 RID: 6 RVA: 0x000020F1 File Offset: 0x000010F1
		public DependencyAttribute(string name)
		{
			this.name = name;
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000007 RID: 7 RVA: 0x00002100 File Offset: 0x00001100
		public string Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x06000008 RID: 8 RVA: 0x00002108 File Offset: 0x00001108
		public override IDependencyResolverPolicy CreateResolver(Type typeToResolve)
		{
			return new NamedTypeDependencyResolverPolicy(typeToResolve, this.name);
		}

		// Token: 0x04000001 RID: 1
		private readonly string name;
	}
}
