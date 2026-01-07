using System;

namespace NLog.Internal
{
	/// <summary>
	/// Interface implemented by layouts and layout renderers.
	/// </summary>
	// Token: 0x02000067 RID: 103
	internal interface IRenderable
	{
		/// <summary>
		/// Renders the the value of layout or layout renderer in the context of the specified log event.
		/// </summary>
		/// <param name="logEvent">The log event.</param>
		/// <returns>String representation of a layout.</returns>
		// Token: 0x0600028E RID: 654
		string Render(LogEventInfo logEvent);
	}
}
