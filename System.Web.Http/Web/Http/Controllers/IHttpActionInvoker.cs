using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace System.Web.Http.Controllers
{
	/// <summary>Contains method that is used to invoke HTTP operation.</summary>
	// Token: 0x0200004D RID: 77
	public interface IHttpActionInvoker
	{
		/// <summary>Executes asynchronously the HTTP operation.</summary>
		/// <returns>The newly started task.</returns>
		/// <param name="actionContext">The execution context.</param>
		/// <param name="cancellationToken">The cancellation token assigned for the HTTP operation.</param>
		// Token: 0x060001C3 RID: 451
		Task<HttpResponseMessage> InvokeActionAsync(HttpActionContext actionContext, CancellationToken cancellationToken);
	}
}
