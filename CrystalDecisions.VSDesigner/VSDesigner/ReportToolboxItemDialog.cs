using System;
using System.ComponentModel.Design;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.Design;
using CrystalDecisions.CrystalReports.Engine;
using EnvDTE;

namespace CrystalDecisions.VSDesigner
{
	// Token: 0x0200001C RID: 28
	internal partial class ReportToolboxItemDialog : DesignTimeForm
	{
		// Token: 0x060000D7 RID: 215 RVA: 0x00006B44 File Offset: 0x00005B44
		public ReportToolboxItemDialog(Project currentProject, IDesignerHost currentDesignerHost)
		{
			this.currentProject = currentProject;
			this.currentDesignerHost = currentDesignerHost;
			try
			{
				this.isLocal = ((int)currentProject.Properties.Item("ProjectType").Value == 0);
			}
			catch
			{
			}
			IUIService iuiservice = (IUIService)this.GetService(typeof(IUIService));
			if (iuiservice != null)
			{
				Font font = iuiservice.Styles["DialogFont"] as Font;
				if (font != null)
				{
					this.Font = font;
				}
			}
			base.AutoScale = true;
			this.InitForm();
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x00006C0C File Offset: 0x00005C0C
		protected override object GetService(Type type)
		{
			object service;
			if (this.currentDesignerHost != null)
			{
				service = this.currentDesignerHost.GetService(type);
			}
			else
			{
				service = base.GetService(type);
			}
			return service;
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x060000D9 RID: 217 RVA: 0x00006C44 File Offset: 0x00005C44
		public ReportDocument ReportInstance
		{
			get
			{
				return this.reportInstance;
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x060000DA RID: 218 RVA: 0x00006C5C File Offset: 0x00005C5C
		public object CachedInstance
		{
			get
			{
				return this.cachedInstance;
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x060000DB RID: 219 RVA: 0x00006C74 File Offset: 0x00005C74
		public bool IsCached
		{
			get
			{
				return this.cachedCB.Checked && this.cachedCB.Enabled;
			}
		}

		// Token: 0x060000DC RID: 220 RVA: 0x00006CA4 File Offset: 0x00005CA4
		private void InitForm()
		{
			int num = 0;
			Label label = new Label();
			Label label2 = new Label();
			Label label3 = new Label();
			Button button = new Button();
			this.reportCombo = new ReportComboBox(this.currentProject);
			this.cachedCB = new CheckBox();
			this.OKButton = new Button();
			base.StartPosition = FormStartPosition.CenterScreen;
			this.AutoScaleBaseSize = new Size(5, 13);
			this.Text = VSShellSys.GetString("IDS_REPORTTOOLBOX_DIALOG_TITLE");
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MinimizeBox = false;
			base.MaximizeBox = false;
			base.Icon = null;
			num += 10;
			label.Location = new Point(15, num);
			label.Size = new Size(350, 50);
			label.Text = VSShellSys.GetString("IDS_REPORTTOOLBOX_MESSAGE");
			label.FlatStyle = FlatStyle.System;
			num += 65;
			label2.Location = new Point(25, num + 3);
			label2.Size = new Size(53, 30);
			label2.Text = VSShellSys.GetString("IDS_REPORTTOOLBOX_NAME");
			label2.UseMnemonic = true;
			this.reportCombo.Location = new Point(80, num);
			this.reportCombo.Size = new Size(255, 30);
			this.reportCombo.DropDownStyle = ComboBoxStyle.DropDownList;
			this.reportCombo.SelectedIndex = this.reportCombo.Count - 1;
			this.reportCombo.TextChanged += this.OnReportNameChanged;
			this.reportCombo.SelectedIndexChanged += this.OnReportNameChanged;
			num += 40;
			label3.Location = new Point(15, num);
			label3.Size = new Size(350, 50);
			label3.Text = VSShellSys.GetString("IDS_REPORTTOOLBOX_HELP");
			label3.FlatStyle = FlatStyle.System;
			num += 55;
			if (!this.isLocal)
			{
				this.cachedCB.Location = new Point(35, num);
				this.cachedCB.Size = new Size(300, 40);
				this.cachedCB.Text = VSShellSys.GetString("IDS_REPORTTOOLBOX_USECACHEDREPORT");
				if (this.reportCombo.SelectedIndex == 0)
				{
					this.cachedCB.Enabled = false;
					this.cachedCB.Checked = false;
				}
				else
				{
					this.cachedCB.Enabled = true;
					this.cachedCB.Checked = true;
				}
				num += 50;
			}
			this.OKButton.Location = new Point(115, num);
			this.OKButton.Text = VSShellSys.GetString("IDS_OKAY");
			this.OKButton.DialogResult = DialogResult.OK;
			this.OKButton.Size = new Size(100, 25);
			this.OKButton.Click += this.OnClickOKButton;
			base.AcceptButton = this.OKButton;
			button.Location = new Point(220, num);
			button.Text = VSShellSys.GetString("IDS_CANCEL");
			button.DialogResult = DialogResult.Cancel;
			button.Size = new Size(100, 25);
			base.CancelButton = button;
			num += 65;
			base.Size = new Size(380, num);
			base.Controls.Clear();
			base.Controls.AddRange(new Control[]
			{
				label,
				label2,
				this.reportCombo,
				label3,
				this.OKButton,
				button
			});
			if (!this.isLocal)
			{
				base.Controls.Add(this.cachedCB);
			}
		}

		// Token: 0x060000DD RID: 221 RVA: 0x00007068 File Offset: 0x00006068
		private bool CreateReportInstance()
		{
			this.reportInstance = null;
			string reportName = this.reportCombo.ReportName;
			bool result;
			if (reportName == null || reportName.Length == 0)
			{
				result = false;
			}
			else
			{
				try
				{
					if (reportName.CompareTo(ReportToolboxItemDialog.ReportDocumentClassName) == 0)
					{
						this.reportInstance = new ReportDocument();
					}
					else
					{
						Type type = this.currentDesignerHost.GetType(reportName);
						if (null == type)
						{
							MessageBox.Show(this, VSShellSys.GetString("IDS_NOTREPORTTYPE"), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
						}
						object obj = Activator.CreateInstance(type);
						if (null == obj)
						{
							MessageBox.Show(this, VSShellSys.GetString("IDS_CANNOTINITIALIZE"), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
						}
						else if (!(obj is ReportDocument))
						{
							MessageBox.Show(this, VSShellSys.GetString("IDS_NOTREPORTTYPE"), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
						}
						this.reportInstance = (ReportDocument)obj;
					}
					if (this.IsCached)
					{
						object obj2 = null;
						int num = reportName.LastIndexOf('.');
						string typeName = reportName.Insert(num + 1, ReportToolboxItemDialog.CacheReportPrefix);
						Type type2 = this.currentDesignerHost.GetType(typeName);
						if (null == type2)
						{
							MessageBox.Show(this, VSShellSys.GetString("IDS_NOCACHEDTYPEAVAILABLE"), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
						}
						else
						{
							obj2 = Activator.CreateInstance(type2);
							if (null == obj2)
							{
								MessageBox.Show(this, VSShellSys.GetString("IDS_CANNOTINITIALIZE"), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Hand);
							}
						}
						this.cachedInstance = obj2;
					}
				}
				catch
				{
				}
				result = (null != this.reportInstance);
			}
			return result;
		}

		// Token: 0x060000DE RID: 222 RVA: 0x00007254 File Offset: 0x00006254
		private void OnClickOKButton(object sender, EventArgs eevent)
		{
			if (!this.CreateReportInstance())
			{
				base.DialogResult = DialogResult.None;
			}
		}

		// Token: 0x060000DF RID: 223 RVA: 0x00007278 File Offset: 0x00006278
		private void OnReportNameChanged(object sender, EventArgs e)
		{
			if (!this.isLocal)
			{
				if (this.reportCombo.SelectedIndex == 0)
				{
					this.cachedCB.Enabled = false;
					this.cachedCB.Checked = false;
				}
				else
				{
					this.cachedCB.Enabled = true;
					this.cachedCB.Checked = true;
				}
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x060000E0 RID: 224 RVA: 0x000072E8 File Offset: 0x000062E8
		protected override string HelpKeyword
		{
			get
			{
				return "crystaldecisions.vsdesigner.10.2.addreportdocumentdialogbox";
			}
		}

		// Token: 0x04000139 RID: 313
		private static string ReportDocumentClassName = typeof(ReportDocument).ToString();

		// Token: 0x0400013A RID: 314
		internal static string CacheReportPrefix = "Cached";

		// Token: 0x0400013B RID: 315
		private ReportDocument reportInstance = null;

		// Token: 0x0400013C RID: 316
		private object cachedInstance = null;

		// Token: 0x0400013D RID: 317
		private ReportComboBox reportCombo;

		// Token: 0x0400013E RID: 318
		private Button OKButton;

		// Token: 0x0400013F RID: 319
		private CheckBox cachedCB;

		// Token: 0x04000140 RID: 320
		private Project currentProject;

		// Token: 0x04000141 RID: 321
		private IDesignerHost currentDesignerHost;

		// Token: 0x04000142 RID: 322
		private bool isLocal;
	}
}
