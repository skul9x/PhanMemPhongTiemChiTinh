using System;

namespace System.Threading.Tasks
{
	/// <summary>Specifies the behavior for a task that is created by using the <see cref="T:System.Threading.Tasks.Task.ContinueWith" /> or <see cref="T:System.Threading.Tasks.Task`1.ContinueWith" /> method.</summary>
	// Token: 0x02000538 RID: 1336
	[Flags]
	[__DynamicallyInvokable]
	[Serializable]
	public enum TaskContinuationOptions
	{
		/// <summary>Default = "Continue on any, no task options, run asynchronously" Specifies that the default behavior should be used. Continuations, by default, will be scheduled when the antecedent task completes, regardless of the task's final <see cref="T:System.Threading.Tasks.TaskStatus" />.</summary>
		// Token: 0x04001A7E RID: 6782
		[__DynamicallyInvokable]
		None = 0,
		/// <summary>A hint to a <see cref="T:System.Threading.Tasks.TaskScheduler" /> to schedule a task in as fair a manner as possible, meaning that tasks scheduled sooner will be more likely to be run sooner, and tasks scheduled later will be more likely to be run later.</summary>
		// Token: 0x04001A7F RID: 6783
		[__DynamicallyInvokable]
		PreferFairness = 1,
		/// <summary>Specifies that a task will be a long-running, course-grained operation. It provides a hint to the <see cref="T:System.Threading.Tasks.TaskScheduler" /> that oversubscription may be warranted.</summary>
		// Token: 0x04001A80 RID: 6784
		[__DynamicallyInvokable]
		LongRunning = 2,
		/// <summary>Specifies that a task is attached to a parent in the task hierarchy.</summary>
		// Token: 0x04001A81 RID: 6785
		[__DynamicallyInvokable]
		AttachedToParent = 4,
		// Token: 0x04001A82 RID: 6786
		[__DynamicallyInvokable]
		DenyChildAttach = 8,
		// Token: 0x04001A83 RID: 6787
		[__DynamicallyInvokable]
		HideScheduler = 16,
		// Token: 0x04001A84 RID: 6788
		[__DynamicallyInvokable]
		LazyCancellation = 32,
		// Token: 0x04001A85 RID: 6789
		[__DynamicallyInvokable]
		RunContinuationsAsynchronously = 64,
		/// <summary>Specifies that the continuation task should not be scheduled if its antecedent ran to completion. This option is not valid for multi-task continuations.</summary>
		// Token: 0x04001A86 RID: 6790
		[__DynamicallyInvokable]
		NotOnRanToCompletion = 65536,
		/// <summary>Specifies that the continuation task should not be scheduled if its antecedent threw an unhandled exception. This option is not valid for multi-task continuations.</summary>
		// Token: 0x04001A87 RID: 6791
		[__DynamicallyInvokable]
		NotOnFaulted = 131072,
		/// <summary>Specifies that the continuation task should not be scheduled if its antecedent was canceled. This option is not valid for multi-task continuations.</summary>
		// Token: 0x04001A88 RID: 6792
		[__DynamicallyInvokable]
		NotOnCanceled = 262144,
		/// <summary>Specifies that the continuation task should be scheduled only if its antecedent ran to completion. This option is not valid for multi-task continuations.</summary>
		// Token: 0x04001A89 RID: 6793
		[__DynamicallyInvokable]
		OnlyOnRanToCompletion = 393216,
		/// <summary>Specifies that the continuation task should be scheduled only if its antecedent threw an unhandled exception. This option is not valid for multi-task continuations.</summary>
		// Token: 0x04001A8A RID: 6794
		[__DynamicallyInvokable]
		OnlyOnFaulted = 327680,
		/// <summary>Specifies that the continuation task should be scheduled only if its antecedent was canceled.  This option is not valid for multi-task continuations.</summary>
		// Token: 0x04001A8B RID: 6795
		[__DynamicallyInvokable]
		OnlyOnCanceled = 196608,
		/// <summary>Specifies that the continuation task should be executed synchronously. With this option specified, the continuation will be run on the same thread that causes the antecedent task to transition into its final state. If the antecedent is already complete when the continuation is created, the continuation will run on the thread creating the continuation. Only very short-running continuations should be executed synchronously.</summary>
		// Token: 0x04001A8C RID: 6796
		[__DynamicallyInvokable]
		ExecuteSynchronously = 524288
	}
}
