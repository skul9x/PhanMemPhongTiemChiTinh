using System;

namespace System.Web.Http.SelfHost.ServiceModel.Channels
{
	// Token: 0x0200002D RID: 45
	internal class CompletedAsyncResult<T> : AsyncResult
	{
		// Token: 0x060001EF RID: 495 RVA: 0x00007BE4 File Offset: 0x00005DE4
		public CompletedAsyncResult(T data, AsyncCallback callback, object state) : base(callback, state)
		{
			this.data = data;
			base.Complete(true);
		}

		// Token: 0x060001F0 RID: 496 RVA: 0x00007BFC File Offset: 0x00005DFC
		public static T End(IAsyncResult result)
		{
			CompletedAsyncResult<T> completedAsyncResult = AsyncResult.End<CompletedAsyncResult<T>>(result);
			return completedAsyncResult.data;
		}

		// Token: 0x0400008F RID: 143
		private T data;
	}
}
