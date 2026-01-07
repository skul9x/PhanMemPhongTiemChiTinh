using System;
using System.Threading;
using System.Threading.Tasks;

namespace System.Web.Http.Filters
{
	/// <summary>Defines the methods that are required for an exception filter.</summary>
	// Token: 0x0200005F RID: 95
	public interface IExceptionFilter : IFilter
	{
		/// <summary>Executes an asynchronous exception filter.</summary>
		/// <returns>An asynchronous exception filter.</returns>
		/// <param name="actionExecutedContext">The action executed context.</param>
		/// <param name="cancellationToken">The cancellation token.</param>
		// Token: 0x06000228 RID: 552
		Task ExecuteExceptionFilterAsync(HttpActionExecutedContext actionExecutedContext, CancellationToken cancellationToken);
	}
}
