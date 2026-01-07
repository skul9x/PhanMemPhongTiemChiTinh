using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Controllers;

namespace System.Web.Http.Filters
{
	/// <summary>No content here will be updated; please do not add material here.</summary>
	// Token: 0x02000051 RID: 81
	public interface IAuthorizationFilter : IFilter
	{
		/// <summary>Executes the authorization filter to synchronize.</summary>
		/// <returns>The authorization filter to synchronize.</returns>
		/// <param name="actionContext">The action context.</param>
		/// <param name="cancellationToken">The cancellation token associated with the filter.</param>
		/// <param name="continuation">The continuation.</param>
		// Token: 0x060001CC RID: 460
		Task<HttpResponseMessage> ExecuteAuthorizationFilterAsync(HttpActionContext actionContext, CancellationToken cancellationToken, Func<Task<HttpResponseMessage>> continuation);
	}
}
