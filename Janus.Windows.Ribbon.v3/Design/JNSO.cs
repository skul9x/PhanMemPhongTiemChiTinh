using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Resources;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace Janus.Windows.Ribbon.Design
{
	// Token: 0x02000046 RID: 70
	internal class JNSO : UserControl, JNSN
	{
		// Token: 0x06000849 RID: 2121 RVA: 0x00038D9D File Offset: 0x00036F9D
		internal JNSO()
		{
			this.a();
		}

		// Token: 0x0600084A RID: 2122 RVA: 0x00038DAB File Offset: 0x00036FAB
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.a != null)
			{
				this.a.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600084B RID: 2123 RVA: 0x00038DCC File Offset: 0x00036FCC
		private void a()
		{
			this.a = new Container();
			ResourceManager resourceManager = new ResourceManager(typeof(JNSO));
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
			this.a.Filter = global::a.a("ᒻᓒᓋᓋᓘᓗᒉᒵᓊᓢᓘᓞᓝᒉᒯᓒᓕᓎᓜᒉᒑᒓᒗᓡᓖᓕᒒᓥᒓᒗᓡᓖᓕᓥᒪᓕᓕᒉᒯᓒᓕᓎᓜᓥᒓᒗᒓ");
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
			this.a.Filter = global::a.a("ᒻᓒᓋᓋᓘᓗᒉᒵᓊᓢᓘᓞᓝᒉᒯᓒᓕᓎᓜᒉᒑᒓᒗᓡᓖᓕᒒᓥᒓᒗᓡᓖᓕᓥᒪᓕᓕᒉᒯᓒᓕᓎᓜᓥᒓᒗᒓ");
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

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x0600084C RID: 2124 RVA: 0x000397C0 File Offset: 0x000379C0
		// (set) Token: 0x0600084D RID: 2125 RVA: 0x000397C8 File Offset: 0x000379C8
		Ribbon JNSN.Ribbon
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
						this.a.Filter = global::a.a("ᒻᓒᓋᓋᓘᓗᒉᒵᓊᓢᓘᓞᓝᒉᒯᓒᓕᓎᒉᒑᒓᒗᓡᓖᓕᒒᓥᒓᒗᓡᓖᓕᓥᒪᓕᓕᒉᒯᓒᓕᓎᓜᓥᒓᒗᒓ");
					}
					this.b();
				}
			}
		}

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x0600084E RID: 2126 RVA: 0x000397F8 File Offset: 0x000379F8
		// (set) Token: 0x0600084F RID: 2127 RVA: 0x00039800 File Offset: 0x00037A00
		RibbonStatusBar JNSN.StatusBar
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
						this.a.Filter = global::a.a("ᒼᓝᓊᓝᓞᓜᒫᓊᓛᒉᒵᓊᓢᓘᓞᓝᒉᒯᓒᓕᓎᒉᒑᒓᒗᓡᓖᓕᒒᓥᒓᒗᓡᓖᓕᓥᒪᓕᓕᒉᒯᓒᓕᓎᓜᓥᒓᒗᒓ");
					}
					this.b();
				}
			}
		}

		// Token: 0x06000850 RID: 2128 RVA: 0x00039830 File Offset: 0x00037A30
		void JNSN.Unload()
		{
		}

		// Token: 0x06000851 RID: 2129 RVA: 0x00039832 File Offset: 0x00037A32
		bool JNSN.CommitChanges()
		{
			return true;
		}

		// Token: 0x06000852 RID: 2130 RVA: 0x00039838 File Offset: 0x00037A38
		private void b()
		{
			this.a.Nodes.Clear();
			if (this.a != null)
			{
				if (this.a.CurrentLayout == null)
				{
					RibbonLayout layout = this.a.GetLayout();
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
					RibbonLayout a_ = (RibbonLayout)obj;
					this.a.Nodes.Add(this.a(a_));
				}
				if (this.a.CurrentLayout != null)
				{
					this.a(this.a.CurrentLayout);
				}
			}
			this.a.Focus();
			this.c();
		}

		// Token: 0x06000853 RID: 2131 RVA: 0x00039960 File Offset: 0x00037B60
		private TreeNode a(RibbonLayout A_1)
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
				RibbonLayout a_ = (RibbonLayout)obj;
				treeNode.Nodes.Add(this.a(a_));
			}
			treeNode.Expand();
			return treeNode;
		}

		// Token: 0x06000854 RID: 2132 RVA: 0x00039A6C File Offset: 0x00037C6C
		private void a(object A_1, EventArgs A_2)
		{
			if (this.a.SelectedNode != null)
			{
				TreeNode selectedNode = this.a.SelectedNode;
				RibbonLayout ribbonLayout = (RibbonLayout)selectedNode.Tag;
				if (ribbonLayout.a() != null)
				{
					ribbonLayout.a().Remove(ribbonLayout);
				}
				this.b();
				this.c();
				this.OnDataChanged(EventArgs.Empty);
			}
		}

		// Token: 0x06000855 RID: 2133 RVA: 0x00039ACC File Offset: 0x00037CCC
		private void b(object A_1, EventArgs A_2)
		{
			JNSAJ jnsaj = new JNSAJ();
			jnsaj.a(global::a.a(""));
			if (jnsaj.ShowDialog() == DialogResult.OK)
			{
				if (this.a != null)
				{
					RibbonLayout layout = this.a.GetLayout();
					this.a.Layouts.Add(layout);
					try
					{
						layout.Key = jnsaj.a();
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
				this.b();
				this.OnDataChanged(EventArgs.Empty);
			}
			jnsaj.Dispose();
		}

		// Token: 0x06000856 RID: 2134 RVA: 0x00039BB4 File Offset: 0x00037DB4
		private void a(object A_1, KeyEventArgs A_2)
		{
			if (A_2.KeyCode == Keys.Delete)
			{
				this.a(null, EventArgs.Empty);
			}
		}

		// Token: 0x06000857 RID: 2135 RVA: 0x00039BCC File Offset: 0x00037DCC
		private void c(object A_1, EventArgs A_2)
		{
			try
			{
				TreeNode selectedNode = this.a.SelectedNode;
				if (selectedNode != null)
				{
					if (this.a != null)
					{
						RibbonLayout ribbonLayout = (RibbonLayout)selectedNode.Tag;
						if (ribbonLayout == this.a.CurrentLayout)
						{
							ribbonLayout.Update();
						}
						RibbonLayout ribbonLayout2 = ribbonLayout.CloneLayout(true);
						ribbonLayout2.Key = global::a.a("ᒬᓘᓙᓢᒸᓏ") + ribbonLayout.Key;
						if (ribbonLayout.a() != null)
						{
							if (ribbonLayout.a().Contains(ribbonLayout2.Key))
							{
								int num = 1;
								while (ribbonLayout.a().Contains(ribbonLayout2.Key + num))
								{
									num++;
								}
								ribbonLayout2.Key += num;
							}
							ribbonLayout.a().Add(ribbonLayout2);
						}
						this.a.CurrentLayout = ribbonLayout2;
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

		// Token: 0x06000858 RID: 2136 RVA: 0x00039CE0 File Offset: 0x00037EE0
		private void d(object A_1, EventArgs A_2)
		{
			try
			{
				TreeNode selectedNode = this.a.SelectedNode;
				if (selectedNode != null && this.a != null)
				{
					RibbonLayout ribbonLayout = (RibbonLayout)selectedNode.Tag;
					if (ribbonLayout.a() == null)
					{
						this.a(EventArgs.Empty);
					}
					else
					{
						if (this.a.CurrentLayout == null)
						{
							if (MessageBox.Show(global::a.a("ᓂᓘᓞᒉᓊᓛᓎᒉᓊᓋᓘᓞᓝᒉᓝᓘᒉᓜᓎᓕᓎᓌᓝᒉᓊᒉᓕᓊᓢᓘᓞᓝᒉᓝᓑᓊᓝᒉᓠᓒᓕᓕᒉᓘᓟᓎᓛᓠᓛᓒᓝᓎᒉᓊᓕᓕᒉᓝᓑᓎᒉᓜᓎᓝᓝᓒᓗᓐᓜᒉᓝᓑᓊᓝᒉᓢᓘᓞᒉᓖᓊᓢᒉᓑᓊᓟᓎᒉᓜᓎᓝᒉᓒᓗᒉᓝᓑᓎᒉᓌᓘᓗᓝᓛᓘᓕᒗᑳᑶᒽᓘᒉᓜᓊᓟᓎᒉᓝᓑᓎᒉᓌᓞᓛᓛᓎᓗᓝᒉᓕᓊᓢᓘᓞᓝᒉᓒᓗᒉᓝᓑᓎᒉᒵᓊᓢᓘᓞᓝᓜᒉᒬᓘᓕᓕᓎᓌᓝᓒᓘᓗᒉᓘᓏᒉᓝᓑᓎᒉᓌᓘᓗᓝᓛᓘᓕᒕᒉᓌᓊᓗᓌᓎᓕᒉᓝᓑᓒᓜᒉᓘᓙᓎᓛᓊᓝᓒᓘᓗᒉᓊᓗᓍᒉᓌᓕᓒᓌᓔᒉᓒᓗᒉᓝᓑᓎᒉᒐᒼᓊᓟᓎᒉᒬᓞᓛᓛᓎᓗᓝᒉᒵᓊᓢᓘᓞᓝᒐᒉᓋᓞᓝᓝᓘᓗᒗᑳᑶᒭᓘᒉᓢᓘᓞᒉᓠᓊᓗᓝᒉᓝᓘᒉᓌᓘᓗᓝᓒᓗᓞᓎᒨ"), global::a.a("ᒻᓒᓋᓋᓘᓗ"), MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation) == DialogResult.Cancel)
							{
								return;
							}
							this.OnDataChanged(EventArgs.Empty);
						}
						else
						{
							this.a.CurrentLayout.Update();
						}
						if (this.a.CurrentLayout != ribbonLayout)
						{
							this.OnDataChanged(EventArgs.Empty);
						}
						this.a.CurrentLayout = ribbonLayout;
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.ToString());
			}
		}

		// Token: 0x06000859 RID: 2137 RVA: 0x00039DBC File Offset: 0x00037FBC
		private void e(object A_1, EventArgs A_2)
		{
			if (this.f.Enabled)
			{
				this.d(this.f, EventArgs.Empty);
			}
		}

		// Token: 0x0600085A RID: 2138 RVA: 0x00039DDC File Offset: 0x00037FDC
		private void a(object A_1, ToolBarButtonClickEventArgs A_2)
		{
			if (A_2.Button == this.a)
			{
				if (this.a.ShowDialog(this) == DialogResult.OK)
				{
					Stream stream = this.a.OpenFile();
					this.a.LoadLayoutFile(stream);
					this.b();
					this.OnDataChanged(EventArgs.Empty);
					return;
				}
			}
			else if (A_2.Button == this.b && this.a.ShowDialog(this) == DialogResult.OK)
			{
				Stream stream2 = this.a.OpenFile();
				this.a.SaveLayoutFile(stream2);
				stream2.Flush();
				stream2.Position = 0L;
				stream2.Close();
				this.OnDataChanged(EventArgs.Empty);
			}
		}

		// Token: 0x0600085B RID: 2139 RVA: 0x00039E84 File Offset: 0x00038084
		private void f(object A_1, EventArgs A_2)
		{
			int num = 1;
			if (this.a != null)
			{
				RibbonLayout ribbonLayout = new RibbonLayout();
				while (this.a.Layouts.Contains(global::a.a("ᒵᓊᓢᓘᓞᓝ") + num))
				{
					num++;
				}
				ribbonLayout.Key = global::a.a("ᒵᓊᓢᓘᓞᓝ") + num;
				this.a.Layouts.Add(ribbonLayout);
				this.b();
				this.a(ribbonLayout);
			}
			this.OnDataChanged(EventArgs.Empty);
		}

		// Token: 0x14000030 RID: 48
		// (add) Token: 0x0600085C RID: 2140 RVA: 0x00039F12 File Offset: 0x00038112
		// (remove) Token: 0x0600085D RID: 2141 RVA: 0x00039F25 File Offset: 0x00038125
		event EventHandler JNSN.SelectTab
		{
			add
			{
				base.Events.AddHandler(JNSO.a, value);
			}
			remove
			{
				base.Events.RemoveHandler(JNSO.a, value);
			}
		}

		// Token: 0x0600085E RID: 2142 RVA: 0x00039F38 File Offset: 0x00038138
		private void a(EventArgs A_1)
		{
			EventHandler eventHandler = base.Events[JNSO.a] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, A_1);
			}
		}

		// Token: 0x0600085F RID: 2143 RVA: 0x00039F68 File Offset: 0x00038168
		private void a(object A_1, TreeViewEventArgs A_2)
		{
			if (this.a.SelectedNode == null)
			{
				if (this.a != null && ((RibbonLayout)this.a.SelectedNode.Tag).a() == null)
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

		// Token: 0x06000860 RID: 2144 RVA: 0x00039FF4 File Offset: 0x000381F4
		private void c()
		{
			bool flag = this.a.SelectedNode != null;
			this.f.Enabled = flag;
			if (this.a != null)
			{
				this.d.Enabled = (flag && ((RibbonLayout)this.a.SelectedNode.Tag).a() != null);
				this.b.Enabled = (flag && ((RibbonLayout)this.a.SelectedNode.Tag).a() != null);
				this.a.Enabled = (flag && ((RibbonLayout)this.a.SelectedNode.Tag).a() != null);
			}
		}

		// Token: 0x06000861 RID: 2145 RVA: 0x0003A0C0 File Offset: 0x000382C0
		private void g(object A_1, EventArgs A_2)
		{
			if (this.a.SelectedNode != null)
			{
				if (this.a != null)
				{
					RibbonLayout ribbonLayout = (RibbonLayout)this.a.SelectedNode.Tag;
					RibbonLayout ribbonLayout2 = new RibbonLayout();
					int num = 1;
					while (ribbonLayout.ChildLayouts.Contains(global::a.a("ᒵᓊᓢᓘᓞᓝ") + num))
					{
						num++;
					}
					ribbonLayout2.Key = global::a.a("ᒵᓊᓢᓘᓞᓝ") + num;
					ribbonLayout.ChildLayouts.Add(ribbonLayout2);
					this.b();
					this.a(ribbonLayout2);
				}
				this.OnDataChanged(EventArgs.Empty);
			}
		}

		// Token: 0x06000862 RID: 2146 RVA: 0x0003A16A File Offset: 0x0003836A
		private void a(object A_1)
		{
			this.a.SelectedNode = this.a(this.a.Nodes, A_1);
		}

		// Token: 0x06000863 RID: 2147 RVA: 0x0003A18C File Offset: 0x0003838C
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

		// Token: 0x06000864 RID: 2148 RVA: 0x0003A204 File Offset: 0x00038404
		private void a(object A_1, PropertyValueChangedEventArgs A_2)
		{
			this.OnDataChanged(EventArgs.Empty);
		}

		// Token: 0x14000031 RID: 49
		// (add) Token: 0x06000865 RID: 2149 RVA: 0x0003A211 File Offset: 0x00038411
		// (remove) Token: 0x06000866 RID: 2150 RVA: 0x0003A22A File Offset: 0x0003842A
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

		// Token: 0x06000867 RID: 2151 RVA: 0x0003A243 File Offset: 0x00038443
		protected virtual void OnDataChanged(EventArgs e)
		{
			if (this.a != null)
			{
				this.a(this, e);
			}
		}

		// Token: 0x14000032 RID: 50
		// (add) Token: 0x06000868 RID: 2152 RVA: 0x0003A25A File Offset: 0x0003845A
		// (remove) Token: 0x06000869 RID: 2153 RVA: 0x0003A273 File Offset: 0x00038473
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

		// Token: 0x0600086A RID: 2154 RVA: 0x0003A28C File Offset: 0x0003848C
		protected virtual void OnDisableCancel(EventArgs e)
		{
			if (this.b != null)
			{
				this.b(this, e);
			}
		}

		// Token: 0x040004DD RID: 1245
		private ImageList a;

		// Token: 0x040004DE RID: 1246
		private SaveFileDialog a;

		// Token: 0x040004DF RID: 1247
		private ToolBar a;

		// Token: 0x040004E0 RID: 1248
		private ToolBarButton a;

		// Token: 0x040004E1 RID: 1249
		private ToolBarButton b;

		// Token: 0x040004E2 RID: 1250
		private OpenFileDialog a;

		// Token: 0x040004E3 RID: 1251
		private TreeView a;

		// Token: 0x040004E4 RID: 1252
		private Splitter a;

		// Token: 0x040004E5 RID: 1253
		private Panel a;

		// Token: 0x040004E6 RID: 1254
		private Button a;

		// Token: 0x040004E7 RID: 1255
		private PropertyGrid a;

		// Token: 0x040004E8 RID: 1256
		private Button b;

		// Token: 0x040004E9 RID: 1257
		private Button c;

		// Token: 0x040004EA RID: 1258
		private Button d;

		// Token: 0x040004EB RID: 1259
		private Button e;

		// Token: 0x040004EC RID: 1260
		private Button f;

		// Token: 0x040004ED RID: 1261
		private IContainer a;

		// Token: 0x040004EE RID: 1262
		private Ribbon a;

		// Token: 0x040004EF RID: 1263
		private RibbonStatusBar a;

		// Token: 0x040004F0 RID: 1264
		private static object a = new object();

		// Token: 0x040004F1 RID: 1265
		private EventHandler a;

		// Token: 0x040004F2 RID: 1266
		private EventHandler b;
	}
}
