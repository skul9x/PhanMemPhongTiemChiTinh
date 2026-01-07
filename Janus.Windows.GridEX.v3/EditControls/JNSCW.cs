using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Janus.Windows.Common;
using Janus.Windows.GridEX.Internal;

namespace Janus.Windows.GridEX.EditControls
{
	// Token: 0x0200007D RID: 125
	internal class JNSCW : Control
	{
		// Token: 0x0600112B RID: 4395 RVA: 0x0006E0C8 File Offset: 0x0006C2C8
		internal JNSCW(GridEXColumn column)
		{
			base.SetStyle(ControlStyles.Selectable, true);
			base.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
			base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
			base.SetStyle(ControlStyles.UserPaint, true);
			this.a = column;
		}

		// Token: 0x0600112C RID: 4396 RVA: 0x0006E134 File Offset: 0x0006C334
		protected override void OnPaint(PaintEventArgs pe)
		{
			this.a(pe.Graphics, this.a);
		}

		// Token: 0x0600112D RID: 4397 RVA: 0x0006E148 File Offset: 0x0006C348
		protected override void OnClick(EventArgs e)
		{
			base.OnClick(e);
		}

		// Token: 0x0600112E RID: 4398 RVA: 0x0006E151 File Offset: 0x0006C351
		protected override void OnMouseClick(MouseEventArgs e)
		{
			base.OnMouseClick(e);
			if (e.Button == MouseButtons.Left)
			{
				this.e();
			}
		}

		// Token: 0x0600112F RID: 4399 RVA: 0x0006E16D File Offset: 0x0006C36D
		protected override void OnDoubleClick(EventArgs e)
		{
			base.OnDoubleClick(e);
			this.e();
		}

		// Token: 0x06001130 RID: 4400 RVA: 0x0006E17C File Offset: 0x0006C37C
		protected override void OnKeyPress(KeyPressEventArgs e)
		{
			base.OnKeyPress(e);
			if (!e.Handled && char.IsSeparator(e.KeyChar))
			{
				this.e();
			}
		}

		// Token: 0x06001131 RID: 4401 RVA: 0x0006E1A0 File Offset: 0x0006C3A0
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal void a(EventHandler A_1)
		{
			this.a = (EventHandler)Delegate.Combine(this.a, A_1);
		}

		// Token: 0x06001132 RID: 4402 RVA: 0x0006E1B9 File Offset: 0x0006C3B9
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal void b(EventHandler A_1)
		{
			this.a = (EventHandler)Delegate.Remove(this.a, A_1);
		}

		// Token: 0x06001133 RID: 4403 RVA: 0x0006E1D2 File Offset: 0x0006C3D2
		protected virtual void OnReturnKey(EventArgs e)
		{
			if (this.a != null)
			{
				this.a(this, e);
			}
		}

		// Token: 0x06001134 RID: 4404 RVA: 0x0006E1E9 File Offset: 0x0006C3E9
		public object a()
		{
			return this.a;
		}

		// Token: 0x06001135 RID: 4405 RVA: 0x0006E1F4 File Offset: 0x0006C3F4
		public void a(object A_1)
		{
			if (JNSDI.a(A_1, this.a, null, true) != 0)
			{
				if (this.f)
				{
					if (this.f(A_1) || this.g(A_1) || this.h(A_1))
					{
						this.a = A_1;
					}
					else
					{
						this.a = this.b;
					}
				}
				else if (this.h(A_1) || this.g(A_1))
				{
					this.a = A_1;
				}
				else
				{
					this.a = this.d;
				}
				base.Invalidate();
				this.OnChange(EventArgs.Empty);
			}
		}

		// Token: 0x06001136 RID: 4406 RVA: 0x0006E283 File Offset: 0x0006C483
		[MethodImpl(MethodImplOptions.Synchronized)]
		public void c(EventHandler A_1)
		{
			this.b = (EventHandler)Delegate.Combine(this.b, A_1);
		}

		// Token: 0x06001137 RID: 4407 RVA: 0x0006E29C File Offset: 0x0006C49C
		[MethodImpl(MethodImplOptions.Synchronized)]
		public void d(EventHandler A_1)
		{
			this.b = (EventHandler)Delegate.Remove(this.b, A_1);
		}

		// Token: 0x06001138 RID: 4408 RVA: 0x0006E2B5 File Offset: 0x0006C4B5
		protected virtual void OnChange(EventArgs e)
		{
			if (this.b != null)
			{
				this.b(this, e);
			}
		}

		// Token: 0x06001139 RID: 4409 RVA: 0x0006E2CC File Offset: 0x0006C4CC
		public void b(object A_1)
		{
			if (this.f)
			{
				if (this.f(A_1) || this.g(A_1) || this.h(A_1))
				{
					this.a = A_1;
					return;
				}
				this.a = this.b;
				return;
			}
			else
			{
				if (this.h(A_1) || this.g(A_1))
				{
					this.a = A_1;
					return;
				}
				this.a = this.d;
				return;
			}
		}

		// Token: 0x0600113A RID: 4410 RVA: 0x0006E337 File Offset: 0x0006C537
		internal bool b()
		{
			return this.a;
		}

		// Token: 0x0600113B RID: 4411 RVA: 0x0006E33F File Offset: 0x0006C53F
		internal void a(bool A_1)
		{
			if (A_1 != this.a)
			{
				this.a = A_1;
				base.Invalidate();
			}
		}

		// Token: 0x0600113C RID: 4412 RVA: 0x0006E358 File Offset: 0x0006C558
		protected override void OnResize(EventArgs e)
		{
			base.OnResize(e);
			Rectangle clientRectangle = base.ClientRectangle;
			int num = 11;
			int num2 = 11;
			bool flag = this.a && JNSEF.a();
			if (flag)
			{
				num += 2;
				num2 += 2;
			}
			if (this.e)
			{
				this.a = new Rectangle(clientRectangle.Left + (clientRectangle.Width - num) / 2, clientRectangle.Top + (clientRectangle.Height - num2) / 2, num, num2);
			}
			else
			{
				this.a = new Rectangle(clientRectangle.Left + 2, clientRectangle.Top + (clientRectangle.Height - num2) / 2, num, num2);
			}
			base.Invalidate();
		}

		// Token: 0x0600113D RID: 4413 RVA: 0x0006E404 File Offset: 0x0006C604
		protected override void OnMouseDown(MouseEventArgs e)
		{
			base.OnMouseDown(e);
			if (e.Button == MouseButtons.Left && base.ClientRectangle.Contains(e.X, e.Y))
			{
				this.b = true;
				this.c(true);
			}
		}

		// Token: 0x0600113E RID: 4414 RVA: 0x0006E450 File Offset: 0x0006C650
		protected override void OnMouseMove(MouseEventArgs e)
		{
			base.OnMouseMove(e);
			if (!this.b)
			{
				if (e.Button == MouseButtons.None)
				{
					if (base.ClientRectangle.Contains(e.X, e.Y))
					{
						this.b(true);
						return;
					}
					this.b(false);
				}
				return;
			}
			if (!base.ClientRectangle.Contains(e.X, e.Y))
			{
				this.c(false);
				return;
			}
			this.c(true);
		}

		// Token: 0x0600113F RID: 4415 RVA: 0x0006E4CB File Offset: 0x0006C6CB
		protected override void OnMouseUp(MouseEventArgs e)
		{
			base.OnMouseUp(e);
			if (this.b)
			{
				this.b = false;
				this.c(false);
			}
		}

		// Token: 0x06001140 RID: 4416 RVA: 0x0006E4EA File Offset: 0x0006C6EA
		protected override void OnMouseLeave(EventArgs e)
		{
			base.OnMouseLeave(e);
			this.b(false);
		}

		// Token: 0x06001141 RID: 4417 RVA: 0x0006E4FA File Offset: 0x0006C6FA
		private void b(bool A_1)
		{
			if (this.c != A_1)
			{
				this.c = A_1;
				base.Invalidate(this.a);
			}
		}

		// Token: 0x06001142 RID: 4418 RVA: 0x0006E518 File Offset: 0x0006C718
		private void c(bool A_1)
		{
			if (this.d != A_1)
			{
				this.d = A_1;
				base.Invalidate(this.a);
			}
		}

		// Token: 0x06001143 RID: 4419 RVA: 0x0006E538 File Offset: 0x0006C738
		private void a(Graphics A_1, object A_2)
		{
			TriState triState;
			if (this.f(A_2))
			{
				triState = TriState.Empty;
			}
			else if (this.g(A_2))
			{
				triState = TriState.True;
			}
			else
			{
				triState = TriState.False;
			}
			JNSDD jnsdd = this.a.a().g();
			if (jnsdd.a() != null)
			{
				JNSCW.a(A_1, base.ClientRectangle, this.a, jnsdd.a(), triState, this.e, this.c, this.d, this.g);
				return;
			}
			if (jnsdd.a())
			{
				JNSCW.a(A_1, base.ClientRectangle, this.a, jnsdd.a(), triState, this.e, this.c, this.d, this.g);
				return;
			}
			if (jnsdd.b)
			{
				JNSCW.a(A_1, base.ClientRectangle, this.a, triState, this.c, this.d, this.e, this.g);
				return;
			}
			JNSCW.a(A_1, base.ClientRectangle, this.a, triState, this.e, this.g);
		}

		// Token: 0x06001144 RID: 4420 RVA: 0x0006E63C File Offset: 0x0006C83C
		private static void a(Graphics A_0, Rectangle A_1, Pen A_2)
		{
			A_1.Inflate(-1, -1);
			int num = A_1.Top + 2;
			int num2 = A_1.Left;
			for (int i = 0; i < A_1.Width; i++)
			{
				A_0.DrawLine(A_2, num2, num, num2, num + 2);
				if (i < 2)
				{
					num++;
				}
				else
				{
					num--;
				}
				num2++;
			}
		}

		// Token: 0x06001145 RID: 4421 RVA: 0x0006E695 File Offset: 0x0006C895
		public void d(bool A_1)
		{
			if (A_1 != this.e)
			{
				this.e = A_1;
				base.Invalidate();
			}
		}

		// Token: 0x06001146 RID: 4422 RVA: 0x0006E6AD File Offset: 0x0006C8AD
		public bool c()
		{
			return this.f;
		}

		// Token: 0x06001147 RID: 4423 RVA: 0x0006E6B5 File Offset: 0x0006C8B5
		public void e(bool A_1)
		{
			if (A_1 != this.f)
			{
				this.f = A_1;
			}
		}

		// Token: 0x06001148 RID: 4424 RVA: 0x0006E6C7 File Offset: 0x0006C8C7
		public void c(object A_1)
		{
			if (A_1 != this.b)
			{
				if (this.f(this.a))
				{
					this.a = A_1;
				}
				this.b = A_1;
				base.Invalidate();
			}
		}

		// Token: 0x06001149 RID: 4425 RVA: 0x0006E6F4 File Offset: 0x0006C8F4
		public object d()
		{
			return this.c;
		}

		// Token: 0x0600114A RID: 4426 RVA: 0x0006E6FC File Offset: 0x0006C8FC
		public void d(object A_1)
		{
			if (A_1 != this.c)
			{
				if (this.g(this.a))
				{
					this.a = A_1;
				}
				this.c = A_1;
				base.Invalidate();
			}
		}

		// Token: 0x0600114B RID: 4427 RVA: 0x0006E729 File Offset: 0x0006C929
		public void e(object A_1)
		{
			if (A_1 != this.d)
			{
				if (this.h(this.a))
				{
					this.a = A_1;
				}
				this.d = A_1;
				base.Invalidate();
			}
		}

		// Token: 0x0600114C RID: 4428 RVA: 0x0006E756 File Offset: 0x0006C956
		internal static bool a(object A_0, object A_1)
		{
			return JNSDI.a(A_0, A_1, null, true) == 0;
		}

		// Token: 0x0600114D RID: 4429 RVA: 0x0006E764 File Offset: 0x0006C964
		internal static Rectangle a(Rectangle A_0, CheckBoxAlignment A_1, int A_2)
		{
			Rectangle result = A_0;
			switch (A_1)
			{
			case CheckBoxAlignment.TopLeft:
			case CheckBoxAlignment.TopCenter:
			case CheckBoxAlignment.TopRight:
				result.Y = A_0.Top + 1;
				break;
			case CheckBoxAlignment.MiddleLeft:
			case CheckBoxAlignment.MiddleCenter:
			case CheckBoxAlignment.MiddleRight:
				result.Y = A_0.Top + (A_0.Height - A_2) / 2;
				break;
			case CheckBoxAlignment.BottomLeft:
			case CheckBoxAlignment.BottomCenter:
			case CheckBoxAlignment.BottomRight:
				result.Y = A_0.Bottom - A_2 - 1;
				break;
			}
			switch (A_1)
			{
			case CheckBoxAlignment.TopLeft:
			case CheckBoxAlignment.MiddleLeft:
			case CheckBoxAlignment.BottomLeft:
				result.X = A_0.X + 1;
				break;
			case CheckBoxAlignment.TopCenter:
			case CheckBoxAlignment.MiddleCenter:
			case CheckBoxAlignment.BottomCenter:
				result.X = A_0.X + (A_0.Width - A_2) / 2;
				break;
			case CheckBoxAlignment.TopRight:
			case CheckBoxAlignment.MiddleRight:
			case CheckBoxAlignment.BottomRight:
				result.X = A_0.Right - A_2 - 1;
				break;
			}
			result.Height = A_2;
			result.Width = A_2;
			return result;
		}

		// Token: 0x0600114E RID: 4430 RVA: 0x0006E864 File Offset: 0x0006CA64
		internal static bool a(Graphics A_0, Rectangle A_1, GridEXColumn A_2, TriState A_3, bool A_4, bool A_5, bool A_6)
		{
			return JNSCW.a(A_0, A_1, A_2, A_3, A_4, A_5, A_6, false);
		}

		// Token: 0x0600114F RID: 4431 RVA: 0x0006E878 File Offset: 0x0006CA78
		internal static bool a(Graphics A_0, Rectangle A_1, GridEXColumn A_2, TriState A_3, bool A_4, bool A_5, bool A_6, bool A_7)
		{
			bool a_ = false;
			bool a_2 = false;
			if (A_3 == TriState.True)
			{
				a_ = true;
			}
			else if (A_3 == TriState.Empty)
			{
				a_2 = true;
			}
			CheckBoxAlignment checkBoxAlignment = CheckBoxAlignment.MiddleCenter;
			if (A_2 != null)
			{
				checkBoxAlignment = A_2.CheckBoxAlignment;
			}
			if (checkBoxAlignment == CheckBoxAlignment.Default)
			{
				if (A_6)
				{
					checkBoxAlignment = CheckBoxAlignment.MiddleCenter;
				}
				else
				{
					checkBoxAlignment = CheckBoxAlignment.MiddleLeft;
				}
			}
			if (A_2 != null && A_2.d())
			{
				checkBoxAlignment = JNSCW.a(checkBoxAlignment);
			}
			int a_3 = 13;
			A_1 = JNSCW.a(A_1, checkBoxAlignment, a_3);
			return JNSEF.b(A_0, A_1, A_4, A_5, a_2, a_);
		}

		// Token: 0x06001150 RID: 4432 RVA: 0x0006E8DB File Offset: 0x0006CADB
		internal static void a(Graphics A_0, Rectangle A_1, GridEXColumn A_2, TriState A_3, bool A_4)
		{
			JNSCW.a(A_0, A_1, A_2, A_3, A_4, false);
		}

		// Token: 0x06001151 RID: 4433 RVA: 0x0006E8EC File Offset: 0x0006CAEC
		internal static void a(Graphics A_0, Rectangle A_1, GridEXColumn A_2, TriState A_3, bool A_4, bool A_5)
		{
			CheckBoxAlignment checkBoxAlignment = CheckBoxAlignment.MiddleCenter;
			if (A_2 != null)
			{
				checkBoxAlignment = A_2.CheckBoxAlignment;
			}
			if (checkBoxAlignment == CheckBoxAlignment.Default)
			{
				if (A_4)
				{
					checkBoxAlignment = CheckBoxAlignment.MiddleCenter;
				}
				else
				{
					checkBoxAlignment = CheckBoxAlignment.MiddleLeft;
				}
			}
			if (A_2 != null && A_2.d())
			{
				checkBoxAlignment = JNSCW.a(checkBoxAlignment);
			}
			Rectangle rectangle = JNSCW.a(A_1, checkBoxAlignment, 11);
			rectangle = JNSDI.a(A_0, SystemPens.WindowFrame, rectangle);
			A_0.FillRectangle(SystemBrushes.Window, rectangle);
			if (A_3 == TriState.Empty)
			{
				rectangle.Inflate(-1, -1);
				A_0.FillRectangle(SystemBrushes.Control, rectangle);
				if (A_5)
				{
					rectangle.Inflate(1, 1);
					A_3 = TriState.True;
				}
			}
			if (A_3 == TriState.True)
			{
				JNSCW.a(A_0, rectangle, SystemPens.WindowFrame);
			}
		}

		// Token: 0x06001152 RID: 4434 RVA: 0x0006E97F File Offset: 0x0006CB7F
		private bool f(object A_1)
		{
			return JNSCW.a(this.b, A_1);
		}

		// Token: 0x06001153 RID: 4435 RVA: 0x0006E98D File Offset: 0x0006CB8D
		private bool g(object A_1)
		{
			return JNSCW.a(this.c, A_1);
		}

		// Token: 0x06001154 RID: 4436 RVA: 0x0006E99B File Offset: 0x0006CB9B
		private bool h(object A_1)
		{
			return JNSCW.a(this.d, A_1);
		}

		// Token: 0x06001155 RID: 4437 RVA: 0x0006E9A9 File Offset: 0x0006CBA9
		internal void a(char A_1)
		{
			if (char.IsSeparator(A_1))
			{
				this.e();
			}
		}

		// Token: 0x06001156 RID: 4438 RVA: 0x0006E9B9 File Offset: 0x0006CBB9
		public void a(ControlStyle A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				base.Invalidate();
			}
		}

		// Token: 0x06001157 RID: 4439 RVA: 0x0006E9D4 File Offset: 0x0006CBD4
		internal void e()
		{
			if (this.f)
			{
				if (this.f(this.a))
				{
					this.a(this.d);
					return;
				}
				if (this.h(this.a))
				{
					this.a(this.c);
					return;
				}
				this.a(this.b);
				return;
			}
			else
			{
				if (this.h(this.a))
				{
					this.a(this.c);
					return;
				}
				this.a(this.d);
				return;
			}
		}

		// Token: 0x06001158 RID: 4440 RVA: 0x0006EA54 File Offset: 0x0006CC54
		internal void f()
		{
			if (this.f)
			{
				if (this.f(this.a))
				{
					this.a = this.d;
				}
				else if (this.h(this.a))
				{
					this.a = this.c;
				}
				else
				{
					this.a = this.b;
				}
			}
			else if (this.h(this.a))
			{
				this.a = this.c;
			}
			else
			{
				this.a = this.d;
			}
			this.OnChange(EventArgs.Empty);
			base.Invalidate();
		}

		// Token: 0x06001159 RID: 4441 RVA: 0x0006EAE8 File Offset: 0x0006CCE8
		private static CheckBoxAlignment a(CheckBoxAlignment A_0)
		{
			switch (A_0)
			{
			case CheckBoxAlignment.TopLeft:
				return CheckBoxAlignment.TopRight;
			case CheckBoxAlignment.TopRight:
				return CheckBoxAlignment.TopLeft;
			case CheckBoxAlignment.MiddleLeft:
				return CheckBoxAlignment.MiddleRight;
			case CheckBoxAlignment.MiddleRight:
				return CheckBoxAlignment.MiddleLeft;
			case CheckBoxAlignment.BottomLeft:
				return CheckBoxAlignment.BottomRight;
			case CheckBoxAlignment.BottomRight:
				return CheckBoxAlignment.BottomLeft;
			}
			return A_0;
		}

		// Token: 0x0600115A RID: 4442 RVA: 0x0006EB34 File Offset: 0x0006CD34
		internal static void a(Graphics A_0, Rectangle A_1, GridEXColumn A_2, JNSDC A_3, TriState A_4, bool A_5, bool A_6, bool A_7)
		{
			JNSCW.a(A_0, A_1, A_2, A_3, A_4, A_5, A_6, A_7, false);
		}

		// Token: 0x0600115B RID: 4443 RVA: 0x0006EB54 File Offset: 0x0006CD54
		internal static void a(Graphics A_0, Rectangle A_1, GridEXColumn A_2, JNSDC A_3, TriState A_4, bool A_5, bool A_6, bool A_7, bool A_8)
		{
			CheckBoxAlignment checkBoxAlignment = CheckBoxAlignment.MiddleCenter;
			if (A_2 != null)
			{
				checkBoxAlignment = A_2.CheckBoxAlignment;
			}
			if (checkBoxAlignment == CheckBoxAlignment.Default)
			{
				if (A_5)
				{
					checkBoxAlignment = CheckBoxAlignment.MiddleCenter;
				}
				else
				{
					checkBoxAlignment = CheckBoxAlignment.MiddleLeft;
				}
			}
			if (A_2 != null && A_2.d())
			{
				checkBoxAlignment = JNSCW.a(checkBoxAlignment);
			}
			Rectangle rectangle = JNSCW.a(A_1, checkBoxAlignment, 13);
			LinearGradientBrush linearGradientBrush;
			if (A_7)
			{
				linearGradientBrush = new LinearGradientBrush(Rectangle.Inflate(rectangle, 1, 1), A_3.a(GridColors.PressedElement), A_3.a(GridColors.PressedElementGradient), LinearGradientMode.Vertical);
			}
			else if (A_6)
			{
				linearGradientBrush = new LinearGradientBrush(Rectangle.Inflate(rectangle, 1, 1), A_3.a(GridColors.HotElement), A_3.a(GridColors.HotElementGradient), LinearGradientMode.Vertical);
			}
			else
			{
				linearGradientBrush = new LinearGradientBrush(Rectangle.Inflate(rectangle, 1, 1), A_3.a(GridColors.HeaderBorder), Color.White, LinearGradientMode.ForwardDiagonal);
				linearGradientBrush.Blend = new Blend(3)
				{
					Positions = new float[]
					{
						0f,
						0.3f,
						1f
					},
					Factors = new float[]
					{
						0f,
						0.8f,
						1f
					}
				};
			}
			A_0.FillRectangle(linearGradientBrush, rectangle);
			linearGradientBrush.Dispose();
			Pen pen = new Pen(JNSDI.a(A_3.a(GridColors.ControlBorder), Color.Black, 0.5f));
			JNSDI.a(A_0, pen, rectangle);
			pen.Dispose();
			Color color = SystemColors.Highlight;
			if ((double)color.GetBrightness() > 0.4)
			{
				color = JNSDI.a(color, Color.Black, 0.75f);
			}
			if (A_4 == TriState.True)
			{
				rectangle.Inflate(-2, -2);
				pen = new Pen(color);
				JNSCW.a(A_0, rectangle, pen);
				pen.Dispose();
				return;
			}
			if (A_4 == TriState.Empty)
			{
				color = JNSDI.a(color, Color.White, 0.5f);
				if (A_8)
				{
					rectangle.Inflate(-2, -2);
					Brush brush = new SolidBrush(color);
					A_0.FillRectangle(brush, rectangle);
					brush.Dispose();
					color = SystemColors.Highlight;
					if ((double)color.GetBrightness() > 0.4)
					{
						color = JNSDI.a(color, Color.Black, 0.75f);
					}
					pen = new Pen(color);
					JNSCW.a(A_0, rectangle, pen);
					pen.Dispose();
					return;
				}
				rectangle.Inflate(-3, -3);
				Brush brush2 = new SolidBrush(color);
				A_0.FillRectangle(brush2, rectangle);
				brush2.Dispose();
			}
		}

		// Token: 0x0600115C RID: 4444 RVA: 0x0006ED94 File Offset: 0x0006CF94
		internal static void a(Graphics A_0, Rectangle A_1, GridEXColumn A_2, Office2007ControlRenderer A_3, TriState A_4, bool A_5, bool A_6, bool A_7, bool A_8)
		{
			A_8 = true;
			CheckBoxAlignment checkBoxAlignment = CheckBoxAlignment.MiddleCenter;
			if (A_2 != null)
			{
				checkBoxAlignment = A_2.CheckBoxAlignment;
			}
			if (checkBoxAlignment == CheckBoxAlignment.Default)
			{
				if (A_5)
				{
					checkBoxAlignment = CheckBoxAlignment.MiddleCenter;
				}
				else
				{
					checkBoxAlignment = CheckBoxAlignment.MiddleLeft;
				}
			}
			if (A_2 != null && A_2.d())
			{
				checkBoxAlignment = JNSCW.a(checkBoxAlignment);
			}
			Rectangle rect = JNSCW.a(A_1, checkBoxAlignment, 13);
			CheckState checkState = CheckState.Unchecked;
			if (A_4 == TriState.True)
			{
				checkState = CheckState.Checked;
			}
			else if (A_4 == TriState.Empty && A_8)
			{
				checkState = CheckState.Indeterminate;
			}
			A_3.PaintCheckBox(A_0, rect, checkState, A_6, A_7, false);
		}

		// Token: 0x0400060A RID: 1546
		private GridEXColumn a;

		// Token: 0x0400060B RID: 1547
		private EventHandler a;

		// Token: 0x0400060C RID: 1548
		private object a;

		// Token: 0x0400060D RID: 1549
		private EventHandler b;

		// Token: 0x0400060E RID: 1550
		private bool a = true;

		// Token: 0x0400060F RID: 1551
		private bool b;

		// Token: 0x04000610 RID: 1552
		private bool c;

		// Token: 0x04000611 RID: 1553
		private bool d;

		// Token: 0x04000612 RID: 1554
		private Rectangle a;

		// Token: 0x04000613 RID: 1555
		private bool e = true;

		// Token: 0x04000614 RID: 1556
		private bool f;

		// Token: 0x04000615 RID: 1557
		private object b;

		// Token: 0x04000616 RID: 1558
		private object c = true;

		// Token: 0x04000617 RID: 1559
		private object d = false;

		// Token: 0x04000618 RID: 1560
		private ControlStyle a;

		// Token: 0x04000619 RID: 1561
		internal bool g;
	}
}
