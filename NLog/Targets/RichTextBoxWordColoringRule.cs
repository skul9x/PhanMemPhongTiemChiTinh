using System;
using System.ComponentModel;
using System.Drawing;
using System.Text.RegularExpressions;
using NLog.Config;

namespace NLog.Targets
{
	/// <summary>
	/// Highlighting rule for Win32 colorful console.
	/// </summary>
	// Token: 0x02000120 RID: 288
	[NLogConfigurationItem]
	public class RichTextBoxWordColoringRule
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.RichTextBoxWordColoringRule" /> class.
		/// </summary>
		// Token: 0x06000982 RID: 2434 RVA: 0x0001A020 File Offset: 0x00018220
		public RichTextBoxWordColoringRule()
		{
			this.FontColor = "Empty";
			this.BackgroundColor = "Empty";
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.RichTextBoxWordColoringRule" /> class.
		/// </summary>
		/// <param name="text">The text to be matched..</param>
		/// <param name="fontColor">Color of the text.</param>
		/// <param name="backgroundColor">Color of the background.</param>
		// Token: 0x06000983 RID: 2435 RVA: 0x0001A03E File Offset: 0x0001823E
		public RichTextBoxWordColoringRule(string text, string fontColor, string backgroundColor)
		{
			this.Text = text;
			this.FontColor = fontColor;
			this.BackgroundColor = backgroundColor;
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.RichTextBoxWordColoringRule" /> class.
		/// </summary>
		/// <param name="text">The text to be matched..</param>
		/// <param name="textColor">Color of the text.</param>
		/// <param name="backgroundColor">Color of the background.</param>
		/// <param name="fontStyle">The font style.</param>
		// Token: 0x06000984 RID: 2436 RVA: 0x0001A05B File Offset: 0x0001825B
		public RichTextBoxWordColoringRule(string text, string textColor, string backgroundColor, FontStyle fontStyle)
		{
			this.Text = text;
			this.FontColor = textColor;
			this.BackgroundColor = backgroundColor;
			this.Style = fontStyle;
		}

		/// <summary>
		/// Gets or sets the regular expression to be matched. You must specify either <c>text</c> or <c>regex</c>.
		/// </summary>
		/// <docgen category="Rule Matching Options" order="10" />
		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x06000985 RID: 2437 RVA: 0x0001A080 File Offset: 0x00018280
		// (set) Token: 0x06000986 RID: 2438 RVA: 0x0001A088 File Offset: 0x00018288
		public string Regex { get; set; }

		/// <summary>
		/// Gets or sets the text to be matched. You must specify either <c>text</c> or <c>regex</c>.
		/// </summary>
		/// <docgen category="Rule Matching Options" order="10" />
		// Token: 0x170001FA RID: 506
		// (get) Token: 0x06000987 RID: 2439 RVA: 0x0001A091 File Offset: 0x00018291
		// (set) Token: 0x06000988 RID: 2440 RVA: 0x0001A099 File Offset: 0x00018299
		public string Text { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether to match whole words only.
		/// </summary>
		/// <docgen category="Rule Matching Options" order="10" />
		// Token: 0x170001FB RID: 507
		// (get) Token: 0x06000989 RID: 2441 RVA: 0x0001A0A2 File Offset: 0x000182A2
		// (set) Token: 0x0600098A RID: 2442 RVA: 0x0001A0AA File Offset: 0x000182AA
		[DefaultValue(false)]
		public bool WholeWords { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether to ignore case when comparing texts.
		/// </summary>
		/// <docgen category="Rule Matching Options" order="10" />
		// Token: 0x170001FC RID: 508
		// (get) Token: 0x0600098B RID: 2443 RVA: 0x0001A0B3 File Offset: 0x000182B3
		// (set) Token: 0x0600098C RID: 2444 RVA: 0x0001A0BB File Offset: 0x000182BB
		[DefaultValue(false)]
		public bool IgnoreCase { get; set; }

		/// <summary>
		/// Gets or sets the font style of matched text. 
		/// Possible values are the same as in <c>FontStyle</c> enum in <c>System.Drawing</c>.
		/// </summary>
		/// <docgen category="Formatting Options" order="10" />
		// Token: 0x170001FD RID: 509
		// (get) Token: 0x0600098D RID: 2445 RVA: 0x0001A0C4 File Offset: 0x000182C4
		// (set) Token: 0x0600098E RID: 2446 RVA: 0x0001A0CC File Offset: 0x000182CC
		public FontStyle Style { get; set; }

		/// <summary>
		/// Gets the compiled regular expression that matches either Text or Regex property.
		/// </summary>
		// Token: 0x170001FE RID: 510
		// (get) Token: 0x0600098F RID: 2447 RVA: 0x0001A0D8 File Offset: 0x000182D8
		public Regex CompiledRegex
		{
			get
			{
				if (this.compiledRegex == null)
				{
					string text = this.Regex;
					if (text == null && this.Text != null)
					{
						text = System.Text.RegularExpressions.Regex.Escape(this.Text);
						if (this.WholeWords)
						{
							text = "\b" + text + "\b";
						}
					}
					RegexOptions regexOptions = RegexOptions.Compiled;
					if (this.IgnoreCase)
					{
						regexOptions |= RegexOptions.IgnoreCase;
					}
					this.compiledRegex = new Regex(text, regexOptions);
				}
				return this.compiledRegex;
			}
		}

		/// <summary>
		/// Gets or sets the font color.
		/// Names are identical with KnownColor enum extended with Empty value which means that font color won't be changed.
		/// </summary>
		/// <docgen category="Formatting Options" order="10" />
		// Token: 0x170001FF RID: 511
		// (get) Token: 0x06000990 RID: 2448 RVA: 0x0001A145 File Offset: 0x00018345
		// (set) Token: 0x06000991 RID: 2449 RVA: 0x0001A14D File Offset: 0x0001834D
		[DefaultValue("Empty")]
		public string FontColor { get; set; }

		/// <summary>
		/// Gets or sets the background color. 
		/// Names are identical with KnownColor enum extended with Empty value which means that background color won't be changed.
		/// </summary>
		/// <docgen category="Formatting Options" order="10" />
		// Token: 0x17000200 RID: 512
		// (get) Token: 0x06000992 RID: 2450 RVA: 0x0001A156 File Offset: 0x00018356
		// (set) Token: 0x06000993 RID: 2451 RVA: 0x0001A15E File Offset: 0x0001835E
		[DefaultValue("Empty")]
		public string BackgroundColor { get; set; }

		// Token: 0x040002FB RID: 763
		private Regex compiledRegex;
	}
}
