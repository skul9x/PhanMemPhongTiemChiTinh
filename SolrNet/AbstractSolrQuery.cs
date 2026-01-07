using System;

namespace SolrNet
{
	// Token: 0x02000003 RID: 3
	public abstract class AbstractSolrQuery : ISolrQuery
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public AbstractSolrQuery Not()
		{
			return new SolrNotQuery(this);
		}

		// Token: 0x06000002 RID: 2 RVA: 0x00002068 File Offset: 0x00000268
		public AbstractSolrQuery Required()
		{
			return new SolrRequiredQuery(this);
		}

		// Token: 0x06000003 RID: 3 RVA: 0x00002080 File Offset: 0x00000280
		public AbstractSolrQuery Boost(double factor)
		{
			return new SolrQueryBoost(this, factor);
		}

		// Token: 0x06000004 RID: 4 RVA: 0x0000209C File Offset: 0x0000029C
		public static AbstractSolrQuery operator &(AbstractSolrQuery a, AbstractSolrQuery b)
		{
			if (a == null)
			{
				throw new ArgumentNullException("a");
			}
			if (b == null)
			{
				throw new ArgumentNullException("b");
			}
			return new SolrMultipleCriteriaQuery(new AbstractSolrQuery[]
			{
				a,
				b
			}, "AND");
		}

		// Token: 0x06000005 RID: 5 RVA: 0x000020F4 File Offset: 0x000002F4
		public static AbstractSolrQuery operator |(AbstractSolrQuery a, AbstractSolrQuery b)
		{
			if (a == null)
			{
				throw new ArgumentNullException("a");
			}
			if (b == null)
			{
				throw new ArgumentNullException("b");
			}
			return new SolrMultipleCriteriaQuery(new AbstractSolrQuery[]
			{
				a,
				b
			}, "OR");
		}

		// Token: 0x06000006 RID: 6 RVA: 0x0000214C File Offset: 0x0000034C
		public static AbstractSolrQuery operator +(AbstractSolrQuery a, AbstractSolrQuery b)
		{
			if (a == null)
			{
				throw new ArgumentNullException("a");
			}
			if (b == null)
			{
				throw new ArgumentNullException("b");
			}
			return new SolrMultipleCriteriaQuery(new AbstractSolrQuery[]
			{
				a,
				b
			});
		}

		// Token: 0x06000007 RID: 7 RVA: 0x000021A0 File Offset: 0x000003A0
		public static AbstractSolrQuery operator -(AbstractSolrQuery a, AbstractSolrQuery b)
		{
			if (a == null)
			{
				throw new ArgumentNullException("a");
			}
			if (b == null)
			{
				throw new ArgumentNullException("b");
			}
			return new SolrMultipleCriteriaQuery(new AbstractSolrQuery[]
			{
				a,
				b.Not()
			});
		}

		// Token: 0x06000008 RID: 8 RVA: 0x000021F8 File Offset: 0x000003F8
		public static bool operator false(AbstractSolrQuery a)
		{
			return false;
		}

		// Token: 0x06000009 RID: 9 RVA: 0x0000220C File Offset: 0x0000040C
		public static bool operator true(AbstractSolrQuery a)
		{
			return false;
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002220 File Offset: 0x00000420
		public static AbstractSolrQuery operator !(AbstractSolrQuery a)
		{
			if (a == null)
			{
				throw new ArgumentNullException("a");
			}
			return a.Not();
		}
	}
}
