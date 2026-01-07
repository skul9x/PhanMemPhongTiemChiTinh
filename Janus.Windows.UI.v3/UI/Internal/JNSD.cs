using System;
using System.Drawing;
using System.Windows.Forms;

namespace Janus.Windows.UI.Internal
{
	// Token: 0x02000031 RID: 49
	internal class JNSD
	{
		// Token: 0x06000A10 RID: 2576 RVA: 0x000332E8 File Offset: 0x000314E8
		public JNSD()
		{
		}

		// Token: 0x06000A11 RID: 2577 RVA: 0x00033344 File Offset: 0x00031544
		public JNSD(string text, Control parentControl)
		{
			this.a = parentControl;
			this.a = text;
		}

		// Token: 0x06000A12 RID: 2578 RVA: 0x000333AC File Offset: 0x000315AC
		public JNSD(Control parentControl)
		{
			this.a = parentControl;
		}

		// Token: 0x06000A13 RID: 2579 RVA: 0x0003340C File Offset: 0x0003160C
		public JNSD(string text)
		{
			this.a = text;
		}

		// Token: 0x06000A14 RID: 2580 RVA: 0x0003346C File Offset: 0x0003166C
		public JNSD(string text, Rectangle bounds)
		{
			this.a = text;
			this.c = bounds;
		}

		// Token: 0x06000A15 RID: 2581 RVA: 0x000334D3 File Offset: 0x000316D3
		public bool a()
		{
			return this.a;
		}

		// Token: 0x06000A16 RID: 2582 RVA: 0x000334DB File Offset: 0x000316DB
		public void a(bool A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06000A17 RID: 2583 RVA: 0x000334E4 File Offset: 0x000316E4
		public bool b()
		{
			return this.b;
		}

		// Token: 0x06000A18 RID: 2584 RVA: 0x000334EC File Offset: 0x000316EC
		public void b(bool A_1)
		{
			if (this.b != A_1)
			{
				this.b = A_1;
				if (this.a != null)
				{
					this.a.a(this.c);
				}
			}
		}

		// Token: 0x06000A19 RID: 2585 RVA: 0x00033517 File Offset: 0x00031717
		public UIFormatStyle a()
		{
			return this.a;
		}

		// Token: 0x06000A1A RID: 2586 RVA: 0x0003351F File Offset: 0x0003171F
		public bool c()
		{
			return this.c;
		}

		// Token: 0x06000A1B RID: 2587 RVA: 0x00033528 File Offset: 0x00031728
		public void c(bool A_1)
		{
			if (this.c != A_1)
			{
				this.c = A_1;
				if (this.a != null)
				{
					Rectangle a_ = this.c;
					a_.Inflate(2, 2);
					this.a.a(a_);
					return;
				}
				if (this.a != null)
				{
					Rectangle rc = this.c;
					rc.Inflate(2, 2);
					this.a.Invalidate(rc);
				}
			}
		}

		// Token: 0x06000A1C RID: 2588 RVA: 0x0003358E File Offset: 0x0003178E
		public bool d()
		{
			return this.e;
		}

		// Token: 0x06000A1D RID: 2589 RVA: 0x00033598 File Offset: 0x00031798
		public void d(bool A_1)
		{
			if (this.e != A_1)
			{
				this.e = A_1;
				if (this.a != null)
				{
					this.a.a(this.c);
					return;
				}
				if (this.a != null)
				{
					this.a.Invalidate(this.c);
				}
			}
		}

		// Token: 0x040002CF RID: 719
		private bool a = true;

		// Token: 0x040002D0 RID: 720
		private bool b = true;

		// Token: 0x040002D1 RID: 721
		private UIFormatStyle a;

		// Token: 0x040002D2 RID: 722
		private bool c;

		// Token: 0x040002D3 RID: 723
		public JNSCE a;

		// Token: 0x040002D4 RID: 724
		public bool d;

		// Token: 0x040002D5 RID: 725
		public int a = -1;

		// Token: 0x040002D6 RID: 726
		private bool e;

		// Token: 0x040002D7 RID: 727
		public Image a;

		// Token: 0x040002D8 RID: 728
		public Rectangle a = Rectangle.Empty;

		// Token: 0x040002D9 RID: 729
		public Rectangle b = Rectangle.Empty;

		// Token: 0x040002DA RID: 730
		public string a = global::a.a("");

		// Token: 0x040002DB RID: 731
		public Rectangle c = Rectangle.Empty;

		// Token: 0x040002DC RID: 732
		public Control a;

		// Token: 0x040002DD RID: 733
		public bool f;
	}
}
