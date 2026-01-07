using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.CompilerServices;
using System.Security.Permissions;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using Janus.Windows.GridEX.Internal;

namespace Janus.Windows.GridEX.EditControls
{
	// Token: 0x020000B3 RID: 179
	[ToolboxItem(false)]
	internal class JNSCO : Control
	{
		// Token: 0x06001416 RID: 5142 RVA: 0x0007D400 File Offset: 0x0007B600
		internal JNSCO(ControlStyle cStyle)
		{
			this.a = cStyle;
			this.a = new Timer();
			this.a.Interval = 300;
			this.a.Tick += this.a;
			this.BackColor = SystemColors.Control;
			this.a = new NumericEdit(false);
			this.a.a(true);
			this.a.TabStop = false;
			this.a.AutoSize = false;
			if (this.a != null)
			{
				this.a.BackColor = this.a.WindowColor;
				this.a.ForeColor = this.a.WindowTextColor;
			}
			this.a.BorderStyle = BorderStyle.None;
			this.a.ValueType = NumericEditValueType.Int32;
			this.a.FormatMask = NumericEditFormatMask.Number;
			this.a.TextAlign = HorizontalAlignment.Right;
			this.a.Multiline = false;
			this.a.Font = this.n();
			base.Controls.Add(this.a);
			base.SetStyle(ControlStyles.FixedWidth, true);
			base.SetStyle(ControlStyles.FixedHeight, true);
			base.SetStyle(ControlStyles.UserPaint, true);
			base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
			base.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
			for (int i = 0; i < 5; i++)
			{
				this.a[i].c = true;
			}
			this.o();
		}

		// Token: 0x06001417 RID: 5143 RVA: 0x0007D5C6 File Offset: 0x0007B7C6
		internal bool a()
		{
			return this.a;
		}

		// Token: 0x06001418 RID: 5144 RVA: 0x0007D5CE File Offset: 0x0007B7CE
		internal void a(bool A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				this.o();
			}
		}

		// Token: 0x06001419 RID: 5145 RVA: 0x0007D5E6 File Offset: 0x0007B7E6
		[UIPermission(SecurityAction.Assert, Window = UIPermissionWindow.AllWindows)]
		protected override bool ProcessDialogKey(Keys keyData)
		{
			if (keyData == Keys.Return)
			{
				this.b();
				return true;
			}
			return base.ProcessDialogKey(keyData);
		}

		// Token: 0x0600141A RID: 5146 RVA: 0x0007D5FC File Offset: 0x0007B7FC
		private void b()
		{
			if (this.a.Text == global::a.a(""))
			{
				int a_ = this.b;
				this.b = -1;
				this.b(a_);
			}
			else
			{
				try
				{
					this.b((int)this.a.Value - 1);
				}
				catch
				{
					this.b(0);
				}
			}
			this.OnMoveToRow(EventArgs.Empty);
		}

		// Token: 0x0600141B RID: 5147 RVA: 0x0007D67C File Offset: 0x0007B87C
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal void a(EventHandler A_1)
		{
			this.a = (EventHandler)Delegate.Combine(this.a, A_1);
		}

		// Token: 0x0600141C RID: 5148 RVA: 0x0007D695 File Offset: 0x0007B895
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal void b(EventHandler A_1)
		{
			this.a = (EventHandler)Delegate.Remove(this.a, A_1);
		}

		// Token: 0x0600141D RID: 5149 RVA: 0x0007D6AE File Offset: 0x0007B8AE
		internal virtual void OnMoveToRow(EventArgs e)
		{
			if (this.a != null)
			{
				this.a(this, e);
			}
		}

		// Token: 0x0600141E RID: 5150 RVA: 0x0007D6C5 File Offset: 0x0007B8C5
		protected override void OnFontChanged(EventArgs e)
		{
			base.OnFontChanged(e);
			if (this.a.Font != null)
			{
				this.a.Font = this.n();
			}
			this.o();
		}

		// Token: 0x0600141F RID: 5151 RVA: 0x0007D6F4 File Offset: 0x0007B8F4
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				if (this.a != null)
				{
					this.a.Tick -= this.a;
					this.a.Dispose();
					this.a = null;
				}
				if (this.a != null)
				{
					this.a.Dispose();
					this.a = null;
				}
				this.a = null;
			}
			base.Dispose(disposing);
		}

		// Token: 0x06001420 RID: 5152 RVA: 0x0007D75D File Offset: 0x0007B95D
		public bool c()
		{
			return this.b;
		}

		// Token: 0x06001421 RID: 5153 RVA: 0x0007D765 File Offset: 0x0007B965
		public void b(bool A_1)
		{
			if (A_1 != this.b)
			{
				this.b = A_1;
				this.o();
			}
		}

		// Token: 0x06001422 RID: 5154 RVA: 0x0007D77D File Offset: 0x0007B97D
		public int d()
		{
			return this.a;
		}

		// Token: 0x06001423 RID: 5155 RVA: 0x0007D785 File Offset: 0x0007B985
		public void a(int A_1)
		{
			if (A_1 != this.a)
			{
				this.a = A_1;
				this.i();
				this.o();
				base.Invalidate();
			}
		}

		// Token: 0x06001424 RID: 5156 RVA: 0x0007D7A9 File Offset: 0x0007B9A9
		public int e()
		{
			return this.b;
		}

		// Token: 0x06001425 RID: 5157 RVA: 0x0007D7B4 File Offset: 0x0007B9B4
		public void b(int A_1)
		{
			if (this.b != A_1)
			{
				this.b = A_1;
				if (this.b >= 0)
				{
					this.a.Text = (A_1 + 1).ToString(Application.CurrentCulture);
				}
				else
				{
					this.a.Value = null;
				}
				this.i();
			}
		}

		// Token: 0x06001426 RID: 5158 RVA: 0x0007D80C File Offset: 0x0007BA0C
		private int a(int A_1, int A_2)
		{
			for (int i = 0; i < 5; i++)
			{
				if (this.a[i].c && this.a[i].d && this.a[i].a.Contains(A_1, A_2))
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06001427 RID: 5159 RVA: 0x0007D868 File Offset: 0x0007BA68
		protected override void OnMouseDown(MouseEventArgs e)
		{
			base.OnMouseDown(e);
			if (e.Button == MouseButtons.Left)
			{
				this.c(this.d, false);
				this.d = -1;
				this.c = this.a(e.X, e.Y);
				if (this.c != -1)
				{
					this.b(this.c, true);
					this.a(new JNSCP(this.c));
					this.a.Enabled = true;
				}
			}
		}

		// Token: 0x06001428 RID: 5160 RVA: 0x0007D8E8 File Offset: 0x0007BAE8
		private void a(bool A_1, int A_2, int A_3)
		{
			if (A_1)
			{
				this.c(this.d, false);
				this.d = -1;
				return;
			}
			int num = this.a(A_2, A_3);
			if (num != this.d)
			{
				this.c(this.d, false);
				this.d = num;
				this.c(this.d, true);
			}
		}

		// Token: 0x06001429 RID: 5161 RVA: 0x0007D940 File Offset: 0x0007BB40
		protected override void OnMouseMove(MouseEventArgs e)
		{
			base.OnMouseMove(e);
			if (e.Button == MouseButtons.None)
			{
				this.a(false, e.X, e.Y);
				return;
			}
			if (e.Button == MouseButtons.Left && this.c != -1)
			{
				this.b(this.c, this.a[this.c].a.Contains(e.X, e.Y));
				this.c(this.c, true);
			}
		}

		// Token: 0x0600142A RID: 5162 RVA: 0x0007D9C6 File Offset: 0x0007BBC6
		protected override void OnMouseLeave(EventArgs e)
		{
			base.OnMouseLeave(e);
			if (this.c != -1)
			{
				this.b(this.c, false);
				this.c = -1;
				this.p();
			}
			this.a(true, 0, 0);
		}

		// Token: 0x0600142B RID: 5163 RVA: 0x0007D9FB File Offset: 0x0007BBFB
		protected override void OnMouseUp(MouseEventArgs e)
		{
			base.OnMouseUp(e);
			if (this.c != -1)
			{
				this.p();
				this.c(this.c, false);
				this.b(this.c, false);
				this.c = -1;
			}
		}

		// Token: 0x0600142C RID: 5164 RVA: 0x0007DA34 File Offset: 0x0007BC34
		public bool f()
		{
			return this.c;
		}

		// Token: 0x0600142D RID: 5165 RVA: 0x0007DA3C File Offset: 0x0007BC3C
		public void c(bool A_1)
		{
			if (A_1 != this.c)
			{
				this.c = A_1;
				this.i();
			}
		}

		// Token: 0x0600142E RID: 5166 RVA: 0x0007DA54 File Offset: 0x0007BC54
		internal bool g()
		{
			return this.d;
		}

		// Token: 0x0600142F RID: 5167 RVA: 0x0007DA5C File Offset: 0x0007BC5C
		internal void d(bool A_1)
		{
			if (A_1 != this.d)
			{
				this.d = A_1;
				base.Invalidate();
			}
		}

		// Token: 0x06001430 RID: 5168 RVA: 0x0007DA74 File Offset: 0x0007BC74
		private bool h()
		{
			return this.d && JNSEF.a();
		}

		// Token: 0x06001431 RID: 5169 RVA: 0x0007DA88 File Offset: 0x0007BC88
		private void i()
		{
			if (base.Enabled)
			{
				this.a(0, this.a > 0);
				if (this.c)
				{
					this.a(1, this.b > 0 && this.a > 0);
				}
				else
				{
					this.a(1, this.b != 0 && this.a > 0);
				}
				this.a(2, this.b != this.a - 1 && this.a > 0);
				this.a(3, this.a > 0);
				this.a(4, !this.c);
				this.a.Enabled = (this.a != 0);
				if (!this.a.Enabled)
				{
					this.b(-1);
					return;
				}
			}
			else
			{
				for (int i = 0; i < 5; i++)
				{
					this.a(i, false);
				}
			}
		}

		// Token: 0x06001432 RID: 5170 RVA: 0x0007DB74 File Offset: 0x0007BD74
		protected override void OnEnabledChanged(EventArgs e)
		{
			base.OnEnabledChanged(e);
			this.i();
		}

		// Token: 0x06001433 RID: 5171 RVA: 0x0007DB83 File Offset: 0x0007BD83
		public string j()
		{
			return this.a;
		}

		// Token: 0x06001434 RID: 5172 RVA: 0x0007DB8B File Offset: 0x0007BD8B
		public void a(string A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				this.o();
			}
		}

		// Token: 0x06001435 RID: 5173 RVA: 0x0007DBA8 File Offset: 0x0007BDA8
		public string k()
		{
			return this.b;
		}

		// Token: 0x06001436 RID: 5174 RVA: 0x0007DBB0 File Offset: 0x0007BDB0
		public void b(string A_1)
		{
			if (A_1 != this.b)
			{
				this.b = A_1;
				this.o();
			}
		}

		// Token: 0x06001437 RID: 5175 RVA: 0x0007DBD0 File Offset: 0x0007BDD0
		private JNSCC l()
		{
			JNSCC jnscc = new JNSCC(!this.r());
			jnscc.a(StringAlignment.Near);
			jnscc.b(StringAlignment.Center);
			return jnscc;
		}

		// Token: 0x06001438 RID: 5176 RVA: 0x0007DBFB File Offset: 0x0007BDFB
		internal int m()
		{
			if (this.e != -1)
			{
				return this.e;
			}
			if (this.a != null && this.a.a(GridStyleArea.EditControls).a() != null)
			{
				return SystemInformation.HorizontalScrollBarHeight - 1;
			}
			return SystemInformation.HorizontalScrollBarHeight;
		}

		// Token: 0x06001439 RID: 5177 RVA: 0x0007DC35 File Offset: 0x0007BE35
		internal void c(int A_1)
		{
			if (this.e != A_1)
			{
				this.e = A_1;
				this.a.Font = this.n();
				this.o();
			}
		}

		// Token: 0x0600143A RID: 5178 RVA: 0x0007DC60 File Offset: 0x0007BE60
		private Font n()
		{
			Font result;
			try
			{
				float num = (float)this.m() - 6f;
				if (this.q().a(GridStyleArea.EditControls).a() != null)
				{
					num += 1f;
				}
				if (num < 4f)
				{
					num = 4f;
				}
				result = new Font(this.Font.FontFamily, num, GraphicsUnit.Pixel);
			}
			catch
			{
				result = (Font)this.Font.Clone();
			}
			return result;
		}

		// Token: 0x0600143B RID: 5179 RVA: 0x0007DCE0 File Offset: 0x0007BEE0
		public void o()
		{
			if (base.IsDisposed || base.Disposing || !base.IsHandleCreated)
			{
				return;
			}
			JNSDD jnsdd = this.q().a(GridStyleArea.EditControls);
			Graphics graphics = base.CreateGraphics();
			Rectangle clientRectangle = base.ClientRectangle;
			JNSCC jnscc = this.l();
			Font font = this.n();
			this.a.Font = this.n();
			int num = 0;
			if (this.a.Length > 0)
			{
				num = (int)jnscc.a(graphics, this.a, font, 0).Width + 6;
			}
			int num2 = 0;
			if (this.b.Length > 0)
			{
				num2 = (int)jnscc.a(graphics, this.b, font, 0).Width + 6;
			}
			int num3 = (int)jnscc.a(graphics, this.d().ToString(global::a.a("ᒷᒙ"), Application.CurrentCulture), font, 0).Width + 2;
			int num4 = (int)jnscc.a(graphics, this.d().ToString(global::a.a("ᒷᒙ"), Application.CurrentCulture), font, 0).Width + 4;
			int num5 = (int)jnscc.a(graphics, global::a.a("ᒙᒙᒙᒙᒙ"), font, 0).Width + 6;
			if (num4 < num5)
			{
				num4 = num5;
			}
			int num6 = num + num2 + num3 + num4;
			int num7 = 24;
			int num8 = clientRectangle.Top + 1;
			int num9 = clientRectangle.Height - 3;
			if (jnsdd.a() != null)
			{
				num7 = 20;
				num6++;
				num9--;
				num8++;
			}
			font.Dispose();
			jnscc.c();
			graphics.Dispose();
			if (this.b)
			{
				num6 += num7;
			}
			num6 += num7 * 4;
			int top = clientRectangle.Top;
			int height = clientRectangle.Height;
			int num10 = clientRectangle.Top;
			if (jnsdd.a() != null)
			{
				num10++;
			}
			if ((num6 != base.Width || this.m() != base.Height) && this.a)
			{
				base.Size = new Size(num6, this.m());
			}
			else if (this.RightToLeft == RightToLeft.No)
			{
				int num11 = clientRectangle.Left;
				if (this.a.Length > 0)
				{
					this.a = new Rectangle(clientRectangle.Left + 2, num10, num - 4, height);
					num11 = this.a.Right + 2;
				}
				this.a[0].a = new Rectangle(num11, top, num7, height);
				num11 = this.a[0].a.Right;
				this.a[1].a = new Rectangle(num11, top, num7, height);
				num11 = this.a[1].a.Right;
				if (this.a != null)
				{
					num11 += 2;
					this.a.BorderStyle = BorderStyle.None;
					this.a.Bounds = new Rectangle(num11, num8, num4 - 2, num9);
					num11 = this.a.Bounds.Right;
				}
				this.b = new Rectangle(num11 + 2, num10, num2 - 2, height);
				num11 = this.b.Right;
				this.c = new Rectangle(num11, num10, num3, height);
				num11 = this.c.Right;
				this.a[2].a = new Rectangle(num11, top, num7, height);
				num11 = this.a[2].a.Right;
				this.a[3].a = new Rectangle(num11, top, num7, height);
				num11 = this.a[3].a.Right;
				if (this.b)
				{
					this.a[4].c = true;
					this.a[4].a = new Rectangle(num11, top, num7, height);
				}
				else
				{
					this.a[4].c = false;
				}
			}
			else
			{
				int num12 = clientRectangle.Right;
				if (this.a.Length > 0)
				{
					this.a = new Rectangle(num12 - 2 - (num - 4), clientRectangle.Top, num - 4, clientRectangle.Height);
					num12 = this.a.Left - 2;
				}
				this.a[0].a = new Rectangle(num12 - num7, top, num7, height);
				num12 = this.a[0].a.Left;
				this.a[1].a = new Rectangle(num12 - num7, top, num7, height);
				num12 = this.a[1].a.Left;
				if (this.a != null)
				{
					num12 -= 2;
					this.a.Bounds = new Rectangle(num12 - (num4 - 2), num8, num4 - 2, clientRectangle.Height - 3);
					num12 = this.a.Bounds.Left;
				}
				this.b = new Rectangle(num12 - num2, clientRectangle.Top, num2 - 2, clientRectangle.Height);
				num12 = this.b.Left;
				this.c = new Rectangle(num12 - num3, clientRectangle.Top, num3, clientRectangle.Height);
				num12 = this.c.Left;
				this.a[2].a = new Rectangle(num12 - num7, top, num7, height);
				num12 = this.a[2].a.Left;
				this.a[3].a = new Rectangle(num12 - num7, top, num7, height);
				num12 = this.a[3].a.Left;
				if (this.b)
				{
					this.a[4].c = true;
					this.a[4].a = new Rectangle(num12 - num7, top, num7, height);
				}
				else
				{
					this.a[4].c = false;
				}
			}
			base.Invalidate();
		}

		// Token: 0x0600143C RID: 5180 RVA: 0x0007E33C File Offset: 0x0007C53C
		protected override void OnRightToLeftChanged(EventArgs e)
		{
			base.OnRightToLeftChanged(e);
			this.o();
		}

		// Token: 0x0600143D RID: 5181 RVA: 0x0007E34B File Offset: 0x0007C54B
		protected override void OnResize(EventArgs e)
		{
			base.OnResize(e);
			this.o();
		}

		// Token: 0x0600143E RID: 5182 RVA: 0x0007E35A File Offset: 0x0007C55A
		protected override void OnPaint(PaintEventArgs e)
		{
			this.a(e.Graphics);
		}

		// Token: 0x0600143F RID: 5183 RVA: 0x0007E368 File Offset: 0x0007C568
		internal static void a(Graphics A_0, Rectangle A_1, ControlStyle A_2)
		{
			JNSDD jnsdd = A_2.a().d();
			if (jnsdd.a() != null)
			{
				ColorBlend colorBlend = new ColorBlend();
				colorBlend.Colors = new Color[]
				{
					jnsdd.a().a(Office2007Colors.RecordNavigator1),
					jnsdd.a().a(Office2007Colors.RecordNavigator2),
					jnsdd.a().a(Office2007Colors.RecordNavigator3),
					jnsdd.a().a(Office2007Colors.RecordNavigator4)
				};
				colorBlend.Positions = new float[]
				{
					0f,
					0.5f,
					0.5f,
					1f
				};
				LinearGradientBrush linearGradientBrush = new LinearGradientBrush(A_1, Color.Transparent, Color.Transparent, 90f);
				linearGradientBrush.InterpolationColors = colorBlend;
				A_0.FillRectangle(linearGradientBrush, A_1);
				linearGradientBrush.Dispose();
				return;
			}
			if (jnsdd.a())
			{
				Color color = jnsdd.a().a(GridColors.Control);
				Brush brush = new SolidBrush(color);
				A_0.FillRectangle(brush, A_1);
				brush.Dispose();
				return;
			}
			if (jnsdd.b)
			{
				JNSCO.a(A_0, A_1);
				return;
			}
			A_0.FillRectangle(A_2.a(), A_1);
		}

		// Token: 0x06001440 RID: 5184 RVA: 0x0007E498 File Offset: 0x0007C698
		private static void a(Graphics A_0, Rectangle A_1)
		{
			if (JNSEF.a(VisualStyleElement.ScrollBar.LeftTrackHorizontal.Disabled))
			{
				JNSEF.a.DrawBackground(A_0, A_1);
			}
		}

		// Token: 0x06001441 RID: 5185 RVA: 0x0007E4B4 File Offset: 0x0007C6B4
		private void a(Graphics A_1)
		{
			JNSCO.a(A_1, base.ClientRectangle, this.a);
			Color controlTextColor = this.a.ControlTextColor;
			if (this.a.a(GridStyleArea.EditControls).a() != null)
			{
				controlTextColor = this.a.a(GridStyleArea.EditControls).a().ControlTextColor;
			}
			JNSCC jnscc = new JNSCC(this.r());
			Font a_ = this.n();
			if (this.a.Length > 0)
			{
				jnscc.a(A_1, this.a, this.a, a_, controlTextColor);
			}
			if (this.b.Length > 0)
			{
				jnscc.a(A_1, this.b, this.b, a_, controlTextColor);
			}
			string a_2 = this.d().ToString(global::a.a("ᒷᒙ"), Application.CurrentCulture);
			jnscc.a(A_1, a_2, this.c, a_, controlTextColor);
			JNSDD jnsdd = this.a.a().d();
			for (int i = 0; i < 5; i++)
			{
				this.a(A_1, i, jnsdd);
			}
			if (this.a != null)
			{
				Rectangle bounds = this.a.Bounds;
				bounds.Inflate(1, 1);
				if (jnsdd.a() == VisualStyle.Standard && !jnsdd.b)
				{
					BorderStyle a_3;
					switch (this.a.ButtonAppearance)
					{
					case ButtonAppearance.Flat:
						a_3 = BorderStyle.Flat;
						break;
					case ButtonAppearance.FlatBorderless:
						a_3 = BorderStyle.None;
						break;
					default:
						a_3 = BorderStyle.SunkenLight3D;
						break;
					}
					JNSDI.a(A_1, this.a, bounds, a_3);
					return;
				}
				Pen pen = new Pen(jnsdd.a().a(GridColors.ControlBorder));
				JNSDI.a(A_1, pen, bounds);
				pen.Dispose();
			}
		}

		// Token: 0x06001442 RID: 5186 RVA: 0x0007E658 File Offset: 0x0007C858
		private void a(int A_1, bool A_2)
		{
			if (this.a[A_1].d != A_2)
			{
				if (A_1 == this.c)
				{
					this.c = -1;
				}
				if (A_1 == this.d)
				{
					this.d = -1;
				}
				this.c(A_1, false);
				this.b(A_1, false);
				this.a[A_1].d = A_2;
				this.d(A_1);
			}
		}

		// Token: 0x06001443 RID: 5187 RVA: 0x0007E6C4 File Offset: 0x0007C8C4
		private void b(int A_1, bool A_2)
		{
			if (A_1 < 0)
			{
				return;
			}
			if (this.a[A_1].a != A_2 && this.a[A_1].d)
			{
				this.a[A_1].a = A_2;
				this.d(A_1);
			}
		}

		// Token: 0x06001444 RID: 5188 RVA: 0x0007E718 File Offset: 0x0007C918
		private void c(int A_1, bool A_2)
		{
			if (A_1 < 0)
			{
				return;
			}
			if (this.a[A_1].b != A_2 && this.a[A_1].d)
			{
				this.a[A_1].b = A_2;
				this.d(A_1);
			}
		}

		// Token: 0x06001445 RID: 5189 RVA: 0x0007E76A File Offset: 0x0007C96A
		private void d(int A_1)
		{
			if (this.a[A_1].c)
			{
				base.Invalidate(this.a[A_1].a);
			}
		}

		// Token: 0x06001446 RID: 5190 RVA: 0x0007E798 File Offset: 0x0007C998
		private void a(Graphics A_1, int A_2, JNSDD A_3)
		{
			if (!this.a[A_2].c)
			{
				return;
			}
			if (A_3.a())
			{
				if (this.a[A_2].d && (this.a[A_2].b || this.a[A_2].a))
				{
					JNSN jnsn = new JNSN(LayoutItemType.FreeButton, null, null);
					jnsn.c = this.a[A_2].b;
					jnsn.d = this.a[A_2].a;
					JNSAC jnsac = this.a.a().a(jnsn);
					Rectangle rect = this.a[A_2].a;
					jnsac.PaintBackground(A_1, jnsn, null, rect, false, false);
					jnsac.PaintAddornments(A_1, jnsn, null, rect);
				}
				if (A_3.a() == null)
				{
					this.a(A_1, this.a[A_2].a, A_2, A_3, this.a[A_2].d);
					return;
				}
				this.a(A_1, A_2);
				return;
			}
			else
			{
				Rectangle a_ = this.a[A_2].a;
				if (A_3.b)
				{
					a_.Y++;
					a_.Height -= 2;
					a_.Width--;
					this.a(A_1, a_, this.a[A_2].b, this.a[A_2].a, this.a[A_2].d);
					this.a(A_1, a_, A_2, A_3, this.a[A_2].d);
					return;
				}
				this.a.a(A_1, a_, this.a[A_2].b, this.a[A_2].a);
				this.a(A_1, A_2);
				return;
			}
		}

		// Token: 0x06001447 RID: 5191 RVA: 0x0007E987 File Offset: 0x0007CB87
		private void a(Graphics A_1, Rectangle A_2, bool A_3, bool A_4, bool A_5)
		{
			A_2.Inflate(1, 1);
			JNSEF.a(A_1, A_2, A_3, A_4, !A_5);
		}

		// Token: 0x06001448 RID: 5192 RVA: 0x0007E9A4 File Offset: 0x0007CBA4
		private void a(Graphics A_1, Rectangle A_2, int A_3, JNSDD A_4, bool A_5)
		{
			string text = global::a.a("");
			string text2 = global::a.a("");
			switch (A_3)
			{
			case 0:
				if (this.RightToLeft == RightToLeft.No)
				{
					text = global::a.a("ᒯᓒᓛᓜᓝ");
				}
				else
				{
					text = global::a.a("ᒵᓊᓜᓝ");
				}
				break;
			case 1:
				if (this.RightToLeft == RightToLeft.No)
				{
					text = global::a.a("ᒹᓛᓎᓟ");
				}
				else
				{
					text = global::a.a("ᒷᓎᓡᓝ");
				}
				break;
			case 2:
				if (this.RightToLeft == RightToLeft.No)
				{
					text = global::a.a("ᒷᓎᓡᓝ");
				}
				else
				{
					text = global::a.a("ᒹᓛᓎᓟ");
				}
				break;
			case 3:
				if (this.RightToLeft == RightToLeft.No)
				{
					text = global::a.a("ᒵᓊᓜᓝ");
				}
				else
				{
					text = global::a.a("ᒯᓒᓛᓜᓝ");
				}
				break;
			case 4:
				text = global::a.a("ᒷᓎᓠ");
				break;
			}
			if (A_4.a() == VisualStyle.Standard)
			{
				text2 = global::a.a("ᒫᓕᓞᓎ");
			}
			else
			{
				string text3;
				if ((text3 = A_4.a().a()) != null)
				{
					if (text3 == global::a.a("ᒭᒮᒯᒪᒾᒵᒽ"))
					{
						text2 = global::a.a("ᒫᓕᓞᓎ");
						goto IL_141;
					}
					if (text3 == global::a.a("ᒸᒵᒲᒿᒮ"))
					{
						text2 = global::a.a("ᒰᓛᓎᓎᓗ");
						goto IL_141;
					}
				}
				text2 = global::a.a("ᒫᓕᓊᓌᓔ");
			}
			IL_141:
			Image image = null;
			string text4;
			if ((text4 = text2) != null)
			{
				string text7;
				if (!(text4 == global::a.a("ᒫᓕᓞᓎ")))
				{
					string text6;
					if (!(text4 == global::a.a("ᒰᓛᓎᓎᓗ")))
					{
						if (text4 == global::a.a("ᒫᓕᓊᓌᓔ"))
						{
							string text5;
							if ((text5 = text) != null)
							{
								if (!(text5 == global::a.a("ᒯᓒᓛᓜᓝ")))
								{
									if (!(text5 == global::a.a("ᒵᓊᓜᓝ")))
									{
										if (!(text5 == global::a.a("ᒷᓎᓡᓝ")))
										{
											if (!(text5 == global::a.a("ᒹᓛᓎᓟ")))
											{
												if (text5 == global::a.a("ᒷᓎᓠ"))
												{
													image = JNSCD.q();
												}
											}
											else
											{
												image = JNSCD.z();
											}
										}
										else
										{
											image = JNSCD.u();
										}
									}
									else
									{
										image = JNSCD.n();
									}
								}
								else
								{
									image = JNSCD.k();
								}
							}
						}
					}
					else if ((text6 = text) != null)
					{
						if (!(text6 == global::a.a("ᒯᓒᓛᓜᓝ")))
						{
							if (!(text6 == global::a.a("ᒵᓊᓜᓝ")))
							{
								if (!(text6 == global::a.a("ᒷᓎᓡᓝ")))
								{
									if (!(text6 == global::a.a("ᒹᓛᓎᓟ")))
									{
										if (text6 == global::a.a("ᒷᓎᓠ"))
										{
											image = JNSCD.s();
										}
									}
									else
									{
										image = JNSCD.B();
									}
								}
								else
								{
									image = JNSCD.w();
								}
							}
							else
							{
								image = JNSCD.p();
							}
						}
						else
						{
							image = JNSCD.m();
						}
					}
				}
				else if ((text7 = text) != null)
				{
					if (!(text7 == global::a.a("ᒯᓒᓛᓜᓝ")))
					{
						if (!(text7 == global::a.a("ᒵᓊᓜᓝ")))
						{
							if (!(text7 == global::a.a("ᒷᓎᓡᓝ")))
							{
								if (!(text7 == global::a.a("ᒹᓛᓎᓟ")))
								{
									if (text7 == global::a.a("ᒷᓎᓠ"))
									{
										image = JNSCD.r();
									}
								}
								else
								{
									image = JNSCD.A();
								}
							}
							else
							{
								image = JNSCD.v();
							}
						}
						else
						{
							image = JNSCD.o();
						}
					}
					else
					{
						image = JNSCD.l();
					}
				}
			}
			image = JNSDI.a((Bitmap)image, Color.Magenta);
			A_2.Inflate(-2, -2);
			Rectangle destRect;
			if (A_2.Height < image.Height)
			{
				int num = A_2.Height;
				if ((num & 2) != 0)
				{
					num--;
				}
				destRect = new Rectangle(A_2.X + (A_2.Width - image.Width) / 2, A_2.Y, image.Width, num);
				Bitmap bitmap = new Bitmap(image, image.Width, num);
				image.Dispose();
				image = bitmap;
			}
			else
			{
				destRect = new Rectangle(A_2.X + (A_2.Width - image.Width) / 2, A_2.Y + (A_2.Height - image.Height) / 2, image.Width, image.Height);
			}
			if (A_5)
			{
				A_1.DrawImage(image, destRect, new Rectangle(0, 0, image.Width, image.Height), GraphicsUnit.Pixel);
			}
			else
			{
				ControlPaint.DrawImageDisabled(A_1, image, destRect.X, destRect.Y, Color.White);
			}
			image.Dispose();
		}

		// Token: 0x06001449 RID: 5193 RVA: 0x0007EE28 File Offset: 0x0007D028
		private void a(Graphics A_1, int A_2)
		{
			Rectangle a_ = this.a[A_2].a;
			switch (A_2)
			{
			case 0:
				this.a.c(A_1, a_, -1, this.a[A_2].a, this.a[A_2].d);
				return;
			case 1:
				this.a.b(A_1, a_, -1, this.a[A_2].a, this.a[A_2].d);
				return;
			case 2:
				this.a.b(A_1, a_, 1, this.a[A_2].a, this.a[A_2].d);
				return;
			case 3:
				this.a.c(A_1, a_, 1, this.a[A_2].a, this.a[A_2].d);
				return;
			case 4:
				this.a.d(A_1, a_, this.a[A_2].a, this.a[A_2].d);
				return;
			default:
				return;
			}
		}

		// Token: 0x0600144A RID: 5194 RVA: 0x0007EF57 File Offset: 0x0007D157
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal void a(JNSCQ A_1)
		{
			this.a = (JNSCQ)Delegate.Combine(this.a, A_1);
		}

		// Token: 0x0600144B RID: 5195 RVA: 0x0007EF70 File Offset: 0x0007D170
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal void b(JNSCQ A_1)
		{
			this.a = (JNSCQ)Delegate.Remove(this.a, A_1);
		}

		// Token: 0x0600144C RID: 5196 RVA: 0x0007EF89 File Offset: 0x0007D189
		private void a(JNSCP A_1)
		{
			if (this.a != null)
			{
				this.a(this, A_1);
			}
		}

		// Token: 0x0600144D RID: 5197 RVA: 0x0007EFA0 File Offset: 0x0007D1A0
		private void a(object A_1, EventArgs A_2)
		{
			if (this.c == -1)
			{
				this.p();
				return;
			}
			Point p = Control.MousePosition;
			p = base.PointToClient(p);
			if (this.a[this.c].a.Contains(p.X, p.Y))
			{
				this.a(new JNSCP(this.c));
			}
			this.a.Interval = 150;
		}

		// Token: 0x0600144E RID: 5198 RVA: 0x0007F017 File Offset: 0x0007D217
		private void p()
		{
			this.a.Enabled = false;
			this.a.Interval = 300;
		}

		// Token: 0x0600144F RID: 5199 RVA: 0x0007F035 File Offset: 0x0007D235
		internal ControlStyle q()
		{
			return this.a;
		}

		// Token: 0x06001450 RID: 5200 RVA: 0x0007F040 File Offset: 0x0007D240
		internal void a(ControlStyle A_1)
		{
			this.a = A_1;
			if (this.a != null && this.a != null)
			{
				this.a.BackColor = this.a.WindowColor;
				this.a.ForeColor = this.a.WindowTextColor;
			}
		}

		// Token: 0x06001451 RID: 5201 RVA: 0x0007F090 File Offset: 0x0007D290
		internal bool r()
		{
			return this.e;
		}

		// Token: 0x06001452 RID: 5202 RVA: 0x0007F098 File Offset: 0x0007D298
		internal void e(bool A_1)
		{
			if (this.e != A_1)
			{
				this.e = A_1;
				this.o();
			}
		}

		// Token: 0x0400070E RID: 1806
		private bool a = true;

		// Token: 0x0400070F RID: 1807
		private Timer a;

		// Token: 0x04000710 RID: 1808
		private NumericEdit a;

		// Token: 0x04000711 RID: 1809
		private EventHandler a;

		// Token: 0x04000712 RID: 1810
		private bool b;

		// Token: 0x04000713 RID: 1811
		private int a;

		// Token: 0x04000714 RID: 1812
		private int b = -1;

		// Token: 0x04000715 RID: 1813
		private int c = -1;

		// Token: 0x04000716 RID: 1814
		private int d = -1;

		// Token: 0x04000717 RID: 1815
		private bool c;

		// Token: 0x04000718 RID: 1816
		private bool d = true;

		// Token: 0x04000719 RID: 1817
		private string a = global::a.a("ᒻᓎᓌᓘᓛᓍᒣ");

		// Token: 0x0400071A RID: 1818
		private string b = global::a.a("ᓘᓏ");

		// Token: 0x0400071B RID: 1819
		private int e = -1;

		// Token: 0x0400071C RID: 1820
		private Rectangle a;

		// Token: 0x0400071D RID: 1821
		private Rectangle b;

		// Token: 0x0400071E RID: 1822
		private Rectangle c;

		// Token: 0x0400071F RID: 1823
		private JNSDJ[] a = new JNSDJ[5];

		// Token: 0x04000720 RID: 1824
		private JNSCQ a;

		// Token: 0x04000721 RID: 1825
		private ControlStyle a;

		// Token: 0x04000722 RID: 1826
		private bool e;
	}
}
