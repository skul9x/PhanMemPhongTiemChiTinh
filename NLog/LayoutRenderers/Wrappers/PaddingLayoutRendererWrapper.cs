using System;
using System.ComponentModel;
using NLog.Config;

namespace NLog.LayoutRenderers.Wrappers
{
	/// <summary>
	/// Applies padding to another layout output.
	/// </summary>
	// Token: 0x020000C9 RID: 201
	[ThreadAgnostic]
	[LayoutRenderer("pad")]
	[AmbientProperty("PadCharacter")]
	[AmbientProperty("FixedLength")]
	[AmbientProperty("Padding")]
	public sealed class PaddingLayoutRendererWrapper : WrapperLayoutRendererBase
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.LayoutRenderers.Wrappers.PaddingLayoutRendererWrapper" /> class.
		/// </summary>
		// Token: 0x0600049B RID: 1179 RVA: 0x0000D1B1 File Offset: 0x0000B3B1
		public PaddingLayoutRendererWrapper()
		{
			this.PadCharacter = ' ';
		}

		/// <summary>
		/// Gets or sets the number of characters to pad the output to. 
		/// </summary>
		/// <remarks>
		/// Positive padding values cause left padding, negative values 
		/// cause right padding to the desired width.
		/// </remarks>
		/// <docgen category="Transformation Options" order="10" />
		// Token: 0x170000FB RID: 251
		// (get) Token: 0x0600049C RID: 1180 RVA: 0x0000D1C1 File Offset: 0x0000B3C1
		// (set) Token: 0x0600049D RID: 1181 RVA: 0x0000D1C9 File Offset: 0x0000B3C9
		public int Padding { get; set; }

		/// <summary>
		/// Gets or sets the padding character.
		/// </summary>
		/// <docgen category="Transformation Options" order="10" />
		// Token: 0x170000FC RID: 252
		// (get) Token: 0x0600049E RID: 1182 RVA: 0x0000D1D2 File Offset: 0x0000B3D2
		// (set) Token: 0x0600049F RID: 1183 RVA: 0x0000D1DA File Offset: 0x0000B3DA
		[DefaultValue(' ')]
		public char PadCharacter { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether to trim the 
		/// rendered text to the absolute value of the padding length.
		/// </summary>
		/// <docgen category="Transformation Options" order="10" />
		// Token: 0x170000FD RID: 253
		// (get) Token: 0x060004A0 RID: 1184 RVA: 0x0000D1E3 File Offset: 0x0000B3E3
		// (set) Token: 0x060004A1 RID: 1185 RVA: 0x0000D1EB File Offset: 0x0000B3EB
		[DefaultValue(false)]
		public bool FixedLength { get; set; }

		/// <summary>
		/// Transforms the output of another layout.
		/// </summary>
		/// <param name="text">Output to be transform.</param>
		/// <returns>Transformed text.</returns>
		// Token: 0x060004A2 RID: 1186 RVA: 0x0000D1F4 File Offset: 0x0000B3F4
		protected override string Transform(string text)
		{
			string text2 = text ?? string.Empty;
			if (this.Padding != 0)
			{
				if (this.Padding > 0)
				{
					text2 = text2.PadLeft(this.Padding, this.PadCharacter);
				}
				else
				{
					text2 = text2.PadRight(-this.Padding, this.PadCharacter);
				}
				int num = this.Padding;
				if (num < 0)
				{
					num = -num;
				}
				if (this.FixedLength && text2.Length > num)
				{
					text2 = text2.Substring(0, num);
				}
			}
			return text2;
		}
	}
}
