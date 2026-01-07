using System;

namespace SolrNet.Schema
{
	// Token: 0x02000121 RID: 289
	public class SolrFieldType
	{
		// Token: 0x060005EA RID: 1514 RVA: 0x0001585C File Offset: 0x00013A5C
		public SolrFieldType(string name, string type)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			this.Name = name;
			this.Type = type;
		}

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x060005EB RID: 1515 RVA: 0x000158B0 File Offset: 0x00013AB0
		// (set) Token: 0x060005EC RID: 1516 RVA: 0x000158C7 File Offset: 0x00013AC7
		public string Name { get; private set; }

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x060005ED RID: 1517 RVA: 0x000158D0 File Offset: 0x00013AD0
		// (set) Token: 0x060005EE RID: 1518 RVA: 0x000158E7 File Offset: 0x00013AE7
		public string Type { get; private set; }
	}
}
