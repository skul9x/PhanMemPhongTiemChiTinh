using System;
using NLog.Config;
using NLog.Internal;

namespace NLog.LayoutRenderers.Wrappers
{
	/// <summary>
	/// Encodes the result of another layout output for use with URLs.
	/// </summary>
	// Token: 0x020000CE RID: 206
	[ThreadAgnostic]
	[LayoutRenderer("url-encode")]
	public sealed class UrlEncodeLayoutRendererWrapper : WrapperLayoutRendererBase
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.LayoutRenderers.Wrappers.UrlEncodeLayoutRendererWrapper" /> class.
		/// </summary>
		// Token: 0x060004C0 RID: 1216 RVA: 0x0000D478 File Offset: 0x0000B678
		public UrlEncodeLayoutRendererWrapper()
		{
			this.SpaceAsPlus = true;
		}

		/// <summary>
		/// Gets or sets a value indicating whether spaces should be translated to '+' or '%20'.
		/// </summary>
		/// <value>A value of <c>true</c> if space should be translated to '+'; otherwise, <c>false</c>.</value>
		/// <docgen category="Transformation Options" order="10" />
		// Token: 0x17000107 RID: 263
		// (get) Token: 0x060004C1 RID: 1217 RVA: 0x0000D487 File Offset: 0x0000B687
		// (set) Token: 0x060004C2 RID: 1218 RVA: 0x0000D48F File Offset: 0x0000B68F
		public bool SpaceAsPlus { get; set; }

		/// <summary>
		/// Transforms the output of another layout.
		/// </summary>
		/// <param name="text">Output to be transform.</param>
		/// <returns>Transformed text.</returns>
		// Token: 0x060004C3 RID: 1219 RVA: 0x0000D498 File Offset: 0x0000B698
		protected override string Transform(string text)
		{
			return UrlHelper.UrlEncode(text, this.SpaceAsPlus);
		}
	}
}
