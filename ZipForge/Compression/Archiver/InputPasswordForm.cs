using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace ComponentAce.Compression.Archiver
{
	// Token: 0x0200001E RID: 30
	public partial class InputPasswordForm : Form
	{
		// Token: 0x06000162 RID: 354 RVA: 0x00008CA2 File Offset: 0x00007CA2
		public InputPasswordForm()
		{
			this.a();
		}

		// Token: 0x06000164 RID: 356 RVA: 0x00008CD0 File Offset: 0x00007CD0
		internal void a()
		{
			this.a = new TextBox();
			this.e = new CheckBox();
			this.b = new TextBox();
			this.c = new Button();
			this.d = new Button();
			this.f = new Label();
			base.SuspendLayout();
			this.a.AutoSize = false;
			this.a.Location = new Point(8, 96);
			this.a.Name = "passwordBox1";
			this.a.Size = new Size(176, 24);
			this.a.TabIndex = 0;
			this.a.Text = "";
			this.e.Location = new Point(8, 64);
			this.e.Name = "visiblePasswordCheckBox";
			this.e.Size = new Size(176, 24);
			this.e.TabIndex = 1;
			this.e.Text = "Visible password";
			this.e.CheckedChanged += this.a;
			this.b.AutoSize = false;
			this.b.Location = new Point(8, 136);
			this.b.Name = "passwordBox2";
			this.b.Size = new Size(176, 24);
			this.b.TabIndex = 0;
			this.b.Text = "";
			this.c.DialogResult = DialogResult.OK;
			this.c.Location = new Point(8, 176);
			this.c.Name = "acceptButton";
			this.c.Size = new Size(80, 24);
			this.c.TabIndex = 2;
			this.c.Text = "Accept";
			this.c.Click += this.c;
			this.d.DialogResult = DialogResult.Cancel;
			this.d.Location = new Point(104, 176);
			this.d.Name = "cancelButton";
			this.d.Size = new Size(80, 24);
			this.d.TabIndex = 2;
			this.d.Text = "Cancel";
			this.f.Location = new Point(8, 8);
			this.f.Name = "promptLabel";
			this.f.Size = new Size(176, 40);
			this.f.TabIndex = 3;
			this.f.Text = "Type password";
			base.AcceptButton = this.c;
			this.AutoScaleBaseSize = new Size(5, 13);
			base.CancelButton = this.d;
			base.ClientSize = new Size(202, 223);
			base.Controls.Add(this.f);
			base.Controls.Add(this.c);
			base.Controls.Add(this.e);
			base.Controls.Add(this.a);
			base.Controls.Add(this.b);
			base.Controls.Add(this.d);
			base.MaximizeBox = false;
			this.MaximumSize = new Size(210, 250);
			this.MinimumSize = new Size(210, 250);
			base.Name = "InputPasswordForm";
			this.Text = "InputPasswordForm";
			base.Load += this.b;
			base.ResumeLayout(false);
		}

		// Token: 0x06000165 RID: 357 RVA: 0x0000908C File Offset: 0x0000808C
		internal void a(object A_0, EventArgs A_1)
		{
			if (this.e.Checked)
			{
				this.b.Text = "";
				this.b.Visible = false;
				this.a.PasswordChar = '\0';
				return;
			}
			this.a.PasswordChar = '*';
			this.b.Visible = true;
		}

		// Token: 0x06000166 RID: 358 RVA: 0x000090E8 File Offset: 0x000080E8
		internal void b(object A_0, EventArgs A_1)
		{
			this.e.Checked = false;
			this.Password = "";
			this.a.Text = "";
			this.b.Text = "";
			this.a.PasswordChar = '*';
			this.b.PasswordChar = '*';
			base.ActiveControl = this.a;
		}

		// Token: 0x06000167 RID: 359 RVA: 0x00009154 File Offset: 0x00008154
		internal void c(object A_0, EventArgs A_1)
		{
			if (this.e.Checked)
			{
				this.Password = this.a.Text;
				base.DialogResult = DialogResult.OK;
				return;
			}
			if (this.a.Text.Equals(this.b.Text))
			{
				this.Password = this.a.Text;
				base.DialogResult = DialogResult.OK;
				return;
			}
			base.DialogResult = DialogResult.None;
			MessageBox.Show(this, "Type same password in both input fields!", "Invalid password!", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			base.ActiveControl = this.a;
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000169 RID: 361 RVA: 0x000091F2 File Offset: 0x000081F2
		// (set) Token: 0x06000168 RID: 360 RVA: 0x000091E4 File Offset: 0x000081E4
		public string Prompt
		{
			get
			{
				return this.f.Text;
			}
			set
			{
				this.f.Text = value;
			}
		}

		// Token: 0x040000D0 RID: 208
		internal TextBox a;

		// Token: 0x040000D1 RID: 209
		internal TextBox b;

		// Token: 0x040000D2 RID: 210
		internal Button c;

		// Token: 0x040000D3 RID: 211
		internal Button d;

		// Token: 0x040000D4 RID: 212
		internal CheckBox e;

		// Token: 0x040000D5 RID: 213
		internal Label f;

		// Token: 0x040000D7 RID: 215
		public string Password;
	}
}
