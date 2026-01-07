using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using NLog.Config;
using NLog.Internal;

namespace NLog.Targets
{
	/// <summary>
	/// Log text a Rich Text Box control in an existing or new form.
	/// </summary>
	/// <seealso href="http://nlog-project.org/wiki/RichTextBox_target">Documentation on NLog Wiki</seealso>
	/// <example>
	/// <p>
	/// To set up the target in the <a href="config.html">configuration file</a>, 
	/// use the following syntax:
	/// </p><code lang="XML" source="examples/targets/Configuration File/RichTextBox/Simple/NLog.config">
	/// </code>
	/// <p>
	/// The result is:
	/// </p><img src="examples/targets/Screenshots/RichTextBox/Simple.gif" /><p>
	/// To set up the target with coloring rules in the <a href="config.html">configuration file</a>, 
	/// use the following syntax:
	/// </p><code lang="XML" source="examples/targets/Configuration File/RichTextBox/RowColoring/NLog.config">
	/// </code>
	/// <code lang="XML" source="examples/targets/Configuration File/RichTextBox/WordColoring/NLog.config">
	/// </code>
	/// <p>
	/// The result is:
	/// </p><img src="examples/targets/Screenshots/RichTextBox/RowColoring.gif" /><img src="examples/targets/Screenshots/RichTextBox/WordColoring.gif" /><p>
	/// To set up the log target programmatically similar to above use code like this:
	/// </p><code lang="C#" source="examples/targets/Configuration API/RichTextBox/Simple/Form1.cs">
	/// </code>
	/// ,
	/// <code lang="C#" source="examples/targets/Configuration API/RichTextBox/RowColoring/Form1.cs">
	/// </code>
	/// for RowColoring,
	/// <code lang="C#" source="examples/targets/Configuration API/RichTextBox/WordColoring/Form1.cs">
	/// </code>
	/// for WordColoring
	/// </example>
	// Token: 0x0200011D RID: 285
	[Target("RichTextBox")]
	public sealed class RichTextBoxTarget : TargetWithLayout
	{
		/// <summary>
		/// Initializes static members of the RichTextBoxTarget class.
		/// </summary>
		/// <remarks>
		/// The default value of the layout is: <code>${longdate}|${level:uppercase=true}|${logger}|${message}</code>
		/// </remarks>
		// Token: 0x06000955 RID: 2389 RVA: 0x000199BC File Offset: 0x00017BBC
		static RichTextBoxTarget()
		{
			List<RichTextBoxRowColoringRule> list = new List<RichTextBoxRowColoringRule>
			{
				new RichTextBoxRowColoringRule("level == LogLevel.Fatal", "White", "Red", FontStyle.Bold),
				new RichTextBoxRowColoringRule("level == LogLevel.Error", "Red", "Empty", FontStyle.Bold | FontStyle.Italic),
				new RichTextBoxRowColoringRule("level == LogLevel.Warn", "Orange", "Empty", FontStyle.Underline),
				new RichTextBoxRowColoringRule("level == LogLevel.Info", "Black", "Empty"),
				new RichTextBoxRowColoringRule("level == LogLevel.Debug", "Gray", "Empty"),
				new RichTextBoxRowColoringRule("level == LogLevel.Trace", "DarkGray", "Empty", FontStyle.Italic)
			};
			RichTextBoxTarget.DefaultRowColoringRules = list.AsReadOnly();
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.RichTextBoxTarget" /> class.
		/// </summary>
		/// <remarks>
		/// The default value of the layout is: <code>${longdate}|${level:uppercase=true}|${logger}|${message}</code>
		/// </remarks>
		// Token: 0x06000956 RID: 2390 RVA: 0x00019A7C File Offset: 0x00017C7C
		public RichTextBoxTarget()
		{
			this.WordColoringRules = new List<RichTextBoxWordColoringRule>();
			this.RowColoringRules = new List<RichTextBoxRowColoringRule>();
			this.ToolWindow = true;
		}

		/// <summary>
		/// Gets the default set of row coloring rules which applies when <see cref="P:NLog.Targets.RichTextBoxTarget.UseDefaultRowColoringRules" /> is set to true.
		/// </summary>
		// Token: 0x170001EA RID: 490
		// (get) Token: 0x06000957 RID: 2391 RVA: 0x00019AA1 File Offset: 0x00017CA1
		// (set) Token: 0x06000958 RID: 2392 RVA: 0x00019AA8 File Offset: 0x00017CA8
		public static ReadOnlyCollection<RichTextBoxRowColoringRule> DefaultRowColoringRules { get; private set; }

		/// <summary>
		/// Gets or sets the Name of RichTextBox to which Nlog will write.
		/// </summary>
		/// <docgen category="Form Options" order="10" />
		// Token: 0x170001EB RID: 491
		// (get) Token: 0x06000959 RID: 2393 RVA: 0x00019AB0 File Offset: 0x00017CB0
		// (set) Token: 0x0600095A RID: 2394 RVA: 0x00019AB8 File Offset: 0x00017CB8
		public string ControlName { get; set; }

		/// <summary>
		/// Gets or sets the name of the Form on which the control is located. 
		/// If there is no open form of a specified name than NLog will create a new one.
		/// </summary>
		/// <docgen category="Form Options" order="10" />
		// Token: 0x170001EC RID: 492
		// (get) Token: 0x0600095B RID: 2395 RVA: 0x00019AC1 File Offset: 0x00017CC1
		// (set) Token: 0x0600095C RID: 2396 RVA: 0x00019AC9 File Offset: 0x00017CC9
		public string FormName { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether to use default coloring rules.
		/// </summary>
		/// <docgen category="Highlighting Options" order="10" />
		// Token: 0x170001ED RID: 493
		// (get) Token: 0x0600095D RID: 2397 RVA: 0x00019AD2 File Offset: 0x00017CD2
		// (set) Token: 0x0600095E RID: 2398 RVA: 0x00019ADA File Offset: 0x00017CDA
		[DefaultValue(false)]
		public bool UseDefaultRowColoringRules { get; set; }

		/// <summary>
		/// Gets the row coloring rules.
		/// </summary>
		/// <docgen category="Highlighting Options" order="10" />
		// Token: 0x170001EE RID: 494
		// (get) Token: 0x0600095F RID: 2399 RVA: 0x00019AE3 File Offset: 0x00017CE3
		// (set) Token: 0x06000960 RID: 2400 RVA: 0x00019AEB File Offset: 0x00017CEB
		[ArrayParameter(typeof(RichTextBoxRowColoringRule), "row-coloring")]
		public IList<RichTextBoxRowColoringRule> RowColoringRules { get; private set; }

		/// <summary>
		/// Gets the word highlighting rules.
		/// </summary>
		/// <docgen category="Highlighting Options" order="10" />
		// Token: 0x170001EF RID: 495
		// (get) Token: 0x06000961 RID: 2401 RVA: 0x00019AF4 File Offset: 0x00017CF4
		// (set) Token: 0x06000962 RID: 2402 RVA: 0x00019AFC File Offset: 0x00017CFC
		[ArrayParameter(typeof(RichTextBoxWordColoringRule), "word-coloring")]
		public IList<RichTextBoxWordColoringRule> WordColoringRules { get; private set; }

		/// <summary>
		/// Gets or sets a value indicating whether the created window will be a tool window.
		/// </summary>
		/// <remarks>
		/// This parameter is ignored when logging to existing form control.
		/// Tool windows have thin border, and do not show up in the task bar.
		/// </remarks>
		/// <docgen category="Form Options" order="10" />
		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x06000963 RID: 2403 RVA: 0x00019B05 File Offset: 0x00017D05
		// (set) Token: 0x06000964 RID: 2404 RVA: 0x00019B0D File Offset: 0x00017D0D
		[DefaultValue(true)]
		public bool ToolWindow { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether the created form will be initially minimized.
		/// </summary>
		/// <remarks>
		/// This parameter is ignored when logging to existing form control.
		/// </remarks>
		/// <docgen category="Form Options" order="10" />
		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x06000965 RID: 2405 RVA: 0x00019B16 File Offset: 0x00017D16
		// (set) Token: 0x06000966 RID: 2406 RVA: 0x00019B1E File Offset: 0x00017D1E
		public bool ShowMinimized { get; set; }

		/// <summary>
		/// Gets or sets the initial width of the form with rich text box.
		/// </summary>
		/// <remarks>
		/// This parameter is ignored when logging to existing form control.
		/// </remarks>
		/// <docgen category="Form Options" order="10" />
		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x06000967 RID: 2407 RVA: 0x00019B27 File Offset: 0x00017D27
		// (set) Token: 0x06000968 RID: 2408 RVA: 0x00019B2F File Offset: 0x00017D2F
		public int Width { get; set; }

		/// <summary>
		/// Gets or sets the initial height of the form with rich text box.
		/// </summary>
		/// <remarks>
		/// This parameter is ignored when logging to existing form control.
		/// </remarks>
		/// <docgen category="Form Options" order="10" />
		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x06000969 RID: 2409 RVA: 0x00019B38 File Offset: 0x00017D38
		// (set) Token: 0x0600096A RID: 2410 RVA: 0x00019B40 File Offset: 0x00017D40
		public int Height { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether scroll bar will be moved automatically to show most recent log entries.
		/// </summary>
		/// <docgen category="Form Options" order="10" />
		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x0600096B RID: 2411 RVA: 0x00019B49 File Offset: 0x00017D49
		// (set) Token: 0x0600096C RID: 2412 RVA: 0x00019B51 File Offset: 0x00017D51
		public bool AutoScroll { get; set; }

		/// <summary>
		/// Gets or sets the maximum number of lines the rich text box will store (or 0 to disable this feature).
		/// </summary>
		/// <remarks>
		/// After exceeding the maximum number, first line will be deleted. 
		/// </remarks>
		/// <docgen category="Form Options" order="10" />
		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x0600096D RID: 2413 RVA: 0x00019B5A File Offset: 0x00017D5A
		// (set) Token: 0x0600096E RID: 2414 RVA: 0x00019B62 File Offset: 0x00017D62
		public int MaxLines { get; set; }

		/// <summary>
		/// Gets or sets the form to log to.
		/// </summary>
		// Token: 0x170001F6 RID: 502
		// (get) Token: 0x0600096F RID: 2415 RVA: 0x00019B6B File Offset: 0x00017D6B
		// (set) Token: 0x06000970 RID: 2416 RVA: 0x00019B73 File Offset: 0x00017D73
		internal Form TargetForm { get; set; }

		/// <summary>
		/// Gets or sets the rich text box to log to.
		/// </summary>
		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x06000971 RID: 2417 RVA: 0x00019B7C File Offset: 0x00017D7C
		// (set) Token: 0x06000972 RID: 2418 RVA: 0x00019B84 File Offset: 0x00017D84
		internal RichTextBox TargetRichTextBox { get; set; }

		// Token: 0x170001F8 RID: 504
		// (get) Token: 0x06000973 RID: 2419 RVA: 0x00019B8D File Offset: 0x00017D8D
		// (set) Token: 0x06000974 RID: 2420 RVA: 0x00019B95 File Offset: 0x00017D95
		internal bool CreatedForm { get; set; }

		/// <summary>
		/// Initializes the target. Can be used by inheriting classes
		/// to initialize logging.
		/// </summary>
		// Token: 0x06000975 RID: 2421 RVA: 0x00019BA0 File Offset: 0x00017DA0
		protected override void InitializeTarget()
		{
			if (this.FormName == null)
			{
				this.FormName = "NLogForm" + Guid.NewGuid().ToString("N");
			}
			Form form = Application.OpenForms[this.FormName];
			if (form != null)
			{
				this.TargetForm = form;
				if (string.IsNullOrEmpty(this.ControlName))
				{
					throw new NLogConfigurationException("Rich text box control name must be specified for " + base.GetType().Name + ".");
				}
				this.CreatedForm = false;
				this.TargetRichTextBox = FormHelper.FindControl<RichTextBox>(this.ControlName, this.TargetForm);
				if (this.TargetRichTextBox == null)
				{
					throw new NLogConfigurationException(string.Concat(new string[]
					{
						"Rich text box control '",
						this.ControlName,
						"' cannot be found on form '",
						this.FormName,
						"'."
					}));
				}
			}
			else
			{
				this.TargetForm = FormHelper.CreateForm(this.FormName, this.Width, this.Height, true, this.ShowMinimized, this.ToolWindow);
				this.TargetRichTextBox = FormHelper.CreateRichTextBox(this.ControlName, this.TargetForm);
				this.CreatedForm = true;
			}
		}

		/// <summary>
		/// Closes the target and releases any unmanaged resources.
		/// </summary>
		// Token: 0x06000976 RID: 2422 RVA: 0x00019CD0 File Offset: 0x00017ED0
		protected override void CloseTarget()
		{
			if (this.CreatedForm)
			{
				this.TargetForm.BeginInvoke(new RichTextBoxTarget.FormCloseDelegate(this.TargetForm.Close));
				this.TargetForm = null;
			}
		}

		/// <summary>
		/// Log message to RichTextBox.
		/// </summary>
		/// <param name="logEvent">The logging event.</param>
		// Token: 0x06000977 RID: 2423 RVA: 0x00019D00 File Offset: 0x00017F00
		protected override void Write(LogEventInfo logEvent)
		{
			RichTextBoxRowColoringRule richTextBoxRowColoringRule = null;
			foreach (RichTextBoxRowColoringRule richTextBoxRowColoringRule2 in this.RowColoringRules)
			{
				if (richTextBoxRowColoringRule2.CheckCondition(logEvent))
				{
					richTextBoxRowColoringRule = richTextBoxRowColoringRule2;
					break;
				}
			}
			if (this.UseDefaultRowColoringRules && richTextBoxRowColoringRule == null)
			{
				foreach (RichTextBoxRowColoringRule richTextBoxRowColoringRule3 in RichTextBoxTarget.DefaultRowColoringRules)
				{
					if (richTextBoxRowColoringRule3.CheckCondition(logEvent))
					{
						richTextBoxRowColoringRule = richTextBoxRowColoringRule3;
						break;
					}
				}
			}
			if (richTextBoxRowColoringRule == null)
			{
				richTextBoxRowColoringRule = RichTextBoxRowColoringRule.Default;
			}
			string text = this.Layout.Render(logEvent);
			this.TargetRichTextBox.BeginInvoke(new RichTextBoxTarget.DelSendTheMessageToRichTextBox(this.SendTheMessageToRichTextBox), new object[]
			{
				text,
				richTextBoxRowColoringRule
			});
		}

		// Token: 0x06000978 RID: 2424 RVA: 0x00019DF0 File Offset: 0x00017FF0
		private static Color GetColorFromString(string color, Color defaultColor)
		{
			if (color == "Empty")
			{
				return defaultColor;
			}
			return Color.FromName(color);
		}

		// Token: 0x06000979 RID: 2425 RVA: 0x00019E08 File Offset: 0x00018008
		private void SendTheMessageToRichTextBox(string logMessage, RichTextBoxRowColoringRule rule)
		{
			RichTextBox targetRichTextBox = this.TargetRichTextBox;
			int length = targetRichTextBox.Text.Length;
			targetRichTextBox.SelectionStart = length;
			targetRichTextBox.SelectionBackColor = RichTextBoxTarget.GetColorFromString(rule.BackgroundColor, targetRichTextBox.BackColor);
			targetRichTextBox.SelectionColor = RichTextBoxTarget.GetColorFromString(rule.FontColor, targetRichTextBox.ForeColor);
			targetRichTextBox.SelectionFont = new Font(targetRichTextBox.SelectionFont, targetRichTextBox.SelectionFont.Style ^ rule.Style);
			targetRichTextBox.AppendText(logMessage + "\n");
			targetRichTextBox.SelectionLength = targetRichTextBox.Text.Length - targetRichTextBox.SelectionStart;
			foreach (RichTextBoxWordColoringRule richTextBoxWordColoringRule in this.WordColoringRules)
			{
				MatchCollection matchCollection = richTextBoxWordColoringRule.CompiledRegex.Matches(targetRichTextBox.Text, length);
				foreach (object obj in matchCollection)
				{
					Match match = (Match)obj;
					targetRichTextBox.SelectionStart = match.Index;
					targetRichTextBox.SelectionLength = match.Length;
					targetRichTextBox.SelectionBackColor = RichTextBoxTarget.GetColorFromString(richTextBoxWordColoringRule.BackgroundColor, targetRichTextBox.BackColor);
					targetRichTextBox.SelectionColor = RichTextBoxTarget.GetColorFromString(richTextBoxWordColoringRule.FontColor, targetRichTextBox.ForeColor);
					targetRichTextBox.SelectionFont = new Font(targetRichTextBox.SelectionFont, targetRichTextBox.SelectionFont.Style ^ richTextBoxWordColoringRule.Style);
				}
			}
			if (this.MaxLines > 0)
			{
				this.lineCount++;
				if (this.lineCount > this.MaxLines)
				{
					int firstCharIndexFromLine = targetRichTextBox.GetFirstCharIndexFromLine(1);
					targetRichTextBox.Select(0, firstCharIndexFromLine);
					targetRichTextBox.SelectedText = string.Empty;
					this.lineCount--;
				}
			}
			if (this.AutoScroll)
			{
				targetRichTextBox.Select(targetRichTextBox.TextLength, 0);
				targetRichTextBox.ScrollToCaret();
			}
		}

		// Token: 0x040002EB RID: 747
		private int lineCount;

		// Token: 0x0200011E RID: 286
		// (Invoke) Token: 0x0600097B RID: 2427
		private delegate void DelSendTheMessageToRichTextBox(string logMessage, RichTextBoxRowColoringRule rule);

		// Token: 0x0200011F RID: 287
		// (Invoke) Token: 0x0600097F RID: 2431
		private delegate void FormCloseDelegate();
	}
}
