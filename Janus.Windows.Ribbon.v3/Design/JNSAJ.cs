using System;
using System.Drawing;
using System.Windows.Forms;

namespace Janus.Windows.Ribbon.Design
{
	// Token: 0x02000049 RID: 73
	internal partial class JNSAJ : Form
	{
		// Token: 0x060008B3 RID: 2227 RVA: 0x0003B238 File Offset: 0x00039438
		public JNSAJ()
		{
			this.b();
		}

		// Token: 0x060008B4 RID: 2228 RVA: 0x0003B246 File Offset: 0x00039446
		public string a()
		{
			return this.a.Text;
		}

		// Token: 0x060008B5 RID: 2229 RVA: 0x0003B253 File Offset: 0x00039453
		public void a(string A_1)
		{
			this.a.Text = A_1;
		}

		// Token: 0x060008B6 RID: 2230 RVA: 0x0003B261 File Offset: 0x00039461
		private void a(object A_1, EventArgs A_2)
		{
			base.Close();
		}

		// Token: 0x060008B7 RID: 2231 RVA: 0x0003B26C File Offset: 0x0003946C
		private void b()
		{
			base.SuspendLayout();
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
			this.Text = global::a.a("ᒻᓒᓋᓋᓘᓗ");
			this.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			base.ResumeLayout(false);
		}

		// Token: 0x060008B8 RID: 2232 RVA: 0x0003B527 File Offset: 0x00039727
		private void b(object A_1, EventArgs A_2)
		{
			base.Close();
		}

		// Token: 0x04000500 RID: 1280
		private TextBox a;

		// Token: 0x04000501 RID: 1281
		private Label a;

		// Token: 0x04000502 RID: 1282
		private Button a;

		// Token: 0x04000503 RID: 1283
		private Button b;
	}
}
