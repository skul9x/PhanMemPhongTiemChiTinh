using System;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.GridEX.Design;

namespace Janus.Windows.GridEX.Internal
{
	// Token: 0x02000103 RID: 259
	internal class JNSDL : ScrollableBase
	{
		// Token: 0x060017EA RID: 6122 RVA: 0x00094784 File Offset: 0x00092984
		public JNSDL()
		{
			this.AllowDrop = true;
			base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
			base.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
			base.SetStyle(ControlStyles.UserPaint, true);
		}

		// Token: 0x060017EB RID: 6123 RVA: 0x000947D4 File Offset: 0x000929D4
		protected override void Dispose(bool disposing)
		{
			base.Dispose(disposing);
		}

		// Token: 0x060017EC RID: 6124 RVA: 0x000947DD File Offset: 0x000929DD
		internal new GridEX a()
		{
			return this.a;
		}

		// Token: 0x060017ED RID: 6125 RVA: 0x000947E8 File Offset: 0x000929E8
		internal new void a(GridEX A_1)
		{
			if (A_1 != this.a)
			{
				this.a = A_1;
				if (this.a != null)
				{
					GridEXDropDown gridEXDropDown = this.a as GridEXDropDown;
					if (gridEXDropDown != null)
					{
						if (gridEXDropDown.a != null && gridEXDropDown.a.GridEX != null)
						{
							base.a(gridEXDropDown.a.GridEX.a);
						}
						else
						{
							base.a(new ControlStyle(this));
						}
					}
					else
					{
						base.a(this.a.ControlStyle);
					}
					this.f();
					return;
				}
				base.a(null);
				this.f();
			}
		}

		// Token: 0x060017EE RID: 6126 RVA: 0x0009487C File Offset: 0x00092A7C
		internal new JNSEQ b()
		{
			return this.a;
		}

		// Token: 0x060017EF RID: 6127 RVA: 0x00094884 File Offset: 0x00092A84
		internal new void a(JNSEQ A_1)
		{
			this.a = A_1;
		}

		// Token: 0x060017F0 RID: 6128 RVA: 0x0009488D File Offset: 0x00092A8D
		public int c()
		{
			return this.a;
		}

		// Token: 0x060017F1 RID: 6129 RVA: 0x00094895 File Offset: 0x00092A95
		public new void a(int A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				this.f();
			}
		}

		// Token: 0x060017F2 RID: 6130 RVA: 0x000948AD File Offset: 0x00092AAD
		internal new bool d()
		{
			return this.a;
		}

		// Token: 0x060017F3 RID: 6131 RVA: 0x000948B5 File Offset: 0x00092AB5
		internal new void a(bool A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				this.f();
			}
		}

		// Token: 0x060017F4 RID: 6132 RVA: 0x000948CD File Offset: 0x00092ACD
		public GridEXTable e()
		{
			return this.a;
		}

		// Token: 0x060017F5 RID: 6133 RVA: 0x000948D5 File Offset: 0x00092AD5
		public new void a(GridEXTable A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				this.d = 0;
				this.f();
			}
		}

		// Token: 0x060017F6 RID: 6134 RVA: 0x000948F4 File Offset: 0x00092AF4
		public void f()
		{
			this.c = 0;
			if (this.a != null)
			{
				if (this.a)
				{
					if (this.a != null)
					{
						foreach (object obj in this.a.Columns)
						{
							GridEXColumn gridEXColumn = (GridEXColumn)obj;
							if (gridEXColumn.ColumnSet == null)
							{
								this.c++;
							}
						}
						GridEXColumn[] array = new GridEXColumn[this.c];
						int num = 0;
						foreach (object obj2 in this.a.Columns)
						{
							GridEXColumn gridEXColumn2 = (GridEXColumn)obj2;
							if (gridEXColumn2.ColumnSet == null)
							{
								array[num] = gridEXColumn2;
								num++;
							}
						}
						GridEXFormatStyle gridEXFormatStyle = this.a.b(this.a);
						switch (gridEXFormatStyle.Appearance)
						{
						case Appearance.Sunken:
						case Appearance.Raised:
							base.BorderStyle = BorderStyle.Sunken;
							break;
						case Appearance.SunkenLight:
						case Appearance.RaisedLight:
							base.BorderStyle = BorderStyle.SunkenLight3D;
							break;
						default:
							base.BorderStyle = BorderStyle.Flat;
							break;
						}
						this.b = this.h();
						this.a = new JNSM(LayoutRowType.ColumnHeader, this.a);
						int num2 = base.ClientRectangle.Top;
						int width = base.ClientRectangle.Width;
						for (int i = this.d; i < array.Length; i++)
						{
							GridEXColumn column = array[i];
							JNSN jnsn = new JNSN(LayoutItemType.ColumnHeader, this.a, column);
							jnsn.a = new Rectangle(0, num2, width, this.b);
							num2 += this.b;
							this.a.a.Add(jnsn);
						}
					}
				}
				else
				{
					if (this.a == null)
					{
						this.a = this.a.RootTable;
					}
					if (this.a != null)
					{
						if (this.a.CellLayoutMode == CellLayoutMode.UseColumns)
						{
							foreach (object obj3 in this.a.Columns)
							{
								GridEXColumn gridEXColumn3 = (GridEXColumn)obj3;
								if (!gridEXColumn3.Visible && gridEXColumn3.ShowInFieldChooser && (!gridEXColumn3.b() || gridEXColumn3.Group == null))
								{
									this.c++;
								}
							}
							GridEXColumn[] array2 = new GridEXColumn[this.c];
							int num3 = 0;
							foreach (object obj4 in this.a.Columns)
							{
								GridEXColumn gridEXColumn4 = (GridEXColumn)obj4;
								if (!gridEXColumn4.Visible && gridEXColumn4.ShowInFieldChooser && (!gridEXColumn4.b() || gridEXColumn4.Group == null))
								{
									array2[num3] = gridEXColumn4;
									num3++;
								}
							}
							GridEXFormatStyle gridEXFormatStyle2 = this.a.b(this.a);
							switch (gridEXFormatStyle2.Appearance)
							{
							case Appearance.Sunken:
							case Appearance.Raised:
								base.BorderStyle = BorderStyle.Sunken;
								break;
							case Appearance.SunkenLight:
							case Appearance.RaisedLight:
								base.BorderStyle = BorderStyle.SunkenLight3D;
								break;
							default:
								base.BorderStyle = BorderStyle.Flat;
								break;
							}
							this.b = this.h();
							this.a = new JNSM(LayoutRowType.ColumnHeader, this.a);
							int num4 = base.ClientRectangle.Top;
							int width2 = base.ClientRectangle.Width;
							for (int j = this.d; j < array2.Length; j++)
							{
								GridEXColumn column2 = array2[j];
								JNSN jnsn2 = new JNSN(LayoutItemType.ColumnHeader, this.a, column2);
								jnsn2.a = new Rectangle(0, num4, width2, this.b);
								num4 += this.b;
								this.a.a.Add(jnsn2);
							}
						}
						else
						{
							foreach (object obj5 in this.a.ColumnSets)
							{
								GridEXColumnSet gridEXColumnSet = (GridEXColumnSet)obj5;
								if (!gridEXColumnSet.Visible && gridEXColumnSet.ShowInFieldChooser)
								{
									this.c++;
								}
							}
							GridEXColumnSet[] array3 = new GridEXColumnSet[this.c];
							int num5 = 0;
							foreach (object obj6 in this.a.ColumnSets)
							{
								GridEXColumnSet gridEXColumnSet2 = (GridEXColumnSet)obj6;
								if (!gridEXColumnSet2.Visible && gridEXColumnSet2.ShowInFieldChooser)
								{
									array3[num5] = gridEXColumnSet2;
									num5++;
								}
							}
							GridEXFormatStyle gridEXFormatStyle3 = this.a.b(this.a);
							switch (gridEXFormatStyle3.Appearance)
							{
							case Appearance.Sunken:
							case Appearance.Raised:
								base.BorderStyle = BorderStyle.Sunken;
								break;
							case Appearance.SunkenLight:
							case Appearance.RaisedLight:
								base.BorderStyle = BorderStyle.SunkenLight3D;
								break;
							default:
								base.BorderStyle = BorderStyle.Flat;
								break;
							}
							this.b = this.h();
							this.a = new JNSM(LayoutRowType.ColumnHeader, this.a);
							int num6 = base.ClientRectangle.Top;
							int width3 = base.ClientRectangle.Width;
							for (int k = this.d; k < array3.Length; k++)
							{
								GridEXColumnSet gridEXColumnSet3 = array3[k];
								JNSN jnsn3 = new JNSN(LayoutItemType.ColumnSetHeader, this.a, null);
								jnsn3.a = gridEXColumnSet3;
								jnsn3.a = new Rectangle(0, num6, width3, this.b);
								num6 += this.b;
								this.a.a.Add(jnsn3);
							}
						}
					}
				}
				if (this.a != null && this.a >= 0)
				{
					this.a.a(new Point(this.b, this.b));
					int num7 = this.b * 2;
					base.Height = num7 + this.b * this.a;
					base.b(0, this.c - 1, this.a - 1, this.d);
					base.a(this.c > this.a);
				}
				base.Invalidate();
				return;
			}
			this.a = null;
		}

		// Token: 0x060017F7 RID: 6135 RVA: 0x00094FA4 File Offset: 0x000931A4
		protected internal override void OnScrollBarScroll(int scrollCode)
		{
			switch (scrollCode)
			{
			case 0:
			case 1:
				this.b(base.k().g());
				return;
			default:
				return;
			}
		}

		// Token: 0x060017F8 RID: 6136 RVA: 0x00094FD4 File Offset: 0x000931D4
		protected override void OnPaint(PaintEventArgs e)
		{
			e.Graphics.FillRectangle(this.a.f(), base.ClientRectangle);
			if (this.a != null && this.a != null)
			{
				this.a.p();
				GridEXFormatStyle gridEXFormatStyle = this.a.b(this.a);
				foreach (object obj in this.a.a)
				{
					JNSN jnsn = (JNSN)obj;
					this.a.a(e.Graphics, jnsn, gridEXFormatStyle, jnsn.a, jnsn.a);
				}
				gridEXFormatStyle.d();
				base.a(e.Graphics);
			}
		}

		// Token: 0x060017F9 RID: 6137 RVA: 0x000950AC File Offset: 0x000932AC
		protected override void OnVisibleChanged(EventArgs e)
		{
			base.OnVisibleChanged(e);
			this.f();
		}

		// Token: 0x060017FA RID: 6138 RVA: 0x000950BB File Offset: 0x000932BB
		public int g()
		{
			return this.d;
		}

		// Token: 0x060017FB RID: 6139 RVA: 0x000950C4 File Offset: 0x000932C4
		public new void b(int A_1)
		{
			if (A_1 > this.c - this.a)
			{
				A_1 = this.c - this.a;
			}
			if (A_1 < 0)
			{
				A_1 = 0;
			}
			if (A_1 != this.d)
			{
				this.d = A_1;
				this.f();
				base.k().e(this.d);
				base.Invalidate();
			}
		}

		// Token: 0x060017FC RID: 6140 RVA: 0x00095124 File Offset: 0x00093324
		protected override void OnResize(EventArgs e)
		{
			this.f();
			base.OnResize(e);
		}

		// Token: 0x060017FD RID: 6141 RVA: 0x00095134 File Offset: 0x00093334
		private new int h()
		{
			if (base.IsDisposed || base.Disposing)
			{
				return 0;
			}
			GridEXFormatStyle gridEXFormatStyle = this.a.b(this.a);
			Graphics graphics = base.CreateGraphics();
			int num = JNSDI.a(gridEXFormatStyle.a(this.a.Font).GetHeight(graphics)) * this.a.HeaderLines + 2;
			if (num < this.a.ah().Height + 2)
			{
				num = this.a.ah().Height + 2;
			}
			num += 2;
			graphics.Dispose();
			return num;
		}

		// Token: 0x060017FE RID: 6142 RVA: 0x000951D3 File Offset: 0x000933D3
		private new JNSN i()
		{
			return this.a;
		}

		// Token: 0x060017FF RID: 6143 RVA: 0x000951DC File Offset: 0x000933DC
		private new void a(JNSN A_1)
		{
			if (A_1 != this.a)
			{
				if (this.a != null)
				{
					this.a.d = false;
				}
				this.a = A_1;
				if (this.a != null)
				{
					this.b(null);
					this.a.d = true;
				}
				base.Invalidate();
			}
		}

		// Token: 0x06001800 RID: 6144 RVA: 0x0009522E File Offset: 0x0009342E
		private new JNSN j()
		{
			return this.b;
		}

		// Token: 0x06001801 RID: 6145 RVA: 0x00095236 File Offset: 0x00093436
		private new void b(JNSN A_1)
		{
			if (A_1 != this.b)
			{
				if (this.b != null)
				{
					this.b.c = false;
				}
				this.b = A_1;
				if (this.b != null)
				{
					this.b.c = true;
				}
				base.Invalidate();
			}
		}

		// Token: 0x06001802 RID: 6146 RVA: 0x00095278 File Offset: 0x00093478
		protected override void OnDoubleClick(EventArgs e)
		{
			base.OnDoubleClick(e);
			Point p = Cursor.Position;
			p = base.PointToClient(p);
			if (this.a != null && this.a != null)
			{
				foreach (object obj in this.a.a)
				{
					JNSN jnsn = (JNSN)obj;
					if (jnsn.a().Contains(p.X, p.Y))
					{
						if (!this.a)
						{
							if (jnsn.a != null)
							{
								jnsn.a.Visible = true;
								this.a.EnsureVisible(this.a.Row, jnsn.a);
							}
							else if (jnsn.a != null)
							{
								jnsn.a.Visible = true;
							}
							this.f();
							base.Update();
							break;
						}
						break;
					}
				}
			}
		}

		// Token: 0x06001803 RID: 6147 RVA: 0x00095380 File Offset: 0x00093580
		protected override void OnMouseDown(MouseEventArgs e)
		{
			base.OnMouseDown(e);
			if (e.Clicks == 2)
			{
				this.b = true;
				return;
			}
			if (this.a != null && this.a != null)
			{
				foreach (object obj in this.a.a)
				{
					JNSN jnsn = (JNSN)obj;
					Rectangle rectangle = jnsn.a();
					if (rectangle.Contains(e.X, e.Y))
					{
						this.a(jnsn);
						base.Update();
						if (this.a)
						{
							this.a.a(jnsn, e.X - rectangle.X, e.Y - rectangle.Y);
							break;
						}
						this.a.a(jnsn, e.X - rectangle.X, e.Y - rectangle.Y);
						break;
					}
				}
			}
		}

		// Token: 0x06001804 RID: 6148 RVA: 0x00095490 File Offset: 0x00093690
		protected override void OnMouseMove(MouseEventArgs e)
		{
			base.OnMouseMove(e);
			JNSN a_ = null;
			if (this.a != null && this.a != null)
			{
				foreach (object obj in this.a.a)
				{
					JNSN jnsn = (JNSN)obj;
					if (jnsn.a().Contains(e.X, e.Y))
					{
						a_ = jnsn;
						break;
					}
				}
			}
			this.b(a_);
		}

		// Token: 0x06001805 RID: 6149 RVA: 0x0009552C File Offset: 0x0009372C
		protected override void OnMouseUp(MouseEventArgs e)
		{
			base.OnMouseUp(e);
			this.a(null);
			if (this.b)
			{
				this.b = false;
			}
		}

		// Token: 0x06001806 RID: 6150 RVA: 0x0009554B File Offset: 0x0009374B
		protected override void OnMouseLeave(EventArgs e)
		{
			base.OnMouseLeave(e);
			this.b(null);
		}

		// Token: 0x06001807 RID: 6151 RVA: 0x0009555B File Offset: 0x0009375B
		internal new void k()
		{
			this.a(null);
		}

		// Token: 0x0400093D RID: 2365
		private new GridEX a;

		// Token: 0x0400093E RID: 2366
		private new JNSEQ a;

		// Token: 0x0400093F RID: 2367
		private new int a = 8;

		// Token: 0x04000940 RID: 2368
		private new bool a;

		// Token: 0x04000941 RID: 2369
		private new GridEXTable a;

		// Token: 0x04000942 RID: 2370
		private new int b = 16;

		// Token: 0x04000943 RID: 2371
		private int c;

		// Token: 0x04000944 RID: 2372
		private new JNSM a;

		// Token: 0x04000945 RID: 2373
		private new int d;

		// Token: 0x04000946 RID: 2374
		private new JNSN a;

		// Token: 0x04000947 RID: 2375
		private new JNSN b;

		// Token: 0x04000948 RID: 2376
		private new bool b = true;
	}
}
