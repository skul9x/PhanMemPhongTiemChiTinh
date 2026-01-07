using System;
using System.ComponentModel;
using System.Drawing;
using System.Security.Permissions;
using System.Windows.Forms;
using Janus.Windows.EditControls;

namespace Janus.Windows.UI.CommandBars
{
	// Token: 0x0200013D RID: 317
	public partial class NameCommandBarForm : Form
	{
		// Token: 0x06001CC2 RID: 7362 RVA: 0x000B6B7A File Offset: 0x000B4D7A
		public NameCommandBarForm()
		{
			this.a();
		}

		// Token: 0x06001CC4 RID: 7364 RVA: 0x000B6BA8 File Offset: 0x000B4DA8
		private void a()
		{
			this.btnOK = new UIButton();
			this.btnCancel = new UIButton();
			this.label1 = new Label();
			this.txtName = new TextBox();
			base.SuspendLayout();
			this.btnOK.DialogResult = DialogResult.OK;
			this.btnOK.Location = new Point(100, 48);
			this.btnOK.Name = global::a.a("ᓋᓝᓗᒸᒴ");
			this.btnOK.Size = new Size(75, 23);
			this.btnOK.TabIndex = 2;
			this.btnOK.Text = global::a.a("ᒸᒴ");
			this.btnOK.Click += this.a;
			this.btnCancel.DialogResult = DialogResult.Cancel;
			this.btnCancel.Location = new Point(184, 48);
			this.btnCancel.Name = global::a.a("ᓋᓝᓗᒬᓊᓗᓌᓎᓕ");
			this.btnCancel.Size = new Size(75, 23);
			this.btnCancel.TabIndex = 3;
			this.btnCancel.Text = global::a.a("ᒬᓊᓗᓌᓎᓕ");
			this.label1.AutoSize = true;
			this.label1.FlatStyle = FlatStyle.System;
			this.label1.Location = new Point(4, 4);
			this.label1.Name = global::a.a("ᓕᓊᓋᓎᓕᒚ");
			this.label1.Size = new Size(75, 13);
			this.label1.TabIndex = 0;
			this.label1.Text = global::a.a("ᒏᒽᓘᓘᓕᓋᓊᓛᒉᓗᓊᓖᓎᒣ");
			this.txtName.Location = new Point(4, 20);
			this.txtName.Name = global::a.a("ᓝᓡᓝᒷᓊᓖᓎ");
			this.txtName.Size = new Size(256, 20);
			this.txtName.TabIndex = 1;
			base.AcceptButton = this.btnOK;
			base.CancelButton = this.btnCancel;
			base.ClientSize = new Size(264, 76);
			base.Controls.Add(this.txtName);
			base.Controls.Add(this.label1);
			base.Controls.Add(this.btnOK);
			base.Controls.Add(this.btnCancel);
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = global::a.a("ᒷᓊᓖᓎᒬᓘᓖᓖᓊᓗᓍᒫᓊᓛᒯᓘᓛᓖ");
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.CenterParent;
			this.Text = global::a.a("ᒷᓎᓠᒉᒽᓘᓘᓕᓋᓊᓛ");
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x170004E3 RID: 1251
		// (get) Token: 0x06001CC5 RID: 7365 RVA: 0x000B6E52 File Offset: 0x000B5052
		// (set) Token: 0x06001CC6 RID: 7366 RVA: 0x000B6E5F File Offset: 0x000B505F
		[Localizable(true)]
		public string ToolbarName
		{
			get
			{
				return this.txtName.Text;
			}
			set
			{
				this.txtName.Text = value;
			}
		}

		// Token: 0x06001CC7 RID: 7367 RVA: 0x000B6E6D File Offset: 0x000B506D
		internal UICommandBar b()
		{
			return this.a;
		}

		// Token: 0x06001CC8 RID: 7368 RVA: 0x000B6E75 File Offset: 0x000B5075
		internal void a(UICommandBar A_1)
		{
			this.a = A_1;
		}

		// Token: 0x170004E4 RID: 1252
		// (get) Token: 0x06001CC9 RID: 7369 RVA: 0x000B6E7E File Offset: 0x000B507E
		public UICommandManager CommandManager
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x06001CCA RID: 7370 RVA: 0x000B6E86 File Offset: 0x000B5086
		internal string c()
		{
			if (this.CommandManager != null)
			{
				return this.CommandManager.BuiltInTexts[CommandsBuiltInText.DuplicatedNameErrorMessage];
			}
			return global::a.a("ᒪᒉᓝᓘᓘᓕᓋᓊᓛᒉᓗᓊᓖᓎᓍᒉᒐᓤᒙᓦᒐᒉᓊᓕᓛᓎᓊᓍᓢᒉᓎᓡᓒᓜᓝᒗᒉᒹᓕᓎᓊᓜᓎᒉᓝᓢᓙᓎᒉᓊᓗᓘᓝᓑᓎᓛᒉᓗᓊᓖᓎᒗ");
		}

		// Token: 0x06001CCB RID: 7371 RVA: 0x000B6EAD File Offset: 0x000B50AD
		[SecurityPermission(SecurityAction.LinkDemand, UnmanagedCode = true)]
		protected override void WndProc(ref Message m)
		{
			if (m.Msg == 28 && m.WParam != IntPtr.Zero)
			{
				base.BringToFront();
			}
			base.WndProc(ref m);
		}

		// Token: 0x06001CCC RID: 7372 RVA: 0x000B6ED8 File Offset: 0x000B50D8
		protected override void OnLoad(EventArgs e)
		{
			if (base.DesignMode)
			{
				return;
			}
			base.OnLoad(e);
			if (this.a != null)
			{
				this.txtName.Text = this.a.Key;
				return;
			}
			if (this.ToolbarName.Length <= 0)
			{
				string text = global::a.a("ᒬᓞᓜᓝᓘᓖᒉᒚ");
				int num = 0;
				while (!this.CommandManager.a(null, text))
				{
					num++;
					text = global::a.a("ᒬᓞᓜᓝᓘᓖᒉ") + num;
				}
				this.txtName.Text = text;
			}
		}

		// Token: 0x06001CCD RID: 7373 RVA: 0x000B6F66 File Offset: 0x000B5166
		internal string d()
		{
			if (this.CommandManager != null)
			{
				return this.CommandManager.BuiltInTexts[CommandsBuiltInText.EmptyNameErrorMessage];
			}
			return global::a.a("ᒽᓑᓎᒉᓝᓘᓘᓕᓋᓊᓛᒉᓗᓊᓖᓎᒉᓌᓊᓗᓗᓘᓝᒉᓋᓎᒉᓋᓕᓊᓗᓔᒗᒉᒹᓕᓎᓊᓜᓎᒉᓝᓢᓙᓎᒉᓊᒉᓗᓊᓖᓎ");
		}

		// Token: 0x06001CCE RID: 7374 RVA: 0x000B6F90 File Offset: 0x000B5190
		private void a(object A_1, EventArgs A_2)
		{
			string caption = global::a.a("");
			if (this.CommandManager.z() != null)
			{
				caption = this.CommandManager.z().Text;
			}
			if (this.txtName.Text.Length == 0)
			{
				MessageBox.Show(this, this.d(), caption, MessageBoxButtons.OK, MessageBoxIcon.Hand);
				JNSBD.a(this.txtName);
				return;
			}
			if (!this.CommandManager.a(this.a, this.txtName.Text))
			{
				if (this.c().IndexOf(global::a.a("ᓤᒙᓦ")) >= 0)
				{
					MessageBox.Show(this, string.Format(this.c(), this.txtName.Text), caption, MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
				else
				{
					MessageBox.Show(this, this.c(), caption, MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
				JNSBD.a(this.txtName);
				this.txtName.SelectAll();
				return;
			}
			if (this.a == null)
			{
				this.a = new UICommandBar();
				if (!this.CommandManager.J())
				{
					this.a.AllowDelete = true;
					this.a.AllowRename = true;
				}
			}
			this.a.Key = this.txtName.Text;
			this.a.Text = this.txtName.Text;
			this.a.Name = this.txtName.Text;
			if (this.a.CommandManager == null)
			{
				this.CommandManager.CommandBars.Add(this.a);
			}
			base.DialogResult = DialogResult.OK;
		}

		// Token: 0x04000C3E RID: 3134
		public UIButton btnOK;

		// Token: 0x04000C3F RID: 3135
		public UIButton btnCancel;

		// Token: 0x04000C40 RID: 3136
		public Label label1;

		// Token: 0x04000C41 RID: 3137
		public TextBox txtName;

		// Token: 0x04000C42 RID: 3138
		private UICommandBar a;

		// Token: 0x04000C43 RID: 3139
		internal UICommandManager a;
	}
}
