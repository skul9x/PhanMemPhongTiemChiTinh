using System;
using System.Text.RegularExpressions;
using NLog.Config;

namespace NLog.LayoutRenderers.Wrappers
{
	/// <summary>
	/// Replaces a string in the output of another layout with another string.
	/// </summary>
	// Token: 0x020000CA RID: 202
	[LayoutRenderer("replace")]
	[ThreadAgnostic]
	public sealed class ReplaceLayoutRendererWrapper : WrapperLayoutRendererBase
	{
		/// <summary>
		/// Gets or sets the text to search for.
		/// </summary>
		/// <value>The text search for.</value>
		/// <docgen category="Search/Replace Options" order="10" />
		// Token: 0x170000FE RID: 254
		// (get) Token: 0x060004A3 RID: 1187 RVA: 0x0000D26F File Offset: 0x0000B46F
		// (set) Token: 0x060004A4 RID: 1188 RVA: 0x0000D277 File Offset: 0x0000B477
		public string SearchFor { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether regular expressions should be used.
		/// </summary>
		/// <value>A value of <c>true</c> if regular expressions should be used otherwise, <c>false</c>.</value>
		/// <docgen category="Search/Replace Options" order="10" />
		// Token: 0x170000FF RID: 255
		// (get) Token: 0x060004A5 RID: 1189 RVA: 0x0000D280 File Offset: 0x0000B480
		// (set) Token: 0x060004A6 RID: 1190 RVA: 0x0000D288 File Offset: 0x0000B488
		public bool Regex { get; set; }

		/// <summary>
		/// Gets or sets the replacement string.
		/// </summary>
		/// <value>The replacement string.</value>
		/// <docgen category="Search/Replace Options" order="10" />
		// Token: 0x17000100 RID: 256
		// (get) Token: 0x060004A7 RID: 1191 RVA: 0x0000D291 File Offset: 0x0000B491
		// (set) Token: 0x060004A8 RID: 1192 RVA: 0x0000D299 File Offset: 0x0000B499
		public string ReplaceWith { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether to ignore case.
		/// </summary>
		/// <value>A value of <c>true</c> if case should be ignored when searching; otherwise, <c>false</c>.</value>
		/// <docgen category="Search/Replace Options" order="10" />
		// Token: 0x17000101 RID: 257
		// (get) Token: 0x060004A9 RID: 1193 RVA: 0x0000D2A2 File Offset: 0x0000B4A2
		// (set) Token: 0x060004AA RID: 1194 RVA: 0x0000D2AA File Offset: 0x0000B4AA
		public bool IgnoreCase { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether to search for whole words.
		/// </summary>
		/// <value>A value of <c>true</c> if whole words should be searched for; otherwise, <c>false</c>.</value>
		/// <docgen category="Search/Replace Options" order="10" />
		// Token: 0x17000102 RID: 258
		// (get) Token: 0x060004AB RID: 1195 RVA: 0x0000D2B3 File Offset: 0x0000B4B3
		// (set) Token: 0x060004AC RID: 1196 RVA: 0x0000D2BB File Offset: 0x0000B4BB
		public bool WholeWords { get; set; }

		/// <summary>
		/// Initializes the layout renderer.
		/// </summary>
		// Token: 0x060004AD RID: 1197 RVA: 0x0000D2C4 File Offset: 0x0000B4C4
		protected override void InitializeLayoutRenderer()
		{
			base.InitializeLayoutRenderer();
			string text = this.SearchFor;
			if (!this.Regex)
			{
				text = System.Text.RegularExpressions.Regex.Escape(text);
			}
			RegexOptions regexOptions = RegexOptions.Compiled;
			if (this.IgnoreCase)
			{
				regexOptions |= RegexOptions.IgnoreCase;
			}
			if (this.WholeWords)
			{
				text = "\\b" + text + "\\b";
			}
			this.regex = new Regex(text, regexOptions);
		}

		/// <summary>
		/// Post-processes the rendered message. 
		/// </summary>
		/// <param name="text">The text to be post-processed.</param>
		/// <returns>Post-processed text.</returns>
		// Token: 0x060004AE RID: 1198 RVA: 0x0000D321 File Offset: 0x0000B521
		protected override string Transform(string text)
		{
			return this.regex.Replace(text, this.ReplaceWith);
		}

		// Token: 0x040001A2 RID: 418
		private Regex regex;
	}
}
