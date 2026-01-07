using System;
using System.Collections;
using Castle.DynamicProxy.Generators;

namespace Castle.DynamicProxy
{
	// Token: 0x02000051 RID: 81
	public class DefaultProxyBuilder : IProxyBuilder
	{
		// Token: 0x060001C6 RID: 454 RVA: 0x000092E5 File Offset: 0x000082E5
		public DefaultProxyBuilder() : this(new ModuleScope())
		{
		}

		// Token: 0x060001C7 RID: 455 RVA: 0x000092F2 File Offset: 0x000082F2
		protected DefaultProxyBuilder(ModuleScope scope)
		{
			this.scope = scope;
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x060001C8 RID: 456 RVA: 0x00009301 File Offset: 0x00008301
		public ModuleScope ModuleScope
		{
			get
			{
				return this.scope;
			}
		}

		// Token: 0x060001C9 RID: 457 RVA: 0x0000930C File Offset: 0x0000830C
		public virtual Type CreateClassProxy(Type theClass, ProxyGenerationOptions options)
		{
			this.AssertValidType(theClass);
			ClassProxyGenerator classProxyGenerator = new ClassProxyGenerator(this.scope, theClass);
			return classProxyGenerator.GenerateCode(null, options);
		}

		// Token: 0x060001CA RID: 458 RVA: 0x00009338 File Offset: 0x00008338
		public Type CreateClassProxy(Type theClass, Type[] interfaces, ProxyGenerationOptions options)
		{
			this.AssertValidType(theClass);
			this.AssertValidTypes(interfaces);
			ClassProxyGenerator classProxyGenerator = new ClassProxyGenerator(this.scope, theClass);
			return classProxyGenerator.GenerateCode(interfaces, options);
		}

		// Token: 0x060001CB RID: 459 RVA: 0x00009368 File Offset: 0x00008368
		public Type CreateInterfaceProxyTypeWithoutTarget(Type theInterface, Type[] interfaces, ProxyGenerationOptions options)
		{
			this.AssertValidType(theInterface);
			this.AssertValidTypes(interfaces);
			InterfaceProxyWithoutTargetGenerator interfaceProxyWithoutTargetGenerator = new InterfaceProxyWithoutTargetGenerator(this.scope, theInterface);
			return interfaceProxyWithoutTargetGenerator.GenerateCode(typeof(object), interfaces, options);
		}

		// Token: 0x060001CC RID: 460 RVA: 0x000093A4 File Offset: 0x000083A4
		public Type CreateInterfaceProxyTypeWithTarget(Type theInterface, Type[] interfaces, Type targetType, ProxyGenerationOptions options)
		{
			this.AssertValidType(theInterface);
			this.AssertValidTypes(interfaces);
			InterfaceProxyWithTargetGenerator interfaceProxyWithTargetGenerator = new InterfaceProxyWithTargetGenerator(this.scope, theInterface);
			return interfaceProxyWithTargetGenerator.GenerateCode(targetType, interfaces, options);
		}

		// Token: 0x060001CD RID: 461 RVA: 0x000093D8 File Offset: 0x000083D8
		public Type CreateInterfaceProxyTypeWithTargetInterface(Type theInterface, ProxyGenerationOptions options)
		{
			this.AssertValidType(theInterface);
			InterfaceProxyWithTargetInterfaceGenerator interfaceProxyWithTargetInterfaceGenerator = new InterfaceProxyWithTargetInterfaceGenerator(this.scope, theInterface);
			return interfaceProxyWithTargetInterfaceGenerator.GenerateCode(theInterface, null, options);
		}

		// Token: 0x060001CE RID: 462 RVA: 0x00009404 File Offset: 0x00008404
		private void AssertValidType(Type target)
		{
			bool flag = target.IsNested && (target.IsNestedAssembly || target.IsNestedFamORAssem);
			bool flag2 = ((!target.IsVisible && !target.IsNested) || flag) && InternalsHelper.IsInternalToDynamicProxy(target.Assembly);
			if (!target.IsPublic && !target.IsNestedPublic && !flag2)
			{
				throw new GeneratorException("Type is not public, so a proxy cannot be generated. Type: " + target.FullName);
			}
			if (target.IsGenericTypeDefinition)
			{
				throw new GeneratorException("Type is a generic tyspe definition, so a proxy cannot be generated. Type: " + target.FullName);
			}
		}

		// Token: 0x060001CF RID: 463 RVA: 0x000094A0 File Offset: 0x000084A0
		private void AssertValidTypes(IEnumerable targetTypes)
		{
			if (targetTypes != null)
			{
				foreach (object obj in targetTypes)
				{
					Type target = (Type)obj;
					this.AssertValidType(target);
				}
			}
		}

		// Token: 0x0400009D RID: 157
		private readonly ModuleScope scope;
	}
}
