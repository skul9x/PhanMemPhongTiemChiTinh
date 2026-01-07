using System;

namespace Castle.MicroKernel
{
	// Token: 0x02000065 RID: 101
	public abstract class AbstractSubSystem : MarshalByRefObject, ISubSystem
	{
		// Token: 0x060001D2 RID: 466 RVA: 0x00007B67 File Offset: 0x00006B67
		public override object InitializeLifetimeService()
		{
			return null;
		}

		// Token: 0x060001D3 RID: 467 RVA: 0x00007B6A File Offset: 0x00006B6A
		public virtual void Init(IKernel kernel)
		{
			this.kernel = kernel;
		}

		// Token: 0x060001D4 RID: 468 RVA: 0x00007B73 File Offset: 0x00006B73
		public virtual void Terminate()
		{
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060001D5 RID: 469 RVA: 0x00007B75 File Offset: 0x00006B75
		protected IKernel Kernel
		{
			get
			{
				return this.kernel;
			}
		}

		// Token: 0x04000074 RID: 116
		private IKernel kernel;
	}
}
