using System;
using System.Collections;
using Castle.Core.Interceptor;

namespace Castle.DynamicProxy
{
	// Token: 0x02000057 RID: 87
	[CLSCompliant(true)]
	public class ProxyGenerator
	{
		// Token: 0x060001FF RID: 511 RVA: 0x00009E60 File Offset: 0x00008E60
		public ProxyGenerator(IProxyBuilder builder)
		{
			this.proxyBuilder = builder;
		}

		// Token: 0x06000200 RID: 512 RVA: 0x00009E6F File Offset: 0x00008E6F
		public ProxyGenerator() : this(new DefaultProxyBuilder())
		{
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x06000201 RID: 513 RVA: 0x00009E7C File Offset: 0x00008E7C
		public IProxyBuilder ProxyBuilder
		{
			get
			{
				return this.proxyBuilder;
			}
		}

		// Token: 0x06000202 RID: 514 RVA: 0x00009E84 File Offset: 0x00008E84
		private void CheckNotGenericTypeDefinition(Type type, string argumentName)
		{
			if (type != null && type.IsGenericTypeDefinition)
			{
				throw new ArgumentException("You can't specify a generic type definition.", argumentName);
			}
		}

		// Token: 0x06000203 RID: 515 RVA: 0x00009EA0 File Offset: 0x00008EA0
		private void CheckNotGenericTypeDefinitions(IEnumerable types, string argumentName)
		{
			if (types != null)
			{
				foreach (object obj in types)
				{
					Type type = (Type)obj;
					this.CheckNotGenericTypeDefinition(type, argumentName);
				}
			}
		}

		// Token: 0x06000204 RID: 516 RVA: 0x00009EF8 File Offset: 0x00008EF8
		public T CreateInterfaceProxyWithTarget<T>(object target, params IInterceptor[] interceptors)
		{
			return (T)((object)this.CreateInterfaceProxyWithTarget(typeof(T), target, ProxyGenerationOptions.Default, interceptors));
		}

		// Token: 0x06000205 RID: 517 RVA: 0x00009F16 File Offset: 0x00008F16
		public T CreateInterfaceProxyWithTarget<T>(object target, ProxyGenerationOptions options, params IInterceptor[] interceptors)
		{
			return (T)((object)this.CreateInterfaceProxyWithTarget(typeof(T), target, options, interceptors));
		}

		// Token: 0x06000206 RID: 518 RVA: 0x00009F30 File Offset: 0x00008F30
		public object CreateInterfaceProxyWithTarget(Type theInterface, object target, params IInterceptor[] interceptors)
		{
			return this.CreateInterfaceProxyWithTarget(theInterface, target, ProxyGenerationOptions.Default, interceptors);
		}

		// Token: 0x06000207 RID: 519 RVA: 0x00009F40 File Offset: 0x00008F40
		public object CreateInterfaceProxyWithTarget(Type theInterface, object target, ProxyGenerationOptions options, params IInterceptor[] interceptors)
		{
			return this.CreateInterfaceProxyWithTarget(theInterface, null, target, options, interceptors);
		}

		// Token: 0x06000208 RID: 520 RVA: 0x00009F4E File Offset: 0x00008F4E
		public object CreateInterfaceProxyWithTarget(Type theInterface, Type[] interfaces, object target, params IInterceptor[] interceptors)
		{
			return this.CreateInterfaceProxyWithTarget(theInterface, interfaces, target, ProxyGenerationOptions.Default, interceptors);
		}

		// Token: 0x06000209 RID: 521 RVA: 0x00009F60 File Offset: 0x00008F60
		public object CreateInterfaceProxyWithTarget(Type theInterface, Type[] interfaces, object target, ProxyGenerationOptions options, params IInterceptor[] interceptors)
		{
			if (theInterface == null)
			{
				throw new ArgumentNullException("theInterface");
			}
			if (target == null)
			{
				throw new ArgumentNullException("target");
			}
			if (interceptors == null)
			{
				throw new ArgumentNullException("interceptors");
			}
			if (!theInterface.IsInterface)
			{
				throw new ArgumentException("Specified type is not an interface", "theInterface");
			}
			if (!theInterface.IsAssignableFrom(target.GetType()))
			{
				throw new ArgumentException("Target does not implement interface " + theInterface.FullName, "target");
			}
			this.CheckNotGenericTypeDefinition(theInterface, "theInterface");
			this.CheckNotGenericTypeDefinitions(interfaces, "interfaces");
			Type type = target.GetType();
			Type type2 = this.CreateInterfaceProxyTypeWithTarget(theInterface, interfaces, type, options);
			return Activator.CreateInstance(type2, new object[]
			{
				interceptors,
				target
			});
		}

		// Token: 0x0600020A RID: 522 RVA: 0x0000A01B File Offset: 0x0000901B
		public object CreateInterfaceProxyWithTargetInterface(Type theInterface, object target, params IInterceptor[] interceptors)
		{
			return this.CreateInterfaceProxyWithTargetInterface(theInterface, target, ProxyGenerationOptions.Default, interceptors);
		}

		// Token: 0x0600020B RID: 523 RVA: 0x0000A02C File Offset: 0x0000902C
		public object CreateInterfaceProxyWithTargetInterface(Type theInterface, object target, ProxyGenerationOptions options, params IInterceptor[] interceptors)
		{
			if (!theInterface.IsInstanceOfType(target))
			{
				throw new ArgumentException("targetType");
			}
			if (theInterface == null)
			{
				throw new ArgumentNullException("theInterface");
			}
			if (target == null)
			{
				throw new ArgumentNullException("target");
			}
			if (interceptors == null)
			{
				throw new ArgumentNullException("interceptors");
			}
			if (!theInterface.IsInterface)
			{
				throw new ArgumentException("Specified type is not an interface", "theInterface");
			}
			if (!theInterface.IsAssignableFrom(target.GetType()))
			{
				throw new ArgumentException("Target does not implement interface " + theInterface.FullName, "target");
			}
			this.CheckNotGenericTypeDefinition(theInterface, "theInterface");
			Type type = this.CreateInterfaceProxyTypeWithTargetInterface(theInterface, null, theInterface, options);
			return Activator.CreateInstance(type, new object[]
			{
				interceptors,
				target
			});
		}

		// Token: 0x0600020C RID: 524 RVA: 0x0000A0E7 File Offset: 0x000090E7
		public T CreateInterfaceProxyWithoutTarget<T>(IInterceptor interceptor)
		{
			return (T)((object)this.CreateInterfaceProxyWithoutTarget(typeof(T), interceptor));
		}

		// Token: 0x0600020D RID: 525 RVA: 0x0000A0FF File Offset: 0x000090FF
		public T CreateInterfaceProxyWithoutTarget<T>(params IInterceptor[] interceptors)
		{
			return (T)((object)this.CreateInterfaceProxyWithoutTarget(typeof(T), interceptors));
		}

		// Token: 0x0600020E RID: 526 RVA: 0x0000A118 File Offset: 0x00009118
		public object CreateInterfaceProxyWithoutTarget(Type theInterface, IInterceptor interceptor)
		{
			return this.CreateInterfaceProxyWithoutTarget(theInterface, new Type[0], ProxyGenerationOptions.Default, new IInterceptor[]
			{
				interceptor
			});
		}

		// Token: 0x0600020F RID: 527 RVA: 0x0000A143 File Offset: 0x00009143
		public object CreateInterfaceProxyWithoutTarget(Type theInterface, params IInterceptor[] interceptors)
		{
			return this.CreateInterfaceProxyWithoutTarget(theInterface, new Type[0], ProxyGenerationOptions.Default, interceptors);
		}

		// Token: 0x06000210 RID: 528 RVA: 0x0000A158 File Offset: 0x00009158
		public object CreateInterfaceProxyWithoutTarget(Type theInterface, Type[] interfaces, params IInterceptor[] interceptors)
		{
			return this.CreateInterfaceProxyWithoutTarget(theInterface, interfaces, ProxyGenerationOptions.Default, interceptors);
		}

		// Token: 0x06000211 RID: 529 RVA: 0x0000A168 File Offset: 0x00009168
		public object CreateInterfaceProxyWithoutTarget(Type theInterface, Type[] interfaces, ProxyGenerationOptions options, params IInterceptor[] interceptors)
		{
			if (theInterface == null)
			{
				throw new ArgumentNullException("theInterface");
			}
			if (interceptors == null)
			{
				throw new ArgumentNullException("interceptors");
			}
			if (!theInterface.IsInterface)
			{
				throw new ArgumentException("Specified type is not an interface", "theInterface");
			}
			this.CheckNotGenericTypeDefinition(theInterface, "theInterface");
			this.CheckNotGenericTypeDefinitions(interfaces, "interfaces");
			Type type = this.CreateInterfaceProxyTypeWithoutTarget(theInterface, interfaces, options);
			return Activator.CreateInstance(type, new object[]
			{
				interceptors,
				new object()
			});
		}

		// Token: 0x06000212 RID: 530 RVA: 0x0000A1E7 File Offset: 0x000091E7
		public T CreateClassProxy<T>(params IInterceptor[] interceptors)
		{
			return (T)((object)this.CreateClassProxy(typeof(T), ProxyGenerationOptions.Default, interceptors));
		}

		// Token: 0x06000213 RID: 531 RVA: 0x0000A204 File Offset: 0x00009204
		public object CreateClassProxy(Type targetType, params IInterceptor[] interceptors)
		{
			return this.CreateClassProxy(targetType, ProxyGenerationOptions.Default, interceptors);
		}

		// Token: 0x06000214 RID: 532 RVA: 0x0000A213 File Offset: 0x00009213
		public object CreateClassProxy(Type targetType, Type[] interfaces, params IInterceptor[] interceptors)
		{
			return this.CreateClassProxy(targetType, interfaces, ProxyGenerationOptions.Default, interceptors);
		}

		// Token: 0x06000215 RID: 533 RVA: 0x0000A223 File Offset: 0x00009223
		public object CreateClassProxy(Type targetType, IInterceptor[] interceptors, params object[] constructorArgs)
		{
			return this.CreateClassProxy(targetType, null, ProxyGenerationOptions.Default, constructorArgs, interceptors);
		}

		// Token: 0x06000216 RID: 534 RVA: 0x0000A234 File Offset: 0x00009234
		public object CreateClassProxy(Type targetType, ProxyGenerationOptions options, params IInterceptor[] interceptors)
		{
			return this.CreateClassProxy(targetType, null, options, interceptors);
		}

		// Token: 0x06000217 RID: 535 RVA: 0x0000A240 File Offset: 0x00009240
		public object CreateClassProxy(Type targetType, Type[] interfaces, ProxyGenerationOptions options, params IInterceptor[] interceptors)
		{
			return this.CreateClassProxy(targetType, interfaces, options, null, interceptors);
		}

		// Token: 0x06000218 RID: 536 RVA: 0x0000A250 File Offset: 0x00009250
		public object CreateClassProxy(Type targetType, Type[] interfaces, ProxyGenerationOptions options, object[] constructorArgs, params IInterceptor[] interceptors)
		{
			if (targetType == null)
			{
				throw new ArgumentNullException("targetType");
			}
			if (options == null)
			{
				throw new ArgumentNullException("options");
			}
			if (!targetType.IsClass)
			{
				throw new ArgumentException("'targetType' must be a class", "targetType");
			}
			this.CheckNotGenericTypeDefinition(targetType, "targetType");
			this.CheckNotGenericTypeDefinitions(interfaces, "interfaces");
			Type type = this.CreateClassProxyType(targetType, interfaces, options);
			object[] array;
			if (constructorArgs != null && constructorArgs.Length != 0)
			{
				array = new object[constructorArgs.Length + 1];
				array[0] = interceptors;
				Array.Copy(constructorArgs, 0, array, 1, constructorArgs.Length);
			}
			else
			{
				array = new object[]
				{
					interceptors
				};
			}
			return Activator.CreateInstance(type, array);
		}

		// Token: 0x06000219 RID: 537 RVA: 0x0000A2F3 File Offset: 0x000092F3
		protected Type CreateClassProxyType(Type baseClass, Type[] interfaces, ProxyGenerationOptions options)
		{
			return this.ProxyBuilder.CreateClassProxy(baseClass, interfaces, options);
		}

		// Token: 0x0600021A RID: 538 RVA: 0x0000A303 File Offset: 0x00009303
		protected Type CreateInterfaceProxyTypeWithTarget(Type theInterface, Type[] interfaces, Type targetType, ProxyGenerationOptions options)
		{
			return this.ProxyBuilder.CreateInterfaceProxyTypeWithTarget(theInterface, interfaces, targetType, options);
		}

		// Token: 0x0600021B RID: 539 RVA: 0x0000A315 File Offset: 0x00009315
		protected Type CreateInterfaceProxyTypeWithTargetInterface(Type theInterface, Type[] interfaces, Type targetType, ProxyGenerationOptions options)
		{
			return this.ProxyBuilder.CreateInterfaceProxyTypeWithTargetInterface(theInterface, options);
		}

		// Token: 0x0600021C RID: 540 RVA: 0x0000A325 File Offset: 0x00009325
		protected Type CreateInterfaceProxyTypeWithoutTarget(Type theInterface, Type[] interfaces, ProxyGenerationOptions options)
		{
			return this.ProxyBuilder.CreateInterfaceProxyTypeWithoutTarget(theInterface, interfaces, options);
		}

		// Token: 0x040000B3 RID: 179
		private readonly IProxyBuilder proxyBuilder;
	}
}
