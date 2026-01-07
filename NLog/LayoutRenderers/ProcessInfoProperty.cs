using System;

namespace NLog.LayoutRenderers
{
	/// <summary>
	/// Property of System.Diagnostics.Process to retrieve.
	/// </summary>
	// Token: 0x020000B4 RID: 180
	public enum ProcessInfoProperty
	{
		/// <summary>
		/// Base Priority.
		/// </summary>
		// Token: 0x04000152 RID: 338
		BasePriority,
		/// <summary>
		/// Exit Code.
		/// </summary>
		// Token: 0x04000153 RID: 339
		ExitCode,
		/// <summary>
		/// Exit Time.
		/// </summary>
		// Token: 0x04000154 RID: 340
		ExitTime,
		/// <summary>
		/// Process Handle.
		/// </summary>
		// Token: 0x04000155 RID: 341
		Handle,
		/// <summary>
		/// Handle Count.
		/// </summary>
		// Token: 0x04000156 RID: 342
		HandleCount,
		/// <summary>
		/// Whether process has exited.
		/// </summary>
		// Token: 0x04000157 RID: 343
		HasExited,
		/// <summary>
		/// Process ID.
		/// </summary>
		// Token: 0x04000158 RID: 344
		Id,
		/// <summary>
		/// Machine name.
		/// </summary>
		// Token: 0x04000159 RID: 345
		MachineName,
		/// <summary>
		/// Handle of the main window.
		/// </summary>
		// Token: 0x0400015A RID: 346
		MainWindowHandle,
		/// <summary>
		/// Title of the main window.
		/// </summary>
		// Token: 0x0400015B RID: 347
		MainWindowTitle,
		/// <summary>
		/// Maximum Working Set.
		/// </summary>
		// Token: 0x0400015C RID: 348
		MaxWorkingSet,
		/// <summary>
		/// Minimum Working Set.
		/// </summary>
		// Token: 0x0400015D RID: 349
		MinWorkingSet,
		/// <summary>
		/// Non-paged System Memory Size.
		/// </summary>
		// Token: 0x0400015E RID: 350
		NonPagedSystemMemorySize,
		/// <summary>
		/// Non-paged System Memory Size (64-bit).
		/// </summary>
		// Token: 0x0400015F RID: 351
		NonPagedSystemMemorySize64,
		/// <summary>
		/// Paged Memory Size.
		/// </summary>
		// Token: 0x04000160 RID: 352
		PagedMemorySize,
		/// <summary>
		/// Paged Memory Size (64-bit)..
		/// </summary>
		// Token: 0x04000161 RID: 353
		PagedMemorySize64,
		/// <summary>
		/// Paged System Memory Size.
		/// </summary>
		// Token: 0x04000162 RID: 354
		PagedSystemMemorySize,
		/// <summary>
		/// Paged System Memory Size (64-bit).
		/// </summary>
		// Token: 0x04000163 RID: 355
		PagedSystemMemorySize64,
		/// <summary>
		/// Peak Paged Memory Size.
		/// </summary>
		// Token: 0x04000164 RID: 356
		PeakPagedMemorySize,
		/// <summary>
		/// Peak Paged Memory Size (64-bit).
		/// </summary>
		// Token: 0x04000165 RID: 357
		PeakPagedMemorySize64,
		/// <summary>
		/// Peak Vitual Memory Size.
		/// </summary>
		// Token: 0x04000166 RID: 358
		PeakVirtualMemorySize,
		/// <summary>
		/// Peak Virtual Memory Size (64-bit)..
		/// </summary>
		// Token: 0x04000167 RID: 359
		PeakVirtualMemorySize64,
		/// <summary>
		/// Peak Working Set Size.
		/// </summary>
		// Token: 0x04000168 RID: 360
		PeakWorkingSet,
		/// <summary>
		/// Peak Working Set Size (64-bit).
		/// </summary>
		// Token: 0x04000169 RID: 361
		PeakWorkingSet64,
		/// <summary>
		/// Whether priority boost is enabled.
		/// </summary>
		// Token: 0x0400016A RID: 362
		PriorityBoostEnabled,
		/// <summary>
		/// Priority Class.
		/// </summary>
		// Token: 0x0400016B RID: 363
		PriorityClass,
		/// <summary>
		/// Private Memory Size.
		/// </summary>
		// Token: 0x0400016C RID: 364
		PrivateMemorySize,
		/// <summary>
		/// Private Memory Size (64-bit).
		/// </summary>
		// Token: 0x0400016D RID: 365
		PrivateMemorySize64,
		/// <summary>
		/// Privileged Processor Time.
		/// </summary>
		// Token: 0x0400016E RID: 366
		PrivilegedProcessorTime,
		/// <summary>
		/// Process Name.
		/// </summary>
		// Token: 0x0400016F RID: 367
		ProcessName,
		/// <summary>
		/// Whether process is responding.
		/// </summary>
		// Token: 0x04000170 RID: 368
		Responding,
		/// <summary>
		/// Session ID.
		/// </summary>
		// Token: 0x04000171 RID: 369
		SessionId,
		/// <summary>
		/// Process Start Time.
		/// </summary>
		// Token: 0x04000172 RID: 370
		StartTime,
		/// <summary>
		/// Total Processor Time.
		/// </summary>
		// Token: 0x04000173 RID: 371
		TotalProcessorTime,
		/// <summary>
		/// User Processor Time.
		/// </summary>
		// Token: 0x04000174 RID: 372
		UserProcessorTime,
		/// <summary>
		/// Virtual Memory Size.
		/// </summary>
		// Token: 0x04000175 RID: 373
		VirtualMemorySize,
		/// <summary>
		/// Virtual Memory Size (64-bit).
		/// </summary>
		// Token: 0x04000176 RID: 374
		VirtualMemorySize64,
		/// <summary>
		/// Working Set Size.
		/// </summary>
		// Token: 0x04000177 RID: 375
		WorkingSet,
		/// <summary>
		/// Working Set Size (64-bit).
		/// </summary>
		// Token: 0x04000178 RID: 376
		WorkingSet64
	}
}
