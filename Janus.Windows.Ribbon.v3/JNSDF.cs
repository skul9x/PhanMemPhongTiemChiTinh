using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Janus.Windows.Ribbon.Design;

namespace Janus.Windows.Ribbon
{
	// Token: 0x0200001C RID: 28
	internal class JNSDF : JNSAO, JNSAF
	{
		// Token: 0x060004E0 RID: 1248 RVA: 0x0001A8AC File Offset: 0x00018AAC
		public JNSDF(CommandBase command, JNSAG owner, JNSD layoutItemOwner) : base(command, owner, layoutItemOwner)
		{
		}

		// Token: 0x060004E1 RID: 1249 RVA: 0x0001A8B7 File Offset: 0x00018AB7
		public new ButtonGroup a()
		{
			return this.a as ButtonGroup;
		}

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x060004E2 RID: 1250 RVA: 0x0001A8C4 File Offset: 0x00018AC4
		public override CommandType CommandType
		{
			get
			{
				return CommandType.ButtonGroup;
			}
		}

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x060004E3 RID: 1251 RVA: 0x0001A8C7 File Offset: 0x00018AC7
		public override bool Focusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060004E4 RID: 1252 RVA: 0x0001A8CC File Offset: 0x00018ACC
		public new int a(int A_1)
		{
			int num = base.a().SmallItemHeight;
			foreach (JNSD a_ in this.a)
			{
				int num2 = base.a(a_, A_1);
				if (num2 > num)
				{
					num = num2;
				}
			}
			return num;
		}

		// Token: 0x060004E5 RID: 1253 RVA: 0x0001A930 File Offset: 0x00018B30
		public override void CalculateFullItemWidth(Graphics g, JNSF textRenderer, Font font)
		{
			this.a = new List<JNSD>();
			int num = 4;
			foreach (object obj in this.a().Commands)
			{
				CommandBase commandBase = (CommandBase)obj;
				if (commandBase.Visible)
				{
					JNSD jnsd = base.a(commandBase);
					jnsd.CalculateFullItemWidth(g, textRenderer, font);
					num += jnsd.a;
					this.a.Add(jnsd);
				}
			}
			if (this.a.Count > 0)
			{
				num += (this.a.Count - 1) * 2;
			}
			else
			{
				num = base.a().SmallImageSize.Width + 6;
			}
			this.a = num;
			this.b = num;
		}

		// Token: 0x060004E6 RID: 1254 RVA: 0x0001AA10 File Offset: 0x00018C10
		public override void ComputeLayout(Graphics g, JNSF textRenderer, int left, int top, int width, int height)
		{
			this.a = new Rectangle(left, top, width, height);
			int num = this.a.Left + 2;
			int top2 = this.a.Top;
			int num2 = 0;
			int smallItemHeight = base.a().SmallItemHeight;
			int maxItemRows = base.a().MaxItemRows;
			foreach (JNSD jnsd in this.a)
			{
				int itemHeight = base.a(jnsd, base.a().SmallItemHeight * base.a().MaxItemRows);
				jnsd.f = this.f;
				jnsd.ComputeLayout(g, textRenderer, num, top2, jnsd.b, itemHeight);
				num += jnsd.a + 2;
				if (jnsd.a.Width > num2)
				{
					num2 = jnsd.a.Width;
				}
			}
		}

		// Token: 0x060004E7 RID: 1255 RVA: 0x0001AB04 File Offset: 0x00018D04
		bool JNSAF.MoveNext(JNSD selectedItem)
		{
			if (selectedItem == null)
			{
				return ((JNSAF)this).SelectFirstItem();
			}
			int num = this.a.IndexOf(selectedItem) + 1;
			for (int i = num; i < this.a.Count; i++)
			{
				JNSD jnsd = this.a[i];
				if (!(jnsd.a() is SeparatorCommand))
				{
					base.a().ActiveInputItem = jnsd;
					return true;
				}
			}
			return this.a is JNSAF && ((JNSAF)this.a).MoveNext(this);
		}

		// Token: 0x060004E8 RID: 1256 RVA: 0x0001AB88 File Offset: 0x00018D88
		bool JNSAF.MovePrevious(JNSD selectedItem)
		{
			if (selectedItem == null)
			{
				return ((JNSAF)this).SelectLastItem();
			}
			int num = this.a.IndexOf(selectedItem) - 1;
			for (int i = num; i >= 0; i--)
			{
				JNSD jnsd = this.a[i];
				if (!(jnsd.a() is SeparatorCommand))
				{
					base.a().ActiveInputItem = jnsd;
					return true;
				}
			}
			return this.a is JNSAF && ((JNSAF)this.a).MovePrevious(this);
		}

		// Token: 0x060004E9 RID: 1257 RVA: 0x0001AC04 File Offset: 0x00018E04
		bool JNSAF.MoveRight(JNSD selectedItem)
		{
			if (selectedItem == null)
			{
				return ((JNSAF)this).SelectFirstItem();
			}
			int num = this.a.IndexOf(selectedItem) + 1;
			for (int i = num; i < this.a.Count; i++)
			{
				JNSD jnsd = this.a[i];
				if (!(jnsd.a() is SeparatorCommand))
				{
					base.a().ActiveInputItem = jnsd;
					return true;
				}
			}
			return this.a is JNSAF && ((JNSAF)this.a).MoveRight(this);
		}

		// Token: 0x060004EA RID: 1258 RVA: 0x0001AC88 File Offset: 0x00018E88
		bool JNSAF.MoveLeft(JNSD selectedItem)
		{
			if (selectedItem == null)
			{
				return ((JNSAF)this).SelectLastItem();
			}
			int num = this.a.IndexOf(selectedItem) - 1;
			for (int i = num; i >= 0; i--)
			{
				JNSD jnsd = this.a[i];
				if (!(jnsd.a() is SeparatorCommand))
				{
					base.a().ActiveInputItem = jnsd;
					return true;
				}
			}
			return this.a is JNSAF && ((JNSAF)this.a).MoveLeft(this);
		}

		// Token: 0x060004EB RID: 1259 RVA: 0x0001AD02 File Offset: 0x00018F02
		bool JNSAF.MoveDown(JNSD selectedItem)
		{
			return this.a is JNSAF && ((JNSAF)this.a).MoveDown(this);
		}

		// Token: 0x060004EC RID: 1260 RVA: 0x0001AD24 File Offset: 0x00018F24
		bool JNSAF.MoveUp(JNSD selectedItem)
		{
			return this.a is JNSAF && ((JNSAF)this.a).MoveUp(this);
		}

		// Token: 0x060004ED RID: 1261 RVA: 0x0001AD48 File Offset: 0x00018F48
		bool JNSAF.SelectLastItem()
		{
			int i = this.a.Count - 1;
			while (i >= 0)
			{
				JNSD jnsd = this.a[i];
				if (!(jnsd.a() is SeparatorCommand))
				{
					if (jnsd is JNSAF && ((JNSAF)jnsd).SelectLastItem())
					{
						return true;
					}
					base.a().ActiveInputItem = jnsd;
					return true;
				}
				else
				{
					i--;
				}
			}
			return false;
		}

		// Token: 0x060004EE RID: 1262 RVA: 0x0001ADB0 File Offset: 0x00018FB0
		bool JNSAF.SelectFirstItem()
		{
			foreach (JNSD jnsd in this.a)
			{
				if (!(jnsd.a() is SeparatorCommand))
				{
					if (jnsd is JNSAF && ((JNSAF)jnsd).SelectFirstItem())
					{
						return true;
					}
					base.a().ActiveInputItem = jnsd;
					return true;
				}
			}
			return false;
		}

		// Token: 0x060004EF RID: 1263 RVA: 0x0001AE30 File Offset: 0x00019030
		void JNSAF.AddKeyTips(Graphics g, JNSF textRenderer, Font font, IList<JNSCY> keyTips, bool showToolTip)
		{
			bool useCompatibleTextRendering = base.a().UseCompatibleTextRendering;
			foreach (JNSD jnsd in this.a)
			{
				if (jnsd is JNSAF)
				{
					((JNSAF)jnsd).AddKeyTips(g, textRenderer, font, keyTips, showToolTip);
				}
				else if (jnsd.a() is JNSA)
				{
					JNSA jnsa = (JNSA)jnsd.a();
					if (jnsa.HasKeyTip)
					{
						JNSG jnsg = new JNSG(font, useCompatibleTextRendering, jnsa.KeyTip, base.a().Ribbon.a);
						jnsg.b(true);
						jnsg.d = jnsd.a().IsEnabled;
						if (showToolTip)
						{
							jnsg.a(base.a().ParentControl, base.a().PointToScreen(jnsd.GetKeyTipLocation(g, textRenderer, font, jnsa.KeyTip)));
						}
						JNSCY item = new JNSCY(jnsa.KeyTip, jnsd.a(), jnsd, jnsg, jnsg.d);
						keyTips.Add(item);
					}
				}
			}
		}

		// Token: 0x060004F0 RID: 1264 RVA: 0x0001AF5C File Offset: 0x0001915C
		CommandBase JNSAF.GetCommandAt(int x, int y)
		{
			if (this.a.Contains(x, y))
			{
				foreach (JNSD jnsd in this.a)
				{
					if (jnsd.a.Contains(x, y))
					{
						if (jnsd is JNSAF)
						{
							return ((JNSAF)jnsd).GetCommandAt(x, y);
						}
						return jnsd.a();
					}
				}
				return base.a();
			}
			return null;
		}

		// Token: 0x060004F1 RID: 1265 RVA: 0x0001AFEC File Offset: 0x000191EC
		JNSD JNSAF.GetCommandLayoutItem(CommandBase command)
		{
			foreach (JNSD jnsd in this.a)
			{
				if (jnsd.a() == command)
				{
					return jnsd;
				}
				if (jnsd is JNSAF)
				{
					JNSD commandLayoutItem = ((JNSAF)jnsd).GetCommandLayoutItem(command);
					if (commandLayoutItem != null)
					{
						return commandLayoutItem;
					}
				}
			}
			return null;
		}

		// Token: 0x060004F2 RID: 1266 RVA: 0x0001B060 File Offset: 0x00019260
		void JNSAF.RemoveControls()
		{
			if (base.a() != null && base.a().ParentControl != null)
			{
				foreach (JNSD jnsd in this.a)
				{
					if (jnsd is JNSAV)
					{
						Control control = ((JNSAV)jnsd).a();
						if (base.a().ParentControl.Controls.Contains(control))
						{
							base.a().ParentControl.Controls.Remove(control);
						}
					}
					else if (jnsd is JNSAF)
					{
						((JNSAF)jnsd).RemoveControls();
					}
				}
			}
		}

		// Token: 0x060004F3 RID: 1267 RVA: 0x0001B118 File Offset: 0x00019318
		public override void Paint(Graphics g, JNSF textRenderer, JNSDG colorScheme, Font font, Color foreColor, Rectangle clipRectangle)
		{
			this.a(g, colorScheme);
			int num = this.a.X + 2;
			for (int i = 0; i < this.a.Count; i++)
			{
				JNSD jnsd = this.a[i];
				Rectangle rectangle = Rectangle.Intersect(clipRectangle, jnsd.a);
				if (rectangle.Width > 0 && rectangle.Height > 0)
				{
					jnsd.Paint(g, textRenderer, colorScheme, font, foreColor, clipRectangle);
				}
				num += jnsd.a.Width;
				if (i + 1 < this.a.Count)
				{
					this.a(g, jnsd.a.Right, colorScheme.D);
				}
			}
		}

		// Token: 0x060004F4 RID: 1268 RVA: 0x0001B1CC File Offset: 0x000193CC
		private new void a(Graphics A_1, int A_2, Color A_3)
		{
			int y = this.a.Top + 1;
			Pen pen = new Pen(Color.FromArgb(30, A_3));
			A_1.DrawLine(pen, A_2, y, A_2, this.a.Bottom - 2);
			A_2++;
			pen.Dispose();
			pen = new Pen(Color.FromArgb(50, Color.White));
			A_1.DrawLine(pen, A_2, y, A_2, this.a.Bottom - 2);
			pen.Dispose();
		}

		// Token: 0x060004F5 RID: 1269 RVA: 0x0001B248 File Offset: 0x00019448
		private new Rectangle a(Graphics A_1, JNSDG A_2)
		{
			Rectangle a = this.a;
			Rectangle rectangle = a;
			rectangle.Inflate(-1, -1);
			this.a(A_1, rectangle, A_2);
			Color color = A_2.D;
			Color baseColor = ControlPaint.Dark(color);
			a.Y--;
			LinearGradientBrush linearGradientBrush = new LinearGradientBrush(a, Color.FromArgb(145, color), Color.FromArgb(50, baseColor), LinearGradientMode.Vertical);
			a.Y++;
			Pen pen = new Pen(linearGradientBrush);
			color = JNSDL.a(color, Color.White, 0.3f);
			LinearGradientBrush linearGradientBrush2 = new LinearGradientBrush(rectangle, Color.FromArgb(60, Color.White), Color.FromArgb(110, Color.White), LinearGradientMode.Vertical);
			Pen pen2 = new Pen(linearGradientBrush2);
			SmoothingMode smoothingMode = A_1.SmoothingMode;
			A_1.SmoothingMode = SmoothingMode.AntiAlias;
			GraphicsPath graphicsPath = new GraphicsPath();
			graphicsPath.AddArc(a.X, a.Y, 4, 4, -180f, 90f);
			graphicsPath.AddLine(a.X + 2, a.Y, a.Right - 3, a.Y);
			graphicsPath.AddArc(a.Right - 5, a.Y, 4, 4, -90f, 90f);
			graphicsPath.AddLine(a.Right - 1, a.Y + 2, a.Right - 1, a.Bottom - 3);
			graphicsPath.AddArc(a.Right - 5, a.Bottom - 5, 4, 4, 0f, 90f);
			graphicsPath.AddLine(a.Right - 3, a.Bottom - 1, a.X + 2, a.Bottom - 1);
			graphicsPath.AddArc(a.X, a.Bottom - 5, 4, 4, 90f, 90f);
			graphicsPath.AddLine(a.X, a.Bottom - 3, a.X, a.Y + 2);
			A_1.DrawPath(pen, graphicsPath);
			a.Inflate(-1, -1);
			graphicsPath = new GraphicsPath();
			graphicsPath.AddArc(a.X, a.Y, 4, 4, -180f, 90f);
			graphicsPath.AddLine(a.X + 2, a.Y, a.Right - 3, a.Y);
			graphicsPath.AddArc(a.Right - 5, a.Y, 4, 4, -90f, 90f);
			graphicsPath.AddLine(a.Right - 1, a.Y + 2, a.Right - 1, a.Bottom - 3);
			graphicsPath.AddArc(a.Right - 5, a.Bottom - 5, 4, 4, 0f, 90f);
			graphicsPath.AddLine(a.Right - 3, a.Bottom - 1, a.X + 2, a.Bottom - 1);
			graphicsPath.AddArc(a.X, a.Bottom - 5, 4, 4, 90f, 90f);
			graphicsPath.AddLine(a.X, a.Bottom - 3, a.X, a.Y + 2);
			A_1.DrawPath(pen2, graphicsPath);
			A_1.SmoothingMode = smoothingMode;
			linearGradientBrush.Dispose();
			pen.Dispose();
			linearGradientBrush2.Dispose();
			pen2.Dispose();
			return a;
		}

		// Token: 0x060004F6 RID: 1270 RVA: 0x0001B5BC File Offset: 0x000197BC
		private new void a(Graphics A_1, Rectangle A_2, JNSDG A_3)
		{
			if (A_2.Width > 0 && A_2.Height > 0)
			{
				int num = (int)Math.Round((double)A_2.Height * 0.4);
				Rectangle rect = new Rectangle(A_2.X, A_2.Y, A_2.Width, num);
				LinearGradientBrush linearGradientBrush = new LinearGradientBrush(rect, A_3.an, A_3.ao, LinearGradientMode.Vertical);
				A_1.FillRectangle(linearGradientBrush, rect);
				linearGradientBrush.Dispose();
				Rectangle rect2 = new Rectangle(A_2.X, A_2.Y + num, A_2.Width, A_2.Height - num);
				rect2.Y--;
				linearGradientBrush = new LinearGradientBrush(rect2, A_3.ap, A_3.aq, LinearGradientMode.Vertical);
				rect2.Y++;
				A_1.FillRectangle(linearGradientBrush, rect2);
				linearGradientBrush.Dispose();
			}
		}

		// Token: 0x060004F7 RID: 1271 RVA: 0x0001B6A4 File Offset: 0x000198A4
		public override void MoveY(int y)
		{
			base.MoveY(y);
			foreach (JNSD jnsd in this.a)
			{
				jnsd.MoveY(y);
			}
		}

		// Token: 0x060004F8 RID: 1272 RVA: 0x0001B6F8 File Offset: 0x000198F8
		internal override JNSM GetDropInfo(Point pt, CommandBase command)
		{
			if (this.a.Count == 0)
			{
				return new JNSM
				{
					a = 0,
					a = this.a
				};
			}
			return null;
		}
	}
}
