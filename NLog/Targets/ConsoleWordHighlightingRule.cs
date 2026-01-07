using System;
using System.ComponentModel;
using System.Text;
using System.Text.RegularExpressions;
using NLog.Config;

namespace NLog.Targets
{
	/// <summary>
	/// Highlighting rule for Win32 colorful console.
	/// </summary>
	// Token: 0x02000104 RID: 260
	[NLogConfigurationItem]
	public class ConsoleWordHighlightingRule
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.ConsoleWordHighlightingRule" /> class.
		/// </summary>
		// Token: 0x060007FD RID: 2045 RVA: 0x00015FFA File Offset: 0x000141FA
		public ConsoleWordHighlightingRule()
		{
			this.BackgroundColor = ConsoleOutputColor.NoChange;
			this.ForegroundColor = ConsoleOutputColor.NoChange;
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.ConsoleWordHighlightingRule" /> class.
		/// </summary>
		/// <param name="text">The text to be matched..</param>
		/// <param name="foregroundColor">Color of the foreground.</param>
		/// <param name="backgroundColor">Color of the background.</param>
		// Token: 0x060007FE RID: 2046 RVA: 0x00016012 File Offset: 0x00014212
		public ConsoleWordHighlightingRule(string text, ConsoleOutputColor foregroundColor, ConsoleOutputColor backgroundColor)
		{
			this.Text = text;
			this.ForegroundColor = foregroundColor;
			this.BackgroundColor = backgroundColor;
		}

		/// <summary>
		/// Gets or sets the regular expression to be matched. You must specify either <c>text</c> or <c>regex</c>.
		/// </summary>
		/// <docgen category="Rule Matching Options" order="10" />
		// Token: 0x1700017B RID: 379
		// (get) Token: 0x060007FF RID: 2047 RVA: 0x0001602F File Offset: 0x0001422F
		// (set) Token: 0x06000800 RID: 2048 RVA: 0x00016037 File Offset: 0x00014237
		public string Regex { get; set; }

		/// <summary>
		/// Gets or sets the text to be matched. You must specify either <c>text</c> or <c>regex</c>.
		/// </summary>
		/// <docgen category="Rule Matching Options" order="10" />
		// Token: 0x1700017C RID: 380
		// (get) Token: 0x06000801 RID: 2049 RVA: 0x00016040 File Offset: 0x00014240
		// (set) Token: 0x06000802 RID: 2050 RVA: 0x00016048 File Offset: 0x00014248
		public string Text { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether to match whole words only.
		/// </summary>
		/// <docgen category="Rule Matching Options" order="10" />
		// Token: 0x1700017D RID: 381
		// (get) Token: 0x06000803 RID: 2051 RVA: 0x00016051 File Offset: 0x00014251
		// (set) Token: 0x06000804 RID: 2052 RVA: 0x00016059 File Offset: 0x00014259
		[DefaultValue(false)]
		public bool WholeWords { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether to ignore case when comparing texts.
		/// </summary>
		/// <docgen category="Rule Matching Options" order="10" />
		// Token: 0x1700017E RID: 382
		// (get) Token: 0x06000805 RID: 2053 RVA: 0x00016062 File Offset: 0x00014262
		// (set) Token: 0x06000806 RID: 2054 RVA: 0x0001606A File Offset: 0x0001426A
		[DefaultValue(false)]
		public bool IgnoreCase { get; set; }

		/// <summary>
		/// Gets the compiled regular expression that matches either Text or Regex property.
		/// </summary>
		// Token: 0x1700017F RID: 383
		// (get) Token: 0x06000807 RID: 2055 RVA: 0x00016074 File Offset: 0x00014274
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
		/// Gets or sets the foreground color.
		/// </summary>
		/// <docgen category="Formatting Options" order="10" />
		// Token: 0x17000180 RID: 384
		// (get) Token: 0x06000808 RID: 2056 RVA: 0x000160E1 File Offset: 0x000142E1
		// (set) Token: 0x06000809 RID: 2057 RVA: 0x000160E9 File Offset: 0x000142E9
		[DefaultValue("NoChange")]
		public ConsoleOutputColor ForegroundColor { get; set; }

		/// <summary>
		/// Gets or sets the background color.
		/// </summary>
		/// <docgen category="Formatting Options" order="10" />
		// Token: 0x17000181 RID: 385
		// (get) Token: 0x0600080A RID: 2058 RVA: 0x000160F2 File Offset: 0x000142F2
		// (set) Token: 0x0600080B RID: 2059 RVA: 0x000160FA File Offset: 0x000142FA
		[DefaultValue("NoChange")]
		public ConsoleOutputColor BackgroundColor { get; set; }

		// Token: 0x0600080C RID: 2060 RVA: 0x00016104 File Offset: 0x00014304
		internal string MatchEvaluator(Match m)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append('\a');
			stringBuilder.Append((char)(this.ForegroundColor + 65));
			stringBuilder.Append((char)(this.BackgroundColor + 65));
			stringBuilder.Append(m.Value);
			stringBuilder.Append('\a');
			stringBuilder.Append('X');
			return stringBuilder.ToString();
		}

		// Token: 0x0600080D RID: 2061 RVA: 0x00016165 File Offset: 0x00014365
		internal string ReplaceWithEscapeSequences(string message)
		{
			return this.CompiledRegex.Replace(message, new MatchEvaluator(this.MatchEvaluator));
		}

		// Token: 0x0400025D RID: 605
		private Regex compiledRegex;
	}
}
