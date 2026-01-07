using System;
using System.ComponentModel;
using System.Drawing;
using System.Resources;
using System.Windows.Forms;
using Janus.Windows.GridEX.EditControls;

namespace Janus.Windows.GridEX.Design
{
	// Token: 0x0200018A RID: 394
	internal partial class JNSDX : Form
	{
		// Token: 0x06001B4F RID: 6991 RVA: 0x000A22F7 File Offset: 0x000A04F7
		internal JNSDX()
		{
			this.c();
			base.StartPosition = FormStartPosition.CenterScreen;
		}

		// Token: 0x06001B51 RID: 6993 RVA: 0x000A232B File Offset: 0x000A052B
		public GridEXFilterCondition a()
		{
			return this.a.a();
		}

		// Token: 0x06001B52 RID: 6994 RVA: 0x000A2338 File Offset: 0x000A0538
		public void a(GridEXFilterCondition A_1)
		{
			this.a.a(A_1);
		}

		// Token: 0x06001B53 RID: 6995 RVA: 0x000A2346 File Offset: 0x000A0546
		internal GridEXTable b()
		{
			return this.a;
		}

		// Token: 0x06001B54 RID: 6996 RVA: 0x000A234E File Offset: 0x000A054E
		internal void a(GridEXTable A_1)
		{
			this.a = A_1;
			this.a.a(this.a);
		}

		// Token: 0x06001B55 RID: 6997 RVA: 0x000A2368 File Offset: 0x000A0568
		private void c()
		{
			ResourceManager resourceManager = new ResourceManager(typeof(JNSDX));
			this.a = new JNSEI();
			this.a = new Button();
			this.b = new Button();
			base.SuspendLayout();
			this.a.Anchor = (AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);
			this.a.DockPadding.All = 1;
			this.a.a(null);
			this.a.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.a.Location = new Point(0, 2);
			this.a.Name = global::a.a("ᓐᓛᓒᓍᒮᓁᒯᓒᓕᓝᓎᓛᒬᓘᓗᓍᓒᓝᓒᓘᓗᓜᒮᓍᓒᓝᓘᓛᒚ");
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
			base.Icon = (Icon)resourceManager.GetObject(global::a.a("ᒍᓝᓑᓒᓜᒗᒲᓌᓘᓗ"));
			base.Name = global::a.a("ᒯᓒᓕᓝᓎᓛᒮᓍᓒᓝᓘᓛᒭᓒᓊᓕᓘᓐ");
			this.Text = global::a.a("ᒯᓒᓕᓝᓎᓛᒮᓍᓒᓝᓘᓛᒭᓒᓊᓕᓘᓐ");
			base.ResumeLayout(false);
		}

		// Token: 0x06001B56 RID: 6998 RVA: 0x000A2622 File Offset: 0x000A0822
		private void a(object A_1, EventArgs A_2)
		{
			base.Close();
		}

		// Token: 0x06001B57 RID: 6999 RVA: 0x000A262A File Offset: 0x000A082A
		private void b(object A_1, EventArgs A_2)
		{
			if (this.a() != null)
			{
				this.a().a();
			}
			base.Close();
		}

		// Token: 0x04000B62 RID: 2914
		private JNSEI a;

		// Token: 0x04000B63 RID: 2915
		private Button a;

		// Token: 0x04000B64 RID: 2916
		private Button b;

		// Token: 0x04000B66 RID: 2918
		private GridEXTable a;
	}
}
