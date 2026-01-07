using System;
using System.Collections;
using System.Drawing;
using System.Security.Permissions;
using System.Windows.Forms;
using Janus.Data;
using Janus.Windows.Common;
using Janus.Windows.GridEX.Internal;

namespace Janus.Windows.GridEX.EditControls
{
	// Token: 0x0200017D RID: 381
	internal partial class JNSED : Form
	{
		// Token: 0x06001AB0 RID: 6832 RVA: 0x0009DABC File Offset: 0x0009BCBC
		internal JNSED(ILookUpTable lookUpTable, ImageList imageList)
		{
			this.a = new BindingContext();
			this.a = true;
			this.a = global::a.a("ᒸᒴ");
			this.b = global::a.a("ᒬᓊᓗᓌᓎᓕ");
			base.Size = new Size(100, 100);
			this.a = lookUpTable;
			base.FormBorderStyle = FormBorderStyle.None;
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.Manual;
			this.e();
			if (this.a != null)
			{
				this.a.ImageList = imageList;
			}
			base.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
		}

		// Token: 0x06001AB1 RID: 6833 RVA: 0x0009DB59 File Offset: 0x0009BD59
		internal string a()
		{
			return this.a;
		}

		// Token: 0x06001AB2 RID: 6834 RVA: 0x0009DB61 File Offset: 0x0009BD61
		internal void a(string A_1)
		{
			if (A_1 == null)
			{
				this.a = global::a.a("");
				return;
			}
			this.a = A_1;
		}

		// Token: 0x06001AB3 RID: 6835 RVA: 0x0009DB7E File Offset: 0x0009BD7E
		internal bool b()
		{
			return this.a;
		}

		// Token: 0x06001AB4 RID: 6836 RVA: 0x0009DB86 File Offset: 0x0009BD86
		internal void a(bool A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				if (base.Visible)
				{
					this.a(this.a);
				}
			}
		}

		// Token: 0x06001AB5 RID: 6837 RVA: 0x0009DBAC File Offset: 0x0009BDAC
		internal string c()
		{
			return this.b;
		}

		// Token: 0x06001AB6 RID: 6838 RVA: 0x0009DBB4 File Offset: 0x0009BDB4
		internal void b(string A_1)
		{
			if (A_1 == null)
			{
				this.b = global::a.a("");
				return;
			}
			this.b = A_1;
		}

		// Token: 0x06001AB7 RID: 6839 RVA: 0x0009DBD1 File Offset: 0x0009BDD1
		internal JNSC d()
		{
			return this.a;
		}

		// Token: 0x06001AB8 RID: 6840 RVA: 0x0009DBD9 File Offset: 0x0009BDD9
		internal void a(JNSC A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06001AB9 RID: 6841 RVA: 0x0009DBE4 File Offset: 0x0009BDE4
		private void e()
		{
			if (this.a is GridEXValueListItemCollection)
			{
				this.a = new GridEX();
				this.a.BorderStyle = BorderStyle.Flat;
				this.a.p = true;
				this.a.Parent = this;
				this.a.RootTable = new GridEXTable();
				this.a.GroupByBoxVisible = false;
				this.a.ColumnHeaders = InheritableBoolean.False;
				GridEXColumn gridEXColumn = this.a.RootTable.Columns.Add(global::a.a("ᒼᓎᓕᓎᓌᓝᓘᓛ"));
				gridEXColumn.ActAsSelector = true;
				gridEXColumn.Selectable = false;
				gridEXColumn.i = 16;
				gridEXColumn.AllowSize = false;
				gridEXColumn = this.a.RootTable.Columns.Add(global::a.a("ᒽᓎᓡᓝ"), ColumnType.ImageAndText);
				gridEXColumn.Selectable = false;
				this.a.GridLines = GridLines.None;
				this.a.FormattingRow += this.a;
				this.a.DataSource = (GridEXValueListItemCollection)this.a;
				this.a.FocusStyle = FocusStyle.None;
				this.a.EnterKeyBehavior = EnterKeyBehavior.None;
				this.a.AcceptsEscape = false;
				this.a.FocusCellFormatStyle.BackColor = this.a.SelectedFormatStyle.BackColor;
				this.a.FocusCellFormatStyle.ForeColor = this.a.SelectedFormatStyle.ForeColor;
			}
			else if (this.a is GridEXDropDown)
			{
				this.a = (GridEX)this.a;
			}
			if (this.a != null)
			{
				this.a.BindingContext = this.a;
			}
		}

		// Token: 0x06001ABA RID: 6842 RVA: 0x0009DD94 File Offset: 0x0009BF94
		private void a(object A_1, RowLoadEventArgs A_2)
		{
			GridEXValueListItem gridEXValueListItem = (GridEXValueListItem)A_2.Row.DataRow;
			if (gridEXValueListItem != null)
			{
				if (gridEXValueListItem.Image != null)
				{
					A_2.Row.Cells[global::a.a("ᒽᓎᓡᓝ")].Image = gridEXValueListItem.Image;
					return;
				}
				A_2.Row.Cells[global::a.a("ᒽᓎᓡᓝ")].ImageIndex = gridEXValueListItem.ImageIndex;
			}
		}

		// Token: 0x06001ABB RID: 6843 RVA: 0x0009DE08 File Offset: 0x0009C008
		private int f()
		{
			return this.Font.Height + 8;
		}

		// Token: 0x06001ABC RID: 6844 RVA: 0x0009DE18 File Offset: 0x0009C018
		private int g()
		{
			Graphics graphics = base.CreateGraphics();
			int num = (int)graphics.MeasureString(this.a, this.Font).Width + 8;
			int num2 = (int)graphics.MeasureString(this.b, this.Font).Width + 8;
			if (num < num2)
			{
				num = num2;
			}
			if (num < 60)
			{
				num = 60;
			}
			this.a = num;
			graphics.Dispose();
			return this.a * 2 + 12 + 4;
		}

		// Token: 0x06001ABD RID: 6845 RVA: 0x0009DE94 File Offset: 0x0009C094
		private void h()
		{
			if (!this.a)
			{
				return;
			}
			int num = this.f();
			int num2 = this.a * 2 + 8;
			Rectangle rect = new Rectangle((base.Width - num2) / 2, base.ClientRectangle.Bottom - num - 6, this.a, num);
			JNSN jnsn = new JNSN(LayoutItemType.CellColumnButton, null, null, rect);
			jnsn.a(ButtonStyle.TextButton);
			this.a = jnsn;
			rect = new Rectangle((base.Width - num2) / 2 + this.a + 8, base.ClientRectangle.Bottom - num - 6, this.a, num);
			jnsn = new JNSN(LayoutItemType.CellColumnButton, null, null, rect);
			jnsn.a(ButtonStyle.TextButton);
			this.b = jnsn;
		}

		// Token: 0x06001ABE RID: 6846 RVA: 0x0009DF50 File Offset: 0x0009C150
		internal object[] i()
		{
			GridEXRow[] checkedRows = this.a.GetCheckedRows();
			if (checkedRows != null && checkedRows.Length > 0)
			{
				object[] array = new object[checkedRows.Length];
				for (int i = 0; i < checkedRows.Length; i++)
				{
					GridEXRow gridEXRow = checkedRows[i];
					if (this.a is GridEXValueListItemCollection)
					{
						GridEXValueListItem gridEXValueListItem = (GridEXValueListItem)gridEXRow.DataRow;
						array[i] = gridEXValueListItem.Value;
					}
					else if (this.a is GridEXDropDown)
					{
						GridEXDropDown gridEXDropDown = (GridEXDropDown)this.a;
						array[i] = gridEXDropDown.c(gridEXRow.DataRow);
					}
				}
				return array;
			}
			return new object[0];
		}

		// Token: 0x06001ABF RID: 6847 RVA: 0x0009DFE8 File Offset: 0x0009C1E8
		internal void a(object A_1)
		{
			if (this.a == null)
			{
				return;
			}
			this.a.UnCheckAllRecords();
			if (A_1 is IList)
			{
				IList list = (IList)A_1;
				foreach (object value in list)
				{
					IJanusValueItem itemFromValue = this.a.GetItemFromValue(value);
					if (itemFromValue != null)
					{
						GridEXRow row = this.a.GetRow(itemFromValue.DataRow);
						if (row != null)
						{
							row.IsChecked = true;
						}
					}
				}
			}
		}

		// Token: 0x06001AC0 RID: 6848 RVA: 0x0009E088 File Offset: 0x0009C288
		internal bool j()
		{
			return this.b;
		}

		// Token: 0x06001AC1 RID: 6849 RVA: 0x0009E090 File Offset: 0x0009C290
		internal void b(bool A_1)
		{
			this.b = A_1;
			if (this.a != null)
			{
				if (this.b)
				{
					this.a.ThemedAreas = ThemedArea.All;
					return;
				}
				this.a.ThemedAreas = ThemedArea.None;
			}
		}

		// Token: 0x06001AC2 RID: 6850 RVA: 0x0009E0C6 File Offset: 0x0009C2C6
		internal void a(VisualStyleManager A_1, string A_2)
		{
			if (this.a != null)
			{
				this.a.VisualStyleManager = A_1;
				this.a.ColorScheme = A_2;
			}
		}

		// Token: 0x06001AC3 RID: 6851 RVA: 0x0009E0E8 File Offset: 0x0009C2E8
		internal void k()
		{
			this.a.Location = new Point(0, 0);
			int num = this.f() + 10;
			if (!this.a)
			{
				num = 0;
			}
			base.Height = this.a.Height + num;
			this.h();
			Point location = new Point(this.a.X, this.a.Bottom + 1);
			if (location.X + base.Width > SystemInformation.VirtualScreen.Right)
			{
				location.X = SystemInformation.VirtualScreen.Right - base.Width;
			}
			if (location.X < SystemInformation.VirtualScreen.Left)
			{
				location.X = SystemInformation.VirtualScreen.Left;
			}
			if (location.Y + base.Height > SystemInformation.VirtualScreen.Bottom)
			{
				if (this.a.Y > SystemInformation.VirtualScreen.Bottom - this.a.Bottom)
				{
					location.Y = this.a.Y - base.Height;
					if (location.Y < SystemInformation.VirtualScreen.Top)
					{
						location.Y = SystemInformation.VirtualScreen.Top;
						base.Height = this.a.Y;
					}
				}
				else
				{
					base.Height = SystemInformation.VirtualScreen.Bottom - this.a.Bottom;
				}
			}
			base.Location = location;
		}

		// Token: 0x06001AC4 RID: 6852 RVA: 0x0009E280 File Offset: 0x0009C480
		internal void a(Rectangle A_1)
		{
			if (this.a == null)
			{
				return;
			}
			this.a = A_1;
			if (!this.o())
			{
				return;
			}
			if (this.a != null)
			{
				this.a.a(this.a);
			}
			this.a.Location = new Point(0, 0);
			int num = this.g();
			if (num > this.a.Width)
			{
				base.Width = num;
				this.a.ColumnAutoResize = true;
				this.a.Width = base.Width;
			}
			else
			{
				base.Width = this.a.Width;
			}
			if (this.a is GridEXDropDown)
			{
				((GridEXDropDown)this.a).b(this.a.Width);
			}
			int num2 = this.f() + 10;
			if (!this.a)
			{
				num2 = 0;
			}
			base.Height = this.a.Height + num2;
			this.h();
			if (this.a != null)
			{
				this.a.Click += this.a;
				this.a.SizingColumn += this.a;
			}
			Point location = new Point(A_1.X, A_1.Bottom + 1);
			if (location.X + base.Width > SystemInformation.VirtualScreen.Right)
			{
				location.X = SystemInformation.VirtualScreen.Right - base.Width;
			}
			if (location.X < SystemInformation.VirtualScreen.Left)
			{
				location.X = SystemInformation.VirtualScreen.Left;
			}
			if (location.Y + base.Height > SystemInformation.VirtualScreen.Bottom)
			{
				if (A_1.Y > SystemInformation.VirtualScreen.Bottom - A_1.Bottom)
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
					base.Height = SystemInformation.VirtualScreen.Bottom - A_1.Bottom;
				}
			}
			base.Location = location;
			if (this.a != null)
			{
				base.TopMost = this.a.TopMost;
				base.Show(this.a);
			}
			else
			{
				base.Show();
			}
			if (this.a != null)
			{
				JNSDI.a(this.a);
			}
		}

		// Token: 0x06001AC5 RID: 6853 RVA: 0x0009E517 File Offset: 0x0009C717
		private void a(object A_1, SizingColumnEventArgs A_2)
		{
			A_2.Column.Width = A_2.ProposedWidth;
			A_2.Cancel = true;
			base.Invalidate();
		}

		// Token: 0x06001AC6 RID: 6854 RVA: 0x0009E537 File Offset: 0x0009C737
		internal ControlStyle l()
		{
			return this.a;
		}

		// Token: 0x06001AC7 RID: 6855 RVA: 0x0009E53F File Offset: 0x0009C73F
		internal void a(ControlStyle A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06001AC8 RID: 6856 RVA: 0x0009E548 File Offset: 0x0009C748
		protected override void OnPaint(PaintEventArgs e)
		{
			base.OnPaint(e);
			if (this.a != null)
			{
				JNSCO.a(e.Graphics, base.ClientRectangle, this.a);
				JNSDD drawingStyle = this.a.a().d();
				this.a.a(e.Graphics, base.ClientRectangle, BorderStyle.Flat, true);
				JNSE jnse = new JNSE(drawingStyle, this.a);
				jnse.a(e.Graphics, this.a.a, this.Font, this.a, this.a.d, this.a.c, this.RightToLeft == RightToLeft.Yes);
				jnse.a(e.Graphics, this.b.a, this.Font, this.b, this.b.d, this.b.c, this.RightToLeft == RightToLeft.Yes);
			}
		}

		// Token: 0x06001AC9 RID: 6857 RVA: 0x0009E639 File Offset: 0x0009C839
		private JNSN a(int A_1, int A_2)
		{
			if (this.a.a.Contains(A_1, A_2))
			{
				return this.a;
			}
			if (this.b.a.Contains(A_1, A_2))
			{
				return this.b;
			}
			return null;
		}

		// Token: 0x06001ACA RID: 6858 RVA: 0x0009E672 File Offset: 0x0009C872
		private JNSN m()
		{
			return this.c;
		}

		// Token: 0x06001ACB RID: 6859 RVA: 0x0009E67A File Offset: 0x0009C87A
		private void a(JNSN A_1)
		{
			if (this.c != A_1)
			{
				if (this.c != null)
				{
					this.c.c = false;
				}
				this.c = A_1;
				if (this.c != null)
				{
					this.c.c = true;
				}
				base.Invalidate();
			}
		}

		// Token: 0x06001ACC RID: 6860 RVA: 0x0009E6BA File Offset: 0x0009C8BA
		private JNSN n()
		{
			return this.d;
		}

		// Token: 0x06001ACD RID: 6861 RVA: 0x0009E6C4 File Offset: 0x0009C8C4
		private void b(JNSN A_1)
		{
			if (this.d != A_1)
			{
				if (this.d != null)
				{
					this.d.d = false;
				}
				this.d = A_1;
				if (this.d != null)
				{
					this.a(null);
					this.d.d = true;
				}
				base.Invalidate();
			}
		}

		// Token: 0x06001ACE RID: 6862 RVA: 0x0009E716 File Offset: 0x0009C916
		protected override void OnMouseDown(MouseEventArgs e)
		{
			base.OnMouseDown(e);
			if (e.Button == MouseButtons.Left)
			{
				this.b(this.a(e.X, e.Y));
			}
		}

		// Token: 0x06001ACF RID: 6863 RVA: 0x0009E744 File Offset: 0x0009C944
		protected override void OnMouseMove(MouseEventArgs e)
		{
			base.OnMouseMove(e);
			if (e.Button == MouseButtons.None)
			{
				this.a(this.a(e.X, e.Y));
				return;
			}
			if (this.n() != null)
			{
				if (this.n().a.Contains(e.X, e.Y))
				{
					if (!this.n().d)
					{
						this.n().d = true;
						base.Invalidate();
						return;
					}
				}
				else if (this.n().d)
				{
					this.n().d = false;
					base.Invalidate();
				}
			}
		}

		// Token: 0x06001AD0 RID: 6864 RVA: 0x0009E7DE File Offset: 0x0009C9DE
		protected override void OnMouseUp(MouseEventArgs e)
		{
			base.OnMouseUp(e);
			if (this.n() != null)
			{
				if (this.n().d)
				{
					this.c(this.n());
				}
				this.b(null);
			}
		}

		// Token: 0x06001AD1 RID: 6865 RVA: 0x0009E80F File Offset: 0x0009CA0F
		private void c(JNSN A_1)
		{
			if (A_1 == this.a)
			{
				this.a(HideDropDownAction.Ok);
				return;
			}
			if (A_1 == this.b)
			{
				this.a(HideDropDownAction.Cancel);
			}
		}

		// Token: 0x06001AD2 RID: 6866 RVA: 0x0009E832 File Offset: 0x0009CA32
		protected override void OnMouseLeave(EventArgs e)
		{
			this.a(null);
		}

		// Token: 0x06001AD3 RID: 6867 RVA: 0x0009E83C File Offset: 0x0009CA3C
		private bool o()
		{
			if (base.IsDisposed || base.Disposing)
			{
				return true;
			}
			if (this.a is GridEXValueListItemCollection)
			{
				this.a.ColumnAutoResize = false;
				this.a.RootTable.Columns[global::a.a("ᒽᓎᓡᓝ")].AutoSize();
				int num = this.a.RootTable.b();
				if (this.a.RowCount > 8)
				{
					num += SystemInformation.VerticalScrollBarWidth;
				}
				Graphics graphics = base.CreateGraphics();
				int num2 = this.a.j(graphics);
				int num3;
				if (this.a.RowCount == 0)
				{
					num3 = num2;
				}
				else if (this.a.RowCount <= 8)
				{
					num3 = this.a.RowCount * num2;
				}
				else
				{
					num3 = 8 * num2;
				}
				if (num > SystemInformation.PrimaryMonitorSize.Width)
				{
					num = SystemInformation.PrimaryMonitorMaximizedWindowSize.Width;
					num3 += SystemInformation.HorizontalScrollBarHeight;
				}
				if (num3 > SystemInformation.PrimaryMonitorMaximizedWindowSize.Height)
				{
					num3 = SystemInformation.PrimaryMonitorMaximizedWindowSize.Height;
				}
				Size size = new Size(num, num3);
				while (this.a.ClientSize != size)
				{
					this.a.ClientSize = size;
					this.a.t();
				}
				if (this.a.Width < this.a.Width)
				{
					this.a.Width = this.a.Width;
					this.a.ColumnAutoResize = true;
				}
				if (base.Width > SystemInformation.PrimaryMonitorSize.Width)
				{
					base.Width = SystemInformation.PrimaryMonitorSize.Width;
				}
				graphics.Dispose();
				this.a.ColumnAutoResize = true;
			}
			else if (this.a is GridEXDropDown)
			{
				bool flag = false;
				foreach (object obj in this.a.RootTable.Columns)
				{
					GridEXColumn gridEXColumn = (GridEXColumn)obj;
					if ((gridEXColumn.ActAsSelector || gridEXColumn.ShowRowSelector) && gridEXColumn.Visible)
					{
						flag = true;
					}
					gridEXColumn.Selectable = false;
				}
				if (!flag)
				{
					MessageBox.Show(global::a.a("ᒰᓛᓒᓍᒮᓁᒭᓛᓘᓙᒭᓘᓠᓗᒉᓖᓞᓜᓝᒉᓑᓊᓟᓎᒉᓊᒉᓌᓘᓕᓞᓖᓗᒉᓠᓒᓝᓑᒉᓒᓝᓜᒉᒪᓌᓝᒪᓜᒼᓎᓕᓎᓌᓝᓘᓛᒉᓘᓛᒉᒼᓑᓘᓠᒻᓘᓠᒼᓎᓕᓎᓌᓝᓘᓛᒉᓙᓛᓘᓙᓎᓛᓝᓢᒉᓎᓚᓞᓊᓕᒉᓝᓘᒉᓝᓛᓞᓎᒉᓠᓑᓎᓗᒉᓞᓜᓎᓍᒉᓒᓗᒉᓊᒉᒶᓞᓕᓝᓒᓙᓕᓎᒿᓊᓕᓞᓎᓜᒉᓌᓘᓕᓞᓖᓗᒗ"));
					return false;
				}
				this.a.Parent = this;
				this.a.Location = new Point(0, 0);
				((GridEXDropDown)this.a).a(this.a.Width);
				this.a.EnterKeyBehavior = EnterKeyBehavior.None;
				this.a.AcceptsEscape = false;
			}
			return true;
		}

		// Token: 0x06001AD4 RID: 6868 RVA: 0x0009EB04 File Offset: 0x0009CD04
		private void a(object A_1, EventArgs A_2)
		{
			GridEX gridEX = (GridEX)A_1;
			if (gridEX.HitTest() == GridArea.Cell)
			{
				GridEXColumn gridEXColumn = gridEX.ColumnFromPoint();
				if (gridEXColumn != null && gridEXColumn.ActAsSelector)
				{
					int num = gridEX.RowPositionFromPoint();
					if (num >= 0 && num < gridEX.RowCount)
					{
						GridEXRow row = gridEX.GetRow(num);
						if (row != null)
						{
							gridEX.Row = num;
							gridEX.g(!row.IsChecked);
						}
					}
				}
			}
		}

		// Token: 0x06001AD5 RID: 6869 RVA: 0x0009EB69 File Offset: 0x0009CD69
		protected override void OnDeactivate(EventArgs e)
		{
			base.OnDeactivate(e);
			if (!this.c)
			{
				if (this.a)
				{
					this.a(HideDropDownAction.Deactivate);
					return;
				}
				this.a(HideDropDownAction.Ok);
			}
		}

		// Token: 0x06001AD6 RID: 6870 RVA: 0x0009EB94 File Offset: 0x0009CD94
		internal void a(HideDropDownAction A_1)
		{
			this.c = true;
			base.Hide();
			this.c = false;
			if (this.a != null)
			{
				this.a.Click -= this.a;
				this.a.SizingColumn -= this.a;
			}
			if (this.a is GridEXDropDown)
			{
				this.a.Parent = null;
			}
			if (this.a != null)
			{
				this.a.OnDropListHide(A_1 != HideDropDownAction.Ok);
			}
		}

		// Token: 0x06001AD7 RID: 6871 RVA: 0x0009EC1E File Offset: 0x0009CE1E
		[UIPermission(SecurityAction.Assert, Window = UIPermissionWindow.AllWindows)]
		protected override bool ProcessDialogKey(Keys keyData)
		{
			if (keyData == Keys.Escape)
			{
				this.a(HideDropDownAction.Cancel);
				return true;
			}
			if (keyData == Keys.Return)
			{
				this.a(HideDropDownAction.Ok);
				return true;
			}
			return false;
		}

		// Token: 0x04000AFF RID: 2815
		internal string a;

		// Token: 0x04000B00 RID: 2816
		internal string b;

		// Token: 0x04000B01 RID: 2817
		private ILookUpTable a;

		// Token: 0x04000B02 RID: 2818
		private GridEX a;

		// Token: 0x04000B03 RID: 2819
		private Rectangle a;

		// Token: 0x04000B04 RID: 2820
		private JNSN a;

		// Token: 0x04000B05 RID: 2821
		private JNSN b;

		// Token: 0x04000B06 RID: 2822
		private bool a;

		// Token: 0x04000B07 RID: 2823
		private BindingContext a;

		// Token: 0x04000B08 RID: 2824
		internal Form a;

		// Token: 0x04000B09 RID: 2825
		private JNSC a;

		// Token: 0x04000B0A RID: 2826
		private int a;

		// Token: 0x04000B0B RID: 2827
		private bool b = true;

		// Token: 0x04000B0C RID: 2828
		private ControlStyle a;

		// Token: 0x04000B0D RID: 2829
		private JNSN c;

		// Token: 0x04000B0E RID: 2830
		private JNSN d;

		// Token: 0x04000B0F RID: 2831
		private bool c;
	}
}
