using System;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.UI.CommandBars;

namespace Janus.Windows.UI.Internal
{
	// Token: 0x02000030 RID: 48
	internal class JNSE : JNSD
	{
		// Token: 0x06000A06 RID: 2566 RVA: 0x000331D7 File Offset: 0x000313D7
		public JNSE()
		{
		}

		// Token: 0x06000A07 RID: 2567 RVA: 0x00033205 File Offset: 0x00031405
		public JNSE(UICommand command, string text)
		{
			this.a = text;
			this.a = command;
		}

		// Token: 0x06000A08 RID: 2568 RVA: 0x00033241 File Offset: 0x00031441
		public new string a()
		{
			return this.a;
		}

		// Token: 0x06000A09 RID: 2569 RVA: 0x00033249 File Offset: 0x00031449
		public new void a(string A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06000A0A RID: 2570 RVA: 0x00033252 File Offset: 0x00031452
		public new bool a()
		{
			return this.b;
		}

		// Token: 0x06000A0B RID: 2571 RVA: 0x0003325A File Offset: 0x0003145A
		public new void a(bool A_1)
		{
			this.b = A_1;
		}

		// Token: 0x06000A0C RID: 2572 RVA: 0x00033263 File Offset: 0x00031463
		public new bool b()
		{
			return this.a != null || this.a.IsChecked || this.a.q() != null;
		}

		// Token: 0x06000A0D RID: 2573 RVA: 0x0003328E File Offset: 0x0003148E
		public new AccessibleRole a()
		{
			return this.a;
		}

		// Token: 0x06000A0E RID: 2574 RVA: 0x00033296 File Offset: 0x00031496
		public new void a(AccessibleRole A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06000A0F RID: 2575 RVA: 0x000332A0 File Offset: 0x000314A0
		public new AccessibleObject a()
		{
			if (this.a == null)
			{
				Control controlOwner;
				if (this.a != null)
				{
					controlOwner = this.a.a;
				}
				else
				{
					controlOwner = this.a;
				}
				this.a = new JNSB(this, controlOwner);
			}
			return this.a;
		}

		// Token: 0x040002C3 RID: 707
		public new UICommandBar a;

		// Token: 0x040002C4 RID: 708
		public new UICommand a;

		// Token: 0x040002C5 RID: 709
		public new bool a;

		// Token: 0x040002C6 RID: 710
		private new string a = global::a.a("");

		// Token: 0x040002C7 RID: 711
		private new bool b;

		// Token: 0x040002C8 RID: 712
		public new bool c;

		// Token: 0x040002C9 RID: 713
		public new bool d;

		// Token: 0x040002CA RID: 714
		public new Rectangle a = Rectangle.Empty;

		// Token: 0x040002CB RID: 715
		public bool e;

		// Token: 0x040002CC RID: 716
		public new Rectangle b = Rectangle.Empty;

		// Token: 0x040002CD RID: 717
		private new AccessibleRole a;

		// Token: 0x040002CE RID: 718
		private new AccessibleObject a;
	}
}
