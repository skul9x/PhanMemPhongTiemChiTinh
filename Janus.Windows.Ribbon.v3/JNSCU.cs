using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Janus.Windows.Ribbon
{
	// Token: 0x020000A0 RID: 160
	internal partial class JNSCU : JNSAM
	{
		// Token: 0x06000DA4 RID: 3492 RVA: 0x00059F01 File Offset: 0x00058101
		public JNSCU(JNSAG owner, CommandCollection commands, JNSD item, RibbonGroup group) : base(owner, commands, item, null)
		{
			this.a = group;
		}

		// Token: 0x06000DA5 RID: 3493 RVA: 0x00059F18 File Offset: 0x00058118
		public override void ComputeMenuBounds(Graphics g)
		{
			this.a = new ArrayList();
			JNSF textRenderer = new JNSF(!this.a.UseCompatibleTextRendering);
			int num = 6;
			int num2 = 0;
			this.a = new JNSCE(this.a, base.a(), this);
			this.a.CalculateFullItemWidth(g, textRenderer, this.Font);
			this.a.Add(this.a);
			num += this.a.a;
			int num3 = base.a().w();
			int num4 = this.Font.Height;
			if (num4 < 14)
			{
				num4 = 14;
			}
			int num5 = num3 * base.a().ItemRows + 1 + num4 + 11;
			num2 += num5 - 2;
			Size size = new Size(num, num2);
			Point location = base.a(size);
			base.Bounds = new Rectangle(location, size);
			this.ComputeLayout(g, textRenderer);
		}

		// Token: 0x06000DA6 RID: 3494 RVA: 0x0005A000 File Offset: 0x00058200
		public override void ComputeLayout(Graphics g, JNSF textRenderer)
		{
			this.a = base.ClientRectangle;
			this.a.Inflate(-3, -3);
			int width = this.a.Width;
			int height = this.a.Height;
			this.a.ComputeLayout(g, textRenderer, this.a.Left, this.a.Top, width, this.a.Height);
			Rectangle clientRectangle = base.ClientRectangle;
			GraphicsPath graphicsPath = new GraphicsPath();
			graphicsPath.AddArc(clientRectangle.X, clientRectangle.Y, 6, 6, -180f, 90f);
			graphicsPath.AddLine(clientRectangle.X + 2, clientRectangle.Y, clientRectangle.Right - 2, clientRectangle.Y);
			graphicsPath.AddArc(clientRectangle.Right - 6, clientRectangle.Y, 6, 6, -90f, 90f);
			graphicsPath.AddLine(clientRectangle.Right, clientRectangle.Y + 2, clientRectangle.Right, clientRectangle.Bottom - 3);
			graphicsPath.AddArc(clientRectangle.Right - 6, clientRectangle.Bottom - 7, 6, 6, 0f, 90f);
			graphicsPath.AddLine(clientRectangle.Right - 2, clientRectangle.Bottom - 1, clientRectangle.X + 2, clientRectangle.Bottom - 1);
			graphicsPath.AddArc(clientRectangle.X, clientRectangle.Bottom - 7, 6, 6, 90f, 90f);
			graphicsPath.AddLine(clientRectangle.X, clientRectangle.Bottom - 3, clientRectangle.X, clientRectangle.Y + 2);
			base.Region = new Region(graphicsPath);
		}

		// Token: 0x06000DA7 RID: 3495 RVA: 0x0005A1AC File Offset: 0x000583AC
		public override void DropCommand(DropDownCommand cmd)
		{
			if (cmd.j() is DropDownCommand && cmd.j() != base.d())
			{
				this.DropCommand(cmd.j() as DropDownCommand);
				if (base.i() != null)
				{
					base.i().DropCommand(cmd);
				}
				return;
			}
			if (this.a != null)
			{
				foreach (JNSD jnsd in this.a.a)
				{
					if (jnsd.a() == cmd && jnsd.HasChildren)
					{
						this.ShowChildMenu(jnsd, true);
					}
				}
			}
		}

		// Token: 0x06000DA8 RID: 3496 RVA: 0x0005A25C File Offset: 0x0005845C
		internal override IList<JNSCY> GetKeyTips(Graphics g, JNSF textRenderer)
		{
			if (base.i() != null)
			{
				return base.i().GetKeyTips(g, textRenderer);
			}
			IList<JNSCY> list = new List<JNSCY>();
			if (base.a() != null && this.a != null)
			{
				base.a().a(this.a.a());
				foreach (JNSD jnsd in this.a.a)
				{
					if (jnsd.a() is JNSA)
					{
						JNSA jnsa = (JNSA)jnsd.a();
						if (jnsa.HasKeyTip)
						{
							Point keyTipLocation = jnsd.GetKeyTipLocation(g, textRenderer, this.Font, jnsa.KeyTip);
							if (keyTipLocation.Y <= base.ClientRectangle.Bottom && keyTipLocation.Y >= base.ClientRectangle.Top)
							{
								JNSG jnsg = new JNSG(this.Font, this.a.UseCompatibleTextRendering, jnsa.KeyTip, base.a().a);
								jnsg.b(true);
								jnsg.d = jnsd.a().IsEnabled;
								jnsg.a(this.a.ParentControl, base.PointToScreen(keyTipLocation));
								JNSCY item = new JNSCY(jnsa.KeyTip, jnsd.a(), jnsd, jnsg, jnsg.d);
								list.Add(item);
							}
						}
					}
				}
			}
			return list;
		}

		// Token: 0x06000DA9 RID: 3497 RVA: 0x0005A3F4 File Offset: 0x000585F4
		protected override void OnMouseDown(MouseEventArgs e)
		{
			if (base.a() != null)
			{
				base.a().a(false);
			}
			if (this.a != null)
			{
				this.a.OnMouseDown(e);
			}
		}

		// Token: 0x06000DAA RID: 3498 RVA: 0x0005A41E File Offset: 0x0005861E
		protected override void OnMouseUp(MouseEventArgs e)
		{
			if (this.a != null)
			{
				this.a.OnMouseUp(e);
			}
		}

		// Token: 0x06000DAB RID: 3499 RVA: 0x0005A434 File Offset: 0x00058634
		protected override void OnMouseMove(MouseEventArgs e)
		{
			if (this.a != null)
			{
				this.a.OnMouseMove(e);
			}
		}

		// Token: 0x06000DAC RID: 3500 RVA: 0x0005A44C File Offset: 0x0005864C
		protected override void OnResize(EventArgs e)
		{
			if (this.a != null)
			{
				this.a.b(new Rectangle(base.Location, new Size(base.Bounds.Width + 4, base.Bounds.Height + 3)));
			}
			base.OnResize(e);
		}

		// Token: 0x06000DAD RID: 3501 RVA: 0x0005A4A4 File Offset: 0x000586A4
		protected override void OnPaint(PaintEventArgs e)
		{
			if (base.ClientRectangle.Width == 0 || base.ClientRectangle.Height == 0)
			{
				return;
			}
			using (Brush brush = new LinearGradientBrush(base.ClientRectangle, this.a.ColorScheme.x, this.a.ColorScheme.w, LinearGradientMode.Vertical))
			{
				e.Graphics.FillRegion(brush, base.Region);
			}
			this.a(e.Graphics, base.ClientRectangle, this.a.ColorScheme);
			if (this.a != null)
			{
				JNSF textRenderer = new JNSF(!this.a.UseCompatibleTextRendering);
				if (this.a)
				{
					this.ComputeLayout(e.Graphics, textRenderer);
				}
				if (this.a != null)
				{
					this.a.Paint(e.Graphics, textRenderer, this.a.ColorScheme, this.a.Font, base.a().ForeColorLight, e.ClipRectangle);
				}
			}
		}

		// Token: 0x06000DAE RID: 3502 RVA: 0x0005A5BC File Offset: 0x000587BC
		private new void a(Graphics A_1, Rectangle A_2, JNSDG A_3)
		{
			Rectangle a_ = A_2;
			a_.Inflate(-1, -1);
			a_.Height--;
			this.b(A_1, a_, A_3);
			Color b = A_3.B;
			Color e = A_3.E;
			Color f = A_3.F;
			Rectangle rect = A_2;
			A_2.Height++;
			LinearGradientBrush brush = new LinearGradientBrush(rect, b, f, LinearGradientMode.Vertical);
			new Pen(brush);
			LinearGradientBrush brush2 = new LinearGradientBrush(A_2, Color.FromArgb(10, e), Color.FromArgb(255, e), LinearGradientMode.Vertical);
			Pen pen = new Pen(brush2);
			SmoothingMode smoothingMode = A_1.SmoothingMode;
			A_1.SmoothingMode = SmoothingMode.AntiAlias;
			GraphicsPath graphicsPath = new GraphicsPath();
			graphicsPath.AddArc(A_2.X, A_2.Y, 6, 6, -180f, 90f);
			graphicsPath.AddLine(A_2.X + 2, A_2.Y, A_2.Right - 3, A_2.Y);
			graphicsPath.AddArc(A_2.Right - 7, A_2.Y, 6, 6, -90f, 90f);
			graphicsPath.AddLine(A_2.Right - 1, A_2.Y + 2, A_2.Right - 1, A_2.Bottom - 3);
			graphicsPath.AddArc(A_2.Right - 7, A_2.Bottom - 7, 6, 6, 0f, 90f);
			graphicsPath.AddLine(A_2.Right - 3, A_2.Bottom - 1, A_2.X + 2, A_2.Bottom - 1);
			graphicsPath.AddArc(A_2.X, A_2.Bottom - 7, 6, 6, 90f, 90f);
			graphicsPath.AddLine(A_2.X, A_2.Bottom - 3, A_2.X, A_2.Y + 2);
			A_1.DrawLine(pen, a_.X + 2, a_.Y, a_.Right - 3, a_.Y);
			A_1.DrawLine(pen, a_.Right - 1, a_.Y + 2, a_.Right - 1, a_.Bottom - 3);
			A_1.DrawLine(pen, a_.Right - 3, a_.Bottom - 1, a_.X + 2, a_.Bottom - 1);
			A_1.DrawLine(pen, a_.X, a_.Bottom - 3, a_.X, a_.Y + 2);
			A_1.DrawArc(pen, a_.X, a_.Y, 4, 4, -180, 90);
			A_1.DrawArc(pen, a_.Right - 5, a_.Y, 4, 4, -90, 90);
			A_1.DrawArc(pen, a_.Right - 5, a_.Bottom - 5, 4, 4, 90, -90);
			A_1.DrawArc(pen, a_.X, a_.Bottom - 5, 4, 4, 180, -90);
			A_1.SmoothingMode = smoothingMode;
		}

		// Token: 0x06000DAF RID: 3503 RVA: 0x0005A8C0 File Offset: 0x00058AC0
		private new void b(Graphics A_1, Rectangle A_2, JNSDG A_3)
		{
			if (A_2.Width <= 0 || A_2.Height <= 0)
			{
				return;
			}
			int num = (int)((float)A_2.Height * 0.2f);
			Rectangle rect = new Rectangle(A_2.X, A_2.Y, A_2.Width, num);
			LinearGradientBrush linearGradientBrush = new LinearGradientBrush(rect, A_3.G, A_3.H, LinearGradientMode.Vertical);
			A_1.FillRectangle(linearGradientBrush, rect);
			linearGradientBrush.Dispose();
			Rectangle rect2 = new Rectangle(A_2.X, A_2.Y + num, A_2.Width, A_2.Height - num);
			rect2.Y--;
			linearGradientBrush = new LinearGradientBrush(rect2, A_3.I, A_3.J, LinearGradientMode.Vertical);
			rect2.Y++;
			linearGradientBrush.Blend = new Blend(3)
			{
				Positions = new float[]
				{
					0f,
					0.5f,
					1f
				},
				Factors = new float[]
				{
					0f,
					0.3f,
					1f
				}
			};
			A_1.FillRectangle(linearGradientBrush, rect2);
			linearGradientBrush.Dispose();
		}

		// Token: 0x06000DB1 RID: 3505 RVA: 0x0005AA2B File Offset: 0x00058C2B
		private new void a()
		{
			this.a = new Container();
		}

		// Token: 0x040006F7 RID: 1783
		private new RibbonGroup a;

		// Token: 0x040006F8 RID: 1784
		private new JNSCE a;
	}
}
