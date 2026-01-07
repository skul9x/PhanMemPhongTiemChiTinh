using System;
using System.Collections.Generic;

namespace SolrNet.Commands.Parameters
{
	// Token: 0x02000024 RID: 36
	public class CommonQueryOptions
	{
		// Token: 0x0600005B RID: 91 RVA: 0x00002F98 File Offset: 0x00001198
		public CommonQueryOptions()
		{
			this.Fields = new List<string>();
			this.FilterQueries = new List<ISolrQuery>();
			this.Facet = new FacetParameters();
			this.ExtraParams = new Dictionary<string, string>();
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600005C RID: 92 RVA: 0x00002FD4 File Offset: 0x000011D4
		// (set) Token: 0x0600005D RID: 93 RVA: 0x00002FEB File Offset: 0x000011EB
		public ICollection<string> Fields { get; set; }

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x0600005E RID: 94 RVA: 0x00002FF4 File Offset: 0x000011F4
		// (set) Token: 0x0600005F RID: 95 RVA: 0x0000300B File Offset: 0x0000120B
		[Obsolete("Use StartOrCursor instead, setting StartOrCursor.Start")]
		public int? Start { get; set; }

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000060 RID: 96 RVA: 0x00003014 File Offset: 0x00001214
		// (set) Token: 0x06000061 RID: 97 RVA: 0x0000302B File Offset: 0x0000122B
		public StartOrCursor StartOrCursor { get; set; }

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000062 RID: 98 RVA: 0x00003034 File Offset: 0x00001234
		// (set) Token: 0x06000063 RID: 99 RVA: 0x0000304B File Offset: 0x0000124B
		public int? Rows { get; set; }

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000064 RID: 100 RVA: 0x00003054 File Offset: 0x00001254
		// (set) Token: 0x06000065 RID: 101 RVA: 0x0000306B File Offset: 0x0000126B
		public FacetParameters Facet { get; set; }

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000066 RID: 102 RVA: 0x00003074 File Offset: 0x00001274
		// (set) Token: 0x06000067 RID: 103 RVA: 0x0000308B File Offset: 0x0000128B
		public ICollection<ISolrQuery> FilterQueries { get; set; }

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000068 RID: 104 RVA: 0x00003094 File Offset: 0x00001294
		// (set) Token: 0x06000069 RID: 105 RVA: 0x000030AB File Offset: 0x000012AB
		public IEnumerable<KeyValuePair<string, string>> ExtraParams { get; set; }

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x0600006A RID: 106 RVA: 0x000030B4 File Offset: 0x000012B4
		// (set) Token: 0x0600006B RID: 107 RVA: 0x000030CB File Offset: 0x000012CB
		public bool Debug { get; set; }
	}
}
