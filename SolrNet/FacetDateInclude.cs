using System;

namespace SolrNet
{
	// Token: 0x020000A5 RID: 165
	public class FacetDateInclude
	{
		// Token: 0x0600039E RID: 926 RVA: 0x0000BB18 File Offset: 0x00009D18
		protected FacetDateInclude(string value)
		{
			this.value = value;
		}

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x0600039F RID: 927 RVA: 0x0000BB2C File Offset: 0x00009D2C
		public static FacetDateInclude Lower
		{
			get
			{
				return new FacetDateInclude("lower");
			}
		}

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x060003A0 RID: 928 RVA: 0x0000BB48 File Offset: 0x00009D48
		public static FacetDateInclude Upper
		{
			get
			{
				return new FacetDateInclude("upper");
			}
		}

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x060003A1 RID: 929 RVA: 0x0000BB64 File Offset: 0x00009D64
		public static FacetDateInclude Edge
		{
			get
			{
				return new FacetDateInclude("edge");
			}
		}

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x060003A2 RID: 930 RVA: 0x0000BB80 File Offset: 0x00009D80
		public static FacetDateInclude Outer
		{
			get
			{
				return new FacetDateInclude("outer");
			}
		}

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x060003A3 RID: 931 RVA: 0x0000BB9C File Offset: 0x00009D9C
		public static FacetDateInclude All
		{
			get
			{
				return new FacetDateInclude("all");
			}
		}

		// Token: 0x060003A4 RID: 932 RVA: 0x0000BBB8 File Offset: 0x00009DB8
		public override bool Equals(object obj)
		{
			FacetDateInclude facetDateInclude = obj as FacetDateInclude;
			return facetDateInclude != null && facetDateInclude.value == this.value;
		}

		// Token: 0x060003A5 RID: 933 RVA: 0x0000BBF4 File Offset: 0x00009DF4
		public override int GetHashCode()
		{
			return this.value.GetHashCode();
		}

		// Token: 0x060003A6 RID: 934 RVA: 0x0000BC14 File Offset: 0x00009E14
		public override string ToString()
		{
			return this.value;
		}

		// Token: 0x0400017A RID: 378
		protected readonly string value;
	}
}
