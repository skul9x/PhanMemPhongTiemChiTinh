namespace Crownwood.Magic.Forms
{
	// Token: 0x0200007F RID: 127
	public partial class WizardDialog : global::System.Windows.Forms.Form
	{
		// Token: 0x060006F5 RID: 1781 RVA: 0x00023725 File Offset: 0x00022725
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060006F6 RID: 1782 RVA: 0x00023744 File Offset: 0x00022744
		private void InitializeComponent()
		{
			global::System.Resources.ResourceManager resourceManager = new global::System.Resources.ResourceManager(typeof(global::Crownwood.Magic.Forms.WizardDialog));
			this.wizardControl = new global::Crownwood.Magic.Controls.WizardControl();
			base.SuspendLayout();
			this.wizardControl.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.wizardControl.Name = "wizardControl";
			this.wizardControl.Picture = (global::System.Drawing.Bitmap)resourceManager.GetObject("wizardControl.Picture");
			this.wizardControl.SelectedIndex = -1;
			this.wizardControl.Size = new global::System.Drawing.Size(416, 285);
			this.wizardControl.TabIndex = 0;
			this.wizardControl.CancelClick += new global::System.EventHandler(this.OnCancelClick);
			this.wizardControl.CloseClick += new global::System.EventHandler(this.OnCloseClick);
			this.wizardControl.NextClick += new global::System.ComponentModel.CancelEventHandler(this.OnNextClick);
			this.wizardControl.FinishClick += new global::System.EventHandler(this.OnFinishClick);
			this.wizardControl.WizardPageEnter += new global::Crownwood.Magic.Controls.WizardControl.WizardPageHandler(this.OnWizardPageEnter);
			this.wizardControl.BackClick += new global::System.ComponentModel.CancelEventHandler(this.OnBackClick);
			this.wizardControl.HelpClick += new global::System.EventHandler(this.OnHelpClick);
			this.wizardControl.WizardPageLeave += new global::Crownwood.Magic.Controls.WizardControl.WizardPageHandler(this.OnWizardPageLeave);
			this.wizardControl.WizardCaptionTitleChanged += new global::System.EventHandler(this.OnWizardCaptionTitleChanged);
			this.wizardControl.SelectionChanged += new global::System.EventHandler(this.OnSelectionChanged);
			this.wizardControl.UpdateClick += new global::System.EventHandler(this.OnUpdateClick);
			this.AutoScaleBaseSize = new global::System.Drawing.Size(5, 13);
			base.ClientSize = new global::System.Drawing.Size(416, 285);
			base.Controls.AddRange(new global::System.Windows.Forms.Control[]
			{
				this.wizardControl
			});
			base.Name = "WizardDialog";
			this.Text = "Wizard Dialog";
			base.ResumeLayout(false);
		}

		// Token: 0x040002BA RID: 698
		protected global::Crownwood.Magic.Controls.WizardControl wizardControl;

		// Token: 0x040002BB RID: 699
		private global::System.ComponentModel.Container components = null;
	}
}
