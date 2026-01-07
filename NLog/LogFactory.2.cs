using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace NLog
{
	/// <summary>
	/// Specialized LogFactory that can return instances of custom logger types.
	/// </summary>
	/// <typeparam name="T">The type of the logger to be returned. Must inherit from <see cref="T:NLog.Logger" />.</typeparam>
	// Token: 0x020000E1 RID: 225
	public class LogFactory<T> : LogFactory where T : Logger
	{
		/// <summary>
		/// Gets the logger.
		/// </summary>
		/// <param name="name">The logger name.</param>
		/// <returns>An instance of <typeparamref name="T" />.</returns>
		// Token: 0x0600057D RID: 1405 RVA: 0x0000F5F0 File Offset: 0x0000D7F0
		public new T GetLogger(string name)
		{
			return (T)((object)base.GetLogger(name, typeof(T)));
		}

		/// <summary>
		/// Gets the logger named after the currently-being-initialized class.
		/// </summary>
		/// <returns>The logger.</returns>
		/// <remarks>This is a slow-running method. 
		/// Make sure you're not doing this in a loop.</remarks>
		// Token: 0x0600057E RID: 1406 RVA: 0x0000F608 File Offset: 0x0000D808
		[MethodImpl(MethodImplOptions.NoInlining)]
		public new T GetCurrentClassLogger()
		{
			StackFrame stackFrame = new StackFrame(1, false);
			return this.GetLogger(stackFrame.GetMethod().DeclaringType.FullName);
		}
	}
}
