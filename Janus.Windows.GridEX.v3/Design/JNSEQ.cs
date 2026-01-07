using System;
using System.Collections;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Security;
using System.Security.Permissions;
using System.Windows.Forms;
using Janus.Windows.GridEX.Internal;

namespace Janus.Windows.GridEX.Design
{
	// Token: 0x02000102 RID: 258
	internal class JNSEQ : ScrollableBase
	{
		// Token: 0x060017C6 RID: 6086 RVA: 0x00092FAB File Offset: 0x000911AB
		public JNSEQ()
		{
			base.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
			base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
			base.SetStyle(ControlStyles.UserPaint, true);
			this.AllowDrop = true;
		}

		// Token: 0x060017C7 RID: 6087 RVA: 0x00092FDA File Offset: 0x000911DA
		public new void a(GridEX A_1, GridEXTable A_2)
		{
			this.a = A_1;
			this.a = A_2;
			this.RightToLeft = this.a.RightToLeft;
			this.a();
		}

		// Token: 0x060017C8 RID: 6088 RVA: 0x00093001 File Offset: 0x00091201
		protected override void OnResize(EventArgs e)
		{
			base.OnResize(e);
			this.a();
		}

		// Token: 0x060017C9 RID: 6089 RVA: 0x00093010 File Offset: 0x00091210
		internal new void a()
		{
			if (this.a == null)
			{
				return;
			}
			Graphics graphics = base.CreateGraphics();
			this.a = this.a.a(graphics, this.a.b(this.a));
			this.a.a(base.ClientRectangle.Location);
			this.b = 0;
			foreach (object obj in this.a.a)
			{
				JNSN jnsn = (JNSN)obj;
				if (jnsn.a.Right > this.b)
				{
					this.b = jnsn.a.Right;
				}
			}
			this.d();
			if (this.b > base.ClientRectangle.Width)
			{
				base.j().f(6);
				base.a(0, this.b, base.ClientRectangle.Width, this.a);
				base.b(true);
			}
			else
			{
				base.b(false);
				this.a = 0;
			}
			graphics.Dispose();
			base.Invalidate();
		}

		// Token: 0x060017CA RID: 6090 RVA: 0x00093150 File Offset: 0x00091350
		private new int b()
		{
			return this.a;
		}

		// Token: 0x060017CB RID: 6091 RVA: 0x00093158 File Offset: 0x00091358
		private new void a(int A_1)
		{
			if (A_1 + base.ClientRectangle.Width > this.b)
			{
				A_1 = this.b - base.ClientRectangle.Width;
			}
			if (A_1 < 0)
			{
				A_1 = 0;
			}
			if (this.a != A_1)
			{
				this.a = A_1;
				base.j().e(this.a);
				base.Invalidate();
			}
		}

		// Token: 0x060017CC RID: 6092 RVA: 0x000931C2 File Offset: 0x000913C2
		internal object c()
		{
			return this.a;
		}

		// Token: 0x060017CD RID: 6093 RVA: 0x000931CA File Offset: 0x000913CA
		internal new void a(object A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				this.d();
				base.Invalidate();
				this.OnSelectedObjectChange(EventArgs.Empty);
			}
		}

		// Token: 0x060017CE RID: 6094 RVA: 0x000931F3 File Offset: 0x000913F3
		[MethodImpl(MethodImplOptions.Synchronized)]
		public new void a(EventHandler A_1)
		{
			this.a = (EventHandler)Delegate.Combine(this.a, A_1);
		}

		// Token: 0x060017CF RID: 6095 RVA: 0x0009320C File Offset: 0x0009140C
		[MethodImpl(MethodImplOptions.Synchronized)]
		public new void b(EventHandler A_1)
		{
			this.a = (EventHandler)Delegate.Remove(this.a, A_1);
		}

		// Token: 0x060017D0 RID: 6096 RVA: 0x00093225 File Offset: 0x00091425
		protected virtual void OnSelectedObjectChange(EventArgs e)
		{
			if (this.a != null)
			{
				this.a(this, e);
			}
		}

		// Token: 0x060017D1 RID: 6097 RVA: 0x0009323C File Offset: 0x0009143C
		private new void d()
		{
			this.a = Rectangle.Empty;
			if (this.a == null)
			{
				return;
			}
			if (this.a is GridEXColumnSet)
			{
				using (IEnumerator enumerator = this.a.a.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						JNSN jnsn = (JNSN)obj;
						if (jnsn.a == this.a || (jnsn.a != null && jnsn.a.ColumnSet == this.a))
						{
							if (this.a.IsEmpty)
							{
								this.a = jnsn.a();
							}
							else
							{
								this.a = Rectangle.Union(this.a, jnsn.a());
							}
						}
					}
					return;
				}
			}
			if (this.a is GridEXColumn)
			{
				using (IEnumerator enumerator2 = this.a.a.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						object obj2 = enumerator2.Current;
						JNSN jnsn2 = (JNSN)obj2;
						if (jnsn2.a == this.a)
						{
							this.a = jnsn2.a();
							break;
						}
					}
					return;
				}
			}
			this.a = Rectangle.Empty;
		}

		// Token: 0x060017D2 RID: 6098 RVA: 0x00093398 File Offset: 0x00091598
		protected internal override void OnScrollBarScroll(int scrollCode)
		{
			switch (scrollCode)
			{
			case 2:
				this.a(base.j().g());
				return;
			case 3:
				this.a(base.j().g());
				return;
			default:
				return;
			}
		}

		// Token: 0x060017D3 RID: 6099 RVA: 0x000933DC File Offset: 0x000915DC
		protected override void OnMouseDown(MouseEventArgs e)
		{
			base.OnMouseDown(e);
			if (this.a != null)
			{
				object obj = null;
				JNSN jnsn = this.b(e.X, e.Y);
				if (jnsn != null)
				{
					Rectangle rectangle = this.a(jnsn.a(), jnsn.e);
					this.a = jnsn;
					this.a.d = -1;
					this.a = true;
					if (jnsn.a == LayoutItemType.ColumnHeader)
					{
						this.a.b = rectangle.Right - jnsn.a.Width + 8;
					}
					else
					{
						this.a.b = rectangle.Right - jnsn.a.Width + 8;
					}
					base.DoDragDrop(this, DragDropEffects.None);
					return;
				}
				jnsn = null;
				foreach (object obj2 in this.a.a)
				{
					JNSN jnsn2 = (JNSN)obj2;
					if (this.a(jnsn2.a(), jnsn2.e).Contains(e.X, e.Y))
					{
						if (jnsn2.a == LayoutItemType.ColumnHeader)
						{
							obj = jnsn2.a;
						}
						else if (jnsn2.a == LayoutItemType.ColumnSetHeader)
						{
							obj = jnsn2.a;
						}
						jnsn = jnsn2;
						break;
					}
				}
				this.a(obj);
				if (jnsn != null && obj != null)
				{
					this.a(e, jnsn);
				}
			}
		}

		// Token: 0x060017D4 RID: 6100 RVA: 0x00093550 File Offset: 0x00091750
		protected override void OnGiveFeedback(GiveFeedbackEventArgs e)
		{
			base.OnGiveFeedback(e);
			if (this.a)
			{
				e.UseDefaultCursors = false;
				this.a(Cursors.VSplit, true);
			}
			if (this.b || this.c)
			{
				e.UseDefaultCursors = false;
			}
		}

		// Token: 0x060017D5 RID: 6101 RVA: 0x0009358B File Offset: 0x0009178B
		internal int e()
		{
			if (this.a != null)
			{
				return this.a.a;
			}
			return 0;
		}

		// Token: 0x060017D6 RID: 6102 RVA: 0x000935A4 File Offset: 0x000917A4
		protected override void OnPaint(PaintEventArgs e)
		{
			if (this.a == null)
			{
				base.OnPaint(e);
				return;
			}
			GridEXFormatStyle a_ = this.a.b(this.a);
			this.a.p();
			foreach (object obj in this.a.a)
			{
				JNSN jnsn = (JNSN)obj;
				Rectangle rectangle = this.a(jnsn.a(), jnsn.e);
				if (jnsn.a == LayoutItemType.EmptyHeader)
				{
					this.a(e.Graphics, rectangle);
				}
				else
				{
					this.a.a(e.Graphics, jnsn, a_, rectangle, rectangle);
				}
			}
			if (!this.a.IsEmpty)
			{
				Brush brush = new SolidBrush(Color.FromArgb(125, SystemColors.Highlight));
				e.Graphics.FillRectangle(brush, this.a(this.a, true));
				brush.Dispose();
			}
			if (this.a.ColumnSets.Count == 0)
			{
				JNSCC jnscc = new JNSCC(!base.UseCompatibleTextRendering);
				jnscc.a(StringAlignment.Center);
				jnscc.a(e.Graphics, global::a.a("ᒽᓑᓎᓛᓎᒉᓊᓛᓎᒉᓗᓘᒉᓌᓘᓕᓞᓖᓗᓜᓎᓝᓜᒉᓒᓗᒉᓝᓑᓒᓜᒉᓝᓊᓋᓕᓎ"), base.ClientRectangle, this.Font, SystemColors.ControlDark);
				jnscc.c();
			}
			base.a(e.Graphics);
		}

		// Token: 0x060017D7 RID: 6103 RVA: 0x00093714 File Offset: 0x00091914
		private new JNSM a(Point A_1)
		{
			if (this.a != null && A_1.Y >= this.a.a().Y && A_1.Y < this.a.a().Y + this.a.a)
			{
				return this.a;
			}
			return null;
		}

		// Token: 0x060017D8 RID: 6104 RVA: 0x00093778 File Offset: 0x00091978
		private new bool a(int A_1, int A_2)
		{
			bool allowDrop = this.AllowDrop;
			this.AllowDrop = true;
			Point p = new Point(A_1, A_2);
			p = base.PointToScreen(p);
			this.c = true;
			this.d = false;
			Size dragSize = SystemInformation.DragSize;
			this.b = new Rectangle(p.X - dragSize.Width / 2, p.Y - dragSize.Height / 2, dragSize.Width, dragSize.Height);
			base.DoDragDrop(this.b, DragDropEffects.None);
			this.c = false;
			this.AllowDrop = allowDrop;
			return this.d;
		}

		// Token: 0x060017D9 RID: 6105 RVA: 0x0009381C File Offset: 0x00091A1C
		private void f()
		{
			Point position = Cursor.Position;
			int x = base.PointToClient(position).X;
			if (x < this.a.b)
			{
				x = this.a.b;
			}
			if (x == this.a.d)
			{
				return;
			}
			Rectangle rectangle = this.a(this.a.a(), this.a.e);
			Point a_;
			Point a_2;
			if (this.a.d != -1)
			{
				a_ = base.PointToScreen(new Point(this.a.d, rectangle.Top));
				a_2 = base.PointToScreen(new Point(this.a.d, base.ClientRectangle.Bottom));
				JNSDI.a(this, a_, a_2, Color.Black);
			}
			this.a.d = x;
			a_ = base.PointToScreen(new Point(this.a.d, rectangle.Top));
			a_2 = base.PointToScreen(new Point(this.a.d, base.ClientRectangle.Bottom));
			JNSDI.a(this, a_, a_2, Color.Black);
		}

		// Token: 0x060017DA RID: 6106 RVA: 0x00093948 File Offset: 0x00091B48
		private new void a(bool A_1)
		{
			this.a = false;
			Point position = Cursor.Position;
			int x = base.PointToClient(position).X;
			if (x < this.a.b)
			{
				x = this.a.b;
			}
			Rectangle rectangle = this.a(this.a.a(), this.a.e);
			if (this.a.d != -1)
			{
				Point a_ = base.PointToScreen(new Point(this.a.d, rectangle.Top));
				Point a_2 = base.PointToScreen(new Point(this.a.d, base.ClientRectangle.Bottom));
				JNSDI.a(this, a_, a_2, Color.Black);
			}
			if (!A_1)
			{
				if (this.a.a == LayoutItemType.ColumnHeader)
				{
					this.a.a.Width = this.a.a.Width + (x - rectangle.Right + 1);
				}
				else if (this.a.a == LayoutItemType.ColumnSetHeader)
				{
					this.a.a.Width = this.a.a.Width + (x - rectangle.Right + 1);
				}
				this.a();
			}
		}

		// Token: 0x060017DB RID: 6107 RVA: 0x00093A8C File Offset: 0x00091C8C
		protected override void OnQueryContinueDrag(QueryContinueDragEventArgs e)
		{
			if (this.a)
			{
				if (e.Action == DragAction.Continue)
				{
					this.f();
				}
				else
				{
					this.a(e.Action == DragAction.Cancel);
				}
			}
			if (this.c)
			{
				Point position = Cursor.Position;
				if (!this.b.Contains(position))
				{
					e.Action = DragAction.Cancel;
					this.d = true;
				}
				return;
			}
			if (this.b)
			{
				this.b(e);
				return;
			}
			base.OnQueryContinueDrag(e);
		}

		// Token: 0x060017DC RID: 6108 RVA: 0x00093B04 File Offset: 0x00091D04
		private new void a(MouseEventArgs A_1, JNSN A_2)
		{
			if (A_1.Button != MouseButtons.Left)
			{
				return;
			}
			if (this.a(A_1.X, A_1.Y))
			{
				Rectangle rectangle = this.a(A_2.a(), A_2.e);
				if (A_2.a == LayoutItemType.ColumnHeader)
				{
					GridEXColumn gridEXColumn = A_2.a;
					A_2.a.Remove(A_2.a);
					this.a();
					base.Update();
					this.a(A_2, A_1.X - rectangle.X, A_1.Y - rectangle.Y);
					return;
				}
				GridEXFormatStyle gridEXFormatStyle = this.a.b(A_2.a());
				this.AllowDrop = true;
				this.b = true;
				Graphics graphics = base.CreateGraphics();
				this.a = this.a(graphics, A_2, rectangle.Width, rectangle.Height);
				graphics.Dispose();
				base.Update();
				this.a.a(true);
				graphics = this.a.GetGraphics();
				this.a.b = new Point(A_1.X - rectangle.X, A_1.Y - rectangle.Y);
				rectangle.Offset(-rectangle.X, -rectangle.Y);
				A_2.d = false;
				A_2.c = false;
				this.a.p();
				this.a.a(graphics, A_2, gridEXFormatStyle, rectangle, rectangle);
				A_2.d = true;
				gridEXFormatStyle.d();
				DataObject dataObject = new DataObject();
				dataObject.SetData(global::a.a("ᒰᓛᓒᓍᒮᓁᒱᓎᓊᓍᓎᓛᒭᓛᓊᓐ"), false, A_2);
				base.DoDragDrop(dataObject, DragDropEffects.Move);
			}
		}

		// Token: 0x060017DD RID: 6109 RVA: 0x00093CA0 File Offset: 0x00091EA0
		private new JNSP a(Graphics A_1, JNSN A_2, int A_3, int A_4)
		{
			SecurityPermission securityPermission = new SecurityPermission(SecurityPermissionFlag.UnmanagedCode);
			JNSP result;
			try
			{
				securityPermission.Demand();
				result = this.b(A_1, A_2, A_3, A_4);
			}
			catch (SecurityException)
			{
				result = new JNSP(A_1, A_2, A_3, A_4);
			}
			return result;
		}

		// Token: 0x060017DE RID: 6110 RVA: 0x00093CE8 File Offset: 0x00091EE8
		private new JNSP b(Graphics A_1, JNSN A_2, int A_3, int A_4)
		{
			return new JNSAA(A_1, A_2, A_3, A_4);
		}

		// Token: 0x060017DF RID: 6111 RVA: 0x00093CF4 File Offset: 0x00091EF4
		internal new void a(JNSN A_1, int A_2, int A_3)
		{
			Rectangle rectangle = A_1.a();
			GridEXFormatStyle gridEXFormatStyle = this.a.b(A_1.a());
			bool allowDrop = this.AllowDrop;
			this.AllowDrop = true;
			this.b = true;
			Graphics graphics = base.CreateGraphics();
			this.a = this.a(graphics, A_1, rectangle.Width, rectangle.Height);
			graphics.Dispose();
			base.Update();
			this.a.a(true);
			graphics = this.a.GetGraphics();
			this.a.b = new Point(A_2, A_3);
			rectangle.Offset(-rectangle.X, -rectangle.Y);
			this.a.p();
			A_1.d = false;
			this.a.a(graphics, A_1, gridEXFormatStyle, rectangle, rectangle);
			A_1.d = true;
			gridEXFormatStyle.d();
			base.DoDragDrop(A_1, DragDropEffects.Move);
			this.AllowDrop = allowDrop;
		}

		// Token: 0x060017E0 RID: 6112 RVA: 0x00093DE4 File Offset: 0x00091FE4
		private new void a(QueryContinueDragEventArgs A_1)
		{
			Point point = Control.MousePosition;
			this.a.Move();
			point = base.PointToClient(point);
			JNSM jnsm = this.a(point);
			this.a.a = jnsm;
			if (jnsm != null)
			{
				LayoutRowType layoutRowType = jnsm.a;
				if (layoutRowType != LayoutRowType.ColumnHeader)
				{
					this.a.a(false);
					return;
				}
				if (this.a.a.a == LayoutItemType.ColumnHeader)
				{
					this.a.a(jnsm.a == this.a.a.a.Table);
				}
				else
				{
					this.a.a(jnsm.a == this.a.a.a.Table);
				}
				if (this.a.a())
				{
					if (point.X > 0 && point.X < 8)
					{
						if (this.b() > 0)
						{
							this.a.EraseArrows();
							this.a.EraseHeader();
							this.a(this.a - 80);
							base.Update();
							this.a.Move();
						}
					}
					else if (point.X > base.ClientRectangle.Right - 8)
					{
						int num = jnsm.a.b();
						if (num - this.a > base.ClientRectangle.Right)
						{
							this.a.EraseArrows();
							this.a.EraseHeader();
							int num2 = this.a + 80;
							if (num - num2 < base.ClientRectangle.Right)
							{
								num2 = num - base.ClientRectangle.Right;
							}
							this.a(num2);
							base.Update();
							this.a.Move();
						}
					}
					Rectangle rect = Rectangle.Empty;
					this.a.a = -1;
					bool flag = false;
					foreach (object obj in jnsm.a)
					{
						JNSN jnsn = (JNSN)obj;
						rect = this.a(jnsn.a(), jnsn.e);
						if (this.a.a.a == LayoutItemType.ColumnHeader)
						{
							if (jnsn.a == LayoutItemType.EmptyHeader && rect.Contains(point))
							{
								if (jnsn != this.a.a)
								{
									if (jnsn != this.b)
									{
										this.b = jnsn;
										this.a = jnsn.a();
										this.a.EraseHeader();
										base.Invalidate();
										base.Update();
										this.a.Move();
									}
									flag = true;
									break;
								}
								break;
							}
						}
						else if (this.a.a.a == LayoutItemType.ColumnSetHeader && jnsn.a == LayoutItemType.ColumnSetHeader && rect.Contains(point))
						{
							if (jnsn == this.a.a)
							{
								break;
							}
							if (point.X - rect.X > rect.Right - point.X)
							{
								rect = new Rectangle(rect.Right, rect.Top, 0, rect.Height);
								this.a.a = jnsn.a.Position + 1;
								break;
							}
							rect = new Rectangle(rect.Left, rect.Top, 0, rect.Height);
							this.a.a = jnsn.a.Position;
							break;
						}
					}
					if (this.a.a != -1)
					{
						Rectangle rectangle = this.a(this.a.a.a(), this.a.a.e);
						if ((rect.X != rectangle.X && rect.X != rectangle.Right) || rect.Y != rectangle.Y)
						{
							if (rect.X < 0)
							{
								rect.X = 0;
							}
							if (rect.X > base.ClientRectangle.Right)
							{
								rect.X = base.ClientRectangle.Right;
							}
							rect.Location = base.PointToScreen(rect.Location);
							this.a.DrawArrows(rect);
						}
						else
						{
							this.a.EraseArrows();
						}
					}
					else
					{
						this.a.EraseArrows();
					}
					if (!flag && this.b != null)
					{
						this.b = null;
						this.a = Rectangle.Empty;
						this.a.EraseHeader();
						base.Invalidate();
						base.Update();
						this.a.Move();
						return;
					}
				}
			}
			else
			{
				this.a.a(false);
			}
		}

		// Token: 0x060017E1 RID: 6113 RVA: 0x000942C8 File Offset: 0x000924C8
		private new void b(QueryContinueDragEventArgs A_1)
		{
			if (A_1.Action == DragAction.Continue)
			{
				if (this.a != null)
				{
					this.a(A_1);
					return;
				}
			}
			else
			{
				base.PointToClient(Cursor.Position);
				if (this.a != null)
				{
					this.a.EraseArrows();
					this.a.EraseHeader();
					if (A_1.Action == DragAction.Drop && this.a.a() && this.a.a != null && (this.a.a != -1 || this.b != null) && this.a.a.a == LayoutRowType.ColumnHeader)
					{
						if (this.a.a.a == LayoutItemType.ColumnSetHeader)
						{
							if (this.a.a <= this.a.a.a.Position)
							{
								this.a.a.a.Position = this.a.a;
							}
							else
							{
								this.a.a.a.Position = this.a.a - 1;
							}
							this.a.a.a.Visible = true;
						}
						else if (this.b != null)
						{
							this.b.a.Add(this.a.a.a, this.b.c, this.b.b);
							this.a(this.a.a.a);
						}
					}
					this.a.Dispose();
					this.a = null;
					this.a();
					this.OnHeaderDragged(EventArgs.Empty);
				}
			}
		}

		// Token: 0x060017E2 RID: 6114 RVA: 0x00094481 File Offset: 0x00092681
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal void c(EventHandler A_1)
		{
			this.b = (EventHandler)Delegate.Combine(this.b, A_1);
		}

		// Token: 0x060017E3 RID: 6115 RVA: 0x0009449A File Offset: 0x0009269A
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal void d(EventHandler A_1)
		{
			this.b = (EventHandler)Delegate.Remove(this.b, A_1);
		}

		// Token: 0x060017E4 RID: 6116 RVA: 0x000944B3 File Offset: 0x000926B3
		protected virtual void OnHeaderDragged(EventArgs e)
		{
			if (this.b != null)
			{
				this.b(this, e);
			}
		}

		// Token: 0x060017E5 RID: 6117 RVA: 0x000944CC File Offset: 0x000926CC
		private new Rectangle a(Rectangle A_1, bool A_2)
		{
			if (this.RightToLeft == RightToLeft.No)
			{
				if (A_2)
				{
					A_1.Offset(-this.a, 0);
				}
				return A_1;
			}
			int num;
			if (this.b < base.ClientRectangle.Width)
			{
				num = base.ClientRectangle.Width;
			}
			else
			{
				num = this.b;
			}
			num += base.ClientRectangle.Left;
			int num2 = num - A_1.Right;
			num2 += this.b;
			if (A_2)
			{
				num2 -= this.a;
			}
			A_1.X = num2;
			return A_1;
		}

		// Token: 0x060017E6 RID: 6118 RVA: 0x00094560 File Offset: 0x00092760
		private new void a(Graphics A_1, Rectangle A_2)
		{
			A_1.DrawLine(SystemPens.WindowFrame, A_2.Left, A_2.Bottom - 1, A_2.Right - 1, A_2.Bottom - 1);
			A_1.DrawLine(SystemPens.WindowFrame, A_2.Right - 1, A_2.Top, A_2.Right - 1, A_2.Bottom - 1);
			A_2.Width--;
			A_2.Height--;
			Brush brush = new SolidBrush(JNSDI.a(Color.White, SystemColors.Control, 0.75f));
			A_1.FillRectangle(brush, A_2);
			brush.Dispose();
		}

		// Token: 0x060017E7 RID: 6119 RVA: 0x00094610 File Offset: 0x00092810
		protected override void OnMouseMove(MouseEventArgs e)
		{
			JNSN jnsn = this.b(e.X, e.Y);
			if (jnsn != null)
			{
				this.a(Cursors.VSplit, true);
				return;
			}
			this.a(null, false);
		}

		// Token: 0x060017E8 RID: 6120 RVA: 0x00094648 File Offset: 0x00092848
		private new JNSN b(int A_1, int A_2)
		{
			Point pt = new Point(A_1, A_2);
			foreach (object obj in this.a.a)
			{
				JNSN jnsn = (JNSN)obj;
				Rectangle rectangle = this.a(jnsn.a(), jnsn.e);
				if (jnsn.a == LayoutItemType.ColumnHeader || jnsn.a == LayoutItemType.ColumnSetHeader)
				{
					Rectangle rectangle2 = new Rectangle(rectangle.Right - 3, rectangle.Top, 5, rectangle.Height);
					if (rectangle2.Contains(pt) && (jnsn.a == LayoutItemType.ColumnHeader || jnsn.a == LayoutItemType.ColumnSetHeader))
					{
						return jnsn;
					}
				}
			}
			return null;
		}

		// Token: 0x060017E9 RID: 6121 RVA: 0x0009471C File Offset: 0x0009291C
		private new void a(Cursor A_1, bool A_2)
		{
			if (this.Cursor != A_1)
			{
				if (A_1 == null)
				{
					if (this.a == null)
					{
						this.Cursor = Cursors.Default;
						return;
					}
					this.Cursor = this.a;
					this.a = null;
					return;
				}
				else
				{
					if (A_2)
					{
						this.a = this.Cursor;
					}
					this.Cursor = A_1;
				}
			}
		}

		// Token: 0x0400092A RID: 2346
		private new GridEX a;

		// Token: 0x0400092B RID: 2347
		private new GridEXTable a;

		// Token: 0x0400092C RID: 2348
		private new JNSM a;

		// Token: 0x0400092D RID: 2349
		private new int a;

		// Token: 0x0400092E RID: 2350
		private new int b;

		// Token: 0x0400092F RID: 2351
		private new object a;

		// Token: 0x04000930 RID: 2352
		private new Rectangle a;

		// Token: 0x04000931 RID: 2353
		private new EventHandler a;

		// Token: 0x04000932 RID: 2354
		private new JNSDK a;

		// Token: 0x04000933 RID: 2355
		private new JNSN a;

		// Token: 0x04000934 RID: 2356
		private new bool a;

		// Token: 0x04000935 RID: 2357
		private new JNSP a;

		// Token: 0x04000936 RID: 2358
		private new bool b;

		// Token: 0x04000937 RID: 2359
		private bool c;

		// Token: 0x04000938 RID: 2360
		private new bool d;

		// Token: 0x04000939 RID: 2361
		private new Rectangle b;

		// Token: 0x0400093A RID: 2362
		private new JNSN b;

		// Token: 0x0400093B RID: 2363
		private new EventHandler b;

		// Token: 0x0400093C RID: 2364
		private new Cursor a;
	}
}
