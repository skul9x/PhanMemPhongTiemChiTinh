using System;
using System.Drawing;
using Janus.Windows.UI.Internal;

namespace Janus.Windows.UI.Dock.Internal
{
	// Token: 0x0200009A RID: 154
	internal class JNSM
	{
		// Token: 0x0600119C RID: 4508 RVA: 0x000694D4 File Offset: 0x000676D4
		internal JNSM(IPanelButtonOwner owner, UIPanelBase panel)
		{
			this.a = panel;
			this.a = owner;
			this.a = global::a.a("");
			this.b = global::a.a("");
			this.d = true;
			this.e = true;
		}

		// Token: 0x0600119D RID: 4509 RVA: 0x00069523 File Offset: 0x00067723
		internal UIPanelBase a()
		{
			return this.a;
		}

		// Token: 0x0600119E RID: 4510 RVA: 0x0006952B File Offset: 0x0006772B
		internal Rectangle a()
		{
			return this.a;
		}

		// Token: 0x0600119F RID: 4511 RVA: 0x00069533 File Offset: 0x00067733
		internal void a(Rectangle A_1)
		{
			this.a = A_1;
		}

		// Token: 0x060011A0 RID: 4512 RVA: 0x0006953C File Offset: 0x0006773C
		internal ButtonState a()
		{
			ButtonState result = ButtonState.Normal;
			if (this.a && this.b)
			{
				result = ButtonState.Pressed;
			}
			else if (this.a)
			{
				result = ButtonState.Hot;
			}
			else if (this.c)
			{
				result = ButtonState.Pressed;
			}
			else if (this.b)
			{
				result = ButtonState.Selected;
			}
			return result;
		}

		// Token: 0x060011A1 RID: 4513 RVA: 0x00069582 File Offset: 0x00067782
		internal void a()
		{
			if (this.a != null)
			{
				this.a.Invalidate(this);
			}
		}

		// Token: 0x060011A2 RID: 4514 RVA: 0x00069598 File Offset: 0x00067798
		internal bool a()
		{
			return this.a;
		}

		// Token: 0x060011A3 RID: 4515 RVA: 0x000695A0 File Offset: 0x000677A0
		internal void a(bool A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				this.a();
			}
		}

		// Token: 0x060011A4 RID: 4516 RVA: 0x000695B8 File Offset: 0x000677B8
		internal bool b()
		{
			return this.b;
		}

		// Token: 0x060011A5 RID: 4517 RVA: 0x000695C0 File Offset: 0x000677C0
		internal void b(bool A_1)
		{
			if (this.b != A_1)
			{
				this.b = A_1;
				this.a();
			}
		}

		// Token: 0x060011A6 RID: 4518 RVA: 0x000695D8 File Offset: 0x000677D8
		internal bool c()
		{
			return this.c;
		}

		// Token: 0x060011A7 RID: 4519 RVA: 0x000695E0 File Offset: 0x000677E0
		internal void c(bool A_1)
		{
			if (this.c != A_1)
			{
				this.c = A_1;
				this.a();
			}
		}

		// Token: 0x060011A8 RID: 4520 RVA: 0x000695F8 File Offset: 0x000677F8
		internal JNSH a()
		{
			return this.a;
		}

		// Token: 0x060011A9 RID: 4521 RVA: 0x00069600 File Offset: 0x00067800
		internal void a(JNSH A_1)
		{
			this.a = A_1;
			this.a();
		}

		// Token: 0x060011AA RID: 4522 RVA: 0x0006960F File Offset: 0x0006780F
		internal string a()
		{
			return this.a;
		}

		// Token: 0x060011AB RID: 4523 RVA: 0x00069617 File Offset: 0x00067817
		internal void a(string A_1)
		{
			if (A_1 == null)
			{
				A_1 = global::a.a("");
			}
			if (this.a != A_1)
			{
				this.a = A_1;
				this.a();
			}
		}

		// Token: 0x060011AC RID: 4524 RVA: 0x00069643 File Offset: 0x00067843
		internal string b()
		{
			return this.b;
		}

		// Token: 0x060011AD RID: 4525 RVA: 0x0006964B File Offset: 0x0006784B
		internal void b(string A_1)
		{
			if (A_1 == null)
			{
				A_1 = global::a.a("");
			}
			this.b = A_1;
		}

		// Token: 0x040006C1 RID: 1729
		private UIPanelBase a;

		// Token: 0x040006C2 RID: 1730
		private IPanelButtonOwner a;

		// Token: 0x040006C3 RID: 1731
		private Rectangle a;

		// Token: 0x040006C4 RID: 1732
		private bool a;

		// Token: 0x040006C5 RID: 1733
		private bool b;

		// Token: 0x040006C6 RID: 1734
		private bool c;

		// Token: 0x040006C7 RID: 1735
		private string a;

		// Token: 0x040006C8 RID: 1736
		private JNSH a;

		// Token: 0x040006C9 RID: 1737
		internal bool d;

		// Token: 0x040006CA RID: 1738
		internal bool e;

		// Token: 0x040006CB RID: 1739
		private string b;
	}
}
