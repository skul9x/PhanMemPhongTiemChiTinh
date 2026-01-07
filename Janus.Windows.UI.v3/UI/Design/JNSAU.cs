using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.UI.Tab;

namespace Janus.Windows.UI.Design
{
	// Token: 0x0200012D RID: 301
	internal partial class JNSAU : Form
	{
		// Token: 0x06001C88 RID: 7304 RVA: 0x000B56F8 File Offset: 0x000B38F8
		public JNSAU(UITab tabControl)
		{
			this.a();
			this.a.a(tabControl);
		}

		// Token: 0x06001C8A RID: 7306 RVA: 0x000B5734 File Offset: 0x000B3934
		private void a()
		{
			this.a = new JNSX();
			this.a = new Button();
			base.SuspendLayout();
			this.a.Anchor = (AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);
			this.a.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.a.Location = new Point(0, 0);
			this.a.Name = global::a.a("ᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒹᓊᓐᓎ");
			this.a.Size = new Size(523, 344);
			this.a.a(null);
			this.a.TabIndex = 0;
			this.a.Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.a.DialogResult = DialogResult.OK;
			this.a.Location = new Point(443, 350);
			this.a.Name = global::a.a("ᓋᓝᓗᒸᒴ");
			this.a.Size = new Size(80, 24);
			this.a.TabIndex = 0;
			this.a.Text = global::a.a("ᒸᒴ");
			this.a.Click += this.a;
			base.ClientSize = new Size(531, 381);
			base.Controls.Add(this.a);
			base.Controls.Add(this.a);
			base.Name = global::a.a("ᒽᓊᓋᒹᓊᓐᓎᓜᒭᓎᓜᓒᓐᓗᓎᓛ");
			this.Text = global::a.a("ᒽᓊᓋᒹᓊᓐᓎᓜᒭᓎᓜᓒᓐᓗᓎᓛ");
			base.ResumeLayout(false);
		}

		// Token: 0x06001C8B RID: 7307 RVA: 0x000B58D7 File Offset: 0x000B3AD7
		private void a(object A_1, EventArgs A_2)
		{
			this.a.f();
			base.Close();
		}

		// Token: 0x06001C8C RID: 7308 RVA: 0x000B58EB File Offset: 0x000B3AEB
		private void b(object A_1, EventArgs A_2)
		{
			base.Close();
		}

		// Token: 0x04000BF1 RID: 3057
		private Button a;

		// Token: 0x04000BF2 RID: 3058
		private JNSX a;
	}
}
