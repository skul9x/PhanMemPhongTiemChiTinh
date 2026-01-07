using System;

namespace Castle.DynamicProxy
{
	// Token: 0x02000055 RID: 85
	public class PersistentProxyBuilder : DefaultProxyBuilder
	{
		// Token: 0x060001EA RID: 490 RVA: 0x00009AC0 File Offset: 0x00008AC0
		public PersistentProxyBuilder() : base(new ModuleScope(true))
		{
		}
	}
}
