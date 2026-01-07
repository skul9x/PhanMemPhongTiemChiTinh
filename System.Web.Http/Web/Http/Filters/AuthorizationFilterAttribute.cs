using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Controllers;

namespace System.Web.Http.Filters
{
	/// <summary>No content here will be updated; please do not add material here.</summary>
	// Token: 0x02000052 RID: 82
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = true)]
	public abstract class AuthorizationFilterAttribute : FilterAttribute, IAuthorizationFilter, IFilter
	{
		/// <summary>Calls when a process requests authorization.</summary>
		/// <param name="actionContext">The action context, which encapsulates information for using <see cref="T:System.Web.Http.Filters.AuthorizationFilterAttribute" />.</param>
		// Token: 0x060001CD RID: 461 RVA: 0x000084C6 File Offset: 0x000066C6
		public virtual void OnAuthorization(HttpActionContext actionContext)
		{
		}

		/// <summary>Executes the authorization filter during synchronization.</summary>
		/// <returns>The authorization filter during synchronization.</returns>
		/// <param name="actionContext">The action context, which encapsulates information for using <see cref="T:System.Web.Http.Filters.AuthorizationFilterAttribute" />.</param>
		/// <param name="cancellationToken">The cancellation token that cancels the operation.</param>
		/// <param name="continuation">A continuation of the operation.</param>
		// Token: 0x060001CE RID: 462 RVA: 0x000084C8 File Offset: 0x000066C8
		Task<HttpResponseMessage> IAuthorizationFilter.ExecuteAuthorizationFilterAsync(HttpActionContext actionContext, CancellationToken cancellationToken, Func<Task<HttpResponseMessage>> continuation)
		{
			if (actionContext == null)
			{
				throw Error.ArgumentNull("actionContext");
			}
			if (continuation == null)
			{
				throw Error.ArgumentNull("continuation");
			}
			try
			{
				this.OnAuthorization(actionContext);
			}
			catch (Exception exception)
			{
				return TaskHelpers.FromError<HttpResponseMessage>(exception);
			}
			if (actionContext.Response != null)
			{
				return TaskHelpers.FromResult<HttpResponseMessage>(actionContext.Response);
			}
			return continuation();
		}
	}
}
