using System;
using System.Drawing;
using System.Security;
using System.Security.Permissions;
using System.Windows.Forms;
using Janus.Windows.GridEX.EditControls;
using Janus.Windows.GridEX.Internal;

namespace Janus.Windows.GridEX
{
	// Token: 0x0200011F RID: 287
	public partial class GridEXFieldChooser : Form
	{
		// Token: 0x060018E3 RID: 6371 RVA: 0x000992B0 File Offset: 0x000974B0
		internal GridEXFieldChooser()
		{
			this.b();
		}

		// Token: 0x060018E4 RID: 6372 RVA: 0x000992C0 File Offset: 0x000974C0
		private void a(GridEXValueListItemCollection A_1, GridEXTable A_2)
		{
			string text = global::a.a("");
			for (int i = 0; i < A_2.HierarchyLevel; i++)
			{
				text += global::a.a("ᒉᒉᒉ");
			}
			text += A_2.Caption;
			A_1.Add(new GridEXValueListItem(A_2, text, -1));
			this.a(A_1, A_2.ChildTables);
		}

		// Token: 0x060018E5 RID: 6373 RVA: 0x00099324 File Offset: 0x00097524
		private void a(GridEXValueListItemCollection A_1, GridEXChildTableCollection A_2)
		{
			foreach (object obj in A_2)
			{
				GridEXTable a_ = (GridEXTable)obj;
				this.a(A_1, a_);
			}
		}

		// Token: 0x060018E6 RID: 6374 RVA: 0x0009937C File Offset: 0x0009757C
		internal void a(GridEX A_1, GridEXTable A_2, bool A_3)
		{
			UIPermission uipermission = new UIPermission(UIPermissionWindow.AllWindows);
			uipermission.Assert();
			try
			{
				this.a = A_1;
				this.a.GridEX = this.a;
				this.a.VisualStyle = this.a.VisualStyle;
				if (this.a.a(ThemedArea.ScrollBars))
				{
					this.a.UseThemes = true;
				}
				this.a.VisualStyleManager = this.a.VisualStyleManager;
				this.a.ColorScheme = this.a.ColorScheme;
				this.a.Table = A_2;
				int num = this.a.Height + 6;
				if (A_3 && this.a.Hierarchical && this.a.RootTable.h())
				{
					if (this.a != null)
					{
						this.a.ValueChanged -= this.a;
						this.a.Dispose();
						this.a = null;
					}
					GridEXValueListItemCollection gridEXValueListItemCollection = new GridEXValueListItemCollection(null);
					this.a(gridEXValueListItemCollection, this.a.RootTable);
					switch (this.a.BorderStyle)
					{
					case BorderStyle.Flat:
					case BorderStyle.RaisedLight3D:
					case BorderStyle.SunkenLight3D:
						this.a = 1;
						break;
					case BorderStyle.Raised:
					case BorderStyle.Sunken:
						this.a = 2;
						break;
					default:
						this.a = 0;
						break;
					}
					this.a(A_1, A_2, gridEXValueListItemCollection);
					num += this.a.Height + 2;
					this.a.Location = new Point(2, this.a.Height + 6);
				}
				else
				{
					if (this.a != null)
					{
						this.a.ValueChanged -= this.a;
						this.a.Dispose();
						this.a = null;
					}
					this.a.Location = new Point(2, 4);
				}
				this.SetClientSizeCore(this.a.Width + 4, num);
				Size size = base.Size;
				try
				{
					Control control = JNSDI.b(A_1);
					Point location = control.ClientRectangle.Location;
					int num2 = control.PointToScreen(location).X + control.Bounds.Width + 4;
					if (num2 + base.Width > SystemInformation.VirtualScreen.Right)
					{
						num2 = SystemInformation.VirtualScreen.Right - base.Width;
					}
					location = A_1.ClientRectangle.Location;
					base.Location = new Point(num2, A_1.PointToScreen(location).Y);
				}
				catch
				{
				}
				base.FormBorderStyle = FormBorderStyle.FixedToolWindow;
				base.MaximizeBox = false;
				base.MinimizeBox = false;
				this.a.Anchor = (AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
			base.Show();
		}

		// Token: 0x060018E7 RID: 6375 RVA: 0x0009967C File Offset: 0x0009787C
		private void a()
		{
			base.ClientSize = new Size(340, 310);
			base.FormBorderStyle = FormBorderStyle.FixedToolWindow;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = global::a.a("ᒰᓛᓒᓍᒮᓁᒯᓒᓎᓕᓍᒬᓑᓘᓘᓜᓎᓛ");
		}

		// Token: 0x060018E8 RID: 6376 RVA: 0x000996B8 File Offset: 0x000978B8
		private void a(GridEX A_1, GridEXTable A_2, GridEXValueListItemCollection A_3)
		{
			this.a = new MultiColumnCombo();
			this.a.VisualStyle = A_1.VisualStyle;
			if (this.a.UseThemes)
			{
				this.a.ControlThemedAreas = ControlThemedAreas.All;
			}
			else
			{
				this.a.ControlThemedAreas = ControlThemedAreas.None;
			}
			this.a.VisualStyleManager = A_1.VisualStyleManager;
			this.a.ColorScheme = A_1.ColorScheme;
			this.a.DataSource = A_3;
			this.a.ValueMember = global::a.a("ᒿᓊᓕᓞᓎ");
			this.a.DisplayMember = global::a.a("ᒽᓎᓡᓝ");
			this.a.DropDownList.GridLines = GridLines.None;
			this.a.DropDownList.ColumnAutoResize = true;
			this.a.DropDownList.ColumnHeaders = InheritableBoolean.False;
			this.a.DropDownList.Columns.Add(global::a.a("ᒽᓎᓡᓝ"), ColumnType.Text);
			this.a.Value = A_2;
			this.a.ValueChanged += this.a;
			this.a.BackColor = A_1.ControlStyle.WindowColor;
			this.a.ForeColor = A_1.ControlStyle.WindowTextColor;
			this.a.ComboStyle = ComboStyle.DropDownList;
			this.a.VisualStyle = A_1.VisualStyle;
			this.a.Location = new Point(2, 4);
			this.a.Size = new Size(base.ClientRectangle.Width - 4, (int)this.Font.GetHeight() + 2 + this.a * 2);
			this.a.Anchor = (AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right);
			base.Controls.Add(this.a);
		}

		// Token: 0x060018E9 RID: 6377 RVA: 0x00099888 File Offset: 0x00097A88
		private void a(object A_1, EventArgs A_2)
		{
			GridEXValueListItem gridEXValueListItem = (GridEXValueListItem)this.a.SelectedItem;
			if (gridEXValueListItem == null)
			{
				gridEXValueListItem = ((GridEXValueListItemCollection)this.a.DataSource)[0];
			}
			this.a.Table = (GridEXTable)gridEXValueListItem.Value;
		}

		// Token: 0x060018EA RID: 6378 RVA: 0x000998D8 File Offset: 0x00097AD8
		protected override void OnClosed(EventArgs e)
		{
			base.OnClosed(e);
			base.Visible = false;
			if (this.a != null)
			{
				this.a.aN();
			}
			base.Owner = null;
			this.a = null;
			this.a.GridEX = null;
			this.a.Table = null;
		}

		// Token: 0x060018EB RID: 6379 RVA: 0x0009992C File Offset: 0x00097B2C
		private void b()
		{
			this.a = new GridEXFieldChooserControl();
			base.SuspendLayout();
			this.a.Location = new Point(8, 40);
			this.a.Name = global::a.a("ᓌᓘᓕᓞᓖᓗᒵᓒᓜᓝ");
			this.a.Size = new Size(156, 248);
			this.a.TabIndex = 0;
			this.a.Text = global::a.a("ᓌᓘᓕᓞᓖᓗᒵᓒᓜᓝᒚ");
			base.ClientSize = new Size(170, 298);
			base.Controls.AddRange(new Control[]
			{
				this.a
			});
			base.FormBorderStyle = FormBorderStyle.FixedToolWindow;
			base.Name = global::a.a("ᒯᓒᓎᓕᓍᒬᓑᓘᓘᓜᓎᓛ");
			base.StartPosition = FormStartPosition.Manual;
			this.Text = global::a.a("ᒯᓒᓎᓕᓍᒉᒬᓑᓘᓘᓜᓎᓛ");
			base.ResumeLayout(false);
		}

		// Token: 0x060018EC RID: 6380 RVA: 0x00099A13 File Offset: 0x00097C13
		protected override void OnResize(EventArgs e)
		{
			base.OnResize(e);
			if (base.WindowState != FormWindowState.Normal)
			{
				base.WindowState = FormWindowState.Normal;
			}
		}

		// Token: 0x060018ED RID: 6381 RVA: 0x00099A2C File Offset: 0x00097C2C
		internal bool c()
		{
			Point pt = base.PointToClient(Cursor.Position);
			Control control = null;
			UIPermission uipermission = new UIPermission(UIPermissionWindow.AllWindows);
			uipermission.Assert();
			try
			{
				control = base.GetChildAtPoint(pt);
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
			return control == this.a;
		}

		// Token: 0x040009AE RID: 2478
		private MultiColumnCombo a;

		// Token: 0x040009AF RID: 2479
		private GridEXFieldChooserControl a;

		// Token: 0x040009B0 RID: 2480
		private GridEX a;

		// Token: 0x040009B1 RID: 2481
		private int a;
	}
}
