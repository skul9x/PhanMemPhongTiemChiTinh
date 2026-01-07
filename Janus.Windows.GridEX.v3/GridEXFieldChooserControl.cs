using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.Common;
using Janus.Windows.GridEX.EditControls;
using Janus.Windows.GridEX.Internal;

namespace Janus.Windows.GridEX
{
	// Token: 0x020000A2 RID: 162
	public class GridEXFieldChooserControl : Control, JNSQ, JNSB, ISupportVisualStyles
	{
		// Token: 0x0600126C RID: 4716 RVA: 0x000769DB File Offset: 0x00074BDB
		public GridEXFieldChooserControl()
		{
			base.SetStyle(ControlStyles.SupportsTransparentBackColor, false);
			base.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
			this.a();
		}

		// Token: 0x0600126D RID: 4717 RVA: 0x00076A01 File Offset: 0x00074C01
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				this.VisualStyleManager = null;
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600126E RID: 4718 RVA: 0x00076A14 File Offset: 0x00074C14
		private void a()
		{
			this.a = new ControlStyle(this);
			this.a = new JNSDR(ScrollBarType.Vertical);
			this.a.a(new EventHandler(this.a));
			this.a.a(new ScrollEventHandler(this.a));
			this.a.a = this.a;
			this.a.Visible = this.a;
			base.Controls.Add(this.a);
			this.a = HeaderOrder.Alphabetical;
			this.a = new GridEXFormatStyle();
			this.b = true;
			this.a = VisualStyle.Default;
			base.BackColor = SystemColors.Window;
			this.a = BorderStyle.SunkenLight3D;
		}

		// Token: 0x0600126F RID: 4719 RVA: 0x00076ACC File Offset: 0x00074CCC
		private void a(object A_1, ScrollEventArgs A_2)
		{
			if (A_2.Type == ScrollEventType.ThumbTrack)
			{
				this.a.e(A_2.NewValue);
				this.a(A_1, EventArgs.Empty);
			}
		}

		// Token: 0x06001270 RID: 4720 RVA: 0x00076AF4 File Offset: 0x00074CF4
		private void a(object A_1, EventArgs A_2)
		{
			this.b(this.a.g());
		}

		// Token: 0x170003BF RID: 959
		// (get) Token: 0x06001271 RID: 4721 RVA: 0x00076B07 File Offset: 0x00074D07
		// (set) Token: 0x06001272 RID: 4722 RVA: 0x00076B35 File Offset: 0x00074D35
		public new Color BackColor
		{
			get
			{
				if (this.o() != null && base.BackColor == SystemColors.Window)
				{
					return this.o().WindowColor;
				}
				return base.BackColor;
			}
			set
			{
				base.BackColor = value;
			}
		}

		// Token: 0x06001273 RID: 4723 RVA: 0x00076B3E File Offset: 0x00074D3E
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeBackColor()
		{
			return base.BackColor != SystemColors.Window;
		}

		// Token: 0x06001274 RID: 4724 RVA: 0x00076B50 File Offset: 0x00074D50
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new void ResetBackColor()
		{
			this.BackColor = SystemColors.Window;
		}

		// Token: 0x170003C0 RID: 960
		// (get) Token: 0x06001275 RID: 4725 RVA: 0x00076B5D File Offset: 0x00074D5D
		// (set) Token: 0x06001276 RID: 4726 RVA: 0x00076B65 File Offset: 0x00074D65
		[DefaultValue(HeaderOrder.Alphabetical)]
		public HeaderOrder HeaderOrder
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(HeaderOrder), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.a != value)
				{
					this.a = value;
					this.g();
				}
			}
		}

		// Token: 0x170003C1 RID: 961
		// (get) Token: 0x06001277 RID: 4727 RVA: 0x00076B9A File Offset: 0x00074D9A
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public GridEXFormatStyle HeaderStyle
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x06001278 RID: 4728 RVA: 0x00076BA4 File Offset: 0x00074DA4
		private GridEXFormatStyle b()
		{
			if (this.Table != null)
			{
				GridEXFormatStyle gridEXFormatStyle = this.a.b(this.Table);
				return gridEXFormatStyle.a(this.a);
			}
			return new GridEXFormatStyle(this.a);
		}

		// Token: 0x06001279 RID: 4729 RVA: 0x00076BE5 File Offset: 0x00074DE5
		private JNSN c()
		{
			return this.a;
		}

		// Token: 0x0600127A RID: 4730 RVA: 0x00076BF0 File Offset: 0x00074DF0
		private void a(JNSN A_1)
		{
			if (this.a != A_1)
			{
				if (this.a != null)
				{
					this.a.d = false;
					base.Invalidate();
				}
				this.a = A_1;
				if (this.a != null)
				{
					this.a.d = true;
					base.Invalidate();
				}
			}
		}

		// Token: 0x0600127B RID: 4731 RVA: 0x00076C41 File Offset: 0x00074E41
		private JNSN d()
		{
			return this.b;
		}

		// Token: 0x0600127C RID: 4732 RVA: 0x00076C4C File Offset: 0x00074E4C
		private void b(JNSN A_1)
		{
			if (this.b != A_1)
			{
				if (this.b != null)
				{
					this.b.c = false;
					base.Invalidate();
				}
				this.b = A_1;
				if (this.b != null)
				{
					this.b.c = true;
					base.Invalidate();
				}
			}
		}

		// Token: 0x0600127D RID: 4733 RVA: 0x00076CA0 File Offset: 0x00074EA0
		private JNSN a(int A_1, int A_2)
		{
			if (this.a != null)
			{
				for (int i = 0; i < this.a.a.Count; i++)
				{
					Rectangle rectangle = this.a(i);
					if (!rectangle.IsEmpty && rectangle.Contains(A_1, A_2))
					{
						return (JNSN)this.a.a[i];
					}
				}
			}
			return null;
		}

		// Token: 0x0600127E RID: 4734 RVA: 0x00076D04 File Offset: 0x00074F04
		protected override void OnResize(EventArgs e)
		{
			base.OnResize(e);
			this.l();
		}

		// Token: 0x0600127F RID: 4735 RVA: 0x00076D13 File Offset: 0x00074F13
		protected override void OnMouseLeave(EventArgs e)
		{
			this.b(null);
		}

		// Token: 0x06001280 RID: 4736 RVA: 0x00076D1C File Offset: 0x00074F1C
		protected override void OnMouseMove(MouseEventArgs e)
		{
			base.OnMouseMove(e);
			if (e.Button == MouseButtons.None)
			{
				this.b(this.a(e.X, e.Y));
				return;
			}
			if (this.c() != null && this.a != null && this.c() != null && !this.a.Contains(e.X, e.Y))
			{
				Rectangle rectangle = this.a(this.a.a.IndexOf(this.a));
				((JNSBY)this.a).StartDrag(this.a, e.X - rectangle.X, e.Y - rectangle.Y);
			}
		}

		// Token: 0x06001281 RID: 4737 RVA: 0x00076DCC File Offset: 0x00074FCC
		protected override void OnMouseDown(MouseEventArgs e)
		{
			base.OnMouseDown(e);
			if (e.Button == MouseButtons.Left)
			{
				this.a(this.a(e.X, e.Y));
				this.a = new Rectangle(e.X - SystemInformation.DragSize.Width / 2, e.Y - SystemInformation.DragSize.Height / 2, SystemInformation.DragSize.Width, SystemInformation.DragSize.Height);
			}
		}

		// Token: 0x06001282 RID: 4738 RVA: 0x00076E56 File Offset: 0x00075056
		protected override void OnMouseUp(MouseEventArgs e)
		{
			this.a(null);
			this.a = Rectangle.Empty;
			base.OnMouseUp(e);
		}

		// Token: 0x06001283 RID: 4739 RVA: 0x00076E74 File Offset: 0x00075074
		protected override void OnPaint(PaintEventArgs e)
		{
			GridEXTable table = this.Table;
			Brush brush = new SolidBrush(this.BackColor);
			e.Graphics.FillRectangle(brush, base.ClientRectangle);
			brush.Dispose();
			if (table != null && this.a != null && !this.a.IsDisposed && this.a != null)
			{
				GridEXFormatStyle a_ = this.b();
				for (int i = this.b; i < this.a.a.Count; i++)
				{
					JNSN a_2 = (JNSN)this.a.a[i];
					Rectangle rectangle = this.a(i);
					if (!rectangle.IsEmpty)
					{
						this.a.a(e.Graphics, a_2, a_, rectangle, rectangle);
					}
				}
			}
			this.ControlStyle.a(e.Graphics, base.ClientRectangle, this.a, base.Enabled);
		}

		// Token: 0x170003C2 RID: 962
		// (get) Token: 0x06001284 RID: 4740 RVA: 0x00076F5C File Offset: 0x0007515C
		// (set) Token: 0x06001285 RID: 4741 RVA: 0x00076F64 File Offset: 0x00075164
		[DefaultValue(null)]
		public GridEX GridEX
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					if (this.a != null)
					{
						((JNSBY)this.a).RemoveListener(this);
						this.a.Disposed -= this.b;
					}
					this.a = value;
					if (this.a != null)
					{
						((JNSBY)this.a).AddListener(this);
						this.a.Disposed += this.b;
					}
					if (this.a != null && this.a.GridEX != this.a)
					{
						this.Table = null;
					}
					this.a.a = this.ControlStyle;
					this.e();
				}
			}
		}

		// Token: 0x06001286 RID: 4742 RVA: 0x00077013 File Offset: 0x00075213
		private void b(object A_1, EventArgs A_2)
		{
			this.GridEX = null;
		}

		// Token: 0x170003C3 RID: 963
		// (get) Token: 0x06001287 RID: 4743 RVA: 0x0007701C File Offset: 0x0007521C
		// (set) Token: 0x06001288 RID: 4744 RVA: 0x00077044 File Offset: 0x00075244
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public GridEXTable Table
		{
			get
			{
				if (this.a != null)
				{
					return this.a;
				}
				if (this.a == null)
				{
					return null;
				}
				return this.a.RootTable;
			}
			set
			{
				if (value != null && this.a != null && value.GridEX != this.a)
				{
					throw new InvalidOperationException(global::a.a("ᒽᓊᓋᓕᓎᒉᓖᓞᓜᓝᒉᓋᓎᓕᓘᓗᓐᒉᓝᓘᒉᓝᓑᓎᒉᒰᓛᓒᓍᒮᓁᒉᓌᓘᓗᓝᓛᓘᓕᒉᓝᓑᓊᓝᒉᓏᓒᓎᓕᓍᒉᓌᓑᓘᓘᓜᓎᓛᒉᓒᓜᒉᓊᓜᓜᓘᓌᓒᓊᓝᓎᓍᒉᓝᓘᒗ"));
				}
				if (this.a != value)
				{
					if (this.a == null && value != null)
					{
						this.GridEX = value.GridEX;
					}
					this.a = value;
					this.e();
				}
			}
		}

		// Token: 0x06001289 RID: 4745 RVA: 0x000770A7 File Offset: 0x000752A7
		private void e()
		{
			this.b = 0;
			this.g();
		}

		// Token: 0x0600128A RID: 4746 RVA: 0x000770B8 File Offset: 0x000752B8
		protected override void OnDoubleClick(EventArgs e)
		{
			base.OnDoubleClick(e);
			Point p = Cursor.Position;
			p = base.PointToClient(p);
			JNSN jnsn = this.a(p.X, p.Y);
			if (jnsn != null)
			{
				if (jnsn.a != null)
				{
					jnsn.a.Visible = true;
					return;
				}
				if (jnsn.a != null)
				{
					jnsn.a.Visible = true;
					return;
				}
				if (jnsn.a != null)
				{
					this.Table.Groups.Add(jnsn.a);
				}
			}
		}

		// Token: 0x0600128B RID: 4747 RVA: 0x0007713C File Offset: 0x0007533C
		private bool a(GridEXCustomGroup A_1)
		{
			if (!A_1.ShowInFieldChooser)
			{
				return false;
			}
			if (this.Table != null)
			{
				foreach (object obj in this.Table.Groups)
				{
					GridEXGroup gridEXGroup = (GridEXGroup)obj;
					if (gridEXGroup.CustomGroup == A_1)
					{
						return false;
					}
				}
				return true;
			}
			return false;
		}

		// Token: 0x0600128C RID: 4748 RVA: 0x000771B8 File Offset: 0x000753B8
		private ArrayList a(GridEXTable A_1)
		{
			ArrayList arrayList = new ArrayList();
			int objectType = 0;
			bool flag = true;
			if (A_1 != null && A_1.CellLayoutMode == CellLayoutMode.UseColumnSets)
			{
				flag = false;
			}
			if (flag)
			{
				objectType = 0;
				using (IEnumerator enumerator = A_1.Columns.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						GridEXColumn gridEXColumn = (GridEXColumn)obj;
						if (gridEXColumn.ShowInFieldChooser && !gridEXColumn.a())
						{
							arrayList.Add(gridEXColumn);
						}
					}
					goto IL_CB;
				}
			}
			objectType = 1;
			foreach (object obj2 in A_1.ColumnSets)
			{
				GridEXColumnSet gridEXColumnSet = (GridEXColumnSet)obj2;
				if (gridEXColumnSet.ShowInFieldChooser && !gridEXColumnSet.Visible)
				{
					arrayList.Add(gridEXColumnSet);
				}
			}
			IL_CB:
			arrayList.Sort(new JNSR(objectType, this.a));
			for (int i = A_1.CustomGroups.Count - 1; i >= 0; i--)
			{
				GridEXCustomGroup gridEXCustomGroup = A_1.CustomGroups[i];
				if (this.a(gridEXCustomGroup))
				{
					arrayList.Add(gridEXCustomGroup);
				}
			}
			return arrayList;
		}

		// Token: 0x0600128D RID: 4749 RVA: 0x00077300 File Offset: 0x00075500
		private int f()
		{
			if (this.a > 0)
			{
				return base.ClientRectangle.Height / this.a;
			}
			return 0;
		}

		// Token: 0x0600128E RID: 4750 RVA: 0x00077330 File Offset: 0x00075530
		private void g()
		{
			if (base.IsDisposed || base.Disposing)
			{
				return;
			}
			GridEXTable table = this.Table;
			int num = 0;
			int num2 = 0;
			if (table != null && this.a != null && !this.a.IsDisposed)
			{
				Graphics graphics = base.CreateGraphics();
				this.a = new JNSM(LayoutRowType.ColumnHeader, table);
				GridEXFormatStyle a_ = this.b();
				if (table.CellLayoutMode == CellLayoutMode.UseColumns)
				{
					ArrayList arrayList = this.a(table);
					num = this.b.Y - 1;
					this.a = table.a(graphics, a_, true);
					using (IEnumerator enumerator = arrayList.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							object obj = enumerator.Current;
							num2++;
							Rectangle rectangle = new Rectangle(this.b.X, num, this.b.Width, this.a);
							JNSN jnsn = null;
							GridEXColumn gridEXColumn = obj as GridEXColumn;
							if (gridEXColumn != null)
							{
								jnsn = new JNSN(LayoutItemType.ColumnHeader, this.a, gridEXColumn);
							}
							else if (obj is GridEXCustomGroup)
							{
								jnsn = new JNSN(LayoutItemType.GroupByBoxHeader, this.a, null);
								jnsn.a = new GridEXGroup(obj as GridEXCustomGroup);
							}
							jnsn.j = false;
							jnsn.b = BorderFlags.Bottom;
							if (this.a)
							{
								if (this.RightToLeft == RightToLeft.No)
								{
									jnsn.b |= BorderFlags.Right;
								}
								else
								{
									jnsn.b |= BorderFlags.Left;
								}
							}
							jnsn.a = rectangle;
							num += this.a;
							this.a.a.Add(jnsn);
						}
						goto IL_2E5;
					}
				}
				ArrayList arrayList2 = this.a(table);
				num = this.b.Y - 1;
				this.a = table.a(graphics, a_);
				foreach (object obj2 in arrayList2)
				{
					num2++;
					Rectangle rectangle2 = new Rectangle(this.b.X, num, this.b.Width, this.a);
					JNSN jnsn2 = null;
					GridEXColumnSet gridEXColumnSet = obj2 as GridEXColumnSet;
					if (gridEXColumnSet != null)
					{
						jnsn2 = new JNSN(LayoutItemType.ColumnSetHeader, this.a, null);
						jnsn2.a = gridEXColumnSet;
					}
					else if (obj2 is GridEXCustomGroup)
					{
						jnsn2 = new JNSN(LayoutItemType.GroupByBoxHeader, this.a, null);
						jnsn2.a = new GridEXGroup(obj2 as GridEXCustomGroup);
					}
					jnsn2.j = false;
					jnsn2.b = BorderFlags.Bottom;
					if (this.a)
					{
						if (this.RightToLeft == RightToLeft.No)
						{
							jnsn2.b |= BorderFlags.Right;
						}
						else
						{
							jnsn2.b |= BorderFlags.Left;
						}
					}
					jnsn2.a = rectangle2;
					num += this.a;
					this.a.a.Add(jnsn2);
				}
				IL_2E5:
				graphics.Dispose();
			}
			if (num <= base.ClientRectangle.Height)
			{
				this.a(false);
			}
			else
			{
				this.a(true);
				this.a(0, num2 - 1, this.f(), this.b);
			}
			base.Invalidate();
		}

		// Token: 0x0600128F RID: 4751 RVA: 0x00077684 File Offset: 0x00075884
		internal void a(int A_1, int A_2, int A_3, int A_4)
		{
			try
			{
				this.a.c(A_1);
				this.a.d(A_2);
				if (A_3 > 0)
				{
					this.a.b(A_3);
				}
				else
				{
					this.a.b(1);
				}
				this.a.e(A_4);
			}
			catch
			{
			}
		}

		// Token: 0x170003C4 RID: 964
		// (get) Token: 0x06001290 RID: 4752 RVA: 0x000776EC File Offset: 0x000758EC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public ControlStyle ControlStyle
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x06001291 RID: 4753 RVA: 0x000776F4 File Offset: 0x000758F4
		private Rectangle a(int A_1)
		{
			if (A_1 < this.b)
			{
				return Rectangle.Empty;
			}
			if (A_1 >= this.a.a.Count)
			{
				return Rectangle.Empty;
			}
			int y = ((JNSN)this.a.a[this.b]).a.Y;
			Rectangle result = ((JNSN)this.a.a[A_1]).a;
			result.Offset(0, -y);
			return result;
		}

		// Token: 0x06001292 RID: 4754 RVA: 0x00077776 File Offset: 0x00075976
		private int h()
		{
			if (this.a == null)
			{
				return 0;
			}
			return this.a.a.Count;
		}

		// Token: 0x06001293 RID: 4755 RVA: 0x00077792 File Offset: 0x00075992
		private int i()
		{
			return this.b;
		}

		// Token: 0x06001294 RID: 4756 RVA: 0x0007779A File Offset: 0x0007599A
		private void b(int A_1)
		{
			if (A_1 < 0)
			{
				A_1 = 0;
			}
			if (A_1 >= this.h())
			{
				A_1 = this.h() - 1;
			}
			if (A_1 != this.b)
			{
				this.b = A_1;
				this.g();
			}
		}

		// Token: 0x170003C5 RID: 965
		// (get) Token: 0x06001295 RID: 4757 RVA: 0x000777CC File Offset: 0x000759CC
		// (set) Token: 0x06001296 RID: 4758 RVA: 0x000777D4 File Offset: 0x000759D4
		[DefaultValue(BorderStyle.SunkenLight3D)]
		public BorderStyle BorderStyle
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(BorderStyle), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.a != value)
				{
					this.a = value;
					this.l();
				}
			}
		}

		// Token: 0x06001297 RID: 4759 RVA: 0x00077809 File Offset: 0x00075A09
		private bool j()
		{
			return this.a;
		}

		// Token: 0x06001298 RID: 4760 RVA: 0x00077811 File Offset: 0x00075A11
		private void a(bool A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				this.a.Visible = A_1;
				this.l();
			}
		}

		// Token: 0x06001299 RID: 4761 RVA: 0x00077838 File Offset: 0x00075A38
		private void k()
		{
			if (this.n() != VisualStyle.Standard)
			{
				this.c = 1;
			}
			else if (this.UseThemes)
			{
				this.c = 2;
			}
			else
			{
				switch (this.a)
				{
				case BorderStyle.Flat:
				case BorderStyle.RaisedLight3D:
				case BorderStyle.SunkenLight3D:
					this.c = 1;
					break;
				case BorderStyle.Raised:
				case BorderStyle.Sunken:
					this.c = 2;
					break;
				}
			}
			if (this.a == BorderStyle.None)
			{
				this.c = 0;
			}
		}

		// Token: 0x0600129A RID: 4762 RVA: 0x000778AC File Offset: 0x00075AAC
		private void l()
		{
			JanusColorScheme janusColorScheme = this.q();
			if (this.a != null && this.a.a() != janusColorScheme)
			{
				this.a.a(janusColorScheme);
				this.a.d();
				this.a.a().b();
			}
			this.a.a(this.UseThemes);
			this.k();
			Rectangle clientRectangle = base.ClientRectangle;
			clientRectangle.Inflate(-this.c, -this.c);
			if (this.j())
			{
				if (this.RightToLeft == RightToLeft.Yes)
				{
					clientRectangle.X += SystemInformation.VerticalScrollBarWidth;
				}
				clientRectangle.Width -= SystemInformation.VerticalScrollBarWidth;
			}
			this.a(clientRectangle);
			base.Invalidate(true);
		}

		// Token: 0x0600129B RID: 4763 RVA: 0x00077975 File Offset: 0x00075B75
		private void a(Rectangle A_1)
		{
			if (this.b != A_1)
			{
				this.b = A_1;
				this.m();
			}
		}

		// Token: 0x0600129C RID: 4764 RVA: 0x00077994 File Offset: 0x00075B94
		private void m()
		{
			if (this.RightToLeft == RightToLeft.Yes)
			{
				this.a.Bounds = new Rectangle(this.b.Left - SystemInformation.VerticalScrollBarWidth, this.b.Y, SystemInformation.VerticalScrollBarWidth, this.b.Height);
			}
			else
			{
				this.a.Bounds = new Rectangle(this.b.Right, this.b.Y, SystemInformation.VerticalScrollBarWidth, this.b.Height);
			}
			this.g();
		}

		// Token: 0x170003C6 RID: 966
		// (get) Token: 0x0600129D RID: 4765 RVA: 0x00077A24 File Offset: 0x00075C24
		// (set) Token: 0x0600129E RID: 4766 RVA: 0x00077A2C File Offset: 0x00075C2C
		public VisualStyle VisualStyle
		{
			get
			{
				return this.n();
			}
			set
			{
				if (!Enum.IsDefined(typeof(VisualStyle), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value == VisualStyle.Default)
				{
					value = VisualStyle.Standard;
				}
				if (this.a != value)
				{
					this.a = value;
					this.l();
				}
			}
		}

		// Token: 0x0600129F RID: 4767 RVA: 0x00077A67 File Offset: 0x00075C67
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeVisualStyle()
		{
			return this.a == VisualStyle.Standard;
		}

		// Token: 0x060012A0 RID: 4768 RVA: 0x00077A72 File Offset: 0x00075C72
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetVisualStyle()
		{
			this.VisualStyle = VisualStyle.Standard;
		}

		// Token: 0x170003C7 RID: 967
		// (get) Token: 0x060012A1 RID: 4769 RVA: 0x00077A7B File Offset: 0x00075C7B
		// (set) Token: 0x060012A2 RID: 4770 RVA: 0x00077A97 File Offset: 0x00075C97
		public bool UseThemes
		{
			get
			{
				if (this.o() == null)
				{
					return this.b;
				}
				return this.o().UseThemes;
			}
			set
			{
				if (this.b != value)
				{
					this.b = value;
					this.l();
				}
			}
		}

		// Token: 0x060012A3 RID: 4771 RVA: 0x00077AAF File Offset: 0x00075CAF
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeUseThemes()
		{
			return !this.b;
		}

		// Token: 0x060012A4 RID: 4772 RVA: 0x00077ABA File Offset: 0x00075CBA
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetUseThemes()
		{
			this.UseThemes = true;
		}

		// Token: 0x060012A5 RID: 4773 RVA: 0x00077AC3 File Offset: 0x00075CC3
		private VisualStyle n()
		{
			if (this.o() != null)
			{
				return JNSDI.a(this.o().VisualStyle);
			}
			return this.a;
		}

		// Token: 0x170003C8 RID: 968
		// (get) Token: 0x060012A6 RID: 4774 RVA: 0x00077AE4 File Offset: 0x00075CE4
		// (set) Token: 0x060012A7 RID: 4775 RVA: 0x00077AF1 File Offset: 0x00075CF1
		[Description("Specifies the color scheme used when VisualStyle of the control is Office2007.")]
		[Localizable(false)]
		public Office2007ColorScheme Office2007ColorScheme
		{
			get
			{
				return this.ControlStyle.a();
			}
			set
			{
				if (!Enum.IsDefined(typeof(Office2007ColorScheme), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value != this.Office2007ColorScheme)
				{
					this.a.a(value);
					this.l();
				}
			}
		}

		// Token: 0x060012A8 RID: 4776 RVA: 0x00077B2B File Offset: 0x00075D2B
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeOffice2007ColorScheme()
		{
			return this.Office2007ColorScheme != Office2007ColorScheme.Default;
		}

		// Token: 0x060012A9 RID: 4777 RVA: 0x00077B39 File Offset: 0x00075D39
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetOffice2007ColorScheme()
		{
			this.Office2007ColorScheme = Office2007ColorScheme.Default;
		}

		// Token: 0x170003C9 RID: 969
		// (get) Token: 0x060012AA RID: 4778 RVA: 0x00077B42 File Offset: 0x00075D42
		// (set) Token: 0x060012AB RID: 4779 RVA: 0x00077B50 File Offset: 0x00075D50
		[Localizable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public Color Office2007CustomColor
		{
			get
			{
				return this.a.c();
			}
			set
			{
				if (!value.IsEmpty && value.A < 255)
				{
					throw new ArgumentException(global::a.a("ᒸᓏᓏᓒᓌᓎᒛᒙᒙᒠᒬᓞᓜᓝᓘᓖᒬᓘᓕᓘᓛᒉᓙᓛᓘᓙᓎᓛᓝᓢᒉᓌᓊᓗᒉᓗᓘᓝᒉᓌᓘᓗᓝᓊᓒᓗᒉᓜᓎᓖᓒᓝᓛᓊᓗᓜᓙᓊᓛᓎᓗᓝᒉᓌᓘᓕᓘᓛᓜᒗ"));
				}
				if (this.Office2007CustomColor != value)
				{
					this.a.g(value);
					this.l();
				}
			}
		}

		// Token: 0x060012AC RID: 4780 RVA: 0x00077BA4 File Offset: 0x00075DA4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeOffice2007CustomColor()
		{
			return !this.Office2007CustomColor.IsEmpty;
		}

		// Token: 0x060012AD RID: 4781 RVA: 0x00077BC2 File Offset: 0x00075DC2
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetOffice2007CustomColor()
		{
			this.Office2007CustomColor = Color.Empty;
		}

		// Token: 0x060012AE RID: 4782 RVA: 0x00077BCF File Offset: 0x00075DCF
		private JanusColorScheme o()
		{
			return this.a;
		}

		// Token: 0x060012AF RID: 4783 RVA: 0x00077BD7 File Offset: 0x00075DD7
		private void a(JanusColorScheme A_1)
		{
			this.a = A_1;
			this.p();
		}

		// Token: 0x060012B0 RID: 4784 RVA: 0x00077BE6 File Offset: 0x00075DE6
		private void p()
		{
			this.a.a(this.a);
			this.a.d();
			this.l();
		}

		// Token: 0x060012B1 RID: 4785 RVA: 0x00077C0A File Offset: 0x00075E0A
		private JanusColorScheme q()
		{
			if (this.a != null)
			{
				return this.a.ColorSchemes[this.a];
			}
			return null;
		}

		// Token: 0x060012B2 RID: 4786 RVA: 0x00077C2C File Offset: 0x00075E2C
		private void a(object A_1, ColorSchemeChangedEventArgs A_2)
		{
			this.a(this.q());
		}

		// Token: 0x170003CA RID: 970
		// (get) Token: 0x060012B3 RID: 4787 RVA: 0x00077C3A File Offset: 0x00075E3A
		Font JNSB.ControlStyleFont
		{
			get
			{
				return this.Font;
			}
		}

		// Token: 0x060012B4 RID: 4788 RVA: 0x00077C44 File Offset: 0x00075E44
		JNSDD JNSB.GetDrawingStyle(GridStyleArea area)
		{
			if (this.a != null)
			{
				bool useCompatibleTextRendering = this.a.UseCompatibleTextRendering;
			}
			JNSDD jnsdd = new JNSDD(this.o(), true);
			jnsdd.b = (this.UseThemes && JNSEF.a());
			jnsdd.a(this.VisualStyle);
			jnsdd.a(this.Office2007ColorScheme);
			jnsdd.a(this.Office2007CustomColor);
			return jnsdd;
		}

		// Token: 0x060012B5 RID: 4789 RVA: 0x00077CAD File Offset: 0x00075EAD
		ImageList JNSB.GetImageList()
		{
			return null;
		}

		// Token: 0x170003CB RID: 971
		// (get) Token: 0x060012B6 RID: 4790 RVA: 0x00077CB0 File Offset: 0x00075EB0
		bool JNSB.IsRightToLeft
		{
			get
			{
				return this.RightToLeft == RightToLeft.Yes;
			}
		}

		// Token: 0x060012B7 RID: 4791 RVA: 0x00077CBB File Offset: 0x00075EBB
		void JNSB.OnControlStyleChanged()
		{
			this.l();
		}

		// Token: 0x170003CC RID: 972
		// (get) Token: 0x060012B8 RID: 4792 RVA: 0x00077CC3 File Offset: 0x00075EC3
		// (set) Token: 0x060012B9 RID: 4793 RVA: 0x00077CCC File Offset: 0x00075ECC
		[DefaultValue(null)]
		public VisualStyleManager VisualStyleManager
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					if (this.a != null)
					{
						this.a.ColorSchemeChanged -= this.a;
					}
					this.a = value;
					if (this.a != null)
					{
						this.a.ColorSchemeChanged += this.a;
					}
					this.a(this.q());
				}
			}
		}

		// Token: 0x170003CD RID: 973
		// (get) Token: 0x060012BA RID: 4794 RVA: 0x00077D33 File Offset: 0x00075F33
		// (set) Token: 0x060012BB RID: 4795 RVA: 0x00077D3B File Offset: 0x00075F3B
		[DefaultValue(null)]
		public string ColorScheme
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
					this.a(this.q());
				}
			}
		}

		// Token: 0x170003CE RID: 974
		// (get) Token: 0x060012BC RID: 4796 RVA: 0x00077D5E File Offset: 0x00075F5E
		// (set) Token: 0x060012BD RID: 4797 RVA: 0x00077D66 File Offset: 0x00075F66
		VisualStyleManager ISupportVisualStyles.VisualStyleManager
		{
			get
			{
				return this.VisualStyleManager;
			}
			set
			{
				this.VisualStyleManager = value;
			}
		}

		// Token: 0x170003CF RID: 975
		// (get) Token: 0x060012BE RID: 4798 RVA: 0x00077D6F File Offset: 0x00075F6F
		// (set) Token: 0x060012BF RID: 4799 RVA: 0x00077D77 File Offset: 0x00075F77
		string ISupportVisualStyles.ColorScheme
		{
			get
			{
				return this.ColorScheme;
			}
			set
			{
				this.ColorScheme = value;
			}
		}

		// Token: 0x060012C0 RID: 4800 RVA: 0x00077D80 File Offset: 0x00075F80
		void JNSQ.Refresh()
		{
			this.g();
		}

		// Token: 0x04000694 RID: 1684
		private GridEX a;

		// Token: 0x04000695 RID: 1685
		private GridEXTable a;

		// Token: 0x04000696 RID: 1686
		private HeaderOrder a;

		// Token: 0x04000697 RID: 1687
		private JNSDR a;

		// Token: 0x04000698 RID: 1688
		private GridEXFormatStyle a;

		// Token: 0x04000699 RID: 1689
		private JNSN a;

		// Token: 0x0400069A RID: 1690
		private JNSN b;

		// Token: 0x0400069B RID: 1691
		private Rectangle a;

		// Token: 0x0400069C RID: 1692
		private int a;

		// Token: 0x0400069D RID: 1693
		private JNSM a;

		// Token: 0x0400069E RID: 1694
		private ControlStyle a;

		// Token: 0x0400069F RID: 1695
		private int b;

		// Token: 0x040006A0 RID: 1696
		private BorderStyle a;

		// Token: 0x040006A1 RID: 1697
		private bool a;

		// Token: 0x040006A2 RID: 1698
		private int c;

		// Token: 0x040006A3 RID: 1699
		private Rectangle b;

		// Token: 0x040006A4 RID: 1700
		private VisualStyle a;

		// Token: 0x040006A5 RID: 1701
		private bool b;

		// Token: 0x040006A6 RID: 1702
		private JanusColorScheme a;

		// Token: 0x040006A7 RID: 1703
		private VisualStyleManager a;

		// Token: 0x040006A8 RID: 1704
		private string a;
	}
}
