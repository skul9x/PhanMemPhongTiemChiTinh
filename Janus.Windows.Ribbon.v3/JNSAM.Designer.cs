namespace Janus.Windows.Ribbon
{
	// Token: 0x02000019 RID: 25
	internal partial class JNSAM : global::System.Windows.Forms.Form, global::Janus.Windows.Ribbon.JNSAG, global::Janus.Windows.Ribbon.JNST
	{
		// Token: 0x060004DD RID: 1245 RVA: 0x0001A55C File Offset: 0x0001875C
		protected override void Dispose(bool disposing)
		{
			this.g = true;
			this.q();
			this.v();
			this.w();
			if (this.a() != null)
			{
				this.a().X();
				if (base.Controls.Count > 0)
				{
					this.a().F();
				}
			}
			foreach (object obj in base.Controls)
			{
				global::System.Windows.Forms.Control control = (global::System.Windows.Forms.Control)obj;
				control.MouseEnter -= new global::System.EventHandler(this.c);
				control.MouseLeave -= new global::System.EventHandler(this.d);
			}
			if (this.b != null)
			{
				this.b.Hot = false;
			}
			this.a(null);
			if (this.a != null)
			{
				this.a.Active = false;
				if (this.a.a() is global::Janus.Windows.Ribbon.DropDownCommand)
				{
					((global::Janus.Windows.Ribbon.DropDownCommand)this.a.a()).b();
					if (this.a is global::Janus.Windows.Ribbon.JNSK)
					{
						((global::Janus.Windows.Ribbon.JNSK)this.a).a(false);
						this.a.Hot = false;
					}
				}
			}
			if (this.b != null)
			{
				this.b.MouseUp -= new global::System.Windows.Forms.MouseEventHandler(this.a);
				this.b.MouseDown -= new global::System.Windows.Forms.MouseEventHandler(this.b);
				this.b.b(new global::System.Windows.Forms.ScrollEventHandler(this.a));
			}
			if (this.a != null)
			{
				foreach (object obj2 in this.a)
				{
					global::Janus.Windows.Ribbon.JNSD jnsd = (global::Janus.Windows.Ribbon.JNSD)obj2;
					if (jnsd.CommandType == global::Janus.Windows.Ribbon.CommandType.Gallery)
					{
						((global::Janus.Windows.Ribbon.JNSCG)jnsd).Dispose();
					}
				}
			}
			this.DestroyHandle();
			base.Controls.Clear();
			if (this.a != null)
			{
				this.a.DestroyHandle();
				this.a = null;
			}
			this.a.SelectedItem = null;
			this.a = null;
			if (this.i() != null)
			{
				this.a(null);
			}
			if (disposing && this.a != null)
			{
				this.a.Dispose();
			}
			this.a = null;
			this.a(null);
			this.a = null;
			this.a = null;
			this.a = null;
			this.b = null;
			this.d = null;
			this.a = null;
			if (this.a != null)
			{
				foreach (object obj3 in this.a)
				{
					if (obj3 is global::Janus.Windows.Ribbon.JNSD)
					{
						((global::Janus.Windows.Ribbon.JNSD)obj3).Dispose();
					}
				}
				this.a.Clear();
				this.a = null;
			}
			this.a = null;
			global::Janus.Windows.Ribbon.JNSAG jnsag = this.a;
			base.Events.Dispose();
			base.Dispose(disposing);
		}

		// Token: 0x0400025E RID: 606
		protected global::System.Collections.ArrayList a;

		// Token: 0x0400025F RID: 607
		protected global::Janus.Windows.Ribbon.CommandCollection a;

		// Token: 0x04000264 RID: 612
		protected global::Janus.Windows.Ribbon.CommandBase a;

		// Token: 0x04000265 RID: 613
		internal global::Janus.Windows.Ribbon.JNSD a;

		// Token: 0x0400026B RID: 619
		private bool g;

		// Token: 0x0400026D RID: 621
		protected global::Janus.Windows.Ribbon.JNSD b;

		// Token: 0x04000270 RID: 624
		internal global::Janus.Windows.Ribbon.JNSAG a;

		// Token: 0x0400027B RID: 635
		private global::Janus.Windows.Ribbon.JNSBC b;

		// Token: 0x0400027C RID: 636
		private global::Janus.Windows.Ribbon.JNSD d;

		// Token: 0x04000284 RID: 644
		public global::Janus.Windows.Ribbon.JNSDG a;

		// Token: 0x04000285 RID: 645
		internal global::Janus.Windows.Ribbon.JNSDI a;

		// Token: 0x0400029A RID: 666
		protected global::System.Collections.Generic.IList<global::Janus.Windows.Ribbon.JNSCX> a;

		// Token: 0x0400029C RID: 668
		internal global::Janus.Windows.Common.JanusSuperTip a;

		// Token: 0x0400029D RID: 669
		private global::Janus.Windows.Ribbon.ButtonCommand a;

		// Token: 0x040002A0 RID: 672
		private global::System.ComponentModel.IContainer a;
	}
}
