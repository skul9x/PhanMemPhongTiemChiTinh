using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Crownwood.Magic.Controls
{
	// Token: 0x02000040 RID: 64
	[ToolboxItem(false)]
	[DefaultProperty("Title")]
	[DefaultEvent("PropertyChanged")]
	public class TabPage : Panel
	{
		// Token: 0x1400001D RID: 29
		// (add) Token: 0x06000361 RID: 865 RVA: 0x000104E7 File Offset: 0x0000F4E7
		// (remove) Token: 0x06000362 RID: 866 RVA: 0x00010500 File Offset: 0x0000F500
		public event TabPage.PropChangeHandler PropertyChanged;

		// Token: 0x06000363 RID: 867 RVA: 0x00010519 File Offset: 0x0000F519
		public TabPage()
		{
			this.InternalConstruct("Page", null, null, -1, null);
		}

		// Token: 0x06000364 RID: 868 RVA: 0x00010530 File Offset: 0x0000F530
		public TabPage(string title)
		{
			this.InternalConstruct(title, null, null, -1, null);
		}

		// Token: 0x06000365 RID: 869 RVA: 0x00010543 File Offset: 0x0000F543
		public TabPage(string title, Control control)
		{
			this.InternalConstruct(title, control, null, -1, null);
		}

		// Token: 0x06000366 RID: 870 RVA: 0x00010556 File Offset: 0x0000F556
		public TabPage(string title, Control control, int imageIndex)
		{
			this.InternalConstruct(title, control, null, imageIndex, null);
		}

		// Token: 0x06000367 RID: 871 RVA: 0x00010569 File Offset: 0x0000F569
		public TabPage(string title, Control control, ImageList imageList, int imageIndex)
		{
			this.InternalConstruct(title, control, imageList, imageIndex, null);
		}

		// Token: 0x06000368 RID: 872 RVA: 0x0001057D File Offset: 0x0000F57D
		public TabPage(string title, Control control, Icon icon)
		{
			this.InternalConstruct(title, control, null, -1, icon);
		}

		// Token: 0x06000369 RID: 873 RVA: 0x00010590 File Offset: 0x0000F590
		protected void InternalConstruct(string title, Control control, ImageList imageList, int imageIndex, Icon icon)
		{
			this._title = title;
			this._control = control;
			this._imageIndex = imageIndex;
			this._imageList = imageList;
			this._icon = icon;
			this._selected = false;
			this._startFocus = null;
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x0600036A RID: 874 RVA: 0x000105C8 File Offset: 0x0000F5C8
		// (set) Token: 0x0600036B RID: 875 RVA: 0x000105E0 File Offset: 0x0000F5E0
		[DefaultValue("Page")]
		[Localizable(true)]
		public string Title
		{
			get
			{
				return this._title;
			}
			set
			{
				if (this._title != value)
				{
					string title = this._title;
					this._title = value;
					this.OnPropertyChanged(TabPage.Property.Title, title);
				}
			}
		}

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x0600036C RID: 876 RVA: 0x00010614 File Offset: 0x0000F614
		// (set) Token: 0x0600036D RID: 877 RVA: 0x0001062C File Offset: 0x0000F62C
		[DefaultValue(null)]
		public Control Control
		{
			get
			{
				return this._control;
			}
			set
			{
				if (this._control != value)
				{
					Control control = this._control;
					this._control = value;
					this.OnPropertyChanged(TabPage.Property.Control, control);
				}
			}
		}

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x0600036E RID: 878 RVA: 0x00010658 File Offset: 0x0000F658
		// (set) Token: 0x0600036F RID: 879 RVA: 0x00010670 File Offset: 0x0000F670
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
					int imageIndex = this._imageIndex;
					this._imageIndex = value;
					this.OnPropertyChanged(TabPage.Property.ImageIndex, imageIndex);
				}
			}
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x06000370 RID: 880 RVA: 0x000106A4 File Offset: 0x0000F6A4
		// (set) Token: 0x06000371 RID: 881 RVA: 0x000106BC File Offset: 0x0000F6BC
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
					ImageList imageList = this._imageList;
					this._imageList = value;
					this.OnPropertyChanged(TabPage.Property.ImageList, imageList);
				}
			}
		}

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x06000372 RID: 882 RVA: 0x000106E8 File Offset: 0x0000F6E8
		// (set) Token: 0x06000373 RID: 883 RVA: 0x00010700 File Offset: 0x0000F700
		[DefaultValue(null)]
		public Icon Icon
		{
			get
			{
				return this._icon;
			}
			set
			{
				if (this._icon != value)
				{
					Icon icon = this._icon;
					this._icon = value;
					this.OnPropertyChanged(TabPage.Property.Icon, icon);
				}
			}
		}

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x06000374 RID: 884 RVA: 0x0001072C File Offset: 0x0000F72C
		// (set) Token: 0x06000375 RID: 885 RVA: 0x00010744 File Offset: 0x0000F744
		[DefaultValue(true)]
		public bool Selected
		{
			get
			{
				return this._selected;
			}
			set
			{
				if (this._selected != value)
				{
					bool selected = this._selected;
					this._selected = value;
					this.OnPropertyChanged(TabPage.Property.Selected, selected);
				}
			}
		}

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x06000376 RID: 886 RVA: 0x00010778 File Offset: 0x0000F778
		// (set) Token: 0x06000377 RID: 887 RVA: 0x0001078F File Offset: 0x0000F78F
		[DefaultValue(null)]
		public Control StartFocus
		{
			get
			{
				return this._startFocus;
			}
			set
			{
				this._startFocus = value;
			}
		}

		// Token: 0x06000378 RID: 888 RVA: 0x00010798 File Offset: 0x0000F798
		public virtual void OnPropertyChanged(TabPage.Property prop, object oldValue)
		{
			if (this.PropertyChanged != null)
			{
				this.PropertyChanged(this, prop, oldValue);
			}
		}

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x06000379 RID: 889 RVA: 0x000107B0 File Offset: 0x0000F7B0
		// (set) Token: 0x0600037A RID: 890 RVA: 0x000107C7 File Offset: 0x0000F7C7
		internal bool Shown
		{
			get
			{
				return this._shown;
			}
			set
			{
				this._shown = value;
			}
		}

		// Token: 0x04000135 RID: 309
		protected string _title;

		// Token: 0x04000136 RID: 310
		protected Control _control;

		// Token: 0x04000137 RID: 311
		protected int _imageIndex;

		// Token: 0x04000138 RID: 312
		protected ImageList _imageList;

		// Token: 0x04000139 RID: 313
		protected Icon _icon;

		// Token: 0x0400013A RID: 314
		protected bool _selected;

		// Token: 0x0400013B RID: 315
		protected Control _startFocus;

		// Token: 0x0400013C RID: 316
		protected bool _shown;

		// Token: 0x02000041 RID: 65
		public enum Property
		{
			// Token: 0x0400013E RID: 318
			Title,
			// Token: 0x0400013F RID: 319
			Control,
			// Token: 0x04000140 RID: 320
			ImageIndex,
			// Token: 0x04000141 RID: 321
			ImageList,
			// Token: 0x04000142 RID: 322
			Icon,
			// Token: 0x04000143 RID: 323
			Selected
		}

		// Token: 0x02000042 RID: 66
		// (Invoke) Token: 0x0600037C RID: 892
		public delegate void PropChangeHandler(TabPage page, TabPage.Property prop, object oldValue);
	}
}
