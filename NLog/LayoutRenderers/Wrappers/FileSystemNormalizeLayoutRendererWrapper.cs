using System;
using System.ComponentModel;
using System.Text;
using NLog.Config;

namespace NLog.LayoutRenderers.Wrappers
{
	/// <summary>
	/// Filters characters not allowed in the file names by replacing them with safe character.
	/// </summary>
	// Token: 0x020000C5 RID: 197
	[LayoutRenderer("filesystem-normalize")]
	[AmbientProperty("FSNormalize")]
	[ThreadAgnostic]
	public sealed class FileSystemNormalizeLayoutRendererWrapper : WrapperLayoutRendererBase
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.LayoutRenderers.Wrappers.FileSystemNormalizeLayoutRendererWrapper" /> class.
		/// </summary>
		// Token: 0x06000487 RID: 1159 RVA: 0x0000CF2F File Offset: 0x0000B12F
		public FileSystemNormalizeLayoutRendererWrapper()
		{
			this.FSNormalize = true;
		}

		/// <summary>
		/// Gets or sets a value indicating whether to modify the output of this renderer so it can be used as a part of file path
		/// (illegal characters are replaced with '_').
		/// </summary>
		/// <docgen category="Advanced Options" order="10" />
		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x06000488 RID: 1160 RVA: 0x0000CF3E File Offset: 0x0000B13E
		// (set) Token: 0x06000489 RID: 1161 RVA: 0x0000CF46 File Offset: 0x0000B146
		[DefaultValue(true)]
		public bool FSNormalize { get; set; }

		/// <summary>
		/// Post-processes the rendered message. 
		/// </summary>
		/// <param name="text">The text to be post-processed.</param>
		/// <returns>Padded and trimmed string.</returns>
		// Token: 0x0600048A RID: 1162 RVA: 0x0000CF50 File Offset: 0x0000B150
		protected override string Transform(string text)
		{
			if (this.FSNormalize)
			{
				StringBuilder stringBuilder = new StringBuilder(text);
				for (int i = 0; i < stringBuilder.Length; i++)
				{
					char c = stringBuilder[i];
					if (!FileSystemNormalizeLayoutRendererWrapper.IsSafeCharacter(c))
					{
						stringBuilder[i] = '_';
					}
				}
				return stringBuilder.ToString();
			}
			return text;
		}

		// Token: 0x0600048B RID: 1163 RVA: 0x0000CF9E File Offset: 0x0000B19E
		private static bool IsSafeCharacter(char c)
		{
			return char.IsLetterOrDigit(c) || c == '_' || c == '-' || c == '.' || c == ' ';
		}
	}
}
