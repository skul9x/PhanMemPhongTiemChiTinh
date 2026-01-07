using System;
using System.Collections;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.Windows.Forms
{
	/// <summary>Represents the base functionality for all menus. Although <see cref="T:System.Windows.Forms.ToolStripDropDown" /> and <see cref="T:System.Windows.Forms.ToolStripDropDownMenu" /> replace and add functionality to the <see cref="T:System.Windows.Forms.Menu" /> control of previous versions, <see cref="T:System.Windows.Forms.Menu" /> is retained for both backward compatibility and future use if you choose.</summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x020002F1 RID: 753
	[ToolboxItemFilter("System.Windows.Forms")]
	[ListBindable(false)]
	public abstract class Menu : Component
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Windows.Forms.Menu" /> class.</summary>
		/// <param name="items">An array of type <see cref="T:System.Windows.Forms.MenuItem" /> containing the objects to add to the menu.</param>
		// Token: 0x06002F9F RID: 12191 RVA: 0x000D6CA7 File Offset: 0x000D4EA7
		protected Menu(MenuItem[] items)
		{
			if (items != null)
			{
				this.MenuItems.AddRange(items);
			}
		}

		/// <summary>Gets a value representing the window handle for the menu.</summary>
		/// <returns>The HMENU value of the menu.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x17000B35 RID: 2869
		// (get) Token: 0x06002FA0 RID: 12192 RVA: 0x000D6CBE File Offset: 0x000D4EBE
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[SRDescription("ControlHandleDescr")]
		public IntPtr Handle
		{
			get
			{
				if (this.handle == IntPtr.Zero)
				{
					this.handle = this.CreateMenuHandle();
				}
				this.CreateMenuItems();
				return this.handle;
			}
		}

		/// <summary>Gets a value indicating whether this menu contains any menu items. This property is read-only.</summary>
		/// <returns>true if this menu contains <see cref="T:System.Windows.Forms.MenuItem" /> objects; otherwise, false. The default is false.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000B36 RID: 2870
		// (get) Token: 0x06002FA1 RID: 12193 RVA: 0x000D6CEA File Offset: 0x000D4EEA
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[SRDescription("MenuIsParentDescr")]
		public virtual bool IsParent
		{
			[SecurityPermission(SecurityAction.InheritanceDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
			get
			{
				return this.items != null && this.ItemCount > 0;
			}
		}

		// Token: 0x17000B37 RID: 2871
		// (get) Token: 0x06002FA2 RID: 12194 RVA: 0x000D6CFF File Offset: 0x000D4EFF
		internal int ItemCount
		{
			get
			{
				return this._itemCount;
			}
		}

		/// <summary>Gets a value indicating the <see cref="T:System.Windows.Forms.MenuItem" /> that is used to display a list of multiple document interface (MDI) child forms.</summary>
		/// <returns>A <see cref="T:System.Windows.Forms.MenuItem" /> that represents the menu item displaying a list of MDI child forms that are open in the application.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000B38 RID: 2872
		// (get) Token: 0x06002FA3 RID: 12195 RVA: 0x000D6D08 File Offset: 0x000D4F08
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[SRDescription("MenuMDIListItemDescr")]
		public MenuItem MdiListItem
		{
			get
			{
				for (int i = 0; i < this.ItemCount; i++)
				{
					MenuItem menuItem = this.items[i];
					if (menuItem.MdiList)
					{
						return menuItem;
					}
					if (menuItem.IsParent)
					{
						menuItem = menuItem.MdiListItem;
						if (menuItem != null)
						{
							return menuItem;
						}
					}
				}
				return null;
			}
		}

		/// <summary>Gets or sets the name of the <see cref="T:System.Windows.Forms.Menu" />.</summary>
		/// <returns>A string representing the name.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000B39 RID: 2873
		// (get) Token: 0x06002FA4 RID: 12196 RVA: 0x000D6D4E File Offset: 0x000D4F4E
		// (set) Token: 0x06002FA5 RID: 12197 RVA: 0x000D6D5C File Offset: 0x000D4F5C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public string Name
		{
			get
			{
				return WindowsFormsUtils.GetComponentName(this, this.name);
			}
			set
			{
				if (value == null || value.Length == 0)
				{
					this.name = null;
				}
				else
				{
					this.name = value;
				}
				if (this.Site != null)
				{
					this.Site.Name = this.name;
				}
			}
		}

		/// <summary>Gets a value indicating the collection of <see cref="T:System.Windows.Forms.MenuItem" /> objects associated with the menu.</summary>
		/// <returns>A <see cref="T:System.Windows.Forms.Menu.MenuItemCollection" /> that represents the list of <see cref="T:System.Windows.Forms.MenuItem" /> objects stored in the menu.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000B3A RID: 2874
		// (get) Token: 0x06002FA6 RID: 12198 RVA: 0x000D6D92 File Offset: 0x000D4F92
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[SRDescription("MenuMenuItemsDescr")]
		[MergableProperty(false)]
		public Menu.MenuItemCollection MenuItems
		{
			get
			{
				if (this.itemsCollection == null)
				{
					this.itemsCollection = new Menu.MenuItemCollection(this);
				}
				return this.itemsCollection;
			}
		}

		// Token: 0x17000B3B RID: 2875
		// (get) Token: 0x06002FA7 RID: 12199 RVA: 0x0001180C File Offset: 0x0000FA0C
		internal virtual bool RenderIsRightToLeft
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets or sets user-defined data associated with the control.</summary>
		/// <returns>An object representing the data.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000B3C RID: 2876
		// (get) Token: 0x06002FA8 RID: 12200 RVA: 0x000D6DAE File Offset: 0x000D4FAE
		// (set) Token: 0x06002FA9 RID: 12201 RVA: 0x000D6DB6 File Offset: 0x000D4FB6
		[SRCategory("CatData")]
		[Localizable(false)]
		[Bindable(true)]
		[SRDescription("ControlTagDescr")]
		[DefaultValue(null)]
		[TypeConverter(typeof(StringConverter))]
		public object Tag
		{
			get
			{
				return this.userData;
			}
			set
			{
				this.userData = value;
			}
		}

		// Token: 0x06002FAA RID: 12202 RVA: 0x000D6DC0 File Offset: 0x000D4FC0
		internal void ClearHandles()
		{
			if (this.handle != IntPtr.Zero)
			{
				UnsafeNativeMethods.DestroyMenu(new HandleRef(this, this.handle));
			}
			this.handle = IntPtr.Zero;
			if (this.created)
			{
				for (int i = 0; i < this.ItemCount; i++)
				{
					this.items[i].ClearHandles();
				}
				this.created = false;
			}
		}

		/// <summary>Copies the <see cref="T:System.Windows.Forms.Menu" /> that is passed as a parameter to the current <see cref="T:System.Windows.Forms.Menu" />.</summary>
		/// <param name="menuSrc">The <see cref="T:System.Windows.Forms.Menu" /> to copy. </param>
		// Token: 0x06002FAB RID: 12203 RVA: 0x000D6E2C File Offset: 0x000D502C
		protected internal void CloneMenu(Menu menuSrc)
		{
			MenuItem[] array = null;
			if (menuSrc.items != null)
			{
				int count = menuSrc.MenuItems.Count;
				array = new MenuItem[count];
				for (int i = 0; i < count; i++)
				{
					array[i] = menuSrc.MenuItems[i].CloneMenu();
				}
			}
			this.MenuItems.Clear();
			if (array != null)
			{
				this.MenuItems.AddRange(array);
			}
		}

		/// <summary>Creates a new handle to the <see cref="T:System.Windows.Forms.Menu" />.</summary>
		/// <returns>A handle to the menu if the method succeeds; otherwise, null.</returns>
		// Token: 0x06002FAC RID: 12204 RVA: 0x000D6E90 File Offset: 0x000D5090
		[SecurityPermission(SecurityAction.InheritanceDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		protected virtual IntPtr CreateMenuHandle()
		{
			return UnsafeNativeMethods.CreatePopupMenu();
		}

		// Token: 0x06002FAD RID: 12205 RVA: 0x000D6E98 File Offset: 0x000D5098
		internal void CreateMenuItems()
		{
			if (!this.created)
			{
				for (int i = 0; i < this.ItemCount; i++)
				{
					this.items[i].CreateMenuItem();
				}
				this.created = true;
			}
		}

		// Token: 0x06002FAE RID: 12206 RVA: 0x000D6ED4 File Offset: 0x000D50D4
		internal void DestroyMenuItems()
		{
			if (this.created)
			{
				for (int i = 0; i < this.ItemCount; i++)
				{
					this.items[i].ClearHandles();
				}
				while (UnsafeNativeMethods.GetMenuItemCount(new HandleRef(this, this.handle)) > 0)
				{
					UnsafeNativeMethods.RemoveMenu(new HandleRef(this, this.handle), 0, 1024);
				}
				this.created = false;
			}
		}

		/// <summary>Disposes of the resources, other than memory, used by the <see cref="T:System.Windows.Forms.Menu" />.</summary>
		/// <param name="disposing">true to release both managed and unmanaged resources; false to release only unmanaged resources. </param>
		// Token: 0x06002FAF RID: 12207 RVA: 0x000D6F3C File Offset: 0x000D513C
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				while (this.ItemCount > 0)
				{
					MenuItem[] array = this.items;
					int num = this._itemCount - 1;
					this._itemCount = num;
					MenuItem menuItem = array[num];
					if (menuItem.Site != null && menuItem.Site.Container != null)
					{
						menuItem.Site.Container.Remove(menuItem);
					}
					menuItem.Menu = null;
					menuItem.Dispose();
				}
				this.items = null;
			}
			if (this.handle != IntPtr.Zero)
			{
				UnsafeNativeMethods.DestroyMenu(new HandleRef(this, this.handle));
				this.handle = IntPtr.Zero;
				if (disposing)
				{
					this.ClearHandles();
				}
			}
			base.Dispose(disposing);
		}

		/// <summary>Gets the <see cref="T:System.Windows.Forms.MenuItem" /> that contains the value specified. </summary>
		/// <returns>The <see cref="T:System.Windows.Forms.MenuItem" /> that matches value; otherwise, null.</returns>
		/// <param name="type">The type of item to use to find the <see cref="T:System.Windows.Forms.MenuItem" />.</param>
		/// <param name="value">The item to use to find the <see cref="T:System.Windows.Forms.MenuItem" />.</param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x06002FB0 RID: 12208 RVA: 0x000D6FE9 File Offset: 0x000D51E9
		public MenuItem FindMenuItem(int type, IntPtr value)
		{
			IntSecurity.ControlFromHandleOrLocation.Demand();
			return this.FindMenuItemInternal(type, value);
		}

		// Token: 0x06002FB1 RID: 12209 RVA: 0x000D7000 File Offset: 0x000D5200
		private MenuItem FindMenuItemInternal(int type, IntPtr value)
		{
			for (int i = 0; i < this.ItemCount; i++)
			{
				MenuItem menuItem = this.items[i];
				if (type != 0)
				{
					if (type == 1)
					{
						if (menuItem.Shortcut == (Shortcut)((int)value))
						{
							return menuItem;
						}
					}
				}
				else if (menuItem.handle == value)
				{
					return menuItem;
				}
				menuItem = menuItem.FindMenuItemInternal(type, value);
				if (menuItem != null)
				{
					return menuItem;
				}
			}
			return null;
		}

		/// <summary>Returns the position at which a menu item should be inserted into the menu.</summary>
		/// <returns>The position at which a menu item should be inserted into the menu.</returns>
		/// <param name="mergeOrder">The merge order position for the menu item to be merged.</param>
		// Token: 0x06002FB2 RID: 12210 RVA: 0x000D7060 File Offset: 0x000D5260
		protected int FindMergePosition(int mergeOrder)
		{
			int i = 0;
			int num = this.ItemCount;
			while (i < num)
			{
				int num2 = (i + num) / 2;
				if (this.items[num2].MergeOrder <= mergeOrder)
				{
					i = num2 + 1;
				}
				else
				{
					num = num2;
				}
			}
			return i;
		}

		// Token: 0x06002FB3 RID: 12211 RVA: 0x000D709C File Offset: 0x000D529C
		internal int xFindMergePosition(int mergeOrder)
		{
			int result = 0;
			int num = 0;
			while (num < this.ItemCount && this.items[num].MergeOrder <= mergeOrder)
			{
				if (this.items[num].MergeOrder < mergeOrder)
				{
					result = num + 1;
				}
				else if (mergeOrder == this.items[num].MergeOrder)
				{
					result = num;
					break;
				}
				num++;
			}
			return result;
		}

		// Token: 0x06002FB4 RID: 12212 RVA: 0x000D70F8 File Offset: 0x000D52F8
		internal void UpdateRtl(bool setRightToLeftBit)
		{
			foreach (object obj in this.MenuItems)
			{
				MenuItem menuItem = (MenuItem)obj;
				menuItem.UpdateItemRtl(setRightToLeftBit);
				menuItem.UpdateRtl(setRightToLeftBit);
			}
		}

		/// <summary>Gets the <see cref="T:System.Windows.Forms.ContextMenu" /> that contains this menu.</summary>
		/// <returns>The <see cref="T:System.Windows.Forms.ContextMenu" /> that contains this menu. The default is null.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x06002FB5 RID: 12213 RVA: 0x000D7158 File Offset: 0x000D5358
		public ContextMenu GetContextMenu()
		{
			Menu menu = this;
			while (!(menu is ContextMenu))
			{
				if (!(menu is MenuItem))
				{
					return null;
				}
				menu = ((MenuItem)menu).Menu;
			}
			return (ContextMenu)menu;
		}

		/// <summary>Gets the <see cref="T:System.Windows.Forms.MainMenu" /> that contains this menu.</summary>
		/// <returns>The <see cref="T:System.Windows.Forms.MainMenu" /> that contains this menu.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x06002FB6 RID: 12214 RVA: 0x000D7190 File Offset: 0x000D5390
		public MainMenu GetMainMenu()
		{
			Menu menu = this;
			while (!(menu is MainMenu))
			{
				if (!(menu is MenuItem))
				{
					return null;
				}
				menu = ((MenuItem)menu).Menu;
			}
			return (MainMenu)menu;
		}

		// Token: 0x06002FB7 RID: 12215 RVA: 0x000D71C5 File Offset: 0x000D53C5
		internal virtual void ItemsChanged(int change)
		{
			if (change <= 1)
			{
				this.DestroyMenuItems();
			}
		}

		// Token: 0x06002FB8 RID: 12216 RVA: 0x000D71D4 File Offset: 0x000D53D4
		private IntPtr MatchKeyToMenuItem(int startItem, char key, Menu.MenuItemKeyComparer comparer)
		{
			int num = -1;
			bool flag = false;
			int num2 = 0;
			while (num2 < this.items.Length && !flag)
			{
				int num3 = (startItem + num2) % this.items.Length;
				MenuItem menuItem = this.items[num3];
				if (menuItem != null && comparer(menuItem, key))
				{
					if (num < 0)
					{
						num = menuItem.MenuIndex;
					}
					else
					{
						flag = true;
					}
				}
				num2++;
			}
			if (num < 0)
			{
				return IntPtr.Zero;
			}
			int high = flag ? 3 : 2;
			return (IntPtr)NativeMethods.Util.MAKELONG(num, high);
		}

		/// <summary>Merges the <see cref="T:System.Windows.Forms.MenuItem" /> objects of one menu with the current menu.</summary>
		/// <param name="menuSrc">The <see cref="T:System.Windows.Forms.Menu" /> whose menu items are merged with the menu items of the current menu. </param>
		/// <exception cref="T:System.ArgumentException">It was attempted to merge the menu with itself. </exception>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x06002FB9 RID: 12217 RVA: 0x000D7254 File Offset: 0x000D5454
		public virtual void MergeMenu(Menu menuSrc)
		{
			if (menuSrc == this)
			{
				throw new ArgumentException(SR.GetString("MenuMergeWithSelf"), "menuSrc");
			}
			if (menuSrc.items != null && this.items == null)
			{
				this.MenuItems.Clear();
			}
			for (int i = 0; i < menuSrc.ItemCount; i++)
			{
				MenuItem menuItem = menuSrc.items[i];
				MenuMerge mergeType = menuItem.MergeType;
				if (mergeType != MenuMerge.Add)
				{
					if (mergeType - MenuMerge.Replace <= 1)
					{
						int mergeOrder = menuItem.MergeOrder;
						int j = this.xFindMergePosition(mergeOrder);
						while (j < this.ItemCount)
						{
							MenuItem menuItem2 = this.items[j];
							if (menuItem2.MergeOrder != mergeOrder)
							{
								this.MenuItems.Add(j, menuItem.MergeMenu());
								goto IL_11D;
							}
							if (menuItem2.MergeType != MenuMerge.Add)
							{
								if (menuItem.MergeType != MenuMerge.MergeItems || menuItem2.MergeType != MenuMerge.MergeItems)
								{
									menuItem2.Dispose();
									this.MenuItems.Add(j, menuItem.MergeMenu());
									goto IL_11D;
								}
								menuItem2.MergeMenu(menuItem);
								goto IL_11D;
							}
							else
							{
								j++;
							}
						}
						this.MenuItems.Add(j, menuItem.MergeMenu());
					}
				}
				else
				{
					this.MenuItems.Add(this.FindMergePosition(menuItem.MergeOrder), menuItem.MergeMenu());
				}
				IL_11D:;
			}
		}

		// Token: 0x06002FBA RID: 12218 RVA: 0x000D7390 File Offset: 0x000D5590
		internal virtual bool ProcessInitMenuPopup(IntPtr handle)
		{
			MenuItem menuItem = this.FindMenuItemInternal(0, handle);
			if (menuItem != null)
			{
				menuItem._OnInitMenuPopup(EventArgs.Empty);
				menuItem.CreateMenuItems();
				return true;
			}
			return false;
		}

		/// <summary>Processes a command key.</summary>
		/// <returns>true if the character was processed by the control; otherwise, false.</returns>
		/// <param name="msg">A <see cref="T:System.Windows.Forms.Message" />, passed by reference that represents the window message to process.</param>
		/// <param name="keyData">One of the <see cref="T:System.Windows.Forms.Keys" /> values that represents the key to process.</param>
		// Token: 0x06002FBB RID: 12219 RVA: 0x000D73C0 File Offset: 0x000D55C0
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		[SecurityPermission(SecurityAction.InheritanceDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		protected internal virtual bool ProcessCmdKey(ref Message msg, Keys keyData)
		{
			MenuItem menuItem = this.FindMenuItemInternal(1, (IntPtr)((int)keyData));
			return menuItem != null && menuItem.ShortcutClick();
		}

		// Token: 0x17000B3D RID: 2877
		// (get) Token: 0x06002FBC RID: 12220 RVA: 0x000D73E8 File Offset: 0x000D55E8
		internal int SelectedMenuItemIndex
		{
			get
			{
				for (int i = 0; i < this.items.Length; i++)
				{
					MenuItem menuItem = this.items[i];
					if (menuItem != null && menuItem.Selected)
					{
						return i;
					}
				}
				return -1;
			}
		}

		/// <summary>Returns a <see cref="T:System.String" /> that represents the <see cref="T:System.Windows.Forms.Menu" /> control.</summary>
		/// <returns>A <see cref="T:System.String" /> that represents the current <see cref="T:System.Windows.Forms.Menu" />.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x06002FBD RID: 12221 RVA: 0x000D7420 File Offset: 0x000D5620
		public override string ToString()
		{
			string str = base.ToString();
			return str + ", Items.Count: " + this.ItemCount.ToString(CultureInfo.CurrentCulture);
		}

		// Token: 0x06002FBE RID: 12222 RVA: 0x000D7454 File Offset: 0x000D5654
		internal void WmMenuChar(ref Message m)
		{
			Menu menu = (m.LParam == this.handle) ? this : this.FindMenuItemInternal(0, m.LParam);
			if (menu == null)
			{
				return;
			}
			char key = char.ToUpper((char)NativeMethods.Util.LOWORD(m.WParam), CultureInfo.CurrentCulture);
			m.Result = menu.WmMenuCharInternal(key);
		}

		// Token: 0x06002FBF RID: 12223 RVA: 0x000D74B0 File Offset: 0x000D56B0
		internal IntPtr WmMenuCharInternal(char key)
		{
			int startItem = (this.SelectedMenuItemIndex + 1) % this.items.Length;
			IntPtr intPtr = this.MatchKeyToMenuItem(startItem, key, new Menu.MenuItemKeyComparer(this.CheckOwnerDrawItemWithMnemonic));
			if (intPtr == IntPtr.Zero)
			{
				intPtr = this.MatchKeyToMenuItem(startItem, key, new Menu.MenuItemKeyComparer(this.CheckOwnerDrawItemNoMnemonic));
			}
			return intPtr;
		}

		// Token: 0x06002FC0 RID: 12224 RVA: 0x000D7507 File Offset: 0x000D5707
		private bool CheckOwnerDrawItemWithMnemonic(MenuItem mi, char key)
		{
			return mi.OwnerDraw && mi.Mnemonic == key;
		}

		// Token: 0x06002FC1 RID: 12225 RVA: 0x000D751C File Offset: 0x000D571C
		private bool CheckOwnerDrawItemNoMnemonic(MenuItem mi, char key)
		{
			return mi.OwnerDraw && mi.Mnemonic == '\0' && mi.Text.Length > 0 && char.ToUpper(mi.Text[0], CultureInfo.CurrentCulture) == key;
		}

		// Token: 0x040013A2 RID: 5026
		internal const int CHANGE_ITEMS = 0;

		// Token: 0x040013A3 RID: 5027
		internal const int CHANGE_VISIBLE = 1;

		// Token: 0x040013A4 RID: 5028
		internal const int CHANGE_MDI = 2;

		// Token: 0x040013A5 RID: 5029
		internal const int CHANGE_MERGE = 3;

		// Token: 0x040013A6 RID: 5030
		internal const int CHANGE_ITEMADDED = 4;

		/// <summary>Specifies that the <see cref="M:System.Windows.Forms.Menu.FindMenuItem(System.Int32,System.IntPtr)" /> method should search for a handle.</summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x040013A7 RID: 5031
		public const int FindHandle = 0;

		/// <summary>Specifies that the <see cref="M:System.Windows.Forms.Menu.FindMenuItem(System.Int32,System.IntPtr)" /> method should search for a shortcut.</summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x040013A8 RID: 5032
		public const int FindShortcut = 1;

		// Token: 0x040013A9 RID: 5033
		private Menu.MenuItemCollection itemsCollection;

		// Token: 0x040013AA RID: 5034
		internal MenuItem[] items;

		// Token: 0x040013AB RID: 5035
		private int _itemCount;

		// Token: 0x040013AC RID: 5036
		internal IntPtr handle;

		// Token: 0x040013AD RID: 5037
		internal bool created;

		// Token: 0x040013AE RID: 5038
		private object userData;

		// Token: 0x040013AF RID: 5039
		private string name;

		// Token: 0x020006D4 RID: 1748
		// (Invoke) Token: 0x06006AB7 RID: 27319
		private delegate bool MenuItemKeyComparer(MenuItem mi, char key);

		/// <summary>Represents a collection of <see cref="T:System.Windows.Forms.MenuItem" /> objects.</summary>
		// Token: 0x020006D5 RID: 1749
		[ListBindable(false)]
		public class MenuItemCollection : IList, ICollection, IEnumerable
		{
			/// <summary>Initializes a new instance of the <see cref="T:System.Windows.Forms.Menu.MenuItemCollection" /> class.</summary>
			/// <param name="owner">The <see cref="T:System.Windows.Forms.Menu" /> that owns this collection. </param>
			// Token: 0x06006ABA RID: 27322 RVA: 0x0018AEE6 File Offset: 0x001890E6
			public MenuItemCollection(Menu owner)
			{
				this.owner = owner;
			}

			/// <summary>Retrieves the <see cref="T:System.Windows.Forms.MenuItem" /> at the specified indexed location in the collection.</summary>
			/// <returns>The <see cref="T:System.Windows.Forms.MenuItem" /> at the specified location.</returns>
			/// <param name="index">The indexed location of the <see cref="T:System.Windows.Forms.MenuItem" /> in the collection. </param>
			/// <exception cref="T:System.ArgumentException">The <paramref name="value" /> parameter is null.or The <paramref name="index" /> parameter is less than zero.or The <paramref name="index" /> parameter is greater than the number of menu items in the collection, and the collection of menu items is not null. </exception>
			// Token: 0x1700172A RID: 5930
			public virtual MenuItem this[int index]
			{
				get
				{
					if (index < 0 || index >= this.owner.ItemCount)
					{
						throw new ArgumentOutOfRangeException("index", SR.GetString("InvalidArgument", new object[]
						{
							"index",
							index.ToString(CultureInfo.CurrentCulture)
						}));
					}
					return this.owner.items[index];
				}
			}

			/// <summary>For a description of this member, see <see cref="P:System.Collections.IList.Item(System.Int32)" />.</summary>
			/// <returns>The <see cref="T:System.Windows.Forms.MenuItem" /> at the specified index.</returns>
			/// <param name="index">The zero-based index of the element to get.</param>
			// Token: 0x1700172B RID: 5931
			object IList.this[int index]
			{
				get
				{
					return this[index];
				}
				set
				{
					throw new NotSupportedException();
				}
			}

			/// <summary>Gets an item with the specified key from the collection.</summary>
			/// <returns>The <see cref="T:System.Windows.Forms.MenuItem" /> with the specified key.</returns>
			/// <param name="key">The name of the item to retrieve from the collection.</param>
			// Token: 0x1700172C RID: 5932
			public virtual MenuItem this[string key]
			{
				get
				{
					if (string.IsNullOrEmpty(key))
					{
						return null;
					}
					int index = this.IndexOfKey(key);
					if (this.IsValidIndex(index))
					{
						return this[index];
					}
					return null;
				}
			}

			/// <summary>Gets a value indicating the total number of <see cref="T:System.Windows.Forms.MenuItem" /> objects in the collection.</summary>
			/// <returns>The number of <see cref="T:System.Windows.Forms.MenuItem" /> objects in the collection.</returns>
			// Token: 0x1700172D RID: 5933
			// (get) Token: 0x06006ABF RID: 27327 RVA: 0x0018AF95 File Offset: 0x00189195
			public int Count
			{
				get
				{
					return this.owner.ItemCount;
				}
			}

			/// <summary>For a description of this member, see <see cref="P:System.Collections.ICollection.SyncRoot" />.</summary>
			/// <returns>An object that can be used to synchronize access to the <see cref="T:System.Windows.Forms.Menu.MenuItemCollection" />.</returns>
			// Token: 0x1700172E RID: 5934
			// (get) Token: 0x06006AC0 RID: 27328 RVA: 0x00006A49 File Offset: 0x00004C49
			object ICollection.SyncRoot
			{
				get
				{
					return this;
				}
			}

			/// <summary>For a description of this member, see <see cref="P:System.Collections.ICollection.IsSynchronized" />.</summary>
			/// <returns>false in all cases.</returns>
			// Token: 0x1700172F RID: 5935
			// (get) Token: 0x06006AC1 RID: 27329 RVA: 0x0001180C File Offset: 0x0000FA0C
			bool ICollection.IsSynchronized
			{
				get
				{
					return false;
				}
			}

			/// <summary>For a description of this member, see <see cref="P:System.Collections.IList.IsFixedSize" />.</summary>
			/// <returns>false in all cases.</returns>
			// Token: 0x17001730 RID: 5936
			// (get) Token: 0x06006AC2 RID: 27330 RVA: 0x0001180C File Offset: 0x0000FA0C
			bool IList.IsFixedSize
			{
				get
				{
					return false;
				}
			}

			/// <summary>Gets a value indicating whether the collection is read-only.</summary>
			/// <returns>true if the collection is read-only; otherwise, false. The default is false.</returns>
			// Token: 0x17001731 RID: 5937
			// (get) Token: 0x06006AC3 RID: 27331 RVA: 0x0001180C File Offset: 0x0000FA0C
			public bool IsReadOnly
			{
				get
				{
					return false;
				}
			}

			/// <summary>Adds a new <see cref="T:System.Windows.Forms.MenuItem" />, to the end of the current menu, with a specified caption.</summary>
			/// <returns>A <see cref="T:System.Windows.Forms.MenuItem" /> that represents the menu item being added to the collection.</returns>
			/// <param name="caption">The caption of the menu item. </param>
			// Token: 0x06006AC4 RID: 27332 RVA: 0x0018AFA4 File Offset: 0x001891A4
			public virtual MenuItem Add(string caption)
			{
				MenuItem menuItem = new MenuItem(caption);
				this.Add(menuItem);
				return menuItem;
			}

			/// <summary>Adds a new <see cref="T:System.Windows.Forms.MenuItem" /> to the end of the current menu with a specified caption and a specified event handler for the <see cref="E:System.Windows.Forms.MenuItem.Click" /> event.</summary>
			/// <returns>A <see cref="T:System.Windows.Forms.MenuItem" /> that represents the menu item being added to the collection.</returns>
			/// <param name="caption">The caption of the menu item. </param>
			/// <param name="onClick">An <see cref="T:System.EventHandler" /> that represents the event handler that is called when the item is clicked by the user, or when a user presses an accelerator or shortcut key for the menu item. </param>
			// Token: 0x06006AC5 RID: 27333 RVA: 0x0018AFC4 File Offset: 0x001891C4
			public virtual MenuItem Add(string caption, EventHandler onClick)
			{
				MenuItem menuItem = new MenuItem(caption, onClick);
				this.Add(menuItem);
				return menuItem;
			}

			/// <summary>Adds a new <see cref="T:System.Windows.Forms.MenuItem" /> to the end of this menu with the specified caption, <see cref="E:System.Windows.Forms.MenuItem.Click" /> event handler, and items.</summary>
			/// <returns>A <see cref="T:System.Windows.Forms.MenuItem" /> that represents the menu item being added to the collection.</returns>
			/// <param name="caption">The caption of the menu item. </param>
			/// <param name="items">An array of <see cref="T:System.Windows.Forms.MenuItem" /> objects that this <see cref="T:System.Windows.Forms.MenuItem" /> will contain. </param>
			// Token: 0x06006AC6 RID: 27334 RVA: 0x0018AFE4 File Offset: 0x001891E4
			public virtual MenuItem Add(string caption, MenuItem[] items)
			{
				MenuItem menuItem = new MenuItem(caption, items);
				this.Add(menuItem);
				return menuItem;
			}

			/// <summary>Adds a previously created <see cref="T:System.Windows.Forms.MenuItem" /> to the end of the current menu.</summary>
			/// <returns>The zero-based index where the item is stored in the collection.</returns>
			/// <param name="item">The <see cref="T:System.Windows.Forms.MenuItem" /> to add. </param>
			// Token: 0x06006AC7 RID: 27335 RVA: 0x0018B002 File Offset: 0x00189202
			public virtual int Add(MenuItem item)
			{
				return this.Add(this.owner.ItemCount, item);
			}

			/// <summary>Adds a previously created <see cref="T:System.Windows.Forms.MenuItem" /> at the specified index within the menu item collection.</summary>
			/// <returns>The zero-based index where the item is stored in the collection.</returns>
			/// <param name="index">The position to add the new item. </param>
			/// <param name="item">The <see cref="T:System.Windows.Forms.MenuItem" /> to add. </param>
			/// <exception cref="T:System.Exception">The <see cref="T:System.Windows.Forms.MenuItem" /> being added is already in use. </exception>
			/// <exception cref="T:System.ArgumentException">The index supplied in the <paramref name="index" /> parameter is larger than the size of the collection. </exception>
			// Token: 0x06006AC8 RID: 27336 RVA: 0x0018B018 File Offset: 0x00189218
			public virtual int Add(int index, MenuItem item)
			{
				if (item.Menu != null)
				{
					if (this.owner is MenuItem)
					{
						for (MenuItem menuItem = (MenuItem)this.owner; menuItem != null; menuItem = (MenuItem)menuItem.Parent)
						{
							if (menuItem.Equals(item))
							{
								throw new ArgumentException(SR.GetString("MenuItemAlreadyExists", new object[]
								{
									item.Text
								}), "item");
							}
							if (!(menuItem.Parent is MenuItem))
							{
								break;
							}
						}
					}
					if (item.Menu.Equals(this.owner) && index > 0)
					{
						index--;
					}
					item.Menu.MenuItems.Remove(item);
				}
				if (index < 0 || index > this.owner.ItemCount)
				{
					throw new ArgumentOutOfRangeException("index", SR.GetString("InvalidArgument", new object[]
					{
						"index",
						index.ToString(CultureInfo.CurrentCulture)
					}));
				}
				if (this.owner.items == null || this.owner.items.Length == this.owner.ItemCount)
				{
					MenuItem[] array = new MenuItem[(this.owner.ItemCount < 2) ? 4 : (this.owner.ItemCount * 2)];
					if (this.owner.ItemCount > 0)
					{
						Array.Copy(this.owner.items, 0, array, 0, this.owner.ItemCount);
					}
					this.owner.items = array;
				}
				Array.Copy(this.owner.items, index, this.owner.items, index + 1, this.owner.ItemCount - index);
				this.owner.items[index] = item;
				this.owner._itemCount++;
				item.Menu = this.owner;
				this.owner.ItemsChanged(0);
				if (this.owner is MenuItem)
				{
					((MenuItem)this.owner).ItemsChanged(4, item);
				}
				return index;
			}

			/// <summary>Adds an array of previously created <see cref="T:System.Windows.Forms.MenuItem" /> objects to the collection.</summary>
			/// <param name="items">An array of <see cref="T:System.Windows.Forms.MenuItem" /> objects representing the menu items to add to the collection. </param>
			// Token: 0x06006AC9 RID: 27337 RVA: 0x0018B210 File Offset: 0x00189410
			public virtual void AddRange(MenuItem[] items)
			{
				if (items == null)
				{
					throw new ArgumentNullException("items");
				}
				foreach (MenuItem item in items)
				{
					this.Add(item);
				}
			}

			/// <summary>For a description of this member, see <see cref="M:System.Collections.IList.Add(System.Object)" />.</summary>
			/// <returns>The position into which the <see cref="T:System.Windows.Forms.MenuItem" /> was inserted.</returns>
			/// <param name="value">The <see cref="T:System.Windows.Forms.MenuItem" /> to add to the collection.</param>
			// Token: 0x06006ACA RID: 27338 RVA: 0x0018B247 File Offset: 0x00189447
			int IList.Add(object value)
			{
				if (value is MenuItem)
				{
					return this.Add((MenuItem)value);
				}
				throw new ArgumentException(SR.GetString("MenuBadMenuItem"), "value");
			}

			/// <summary>Determines if the specified <see cref="T:System.Windows.Forms.MenuItem" /> is a member of the collection.</summary>
			/// <returns>true if the <see cref="T:System.Windows.Forms.MenuItem" /> is a member of the collection; otherwise, false.</returns>
			/// <param name="value">The <see cref="T:System.Windows.Forms.MenuItem" /> to locate in the collection. </param>
			// Token: 0x06006ACB RID: 27339 RVA: 0x0018B272 File Offset: 0x00189472
			public bool Contains(MenuItem value)
			{
				return this.IndexOf(value) != -1;
			}

			/// <summary>For a description of this member, see <see cref="M:System.Collections.IList.Contains(System.Object)" />.</summary>
			/// <returns>true if the specified object is a <see cref="T:System.Windows.Forms.MenuItem" /> in the collection; otherwise, false.</returns>
			/// <param name="value">The object to locate in the collection.</param>
			// Token: 0x06006ACC RID: 27340 RVA: 0x0018B281 File Offset: 0x00189481
			bool IList.Contains(object value)
			{
				return value is MenuItem && this.Contains((MenuItem)value);
			}

			/// <summary>Determines whether the collection contains an item with the specified key.</summary>
			/// <returns>true if the collection contains an item with the specified key, otherwise, false. </returns>
			/// <param name="key">The name of the item to look for.</param>
			// Token: 0x06006ACD RID: 27341 RVA: 0x0018B299 File Offset: 0x00189499
			public virtual bool ContainsKey(string key)
			{
				return this.IsValidIndex(this.IndexOfKey(key));
			}

			/// <summary>Finds the items with the specified key, optionally searching the submenu items</summary>
			/// <returns>An array of <see cref="T:System.Windows.Forms.MenuItem" /> objects whose <see cref="P:System.Windows.Forms.Menu.Name" /> property matches the specified <paramref name="key" />. </returns>
			/// <param name="key">The name of the menu item to search for.</param>
			/// <param name="searchAllChildren">true to search child menu items; otherwise, false. </param>
			/// <exception cref="T:System.ArgumentNullException">
			///   <paramref name="key" /> is null or an empty string.</exception>
			// Token: 0x06006ACE RID: 27342 RVA: 0x0018B2A8 File Offset: 0x001894A8
			public MenuItem[] Find(string key, bool searchAllChildren)
			{
				if (key == null || key.Length == 0)
				{
					throw new ArgumentNullException("key", SR.GetString("FindKeyMayNotBeEmptyOrNull"));
				}
				ArrayList arrayList = this.FindInternal(key, searchAllChildren, this, new ArrayList());
				MenuItem[] array = new MenuItem[arrayList.Count];
				arrayList.CopyTo(array, 0);
				return array;
			}

			// Token: 0x06006ACF RID: 27343 RVA: 0x0018B2FC File Offset: 0x001894FC
			private ArrayList FindInternal(string key, bool searchAllChildren, Menu.MenuItemCollection menuItemsToLookIn, ArrayList foundMenuItems)
			{
				if (menuItemsToLookIn == null || foundMenuItems == null)
				{
					return null;
				}
				for (int i = 0; i < menuItemsToLookIn.Count; i++)
				{
					if (menuItemsToLookIn[i] != null && WindowsFormsUtils.SafeCompareStrings(menuItemsToLookIn[i].Name, key, true))
					{
						foundMenuItems.Add(menuItemsToLookIn[i]);
					}
				}
				if (searchAllChildren)
				{
					for (int j = 0; j < menuItemsToLookIn.Count; j++)
					{
						if (menuItemsToLookIn[j] != null && menuItemsToLookIn[j].MenuItems != null && menuItemsToLookIn[j].MenuItems.Count > 0)
						{
							foundMenuItems = this.FindInternal(key, searchAllChildren, menuItemsToLookIn[j].MenuItems, foundMenuItems);
						}
					}
				}
				return foundMenuItems;
			}

			/// <summary>Retrieves the index of a specific item in the collection.</summary>
			/// <returns>The zero-based index of the item found in the collection; otherwise, -1.</returns>
			/// <param name="value">The <see cref="T:System.Windows.Forms.MenuItem" /> to locate in the collection. </param>
			// Token: 0x06006AD0 RID: 27344 RVA: 0x0018B3AC File Offset: 0x001895AC
			public int IndexOf(MenuItem value)
			{
				for (int i = 0; i < this.Count; i++)
				{
					if (this[i] == value)
					{
						return i;
					}
				}
				return -1;
			}

			/// <summary>For a description of this member, see <see cref="M:System.Collections.IList.IndexOf(System.Object)" />.</summary>
			/// <returns>The zero-based index if <paramref name="value" /> is a <see cref="T:System.Windows.Forms.MenuItem" /> in the collection; otherwise -1.</returns>
			/// <param name="value">The <see cref="T:System.Windows.Forms.MenuItem" /> to locate in the collection.</param>
			// Token: 0x06006AD1 RID: 27345 RVA: 0x0018B3D7 File Offset: 0x001895D7
			int IList.IndexOf(object value)
			{
				if (value is MenuItem)
				{
					return this.IndexOf((MenuItem)value);
				}
				return -1;
			}

			/// <summary>Finds the index of the first occurrence of a menu item with the specified key.</summary>
			/// <returns>The zero-based index of the first menu item with the specified key.</returns>
			/// <param name="key">The name of the menu item to search for.</param>
			// Token: 0x06006AD2 RID: 27346 RVA: 0x0018B3F0 File Offset: 0x001895F0
			public virtual int IndexOfKey(string key)
			{
				if (string.IsNullOrEmpty(key))
				{
					return -1;
				}
				if (this.IsValidIndex(this.lastAccessedIndex) && WindowsFormsUtils.SafeCompareStrings(this[this.lastAccessedIndex].Name, key, true))
				{
					return this.lastAccessedIndex;
				}
				for (int i = 0; i < this.Count; i++)
				{
					if (WindowsFormsUtils.SafeCompareStrings(this[i].Name, key, true))
					{
						this.lastAccessedIndex = i;
						return i;
					}
				}
				this.lastAccessedIndex = -1;
				return -1;
			}

			/// <summary>For a description of this member, see <see cref="M:System.Collections.IList.Insert(System.Int32,System.Object)" />.</summary>
			/// <param name="index">The zero-based index at which the <see cref="T:System.Windows.Forms.MenuItem" /> should be inserted.</param>
			/// <param name="value">The <see cref="T:System.Windows.Forms.MenuItem" /> to insert into the <see cref="T:System.Windows.Forms.Menu.MenuItemCollection" />.</param>
			// Token: 0x06006AD3 RID: 27347 RVA: 0x0018B46D File Offset: 0x0018966D
			void IList.Insert(int index, object value)
			{
				if (value is MenuItem)
				{
					this.Add(index, (MenuItem)value);
					return;
				}
				throw new ArgumentException(SR.GetString("MenuBadMenuItem"), "value");
			}

			// Token: 0x06006AD4 RID: 27348 RVA: 0x0018B49A File Offset: 0x0018969A
			private bool IsValidIndex(int index)
			{
				return index >= 0 && index < this.Count;
			}

			/// <summary>Removes all <see cref="T:System.Windows.Forms.MenuItem" /> objects from the menu item collection.</summary>
			// Token: 0x06006AD5 RID: 27349 RVA: 0x0018B4AC File Offset: 0x001896AC
			public virtual void Clear()
			{
				if (this.owner.ItemCount > 0)
				{
					for (int i = 0; i < this.owner.ItemCount; i++)
					{
						this.owner.items[i].Menu = null;
					}
					this.owner._itemCount = 0;
					this.owner.items = null;
					this.owner.ItemsChanged(0);
					if (this.owner is MenuItem)
					{
						((MenuItem)this.owner).UpdateMenuItem(true);
					}
				}
			}

			/// <summary>Copies the entire collection into an existing array at a specified location within the array.</summary>
			/// <param name="dest">The destination array. </param>
			/// <param name="index">The index in the destination array at which storing begins. </param>
			// Token: 0x06006AD6 RID: 27350 RVA: 0x0018B532 File Offset: 0x00189732
			public void CopyTo(Array dest, int index)
			{
				if (this.owner.ItemCount > 0)
				{
					Array.Copy(this.owner.items, 0, dest, index, this.owner.ItemCount);
				}
			}

			/// <summary>Returns an enumerator that can be used to iterate through the menu item collection.</summary>
			/// <returns>An <see cref="T:System.Collections.IEnumerator" /> that represents the menu item collection.</returns>
			// Token: 0x06006AD7 RID: 27351 RVA: 0x0018B560 File Offset: 0x00189760
			public IEnumerator GetEnumerator()
			{
				object[] items = this.owner.items;
				return new WindowsFormsUtils.ArraySubsetEnumerator(items, this.owner.ItemCount);
			}

			/// <summary>Removes a <see cref="T:System.Windows.Forms.MenuItem" /> from the menu item collection at a specified index.</summary>
			/// <param name="index">The index of the <see cref="T:System.Windows.Forms.MenuItem" /> to remove. </param>
			// Token: 0x06006AD8 RID: 27352 RVA: 0x0018B58C File Offset: 0x0018978C
			public virtual void RemoveAt(int index)
			{
				if (index < 0 || index >= this.owner.ItemCount)
				{
					throw new ArgumentOutOfRangeException("index", SR.GetString("InvalidArgument", new object[]
					{
						"index",
						index.ToString(CultureInfo.CurrentCulture)
					}));
				}
				MenuItem menuItem = this.owner.items[index];
				menuItem.Menu = null;
				this.owner._itemCount--;
				Array.Copy(this.owner.items, index + 1, this.owner.items, index, this.owner.ItemCount - index);
				this.owner.items[this.owner.ItemCount] = null;
				this.owner.ItemsChanged(0);
				if (this.owner.ItemCount == 0)
				{
					this.Clear();
				}
			}

			/// <summary>Removes the menu item with the specified key from the collection.</summary>
			/// <param name="key">The name of the menu item to remove.</param>
			// Token: 0x06006AD9 RID: 27353 RVA: 0x0018B668 File Offset: 0x00189868
			public virtual void RemoveByKey(string key)
			{
				int index = this.IndexOfKey(key);
				if (this.IsValidIndex(index))
				{
					this.RemoveAt(index);
				}
			}

			/// <summary>Removes the specified <see cref="T:System.Windows.Forms.MenuItem" /> from the menu item collection.</summary>
			/// <param name="item">The <see cref="T:System.Windows.Forms.MenuItem" /> to remove. </param>
			// Token: 0x06006ADA RID: 27354 RVA: 0x0018B68D File Offset: 0x0018988D
			public virtual void Remove(MenuItem item)
			{
				if (item.Menu == this.owner)
				{
					this.RemoveAt(item.Index);
				}
			}

			/// <summary>For a description of this member, see <see cref="M:System.Collections.IList.Remove(System.Object)" />.</summary>
			/// <param name="value">The <see cref="T:System.Windows.Forms.MenuItem" /> to remove.</param>
			// Token: 0x06006ADB RID: 27355 RVA: 0x0018B6A9 File Offset: 0x001898A9
			void IList.Remove(object value)
			{
				if (value is MenuItem)
				{
					this.Remove((MenuItem)value);
				}
			}

			// Token: 0x04003B45 RID: 15173
			private Menu owner;

			// Token: 0x04003B46 RID: 15174
			private int lastAccessedIndex = -1;
		}
	}
}
