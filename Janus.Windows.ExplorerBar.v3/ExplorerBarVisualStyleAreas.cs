using System;
using System.ComponentModel;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.ExplorerBar
{
	// Token: 0x0200000D RID: 13
	[Localizable(true)]
	[TypeConverter("System.ComponentModel.ExpandableObjectConverter")]
	public class ExplorerBarVisualStyleAreas : IJanusXmlLayoutsSupport
	{
		// Token: 0x1700007C RID: 124
		// (get) Token: 0x06000280 RID: 640 RVA: 0x000122D9 File Offset: 0x000104D9
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return global::a.a("");
			}
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x06000281 RID: 641 RVA: 0x000122E5 File Offset: 0x000104E5
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x06000282 RID: 642 RVA: 0x000122E8 File Offset: 0x000104E8
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06000283 RID: 643 RVA: 0x000122EC File Offset: 0x000104EC
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			this.a = (VisualStyle)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒫᓊᓌᓔᓐᓛᓘᓞᓗᓍᒼᓝᓢᓕᓎ"), typeof(VisualStyle), VisualStyle.Default);
			this.b = (VisualStyle)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒫᓘᓛᓍᓎᓛᒼᓝᓢᓕᓎ"), typeof(VisualStyle), VisualStyle.Default);
			this.e = (VisualStyle)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒰᓛᓘᓞᓙᒱᓎᓊᓍᓎᓛᒼᓝᓢᓕᓎ"), typeof(VisualStyle), VisualStyle.Default);
			this.f = (VisualStyle)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒲᓝᓎᓖᓜᒼᓝᓢᓕᓎ"), typeof(VisualStyle), VisualStyle.Default);
		}

		// Token: 0x06000284 RID: 644 RVA: 0x000123A8 File Offset: 0x000105A8
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			if (this.a != VisualStyle.Default)
			{
				info.AddValue(global::a.a("ᒫᓊᓌᓔᓐᓛᓘᓞᓗᓍᒼᓝᓢᓕᓎ"), this.a);
			}
			if (this.b != VisualStyle.Default)
			{
				info.AddValue(global::a.a("ᒫᓘᓛᓍᓎᓛᒼᓝᓢᓕᓎ"), this.b);
			}
			if (this.e != VisualStyle.Default)
			{
				info.AddValue(global::a.a("ᒰᓛᓘᓞᓙᒱᓎᓊᓍᓎᓛᒼᓝᓢᓕᓎ"), this.e);
			}
			if (this.f != VisualStyle.Default)
			{
				info.AddValue(global::a.a("ᒲᓝᓎᓖᓜᒼᓝᓢᓕᓎ"), this.f);
			}
		}

		// Token: 0x06000285 RID: 645 RVA: 0x00012441 File Offset: 0x00010641
		internal bool a()
		{
			return this.a != VisualStyle.Default || this.b != VisualStyle.Default || this.e != VisualStyle.Default || this.f != VisualStyle.Default;
		}

		// Token: 0x06000286 RID: 646 RVA: 0x0001246C File Offset: 0x0001066C
		internal ExplorerBarVisualStyleAreas(ExplorerBar explorerBar)
		{
			this.a = explorerBar;
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x06000287 RID: 647 RVA: 0x0001247B File Offset: 0x0001067B
		// (set) Token: 0x06000288 RID: 648 RVA: 0x00012483 File Offset: 0x00010683
		[Description("Specifies the style for the background of the ExplorerBar control.")]
		[DefaultValue(VisualStyle.Default)]
		public VisualStyle BackgroundStyle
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
					this.a(ExplorerArea.Background);
				}
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x06000289 RID: 649 RVA: 0x0001249C File Offset: 0x0001069C
		// (set) Token: 0x0600028A RID: 650 RVA: 0x000124A4 File Offset: 0x000106A4
		[DefaultValue(VisualStyle.Default)]
		[Description("Specifies the style for the border of the ExplorerBar control.")]
		public VisualStyle BorderStyle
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
					this.a(ExplorerArea.Border);
				}
			}
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x0600028B RID: 651 RVA: 0x000124BD File Offset: 0x000106BD
		// (set) Token: 0x0600028C RID: 652 RVA: 0x000124C5 File Offset: 0x000106C5
		[Description("Specifies the style for the items in the ExplorerBar control when the mouse is over them.")]
		[DefaultValue(VisualStyle.Default)]
		public VisualStyle HoverItemStyle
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
					this.a(ExplorerArea.HoverItem);
				}
			}
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x0600028D RID: 653 RVA: 0x000124DE File Offset: 0x000106DE
		// (set) Token: 0x0600028E RID: 654 RVA: 0x000124E6 File Offset: 0x000106E6
		[Description("Specifies the style for the selected item in the ExplorerBar control.")]
		[DefaultValue(VisualStyle.Default)]
		public VisualStyle SelectedItemStyle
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
					this.a(ExplorerArea.SelectedItem);
				}
			}
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x0600028F RID: 655 RVA: 0x000124FF File Offset: 0x000106FF
		// (set) Token: 0x06000290 RID: 656 RVA: 0x00012507 File Offset: 0x00010707
		[DefaultValue(VisualStyle.Default)]
		[Description("Specifies the style for the group headers in the ExplorerBar control.")]
		public VisualStyle GroupHeaderStyle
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
					this.a(ExplorerArea.GroupHeader);
				}
			}
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x06000291 RID: 657 RVA: 0x00012520 File Offset: 0x00010720
		// (set) Token: 0x06000292 RID: 658 RVA: 0x00012528 File Offset: 0x00010728
		[DefaultValue(VisualStyle.Default)]
		[Description("Specifies the style for the items in the ExplorerBar control.")]
		public VisualStyle ItemsStyle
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
					this.a(ExplorerArea.Items);
				}
			}
		}

		// Token: 0x06000293 RID: 659 RVA: 0x00012541 File Offset: 0x00010741
		internal void a(ExplorerArea A_1)
		{
			if (this.a != null)
			{
				this.a.a(A_1);
			}
		}

		// Token: 0x040000E3 RID: 227
		private ExplorerBar a;

		// Token: 0x040000E4 RID: 228
		private VisualStyle a;

		// Token: 0x040000E5 RID: 229
		private VisualStyle b;

		// Token: 0x040000E6 RID: 230
		private VisualStyle c;

		// Token: 0x040000E7 RID: 231
		private VisualStyle d;

		// Token: 0x040000E8 RID: 232
		private VisualStyle e;

		// Token: 0x040000E9 RID: 233
		private VisualStyle f;
	}
}
