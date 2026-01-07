using System;
using System.Drawing;
using System.Windows.Forms;

namespace Janus.Windows.ExplorerBar.Design
{
	// Token: 0x0200004F RID: 79
	internal partial class JNSI : Form
	{
		// Token: 0x06000551 RID: 1361 RVA: 0x000210E8 File Offset: 0x0001F2E8
		public JNSI()
		{
			this.a = new TextBox();
			this.a = new Label();
			this.a = new Button();
			this.b = new Button();
			base.SuspendLayout();
			this.a.Location = new Point(12, 32);
			this.a.Name = global::a.a("ᓝᓡᓝᒵᓊᓢᓘᓞᓝᒷᓊᓖᓎ");
			this.a.Size = new Size(256, 20);
			this.a.TabIndex = 0;
			this.a.Text = global::a.a("");
			this.a.AutoSize = true;
			this.a.Location = new Point(8, 8);
			this.a.Name = global::a.a("ᓕᓊᓋᓎᓕᒚ");
			this.a.Size = new Size(262, 13);
			this.a.TabIndex = 1;
			this.a.Text = global::a.a("ᒮᓗᓝᓎᓛᒉᓝᓑᓎᒉᓔᓎᓢᒉᓘᓏᒉᓝᓑᓎᒉᓕᓊᓢᓘᓞᓝᒉᓒᓗᒉᓝᓑᓎᒉᒵᓊᓢᓘᓞᓝᓜᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒗ");
			this.a.DialogResult = DialogResult.OK;
			this.a.Location = new Point(108, 60);
			this.a.Name = global::a.a("ᓋᓝᓗᒸᒴ");
			this.a.Size = new Size(80, 24);
			this.a.TabIndex = 2;
			this.a.Text = global::a.a("ᒸᒴ");
			this.a.Click += this.a;
			this.b.DialogResult = DialogResult.Cancel;
			this.b.Location = new Point(192, 60);
			this.b.Name = global::a.a("ᓋᓝᓗᒬᓊᓗᓌᓎᓕ");
			this.b.Size = new Size(80, 24);
			this.b.TabIndex = 3;
			this.b.Text = global::a.a("ᒬᓊᓗᓌᓎᓕ");
			this.b.Click += this.b;
			base.AcceptButton = this.a;
			base.CancelButton = this.b;
			base.ClientSize = new Size(280, 89);
			base.Controls.AddRange(new Control[]
			{
				this.b,
				this.a,
				this.a,
				this.a
			});
			base.Name = global::a.a("ᒵᓊᓢᓘᓞᓝᒷᓊᓖᓎᒭᓒᓊᓕᓘᓐ");
			this.Text = global::a.a("ᒮᓡᓙᓕᓘᓛᓎᓛᒫᓊᓛᒉᒬᓘᓗᓝᓛᓘᓕ");
			base.ResumeLayout(false);
		}

		// Token: 0x06000552 RID: 1362 RVA: 0x00021386 File Offset: 0x0001F586
		public string a()
		{
			return this.a.Text;
		}

		// Token: 0x06000553 RID: 1363 RVA: 0x00021393 File Offset: 0x0001F593
		public void a(string A_1)
		{
			this.a.Text = A_1;
		}

		// Token: 0x06000554 RID: 1364 RVA: 0x000213A1 File Offset: 0x0001F5A1
		private void a(object A_1, EventArgs A_2)
		{
			base.Close();
		}

		// Token: 0x06000555 RID: 1365 RVA: 0x000213A9 File Offset: 0x0001F5A9
		private void b(object A_1, EventArgs A_2)
		{
			base.Close();
		}

		// Token: 0x040002B5 RID: 693
		private TextBox a;

		// Token: 0x040002B6 RID: 694
		private Label a;

		// Token: 0x040002B7 RID: 695
		private Button a;

		// Token: 0x040002B8 RID: 696
		private Button b;
	}
}
