using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Resources;
using System.Windows.Forms;

namespace Janus.Windows.TimeLine.Design.Designer
{
	// Token: 0x0200008C RID: 140
	internal class JNSAL : UserControl, JNSS
	{
		// Token: 0x06000A65 RID: 2661 RVA: 0x0003F314 File Offset: 0x0003D514
		internal JNSAL()
		{
			this.a();
		}

		// Token: 0x06000A66 RID: 2662 RVA: 0x0003F322 File Offset: 0x0003D522
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.a != null)
			{
				this.a.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000A67 RID: 2663 RVA: 0x0003F344 File Offset: 0x0003D544
		private void a()
		{
			this.a = new Container();
			ResourceManager resourceManager = new ResourceManager(typeof(JNSAL));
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
			this.a.DefaultExt = global::a.a("ᓡᓖᓕ");
			this.a.Filter = global::a.a("ᒽᓒᓖᓎᒵᓒᓗᓎᒉᒵᓊᓢᓘᓞᓝᒉᒯᓒᓕᓎᓜᒉᒑᒓᒗᓡᓖᓕᒒᓥᒓᒗᓡᓖᓕᓥᒪᓕᓕᒉᒯᓒᓕᓎᓜᓥᒓᒗᒓ");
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
			this.a.Filter = global::a.a("ᒽᓒᓖᓎᒵᓒᓗᓎᒉᒵᓊᓢᓘᓞᓝᒉᒯᓒᓕᓎᓜᒉᒑᒓᒗᓡᓖᓕᒒᓥᒓᒗᓡᓖᓕᓥᒪᓕᓕᒉᒯᓒᓕᓎᓜᓥᒓᒗᒓ");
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

		// Token: 0x17000218 RID: 536
		// (get) Token: 0x06000A68 RID: 2664 RVA: 0x0003FD21 File Offset: 0x0003DF21
		// (set) Token: 0x06000A69 RID: 2665 RVA: 0x0003FD29 File Offset: 0x0003DF29
		TimeLine JNSS.TimeLine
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

		// Token: 0x06000A6A RID: 2666 RVA: 0x0003FD41 File Offset: 0x0003DF41
		bool JNSS.CommitChanges()
		{
			return true;
		}

		// Token: 0x06000A6B RID: 2667 RVA: 0x0003FD44 File Offset: 0x0003DF44
		void JNSS.Unload()
		{
		}

		// Token: 0x06000A6C RID: 2668 RVA: 0x0003FD48 File Offset: 0x0003DF48
		private void b()
		{
			this.a.Nodes.Clear();
			if (this.a.CurrentLayout == null)
			{
				TimeLineLayout layout = this.a.GetLayout();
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
				TimeLineLayout a_ = (TimeLineLayout)obj;
				this.a.Nodes.Add(this.a(a_));
			}
			if (this.a.CurrentLayout != null)
			{
				this.b(this.a.CurrentLayout);
			}
			this.a.Focus();
			this.c();
		}

		// Token: 0x06000A6D RID: 2669 RVA: 0x0003FE64 File Offset: 0x0003E064
		private TreeNode a(TimeLineLayout A_1)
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
				TimeLineLayout a_ = (TimeLineLayout)obj;
				treeNode.Nodes.Add(this.a(a_));
			}
			treeNode.Expand();
			return treeNode;
		}

		// Token: 0x06000A6E RID: 2670 RVA: 0x0003FF70 File Offset: 0x0003E170
		private void a(object A_1, EventArgs A_2)
		{
			if (this.a.SelectedNode != null)
			{
				TreeNode selectedNode = this.a.SelectedNode;
				TimeLineLayout timeLineLayout = (TimeLineLayout)selectedNode.Tag;
				if (timeLineLayout.a() != null)
				{
					timeLineLayout.a().Remove(timeLineLayout);
				}
				this.b();
				this.c();
			}
		}

		// Token: 0x06000A6F RID: 2671 RVA: 0x0003FFC4 File Offset: 0x0003E1C4
		private void b(object A_1, EventArgs A_2)
		{
			JNSJ jnsj = new JNSJ();
			jnsj.a(global::a.a(""));
			if (jnsj.ShowDialog() == DialogResult.OK)
			{
				TimeLineLayout layout = this.a.GetLayout();
				this.a.Layouts.Add(layout);
				try
				{
					layout.Key = jnsj.a();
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
			jnsj.Dispose();
		}

		// Token: 0x06000A70 RID: 2672 RVA: 0x00040094 File Offset: 0x0003E294
		private void a(object A_1, KeyEventArgs A_2)
		{
			if (A_2.KeyCode == Keys.Delete)
			{
				this.a(null, EventArgs.Empty);
			}
		}

		// Token: 0x06000A71 RID: 2673 RVA: 0x000400AC File Offset: 0x0003E2AC
		private void c(object A_1, EventArgs A_2)
		{
			try
			{
				TreeNode selectedNode = this.a.SelectedNode;
				if (selectedNode != null)
				{
					TimeLineLayout timeLineLayout = (TimeLineLayout)selectedNode.Tag;
					if (timeLineLayout == this.a.CurrentLayout)
					{
						timeLineLayout.Update();
					}
					TimeLineLayout timeLineLayout2 = timeLineLayout.CloneLayout(true);
					timeLineLayout2.Key = global::a.a("ᒬᓘᓙᓢᒸᓏ") + timeLineLayout.Key;
					if (timeLineLayout.a() != null)
					{
						if (timeLineLayout.a().Contains(timeLineLayout2.Key))
						{
							int num = 1;
							while (timeLineLayout.a().Contains(timeLineLayout2.Key + num))
							{
								num++;
							}
							timeLineLayout2.Key += num;
						}
						timeLineLayout.a().Add(timeLineLayout2);
					}
					this.a.CurrentLayout = timeLineLayout2;
					this.b();
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.ToString());
			}
		}

		// Token: 0x06000A72 RID: 2674 RVA: 0x000401A8 File Offset: 0x0003E3A8
		private void d(object A_1, EventArgs A_2)
		{
			try
			{
				TreeNode selectedNode = this.a.SelectedNode;
				if (selectedNode != null)
				{
					TimeLineLayout timeLineLayout = (TimeLineLayout)selectedNode.Tag;
					if (timeLineLayout.a() == null)
					{
						this.a(EventArgs.Empty);
					}
					else
					{
						if (this.a.CurrentLayout == null)
						{
							if (MessageBox.Show(global::a.a("ᓂᓘᓞᒉᓊᓛᓎᒉᓊᓋᓘᓞᓝᒉᓝᓘᒉᓜᓎᓕᓎᓌᓝᒉᓊᒉᓕᓊᓢᓘᓞᓝᒉᓝᓑᓊᓝᒉᓠᓒᓕᓕᒉᓘᓟᓎᓛᓠᓛᓒᓝᓎᒉᓊᓕᓕᒉᓝᓑᓎᒉᓜᓎᓝᓝᓒᓗᓐᓜᒉᓝᓑᓊᓝᒉᓢᓘᓞᒉᓖᓊᓢᒉᓑᓊᓟᓎᒉᓜᓎᓝᒉᓒᓗᒉᓝᓑᓎᒉᓌᓘᓗᓝᓛᓘᓕᒗᑳᑶᒽᓘᒉᓜᓊᓟᓎᒉᓝᓑᓎᒉᓌᓞᓛᓛᓎᓗᓝᒉᓕᓊᓢᓘᓞᓝᒉᓒᓗᒉᓝᓑᓎᒉᒵᓊᓢᓘᓞᓝᓜᒉᒬᓘᓕᓕᓎᓌᓝᓒᓘᓗᒉᓘᓏᒉᓝᓑᓎᒉᓌᓘᓗᓝᓛᓘᓕᒕᒉᓌᓊᓗᓌᓎᓕᒉᓝᓑᓒᓜᒉᓘᓙᓎᓛᓊᓝᓒᓘᓗᒉᓊᓗᓍᒉᓌᓕᓒᓌᓔᒉᓒᓗᒉᓝᓑᓎᒉᒐᒼᓊᓟᓎᒉᒬᓞᓛᓛᓎᓗᓝᒉᒵᓊᓢᓘᓞᓝᒐᒉᓋᓞᓝᓝᓘᓗᒗᑳᑶᒭᓘᒉᓢᓘᓞᒉᓠᓊᓗᓝᒉᓝᓘᒉᓌᓘᓗᓝᓒᓗᓞᓎᒨ"), global::a.a("ᒽᓒᓖᓎᒵᓒᓗᓎᒉᒬᓘᓗᓝᓛᓘᓕ"), MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation) == DialogResult.Cancel)
							{
								return;
							}
						}
						else
						{
							this.a.CurrentLayout.Update();
						}
						this.a.CurrentLayout = timeLineLayout;
						this.a(EventArgs.Empty);
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.ToString());
			}
		}

		// Token: 0x06000A73 RID: 2675 RVA: 0x0004025C File Offset: 0x0003E45C
		private void e(object A_1, EventArgs A_2)
		{
			if (this.f.Enabled)
			{
				this.d(this.f, EventArgs.Empty);
			}
		}

		// Token: 0x06000A74 RID: 2676 RVA: 0x0004027C File Offset: 0x0003E47C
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

		// Token: 0x06000A75 RID: 2677 RVA: 0x00040300 File Offset: 0x0003E500
		private void f(object A_1, EventArgs A_2)
		{
			TimeLineLayout timeLineLayout = new TimeLineLayout();
			int num = 1;
			while (this.a.Layouts.Contains(global::a.a("ᒵᓊᓢᓘᓞᓝ") + num))
			{
				num++;
			}
			timeLineLayout.Key = global::a.a("ᒵᓊᓢᓘᓞᓝ") + num;
			this.a.Layouts.Add(timeLineLayout);
			this.b();
			this.b(timeLineLayout);
		}

		// Token: 0x14000024 RID: 36
		// (add) Token: 0x06000A76 RID: 2678 RVA: 0x0004037B File Offset: 0x0003E57B
		// (remove) Token: 0x06000A77 RID: 2679 RVA: 0x0004038E File Offset: 0x0003E58E
		event EventHandler JNSS.SelectTab
		{
			add
			{
				base.Events.AddHandler(JNSAL.a, value);
			}
			remove
			{
				base.Events.RemoveHandler(JNSAL.a, value);
			}
		}

		// Token: 0x06000A78 RID: 2680 RVA: 0x000403A4 File Offset: 0x0003E5A4
		private void a(EventArgs A_1)
		{
			EventHandler eventHandler = base.Events[JNSAL.a] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, A_1);
			}
		}

		// Token: 0x06000A79 RID: 2681 RVA: 0x000403D4 File Offset: 0x0003E5D4
		private void a(object A_1, TreeViewEventArgs A_2)
		{
			if (this.a.SelectedNode == null || ((TimeLineLayout)this.a.SelectedNode.Tag).a() == null)
			{
				this.a.SelectedObject = null;
			}
			else
			{
				this.a.SelectedObject = this.a.SelectedNode.Tag;
			}
			this.c();
		}

		// Token: 0x06000A7A RID: 2682 RVA: 0x0004043C File Offset: 0x0003E63C
		private void c()
		{
			bool enabled = this.a.SelectedNode != null;
			this.f.Enabled = enabled;
			if (((TimeLineLayout)this.a.SelectedNode.Tag).a() != null)
			{
				this.d.Enabled = enabled;
				this.b.Enabled = enabled;
				this.a.Enabled = enabled;
				return;
			}
			this.d.Enabled = false;
			this.b.Enabled = false;
			this.a.Enabled = false;
		}

		// Token: 0x06000A7B RID: 2683 RVA: 0x000404CC File Offset: 0x0003E6CC
		private void g(object A_1, EventArgs A_2)
		{
			if (this.a.SelectedNode != null)
			{
				TimeLineLayout timeLineLayout = (TimeLineLayout)this.a.SelectedNode.Tag;
				TimeLineLayout timeLineLayout2 = new TimeLineLayout();
				timeLineLayout2.DataSource = timeLineLayout.DataSource;
				timeLineLayout2.DataMember = timeLineLayout.DataMember;
				int num = 1;
				while (timeLineLayout.ChildLayouts.Contains(global::a.a("ᒵᓊᓢᓘᓞᓝ") + num))
				{
					num++;
				}
				timeLineLayout2.Key = global::a.a("ᒵᓊᓢᓘᓞᓝ") + num;
				timeLineLayout.ChildLayouts.Add(timeLineLayout2);
				this.b();
				this.b(timeLineLayout2);
			}
		}

		// Token: 0x06000A7C RID: 2684 RVA: 0x0004057B File Offset: 0x0003E77B
		private void b(TimeLineLayout A_1)
		{
			this.a.SelectedNode = this.a(this.a.Nodes, A_1);
		}

		// Token: 0x06000A7D RID: 2685 RVA: 0x0004059C File Offset: 0x0003E79C
		private TreeNode a(TreeNodeCollection A_1, TimeLineLayout A_2)
		{
			foreach (object obj in A_1)
			{
				TreeNode treeNode = (TreeNode)obj;
				if ((TimeLineLayout)treeNode.Tag == A_2)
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

		// Token: 0x040004CA RID: 1226
		private ImageList a;

		// Token: 0x040004CB RID: 1227
		private SaveFileDialog a;

		// Token: 0x040004CC RID: 1228
		private ToolBar a;

		// Token: 0x040004CD RID: 1229
		private ToolBarButton a;

		// Token: 0x040004CE RID: 1230
		private ToolBarButton b;

		// Token: 0x040004CF RID: 1231
		private OpenFileDialog a;

		// Token: 0x040004D0 RID: 1232
		private TreeView a;

		// Token: 0x040004D1 RID: 1233
		private Splitter a;

		// Token: 0x040004D2 RID: 1234
		private Panel a;

		// Token: 0x040004D3 RID: 1235
		private Button a;

		// Token: 0x040004D4 RID: 1236
		private PropertyGrid a;

		// Token: 0x040004D5 RID: 1237
		private Button b;

		// Token: 0x040004D6 RID: 1238
		private Button c;

		// Token: 0x040004D7 RID: 1239
		private Button d;

		// Token: 0x040004D8 RID: 1240
		private Button e;

		// Token: 0x040004D9 RID: 1241
		private Button f;

		// Token: 0x040004DA RID: 1242
		private IContainer a;

		// Token: 0x040004DB RID: 1243
		private TimeLine a;

		// Token: 0x040004DC RID: 1244
		private static object a = new object();
	}
}
