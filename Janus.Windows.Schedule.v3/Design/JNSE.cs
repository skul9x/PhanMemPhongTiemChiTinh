using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Win32;

namespace Janus.Windows.Schedule.Design
{
	// Token: 0x0200005C RID: 92
	internal partial class JNSE : Form
	{
		// Token: 0x060009DA RID: 2522 RVA: 0x0004BDAF File Offset: 0x00049FAF
		internal JNSE()
		{
			this.a();
		}

		// Token: 0x060009DC RID: 2524 RVA: 0x0004BDDC File Offset: 0x00049FDC
		private void a()
		{
			ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(JNSE));
			this.a = new Panel();
			this.a = new Label();
			this.b = new Label();
			this.a = new PictureBox();
			this.b = new Panel();
			this.d = new Label();
			this.c = new Label();
			this.d = new Panel();
			this.l = new Label();
			this.m = new Label();
			this.n = new Label();
			this.a = new Button();
			this.c = new Panel();
			this.e = new Label();
			this.f = new Label();
			this.g = new Label();
			this.h = new Label();
			this.i = new Label();
			this.j = new Label();
			this.k = new Label();
			this.a.SuspendLayout();
			((ISupportInitialize)this.a).BeginInit();
			this.b.SuspendLayout();
			this.d.SuspendLayout();
			this.c.SuspendLayout();
			base.SuspendLayout();
			this.a.Controls.Add(this.a);
			this.a.Controls.Add(this.b);
			this.a.Controls.Add(this.a);
			this.a.Dock = DockStyle.Top;
			this.a.Location = new Point(0, 0);
			this.a.Name = global::a.a("ᓙᓊᓗᓎᓕᒚ");
			this.a.Size = new Size(326, 44);
			this.a.TabIndex = 28;
			this.a.Font = new Font(global::a.a("ᒿᓎᓛᓍᓊᓗᓊ"), 9.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.a.Location = new Point(172, 20);
			this.a.Name = global::a.a("ᓕᓊᓋᓎᓕᒛ");
			this.a.Size = new Size(146, 20);
			this.a.TabIndex = 5;
			this.a.Text = global::a.a("ᓏᓘᓛᒉᒶᓒᓌᓛᓘᓜᓘᓏᓝᒉᒗᒷᒮᒽ");
			this.a.TextAlign = ContentAlignment.MiddleRight;
			this.b.AutoSize = true;
			this.b.Font = new Font(global::a.a("ᒿᓎᓛᓍᓊᓗᓊ"), 12f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.b.Location = new Point(63, 2);
			this.b.Name = global::a.a("ᓕᓊᓋᓎᓕᒚ");
			this.b.Size = new Size(255, 18);
			this.b.TabIndex = 4;
			this.b.Text = global::a.a("ᒳᓊᓗᓞᓜᒉᒼᓌᓑᓎᓍᓞᓕᓎᒉᒬᓘᓗᓝᓛᓘᓕᒉᓟᒜᒗᒞ");
			this.a.Image = (Image)componentResourceManager.GetObject(global::a.a("ᓙᓒᓌᓝᓞᓛᓎᒫᓘᓡᒚᒗᒲᓖᓊᓐᓎ"));
			this.a.Location = new Point(109, 39);
			this.a.Name = global::a.a("ᓙᓒᓌᓝᓞᓛᓎᒫᓘᓡᒚ");
			this.a.Size = new Size(215, 3);
			this.a.SizeMode = PictureBoxSizeMode.AutoSize;
			this.a.TabIndex = 3;
			this.a.TabStop = false;
			this.b.Controls.Add(this.d);
			this.b.Controls.Add(this.c);
			this.b.Dock = DockStyle.Top;
			this.b.Location = new Point(0, 44);
			this.b.Name = global::a.a("ᓙᓊᓗᓎᓕᒽᓛᓒᓊᓕ");
			this.b.Size = new Size(326, 75);
			this.b.TabIndex = 29;
			this.d.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 12f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.d.Location = new Point(3, 9);
			this.d.Name = global::a.a("ᓕᓊᓋᓎᓕᒜ");
			this.d.Size = new Size(230, 20);
			this.d.TabIndex = 10;
			this.d.Text = global::a.a("ᒽᓛᓒᓊᓕᒉᒿᓎᓛᓜᓒᓘᓗ");
			this.d.TextAlign = ContentAlignment.MiddleLeft;
			this.c.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.c.ForeColor = SystemColors.HotTrack;
			this.c.Location = new Point(5, 36);
			this.c.Name = global::a.a("ᓕᓋᓕᒾᓜᓎᓐᓎᒭᓊᓢᓜ");
			this.c.Size = new Size(311, 35);
			this.c.TabIndex = 9;
			this.c.TextAlign = ContentAlignment.MiddleCenter;
			this.d.Controls.Add(this.l);
			this.d.Controls.Add(this.m);
			this.d.Controls.Add(this.n);
			this.d.Controls.Add(this.a);
			this.d.Dock = DockStyle.Bottom;
			this.d.Location = new Point(0, 214);
			this.d.Name = global::a.a("ᓙᓊᓗᓎᓕᒿᓎᓛᓜᓒᓘᓗ");
			this.d.Size = new Size(326, 74);
			this.d.TabIndex = 30;
			this.l.AutoSize = true;
			this.l.FlatStyle = FlatStyle.System;
			this.l.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.l.Location = new Point(68, 28);
			this.l.Name = global::a.a("ᓕᓋᓕᒬᓘᓙᓢᓒᓐᓑᓝ");
			this.l.Size = new Size(196, 13);
			this.l.TabIndex = 34;
			this.l.Text = global::a.a("ᒬᓘᓙᓢᓛᓒᓐᓑᓝᒉᔒᒉᒚᒢᒢᒡᒖᒛᒙᒙᒠᒉᒳᓊᓗᓞᓜᒉᒼᓢᓜᓝᓎᓖᓜ");
			this.m.AutoSize = true;
			this.m.FlatStyle = FlatStyle.System;
			this.m.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.m.Location = new Point(6, 4);
			this.m.Name = global::a.a("ᓕᓊᓋᓎᓕᒠ");
			this.m.Size = new Size(46, 13);
			this.m.TabIndex = 32;
			this.m.Text = global::a.a("ᒿᓎᓛᓜᓒᓘᓗᒣ");
			this.n.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.n.Location = new Point(68, 4);
			this.n.Name = global::a.a("ᓕᓋᓕᒿᓎᓛᓜᓒᓘᓗ");
			this.n.Size = new Size(230, 16);
			this.n.TabIndex = 33;
			this.a.BackColor = SystemColors.Control;
			this.a.Location = new Point(123, 44);
			this.a.Name = global::a.a("ᓋᓞᓝᓝᓘᓗᒚ");
			this.a.Size = new Size(80, 24);
			this.a.TabIndex = 0;
			this.a.Text = global::a.a("ᒏᒸᒴ");
			this.a.UseVisualStyleBackColor = false;
			this.a.Click += this.a;
			this.c.Controls.Add(this.e);
			this.c.Controls.Add(this.f);
			this.c.Controls.Add(this.g);
			this.c.Controls.Add(this.h);
			this.c.Controls.Add(this.i);
			this.c.Controls.Add(this.j);
			this.c.Controls.Add(this.k);
			this.c.Dock = DockStyle.Fill;
			this.c.Location = new Point(0, 119);
			this.c.Name = global::a.a("ᓙᓊᓗᓎᓕᒻᓎᓐᓒᓜᓝᓎᓛᓎᓍ");
			this.c.Size = new Size(326, 95);
			this.c.TabIndex = 31;
			this.e.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.e.Location = new Point(92, 28);
			this.e.Name = global::a.a("ᓕᓋᓕᒾᓜᓎᓛ");
			this.e.Size = new Size(230, 16);
			this.e.TabIndex = 38;
			this.f.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.f.Location = new Point(6, 28);
			this.f.Name = global::a.a("ᓕᓊᓋᓎᓕᒝ");
			this.f.Size = new Size(38, 14);
			this.f.TabIndex = 35;
			this.f.Text = global::a.a("ᒾᓜᓎᓛᒣ");
			this.g.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.g.Location = new Point(6, 51);
			this.g.Name = global::a.a("ᓕᓊᓋᓎᓕᒞ");
			this.g.Size = new Size(66, 14);
			this.g.TabIndex = 33;
			this.g.Text = global::a.a("ᒬᓘᓖᓙᓊᓗᓢᒣ");
			this.h.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.h.Location = new Point(6, 74);
			this.h.Name = global::a.a("ᓕᓊᓋᓎᓕᒟ");
			this.h.Size = new Size(78, 14);
			this.h.TabIndex = 34;
			this.h.Text = global::a.a("ᒹᓛᓘᓍᓞᓌᓝᒉᒴᓎᓢᒣ");
			this.i.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.i.Location = new Point(92, 51);
			this.i.Name = global::a.a("ᓕᓋᓕᒬᓘᓖᓙᓊᓗᓢ");
			this.i.Size = new Size(230, 16);
			this.i.TabIndex = 37;
			this.j.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.j.Location = new Point(92, 74);
			this.j.Name = global::a.a("ᓕᓋᓕᒹᓛᓘᓍᓞᓌᓝᒴᓎᓢ");
			this.j.Size = new Size(230, 16);
			this.j.TabIndex = 36;
			this.k.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.k.Location = new Point(6, 6);
			this.k.Name = global::a.a("ᓕᓊᓋᓎᓕᒢ");
			this.k.Size = new Size(166, 14);
			this.k.TabIndex = 32;
			this.k.Text = global::a.a("ᒽᓑᓒᓜᒉᒹᓛᓘᓍᓞᓌᓝᒉᓒᓜᒉᒵᓒᓌᓎᓗᓜᓎᓍᒉᒽᓘᒣ");
			base.AcceptButton = this.a;
			base.AutoScaleDimensions = new SizeF(7f, 13f);
			base.AutoScaleMode = AutoScaleMode.Font;
			this.BackColor = SystemColors.Window;
			base.ClientSize = new Size(326, 288);
			base.Controls.Add(this.c);
			base.Controls.Add(this.d);
			base.Controls.Add(this.b);
			base.Controls.Add(this.a);
			this.Font = new Font(global::a.a("ᒿᓎᓛᓍᓊᓗᓊ"), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = global::a.a("ᒪᓋᓘᓞᓝᒫᓘᓡ");
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = global::a.a("ᒳᓊᓗᓞᓜᒉᒼᓢᓜᓝᓎᓖᓜ");
			base.TopMost = true;
			this.a.ResumeLayout(false);
			this.a.PerformLayout();
			((ISupportInitialize)this.a).EndInit();
			this.b.ResumeLayout(false);
			this.d.ResumeLayout(false);
			this.d.PerformLayout();
			this.c.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x060009DD RID: 2525 RVA: 0x0004CB5F File Offset: 0x0004AD5F
		[STAThread]
		private static void b()
		{
			Application.Run(new JNSE());
		}

		// Token: 0x060009DE RID: 2526 RVA: 0x0004CB6B File Offset: 0x0004AD6B
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			this.n.Text = Schedule.GetScheduleVersionString();
		}

		// Token: 0x060009DF RID: 2527 RVA: 0x0004CB84 File Offset: 0x0004AD84
		internal void a(Schedule A_1)
		{
			try
			{
				RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(global::a.a("ᒼᓘᓏᓝᓠᓊᓛᓎᓅᒳᓊᓗᓞᓜᒉᒼᓢᓜᓝᓎᓖᓜᓅᓀᓒᓗᓍᓘᓠᓜᒉᒯᓘᓛᓖᓜᒉᒬᓘᓗᓝᓛᓘᓕᓜᒉᒯᓘᓛᒉᒗᒷᓎᓝᓅᒼᓌᓑᓎᓍᓞᓕᓎᒉᒿᒜ"));
				this.e.Text = (string)registryKey.GetValue(global::a.a("ᒾᓜᓎᓛᒷᓊᓖᓎ"), global::a.a(""));
				this.i.Text = (string)registryKey.GetValue(global::a.a("ᒬᓘᓖᓙᓊᓗᓢ"), global::a.a(""));
				this.j.Text = (string)registryKey.GetValue(global::a.a("ᒹᓛᓘᓍᓞᓌᓝᒴᓎᓢ"), global::a.a(""));
			}
			catch
			{
			}
			ScheduleLicenseProvider.b b = A_1.e();
			if (b == null)
			{
				this.b.Visible = false;
				this.c.Visible = true;
				Size clientSize = base.ClientSize;
				clientSize.Height -= this.b.Height;
				base.ClientSize = clientSize;
			}
			else
			{
				this.b.Visible = true;
				this.c.Text = b.b();
				this.c.Visible = false;
				Size clientSize2 = base.ClientSize;
				clientSize2.Height -= this.c.Height;
				base.ClientSize = clientSize2;
			}
			base.ShowDialog();
		}

		// Token: 0x060009E0 RID: 2528 RVA: 0x0004CCDC File Offset: 0x0004AEDC
		internal void a(string A_1)
		{
			this.b.Visible = true;
			this.c.Text = A_1;
			this.c.Visible = false;
			Size size;
			base.ClientSize.Height = size.Height - this.c.Height;
			base.Height -= this.c.Height;
			base.ShowDialog();
		}

		// Token: 0x060009E1 RID: 2529 RVA: 0x0004CD4C File Offset: 0x0004AF4C
		private void a(object A_1, EventArgs A_2)
		{
			base.Close();
		}

		// Token: 0x0400046D RID: 1133
		private Panel a;

		// Token: 0x0400046E RID: 1134
		private Label a;

		// Token: 0x0400046F RID: 1135
		private Label b;

		// Token: 0x04000470 RID: 1136
		private PictureBox a;

		// Token: 0x04000471 RID: 1137
		private Label c;

		// Token: 0x04000472 RID: 1138
		private Label d;

		// Token: 0x04000473 RID: 1139
		private Label e;

		// Token: 0x04000474 RID: 1140
		private Label f;

		// Token: 0x04000475 RID: 1141
		private Label g;

		// Token: 0x04000476 RID: 1142
		private Label h;

		// Token: 0x04000477 RID: 1143
		private Label i;

		// Token: 0x04000478 RID: 1144
		private Label j;

		// Token: 0x04000479 RID: 1145
		private Label k;

		// Token: 0x0400047A RID: 1146
		private Button a;

		// Token: 0x0400047B RID: 1147
		private Label l;

		// Token: 0x0400047C RID: 1148
		private Label m;

		// Token: 0x0400047D RID: 1149
		private Label n;

		// Token: 0x0400047E RID: 1150
		private Panel b;

		// Token: 0x0400047F RID: 1151
		private Panel c;

		// Token: 0x04000480 RID: 1152
		private Panel d;
	}
}
