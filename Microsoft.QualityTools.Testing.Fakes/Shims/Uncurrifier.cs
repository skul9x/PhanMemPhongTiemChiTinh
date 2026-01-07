using System;
using System.Runtime.CompilerServices;

namespace Microsoft.QualityTools.Testing.Fakes.Shims
{
	// Token: 0x0200001A RID: 26
	[__Instrument]
	[CompilerGenerated]
	public abstract class Uncurrifier<TDelegate> : IUncurrifier<TDelegate>, IUncurrifier
	{
		// Token: 0x06000066 RID: 102 RVA: 0x00002F16 File Offset: 0x00001116
		protected Uncurrifier(TDelegate innerDelegate)
		{
			this.InnerDelegate = innerDelegate;
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000067 RID: 103 RVA: 0x00002F25 File Offset: 0x00001125
		TDelegate IUncurrifier<!0>.InnerDelegate
		{
			get
			{
				return this.InnerDelegate;
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000068 RID: 104 RVA: 0x00002F2D File Offset: 0x0000112D
		Delegate IUncurrifier.InnerDelegate
		{
			get
			{
				return (Delegate)((object)this.InnerDelegate);
			}
		}

		// Token: 0x0400001D RID: 29
		public readonly TDelegate InnerDelegate;
	}
}
