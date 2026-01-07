using System;
using System.ComponentModel;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.ButtonBar
{
	// Token: 0x02000062 RID: 98
	[TypeConverter("System.ComponentModel.ExpandableObjectConverter")]
	[Localizable(true)]
	public class ButtonBarVisualStyleAreas : IJanusXmlLayoutsSupport
	{
		// Token: 0x170000DF RID: 223
		// (get) Token: 0x06000506 RID: 1286 RVA: 0x00023553 File Offset: 0x00021753
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return global::a.a("");
			}
		}

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x06000507 RID: 1287 RVA: 0x0002355F File Offset: 0x0002175F
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x06000508 RID: 1288 RVA: 0x00023562 File Offset: 0x00021762
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06000509 RID: 1289 RVA: 0x00023568 File Offset: 0x00021768
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			this.a = (VisualStyle)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒫᓊᓌᓔᓐᓛᓘᓞᓗᓍᒼᓝᓢᓕᓎ"), typeof(VisualStyle), VisualStyle.Default);
			this.d = (VisualStyle)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒬᓘᓗᓝᓛᓘᓕᒫᓘᓛᓍᓎᓛᒼᓝᓢᓕᓎ"), typeof(VisualStyle), VisualStyle.Default);
			this.b = (VisualStyle)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒰᓛᓘᓞᓙᓜᒼᓝᓢᓕᓎ"), typeof(VisualStyle), VisualStyle.Default);
			this.c = (VisualStyle)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒲᓝᓎᓖᓜᒼᓝᓢᓕᓎ"), typeof(VisualStyle), VisualStyle.Default);
		}

		// Token: 0x0600050A RID: 1290 RVA: 0x00023624 File Offset: 0x00021824
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			if (this.a != VisualStyle.Default)
			{
				info.AddValue(global::a.a("ᒫᓊᓌᓔᓐᓛᓘᓞᓗᓍᒼᓝᓢᓕᓎ"), this.a);
			}
			if (this.ControlBorderStyle != VisualStyle.Default)
			{
				info.AddValue(global::a.a("ᒬᓘᓗᓝᓛᓘᓕᒫᓘᓛᓍᓎᓛᒼᓝᓢᓕᓎ"), this.d);
			}
			if (this.b != VisualStyle.Default)
			{
				info.AddValue(global::a.a("ᒰᓛᓘᓞᓙᒱᓎᓊᓍᓎᓛᒼᓝᓢᓕᓎ"), this.b);
			}
			if (this.c != VisualStyle.Default)
			{
				info.AddValue(global::a.a("ᒲᓝᓎᓖᓜᒼᓝᓢᓕᓎ"), this.c);
			}
		}

		// Token: 0x0600050B RID: 1291 RVA: 0x000236BD File Offset: 0x000218BD
		internal bool a()
		{
			return this.a != VisualStyle.Default || this.ControlBorderStyle != VisualStyle.Default || this.b != VisualStyle.Default || this.c != VisualStyle.Default;
		}

		// Token: 0x0600050C RID: 1292 RVA: 0x000236E8 File Offset: 0x000218E8
		internal ButtonBarVisualStyleAreas(ButtonBar buttonBar)
		{
			this.a = buttonBar;
		}

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x0600050D RID: 1293 RVA: 0x000236F7 File Offset: 0x000218F7
		// (set) Token: 0x0600050E RID: 1294 RVA: 0x000236FF File Offset: 0x000218FF
		[DefaultValue(VisualStyle.Default)]
		[Description("Specifies the style for the background of the ButtonBar control.")]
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
					this.a(ThemedArea.Background);
				}
			}
		}

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x0600050F RID: 1295 RVA: 0x00023718 File Offset: 0x00021918
		// (set) Token: 0x06000510 RID: 1296 RVA: 0x00023720 File Offset: 0x00021920
		[DefaultValue(VisualStyle.Default)]
		[Description("Specifies the style for the groups items in the ButtonBar control.")]
		public VisualStyle GroupsStyle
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
					this.a(ThemedArea.Groups);
				}
			}
		}

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x06000511 RID: 1297 RVA: 0x00023739 File Offset: 0x00021939
		// (set) Token: 0x06000512 RID: 1298 RVA: 0x00023741 File Offset: 0x00021941
		[Description("Specifies the style for the grid items in the ButtonBar control.")]
		[DefaultValue(VisualStyle.Default)]
		public VisualStyle ItemsStyle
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
					this.a(ThemedArea.Items);
				}
			}
		}

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x06000513 RID: 1299 RVA: 0x0002375A File Offset: 0x0002195A
		// (set) Token: 0x06000514 RID: 1300 RVA: 0x00023762 File Offset: 0x00021962
		[Description("Specifies the style for the border of the ButtonBar control.")]
		[DefaultValue(VisualStyle.Default)]
		public VisualStyle ControlBorderStyle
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
					this.a(ThemedArea.Border);
				}
			}
		}

		// Token: 0x06000515 RID: 1301 RVA: 0x0002377B File Offset: 0x0002197B
		internal void a(ThemedArea A_1)
		{
			if (this.a != null)
			{
				this.a.b(A_1);
			}
		}

		// Token: 0x040002E6 RID: 742
		private ButtonBar a;

		// Token: 0x040002E7 RID: 743
		private VisualStyle a;

		// Token: 0x040002E8 RID: 744
		private VisualStyle b;

		// Token: 0x040002E9 RID: 745
		private VisualStyle c;

		// Token: 0x040002EA RID: 746
		private VisualStyle d;
	}
}
