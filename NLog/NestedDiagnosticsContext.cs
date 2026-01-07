using System;
using System.Collections.Generic;
using NLog.Internal;

namespace NLog
{
	/// <summary>
	/// Nested Diagnostics Context - a thread-local structure that keeps a stack
	/// of strings and provides methods to output them in layouts
	/// Mostly for compatibility with log4net.
	/// </summary>
	// Token: 0x020000F2 RID: 242
	public static class NestedDiagnosticsContext
	{
		/// <summary>
		/// Gets the top NDC message but doesn't remove it.
		/// </summary>
		/// <returns>The top message. .</returns>
		// Token: 0x1700014D RID: 333
		// (get) Token: 0x06000751 RID: 1873 RVA: 0x00014174 File Offset: 0x00012374
		public static string TopMessage
		{
			get
			{
				Stack<string> threadStack = NestedDiagnosticsContext.ThreadStack;
				if (threadStack.Count > 0)
				{
					return threadStack.Peek();
				}
				return string.Empty;
			}
		}

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x06000752 RID: 1874 RVA: 0x0001419C File Offset: 0x0001239C
		private static Stack<string> ThreadStack
		{
			get
			{
				return ThreadLocalStorageHelper.GetDataForSlot<Stack<string>>(NestedDiagnosticsContext.dataSlot);
			}
		}

		/// <summary>
		/// Pushes the specified text on current thread NDC.
		/// </summary>
		/// <param name="text">The text to be pushed.</param>
		/// <returns>An instance of the object that implements IDisposable that returns the stack to the previous level when IDisposable.Dispose() is called. To be used with C# using() statement.</returns>
		// Token: 0x06000753 RID: 1875 RVA: 0x000141A8 File Offset: 0x000123A8
		public static IDisposable Push(string text)
		{
			Stack<string> threadStack = NestedDiagnosticsContext.ThreadStack;
			int count = threadStack.Count;
			threadStack.Push(text);
			return new NestedDiagnosticsContext.StackPopper(threadStack, count);
		}

		/// <summary>
		/// Pops the top message off the NDC stack.
		/// </summary>
		/// <returns>The top message which is no longer on the stack.</returns>
		// Token: 0x06000754 RID: 1876 RVA: 0x000141D0 File Offset: 0x000123D0
		public static string Pop()
		{
			Stack<string> threadStack = NestedDiagnosticsContext.ThreadStack;
			if (threadStack.Count > 0)
			{
				return threadStack.Pop();
			}
			return string.Empty;
		}

		/// <summary>
		/// Clears current thread NDC stack.
		/// </summary>
		// Token: 0x06000755 RID: 1877 RVA: 0x000141F8 File Offset: 0x000123F8
		public static void Clear()
		{
			NestedDiagnosticsContext.ThreadStack.Clear();
		}

		/// <summary>
		/// Gets all messages on the stack.
		/// </summary>
		/// <returns>Array of strings on the stack.</returns>
		// Token: 0x06000756 RID: 1878 RVA: 0x00014204 File Offset: 0x00012404
		public static string[] GetAllMessages()
		{
			return NestedDiagnosticsContext.ThreadStack.ToArray();
		}

		// Token: 0x0400021D RID: 541
		private static readonly object dataSlot = ThreadLocalStorageHelper.AllocateDataSlot();

		/// <summary>
		/// Resets the stack to the original count during <see cref="M:System.IDisposable.Dispose" />.
		/// </summary>
		// Token: 0x020000F3 RID: 243
		private class StackPopper : IDisposable
		{
			/// <summary>
			/// Initializes a new instance of the <see cref="T:NLog.NestedDiagnosticsContext.StackPopper" /> class.
			/// </summary>
			/// <param name="stack">The stack.</param>
			/// <param name="previousCount">The previous count.</param>
			// Token: 0x06000758 RID: 1880 RVA: 0x0001421C File Offset: 0x0001241C
			public StackPopper(Stack<string> stack, int previousCount)
			{
				this.stack = stack;
				this.previousCount = previousCount;
			}

			/// <summary>
			/// Reverts the stack to original item count.
			/// </summary>
			// Token: 0x06000759 RID: 1881 RVA: 0x00014232 File Offset: 0x00012432
			void IDisposable.Dispose()
			{
				while (this.stack.Count > this.previousCount)
				{
					this.stack.Pop();
				}
			}

			// Token: 0x0400021E RID: 542
			private Stack<string> stack;

			// Token: 0x0400021F RID: 543
			private int previousCount;
		}
	}
}
