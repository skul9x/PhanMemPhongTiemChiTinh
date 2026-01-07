using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing;
using System.Windows.Forms;

namespace Janus.Windows.Common.Design
{
	// Token: 0x0200001F RID: 31
	internal partial class JNSD : Form
	{
		// Token: 0x06000218 RID: 536 RVA: 0x000191F0 File Offset: 0x000181F0
		private void a()
		{
			this.a = new Container();
			ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(JNSD));
			this.a = new Panel();
			this.a = new Button();
			this.a = new TabControl();
			this.a = new TabPage();
			this.b = new TabPage();
			this.a = new Label();
			this.a = new ImageList(this.a);
			this.a.SuspendLayout();
			this.a.SuspendLayout();
			this.b.SuspendLayout();
			base.SuspendLayout();
			this.a.Controls.Add(this.a);
			this.a.Dock = DockStyle.Bottom;
			this.a.Location = new Point(0, 332);
			this.a.Name = global::a.a("ᓙᓊᓗᓎᓕᒛ");
			this.a.Size = new Size(525, 37);
			this.a.TabIndex = 2;
			this.a.Anchor = (AnchorStyles.Top | AnchorStyles.Right);
			this.a.DialogResult = DialogResult.OK;
			this.a.Location = new Point(441, 6);
			this.a.Name = global::a.a("ᓋᓝᓗᒸᒴ");
			this.a.Size = new Size(80, 24);
			this.a.TabIndex = 0;
			this.a.Text = global::a.a("ᒸᒴ");
			this.a.UseVisualStyleBackColor = true;
			this.a.Controls.Add(this.a);
			this.a.Controls.Add(this.b);
			this.a.Dock = DockStyle.Fill;
			this.a.ImageList = this.a;
			this.a.Location = new Point(0, 0);
			this.a.Name = global::a.a("ᓝᓊᓋᒬᓘᓗᓝᓛᓘᓕᒚ");
			this.a.SelectedIndex = 0;
			this.a.Size = new Size(525, 332);
			this.a.TabIndex = 3;
			this.a.ImageIndex = 1;
			this.a.Location = new Point(4, 23);
			this.a.Name = global::a.a("ᓝᓊᓋᒹᓊᓐᓎᒚ");
			this.a.Padding = new Padding(3);
			this.a.Size = new Size(517, 305);
			this.a.TabIndex = 0;
			this.a.Text = global::a.a("ᒬᓘᓕᓘᓛᒉᒼᓌᓑᓎᓖᓎᓜ");
			this.a.UseVisualStyleBackColor = true;
			this.b.Controls.Add(this.a);
			this.b.ImageIndex = 0;
			this.b.Location = new Point(4, 23);
			this.b.Name = global::a.a("ᓝᓊᓋᒹᓊᓐᓎᒛ");
			this.b.Padding = new Padding(3);
			this.b.Size = new Size(517, 305);
			this.b.TabIndex = 1;
			this.b.Text = global::a.a("ᒬᓘᓗᓝᓛᓘᓕᓜ");
			this.b.UseVisualStyleBackColor = true;
			this.a.AutoSize = true;
			this.a.Location = new Point(8, 12);
			this.a.Name = global::a.a("ᓕᓋᓕᒷᓘᒬᓘᓗᓝᓛᓘᓕᓜ");
			this.a.Size = new Size(175, 13);
			this.a.TabIndex = 1;
			this.a.Text = global::a.a("ᒾᓗᓊᓋᓕᓎᒉᓝᓘᒉᓕᓘᓊᓍᒉᓌᓘᓗᓝᓛᓘᓕᓜᒉᓒᓗᒉᒭᓎᓜᓒᓐᓗᓎᓛᒗ");
			this.a.Visible = false;
			this.a.ImageStream = (ImageListStreamer)componentResourceManager.GetObject(global::a.a("ᓒᓖᓊᓐᓎᒵᓒᓜᓝᒚᒗᒲᓖᓊᓐᓎᒼᓝᓛᓎᓊᓖ"));
			this.a.TransparentColor = Color.Magenta;
			this.a.Images.SetKeyName(0, global::a.a("ᒼᓌᓑᓎᓖᓊᒽᓊᓋᒛᒬᓘᓗᓝᓛᓘᓕᓜᒗᓋᓖᓙ"));
			this.a.Images.SetKeyName(1, global::a.a("ᒼᓌᓑᓎᓖᓊᒽᓊᓋᒚᒗᓋᓖᓙ"));
			base.AutoScaleDimensions = new SizeF(6f, 13f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(525, 369);
			base.ControlBox = false;
			base.Controls.Add(this.a);
			base.Controls.Add(this.a);
			base.Name = global::a.a("ᒿᓒᓜᓞᓊᓕᒼᓝᓢᓕᓎᒶᓊᓗᓊᓐᓎᓛᒭᓎᓜᓒᓐᓗᓎᓛᒭᓒᓊᓕᓘᓐ");
			this.Text = global::a.a("ᒿᓒᓜᓞᓊᓕᒼᓝᓢᓕᓎᒶᓊᓗᓊᓐᓎᓛᒉᒭᓎᓜᓒᓐᓗᓎᓛ");
			this.a.ResumeLayout(false);
			this.a.ResumeLayout(false);
			this.b.ResumeLayout(false);
			this.b.PerformLayout();
			base.ResumeLayout(false);
		}

		// Token: 0x06000219 RID: 537 RVA: 0x000196E5 File Offset: 0x000186E5
		internal JNSD()
		{
			this.a();
		}

		// Token: 0x0600021A RID: 538 RVA: 0x000196F3 File Offset: 0x000186F3
		internal DialogResult a(VisualStyleManager A_1, IDesignerHost A_2)
		{
			this.a = A_1;
			this.a = A_2;
			this.b();
			this.c();
			return base.ShowDialog();
		}

		// Token: 0x0600021B RID: 539 RVA: 0x00019715 File Offset: 0x00018715
		private void b()
		{
			this.a = new JNSF();
			this.a.a(this.a);
			this.a.Dock = DockStyle.Fill;
			this.a.Parent = this.a;
		}

		// Token: 0x0600021C RID: 540 RVA: 0x00019750 File Offset: 0x00018750
		private void c()
		{
			try
			{
				this.a.Visible = false;
				this.a = new JNSE(this.a, this.a);
				this.a.Dock = DockStyle.Fill;
				this.a.Parent = this.b;
			}
			catch
			{
				this.a = null;
				this.a.Visible = true;
			}
		}

		// Token: 0x0400021E RID: 542
		private Panel a;

		// Token: 0x0400021F RID: 543
		private Button a;

		// Token: 0x04000220 RID: 544
		private TabControl a;

		// Token: 0x04000221 RID: 545
		private TabPage a;

		// Token: 0x04000222 RID: 546
		private TabPage b;

		// Token: 0x04000223 RID: 547
		private Label a;

		// Token: 0x04000224 RID: 548
		private ImageList a;

		// Token: 0x04000225 RID: 549
		private VisualStyleManager a;

		// Token: 0x04000226 RID: 550
		private IDesignerHost a;

		// Token: 0x04000227 RID: 551
		private JNSF a;

		// Token: 0x04000228 RID: 552
		private JNSE a;
	}
}
