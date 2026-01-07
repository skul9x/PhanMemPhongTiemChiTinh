using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Win32;

namespace Janus.Windows.ExplorerBar.Design
{
	// Token: 0x0200004B RID: 75
	public partial class GroupsDesigner : Form
	{
		// Token: 0x17000110 RID: 272
		// (get) Token: 0x06000507 RID: 1287 RVA: 0x0001D233 File Offset: 0x0001B433
		// (set) Token: 0x06000508 RID: 1288 RVA: 0x0001D23B File Offset: 0x0001B43B
		public ExplorerBar ExplorerBar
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
					this.k();
					this.c = this.a;
					ExplorerBar explorerBar = this.a;
				}
			}
		}

		// Token: 0x06000509 RID: 1289 RVA: 0x0001D26C File Offset: 0x0001B46C
		public GroupsDesigner()
		{
			this.a();
		}

		// Token: 0x0600050B RID: 1291 RVA: 0x0001D29C File Offset: 0x0001B49C
		private void a()
		{
			this.a = new Container();
			ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(GroupsDesigner));
			this.a = new TabControl();
			this.a = new TabPage();
			this.e = new Label();
			this.a = new ComboBox();
			this.a = new ToolBar();
			this.a = new ToolBarButton();
			this.b = new ToolBarButton();
			this.c = new ToolBarButton();
			this.d = new ToolBarButton();
			this.e = new ToolBarButton();
			this.f = new ToolBarButton();
			this.a = new ImageList(this.a);
			this.d = new Label();
			this.a = new Label();
			this.b = new Label();
			this.a = new GroupBox();
			this.c = new Label();
			this.a = new TreeView();
			this.a = new PropertyGrid();
			this.b = new TabPage();
			this.a = new Button();
			this.b = new Button();
			this.a.SuspendLayout();
			this.a.SuspendLayout();
			this.a.SuspendLayout();
			base.SuspendLayout();
			this.a.Anchor = (AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);
			this.a.Controls.Add(this.a);
			this.a.Controls.Add(this.b);
			this.a.ImageList = this.a;
			this.a.Location = new Point(0, 0);
			this.a.Name = global::a.a("ᓝᓊᓋᒬᓘᓗᓝᓛᓘᓕᒚ");
			this.a.SelectedIndex = 0;
			this.a.Size = new Size(568, 360);
			this.a.TabIndex = 0;
			this.a.SelectedIndexChanged += this.d;
			this.a.Controls.Add(this.e);
			this.a.Controls.Add(this.a);
			this.a.Controls.Add(this.a);
			this.a.Controls.Add(this.d);
			this.a.Controls.Add(this.a);
			this.a.Controls.Add(this.b);
			this.a.Controls.Add(this.a);
			this.a.Controls.Add(this.a);
			this.a.Controls.Add(this.a);
			this.a.ImageIndex = 9;
			this.a.Location = new Point(4, 23);
			this.a.Name = global::a.a("ᓝᓊᓋᒰᓛᓘᓞᓙᓜ");
			this.a.Size = new Size(560, 333);
			this.a.TabIndex = 0;
			this.a.Text = global::a.a("ᒰᓎᓗᓎᓛᓊᓕᒉᒹᓛᓘᓙᓎᓛᓝᓒᓎᓜ");
			this.e.AutoSize = true;
			this.e.BackColor = SystemColors.ControlDark;
			this.e.ForeColor = Color.White;
			this.e.Location = new Point(372, 3);
			this.e.Name = global::a.a("ᓕᓊᓋᓎᓕᒞ");
			this.e.Size = new Size(40, 13);
			this.e.TabIndex = 26;
			this.e.Text = global::a.a("ᒵᓊᓢᓘᓞᓝᒣ");
			this.a.Anchor = (AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right);
			this.a.DropDownStyle = ComboBoxStyle.DropDownList;
			this.a.FormattingEnabled = true;
			this.a.Location = new Point(416, 0);
			this.a.Name = global::a.a("ᓌᓘᓖᓋᓘᒫᓘᓡᒚ");
			this.a.Size = new Size(136, 21);
			this.a.TabIndex = 25;
			this.a.SelectedValueChanged += this.e;
			this.a.Appearance = ToolBarAppearance.Flat;
			this.a.Buttons.AddRange(new ToolBarButton[]
			{
				this.a,
				this.b,
				this.c,
				this.d,
				this.e,
				this.f
			});
			this.a.Divider = false;
			this.a.DropDownArrows = true;
			this.a.ImageList = this.a;
			this.a.Location = new Point(0, 24);
			this.a.Name = global::a.a("ᓝᓋᒸᓙᓎᓛᓊᓝᓒᓘᓗᓜ");
			this.a.ShowToolTips = true;
			this.a.Size = new Size(560, 26);
			this.a.TabIndex = 23;
			this.a.TextAlign = ToolBarTextAlign.Right;
			this.a.ButtonClick += this.a;
			this.a.ImageIndex = 0;
			this.a.Name = global::a.a("ᓝᓋᓝᓗᒪᓍᓍ");
			this.a.Tag = global::a.a("ᒪᓍᓍ");
			this.a.Text = global::a.a("ᒪᓍᓍ");
			this.b.ImageIndex = 1;
			this.b.Name = global::a.a("ᓝᓋᓝᓗᒻᓎᓖᓘᓟᓎ");
			this.b.Tag = global::a.a("ᒻᓎᓖᓘᓟᓎ");
			this.b.Text = global::a.a("ᒻᓎᓖᓘᓟᓎ");
			this.c.ImageIndex = 2;
			this.c.Name = global::a.a("ᓝᓋᓝᓗᒬᓕᓎᓊᓛ");
			this.c.Tag = global::a.a("ᒬᓕᓎᓊᓛ");
			this.c.Text = global::a.a("ᒬᓕᓎᓊᓛ");
			this.d.Name = global::a.a("ᓝᓘᓘᓕᒼᓎᓙᒚ");
			this.d.Style = ToolBarButtonStyle.Separator;
			this.e.ImageIndex = 3;
			this.e.Name = global::a.a("ᓝᓋᓝᓗᒶᓘᓟᓎᒾᓙ");
			this.e.Tag = global::a.a("ᒾᓙ");
			this.f.ImageIndex = 4;
			this.f.Name = global::a.a("ᓝᓋᓝᓗᒶᓘᓟᓎᒭᓘᓠᓗ");
			this.f.Tag = global::a.a("ᒭᓘᓠᓗ");
			this.a.ImageStream = (ImageListStreamer)componentResourceManager.GetObject(global::a.a("ᓒᓌᓘᓗᓜᒗᒲᓖᓊᓐᓎᒼᓝᓛᓎᓊᓖ"));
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
			this.a.Images.SetKeyName(16, global::a.a("ᒯᓘᓕᓍᓎᓛᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎᓜᒗᓒᓌᓘ"));
			this.a.Images.SetKeyName(17, global::a.a("ᒯᓘᓕᓍᓎᓛᒬᓎᓛᓛᓊᓍᓘᒗᓒᓌᓘ"));
			this.a.Images.SetKeyName(18, global::a.a("ᒯᓘᓕᓍᓎᓛᒪᓋᓒᓎᓛᓝᓘᒗᓒᓌᓘ"));
			this.d.BackColor = SystemColors.ControlDark;
			this.d.Dock = DockStyle.Top;
			this.d.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 11.25f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.d.ForeColor = Color.White;
			this.d.Location = new Point(0, 0);
			this.d.Name = global::a.a("ᓕᓊᓋᓎᓕᒝ");
			this.d.Size = new Size(560, 24);
			this.d.TabIndex = 24;
			this.d.Text = global::a.a("ᒮᓡᓙᓕᓘᓛᓎᓛᒫᓊᓛᒉᒭᓎᓜᓒᓐᓗᓎᓛ");
			this.d.TextAlign = ContentAlignment.MiddleLeft;
			this.a.AutoSize = true;
			this.a.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.a.Location = new Point(272, 56);
			this.a.Name = global::a.a("ᓕᓊᓋᓎᓕᒚ");
			this.a.Size = new Size(65, 13);
			this.a.TabIndex = 15;
			this.a.Text = global::a.a("ᒹᓛᓘᓙᓎᓛᓝᓒᓎᓜᒣ");
			this.b.AutoSize = true;
			this.b.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.b.Location = new Point(8, 56);
			this.b.Name = global::a.a("ᓕᓊᓋᓎᓕᒛ");
			this.b.Size = new Size(46, 13);
			this.b.TabIndex = 16;
			this.b.Text = global::a.a("ᒰᓛᓘᓞᓙᓜᒣ");
			this.a.Anchor = (AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);
			this.a.Controls.Add(this.c);
			this.a.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.a.Location = new Point(272, 64);
			this.a.Name = global::a.a("ᓐᓛᓘᓞᓙᒫᓘᓡᒚ");
			this.a.Size = new Size(280, 263);
			this.a.TabIndex = 22;
			this.a.TabStop = false;
			this.a.Visible = false;
			this.c.Dock = DockStyle.Fill;
			this.c.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.c.Location = new Point(3, 17);
			this.c.Name = global::a.a("ᓕᓊᓋᓎᓕᒜ");
			this.c.Size = new Size(274, 243);
			this.c.TabIndex = 0;
			this.a.Anchor = (AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left);
			this.a.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.a.HideSelection = false;
			this.a.ImageIndex = 0;
			this.a.ImageList = this.a;
			this.a.Location = new Point(8, 72);
			this.a.Name = global::a.a("ᓝᓛᓎᓎᒿᓒᓎᓠᒚ");
			this.a.SelectedImageIndex = 0;
			this.a.Size = new Size(256, 255);
			this.a.TabIndex = 13;
			this.a.AfterExpand += this.b;
			this.a.AfterSelect += this.a;
			this.a.AfterCollapse += this.c;
			this.a.Anchor = (AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);
			this.a.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.a.LineColor = SystemColors.Control;
			this.a.Location = new Point(272, 72);
			this.a.Name = global::a.a("ᓙᓛᓘᓙᓎᓛᓝᓢᒰᓛᓒᓍᒚ");
			this.a.Size = new Size(272, 255);
			this.a.TabIndex = 14;
			this.a.ToolbarVisible = false;
			this.a.PropertyValueChanged += this.a;
			this.b.ImageIndex = 10;
			this.b.Location = new Point(4, 23);
			this.b.Name = global::a.a("ᓝᓊᓋᒵᓊᓢᓘᓞᓝᓜ");
			this.b.Size = new Size(560, 333);
			this.b.TabIndex = 1;
			this.b.Text = global::a.a("ᒵᓊᓢᓘᓞᓝᒉᒶᓊᓗᓊᓐᓎᓛ");
			this.a.Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.a.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.a.Location = new Point(400, 376);
			this.a.Name = global::a.a("ᓋᓝᓗᒸᓔ");
			this.a.Size = new Size(72, 24);
			this.a.TabIndex = 11;
			this.a.Text = global::a.a("ᒸᒴ");
			this.a.Click += this.a;
			this.b.Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.b.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.b.Location = new Point(488, 376);
			this.b.Name = global::a.a("ᓋᓝᓗᒬᓊᓗᓌᓎᓕ");
			this.b.Size = new Size(72, 24);
			this.b.TabIndex = 11;
			this.b.Text = global::a.a("ᒬᓊᓗᓌᓎᓕ");
			this.b.Click += this.b;
			base.ClientSize = new Size(568, 414);
			base.Controls.Add(this.a);
			base.Controls.Add(this.a);
			base.Controls.Add(this.b);
			this.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			base.Name = global::a.a("ᒰᓛᓘᓞᓙᓜᒭᓎᓜᓒᓐᓗᓎᓛ");
			this.Text = global::a.a("ᒰᓛᓘᓞᓙᓜᒉᒭᓎᓜᓒᓐᓗᓎᓛ");
			base.Load += this.c;
			base.Closing += this.a;
			this.a.ResumeLayout(false);
			this.a.ResumeLayout(false);
			this.a.PerformLayout();
			this.a.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x0600050C RID: 1292 RVA: 0x0001E2D8 File Offset: 0x0001C4D8
		private ExplorerBarGroupCollection b()
		{
			ExplorerBarGroupCollection explorerBarGroupCollection = new ExplorerBarGroupCollection(this.a);
			foreach (object obj in this.a.Groups)
			{
				ExplorerBarGroup explorerBarGroup = (ExplorerBarGroup)obj;
				ExplorerBarGroup explorerBarGroup2 = explorerBarGroup.a();
				foreach (object obj2 in explorerBarGroup.Items)
				{
					ExplorerBarItem explorerBarItem = (ExplorerBarItem)obj2;
					ExplorerBarItem item = explorerBarItem.a();
					explorerBarGroup2.Items.Add(item);
				}
				explorerBarGroupCollection.Add(explorerBarGroup2);
			}
			return explorerBarGroupCollection;
		}

		// Token: 0x0600050D RID: 1293 RVA: 0x0001E3B0 File Offset: 0x0001C5B0
		private void c()
		{
			try
			{
				ExplorerBarGroupCollection explorerBarGroupCollection = this.b();
				this.a.Nodes.Clear();
				TreeNode treeNode = new TreeNode(global::a.a("ᒮᓡᓙᓕᓘᓛᓎᓛᒫᓊᓛ"), 15, 15);
				treeNode.Tag = this.a;
				this.a.Nodes.Add(treeNode);
				this.a = new TreeNode(global::a.a("ᒰᓛᓘᓞᓙᓜ"), 11, 11);
				this.a.Tag = explorerBarGroupCollection;
				treeNode.Nodes.Add(this.a);
				foreach (object obj in explorerBarGroupCollection)
				{
					ExplorerBarGroup explorerBarGroup = (ExplorerBarGroup)obj;
					TreeNode treeNode2 = new TreeNode(global::a.a("ᓄ") + explorerBarGroup.d.ToString() + global::a.a("ᓆᒉ") + explorerBarGroup.Key, 12, 12);
					treeNode2.Tag = explorerBarGroup;
					this.a.Nodes.Add(treeNode2);
					TreeNode treeNode3 = new TreeNode(global::a.a("ᒲᓝᓎᓖᓜ"), 13, 13);
					treeNode3.Tag = explorerBarGroup.Items;
					treeNode2.Nodes.Add(treeNode3);
					foreach (object obj2 in explorerBarGroup.Items)
					{
						ExplorerBarItem explorerBarItem = (ExplorerBarItem)obj2;
						TreeNode treeNode4 = new TreeNode(global::a.a("ᓄ") + explorerBarItem.c.ToString() + global::a.a("ᓆᒉ") + explorerBarItem.Key, 14, 14);
						treeNode4.Tag = explorerBarItem;
						treeNode3.Nodes.Add(treeNode4);
					}
				}
				TreeNode treeNode5 = new TreeNode(global::a.a("ᒹᓛᓎᓍᓎᓏᓒᓗᓎᓍᒉᒼᓝᓢᓕᓎᓜ"), 17, 17);
				treeNode5.Nodes.Add(this.a(this.a.BackgroundFormatStyle, global::a.a("ᒫᓊᓌᓔᓐᓛᓘᓞᓗᓍᒉᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ")));
				treeNode5.Nodes.Add(this.a(this.a.GroupsStateStyles, global::a.a("ᒰᓛᓘᓞᓙᓜᒉᒼᓝᓊᓝᓎᒼᓝᓢᓕᓎᓜ")));
				treeNode5.Nodes.Add(this.a(this.a.SpecialGroupsStateStyles, global::a.a("ᒼᓙᓎᓌᓒᓊᓕᒉᒰᓛᓘᓞᓙᓜᒉᒼᓝᓊᓝᓎᒼᓝᓢᓕᓎᓜ")));
				treeNode5.Nodes.Add(this.a(this.a.ItemsStateStyles, global::a.a("ᒲᓝᓎᓖᓜᒉᒼᓝᓊᓝᓎᒼᓝᓢᓕᓎᓜ")));
				treeNode.Nodes.Add(treeNode5);
				treeNode.Expand();
				this.a.Expand();
				treeNode5.Expand();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.ToString());
			}
		}

		// Token: 0x0600050E RID: 1294 RVA: 0x0001E6C0 File Offset: 0x0001C8C0
		private TreeNode a(ExplorerBarFormatStyle A_1, string A_2)
		{
			return new TreeNode(A_2, 8, 8)
			{
				Tag = A_1
			};
		}

		// Token: 0x0600050F RID: 1295 RVA: 0x0001E6E0 File Offset: 0x0001C8E0
		private TreeNode a(ExplorerBarStateStyles A_1, string A_2)
		{
			return new TreeNode(A_2, 16, 16)
			{
				Nodes = 
				{
					this.a(A_1.DisabledFormatStyle, global::a.a("ᒭᓒᓜᓊᓋᓕᓎᓍᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ")),
					this.a(A_1.FormatStyle, global::a.a("ᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ")),
					this.a(A_1.HotFormatStyle, global::a.a("ᒱᓘᓝᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ")),
					this.a(A_1.PressedFormatStyle, global::a.a("ᒹᓛᓎᓜᓜᓎᓍᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ")),
					this.a(A_1.SelectedFormatStyle, global::a.a("ᒼᓎᓕᓎᓌᓝᓎᓍᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"))
				}
			};
		}

		// Token: 0x06000510 RID: 1296 RVA: 0x0001E7A4 File Offset: 0x0001C9A4
		private void a(object A_1, TreeViewEventArgs A_2)
		{
			if (A_2.Node.Tag == null)
			{
				this.a.Enabled = false;
				this.c.Enabled = false;
				this.b.Enabled = false;
				this.a.Visible = false;
				this.a.Visible = false;
				return;
			}
			Type type = A_2.Node.Tag.GetType();
			if (type == typeof(ExplorerBar) || type == typeof(ExplorerBarFormatStyle))
			{
				this.a.Enabled = false;
				this.c.Enabled = false;
				this.b.Enabled = false;
				this.a.Visible = true;
				this.a.Visible = false;
				this.a.SelectedObject = A_2.Node.Tag;
			}
			else
			{
				this.a.Enabled = true;
				if (type == typeof(ExplorerBarItemCollection) || type == typeof(ExplorerBarGroupCollection))
				{
					this.c.Enabled = true;
					if (type == typeof(ExplorerBarGroupCollection))
					{
						this.a.Text = global::a.a("ᒪᓍᓍᒉᒰᓛᓘᓞᓙ");
						this.c.Text = global::a.a("ᒬᓕᓒᓌᓔᒉᓝᓑᓎᒉᒐᒪᓍᓍᒰᓛᓘᓞᓙᒐᒉᓋᓞᓝᓝᓘᓗᒉᓝᓘᒉᓊᓍᓍᒉᓊᒉᓗᓎᓠᒉᓐᓛᓘᓞᓙᒉᓝᓘᒉᓝᓑᓒᓜᒉᓌᓘᓗᓝᓛᓘᓕ");
					}
					else
					{
						this.c.Text = global::a.a("ᒬᓕᓒᓌᓔᒉᓝᓑᓎᒉᒐᒪᓍᓍᒲᓝᓎᓖᒐᒉᓋᓞᓝᓝᓘᓗᒉᓝᓘᒉᓊᓍᓍᒉᓊᒉᓗᓎᓠᒉᓒᓝᓎᓖᒉᓝᓘᒉᓝᓑᓒᓜᒉᓐᓛᓘᓞᓙ");
						this.a.Text = global::a.a("ᒪᓍᓍᒉᒲᓝᓎᓖ");
					}
					this.b.Enabled = false;
					this.a.Visible = false;
					this.a.Visible = true;
				}
				else
				{
					this.c.Enabled = false;
					this.a.Visible = true;
					this.a.Visible = false;
					this.c.Text = global::a.a("");
					this.b.Enabled = true;
					if (type == typeof(ExplorerBarGroup))
					{
						this.a.Text = global::a.a("ᒪᓍᓍᒉᒰᓛᓘᓞᓙ");
					}
					else
					{
						this.a.Text = global::a.a("ᒪᓍᓍᒉᒲᓝᓎᓖ");
					}
					this.a.SelectedObject = A_2.Node.Tag;
				}
			}
			if (this.a.SelectedNode.NextNode == null)
			{
				this.f.Enabled = false;
			}
			else
			{
				this.f.Enabled = true;
			}
			if (this.a.SelectedNode.PrevNode == null)
			{
				this.e.Enabled = false;
				return;
			}
			this.e.Enabled = true;
		}

		// Token: 0x06000511 RID: 1297 RVA: 0x0001EA2C File Offset: 0x0001CC2C
		private void a(TreeNode A_1, ExplorerBarGroup A_2)
		{
			TreeNode treeNode = new TreeNode(global::a.a("ᒲᓝᓎᓖᓜ"), 13, 13);
			treeNode.Tag = A_2.Items;
			A_1.Nodes.Add(treeNode);
		}

		// Token: 0x06000512 RID: 1298 RVA: 0x0001EA68 File Offset: 0x0001CC68
		private string a(Type A_1, string A_2, int A_3, ArrayList A_4)
		{
			string text = global::a.a("");
			PropertyDescriptor propertyDescriptor = TypeDescriptor.GetProperties(A_1).Find(global::a.a("ᒴᓎᓢ"), true);
			if (propertyDescriptor != null)
			{
				text = A_2 + A_3;
				foreach (object component in A_4)
				{
					if (string.Compare((string)propertyDescriptor.GetValue(component), text, true) == 0)
					{
						return this.a(A_1, A_2, A_3 + 1, A_4);
					}
				}
				return text;
			}
			return text;
		}

		// Token: 0x06000513 RID: 1299 RVA: 0x0001EB14 File Offset: 0x0001CD14
		private void d()
		{
			if (this.ExplorerBar != null && this.a.SelectedNode != null)
			{
				if (this.a.SelectedNode.Tag.GetType() == typeof(ExplorerBarGroup) || this.a.SelectedNode.Tag.GetType() == typeof(ExplorerBarGroupCollection))
				{
					this.a.SelectedNode.Tag.GetType();
					ExplorerBarGroup explorerBarGroup = new ExplorerBarGroup(global::a.a("ᒷᓎᓠᒉᒰᓛᓘᓞᓙ"));
					ArrayList arrayList = new ArrayList(this.a.Nodes.Count);
					foreach (object obj in this.a.Nodes)
					{
						TreeNode treeNode = (TreeNode)obj;
						arrayList.Add(treeNode.Tag);
					}
					explorerBarGroup.Key = this.a(typeof(ExplorerBarGroup), global::a.a("ᒰᓛᓘᓞᓙ"), 1, arrayList);
					TreeNode treeNode2 = new TreeNode(string.Concat(new object[]
					{
						global::a.a("ᓄ"),
						this.a.Nodes.Count,
						global::a.a("ᓆᒉ"),
						explorerBarGroup.Key
					}), 12, 12);
					treeNode2.Tag = explorerBarGroup;
					explorerBarGroup.a = (ExplorerBarGroupCollection)this.a.Tag;
					this.a.Nodes.Add(treeNode2);
					this.a.SelectedNode = treeNode2;
					this.a(treeNode2, explorerBarGroup);
					return;
				}
				this.i();
			}
		}

		// Token: 0x06000514 RID: 1300 RVA: 0x0001ECE4 File Offset: 0x0001CEE4
		private void e()
		{
			if (this.a != null && this.a.SelectedNode != null)
			{
				if (this.a.SelectedNode.Tag.GetType() == typeof(ExplorerBarGroup))
				{
					TreeNode selectedNode = this.a.SelectedNode;
					if (this.a.SelectedNode.NextNode == null)
					{
						this.a.SelectedNode = this.a.SelectedNode.PrevNode;
					}
					else
					{
						this.a.SelectedNode = this.a.SelectedNode.NextNode;
					}
					ExplorerBarGroup explorerBarGroup = (ExplorerBarGroup)selectedNode.Tag;
					this.a.Nodes.Remove(selectedNode);
					return;
				}
				if (this.a.SelectedNode.Tag.GetType() == typeof(ExplorerBarItem))
				{
					TreeNode selectedNode2 = this.a.SelectedNode;
					if (this.a.SelectedNode.NextNode == null)
					{
						this.a.SelectedNode = this.a.SelectedNode.PrevNode;
					}
					else
					{
						this.a.SelectedNode = this.a.SelectedNode.NextNode;
					}
					ExplorerBarItem explorerBarItem = (ExplorerBarItem)selectedNode2.Tag;
					this.a.Nodes.Remove(selectedNode2);
				}
			}
		}

		// Token: 0x06000515 RID: 1301 RVA: 0x0001EE38 File Offset: 0x0001D038
		protected override void OnPaint(PaintEventArgs e)
		{
			Point pt = new Point(base.ClientRectangle.Left + 10, base.ClientRectangle.Bottom - 45);
			Point pt2 = new Point(base.ClientRectangle.Right - 10, base.ClientRectangle.Bottom - 45);
			e.Graphics.DrawLine(SystemPens.ControlDark, pt, pt2);
			pt.Offset(0, 1);
			pt2.Offset(0, 1);
			e.Graphics.DrawLine(SystemPens.ControlLightLight, pt, pt2);
		}

		// Token: 0x06000516 RID: 1302 RVA: 0x0001EECF File Offset: 0x0001D0CF
		private void a(object A_1, EventArgs A_2)
		{
			this.f();
			base.DialogResult = DialogResult.OK;
			base.Close();
		}

		// Token: 0x06000517 RID: 1303 RVA: 0x0001EEE4 File Offset: 0x0001D0E4
		private void f()
		{
			ExplorerBarGroup[] array = new ExplorerBarGroup[this.a.Nodes.Count];
			this.a.SelectedNode = this.a.FirstNode;
			for (int i = 0; i < this.a.Nodes.Count; i++)
			{
				ExplorerBarGroup explorerBarGroup = (ExplorerBarGroup)this.a.Nodes[i].Tag;
				explorerBarGroup.a = null;
				TreeNode a_ = this.a.Nodes[i].Nodes[0];
				this.b(a_, explorerBarGroup);
				array[i] = explorerBarGroup;
			}
			ArrayList arrayList = new ArrayList();
			foreach (object obj in this.a.Groups)
			{
				ExplorerBarGroup explorerBarGroup2 = (ExplorerBarGroup)obj;
				if (explorerBarGroup2.ContainerControl != null)
				{
					arrayList.Add(explorerBarGroup2.ContainerControl);
				}
			}
			this.a.Groups.g();
			this.a.Groups.AddRange(array);
			foreach (object obj2 in arrayList)
			{
				ExplorerBarContainerControl explorerBarContainerControl = (ExplorerBarContainerControl)obj2;
				bool flag = true;
				foreach (ExplorerBarGroup explorerBarGroup3 in array)
				{
					if (explorerBarGroup3.ContainerControl != null && explorerBarGroup3.ContainerControl.Equals(explorerBarContainerControl))
					{
						explorerBarGroup3.ContainerControl.c = explorerBarGroup3;
						flag = false;
						break;
					}
				}
				if (flag)
				{
					explorerBarContainerControl.Dispose();
				}
			}
		}

		// Token: 0x06000518 RID: 1304 RVA: 0x0001F0B8 File Offset: 0x0001D2B8
		private void b(TreeNode A_1, ExplorerBarGroup A_2)
		{
			if (A_1.Tag.GetType() == typeof(ExplorerBarItemCollection))
			{
				ExplorerBarItem[] array = new ExplorerBarItem[A_1.Nodes.Count];
				for (int i = 0; i < A_1.Nodes.Count; i++)
				{
					ExplorerBarItem explorerBarItem = (ExplorerBarItem)A_1.Nodes[i].Tag;
					explorerBarItem.a = null;
					array[i] = explorerBarItem;
				}
				A_2.Items.Clear();
				A_2.Items.AddRange(array);
			}
		}

		// Token: 0x06000519 RID: 1305 RVA: 0x0001F13C File Offset: 0x0001D33C
		private void a(ExplorerBarGroup A_1)
		{
			foreach (object obj in A_1.Items)
			{
				ExplorerBarItem explorerBarItem = (ExplorerBarItem)obj;
				if (explorerBarItem.a == null)
				{
					A_1.Items.Remove(explorerBarItem);
				}
			}
		}

		// Token: 0x0600051A RID: 1306 RVA: 0x0001F1A4 File Offset: 0x0001D3A4
		private void b(object A_1, EventArgs A_2)
		{
			foreach (object obj in this.a.Nodes)
			{
				TreeNode treeNode = (TreeNode)obj;
				ExplorerBarGroup explorerBarGroup = (ExplorerBarGroup)treeNode.Tag;
				if (explorerBarGroup.a == null)
				{
					this.a.Groups.Remove(explorerBarGroup);
				}
				this.a(explorerBarGroup);
			}
			base.Close();
		}

		// Token: 0x0600051B RID: 1307 RVA: 0x0001F230 File Offset: 0x0001D430
		private void g()
		{
			if (this.a.SelectedNode.PrevNode != null)
			{
				TreeNode parent = this.a.SelectedNode.Parent;
				TreeNode selectedNode = this.a.SelectedNode;
				int index = this.a.SelectedNode.Index - 1;
				parent.Nodes.Remove(selectedNode);
				parent.Nodes.Insert(index, selectedNode);
				this.a.SelectedNode = selectedNode;
			}
		}

		// Token: 0x0600051C RID: 1308 RVA: 0x0001F2A4 File Offset: 0x0001D4A4
		private void h()
		{
			if (this.a.SelectedNode.NextNode != null)
			{
				TreeNode parent = this.a.SelectedNode.Parent;
				TreeNode selectedNode = this.a.SelectedNode;
				int index = this.a.SelectedNode.Index + 1;
				parent.Nodes.Remove(selectedNode);
				parent.Nodes.Insert(index, selectedNode);
				this.a.SelectedNode = selectedNode;
			}
		}

		// Token: 0x0600051D RID: 1309 RVA: 0x0001F318 File Offset: 0x0001D518
		private void i()
		{
			if (this.ExplorerBar != null && this.a.SelectedNode != null)
			{
				Type type = this.a.SelectedNode.Tag.GetType();
				ExplorerBarItem explorerBarItem = new ExplorerBarItem(global::a.a("ᒷᓎᓠᒉᒲᓝᓎᓖ"));
				TreeNode treeNode = null;
				if (type == typeof(ExplorerBarGroup))
				{
					treeNode = this.a.SelectedNode.Nodes[0];
				}
				if (type == typeof(ExplorerBarItemCollection))
				{
					treeNode = this.a.SelectedNode;
				}
				else if (type == typeof(ExplorerBarItem))
				{
					treeNode = this.a.SelectedNode.Parent;
				}
				ArrayList arrayList = new ArrayList(treeNode.Nodes.Count);
				foreach (object obj in treeNode.Nodes)
				{
					TreeNode treeNode2 = (TreeNode)obj;
					arrayList.Add(treeNode2.Tag);
				}
				explorerBarItem.a = (ExplorerBarItemCollection)treeNode.Tag;
				explorerBarItem.Key = this.a(typeof(ExplorerBarItem), global::a.a("ᒲᓝᓎᓖ"), 1, arrayList);
				TreeNode treeNode3 = new TreeNode(string.Concat(new object[]
				{
					global::a.a("ᓄ"),
					treeNode.Nodes.Count,
					global::a.a("ᓆᒉ"),
					explorerBarItem.Key
				}), 14, 14);
				treeNode3.Tag = explorerBarItem;
				treeNode.Nodes.Add(treeNode3);
				this.a.SelectedNode = treeNode3;
			}
		}

		// Token: 0x0600051E RID: 1310 RVA: 0x0001F4DC File Offset: 0x0001D6DC
		private void a(object A_1, PropertyValueChangedEventArgs A_2)
		{
			if (A_2.ChangedItem.PropertyDescriptor.Name == global::a.a("ᒴᓎᓢ"))
			{
				this.a.SelectedNode.Text = string.Concat(new object[]
				{
					global::a.a("ᓄ"),
					this.a.SelectedNode.Index,
					global::a.a("ᓆᒉ"),
					A_2.ChangedItem.Value.ToString()
				});
			}
		}

		// Token: 0x0600051F RID: 1311 RVA: 0x0001F56C File Offset: 0x0001D76C
		private void c(object A_1, EventArgs A_2)
		{
			try
			{
				RegistryKey registryKey = Registry.CurrentUser.CreateSubKey(global::a.a("ᒼᓘᓏᓝᓠᓊᓛᓎᓅᒳᓊᓗᓞᓜᒉᒼᓢᓜᓝᓎᓖᓜᓅᒮᓡᓙᓕᓘᓛᓎᓛᒫᓊᓛᒉᓌᓘᓗᓝᓛᓘᓕ"));
				Rectangle empty = Rectangle.Empty;
				empty.Width = (int)registryKey.GetValue(global::a.a("ᓀᓒᓍᓝᓑ"), 538);
				empty.Height = (int)registryKey.GetValue(global::a.a("ᒱᓎᓒᓐᓑᓝ"), 352);
				empty.Y = (int)registryKey.GetValue(global::a.a("ᒽᓘᓙ"), 0);
				empty.X = (int)registryKey.GetValue(global::a.a("ᒵᓎᓏᓝ"), 0);
				Rectangle virtualScreen = SystemInformation.VirtualScreen;
				if (empty.Right > virtualScreen.Right)
				{
					empty.X = empty.Right - empty.Width;
				}
				if (empty.X < virtualScreen.Left)
				{
					empty.X = SystemInformation.VirtualScreen.Left;
				}
				if (empty.Y + empty.Height > virtualScreen.Bottom)
				{
					if (empty.Y > virtualScreen.Bottom - empty.Bottom)
					{
						empty.Y -= empty.Height;
						if (empty.Y < SystemInformation.VirtualScreen.Top)
						{
							empty.Y = SystemInformation.VirtualScreen.Top;
						}
					}
					else
					{
						empty.Height = virtualScreen.Bottom - empty.Bottom;
					}
				}
				base.Bounds = empty;
				base.WindowState = (FormWindowState)registryKey.GetValue(global::a.a("ᓀᓒᓗᓍᓘᓠᒉᒼᓝᓊᓝᓎ"), FormWindowState.Normal);
			}
			catch
			{
			}
			this.a.CommandsVisibleIfAvailable = false;
			this.a.PropertySort = PropertySort.Alphabetical;
			this.a.ToolbarVisible = true;
			this.a.SelectedNode = this.a.Nodes[0];
			this.a.Nodes[0].Expand();
		}

		// Token: 0x06000520 RID: 1312 RVA: 0x0001F7A0 File Offset: 0x0001D9A0
		private void a(object A_1, CancelEventArgs A_2)
		{
			try
			{
				RegistryKey registryKey = Registry.CurrentUser.CreateSubKey(global::a.a("ᒼᓘᓏᓝᓠᓊᓛᓎᓅᒳᓊᓗᓞᓜᒉᒼᓢᓜᓝᓎᓖᓜᓅᒮᓡᓙᓕᓘᓛᓎᓛᒫᓊᓛᒉᓌᓘᓗᓝᓛᓘᓕ"));
				Rectangle empty = Rectangle.Empty;
				registryKey.SetValue(global::a.a("ᓀᓒᓍᓝᓑ"), base.Width);
				registryKey.SetValue(global::a.a("ᒱᓎᓒᓐᓑᓝ"), base.Height);
				registryKey.SetValue(global::a.a("ᒽᓘᓙ"), base.Top);
				registryKey.SetValue(global::a.a("ᒵᓎᓏᓝ"), base.Left);
				registryKey.SetValue(global::a.a("ᓀᓒᓗᓍᓘᓠᒉᒼᓝᓊᓝᓎ"), base.WindowState);
			}
			catch
			{
			}
		}

		// Token: 0x06000521 RID: 1313 RVA: 0x0001F864 File Offset: 0x0001DA64
		private void a(object A_1, ToolBarButtonClickEventArgs A_2)
		{
			switch (this.a.Buttons.IndexOf(A_2.Button))
			{
			case 0:
				this.d();
				return;
			case 1:
				this.e();
				return;
			case 2:
				this.a.SelectedNode.Nodes.Clear();
				return;
			case 3:
				break;
			case 4:
				this.g();
				return;
			case 5:
				this.h();
				break;
			default:
				return;
			}
		}

		// Token: 0x06000522 RID: 1314 RVA: 0x0001F8D8 File Offset: 0x0001DAD8
		private void d(object A_1, EventArgs A_2)
		{
			if (this.c != this.b)
			{
				this.f();
			}
			this.a(this.a.SelectedTab);
		}

		// Token: 0x06000523 RID: 1315 RVA: 0x0001F8FF File Offset: 0x0001DAFF
		private JNSF j()
		{
			return this.a;
		}

		// Token: 0x06000524 RID: 1316 RVA: 0x0001F908 File Offset: 0x0001DB08
		private void a(JNSF A_1)
		{
			if (this.a != A_1)
			{
				if (this.a != null)
				{
					this.a.SelectTab -= this.f;
					((Control)this.a).Dispose();
				}
				this.a = A_1;
				if (this.a != null)
				{
					((Control)this.a).Dock = DockStyle.Fill;
					this.a.ExplorerBar = this.a;
					this.a.SelectTab += this.f;
					this.a.SelectedTab.Controls.Add((Control)this.a);
				}
			}
		}

		// Token: 0x06000525 RID: 1317 RVA: 0x0001F9B8 File Offset: 0x0001DBB8
		private void e(object A_1, EventArgs A_2)
		{
			if (this.c == this.b)
			{
				return;
			}
			this.f();
			if (this.a.CurrentLayout != (ExplorerBarLayout)this.a.SelectedValue)
			{
				if (this.a != null && !this.j().CommitChanges())
				{
					return;
				}
				this.a(null);
				if (this.a.CurrentLayout != null)
				{
					this.a.CurrentLayout.Update();
				}
				this.a.CurrentLayout = (ExplorerBarLayout)this.a.SelectedValue;
				this.m();
			}
		}

		// Token: 0x06000526 RID: 1318 RVA: 0x0001FA54 File Offset: 0x0001DC54
		private void k()
		{
			this.a.SelectedValueChanged -= this.e;
			ArrayList arrayList = new ArrayList();
			arrayList.Add(new ON(null, global::a.a("ᒑᓗᓘᓗᓎᒒ")));
			this.a(arrayList, this.a.Layouts, 0);
			this.a.ValueMember = global::a.a("ᒸᓋᓓᓎᓌᓝ");
			this.a.DisplayMember = global::a.a("ᒷᓊᓖᓎ");
			this.a.DataSource = arrayList;
			this.a.SelectedValueChanged += this.e;
			if (this.a.CurrentLayout != null)
			{
				this.a.SelectedValue = this.a.CurrentLayout;
				return;
			}
			this.a.SelectedIndex = 0;
		}

		// Token: 0x06000527 RID: 1319 RVA: 0x0001FB28 File Offset: 0x0001DD28
		private void a(ArrayList A_1, ExplorerBarLayoutCollection A_2, int A_3)
		{
			foreach (object obj in A_2)
			{
				ExplorerBarLayout explorerBarLayout = (ExplorerBarLayout)obj;
				A_1.Add(new ON(explorerBarLayout, new string(' ', A_3 * 3) + this.a(A_2.IndexOf(explorerBarLayout), explorerBarLayout)));
				this.a(A_1, explorerBarLayout.ChildLayouts, A_3 + 1);
			}
		}

		// Token: 0x06000528 RID: 1320 RVA: 0x0001FBB0 File Offset: 0x0001DDB0
		private string a(int A_1, ExplorerBarLayout A_2)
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

		// Token: 0x06000529 RID: 1321 RVA: 0x0001FC03 File Offset: 0x0001DE03
		private void l()
		{
			this.a.Visible = true;
			this.m();
		}

		// Token: 0x0600052A RID: 1322 RVA: 0x0001FC17 File Offset: 0x0001DE17
		private void m()
		{
			this.c();
			this.a.SelectedNode = this.a.Nodes[0];
		}

		// Token: 0x0600052B RID: 1323 RVA: 0x0001FC3B File Offset: 0x0001DE3B
		private void f(object A_1, EventArgs A_2)
		{
			this.a.SelectedTab = this.a;
		}

		// Token: 0x0600052C RID: 1324 RVA: 0x0001FC4E File Offset: 0x0001DE4E
		private TabPage n()
		{
			return this.c;
		}

		// Token: 0x0600052D RID: 1325 RVA: 0x0001FC58 File Offset: 0x0001DE58
		private void a(TabPage A_1)
		{
			if (this.c != A_1)
			{
				if (this.a != null && !this.a.CommitChanges())
				{
					this.a.SelectedTab = this.c;
					return;
				}
				this.c = A_1;
				string name;
				if ((name = this.c.Name) != null)
				{
					if (name == global::a.a("ᓝᓊᓋᒵᓊᓢᓘᓞᓝᓜ"))
					{
						this.a(new JNSG());
						return;
					}
					if (name == global::a.a("ᓝᓊᓋᒰᓛᓘᓞᓙᓜ"))
					{
						this.c();
						this.k();
						return;
					}
				}
				this.a(null);
			}
		}

		// Token: 0x0600052E RID: 1326 RVA: 0x0001FCF4 File Offset: 0x0001DEF4
		private void b(object A_1, TreeViewEventArgs A_2)
		{
			if (A_2.Node.ImageIndex == 17)
			{
				A_2.Node.ImageIndex = 18;
				A_2.Node.SelectedImageIndex = 18;
			}
		}

		// Token: 0x0600052F RID: 1327 RVA: 0x0001FD1F File Offset: 0x0001DF1F
		private void c(object A_1, TreeViewEventArgs A_2)
		{
			if (A_2.Node.ImageIndex == 18)
			{
				A_2.Node.ImageIndex = 17;
				A_2.Node.SelectedImageIndex = 17;
			}
		}

		// Token: 0x0400027C RID: 636
		private const int _Deleted;

		// Token: 0x0400027D RID: 637
		private const int $FD$197;

		// Token: 0x0400027E RID: 638
		private const int $FD$198;

		// Token: 0x0400027F RID: 639
		private const int $FD$199;

		// Token: 0x04000280 RID: 640
		private const int $FD$19A;

		// Token: 0x04000281 RID: 641
		private const int $FD$19B;

		// Token: 0x04000282 RID: 642
		private const int $FD$19C;

		// Token: 0x04000283 RID: 643
		private const int $FD$19D;

		// Token: 0x04000284 RID: 644
		private const int $FD$19E;

		// Token: 0x04000285 RID: 645
		private const int $FD$19F;

		// Token: 0x04000286 RID: 646
		private TabControl a;

		// Token: 0x04000288 RID: 648
		private Label a;

		// Token: 0x04000289 RID: 649
		private Label b;

		// Token: 0x0400028A RID: 650
		private GroupBox a;

		// Token: 0x0400028B RID: 651
		private Label c;

		// Token: 0x0400028C RID: 652
		private PropertyGrid a;

		// Token: 0x0400028D RID: 653
		private TreeView a;

		// Token: 0x0400028E RID: 654
		private Button a;

		// Token: 0x0400028F RID: 655
		private ToolBar a;

		// Token: 0x04000290 RID: 656
		private ToolBarButton a;

		// Token: 0x04000291 RID: 657
		private ToolBarButton b;

		// Token: 0x04000292 RID: 658
		private ToolBarButton c;

		// Token: 0x04000293 RID: 659
		private ToolBarButton d;

		// Token: 0x04000294 RID: 660
		private ToolBarButton e;

		// Token: 0x04000295 RID: 661
		private ToolBarButton f;

		// Token: 0x04000296 RID: 662
		private ImageList a;

		// Token: 0x04000297 RID: 663
		private Label d;

		// Token: 0x04000298 RID: 664
		private ComboBox a;

		// Token: 0x04000299 RID: 665
		private Label e;

		// Token: 0x0400029A RID: 666
		private TabPage a;

		// Token: 0x0400029B RID: 667
		private TabPage b;

		// Token: 0x0400029C RID: 668
		private Button b;

		// Token: 0x0400029D RID: 669
		private ExplorerBar a;

		// Token: 0x0400029E RID: 670
		private TreeNode a;

		// Token: 0x0400029F RID: 671
		private JNSF a;

		// Token: 0x040002A0 RID: 672
		private TabPage c;
	}
}
