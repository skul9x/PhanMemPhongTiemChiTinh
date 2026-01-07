using System;
using System.ServiceModel;

namespace NLog.LogReceiverService
{
	/// <summary>
	/// Service contract for Log Receiver server.
	/// </summary>
	// Token: 0x020000E8 RID: 232
	[ServiceContract(Namespace = "http://nlog-project.org/ws/")]
	public interface ILogReceiverServer
	{
		/// <summary>
		/// Processes the log messages.
		/// </summary>
		/// <param name="events">The events.</param>
		// Token: 0x06000701 RID: 1793
		[OperationContract]
		void ProcessLogMessages(NLogEvents events);
	}
}
