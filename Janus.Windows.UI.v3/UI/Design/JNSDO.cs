using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing;
using System.Resources;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Janus.Windows.UI.CommandBars;
using Janus.Windows.UI.Internal;

namespace Janus.Windows.UI.Design
{
	// Token: 0x02000171 RID: 369
	internal class JNSDO : UserControl, JNSW
	{
		// Token: 0x06001E1B RID: 7707 RVA: 0x000BC07C File Offset: 0x000BA27C
		public JNSDO(UICommandManager manager)
		{
			this.a();
			this.a = manager;
		}

		// Token: 0x06001E1C RID: 7708 RVA: 0x000BC0A0 File Offset: 0x000BA2A0
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.a != null)
			{
				this.a.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06001E1D RID: 7709 RVA: 0x000BC0C0 File Offset: 0x000BA2C0
		private void a()
		{
			ResourceManager resourceManager = new ResourceManager(typeof(JNSDO));
			this.a = new Button();
			this.a = new ListBox();
			this.b = new Button();
			this.a = new Label();
			this.c = new Button();
			this.d = new Button();
			this.e = new Button();
			this.b = new ListBox();
			this.f = new Button();
			this.g = new Button();
			this.b = new Label();
			this.h = new Button();
			this.a = new ComboBox();
			this.i = new Button();
			base.SuspendLayout();
			this.a.Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.a.DialogResult = DialogResult.OK;
			this.a.Location = new Point(414, 340);
			this.a.Name = global::a.a("ᓋᓝᓗᒸᒴ");
			this.a.Size = new Size(80, 24);
			this.a.TabIndex = 10;
			this.a.Text = global::a.a("ᒸᒴ");
			this.a.Visible = false;
			this.a.Anchor = (AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left);
			this.a.Location = new Point(4, 26);
			this.a.Name = global::a.a("ᓕᓋᒫᓊᓜᓎᒬᓘᓖᓖᓊᓗᓍᓜ");
			this.a.Size = new Size(226, 303);
			this.a.TabIndex = 0;
			this.a.MeasureItem += this.b;
			this.a.DrawItem += this.b;
			this.a.SelectedIndexChanged += this.a;
			this.b.Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.b.DialogResult = DialogResult.Cancel;
			this.b.Location = new Point(505, 340);
			this.b.Name = global::a.a("ᓋᓝᓗᒬᓊᓗᓌᓎᓕ");
			this.b.Size = new Size(80, 24);
			this.b.TabIndex = 11;
			this.b.Text = global::a.a("ᒬᓊᓗᓌᓎᓕ");
			this.b.Visible = false;
			this.a.AutoSize = true;
			this.a.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.a.Location = new Point(4, 6);
			this.a.Name = global::a.a("ᓕᓊᓋᓎᓕᒚ");
			this.a.Size = new Size(102, 14);
			this.a.TabIndex = 7;
			this.a.Text = global::a.a("ᒫᓊᓜᓎᒉᒬᓘᓖᓖᓊᓗᓍᓜᒣ");
			this.c.Image = (Bitmap)resourceManager.GetObject(global::a.a("ᓋᓝᓗᒪᓍᓍᒗᒲᓖᓊᓐᓎ"));
			this.c.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.c.Location = new Point(240, 26);
			this.c.Name = global::a.a("ᓋᓝᓗᒪᓍᓍ");
			this.c.Size = new Size(112, 22);
			this.c.TabIndex = 1;
			this.c.Text = global::a.a("ᒉᒉᒉᒉᒉᒉᒉᒉᒉᒪᓍᓍ");
			this.c.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.c.Click += this.b;
			this.d.Image = (Bitmap)resourceManager.GetObject(global::a.a("ᓋᓝᓗᒻᓎᓖᓘᓟᓎᒗᒲᓖᓊᓐᓎ"));
			this.d.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.d.Location = new Point(240, 86);
			this.d.Name = global::a.a("ᓋᓝᓗᒻᓎᓖᓘᓟᓎ");
			this.d.Size = new Size(112, 22);
			this.d.TabIndex = 3;
			this.d.Text = global::a.a("ᒉᒉᒉᒉᒉᒉᒉᒉᒉᒻᓎᓖᓘᓟᓎ");
			this.d.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.d.Click += this.d;
			this.e.Anchor = (AnchorStyles.Bottom | AnchorStyles.Left);
			this.e.Image = (Bitmap)resourceManager.GetObject(global::a.a("ᓋᓝᓗᒪᓍᓍᒷᓎᓠᒗᒲᓖᓊᓐᓎ"));
			this.e.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.e.Location = new Point(8, 340);
			this.e.Name = global::a.a("ᓋᓝᓗᒪᓍᓍᒷᓎᓠ");
			this.e.Size = new Size(134, 22);
			this.e.TabIndex = 9;
			this.e.Text = global::a.a("ᒷᓎᓠᒉᒬᓘᓖᓖᓊᓗᓍᒗᒗᒗ");
			this.e.Click += this.f;
			this.b.Anchor = (AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);
			this.b.Location = new Point(358, 26);
			this.b.Name = global::a.a("ᓕᓋᒬᓘᓖᓖᓊᓗᓍᓜ");
			this.b.Size = new Size(230, 303);
			this.b.TabIndex = 7;
			this.b.MeasureItem += this.a;
			this.b.DrawItem += this.a;
			this.b.SelectedIndexChanged += this.g;
			this.f.Image = (Bitmap)resourceManager.GetObject(global::a.a("ᓋᓝᓗᒶᓘᓟᓎᒾᓙᒗᒲᓖᓊᓐᓎ"));
			this.f.ImageAlign = System.Drawing.ContentAlignment.BottomLeft;
			this.f.Location = new Point(240, 146);
			this.f.Name = global::a.a("ᓋᓝᓗᒶᓘᓟᓎᒾᓙ");
			this.f.Size = new Size(112, 22);
			this.f.TabIndex = 5;
			this.f.Text = global::a.a("ᒉᒉᒉᒉᒉᒶᓘᓟᓎᒉᒾᓙ");
			this.f.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.f.Click += this.h;
			this.g.Image = (Bitmap)resourceManager.GetObject(global::a.a("ᓋᓝᓗᒶᓘᓟᓎᒭᓘᓠᓗᒗᒲᓖᓊᓐᓎ"));
			this.g.ImageAlign = System.Drawing.ContentAlignment.BottomLeft;
			this.g.Location = new Point(240, 176);
			this.g.Name = global::a.a("ᓋᓝᓗᒶᓘᓟᓎᒭᓘᓠᓗ");
			this.g.Size = new Size(112, 22);
			this.g.TabIndex = 6;
			this.g.Text = global::a.a("ᒉᒉᒉᒉᒉᒶᓘᓟᓎᒉᒭᓘᓠᓗ");
			this.g.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.g.Click += this.i;
			this.b.AutoSize = true;
			this.b.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.b.Location = new Point(362, 6);
			this.b.Name = global::a.a("ᓕᓊᓋᓎᓕᒛ");
			this.b.Size = new Size(71, 14);
			this.b.TabIndex = 7;
			this.b.Text = global::a.a("ᒬᓘᓖᓖᓊᓗᓍᓜᒣ");
			this.h.Image = (Bitmap)resourceManager.GetObject(global::a.a("ᓋᓝᓗᒬᓕᓎᓊᓛᒗᒲᓖᓊᓐᓎ"));
			this.h.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.h.Location = new Point(240, 116);
			this.h.Name = global::a.a("ᓋᓝᓗᒬᓕᓎᓊᓛ");
			this.h.Size = new Size(112, 22);
			this.h.TabIndex = 4;
			this.h.Text = global::a.a("ᒉᒉᒉᒉᒉᒉᒬᓕᓎᓊᓛ");
			this.h.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.h.Click += this.e;
			this.a.DropDownStyle = ComboBoxStyle.DropDownList;
			this.a.Location = new Point(102, 2);
			this.a.Name = global::a.a("ᓌᓋᓘᒬᓊᓝᓎᓐᓘᓛᓒᓎᓜ");
			this.a.Size = new Size(128, 21);
			this.a.TabIndex = 8;
			this.a.SelectedIndexChanged += this.j;
			this.i.Image = (Bitmap)resourceManager.GetObject(global::a.a("ᓋᓝᓗᒪᓍᓍᒼᓎᓙᓊᓛᓊᓝᓘᓛᒗᒲᓖᓊᓐᓎ"));
			this.i.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.i.Location = new Point(240, 56);
			this.i.Name = global::a.a("ᓋᓝᓗᒪᓍᓍᒼᓎᓙᓊᓛᓊᓝᓘᓛ");
			this.i.Size = new Size(112, 22);
			this.i.TabIndex = 2;
			this.i.Text = global::a.a("ᒉᒉᒉᒉᒉᒉᒪᓍᓍᒉᒼᓎᓙᓊᓛᓊᓝᓘᓛ");
			this.i.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.i.Click += this.c;
			base.Controls.AddRange(new Control[]
			{
				this.a,
				this.h,
				this.b,
				this.e,
				this.c,
				this.a,
				this.a,
				this.a,
				this.b,
				this.d,
				this.f,
				this.g,
				this.b,
				this.i
			});
			this.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			base.Name = global::a.a("ᒷᓎᓠᒬᓘᓖᓖᓊᓗᓍᒹᓊᓐᓎ");
			base.Size = new Size(596, 372);
			base.ResumeLayout(false);
		}

		// Token: 0x06001E1E RID: 7710 RVA: 0x000BCB28 File Offset: 0x000BAD28
		private void a(object A_1, MeasureItemEventArgs A_2)
		{
			try
			{
				if (this.a != null)
				{
					UICommand uicommand = (UICommand)this.b.Items[A_2.Index];
					JNSE a_ = new JNSE(uicommand, uicommand.p());
					if (uicommand.CommandType == CommandType.Separator)
					{
						A_2.ItemHeight = 8;
					}
					else
					{
						A_2.ItemHeight = this.a.a(uicommand, this.b.Font);
					}
					this.b.a(a_);
				}
			}
			catch
			{
			}
		}

		// Token: 0x06001E1F RID: 7711 RVA: 0x000BCBB8 File Offset: 0x000BADB8
		private void b(object A_1, MeasureItemEventArgs A_2)
		{
			try
			{
				if (this.a != null)
				{
					UICommand uicommand = (UICommand)this.a.Items[A_2.Index];
					JNSE a_ = new JNSE(uicommand, uicommand.p());
					A_2.ItemHeight = this.a.a(uicommand, this.a.Font);
					this.a.a(a_);
				}
			}
			catch
			{
			}
		}

		// Token: 0x06001E20 RID: 7712 RVA: 0x000BCC34 File Offset: 0x000BAE34
		private void a(object A_1, DrawItemEventArgs A_2)
		{
			try
			{
				JNSE jnse = (JNSE)this.b.a(A_2.Index);
				jnse.d((A_2.State & DrawItemState.Selected) != DrawItemState.None);
				this.a.a(A_2.Graphics, jnse, A_2.Bounds);
			}
			catch
			{
			}
		}

		// Token: 0x06001E21 RID: 7713 RVA: 0x000BCC9C File Offset: 0x000BAE9C
		private void b(object A_1, DrawItemEventArgs A_2)
		{
			try
			{
				JNSE jnse = (JNSE)this.a.a(A_2.Index);
				jnse.d((A_2.State & DrawItemState.Selected) != DrawItemState.None);
				this.a.a(A_2.Graphics, jnse, A_2.Bounds);
			}
			catch
			{
			}
		}

		// Token: 0x06001E22 RID: 7714 RVA: 0x000BCD04 File Offset: 0x000BAF04
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			this.b = new JNSCE(this.b);
			this.a = new JNSCE(this.a);
			this.a.BackColor = SystemColors.Control;
			this.b.BackColor = SystemColors.Control;
			if (this.c() != null)
			{
				this.a = new JNSBX(this.c());
				ON item = new ON(null, global::a.a("ᒪᓕᓕᒉᒬᓘᓖᓖᓊᓗᓍᓜ"));
				this.a.Items.Add(item);
				foreach (object obj in this.c().Categories)
				{
					UICommandCategory uicommandCategory = (UICommandCategory)obj;
					item = new ON(uicommandCategory, uicommandCategory.CategoryName);
					this.a.Items.Add(item);
				}
				this.a.SelectedIndex = 0;
				this.a.DisplayMember = global::a.a("ᒷᓊᓖᓎ");
				this.a.ValueMember = global::a.a("ᒸᓋᓓᓎᓌᓝ");
			}
			if (this.a.Items.Count == 0)
			{
				this.c.Enabled = false;
			}
			else
			{
				this.a.SelectedIndex = 0;
				this.c.Enabled = true;
			}
			this.a.DrawMode = DrawMode.OwnerDrawVariable;
			this.b.DrawMode = DrawMode.Normal;
			this.b.DrawMode = DrawMode.OwnerDrawVariable;
			this.d();
		}

		// Token: 0x06001E23 RID: 7715 RVA: 0x000BCE9C File Offset: 0x000BB09C
		private void b()
		{
			this.b.DrawMode = DrawMode.Normal;
			if (this.b != null)
			{
				this.b.Clear();
			}
			this.b.Items.Clear();
			for (int i = 0; i < this.a.Count; i++)
			{
				this.b.Items.Add(this.a[i]);
			}
			this.b.DrawMode = DrawMode.OwnerDrawVariable;
			this.b.Refresh();
			this.d();
		}

		// Token: 0x06001E24 RID: 7716 RVA: 0x000BCF28 File Offset: 0x000BB128
		private void a(UICommandCategory A_1)
		{
			this.a.Items.Clear();
			if (this.a != null)
			{
				this.a.Clear();
			}
			UICommand uicommand = null;
			UICommandCollection uicommandCollection = (UICommandCollection)this.a;
			this.a = true;
			foreach (object obj in uicommandCollection)
			{
				UICommand uicommand2 = (UICommand)obj;
				if (!uicommand2.c())
				{
					this.a = false;
					break;
				}
			}
			if (uicommandCollection.a is UICommand)
			{
				uicommand = (UICommand)uicommandCollection.a;
			}
			if (A_1 == null)
			{
				using (IEnumerator enumerator2 = this.c().Commands.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						object obj2 = enumerator2.Current;
						UICommand uicommand3 = (UICommand)obj2;
						if (!uicommand3.ag() && uicommand3 != uicommand)
						{
							this.a.Items.Add(uicommand3);
						}
					}
					goto IL_14D;
				}
			}
			UICommand[] commandsByCategory = this.c().Commands.GetCommandsByCategory(A_1);
			foreach (UICommand uicommand4 in commandsByCategory)
			{
				if (!uicommand4.ag() && uicommand4 != uicommand)
				{
					this.a.Items.Add(uicommand4);
				}
			}
			IL_14D:
			this.a.Invalidate();
		}

		// Token: 0x06001E25 RID: 7717 RVA: 0x000BD0AC File Offset: 0x000BB2AC
		public UICommandManager c()
		{
			return this.a;
		}

		// Token: 0x06001E26 RID: 7718 RVA: 0x000BD0B4 File Offset: 0x000BB2B4
		private void d()
		{
			this.h.Enabled = (this.a && this.a.Count > 0);
			if (this.b.SelectedIndex < 0)
			{
				this.g.Enabled = false;
				this.f.Enabled = false;
				this.d.Enabled = false;
				return;
			}
			this.g.Enabled = (this.b.SelectedIndex < this.b.Items.Count - 1);
			this.f.Enabled = (this.b.SelectedIndex > 0);
			UICommand uicommand = (UICommand)this.b.SelectedItem;
			if (uicommand.c())
			{
				this.d.Enabled = (this.b.SelectedIndex != -1);
				return;
			}
			this.d.Enabled = false;
		}

		// Token: 0x17000512 RID: 1298
		// (get) Token: 0x06001E27 RID: 7719 RVA: 0x000BD19D File Offset: 0x000BB39D
		// (set) Token: 0x06001E28 RID: 7720 RVA: 0x000BD1A5 File Offset: 0x000BB3A5
		object JNSW.SelectedObject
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
					this.e();
				}
			}
		}

		// Token: 0x06001E29 RID: 7721 RVA: 0x000BD1D0 File Offset: 0x000BB3D0
		private void e()
		{
			this.a = (UICommandCollection)this.a;
			this.a(null);
			this.b();
		}

		// Token: 0x14000087 RID: 135
		// (add) Token: 0x06001E2A RID: 7722 RVA: 0x000BD1F0 File Offset: 0x000BB3F0
		// (remove) Token: 0x06001E2B RID: 7723 RVA: 0x000BD209 File Offset: 0x000BB409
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

		// Token: 0x06001E2C RID: 7724 RVA: 0x000BD222 File Offset: 0x000BB422
		protected virtual void OnDisableCancel(EventArgs e)
		{
			if (this.a != null)
			{
				this.a(this, e);
			}
		}

		// Token: 0x06001E2D RID: 7725 RVA: 0x000BD23C File Offset: 0x000BB43C
		bool JNSW.CommitChanges()
		{
			if (this.a != null)
			{
				IComponent component = this.a.a as IComponent;
				if (component != null && component.Site != null)
				{
					IComponentChangeService componentChangeService = (IComponentChangeService)component.Site.GetService(typeof(IComponentChangeService));
					if (componentChangeService != null)
					{
						componentChangeService.OnComponentChanging(component, TypeDescriptor.GetProperties(component)[global::a.a("ᒬᓘᓖᓖᓊᓗᓍᓜ")]);
						componentChangeService.OnComponentChanged(component, TypeDescriptor.GetProperties(component)[global::a.a("ᒬᓘᓖᓖᓊᓗᓍᓜ")], null, null);
					}
				}
			}
			return true;
		}

		// Token: 0x06001E2E RID: 7726 RVA: 0x000BD2C6 File Offset: 0x000BB4C6
		void JNSW.SetSite(ISite site)
		{
		}

		// Token: 0x17000513 RID: 1299
		// (get) Token: 0x06001E2F RID: 7727 RVA: 0x000BD2C8 File Offset: 0x000BB4C8
		// (set) Token: 0x06001E30 RID: 7728 RVA: 0x000BD2D0 File Offset: 0x000BB4D0
		Image JNSW.ItemImage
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

		// Token: 0x14000088 RID: 136
		// (add) Token: 0x06001E31 RID: 7729 RVA: 0x000BD335 File Offset: 0x000BB535
		// (remove) Token: 0x06001E32 RID: 7730 RVA: 0x000BD348 File Offset: 0x000BB548
		event EventHandler JNSW.SelectedObjectChanged
		{
			add
			{
				base.Events.AddHandler(JNSDO.a, value);
			}
			remove
			{
				base.Events.RemoveHandler(JNSDO.a, value);
			}
		}

		// Token: 0x14000089 RID: 137
		// (add) Token: 0x06001E33 RID: 7731 RVA: 0x000BD35B File Offset: 0x000BB55B
		// (remove) Token: 0x06001E34 RID: 7732 RVA: 0x000BD36E File Offset: 0x000BB56E
		event EventHandler JNSW.RefreshTree
		{
			add
			{
				base.Events.AddHandler(JNSDO.b, value);
			}
			remove
			{
				base.Events.RemoveHandler(JNSDO.b, value);
			}
		}

		// Token: 0x06001E35 RID: 7733 RVA: 0x000BD384 File Offset: 0x000BB584
		private void a(EventArgs A_1)
		{
			EventHandler eventHandler = base.Events[JNSDO.b] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, A_1);
			}
		}

		// Token: 0x06001E36 RID: 7734 RVA: 0x000BD3B4 File Offset: 0x000BB5B4
		private void b(EventArgs A_1)
		{
			EventHandler eventHandler = base.Events[JNSDO.a] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, A_1);
			}
		}

		// Token: 0x06001E37 RID: 7735 RVA: 0x000BD3E4 File Offset: 0x000BB5E4
		bool JNSW.Support(ToolbarOptions option)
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

		// Token: 0x1400008A RID: 138
		// (add) Token: 0x06001E38 RID: 7736 RVA: 0x000BD47B File Offset: 0x000BB67B
		// (remove) Token: 0x06001E39 RID: 7737 RVA: 0x000BD494 File Offset: 0x000BB694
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

		// Token: 0x06001E3A RID: 7738 RVA: 0x000BD4AD File Offset: 0x000BB6AD
		protected virtual void OnDataChanged(EventArgs e)
		{
			if (this.b != null)
			{
				this.b(this, e);
			}
		}

		// Token: 0x06001E3B RID: 7739 RVA: 0x000BD4C4 File Offset: 0x000BB6C4
		private void a(object A_1, EventArgs A_2)
		{
			if (this.a.SelectedIndex < 0)
			{
				this.c.Enabled = false;
				return;
			}
			this.c.Enabled = true;
		}

		// Token: 0x06001E3C RID: 7740 RVA: 0x000BD4F0 File Offset: 0x000BB6F0
		private void b(object A_1, EventArgs A_2)
		{
			if (this.a.SelectedItem != null)
			{
				UICommand uicommand = (UICommand)this.a.SelectedItem;
				UICommand uicommand2 = new UICommand(uicommand);
				UICommand uicommand3 = this.a.a as UICommand;
				if (uicommand3 != null)
				{
					foreach (object obj in uicommand.Commands)
					{
						UICommand uicommand4 = (UICommand)obj;
						if (uicommand4.BaseCommand == uicommand3)
						{
							MessageBox.Show(string.Concat(new string[]
							{
								global::a.a("ᒽᓑᓎᒉᓌᓘᓖᓖᓊᓗᓍᒉᓌᓊᓗᓗᓘᓝᒉᓋᓎᒉᓊᓍᓍᓎᓍᒉᓋᓎᓌᓊᓞᓜᓎᒉᓌᓘᓖᓖᓊᓗᓍᒉᒐ"),
								uicommand3.Key,
								global::a.a("ᒐᒉᓒᓜᒉᓊᓕᓛᓎᓊᓍᓢᒉᓊᒉᓌᓑᓒᓕᓍᒉᓘᓏᒉᓌᓘᓖᓖᓊᓗᓍᒉᒐ"),
								uicommand.Key,
								global::a.a("ᒐᒗ")
							}));
							return;
						}
					}
				}
				this.a.Add(uicommand2);
				this.b();
				this.b.SelectedItem = uicommand2;
				this.a(EventArgs.Empty);
			}
		}

		// Token: 0x06001E3D RID: 7741 RVA: 0x000BD610 File Offset: 0x000BB810
		private void c(object A_1, EventArgs A_2)
		{
			UICommand uicommand = this.a.AddSeparator();
			uicommand.Key = global::a.a("ᒼᓎᓙᓊᓛᓊᓝᓘᓛ");
			this.b();
			this.b.SelectedItem = uicommand;
			this.a(EventArgs.Empty);
		}

		// Token: 0x06001E3E RID: 7742 RVA: 0x000BD658 File Offset: 0x000BB858
		private void d(object A_1, EventArgs A_2)
		{
			if (this.b.SelectedItem != null)
			{
				UICommand command = (UICommand)this.b.SelectedItem;
				this.a.Remove(command);
				this.b();
				this.a(EventArgs.Empty);
			}
		}

		// Token: 0x06001E3F RID: 7743 RVA: 0x000BD6A0 File Offset: 0x000BB8A0
		private void e(object A_1, EventArgs A_2)
		{
			this.a.Clear();
			this.b();
			this.a(EventArgs.Empty);
		}

		// Token: 0x06001E40 RID: 7744 RVA: 0x000BD6C0 File Offset: 0x000BB8C0
		private void f(object A_1, EventArgs A_2)
		{
			JNSP jnsp = new JNSP();
			UICommand uicommand = jnsp.a(this.c(), this.c().ImageList, this.c().LargeImageList);
			if (uicommand != null)
			{
				this.a.Commands.Add(uicommand);
				uicommand.a = this.a;
				this.a(null);
				this.a.SelectedItem = uicommand;
				this.a(EventArgs.Empty);
			}
		}

		// Token: 0x06001E41 RID: 7745 RVA: 0x000BD734 File Offset: 0x000BB934
		private void g(object A_1, EventArgs A_2)
		{
			this.d();
		}

		// Token: 0x06001E42 RID: 7746 RVA: 0x000BD73C File Offset: 0x000BB93C
		private void h(object A_1, EventArgs A_2)
		{
			if (this.b.SelectedIndex > 0)
			{
				int selectedIndex = this.b.SelectedIndex;
				this.a.a(selectedIndex);
				this.b();
				this.b.SelectedIndex = selectedIndex - 1;
				this.a(EventArgs.Empty);
			}
		}

		// Token: 0x06001E43 RID: 7747 RVA: 0x000BD790 File Offset: 0x000BB990
		private void i(object A_1, EventArgs A_2)
		{
			int selectedIndex = this.b.SelectedIndex;
			if (selectedIndex >= 0 && selectedIndex < this.a.Count - 1)
			{
				this.a.b(selectedIndex);
				this.b();
				this.b.SelectedIndex = selectedIndex + 1;
				this.a(EventArgs.Empty);
			}
		}

		// Token: 0x06001E44 RID: 7748 RVA: 0x000BD7E8 File Offset: 0x000BB9E8
		private void j(object A_1, EventArgs A_2)
		{
			if (this.a.SelectedItem != null)
			{
				ON on = (ON)this.a.SelectedItem;
				UICommandCategory a_ = null;
				if (on.Object != null)
				{
					a_ = (UICommandCategory)on.Object;
				}
				this.a(a_);
			}
		}

		// Token: 0x04000CFA RID: 3322
		private IContainer a;

		// Token: 0x04000CFB RID: 3323
		private Button a;

		// Token: 0x04000CFC RID: 3324
		private Button b;

		// Token: 0x04000CFD RID: 3325
		private Label a;

		// Token: 0x04000CFE RID: 3326
		private Button c;

		// Token: 0x04000CFF RID: 3327
		private Button d;

		// Token: 0x04000D00 RID: 3328
		private Button e;

		// Token: 0x04000D01 RID: 3329
		private ListBox a;

		// Token: 0x04000D02 RID: 3330
		private ListBox b;

		// Token: 0x04000D03 RID: 3331
		private Button f;

		// Token: 0x04000D04 RID: 3332
		private Button g;

		// Token: 0x04000D05 RID: 3333
		private Label b;

		// Token: 0x04000D06 RID: 3334
		private Button h;

		// Token: 0x04000D07 RID: 3335
		private JNSCE a;

		// Token: 0x04000D08 RID: 3336
		private ComboBox a;

		// Token: 0x04000D09 RID: 3337
		private Button i;

		// Token: 0x04000D0A RID: 3338
		private JNSCE b;

		// Token: 0x04000D0B RID: 3339
		private UICommandCollection a;

		// Token: 0x04000D0C RID: 3340
		private JNSBX a;

		// Token: 0x04000D0D RID: 3341
		private bool a = true;

		// Token: 0x04000D0E RID: 3342
		internal UICommandManager a;

		// Token: 0x04000D0F RID: 3343
		private ICollection a;

		// Token: 0x04000D10 RID: 3344
		private EventHandler a;

		// Token: 0x04000D11 RID: 3345
		private Image a;

		// Token: 0x04000D12 RID: 3346
		private static object a = new object();

		// Token: 0x04000D13 RID: 3347
		private static object b = new object();

		// Token: 0x04000D14 RID: 3348
		private ToolbarOptions a = ToolbarOptions.All;

		// Token: 0x04000D15 RID: 3349
		private EventHandler b;
	}
}
