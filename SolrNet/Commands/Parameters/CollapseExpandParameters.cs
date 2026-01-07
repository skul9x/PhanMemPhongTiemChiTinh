using System;

namespace SolrNet.Commands.Parameters
{
	// Token: 0x02000007 RID: 7
	public class CollapseExpandParameters
	{
		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000018 RID: 24 RVA: 0x00002324 File Offset: 0x00000524
		public string Field
		{
			get
			{
				return this.field;
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000019 RID: 25 RVA: 0x0000233C File Offset: 0x0000053C
		public ExpandParameters Expand
		{
			get
			{
				return this.expand;
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600001A RID: 26 RVA: 0x00002354 File Offset: 0x00000554
		public CollapseExpandParameters.MinOrMax MinOrMaxField
		{
			get
			{
				return this.minOrMaxField;
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600001B RID: 27 RVA: 0x0000236C File Offset: 0x0000056C
		public CollapseExpandParameters.NullPolicyType NullPolicy
		{
			get
			{
				return this.nullPolicy;
			}
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00002384 File Offset: 0x00000584
		public CollapseExpandParameters(string field, ExpandParameters expand, CollapseExpandParameters.MinOrMax minOrMaxField, CollapseExpandParameters.NullPolicyType nullPolicy)
		{
			if (field == null)
			{
				throw new ArgumentNullException("field");
			}
			this.field = field;
			this.expand = expand;
			this.minOrMaxField = minOrMaxField;
			this.nullPolicy = nullPolicy;
		}

		// Token: 0x04000006 RID: 6
		private readonly string field;

		// Token: 0x04000007 RID: 7
		private readonly ExpandParameters expand;

		// Token: 0x04000008 RID: 8
		private readonly CollapseExpandParameters.MinOrMax minOrMaxField;

		// Token: 0x04000009 RID: 9
		private readonly CollapseExpandParameters.NullPolicyType nullPolicy;

		// Token: 0x02000008 RID: 8
		public abstract class MinOrMax
		{
			// Token: 0x1700000A RID: 10
			// (get) Token: 0x0600001D RID: 29 RVA: 0x000023D0 File Offset: 0x000005D0
			public string Field
			{
				get
				{
					return this.field;
				}
			}

			// Token: 0x0600001E RID: 30 RVA: 0x000023E8 File Offset: 0x000005E8
			private MinOrMax(string field)
			{
				this.field = field;
			}

			// Token: 0x0600001F RID: 31
			public abstract T Switch<T>(Func<CollapseExpandParameters.MinOrMax.Min, T> min, Func<CollapseExpandParameters.MinOrMax.Max, T> max);

			// Token: 0x0400000A RID: 10
			private readonly string field;

			// Token: 0x02000009 RID: 9
			public class Min : CollapseExpandParameters.MinOrMax
			{
				// Token: 0x06000020 RID: 32 RVA: 0x000023FA File Offset: 0x000005FA
				public Min(string field) : base(field)
				{
				}

				// Token: 0x06000021 RID: 33 RVA: 0x00002408 File Offset: 0x00000608
				public override T Switch<T>(Func<CollapseExpandParameters.MinOrMax.Min, T> min, Func<CollapseExpandParameters.MinOrMax.Max, T> max)
				{
					return min(this);
				}
			}

			// Token: 0x0200000A RID: 10
			public class Max : CollapseExpandParameters.MinOrMax
			{
				// Token: 0x06000022 RID: 34 RVA: 0x00002421 File Offset: 0x00000621
				public Max(string field) : base(field)
				{
				}

				// Token: 0x06000023 RID: 35 RVA: 0x00002430 File Offset: 0x00000630
				public override T Switch<T>(Func<CollapseExpandParameters.MinOrMax.Min, T> min, Func<CollapseExpandParameters.MinOrMax.Max, T> max)
				{
					return max(this);
				}
			}
		}

		// Token: 0x0200000B RID: 11
		public class NullPolicyType : IEquatable<CollapseExpandParameters.NullPolicyType>
		{
			// Token: 0x06000024 RID: 36 RVA: 0x00002449 File Offset: 0x00000649
			private NullPolicyType(string policy)
			{
				this.policy = policy;
			}

			// Token: 0x1700000B RID: 11
			// (get) Token: 0x06000025 RID: 37 RVA: 0x0000245C File Offset: 0x0000065C
			public string Policy
			{
				get
				{
					return this.policy;
				}
			}

			// Token: 0x06000026 RID: 38 RVA: 0x00002474 File Offset: 0x00000674
			public override string ToString()
			{
				return this.policy;
			}

			// Token: 0x06000027 RID: 39 RVA: 0x0000248C File Offset: 0x0000068C
			public bool Equals(CollapseExpandParameters.NullPolicyType other)
			{
				return !object.ReferenceEquals(null, other) && (object.ReferenceEquals(this, other) || string.Equals(this.policy, other.policy));
			}

			// Token: 0x06000028 RID: 40 RVA: 0x000024D4 File Offset: 0x000006D4
			public override bool Equals(object obj)
			{
				return !object.ReferenceEquals(null, obj) && (object.ReferenceEquals(this, obj) || (!(obj.GetType() != base.GetType()) && this.Equals((CollapseExpandParameters.NullPolicyType)obj)));
			}

			// Token: 0x06000029 RID: 41 RVA: 0x00002534 File Offset: 0x00000734
			public override int GetHashCode()
			{
				return (this.policy != null) ? this.policy.GetHashCode() : 0;
			}

			// Token: 0x0600002A RID: 42 RVA: 0x00002560 File Offset: 0x00000760
			public static bool operator ==(CollapseExpandParameters.NullPolicyType left, CollapseExpandParameters.NullPolicyType right)
			{
				return object.Equals(left, right);
			}

			// Token: 0x0600002B RID: 43 RVA: 0x0000257C File Offset: 0x0000077C
			public static bool operator !=(CollapseExpandParameters.NullPolicyType left, CollapseExpandParameters.NullPolicyType right)
			{
				return !object.Equals(left, right);
			}

			// Token: 0x0400000B RID: 11
			private readonly string policy;

			// Token: 0x0400000C RID: 12
			public static readonly CollapseExpandParameters.NullPolicyType Ignore = new CollapseExpandParameters.NullPolicyType("ignore");

			// Token: 0x0400000D RID: 13
			public static readonly CollapseExpandParameters.NullPolicyType Expand = new CollapseExpandParameters.NullPolicyType("expand");

			// Token: 0x0400000E RID: 14
			public static readonly CollapseExpandParameters.NullPolicyType Collapse = new CollapseExpandParameters.NullPolicyType("collapse");
		}
	}
}
