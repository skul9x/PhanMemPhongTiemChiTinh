using System;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.Common;
using Janus.Windows.Common.Layouts;
using Janus.Windows.UI.Internal;

namespace Janus.Windows.UI.Dock
{
	// Token: 0x02000061 RID: 97
	public class UIMdiChildTab : IFormatStyleOwner, IJanusXmlLayoutsSupport
	{
		// Token: 0x06000FE7 RID: 4071 RVA: 0x00060A14 File Offset: 0x0005EC14
		internal UIMdiChildTab(UIMdiTabGroup tabStrip, Form frm)
		{
			this.a = new JanusCustomPropertyCollection();
			this.b = null;
			this.c = global::a.a("");
			this.a = new UIStateStyles(this);
			this.a = null;
			this.a = null;
			this.a = -1;
			this.a = global::a.a("");
			this.a = tabStrip;
			this.a(frm);
			this.a();
		}

		// Token: 0x06000FE8 RID: 4072 RVA: 0x00060A8E File Offset: 0x0005EC8E
		internal void a(UIMdiTabGroup A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06000FE9 RID: 4073 RVA: 0x00060A98 File Offset: 0x0005EC98
		internal void a(Form A_1)
		{
			this.a = A_1;
			if (this.a != null)
			{
				this.a = this.a.Bounds;
				this.a = this.a.FormBorderStyle;
				if (this.a != FormBorderStyle.None)
				{
					this.a.FormBorderStyle = FormBorderStyle.None;
				}
				this.a.Resize += this.a;
				this.a.Move += this.a;
				this.a.TextChanged += this.b;
				this.a.StartPosition = FormStartPosition.Manual;
			}
		}

		// Token: 0x170002A1 RID: 673
		// (get) Token: 0x06000FEA RID: 4074 RVA: 0x00060B3E File Offset: 0x0005ED3E
		public UIMdiTabGroup Group
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x06000FEB RID: 4075 RVA: 0x00060B46 File Offset: 0x0005ED46
		public void MoveTo(UIMdiTabGroup group)
		{
			if (this.a == group)
			{
				return;
			}
			if (this.a.PanelManager == group.PanelManager)
			{
				this.a.b().a(group, this.a);
				return;
			}
			throw new InvalidOperationException();
		}

		// Token: 0x06000FEC RID: 4076 RVA: 0x00060B84 File Offset: 0x0005ED84
		internal void a()
		{
			if (this.a != null && !this.a.b)
			{
				this.a.WindowState = FormWindowState.Normal;
				this.a.Region = null;
				Rectangle formRectangle = this.a.FormRectangle;
				if (formRectangle.Width < 0)
				{
					formRectangle.Width = 0;
				}
				if (formRectangle.Height < 0)
				{
					formRectangle.Height = 0;
				}
				if (!formRectangle.IsEmpty && formRectangle != this.a.Bounds)
				{
					this.a.Size = formRectangle.Size;
					this.a.Location = formRectangle.Location;
				}
			}
		}

		// Token: 0x06000FED RID: 4077 RVA: 0x00060C34 File Offset: 0x0005EE34
		internal void b()
		{
			this.a = null;
			if (this.a != null)
			{
				this.a.Resize -= this.a;
				this.a.Move -= this.a;
				this.a.TextChanged -= this.b;
				this.a.FormBorderStyle = this.a;
				this.a.Bounds = this.a;
				this.a = null;
			}
		}

		// Token: 0x170002A2 RID: 674
		// (get) Token: 0x06000FEE RID: 4078 RVA: 0x00060CBE File Offset: 0x0005EEBE
		public Form Form
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170002A3 RID: 675
		// (get) Token: 0x06000FEF RID: 4079 RVA: 0x00060CC6 File Offset: 0x0005EEC6
		public UIStateStyles StateStyles
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170002A4 RID: 676
		// (get) Token: 0x06000FF0 RID: 4080 RVA: 0x00060CCE File Offset: 0x0005EECE
		// (set) Token: 0x06000FF1 RID: 4081 RVA: 0x00060CD6 File Offset: 0x0005EED6
		public string ToolTipText
		{
			get
			{
				return this.c;
			}
			set
			{
				this.c = value;
			}
		}

		// Token: 0x170002A5 RID: 677
		// (get) Token: 0x06000FF2 RID: 4082 RVA: 0x00060CDF File Offset: 0x0005EEDF
		// (set) Token: 0x06000FF3 RID: 4083 RVA: 0x00060D0E File Offset: 0x0005EF0E
		public string Text
		{
			get
			{
				if (this.b != null)
				{
					return this.b;
				}
				if (this.a == null)
				{
					return global::a.a("");
				}
				return this.a.Text;
			}
			set
			{
				if (this.b != value)
				{
					this.b = value;
					if (this.a != null)
					{
						this.a.a(true);
					}
				}
			}
		}

		// Token: 0x170002A6 RID: 678
		// (get) Token: 0x06000FF4 RID: 4084 RVA: 0x00060D39 File Offset: 0x0005EF39
		// (set) Token: 0x06000FF5 RID: 4085 RVA: 0x00060D41 File Offset: 0x0005EF41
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
					if (this.a != null)
					{
						this.a.a(true);
					}
				}
			}
		}

		// Token: 0x170002A7 RID: 679
		// (get) Token: 0x06000FF6 RID: 4086 RVA: 0x00060D67 File Offset: 0x0005EF67
		// (set) Token: 0x06000FF7 RID: 4087 RVA: 0x00060D6F File Offset: 0x0005EF6F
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
					if (this.a != null)
					{
						this.a.a(true);
					}
				}
			}
		}

		// Token: 0x170002A8 RID: 680
		// (get) Token: 0x06000FF8 RID: 4088 RVA: 0x00060D95 File Offset: 0x0005EF95
		// (set) Token: 0x06000FF9 RID: 4089 RVA: 0x00060D9D File Offset: 0x0005EF9D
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
					this.a = global::a.a("");
					if (this.a != null)
					{
						this.a.a(true);
					}
				}
			}
		}

		// Token: 0x170002A9 RID: 681
		// (get) Token: 0x06000FFA RID: 4090 RVA: 0x00060DD3 File Offset: 0x0005EFD3
		// (set) Token: 0x06000FFB RID: 4091 RVA: 0x00060DDC File Offset: 0x0005EFDC
		public string ImageKey
		{
			get
			{
				return this.a;
			}
			set
			{
				if (value == null)
				{
					value = global::a.a("");
				}
				if (this.a != value)
				{
					this.a = value;
					this.a = -1;
					if (this.a != null)
					{
						this.a.a(true);
					}
				}
			}
		}

		// Token: 0x06000FFC RID: 4092 RVA: 0x00060E28 File Offset: 0x0005F028
		private void a(object A_1, EventArgs A_2)
		{
			this.a();
		}

		// Token: 0x06000FFD RID: 4093 RVA: 0x00060E30 File Offset: 0x0005F030
		private void b(object A_1, EventArgs A_2)
		{
			if (this.Form != null)
			{
				this.Text = this.Form.Text;
			}
		}

		// Token: 0x170002AA RID: 682
		// (get) Token: 0x06000FFE RID: 4094 RVA: 0x00060E4B File Offset: 0x0005F04B
		Control IFormatStyleOwner.Owner
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x06000FFF RID: 4095 RVA: 0x00060E53 File Offset: 0x0005F053
		void IFormatStyleOwner.PropertyChange()
		{
			if (this.a != null)
			{
				this.a.a(true);
			}
		}

		// Token: 0x170002AB RID: 683
		// (get) Token: 0x06001000 RID: 4096 RVA: 0x00060E69 File Offset: 0x0005F069
		public JanusCustomPropertyCollection CustomProperties
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x06001001 RID: 4097 RVA: 0x00060E74 File Offset: 0x0005F074
		internal Size a()
		{
			if (this.a != null && this.a.PanelManager != null && !this.a.PanelManager.TabbedMdiSettings.ImageSize.IsEmpty)
			{
				return this.a.PanelManager.TabbedMdiSettings.ImageSize;
			}
			if (this.a != null)
			{
				return this.a.Size;
			}
			if (this.a != null)
			{
				return this.a.Size;
			}
			if (this.a != null && this.a.PanelManager != null && this.a.PanelManager.ImageList != null)
			{
				return this.a.PanelManager.ImageList.ImageSize;
			}
			if (this.a != null && this.a.PanelManager != null && this.a.PanelManager.TabbedMdiSettings.UseFormIcons)
			{
				return SystemInformation.SmallIconSize;
			}
			return Size.Empty;
		}

		// Token: 0x06001002 RID: 4098 RVA: 0x00060F68 File Offset: 0x0005F168
		internal JNSH a()
		{
			JNSH jnsh = new JNSH();
			if (this.a != null)
			{
				jnsh.a = this.a;
			}
			else if (this.a != null)
			{
				jnsh.a = this.a;
			}
			else if (this.a != null && this.a.PanelManager != null)
			{
				jnsh.a = this.a.PanelManager.ImageList;
				jnsh.a = this.a;
				jnsh.a = this.a;
			}
			if (this.a != null && this.a.PanelManager != null && this.a.PanelManager.TabbedMdiSettings.UseFormIcons && this.a != null)
			{
				jnsh.a = this.a.Icon;
			}
			return jnsh;
		}

		// Token: 0x170002AC RID: 684
		// (get) Token: 0x06001003 RID: 4099 RVA: 0x00061030 File Offset: 0x0005F230
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170002AD RID: 685
		// (get) Token: 0x06001004 RID: 4100 RVA: 0x00061033 File Offset: 0x0005F233
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170002AE RID: 686
		// (get) Token: 0x06001005 RID: 4101 RVA: 0x00061036 File Offset: 0x0005F236
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06001006 RID: 4102 RVA: 0x0006103C File Offset: 0x0005F23C
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader reader)
		{
			this.b = (string)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒽᓎᓡᓝ"), typeof(string), null);
			this.c = (string)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒽᓘᓘᓕᒽᓒᓙᒽᓎᓡᓝ"), typeof(string), global::a.a(""));
			PropertyValue propertyValue = reader[global::a.a("ᒼᓝᓊᓝᓎᒼᓝᓢᓕᓎᓜ")];
			if (propertyValue != null)
			{
				propertyValue.DeserializeObject(this.a);
			}
			else
			{
				this.a.Reset();
			}
			propertyValue = reader[global::a.a("ᒬᓞᓜᓝᓘᓖᒹᓛᓘᓙᓎᓛᓝᓒᓎᓜ")];
			if (propertyValue != null)
			{
				propertyValue.DeserializeObject(this.a);
			}
			else
			{
				this.a.Clear();
			}
			this.a = (bool)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒲᓜᒼᓎᓕᓎᓌᓝᓎᓍ"), typeof(bool), false);
			this.a = (Icon)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒲᓌᓘᓗ"), typeof(Icon), null);
			this.a = (Image)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒲᓖᓊᓐᓎ"), typeof(Image), null);
			this.a = (int)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), typeof(int), -1);
			this.a = (string)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒲᓖᓊᓐᓎᒴᓎᓢ"), typeof(string), global::a.a(""));
		}

		// Token: 0x06001007 RID: 4103 RVA: 0x000611CC File Offset: 0x0005F3CC
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			if (this.b != null)
			{
				info.AddValue(global::a.a("ᒽᓎᓡᓝ"), this.b);
			}
			if (this.a != null)
			{
				info.AddValue(global::a.a("ᒲᓌᓘᓗ"), this.a);
			}
			if (this.a != null)
			{
				info.AddValue(global::a.a("ᒲᓖᓊᓐᓎ"), this.a);
			}
			if (this.a != -1)
			{
				info.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), this.a);
			}
			if (this.a.Length > 0)
			{
				info.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒴᓎᓢ"), this.a);
			}
			if (this.c != null && this.c.Length > 0)
			{
				info.AddValue(global::a.a("ᒽᓘᓘᓕᒽᓒᓙᒽᓎᓡᓝ"), this.c);
			}
			if (this.a.SelectedTab == this)
			{
				info.AddValue(global::a.a("ᒲᓜᒼᓎᓕᓎᓌᓝᓎᓍ"), true);
			}
			if (this.a.ShouldSerialize())
			{
				info.AddValue(global::a.a("ᒼᓝᓊᓝᓎᒼᓝᓢᓕᓎᓜ"), this.a);
			}
			if (this.a.Count > 0)
			{
				info.AddValue(global::a.a("ᒬᓞᓜᓝᓘᓖᒹᓛᓘᓙᓎᓛᓝᓒᓎᓜ"), this.a);
			}
		}

		// Token: 0x040005BA RID: 1466
		private JanusCustomPropertyCollection a;

		// Token: 0x040005BB RID: 1467
		private UIStateStyles a;

		// Token: 0x040005BC RID: 1468
		private UIMdiTabGroup a;

		// Token: 0x040005BD RID: 1469
		private Form a;

		// Token: 0x040005BE RID: 1470
		private FormBorderStyle a;

		// Token: 0x040005BF RID: 1471
		internal Rectangle a;

		// Token: 0x040005C0 RID: 1472
		private Icon a;

		// Token: 0x040005C1 RID: 1473
		private Image a;

		// Token: 0x040005C2 RID: 1474
		private int a;

		// Token: 0x040005C3 RID: 1475
		private string a;

		// Token: 0x040005C4 RID: 1476
		private string b;

		// Token: 0x040005C5 RID: 1477
		private string c;

		// Token: 0x040005C6 RID: 1478
		internal bool a;
	}
}
