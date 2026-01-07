using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace Janus.Windows.Ribbon.Design
{
	// Token: 0x02000095 RID: 149
	internal class JNSCR : UserControl, JNSZ
	{
		// Token: 0x06000D12 RID: 3346 RVA: 0x00054F51 File Offset: 0x00053151
		public JNSCR(Ribbon ribbon)
		{
			this.a();
			this.a = ribbon;
		}

		// Token: 0x06000D13 RID: 3347 RVA: 0x00054F75 File Offset: 0x00053175
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.a != null)
			{
				this.a.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000D14 RID: 3348 RVA: 0x00054F94 File Offset: 0x00053194
		private void a()
		{
			ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(JNSCR));
			this.a = new ListBox();
			this.a = new Label();
			this.a = new Button();
			this.b = new Button();
			this.b = new ListBox();
			this.c = new Button();
			this.d = new Button();
			this.b = new Label();
			this.e = new Button();
			base.SuspendLayout();
			this.a.Anchor = (AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left);
			this.a.Location = new Point(4, 26);
			this.a.Name = global::a.a("ᓕᓋᒪᓕᓕᒬᓘᓖᓖᓊᓗᓍᓜ");
			this.a.Size = new Size(226, 329);
			this.a.TabIndex = 0;
			this.a.DrawItem += this.a;
			this.a.SelectedIndexChanged += this.a;
			this.a.MeasureItem += this.b;
			this.a.AutoSize = true;
			this.a.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.a.Location = new Point(4, 6);
			this.a.Name = global::a.a("ᓕᓊᓋᓎᓕᒚ");
			this.a.Size = new Size(128, 13);
			this.a.TabIndex = 7;
			this.a.Text = global::a.a("ᒪᓟᓊᓒᓕᓊᓋᓕᓎᒉᒬᓘᓖᓖᓊᓗᓍᓜᒣ");
			this.a.Image = (Image)componentResourceManager.GetObject(global::a.a("ᓋᓝᓗᒪᓍᓍᒗᒲᓖᓊᓐᓎ"));
			this.a.ImageAlign = ContentAlignment.MiddleLeft;
			this.a.Location = new Point(240, 26);
			this.a.Name = global::a.a("ᓋᓝᓗᒪᓍᓍ");
			this.a.Size = new Size(112, 22);
			this.a.TabIndex = 1;
			this.a.Text = global::a.a("ᒉᒉᒉᒉᒉᒉᒉᒉᒉᒪᓍᓍ");
			this.a.TextAlign = ContentAlignment.MiddleLeft;
			this.a.Click += this.b;
			this.b.Image = (Image)componentResourceManager.GetObject(global::a.a("ᓋᓝᓗᒻᓎᓖᓘᓟᓎᒗᒲᓖᓊᓐᓎ"));
			this.b.ImageAlign = ContentAlignment.MiddleLeft;
			this.b.Location = new Point(240, 54);
			this.b.Name = global::a.a("ᓋᓝᓗᒻᓎᓖᓘᓟᓎ");
			this.b.Size = new Size(112, 22);
			this.b.TabIndex = 3;
			this.b.Text = global::a.a("ᒉᒉᒉᒉᒉᒉᒉᒉᒉᒻᓎᓖᓘᓟᓎ");
			this.b.TextAlign = ContentAlignment.MiddleLeft;
			this.b.Click += this.c;
			this.b.Anchor = (AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);
			this.b.Location = new Point(358, 26);
			this.b.Name = global::a.a("ᓕᓋᒺᒪᒬᓘᓖᓖᓊᓗᓍᓜ");
			this.b.Size = new Size(230, 329);
			this.b.TabIndex = 7;
			this.b.DrawItem += this.a;
			this.b.SelectedIndexChanged += this.e;
			this.b.MeasureItem += this.a;
			this.c.Image = (Image)componentResourceManager.GetObject(global::a.a("ᓋᓝᓗᒶᓘᓟᓎᒾᓙᒗᒲᓖᓊᓐᓎ"));
			this.c.ImageAlign = ContentAlignment.BottomLeft;
			this.c.Location = new Point(240, 110);
			this.c.Name = global::a.a("ᓋᓝᓗᒶᓘᓟᓎᒾᓙ");
			this.c.Size = new Size(112, 22);
			this.c.TabIndex = 5;
			this.c.Text = global::a.a("ᒉᒉᒉᒉᒉᒶᓘᓟᓎᒉᒾᓙ");
			this.c.TextAlign = ContentAlignment.MiddleLeft;
			this.c.Click += this.f;
			this.d.Image = (Image)componentResourceManager.GetObject(global::a.a("ᓋᓝᓗᒶᓘᓟᓎᒭᓘᓠᓗᒗᒲᓖᓊᓐᓎ"));
			this.d.ImageAlign = ContentAlignment.BottomLeft;
			this.d.Location = new Point(240, 138);
			this.d.Name = global::a.a("ᓋᓝᓗᒶᓘᓟᓎᒭᓘᓠᓗ");
			this.d.Size = new Size(112, 22);
			this.d.TabIndex = 6;
			this.d.Text = global::a.a("ᒉᒉᒉᒉᒉᒶᓘᓟᓎᒉᒭᓘᓠᓗ");
			this.d.TextAlign = ContentAlignment.MiddleLeft;
			this.d.Click += this.g;
			this.b.AutoSize = true;
			this.b.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.b.Location = new Point(364, 6);
			this.b.Name = global::a.a("ᓕᓊᓋᓎᓕᒛ");
			this.b.Size = new Size(149, 13);
			this.b.TabIndex = 7;
			this.b.Text = global::a.a("ᒺᓞᓒᓌᓔᒉᒪᓌᓌᓎᓜᓜᒉᒬᓘᓖᓖᓊᓗᓍᓜᒣ");
			this.e.Image = (Image)componentResourceManager.GetObject(global::a.a("ᓋᓝᓗᒬᓕᓎᓊᓛᒗᒲᓖᓊᓐᓎ"));
			this.e.ImageAlign = ContentAlignment.MiddleLeft;
			this.e.Location = new Point(240, 82);
			this.e.Name = global::a.a("ᓋᓝᓗᒬᓕᓎᓊᓛ");
			this.e.Size = new Size(112, 22);
			this.e.TabIndex = 4;
			this.e.Text = global::a.a("ᒉᒉᒉᒉᒉᒉᒬᓕᓎᓊᓛ");
			this.e.TextAlign = ContentAlignment.MiddleLeft;
			this.e.Click += this.d;
			base.Controls.Add(this.e);
			base.Controls.Add(this.b);
			base.Controls.Add(this.a);
			base.Controls.Add(this.a);
			base.Controls.Add(this.a);
			base.Controls.Add(this.b);
			base.Controls.Add(this.c);
			base.Controls.Add(this.d);
			base.Controls.Add(this.b);
			this.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			base.Name = global::a.a("ᒷᓎᓠᒬᓘᓖᓖᓊᓗᓍᒹᓊᓐᓎ");
			base.Size = new Size(596, 372);
			base.Load += this.h;
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x06000D15 RID: 3349 RVA: 0x000556F8 File Offset: 0x000538F8
		private void a(object A_1, MeasureItemEventArgs A_2)
		{
			try
			{
				A_2.ItemHeight = this.a.w();
			}
			catch
			{
			}
		}

		// Token: 0x06000D16 RID: 3350 RVA: 0x0005572C File Offset: 0x0005392C
		private void b(object A_1, MeasureItemEventArgs A_2)
		{
			try
			{
				A_2.ItemHeight = this.a.w();
			}
			catch
			{
			}
		}

		// Token: 0x06000D17 RID: 3351 RVA: 0x00055760 File Offset: 0x00053960
		private void a(object A_1, DrawItemEventArgs A_2)
		{
			try
			{
				ListBox listBox = (ListBox)A_1;
				CommandBase commandBase = (CommandBase)listBox.Items[A_2.Index];
				bool flag = (A_2.State & DrawItemState.Selected) != DrawItemState.None;
				Size smallImageSize = this.a.SmallImageSize;
				int num = smallImageSize.Width + 8;
				Rectangle rectangle = new Rectangle(A_2.Bounds.X + 4, A_2.Bounds.Top + 4, smallImageSize.Width, smallImageSize.Height);
				Rectangle a_ = new Rectangle(A_2.Bounds.X + num + 7, A_2.Bounds.Top, A_2.Bounds.Width - num - 7, A_2.Bounds.Height);
				using (Brush brush = new SolidBrush(this.a.a.n))
				{
					A_2.Graphics.FillRectangle(brush, new Rectangle(A_2.Bounds.X, A_2.Bounds.Y, num, A_2.Bounds.Height));
				}
				if (flag)
				{
					JNSBL.e(A_2.Graphics, A_2.Bounds, this.a.a, true);
				}
				JNSF jnsf = new JNSF(!this.a.UseCompatibleTextRendering);
				jnsf.b(StringAlignment.Center);
				jnsf.a(StringAlignment.Near);
				jnsf.a(A_2.Graphics, commandBase.Name, a_, new RibbonForegroundStyle(null), this.a.Font, this.a.ForeColor, SystemColors.GrayText, commandBase.IsEnabled);
				if (commandBase is ButtonCommand)
				{
					ButtonCommand a_2 = (ButtonCommand)commandBase;
					JNSDL.a(A_2.Graphics, a_2, this.a.LargeImageList, this.a.ImageList, rectangle, CommandSizeStyle.Small, false);
				}
				else if (commandBase is RibbonGroup)
				{
					RibbonGroup ribbonGroup = (RibbonGroup)commandBase;
					JNSDL.a(A_2.Graphics, ribbonGroup.Icon, ribbonGroup.Image, ribbonGroup.ImageIndex, ribbonGroup.ImageKey, this.a.ImageList, rectangle, commandBase.IsEnabled, false);
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000D18 RID: 3352 RVA: 0x000559DC File Offset: 0x00053BDC
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			this.b.BackColor = this.a.a.m;
			this.a.BackColor = this.a.a.m;
			if (this.a.Items.Count == 0)
			{
				this.a.Enabled = false;
			}
			else
			{
				this.a.SelectedIndex = 0;
				this.a.Enabled = true;
			}
			this.a.DrawMode = DrawMode.OwnerDrawVariable;
			this.b.DrawMode = DrawMode.Normal;
			this.b.DrawMode = DrawMode.OwnerDrawVariable;
			this.e();
		}

		// Token: 0x06000D19 RID: 3353 RVA: 0x00055A88 File Offset: 0x00053C88
		private void b()
		{
			this.b.DrawMode = DrawMode.Normal;
			this.b.Items.Clear();
			for (int i = 0; i < this.a.Count; i++)
			{
				this.b.Items.Add(this.a[i]);
			}
			this.b.DrawMode = DrawMode.OwnerDrawVariable;
			this.b.Refresh();
			this.e();
		}

		// Token: 0x06000D1A RID: 3354 RVA: 0x00055B04 File Offset: 0x00053D04
		private void a(CommandCollection A_1)
		{
			foreach (object obj in A_1)
			{
				CommandBase commandBase = (CommandBase)obj;
				this.a.Add(commandBase);
				if (commandBase is DropDownCommand)
				{
					this.a(((DropDownCommand)commandBase).Commands);
				}
				if (commandBase is ButtonGroup)
				{
					this.a(((ButtonGroup)commandBase).Commands);
				}
				if (commandBase is CommandBox)
				{
					this.a(((CommandBox)commandBase).Commands);
				}
			}
		}

		// Token: 0x06000D1B RID: 3355 RVA: 0x00055BAC File Offset: 0x00053DAC
		private void c()
		{
			this.a = new ArrayList();
			foreach (object obj in this.a.Tabs)
			{
				RibbonTab ribbonTab = (RibbonTab)obj;
				foreach (object obj2 in ribbonTab.Groups)
				{
					RibbonGroup value = (RibbonGroup)obj2;
					this.a.Add(value);
				}
				foreach (object obj3 in ribbonTab.Groups)
				{
					RibbonGroup ribbonGroup = (RibbonGroup)obj3;
					this.a(ribbonGroup.Commands);
				}
			}
			this.a(this.a.ControlBoxMenu.LeftCommands);
			this.a(this.a.ControlBoxMenu.RightCommands);
			this.a(this.a.ControlBoxMenu.BottomCommands);
			JNSBS comparer = new JNSBS();
			this.a.Sort(comparer);
			this.a.DataSource = this.a;
			this.a = true;
			this.a.Invalidate();
		}

		// Token: 0x06000D1C RID: 3356 RVA: 0x00055D3C File Offset: 0x00053F3C
		public Ribbon d()
		{
			return this.a;
		}

		// Token: 0x06000D1D RID: 3357 RVA: 0x00055D44 File Offset: 0x00053F44
		private void e()
		{
			this.e.Enabled = (this.a && this.a.Count > 0);
			if (this.b.SelectedIndex < 0)
			{
				this.d.Enabled = false;
				this.c.Enabled = false;
				this.b.Enabled = false;
				return;
			}
			this.d.Enabled = (this.b.SelectedIndex < this.b.Items.Count - 1);
			this.c.Enabled = (this.b.SelectedIndex > 0);
			CommandBase commandBase = (CommandBase)this.b.SelectedItem;
			if (commandBase.a())
			{
				this.b.Enabled = (this.b.SelectedIndex != -1);
				return;
			}
			this.b.Enabled = false;
		}

		// Token: 0x17000259 RID: 601
		// (get) Token: 0x06000D1E RID: 3358 RVA: 0x00055E2D File Offset: 0x0005402D
		// (set) Token: 0x06000D1F RID: 3359 RVA: 0x00055E35 File Offset: 0x00054035
		object JNSZ.SelectedObject
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!(value is ICollection))
				{
					throw new ArgumentException();
				}
				if (this.a != value)
				{
					this.a = (ICollection)value;
					this.f();
				}
			}
		}

		// Token: 0x06000D20 RID: 3360 RVA: 0x00055E60 File Offset: 0x00054060
		private void f()
		{
			this.a = (CommandCollection)this.a;
			this.c();
			this.b();
		}

		// Token: 0x1400004C RID: 76
		// (add) Token: 0x06000D21 RID: 3361 RVA: 0x00055E7F File Offset: 0x0005407F
		// (remove) Token: 0x06000D22 RID: 3362 RVA: 0x00055E98 File Offset: 0x00054098
		public event EventHandler DisableCancel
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

		// Token: 0x06000D23 RID: 3363 RVA: 0x00055EB1 File Offset: 0x000540B1
		protected virtual void OnDisableCancel(EventArgs e)
		{
			if (this.a != null)
			{
				this.a(this, e);
			}
		}

		// Token: 0x06000D24 RID: 3364 RVA: 0x00055EC8 File Offset: 0x000540C8
		bool JNSZ.CommitChanges()
		{
			if (this.a != null)
			{
				IComponentChangeService componentChangeService = (IComponentChangeService)this.a.Site.GetService(typeof(IComponentChangeService));
				if (componentChangeService != null)
				{
					componentChangeService.OnComponentChanging(this.a, TypeDescriptor.GetProperties(this.a)[global::a.a("ᒺᓞᓒᓌᓔᒪᓌᓌᓎᓜᓜᒬᓘᓖᓖᓊᓗᓍᓜ")]);
					componentChangeService.OnComponentChanged(this.a, TypeDescriptor.GetProperties(this.a)[global::a.a("ᒺᓞᓒᓌᓔᒪᓌᓌᓎᓜᓜᒬᓘᓖᓖᓊᓗᓍᓜ")], null, null);
				}
			}
			return true;
		}

		// Token: 0x06000D25 RID: 3365 RVA: 0x00055F4F File Offset: 0x0005414F
		void JNSZ.SetSite(ISite site)
		{
		}

		// Token: 0x1700025A RID: 602
		// (get) Token: 0x06000D26 RID: 3366 RVA: 0x00055F51 File Offset: 0x00054151
		// (set) Token: 0x06000D27 RID: 3367 RVA: 0x00055F5C File Offset: 0x0005415C
		Image JNSZ.ItemImage
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
				int num = (int)this.b.Font.GetHeight() + 2;
				if (this.a != null && this.a.Height + 2 > num)
				{
					num = this.a.Height + 2;
				}
				this.b.ItemHeight = num;
				this.b.Refresh();
			}
		}

		// Token: 0x1400004D RID: 77
		// (add) Token: 0x06000D28 RID: 3368 RVA: 0x00055FC1 File Offset: 0x000541C1
		// (remove) Token: 0x06000D29 RID: 3369 RVA: 0x00055FD4 File Offset: 0x000541D4
		event EventHandler JNSZ.SelectedObjectChanged
		{
			add
			{
				base.Events.AddHandler(JNSCR.a, value);
			}
			remove
			{
				base.Events.RemoveHandler(JNSCR.a, value);
			}
		}

		// Token: 0x1400004E RID: 78
		// (add) Token: 0x06000D2A RID: 3370 RVA: 0x00055FE7 File Offset: 0x000541E7
		// (remove) Token: 0x06000D2B RID: 3371 RVA: 0x00055FFA File Offset: 0x000541FA
		event EventHandler JNSZ.RefreshTree
		{
			add
			{
				base.Events.AddHandler(JNSCR.b, value);
			}
			remove
			{
				base.Events.RemoveHandler(JNSCR.b, value);
			}
		}

		// Token: 0x06000D2C RID: 3372 RVA: 0x00056010 File Offset: 0x00054210
		private void a(EventArgs A_1)
		{
			EventHandler eventHandler = base.Events[JNSCR.b] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, A_1);
			}
		}

		// Token: 0x06000D2D RID: 3373 RVA: 0x00056040 File Offset: 0x00054240
		private void b(EventArgs A_1)
		{
			EventHandler eventHandler = base.Events[JNSCR.a] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, A_1);
			}
		}

		// Token: 0x06000D2E RID: 3374 RVA: 0x00056070 File Offset: 0x00054270
		bool JNSZ.Support(ToolbarOptions option)
		{
			bool flag = (option & this.a) != ToolbarOptions.None;
			if (flag)
			{
				switch (option)
				{
				case ToolbarOptions.Remove:
					if (this.b.SelectedIndex == -1)
					{
						flag = false;
					}
					break;
				case ToolbarOptions.Add | ToolbarOptions.Remove:
					break;
				case ToolbarOptions.Clear:
					if (this.a.Count == 0)
					{
						flag = false;
					}
					break;
				default:
					if (option != ToolbarOptions.MoveUp)
					{
						if (option == ToolbarOptions.MoveDown)
						{
							if (this.b.SelectedIndex == this.b.Items.Count - 1)
							{
								flag = false;
							}
						}
					}
					else if (this.b.SelectedIndex < 1)
					{
						flag = false;
					}
					break;
				}
			}
			return flag;
		}

		// Token: 0x1400004F RID: 79
		// (add) Token: 0x06000D2F RID: 3375 RVA: 0x00056107 File Offset: 0x00054307
		// (remove) Token: 0x06000D30 RID: 3376 RVA: 0x00056120 File Offset: 0x00054320
		public event EventHandler DataChanged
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

		// Token: 0x06000D31 RID: 3377 RVA: 0x00056139 File Offset: 0x00054339
		protected virtual void OnDataChanged(EventArgs e)
		{
			if (this.b != null)
			{
				this.b(this, e);
			}
		}

		// Token: 0x06000D32 RID: 3378 RVA: 0x00056150 File Offset: 0x00054350
		private void a(object A_1, EventArgs A_2)
		{
			if (this.a.SelectedIndex < 0)
			{
				this.a.Enabled = false;
			}
			else
			{
				this.a.Enabled = true;
			}
			this.a.Invalidate();
		}

		// Token: 0x06000D33 RID: 3379 RVA: 0x00056188 File Offset: 0x00054388
		private void b(object A_1, EventArgs A_2)
		{
			if (this.a.SelectedItem != null)
			{
				CommandBase commandBase = (CommandBase)this.a.SelectedItem;
				this.a.Add(commandBase);
				this.b();
				this.b.SelectedItem = commandBase;
				this.a(EventArgs.Empty);
			}
		}

		// Token: 0x06000D34 RID: 3380 RVA: 0x000561DC File Offset: 0x000543DC
		private void c(object A_1, EventArgs A_2)
		{
			if (this.b.SelectedItem != null)
			{
				CommandBase command = (CommandBase)this.b.SelectedItem;
				this.a.Remove(command);
				this.b();
				this.a(EventArgs.Empty);
			}
		}

		// Token: 0x06000D35 RID: 3381 RVA: 0x00056224 File Offset: 0x00054424
		private void d(object A_1, EventArgs A_2)
		{
			this.a.Clear();
			this.b();
			this.a(EventArgs.Empty);
		}

		// Token: 0x06000D36 RID: 3382 RVA: 0x00056242 File Offset: 0x00054442
		private void e(object A_1, EventArgs A_2)
		{
			this.e();
			this.b.Invalidate();
		}

		// Token: 0x06000D37 RID: 3383 RVA: 0x00056258 File Offset: 0x00054458
		private void f(object A_1, EventArgs A_2)
		{
			if (this.b.SelectedIndex > 0)
			{
				int selectedIndex = this.b.SelectedIndex;
				this.a.a(selectedIndex - 1, (CommandBase)this.b.SelectedItem);
				this.b();
				this.b.SelectedIndex = selectedIndex - 1;
				this.a(EventArgs.Empty);
			}
		}

		// Token: 0x06000D38 RID: 3384 RVA: 0x000562BC File Offset: 0x000544BC
		private void g(object A_1, EventArgs A_2)
		{
			int selectedIndex = this.b.SelectedIndex;
			if (selectedIndex >= 0 && selectedIndex < this.a.Count - 1)
			{
				this.a.a(selectedIndex + 1, (CommandBase)this.b.SelectedItem);
				this.b();
				this.b.SelectedIndex = selectedIndex + 1;
				this.a(EventArgs.Empty);
			}
		}

		// Token: 0x06000D39 RID: 3385 RVA: 0x00056326 File Offset: 0x00054526
		private void h(object A_1, EventArgs A_2)
		{
		}

		// Token: 0x040006A8 RID: 1704
		private IContainer a;

		// Token: 0x040006A9 RID: 1705
		private ArrayList a;

		// Token: 0x040006AA RID: 1706
		private Label a;

		// Token: 0x040006AB RID: 1707
		private Button a;

		// Token: 0x040006AC RID: 1708
		private Button b;

		// Token: 0x040006AD RID: 1709
		private ListBox a;

		// Token: 0x040006AE RID: 1710
		private ListBox b;

		// Token: 0x040006AF RID: 1711
		private Button c;

		// Token: 0x040006B0 RID: 1712
		private Button d;

		// Token: 0x040006B1 RID: 1713
		private Label b;

		// Token: 0x040006B2 RID: 1714
		private Button e;

		// Token: 0x040006B3 RID: 1715
		private bool a = true;

		// Token: 0x040006B4 RID: 1716
		internal Ribbon a;

		// Token: 0x040006B5 RID: 1717
		private CommandCollection a;

		// Token: 0x040006B6 RID: 1718
		private ICollection a;

		// Token: 0x040006B7 RID: 1719
		private EventHandler a;

		// Token: 0x040006B8 RID: 1720
		private Image a;

		// Token: 0x040006B9 RID: 1721
		private static object a = new object();

		// Token: 0x040006BA RID: 1722
		private static object b = new object();

		// Token: 0x040006BB RID: 1723
		private ToolbarOptions a = ToolbarOptions.All;

		// Token: 0x040006BC RID: 1724
		private EventHandler b;
	}
}
