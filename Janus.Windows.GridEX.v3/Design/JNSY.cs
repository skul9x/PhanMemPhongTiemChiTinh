using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.GridEX.Design.Designer;

namespace Janus.Windows.GridEX.Design
{
	// Token: 0x020000BC RID: 188
	internal partial class JNSY : Form
	{
		// Token: 0x060014C4 RID: 5316 RVA: 0x000806FB File Offset: 0x0007E8FB
		internal JNSY()
		{
			this.b();
		}

		// Token: 0x060014C5 RID: 5317 RVA: 0x00080709 File Offset: 0x0007E909
		private void a(object A_1, EventArgs A_2)
		{
		}

		// Token: 0x060014C6 RID: 5318 RVA: 0x0008070B File Offset: 0x0007E90B
		internal GridEXCustomGroupRowCollection a()
		{
			return this.a;
		}

		// Token: 0x060014C7 RID: 5319 RVA: 0x00080713 File Offset: 0x0007E913
		internal void a(GridEXCustomGroupRowCollection A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				((JNSI)this.a).SelectedObject = this.a;
			}
		}

		// Token: 0x060014C8 RID: 5320 RVA: 0x00080736 File Offset: 0x0007E936
		private void b(object A_1, EventArgs A_2)
		{
			if (!((JNSI)this.a).CommitChanges())
			{
				base.DialogResult = DialogResult.None;
			}
		}

		// Token: 0x060014CA RID: 5322 RVA: 0x0008076C File Offset: 0x0007E96C
		private void b()
		{
			this.a = new JNSDF();
			this.a = new Button();
			this.b = new Button();
			base.SuspendLayout();
			this.a.Location = new Point(6, 0);
			this.a.Name = global::a.a("ᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒹᓊᓐᓎᒚ");
			this.a.Size = new Size(576, 310);
			this.a.TabIndex = 0;
			this.a.DialogResult = DialogResult.OK;
			this.a.Location = new Point(416, 316);
			this.a.Name = global::a.a("ᓋᓝᓗᒸᒴ");
			this.a.Size = new Size(80, 28);
			this.a.TabIndex = 1;
			this.a.Text = global::a.a("ᒸᒴ");
			this.a.UseVisualStyleBackColor = true;
			this.a.Click += this.b;
			this.b.DialogResult = DialogResult.Cancel;
			this.b.Location = new Point(502, 316);
			this.b.Name = global::a.a("ᓋᓝᓗᒬᓊᓗᓌᓎᓕ");
			this.b.Size = new Size(80, 28);
			this.b.TabIndex = 2;
			this.b.Text = global::a.a("ᒬᓊᓗᓌᓎᓕ");
			this.b.UseVisualStyleBackColor = true;
			base.AcceptButton = this.a;
			base.AutoScaleDimensions = new SizeF(6f, 13f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.CancelButton = this.b;
			base.ClientSize = new Size(586, 351);
			base.Controls.Add(this.b);
			base.Controls.Add(this.a);
			base.Controls.Add(this.a);
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.Name = global::a.a("ᒬᓞᓜᓝᓘᓖᒰᓛᓘᓞᓙᒻᓘᓠᓜᒭᓒᓊᓕᓘᓐ");
			this.Text = global::a.a("ᒬᓞᓜᓝᓘᓖᒉᒰᓛᓘᓞᓙᒉᒻᓘᓠᓜ");
			base.Load += this.a;
			base.ResumeLayout(false);
		}

		// Token: 0x04000765 RID: 1893
		private GridEXCustomGroupRowCollection a;

		// Token: 0x04000767 RID: 1895
		private JNSDF a;

		// Token: 0x04000768 RID: 1896
		private Button a;

		// Token: 0x04000769 RID: 1897
		private Button b;
	}
}
