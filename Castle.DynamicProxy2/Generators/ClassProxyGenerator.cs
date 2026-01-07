using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.Serialization;
using System.Threading;
using System.Xml.Serialization;
using Castle.Core.Interceptor;
using Castle.DynamicProxy.Generators.Emitters;
using Castle.DynamicProxy.Generators.Emitters.CodeBuilders;
using Castle.DynamicProxy.Generators.Emitters.SimpleAST;

namespace Castle.DynamicProxy.Generators
{
	// Token: 0x02000041 RID: 65
	public class ClassProxyGenerator : BaseProxyGenerator
	{
		// Token: 0x06000163 RID: 355 RVA: 0x000071CF File Offset: 0x000061CF
		public ClassProxyGenerator(ModuleScope scope, Type targetType) : base(scope, targetType)
		{
			base.CheckNotGenericTypeDefinition(targetType, "targetType");
		}

		// Token: 0x06000164 RID: 356 RVA: 0x000071E8 File Offset: 0x000061E8
		public Type GenerateCode(Type[] interfaces, ProxyGenerationOptions options)
		{
			base.CheckNotGenericTypeDefinitions(interfaces, "interfaces");
			ReaderWriterLock rwlock = base.Scope.RWLock;
			rwlock.AcquireReaderLock(-1);
			CacheKey key = new CacheKey(this.targetType, interfaces, options);
			Type fromCache = base.GetFromCache(key);
			if (fromCache != null)
			{
				rwlock.ReleaseReaderLock();
				return fromCache;
			}
			rwlock.UpgradeToWriterLock(-1);
			Type type;
			try
			{
				fromCache = base.GetFromCache(key);
				if (fromCache != null)
				{
					return fromCache;
				}
				string typeName = this.targetType.Name + "Proxy" + Guid.NewGuid().ToString("N");
				ArrayList arrayList = new ArrayList();
				if (interfaces != null)
				{
					arrayList.AddRange(interfaces);
				}
				base.AddDefaultInterfaces(arrayList);
				if (this.targetType.IsSerializable)
				{
					this.delegateToBaseGetObjectData = base.VerifyIfBaseImplementsGetObjectData(this.targetType);
					if (!arrayList.Contains(typeof(ISerializable)))
					{
						arrayList.Add(typeof(ISerializable));
					}
				}
				ClassEmitter classEmitter = this.BuildClassEmitter(typeName, this.targetType, arrayList);
				base.SetGenerationOptions(options, classEmitter);
				classEmitter.DefineCustomAttribute(new XmlIncludeAttribute(this.targetType));
				base.ReplicateNonInheritableAttributes(this.targetType, classEmitter);
				FieldReference fieldReference = classEmitter.CreateField("__interceptors", typeof(IInterceptor[]));
				base.ImplementProxyTargetAccessor(this.targetType, classEmitter, fieldReference);
				classEmitter.DefineCustomAttributeFor(fieldReference, new XmlIgnoreAttribute());
				PropertyToGenerate[] array2;
				EventToGenerate[] array3;
				MethodInfo[] array = base.CollectMethodsAndProperties(classEmitter, this.targetType, out array2, out array3);
				options.Hook.MethodsInspected();
				ConstructorEmitter constructorEmitter = base.GenerateStaticConstructor(classEmitter);
				base.CreateInitializeCacheMethodBody(this.targetType, array, classEmitter, constructorEmitter);
				base.GenerateConstructors(classEmitter, this.targetType, new FieldReference[]
				{
					fieldReference
				});
				base.GenerateParameterlessConstructor(classEmitter, this.targetType, fieldReference);
				if (this.delegateToBaseGetObjectData)
				{
					this.GenerateSerializationConstructor(classEmitter, fieldReference, this.delegateToBaseGetObjectData);
				}
				if (interfaces != null && interfaces.Length != 0)
				{
					foreach (Type @interface in interfaces)
					{
						base.ImplementBlankInterface(this.targetType, @interface, classEmitter, fieldReference, constructorEmitter);
					}
				}
				Dictionary<MethodInfo, MethodBuilder> dictionary = new Dictionary<MethodInfo, MethodBuilder>();
				foreach (MethodInfo methodInfo in array)
				{
					dictionary[methodInfo] = base.CreateCallbackMethod(classEmitter, methodInfo, methodInfo);
				}
				Dictionary<MethodInfo, NestedClassEmitter> dictionary2 = new Dictionary<MethodInfo, NestedClassEmitter>();
				foreach (MethodInfo methodInfo2 in array)
				{
					MethodBuilder callbackMethod = dictionary[methodInfo2];
					dictionary2[methodInfo2] = base.BuildInvocationNestedType(classEmitter, this.targetType, classEmitter.TypeBuilder, methodInfo2, callbackMethod, ConstructorVersion.WithoutTargetMethod);
				}
				Dictionary<MethodInfo, MethodEmitter> dictionary3 = new Dictionary<MethodInfo, MethodEmitter>();
				foreach (MethodInfo methodInfo3 in array)
				{
					if ((!methodInfo3.IsSpecialName || (!methodInfo3.Name.StartsWith("get_") && !methodInfo3.Name.StartsWith("set_") && !methodInfo3.Name.StartsWith("add_") && !methodInfo3.Name.StartsWith("remove_"))) && !this.methodsToSkip.Contains(methodInfo3))
					{
						NestedClassEmitter invocationImpl = dictionary2[methodInfo3];
						MethodEmitter methodEmitter = base.CreateProxiedMethod(this.targetType, methodInfo3, classEmitter, invocationImpl, fieldReference, SelfReference.Self, ConstructorVersion.WithoutTargetMethod, null);
						base.ReplicateNonInheritableAttributes(methodInfo3, methodEmitter);
						dictionary3[methodInfo3] = methodEmitter;
					}
				}
				foreach (PropertyToGenerate propertyToGenerate in array2)
				{
					if (propertyToGenerate.CanRead)
					{
						NestedClassEmitter invocationImpl2 = dictionary2[propertyToGenerate.GetMethod];
						MethodAttributes attrs = base.ObtainMethodAttributes(propertyToGenerate.GetMethod);
						MethodEmitter methodEmitter2 = propertyToGenerate.Emitter.CreateGetMethod(attrs, new Type[0]);
						base.ImplementProxiedMethod(this.targetType, methodEmitter2, propertyToGenerate.GetMethod, classEmitter, invocationImpl2, fieldReference, SelfReference.Self, ConstructorVersion.WithoutTargetMethod, null);
						base.ReplicateNonInheritableAttributes(propertyToGenerate.GetMethod, methodEmitter2);
					}
					if (propertyToGenerate.CanWrite)
					{
						NestedClassEmitter invocationImpl3 = dictionary2[propertyToGenerate.SetMethod];
						MethodAttributes attrs2 = base.ObtainMethodAttributes(propertyToGenerate.SetMethod);
						MethodEmitter methodEmitter3 = propertyToGenerate.Emitter.CreateSetMethod(attrs2, new Type[0]);
						base.ImplementProxiedMethod(this.targetType, methodEmitter3, propertyToGenerate.SetMethod, classEmitter, invocationImpl3, fieldReference, SelfReference.Self, ConstructorVersion.WithoutTargetMethod, null);
						base.ReplicateNonInheritableAttributes(propertyToGenerate.SetMethod, methodEmitter3);
					}
				}
				foreach (EventToGenerate eventToGenerate in array3)
				{
					NestedClassEmitter invocationImpl4 = dictionary2[eventToGenerate.AddMethod];
					MethodAttributes atts = base.ObtainMethodAttributes(eventToGenerate.AddMethod);
					MethodEmitter methodEmitter4 = eventToGenerate.Emitter.CreateAddMethod(atts);
					base.ImplementProxiedMethod(this.targetType, methodEmitter4, eventToGenerate.AddMethod, classEmitter, invocationImpl4, fieldReference, SelfReference.Self, ConstructorVersion.WithoutTargetMethod, null);
					base.ReplicateNonInheritableAttributes(eventToGenerate.AddMethod, methodEmitter4);
					NestedClassEmitter invocationImpl5 = dictionary2[eventToGenerate.RemoveMethod];
					MethodAttributes atts2 = base.ObtainMethodAttributes(eventToGenerate.RemoveMethod);
					MethodEmitter methodEmitter5 = eventToGenerate.Emitter.CreateRemoveMethod(atts2);
					base.ImplementProxiedMethod(this.targetType, methodEmitter5, eventToGenerate.RemoveMethod, classEmitter, invocationImpl5, fieldReference, SelfReference.Self, ConstructorVersion.WithoutTargetMethod, null);
					base.ReplicateNonInheritableAttributes(eventToGenerate.RemoveMethod, methodEmitter5);
				}
				this.ImplementGetObjectData(classEmitter, fieldReference, interfaces);
				base.CompleteInitCacheMethod(constructorEmitter.CodeBuilder);
				type = classEmitter.BuildType();
				base.InitializeStaticFields(type);
				base.AddToCache(key, type);
			}
			finally
			{
				rwlock.ReleaseWriterLock();
			}
			base.Scope.SaveAssembly();
			return type;
		}

		// Token: 0x06000165 RID: 357 RVA: 0x000077AC File Offset: 0x000067AC
		protected override Reference GetProxyTargetReference()
		{
			return SelfReference.Self;
		}

		// Token: 0x06000166 RID: 358 RVA: 0x000077B3 File Offset: 0x000067B3
		protected override bool CanOnlyProxyVirtual()
		{
			return true;
		}

		// Token: 0x06000167 RID: 359 RVA: 0x000077B8 File Offset: 0x000067B8
		protected void GenerateSerializationConstructor(ClassEmitter emitter, FieldReference interceptorField, bool delegateToBaseGetObjectData)
		{
			ArgumentReference argumentReference = new ArgumentReference(typeof(SerializationInfo));
			ArgumentReference argumentReference2 = new ArgumentReference(typeof(StreamingContext));
			ConstructorEmitter constructorEmitter = emitter.CreateConstructor(new ArgumentReference[]
			{
				argumentReference,
				argumentReference2
			});
			constructorEmitter.CodeBuilder.AddStatement(new ConstructorInvocationStatement(this.serializationConstructor, new Expression[]
			{
				argumentReference.ToExpression(),
				argumentReference2.ToExpression()
			}));
			Type[] types = new Type[]
			{
				typeof(string),
				typeof(Type)
			};
			MethodInfo method = typeof(SerializationInfo).GetMethod("GetValue", types);
			MethodInvocationExpression right = new MethodInvocationExpression(argumentReference, method, new Expression[]
			{
				new ConstReference("__interceptors").ToExpression(),
				new TypeTokenExpression(typeof(IInterceptor[]))
			});
			constructorEmitter.CodeBuilder.AddStatement(new AssignStatement(interceptorField, new ConvertExpression(typeof(IInterceptor[]), typeof(object), right)));
			constructorEmitter.CodeBuilder.AddStatement(new ReturnStatement());
		}

		// Token: 0x06000168 RID: 360 RVA: 0x000078EC File Offset: 0x000068EC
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
				typeof(bool)
			};
			MethodInfo method = typeof(SerializationInfo).GetMethod("AddValue", types);
			MethodInfo method2 = typeof(SerializationInfo).GetMethod("AddValue", types2);
			codebuilder.AddStatement(new ExpressionStatement(new MethodInvocationExpression(arg1, method2, new Expression[]
			{
				new ConstReference("__delegateToBase").ToExpression(),
				new ConstReference(this.delegateToBaseGetObjectData ? 1 : 0).ToExpression()
			})));
			if (this.delegateToBaseGetObjectData)
			{
				MethodInfo method3 = this.targetType.GetMethod("GetObjectData", new Type[]
				{
					typeof(SerializationInfo),
					typeof(StreamingContext)
				});
				codebuilder.AddStatement(new ExpressionStatement(new MethodInvocationExpression(method3, new Expression[]
				{
					arg1.ToExpression(),
					arg2.ToExpression()
				})));
				return;
			}
			LocalReference localReference = codebuilder.DeclareLocal(typeof(MemberInfo[]));
			LocalReference localReference2 = codebuilder.DeclareLocal(typeof(object[]));
			MethodInfo method4 = typeof(FormatterServices).GetMethod("GetSerializableMembers", new Type[]
			{
				typeof(Type)
			});
			MethodInfo method5 = typeof(FormatterServices).GetMethod("GetObjectData", new Type[]
			{
				typeof(object),
				typeof(MemberInfo[])
			});
			codebuilder.AddStatement(new AssignStatement(localReference, new MethodInvocationExpression(null, method4, new Expression[]
			{
				new TypeTokenExpression(this.targetType)
			})));
			codebuilder.AddStatement(new AssignStatement(localReference2, new MethodInvocationExpression(null, method5, new Expression[]
			{
				SelfReference.Self.ToExpression(),
				localReference.ToExpression()
			})));
			codebuilder.AddStatement(new ExpressionStatement(new MethodInvocationExpression(arg1, method, new Expression[]
			{
				new ConstReference("__data").ToExpression(),
				localReference2.ToExpression()
			})));
		}

		// Token: 0x04000071 RID: 113
		private bool delegateToBaseGetObjectData;
	}
}
