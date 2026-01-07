using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Text;
using NLog.Filters;
using NLog.Targets;

namespace NLog.Config
{
	/// <summary>
	/// Represents a logging rule. An equivalent of &lt;logger /&gt; configuration element.
	/// </summary>
	// Token: 0x02000033 RID: 51
	[NLogConfigurationItem]
	public class LoggingRule
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Config.LoggingRule" /> class.
		/// </summary>
		// Token: 0x06000159 RID: 345 RVA: 0x00005684 File Offset: 0x00003884
		public LoggingRule()
		{
			this.Filters = new List<Filter>();
			this.ChildRules = new List<LoggingRule>();
			this.Targets = new List<Target>();
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Config.LoggingRule" /> class.
		/// </summary>
		/// <param name="loggerNamePattern">Logger name pattern. It may include the '*' wildcard at the beginning, at the end or at both ends.</param>
		/// <param name="minLevel">Minimum log level needed to trigger this rule.</param>
		/// <param name="target">Target to be written to when the rule matches.</param>
		// Token: 0x0600015A RID: 346 RVA: 0x000056C4 File Offset: 0x000038C4
		public LoggingRule(string loggerNamePattern, LogLevel minLevel, Target target)
		{
			this.Filters = new List<Filter>();
			this.ChildRules = new List<LoggingRule>();
			this.Targets = new List<Target>();
			this.LoggerNamePattern = loggerNamePattern;
			this.Targets.Add(target);
			for (int i = minLevel.Ordinal; i <= LogLevel.MaxLevel.Ordinal; i++)
			{
				this.EnableLoggingForLevel(LogLevel.FromOrdinal(i));
			}
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Config.LoggingRule" /> class.
		/// </summary>
		/// <param name="loggerNamePattern">Logger name pattern. It may include the '*' wildcard at the beginning, at the end or at both ends.</param>
		/// <param name="target">Target to be written to when the rule matches.</param>
		/// <remarks>By default no logging levels are defined. You should call <see cref="M:NLog.Config.LoggingRule.EnableLoggingForLevel(NLog.LogLevel)" /> and <see cref="M:NLog.Config.LoggingRule.DisableLoggingForLevel(NLog.LogLevel)" /> to set them.</remarks>
		// Token: 0x0600015B RID: 347 RVA: 0x00005748 File Offset: 0x00003948
		public LoggingRule(string loggerNamePattern, Target target)
		{
			this.Filters = new List<Filter>();
			this.ChildRules = new List<LoggingRule>();
			this.Targets = new List<Target>();
			this.LoggerNamePattern = loggerNamePattern;
			this.Targets.Add(target);
		}

		/// <summary>
		/// Gets a collection of targets that should be written to when this rule matches.
		/// </summary>
		// Token: 0x1700004B RID: 75
		// (get) Token: 0x0600015C RID: 348 RVA: 0x000057A6 File Offset: 0x000039A6
		// (set) Token: 0x0600015D RID: 349 RVA: 0x000057AE File Offset: 0x000039AE
		public IList<Target> Targets { get; private set; }

		/// <summary>
		/// Gets a collection of child rules to be evaluated when this rule matches.
		/// </summary>
		// Token: 0x1700004C RID: 76
		// (get) Token: 0x0600015E RID: 350 RVA: 0x000057B7 File Offset: 0x000039B7
		// (set) Token: 0x0600015F RID: 351 RVA: 0x000057BF File Offset: 0x000039BF
		public IList<LoggingRule> ChildRules { get; private set; }

		/// <summary>
		/// Gets a collection of filters to be checked before writing to targets.
		/// </summary>
		// Token: 0x1700004D RID: 77
		// (get) Token: 0x06000160 RID: 352 RVA: 0x000057C8 File Offset: 0x000039C8
		// (set) Token: 0x06000161 RID: 353 RVA: 0x000057D0 File Offset: 0x000039D0
		public IList<Filter> Filters { get; private set; }

		/// <summary>
		/// Gets or sets a value indicating whether to quit processing any further rule when this one matches.
		/// </summary>
		// Token: 0x1700004E RID: 78
		// (get) Token: 0x06000162 RID: 354 RVA: 0x000057D9 File Offset: 0x000039D9
		// (set) Token: 0x06000163 RID: 355 RVA: 0x000057E1 File Offset: 0x000039E1
		public bool Final { get; set; }

		/// <summary>
		/// Gets or sets logger name pattern.
		/// </summary>
		/// <remarks>
		/// Logger name pattern. It may include the '*' wildcard at the beginning, at the end or at both ends but not anywhere else.
		/// </remarks>
		// Token: 0x1700004F RID: 79
		// (get) Token: 0x06000164 RID: 356 RVA: 0x000057EA File Offset: 0x000039EA
		// (set) Token: 0x06000165 RID: 357 RVA: 0x000057F4 File Offset: 0x000039F4
		public string LoggerNamePattern
		{
			get
			{
				return this.loggerNamePattern;
			}
			set
			{
				this.loggerNamePattern = value;
				int num = this.loggerNamePattern.IndexOf('*');
				int num2 = this.loggerNamePattern.LastIndexOf('*');
				if (num < 0)
				{
					this.loggerNameMatchMode = LoggingRule.MatchMode.Equals;
					this.loggerNameMatchArgument = value;
					return;
				}
				if (num == num2)
				{
					string text = this.LoggerNamePattern.Substring(0, num);
					string text2 = this.LoggerNamePattern.Substring(num + 1);
					if (text.Length > 0)
					{
						this.loggerNameMatchMode = LoggingRule.MatchMode.StartsWith;
						this.loggerNameMatchArgument = text;
						return;
					}
					if (text2.Length > 0)
					{
						this.loggerNameMatchMode = LoggingRule.MatchMode.EndsWith;
						this.loggerNameMatchArgument = text2;
					}
					return;
				}
				else
				{
					if (num == 0 && num2 == this.LoggerNamePattern.Length - 1)
					{
						string text3 = this.LoggerNamePattern.Substring(1, this.LoggerNamePattern.Length - 2);
						this.loggerNameMatchMode = LoggingRule.MatchMode.Contains;
						this.loggerNameMatchArgument = text3;
						return;
					}
					this.loggerNameMatchMode = LoggingRule.MatchMode.None;
					this.loggerNameMatchArgument = string.Empty;
					return;
				}
			}
		}

		/// <summary>
		/// Gets the collection of log levels enabled by this rule.
		/// </summary>
		// Token: 0x17000050 RID: 80
		// (get) Token: 0x06000166 RID: 358 RVA: 0x000058D8 File Offset: 0x00003AD8
		public ReadOnlyCollection<LogLevel> Levels
		{
			get
			{
				List<LogLevel> list = new List<LogLevel>();
				for (int i = LogLevel.MinLevel.Ordinal; i <= LogLevel.MaxLevel.Ordinal; i++)
				{
					if (this.logLevels[i])
					{
						list.Add(LogLevel.FromOrdinal(i));
					}
				}
				return list.AsReadOnly();
			}
		}

		/// <summary>
		/// Enables logging for a particular level.
		/// </summary>
		/// <param name="level">Level to be enabled.</param>
		// Token: 0x06000167 RID: 359 RVA: 0x00005925 File Offset: 0x00003B25
		public void EnableLoggingForLevel(LogLevel level)
		{
			this.logLevels[level.Ordinal] = true;
		}

		/// <summary>
		/// Disables logging for a particular level.
		/// </summary>
		/// <param name="level">Level to be disabled.</param>
		// Token: 0x06000168 RID: 360 RVA: 0x00005935 File Offset: 0x00003B35
		public void DisableLoggingForLevel(LogLevel level)
		{
			this.logLevels[level.Ordinal] = false;
		}

		/// <summary>
		/// Returns a string representation of <see cref="T:NLog.Config.LoggingRule" />. Used for debugging.
		/// </summary>
		/// <returns>
		/// A <see cref="T:System.String" /> that represents the current <see cref="T:System.Object" />.
		/// </returns>
		// Token: 0x06000169 RID: 361 RVA: 0x00005948 File Offset: 0x00003B48
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "logNamePattern: ({0}:{1})", new object[]
			{
				this.loggerNameMatchArgument,
				this.loggerNameMatchMode
			});
			stringBuilder.Append(" levels: [ ");
			for (int i = 0; i < this.logLevels.Length; i++)
			{
				if (this.logLevels[0])
				{
					stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0} ", new object[]
					{
						LogLevel.FromOrdinal(i).ToString()
					});
				}
			}
			stringBuilder.Append("] appendTo: [ ");
			foreach (Target target in this.Targets)
			{
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0} ", new object[]
				{
					target.Name
				});
			}
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		/// <summary>
		/// Checks whether te particular log level is enabled for this rule.
		/// </summary>
		/// <param name="level">Level to be checked.</param>
		/// <returns>A value of <see langword="true" /> when the log level is enabled, <see langword="false" /> otherwise.</returns>
		// Token: 0x0600016A RID: 362 RVA: 0x00005A60 File Offset: 0x00003C60
		public bool IsLoggingEnabledForLevel(LogLevel level)
		{
			return this.logLevels[level.Ordinal];
		}

		/// <summary>
		/// Checks whether given name matches the logger name pattern.
		/// </summary>
		/// <param name="loggerName">String to be matched.</param>
		/// <returns>A value of <see langword="true" /> when the name matches, <see langword="false" /> otherwise.</returns>
		// Token: 0x0600016B RID: 363 RVA: 0x00005A70 File Offset: 0x00003C70
		public bool NameMatches(string loggerName)
		{
			switch (this.loggerNameMatchMode)
			{
			case LoggingRule.MatchMode.All:
				return true;
			case LoggingRule.MatchMode.Equals:
				return loggerName.Equals(this.loggerNameMatchArgument, StringComparison.Ordinal);
			case LoggingRule.MatchMode.StartsWith:
				return loggerName.StartsWith(this.loggerNameMatchArgument, StringComparison.Ordinal);
			case LoggingRule.MatchMode.EndsWith:
				return loggerName.EndsWith(this.loggerNameMatchArgument, StringComparison.Ordinal);
			case LoggingRule.MatchMode.Contains:
				return loggerName.IndexOf(this.loggerNameMatchArgument, StringComparison.Ordinal) >= 0;
			}
			return false;
		}

		// Token: 0x0400006D RID: 109
		private readonly bool[] logLevels = new bool[LogLevel.MaxLevel.Ordinal + 1];

		// Token: 0x0400006E RID: 110
		private string loggerNamePattern;

		// Token: 0x0400006F RID: 111
		private LoggingRule.MatchMode loggerNameMatchMode;

		// Token: 0x04000070 RID: 112
		private string loggerNameMatchArgument;

		// Token: 0x02000034 RID: 52
		internal enum MatchMode
		{
			// Token: 0x04000076 RID: 118
			All,
			// Token: 0x04000077 RID: 119
			None,
			// Token: 0x04000078 RID: 120
			Equals,
			// Token: 0x04000079 RID: 121
			StartsWith,
			// Token: 0x0400007A RID: 122
			EndsWith,
			// Token: 0x0400007B RID: 123
			Contains
		}
	}
}
