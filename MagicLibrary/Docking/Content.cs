using System;
using System.Drawing;
using System.Windows.Forms;
using System.Xml;
using Crownwood.Magic.Common;

namespace Crownwood.Magic.Docking
{
	// Token: 0x0200004B RID: 75
	public class Content
	{
		// Token: 0x1400002C RID: 44
		// (add) Token: 0x0600046E RID: 1134 RVA: 0x000152F1 File Offset: 0x000142F1
		// (remove) Token: 0x0600046F RID: 1135 RVA: 0x0001530A File Offset: 0x0001430A
		public event Content.PropChangeHandler PropertyChanging;

		// Token: 0x1400002D RID: 45
		// (add) Token: 0x06000470 RID: 1136 RVA: 0x00015323 File Offset: 0x00014323
		// (remove) Token: 0x06000471 RID: 1137 RVA: 0x0001533C File Offset: 0x0001433C
		public event Content.PropChangeHandler PropertyChanged;

		// Token: 0x06000472 RID: 1138 RVA: 0x00015358 File Offset: 0x00014358
		public Content(XmlTextReader xmlIn, int formatVersion)
		{
			this._control = null;
			this._title = "";
			this._fullTitle = "";
			this._imageList = null;
			this._imageIndex = -1;
			this._manager = null;
			this._parentWindowContent = null;
			this._displaySize = new Size(Content._defaultDisplaySize, Content._defaultDisplaySize);
			this._autoHideSize = new Size(Content._defaultAutoHideSize, Content._defaultAutoHideSize);
			this._floatingSize = new Size(Content._defaultFloatingSize, Content._defaultFloatingSize);
			this._displayLocation = new Point(Content._defaultLocation, Content._defaultLocation);
			this._order = Content._counter++;
			this._visible = false;
			this._defaultRestore = null;
			this._autoHideRestore = null;
			this._floatingRestore = null;
			this._dockingRestore = null;
			this._autoHidePanel = null;
			this._docked = true;
			this._captionBar = true;
			this._closeButton = true;
			this._hideButton = true;
			this._autoHidden = false;
			this.LoadFromXml(xmlIn, formatVersion);
		}

		// Token: 0x06000473 RID: 1139 RVA: 0x00015460 File Offset: 0x00014460
		public Content(DockingManager manager)
		{
			this.InternalConstruct(manager, null, "", null, -1);
		}

		// Token: 0x06000474 RID: 1140 RVA: 0x00015477 File Offset: 0x00014477
		public Content(DockingManager manager, Control control)
		{
			this.InternalConstruct(manager, control, "", null, -1);
		}

		// Token: 0x06000475 RID: 1141 RVA: 0x0001548E File Offset: 0x0001448E
		public Content(DockingManager manager, Control control, string title)
		{
			this.InternalConstruct(manager, control, title, null, -1);
		}

		// Token: 0x06000476 RID: 1142 RVA: 0x000154A1 File Offset: 0x000144A1
		public Content(DockingManager manager, Control control, string title, ImageList imageList, int imageIndex)
		{
			this.InternalConstruct(manager, control, title, imageList, imageIndex);
		}

		// Token: 0x06000477 RID: 1143 RVA: 0x000154B8 File Offset: 0x000144B8
		protected void InternalConstruct(DockingManager manager, Control control, string title, ImageList imageList, int imageIndex)
		{
			if (manager == null)
			{
				throw new ArgumentNullException("DockingManager");
			}
			this._control = control;
			this._title = title;
			this._imageList = imageList;
			this._imageIndex = imageIndex;
			this._manager = manager;
			this._parentWindowContent = null;
			this._order = Content._counter++;
			this._visible = false;
			this._displaySize = new Size(Content._defaultDisplaySize, Content._defaultDisplaySize);
			this._autoHideSize = new Size(Content._defaultAutoHideSize, Content._defaultAutoHideSize);
			this._floatingSize = new Size(Content._defaultFloatingSize, Content._defaultFloatingSize);
			this._displayLocation = new Point(Content._defaultLocation, Content._defaultLocation);
			this._defaultRestore = new RestoreContentState(State.DockLeft, this);
			this._floatingRestore = new RestoreContentState(State.Floating, this);
			this._autoHideRestore = new RestoreAutoHideState(State.DockLeft, this);
			this._dockingRestore = this._defaultRestore;
			this._autoHidePanel = null;
			this._docked = true;
			this._captionBar = true;
			this._closeButton = true;
			this._hideButton = true;
			this._autoHidden = false;
			this._fullTitle = title;
		}

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x06000478 RID: 1144 RVA: 0x000155D4 File Offset: 0x000145D4
		// (set) Token: 0x06000479 RID: 1145 RVA: 0x000155EB File Offset: 0x000145EB
		public DockingManager DockingManager
		{
			get
			{
				return this._manager;
			}
			set
			{
				this._manager = value;
			}
		}

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x0600047A RID: 1146 RVA: 0x000155F4 File Offset: 0x000145F4
		// (set) Token: 0x0600047B RID: 1147 RVA: 0x0001560B File Offset: 0x0001460B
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
					this.OnPropertyChanging(Content.Property.Control);
					this._control = value;
					this.OnPropertyChanged(Content.Property.Control);
				}
			}
		}

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x0600047C RID: 1148 RVA: 0x0001562C File Offset: 0x0001462C
		// (set) Token: 0x0600047D RID: 1149 RVA: 0x00015643 File Offset: 0x00014643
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
					this.OnPropertyChanging(Content.Property.Title);
					this._title = value;
					this.OnPropertyChanged(Content.Property.Title);
				}
			}
		}

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x0600047E RID: 1150 RVA: 0x00015668 File Offset: 0x00014668
		// (set) Token: 0x0600047F RID: 1151 RVA: 0x0001567F File Offset: 0x0001467F
		public string FullTitle
		{
			get
			{
				return this._fullTitle;
			}
			set
			{
				if (this._fullTitle != value)
				{
					this.OnPropertyChanging(Content.Property.FullTitle);
					this._fullTitle = value;
					this.OnPropertyChanged(Content.Property.FullTitle);
				}
			}
		}

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x06000480 RID: 1152 RVA: 0x000156A4 File Offset: 0x000146A4
		// (set) Token: 0x06000481 RID: 1153 RVA: 0x000156BB File Offset: 0x000146BB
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
					this.OnPropertyChanging(Content.Property.ImageList);
					this._imageList = value;
					this.OnPropertyChanged(Content.Property.ImageList);
				}
			}
		}

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x06000482 RID: 1154 RVA: 0x000156DC File Offset: 0x000146DC
		// (set) Token: 0x06000483 RID: 1155 RVA: 0x000156F3 File Offset: 0x000146F3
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
					this.OnPropertyChanging(Content.Property.ImageIndex);
					this._imageIndex = value;
					this.OnPropertyChanged(Content.Property.ImageIndex);
				}
			}
		}

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x06000484 RID: 1156 RVA: 0x00015714 File Offset: 0x00014714
		// (set) Token: 0x06000485 RID: 1157 RVA: 0x0001572B File Offset: 0x0001472B
		public bool CaptionBar
		{
			get
			{
				return this._captionBar;
			}
			set
			{
				if (this._captionBar != value)
				{
					this.OnPropertyChanging(Content.Property.CaptionBar);
					this._captionBar = value;
					this.OnPropertyChanged(Content.Property.CaptionBar);
				}
			}
		}

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x06000486 RID: 1158 RVA: 0x0001574C File Offset: 0x0001474C
		// (set) Token: 0x06000487 RID: 1159 RVA: 0x00015763 File Offset: 0x00014763
		public bool CloseButton
		{
			get
			{
				return this._closeButton;
			}
			set
			{
				if (this._closeButton != value)
				{
					this.OnPropertyChanging(Content.Property.CloseButton);
					this._closeButton = value;
					this.OnPropertyChanged(Content.Property.CloseButton);
				}
			}
		}

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x06000488 RID: 1160 RVA: 0x00015784 File Offset: 0x00014784
		// (set) Token: 0x06000489 RID: 1161 RVA: 0x0001579B File Offset: 0x0001479B
		public bool HideButton
		{
			get
			{
				return this._hideButton;
			}
			set
			{
				if (this._hideButton != value)
				{
					this.OnPropertyChanging(Content.Property.HideButton);
					this._hideButton = value;
					this.OnPropertyChanged(Content.Property.HideButton);
				}
			}
		}

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x0600048A RID: 1162 RVA: 0x000157BC File Offset: 0x000147BC
		// (set) Token: 0x0600048B RID: 1163 RVA: 0x000157D3 File Offset: 0x000147D3
		public Size DisplaySize
		{
			get
			{
				return this._displaySize;
			}
			set
			{
				if (this._displaySize != value)
				{
					this.OnPropertyChanging(Content.Property.DisplaySize);
					this._displaySize = value;
					this.OnPropertyChanged(Content.Property.DisplaySize);
				}
			}
		}

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x0600048C RID: 1164 RVA: 0x000157F8 File Offset: 0x000147F8
		// (set) Token: 0x0600048D RID: 1165 RVA: 0x0001580F File Offset: 0x0001480F
		public Size AutoHideSize
		{
			get
			{
				return this._autoHideSize;
			}
			set
			{
				if (this._autoHideSize != value)
				{
					this.OnPropertyChanging(Content.Property.AutoHideSize);
					this._autoHideSize = value;
					this.OnPropertyChanged(Content.Property.AutoHideSize);
				}
			}
		}

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x0600048E RID: 1166 RVA: 0x00015838 File Offset: 0x00014838
		// (set) Token: 0x0600048F RID: 1167 RVA: 0x0001584F File Offset: 0x0001484F
		public Size FloatingSize
		{
			get
			{
				return this._floatingSize;
			}
			set
			{
				if (this._floatingSize != value)
				{
					this.OnPropertyChanging(Content.Property.FloatingSize);
					this._floatingSize = value;
					this.OnPropertyChanged(Content.Property.FloatingSize);
				}
			}
		}

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x06000490 RID: 1168 RVA: 0x00015878 File Offset: 0x00014878
		// (set) Token: 0x06000491 RID: 1169 RVA: 0x0001588F File Offset: 0x0001488F
		public Point DisplayLocation
		{
			get
			{
				return this._displayLocation;
			}
			set
			{
				if (this._displayLocation != value)
				{
					this.OnPropertyChanging(Content.Property.DisplayLocation);
					this._displayLocation = value;
					this.OnPropertyChanged(Content.Property.DisplayLocation);
				}
			}
		}

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x06000492 RID: 1170 RVA: 0x000158B8 File Offset: 0x000148B8
		public int Order
		{
			get
			{
				return this._order;
			}
		}

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x06000493 RID: 1171 RVA: 0x000158D0 File Offset: 0x000148D0
		public bool Visible
		{
			get
			{
				return this._visible;
			}
		}

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x06000494 RID: 1172 RVA: 0x000158E8 File Offset: 0x000148E8
		// (set) Token: 0x06000495 RID: 1173 RVA: 0x000158FF File Offset: 0x000148FF
		public Restore DefaultRestore
		{
			get
			{
				return this._defaultRestore;
			}
			set
			{
				this._defaultRestore = value;
			}
		}

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x06000496 RID: 1174 RVA: 0x00015908 File Offset: 0x00014908
		// (set) Token: 0x06000497 RID: 1175 RVA: 0x0001591F File Offset: 0x0001491F
		public Restore AutoHideRestore
		{
			get
			{
				return this._autoHideRestore;
			}
			set
			{
				this._autoHideRestore = value;
			}
		}

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x06000498 RID: 1176 RVA: 0x00015928 File Offset: 0x00014928
		// (set) Token: 0x06000499 RID: 1177 RVA: 0x0001593F File Offset: 0x0001493F
		public Restore DockingRestore
		{
			get
			{
				return this._dockingRestore;
			}
			set
			{
				this._dockingRestore = value;
			}
		}

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x0600049A RID: 1178 RVA: 0x00015948 File Offset: 0x00014948
		// (set) Token: 0x0600049B RID: 1179 RVA: 0x0001595F File Offset: 0x0001495F
		public Restore FloatingRestore
		{
			get
			{
				return this._floatingRestore;
			}
			set
			{
				this._floatingRestore = value;
			}
		}

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x0600049C RID: 1180 RVA: 0x00015968 File Offset: 0x00014968
		// (set) Token: 0x0600049D RID: 1181 RVA: 0x0001597F File Offset: 0x0001497F
		public bool Docked
		{
			get
			{
				return this._docked;
			}
			set
			{
				this._docked = value;
			}
		}

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x0600049E RID: 1182 RVA: 0x00015988 File Offset: 0x00014988
		// (set) Token: 0x0600049F RID: 1183 RVA: 0x0001599F File Offset: 0x0001499F
		public WindowContent ParentWindowContent
		{
			get
			{
				return this._parentWindowContent;
			}
			set
			{
				if (this._parentWindowContent != value)
				{
					this._parentWindowContent = value;
					this.UpdateVisibility();
				}
			}
		}

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x060004A0 RID: 1184 RVA: 0x000159B8 File Offset: 0x000149B8
		// (set) Token: 0x060004A1 RID: 1185 RVA: 0x000159CF File Offset: 0x000149CF
		public AutoHidePanel AutoHidePanel
		{
			get
			{
				return this._autoHidePanel;
			}
			set
			{
				if (this._autoHidePanel != value)
				{
					this._autoHidePanel = value;
					this.UpdateVisibility();
				}
			}
		}

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x060004A2 RID: 1186 RVA: 0x000159E8 File Offset: 0x000149E8
		// (set) Token: 0x060004A3 RID: 1187 RVA: 0x000159FF File Offset: 0x000149FF
		internal bool AutoHidden
		{
			get
			{
				return this._autoHidden;
			}
			set
			{
				if (this._autoHidden != value)
				{
					this._autoHidden = value;
					this.UpdateVisibility();
				}
			}
		}

		// Token: 0x060004A4 RID: 1188 RVA: 0x00015A17 File Offset: 0x00014A17
		public void UpdateVisibility()
		{
			this._visible = (this._parentWindowContent != null || (this._autoHidden && this._autoHidePanel != null));
		}

		// Token: 0x060004A5 RID: 1189 RVA: 0x00015A41 File Offset: 0x00014A41
		public virtual void OnPropertyChanging(Content.Property prop)
		{
			if (this.PropertyChanging != null)
			{
				this.PropertyChanging(this, prop);
			}
		}

		// Token: 0x060004A6 RID: 1190 RVA: 0x00015A58 File Offset: 0x00014A58
		public virtual void OnPropertyChanged(Content.Property prop)
		{
			if (this.PropertyChanged != null)
			{
				this.PropertyChanged(this, prop);
			}
		}

		// Token: 0x060004A7 RID: 1191 RVA: 0x00015A6F File Offset: 0x00014A6F
		public void BringToFront()
		{
			if (!this._visible)
			{
				this._manager.ShowContent(this);
			}
			if (this._autoHidden)
			{
				this._manager.BringAutoHideIntoView(this);
			}
			else
			{
				this._parentWindowContent.BringContentToFront(this);
			}
		}

		// Token: 0x060004A8 RID: 1192 RVA: 0x00015AA8 File Offset: 0x00014AA8
		public Restore RecordRestore()
		{
			if (this._parentWindowContent != null)
			{
				if (this._autoHidden)
				{
					return this.RecordAutoHideRestore();
				}
				Form form = this._parentWindowContent.ParentZone.FindForm();
				if (form != null)
				{
					if (form is FloatingForm)
					{
						return this.RecordFloatingRestore();
					}
					return this.RecordDockingRestore();
				}
			}
			return null;
		}

		// Token: 0x060004A9 RID: 1193 RVA: 0x00015B04 File Offset: 0x00014B04
		public Restore RecordAutoHideRestore()
		{
			this._autoHideRestore = null;
			if (this._parentWindowContent != null && this._autoHidden)
			{
				AutoHidePanel autoHidePanel = this._parentWindowContent.DockingManager.AutoHidePanelForContent(this);
				this._autoHideRestore = autoHidePanel.RestoreObjectForContent(this);
			}
			return this._autoHideRestore;
		}

		// Token: 0x060004AA RID: 1194 RVA: 0x00015B54 File Offset: 0x00014B54
		public Restore RecordDockingRestore()
		{
			this._dockingRestore = null;
			if (this._parentWindowContent != null)
			{
				this._dockingRestore = this._parentWindowContent.RecordRestore(this);
			}
			if (this._dockingRestore == null)
			{
				this._dockingRestore = this._defaultRestore;
			}
			return this._dockingRestore;
		}

		// Token: 0x060004AB RID: 1195 RVA: 0x00015BA0 File Offset: 0x00014BA0
		public Restore RecordFloatingRestore()
		{
			this._floatingRestore = null;
			if (this._parentWindowContent != null)
			{
				this._floatingRestore = this._parentWindowContent.RecordRestore(this);
			}
			if (this._floatingRestore == null)
			{
				this._floatingRestore = this._defaultRestore;
			}
			return this._floatingRestore;
		}

		// Token: 0x060004AC RID: 1196 RVA: 0x00015BEC File Offset: 0x00014BEC
		internal void ContentBecomesFloating()
		{
			this._docked = false;
			if (this._parentWindowContent != null)
			{
				switch (this._parentWindowContent.State)
				{
				case State.DockTop:
				case State.DockBottom:
				case State.DockLeft:
				case State.DockRight:
					this.RecordDockingRestore();
					break;
				}
			}
		}

		// Token: 0x060004AD RID: 1197 RVA: 0x00015C3C File Offset: 0x00014C3C
		internal void ContentLeavesFloating()
		{
			this._docked = true;
			if (this._parentWindowContent != null)
			{
				switch (this._parentWindowContent.State)
				{
				case State.DockTop:
				case State.DockBottom:
				case State.DockLeft:
				case State.DockRight:
					return;
				}
				this.RecordFloatingRestore();
			}
		}

		// Token: 0x060004AE RID: 1198 RVA: 0x00015C8C File Offset: 0x00014C8C
		internal void ReconnectRestore()
		{
			this._defaultRestore.Reconnect(this._manager);
			this._autoHideRestore.Reconnect(this._manager);
			this._dockingRestore.Reconnect(this._manager);
			this._floatingRestore.Reconnect(this._manager);
		}

		// Token: 0x060004AF RID: 1199 RVA: 0x00015CE0 File Offset: 0x00014CE0
		internal void SaveToXml(XmlTextWriter xmlOut)
		{
			xmlOut.WriteStartElement("Content");
			xmlOut.WriteAttributeString("Name", this._title);
			xmlOut.WriteAttributeString("Visible", this._visible.ToString());
			xmlOut.WriteAttributeString("Docked", this._docked.ToString());
			xmlOut.WriteAttributeString("AutoHidden", this._autoHidden.ToString());
			xmlOut.WriteAttributeString("CaptionBar", this._captionBar.ToString());
			xmlOut.WriteAttributeString("CloseButton", this._closeButton.ToString());
			xmlOut.WriteAttributeString("DisplaySize", ConversionHelper.SizeToString(this._displaySize));
			xmlOut.WriteAttributeString("DisplayLocation", ConversionHelper.PointToString(this._displayLocation));
			xmlOut.WriteAttributeString("AutoHideSize", ConversionHelper.SizeToString(this._autoHideSize));
			xmlOut.WriteAttributeString("FloatingSize", ConversionHelper.SizeToString(this._floatingSize));
			xmlOut.WriteAttributeString("FullTitle", this._fullTitle);
			xmlOut.WriteStartElement("DefaultRestore");
			this._defaultRestore.SaveToXml(xmlOut);
			xmlOut.WriteEndElement();
			xmlOut.WriteStartElement("AutoHideRestore");
			this._autoHideRestore.SaveToXml(xmlOut);
			xmlOut.WriteEndElement();
			xmlOut.WriteStartElement("DockingRestore");
			this._dockingRestore.SaveToXml(xmlOut);
			xmlOut.WriteEndElement();
			xmlOut.WriteStartElement("FloatingRestore");
			this._floatingRestore.SaveToXml(xmlOut);
			xmlOut.WriteEndElement();
			xmlOut.WriteEndElement();
		}

		// Token: 0x060004B0 RID: 1200 RVA: 0x00015E5C File Offset: 0x00014E5C
		internal void LoadFromXml(XmlTextReader xmlIn, int formatVersion)
		{
			string attribute = xmlIn.GetAttribute(0);
			string attribute2 = xmlIn.GetAttribute(1);
			string attribute3 = xmlIn.GetAttribute(2);
			string attribute4 = xmlIn.GetAttribute(3);
			string attribute5 = xmlIn.GetAttribute(4);
			string attribute6 = xmlIn.GetAttribute(5);
			string attribute7 = xmlIn.GetAttribute(6);
			string attribute8 = xmlIn.GetAttribute(7);
			string attribute9 = xmlIn.GetAttribute(8);
			string attribute10 = xmlIn.GetAttribute(9);
			string fullTitle = attribute;
			if (formatVersion >= 5)
			{
				fullTitle = xmlIn.GetAttribute(10);
			}
			this._title = attribute;
			this._visible = Convert.ToBoolean(attribute2);
			this._docked = Convert.ToBoolean(attribute3);
			this._autoHidden = Convert.ToBoolean(attribute4);
			this._captionBar = Convert.ToBoolean(attribute5);
			this._closeButton = Convert.ToBoolean(attribute6);
			this._displaySize = ConversionHelper.StringToSize(attribute7);
			this._displayLocation = ConversionHelper.StringToPoint(attribute8);
			this._autoHideSize = ConversionHelper.StringToSize(attribute9);
			this._floatingSize = ConversionHelper.StringToSize(attribute10);
			this._fullTitle = fullTitle;
			this._defaultRestore = Restore.CreateFromXml(xmlIn, true, formatVersion);
			this._autoHideRestore = Restore.CreateFromXml(xmlIn, true, formatVersion);
			this._dockingRestore = Restore.CreateFromXml(xmlIn, true, formatVersion);
			this._floatingRestore = Restore.CreateFromXml(xmlIn, true, formatVersion);
			if (!xmlIn.Read())
			{
				throw new ArgumentException("Could not read in next expected node");
			}
			if (xmlIn.NodeType != XmlNodeType.EndElement)
			{
				throw new ArgumentException("EndElement expected but not found");
			}
		}

		// Token: 0x0400019B RID: 411
		protected static int _defaultDisplaySize = 150;

		// Token: 0x0400019C RID: 412
		protected static int _defaultAutoHideSize = 150;

		// Token: 0x0400019D RID: 413
		protected static int _defaultFloatingSize = 150;

		// Token: 0x0400019E RID: 414
		protected static int _defaultLocation = 150;

		// Token: 0x0400019F RID: 415
		protected static int _counter = 0;

		// Token: 0x040001A0 RID: 416
		protected Control _control;

		// Token: 0x040001A1 RID: 417
		protected string _title;

		// Token: 0x040001A2 RID: 418
		protected string _fullTitle;

		// Token: 0x040001A3 RID: 419
		protected ImageList _imageList;

		// Token: 0x040001A4 RID: 420
		protected int _imageIndex;

		// Token: 0x040001A5 RID: 421
		protected Size _displaySize;

		// Token: 0x040001A6 RID: 422
		protected Size _autoHideSize;

		// Token: 0x040001A7 RID: 423
		protected Size _floatingSize;

		// Token: 0x040001A8 RID: 424
		protected Point _displayLocation;

		// Token: 0x040001A9 RID: 425
		protected int _order;

		// Token: 0x040001AA RID: 426
		protected DockingManager _manager;

		// Token: 0x040001AB RID: 427
		protected bool _docked;

		// Token: 0x040001AC RID: 428
		protected bool _autoHidden;

		// Token: 0x040001AD RID: 429
		protected bool _visible;

		// Token: 0x040001AE RID: 430
		protected bool _captionBar;

		// Token: 0x040001AF RID: 431
		protected bool _closeButton;

		// Token: 0x040001B0 RID: 432
		protected bool _hideButton;

		// Token: 0x040001B1 RID: 433
		protected AutoHidePanel _autoHidePanel;

		// Token: 0x040001B2 RID: 434
		protected WindowContent _parentWindowContent;

		// Token: 0x040001B3 RID: 435
		protected Restore _defaultRestore;

		// Token: 0x040001B4 RID: 436
		protected Restore _autoHideRestore;

		// Token: 0x040001B5 RID: 437
		protected Restore _dockingRestore;

		// Token: 0x040001B6 RID: 438
		protected Restore _floatingRestore;

		// Token: 0x0200004C RID: 76
		public enum Property
		{
			// Token: 0x040001BA RID: 442
			Control,
			// Token: 0x040001BB RID: 443
			Title,
			// Token: 0x040001BC RID: 444
			FullTitle,
			// Token: 0x040001BD RID: 445
			ImageList,
			// Token: 0x040001BE RID: 446
			ImageIndex,
			// Token: 0x040001BF RID: 447
			CaptionBar,
			// Token: 0x040001C0 RID: 448
			CloseButton,
			// Token: 0x040001C1 RID: 449
			HideButton,
			// Token: 0x040001C2 RID: 450
			DisplaySize,
			// Token: 0x040001C3 RID: 451
			AutoHideSize,
			// Token: 0x040001C4 RID: 452
			FloatingSize,
			// Token: 0x040001C5 RID: 453
			DisplayLocation
		}

		// Token: 0x0200004D RID: 77
		// (Invoke) Token: 0x060004B3 RID: 1203
		public delegate void PropChangeHandler(Content obj, Content.Property prop);
	}
}
