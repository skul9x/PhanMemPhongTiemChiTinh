using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Janus.Windows.Common.Design
{
	// Token: 0x02000011 RID: 17
	internal partial class JNSC : Form
	{
		// Token: 0x060000E2 RID: 226 RVA: 0x00005D61 File Offset: 0x00004D61
		public JNSC()
		{
			this.c();
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x00005D6F File Offset: 0x00004D6F
		private void a(object A_1, EventArgs A_2)
		{
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x00005D74 File Offset: 0x00004D74
		internal JanusColorScheme a(VisualStyleManager A_1)
		{
			this.a = A_1;
			this.a = new JanusColorScheme();
			this.a.Name = A_1.ColorSchemes.a();
			this.a();
			this.a.Text = this.a.Name;
			this.a.Checked = this.a.UseThemes;
			this.a(192, 192, 192);
			if (base.ShowDialog() == DialogResult.OK)
			{
				if (!this.a.Checked)
				{
					this.a = new JanusColorScheme(this.a.Text, this.a);
				}
				else
				{
					this.a = new JanusColorScheme(this.a.Text);
				}
				this.a.VisualStyle = (VisualStyle)this.a.SelectedItem;
				this.a.UseThemes = this.a.Checked;
				return this.a;
			}
			return null;
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x00005E74 File Offset: 0x00004E74
		private void a()
		{
			Array values = Enum.GetValues(typeof(VisualStyle));
			this.a.DataSource = values;
			this.a.SelectedItem = this.a.VisualStyle;
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x00005EB8 File Offset: 0x00004EB8
		private void b(object A_1, EventArgs A_2)
		{
			this.a.Enabled = !this.a.Checked;
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x00005ED3 File Offset: 0x00004ED3
		private void b()
		{
			this.a(this.a.Value, this.c.Value, this.b.Value);
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x00005EFC File Offset: 0x00004EFC
		private void a(int A_1, int A_2, int A_3)
		{
			this.a = Color.FromArgb(A_1, A_2, A_3);
			this.f.Text = global::a.a("ᒻᒣᒉ") + A_1;
			this.e.Text = global::a.a("ᒰᒣᒉ") + A_2;
			this.d.Text = global::a.a("ᒫᒣᒉ") + A_3;
			this.a.Value = A_1;
			this.c.Value = A_2;
			this.b.Value = A_3;
			this.c.BackColor = this.a;
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x00005FAC File Offset: 0x00004FAC
		private void a(object A_1, ScrollEventArgs A_2)
		{
			((HScrollBar)A_1).Value = A_2.NewValue;
			this.b();
		}

		// Token: 0x060000EA RID: 234 RVA: 0x00005FC8 File Offset: 0x00004FC8
		private void c(object A_1, EventArgs A_2)
		{
			if (this.a.Text.Trim() == global::a.a(""))
			{
				MessageBox.Show(global::a.a("ᒷᓊᓖᓎᒉᓌᓊᓗᒉᓗᓘᓝᒉᓋᓎᒉᓎᓖᓙᓝᓢᒗ"), global::a.a("ᒷᓎᓠᒉᒬᓘᓕᓘᓛᒼᓌᓑᓎᓖᓎᒉᓀᓒᓣᓊᓛᓍ"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				base.DialogResult = DialogResult.None;
				this.a.Select();
				return;
			}
			if (this.a.ColorSchemes.Contains(this.a.Text))
			{
				MessageBox.Show(global::a.a("ᒽᓑᓎᓛᓎᒉᓒᓜᒉᓊᓕᓛᓎᓊᓍᓢᒉᓊᒉᓌᓘᓕᓘᓛᒉᓜᓌᓑᓎᓖᓎᒉᓠᓒᓝᓑᒉᓗᓊᓖᓎᒉᒐ") + this.a.Text + global::a.a("ᒐ"), global::a.a("ᒷᓎᓠᒉᒬᓘᓕᓘᓛᒼᓌᓑᓎᓖᓎᒉᓀᓒᓣᓊᓛᓍ"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				this.a.Select();
				base.DialogResult = DialogResult.None;
			}
		}

		// Token: 0x060000EC RID: 236 RVA: 0x000060AC File Offset: 0x000050AC
		private void c()
		{
			this.a = new TextBox();
			this.a = new Label();
			this.a = new ComboBox();
			this.b = new Label();
			this.a = new CheckBox();
			this.a = new GroupBox();
			this.d = new Label();
			this.e = new Label();
			this.f = new Label();
			this.b = new HScrollBar();
			this.c = new HScrollBar();
			this.a = new HScrollBar();
			this.c = new Label();
			this.a = new Button();
			this.b = new Button();
			this.a.SuspendLayout();
			base.SuspendLayout();
			this.a.Location = new Point(81, 19);
			this.a.Name = global::a.a("ᓝᓎᓡᓝᒫᓘᓡᒚ");
			this.a.Size = new Size(256, 20);
			this.a.TabIndex = 0;
			this.a.AutoSize = true;
			this.a.Location = new Point(8, 22);
			this.a.Name = global::a.a("ᓕᓊᓋᓎᓕᒚ");
			this.a.Size = new Size(38, 13);
			this.a.TabIndex = 1;
			this.a.Text = global::a.a("ᒷᓊᓖᓎᒣ");
			this.a.DropDownStyle = ComboBoxStyle.DropDownList;
			this.a.FormattingEnabled = true;
			this.a.Location = new Point(81, 49);
			this.a.Name = global::a.a("ᓌᓋᓘᒿᓒᓜᓞᓊᓕᒼᓝᓢᓕᓎ");
			this.a.Size = new Size(135, 21);
			this.a.TabIndex = 2;
			this.b.AutoSize = true;
			this.b.Location = new Point(8, 52);
			this.b.Name = global::a.a("ᓕᓊᓋᓎᓕᒛ");
			this.b.Size = new Size(61, 13);
			this.b.TabIndex = 3;
			this.b.Text = global::a.a("ᒿᓒᓜᓞᓊᓕᒼᓝᓢᓕᓎᒣ");
			this.a.CheckAlign = ContentAlignment.MiddleRight;
			this.a.Location = new Point(250, 45);
			this.a.Name = global::a.a("ᓌᓑᓎᓌᓔᒫᓘᓡᒚ");
			this.a.Size = new Size(86, 33);
			this.a.TabIndex = 4;
			this.a.Text = global::a.a("ᒾᓜᓎᒉᒽᓑᓎᓖᓎᓜ");
			this.a.UseVisualStyleBackColor = true;
			this.a.CheckedChanged += this.b;
			this.a.Controls.Add(this.d);
			this.a.Controls.Add(this.e);
			this.a.Controls.Add(this.f);
			this.a.Controls.Add(this.b);
			this.a.Controls.Add(this.c);
			this.a.Controls.Add(this.a);
			this.a.Controls.Add(this.c);
			this.a.Location = new Point(10, 84);
			this.a.Name = global::a.a("ᓐᓛᓘᓞᓙᒫᓘᓡᒚ");
			this.a.Size = new Size(326, 135);
			this.a.TabIndex = 5;
			this.a.TabStop = false;
			this.a.Text = global::a.a("ᒫᓊᓜᓎᒉᒬᓘᓕᓘᓛᒣ");
			this.d.Location = new Point(90, 83);
			this.d.Name = global::a.a("ᓕᓋᓕᒫ");
			this.d.Size = new Size(46, 18);
			this.d.TabIndex = 6;
			this.d.Text = global::a.a("ᒫᒣ");
			this.d.TextAlign = ContentAlignment.MiddleLeft;
			this.e.Location = new Point(90, 55);
			this.e.Name = global::a.a("ᓕᓋᓕᒰ");
			this.e.Size = new Size(46, 18);
			this.e.TabIndex = 5;
			this.e.Text = global::a.a("ᒰᒣ");
			this.e.TextAlign = ContentAlignment.MiddleLeft;
			this.f.Location = new Point(90, 28);
			this.f.Name = global::a.a("ᓕᓋᓕᒻ");
			this.f.Size = new Size(46, 18);
			this.f.TabIndex = 4;
			this.f.Text = global::a.a("ᒻᒣ");
			this.f.TextAlign = ContentAlignment.MiddleLeft;
			this.b.LargeChange = 8;
			this.b.Location = new Point(139, 83);
			this.b.Maximum = 255;
			this.b.Name = global::a.a("ᓑᓜᓋᒫ");
			this.b.Size = new Size(175, 18);
			this.b.TabIndex = 3;
			this.b.Scroll += this.a;
			this.c.LargeChange = 8;
			this.c.Location = new Point(139, 55);
			this.c.Maximum = 255;
			this.c.Name = global::a.a("ᓑᓜᓋᒰ");
			this.c.Size = new Size(175, 18);
			this.c.TabIndex = 2;
			this.c.Scroll += this.a;
			this.a.LargeChange = 8;
			this.a.Location = new Point(139, 28);
			this.a.Maximum = 255;
			this.a.Name = global::a.a("ᓑᓜᓋᒻ");
			this.a.Size = new Size(175, 18);
			this.a.TabIndex = 1;
			this.a.Scroll += this.a;
			this.c.BorderStyle = BorderStyle.FixedSingle;
			this.c.Location = new Point(18, 27);
			this.c.Name = global::a.a("ᓕᓋᓕᒬᓘᓕᓘᓛ");
			this.c.Size = new Size(66, 74);
			this.c.TabIndex = 0;
			this.a.DialogResult = DialogResult.OK;
			this.a.Location = new Point(171, 225);
			this.a.Name = global::a.a("ᓋᓝᓗᒸᒴ");
			this.a.Size = new Size(80, 26);
			this.a.TabIndex = 6;
			this.a.Text = global::a.a("ᒸᒴ");
			this.a.UseVisualStyleBackColor = true;
			this.a.Click += this.c;
			this.b.DialogResult = DialogResult.Cancel;
			this.b.Location = new Point(257, 225);
			this.b.Name = global::a.a("ᓋᓝᓗᒬᓊᓗᓌᓎᓕ");
			this.b.Size = new Size(80, 26);
			this.b.TabIndex = 7;
			this.b.Text = global::a.a("ᒬᓊᓗᓌᓎᓕ");
			this.b.UseVisualStyleBackColor = true;
			base.AcceptButton = this.a;
			base.AutoScaleDimensions = new SizeF(6f, 13f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.CancelButton = this.b;
			base.ClientSize = new Size(346, 262);
			base.ControlBox = false;
			base.Controls.Add(this.b);
			base.Controls.Add(this.a);
			base.Controls.Add(this.a);
			base.Controls.Add(this.a);
			base.Controls.Add(this.b);
			base.Controls.Add(this.a);
			base.Controls.Add(this.a);
			base.Controls.Add(this.a);
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.Name = global::a.a("ᒪᓍᓍᒬᓘᓕᓘᓛᒼᓌᓑᓎᓖᓎᓀᓒᓣᓊᓛᓍ");
			this.Text = global::a.a("ᒷᓎᓠᒉᒬᓘᓕᓘᓛᒉᒼᓌᓑᓎᓖᓎ");
			base.Load += this.a;
			this.a.ResumeLayout(false);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x0400005F RID: 95
		private VisualStyleManager a;

		// Token: 0x04000060 RID: 96
		private JanusColorScheme a;

		// Token: 0x04000061 RID: 97
		private Color a;

		// Token: 0x04000063 RID: 99
		private TextBox a;

		// Token: 0x04000064 RID: 100
		private Label a;

		// Token: 0x04000065 RID: 101
		private ComboBox a;

		// Token: 0x04000066 RID: 102
		private Label b;

		// Token: 0x04000067 RID: 103
		private CheckBox a;

		// Token: 0x04000068 RID: 104
		private GroupBox a;

		// Token: 0x04000069 RID: 105
		private Label c;

		// Token: 0x0400006A RID: 106
		private HScrollBar a;

		// Token: 0x0400006B RID: 107
		private HScrollBar b;

		// Token: 0x0400006C RID: 108
		private HScrollBar c;

		// Token: 0x0400006D RID: 109
		private Label d;

		// Token: 0x0400006E RID: 110
		private Label e;

		// Token: 0x0400006F RID: 111
		private Label f;

		// Token: 0x04000070 RID: 112
		private Button a;

		// Token: 0x04000071 RID: 113
		private Button b;
	}
}
