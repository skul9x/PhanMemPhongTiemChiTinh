using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using Castle.Core.Interceptor;
using Castle.DynamicProxy.Generators.Emitters;
using Castle.DynamicProxy.Generators.Emitters.CodeBuilders;
using Castle.DynamicProxy.Generators.Emitters.SimpleAST;
using Castle.DynamicProxy.Serialization;

namespace Castle.DynamicProxy.Generators
{
	// Token: 0x0200003F RID: 63
	public abstract class BaseProxyGenerator
	{
		// Token: 0x06000122 RID: 290 RVA: 0x00004F20 File Offset: 0x00003F20
		protected BaseProxyGenerator(ModuleScope scope, Type targetType)
		{
			this.scope = scope;
			this.targetType = targetType;
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000123 RID: 291 RVA: 0x00004F5E File Offset: 0x00003F5E
		public ProxyGenerationOptions ProxyGenerationOptions
		{
			get
			{
				if (this.proxyGenerationOptions == null)
				{
					throw new InvalidOperationException("ProxyGenerationOptions must be set before being retrieved.");
				}
				return this.proxyGenerationOptions;
			}
		}

		// Token: 0x06000124 RID: 292 RVA: 0x00004F79 File Offset: 0x00003F79
		protected void SetGenerationOptions(ProxyGenerationOptions options, ClassEmitter emitter)
		{
			if (this.proxyGenerationOptions != null)
			{
				throw new InvalidOperationException("ProxyGenerationOptions can only be set once.");
			}
			this.proxyGenerationOptions = options;
			this.proxyGenerationOptionsField = emitter.CreateStaticField("proxyGenerationOptions", typeof(ProxyGenerationOptions));
		}

		// Token: 0x06000125 RID: 293 RVA: 0x00004FB0 File Offset: 0x00003FB0
		protected void InitializeStaticFields(Type builtType)
		{
			builtType.GetField(this.proxyGenerationOptionsField.Reference.Name).SetValue(null, this.ProxyGenerationOptions);
		}

		// Token: 0x06000126 RID: 294 RVA: 0x00004FD4 File Offset: 0x00003FD4
		protected void CheckNotGenericTypeDefinition(Type type, string argumentName)
		{
			if (type != null && type.IsGenericTypeDefinition)
			{
				throw new ArgumentException("Type cannot be a generic type definition. Type: " + type.FullName, argumentName);
			}
		}

		// Token: 0x06000127 RID: 295 RVA: 0x00004FF8 File Offset: 0x00003FF8
		protected void CheckNotGenericTypeDefinitions(IEnumerable types, string argumentName)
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

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000128 RID: 296 RVA: 0x00005050 File Offset: 0x00004050
		protected ModuleScope Scope
		{
			get
			{
				return this.scope;
			}
		}

		// Token: 0x06000129 RID: 297 RVA: 0x00005058 File Offset: 0x00004058
		protected virtual ClassEmitter BuildClassEmitter(string typeName, Type parentType, IList interfaceList)
		{
			this.CheckNotGenericTypeDefinition(parentType, "parentType");
			this.CheckNotGenericTypeDefinitions(interfaceList, "interfaceList");
			Type[] array = new Type[interfaceList.Count];
			interfaceList.CopyTo(array, 0);
			return this.BuildClassEmitter(typeName, parentType, array);
		}

		// Token: 0x0600012A RID: 298 RVA: 0x0000509A File Offset: 0x0000409A
		protected virtual ClassEmitter BuildClassEmitter(string typeName, Type parentType, Type[] interfaces)
		{
			this.CheckNotGenericTypeDefinition(parentType, "parentType");
			this.CheckNotGenericTypeDefinitions(interfaces, "interfaceList");
			if (interfaces == null)
			{
				interfaces = new Type[0];
			}
			return new ClassEmitter(this.Scope, typeName, parentType, interfaces);
		}

		// Token: 0x0600012B RID: 299
		protected abstract Reference GetProxyTargetReference();

		// Token: 0x0600012C RID: 300
		protected abstract bool CanOnlyProxyVirtual();

		// Token: 0x0600012D RID: 301 RVA: 0x000050CD File Offset: 0x000040CD
		protected Type GetFromCache(CacheKey key)
		{
			return this.scope.GetFromCache(key);
		}

		// Token: 0x0600012E RID: 302 RVA: 0x000050DB File Offset: 0x000040DB
		protected void AddToCache(CacheKey key, Type type)
		{
			this.scope.RegisterInCache(key, type);
		}

		// Token: 0x0600012F RID: 303 RVA: 0x000050EC File Offset: 0x000040EC
		protected MethodEmitter CreateProxiedMethod(Type targetType, MethodInfo method, ClassEmitter emitter, NestedClassEmitter invocationImpl, FieldReference interceptorsField, Reference targetRef, ConstructorVersion version, MethodInfo methodOnTarget)
		{
			this.CheckNotGenericTypeDefinition(targetType, "targetType");
			MethodAttributes attributes = this.ObtainMethodAttributes(method);
			MethodEmitter methodEmitter = emitter.CreateMethod(method.Name, attributes);
			return this.ImplementProxiedMethod(targetType, methodEmitter, method, emitter, invocationImpl, interceptorsField, targetRef, version, methodOnTarget);
		}

		// Token: 0x06000130 RID: 304 RVA: 0x00005130 File Offset: 0x00004130
		protected void ImplementBlankInterface(Type targetType, Type _interface, ClassEmitter emitter, FieldReference interceptorsField, ConstructorEmitter typeInitializerConstructor)
		{
			this.CheckNotGenericTypeDefinition(targetType, "targetType");
			this.CheckNotGenericTypeDefinition(_interface, "_interface");
			PropertyToGenerate[] array2;
			EventToGenerate[] array3;
			MethodInfo[] array = this.CollectMethodsAndProperties(emitter, _interface, false, out array2, out array3);
			Dictionary<MethodInfo, NestedClassEmitter> dictionary = new Dictionary<MethodInfo, NestedClassEmitter>();
			foreach (MethodInfo methodInfo in array)
			{
				this.AddFieldToCacheMethodTokenAndStatementsToInitialize(methodInfo, typeInitializerConstructor, emitter);
				dictionary[methodInfo] = this.BuildInvocationNestedType(emitter, targetType, emitter.TypeBuilder, methodInfo, null, ConstructorVersion.WithoutTargetMethod);
			}
			foreach (MethodInfo methodInfo2 in array)
			{
				if (!methodInfo2.IsSpecialName || (!methodInfo2.Name.StartsWith("get_") && !methodInfo2.Name.StartsWith("set_")))
				{
					NestedClassEmitter invocationImpl = dictionary[methodInfo2];
					MethodEmitter emitter2 = this.CreateProxiedMethod(targetType, methodInfo2, emitter, invocationImpl, interceptorsField, SelfReference.Self, ConstructorVersion.WithoutTargetMethod, null);
					this.ReplicateNonInheritableAttributes(methodInfo2, emitter2);
				}
			}
			foreach (PropertyToGenerate propertyToGenerate in array2)
			{
				if (propertyToGenerate.CanRead)
				{
					NestedClassEmitter invocationImpl2 = dictionary[propertyToGenerate.GetMethod];
					MethodAttributes attrs = this.ObtainMethodAttributes(propertyToGenerate.GetMethod);
					MethodEmitter methodEmitter = propertyToGenerate.Emitter.CreateGetMethod(attrs, new Type[0]);
					this.ImplementProxiedMethod(targetType, methodEmitter, propertyToGenerate.GetMethod, emitter, invocationImpl2, interceptorsField, SelfReference.Self, ConstructorVersion.WithoutTargetMethod, null);
					this.ReplicateNonInheritableAttributes(propertyToGenerate.GetMethod, methodEmitter);
				}
				if (propertyToGenerate.CanWrite)
				{
					NestedClassEmitter invocationImpl3 = dictionary[propertyToGenerate.SetMethod];
					MethodAttributes attrs2 = this.ObtainMethodAttributes(propertyToGenerate.SetMethod);
					MethodEmitter methodEmitter2 = propertyToGenerate.Emitter.CreateSetMethod(attrs2, new Type[0]);
					this.ImplementProxiedMethod(targetType, methodEmitter2, propertyToGenerate.SetMethod, emitter, invocationImpl3, interceptorsField, SelfReference.Self, ConstructorVersion.WithoutTargetMethod, null);
					this.ReplicateNonInheritableAttributes(propertyToGenerate.SetMethod, methodEmitter2);
				}
			}
			foreach (EventToGenerate eventToGenerate in array3)
			{
				NestedClassEmitter invocationImpl4 = dictionary[eventToGenerate.AddMethod];
				MethodAttributes atts = this.ObtainMethodAttributes(eventToGenerate.AddMethod);
				MethodEmitter methodEmitter3 = eventToGenerate.Emitter.CreateAddMethod(atts);
				this.ImplementProxiedMethod(targetType, methodEmitter3, eventToGenerate.AddMethod, emitter, invocationImpl4, interceptorsField, SelfReference.Self, ConstructorVersion.WithoutTargetMethod, null);
				this.ReplicateNonInheritableAttributes(eventToGenerate.AddMethod, methodEmitter3);
				NestedClassEmitter invocationImpl5 = dictionary[eventToGenerate.RemoveMethod];
				MethodAttributes atts2 = this.ObtainMethodAttributes(eventToGenerate.RemoveMethod);
				MethodEmitter methodEmitter4 = eventToGenerate.Emitter.CreateRemoveMethod(atts2);
				this.ImplementProxiedMethod(targetType, methodEmitter4, eventToGenerate.RemoveMethod, emitter, invocationImpl5, interceptorsField, SelfReference.Self, ConstructorVersion.WithoutTargetMethod, null);
				this.ReplicateNonInheritableAttributes(eventToGenerate.RemoveMethod, methodEmitter4);
			}
		}

		// Token: 0x06000131 RID: 305 RVA: 0x000053F0 File Offset: 0x000043F0
		protected MethodEmitter ImplementProxiedMethod(Type targetType, MethodEmitter methodEmitter, MethodInfo method, ClassEmitter emitter, NestedClassEmitter invocationImpl, FieldReference interceptorsField, Reference targetRef, ConstructorVersion version, MethodInfo methodOnTarget)
		{
			this.CheckNotGenericTypeDefinition(targetType, "targetType");
			methodEmitter.CopyParametersAndReturnTypeFrom(method, emitter);
			TypeReference[] array = IndirectReference.WrapIfByRef(methodEmitter.Arguments);
			Type type = invocationImpl.TypeBuilder;
			Trace.Assert(method.IsGenericMethod == type.IsGenericTypeDefinition);
			bool flag = false;
			Type[] typeArguments = new Type[0];
			if (method.IsGenericMethod)
			{
				typeArguments = methodEmitter.MethodBuilder.GetGenericArguments();
				type = type.MakeGenericType(typeArguments);
				flag = true;
			}
			LocalReference localReference = methodEmitter.CodeBuilder.DeclareLocal(type);
			Expression expression = interceptorsField.ToExpression();
			Expression expression2 = this.typeTokenField.ToExpression();
			Expression expression3;
			if (this.method2TokenField.ContainsKey(method))
			{
				expression3 = ((FieldReference)this.method2TokenField[method]).ToExpression();
			}
			else
			{
				expression3 = new MethodTokenExpression(method.MakeGenericMethod(typeArguments));
			}
			ConstructorInfo constructor = invocationImpl.Constructors[0].ConstructorBuilder;
			if (flag)
			{
				constructor = TypeBuilder.GetConstructor(type, invocationImpl.Constructors[0].ConstructorBuilder);
			}
			NewInstanceExpression expression5;
			if (version == ConstructorVersion.WithTargetMethod)
			{
				Expression expression4;
				if (this.method2TokenField.ContainsKey(methodOnTarget))
				{
					expression4 = ((FieldReference)this.method2TokenField[methodOnTarget]).ToExpression();
				}
				else
				{
					expression4 = new MethodTokenExpression(methodOnTarget.MakeGenericMethod(typeArguments));
				}
				expression5 = new NewInstanceExpression(constructor, new Expression[]
				{
					targetRef.ToExpression(),
					expression,
					expression2,
					expression4,
					expression3,
					new ReferencesToObjectArrayExpression(array),
					SelfReference.Self.ToExpression()
				});
			}
			else
			{
				expression5 = new NewInstanceExpression(constructor, new Expression[]
				{
					targetRef.ToExpression(),
					expression,
					expression2,
					expression3,
					new ReferencesToObjectArrayExpression(array),
					SelfReference.Self.ToExpression()
				});
			}
			methodEmitter.CodeBuilder.AddStatement(new AssignStatement(localReference, expression5));
			if (method.ContainsGenericParameters)
			{
				this.EmitLoadGenricMethodArguments(methodEmitter, method.MakeGenericMethod(typeArguments), localReference);
			}
			methodEmitter.CodeBuilder.AddStatement(new ExpressionStatement(new MethodInvocationExpression(localReference, Constants.AbstractInvocationProceed, new Expression[0])));
			BaseProxyGenerator.CopyOutAndRefParameters(array, localReference, method, methodEmitter);
			if (method.ReturnType != typeof(void))
			{
				MethodInvocationExpression right = new MethodInvocationExpression(localReference, typeof(AbstractInvocation).GetMethod("get_ReturnValue"), new Expression[0]);
				methodEmitter.CodeBuilder.AddStatement(new ReturnStatement(new ConvertExpression(methodEmitter.ReturnType, right)));
			}
			else
			{
				methodEmitter.CodeBuilder.AddStatement(new ReturnStatement());
			}
			return methodEmitter;
		}

		// Token: 0x06000132 RID: 306 RVA: 0x0000568C File Offset: 0x0000468C
		private void EmitLoadGenricMethodArguments(MethodEmitter methodEmitter, MethodInfo method, LocalReference invocationImplLocal)
		{
			Type[] array = Array.FindAll<Type>(method.GetGenericArguments(), (Type t) => t.IsGenericParameter);
			LocalReference localReference = methodEmitter.CodeBuilder.DeclareLocal(typeof(Type[]));
			methodEmitter.CodeBuilder.AddStatement(new AssignStatement(localReference, new NewArrayExpression(array.Length, typeof(Type))));
			for (int i = 0; i < array.Length; i++)
			{
				methodEmitter.CodeBuilder.AddStatement(new AssignArrayStatement(localReference, i, new TypeTokenExpression(array[i])));
			}
			MethodInfo method2 = typeof(AbstractInvocation).GetMethod("SetGenericMethodArguments", new Type[]
			{
				typeof(Type[])
			});
			methodEmitter.CodeBuilder.AddStatement(new ExpressionStatement(new MethodInvocationExpression(invocationImplLocal, method2, new Expression[]
			{
				new ReferenceExpression(localReference)
			})));
		}

		// Token: 0x06000133 RID: 307 RVA: 0x00005780 File Offset: 0x00004780
		private static void CopyOutAndRefParameters(TypeReference[] dereferencedArguments, LocalReference invocationImplLocal, MethodInfo method, MethodEmitter methodEmitter)
		{
			ParameterInfo[] parameters = method.GetParameters();
			bool flag = false;
			for (int i = 0; i < parameters.Length; i++)
			{
				if (parameters[i].ParameterType.IsByRef)
				{
					flag = true;
				}
			}
			if (!flag)
			{
				return;
			}
			LocalReference localReference = methodEmitter.CodeBuilder.DeclareLocal(typeof(object[]));
			methodEmitter.CodeBuilder.AddStatement(new AssignStatement(localReference, new MethodInvocationExpression(invocationImplLocal, BaseProxyGenerator.invocation_getArgumentsMethod, new Expression[0])));
			for (int j = 0; j < parameters.Length; j++)
			{
				if (parameters[j].ParameterType.IsByRef)
				{
					methodEmitter.CodeBuilder.AddStatement(new AssignStatement(dereferencedArguments[j], new ConvertExpression(dereferencedArguments[j].Type, new LoadRefArrayElementExpression(j, localReference))));
				}
			}
		}

		// Token: 0x06000134 RID: 308 RVA: 0x0000583F File Offset: 0x0000483F
		protected void GenerateConstructor(ClassEmitter emitter, params FieldReference[] fields)
		{
			this.GenerateConstructor(emitter, null, fields);
		}

		// Token: 0x06000135 RID: 309 RVA: 0x0000584C File Offset: 0x0000484C
		protected void GenerateConstructor(ClassEmitter emitter, ConstructorInfo baseConstructor, params FieldReference[] fields)
		{
			ParameterInfo[] array = null;
			if (baseConstructor != null)
			{
				array = baseConstructor.GetParameters();
			}
			ArgumentReference[] array2;
			if (array != null && array.Length != 0)
			{
				array2 = new ArgumentReference[fields.Length + array.Length];
				int num = fields.Length;
				for (int i = num; i < num + array.Length; i++)
				{
					ParameterInfo parameterInfo = array[i - num];
					array2[i] = new ArgumentReference(parameterInfo.ParameterType);
				}
			}
			else
			{
				array2 = new ArgumentReference[fields.Length];
			}
			for (int j = 0; j < fields.Length; j++)
			{
				array2[j] = new ArgumentReference(fields[j].Reference.FieldType);
			}
			ConstructorEmitter constructorEmitter = emitter.CreateConstructor(array2);
			for (int k = 0; k < fields.Length; k++)
			{
				constructorEmitter.CodeBuilder.AddStatement(new AssignStatement(fields[k], array2[k].ToExpression()));
			}
			if (baseConstructor != null)
			{
				ArgumentReference[] array3 = new ArgumentReference[array.Length];
				Array.Copy(array2, fields.Length, array3, 0, array.Length);
				constructorEmitter.CodeBuilder.InvokeBaseConstructor(baseConstructor, array3);
			}
			else
			{
				constructorEmitter.CodeBuilder.InvokeBaseConstructor();
			}
			constructorEmitter.CodeBuilder.AddStatement(new ReturnStatement());
		}

		// Token: 0x06000136 RID: 310 RVA: 0x00005960 File Offset: 0x00004960
		protected void GenerateParameterlessConstructor(ClassEmitter emitter, Type baseClass, FieldReference interceptorField)
		{
			ConstructorInfo constructor = baseClass.GetConstructor(BindingFlags.Public, null, Type.EmptyTypes, null);
			if (constructor == null)
			{
				constructor = baseClass.GetConstructor(BindingFlags.NonPublic, null, Type.EmptyTypes, null);
				if (constructor == null || constructor.IsPrivate)
				{
					return;
				}
			}
			ConstructorEmitter constructorEmitter = emitter.CreateConstructor(new ArgumentReference[0]);
			constructorEmitter.CodeBuilder.AddStatement(new AssignStatement(interceptorField, new NewArrayExpression(1, typeof(IInterceptor))));
			constructorEmitter.CodeBuilder.AddStatement(new AssignArrayStatement(interceptorField, 0, new NewInstanceExpression(typeof(StandardInterceptor), new Type[0], new Expression[0])));
			constructorEmitter.CodeBuilder.InvokeBaseConstructor(constructor);
			constructorEmitter.CodeBuilder.AddStatement(new ReturnStatement());
		}

		// Token: 0x06000137 RID: 311 RVA: 0x00005A18 File Offset: 0x00004A18
		protected MethodAttributes ObtainMethodAttributes(MethodInfo method)
		{
			MethodAttributes methodAttributes = MethodAttributes.Virtual;
			if (this.ShouldCreateNewSlot(method))
			{
				methodAttributes |= MethodAttributes.VtableLayoutMask;
			}
			if (method.IsPublic)
			{
				methodAttributes |= MethodAttributes.Public;
			}
			if (method.IsHideBySig)
			{
				methodAttributes |= MethodAttributes.HideBySig;
			}
			if (InternalsHelper.IsInternal(method) && InternalsHelper.IsInternalToDynamicProxy(method.DeclaringType.Assembly))
			{
				methodAttributes |= MethodAttributes.Assembly;
			}
			if (method.IsFamilyAndAssembly)
			{
				methodAttributes |= MethodAttributes.FamANDAssem;
			}
			else if (method.IsFamilyOrAssembly)
			{
				methodAttributes |= MethodAttributes.FamORAssem;
			}
			else if (method.IsFamily)
			{
				methodAttributes |= MethodAttributes.Family;
			}
			if (method.Name.StartsWith("set_") || method.Name.StartsWith("get_"))
			{
				methodAttributes |= MethodAttributes.SpecialName;
			}
			return methodAttributes;
		}

		// Token: 0x06000138 RID: 312 RVA: 0x00005AC8 File Offset: 0x00004AC8
		private PropertyAttributes ObtainPropertyAttributes(PropertyInfo property)
		{
			return PropertyAttributes.None;
		}

		// Token: 0x06000139 RID: 313 RVA: 0x00005AD8 File Offset: 0x00004AD8
		protected MethodBuilder CreateCallbackMethod(ClassEmitter emitter, MethodInfo methodInfo, MethodInfo methodOnTarget)
		{
			MethodInfo methodInfo2 = (methodOnTarget != null) ? methodOnTarget : methodInfo;
			if (methodInfo2.IsAbstract)
			{
				return null;
			}
			MethodAttributes attributes = MethodAttributes.Family;
			string name = methodInfo.Name + "_callback_" + ++this.callbackCounter;
			MethodEmitter methodEmitter = emitter.CreateMethod(name, attributes);
			methodEmitter.CopyParametersAndReturnTypeFrom(methodInfo2, emitter);
			if (methodInfo2.IsGenericMethod)
			{
				methodInfo2 = methodInfo2.MakeGenericMethod(methodEmitter.GenericTypeParams);
			}
			Expression[] array = new Expression[methodEmitter.Arguments.Length];
			for (int i = 0; i < methodEmitter.Arguments.Length; i++)
			{
				array[i] = methodEmitter.Arguments[i].ToExpression();
			}
			methodEmitter.CodeBuilder.AddStatement(new ReturnStatement(new MethodInvocationExpression(this.GetProxyTargetReference(), methodInfo2, array)));
			return methodEmitter.MethodBuilder;
		}

		// Token: 0x0600013A RID: 314 RVA: 0x00005BA6 File Offset: 0x00004BA6
		protected NestedClassEmitter BuildInvocationNestedType(ClassEmitter emitter, Type targetType, Type targetForInvocation, MethodInfo methodInfo, MethodInfo callbackMethod, ConstructorVersion version)
		{
			this.CheckNotGenericTypeDefinition(targetType, "targetType");
			this.CheckNotGenericTypeDefinition(targetForInvocation, "targetForInvocation");
			return this.BuildInvocationNestedType(emitter, targetType, targetForInvocation, methodInfo, callbackMethod, version, false);
		}

		// Token: 0x0600013B RID: 315 RVA: 0x00005BD0 File Offset: 0x00004BD0
		protected NestedClassEmitter BuildInvocationNestedType(ClassEmitter emitter, Type targetType, Type targetForInvocation, MethodInfo methodInfo, MethodInfo callbackMethod, ConstructorVersion version, bool allowChangeTarget)
		{
			this.CheckNotGenericTypeDefinition(targetType, "targetType");
			this.CheckNotGenericTypeDefinition(targetForInvocation, "targetForInvocation");
			this.nestedCounter++;
			Type[] interfaces = new Type[0];
			if (allowChangeTarget)
			{
				interfaces = new Type[]
				{
					typeof(IChangeProxyTarget)
				};
			}
			NestedClassEmitter nestedClassEmitter = new NestedClassEmitter(emitter, "Invocation" + methodInfo.Name + "_" + this.nestedCounter.ToString(), typeof(AbstractInvocation), interfaces);
			nestedClassEmitter.CreateGenericParameters(methodInfo.GetGenericArguments());
			FieldReference fieldReference = nestedClassEmitter.CreateField("target", targetForInvocation);
			this.CreateIInvocationConstructor(targetForInvocation, nestedClassEmitter, fieldReference, version);
			if (allowChangeTarget)
			{
				ArgumentReference argumentReference = new ArgumentReference(typeof(object));
				MethodEmitter methodEmitter = nestedClassEmitter.CreateMethod("ChangeInvocationTarget", MethodAttributes.FamANDAssem | MethodAttributes.Family | MethodAttributes.Virtual, typeof(void), new ArgumentReference[]
				{
					argumentReference
				});
				methodEmitter.CodeBuilder.AddStatement(new AssignStatement(fieldReference, new ConvertExpression(targetType, argumentReference.ToExpression())));
				methodEmitter.CodeBuilder.AddStatement(new ReturnStatement());
			}
			if (callbackMethod != null)
			{
				ParameterInfo[] parameters = methodInfo.GetParameters();
				this.CreateIInvocationInvokeOnTarget(emitter, nestedClassEmitter, parameters, fieldReference, callbackMethod);
			}
			else
			{
				this.CreateEmptyIInvocationInvokeOnTarget(nestedClassEmitter);
			}
			nestedClassEmitter.DefineCustomAttribute(new SerializableAttribute());
			return nestedClassEmitter;
		}

		// Token: 0x0600013C RID: 316 RVA: 0x00005D1C File Offset: 0x00004D1C
		protected void CreateIInvocationInvokeOnTarget(ClassEmitter targetTypeEmitter, NestedClassEmitter nested, ParameterInfo[] parameters, FieldReference targetField, MethodInfo callbackMethod)
		{
			MethodEmitter methodEmitter = nested.CreateMethod("InvokeMethodOnTarget", MethodAttributes.FamANDAssem | MethodAttributes.Family | MethodAttributes.Final | MethodAttributes.Virtual, typeof(void));
			Expression[] array = new Expression[parameters.Length];
			Hashtable hashtable = new Hashtable();
			for (int i = 0; i < parameters.Length; i++)
			{
				ParameterInfo parameterInfo = parameters[i];
				Type type = parameterInfo.ParameterType;
				if (this.HasGenericParameters(type))
				{
					type = type.GetGenericTypeDefinition().MakeGenericType(nested.GetGenericArgumentsFor(type));
				}
				else if (type.IsGenericParameter)
				{
					type = nested.GetGenericArgument(type.Name);
				}
				if (type.IsByRef)
				{
					LocalReference localReference = methodEmitter.CodeBuilder.DeclareLocal(type.GetElementType());
					methodEmitter.CodeBuilder.AddStatement(new AssignStatement(localReference, new ConvertExpression(type.GetElementType(), new MethodInvocationExpression(SelfReference.Self, typeof(AbstractInvocation).GetMethod("GetArgumentValue"), new Expression[]
					{
						new LiteralIntExpression(i)
					}))));
					ByRefReference reference = new ByRefReference(localReference);
					array[i] = new ReferenceExpression(reference);
					hashtable[i] = localReference;
				}
				else
				{
					array[i] = new ConvertExpression(type, new MethodInvocationExpression(SelfReference.Self, typeof(AbstractInvocation).GetMethod("GetArgumentValue"), new Expression[]
					{
						new LiteralIntExpression(i)
					}));
				}
			}
			if (callbackMethod.IsGenericMethod)
			{
				callbackMethod = callbackMethod.MakeGenericMethod(nested.GetGenericArgumentsFor(callbackMethod));
			}
			MethodInvocationExpression methodInvocationExpression = new MethodInvocationExpression(targetField, callbackMethod, array);
			methodInvocationExpression.VirtualCall = true;
			LocalReference localReference2 = null;
			if (callbackMethod.ReturnType != typeof(void))
			{
				if (callbackMethod.ReturnType.IsGenericParameter)
				{
					localReference2 = methodEmitter.CodeBuilder.DeclareLocal(nested.GetGenericArgument(callbackMethod.ReturnType.Name));
				}
				else if (this.HasGenericParameters(callbackMethod.ReturnType))
				{
					localReference2 = methodEmitter.CodeBuilder.DeclareLocal(callbackMethod.ReturnType.GetGenericTypeDefinition().MakeGenericType(nested.GetGenericArgumentsFor(callbackMethod.ReturnType)));
				}
				else
				{
					localReference2 = methodEmitter.CodeBuilder.DeclareLocal(callbackMethod.ReturnType);
				}
				methodEmitter.CodeBuilder.AddStatement(new AssignStatement(localReference2, methodInvocationExpression));
			}
			else
			{
				methodEmitter.CodeBuilder.AddStatement(new ExpressionStatement(methodInvocationExpression));
			}
			foreach (object obj in hashtable)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				int value = (int)dictionaryEntry.Key;
				LocalReference localReference3 = (LocalReference)dictionaryEntry.Value;
				methodEmitter.CodeBuilder.AddStatement(new ExpressionStatement(new MethodInvocationExpression(SelfReference.Self, typeof(AbstractInvocation).GetMethod("SetArgumentValue"), new Expression[]
				{
					new LiteralIntExpression(value),
					new ConvertExpression(typeof(object), localReference3.Type, new ReferenceExpression(localReference3))
				})));
			}
			if (callbackMethod.ReturnType != typeof(void))
			{
				MethodInvocationExpression expression = new MethodInvocationExpression(SelfReference.Self, typeof(AbstractInvocation).GetMethod("set_ReturnValue"), new Expression[]
				{
					new ConvertExpression(typeof(object), localReference2.Type, localReference2.ToExpression())
				});
				methodEmitter.CodeBuilder.AddStatement(new ExpressionStatement(expression));
			}
			methodEmitter.CodeBuilder.AddStatement(new ReturnStatement());
		}

		// Token: 0x0600013D RID: 317 RVA: 0x000060C0 File Offset: 0x000050C0
		protected void CreateEmptyIInvocationInvokeOnTarget(NestedClassEmitter nested)
		{
			MethodEmitter methodEmitter = nested.CreateMethod("InvokeMethodOnTarget", MethodAttributes.FamANDAssem | MethodAttributes.Family | MethodAttributes.Final | MethodAttributes.Virtual, typeof(void));
			string errorMessage = string.Format("This is a DynamicProxy2 error: the interceptor attempted to 'Proceed' for a method without a target, for example, an interface method or an abstract method", new object[0]);
			methodEmitter.CodeBuilder.AddStatement(new ThrowStatement(typeof(NotImplementedException), errorMessage));
			methodEmitter.CodeBuilder.AddStatement(new ReturnStatement());
		}

		// Token: 0x0600013E RID: 318 RVA: 0x00006124 File Offset: 0x00005124
		protected void CreateIInvocationConstructor(Type targetFieldType, NestedClassEmitter nested, FieldReference targetField, ConstructorVersion version)
		{
			ArgumentReference argumentReference = new ArgumentReference(targetFieldType);
			ArgumentReference argumentReference2 = new ArgumentReference(typeof(IInterceptor[]));
			ArgumentReference argumentReference3 = new ArgumentReference(typeof(Type));
			ArgumentReference argumentReference4 = new ArgumentReference(typeof(MethodInfo));
			ArgumentReference argumentReference5 = null;
			ArgumentReference argumentReference6 = new ArgumentReference(typeof(object));
			if (version == ConstructorVersion.WithTargetMethod)
			{
				argumentReference5 = new ArgumentReference(typeof(MethodInfo));
			}
			ArgumentReference argumentReference7 = new ArgumentReference(typeof(object[]));
			ConstructorEmitter constructorEmitter;
			if (argumentReference5 == null)
			{
				constructorEmitter = nested.CreateConstructor(new ArgumentReference[]
				{
					argumentReference,
					argumentReference2,
					argumentReference3,
					argumentReference4,
					argumentReference7,
					argumentReference6
				});
			}
			else
			{
				constructorEmitter = nested.CreateConstructor(new ArgumentReference[]
				{
					argumentReference,
					argumentReference2,
					argumentReference3,
					argumentReference4,
					argumentReference5,
					argumentReference7,
					argumentReference6
				});
			}
			constructorEmitter.CodeBuilder.AddStatement(new AssignStatement(targetField, argumentReference.ToExpression()));
			if (argumentReference5 == null)
			{
				constructorEmitter.CodeBuilder.InvokeBaseConstructor(Constants.AbstractInvocationConstructorWithoutTargetMethod, new ArgumentReference[]
				{
					argumentReference,
					argumentReference6,
					argumentReference2,
					argumentReference3,
					argumentReference4,
					argumentReference7
				});
			}
			else
			{
				constructorEmitter.CodeBuilder.InvokeBaseConstructor(Constants.AbstractInvocationConstructorWithTargetMethod, new ArgumentReference[]
				{
					argumentReference,
					argumentReference6,
					argumentReference2,
					argumentReference3,
					argumentReference4,
					argumentReference5,
					argumentReference7
				});
			}
			constructorEmitter.CodeBuilder.AddStatement(new ReturnStatement());
		}

		// Token: 0x0600013F RID: 319 RVA: 0x000062C0 File Offset: 0x000052C0
		protected void ReplicateNonInheritableAttributes(Type targetType, ClassEmitter emitter)
		{
			object[] customAttributes = targetType.GetCustomAttributes(false);
			foreach (Attribute attribute in customAttributes)
			{
				if (!this.ShouldSkipAttributeReplication(attribute))
				{
					emitter.DefineCustomAttribute(attribute);
				}
			}
		}

		// Token: 0x06000140 RID: 320 RVA: 0x00006300 File Offset: 0x00005300
		protected void ReplicateNonInheritableAttributes(MethodInfo method, MethodEmitter emitter)
		{
			object[] customAttributes = method.GetCustomAttributes(false);
			foreach (Attribute attribute in customAttributes)
			{
				if (!this.ShouldSkipAttributeReplication(attribute))
				{
					emitter.DefineCustomAttribute(attribute);
				}
			}
		}

		// Token: 0x06000141 RID: 321 RVA: 0x00006340 File Offset: 0x00005340
		protected void GenerateConstructors(ClassEmitter emitter, Type baseType, params FieldReference[] fields)
		{
			ConstructorInfo[] constructors = baseType.GetConstructors(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			foreach (ConstructorInfo constructorInfo in constructors)
			{
				if (constructorInfo.IsPublic || constructorInfo.IsFamily || (constructorInfo.IsAssembly && InternalsHelper.IsInternalToDynamicProxy(constructorInfo.DeclaringType.Assembly)))
				{
					this.GenerateConstructor(emitter, constructorInfo, fields);
				}
			}
		}

		// Token: 0x06000142 RID: 322 RVA: 0x0000639D File Offset: 0x0000539D
		protected ConstructorEmitter GenerateStaticConstructor(ClassEmitter emitter)
		{
			return emitter.CreateTypeConstructor();
		}

		// Token: 0x06000143 RID: 323 RVA: 0x000063A8 File Offset: 0x000053A8
		protected void CreateInitializeCacheMethodBody(Type targetType, MethodInfo[] methods, ClassEmitter classEmitter, ConstructorEmitter typeInitializerConstructor)
		{
			this.typeTokenField = classEmitter.CreateStaticField("typeTokenCache", typeof(Type));
			typeInitializerConstructor.CodeBuilder.AddStatement(new AssignStatement(this.typeTokenField, new TypeTokenExpression(targetType)));
			this.CacheMethodTokens(classEmitter, methods, typeInitializerConstructor);
		}

		// Token: 0x06000144 RID: 324 RVA: 0x000063F8 File Offset: 0x000053F8
		protected void CacheMethodTokens(ClassEmitter classEmitter, MethodInfo[] methods, ConstructorEmitter typeInitializerConstructor)
		{
			foreach (MethodInfo methodInfo in methods)
			{
				if (!methodInfo.IsGenericMethod)
				{
					this.AddFieldToCacheMethodTokenAndStatementsToInitialize(methodInfo, typeInitializerConstructor, classEmitter);
				}
			}
		}

		// Token: 0x06000145 RID: 325 RVA: 0x0000642C File Offset: 0x0000542C
		protected void AddFieldToCacheMethodTokenAndStatementsToInitialize(MethodInfo method, ConstructorEmitter typeInitializerConstructor, ClassEmitter classEmitter)
		{
			if (!this.method2TokenField.ContainsKey(method))
			{
				FieldReference fieldReference = classEmitter.CreateStaticField("tokenCache" + this.fieldCount++, typeof(MethodInfo));
				this.method2TokenField.Add(method, fieldReference);
				typeInitializerConstructor.CodeBuilder.AddStatement(new AssignStatement(fieldReference, new MethodTokenExpression(method)));
			}
		}

		// Token: 0x06000146 RID: 326 RVA: 0x0000649D File Offset: 0x0000549D
		protected void CompleteInitCacheMethod(ConstructorCodeBuilder constCodeBuilder)
		{
			constCodeBuilder.AddStatement(new ReturnStatement());
		}

		// Token: 0x06000147 RID: 327 RVA: 0x000064AB File Offset: 0x000054AB
		protected void AddDefaultInterfaces(IList interfaceList)
		{
			if (!interfaceList.Contains(typeof(IProxyTargetAccessor)))
			{
				interfaceList.Add(typeof(IProxyTargetAccessor));
			}
		}

		// Token: 0x06000148 RID: 328 RVA: 0x000064D0 File Offset: 0x000054D0
		protected void ImplementProxyTargetAccessor(Type targetType, ClassEmitter emitter, FieldReference interceptorsField)
		{
			MethodAttributes attrs = MethodAttributes.FamANDAssem | MethodAttributes.Family | MethodAttributes.Virtual;
			MethodEmitter methodEmitter = emitter.CreateMethod("DynProxyGetTarget", attrs, typeof(object));
			methodEmitter.CodeBuilder.AddStatement(new ReturnStatement(new ConvertExpression(typeof(object), targetType, this.GetProxyTargetReference().ToExpression())));
			MethodEmitter methodEmitter2 = emitter.CreateMethod("GetInterceptors", attrs, typeof(IInterceptor[]));
			methodEmitter2.CodeBuilder.AddStatement(new ReturnStatement(interceptorsField));
		}

		// Token: 0x06000149 RID: 329 RVA: 0x0000654C File Offset: 0x0000554C
		protected void CollectMethodsToProxy(ArrayList methodList, Type type, bool onlyVirtuals)
		{
			this.CollectMethods(methodList, type, onlyVirtuals);
			if (type.IsInterface)
			{
				Type[] array = type.FindInterfaces(new TypeFilter(this.NoFilter), null);
				foreach (Type type2 in array)
				{
					this.CollectMethods(methodList, type2, onlyVirtuals);
				}
			}
		}

		// Token: 0x0600014A RID: 330 RVA: 0x0000659C File Offset: 0x0000559C
		protected void CollectPropertyMethodsToProxy(ArrayList methodList, Type type, bool onlyVirtuals, ClassEmitter emitter, out PropertyToGenerate[] propsToGenerate)
		{
			if (type.IsInterface)
			{
				ArrayList arrayList = new ArrayList();
				arrayList.AddRange(this.CollectProperties(methodList, type, onlyVirtuals, emitter));
				Type[] array = type.FindInterfaces(new TypeFilter(this.NoFilter), null);
				foreach (Type type2 in array)
				{
					arrayList.AddRange(this.CollectProperties(methodList, type2, onlyVirtuals, emitter));
				}
				propsToGenerate = (PropertyToGenerate[])arrayList.ToArray(typeof(PropertyToGenerate));
				return;
			}
			propsToGenerate = this.CollectProperties(methodList, type, onlyVirtuals, emitter);
		}

		// Token: 0x0600014B RID: 331 RVA: 0x00006630 File Offset: 0x00005630
		protected bool AcceptMethod(MethodInfo method, bool onlyVirtuals)
		{
			if (method.IsFinal)
			{
				return false;
			}
			bool flag = InternalsHelper.IsInternal(method);
			if (flag)
			{
				flag = !InternalsHelper.IsInternalToDynamicProxy(method.DeclaringType.Assembly);
			}
			if (flag)
			{
				return false;
			}
			if (onlyVirtuals && !method.IsVirtual)
			{
				if (method.DeclaringType != typeof(object) && method.DeclaringType != typeof(MarshalByRefObject))
				{
					this.ProxyGenerationOptions.Hook.NonVirtualMemberNotification(this.targetType, method);
				}
				return false;
			}
			return (method.IsPublic || method.IsFamily || method.IsAssembly || method.IsFamilyOrAssembly) && method.DeclaringType != typeof(object) && method.DeclaringType != typeof(MarshalByRefObject) && this.ProxyGenerationOptions.Hook.ShouldInterceptMethod(this.targetType, method);
		}

		// Token: 0x0600014C RID: 332 RVA: 0x00006714 File Offset: 0x00005714
		protected MethodInfo[] CollectMethodsAndProperties(ClassEmitter emitter, Type targetType, out PropertyToGenerate[] propsToGenerate, out EventToGenerate[] eventsToGenerate)
		{
			bool onlyVirtuals = this.CanOnlyProxyVirtual();
			return this.CollectMethodsAndProperties(emitter, targetType, onlyVirtuals, out propsToGenerate, out eventsToGenerate);
		}

		// Token: 0x0600014D RID: 333 RVA: 0x00006734 File Offset: 0x00005734
		protected MethodInfo[] CollectMethodsAndProperties(ClassEmitter emitter, Type targetType, bool onlyVirtuals, out PropertyToGenerate[] propsToGenerate, out EventToGenerate[] eventsToGenerate)
		{
			ArrayList arrayList = new ArrayList();
			this.CollectMethodsToProxy(arrayList, targetType, onlyVirtuals);
			this.CollectPropertyMethodsToProxy(arrayList, targetType, onlyVirtuals, emitter, out propsToGenerate);
			this.CollectEventMethodsToProxy(arrayList, targetType, onlyVirtuals, emitter, out eventsToGenerate);
			return (MethodInfo[])arrayList.ToArray(typeof(MethodInfo));
		}

		// Token: 0x0600014E RID: 334 RVA: 0x00006780 File Offset: 0x00005780
		private void CollectEventMethodsToProxy(ArrayList methodList, Type type, bool onlyVirtuals, ClassEmitter emitter, out EventToGenerate[] eventsToGenerates)
		{
			if (type.IsInterface)
			{
				ArrayList arrayList = new ArrayList();
				arrayList.AddRange(this.CollectEvents(methodList, type, onlyVirtuals, emitter));
				Type[] array = type.FindInterfaces(new TypeFilter(this.NoFilter), null);
				foreach (Type type2 in array)
				{
					arrayList.AddRange(this.CollectEvents(methodList, type2, onlyVirtuals, emitter));
				}
				eventsToGenerates = (EventToGenerate[])arrayList.ToArray(typeof(EventToGenerate));
				return;
			}
			eventsToGenerates = this.CollectEvents(methodList, type, onlyVirtuals, emitter);
		}

		// Token: 0x0600014F RID: 335 RVA: 0x00006814 File Offset: 0x00005814
		private bool IsAccessible(MethodInfo method)
		{
			return method.IsPublic || method.IsFamily || method.IsFamilyAndAssembly || method.IsFamilyOrAssembly || (InternalsHelper.IsInternalToDynamicProxy(method.DeclaringType.Assembly) && method.IsAssembly);
		}

		// Token: 0x06000150 RID: 336 RVA: 0x00006860 File Offset: 0x00005860
		private bool HasGenericParameters(Type type)
		{
			if (type.IsGenericType)
			{
				Type[] genericArguments = type.GetGenericArguments();
				foreach (Type type2 in genericArguments)
				{
					if (type2.IsGenericParameter)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06000151 RID: 337 RVA: 0x000068A4 File Offset: 0x000058A4
		private bool NoFilter(Type type, object filterCriteria)
		{
			return true;
		}

		// Token: 0x06000152 RID: 338 RVA: 0x000068A8 File Offset: 0x000058A8
		private void CollectMethods(ArrayList methodsList, Type type, bool onlyVirtuals)
		{
			BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
			MethodInfo[] allInstanceMethods = MethodFinder.GetAllInstanceMethods(type, flags);
			foreach (MethodInfo methodInfo in allInstanceMethods)
			{
				if (methodInfo.IsFinal)
				{
					this.AddMethodToGenerateNewSlot(methodInfo);
				}
				else if ((!methodInfo.IsSpecialName || methodInfo.Name.StartsWith("let_")) && this.AcceptMethod(methodInfo, onlyVirtuals))
				{
					methodsList.Add(methodInfo);
				}
			}
		}

		// Token: 0x06000153 RID: 339 RVA: 0x00006918 File Offset: 0x00005918
		private EventToGenerate[] CollectEvents(ArrayList methodList, Type type, bool onlyVirtuals, ClassEmitter emitter)
		{
			ArrayList arrayList = new ArrayList();
			BindingFlags bindingAttr = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
			EventInfo[] events = type.GetEvents(bindingAttr);
			foreach (EventInfo eventInfo in events)
			{
				MethodInfo addMethod = eventInfo.GetAddMethod(true);
				MethodInfo removeMethod = eventInfo.GetRemoveMethod(true);
				bool flag = false;
				if (addMethod != null && this.IsAccessible(addMethod) && this.AcceptMethod(addMethod, onlyVirtuals))
				{
					flag = true;
					methodList.Add(addMethod);
				}
				if (removeMethod != null && this.IsAccessible(removeMethod) && this.AcceptMethod(removeMethod, onlyVirtuals))
				{
					flag = true;
					methodList.Add(removeMethod);
				}
				if (flag)
				{
					EventAttributes eventAttributes = this.ObtainEventAttributes(eventInfo);
					EventEmitter emitter2 = emitter.CreateEvent(eventInfo.Name, eventAttributes, eventInfo.EventHandlerType);
					EventToGenerate value = new EventToGenerate(emitter2, addMethod, removeMethod, eventAttributes);
					arrayList.Add(value);
				}
			}
			return (EventToGenerate[])arrayList.ToArray(typeof(EventToGenerate));
		}

		// Token: 0x06000154 RID: 340 RVA: 0x00006A08 File Offset: 0x00005A08
		private EventAttributes ObtainEventAttributes(EventInfo eventInfo)
		{
			return EventAttributes.None;
		}

		// Token: 0x06000155 RID: 341 RVA: 0x00006A0C File Offset: 0x00005A0C
		private PropertyToGenerate[] CollectProperties(ArrayList methodList, Type type, bool onlyVirtuals, ClassEmitter emitter)
		{
			ArrayList arrayList = new ArrayList();
			BindingFlags bindingAttr = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
			PropertyInfo[] properties = type.GetProperties(bindingAttr);
			foreach (PropertyInfo propertyInfo in properties)
			{
				bool flag2;
				bool flag = flag2 = false;
				MethodInfo methodInfo2;
				MethodInfo methodInfo = methodInfo2 = null;
				if (propertyInfo.CanRead)
				{
					methodInfo = propertyInfo.GetGetMethod(true);
					if (this.IsAccessible(methodInfo) && this.AcceptMethod(methodInfo, onlyVirtuals))
					{
						methodList.Add(methodInfo);
						flag = true;
					}
				}
				if (propertyInfo.CanWrite)
				{
					methodInfo2 = propertyInfo.GetSetMethod(true);
					if (this.IsAccessible(methodInfo2) && this.AcceptMethod(methodInfo2, onlyVirtuals))
					{
						methodList.Add(methodInfo2);
						flag2 = true;
					}
				}
				if (flag2 || flag)
				{
					PropertyAttributes attributes = this.ObtainPropertyAttributes(propertyInfo);
					PropertyEmitter emitter2 = emitter.CreateProperty(propertyInfo.Name, attributes, propertyInfo.PropertyType);
					PropertyToGenerate value = new PropertyToGenerate(flag, flag2, emitter2, methodInfo, methodInfo2);
					arrayList.Add(value);
				}
			}
			return (PropertyToGenerate[])arrayList.ToArray(typeof(PropertyToGenerate));
		}

		// Token: 0x06000156 RID: 342 RVA: 0x00006B14 File Offset: 0x00005B14
		private bool ShouldSkipAttributeReplication(Attribute attribute)
		{
			if (this.SpecialCaseAttributThatShouldNotBeReplicated(attribute))
			{
				return true;
			}
			object[] customAttributes = attribute.GetType().GetCustomAttributes(typeof(AttributeUsageAttribute), true);
			if (customAttributes.Length != 0)
			{
				AttributeUsageAttribute attributeUsageAttribute = (AttributeUsageAttribute)customAttributes[0];
				return attributeUsageAttribute.Inherited;
			}
			return true;
		}

		// Token: 0x06000157 RID: 343 RVA: 0x00006B59 File Offset: 0x00005B59
		protected void AddMethodToGenerateNewSlot(MethodInfo method)
		{
			this.generateNewSlot.Add(method);
		}

		// Token: 0x06000158 RID: 344 RVA: 0x00006B68 File Offset: 0x00005B68
		protected bool ShouldCreateNewSlot(MethodInfo method)
		{
			string b = method.ToString();
			foreach (object obj in this.generateNewSlot)
			{
				MethodInfo methodInfo = (MethodInfo)obj;
				if (methodInfo.ToString() == b)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000159 RID: 345 RVA: 0x00006BDC File Offset: 0x00005BDC
		protected virtual void ImplementGetObjectData(ClassEmitter emitter, FieldReference interceptorsField, Type[] interfaces)
		{
			if (interfaces == null)
			{
				interfaces = new Type[0];
			}
			Type[] types = new Type[]
			{
				typeof(string),
				typeof(bool),
				typeof(bool)
			};
			Type[] types2 = new Type[]
			{
				typeof(string),
				typeof(object)
			};
			MethodInfo method = typeof(SerializationInfo).GetMethod("AddValue", types2);
			ArgumentReference argumentReference = new ArgumentReference(typeof(SerializationInfo));
			ArgumentReference argumentReference2 = new ArgumentReference(typeof(StreamingContext));
			MethodEmitter methodEmitter = emitter.CreateMethod("GetObjectData", typeof(void), new ArgumentReference[]
			{
				argumentReference,
				argumentReference2
			});
			LocalReference localReference = methodEmitter.CodeBuilder.DeclareLocal(typeof(Type));
			methodEmitter.CodeBuilder.AddStatement(new AssignStatement(localReference, new MethodInvocationExpression(null, typeof(Type).GetMethod("GetType", types), new Expression[]
			{
				new ConstReference(typeof(ProxyObjectReference).AssemblyQualifiedName).ToExpression(),
				new ConstReference(1).ToExpression(),
				new ConstReference(0).ToExpression()
			})));
			methodEmitter.CodeBuilder.AddStatement(new ExpressionStatement(new MethodInvocationExpression(argumentReference, typeof(SerializationInfo).GetMethod("SetType"), new Expression[]
			{
				localReference.ToExpression()
			})));
			methodEmitter.CodeBuilder.AddStatement(new ExpressionStatement(new MethodInvocationExpression(argumentReference, method, new Expression[]
			{
				new ConstReference("__interceptors").ToExpression(),
				interceptorsField.ToExpression()
			})));
			LocalReference localReference2 = methodEmitter.CodeBuilder.DeclareLocal(typeof(string[]));
			methodEmitter.CodeBuilder.AddStatement(new AssignStatement(localReference2, new NewArrayExpression(interfaces.Length, typeof(string))));
			for (int i = 0; i < interfaces.Length; i++)
			{
				methodEmitter.CodeBuilder.AddStatement(new AssignArrayStatement(localReference2, i, new ConstReference(interfaces[i].AssemblyQualifiedName).ToExpression()));
			}
			methodEmitter.CodeBuilder.AddStatement(new ExpressionStatement(new MethodInvocationExpression(argumentReference, method, new Expression[]
			{
				new ConstReference("__interfaces").ToExpression(),
				localReference2.ToExpression()
			})));
			methodEmitter.CodeBuilder.AddStatement(new ExpressionStatement(new MethodInvocationExpression(argumentReference, method, new Expression[]
			{
				new ConstReference("__baseType").ToExpression(),
				new ConstReference(emitter.BaseType.AssemblyQualifiedName).ToExpression()
			})));
			methodEmitter.CodeBuilder.AddStatement(new ExpressionStatement(new MethodInvocationExpression(argumentReference, method, new Expression[]
			{
				new ConstReference("__proxyGenerationOptions").ToExpression(),
				this.proxyGenerationOptionsField.ToExpression()
			})));
			this.CustomizeGetObjectData(methodEmitter.CodeBuilder, argumentReference, argumentReference2);
			methodEmitter.CodeBuilder.AddStatement(new ReturnStatement());
		}

		// Token: 0x0600015A RID: 346 RVA: 0x00006F3A File Offset: 0x00005F3A
		protected virtual void CustomizeGetObjectData(AbstractCodeBuilder codebuilder, ArgumentReference arg1, ArgumentReference arg2)
		{
		}

		// Token: 0x0600015B RID: 347 RVA: 0x00006F3C File Offset: 0x00005F3C
		protected bool VerifyIfBaseImplementsGetObjectData(Type baseType)
		{
			if (!typeof(ISerializable).IsAssignableFrom(baseType))
			{
				return false;
			}
			MethodInfo method = baseType.GetMethod("GetObjectData", new Type[]
			{
				typeof(SerializationInfo),
				typeof(StreamingContext)
			});
			if (method == null)
			{
				return false;
			}
			if (!method.IsVirtual || method.IsFinal)
			{
				string message = string.Format("The type {0} implements ISerializable, but GetObjectData is not marked as virtual", baseType.FullName);
				throw new ArgumentException(message);
			}
			this.methodsToSkip.Add(method);
			this.serializationConstructor = baseType.GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[]
			{
				typeof(SerializationInfo),
				typeof(StreamingContext)
			}, null);
			if (this.serializationConstructor == null)
			{
				string message2 = string.Format("The type {0} implements ISerializable, but failed to provide a deserialization constructor", baseType.FullName);
				throw new ArgumentException(message2);
			}
			return true;
		}

		// Token: 0x0600015C RID: 348 RVA: 0x0000701F File Offset: 0x0000601F
		private bool SpecialCaseAttributThatShouldNotBeReplicated(Attribute attribute)
		{
			return attribute.GetType() == typeof(ComImportAttribute);
		}

		// Token: 0x0400005F RID: 95
		private static MethodInfo invocation_getArgumentsMethod = typeof(AbstractInvocation).GetMethod("get_Arguments");

		// Token: 0x04000060 RID: 96
		private readonly ModuleScope scope;

		// Token: 0x04000061 RID: 97
		private int nestedCounter;

		// Token: 0x04000062 RID: 98
		private int callbackCounter;

		// Token: 0x04000063 RID: 99
		private int fieldCount = 1;

		// Token: 0x04000064 RID: 100
		private FieldReference typeTokenField;

		// Token: 0x04000065 RID: 101
		private Hashtable method2TokenField = new Hashtable();

		// Token: 0x04000066 RID: 102
		private IList generateNewSlot = new ArrayList();

		// Token: 0x04000067 RID: 103
		protected IList methodsToSkip = new ArrayList();

		// Token: 0x04000068 RID: 104
		private ProxyGenerationOptions proxyGenerationOptions;

		// Token: 0x04000069 RID: 105
		private FieldReference proxyGenerationOptionsField;

		// Token: 0x0400006A RID: 106
		protected readonly Type targetType;

		// Token: 0x0400006B RID: 107
		protected ConstructorInfo serializationConstructor;

		// Token: 0x0400006C RID: 108
		[CompilerGenerated]
		private static Predicate<Type> <>9__CachedAnonymousMethodDelegate1;
	}
}
