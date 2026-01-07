using System;

namespace Microsoft.Practices.ObjectBuilder2
{
	// Token: 0x02000038 RID: 56
	public interface IBuildKey
	{
		// Token: 0x17000035 RID: 53
		// (get) Token: 0x060000E6 RID: 230
		Type Type { get; }

		// Token: 0x060000E7 RID: 231
		object ReplaceType(Type newType);
	}
}
