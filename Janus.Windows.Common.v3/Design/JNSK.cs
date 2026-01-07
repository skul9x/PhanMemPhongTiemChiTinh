using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Janus.Windows.Common.Design
{
	// Token: 0x02000010 RID: 16
	internal partial class JNSK : Form
	{
		// Token: 0x060000D9 RID: 217 RVA: 0x0000529E File Offset: 0x0000429E
		public JNSK()
		{
			this.b();
			base.StartPosition = FormStartPosition.CenterScreen;
		}

		// Token: 0x060000DA RID: 218 RVA: 0x000052B4 File Offset: 0x000042B4
		internal DialogResult a(ITypeDescriptorContext A_1, IServiceProvider A_2, JanusSuperTip A_3, SuperTipSettings A_4)
		{
			this.a = A_3;
			this.a = A_1;
			this.a = A_2;
			this.a = A_4;
			this.b = new SuperTipSettings();
			this.a(this.b, this.a);
			this.a.Text = this.b.HeaderText;
			this.c.Text = this.b.Text;
			this.b.Text = this.b.FooterText;
			this.a.a(this.b, A_3, global::a.a("ᒱᓎᓊᓍᓎᓛᒲᓖᓊᓐᓎ"), global::a.a("ᒱᓎᓊᓍᓎᓛᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), global::a.a("ᒱᓎᓊᓍᓎᓛᒲᓖᓊᓐᓎᒴᓎᓢ"), A_1, A_2);
			this.c.a(this.b, A_3, global::a.a("ᒲᓖᓊᓐᓎ"), global::a.a("ᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), global::a.a("ᒲᓖᓊᓐᓎᒴᓎᓢ"), A_1, A_2);
			this.b.a(this.b, A_3, global::a.a("ᒯᓘᓘᓝᓎᓛᒲᓖᓊᓐᓎ"), global::a.a("ᒯᓘᓘᓝᓎᓛᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), global::a.a("ᒯᓘᓘᓝᓎᓛᒲᓖᓊᓐᓎᒴᓎᓢ"), A_1, A_2);
			DialogResult dialogResult = base.ShowDialog();
			if (dialogResult == DialogResult.OK)
			{
				this.a();
				this.a(this.a, this.b);
			}
			return dialogResult;
		}

		// Token: 0x060000DB RID: 219 RVA: 0x000053F8 File Offset: 0x000043F8
		private void a(SuperTipSettings A_1, SuperTipSettings A_2)
		{
			A_1.Text = A_2.Text;
			A_1.Image = A_2.Image;
			A_1.HeaderText = A_2.HeaderText;
			A_1.HeaderImage = A_2.HeaderImage;
			A_1.FooterText = A_2.FooterText;
			A_1.FooterImage = A_2.FooterImage;
			A_1.HeaderImageIndex = A_2.HeaderImageIndex;
			A_1.HeaderImageKey = A_2.HeaderImageKey;
			A_1.ImageIndex = A_2.ImageIndex;
			A_1.ImageKey = A_2.ImageKey;
			A_1.FooterImageIndex = A_2.FooterImageIndex;
			A_1.FooterImageKey = A_2.FooterImageKey;
		}

		// Token: 0x060000DC RID: 220 RVA: 0x00005498 File Offset: 0x00004498
		private void a()
		{
			this.b.HeaderText = this.a.Text;
			this.b.Text = this.c.Text;
			this.b.FooterText = this.b.Text;
		}

		// Token: 0x060000DD RID: 221 RVA: 0x000054E7 File Offset: 0x000044E7
		private void a(object A_1, EventArgs A_2)
		{
		}

		// Token: 0x060000DE RID: 222 RVA: 0x000054EC File Offset: 0x000044EC
		private void b(object A_1, EventArgs A_2)
		{
			if (this.a != null)
			{
				this.a.p();
			}
			this.a();
			this.a = new JNSL(this.a, this.b);
			Point point = new Point(this.c.Left, this.c.Top + this.c.Height);
			point = this.c.Parent.PointToScreen(point);
			this.a.b(0);
			this.a.a(null, point);
		}

		// Token: 0x060000DF RID: 223 RVA: 0x0000557D File Offset: 0x0000457D
		private void c(object A_1, EventArgs A_2)
		{
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x000055A0 File Offset: 0x000045A0
		private void b()
		{
			this.a = new TextBox();
			this.a = new Label();
			this.b = new Label();
			this.a = new Button();
			this.b = new Button();
			this.c = new Label();
			this.b = new TextBox();
			this.c = new Button();
			this.a = new JNSA();
			this.b = new JNSA();
			this.c = new TextBox();
			this.c = new JNSA();
			this.d = new Label();
			this.e = new Label();
			base.SuspendLayout();
			this.a.Location = new Point(102, 32);
			this.a.Name = global::a.a("ᓝᓡᓝᒱᓎᓊᓍᓎᓛᒽᓎᓡᓝ");
			this.a.Size = new Size(226, 20);
			this.a.TabIndex = 0;
			this.a.AutoSize = true;
			this.a.Location = new Point(99, 9);
			this.a.Name = global::a.a("ᓕᓊᓋᓎᓕᒚ");
			this.a.Size = new Size(31, 13);
			this.a.TabIndex = 1;
			this.a.Text = global::a.a("ᒽᓎᓡᓝᒣ");
			this.b.AutoSize = true;
			this.b.Location = new Point(18, 61);
			this.b.Name = global::a.a("ᓕᓊᓋᓎᓕᒛ");
			this.b.Size = new Size(63, 13);
			this.b.TabIndex = 2;
			this.b.Text = global::a.a("ᒭᓎᓜᓌᓛᓒᓙᓝᓒᓘᓗᒣ");
			this.a.DialogResult = DialogResult.OK;
			this.a.Location = new Point(289, 166);
			this.a.Name = global::a.a("ᓋᓝᓗᒸᒴ");
			this.a.Size = new Size(80, 24);
			this.a.TabIndex = 4;
			this.a.Text = global::a.a("ᒸᒴ");
			this.a.UseVisualStyleBackColor = true;
			this.b.DialogResult = DialogResult.Cancel;
			this.b.Location = new Point(375, 166);
			this.b.Name = global::a.a("ᓋᓝᓗᒬᓊᓗᓌᓎᓕ");
			this.b.Size = new Size(80, 24);
			this.b.TabIndex = 5;
			this.b.Text = global::a.a("ᒬᓊᓗᓌᓎᓕ");
			this.b.UseVisualStyleBackColor = true;
			this.c.AutoSize = true;
			this.c.Location = new Point(18, 133);
			this.c.Name = global::a.a("ᓕᓊᓋᓎᓕᒜ");
			this.c.Size = new Size(37, 13);
			this.c.TabIndex = 7;
			this.c.Text = global::a.a("ᒯᓘᓘᓝᓎᓛ");
			this.b.Location = new Point(102, 130);
			this.b.Name = global::a.a("ᓝᓡᓝᒯᓘᓘᓝᓎᓛ");
			this.b.Size = new Size(226, 20);
			this.b.TabIndex = 6;
			this.c.Location = new Point(461, 166);
			this.c.Name = global::a.a("ᓋᓞᓝᓝᓘᓗᒚ");
			this.c.Size = new Size(80, 24);
			this.c.TabIndex = 8;
			this.c.Text = global::a.a("ᒹᓛᓎᓟᓒᓎᓠᒗᒗᒗ");
			this.c.UseVisualStyleBackColor = true;
			this.c.Click += this.b;
			this.a.BackColor = SystemColors.Window;
			this.a.Location = new Point(344, 32);
			this.a.Name = global::a.a("ᓒᓎᒲᓖᓊᓐᓎ");
			this.a.Size = new Size(197, 20);
			this.a.TabIndex = 9;
			this.b.BackColor = SystemColors.Window;
			this.b.Location = new Point(344, 130);
			this.b.Name = global::a.a("ᓒᓎᒯᓘᓘᓝᓎᓛ");
			this.b.Size = new Size(197, 20);
			this.b.TabIndex = 11;
			this.c.Location = new Point(102, 58);
			this.c.Multiline = true;
			this.c.Name = global::a.a("ᓝᓡᓝᒭᓎᓜᓌᓛᓒᓙᓝᓒᓘᓗ");
			this.c.Size = new Size(226, 65);
			this.c.TabIndex = 3;
			this.c.BackColor = SystemColors.Window;
			this.c.Location = new Point(344, 58);
			this.c.Name = global::a.a("ᓒᓎᒭᓎᓜᓌᓛᓒᓙᓝᓒᓘᓗ");
			this.c.Size = new Size(197, 20);
			this.c.TabIndex = 10;
			this.d.AutoSize = true;
			this.d.Location = new Point(341, 9);
			this.d.Name = global::a.a("ᓕᓊᓋᓎᓕᒝ");
			this.d.Size = new Size(36, 13);
			this.d.TabIndex = 12;
			this.d.Text = global::a.a("ᒲᓖᓊᓐᓎ");
			this.e.AutoSize = true;
			this.e.Location = new Point(18, 35);
			this.e.Name = global::a.a("ᓕᓊᓋᓎᓕᒞ");
			this.e.Size = new Size(45, 13);
			this.e.TabIndex = 13;
			this.e.Text = global::a.a("ᒱᓎᓊᓍᓎᓛᒣ");
			base.AutoScaleDimensions = new SizeF(6f, 13f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(550, 196);
			base.ControlBox = false;
			base.Controls.Add(this.e);
			base.Controls.Add(this.d);
			base.Controls.Add(this.b);
			base.Controls.Add(this.c);
			base.Controls.Add(this.a);
			base.Controls.Add(this.c);
			base.Controls.Add(this.c);
			base.Controls.Add(this.b);
			base.Controls.Add(this.b);
			base.Controls.Add(this.a);
			base.Controls.Add(this.c);
			base.Controls.Add(this.b);
			base.Controls.Add(this.a);
			base.Controls.Add(this.a);
			base.Name = global::a.a("ᒼᓞᓙᓎᓛᒽᓒᓙᒼᓎᓝᓝᓒᓗᓐᓜᒭᓒᓊᓕᓘᓐ");
			this.Text = global::a.a("ᒽᓘᓘᓕᒽᓒᓙᒉᒼᓎᓝᓝᓒᓗᓐᓜ");
			base.Load += this.a;
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x0400004A RID: 74
		private JNSL a;

		// Token: 0x0400004B RID: 75
		private ITypeDescriptorContext a;

		// Token: 0x0400004C RID: 76
		private IServiceProvider a;

		// Token: 0x0400004D RID: 77
		private SuperTipSettings a;

		// Token: 0x0400004E RID: 78
		private JanusSuperTip a;

		// Token: 0x0400004F RID: 79
		private SuperTipSettings b;

		// Token: 0x04000051 RID: 81
		private TextBox a;

		// Token: 0x04000052 RID: 82
		private Label a;

		// Token: 0x04000053 RID: 83
		private Label b;

		// Token: 0x04000054 RID: 84
		private Button a;

		// Token: 0x04000055 RID: 85
		private Button b;

		// Token: 0x04000056 RID: 86
		private Label c;

		// Token: 0x04000057 RID: 87
		private TextBox b;

		// Token: 0x04000058 RID: 88
		private Button c;

		// Token: 0x04000059 RID: 89
		private JNSA a;

		// Token: 0x0400005A RID: 90
		private JNSA b;

		// Token: 0x0400005B RID: 91
		private TextBox c;

		// Token: 0x0400005C RID: 92
		private JNSA c;

		// Token: 0x0400005D RID: 93
		private Label d;

		// Token: 0x0400005E RID: 94
		private Label e;
	}
}
