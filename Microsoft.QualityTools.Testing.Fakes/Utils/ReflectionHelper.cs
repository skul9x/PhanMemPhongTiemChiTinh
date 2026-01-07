using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace Microsoft.QualityTools.Testing.Fakes.Utils
{
	// Token: 0x020000E7 RID: 231
	internal static class ReflectionHelper
	{
		// Token: 0x06000318 RID: 792 RVA: 0x00007DC8 File Offset: 0x00005FC8
		[System.Diagnostics.Contracts.Pure]
		public static MethodBase GetMethodDefinition(MethodBase methodBase)
		{
			MethodInfo methodInfo = methodBase as MethodInfo;
			if (methodInfo != null && methodInfo.IsGenericMethod)
			{
				return methodInfo.GetGenericMethodDefinition();
			}
			return methodBase;
		}

		// Token: 0x06000319 RID: 793 RVA: 0x00007DF0 File Offset: 0x00005FF0
		[System.Diagnostics.Contracts.Pure]
		public static Type GetReturnType(MethodBase method)
		{
			MethodInfo methodInfo = method as MethodInfo;
			if (methodInfo != null)
			{
				return methodInfo.ReturnType;
			}
			return typeof(void);
		}

		// Token: 0x0600031A RID: 794 RVA: 0x00007E18 File Offset: 0x00006018
		[System.Diagnostics.Contracts.Pure]
		public static TypeSpec GetTypeSpec(Type parameterType)
		{
			if (parameterType.IsArray)
			{
				if (parameterType.GetArrayRank() > 1)
				{
					return TypeSpec.MdArray;
				}
				return TypeSpec.SzArray;
			}
			else
			{
				if (parameterType.IsValueType)
				{
					return TypeSpec.ValueType;
				}
				if (parameterType.IsGenericParameter)
				{
					return TypeSpec.GenericParameter;
				}
				if (parameterType.IsPointer)
				{
					return TypeSpec.Pointer;
				}
				if (parameterType.IsByRef)
				{
					return TypeSpec.ManagedPointer;
				}
				if (parameterType.IsClass || parameterType.IsInterface)
				{
					return TypeSpec.Class;
				}
				return TypeSpec.Class;
			}
		}

		// Token: 0x0600031B RID: 795 RVA: 0x00007E75 File Offset: 0x00006075
		[System.Diagnostics.Contracts.Pure]
		public static Type GetTypeDefinition(Type type)
		{
			if (type.IsGenericType)
			{
				return type.GetGenericTypeDefinition();
			}
			return type;
		}

		// Token: 0x0600031C RID: 796 RVA: 0x00007E87 File Offset: 0x00006087
		public static MethodInfo Instantiate(MethodInfo methodDefinition, Type[] genericMethodArguments)
		{
			if (genericMethodArguments.Length == 0)
			{
				return methodDefinition;
			}
			return methodDefinition.MakeGenericMethod(genericMethodArguments);
		}

		// Token: 0x0600031D RID: 797 RVA: 0x00007E98 File Offset: 0x00006098
		public static MethodInfo Instantiate(MethodInfo methodDefinition, Type[] genericTypeArguments, Type[] genericMethodArguments)
		{
			if (genericTypeArguments.Length == 0)
			{
				if (genericMethodArguments.Length == 0)
				{
					return methodDefinition;
				}
				return methodDefinition.MakeGenericMethod(genericMethodArguments);
			}
			else
			{
				Type type = methodDefinition.DeclaringType.MakeGenericType(genericTypeArguments);
				BindingFlags bindingAttr = (methodDefinition.IsStatic ? BindingFlags.Static : BindingFlags.Instance) | (methodDefinition.IsPublic ? BindingFlags.Public : BindingFlags.NonPublic);
				MethodInfo method = type.GetMethod(methodDefinition.Name, bindingAttr);
				if (genericMethodArguments.Length == 0)
				{
					return method;
				}
				return method.MakeGenericMethod(genericMethodArguments);
			}
		}

		// Token: 0x0600031E RID: 798 RVA: 0x00007EFE File Offset: 0x000060FE
		public static Type[] GetGenericTypeArguments(Type type)
		{
			if (type.IsGenericType)
			{
				return type.GetGenericArguments();
			}
			return Type.EmptyTypes;
		}

		// Token: 0x0600031F RID: 799 RVA: 0x00007F14 File Offset: 0x00006114
		[System.Diagnostics.Contracts.Pure]
		public static bool TryGetDeclaringType(MethodBase method, out Type declaringType)
		{
			declaringType = method.DeclaringType;
			return declaringType != null;
		}

		// Token: 0x06000320 RID: 800 RVA: 0x00007F28 File Offset: 0x00006128
		[System.Diagnostics.Contracts.Pure]
		public static bool TryGetMethod(Type type, string name, BindingFlags flags, Type[] parameterTypes, out MethodBase method)
		{
			try
			{
				if (name == ".ctor" || name == ".cctor")
				{
					method = type.GetConstructor(flags, null, parameterTypes, null);
				}
				else
				{
					method = type.GetMethod(name, flags, null, parameterTypes, null);
				}
			}
			catch (AmbiguousMatchException)
			{
				method = null;
			}
			return method != null;
		}

		// Token: 0x06000321 RID: 801 RVA: 0x00007F90 File Offset: 0x00006190
		private static MethodInfo GetRootDefinition(MethodInfo methodInfo)
		{
			bool flag = false;
			do
			{
				methodInfo = ReflectionHelper.GetBaseDefinition(methodInfo, out flag);
			}
			while (!flag);
			return methodInfo;
		}

		// Token: 0x06000322 RID: 802 RVA: 0x00007FB0 File Offset: 0x000061B0
		private static MethodInfo GetBaseDefinition(MethodInfo methodInfo, out bool wasBaseDefinitionAlready)
		{
			if (methodInfo.DeclaringType.IsValueType)
			{
				methodInfo = ReflectionHelper.RebuildMethodInfo(methodInfo);
			}
			MethodInfo baseDefinition = ReflectionHelper.GetBaseDefinition(methodInfo);
			if (baseDefinition != null && ReflectionHelper.GetMetadataTokenOrZero(baseDefinition) == ReflectionHelper.GetMetadataTokenOrZero(methodInfo) && baseDefinition.Module == methodInfo.Module)
			{
				wasBaseDefinitionAlready = true;
				return baseDefinition;
			}
			wasBaseDefinitionAlready = false;
			return baseDefinition;
		}

		// Token: 0x06000323 RID: 803 RVA: 0x00008004 File Offset: 0x00006204
		private static MethodInfo GetBaseDefinition(MethodInfo methodInfo)
		{
			MethodInfo baseDefinition;
			try
			{
				baseDefinition = methodInfo.GetBaseDefinition();
			}
			catch (ArgumentException)
			{
				baseDefinition = ReflectionHelper.GetBaseDefinition(ReflectionHelper.RebuildMethodInfo(methodInfo));
			}
			catch (Exception)
			{
				baseDefinition = ReflectionHelper.GetBaseDefinition(ReflectionHelper.RebuildMethodInfo(methodInfo));
			}
			return baseDefinition;
		}

		// Token: 0x06000324 RID: 804 RVA: 0x00008058 File Offset: 0x00006258
		private static MethodInfo RebuildMethodInfo(MethodInfo methodInfo)
		{
			Type declaringType = methodInfo.DeclaringType;
			int metadataTokenOrZero = ReflectionHelper.GetMetadataTokenOrZero(methodInfo);
			if (metadataTokenOrZero != 0)
			{
				methodInfo = (MethodInfo)methodInfo.Module.ResolveMethod(metadataTokenOrZero, (declaringType == null || !ReflectionContract.IsGenericType(declaringType)) ? Type.EmptyTypes : methodInfo.GetGenericArguments(), (!methodInfo.IsGenericMethod) ? Type.EmptyTypes : methodInfo.GetGenericArguments());
			}
			return methodInfo;
		}

		// Token: 0x06000325 RID: 805 RVA: 0x000080B8 File Offset: 0x000062B8
		public static int GetMetadataTokenOrZero(MemberInfo memberInfo)
		{
			int result;
			try
			{
				result = memberInfo.MetadataToken;
			}
			catch (InvalidOperationException)
			{
				result = 0;
			}
			return result;
		}

		// Token: 0x06000326 RID: 806 RVA: 0x000080E4 File Offset: 0x000062E4
		public static MethodInfo VTableLookup(Type targetType, MethodInfo runtimeMethod)
		{
			MethodInfo methodInfo = (MethodInfo)ReflectionHelper.GetMethodDefinition(runtimeMethod);
			MethodInfo methodInfo2 = ReflectionHelper.vTableLookup(targetType, methodInfo);
			if (methodInfo != runtimeMethod)
			{
				methodInfo2 = methodInfo2.MakeGenericMethod(runtimeMethod.GetGenericArguments());
			}
			return methodInfo2;
		}

		// Token: 0x06000327 RID: 807 RVA: 0x00008118 File Offset: 0x00006318
		private static MethodInfo vTableLookup(Type me, MethodInfo method)
		{
			Type declaringType = method.DeclaringType;
			if (!ReflectionContract.IsInterface(declaringType))
			{
				Dictionary<ReflectionHelper.ModuleToken, MethodInfo> dictionary = new Dictionary<ReflectionHelper.ModuleToken, MethodInfo>();
				for (Type type = me; type != null; type = type.BaseType)
				{
					foreach (MethodInfo methodInfo in type.GetMethods(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
					{
						if (methodInfo.IsVirtual)
						{
							MethodInfo rootDefinition = ReflectionHelper.GetRootDefinition(methodInfo);
							ReflectionHelper.ModuleToken key = new ReflectionHelper.ModuleToken(rootDefinition.Module, rootDefinition.MetadataToken);
							if (!dictionary.ContainsKey(key))
							{
								dictionary[key] = methodInfo;
							}
						}
					}
				}
				MethodInfo rootDefinition2 = ReflectionHelper.GetRootDefinition(method);
				ReflectionHelper.ModuleToken key2 = new ReflectionHelper.ModuleToken(rootDefinition2.Module, rootDefinition2.MetadataToken);
				return dictionary[key2];
			}
			Dictionary<int, MethodInfo> dictionary2 = ReflectionHelper.ComputeInterfaceMapping(declaringType, me);
			if (dictionary2 == null)
			{
				return method;
			}
			int metadataToken = method.MetadataToken;
			return dictionary2[metadataToken];
		}

		// Token: 0x06000328 RID: 808 RVA: 0x000081F8 File Offset: 0x000063F8
		private static Dictionary<int, MethodInfo> ComputeInterfaceMapping(Type declaringType, Type me)
		{
			Dictionary<int, MethodInfo> result;
			try
			{
				InterfaceMapping interfaceMap = me.GetInterfaceMap(declaringType);
				Dictionary<int, MethodInfo> dictionary = new Dictionary<int, MethodInfo>();
				for (int i = 0; i < interfaceMap.InterfaceMethods.Length; i++)
				{
					MethodInfo methodInfo = interfaceMap.InterfaceMethods[i];
					int metadataToken = methodInfo.MetadataToken;
					dictionary[metadataToken] = interfaceMap.TargetMethods[i];
				}
				result = dictionary;
			}
			catch (ArgumentException)
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000329 RID: 809 RVA: 0x00008268 File Offset: 0x00006468
		[System.Diagnostics.Contracts.Pure]
		public static bool IsExtern(MethodBase method)
		{
			MethodAttributes attributes = method.Attributes;
			if ((attributes & (MethodAttributes.PinvokeImpl | MethodAttributes.UnmanagedExport)) != MethodAttributes.PrivateScope)
			{
				return true;
			}
			MethodImplAttributes methodImplementationFlags = method.GetMethodImplementationFlags();
			if ((methodImplementationFlags & (MethodImplAttributes)4101) != MethodImplAttributes.IL)
			{
				return true;
			}
			MethodImplAttribute methodImplAttribute = Attribute.GetCustomAttribute(method, typeof(MethodImplAttribute)) as MethodImplAttribute;
			return methodImplAttribute != null && (methodImplAttribute.Value & (MethodImplOptions.Unmanaged | MethodImplOptions.InternalCall)) != (MethodImplOptions)0;
		}

		// Token: 0x020000E8 RID: 232
		private struct ModuleToken : IEquatable<ReflectionHelper.ModuleToken>
		{
			// Token: 0x0600032A RID: 810 RVA: 0x000082C3 File Offset: 0x000064C3
			public ModuleToken(Module module, int token)
			{
				this.Module = module;
				this.Token = token;
			}

			// Token: 0x0600032B RID: 811 RVA: 0x000082D3 File Offset: 0x000064D3
			public override int GetHashCode()
			{
				return this.Token;
			}

			// Token: 0x0600032C RID: 812 RVA: 0x000082DB File Offset: 0x000064DB
			public bool Equals(ReflectionHelper.ModuleToken other)
			{
				return this.Module == other.Module && this.Token == other.Token;
			}

			// Token: 0x04000039 RID: 57
			public readonly Module Module;

			// Token: 0x0400003A RID: 58
			public readonly int Token;
		}
	}
}
