using System;

namespace System.Web.ModelBinding
{
	// Token: 0x02000657 RID: 1623
	[Serializable]
	public class ModelError
	{
		// Token: 0x06004FB7 RID: 20407 RVA: 0x001145FC File Offset: 0x001127FC
		public ModelError(Exception exception) : this(exception, null)
		{
		}

		// Token: 0x06004FB8 RID: 20408 RVA: 0x00114606 File Offset: 0x00112806
		public ModelError(Exception exception, string errorMessage) : this(errorMessage)
		{
			if (exception == null)
			{
				throw new ArgumentNullException("exception");
			}
			this.Exception = exception;
		}

		// Token: 0x06004FB9 RID: 20409 RVA: 0x00114624 File Offset: 0x00112824
		public ModelError(string errorMessage)
		{
			this.ErrorMessage = (errorMessage ?? string.Empty);
		}

		// Token: 0x170016F8 RID: 5880
		// (get) Token: 0x06004FBA RID: 20410 RVA: 0x0011463C File Offset: 0x0011283C
		// (set) Token: 0x06004FBB RID: 20411 RVA: 0x00114644 File Offset: 0x00112844
		public Exception Exception { get; private set; }

		// Token: 0x170016F9 RID: 5881
		// (get) Token: 0x06004FBC RID: 20412 RVA: 0x0011464D File Offset: 0x0011284D
		// (set) Token: 0x06004FBD RID: 20413 RVA: 0x00114655 File Offset: 0x00112855
		public string ErrorMessage { get; private set; }
	}
}
