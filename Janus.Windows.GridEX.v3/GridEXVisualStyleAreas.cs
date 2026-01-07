using System;
using System.ComponentModel;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.GridEX
{
	// Token: 0x020000B5 RID: 181
	[TypeConverter("System.ComponentModel.ExpandableObjectConverter")]
	public class GridEXVisualStyleAreas : IJanusXmlLayoutsSupport
	{
		// Token: 0x170003FA RID: 1018
		// (get) Token: 0x06001453 RID: 5203 RVA: 0x0007F0B0 File Offset: 0x0007D2B0
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170003FB RID: 1019
		// (get) Token: 0x06001454 RID: 5204 RVA: 0x0007F0B3 File Offset: 0x0007D2B3
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170003FC RID: 1020
		// (get) Token: 0x06001455 RID: 5205 RVA: 0x0007F0B6 File Offset: 0x0007D2B6
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06001456 RID: 5206 RVA: 0x0007F0BC File Offset: 0x0007D2BC
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			this.a = (VisualStyle)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒬᓊᓛᓍᓜᒼᓝᓢᓕᓎ"), typeof(VisualStyle), VisualStyle.Default);
			this.b = (VisualStyle)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒬᓘᓗᓝᓛᓘᓕᒫᓘᓛᓍᓎᓛᒼᓝᓢᓕᓎ"), typeof(VisualStyle), VisualStyle.Default);
			this.d = (VisualStyle)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒰᓛᓘᓞᓙᒫᓢᒫᓘᓡᒼᓝᓢᓕᓎ"), typeof(VisualStyle), VisualStyle.Default);
			this.e = (VisualStyle)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒰᓛᓘᓞᓙᒻᓘᓠᓜᒼᓝᓢᓕᓎ"), typeof(VisualStyle), VisualStyle.Default);
			this.c = (VisualStyle)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒱᓎᓊᓍᓎᓛᓜᒼᓝᓢᓕᓎ"), typeof(VisualStyle), VisualStyle.Default);
			this.f = (VisualStyle)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒽᓛᓎᓎᒰᓕᓒᓙᓑᓜᒼᓝᓢᓕᓎ"), typeof(VisualStyle), VisualStyle.Default);
			this.g = (VisualStyle)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒮᓍᓒᓝᒬᓘᓗᓝᓛᓘᓕᓜᒼᓝᓢᓕᓎ"), typeof(VisualStyle), VisualStyle.Default);
			this.h = (VisualStyle)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒼᓌᓛᓘᓕᓕᒫᓊᓛᓜᒼᓝᓢᓕᓎ"), typeof(VisualStyle), VisualStyle.Default);
		}

		// Token: 0x06001457 RID: 5207 RVA: 0x0007F224 File Offset: 0x0007D424
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			if (this.a != VisualStyle.Default)
			{
				info.AddValue(global::a.a("ᒬᓊᓛᓍᓜᒼᓝᓢᓕᓎ"), this.a);
			}
			if (this.b != VisualStyle.Default)
			{
				info.AddValue(global::a.a("ᒬᓘᓗᓝᓛᓘᓕᒫᓘᓛᓍᓎᓛᒼᓝᓢᓕᓎ"), this.b);
			}
			if (this.d != VisualStyle.Default)
			{
				info.AddValue(global::a.a("ᒰᓛᓘᓞᓙᒫᓢᒫᓘᓡᒼᓝᓢᓕᓎ"), this.d);
			}
			if (this.e != VisualStyle.Default)
			{
				info.AddValue(global::a.a("ᒰᓛᓘᓞᓙᒻᓘᓠᓜᒼᓝᓢᓕᓎ"), this.e);
			}
			if (this.c != VisualStyle.Default)
			{
				info.AddValue(global::a.a("ᒱᓎᓊᓍᓎᓛᓜᒼᓝᓢᓕᓎ"), this.c);
			}
			if (this.f != VisualStyle.Default)
			{
				info.AddValue(global::a.a("ᒽᓛᓎᓎᒰᓕᓒᓙᓑᓜᒼᓝᓢᓕᓎ"), this.f);
			}
			if (this.g != VisualStyle.Default)
			{
				info.AddValue(global::a.a("ᒮᓍᓒᓝᒬᓘᓗᓝᓛᓘᓕᓜᒼᓝᓢᓕᓎ"), this.g);
			}
			if (this.h != VisualStyle.Default)
			{
				info.AddValue(global::a.a("ᒼᓌᓛᓘᓕᓕᒫᓊᓛᓜᒼᓝᓢᓕᓎ"), this.h);
			}
		}

		// Token: 0x06001458 RID: 5208 RVA: 0x0007F349 File Offset: 0x0007D549
		internal GridEXVisualStyleAreas(ScrollableBase owner)
		{
			this.a = owner;
		}

		// Token: 0x06001459 RID: 5209 RVA: 0x0007F358 File Offset: 0x0007D558
		internal bool a()
		{
			return this.a != VisualStyle.Default || this.b != VisualStyle.Default || this.d != VisualStyle.Default || this.e != VisualStyle.Default || this.c != VisualStyle.Default || this.f != VisualStyle.Default || this.g != VisualStyle.Default || this.h != VisualStyle.Default || this.i != VisualStyle.Default;
		}

		// Token: 0x0600145A RID: 5210 RVA: 0x0007F3C0 File Offset: 0x0007D5C0
		internal void a()
		{
			this.a = VisualStyle.Default;
			this.b = VisualStyle.Default;
			this.d = VisualStyle.Default;
			this.e = VisualStyle.Default;
			this.c = VisualStyle.Default;
			this.f = VisualStyle.Default;
			this.g = VisualStyle.Default;
			this.h = VisualStyle.Default;
			this.i = VisualStyle.Default;
		}

		// Token: 0x170003FD RID: 1021
		// (get) Token: 0x0600145B RID: 5211 RVA: 0x0007F40C File Offset: 0x0007D60C
		// (set) Token: 0x0600145C RID: 5212 RVA: 0x0007F414 File Offset: 0x0007D614
		[Description("Specifies the visual style for cards in the GridEX control.")]
		[DefaultValue(VisualStyle.Default)]
		public VisualStyle CardsStyle
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(VisualStyle), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.a != value)
				{
					this.a = value;
					this.b();
				}
			}
		}

		// Token: 0x170003FE RID: 1022
		// (get) Token: 0x0600145D RID: 5213 RVA: 0x0007F449 File Offset: 0x0007D649
		// (set) Token: 0x0600145E RID: 5214 RVA: 0x0007F451 File Offset: 0x0007D651
		[DefaultValue(VisualStyle.Default)]
		[Description("Specifies the visual style for the check boxes in the GridEX control.")]
		public VisualStyle CheckBoxStyle
		{
			get
			{
				return this.i;
			}
			set
			{
				if (!Enum.IsDefined(typeof(VisualStyle), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.i != value)
				{
					this.i = value;
					this.b();
				}
			}
		}

		// Token: 0x170003FF RID: 1023
		// (get) Token: 0x0600145F RID: 5215 RVA: 0x0007F486 File Offset: 0x0007D686
		// (set) Token: 0x06001460 RID: 5216 RVA: 0x0007F48E File Offset: 0x0007D68E
		[DefaultValue(VisualStyle.Default)]
		[Description("Specifies the visual style for the scrollbars and record navigator in the GridEX control.")]
		public VisualStyle ScrollBarsStyle
		{
			get
			{
				return this.h;
			}
			set
			{
				if (!Enum.IsDefined(typeof(VisualStyle), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.h != value)
				{
					this.h = value;
					this.b();
				}
			}
		}

		// Token: 0x17000400 RID: 1024
		// (get) Token: 0x06001461 RID: 5217 RVA: 0x0007F4C3 File Offset: 0x0007D6C3
		// (set) Token: 0x06001462 RID: 5218 RVA: 0x0007F4CB File Offset: 0x0007D6CB
		[Description("Specifies the visual style for the edit controls used in the GridEX.")]
		[DefaultValue(VisualStyle.Default)]
		public VisualStyle EditControlsStyle
		{
			get
			{
				return this.g;
			}
			set
			{
				if (!Enum.IsDefined(typeof(VisualStyle), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.g != value)
				{
					this.g = value;
					this.b();
				}
			}
		}

		// Token: 0x17000401 RID: 1025
		// (get) Token: 0x06001463 RID: 5219 RVA: 0x0007F500 File Offset: 0x0007D700
		// (set) Token: 0x06001464 RID: 5220 RVA: 0x0007F508 File Offset: 0x0007D708
		[Description("Specifies the visual style for the border of the GridEX control.")]
		[DefaultValue(VisualStyle.Default)]
		public VisualStyle ControlBorderStyle
		{
			get
			{
				return this.b;
			}
			set
			{
				if (!Enum.IsDefined(typeof(VisualStyle), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.b != value)
				{
					this.b = value;
					this.b();
				}
			}
		}

		// Token: 0x17000402 RID: 1026
		// (get) Token: 0x06001465 RID: 5221 RVA: 0x0007F53D File Offset: 0x0007D73D
		// (set) Token: 0x06001466 RID: 5222 RVA: 0x0007F545 File Offset: 0x0007D745
		[Description("Specifies the visual style for the 'Group By Box' area of the GridEX control.")]
		[DefaultValue(VisualStyle.Default)]
		public VisualStyle GroupByBoxStyle
		{
			get
			{
				return this.d;
			}
			set
			{
				if (!Enum.IsDefined(typeof(VisualStyle), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.d != value)
				{
					this.d = value;
					this.b();
				}
			}
		}

		// Token: 0x17000403 RID: 1027
		// (get) Token: 0x06001467 RID: 5223 RVA: 0x0007F57A File Offset: 0x0007D77A
		// (set) Token: 0x06001468 RID: 5224 RVA: 0x0007F582 File Offset: 0x0007D782
		[Description("Specifies the visual style for group rows in a GridEX control.")]
		[DefaultValue(VisualStyle.Default)]
		public VisualStyle GroupRowsStyle
		{
			get
			{
				return this.e;
			}
			set
			{
				if (!Enum.IsDefined(typeof(VisualStyle), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.e != value)
				{
					this.e = value;
					this.b();
				}
			}
		}

		// Token: 0x17000404 RID: 1028
		// (get) Token: 0x06001469 RID: 5225 RVA: 0x0007F5B7 File Offset: 0x0007D7B7
		// (set) Token: 0x0600146A RID: 5226 RVA: 0x0007F5BF File Offset: 0x0007D7BF
		[Description("Specifies the visual style for the headers in the GridEX control.")]
		[DefaultValue(VisualStyle.Default)]
		public VisualStyle HeadersStyle
		{
			get
			{
				return this.c;
			}
			set
			{
				if (!Enum.IsDefined(typeof(VisualStyle), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.c != value)
				{
					this.c = value;
					this.b();
				}
			}
		}

		// Token: 0x17000405 RID: 1029
		// (get) Token: 0x0600146B RID: 5227 RVA: 0x0007F5F4 File Offset: 0x0007D7F4
		// (set) Token: 0x0600146C RID: 5228 RVA: 0x0007F5FC File Offset: 0x0007D7FC
		[DefaultValue(VisualStyle.Default)]
		[Description("Specifies the visual style for Expand/Collapse gliphs in the GridEX control.")]
		public VisualStyle TreeGliphsStyle
		{
			get
			{
				return this.f;
			}
			set
			{
				if (!Enum.IsDefined(typeof(VisualStyle), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.f != value)
				{
					this.f = value;
					this.b();
				}
			}
		}

		// Token: 0x0600146D RID: 5229 RVA: 0x0007F631 File Offset: 0x0007D831
		internal void b()
		{
			if (this.a != null)
			{
				this.a.m();
			}
		}

		// Token: 0x0600146E RID: 5230 RVA: 0x0007F646 File Offset: 0x0007D846
		internal void c()
		{
			this.a = null;
		}

		// Token: 0x04000729 RID: 1833
		private VisualStyle a;

		// Token: 0x0400072A RID: 1834
		private VisualStyle b;

		// Token: 0x0400072B RID: 1835
		private VisualStyle c;

		// Token: 0x0400072C RID: 1836
		private VisualStyle d;

		// Token: 0x0400072D RID: 1837
		private VisualStyle e;

		// Token: 0x0400072E RID: 1838
		private VisualStyle f;

		// Token: 0x0400072F RID: 1839
		private VisualStyle g;

		// Token: 0x04000730 RID: 1840
		private VisualStyle h;

		// Token: 0x04000731 RID: 1841
		private VisualStyle i;

		// Token: 0x04000732 RID: 1842
		private ScrollableBase a;
	}
}
