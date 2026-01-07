using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Resources;
using System.Windows.Forms;

namespace Janus.Windows.ButtonBar.Design
{
	// Token: 0x02000004 RID: 4
	internal class JNSB : UserControl, JNSA
	{
		// Token: 0x06000169 RID: 361 RVA: 0x0000F47F File Offset: 0x0000D67F
		internal JNSB()
		{
			this.a();
		}

		// Token: 0x0600016A RID: 362 RVA: 0x0000F48D File Offset: 0x0000D68D
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.a != null)
			{
				this.a.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600016B RID: 363 RVA: 0x0000F4AC File Offset: 0x0000D6AC
		private void a()
		{
			this.a = new Container();
			ResourceManager resourceManager = new ResourceManager(typeof(JNSB));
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
			this.a.DefaultExt = global::a.a("ᓋᓋᓕ");
			this.a.Filter = global::a.a("ᒫᓞᓝᓝᓘᓗᒫᓊᓛᒉᒵᓊᓢᓘᓞᓝᒉᒯᓒᓕᓎᓜᒉᒑᒓᒗᓋᓋᓕᒒᓥᒓᒗᓋᓋᓕᓥᒪᓕᓕᒉᒯᓒᓕᓎᓜᓥᒓᒗᒓ");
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
			this.a.Filter = global::a.a("ᒫᓞᓝᓝᓘᓗᒫᓊᓛᒉᒵᓊᓢᓘᓞᓝᒉᒯᓒᓕᓎᓜᒉᒑᒓᒗᓋᓋᓕᒒᓥᒓᒗᓋᓋᓕᓥᒪᓕᓕᒉᒯᓒᓕᓎᓜᓥᒓᒗᒓ");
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
			this.a.Location = new Point(2, 2);
			this.a.Name = global::a.a("ᓕᓊᓢᓘᓞᓝᒹᓛᓘᓙᓎᓛᓝᓒᓎᓜ");
			this.a.PropertySort = PropertySort.Alphabetical;
			this.a.Size = new Size(233, 287);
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

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x0600016C RID: 364 RVA: 0x0000FE89 File Offset: 0x0000E089
		// (set) Token: 0x0600016D RID: 365 RVA: 0x0000FE91 File Offset: 0x0000E091
		ButtonBar JNSA.ButtonBar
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

		// Token: 0x0600016E RID: 366 RVA: 0x0000FEA9 File Offset: 0x0000E0A9
		bool JNSA.CommitChanges()
		{
			return true;
		}

		// Token: 0x0600016F RID: 367 RVA: 0x0000FEAC File Offset: 0x0000E0AC
		private void b()
		{
			this.a.Nodes.Clear();
			if (this.a.CurrentLayout == null)
			{
				ButtonBarLayout layout = this.a.GetLayout();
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
				ButtonBarLayout a_ = (ButtonBarLayout)obj;
				this.a.Nodes.Add(this.a(a_));
			}
			if (this.a.CurrentLayout != null)
			{
				this.b(this.a.CurrentLayout);
			}
			this.a.Focus();
			this.c();
		}

		// Token: 0x06000170 RID: 368 RVA: 0x0000FFC8 File Offset: 0x0000E1C8
		private TreeNode a(ButtonBarLayout A_1)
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
				ButtonBarLayout a_ = (ButtonBarLayout)obj;
				treeNode.Nodes.Add(this.a(a_));
			}
			treeNode.Expand();
			return treeNode;
		}

		// Token: 0x06000171 RID: 369 RVA: 0x000100D4 File Offset: 0x0000E2D4
		private void a(object A_1, EventArgs A_2)
		{
			if (this.a.SelectedNode != null)
			{
				TreeNode selectedNode = this.a.SelectedNode;
				ButtonBarLayout buttonBarLayout = (ButtonBarLayout)selectedNode.Tag;
				if (buttonBarLayout.a() != null)
				{
					buttonBarLayout.a().Remove(buttonBarLayout);
				}
				this.b();
				this.c();
			}
		}

		// Token: 0x06000172 RID: 370 RVA: 0x00010128 File Offset: 0x0000E328
		private void b(object A_1, EventArgs A_2)
		{
			JNSP jnsp = new JNSP();
			jnsp.a(global::a.a(""));
			if (jnsp.ShowDialog() == DialogResult.OK)
			{
				ButtonBarLayout layout = this.a.GetLayout();
				this.a.Layouts.Add(layout);
				try
				{
					layout.Key = jnsp.a();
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
			jnsp.Dispose();
		}

		// Token: 0x06000173 RID: 371 RVA: 0x000101F8 File Offset: 0x0000E3F8
		private void a(object A_1, KeyEventArgs A_2)
		{
			if (A_2.KeyCode == Keys.Delete)
			{
				this.a(null, EventArgs.Empty);
			}
		}

		// Token: 0x06000174 RID: 372 RVA: 0x00010210 File Offset: 0x0000E410
		private void c(object A_1, EventArgs A_2)
		{
			try
			{
				TreeNode selectedNode = this.a.SelectedNode;
				if (selectedNode != null)
				{
					ButtonBarLayout buttonBarLayout = (ButtonBarLayout)selectedNode.Tag;
					if (buttonBarLayout == this.a.CurrentLayout)
					{
						buttonBarLayout.Update();
					}
					ButtonBarLayout buttonBarLayout2 = buttonBarLayout.CloneLayout(true);
					buttonBarLayout2.Key = global::a.a("ᒬᓘᓙᓢᒸᓏ") + buttonBarLayout.Key;
					if (buttonBarLayout.a().Contains(buttonBarLayout2.Key))
					{
						int num = 1;
						while (buttonBarLayout.a().Contains(buttonBarLayout2.Key + num))
						{
							num++;
						}
						buttonBarLayout2.Key += num;
					}
					buttonBarLayout.a().Add(buttonBarLayout2);
					this.a.CurrentLayout = buttonBarLayout2;
					this.b();
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.ToString());
			}
		}

		// Token: 0x06000175 RID: 373 RVA: 0x00010304 File Offset: 0x0000E504
		private void d(object A_1, EventArgs A_2)
		{
			try
			{
				TreeNode selectedNode = this.a.SelectedNode;
				if (selectedNode != null)
				{
					ButtonBarLayout buttonBarLayout = (ButtonBarLayout)selectedNode.Tag;
					if (buttonBarLayout.a() == null)
					{
						this.a(EventArgs.Empty);
					}
					else
					{
						if (this.a.CurrentLayout == null)
						{
							if (MessageBox.Show(global::a.a("ᓂᓘᓞᒉᓊᓛᓎᒉᓊᓋᓘᓞᓝᒉᓝᓘᒉᓜᓎᓕᓎᓌᓝᒉᓊᒉᓕᓊᓢᓘᓞᓝᒉᓝᓑᓊᓝᒉᓠᓒᓕᓕᒉᓘᓟᓎᓛᓠᓛᓒᓝᓎᒉᓊᓕᓕᒉᓝᓑᓎᒉᓜᓎᓝᓝᓒᓗᓐᓜᒉᓝᓑᓊᓝᒉᓢᓘᓞᒉᓖᓊᓢᒉᓑᓊᓟᓎᒉᓜᓎᓝᒉᓒᓗᒉᓝᓑᓎᒉᓌᓘᓗᓝᓛᓘᓕᒗᑳᑶᒽᓘᒉᓜᓊᓟᓎᒉᓝᓑᓎᒉᓌᓞᓛᓛᓎᓗᓝᒉᓕᓊᓢᓘᓞᓝᒉᓒᓗᒉᓝᓑᓎᒉᒵᓊᓢᓘᓞᓝᓜᒉᒬᓘᓕᓕᓎᓌᓝᓒᓘᓗᒉᓘᓏᒉᓝᓑᓎᒉᓌᓘᓗᓝᓛᓘᓕᒕᒉᓌᓊᓗᓌᓎᓕᒉᓝᓑᓒᓜᒉᓘᓙᓎᓛᓊᓝᓒᓘᓗᒉᓊᓗᓍᒉᓌᓕᓒᓌᓔᒉᓒᓗᒉᓝᓑᓎᒉᒐᒼᓊᓟᓎᒉᒬᓞᓛᓛᓎᓗᓝᒉᒵᓊᓢᓘᓞᓝᒐᒉᓋᓞᓝᓝᓘᓗᒗᑳᑶᒭᓘᒉᓢᓘᓞᒉᓠᓊᓗᓝᒉᓝᓘᒉᓌᓘᓗᓝᓒᓗᓞᓎᒨ"), global::a.a("ᒫᓞᓝᓝᓘᓗᒫᓊᓛᒉᒬᓘᓗᓝᓛᓘᓕ"), MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation) == DialogResult.Cancel)
							{
								return;
							}
						}
						else
						{
							this.a.CurrentLayout.Update();
						}
						this.a.CurrentLayout = buttonBarLayout;
						this.a(EventArgs.Empty);
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.ToString());
			}
		}

		// Token: 0x06000176 RID: 374 RVA: 0x000103B8 File Offset: 0x0000E5B8
		private void e(object A_1, EventArgs A_2)
		{
			if (this.f.Enabled)
			{
				this.d(this.f, EventArgs.Empty);
			}
		}

		// Token: 0x06000177 RID: 375 RVA: 0x000103D8 File Offset: 0x0000E5D8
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

		// Token: 0x06000178 RID: 376 RVA: 0x0001045C File Offset: 0x0000E65C
		private void f(object A_1, EventArgs A_2)
		{
			ButtonBarLayout buttonBarLayout = new ButtonBarLayout();
			int num = 1;
			while (this.a.Layouts.Contains(global::a.a("ᒵᓊᓢᓘᓞᓝ") + num))
			{
				num++;
			}
			buttonBarLayout.Key = global::a.a("ᒵᓊᓢᓘᓞᓝ") + num;
			this.a.Layouts.Add(buttonBarLayout);
			this.b();
			this.b(buttonBarLayout);
		}

		// Token: 0x1400000E RID: 14
		// (add) Token: 0x06000179 RID: 377 RVA: 0x000104D7 File Offset: 0x0000E6D7
		// (remove) Token: 0x0600017A RID: 378 RVA: 0x000104EA File Offset: 0x0000E6EA
		event EventHandler JNSA.SelectTab
		{
			add
			{
				base.Events.AddHandler(JNSB.a, value);
			}
			remove
			{
				base.Events.RemoveHandler(JNSB.a, value);
			}
		}

		// Token: 0x0600017B RID: 379 RVA: 0x00010500 File Offset: 0x0000E700
		private void a(EventArgs A_1)
		{
			EventHandler eventHandler = base.Events[JNSB.a] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, A_1);
			}
		}

		// Token: 0x0600017C RID: 380 RVA: 0x00010530 File Offset: 0x0000E730
		private void a(object A_1, TreeViewEventArgs A_2)
		{
			if (this.a.SelectedNode == null || ((ButtonBarLayout)this.a.SelectedNode.Tag).a() == null)
			{
				this.a.SelectedObject = null;
			}
			else
			{
				this.a.SelectedObject = this.a.SelectedNode.Tag;
			}
			this.c();
		}

		// Token: 0x0600017D RID: 381 RVA: 0x00010598 File Offset: 0x0000E798
		private void c()
		{
			bool flag = this.a.SelectedNode != null;
			this.d.Enabled = flag;
			this.f.Enabled = flag;
			this.b.Enabled = (flag && ((ButtonBarLayout)this.a.SelectedNode.Tag).a() != null);
			this.a.Enabled = flag;
		}

		// Token: 0x0600017E RID: 382 RVA: 0x0001060C File Offset: 0x0000E80C
		private void g(object A_1, EventArgs A_2)
		{
			if (this.a.SelectedNode != null)
			{
				ButtonBarLayout buttonBarLayout = (ButtonBarLayout)this.a.SelectedNode.Tag;
				ButtonBarLayout buttonBarLayout2 = new ButtonBarLayout();
				int num = 1;
				while (buttonBarLayout.ChildLayouts.Contains(global::a.a("ᒵᓊᓢᓘᓞᓝ") + num))
				{
					num++;
				}
				buttonBarLayout2.Key = global::a.a("ᒵᓊᓢᓘᓞᓝ") + num;
				buttonBarLayout.ChildLayouts.Add(buttonBarLayout2);
				this.b();
				this.b(buttonBarLayout2);
			}
		}

		// Token: 0x0600017F RID: 383 RVA: 0x000106A0 File Offset: 0x0000E8A0
		private void b(ButtonBarLayout A_1)
		{
			this.a.SelectedNode = this.a(this.a.Nodes, A_1);
		}

		// Token: 0x06000180 RID: 384 RVA: 0x000106C0 File Offset: 0x0000E8C0
		private TreeNode a(TreeNodeCollection A_1, ButtonBarLayout A_2)
		{
			foreach (object obj in A_1)
			{
				TreeNode treeNode = (TreeNode)obj;
				if ((ButtonBarLayout)treeNode.Tag == A_2)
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

		// Token: 0x04000083 RID: 131
		private ImageList a;

		// Token: 0x04000084 RID: 132
		private SaveFileDialog a;

		// Token: 0x04000085 RID: 133
		private ToolBar a;

		// Token: 0x04000086 RID: 134
		private ToolBarButton a;

		// Token: 0x04000087 RID: 135
		private ToolBarButton b;

		// Token: 0x04000088 RID: 136
		private OpenFileDialog a;

		// Token: 0x04000089 RID: 137
		private TreeView a;

		// Token: 0x0400008A RID: 138
		private Splitter a;

		// Token: 0x0400008B RID: 139
		private Panel a;

		// Token: 0x0400008C RID: 140
		private Button a;

		// Token: 0x0400008D RID: 141
		private PropertyGrid a;

		// Token: 0x0400008E RID: 142
		private Button b;

		// Token: 0x0400008F RID: 143
		private Button c;

		// Token: 0x04000090 RID: 144
		private Button d;

		// Token: 0x04000091 RID: 145
		private Button e;

		// Token: 0x04000092 RID: 146
		private Button f;

		// Token: 0x04000093 RID: 147
		private IContainer a;

		// Token: 0x04000094 RID: 148
		private ButtonBar a;

		// Token: 0x04000095 RID: 149
		private static object a = new object();
	}
}
