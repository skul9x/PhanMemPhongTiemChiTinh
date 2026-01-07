using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Janus.Windows.Ribbon
{
	// Token: 0x020000A1 RID: 161
	internal partial class JNSCC : JNSAM
	{
		// Token: 0x06000DB2 RID: 3506 RVA: 0x0005AA38 File Offset: 0x00058C38
		public JNSCC(Ribbon ribbon, JNSAG owner, ArrayList layoutItems, JNSD item) : base(owner, null, item, null)
		{
			this.a = ribbon;
			this.a = layoutItems;
			foreach (object obj in this.a)
			{
				JNSD jnsd = (JNSD)obj;
				jnsd.a(this);
			}
			this.a = item.a.Height;
		}

		// Token: 0x1700025D RID: 605
		// (get) Token: 0x06000DB3 RID: 3507 RVA: 0x0005AABC File Offset: 0x00058CBC
		// (set) Token: 0x06000DB4 RID: 3508 RVA: 0x0005AAC4 File Offset: 0x00058CC4
		internal override JNSD FocusItem
		{
			get
			{
				return this.b;
			}
			set
			{
				if (this.b != value)
				{
					if (this.b != null)
					{
						if (value == null && base.i() != null && this.b == base.i().a)
						{
							return;
						}
						this.b.Hot = false;
						if (this.b.a() is JNSP)
						{
							((JNSP)this.b.a()).InvokeMouseLeave();
						}
					}
					if (value != null)
					{
						if (value.a() is JNSP)
						{
							((JNSP)value.a()).InvokeMouseEnter();
						}
						if (!value.Focusable)
						{
							value = null;
						}
					}
					this.b = value;
					if (this.b != null)
					{
						if (this.a is JNSAM)
						{
							((JNSAM)this.a).FocusItem = null;
						}
						if (this.b != base.h())
						{
							if (base.i() != null && base.i().a == this.b)
							{
								base.a(this.b);
							}
							else
							{
								base.a(null);
							}
						}
						this.b.Hot = true;
					}
					base.Invalidate();
				}
			}
		}

		// Token: 0x06000DB5 RID: 3509 RVA: 0x0005ABE0 File Offset: 0x00058DE0
		public override void ComputeMenuBounds(Graphics g)
		{
			JNSF textRenderer = new JNSF(!this.a.UseCompatibleTextRendering);
			int num = 4;
			int num2 = 4;
			foreach (object obj in this.a)
			{
				JNSD jnsd = (JNSD)obj;
				jnsd.CalculateFullItemWidth(g, textRenderer, this.a.Font);
				num += jnsd.a;
			}
			num2 += this.a;
			Size size = new Size(num, num2);
			Point location = base.a(size);
			base.Bounds = new Rectangle(location, size);
			this.ComputeLayout(g, textRenderer);
		}

		// Token: 0x06000DB6 RID: 3510 RVA: 0x0005ACA0 File Offset: 0x00058EA0
		public override void ComputeLayout(Graphics g, JNSF textRenderer)
		{
			this.a = base.ClientRectangle;
			this.a.Inflate(-3, -3);
			int width = this.a.Width;
			int height = this.a.Height;
			int num = 2;
			int top = 2;
			foreach (object obj in this.a)
			{
				JNSD jnsd = (JNSD)obj;
				jnsd.ComputeLayout(g, null, num, top, jnsd.a, this.a);
				num += jnsd.a.Width;
			}
			if (this.FocusItem == null && this.c && this.a.Count > 0)
			{
				this.FocusItem = (JNSD)this.a[0];
				this.c = false;
			}
			Rectangle clientRectangle = base.ClientRectangle;
			GraphicsPath graphicsPath = new GraphicsPath();
			graphicsPath.AddArc(clientRectangle.X, clientRectangle.Y, 4, 4, -180f, 90f);
			graphicsPath.AddLine(clientRectangle.X + 2, clientRectangle.Y, clientRectangle.Right - 3, clientRectangle.Y);
			graphicsPath.AddArc(clientRectangle.Right - 5, clientRectangle.Y, 4, 4, -90f, 90f);
			graphicsPath.AddLine(clientRectangle.Right - 1, clientRectangle.Y + 2, clientRectangle.Right - 1, clientRectangle.Bottom - 3);
			graphicsPath.AddArc(clientRectangle.Right - 5, clientRectangle.Bottom - 5, 4, 4, 0f, 90f);
			graphicsPath.AddLine(clientRectangle.Right - 3, clientRectangle.Bottom - 1, clientRectangle.X + 2, clientRectangle.Bottom - 1);
			graphicsPath.AddArc(clientRectangle.X, clientRectangle.Bottom - 5, 4, 4, 90f, 90f);
			graphicsPath.AddLine(clientRectangle.X, clientRectangle.Bottom - 3, clientRectangle.X, clientRectangle.Y + 2);
			base.Region = new Region(graphicsPath);
		}

		// Token: 0x06000DB7 RID: 3511 RVA: 0x0005AEDC File Offset: 0x000590DC
		protected override void OnMouseMove(MouseEventArgs e)
		{
			JNSD jnsd = base.a(e.X, e.Y);
			if (this.m)
			{
				if (jnsd is JNSBN)
				{
					jnsd.OnMouseMove(e);
				}
				base.e(jnsd);
				return;
			}
			if (jnsd != null)
			{
				jnsd.OnMouseMove(e);
			}
			if (jnsd != this.FocusItem)
			{
				this.FocusItem = jnsd;
			}
		}

		// Token: 0x06000DB8 RID: 3512 RVA: 0x0005AF38 File Offset: 0x00059138
		protected override void OnMouseDown(MouseEventArgs e)
		{
			JNSD jnsd = base.a(e.X, e.Y);
			this.a.MouseDownItem = jnsd;
			if (jnsd != null && e.Button == MouseButtons.Left)
			{
				jnsd.Pushed = true;
			}
			if (jnsd != null)
			{
				jnsd.OnMouseDown(e);
			}
		}

		// Token: 0x06000DB9 RID: 3513 RVA: 0x0005AF88 File Offset: 0x00059188
		protected override void OnMouseUp(MouseEventArgs e)
		{
			JNSD jnsd = base.a(e.X, e.Y);
			if (jnsd != null)
			{
				jnsd.OnMouseUp(e);
			}
		}

		// Token: 0x06000DBA RID: 3514 RVA: 0x0005AFB4 File Offset: 0x000591B4
		protected override void OnPaint(PaintEventArgs e)
		{
			this.a(e.Graphics, this.a.a);
			if (this.a != null && this.a.Count > 0)
			{
				JNSF textRenderer = new JNSF(!this.a.UseCompatibleTextRendering);
				if (this.b)
				{
					this.ComputeMenuBounds(e.Graphics);
				}
				if (this.a)
				{
					this.ComputeLayout(e.Graphics, textRenderer);
				}
				Color foreColor = this.ForeColor;
				if (base.a() != null)
				{
					foreColor = base.a().ForeColorDark;
				}
				foreach (object obj in this.a)
				{
					JNSD jnsd = (JNSD)obj;
					jnsd.Paint(e.Graphics, textRenderer, this.a.ColorScheme, this.Font, foreColor, e.ClipRectangle);
				}
			}
		}

		// Token: 0x06000DBB RID: 3515 RVA: 0x0005B0BC File Offset: 0x000592BC
		private new void a(Graphics A_1, JNSDG A_2)
		{
			SmoothingMode smoothingMode = A_1.SmoothingMode;
			A_1.SmoothingMode = SmoothingMode.AntiAlias;
			Color ah = A_2.ah;
			Pen pen = new Pen(ah);
			Rectangle clientRectangle = base.ClientRectangle;
			clientRectangle.Height--;
			clientRectangle.Width--;
			GraphicsPath graphicsPath = new GraphicsPath();
			graphicsPath.AddArc(clientRectangle.X, clientRectangle.Y, 4, 4, -180f, 90f);
			graphicsPath.AddLine(clientRectangle.X + 2, clientRectangle.Y, clientRectangle.Right - 3, clientRectangle.Y);
			graphicsPath.AddArc(clientRectangle.Right - 5, clientRectangle.Y, 4, 4, -90f, 90f);
			graphicsPath.AddLine(clientRectangle.Right - 1, clientRectangle.Y + 2, clientRectangle.Right - 1, clientRectangle.Bottom - 3);
			graphicsPath.AddArc(clientRectangle.Right - 5, clientRectangle.Bottom - 5, 4, 4, 0f, 90f);
			graphicsPath.AddLine(clientRectangle.Right - 3, clientRectangle.Bottom - 1, clientRectangle.X + 2, clientRectangle.Bottom - 1);
			graphicsPath.AddArc(clientRectangle.X, clientRectangle.Bottom - 5, 4, 4, 90f, 90f);
			graphicsPath.AddLine(clientRectangle.X, clientRectangle.Bottom - 3, clientRectangle.X, clientRectangle.Y + 2);
			using (Brush brush = new SolidBrush(A_2.x))
			{
				A_1.FillPath(brush, graphicsPath);
			}
			A_1.DrawPath(pen, graphicsPath);
			pen.Dispose();
			A_1.SmoothingMode = smoothingMode;
		}

		// Token: 0x06000DBC RID: 3516 RVA: 0x0005B28C File Offset: 0x0005948C
		internal override IList<JNSCY> GetKeyTips(Graphics g, JNSF textRenderer)
		{
			if (base.i() != null)
			{
				return base.i().GetKeyTips(g, textRenderer);
			}
			IList<JNSCY> list = new List<JNSCY>();
			int num = 1;
			string text = global::a.a("");
			bool flag = false;
			string text2 = global::a.a("ᒪᒫᒬᒭᒮᒯᒰᒱᒲᒳᒴᒵᒶᒷᒸᒹᒺᒻᒼᒽᒾᒿᓀᓁᓂᓃ");
			foreach (JNSD jnsd in this.a.a.a)
			{
				if (this.a.Contains(jnsd))
				{
					string text3;
					if (!flag)
					{
						text3 = text + num.ToString();
					}
					else
					{
						text3 = text + text2.Substring(num, 1);
					}
					JNSG jnsg = new JNSG(this.a.Font, this.a.UseCompatibleTextRendering, text3, this.a);
					jnsg.b(true);
					jnsg.d = jnsd.a().IsEnabled;
					jnsg.a(this.a, base.PointToScreen(jnsd.GetKeyTipLocation(g, textRenderer, this.a.Font, text3)));
					JNSCY item = new JNSCY(text3, jnsd.a(), jnsd, jnsg, jnsg.d);
					list.Add(item);
				}
				if (!flag && text.Length > 0)
				{
					num--;
					if (num <= 0)
					{
						flag = true;
					}
				}
				else
				{
					num++;
				}
				if (!flag && num > 9)
				{
					text = global::a.a("ᒙ");
					num = 9;
				}
			}
			return list;
		}

		// Token: 0x06000DBD RID: 3517 RVA: 0x0005B424 File Offset: 0x00059624
		public override void HandleKeyUp()
		{
			if (this.FocusItem == null)
			{
				this.SelectNext();
			}
		}

		// Token: 0x06000DBE RID: 3518 RVA: 0x0005B434 File Offset: 0x00059634
		public override void HandleKeyDown()
		{
			if (this.FocusItem == null)
			{
				this.SelectNext();
			}
		}

		// Token: 0x06000DBF RID: 3519 RVA: 0x0005B444 File Offset: 0x00059644
		public override void HandleKeyLeft()
		{
			this.SelectPrevious();
		}

		// Token: 0x06000DC0 RID: 3520 RVA: 0x0005B44C File Offset: 0x0005964C
		public override void HandleKeyRight()
		{
			this.SelectNext();
		}

		// Token: 0x040006FA RID: 1786
		private new int a;
	}
}
