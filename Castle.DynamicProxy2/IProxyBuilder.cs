using System;

namespace Castle.DynamicProxy
{
	// Token: 0x02000050 RID: 80
	public interface IProxyBuilder
	{
		// Token: 0x17000044 RID: 68
		// (get) Token: 0x060001C0 RID: 448
		ModuleScope ModuleScope { get; }

		// Token: 0x060001C1 RID: 449
		Type CreateClassProxy(Type theClass, ProxyGenerationOptions options);

		// Token: 0x060001C2 RID: 450
		Type CreateClassProxy(Type theClass, Type[] interfaces, ProxyGenerationOptions options);

		// Token: 0x060001C3 RID: 451
		Type CreateInterfaceProxyTypeWithTarget(Type theInterface, Type[] interfaces, Type targetType, ProxyGenerationOptions options);

		// Token: 0x060001C4 RID: 452
		Type CreateInterfaceProxyTypeWithoutTarget(Type theInterface, Type[] interfaces, ProxyGenerationOptions options);

		// Token: 0x060001C5 RID: 453
		Type CreateInterfaceProxyTypeWithTargetInterface(Type theInterface, ProxyGenerationOptions options);
	}
}
