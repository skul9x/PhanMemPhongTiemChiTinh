using System;
using System.Collections.Generic;
using System.Diagnostics;
using Microsoft.QualityTools.Testing.Fakes.Shims;
using Microsoft.QualityTools.Testing.Fakes.UnitTestIsolation;

namespace Microsoft.QualityTools.Testing.Fakes.Instances
{
	// Token: 0x0200000B RID: 11
	public static class InstancedPool
	{
		// Token: 0x0600001E RID: 30 RVA: 0x0000275C File Offset: 0x0000095C
		public static void Clear()
		{
			using (ShimRuntime.AcquireProtectingThreadContext())
			{
				lock (InstancedPool.syncLock)
				{
					InstancedPool.instances.Clear();
				}
			}
		}

		// Token: 0x0600001F RID: 31 RVA: 0x000027B8 File Offset: 0x000009B8
		public static void RegisterInstanced(IInstanced instanced)
		{
			if (instanced == null)
			{
				throw new ArgumentNullException("instanced");
			}
			using (ShimRuntime.AcquireProtectingThreadContext())
			{
				object instance = instanced.Instance;
				if (instance == null)
				{
					throw new ArgumentOutOfRangeException("instanced");
				}
				lock (InstancedPool.syncLock)
				{
					InstancedPool.instances[instance] = instanced;
				}
			}
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00002838 File Offset: 0x00000A38
		public static object GetInstancedOrSelf(object optionalInstance)
		{
			object result;
			using (ShimRuntime.AcquireProtectingThreadContext())
			{
				if (optionalInstance == null)
				{
					result = null;
				}
				else
				{
					lock (InstancedPool.syncLock)
					{
						IInstanced instanced;
						if (InstancedPool.TryGetInstancedUnlocked(optionalInstance, out instanced))
						{
							result = instanced;
						}
						else
						{
							result = optionalInstance;
						}
					}
				}
			}
			return result;
		}

		// Token: 0x06000021 RID: 33 RVA: 0x000028A0 File Offset: 0x00000AA0
		public static bool TryGetInstanced<T>(object instance, out T instanced) where T : class, IInstanced
		{
			IInstanced instanced2;
			if (!InstancedPool.TryGetInstanced(instance, out instanced2))
			{
				instanced2 = null;
			}
			instanced = (instanced2 as T);
			return instanced != null;
		}

		// Token: 0x06000022 RID: 34 RVA: 0x000028DC File Offset: 0x00000ADC
		public static bool TryGetInstanced(object instance, out IInstanced instanced)
		{
			bool result;
			using (ShimRuntime.AcquireProtectingThreadContext())
			{
				if (instance == null)
				{
					instanced = null;
					result = false;
				}
				else
				{
					lock (InstancedPool.syncLock)
					{
						result = InstancedPool.TryGetInstancedUnlocked(instance, out instanced);
					}
				}
			}
			return result;
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00002940 File Offset: 0x00000B40
		private static bool TryGetInstancedUnlocked(object instance, out IInstanced instanced)
		{
			return InstancedPool.instances.TryGetValue(instance, out instanced);
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00002950 File Offset: 0x00000B50
		[DebuggerHidden]
		public static TResult CastAsInstance<T, TResult>(T target) where T : IInstanced
		{
			TResult result;
			using (ShimRuntime.AcquireProtectingThreadContext())
			{
				if (target == null)
				{
					result = default(TResult);
				}
				else
				{
					result = (TResult)((object)target.Instance);
				}
			}
			return result;
		}

		// Token: 0x06000025 RID: 37 RVA: 0x000029A8 File Offset: 0x00000BA8
		[DebuggerHidden]
		public static TResult CastAsInstanced<T, TResult>(T target) where TResult : class, IInstanced
		{
			TResult result;
			using (ShimRuntime.AcquireProtectingThreadContext())
			{
				TResult tresult;
				if (target == null)
				{
					result = default(TResult);
				}
				else if (!InstancedPool.TryGetInstanced<TResult>(target, out tresult))
				{
					result = default(TResult);
				}
				else
				{
					result = tresult;
				}
			}
			return result;
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00002A0C File Offset: 0x00000C0C
		public static object[] GetInstancedObjects()
		{
			object[] result;
			using (ShimRuntime.AcquireProtectingThreadContext())
			{
				lock (InstancedPool.syncLock)
				{
					result = new List<object>(InstancedPool.instances.Keys).ToArray();
				}
			}
			return result;
		}

		// Token: 0x0400000D RID: 13
		private static readonly object syncLock = new object();

		// Token: 0x0400000E RID: 14
		private static readonly InstancedPool.InstanceDictionary instances = new InstancedPool.InstanceDictionary();

		// Token: 0x0200000C RID: 12
		private sealed class InstanceDictionary : Dictionary<object, IInstanced>
		{
			// Token: 0x06000028 RID: 40 RVA: 0x00002A86 File Offset: 0x00000C86
			public InstanceDictionary() : base(ObjectReferenceIdentity.Default)
			{
			}
		}
	}
}
