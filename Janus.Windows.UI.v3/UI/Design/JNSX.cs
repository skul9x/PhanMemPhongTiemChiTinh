using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Resources;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Janus.Windows.UI.CommandBars;
using Janus.Windows.UI.Dock;
using Janus.Windows.UI.Tab;

namespace Janus.Windows.UI.Design
{
	// Token: 0x020000CB RID: 203
	[ToolboxItem(false)]
	internal class JNSX : UserControl, JNSW
	{
		// Token: 0x06001759 RID: 5977 RVA: 0x00096BEC File Offset: 0x00094DEC
		internal JNSX(UICommandManager manager)
		{
			this.z();
			this.a.CommandsVisibleIfAvailable = false;
			this.a = manager;
		}

		// Token: 0x0600175A RID: 5978 RVA: 0x00096C15 File Offset: 0x00094E15
		internal JNSX(UIPanelManager manager)
		{
			this.z();
			this.a.CommandsVisibleIfAvailable = false;
			this.a = manager;
		}

		// Token: 0x0600175B RID: 5979 RVA: 0x00096C3E File Offset: 0x00094E3E
		public JNSX()
		{
			this.z();
			this.a.CommandsVisibleIfAvailable = false;
		}

		// Token: 0x0600175C RID: 5980 RVA: 0x00096C60 File Offset: 0x00094E60
		public UITab a()
		{
			return this.a;
		}

		// Token: 0x0600175D RID: 5981 RVA: 0x00096C68 File Offset: 0x00094E68
		public void a(UITab A_1)
		{
			this.a = A_1;
			if (this.a != null)
			{
				this.a = this.a.TabPages;
				this.b();
			}
		}

		// Token: 0x0600175E RID: 5982 RVA: 0x00096C90 File Offset: 0x00094E90
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.a != null)
			{
				this.a.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x170003F9 RID: 1017
		// (get) Token: 0x0600175F RID: 5983 RVA: 0x00096CAF File Offset: 0x00094EAF
		// (set) Token: 0x06001760 RID: 5984 RVA: 0x00096CB7 File Offset: 0x00094EB7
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
					this.b();
				}
			}
		}

		// Token: 0x06001761 RID: 5985 RVA: 0x00096CE4 File Offset: 0x00094EE4
		private void b()
		{
			if (this.a == null)
			{
				this.a = JNSX.CollectionType.None;
			}
			else if (this.a is UIPanelCollection)
			{
				this.a = JNSX.CollectionType.Panels;
				this.a.Buttons[0].ImageIndex = 9;
			}
			else if (this.a is UICommandBarCollection)
			{
				this.a = JNSX.CollectionType.CommandBars;
				this.a.Buttons[0].ImageIndex = 7;
			}
			else if (this.a is UICommandCollection)
			{
				this.a = JNSX.CollectionType.Commands;
				this.a.Buttons[0].ImageIndex = 6;
			}
			else if (this.a is UICommandCategoryCollection)
			{
				this.a = JNSX.CollectionType.Categories;
				this.a.Buttons[0].ImageIndex = 5;
			}
			else if (this.a is UIContextMenuCollection)
			{
				this.a = JNSX.CollectionType.ContextMenus;
				this.a.Buttons[0].ImageIndex = 8;
			}
			else if (this.a is UITabPageCollection)
			{
				this.a = JNSX.CollectionType.TabPage;
				this.a.Buttons[0].ImageIndex = 9;
			}
			this.a = new ArrayList(this.a.Count);
			foreach (object value in this.a)
			{
				this.a.Add(value);
			}
			this.c();
			if (this.a.Items.Count > 0)
			{
				this.a.SelectedIndex = 0;
			}
			this.k();
		}

		// Token: 0x06001762 RID: 5986 RVA: 0x00096EAC File Offset: 0x000950AC
		private void c()
		{
			this.a.DrawMode = DrawMode.Normal;
			this.a.Items.Clear();
			for (int i = 0; i < this.a.Count; i++)
			{
				this.a.Items.Add(new ON(this.a[i], this.a(i, this.a[i])));
			}
			this.a.DrawMode = DrawMode.OwnerDrawFixed;
			this.a.Invalidate();
		}

		// Token: 0x06001763 RID: 5987 RVA: 0x00096F38 File Offset: 0x00095138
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

		// Token: 0x14000068 RID: 104
		// (add) Token: 0x06001764 RID: 5988 RVA: 0x00097041 File Offset: 0x00095241
		// (remove) Token: 0x06001765 RID: 5989 RVA: 0x0009705A File Offset: 0x0009525A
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

		// Token: 0x06001766 RID: 5990 RVA: 0x00097073 File Offset: 0x00095273
		protected virtual void OnDataChanged(EventArgs e)
		{
			if (this.a != null)
			{
				this.a(this, e);
			}
		}

		// Token: 0x14000069 RID: 105
		// (add) Token: 0x06001767 RID: 5991 RVA: 0x0009708A File Offset: 0x0009528A
		// (remove) Token: 0x06001768 RID: 5992 RVA: 0x000970A3 File Offset: 0x000952A3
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

		// Token: 0x06001769 RID: 5993 RVA: 0x000970BC File Offset: 0x000952BC
		protected virtual void OnDisableCancel(EventArgs e)
		{
			if (this.b != null)
			{
				this.b(this, e);
			}
		}

		// Token: 0x0600176A RID: 5994 RVA: 0x000970D3 File Offset: 0x000952D3
		bool JNSW.CommitChanges()
		{
			return this.d();
		}

		// Token: 0x170003FA RID: 1018
		// (get) Token: 0x0600176B RID: 5995 RVA: 0x000970DB File Offset: 0x000952DB
		// (set) Token: 0x0600176C RID: 5996 RVA: 0x000970E4 File Offset: 0x000952E4
		Image JNSW.ItemImage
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

		// Token: 0x0600176D RID: 5997 RVA: 0x00097149 File Offset: 0x00095349
		void JNSW.SetSite(ISite site)
		{
		}

		// Token: 0x0600176E RID: 5998 RVA: 0x0009714C File Offset: 0x0009534C
		private bool d()
		{
			switch (this.a)
			{
			case JNSX.CollectionType.CommandBars:
				return this.i();
			case JNSX.CollectionType.ContextMenus:
				return this.g();
			case JNSX.CollectionType.Categories:
				return this.e();
			case JNSX.CollectionType.Commands:
				return this.j();
			case JNSX.CollectionType.Panels:
				return this.h();
			default:
				return true;
			}
		}

		// Token: 0x0600176F RID: 5999 RVA: 0x000971A4 File Offset: 0x000953A4
		private bool e()
		{
			bool result;
			try
			{
				UICommandCategoryCollection uicommandCategoryCollection = (UICommandCategoryCollection)this.a;
				uicommandCategoryCollection.Clear();
				UICommandCategory[] array = new UICommandCategory[this.a.Count];
				this.a.CopyTo(array);
				uicommandCategoryCollection.AddRange(array);
				this.a(EventArgs.Empty);
				result = true;
			}
			catch (Exception ex)
			{
				MessageBox.Show(this, ex.Message, global::a.a("ᒳᓊᓗᓞᓜᒉᓀᓒᓗᓍᓘᓠᓜᒉᒾᒲᒬᓘᓖᓖᓊᓗᓍᒶᓊᓗᓊᓐᓎᓛ"));
				result = false;
			}
			return result;
		}

		// Token: 0x06001770 RID: 6000 RVA: 0x00097224 File Offset: 0x00095424
		internal bool f()
		{
			ArrayList arrayList = new ArrayList();
			UITabPageCollection uitabPageCollection = (UITabPageCollection)this.a;
			foreach (object obj in uitabPageCollection)
			{
				UITabPage uitabPage = (UITabPage)obj;
				arrayList.Add(uitabPage);
				uitabPage.a(null);
				uitabPage.a = -1;
			}
			uitabPageCollection.a();
			UITabPage[] array = new UITabPage[this.a.Count];
			this.a.CopyTo(array);
			this.a.SelectedTab = null;
			uitabPageCollection.AddRange(array);
			foreach (object obj2 in arrayList)
			{
				UITabPage uitabPage2 = (UITabPage)obj2;
				if (uitabPage2.b() == null)
				{
					if (uitabPage2.Container != null)
					{
						uitabPage2.Container.Remove(uitabPage2);
					}
					uitabPage2.Dispose();
				}
			}
			this.a.h();
			return true;
		}

		// Token: 0x06001771 RID: 6001 RVA: 0x00097350 File Offset: 0x00095550
		private bool g()
		{
			UIContextMenuCollection uicontextMenuCollection = (UIContextMenuCollection)this.a;
			ArrayList arrayList = new ArrayList();
			foreach (object obj in uicontextMenuCollection)
			{
				UIContextMenu uicontextMenu = (UIContextMenu)obj;
				uicontextMenu.a = -1;
				uicontextMenu.a = null;
				arrayList.Add(uicontextMenu);
			}
			uicontextMenuCollection.a();
			UIContextMenu[] array = new UIContextMenu[this.a.Count];
			this.a.CopyTo(array);
			uicontextMenuCollection.AddRange(array);
			foreach (object obj2 in arrayList)
			{
				UIContextMenu uicontextMenu2 = (UIContextMenu)obj2;
				if (uicontextMenu2.a == null)
				{
					uicontextMenuCollection.a.b(uicontextMenu2);
				}
			}
			this.a(EventArgs.Empty);
			return true;
		}

		// Token: 0x06001772 RID: 6002 RVA: 0x0009745C File Offset: 0x0009565C
		private bool h()
		{
			bool result;
			try
			{
				UIPanelCollection uipanelCollection = (UIPanelCollection)this.a;
				for (int i = uipanelCollection.Count - 1; i >= 0; i--)
				{
					UIPanelBase uipanelBase = uipanelCollection[i];
					if (!this.a.Contains(uipanelBase))
					{
						uipanelCollection.RemoveAt(i);
						IContainer container = uipanelBase.Container;
						if (container != null)
						{
							container.Remove(uipanelBase);
							if (uipanelBase is UIPanel)
							{
								container.Remove(((UIPanel)uipanelBase).InnerContainer);
							}
						}
					}
				}
				for (int j = 0; j < this.a.Count; j++)
				{
					UIPanelBase uipanelBase2 = (UIPanelBase)this.a[j];
					if (this.a.Container != null)
					{
						if (uipanelBase2.Container == null)
						{
							this.a.Container.Add(uipanelBase2, uipanelBase2.Name);
							if (uipanelBase2 is UIPanel)
							{
								this.a.Container.Add(((UIPanel)uipanelBase2).InnerContainer, uipanelBase2.Name + global::a.a("ᒬᓘᓗᓝᓊᓒᓗᓎᓛ"));
							}
						}
						if (uipanelBase2.ContainerCaptionControl != null && uipanelBase2.ContainerCaptionControl.Container == null)
						{
							this.a.Container.Add(uipanelBase2.ContainerCaptionControl, uipanelBase2.Name + global::a.a("ᒬᓊᓙᓝᓒᓘᓗᒬᓘᓗᓝᓊᓒᓗᓎᓛ"));
						}
					}
					uipanelCollection.Insert(j, uipanelBase2);
				}
				this.a(EventArgs.Empty);
				result = true;
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
				result = false;
			}
			return result;
		}

		// Token: 0x06001773 RID: 6003 RVA: 0x00097600 File Offset: 0x00095800
		private bool i()
		{
			UICommandBarCollection uicommandBarCollection = (UICommandBarCollection)this.a;
			ArrayList arrayList = new ArrayList();
			foreach (object obj in uicommandBarCollection)
			{
				UICommandBar uicommandBar = (UICommandBar)obj;
				uicommandBar.a = -1;
				uicommandBar.a = null;
				arrayList.Add(uicommandBar);
			}
			uicommandBarCollection.a();
			UICommandBar[] array = new UICommandBar[this.a.Count];
			this.a.CopyTo(array);
			uicommandBarCollection.AddRange(array);
			foreach (object obj2 in arrayList)
			{
				UICommandBar uicommandBar2 = (UICommandBar)obj2;
				if (uicommandBar2.a == null)
				{
					((JNSS)uicommandBarCollection.a()).OnBarRemoved(uicommandBar2);
					uicommandBar2.Dispose();
				}
			}
			this.a(EventArgs.Empty);
			return true;
		}

		// Token: 0x06001774 RID: 6004 RVA: 0x00097714 File Offset: 0x00095914
		private bool j()
		{
			UICommandCollection uicommandCollection = (UICommandCollection)this.a;
			ArrayList arrayList = new ArrayList();
			foreach (object obj in uicommandCollection)
			{
				UICommand uicommand = (UICommand)obj;
				uicommand.c(-1);
				uicommand.a = null;
				arrayList.Add(uicommand);
			}
			if (uicommandCollection.a is UICommandManager)
			{
				uicommandCollection.e();
			}
			else
			{
				uicommandCollection.Clear();
			}
			UICommand[] array = new UICommand[this.a.Count];
			this.a.CopyTo(array);
			if (uicommandCollection.a is UICommandManager)
			{
				foreach (UICommand a_ in array)
				{
					uicommandCollection.c(a_);
				}
				using (IEnumerator enumerator2 = arrayList.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						object obj2 = enumerator2.Current;
						UICommand uicommand2 = (UICommand)obj2;
						if (uicommand2.a == null)
						{
							uicommand2.Dispose();
						}
					}
					goto IL_118;
				}
			}
			uicommandCollection.AddRange(array);
			IL_118:
			this.a(EventArgs.Empty);
			return true;
		}

		// Token: 0x06001775 RID: 6005 RVA: 0x00097864 File Offset: 0x00095A64
		bool JNSW.Support(ToolbarOptions option)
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

		// Token: 0x06001776 RID: 6006 RVA: 0x000978FC File Offset: 0x00095AFC
		private void k()
		{
			if (this.a.SelectedObject == null)
			{
				this.c.Enabled = false;
				this.f.Enabled = false;
				this.e.Enabled = false;
				this.b.Enabled = false;
				return;
			}
			this.b.Enabled = (this.a.SelectedIndex != -1);
			if (this.b.Enabled)
			{
				this.b.Enabled = this.m();
			}
			this.c.Enabled = this.l();
			this.f.Enabled = (this.a.SelectedIndex < this.a.Items.Count - 1);
			this.e.Enabled = (this.a.SelectedIndex > 0);
		}

		// Token: 0x06001777 RID: 6007 RVA: 0x000979D8 File Offset: 0x00095BD8
		private bool l()
		{
			if (this.a.Count == 0)
			{
				return false;
			}
			if (this.a is UICommandCollection)
			{
				UICommandCollection uicommandCollection = (UICommandCollection)this.a;
				using (IEnumerator enumerator = uicommandCollection.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						UICommand uicommand = (UICommand)obj;
						if (!uicommand.c())
						{
							return false;
						}
					}
					return true;
				}
			}
			if (this.a is UICommandBarCollection)
			{
				UICommandBarCollection uicommandBarCollection = (UICommandBarCollection)this.a;
				using (IEnumerator enumerator2 = uicommandBarCollection.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						object obj2 = enumerator2.Current;
						UICommandBar uicommandBar = (UICommandBar)obj2;
						if (!uicommandBar.f())
						{
							return false;
						}
					}
					return true;
				}
			}
			if (this.a is UIContextMenuCollection)
			{
				UIContextMenuCollection uicontextMenuCollection = (UIContextMenuCollection)this.a;
				foreach (object obj3 in uicontextMenuCollection)
				{
					UIContextMenu uicontextMenu = (UIContextMenu)obj3;
					if (!uicontextMenu.e())
					{
						return false;
					}
				}
			}
			return true;
		}

		// Token: 0x06001778 RID: 6008 RVA: 0x00097B44 File Offset: 0x00095D44
		private bool m()
		{
			if (this.a is UICommandCollection)
			{
				UICommand uicommand = (UICommand)((ON)this.a.SelectedItem).Object;
				return uicommand.c();
			}
			if (this.a is UICommandBarCollection)
			{
				UICommandBar uicommandBar = (UICommandBar)((ON)this.a.SelectedItem).Object;
				return uicommandBar.f();
			}
			if (this.a is UIContextMenuCollection)
			{
				UIContextMenu uicontextMenu = (UIContextMenu)((ON)this.a.SelectedItem).Object;
				return uicontextMenu.e();
			}
			return true;
		}

		// Token: 0x06001779 RID: 6009 RVA: 0x00097BE0 File Offset: 0x00095DE0
		private bool n()
		{
			if (this.a is UICommandCollection)
			{
				UICommand uicommand = (UICommand)((ON)this.a.SelectedItem).Object;
				return uicommand.b();
			}
			if (this.a is UICommandBarCollection)
			{
				UICommandBar uicommandBar = (UICommandBar)((ON)this.a.SelectedItem).Object;
				return uicommandBar.e();
			}
			if (this.a is UIContextMenuCollection)
			{
				UIContextMenu uicontextMenu = (UIContextMenu)((ON)this.a.SelectedItem).Object;
				return uicontextMenu.b();
			}
			return true;
		}

		// Token: 0x0600177A RID: 6010 RVA: 0x00097C7C File Offset: 0x00095E7C
		private void o()
		{
			switch (this.a)
			{
			case JNSX.CollectionType.CommandBars:
				this.y();
				return;
			case JNSX.CollectionType.ContextMenus:
				this.v();
				return;
			case JNSX.CollectionType.Categories:
				this.u();
				return;
			case JNSX.CollectionType.Commands:
				this.t();
				return;
			case JNSX.CollectionType.Panels:
				this.w();
				return;
			case JNSX.CollectionType.TabPage:
				this.x();
				return;
			default:
				return;
			}
		}

		// Token: 0x0600177B RID: 6011 RVA: 0x00097CDC File Offset: 0x00095EDC
		private void p()
		{
			if (this.a.SelectedItem != null)
			{
				int selectedIndex = this.a.SelectedIndex;
				object @object = ((ON)this.a.SelectedItem).Object;
				this.a.Remove(@object);
				this.c();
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
				if (this.a == JNSX.CollectionType.CommandBars || this.a == JNSX.CollectionType.Panels || this.a == JNSX.CollectionType.ContextMenus)
				{
					this.OnDisableCancel(EventArgs.Empty);
				}
				this.d();
				this.a(EventArgs.Empty);
			}
		}

		// Token: 0x0600177C RID: 6012 RVA: 0x00097DC8 File Offset: 0x00095FC8
		private void q()
		{
			this.a.Clear();
			this.c();
			this.a.SelectedObject = null;
			this.b(EventArgs.Empty);
			this.d();
			if (this.a == JNSX.CollectionType.CommandBars || this.a == JNSX.CollectionType.Panels || this.a == JNSX.CollectionType.ContextMenus)
			{
				this.OnDisableCancel(EventArgs.Empty);
			}
			this.a(EventArgs.Empty);
		}

		// Token: 0x0600177D RID: 6013 RVA: 0x00097E35 File Offset: 0x00096035
		private void r()
		{
			this.a(this.a.SelectedIndex);
		}

		// Token: 0x0600177E RID: 6014 RVA: 0x00097E48 File Offset: 0x00096048
		private void s()
		{
			this.b(this.a.SelectedIndex);
		}

		// Token: 0x1400006A RID: 106
		// (add) Token: 0x0600177F RID: 6015 RVA: 0x00097E5B File Offset: 0x0009605B
		// (remove) Token: 0x06001780 RID: 6016 RVA: 0x00097E6E File Offset: 0x0009606E
		event EventHandler JNSW.SelectedObjectChanged
		{
			add
			{
				base.Events.AddHandler(JNSX.a, value);
			}
			remove
			{
				base.Events.RemoveHandler(JNSX.a, value);
			}
		}

		// Token: 0x1400006B RID: 107
		// (add) Token: 0x06001781 RID: 6017 RVA: 0x00097E81 File Offset: 0x00096081
		// (remove) Token: 0x06001782 RID: 6018 RVA: 0x00097E94 File Offset: 0x00096094
		event EventHandler JNSW.RefreshTree
		{
			add
			{
				base.Events.AddHandler(JNSX.b, value);
			}
			remove
			{
				base.Events.RemoveHandler(JNSX.b, value);
			}
		}

		// Token: 0x06001783 RID: 6019 RVA: 0x00097EA8 File Offset: 0x000960A8
		private void a(EventArgs A_1)
		{
			EventHandler eventHandler = base.Events[JNSX.b] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, A_1);
			}
		}

		// Token: 0x06001784 RID: 6020 RVA: 0x00097ED8 File Offset: 0x000960D8
		private void b(EventArgs A_1)
		{
			this.k();
			EventHandler eventHandler = base.Events[JNSX.a] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, A_1);
			}
		}

		// Token: 0x06001785 RID: 6021 RVA: 0x00097F0C File Offset: 0x0009610C
		private void a(int A_1)
		{
			if (A_1 > 0)
			{
				object value = this.a[A_1];
				int num = A_1 - 1;
				this.a[A_1] = this.a[num];
				this.a[num] = value;
				this.c();
				this.a.SelectedIndex = num;
				this.a.Refresh();
			}
		}

		// Token: 0x06001786 RID: 6022 RVA: 0x00097F70 File Offset: 0x00096170
		private void b(int A_1)
		{
			if (A_1 < this.a.Count - 1)
			{
				object value = this.a[A_1];
				int num = A_1 + 1;
				this.a[A_1] = this.a[num];
				this.a[num] = value;
				this.c();
				this.a.SelectedIndex = num;
				this.a.Refresh();
			}
		}

		// Token: 0x06001787 RID: 6023 RVA: 0x00097FE0 File Offset: 0x000961E0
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

		// Token: 0x06001788 RID: 6024 RVA: 0x0009801F File Offset: 0x0009621F
		private void b(object A_1)
		{
			this.a.Add(A_1);
			this.c();
			this.a(A_1);
		}

		// Token: 0x06001789 RID: 6025 RVA: 0x0009803C File Offset: 0x0009623C
		private void t()
		{
			UICommandCollection uicommandCollection = (UICommandCollection)this.a;
			UICommand uicommand = null;
			if (uicommandCollection.a is UICommandManager)
			{
				this.j();
				JNSP jnsp = new JNSP();
				UICommandManager uicommandManager = (UICommandManager)uicommandCollection.a;
				uicommand = jnsp.a(uicommandManager, uicommandManager.ImageList, uicommandManager.LargeImageList);
				if (uicommand != null)
				{
					uicommand.a = uicommandManager;
				}
			}
			if (uicommand != null)
			{
				uicommand.a(uicommandCollection.a);
				this.b(uicommand);
				this.j();
			}
		}

		// Token: 0x0600178A RID: 6026 RVA: 0x000980B8 File Offset: 0x000962B8
		private void u()
		{
			this.b(new UICommandCategory
			{
				CategoryName = this.a(typeof(UICommandCategory), global::a.a("ᒬᓊᓝᓎᓐᓘᓛᓢ"), 1, global::a.a("ᒬᓊᓝᓎᓐᓘᓛᓢᒷᓊᓖᓎ"))
			});
			this.e();
		}

		// Token: 0x0600178B RID: 6027 RVA: 0x00098104 File Offset: 0x00096304
		private void v()
		{
			this.b(new UIContextMenu
			{
				a = ((UIContextMenuCollection)this.a).a,
				Key = this.a(typeof(UIContextMenu), global::a.a("ᒬᓘᓗᓝᓎᓡᓝᒶᓎᓗᓞ"), 1, global::a.a("ᒴᓎᓢ"))
			});
			this.g();
		}

		// Token: 0x0600178C RID: 6028 RVA: 0x00098168 File Offset: 0x00096368
		private void w()
		{
			AddPanelWizard addPanelWizard = new AddPanelWizard();
			UIPanelBase uipanelBase = addPanelWizard.a(this.a, false);
			if (uipanelBase != null)
			{
				this.b(uipanelBase);
				if (!this.h())
				{
					this.b();
				}
			}
		}

		// Token: 0x0600178D RID: 6029 RVA: 0x000981A4 File Offset: 0x000963A4
		private void x()
		{
			UITabPage a_ = new UITabPage();
			this.b(a_);
		}

		// Token: 0x0600178E RID: 6030 RVA: 0x000981C0 File Offset: 0x000963C0
		private void y()
		{
			this.b(new UICommandBar
			{
				a = ((UICommandBarCollection)this.a).a(),
				Key = this.a(typeof(UICommandBar), global::a.a("ᒬᓘᓖᓖᓊᓗᓍᒫᓊᓛ"), 1, global::a.a("ᒴᓎᓢ"))
			});
			this.i();
		}

		// Token: 0x0600178F RID: 6031 RVA: 0x00098224 File Offset: 0x00096424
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

		// Token: 0x06001790 RID: 6032 RVA: 0x000982CC File Offset: 0x000964CC
		private void z()
		{
			this.a = new Container();
			ResourceManager resourceManager = new ResourceManager(typeof(JNSX));
			this.a = new ToolBar();
			this.a = new ToolBarButton();
			this.b = new ToolBarButton();
			this.c = new ToolBarButton();
			this.d = new ToolBarButton();
			this.e = new ToolBarButton();
			this.f = new ToolBarButton();
			this.a = new ImageList(this.a);
			this.a = new ListBox();
			this.a = new Splitter();
			this.a = new PropertyGrid();
			base.SuspendLayout();
			this.a.Appearance = ToolBarAppearance.Flat;
			this.a.Buttons.AddRange(new ToolBarButton[]
			{
				this.a,
				this.b,
				this.c,
				this.d,
				this.e,
				this.f
			});
			this.a.Divider = false;
			this.a.DropDownArrows = true;
			this.a.ImageList = this.a;
			this.a.Name = global::a.a("ᓝᓋᒸᓙᓎᓛᓊᓝᓒᓘᓗᓜ");
			this.a.ShowToolTips = true;
			this.a.Size = new Size(496, 23);
			this.a.TabIndex = 3;
			this.a.TextAlign = ToolBarTextAlign.Right;
			this.a.ButtonClick += this.a;
			this.a.ImageIndex = 0;
			this.a.Tag = global::a.a("ᒪᓍᓍ");
			this.a.Text = global::a.a("ᒪᓍᓍ");
			this.b.ImageIndex = 1;
			this.b.Tag = global::a.a("ᒻᓎᓖᓘᓟᓎ");
			this.b.Text = global::a.a("ᒻᓎᓖᓘᓟᓎ");
			this.c.ImageIndex = 2;
			this.c.Tag = global::a.a("ᒬᓕᓎᓊᓛ");
			this.c.Text = global::a.a("ᒬᓕᓎᓊᓛ");
			this.d.Style = ToolBarButtonStyle.Separator;
			this.e.ImageIndex = 3;
			this.e.Tag = global::a.a("ᒾᓙ");
			this.f.ImageIndex = 4;
			this.f.Tag = global::a.a("ᒭᓘᓠᓗ");
			this.a.ColorDepth = ColorDepth.Depth8Bit;
			this.a.ImageSize = new Size(16, 16);
			this.a.ImageStream = (ImageListStreamer)resourceManager.GetObject(global::a.a("ᓒᓌᓘᓗᓜᒗᒲᓖᓊᓐᓎᒼᓝᓛᓎᓊᓖ"));
			this.a.TransparentColor = Color.Transparent;
			this.a.Dock = DockStyle.Left;
			this.a.DrawMode = DrawMode.OwnerDrawFixed;
			this.a.IntegralHeight = false;
			this.a.Location = new Point(0, 23);
			this.a.Name = global::a.a("ᓕᓒᓜᓝ");
			this.a.Size = new Size(168, 385);
			this.a.TabIndex = 4;
			this.a.Resize += this.b;
			this.a.MouseDown += this.a;
			this.a.DrawItem += this.a;
			this.a.SelectedIndexChanged += this.a;
			this.a.Location = new Point(168, 23);
			this.a.Name = global::a.a("ᓜᓙᓕᓒᓝᓝᓎᓛᒚ");
			this.a.Size = new Size(8, 385);
			this.a.TabIndex = 6;
			this.a.TabStop = false;
			this.a.CommandsVisibleIfAvailable = true;
			this.a.Dock = DockStyle.Fill;
			this.a.LargeButtons = false;
			this.a.LineColor = SystemColors.Control;
			this.a.Location = new Point(176, 23);
			this.a.Name = global::a.a("ᓙᓛᓘᓙᓎᓛᓝᓒᓎᓜ");
			this.a.PropertySort = PropertySort.Alphabetical;
			this.a.Size = new Size(320, 385);
			this.a.TabIndex = 7;
			this.a.Text = global::a.a("ᓙᓛᓘᓙᓎᓛᓝᓢᒰᓛᓒᓍᒚ");
			this.a.ToolbarVisible = false;
			this.a.ViewBackColor = SystemColors.Window;
			this.a.ViewForeColor = SystemColors.WindowText;
			this.a.PropertyValueChanged += this.a;
			base.Controls.AddRange(new Control[]
			{
				this.a,
				this.a,
				this.a,
				this.a
			});
			this.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			base.Name = global::a.a("ᒬᓘᓕᓕᓎᓌᓝᓒᓘᓗᒹᓊᓐᓎ");
			base.Size = new Size(496, 408);
			base.ResumeLayout(false);
		}

		// Token: 0x06001791 RID: 6033 RVA: 0x00098838 File Offset: 0x00096A38
		private void a(object A_1, EventArgs A_2)
		{
			if (this.a.SelectedIndex == -1)
			{
				this.a.SelectedObject = null;
			}
			else
			{
				this.a.SelectedObject = ((ON)this.a.SelectedItem).Object;
				this.a.Enabled = this.n();
				this.a.Invalidate();
				this.a.Refresh();
			}
			this.b(EventArgs.Empty);
		}

		// Token: 0x06001792 RID: 6034 RVA: 0x000988B4 File Offset: 0x00096AB4
		private void a(object A_1, PropertyValueChangedEventArgs A_2)
		{
			if (A_2.ChangedItem.Label == global::a.a("ᒴᓎᓢ") || A_2.ChangedItem.Label == global::a.a("ᒬᓊᓝᓎᓐᓘᓛᓢᒷᓊᓖᓎ"))
			{
				int selectedIndex = this.a.SelectedIndex;
				this.c();
				this.a.SelectedIndex = selectedIndex;
			}
			this.OnDataChanged(EventArgs.Empty);
		}

		// Token: 0x06001793 RID: 6035 RVA: 0x00098924 File Offset: 0x00096B24
		private void a(object A_1, ToolBarButtonClickEventArgs A_2)
		{
			string text;
			if (A_2.Button.Tag != null && (text = (string)A_2.Button.Tag) != null)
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
				else
				{
					this.o();
				}
			}
			this.OnDataChanged(EventArgs.Empty);
		}

		// Token: 0x06001794 RID: 6036 RVA: 0x000989FC File Offset: 0x00096BFC
		private void a(object A_1, DrawItemEventArgs A_2)
		{
			A_2.DrawBackground();
			if (A_2.Index > -1)
			{
				int num = A_2.Bounds.X + 2;
				if (this.a != null)
				{
					A_2.Graphics.DrawImageUnscaled(this.a, num, A_2.Bounds.Top + (A_2.Bounds.Height - this.a.Height) / 2);
					num += this.a.Width + 2;
				}
				StringFormat stringFormat = new StringFormat();
				stringFormat.FormatFlags = StringFormatFlags.NoWrap;
				stringFormat.LineAlignment = StringAlignment.Center;
				Rectangle r = new Rectangle(num, A_2.Bounds.Y, A_2.Bounds.Right - num, A_2.Bounds.Height);
				Brush brush = new SolidBrush(A_2.ForeColor);
				A_2.Graphics.DrawString(((ON)this.a.Items[A_2.Index]).Name, this.a.Font, brush, r, stringFormat);
				brush.Dispose();
				stringFormat.Dispose();
			}
			if ((A_2.State & DrawItemState.Focus) != DrawItemState.None)
			{
				A_2.DrawFocusRectangle();
			}
		}

		// Token: 0x06001795 RID: 6037 RVA: 0x00098B3E File Offset: 0x00096D3E
		private void b(object A_1, EventArgs A_2)
		{
			this.a.Invalidate();
			this.a.Refresh();
		}

		// Token: 0x06001796 RID: 6038 RVA: 0x00098B58 File Offset: 0x00096D58
		private void a(object A_1, MouseEventArgs A_2)
		{
			if (this.a == JNSX.CollectionType.Commands)
			{
				int num = this.a.IndexFromPoint(A_2.X, A_2.Y);
				if (num != -1)
				{
					UICommand uicommand = (UICommand)((ON)this.a.Items[num]).Object;
					if (uicommand != null && this.a != null)
					{
						JNSDF jnsdf = new JNSDF(this.a, uicommand);
						jnsdf.a();
					}
				}
			}
		}

		// Token: 0x04000922 RID: 2338
		private IContainer a;

		// Token: 0x04000923 RID: 2339
		private UICommandManager a;

		// Token: 0x04000924 RID: 2340
		private UIPanelManager a;

		// Token: 0x04000925 RID: 2341
		private UITab a;

		// Token: 0x04000926 RID: 2342
		private ICollection a;

		// Token: 0x04000927 RID: 2343
		private JNSX.CollectionType a;

		// Token: 0x04000928 RID: 2344
		private ToolBar a;

		// Token: 0x04000929 RID: 2345
		private ToolBarButton a;

		// Token: 0x0400092A RID: 2346
		private ToolBarButton b;

		// Token: 0x0400092B RID: 2347
		private ToolBarButton c;

		// Token: 0x0400092C RID: 2348
		private ToolBarButton d;

		// Token: 0x0400092D RID: 2349
		private ToolBarButton e;

		// Token: 0x0400092E RID: 2350
		private ToolBarButton f;

		// Token: 0x0400092F RID: 2351
		private ImageList a;

		// Token: 0x04000930 RID: 2352
		private ListBox a;

		// Token: 0x04000931 RID: 2353
		private Splitter a;

		// Token: 0x04000932 RID: 2354
		private PropertyGrid a;

		// Token: 0x04000933 RID: 2355
		private ArrayList a;

		// Token: 0x04000934 RID: 2356
		private EventHandler a;

		// Token: 0x04000935 RID: 2357
		private EventHandler b;

		// Token: 0x04000936 RID: 2358
		private Image a;

		// Token: 0x04000937 RID: 2359
		private ToolbarOptions a = ToolbarOptions.All;

		// Token: 0x04000938 RID: 2360
		private static object a = new object();

		// Token: 0x04000939 RID: 2361
		private static object b = new object();

		// Token: 0x020000CC RID: 204
		private enum CollectionType
		{
			// Token: 0x0400093B RID: 2363
			None,
			// Token: 0x0400093C RID: 2364
			CommandBars,
			// Token: 0x0400093D RID: 2365
			ContextMenus,
			// Token: 0x0400093E RID: 2366
			Categories,
			// Token: 0x0400093F RID: 2367
			Commands,
			// Token: 0x04000940 RID: 2368
			Panels,
			// Token: 0x04000941 RID: 2369
			TabPage
		}
	}
}
