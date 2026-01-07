using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.ButtonBar.Design;

namespace Janus.Windows.ButtonBar
{
	// Token: 0x02000023 RID: 35
	[ToolboxItem(false)]
	[Designer(typeof(ContainerDesigner))]
	public class ButtonBarContainerControl : Panel
	{
		// Token: 0x06000376 RID: 886 RVA: 0x000187C5 File Offset: 0x000169C5
		public ButtonBarContainerControl()
		{
			base.SetStyle(ControlStyles.ContainerControl, true);
			base.SetStyle(ControlStyles.ResizeRedraw, true);
			base.SetStyle(ControlStyles.UserPaint, true);
			base.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
			base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
			this.a();
		}

		// Token: 0x06000377 RID: 887 RVA: 0x00018804 File Offset: 0x00016A04
		internal ButtonBarContainerControl(ButtonBar owner, ButtonBarGroup group)
		{
			base.SetStyle(ControlStyles.ContainerControl, true);
			base.SetStyle(ControlStyles.ResizeRedraw, true);
			base.SetStyle(ControlStyles.UserPaint, true);
			base.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
			base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
			this.a();
			this.a = owner;
			this.a = group;
		}

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x06000378 RID: 888 RVA: 0x0001885C File Offset: 0x00016A5C
		public ButtonBar ButtonBar
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x06000379 RID: 889 RVA: 0x00018864 File Offset: 0x00016A64
		public ButtonBarGroup Group
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x0600037A RID: 890 RVA: 0x0001886C File Offset: 0x00016A6C
		protected override void OnPaintBackground(PaintEventArgs e)
		{
		}

		// Token: 0x0600037B RID: 891 RVA: 0x00018870 File Offset: 0x00016A70
		protected override void OnPaint(PaintEventArgs e)
		{
			bool flag = false;
			if (this.a != null)
			{
				if (this.a.a(OwnerDrawnArea.GroupBackground))
				{
					DrawButtonBarAreaEventArgs drawButtonBarAreaEventArgs = new DrawButtonBarAreaEventArgs(e.Graphics, this.a, ButtonBarArea.GroupBackground, this.a.b, this.a);
					this.a.a(drawButtonBarAreaEventArgs);
					flag = drawButtonBarAreaEventArgs.Handled;
				}
				if (!flag)
				{
					this.a.a(e.Graphics, base.ClientRectangle, e.ClipRectangle);
				}
			}
		}

		// Token: 0x0600037C RID: 892 RVA: 0x000188EC File Offset: 0x00016AEC
		protected override void Dispose(bool disposing)
		{
			if (this.a != null && this.a.Container)
			{
				this.a.Container = false;
				this.a.a(true);
			}
			if (base.ContainsFocus)
			{
				JNSJ.a(this.a);
			}
			if (disposing && this.a != null)
			{
				this.a.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600037D RID: 893 RVA: 0x00018956 File Offset: 0x00016B56
		private void a()
		{
			this.a = new Container();
		}

		// Token: 0x0400018F RID: 399
		private Container a;

		// Token: 0x04000190 RID: 400
		internal ButtonBar a;

		// Token: 0x04000191 RID: 401
		internal ButtonBarGroup a;

		// Token: 0x04000192 RID: 402
		internal Brush a;

		// Token: 0x04000193 RID: 403
		internal bool a;
	}
}
