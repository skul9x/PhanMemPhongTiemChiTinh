using System;

namespace SolrNet
{
	// Token: 0x020000A4 RID: 164
	public class FacetDateOther
	{
		// Token: 0x06000395 RID: 917 RVA: 0x0000BA03 File Offset: 0x00009C03
		protected FacetDateOther(string value)
		{
			this.value = value;
		}

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x06000396 RID: 918 RVA: 0x0000BA18 File Offset: 0x00009C18
		public static FacetDateOther Before
		{
			get
			{
				return new FacetDateOther("before");
			}
		}

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x06000397 RID: 919 RVA: 0x0000BA34 File Offset: 0x00009C34
		public static FacetDateOther After
		{
			get
			{
				return new FacetDateOther("after");
			}
		}

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x06000398 RID: 920 RVA: 0x0000BA50 File Offset: 0x00009C50
		public static FacetDateOther Between
		{
			get
			{
				return new FacetDateOther("between");
			}
		}

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x06000399 RID: 921 RVA: 0x0000BA6C File Offset: 0x00009C6C
		public static FacetDateOther None
		{
			get
			{
				return new FacetDateOther("none");
			}
		}

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x0600039A RID: 922 RVA: 0x0000BA88 File Offset: 0x00009C88
		public static FacetDateOther All
		{
			get
			{
				return new FacetDateOther("all");
			}
		}

		// Token: 0x0600039B RID: 923 RVA: 0x0000BAA4 File Offset: 0x00009CA4
		public override bool Equals(object obj)
		{
			FacetDateOther facetDateOther = obj as FacetDateOther;
			return facetDateOther != null && facetDateOther.value == this.value;
		}

		// Token: 0x0600039C RID: 924 RVA: 0x0000BAE0 File Offset: 0x00009CE0
		public override int GetHashCode()
		{
			return this.value.GetHashCode();
		}

		// Token: 0x0600039D RID: 925 RVA: 0x0000BB00 File Offset: 0x00009D00
		public override string ToString()
		{
			return this.value;
		}

		// Token: 0x04000179 RID: 377
		protected readonly string value;
	}
}
