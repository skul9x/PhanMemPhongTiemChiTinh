using System;
using System.Drawing;
using System.Windows.Forms;

namespace Janus.Windows.TimeLine.Design
{
	// Token: 0x02000052 RID: 82
	internal partial class JNSJ : Form
	{
		// Token: 0x06000859 RID: 2137 RVA: 0x000310D0 File Offset: 0x0002F2D0
		public JNSJ()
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
			this.Text = global::a.a("ᒽᓒᓖᓎᒵᓒᓗᓎᒉᒬᓘᓗᓝᓛᓘᓕ");
			base.ResumeLayout(false);
		}

		// Token: 0x0600085A RID: 2138 RVA: 0x0003136E File Offset: 0x0002F56E
		public string a()
		{
			return this.a.Text;
		}

		// Token: 0x0600085B RID: 2139 RVA: 0x0003137B File Offset: 0x0002F57B
		public void a(string A_1)
		{
			this.a.Text = A_1;
		}

		// Token: 0x0600085C RID: 2140 RVA: 0x00031389 File Offset: 0x0002F589
		private void a(object A_1, EventArgs A_2)
		{
			base.Close();
		}

		// Token: 0x0600085D RID: 2141 RVA: 0x00031391 File Offset: 0x0002F591
		private void b(object A_1, EventArgs A_2)
		{
			base.Close();
		}

		// Token: 0x04000378 RID: 888
		private TextBox a;

		// Token: 0x04000379 RID: 889
		private Label a;

		// Token: 0x0400037A RID: 890
		private Button a;

		// Token: 0x0400037B RID: 891
		private Button b;
	}
}
