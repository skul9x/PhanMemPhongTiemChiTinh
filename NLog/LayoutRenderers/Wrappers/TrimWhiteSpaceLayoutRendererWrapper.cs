using System;
using System.ComponentModel;
using NLog.Config;

namespace NLog.LayoutRenderers.Wrappers
{
	/// <summary>
	/// Trims the whitespace from the result of another layout renderer.
	/// </summary>
	// Token: 0x020000CC RID: 204
	[AmbientProperty("TrimWhiteSpace")]
	[ThreadAgnostic]
	[LayoutRenderer("trim-whitespace")]
	public sealed class TrimWhiteSpaceLayoutRendererWrapper : WrapperLayoutRendererBase
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.LayoutRenderers.Wrappers.TrimWhiteSpaceLayoutRendererWrapper" /> class.
		/// </summary>
		// Token: 0x060004B6 RID: 1206 RVA: 0x0000D3F2 File Offset: 0x0000B5F2
		public TrimWhiteSpaceLayoutRendererWrapper()
		{
			this.TrimWhiteSpace = true;
		}

		/// <summary>
		/// Gets or sets a value indicating whether lower case conversion should be applied.
		/// </summary>
		/// <value>A value of <c>true</c> if lower case conversion should be applied; otherwise, <c>false</c>.</value>
		/// <docgen category="Transformation Options" order="10" />
		// Token: 0x17000104 RID: 260
		// (get) Token: 0x060004B7 RID: 1207 RVA: 0x0000D401 File Offset: 0x0000B601
		// (set) Token: 0x060004B8 RID: 1208 RVA: 0x0000D409 File Offset: 0x0000B609
		[DefaultValue(true)]
		public bool TrimWhiteSpace { get; set; }

		/// <summary>
		/// Post-processes the rendered message. 
		/// </summary>
		/// <param name="text">The text to be post-processed.</param>
		/// <returns>Trimmed string.</returns>
		// Token: 0x060004B9 RID: 1209 RVA: 0x0000D412 File Offset: 0x0000B612
		protected override string Transform(string text)
		{
			if (!this.TrimWhiteSpace)
			{
				return text;
			}
			return text.Trim();
		}
	}
}
