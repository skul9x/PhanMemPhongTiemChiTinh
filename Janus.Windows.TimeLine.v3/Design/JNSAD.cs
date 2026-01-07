using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Janus.Data;
using Janus.Windows.TimeLine.Data;

namespace Janus.Windows.TimeLine.Design
{
	// Token: 0x02000055 RID: 85
	internal partial class JNSAD : Form
	{
		// Token: 0x06000864 RID: 2148 RVA: 0x00031507 File Offset: 0x0002F707
		internal JNSAD()
		{
			this.c();
		}

		// Token: 0x06000866 RID: 2150 RVA: 0x00031534 File Offset: 0x0002F734
		public TimeLineFilterCondition a()
		{
			return this.a.a();
		}

		// Token: 0x06000867 RID: 2151 RVA: 0x00031541 File Offset: 0x0002F741
		public void a(TimeLineFilterCondition A_1)
		{
			this.a.a(A_1);
		}

		// Token: 0x06000868 RID: 2152 RVA: 0x0003154F File Offset: 0x0002F74F
		internal IConditionOwner b()
		{
			return this.a;
		}

		// Token: 0x06000869 RID: 2153 RVA: 0x00031557 File Offset: 0x0002F757
		internal void a(IConditionOwner A_1)
		{
			this.a = A_1;
			if (this.a != null)
			{
				this.a.a(((JNSK)this.a.Table).a());
				return;
			}
			this.a.a(null);
		}

		// Token: 0x0600086A RID: 2154 RVA: 0x00031598 File Offset: 0x0002F798
		private void c()
		{
			this.a = new JNSAA();
			this.a = new Button();
			this.b = new Button();
			base.SuspendLayout();
			this.a.Anchor = (AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);
			this.a.DockPadding.All = 1;
			this.a.a(null);
			this.a.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.a.Location = new Point(0, 2);
			this.a.Name = global::a.a("ᓝᓒᓖᓎᒵᓒᓗᓎᒯᓒᓕᓝᓎᓛᒬᓘᓗᓍᓒᓝᓒᓘᓗᓜᒮᓍᓒᓝᓘᓛᒚ");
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

		// Token: 0x0600086B RID: 2155 RVA: 0x00031827 File Offset: 0x0002FA27
		private void a(object A_1, EventArgs A_2)
		{
			base.Close();
		}

		// Token: 0x0600086C RID: 2156 RVA: 0x0003182F File Offset: 0x0002FA2F
		private void b(object A_1, EventArgs A_2)
		{
			if (this.a() != null)
			{
				this.a().a();
			}
			base.Close();
		}

		// Token: 0x0400037C RID: 892
		private JNSAA a;

		// Token: 0x0400037D RID: 893
		private Button a;

		// Token: 0x0400037E RID: 894
		private Button b;

		// Token: 0x04000380 RID: 896
		private IConditionOwner a;
	}
}
