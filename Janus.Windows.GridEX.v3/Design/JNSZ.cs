using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Janus.Windows.GridEX.Design
{
	// Token: 0x020000BD RID: 189
	internal partial class JNSZ : Form
	{
		// Token: 0x060014CC RID: 5324 RVA: 0x000809D8 File Offset: 0x0007EBD8
		private void a()
		{
			this.a = new Button();
			this.b = new Button();
			this.a = new JNSCY();
			base.SuspendLayout();
			this.a.DialogResult = DialogResult.OK;
			this.a.Location = new Point(174, 262);
			this.a.Name = global::a.a("ᓋᓝᓗᒸᓔ");
			this.a.Size = new Size(80, 28);
			this.a.TabIndex = 1;
			this.a.Text = global::a.a("ᒸᒴ");
			this.a.UseVisualStyleBackColor = true;
			this.b.DialogResult = DialogResult.Cancel;
			this.b.Location = new Point(260, 261);
			this.b.Name = global::a.a("ᓋᓝᓗᒬᓊᓗᓌᓎᓕ");
			this.b.Size = new Size(80, 28);
			this.b.TabIndex = 2;
			this.b.Text = global::a.a("ᒬᓊᓗᓌᓎᓕ");
			this.b.UseVisualStyleBackColor = true;
			this.a.a(new GridEXColumn[0]);
			this.a.Location = new Point(2, 34);
			this.a.Name = global::a.a("ᓌᓘᓖᓙᓘᓜᓒᓝᓎᒬᓘᓕᓞᓖᓗᓜᒬᓑᓘᓘᓜᓎᓛᒚ");
			this.a.Size = new Size(511, 221);
			this.a.TabIndex = 3;
			base.AcceptButton = this.a;
			base.AutoScaleDimensions = new SizeF(6f, 13f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.CancelButton = this.b;
			base.ClientSize = new Size(514, 299);
			base.Controls.Add(this.a);
			base.Controls.Add(this.b);
			base.Controls.Add(this.a);
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.Name = global::a.a("ᒬᓘᓖᓙᓘᓜᓒᓝᓎᒬᓘᓕᓞᓖᓗᓜᒭᓒᓊᓕᓘᓐ");
			this.Text = global::a.a("ᒬᓘᓖᓙᓘᓜᓒᓝᓎᒉᒬᓘᓕᓞᓖᓗᓜ");
			base.ResumeLayout(false);
		}

		// Token: 0x060014CD RID: 5325 RVA: 0x00080C0D File Offset: 0x0007EE0D
		internal JNSZ()
		{
			this.a();
		}

		// Token: 0x060014CE RID: 5326 RVA: 0x00080C1B File Offset: 0x0007EE1B
		internal GridEXTable b()
		{
			return this.a.b();
		}

		// Token: 0x060014CF RID: 5327 RVA: 0x00080C28 File Offset: 0x0007EE28
		internal void a(GridEXTable A_1)
		{
			this.a.a(A_1);
		}

		// Token: 0x060014D0 RID: 5328 RVA: 0x00080C36 File Offset: 0x0007EE36
		public GridEXColumn[] c()
		{
			return this.a.c();
		}

		// Token: 0x060014D1 RID: 5329 RVA: 0x00080C43 File Offset: 0x0007EE43
		public void a(GridEXColumn[] A_1)
		{
			this.a.a(A_1);
		}

		// Token: 0x0400076B RID: 1899
		private Button a;

		// Token: 0x0400076C RID: 1900
		private Button b;

		// Token: 0x0400076D RID: 1901
		private JNSCY a;
	}
}
