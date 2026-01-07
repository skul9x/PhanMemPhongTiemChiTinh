using System;
using System.Drawing;
using System.Windows.Forms;

namespace Janus.Windows.Schedule.Design
{
	// Token: 0x02000043 RID: 67
	internal partial class JNSB : Form
	{
		// Token: 0x060008DB RID: 2267 RVA: 0x00046BA0 File Offset: 0x00044DA0
		public JNSB()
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
			this.Text = global::a.a("ᒼᓌᓑᓎᓍᓞᓕᓎᒉᒬᓘᓗᓝᓛᓘᓕ");
			base.ResumeLayout(false);
		}

		// Token: 0x060008DC RID: 2268 RVA: 0x00046E3E File Offset: 0x0004503E
		public string a()
		{
			return this.a.Text;
		}

		// Token: 0x060008DD RID: 2269 RVA: 0x00046E4B File Offset: 0x0004504B
		public void a(string A_1)
		{
			this.a.Text = A_1;
		}

		// Token: 0x060008DE RID: 2270 RVA: 0x00046E59 File Offset: 0x00045059
		private void a(object A_1, EventArgs A_2)
		{
			base.Close();
		}

		// Token: 0x060008DF RID: 2271 RVA: 0x00046E61 File Offset: 0x00045061
		private void b(object A_1, EventArgs A_2)
		{
			base.Close();
		}

		// Token: 0x040003D7 RID: 983
		private TextBox a;

		// Token: 0x040003D8 RID: 984
		private Label a;

		// Token: 0x040003D9 RID: 985
		private Button a;

		// Token: 0x040003DA RID: 986
		private Button b;
	}
}
