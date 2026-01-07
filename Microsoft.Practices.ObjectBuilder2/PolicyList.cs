using System;
using System.Collections.Generic;
using System.Threading;

namespace Microsoft.Practices.ObjectBuilder2
{
	// Token: 0x02000041 RID: 65
	public class PolicyList : IPolicyList
	{
		// Token: 0x06000120 RID: 288 RVA: 0x00004609 File Offset: 0x00003609
		public PolicyList() : this(null)
		{
		}

		// Token: 0x06000121 RID: 289 RVA: 0x00004612 File Offset: 0x00003612
		public PolicyList(IPolicyList innerPolicyList)
		{
			this.innerPolicyList = (innerPolicyList ?? new PolicyList.NullPolicyList());
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x06000122 RID: 290 RVA: 0x00004640 File Offset: 0x00003640
		public int Count
		{
			get
			{
				return this.policies.Count;
			}
		}

		// Token: 0x06000123 RID: 291 RVA: 0x0000464D File Offset: 0x0000364D
		public void Clear<TPolicyInterface>(object buildKey)
		{
			this.Clear(typeof(TPolicyInterface), buildKey);
		}

		// Token: 0x06000124 RID: 292 RVA: 0x00004660 File Offset: 0x00003660
		public void Clear(Type policyInterface, object buildKey)
		{
			lock (this.lockObject)
			{
				Dictionary<PolicyList.PolicyKey, IBuilderPolicy> dictionary = this.ClonePolicies();
				dictionary.Remove(new PolicyList.PolicyKey(policyInterface, buildKey));
				this.SwapPolicies(dictionary);
			}
		}

		// Token: 0x06000125 RID: 293 RVA: 0x000046B0 File Offset: 0x000036B0
		public void ClearAll()
		{
			lock (this.lockObject)
			{
				this.SwapPolicies(new Dictionary<PolicyList.PolicyKey, IBuilderPolicy>());
			}
		}

		// Token: 0x06000126 RID: 294 RVA: 0x000046F0 File Offset: 0x000036F0
		public void ClearDefault<TPolicyInterface>()
		{
			this.Clear(typeof(TPolicyInterface), null);
		}

		// Token: 0x06000127 RID: 295 RVA: 0x00004703 File Offset: 0x00003703
		public void ClearDefault(Type policyInterface)
		{
			this.Clear(policyInterface, null);
		}

		// Token: 0x06000128 RID: 296 RVA: 0x0000470D File Offset: 0x0000370D
		public TPolicyInterface Get<TPolicyInterface>(object buildKey) where TPolicyInterface : IBuilderPolicy
		{
			return (TPolicyInterface)((object)this.Get(typeof(TPolicyInterface), buildKey, false));
		}

		// Token: 0x06000129 RID: 297 RVA: 0x00004726 File Offset: 0x00003726
		public IBuilderPolicy Get(Type policyInterface, object buildKey)
		{
			return this.Get(policyInterface, buildKey, false);
		}

		// Token: 0x0600012A RID: 298 RVA: 0x00004731 File Offset: 0x00003731
		public TPolicyInterface Get<TPolicyInterface>(object buildKey, bool localOnly) where TPolicyInterface : IBuilderPolicy
		{
			return (TPolicyInterface)((object)this.Get(typeof(TPolicyInterface), buildKey, localOnly));
		}

		// Token: 0x0600012B RID: 299 RVA: 0x0000474C File Offset: 0x0000374C
		public IBuilderPolicy Get(Type policyInterface, object buildKey, bool localOnly)
		{
			Type type;
			if (!BuildKey.TryGetType(buildKey, out type) || !type.IsGenericType)
			{
				return this.GetNoDefault(policyInterface, buildKey, localOnly) ?? this.GetNoDefault(policyInterface, null, localOnly);
			}
			IBuilderPolicy result;
			if ((result = this.GetNoDefault(policyInterface, buildKey, localOnly)) == null)
			{
				result = (this.GetNoDefault(policyInterface, BuildKey.ReplaceType(buildKey, type.GetGenericTypeDefinition()), localOnly) ?? this.GetNoDefault(policyInterface, null, localOnly));
			}
			return result;
		}

		// Token: 0x0600012C RID: 300 RVA: 0x000047B0 File Offset: 0x000037B0
		public TPolicyInterface GetNoDefault<TPolicyInterface>(object buildKey, bool localOnly) where TPolicyInterface : IBuilderPolicy
		{
			return (TPolicyInterface)((object)this.GetNoDefault(typeof(TPolicyInterface), buildKey, localOnly));
		}

		// Token: 0x0600012D RID: 301 RVA: 0x000047CC File Offset: 0x000037CC
		public IBuilderPolicy GetNoDefault(Type policyInterface, object buildKey, bool localOnly)
		{
			IBuilderPolicy result;
			if (this.policies.TryGetValue(new PolicyList.PolicyKey(policyInterface, buildKey), out result))
			{
				return result;
			}
			if (localOnly)
			{
				return null;
			}
			return this.innerPolicyList.GetNoDefault(policyInterface, buildKey, localOnly);
		}

		// Token: 0x0600012E RID: 302 RVA: 0x00004804 File Offset: 0x00003804
		public void Set<TPolicyInterface>(TPolicyInterface policy, object buildKey) where TPolicyInterface : IBuilderPolicy
		{
			this.Set(typeof(TPolicyInterface), policy, buildKey);
		}

		// Token: 0x0600012F RID: 303 RVA: 0x00004820 File Offset: 0x00003820
		public void Set(Type policyInterface, IBuilderPolicy policy, object buildKey)
		{
			lock (this.lockObject)
			{
				Dictionary<PolicyList.PolicyKey, IBuilderPolicy> dictionary = this.ClonePolicies();
				dictionary[new PolicyList.PolicyKey(policyInterface, buildKey)] = policy;
				this.SwapPolicies(dictionary);
			}
		}

		// Token: 0x06000130 RID: 304 RVA: 0x00004870 File Offset: 0x00003870
		public void SetDefault<TPolicyInterface>(TPolicyInterface policy) where TPolicyInterface : IBuilderPolicy
		{
			this.Set(typeof(TPolicyInterface), policy, null);
		}

		// Token: 0x06000131 RID: 305 RVA: 0x00004889 File Offset: 0x00003889
		public void SetDefault(Type policyInterface, IBuilderPolicy policy)
		{
			this.Set(policyInterface, policy, null);
		}

		// Token: 0x06000132 RID: 306 RVA: 0x00004894 File Offset: 0x00003894
		private Dictionary<PolicyList.PolicyKey, IBuilderPolicy> ClonePolicies()
		{
			return new Dictionary<PolicyList.PolicyKey, IBuilderPolicy>(this.policies);
		}

		// Token: 0x06000133 RID: 307 RVA: 0x000048A1 File Offset: 0x000038A1
		private void SwapPolicies(Dictionary<PolicyList.PolicyKey, IBuilderPolicy> newPolicies)
		{
			this.policies = newPolicies;
			Thread.MemoryBarrier();
		}

		// Token: 0x04000038 RID: 56
		private readonly IPolicyList innerPolicyList;

		// Token: 0x04000039 RID: 57
		private readonly object lockObject = new object();

		// Token: 0x0400003A RID: 58
		private Dictionary<PolicyList.PolicyKey, IBuilderPolicy> policies = new Dictionary<PolicyList.PolicyKey, IBuilderPolicy>();

		// Token: 0x02000042 RID: 66
		private class NullPolicyList : IPolicyList
		{
			// Token: 0x06000134 RID: 308 RVA: 0x000048AF File Offset: 0x000038AF
			public void Clear<TPolicyInterface>(object buildKey)
			{
				throw new NotImplementedException();
			}

			// Token: 0x06000135 RID: 309 RVA: 0x000048B6 File Offset: 0x000038B6
			public void Clear(Type policyInterface, object buildKey)
			{
				throw new NotImplementedException();
			}

			// Token: 0x06000136 RID: 310 RVA: 0x000048BD File Offset: 0x000038BD
			public void ClearAll()
			{
				throw new NotImplementedException();
			}

			// Token: 0x06000137 RID: 311 RVA: 0x000048C4 File Offset: 0x000038C4
			public void ClearDefault<TPolicyInterface>()
			{
				throw new NotImplementedException();
			}

			// Token: 0x06000138 RID: 312 RVA: 0x000048CB File Offset: 0x000038CB
			public void ClearDefault(Type policyInterface)
			{
				throw new NotImplementedException();
			}

			// Token: 0x06000139 RID: 313 RVA: 0x000048D4 File Offset: 0x000038D4
			public TPolicyInterface Get<TPolicyInterface>(object buildKey) where TPolicyInterface : IBuilderPolicy
			{
				return default(TPolicyInterface);
			}

			// Token: 0x0600013A RID: 314 RVA: 0x000048EA File Offset: 0x000038EA
			public IBuilderPolicy Get(Type policyInterface, object buildKey)
			{
				return null;
			}

			// Token: 0x0600013B RID: 315 RVA: 0x000048F0 File Offset: 0x000038F0
			public TPolicyInterface Get<TPolicyInterface>(object buildKey, bool localOnly) where TPolicyInterface : IBuilderPolicy
			{
				return default(TPolicyInterface);
			}

			// Token: 0x0600013C RID: 316 RVA: 0x00004906 File Offset: 0x00003906
			public IBuilderPolicy Get(Type policyInterface, object buildKey, bool localOnly)
			{
				return null;
			}

			// Token: 0x0600013D RID: 317 RVA: 0x0000490C File Offset: 0x0000390C
			public TPolicyInterface GetNoDefault<TPolicyInterface>(object buildKey, bool localOnly) where TPolicyInterface : IBuilderPolicy
			{
				return default(TPolicyInterface);
			}

			// Token: 0x0600013E RID: 318 RVA: 0x00004922 File Offset: 0x00003922
			public IBuilderPolicy GetNoDefault(Type policyInterface, object buildKey, bool localOnly)
			{
				return null;
			}

			// Token: 0x0600013F RID: 319 RVA: 0x00004925 File Offset: 0x00003925
			public void Set<TPolicyInterface>(TPolicyInterface policy, object buildKey) where TPolicyInterface : IBuilderPolicy
			{
				throw new NotImplementedException();
			}

			// Token: 0x06000140 RID: 320 RVA: 0x0000492C File Offset: 0x0000392C
			public void Set(Type policyInterface, IBuilderPolicy policy, object buildKey)
			{
				throw new NotImplementedException();
			}

			// Token: 0x06000141 RID: 321 RVA: 0x00004933 File Offset: 0x00003933
			public void SetDefault<TPolicyInterface>(TPolicyInterface policy) where TPolicyInterface : IBuilderPolicy
			{
				throw new NotImplementedException();
			}

			// Token: 0x06000142 RID: 322 RVA: 0x0000493A File Offset: 0x0000393A
			public void SetDefault(Type policyInterface, IBuilderPolicy policy)
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x02000043 RID: 67
		private struct PolicyKey
		{
			// Token: 0x06000144 RID: 324 RVA: 0x00004949 File Offset: 0x00003949
			public PolicyKey(Type policyType, object buildKey)
			{
				this.PolicyType = policyType;
				this.BuildKey = buildKey;
			}

			// Token: 0x06000145 RID: 325 RVA: 0x00004959 File Offset: 0x00003959
			public override bool Equals(object obj)
			{
				return obj != null && obj.GetType() == typeof(PolicyList.PolicyKey) && this == (PolicyList.PolicyKey)obj;
			}

			// Token: 0x06000146 RID: 326 RVA: 0x00004983 File Offset: 0x00003983
			public override int GetHashCode()
			{
				return PolicyList.PolicyKey.SafeGetHashCode(this.PolicyType) * 37 + PolicyList.PolicyKey.SafeGetHashCode(this.BuildKey);
			}

			// Token: 0x06000147 RID: 327 RVA: 0x0000499F File Offset: 0x0000399F
			public static bool operator ==(PolicyList.PolicyKey left, PolicyList.PolicyKey right)
			{
				return left.PolicyType == right.PolicyType && object.Equals(left.BuildKey, right.BuildKey);
			}

			// Token: 0x06000148 RID: 328 RVA: 0x000049C6 File Offset: 0x000039C6
			public static bool operator !=(PolicyList.PolicyKey left, PolicyList.PolicyKey right)
			{
				return !(left == right);
			}

			// Token: 0x06000149 RID: 329 RVA: 0x000049D2 File Offset: 0x000039D2
			private static int SafeGetHashCode(object obj)
			{
				if (obj == null)
				{
					return 0;
				}
				return obj.GetHashCode();
			}

			// Token: 0x0400003B RID: 59
			public readonly object BuildKey;

			// Token: 0x0400003C RID: 60
			public readonly Type PolicyType;
		}
	}
}
