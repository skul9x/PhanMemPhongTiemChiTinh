using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Janus.Windows.Ribbon
{
	// Token: 0x020000E9 RID: 233
	internal class JNSDE : JNST
	{
		// Token: 0x06000F95 RID: 3989 RVA: 0x00069931 File Offset: 0x00067B31
		internal JNSDE(CommandCollection commands, RibbonStatusBar statusBar, StatusBarPanelType panelType)
		{
			this.a = commands;
			this.a = true;
			this.a = statusBar;
			this.a = panelType;
		}

		// Token: 0x06000F96 RID: 3990 RVA: 0x00069955 File Offset: 0x00067B55
		public bool a()
		{
			return this.c;
		}

		// Token: 0x06000F97 RID: 3991 RVA: 0x00069960 File Offset: 0x00067B60
		public void a(bool A_1)
		{
			if (this.a != null && this.a.a != null && this.a.h() != null)
			{
				A_1 = false;
			}
			if (this.c != A_1)
			{
				this.c = A_1;
				this.a.e();
			}
		}

		// Token: 0x06000F98 RID: 3992 RVA: 0x000699AD File Offset: 0x00067BAD
		internal void a()
		{
			this.a = true;
		}

		// Token: 0x06000F99 RID: 3993 RVA: 0x000699B8 File Offset: 0x00067BB8
		internal JNSD a(CommandBase A_1)
		{
			CommandType commandType = A_1.CommandType;
			switch (commandType)
			{
			case CommandType.LargeButton:
			case CommandType.SmallButton:
				return new JNSE((ButtonCommand)A_1, this.a, null);
			case CommandType.DropDownButton:
				return new JNSK((DropDownCommand)A_1, this.a, null);
			case CommandType.ButtonGroup:
				return new JNSDF(A_1, this.a, null);
			case CommandType.ContainerControl:
				return new JNSAV((ContainerControlCommand)A_1, this.a, null);
			case CommandType.Box:
			case CommandType.Ribbon:
			case CommandType.RibbonTab:
			case CommandType.RibbonGroup:
			case CommandType.GalleryItem:
			case CommandType.Gallery:
				break;
			case CommandType.Separator:
				return new JNSH(A_1, this.a, null);
			case CommandType.Label:
				return new JNSAS(A_1 as LabelCommand, this.a, null);
			default:
				if (commandType == CommandType.StatusBarPanel)
				{
					return new JNSCW(A_1 as StatusBarPanel, this.a, null);
				}
				break;
			}
			return null;
		}

		// Token: 0x06000F9A RID: 3994 RVA: 0x00069A8C File Offset: 0x00067C8C
		internal void b()
		{
			if (this.a != null)
			{
				this.a.Controls.Clear();
			}
			this.a = new List<JNSD>();
			foreach (object obj in this.a)
			{
				CommandBase commandBase = (CommandBase)obj;
				if (commandBase.Visible)
				{
					JNSD jnsd = this.a(commandBase);
					if (jnsd != null)
					{
						this.a.Add(jnsd);
					}
				}
			}
			if (this.a())
			{
				JNSBB item = new JNSBB(this.a, this);
				this.a.Add(item);
			}
			this.a = false;
		}

		// Token: 0x06000F9B RID: 3995 RVA: 0x00069B4C File Offset: 0x00067D4C
		internal int a(Graphics A_1, JNSF A_2, Font A_3)
		{
			if (this.a)
			{
				this.b();
			}
			int num = 0;
			for (int i = 0; i < this.a.Count; i++)
			{
				JNSD jnsd = this.a[i];
				jnsd.CalculateFullItemWidth(A_1, A_2, A_3);
				num += jnsd.a;
				if (jnsd is JNSE && i < this.a.Count - 1)
				{
					num += 2;
				}
			}
			if (this.a == StatusBarPanelType.RightPanel)
			{
				if (this.a.l())
				{
					num += 18;
				}
				if (num > 0)
				{
					num += 2;
				}
			}
			return num;
		}

		// Token: 0x06000F9C RID: 3996 RVA: 0x00069BE0 File Offset: 0x00067DE0
		internal int a()
		{
			int num = 0;
			for (int i = 0; i < this.a.Count; i++)
			{
				JNSD jnsd = this.a[i];
				num += jnsd.a;
				if (jnsd is JNSE && i < this.a.Count - 1)
				{
					num += 2;
				}
			}
			if (this.a == StatusBarPanelType.RightPanel)
			{
				if (this.a.l())
				{
					num += 18;
				}
				if (num > 0)
				{
					num += 2;
				}
			}
			return num;
		}

		// Token: 0x06000F9D RID: 3997 RVA: 0x00069C5C File Offset: 0x00067E5C
		internal void a(Graphics A_1, JNSF A_2, Rectangle A_3)
		{
			this.a = A_3;
			int num = A_3.X;
			if (this.a == StatusBarPanelType.RightPanel)
			{
				num += 2;
			}
			for (int i = 0; i < this.a.Count; i++)
			{
				JNSD jnsd = this.a[i];
				if (num + jnsd.a > A_3.Right || num < 0)
				{
					jnsd.a = false;
					num += jnsd.a;
				}
				else
				{
					jnsd.a = true;
					jnsd.ComputeLayout(A_1, A_2, num, A_3.Top + 1, jnsd.a, A_3.Height - 2);
					num += jnsd.a.Width;
					if (jnsd is JNSE && i < this.a.Count - 1)
					{
						num += 2;
					}
				}
			}
			if (this.a == StatusBarPanelType.RightPanel)
			{
				if (this.a.l())
				{
					this.b = new Rectangle(A_3.Right - 21, A_3.Y, 20, A_3.Height);
				}
				else
				{
					this.b = Rectangle.Empty;
				}
				this.a.a = this.b;
				return;
			}
			this.b = Rectangle.Empty;
		}

		// Token: 0x06000F9E RID: 3998 RVA: 0x00069D8C File Offset: 0x00067F8C
		internal JNSD a(int A_1, int A_2)
		{
			if (this.a != null)
			{
				foreach (JNSD jnsd in this.a)
				{
					if (jnsd.a && jnsd.a.Contains(A_1, A_2))
					{
						return jnsd;
					}
				}
			}
			return null;
		}

		// Token: 0x06000F9F RID: 3999 RVA: 0x00069DF8 File Offset: 0x00067FF8
		internal CommandBase a(int A_1, int A_2)
		{
			JNSD jnsd = this.a(A_1, A_2);
			if (jnsd != null)
			{
				return jnsd.a();
			}
			return null;
		}

		// Token: 0x06000FA0 RID: 4000 RVA: 0x00069E1C File Offset: 0x0006801C
		internal JNSD b(CommandBase A_1)
		{
			if (this.a != null)
			{
				foreach (JNSD jnsd in this.a)
				{
					if (jnsd.a == A_1)
					{
						return jnsd;
					}
				}
			}
			return null;
		}

		// Token: 0x06000FA1 RID: 4001 RVA: 0x00069E7C File Offset: 0x0006807C
		public bool a(MouseEventArgs A_1)
		{
			if (this.b)
			{
				this.b = false;
				JNSD jnsd = this.a(A_1.X, A_1.Y);
				if (jnsd != null)
				{
					jnsd.OnMouseUp(A_1);
				}
				return true;
			}
			return false;
		}

		// Token: 0x06000FA2 RID: 4002 RVA: 0x00069EB8 File Offset: 0x000680B8
		internal bool b(MouseEventArgs A_1)
		{
			JNSD jnsd = this.a(A_1.X, A_1.Y);
			if (jnsd != null)
			{
				this.b = true;
				this.a.b(jnsd);
				jnsd.OnMouseDown(A_1);
				return true;
			}
			return false;
		}

		// Token: 0x06000FA3 RID: 4003 RVA: 0x00069EF8 File Offset: 0x000680F8
		internal bool c(MouseEventArgs A_1)
		{
			JNSD jnsd = this.a(A_1.X, A_1.Y);
			if (jnsd != null)
			{
				this.a.a(jnsd);
				jnsd.OnMouseMove(A_1);
				return true;
			}
			return false;
		}

		// Token: 0x06000FA4 RID: 4004 RVA: 0x00069F34 File Offset: 0x00068134
		internal void a(Graphics A_1, JNSF A_2, JNSDG A_3, Font A_4, Rectangle A_5)
		{
			if (this.a.Width <= 0 || this.a.Height <= 0)
			{
				return;
			}
			this.b(A_1, A_3, this.a);
			if (this.a == StatusBarPanelType.RightPanel)
			{
				this.a(A_1, this.a.X, A_3);
			}
			for (int i = 0; i < this.a.Count; i++)
			{
				JNSD jnsd = this.a[i];
				if (jnsd.a)
				{
					Rectangle rectangle = Rectangle.Intersect(A_5, jnsd.a);
					if (rectangle.Width > 0 && rectangle.Height > 0)
					{
						if ((jnsd.Hot || jnsd.Pushed) && jnsd.Focusable)
						{
							jnsd.Paint(A_1, A_2, this.a.a, A_4, A_3.dn, A_5);
						}
						else
						{
							jnsd.Paint(A_1, A_2, this.a.a, A_4, this.a.ForeColor, A_5);
						}
					}
					if (jnsd is JNSE && i < this.a.Count - 1)
					{
						this.a(A_1, jnsd.a.Right, A_3);
					}
				}
			}
			if (!this.b.IsEmpty)
			{
				this.a(A_1, A_3);
			}
		}

		// Token: 0x06000FA5 RID: 4005 RVA: 0x0006A078 File Offset: 0x00068278
		private void a(Graphics A_1, JNSDG A_2)
		{
			Brush brush = new SolidBrush(A_2.j);
			Brush brush2 = new SolidBrush(A_2.k);
			Rectangle rectangle = this.b;
			rectangle.Width -= 4;
			Rectangle rect;
			for (int i = 0; i < 3; i++)
			{
				rect = new Rectangle(rectangle.Right, rectangle.Bottom - 4, 2, 2);
				A_1.FillRectangle(brush2, rect);
				rect.Offset(-1, -1);
				A_1.FillRectangle(brush, rect);
				rectangle.Width -= 4;
			}
			rectangle.Width = this.b.Width - 4;
			rectangle.Height -= 4;
			for (int j = 0; j < 2; j++)
			{
				rect = new Rectangle(rectangle.Right, rectangle.Bottom - 4, 2, 2);
				A_1.FillRectangle(brush2, rect);
				rect.Offset(-1, -1);
				A_1.FillRectangle(brush, rect);
				rectangle.Width -= 4;
			}
			rectangle.Width = this.b.Width - 4;
			rect = new Rectangle(rectangle.Right, rectangle.Bottom - 8, 2, 2);
			A_1.FillRectangle(brush2, rect);
			rect.Offset(-1, -1);
			A_1.FillRectangle(brush, rect);
			brush.Dispose();
			brush2.Dispose();
		}

		// Token: 0x06000FA6 RID: 4006 RVA: 0x0006A1D4 File Offset: 0x000683D4
		private void a(Graphics A_1, int A_2, JNSDG A_3)
		{
			LinearGradientBrush linearGradientBrush = new LinearGradientBrush(new Point(A_2, this.a.Top), new Point(A_2, this.a.Bottom - 1), Color.FromArgb(70, A_3.D), A_3.D);
			Blend blend = new Blend();
			blend.Positions = new float[]
			{
				0f,
				0.5f,
				1f
			};
			Blend blend2 = blend;
			float[] array = new float[3];
			array[1] = 0.5f;
			blend2.Factors = array;
			linearGradientBrush.Blend = blend;
			using (Pen pen = new Pen(linearGradientBrush))
			{
				A_1.DrawLine(pen, A_2, this.a.Top, A_2, this.a.Bottom - 1);
			}
			linearGradientBrush.Dispose();
			linearGradientBrush = new LinearGradientBrush(new Point(A_2 + 1, this.a.Top), new Point(A_2 + 1, this.a.Bottom - 1), Color.FromArgb(70, Color.White), Color.White);
			blend = new Blend();
			blend.Positions = new float[]
			{
				0f,
				0.5f,
				1f
			};
			Blend blend3 = blend;
			float[] array2 = new float[3];
			array2[1] = 0.5f;
			blend3.Factors = array2;
			linearGradientBrush.Blend = blend;
			using (Pen pen2 = new Pen(linearGradientBrush))
			{
				A_1.DrawLine(pen2, A_2 + 1, this.a.Top, A_2 + 1, this.a.Bottom - 1);
			}
			linearGradientBrush.Dispose();
		}

		// Token: 0x06000FA7 RID: 4007 RVA: 0x0006A384 File Offset: 0x00068584
		internal void a(Graphics A_1, JNSDG A_2, Rectangle A_3)
		{
			try
			{
				if (this.a == StatusBarPanelType.LeftPanel)
				{
					using (Brush brush = new SolidBrush(A_2.d))
					{
						A_1.FillRectangle(brush, A_3);
						goto IL_48;
					}
				}
				using (Brush brush2 = new SolidBrush(A_2.i))
				{
					A_1.FillRectangle(brush2, A_3);
				}
				IL_48:;
			}
			catch
			{
			}
		}

		// Token: 0x06000FA8 RID: 4008 RVA: 0x0006A408 File Offset: 0x00068608
		internal void b(Graphics A_1, JNSDG A_2, Rectangle A_3)
		{
			int num = (int)((float)A_3.Height * 0.33f) + 1;
			if (this.a.Office2007ColorScheme == Office2007ColorScheme.Silver)
			{
				num++;
			}
			Rectangle rect = new Rectangle(A_3.Left, A_3.Top, A_3.Width, num);
			Rectangle rect2 = new Rectangle(A_3.Left, A_3.Top + num, A_3.Width, A_3.Height - num);
			if (this.a == StatusBarPanelType.LeftPanel)
			{
				using (Brush brush = new LinearGradientBrush(rect, A_2.a, A_2.b, LinearGradientMode.Vertical))
				{
					A_1.FillRectangle(brush, rect);
				}
				using (Brush brush2 = new LinearGradientBrush(Rectangle.Inflate(rect2, 0, 1), A_2.c, A_2.d, LinearGradientMode.Vertical))
				{
					A_1.FillRectangle(brush2, rect2);
					return;
				}
			}
			using (Brush brush3 = new LinearGradientBrush(rect, A_2.f, A_2.g, LinearGradientMode.Vertical))
			{
				A_1.FillRectangle(brush3, rect);
			}
			using (Brush brush4 = new LinearGradientBrush(Rectangle.Inflate(rect2, 0, 1), A_2.h, A_2.i, LinearGradientMode.Vertical))
			{
				A_1.FillRectangle(brush4, rect2);
			}
		}

		// Token: 0x06000FA9 RID: 4009 RVA: 0x0006A574 File Offset: 0x00068774
		bool JNST.CanAddCommand(CommandType commandType)
		{
			return true;
		}

		// Token: 0x06000FAA RID: 4010 RVA: 0x0006A577 File Offset: 0x00068777
		void JNST.AddNewCommand(CommandBase command, bool editItem)
		{
			if (this.a == StatusBarPanelType.LeftPanel)
			{
				this.a.LeftPanelCommands.Add(command);
				return;
			}
			if (this.a == StatusBarPanelType.RightPanel)
			{
				this.a.RightPanelCommands.Add(command);
			}
		}

		// Token: 0x06000FAB RID: 4011 RVA: 0x0006A5AD File Offset: 0x000687AD
		Point JNST.PointToScreen(Point clientPoint)
		{
			return this.a.PointToScreen(clientPoint);
		}

		// Token: 0x17000284 RID: 644
		// (get) Token: 0x06000FAC RID: 4012 RVA: 0x0006A5BB File Offset: 0x000687BB
		Control JNST.Control
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000285 RID: 645
		// (get) Token: 0x06000FAD RID: 4013 RVA: 0x0006A5C3 File Offset: 0x000687C3
		ImageList JNST.DesingerImageList
		{
			get
			{
				if (this.a != null)
				{
					return this.a.b;
				}
				return null;
			}
		}

		// Token: 0x04000827 RID: 2087
		private CommandCollection a;

		// Token: 0x04000828 RID: 2088
		private bool a;

		// Token: 0x04000829 RID: 2089
		internal IList<JNSD> a;

		// Token: 0x0400082A RID: 2090
		private RibbonStatusBar a;

		// Token: 0x0400082B RID: 2091
		internal Rectangle a;

		// Token: 0x0400082C RID: 2092
		private StatusBarPanelType a;

		// Token: 0x0400082D RID: 2093
		private bool b;

		// Token: 0x0400082E RID: 2094
		internal Rectangle b;

		// Token: 0x0400082F RID: 2095
		private bool c;
	}
}
