using System;

namespace SolrNet
{
	// Token: 0x02000111 RID: 273
	public class RandomSortOrder : SortOrder
	{
		// Token: 0x060005B0 RID: 1456 RVA: 0x000149E7 File Offset: 0x00012BE7
		public RandomSortOrder(string fieldName) : base(fieldName + "_" + RandomSortOrder.rnd.Next())
		{
		}

		// Token: 0x060005B1 RID: 1457 RVA: 0x00014A0C File Offset: 0x00012C0C
		public RandomSortOrder(string fieldName, Order order) : base(fieldName + "_" + RandomSortOrder.rnd.Next(), order)
		{
		}

		// Token: 0x060005B2 RID: 1458 RVA: 0x00014A32 File Offset: 0x00012C32
		public RandomSortOrder(string fieldName, string seed) : base(fieldName + "_" + seed)
		{
		}

		// Token: 0x060005B3 RID: 1459 RVA: 0x00014A49 File Offset: 0x00012C49
		public RandomSortOrder(string fieldName, string seed, Order order) : base(fieldName + "_" + seed, order)
		{
		}

		// Token: 0x0400020E RID: 526
		private const string separator = "_";

		// Token: 0x0400020F RID: 527
		private static readonly Random rnd = new Random();
	}
}
