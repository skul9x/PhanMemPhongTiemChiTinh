using System;
using System.Drawing;

namespace Janus.Windows.UI.Dock
{
	// Token: 0x02000156 RID: 342
	internal class JNSBG
	{
		// Token: 0x06001D3A RID: 7482 RVA: 0x000B83A5 File Offset: 0x000B65A5
		internal JNSBG(UIPanelBase panel)
		{
			this.a = panel;
			this.a();
		}

		// Token: 0x06001D3B RID: 7483 RVA: 0x000B83BA File Offset: 0x000B65BA
		private void a()
		{
		}

		// Token: 0x06001D3C RID: 7484 RVA: 0x000B83BC File Offset: 0x000B65BC
		internal UIPanelBase a()
		{
			return this.a;
		}

		// Token: 0x06001D3D RID: 7485 RVA: 0x000B83C4 File Offset: 0x000B65C4
		internal Point a()
		{
			return this.a.Location;
		}

		// Token: 0x06001D3E RID: 7486 RVA: 0x000B83D1 File Offset: 0x000B65D1
		internal void a(Point A_1)
		{
			this.a.Location = A_1;
		}

		// Token: 0x06001D3F RID: 7487 RVA: 0x000B83DF File Offset: 0x000B65DF
		internal int a()
		{
			return this.a.Height;
		}

		// Token: 0x06001D40 RID: 7488 RVA: 0x000B83EC File Offset: 0x000B65EC
		internal void a(int A_1)
		{
			this.a.Height = A_1;
		}

		// Token: 0x06001D41 RID: 7489 RVA: 0x000B83FA File Offset: 0x000B65FA
		internal Rectangle a()
		{
			return this.a;
		}

		// Token: 0x06001D42 RID: 7490 RVA: 0x000B8402 File Offset: 0x000B6602
		internal void a(Rectangle A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06001D43 RID: 7491 RVA: 0x000B840B File Offset: 0x000B660B
		internal void a(Graphics A_1, Rectangle A_2)
		{
		}

		// Token: 0x04000C7D RID: 3197
		private UIPanelBase a;

		// Token: 0x04000C7E RID: 3198
		private Rectangle a;
	}
}
