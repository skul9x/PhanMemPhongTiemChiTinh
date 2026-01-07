using System;
using System.Threading;
using Microsoft.Practices.ObjectBuilder2;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.ObjectBuilder
{
	// Token: 0x02000085 RID: 133
	public class LocatorLookupStrategy : BuilderStrategy
	{
		// Token: 0x06000343 RID: 835 RVA: 0x000096F8 File Offset: 0x000086F8
		public override void PreBuildUp(IBuilderContext context)
		{
			if (context.Locator != null)
			{
				Monitor.Enter(context.Locator);
				context.RecoveryStack.Add(new LocatorLookupStrategy.LockReleaser(context.Locator));
				object obj = context.Locator.Get(context.BuildKey);
				if (obj != null)
				{
					context.Existing = obj;
					context.BuildComplete = true;
					Monitor.Exit(context.Locator);
				}
			}
		}

		// Token: 0x06000344 RID: 836 RVA: 0x0000975C File Offset: 0x0000875C
		public override void PostBuildUp(IBuilderContext context)
		{
			if (context.Locator != null)
			{
				Monitor.Exit(context.Locator);
			}
		}

		// Token: 0x02000086 RID: 134
		private class LockReleaser : IRequiresRecovery
		{
			// Token: 0x06000346 RID: 838 RVA: 0x00009779 File Offset: 0x00008779
			public LockReleaser(object lockToRelease)
			{
				this.lockToRelease = lockToRelease;
			}

			// Token: 0x06000347 RID: 839 RVA: 0x00009788 File Offset: 0x00008788
			public void Recover()
			{
				try
				{
					Monitor.Exit(this.lockToRelease);
				}
				catch (SynchronizationLockException)
				{
				}
			}

			// Token: 0x040000F1 RID: 241
			private readonly object lockToRelease;
		}
	}
}
