using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Security;
using System.Security.Permissions;
using System.Windows.Forms;
using Janus.Windows.UI;
using Janus.Windows.UI.Internal;

namespace Janus.Windows.EditControls
{
	// Token: 0x020000D5 RID: 213
	internal class JNSCN : JNSBC
	{
		// Token: 0x17000440 RID: 1088
		// (get) Token: 0x060018A0 RID: 6304 RVA: 0x0009E448 File Offset: 0x0009C648
		protected override CreateParams CreateParams
		{
			get
			{
				CreateParams createParams = base.CreateParams;
				createParams.Parent = IntPtr.Zero;
				createParams.Style = 1107296256;
				createParams.ExStyle = 136;
				return createParams;
			}
		}

		// Token: 0x060018A1 RID: 6305 RVA: 0x0009E480 File Offset: 0x0009C680
		[SecurityPermission(SecurityAction.LinkDemand, UnmanagedCode = true)]
		protected override void WndProc(ref Message msg)
		{
			if (msg.Msg == 31 || msg.Msg == 28)
			{
				this.c(true);
				base.WndProc(ref msg);
				return;
			}
			if (msg.Msg == 33)
			{
				msg.Result = (IntPtr)3;
				base.WndProc(ref msg);
				return;
			}
			base.WndProc(ref msg);
		}

		// Token: 0x060018A2 RID: 6306 RVA: 0x0009E4D5 File Offset: 0x0009C6D5
		protected override AccessibleObject CreateAccessibilityInstance()
		{
			return new JNSCO(this);
		}

		// Token: 0x060018A3 RID: 6307 RVA: 0x0009E4E0 File Offset: 0x0009C6E0
		protected override void OnMouseDown(MouseEventArgs e)
		{
			if (base.l().Contains(e.X, e.Y))
			{
				int num = this.a(e.Button, e.X, e.Y);
				if (num != -1 && this.a.Count > 0)
				{
					this.a(this.a[num]);
					this.f = e.Y;
				}
				base.OnMouseDown(e);
				return;
			}
			Point point = new Point(e.X, e.Y);
			UIPermission uipermission = new UIPermission(UIPermissionWindow.AllWindows);
			uipermission.Assert();
			Control control = null;
			try
			{
				control = base.GetChildAtPoint(point);
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
			if (control == base.p())
			{
				point = base.PointToScreen(point);
				point = control.PointToClient(point);
				((JNSAQ)control).a(e, point.X, point.Y);
				return;
			}
			base.OnMouseDown(e);
			this.c(true);
		}

		// Token: 0x060018A4 RID: 6308 RVA: 0x0009E5E0 File Offset: 0x0009C7E0
		internal JNSCN()
		{
			base.SetStyle(ControlStyles.UserPaint, true);
			base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
			base.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
			base.SetStyle(ControlStyles.Selectable, false);
			base.a(Janus.Windows.UI.BorderStyle.Flat);
			base.TabStop = false;
			base.p().MouseUp += this.a;
			this.RightToLeft = RightToLeft.Inherit;
		}

		// Token: 0x060018A5 RID: 6309 RVA: 0x0009E687 File Offset: 0x0009C887
		protected override void Dispose(bool disposing)
		{
			base.Dispose(disposing);
			this.a = null;
		}

		// Token: 0x060018A6 RID: 6310 RVA: 0x0009E697 File Offset: 0x0009C897
		private new void a(object A_1, MouseEventArgs A_2)
		{
			if (base.r())
			{
				JNSBD.a(this, true);
			}
		}

		// Token: 0x060018A7 RID: 6311 RVA: 0x0009E6A8 File Offset: 0x0009C8A8
		public new ImageList a()
		{
			return this.a;
		}

		// Token: 0x060018A8 RID: 6312 RVA: 0x0009E6B0 File Offset: 0x0009C8B0
		public new void a(ImageList A_1)
		{
			if (A_1 != this.a)
			{
				this.a = A_1;
			}
		}

		// Token: 0x060018A9 RID: 6313 RVA: 0x0009E6C2 File Offset: 0x0009C8C2
		public int b()
		{
			return this.a;
		}

		// Token: 0x060018AA RID: 6314 RVA: 0x0009E6CA File Offset: 0x0009C8CA
		public new void a(int A_1)
		{
			this.a = A_1;
		}

		// Token: 0x060018AB RID: 6315 RVA: 0x0009E6D3 File Offset: 0x0009C8D3
		public new int c()
		{
			return this.b;
		}

		// Token: 0x060018AC RID: 6316 RVA: 0x0009E6DB File Offset: 0x0009C8DB
		public void b(int A_1)
		{
			this.b = A_1;
		}

		// Token: 0x060018AD RID: 6317 RVA: 0x0009E6E4 File Offset: 0x0009C8E4
		public new UIComboBoxItemCollection d()
		{
			return this.a;
		}

		// Token: 0x060018AE RID: 6318 RVA: 0x0009E6EC File Offset: 0x0009C8EC
		public new void a(UIComboBoxItemCollection A_1)
		{
			if (A_1 != this.a)
			{
				this.a = A_1;
			}
		}

		// Token: 0x060018AF RID: 6319 RVA: 0x0009E700 File Offset: 0x0009C900
		public JNSBW e()
		{
			if (this.a == null)
			{
				if (this.a != null)
				{
					this.a = new JNSBW(!this.a.UseCompatibleTextRendering);
				}
				else
				{
					this.a = new JNSBW(true);
				}
				this.a.c(false);
				this.a.a(StringAlignment.Near);
				this.a.a(false);
				this.a.b(StringAlignment.Center);
				this.a.a(StringTrimming.EllipsisCharacter);
				this.a.a(this.RightToLeft);
			}
			return this.a;
		}

		// Token: 0x060018B0 RID: 6320 RVA: 0x0009E797 File Offset: 0x0009C997
		public new int f()
		{
			return this.c;
		}

		// Token: 0x060018B1 RID: 6321 RVA: 0x0009E79F File Offset: 0x0009C99F
		public void c(int A_1)
		{
			this.c = A_1;
		}

		// Token: 0x060018B2 RID: 6322 RVA: 0x0009E7A8 File Offset: 0x0009C9A8
		internal void d(int A_1)
		{
			if (this.a == null || this.a.Count == 0)
			{
				int num = base.FontHeight;
				if (this.a() != null && this.a().ImageSize.Height > num)
				{
					num = this.a().ImageSize.Height + 2;
				}
				base.Height = num + 2;
				base.b(false);
				return;
			}
			Graphics graphics = base.CreateGraphics();
			graphics.PageUnit = GraphicsUnit.Pixel;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			int num5 = this.Font.Height + 2;
			foreach (object obj in this.a)
			{
				UIComboBoxItem uicomboBoxItem = (UIComboBoxItem)obj;
				if (uicomboBoxItem.a)
				{
					num2 += 3;
				}
				else
				{
					num4++;
					int num6 = 2;
					int num7 = 2;
					Image image = uicomboBoxItem.a(this.a);
					if (image != null)
					{
						num6 += image.Width + 6;
						num7 += image.Height + 2;
					}
					if (uicomboBoxItem.Text.Length != 0)
					{
						num6 += (int)this.e().a(graphics, uicomboBoxItem.Text, this.Font, 0).Width + 1;
					}
					if (uicomboBoxItem.IndentLevel > 0)
					{
						num6 += uicomboBoxItem.IndentLevel * this.f();
					}
					if (num6 > num3)
					{
						num3 = num6;
					}
					if (num5 > num7)
					{
						num7 = num5;
					}
					if (num4 <= this.a)
					{
						num2 += num7;
					}
				}
			}
			num3 += 4;
			num2 += 4;
			if (this.d().Count > this.a)
			{
				num3 += SystemInformation.VerticalScrollBarWidth;
			}
			if (num3 < A_1)
			{
				num3 = A_1;
			}
			if (this.b > 0 && num3 > this.b)
			{
				num3 = this.b;
			}
			graphics.Dispose();
			graphics = null;
			base.Size = new Size(num3, num2);
			if (this.e > this.a.Count - this.a)
			{
				this.e = 0;
			}
			if (this.d().Count > this.a)
			{
				base.b(0, this.d().Count - 1, this.a, this.e);
				base.b(true);
				return;
			}
			this.e = 0;
			base.b(false);
		}

		// Token: 0x060018B3 RID: 6323 RVA: 0x0009EA14 File Offset: 0x0009CC14
		private new int a(MouseButtons A_1, int A_2, int A_3)
		{
			Rectangle rectangle = base.l();
			if (this.a == null || (!rectangle.Contains(A_2, A_3) && A_1 == MouseButtons.None))
			{
				return -1;
			}
			if (A_3 < rectangle.Top)
			{
				int num = this.e - 1;
				if (num < 0)
				{
					num = 0;
				}
				return num;
			}
			if (A_3 > rectangle.Bottom)
			{
				int num = this.d + 1;
				if (num > this.d().Count - 1)
				{
					num = this.d().Count - 1;
				}
				return num;
			}
			if (!base.IsHandleCreated)
			{
				return -1;
			}
			int num2 = this.Font.Height + 2;
			int num3 = rectangle.Top;
			for (int i = this.e; i < this.a.Count; i++)
			{
				UIComboBoxItem uicomboBoxItem = this.a[i];
				if (uicomboBoxItem.a)
				{
					if (A_3 >= num3 && A_3 < num3 + 3)
					{
						return -1;
					}
					num3 += 3;
				}
				else
				{
					int num4 = 2;
					Image image = uicomboBoxItem.a(this.a);
					if (image != null)
					{
						num4 += image.Height + 2;
					}
					if (num2 > num4)
					{
						num4 = num2;
					}
					if (A_3 >= num3 && A_3 < num3 + num4)
					{
						return i;
					}
					num3 += num4;
					if (num3 > rectangle.Bottom)
					{
						break;
					}
				}
			}
			return this.d;
		}

		// Token: 0x060018B4 RID: 6324 RVA: 0x0009EB4C File Offset: 0x0009CD4C
		protected override void OnMouseUp(MouseEventArgs e)
		{
			base.OnMouseUp(e);
			if (e.Button == MouseButtons.Left)
			{
				this.c(!base.l().Contains(e.X, e.Y));
			}
		}

		// Token: 0x060018B5 RID: 6325 RVA: 0x0009EB90 File Offset: 0x0009CD90
		internal new bool g()
		{
			return this.a;
		}

		// Token: 0x060018B6 RID: 6326 RVA: 0x0009EB98 File Offset: 0x0009CD98
		internal new void a(bool A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				base.Invalidate();
			}
		}

		// Token: 0x060018B7 RID: 6327 RVA: 0x0009EBB0 File Offset: 0x0009CDB0
		protected override void OnPaint(PaintEventArgs e)
		{
			this.a(e.Graphics, e.ClipRectangle);
			JNSG a_ = null;
			base.a(e.Graphics, a_);
			if (this.a != null)
			{
				this.a.c();
				this.a = null;
			}
		}

		// Token: 0x060018B8 RID: 6328 RVA: 0x0009EBF8 File Offset: 0x0009CDF8
		private new void a(Graphics A_1, Rectangle A_2)
		{
			UIFormatStyle uiformatStyle = new UIFormatStyle(this.m());
			if (uiformatStyle.a(base.l()) == null)
			{
				Brush brush = new SolidBrush(base.w());
				A_1.FillRectangle(brush, base.l());
				brush.Dispose();
			}
			else
			{
				JNSBD.a(A_1, uiformatStyle, A_2, base.l());
			}
			if (this.a != null && this.a.Count > 0)
			{
				Rectangle rectangle = base.l();
				int num = rectangle.Top;
				int num2 = this.Font.Height + 2;
				for (int i = this.e; i < this.a.Count; i++)
				{
					UIComboBoxItem uicomboBoxItem = this.a[i];
					int num3 = rectangle.Left;
					int num4 = uicomboBoxItem.IndentLevel * this.f();
					int num5 = rectangle.Right - 1;
					if (this.RightToLeft == RightToLeft.Yes)
					{
						num5 -= num4 + 1;
						num3++;
					}
					else
					{
						num3 += num4;
					}
					if (uicomboBoxItem.a)
					{
						Pen pen = new Pen(Color.Gray);
						if (this.a is UIFontPicker)
						{
							A_1.DrawLine(pen, num3, num, num5, num);
							A_1.DrawLine(pen, num3, num + 2, num5, num + 2);
						}
						else
						{
							A_1.DrawLine(pen, num3, num + 1, num5 - 1, num + 1);
						}
						pen.Dispose();
						num += 3;
					}
					else
					{
						this.d = i;
						int num6 = 2;
						Image image = uicomboBoxItem.a(this.a);
						if (image != null)
						{
							num6 += image.Size.Height + 2;
						}
						if (num6 < num2)
						{
							num6 = num2;
						}
						Rectangle a_ = new Rectangle(num3, num, rectangle.Width - num4 - 1, num6);
						if (this.a(A_1, uicomboBoxItem, a_, A_2, uiformatStyle))
						{
							num += num6;
						}
						if (num >= rectangle.Bottom)
						{
							break;
						}
					}
				}
			}
			uiformatStyle.b();
			this.h();
		}

		// Token: 0x060018B9 RID: 6329 RVA: 0x0009EDEE File Offset: 0x0009CFEE
		private new void h()
		{
			this.n().b();
			this.m().b();
		}

		// Token: 0x060018BA RID: 6330 RVA: 0x0009EE06 File Offset: 0x0009D006
		public new bool i()
		{
			return this.b;
		}

		// Token: 0x060018BB RID: 6331 RVA: 0x0009EE0E File Offset: 0x0009D00E
		public new void b(bool A_1)
		{
			this.b = A_1;
		}

		// Token: 0x060018BC RID: 6332 RVA: 0x0009EE18 File Offset: 0x0009D018
		private new Rectangle a(Graphics A_1, Rectangle A_2, Rectangle A_3, bool A_4, Color A_5, Color A_6, Color A_7, Color A_8)
		{
			A_2.Width--;
			int num = A_2.Height / 2;
			A_2 = new Rectangle(A_2.X, A_2.Y, A_2.Width, num);
			if (A_4)
			{
				A_2.Height += 2;
			}
			Rectangle rect = A_2;
			rect.Y--;
			rect.Height++;
			Brush brush = new LinearGradientBrush(rect, A_5, A_6, LinearGradientMode.Vertical);
			A_1.FillRectangle(brush, A_2);
			brush.Dispose();
			A_2 = Rectangle.FromLTRB(A_2.X, A_2.Y + num, A_2.Right, A_3.Bottom - 2);
			if (A_4)
			{
				A_2.Y += 2;
			}
			rect = A_2;
			rect.Y--;
			rect.Height++;
			brush = new LinearGradientBrush(rect, A_7, A_8, LinearGradientMode.Vertical);
			A_1.FillRectangle(brush, A_2);
			brush.Dispose();
			return A_2;
		}

		// Token: 0x060018BD RID: 6333 RVA: 0x0009EF20 File Offset: 0x0009D120
		private new static void a(Graphics A_0, Rectangle A_1, Color A_2, bool A_3)
		{
			Region clip = A_0.Clip;
			Region region = new Region(A_1);
			A_0.Clip = region;
			A_0.SmoothingMode = SmoothingMode.AntiAlias;
			GraphicsPath graphicsPath = new GraphicsPath();
			if (!A_3)
			{
				graphicsPath.AddEllipse(new Rectangle(A_1.X - A_1.Width / 8, A_1.Top + 1, A_1.Width + A_1.Width / 4, A_1.Height * 2 - 2));
			}
			else
			{
				graphicsPath.AddEllipse(new Rectangle(A_1.X - A_1.Width / 4, A_1.Top - 1, A_1.Width + A_1.Width / 2, A_1.Height * 2 + 2));
			}
			PathGradientBrush pathGradientBrush = new PathGradientBrush(graphicsPath);
			pathGradientBrush.CenterColor = A_2;
			if (A_3)
			{
				pathGradientBrush.SurroundColors = new Color[]
				{
					Color.FromArgb(8, A_2)
				};
			}
			else
			{
				pathGradientBrush.SurroundColors = new Color[]
				{
					Color.Transparent
				};
			}
			pathGradientBrush.CenterPoint = new Point(A_1.X + A_1.Width / 2, A_1.Y + A_1.Height);
			A_0.FillRectangle(pathGradientBrush, A_1);
			pathGradientBrush.Dispose();
			A_0.Clip = clip;
			region.Dispose();
		}

		// Token: 0x060018BE RID: 6334 RVA: 0x0009F07C File Offset: 0x0009D27C
		private void b(Graphics A_1, Rectangle A_2)
		{
			Color a_ = Color.FromArgb(255, 252, 217);
			Color a_2 = Color.FromArgb(255, 231, 141);
			Color a_3 = Color.FromArgb(255, 215, 72);
			Color a_4 = Color.FromArgb(255, 231, 147);
			Color a_5 = Color.FromArgb(90, 255, 255, 255);
			Color baseColor = Color.FromArgb(255, 255, 247);
			Color baseColor2 = Color.FromArgb(255, 243, 93);
			Color color = Color.FromArgb(222, 208, 156);
			Color color2 = Color.FromArgb(192, 167, 118);
			Color color3 = Color.FromArgb(223, 215, 188);
			SmoothingMode smoothingMode = A_1.SmoothingMode;
			Rectangle rectangle = A_2;
			rectangle.Inflate(-1, -1);
			rectangle = this.a(A_1, rectangle, A_2, false, a_, a_2, a_3, a_4);
			JNSCN.a(A_1, rectangle, a_5, false);
			Rectangle rect = Rectangle.Inflate(A_2, -1, -1);
			rect.Y--;
			rect.Height++;
			LinearGradientBrush linearGradientBrush = new LinearGradientBrush(rect, Color.FromArgb(255, baseColor), Color.FromArgb(255, baseColor2), LinearGradientMode.Vertical);
			Rectangle rect2 = Rectangle.Inflate(A_2, -1, -1);
			using (Pen pen = new Pen(linearGradientBrush))
			{
				rect2.Width--;
				rect2.Height--;
				A_1.DrawRectangle(pen, rect2);
			}
			linearGradientBrush.Dispose();
			LinearGradientBrush linearGradientBrush2 = new LinearGradientBrush(rect2, Color.FromArgb(32, Color.White), Color.FromArgb(192, Color.White), LinearGradientMode.Horizontal);
			Blend blend = new Blend(3);
			blend.Positions = new float[]
			{
				0f,
				0.5f,
				1f
			};
			Blend blend2 = blend;
			float[] array = new float[3];
			array[1] = 1f;
			blend2.Factors = array;
			linearGradientBrush2.Blend = blend;
			using (Pen pen2 = new Pen(linearGradientBrush2))
			{
				A_1.DrawLine(pen2, rect2.Right, rect2.Bottom, rect2.X, rect2.Bottom);
			}
			linearGradientBrush2.Dispose();
			int num = 67;
			if (A_2.Height + 1 > num)
			{
				num = A_2.Height + 1;
			}
			rect = new Rectangle(A_2.X, A_2.Top - 1, A_2.Width, num);
			LinearGradientBrush linearGradientBrush3 = new LinearGradientBrush(rect, color, color3, LinearGradientMode.Vertical);
			linearGradientBrush3.InterpolationColors = new ColorBlend(4)
			{
				Colors = new Color[]
				{
					color,
					color2,
					color2,
					color3
				},
				Positions = new float[]
				{
					0f,
					0.5f,
					0.63f,
					1f
				}
			};
			A_1.SmoothingMode = SmoothingMode.AntiAlias;
			using (Pen pen3 = new Pen(linearGradientBrush3))
			{
				GraphicsPath graphicsPath = new GraphicsPath();
				graphicsPath.AddLine(A_2.X + 1, A_2.Top, A_2.Right - 2, A_2.Top);
				graphicsPath.AddLine(A_2.Right - 2, A_2.Top, A_2.Right - 2, A_2.Top + 1);
				graphicsPath.AddLine(A_2.Right - 1, A_2.Top + 1, A_2.Right - 1, A_2.Bottom - 2);
				graphicsPath.AddLine(A_2.Right - 1, A_2.Bottom - 2, A_2.Right - 2, A_2.Bottom - 2);
				graphicsPath.AddLine(A_2.Right - 2, A_2.Bottom - 1, A_2.X + 1, A_2.Bottom - 1);
				graphicsPath.AddLine(A_2.X + 1, A_2.Bottom - 1, A_2.X + 1, A_2.Bottom - 2);
				graphicsPath.AddLine(A_2.X, A_2.Bottom - 2, A_2.X, A_2.Y + 1);
				graphicsPath.AddLine(A_2.X, A_2.Top + 1, A_2.X + 1, A_2.Top + 1);
				A_1.DrawPath(pen3, graphicsPath);
				graphicsPath.Dispose();
			}
			linearGradientBrush3.Dispose();
			A_1.SmoothingMode = smoothingMode;
		}

		// Token: 0x060018BF RID: 6335 RVA: 0x0009F578 File Offset: 0x0009D778
		private new bool a(Graphics A_1, UIComboBoxItem A_2, Rectangle A_3, Rectangle A_4, UIFormatStyle A_5)
		{
			UIFormatStyle uiformatStyle = A_5.a(A_2.FormatStyle);
			bool flag = false;
			Brush brush;
			if (A_2 == this.k())
			{
				if (base.g() == VisualStyle.Office2007)
				{
					this.b(A_1, A_3);
					brush = SystemBrushes.ControlText;
				}
				else
				{
					uiformatStyle = uiformatStyle.a(this.n());
					if (uiformatStyle.a(A_3) == null)
					{
						A_1.FillRectangle(SystemBrushes.Highlight, A_3);
					}
					else
					{
						JNSBD.a(A_1, uiformatStyle, A_4, A_3);
					}
					brush = uiformatStyle.a();
					if (brush == null)
					{
						brush = SystemBrushes.HighlightText;
					}
				}
			}
			else
			{
				JNSBD.a(A_1, uiformatStyle, A_4, A_3);
				brush = uiformatStyle.a();
				if (brush == null)
				{
					brush = new SolidBrush(this.ForeColor);
					flag = true;
				}
			}
			int left = A_3.Left;
			Image a_ = A_2.a(this.a);
			int a_2 = A_2.a(this.a);
			Font font = null;
			if (A_2.a == null || !this.b)
			{
				font = uiformatStyle.a(this.Font);
				JNSBD.a(A_1, brush, A_2.Text, a_, a_2, this.a, A_3, ImageHorizontalAlignment.BeforeText, ImageVerticalAlignment.Center, this.e(), font, true, Color.Empty);
			}
			else
			{
				if (!A_2.b)
				{
					if (!A_2.a.IsStyleAvailable(FontStyle.Regular))
					{
						if (!A_2.a.IsStyleAvailable(FontStyle.Bold))
						{
							if (A_2.a.IsStyleAvailable(FontStyle.Italic))
							{
								A_2.a = FontStyle.Italic;
							}
							else if (A_2.a.IsStyleAvailable(FontStyle.Strikeout))
							{
								A_2.a = FontStyle.Strikeout;
							}
							else
							{
								if (!A_2.a.IsStyleAvailable(FontStyle.Underline))
								{
									uiformatStyle.b();
									if (flag)
									{
										brush.Dispose();
										brush = null;
									}
									return false;
								}
								A_2.a = FontStyle.Underline;
							}
						}
						else
						{
							A_2.a = FontStyle.Bold;
						}
					}
					else
					{
						A_2.a = FontStyle.Regular;
					}
					A_2.b = true;
				}
				font = new Font(A_2.a, this.Font.Size, A_2.a);
				if ((int)font.GetHeight() > A_3.Height + 2)
				{
					font.Dispose();
					font = null;
					font = new Font(A_2.a, this.Font.Size - 2f, A_2.a);
				}
				else
				{
					this.e().b(StringAlignment.Center);
				}
				JNSBI.d d = new JNSBI.d();
				SecurityPermission securityPermission = new SecurityPermission(SecurityPermissionFlag.UnmanagedCode);
				securityPermission.Assert();
				try
				{
					font.ToLogFont(d);
				}
				finally
				{
					CodeAccessPermission.RevertAssert();
				}
				if (d.d == 2)
				{
					Font font2 = new Font(this.Font.FontFamily, this.Font.Size - 3f);
					int num = (int)this.e().a(A_1, A_2.Text, font2, 0).Width + 2;
					JNSBD.a(A_1, brush, A_2.Text, a_, a_2, this.a, A_3, ImageHorizontalAlignment.BeforeText, ImageVerticalAlignment.Center, this.e(), font2, true, Color.Empty);
					font2.Dispose();
					A_3.X += num;
					A_3.Width -= num;
					this.e().a(A_1, global::a.a("ᒪᓋᒬᓍᒮᓏᒰᓑᒲᓓ"), A_3, font, brush);
				}
				else
				{
					JNSBD.a(A_1, brush, A_2.Text, a_, a_2, this.a, A_3, ImageHorizontalAlignment.BeforeText, ImageVerticalAlignment.Center, this.e(), font, true, Color.Empty);
				}
				font.Dispose();
				font = null;
			}
			uiformatStyle.b();
			if (flag)
			{
				brush.Dispose();
				brush = null;
			}
			return true;
		}

		// Token: 0x060018C0 RID: 6336 RVA: 0x0009F8CC File Offset: 0x0009DACC
		internal new void a(Rectangle A_1, JNSZ A_2)
		{
			this.Cursor = Cursors.Arrow;
			this.a = A_2;
			base.Width = A_1.Width;
			base.Parent = (Control)this.a;
			this.d(A_1.Width);
			this.a = JNSBI.b(base.Handle, IntPtr.Zero);
			Point location = new Point(A_1.X, A_1.Bottom + 1);
			Rectangle virtualScreen = SystemInformation.VirtualScreen;
			if (location.X + base.Width > virtualScreen.Right)
			{
				location.X = virtualScreen.Right - base.Width;
			}
			if (location.X < virtualScreen.Left)
			{
				location.X = SystemInformation.VirtualScreen.Left;
			}
			if (location.Y + base.Height > virtualScreen.Bottom)
			{
				if (A_1.Y > virtualScreen.Bottom - A_1.Bottom)
				{
					location.Y = A_1.Y - base.Height;
					if (location.Y < SystemInformation.VirtualScreen.Top)
					{
						location.Y = SystemInformation.VirtualScreen.Top;
						base.Height = A_1.Y;
					}
				}
				else
				{
					base.Height = virtualScreen.Bottom - A_1.Bottom;
				}
			}
			base.Location = location;
			if (this.k() != null)
			{
				this.e(this.k().b);
			}
			base.d(true);
			base.Show();
			base.p().q();
		}

		// Token: 0x060018C1 RID: 6337 RVA: 0x0009FA64 File Offset: 0x0009DC64
		internal new void c(bool A_1)
		{
			if (!base.r())
			{
				return;
			}
			JNSBD.a(this, false);
			base.d(false);
			JNSBI.a(base.Handle, 0);
			JNSBI.b(base.Handle, this.a);
			this.a = IntPtr.Zero;
			if (!A_1 && this.k() != null)
			{
				try
				{
					base.AccessibilityNotifyClients(AccessibleEvents.Focus, this.k().b);
				}
				catch
				{
				}
			}
			if (this.a != null)
			{
				this.a.OnDropListHide(A_1);
				this.a = null;
			}
		}

		// Token: 0x060018C2 RID: 6338 RVA: 0x0009FB04 File Offset: 0x0009DD04
		protected int j()
		{
			return this.e;
		}

		// Token: 0x060018C3 RID: 6339 RVA: 0x0009FB0C File Offset: 0x0009DD0C
		protected void e(int A_1)
		{
			if (this.a == null)
			{
				A_1 = 0;
			}
			else if (A_1 > this.a.Count - this.a)
			{
				A_1 = this.a.Count - this.a;
			}
			if (A_1 < 0)
			{
				A_1 = 0;
			}
			if (A_1 != this.e)
			{
				this.e = A_1;
				base.p().d(this.e);
				base.Invalidate();
			}
		}

		// Token: 0x060018C4 RID: 6340 RVA: 0x0009FB80 File Offset: 0x0009DD80
		protected internal override void OnScrollBarScroll(int scrollCode)
		{
			switch (scrollCode)
			{
			case 0:
				this.e(base.p().j());
				return;
			case 1:
				this.e(base.p().j());
				return;
			default:
				return;
			}
		}

		// Token: 0x060018C5 RID: 6341 RVA: 0x0009FBC4 File Offset: 0x0009DDC4
		protected override void OnMouseMove(MouseEventArgs e)
		{
			base.OnMouseMove(e);
			if (e.Y != this.f)
			{
				int num = this.a(e.Button, e.X, e.Y);
				if (num != -1 && this.a.Count > 0)
				{
					this.a(this.a[num]);
					this.f = e.Y;
				}
			}
			if (base.p() != null)
			{
				base.p().a(base.p().Bounds.Contains(e.X, e.Y));
			}
		}

		// Token: 0x060018C6 RID: 6342 RVA: 0x0009FC61 File Offset: 0x0009DE61
		public new UIComboBoxItem k()
		{
			return this.a;
		}

		// Token: 0x060018C7 RID: 6343 RVA: 0x0009FC6C File Offset: 0x0009DE6C
		public new void a(UIComboBoxItem A_1)
		{
			if (A_1 != this.a)
			{
				this.a = A_1;
				if (this.a != null)
				{
					int num = this.d().IndexOf(this.a);
					if (num < this.e)
					{
						this.e(num);
					}
					else if (num > this.d)
					{
						this.e(num - 7);
					}
					if (base.r())
					{
						try
						{
							base.AccessibilityNotifyClients(AccessibleEvents.Focus, num);
						}
						catch
						{
						}
					}
				}
				base.Invalidate();
			}
		}

		// Token: 0x060018C8 RID: 6344 RVA: 0x0009FCF8 File Offset: 0x0009DEF8
		internal new void l()
		{
			int num = this.d().IndexOf(this.a);
			if (num < this.e)
			{
				this.e(num);
				return;
			}
			int num2 = num;
			if (num2 + this.a >= this.d().Count)
			{
				num2 = this.d().Count - this.a;
			}
			this.e(num2);
		}

		// Token: 0x060018C9 RID: 6345 RVA: 0x0009FD5C File Offset: 0x0009DF5C
		private void f(int A_1)
		{
			if (this.a == null)
			{
				return;
			}
			if (A_1 < 0)
			{
				A_1 = 0;
			}
			if (A_1 > this.a.Count - 1)
			{
				A_1 = this.a.Count - 1;
			}
			if (A_1 != -1 && this.a.Count > 0)
			{
				this.a(this.a[A_1]);
			}
		}

		// Token: 0x060018CA RID: 6346 RVA: 0x0009FDBC File Offset: 0x0009DFBC
		internal virtual bool DropedProcessDialogKey(Keys keyData)
		{
			if (keyData <= Keys.Down)
			{
				if (keyData != Keys.Return)
				{
					switch (keyData)
					{
					case Keys.Escape:
						if (base.r())
						{
							this.c(true);
							return true;
						}
						return true;
					case Keys.IMEConvert:
					case Keys.IMENonconvert:
					case Keys.IMEAccept:
					case Keys.IMEModeChange:
					case Keys.Space:
						return false;
					case Keys.Prior:
					{
						int a_;
						if (this.a == null)
						{
							a_ = 0;
						}
						else
						{
							a_ = this.a.IndexOf(this.a) - 7;
						}
						this.f(a_);
						return true;
					}
					case Keys.Next:
					{
						int a_;
						if (this.a == null)
						{
							a_ = 0;
						}
						else
						{
							a_ = this.a.IndexOf(this.a) + 7;
						}
						this.f(a_);
						return true;
					}
					case Keys.End:
						if (this.a != null)
						{
							this.f(this.a.Count);
							return true;
						}
						return true;
					case Keys.Home:
						this.f(0);
						return true;
					case Keys.Left:
					case Keys.Right:
						return true;
					case Keys.Up:
					{
						int a_ = this.a.IndexOf(this.a) - 1;
						this.f(a_);
						return true;
					}
					case Keys.Down:
					{
						int a_ = this.a.IndexOf(this.a) + 1;
						this.f(a_);
						return true;
					}
					default:
						return false;
					}
				}
			}
			else if (keyData != Keys.F4 && keyData != (Keys.RButton | Keys.MButton | Keys.Space | Keys.Alt))
			{
				return false;
			}
			if (base.r())
			{
				this.c(false);
				return true;
			}
			return true;
		}

		// Token: 0x060018CB RID: 6347 RVA: 0x0009FF11 File Offset: 0x0009E111
		internal new UIFormatStyle m()
		{
			if (this.a == null)
			{
				this.a = new UIFormatStyle();
				this.a.BackColor = SystemColors.Window;
				this.m().ForeColor = SystemColors.ControlText;
			}
			return this.a;
		}

		// Token: 0x060018CC RID: 6348 RVA: 0x0009FF4C File Offset: 0x0009E14C
		internal new void a(UIFormatStyle A_1)
		{
			this.a = A_1;
		}

		// Token: 0x060018CD RID: 6349 RVA: 0x0009FF55 File Offset: 0x0009E155
		internal new UIFormatStyle n()
		{
			if (this.b == null)
			{
				this.b = new UIFormatStyle();
				this.b.BackColor = SystemColors.Highlight;
				this.b.ForeColor = SystemColors.HighlightText;
			}
			return this.b;
		}

		// Token: 0x060018CE RID: 6350 RVA: 0x0009FF90 File Offset: 0x0009E190
		internal void b(UIFormatStyle A_1)
		{
			this.b = A_1;
		}

		// Token: 0x040009B9 RID: 2489
		private new ImageList a;

		// Token: 0x040009BA RID: 2490
		private new int a = 8;

		// Token: 0x040009BB RID: 2491
		private new int b = -1;

		// Token: 0x040009BC RID: 2492
		private new UIComboBoxItemCollection a;

		// Token: 0x040009BD RID: 2493
		private new JNSBW a;

		// Token: 0x040009BE RID: 2494
		private int c;

		// Token: 0x040009BF RID: 2495
		private int d = -1;

		// Token: 0x040009C0 RID: 2496
		private new bool a = true;

		// Token: 0x040009C1 RID: 2497
		private new bool b;

		// Token: 0x040009C2 RID: 2498
		internal new DropDownAnimation a = DropDownAnimation.System;

		// Token: 0x040009C3 RID: 2499
		protected new JNSZ a;

		// Token: 0x040009C4 RID: 2500
		private new IntPtr a = IntPtr.Zero;

		// Token: 0x040009C5 RID: 2501
		internal bool c = true;

		// Token: 0x040009C6 RID: 2502
		private int e;

		// Token: 0x040009C7 RID: 2503
		private int f = -1;

		// Token: 0x040009C8 RID: 2504
		private new UIComboBoxItem a;

		// Token: 0x040009C9 RID: 2505
		private new UIFormatStyle a;

		// Token: 0x040009CA RID: 2506
		private new UIFormatStyle b;
	}
}
