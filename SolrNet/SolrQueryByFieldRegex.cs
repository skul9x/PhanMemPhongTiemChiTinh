using System;

namespace SolrNet
{
	// Token: 0x02000133 RID: 307
	public class SolrQueryByFieldRegex : AbstractSolrQuery
	{
		// Token: 0x06000664 RID: 1636 RVA: 0x0001C6F8 File Offset: 0x0001A8F8
		public SolrQueryByFieldRegex(string fieldName, string regularExpression)
		{
			this.fieldName = fieldName;
			this.expression = regularExpression;
		}

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x06000665 RID: 1637 RVA: 0x0001C714 File Offset: 0x0001A914
		public string FieldName
		{
			get
			{
				return this.fieldName;
			}
		}

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x06000666 RID: 1638 RVA: 0x0001C72C File Offset: 0x0001A92C
		public string Expression
		{
			get
			{
				return this.expression;
			}
		}

		// Token: 0x0400025B RID: 603
		private readonly string fieldName;

		// Token: 0x0400025C RID: 604
		private readonly string expression;
	}
}
