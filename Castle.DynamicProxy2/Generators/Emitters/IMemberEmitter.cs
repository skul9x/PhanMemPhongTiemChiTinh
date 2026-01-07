using System;
using System.Reflection;

namespace Castle.DynamicProxy.Generators.Emitters
{
	// Token: 0x0200002A RID: 42
	public interface IMemberEmitter
	{
		// Token: 0x17000012 RID: 18
		// (get) Token: 0x060000AF RID: 175
		MemberInfo Member { get; }

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x060000B0 RID: 176
		Type ReturnType { get; }

		// Token: 0x060000B1 RID: 177
		void Generate();

		// Token: 0x060000B2 RID: 178
		void EnsureValidCodeBlock();
	}
}
