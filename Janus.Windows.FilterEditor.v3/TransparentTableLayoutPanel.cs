using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Janus.Windows.FilterEditor
{
	// Token: 0x02000002 RID: 2
	[ToolboxItem(false)]
	public class TransparentTableLayoutPanel : TableLayoutPanel
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.a != null)
			{
				this.a.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000002 RID: 2 RVA: 0x0000206F File Offset: 0x0000026F
		private void a()
		{
			this.a = new Container();
		}

		// Token: 0x06000003 RID: 3 RVA: 0x0000207C File Offset: 0x0000027C
		public TransparentTableLayoutPanel()
		{
			this.a();
			base.SetStyle(ControlStyles.UserPaint, true);
			base.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
			base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
			this.BackColor = Color.Transparent;
		}

		// Token: 0x04000001 RID: 1
		private IContainer a;
	}
}
