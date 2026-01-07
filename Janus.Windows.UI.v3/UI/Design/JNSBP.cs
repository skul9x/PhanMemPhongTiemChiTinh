using System;
using System.Drawing;
using System.Windows.Forms;

namespace Janus.Windows.UI.Design
{
	// Token: 0x020000A7 RID: 167
	internal partial class JNSBP : Form
	{
		// Token: 0x0600128A RID: 4746 RVA: 0x0006EED8 File Offset: 0x0006D0D8
		public JNSBP()
		{
			this.b();
		}

		// Token: 0x0600128B RID: 4747 RVA: 0x0006EEE6 File Offset: 0x0006D0E6
		public string a()
		{
			return this.a.Text;
		}

		// Token: 0x0600128C RID: 4748 RVA: 0x0006EEF3 File Offset: 0x0006D0F3
		public void a(string A_1)
		{
			this.a.Text = A_1;
		}

		// Token: 0x0600128D RID: 4749 RVA: 0x0006EF01 File Offset: 0x0006D101
		private void a(object A_1, EventArgs A_2)
		{
			base.Close();
		}

		// Token: 0x0600128E RID: 4750 RVA: 0x0006EF0C File Offset: 0x0006D10C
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
			this.Text = global::a.a("ᒬᓘᓖᓖᓊᓗᓍᒶᓊᓗᓊᓐᓎᓛ");
			this.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			base.ResumeLayout(false);
		}

		// Token: 0x0600128F RID: 4751 RVA: 0x0006F1C7 File Offset: 0x0006D3C7
		private void b(object A_1, EventArgs A_2)
		{
			base.Close();
		}

		// Token: 0x0400071E RID: 1822
		private TextBox a;

		// Token: 0x0400071F RID: 1823
		private Label a;

		// Token: 0x04000720 RID: 1824
		private Button a;

		// Token: 0x04000721 RID: 1825
		private Button b;
	}
}
