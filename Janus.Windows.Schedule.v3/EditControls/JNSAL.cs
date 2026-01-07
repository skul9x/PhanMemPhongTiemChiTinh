using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace Janus.Windows.Schedule.EditControls
{
	// Token: 0x020000E0 RID: 224
	internal class JNSAL : UserControl
	{
		// Token: 0x06000EE8 RID: 3816 RVA: 0x0006E9AA File Offset: 0x0006CBAA
		internal JNSAL()
		{
			this.c();
		}

		// Token: 0x06000EE9 RID: 3817 RVA: 0x0006E9B8 File Offset: 0x0006CBB8
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.a != null)
			{
				this.a.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000EEA RID: 3818 RVA: 0x0006E9D7 File Offset: 0x0006CBD7
		public ScheduleFilterCondition a()
		{
			return this.a.f();
		}

		// Token: 0x06000EEB RID: 3819 RVA: 0x0006E9E4 File Offset: 0x0006CBE4
		public void a(ScheduleFilterCondition A_1)
		{
			this.a.a(A_1);
			this.a(EventArgs.Empty);
		}

		// Token: 0x06000EEC RID: 3820 RVA: 0x0006E9FD File Offset: 0x0006CBFD
		public Schedule b()
		{
			return this.a.g();
		}

		// Token: 0x06000EED RID: 3821 RVA: 0x0006EA0A File Offset: 0x0006CC0A
		public void a(Schedule A_1)
		{
			this.a.a(A_1);
		}

		// Token: 0x06000EEE RID: 3822 RVA: 0x0006EA18 File Offset: 0x0006CC18
		private void c()
		{
			this.a = new JNSAD();
			this.a = new Splitter();
			this.a = new Panel();
			this.a = new JNSX();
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
			this.a.BorderStyle = Janus.Windows.Schedule.BorderStyle.Flat;
			this.a.a(null);
			this.a.FlatBorderColor = SystemColors.ControlDark;
			this.a.Location = new Point(4, 27);
			this.a.Name = global::a.a("ᓏᓒᓕᓝᓎᓛᒮᓍᓒᓝᓘᓛ");
			this.a.b(null);
			this.a.Size = new Size(564, 328);
			this.a.TabIndex = 11;
			this.a.a(null);
			this.a.Text = global::a.a("ᒼᓌᓑᓎᓍᓞᓕᓎᒬᓘᓖᓙᓘᓜᓒᓝᓎᒯᓒᓕᓝᓎᓛᒚ");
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
			base.Name = global::a.a("ᒼᓌᓑᓎᓍᓞᓕᓎᒯᓒᓕᓝᓎᓛᒬᓘᓗᓍᓒᓝᓒᓘᓗᓜᒮᓍᓒᓝᓘᓛ");
			base.Size = new Size(575, 405);
			this.a.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x06000EEF RID: 3823 RVA: 0x0006EFA5 File Offset: 0x0006D1A5
		private void a(object A_1, EventArgs A_2)
		{
			this.a(A_2);
		}

		// Token: 0x06000EF0 RID: 3824 RVA: 0x0006EFB0 File Offset: 0x0006D1B0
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

		// Token: 0x06000EF1 RID: 3825 RVA: 0x0006F019 File Offset: 0x0006D219
		[MethodImpl(MethodImplOptions.Synchronized)]
		public void a(EventHandler A_1)
		{
			this.a = (EventHandler)Delegate.Combine(this.a, A_1);
		}

		// Token: 0x06000EF2 RID: 3826 RVA: 0x0006F032 File Offset: 0x0006D232
		[MethodImpl(MethodImplOptions.Synchronized)]
		public void b(EventHandler A_1)
		{
			this.a = (EventHandler)Delegate.Remove(this.a, A_1);
		}

		// Token: 0x06000EF3 RID: 3827 RVA: 0x0006F04B File Offset: 0x0006D24B
		protected virtual void OnFilterChanged(EventArgs e)
		{
			if (this.a != null)
			{
				this.a(this, e);
			}
		}

		// Token: 0x06000EF4 RID: 3828 RVA: 0x0006F064 File Offset: 0x0006D264
		private void b(object A_1, EventArgs A_2)
		{
			ScheduleFilterCondition scheduleFilterCondition = this.a();
			scheduleFilterCondition.Clear();
			this.a.a(scheduleFilterCondition);
		}

		// Token: 0x06000EF5 RID: 3829 RVA: 0x0006F08C File Offset: 0x0006D28C
		private void c(object A_1, EventArgs A_2)
		{
			ScheduleFilterCondition scheduleFilterCondition = this.a.h();
			this.a.b(scheduleFilterCondition);
			if (scheduleFilterCondition == null)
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

		// Token: 0x06000EF6 RID: 3830 RVA: 0x0006F100 File Offset: 0x0006D300
		private void d(object A_1, EventArgs A_2)
		{
			if (this.a.f() == null)
			{
				this.a.a(new ScheduleFilterCondition());
				return;
			}
			ScheduleFilterCondition scheduleFilterCondition = this.a.f();
			ScheduleFilterCondition scheduleFilterCondition2 = new ScheduleFilterCondition();
			scheduleFilterCondition.AddCondition(scheduleFilterCondition2);
			this.a.a(scheduleFilterCondition);
			this.a.b(scheduleFilterCondition2);
		}

		// Token: 0x06000EF7 RID: 3831 RVA: 0x0006F15C File Offset: 0x0006D35C
		private void e(object A_1, EventArgs A_2)
		{
			if (this.a.f() != null)
			{
				ScheduleFilterCondition scheduleFilterCondition = this.a.h();
				ScheduleFilterCondition scheduleFilterCondition2 = new ScheduleFilterCondition();
				scheduleFilterCondition.AddCondition(scheduleFilterCondition2);
				this.a.a(this.a.f());
				this.a.b(scheduleFilterCondition2);
			}
		}

		// Token: 0x06000EF8 RID: 3832 RVA: 0x0006F1B4 File Offset: 0x0006D3B4
		private void f(object A_1, EventArgs A_2)
		{
			if (this.a.f() != null)
			{
				ScheduleFilterCondition scheduleFilterCondition = this.a.h();
				if (scheduleFilterCondition == this.a.f())
				{
					this.a.a(null);
					return;
				}
				scheduleFilterCondition.a.a().RemoveCondition(scheduleFilterCondition);
				this.a.a(this.a.f());
			}
		}

		// Token: 0x0400072D RID: 1837
		private Splitter a;

		// Token: 0x0400072E RID: 1838
		private Panel a;

		// Token: 0x0400072F RID: 1839
		private JNSX a;

		// Token: 0x04000730 RID: 1840
		private Button a;

		// Token: 0x04000731 RID: 1841
		private Button b;

		// Token: 0x04000732 RID: 1842
		private Button c;

		// Token: 0x04000733 RID: 1843
		private Button d;

		// Token: 0x04000734 RID: 1844
		private JNSAD a;

		// Token: 0x04000735 RID: 1845
		private Container a;

		// Token: 0x04000736 RID: 1846
		private EventHandler a;
	}
}
