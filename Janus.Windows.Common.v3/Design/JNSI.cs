using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Janus.Windows.Common.Design
{
	// Token: 0x02000006 RID: 6
	internal partial class JNSI : Form
	{
		// Token: 0x06000068 RID: 104 RVA: 0x00003805 File Offset: 0x00002805
		public JNSI()
		{
			this.a();
			base.StartPosition = FormStartPosition.CenterScreen;
		}

		// Token: 0x06000069 RID: 105 RVA: 0x0000381A File Offset: 0x0000281A
		private void a(object A_1, EventArgs A_2)
		{
		}

		// Token: 0x0600006A RID: 106 RVA: 0x0000381C File Offset: 0x0000281C
		internal DialogResult a(JNSA A_1)
		{
			this.a = A_1;
			switch (A_1.a)
			{
			case 0:
				this.a.Checked = true;
				break;
			case 1:
				this.c.Checked = true;
				break;
			case 2:
				this.b.Checked = true;
				break;
			}
			base.ShowDialog(A_1.FindForm());
			return base.DialogResult;
		}

		// Token: 0x0600006B RID: 107 RVA: 0x00003888 File Offset: 0x00002888
		private void b(object A_1, EventArgs A_2)
		{
			if (this.a.Checked)
			{
				this.a.e();
			}
			else if (this.d.Checked)
			{
				this.a.d();
			}
			else if (this.c.Checked)
			{
				this.a.f();
			}
			else if (this.b.Checked)
			{
				this.a.g();
			}
			base.DialogResult = DialogResult.OK;
		}

		// Token: 0x0600006C RID: 108 RVA: 0x00003902 File Offset: 0x00002902
		private void c(object A_1, EventArgs A_2)
		{
			base.DialogResult = DialogResult.Cancel;
		}

		// Token: 0x0600006E RID: 110 RVA: 0x0000392C File Offset: 0x0000292C
		private void a()
		{
			this.a = new RadioButton();
			this.b = new RadioButton();
			this.c = new RadioButton();
			this.d = new RadioButton();
			this.a = new Button();
			this.b = new Button();
			this.a = new Label();
			base.SuspendLayout();
			this.a.AutoSize = true;
			this.a.Location = new Point(41, 47);
			this.a.Name = global::a.a("ᓘᓙᓝᒲᓖᓊᓐᓎ");
			this.a.Size = new Size(96, 17);
			this.a.TabIndex = 0;
			this.a.TabStop = true;
			this.a.Text = global::a.a("ᒲᓖᓊᓐᓎᒉᒹᓛᓘᓙᓎᓛᓝᓢ");
			this.a.UseVisualStyleBackColor = true;
			this.b.AutoSize = true;
			this.b.Location = new Point(41, 93);
			this.b.Name = global::a.a("ᓘᓙᓝᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ");
			this.b.Size = new Size(122, 17);
			this.b.TabIndex = 1;
			this.b.TabStop = true;
			this.b.Text = global::a.a("ᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡᒉᒹᓛᓘᓙᓎᓛᓝᓢ");
			this.b.UseVisualStyleBackColor = true;
			this.c.AutoSize = true;
			this.c.Location = new Point(41, 70);
			this.c.Name = global::a.a("ᓘᓙᓝᒲᓖᓊᓐᓎᒴᓎᓢ");
			this.c.Size = new Size(114, 17);
			this.c.TabIndex = 2;
			this.c.TabStop = true;
			this.c.Text = global::a.a("ᒲᓖᓊᓐᓎᒴᓎᓢᒉᒹᓛᓘᓙᓎᓛᓝᓢ");
			this.c.UseVisualStyleBackColor = true;
			this.d.AutoSize = true;
			this.d.Location = new Point(41, 116);
			this.d.Name = global::a.a("ᓘᓙᓝᒷᓘᒲᓖᓊᓐᓎ");
			this.d.Size = new Size(71, 17);
			this.d.TabIndex = 3;
			this.d.TabStop = true;
			this.d.Text = global::a.a("ᒷᓘᒉᒲᓖᓊᓐᓎ");
			this.d.UseVisualStyleBackColor = true;
			this.a.Location = new Point(68, 148);
			this.a.Name = global::a.a("ᓋᓞᓝᓝᓘᓗᒚ");
			this.a.Size = new Size(76, 28);
			this.a.TabIndex = 4;
			this.a.Text = global::a.a("ᒸᒴ");
			this.a.UseVisualStyleBackColor = true;
			this.a.Click += this.b;
			this.b.Location = new Point(150, 148);
			this.b.Name = global::a.a("ᓋᓞᓝᓝᓘᓗᒛ");
			this.b.Size = new Size(80, 28);
			this.b.TabIndex = 5;
			this.b.Text = global::a.a("ᒬᓊᓗᓌᓎᓕ");
			this.b.UseVisualStyleBackColor = true;
			this.b.Click += this.c;
			this.a.Location = new Point(12, 13);
			this.a.Name = global::a.a("ᓕᓊᓋᓎᓕᒚ");
			this.a.Size = new Size(151, 28);
			this.a.TabIndex = 6;
			this.a.Text = global::a.a("ᒼᓎᓕᓎᓌᓝᒉᓝᓑᓎᒉᓙᓛᓘᓙᓎᓛᓝᓢᒉᓢᓘᓞᒉᓠᓊᓗᓝᒉᓝᓘᒉᓞᓜᓎᒉᓝᓘᒉᓜᓙᓎᓌᓒᓏᓢᒉᓝᓑᓎᒉᒲᓖᓊᓐᓎᒣ");
			base.AcceptButton = this.a;
			base.AutoScaleDimensions = new SizeF(6f, 13f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.CancelButton = this.b;
			base.ClientSize = new Size(242, 186);
			base.Controls.Add(this.a);
			base.Controls.Add(this.b);
			base.Controls.Add(this.a);
			base.Controls.Add(this.d);
			base.Controls.Add(this.c);
			base.Controls.Add(this.b);
			base.Controls.Add(this.a);
			base.Name = global::a.a("ᒲᓖᓊᓐᓎᒬᓑᓘᓘᓜᓎᓛ");
			this.Text = global::a.a("ᒲᓖᓊᓐᓎᒬᓑᓘᓘᓜᓎᓛ");
			base.Load += this.a;
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x0400002B RID: 43
		private JNSA a;

		// Token: 0x0400002D RID: 45
		private RadioButton a;

		// Token: 0x0400002E RID: 46
		private RadioButton b;

		// Token: 0x0400002F RID: 47
		private RadioButton c;

		// Token: 0x04000030 RID: 48
		private RadioButton d;

		// Token: 0x04000031 RID: 49
		private Button a;

		// Token: 0x04000032 RID: 50
		private Button b;

		// Token: 0x04000033 RID: 51
		private Label a;
	}
}
