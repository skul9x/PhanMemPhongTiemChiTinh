using System;
using NLog.LayoutRenderers;

namespace NLog.Layouts
{
	/// <summary>
	/// A specialized layout that renders Log4j-compatible XML events.
	/// </summary>
	/// <remarks>
	/// This layout is not meant to be used explicitly. Instead you can use ${log4jxmlevent} layout renderer.
	/// </remarks>
	// Token: 0x020000DB RID: 219
	[Layout("Log4JXmlEventLayout")]
	public class Log4JXmlEventLayout : Layout
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Layouts.Log4JXmlEventLayout" /> class.
		/// </summary>
		// Token: 0x0600050E RID: 1294 RVA: 0x0000E16A File Offset: 0x0000C36A
		public Log4JXmlEventLayout()
		{
			this.Renderer = new Log4JXmlEventLayoutRenderer();
		}

		/// <summary>
		/// Gets the <see cref="T:NLog.LayoutRenderers.Log4JXmlEventLayoutRenderer" /> instance that renders log events.
		/// </summary>
		// Token: 0x17000118 RID: 280
		// (get) Token: 0x0600050F RID: 1295 RVA: 0x0000E17D File Offset: 0x0000C37D
		// (set) Token: 0x06000510 RID: 1296 RVA: 0x0000E185 File Offset: 0x0000C385
		public Log4JXmlEventLayoutRenderer Renderer { get; private set; }

		/// <summary>
		/// Renders the layout for the specified logging event by invoking layout renderers.
		/// </summary>
		/// <param name="logEvent">The logging event.</param>
		/// <returns>The rendered layout.</returns>
		// Token: 0x06000511 RID: 1297 RVA: 0x0000E190 File Offset: 0x0000C390
		protected override string GetFormattedMessage(LogEventInfo logEvent)
		{
			string result;
			if (logEvent.TryGetCachedLayoutValue(this, out result))
			{
				return result;
			}
			return logEvent.AddCachedLayoutValue(this, this.Renderer.Render(logEvent));
		}
	}
}
