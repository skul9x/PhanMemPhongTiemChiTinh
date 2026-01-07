using System;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.Design.Behavior;

namespace Janus.Windows.Ribbon.Design
{
	// Token: 0x020000A9 RID: 169
	internal class JNSCJ : Behavior
	{
		// Token: 0x06000E47 RID: 3655 RVA: 0x000608A8 File Offset: 0x0005EAA8
		internal JNSCJ(RibbonTab tab, RibbonDesigner designer)
		{
			this.a = tab;
			this.a = designer;
			this.a = Cursor.Position;
		}

		// Token: 0x06000E48 RID: 3656 RVA: 0x000608C9 File Offset: 0x0005EAC9
		public override bool OnMouseDown(Glyph g, MouseButtons button, Point mouseLoc)
		{
			return base.OnMouseDown(g, button, mouseLoc);
		}

		// Token: 0x06000E49 RID: 3657 RVA: 0x000608D4 File Offset: 0x0005EAD4
		public override bool OnMouseUp(Glyph g, MouseButtons button)
		{
			return base.OnMouseUp(g, button);
		}

		// Token: 0x06000E4A RID: 3658 RVA: 0x000608DE File Offset: 0x0005EADE
		public override bool OnMouseMove(Glyph g, MouseButtons button, Point mouseLoc)
		{
			if (button == MouseButtons.Left && !this.a.IsEmpty && this.a(this.a))
			{
				this.a.a(this.a);
			}
			return base.OnMouseMove(g, button, mouseLoc);
		}

		// Token: 0x06000E4B RID: 3659 RVA: 0x00060920 File Offset: 0x0005EB20
		internal bool a(Point A_1)
		{
			Point position = Cursor.Position;
			int x = position.X;
			int y = position.Y;
			Size dragSize = SystemInformation.DragSize;
			Rectangle rectangle = new Rectangle(A_1.X - dragSize.Width, A_1.Y - dragSize.Height, dragSize.Width * 2, dragSize.Height * 2);
			return !rectangle.Contains(x, y);
		}

		// Token: 0x0400071E RID: 1822
		private RibbonTab a;

		// Token: 0x0400071F RID: 1823
		private RibbonDesigner a;

		// Token: 0x04000720 RID: 1824
		private Point a;
	}
}
