using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.Schedule.EditControls;

namespace Janus.Windows.Schedule.Design
{
	// Token: 0x02000092 RID: 146
	internal partial class JNSBB : Form
	{
		// Token: 0x06000D3F RID: 3391 RVA: 0x00061AF3 File Offset: 0x0005FCF3
		internal JNSBB()
		{
			this.c();
		}

		// Token: 0x06000D41 RID: 3393 RVA: 0x00061B20 File Offset: 0x0005FD20
		public ScheduleFilterCondition a()
		{
			return this.a.a();
		}

		// Token: 0x06000D42 RID: 3394 RVA: 0x00061B2D File Offset: 0x0005FD2D
		public void a(ScheduleFilterCondition A_1)
		{
			this.a.a(A_1);
		}

		// Token: 0x06000D43 RID: 3395 RVA: 0x00061B3B File Offset: 0x0005FD3B
		internal JNSP b()
		{
			return this.a;
		}

		// Token: 0x06000D44 RID: 3396 RVA: 0x00061B43 File Offset: 0x0005FD43
		internal void a(JNSP A_1)
		{
			this.a = A_1;
			if (this.a != null)
			{
				this.a.a(this.a.Schedule);
				return;
			}
			this.a.a(null);
		}

		// Token: 0x06000D45 RID: 3397 RVA: 0x00061B78 File Offset: 0x0005FD78
		private void c()
		{
			this.a = new JNSAL();
			this.a = new Button();
			this.b = new Button();
			base.SuspendLayout();
			this.a.Anchor = (AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);
			this.a.DockPadding.All = 1;
			this.a.a(null);
			this.a.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.a.Location = new Point(0, 2);
			this.a.Name = global::a.a("ᓜᓌᓑᓎᓍᓞᓕᓎᒯᓒᓕᓝᓎᓛᒬᓘᓗᓍᓒᓝᓒᓘᓗᓜᒮᓍᓒᓝᓘᓛᒚ");
			this.a.Size = new Size(559, 293);
			this.a.TabIndex = 0;
			this.a.a(null);
			this.a.Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.a.DialogResult = DialogResult.OK;
			this.a.Location = new Point(388, 297);
			this.a.Name = global::a.a("ᓋᓝᓗᒸᓔ");
			this.a.Size = new Size(80, 24);
			this.a.TabIndex = 1;
			this.a.Text = global::a.a("ᒸᒴ");
			this.a.Click += this.b;
			this.b.Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.b.DialogResult = DialogResult.Cancel;
			this.b.Location = new Point(473, 297);
			this.b.Name = global::a.a("ᓋᓝᓗᒬᓊᓗᓌᓎᓕ");
			this.b.Size = new Size(80, 24);
			this.b.TabIndex = 2;
			this.b.Text = global::a.a("ᒬᓊᓗᓌᓎᓕ");
			this.b.Click += this.a;
			base.AcceptButton = this.a;
			base.CancelButton = this.b;
			base.ClientSize = new Size(560, 326);
			base.Controls.AddRange(new Control[]
			{
				this.b,
				this.a,
				this.a
			});
			base.DockPadding.Top = 4;
			base.Name = global::a.a("ᒯᓒᓕᓝᓎᓛᒮᓍᓒᓝᓘᓛᒭᓒᓊᓕᓘᓐ");
			this.Text = global::a.a("ᒯᓒᓕᓝᓎᓛᒮᓍᓒᓝᓘᓛᒭᓒᓊᓕᓘᓐ");
			base.ResumeLayout(false);
		}

		// Token: 0x06000D46 RID: 3398 RVA: 0x00061E07 File Offset: 0x00060007
		private void a(object A_1, EventArgs A_2)
		{
			base.Close();
		}

		// Token: 0x06000D47 RID: 3399 RVA: 0x00061E0F File Offset: 0x0006000F
		private void b(object A_1, EventArgs A_2)
		{
			if (this.a() != null)
			{
				this.a().a();
			}
			base.Close();
		}

		// Token: 0x04000617 RID: 1559
		private JNSAL a;

		// Token: 0x04000618 RID: 1560
		private Button a;

		// Token: 0x04000619 RID: 1561
		private Button b;

		// Token: 0x0400061B RID: 1563
		private JNSP a;
	}
}
