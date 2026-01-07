using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Security;
using System.Security.Permissions;
using System.Windows.Forms;
using Janus.Data;
using Janus.Windows.Common.Layouts;
using Janus.Windows.GridEX.Design;
using Janus.Windows.GridEX.EditControls;
using Janus.Windows.GridEX.Internal;

namespace Janus.Windows.GridEX
{
	// Token: 0x0200003F RID: 63
	[ToolboxItem(false)]
	[UIPermission(SecurityAction.InheritanceDemand, Window = UIPermissionWindow.AllWindows)]
	public class GridEXDropDown : GridEX, IJanusXmlLayoutsSupport, ILookUpTable
	{
		// Token: 0x06000BC0 RID: 3008 RVA: 0x00057B08 File Offset: 0x00055D08
		private new void a(GridEXLayout A_1)
		{
			if (A_1 == null || A_1.LayoutString == global::a.a(""))
			{
				return;
			}
			if (!A_1.a())
			{
				throw new InvalidOperationException(global::a.a("ᒲᓗᓌᓛᓎᓖᓎᓗᓝᓊᓕᒉᓕᓊᓢᓘᓞᓝᓜᒉᓌᓊᓗᒉᓋᓎᒉᓕᓘᓊᓍᓎᓍᒉᓘᓗᓕᓢᒉᓠᓑᓎᓗᒉᓝᓑᓎᓢᒉᓊᓛᓎᒉᓌᓘᓗᓝᓊᓒᓗᓎᓍᒉᓒᓗᒉᓝᓑᓎᒉᓕᓊᓢᓘᓞᓝᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒉᓘᓏᒉᓊᒉᓜᓝᓊᓗᓍᓊᓕᓘᓗᓎᒉᓕᓊᓢᓘᓞᓝᒗ"));
			}
			A_1 = A_1.a();
			JanusLayoutReader janusLayoutReader = JanusLayoutReader.FromLayout(A_1);
			PropertyValue propertyValue = janusLayoutReader[global::a.a("ᒰᓛᓒᓍᒮᓁᒵᓊᓢᓘᓞᓝᒭᓊᓝᓊ")];
			if (propertyValue != null)
			{
				this.a(propertyValue.GetLayoutReader(), false);
				base.a(this.DataSource, this.DataMember, true);
				base.n();
			}
		}

		// Token: 0x06000BC1 RID: 3009 RVA: 0x00057B94 File Offset: 0x00055D94
		internal new GridEXLayout a()
		{
			if (base.ShouldSerializeDesignTimeLayout())
			{
				GridEXLayout gridEXLayout = new GridEXLayout();
				gridEXLayout.a(PersistenceMode.All);
				JanusLayoutWriter janusLayoutWriter = new JanusLayoutWriter();
				base.a(janusLayoutWriter, gridEXLayout.a());
				this.a(janusLayoutWriter);
				JanusLayoutWriter.StoreInLayout(global::a.a("ᒰᓛᓒᓍᒮᓁᒵᓊᓢᓘᓞᓝᒭᓊᓝᓊ"), janusLayoutWriter, gridEXLayout);
				gridEXLayout.DataMember = global::a.a("");
				gridEXLayout.DataSource = null;
				return gridEXLayout;
			}
			return null;
		}

		// Token: 0x06000BC2 RID: 3010 RVA: 0x00057BFC File Offset: 0x00055DFC
		internal new void b(GridEXLayout A_1)
		{
			if (A_1 != null)
			{
				A_1.a(PersistenceMode.All);
				this.a(A_1);
			}
		}

		// Token: 0x06000BC3 RID: 3011 RVA: 0x00057C10 File Offset: 0x00055E10
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			this.a(info, false);
		}

		// Token: 0x06000BC4 RID: 3012 RVA: 0x00057C1C File Offset: 0x00055E1C
		private new void a(JanusLayoutReader A_1, bool A_2)
		{
			this.d();
			this.c();
			if (!A_2)
			{
				base.a(A_1, (PersistenceMode)0);
			}
			this.c = (string)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒴᓎᓢ"), typeof(string), string.Empty);
			this.b = (string)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒭᓒᓜᓙᓕᓊᓢᒶᓎᓖᓋᓎᓛ"), typeof(string), string.Empty);
			this.a = (string)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒿᓊᓕᓞᓎᒶᓎᓖᓋᓎᓛ"), typeof(string), string.Empty);
			this.c = (bool)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒻᓎᓙᓕᓊᓌᓎᒿᓊᓕᓞᓎᓜ"), typeof(bool), true);
			this.a = (int)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒿᓒᓜᓒᓋᓕᓎᒻᓘᓠᓜ"), typeof(int), 8);
			base.HideSelection = HideSelection.Highlight;
			base.AllowEdit = InheritableBoolean.False;
			base.GroupByBoxVisible = false;
			base.ExpandableGroups = InheritableBoolean.False;
			base.Visible = false;
			if (base.RootTable == null)
			{
				base.RootTable = new GridEXTable();
			}
			int num = (int)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒲᓖᓊᓐᓎᒬᓘᓕᓞᓖᓗᒲᓗᓍᓎᓡ"), typeof(int), -1);
			if (num >= 0 && num < this.Columns.Count)
			{
				this.a = this.Columns[num];
				return;
			}
			this.a = null;
		}

		// Token: 0x17000268 RID: 616
		// (get) Token: 0x06000BC5 RID: 3013 RVA: 0x00057D9C File Offset: 0x00055F9C
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return this.Key;
			}
		}

		// Token: 0x17000269 RID: 617
		// (get) Token: 0x06000BC6 RID: 3014 RVA: 0x00057DA4 File Offset: 0x00055FA4
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700026A RID: 618
		// (get) Token: 0x06000BC7 RID: 3015 RVA: 0x00057DA7 File Offset: 0x00055FA7
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000BC8 RID: 3016 RVA: 0x00057DAA File Offset: 0x00055FAA
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			base.a(info, PersistenceMode.All);
			this.a(info);
		}

		// Token: 0x06000BC9 RID: 3017 RVA: 0x00057DBC File Offset: 0x00055FBC
		private new void a(JanusLayoutWriter A_1)
		{
			if (this.c != string.Empty)
			{
				A_1.AddValue(global::a.a("ᒴᓎᓢ"), this.c);
			}
			if (this.b != string.Empty)
			{
				A_1.AddValue(global::a.a("ᒭᓒᓜᓙᓕᓊᓢᒶᓎᓖᓋᓎᓛ"), this.b);
			}
			if (this.a != string.Empty)
			{
				A_1.AddValue(global::a.a("ᒿᓊᓕᓞᓎᒶᓎᓖᓋᓎᓛ"), this.a);
			}
			if (!this.c)
			{
				A_1.AddValue(global::a.a("ᒻᓎᓙᓕᓊᓌᓎᒿᓊᓕᓞᓎᓜ"), this.c);
			}
			if (this.a != 8)
			{
				A_1.AddValue(global::a.a("ᒿᓒᓜᓒᓋᓕᓎᒻᓘᓠᓜ"), this.a);
			}
			if (this.a != null)
			{
				A_1.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒬᓘᓕᓞᓖᓗᒲᓗᓍᓎᓡ"), this.a.Index);
			}
		}

		// Token: 0x06000BCA RID: 3018 RVA: 0x00057EB0 File Offset: 0x000560B0
		private new bool b()
		{
			return !(JNSDI.b(this) is JNSED);
		}

		// Token: 0x1700026B RID: 619
		// (get) Token: 0x06000BCB RID: 3019 RVA: 0x00057EC3 File Offset: 0x000560C3
		[Browsable(false)]
		public GridEXDropDownCollection DropDownCollection
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x1700026C RID: 620
		// (get) Token: 0x06000BCC RID: 3020 RVA: 0x00057ECB File Offset: 0x000560CB
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		[Browsable(false)]
		public new ControlStyle EditorsControlStyle
		{
			get
			{
				return base.EditorsControlStyle;
			}
		}

		// Token: 0x06000BCD RID: 3021 RVA: 0x00057ED4 File Offset: 0x000560D4
		public GridEXDropDown()
		{
			this.d();
			this.c();
			base.SetStyle(ControlStyles.Selectable, false);
		}

		// Token: 0x06000BCE RID: 3022 RVA: 0x00057F4C File Offset: 0x0005614C
		private new void c()
		{
			base.h(false);
			base.j().MouseUp += this.a;
			base.k().MouseUp += this.a;
			base.HideSelection = HideSelection.Highlight;
			base.AllowEdit = InheritableBoolean.False;
			base.GroupByBoxVisible = false;
			base.ExpandableGroups = InheritableBoolean.False;
			base.RootTable = new GridEXTable();
			base.Visible = false;
			this.a = new Timer(this.a);
			this.a.Enabled = false;
			this.a.Interval = 150;
			this.a.Tick += this.a;
		}

		// Token: 0x06000BCF RID: 3023 RVA: 0x00058000 File Offset: 0x00056200
		private new void a(object A_1, EventArgs A_2)
		{
			if (this.b())
			{
				Point p = Cursor.Position;
				p = base.PointToClient(p);
				int num = -1;
				if (p.Y < 0)
				{
					if (base.FirstRow > 0)
					{
						num = base.FirstRow - 1;
					}
				}
				else if (p.Y > base.ClientRectangle.Bottom && base.Row != -3 && base.Row < base.RowCount - 1)
				{
					num = base.FirstRow + this.a;
				}
				if (num >= 0 && num < base.RowCount)
				{
					base.Row = num;
					base.Update();
				}
			}
		}

		// Token: 0x06000BD0 RID: 3024 RVA: 0x000580A0 File Offset: 0x000562A0
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				if (this.a != null)
				{
					this.a.Dispose();
				}
				if (base.j() != null)
				{
					base.j().MouseUp -= this.a;
				}
				if (base.k() != null)
				{
					base.k().MouseUp -= this.a;
				}
				if (this.a != null)
				{
					this.a.Tick -= this.a;
					this.a.Dispose();
					this.a = null;
				}
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000BD1 RID: 3025 RVA: 0x0005813C File Offset: 0x0005633C
		private new void d()
		{
			this.a = new Container();
		}

		// Token: 0x06000BD2 RID: 3026 RVA: 0x0005814C File Offset: 0x0005634C
		internal new void a(int A_1)
		{
			if (base.IsDisposed || base.Disposing)
			{
				return;
			}
			int num;
			if (base.RootTable == null)
			{
				num = 0;
			}
			else
			{
				num = base.RootTable.b();
			}
			Graphics graphics = base.CreateGraphics();
			int num2 = base.i(graphics);
			int num3 = base.j(graphics);
			int num4;
			if (base.RowCount == 0)
			{
				num4 = num2 + num3;
			}
			else if (base.RowCount <= this.a)
			{
				num4 = base.RowCount * num3 + num2;
			}
			else
			{
				num4 = this.a * num3 + num2;
			}
			if (num > SystemInformation.PrimaryMonitorSize.Width)
			{
				num = SystemInformation.PrimaryMonitorMaximizedWindowSize.Width;
				num4 += SystemInformation.HorizontalScrollBarHeight;
			}
			if (num4 > SystemInformation.PrimaryMonitorMaximizedWindowSize.Height)
			{
				num4 = SystemInformation.PrimaryMonitorMaximizedWindowSize.Height;
			}
			Size size = new Size(num, num4);
			while (base.ClientSize != size)
			{
				base.ClientSize = size;
				base.t();
			}
			if (base.Width < A_1)
			{
				base.Width = A_1;
			}
			if (base.Width > SystemInformation.PrimaryMonitorSize.Width)
			{
				base.Width = SystemInformation.PrimaryMonitorSize.Width;
			}
			if (base.ColumnAutoResize)
			{
				base.Width = A_1;
			}
			graphics.Dispose();
		}

		// Token: 0x06000BD3 RID: 3027 RVA: 0x00058298 File Offset: 0x00056498
		protected override void OnPaint(PaintEventArgs e)
		{
			if (this.a == null && this.b())
			{
				e.Graphics.FillRectangle(SystemBrushes.Window, base.ClientRectangle);
				JNSCC jnscc = new JNSCC(!base.UseCompatibleTextRendering);
				jnscc.a(StringAlignment.Center);
				jnscc.a(e.Graphics, global::a.a("ᒰᓛᓒᓍᒮᓁᒭᓛᓘᓙᒭᓘᓠᓗᒉᓌᓘᓗᓝᓛᓘᓕᒉᓌᓊᓗᒉᓗᓘᓝᒉᓋᓎᒉᓞᓜᓎᓍᒉᓊᓜᒉᓊᒉᓜᓝᓊᓗᓍᓊᓕᓘᓗᓎᒉᓌᓘᓗᓝᓛᓘᓕ"), base.ClientRectangle, this.Font, SystemColors.WindowText);
				jnscc.c();
				return;
			}
			base.OnPaint(e);
		}

		// Token: 0x06000BD4 RID: 3028 RVA: 0x00058316 File Offset: 0x00056516
		protected override void OnBindingContextChanged(EventArgs e)
		{
			if (!base.l())
			{
				base.OnBindingContextChanged(e);
			}
		}

		// Token: 0x06000BD5 RID: 3029 RVA: 0x00058327 File Offset: 0x00056527
		protected override void OnVisibleChanged(EventArgs e)
		{
			if (this.b())
			{
				if (this.Visible && !base.l() && !base.DesignMode)
				{
					this.Visible = false;
					return;
				}
			}
			else
			{
				base.OnVisibleChanged(e);
			}
		}

		// Token: 0x06000BD6 RID: 3030 RVA: 0x00058358 File Offset: 0x00056558
		protected override void OnParentChanged(EventArgs e)
		{
			base.OnParentChanged(e);
			if (JNSDI.b(this) is JNSED)
			{
				this.Visible = true;
				return;
			}
			this.Visible = false;
		}

		// Token: 0x1700026D RID: 621
		// (get) Token: 0x06000BD7 RID: 3031 RVA: 0x0005837D File Offset: 0x0005657D
		// (set) Token: 0x06000BD8 RID: 3032 RVA: 0x00058385 File Offset: 0x00056585
		[Browsable(false)]
		public new bool Visible
		{
			get
			{
				return base.Visible;
			}
			set
			{
				base.Visible = value;
			}
		}

		// Token: 0x1700026E RID: 622
		// (get) Token: 0x06000BD9 RID: 3033 RVA: 0x0005838E File Offset: 0x0005658E
		// (set) Token: 0x06000BDA RID: 3034 RVA: 0x00058396 File Offset: 0x00056596
		[Description("Indicates the number of rows that are visible is the drop down list.")]
		[DefaultValue(8)]
		public int VisibleRows
		{
			get
			{
				return this.a;
			}
			set
			{
				if (value != this.a)
				{
					this.a = value;
				}
			}
		}

		// Token: 0x06000BDB RID: 3035 RVA: 0x000583A8 File Offset: 0x000565A8
		[UIPermission(SecurityAction.Assert, Window = UIPermissionWindow.AllWindows)]
		protected override bool ProcessDialogKey(Keys keyData)
		{
			if (base.l())
			{
				return this.a(keyData);
			}
			return base.ProcessDialogKey(keyData);
		}

		// Token: 0x06000BDC RID: 3036 RVA: 0x000583C4 File Offset: 0x000565C4
		internal new bool a(Keys A_1)
		{
			int num = 0;
			int num2 = -1;
			if (A_1 <= Keys.Escape)
			{
				if (A_1 != Keys.Return)
				{
					if (A_1 != Keys.Escape)
					{
						return false;
					}
					this.b(true);
					goto IL_118;
				}
			}
			else
			{
				switch (A_1)
				{
				case Keys.Prior:
					if (base.Row == -1)
					{
						num2 = 0;
					}
					else
					{
						num2 = base.Row - this.a + 1;
					}
					if (num2 < 0)
					{
						num2 = 0;
					}
					num = -1;
					goto IL_118;
				case Keys.Next:
					if (base.Row == -1)
					{
						num2 = 0;
					}
					else
					{
						num2 = base.Row + this.a - 1;
						if (num2 >= base.RowCount)
						{
							num2 = base.RowCount - 1;
						}
					}
					num = 1;
					goto IL_118;
				case Keys.End:
					num2 = base.RowCount - 1;
					num = 1;
					goto IL_118;
				case Keys.Home:
					base.FirstRow = 0;
					num2 = 0;
					num = -1;
					goto IL_118;
				case Keys.Left:
				case Keys.Right:
					return false;
				case Keys.Up:
					base.MovePrevious();
					base.Update();
					goto IL_118;
				case Keys.Down:
					base.MoveNext();
					base.Update();
					goto IL_118;
				default:
					if (A_1 != Keys.F4 && A_1 != (Keys.RButton | Keys.MButton | Keys.Space | Keys.Alt))
					{
						return false;
					}
					break;
				}
			}
			if (base.l())
			{
				this.b(base.Row < 0);
			}
			IL_118:
			this.b = false;
			if (num2 != -1)
			{
				base.Row = num2;
				base.Update();
			}
			else
			{
				num2 = base.Row;
			}
			GridEXRow row = base.GetRow();
			if (row != null && row.RowType != RowType.Record)
			{
				if (num == -1)
				{
					base.MovePrevious();
					if (base.GetRow().RowType != RowType.Record)
					{
						base.MoveFirst();
					}
					base.Update();
				}
				else if (num == 1)
				{
					base.MoveNext();
					if (base.GetRow().RowType != RowType.Record)
					{
						base.MoveLast();
					}
					base.Update();
				}
			}
			this.b = true;
			return true;
		}

		// Token: 0x06000BDD RID: 3037 RVA: 0x0005856C File Offset: 0x0005676C
		protected override void OnMouseDown(MouseEventArgs e)
		{
			if (!this.b())
			{
				base.OnMouseDown(e);
				return;
			}
			this.Cursor = base.bv();
			if (e.Button == MouseButtons.Left)
			{
				this.a = true;
				if (base.ClientRectangle.Contains(e.X, e.Y))
				{
					base.OnMouseDown(e);
					this.a.Enabled = true;
					base.CurrentColumn = null;
					return;
				}
				Point point = new Point(e.X, e.Y);
				Control control = null;
				UIPermission uipermission = new UIPermission(UIPermissionWindow.AllWindows);
				uipermission.Assert();
				try
				{
					control = base.GetChildAtPoint(point);
				}
				finally
				{
					CodeAccessPermission.RevertAssert();
				}
				if (control == base.k())
				{
					point = base.PointToScreen(point);
					point = control.PointToClient(point);
					((JNSDR)control).a(e, point.X, point.Y);
					return;
				}
				if (control == this.a)
				{
					point = base.PointToScreen(point);
					point = control.PointToClient(point);
					control = control.GetChildAtPoint(point);
					if (control == base.j())
					{
						point = this.a.PointToScreen(point);
						point = control.PointToClient(point);
						((JNSDR)control).a(e, point.X, point.Y);
						return;
					}
				}
				else
				{
					this.b(true);
				}
			}
		}

		// Token: 0x06000BDE RID: 3038 RVA: 0x000586BC File Offset: 0x000568BC
		protected override void OnQueryContinueDrag(QueryContinueDragEventArgs e)
		{
			base.OnQueryContinueDrag(e);
			if (this.b() && e.Action != DragAction.Continue)
			{
				this.a.Enabled = false;
				JNSDI.a(this, true);
				this.g();
			}
		}

		// Token: 0x06000BDF RID: 3039 RVA: 0x000586EE File Offset: 0x000568EE
		private new void a(object A_1, MouseEventArgs A_2)
		{
			if (this.b())
			{
				this.a.Enabled = false;
				if (base.l())
				{
					JNSDI.a(this, true);
				}
			}
		}

		// Token: 0x06000BE0 RID: 3040 RVA: 0x00058714 File Offset: 0x00056914
		protected override void OnMouseMove(MouseEventArgs e)
		{
			if (base.e(e))
			{
				return;
			}
			if (this.b())
			{
				if (e.Button == MouseButtons.Left)
				{
					GridArea gridArea = base.HitTest(e.X, e.Y);
					if (gridArea == GridArea.Cell || gridArea == GridArea.RowHeader)
					{
						int num = base.RowPositionFromPoint(e.X, e.Y);
						if (num != -1)
						{
							base.Row = num;
							base.Update();
						}
					}
					else if (gridArea != GridArea.ColumnHeader && e.Button == MouseButtons.Left)
					{
						if (e.Y < 0)
						{
							if (base.Row > 0)
							{
								base.Row--;
								base.Update();
							}
						}
						else if (e.Y > base.ClientRectangle.Height && base.FirstRow + this.a < base.RowCount)
						{
							base.Row = base.FirstRow + this.a;
							base.Update();
						}
					}
				}
				else
				{
					if (base.j() != null)
					{
						base.j().b(base.j().Bounds.Contains(e.X, e.Y));
					}
					if (base.k() != null)
					{
						base.k().b(base.k().Bounds.Contains(e.X, e.Y));
					}
				}
				base.CurrentColumn = null;
				if (e.Button == MouseButtons.None)
				{
					this.Cursor = base.bv();
				}
			}
		}

		// Token: 0x06000BE1 RID: 3041 RVA: 0x0005889F File Offset: 0x00056A9F
		protected override void OnRowExpanded(RowActionEventArgs e)
		{
			this.a(this.b);
			if (base.ParentForm is JNSED)
			{
				((JNSED)base.ParentForm).k();
			}
			base.OnRowExpanded(e);
		}

		// Token: 0x06000BE2 RID: 3042 RVA: 0x000588D1 File Offset: 0x00056AD1
		protected override void OnRowCollapsed(RowActionEventArgs e)
		{
			this.a(this.b);
			if (base.ParentForm is JNSED)
			{
				((JNSED)base.ParentForm).k();
			}
			base.OnRowCollapsed(e);
		}

		// Token: 0x06000BE3 RID: 3043 RVA: 0x00058904 File Offset: 0x00056B04
		protected override void OnMouseUp(MouseEventArgs e)
		{
			base.OnMouseUp(e);
			if (this.b())
			{
				this.a.Enabled = false;
				GridArea gridArea = base.HitTest(e.X, e.Y);
				if (!this.a || gridArea == GridArea.ExpandBox)
				{
					this.g();
					return;
				}
				if (gridArea == GridArea.Cell || gridArea == GridArea.PreviewRow || !base.ClientRectangle.Contains(e.X, e.Y))
				{
					this.b(base.Row < 0);
					return;
				}
				this.g();
			}
		}

		// Token: 0x1700026F RID: 623
		// (get) Token: 0x06000BE4 RID: 3044 RVA: 0x0005898E File Offset: 0x00056B8E
		// (set) Token: 0x06000BE5 RID: 3045 RVA: 0x00058996 File Offset: 0x00056B96
		[DefaultValue("")]
		[Description("Specifies the property of the data source from which to draw the value.")]
		public string ValueMember
		{
			get
			{
				return this.a;
			}
			set
			{
				if (value != this.a)
				{
					this.a = value;
					this.i();
				}
			}
		}

		// Token: 0x17000270 RID: 624
		// (get) Token: 0x06000BE6 RID: 3046 RVA: 0x000589B3 File Offset: 0x00056BB3
		// (set) Token: 0x06000BE7 RID: 3047 RVA: 0x000589BB File Offset: 0x00056BBB
		[Description("Specifies the property of the data source whose contents you want to display.")]
		[DefaultValue("")]
		public string DisplayMember
		{
			get
			{
				return this.b;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException();
				}
				if (value != this.b)
				{
					this.b = value;
					this.i();
				}
			}
		}

		// Token: 0x17000271 RID: 625
		// (get) Token: 0x06000BE8 RID: 3048 RVA: 0x000589E1 File Offset: 0x00056BE1
		// (set) Token: 0x06000BE9 RID: 3049 RVA: 0x000589E9 File Offset: 0x00056BE9
		public bool ReplaceValues
		{
			get
			{
				return this.c;
			}
			set
			{
				if (value != this.c)
				{
					this.c = value;
				}
			}
		}

		// Token: 0x06000BEA RID: 3050 RVA: 0x000589FC File Offset: 0x00056BFC
		private new PropertyDescriptor a(string A_1)
		{
			if (base.CurrencyManager == null)
			{
				return null;
			}
			if (A_1 == global::a.a(""))
			{
				return null;
			}
			PropertyDescriptorCollection itemProperties = base.CurrencyManager.GetItemProperties();
			return itemProperties.Find(A_1, true);
		}

		// Token: 0x06000BEB RID: 3051 RVA: 0x00058A40 File Offset: 0x00056C40
		internal new GridEXValueListItemCollection a(bool A_1)
		{
			this.h();
			if (this.a == null)
			{
				return null;
			}
			GridEXValueListItemCollection gridEXValueListItemCollection = new GridEXValueListItemCollection();
			foreach (object obj in this.a.Keys)
			{
				string text = string.Concat(this.a[obj]);
				if (A_1)
				{
					gridEXValueListItemCollection.Add(text, text);
				}
				else
				{
					gridEXValueListItemCollection.Add(obj, text);
				}
			}
			if (A_1)
			{
				gridEXValueListItemCollection.Sort();
			}
			return gridEXValueListItemCollection;
		}

		// Token: 0x06000BEC RID: 3052 RVA: 0x00058AE0 File Offset: 0x00056CE0
		internal new string a(object A_1, string A_2)
		{
			if (A_1 != null)
			{
				this.h();
				if (this.a != null)
				{
					JNSDV key = new JNSDV(A_1);
					if (this.a.Contains(key))
					{
						return (string)this.a[key];
					}
					if (JNSDI.a(A_1))
					{
						return A_2;
					}
					return JNSDI.a(A_1);
				}
			}
			if (base.CurrencyManager == null)
			{
				if (JNSDI.a(A_1))
				{
					return A_2;
				}
				return JNSDI.a(A_1);
			}
			else
			{
				object obj = null;
				JanusRow janusRow = null;
				GridEXColumn gridEXColumn = this.b(this.a);
				if (gridEXColumn != null)
				{
					GridEXFilterCondition condition = new GridEXFilterCondition(gridEXColumn, ConditionOperator.Equal, A_1);
					janusRow = base.aQ().FindRow(condition, null, 1);
				}
				else
				{
					PropertyDescriptor propertyDescriptor = this.a(this.a);
					if (propertyDescriptor != null)
					{
						if (A_1 != null && A_1 != DBNull.Value && !propertyDescriptor.PropertyType.IsAssignableFrom(A_1.GetType()))
						{
							return JNSDI.a(A_1);
						}
						if (base.CurrencyManager.Position != -1 && JNSDI.b(A_1, propertyDescriptor.GetValue(base.CurrencyManager.Current), null, true) == 0)
						{
							obj = base.CurrencyManager.Current;
						}
						if (obj == null)
						{
							for (int i = 0; i < base.CurrencyManager.Count; i++)
							{
								if (JNSDI.b(A_1, propertyDescriptor.GetValue(base.CurrencyManager.List[i]), null, true) == 0)
								{
									obj = base.CurrencyManager.List[i];
									break;
								}
							}
						}
					}
				}
				if (janusRow == null && obj != null)
				{
					janusRow = base.aQ().FindDataRow(obj);
				}
				if (janusRow != null)
				{
					GridEXColumn gridEXColumn2 = this.b(this.b);
					if (gridEXColumn2 != null)
					{
						GridEXRow gridEXRow = base.g(janusRow);
						return gridEXRow.Cells[gridEXColumn2].Text;
					}
					PropertyDescriptor propertyDescriptor2 = this.a(this.b);
					if (propertyDescriptor2 != null)
					{
						return JNSDI.a(propertyDescriptor2.GetValue(obj));
					}
				}
				if (A_1 == null)
				{
					return global::a.a("");
				}
				return JNSDI.a(A_1);
			}
		}

		// Token: 0x06000BED RID: 3053 RVA: 0x00058CC4 File Offset: 0x00056EC4
		public object FindItem(object value)
		{
			if (base.CurrencyManager == null || this.RootTable == null)
			{
				return null;
			}
			if (!string.IsNullOrEmpty(this.a) && this.RootTable.Columns.Contains(this.a))
			{
				GridEXColumn column = this.RootTable.Columns[this.a];
				GridEXFilterCondition condition = new GridEXFilterCondition(column, ConditionOperator.Equal, value);
				JanusRow janusRow = base.aQ().FindRow(condition, null, 1);
				if (janusRow != null)
				{
					return janusRow.DataRow;
				}
			}
			PropertyDescriptor propertyDescriptor = this.a(this.a);
			object obj = null;
			if (propertyDescriptor != null)
			{
				if (base.CurrencyManager.Position != -1 && JNSDI.b(value, propertyDescriptor.GetValue(base.CurrencyManager.Current), null, true) == 0)
				{
					obj = base.CurrencyManager.Current;
				}
				if (obj == null)
				{
					for (int i = 0; i < base.CurrencyManager.Count; i++)
					{
						if (JNSDI.b(value, propertyDescriptor.GetValue(base.CurrencyManager.List[i]), null, true) == 0)
						{
							obj = base.CurrencyManager.List[i];
							break;
						}
					}
				}
			}
			return obj;
		}

		// Token: 0x06000BEE RID: 3054 RVA: 0x00058DE8 File Offset: 0x00056FE8
		internal new Image a(object A_1)
		{
			if (JNSDI.a(A_1) || base.CurrencyManager == null || this.a == null)
			{
				return null;
			}
			object obj = this.FindItem(A_1);
			GridEXRow gridEXRow = null;
			if (obj != null)
			{
				gridEXRow = base.GetRow(obj);
			}
			if (gridEXRow != null)
			{
				Image image = null;
				if (this.a.ColumnType == ColumnType.BoundImage)
				{
					image = (gridEXRow.Cells[this.a].Value as Image);
					if (image != null)
					{
						if (!this.a.BoundImageSize.IsEmpty)
						{
							image = new Bitmap(image, this.a.BoundImageSize);
						}
						else
						{
							image = new Bitmap(image);
						}
					}
					if (!this.a.BoundImageMaskColor.IsEmpty && image is Bitmap)
					{
						((Bitmap)image).MakeTransparent(this.a.BoundImageMaskColor);
					}
				}
				if (image == null)
				{
					image = gridEXRow.Cells[this.a].a(base.ag());
				}
				return image;
			}
			return null;
		}

		// Token: 0x06000BEF RID: 3055 RVA: 0x00058EE3 File Offset: 0x000570E3
		private new GridEXColumn b(string A_1)
		{
			if (!string.IsNullOrEmpty(A_1) && this.Columns.Contains(A_1))
			{
				return this.Columns[A_1];
			}
			return null;
		}

		// Token: 0x06000BF0 RID: 3056 RVA: 0x00058F0C File Offset: 0x0005710C
		internal new object c(string A_1)
		{
			if (A_1 == global::a.a("") || base.CurrencyManager == null)
			{
				return global::a.a("");
			}
			object obj = null;
			GridEXColumn gridEXColumn = this.b(this.b);
			if (gridEXColumn != null)
			{
				ConditionOperator conditionOperator = ConditionOperator.Equal;
				GridEXFilterCondition condition = new GridEXFilterCondition(gridEXColumn, conditionOperator, A_1);
				JanusRow janusRow = base.aQ().FindRow(condition, null, 1, true);
				if (janusRow != null)
				{
					GridEXColumn gridEXColumn2 = this.b(this.a);
					if (gridEXColumn2 != null)
					{
						return gridEXColumn2.a(janusRow);
					}
					obj = janusRow.DataRow;
				}
			}
			else
			{
				PropertyDescriptor propertyDescriptor = this.a(this.b);
				if (propertyDescriptor != null)
				{
					for (int i = 0; i < base.CurrencyManager.Count; i++)
					{
						if (JNSDI.b(A_1, JNSDI.a(propertyDescriptor.GetValue(base.CurrencyManager.List[i])), null, true) == 0)
						{
							obj = base.CurrencyManager.List[i];
							break;
						}
					}
				}
			}
			if (obj == null)
			{
				return A_1;
			}
			PropertyDescriptor propertyDescriptor2 = this.a(this.a);
			if (propertyDescriptor2 != null)
			{
				return propertyDescriptor2.GetValue(obj);
			}
			return A_1;
		}

		// Token: 0x06000BF1 RID: 3057 RVA: 0x00059024 File Offset: 0x00057224
		internal bool d(string A_1)
		{
			if (base.CurrencyManager == null)
			{
				return false;
			}
			GridEXColumn gridEXColumn = this.b(this.b);
			if (gridEXColumn != null)
			{
				GridEXFilterCondition condition = new GridEXFilterCondition(gridEXColumn, ConditionOperator.Equal, A_1);
				JanusRow janusRow = base.aQ().FindRow(condition, null, 1);
				return janusRow != null && janusRow.IsRowVisible();
			}
			PropertyDescriptor propertyDescriptor = this.a(this.b);
			if (propertyDescriptor != null)
			{
				for (int i = 0; i < base.aP().Count; i++)
				{
					JanusRow janusRow2 = base.aP()[i];
					if (janusRow2 is JanusDataRow && JNSDI.b(A_1, JNSDI.a(propertyDescriptor.GetValue(janusRow2.DataRow)), null, true) == 0)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06000BF2 RID: 3058 RVA: 0x000590D4 File Offset: 0x000572D4
		internal object e(string A_1)
		{
			if (A_1 == global::a.a("") || base.CurrencyManager == null)
			{
				return null;
			}
			GridEXColumn gridEXColumn = this.b(this.b);
			gridEXColumn = null;
			object obj = null;
			if (gridEXColumn != null)
			{
				GridEXFilterCondition condition = new GridEXFilterCondition(gridEXColumn, ConditionOperator.BeginsWith, A_1);
				JanusRow janusRow = base.aQ().FindRow(condition, null, 1, false);
				while (janusRow != null && !janusRow.IsRowVisible())
				{
					janusRow = base.aQ().FindRow(condition, janusRow, 1);
				}
				if (janusRow != null)
				{
					obj = janusRow.DataRow;
					if (janusRow.IsRowVisible())
					{
						base.Row = janusRow.RowManagerPosition;
					}
					GridEXColumn gridEXColumn2 = this.b(this.a);
					if (gridEXColumn2 != null)
					{
						return gridEXColumn2.a(janusRow);
					}
				}
			}
			else
			{
				PropertyDescriptor propertyDescriptor = this.a(this.b);
				if (propertyDescriptor != null)
				{
					for (int i = 0; i < base.aP().Count; i++)
					{
						JanusRow janusRow2 = base.aP()[i];
						if (janusRow2 is JanusDataRow)
						{
							object value = propertyDescriptor.GetValue(janusRow2.DataRow);
							string strA;
							if (value == null)
							{
								strA = global::a.a("");
							}
							else
							{
								strA = JNSDI.a(value);
							}
							if (string.Compare(strA, 0, A_1, 0, A_1.Length, true) == 0)
							{
								obj = janusRow2.DataRow;
								JanusRow janusRow3 = janusRow2;
								if (janusRow3 != null)
								{
									base.Row = janusRow3.RowManagerPosition;
									break;
								}
								base.Row = -3;
								break;
							}
						}
					}
				}
			}
			if (obj == null || base.Row == -3)
			{
				base.Row = -3;
				return null;
			}
			PropertyDescriptor propertyDescriptor2 = this.a(this.a);
			if (propertyDescriptor2 != null)
			{
				return propertyDescriptor2.GetValue(obj);
			}
			return null;
		}

		// Token: 0x06000BF3 RID: 3059 RVA: 0x00059270 File Offset: 0x00057470
		internal new object b(object A_1, string A_2)
		{
			if (A_2 == global::a.a("") || base.CurrencyManager == null)
			{
				return null;
			}
			GridEXColumn gridEXColumn = this.b(this.b);
			PropertyDescriptor propertyDescriptor = this.a(this.b);
			JanusRow janusRow = null;
			if (propertyDescriptor != null || gridEXColumn != null)
			{
				this.b(A_1);
				int num = base.Row;
				if (num < 0)
				{
					num = -1;
				}
				int num2 = num;
				JanusRow janusRow2;
				for (;;)
				{
					num2++;
					if (num2 > base.RowCount - 1)
					{
						if (num == -1)
						{
							goto IL_104;
						}
						num2 = 0;
					}
					janusRow2 = base.aP()[num2];
					if (janusRow2 is JanusDataRow)
					{
						object obj;
						if (gridEXColumn != null)
						{
							GridEXRow gridEXRow = base.g(janusRow2);
							obj = gridEXRow.Cells[gridEXColumn].Text;
						}
						else
						{
							obj = propertyDescriptor.GetValue(janusRow2.DataRow);
						}
						string strA;
						if (obj == null)
						{
							strA = global::a.a("");
						}
						else
						{
							strA = JNSDI.a(obj);
						}
						if (string.Compare(strA, 0, A_2, 0, A_2.Length, true) == 0)
						{
							break;
						}
					}
					if (num2 == num)
					{
						goto IL_104;
					}
				}
				janusRow = janusRow2;
				base.Row = num2;
			}
			IL_104:
			if (janusRow == null)
			{
				return null;
			}
			GridEXColumn gridEXColumn2 = this.b(this.a);
			if (gridEXColumn2 != null)
			{
				return gridEXColumn2.a(janusRow);
			}
			PropertyDescriptor propertyDescriptor2 = this.a(this.a);
			if (propertyDescriptor2 != null)
			{
				return propertyDescriptor2.GetValue(janusRow.DataRow);
			}
			return null;
		}

		// Token: 0x06000BF4 RID: 3060 RVA: 0x000593C4 File Offset: 0x000575C4
		internal new object e()
		{
			if (base.Row < 0 || base.CurrencyManager == null)
			{
				return null;
			}
			GridEXColumn gridEXColumn = this.b(this.a);
			if (gridEXColumn != null)
			{
				return base.CurrentRow.Cells[gridEXColumn].Value;
			}
			PropertyDescriptor propertyDescriptor = this.a(this.a);
			if (propertyDescriptor != null)
			{
				GridEXRow row = base.GetRow();
				return propertyDescriptor.GetValue(row.DataRow);
			}
			return null;
		}

		// Token: 0x06000BF5 RID: 3061 RVA: 0x00059430 File Offset: 0x00057630
		internal new void b(object A_1)
		{
			if (base.CurrencyManager != null)
			{
				try
				{
					if (base.Row != -3 && JNSDI.b(this.e(), A_1, null, true) == 0)
					{
						return;
					}
					GridEXColumn gridEXColumn = this.b(this.a);
					if (gridEXColumn != null)
					{
						GridEXFilterCondition condition = new GridEXFilterCondition(gridEXColumn, ConditionOperator.Equal, A_1);
						JanusRow janusRow = base.aQ().FindRow(condition, null, 1);
						if (janusRow != null && janusRow.Visible)
						{
							base.MoveTo(base.g(janusRow));
						}
						else
						{
							base.Row = -3;
						}
						return;
					}
					PropertyDescriptor propertyDescriptor = this.a(this.a);
					if (propertyDescriptor != null)
					{
						if (A_1 == null || A_1 == DBNull.Value)
						{
							base.Row = -3;
							return;
						}
						for (int i = 0; i < base.RowCount; i++)
						{
							GridEXRow row = base.GetRow(i);
							if (row.RowType == RowType.Record && JNSDI.b(A_1, propertyDescriptor.GetValue(row.DataRow), null, true) == 0)
							{
								base.Row = i;
								return;
							}
						}
					}
				}
				catch
				{
				}
			}
			base.FirstRow = 0;
			base.Row = -3;
		}

		// Token: 0x06000BF6 RID: 3062 RVA: 0x00059548 File Offset: 0x00057748
		internal void f()
		{
			if (base.Row + this.VisibleRows > base.RowCount)
			{
				base.FirstRow = base.RowCount - this.a;
				return;
			}
			base.FirstRow = base.Row;
		}

		// Token: 0x17000272 RID: 626
		// (get) Token: 0x06000BF7 RID: 3063 RVA: 0x0005957F File Offset: 0x0005777F
		// (set) Token: 0x06000BF8 RID: 3064 RVA: 0x00059587 File Offset: 0x00057787
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		[Browsable(false)]
		public new InheritableBoolean AllowAddNew
		{
			get
			{
				return base.AllowAddNew;
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x17000273 RID: 627
		// (get) Token: 0x06000BF9 RID: 3065 RVA: 0x0005958E File Offset: 0x0005778E
		// (set) Token: 0x06000BFA RID: 3066 RVA: 0x00059596 File Offset: 0x00057796
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		[Browsable(false)]
		public new bool AllowCardSizing
		{
			get
			{
				return base.AllowCardSizing;
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x17000274 RID: 628
		// (get) Token: 0x06000BFB RID: 3067 RVA: 0x0005959D File Offset: 0x0005779D
		// (set) Token: 0x06000BFC RID: 3068 RVA: 0x000595A5 File Offset: 0x000577A5
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public new InheritableBoolean AllowDelete
		{
			get
			{
				return base.AllowDelete;
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x17000275 RID: 629
		// (get) Token: 0x06000BFD RID: 3069 RVA: 0x000595AC File Offset: 0x000577AC
		// (set) Token: 0x06000BFE RID: 3070 RVA: 0x000595B4 File Offset: 0x000577B4
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public new InheritableBoolean AllowEdit
		{
			get
			{
				return base.AllowEdit;
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x17000276 RID: 630
		// (get) Token: 0x06000BFF RID: 3071 RVA: 0x000595BB File Offset: 0x000577BB
		// (set) Token: 0x06000C00 RID: 3072 RVA: 0x000595C3 File Offset: 0x000577C3
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		[Browsable(false)]
		public new InheritableBoolean AllowRemoveColumns
		{
			get
			{
				return base.AllowRemoveColumns;
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x17000277 RID: 631
		// (get) Token: 0x06000C01 RID: 3073 RVA: 0x000595CA File Offset: 0x000577CA
		// (set) Token: 0x06000C02 RID: 3074 RVA: 0x000595D2 File Offset: 0x000577D2
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		[Browsable(false)]
		public new bool AutoEdit
		{
			get
			{
				return base.AutoEdit;
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x17000278 RID: 632
		// (get) Token: 0x06000C03 RID: 3075 RVA: 0x000595D9 File Offset: 0x000577D9
		// (set) Token: 0x06000C04 RID: 3076 RVA: 0x000595E1 File Offset: 0x000577E1
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public new bool AutomaticSort
		{
			get
			{
				return base.AutomaticSort;
			}
			set
			{
				base.AutomaticSort = value;
			}
		}

		// Token: 0x17000279 RID: 633
		// (get) Token: 0x06000C05 RID: 3077 RVA: 0x000595EA File Offset: 0x000577EA
		// (set) Token: 0x06000C06 RID: 3078 RVA: 0x000595F6 File Offset: 0x000577F6
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		[Browsable(false)]
		public new string CalendarNoneText
		{
			get
			{
				return global::a.a("");
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x1700027A RID: 634
		// (get) Token: 0x06000C07 RID: 3079 RVA: 0x000595FD File Offset: 0x000577FD
		// (set) Token: 0x06000C08 RID: 3080 RVA: 0x00059609 File Offset: 0x00057809
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		[Browsable(false)]
		public new string CalendarTodayText
		{
			get
			{
				return global::a.a("");
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x1700027B RID: 635
		// (get) Token: 0x06000C09 RID: 3081 RVA: 0x00059610 File Offset: 0x00057810
		// (set) Token: 0x06000C0A RID: 3082 RVA: 0x00059618 File Offset: 0x00057818
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		[Browsable(false)]
		public new bool CardBorders
		{
			get
			{
				return base.CardBorders;
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x1700027C RID: 636
		// (get) Token: 0x06000C0B RID: 3083 RVA: 0x0005961F File Offset: 0x0005781F
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		[Browsable(false)]
		public new GridEXFormatStyle CardCaptionFormatStyle
		{
			get
			{
				return base.CardCaptionFormatStyle;
			}
		}

		// Token: 0x1700027D RID: 637
		// (get) Token: 0x06000C0C RID: 3084 RVA: 0x00059627 File Offset: 0x00057827
		// (set) Token: 0x06000C0D RID: 3085 RVA: 0x0005962F File Offset: 0x0005782F
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public new string CardCaptionPrefix
		{
			get
			{
				return base.CardCaptionPrefix;
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x1700027E RID: 638
		// (get) Token: 0x06000C0E RID: 3086 RVA: 0x00059636 File Offset: 0x00057836
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public new GridEXFormatStyle CardColumnHeaderFormatStyle
		{
			get
			{
				return base.CardColumnHeaderFormatStyle;
			}
		}

		// Token: 0x1700027F RID: 639
		// (get) Token: 0x06000C0F RID: 3087 RVA: 0x0005963E File Offset: 0x0005783E
		// (set) Token: 0x06000C10 RID: 3088 RVA: 0x00059646 File Offset: 0x00057846
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		[Browsable(false)]
		public new bool CardHeaders
		{
			get
			{
				return base.CardHeaders;
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x17000280 RID: 640
		// (get) Token: 0x06000C11 RID: 3089 RVA: 0x0005964D File Offset: 0x0005784D
		// (set) Token: 0x06000C12 RID: 3090 RVA: 0x00059655 File Offset: 0x00057855
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		[Browsable(false)]
		public new int CardSpacing
		{
			get
			{
				return base.CardSpacing;
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x17000281 RID: 641
		// (get) Token: 0x06000C13 RID: 3091 RVA: 0x0005965C File Offset: 0x0005785C
		// (set) Token: 0x06000C14 RID: 3092 RVA: 0x00059664 File Offset: 0x00057864
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public new int CardWidth
		{
			get
			{
				return base.CardWidth;
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x17000282 RID: 642
		// (get) Token: 0x06000C15 RID: 3093 RVA: 0x0005966B File Offset: 0x0005786B
		// (set) Token: 0x06000C16 RID: 3094 RVA: 0x00059673 File Offset: 0x00057873
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		[Browsable(false)]
		public new ColumnSetNavigation ColumnSetNavigation
		{
			get
			{
				return base.ColumnSetNavigation;
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x17000283 RID: 643
		// (get) Token: 0x06000C17 RID: 3095 RVA: 0x0005967A File Offset: 0x0005787A
		// (set) Token: 0x06000C18 RID: 3096 RVA: 0x00059682 File Offset: 0x00057882
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public new bool DataChanged
		{
			get
			{
				return base.DataChanged;
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x17000284 RID: 644
		// (get) Token: 0x06000C19 RID: 3097 RVA: 0x00059689 File Offset: 0x00057889
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public new GridEXDropDownCollection DropDowns
		{
			get
			{
				return base.DropDowns;
			}
		}

		// Token: 0x17000285 RID: 645
		// (get) Token: 0x06000C1A RID: 3098 RVA: 0x00059691 File Offset: 0x00057891
		// (set) Token: 0x06000C1B RID: 3099 RVA: 0x00059699 File Offset: 0x00057899
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public new bool EmptyRows
		{
			get
			{
				return base.EmptyRows;
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x17000286 RID: 646
		// (get) Token: 0x06000C1C RID: 3100 RVA: 0x000596A0 File Offset: 0x000578A0
		// (set) Token: 0x06000C1D RID: 3101 RVA: 0x000596A8 File Offset: 0x000578A8
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public new bool EventErrorHandling
		{
			get
			{
				return base.EventErrorHandling;
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x17000287 RID: 647
		// (get) Token: 0x06000C1E RID: 3102 RVA: 0x000596AF File Offset: 0x000578AF
		// (set) Token: 0x06000C1F RID: 3103 RVA: 0x000596B7 File Offset: 0x000578B7
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		[Browsable(false)]
		public new bool ExpandableCards
		{
			get
			{
				return base.ExpandableCards;
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x17000288 RID: 648
		// (get) Token: 0x06000C20 RID: 3104 RVA: 0x000596BE File Offset: 0x000578BE
		// (set) Token: 0x06000C21 RID: 3105 RVA: 0x000596C6 File Offset: 0x000578C6
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		[Browsable(false)]
		public new FilterMode FilterMode
		{
			get
			{
				return base.FilterMode;
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x17000289 RID: 649
		// (get) Token: 0x06000C22 RID: 3106 RVA: 0x000596CD File Offset: 0x000578CD
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public new GridEXFormatStyle FilterRowFormatStyle
		{
			get
			{
				return base.FilterRowFormatStyle;
			}
		}

		// Token: 0x1700028A RID: 650
		// (get) Token: 0x06000C23 RID: 3107 RVA: 0x000596D5 File Offset: 0x000578D5
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public new GridEXFormatStyle GroupByBoxFormatStyle
		{
			get
			{
				return base.GroupByBoxFormatStyle;
			}
		}

		// Token: 0x1700028B RID: 651
		// (get) Token: 0x06000C24 RID: 3108 RVA: 0x000596DD File Offset: 0x000578DD
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		[Browsable(false)]
		public new GridEXFormatStyle GroupByBoxInfoFormatStyle
		{
			get
			{
				return base.GroupByBoxInfoFormatStyle;
			}
		}

		// Token: 0x1700028C RID: 652
		// (get) Token: 0x06000C25 RID: 3109 RVA: 0x000596E5 File Offset: 0x000578E5
		// (set) Token: 0x06000C26 RID: 3110 RVA: 0x000596ED File Offset: 0x000578ED
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		[Browsable(false)]
		public new bool GroupByBoxVisible
		{
			get
			{
				return base.GroupByBoxVisible;
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x1700028D RID: 653
		// (get) Token: 0x06000C27 RID: 3111 RVA: 0x000596F4 File Offset: 0x000578F4
		// (set) Token: 0x06000C28 RID: 3112 RVA: 0x000596FC File Offset: 0x000578FC
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		[Browsable(false)]
		public new int GroupIndent
		{
			get
			{
				return base.GroupIndent;
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x1700028E RID: 654
		// (get) Token: 0x06000C29 RID: 3113 RVA: 0x00059703 File Offset: 0x00057903
		// (set) Token: 0x06000C2A RID: 3114 RVA: 0x0005970B File Offset: 0x0005790B
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		[Browsable(false)]
		public new GroupMode GroupMode
		{
			get
			{
				return base.GroupMode;
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x1700028F RID: 655
		// (get) Token: 0x06000C2B RID: 3115 RVA: 0x00059712 File Offset: 0x00057912
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		[Browsable(false)]
		public new GridEXFormatStyle GroupTotalRowFormatStyle
		{
			get
			{
				return base.GroupTotalRowFormatStyle;
			}
		}

		// Token: 0x17000290 RID: 656
		// (get) Token: 0x06000C2C RID: 3116 RVA: 0x0005971A File Offset: 0x0005791A
		// (set) Token: 0x06000C2D RID: 3117 RVA: 0x00059722 File Offset: 0x00057922
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public new GroupTotals GroupTotals
		{
			get
			{
				return base.GroupTotals;
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x17000291 RID: 657
		// (get) Token: 0x06000C2E RID: 3118 RVA: 0x00059729 File Offset: 0x00057929
		// (set) Token: 0x06000C2F RID: 3119 RVA: 0x00059731 File Offset: 0x00057931
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public new InheritableBoolean HideColumnsWhenGrouped
		{
			get
			{
				return base.HideColumnsWhenGrouped;
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x17000292 RID: 658
		// (get) Token: 0x06000C30 RID: 3120 RVA: 0x00059738 File Offset: 0x00057938
		// (set) Token: 0x06000C31 RID: 3121 RVA: 0x00059740 File Offset: 0x00057940
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public new HideSelection HideSelection
		{
			get
			{
				return base.HideSelection;
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x17000293 RID: 659
		// (get) Token: 0x06000C32 RID: 3122 RVA: 0x00059747 File Offset: 0x00057947
		// (set) Token: 0x06000C33 RID: 3123 RVA: 0x0005974F File Offset: 0x0005794F
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		[Browsable(false)]
		public new bool Hierarchical
		{
			get
			{
				return base.Hierarchical;
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x17000294 RID: 660
		// (get) Token: 0x06000C34 RID: 3124 RVA: 0x00059756 File Offset: 0x00057956
		// (set) Token: 0x06000C35 RID: 3125 RVA: 0x0005975E File Offset: 0x0005795E
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public new int Indent
		{
			get
			{
				return base.Indent;
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x17000295 RID: 661
		// (get) Token: 0x06000C36 RID: 3126 RVA: 0x00059765 File Offset: 0x00057965
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		[Browsable(false)]
		public new GridEXFormatStyle NewRowFormatStyle
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x17000296 RID: 662
		// (get) Token: 0x06000C37 RID: 3127 RVA: 0x0005976C File Offset: 0x0005796C
		// (set) Token: 0x06000C38 RID: 3128 RVA: 0x00059774 File Offset: 0x00057974
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		[Browsable(false)]
		public new NewRowPosition NewRowPosition
		{
			get
			{
				return base.NewRowPosition;
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x17000297 RID: 663
		// (get) Token: 0x06000C39 RID: 3129 RVA: 0x0005977B File Offset: 0x0005797B
		// (set) Token: 0x06000C3A RID: 3130 RVA: 0x00059783 File Offset: 0x00057983
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public new bool RecordNavigator
		{
			get
			{
				return base.RecordNavigator;
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x17000298 RID: 664
		// (get) Token: 0x06000C3B RID: 3131 RVA: 0x0005978A File Offset: 0x0005798A
		// (set) Token: 0x06000C3C RID: 3132 RVA: 0x00059796 File Offset: 0x00057996
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public new string RecordNavigatorText
		{
			get
			{
				return global::a.a("");
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x17000299 RID: 665
		// (get) Token: 0x06000C3D RID: 3133 RVA: 0x0005979D File Offset: 0x0005799D
		// (set) Token: 0x06000C3E RID: 3134 RVA: 0x000597A5 File Offset: 0x000579A5
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		[Browsable(false)]
		public new InheritableBoolean RepeatHeaders
		{
			get
			{
				return base.RepeatHeaders;
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x1700029A RID: 666
		// (get) Token: 0x06000C3F RID: 3135 RVA: 0x000597AC File Offset: 0x000579AC
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public new GridEXFormatStyle SelectedInactiveFormatStyle
		{
			get
			{
				return base.SelectedInactiveFormatStyle;
			}
		}

		// Token: 0x1700029B RID: 667
		// (get) Token: 0x06000C40 RID: 3136 RVA: 0x000597B4 File Offset: 0x000579B4
		// (set) Token: 0x06000C41 RID: 3137 RVA: 0x000597BC File Offset: 0x000579BC
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public new SelectionMode SelectionMode
		{
			get
			{
				return base.SelectionMode;
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x1700029C RID: 668
		// (get) Token: 0x06000C42 RID: 3138 RVA: 0x000597C3 File Offset: 0x000579C3
		// (set) Token: 0x06000C43 RID: 3139 RVA: 0x000597CB File Offset: 0x000579CB
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		[Browsable(false)]
		public new bool ShowEmptyFields
		{
			get
			{
				return base.ShowEmptyFields;
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x1700029D RID: 669
		// (get) Token: 0x06000C44 RID: 3140 RVA: 0x000597D2 File Offset: 0x000579D2
		// (set) Token: 0x06000C45 RID: 3141 RVA: 0x000597DA File Offset: 0x000579DA
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		[Browsable(false)]
		public new GridEXTable RootTable
		{
			get
			{
				return base.RootTable;
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x06000C46 RID: 3142 RVA: 0x000597E1 File Offset: 0x000579E1
		protected override void OnRootTableChanged(EventArgs e)
		{
			if (base.RootTable == null)
			{
				base.RootTable = new GridEXTable();
				return;
			}
			base.OnRootTableChanged(e);
		}

		// Token: 0x1700029E RID: 670
		// (get) Token: 0x06000C47 RID: 3143 RVA: 0x000597FE File Offset: 0x000579FE
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public new GridEXTableCollection Tables
		{
			get
			{
				return base.Tables;
			}
		}

		// Token: 0x1700029F RID: 671
		// (get) Token: 0x06000C48 RID: 3144 RVA: 0x00059806 File Offset: 0x00057A06
		// (set) Token: 0x06000C49 RID: 3145 RVA: 0x0005980E File Offset: 0x00057A0E
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		[Browsable(false)]
		public new int TableSpacing
		{
			get
			{
				return base.TableSpacing;
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x170002A0 RID: 672
		// (get) Token: 0x06000C4A RID: 3146 RVA: 0x00059815 File Offset: 0x00057A15
		// (set) Token: 0x06000C4B RID: 3147 RVA: 0x0005981D File Offset: 0x00057A1D
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		[Browsable(false)]
		public new InheritableBoolean TotalRow
		{
			get
			{
				return base.TotalRow;
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x170002A1 RID: 673
		// (get) Token: 0x06000C4C RID: 3148 RVA: 0x00059824 File Offset: 0x00057A24
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public new GridEXFormatStyle TotalRowFormatStyle
		{
			get
			{
				return base.TotalRowFormatStyle;
			}
		}

		// Token: 0x170002A2 RID: 674
		// (get) Token: 0x06000C4D RID: 3149 RVA: 0x0005982C File Offset: 0x00057A2C
		// (set) Token: 0x06000C4E RID: 3150 RVA: 0x00059834 File Offset: 0x00057A34
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		[Browsable(false)]
		public new Color TreeLineColor
		{
			get
			{
				return base.TreeLineColor;
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x170002A3 RID: 675
		// (get) Token: 0x06000C4F RID: 3151 RVA: 0x0005983B File Offset: 0x00057A3B
		// (set) Token: 0x06000C50 RID: 3152 RVA: 0x00059843 File Offset: 0x00057A43
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		[DefaultValue(IncrementalSearchMode.None)]
		public new IncrementalSearchMode IncrementalSearchMode
		{
			get
			{
				return base.IncrementalSearchMode;
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x170002A4 RID: 676
		// (get) Token: 0x06000C51 RID: 3153 RVA: 0x0005984A File Offset: 0x00057A4A
		// (set) Token: 0x06000C52 RID: 3154 RVA: 0x00059852 File Offset: 0x00057A52
		[Browsable(false)]
		[DefaultValue(null)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public new GridEXColumn SearchColumn
		{
			get
			{
				return base.SearchColumn;
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x170002A5 RID: 677
		// (get) Token: 0x06000C53 RID: 3155 RVA: 0x00059859 File Offset: 0x00057A59
		// (set) Token: 0x06000C54 RID: 3156 RVA: 0x00059861 File Offset: 0x00057A61
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		[Browsable(false)]
		public new bool TreeLines
		{
			get
			{
				return base.TreeLines;
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x170002A6 RID: 678
		// (get) Token: 0x06000C55 RID: 3157 RVA: 0x00059868 File Offset: 0x00057A68
		// (set) Token: 0x06000C56 RID: 3158 RVA: 0x00059870 File Offset: 0x00057A70
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		[Browsable(false)]
		public new View View
		{
			get
			{
				return base.View;
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x170002A7 RID: 679
		// (get) Token: 0x06000C57 RID: 3159 RVA: 0x00059877 File Offset: 0x00057A77
		// (set) Token: 0x06000C58 RID: 3160 RVA: 0x0005987F File Offset: 0x00057A7F
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public new InheritableBoolean ExpandableGroups
		{
			get
			{
				return base.ExpandableGroups;
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x170002A8 RID: 680
		// (get) Token: 0x06000C59 RID: 3161 RVA: 0x00059886 File Offset: 0x00057A86
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public new ControlStyle ControlStyle
		{
			get
			{
				return base.ControlStyle;
			}
		}

		// Token: 0x170002A9 RID: 681
		// (get) Token: 0x06000C5A RID: 3162 RVA: 0x0005988E File Offset: 0x00057A8E
		[Browsable(false)]
		public GridEXColumnCollection Columns
		{
			get
			{
				return this.RootTable.Columns;
			}
		}

		// Token: 0x170002AA RID: 682
		// (get) Token: 0x06000C5B RID: 3163 RVA: 0x0005989B File Offset: 0x00057A9B
		[Browsable(false)]
		public GridEXSortKeyCollection SortKeys
		{
			get
			{
				return base.RootTable.SortKeys;
			}
		}

		// Token: 0x170002AB RID: 683
		// (get) Token: 0x06000C5C RID: 3164 RVA: 0x000598A8 File Offset: 0x00057AA8
		[Browsable(false)]
		public GridEXFormatConditionCollection FormatConditions
		{
			get
			{
				return base.RootTable.FormatConditions;
			}
		}

		// Token: 0x170002AC RID: 684
		// (get) Token: 0x06000C5D RID: 3165 RVA: 0x000598B5 File Offset: 0x00057AB5
		// (set) Token: 0x06000C5E RID: 3166 RVA: 0x000598C2 File Offset: 0x00057AC2
		[DefaultValue(CellLayoutMode.UseColumns)]
		[Description("Indicates how coluwns will be rendered.")]
		public CellLayoutMode CellLayoutMode
		{
			get
			{
				return base.RootTable.CellLayoutMode;
			}
			set
			{
				base.RootTable.CellLayoutMode = value;
			}
		}

		// Token: 0x170002AD RID: 685
		// (get) Token: 0x06000C5F RID: 3167 RVA: 0x000598D0 File Offset: 0x00057AD0
		[Browsable(false)]
		public GridEXColumnSetCollection ColumnSets
		{
			get
			{
				return base.RootTable.ColumnSets;
			}
		}

		// Token: 0x170002AE RID: 686
		// (get) Token: 0x06000C60 RID: 3168 RVA: 0x000598DD File Offset: 0x00057ADD
		// (set) Token: 0x06000C61 RID: 3169 RVA: 0x000598EA File Offset: 0x00057AEA
		[Description("Indicates how many lines tall will be the column set headers.")]
		[DefaultValue(1)]
		public int ColumnSetHeaderLines
		{
			get
			{
				return base.RootTable.ColumnSetHeaderLines;
			}
			set
			{
				base.RootTable.ColumnSetHeaderLines = value;
			}
		}

		// Token: 0x170002AF RID: 687
		// (get) Token: 0x06000C62 RID: 3170 RVA: 0x000598F8 File Offset: 0x00057AF8
		// (set) Token: 0x06000C63 RID: 3171 RVA: 0x00059905 File Offset: 0x00057B05
		[DefaultValue(2)]
		[Description("Indicates how many row levels will the dropdown have in a column set layout.")]
		public int ColumnSetRowCount
		{
			get
			{
				return base.RootTable.ColumnSetRowCount;
			}
			set
			{
				base.RootTable.ColumnSetRowCount = value;
			}
		}

		// Token: 0x06000C64 RID: 3172 RVA: 0x00059913 File Offset: 0x00057B13
		public void ApplyFilter(GridEXFilterCondition condition)
		{
			base.RootTable.ApplyFilter(condition);
		}

		// Token: 0x170002B0 RID: 688
		// (get) Token: 0x06000C65 RID: 3173 RVA: 0x00059921 File Offset: 0x00057B21
		// (set) Token: 0x06000C66 RID: 3174 RVA: 0x0005992E File Offset: 0x00057B2E
		[DefaultValue(1)]
		[Description("Indicates how many lines tall the column headers are.")]
		public int HeaderLines
		{
			get
			{
				return base.RootTable.HeaderLines;
			}
			set
			{
				base.RootTable.HeaderLines = value;
			}
		}

		// Token: 0x170002B1 RID: 689
		// (get) Token: 0x06000C67 RID: 3175 RVA: 0x0005993C File Offset: 0x00057B3C
		// (set) Token: 0x06000C68 RID: 3176 RVA: 0x00059949 File Offset: 0x00057B49
		[Description("The width of the row headers.")]
		[DefaultValue(18)]
		public int RowHeaderWidth
		{
			get
			{
				return base.RootTable.RowHeaderWidth;
			}
			set
			{
				base.RootTable.RowHeaderWidth = value;
			}
		}

		// Token: 0x170002B2 RID: 690
		// (get) Token: 0x06000C69 RID: 3177 RVA: 0x00059957 File Offset: 0x00057B57
		// (set) Token: 0x06000C6A RID: 3178 RVA: 0x00059964 File Offset: 0x00057B64
		[Description("Indicates the height of the rows.")]
		[DefaultValue(-1)]
		public int RowHeight
		{
			get
			{
				return base.RootTable.RowHeight;
			}
			set
			{
				base.RootTable.RowHeight = value;
			}
		}

		// Token: 0x170002B3 RID: 691
		// (get) Token: 0x06000C6B RID: 3179 RVA: 0x00059972 File Offset: 0x00057B72
		[Browsable(false)]
		public GridEXGroupCollection Groups
		{
			get
			{
				return base.RootTable.Groups;
			}
		}

		// Token: 0x06000C6C RID: 3180 RVA: 0x00059980 File Offset: 0x00057B80
		protected override void OnSelectionChanged(EventArgs e)
		{
			base.OnSelectionChanged(e);
			if (this.b && !(base.Parent is JNSED))
			{
				GridEXRow row = base.GetRow();
				if (row != null && row.RowType != RowType.Record)
				{
					base.EnsureVisible();
					base.Row = -3;
				}
			}
		}

		// Token: 0x170002B4 RID: 692
		// (get) Token: 0x06000C6D RID: 3181 RVA: 0x000599C9 File Offset: 0x00057BC9
		// (set) Token: 0x06000C6E RID: 3182 RVA: 0x000599D1 File Offset: 0x00057BD1
		[Description("The key used to identify the object in a colletion.")]
		public string Key
		{
			get
			{
				return this.c;
			}
			set
			{
				this.c = value;
			}
		}

		// Token: 0x170002B5 RID: 693
		// (get) Token: 0x06000C6F RID: 3183 RVA: 0x000599DA File Offset: 0x00057BDA
		// (set) Token: 0x06000C70 RID: 3184 RVA: 0x000599E2 File Offset: 0x00057BE2
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public new object DataSource
		{
			get
			{
				return base.DataSource;
			}
			set
			{
				base.DataSource = value;
			}
		}

		// Token: 0x170002B6 RID: 694
		// (get) Token: 0x06000C71 RID: 3185 RVA: 0x000599EB File Offset: 0x00057BEB
		// (set) Token: 0x06000C72 RID: 3186 RVA: 0x000599F3 File Offset: 0x00057BF3
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public new string DataMember
		{
			get
			{
				return base.DataMember;
			}
			set
			{
				base.DataMember = value;
			}
		}

		// Token: 0x170002B7 RID: 695
		// (get) Token: 0x06000C73 RID: 3187 RVA: 0x000599FC File Offset: 0x00057BFC
		// (set) Token: 0x06000C74 RID: 3188 RVA: 0x00059A04 File Offset: 0x00057C04
		[DefaultValue(null)]
		[Editor(typeof(ColumnEditor), typeof(UITypeEditor))]
		[TypeConverter(typeof(ColumnConverter))]
		[Description("Represents the GridEXColumn object that contains the image to associote with a value.")]
		public GridEXColumn ImageColumn
		{
			get
			{
				return this.a;
			}
			set
			{
				if (value != null && value.a() != this.Columns)
				{
					throw new InvalidOperationException(global::a.a("ᒬᓘᓕᓞᓖᓗᒉᓖᓞᓜᓝᒉᓋᓎᓕᓘᓗᓐᒉᓝᓘᒉᓝᓑᓎᒉᒬᓘᓕᓞᓖᓗᓜᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒉᓘᓏᒉᓝᓑᓎᒉᓌᓘᓗᓝᓛᓘᓕᒗ"));
				}
				this.a = value;
			}
		}

		// Token: 0x06000C75 RID: 3189 RVA: 0x00059A2E File Offset: 0x00057C2E
		protected override void OnRowCountChanged(EventArgs e)
		{
			if (this.a != null)
			{
				this.a.OnComputeRows();
			}
		}

		// Token: 0x170002B8 RID: 696
		// (get) Token: 0x06000C76 RID: 3190 RVA: 0x00059A43 File Offset: 0x00057C43
		// (set) Token: 0x06000C77 RID: 3191 RVA: 0x00059A4B File Offset: 0x00057C4B
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public new bool AcceptsEscape
		{
			get
			{
				return base.AcceptsEscape;
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x170002B9 RID: 697
		// (get) Token: 0x06000C78 RID: 3192 RVA: 0x00059A52 File Offset: 0x00057C52
		// (set) Token: 0x06000C79 RID: 3193 RVA: 0x00059A5A File Offset: 0x00057C5A
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public new bool CenterSingleCard
		{
			get
			{
				return base.CenterSingleCard;
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x170002BA RID: 698
		// (get) Token: 0x06000C7A RID: 3194 RVA: 0x00059A61 File Offset: 0x00057C61
		// (set) Token: 0x06000C7B RID: 3195 RVA: 0x00059A69 File Offset: 0x00057C69
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public new bool DelayEditionOnClick
		{
			get
			{
				return base.DelayEditionOnClick;
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x170002BB RID: 699
		// (get) Token: 0x06000C7C RID: 3196 RVA: 0x00059A70 File Offset: 0x00057C70
		// (set) Token: 0x06000C7D RID: 3197 RVA: 0x00059A78 File Offset: 0x00057C78
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public new CellSelectionMode CellSelectionMode
		{
			get
			{
				return base.CellSelectionMode;
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x170002BC RID: 700
		// (get) Token: 0x06000C7E RID: 3198 RVA: 0x00059A7F File Offset: 0x00057C7F
		// (set) Token: 0x06000C7F RID: 3199 RVA: 0x00059A87 File Offset: 0x00057C87
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public new EnterKeyBehavior EnterKeyBehavior
		{
			get
			{
				return base.EnterKeyBehavior;
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x170002BD RID: 701
		// (get) Token: 0x06000C80 RID: 3200 RVA: 0x00059A8E File Offset: 0x00057C8E
		// (set) Token: 0x06000C81 RID: 3201 RVA: 0x00059A9A File Offset: 0x00057C9A
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		[Browsable(false)]
		public new string GroupByBoxInfoText
		{
			get
			{
				return global::a.a("");
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x170002BE RID: 702
		// (get) Token: 0x06000C82 RID: 3202 RVA: 0x00059AA1 File Offset: 0x00057CA1
		// (set) Token: 0x06000C83 RID: 3203 RVA: 0x00059AA9 File Offset: 0x00057CA9
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public new bool HasEditorsControlStyle
		{
			get
			{
				return base.HasEditorsControlStyle;
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x170002BF RID: 703
		// (get) Token: 0x06000C84 RID: 3204 RVA: 0x00059AB0 File Offset: 0x00057CB0
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public new GridEXFormatStyle RowWithErrorsFormatStyle
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x170002C0 RID: 704
		// (get) Token: 0x06000C85 RID: 3205 RVA: 0x00059AB7 File Offset: 0x00057CB7
		// (set) Token: 0x06000C86 RID: 3206 RVA: 0x00059ABF File Offset: 0x00057CBF
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		[Browsable(false)]
		public new TabKeyBehavior TabKeyBehavior
		{
			get
			{
				return base.TabKeyBehavior;
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x170002C1 RID: 705
		// (get) Token: 0x06000C87 RID: 3207 RVA: 0x00059AC6 File Offset: 0x00057CC6
		// (set) Token: 0x06000C88 RID: 3208 RVA: 0x00059ACE File Offset: 0x00057CCE
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public new bool UpdateOnLeave
		{
			get
			{
				return base.UpdateOnLeave;
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x170002C2 RID: 706
		// (get) Token: 0x06000C89 RID: 3209 RVA: 0x00059AD5 File Offset: 0x00057CD5
		// (set) Token: 0x06000C8A RID: 3210 RVA: 0x00059AE2 File Offset: 0x00057CE2
		[DefaultValue(false)]
		[Description("Indicates whether to display preview rows.")]
		public bool PreviewRow
		{
			get
			{
				return base.RootTable.PreviewRow;
			}
			set
			{
				base.RootTable.PreviewRow = value;
			}
		}

		// Token: 0x170002C3 RID: 707
		// (get) Token: 0x06000C8B RID: 3211 RVA: 0x00059AF0 File Offset: 0x00057CF0
		// (set) Token: 0x06000C8C RID: 3212 RVA: 0x00059AFD File Offset: 0x00057CFD
		[Description("Specifies the distance to indent the text in the preview row.")]
		[DefaultValue(16)]
		public int PreviewRowLeftMargin
		{
			get
			{
				return base.RootTable.PreviewRowLeftMargin;
			}
			set
			{
				base.RootTable.PreviewRowLeftMargin = value;
			}
		}

		// Token: 0x170002C4 RID: 708
		// (get) Token: 0x06000C8D RID: 3213 RVA: 0x00059B0B File Offset: 0x00057D0B
		// (set) Token: 0x06000C8E RID: 3214 RVA: 0x00059B18 File Offset: 0x00057D18
		[Description("Specifies the number of lines to be displayed in preview rows.")]
		[DefaultValue(3)]
		public int PreviewRowLines
		{
			get
			{
				return base.RootTable.PreviewRowLines;
			}
			set
			{
				base.RootTable.PreviewRowLines = value;
			}
		}

		// Token: 0x170002C5 RID: 709
		// (get) Token: 0x06000C8F RID: 3215 RVA: 0x00059B26 File Offset: 0x00057D26
		// (set) Token: 0x06000C90 RID: 3216 RVA: 0x00059B33 File Offset: 0x00057D33
		[Description("Specifies the property of the data source whose contents you want to display in the preview row.")]
		[DefaultValue("")]
		public string PreviewRowMember
		{
			get
			{
				return base.RootTable.PreviewRowMember;
			}
			set
			{
				base.RootTable.PreviewRowMember = value;
			}
		}

		// Token: 0x06000C91 RID: 3217 RVA: 0x00059B44 File Offset: 0x00057D44
		internal object c(object A_1)
		{
			GridEXColumn gridEXColumn = this.b(this.a);
			if (gridEXColumn != null)
			{
				JanusRow janusRow = base.aQ().FindDataRow(A_1);
				if (janusRow != null)
				{
					return gridEXColumn.a(janusRow);
				}
			}
			PropertyDescriptor propertyDescriptor = this.a(this.a);
			if (propertyDescriptor != null && A_1 != null)
			{
				return propertyDescriptor.GetValue(A_1);
			}
			return null;
		}

		// Token: 0x06000C92 RID: 3218 RVA: 0x00059B98 File Offset: 0x00057D98
		private IJanusValueItem d(object A_1)
		{
			if (A_1 == null)
			{
				return null;
			}
			IJanusValueItem janusValueItem = new JNSCK(A_1);
			janusValueItem.Value = this.c(A_1);
			janusValueItem.Image = this.a(janusValueItem.Value);
			janusValueItem.Text = this.a(janusValueItem.Value, global::a.a(""));
			return janusValueItem;
		}

		// Token: 0x06000C93 RID: 3219 RVA: 0x00059BF0 File Offset: 0x00057DF0
		IJanusValueItem ILookUpTable.GetItemFromText(string text)
		{
			object value = this.c(text);
			return this.d(this.FindItem(value));
		}

		// Token: 0x06000C94 RID: 3220 RVA: 0x00059C12 File Offset: 0x00057E12
		IJanusValueItem ILookUpTable.GetItemFromValue(object value)
		{
			return this.d(this.FindItem(value));
		}

		// Token: 0x170002C6 RID: 710
		// (get) Token: 0x06000C95 RID: 3221 RVA: 0x00059C21 File Offset: 0x00057E21
		bool ILookUpTable.ReplaceValues
		{
			get
			{
				return this.c;
			}
		}

		// Token: 0x06000C96 RID: 3222 RVA: 0x00059C29 File Offset: 0x00057E29
		internal new void b(int A_1)
		{
			this.b = A_1;
		}

		// Token: 0x06000C97 RID: 3223 RVA: 0x00059C34 File Offset: 0x00057E34
		internal new void a(Rectangle A_1, object A_2)
		{
			if (!base.IsHandleCreated)
			{
				base.CreateControl();
			}
			this.Cursor = Cursors.Arrow;
			this.Visible = false;
			if (A_2 is MultiColumnCombo)
			{
				base.Location = new Point(0, 0);
				base.Parent = (A_2 as Control);
			}
			base.b(false);
			this.a = (JNSC)A_2;
			this.b = A_1.Width;
			this.a(A_1.Width);
			this.a = JNSDB.a(base.Handle, IntPtr.Zero);
			Point location;
			if (this.RightToLeft == RightToLeft.No)
			{
				location = new Point(A_1.X, A_1.Bottom + 1);
			}
			else
			{
				location = new Point(A_1.Right - base.Width, A_1.Bottom + 1);
			}
			Screen screen = Screen.FromRectangle(A_1);
			if (screen == null)
			{
				screen = Screen.PrimaryScreen;
			}
			Rectangle bounds = screen.Bounds;
			if (location.X + base.Width > bounds.Right)
			{
				location.X = bounds.Right - base.Width;
			}
			if (location.X < bounds.Left)
			{
				location.X = bounds.Left;
			}
			if (location.Y + base.Height > bounds.Bottom)
			{
				if (A_1.Y > bounds.Bottom - A_1.Bottom)
				{
					location.Y = A_1.Y - base.Height;
					if (location.Y < bounds.Top)
					{
						location.Y = bounds.Top;
						base.Height = A_1.Y;
					}
				}
				else
				{
					base.Height = bounds.Bottom - A_1.Bottom;
				}
			}
			base.Location = location;
			base.c(true);
			base.CurrentColumn = null;
			base.n();
			JNSDB.a(base.Handle, new IntPtr(-1), 0, 0, 0, 0, 3);
			this.Visible = true;
			base.k().n();
		}

		// Token: 0x06000C98 RID: 3224 RVA: 0x00059E30 File Offset: 0x00058030
		internal new void b(bool A_1)
		{
			if (!base.l())
			{
				return;
			}
			base.c(false);
			JNSDI.a(this, false);
			JNSDB.b(base.Handle, 0);
			if (this.a != IntPtr.Zero)
			{
				JNSDB.a(base.Handle, this.a);
				this.a = IntPtr.Zero;
			}
			if (this.a != null)
			{
				this.a.OnDropListHide(A_1);
				if (base.l())
				{
					return;
				}
				this.a = null;
			}
			this.a.Enabled = false;
			this.a = false;
		}

		// Token: 0x170002C7 RID: 711
		// (get) Token: 0x06000C99 RID: 3225 RVA: 0x00059EC8 File Offset: 0x000580C8
		protected override CreateParams CreateParams
		{
			get
			{
				CreateParams createParams = base.CreateParams;
				createParams.ExStyle |= 128;
				return createParams;
			}
		}

		// Token: 0x06000C9A RID: 3226 RVA: 0x00059EEF File Offset: 0x000580EF
		private void g()
		{
			this.b = new Timer();
			this.b.Interval = 20;
			this.b.Tick += this.b;
			this.b.Enabled = true;
		}

		// Token: 0x06000C9B RID: 3227 RVA: 0x00059F2C File Offset: 0x0005812C
		private new void b(object A_1, EventArgs A_2)
		{
			if (this.Visible)
			{
				JNSDI.a(this, true);
			}
			if (this.b != null)
			{
				this.b.Stop();
				this.b.Tick -= this.b;
				this.b.Dispose();
				this.b = null;
			}
		}

		// Token: 0x06000C9C RID: 3228 RVA: 0x00059F84 File Offset: 0x00058184
		[SecurityPermission(SecurityAction.LinkDemand, UnmanagedCode = true)]
		protected override void WndProc(ref Message msg)
		{
			if (msg.Msg == 31)
			{
				this.b(true);
				base.WndProc(ref msg);
				return;
			}
			base.WndProc(ref msg);
		}

		// Token: 0x06000C9D RID: 3229 RVA: 0x00059FA8 File Offset: 0x000581A8
		internal new void h()
		{
			if (this.a == null)
			{
				if (base.CurrencyManager == null)
				{
					return;
				}
				GridEXColumn gridEXColumn = this.b(this.a);
				GridEXColumn gridEXColumn2 = this.b(this.b);
				if (gridEXColumn != null && gridEXColumn2 != null)
				{
					JanusRow[] dataRows = base.aQ().RootRow.GetDataRows(this.RootTable, true);
					this.a = new Hashtable(dataRows.Length);
					for (int i = 0; i < dataRows.Length; i++)
					{
						object obj = gridEXColumn.a(dataRows[i]);
						if (obj == null)
						{
							obj = DBNull.Value;
						}
						if (!this.a.Contains(new JNSDV(obj)))
						{
							GridEXRow gridEXRow = base.g(dataRows[i]);
							if (gridEXRow != null)
							{
								this.a.Add(new JNSDV(obj), gridEXRow.Cells[gridEXColumn2].Text);
							}
						}
					}
					return;
				}
				PropertyDescriptor propertyDescriptor = this.a(this.a);
				PropertyDescriptor propertyDescriptor2 = this.a(this.b);
				if (propertyDescriptor != null && propertyDescriptor2 != null)
				{
					this.a = new Hashtable(base.CurrencyManager.Count);
					for (int j = 0; j < base.CurrencyManager.Count; j++)
					{
						object value = propertyDescriptor.GetValue(base.CurrencyManager.List[j]);
						if (value == null)
						{
							value = DBNull.Value;
						}
						if (!this.a.Contains(new JNSDV(value)))
						{
							this.a.Add(new JNSDV(value), JNSDI.a(propertyDescriptor2.GetValue(base.CurrencyManager.List[j])));
						}
					}
				}
			}
		}

		// Token: 0x06000C9E RID: 3230 RVA: 0x0005A145 File Offset: 0x00058345
		internal new void i()
		{
			this.a = null;
		}

		// Token: 0x06000C9F RID: 3231 RVA: 0x0005A150 File Offset: 0x00058350
		protected override void OnDataSourceManagerRowChange(JanusRow row, RowChangeType change)
		{
			switch (change)
			{
			case RowChangeType.Delete:
			case RowChangeType.Add:
			case RowChangeType.ChildRowReset:
				this.i();
				if (this.a != null)
				{
					this.a.OnComputeRows();
				}
				break;
			case RowChangeType.Move:
				break;
			default:
				return;
			}
		}

		// Token: 0x06000CA0 RID: 3232 RVA: 0x0005A194 File Offset: 0x00058394
		internal new void j()
		{
			if (!base.IsHandleCreated)
			{
				Graphics graphics = base.CreateGraphics();
				graphics.Dispose();
			}
		}

		// Token: 0x0400044F RID: 1103
		internal new CheckedComboBox a;

		// Token: 0x04000450 RID: 1104
		internal new GridEXDropDownCollection a;

		// Token: 0x04000451 RID: 1105
		private new Container a;

		// Token: 0x04000452 RID: 1106
		internal new Timer a;

		// Token: 0x04000453 RID: 1107
		internal new JNSC a;

		// Token: 0x04000454 RID: 1108
		private new int a = 8;

		// Token: 0x04000455 RID: 1109
		private new bool a;

		// Token: 0x04000456 RID: 1110
		private new bool b = true;

		// Token: 0x04000457 RID: 1111
		private new string a = global::a.a("");

		// Token: 0x04000458 RID: 1112
		private new string b = global::a.a("");

		// Token: 0x04000459 RID: 1113
		private new bool c = true;

		// Token: 0x0400045A RID: 1114
		private new string c = string.Empty;

		// Token: 0x0400045B RID: 1115
		private new GridEXColumn a;

		// Token: 0x0400045C RID: 1116
		private new IntPtr a = IntPtr.Zero;

		// Token: 0x0400045D RID: 1117
		private new int b;

		// Token: 0x0400045E RID: 1118
		private new Timer b;

		// Token: 0x0400045F RID: 1119
		private new Hashtable a;
	}
}
