using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using NLog.Config;

namespace NLog.Targets
{
	/// <summary>
	/// Writes log messages to the console with customizable coloring.
	/// </summary>
	/// <seealso href="http://nlog-project.org/wiki/ColoredConsole_target">Documentation on NLog Wiki</seealso>
	// Token: 0x020000FF RID: 255
	[Target("ColoredConsole")]
	public sealed class ColoredConsoleTarget : TargetWithLayoutHeaderAndFooter
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.ColoredConsoleTarget" /> class.
		/// </summary>
		/// <remarks>
		/// The default value of the layout is: <code>${longdate}|${level:uppercase=true}|${logger}|${message}</code>
		/// </remarks>
		// Token: 0x060007D8 RID: 2008 RVA: 0x00015976 File Offset: 0x00013B76
		public ColoredConsoleTarget()
		{
			this.WordHighlightingRules = new List<ConsoleWordHighlightingRule>();
			this.RowHighlightingRules = new List<ConsoleRowHighlightingRule>();
			this.UseDefaultRowHighlightingRules = true;
		}

		/// <summary>
		/// Gets or sets a value indicating whether the error stream (stderr) should be used instead of the output stream (stdout).
		/// </summary>
		/// <docgen category="Output Options" order="10" />
		// Token: 0x17000170 RID: 368
		// (get) Token: 0x060007D9 RID: 2009 RVA: 0x0001599B File Offset: 0x00013B9B
		// (set) Token: 0x060007DA RID: 2010 RVA: 0x000159A3 File Offset: 0x00013BA3
		[DefaultValue(false)]
		public bool ErrorStream { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether to use default row highlighting rules.
		/// </summary>
		/// <remarks>
		/// The default rules are:
		/// <table>
		/// <tr>
		/// <th>Condition</th>
		/// <th>Foreground Color</th>
		/// <th>Background Color</th>
		/// </tr>
		/// <tr>
		/// <td>level == LogLevel.Fatal</td>
		/// <td>Red</td>
		/// <td>NoChange</td>
		/// </tr>
		/// <tr>
		/// <td>level == LogLevel.Error</td>
		/// <td>Yellow</td>
		/// <td>NoChange</td>
		/// </tr>
		/// <tr>
		/// <td>level == LogLevel.Warn</td>
		/// <td>Magenta</td>
		/// <td>NoChange</td>
		/// </tr>
		/// <tr>
		/// <td>level == LogLevel.Info</td>
		/// <td>White</td>
		/// <td>NoChange</td>
		/// </tr>
		/// <tr>
		/// <td>level == LogLevel.Debug</td>
		/// <td>Gray</td>
		/// <td>NoChange</td>
		/// </tr>
		/// <tr>
		/// <td>level == LogLevel.Trace</td>
		/// <td>DarkGray</td>
		/// <td>NoChange</td>
		/// </tr>
		/// </table>
		/// </remarks>
		/// <docgen category="Highlighting Rules" order="9" />
		// Token: 0x17000171 RID: 369
		// (get) Token: 0x060007DB RID: 2011 RVA: 0x000159AC File Offset: 0x00013BAC
		// (set) Token: 0x060007DC RID: 2012 RVA: 0x000159B4 File Offset: 0x00013BB4
		[DefaultValue(true)]
		public bool UseDefaultRowHighlightingRules { get; set; }

		/// <summary>
		/// Gets the row highlighting rules.
		/// </summary>
		/// <docgen category="Highlighting Rules" order="10" />
		// Token: 0x17000172 RID: 370
		// (get) Token: 0x060007DD RID: 2013 RVA: 0x000159BD File Offset: 0x00013BBD
		// (set) Token: 0x060007DE RID: 2014 RVA: 0x000159C5 File Offset: 0x00013BC5
		[ArrayParameter(typeof(ConsoleRowHighlightingRule), "highlight-row")]
		public IList<ConsoleRowHighlightingRule> RowHighlightingRules { get; private set; }

		/// <summary>
		/// Gets the word highlighting rules.
		/// </summary>
		/// <docgen category="Highlighting Rules" order="11" />
		// Token: 0x17000173 RID: 371
		// (get) Token: 0x060007DF RID: 2015 RVA: 0x000159CE File Offset: 0x00013BCE
		// (set) Token: 0x060007E0 RID: 2016 RVA: 0x000159D6 File Offset: 0x00013BD6
		[ArrayParameter(typeof(ConsoleWordHighlightingRule), "highlight-word")]
		public IList<ConsoleWordHighlightingRule> WordHighlightingRules { get; private set; }

		/// <summary>
		/// Initializes the target.
		/// </summary>
		// Token: 0x060007E1 RID: 2017 RVA: 0x000159E0 File Offset: 0x00013BE0
		protected override void InitializeTarget()
		{
			base.InitializeTarget();
			if (base.Header != null)
			{
				LogEventInfo logEvent = LogEventInfo.CreateNullEvent();
				this.Output(logEvent, base.Header.Render(logEvent));
			}
		}

		/// <summary>
		/// Closes the target and releases any unmanaged resources.
		/// </summary>
		// Token: 0x060007E2 RID: 2018 RVA: 0x00015A14 File Offset: 0x00013C14
		protected override void CloseTarget()
		{
			if (base.Footer != null)
			{
				LogEventInfo logEvent = LogEventInfo.CreateNullEvent();
				this.Output(logEvent, base.Footer.Render(logEvent));
			}
			base.CloseTarget();
		}

		/// <summary>
		/// Writes the specified log event to the console highlighting entries
		/// and words based on a set of defined rules.
		/// </summary>
		/// <param name="logEvent">Log event.</param>
		// Token: 0x060007E3 RID: 2019 RVA: 0x00015A48 File Offset: 0x00013C48
		protected override void Write(LogEventInfo logEvent)
		{
			this.Output(logEvent, this.Layout.Render(logEvent));
		}

		// Token: 0x060007E4 RID: 2020 RVA: 0x00015A60 File Offset: 0x00013C60
		private static void ColorizeEscapeSequences(TextWriter output, string message, ColoredConsoleTarget.ColorPair startingColor, ColoredConsoleTarget.ColorPair defaultColor)
		{
			Stack<ColoredConsoleTarget.ColorPair> stack = new Stack<ColoredConsoleTarget.ColorPair>();
			stack.Push(startingColor);
			int i = 0;
			while (i < message.Length)
			{
				int num = i;
				while (num < message.Length && message[num] >= ' ')
				{
					num++;
				}
				if (num != i)
				{
					output.Write(message.Substring(i, num - i));
				}
				if (num >= message.Length)
				{
					i = num;
					break;
				}
				char c = message[num];
				char c2 = '\0';
				if (num + 1 < message.Length)
				{
					c2 = message[num + 1];
				}
				if (c == '\a' && c2 == '\a')
				{
					output.Write('\a');
					i = num + 2;
				}
				else if (c == '\r' || c == '\n')
				{
					Console.ForegroundColor = defaultColor.ForegroundColor;
					Console.BackgroundColor = defaultColor.BackgroundColor;
					output.Write(c);
					Console.ForegroundColor = stack.Peek().ForegroundColor;
					Console.BackgroundColor = stack.Peek().BackgroundColor;
					i = num + 1;
				}
				else if (c == '\a')
				{
					if (c2 == 'X')
					{
						stack.Pop();
						Console.ForegroundColor = stack.Peek().ForegroundColor;
						Console.BackgroundColor = stack.Peek().BackgroundColor;
						i = num + 2;
					}
					else
					{
						ConsoleOutputColor consoleOutputColor = (ConsoleOutputColor)(c2 - 'A');
						ConsoleOutputColor consoleOutputColor2 = (ConsoleOutputColor)(message[num + 2] - 'A');
						if (consoleOutputColor != ConsoleOutputColor.NoChange)
						{
							Console.ForegroundColor = (ConsoleColor)consoleOutputColor;
						}
						if (consoleOutputColor2 != ConsoleOutputColor.NoChange)
						{
							Console.BackgroundColor = (ConsoleColor)consoleOutputColor2;
						}
						stack.Push(new ColoredConsoleTarget.ColorPair(Console.ForegroundColor, Console.BackgroundColor));
						i = num + 3;
					}
				}
				else
				{
					output.Write(c);
					i = num + 1;
				}
			}
			if (i < message.Length)
			{
				output.Write(message.Substring(i));
			}
		}

		// Token: 0x060007E5 RID: 2021 RVA: 0x00015C10 File Offset: 0x00013E10
		private void Output(LogEventInfo logEvent, string message)
		{
			ConsoleColor foregroundColor = Console.ForegroundColor;
			ConsoleColor backgroundColor = Console.BackgroundColor;
			try
			{
				ConsoleRowHighlightingRule consoleRowHighlightingRule = null;
				foreach (ConsoleRowHighlightingRule consoleRowHighlightingRule2 in this.RowHighlightingRules)
				{
					if (consoleRowHighlightingRule2.CheckCondition(logEvent))
					{
						consoleRowHighlightingRule = consoleRowHighlightingRule2;
						break;
					}
				}
				if (this.UseDefaultRowHighlightingRules && consoleRowHighlightingRule == null)
				{
					foreach (ConsoleRowHighlightingRule consoleRowHighlightingRule3 in ColoredConsoleTarget.defaultConsoleRowHighlightingRules)
					{
						if (consoleRowHighlightingRule3.CheckCondition(logEvent))
						{
							consoleRowHighlightingRule = consoleRowHighlightingRule3;
							break;
						}
					}
				}
				if (consoleRowHighlightingRule == null)
				{
					consoleRowHighlightingRule = ConsoleRowHighlightingRule.Default;
				}
				if (consoleRowHighlightingRule.ForegroundColor != ConsoleOutputColor.NoChange)
				{
					Console.ForegroundColor = (ConsoleColor)consoleRowHighlightingRule.ForegroundColor;
				}
				if (consoleRowHighlightingRule.BackgroundColor != ConsoleOutputColor.NoChange)
				{
					Console.BackgroundColor = (ConsoleColor)consoleRowHighlightingRule.BackgroundColor;
				}
				message = message.Replace("\a", "\a\a");
				foreach (ConsoleWordHighlightingRule consoleWordHighlightingRule in this.WordHighlightingRules)
				{
					message = consoleWordHighlightingRule.ReplaceWithEscapeSequences(message);
				}
				ColoredConsoleTarget.ColorizeEscapeSequences(this.ErrorStream ? Console.Error : Console.Out, message, new ColoredConsoleTarget.ColorPair(Console.ForegroundColor, Console.BackgroundColor), new ColoredConsoleTarget.ColorPair(foregroundColor, backgroundColor));
			}
			finally
			{
				Console.ForegroundColor = foregroundColor;
				Console.BackgroundColor = backgroundColor;
			}
			if (this.ErrorStream)
			{
				Console.Error.WriteLine();
				return;
			}
			Console.WriteLine();
		}

		// Token: 0x0400023F RID: 575
		private static readonly IList<ConsoleRowHighlightingRule> defaultConsoleRowHighlightingRules = new List<ConsoleRowHighlightingRule>
		{
			new ConsoleRowHighlightingRule("level == LogLevel.Fatal", ConsoleOutputColor.Red, ConsoleOutputColor.NoChange),
			new ConsoleRowHighlightingRule("level == LogLevel.Error", ConsoleOutputColor.Yellow, ConsoleOutputColor.NoChange),
			new ConsoleRowHighlightingRule("level == LogLevel.Warn", ConsoleOutputColor.Magenta, ConsoleOutputColor.NoChange),
			new ConsoleRowHighlightingRule("level == LogLevel.Info", ConsoleOutputColor.White, ConsoleOutputColor.NoChange),
			new ConsoleRowHighlightingRule("level == LogLevel.Debug", ConsoleOutputColor.Gray, ConsoleOutputColor.NoChange),
			new ConsoleRowHighlightingRule("level == LogLevel.Trace", ConsoleOutputColor.DarkGray, ConsoleOutputColor.NoChange)
		};

		/// <summary>
		/// Color pair (foreground and background).
		/// </summary>
		// Token: 0x02000100 RID: 256
		internal struct ColorPair
		{
			// Token: 0x060007E7 RID: 2023 RVA: 0x00015E95 File Offset: 0x00014095
			internal ColorPair(ConsoleColor foregroundColor, ConsoleColor backgroundColor)
			{
				this.foregroundColor = foregroundColor;
				this.backgroundColor = backgroundColor;
			}

			// Token: 0x17000174 RID: 372
			// (get) Token: 0x060007E8 RID: 2024 RVA: 0x00015EA5 File Offset: 0x000140A5
			internal ConsoleColor BackgroundColor
			{
				get
				{
					return this.backgroundColor;
				}
			}

			// Token: 0x17000175 RID: 373
			// (get) Token: 0x060007E9 RID: 2025 RVA: 0x00015EAD File Offset: 0x000140AD
			internal ConsoleColor ForegroundColor
			{
				get
				{
					return this.foregroundColor;
				}
			}

			// Token: 0x04000244 RID: 580
			private readonly ConsoleColor foregroundColor;

			// Token: 0x04000245 RID: 581
			private readonly ConsoleColor backgroundColor;
		}
	}
}
