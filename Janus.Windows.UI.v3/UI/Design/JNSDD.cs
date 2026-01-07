using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.UI.CommandBars;
using Janus.Windows.UI.Dock;

namespace Janus.Windows.UI.Design
{
	// Token: 0x02000175 RID: 373
	[ToolboxItem(false)]
	internal class JNSDD : UserControl
	{
		// Token: 0x06001E68 RID: 7784 RVA: 0x000BE420 File Offset: 0x000BC620
		public JNSDD()
		{
			this.a();
			UIPanelManager uipanelManager = new UIPanelManager();
			uipanelManager.UseThemes = false;
			uipanelManager.VisualStyle = PanelVisualStyle.Office2003;
			this.a.LineColor = uipanelManager.GetDefaultColor(PanelColors.DarkCaption);
			this.a.HelpBackColor = uipanelManager.GetDefaultColor(PanelColors.Caption);
			this.a.HelpForeColor = SystemColors.ControlText;
			this.a.DockPadding.All = -1;
		}

		// Token: 0x06001E69 RID: 7785 RVA: 0x000BE4A2 File Offset: 0x000BC6A2
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.a != null)
			{
				this.a.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06001E6A RID: 7786 RVA: 0x000BE4C4 File Offset: 0x000BC6C4
		private void a()
		{
			this.a = new Container();
			ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(JNSDD));
			this.a = new UICommand(global::a.a("ᒪᓙᓙᓎᓊᓛᓊᓗᓌᓎ"));
			this.b = new UICommand(global::a.a("ᒫᓎᓑᓊᓟᓒᓘᓛ"));
			this.c = new UICommand(global::a.a("ᒲᓖᓊᓐᓎᓜ"));
			this.d = new UICommand(global::a.a("ᒫᓘᓛᓍᓎᓛᓜ"));
			this.e = new UICommand(global::a.a("ᒪᓕᓕ"));
			this.f = new UICommand(global::a.a("ᒪᓙᓙᓎᓊᓛᓊᓗᓌᓎ"));
			this.g = new UICommand(global::a.a("ᒫᓎᓑᓊᓟᓒᓘᓛ"));
			this.h = new UICommand(global::a.a("ᒼᓎᓙᓊᓛᓊᓝᓘᓛ"));
			this.i = new UICommand(global::a.a("ᒪᓕᓕ"));
			this.a = new UICommandManager(this.a);
			this.b = new UIRebar();
			this.a = new UICommandBar();
			this.a = new ImageList(this.a);
			this.c = new UIRebar();
			this.d = new UIRebar();
			this.a = new UIRebar();
			this.a = new UIPanelManager(this.a);
			this.a = new UIPanelGroup();
			this.a = new UIPanel();
			this.a = new UIPanelInnerContainer();
			this.a = new PropertyGrid();
			this.b = new UIPanel();
			this.b = new UIPanelInnerContainer();
			this.b = new Label();
			this.a = new Label();
			((ISupportInitialize)this.a).BeginInit();
			((ISupportInitialize)this.b).BeginInit();
			((ISupportInitialize)this.a).BeginInit();
			((ISupportInitialize)this.c).BeginInit();
			((ISupportInitialize)this.d).BeginInit();
			((ISupportInitialize)this.a).BeginInit();
			this.a.SuspendLayout();
			((ISupportInitialize)this.a).BeginInit();
			((ISupportInitialize)this.a).BeginInit();
			this.a.SuspendLayout();
			((ISupportInitialize)this.a).BeginInit();
			this.a.SuspendLayout();
			this.a.SuspendLayout();
			((ISupportInitialize)this.b).BeginInit();
			this.b.SuspendLayout();
			this.b.SuspendLayout();
			base.SuspendLayout();
			this.a.ImageIndex = 0;
			this.a.IsEditableControl = InheritableBoolean.False;
			this.a.Key = global::a.a("ᒪᓙᓙᓎᓊᓛᓊᓗᓌᓎ");
			this.a.Name = global::a.a("ᓞᓒᒬᓘᓖᓖᓊᓗᓍᒚ");
			this.a.Text = global::a.a("ᒪᓙᓙᓎᓊᓛᓊᓗᓌᓎ");
			this.b.ImageIndex = 0;
			this.b.Key = global::a.a("ᒫᓎᓑᓊᓟᓒᓘᓛ");
			this.b.Name = global::a.a("ᓞᓒᒬᓘᓖᓖᓊᓗᓍᒛ");
			this.b.Text = global::a.a("ᒫᓎᓑᓊᓟᓒᓘᓛ");
			this.c.ImageIndex = 0;
			this.c.Key = global::a.a("ᒲᓖᓊᓐᓎᓜ");
			this.c.Name = global::a.a("ᓞᓒᒬᓘᓖᓖᓊᓗᓍᒜ");
			this.c.Text = global::a.a("ᒹᓊᓗᓎᓕᒉᒲᓖᓊᓐᓎ");
			this.d.ImageIndex = 0;
			this.d.Key = global::a.a("ᒫᓘᓛᓍᓎᓛᓜ");
			this.d.Name = global::a.a("ᓞᓒᒬᓘᓖᓖᓊᓗᓍᒝ");
			this.d.Text = global::a.a("ᒫᓘᓛᓍᓎᓛᓜ");
			this.e.ImageIndex = 0;
			this.e.Key = global::a.a("ᒪᓕᓕ");
			this.e.Name = global::a.a("ᓞᓒᒬᓘᓖᓖᓊᓗᓍᒞ");
			this.e.Text = global::a.a("ᒪᓕᓕ");
			this.f.Key = global::a.a("ᒪᓙᓙᓎᓊᓛᓊᓗᓌᓎ");
			this.f.Name = global::a.a("ᓞᓒᒬᓘᓖᓖᓊᓗᓍᒟ");
			this.g.Key = global::a.a("ᒫᓎᓑᓊᓟᓒᓘᓛ");
			this.g.Name = global::a.a("ᓞᓒᒬᓘᓖᓖᓊᓗᓍᒠ");
			this.h.CommandType = CommandType.Separator;
			this.h.Key = global::a.a("ᒼᓎᓙᓊᓛᓊᓝᓘᓛ");
			this.h.Name = global::a.a("ᓞᓒᒬᓘᓖᓖᓊᓗᓍᒡ");
			this.i.Key = global::a.a("ᒪᓕᓕ");
			this.i.Name = global::a.a("ᓞᓒᒬᓘᓖᓖᓊᓗᓍᒢ");
			this.a.AllowCustomize = InheritableBoolean.False;
			this.a.BottomRebar = this.b;
			this.a.CommandBars.AddRange(new UICommandBar[]
			{
				this.a
			});
			this.a.Commands.AddRange(new UICommand[]
			{
				this.a,
				this.b,
				this.c,
				this.d,
				this.e
			});
			this.a.ContainerControl = this;
			this.a.Id = new Guid(global::a.a("ᒠᒛᓎᒜᒢᒠᒢᓏᒖᒠᓍᒙᒠᒖᒝᓍᒡᒙᒖᒡᒡᓌᒡᒖᒚᒢᒡᒚᒚᒜᓏᒟᓋᒙᒝᒡ"));
			this.a.ImageList = this.a;
			this.a.LeftRebar = this.c;
			this.a.RightRebar = this.d;
			this.a.TopRebar = this.a;
			this.b.CommandManager = this.a;
			this.b.Dock = DockStyle.Bottom;
			this.b.Location = new Point(0, 0);
			this.b.Name = global::a.a("ᒫᓘᓝᓝᓘᓖᒻᓎᓋᓊᓛᒚ");
			this.b.Size = new Size(0, 0);
			this.a.AllowCustomize = InheritableBoolean.False;
			this.a.CommandManager = this.a;
			this.a.Commands.AddRange(new UICommand[]
			{
				this.f,
				this.g,
				this.h,
				this.i
			});
			this.a.FullRow = true;
			this.a.Key = global::a.a("ᒬᓘᓖᓖᓊᓗᓍᒫᓊᓛᒚ");
			this.a.Location = new Point(0, 0);
			this.a.LockCommandBar = InheritableBoolean.True;
			this.a.Name = global::a.a("ᓞᓒᒬᓘᓖᓖᓊᓗᓍᒫᓊᓛᒚ");
			this.a.RowIndex = 0;
			this.a.Size = new Size(488, 26);
			this.a.Text = global::a.a("ᒬᓘᓖᓖᓊᓗᓍᒫᓊᓛᒚ");
			this.a.Wrappable = InheritableBoolean.True;
			this.a.CommandClick += this.a;
			this.a.ImageStream = (ImageListStreamer)componentResourceManager.GetObject(global::a.a("ᓒᓖᓊᓐᓎᒵᓒᓜᓝᒚᒗᒲᓖᓊᓐᓎᒼᓝᓛᓎᓊᓖ"));
			this.a.TransparentColor = Color.Transparent;
			this.a.Images.SetKeyName(0, global::a.a(""));
			this.c.CommandManager = this.a;
			this.c.Dock = DockStyle.Left;
			this.c.Location = new Point(0, 0);
			this.c.Name = global::a.a("ᒵᓎᓏᓝᒻᓎᓋᓊᓛᒚ");
			this.c.Size = new Size(0, 0);
			this.d.CommandManager = this.a;
			this.d.Dock = DockStyle.Right;
			this.d.Location = new Point(0, 0);
			this.d.Name = global::a.a("ᒻᓒᓐᓑᓝᒻᓎᓋᓊᓛᒚ");
			this.d.Size = new Size(0, 0);
			this.a.CommandBars.AddRange(new UICommandBar[]
			{
				this.a
			});
			this.a.CommandManager = this.a;
			this.a.Controls.Add(this.a);
			this.a.Dock = DockStyle.Top;
			this.a.Location = new Point(0, 0);
			this.a.Name = global::a.a("ᓞᓒᒻᓎᓋᓊᓛᒚ");
			this.a.Size = new Size(488, 26);
			this.a.ContainerControl = this;
			this.a.Id = new Guid(global::a.a("ᒜᒜᓌᒠᒡᒚᒛᓋᒖᒟᓋᓊᓌᒖᒝᒡᓊᒜᒖᓊᓎᒛᒝᒖᒛᒚᒚᓌᓌᓎᒛᒠᒠᒞᓊᒛ"));
			this.a.Id = new Guid(global::a.a("ᒟᒡᒡᒚᓌᓍᒜᒢᒖᓍᒛᒙᓍᒖᒝᒞᒞᓌᒖᓊᓎᓎᒝᒖᒡᒙᓎᒙᒢᒛᓎᓍᒞᒞᒞᒞ"));
			this.a.Panels.Add(this.a);
			this.b.Id = new Guid(global::a.a("ᒝᒟᓋᓋᒠᒡᒝᒢᒖᒠᒙᒚᒟᒖᒝᒟᓋᒢᒖᒢᓍᒚᒟᒖᓋᓋᓍᒝᒛᒜᒡᒙᒢᓍᒚᓌ"));
			this.a.Panels.Add(this.b);
			this.a.Panels.Add(this.a);
			this.a.BeginPanelInfo();
			this.a.AddDockPanelInfo(new Guid(global::a.a("ᒜᒜᓌᒠᒡᒚᒛᓋᒖᒟᓋᓊᓌᒖᒝᒡᓊᒜᒖᓊᓎᒛᒝᒖᒛᒚᒚᓌᓌᓎᒛᒠᒠᒞᓊᒛ")), PanelGroupStyle.HorizontalTiles, PanelDockStyle.Fill, false, new Size(482, 264), true);
			this.a.AddDockPanelInfo(new Guid(global::a.a("ᒟᒡᒡᒚᓌᓍᒜᒢᒖᓍᒛᒙᓍᒖᒝᒞᒞᓌᒖᓊᓎᓎᒝᒖᒡᒙᓎᒙᒢᒛᓎᓍᒞᒞᒞᒞ")), new Guid(global::a.a("ᒜᒜᓌᒠᒡᒚᒛᓋᒖᒟᓋᓊᓌᒖᒝᒡᓊᒜᒖᓊᓎᒛᒝᒖᒛᒚᒚᓌᓌᓎᒛᒠᒠᒞᓊᒛ")), 140, true);
			this.a.AddDockPanelInfo(new Guid(global::a.a("ᒝᒟᓋᓋᒠᒡᒝᒢᒖᒠᒙᒚᒟᒖᒝᒟᓋᒢᒖᒢᓍᒚᒟᒖᓋᓋᓍᒝᒛᒜᒡᒙᒢᓍᒚᓌ")), new Guid(global::a.a("ᒜᒜᓌᒠᒡᒚᒛᓋᒖᒟᓋᓊᓌᒖᒝᒡᓊᒜᒖᓊᓎᒛᒝᒖᒛᒚᒚᓌᓌᓎᒛᒠᒠᒞᓊᒛ")), 120, true);
			this.a.AddFloatingPanelInfo(new Guid(global::a.a("ᒟᒡᒡᒚᓌᓍᒜᒢᒖᓍᒛᒙᓍᒖᒝᒞᒞᓌᒖᓊᓎᓎᒝᒖᒡᒙᓎᒙᒢᒛᓎᓍᒞᒞᒞᒞ")), new Point(-1, -1), new Size(-1, -1), false);
			this.a.AddFloatingPanelInfo(new Guid(global::a.a("ᒝᒟᓋᓋᒠᒡᒝᒢᒖᒠᒙᒚᒟᒖᒝᒟᓋᒢᒖᒢᓍᒚᒟᒖᓋᓋᓍᒝᒛᒜᒡᒙᒢᓍᒚᓌ")), new Point(-1, -1), new Size(-1, -1), false);
			this.a.EndPanelInfo();
			this.a.CaptionVisible = InheritableBoolean.False;
			this.a.Location = new Point(3, 29);
			this.a.Name = global::a.a("ᓞᓒᒹᓊᓗᓎᓕᒰᓛᓘᓞᓙᒚ");
			this.a.Size = new Size(482, 264);
			this.a.TabIndex = 6;
			this.a.CaptionVisible = InheritableBoolean.False;
			this.a.InnerAreaStyle = PanelInnerAreaStyle.Window;
			this.a.InnerContainer = this.a;
			this.a.Location = new Point(0, 0);
			this.a.Name = global::a.a("ᓞᓒᒹᓊᓗᓎᓕᒙ");
			this.a.Size = new Size(482, 140);
			this.a.TabIndex = 4;
			this.a.Text = global::a.a("ᒹᓊᓗᓎᓕᒉᒙ");
			this.a.Controls.Add(this.a);
			this.a.Location = new Point(1, 1);
			this.a.Name = global::a.a("ᓞᓒᒹᓊᓗᓎᓕᒙᒬᓘᓗᓝᓊᓒᓗᓎᓛ");
			this.a.Size = new Size(480, 138);
			this.a.TabIndex = 0;
			this.a.Dock = DockStyle.Fill;
			this.a.HelpVisible = false;
			this.a.LineColor = SystemColors.ScrollBar;
			this.a.Location = new Point(0, 0);
			this.a.Name = global::a.a("ᓙᓙ");
			this.a.PropertySort = PropertySort.NoSort;
			this.a.Size = new Size(480, 138);
			this.a.TabIndex = 0;
			this.a.ToolbarVisible = false;
			this.a.SelectedGridItemChanged += this.a;
			this.b.CaptionVisible = InheritableBoolean.False;
			this.b.InnerAreaStyle = PanelInnerAreaStyle.ContainerPanel;
			this.b.InnerContainer = this.b;
			this.b.Location = new Point(0, 144);
			this.b.Name = global::a.a("ᓞᓒᒹᓊᓗᓎᓕᒚ");
			this.b.Size = new Size(482, 120);
			this.b.TabIndex = 4;
			this.b.Text = global::a.a("ᒹᓊᓗᓎᓕᒉᒚ");
			this.b.Controls.Add(this.b);
			this.b.Controls.Add(this.a);
			this.b.Location = new Point(1, 1);
			this.b.Name = global::a.a("ᓞᓒᒹᓊᓗᓎᓕᒚᒬᓘᓗᓝᓊᓒᓗᓎᓛ");
			this.b.Size = new Size(480, 118);
			this.b.TabIndex = 0;
			this.b.TabStop = false;
			this.b.BackColor = Color.Transparent;
			this.b.Dock = DockStyle.Fill;
			this.b.Location = new Point(0, 16);
			this.b.Name = global::a.a("ᓕᓋᓕᒱᓎᓕᓙ");
			this.b.Size = new Size(480, 102);
			this.b.TabIndex = 1;
			this.a.BackColor = Color.Transparent;
			this.a.Dock = DockStyle.Top;
			this.a.Font = new Font(global::a.a("ᒿᓎᓛᓍᓊᓗᓊ"), 9f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.a.Location = new Point(0, 0);
			this.a.Name = global::a.a("ᓕᓋᓕᒷᓊᓖᓎ");
			this.a.Size = new Size(480, 16);
			this.a.TabIndex = 0;
			this.a.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			base.Controls.Add(this.a);
			base.Controls.Add(this.a);
			this.Font = new Font(global::a.a("ᒿᓎᓛᓍᓊᓗᓊ"), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			base.Name = global::a.a("ᒹᓊᓗᓎᓕᒹᓛᓘᓙᓎᓛᓝᓒᓎᓜᒬᓘᓗᓝᓛᓘᓕ");
			base.Size = new Size(488, 296);
			((ISupportInitialize)this.a).EndInit();
			((ISupportInitialize)this.b).EndInit();
			((ISupportInitialize)this.a).EndInit();
			((ISupportInitialize)this.c).EndInit();
			((ISupportInitialize)this.d).EndInit();
			((ISupportInitialize)this.a).EndInit();
			this.a.ResumeLayout(false);
			((ISupportInitialize)this.a).EndInit();
			((ISupportInitialize)this.a).EndInit();
			this.a.ResumeLayout(false);
			((ISupportInitialize)this.a).EndInit();
			this.a.ResumeLayout(false);
			this.a.ResumeLayout(false);
			((ISupportInitialize)this.b).EndInit();
			this.b.ResumeLayout(false);
			this.b.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x06001E6B RID: 7787 RVA: 0x000BF3D3 File Offset: 0x000BD5D3
		private void a(object A_1, CommandEventArgs A_2)
		{
			this.a(A_2.Command.Key);
		}

		// Token: 0x06001E6C RID: 7788 RVA: 0x000BF3E8 File Offset: 0x000BD5E8
		private void a(string A_1)
		{
			foreach (object obj in this.a.Commands)
			{
				UICommand uicommand = (UICommand)obj;
				if (uicommand.Key == A_1)
				{
					uicommand.Checked = InheritableBoolean.True;
				}
				else
				{
					uicommand.Checked = InheritableBoolean.False;
				}
			}
			this.b(A_1);
		}

		// Token: 0x06001E6D RID: 7789 RVA: 0x000BF464 File Offset: 0x000BD664
		private void a(object A_1, SelectedGridItemChangedEventArgs A_2)
		{
			if (A_2.NewSelection.GridItemType == GridItemType.Property)
			{
				this.a.Text = A_2.NewSelection.PropertyDescriptor.Name;
				this.b.Text = A_2.NewSelection.PropertyDescriptor.Description;
				return;
			}
			this.a.Text = global::a.a("");
			this.b.Text = global::a.a("");
		}

		// Token: 0x06001E6E RID: 7790 RVA: 0x000BF4DF File Offset: 0x000BD6DF
		private string b()
		{
			return this.a;
		}

		// Token: 0x06001E6F RID: 7791 RVA: 0x000BF4E8 File Offset: 0x000BD6E8
		private void b(string A_1)
		{
			this.a = A_1;
			this.a.SelectedObject = null;
			if (this.a == global::a.a("ᒪᓙᓙᓎᓊᓛᓊᓗᓌᓎ"))
			{
				this.a.PropertySort = PropertySort.Categorized;
			}
			else if (this.a == global::a.a("ᒪᓕᓕ"))
			{
				this.a.PropertySort = PropertySort.Alphabetical;
			}
			else
			{
				try
				{
					this.a.PropertySort = PropertySort.NoSort;
				}
				catch (Exception ex)
				{
					MessageBox.Show(ex.ToString());
				}
			}
			this.c();
		}

		// Token: 0x06001E70 RID: 7792 RVA: 0x000BF588 File Offset: 0x000BD788
		private void c()
		{
			if (this.a != null)
			{
				this.a.SelectedObject = new JNSDC(this.a, this.a);
				if (this.a.PropertySort == PropertySort.Categorized)
				{
					this.a.CollapseAllGridItems();
					return;
				}
			}
			else
			{
				this.a.SelectedObject = null;
			}
		}

		// Token: 0x06001E71 RID: 7793 RVA: 0x000BF5DF File Offset: 0x000BD7DF
		internal UIPanelBase d()
		{
			return this.a;
		}

		// Token: 0x06001E72 RID: 7794 RVA: 0x000BF5E7 File Offset: 0x000BD7E7
		internal void a(UIPanelBase A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				this.a(global::a.a("ᒪᓙᓙᓎᓊᓛᓊᓗᓌᓎ"));
			}
		}

		// Token: 0x04000D26 RID: 3366
		private IContainer a;

		// Token: 0x04000D27 RID: 3367
		private UICommandBar a;

		// Token: 0x04000D28 RID: 3368
		private UIPanelManager a;

		// Token: 0x04000D29 RID: 3369
		private UIRebar a;

		// Token: 0x04000D2A RID: 3370
		private ImageList a;

		// Token: 0x04000D2B RID: 3371
		private UIPanel a;

		// Token: 0x04000D2C RID: 3372
		private UIPanelInnerContainer a;

		// Token: 0x04000D2D RID: 3373
		private UIPanelGroup a;

		// Token: 0x04000D2E RID: 3374
		private UIPanel b;

		// Token: 0x04000D2F RID: 3375
		private UIPanelInnerContainer b;

		// Token: 0x04000D30 RID: 3376
		private PropertyGrid a;

		// Token: 0x04000D31 RID: 3377
		private Label a;

		// Token: 0x04000D32 RID: 3378
		private Label b;

		// Token: 0x04000D33 RID: 3379
		private UICommand a;

		// Token: 0x04000D34 RID: 3380
		private UICommand b;

		// Token: 0x04000D35 RID: 3381
		private UICommand c;

		// Token: 0x04000D36 RID: 3382
		private UICommand d;

		// Token: 0x04000D37 RID: 3383
		private UICommand e;

		// Token: 0x04000D38 RID: 3384
		private UICommand f;

		// Token: 0x04000D39 RID: 3385
		private UICommand g;

		// Token: 0x04000D3A RID: 3386
		private UICommand h;

		// Token: 0x04000D3B RID: 3387
		private UICommand i;

		// Token: 0x04000D3C RID: 3388
		private UIRebar b;

		// Token: 0x04000D3D RID: 3389
		private UIRebar c;

		// Token: 0x04000D3E RID: 3390
		private UIRebar d;

		// Token: 0x04000D3F RID: 3391
		private UICommandManager a;

		// Token: 0x04000D40 RID: 3392
		private UIPanelBase a;

		// Token: 0x04000D41 RID: 3393
		private string a = global::a.a("");
	}
}
