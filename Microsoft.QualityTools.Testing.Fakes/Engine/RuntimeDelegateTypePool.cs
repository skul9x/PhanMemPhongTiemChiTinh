using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.QualityTools.Testing.Fakes.Utils;

namespace Microsoft.QualityTools.Testing.Fakes.Engine
{
	// Token: 0x02000008 RID: 8
	internal sealed class RuntimeDelegateTypePool
	{
		// Token: 0x0600000C RID: 12 RVA: 0x00002140 File Offset: 0x00000340
		public RuntimeDelegateTypePool()
		{
			Type typeFromHandle = typeof(FakesDelegates);
			foreach (Type type in typeFromHandle.GetNestedTypes(BindingFlags.Public))
			{
				if (ReflectionContract.IsDelegate(type))
				{
					this.AddDelegate(type);
				}
			}
			Type typeFromHandle2 = typeof(FakesExtensions);
			foreach (MethodInfo methodInfo in typeFromHandle2.GetMethods(BindingFlags.Static | BindingFlags.Public))
			{
				if (methodInfo.Name == "Uncurrify")
				{
					this.AddUncurryMethod(methodInfo);
				}
			}
		}

		// Token: 0x0600000D RID: 13 RVA: 0x000021F0 File Offset: 0x000003F0
		public bool AddDelegate(Type td)
		{
			MethodInfo method = td.GetMethod("Invoke", BindingFlags.Instance | BindingFlags.Public);
			return this.AddInvokeMethod(method);
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00002214 File Offset: 0x00000414
		public bool AddInvokeMethod(MethodInfo invokeMethod)
		{
			RuntimeDelegateTypePool.SignatureKey key = new RuntimeDelegateTypePool.SignatureKey(invokeMethod, false);
			if (!this.delegates.ContainsKey(key))
			{
				this.delegates.Add(key, invokeMethod);
				return true;
			}
			return false;
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00002248 File Offset: 0x00000448
		public DelegateInstantiationType TryGetDelegateType(Type declaringType, MethodBase method, bool useThisParameter, out Type delegateType, out MethodInfo invokeDelegateMethod)
		{
			MethodBase methodDefinition = ReflectionHelper.GetMethodDefinition(method);
			if (methodDefinition == null)
			{
				delegateType = null;
				invokeDelegateMethod = null;
				return DelegateInstantiationType.NotSupported;
			}
			RuntimeDelegateTypePool.SignatureKey key = new RuntimeDelegateTypePool.SignatureKey(methodDefinition, useThisParameter);
			MethodInfo invokeDefinition;
			if (!this.delegates.TryGetValue(key, out invokeDefinition))
			{
				delegateType = null;
				invokeDelegateMethod = null;
				return DelegateInstantiationType.NotFound;
			}
			if (RuntimeDelegateTypePool.TryCreateMatch(declaringType, method, useThisParameter, invokeDefinition, out delegateType, out invokeDelegateMethod))
			{
				return DelegateInstantiationType.Success;
			}
			delegateType = null;
			invokeDelegateMethod = null;
			return DelegateInstantiationType.NotSupported;
		}

		// Token: 0x06000010 RID: 16 RVA: 0x000022B0 File Offset: 0x000004B0
		private static bool TryCreateMatch(Type declaringType, MethodBase method, bool useThisParameter, MethodInfo invokeDefinition, out Type delegateType, out MethodInfo invokeMethod)
		{
			if (ReflectionHelper.GetMethodDefinition(method) == null)
			{
				delegateType = null;
				invokeMethod = null;
				return false;
			}
			Type returnType = ReflectionHelper.GetReturnType(method);
			bool flag = returnType == typeof(void);
			if (!RuntimeDelegateTypePool.IsTypeSupported(returnType) || flag == ReflectionHelper.GetReturnType(invokeDefinition).IsGenericParameter)
			{
				delegateType = null;
				invokeMethod = null;
				return false;
			}
			int num = (useThisParameter && !method.IsStatic) ? 1 : 0;
			ParameterInfo[] parameters = method.GetParameters();
			ParameterInfo[] parameters2 = invokeDefinition.GetParameters();
			if (parameters2.Length != parameters.Length + num)
			{
				delegateType = null;
				invokeMethod = null;
				return false;
			}
			Type[] array = Array.ConvertAll<ParameterInfo, Type>(parameters, (ParameterInfo p) => p.ParameterType);
			for (int i = 0; i < parameters.Length; i++)
			{
				ParameterInfo delegateParameter = parameters2[i + num];
				ParameterInfo parameter = parameters[i];
				Type parameterType = array[i];
				if (!RuntimeDelegateTypePool.IsParameterSupported(delegateParameter, parameter, parameterType))
				{
					delegateType = null;
					invokeMethod = null;
					return false;
				}
			}
			List<Type> list = new List<Type>(1 + parameters.Length + num);
			if (num > 0)
			{
				list.Add(RuntimeDelegateTypePool.GetInstantiationType(declaringType));
			}
			for (int j = 0; j < parameters.Length; j++)
			{
				list.Add(RuntimeDelegateTypePool.GetInstantiationType(array[j]));
			}
			if (!flag)
			{
				list.Add(RuntimeDelegateTypePool.GetInstantiationType(returnType));
			}
			invokeMethod = ReflectionHelper.Instantiate(invokeDefinition, list.ToArray(), Type.EmptyTypes);
			delegateType = invokeMethod.DeclaringType;
			return true;
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00002418 File Offset: 0x00000618
		private static Type GetInstantiationType(Type type)
		{
			switch (ReflectionHelper.GetTypeSpec(type))
			{
			case TypeSpec.SzArray:
			case TypeSpec.MdArray:
			case TypeSpec.ValueType:
			case TypeSpec.Class:
			case TypeSpec.GenericParameter:
				return type;
			case TypeSpec.Pointer:
			case TypeSpec.ManagedPointer:
				return type.GetElementType();
			default:
				return type;
			}
		}

		// Token: 0x06000012 RID: 18 RVA: 0x0000245C File Offset: 0x0000065C
		private static bool IsParameterSupported(ParameterInfo delegateParameter, ParameterInfo parameter, Type parameterType)
		{
			if (delegateParameter.IsOut != parameter.IsOut)
			{
				return false;
			}
			TypeSpec typeSpec = ReflectionHelper.GetTypeSpec(parameterType);
			if (ReflectionHelper.GetTypeSpec(delegateParameter.ParameterType) == TypeSpec.ManagedPointer != (typeSpec == TypeSpec.ManagedPointer))
			{
				return false;
			}
			switch (typeSpec)
			{
			case TypeSpec.SzArray:
			case TypeSpec.MdArray:
				return RuntimeDelegateTypePool.IsTypeSupported(parameterType.GetElementType());
			case TypeSpec.ManagedPointer:
				return RuntimeDelegateTypePool.IsTypeSupported(parameterType.GetElementType());
			case TypeSpec.ValueType:
			case TypeSpec.Class:
				return RuntimeDelegateTypePool.IsTypeSupported(parameterType);
			case TypeSpec.GenericParameter:
				return true;
			}
			return false;
		}

		// Token: 0x06000013 RID: 19 RVA: 0x000024E0 File Offset: 0x000006E0
		private static bool IsTypeSupported(Type parameterType)
		{
			switch (ReflectionHelper.GetTypeSpec(parameterType))
			{
			case TypeSpec.SzArray:
			case TypeSpec.MdArray:
				return RuntimeDelegateTypePool.IsTypeSupported(parameterType.GetElementType());
			case TypeSpec.ValueType:
			case TypeSpec.Class:
			case TypeSpec.GenericParameter:
				return parameterType != typeof(TypedReference);
			}
			return false;
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00002538 File Offset: 0x00000738
		public void AddUncurryMethod(MethodInfo method)
		{
			ParameterInfo[] parameters = method.GetParameters();
			Type parameterType = parameters[0].ParameterType;
			Type typeDefinition = ReflectionHelper.GetTypeDefinition(parameterType);
			this.uncurryMethods.Add(typeDefinition, method);
		}

		// Token: 0x06000015 RID: 21 RVA: 0x0000256C File Offset: 0x0000076C
		public bool TryGetUncurryMethod(Type receiverType, Type delegateType, out MethodInfo uncurryMethod)
		{
			Type typeDefinition = ReflectionHelper.GetTypeDefinition(delegateType);
			MethodInfo methodDefinition;
			if (typeDefinition != null && this.uncurryMethods.TryGetValue(typeDefinition, out methodDefinition))
			{
				Type[] genericArguments = delegateType.GetGenericArguments();
				Type[] array = new Type[1 + genericArguments.Length];
				array[0] = receiverType;
				genericArguments.CopyTo(array, 1);
				uncurryMethod = ReflectionHelper.Instantiate(methodDefinition, array);
				return true;
			}
			uncurryMethod = null;
			return false;
		}

		// Token: 0x04000006 RID: 6
		private readonly Dictionary<RuntimeDelegateTypePool.SignatureKey, MethodInfo> delegates = new Dictionary<RuntimeDelegateTypePool.SignatureKey, MethodInfo>();

		// Token: 0x04000007 RID: 7
		private readonly Dictionary<Type, MethodInfo> uncurryMethods = new Dictionary<Type, MethodInfo>();

		// Token: 0x02000009 RID: 9
		[StructLayout(LayoutKind.Auto)]
		private struct SignatureKey : IEquatable<RuntimeDelegateTypePool.SignatureKey>
		{
			// Token: 0x06000017 RID: 23 RVA: 0x000025C0 File Offset: 0x000007C0
			public SignatureKey(MethodBase invokeMethod, bool useThisParameter)
			{
				this.hasResult = (ReflectionHelper.GetReturnType(invokeMethod) != typeof(void));
				ParameterInfo[] parameters = invokeMethod.GetParameters();
				int num = 0;
				if (useThisParameter && !invokeMethod.IsStatic)
				{
					num = 1;
				}
				this.parameterSpecs = new byte[parameters.Length + num];
				if (num > 0)
				{
					this.parameterSpecs[0] = RuntimeDelegateTypePool.SignatureKey.Encode(false, false);
				}
				for (int i = 0; i < parameters.Length; i++)
				{
					ParameterInfo parameterInfo = parameters[i];
					bool isByRef = parameterInfo.ParameterType.IsByRef;
					bool isOut = parameterInfo.IsOut;
					this.parameterSpecs[i + num] = RuntimeDelegateTypePool.SignatureKey.Encode(isByRef, isOut);
				}
			}

			// Token: 0x06000018 RID: 24 RVA: 0x0000265B File Offset: 0x0000085B
			private static byte Encode(bool isByRef, bool isOut)
			{
				return (byte)((isByRef ? 1 : 0) | (isOut ? 4 : 2));
			}

			// Token: 0x06000019 RID: 25 RVA: 0x00002670 File Offset: 0x00000870
			public bool Equals(RuntimeDelegateTypePool.SignatureKey other)
			{
				if (other.hasResult != this.hasResult || other.parameterSpecs.Length != this.parameterSpecs.Length)
				{
					return false;
				}
				byte[] array = other.parameterSpecs;
				byte[] array2 = this.parameterSpecs;
				for (int i = 0; i < array.Length; i++)
				{
					if (array[i] != array2[i])
					{
						return false;
					}
				}
				return true;
			}

			// Token: 0x0600001A RID: 26 RVA: 0x000026C9 File Offset: 0x000008C9
			private static int Fold(int hash, byte value)
			{
				return hash * 16777619 ^ (int)value;
			}

			// Token: 0x0600001B RID: 27 RVA: 0x000026D4 File Offset: 0x000008D4
			public override int GetHashCode()
			{
				int num = this.hasResult ? 1 : 0;
				for (int i = 0; i < this.parameterSpecs.Length; i++)
				{
					num = RuntimeDelegateTypePool.SignatureKey.Fold(num, this.parameterSpecs[i]);
				}
				return num;
			}

			// Token: 0x04000009 RID: 9
			private const int FNV1_prime_32 = 16777619;

			// Token: 0x0400000A RID: 10
			private readonly bool hasResult;

			// Token: 0x0400000B RID: 11
			private readonly byte[] parameterSpecs;
		}
	}
}
