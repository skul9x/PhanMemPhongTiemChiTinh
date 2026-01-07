using System;
using System.Reflection;
using Castle.DynamicProxy.Generators.Emitters;

namespace Castle.DynamicProxy.Generators
{
	// Token: 0x02000046 RID: 70
	public class InterfaceProxyWithoutTargetGenerator : InterfaceProxyWithTargetGenerator
	{
		// Token: 0x06000180 RID: 384 RVA: 0x000089AF File Offset: 0x000079AF
		public InterfaceProxyWithoutTargetGenerator(ModuleScope scope, Type theInterface) : base(scope, theInterface)
		{
		}

		// Token: 0x06000181 RID: 385 RVA: 0x000089BC File Offset: 0x000079BC
		protected override void CreateInvocationForMethod(ClassEmitter emitter, MethodInfo method, Type proxyTargetType)
		{
			this.method2methodOnTarget[method] = method;
			this.method2Invocation[method] = base.BuildInvocationNestedType(emitter, this.targetType, proxyTargetType, method, null, ConstructorVersion.WithTargetMethod);
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000182 RID: 386 RVA: 0x000089F3 File Offset: 0x000079F3
		protected override InterfaceGeneratorType GeneratorType
		{
			get
			{
				return InterfaceGeneratorType.WithoutTarget;
			}
		}
	}
}
