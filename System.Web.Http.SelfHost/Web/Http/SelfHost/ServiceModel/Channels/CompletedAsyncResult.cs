using System;

namespace System.Web.Http.SelfHost.ServiceModel.Channels
{
	// Token: 0x0200002C RID: 44
	internal class CompletedAsyncResult : AsyncResult
	{
		// Token: 0x060001ED RID: 493 RVA: 0x00007BCA File Offset: 0x00005DCA
		public CompletedAsyncResult(AsyncCallback callback, object state) : base(callback, state)
		{
			base.Complete(true);
		}

		// Token: 0x060001EE RID: 494 RVA: 0x00007BDB File Offset: 0x00005DDB
		public static void End(IAsyncResult result)
		{
			AsyncResult.End<CompletedAsyncResult>(result);
		}
	}
}
