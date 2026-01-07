using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Globalization;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using Microsoft.QualityTools.Testing.Fakes.Engine;
using Microsoft.QualityTools.Testing.Fakes.Utils;

namespace Microsoft.QualityTools.Testing.Fakes.Shims
{
	// Token: 0x0200001C RID: 28
	public abstract class ShimBehaviorBase : IShimBehavior
	{
		// Token: 0x0600006A RID: 106 RVA: 0x00002F40 File Offset: 0x00001140
		protected ShimBehaviorBase(string assemblyName, string typeNameSuffix)
		{
			this.delegates = new Dictionary<Type, Delegate>();
			AssemblyName assemblyName2 = new AssemblyName(assemblyName);
			this.assembly = AppDomain.CurrentDomain.DefineDynamicAssembly(assemblyName2, AssemblyBuilderAccess.Run);
			this.module = this.assembly.DefineDynamicModule(assemblyName2.Name + ".dll", false);
			this.typeNameSuffix = typeNameSuffix;
		}

		// Token: 0x0600006B RID: 107 RVA: 0x00002FA0 File Offset: 0x000011A0
		protected TDelegate CreateDelegate<TDelegate>()
		{
			TDelegate result;
			using (ShimRuntime.AcquireProtectingThreadContext())
			{
				Delegate @delegate;
				if (!this.TryCreateDelegate(typeof(TDelegate), out @delegate))
				{
					throw new NotSupportedException(string.Format(CultureInfo.InvariantCulture, "could not generate a delegate for {0}", new object[]
					{
						typeof(TDelegate)
					}));
				}
				result = (TDelegate)((object)@delegate);
			}
			return result;
		}

		// Token: 0x0600006C RID: 108 RVA: 0x00003018 File Offset: 0x00001218
		protected bool TryCreateDelegate(Type delegateType, out Delegate @delegate)
		{
			bool result;
			using (ShimRuntime.AcquireProtectingThreadContext())
			{
				lock (this)
				{
					@delegate = null;
					result = (delegateType != null && ReflectionContract.IsDelegate(delegateType) && this.TryCreateDelegateProtected(delegateType, out @delegate));
				}
			}
			return result;
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00003080 File Offset: 0x00001280
		private bool TryCreateDelegateProtected(Type delegateType, out Delegate @delegate)
		{
			if (!this.delegates.TryGetValue(delegateType, out @delegate))
			{
				try
				{
					@delegate = this.CreateDelegateUncached(delegateType);
				}
				catch (Exception)
				{
					@delegate = null;
				}
				this.delegates[delegateType] = @delegate;
			}
			return @delegate != null;
		}

		// Token: 0x0600006E RID: 110 RVA: 0x000030DC File Offset: 0x000012DC
		private Delegate CreateDelegateUncached(Type delegateType)
		{
			MethodInfo method = delegateType.GetMethod("Invoke", BindingFlags.Instance | BindingFlags.Public);
			string text = Guid.NewGuid().ToString();
			string text2 = "$" + delegateType.Name + this.typeNameSuffix + text;
			if (text2.Length >= 1024)
			{
				text2 = string.Format(CultureInfo.InvariantCulture, text2.Substring(0, 100), new object[]
				{
					text
				});
			}
			TypeBuilder typeBuilder = this.module.DefineType(text2, TypeAttributes.Abstract | TypeAttributes.Sealed);
			typeBuilder.SetCustomAttribute(new CustomAttributeBuilder(ShimBehaviorBase.Metadata.CompilerGeneratedAttributeCtor, new object[0]));
			typeBuilder.SetCustomAttribute(new CustomAttributeBuilder(ShimBehaviorBase.Metadata.__InstrumentAttributeCtor, new object[0]));
			Type returnType = method.ReturnType;
			ParameterInfo[] parameters = method.GetParameters();
			Type[] parameterTypes = Array.ConvertAll<ParameterInfo, Type>(parameters, (ParameterInfo p) => p.ParameterType);
			MethodBuilder methodBuilder = typeBuilder.DefineMethod(method.Name, MethodAttributes.FamANDAssem | MethodAttributes.Family | MethodAttributes.Static, method.ReturnType, parameterTypes);
			if (returnType != typeof(void))
			{
				methodBuilder.DefineParameter(0, method.ReturnParameter.Attributes, method.ReturnParameter.Name);
			}
			for (int i = 0; i < parameters.Length; i++)
			{
				ParameterInfo parameterInfo = parameters[i];
				methodBuilder.DefineParameter(i + 1, parameterInfo.Attributes, parameterInfo.Name);
			}
			this.EmitDelegateBody(returnType, parameters, methodBuilder);
			Type type = typeBuilder.CreateType();
			MethodInfo method2 = type.GetMethod("Invoke", BindingFlags.Static | BindingFlags.Public);
			return Delegate.CreateDelegate(delegateType, method2);
		}

		// Token: 0x0600006F RID: 111
		protected abstract void EmitDelegateBody(Type delegateReturnType, ParameterInfo[] delegateParameters, MethodBuilder methodBuilder);

		// Token: 0x06000070 RID: 112 RVA: 0x00003274 File Offset: 0x00001474
		public bool TryGetShimMethod(MethodBase method, out Delegate shim)
		{
			if (method == null)
			{
				throw new ArgumentNullException("method");
			}
			Type declaringType;
			Type delegateType;
			MethodInfo methodInfo;
			Delegate @delegate;
			if (ReflectionHelper.TryGetDeclaringType(method, out declaringType) && ShimBehaviorBase.delegatePool.TryGetDelegateType(declaringType, method, true, out delegateType, out methodInfo) == DelegateInstantiationType.Success && this.TryCreateDelegate(delegateType, out @delegate))
			{
				shim = @delegate;
				return shim != null;
			}
			shim = null;
			return false;
		}

		// Token: 0x0400001E RID: 30
		private readonly string typeNameSuffix;

		// Token: 0x0400001F RID: 31
		private readonly Dictionary<Type, Delegate> delegates;

		// Token: 0x04000020 RID: 32
		private readonly AssemblyBuilder assembly;

		// Token: 0x04000021 RID: 33
		private readonly ModuleBuilder module;

		// Token: 0x04000022 RID: 34
		private static readonly RuntimeDelegateTypePool delegatePool = new RuntimeDelegateTypePool();

		// Token: 0x0200001D RID: 29
		private static class Metadata
		{
			// Token: 0x04000024 RID: 36
			public const string DelegateName = "Invoke";

			// Token: 0x04000025 RID: 37
			public static readonly ConstructorInfo CompilerGeneratedAttributeCtor = typeof(CompilerGeneratedAttribute).GetConstructor(Type.EmptyTypes);

			// Token: 0x04000026 RID: 38
			public static readonly ConstructorInfo __InstrumentAttributeCtor = typeof(__InstrumentAttribute).GetConstructor(Type.EmptyTypes);
		}
	}
}
