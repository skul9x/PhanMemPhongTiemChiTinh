using System;
using System.Threading;
using System.Threading.Tasks;

namespace System.Web.Http.Filters
{
	/// <summary>Represents the attributes for the exception filter.</summary>
	// Token: 0x02000060 RID: 96
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = true)]
	public abstract class ExceptionFilterAttribute : FilterAttribute, IExceptionFilter, IFilter
	{
		/// <summary>Raises the exception event.</summary>
		/// <param name="actionExecutedContext">The context for the action.</param>
		// Token: 0x06000229 RID: 553 RVA: 0x0000980B File Offset: 0x00007A0B
		public virtual void OnException(HttpActionExecutedContext actionExecutedContext)
		{
		}

		/// <summary>Asynchronously executes the exception filter.</summary>
		/// <returns>The result of the execution.</returns>
		/// <param name="actionExecutedContext">The context for the action.</param>
		/// <param name="cancellationToken">The cancellation context.</param>
		// Token: 0x0600022A RID: 554 RVA: 0x0000980D File Offset: 0x00007A0D
		Task IExceptionFilter.ExecuteExceptionFilterAsync(HttpActionExecutedContext actionExecutedContext, CancellationToken cancellationToken)
		{
			if (actionExecutedContext == null)
			{
				throw Error.ArgumentNull("actionExecutedContext");
			}
			this.OnException(actionExecutedContext);
			return TaskHelpers.Completed();
		}
	}
}
