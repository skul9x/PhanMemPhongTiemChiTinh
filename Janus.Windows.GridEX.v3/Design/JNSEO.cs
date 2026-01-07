using System;
using System.Drawing;
using System.Resources;
using System.Windows.Forms;

namespace Janus.Windows.GridEX.Design
{
	// Token: 0x020001A3 RID: 419
	internal partial class JNSEO : Form
	{
		// Token: 0x06001C02 RID: 7170 RVA: 0x000A83AC File Offset: 0x000A65AC
		public JNSEO()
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
			this.Text = global::a.a("ᒰᓛᓒᓍᒮᓁᒉᒬᓘᓗᓝᓛᓘᓕ");
			base.ResumeLayout(false);
		}

		// Token: 0x06001C03 RID: 7171 RVA: 0x000A864A File Offset: 0x000A684A
		public string a()
		{
			return this.a.Text;
		}

		// Token: 0x06001C04 RID: 7172 RVA: 0x000A8657 File Offset: 0x000A6857
		public void a(string A_1)
		{
			this.a.Text = A_1;
		}

		// Token: 0x06001C05 RID: 7173 RVA: 0x000A8665 File Offset: 0x000A6865
		private void a(object A_1, EventArgs A_2)
		{
			base.Close();
		}

		// Token: 0x06001C06 RID: 7174 RVA: 0x000A8670 File Offset: 0x000A6870
		private void b()
		{
			ResourceManager resourceManager = new ResourceManager(typeof(JNSEO));
			base.Icon = (Icon)resourceManager.GetObject(global::a.a("ᒍᓝᓑᓒᓜᒗᒲᓌᓘᓗ"));
			base.Name = global::a.a("ᒵᓊᓢᓘᓞᓝᒷᓊᓖᓎᒭᓒᓊᓕᓘᓐ");
			base.StartPosition = FormStartPosition.CenterScreen;
		}

		// Token: 0x06001C07 RID: 7175 RVA: 0x000A86BF File Offset: 0x000A68BF
		private void b(object A_1, EventArgs A_2)
		{
			base.Close();
		}

		// Token: 0x04000BE6 RID: 3046
		private TextBox a;

		// Token: 0x04000BE7 RID: 3047
		private Label a;

		// Token: 0x04000BE8 RID: 3048
		private Button a;

		// Token: 0x04000BE9 RID: 3049
		private Button b;
	}
}
