using System;
using System.Text;
using NLog.Config;
using NLog.Layouts;

namespace NLog.LayoutRenderers.Wrappers
{
	/// <summary>
	/// Decodes text "encrypted" with ROT-13.
	/// </summary>
	/// <remarks>
	/// See <a href="http://en.wikipedia.org/wiki/ROT13">http://en.wikipedia.org/wiki/ROT13</a>.
	/// </remarks>
	// Token: 0x020000C3 RID: 195
	public abstract class WrapperLayoutRendererBase : LayoutRenderer
	{
		/// <summary>
		/// Gets or sets the wrapped layout.
		/// </summary>
		/// <docgen category="Transformation Options" order="10" />
		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x0600047A RID: 1146 RVA: 0x0000CE76 File Offset: 0x0000B076
		// (set) Token: 0x0600047B RID: 1147 RVA: 0x0000CE7E File Offset: 0x0000B07E
		[DefaultParameter]
		public Layout Inner { get; set; }

		/// <summary>
		/// Renders the inner message, processes it and appends it to the specified <see cref="T:System.Text.StringBuilder" />.
		/// </summary>
		/// <param name="builder">The <see cref="T:System.Text.StringBuilder" /> to append the rendered data to.</param>
		/// <param name="logEvent">Logging event.</param>
		// Token: 0x0600047C RID: 1148 RVA: 0x0000CE88 File Offset: 0x0000B088
		protected override void Append(StringBuilder builder, LogEventInfo logEvent)
		{
			string text = this.RenderInner(logEvent);
			builder.Append(this.Transform(text));
		}

		/// <summary>
		/// Transforms the output of another layout.
		/// </summary>
		/// <param name="text">Output to be transform.</param>
		/// <returns>Transformed text.</returns>
		// Token: 0x0600047D RID: 1149
		protected abstract string Transform(string text);

		/// <summary>
		/// Renders the inner layout contents.
		/// </summary>
		/// <param name="logEvent">The log event.</param>
		/// <returns>Contents of inner layout.</returns>
		// Token: 0x0600047E RID: 1150 RVA: 0x0000CEAB File Offset: 0x0000B0AB
		protected virtual string RenderInner(LogEventInfo logEvent)
		{
			return this.Inner.Render(logEvent);
		}
	}
}
