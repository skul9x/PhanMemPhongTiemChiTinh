using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Janus.Windows.ExplorerBar
{
	// Token: 0x02000008 RID: 8
	[ToolboxItem(false)]
	internal class JNSN : Control
	{
		// Token: 0x060001C1 RID: 449 RVA: 0x0000F0A0 File Offset: 0x0000D2A0
		internal JNSN(ExplorerBar explorerBar)
		{
			this.a();
			base.SetStyle(ControlStyles.Selectable, false);
			base.SetStyle(ControlStyles.DoubleBuffer, true);
			base.SetStyle(ControlStyles.UserPaint, true);
			base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
			base.TabStop = false;
			this.a = explorerBar;
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x0000F0F3 File Offset: 0x0000D2F3
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.a != null)
			{
				this.a.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060001C3 RID: 451 RVA: 0x0000F112 File Offset: 0x0000D312
		private void a()
		{
			this.a = new Container();
		}

		// Token: 0x060001C4 RID: 452 RVA: 0x0000F11F File Offset: 0x0000D31F
		protected override void OnResize(EventArgs e)
		{
			base.OnResize(e);
			this.b();
		}

		// Token: 0x060001C5 RID: 453 RVA: 0x0000F12E File Offset: 0x0000D32E
		protected override void OnPaint(PaintEventArgs e)
		{
			if (this.a != null)
			{
				this.a.b(e.Graphics);
			}
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x0000F14C File Offset: 0x0000D34C
		private void b()
		{
			Rectangle clientRectangle = base.ClientRectangle;
			Region region = new Region(clientRectangle);
			clientRectangle.Inflate(this.a, this.a);
			region.Exclude(clientRectangle);
			base.Region = region;
		}

		// Token: 0x040000AF RID: 175
		private Container a;

		// Token: 0x040000B0 RID: 176
		private ExplorerBar a;

		// Token: 0x040000B1 RID: 177
		internal int a;
	}
}
