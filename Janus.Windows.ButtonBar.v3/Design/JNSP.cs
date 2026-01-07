using System;
using System.Drawing;
using System.Windows.Forms;

namespace Janus.Windows.ButtonBar.Design
{
	// Token: 0x02000008 RID: 8
	internal partial class JNSP : Form
	{
		// Token: 0x060001C7 RID: 455 RVA: 0x00011688 File Offset: 0x0000F888
		public JNSP()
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
			this.Text = global::a.a("ᒫᓞᓝᓝᓘᓗᒫᓊᓛᒉᒬᓘᓗᓝᓛᓘᓕ");
			base.ResumeLayout(false);
		}

		// Token: 0x060001C8 RID: 456 RVA: 0x00011926 File Offset: 0x0000FB26
		public string a()
		{
			return this.a.Text;
		}

		// Token: 0x060001C9 RID: 457 RVA: 0x00011933 File Offset: 0x0000FB33
		public void a(string A_1)
		{
			this.a.Text = A_1;
		}

		// Token: 0x060001CA RID: 458 RVA: 0x00011941 File Offset: 0x0000FB41
		private void a(object A_1, EventArgs A_2)
		{
			base.Close();
		}

		// Token: 0x060001CB RID: 459 RVA: 0x00011949 File Offset: 0x0000FB49
		private void b(object A_1, EventArgs A_2)
		{
			base.Close();
		}

		// Token: 0x040000A2 RID: 162
		private TextBox a;

		// Token: 0x040000A3 RID: 163
		private Label a;

		// Token: 0x040000A4 RID: 164
		private Button a;

		// Token: 0x040000A5 RID: 165
		private Button b;
	}
}
