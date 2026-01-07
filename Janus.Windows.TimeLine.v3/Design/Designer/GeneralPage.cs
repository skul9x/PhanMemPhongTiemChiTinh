using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Janus.Windows.TimeLine.Design.Designer
{
	// Token: 0x0200008D RID: 141
	[ToolboxItem(false)]
	public class GeneralPage : UserControl, JNSS
	{
		// Token: 0x06000A7F RID: 2687 RVA: 0x00040624 File Offset: 0x0003E824
		internal GeneralPage()
		{
			this.e();
		}

		// Token: 0x06000A80 RID: 2688 RVA: 0x00040632 File Offset: 0x0003E832
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.a != null)
			{
				this.a.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x17000219 RID: 537
		// (get) Token: 0x06000A81 RID: 2689 RVA: 0x00040651 File Offset: 0x0003E851
		// (set) Token: 0x06000A82 RID: 2690 RVA: 0x00040659 File Offset: 0x0003E859
		TimeLine JNSS.TimeLine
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
					this.b();
				}
			}
		}

		// Token: 0x06000A83 RID: 2691 RVA: 0x00040671 File Offset: 0x0003E871
		bool JNSS.CommitChanges()
		{
			return this.a == null || this.a.CommitChanges();
		}

		// Token: 0x06000A84 RID: 2692 RVA: 0x00040688 File Offset: 0x0003E888
		void JNSS.Unload()
		{
			if (this.a != null)
			{
				this.a.Unload();
			}
		}

		// Token: 0x06000A85 RID: 2693 RVA: 0x000406A0 File Offset: 0x0003E8A0
		private void a()
		{
			this.a.SelectedValueChanged -= this.c;
			ArrayList arrayList = new ArrayList();
			arrayList.Add(new TimeLineValueListItem(null, global::a.a("ᒑᓗᓘᓗᓎᒒ"), -1));
			this.a(arrayList, this.a.Layouts, 0);
			this.a.ValueMember = global::a.a("ᒿᓊᓕᓞᓎ");
			this.a.DisplayMember = global::a.a("ᒽᓎᓡᓝ");
			this.a.DataSource = arrayList;
			this.a.SelectedValueChanged += this.c;
			if (this.a.CurrentLayout != null)
			{
				this.a.SelectedValue = this.a.CurrentLayout;
				return;
			}
			this.a.SelectedIndex = -1;
		}

		// Token: 0x06000A86 RID: 2694 RVA: 0x00040774 File Offset: 0x0003E974
		private void a(ArrayList A_1, TimeLineLayoutCollection A_2, int A_3)
		{
			foreach (object obj in A_2)
			{
				TimeLineLayout timeLineLayout = (TimeLineLayout)obj;
				A_1.Add(new TimeLineValueListItem(timeLineLayout, new string(' ', A_3 * 3) + this.a(A_2.IndexOf(timeLineLayout), timeLineLayout), -1));
				this.a(A_1, timeLineLayout.ChildLayouts, A_3 + 1);
			}
		}

		// Token: 0x06000A87 RID: 2695 RVA: 0x000407FC File Offset: 0x0003E9FC
		private string a(int A_1, TimeLineLayout A_2)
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

		// Token: 0x06000A88 RID: 2696 RVA: 0x0004084F File Offset: 0x0003EA4F
		private void b()
		{
			this.a.Visible = true;
			this.a.Visible = true;
			this.a();
			this.b.Text = global::a.a("ᒽᓒᓖᓎᒵᓒᓗᓎᒉᒭᓎᓜᓒᓐᓗᓎᓛ");
			this.c();
		}

		// Token: 0x06000A89 RID: 2697 RVA: 0x0004088A File Offset: 0x0003EA8A
		private void c()
		{
			this.c(null);
			this.d();
			this.a(this.a);
		}

		// Token: 0x06000A8A RID: 2698 RVA: 0x000408A5 File Offset: 0x0003EAA5
		private void a(object A_1)
		{
			this.a(this.a.Nodes, A_1);
		}

		// Token: 0x06000A8B RID: 2699 RVA: 0x000408BC File Offset: 0x0003EABC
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

		// Token: 0x06000A8C RID: 2700 RVA: 0x00040940 File Offset: 0x0003EB40
		private void d()
		{
			this.a.Nodes.Clear();
			this.a.Nodes.Add(this.b(this.a));
			int width = this.a.Width;
			this.a.Width = 0;
			this.a.Width = width;
		}

		// Token: 0x06000A8D RID: 2701 RVA: 0x000409A0 File Offset: 0x0003EBA0
		private TreeNode b(object A_1)
		{
			TreeNode treeNode = null;
			if (A_1 is TimeLine)
			{
				treeNode = this.a((TimeLine)A_1);
			}
			else if (A_1 is TimeLineFieldCollection)
			{
				treeNode = this.a((TimeLineFieldCollection)A_1);
			}
			else if (A_1 is TimeLineFormatConditionCollection)
			{
				treeNode = this.a((TimeLineFormatConditionCollection)A_1);
			}
			else if (A_1 is TimeLineGroupCollection)
			{
				treeNode = this.a((TimeLineGroupCollection)A_1);
			}
			else if (A_1 is TimeLineFormatStyle)
			{
				treeNode = this.a((TimeLineFormatStyle)A_1);
			}
			else if (A_1 is TimeLineGroupHeaderTotalCollection)
			{
				treeNode = this.a((TimeLineGroupHeaderTotalCollection)A_1);
			}
			else if (A_1 is TimeLineStoredFilterCollection)
			{
				treeNode = this.a((TimeLineStoredFilterCollection)A_1);
			}
			else if (A_1 is WorkingHoursSchema)
			{
				treeNode = this.a((WorkingHoursSchema)A_1);
			}
			else if (A_1 is TimeLineHourRangeCollection)
			{
				treeNode = this.a((TimeLineHourRangeCollection)A_1);
			}
			else if (A_1 is WorkingHourExceptionCollection)
			{
				treeNode = this.a((WorkingHourExceptionCollection)A_1);
			}
			treeNode.Tag = A_1;
			return treeNode;
		}

		// Token: 0x06000A8E RID: 2702 RVA: 0x00040AA8 File Offset: 0x0003ECA8
		private TreeNode a(TimeLineFormatStyle A_1)
		{
			return new TreeNode(JNSAP.a(this.a, A_1), 7, 7);
		}

		// Token: 0x06000A8F RID: 2703 RVA: 0x00040ACC File Offset: 0x0003ECCC
		private TreeNode a(TimeLineStoredFilterCollection A_1)
		{
			return new TreeNode(JNSAP.a(this.a, A_1), 4, 4);
		}

		// Token: 0x06000A90 RID: 2704 RVA: 0x00040AF0 File Offset: 0x0003ECF0
		private TreeNode a(TimeLineGroupHeaderTotalCollection A_1)
		{
			return new TreeNode(JNSAP.a(this.a, A_1), 3, 3);
		}

		// Token: 0x06000A91 RID: 2705 RVA: 0x00040B14 File Offset: 0x0003ED14
		private TreeNode a(TimeLine A_1)
		{
			TreeNode result;
			try
			{
				TreeNode treeNode = new TreeNode(JNSAP.a(A_1, this.a), 0, 0);
				treeNode.Nodes.Add(this.b(A_1.GroupHeaderTotals));
				treeNode.Nodes.Add(this.b(A_1.Groups));
				treeNode.Nodes.Add(this.b(A_1.Fields));
				treeNode.Nodes.Add(this.b(A_1.FormatConditions));
				treeNode.Nodes.Add(this.b(A_1.StoredFilters));
				treeNode.Nodes.Add(this.b(A_1.WorkingHourSchema));
				treeNode.Nodes.Add(this.b(A_1));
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

		// Token: 0x06000A92 RID: 2706 RVA: 0x00040C04 File Offset: 0x0003EE04
		private TreeNode a(TimeLineHourRangeCollection A_1)
		{
			return new TreeNode(global::a.a("ᓀᓘᓛᓔᓒᓗᓐᒱᓘᓞᓛᓜᒻᓊᓗᓐᓎ"), 8, 8);
		}

		// Token: 0x06000A93 RID: 2707 RVA: 0x00040C24 File Offset: 0x0003EE24
		private TreeNode a(WorkingHourExceptionCollection A_1)
		{
			return new TreeNode(global::a.a("ᒮᓡᓌᓎᓙᓝᓒᓘᓗᓜ"), 9, 9);
		}

		// Token: 0x06000A94 RID: 2708 RVA: 0x00040C48 File Offset: 0x0003EE48
		private TreeNode a(WorkingHoursSchema A_1)
		{
			return new TreeNode(global::a.a("ᓀᓘᓛᓔᓒᓗᓐᒱᓘᓞᓛᓜᒼᓌᓑᓎᓖᓊ"), 10, 10)
			{
				Nodes = 
				{
					this.b(A_1.WorkingHoursRange),
					this.b(A_1.Exceptions)
				}
			};
		}

		// Token: 0x06000A95 RID: 2709 RVA: 0x00040C9C File Offset: 0x0003EE9C
		private TreeNode b(TimeLine A_1)
		{
			return new TreeNode(global::a.a("ᒹᓛᓎᓍᓎᓏᓒᓗᓎᓍᒉᒼᓝᓢᓕᓎᓜ"), 5, 5)
			{
				Nodes = 
				{
					this.b(A_1.BackgroundFormatStyle),
					this.b(A_1.GroupRowsFormatStyle),
					this.b(A_1.ItemsFormatStyle),
					this.b(A_1.ItemsBarFormatStyle),
					this.b(A_1.ItemsEstimatedBarFormatStyle),
					this.b(A_1.LowerScaleTierFormatStyle),
					this.b(A_1.RowHeadersFormatStyle),
					this.b(A_1.SelectedFormatStyle),
					this.b(A_1.SelectedInactiveFormatStyle),
					this.b(A_1.UpperScaleTiersFormatStyle),
					this.b(A_1.WorkingTimeFormatStyle)
				}
			};
		}

		// Token: 0x06000A96 RID: 2710 RVA: 0x00040DC4 File Offset: 0x0003EFC4
		private TreeNode a(TimeLineFieldCollection A_1)
		{
			return new TreeNode(JNSAP.a(this.a, A_1), 1, 1);
		}

		// Token: 0x06000A97 RID: 2711 RVA: 0x00040DE8 File Offset: 0x0003EFE8
		private TreeNode a(TimeLineFormatConditionCollection A_1)
		{
			return new TreeNode(JNSAP.a(this.a, A_1), 2, 2);
		}

		// Token: 0x06000A98 RID: 2712 RVA: 0x00040E0C File Offset: 0x0003F00C
		private TreeNode a(TimeLineGroupCollection A_1)
		{
			return new TreeNode(JNSAP.a(this.a, A_1), 3, 3);
		}

		// Token: 0x06000A99 RID: 2713 RVA: 0x00040E30 File Offset: 0x0003F030
		private void e()
		{
			this.a = new Container();
			ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(GeneralPage));
			this.b = new Label();
			this.a = new Panel();
			this.b = new Panel();
			this.a = new Splitter();
			this.a = new TreeView();
			this.a = new ImageList(this.a);
			this.a = new ComboBox();
			this.a = new Label();
			this.a.SuspendLayout();
			base.SuspendLayout();
			this.b.BackColor = SystemColors.ControlDark;
			this.b.Dock = DockStyle.Top;
			this.b.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 9.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.b.ForeColor = SystemColors.ControlLightLight;
			this.b.Location = new Point(0, 0);
			this.b.Name = global::a.a("ᓕᓋᓕᒷᓊᓖᓎ");
			this.b.Size = new Size(672, 27);
			this.b.TabIndex = 3;
			this.b.Text = global::a.a("ᒉᒽᓒᓖᓎᒵᓒᓗᓎᒉᒭᓎᓜᓒᓐᓗᓎᓛ");
			this.b.TextAlign = ContentAlignment.MiddleLeft;
			this.a.Controls.Add(this.b);
			this.a.Controls.Add(this.a);
			this.a.Controls.Add(this.a);
			this.a.Dock = DockStyle.Fill;
			this.a.Location = new Point(0, 27);
			this.a.Name = global::a.a("ᓋᓘᓍᓢᒹᓊᓗᓎᓕ");
			this.a.Padding = new Padding(4);
			this.a.Size = new Size(672, 389);
			this.a.TabIndex = 4;
			this.b.Dock = DockStyle.Fill;
			this.b.Location = new Point(216, 4);
			this.b.Name = global::a.a("ᓛᓒᓐᓑᓝᒹᓊᓗᓎᓕ");
			this.b.Size = new Size(452, 381);
			this.b.TabIndex = 2;
			this.a.Location = new Point(208, 4);
			this.a.Name = global::a.a("ᓜᓙᓕᓒᓝᓝᓎᓛᒚ");
			this.a.Size = new Size(8, 381);
			this.a.TabIndex = 1;
			this.a.TabStop = false;
			this.a.Dock = DockStyle.Left;
			this.a.HideSelection = false;
			this.a.ImageIndex = 0;
			this.a.ImageList = this.a;
			this.a.Location = new Point(4, 4);
			this.a.Name = global::a.a("ᓝᓛᓎᓎ");
			this.a.SelectedImageIndex = 0;
			this.a.Size = new Size(204, 381);
			this.a.TabIndex = 0;
			this.a.AfterCollapse += this.b;
			this.a.AfterSelect += this.a;
			this.a.AfterExpand += this.c;
			this.a.ImageStream = (ImageListStreamer)componentResourceManager.GetObject(global::a.a("ᓒᓌᓘᓗᓜᒗᒲᓖᓊᓐᓎᒼᓝᓛᓎᓊᓖ"));
			this.a.TransparentColor = Color.Transparent;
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
			this.a.Anchor = (AnchorStyles.Top | AnchorStyles.Right);
			this.a.BackColor = SystemColors.Window;
			this.a.DropDownStyle = ComboBoxStyle.DropDownList;
			this.a.ForeColor = SystemColors.WindowText;
			this.a.Location = new Point(520, 4);
			this.a.Name = global::a.a("ᒬᓘᓖᓋᓘᒫᓘᓡᒚ");
			this.a.Size = new Size(148, 21);
			this.a.TabIndex = 0;
			this.a.SelectedValueChanged += this.c;
			this.a.Anchor = (AnchorStyles.Top | AnchorStyles.Right);
			this.a.AutoSize = true;
			this.a.BackColor = SystemColors.ControlDark;
			this.a.ForeColor = SystemColors.ControlLightLight;
			this.a.Location = new Point(476, 7);
			this.a.Name = global::a.a("ᓕᓊᓢᓘᓞᓝᒵᓊᓋᓎᓕ");
			this.a.Size = new Size(42, 13);
			this.a.TabIndex = 0;
			this.a.Text = global::a.a("ᒵᓊᓢᓘᓞᓝᒣ");
			base.Controls.Add(this.a);
			base.Controls.Add(this.a);
			base.Controls.Add(this.a);
			base.Controls.Add(this.b);
			base.Name = global::a.a("ᒰᓎᓗᓎᓛᓊᓕᒹᓊᓐᓎ");
			base.Size = new Size(672, 416);
			this.a.ResumeLayout(false);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x06000A9A RID: 2714 RVA: 0x000414CB File Offset: 0x0003F6CB
		private void a(object A_1, TreeViewEventArgs A_2)
		{
			if (this.a.SelectedNode != null)
			{
				this.c(this.a.SelectedNode.Tag);
				return;
			}
			this.c(null);
		}

		// Token: 0x06000A9B RID: 2715 RVA: 0x000414F8 File Offset: 0x0003F6F8
		private object f()
		{
			return this.a;
		}

		// Token: 0x06000A9C RID: 2716 RVA: 0x00041500 File Offset: 0x0003F700
		private void c(object A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				if (this.a == null || this.a is WorkingHoursSchema)
				{
					this.a(null);
				}
				else if (!typeof(ICollection).IsAssignableFrom(this.a.GetType()))
				{
					this.a(new ObjectDesigner());
				}
				else
				{
					this.a(new CollectionPage());
				}
				this.h();
			}
		}

		// Token: 0x06000A9D RID: 2717 RVA: 0x00041578 File Offset: 0x0003F778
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

		// Token: 0x06000A9E RID: 2718 RVA: 0x000415F0 File Offset: 0x0003F7F0
		private JNSF g()
		{
			return this.a;
		}

		// Token: 0x06000A9F RID: 2719 RVA: 0x000415F8 File Offset: 0x0003F7F8
		private void a(JNSF A_1)
		{
			if (this.a != A_1)
			{
				if (this.a != null)
				{
					if (!this.a.CommitChanges())
					{
						return;
					}
					this.a.SelectedObjectChanged -= this.a;
					this.a.RefreshTree -= this.b;
					this.a.SetSite(null);
					((Control)this.a).Dispose();
				}
				this.a = A_1;
				if (this.a != null)
				{
					((Control)this.a).Dock = DockStyle.Fill;
					try
					{
						this.a.ItemImage = this.a.Images[this.a.SelectedNode.ImageIndex];
					}
					catch
					{
					}
					this.a.SelectedObject = this.f();
					this.a.SelectedObjectChanged += this.a;
					this.a.RefreshTree += this.b;
					if (this.a != null)
					{
						this.a.SetSite(this.a.Site);
					}
				}
				this.h();
			}
		}

		// Token: 0x06000AA0 RID: 2720 RVA: 0x00041738 File Offset: 0x0003F938
		private void h()
		{
			if (this.a != null)
			{
				((Control)this.a).Dock = DockStyle.Fill;
				this.a.SelectedObject = this.f();
				this.b.Controls.Add((Control)this.a);
			}
		}

		// Token: 0x06000AA1 RID: 2721 RVA: 0x0004178A File Offset: 0x0003F98A
		private void a(object A_1, EventArgs A_2)
		{
			this.h();
		}

		// Token: 0x06000AA2 RID: 2722 RVA: 0x00041794 File Offset: 0x0003F994
		private void b(object A_1, EventArgs A_2)
		{
			object a_ = this.a;
			this.c(null);
			this.d();
			this.a(a_);
			if (this.a == null)
			{
				this.a(this.a);
			}
		}

		// Token: 0x06000AA3 RID: 2723 RVA: 0x000417D0 File Offset: 0x0003F9D0
		private void c(object A_1, EventArgs A_2)
		{
			if (this.a.CurrentLayout != (TimeLineLayout)this.a.SelectedValue)
			{
				if (this.a != null && !this.g().CommitChanges())
				{
					return;
				}
				this.a(null);
				if (this.a.CurrentLayout != null)
				{
					this.a.CurrentLayout.Update();
				}
				this.a.CurrentLayout = (TimeLineLayout)this.a.SelectedValue;
				this.c();
			}
		}

		// Token: 0x06000AA4 RID: 2724 RVA: 0x00041855 File Offset: 0x0003FA55
		private void b(object A_1, TreeViewEventArgs A_2)
		{
			if (A_2.Node.ImageIndex == 6)
			{
				A_2.Node.ImageIndex = 5;
				A_2.Node.SelectedImageIndex = 5;
			}
		}

		// Token: 0x06000AA5 RID: 2725 RVA: 0x0004187D File Offset: 0x0003FA7D
		private void c(object A_1, TreeViewEventArgs A_2)
		{
			if (A_2.Node.ImageIndex == 5)
			{
				A_2.Node.ImageIndex = 6;
				A_2.Node.SelectedImageIndex = 6;
			}
		}

		// Token: 0x14000025 RID: 37
		// (add) Token: 0x06000AA6 RID: 2726 RVA: 0x000418A5 File Offset: 0x0003FAA5
		// (remove) Token: 0x06000AA7 RID: 2727 RVA: 0x000418B8 File Offset: 0x0003FAB8
		event EventHandler JNSS.SelectTab
		{
			add
			{
				base.Events.AddHandler(GeneralPage.b, value);
			}
			remove
			{
				base.Events.RemoveHandler(GeneralPage.b, value);
			}
		}

		// Token: 0x040004DD RID: 1245
		private const int _Deleted;

		// Token: 0x040004DE RID: 1246
		private const int $FD$1D9;

		// Token: 0x040004DF RID: 1247
		private const int $FD$1DA;

		// Token: 0x040004E0 RID: 1248
		private const int $FD$1DB;

		// Token: 0x040004E1 RID: 1249
		private const int $FD$1DC;

		// Token: 0x040004E2 RID: 1250
		private const int $FD$1DD;

		// Token: 0x040004E3 RID: 1251
		private const int $FD$1DE;

		// Token: 0x040004E4 RID: 1252
		private const int $FD$1DF;

		// Token: 0x040004E5 RID: 1253
		private const int $FD$1E0;

		// Token: 0x040004E6 RID: 1254
		private const int $FD$1E1;

		// Token: 0x040004E7 RID: 1255
		private const int $FD$1E2;

		// Token: 0x040004E8 RID: 1256
		private IContainer a;

		// Token: 0x040004E9 RID: 1257
		private Label a;

		// Token: 0x040004EA RID: 1258
		private ComboBox a;

		// Token: 0x040004EB RID: 1259
		private ImageList a;

		// Token: 0x040004EC RID: 1260
		private Label b;

		// Token: 0x040004ED RID: 1261
		private Panel a;

		// Token: 0x040004EE RID: 1262
		private Panel b;

		// Token: 0x040004EF RID: 1263
		private Splitter a;

		// Token: 0x040004F0 RID: 1264
		private TreeView a;

		// Token: 0x040004F1 RID: 1265
		private TimeLine a;

		// Token: 0x040004F2 RID: 1266
		private object a;

		// Token: 0x040004F3 RID: 1267
		private JNSF a;

		// Token: 0x040004F4 RID: 1268
		private static object b = new object();
	}
}
