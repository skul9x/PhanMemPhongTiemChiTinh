using System;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace Janus.Windows.TimeLine.Design
{
	// Token: 0x02000086 RID: 134
	internal class JNSR : ScrollableBase
	{
		// Token: 0x060009DA RID: 2522 RVA: 0x000383E3 File Offset: 0x000365E3
		public JNSR()
		{
			base.SetStyle(ControlStyles.ResizeRedraw, true);
			this.a();
		}

		// Token: 0x060009DB RID: 2523 RVA: 0x000383FC File Offset: 0x000365FC
		private new void a()
		{
			this.a = new Panel();
			this.a = new JNSAK();
			this.a.Location = new Point(2, 4);
			this.a.Resize += this.d;
			this.a.c(new EventHandler(this.b));
			this.a.a(new EventHandler(this.c));
			this.a.e(new EventHandler(this.a));
			this.a.Controls.Add(this.a);
			base.Controls.Add(this.a);
			base.ThemedAreas = ThemedArea.None;
			this.a.ButtonAppearance = Appearance.Light3D;
		}

		// Token: 0x060009DC RID: 2524 RVA: 0x000384C8 File Offset: 0x000366C8
		private new void a(object A_1, EventArgs A_2)
		{
			Control a_ = this.a.j();
			this.a(a_);
		}

		// Token: 0x060009DD RID: 2525 RVA: 0x000384E8 File Offset: 0x000366E8
		private new void a(Control A_1)
		{
			this.b(A_1);
		}

		// Token: 0x060009DE RID: 2526 RVA: 0x000384F1 File Offset: 0x000366F1
		private new void b(object A_1, EventArgs A_2)
		{
			this.OnSelectedFilterChanged(A_2);
		}

		// Token: 0x060009DF RID: 2527 RVA: 0x000384FC File Offset: 0x000366FC
		private new void b(Control A_1)
		{
			if (A_1 != null)
			{
				Rectangle bounds = A_1.Bounds;
				if (A_1 is TextBox)
				{
					bounds.Inflate(3, 2);
				}
				Point point = bounds.Location;
				point = A_1.Parent.PointToScreen(point);
				point = this.a.PointToClient(point);
				bounds.Location = point;
				Point location = bounds.Location;
				if (bounds.Right > this.a.ClientRectangle.Right)
				{
					location.X = this.a.ClientRectangle.Right - bounds.Width;
				}
				if (location.X < 0)
				{
					location.X = 0;
				}
				if (bounds.Bottom > this.a.ClientRectangle.Bottom)
				{
					location.Y = this.a.ClientRectangle.Bottom - bounds.Height;
				}
				if (location.Y < 0)
				{
					location.Y = 0;
				}
				this.a(this.a + (bounds.X - location.X));
				this.b(this.b + (bounds.Y - location.Y));
			}
		}

		// Token: 0x060009E0 RID: 2528 RVA: 0x00038634 File Offset: 0x00036834
		[MethodImpl(MethodImplOptions.Synchronized)]
		public new void a(EventHandler A_1)
		{
			this.a = (EventHandler)Delegate.Combine(this.a, A_1);
		}

		// Token: 0x060009E1 RID: 2529 RVA: 0x0003864D File Offset: 0x0003684D
		[MethodImpl(MethodImplOptions.Synchronized)]
		public new void b(EventHandler A_1)
		{
			this.a = (EventHandler)Delegate.Remove(this.a, A_1);
		}

		// Token: 0x060009E2 RID: 2530 RVA: 0x00038666 File Offset: 0x00036866
		protected virtual void OnSelectedFilterChanged(EventArgs e)
		{
			if (this.a != null)
			{
				this.a(this, e);
			}
		}

		// Token: 0x060009E3 RID: 2531 RVA: 0x0003867D File Offset: 0x0003687D
		private new void c(object A_1, EventArgs A_2)
		{
			this.OnChanged(A_2);
		}

		// Token: 0x060009E4 RID: 2532 RVA: 0x00038686 File Offset: 0x00036886
		[MethodImpl(MethodImplOptions.Synchronized)]
		public void c(EventHandler A_1)
		{
			this.b = (EventHandler)Delegate.Combine(this.b, A_1);
		}

		// Token: 0x060009E5 RID: 2533 RVA: 0x0003869F File Offset: 0x0003689F
		[MethodImpl(MethodImplOptions.Synchronized)]
		public void d(EventHandler A_1)
		{
			this.b = (EventHandler)Delegate.Remove(this.b, A_1);
		}

		// Token: 0x060009E6 RID: 2534 RVA: 0x000386B8 File Offset: 0x000368B8
		protected virtual void OnChanged(EventArgs e)
		{
			if (this.b != null)
			{
				this.b(this, e);
			}
		}

		// Token: 0x060009E7 RID: 2535 RVA: 0x000386CF File Offset: 0x000368CF
		private void d(object A_1, EventArgs A_2)
		{
			this.c();
		}

		// Token: 0x060009E8 RID: 2536 RVA: 0x000386D7 File Offset: 0x000368D7
		protected override void OnClientResize()
		{
			base.OnClientResize();
			if (this.a != null)
			{
				this.a.Bounds = base.ClientRectangle;
			}
			this.c();
		}

		// Token: 0x060009E9 RID: 2537 RVA: 0x000386FE File Offset: 0x000368FE
		protected override void OnPaint(PaintEventArgs e)
		{
			base.a(e.Graphics, base.ClientRectangle, null, base.i());
		}

		// Token: 0x060009EA RID: 2538 RVA: 0x0003871C File Offset: 0x0003691C
		private new Rectangle b()
		{
			if (this.a == null)
			{
				return Rectangle.Empty;
			}
			Rectangle bounds = this.a.Bounds;
			bounds.Inflate(2, 4);
			bounds.Offset(-bounds.Left, -bounds.Top);
			return bounds;
		}

		// Token: 0x060009EB RID: 2539 RVA: 0x00038764 File Offset: 0x00036964
		private new void c()
		{
			if (this.a == null)
			{
				return;
			}
			Rectangle rectangle = this.b();
			Rectangle clientRectangle = base.ClientRectangle;
			if (rectangle.Width > clientRectangle.Width)
			{
				base.b(true);
				base.a(0, this.b().Width, base.ClientRectangle.Width, this.a);
			}
			else
			{
				this.a(0);
				base.b(false);
			}
			if (rectangle.Height > clientRectangle.Height)
			{
				base.a(true);
				base.b(0, this.b().Height, base.ClientRectangle.Height, this.b);
				return;
			}
			this.b(0);
			base.a(false);
		}

		// Token: 0x060009EC RID: 2540 RVA: 0x00038829 File Offset: 0x00036A29
		private int d()
		{
			return this.a;
		}

		// Token: 0x060009ED RID: 2541 RVA: 0x00038831 File Offset: 0x00036A31
		private new void a(int A_1)
		{
			if (A_1 < 0)
			{
				A_1 = 0;
			}
			base.p().e(A_1);
			this.a = base.p().k();
			this.a.Left = -(this.a - 2);
		}

		// Token: 0x060009EE RID: 2542 RVA: 0x0003886B File Offset: 0x00036A6B
		private int e()
		{
			return this.b;
		}

		// Token: 0x060009EF RID: 2543 RVA: 0x00038873 File Offset: 0x00036A73
		private new void b(int A_1)
		{
			if (A_1 < 0)
			{
				A_1 = 0;
			}
			base.q().e(A_1);
			this.b = base.q().k();
			this.a.Top = -(this.b - 4);
		}

		// Token: 0x060009F0 RID: 2544 RVA: 0x000388B0 File Offset: 0x00036AB0
		protected override void OnScrollBarScroll(int scrollCode)
		{
			switch (scrollCode)
			{
			case 0:
			case 1:
				this.b(base.q().k());
				return;
			default:
				switch (scrollCode)
				{
				case 7:
				case 8:
					this.a(base.p().k());
					return;
				default:
					return;
				}
				break;
			}
		}

		// Token: 0x060009F1 RID: 2545 RVA: 0x00038901 File Offset: 0x00036B01
		public new TimeLineFilterCondition f()
		{
			return this.a.f();
		}

		// Token: 0x060009F2 RID: 2546 RVA: 0x0003890E File Offset: 0x00036B0E
		public new void a(TimeLineFilterCondition A_1)
		{
			this.a.a(A_1);
		}

		// Token: 0x060009F3 RID: 2547 RVA: 0x0003891C File Offset: 0x00036B1C
		public new TimeLine g()
		{
			return this.a.a();
		}

		// Token: 0x060009F4 RID: 2548 RVA: 0x00038929 File Offset: 0x00036B29
		public new void a(TimeLine A_1)
		{
			this.a.a(A_1);
		}

		// Token: 0x060009F5 RID: 2549 RVA: 0x00038937 File Offset: 0x00036B37
		public new TimeLineFilterCondition h()
		{
			return this.a.u();
		}

		// Token: 0x060009F6 RID: 2550 RVA: 0x00038944 File Offset: 0x00036B44
		public new void b(TimeLineFilterCondition A_1)
		{
			this.a.e(A_1);
			JNSAK jnsak = this.a.c(A_1);
			if (jnsak != null)
			{
				this.a(jnsak);
			}
		}

		// Token: 0x04000461 RID: 1121
		private new JNSAK a;

		// Token: 0x04000462 RID: 1122
		private new Panel a;

		// Token: 0x04000463 RID: 1123
		private new EventHandler a;

		// Token: 0x04000464 RID: 1124
		private new EventHandler b;

		// Token: 0x04000465 RID: 1125
		private new int a;

		// Token: 0x04000466 RID: 1126
		private new int b;
	}
}
