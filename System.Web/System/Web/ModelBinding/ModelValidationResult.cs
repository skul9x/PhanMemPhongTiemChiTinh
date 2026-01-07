using System;

namespace System.Web.ModelBinding
{
	// Token: 0x0200065E RID: 1630
	public class ModelValidationResult
	{
		// Token: 0x1700171F RID: 5919
		// (get) Token: 0x0600501B RID: 20507 RVA: 0x00114DC3 File Offset: 0x00112FC3
		// (set) Token: 0x0600501C RID: 20508 RVA: 0x00114DD4 File Offset: 0x00112FD4
		public string MemberName
		{
			get
			{
				return this._memberName ?? string.Empty;
			}
			set
			{
				this._memberName = value;
			}
		}

		// Token: 0x17001720 RID: 5920
		// (get) Token: 0x0600501D RID: 20509 RVA: 0x00114DDD File Offset: 0x00112FDD
		// (set) Token: 0x0600501E RID: 20510 RVA: 0x00114DEE File Offset: 0x00112FEE
		public string Message
		{
			get
			{
				return this._message ?? string.Empty;
			}
			set
			{
				this._message = value;
			}
		}

		// Token: 0x04002AAF RID: 10927
		private string _memberName;

		// Token: 0x04002AB0 RID: 10928
		private string _message;
	}
}
