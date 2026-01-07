using System;

namespace SolrNet
{
	// Token: 0x02000137 RID: 311
	public class SolrQueryByField : AbstractSolrQuery
	{
		// Token: 0x0600066F RID: 1647 RVA: 0x0001C7F8 File Offset: 0x0001A9F8
		public SolrQueryByField(string fieldName, string fieldValue)
		{
			this.fieldName = fieldName;
			this.fieldValue = fieldValue;
			this.Quoted = true;
		}

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x06000670 RID: 1648 RVA: 0x0001C81C File Offset: 0x0001AA1C
		// (set) Token: 0x06000671 RID: 1649 RVA: 0x0001C833 File Offset: 0x0001AA33
		public bool Quoted { get; set; }

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x06000672 RID: 1650 RVA: 0x0001C83C File Offset: 0x0001AA3C
		public string FieldName
		{
			get
			{
				return this.fieldName;
			}
		}

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x06000673 RID: 1651 RVA: 0x0001C854 File Offset: 0x0001AA54
		public string FieldValue
		{
			get
			{
				return this.fieldValue;
			}
		}

		// Token: 0x04000262 RID: 610
		private readonly string fieldName;

		// Token: 0x04000263 RID: 611
		private readonly string fieldValue;
	}
}
