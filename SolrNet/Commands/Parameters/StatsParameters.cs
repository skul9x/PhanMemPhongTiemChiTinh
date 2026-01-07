using System;
using System.Collections.Generic;

namespace SolrNet.Commands.Parameters
{
	// Token: 0x0200006B RID: 107
	public class StatsParameters
	{
		// Token: 0x1700009E RID: 158
		// (get) Token: 0x0600021D RID: 541 RVA: 0x0000666C File Offset: 0x0000486C
		// (set) Token: 0x0600021E RID: 542 RVA: 0x00006683 File Offset: 0x00004883
		public IDictionary<string, ICollection<string>> FieldsWithFacets { get; set; }

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x0600021F RID: 543 RVA: 0x0000668C File Offset: 0x0000488C
		// (set) Token: 0x06000220 RID: 544 RVA: 0x000066A3 File Offset: 0x000048A3
		public ICollection<string> Facets { get; set; }

		// Token: 0x06000221 RID: 545 RVA: 0x000066AC File Offset: 0x000048AC
		public StatsParameters AddFacet(string facet)
		{
			this.Facets.Add(facet);
			return this;
		}

		// Token: 0x06000222 RID: 546 RVA: 0x000066CC File Offset: 0x000048CC
		public StatsParameters AddField(string field)
		{
			if (field == null)
			{
				throw new ArgumentNullException("field");
			}
			this.FieldsWithFacets[field] = new List<string>();
			return this;
		}

		// Token: 0x06000223 RID: 547 RVA: 0x00006708 File Offset: 0x00004908
		public StatsParameters AddFieldWithFacet(string field, string facet)
		{
			if (field == null)
			{
				throw new ArgumentNullException("field");
			}
			this.FieldsWithFacets[field] = new List<string>
			{
				facet
			};
			return this;
		}

		// Token: 0x06000224 RID: 548 RVA: 0x00006750 File Offset: 0x00004950
		public StatsParameters AddFieldWithFacets(string field, IEnumerable<string> facets)
		{
			if (field == null)
			{
				throw new ArgumentNullException("field");
			}
			if (facets == null)
			{
				throw new ArgumentNullException("facets");
			}
			this.FieldsWithFacets[field] = new List<string>(facets);
			return this;
		}

		// Token: 0x06000225 RID: 549 RVA: 0x000067A4 File Offset: 0x000049A4
		public StatsParameters AddFieldWithFacets(string field, params string[] facets)
		{
			return this.AddFieldWithFacets(field, (IEnumerable<string>)facets);
		}

		// Token: 0x06000226 RID: 550 RVA: 0x000067C3 File Offset: 0x000049C3
		public StatsParameters()
		{
			this.FieldsWithFacets = new Dictionary<string, ICollection<string>>();
			this.Facets = new List<string>();
		}
	}
}
