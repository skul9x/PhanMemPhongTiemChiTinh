using System;
using System.Diagnostics;
using System.Reflection;
using System.Reflection.Emit;
using Microsoft.QualityTools.Testing.Fakes.UnitTestIsolation;

namespace Microsoft.QualityTools.Testing.Fakes.Shims
{
	// Token: 0x020000F5 RID: 245
	public static class ShimBehaviors
	{
		// Token: 0x06000351 RID: 849 RVA: 0x000086F8 File Offset: 0x000068F8
		static ShimBehaviors()
		{
			ShimBehaviors.Clear();
		}

		// Token: 0x06000352 RID: 850 RVA: 0x00008700 File Offset: 0x00006900
		public static void Clear()
		{
			using (ShimRuntime.AcquireProtectingThreadContext())
			{
				ShimBehaviors.current = ShimBehaviors.NotImplemented;
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06000353 RID: 851 RVA: 0x0000873C File Offset: 0x0000693C
		public static IShimBehavior DefaultValue
		{
			get
			{
				if (ShimBehaviors._defaultValue == null)
				{
					using (ShimRuntime.AcquireProtectingThreadContext())
					{
						ShimBehaviors._defaultValue = new ShimBehaviors.DefaultValueBehavior();
					}
				}
				return ShimBehaviors._defaultValue;
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x06000354 RID: 852 RVA: 0x00008784 File Offset: 0x00006984
		public static IShimBehavior NotImplemented
		{
			get
			{
				if (ShimBehaviors._notImplemented == null)
				{
					using (ShimRuntime.AcquireProtectingThreadContext())
					{
						ShimBehaviors._notImplemented = new ShimBehaviors.NotImplementedBehavior();
					}
				}
				return ShimBehaviors._notImplemented;
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x06000355 RID: 853 RVA: 0x000087CC File Offset: 0x000069CC
		public static IShimBehavior Fallthrough
		{
			get
			{
				if (ShimBehaviors._fallthrough == null)
				{
					using (ShimRuntime.AcquireProtectingThreadContext())
					{
						ShimBehaviors._fallthrough = new ShimBehaviors.FallthroughBehavior();
					}
				}
				return ShimBehaviors._fallthrough;
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x06000356 RID: 854 RVA: 0x00008814 File Offset: 0x00006A14
		// (set) Token: 0x06000357 RID: 855 RVA: 0x0000884C File Offset: 0x00006A4C
		public static IShimBehavior Current
		{
			get
			{
				IShimBehavior result;
				using (ShimRuntime.AcquireProtectingThreadContext())
				{
					result = ShimBehaviors.current;
				}
				return result;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				using (ShimRuntime.AcquireProtectingThreadContext())
				{
					ShimBehaviors.current = value;
				}
			}
		}

		// Token: 0x06000358 RID: 856 RVA: 0x00008890 File Offset: 0x00006A90
		public static void BehaveAsNotImplemented()
		{
			ShimBehaviors.Current = ShimBehaviors.NotImplemented;
		}

		// Token: 0x06000359 RID: 857 RVA: 0x0000889C File Offset: 0x00006A9C
		public static void BehaveAsNotImplemented(Type type)
		{
			ShimBehaviors.AttachToType(type, ShimBehaviors.NotImplemented);
		}

		// Token: 0x0600035A RID: 858 RVA: 0x000088AA File Offset: 0x00006AAA
		public static void BehaveAsDefaultValue()
		{
			ShimBehaviors.Current = ShimBehaviors.DefaultValue;
		}

		// Token: 0x0600035B RID: 859 RVA: 0x000088B6 File Offset: 0x00006AB6
		public static void BehaveAsDefaultValue(Type type)
		{
			ShimBehaviors.AttachToType(type, ShimBehaviors.DefaultValue);
		}

		// Token: 0x0600035C RID: 860 RVA: 0x000088C4 File Offset: 0x00006AC4
		public static void BehaveAsFallthrough()
		{
			ShimBehaviors.Current = ShimBehaviors.Fallthrough;
		}

		// Token: 0x0600035D RID: 861 RVA: 0x000088D0 File Offset: 0x00006AD0
		public static void BehaveAsFallthrough(Type type)
		{
			ShimBehaviors.AttachToType(type, ShimBehaviors.Fallthrough);
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x0600035E RID: 862 RVA: 0x000088DE File Offset: 0x00006ADE
		public static IShimBehavior CurrentProxy
		{
			get
			{
				return ShimBehaviors.CurrentProxyShimBehavior.Instance;
			}
		}

		// Token: 0x0600035F RID: 863 RVA: 0x000088E8 File Offset: 0x00006AE8
		public static IDisposable AttachToType(Type type, IShimBehavior behavior)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			if (behavior == null)
			{
				throw new ArgumentNullException("behavior");
			}
			IDisposable result;
			using (ShimRuntime.AcquireProtectingThreadContext())
			{
				ShimBehaviors.ShimTypeDefinitionBehaviorClosure shimTypeDefinitionBehaviorClosure = new ShimBehaviors.ShimTypeDefinitionBehaviorClosure(type, behavior);
				result = shimTypeDefinitionBehaviorClosure;
			}
			return result;
		}

		// Token: 0x0400004A RID: 74
		private static IShimBehavior _defaultValue;

		// Token: 0x0400004B RID: 75
		private static IShimBehavior _notImplemented;

		// Token: 0x0400004C RID: 76
		private static IShimBehavior _fallthrough;

		// Token: 0x0400004D RID: 77
		private static IShimBehavior current;

		// Token: 0x020000F6 RID: 246
		private sealed class DefaultValueBehavior : ShimBehaviorBase
		{
			// Token: 0x06000360 RID: 864 RVA: 0x00008940 File Offset: 0x00006B40
			public DefaultValueBehavior() : base("Microsoft.QualityTools.Testing.Fakes.DelegateProxies.DefaultValues", "DefaultValue")
			{
			}

			// Token: 0x06000361 RID: 865 RVA: 0x00008954 File Offset: 0x00006B54
			protected override void EmitDelegateBody(Type delegateReturnType, ParameterInfo[] delegateParameters, MethodBuilder methodBuilder)
			{
				ILGenerator ilgenerator = methodBuilder.GetILGenerator();
				foreach (ParameterInfo parameterInfo in delegateParameters)
				{
					if (parameterInfo.IsOut)
					{
						ilgenerator.Emit(OpCodes.Ldarg, parameterInfo.Position);
						ilgenerator.Emit(OpCodes.Initobj, parameterInfo.ParameterType);
					}
				}
				if (delegateReturnType != null && delegateReturnType != typeof(void))
				{
					if (!delegateReturnType.IsValueType)
					{
						ilgenerator.Emit(OpCodes.Ldnull);
					}
					else
					{
						LocalBuilder local = ilgenerator.DeclareLocal(delegateReturnType);
						ilgenerator.Emit(OpCodes.Ldloca, local);
						ilgenerator.Emit(OpCodes.Initobj, delegateReturnType);
						ilgenerator.Emit(OpCodes.Ldloc, local);
					}
				}
				ilgenerator.Emit(OpCodes.Ret);
			}
		}

		// Token: 0x020000F7 RID: 247
		private sealed class NotImplementedBehavior : ShimBehaviorBase
		{
			// Token: 0x06000362 RID: 866 RVA: 0x00008A07 File Offset: 0x00006C07
			public NotImplementedBehavior() : base("Microsoft.QualityTools.Testing.Fakes.DelegateProxies.NotImplementeds", "NotImplemented")
			{
			}

			// Token: 0x06000363 RID: 867 RVA: 0x00008A1C File Offset: 0x00006C1C
			protected override void EmitDelegateBody(Type delegateReturnType, ParameterInfo[] delegateParameters, MethodBuilder methodBuilder)
			{
				ILGenerator ilgenerator = methodBuilder.GetILGenerator();
				ilgenerator.Emit(OpCodes.Newobj, ShimBehaviors.NotImplementedBehavior.Metadata.ShimNotImplementedExceptionCtor);
				ilgenerator.Emit(OpCodes.Throw);
			}

			// Token: 0x020000F8 RID: 248
			private static class Metadata
			{
				// Token: 0x0400004E RID: 78
				public static readonly ConstructorInfo ShimNotImplementedExceptionCtor = typeof(ShimNotImplementedException).GetConstructor(Type.EmptyTypes);
			}
		}

		// Token: 0x020000F9 RID: 249
		private sealed class FallthroughBehavior : IShimBehavior
		{
			// Token: 0x06000365 RID: 869 RVA: 0x00008A66 File Offset: 0x00006C66
			public bool TryGetShimMethod(MethodBase method, out Delegate shim)
			{
				shim = null;
				return false;
			}
		}

		// Token: 0x020000FA RID: 250
		private sealed class CurrentProxyShimBehavior : IShimBehavior
		{
			// Token: 0x06000367 RID: 871 RVA: 0x00008A74 File Offset: 0x00006C74
			private CurrentProxyShimBehavior()
			{
			}

			// Token: 0x06000368 RID: 872 RVA: 0x00008A7C File Offset: 0x00006C7C
			static CurrentProxyShimBehavior()
			{
				using (ShimRuntime.AcquireProtectingThreadContext())
				{
					ShimBehaviors.CurrentProxyShimBehavior.Instance = new ShimBehaviors.CurrentProxyShimBehavior();
				}
			}

			// Token: 0x06000369 RID: 873 RVA: 0x00008AB8 File Offset: 0x00006CB8
			public bool TryGetShimMethod(MethodBase method, out Delegate shim)
			{
				return ShimBehaviors.Current.TryGetShimMethod(method, out shim);
			}

			// Token: 0x0400004F RID: 79
			public static readonly IShimBehavior Instance;
		}

		// Token: 0x020000FB RID: 251
		[__DoNotInstrument]
		[DebuggerNonUserCode]
		private sealed class ShimTypeDefinitionBehaviorClosure : IDisposable
		{
			// Token: 0x0600036A RID: 874 RVA: 0x00008AC6 File Offset: 0x00006CC6
			public ShimTypeDefinitionBehaviorClosure(Type typeDefinition, IShimBehavior shimBehavior)
			{
				this.typeDefinition = typeDefinition;
				this.shimBehavior = shimBehavior;
				UnitTestIsolationRuntime.AttachFallbackBehavior(new DetourFactory(this.GetBehavior));
			}

			// Token: 0x0600036B RID: 875 RVA: 0x00008AF0 File Offset: 0x00006CF0
			public Delegate GetBehavior(object _receiver, MethodBase method)
			{
				Delegate result;
				using (ShimRuntime.AcquireProtectingThreadContext())
				{
					if (method == null)
					{
						throw new ArgumentNullException("method");
					}
					Type declaringType;
					Type type;
					Delegate @delegate;
					if ((declaringType = method.DeclaringType) != null && (type = (declaringType.IsGenericType ? declaringType.GetGenericTypeDefinition() : declaringType)) != null && type == this.typeDefinition && this.shimBehavior.TryGetShimMethod(method, out @delegate))
					{
						result = @delegate;
					}
					else
					{
						result = null;
					}
				}
				return result;
			}

			// Token: 0x0600036C RID: 876 RVA: 0x00008B70 File Offset: 0x00006D70
			public void Dispose()
			{
				using (ShimRuntime.AcquireProtectingThreadContext())
				{
					UnitTestIsolationRuntime.DetachFallbackBehavior(new DetourFactory(this.GetBehavior));
				}
			}

			// Token: 0x04000050 RID: 80
			private readonly Type typeDefinition;

			// Token: 0x04000051 RID: 81
			private readonly IShimBehavior shimBehavior;
		}
	}
}
