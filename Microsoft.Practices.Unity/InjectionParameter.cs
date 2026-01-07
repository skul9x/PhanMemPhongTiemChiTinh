using System;
using Microsoft.Practices.ObjectBuilder2;
using Microsoft.Practices.Unity.ObjectBuilder;
using Microsoft.Practices.Unity.Utility;

namespace Microsoft.Practices.Unity
{
	// Token: 0x02000015 RID: 21
	public class InjectionParameter : TypedInjectionValue
	{
		// Token: 0x06000066 RID: 102 RVA: 0x00002CFF File Offset: 0x00001CFF
		public InjectionParameter(object parameterValue) : base(parameterValue.GetType())
		{
			Microsoft.Practices.Unity.Utility.Guard.ArgumentNotNull(parameterValue, "parameterValue");
			this.parameterValue = parameterValue;
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00002D1F File Offset: 0x00001D1F
		public InjectionParameter(Type parameterType, object parameterValue) : base(parameterType)
		{
			this.parameterValue = parameterValue;
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00002D2F File Offset: 0x00001D2F
		public override IDependencyResolverPolicy GetResolverPolicy(Type typeToBuild)
		{
			return new LiteralValueDependencyResolverPolicy(this.parameterValue);
		}

		// Token: 0x04000017 RID: 23
		private readonly object parameterValue;
	}
}
