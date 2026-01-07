using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace Janus.Windows.Ribbon.Design
{
	// Token: 0x0200007D RID: 125
	[ToolboxItem(false)]
	internal class JNSAA : UserControl, JNSZ
	{
		// Token: 0x06000B60 RID: 2912 RVA: 0x0004CA61 File Offset: 0x0004AC61
		internal JNSAA(RibbonStatusBar statusBar)
		{
			this.x();
			this.a.CommandsVisibleIfAvailable = false;
			this.a = statusBar;
		}

		// Token: 0x06000B61 RID: 2913 RVA: 0x0004CA8A File Offset: 0x0004AC8A
		internal JNSAA(Ribbon ribbon)
		{
			this.x();
			this.a.CommandsVisibleIfAvailable = false;
			this.a = ribbon;
		}

		// Token: 0x06000B62 RID: 2914 RVA: 0x0004CAB3 File Offset: 0x0004ACB3
		public JNSAA()
		{
			this.x();
			this.a.CommandsVisibleIfAvailable = false;
		}

		// Token: 0x06000B63 RID: 2915 RVA: 0x0004CAD5 File Offset: 0x0004ACD5
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.a != null)
			{
				this.a.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000B64 RID: 2916 RVA: 0x0004CAF4 File Offset: 0x0004ACF4
		internal void a()
		{
			if (this.a != null)
			{
				this.a.G();
				return;
			}
			this.a.e();
		}

		// Token: 0x17000215 RID: 533
		// (get) Token: 0x06000B65 RID: 2917 RVA: 0x0004CB15 File Offset: 0x0004AD15
		// (set) Token: 0x06000B66 RID: 2918 RVA: 0x0004CB1D File Offset: 0x0004AD1D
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
					this.c();
				}
			}
		}

		// Token: 0x06000B67 RID: 2919 RVA: 0x0004CB48 File Offset: 0x0004AD48
		private void b()
		{
			CommandCollection commandCollection = this.a as CommandCollection;
			if (commandCollection != null)
			{
				if (commandCollection.a.CanBeParentTo(CommandType.StatusBarPanel) && this.a != null)
				{
					ToolStripMenuItem toolStripMenuItem = new ToolStripMenuItem(global::a.a("ᒼᓝᓊᓝᓞᓜᒫᓊᓛᒉᒹᓊᓗᓎᓕ"));
					toolStripMenuItem.Image = this.a.Images[13];
					toolStripMenuItem.Name = global::a.a("ᒹᓊᓗᓎᓕ");
					toolStripMenuItem.Click += this.l;
					this.a.DropDownItems.Add(toolStripMenuItem);
				}
				if (commandCollection.a.CanBeParentTo(CommandType.SmallButton))
				{
					ToolStripMenuItem toolStripMenuItem2 = new ToolStripMenuItem(global::a.a("ᒫᓞᓝᓝᓘᓗᒉᒬᓘᓖᓖᓊᓗᓍ"));
					toolStripMenuItem2.Image = this.a.Images[13];
					toolStripMenuItem2.Name = global::a.a("ᒫᓞᓝᓝᓘᓗ");
					toolStripMenuItem2.Click += this.m;
					this.a.DropDownItems.Add(toolStripMenuItem2);
				}
				if (commandCollection.a.CanBeParentTo(CommandType.DropDownButton))
				{
					ToolStripMenuItem toolStripMenuItem3 = new ToolStripMenuItem(global::a.a("ᒭᓛᓘᓙᒭᓘᓠᓗᒉᒬᓘᓖᓖᓊᓗᓍ"));
					toolStripMenuItem3.Image = this.a.Images[15];
					toolStripMenuItem3.Name = global::a.a("ᒭᓛᓘᓙᒭᓘᓠᓗᒫᓞᓝᓝᓘᓗ");
					toolStripMenuItem3.Click += this.e;
					this.a.DropDownItems.Add(toolStripMenuItem3);
				}
				if (commandCollection.a.CanBeParentTo(CommandType.ButtonGroup))
				{
					ToolStripMenuItem toolStripMenuItem4 = new ToolStripMenuItem(global::a.a("ᒫᓞᓝᓝᓘᓗᒉᒰᓛᓘᓞᓙ"));
					toolStripMenuItem4.Image = this.a.Images[10];
					toolStripMenuItem4.Name = global::a.a("ᒫᓞᓝᓝᓘᓗᒰᓛᓘᓞᓙ");
					toolStripMenuItem4.Click += this.j;
					this.a.DropDownItems.Add(toolStripMenuItem4);
				}
				if (commandCollection.a.CanBeParentTo(CommandType.Box))
				{
					ToolStripMenuItem toolStripMenuItem5 = new ToolStripMenuItem(global::a.a("ᒬᓘᓖᓖᓊᓗᓍᒉᒫᓘᓡ"));
					toolStripMenuItem5.Image = this.a.Images[14];
					toolStripMenuItem5.Name = global::a.a("ᒫᓘᓡ");
					toolStripMenuItem5.Click += this.k;
					this.a.DropDownItems.Add(toolStripMenuItem5);
				}
				if (commandCollection.a.CanBeParentTo(CommandType.Separator))
				{
					ToolStripMenuItem toolStripMenuItem6 = new ToolStripMenuItem(global::a.a("ᒼᓎᓙᓊᓛᓊᓝᓘᓛ"));
					toolStripMenuItem6.Image = this.a.Images[20];
					toolStripMenuItem6.Click += this.b;
					toolStripMenuItem6.Name = global::a.a("ᒼᓎᓙᓊᓛᓊᓝᓘᓛ");
					this.a.DropDownItems.Add(toolStripMenuItem6);
				}
				if (commandCollection.a.CanBeParentTo(CommandType.Label))
				{
					ToolStripMenuItem toolStripMenuItem7 = new ToolStripMenuItem(global::a.a("ᒵᓊᓋᓎᓕ"));
					toolStripMenuItem7.Image = this.a.Images[19];
					toolStripMenuItem7.Click += this.c;
					toolStripMenuItem7.Name = global::a.a("ᒵᓊᓋᓎᓕ");
					this.a.DropDownItems.Add(toolStripMenuItem7);
				}
				if (commandCollection.a.CanBeParentTo(CommandType.ContainerControl))
				{
					ToolStripMenuItem toolStripMenuItem8 = new ToolStripMenuItem(global::a.a("ᒬᓘᓖᓋᓘᒫᓘᓡ"));
					toolStripMenuItem8.Image = this.a.Images[12];
					toolStripMenuItem8.Click += this.g;
					toolStripMenuItem8.Name = global::a.a("ᒬᓘᓖᓋᓘᒫᓘᓡ");
					this.a.DropDownItems.Add(toolStripMenuItem8);
					toolStripMenuItem8 = new ToolStripMenuItem(global::a.a("ᒬᓑᓎᓌᓔᒫᓘᓡ"));
					toolStripMenuItem8.Image = this.a.Images[11];
					toolStripMenuItem8.Click += this.f;
					toolStripMenuItem8.Name = global::a.a("ᒬᓑᓎᓌᓔᒫᓘᓡ");
					this.a.DropDownItems.Add(toolStripMenuItem8);
					toolStripMenuItem8 = new ToolStripMenuItem(global::a.a("ᒽᓎᓡᓝᒫᓘᓡ"));
					toolStripMenuItem8.Image = this.a.Images[17];
					toolStripMenuItem8.Click += this.h;
					toolStripMenuItem8.Name = global::a.a("ᒽᓎᓡᓝᒫᓘᓡ");
					this.a.DropDownItems.Add(toolStripMenuItem8);
					toolStripMenuItem8 = new ToolStripMenuItem(global::a.a("ᒬᓘᓗᓝᓊᓒᓗᓎᓛᒬᓘᓗᓝᓛᓘᓕ"));
					toolStripMenuItem8.Image = this.a.Images[16];
					toolStripMenuItem8.Name = global::a.a("ᒬᓘᓗᓝᓊᓒᓗᓎᓛᒬᓘᓗᓝᓛᓘᓕ");
					toolStripMenuItem8.Click += this.i;
					this.a.DropDownItems.Add(toolStripMenuItem8);
				}
				if (commandCollection.a.CanBeParentTo(CommandType.Gallery))
				{
					ToolStripMenuItem toolStripMenuItem9 = new ToolStripMenuItem(global::a.a("ᒰᓊᓕᓕᓎᓛᓢ"));
					toolStripMenuItem9.Image = this.a.Images[18];
					toolStripMenuItem9.Click += this.d;
					toolStripMenuItem9.Name = global::a.a("ᒰᓊᓕᓕᓎᓛᓢ");
					this.a.DropDownItems.Add(toolStripMenuItem9);
				}
				this.a.ShowDropDownArrow = true;
				return;
			}
			this.a.DropDown = null;
			this.a.ShowDropDownArrow = false;
		}

		// Token: 0x06000B68 RID: 2920 RVA: 0x0004D098 File Offset: 0x0004B298
		private void c()
		{
			if (this.a == null)
			{
				this.a = JNSAA.CollectionType.None;
			}
			else if (this.a is CommandCollection)
			{
				this.a = JNSAA.CollectionType.Commands;
			}
			else if (this.a is RibbonGroupCollection)
			{
				this.a = JNSAA.CollectionType.Groups;
			}
			else if (this.a is RibbonTabCollection)
			{
				this.a = JNSAA.CollectionType.Tabs;
			}
			else if (this.a is RibbonContextualTabCollection)
			{
				this.a = JNSAA.CollectionType.ContextualTabs;
			}
			else if (this.a is GalleryItemCollection)
			{
				this.a = JNSAA.CollectionType.GalleryItems;
			}
			this.b();
			this.a = new ArrayList(this.a.Count);
			foreach (object value in this.a)
			{
				this.a.Add(value);
			}
			this.d();
			if (this.a.Items.Count > 0)
			{
				this.a.SelectedIndex = 0;
			}
			this.k();
		}

		// Token: 0x06000B69 RID: 2921 RVA: 0x0004D1B8 File Offset: 0x0004B3B8
		private void d()
		{
			this.a.DrawMode = DrawMode.Normal;
			this.a.Items.Clear();
			for (int i = 0; i < this.a.Count; i++)
			{
				this.a.Items.Add(new DictionaryEntry(this.a(i, this.a[i]), this.a[i]));
			}
			this.a.DrawMode = DrawMode.OwnerDrawFixed;
			this.a.Invalidate();
		}

		// Token: 0x06000B6A RID: 2922 RVA: 0x0004D248 File Offset: 0x0004B448
		private string a(int A_1, object A_2)
		{
			PropertyDescriptor propertyDescriptor = TypeDescriptor.GetProperties(A_2).Find(global::a.a("ᒴᓎᓢ"), true);
			string text = global::a.a("");
			if (propertyDescriptor == null)
			{
				propertyDescriptor = TypeDescriptor.GetProperties(A_2).Find(global::a.a("ᒷᓊᓖᓎ"), true);
			}
			if (propertyDescriptor == null)
			{
				propertyDescriptor = TypeDescriptor.GetProperties(A_2).Find(global::a.a("ᒬᓊᓝᓎᓐᓘᓛᓢᒷᓊᓖᓎ"), true);
			}
			if (propertyDescriptor != null)
			{
				text = (string)propertyDescriptor.GetValue(A_2);
			}
			if (text.Length > 0)
			{
				return string.Concat(new object[]
				{
					global::a.a("ᓄ"),
					A_1,
					global::a.a("ᓆᒉᒖᒉᒐ"),
					text,
					global::a.a("ᒐ")
				});
			}
			return string.Concat(new object[]
			{
				global::a.a("ᓄ"),
				A_1,
				global::a.a("ᓆᒉᒖᒉᓤ"),
				A_2.GetType().Name,
				global::a.a("ᓦ")
			});
		}

		// Token: 0x1400003D RID: 61
		// (add) Token: 0x06000B6B RID: 2923 RVA: 0x0004D351 File Offset: 0x0004B551
		// (remove) Token: 0x06000B6C RID: 2924 RVA: 0x0004D36A File Offset: 0x0004B56A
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

		// Token: 0x06000B6D RID: 2925 RVA: 0x0004D383 File Offset: 0x0004B583
		protected virtual void OnDataChanged(EventArgs e)
		{
			if (this.a != null)
			{
				this.a(this, e);
			}
		}

		// Token: 0x1400003E RID: 62
		// (add) Token: 0x06000B6E RID: 2926 RVA: 0x0004D39A File Offset: 0x0004B59A
		// (remove) Token: 0x06000B6F RID: 2927 RVA: 0x0004D3B3 File Offset: 0x0004B5B3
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

		// Token: 0x06000B70 RID: 2928 RVA: 0x0004D3CC File Offset: 0x0004B5CC
		protected virtual void OnDisableCancel(EventArgs e)
		{
			if (this.b != null)
			{
				this.b(this, e);
			}
		}

		// Token: 0x06000B71 RID: 2929 RVA: 0x0004D3E3 File Offset: 0x0004B5E3
		bool JNSZ.CommitChanges()
		{
			return this.e();
		}

		// Token: 0x17000216 RID: 534
		// (get) Token: 0x06000B72 RID: 2930 RVA: 0x0004D3EB File Offset: 0x0004B5EB
		// (set) Token: 0x06000B73 RID: 2931 RVA: 0x0004D3F4 File Offset: 0x0004B5F4
		Image JNSZ.ItemImage
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
				int num = (int)this.a.Font.GetHeight() + 2;
				if (this.a != null && this.a.Height + 2 > num)
				{
					num = this.a.Height + 2;
				}
				this.a.ItemHeight = num;
				this.a.Refresh();
			}
		}

		// Token: 0x06000B74 RID: 2932 RVA: 0x0004D459 File Offset: 0x0004B659
		void JNSZ.SetSite(ISite site)
		{
		}

		// Token: 0x06000B75 RID: 2933 RVA: 0x0004D45C File Offset: 0x0004B65C
		private bool e()
		{
			switch (this.a)
			{
			case JNSAA.CollectionType.Commands:
				return this.f();
			case JNSAA.CollectionType.Groups:
				return this.g();
			case JNSAA.CollectionType.Tabs:
				return this.j();
			case JNSAA.CollectionType.ContextualTabs:
				return this.h();
			case JNSAA.CollectionType.GalleryItems:
				return this.i();
			default:
				return true;
			}
		}

		// Token: 0x06000B76 RID: 2934 RVA: 0x0004D4B4 File Offset: 0x0004B6B4
		private bool f()
		{
			CommandCollection commandCollection = (CommandCollection)this.a;
			ArrayList arrayList = new ArrayList();
			foreach (object obj in commandCollection)
			{
				CommandBase value = (CommandBase)obj;
				arrayList.Add(value);
			}
			commandCollection.a();
			CommandBase[] array = new CommandBase[this.a.Count];
			this.a.CopyTo(array);
			commandCollection.AddRange(array);
			foreach (object obj2 in arrayList)
			{
				CommandBase commandBase = (CommandBase)obj2;
				if (!commandCollection.Contains(commandBase))
				{
					commandBase.Dispose();
				}
			}
			this.a();
			this.a(EventArgs.Empty);
			return true;
		}

		// Token: 0x06000B77 RID: 2935 RVA: 0x0004D5B4 File Offset: 0x0004B7B4
		private bool g()
		{
			RibbonGroupCollection ribbonGroupCollection = (RibbonGroupCollection)this.a;
			ArrayList arrayList = new ArrayList();
			foreach (object obj in ribbonGroupCollection)
			{
				RibbonGroup value = (RibbonGroup)obj;
				arrayList.Add(value);
			}
			ribbonGroupCollection.a();
			RibbonGroup[] array = new RibbonGroup[this.a.Count];
			this.a.CopyTo(array);
			ribbonGroupCollection.AddRange(array);
			foreach (object obj2 in arrayList)
			{
				RibbonGroup ribbonGroup = (RibbonGroup)obj2;
				if (!ribbonGroupCollection.Contains(ribbonGroup))
				{
					ribbonGroup.Dispose();
				}
			}
			this.a();
			this.a(EventArgs.Empty);
			return true;
		}

		// Token: 0x06000B78 RID: 2936 RVA: 0x0004D6B4 File Offset: 0x0004B8B4
		private bool h()
		{
			RibbonContextualTabCollection ribbonContextualTabCollection = (RibbonContextualTabCollection)this.a;
			ArrayList arrayList = new ArrayList();
			foreach (object obj in ribbonContextualTabCollection)
			{
				RibbonContextualTab value = (RibbonContextualTab)obj;
				arrayList.Add(value);
			}
			ribbonContextualTabCollection.a();
			RibbonContextualTab[] array = new RibbonContextualTab[this.a.Count];
			this.a.CopyTo(array);
			ribbonContextualTabCollection.AddRange(array);
			foreach (object obj2 in arrayList)
			{
				RibbonContextualTab ribbonContextualTab = (RibbonContextualTab)obj2;
				if (!ribbonContextualTabCollection.Contains(ribbonContextualTab))
				{
					ribbonContextualTab.Dispose();
				}
			}
			this.a();
			this.a(EventArgs.Empty);
			return true;
		}

		// Token: 0x06000B79 RID: 2937 RVA: 0x0004D7B4 File Offset: 0x0004B9B4
		private bool i()
		{
			GalleryItemCollection galleryItemCollection = (GalleryItemCollection)this.a;
			ArrayList arrayList = new ArrayList();
			foreach (object obj in galleryItemCollection)
			{
				GalleryItem value = (GalleryItem)obj;
				arrayList.Add(value);
			}
			galleryItemCollection.a();
			GalleryItem[] array = new GalleryItem[this.a.Count];
			this.a.CopyTo(array);
			galleryItemCollection.AddRange(array);
			foreach (object obj2 in arrayList)
			{
				GalleryItem galleryItem = (GalleryItem)obj2;
				if (!galleryItemCollection.Contains(galleryItem))
				{
					galleryItem.Dispose();
				}
			}
			this.a();
			this.a(EventArgs.Empty);
			return true;
		}

		// Token: 0x06000B7A RID: 2938 RVA: 0x0004D8B4 File Offset: 0x0004BAB4
		private bool j()
		{
			RibbonTabCollection ribbonTabCollection = (RibbonTabCollection)this.a;
			ArrayList arrayList = new ArrayList();
			foreach (object obj in ribbonTabCollection)
			{
				RibbonTab value = (RibbonTab)obj;
				arrayList.Add(value);
			}
			ribbonTabCollection.a();
			RibbonTab[] array = new RibbonTab[this.a.Count];
			this.a.CopyTo(array);
			ribbonTabCollection.AddRange(array);
			foreach (object obj2 in arrayList)
			{
				RibbonTab ribbonTab = (RibbonTab)obj2;
				if (!ribbonTabCollection.Contains(ribbonTab))
				{
					ribbonTab.Dispose();
				}
			}
			this.a();
			this.a(EventArgs.Empty);
			return true;
		}

		// Token: 0x06000B7B RID: 2939 RVA: 0x0004D9B4 File Offset: 0x0004BBB4
		bool JNSZ.Support(ToolbarOptions option)
		{
			bool flag = (option & this.a) != ToolbarOptions.None;
			if (flag)
			{
				switch (option)
				{
				case ToolbarOptions.Remove:
					if (this.a.SelectedIndex == -1)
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
							if (this.a.SelectedIndex == this.a.Items.Count - 1)
							{
								flag = false;
							}
						}
					}
					else if (this.a.SelectedIndex < 1)
					{
						flag = false;
					}
					break;
				}
			}
			return flag;
		}

		// Token: 0x06000B7C RID: 2940 RVA: 0x0004DA4C File Offset: 0x0004BC4C
		private void k()
		{
			if (this.a.SelectedObject == null)
			{
				this.b.Enabled = false;
				this.d.Enabled = false;
				this.c.Enabled = false;
				this.a.Enabled = false;
				return;
			}
			this.a.Enabled = (this.a.SelectedIndex != -1);
			if (this.a.Enabled)
			{
				this.a.Enabled = this.m();
			}
			this.b.Enabled = this.l();
			this.d.Enabled = (this.a.SelectedIndex < this.a.Items.Count - 1);
			this.c.Enabled = (this.a.SelectedIndex > 0);
		}

		// Token: 0x06000B7D RID: 2941 RVA: 0x0004DB28 File Offset: 0x0004BD28
		private bool l()
		{
			if (this.a.Count == 0)
			{
				return false;
			}
			if (this.a is CommandCollection)
			{
				CommandCollection commandCollection = (CommandCollection)this.a;
				using (IEnumerator enumerator = commandCollection.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						CommandBase commandBase = (CommandBase)obj;
						if (!commandBase.a())
						{
							return false;
						}
					}
					return true;
				}
			}
			if (this.a is RibbonGroupCollection)
			{
				RibbonGroupCollection ribbonGroupCollection = (RibbonGroupCollection)this.a;
				using (IEnumerator enumerator2 = ribbonGroupCollection.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						object obj2 = enumerator2.Current;
						RibbonGroup ribbonGroup = (RibbonGroup)obj2;
						if (!ribbonGroup.a())
						{
							return false;
						}
					}
					return true;
				}
			}
			if (this.a is RibbonTabCollection)
			{
				RibbonTabCollection ribbonTabCollection = (RibbonTabCollection)this.a;
				using (IEnumerator enumerator3 = ribbonTabCollection.GetEnumerator())
				{
					while (enumerator3.MoveNext())
					{
						object obj3 = enumerator3.Current;
						RibbonTab ribbonTab = (RibbonTab)obj3;
						if (!ribbonTab.j())
						{
							return false;
						}
					}
					return true;
				}
			}
			if (this.a is RibbonContextualTabCollection)
			{
				RibbonContextualTabCollection ribbonContextualTabCollection = (RibbonContextualTabCollection)this.a;
				foreach (object obj4 in ribbonContextualTabCollection)
				{
					RibbonContextualTab ribbonContextualTab = (RibbonContextualTab)obj4;
					if (!ribbonContextualTab.h())
					{
						return false;
					}
				}
			}
			return true;
		}

		// Token: 0x06000B7E RID: 2942 RVA: 0x0004DD08 File Offset: 0x0004BF08
		private bool m()
		{
			if (this.a is CommandCollection)
			{
				CommandBase commandBase = (CommandBase)((DictionaryEntry)this.a.SelectedItem).Value;
				return commandBase.a();
			}
			if (this.a is RibbonGroupCollection)
			{
				RibbonGroup ribbonGroup = (RibbonGroup)((DictionaryEntry)this.a.SelectedItem).Value;
				return ribbonGroup.a();
			}
			if (this.a is RibbonTabCollection)
			{
				RibbonTab ribbonTab = (RibbonTab)((DictionaryEntry)this.a.SelectedItem).Value;
				return ribbonTab.j();
			}
			if (this.a is RibbonContextualTabCollection)
			{
				RibbonContextualTab ribbonContextualTab = (RibbonContextualTab)((DictionaryEntry)this.a.SelectedItem).Value;
				return ribbonContextualTab.h();
			}
			return true;
		}

		// Token: 0x06000B7F RID: 2943 RVA: 0x0004DDE4 File Offset: 0x0004BFE4
		private bool n()
		{
			if (this.a is CommandCollection)
			{
				CommandBase commandBase = (CommandBase)((DictionaryEntry)this.a.SelectedItem).Value;
				return commandBase.b();
			}
			if (this.a is RibbonGroupCollection)
			{
				RibbonGroup ribbonGroup = (RibbonGroup)((DictionaryEntry)this.a.SelectedItem).Value;
				return ribbonGroup.b();
			}
			if (this.a is RibbonTabCollection)
			{
				RibbonTab ribbonTab = (RibbonTab)((DictionaryEntry)this.a.SelectedItem).Value;
				return ribbonTab.k();
			}
			if (this.a is RibbonContextualTabCollection)
			{
				RibbonContextualTab ribbonContextualTab = (RibbonContextualTab)((DictionaryEntry)this.a.SelectedItem).Value;
				return ribbonContextualTab.i();
			}
			return true;
		}

		// Token: 0x06000B80 RID: 2944 RVA: 0x0004DEC0 File Offset: 0x0004C0C0
		private void o()
		{
			switch (this.a)
			{
			case JNSAA.CollectionType.Commands:
				if (this.a != null)
				{
					this.a(new ButtonCommand(), global::a.a("ᒫᓞᓝᓝᓘᓗᒬᓘᓖᓖᓊᓗᓍ"));
					return;
				}
				this.a(new StatusBarPanel(), global::a.a("ᒼᓝᓊᓝᓞᓜᒫᓊᓛᒹᓊᓗᓎᓕ"));
				return;
			case JNSAA.CollectionType.Groups:
				this.u();
				return;
			case JNSAA.CollectionType.Tabs:
				this.t();
				return;
			case JNSAA.CollectionType.ContextualTabs:
				this.v();
				return;
			case JNSAA.CollectionType.GalleryItems:
				this.w();
				return;
			default:
				return;
			}
		}

		// Token: 0x06000B81 RID: 2945 RVA: 0x0004DF40 File Offset: 0x0004C140
		private void p()
		{
			if (this.a.SelectedItem != null)
			{
				int selectedIndex = this.a.SelectedIndex;
				object value = ((DictionaryEntry)this.a.SelectedItem).Value;
				this.a.Remove(value);
				this.d();
				if (selectedIndex < this.a.Items.Count)
				{
					this.a.SelectedIndex = selectedIndex;
				}
				else
				{
					this.a.SelectedIndex = this.a.Items.Count - 1;
					if (this.a.SelectedIndex == -1)
					{
						this.a.SelectedObject = null;
						this.b(EventArgs.Empty);
					}
				}
				this.e();
				this.a(EventArgs.Empty);
			}
		}

		// Token: 0x06000B82 RID: 2946 RVA: 0x0004E009 File Offset: 0x0004C209
		private void q()
		{
			this.a.Clear();
			this.d();
			this.a.SelectedObject = null;
			this.b(EventArgs.Empty);
			this.e();
			this.a(EventArgs.Empty);
		}

		// Token: 0x06000B83 RID: 2947 RVA: 0x0004E045 File Offset: 0x0004C245
		private void r()
		{
			this.a(this.a.SelectedIndex);
		}

		// Token: 0x06000B84 RID: 2948 RVA: 0x0004E058 File Offset: 0x0004C258
		private void s()
		{
			this.b(this.a.SelectedIndex);
		}

		// Token: 0x1400003F RID: 63
		// (add) Token: 0x06000B85 RID: 2949 RVA: 0x0004E06B File Offset: 0x0004C26B
		// (remove) Token: 0x06000B86 RID: 2950 RVA: 0x0004E07E File Offset: 0x0004C27E
		event EventHandler JNSZ.SelectedObjectChanged
		{
			add
			{
				base.Events.AddHandler(JNSAA.a, value);
			}
			remove
			{
				base.Events.RemoveHandler(JNSAA.a, value);
			}
		}

		// Token: 0x14000040 RID: 64
		// (add) Token: 0x06000B87 RID: 2951 RVA: 0x0004E091 File Offset: 0x0004C291
		// (remove) Token: 0x06000B88 RID: 2952 RVA: 0x0004E0A4 File Offset: 0x0004C2A4
		event EventHandler JNSZ.RefreshTree
		{
			add
			{
				base.Events.AddHandler(JNSAA.b, value);
			}
			remove
			{
				base.Events.RemoveHandler(JNSAA.b, value);
			}
		}

		// Token: 0x06000B89 RID: 2953 RVA: 0x0004E0B8 File Offset: 0x0004C2B8
		private void a(EventArgs A_1)
		{
			EventHandler eventHandler = base.Events[JNSAA.b] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, A_1);
			}
		}

		// Token: 0x06000B8A RID: 2954 RVA: 0x0004E0E8 File Offset: 0x0004C2E8
		private void b(EventArgs A_1)
		{
			this.k();
			EventHandler eventHandler = base.Events[JNSAA.a] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, A_1);
			}
		}

		// Token: 0x06000B8B RID: 2955 RVA: 0x0004E11C File Offset: 0x0004C31C
		private void a(int A_1)
		{
			if (A_1 > 0)
			{
				object value = this.a[A_1];
				int num = A_1 - 1;
				this.a[A_1] = this.a[num];
				this.a[num] = value;
				this.d();
				this.a.SelectedIndex = num;
				this.a.Refresh();
			}
		}

		// Token: 0x06000B8C RID: 2956 RVA: 0x0004E180 File Offset: 0x0004C380
		private void b(int A_1)
		{
			if (A_1 < this.a.Count - 1)
			{
				object value = this.a[A_1];
				int num = A_1 + 1;
				this.a[A_1] = this.a[num];
				this.a[num] = value;
				this.d();
				this.a.SelectedIndex = num;
				this.a.Refresh();
			}
		}

		// Token: 0x06000B8D RID: 2957 RVA: 0x0004E1F0 File Offset: 0x0004C3F0
		private void a(object A_1)
		{
			for (int i = 0; i < this.a.Count; i++)
			{
				if (this.a[i] == A_1)
				{
					this.a.SelectedIndex = i;
					return;
				}
			}
		}

		// Token: 0x06000B8E RID: 2958 RVA: 0x0004E22F File Offset: 0x0004C42F
		private void b(object A_1)
		{
			this.a.Add(A_1);
			this.d();
			this.a(A_1);
		}

		// Token: 0x06000B8F RID: 2959 RVA: 0x0004E24B File Offset: 0x0004C44B
		private void a(CommandBase A_1, string A_2)
		{
			A_1.Key = this.a(typeof(CommandBase), A_2, 1, global::a.a("ᒴᓎᓢ"));
			A_1.b = this.a;
			this.b(A_1);
		}

		// Token: 0x06000B90 RID: 2960 RVA: 0x0004E284 File Offset: 0x0004C484
		private void t()
		{
			this.b(new RibbonTab
			{
				Key = this.a(typeof(RibbonTab), global::a.a("ᒻᓒᓋᓋᓘᓗᒽᓊᓋ"), 1, global::a.a("ᒴᓎᓢ")),
				Text = this.a(typeof(RibbonTab), global::a.a("ᒽᓊᓋᒉ"), 1, global::a.a("ᒽᓎᓡᓝ"))
			});
		}

		// Token: 0x06000B91 RID: 2961 RVA: 0x0004E2F4 File Offset: 0x0004C4F4
		private void u()
		{
			this.b(new RibbonGroup
			{
				b = this.a,
				Key = this.a(typeof(RibbonGroup), global::a.a("ᒻᓒᓋᓋᓘᓗᒰᓛᓘᓞᓙ"), 1, global::a.a("ᒴᓎᓢ")),
				Text = this.a(typeof(RibbonGroup), global::a.a("ᒰᓛᓘᓞᓙᒉ"), 0, global::a.a("ᒽᓎᓡᓝ"))
			});
		}

		// Token: 0x06000B92 RID: 2962 RVA: 0x0004E370 File Offset: 0x0004C570
		private void v()
		{
			RibbonContextualTab ribbonContextualTab = new RibbonContextualTab();
			ribbonContextualTab.Key = this.a(typeof(RibbonContextualTab), global::a.a("ᒬᓘᓗᓝᓎᓡᓝᓞᓊᓕᒽᓊᓋ"), 1, global::a.a("ᒴᓎᓢ"));
			ribbonContextualTab.Text = ribbonContextualTab.Key;
			this.b(ribbonContextualTab);
		}

		// Token: 0x06000B93 RID: 2963 RVA: 0x0004E3C4 File Offset: 0x0004C5C4
		private void w()
		{
			this.b(new GalleryItem
			{
				Key = this.a(typeof(GalleryItem), global::a.a("ᒲᓝᓎᓖ"), 1, global::a.a("ᒴᓎᓢ"))
			});
		}

		// Token: 0x06000B94 RID: 2964 RVA: 0x0004E40C File Offset: 0x0004C60C
		private string a(Type A_1, string A_2, int A_3, string A_4)
		{
			string text = global::a.a("");
			PropertyDescriptor propertyDescriptor = TypeDescriptor.GetProperties(A_1).Find(A_4, true);
			if (propertyDescriptor != null)
			{
				text = A_2 + A_3;
				foreach (object component in this.a)
				{
					if (string.Compare((string)propertyDescriptor.GetValue(component), text, true) == 0)
					{
						return this.a(A_1, A_2, A_3 + 1, A_4);
					}
				}
				return text;
			}
			return text;
		}

		// Token: 0x06000B95 RID: 2965 RVA: 0x0004E4B4 File Offset: 0x0004C6B4
		private void x()
		{
			this.a = new Container();
			ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(JNSAA));
			this.a = new ToolStrip();
			this.a = new ImageList(this.a);
			this.a = new ToolStripDropDownButton();
			this.a = new ToolStripButton();
			this.b = new ToolStripButton();
			this.a = new ToolStripSeparator();
			this.c = new ToolStripButton();
			this.d = new ToolStripButton();
			this.a = new ListBox();
			this.a = new Splitter();
			this.a = new PropertyGrid();
			this.a.SuspendLayout();
			base.SuspendLayout();
			this.a.GripStyle = ToolStripGripStyle.Hidden;
			this.a.ImageList = this.a;
			this.a.Items.AddRange(new ToolStripItem[]
			{
				this.a,
				this.a,
				this.b,
				this.a,
				this.c,
				this.d
			});
			this.a.Location = new Point(0, 0);
			this.a.Name = global::a.a("ᓝᓋᒸᓙᓎᓛᓊᓝᓒᓘᓗᓜ");
			this.a.RenderMode = ToolStripRenderMode.System;
			this.a.Size = new Size(496, 25);
			this.a.TabIndex = 3;
			this.a.ItemClicked += this.a;
			this.a.ImageStream = (ImageListStreamer)componentResourceManager.GetObject(global::a.a("ᓒᓌᓘᓗᓜᒗᒲᓖᓊᓐᓎᒼᓝᓛᓎᓊᓖ"));
			this.a.TransparentColor = Color.Transparent;
			this.a.Images.SetKeyName(0, global::a.a(""));
			this.a.Images.SetKeyName(1, global::a.a(""));
			this.a.Images.SetKeyName(2, global::a.a(""));
			this.a.Images.SetKeyName(3, global::a.a(""));
			this.a.Images.SetKeyName(4, global::a.a(""));
			this.a.Images.SetKeyName(5, global::a.a(""));
			this.a.Images.SetKeyName(6, global::a.a(""));
			this.a.Images.SetKeyName(7, global::a.a(""));
			this.a.Images.SetKeyName(8, global::a.a(""));
			this.a.Images.SetKeyName(9, global::a.a(""));
			this.a.Images.SetKeyName(10, global::a.a("ᒫᓞᓝᓝᓘᓗᒰᓛᓘᓞᓙᒗᓒᓌᓘ"));
			this.a.Images.SetKeyName(11, global::a.a("ᒬᓑᓎᓌᓔᒫᓘᓡᒗᓒᓌᓘ"));
			this.a.Images.SetKeyName(12, global::a.a("ᒬᓘᓖᓋᓘᒫᓘᓡᒗᓒᓌᓘ"));
			this.a.Images.SetKeyName(13, global::a.a("ᒬᓘᓖᓖᓊᓗᓍᒗᓒᓌᓘ"));
			this.a.Images.SetKeyName(14, global::a.a("ᒬᓘᓖᓖᓊᓗᓍᒫᓘᓡᒗᓒᓌᓘ"));
			this.a.Images.SetKeyName(15, global::a.a("ᒬᓘᓖᓖᓊᓗᓍᒭᓛᓘᓙᒭᓘᓠᓗᒗᓒᓌᓘ"));
			this.a.Images.SetKeyName(16, global::a.a("ᒬᓘᓗᓝᓊᓒᓗᓎᓛᒬᓘᓗᓝᓛᓘᓕᒗᓒᓌᓘ"));
			this.a.Images.SetKeyName(17, global::a.a("ᒮᓍᓒᓝᒫᓘᓡᒗᓒᓌᓘ"));
			this.a.Images.SetKeyName(18, global::a.a("ᒰᓊᓕᓕᓎᓛᓢᒗᓒᓌᓘ"));
			this.a.Images.SetKeyName(19, global::a.a("ᒵᓊᓋᓎᓕᒗᓒᓌᓘ"));
			this.a.Images.SetKeyName(20, global::a.a("ᒼᓎᓙᓊᓛᓊᓝᓘᓛᒗᓒᓌᓘ"));
			this.a.ImageIndex = 0;
			this.a.Name = global::a.a("ᓝᓋᓝᓗᒪᓍᓍ");
			this.a.Size = new Size(55, 22);
			this.a.Tag = global::a.a("ᒪᓍᓍ");
			this.a.Text = global::a.a("ᒪᓍᓍ");
			this.a.ImageIndex = 1;
			this.a.Name = global::a.a("ᓝᓋᓝᓗᒻᓎᓖᓘᓟᓎ");
			this.a.Size = new Size(66, 22);
			this.a.Tag = global::a.a("ᒻᓎᓖᓘᓟᓎ");
			this.a.Text = global::a.a("ᒻᓎᓖᓘᓟᓎ");
			this.b.ImageIndex = 2;
			this.b.Name = global::a.a("ᓝᓋᓝᓗᒬᓕᓎᓊᓛ");
			this.b.Size = new Size(52, 22);
			this.b.Tag = global::a.a("ᒬᓕᓎᓊᓛ");
			this.b.Text = global::a.a("ᒬᓕᓎᓊᓛ");
			this.a.Name = global::a.a("ᓝᓘᓘᓕᒼᓎᓙᒚ");
			this.a.Size = new Size(6, 25);
			this.c.ImageIndex = 3;
			this.c.Name = global::a.a("ᓝᓋᓝᓗᒶᓘᓟᓎᒾᓙ");
			this.c.Size = new Size(23, 22);
			this.c.Tag = global::a.a("ᒾᓙ");
			this.d.ImageIndex = 4;
			this.d.Name = global::a.a("ᓝᓋᓝᓗᒶᓘᓟᓎᒭᓘᓠᓗ");
			this.d.Size = new Size(23, 22);
			this.d.Tag = global::a.a("ᒭᓘᓠᓗ");
			this.a.Dock = DockStyle.Left;
			this.a.DrawMode = DrawMode.OwnerDrawFixed;
			this.a.IntegralHeight = false;
			this.a.Location = new Point(0, 25);
			this.a.Name = global::a.a("ᓕᓒᓜᓝ");
			this.a.Size = new Size(168, 383);
			this.a.TabIndex = 4;
			this.a.DrawItem += this.a;
			this.a.Resize += this.n;
			this.a.SelectedIndexChanged += this.a;
			this.a.Location = new Point(168, 25);
			this.a.Name = global::a.a("ᓜᓙᓕᓒᓝᓝᓎᓛᒚ");
			this.a.Size = new Size(8, 383);
			this.a.TabIndex = 6;
			this.a.TabStop = false;
			this.a.Dock = DockStyle.Fill;
			this.a.LineColor = SystemColors.Control;
			this.a.Location = new Point(176, 25);
			this.a.Name = global::a.a("ᓙᓛᓘᓙᓎᓛᓝᓒᓎᓜ");
			this.a.PropertySort = PropertySort.Alphabetical;
			this.a.Size = new Size(320, 383);
			this.a.TabIndex = 7;
			this.a.ToolbarVisible = false;
			this.a.PropertyValueChanged += this.a;
			base.Controls.Add(this.a);
			base.Controls.Add(this.a);
			base.Controls.Add(this.a);
			base.Controls.Add(this.a);
			this.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			base.Name = global::a.a("ᒬᓘᓕᓕᓎᓌᓝᓒᓘᓗᒹᓊᓐᓎ");
			base.Size = new Size(496, 408);
			this.a.ResumeLayout(false);
			this.a.PerformLayout();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x06000B96 RID: 2966 RVA: 0x0004ECE8 File Offset: 0x0004CEE8
		private void a(object A_1, EventArgs A_2)
		{
			if (this.a.SelectedIndex == -1)
			{
				this.a.SelectedObject = null;
			}
			else
			{
				this.a.SelectedObject = ((DictionaryEntry)this.a.SelectedItem).Value;
				this.a.Enabled = this.n();
				this.a.Invalidate();
				this.a.Refresh();
			}
			this.b(EventArgs.Empty);
		}

		// Token: 0x06000B97 RID: 2967 RVA: 0x0004ED68 File Offset: 0x0004CF68
		private void a(object A_1, PropertyValueChangedEventArgs A_2)
		{
			if (A_2.ChangedItem.Label == global::a.a("ᒴᓎᓢ") || A_2.ChangedItem.Label == global::a.a("ᒬᓊᓝᓎᓐᓘᓛᓢᒷᓊᓖᓎ"))
			{
				int selectedIndex = this.a.SelectedIndex;
				this.d();
				this.a.SelectedIndex = selectedIndex;
			}
			this.OnDataChanged(EventArgs.Empty);
		}

		// Token: 0x06000B98 RID: 2968 RVA: 0x0004EDD8 File Offset: 0x0004CFD8
		private void a(object A_1, ToolStripItemClickedEventArgs A_2)
		{
			string text;
			if (A_2.ClickedItem.Tag != null && (text = (string)A_2.ClickedItem.Tag) != null)
			{
				if (!(text == global::a.a("ᒪᓍᓍ")))
				{
					if (!(text == global::a.a("ᒻᓎᓖᓘᓟᓎ")))
					{
						if (!(text == global::a.a("ᒬᓕᓎᓊᓛ")))
						{
							if (!(text == global::a.a("ᒾᓙ")))
							{
								if (text == global::a.a("ᒭᓘᓠᓗ"))
								{
									this.s();
									this.a(EventArgs.Empty);
								}
							}
							else
							{
								this.r();
								this.a(EventArgs.Empty);
							}
						}
						else
						{
							this.q();
						}
					}
					else
					{
						this.p();
					}
				}
				else if (this.a.DropDown == null || !this.a.HasDropDownItems)
				{
					this.o();
				}
			}
			this.OnDataChanged(EventArgs.Empty);
		}

		// Token: 0x06000B99 RID: 2969 RVA: 0x0004EEC9 File Offset: 0x0004D0C9
		private void b(object A_1, EventArgs A_2)
		{
			this.a(new SeparatorCommand(), global::a.a("ᒼᓎᓙᓊᓛᓊᓝᓘᓛᒬᓘᓖᓖᓊᓗᓍ"));
		}

		// Token: 0x06000B9A RID: 2970 RVA: 0x0004EEE0 File Offset: 0x0004D0E0
		private void c(object A_1, EventArgs A_2)
		{
			this.a(new LabelCommand(), global::a.a("ᒵᓊᓋᓎᓕᒬᓘᓖᓖᓊᓗᓍ"));
		}

		// Token: 0x06000B9B RID: 2971 RVA: 0x0004EEF7 File Offset: 0x0004D0F7
		private void d(object A_1, EventArgs A_2)
		{
			this.a(new Gallery(), global::a.a("ᒰᓊᓕᓕᓎᓛᓢ"));
		}

		// Token: 0x06000B9C RID: 2972 RVA: 0x0004EF0E File Offset: 0x0004D10E
		private void e(object A_1, EventArgs A_2)
		{
			this.a(new DropDownCommand(), global::a.a("ᒭᓛᓘᓙᒭᓘᓠᓗᒬᓘᓖᓖᓊᓗᓍ"));
		}

		// Token: 0x06000B9D RID: 2973 RVA: 0x0004EF25 File Offset: 0x0004D125
		private void f(object A_1, EventArgs A_2)
		{
			this.a(new CheckBoxCommand(), global::a.a("ᒬᓑᓎᓌᓔᒫᓘᓡᒬᓘᓖᓖᓊᓗᓍ"));
		}

		// Token: 0x06000B9E RID: 2974 RVA: 0x0004EF3C File Offset: 0x0004D13C
		private void g(object A_1, EventArgs A_2)
		{
			this.a(new ComboBoxCommand(), global::a.a("ᒬᓘᓖᓋᓘᒫᓘᓡᒬᓘᓖᓖᓊᓗᓍ"));
		}

		// Token: 0x06000B9F RID: 2975 RVA: 0x0004EF53 File Offset: 0x0004D153
		private void h(object A_1, EventArgs A_2)
		{
			this.a(new TextBoxCommand(), global::a.a("ᒽᓎᓡᓝᒫᓘᓡᒬᓘᓖᓖᓊᓗᓍ"));
		}

		// Token: 0x06000BA0 RID: 2976 RVA: 0x0004EF6A File Offset: 0x0004D16A
		private void i(object A_1, EventArgs A_2)
		{
			this.a(new ContainerControlCommand(), global::a.a("ᒬᓘᓗᓝᓊᓒᓗᓎᓛᒬᓘᓗᓝᓛᓘᓕᒬᓘᓖᓖᓊᓗᓍ"));
		}

		// Token: 0x06000BA1 RID: 2977 RVA: 0x0004EF81 File Offset: 0x0004D181
		private void j(object A_1, EventArgs A_2)
		{
			this.a(new ButtonGroup(), global::a.a("ᒫᓞᓝᓝᓘᓗᒰᓛᓘᓞᓙ"));
		}

		// Token: 0x06000BA2 RID: 2978 RVA: 0x0004EF98 File Offset: 0x0004D198
		private void k(object A_1, EventArgs A_2)
		{
			this.a(new CommandBox(), global::a.a("ᒬᓘᓖᓖᓊᓗᓍᒫᓘᓡ"));
		}

		// Token: 0x06000BA3 RID: 2979 RVA: 0x0004EFAF File Offset: 0x0004D1AF
		private void l(object A_1, EventArgs A_2)
		{
			if (this.a != null)
			{
				this.a(new StatusBarPanel(), global::a.a("ᒼᓝᓊᓝᓞᓜᒫᓊᓛᒹᓊᓗᓎᓕ"));
			}
		}

		// Token: 0x06000BA4 RID: 2980 RVA: 0x0004EFCE File Offset: 0x0004D1CE
		private void m(object A_1, EventArgs A_2)
		{
			this.a(new ButtonCommand(), global::a.a("ᒫᓞᓝᓝᓘᓗᒬᓘᓖᓖᓊᓗᓍ"));
		}

		// Token: 0x06000BA5 RID: 2981 RVA: 0x0004EFE8 File Offset: 0x0004D1E8
		private Image a(CommandBase A_1)
		{
			if (A_1 != null)
			{
				switch (A_1.CommandType)
				{
				case CommandType.DropDownButton:
					return this.a.Images[15];
				case CommandType.ButtonGroup:
					return this.a.Images[10];
				case CommandType.ContainerControl:
					if (A_1 is ComboBoxCommand)
					{
						return this.a.Images[12];
					}
					if (A_1 is TextBoxCommand)
					{
						return this.a.Images[17];
					}
					if (A_1 is CheckBoxCommand)
					{
						return this.a.Images[11];
					}
					return this.a.Images[16];
				case CommandType.Box:
					return this.a.Images[14];
				case CommandType.Gallery:
					return this.a.Images[18];
				case CommandType.Separator:
					return this.a.Images[20];
				case CommandType.Label:
					return this.a.Images[19];
				}
				return this.a.Images[13];
			}
			return null;
		}

		// Token: 0x06000BA6 RID: 2982 RVA: 0x0004F128 File Offset: 0x0004D328
		private void a(object A_1, DrawItemEventArgs A_2)
		{
			A_2.DrawBackground();
			if (A_2.Index > -1)
			{
				int num = A_2.Bounds.X + 2;
				if (this.a != null)
				{
					Image image = this.a(((DictionaryEntry)this.a.Items[A_2.Index]).Value as CommandBase);
					if (image == null)
					{
						image = this.a;
					}
					A_2.Graphics.DrawImageUnscaled(image, num, A_2.Bounds.Top + (A_2.Bounds.Height - image.Height) / 2);
					num += image.Width + 2;
				}
				StringFormat stringFormat = new StringFormat();
				stringFormat.FormatFlags = StringFormatFlags.NoWrap;
				stringFormat.LineAlignment = StringAlignment.Center;
				Rectangle r = new Rectangle(num, A_2.Bounds.Y, A_2.Bounds.Right - num, A_2.Bounds.Height);
				Brush brush = new SolidBrush(A_2.ForeColor);
				A_2.Graphics.DrawString((string)((DictionaryEntry)this.a.Items[A_2.Index]).Key, this.a.Font, brush, r, stringFormat);
				brush.Dispose();
				stringFormat.Dispose();
			}
			if ((A_2.State & DrawItemState.Focus) != DrawItemState.None)
			{
				A_2.DrawFocusRectangle();
			}
		}

		// Token: 0x06000BA7 RID: 2983 RVA: 0x0004F2A2 File Offset: 0x0004D4A2
		private void n(object A_1, EventArgs A_2)
		{
			this.a.Invalidate();
			this.a.Refresh();
		}

		// Token: 0x0400061E RID: 1566
		private IContainer a;

		// Token: 0x0400061F RID: 1567
		private Ribbon a;

		// Token: 0x04000620 RID: 1568
		private RibbonStatusBar a;

		// Token: 0x04000621 RID: 1569
		private ToolStripDropDownButton a;

		// Token: 0x04000622 RID: 1570
		private ToolbarOptions a = ToolbarOptions.All;

		// Token: 0x04000623 RID: 1571
		private ICollection a;

		// Token: 0x04000624 RID: 1572
		private JNSAA.CollectionType a;

		// Token: 0x04000625 RID: 1573
		private ToolStrip a;

		// Token: 0x04000626 RID: 1574
		private ToolStripButton a;

		// Token: 0x04000627 RID: 1575
		private ToolStripButton b;

		// Token: 0x04000628 RID: 1576
		private ToolStripSeparator a;

		// Token: 0x04000629 RID: 1577
		private ToolStripButton c;

		// Token: 0x0400062A RID: 1578
		private ToolStripButton d;

		// Token: 0x0400062B RID: 1579
		private ImageList a;

		// Token: 0x0400062C RID: 1580
		private ListBox a;

		// Token: 0x0400062D RID: 1581
		private Splitter a;

		// Token: 0x0400062E RID: 1582
		private PropertyGrid a;

		// Token: 0x0400062F RID: 1583
		private ArrayList a;

		// Token: 0x04000630 RID: 1584
		private EventHandler a;

		// Token: 0x04000631 RID: 1585
		private EventHandler b;

		// Token: 0x04000632 RID: 1586
		private Image a;

		// Token: 0x04000633 RID: 1587
		private static object a = new object();

		// Token: 0x04000634 RID: 1588
		private static object b = new object();

		// Token: 0x0200007E RID: 126
		private enum CollectionType
		{
			// Token: 0x04000636 RID: 1590
			None,
			// Token: 0x04000637 RID: 1591
			Commands,
			// Token: 0x04000638 RID: 1592
			Groups,
			// Token: 0x04000639 RID: 1593
			Tabs,
			// Token: 0x0400063A RID: 1594
			ContextualTabs,
			// Token: 0x0400063B RID: 1595
			GalleryItems
		}
	}
}
