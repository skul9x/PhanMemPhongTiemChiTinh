using System;
using System.Collections.Generic;
using System.Linq;

namespace SolrNet.Schema
{
	// Token: 0x02000122 RID: 290
	public class SolrSchema
	{
		// Token: 0x1700014A RID: 330
		// (get) Token: 0x060005EF RID: 1519 RVA: 0x000158F0 File Offset: 0x00013AF0
		// (set) Token: 0x060005F0 RID: 1520 RVA: 0x00015907 File Offset: 0x00013B07
		public List<SolrFieldType> SolrFieldTypes { get; set; }

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x060005F1 RID: 1521 RVA: 0x00015910 File Offset: 0x00013B10
		// (set) Token: 0x060005F2 RID: 1522 RVA: 0x00015927 File Offset: 0x00013B27
		public List<SolrField> SolrFields { get; set; }

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x060005F3 RID: 1523 RVA: 0x00015930 File Offset: 0x00013B30
		// (set) Token: 0x060005F4 RID: 1524 RVA: 0x00015947 File Offset: 0x00013B47
		public List<SolrDynamicField> SolrDynamicFields { get; set; }

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x060005F5 RID: 1525 RVA: 0x00015950 File Offset: 0x00013B50
		// (set) Token: 0x060005F6 RID: 1526 RVA: 0x00015967 File Offset: 0x00013B67
		public List<SolrCopyField> SolrCopyFields { get; set; }

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x060005F7 RID: 1527 RVA: 0x00015970 File Offset: 0x00013B70
		// (set) Token: 0x060005F8 RID: 1528 RVA: 0x00015987 File Offset: 0x00013B87
		public string UniqueKey { get; set; }

		// Token: 0x060005F9 RID: 1529 RVA: 0x00015990 File Offset: 0x00013B90
		public SolrSchema()
		{
			this.SolrFieldTypes = new List<SolrFieldType>();
			this.SolrFields = new List<SolrField>();
			this.SolrDynamicFields = new List<SolrDynamicField>();
			this.SolrCopyFields = new List<SolrCopyField>();
		}

		// Token: 0x060005FA RID: 1530 RVA: 0x000159CC File Offset: 0x00013BCC
		public SolrField FindSolrFieldByName(string name)
		{
			foreach (SolrField solrField in this.SolrFields)
			{
				if (solrField.Name.Equals(name))
				{
					return solrField;
				}
			}
			return null;
		}

		// Token: 0x060005FB RID: 1531 RVA: 0x00015A6C File Offset: 0x00013C6C
		public SolrFieldType FindSolrFieldTypeByName(string name)
		{
			return this.SolrFieldTypes.FirstOrDefault((SolrFieldType t) => t.Name == name);
		}
	}
}
