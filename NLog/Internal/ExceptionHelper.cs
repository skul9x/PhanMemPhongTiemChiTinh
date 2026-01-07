using System;
using System.Threading;

namespace NLog.Internal
{
	/// <summary>
	/// Helper class for dealing with exceptions.
	/// </summary>
	// Token: 0x02000058 RID: 88
	internal static class ExceptionHelper
	{
		/// <summary>
		/// Determines whether the exception must be rethrown.
		/// </summary>
		/// <param name="exception">The exception.</param>
		/// <returns>True if the exception must be rethrown, false otherwise.</returns>
		// Token: 0x06000242 RID: 578 RVA: 0x00007FD0 File Offset: 0x000061D0
		public static bool MustBeRethrown(this Exception exception)
		{
			return exception is StackOverflowException || exception is ThreadAbortException || exception is OutOfMemoryException;
		}
	}
}
