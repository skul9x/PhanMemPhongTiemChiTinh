using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Janus.Windows.Schedule.Design
{
	// Token: 0x0200005A RID: 90
	internal class JNSAG : UserControl, JNSR
	{
		// Token: 0x06000997 RID: 2455 RVA: 0x000495E0 File Offset: 0x000477E0
		internal JNSAG()
		{
			this.a();
		}

		// Token: 0x06000998 RID: 2456 RVA: 0x000495EE File Offset: 0x000477EE
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.a != null)
			{
				this.a.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000999 RID: 2457 RVA: 0x00049610 File Offset: 0x00047810
		private void a()
		{
			this.a = new Container();
			ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(JNSAG));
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
			this.a.ImageStream = (ImageListStreamer)componentResourceManager.GetObject(global::a.a("ᓒᓌᓘᓗᓜᒗᒲᓖᓊᓐᓎᒼᓝᓛᓎᓊᓖ"));
			this.a.Images.SetKeyName(0, global::a.a(""));
			this.a.Images.SetKeyName(1, global::a.a(""));
			this.a.Images.SetKeyName(2, global::a.a(""));
			this.a.Images.SetKeyName(3, global::a.a(""));
			this.a.CreatePrompt = true;
			this.a.DefaultExt = global::a.a("ᓡᓖᓕ");
			this.a.Filter = global::a.a("ᒼᓌᓑᓎᓍᓞᓕᓎᒉᒵᓊᓢᓘᓞᓝᒉᒯᓒᓕᓎᓜᒉᒑᒓᒗᓡᓖᓕᒒᓥᒓᒗᓡᓖᓕᓥᒪᓕᓕᒉᒯᓒᓕᓎᓜᓥᒓᒗᒓ");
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
			this.a.Filter = global::a.a("ᒼᓌᓑᓎᓍᓞᓕᓎᒉᒵᓊᓢᓘᓞᓝᒉᒯᓒᓕᓎᓜᒉᒑᒓᒗᓡᓖᓕᒒᓥᒓᒗᓡᓖᓕᓥᒪᓕᓕᒉᒯᓒᓕᓎᓜᓥᒓᒗᒓ");
			this.a.BorderStyle = BorderStyle.None;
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
			this.a.DoubleClick += this.e;
			this.a.AfterSelect += this.a;
			this.a.Location = new Point(274, 28);
			this.a.Name = global::a.a("ᓜᓙᓕᓒᓝᓝᓎᓛᒚ");
			this.a.Size = new Size(4, 287);
			this.a.TabIndex = 23;
			this.a.TabStop = false;
			this.a.Controls.Add(this.a);
			this.a.Controls.Add(this.a);
			this.a.Controls.Add(this.b);
			this.a.Controls.Add(this.c);
			this.a.Controls.Add(this.d);
			this.a.Controls.Add(this.e);
			this.a.Controls.Add(this.f);
			this.a.Dock = DockStyle.Fill;
			this.a.Location = new Point(278, 28);
			this.a.Name = global::a.a("ᓙᓊᓗᓎᓕᒚ");
			this.a.Size = new Size(369, 287);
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
			this.a.HelpVisible = false;
			this.a.LineColor = SystemColors.ControlLight;
			this.a.Location = new Point(2, 0);
			this.a.Name = global::a.a("ᓕᓊᓢᓘᓞᓝᒹᓛᓘᓙᓎᓛᓝᓒᓎᓜ");
			this.a.PropertySort = PropertySort.Alphabetical;
			this.a.Size = new Size(233, 293);
			this.a.TabIndex = 28;
			this.a.ToolbarVisible = false;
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

		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x0600099A RID: 2458 RVA: 0x0004A074 File Offset: 0x00048274
		// (set) Token: 0x0600099B RID: 2459 RVA: 0x0004A07C File Offset: 0x0004827C
		Schedule JNSR.Schedule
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

		// Token: 0x0600099C RID: 2460 RVA: 0x0004A094 File Offset: 0x00048294
		bool JNSR.CommitChanges()
		{
			return true;
		}

		// Token: 0x0600099D RID: 2461 RVA: 0x0004A097 File Offset: 0x00048297
		void JNSR.Unload()
		{
		}

		// Token: 0x0600099E RID: 2462 RVA: 0x0004A09C File Offset: 0x0004829C
		private void b()
		{
			this.a.Nodes.Clear();
			if (this.a.CurrentLayout == null)
			{
				ScheduleLayout layout = this.a.GetLayout();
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
				ScheduleLayout a_ = (ScheduleLayout)obj;
				this.a.Nodes.Add(this.a(a_));
			}
			if (this.a.CurrentLayout != null)
			{
				this.b(this.a.CurrentLayout);
			}
			this.a.Focus();
			this.c();
		}

		// Token: 0x0600099F RID: 2463 RVA: 0x0004A1B8 File Offset: 0x000483B8
		private TreeNode a(ScheduleLayout A_1)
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
				ScheduleLayout a_ = (ScheduleLayout)obj;
				treeNode.Nodes.Add(this.a(a_));
			}
			treeNode.Expand();
			return treeNode;
		}

		// Token: 0x060009A0 RID: 2464 RVA: 0x0004A2C4 File Offset: 0x000484C4
		private void a(object A_1, EventArgs A_2)
		{
			if (this.a.SelectedNode != null)
			{
				TreeNode selectedNode = this.a.SelectedNode;
				ScheduleLayout scheduleLayout = (ScheduleLayout)selectedNode.Tag;
				if (scheduleLayout.a() != null)
				{
					scheduleLayout.a().Remove(scheduleLayout);
				}
				this.b();
				this.c();
			}
		}

		// Token: 0x060009A1 RID: 2465 RVA: 0x0004A318 File Offset: 0x00048518
		private void b(object A_1, EventArgs A_2)
		{
			JNSB jnsb = new JNSB();
			jnsb.a(global::a.a(""));
			if (jnsb.ShowDialog() == DialogResult.OK)
			{
				ScheduleLayout layout = this.a.GetLayout();
				this.a.Layouts.Add(layout);
				try
				{
					layout.Key = jnsb.a();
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
			jnsb.Dispose();
		}

		// Token: 0x060009A2 RID: 2466 RVA: 0x0004A3E8 File Offset: 0x000485E8
		private void a(object A_1, KeyEventArgs A_2)
		{
			if (A_2.KeyCode == Keys.Delete)
			{
				this.a(null, EventArgs.Empty);
			}
		}

		// Token: 0x060009A3 RID: 2467 RVA: 0x0004A400 File Offset: 0x00048600
		private void c(object A_1, EventArgs A_2)
		{
			try
			{
				TreeNode selectedNode = this.a.SelectedNode;
				if (selectedNode != null)
				{
					ScheduleLayout scheduleLayout = (ScheduleLayout)selectedNode.Tag;
					if (scheduleLayout == this.a.CurrentLayout)
					{
						scheduleLayout.Update();
					}
					ScheduleLayout scheduleLayout2 = scheduleLayout.CloneLayout(true);
					scheduleLayout2.Key = global::a.a("ᒬᓘᓙᓢᒸᓏ") + scheduleLayout.Key;
					if (scheduleLayout.a() != null)
					{
						if (scheduleLayout.a().Contains(scheduleLayout2.Key))
						{
							int num = 1;
							while (scheduleLayout.a().Contains(scheduleLayout2.Key + num))
							{
								num++;
							}
							scheduleLayout2.Key += num;
						}
						scheduleLayout.a().Add(scheduleLayout2);
					}
					this.a.CurrentLayout = scheduleLayout2;
					this.b();
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.ToString());
			}
		}

		// Token: 0x060009A4 RID: 2468 RVA: 0x0004A4FC File Offset: 0x000486FC
		private void d(object A_1, EventArgs A_2)
		{
			try
			{
				TreeNode selectedNode = this.a.SelectedNode;
				if (selectedNode != null)
				{
					ScheduleLayout scheduleLayout = (ScheduleLayout)selectedNode.Tag;
					if (scheduleLayout.a() == null)
					{
						this.a(EventArgs.Empty);
					}
					else
					{
						if (this.a.CurrentLayout == null)
						{
							if (MessageBox.Show(global::a.a("ᓂᓘᓞᒉᓊᓛᓎᒉᓊᓋᓘᓞᓝᒉᓝᓘᒉᓜᓎᓕᓎᓌᓝᒉᓊᒉᓕᓊᓢᓘᓞᓝᒉᓝᓑᓊᓝᒉᓠᓒᓕᓕᒉᓘᓟᓎᓛᓠᓛᓒᓝᓎᒉᓊᓕᓕᒉᓝᓑᓎᒉᓜᓎᓝᓝᓒᓗᓐᓜᒉᓝᓑᓊᓝᒉᓢᓘᓞᒉᓖᓊᓢᒉᓑᓊᓟᓎᒉᓜᓎᓝᒉᓒᓗᒉᓝᓑᓎᒉᓌᓘᓗᓝᓛᓘᓕᒗᑳᒽᓘᒉᓜᓊᓟᓎᒉᓝᓑᓎᒉᓌᓞᓛᓛᓎᓗᓝᒉᓕᓊᓢᓘᓞᓝᒉᓒᓗᒉᓝᓑᓎᒉᒵᓊᓢᓘᓞᓝᓜᒉᒬᓘᓕᓕᓎᓌᓝᓒᓘᓗᒉᓘᓏᒉᓝᓑᓎᒉᓌᓘᓗᓝᓛᓘᓕᒕᒉᓌᓊᓗᓌᓎᓕᒉᓝᓑᓒᓜᒉᓘᓙᓎᓛᓊᓝᓒᓘᓗᒉᓊᓗᓍᒉᓌᓕᓒᓌᓔᒉᓒᓗᒉᓝᓑᓎᒉᒐᒼᓊᓟᓎᒉᒬᓞᓛᓛᓎᓗᓝᒉᒵᓊᓢᓘᓞᓝᒐᒉᓋᓞᓝᓝᓘᓗᒗᑳᒭᓘᒉᓢᓘᓞᒉᓠᓊᓗᓝᒉᓝᓘᒉᓌᓘᓗᓝᓒᓗᓞᓎᒨ"), global::a.a("ᒼᓌᓑᓎᓍᓞᓕᓎᒉᒬᓘᓗᓝᓛᓘᓕ"), MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation) == DialogResult.Cancel)
							{
								return;
							}
						}
						else
						{
							this.a.CurrentLayout.Update();
						}
						this.a.CurrentLayout = scheduleLayout;
						this.a(EventArgs.Empty);
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.ToString());
			}
		}

		// Token: 0x060009A5 RID: 2469 RVA: 0x0004A5B0 File Offset: 0x000487B0
		private void e(object A_1, EventArgs A_2)
		{
			if (this.f.Enabled)
			{
				this.d(this.f, EventArgs.Empty);
			}
		}

		// Token: 0x060009A6 RID: 2470 RVA: 0x0004A5D0 File Offset: 0x000487D0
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

		// Token: 0x060009A7 RID: 2471 RVA: 0x0004A654 File Offset: 0x00048854
		private void f(object A_1, EventArgs A_2)
		{
			ScheduleLayout scheduleLayout = new ScheduleLayout();
			int num = 1;
			while (this.a.Layouts.Contains(global::a.a("ᒵᓊᓢᓘᓞᓝ") + num))
			{
				num++;
			}
			scheduleLayout.Key = global::a.a("ᒵᓊᓢᓘᓞᓝ") + num;
			this.a.Layouts.Add(scheduleLayout);
			this.b();
			this.b(scheduleLayout);
		}

		// Token: 0x1400002C RID: 44
		// (add) Token: 0x060009A8 RID: 2472 RVA: 0x0004A6CF File Offset: 0x000488CF
		// (remove) Token: 0x060009A9 RID: 2473 RVA: 0x0004A6E2 File Offset: 0x000488E2
		event EventHandler JNSR.SelectTab
		{
			add
			{
				base.Events.AddHandler(JNSAG.a, value);
			}
			remove
			{
				base.Events.RemoveHandler(JNSAG.a, value);
			}
		}

		// Token: 0x060009AA RID: 2474 RVA: 0x0004A6F8 File Offset: 0x000488F8
		private void a(EventArgs A_1)
		{
			EventHandler eventHandler = base.Events[JNSAG.a] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, A_1);
			}
		}

		// Token: 0x060009AB RID: 2475 RVA: 0x0004A728 File Offset: 0x00048928
		private void a(object A_1, TreeViewEventArgs A_2)
		{
			if (this.a.SelectedNode == null || ((ScheduleLayout)this.a.SelectedNode.Tag).a() == null)
			{
				this.a.SelectedObject = null;
			}
			else
			{
				this.a.SelectedObject = this.a.SelectedNode.Tag;
			}
			this.c();
		}

		// Token: 0x060009AC RID: 2476 RVA: 0x0004A790 File Offset: 0x00048990
		private void c()
		{
			bool enabled = this.a.SelectedNode != null;
			this.f.Enabled = enabled;
			if (((ScheduleLayout)this.a.SelectedNode.Tag).a() != null)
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

		// Token: 0x060009AD RID: 2477 RVA: 0x0004A820 File Offset: 0x00048A20
		private void g(object A_1, EventArgs A_2)
		{
			if (this.a.SelectedNode != null)
			{
				ScheduleLayout scheduleLayout = (ScheduleLayout)this.a.SelectedNode.Tag;
				ScheduleLayout scheduleLayout2 = new ScheduleLayout();
				scheduleLayout2.DataSource = scheduleLayout.DataSource;
				scheduleLayout2.DataMember = scheduleLayout.DataMember;
				int num = 1;
				while (scheduleLayout.ChildLayouts.Contains(global::a.a("ᒵᓊᓢᓘᓞᓝ") + num))
				{
					num++;
				}
				scheduleLayout2.Key = global::a.a("ᒵᓊᓢᓘᓞᓝ") + num;
				scheduleLayout.ChildLayouts.Add(scheduleLayout2);
				this.b();
				this.b(scheduleLayout2);
			}
		}

		// Token: 0x060009AE RID: 2478 RVA: 0x0004A8CF File Offset: 0x00048ACF
		private void b(ScheduleLayout A_1)
		{
			this.a.SelectedNode = this.a(this.a.Nodes, A_1);
		}

		// Token: 0x060009AF RID: 2479 RVA: 0x0004A8F0 File Offset: 0x00048AF0
		private TreeNode a(TreeNodeCollection A_1, ScheduleLayout A_2)
		{
			foreach (object obj in A_1)
			{
				TreeNode treeNode = (TreeNode)obj;
				if ((ScheduleLayout)treeNode.Tag == A_2)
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

		// Token: 0x04000441 RID: 1089
		private ImageList a;

		// Token: 0x04000442 RID: 1090
		private SaveFileDialog a;

		// Token: 0x04000443 RID: 1091
		private ToolBar a;

		// Token: 0x04000444 RID: 1092
		private ToolBarButton a;

		// Token: 0x04000445 RID: 1093
		private ToolBarButton b;

		// Token: 0x04000446 RID: 1094
		private OpenFileDialog a;

		// Token: 0x04000447 RID: 1095
		private TreeView a;

		// Token: 0x04000448 RID: 1096
		private Splitter a;

		// Token: 0x04000449 RID: 1097
		private Panel a;

		// Token: 0x0400044A RID: 1098
		private Button a;

		// Token: 0x0400044B RID: 1099
		private PropertyGrid a;

		// Token: 0x0400044C RID: 1100
		private Button b;

		// Token: 0x0400044D RID: 1101
		private Button c;

		// Token: 0x0400044E RID: 1102
		private Button d;

		// Token: 0x0400044F RID: 1103
		private Button e;

		// Token: 0x04000450 RID: 1104
		private Button f;

		// Token: 0x04000451 RID: 1105
		private IContainer a;

		// Token: 0x04000452 RID: 1106
		private Schedule a;

		// Token: 0x04000453 RID: 1107
		private static object a = new object();
	}
}
