using System;
using Microsoft.Practices.ObjectBuilder2;

namespace Microsoft.Practices.Unity.ObjectBuilder
{
	// Token: 0x02000028 RID: 40
	public class NamedTypeDependencyResolverPolicy : IDependencyResolverPolicy, IBuilderPolicy
	{
		// Token: 0x060000D6 RID: 214 RVA: 0x00003502 File Offset: 0x00002502
		public NamedTypeDependencyResolverPolicy(Type type, string name)
		{
			this.type = type;
			this.name = name;
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x00003518 File Offset: 0x00002518
		public object Resolve(IBuilderContext context)
		{
			Guard.ArgumentNotNull(context, "context");
			NamedTypeBuildKey namedTypeBuildKey = new NamedTypeBuildKey(this.type, this.name);
			IBuilderContext builderContext = context.CloneForNewBuild(namedTypeBuildKey, null);
			return builderContext.Strategies.ExecuteBuildUp(builderContext);
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x060000D8 RID: 216 RVA: 0x0000355D File Offset: 0x0000255D
		public Type Type
		{
			get
			{
				return this.type;
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x060000D9 RID: 217 RVA: 0x00003565 File Offset: 0x00002565
		public string Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x04000026 RID: 38
		private Type type;

		// Token: 0x04000027 RID: 39
		private string name;
	}
}
