using System;
using System.Diagnostics;

namespace Microsoft.QualityTools.Testing.Fakes.Stubs
{
	// Token: 0x020000FE RID: 254
	[__Instrument]
	[DebuggerNonUserCode]
	[Serializable]
	public abstract class StubBase : IStub
	{
		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06000376 RID: 886 RVA: 0x00008C52 File Offset: 0x00006E52
		// (set) Token: 0x06000377 RID: 887 RVA: 0x00008C5F File Offset: 0x00006E5F
		public IStubBehavior InstanceBehavior
		{
			get
			{
				return StubBehaviors.GetValueOrCurrent(this._instanceBehavior);
			}
			set
			{
				this._instanceBehavior = value;
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x06000378 RID: 888 RVA: 0x00008C68 File Offset: 0x00006E68
		// (set) Token: 0x06000379 RID: 889 RVA: 0x00008C75 File Offset: 0x00006E75
		public IStubObserver InstanceObserver
		{
			get
			{
				return StubObservers.GetValueOrCurrent(this._instanceObserver);
			}
			set
			{
				this._instanceObserver = value;
			}
		}

		// Token: 0x0600037A RID: 890 RVA: 0x00008C7E File Offset: 0x00006E7E
		public void BehaveAsNotImplemented()
		{
			this.InstanceBehavior = StubBehaviors.NotImplemented;
		}

		// Token: 0x0600037B RID: 891 RVA: 0x00008C8B File Offset: 0x00006E8B
		public void BehaveAsDefaultValue()
		{
			this.InstanceBehavior = StubBehaviors.DefaultValue;
		}

		// Token: 0x04000054 RID: 84
		private IStubBehavior _instanceBehavior;

		// Token: 0x04000055 RID: 85
		private IStubObserver _instanceObserver;
	}
}
