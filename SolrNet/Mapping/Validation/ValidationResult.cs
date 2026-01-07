using System;

namespace SolrNet.Mapping.Validation
{
	// Token: 0x02000123 RID: 291
	public abstract class ValidationResult
	{
		// Token: 0x1700014F RID: 335
		// (get) Token: 0x060005FC RID: 1532 RVA: 0x00015AA4 File Offset: 0x00013CA4
		public string Message
		{
			get
			{
				return this.message;
			}
		}

		// Token: 0x060005FD RID: 1533 RVA: 0x00015ABC File Offset: 0x00013CBC
		protected ValidationResult(string message)
		{
			this.message = message;
		}

		// Token: 0x04000228 RID: 552
		private readonly string message;
	}
}
