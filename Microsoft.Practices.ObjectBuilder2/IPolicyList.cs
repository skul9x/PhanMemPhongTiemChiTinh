using System;

namespace Microsoft.Practices.ObjectBuilder2
{
	// Token: 0x02000035 RID: 53
	public interface IPolicyList
	{
		// Token: 0x060000D3 RID: 211
		void Clear<TPolicyInterface>(object buildKey);

		// Token: 0x060000D4 RID: 212
		void Clear(Type policyInterface, object buildKey);

		// Token: 0x060000D5 RID: 213
		void ClearAll();

		// Token: 0x060000D6 RID: 214
		void ClearDefault<TPolicyInterface>();

		// Token: 0x060000D7 RID: 215
		void ClearDefault(Type policyInterface);

		// Token: 0x060000D8 RID: 216
		TPolicyInterface Get<TPolicyInterface>(object buildKey) where TPolicyInterface : IBuilderPolicy;

		// Token: 0x060000D9 RID: 217
		IBuilderPolicy Get(Type policyInterface, object buildKey);

		// Token: 0x060000DA RID: 218
		TPolicyInterface Get<TPolicyInterface>(object buildKey, bool localOnly) where TPolicyInterface : IBuilderPolicy;

		// Token: 0x060000DB RID: 219
		IBuilderPolicy Get(Type policyInterface, object buildKey, bool localOnly);

		// Token: 0x060000DC RID: 220
		TPolicyInterface GetNoDefault<TPolicyInterface>(object buildKey, bool localOnly) where TPolicyInterface : IBuilderPolicy;

		// Token: 0x060000DD RID: 221
		IBuilderPolicy GetNoDefault(Type policyInterface, object buildKey, bool localOnly);

		// Token: 0x060000DE RID: 222
		void Set<TPolicyInterface>(TPolicyInterface policy, object buildKey) where TPolicyInterface : IBuilderPolicy;

		// Token: 0x060000DF RID: 223
		void Set(Type policyInterface, IBuilderPolicy policy, object buildKey);

		// Token: 0x060000E0 RID: 224
		void SetDefault<TPolicyInterface>(TPolicyInterface policy) where TPolicyInterface : IBuilderPolicy;

		// Token: 0x060000E1 RID: 225
		void SetDefault(Type policyInterface, IBuilderPolicy policy);
	}
}
