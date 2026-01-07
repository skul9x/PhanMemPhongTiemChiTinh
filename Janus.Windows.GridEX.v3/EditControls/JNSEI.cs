using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace Janus.Windows.GridEX.EditControls
{
	// Token: 0x020001CA RID: 458
	internal class JNSEI : UserControl
	{
		// Token: 0x06001CA9 RID: 7337 RVA: 0x000AB180 File Offset: 0x000A9380
		internal JNSEI()
		{
			this.c();
		}

		// Token: 0x06001CAA RID: 7338 RVA: 0x000AB18E File Offset: 0x000A938E
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.a != null)
			{
				this.a.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06001CAB RID: 7339 RVA: 0x000AB1AD File Offset: 0x000A93AD
		public GridEXFilterCondition a()
		{
			return this.a.f();
		}

		// Token: 0x06001CAC RID: 7340 RVA: 0x000AB1BA File Offset: 0x000A93BA
		public void a(GridEXFilterCondition A_1)
		{
			this.a.a(A_1);
			this.a(EventArgs.Empty);
		}

		// Token: 0x06001CAD RID: 7341 RVA: 0x000AB1D3 File Offset: 0x000A93D3
		public GridEXTable b()
		{
			return this.a.g();
		}

		// Token: 0x06001CAE RID: 7342 RVA: 0x000AB1E0 File Offset: 0x000A93E0
		public void a(GridEXTable A_1)
		{
			this.a.a(A_1);
		}

		// Token: 0x06001CAF RID: 7343 RVA: 0x000AB1F0 File Offset: 0x000A93F0
		private void c()
		{
			this.a = new JNSDT();
			this.a = new Splitter();
			this.a = new Panel();
			this.a = new JNSBC();
			this.a = new Button();
			this.b = new Button();
			this.c = new Button();
			this.d = new Button();
			this.a.SuspendLayout();
			base.SuspendLayout();
			this.a.Dock = DockStyle.Top;
			this.a.a(null);
			this.a.ForeColor = SystemColors.WindowText;
			this.a.Location = new Point(1, 1);
			this.a.Name = global::a.a("ᓏᓒᓕᓝᓎᓛᒽᓎᓡᓝ");
			this.a.b(null);
			this.a.Size = new Size(573, 39);
			this.a.TabIndex = 0;
			this.a.Text = global::a.a("ᓏᓒᓕᓝᓎᓛᒽᓎᓡᓝᒲᓗᓍᓒᓌᓊᓝᓘᓛᒚ");
			this.a.Dock = DockStyle.Top;
			this.a.Location = new Point(1, 40);
			this.a.Name = global::a.a("ᓜᓙᓕᓒᓝᓝᓎᓛᒚ");
			this.a.Size = new Size(573, 4);
			this.a.TabIndex = 1;
			this.a.TabStop = false;
			this.a.Controls.AddRange(new Control[]
			{
				this.a,
				this.a,
				this.b,
				this.c,
				this.d
			});
			this.a.Dock = DockStyle.Fill;
			this.a.Location = new Point(1, 44);
			this.a.Name = global::a.a("ᓙᓊᓗᓎᓕᒚ");
			this.a.Size = new Size(573, 360);
			this.a.TabIndex = 7;
			this.a.Anchor = (AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);
			this.a.BorderStyle = Janus.Windows.GridEX.BorderStyle.Flat;
			this.a.a(null);
			this.a.FlatBorderColor = SystemColors.ControlDark;
			this.a.Location = new Point(4, 27);
			this.a.Name = global::a.a("ᓏᓒᓕᓝᓎᓛᒮᓍᓒᓝᓘᓛ");
			this.a.b(null);
			this.a.Size = new Size(564, 328);
			this.a.TabIndex = 11;
			this.a.a(null);
			this.a.Text = global::a.a("ᓐᓛᓒᓍᒮᓁᒬᓘᓖᓙᓘᓜᓒᓝᓎᒯᓒᓕᓝᓎᓛᒚ");
			this.a.ThemedAreas = ThemedArea.None;
			this.a.a(new EventHandler(this.c));
			this.a.c(new EventHandler(this.a));
			this.a.FlatStyle = FlatStyle.Popup;
			this.a.Location = new Point(376, 0);
			this.a.Name = global::a.a("ᓋᓝᓗᒬᓕᓎᓊᓛ");
			this.a.Size = new Size(120, 24);
			this.a.TabIndex = 10;
			this.a.Text = global::a.a("ᒬᓕᓎᓊᓛ");
			this.a.Click += this.b;
			this.b.FlatStyle = FlatStyle.Popup;
			this.b.Location = new Point(252, 0);
			this.b.Name = global::a.a("ᓋᓝᓗᒭᓎᓕᓎᓝᓎ");
			this.b.Size = new Size(120, 24);
			this.b.TabIndex = 8;
			this.b.Text = global::a.a("ᒭᓎᓕᓎᓝᓎᒉᒬᓘᓗᓍᓒᓝᓒᓘᓗ");
			this.b.Click += this.f;
			this.c.FlatStyle = FlatStyle.Popup;
			this.c.Location = new Point(128, 0);
			this.c.Name = global::a.a("ᓋᓝᓗᒪᓍᓍᒲᓗᓗᓎᓛ");
			this.c.Size = new Size(120, 24);
			this.c.TabIndex = 7;
			this.c.Text = global::a.a("ᒪᓍᓍᒉᒲᓗᓗᓎᓛᒉᒬᓘᓗᓍᓒᓝᓒᓘᓗ");
			this.c.Click += this.e;
			this.d.FlatStyle = FlatStyle.Popup;
			this.d.Location = new Point(4, 0);
			this.d.Name = global::a.a("ᓋᓝᓗᒪᓍᓍ");
			this.d.Size = new Size(120, 24);
			this.d.TabIndex = 6;
			this.d.Text = global::a.a("ᒪᓍᓍᒉᒬᓘᓗᓍᓒᓝᓒᓘᓗ");
			this.d.Click += this.d;
			base.Controls.AddRange(new Control[]
			{
				this.a,
				this.a,
				this.a
			});
			base.DockPadding.All = 1;
			this.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			base.Name = global::a.a("ᒰᓛᓒᓍᒮᓁᒯᓒᓕᓝᓎᓛᒬᓘᓗᓍᓒᓝᓒᓘᓗᓜᒮᓍᓒᓝᓘᓛ");
			base.Size = new Size(575, 405);
			this.a.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x06001CB0 RID: 7344 RVA: 0x000AB77D File Offset: 0x000A997D
		private void a(object A_1, EventArgs A_2)
		{
			this.a(A_2);
		}

		// Token: 0x06001CB1 RID: 7345 RVA: 0x000AB788 File Offset: 0x000A9988
		private void a(EventArgs A_1)
		{
			this.a.a(this.a());
			if (this.a() != null)
			{
				this.a.Enabled = (!this.a().a() || this.a().IsComposite);
			}
			else
			{
				this.a.Enabled = false;
			}
			this.c(null, A_1);
			this.OnFilterChanged(A_1);
		}

		// Token: 0x06001CB2 RID: 7346 RVA: 0x000AB7F1 File Offset: 0x000A99F1
		[MethodImpl(MethodImplOptions.Synchronized)]
		public void a(EventHandler A_1)
		{
			this.a = (EventHandler)Delegate.Combine(this.a, A_1);
		}

		// Token: 0x06001CB3 RID: 7347 RVA: 0x000AB80A File Offset: 0x000A9A0A
		[MethodImpl(MethodImplOptions.Synchronized)]
		public void b(EventHandler A_1)
		{
			this.a = (EventHandler)Delegate.Remove(this.a, A_1);
		}

		// Token: 0x06001CB4 RID: 7348 RVA: 0x000AB823 File Offset: 0x000A9A23
		protected virtual void OnFilterChanged(EventArgs e)
		{
			if (this.a != null)
			{
				this.a(this, e);
			}
		}

		// Token: 0x06001CB5 RID: 7349 RVA: 0x000AB83C File Offset: 0x000A9A3C
		private void b(object A_1, EventArgs A_2)
		{
			GridEXFilterCondition gridEXFilterCondition = this.a();
			gridEXFilterCondition.Clear();
			this.a.a(gridEXFilterCondition);
		}

		// Token: 0x06001CB6 RID: 7350 RVA: 0x000AB864 File Offset: 0x000A9A64
		private void c(object A_1, EventArgs A_2)
		{
			GridEXFilterCondition gridEXFilterCondition = this.a.h();
			this.a.b(gridEXFilterCondition);
			if (gridEXFilterCondition == null)
			{
				this.b.Enabled = false;
				this.d.Enabled = true;
				this.c.Enabled = false;
				return;
			}
			this.b.Enabled = true;
			this.c.Enabled = true;
			this.d.Enabled = true;
		}

		// Token: 0x06001CB7 RID: 7351 RVA: 0x000AB8D8 File Offset: 0x000A9AD8
		private void d(object A_1, EventArgs A_2)
		{
			if (this.a.f() == null)
			{
				this.a.a(new GridEXFilterCondition());
				return;
			}
			GridEXFilterCondition gridEXFilterCondition = this.a.f();
			GridEXFilterCondition gridEXFilterCondition2 = new GridEXFilterCondition();
			gridEXFilterCondition.AddCondition(gridEXFilterCondition2);
			this.a.a(gridEXFilterCondition);
			this.a.b(gridEXFilterCondition2);
		}

		// Token: 0x06001CB8 RID: 7352 RVA: 0x000AB934 File Offset: 0x000A9B34
		private void e(object A_1, EventArgs A_2)
		{
			if (this.a.f() != null)
			{
				GridEXFilterCondition gridEXFilterCondition = this.a.h();
				GridEXFilterCondition gridEXFilterCondition2 = new GridEXFilterCondition();
				gridEXFilterCondition.AddCondition(gridEXFilterCondition2);
				this.a.a(this.a.f());
				this.a.b(gridEXFilterCondition2);
			}
		}

		// Token: 0x06001CB9 RID: 7353 RVA: 0x000AB98C File Offset: 0x000A9B8C
		private void f(object A_1, EventArgs A_2)
		{
			if (this.a.f() != null)
			{
				GridEXFilterCondition gridEXFilterCondition = this.a.h();
				if (gridEXFilterCondition == this.a.f())
				{
					this.a.a(null);
					return;
				}
				gridEXFilterCondition.a().RemoveCondition(gridEXFilterCondition);
				this.a.a(this.a.f());
			}
		}

		// Token: 0x04000C84 RID: 3204
		private Splitter a;

		// Token: 0x04000C85 RID: 3205
		private Panel a;

		// Token: 0x04000C86 RID: 3206
		private JNSBC a;

		// Token: 0x04000C87 RID: 3207
		private Button a;

		// Token: 0x04000C88 RID: 3208
		private Button b;

		// Token: 0x04000C89 RID: 3209
		private Button c;

		// Token: 0x04000C8A RID: 3210
		private Button d;

		// Token: 0x04000C8B RID: 3211
		private JNSDT a;

		// Token: 0x04000C8C RID: 3212
		private Container a;

		// Token: 0x04000C8D RID: 3213
		private EventHandler a;
	}
}
