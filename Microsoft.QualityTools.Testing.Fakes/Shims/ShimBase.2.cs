using System;
using Microsoft.QualityTools.Testing.Fakes.Instances;

namespace Microsoft.QualityTools.Testing.Fakes.Shims
{
	// Token: 0x020000F3 RID: 243
	[__DoNotInstrument]
	public abstract class ShimBase<T> : ShimBase, IInstanced<T>, IInstanced where T : class
	{
		// Token: 0x06000344 RID: 836 RVA: 0x000083C0 File Offset: 0x000065C0
		protected ShimBase() : base(typeof(T))
		{
			using (ShimRuntime.AcquireProtectingThreadContext())
			{
				this.isInstanceOwned = true;
				this.InstanceBehavior = ShimBehaviors.DefaultValue;
			}
		}

		// Token: 0x06000345 RID: 837 RVA: 0x00008414 File Offset: 0x00006614
		protected ShimBase(T instance) : base(typeof(T))
		{
			if (instance == null)
			{
				throw new ArgumentNullException("instance");
			}
			using (ShimRuntime.AcquireProtectingThreadContext())
			{
				this.isInstanceOwned = false;
				this._instance = instance;
				this.InstanceBehavior = ShimBehaviors.Fallthrough;
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x06000346 RID: 838 RVA: 0x00008480 File Offset: 0x00006680
		public T Instance
		{
			get
			{
				T instance;
				using (ShimRuntime.AcquireProtectingThreadContext())
				{
					instance = this.GetInstance();
				}
				return instance;
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x06000347 RID: 839 RVA: 0x000084B8 File Offset: 0x000066B8
		public bool IsInstanceOwned
		{
			get
			{
				return this.isInstanceOwned;
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000348 RID: 840 RVA: 0x000084C0 File Offset: 0x000066C0
		object IInstanced.Instance
		{
			get
			{
				return this.Instance;
			}
		}

		// Token: 0x06000349 RID: 841 RVA: 0x000084D0 File Offset: 0x000066D0
		internal T GetInstance()
		{
			T instance;
			using (ShimRuntime.AcquireProtectingThreadContext())
			{
				ShimRuntime.EnsureContext();
				if (this._instance == null)
				{
					this._instance = (T)((object)ShimRuntime.CreateUninitializedInstance(typeof(T)));
				}
				instance = this._instance;
			}
			return instance;
		}

		// Token: 0x0600034A RID: 842 RVA: 0x00008534 File Offset: 0x00006734
		public static implicit operator T(ShimBase<T> shim)
		{
			T result;
			using (ShimRuntime.AcquireProtectingThreadContext())
			{
				result = ((shim == null) ? default(T) : shim.GetInstance());
			}
			return result;
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x0600034B RID: 843 RVA: 0x0000857C File Offset: 0x0000677C
		// (set) Token: 0x0600034C RID: 844 RVA: 0x000085C4 File Offset: 0x000067C4
		public IShimBehavior InstanceBehavior
		{
			get
			{
				IShimBehavior result;
				using (ShimRuntime.AcquireProtectingThreadContext())
				{
					result = ((this._instanceBehavior == null) ? null : this._instanceBehavior.ShimBehavior);
				}
				return result;
			}
			set
			{
				using (ShimRuntime.AcquireProtectingThreadContext())
				{
					Type targetType = this.IsInstanceOwned ? null : base.TargetType;
					ShimRuntime.AttachBehavior(ref this._instanceBehavior, this.GetInstance(), targetType, value);
				}
			}
		}

		// Token: 0x0600034D RID: 845 RVA: 0x00008620 File Offset: 0x00006820
		public void BehaveAsNotImplemented()
		{
			using (ShimRuntime.AcquireProtectingThreadContext())
			{
				this.InstanceBehavior = ShimBehaviors.NotImplemented;
			}
		}

		// Token: 0x0600034E RID: 846 RVA: 0x0000865C File Offset: 0x0000685C
		public void BehaveAsDefaultValue()
		{
			using (ShimRuntime.AcquireProtectingThreadContext())
			{
				this.InstanceBehavior = ShimBehaviors.DefaultValue;
			}
		}

		// Token: 0x04000046 RID: 70
		private readonly bool isInstanceOwned;

		// Token: 0x04000047 RID: 71
		private T _instance;

		// Token: 0x04000048 RID: 72
		private ShimInstanceBehaviorClosure _instanceBehavior;
	}
}
