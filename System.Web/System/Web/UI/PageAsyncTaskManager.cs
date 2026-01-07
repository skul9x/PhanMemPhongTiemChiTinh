using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

namespace System.Web.UI
{
	// Token: 0x0200023A RID: 570
	internal sealed class PageAsyncTaskManager
	{
		// Token: 0x06001AB8 RID: 6840 RVA: 0x00053C1B File Offset: 0x00051E1B
		public void EnqueueTask(IPageAsyncTask task)
		{
			if (this._executeTasksAsyncHasCompleted)
			{
				throw new InvalidOperationException(SR.GetString("PageAsyncManager_CannotEnqueue"));
			}
			this._registeredTasks.Enqueue(task);
		}

		// Token: 0x06001AB9 RID: 6841 RVA: 0x00053C44 File Offset: 0x00051E44
		public Task ExecuteTasksAsync(object sender, EventArgs e, CancellationToken cancellationToken, AspNetSynchronizationContextBase syncContext, IRequestCompletedNotifier requestCompletedNotifier)
		{
			PageAsyncTaskManager.<ExecuteTasksAsync>d__3 <ExecuteTasksAsync>d__;
			<ExecuteTasksAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<ExecuteTasksAsync>d__.<>4__this = this;
			<ExecuteTasksAsync>d__.sender = sender;
			<ExecuteTasksAsync>d__.e = e;
			<ExecuteTasksAsync>d__.cancellationToken = cancellationToken;
			<ExecuteTasksAsync>d__.syncContext = syncContext;
			<ExecuteTasksAsync>d__.requestCompletedNotifier = requestCompletedNotifier;
			<ExecuteTasksAsync>d__.<>1__state = -1;
			<ExecuteTasksAsync>d__.<>t__builder.Start<PageAsyncTaskManager.<ExecuteTasksAsync>d__3>(ref <ExecuteTasksAsync>d__);
			return <ExecuteTasksAsync>d__.<>t__builder.Task;
		}

		// Token: 0x04001853 RID: 6227
		private bool _executeTasksAsyncHasCompleted;

		// Token: 0x04001854 RID: 6228
		private readonly Queue<IPageAsyncTask> _registeredTasks = new Queue<IPageAsyncTask>();
	}
}
