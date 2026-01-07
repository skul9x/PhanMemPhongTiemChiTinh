using System;
using NLog.Config;

namespace NLog.Internal
{
	/// <summary>
	/// Supports object initialization and termination.
	/// </summary>
	// Token: 0x02000069 RID: 105
	internal interface ISupportsInitialize
	{
		/// <summary>
		/// Initializes this instance.
		/// </summary>
		/// <param name="configuration">The configuration.</param>
		// Token: 0x06000298 RID: 664
		void Initialize(LoggingConfiguration configuration);

		/// <summary>
		/// Closes this instance.
		/// </summary>
		// Token: 0x06000299 RID: 665
		void Close();
	}
}
