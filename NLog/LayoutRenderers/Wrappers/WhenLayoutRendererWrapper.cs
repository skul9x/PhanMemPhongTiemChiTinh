using System;
using NLog.Conditions;
using NLog.Config;

namespace NLog.LayoutRenderers.Wrappers
{
	/// <summary>
	/// Only outputs the inner layout when the specified condition has been met.
	/// </summary>
	// Token: 0x020000D0 RID: 208
	[ThreadAgnostic]
	[AmbientProperty("When")]
	[LayoutRenderer("when")]
	public sealed class WhenLayoutRendererWrapper : WrapperLayoutRendererBase
	{
		/// <summary>
		/// Gets or sets the condition that must be met for the inner layout to be printed.
		/// </summary>
		/// <docgen category="Transformation Options" order="10" />
		// Token: 0x17000109 RID: 265
		// (get) Token: 0x060004C9 RID: 1225 RVA: 0x0000D4EF File Offset: 0x0000B6EF
		// (set) Token: 0x060004CA RID: 1226 RVA: 0x0000D4F7 File Offset: 0x0000B6F7
		[RequiredParameter]
		public ConditionExpression When { get; set; }

		/// <summary>
		/// Transforms the output of another layout.
		/// </summary>
		/// <param name="text">Output to be transform.</param>
		/// <returns>Transformed text.</returns>
		// Token: 0x060004CB RID: 1227 RVA: 0x0000D500 File Offset: 0x0000B700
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
		// Token: 0x060004CC RID: 1228 RVA: 0x0000D504 File Offset: 0x0000B704
		protected override string RenderInner(LogEventInfo logEvent)
		{
			if (true.Equals(this.When.Evaluate(logEvent)))
			{
				return base.RenderInner(logEvent);
			}
			return string.Empty;
		}
	}
}
