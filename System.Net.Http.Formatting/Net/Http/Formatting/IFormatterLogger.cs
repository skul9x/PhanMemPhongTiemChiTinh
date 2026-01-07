using System;

namespace System.Net.Http.Formatting
{
	/// <summary>Specifies a callback interface that a formatter can use to log errors while reading.</summary>
	// Token: 0x02000027 RID: 39
	public interface IFormatterLogger
	{
		/// <summary>Logs an error.</summary>
		/// <param name="errorPath">The path to the member for which the error is being logged.</param>
		/// <param name="errorMessage">The error message to be logged.</param>
		// Token: 0x060000FE RID: 254
		void LogError(string errorPath, string errorMessage);

		/// <summary>Logs an error.</summary>
		/// <param name="errorPath">The path to the member for which the error is being logged.</param>
		/// <param name="exception">The error message.</param>
		// Token: 0x060000FF RID: 255
		void LogError(string errorPath, Exception exception);
	}
}
