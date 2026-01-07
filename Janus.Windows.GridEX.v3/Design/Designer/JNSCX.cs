using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace Janus.Windows.GridEX.Design.Designer
{
	// Token: 0x0200018E RID: 398
	internal class JNSCX : UserControl, JNSH
	{
		// Token: 0x06001B71 RID: 7025 RVA: 0x000A35F7 File Offset: 0x000A17F7
		internal JNSCX()
		{
			this.a();
		}

		// Token: 0x06001B72 RID: 7026 RVA: 0x000A3605 File Offset: 0x000A1805
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.a != null)
			{
				this.a.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06001B73 RID: 7027 RVA: 0x000A3624 File Offset: 0x000A1824
		private void a()
		{
			this.a = new Container();
			ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(JNSCX));
			this.a = new ImageList(this.a);
			this.a = new SaveFileDialog();
			this.a = new ToolBar();
			this.a = new ToolBarButton();
			this.b = new ToolBarButton();
			this.a = new OpenFileDialog();
			this.a = new TreeView();
			this.a = new Splitter();
			this.a = new Panel();
			this.a = new PropertyGrid();
			this.b = new ToolBar();
			this.c = new ToolBarButton();
			this.d = new ToolBarButton();
			this.e = new ToolBarButton();
			this.f = new ToolBarButton();
			this.g = new ToolBarButton();
			this.h = new ToolBarButton();
			this.a.SuspendLayout();
			base.SuspendLayout();
			this.a.ImageStream = (ImageListStreamer)componentResourceManager.GetObject(global::a.a("ᓒᓌᓘᓗᓜᒗᒲᓖᓊᓐᓎᒼᓝᓛᓎᓊᓖ"));
			this.a.TransparentColor = Color.Magenta;
			this.a.Images.SetKeyName(0, global::a.a(""));
			this.a.Images.SetKeyName(1, global::a.a(""));
			this.a.Images.SetKeyName(2, global::a.a(""));
			this.a.Images.SetKeyName(3, global::a.a(""));
			this.a.Images.SetKeyName(4, global::a.a("ᒬᓕᓎᓊᓛᒗᓋᓖᓙ"));
			this.a.Images.SetKeyName(5, global::a.a("ᒷᓎᓠᒲᓝᓎᓖᒗᓒᓌᓘ"));
			this.a.CreatePrompt = true;
			this.a.DefaultExt = global::a.a("ᓐᓡᓕ");
			this.a.Filter = global::a.a("ᒰᓛᓒᓍᒮᓁᒉᒵᓊᓢᓘᓞᓝᒉᒯᓒᓕᓎᓜᒉᒑᒓᒗᓐᓡᓕᒒᓥᒓᒗᓐᓡᓕᓥᒪᓕᓕᒉᒯᓒᓕᓎᓜᓥᒓᒗᒓ");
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
			this.a.Size = new Size(645, 26);
			this.a.TabIndex = 13;
			this.a.TextAlign = ToolBarTextAlign.Right;
			this.a.Wrappable = false;
			this.a.ButtonClick += this.a;
			this.a.ImageIndex = 0;
			this.a.Name = global::a.a("ᓕᓘᓊᓍᒵᓊᓢᓘᓞᓝ");
			this.a.Text = global::a.a("ᒵᓘᓊᓍᒉᒵᓊᓢᓘᓞᓝᒉᒯᓒᓕᓎᒗᒗᒗ");
			this.b.ImageIndex = 1;
			this.b.Name = global::a.a("ᓜᓊᓟᓎᒵᓊᓢᓘᓞᓝ");
			this.b.Text = global::a.a("ᒼᓊᓟᓎᒉᒵᓊᓢᓘᓞᓝᒉᒯᓒᓕᓎᒉᒪᓜᒗᒗᒗ");
			this.a.AddExtension = false;
			this.a.Filter = global::a.a("ᒰᓛᓒᓍᒮᓁᒉᒵᓊᓢᓘᓞᓝᒉᒯᓒᓕᓎᓜᒉᒑᒓᒗᓐᓡᓕᒒᓥᒓᒗᓐᓡᓕᓥᒪᓕᓕᒉᒯᓒᓕᓎᓜᓥᒓᒗᒓ");
			this.a.Dock = DockStyle.Left;
			this.a.FullRowSelect = true;
			this.a.HideSelection = false;
			this.a.ImageIndex = 0;
			this.a.ImageList = this.a;
			this.a.Location = new Point(2, 28);
			this.a.Name = global::a.a("ᓕᓊᓢᓘᓞᓝᒽᓛᓎᓎ");
			this.a.SelectedImageIndex = 0;
			this.a.Size = new Size(272, 287);
			this.a.TabIndex = 14;
			this.a.DoubleClick += this.a;
			this.a.AfterSelect += this.a;
			this.a.BackColor = SystemColors.Menu;
			this.a.Location = new Point(274, 28);
			this.a.Name = global::a.a("ᓜᓙᓕᓒᓝᓝᓎᓛᒚ");
			this.a.Size = new Size(4, 287);
			this.a.TabIndex = 23;
			this.a.TabStop = false;
			this.a.Controls.Add(this.a);
			this.a.Controls.Add(this.b);
			this.a.Dock = DockStyle.Fill;
			this.a.Location = new Point(278, 28);
			this.a.Name = global::a.a("ᓙᓊᓗᓎᓕᒚ");
			this.a.Size = new Size(369, 287);
			this.a.TabIndex = 24;
			this.a.Dock = DockStyle.Fill;
			this.a.HelpVisible = false;
			this.a.LineColor = SystemColors.ControlLight;
			this.a.Location = new Point(0, 0);
			this.a.Name = global::a.a("ᓕᓊᓢᓘᓞᓝᒹᓛᓘᓙᓎᓛᓝᓒᓎᓜ");
			this.a.PropertySort = PropertySort.Alphabetical;
			this.a.Size = new Size(237, 287);
			this.a.TabIndex = 28;
			this.a.ToolbarVisible = false;
			this.a.PropertyValueChanged += this.a;
			this.b.Appearance = ToolBarAppearance.Flat;
			this.b.AutoSize = false;
			this.b.Buttons.AddRange(new ToolBarButton[]
			{
				this.c,
				this.d,
				this.e,
				this.f,
				this.g,
				this.h
			});
			this.b.ButtonSize = new Size(124, 22);
			this.b.Divider = false;
			this.b.Dock = DockStyle.Right;
			this.b.DropDownArrows = true;
			this.b.ImageList = this.a;
			this.b.Location = new Point(237, 0);
			this.b.Name = global::a.a("ᓝᓋᒬᓘᓖᓖᓊᓗᓍᓜ");
			this.b.Padding = new Padding(2, 0, 0, 0);
			this.b.ShowToolTips = true;
			this.b.Size = new Size(132, 287);
			this.b.TabIndex = 30;
			this.b.TextAlign = ToolBarTextAlign.Right;
			this.b.ButtonClick += this.b;
			this.c.Name = global::a.a("ᓝᓋᓋᒼᓊᓟᓎᒬᓞᓛᓛᓎᓗᓝᒵᓊᓢᓘᓞᓝ");
			this.c.Text = global::a.a("ᒼᓊᓟᓎᒉᒬᓞᓛᓛᓎᓗᓝᒉᒵᓊᓢᓘᓞᓝ");
			this.d.Name = global::a.a("ᓝᓋᓋᒷᓎᓠᒵᓊᓢᓘᓞᓝ");
			this.d.Text = global::a.a("ᒷᓎᓠᒉᒵᓊᓢᓘᓞᓝ");
			this.e.Name = global::a.a("ᓝᓋᓋᒪᓍᓍᒬᓑᓒᓕᓍᒵᓊᓢᓘᓞᓝ");
			this.e.Text = global::a.a("ᒪᓍᓍᒉᒬᓑᓒᓕᓍᒉᒵᓊᓢᓘᓞᓝ");
			this.f.Name = global::a.a("ᓝᓋᓋᒬᓘᓙᓢᒵᓊᓢᓘᓞᓝ");
			this.f.Text = global::a.a("ᒬᓘᓙᓢᒉᒵᓊᓢᓘᓞᓝᒗᒗᒗ");
			this.g.ImageKey = global::a.a("ᒬᓕᓎᓊᓛᒗᓋᓖᓙ");
			this.g.Name = global::a.a("ᓝᓋᓋᒭᓎᓕᓎᓝᓎ");
			this.g.Text = global::a.a("ᒭᓎᓕᓎᓝᓎ");
			this.h.Name = global::a.a("ᓝᓋᓋᒶᓘᓍᓒᓏᓢ");
			this.h.Text = global::a.a("ᒶᓘᓍᓒᓏᓢᒗᒗᒗ");
			base.Controls.Add(this.a);
			base.Controls.Add(this.a);
			base.Controls.Add(this.a);
			base.Controls.Add(this.a);
			this.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			base.Name = global::a.a("ᒵᓊᓢᓘᓞᓝᒽᓛᓎᓎᒹᓊᓐᓎ");
			base.Padding = new Padding(2);
			base.Size = new Size(649, 317);
			this.a.ResumeLayout(false);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x17000513 RID: 1299
		// (get) Token: 0x06001B74 RID: 7028 RVA: 0x000A3F12 File Offset: 0x000A2112
		// (set) Token: 0x06001B75 RID: 7029 RVA: 0x000A3F1A File Offset: 0x000A211A
		GridEX JNSH.GridEX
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

		// Token: 0x06001B76 RID: 7030 RVA: 0x000A3F32 File Offset: 0x000A2132
		void JNSH.Unload()
		{
		}

		// Token: 0x06001B77 RID: 7031 RVA: 0x000A3F34 File Offset: 0x000A2134
		bool JNSH.CommitChanges()
		{
			return true;
		}

		// Token: 0x06001B78 RID: 7032 RVA: 0x000A3F38 File Offset: 0x000A2138
		private void b()
		{
			this.a.Nodes.Clear();
			if (this.a.CurrentLayout == null)
			{
				GridEXLayout layout = this.a.GetLayout();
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
				GridEXLayout a_ = (GridEXLayout)obj;
				this.a.Nodes.Add(this.a(a_));
			}
			if (this.a.CurrentLayout != null)
			{
				this.b(this.a.CurrentLayout);
			}
			this.a.Focus();
			this.h();
		}

		// Token: 0x06001B79 RID: 7033 RVA: 0x000A4054 File Offset: 0x000A2254
		private TreeNode a(GridEXLayout A_1)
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
			if (A_1.b)
			{
				treeNode.SelectedImageIndex = 3;
				treeNode.ImageIndex = 3;
			}
			treeNode.Tag = A_1;
			foreach (object obj in A_1.ChildLayouts)
			{
				GridEXLayout a_ = (GridEXLayout)obj;
				treeNode.Nodes.Add(this.a(a_));
			}
			treeNode.Expand();
			return treeNode;
		}

		// Token: 0x06001B7A RID: 7034 RVA: 0x000A4160 File Offset: 0x000A2360
		private void c()
		{
			if (this.a.SelectedNode != null)
			{
				TreeNode selectedNode = this.a.SelectedNode;
				GridEXLayout gridEXLayout = (GridEXLayout)selectedNode.Tag;
				if (gridEXLayout.a() != null)
				{
					gridEXLayout.a().Remove(gridEXLayout);
				}
				this.b();
				this.h();
				this.OnDataChanged(EventArgs.Empty);
			}
		}

		// Token: 0x14000069 RID: 105
		// (add) Token: 0x06001B7B RID: 7035 RVA: 0x000A41BD File Offset: 0x000A23BD
		// (remove) Token: 0x06001B7C RID: 7036 RVA: 0x000A41D6 File Offset: 0x000A23D6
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

		// Token: 0x06001B7D RID: 7037 RVA: 0x000A41EF File Offset: 0x000A23EF
		protected virtual void OnDataChanged(EventArgs e)
		{
			if (this.a != null)
			{
				this.a(this, e);
			}
		}

		// Token: 0x06001B7E RID: 7038 RVA: 0x000A4208 File Offset: 0x000A2408
		private void d()
		{
			JNSEO jnseo = new JNSEO();
			jnseo.a(global::a.a(""));
			if (jnseo.ShowDialog() == DialogResult.OK)
			{
				GridEXLayout layout = this.a.GetLayout();
				this.a.Layouts.Add(layout);
				try
				{
					layout.Key = jnseo.a();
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
				this.OnDataChanged(EventArgs.Empty);
			}
			jnseo.Dispose();
		}

		// Token: 0x06001B7F RID: 7039 RVA: 0x000A42E4 File Offset: 0x000A24E4
		private void a(object A_1, KeyEventArgs A_2)
		{
			if (A_2.KeyCode == Keys.Delete)
			{
				this.c();
			}
		}

		// Token: 0x06001B80 RID: 7040 RVA: 0x000A42F8 File Offset: 0x000A24F8
		private void e()
		{
			try
			{
				TreeNode selectedNode = this.a.SelectedNode;
				if (selectedNode != null)
				{
					GridEXLayout gridEXLayout = (GridEXLayout)selectedNode.Tag;
					if (gridEXLayout == this.a.CurrentLayout)
					{
						gridEXLayout.Update();
					}
					GridEXLayout gridEXLayout2 = gridEXLayout.CloneLayout(true);
					gridEXLayout2.Key = global::a.a("ᒬᓘᓙᓢᒸᓏ") + gridEXLayout.Key;
					if (gridEXLayout.a().Contains(gridEXLayout2.Key))
					{
						int num = 1;
						while (gridEXLayout.a().Contains(gridEXLayout2.Key + num))
						{
							num++;
						}
						gridEXLayout2.Key += num;
					}
					gridEXLayout.a().Add(gridEXLayout2);
					this.a.CurrentLayout = gridEXLayout2;
					this.b();
					this.OnDataChanged(EventArgs.Empty);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.ToString());
			}
		}

		// Token: 0x06001B81 RID: 7041 RVA: 0x000A43F8 File Offset: 0x000A25F8
		private void f()
		{
			try
			{
				TreeNode selectedNode = this.a.SelectedNode;
				if (selectedNode != null)
				{
					GridEXLayout gridEXLayout = (GridEXLayout)selectedNode.Tag;
					if (gridEXLayout.a() == null)
					{
						this.a(EventArgs.Empty);
					}
					else
					{
						if (this.a.CurrentLayout == null)
						{
							if (MessageBox.Show(global::a.a("ᓂᓘᓞᒉᓊᓛᓎᒉᓊᓋᓘᓞᓝᒉᓝᓘᒉᓜᓎᓕᓎᓌᓝᒉᓊᒉᓕᓊᓢᓘᓞᓝᒉᓝᓑᓊᓝᒉᓠᓒᓕᓕᒉᓘᓟᓎᓛᓠᓛᓒᓝᓎᒉᓊᓕᓕᒉᓝᓑᓎᒉᓜᓎᓝᓝᓒᓗᓐᓜᒉᓝᓑᓊᓝᒉᓢᓘᓞᒉᓖᓊᓢᒉᓑᓊᓟᓎᒉᓜᓎᓝᒉᓒᓗᒉᓝᓑᓎᒉᓌᓘᓗᓝᓛᓘᓕᒗᑳᑶᒽᓘᒉᓜᓊᓟᓎᒉᓝᓑᓎᒉᓌᓞᓛᓛᓎᓗᓝᒉᓕᓊᓢᓘᓞᓝᒉᓒᓗᒉᓝᓑᓎᒉᒵᓊᓢᓘᓞᓝᓜᒉᒬᓘᓕᓕᓎᓌᓝᓒᓘᓗᒉᓘᓏᒉᓝᓑᓎᒉᓌᓘᓗᓝᓛᓘᓕᒕᒉᓌᓊᓗᓌᓎᓕᒉᓝᓑᓒᓜᒉᓘᓙᓎᓛᓊᓝᓒᓘᓗᒉᓊᓗᓍᒉᓌᓕᓒᓌᓔᒉᓒᓗᒉᓝᓑᓎᒉᒐᒼᓊᓟᓎᒉᒬᓞᓛᓛᓎᓗᓝᒉᒵᓊᓢᓘᓞᓝᒐᒉᓋᓞᓝᓝᓘᓗᒗᑳᑶᒭᓘᒉᓢᓘᓞᒉᓠᓊᓗᓝᒉᓝᓘᒉᓌᓘᓗᓝᓒᓗᓞᓎᒨ"), global::a.a("ᒰᓛᓒᓍᒮᓁᒉᒬᓘᓗᓝᓛᓘᓕ"), MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation) == DialogResult.Cancel)
							{
								return;
							}
							this.OnDataChanged(EventArgs.Empty);
						}
						else
						{
							this.a.CurrentLayout.Update();
						}
						if (this.a.CurrentLayout != gridEXLayout)
						{
							this.OnDataChanged(EventArgs.Empty);
						}
						this.a.CurrentLayout = gridEXLayout;
						this.a(EventArgs.Empty);
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.ToString());
			}
		}

		// Token: 0x06001B82 RID: 7042 RVA: 0x000A44D4 File Offset: 0x000A26D4
		private void a(object A_1, EventArgs A_2)
		{
			if (this.h.Enabled)
			{
				this.f();
			}
		}

		// Token: 0x06001B83 RID: 7043 RVA: 0x000A44EC File Offset: 0x000A26EC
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
				stream2.Close();
				this.OnDataChanged(EventArgs.Empty);
			}
		}

		// Token: 0x06001B84 RID: 7044 RVA: 0x000A4588 File Offset: 0x000A2788
		private void g()
		{
			GridEXLayout gridEXLayout = new GridEXLayout();
			int num = 1;
			while (this.a.Layouts.Contains(global::a.a("ᒵᓊᓢᓘᓞᓝ") + num))
			{
				num++;
			}
			gridEXLayout.Key = global::a.a("ᒵᓊᓢᓘᓞᓝ") + num;
			this.a.Layouts.Add(gridEXLayout);
			this.b();
			this.b(gridEXLayout);
			this.OnDataChanged(EventArgs.Empty);
		}

		// Token: 0x1400006A RID: 106
		// (add) Token: 0x06001B85 RID: 7045 RVA: 0x000A460E File Offset: 0x000A280E
		// (remove) Token: 0x06001B86 RID: 7046 RVA: 0x000A4621 File Offset: 0x000A2821
		event EventHandler JNSH.SelectTab
		{
			add
			{
				base.Events.AddHandler(JNSCX.a, value);
			}
			remove
			{
				base.Events.RemoveHandler(JNSCX.a, value);
			}
		}

		// Token: 0x06001B87 RID: 7047 RVA: 0x000A4634 File Offset: 0x000A2834
		private void a(EventArgs A_1)
		{
			EventHandler eventHandler = base.Events[JNSCX.a] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, A_1);
			}
		}

		// Token: 0x06001B88 RID: 7048 RVA: 0x000A4664 File Offset: 0x000A2864
		private void a(object A_1, TreeViewEventArgs A_2)
		{
			if (this.a.SelectedNode == null || ((GridEXLayout)this.a.SelectedNode.Tag).a() == null)
			{
				this.a.SelectedObject = null;
			}
			else
			{
				this.a.SelectedObject = this.a.SelectedNode.Tag;
			}
			this.h();
		}

		// Token: 0x06001B89 RID: 7049 RVA: 0x000A46CC File Offset: 0x000A28CC
		private void h()
		{
			bool flag = this.a.SelectedNode != null;
			this.f.Enabled = flag;
			this.h.Enabled = flag;
			this.g.Enabled = (flag && ((GridEXLayout)this.a.SelectedNode.Tag).a() != null);
			this.e.Enabled = flag;
		}

		// Token: 0x06001B8A RID: 7050 RVA: 0x000A4740 File Offset: 0x000A2940
		private void i()
		{
			if (this.a.SelectedNode != null)
			{
				GridEXLayout gridEXLayout = (GridEXLayout)this.a.SelectedNode.Tag;
				GridEXLayout gridEXLayout2 = new GridEXLayout();
				gridEXLayout2.DataSource = gridEXLayout.DataSource;
				gridEXLayout2.DataMember = gridEXLayout.DataMember;
				int num = 1;
				while (gridEXLayout.ChildLayouts.Contains(global::a.a("ᒵᓊᓢᓘᓞᓝ") + num))
				{
					num++;
				}
				gridEXLayout2.Key = global::a.a("ᒵᓊᓢᓘᓞᓝ") + num;
				gridEXLayout.ChildLayouts.Add(gridEXLayout2);
				this.b();
				this.b(gridEXLayout2);
				this.OnDataChanged(EventArgs.Empty);
			}
		}

		// Token: 0x06001B8B RID: 7051 RVA: 0x000A47FA File Offset: 0x000A29FA
		private void b(GridEXLayout A_1)
		{
			this.a.SelectedNode = this.a(this.a.Nodes, A_1);
		}

		// Token: 0x06001B8C RID: 7052 RVA: 0x000A481C File Offset: 0x000A2A1C
		private TreeNode a(TreeNodeCollection A_1, GridEXLayout A_2)
		{
			foreach (object obj in A_1)
			{
				TreeNode treeNode = (TreeNode)obj;
				if ((GridEXLayout)treeNode.Tag == A_2)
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

		// Token: 0x06001B8D RID: 7053 RVA: 0x000A4898 File Offset: 0x000A2A98
		private void a(object A_1, PropertyValueChangedEventArgs A_2)
		{
			this.OnDataChanged(EventArgs.Empty);
		}

		// Token: 0x06001B8E RID: 7054 RVA: 0x000A48A8 File Offset: 0x000A2AA8
		private void b(object A_1, ToolBarButtonClickEventArgs A_2)
		{
			if (A_2.Button == this.e)
			{
				this.i();
				return;
			}
			if (A_2.Button == this.f)
			{
				this.e();
				return;
			}
			if (A_2.Button == this.g)
			{
				this.c();
				return;
			}
			if (A_2.Button == this.h)
			{
				this.f();
				return;
			}
			if (A_2.Button == this.d)
			{
				this.g();
				return;
			}
			if (A_2.Button == this.c)
			{
				this.d();
			}
		}

		// Token: 0x04000B7A RID: 2938
		private ImageList a;

		// Token: 0x04000B7B RID: 2939
		private SaveFileDialog a;

		// Token: 0x04000B7C RID: 2940
		private ToolBar a;

		// Token: 0x04000B7D RID: 2941
		private ToolBarButton a;

		// Token: 0x04000B7E RID: 2942
		private ToolBarButton b;

		// Token: 0x04000B7F RID: 2943
		private OpenFileDialog a;

		// Token: 0x04000B80 RID: 2944
		private TreeView a;

		// Token: 0x04000B81 RID: 2945
		private Splitter a;

		// Token: 0x04000B82 RID: 2946
		private Panel a;

		// Token: 0x04000B83 RID: 2947
		private PropertyGrid a;

		// Token: 0x04000B84 RID: 2948
		private ToolBar b;

		// Token: 0x04000B85 RID: 2949
		private ToolBarButton c;

		// Token: 0x04000B86 RID: 2950
		private ToolBarButton d;

		// Token: 0x04000B87 RID: 2951
		private ToolBarButton e;

		// Token: 0x04000B88 RID: 2952
		private ToolBarButton f;

		// Token: 0x04000B89 RID: 2953
		private ToolBarButton g;

		// Token: 0x04000B8A RID: 2954
		private ToolBarButton h;

		// Token: 0x04000B8B RID: 2955
		private IContainer a;

		// Token: 0x04000B8C RID: 2956
		private GridEX a;

		// Token: 0x04000B8D RID: 2957
		private EventHandler a;

		// Token: 0x04000B8E RID: 2958
		private static object a = new object();
	}
}
