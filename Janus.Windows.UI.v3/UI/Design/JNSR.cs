using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Resources;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Janus.Windows.UI.CommandBars;
using Janus.Windows.UI.Dock;
using Janus.Windows.UI.Tab;

namespace Janus.Windows.UI.Design
{
	// Token: 0x020000A2 RID: 162
	internal class JNSR : UserControl, JNSQ
	{
		// Token: 0x060011DB RID: 4571 RVA: 0x0006B24B File Offset: 0x0006944B
		internal JNSR()
		{
			this.a();
		}

		// Token: 0x060011DC RID: 4572 RVA: 0x0006B259 File Offset: 0x00069459
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.a != null)
			{
				this.a.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060011DD RID: 4573 RVA: 0x0006B278 File Offset: 0x00069478
		private void a()
		{
			this.a = new Container();
			ResourceManager resourceManager = new ResourceManager(typeof(JNSR));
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
			this.a.DefaultExt = global::a.a("ᓜᓌᓕ");
			this.a.Filter = global::a.a("ᒬᓘᓖᓖᓊᓗᓍᒫᓊᓛᓜᒉᒵᓊᓢᓘᓞᓝᒉᒯᓒᓕᓎᓜᒉᒑᒓᒗᓡᓖᓕᒒᓥᒓᒗᓡᓖᓕᓥᒪᓕᓕᒉᒯᓒᓕᓎᓜᓥᒓᒗᒓ");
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
			this.a.Filter = global::a.a("ᒬᓘᓖᓖᓊᓗᓍᒫᓊᓛᓜᒉᒵᓊᓢᓘᓞᓝᒉᒯᓒᓕᓎᓜᒉᒑᒓᒗᓡᓖᓕᒒᓥᒓᒗᓡᓖᓕᓥᒪᓕᓕᒉᒯᓒᓕᓎᓜᓥᒓᒗᒓ");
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
			this.a.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.a.Click += this.g;
			this.a.Anchor = (AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);
			this.a.CommandsVisibleIfAvailable = true;
			this.a.HelpVisible = false;
			this.a.LargeButtons = false;
			this.a.LineColor = SystemColors.ControlLight;
			this.a.Location = new Point(2, 0);
			this.a.Name = global::a.a("ᓕᓊᓢᓘᓞᓝᒹᓛᓘᓙᓎᓛᓝᓒᓎᓜ");
			this.a.PropertySort = PropertySort.Alphabetical;
			this.a.Size = new Size(233, 296);
			this.a.TabIndex = 28;
			this.a.Text = global::a.a("ᓙᓛᓘᓙᓎᓛᓝᓢᒰᓛᓒᓍᒚ");
			this.a.ToolbarVisible = false;
			this.a.ViewBackColor = SystemColors.Window;
			this.a.ViewForeColor = SystemColors.WindowText;
			this.a.PropertyValueChanged += this.a;
			this.b.Anchor = (AnchorStyles.Top | AnchorStyles.Right);
			this.b.FlatStyle = FlatStyle.Flat;
			this.b.Location = new Point(240, 112);
			this.b.Name = global::a.a("ᓍᓎᓕᓎᓝᓎᒵᓊᓢᓘᓞᓝ");
			this.b.Size = new Size(124, 24);
			this.b.TabIndex = 26;
			this.b.Text = global::a.a("ᒭᓎᓕᓎᓝᓎ");
			this.b.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.b.Click += this.a;
			this.c.Anchor = (AnchorStyles.Top | AnchorStyles.Right);
			this.c.Enabled = false;
			this.c.FlatStyle = FlatStyle.Flat;
			this.c.Location = new Point(240, 8);
			this.c.Name = global::a.a("ᓜᓊᓟᓎᒬᓞᓛᓛᓎᓗᓝᒵᓊᓢᓘᓞᓝ");
			this.c.Size = new Size(124, 24);
			this.c.TabIndex = 25;
			this.c.Text = global::a.a("ᒼᓊᓟᓎᒉᒬᓞᓛᓛᓎᓗᓝᒉᒵᓊᓢᓘᓞᓝ");
			this.c.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.c.Click += this.b;
			this.d.Anchor = (AnchorStyles.Top | AnchorStyles.Right);
			this.d.FlatStyle = FlatStyle.Flat;
			this.d.Location = new Point(240, 86);
			this.d.Name = global::a.a("ᓌᓘᓙᓢᒵᓊᓢᓘᓞᓝ");
			this.d.Size = new Size(124, 24);
			this.d.TabIndex = 24;
			this.d.Text = global::a.a("ᒬᓘᓙᓢᒉᒵᓊᓢᓘᓞᓝᒗᒗᒗ");
			this.d.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.d.Click += this.c;
			this.e.Anchor = (AnchorStyles.Top | AnchorStyles.Right);
			this.e.FlatStyle = FlatStyle.Flat;
			this.e.Location = new Point(240, 34);
			this.e.Name = global::a.a("ᓗᓎᓠᒵᓊᓢᓘᓞᓝ");
			this.e.Size = new Size(124, 24);
			this.e.TabIndex = 23;
			this.e.Text = global::a.a("ᒷᓎᓠᒉᒵᓊᓢᓘᓞᓝ");
			this.e.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.e.Click += this.f;
			this.f.Anchor = (AnchorStyles.Top | AnchorStyles.Right);
			this.f.FlatStyle = FlatStyle.Flat;
			this.f.Location = new Point(240, 138);
			this.f.Name = global::a.a("ᓋᓝᓗᒶᓘᓍᓒᓏᓢ");
			this.f.Size = new Size(124, 24);
			this.f.TabIndex = 27;
			this.f.Text = global::a.a("ᒶᓘᓍᓒᓏᓢᒗᒗᒗ");
			this.f.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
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

		// Token: 0x170002E4 RID: 740
		// (get) Token: 0x060011DE RID: 4574 RVA: 0x0006BC6C File Offset: 0x00069E6C
		// (set) Token: 0x060011DF RID: 4575 RVA: 0x0006BC74 File Offset: 0x00069E74
		UIPanelManager JNSQ.PanelManager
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
					if (value != null)
					{
						this.a.Filter = global::a.a("ᒹᓊᓗᓎᓕᓜᒉᒵᓊᓢᓘᓞᓝᒉᒯᓒᓕᓎᒉᒑᒓᒗᓡᓖᓕᒒᓥᒓᒗᓡᓖᓕᓥᒪᓕᓕᒉᒯᓒᓕᓎᓜᓥᒓᒗᒓ");
					}
					this.b();
				}
			}
		}

		// Token: 0x170002E5 RID: 741
		// (get) Token: 0x060011E0 RID: 4576 RVA: 0x0006BCA4 File Offset: 0x00069EA4
		// (set) Token: 0x060011E1 RID: 4577 RVA: 0x0006BCAC File Offset: 0x00069EAC
		UICommandManager JNSQ.CommandManager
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
					if (value != null)
					{
						this.a.Filter = global::a.a("ᒬᓘᓖᓖᓊᓗᓍᒫᓊᓛᓜᒉᒵᓊᓢᓘᓞᓝᒉᒯᓒᓕᓎᒑᒓᒗᓡᓖᓕᒒᓥᒓᒗᓡᓖᓕᓥᒪᓕᓕᒉᒯᓒᓕᓎᓜᓥᒓᒗᒓ");
					}
					this.b();
				}
			}
		}

		// Token: 0x060011E2 RID: 4578 RVA: 0x0006BCDC File Offset: 0x00069EDC
		void JNSQ.Unload()
		{
		}

		// Token: 0x060011E3 RID: 4579 RVA: 0x0006BCDE File Offset: 0x00069EDE
		bool JNSQ.CommitChanges()
		{
			return true;
		}

		// Token: 0x060011E4 RID: 4580 RVA: 0x0006BCE4 File Offset: 0x00069EE4
		private void b()
		{
			this.a.Nodes.Clear();
			if (this.a != null)
			{
				if (this.a.CurrentLayout == null)
				{
					UICommandBarsLayout layout = this.a.GetLayout();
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
					UICommandBarsLayout a_ = (UICommandBarsLayout)obj;
					this.a.Nodes.Add(this.a(a_));
				}
				if (this.a.CurrentLayout != null)
				{
					this.a(this.a.CurrentLayout);
				}
			}
			else
			{
				if (this.a.CurrentLayout == null)
				{
					UIPanelLayout layout2 = this.a.GetLayout();
					TreeNode treeNode2 = this.a(layout2);
					treeNode2.ImageIndex = 3;
					treeNode2.SelectedImageIndex = 3;
					this.a.Nodes.Add(treeNode2);
					this.c.Enabled = true;
					this.a.SelectedNode = treeNode2;
				}
				else
				{
					this.c.Enabled = false;
				}
				foreach (object obj2 in this.a.Layouts)
				{
					UIPanelLayout a_2 = (UIPanelLayout)obj2;
					this.a.Nodes.Add(this.a(a_2));
				}
				if (this.a.CurrentLayout != null)
				{
					this.a(this.a.CurrentLayout);
				}
			}
			this.a.Focus();
			this.c();
		}

		// Token: 0x060011E5 RID: 4581 RVA: 0x0006BF0C File Offset: 0x0006A10C
		private TreeNode a(UIPanelLayout A_1)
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
				UIPanelLayout a_ = (UIPanelLayout)obj;
				treeNode.Nodes.Add(this.a(a_));
			}
			treeNode.Expand();
			return treeNode;
		}

		// Token: 0x060011E6 RID: 4582 RVA: 0x0006C018 File Offset: 0x0006A218
		private TreeNode a(UICommandBarsLayout A_1)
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
				UICommandBarsLayout a_ = (UICommandBarsLayout)obj;
				treeNode.Nodes.Add(this.a(a_));
			}
			treeNode.Expand();
			return treeNode;
		}

		// Token: 0x060011E7 RID: 4583 RVA: 0x0006C124 File Offset: 0x0006A324
		private void a(object A_1, EventArgs A_2)
		{
			if (this.a.SelectedNode != null)
			{
				TreeNode selectedNode = this.a.SelectedNode;
				if (selectedNode.Tag is UICommandBarsLayout)
				{
					UICommandBarsLayout uicommandBarsLayout = (UICommandBarsLayout)selectedNode.Tag;
					if (uicommandBarsLayout.a() != null)
					{
						uicommandBarsLayout.a().Remove(uicommandBarsLayout);
					}
				}
				else if (selectedNode.Tag is UITabLayout)
				{
					UITabLayout uitabLayout = (UITabLayout)selectedNode.Tag;
					if (uitabLayout.a() != null)
					{
						uitabLayout.a().Remove(uitabLayout);
					}
				}
				else if (selectedNode.Tag is UIPanelLayout)
				{
					UIPanelLayout uipanelLayout = (UIPanelLayout)selectedNode.Tag;
					if (uipanelLayout.a() != null)
					{
						uipanelLayout.a().Remove(uipanelLayout);
					}
				}
				this.b();
				this.c();
				this.OnDataChanged(EventArgs.Empty);
			}
		}

		// Token: 0x060011E8 RID: 4584 RVA: 0x0006C1F0 File Offset: 0x0006A3F0
		private void b(object A_1, EventArgs A_2)
		{
			JNSBP jnsbp = new JNSBP();
			jnsbp.a(global::a.a(""));
			if (jnsbp.ShowDialog() == DialogResult.OK)
			{
				if (this.a != null)
				{
					UICommandBarsLayout layout = this.a.GetLayout();
					this.a.Layouts.Add(layout);
					try
					{
						layout.Key = jnsbp.a();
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
				}
				else
				{
					UIPanelLayout layout2 = this.a.GetLayout();
					this.a.Layouts.Add(layout2);
					try
					{
						layout2.Key = jnsbp.a();
					}
					catch
					{
						int num2 = 1;
						while (this.a.Layouts.Contains(global::a.a("ᒵᓊᓢᓘᓞᓝ") + num2))
						{
							num2++;
						}
						layout2.Key = global::a.a("ᒵᓊᓢᓘᓞᓝ") + num2;
					}
					this.a.CurrentLayout = layout2;
				}
				this.b();
				this.OnDataChanged(EventArgs.Empty);
			}
			jnsbp.Dispose();
		}

		// Token: 0x060011E9 RID: 4585 RVA: 0x0006C370 File Offset: 0x0006A570
		private void a(object A_1, KeyEventArgs A_2)
		{
			if (A_2.KeyCode == Keys.Delete)
			{
				this.a(null, EventArgs.Empty);
			}
		}

		// Token: 0x060011EA RID: 4586 RVA: 0x0006C388 File Offset: 0x0006A588
		private void c(object A_1, EventArgs A_2)
		{
			try
			{
				TreeNode selectedNode = this.a.SelectedNode;
				if (selectedNode != null)
				{
					if (this.a != null)
					{
						UICommandBarsLayout uicommandBarsLayout = (UICommandBarsLayout)selectedNode.Tag;
						if (uicommandBarsLayout == this.a.CurrentLayout)
						{
							uicommandBarsLayout.Update();
						}
						UICommandBarsLayout uicommandBarsLayout2 = uicommandBarsLayout.CloneLayout(true);
						uicommandBarsLayout2.Key = global::a.a("ᒬᓘᓙᓢᒸᓏ") + uicommandBarsLayout.Key;
						if (uicommandBarsLayout.a() != null)
						{
							if (uicommandBarsLayout.a().Contains(uicommandBarsLayout2.Key))
							{
								int num = 1;
								while (uicommandBarsLayout.a().Contains(uicommandBarsLayout2.Key + num))
								{
									num++;
								}
								uicommandBarsLayout2.Key += num;
							}
							uicommandBarsLayout.a().Add(uicommandBarsLayout2);
						}
						this.a.CurrentLayout = uicommandBarsLayout2;
					}
					else
					{
						UIPanelLayout uipanelLayout = (UIPanelLayout)selectedNode.Tag;
						if (uipanelLayout == this.a.CurrentLayout)
						{
							uipanelLayout.Update();
						}
						UIPanelLayout uipanelLayout2 = uipanelLayout.CloneLayout(true);
						uipanelLayout2.Key = global::a.a("ᒬᓘᓙᓢᒸᓏ") + uipanelLayout.Key;
						if (uipanelLayout.a() != null)
						{
							if (uipanelLayout.a().Contains(uipanelLayout2.Key))
							{
								int num2 = 1;
								while (uipanelLayout.a().Contains(uipanelLayout2.Key + num2))
								{
									num2++;
								}
								uipanelLayout2.Key += num2;
							}
							uipanelLayout.a().Add(uipanelLayout2);
						}
						this.a.CurrentLayout = uipanelLayout2;
					}
					this.b();
					this.OnDataChanged(EventArgs.Empty);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.ToString());
			}
		}

		// Token: 0x060011EB RID: 4587 RVA: 0x0006C574 File Offset: 0x0006A774
		private void d(object A_1, EventArgs A_2)
		{
			try
			{
				TreeNode selectedNode = this.a.SelectedNode;
				if (selectedNode != null)
				{
					if (this.a != null)
					{
						UICommandBarsLayout uicommandBarsLayout = (UICommandBarsLayout)selectedNode.Tag;
						if (uicommandBarsLayout.a() == null)
						{
							this.a(EventArgs.Empty);
						}
						else
						{
							if (this.a.CurrentLayout == null)
							{
								if (MessageBox.Show(global::a.a("ᓂᓘᓞᒉᓊᓛᓎᒉᓊᓋᓘᓞᓝᒉᓝᓘᒉᓜᓎᓕᓎᓌᓝᒉᓊᒉᓕᓊᓢᓘᓞᓝᒉᓝᓑᓊᓝᒉᓠᓒᓕᓕᒉᓘᓟᓎᓛᓠᓛᓒᓝᓎᒉᓊᓕᓕᒉᓝᓑᓎᒉᓜᓎᓝᓝᓒᓗᓐᓜᒉᓝᓑᓊᓝᒉᓢᓘᓞᒉᓖᓊᓢᒉᓑᓊᓟᓎᒉᓜᓎᓝᒉᓒᓗᒉᓝᓑᓎᒉᓌᓘᓗᓝᓛᓘᓕᒗᑳᑶᒽᓘᒉᓜᓊᓟᓎᒉᓝᓑᓎᒉᓌᓞᓛᓛᓎᓗᓝᒉᓕᓊᓢᓘᓞᓝᒉᓒᓗᒉᓝᓑᓎᒉᒵᓊᓢᓘᓞᓝᓜᒉᒬᓘᓕᓕᓎᓌᓝᓒᓘᓗᒉᓘᓏᒉᓝᓑᓎᒉᓌᓘᓗᓝᓛᓘᓕᒕᒉᓌᓊᓗᓌᓎᓕᒉᓝᓑᓒᓜᒉᓘᓙᓎᓛᓊᓝᓒᓘᓗᒉᓊᓗᓍᒉᓌᓕᓒᓌᓔᒉᓒᓗᒉᓝᓑᓎᒉᒐᒼᓊᓟᓎᒉᒬᓞᓛᓛᓎᓗᓝᒉᒵᓊᓢᓘᓞᓝᒐᒉᓋᓞᓝᓝᓘᓗᒗᑳᑶᒭᓘᒉᓢᓘᓞᒉᓠᓊᓗᓝᒉᓝᓘᒉᓌᓘᓗᓝᓒᓗᓞᓎᒨ"), global::a.a("ᒬᓘᓖᓖᓊᓗᓍᒶᓊᓗᓊᓐᓎᓛ"), MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation) == DialogResult.Cancel)
								{
									return;
								}
								this.OnDataChanged(EventArgs.Empty);
							}
							else
							{
								this.a.CurrentLayout.Update();
							}
							if (this.a.CurrentLayout != uicommandBarsLayout)
							{
								this.OnDataChanged(EventArgs.Empty);
							}
							this.a.CurrentLayout = uicommandBarsLayout;
						}
					}
					else
					{
						UIPanelLayout uipanelLayout = (UIPanelLayout)selectedNode.Tag;
						if (uipanelLayout.a() == null)
						{
							this.a(EventArgs.Empty);
						}
						else
						{
							if (this.a.CurrentLayout == null)
							{
								if (MessageBox.Show(global::a.a("ᓂᓘᓞᒉᓊᓛᓎᒉᓊᓋᓘᓞᓝᒉᓝᓘᒉᓜᓎᓕᓎᓌᓝᒉᓊᒉᓕᓊᓢᓘᓞᓝᒉᓝᓑᓊᓝᒉᓠᓒᓕᓕᒉᓘᓟᓎᓛᓠᓛᓒᓝᓎᒉᓊᓕᓕᒉᓝᓑᓎᒉᓜᓎᓝᓝᓒᓗᓐᓜᒉᓝᓑᓊᓝᒉᓢᓘᓞᒉᓖᓊᓢᒉᓑᓊᓟᓎᒉᓜᓎᓝᒉᓒᓗᒉᓝᓑᓎᒉᓌᓘᓗᓝᓛᓘᓕᒗᑳᑶᒽᓘᒉᓜᓊᓟᓎᒉᓝᓑᓎᒉᓌᓞᓛᓛᓎᓗᓝᒉᓕᓊᓢᓘᓞᓝᒉᓒᓗᒉᓝᓑᓎᒉᒵᓊᓢᓘᓞᓝᓜᒉᒬᓘᓕᓕᓎᓌᓝᓒᓘᓗᒉᓘᓏᒉᓝᓑᓎᒉᓌᓘᓗᓝᓛᓘᓕᒕᒉᓌᓊᓗᓌᓎᓕᒉᓝᓑᓒᓜᒉᓘᓙᓎᓛᓊᓝᓒᓘᓗᒉᓊᓗᓍᒉᓌᓕᓒᓌᓔᒉᓒᓗᒉᓝᓑᓎᒉᒐᒼᓊᓟᓎᒉᒬᓞᓛᓛᓎᓗᓝᒉᒵᓊᓢᓘᓞᓝᒐᒉᓋᓞᓝᓝᓘᓗᒗᑳᑶᒭᓘᒉᓢᓘᓞᒉᓠᓊᓗᓝᒉᓝᓘᒉᓌᓘᓗᓝᓒᓗᓞᓎᒨ"), global::a.a("ᒹᓊᓗᓎᓕᒶᓊᓗᓊᓐᓎᓛ"), MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation) == DialogResult.Cancel)
								{
									return;
								}
								this.OnDataChanged(EventArgs.Empty);
							}
							else
							{
								this.a.CurrentLayout.Update();
							}
							if (this.a.CurrentLayout != uipanelLayout)
							{
								if (this.a(this.a, uipanelLayout) && MessageBox.Show(global::a.a("ᓂᓘᓞᒉᓊᓛᓎᒉᓊᓋᓘᓞᓝᒉᓝᓘᒉᓜᓎᓕᓎᓌᓝᒉᓊᒉᓕᓊᓢᓘᓞᓝᒉᓝᓑᓊᓝᒉᓌᓘᓗᓝᓊᓒᓗᓜᒉᓊᒉᓍᓒᓏᓏᓎᓛᓎᓗᓝᒉᓜᓎᓝᒉᓘᓏᒉᓙᓊᓗᓎᓕᓜᒗᑳᑶᒲᓏᒉᓝᓑᓎᒉᓕᓊᓢᓘᓞᓝᒉᓒᓜᒉᓊᓙᓙᓕᓒᓎᓍᒉᓌᓘᓗᓝᓛᓘᓕᓜᒉᓌᓘᓗᓝᓊᓒᓗᓎᓍᒉᓋᓢᒉᓝᓑᓎᒉᓙᓊᓗᓎᓕᓜᒉᓗᓘᓝᒉᓙᓛᓎᓜᓎᓗᓝᒉᓒᓗᒉᓝᓑᓎᒉᓗᓎᓠᒉᓕᓊᓢᓘᓞᓝᒉᓠᓒᓕᓕᒉᓋᓎᒉᓍᓒᓜᓙᓘᓜᓎᓍᒗᑳᑳᒭᓘᒉᓢᓘᓞᒉᓠᓊᓗᓝᒉᓝᓘᒉᓕᓘᓊᓍᒉᓝᓑᓎᒉᓕᓊᓢᓘᓞᓝᒉᓊᓗᓍᒉᓕᓘᓜᓎᒉᓝᓑᓎᒉᓌᓑᓒᓕᓍᒉᓌᓘᓗᓝᓛᓘᓕᓜᒨ"), global::a.a("ᒹᓊᓗᓎᓕᒶᓊᓗᓊᓐᓎᓛ"), MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2) == DialogResult.No)
								{
									return;
								}
								this.OnDataChanged(EventArgs.Empty);
							}
							this.a.CurrentLayout = uipanelLayout;
						}
						this.a(EventArgs.Empty);
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.ToString());
			}
		}

		// Token: 0x060011EC RID: 4588 RVA: 0x0006C740 File Offset: 0x0006A940
		private bool a(UIPanelManager A_1, UIPanelLayout A_2)
		{
			if (A_2 == null)
			{
				ArrayList arrayList = A_1.O();
				foreach (object obj in arrayList)
				{
					UIPanelBase a_ = (UIPanelBase)obj;
					if (this.a(a_))
					{
						return true;
					}
				}
				return false;
			}
			UIPanelManager uipanelManager = new UIPanelManager();
			uipanelManager.LoadLayout(A_2);
			ArrayList a_2 = uipanelManager.O();
			ArrayList arrayList2 = A_1.O();
			foreach (object obj2 in arrayList2)
			{
				UIPanelBase uipanelBase = (UIPanelBase)obj2;
				if (this.a(uipanelBase) && this.a(a_2, uipanelBase.Id) == null)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060011ED RID: 4589 RVA: 0x0006C838 File Offset: 0x0006AA38
		private bool a(UIPanelBase A_1)
		{
			if (A_1 is UIPanel)
			{
				UIPanel uipanel = (UIPanel)A_1;
				return uipanel.InnerContainer.Controls.Count > 0;
			}
			return false;
		}

		// Token: 0x060011EE RID: 4590 RVA: 0x0006C86C File Offset: 0x0006AA6C
		private UIPanelBase a(ArrayList A_1, Guid A_2)
		{
			foreach (object obj in A_1)
			{
				UIPanelBase uipanelBase = (UIPanelBase)obj;
				if (uipanelBase.Id == A_2)
				{
					return uipanelBase;
				}
			}
			return null;
		}

		// Token: 0x060011EF RID: 4591 RVA: 0x0006C8D0 File Offset: 0x0006AAD0
		private void e(object A_1, EventArgs A_2)
		{
			if (this.f.Enabled)
			{
				this.d(this.f, EventArgs.Empty);
			}
		}

		// Token: 0x060011F0 RID: 4592 RVA: 0x0006C8F0 File Offset: 0x0006AAF0
		private void a(object A_1, ToolBarButtonClickEventArgs A_2)
		{
			if (A_2.Button == this.a)
			{
				if (this.a.ShowDialog(this) == DialogResult.OK)
				{
					Stream stream = this.a.OpenFile();
					if (this.a != null)
					{
						this.a.LoadLayoutFile(stream);
					}
					else
					{
						if (this.a.Panels.Count > 0 && MessageBox.Show(global::a.a("ᓀᓑᓎᓗᒉᓝᓑᓎᒉᓕᓊᓢᓘᓞᓝᒉᓒᓜᒉᓕᓘᓊᓍᓎᓍᒕᒉᓌᓘᓗᓝᓛᓘᓕᓜᒉᓌᓘᓗᓝᓊᓒᓗᓎᓍᒉᓋᓢᒉᓝᓑᓎᒉᓙᓊᓗᓎᓕᓜᒉᓠᓒᓕᓕᒉᓋᓎᒉᓍᓒᓜᓙᓘᓜᓎᓍᒗᑳᑳᒭᓘᒉᓢᓘᓞᒉᓠᓊᓗᓝᒉᓝᓘᒉᓕᓘᓊᓍᒉᓝᓑᓎᒉᓕᓊᓢᓘᓞᓝᒉᓊᓗᓍᒉᓕᓘᓜᓎᒉᓝᓑᓎᒉᓌᓑᓒᓕᓍᒉᓌᓘᓗᓝᓛᓘᓕᓜᒨ"), global::a.a("ᒹᓊᓗᓎᓕᒶᓊᓗᓊᓐᓎᓛ"), MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2) == DialogResult.No)
						{
							return;
						}
						this.a.LoadLayoutFile(stream);
					}
					this.b();
					this.OnDataChanged(EventArgs.Empty);
					return;
				}
			}
			else if (A_2.Button == this.b && this.a.ShowDialog(this) == DialogResult.OK)
			{
				Stream stream2 = this.a.OpenFile();
				if (this.a != null)
				{
					this.a.SaveLayoutFile(stream2);
				}
				else
				{
					this.a.SaveLayoutFile(stream2);
				}
				stream2.Flush();
				stream2.Position = 0L;
				stream2.Close();
				this.OnDataChanged(EventArgs.Empty);
			}
		}

		// Token: 0x060011F1 RID: 4593 RVA: 0x0006CA04 File Offset: 0x0006AC04
		private void f(object A_1, EventArgs A_2)
		{
			int num = 1;
			if (this.a != null)
			{
				UICommandBarsLayout uicommandBarsLayout = new UICommandBarsLayout();
				while (this.a.Layouts.Contains(global::a.a("ᒵᓊᓢᓘᓞᓝ") + num))
				{
					num++;
				}
				uicommandBarsLayout.Key = global::a.a("ᒵᓊᓢᓘᓞᓝ") + num;
				this.a.Layouts.Add(uicommandBarsLayout);
				this.b();
				this.a(uicommandBarsLayout);
			}
			else
			{
				UIPanelLayout uipanelLayout = new UIPanelLayout();
				while (this.a.Layouts.Contains(global::a.a("ᒵᓊᓢᓘᓞᓝ") + num))
				{
					num++;
				}
				uipanelLayout.Key = global::a.a("ᒵᓊᓢᓘᓞᓝ") + num;
				this.a.Layouts.Add(uipanelLayout);
				this.b();
				this.a(uipanelLayout);
			}
			this.OnDataChanged(EventArgs.Empty);
		}

		// Token: 0x14000057 RID: 87
		// (add) Token: 0x060011F2 RID: 4594 RVA: 0x0006CB00 File Offset: 0x0006AD00
		// (remove) Token: 0x060011F3 RID: 4595 RVA: 0x0006CB13 File Offset: 0x0006AD13
		event EventHandler JNSQ.SelectTab
		{
			add
			{
				base.Events.AddHandler(JNSR.a, value);
			}
			remove
			{
				base.Events.RemoveHandler(JNSR.a, value);
			}
		}

		// Token: 0x060011F4 RID: 4596 RVA: 0x0006CB28 File Offset: 0x0006AD28
		private void a(EventArgs A_1)
		{
			EventHandler eventHandler = base.Events[JNSR.a] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, A_1);
			}
		}

		// Token: 0x060011F5 RID: 4597 RVA: 0x0006CB58 File Offset: 0x0006AD58
		private void a(object A_1, TreeViewEventArgs A_2)
		{
			if (this.a.SelectedNode == null)
			{
				if (this.a != null && ((UICommandBarsLayout)this.a.SelectedNode.Tag).a() == null)
				{
					this.a.SelectedObject = null;
				}
				else if (this.a != null && ((UIPanelLayout)this.a.SelectedNode.Tag).a() == null)
				{
					this.a.SelectedObject = null;
				}
				else
				{
					this.a.SelectedObject = this.a.SelectedNode.Tag;
				}
			}
			else
			{
				this.a.SelectedObject = this.a.SelectedNode.Tag;
			}
			this.c();
		}

		// Token: 0x060011F6 RID: 4598 RVA: 0x0006CC18 File Offset: 0x0006AE18
		private void c()
		{
			bool flag = this.a.SelectedNode != null;
			this.f.Enabled = flag;
			if (this.a != null)
			{
				this.d.Enabled = (flag && ((UICommandBarsLayout)this.a.SelectedNode.Tag).a() != null);
				this.b.Enabled = (flag && ((UICommandBarsLayout)this.a.SelectedNode.Tag).a() != null);
				this.a.Enabled = (flag && ((UICommandBarsLayout)this.a.SelectedNode.Tag).a() != null);
				return;
			}
			this.d.Enabled = (flag && ((UIPanelLayout)this.a.SelectedNode.Tag).a() != null);
			this.b.Enabled = (flag && ((UIPanelLayout)this.a.SelectedNode.Tag).a() != null);
			this.a.Enabled = (flag && ((UIPanelLayout)this.a.SelectedNode.Tag).a() != null);
		}

		// Token: 0x060011F7 RID: 4599 RVA: 0x0006CD78 File Offset: 0x0006AF78
		private void g(object A_1, EventArgs A_2)
		{
			if (this.a.SelectedNode != null)
			{
				if (this.a != null)
				{
					UICommandBarsLayout uicommandBarsLayout = (UICommandBarsLayout)this.a.SelectedNode.Tag;
					UICommandBarsLayout uicommandBarsLayout2 = new UICommandBarsLayout();
					int num = 1;
					while (uicommandBarsLayout.ChildLayouts.Contains(global::a.a("ᒵᓊᓢᓘᓞᓝ") + num))
					{
						num++;
					}
					uicommandBarsLayout2.Key = global::a.a("ᒵᓊᓢᓘᓞᓝ") + num;
					uicommandBarsLayout.ChildLayouts.Add(uicommandBarsLayout2);
					this.b();
					this.a(uicommandBarsLayout2);
				}
				else
				{
					UIPanelLayout uipanelLayout = (UIPanelLayout)this.a.SelectedNode.Tag;
					UIPanelLayout uipanelLayout2 = new UIPanelLayout();
					int num2 = 1;
					while (uipanelLayout.ChildLayouts.Contains(global::a.a("ᒵᓊᓢᓘᓞᓝ") + num2))
					{
						num2++;
					}
					uipanelLayout2.Key = global::a.a("ᒵᓊᓢᓘᓞᓝ") + num2;
					uipanelLayout.ChildLayouts.Add(uipanelLayout2);
					this.b();
					this.a(uipanelLayout2);
				}
				this.OnDataChanged(EventArgs.Empty);
			}
		}

		// Token: 0x060011F8 RID: 4600 RVA: 0x0006CEAA File Offset: 0x0006B0AA
		private void a(object A_1)
		{
			this.a.SelectedNode = this.a(this.a.Nodes, A_1);
		}

		// Token: 0x060011F9 RID: 4601 RVA: 0x0006CECC File Offset: 0x0006B0CC
		private TreeNode a(TreeNodeCollection A_1, object A_2)
		{
			foreach (object obj in A_1)
			{
				TreeNode treeNode = (TreeNode)obj;
				if (treeNode.Tag == A_2)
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

		// Token: 0x060011FA RID: 4602 RVA: 0x0006CF44 File Offset: 0x0006B144
		private void a(object A_1, PropertyValueChangedEventArgs A_2)
		{
			this.OnDataChanged(EventArgs.Empty);
		}

		// Token: 0x14000058 RID: 88
		// (add) Token: 0x060011FB RID: 4603 RVA: 0x0006CF51 File Offset: 0x0006B151
		// (remove) Token: 0x060011FC RID: 4604 RVA: 0x0006CF6A File Offset: 0x0006B16A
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

		// Token: 0x060011FD RID: 4605 RVA: 0x0006CF83 File Offset: 0x0006B183
		protected virtual void OnDataChanged(EventArgs e)
		{
			if (this.a != null)
			{
				this.a(this, e);
			}
		}

		// Token: 0x14000059 RID: 89
		// (add) Token: 0x060011FE RID: 4606 RVA: 0x0006CF9A File Offset: 0x0006B19A
		// (remove) Token: 0x060011FF RID: 4607 RVA: 0x0006CFB3 File Offset: 0x0006B1B3
		public event EventHandler DisableCancel
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				this.b = (EventHandler)Delegate.Combine(this.b, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				this.b = (EventHandler)Delegate.Remove(this.b, value);
			}
		}

		// Token: 0x06001200 RID: 4608 RVA: 0x0006CFCC File Offset: 0x0006B1CC
		protected virtual void OnDisableCancel(EventArgs e)
		{
			if (this.b != null)
			{
				this.b(this, e);
			}
		}

		// Token: 0x040006EE RID: 1774
		private ImageList a;

		// Token: 0x040006EF RID: 1775
		private SaveFileDialog a;

		// Token: 0x040006F0 RID: 1776
		private ToolBar a;

		// Token: 0x040006F1 RID: 1777
		private ToolBarButton a;

		// Token: 0x040006F2 RID: 1778
		private ToolBarButton b;

		// Token: 0x040006F3 RID: 1779
		private OpenFileDialog a;

		// Token: 0x040006F4 RID: 1780
		private TreeView a;

		// Token: 0x040006F5 RID: 1781
		private Splitter a;

		// Token: 0x040006F6 RID: 1782
		private Panel a;

		// Token: 0x040006F7 RID: 1783
		private Button a;

		// Token: 0x040006F8 RID: 1784
		private PropertyGrid a;

		// Token: 0x040006F9 RID: 1785
		private Button b;

		// Token: 0x040006FA RID: 1786
		private Button c;

		// Token: 0x040006FB RID: 1787
		private Button d;

		// Token: 0x040006FC RID: 1788
		private Button e;

		// Token: 0x040006FD RID: 1789
		private Button f;

		// Token: 0x040006FE RID: 1790
		private IContainer a;

		// Token: 0x040006FF RID: 1791
		private UICommandManager a;

		// Token: 0x04000700 RID: 1792
		private UIPanelManager a;

		// Token: 0x04000701 RID: 1793
		private static object a = new object();

		// Token: 0x04000702 RID: 1794
		private EventHandler a;

		// Token: 0x04000703 RID: 1795
		private EventHandler b;
	}
}
