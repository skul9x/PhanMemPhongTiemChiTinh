using System;

namespace System.Web.ModelBinding
{
	// Token: 0x0200063F RID: 1599
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Interface, AllowMultiple = false, Inherited = true)]
	public sealed class ExtensibleModelBinderAttribute : Attribute
	{
		// Token: 0x06004F29 RID: 20265 RVA: 0x00112ECC File Offset: 0x001110CC
		public ExtensibleModelBinderAttribute(Type binderType)
		{
			this.BinderType = binderType;
		}

		// Token: 0x170016DC RID: 5852
		// (get) Token: 0x06004F2A RID: 20266 RVA: 0x00112EDB File Offset: 0x001110DB
		// (set) Token: 0x06004F2B RID: 20267 RVA: 0x00112EE3 File Offset: 0x001110E3
		public Type BinderType { get; private set; }

		// Token: 0x170016DD RID: 5853
		// (get) Token: 0x06004F2C RID: 20268 RVA: 0x00112EEC File Offset: 0x001110EC
		// (set) Token: 0x06004F2D RID: 20269 RVA: 0x00112EF4 File Offset: 0x001110F4
		public bool SuppressPrefixCheck { get; set; }
	}
}
