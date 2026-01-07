using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Crownwood.Magic.Collections;

namespace Crownwood.Magic.Menus
{
	// Token: 0x02000085 RID: 133
	[ToolboxItem(false)]
	[DefaultProperty("Text")]
	[DefaultEvent("Click")]
	public class MenuCommand : Component
	{
		// Token: 0x14000040 RID: 64
		// (add) Token: 0x06000728 RID: 1832 RVA: 0x00023F70 File Offset: 0x00022F70
		// (remove) Token: 0x06000729 RID: 1833 RVA: 0x00023F89 File Offset: 0x00022F89
		public event EventHandler Click;

		// Token: 0x14000041 RID: 65
		// (add) Token: 0x0600072A RID: 1834 RVA: 0x00023FA2 File Offset: 0x00022FA2
		// (remove) Token: 0x0600072B RID: 1835 RVA: 0x00023FBB File Offset: 0x00022FBB
		public event EventHandler Update;

		// Token: 0x14000042 RID: 66
		// (add) Token: 0x0600072C RID: 1836 RVA: 0x00023FD4 File Offset: 0x00022FD4
		// (remove) Token: 0x0600072D RID: 1837 RVA: 0x00023FED File Offset: 0x00022FED
		public event CommandHandler PopupStart;

		// Token: 0x14000043 RID: 67
		// (add) Token: 0x0600072E RID: 1838 RVA: 0x00024006 File Offset: 0x00023006
		// (remove) Token: 0x0600072F RID: 1839 RVA: 0x0002401F File Offset: 0x0002301F
		public event CommandHandler PopupEnd;

		// Token: 0x14000044 RID: 68
		// (add) Token: 0x06000730 RID: 1840 RVA: 0x00024038 File Offset: 0x00023038
		// (remove) Token: 0x06000731 RID: 1841 RVA: 0x00024051 File Offset: 0x00023051
		public event MenuCommand.PropChangeHandler PropertyChanged;

		// Token: 0x06000732 RID: 1842 RVA: 0x0002406A File Offset: 0x0002306A
		public MenuCommand()
		{
			this.InternalConstruct("MenuItem", null, -1, Shortcut.None, null);
		}

		// Token: 0x06000733 RID: 1843 RVA: 0x00024081 File Offset: 0x00023081
		public MenuCommand(string text)
		{
			this.InternalConstruct(text, null, -1, Shortcut.None, null);
		}

		// Token: 0x06000734 RID: 1844 RVA: 0x00024094 File Offset: 0x00023094
		public MenuCommand(string text, EventHandler clickHandler)
		{
			this.InternalConstruct(text, null, -1, Shortcut.None, clickHandler);
		}

		// Token: 0x06000735 RID: 1845 RVA: 0x000240A7 File Offset: 0x000230A7
		public MenuCommand(string text, Shortcut shortcut)
		{
			this.InternalConstruct(text, null, -1, shortcut, null);
		}

		// Token: 0x06000736 RID: 1846 RVA: 0x000240BA File Offset: 0x000230BA
		public MenuCommand(string text, Shortcut shortcut, EventHandler clickHandler)
		{
			this.InternalConstruct(text, null, -1, shortcut, clickHandler);
		}

		// Token: 0x06000737 RID: 1847 RVA: 0x000240CD File Offset: 0x000230CD
		public MenuCommand(string text, ImageList imageList, int imageIndex)
		{
			this.InternalConstruct(text, imageList, imageIndex, Shortcut.None, null);
		}

		// Token: 0x06000738 RID: 1848 RVA: 0x000240E0 File Offset: 0x000230E0
		public MenuCommand(string text, ImageList imageList, int imageIndex, Shortcut shortcut)
		{
			this.InternalConstruct(text, imageList, imageIndex, shortcut, null);
		}

		// Token: 0x06000739 RID: 1849 RVA: 0x000240F4 File Offset: 0x000230F4
		public MenuCommand(string text, ImageList imageList, int imageIndex, EventHandler clickHandler)
		{
			this.InternalConstruct(text, imageList, imageIndex, Shortcut.None, clickHandler);
		}

		// Token: 0x0600073A RID: 1850 RVA: 0x00024108 File Offset: 0x00023108
		public MenuCommand(string text, ImageList imageList, int imageIndex, Shortcut shortcut, EventHandler clickHandler)
		{
			this.InternalConstruct(text, imageList, imageIndex, shortcut, clickHandler);
		}

		// Token: 0x0600073B RID: 1851 RVA: 0x00024120 File Offset: 0x00023120
		protected void InternalConstruct(string text, ImageList imageList, int imageIndex, Shortcut shortcut, EventHandler clickHandler)
		{
			this._text = text;
			this._imageList = imageList;
			this._imageIndex = imageIndex;
			this._shortcut = shortcut;
			this._description = text;
			if (clickHandler != null)
			{
				this.Click = (EventHandler)Delegate.Combine(this.Click, clickHandler);
			}
			this._enabled = true;
			this._checked = false;
			this._radioCheck = false;
			this._break = false;
			this._tag = null;
			this._visible = true;
			this._infrequent = false;
			this._image = null;
			this._menuItems = new MenuCommandCollection();
		}

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x0600073C RID: 1852 RVA: 0x000241B0 File Offset: 0x000231B0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public MenuCommandCollection MenuCommands
		{
			get
			{
				return this._menuItems;
			}
		}

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x0600073D RID: 1853 RVA: 0x000241C8 File Offset: 0x000231C8
		// (set) Token: 0x0600073E RID: 1854 RVA: 0x000241DF File Offset: 0x000231DF
		[DefaultValue("MenuItem")]
		[Localizable(true)]
		public string Text
		{
			get
			{
				return this._text;
			}
			set
			{
				if (this._text != value)
				{
					this._text = value;
					this.OnPropertyChanged(MenuCommand.Property.Text);
				}
			}
		}

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x0600073F RID: 1855 RVA: 0x00024200 File Offset: 0x00023200
		// (set) Token: 0x06000740 RID: 1856 RVA: 0x00024217 File Offset: 0x00023217
		[DefaultValue(true)]
		public bool Enabled
		{
			get
			{
				return this._enabled;
			}
			set
			{
				if (this._enabled != value)
				{
					this._enabled = value;
					this.OnPropertyChanged(MenuCommand.Property.Enabled);
				}
			}
		}

		// Token: 0x17000152 RID: 338
		// (get) Token: 0x06000741 RID: 1857 RVA: 0x00024230 File Offset: 0x00023230
		// (set) Token: 0x06000742 RID: 1858 RVA: 0x00024247 File Offset: 0x00023247
		[DefaultValue(-1)]
		public int ImageIndex
		{
			get
			{
				return this._imageIndex;
			}
			set
			{
				if (this._imageIndex != value)
				{
					this._imageIndex = value;
					this.OnPropertyChanged(MenuCommand.Property.ImageIndex);
				}
			}
		}

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x06000743 RID: 1859 RVA: 0x00024260 File Offset: 0x00023260
		// (set) Token: 0x06000744 RID: 1860 RVA: 0x00024277 File Offset: 0x00023277
		[DefaultValue(null)]
		public ImageList ImageList
		{
			get
			{
				return this._imageList;
			}
			set
			{
				if (this._imageList != value)
				{
					this._imageList = value;
					this.OnPropertyChanged(MenuCommand.Property.ImageList);
				}
			}
		}

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x06000745 RID: 1861 RVA: 0x00024290 File Offset: 0x00023290
		// (set) Token: 0x06000746 RID: 1862 RVA: 0x000242A7 File Offset: 0x000232A7
		[DefaultValue(null)]
		public Image Image
		{
			get
			{
				return this._image;
			}
			set
			{
				if (this._image != value)
				{
					this._image = value;
					this.OnPropertyChanged(MenuCommand.Property.Image);
				}
			}
		}

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x06000747 RID: 1863 RVA: 0x000242C0 File Offset: 0x000232C0
		// (set) Token: 0x06000748 RID: 1864 RVA: 0x000242D7 File Offset: 0x000232D7
		[DefaultValue(typeof(Shortcut), "None")]
		public Shortcut Shortcut
		{
			get
			{
				return this._shortcut;
			}
			set
			{
				if (this._shortcut != value)
				{
					this._shortcut = value;
					this.OnPropertyChanged(MenuCommand.Property.Shortcut);
				}
			}
		}

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x06000749 RID: 1865 RVA: 0x000242F0 File Offset: 0x000232F0
		// (set) Token: 0x0600074A RID: 1866 RVA: 0x00024307 File Offset: 0x00023307
		[DefaultValue(false)]
		public bool Checked
		{
			get
			{
				return this._checked;
			}
			set
			{
				if (this._checked != value)
				{
					this._checked = value;
					this.OnPropertyChanged(MenuCommand.Property.Checked);
				}
			}
		}

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x0600074B RID: 1867 RVA: 0x00024320 File Offset: 0x00023320
		// (set) Token: 0x0600074C RID: 1868 RVA: 0x00024337 File Offset: 0x00023337
		[DefaultValue(false)]
		public bool RadioCheck
		{
			get
			{
				return this._radioCheck;
			}
			set
			{
				if (this._radioCheck != value)
				{
					this._radioCheck = value;
					this.OnPropertyChanged(MenuCommand.Property.RadioCheck);
				}
			}
		}

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x0600074D RID: 1869 RVA: 0x00024350 File Offset: 0x00023350
		// (set) Token: 0x0600074E RID: 1870 RVA: 0x00024367 File Offset: 0x00023367
		[DefaultValue(false)]
		public bool Break
		{
			get
			{
				return this._break;
			}
			set
			{
				if (this._break != value)
				{
					this._break = value;
					this.OnPropertyChanged(MenuCommand.Property.Break);
				}
			}
		}

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x0600074F RID: 1871 RVA: 0x00024380 File Offset: 0x00023380
		// (set) Token: 0x06000750 RID: 1872 RVA: 0x00024397 File Offset: 0x00023397
		[DefaultValue(false)]
		public bool Infrequent
		{
			get
			{
				return this._infrequent;
			}
			set
			{
				if (this._infrequent != value)
				{
					this._infrequent = value;
					this.OnPropertyChanged(MenuCommand.Property.Infrequent);
				}
			}
		}

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x06000751 RID: 1873 RVA: 0x000243B4 File Offset: 0x000233B4
		// (set) Token: 0x06000752 RID: 1874 RVA: 0x000243CB File Offset: 0x000233CB
		[DefaultValue(true)]
		public bool Visible
		{
			get
			{
				return this._visible;
			}
			set
			{
				if (this._visible != value)
				{
					this._visible = value;
					this.OnPropertyChanged(MenuCommand.Property.Visible);
				}
			}
		}

		// Token: 0x1700015B RID: 347
		// (get) Token: 0x06000753 RID: 1875 RVA: 0x000243E8 File Offset: 0x000233E8
		[Browsable(false)]
		public bool IsParent
		{
			get
			{
				return this._menuItems.Count > 0;
			}
		}

		// Token: 0x1700015C RID: 348
		// (get) Token: 0x06000754 RID: 1876 RVA: 0x00024408 File Offset: 0x00023408
		// (set) Token: 0x06000755 RID: 1877 RVA: 0x0002441F File Offset: 0x0002341F
		[Localizable(true)]
		[DefaultValue("")]
		public string Description
		{
			get
			{
				return this._description;
			}
			set
			{
				this._description = value;
			}
		}

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x06000756 RID: 1878 RVA: 0x00024428 File Offset: 0x00023428
		// (set) Token: 0x06000757 RID: 1879 RVA: 0x0002443F File Offset: 0x0002343F
		[DefaultValue(null)]
		public object Tag
		{
			get
			{
				return this._tag;
			}
			set
			{
				this._tag = value;
			}
		}

		// Token: 0x06000758 RID: 1880 RVA: 0x00024448 File Offset: 0x00023448
		public virtual void OnPropertyChanged(MenuCommand.Property prop)
		{
			if (this.PropertyChanged != null)
			{
				this.PropertyChanged(this, prop);
			}
		}

		// Token: 0x06000759 RID: 1881 RVA: 0x0002445F File Offset: 0x0002345F
		public void PerformClick()
		{
			this.OnUpdate(EventArgs.Empty);
			this.OnClick(EventArgs.Empty);
		}

		// Token: 0x0600075A RID: 1882 RVA: 0x00024477 File Offset: 0x00023477
		public virtual void OnClick(EventArgs e)
		{
			if (this.Click != null)
			{
				this.Click(this, e);
			}
		}

		// Token: 0x0600075B RID: 1883 RVA: 0x0002448E File Offset: 0x0002348E
		public virtual void OnUpdate(EventArgs e)
		{
			if (this.Update != null)
			{
				this.Update(this, e);
			}
		}

		// Token: 0x0600075C RID: 1884 RVA: 0x000244A5 File Offset: 0x000234A5
		public virtual void OnPopupStart()
		{
			if (this.PopupStart != null)
			{
				this.PopupStart(this);
			}
		}

		// Token: 0x0600075D RID: 1885 RVA: 0x000244BB File Offset: 0x000234BB
		public virtual void OnPopupEnd()
		{
			if (this.PopupEnd != null)
			{
				this.PopupEnd(this);
			}
		}

		// Token: 0x040002DD RID: 733
		protected bool _visible;

		// Token: 0x040002DE RID: 734
		protected bool _break;

		// Token: 0x040002DF RID: 735
		protected string _text;

		// Token: 0x040002E0 RID: 736
		protected string _description;

		// Token: 0x040002E1 RID: 737
		protected bool _enabled;

		// Token: 0x040002E2 RID: 738
		protected bool _checked;

		// Token: 0x040002E3 RID: 739
		protected int _imageIndex;

		// Token: 0x040002E4 RID: 740
		protected bool _infrequent;

		// Token: 0x040002E5 RID: 741
		protected object _tag;

		// Token: 0x040002E6 RID: 742
		protected bool _radioCheck;

		// Token: 0x040002E7 RID: 743
		protected Shortcut _shortcut;

		// Token: 0x040002E8 RID: 744
		protected ImageList _imageList;

		// Token: 0x040002E9 RID: 745
		protected Image _image;

		// Token: 0x040002EA RID: 746
		protected MenuCommandCollection _menuItems;

		// Token: 0x02000086 RID: 134
		public enum Property
		{
			// Token: 0x040002F1 RID: 753
			Text,
			// Token: 0x040002F2 RID: 754
			Enabled,
			// Token: 0x040002F3 RID: 755
			ImageIndex,
			// Token: 0x040002F4 RID: 756
			ImageList,
			// Token: 0x040002F5 RID: 757
			Image,
			// Token: 0x040002F6 RID: 758
			Shortcut,
			// Token: 0x040002F7 RID: 759
			Checked,
			// Token: 0x040002F8 RID: 760
			RadioCheck,
			// Token: 0x040002F9 RID: 761
			Break,
			// Token: 0x040002FA RID: 762
			Infrequent,
			// Token: 0x040002FB RID: 763
			Visible,
			// Token: 0x040002FC RID: 764
			Description
		}

		// Token: 0x02000087 RID: 135
		// (Invoke) Token: 0x0600075F RID: 1887
		public delegate void PropChangeHandler(MenuCommand item, MenuCommand.Property prop);
	}
}
