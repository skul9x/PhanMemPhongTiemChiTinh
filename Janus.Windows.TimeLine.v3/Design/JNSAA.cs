using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace Janus.Windows.TimeLine.Design
{
	// Token: 0x02000095 RID: 149
	internal class JNSAA : UserControl
	{
		// Token: 0x06000B08 RID: 2824 RVA: 0x00043DC2 File Offset: 0x00041FC2
		internal JNSAA()
		{
			this.c();
		}

		// Token: 0x06000B09 RID: 2825 RVA: 0x00043DD0 File Offset: 0x00041FD0
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.a != null)
			{
				this.a.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000B0A RID: 2826 RVA: 0x00043DEF File Offset: 0x00041FEF
		public TimeLineFilterCondition a()
		{
			return this.a.f();
		}

		// Token: 0x06000B0B RID: 2827 RVA: 0x00043DFC File Offset: 0x00041FFC
		public void a(TimeLineFilterCondition A_1)
		{
			this.a.a(A_1);
			this.a(EventArgs.Empty);
		}

		// Token: 0x06000B0C RID: 2828 RVA: 0x00043E15 File Offset: 0x00042015
		public TimeLine b()
		{
			return this.a.g();
		}

		// Token: 0x06000B0D RID: 2829 RVA: 0x00043E22 File Offset: 0x00042022
		public void a(TimeLine A_1)
		{
			this.a.a(A_1);
		}

		// Token: 0x06000B0E RID: 2830 RVA: 0x00043E30 File Offset: 0x00042030
		private void c()
		{
			this.a = new JNSAR();
			this.a = new Splitter();
			this.a = new Panel();
			this.a = new JNSR();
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
			this.a.BorderStyle = Janus.Windows.TimeLine.BorderStyle.Flat;
			this.a.a(null);
			this.a.FlatBorderColor = SystemColors.ControlDark;
			this.a.Location = new Point(4, 27);
			this.a.Name = global::a.a("ᓏᓒᓕᓝᓎᓛᒮᓍᓒᓝᓘᓛ");
			this.a.b(null);
			this.a.Size = new Size(564, 328);
			this.a.TabIndex = 11;
			this.a.a(null);
			this.a.Text = global::a.a("ᓝᓒᓖᓎᒵᓒᓗᓎᒬᓘᓖᓙᓘᓜᓒᓝᓎᒯᓒᓕᓝᓎᓛᒚ");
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
			base.Name = global::a.a("ᒽᓒᓖᓎᒵᓒᓗᓎᒯᓒᓕᓝᓎᓛᒬᓘᓗᓍᓒᓝᓒᓘᓗᓜᒮᓍᓒᓝᓘᓛ");
			base.Size = new Size(575, 405);
			this.a.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x06000B0F RID: 2831 RVA: 0x000443BD File Offset: 0x000425BD
		private void a(object A_1, EventArgs A_2)
		{
			this.a(A_2);
		}

		// Token: 0x06000B10 RID: 2832 RVA: 0x000443C8 File Offset: 0x000425C8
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

		// Token: 0x06000B11 RID: 2833 RVA: 0x00044431 File Offset: 0x00042631
		[MethodImpl(MethodImplOptions.Synchronized)]
		public void a(EventHandler A_1)
		{
			this.a = (EventHandler)Delegate.Combine(this.a, A_1);
		}

		// Token: 0x06000B12 RID: 2834 RVA: 0x0004444A File Offset: 0x0004264A
		[MethodImpl(MethodImplOptions.Synchronized)]
		public void b(EventHandler A_1)
		{
			this.a = (EventHandler)Delegate.Remove(this.a, A_1);
		}

		// Token: 0x06000B13 RID: 2835 RVA: 0x00044463 File Offset: 0x00042663
		protected virtual void OnFilterChanged(EventArgs e)
		{
			if (this.a != null)
			{
				this.a(this, e);
			}
		}

		// Token: 0x06000B14 RID: 2836 RVA: 0x0004447C File Offset: 0x0004267C
		private void b(object A_1, EventArgs A_2)
		{
			TimeLineFilterCondition timeLineFilterCondition = this.a();
			timeLineFilterCondition.Clear();
			this.a.a(timeLineFilterCondition);
		}

		// Token: 0x06000B15 RID: 2837 RVA: 0x000444A4 File Offset: 0x000426A4
		private void c(object A_1, EventArgs A_2)
		{
			TimeLineFilterCondition timeLineFilterCondition = this.a.h();
			this.a.b(timeLineFilterCondition);
			if (timeLineFilterCondition == null)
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

		// Token: 0x06000B16 RID: 2838 RVA: 0x00044518 File Offset: 0x00042718
		private void d(object A_1, EventArgs A_2)
		{
			if (this.a.f() == null)
			{
				this.a.a(new TimeLineFilterCondition());
				return;
			}
			TimeLineFilterCondition timeLineFilterCondition = this.a.f();
			TimeLineFilterCondition timeLineFilterCondition2 = new TimeLineFilterCondition();
			timeLineFilterCondition.AddCondition(timeLineFilterCondition2);
			this.a.a(timeLineFilterCondition);
			this.a.b(timeLineFilterCondition2);
		}

		// Token: 0x06000B17 RID: 2839 RVA: 0x00044574 File Offset: 0x00042774
		private void e(object A_1, EventArgs A_2)
		{
			if (this.a.f() != null)
			{
				TimeLineFilterCondition timeLineFilterCondition = this.a.h();
				TimeLineFilterCondition timeLineFilterCondition2 = new TimeLineFilterCondition();
				timeLineFilterCondition.AddCondition(timeLineFilterCondition2);
				this.a.a(this.a.f());
				this.a.b(timeLineFilterCondition2);
			}
		}

		// Token: 0x06000B18 RID: 2840 RVA: 0x000445CC File Offset: 0x000427CC
		private void f(object A_1, EventArgs A_2)
		{
			if (this.a.f() != null)
			{
				TimeLineFilterCondition timeLineFilterCondition = this.a.h();
				if (timeLineFilterCondition == this.a.f())
				{
					this.a.a(null);
					return;
				}
				timeLineFilterCondition.a().RemoveCondition(timeLineFilterCondition);
				this.a.a(this.a.f());
			}
		}

		// Token: 0x0400051E RID: 1310
		private Splitter a;

		// Token: 0x0400051F RID: 1311
		private Panel a;

		// Token: 0x04000520 RID: 1312
		private JNSR a;

		// Token: 0x04000521 RID: 1313
		private Button a;

		// Token: 0x04000522 RID: 1314
		private Button b;

		// Token: 0x04000523 RID: 1315
		private Button c;

		// Token: 0x04000524 RID: 1316
		private Button d;

		// Token: 0x04000525 RID: 1317
		private JNSAR a;

		// Token: 0x04000526 RID: 1318
		private Container a;

		// Token: 0x04000527 RID: 1319
		private EventHandler a;
	}
}
