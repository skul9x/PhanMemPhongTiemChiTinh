using System;
using System.ServiceModel;
using System.ServiceModel.Channels;

namespace System.Web.Http.SelfHost.ServiceModel.Channels
{
	// Token: 0x02000028 RID: 40
	internal class BufferManagerOutputStream : BufferedOutputStream
	{
		// Token: 0x060001CC RID: 460 RVA: 0x00007A28 File Offset: 0x00005C28
		public BufferManagerOutputStream(string quotaExceededString, int initialSize, int maxSize, BufferManager bufferManager) : base(initialSize, maxSize, bufferManager)
		{
			this._quotaExceededString = quotaExceededString;
		}

		// Token: 0x060001CD RID: 461 RVA: 0x00007A3B File Offset: 0x00005C3B
		public void Init(int initialSize, int maxSizeQuota, BufferManager bufferManager)
		{
			this.Init(initialSize, maxSizeQuota, maxSizeQuota, bufferManager);
		}

		// Token: 0x060001CE RID: 462 RVA: 0x00007A47 File Offset: 0x00005C47
		public void Init(int initialSize, int maxSizeQuota, int effectiveMaxSize, BufferManager bufferManager)
		{
			base.Reinitialize(initialSize, maxSizeQuota, effectiveMaxSize, bufferManager);
		}

		// Token: 0x060001CF RID: 463 RVA: 0x00007A54 File Offset: 0x00005C54
		protected override Exception CreateQuotaExceededException(int maxSizeQuota)
		{
			string message = Error.Format(this._quotaExceededString, new object[]
			{
				maxSizeQuota
			});
			return new QuotaExceededException(message);
		}

		// Token: 0x0400008B RID: 139
		private readonly string _quotaExceededString;
	}
}
