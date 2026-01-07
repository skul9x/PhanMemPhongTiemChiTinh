using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Security.Permissions;
using System.Windows.Forms;
using Janus.Windows.GridEX.Internal;

namespace Janus.Windows.GridEX.EditControls
{
	// Token: 0x020000B1 RID: 177
	[ToolboxItem(false)]
	internal class JNST : ContainerControl, JNSC
	{
		// Token: 0x0600139F RID: 5023 RVA: 0x0007BD08 File Offset: 0x00079F08
		internal JNST()
		{
			this.q();
			this.a();
			base.SetStyle(ControlStyles.ResizeRedraw, true);
			base.SetStyle(ControlStyles.Selectable, true);
			base.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
			base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
			base.SetStyle(ControlStyles.UserPaint, true);
			this.e();
			base.CausesValidation = false;
		}

		// Token: 0x060013A0 RID: 5024 RVA: 0x0007BD9D File Offset: 0x00079F9D
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				this.c(false);
				if (this.a != null)
				{
					this.a = EditStyle.DropDownList;
					this.q();
				}
			}
			base.Dispose(disposing);
		}

		// Token: 0x060013A1 RID: 5025 RVA: 0x0007BDC5 File Offset: 0x00079FC5
		private void a()
		{
			base.Size = new Size(176, 15);
			this.ForeColor = SystemColors.WindowText;
			this.BackColor = SystemColors.Window;
		}

		// Token: 0x060013A2 RID: 5026 RVA: 0x0007BDEF File Offset: 0x00079FEF
		protected override void OnResize(EventArgs re)
		{
			base.OnResize(re);
			this.e();
		}

		// Token: 0x060013A3 RID: 5027 RVA: 0x0007BDFE File Offset: 0x00079FFE
		public ImageHorizontalAlignment b()
		{
			return this.a;
		}

		// Token: 0x060013A4 RID: 5028 RVA: 0x0007BE06 File Offset: 0x0007A006
		public void a(ImageHorizontalAlignment A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				this.e();
			}
		}

		// Token: 0x060013A5 RID: 5029 RVA: 0x0007BE1E File Offset: 0x0007A01E
		public ImageVerticalAlignment c()
		{
			return this.a;
		}

		// Token: 0x060013A6 RID: 5030 RVA: 0x0007BE26 File Offset: 0x0007A026
		public void a(ImageVerticalAlignment A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				this.e();
			}
		}

		// Token: 0x060013A7 RID: 5031 RVA: 0x0007BE3E File Offset: 0x0007A03E
		internal JNSCC d()
		{
			return this.a;
		}

		// Token: 0x060013A8 RID: 5032 RVA: 0x0007BE46 File Offset: 0x0007A046
		internal void a(JNSCC A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				this.e();
			}
		}

		// Token: 0x060013A9 RID: 5033 RVA: 0x0007BE60 File Offset: 0x0007A060
		private void e()
		{
			if (base.IsDisposed || base.Disposing)
			{
				return;
			}
			Rectangle clientRectangle = base.ClientRectangle;
			if (this.a != null)
			{
				Graphics graphics = base.CreateGraphics();
				this.a.X = JNSDI.a(graphics, this.a.Size, ref clientRectangle, this.a, this.Text, this.a, this.Font, this.RightToLeft == RightToLeft.Yes);
				this.a.Y = JNSDI.a(graphics, this.a.Size, ref clientRectangle, this.a, this.Text, this.a, this.Font, this.RightToLeft == RightToLeft.Yes);
				graphics.Dispose();
			}
			else
			{
				this.a = new Point(0, 0);
			}
			this.a = clientRectangle;
			if (this.a != null)
			{
				clientRectangle.X += 2;
				clientRectangle.Width -= 2;
				int width = clientRectangle.Width;
				int num = clientRectangle.Height;
				if (num > 0 && width > 0)
				{
					this.a.WordWrap = this.e;
					this.a.Multiline = this.e;
					this.a.AutoSize = false;
					if (!this.e)
					{
						num = this.a.Font.Height + 1;
					}
					this.a.Size = new Size(width, num + 2);
					if (this.b == TextAlignment.Near)
					{
						this.a.Location = new Point(clientRectangle.Left, clientRectangle.Top);
					}
					else if (this.b == TextAlignment.Far)
					{
						this.a.Location = new Point(clientRectangle.Left, clientRectangle.Bottom - this.a.Height);
					}
					else
					{
						this.a.Location = new Point(clientRectangle.Left, clientRectangle.Top + (clientRectangle.Height - num) / 2);
					}
					this.a.Visible = true;
				}
				else
				{
					this.a.Width = 0;
				}
			}
			base.Invalidate();
		}

		// Token: 0x060013AA RID: 5034 RVA: 0x0007C07D File Offset: 0x0007A27D
		internal bool f()
		{
			return this.a;
		}

		// Token: 0x060013AB RID: 5035 RVA: 0x0007C085 File Offset: 0x0007A285
		internal void a(bool A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				this.e();
			}
		}

		// Token: 0x060013AC RID: 5036 RVA: 0x0007C09D File Offset: 0x0007A29D
		internal bool g()
		{
			return this.b;
		}

		// Token: 0x060013AD RID: 5037 RVA: 0x0007C0A5 File Offset: 0x0007A2A5
		internal void b(bool A_1)
		{
			if (this.b != A_1)
			{
				this.b = A_1;
				base.Invalidate();
			}
		}

		// Token: 0x060013AE RID: 5038 RVA: 0x0007C0C0 File Offset: 0x0007A2C0
		protected override void OnPaint(PaintEventArgs pe)
		{
			Brush brush = new SolidBrush(this.BackColor);
			pe.Graphics.FillRectangle(brush, base.ClientRectangle);
			brush.Dispose();
			this.OnPaintText(pe.Graphics);
		}

		// Token: 0x060013AF RID: 5039 RVA: 0x0007C0FF File Offset: 0x0007A2FF
		protected override void OnMouseDown(MouseEventArgs me)
		{
			base.OnMouseDown(me);
			if (!base.ContainsFocus)
			{
				JNSDI.a(this);
			}
		}

		// Token: 0x060013B0 RID: 5040 RVA: 0x0007C116 File Offset: 0x0007A316
		protected override void OnGotFocus(EventArgs e)
		{
			base.OnGotFocus(e);
			if (this.a != null)
			{
				this.c = true;
				JNSDI.a(this.a);
				this.c = false;
			}
		}

		// Token: 0x060013B1 RID: 5041 RVA: 0x0007C140 File Offset: 0x0007A340
		internal void h()
		{
			JNSDI.a(this, true);
			this.OnScrollMouseDown();
		}

		// Token: 0x060013B2 RID: 5042 RVA: 0x0007C14F File Offset: 0x0007A34F
		protected virtual void OnScrollMouseDown()
		{
			this.DropListControl(false);
		}

		// Token: 0x060013B3 RID: 5043 RVA: 0x0007C158 File Offset: 0x0007A358
		protected virtual void DropListControl(bool setCapture)
		{
			this.OnDrop(EventArgs.Empty);
			this.d = true;
			if (this.a is MaskEdit)
			{
				((MaskEdit)this.a).i = true;
			}
		}

		// Token: 0x060013B4 RID: 5044 RVA: 0x0007C18A File Offset: 0x0007A38A
		public bool i()
		{
			return this.d;
		}

		// Token: 0x060013B5 RID: 5045 RVA: 0x0007C192 File Offset: 0x0007A392
		public void c(bool A_1)
		{
			if (A_1 && (this.a == EditStyle.Text || this.a == EditStyle.None))
			{
				return;
			}
			if (A_1 != this.d)
			{
				this.d = A_1;
				if (A_1)
				{
					this.DropListControl(true);
					return;
				}
				this.OnDropHide(true);
			}
		}

		// Token: 0x060013B6 RID: 5046 RVA: 0x0007C1CB File Offset: 0x0007A3CB
		public bool j()
		{
			return this.d;
		}

		// Token: 0x060013B7 RID: 5047 RVA: 0x0007C1D3 File Offset: 0x0007A3D3
		public void d(bool A_1)
		{
			if (A_1 && this.a == EditStyle.Text)
			{
				return;
			}
			if (A_1 != this.d)
			{
				this.d = A_1;
				if (A_1)
				{
					this.DropListControl(false);
					return;
				}
				this.OnDropHide(true);
			}
		}

		// Token: 0x060013B8 RID: 5048 RVA: 0x0007C203 File Offset: 0x0007A403
		protected internal virtual Control GetDropControl()
		{
			return null;
		}

		// Token: 0x060013B9 RID: 5049 RVA: 0x0007C206 File Offset: 0x0007A406
		void JNSC.OnDropListHide(bool cancel)
		{
			this.OnDropHide(cancel);
		}

		// Token: 0x060013BA RID: 5050 RVA: 0x0007C20F File Offset: 0x0007A40F
		void JNSC.OnComputeRows()
		{
		}

		// Token: 0x060013BB RID: 5051 RVA: 0x0007C211 File Offset: 0x0007A411
		protected virtual void OnDropHide(bool cancel)
		{
			this.d = false;
			this.OnDropDownHide(new JNSU(!cancel));
			if (this.a is MaskEdit)
			{
				((MaskEdit)this.a).i = false;
			}
		}

		// Token: 0x060013BC RID: 5052 RVA: 0x0007C247 File Offset: 0x0007A447
		public EditStyle k()
		{
			return this.a;
		}

		// Token: 0x060013BD RID: 5053 RVA: 0x0007C24F File Offset: 0x0007A44F
		public void a(EditStyle A_1)
		{
			if (!Enum.IsDefined(typeof(EditStyle), A_1))
			{
				throw new InvalidEnumArgumentException();
			}
			if (A_1 != this.a)
			{
				this.a = A_1;
				this.q();
			}
		}

		// Token: 0x060013BE RID: 5054 RVA: 0x0007C284 File Offset: 0x0007A484
		public bool l()
		{
			return this.e;
		}

		// Token: 0x060013BF RID: 5055 RVA: 0x0007C28C File Offset: 0x0007A48C
		public void e(bool A_1)
		{
			if (A_1 != this.e)
			{
				this.e = A_1;
				if (this.a != null)
				{
					this.a.WordWrap = this.e;
					this.a.Multiline = this.e;
					this.e();
					return;
				}
				base.Invalidate();
			}
		}

		// Token: 0x170003F8 RID: 1016
		// (get) Token: 0x060013C0 RID: 5056 RVA: 0x0007C2E0 File Offset: 0x0007A4E0
		public override bool Focused
		{
			get
			{
				return base.ContainsFocus;
			}
		}

		// Token: 0x060013C1 RID: 5057 RVA: 0x0007C2E8 File Offset: 0x0007A4E8
		public TextAlignment m()
		{
			return this.a;
		}

		// Token: 0x060013C2 RID: 5058 RVA: 0x0007C2F0 File Offset: 0x0007A4F0
		public void a(TextAlignment A_1)
		{
			if (!Enum.IsDefined(typeof(TextAlignment), A_1))
			{
				throw new ArgumentException();
			}
			if (A_1 != this.a)
			{
				this.a = A_1;
				this.n();
			}
		}

		// Token: 0x060013C3 RID: 5059 RVA: 0x0007C328 File Offset: 0x0007A528
		private void n()
		{
			if (this.a != null)
			{
				switch (this.a)
				{
				case TextAlignment.Center:
					this.a.TextAlign = HorizontalAlignment.Center;
					return;
				case TextAlignment.Far:
					this.a.TextAlign = HorizontalAlignment.Right;
					return;
				default:
					this.a.TextAlign = HorizontalAlignment.Left;
					break;
				}
			}
		}

		// Token: 0x060013C4 RID: 5060 RVA: 0x0007C37C File Offset: 0x0007A57C
		private void o()
		{
			if (this.b != '\0')
			{
				this.a = new MaskEdit(false);
				return;
			}
			this.a = new JNSCR();
		}

		// Token: 0x060013C5 RID: 5061 RVA: 0x0007C39E File Offset: 0x0007A59E
		public CharacterCasing p()
		{
			return this.a;
		}

		// Token: 0x060013C6 RID: 5062 RVA: 0x0007C3A6 File Offset: 0x0007A5A6
		public void a(CharacterCasing A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				if (this.a != null)
				{
					this.a.CharacterCasing = A_1;
				}
			}
		}

		// Token: 0x060013C7 RID: 5063 RVA: 0x0007C3CC File Offset: 0x0007A5CC
		private void q()
		{
			int num = 0;
			int num2 = 0;
			if (this.a is MaskEdit)
			{
				num = 1;
			}
			else if (this.a is NumericEdit)
			{
				num = 2;
			}
			if (this.a != EditStyle.DropDownList && this.a != EditStyle.None && this.g)
			{
				if (this.h && this.a == EditStyle.Text)
				{
					num2 = 2;
				}
				else
				{
					num2 = 1;
				}
			}
			if (num2 != num && this.a != null)
			{
				if (num == 1)
				{
					((MaskEdit)this.a).b(new EventHandler(this.e));
					((MaskEdit)this.a).f(new EventHandler(this.d));
				}
				else if (num == 2)
				{
					((NumericEdit)this.a).ValueChanged -= this.a;
				}
				this.a.TextChanged -= this.h;
				this.a.KeyDown -= this.a;
				this.a.KeyPress -= this.a;
				this.a.KeyUp -= this.b;
				this.a.GotFocus -= this.b;
				this.a.LostFocus -= this.c;
				this.a.MouseWheel -= this.f;
				this.a.MouseDown -= this.a;
				this.a.MouseMove -= this.e;
				this.a.MouseUp -= this.b;
				this.a.MouseClick -= this.c;
				this.a.MouseDoubleClick -= this.d;
				this.a.Click -= this.f;
				this.a.DoubleClick -= this.g;
				base.Controls.Remove(this.a);
				this.a.Dispose();
				this.a = null;
			}
			if (num2 != num)
			{
				if (num2 == 1)
				{
					this.o();
					((MaskEdit)this.a).Mask = this.a;
					((MaskEdit)this.a).PromptChar = this.a;
					((MaskEdit)this.a).IncludeLiterals = this.i;
					((MaskEdit)this.a).a(new EventHandler(this.e));
					((MaskEdit)this.a).e(new EventHandler(this.d));
				}
				else
				{
					if (num2 != 2)
					{
						return;
					}
					this.a = new NumericEdit(false);
					this.a(this.a);
					((NumericEdit)this.a).ValueChanged += this.a;
				}
				this.a.BorderStyle = BorderStyle.None;
				this.n();
				this.a.Font = new Font(this.Font, this.Font.Style);
				this.a.ForeColor = this.ForeColor;
				this.a.BackColor = this.BackColor;
				this.a.PasswordChar = this.b;
				this.a.CharacterCasing = this.a;
				base.Controls.Add(this.a);
				this.a.TextChanged += this.h;
				this.a.KeyDown += this.a;
				this.a.KeyPress += this.a;
				this.a.KeyUp += this.b;
				this.a.GotFocus += this.b;
				this.a.LostFocus += this.c;
				this.a.MouseWheel += this.f;
				this.a.MouseDown += this.a;
				this.a.MouseMove += this.e;
				this.a.MouseUp += this.b;
				this.a.MouseClick += this.c;
				this.a.MouseDoubleClick += this.d;
				this.a.Click += this.f;
				this.a.DoubleClick += this.g;
			}
			this.e();
		}

		// Token: 0x060013C8 RID: 5064 RVA: 0x0007C89D File Offset: 0x0007AA9D
		private void a(object A_1, EventArgs A_2)
		{
			this.OnChange(A_2);
		}

		// Token: 0x060013C9 RID: 5065 RVA: 0x0007C8A6 File Offset: 0x0007AAA6
		private void b(object A_1, EventArgs A_2)
		{
			if (!this.c)
			{
				base.OnGotFocus(A_2);
			}
		}

		// Token: 0x060013CA RID: 5066 RVA: 0x0007C8B7 File Offset: 0x0007AAB7
		private void c(object A_1, EventArgs A_2)
		{
			base.OnLostFocus(A_2);
		}

		// Token: 0x060013CB RID: 5067 RVA: 0x0007C8C0 File Offset: 0x0007AAC0
		protected override void OnBackColorChanged(EventArgs e)
		{
			base.OnBackColorChanged(e);
			if (this.a != null)
			{
				this.a.BackColor = this.BackColor;
			}
		}

		// Token: 0x060013CC RID: 5068 RVA: 0x0007C8E2 File Offset: 0x0007AAE2
		protected override void OnFontChanged(EventArgs e)
		{
			base.OnFontChanged(e);
			if (this.a != null)
			{
				this.a.Font = this.Font;
			}
			this.e();
		}

		// Token: 0x060013CD RID: 5069 RVA: 0x0007C90A File Offset: 0x0007AB0A
		protected override void OnForeColorChanged(EventArgs e)
		{
			base.OnForeColorChanged(e);
			if (this.a != null)
			{
				this.a.ForeColor = this.ForeColor;
			}
		}

		// Token: 0x060013CE RID: 5070 RVA: 0x0007C92C File Offset: 0x0007AB2C
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal void a(EventHandler A_1)
		{
			this.a = (EventHandler)Delegate.Combine(this.a, A_1);
		}

		// Token: 0x060013CF RID: 5071 RVA: 0x0007C945 File Offset: 0x0007AB45
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal void b(EventHandler A_1)
		{
			this.a = (EventHandler)Delegate.Remove(this.a, A_1);
		}

		// Token: 0x060013D0 RID: 5072 RVA: 0x0007C95E File Offset: 0x0007AB5E
		protected virtual void OnEscapeKey(EventArgs e)
		{
			if (this.d)
			{
				this.OnDropHide(true);
				return;
			}
			if (this.a != null)
			{
				this.a(this, e);
			}
		}

		// Token: 0x060013D1 RID: 5073 RVA: 0x0007C985 File Offset: 0x0007AB85
		private void d(object A_1, EventArgs A_2)
		{
			this.OnEscapeKey(A_2);
		}

		// Token: 0x060013D2 RID: 5074 RVA: 0x0007C98E File Offset: 0x0007AB8E
		private void e(object A_1, EventArgs A_2)
		{
			this.OnKeyPressed(A_2);
		}

		// Token: 0x060013D3 RID: 5075 RVA: 0x0007C997 File Offset: 0x0007AB97
		private void a(object A_1, KeyPressEventArgs A_2)
		{
			base.OnKeyPress(A_2);
		}

		// Token: 0x060013D4 RID: 5076 RVA: 0x0007C9A0 File Offset: 0x0007ABA0
		private void a(object A_1, KeyEventArgs A_2)
		{
			this.OnKeyDown(A_2);
		}

		// Token: 0x060013D5 RID: 5077 RVA: 0x0007C9A9 File Offset: 0x0007ABA9
		private void b(object A_1, KeyEventArgs A_2)
		{
			this.OnKeyUp(A_2);
		}

		// Token: 0x060013D6 RID: 5078 RVA: 0x0007C9B2 File Offset: 0x0007ABB2
		private void a(object A_1, MouseEventArgs A_2)
		{
			base.OnMouseDown(JNSDI.a((Control)A_1, this, A_2));
		}

		// Token: 0x060013D7 RID: 5079 RVA: 0x0007C9C7 File Offset: 0x0007ABC7
		private void b(object A_1, MouseEventArgs A_2)
		{
			base.OnMouseUp(JNSDI.a((Control)A_1, this, A_2));
		}

		// Token: 0x060013D8 RID: 5080 RVA: 0x0007C9DC File Offset: 0x0007ABDC
		private void c(object A_1, MouseEventArgs A_2)
		{
			base.OnMouseClick(JNSDI.a((Control)A_1, this, A_2));
		}

		// Token: 0x060013D9 RID: 5081 RVA: 0x0007C9F1 File Offset: 0x0007ABF1
		private void d(object A_1, MouseEventArgs A_2)
		{
			base.OnMouseDoubleClick(JNSDI.a((Control)A_1, this, A_2));
		}

		// Token: 0x060013DA RID: 5082 RVA: 0x0007CA06 File Offset: 0x0007AC06
		private void e(object A_1, MouseEventArgs A_2)
		{
			base.OnMouseMove(JNSDI.a((Control)A_1, this, A_2));
		}

		// Token: 0x060013DB RID: 5083 RVA: 0x0007CA1B File Offset: 0x0007AC1B
		private void f(object A_1, EventArgs A_2)
		{
			base.OnClick(A_2);
		}

		// Token: 0x060013DC RID: 5084 RVA: 0x0007CA24 File Offset: 0x0007AC24
		private void g(object A_1, EventArgs A_2)
		{
			base.OnDoubleClick(A_2);
		}

		// Token: 0x060013DD RID: 5085 RVA: 0x0007CA2D File Offset: 0x0007AC2D
		protected virtual void OnKeyPressed(EventArgs e)
		{
		}

		// Token: 0x170003F9 RID: 1017
		// (get) Token: 0x060013DE RID: 5086 RVA: 0x0007CA2F File Offset: 0x0007AC2F
		// (set) Token: 0x060013DF RID: 5087 RVA: 0x0007CA38 File Offset: 0x0007AC38
		public override string Text
		{
			get
			{
				return base.Text;
			}
			set
			{
				if (value != this.Text)
				{
					if (this.a != null && this.a.Text != value)
					{
						this.a.Text = value;
						this.A();
						return;
					}
					base.Text = value;
					base.Invalidate();
				}
			}
		}

		// Token: 0x060013E0 RID: 5088 RVA: 0x0007CA90 File Offset: 0x0007AC90
		internal void a(char A_1)
		{
			if (this.a == null)
			{
				this.InternalProcessChar(A_1);
				return;
			}
			if (this.h)
			{
				((NumericEdit)this.a).a(A_1);
				return;
			}
			if (((MaskEdit)this.a).Mask.Length == 0)
			{
				this.Text = A_1.ToString(JNSDI.a());
				this.a.SelectionStart = this.Text.Length;
				this.a.ScrollToCaret();
				this.OnKeyPressed(EventArgs.Empty);
				return;
			}
			this.a.Text = global::a.a("");
			((MaskEdit)this.a).a(A_1);
			this.OnKeyPressed(EventArgs.Empty);
		}

		// Token: 0x060013E1 RID: 5089 RVA: 0x0007CB52 File Offset: 0x0007AD52
		protected virtual void InternalProcessChar(char keyChar)
		{
		}

		// Token: 0x060013E2 RID: 5090 RVA: 0x0007CB54 File Offset: 0x0007AD54
		public Image r()
		{
			return this.a;
		}

		// Token: 0x060013E3 RID: 5091 RVA: 0x0007CB5C File Offset: 0x0007AD5C
		public void a(Image A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				if (this.a != null)
				{
					this.f = true;
				}
				this.e();
				base.Invalidate();
			}
		}

		// Token: 0x060013E4 RID: 5092 RVA: 0x0007CB8C File Offset: 0x0007AD8C
		private void h(object A_1, EventArgs A_2)
		{
			if (!(this.a is MaskEdit))
			{
				base.Text = this.a.Text;
				return;
			}
			MaskEdit maskEdit = (MaskEdit)this.a;
			if (maskEdit.IncludeLiterals)
			{
				base.Text = maskEdit.f();
				return;
			}
			base.Text = maskEdit.UnmaskedText;
		}

		// Token: 0x060013E5 RID: 5093 RVA: 0x0007CBE5 File Offset: 0x0007ADE5
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal void c(EventHandler A_1)
		{
			this.b = (EventHandler)Delegate.Combine(this.b, A_1);
		}

		// Token: 0x060013E6 RID: 5094 RVA: 0x0007CBFE File Offset: 0x0007ADFE
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal void d(EventHandler A_1)
		{
			this.b = (EventHandler)Delegate.Remove(this.b, A_1);
		}

		// Token: 0x060013E7 RID: 5095 RVA: 0x0007CC17 File Offset: 0x0007AE17
		protected internal virtual void OnChange(EventArgs e)
		{
			if (this.b != null)
			{
				this.b(this, e);
			}
		}

		// Token: 0x060013E8 RID: 5096 RVA: 0x0007CC30 File Offset: 0x0007AE30
		[UIPermission(SecurityAction.Assert, Window = UIPermissionWindow.AllWindows)]
		protected override bool ProcessDialogKey(Keys keyData)
		{
			if (keyData != Keys.Escape)
			{
				if ((keyData == Keys.F4 || keyData == (Keys.Back | Keys.Space | Keys.Alt)) && this.k() != EditStyle.Text && this.a != EditStyle.None)
				{
					if (this.d)
					{
						this.OnDropHide(false);
					}
					else
					{
						this.DropListControl(true);
					}
					return true;
				}
			}
			else if (this.a != EditStyle.Text && this.d)
			{
				this.OnDropHide(false);
				return true;
			}
			IJanusContainer janusContainer = JNSDI.a(this);
			return (janusContainer != null && janusContainer.PreProcessDialogKey(keyData)) || base.ProcessDialogKey(keyData);
		}

		// Token: 0x060013E9 RID: 5097 RVA: 0x0007CCB4 File Offset: 0x0007AEB4
		protected override void OnKeyDown(KeyEventArgs e)
		{
			base.OnKeyDown(e);
			if (!e.Handled)
			{
				Keys keyCode = e.KeyCode;
				if (keyCode != Keys.Return)
				{
					if (keyCode == Keys.Escape)
					{
						this.c(false);
						return;
					}
					if (keyCode != Keys.F4)
					{
						return;
					}
					this.c(!this.d);
					return;
				}
				else if (this.i())
				{
					this.OnDropHide(false);
				}
			}
		}

		// Token: 0x060013EA RID: 5098 RVA: 0x0007CD0E File Offset: 0x0007AF0E
		public bool s()
		{
			return this.f;
		}

		// Token: 0x060013EB RID: 5099 RVA: 0x0007CD16 File Offset: 0x0007AF16
		public void f(bool A_1)
		{
			if (A_1 != this.f)
			{
				this.f = A_1;
				this.e();
			}
		}

		// Token: 0x060013EC RID: 5100 RVA: 0x0007CD2E File Offset: 0x0007AF2E
		public bool t()
		{
			return this.g;
		}

		// Token: 0x060013ED RID: 5101 RVA: 0x0007CD36 File Offset: 0x0007AF36
		public void g(bool A_1)
		{
			if (A_1 != this.g)
			{
				this.g = A_1;
				this.q();
				this.e();
			}
		}

		// Token: 0x060013EE RID: 5102 RVA: 0x0007CD54 File Offset: 0x0007AF54
		public int u()
		{
			if (this.a != null)
			{
				return this.a.Width;
			}
			return 0;
		}

		// Token: 0x060013EF RID: 5103 RVA: 0x0007CD6B File Offset: 0x0007AF6B
		internal void a(int A_1, int A_2, int A_3, int A_4)
		{
			this.b = A_1;
			this.d = A_2;
			this.c = A_3;
			this.e = A_4;
			this.e();
		}

		// Token: 0x060013F0 RID: 5104 RVA: 0x0007CD90 File Offset: 0x0007AF90
		public TextAlignment v()
		{
			return this.b;
		}

		// Token: 0x060013F1 RID: 5105 RVA: 0x0007CD98 File Offset: 0x0007AF98
		public void b(TextAlignment A_1)
		{
			if (A_1 != this.b)
			{
				this.b = A_1;
				this.e();
			}
		}

		// Token: 0x060013F2 RID: 5106 RVA: 0x0007CDB0 File Offset: 0x0007AFB0
		public ImageList w()
		{
			return this.a;
		}

		// Token: 0x060013F3 RID: 5107 RVA: 0x0007CDB8 File Offset: 0x0007AFB8
		public void a(ImageList A_1)
		{
			this.a = A_1;
		}

		// Token: 0x060013F4 RID: 5108 RVA: 0x0007CDC4 File Offset: 0x0007AFC4
		protected virtual void OnPaintText(Graphics g)
		{
			if (this.a != null)
			{
				g.DrawImage(this.a, new Rectangle(this.a.X, this.a.Y, this.a.Width, this.a.Height));
			}
			if (this.g && (this.k() == EditStyle.DropDownList || this.k() == EditStyle.None))
			{
				Rectangle a_ = this.a;
				this.d().a(g, this.Text, a_, this.Font, this.ForeColor);
			}
		}

		// Token: 0x060013F5 RID: 5109 RVA: 0x0007CE56 File Offset: 0x0007B056
		internal bool x()
		{
			return this.h;
		}

		// Token: 0x060013F6 RID: 5110 RVA: 0x0007CE5E File Offset: 0x0007B05E
		internal void h(bool A_1)
		{
			if (A_1 != this.h)
			{
				this.h = A_1;
				this.q();
			}
		}

		// Token: 0x060013F7 RID: 5111 RVA: 0x0007CE78 File Offset: 0x0007B078
		internal void a(Type A_1)
		{
			if (this.a is NumericEdit)
			{
				try
				{
					Type type = A_1;
					if (A_1.IsGenericType && A_1.GetGenericTypeDefinition() == typeof(Nullable<>))
					{
						Type[] genericArguments = A_1.GetGenericArguments();
						if (genericArguments.Length == 1)
						{
							type = genericArguments[0];
						}
					}
					TypeCode typeCode = Type.GetTypeCode(type);
					((NumericEdit)this.a).ValueType = (NumericEditValueType)typeCode;
				}
				catch
				{
					((NumericEdit)this.a).ValueType = NumericEditValueType.Double;
				}
			}
		}

		// Token: 0x060013F8 RID: 5112 RVA: 0x0007CF00 File Offset: 0x0007B100
		private void a(string A_1)
		{
			if (!(this.a is NumericEdit))
			{
				return;
			}
			NumericEdit numericEdit = (NumericEdit)this.a;
			numericEdit.EditMode = NumericEditMode.FormattedText;
			NumericEditFormatMask formatMask = NumericEditFormatMask.General;
			string text = global::a.a("ᒬᒾᒻᒻᒮᒷᒬᓂ");
			string text2 = global::a.a("ᒹᒮᒻᒬᒮᒷᒽ");
			string text3 = global::a.a("ᒰᒮᒷᒮᒻᒪᒵ");
			string text4 = global::a.a("ᒷᒾᒶᒫᒮᒻ");
			A_1 = A_1.ToUpper();
			if (A_1.StartsWith(text))
			{
				formatMask = NumericEditFormatMask.Currency;
				if (A_1 != text)
				{
					A_1 = A_1.Substring(text.Length);
				}
				else
				{
					A_1 = global::a.a("");
				}
			}
			else if (A_1.StartsWith(text2))
			{
				formatMask = NumericEditFormatMask.Percent;
				if (A_1 != text2)
				{
					A_1 = A_1.Substring(text2.Length);
				}
				else
				{
					A_1 = global::a.a("");
				}
			}
			else if (A_1.StartsWith(text3))
			{
				formatMask = NumericEditFormatMask.General;
				if (A_1 != text3)
				{
					A_1 = A_1.Substring(text3.Length);
				}
				else
				{
					A_1 = global::a.a("");
				}
			}
			else
			{
				if (!A_1.StartsWith(text4))
				{
					return;
				}
				formatMask = NumericEditFormatMask.Number;
				if (A_1 != text4)
				{
					A_1 = A_1.Substring(text4.Length);
				}
				else
				{
					A_1 = global::a.a("");
				}
			}
			int decimalDigits = -1;
			if (A_1.Length > 0)
			{
				try
				{
					decimalDigits = int.Parse(A_1);
				}
				catch
				{
					return;
				}
			}
			numericEdit.DecimalDigits = decimalDigits;
			numericEdit.FormatMask = formatMask;
			numericEdit.a(true);
			numericEdit.f = false;
		}

		// Token: 0x060013F9 RID: 5113 RVA: 0x0007D084 File Offset: 0x0007B284
		public string y()
		{
			return this.a;
		}

		// Token: 0x060013FA RID: 5114 RVA: 0x0007D08C File Offset: 0x0007B28C
		public void b(string A_1)
		{
			this.a = A_1;
			this.h(JNSDI.a(this.a));
			if (this.a is NumericEdit)
			{
				this.a(this.a);
				return;
			}
			if (this.a is MaskEdit)
			{
				((MaskEdit)this.a).Mask = this.a;
			}
		}

		// Token: 0x060013FB RID: 5115 RVA: 0x0007D0EE File Offset: 0x0007B2EE
		public char z()
		{
			return this.a;
		}

		// Token: 0x060013FC RID: 5116 RVA: 0x0007D0F6 File Offset: 0x0007B2F6
		public void b(char A_1)
		{
			if (A_1 != this.a)
			{
				this.a = A_1;
				if (this.a is MaskEdit)
				{
					((MaskEdit)this.a).PromptChar = this.a;
				}
			}
		}

		// Token: 0x060013FD RID: 5117 RVA: 0x0007D12C File Offset: 0x0007B32C
		internal void A()
		{
			MaskEdit maskEdit = this.a as MaskEdit;
			if (maskEdit != null)
			{
				((MaskEdit)this.a).c();
				return;
			}
			if (this.a != null)
			{
				this.a.SelectAll();
			}
		}

		// Token: 0x060013FE RID: 5118 RVA: 0x0007D16C File Offset: 0x0007B36C
		internal void a(int A_1, int A_2)
		{
			if (this.a is MaskEdit)
			{
				((MaskEdit)this.a).b(A_1, A_2);
				return;
			}
			if (this.a != null)
			{
				int start;
				int length;
				if (A_1 < A_2)
				{
					start = A_1;
					length = A_2 - A_1;
				}
				else
				{
					start = A_2;
					length = A_1 - A_2;
				}
				this.a.Select(start, length);
			}
		}

		// Token: 0x060013FF RID: 5119 RVA: 0x0007D1C0 File Offset: 0x0007B3C0
		public bool B()
		{
			return this.i;
		}

		// Token: 0x06001400 RID: 5120 RVA: 0x0007D1C8 File Offset: 0x0007B3C8
		public void i(bool A_1)
		{
			if (this.i != A_1)
			{
				this.i = A_1;
				if (this.a is MaskEdit)
				{
					((MaskEdit)this.a).IncludeLiterals = this.i;
				}
			}
		}

		// Token: 0x06001401 RID: 5121 RVA: 0x0007D1FD File Offset: 0x0007B3FD
		public int C()
		{
			if (this.a == null)
			{
				return 0;
			}
			return this.a.MaxLength;
		}

		// Token: 0x06001402 RID: 5122 RVA: 0x0007D214 File Offset: 0x0007B414
		public void a(int A_1)
		{
			if (this.a != null)
			{
				this.a.MaxLength = A_1;
			}
		}

		// Token: 0x06001403 RID: 5123 RVA: 0x0007D22A File Offset: 0x0007B42A
		public ControlStyle D()
		{
			return this.a;
		}

		// Token: 0x06001404 RID: 5124 RVA: 0x0007D232 File Offset: 0x0007B432
		public void a(ControlStyle A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				this.OnControlStyleChanged();
			}
		}

		// Token: 0x06001405 RID: 5125 RVA: 0x0007D24A File Offset: 0x0007B44A
		protected virtual void OnControlStyleChanged()
		{
		}

		// Token: 0x06001406 RID: 5126 RVA: 0x0007D24C File Offset: 0x0007B44C
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal void e(EventHandler A_1)
		{
			this.c = (EventHandler)Delegate.Combine(this.c, A_1);
		}

		// Token: 0x06001407 RID: 5127 RVA: 0x0007D265 File Offset: 0x0007B465
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal void f(EventHandler A_1)
		{
			this.c = (EventHandler)Delegate.Remove(this.c, A_1);
		}

		// Token: 0x06001408 RID: 5128 RVA: 0x0007D27E File Offset: 0x0007B47E
		protected virtual void OnDrop(EventArgs e)
		{
			if (this.c != null)
			{
				this.c(this, e);
			}
		}

		// Token: 0x06001409 RID: 5129 RVA: 0x0007D298 File Offset: 0x0007B498
		protected Rectangle E()
		{
			Rectangle clientRectangle = base.ClientRectangle;
			if (this.RightToLeft == RightToLeft.Yes)
			{
				clientRectangle.X -= this.a - base.ClientRectangle.Width;
			}
			else
			{
				clientRectangle.X--;
			}
			clientRectangle.Width = this.a;
			return clientRectangle;
		}

		// Token: 0x0600140A RID: 5130 RVA: 0x0007D2F7 File Offset: 0x0007B4F7
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal void a(JNSV A_1)
		{
			this.a = (JNSV)Delegate.Combine(this.a, A_1);
		}

		// Token: 0x0600140B RID: 5131 RVA: 0x0007D310 File Offset: 0x0007B510
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal void b(JNSV A_1)
		{
			this.a = (JNSV)Delegate.Remove(this.a, A_1);
		}

		// Token: 0x0600140C RID: 5132 RVA: 0x0007D329 File Offset: 0x0007B529
		protected virtual void OnDropDownHide(JNSU e)
		{
			if (this.a != null)
			{
				this.a(this, e);
			}
		}

		// Token: 0x0600140D RID: 5133 RVA: 0x0007D340 File Offset: 0x0007B540
		internal bool F()
		{
			return this.i();
		}

		// Token: 0x0600140E RID: 5134 RVA: 0x0007D348 File Offset: 0x0007B548
		internal bool b(int A_1)
		{
			return this.OnDoMouseWheel(A_1);
		}

		// Token: 0x0600140F RID: 5135 RVA: 0x0007D351 File Offset: 0x0007B551
		protected virtual bool OnDoMouseWheel(int delta)
		{
			return false;
		}

		// Token: 0x06001410 RID: 5136 RVA: 0x0007D354 File Offset: 0x0007B554
		private void f(object A_1, MouseEventArgs A_2)
		{
			if (this.d)
			{
				this.OnDoMouseWheel(A_2.Delta);
				return;
			}
			base.OnMouseWheel(A_2);
		}

		// Token: 0x06001411 RID: 5137 RVA: 0x0007D373 File Offset: 0x0007B573
		protected override void OnMouseWheel(MouseEventArgs e)
		{
			if (this.d)
			{
				this.OnDoMouseWheel(e.Delta);
				return;
			}
			base.OnMouseWheel(e);
		}

		// Token: 0x06001412 RID: 5138 RVA: 0x0007D392 File Offset: 0x0007B592
		internal char G()
		{
			return this.b;
		}

		// Token: 0x06001413 RID: 5139 RVA: 0x0007D39C File Offset: 0x0007B59C
		internal void c(char A_1)
		{
			if (this.b != A_1)
			{
				this.b = A_1;
				EditStyle a_ = this.a;
				this.a(EditStyle.None);
				this.a(a_);
			}
		}

		// Token: 0x06001414 RID: 5140 RVA: 0x0007D3CE File Offset: 0x0007B5CE
		[UIPermission(SecurityAction.Assert, Window = UIPermissionWindow.AllWindows)]
		protected override bool IsInputChar(char charCode)
		{
			return char.IsLetterOrDigit(charCode) || base.IsInputChar(charCode);
		}

		// Token: 0x06001415 RID: 5141 RVA: 0x0007D3E1 File Offset: 0x0007B5E1
		internal MaskEdit H()
		{
			if (this.a is MaskEdit)
			{
				return (MaskEdit)this.a;
			}
			return null;
		}

		// Token: 0x040006E6 RID: 1766
		internal int a;

		// Token: 0x040006E7 RID: 1767
		internal TextBox a;

		// Token: 0x040006E8 RID: 1768
		private ImageHorizontalAlignment a;

		// Token: 0x040006E9 RID: 1769
		private ImageVerticalAlignment a;

		// Token: 0x040006EA RID: 1770
		private JNSCC a;

		// Token: 0x040006EB RID: 1771
		private Point a;

		// Token: 0x040006EC RID: 1772
		private Rectangle a;

		// Token: 0x040006ED RID: 1773
		private bool a;

		// Token: 0x040006EE RID: 1774
		private bool b = true;

		// Token: 0x040006EF RID: 1775
		private bool c;

		// Token: 0x040006F0 RID: 1776
		private bool d;

		// Token: 0x040006F1 RID: 1777
		private EditStyle a = EditStyle.Combo;

		// Token: 0x040006F2 RID: 1778
		private bool e;

		// Token: 0x040006F3 RID: 1779
		private TextAlignment a;

		// Token: 0x040006F4 RID: 1780
		private CharacterCasing a;

		// Token: 0x040006F5 RID: 1781
		private EventHandler a;

		// Token: 0x040006F6 RID: 1782
		protected Image a;

		// Token: 0x040006F7 RID: 1783
		private EventHandler b;

		// Token: 0x040006F8 RID: 1784
		private bool f;

		// Token: 0x040006F9 RID: 1785
		private bool g = true;

		// Token: 0x040006FA RID: 1786
		private int b;

		// Token: 0x040006FB RID: 1787
		private int c;

		// Token: 0x040006FC RID: 1788
		private int d;

		// Token: 0x040006FD RID: 1789
		private int e;

		// Token: 0x040006FE RID: 1790
		private TextAlignment b;

		// Token: 0x040006FF RID: 1791
		private ImageList a;

		// Token: 0x04000700 RID: 1792
		private bool h;

		// Token: 0x04000701 RID: 1793
		private string a = global::a.a("");

		// Token: 0x04000702 RID: 1794
		private char a = '_';

		// Token: 0x04000703 RID: 1795
		private bool i = true;

		// Token: 0x04000704 RID: 1796
		private ControlStyle a;

		// Token: 0x04000705 RID: 1797
		private EventHandler c;

		// Token: 0x04000706 RID: 1798
		private JNSV a;

		// Token: 0x04000707 RID: 1799
		internal GridEXFormatStyle a;

		// Token: 0x04000708 RID: 1800
		private char b;
	}
}
