using System;

namespace SolrNet.Commands.Parameters
{
	// Token: 0x02000037 RID: 55
	public abstract class TermsSort : IEquatable<TermsSort>
	{
		// Token: 0x060000EC RID: 236 RVA: 0x00003983 File Offset: 0x00001B83
		internal TermsSort()
		{
		}

		// Token: 0x060000ED RID: 237 RVA: 0x00003990 File Offset: 0x00001B90
		public bool Equals(TermsSort other)
		{
			return other != null && this.ToString() == other.ToString();
		}

		// Token: 0x060000EE RID: 238 RVA: 0x000039C4 File Offset: 0x00001BC4
		public override bool Equals(object obj)
		{
			return this.Equals(obj as TermsSort);
		}

		// Token: 0x060000EF RID: 239 RVA: 0x000039E4 File Offset: 0x00001BE4
		public override int GetHashCode()
		{
			return this.ToString().GetHashCode();
		}

		// Token: 0x0400006D RID: 109
		public static readonly TermsSort Count = new TermsSort.TermsSort_Count();

		// Token: 0x0400006E RID: 110
		public static readonly TermsSort Index = new TermsSort.TermsSort_Index();

		// Token: 0x02000038 RID: 56
		private class TermsSort_Count : TermsSort
		{
			// Token: 0x060000F1 RID: 241 RVA: 0x00003A18 File Offset: 0x00001C18
			public override string ToString()
			{
				return "count";
			}
		}

		// Token: 0x02000039 RID: 57
		private class TermsSort_Index : TermsSort
		{
			// Token: 0x060000F3 RID: 243 RVA: 0x00003A38 File Offset: 0x00001C38
			public override string ToString()
			{
				return "index";
			}
		}
	}
}
