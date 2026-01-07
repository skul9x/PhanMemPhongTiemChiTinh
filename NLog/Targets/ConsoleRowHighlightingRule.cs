using System;
using System.ComponentModel;
using NLog.Conditions;
using NLog.Config;

namespace NLog.Targets
{
	/// <summary>
	/// The row-highlighting condition.
	/// </summary>
	// Token: 0x02000102 RID: 258
	[NLogConfigurationItem]
	public class ConsoleRowHighlightingRule
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.ConsoleRowHighlightingRule" /> class.
		/// </summary>
		// Token: 0x060007EB RID: 2027 RVA: 0x00015EC6 File Offset: 0x000140C6
		public ConsoleRowHighlightingRule() : this(null, ConsoleOutputColor.NoChange, ConsoleOutputColor.NoChange)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.ConsoleRowHighlightingRule" /> class.
		/// </summary>
		/// <param name="condition">The condition.</param>
		/// <param name="foregroundColor">Color of the foreground.</param>
		/// <param name="backgroundColor">Color of the background.</param>
		// Token: 0x060007EC RID: 2028 RVA: 0x00015ED3 File Offset: 0x000140D3
		public ConsoleRowHighlightingRule(ConditionExpression condition, ConsoleOutputColor foregroundColor, ConsoleOutputColor backgroundColor)
		{
			this.Condition = condition;
			this.ForegroundColor = foregroundColor;
			this.BackgroundColor = backgroundColor;
		}

		/// <summary>
		/// Gets the default highlighting rule. Doesn't change the color.
		/// </summary>
		// Token: 0x17000176 RID: 374
		// (get) Token: 0x060007ED RID: 2029 RVA: 0x00015EF0 File Offset: 0x000140F0
		// (set) Token: 0x060007EE RID: 2030 RVA: 0x00015EF7 File Offset: 0x000140F7
		public static ConsoleRowHighlightingRule Default { get; private set; } = new ConsoleRowHighlightingRule(null, ConsoleOutputColor.NoChange, ConsoleOutputColor.NoChange);

		/// <summary>
		/// Gets or sets the condition that must be met in order to set the specified foreground and background color.
		/// </summary>
		/// <docgen category="Rule Matching Options" order="10" />
		// Token: 0x17000177 RID: 375
		// (get) Token: 0x060007EF RID: 2031 RVA: 0x00015EFF File Offset: 0x000140FF
		// (set) Token: 0x060007F0 RID: 2032 RVA: 0x00015F07 File Offset: 0x00014107
		[RequiredParameter]
		public ConditionExpression Condition { get; set; }

		/// <summary>
		/// Gets or sets the foreground color.
		/// </summary>
		/// <docgen category="Formatting Options" order="10" />
		// Token: 0x17000178 RID: 376
		// (get) Token: 0x060007F1 RID: 2033 RVA: 0x00015F10 File Offset: 0x00014110
		// (set) Token: 0x060007F2 RID: 2034 RVA: 0x00015F18 File Offset: 0x00014118
		[DefaultValue("NoChange")]
		public ConsoleOutputColor ForegroundColor { get; set; }

		/// <summary>
		/// Gets or sets the background color.
		/// </summary>
		/// <docgen category="Formatting Options" order="10" />
		// Token: 0x17000179 RID: 377
		// (get) Token: 0x060007F3 RID: 2035 RVA: 0x00015F21 File Offset: 0x00014121
		// (set) Token: 0x060007F4 RID: 2036 RVA: 0x00015F29 File Offset: 0x00014129
		[DefaultValue("NoChange")]
		public ConsoleOutputColor BackgroundColor { get; set; }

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
		// Token: 0x060007F5 RID: 2037 RVA: 0x00015F34 File Offset: 0x00014134
		public bool CheckCondition(LogEventInfo logEvent)
		{
			return this.Condition == null || true.Equals(this.Condition.Evaluate(logEvent));
		}
	}
}
