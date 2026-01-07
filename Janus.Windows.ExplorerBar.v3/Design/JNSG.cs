using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Resources;
using System.Windows.Forms;

namespace Janus.Windows.ExplorerBar.Design
{
	// Token: 0x0200004D RID: 77
	internal class JNSG : UserControl, JNSF
	{
		// Token: 0x06000535 RID: 1333 RVA: 0x0001FD4A File Offset: 0x0001DF4A
		internal JNSG()
		{
			this.a();
		}

		// Token: 0x06000536 RID: 1334 RVA: 0x0001FD58 File Offset: 0x0001DF58
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.a != null)
			{
				this.a.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000537 RID: 1335 RVA: 0x0001FD78 File Offset: 0x0001DF78
		private void a()
		{
			this.a = new Container();
			ResourceManager resourceManager = new ResourceManager(typeof(JNSG));
			this.a = new ImageList(this.a);
			this.a = new SaveFileDialog();
			this.a = new ToolBar();
			this.a = new ToolBarButton();
			this.b = new ToolBarButton();
			this.a = new OpenFileDialog();
			this.a = new TreeView();
			this.a = new Splitter();
			this.a = new Panel();
			this.a = new Button();
			this.a = new PropertyGrid();
			this.b = new Button();
			this.c = new Button();
			this.d = new Button();
			this.e = new Button();
			this.f = new Button();
			this.a.SuspendLayout();
			base.SuspendLayout();
			this.a.ColorDepth = ColorDepth.Depth8Bit;
			this.a.ImageSize = new Size(16, 16);
			this.a.ImageStream = (ImageListStreamer)resourceManager.GetObject(global::a.a("ᓒᓌᓘᓗᓜᒗᒲᓖᓊᓐᓎᒼᓝᓛᓎᓊᓖ"));
			this.a.TransparentColor = Color.Transparent;
			this.a.CreatePrompt = true;
			this.a.DefaultExt = global::a.a("ᓎᓋᓕ");
			this.a.Filter = global::a.a("ᒮᓡᓙᓕᓘᓛᓎᓛᒫᓊᓛᒉᒵᓊᓢᓘᓞᓝᒉᒯᓒᓕᓎᓜᒉᒑᒓᒗᓎᓋᓕᒒᓥᒓᒗᓎᓋᓕᓥᒪᓕᓕᒉᒯᓒᓕᓎᓜᓥᒓᒗᒓ");
			this.a.Title = global::a.a("ᒼᓊᓟᓎᒉᒪᓜ");
			this.a.Appearance = ToolBarAppearance.Flat;
			this.a.Buttons.AddRange(new ToolBarButton[]
			{
				this.a,
				this.b
			});
			this.a.Divider = false;
			this.a.DropDownArrows = true;
			this.a.ImageList = this.a;
			this.a.Location = new Point(2, 2);
			this.a.Name = global::a.a("ᓝᓋᒵᓊᓢᓘᓞᓝᓜ");
			this.a.ShowToolTips = true;
			this.a.Size = new Size(645, 23);
			this.a.TabIndex = 13;
			this.a.TextAlign = ToolBarTextAlign.Right;
			this.a.Wrappable = false;
			this.a.ButtonClick += this.a;
			this.a.ImageIndex = 0;
			this.a.Text = global::a.a("ᒵᓘᓊᓍᒉᒵᓊᓢᓘᓞᓝᒉᒯᓒᓕᓎᒗᒗᒗ");
			this.b.ImageIndex = 1;
			this.b.Text = global::a.a("ᒼᓊᓟᓎᒉᒵᓊᓢᓘᓞᓝᒉᒯᓒᓕᓎᒉᒪᓜᒗᒗᒗ");
			this.a.AddExtension = false;
			this.a.Filter = global::a.a("ᒮᓡᓙᓕᓘᓛᓎᓛᒫᓊᓛᒉᒵᓊᓢᓘᓞᓝᒉᒯᓒᓕᓎᓜᒉᒑᒓᒗᓎᓋᓕᒒᓥᒓᒗᓎᓋᓕᓥᒪᓕᓕᒉᒯᓒᓕᓎᓜᓥᒓᒗᒓ");
			this.a.BorderStyle = BorderStyle.None;
			this.a.Dock = DockStyle.Left;
			this.a.FullRowSelect = true;
			this.a.HideSelection = false;
			this.a.ImageList = this.a;
			this.a.Location = new Point(2, 25);
			this.a.Name = global::a.a("ᓕᓊᓢᓘᓞᓝᒽᓛᓎᓎ");
			this.a.Size = new Size(272, 290);
			this.a.TabIndex = 14;
			this.a.DoubleClick += this.e;
			this.a.AfterSelect += this.a;
			this.a.Location = new Point(274, 25);
			this.a.Name = global::a.a("ᓜᓙᓕᓒᓝᓝᓎᓛᒚ");
			this.a.Size = new Size(4, 290);
			this.a.TabIndex = 23;
			this.a.TabStop = false;
			this.a.Controls.AddRange(new Control[]
			{
				this.a,
				this.a,
				this.b,
				this.c,
				this.d,
				this.e,
				this.f
			});
			this.a.Dock = DockStyle.Fill;
			this.a.Location = new Point(278, 25);
			this.a.Name = global::a.a("ᓙᓊᓗᓎᓕᒚ");
			this.a.Size = new Size(369, 290);
			this.a.TabIndex = 24;
			this.a.Anchor = (AnchorStyles.Top | AnchorStyles.Right);
			this.a.FlatStyle = FlatStyle.Flat;
			this.a.Location = new Point(240, 60);
			this.a.Name = global::a.a("ᓋᓝᓗᒪᓍᓍᒬᓑᓒᓕᓍ");
			this.a.Size = new Size(124, 24);
			this.a.TabIndex = 29;
			this.a.Text = global::a.a("ᒪᓍᓍᒉᒬᓑᓒᓕᓍᒉᒵᓊᓢᓘᓞᓝ");
			this.a.TextAlign = ContentAlignment.MiddleLeft;
			this.a.Click += this.g;
			this.a.Anchor = (AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);
			this.a.CommandsVisibleIfAvailable = true;
			this.a.HelpVisible = false;
			this.a.LargeButtons = false;
			this.a.LineColor = SystemColors.ControlLight;
			this.a.Name = global::a.a("ᓕᓊᓢᓘᓞᓝᒹᓛᓘᓙᓎᓛᓝᓒᓎᓜ");
			this.a.PropertySort = PropertySort.Alphabetical;
			this.a.Size = new Size(233, 290);
			this.a.TabIndex = 28;
			this.a.Text = global::a.a("ᓙᓛᓘᓙᓎᓛᓝᓢᒰᓛᓒᓍᒚ");
			this.a.ToolbarVisible = false;
			this.a.ViewBackColor = SystemColors.Window;
			this.a.ViewForeColor = SystemColors.WindowText;
			this.b.Anchor = (AnchorStyles.Top | AnchorStyles.Right);
			this.b.FlatStyle = FlatStyle.Flat;
			this.b.Location = new Point(240, 112);
			this.b.Name = global::a.a("ᓍᓎᓕᓎᓝᓎᒵᓊᓢᓘᓞᓝ");
			this.b.Size = new Size(124, 24);
			this.b.TabIndex = 26;
			this.b.Text = global::a.a("ᒭᓎᓕᓎᓝᓎ");
			this.b.TextAlign = ContentAlignment.MiddleLeft;
			this.b.Click += this.a;
			this.c.Anchor = (AnchorStyles.Top | AnchorStyles.Right);
			this.c.Enabled = false;
			this.c.FlatStyle = FlatStyle.Flat;
			this.c.Location = new Point(240, 8);
			this.c.Name = global::a.a("ᓜᓊᓟᓎᒬᓞᓛᓛᓎᓗᓝᒵᓊᓢᓘᓞᓝ");
			this.c.Size = new Size(124, 24);
			this.c.TabIndex = 25;
			this.c.Text = global::a.a("ᒼᓊᓟᓎᒉᒬᓞᓛᓛᓎᓗᓝᒉᒵᓊᓢᓘᓞᓝ");
			this.c.TextAlign = ContentAlignment.MiddleLeft;
			this.c.Click += this.b;
			this.d.Anchor = (AnchorStyles.Top | AnchorStyles.Right);
			this.d.FlatStyle = FlatStyle.Flat;
			this.d.Location = new Point(240, 86);
			this.d.Name = global::a.a("ᓌᓘᓙᓢᒵᓊᓢᓘᓞᓝ");
			this.d.Size = new Size(124, 24);
			this.d.TabIndex = 24;
			this.d.Text = global::a.a("ᒬᓘᓙᓢᒉᒵᓊᓢᓘᓞᓝᒗᒗᒗ");
			this.d.TextAlign = ContentAlignment.MiddleLeft;
			this.d.Click += this.c;
			this.e.Anchor = (AnchorStyles.Top | AnchorStyles.Right);
			this.e.FlatStyle = FlatStyle.Flat;
			this.e.Location = new Point(240, 34);
			this.e.Name = global::a.a("ᓗᓎᓠᒵᓊᓢᓘᓞᓝ");
			this.e.Size = new Size(124, 24);
			this.e.TabIndex = 23;
			this.e.Text = global::a.a("ᒷᓎᓠᒉᒵᓊᓢᓘᓞᓝ");
			this.e.TextAlign = ContentAlignment.MiddleLeft;
			this.e.Click += this.f;
			this.f.Anchor = (AnchorStyles.Top | AnchorStyles.Right);
			this.f.FlatStyle = FlatStyle.Flat;
			this.f.Location = new Point(240, 138);
			this.f.Name = global::a.a("ᓋᓝᓗᒶᓘᓍᓒᓏᓢ");
			this.f.Size = new Size(124, 24);
			this.f.TabIndex = 27;
			this.f.Text = global::a.a("ᒶᓘᓍᓒᓏᓢᒗᒗᒗ");
			this.f.TextAlign = ContentAlignment.MiddleLeft;
			this.f.Click += this.d;
			base.Controls.AddRange(new Control[]
			{
				this.a,
				this.a,
				this.a,
				this.a
			});
			base.DockPadding.All = 2;
			this.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			base.Name = global::a.a("ᒵᓊᓢᓘᓞᓝᒽᓛᓎᓎᒹᓊᓐᓎ");
			base.Size = new Size(649, 317);
			this.a.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x06000538 RID: 1336 RVA: 0x00020743 File Offset: 0x0001E943
		// (set) Token: 0x06000539 RID: 1337 RVA: 0x0002074B File Offset: 0x0001E94B
		ExplorerBar JNSF.ExplorerBar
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
					this.b();
				}
			}
		}

		// Token: 0x0600053A RID: 1338 RVA: 0x00020763 File Offset: 0x0001E963
		bool JNSF.CommitChanges()
		{
			return true;
		}

		// Token: 0x0600053B RID: 1339 RVA: 0x00020768 File Offset: 0x0001E968
		private void b()
		{
			this.a.Nodes.Clear();
			if (this.a.CurrentLayout == null)
			{
				ExplorerBarLayout layout = this.a.GetLayout();
				TreeNode treeNode = this.a(layout);
				treeNode.ImageIndex = 3;
				treeNode.SelectedImageIndex = 3;
				this.a.Nodes.Add(treeNode);
				this.c.Enabled = true;
				this.a.SelectedNode = treeNode;
			}
			else
			{
				this.c.Enabled = false;
			}
			foreach (object obj in this.a.Layouts)
			{
				ExplorerBarLayout a_ = (ExplorerBarLayout)obj;
				this.a.Nodes.Add(this.a(a_));
			}
			if (this.a.CurrentLayout != null)
			{
				this.b(this.a.CurrentLayout);
			}
			this.a.Focus();
			this.c();
		}

		// Token: 0x0600053C RID: 1340 RVA: 0x00020884 File Offset: 0x0001EA84
		private TreeNode a(ExplorerBarLayout A_1)
		{
			string text = global::a.a("");
			if (A_1.a() == null)
			{
				text = global::a.a("ᒭᓛᓊᓏᓝ");
			}
			else
			{
				text = string.Concat(new object[]
				{
					global::a.a("ᓄ"),
					A_1.a().IndexOf(A_1),
					global::a.a("ᓆᒉᒖᒉᒐ"),
					A_1.Key,
					global::a.a("ᒐ")
				});
			}
			TreeNode treeNode = new TreeNode(text, 2, 2);
			if (A_1.a)
			{
				treeNode.SelectedImageIndex = 3;
				treeNode.ImageIndex = 3;
			}
			treeNode.Tag = A_1;
			foreach (object obj in A_1.ChildLayouts)
			{
				ExplorerBarLayout a_ = (ExplorerBarLayout)obj;
				treeNode.Nodes.Add(this.a(a_));
			}
			treeNode.Expand();
			return treeNode;
		}

		// Token: 0x0600053D RID: 1341 RVA: 0x00020990 File Offset: 0x0001EB90
		private void a(object A_1, EventArgs A_2)
		{
			if (this.a.SelectedNode != null)
			{
				TreeNode selectedNode = this.a.SelectedNode;
				ExplorerBarLayout explorerBarLayout = (ExplorerBarLayout)selectedNode.Tag;
				if (explorerBarLayout.a() != null)
				{
					explorerBarLayout.a().Remove(explorerBarLayout);
				}
				this.b();
				this.c();
			}
		}

		// Token: 0x0600053E RID: 1342 RVA: 0x000209E4 File Offset: 0x0001EBE4
		private void b(object A_1, EventArgs A_2)
		{
			JNSI jnsi = new JNSI();
			jnsi.a(global::a.a(""));
			if (jnsi.ShowDialog() == DialogResult.OK)
			{
				ExplorerBarLayout layout = this.a.GetLayout();
				this.a.Layouts.Add(layout);
				try
				{
					layout.Key = jnsi.a();
				}
				catch
				{
					int num = 1;
					while (this.a.Layouts.Contains(global::a.a("ᒵᓊᓢᓘᓞᓝ") + num))
					{
						num++;
					}
					layout.Key = global::a.a("ᒵᓊᓢᓘᓞᓝ") + num;
				}
				this.a.CurrentLayout = layout;
				this.b();
			}
			jnsi.Dispose();
		}

		// Token: 0x0600053F RID: 1343 RVA: 0x00020AB4 File Offset: 0x0001ECB4
		private void a(object A_1, KeyEventArgs A_2)
		{
			if (A_2.KeyCode == Keys.Delete)
			{
				this.a(null, EventArgs.Empty);
			}
		}

		// Token: 0x06000540 RID: 1344 RVA: 0x00020ACC File Offset: 0x0001ECCC
		private void c(object A_1, EventArgs A_2)
		{
			try
			{
				TreeNode selectedNode = this.a.SelectedNode;
				if (selectedNode != null)
				{
					ExplorerBarLayout explorerBarLayout = (ExplorerBarLayout)selectedNode.Tag;
					if (explorerBarLayout == this.a.CurrentLayout)
					{
						explorerBarLayout.Update();
					}
					ExplorerBarLayout explorerBarLayout2 = explorerBarLayout.CloneLayout(true);
					explorerBarLayout2.Key = global::a.a("ᒬᓘᓙᓢᒸᓏ") + explorerBarLayout.Key;
					if (explorerBarLayout.a().Contains(explorerBarLayout2.Key))
					{
						int num = 1;
						while (explorerBarLayout.a().Contains(explorerBarLayout2.Key + num))
						{
							num++;
						}
						explorerBarLayout2.Key += num;
					}
					explorerBarLayout.a().Add(explorerBarLayout2);
					this.a.CurrentLayout = explorerBarLayout2;
					this.b();
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.ToString());
			}
		}

		// Token: 0x06000541 RID: 1345 RVA: 0x00020BC0 File Offset: 0x0001EDC0
		private void d(object A_1, EventArgs A_2)
		{
			try
			{
				TreeNode selectedNode = this.a.SelectedNode;
				if (selectedNode != null)
				{
					ExplorerBarLayout explorerBarLayout = (ExplorerBarLayout)selectedNode.Tag;
					if (explorerBarLayout.a() == null)
					{
						this.a(EventArgs.Empty);
					}
					else
					{
						if (this.a.CurrentLayout == null)
						{
							if (MessageBox.Show(global::a.a("ᓂᓘᓞᒉᓊᓛᓎᒉᓊᓋᓘᓞᓝᒉᓝᓘᒉᓜᓎᓕᓎᓌᓝᒉᓊᒉᓕᓊᓢᓘᓞᓝᒉᓝᓑᓊᓝᒉᓠᓒᓕᓕᒉᓘᓟᓎᓛᓠᓛᓒᓝᓎᒉᓊᓕᓕᒉᓝᓑᓎᒉᓜᓎᓝᓝᓒᓗᓐᓜᒉᓝᓑᓊᓝᒉᓢᓘᓞᒉᓖᓊᓢᒉᓑᓊᓟᓎᒉᓜᓎᓝᒉᓒᓗᒉᓝᓑᓎᒉᓌᓘᓗᓝᓛᓘᓕᒗᑳᑶᒽᓘᒉᓜᓊᓟᓎᒉᓝᓑᓎᒉᓌᓞᓛᓛᓎᓗᓝᒉᓕᓊᓢᓘᓞᓝᒉᓒᓗᒉᓝᓑᓎᒉᒵᓊᓢᓘᓞᓝᓜᒉᒬᓘᓕᓕᓎᓌᓝᓒᓘᓗᒉᓘᓏᒉᓝᓑᓎᒉᓌᓘᓗᓝᓛᓘᓕᒕᒉᓌᓊᓗᓌᓎᓕᒉᓝᓑᓒᓜᒉᓘᓙᓎᓛᓊᓝᓒᓘᓗᒉᓊᓗᓍᒉᓌᓕᓒᓌᓔᒉᓒᓗᒉᓝᓑᓎᒉᒐᒼᓊᓟᓎᒉᒬᓞᓛᓛᓎᓗᓝᒉᒵᓊᓢᓘᓞᓝᒐᒉᓋᓞᓝᓝᓘᓗᒗᑳᑶᒭᓘᒉᓢᓘᓞᒉᓠᓊᓗᓝᒉᓝᓘᒉᓌᓘᓗᓝᓒᓗᓞᓎᒨ"), global::a.a("ᒮᓡᓙᓕᓘᓛᓎᓛᒫᓊᓛᒉᒬᓘᓗᓝᓛᓘᓕ"), MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation) == DialogResult.Cancel)
							{
								return;
							}
						}
						else
						{
							this.a.CurrentLayout.Update();
						}
						this.a.CurrentLayout = explorerBarLayout;
						this.a(EventArgs.Empty);
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.ToString());
			}
		}

		// Token: 0x06000542 RID: 1346 RVA: 0x00020C74 File Offset: 0x0001EE74
		private void e(object A_1, EventArgs A_2)
		{
			if (this.f.Enabled)
			{
				this.d(this.f, EventArgs.Empty);
			}
		}

		// Token: 0x06000543 RID: 1347 RVA: 0x00020C94 File Offset: 0x0001EE94
		private void a(object A_1, ToolBarButtonClickEventArgs A_2)
		{
			if (A_2.Button == this.a)
			{
				if (this.a.ShowDialog(this) == DialogResult.OK)
				{
					Stream stream = this.a.OpenFile();
					this.a.LoadLayoutFile(stream);
					this.b();
					return;
				}
			}
			else if (A_2.Button == this.b && this.a.ShowDialog(this) == DialogResult.OK)
			{
				Stream stream2 = this.a.OpenFile();
				this.a.SaveLayoutFile(stream2);
				stream2.Close();
			}
		}

		// Token: 0x06000544 RID: 1348 RVA: 0x00020D18 File Offset: 0x0001EF18
		private void f(object A_1, EventArgs A_2)
		{
			ExplorerBarLayout explorerBarLayout = new ExplorerBarLayout();
			int num = 1;
			while (this.a.Layouts.Contains(global::a.a("ᒵᓊᓢᓘᓞᓝ") + num))
			{
				num++;
			}
			explorerBarLayout.Key = global::a.a("ᒵᓊᓢᓘᓞᓝ") + num;
			this.a.Layouts.Add(explorerBarLayout);
			this.b();
			this.b(explorerBarLayout);
		}

		// Token: 0x1400000F RID: 15
		// (add) Token: 0x06000545 RID: 1349 RVA: 0x00020D93 File Offset: 0x0001EF93
		// (remove) Token: 0x06000546 RID: 1350 RVA: 0x00020DA6 File Offset: 0x0001EFA6
		event EventHandler JNSF.SelectTab
		{
			add
			{
				base.Events.AddHandler(JNSG.a, value);
			}
			remove
			{
				base.Events.RemoveHandler(JNSG.a, value);
			}
		}

		// Token: 0x06000547 RID: 1351 RVA: 0x00020DBC File Offset: 0x0001EFBC
		private void a(EventArgs A_1)
		{
			EventHandler eventHandler = base.Events[JNSG.a] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, A_1);
			}
		}

		// Token: 0x06000548 RID: 1352 RVA: 0x00020DEC File Offset: 0x0001EFEC
		private void a(object A_1, TreeViewEventArgs A_2)
		{
			if (this.a.SelectedNode == null || ((ExplorerBarLayout)this.a.SelectedNode.Tag).a() == null)
			{
				this.a.SelectedObject = null;
			}
			else
			{
				this.a.SelectedObject = this.a.SelectedNode.Tag;
			}
			this.c();
		}

		// Token: 0x06000549 RID: 1353 RVA: 0x00020E54 File Offset: 0x0001F054
		private void c()
		{
			bool flag = this.a.SelectedNode != null;
			this.d.Enabled = flag;
			this.f.Enabled = flag;
			this.b.Enabled = (flag && ((ExplorerBarLayout)this.a.SelectedNode.Tag).a() != null);
			this.a.Enabled = flag;
		}

		// Token: 0x0600054A RID: 1354 RVA: 0x00020EC8 File Offset: 0x0001F0C8
		private void g(object A_1, EventArgs A_2)
		{
			if (this.a.SelectedNode != null)
			{
				ExplorerBarLayout explorerBarLayout = (ExplorerBarLayout)this.a.SelectedNode.Tag;
				ExplorerBarLayout explorerBarLayout2 = new ExplorerBarLayout();
				int num = 1;
				while (explorerBarLayout.ChildLayouts.Contains(global::a.a("ᒵᓊᓢᓘᓞᓝ") + num))
				{
					num++;
				}
				explorerBarLayout2.Key = global::a.a("ᒵᓊᓢᓘᓞᓝ") + num;
				explorerBarLayout.ChildLayouts.Add(explorerBarLayout2);
				this.b();
				this.b(explorerBarLayout2);
			}
		}

		// Token: 0x0600054B RID: 1355 RVA: 0x00020F5C File Offset: 0x0001F15C
		private void b(ExplorerBarLayout A_1)
		{
			this.a.SelectedNode = this.a(this.a.Nodes, A_1);
		}

		// Token: 0x0600054C RID: 1356 RVA: 0x00020F7C File Offset: 0x0001F17C
		private TreeNode a(TreeNodeCollection A_1, ExplorerBarLayout A_2)
		{
			foreach (object obj in A_1)
			{
				TreeNode treeNode = (TreeNode)obj;
				if ((ExplorerBarLayout)treeNode.Tag == A_2)
				{
					return treeNode;
				}
				TreeNode treeNode2 = this.a(treeNode.Nodes, A_2);
				if (treeNode2 != null)
				{
					return treeNode2;
				}
			}
			return null;
		}

		// Token: 0x040002A1 RID: 673
		private ImageList a;

		// Token: 0x040002A2 RID: 674
		private SaveFileDialog a;

		// Token: 0x040002A3 RID: 675
		private ToolBar a;

		// Token: 0x040002A4 RID: 676
		private ToolBarButton a;

		// Token: 0x040002A5 RID: 677
		private ToolBarButton b;

		// Token: 0x040002A6 RID: 678
		private OpenFileDialog a;

		// Token: 0x040002A7 RID: 679
		private TreeView a;

		// Token: 0x040002A8 RID: 680
		private Splitter a;

		// Token: 0x040002A9 RID: 681
		private Panel a;

		// Token: 0x040002AA RID: 682
		private Button a;

		// Token: 0x040002AB RID: 683
		private PropertyGrid a;

		// Token: 0x040002AC RID: 684
		private Button b;

		// Token: 0x040002AD RID: 685
		private Button c;

		// Token: 0x040002AE RID: 686
		private Button d;

		// Token: 0x040002AF RID: 687
		private Button e;

		// Token: 0x040002B0 RID: 688
		private Button f;

		// Token: 0x040002B1 RID: 689
		private IContainer a;

		// Token: 0x040002B2 RID: 690
		private ExplorerBar a;

		// Token: 0x040002B3 RID: 691
		private static object a = new object();
	}
}
