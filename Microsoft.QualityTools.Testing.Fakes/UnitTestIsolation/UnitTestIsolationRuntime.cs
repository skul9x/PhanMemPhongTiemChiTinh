using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.Contracts;
using System.Globalization;
using System.Reflection;
using System.Security.Permissions;
using System.Threading;
using Microsoft.QualityTools.Testing.Fakes.Utils;

namespace Microsoft.QualityTools.Testing.Fakes.UnitTestIsolation
{
	// Token: 0x0200010F RID: 271
	[DebuggerNonUserCode]
	public static class UnitTestIsolationRuntime
	{
		// Token: 0x17000050 RID: 80
		// (get) Token: 0x060003C4 RID: 964 RVA: 0x0000960D File Offset: 0x0000780D
		// (set) Token: 0x060003C5 RID: 965 RVA: 0x00009614 File Offset: 0x00007814
		public static IUnitTestIsolationInstrumentationProvider InstrumentationProvider
		{
			get
			{
				return UnitTestIsolationRuntime._instrumentationProvider;
			}
			[ReflectionPermission(SecurityAction.Demand, RestrictedMemberAccess = false)]
			set
			{
				if (UnitTestIsolationRuntime._instrumentationProvider != value)
				{
					UnitTestIsolationRuntime.ClearDetours();
					UnitTestIsolationRuntime._instrumentationProvider = value;
				}
			}
		}

		// Token: 0x060003C6 RID: 966 RVA: 0x0000962C File Offset: 0x0000782C
		internal static void InitializeUnitTestIsolationInstrumentationProvider()
		{
			if (UnitTestIsolationRuntime._instrumentationProvider == null)
			{
				IntelliTraceInstrumentationProvider intelliTraceInstrumentationProvider = new IntelliTraceInstrumentationProvider();
				intelliTraceInstrumentationProvider.Initialize();
				UnitTestIsolationRuntime._instrumentationProvider = intelliTraceInstrumentationProvider;
			}
		}

		// Token: 0x060003C7 RID: 967 RVA: 0x00009654 File Offset: 0x00007854
		[DebuggerNonUserCode]
		public static IDisposable AcquireProtectingThreadContext()
		{
			IUnitTestIsolationInstrumentationProvider instrumentationProvider = UnitTestIsolationRuntime._instrumentationProvider;
			if (instrumentationProvider != null)
			{
				return instrumentationProvider.AcquireProtectingThreadContext();
			}
			return null;
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x060003C8 RID: 968 RVA: 0x00009674 File Offset: 0x00007874
		public static bool IsThreadProtected
		{
			get
			{
				IUnitTestIsolationInstrumentationProvider instrumentationProvider = UnitTestIsolationRuntime._instrumentationProvider;
				return instrumentationProvider == null || instrumentationProvider.IsThreadProtected;
			}
		}

		// Token: 0x060003C9 RID: 969 RVA: 0x00009692 File Offset: 0x00007892
		[Conditional("DEBUG")]
		[System.Diagnostics.Contracts.Pure]
		private static void AssertInvariant()
		{
		}

		// Token: 0x060003CA RID: 970 RVA: 0x00009694 File Offset: 0x00007894
		[System.Diagnostics.Contracts.Pure]
		private static UnitTestIsolationRuntime.DetourDispatcherKey GetKey(MethodBase method)
		{
			return new UnitTestIsolationRuntime.DetourDispatcherKey(method);
		}

		// Token: 0x060003CB RID: 971 RVA: 0x0000969C File Offset: 0x0000789C
		[System.Diagnostics.Contracts.Pure]
		public static bool IsValidDetour(MethodBase method, Delegate detourDelegate)
		{
			if (method == null)
			{
				return false;
			}
			if (detourDelegate == null)
			{
				return false;
			}
			ParameterInfo[] parameters = method.GetParameters();
			int num = method.IsStatic ? 0 : 1;
			Type type = detourDelegate.GetType();
			MethodInfo method2 = type.GetMethod("Invoke", BindingFlags.Instance | BindingFlags.Public);
			ParameterInfo[] parameters2 = method2.GetParameters();
			if (parameters.Length + num != parameters2.Length)
			{
				return false;
			}
			if (num > 0 && !method.DeclaringType.IsAssignableFrom(parameters2[0].ParameterType))
			{
				return false;
			}
			for (int i = 0; i < parameters.Length; i++)
			{
				if (parameters[i].ParameterType != parameters2[i + num].ParameterType)
				{
					return false;
				}
			}
			return ReflectionHelper.GetReturnType(method) == method2.ReturnType;
		}

		// Token: 0x060003CC RID: 972 RVA: 0x00009749 File Offset: 0x00007949
		public static void ClearDetours()
		{
			if (UnitTestIsolationRuntime._dispatchers != null)
			{
				UnitTestIsolationRuntime.ProtectingClearDetours();
			}
		}

		// Token: 0x060003CD RID: 973 RVA: 0x00009758 File Offset: 0x00007958
		private static void ProtectingClearDetours()
		{
			using (UnitTestIsolationRuntime.AcquireProtectingThreadContext())
			{
				UnitTestIsolationRuntime.Internal.DetoursLock.AcquireWriterLock(-1);
				try
				{
					UnitTestIsolationRuntime._dispatchers = null;
					UnitTestIsolationRuntime._fallbackBehaviors = null;
				}
				finally
				{
					UnitTestIsolationRuntime.Internal.DetoursLock.ReleaseWriterLock();
				}
			}
		}

		// Token: 0x060003CE RID: 974 RVA: 0x000097B8 File Offset: 0x000079B8
		private static void AllocateDictionaries()
		{
			if (UnitTestIsolationRuntime._dispatchers == null)
			{
				UnitTestIsolationRuntime._dispatchers = new Dictionary<UnitTestIsolationRuntime.DetourDispatcherKey, UnitTestIsolationRuntime.DetourDispatcher>();
				UnitTestIsolationRuntime._fallbackBehaviors = new Dictionary<DetourFactory, UnitTestIsolationRuntime.DetourCallbackData>();
			}
		}

		// Token: 0x060003CF RID: 975 RVA: 0x000097D8 File Offset: 0x000079D8
		[ReflectionPermission(SecurityAction.Demand, RestrictedMemberAccess = false)]
		public static void AttachFallbackBehavior(DetourFactory fallbackBehavior)
		{
			if (fallbackBehavior == null)
			{
				throw new ArgumentNullException("fallbackBehavior");
			}
			using (UnitTestIsolationRuntime.AcquireProtectingThreadContext())
			{
				UnitTestIsolationRuntime.Internal.DetoursLock.AcquireWriterLock(-1);
				try
				{
					UnitTestIsolationRuntime.AllocateDictionaries();
					UnitTestIsolationRuntime.DetourCallbackData detourCallbackData;
					if (UnitTestIsolationRuntime._fallbackBehaviors.TryGetValue(fallbackBehavior, out detourCallbackData))
					{
						detourCallbackData.ReferenceCount++;
					}
					else
					{
						UnitTestIsolationRuntime._fallbackBehaviors.Add(fallbackBehavior, new UnitTestIsolationRuntime.DetourCallbackData());
						foreach (KeyValuePair<UnitTestIsolationRuntime.DetourDispatcherKey, UnitTestIsolationRuntime.DetourDispatcher> keyValuePair in UnitTestIsolationRuntime._dispatchers)
						{
							keyValuePair.Value.ClearFallbacks();
						}
					}
				}
				finally
				{
					UnitTestIsolationRuntime.Internal.DetoursLock.ReleaseWriterLock();
				}
			}
		}

		// Token: 0x060003D0 RID: 976 RVA: 0x000098B4 File Offset: 0x00007AB4
		public static void DetachFallbackBehavior(DetourFactory fallbackBehavior)
		{
			if (fallbackBehavior == null)
			{
				throw new ArgumentNullException("fallbackBehavior");
			}
			using (UnitTestIsolationRuntime.AcquireProtectingThreadContext())
			{
				UnitTestIsolationRuntime.Internal.DetoursLock.AcquireWriterLock(-1);
				try
				{
					UnitTestIsolationRuntime.AllocateDictionaries();
					UnitTestIsolationRuntime.DetourCallbackData detourCallbackData;
					if (UnitTestIsolationRuntime._fallbackBehaviors.TryGetValue(fallbackBehavior, out detourCallbackData) && --detourCallbackData.ReferenceCount == 0)
					{
						IEnumerable<KeyValuePair<object, MethodBase>> enumerable;
						if (detourCallbackData.TryGetMethods(out enumerable))
						{
							foreach (KeyValuePair<object, MethodBase> keyValuePair in enumerable)
							{
								UnitTestIsolationRuntime.DetachDetour(keyValuePair.Key, keyValuePair.Value);
							}
						}
						UnitTestIsolationRuntime._fallbackBehaviors.Remove(fallbackBehavior);
					}
				}
				finally
				{
					UnitTestIsolationRuntime.Internal.DetoursLock.ReleaseWriterLock();
				}
			}
		}

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x060003D1 RID: 977 RVA: 0x0000999C File Offset: 0x00007B9C
		// (remove) Token: 0x060003D2 RID: 978 RVA: 0x000099D0 File Offset: 0x00007BD0
		public static event Action<MethodBase> AttachedUnsupportedMethod;

		// Token: 0x060003D3 RID: 979 RVA: 0x00009A04 File Offset: 0x00007C04
		private static void OnAttachedUnsupportedMethod(MethodBase method)
		{
			Action<MethodBase> attachedUnsupportedMethod = UnitTestIsolationRuntime.AttachedUnsupportedMethod;
			if (attachedUnsupportedMethod != null)
			{
				UnitTestIsolationRuntime.InvokeEvent<MethodBase>(method, attachedUnsupportedMethod);
			}
		}

		// Token: 0x14000003 RID: 3
		// (add) Token: 0x060003D4 RID: 980 RVA: 0x00009A24 File Offset: 0x00007C24
		// (remove) Token: 0x060003D5 RID: 981 RVA: 0x00009A58 File Offset: 0x00007C58
		public static event Action<MethodBase> AttachedMethod;

		// Token: 0x060003D6 RID: 982 RVA: 0x00009A8C File Offset: 0x00007C8C
		private static void OnAttachedMethod(MethodBase method)
		{
			Action<MethodBase> attachedMethod = UnitTestIsolationRuntime.AttachedMethod;
			if (attachedMethod != null)
			{
				UnitTestIsolationRuntime.InvokeEvent<MethodBase>(method, attachedMethod);
			}
		}

		// Token: 0x14000004 RID: 4
		// (add) Token: 0x060003D7 RID: 983 RVA: 0x00009AAC File Offset: 0x00007CAC
		// (remove) Token: 0x060003D8 RID: 984 RVA: 0x00009AE0 File Offset: 0x00007CE0
		public static event Action<MethodBase> DetachedMethod;

		// Token: 0x060003D9 RID: 985 RVA: 0x00009B14 File Offset: 0x00007D14
		private static void OnDetachedMethod(MethodBase method)
		{
			Action<MethodBase> detachedMethod = UnitTestIsolationRuntime.DetachedMethod;
			if (detachedMethod != null)
			{
				UnitTestIsolationRuntime.InvokeEvent<MethodBase>(method, detachedMethod);
			}
		}

		// Token: 0x14000005 RID: 5
		// (add) Token: 0x060003DA RID: 986 RVA: 0x00009B34 File Offset: 0x00007D34
		// (remove) Token: 0x060003DB RID: 987 RVA: 0x00009B68 File Offset: 0x00007D68
		public static event DetourCallback AtDetour;

		// Token: 0x060003DC RID: 988 RVA: 0x00009B9C File Offset: 0x00007D9C
		private static void InvokeEvent<T>(T value, Action<T> eh)
		{
			Delegate[] invocationList = eh.GetInvocationList();
			Exception ex = null;
			foreach (Action<T> action in invocationList)
			{
				try
				{
					action(value);
				}
				catch (Exception ex2)
				{
					if (ex == null)
					{
						ex = ex2;
					}
				}
			}
			if (ex != null)
			{
				throw ex;
			}
		}

		// Token: 0x060003DD RID: 989 RVA: 0x00009BF4 File Offset: 0x00007DF4
		private static void CheckInstrumentation(MethodBase method)
		{
			IUnitTestIsolationInstrumentationProvider unitTestIsolationInstrumentationProvider = UnitTestIsolationRuntime.CheckInstrumentationProvider();
			if (!unitTestIsolationInstrumentationProvider.CanDetour(method))
			{
				UnitTestIsolationRuntime.OnAttachedUnsupportedMethod(method);
				throw new UnitTestIsolationException(string.Format(CultureInfo.CurrentCulture, FakesFrameworkResources.CannotBeInstrumented, new object[]
				{
					method.DeclaringType,
					method.Name
				}));
			}
		}

		// Token: 0x060003DE RID: 990 RVA: 0x00009C45 File Offset: 0x00007E45
		internal static void EnsureInstrumentationProvider()
		{
			UnitTestIsolationRuntime.CheckInstrumentationProvider();
		}

		// Token: 0x060003DF RID: 991 RVA: 0x00009C50 File Offset: 0x00007E50
		private static IUnitTestIsolationInstrumentationProvider CheckInstrumentationProvider()
		{
			IUnitTestIsolationInstrumentationProvider instrumentationProvider = UnitTestIsolationRuntime._instrumentationProvider;
			if (instrumentationProvider == null)
			{
				throw new UnitTestIsolationException(FakesFrameworkResources.DetourInstrumentationProviderNotSet);
			}
			if (instrumentationProvider != null && !instrumentationProvider.IsDetoursEnabled())
			{
				throw new UnitTestIsolationException(FakesFrameworkResources.DetoursAreNotEnabled);
			}
			return instrumentationProvider;
		}

		// Token: 0x060003E0 RID: 992 RVA: 0x00009C88 File Offset: 0x00007E88
		[ReflectionPermission(SecurityAction.Demand, RestrictedMemberAccess = false)]
		public static void AttachDetour(object optionalReceiver, MethodBase method, Delegate detourDelegate)
		{
			using (UnitTestIsolationRuntime.AcquireProtectingThreadContext())
			{
				UnitTestIsolationRuntime.ValidateMethod(method);
				if (optionalReceiver != null && method.IsStatic)
				{
					throw new ArgumentException(FakesFrameworkResources.OptionalReceiverShouldBeNullForStaticMethods);
				}
				if (detourDelegate == null)
				{
					throw new ArgumentNullException("detourDelegate");
				}
				if (!UnitTestIsolationRuntime.IsValidDetour(method, detourDelegate))
				{
					throw new ArgumentException(FakesFrameworkResources.IncompatibleMethodAndDetour);
				}
			}
			UnitTestIsolationRuntime.InternalAttachDetour(optionalReceiver, method, detourDelegate);
		}

		// Token: 0x060003E1 RID: 993 RVA: 0x00009D00 File Offset: 0x00007F00
		private static void ValidateMethod(MethodBase method)
		{
			if (method == null)
			{
				throw new ArgumentNullException("method");
			}
			if (method.IsAbstract)
			{
				throw new ArgumentException(FakesFrameworkResources.MustNotBeAbstract, "method");
			}
			if (method.ContainsGenericParameters)
			{
				throw new ArgumentException(FakesFrameworkResources.MustBeAFullyInstantiedMethod, "method");
			}
			if (method.CallingConvention == CallingConventions.VarArgs)
			{
				throw new ArgumentException(FakesFrameworkResources.MustNotUseTheVarargsCallingConvention, "method");
			}
			if (ReflectionHelper.IsExtern(method))
			{
				throw new ArgumentException(FakesFrameworkResources.MustNotBeExtern, "method");
			}
		}

		// Token: 0x060003E2 RID: 994 RVA: 0x00009D7C File Offset: 0x00007F7C
		private static Delegate InternalAttachDetour(object optionalReceiver, MethodBase method, Delegate detourDelegate)
		{
			using (UnitTestIsolationRuntime.AcquireProtectingThreadContext())
			{
				UnitTestIsolationRuntime.CheckInstrumentation(method);
				UnitTestIsolationRuntime.Internal.DetoursLock.AcquireWriterLock(-1);
				try
				{
					UnitTestIsolationRuntime.AllocateDictionaries();
					UnitTestIsolationRuntime.DetourDispatcherKey key = UnitTestIsolationRuntime.GetKey(method);
					UnitTestIsolationRuntime.DetourDispatcher detourDispatcher;
					if (!UnitTestIsolationRuntime._dispatchers.TryGetValue(key, out detourDispatcher))
					{
						detourDispatcher = (UnitTestIsolationRuntime._dispatchers[key] = new UnitTestIsolationRuntime.DetourDispatcher());
					}
					detourDispatcher.AddDetour(optionalReceiver, detourDelegate);
				}
				finally
				{
					UnitTestIsolationRuntime.Internal.DetoursLock.ReleaseWriterLock();
				}
				UnitTestIsolationRuntime.OnAttachedMethod(method);
			}
			return detourDelegate;
		}

		// Token: 0x060003E3 RID: 995 RVA: 0x00009E18 File Offset: 0x00008018
		public static void IgnoreDetour(MethodBase method)
		{
			using (UnitTestIsolationRuntime.AcquireProtectingThreadContext())
			{
				UnitTestIsolationRuntime.ValidateMethod(method);
				UnitTestIsolationRuntime.Internal.DetoursLock.AcquireWriterLock(-1);
				try
				{
					UnitTestIsolationRuntime.InternalIgnoreDetour(null, method);
				}
				finally
				{
					UnitTestIsolationRuntime.Internal.DetoursLock.ReleaseWriterLock();
				}
			}
		}

		// Token: 0x060003E4 RID: 996 RVA: 0x00009E78 File Offset: 0x00008078
		private static void InternalIgnoreDetour(object _receiver, MethodBase method)
		{
			UnitTestIsolationRuntime.AllocateDictionaries();
			UnitTestIsolationRuntime.DetourDispatcherKey key = UnitTestIsolationRuntime.GetKey(method);
			UnitTestIsolationRuntime.DetourDispatcher detourDispatcher;
			if (!UnitTestIsolationRuntime._dispatchers.TryGetValue(key, out detourDispatcher))
			{
				detourDispatcher = (UnitTestIsolationRuntime._dispatchers[key] = new UnitTestIsolationRuntime.DetourDispatcher());
			}
			detourDispatcher.AddDetour(_receiver, null);
		}

		// Token: 0x060003E5 RID: 997 RVA: 0x00009EBC File Offset: 0x000080BC
		public static void DetachDetour(object optionalReceiver, MethodBase method)
		{
			using (UnitTestIsolationRuntime.AcquireProtectingThreadContext())
			{
				UnitTestIsolationRuntime.ValidateMethod(method);
				UnitTestIsolationRuntime.Internal.DetoursLock.AcquireWriterLock(-1);
				try
				{
					UnitTestIsolationRuntime.DetourDispatcherKey key = UnitTestIsolationRuntime.GetKey(method);
					UnitTestIsolationRuntime.DetourDispatcher detourDispatcher;
					if (UnitTestIsolationRuntime._dispatchers != null && UnitTestIsolationRuntime._dispatchers.TryGetValue(key, out detourDispatcher) && detourDispatcher.RemoveDetour(optionalReceiver) && detourDispatcher.IsEmpty)
					{
						UnitTestIsolationRuntime._dispatchers.Remove(key);
						if (UnitTestIsolationRuntime._dispatchers.Count == 0)
						{
							UnitTestIsolationRuntime._dispatchers = null;
							UnitTestIsolationRuntime._fallbackBehaviors = null;
						}
					}
				}
				finally
				{
					UnitTestIsolationRuntime.Internal.DetoursLock.ReleaseWriterLock();
				}
				UnitTestIsolationRuntime.OnDetachedMethod(method);
			}
		}

		// Token: 0x060003E6 RID: 998 RVA: 0x00009F70 File Offset: 0x00008170
		[DebuggerNonUserCode]
		public static Delegate GetDetour(object optionalReceiver, MethodBase method)
		{
			if (UnitTestIsolationRuntime._dispatchers == null || UnitTestIsolationRuntime._instrumentationProvider == null)
			{
				return null;
			}
			Delegate result;
			using (UnitTestIsolationRuntime.AcquireProtectingThreadContext())
			{
				Delegate @delegate = UnitTestIsolationRuntime.InternalGetDetour(optionalReceiver, method);
				result = @delegate;
			}
			return result;
		}

		// Token: 0x060003E7 RID: 999 RVA: 0x00009FBC File Offset: 0x000081BC
		private static Delegate InternalGetDetour(object _receiver, MethodBase method)
		{
			Delegate @delegate = null;
			Dictionary<UnitTestIsolationRuntime.DetourDispatcherKey, UnitTestIsolationRuntime.DetourDispatcher> dispatchers = UnitTestIsolationRuntime._dispatchers;
			if (dispatchers != null)
			{
				UnitTestIsolationRuntime.Internal.DetoursLock.AcquireReaderLock(-1);
				try
				{
					dispatchers = UnitTestIsolationRuntime._dispatchers;
					if (dispatchers != null)
					{
						UnitTestIsolationRuntime.DetourDispatcherKey key = UnitTestIsolationRuntime.GetKey(method);
						UnitTestIsolationRuntime.DetourDispatcher detourDispatcher;
						if (dispatchers.TryGetValue(key, out detourDispatcher))
						{
							@delegate = detourDispatcher.GetDetour(_receiver);
						}
						else
						{
							detourDispatcher = null;
						}
						if (@delegate == null && UnitTestIsolationRuntime._fallbackBehaviors != null && (detourDispatcher == null || detourDispatcher.HasNoFallbackOrMethod(_receiver)))
						{
							@delegate = UnitTestIsolationRuntime.InternalGetFallbackDetour(_receiver, method);
						}
					}
				}
				finally
				{
					UnitTestIsolationRuntime.Internal.DetoursLock.ReleaseReaderLock();
				}
			}
			if (@delegate != null)
			{
				DetourCallback atDetour = UnitTestIsolationRuntime.AtDetour;
				if (atDetour != null)
				{
					atDetour(_receiver, method, @delegate);
				}
				UnitTestIsolationRuntime.DetourTarget = @delegate.Target;
			}
			return @delegate;
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x060003E8 RID: 1000 RVA: 0x0000A068 File Offset: 0x00008268
		// (set) Token: 0x060003E9 RID: 1001 RVA: 0x0000A06F File Offset: 0x0000826F
		public static object DetourTarget
		{
			get
			{
				return UnitTestIsolationRuntime.detourTarget;
			}
			set
			{
				UnitTestIsolationRuntime.detourTarget = value;
			}
		}

		// Token: 0x060003EA RID: 1002 RVA: 0x0000A078 File Offset: 0x00008278
		[DebuggerNonUserCode]
		public static Delegate GetDetourOrDefault(object optionalReceiver, MethodBase method)
		{
			if (method == null)
			{
				throw new ArgumentNullException("method");
			}
			if (UnitTestIsolationRuntime._dispatchers == null || UnitTestIsolationRuntime._instrumentationProvider == null)
			{
				return null;
			}
			Delegate result;
			using (UnitTestIsolationRuntime.AcquireProtectingThreadContext())
			{
				Delegate @delegate = UnitTestIsolationRuntime.InternalGetDetourOrDefault(optionalReceiver, method);
				result = @delegate;
			}
			return result;
		}

		// Token: 0x060003EB RID: 1003 RVA: 0x0000A0D0 File Offset: 0x000082D0
		private static Delegate InternalGetDetourOrDefault(object optionalReceiver, MethodBase method)
		{
			Delegate result = null;
			Dictionary<UnitTestIsolationRuntime.DetourDispatcherKey, UnitTestIsolationRuntime.DetourDispatcher> dispatchers = UnitTestIsolationRuntime._dispatchers;
			if (dispatchers != null)
			{
				UnitTestIsolationRuntime.Internal.DetoursLock.AcquireReaderLock(-1);
				try
				{
					dispatchers = UnitTestIsolationRuntime._dispatchers;
					if (dispatchers != null)
					{
						UnitTestIsolationRuntime.DetourDispatcherKey key = UnitTestIsolationRuntime.GetKey(method);
						UnitTestIsolationRuntime.DetourDispatcher detourDispatcher;
						if (dispatchers.TryGetValue(key, out detourDispatcher))
						{
							result = detourDispatcher.GetDetour(optionalReceiver);
						}
					}
				}
				finally
				{
					UnitTestIsolationRuntime.Internal.DetoursLock.ReleaseReaderLock();
				}
			}
			return result;
		}

		// Token: 0x060003EC RID: 1004 RVA: 0x0000A134 File Offset: 0x00008334
		[DebuggerNonUserCode]
		private static Delegate InternalGetFallbackDetour(object _receiver, MethodBase method)
		{
			Delegate result = null;
			UnitTestIsolationRuntime.DetourCallbackData detourCallbackData = null;
			Delegate @delegate = null;
			foreach (KeyValuePair<DetourFactory, UnitTestIsolationRuntime.DetourCallbackData> keyValuePair in UnitTestIsolationRuntime._fallbackBehaviors)
			{
				@delegate = keyValuePair.Key(_receiver, method);
				if (@delegate != null)
				{
					detourCallbackData = keyValuePair.Value;
					break;
				}
			}
			LockCookie lockCookie = UnitTestIsolationRuntime.Internal.DetoursLock.UpgradeToWriterLock(-1);
			try
			{
				if (detourCallbackData != null)
				{
					detourCallbackData.AddMethod(_receiver, method);
					result = UnitTestIsolationRuntime.InternalAttachDetour(_receiver, method, @delegate);
				}
				else
				{
					UnitTestIsolationRuntime.InternalIgnoreDetour(_receiver, method);
				}
			}
			finally
			{
				UnitTestIsolationRuntime.Internal.DetoursLock.DowngradeFromWriterLock(ref lockCookie);
			}
			return result;
		}

		// Token: 0x04000073 RID: 115
		private static IUnitTestIsolationInstrumentationProvider _instrumentationProvider;

		// Token: 0x04000074 RID: 116
		private static Dictionary<UnitTestIsolationRuntime.DetourDispatcherKey, UnitTestIsolationRuntime.DetourDispatcher> _dispatchers;

		// Token: 0x04000075 RID: 117
		private static Dictionary<DetourFactory, UnitTestIsolationRuntime.DetourCallbackData> _fallbackBehaviors;

		// Token: 0x0400007A RID: 122
		[ThreadStatic]
		private static object detourTarget;

		// Token: 0x02000110 RID: 272
		private static class Internal
		{
			// Token: 0x0400007B RID: 123
			public static readonly ReaderWriterLock DetoursLock = new ReaderWriterLock();
		}

		// Token: 0x02000111 RID: 273
		private struct DetourDispatcherKey
		{
			// Token: 0x060003EE RID: 1006 RVA: 0x0000A1F4 File Offset: 0x000083F4
			public DetourDispatcherKey(MethodBase method)
			{
				this.typeHandle = method.DeclaringType.TypeHandle.Value;
				this.methodHandle = method.MethodHandle.Value;
			}

			// Token: 0x0400007C RID: 124
			private readonly IntPtr methodHandle;

			// Token: 0x0400007D RID: 125
			private readonly IntPtr typeHandle;
		}

		// Token: 0x02000112 RID: 274
		private sealed class DetourCallbackData
		{
			// Token: 0x060003EF RID: 1007 RVA: 0x0000A22E File Offset: 0x0000842E
			public void AddMethod(object _receiver, MethodBase method)
			{
				if (this._methods == null)
				{
					this._methods = new List<KeyValuePair<object, MethodBase>>();
				}
				this._methods.Add(new KeyValuePair<object, MethodBase>(_receiver, method));
			}

			// Token: 0x060003F0 RID: 1008 RVA: 0x0000A255 File Offset: 0x00008455
			public bool TryGetMethods(out IEnumerable<KeyValuePair<object, MethodBase>> methods)
			{
				methods = this._methods;
				return methods != null;
			}

			// Token: 0x0400007E RID: 126
			public int ReferenceCount = 1;

			// Token: 0x0400007F RID: 127
			private List<KeyValuePair<object, MethodBase>> _methods;
		}

		// Token: 0x02000113 RID: 275
		private sealed class DetourDispatcher
		{
			// Token: 0x060003F2 RID: 1010 RVA: 0x0000A276 File Offset: 0x00008476
			public void AddDetour(object _receiver, Delegate _detour)
			{
				if (_receiver == null)
				{
					this._methodDetour = _detour;
					if (_detour == null)
					{
						this.ignoreStaticFallback = true;
						return;
					}
				}
				else
				{
					if (this._instanceDetours == null)
					{
						this._instanceDetours = new Dictionary<object, Delegate>(ObjectReferenceIdentity.Default);
					}
					this._instanceDetours[_receiver] = _detour;
				}
			}

			// Token: 0x060003F3 RID: 1011 RVA: 0x0000A2B4 File Offset: 0x000084B4
			[System.Diagnostics.Contracts.Pure]
			public bool HasNoFallbackOrMethod(object _receiver)
			{
				if (_receiver != null)
				{
					Delegate @delegate;
					if (this._instanceDetours != null && this._instanceDetours.TryGetValue(_receiver, out @delegate) && @delegate == null)
					{
						return false;
					}
				}
				else if (this.ignoreStaticFallback)
				{
					return false;
				}
				return this._methodDetour == null;
			}

			// Token: 0x060003F4 RID: 1012 RVA: 0x0000A2F4 File Offset: 0x000084F4
			public Delegate GetDetour(object _receiver)
			{
				Delegate result = null;
				if (_receiver == null || this._instanceDetours == null || !this._instanceDetours.TryGetValue(_receiver, out result))
				{
					result = this._methodDetour;
				}
				return result;
			}

			// Token: 0x060003F5 RID: 1013 RVA: 0x0000A326 File Offset: 0x00008526
			public bool RemoveDetour(object _receiver)
			{
				if (_receiver == null)
				{
					this._methodDetour = null;
					return true;
				}
				if (this._instanceDetours != null && this._instanceDetours.Remove(_receiver))
				{
					if (this._instanceDetours.Count == 0)
					{
						this._instanceDetours = null;
					}
					return true;
				}
				return false;
			}

			// Token: 0x17000053 RID: 83
			// (get) Token: 0x060003F6 RID: 1014 RVA: 0x0000A361 File Offset: 0x00008561
			public bool IsEmpty
			{
				get
				{
					return this._methodDetour == null && this._instanceDetours == null;
				}
			}

			// Token: 0x060003F7 RID: 1015 RVA: 0x0000A378 File Offset: 0x00008578
			public void ClearFallbacks()
			{
				this.ignoreStaticFallback = false;
				if (this._instanceDetours != null)
				{
					List<object> list = null;
					foreach (KeyValuePair<object, Delegate> keyValuePair in this._instanceDetours)
					{
						if (keyValuePair.Value == null)
						{
							if (list == null)
							{
								list = new List<object>();
							}
							list.Add(keyValuePair.Key);
						}
					}
					if (list != null)
					{
						foreach (object key in list)
						{
							this._instanceDetours.Remove(key);
						}
					}
				}
			}

			// Token: 0x04000080 RID: 128
			private bool ignoreStaticFallback;

			// Token: 0x04000081 RID: 129
			private Delegate _methodDetour;

			// Token: 0x04000082 RID: 130
			private Dictionary<object, Delegate> _instanceDetours;
		}
	}
}
