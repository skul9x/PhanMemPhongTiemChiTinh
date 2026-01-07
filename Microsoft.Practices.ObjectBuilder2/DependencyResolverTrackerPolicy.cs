using System;
using System.Collections.Generic;

namespace Microsoft.Practices.ObjectBuilder2
{
	// Token: 0x02000032 RID: 50
	public class DependencyResolverTrackerPolicy : IDependencyResolverTrackerPolicy, IBuilderPolicy
	{
		// Token: 0x060000CA RID: 202 RVA: 0x0000417E File Offset: 0x0000317E
		public void AddResolverKey(object key)
		{
			this.keys.Add(key);
		}

		// Token: 0x060000CB RID: 203 RVA: 0x0000418C File Offset: 0x0000318C
		public void RemoveResolvers(IPolicyList policies)
		{
			foreach (object buildKey in this.keys)
			{
				policies.Clear<IDependencyResolverPolicy>(buildKey);
			}
			this.keys.Clear();
		}

		// Token: 0x060000CC RID: 204 RVA: 0x000041EC File Offset: 0x000031EC
		public static IDependencyResolverTrackerPolicy GetTracker(IPolicyList policies, object buildKey)
		{
			IDependencyResolverTrackerPolicy dependencyResolverTrackerPolicy = policies.Get<IDependencyResolverTrackerPolicy>(buildKey);
			if (dependencyResolverTrackerPolicy == null)
			{
				dependencyResolverTrackerPolicy = new DependencyResolverTrackerPolicy();
				policies.Set<IDependencyResolverTrackerPolicy>(dependencyResolverTrackerPolicy, buildKey);
			}
			return dependencyResolverTrackerPolicy;
		}

		// Token: 0x060000CD RID: 205 RVA: 0x00004214 File Offset: 0x00003214
		public static void TrackKey(IPolicyList policies, object buildKey, object resolverKey)
		{
			IDependencyResolverTrackerPolicy tracker = DependencyResolverTrackerPolicy.GetTracker(policies, buildKey);
			tracker.AddResolverKey(resolverKey);
		}

		// Token: 0x060000CE RID: 206 RVA: 0x00004230 File Offset: 0x00003230
		public static void RemoveResolvers(IPolicyList policies, object buildKey)
		{
			IDependencyResolverTrackerPolicy tracker = DependencyResolverTrackerPolicy.GetTracker(policies, buildKey);
			tracker.RemoveResolvers(policies);
		}

		// Token: 0x04000032 RID: 50
		private List<object> keys = new List<object>();
	}
}
