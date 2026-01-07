using System;

namespace System.Threading.Tasks
{
	/// <summary>Specifies flags that control optional behavior for the creation and execution of tasks.</summary>
	// Token: 0x02000536 RID: 1334
	[Flags]
	[__DynamicallyInvokable]
	[Serializable]
	public enum TaskCreationOptions
	{
		/// <summary>Specifies that the default behavior should be used.</summary>
		// Token: 0x04001A6C RID: 6764
		[__DynamicallyInvokable]
		None = 0,
		/// <summary>A hint to a <see cref="T:System.Threading.Tasks.TaskScheduler" /> to schedule a task in as fair a manner as possible, meaning that tasks scheduled sooner will be more likely to be run sooner, and tasks scheduled later will be more likely to be run later.</summary>
		// Token: 0x04001A6D RID: 6765
		[__DynamicallyInvokable]
		PreferFairness = 1,
		/// <summary>Specifies that a task will be a long-running, course-grained operation. It provides a hint to the <see cref="T:System.Threading.Tasks.TaskScheduler" /> that oversubscription may be warranted.</summary>
		// Token: 0x04001A6E RID: 6766
		[__DynamicallyInvokable]
		LongRunning = 2,
		/// <summary>Specifies that a task is attached to a parent in the task hierarchy.</summary>
		// Token: 0x04001A6F RID: 6767
		[__DynamicallyInvokable]
		AttachedToParent = 4,
		// Token: 0x04001A70 RID: 6768
		[__DynamicallyInvokable]
		DenyChildAttach = 8,
		// Token: 0x04001A71 RID: 6769
		[__DynamicallyInvokable]
		HideScheduler = 16,
		// Token: 0x04001A72 RID: 6770
		[__DynamicallyInvokable]
		RunContinuationsAsynchronously = 64
	}
}
