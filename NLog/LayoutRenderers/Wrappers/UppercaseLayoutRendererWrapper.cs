using System;
using System.ComponentModel;
using System.Globalization;
using NLog.Config;

namespace NLog.LayoutRenderers.Wrappers
{
	/// <summary>
	/// Converts the result of another layout output to upper case.
	/// </summary>
	// Token: 0x020000CD RID: 205
	[LayoutRenderer("uppercase")]
	[ThreadAgnostic]
	[AmbientProperty("Uppercase")]
	public sealed class UppercaseLayoutRendererWrapper : WrapperLayoutRendererBase
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.LayoutRenderers.Wrappers.UppercaseLayoutRendererWrapper" /> class.
		/// </summary>
		// Token: 0x060004BA RID: 1210 RVA: 0x0000D424 File Offset: 0x0000B624
		public UppercaseLayoutRendererWrapper()
		{
			this.Culture = CultureInfo.InvariantCulture;
			this.Uppercase = true;
		}

		/// <summary>
		/// Gets or sets a value indicating whether upper case conversion should be applied.
		/// </summary>
		/// <value>A value of <c>true</c> if upper case conversion should be applied otherwise, <c>false</c>.</value>
		/// <docgen category="Transformation Options" order="10" />
		// Token: 0x17000105 RID: 261
		// (get) Token: 0x060004BB RID: 1211 RVA: 0x0000D43E File Offset: 0x0000B63E
		// (set) Token: 0x060004BC RID: 1212 RVA: 0x0000D446 File Offset: 0x0000B646
		[DefaultValue(true)]
		public bool Uppercase { get; set; }

		/// <summary>
		/// Gets or sets the culture used for rendering. 
		/// </summary>
		/// <docgen category="Transformation Options" order="10" />
		// Token: 0x17000106 RID: 262
		// (get) Token: 0x060004BD RID: 1213 RVA: 0x0000D44F File Offset: 0x0000B64F
		// (set) Token: 0x060004BE RID: 1214 RVA: 0x0000D457 File Offset: 0x0000B657
		public CultureInfo Culture { get; set; }

		/// <summary>
		/// Post-processes the rendered message. 
		/// </summary>
		/// <param name="text">The text to be post-processed.</param>
		/// <returns>Padded and trimmed string.</returns>
		// Token: 0x060004BF RID: 1215 RVA: 0x0000D460 File Offset: 0x0000B660
		protected override string Transform(string text)
		{
			if (!this.Uppercase)
			{
				return text;
			}
			return text.ToUpper(this.Culture);
		}
	}
}
