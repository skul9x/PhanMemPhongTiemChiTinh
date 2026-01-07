using System;
using NLog.Config;

namespace NLog.LayoutRenderers.Wrappers
{
	/// <summary>
	/// Only outputs the inner layout when exception has been defined for log message.
	/// </summary>
	// Token: 0x020000C8 RID: 200
	[ThreadAgnostic]
	[LayoutRenderer("onexception")]
	public sealed class OnExceptionLayoutRendererWrapper : WrapperLayoutRendererBase
	{
		/// <summary>
		/// Transforms the output of another layout.
		/// </summary>
		/// <param name="text">Output to be transform.</param>
		/// <returns>Transformed text.</returns>
		// Token: 0x06000498 RID: 1176 RVA: 0x0000D18F File Offset: 0x0000B38F
		protected override string Transform(string text)
		{
			return text;
		}

		/// <summary>
		/// Renders the inner layout contents.
		/// </summary>
		/// <param name="logEvent">The log event.</param>
		/// <returns>
		/// Contents of inner layout.
		/// </returns>
		// Token: 0x06000499 RID: 1177 RVA: 0x0000D192 File Offset: 0x0000B392
		protected override string RenderInner(LogEventInfo logEvent)
		{
			if (logEvent.Exception != null)
			{
				return base.RenderInner(logEvent);
			}
			return string.Empty;
		}
	}
}
