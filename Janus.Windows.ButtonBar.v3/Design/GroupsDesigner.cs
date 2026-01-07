using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Win32;

namespace Janus.Windows.ButtonBar.Design
{
	// Token: 0x02000035 RID: 53
	public partial class GroupsDesigner : Form
	{
		// Token: 0x170000CD RID: 205
		// (get) Token: 0x06000422 RID: 1058 RVA: 0x0001D010 File Offset: 0x0001B210
		// (set) Token: 0x06000423 RID: 1059 RVA: 0x0001D018 File Offset: 0x0001B218
		public ButtonBar ButtonBar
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
				}
			}
		}

		// Token: 0x06000424 RID: 1060 RVA: 0x0001D036 File Offset: 0x0001B236
		public GroupsDesigner()
		{
			this.a();
		}

		// Token: 0x06000426 RID: 1062 RVA: 0x0001D064 File Offset: 0x0001B264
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
			this.a.Size = new Size(584, 360);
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
			this.a.Size = new Size(576, 333);
			this.a.TabIndex = 0;
			this.a.Text = global::a.a("ᒰᓎᓗᓎᓛᓊᓕᒉᒹᓛᓘᓙᓎᓛᓝᓒᓎᓜ");
			this.e.AutoSize = true;
			this.e.BackColor = SystemColors.ControlDark;
			this.e.ForeColor = Color.White;
			this.e.Location = new Point(376, 3);
			this.e.Name = global::a.a("ᓕᓊᓋᓎᓕᒞ");
			this.e.Size = new Size(40, 13);
			this.e.TabIndex = 26;
			this.e.Text = global::a.a("ᒵᓊᓢᓘᓞᓝᒣ");
			this.a.Anchor = (AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right);
			this.a.BackColor = SystemColors.Window;
			this.a.DropDownStyle = ComboBoxStyle.DropDownList;
			this.a.ForeColor = SystemColors.WindowText;
			this.a.FormattingEnabled = true;
			this.a.Location = new Point(416, 0);
			this.a.Name = global::a.a("ᓌᓘᓖᓋᓘᒫᓘᓡᒚ");
			this.a.Size = new Size(152, 21);
			this.a.TabIndex = 0;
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
			this.a.Size = new Size(576, 26);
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
			this.d.Size = new Size(576, 24);
			this.d.TabIndex = 24;
			this.d.Text = global::a.a("ᒫᓞᓝᓝᓘᓗᒫᓊᓛᒉᒭᓎᓜᓒᓐᓗᓎᓛ");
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
			this.a.Size = new Size(296, 263);
			this.a.TabIndex = 22;
			this.a.TabStop = false;
			this.a.Visible = false;
			this.c.Dock = DockStyle.Fill;
			this.c.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.c.Location = new Point(3, 17);
			this.c.Name = global::a.a("ᓕᓊᓋᓎᓕᒜ");
			this.c.Size = new Size(290, 243);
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
			this.a.AfterExpand += this.c;
			this.a.AfterSelect += this.a;
			this.a.AfterCollapse += this.b;
			this.a.Anchor = (AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);
			this.a.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.a.LineColor = SystemColors.Control;
			this.a.Location = new Point(272, 72);
			this.a.Name = global::a.a("ᓙᓛᓘᓙᓎᓛᓝᓢᒰᓛᓒᓍᒚ");
			this.a.Size = new Size(288, 255);
			this.a.TabIndex = 14;
			this.a.ToolbarVisible = false;
			this.a.PropertyValueChanged += this.a;
			this.b.ImageIndex = 10;
			this.b.Location = new Point(4, 23);
			this.b.Name = global::a.a("ᓝᓊᓋᒵᓊᓢᓘᓞᓝᓜ");
			this.b.Size = new Size(576, 333);
			this.b.TabIndex = 1;
			this.b.Text = global::a.a("ᒵᓊᓢᓘᓞᓝᒉᒶᓊᓗᓊᓐᓎᓛ");
			this.a.Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.a.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.a.Location = new Point(408, 376);
			this.a.Name = global::a.a("ᓋᓝᓗᒸᓔ");
			this.a.Size = new Size(72, 24);
			this.a.TabIndex = 11;
			this.a.Text = global::a.a("ᒸᒴ");
			this.a.Click += this.a;
			this.b.Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.b.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.b.Location = new Point(504, 376);
			this.b.Name = global::a.a("ᓋᓝᓗᒬᓊᓗᓌᓎᓕ");
			this.b.Size = new Size(72, 24);
			this.b.TabIndex = 11;
			this.b.Text = global::a.a("ᒬᓊᓗᓌᓎᓕ");
			this.b.Click += this.b;
			base.ClientSize = new Size(584, 414);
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

		// Token: 0x06000427 RID: 1063 RVA: 0x0001E0C0 File Offset: 0x0001C2C0
		private ButtonBarGroupCollection b()
		{
			ButtonBarGroupCollection buttonBarGroupCollection = new ButtonBarGroupCollection(this.a);
			foreach (object obj in this.a.Groups)
			{
				ButtonBarGroup buttonBarGroup = (ButtonBarGroup)obj;
				ButtonBarGroup buttonBarGroup2 = buttonBarGroup.a();
				foreach (object obj2 in buttonBarGroup.Items)
				{
					ButtonBarItem buttonBarItem = (ButtonBarItem)obj2;
					ButtonBarItem item = buttonBarItem.a();
					buttonBarGroup2.Items.Add(item);
				}
				buttonBarGroupCollection.Add(buttonBarGroup2);
			}
			return buttonBarGroupCollection;
		}

		// Token: 0x06000428 RID: 1064 RVA: 0x0001E198 File Offset: 0x0001C398
		private void c()
		{
			try
			{
				ButtonBarGroupCollection buttonBarGroupCollection = this.b();
				this.a.Nodes.Clear();
				TreeNode treeNode = new TreeNode(global::a.a("ᒫᓞᓝᓝᓘᓗᒫᓊᓛ"), 11, 11);
				treeNode.Tag = this.a;
				this.a.Nodes.Add(treeNode);
				this.a = new TreeNode(global::a.a("ᒰᓛᓘᓞᓙᓜ"), 12, 12);
				this.a.Tag = buttonBarGroupCollection;
				treeNode.Nodes.Add(this.a);
				foreach (object obj in buttonBarGroupCollection)
				{
					ButtonBarGroup buttonBarGroup = (ButtonBarGroup)obj;
					TreeNode treeNode2 = new TreeNode(global::a.a("ᓄ") + buttonBarGroup.a.ToString() + global::a.a("ᓆᒉ") + buttonBarGroup.Key, 13, 13);
					treeNode2.Tag = buttonBarGroup;
					this.a.Nodes.Add(treeNode2);
					TreeNode treeNode3 = new TreeNode(global::a.a("ᒲᓝᓎᓖᓜ"), 14, 14);
					treeNode3.Tag = buttonBarGroup.Items;
					treeNode2.Nodes.Add(treeNode3);
					foreach (object obj2 in buttonBarGroup.Items)
					{
						ButtonBarItem buttonBarItem = (ButtonBarItem)obj2;
						TreeNode treeNode4 = new TreeNode(global::a.a("ᓄ") + buttonBarItem.b.ToString() + global::a.a("ᓆᒉ") + buttonBarItem.Key, 15, 15);
						treeNode4.Tag = buttonBarItem;
						treeNode3.Nodes.Add(treeNode4);
					}
				}
				TreeNode treeNode5 = new TreeNode(global::a.a("ᒹᓛᓎᓍᓎᓏᓒᓗᓎᓍᒉᒼᓝᓢᓕᓎᓜ"), 17, 17);
				treeNode5.Nodes.Add(this.a(this.a.GroupsStateStyles, global::a.a("ᒰᓛᓘᓞᓙᓜᒼᓝᓊᓝᓎᒼᓝᓢᓕᓎᓜ")));
				treeNode5.Nodes.Add(this.a(this.a.ItemsStateStyles, global::a.a("ᒲᓝᓎᓖᓜᒼᓝᓊᓝᓎᒼᓝᓢᓕᓎᓜ")));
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

		// Token: 0x06000429 RID: 1065 RVA: 0x0001E458 File Offset: 0x0001C658
		private TreeNode a(ButtonBarStateStyles A_1, string A_2)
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

		// Token: 0x0600042A RID: 1066 RVA: 0x0001E51C File Offset: 0x0001C71C
		private TreeNode a(ButtonBarFormatStyle A_1, string A_2)
		{
			return new TreeNode(A_2, 8, 8)
			{
				Tag = A_1
			};
		}

		// Token: 0x0600042B RID: 1067 RVA: 0x0001E53C File Offset: 0x0001C73C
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
			if (type == typeof(ButtonBar) || type == typeof(ButtonBarFormatStyle))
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
				if (type == typeof(ButtonBarItemCollection) || type == typeof(ButtonBarGroupCollection))
				{
					this.c.Enabled = true;
					if (type == typeof(ButtonBarGroupCollection))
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
					if (type == typeof(ButtonBarGroup))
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

		// Token: 0x0600042C RID: 1068 RVA: 0x0001E7C4 File Offset: 0x0001C9C4
		private void a(TreeNode A_1, ButtonBarGroup A_2)
		{
			TreeNode treeNode = new TreeNode(global::a.a("ᒲᓝᓎᓖᓜ"), 14, 14);
			treeNode.Tag = A_2.Items;
			A_1.Nodes.Add(treeNode);
		}

		// Token: 0x0600042D RID: 1069 RVA: 0x0001E800 File Offset: 0x0001CA00
		private void d()
		{
			if (this.ButtonBar != null && this.a.SelectedNode != null)
			{
				if (this.a.SelectedNode.Tag.GetType() == typeof(ButtonBarGroup) || this.a.SelectedNode.Tag.GetType() == typeof(ButtonBarGroupCollection))
				{
					this.a.SelectedNode.Tag.GetType();
					ButtonBarGroup buttonBarGroup = new ButtonBarGroup(global::a.a("ᒷᓎᓠᒉᒰᓛᓘᓞᓙ"));
					ArrayList arrayList = new ArrayList(this.a.Nodes.Count);
					foreach (object obj in this.a.Nodes)
					{
						TreeNode treeNode = (TreeNode)obj;
						arrayList.Add(treeNode.Tag);
					}
					buttonBarGroup.Key = JNSJ.a(typeof(ButtonBarGroup), global::a.a("ᒰᓛᓘᓞᓙ"), 1, arrayList);
					TreeNode treeNode2 = new TreeNode(string.Concat(new object[]
					{
						global::a.a("ᓄ"),
						this.a.Nodes.Count,
						global::a.a("ᓆᒉ"),
						buttonBarGroup.Key
					}), 13, 13);
					treeNode2.Tag = buttonBarGroup;
					buttonBarGroup.a = (ButtonBarGroupCollection)this.a.Tag;
					this.a.Nodes.Add(treeNode2);
					this.a.SelectedNode = treeNode2;
					this.a(treeNode2, buttonBarGroup);
					return;
				}
				this.i();
			}
		}

		// Token: 0x0600042E RID: 1070 RVA: 0x0001E9CC File Offset: 0x0001CBCC
		private void e()
		{
			if (this.a != null && this.a.SelectedNode != null)
			{
				if (this.a.SelectedNode.Tag.GetType() == typeof(ButtonBarGroup))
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
					ButtonBarGroup buttonBarGroup = (ButtonBarGroup)selectedNode.Tag;
					this.a.Nodes.Remove(selectedNode);
					return;
				}
				if (this.a.SelectedNode.Tag.GetType() == typeof(ButtonBarItem))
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
					ButtonBarItem buttonBarItem = (ButtonBarItem)selectedNode2.Tag;
					this.a.Nodes.Remove(selectedNode2);
				}
			}
		}

		// Token: 0x0600042F RID: 1071 RVA: 0x0001EB20 File Offset: 0x0001CD20
		protected override void OnPaint(PaintEventArgs e)
		{
			Point pt = new Point(base.ClientRectangle.Left + 10, base.ClientRectangle.Bottom - 45);
			Point pt2 = new Point(base.ClientRectangle.Right - 10, base.ClientRectangle.Bottom - 45);
			e.Graphics.DrawLine(SystemPens.ControlDark, pt, pt2);
			pt.Offset(0, 1);
			pt2.Offset(0, 1);
			e.Graphics.DrawLine(SystemPens.ControlLightLight, pt, pt2);
		}

		// Token: 0x06000430 RID: 1072 RVA: 0x0001EBB7 File Offset: 0x0001CDB7
		private void a(object A_1, EventArgs A_2)
		{
			this.f();
			base.DialogResult = DialogResult.OK;
			base.Close();
		}

		// Token: 0x06000431 RID: 1073 RVA: 0x0001EBCC File Offset: 0x0001CDCC
		private void f()
		{
			ButtonBarGroup[] array = new ButtonBarGroup[this.a.Nodes.Count];
			this.a.SelectedNode = this.a.FirstNode;
			for (int i = 0; i < this.a.Nodes.Count; i++)
			{
				ButtonBarGroup buttonBarGroup = (ButtonBarGroup)this.a.Nodes[i].Tag;
				TreeNode a_ = this.a.Nodes[i].Nodes[0];
				this.b(a_, buttonBarGroup);
				array[i] = buttonBarGroup;
			}
			ArrayList arrayList = new ArrayList();
			foreach (object obj in this.a.Groups)
			{
				ButtonBarGroup buttonBarGroup2 = (ButtonBarGroup)obj;
				if (buttonBarGroup2.ContainerControl != null)
				{
					arrayList.Add(buttonBarGroup2.ContainerControl);
				}
			}
			int index = 0;
			if (this.a.d != null)
			{
				index = this.a.d.a;
			}
			this.a.Groups.d();
			this.a.Groups.AddRange(array);
			foreach (object obj2 in arrayList)
			{
				ButtonBarContainerControl buttonBarContainerControl = (ButtonBarContainerControl)obj2;
				bool flag = true;
				foreach (ButtonBarGroup buttonBarGroup3 in array)
				{
					if (buttonBarGroup3.ContainerControl != null && buttonBarGroup3.ContainerControl.Equals(buttonBarContainerControl))
					{
						flag = false;
						break;
					}
				}
				if (flag)
				{
					buttonBarContainerControl.Dispose();
				}
			}
			try
			{
				this.a.SelectedGroup = this.a.Groups[index];
			}
			catch
			{
			}
		}

		// Token: 0x06000432 RID: 1074 RVA: 0x0001EDD8 File Offset: 0x0001CFD8
		private void b(TreeNode A_1, ButtonBarGroup A_2)
		{
			if (A_1.Tag.GetType() == typeof(ButtonBarItemCollection))
			{
				ButtonBarItem[] array = new ButtonBarItem[A_1.Nodes.Count];
				for (int i = 0; i < A_1.Nodes.Count; i++)
				{
					ButtonBarItem buttonBarItem = (ButtonBarItem)A_1.Nodes[i].Tag;
					buttonBarItem.a = null;
					array[i] = buttonBarItem;
				}
				A_2.Items.Clear();
				A_2.Items.AddRange(array);
			}
		}

		// Token: 0x06000433 RID: 1075 RVA: 0x0001EE5C File Offset: 0x0001D05C
		private void a(ButtonBarGroup A_1)
		{
			foreach (object obj in A_1.Items)
			{
				ButtonBarItem buttonBarItem = (ButtonBarItem)obj;
				if (buttonBarItem.a == null)
				{
					A_1.Items.Remove(buttonBarItem);
				}
			}
		}

		// Token: 0x06000434 RID: 1076 RVA: 0x0001EEC4 File Offset: 0x0001D0C4
		private void b(object A_1, EventArgs A_2)
		{
			foreach (object obj in this.a.Nodes)
			{
				TreeNode treeNode = (TreeNode)obj;
				ButtonBarGroup buttonBarGroup = (ButtonBarGroup)treeNode.Tag;
				if (buttonBarGroup.a == null)
				{
					this.a.Groups.Remove(buttonBarGroup);
				}
				this.a(buttonBarGroup);
			}
			base.Close();
		}

		// Token: 0x06000435 RID: 1077 RVA: 0x0001EF50 File Offset: 0x0001D150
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

		// Token: 0x06000436 RID: 1078 RVA: 0x0001EFC4 File Offset: 0x0001D1C4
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

		// Token: 0x06000437 RID: 1079 RVA: 0x0001F038 File Offset: 0x0001D238
		private void i()
		{
			if (this.ButtonBar != null && this.a.SelectedNode != null)
			{
				Type type = this.a.SelectedNode.Tag.GetType();
				ButtonBarItem buttonBarItem = new ButtonBarItem(global::a.a("ᒷᓎᓠᒉᒲᓝᓎᓖ"));
				TreeNode treeNode = null;
				if (type == typeof(ButtonBarGroup))
				{
					treeNode = this.a.SelectedNode.Nodes[0];
				}
				if (type == typeof(ButtonBarItemCollection))
				{
					treeNode = this.a.SelectedNode;
				}
				else if (type == typeof(ButtonBarItem))
				{
					treeNode = this.a.SelectedNode.Parent;
				}
				ArrayList arrayList = new ArrayList(treeNode.Nodes.Count);
				foreach (object obj in treeNode.Nodes)
				{
					TreeNode treeNode2 = (TreeNode)obj;
					arrayList.Add(treeNode2.Tag);
				}
				buttonBarItem.a = (ButtonBarItemCollection)treeNode.Tag;
				buttonBarItem.Key = JNSJ.a(typeof(ButtonBarItem), global::a.a("ᒲᓝᓎᓖ"), 1, arrayList);
				TreeNode treeNode3 = new TreeNode(string.Concat(new object[]
				{
					global::a.a("ᓄ"),
					treeNode.Nodes.Count,
					global::a.a("ᓆᒉ"),
					buttonBarItem.Key
				}), 15, 15);
				treeNode3.Tag = buttonBarItem;
				treeNode.Nodes.Add(treeNode3);
				this.a.SelectedNode = treeNode3;
			}
		}

		// Token: 0x06000438 RID: 1080 RVA: 0x0001F1FC File Offset: 0x0001D3FC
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

		// Token: 0x06000439 RID: 1081 RVA: 0x0001F28C File Offset: 0x0001D48C
		private void c(object A_1, EventArgs A_2)
		{
			try
			{
				RegistryKey registryKey = Registry.CurrentUser.CreateSubKey(global::a.a("ᒼᓘᓏᓝᓠᓊᓛᓎᓅᒳᓊᓗᓞᓜᒉᒼᓢᓜᓝᓎᓖᓜᓅᒫᓞᓝᓝᓘᓗᒫᓊᓛᒉᓌᓘᓗᓝᓛᓘᓕ"));
				base.WindowState = (FormWindowState)registryKey.GetValue(global::a.a("ᓀᓒᓗᓍᓘᓠᒉᒼᓝᓊᓝᓎ"), FormWindowState.Normal);
				if (base.WindowState != FormWindowState.Minimized)
				{
					Rectangle empty = Rectangle.Empty;
					empty.Width = (int)registryKey.GetValue(global::a.a("ᓀᓒᓍᓝᓑ"), base.Width);
					empty.Height = (int)registryKey.GetValue(global::a.a("ᒱᓎᓒᓐᓑᓝ"), base.Height);
					empty.Y = (int)registryKey.GetValue(global::a.a("ᒽᓘᓙ"), base.Top);
					empty.X = (int)registryKey.GetValue(global::a.a("ᒵᓎᓏᓝ"), base.Left);
					if (empty.Width > SystemInformation.VirtualScreen.Width)
					{
						empty.Width = SystemInformation.VirtualScreen.Width;
					}
					if (empty.Height > SystemInformation.VirtualScreen.Height)
					{
						empty.Height = SystemInformation.VirtualScreen.Height;
					}
					if (empty.Right > SystemInformation.VirtualScreen.Right)
					{
						empty.X = SystemInformation.VirtualScreen.Right - empty.Width;
					}
					if (empty.X < SystemInformation.VirtualScreen.Left)
					{
						empty.X = SystemInformation.VirtualScreen.Left;
					}
					if (empty.Bottom > SystemInformation.VirtualScreen.Bottom)
					{
						empty.Y = SystemInformation.VirtualScreen.Bottom - empty.Height;
					}
					if (empty.Y < SystemInformation.VirtualScreen.Top)
					{
						empty.Y = SystemInformation.VirtualScreen.Top;
					}
					base.Bounds = empty;
				}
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

		// Token: 0x0600043A RID: 1082 RVA: 0x0001F514 File Offset: 0x0001D714
		private void a(object A_1, CancelEventArgs A_2)
		{
			try
			{
				RegistryKey registryKey = Registry.CurrentUser.CreateSubKey(global::a.a("ᒼᓘᓏᓝᓠᓊᓛᓎᓅᒳᓊᓗᓞᓜᒉᒼᓢᓜᓝᓎᓖᓜᓅᒫᓞᓝᓝᓘᓗᒫᓊᓛᒉᓌᓘᓗᓝᓛᓘᓕ"));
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

		// Token: 0x0600043B RID: 1083 RVA: 0x0001F5D8 File Offset: 0x0001D7D8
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

		// Token: 0x0600043C RID: 1084 RVA: 0x0001F64C File Offset: 0x0001D84C
		private void d(object A_1, EventArgs A_2)
		{
			if (this.c != this.b)
			{
				this.f();
			}
			this.a(this.a.SelectedTab);
		}

		// Token: 0x0600043D RID: 1085 RVA: 0x0001F673 File Offset: 0x0001D873
		private JNSA j()
		{
			return this.a;
		}

		// Token: 0x0600043E RID: 1086 RVA: 0x0001F67C File Offset: 0x0001D87C
		private void a(JNSA A_1)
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
					this.a.ButtonBar = this.a;
					this.a.SelectTab += this.f;
					this.a.SelectedTab.Controls.Add((Control)this.a);
				}
			}
		}

		// Token: 0x0600043F RID: 1087 RVA: 0x0001F72C File Offset: 0x0001D92C
		private void e(object A_1, EventArgs A_2)
		{
			if (this.c == this.b)
			{
				return;
			}
			if (this.a.SelectedValue != null)
			{
				this.f();
			}
			if (this.a.CurrentLayout != (ButtonBarLayout)this.a.SelectedValue)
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
				this.a.CurrentLayout = (ButtonBarLayout)this.a.SelectedValue;
				this.m();
			}
		}

		// Token: 0x06000440 RID: 1088 RVA: 0x0001F7D4 File Offset: 0x0001D9D4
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

		// Token: 0x06000441 RID: 1089 RVA: 0x0001F8A8 File Offset: 0x0001DAA8
		private void a(ArrayList A_1, ButtonBarLayoutCollection A_2, int A_3)
		{
			foreach (object obj in A_2)
			{
				ButtonBarLayout buttonBarLayout = (ButtonBarLayout)obj;
				A_1.Add(new ON(buttonBarLayout, new string(' ', A_3 * 3) + this.a(A_2.IndexOf(buttonBarLayout), buttonBarLayout)));
				this.a(A_1, buttonBarLayout.ChildLayouts, A_3 + 1);
			}
		}

		// Token: 0x06000442 RID: 1090 RVA: 0x0001F930 File Offset: 0x0001DB30
		private string a(int A_1, ButtonBarLayout A_2)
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

		// Token: 0x06000443 RID: 1091 RVA: 0x0001F983 File Offset: 0x0001DB83
		private void l()
		{
			this.a.Visible = true;
			this.m();
		}

		// Token: 0x06000444 RID: 1092 RVA: 0x0001F997 File Offset: 0x0001DB97
		private void m()
		{
			this.c();
			this.a.SelectedNode = this.a.Nodes[0];
		}

		// Token: 0x06000445 RID: 1093 RVA: 0x0001F9BB File Offset: 0x0001DBBB
		private void f(object A_1, EventArgs A_2)
		{
			this.a.SelectedTab = this.a;
		}

		// Token: 0x06000446 RID: 1094 RVA: 0x0001F9CE File Offset: 0x0001DBCE
		private TabPage n()
		{
			return this.c;
		}

		// Token: 0x06000447 RID: 1095 RVA: 0x0001F9D8 File Offset: 0x0001DBD8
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
						this.a(new JNSB());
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

		// Token: 0x06000448 RID: 1096 RVA: 0x0001FA74 File Offset: 0x0001DC74
		private void b(object A_1, TreeViewEventArgs A_2)
		{
			if (A_2.Node.ImageIndex == 18)
			{
				A_2.Node.ImageIndex = 17;
				A_2.Node.SelectedImageIndex = 17;
			}
		}

		// Token: 0x06000449 RID: 1097 RVA: 0x0001FA9F File Offset: 0x0001DC9F
		private void c(object A_1, TreeViewEventArgs A_2)
		{
			if (A_2.Node.ImageIndex == 17)
			{
				A_2.Node.ImageIndex = 18;
				A_2.Node.SelectedImageIndex = 18;
			}
		}

		// Token: 0x04000215 RID: 533
		private const int _Deleted;

		// Token: 0x04000216 RID: 534
		private const int $FD$2C3;

		// Token: 0x04000217 RID: 535
		private const int $FD$2C4;

		// Token: 0x04000218 RID: 536
		private const int $FD$2C5;

		// Token: 0x04000219 RID: 537
		private const int $FD$2C6;

		// Token: 0x0400021A RID: 538
		private const int $FD$2C7;

		// Token: 0x0400021B RID: 539
		private const int $FD$2C8;

		// Token: 0x0400021C RID: 540
		private const int $FD$2C9;

		// Token: 0x0400021D RID: 541
		private const int $FD$2CA;

		// Token: 0x0400021E RID: 542
		private const int $FD$2CB;

		// Token: 0x0400021F RID: 543
		private TabControl a;

		// Token: 0x04000221 RID: 545
		private Label a;

		// Token: 0x04000222 RID: 546
		private Label b;

		// Token: 0x04000223 RID: 547
		private GroupBox a;

		// Token: 0x04000224 RID: 548
		private Label c;

		// Token: 0x04000225 RID: 549
		private PropertyGrid a;

		// Token: 0x04000226 RID: 550
		private TreeView a;

		// Token: 0x04000227 RID: 551
		private Button a;

		// Token: 0x04000228 RID: 552
		private ToolBar a;

		// Token: 0x04000229 RID: 553
		private ToolBarButton a;

		// Token: 0x0400022A RID: 554
		private ToolBarButton b;

		// Token: 0x0400022B RID: 555
		private ToolBarButton c;

		// Token: 0x0400022C RID: 556
		private ToolBarButton d;

		// Token: 0x0400022D RID: 557
		private ToolBarButton e;

		// Token: 0x0400022E RID: 558
		private ToolBarButton f;

		// Token: 0x0400022F RID: 559
		private ImageList a;

		// Token: 0x04000230 RID: 560
		private Label d;

		// Token: 0x04000231 RID: 561
		private ComboBox a;

		// Token: 0x04000232 RID: 562
		private Label e;

		// Token: 0x04000233 RID: 563
		private TabPage a;

		// Token: 0x04000234 RID: 564
		private TabPage b;

		// Token: 0x04000235 RID: 565
		private Button b;

		// Token: 0x04000236 RID: 566
		private ButtonBar a;

		// Token: 0x04000237 RID: 567
		private TreeNode a;

		// Token: 0x04000238 RID: 568
		private JNSA a;

		// Token: 0x04000239 RID: 569
		private TabPage c;
	}
}
