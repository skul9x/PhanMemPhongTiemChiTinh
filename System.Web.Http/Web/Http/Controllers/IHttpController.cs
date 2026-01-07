using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace System.Web.Http.Controllers
{
	/// <summary>No content here will be updated; please do not add material here.</summary>
	// Token: 0x0200009F RID: 159
	public interface IHttpController
	{
		/// <summary>Executes the controller for synchronization.</summary>
		/// <returns>The controller.</returns>
		/// <param name="controllerContext">The current context for a test controller.</param>
		/// <param name="cancellationToken">The notification that cancels the operation.</param>
		// Token: 0x06000397 RID: 919
		Task<HttpResponseMessage> ExecuteAsync(HttpControllerContext controllerContext, CancellationToken cancellationToken);
	}
}
