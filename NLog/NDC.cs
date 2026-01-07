using System;

namespace NLog
{
	/// <summary>
	/// Nested Diagnostics Context - for log4net compatibility.
	/// </summary>
	// Token: 0x020000F1 RID: 241
	[Obsolete("Use NestedDiagnosticsContext")]
	public static class NDC
	{
		/// <summary>
		/// Gets the top NDC message but doesn't remove it.
		/// </summary>
		/// <returns>The top message. .</returns>
		// Token: 0x1700014C RID: 332
		// (get) Token: 0x0600074C RID: 1868 RVA: 0x0001414E File Offset: 0x0001234E
		public static string TopMessage
		{
			get
			{
				return NestedDiagnosticsContext.TopMessage;
			}
		}

		/// <summary>
		/// Pushes the specified text on current thread NDC.
		/// </summary>
		/// <param name="text">The text to be pushed.</param>
		/// <returns>An instance of the object that implements IDisposable that returns the stack to the previous level when IDisposable.Dispose() is called. To be used with C# using() statement.</returns>
		// Token: 0x0600074D RID: 1869 RVA: 0x00014155 File Offset: 0x00012355
		public static IDisposable Push(string text)
		{
			return NestedDiagnosticsContext.Push(text);
		}

		/// <summary>
		/// Pops the top message off the NDC stack.
		/// </summary>
		/// <returns>The top message which is no longer on the stack.</returns>
		// Token: 0x0600074E RID: 1870 RVA: 0x0001415D File Offset: 0x0001235D
		public static string Pop()
		{
			return NestedDiagnosticsContext.Pop();
		}

		/// <summary>
		/// Clears current thread NDC stack.
		/// </summary>
		// Token: 0x0600074F RID: 1871 RVA: 0x00014164 File Offset: 0x00012364
		public static void Clear()
		{
			NestedDiagnosticsContext.Clear();
		}

		/// <summary>
		/// Gets all messages on the stack.
		/// </summary>
		/// <returns>Array of strings on the stack.</returns>
		// Token: 0x06000750 RID: 1872 RVA: 0x0001416B File Offset: 0x0001236B
		public static string[] GetAllMessages()
		{
			return NestedDiagnosticsContext.GetAllMessages();
		}
	}
}
