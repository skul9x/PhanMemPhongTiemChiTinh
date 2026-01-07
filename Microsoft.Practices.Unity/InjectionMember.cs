using System;
using Microsoft.Practices.ObjectBuilder2;

namespace Microsoft.Practices.Unity
{
	// Token: 0x02000011 RID: 17
	public abstract class InjectionMember
	{
		// Token: 0x0600004C RID: 76 RVA: 0x000028EA File Offset: 0x000018EA
		public void AddPolicies(Type typeToCreate, IPolicyList policies)
		{
			this.AddPolicies(typeToCreate, null, policies);
		}

		// Token: 0x0600004D RID: 77
		public abstract void AddPolicies(Type typeToCreate, string name, IPolicyList policies);
	}
}
