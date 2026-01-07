using System;
using System.ComponentModel;
using System.Windows.Forms;
using NLog.Config;
using NLog.Internal;

namespace NLog.Targets
{
	/// <summary>
	/// Logs text to Windows.Forms.Control.Text property control of specified Name.
	/// </summary>
	/// <example>
	/// <p>
	/// To set up the target in the <a href="config.html">configuration file</a>, 
	/// use the following syntax:
	/// </p>
	/// <code lang="XML" source="examples/targets/Configuration File/FormControl/NLog.config" />
	/// <p>
	/// The result is:
	/// </p>
	/// <img src="examples/targets/Screenshots/FormControl/FormControl.gif" />
	/// <p>
	/// To set up the log target programmatically similar to above use code like this:
	/// </p>
	/// <code lang="C#" source="examples/targets/Configuration API/FormControl/Form1.cs" />,
	/// </example>
	// Token: 0x0200010D RID: 269
	[Target("FormControl")]
	public sealed class FormControlTarget : TargetWithLayout
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.FormControlTarget" /> class.
		/// </summary>
		/// <remarks>
		/// The default value of the layout is: <code>${longdate}|${level:uppercase=true}|${logger}|${message}</code>
		/// </remarks>
		// Token: 0x060008B9 RID: 2233 RVA: 0x00018147 File Offset: 0x00016347
		public FormControlTarget()
		{
			this.Append = true;
		}

		/// <summary>
		/// Gets or sets the name of control to which NLog will log write log text.
		/// </summary>
		/// <docgen category="Form Options" order="10" />
		// Token: 0x170001BB RID: 443
		// (get) Token: 0x060008BA RID: 2234 RVA: 0x00018156 File Offset: 0x00016356
		// (set) Token: 0x060008BB RID: 2235 RVA: 0x0001815E File Offset: 0x0001635E
		[RequiredParameter]
		public string ControlName { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether log text should be appended to the text of the control instead of overwriting it. </summary>
		/// <docgen category="Form Options" order="10" />
		// Token: 0x170001BC RID: 444
		// (get) Token: 0x060008BC RID: 2236 RVA: 0x00018167 File Offset: 0x00016367
		// (set) Token: 0x060008BD RID: 2237 RVA: 0x0001816F File Offset: 0x0001636F
		[DefaultValue(true)]
		public bool Append { get; set; }

		/// <summary>
		/// Gets or sets the name of the Form on which the control is located.
		/// </summary>
		/// <docgen category="Form Options" order="10" />
		// Token: 0x170001BD RID: 445
		// (get) Token: 0x060008BE RID: 2238 RVA: 0x00018178 File Offset: 0x00016378
		// (set) Token: 0x060008BF RID: 2239 RVA: 0x00018180 File Offset: 0x00016380
		public string FormName { get; set; }

		/// <summary>
		/// Log message to control.
		/// </summary>
		/// <param name="logEvent">
		/// The logging event.
		/// </param>
		// Token: 0x060008C0 RID: 2240 RVA: 0x0001818C File Offset: 0x0001638C
		protected override void Write(LogEventInfo logEvent)
		{
			string logMessage = this.Layout.Render(logEvent);
			this.FindControlAndSendTheMessage(logMessage);
		}

		// Token: 0x060008C1 RID: 2241 RVA: 0x000181B0 File Offset: 0x000163B0
		private void FindControlAndSendTheMessage(string logMessage)
		{
			Form form = null;
			if (Form.ActiveForm != null)
			{
				form = Form.ActiveForm;
			}
			if (Application.OpenForms[this.FormName] != null)
			{
				form = Application.OpenForms[this.FormName];
			}
			if (form == null)
			{
				return;
			}
			Control control = FormHelper.FindControl(this.ControlName, form);
			if (control == null)
			{
				return;
			}
			control.Invoke(new FormControlTarget.DelSendTheMessageToFormControl(this.SendTheMessageToFormControl), new object[]
			{
				control,
				logMessage
			});
		}

		// Token: 0x060008C2 RID: 2242 RVA: 0x00018227 File Offset: 0x00016427
		private void SendTheMessageToFormControl(Control ctrl, string logMessage)
		{
			if (this.Append)
			{
				ctrl.Text += logMessage;
				return;
			}
			ctrl.Text = logMessage;
		}

		// Token: 0x0200010E RID: 270
		// (Invoke) Token: 0x060008C4 RID: 2244
		private delegate void DelSendTheMessageToFormControl(Control ctrl, string logMessage);
	}
}
