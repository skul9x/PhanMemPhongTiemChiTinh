using System;

namespace Castle.Core
{
	// Token: 0x0200000C RID: 12
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
	public class PooledAttribute : LifestyleAttribute
	{
		// Token: 0x0600001A RID: 26 RVA: 0x000021E8 File Offset: 0x000011E8
		public PooledAttribute() : this(PooledAttribute.Initial_PoolSize, PooledAttribute.Max_PoolSize)
		{
		}

		// Token: 0x0600001B RID: 27 RVA: 0x000021FA File Offset: 0x000011FA
		public PooledAttribute(int initialPoolSize, int maxPoolSize) : base(LifestyleType.Pooled)
		{
			this.initialPoolSize = initialPoolSize;
			this.maxPoolSize = maxPoolSize;
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600001C RID: 28 RVA: 0x00002211 File Offset: 0x00001211
		public int InitialPoolSize
		{
			get
			{
				return this.initialPoolSize;
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600001D RID: 29 RVA: 0x00002219 File Offset: 0x00001219
		public int MaxPoolSize
		{
			get
			{
				return this.maxPoolSize;
			}
		}

		// Token: 0x04000009 RID: 9
		private static readonly int Initial_PoolSize = 5;

		// Token: 0x0400000A RID: 10
		private static readonly int Max_PoolSize = 15;

		// Token: 0x0400000B RID: 11
		private readonly int initialPoolSize;

		// Token: 0x0400000C RID: 12
		private readonly int maxPoolSize;
	}
}
