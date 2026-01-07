using System;
using System.ComponentModel;
using System.Globalization;
using NLog.Config;

namespace NLog.LayoutRenderers.Wrappers
{
	/// <summary>
	/// Converts the result of another layout output to lower case.
	/// </summary>
	// Token: 0x020000C7 RID: 199
	[LayoutRenderer("lowercase")]
	[AmbientProperty("Lowercase")]
	[ThreadAgnostic]
	public sealed class LowercaseLayoutRendererWrapper : WrapperLayoutRendererBase
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.LayoutRenderers.Wrappers.LowercaseLayoutRendererWrapper" /> class.
		/// </summary>
		// Token: 0x06000492 RID: 1170 RVA: 0x0000D13B File Offset: 0x0000B33B
		public LowercaseLayoutRendererWrapper()
		{
			this.Culture = CultureInfo.InvariantCulture;
			this.Lowercase = true;
		}

		/// <summary>
		/// Gets or sets a value indicating whether lower case conversion should be applied.
		/// </summary>
		/// <value>A value of <c>true</c> if lower case conversion should be applied; otherwise, <c>false</c>.</value>
		/// <docgen category="Transformation Options" order="10" />
		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x06000493 RID: 1171 RVA: 0x0000D155 File Offset: 0x0000B355
		// (set) Token: 0x06000494 RID: 1172 RVA: 0x0000D15D File Offset: 0x0000B35D
		[DefaultValue(true)]
		public bool Lowercase { get; set; }

		/// <summary>
		/// Gets or sets the culture used for rendering. 
		/// </summary>
		/// <docgen category="Transformation Options" order="10" />
		// Token: 0x170000FA RID: 250
		// (get) Token: 0x06000495 RID: 1173 RVA: 0x0000D166 File Offset: 0x0000B366
		// (set) Token: 0x06000496 RID: 1174 RVA: 0x0000D16E File Offset: 0x0000B36E
		public CultureInfo Culture { get; set; }

		/// <summary>
		/// Post-processes the rendered message. 
		/// </summary>
		/// <param name="text">The text to be post-processed.</param>
		/// <returns>Padded and trimmed string.</returns>
		// Token: 0x06000497 RID: 1175 RVA: 0x0000D177 File Offset: 0x0000B377
		protected override string Transform(string text)
		{
			if (!this.Lowercase)
			{
				return text;
			}
			return text.ToLower(this.Culture);
		}
	}
}
