using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.Common;
using Janus.Windows.Common.Layouts;
using Janus.Windows.Ribbon.Design;

namespace Janus.Windows.Ribbon
{
	// Token: 0x0200005D RID: 93
	[Designer(typeof(JNSBM))]
	public class Gallery : DropDownCommand
	{
		// Token: 0x06000953 RID: 2387 RVA: 0x0003FCC0 File Offset: 0x0003DEC0
		public Gallery()
		{
		}

		// Token: 0x06000954 RID: 2388 RVA: 0x0003FCC8 File Offset: 0x0003DEC8
		public Gallery(string key) : base(key)
		{
		}

		// Token: 0x06000955 RID: 2389 RVA: 0x0003FCD1 File Offset: 0x0003DED1
		public Gallery(string key, string text) : this(key, text, -1)
		{
		}

		// Token: 0x06000956 RID: 2390 RVA: 0x0003FCDC File Offset: 0x0003DEDC
		public Gallery(string key, string text, int imageIndex) : base(key)
		{
			base.Key = key;
			base.Text = text;
			base.ImageIndex = imageIndex;
		}

		// Token: 0x06000957 RID: 2391 RVA: 0x0003FCFC File Offset: 0x0003DEFC
		internal override void InitializeFields()
		{
			base.InitializeFields();
			this.a = new GalleryItemCollection(this);
			this.a = -1;
			this.d = -1;
			this.a = ContentAlignment.MiddleLeft;
			this.b = ContentAlignment.MiddleLeft;
			this.a = TextImageRelation.ImageBeforeText;
			this.a = new SuperTipSettings();
			this.a.ImageListProvider = this;
			this.c = -1;
			this.b = -1;
			this.e = -1;
			this.f = -1;
			this.a = CommandStyle.ImageAndText;
		}

		// Token: 0x06000958 RID: 2392 RVA: 0x0003FD7C File Offset: 0x0003DF7C
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.a != null)
			{
				for (int i = 0; i < this.a.Count; i++)
				{
					CommandBase commandBase = this.a[i];
					commandBase.a(null);
					commandBase.a = null;
					commandBase.Dispose();
				}
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000959 RID: 2393 RVA: 0x0003FDD2 File Offset: 0x0003DFD2
		private new void a()
		{
		}

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x0600095A RID: 2394 RVA: 0x0003FDD4 File Offset: 0x0003DFD4
		// (set) Token: 0x0600095B RID: 2395 RVA: 0x0003FDDC File Offset: 0x0003DFDC
		public override ISite Site
		{
			get
			{
				return base.Site;
			}
			set
			{
				base.Site = value;
				this.a();
			}
		}

		// Token: 0x170001BC RID: 444
		// (get) Token: 0x0600095C RID: 2396 RVA: 0x0003FDEB File Offset: 0x0003DFEB
		internal override CommandType CommandType
		{
			get
			{
				return CommandType.Gallery;
			}
		}

		// Token: 0x170001BD RID: 445
		// (get) Token: 0x0600095D RID: 2397 RVA: 0x0003FDEF File Offset: 0x0003DFEF
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Browsable(false)]
		public GalleryItemCollection GalleryItems
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170001BE RID: 446
		// (get) Token: 0x0600095E RID: 2398 RVA: 0x0003FDF7 File Offset: 0x0003DFF7
		// (set) Token: 0x0600095F RID: 2399 RVA: 0x0003FDFF File Offset: 0x0003DFFF
		[Description("The ImageList that contains the Images to use for the gallery items.")]
		[Localizable(true)]
		[DefaultValue(null)]
		public ImageList ImageList
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
					base.a(global::a.a("ᒲᓖᓊᓐᓎᒵᓒᓜᓝ"));
				}
			}
		}

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x06000960 RID: 2400 RVA: 0x0003FE21 File Offset: 0x0003E021
		// (set) Token: 0x06000961 RID: 2401 RVA: 0x0003FE29 File Offset: 0x0003E029
		[Description("Determines the size of the image in the items.")]
		[Localizable(true)]
		public Size ImageSize
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
					base.a(global::a.a("ᒲᓖᓊᓐᓎᒼᓒᓣᓎ"));
				}
			}
		}

		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x06000962 RID: 2402 RVA: 0x0003FE50 File Offset: 0x0003E050
		// (set) Token: 0x06000963 RID: 2403 RVA: 0x0003FE58 File Offset: 0x0003E058
		[Description("Represents the default background color for the items.")]
		public Color ItemsBackColor
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
					base.l();
				}
			}
		}

		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x06000964 RID: 2404 RVA: 0x0003FE75 File Offset: 0x0003E075
		// (set) Token: 0x06000965 RID: 2405 RVA: 0x0003FE7D File Offset: 0x0003E07D
		[Description("Represents the default style of the items in the gallery.")]
		[DefaultValue(CommandStyle.ImageAndText)]
		public CommandStyle ItemsStyle
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
					base.a(global::a.a("ᒲᓝᓎᓖᓜᒼᓝᓢᓕᓎ"));
				}
			}
		}

		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x06000966 RID: 2406 RVA: 0x0003FE9F File Offset: 0x0003E09F
		// (set) Token: 0x06000967 RID: 2407 RVA: 0x0003FEA8 File Offset: 0x0003E0A8
		[DefaultValue(null)]
		[Description("The GalleryItem object currently selected.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public GalleryItem SelectedItem
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					if (this.a != null)
					{
						this.a.a = false;
					}
					this.a = value;
					if (this.a != null)
					{
						this.a.a = true;
					}
					base.l();
					this.OnSelectedItemChanged(EventArgs.Empty);
					if (base.Ribbon != null)
					{
						base.Ribbon.a(this, this.a);
					}
				}
			}
		}

		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x06000968 RID: 2408 RVA: 0x0003FF18 File Offset: 0x0003E118
		// (set) Token: 0x06000969 RID: 2409 RVA: 0x0003FF20 File Offset: 0x0003E120
		[Description("Indicates whether the user can resize the width of the gallery's menu window")]
		[DefaultValue(false)]
		public bool AllowResizeColumns
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
					base.a(global::a.a("ᒪᓕᓕᓘᓠᒻᓎᓜᓒᓣᓎᒬᓘᓕᓞᓖᓗᓜ"));
				}
			}
		}

		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x0600096A RID: 2410 RVA: 0x0003FF42 File Offset: 0x0003E142
		// (set) Token: 0x0600096B RID: 2411 RVA: 0x0003FF4A File Offset: 0x0003E14A
		[DefaultValue(-1)]
		[Description("Represents the minimum allowed rows in the gallery's menu window.")]
		public int MinGalleryColumns
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
					base.a(global::a.a("ᒶᓒᓗᒰᓊᓕᓕᓎᓛᓢᒬᓘᓕᓞᓖᓗᓜ"));
				}
			}
		}

		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x0600096C RID: 2412 RVA: 0x0003FF6C File Offset: 0x0003E16C
		// (set) Token: 0x0600096D RID: 2413 RVA: 0x0003FF74 File Offset: 0x0003E174
		[DefaultValue(-1)]
		[Description("Represents the maximum allowed rows in the gallery's menu window.")]
		public int MaxGalleryRows
		{
			get
			{
				return this.b;
			}
			set
			{
				if (this.b != value)
				{
					this.b = value;
					base.a(global::a.a("ᒶᓊᓡᒰᓊᓕᓕᓎᓛᓢᒻᓘᓠᓜ"));
				}
			}
		}

		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x0600096E RID: 2414 RVA: 0x0003FF96 File Offset: 0x0003E196
		// (set) Token: 0x0600096F RID: 2415 RVA: 0x0003FF9E File Offset: 0x0003E19E
		[DefaultValue(-1)]
		[Description("Indicates the width of the items in the gallery")]
		public int ItemsWidth
		{
			get
			{
				return this.f;
			}
			set
			{
				if (this.f != value)
				{
					this.f = value;
					base.a(global::a.a("ᒲᓝᓎᓖᓜᓀᓒᓍᓝᓑ"));
				}
			}
		}

		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x06000970 RID: 2416 RVA: 0x0003FFC0 File Offset: 0x0003E1C0
		// (set) Token: 0x06000971 RID: 2417 RVA: 0x0003FFC8 File Offset: 0x0003E1C8
		[Description("Indicates the height of the items in the gallery")]
		[DefaultValue(-1)]
		public int ItemsHeight
		{
			get
			{
				return this.e;
			}
			set
			{
				if (this.e != value)
				{
					this.e = value;
					base.a(global::a.a("ᒲᓝᓎᓖᓜᒱᓎᓒᓐᓑᓝ"));
				}
			}
		}

		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x06000972 RID: 2418 RVA: 0x0003FFEA File Offset: 0x0003E1EA
		// (set) Token: 0x06000973 RID: 2419 RVA: 0x0003FFF2 File Offset: 0x0003E1F2
		[DefaultValue(TextImageRelation.ImageBeforeText)]
		[Description("Indicates the position of item´s text and image relative to each other.")]
		public TextImageRelation ItemsTextImageRelation
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(TextImageRelation), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.a != value)
				{
					this.a = value;
					base.a(global::a.a("ᒲᓝᓎᓖᓜᒽᓎᓡᓝᒲᓖᓊᓐᓎᒻᓎᓕᓊᓝᓒᓘᓗ"));
				}
			}
		}

		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x06000974 RID: 2420 RVA: 0x00040031 File Offset: 0x0003E231
		// (set) Token: 0x06000975 RID: 2421 RVA: 0x00040039 File Offset: 0x0003E239
		[DefaultValue(ContentAlignment.MiddleLeft)]
		[Description("Determines the alignment of the text on the items.")]
		public ContentAlignment ItemsTextAlignment
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(ContentAlignment), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.a != value)
				{
					this.a = value;
					base.a(global::a.a("ᒲᓝᓎᓖᓜᒽᓎᓡᓝᒪᓕᓒᓐᓗᓖᓎᓗᓝ"));
				}
			}
		}

		// Token: 0x170001CA RID: 458
		// (get) Token: 0x06000976 RID: 2422 RVA: 0x00040078 File Offset: 0x0003E278
		// (set) Token: 0x06000977 RID: 2423 RVA: 0x00040080 File Offset: 0x0003E280
		[Description("Determines the alignment of the image on the items.")]
		[DefaultValue(ContentAlignment.MiddleLeft)]
		public ContentAlignment ItemsImageAlignment
		{
			get
			{
				return this.b;
			}
			set
			{
				if (!Enum.IsDefined(typeof(ContentAlignment), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.b != value)
				{
					this.b = value;
					base.a(global::a.a("ᒲᓝᓎᓖᓜᒲᓖᓊᓐᓎᒪᓕᓒᓐᓗᓖᓎᓗᓝ"));
				}
			}
		}

		// Token: 0x170001CB RID: 459
		// (get) Token: 0x06000978 RID: 2424 RVA: 0x000400BF File Offset: 0x0003E2BF
		// (set) Token: 0x06000979 RID: 2425 RVA: 0x000400C7 File Offset: 0x0003E2C7
		[DefaultValue(-1)]
		[Description("Represents the maximum allowed columns in the gallery's menu window.")]
		public int MaxGalleryColumns
		{
			get
			{
				return this.c;
			}
			set
			{
				if (this.c != value)
				{
					this.c = value;
					base.a(global::a.a("ᒶᓊᓡᒰᓊᓕᓕᓎᓛᓢᒬᓘᓕᓞᓖᓗᓜ"));
				}
			}
		}

		// Token: 0x170001CC RID: 460
		// (get) Token: 0x0600097A RID: 2426 RVA: 0x000400E9 File Offset: 0x0003E2E9
		// (set) Token: 0x0600097B RID: 2427 RVA: 0x000400F1 File Offset: 0x0003E2F1
		[Description("Represents the minimum allowed rows in the gallery's menu window.")]
		[DefaultValue(-1)]
		public int MinGalleryRows
		{
			get
			{
				return this.d;
			}
			set
			{
				if (this.d != value)
				{
					this.d = value;
					base.a(global::a.a("ᒶᓒᓗᒰᓊᓕᓕᓎᓛᓢᒻᓘᓠᓜ"));
				}
			}
		}

		// Token: 0x0600097C RID: 2428 RVA: 0x00040114 File Offset: 0x0003E314
		public override object Clone()
		{
			Gallery gallery = new Gallery();
			gallery.AllowDropDownResize = base.AllowDropDownResize;
			gallery.a = this.a;
			gallery.DropDownStyle = base.DropDownStyle;
			gallery.c = this.c;
			gallery.a = base.Commands.a(gallery);
			gallery.CommandsSizeStyle = base.CommandsSizeStyle;
			gallery.Description = base.Description;
			gallery.Enabled = this.Enabled;
			gallery.a = this.a.a(gallery);
			gallery.Icon = base.Icon;
			gallery.Image = base.Image;
			gallery.ItemsImageAlignment = this.ItemsImageAlignment;
			gallery.ImageIndex = base.ImageIndex;
			gallery.ItemsHeight = this.ItemsHeight;
			gallery.ItemsWidth = this.ItemsWidth;
			gallery.Key = base.Key;
			gallery.KeyTip = base.KeyTip;
			gallery.LargeIcon = base.LargeIcon;
			gallery.LargeImage = base.LargeImage;
			gallery.LargeImageIndex = base.LargeImageIndex;
			gallery.MaxDropDownItems = base.MaxDropDownItems;
			gallery.a = this.a;
			gallery.MaxGalleryRows = this.b;
			gallery.d = this.d;
			gallery.Shortcut = base.Shortcut;
			gallery.SizeStyle = this.SizeStyle;
			gallery.Style = base.Style;
			gallery.AllowAddToQuickAccessBar = base.AllowAddToQuickAccessBar;
			if (this.a != null)
			{
				gallery.a = this.a.Clone();
				gallery.a.ImageListProvider = gallery;
			}
			gallery.Tag = base.Tag;
			gallery.Text = base.Text;
			gallery.ItemsTextAlignment = this.ItemsTextAlignment;
			gallery.ItemsTextImageRelation = this.ItemsTextImageRelation;
			gallery.Visible = base.Visible;
			return gallery;
		}

		// Token: 0x0600097D RID: 2429 RVA: 0x000402E8 File Offset: 0x0003E4E8
		internal override void Serialize(JanusLayoutWriter writer)
		{
			base.Serialize(writer);
			if (this.a)
			{
				writer.AddValue(global::a.a("ᒪᓕᓕᓘᓠᒻᓎᓜᓒᓣᓎᒬᓘᓕᓞᓖᓗᓜ"), this.a);
			}
			if (this.a.Count > 0)
			{
				writer.AddValue(global::a.a("ᒰᓊᓕᓕᓎᓛᓢᒲᓝᓎᓖᓜ"), this.a);
			}
			if (!this.a.IsEmpty)
			{
				writer.AddValue(global::a.a("ᒲᓝᓎᓖᓜᒫᓊᓌᓔᒬᓘᓕᓘᓛ"), this.a);
			}
			if (this.a != CommandStyle.ImageAndText)
			{
				writer.AddValue(global::a.a("ᒲᓝᓎᓖᓜᒼᓝᓢᓕᓎ"), this.a);
			}
			if (this.e != -1)
			{
				writer.AddValue(global::a.a("ᒲᓝᓎᓖᓜᒱᓎᓒᓐᓑᓝ"), this.e);
			}
			if (this.b != ContentAlignment.MiddleLeft)
			{
				writer.AddValue(global::a.a("ᒲᓝᓎᓖᓜᒲᓖᓊᓐᓎᒪᓕᓒᓐᓗᓖᓎᓗᓝ"), this.b);
			}
			if (this.a != ContentAlignment.MiddleLeft)
			{
				writer.AddValue(global::a.a("ᒲᓝᓎᓖᓜᒽᓎᓡᓝᒪᓕᓒᓐᓗᓖᓎᓗᓝ"), this.a);
			}
			if (this.a != TextImageRelation.ImageBeforeText)
			{
				writer.AddValue(global::a.a("ᒲᓝᓎᓖᓜᒽᓎᓡᓝᒲᓖᓊᓐᓎᒻᓎᓕᓊᓝᓒᓘᓗ"), this.a);
			}
			if (this.f != -1)
			{
				writer.AddValue(global::a.a("ᒲᓝᓎᓖᓜᓀᓒᓍᓝᓑ"), this.f);
			}
			if (this.c != -1)
			{
				writer.AddValue(global::a.a("ᒶᓊᓡᒰᓊᓕᓕᓎᓛᓢᒬᓘᓕᓞᓖᓗᓜ"), this.c);
			}
			if (this.b != -1)
			{
				writer.AddValue(global::a.a("ᒶᓊᓡᒰᓊᓕᓕᓎᓛᓢᒻᓘᓠᓜ"), this.b);
			}
			if (this.a != -1)
			{
				writer.AddValue(global::a.a("ᒶᓒᓗᒰᓊᓕᓕᓎᓛᓢᒬᓘᓕᓞᓖᓗᓜ"), this.a);
			}
			if (this.d != -1)
			{
				writer.AddValue(global::a.a("ᒶᓒᓗᒰᓊᓕᓕᓎᓛᓢᒻᓘᓠᓜ"), this.d);
			}
		}

		// Token: 0x0600097E RID: 2430 RVA: 0x000404D8 File Offset: 0x0003E6D8
		internal override void Deserialize(JanusLayoutReader reader)
		{
			base.Deserialize(reader);
			this.a = (bool)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒪᓕᓕᓘᓠᒻᓎᓜᓒᓣᓎᒬᓘᓕᓞᓖᓗᓜ"), typeof(bool), false);
			this.e = (int)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒲᓝᓎᓖᓜᒱᓎᓒᓐᓑᓝ"), typeof(int), -1);
			this.b = (ContentAlignment)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒲᓝᓎᓖᓜᒲᓖᓊᓐᓎᒪᓕᓒᓐᓗᓖᓎᓗᓝ"), typeof(ContentAlignment), ContentAlignment.MiddleLeft);
			this.a = (ContentAlignment)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒲᓝᓎᓖᓜᒽᓎᓡᓝᒪᓕᓒᓐᓗᓖᓎᓗᓝ"), typeof(ContentAlignment), ContentAlignment.MiddleLeft);
			this.a = (TextImageRelation)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒲᓝᓎᓖᓜᒽᓎᓡᓝᒲᓖᓊᓐᓎᒻᓎᓕᓊᓝᓒᓘᓗ"), typeof(TextImageRelation), TextImageRelation.ImageBeforeText);
			this.f = (int)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒲᓝᓎᓖᓜᓀᓒᓍᓝᓑ"), typeof(int), -1);
			this.c = (int)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒶᓊᓡᒰᓊᓕᓕᓎᓛᓢᒬᓘᓕᓞᓖᓗᓜ"), typeof(int), -1);
			this.b = (int)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒶᓊᓡᒰᓊᓕᓕᓎᓛᓢᒻᓘᓠᓜ"), typeof(int), -1);
			this.a = (int)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒶᓒᓗᒰᓊᓕᓕᓎᓛᓢᒬᓘᓕᓞᓖᓗᓜ"), typeof(int), -1);
			this.d = (int)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒶᓒᓗᒰᓊᓕᓕᓎᓛᓢᒻᓘᓠᓜ"), typeof(int), -1);
			this.a = (CommandStyle)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒲᓝᓎᓖᓜᒼᓝᓢᓕᓎ"), typeof(CommandStyle), CommandStyle.ImageAndText);
			this.a = (Color)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒲᓝᓎᓖᓜᒫᓊᓌᓔᒬᓘᓕᓘᓛ"), typeof(Color), Color.Empty);
			this.a(reader);
		}

		// Token: 0x0600097F RID: 2431 RVA: 0x000406FD File Offset: 0x0003E8FD
		internal override void CommandDisposed(CommandBase cmd)
		{
			base.CommandDisposed(cmd);
			if (cmd is GalleryItem && this.a.Contains(cmd as GalleryItem))
			{
				this.GalleryItems.Remove(cmd as GalleryItem);
			}
		}

		// Token: 0x06000980 RID: 2432 RVA: 0x00040734 File Offset: 0x0003E934
		private new void a(JanusLayoutReader A_1)
		{
			PropertyValue propertyValue = A_1[global::a.a("ᒰᓊᓕᓕᓎᓛᓢᒲᓝᓎᓖᓜ")];
			if (propertyValue != null)
			{
				propertyValue.DeserializeObject(this.a);
			}
			else
			{
				for (int i = 0; i < this.a.Count; i++)
				{
					this.a[i].Dispose();
					i--;
				}
			}
			foreach (object obj in this.a)
			{
				GalleryItem galleryItem = (GalleryItem)obj;
				if (galleryItem.a())
				{
					this.SelectedItem = galleryItem;
					return;
				}
			}
			this.SelectedItem = null;
		}

		// Token: 0x06000981 RID: 2433 RVA: 0x000407F0 File Offset: 0x0003E9F0
		internal new int b()
		{
			if (this.a <= 0)
			{
				return 1;
			}
			return this.a;
		}

		// Token: 0x06000982 RID: 2434 RVA: 0x00040803 File Offset: 0x0003EA03
		internal new int c()
		{
			if (this.d <= 0)
			{
				return 1;
			}
			return this.d;
		}

		// Token: 0x14000033 RID: 51
		// (add) Token: 0x06000983 RID: 2435 RVA: 0x00040816 File Offset: 0x0003EA16
		// (remove) Token: 0x06000984 RID: 2436 RVA: 0x00040829 File Offset: 0x0003EA29
		[Description("Event fired when the SelectedItem property has changed.")]
		public event EventHandler SelectedItemChanged
		{
			add
			{
				base.Events.AddHandler(Gallery.a, value);
			}
			remove
			{
				base.Events.RemoveHandler(Gallery.a, value);
			}
		}

		// Token: 0x06000985 RID: 2437 RVA: 0x0004083C File Offset: 0x0003EA3C
		protected virtual void OnSelectedItemChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[Gallery.a] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x04000566 RID: 1382
		private new GalleryItemCollection a;

		// Token: 0x04000567 RID: 1383
		private new int a;

		// Token: 0x04000568 RID: 1384
		private new int b;

		// Token: 0x04000569 RID: 1385
		private new ContentAlignment a;

		// Token: 0x0400056A RID: 1386
		private new ContentAlignment b;

		// Token: 0x0400056B RID: 1387
		private new TextImageRelation a;

		// Token: 0x0400056C RID: 1388
		private new int c;

		// Token: 0x0400056D RID: 1389
		private new int d;

		// Token: 0x0400056E RID: 1390
		private int e;

		// Token: 0x0400056F RID: 1391
		private new int f;

		// Token: 0x04000570 RID: 1392
		private new bool a;

		// Token: 0x04000571 RID: 1393
		private new ImageList a;

		// Token: 0x04000572 RID: 1394
		private new Size a;

		// Token: 0x04000573 RID: 1395
		private new Color a;

		// Token: 0x04000574 RID: 1396
		private new CommandStyle a;

		// Token: 0x04000575 RID: 1397
		private new GalleryItem a;

		// Token: 0x04000576 RID: 1398
		private new static readonly object a = new object();
	}
}
