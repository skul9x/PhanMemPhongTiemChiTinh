using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Controllers;
using System.Web.Http.Properties;

namespace System.Web.Http.Filters
{
	/// <summary>Represents the base class for all action-filter attributes.</summary>
	// Token: 0x0200005E RID: 94
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = true)]
	public abstract class ActionFilterAttribute : FilterAttribute, IActionFilter, IFilter
	{
		/// <summary>Occurs before the action method is invoked.</summary>
		/// <param name="actionContext">The action context.</param>
		// Token: 0x06000223 RID: 547 RVA: 0x00009615 File Offset: 0x00007815
		public virtual void OnActionExecuting(HttpActionContext actionContext)
		{
		}

		/// <summary>Occurs after the action method is invoked.</summary>
		/// <param name="actionExecutedContext">The action executed context.</param>
		// Token: 0x06000224 RID: 548 RVA: 0x00009617 File Offset: 0x00007817
		public virtual void OnActionExecuted(HttpActionExecutedContext actionExecutedContext)
		{
		}

		/// <summary>Executes the filter action asynchronously.</summary>
		/// <returns>The newly created task for this operation.</returns>
		/// <param name="actionContext">The action context.</param>
		/// <param name="cancellationToken">The cancellation token assigned for this task.</param>
		/// <param name="continuation">The delegate function to continue after the action method is invoked.</param>
		// Token: 0x06000225 RID: 549 RVA: 0x000096D4 File Offset: 0x000078D4
		Task<HttpResponseMessage> IActionFilter.ExecuteActionFilterAsync(HttpActionContext actionContext, CancellationToken cancellationToken, Func<Task<HttpResponseMessage>> continuation)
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
				this.OnActionExecuting(actionContext);
			}
			catch (Exception exception)
			{
				return TaskHelpers.FromError<HttpResponseMessage>(exception);
			}
			if (actionContext.Response != null)
			{
				return TaskHelpers.FromResult<HttpResponseMessage>(actionContext.Response);
			}
			Task<HttpResponseMessage> task = continuation();
			bool calledOnActionExecuted = false;
			return task.Then(delegate(HttpResponseMessage response)
			{
				calledOnActionExecuted = true;
				Tuple<HttpResponseMessage, Exception> tuple = this.CallOnActionExecuted(actionContext, response, null);
				if (tuple.Item1 == null)
				{
					return TaskHelpers.FromError<HttpResponseMessage>(tuple.Item2);
				}
				return TaskHelpers.FromResult<HttpResponseMessage>(tuple.Item1);
			}, cancellationToken, false).Catch(delegate(CatchInfo<HttpResponseMessage> info)
			{
				if (calledOnActionExecuted)
				{
					actionContext.Response = null;
					return info.Throw();
				}
				ActionFilterAttribute <>4__this = this;
				Exception exception2 = info.Exception;
				Tuple<HttpResponseMessage, Exception> tuple = <>4__this.CallOnActionExecuted(actionContext, null, exception2);
				if (tuple.Item1 == null)
				{
					return info.Throw(tuple.Item2);
				}
				return info.Handled(tuple.Item1);
			}, cancellationToken);
		}

		// Token: 0x06000226 RID: 550 RVA: 0x00009794 File Offset: 0x00007994
		private Tuple<HttpResponseMessage, Exception> CallOnActionExecuted(HttpActionContext actionContext, HttpResponseMessage response = null, Exception exception = null)
		{
			HttpActionExecutedContext httpActionExecutedContext = new HttpActionExecutedContext(actionContext, exception)
			{
				Response = response
			};
			this.OnActionExecuted(httpActionExecutedContext);
			if (httpActionExecutedContext.Response != null)
			{
				return new Tuple<HttpResponseMessage, Exception>(httpActionExecutedContext.Response, null);
			}
			if (httpActionExecutedContext.Exception != null)
			{
				return new Tuple<HttpResponseMessage, Exception>(null, httpActionExecutedContext.Exception);
			}
			throw Error.InvalidOperation(SRResources.ActionFilterAttribute_MustSupplyResponseOrException, new object[]
			{
				base.GetType().Name
			});
		}
	}
}
