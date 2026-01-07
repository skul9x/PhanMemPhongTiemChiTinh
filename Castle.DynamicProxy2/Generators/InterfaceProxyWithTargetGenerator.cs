using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.Serialization;
using System.Threading;
using System.Xml.Serialization;
using Castle.Core.Interceptor;
using Castle.DynamicProxy.Generators.Emitters;
using Castle.DynamicProxy.Generators.Emitters.CodeBuilders;
using Castle.DynamicProxy.Generators.Emitters.SimpleAST;

namespace Castle.DynamicProxy.Generators
{
	// Token: 0x02000045 RID: 69
	public class InterfaceProxyWithTargetGenerator : BaseProxyGenerator
	{
		// Token: 0x06000176 RID: 374 RVA: 0x00007D6F File Offset: 0x00006D6F
		public InterfaceProxyWithTargetGenerator(ModuleScope scope, Type theInterface) : base(scope, theInterface)
		{
			base.CheckNotGenericTypeDefinition(theInterface, "theInterface");
		}

		// Token: 0x06000177 RID: 375 RVA: 0x00007D9C File Offset: 0x00006D9C
		public Type GenerateCode(Type proxyTargetType, Type[] interfaces, ProxyGenerationOptions options)
		{
			base.CheckNotGenericTypeDefinition(proxyTargetType, "proxyTargetType");
			base.CheckNotGenericTypeDefinitions(interfaces, "interfaces");
			ReaderWriterLock rwlock = base.Scope.RWLock;
			rwlock.AcquireReaderLock(-1);
			CacheKey key = new CacheKey(proxyTargetType, this.targetType, interfaces, options);
			Type fromCache = base.GetFromCache(key);
			if (fromCache != null)
			{
				rwlock.ReleaseReaderLock();
				return fromCache;
			}
			rwlock.UpgradeToWriterLock(-1);
			Type type2;
			try
			{
				fromCache = base.GetFromCache(key);
				if (fromCache != null)
				{
					return fromCache;
				}
				string typeName = this.targetType.Name + "Proxy" + Guid.NewGuid().ToString("N");
				ArrayList arrayList = new ArrayList();
				arrayList.Add(this.targetType);
				if (interfaces != null)
				{
					arrayList.AddRange(interfaces);
				}
				if (!arrayList.Contains(typeof(ISerializable)))
				{
					arrayList.Add(typeof(ISerializable));
				}
				base.AddDefaultInterfaces(arrayList);
				Type baseTypeForInterfaceProxy = options.BaseTypeForInterfaceProxy;
				ClassEmitter classEmitter = this.BuildClassEmitter(typeName, baseTypeForInterfaceProxy, arrayList);
				base.SetGenerationOptions(options, classEmitter);
				classEmitter.DefineCustomAttribute(new XmlIncludeAttribute(this.targetType));
				classEmitter.DefineCustomAttribute(new SerializableAttribute());
				base.ReplicateNonInheritableAttributes(this.targetType, classEmitter);
				FieldReference fieldReference = classEmitter.CreateField("__interceptors", typeof(IInterceptor[]));
				this.targetField = classEmitter.CreateField("__target", proxyTargetType);
				classEmitter.DefineCustomAttributeFor(fieldReference, new XmlIgnoreAttribute());
				classEmitter.DefineCustomAttributeFor(this.targetField, new XmlIgnoreAttribute());
				base.ImplementProxyTargetAccessor(this.targetType, classEmitter, fieldReference);
				PropertyToGenerate[] array2;
				EventToGenerate[] array3;
				MethodInfo[] array = base.CollectMethodsAndProperties(classEmitter, this.targetType, out array2, out array3);
				if (interfaces != null && interfaces.Length != 0)
				{
					ArrayList arrayList2 = new ArrayList(interfaces);
					foreach (Type type in interfaces)
					{
						if (type.IsAssignableFrom(proxyTargetType))
						{
							PropertyToGenerate[] array6;
							EventToGenerate[] array7;
							MethodInfo[] array5 = base.CollectMethodsAndProperties(classEmitter, type, out array6, out array7);
							PropertyToGenerate[] array8 = new PropertyToGenerate[array6.Length + array2.Length];
							MethodInfo[] array9 = new MethodInfo[array5.Length + array.Length];
							EventToGenerate[] array10 = new EventToGenerate[array3.Length + array7.Length];
							Array.Copy(array, array9, array.Length);
							Array.Copy(array5, 0, array9, array.Length, array5.Length);
							Array.Copy(array2, array8, array2.Length);
							Array.Copy(array6, 0, array8, array2.Length, array6.Length);
							Array.Copy(array3, array10, array3.Length);
							Array.Copy(array7, 0, array10, array3.Length, array7.Length);
							array = array9;
							array2 = array8;
							array3 = array10;
							arrayList2.Remove(type);
						}
					}
					interfaces = (Type[])arrayList2.ToArray(typeof(Type));
				}
				options.Hook.MethodsInspected();
				ConstructorEmitter constructorEmitter = base.GenerateStaticConstructor(classEmitter);
				if (!proxyTargetType.IsInterface)
				{
					base.CacheMethodTokens(classEmitter, MethodFinder.GetAllInstanceMethods(proxyTargetType, BindingFlags.Instance | BindingFlags.Public), constructorEmitter);
				}
				base.CreateInitializeCacheMethodBody(proxyTargetType, array, classEmitter, constructorEmitter);
				base.GenerateConstructors(classEmitter, baseTypeForInterfaceProxy, new FieldReference[]
				{
					fieldReference,
					this.targetField
				});
				if (interfaces != null && interfaces.Length != 0)
				{
					foreach (Type @interface in interfaces)
					{
						base.ImplementBlankInterface(this.targetType, @interface, classEmitter, fieldReference, constructorEmitter);
					}
				}
				foreach (MethodInfo method in array)
				{
					this.CreateInvocationForMethod(classEmitter, method, proxyTargetType);
				}
				Dictionary<MethodInfo, MethodEmitter> dictionary = new Dictionary<MethodInfo, MethodEmitter>();
				foreach (MethodInfo methodInfo in array)
				{
					if ((!methodInfo.IsSpecialName || (!methodInfo.Name.StartsWith("get_") && !methodInfo.Name.StartsWith("set_") && !methodInfo.Name.StartsWith("add_") && !methodInfo.Name.StartsWith("remove_"))) && !this.methodsToSkip.Contains(methodInfo))
					{
						NestedClassEmitter invocationImpl = (NestedClassEmitter)this.method2Invocation[methodInfo];
						MethodEmitter methodEmitter = base.CreateProxiedMethod(this.targetType, methodInfo, classEmitter, invocationImpl, fieldReference, this.targetField, ConstructorVersion.WithTargetMethod, (MethodInfo)this.method2methodOnTarget[methodInfo]);
						base.ReplicateNonInheritableAttributes(methodInfo, methodEmitter);
						dictionary[methodInfo] = methodEmitter;
						methodInfo.GetParameters();
					}
				}
				foreach (PropertyToGenerate propertyToGenerate in array2)
				{
					if (propertyToGenerate.CanRead)
					{
						NestedClassEmitter invocationImpl2 = (NestedClassEmitter)this.method2Invocation[propertyToGenerate.GetMethod];
						MethodAttributes attrs = base.ObtainMethodAttributes(propertyToGenerate.GetMethod);
						MethodEmitter methodEmitter2 = propertyToGenerate.Emitter.CreateGetMethod(attrs, new Type[0]);
						base.ImplementProxiedMethod(this.targetType, methodEmitter2, propertyToGenerate.GetMethod, classEmitter, invocationImpl2, fieldReference, this.targetField, ConstructorVersion.WithTargetMethod, (MethodInfo)this.method2methodOnTarget[propertyToGenerate.GetMethod]);
						base.ReplicateNonInheritableAttributes(propertyToGenerate.GetMethod, methodEmitter2);
					}
					if (propertyToGenerate.CanWrite)
					{
						NestedClassEmitter invocationImpl3 = (NestedClassEmitter)this.method2Invocation[propertyToGenerate.SetMethod];
						MethodAttributes attrs2 = base.ObtainMethodAttributes(propertyToGenerate.SetMethod);
						MethodEmitter methodEmitter3 = propertyToGenerate.Emitter.CreateSetMethod(attrs2, new Type[0]);
						base.ImplementProxiedMethod(this.targetType, methodEmitter3, propertyToGenerate.SetMethod, classEmitter, invocationImpl3, fieldReference, this.targetField, ConstructorVersion.WithTargetMethod, (MethodInfo)this.method2methodOnTarget[propertyToGenerate.SetMethod]);
						base.ReplicateNonInheritableAttributes(propertyToGenerate.SetMethod, methodEmitter3);
					}
				}
				foreach (EventToGenerate eventToGenerate in array3)
				{
					NestedClassEmitter invocationImpl4 = (NestedClassEmitter)this.method2Invocation[eventToGenerate.AddMethod];
					MethodAttributes atts = base.ObtainMethodAttributes(eventToGenerate.AddMethod);
					MethodEmitter methodEmitter4 = eventToGenerate.Emitter.CreateAddMethod(atts);
					base.ImplementProxiedMethod(this.targetType, methodEmitter4, eventToGenerate.AddMethod, classEmitter, invocationImpl4, fieldReference, this.targetField, ConstructorVersion.WithTargetMethod, (MethodInfo)this.method2methodOnTarget[eventToGenerate.AddMethod]);
					base.ReplicateNonInheritableAttributes(eventToGenerate.AddMethod, methodEmitter4);
					NestedClassEmitter invocationImpl5 = (NestedClassEmitter)this.method2Invocation[eventToGenerate.RemoveMethod];
					MethodAttributes atts2 = base.ObtainMethodAttributes(eventToGenerate.RemoveMethod);
					MethodEmitter methodEmitter5 = eventToGenerate.Emitter.CreateRemoveMethod(atts2);
					base.ImplementProxiedMethod(this.targetType, methodEmitter5, eventToGenerate.RemoveMethod, classEmitter, invocationImpl5, fieldReference, this.targetField, ConstructorVersion.WithTargetMethod, (MethodInfo)this.method2methodOnTarget[eventToGenerate.RemoveMethod]);
					base.ReplicateNonInheritableAttributes(eventToGenerate.RemoveMethod, methodEmitter5);
				}
				this.ImplementGetObjectData(classEmitter, fieldReference, interfaces);
				base.CompleteInitCacheMethod(constructorEmitter.CodeBuilder);
				type2 = classEmitter.BuildType();
				base.InitializeStaticFields(type2);
				base.AddToCache(key, type2);
			}
			finally
			{
				rwlock.ReleaseWriterLock();
			}
			base.Scope.SaveAssembly();
			return type2;
		}

		// Token: 0x06000178 RID: 376 RVA: 0x000084E0 File Offset: 0x000074E0
		protected virtual void CreateInvocationForMethod(ClassEmitter emitter, MethodInfo method, Type proxyTargetType)
		{
			MethodInfo methodInfo = InterfaceProxyWithTargetGenerator.FindMethodOnTargetType(method, proxyTargetType);
			this.method2methodOnTarget[method] = methodInfo;
			this.method2Invocation[method] = base.BuildInvocationNestedType(emitter, proxyTargetType, proxyTargetType, method, methodInfo, ConstructorVersion.WithTargetMethod);
		}

		// Token: 0x06000179 RID: 377 RVA: 0x0000855C File Offset: 0x0000755C
		protected static MethodInfo FindMethodOnTargetType(MethodInfo methodOnInterface, Type proxyTargetType)
		{
			MemberInfo[] array = proxyTargetType.FindMembers(MemberTypes.Method, BindingFlags.Instance | BindingFlags.Public, delegate(MemberInfo mi, object criteria)
			{
				if (mi.Name != criteria.ToString())
				{
					return false;
				}
				MethodInfo methodInfo2 = (MethodInfo)mi;
				return InterfaceProxyWithTargetGenerator.IsEquivalentMethod(methodInfo2, methodOnInterface);
			}, methodOnInterface.Name);
			if (array.Length == 0)
			{
				MethodInfo[] allInstanceMethods = MethodFinder.GetAllInstanceMethods(proxyTargetType, BindingFlags.Instance | BindingFlags.NonPublic);
				foreach (MethodInfo methodInfo in allInstanceMethods)
				{
					if (methodInfo.IsFinal && methodInfo.IsVirtual && methodInfo.IsHideBySig && InterfaceProxyWithTargetGenerator.IsEquivalentMethod(methodInfo, methodOnInterface))
					{
						throw new GeneratorException(string.Format("DynamicProxy cannot create an interface (with target) proxy for '{0}' as the target '{1}' has an explicit implementation of one of the methods exposed by the interface. The runtime prevents use from invoking the private method on the target. Method {2}", methodOnInterface.DeclaringType.Name, methodInfo.DeclaringType.Name, methodInfo.Name));
					}
				}
			}
			if (array.Length > 1)
			{
				throw new GeneratorException("Found more than one method on target " + proxyTargetType.FullName + " matching " + methodOnInterface.Name);
			}
			if (array.Length == 0)
			{
				throw new GeneratorException("Could not find a matching method on " + proxyTargetType.FullName + ". Method " + methodOnInterface.Name);
			}
			return (MethodInfo)array[0];
		}

		// Token: 0x0600017A RID: 378 RVA: 0x00008678 File Offset: 0x00007678
		public static bool IsTypeEquivalent(Type sourceType, Type targetType)
		{
			if (sourceType.IsGenericParameter)
			{
				if (sourceType.Name != targetType.Name)
				{
					return false;
				}
			}
			else
			{
				if (sourceType.IsGenericType != targetType.IsGenericType)
				{
					return false;
				}
				if (sourceType.IsArray != targetType.IsArray)
				{
					return false;
				}
				if (sourceType.IsGenericType)
				{
					if (sourceType.GetGenericTypeDefinition() != targetType.GetGenericTypeDefinition())
					{
						return false;
					}
					Type[] genericArguments = sourceType.GetGenericArguments();
					Type[] genericArguments2 = targetType.GetGenericArguments();
					for (int i = 0; i < genericArguments.Length; i++)
					{
						if (!InterfaceProxyWithTargetGenerator.IsTypeEquivalent(genericArguments[i], genericArguments2[i]))
						{
							return false;
						}
					}
				}
				else if (sourceType.IsArray)
				{
					Type elementType = sourceType.GetElementType();
					Type elementType2 = targetType.GetElementType();
					if (!InterfaceProxyWithTargetGenerator.IsTypeEquivalent(elementType, elementType2))
					{
						return false;
					}
					int arrayRank = sourceType.GetArrayRank();
					int arrayRank2 = targetType.GetArrayRank();
					if (arrayRank != arrayRank2)
					{
						return false;
					}
				}
				else if (sourceType != targetType)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x0600017B RID: 379 RVA: 0x0000874C File Offset: 0x0000774C
		protected override Reference GetProxyTargetReference()
		{
			return this.targetField;
		}

		// Token: 0x0600017C RID: 380 RVA: 0x00008754 File Offset: 0x00007754
		protected override bool CanOnlyProxyVirtual()
		{
			return false;
		}

		// Token: 0x0600017D RID: 381 RVA: 0x00008758 File Offset: 0x00007758
		private static bool IsEquivalentMethod(MethodInfo methodInfo, MethodInfo methodOnInterface)
		{
			if (!InterfaceProxyWithTargetGenerator.IsTypeEquivalent(methodInfo.ReturnType, methodOnInterface.ReturnType))
			{
				return false;
			}
			ParameterInfo[] parameters = methodOnInterface.GetParameters();
			ParameterInfo[] parameters2 = methodInfo.GetParameters();
			if (parameters.Length != parameters2.Length)
			{
				return false;
			}
			for (int i = 0; i < parameters.Length; i++)
			{
				Type parameterType = parameters[i].ParameterType;
				Type parameterType2 = parameters2[i].ParameterType;
				if (!InterfaceProxyWithTargetGenerator.IsTypeEquivalent(parameterType, parameterType2))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x0600017E RID: 382 RVA: 0x000087C0 File Offset: 0x000077C0
		protected override void CustomizeGetObjectData(AbstractCodeBuilder codebuilder, ArgumentReference arg1, ArgumentReference arg2)
		{
			Type[] types = new Type[]
			{
				typeof(string),
				typeof(object)
			};
			Type[] types2 = new Type[]
			{
				typeof(string),
				typeof(int)
			};
			Type[] types3 = new Type[]
			{
				typeof(string),
				typeof(string)
			};
			MethodInfo method = typeof(SerializationInfo).GetMethod("AddValue", types);
			MethodInfo method2 = typeof(SerializationInfo).GetMethod("AddValue", types2);
			MethodInfo method3 = typeof(SerializationInfo).GetMethod("AddValue", types3);
			codebuilder.AddStatement(new ExpressionStatement(new MethodInvocationExpression(arg1, method, new Expression[]
			{
				new ConstReference("__target").ToExpression(),
				this.targetField.ToExpression()
			})));
			codebuilder.AddStatement(new ExpressionStatement(new MethodInvocationExpression(arg1, method, new Expression[]
			{
				new ConstReference("__targetFieldType").ToExpression(),
				new ConstReference(this.targetField.Reference.FieldType.AssemblyQualifiedName).ToExpression()
			})));
			codebuilder.AddStatement(new ExpressionStatement(new MethodInvocationExpression(arg1, method2, new Expression[]
			{
				new ConstReference("__interface_generator_type").ToExpression(),
				new ConstReference((int)this.GeneratorType).ToExpression()
			})));
			codebuilder.AddStatement(new ExpressionStatement(new MethodInvocationExpression(arg1, method3, new Expression[]
			{
				new ConstReference("__theInterface").ToExpression(),
				new ConstReference(this.targetType.AssemblyQualifiedName).ToExpression()
			})));
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x0600017F RID: 383 RVA: 0x000089AC File Offset: 0x000079AC
		protected virtual InterfaceGeneratorType GeneratorType
		{
			get
			{
				return InterfaceGeneratorType.WithTarget;
			}
		}

		// Token: 0x0400007B RID: 123
		private FieldReference targetField;

		// Token: 0x0400007C RID: 124
		protected Hashtable method2Invocation = new Hashtable();

		// Token: 0x0400007D RID: 125
		protected Hashtable method2methodOnTarget = new Hashtable();
	}
}
