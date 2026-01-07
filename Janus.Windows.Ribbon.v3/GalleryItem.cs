using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Windows.Forms;
using Janus.Windows.Common;
using Janus.Windows.Common.Design;
using Janus.Windows.Common.Layouts;
using Janus.Windows.Ribbon.Design;

namespace Janus.Windows.Ribbon
{
	// Token: 0x02000075 RID: 117
	public class GalleryItem : CommandBase, JNSA, JNSP, JNSB
	{
		// Token: 0x06000AE3 RID: 2787 RVA: 0x0004AC60 File Offset: 0x00048E60
		public GalleryItem()
		{
		}

		// Token: 0x06000AE4 RID: 2788 RVA: 0x0004AC68 File Offset: 0x00048E68
		public GalleryItem(string key) : base(key)
		{
		}

		// Token: 0x06000AE5 RID: 2789 RVA: 0x0004AC71 File Offset: 0x00048E71
		public GalleryItem(string key, string text) : this(key, text, null)
		{
		}

		// Token: 0x06000AE6 RID: 2790 RVA: 0x0004AC7C File Offset: 0x00048E7C
		public GalleryItem(string key, GalleryItemType itemType) : base(key)
		{
			this.a = itemType;
		}

		// Token: 0x06000AE7 RID: 2791 RVA: 0x0004AC8C File Offset: 0x00048E8C
		public GalleryItem(string key, string text, Image image) : base(key)
		{
			base.Key = key;
			this.Text = text;
			this.a = image;
		}

		// Token: 0x06000AE8 RID: 2792 RVA: 0x0004ACAC File Offset: 0x00048EAC
		internal override void InitializeFields()
		{
			base.InitializeFields();
			this.a = global::a.a("");
			this.b = global::a.a("");
			this.a = new SuperTipSettings();
			this.a.ImageListProvider = this;
			this.a = CommandStyle.Default;
			this.a = GalleryItemType.Item;
			this.a = new RibbonForegroundStyle(this);
			this.b = new RibbonForegroundStyle(this);
			this.a = Color.Empty;
			this.a = -1;
		}

		// Token: 0x170001FB RID: 507
		// (get) Token: 0x06000AE9 RID: 2793 RVA: 0x0004AD2E File Offset: 0x00048F2E
		bool JNSA.HasKeyTip
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170001FC RID: 508
		// (get) Token: 0x06000AEA RID: 2794 RVA: 0x0004AD31 File Offset: 0x00048F31
		string JNSA.KeyTip
		{
			get
			{
				return global::a.a("");
			}
		}

		// Token: 0x06000AEB RID: 2795 RVA: 0x0004AD3D File Offset: 0x00048F3D
		void JNSB.Invalidate()
		{
			base.l();
		}

		// Token: 0x170001FD RID: 509
		// (get) Token: 0x06000AEC RID: 2796 RVA: 0x0004AD45 File Offset: 0x00048F45
		[Browsable(false)]
		public Gallery Gallery
		{
			get
			{
				if (base.j() != null)
				{
					return base.j() as Gallery;
				}
				return null;
			}
		}

		// Token: 0x170001FE RID: 510
		// (get) Token: 0x06000AED RID: 2797 RVA: 0x0004AD5C File Offset: 0x00048F5C
		// (set) Token: 0x06000AEE RID: 2798 RVA: 0x0004AD64 File Offset: 0x00048F64
		[Description("Represents the background color for the item.")]
		public Color BackColor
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

		// Token: 0x170001FF RID: 511
		// (get) Token: 0x06000AEF RID: 2799 RVA: 0x0004AD81 File Offset: 0x00048F81
		// (set) Token: 0x06000AF0 RID: 2800 RVA: 0x0004AD89 File Offset: 0x00048F89
		[Description("Specifies whether the item is represented as a button item or a separator.")]
		[DefaultValue(GalleryItemType.Item)]
		public GalleryItemType ItemType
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
					base.a(global::a.a("ᒲᓝᓎᓖᒽᓢᓙᓎ"));
				}
			}
		}

		// Token: 0x17000200 RID: 512
		// (get) Token: 0x06000AF1 RID: 2801 RVA: 0x0004ADAB File Offset: 0x00048FAB
		[Description("Represents the object that holds the the color and FontStyle used to draw the item´s description.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public RibbonForegroundStyle DescriptionForegroundStyle
		{
			get
			{
				return this.b;
			}
		}

		// Token: 0x17000201 RID: 513
		// (get) Token: 0x06000AF2 RID: 2802 RVA: 0x0004ADB3 File Offset: 0x00048FB3
		[Description("Represents the object that holds the the color and FontStyle used to draw the item´s text.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public RibbonForegroundStyle ForegroundStyle
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000202 RID: 514
		// (get) Token: 0x06000AF3 RID: 2803 RVA: 0x0004ADBB File Offset: 0x00048FBB
		// (set) Token: 0x06000AF4 RID: 2804 RVA: 0x0004ADC3 File Offset: 0x00048FC3
		[DefaultValue("")]
		[Description("Represents the text displayed on the item.")]
		[Localizable(true)]
		public string Text
		{
			get
			{
				return this.a;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException(global::a.a("ᒿᓊᓕᓞᓎᒉᓌᓊᓗᓗᓘᓝᒉᓋᓎᒉᓗᓞᓕᓕ"));
				}
				if (this.a != value)
				{
					this.a = value;
					base.a(global::a.a("ᒽᓎᓡᓝ"));
				}
			}
		}

		// Token: 0x17000203 RID: 515
		// (get) Token: 0x06000AF5 RID: 2805 RVA: 0x0004ADFD File Offset: 0x00048FFD
		// (set) Token: 0x06000AF6 RID: 2806 RVA: 0x0004AE05 File Offset: 0x00049005
		[Localizable(true)]
		[DefaultValue("")]
		[Description("Represents a string that can be used to display an additional description for the item.")]
		public string Description
		{
			get
			{
				return this.b;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException(global::a.a("ᒿᓊᓕᓞᓎᒉᓌᓊᓗᓗᓘᓝᒉᓋᓎᒉᓗᓞᓕᓕ"));
				}
				if (this.b != value)
				{
					this.b = value;
					base.a(global::a.a("ᒭᓎᓜᓌᓛᓒᓙᓝᓒᓘᓗ"));
				}
			}
		}

		// Token: 0x17000204 RID: 516
		// (get) Token: 0x06000AF7 RID: 2807 RVA: 0x0004AE3F File Offset: 0x0004903F
		// (set) Token: 0x06000AF8 RID: 2808 RVA: 0x0004AE47 File Offset: 0x00049047
		[Description("Reppresents the image displayed on the gallery item.")]
		[Localizable(true)]
		[DefaultValue(null)]
		[Editor(typeof(ImageEditor), typeof(UITypeEditor))]
		public Image Image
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
					base.a(global::a.a("ᒲᓖᓊᓐᓎ"));
				}
			}
		}

		// Token: 0x17000205 RID: 517
		// (get) Token: 0x06000AF9 RID: 2809 RVA: 0x0004AE69 File Offset: 0x00049069
		// (set) Token: 0x06000AFA RID: 2810 RVA: 0x0004AE71 File Offset: 0x00049071
		[Localizable(true)]
		[Description("Represents the Icon displayed on the item.")]
		[DefaultValue(null)]
		public Icon Icon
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
					base.a(global::a.a("ᒲᓌᓘᓗ"));
				}
			}
		}

		// Token: 0x17000206 RID: 518
		// (get) Token: 0x06000AFB RID: 2811 RVA: 0x0004AE93 File Offset: 0x00049093
		// (set) Token: 0x06000AFC RID: 2812 RVA: 0x0004AE9B File Offset: 0x0004909B
		[Description("Represents the image list index value of the image displayed on the item.")]
		[Localizable(true)]
		[DefaultValue(-1)]
		[Editor(typeof(ImageIndexEditor), typeof(UITypeEditor))]
		[TypeConverter(typeof(Janus.Windows.Ribbon.Design.ImageIndexConverter))]
		public int ImageIndex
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
					base.a(global::a.a("ᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"));
				}
			}
		}

		// Token: 0x17000207 RID: 519
		// (get) Token: 0x06000AFD RID: 2813 RVA: 0x0004AEBD File Offset: 0x000490BD
		// (set) Token: 0x06000AFE RID: 2814 RVA: 0x0004AEC5 File Offset: 0x000490C5
		[TypeConverter(typeof(Janus.Windows.Ribbon.Design.ImageKeyConverter))]
		[DefaultValue(null)]
		[Description("Represents the key accessor for the image in the ImageList displayed on the item.")]
		[Editor(typeof(ImageKeyEditor), typeof(UITypeEditor))]
		[Localizable(true)]
		public string ImageKey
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
					base.a(global::a.a("ᒲᓖᓊᓐᓎᒴᓎᓢ"));
				}
			}
		}

		// Token: 0x17000208 RID: 520
		// (get) Token: 0x06000AFF RID: 2815 RVA: 0x0004AEEC File Offset: 0x000490EC
		[Editor(typeof(SuperTipSettingsEditor), typeof(UITypeEditor))]
		[Description("Represents the settings used to customize the supertip of the command.")]
		[TypeConverter(typeof(SuperTipSettingsConverter))]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public SuperTipSettings SuperTipSettings
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000209 RID: 521
		// (get) Token: 0x06000B00 RID: 2816 RVA: 0x0004AEF4 File Offset: 0x000490F4
		// (set) Token: 0x06000B01 RID: 2817 RVA: 0x0004AEFC File Offset: 0x000490FC
		[Description("Specifies how the item will be drawn.")]
		[DefaultValue(CommandStyle.Default)]
		public CommandStyle Style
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
					base.a(global::a.a("ᒼᓝᓢᓕᓎ"));
				}
			}
		}

		// Token: 0x1700020A RID: 522
		// (get) Token: 0x06000B02 RID: 2818 RVA: 0x0004AF1E File Offset: 0x0004911E
		// (set) Token: 0x06000B03 RID: 2819 RVA: 0x0004AF3D File Offset: 0x0004913D
		[DefaultValue(false)]
		[Description("Indicates whether the item is pressed or not pressed. ")]
		public bool Checked
		{
			get
			{
				if (this.Gallery != null)
				{
					return this.Gallery.SelectedItem == this;
				}
				return this.a;
			}
			set
			{
				if (this.Checked != value)
				{
					if (this.Gallery != null)
					{
						if (value)
						{
							this.Gallery.SelectedItem = this;
						}
						else
						{
							this.Gallery.SelectedItem = null;
						}
					}
					else
					{
						this.a = value;
					}
					base.l();
				}
			}
		}

		// Token: 0x06000B04 RID: 2820 RVA: 0x0004AF7C File Offset: 0x0004917C
		internal new bool a()
		{
			return this.b;
		}

		// Token: 0x06000B05 RID: 2821 RVA: 0x0004AF84 File Offset: 0x00049184
		internal new CommandStyle b()
		{
			if (this.a != CommandStyle.Default)
			{
				return this.a;
			}
			if (this.Gallery != null && this.Gallery.ItemsStyle != CommandStyle.Default)
			{
				return this.Gallery.ItemsStyle;
			}
			return CommandStyle.ImageAndText;
		}

		// Token: 0x1700020B RID: 523
		// (get) Token: 0x06000B06 RID: 2822 RVA: 0x0004AFB7 File Offset: 0x000491B7
		internal override CommandType CommandType
		{
			get
			{
				return CommandType.GalleryItem;
			}
		}

		// Token: 0x06000B07 RID: 2823 RVA: 0x0004AFBC File Offset: 0x000491BC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeBackColor()
		{
			return !this.BackColor.IsEmpty;
		}

		// Token: 0x06000B08 RID: 2824 RVA: 0x0004AFDA File Offset: 0x000491DA
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetBackColor()
		{
			this.BackColor = Color.Empty;
		}

		// Token: 0x06000B09 RID: 2825 RVA: 0x0004AFE8 File Offset: 0x000491E8
		public override object Clone()
		{
			GalleryItem galleryItem = new GalleryItem();
			galleryItem.b = this.b;
			galleryItem.Enabled = this.Enabled;
			galleryItem.Image = this.a;
			galleryItem.ItemType = this.a;
			galleryItem.Key = base.Key;
			galleryItem.Style = this.a;
			galleryItem.a = this.a;
			if (this.a != null)
			{
				galleryItem.a = this.a.Clone();
				galleryItem.a.ImageListProvider = galleryItem;
			}
			galleryItem.Tag = base.Tag;
			galleryItem.a = this.a;
			galleryItem.Visible = base.Visible;
			galleryItem.a = this.a.a(galleryItem);
			galleryItem.b = this.b.a(galleryItem);
			galleryItem.AllowAddToQuickAccessBar = base.AllowAddToQuickAccessBar;
			return galleryItem;
		}

		// Token: 0x06000B0A RID: 2826 RVA: 0x0004B0CC File Offset: 0x000492CC
		internal override void Serialize(JanusLayoutWriter writer)
		{
			base.Serialize(writer);
			if (!this.a.IsEmpty)
			{
				writer.AddValue(global::a.a("ᒫᓊᓌᓔᒬᓘᓕᓘᓛ"), this.a);
			}
			if (this.a != -1)
			{
				writer.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), this.a);
			}
			if (this.c != null)
			{
				writer.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒴᓎᓢ"), this.c);
			}
			if (this.Gallery != null && this.Gallery.SelectedItem == this)
			{
				writer.AddValue(global::a.a("ᒼᓎᓕᓎᓌᓝᓎᓍ"), true);
			}
			if (this.b.Length > 0)
			{
				writer.AddValue(global::a.a("ᒭᓎᓜᓌᓛᓒᓙᓝᓒᓘᓗ"), this.b);
			}
			if (this.b.a())
			{
				writer.AddValue(global::a.a("ᒭᓎᓜᓌᓛᓒᓙᓝᓒᓘᓗᒯᓘᓛᓎᓐᓛᓘᓞᓗᓍᒼᓝᓢᓕᓎ"), this.b);
			}
			if (this.a.a())
			{
				writer.AddValue(global::a.a("ᒯᓘᓛᓎᓐᓛᓘᓞᓗᓍᒼᓝᓢᓕᓎ"), this.a);
			}
			if (this.a != null)
			{
				writer.AddValue(global::a.a("ᒲᓌᓘᓗ"), this.a);
			}
			if (this.a != null)
			{
				writer.AddValue(global::a.a("ᒲᓖᓊᓐᓎ"), this.a);
			}
			if (this.Checked)
			{
				writer.AddValue(global::a.a("ᒬᓑᓎᓌᓔᓎᓍ"), this.Checked);
			}
			if (this.a != GalleryItemType.Item)
			{
				writer.AddValue(global::a.a("ᒲᓝᓎᓖᒽᓢᓙᓎ"), this.a);
			}
			if (this.a != CommandStyle.Default)
			{
				writer.AddValue(global::a.a("ᒼᓝᓢᓕᓎ"), this.a);
			}
			if (this.a != null && !this.a.IsEmpty)
			{
				writer.AddValue(global::a.a("ᒼᓞᓙᓙᓎᓛᒽᓒᓙᒼᓎᓝᓝᓒᓗᓐᓜ"), this.a);
			}
			if (this.a.Length > 0)
			{
				writer.AddValue(global::a.a("ᒽᓎᓡᓝ"), this.a);
			}
		}

		// Token: 0x06000B0B RID: 2827 RVA: 0x0004B2D8 File Offset: 0x000494D8
		internal override void Deserialize(JanusLayoutReader reader)
		{
			base.Deserialize(reader);
			this.b = (string)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒭᓎᓜᓌᓛᓒᓙᓝᓒᓘᓗ"), typeof(string), global::a.a(""));
			PropertyValue propertyValue = reader[global::a.a("ᒭᓎᓜᓌᓛᓒᓙᓝᓒᓘᓗᒯᓘᓛᓎᓐᓛᓘᓞᓗᓍᒼᓝᓢᓕᓎ")];
			if (propertyValue != null)
			{
				propertyValue.DeserializeObject(this.b);
			}
			else
			{
				this.b.c();
			}
			propertyValue = reader[global::a.a("ᒯᓘᓛᓎᓐᓛᓘᓞᓗᓍᒼᓝᓢᓕᓎ")];
			if (propertyValue != null)
			{
				propertyValue.DeserializeObject(this.a);
			}
			else
			{
				this.a.c();
			}
			propertyValue = reader[global::a.a("ᒼᓞᓙᓎᓛᒽᓒᓙᒼᓎᓝᓝᓒᓗᓐᓜ")];
			if (propertyValue != null)
			{
				propertyValue.DeserializeObject(this.SuperTipSettings);
			}
			else
			{
				this.a = new SuperTipSettings();
				this.a.ImageListProvider = this;
			}
			this.a = (Icon)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒲᓌᓘᓗ"), typeof(Icon), null);
			this.a = (Image)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒲᓖᓊᓐᓎ"), typeof(Image), null);
			this.Checked = (bool)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒬᓑᓎᓌᓔᓎᓍ"), typeof(bool), false);
			this.a = (GalleryItemType)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒲᓝᓎᓖᒽᓢᓙᓎ"), typeof(GalleryItemType), GalleryItemType.Item);
			this.a = (CommandStyle)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒼᓝᓢᓕᓎ"), typeof(CommandStyle), CommandStyle.Default);
			this.a = (string)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒽᓎᓡᓝ"), typeof(string), global::a.a(""));
			this.a = (Color)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒫᓊᓌᓔᒬᓘᓕᓘᓛ"), typeof(Color), Color.Empty);
			this.a = (int)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), typeof(int), -1);
			this.c = (string)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒲᓖᓊᓐᓎᒴᓎᓢ"), typeof(string), null);
			this.b = (bool)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒼᓎᓕᓎᓌᓝᓎᓍ"), typeof(bool), false);
		}

		// Token: 0x06000B0C RID: 2828 RVA: 0x0004B555 File Offset: 0x00049755
		public override void InvokeOnClick()
		{
			this.Checked = true;
			base.InvokeOnClick();
		}

		// Token: 0x06000B0D RID: 2829 RVA: 0x0004B564 File Offset: 0x00049764
		void JNSP.InvokeMouseEnter()
		{
			if (this.IsEnabled)
			{
				this.OnMouseEnter(EventArgs.Empty);
			}
		}

		// Token: 0x06000B0E RID: 2830 RVA: 0x0004B579 File Offset: 0x00049779
		void JNSP.InvokeMouseLeave()
		{
			if (this.IsEnabled)
			{
				this.OnMouseLeave(EventArgs.Empty);
			}
		}

		// Token: 0x06000B0F RID: 2831 RVA: 0x0004B58E File Offset: 0x0004978E
		void JNSP.InvokeMouseMove(MouseEventArgs e)
		{
			if (this.IsEnabled)
			{
				this.OnMouseMove(e);
			}
		}

		// Token: 0x06000B10 RID: 2832 RVA: 0x0004B59F File Offset: 0x0004979F
		void JNSP.InvokeMouseDown(MouseEventArgs e)
		{
			if (this.IsEnabled)
			{
				this.OnMouseDown(e);
			}
		}

		// Token: 0x06000B11 RID: 2833 RVA: 0x0004B5B0 File Offset: 0x000497B0
		void JNSP.InvokeMouseUp(MouseEventArgs e)
		{
			if (this.IsEnabled)
			{
				this.OnMouseUp(e);
			}
		}

		// Token: 0x14000034 RID: 52
		// (add) Token: 0x06000B12 RID: 2834 RVA: 0x0004B5C1 File Offset: 0x000497C1
		// (remove) Token: 0x06000B13 RID: 2835 RVA: 0x0004B5D4 File Offset: 0x000497D4
		[Description("Occurs when the mouse pointer enters the item.")]
		public event EventHandler MouseEnter
		{
			add
			{
				base.Events.AddHandler(GalleryItem.a, value);
			}
			remove
			{
				base.Events.RemoveHandler(GalleryItem.a, value);
			}
		}

		// Token: 0x06000B14 RID: 2836 RVA: 0x0004B5E8 File Offset: 0x000497E8
		protected virtual void OnMouseEnter(EventArgs e)
		{
			EventHandler eventHandler = base.Events[GalleryItem.a] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x14000035 RID: 53
		// (add) Token: 0x06000B15 RID: 2837 RVA: 0x0004B616 File Offset: 0x00049816
		// (remove) Token: 0x06000B16 RID: 2838 RVA: 0x0004B629 File Offset: 0x00049829
		[Description("Occurs when the mouse pointer leaves the item.")]
		public event EventHandler MouseLeave
		{
			add
			{
				base.Events.AddHandler(GalleryItem.b, value);
			}
			remove
			{
				base.Events.RemoveHandler(GalleryItem.b, value);
			}
		}

		// Token: 0x06000B17 RID: 2839 RVA: 0x0004B63C File Offset: 0x0004983C
		protected virtual void OnMouseLeave(EventArgs e)
		{
			EventHandler eventHandler = base.Events[GalleryItem.b] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x14000036 RID: 54
		// (add) Token: 0x06000B18 RID: 2840 RVA: 0x0004B66A File Offset: 0x0004986A
		// (remove) Token: 0x06000B19 RID: 2841 RVA: 0x0004B67D File Offset: 0x0004987D
		[Description("Occurs when the mouse pointer is moved over the item.")]
		public event MouseEventHandler MouseMove
		{
			add
			{
				base.Events.AddHandler(GalleryItem.c, value);
			}
			remove
			{
				base.Events.RemoveHandler(GalleryItem.c, value);
			}
		}

		// Token: 0x06000B1A RID: 2842 RVA: 0x0004B690 File Offset: 0x00049890
		protected virtual void OnMouseMove(MouseEventArgs e)
		{
			MouseEventHandler mouseEventHandler = base.Events[GalleryItem.c] as MouseEventHandler;
			if (mouseEventHandler != null)
			{
				mouseEventHandler(this, e);
			}
		}

		// Token: 0x14000037 RID: 55
		// (add) Token: 0x06000B1B RID: 2843 RVA: 0x0004B6BE File Offset: 0x000498BE
		// (remove) Token: 0x06000B1C RID: 2844 RVA: 0x0004B6D1 File Offset: 0x000498D1
		[DefaultValue("Occurs when the mouse pointer is over the item and the left button is pressed.")]
		public event MouseEventHandler MouseDown
		{
			add
			{
				base.Events.AddHandler(GalleryItem.d, value);
			}
			remove
			{
				base.Events.RemoveHandler(GalleryItem.d, value);
			}
		}

		// Token: 0x06000B1D RID: 2845 RVA: 0x0004B6E4 File Offset: 0x000498E4
		protected virtual void OnMouseDown(MouseEventArgs e)
		{
			MouseEventHandler mouseEventHandler = base.Events[GalleryItem.d] as MouseEventHandler;
			if (mouseEventHandler != null)
			{
				mouseEventHandler(this, e);
			}
		}

		// Token: 0x14000038 RID: 56
		// (add) Token: 0x06000B1E RID: 2846 RVA: 0x0004B712 File Offset: 0x00049912
		// (remove) Token: 0x06000B1F RID: 2847 RVA: 0x0004B725 File Offset: 0x00049925
		[Description("Occurs when the mouse pointer is over the item and the left mouse button is released.")]
		public event MouseEventHandler MouseUp
		{
			add
			{
				base.Events.AddHandler(GalleryItem.e, value);
			}
			remove
			{
				base.Events.RemoveHandler(GalleryItem.e, value);
			}
		}

		// Token: 0x06000B20 RID: 2848 RVA: 0x0004B738 File Offset: 0x00049938
		protected virtual void OnMouseUp(MouseEventArgs e)
		{
			MouseEventHandler mouseEventHandler = base.Events[GalleryItem.e] as MouseEventHandler;
			if (mouseEventHandler != null)
			{
				mouseEventHandler(this, e);
			}
		}

		// Token: 0x040005F6 RID: 1526
		private new string a;

		// Token: 0x040005F7 RID: 1527
		private new string b;

		// Token: 0x040005F8 RID: 1528
		private new SuperTipSettings a;

		// Token: 0x040005F9 RID: 1529
		private new Image a;

		// Token: 0x040005FA RID: 1530
		private new CommandStyle a;

		// Token: 0x040005FB RID: 1531
		private new GalleryItemType a;

		// Token: 0x040005FC RID: 1532
		private new Icon a;

		// Token: 0x040005FD RID: 1533
		internal new bool a;

		// Token: 0x040005FE RID: 1534
		private new RibbonForegroundStyle a;

		// Token: 0x040005FF RID: 1535
		private new RibbonForegroundStyle b;

		// Token: 0x04000600 RID: 1536
		private new Color a;

		// Token: 0x04000601 RID: 1537
		private new int a;

		// Token: 0x04000602 RID: 1538
		private string c;

		// Token: 0x04000603 RID: 1539
		private new bool b;

		// Token: 0x04000604 RID: 1540
		private new static readonly object a = new object();

		// Token: 0x04000605 RID: 1541
		private new static readonly object b = new object();

		// Token: 0x04000606 RID: 1542
		private static readonly object c = new object();

		// Token: 0x04000607 RID: 1543
		private static readonly object d = new object();

		// Token: 0x04000608 RID: 1544
		private static readonly object e = new object();
	}
}
