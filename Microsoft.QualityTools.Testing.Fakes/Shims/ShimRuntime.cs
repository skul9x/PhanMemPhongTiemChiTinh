using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.Contracts;
using System.Globalization;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using System.Threading;
using Microsoft.QualityTools.Testing.Fakes.Engine;
using Microsoft.QualityTools.Testing.Fakes.Instances;
using Microsoft.QualityTools.Testing.Fakes.UnitTestIsolation;
using Microsoft.QualityTools.Testing.Fakes.Utils;

namespace Microsoft.QualityTools.Testing.Fakes.Shims
{
	// Token: 0x020000DF RID: 223
	[__DoNotInstrument]
	[DebuggerNonUserCode]
	public static class ShimRuntime
	{
		// Token: 0x060002B5 RID: 693 RVA: 0x000069AA File Offset: 0x00004BAA
		static ShimRuntime()
		{
			UnitTestIsolationRuntime.AttachedUnsupportedMethod += ShimRuntime.RaiseShimNotSupported;
		}

		// Token: 0x060002B6 RID: 694 RVA: 0x000069D1 File Offset: 0x00004BD1
		[DebuggerNonUserCode]
		private static void RaiseShimNotSupported(MethodBase method)
		{
			throw new ShimNotSupportedException((method.DeclaringType != null) ? method.DeclaringType.ToString() : method.Module.ToString());
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x060002B7 RID: 695 RVA: 0x000069F8 File Offset: 0x00004BF8
		public static bool HasContext
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			get
			{
				return ShimRuntime.gcontext > 0;
			}
		}

		// Token: 0x060002B8 RID: 696 RVA: 0x00006A02 File Offset: 0x00004C02
		public static IDisposable AcquireProtectingThreadContext()
		{
			return UnitTestIsolationRuntime.AcquireProtectingThreadContext();
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060002B9 RID: 697 RVA: 0x00006A09 File Offset: 0x00004C09
		public static bool IsThreadProtected
		{
			get
			{
				return UnitTestIsolationRuntime.IsThreadProtected;
			}
		}

		// Token: 0x060002BA RID: 698 RVA: 0x00006A10 File Offset: 0x00004C10
		internal static void EnsureContext()
		{
			if (!ShimRuntime.HasContext)
			{
				throw new ShimInvalidOperationException(FakesFrameworkResources.ShimsContextNotCreated);
			}
			UnitTestIsolationRuntime.EnsureInstrumentationProvider();
		}

		// Token: 0x060002BB RID: 699 RVA: 0x00006A2C File Offset: 0x00004C2C
		internal static IDisposable CreateContext()
		{
			IDisposable result;
			try
			{
				UnitTestIsolationRuntime.InitializeUnitTestIsolationInstrumentationProvider();
				UnitTestIsolationRuntime.EnsureInstrumentationProvider();
				using (UnitTestIsolationRuntime.AcquireProtectingThreadContext())
				{
					result = new ShimRuntime.Context();
				}
			}
			catch (Exception data)
			{
				FakesTraceSources.Runtime.TraceData(TraceEventType.Error, 0, data);
				throw;
			}
			return result;
		}

		// Token: 0x060002BC RID: 700 RVA: 0x00006A88 File Offset: 0x00004C88
		public static object CreateUninitializedInstance(Type runtimeType)
		{
			object result;
			using (UnitTestIsolationRuntime.AcquireProtectingThreadContext())
			{
				if (runtimeType == null)
				{
					throw new ArgumentNullException("runtimeType");
				}
				if (runtimeType.IsAbstract)
				{
					throw new ShimInvalidOperationException(FakesFrameworkResources.CannotInstantiateAbstractType + runtimeType.ToString());
				}
				object uninitializedObject = FormatterServices.GetUninitializedObject(runtimeType);
				GC.SuppressFinalize(uninitializedObject);
				result = uninitializedObject;
			}
			return result;
		}

		// Token: 0x060002BD RID: 701 RVA: 0x00006AF4 File Offset: 0x00004CF4
		public static T CreateUninitializedInstance<T>() where T : class
		{
			return (T)((object)ShimRuntime.CreateUninitializedInstance(typeof(T)));
		}

		// Token: 0x060002BE RID: 702 RVA: 0x00006B0C File Offset: 0x00004D0C
		public static void RegisterStateCleaner(FakesDelegates.Action stateCleaner)
		{
			using (UnitTestIsolationRuntime.AcquireProtectingThreadContext())
			{
				if (stateCleaner == null)
				{
					throw new ArgumentNullException("stateCleaner");
				}
				lock (ShimRuntime.syncLock)
				{
					ShimRuntime.stateCleaners.Add(stateCleaner);
				}
			}
		}

		// Token: 0x060002BF RID: 703 RVA: 0x00006B78 File Offset: 0x00004D78
		public static void SetShimPublicInstance(Delegate optionalStub, Type receiverType, object optionalReceiver, string name, Type returnType, params Type[] parameterTypes)
		{
			using (UnitTestIsolationRuntime.AcquireProtectingThreadContext())
			{
				ShimRuntime.SetShim(optionalStub, receiverType, optionalReceiver, name, ShimBinding.PublicInstance, returnType, parameterTypes);
			}
		}

		// Token: 0x060002C0 RID: 704 RVA: 0x00006BB8 File Offset: 0x00004DB8
		public static void SetShimNonPublicInstance(Delegate optionalStub, Type receiverType, object optionalReceiver, string name, Type returnType, params Type[] parameterTypes)
		{
			using (UnitTestIsolationRuntime.AcquireProtectingThreadContext())
			{
				ShimRuntime.SetShim(optionalStub, receiverType, optionalReceiver, name, ShimBinding.NonPublicInstance, returnType, parameterTypes);
			}
		}

		// Token: 0x060002C1 RID: 705 RVA: 0x00006BF8 File Offset: 0x00004DF8
		public static void SetShimPublicStatic(Delegate optionalStub, Type receiverType, string name, Type returnType, params Type[] parameterTypes)
		{
			using (UnitTestIsolationRuntime.AcquireProtectingThreadContext())
			{
				ShimRuntime.SetShim(optionalStub, receiverType, null, name, ShimBinding.PublicStatic, returnType, parameterTypes);
			}
		}

		// Token: 0x060002C2 RID: 706 RVA: 0x00006C38 File Offset: 0x00004E38
		public static void SetShimNonPublicStatic(Delegate optionalStub, Type receiverType, string name, Type returnType, params Type[] parameterTypes)
		{
			using (UnitTestIsolationRuntime.AcquireProtectingThreadContext())
			{
				ShimRuntime.SetShim(optionalStub, receiverType, null, name, ShimBinding.NonPublicStatic, returnType, parameterTypes);
			}
		}

		// Token: 0x060002C3 RID: 707 RVA: 0x00006C78 File Offset: 0x00004E78
		private static void SetShim(Delegate optionalStub, Type receiverType, object optionalReceiver, string name, ShimBinding flags, Type returnType, params Type[] parameterTypes)
		{
			MethodBase method;
			if (ShimRuntime.TryResolveMethod(name, flags, receiverType, returnType, parameterTypes, out method))
			{
				ShimRuntime.SetShimMethod(optionalStub, optionalReceiver, method);
				return;
			}
			throw new ShimOutdatedException("could not resolve method " + name);
		}

		// Token: 0x060002C4 RID: 708 RVA: 0x00006CB8 File Offset: 0x00004EB8
		private static bool TryResolveMethod(string name, ShimBinding flags, Type receiverTypeEx, Type returnTypeEx, Type[] parameterTypeExs, out MethodBase method)
		{
			if (!ReflectionHelper.TryGetMethod(receiverTypeEx, name, (BindingFlags)flags, parameterTypeExs, out method))
			{
				Type typeDefinition = ReflectionHelper.GetTypeDefinition(receiverTypeEx);
				foreach (MethodInfo methodInfo in typeDefinition.GetMethods((BindingFlags)flags))
				{
					ParameterInfo[] parameters = methodInfo.GetParameters();
					if (!methodInfo.IsGenericMethod && methodInfo.Name == name && parameters.Length == parameterTypeExs.Length)
					{
						method = ReflectionHelper.Instantiate(methodInfo, ReflectionHelper.GetGenericTypeArguments(receiverTypeEx), Type.EmptyTypes);
						Type[] right = Array.ConvertAll<ParameterInfo, Type>(parameters, (ParameterInfo p) => p.ParameterType);
						if (returnTypeEx.Equals(ReflectionHelper.GetReturnType(method)) && ShimRuntime.AreEqual(parameterTypeExs, right))
						{
							break;
						}
					}
				}
			}
			return method != null;
		}

		// Token: 0x060002C5 RID: 709 RVA: 0x00006D8C File Offset: 0x00004F8C
		private static bool AreEqual(Type[] left, Type[] right)
		{
			if (left.Length != right.Length)
			{
				return false;
			}
			for (int i = 0; i < left.Length; i++)
			{
				if (!left[i].Equals(right[i]))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x060002C6 RID: 710 RVA: 0x00006DC4 File Offset: 0x00004FC4
		public static void SetGenericShimPublicInstance(Delegate optionalStub, Type receiverType, object optionalReceiver, string name, Type[] genericMethodArguments, Type returnType, params Type[] parameterTypes)
		{
			using (UnitTestIsolationRuntime.AcquireProtectingThreadContext())
			{
				ShimRuntime.SetGenericShim(optionalStub, receiverType, optionalReceiver, name, ShimBinding.PublicInstance, genericMethodArguments, returnType, parameterTypes);
			}
		}

		// Token: 0x060002C7 RID: 711 RVA: 0x00006E04 File Offset: 0x00005004
		public static void SetGenericShimPublicStatic(Delegate optionalStub, Type receiverType, string name, Type[] genericMethodArguments, Type returnType, params Type[] parameterTypes)
		{
			using (UnitTestIsolationRuntime.AcquireProtectingThreadContext())
			{
				ShimRuntime.SetGenericShim(optionalStub, receiverType, null, name, ShimBinding.PublicStatic, genericMethodArguments, returnType, parameterTypes);
			}
		}

		// Token: 0x060002C8 RID: 712 RVA: 0x00006E44 File Offset: 0x00005044
		public static void SetGenericShimNonPublicInstance(Delegate optionalStub, Type receiverType, object optionalReceiver, string name, Type[] genericMethodArguments, Type returnType, params Type[] parameterTypes)
		{
			using (UnitTestIsolationRuntime.AcquireProtectingThreadContext())
			{
				ShimRuntime.SetGenericShim(optionalStub, receiverType, optionalReceiver, name, ShimBinding.NonPublicInstance, genericMethodArguments, returnType, parameterTypes);
			}
		}

		// Token: 0x060002C9 RID: 713 RVA: 0x00006E84 File Offset: 0x00005084
		public static void SetGenericShimNonPublicStatic(Delegate optionalStub, Type receiverType, string name, Type[] genericMethodArguments, Type returnType, params Type[] parameterTypes)
		{
			using (UnitTestIsolationRuntime.AcquireProtectingThreadContext())
			{
				ShimRuntime.SetGenericShim(optionalStub, receiverType, null, name, ShimBinding.NonPublicStatic, genericMethodArguments, returnType, parameterTypes);
			}
		}

		// Token: 0x060002CA RID: 714 RVA: 0x00006ECC File Offset: 0x000050CC
		private static void SetGenericShim(Delegate optionalStub, Type receiverType, object optionalReceiver, string name, ShimBinding flags, Type[] genericMethodArguments, Type returnType, params Type[] parameterTypes)
		{
			int num = genericMethodArguments.Length;
			foreach (MethodInfo methodInfo in receiverType.GetMethods((BindingFlags)flags))
			{
				ParameterInfo[] parameters = methodInfo.GetParameters();
				if (methodInfo.Name == name && parameters.Length == parameterTypes.Length && methodInfo.GetGenericArguments().Length == num)
				{
					MethodInfo methodInfo2 = ReflectionHelper.Instantiate(methodInfo, genericMethodArguments);
					Type[] right = Array.ConvertAll<ParameterInfo, Type>(methodInfo2.GetParameters(), (ParameterInfo p) => p.ParameterType);
					if (returnType.Equals(ReflectionHelper.GetReturnType(methodInfo2)) && ShimRuntime.AreEqual(parameterTypes, right))
					{
						ShimRuntime.SetShimMethod(optionalStub, optionalReceiver, methodInfo2);
						return;
					}
				}
			}
			throw new ShimOutdatedException("could not resolve method " + name);
		}

		// Token: 0x060002CB RID: 715 RVA: 0x00006FA4 File Offset: 0x000051A4
		public static void SetShim(Delegate optionalStub, object optionalReceiver, MethodBase method)
		{
			using (UnitTestIsolationRuntime.AcquireProtectingThreadContext())
			{
				ShimRuntime.ValidateReceiverAndMethod(optionalReceiver, method);
				ShimRuntime.SetShimMethod(optionalStub, optionalReceiver, method);
			}
		}

		// Token: 0x060002CC RID: 716 RVA: 0x00006FE4 File Offset: 0x000051E4
		public static Delegate GetShim(object optionalReceiver, MethodBase method)
		{
			Delegate shimMethod;
			using (UnitTestIsolationRuntime.AcquireProtectingThreadContext())
			{
				ShimRuntime.ValidateReceiverAndMethod(optionalReceiver, method);
				shimMethod = ShimRuntime.GetShimMethod(optionalReceiver, method);
			}
			return shimMethod;
		}

		// Token: 0x060002CD RID: 717 RVA: 0x00007024 File Offset: 0x00005224
		private static void ValidateReceiverAndMethod(object optionalReceiver, MethodBase method)
		{
			if (method == null)
			{
				throw new ArgumentNullException("method");
			}
			if (method.IsAbstract)
			{
				throw new ArgumentException(FakesFrameworkResources.MethodIsAbstract, "method");
			}
			if (method.IsGenericMethodDefinition)
			{
				throw new ArgumentException(FakesFrameworkResources.MethodMustBeAFullyInstantiated, "method");
			}
			if (method.IsStatic && method.IsConstructor)
			{
				throw new ArgumentException(FakesFrameworkResources.MethodIsAStaticConstructor, "method");
			}
			if (optionalReceiver != null && method.IsStatic)
			{
				throw new ArgumentException(FakesFrameworkResources.StaticMethodCannotBeDispatchedToInstances, "method");
			}
			Type declaringType = method.DeclaringType;
			if (declaringType != null && declaringType.IsGenericTypeDefinition)
			{
				throw new ArgumentException(FakesFrameworkResources.MethodMustBeAFullyInstantiated, "method");
			}
		}

		// Token: 0x060002CE RID: 718 RVA: 0x000070CC File Offset: 0x000052CC
		private static void SetShimMethod(Delegate optionalStub, object optionalReceiver, MethodBase method)
		{
			ShimRuntime.EnsureContext();
			ShimRuntime.OnShimmedMethod(optionalStub, optionalReceiver, method);
			if (optionalStub == null)
			{
				UnitTestIsolationRuntime.DetachDetour(optionalReceiver, method);
				return;
			}
			UnitTestIsolationRuntime.AttachDetour(optionalReceiver, method, optionalStub);
		}

		// Token: 0x060002CF RID: 719 RVA: 0x000070F0 File Offset: 0x000052F0
		private static Delegate GetShimMethod(object _receiver, MethodBase method)
		{
			ShimRuntime.EnsureContext();
			Delegate detourOrDefault = UnitTestIsolationRuntime.GetDetourOrDefault(_receiver, method);
			IUncurrifier uncurrifier = detourOrDefault as IUncurrifier;
			if (uncurrifier != null)
			{
				return uncurrifier.InnerDelegate;
			}
			return detourOrDefault;
		}

		// Token: 0x14000001 RID: 1
		// (add) Token: 0x060002D0 RID: 720 RVA: 0x0000711C File Offset: 0x0000531C
		// (remove) Token: 0x060002D1 RID: 721 RVA: 0x00007150 File Offset: 0x00005350
		public static event EventHandler<ShimMethodShimmedEventArgs> ShimmedMethod;

		// Token: 0x060002D2 RID: 722 RVA: 0x00007184 File Offset: 0x00005384
		private static void OnShimmedMethod(Delegate _stub, object _receiver, MethodBase method)
		{
			EventHandler<ShimMethodShimmedEventArgs> shimmedMethod = ShimRuntime.ShimmedMethod;
			if (shimmedMethod != null)
			{
				shimmedMethod(null, new ShimMethodShimmedEventArgs(_stub, _receiver, method));
			}
		}

		// Token: 0x060002D3 RID: 723 RVA: 0x000071A9 File Offset: 0x000053A9
		public static void ClearCache()
		{
			ShimRuntime.BindCompiler.ClearCache();
		}

		// Token: 0x060002D4 RID: 724 RVA: 0x000071B0 File Offset: 0x000053B0
		public static void Clear()
		{
			using (UnitTestIsolationRuntime.AcquireProtectingThreadContext())
			{
				lock (ShimRuntime.syncLock)
				{
					UnitTestIsolationRuntime.ClearDetours();
					InstancedPool.Clear();
					ShimBehaviors.Clear();
					ShimRuntime.CleanAndResetState();
				}
			}
		}

		// Token: 0x060002D5 RID: 725 RVA: 0x00007214 File Offset: 0x00005414
		private static void CleanAndResetState()
		{
			foreach (FakesDelegates.Action action in ShimRuntime.stateCleaners)
			{
				action();
			}
			ShimRuntime.stateCleaners.Clear();
		}

		// Token: 0x060002D6 RID: 726 RVA: 0x00007270 File Offset: 0x00005470
		public static void Bind<TShimmed, TShim, TBound>(TShim shim, TBound bound) where TShimmed : class, TBound where TShim : ShimBase<TShimmed> where TBound : class
		{
			MethodInfo methodInfo = null;
			using (UnitTestIsolationRuntime.AcquireProtectingThreadContext())
			{
				if (shim == null)
				{
					throw new ArgumentNullException("shim");
				}
				if (bound == null)
				{
					throw new ArgumentNullException("bound");
				}
				Type type = bound.GetType();
				if (ReflectionHelper.GetTypeSpec(type) == TypeSpec.SzArray)
				{
					Type typeFromHandle = typeof(TShim);
					Type typeFromHandle2 = typeof(TShimmed);
					Type typeFromHandle3 = typeof(TBound);
					methodInfo = ReflectionHelper.Instantiate(ShimRuntime.Metadata.BindArrayMethodDefinition, new Type[]
					{
						typeFromHandle2,
						typeFromHandle,
						typeFromHandle3,
						type.GetElementType()
					});
				}
			}
			if (methodInfo != null)
			{
				methodInfo.Invoke(null, new object[]
				{
					shim,
					bound
				});
				return;
			}
			ShimRuntime.BindNonArray<TShimmed, TShim, TBound>(shim, bound);
		}

		// Token: 0x060002D7 RID: 727 RVA: 0x00007364 File Offset: 0x00005564
		private static void BindNonArray<TShimmed, TShim, TBound>(TShim shim, TBound bound) where TShimmed : class, TBound where TShim : ShimBase<TShimmed> where TBound : class
		{
			using (UnitTestIsolationRuntime.AcquireProtectingThreadContext())
			{
				Type typeFromHandle = typeof(TShim);
				Type typeFromHandle2 = typeof(TShimmed);
				Type typeFromHandle3 = typeof(TBound);
				ShimRuntime.BindCompiler.Bind<TShimmed>(typeFromHandle, typeFromHandle2, typeFromHandle3, shim, bound);
			}
		}

		// Token: 0x060002D8 RID: 728 RVA: 0x000073C8 File Offset: 0x000055C8
		internal static void AttachBehavior(ref ShimInstanceBehaviorClosure _behavior, object receiver, Type _targetType, IShimBehavior shimBehavior)
		{
			IShimBehavior shimBehavior2 = (_behavior == null) ? null : _behavior.ShimBehavior;
			Type type;
			if (_behavior == null || !_behavior.TryGetTargetType(out type))
			{
				type = null;
			}
			if (shimBehavior2 != shimBehavior || type != _targetType)
			{
				if (_behavior != null)
				{
					UnitTestIsolationRuntime.DetachFallbackBehavior(new DetourFactory(_behavior.GetBehavior));
				}
				if (shimBehavior == null)
				{
					_behavior = null;
					return;
				}
				_behavior = new ShimInstanceBehaviorClosure(receiver, _targetType, shimBehavior);
				UnitTestIsolationRuntime.AttachFallbackBehavior(new DetourFactory(_behavior.GetBehavior));
			}
		}

		// Token: 0x0400002A RID: 42
		private static readonly object syncLock = new object();

		// Token: 0x0400002B RID: 43
		private static readonly List<FakesDelegates.Action> stateCleaners = new List<FakesDelegates.Action>();

		// Token: 0x0400002C RID: 44
		private static int gcontext;

		// Token: 0x020000E0 RID: 224
		[__DoNotInstrument]
		[DebuggerNonUserCode]
		private sealed class Context : IDisposable
		{
			// Token: 0x060002DB RID: 731 RVA: 0x00007436 File Offset: 0x00005636
			public Context()
			{
				Interlocked.Increment(ref ShimRuntime.gcontext);
			}

			// Token: 0x060002DC RID: 732 RVA: 0x0000744C File Offset: 0x0000564C
			public void Dispose()
			{
				if (!this.disposed)
				{
					this.disposed = true;
					using (UnitTestIsolationRuntime.AcquireProtectingThreadContext())
					{
						Interlocked.Decrement(ref ShimRuntime.gcontext);
						ShimRuntime.Clear();
					}
				}
			}

			// Token: 0x04000030 RID: 48
			private bool disposed;
		}

		// Token: 0x020000E1 RID: 225
		internal static class Metadata
		{
			// Token: 0x04000031 RID: 49
			public static readonly MethodInfo BindArrayMethodDefinition = typeof(ShimRuntime.BindRuntime).GetMethod("BindArray", BindingFlags.Static | BindingFlags.Public);
		}

		// Token: 0x020000E2 RID: 226
		[DebuggerNonUserCode]
		[__Instrument]
		private static class BindRuntime
		{
			// Token: 0x060002DE RID: 734 RVA: 0x000074BC File Offset: 0x000056BC
			public static void BindArray<TShimmed, TShim, TBound, T>(TShim shim, TBound bound) where TShimmed : class, TBound where TShim : ShimBase<TShimmed> where TBound : class
			{
				T[] array = (T[])((object)bound);
				TBound bound2 = (TBound)((object)new ShimRuntime.BindRuntime.InstrumentedArray<T>(array));
				ShimRuntime.Bind<TShimmed, TShim, TBound>(shim, bound2);
			}

			// Token: 0x020000E3 RID: 227
			[DebuggerDisplay("{Array}")]
			[__Instrument]
			[DebuggerNonUserCode]
			public sealed class InstrumentedArray<T> : IList<T>, ICollection<T>, IEnumerable<T>, IList, ICollection, IEnumerable, ICloneable
			{
				// Token: 0x060002DF RID: 735 RVA: 0x000074E8 File Offset: 0x000056E8
				public InstrumentedArray(T[] array)
				{
					this.Array = array;
				}

				// Token: 0x060002E0 RID: 736 RVA: 0x000074F8 File Offset: 0x000056F8
				int IList<!0>.IndexOf(T item)
				{
					IList<T> array = this.Array;
					return array.IndexOf(item);
				}

				// Token: 0x060002E1 RID: 737 RVA: 0x00007514 File Offset: 0x00005714
				void IList<!0>.Insert(int index, T item)
				{
					IList<T> array = this.Array;
					array.Insert(index, item);
				}

				// Token: 0x060002E2 RID: 738 RVA: 0x00007530 File Offset: 0x00005730
				void IList<!0>.RemoveAt(int index)
				{
					IList<T> array = this.Array;
					array.RemoveAt(index);
				}

				// Token: 0x1700002C RID: 44
				T IList<!0>.this[int index]
				{
					get
					{
						return this.Array[index];
					}
					set
					{
						this.Array[index] = value;
					}
				}

				// Token: 0x060002E5 RID: 741 RVA: 0x00007568 File Offset: 0x00005768
				void ICollection<!0>.Add(T item)
				{
					ICollection<T> array = this.Array;
					array.Add(item);
				}

				// Token: 0x060002E6 RID: 742 RVA: 0x00007584 File Offset: 0x00005784
				void ICollection<!0>.Clear()
				{
					ICollection<T> array = this.Array;
					array.Clear();
				}

				// Token: 0x060002E7 RID: 743 RVA: 0x000075A0 File Offset: 0x000057A0
				bool ICollection<!0>.Contains(T item)
				{
					ICollection<T> array = this.Array;
					return array.Contains(item);
				}

				// Token: 0x060002E8 RID: 744 RVA: 0x000075BC File Offset: 0x000057BC
				void ICollection<!0>.CopyTo(T[] array, int arrayIndex)
				{
					ICollection<T> array2 = this.Array;
					array2.CopyTo(array, arrayIndex);
				}

				// Token: 0x1700002D RID: 45
				// (get) Token: 0x060002E9 RID: 745 RVA: 0x000075D8 File Offset: 0x000057D8
				int ICollection<!0>.Count
				{
					get
					{
						ICollection<T> array = this.Array;
						return array.Count;
					}
				}

				// Token: 0x1700002E RID: 46
				// (get) Token: 0x060002EA RID: 746 RVA: 0x000075F4 File Offset: 0x000057F4
				bool ICollection<!0>.IsReadOnly
				{
					get
					{
						ICollection<T> array = this.Array;
						return array.IsReadOnly;
					}
				}

				// Token: 0x060002EB RID: 747 RVA: 0x00007610 File Offset: 0x00005810
				bool ICollection<!0>.Remove(T item)
				{
					ICollection<T> array = this.Array;
					return array.Remove(item);
				}

				// Token: 0x060002EC RID: 748 RVA: 0x0000762C File Offset: 0x0000582C
				IEnumerator<T> IEnumerable<!0>.GetEnumerator()
				{
					IEnumerable<T> array = this.Array;
					return array.GetEnumerator();
				}

				// Token: 0x060002ED RID: 749 RVA: 0x00007648 File Offset: 0x00005848
				IEnumerator IEnumerable.GetEnumerator()
				{
					IEnumerable array = this.Array;
					return array.GetEnumerator();
				}

				// Token: 0x060002EE RID: 750 RVA: 0x00007664 File Offset: 0x00005864
				object ICloneable.Clone()
				{
					ICloneable array = this.Array;
					return new ShimRuntime.BindRuntime.InstrumentedArray<T>((T[])array.Clone());
				}

				// Token: 0x060002EF RID: 751 RVA: 0x00007688 File Offset: 0x00005888
				void ICollection.CopyTo(Array array, int index)
				{
					ICollection array2 = this.Array;
					array2.CopyTo(array, index);
				}

				// Token: 0x1700002F RID: 47
				// (get) Token: 0x060002F0 RID: 752 RVA: 0x000076A4 File Offset: 0x000058A4
				int ICollection.Count
				{
					get
					{
						ICollection array = this.Array;
						return array.Count;
					}
				}

				// Token: 0x17000030 RID: 48
				// (get) Token: 0x060002F1 RID: 753 RVA: 0x000076C0 File Offset: 0x000058C0
				bool ICollection.IsSynchronized
				{
					get
					{
						ICollection array = this.Array;
						return array.IsSynchronized;
					}
				}

				// Token: 0x17000031 RID: 49
				// (get) Token: 0x060002F2 RID: 754 RVA: 0x000076DC File Offset: 0x000058DC
				object ICollection.SyncRoot
				{
					get
					{
						ICollection array = this.Array;
						return array.SyncRoot;
					}
				}

				// Token: 0x060002F3 RID: 755 RVA: 0x000076F8 File Offset: 0x000058F8
				int IList.Add(object value)
				{
					IList array = this.Array;
					return array.Add(value);
				}

				// Token: 0x060002F4 RID: 756 RVA: 0x00007714 File Offset: 0x00005914
				void IList.Clear()
				{
					IList array = this.Array;
					array.Clear();
				}

				// Token: 0x060002F5 RID: 757 RVA: 0x00007730 File Offset: 0x00005930
				bool IList.Contains(object value)
				{
					IList array = this.Array;
					return array.Contains(value);
				}

				// Token: 0x060002F6 RID: 758 RVA: 0x0000774C File Offset: 0x0000594C
				int IList.IndexOf(object value)
				{
					IList array = this.Array;
					return array.IndexOf(value);
				}

				// Token: 0x060002F7 RID: 759 RVA: 0x00007768 File Offset: 0x00005968
				void IList.Insert(int index, object value)
				{
					IList array = this.Array;
					array.Insert(index, value);
				}

				// Token: 0x17000032 RID: 50
				// (get) Token: 0x060002F8 RID: 760 RVA: 0x00007784 File Offset: 0x00005984
				bool IList.IsFixedSize
				{
					get
					{
						IList array = this.Array;
						return array.IsFixedSize;
					}
				}

				// Token: 0x17000033 RID: 51
				// (get) Token: 0x060002F9 RID: 761 RVA: 0x000077A0 File Offset: 0x000059A0
				bool IList.IsReadOnly
				{
					get
					{
						IList array = this.Array;
						return array.IsReadOnly;
					}
				}

				// Token: 0x060002FA RID: 762 RVA: 0x000077BC File Offset: 0x000059BC
				void IList.Remove(object value)
				{
					IList array = this.Array;
					array.Remove(value);
				}

				// Token: 0x060002FB RID: 763 RVA: 0x000077D8 File Offset: 0x000059D8
				void IList.RemoveAt(int index)
				{
					IList array = this.Array;
					array.RemoveAt(index);
				}

				// Token: 0x17000034 RID: 52
				object IList.this[int index]
				{
					get
					{
						IList array = this.Array;
						return array[index];
					}
					set
					{
						IList array = this.Array;
						array[index] = value;
					}
				}

				// Token: 0x04000032 RID: 50
				public readonly T[] Array;
			}
		}

		// Token: 0x020000E4 RID: 228
		private static class BindCompiler
		{
			// Token: 0x060002FE RID: 766 RVA: 0x0000782C File Offset: 0x00005A2C
			public static void ClearCache()
			{
				ShimRuntime.BindCompiler.uncurrifiers.Clear();
			}

			// Token: 0x060002FF RID: 767 RVA: 0x00007838 File Offset: 0x00005A38
			public static void Bind<TShimmed>(Type shimType, Type shimmedType, Type boundType, ShimBase<TShimmed> shim, object bound) where TShimmed : class
			{
				Type typeDefinition = ReflectionHelper.GetTypeDefinition(shimType);
				if (typeDefinition != null)
				{
					ShimRuntime.BindCompiler.RegisterDelegates(typeDefinition.Module.Assembly);
				}
				bound.GetType();
				foreach (Type boundType2 in boundType.GetInterfaces())
				{
					ShimRuntime.BindCompiler.InternalBindInterface<TShimmed>(shimType, shimmedType, boundType2, shim, bound);
				}
				ShimRuntime.BindCompiler.InternalBindInterface<TShimmed>(shimType, shimmedType, boundType, shim, bound);
			}

			// Token: 0x06000300 RID: 768 RVA: 0x00007898 File Offset: 0x00005A98
			private static void RegisterDelegates(Assembly assembly)
			{
				if (!ShimRuntime.BindCompiler.delegateAssemblies.ContainsKey(assembly))
				{
					ShimRuntime.BindCompiler.delegateAssemblies[assembly] = null;
					foreach (FakesDelegatesTypeAttribute fakesDelegatesTypeAttribute in assembly.GetCustomAttributes(typeof(FakesDelegatesTypeAttribute), false))
					{
						foreach (Type type in fakesDelegatesTypeAttribute.HolderType.GetNestedTypes())
						{
							if (ReflectionContract.IsDelegate(type))
							{
								ShimRuntime.BindCompiler.delegates.AddDelegate(type);
							}
						}
					}
				}
			}

			// Token: 0x06000301 RID: 769 RVA: 0x00007924 File Offset: 0x00005B24
			private static void InternalBindInterface<TShimmed>(Type shimType, Type shimmedType, Type boundType, ShimBase<TShimmed> shim, object bound) where TShimmed : class
			{
				Type type = bound.GetType();
				foreach (MethodInfo methodInfo in boundType.GetMethods(BindingFlags.Instance | BindingFlags.Public))
				{
					if (methodInfo.IsGenericMethod)
					{
						throw new ShimMethodNotBindableException(string.Format(CultureInfo.InvariantCulture, "{0} is not bindable", new object[]
						{
							methodInfo
						}));
					}
					MethodInfo method = ReflectionHelper.VTableLookup(shimmedType, methodInfo);
					Type type2;
					MethodInfo methodInfo2;
					MethodInfo method2;
					if (ShimRuntime.BindCompiler.delegates.TryGetDelegateType(boundType, methodInfo, false, out type2, out methodInfo2) != DelegateInstantiationType.Success || !ShimRuntime.BindCompiler.TryResolveImplementationMethod(type, methodInfo, out method2))
					{
						throw new ShimMethodNotBindableException(string.Format(CultureInfo.InvariantCulture, "{0} is not bindable", new object[]
						{
							methodInfo
						}));
					}
					Delegate @delegate = Delegate.CreateDelegate(type2, bound, method2, true);
					Delegate optionalStub = ShimRuntime.BindCompiler.UnCurryDelegate(@delegate, shimmedType);
					ShimRuntime.SetShimMethod(optionalStub, shim.Instance, method);
				}
			}

			// Token: 0x06000302 RID: 770 RVA: 0x00007A08 File Offset: 0x00005C08
			private static Delegate UnCurryDelegate(Delegate @delegate, Type receiverType)
			{
				Type type = @delegate.GetType();
				ShimRuntime.BindCompiler.TypePair key = new ShimRuntime.BindCompiler.TypePair(type, receiverType);
				FakesDelegates.Func<Delegate, Delegate> func;
				if (!ShimRuntime.BindCompiler.uncurrifiers.TryGetValue(key, out func))
				{
					func = (ShimRuntime.BindCompiler.uncurrifiers[key] = ShimRuntime.BindCompiler.CreateUnCurrifier(@delegate, receiverType));
				}
				return func(@delegate);
			}

			// Token: 0x06000303 RID: 771 RVA: 0x00007A84 File Offset: 0x00005C84
			private static FakesDelegates.Func<Delegate, Delegate> CreateUnCurrifier(Delegate @delegate, Type receiverType)
			{
				Type type = @delegate.GetType();
				MethodInfo uncurrifyMethod;
				if (ShimRuntime.BindCompiler.delegates.TryGetUncurryMethod(receiverType, type, out uncurrifyMethod))
				{
					return (Delegate d) => (Delegate)uncurrifyMethod.Invoke(null, new object[]
					{
						d
					});
				}
				return null;
			}

			// Token: 0x06000304 RID: 772 RVA: 0x00007AC9 File Offset: 0x00005CC9
			private static bool TryResolveImplementationMethod(Type implementationType, MethodInfo boundMethod, out MethodInfo runtimeImplementationMethod)
			{
				runtimeImplementationMethod = ReflectionHelper.VTableLookup(implementationType, boundMethod);
				return runtimeImplementationMethod != null;
			}

			// Token: 0x04000033 RID: 51
			private static readonly RuntimeDelegateTypePool delegates = new RuntimeDelegateTypePool();

			// Token: 0x04000034 RID: 52
			private static readonly Dictionary<ShimRuntime.BindCompiler.TypePair, FakesDelegates.Func<Delegate, Delegate>> uncurrifiers = new Dictionary<ShimRuntime.BindCompiler.TypePair, FakesDelegates.Func<Delegate, Delegate>>();

			// Token: 0x04000035 RID: 53
			private static readonly Dictionary<Assembly, object> delegateAssemblies = new Dictionary<Assembly, object>();

			// Token: 0x020000E5 RID: 229
			private struct TypePair : IEquatable<ShimRuntime.BindCompiler.TypePair>
			{
				// Token: 0x06000306 RID: 774 RVA: 0x00007AFC File Offset: 0x00005CFC
				public TypePair(Type left, Type right)
				{
					this.Left = left;
					this.Right = right;
				}

				// Token: 0x06000307 RID: 775 RVA: 0x00007B0C File Offset: 0x00005D0C
				public bool Equals(ShimRuntime.BindCompiler.TypePair other)
				{
					return other.Left == this.Left && other.Right == this.Right;
				}

				// Token: 0x06000308 RID: 776 RVA: 0x00007B2E File Offset: 0x00005D2E
				public override int GetHashCode()
				{
					return this.Left.GetHashCode() * 16777619 ^ this.Right.GetHashCode();
				}

				// Token: 0x04000036 RID: 54
				private const int FNV1_prime_32 = 16777619;

				// Token: 0x04000037 RID: 55
				public readonly Type Left;

				// Token: 0x04000038 RID: 56
				public readonly Type Right;
			}
		}
	}
}
