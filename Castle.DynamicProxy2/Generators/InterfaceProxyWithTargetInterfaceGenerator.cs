using System;
using System.Reflection;
using Castle.DynamicProxy.Generators.Emitters;

namespace Castle.DynamicProxy.Generators
{
	// Token: 0x02000048 RID: 72
	public class InterfaceProxyWithTargetInterfaceGenerator : InterfaceProxyWithTargetGenerator
	{
		// Token: 0x06000183 RID: 387 RVA: 0x000089F6 File Offset: 0x000079F6
		public InterfaceProxyWithTargetInterfaceGenerator(ModuleScope scope, Type theInterface) : base(scope, theInterface)
		{
		}

		// Token: 0x06000184 RID: 388 RVA: 0x00008A00 File Offset: 0x00007A00
		protected override void CreateInvocationForMethod(ClassEmitter emitter, MethodInfo method, Type proxyTargetType)
		{
			MethodInfo methodInfo = InterfaceProxyWithTargetGenerator.FindMethodOnTargetType(method, proxyTargetType);
			this.method2methodOnTarget[method] = methodInfo;
			this.method2Invocation[method] = base.BuildInvocationNestedType(emitter, proxyTargetType, proxyTargetType, method, methodInfo, ConstructorVersion.WithTargetMethod, true);
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000185 RID: 389 RVA: 0x00008A3B File Offset: 0x00007A3B
		protected override InterfaceGeneratorType GeneratorType
		{
			get
			{
				return InterfaceGeneratorType.WithTargetInterface;
			}
		}
	}
}
