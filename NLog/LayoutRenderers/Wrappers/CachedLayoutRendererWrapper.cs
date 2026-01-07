using System;
using System.ComponentModel;
using NLog.Config;

namespace NLog.LayoutRenderers.Wrappers
{
	/// <summary>
	/// Applies caching to another layout output.
	/// </summary>
	/// <remarks>
	/// The value of the inner layout will be rendered only once and reused subsequently.
	/// </remarks>
	// Token: 0x020000C4 RID: 196
	[AmbientProperty("Cached")]
	[ThreadAgnostic]
	[LayoutRenderer("cached")]
	public sealed class CachedLayoutRendererWrapper : WrapperLayoutRendererBase
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.LayoutRenderers.Wrappers.CachedLayoutRendererWrapper" /> class.
		/// </summary>
		// Token: 0x06000480 RID: 1152 RVA: 0x0000CEC1 File Offset: 0x0000B0C1
		public CachedLayoutRendererWrapper()
		{
			this.Cached = true;
		}

		/// <summary>
		/// Gets or sets a value indicating whether this <see cref="T:NLog.LayoutRenderers.Wrappers.CachedLayoutRendererWrapper" /> is enabled.
		/// </summary>
		/// <docgen category="Caching Options" order="10" />
		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x06000481 RID: 1153 RVA: 0x0000CED0 File Offset: 0x0000B0D0
		// (set) Token: 0x06000482 RID: 1154 RVA: 0x0000CED8 File Offset: 0x0000B0D8
		[DefaultValue(true)]
		public bool Cached { get; set; }

		/// <summary>
		/// Initializes the layout renderer.
		/// </summary>
		// Token: 0x06000483 RID: 1155 RVA: 0x0000CEE1 File Offset: 0x0000B0E1
		protected override void InitializeLayoutRenderer()
		{
			base.InitializeLayoutRenderer();
			this.cachedValue = null;
		}

		/// <summary>
		/// Closes the layout renderer.
		/// </summary>
		// Token: 0x06000484 RID: 1156 RVA: 0x0000CEF0 File Offset: 0x0000B0F0
		protected override void CloseLayoutRenderer()
		{
			base.CloseLayoutRenderer();
			this.cachedValue = null;
		}

		/// <summary>
		/// Transforms the output of another layout.
		/// </summary>
		/// <param name="text">Output to be transform.</param>
		/// <returns>Transformed text.</returns>
		// Token: 0x06000485 RID: 1157 RVA: 0x0000CEFF File Offset: 0x0000B0FF
		protected override string Transform(string text)
		{
			return text;
		}

		/// <summary>
		/// Renders the inner layout contents.
		/// </summary>
		/// <param name="logEvent">The log event.</param>
		/// <returns>Contents of inner layout.</returns>
		// Token: 0x06000486 RID: 1158 RVA: 0x0000CF02 File Offset: 0x0000B102
		protected override string RenderInner(LogEventInfo logEvent)
		{
			if (this.Cached)
			{
				if (this.cachedValue == null)
				{
					this.cachedValue = base.RenderInner(logEvent);
				}
				return this.cachedValue;
			}
			return base.RenderInner(logEvent);
		}

		// Token: 0x04000199 RID: 409
		private string cachedValue;
	}
}
