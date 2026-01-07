using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Janus.Windows.GridEX.EditControls;
using Janus.Windows.GridEX.Internal;

namespace Janus.Windows.GridEX.Design.Designer
{
	// Token: 0x02000178 RID: 376
	[ToolboxItem(false)]
	internal class JNSCM : UserControl, JNSH
	{
		// Token: 0x06001A22 RID: 6690 RVA: 0x0009ABD8 File Offset: 0x00098DD8
		internal JNSCM()
		{
			this.f();
		}

		// Token: 0x06001A23 RID: 6691 RVA: 0x0009ABE6 File Offset: 0x00098DE6
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.a != null)
			{
				this.a.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x14000067 RID: 103
		// (add) Token: 0x06001A24 RID: 6692 RVA: 0x0009AC05 File Offset: 0x00098E05
		// (remove) Token: 0x06001A25 RID: 6693 RVA: 0x0009AC1E File Offset: 0x00098E1E
		public event EventHandler DataChanged
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				this.a = (EventHandler)Delegate.Combine(this.a, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				this.a = (EventHandler)Delegate.Remove(this.a, value);
			}
		}

		// Token: 0x06001A26 RID: 6694 RVA: 0x0009AC37 File Offset: 0x00098E37
		protected virtual void OnDataChanged(EventArgs e)
		{
			if (this.a != null)
			{
				this.a(this, e);
			}
		}

		// Token: 0x1700050A RID: 1290
		// (get) Token: 0x06001A27 RID: 6695 RVA: 0x0009AC4E File Offset: 0x00098E4E
		// (set) Token: 0x06001A28 RID: 6696 RVA: 0x0009AC56 File Offset: 0x00098E56
		GridEX JNSH.GridEX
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
					this.c();
				}
			}
		}

		// Token: 0x06001A29 RID: 6697 RVA: 0x0009AC6E File Offset: 0x00098E6E
		void JNSH.Unload()
		{
		}

		// Token: 0x06001A2A RID: 6698 RVA: 0x0009AC70 File Offset: 0x00098E70
		bool JNSH.CommitChanges()
		{
			return this.a == null || this.a.CommitChanges();
		}

		// Token: 0x06001A2B RID: 6699 RVA: 0x0009AC87 File Offset: 0x00098E87
		private void a()
		{
			this.b();
		}

		// Token: 0x06001A2C RID: 6700 RVA: 0x0009AC90 File Offset: 0x00098E90
		private void b()
		{
			ArrayList arrayList = new ArrayList();
			arrayList.Add(new GridEXValueListItem(null, global::a.a("ᒑᓗᓘᓗᓎᒒ"), -1));
			this.a(arrayList, this.a.Layouts, 0);
			this.a.ValueMember = global::a.a("ᒿᓊᓕᓞᓎ");
			this.a.DisplayMember = global::a.a("ᒽᓎᓡᓝ");
			this.a.DropDownList.Columns.Add(global::a.a("ᒽᓎᓡᓝ"));
			this.a.DropDownList.GridLines = GridLines.None;
			this.a.DropDownList.SetDataBinding(arrayList, global::a.a(""));
			this.a.Value = this.a.CurrentLayout;
			this.a.DropDownList.ColumnAutoResize = true;
			this.a.DropDownList.ColumnHeaders = InheritableBoolean.False;
		}

		// Token: 0x06001A2D RID: 6701 RVA: 0x0009AD7C File Offset: 0x00098F7C
		private void a(ArrayList A_1, GridEXLayoutCollection A_2, int A_3)
		{
			foreach (object obj in A_2)
			{
				GridEXLayout gridEXLayout = (GridEXLayout)obj;
				A_1.Add(new GridEXValueListItem(gridEXLayout, new string(' ', A_3 * 3) + this.a(A_2.IndexOf(gridEXLayout), gridEXLayout), -1));
				this.a(A_1, gridEXLayout.ChildLayouts, A_3 + 1);
			}
		}

		// Token: 0x06001A2E RID: 6702 RVA: 0x0009AE04 File Offset: 0x00099004
		private string a(int A_1, GridEXLayout A_2)
		{
			return string.Concat(new object[]
			{
				global::a.a("ᓄ"),
				A_1,
				global::a.a("ᓆᒉᒖᒉᒐ"),
				A_2.Key,
				global::a.a("ᒐ")
			});
		}

		// Token: 0x06001A2F RID: 6703 RVA: 0x0009AE58 File Offset: 0x00099058
		private void c()
		{
			if (this.a is GridEXDropDown)
			{
				this.a.Visible = false;
				this.a.Visible = false;
				this.b.Text = global::a.a("ᒭᓛᓘᓙᒉᒭᓘᓠᓗᒉᒭᓎᓜᓒᓐᓗᓎᓛ");
			}
			else
			{
				this.a.Visible = true;
				this.a.Visible = true;
				this.a();
				this.b.Text = global::a.a("ᒰᓛᓒᓍᒮᓁᒉᒭᓎᓜᓒᓐᓗᓎᓛ");
			}
			this.d();
		}

		// Token: 0x06001A30 RID: 6704 RVA: 0x0009AEDA File Offset: 0x000990DA
		private void d()
		{
			this.c(null);
			this.e();
			this.a(this.a);
		}

		// Token: 0x06001A31 RID: 6705 RVA: 0x0009AEF5 File Offset: 0x000990F5
		private void a(object A_1)
		{
			this.a(this.a.Nodes, A_1);
		}

		// Token: 0x06001A32 RID: 6706 RVA: 0x0009AF0C File Offset: 0x0009910C
		private bool a(TreeNodeCollection A_1, object A_2)
		{
			foreach (object obj in A_1)
			{
				TreeNode treeNode = (TreeNode)obj;
				if (treeNode.Tag == A_2)
				{
					treeNode.EnsureVisible();
					this.a.SelectedNode = treeNode;
					return true;
				}
				if (this.a(treeNode.Nodes, A_2))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001A33 RID: 6707 RVA: 0x0009AF90 File Offset: 0x00099190
		private void e()
		{
			this.a.Nodes.Clear();
			this.a.Nodes.Add(this.b(this.a));
			int width = this.a.Width;
			this.a.Width = 0;
			this.a.Width = width;
		}

		// Token: 0x06001A34 RID: 6708 RVA: 0x0009AFF0 File Offset: 0x000991F0
		private TreeNode b(object A_1)
		{
			TreeNode treeNode = null;
			if (A_1 is GridEXDropDown)
			{
				treeNode = this.a((GridEXDropDown)A_1);
			}
			else if (A_1 is GridEX)
			{
				treeNode = this.a((GridEX)A_1);
			}
			else if (A_1 is GridEXTable)
			{
				treeNode = this.a((GridEXTable)A_1);
			}
			else if (A_1 is GridEXColumnCollection)
			{
				treeNode = this.a((GridEXColumnCollection)A_1);
			}
			else if (A_1 is GridEXColumnSetCollection)
			{
				treeNode = this.a((GridEXColumnSetCollection)A_1);
			}
			else if (A_1 is GridEXFormatConditionCollection)
			{
				treeNode = this.a((GridEXFormatConditionCollection)A_1);
			}
			else if (A_1 is GridEXGroupCollection)
			{
				treeNode = this.a((GridEXGroupCollection)A_1);
			}
			else if (A_1 is GridEXSortKeyCollection)
			{
				treeNode = this.a((GridEXSortKeyCollection)A_1);
			}
			else if (A_1 is GridEXChildTableCollection)
			{
				treeNode = this.a((GridEXChildTableCollection)A_1);
			}
			else if (A_1 is GridEXFormatStyleCollection)
			{
				treeNode = this.a((GridEXFormatStyleCollection)A_1);
			}
			else if (A_1 is GridEXDropDownCollection)
			{
				treeNode = this.a((GridEXDropDownCollection)A_1);
			}
			else if (A_1 is GridEXFormatStyle)
			{
				treeNode = this.a((GridEXFormatStyle)A_1);
			}
			else if (A_1 is GridEXGroupHeaderTotalCollection)
			{
				treeNode = this.a((GridEXGroupHeaderTotalCollection)A_1);
			}
			else if (A_1 is GridEXStoredFilterCollection)
			{
				treeNode = this.a((GridEXStoredFilterCollection)A_1);
			}
			else if (A_1 is GridEXBuiltInTextList)
			{
				treeNode = this.a((GridEXBuiltInTextList)A_1);
			}
			else if (A_1 is GridEXSelfReferencingSettings)
			{
				treeNode = this.a((GridEXSelfReferencingSettings)A_1);
			}
			else if (A_1 is GridEXCustomGroupCollection)
			{
				treeNode = this.a((GridEXCustomGroupCollection)A_1);
			}
			treeNode.Tag = A_1;
			return treeNode;
		}

		// Token: 0x06001A35 RID: 6709 RVA: 0x0009B1B0 File Offset: 0x000993B0
		private TreeNode a(GridEXFormatStyle A_1)
		{
			return new TreeNode(JNSDI.a(this.a, A_1), 7, 7);
		}

		// Token: 0x06001A36 RID: 6710 RVA: 0x0009B1D4 File Offset: 0x000993D4
		private TreeNode a(GridEXStoredFilterCollection A_1)
		{
			return new TreeNode(JNSDI.a(this.a, A_1), 13, 13);
		}

		// Token: 0x06001A37 RID: 6711 RVA: 0x0009B1F8 File Offset: 0x000993F8
		private TreeNode a(GridEXBuiltInTextList A_1)
		{
			return new TreeNode(global::a.a("ᒫᓞᓒᓕᓝᒲᓗᒽᓎᓡᓝᓜ"), 15, 15);
		}

		// Token: 0x06001A38 RID: 6712 RVA: 0x0009B21C File Offset: 0x0009941C
		private TreeNode a(GridEXSelfReferencingSettings A_1)
		{
			return new TreeNode(global::a.a("ᒼᓎᓕᓏᒻᓎᓏᓎᓛᓎᓗᓌᓒᓗᓐᒼᓎᓝᓝᓒᓗᓐᓜ"), 16, 16);
		}

		// Token: 0x06001A39 RID: 6713 RVA: 0x0009B240 File Offset: 0x00099440
		private TreeNode a(GridEXGroupHeaderTotalCollection A_1)
		{
			return new TreeNode(JNSDI.a(this.a, A_1), 9, 9);
		}

		// Token: 0x06001A3A RID: 6714 RVA: 0x0009B264 File Offset: 0x00099464
		private TreeNode a(GridEXDropDown A_1)
		{
			return new TreeNode(JNSDI.a(this.a, A_1), 14, 14)
			{
				Nodes = 
				{
					this.b(A_1.Columns),
					this.b(A_1.ColumnSets),
					this.b(A_1.FormatConditions),
					this.b(A_1.SortKeys),
					this.b(A_1.Groups)
				}
			};
		}

		// Token: 0x06001A3B RID: 6715 RVA: 0x0009B300 File Offset: 0x00099500
		private TreeNode a(GridEX A_1)
		{
			TreeNode result;
			try
			{
				TreeNode treeNode = new TreeNode(JNSDI.a(A_1, this.a), 3, 3);
				if (A_1.RootTable != null)
				{
					treeNode.Nodes.Add(this.b(A_1.RootTable));
				}
				else
				{
					treeNode.Nodes.Add(new TreeNode(global::a.a("ᒻᓘᓘᓝᒽᓊᓋᓕᓎᒉᒖᒉᓤᓗᓞᓕᓕᓦ"), 4, 4));
				}
				treeNode.Nodes.Add(this.b(A_1.FormatStyles));
				treeNode.Nodes.Add(this.b(A_1));
				treeNode.Nodes.Add(this.b(A_1.DropDowns));
				treeNode.Nodes.Add(this.b(A_1.BuiltInTexts));
				treeNode.Expand();
				result = treeNode;
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.ToString());
				result = null;
			}
			return result;
		}

		// Token: 0x06001A3C RID: 6716 RVA: 0x0009B3E8 File Offset: 0x000995E8
		private TreeNode b(GridEX A_1)
		{
			return new TreeNode(global::a.a("ᒹᓛᓎᓍᓎᓏᓒᓗᓎᓍᒉᒼᓝᓢᓕᓎᓜ"), 11, 11)
			{
				Nodes = 
				{
					this.b(A_1.AlternatingRowFormatStyle),
					this.b(A_1.CardCaptionFormatStyle),
					this.b(A_1.CardColumnHeaderFormatStyle),
					this.b(A_1.FilterRowFormatStyle),
					this.b(A_1.FocusCellFormatStyle),
					this.b(A_1.GroupByBoxFormatStyle),
					this.b(A_1.GroupByBoxInfoFormatStyle),
					this.b(A_1.GroupRowFormatStyle),
					this.b(A_1.GroupTotalRowFormatStyle),
					this.b(A_1.HeaderFormatStyle),
					this.b(A_1.NewRowFormatStyle),
					this.b(A_1.PreviewRowFormatStyle),
					this.b(A_1.RowWithErrorsFormatStyle),
					this.b(A_1.RowFormatStyle),
					this.b(A_1.SelectedFormatStyle),
					this.b(A_1.SelectedInactiveFormatStyle),
					this.b(A_1.TableHeaderFormatStyle),
					this.b(A_1.RowHeaderFormatStyle),
					this.b(A_1.TotalRowFormatStyle)
				}
			};
		}

		// Token: 0x06001A3D RID: 6717 RVA: 0x0009B5D4 File Offset: 0x000997D4
		private TreeNode a(GridEXTable A_1)
		{
			TreeNode treeNode = new TreeNode(JNSDI.a(this.a, A_1), 4, 4);
			treeNode.Nodes.Add(this.b(A_1.Columns));
			treeNode.Nodes.Add(this.b(A_1.ColumnSets));
			treeNode.Nodes.Add(this.b(A_1.FormatConditions));
			treeNode.Nodes.Add(this.b(A_1.SortKeys));
			treeNode.Nodes.Add(this.b(A_1.Groups));
			treeNode.Nodes.Add(this.b(A_1.GroupHeaderTotals));
			treeNode.Nodes.Add(this.b(A_1.StoredFilters));
			treeNode.Nodes.Add(this.b(A_1.CustomGroups));
			treeNode.Nodes.Add(this.b(A_1.SelfReferencingSettings));
			treeNode.Nodes.Add(this.b(A_1.ChildTables));
			treeNode.Expand();
			return treeNode;
		}

		// Token: 0x06001A3E RID: 6718 RVA: 0x0009B6EC File Offset: 0x000998EC
		private TreeNode a(GridEXFormatStyleCollection A_1)
		{
			return new TreeNode(JNSDI.a(this.a, A_1), 7, 7);
		}

		// Token: 0x06001A3F RID: 6719 RVA: 0x0009B710 File Offset: 0x00099910
		private TreeNode a(GridEXDropDownCollection A_1)
		{
			TreeNode treeNode = new TreeNode(JNSDI.a(this.a, A_1), 14, 14);
			foreach (object a_ in A_1)
			{
				treeNode.Nodes.Add(this.b(a_));
			}
			return treeNode;
		}

		// Token: 0x06001A40 RID: 6720 RVA: 0x0009B784 File Offset: 0x00099984
		private TreeNode a(GridEXColumnCollection A_1)
		{
			return new TreeNode(JNSDI.a(this.a, A_1), 5, 5);
		}

		// Token: 0x06001A41 RID: 6721 RVA: 0x0009B7A8 File Offset: 0x000999A8
		private TreeNode a(GridEXColumnSetCollection A_1)
		{
			return new TreeNode(JNSDI.a(this.a, A_1), 6, 6);
		}

		// Token: 0x06001A42 RID: 6722 RVA: 0x0009B7CC File Offset: 0x000999CC
		private TreeNode a(GridEXFormatConditionCollection A_1)
		{
			return new TreeNode(JNSDI.a(this.a, A_1), 13, 13);
		}

		// Token: 0x06001A43 RID: 6723 RVA: 0x0009B7F0 File Offset: 0x000999F0
		private TreeNode a(GridEXSortKeyCollection A_1)
		{
			return new TreeNode(JNSDI.a(this.a, A_1), 8, 8);
		}

		// Token: 0x06001A44 RID: 6724 RVA: 0x0009B814 File Offset: 0x00099A14
		private TreeNode a(GridEXCustomGroupCollection A_1)
		{
			return new TreeNode(JNSDI.a(this.a, A_1), 9, 9);
		}

		// Token: 0x06001A45 RID: 6725 RVA: 0x0009B838 File Offset: 0x00099A38
		private TreeNode a(GridEXGroupCollection A_1)
		{
			return new TreeNode(JNSDI.a(this.a, A_1), 9, 9);
		}

		// Token: 0x06001A46 RID: 6726 RVA: 0x0009B85C File Offset: 0x00099A5C
		private TreeNode a(GridEXChildTableCollection A_1)
		{
			TreeNode treeNode = new TreeNode(JNSDI.a(this.a, A_1), 10, 10);
			foreach (object a_ in A_1)
			{
				treeNode.Nodes.Add(this.b(a_));
			}
			return treeNode;
		}

		// Token: 0x06001A47 RID: 6727 RVA: 0x0009B8D0 File Offset: 0x00099AD0
		private void f()
		{
			this.a = new Container();
			ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(JNSCM));
			GridEXLayout gridEXLayout = new GridEXLayout();
			this.a = new ImageList(this.a);
			this.b = new Label();
			this.a = new Panel();
			this.b = new Panel();
			this.a = new Splitter();
			this.a = new TreeView();
			this.a = new Label();
			this.a = new MultiColumnCombo();
			this.a.SuspendLayout();
			((ISupportInitialize)this.a).BeginInit();
			base.SuspendLayout();
			this.a.ImageStream = (ImageListStreamer)componentResourceManager.GetObject(global::a.a("ᓒᓌᓘᓗᓜᒗᒲᓖᓊᓐᓎᒼᓝᓛᓎᓊᓖ"));
			this.a.TransparentColor = Color.Magenta;
			this.a.Images.SetKeyName(0, global::a.a(""));
			this.a.Images.SetKeyName(1, global::a.a(""));
			this.a.Images.SetKeyName(2, global::a.a(""));
			this.a.Images.SetKeyName(3, global::a.a(""));
			this.a.Images.SetKeyName(4, global::a.a(""));
			this.a.Images.SetKeyName(5, global::a.a(""));
			this.a.Images.SetKeyName(6, global::a.a(""));
			this.a.Images.SetKeyName(7, global::a.a(""));
			this.a.Images.SetKeyName(8, global::a.a(""));
			this.a.Images.SetKeyName(9, global::a.a(""));
			this.a.Images.SetKeyName(10, global::a.a(""));
			this.a.Images.SetKeyName(11, global::a.a(""));
			this.a.Images.SetKeyName(12, global::a.a(""));
			this.a.Images.SetKeyName(13, global::a.a(""));
			this.a.Images.SetKeyName(14, global::a.a(""));
			this.a.Images.SetKeyName(15, global::a.a(""));
			this.a.Images.SetKeyName(16, global::a.a("ᓜᓎᓕᓏᓛᓎᓏᓎᓛᓎᓗᓌᓒᓗᓐᒗᓋᓖᓙ"));
			this.b.BackColor = SystemColors.ControlDark;
			this.b.Dock = DockStyle.Top;
			this.b.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 9.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.b.ForeColor = SystemColors.ControlLightLight;
			this.b.Location = new Point(0, 0);
			this.b.Name = global::a.a("ᓕᓋᓕᒷᓊᓖᓎ");
			this.b.Size = new Size(672, 25);
			this.b.TabIndex = 3;
			this.b.Text = global::a.a("ᒉᒰᓛᓒᓍᒮᓁᒉᒭᓎᓜᓒᓐᓗᓎᓛ");
			this.b.TextAlign = ContentAlignment.MiddleLeft;
			this.a.Controls.Add(this.b);
			this.a.Controls.Add(this.a);
			this.a.Controls.Add(this.a);
			this.a.Dock = DockStyle.Fill;
			this.a.Location = new Point(0, 25);
			this.a.Name = global::a.a("ᓋᓘᓍᓢᒹᓊᓗᓎᓕ");
			this.a.Padding = new Padding(4);
			this.a.Size = new Size(672, 391);
			this.a.TabIndex = 4;
			this.b.Dock = DockStyle.Fill;
			this.b.Location = new Point(216, 4);
			this.b.Name = global::a.a("ᓛᓒᓐᓑᓝᒹᓊᓗᓎᓕ");
			this.b.Size = new Size(452, 383);
			this.b.TabIndex = 2;
			this.a.BackColor = SystemColors.Control;
			this.a.Location = new Point(208, 4);
			this.a.Name = global::a.a("ᓜᓙᓕᓒᓝᓝᓎᓛᒚ");
			this.a.Size = new Size(8, 383);
			this.a.TabIndex = 1;
			this.a.TabStop = false;
			this.a.Dock = DockStyle.Left;
			this.a.HideSelection = false;
			this.a.ImageIndex = 0;
			this.a.ImageList = this.a;
			this.a.Location = new Point(4, 4);
			this.a.Name = global::a.a("ᓝᓛᓎᓎ");
			this.a.SelectedImageIndex = 0;
			this.a.Size = new Size(204, 383);
			this.a.TabIndex = 0;
			this.a.AfterCollapse += this.b;
			this.a.AfterSelect += this.a;
			this.a.BeforeSelect += this.a;
			this.a.AfterExpand += this.c;
			this.a.Anchor = (AnchorStyles.Top | AnchorStyles.Right);
			this.a.AutoSize = true;
			this.a.BackColor = SystemColors.ControlDark;
			this.a.ForeColor = SystemColors.ControlLightLight;
			this.a.Location = new Point(397, 6);
			this.a.Name = global::a.a("ᓕᓊᓢᓘᓞᓝᒵᓊᓋᓎᓕ");
			this.a.Size = new Size(42, 13);
			this.a.TabIndex = 0;
			this.a.Text = global::a.a("ᒵᓊᓢᓘᓞᓝᒣ");
			this.a.Anchor = (AnchorStyles.Top | AnchorStyles.Right);
			this.a.BorderStyle = Janus.Windows.GridEX.BorderStyle.Flat;
			this.a.ComboStyle = ComboStyle.DropDownList;
			this.a.ControlStyle.ButtonAppearance = ButtonAppearance.Flat;
			this.a.ControlThemedAreas = ControlThemedAreas.None;
			gridEXLayout.LayoutString = componentResourceManager.GetString(global::a.a("ᓐᓛᓒᓍᒮᓁᒵᓊᓢᓘᓞᓝᒚᒗᒵᓊᓢᓘᓞᓝᒼᓝᓛᓒᓗᓐ"));
			this.a.DesignTimeLayout = gridEXLayout;
			this.a.FlatBorderColor = SystemColors.ControlDark;
			this.a.Location = new Point(445, 2);
			this.a.Name = global::a.a("ᓖᓞᓕᓝᓒᒬᓘᓕᓞᓖᓗᒬᓘᓖᓋᓘᒚ");
			this.a.SelectedIndex = -1;
			this.a.SelectedItem = null;
			this.a.Size = new Size(223, 20);
			this.a.TabIndex = 0;
			this.a.TextAlignment = TextAlignment.Near;
			this.a.UseCompatibleTextRendering = false;
			this.a.VisualStyle = VisualStyle.Office2003;
			this.a.ValueChanged += this.d;
			base.Controls.Add(this.a);
			base.Controls.Add(this.a);
			base.Controls.Add(this.a);
			base.Controls.Add(this.b);
			base.Name = global::a.a("ᒰᓎᓗᓎᓛᓊᓕᒹᓊᓐᓎ");
			base.Size = new Size(672, 416);
			this.a.ResumeLayout(false);
			((ISupportInitialize)this.a).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x06001A48 RID: 6728 RVA: 0x0009C0CD File Offset: 0x0009A2CD
		private void a(object A_1, TreeViewEventArgs A_2)
		{
			if (this.a.SelectedNode != null)
			{
				this.c(this.a.SelectedNode.Tag);
				return;
			}
			this.c(null);
		}

		// Token: 0x06001A49 RID: 6729 RVA: 0x0009C0FA File Offset: 0x0009A2FA
		private object g()
		{
			return this.a;
		}

		// Token: 0x06001A4A RID: 6730 RVA: 0x0009C104 File Offset: 0x0009A304
		private void c(object A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				if (this.a == null)
				{
					this.a(null);
				}
				else if (this.a is GridEXBuiltInTextList)
				{
					this.a(new JNSDP((GridEXBuiltInTextList)this.a));
				}
				else if (!typeof(ICollection).IsAssignableFrom(this.a.GetType()))
				{
					this.a(new JNSEP());
				}
				else
				{
					this.a(new JNSDF());
				}
				this.j();
			}
		}

		// Token: 0x06001A4B RID: 6731 RVA: 0x0009C194 File Offset: 0x0009A394
		private TreeNode b(TreeNodeCollection A_1, object A_2)
		{
			foreach (object obj in A_1)
			{
				TreeNode treeNode = (TreeNode)obj;
				if (treeNode.Tag == A_2)
				{
					return treeNode;
				}
				TreeNode treeNode2 = this.b(treeNode.Nodes, A_2);
				if (treeNode2 != null)
				{
					return treeNode2;
				}
			}
			return null;
		}

		// Token: 0x06001A4C RID: 6732 RVA: 0x0009C20C File Offset: 0x0009A40C
		private void h()
		{
			object a_ = this.a;
			TreeNode treeNode = this.b(this.a.Nodes, this.a.DropDowns);
			if (treeNode != null)
			{
				this.a.SelectedNode = null;
				treeNode.Nodes.Clear();
				foreach (object obj in this.a.DropDowns)
				{
					GridEXDropDown a_2 = (GridEXDropDown)obj;
					treeNode.Nodes.Add(this.b(a_2));
				}
				this.a.SelectedNode = this.b(this.a.Nodes, a_);
			}
		}

		// Token: 0x06001A4D RID: 6733 RVA: 0x0009C2D8 File Offset: 0x0009A4D8
		private JNSI i()
		{
			return this.a;
		}

		// Token: 0x06001A4E RID: 6734 RVA: 0x0009C2E0 File Offset: 0x0009A4E0
		private void a(JNSI A_1)
		{
			try
			{
				if (this.a != A_1)
				{
					if (this.a != null)
					{
						if (!this.a.CommitChanges())
						{
							return;
						}
						this.a.SetSite(null);
						this.a.SelectedObjectChanged -= this.a;
						this.a.RefreshTree -= this.c;
						this.a.DataChanged -= this.b;
						if (this.a.SelectedObject is GridEXDropDownCollection)
						{
							this.h();
						}
						((Control)this.a).Dispose();
					}
					this.a = A_1;
					if (this.a != null)
					{
						this.a.SetSite(this.a.Site);
						((Control)this.a).Dock = DockStyle.Fill;
						try
						{
							this.a.ItemImage = this.a.Images[this.a.SelectedNode.ImageIndex];
						}
						catch
						{
						}
						this.a.SelectedObject = this.g();
						this.a.SelectedObjectChanged += this.a;
						this.a.RefreshTree += this.c;
						this.a.DataChanged += this.b;
					}
					this.j();
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.ToString());
			}
		}

		// Token: 0x06001A4F RID: 6735 RVA: 0x0009C49C File Offset: 0x0009A69C
		private void j()
		{
			if (this.a != null)
			{
				((Control)this.a).Dock = DockStyle.Fill;
				this.a.SelectedObject = this.g();
				this.b.Controls.Add((Control)this.a);
			}
		}

		// Token: 0x06001A50 RID: 6736 RVA: 0x0009C4EE File Offset: 0x0009A6EE
		private void a(object A_1, EventArgs A_2)
		{
			this.j();
		}

		// Token: 0x06001A51 RID: 6737 RVA: 0x0009C4F6 File Offset: 0x0009A6F6
		private void b(object A_1, EventArgs A_2)
		{
			this.OnDataChanged(A_2);
		}

		// Token: 0x06001A52 RID: 6738 RVA: 0x0009C500 File Offset: 0x0009A700
		private void c(object A_1, EventArgs A_2)
		{
			this.OnDataChanged(EventArgs.Empty);
			object a_ = this.a;
			this.c(null);
			this.e();
			this.a(a_);
			if (this.a == null)
			{
				this.a(this.a);
			}
		}

		// Token: 0x06001A53 RID: 6739 RVA: 0x0009C548 File Offset: 0x0009A748
		private void d(object A_1, EventArgs A_2)
		{
			if (this.a.CurrentLayout != (GridEXLayout)this.a.Value)
			{
				if (this.a != null && !this.i().CommitChanges())
				{
					return;
				}
				this.a(null);
				if (this.a.CurrentLayout != null)
				{
					this.a.CurrentLayout.Update();
				}
				this.a.CurrentLayout = (GridEXLayout)this.a.Value;
				this.d();
				this.OnDataChanged(EventArgs.Empty);
			}
		}

		// Token: 0x06001A54 RID: 6740 RVA: 0x0009C5D8 File Offset: 0x0009A7D8
		private void b(object A_1, TreeViewEventArgs A_2)
		{
			if (A_2.Node.ImageIndex == 12)
			{
				A_2.Node.ImageIndex = 11;
				A_2.Node.SelectedImageIndex = 11;
			}
		}

		// Token: 0x06001A55 RID: 6741 RVA: 0x0009C603 File Offset: 0x0009A803
		private void c(object A_1, TreeViewEventArgs A_2)
		{
			if (A_2.Node.ImageIndex == 11)
			{
				A_2.Node.ImageIndex = 12;
				A_2.Node.SelectedImageIndex = 12;
			}
		}

		// Token: 0x06001A56 RID: 6742 RVA: 0x0009C62E File Offset: 0x0009A82E
		private void a(object A_1, TreeViewCancelEventArgs A_2)
		{
			if (this.a != null && !this.a.CommitChanges())
			{
				A_2.Cancel = true;
			}
		}

		// Token: 0x14000068 RID: 104
		// (add) Token: 0x06001A57 RID: 6743 RVA: 0x0009C64C File Offset: 0x0009A84C
		// (remove) Token: 0x06001A58 RID: 6744 RVA: 0x0009C65F File Offset: 0x0009A85F
		event EventHandler JNSH.SelectTab
		{
			add
			{
				base.Events.AddHandler(JNSCM.b, value);
			}
			remove
			{
				base.Events.RemoveHandler(JNSCM.b, value);
			}
		}

		// Token: 0x04000AC5 RID: 2757
		private const int _Deleted;

		// Token: 0x04000AC6 RID: 2758
		private const int $FD$5A8;

		// Token: 0x04000AC7 RID: 2759
		private const int $FD$5A9;

		// Token: 0x04000AC8 RID: 2760
		private const int $FD$5AA;

		// Token: 0x04000AC9 RID: 2761
		private const int $FD$5AB;

		// Token: 0x04000ACA RID: 2762
		private const int $FD$5AC;

		// Token: 0x04000ACB RID: 2763
		private const int $FD$5AD;

		// Token: 0x04000ACC RID: 2764
		private const int $FD$5AE;

		// Token: 0x04000ACD RID: 2765
		private const int $FD$5AF;

		// Token: 0x04000ACE RID: 2766
		private const int $FD$5B0;

		// Token: 0x04000ACF RID: 2767
		private const int $FD$5B1;

		// Token: 0x04000AD0 RID: 2768
		private const int $FD$5B2;

		// Token: 0x04000AD1 RID: 2769
		private const int $FD$5B3;

		// Token: 0x04000AD2 RID: 2770
		private const int $FD$5B4;

		// Token: 0x04000AD3 RID: 2771
		private const int $FD$5B5;

		// Token: 0x04000AD4 RID: 2772
		private const int $FD$5B6;

		// Token: 0x04000AD5 RID: 2773
		private const int $FD$5B7;

		// Token: 0x04000AD6 RID: 2774
		private const int $FD$5B8;

		// Token: 0x04000AD7 RID: 2775
		private const int $FD$5B9;

		// Token: 0x04000AD8 RID: 2776
		private const int $FD$5BA;

		// Token: 0x04000AD9 RID: 2777
		private const int $FD$5BB;

		// Token: 0x04000ADA RID: 2778
		private const int $FD$5BC;

		// Token: 0x04000ADB RID: 2779
		private const int $FD$5BD;

		// Token: 0x04000ADC RID: 2780
		private const int $FD$5BE;

		// Token: 0x04000ADD RID: 2781
		private const int $FD$5BF;

		// Token: 0x04000ADE RID: 2782
		private IContainer a;

		// Token: 0x04000ADF RID: 2783
		private Label a;

		// Token: 0x04000AE0 RID: 2784
		private MultiColumnCombo a;

		// Token: 0x04000AE1 RID: 2785
		private EventHandler a;

		// Token: 0x04000AE2 RID: 2786
		private ImageList a;

		// Token: 0x04000AE3 RID: 2787
		private Label b;

		// Token: 0x04000AE4 RID: 2788
		private Panel a;

		// Token: 0x04000AE5 RID: 2789
		private Panel b;

		// Token: 0x04000AE6 RID: 2790
		private Splitter a;

		// Token: 0x04000AE7 RID: 2791
		private TreeView a;

		// Token: 0x04000AE8 RID: 2792
		private GridEX a;

		// Token: 0x04000AE9 RID: 2793
		private object a;

		// Token: 0x04000AEA RID: 2794
		private JNSI a;

		// Token: 0x04000AEB RID: 2795
		private static object b = new object();
	}
}
