using System;
using NLog.Config;
using NLog.Layouts;

namespace NLog.LayoutRenderers.Wrappers
{
	/// <summary>
	/// Outputs alternative layout when the inner layout produces empty result.
	/// </summary>
	// Token: 0x020000CF RID: 207
	[ThreadAgnostic]
	[LayoutRenderer("whenEmpty")]
	[AmbientProperty("WhenEmpty")]
	public sealed class WhenEmptyLayoutRendererWrapper : WrapperLayoutRendererBase
	{
		/// <summary>
		/// Gets or sets the layout to be rendered when original layout produced empty result.
		/// </summary>
		/// <docgen category="Transformation Options" order="10" />
		// Token: 0x17000108 RID: 264
		// (get) Token: 0x060004C4 RID: 1220 RVA: 0x0000D4A6 File Offset: 0x0000B6A6
		// (set) Token: 0x060004C5 RID: 1221 RVA: 0x0000D4AE File Offset: 0x0000B6AE
		[RequiredParameter]
		public Layout WhenEmpty { get; set; }

		/// <summary>
		/// Transforms the output of another layout.
		/// </summary>
		/// <param name="text">Output to be transform.</param>
		/// <returns>Transformed text.</returns>
		// Token: 0x060004C6 RID: 1222 RVA: 0x0000D4B7 File Offset: 0x0000B6B7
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
		// Token: 0x060004C7 RID: 1223 RVA: 0x0000D4BC File Offset: 0x0000B6BC
		protected override string RenderInner(LogEventInfo logEvent)
		{
			string text = base.RenderInner(logEvent);
			if (!string.IsNullOrEmpty(text))
			{
				return text;
			}
			return this.WhenEmpty.Render(logEvent);
		}
	}
}
