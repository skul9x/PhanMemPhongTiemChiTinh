using System;
using System.Collections;
using System.Drawing;
using System.Windows.Forms;

namespace Janus.Windows.Ribbon
{
	// Token: 0x020000DE RID: 222
	internal class JNSCD : JNSD, JNSJ
	{
		// Token: 0x06000F3F RID: 3903 RVA: 0x000674E8 File Offset: 0x000656E8
		public JNSCD(Ribbon ribbon, JNSCV qaBarOwner) : base(null, ribbon, null)
		{
			this.a = ribbon;
			this.a = qaBarOwner;
		}

		// Token: 0x06000F40 RID: 3904 RVA: 0x00067501 File Offset: 0x00065701
		public override void Invalidate()
		{
			if (this.a != null)
			{
				this.a.Invalidate();
			}
		}

		// Token: 0x06000F41 RID: 3905 RVA: 0x00067516 File Offset: 0x00065716
		public override void CalculateFullItemWidth(Graphics g, JNSF textRenderer, Font font)
		{
			this.a = 13;
		}

		// Token: 0x06000F42 RID: 3906 RVA: 0x00067520 File Offset: 0x00065720
		public override void ComputeLayout(Graphics g, JNSF textRenderer, int left, int top, int width, int itemHeight)
		{
			this.a = new Rectangle(left, top, width, itemHeight);
		}

		// Token: 0x06000F43 RID: 3907 RVA: 0x00067534 File Offset: 0x00065734
		public override void Paint(Graphics g, JNSF textRenderer, JNSDG colorScheme, Font font, Color foreColor, Rectangle clipRectangle)
		{
			if (this.Hot || this.Active)
			{
				if (this.Selected || this.Pushed)
				{
					JNSBL.c(g, this.a, colorScheme, true);
				}
				else
				{
					JNSBL.e(g, this.a, colorScheme, true);
				}
			}
			else if (this.Selected)
			{
				JNSBL.d(g, this.a, colorScheme, true);
			}
			Pen pen = new Pen(Color.FromArgb(130, Color.White));
			Pen pen2 = new Pen(colorScheme.bU);
			Rectangle a_ = this.a;
			a_.Inflate(-1, -1);
			a_.Offset(-2, 1);
			JNSDL.b(g, a_.Width, a_, 1, pen);
			JNSDL.b(g, a_.Width - 2, a_, 1, pen2);
			a_.Offset(4, 0);
			JNSDL.b(g, a_.Width, a_, 1, pen);
			JNSDL.b(g, a_.Width - 2, a_, 1, pen2);
			pen2.Dispose();
			pen.Dispose();
		}

		// Token: 0x06000F44 RID: 3908 RVA: 0x0006762B File Offset: 0x0006582B
		public override void OnMouseDown(MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Left)
			{
				this.a();
			}
		}

		// Token: 0x06000F45 RID: 3909 RVA: 0x00067640 File Offset: 0x00065840
		public new void a()
		{
			ArrayList layoutItems = this.a.a();
			JNSCC jnscc = new JNSCC(this.a, base.a(), layoutItems, this);
			this.Active = true;
			jnscc.a(this.a.PointToScreen(this, new Point(this.a.X, this.a.Top)));
			this.Active = false;
		}

		// Token: 0x06000F46 RID: 3910 RVA: 0x000676A8 File Offset: 0x000658A8
		public override Point GetKeyTipLocation(Graphics g, JNSF textRenderer, Font font, string keyTip)
		{
			int num = (int)textRenderer.a(g, keyTip, font, 0, 0).Width;
			int x = this.a.X + (this.a.Width - num) / 2;
			int y = this.a.Bottom - 10;
			return this.a.PointToScreen(this, new Point(x, y));
		}

		// Token: 0x06000F47 RID: 3911 RVA: 0x00067709 File Offset: 0x00065909
		void JNSJ.DropDown(bool selectFirstItem)
		{
			this.a();
		}

		// Token: 0x04000816 RID: 2070
		private new JNSCV a;

		// Token: 0x04000817 RID: 2071
		private new Ribbon a;
	}
}
