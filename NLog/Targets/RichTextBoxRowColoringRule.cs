using System;
using System.ComponentModel;
using System.Drawing;
using NLog.Conditions;
using NLog.Config;

namespace NLog.Targets
{
	/// <summary>
	/// The row-coloring condition.
	/// </summary>
	// Token: 0x0200011C RID: 284
	[NLogConfigurationItem]
	public class RichTextBoxRowColoringRule
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.RichTextBoxRowColoringRule" /> class.
		/// </summary>
		// Token: 0x06000947 RID: 2375 RVA: 0x000198DC File Offset: 0x00017ADC
		public RichTextBoxRowColoringRule() : this(null, "Empty", "Empty", FontStyle.Regular)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.RichTextBoxRowColoringRule" /> class.
		/// </summary>
		/// <param name="condition">The condition.</param>
		/// <param name="fontColor">Color of the foregroung text.</param>
		/// <param name="backColor">Color of the background text.</param>
		/// <param name="fontStyle">The font style.</param>
		// Token: 0x06000948 RID: 2376 RVA: 0x000198F0 File Offset: 0x00017AF0
		public RichTextBoxRowColoringRule(string condition, string fontColor, string backColor, FontStyle fontStyle)
		{
			this.Condition = condition;
			this.FontColor = fontColor;
			this.BackgroundColor = backColor;
			this.Style = fontStyle;
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.RichTextBoxRowColoringRule" /> class.
		/// </summary>
		/// <param name="condition">The condition.</param>
		/// <param name="fontColor">Color of the text.</param>
		/// <param name="backColor">Color of the background.</param>
		// Token: 0x06000949 RID: 2377 RVA: 0x0001991A File Offset: 0x00017B1A
		public RichTextBoxRowColoringRule(string condition, string fontColor, string backColor)
		{
			this.Condition = condition;
			this.FontColor = fontColor;
			this.BackgroundColor = backColor;
			this.Style = FontStyle.Regular;
		}

		/// <summary>
		/// Gets the default highlighting rule. Doesn't change the color.
		/// </summary>
		/// <docgen category="Rule Matching Options" order="10" />
		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x0600094A RID: 2378 RVA: 0x00019943 File Offset: 0x00017B43
		// (set) Token: 0x0600094B RID: 2379 RVA: 0x0001994A File Offset: 0x00017B4A
		public static RichTextBoxRowColoringRule Default { get; private set; } = new RichTextBoxRowColoringRule();

		/// <summary>
		/// Gets or sets the condition that must be met in order to set the specified font color.
		/// </summary>
		/// <docgen category="Rule Matching Options" order="10" />
		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x0600094C RID: 2380 RVA: 0x00019952 File Offset: 0x00017B52
		// (set) Token: 0x0600094D RID: 2381 RVA: 0x0001995A File Offset: 0x00017B5A
		[RequiredParameter]
		public ConditionExpression Condition { get; set; }

		/// <summary>
		/// Gets or sets the font color.
		/// </summary>
		/// <remarks>
		/// Names are identical with KnownColor enum extended with Empty value which means that background color won't be changed.
		/// </remarks>
		/// <docgen category="Formatting Options" order="10" />
		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x0600094E RID: 2382 RVA: 0x00019963 File Offset: 0x00017B63
		// (set) Token: 0x0600094F RID: 2383 RVA: 0x0001996B File Offset: 0x00017B6B
		[DefaultValue("Empty")]
		public string FontColor { get; set; }

		/// <summary>
		/// Gets or sets the background color.
		/// </summary>
		/// <remarks>
		/// Names are identical with KnownColor enum extended with Empty value which means that background color won't be changed.
		/// </remarks>
		/// <docgen category="Formatting Options" order="10" />
		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x06000950 RID: 2384 RVA: 0x00019974 File Offset: 0x00017B74
		// (set) Token: 0x06000951 RID: 2385 RVA: 0x0001997C File Offset: 0x00017B7C
		[DefaultValue("Empty")]
		public string BackgroundColor { get; set; }

		/// <summary>
		/// Gets or sets the font style of matched text. 
		/// </summary>
		/// <remarks>
		/// Possible values are the same as in <c>FontStyle</c> enum in <c>System.Drawing</c>
		/// </remarks>
		/// <docgen category="Formatting Options" order="10" />
		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x06000952 RID: 2386 RVA: 0x00019985 File Offset: 0x00017B85
		// (set) Token: 0x06000953 RID: 2387 RVA: 0x0001998D File Offset: 0x00017B8D
		public FontStyle Style { get; set; }

		/// <summary>
		/// Checks whether the specified log event matches the condition (if any).
		/// </summary>
		/// <param name="logEvent">
		/// Log event.
		/// </param>
		/// <returns>
		/// A value of <see langword="true" /> if the condition is not defined or 
		/// if it matches, <see langword="false" /> otherwise.
		/// </returns>
		// Token: 0x06000954 RID: 2388 RVA: 0x00019998 File Offset: 0x00017B98
		public bool CheckCondition(LogEventInfo logEvent)
		{
			return true.Equals(this.Condition.Evaluate(logEvent));
		}
	}
}
