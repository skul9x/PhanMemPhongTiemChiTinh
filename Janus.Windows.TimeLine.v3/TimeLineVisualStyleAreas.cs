using System;
using System.ComponentModel;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.TimeLine
{
	// Token: 0x02000062 RID: 98
	[Localizable(true)]
	[TypeConverter("System.ComponentModel.ExpandableObjectConverter")]
	public class TimeLineVisualStyleAreas : IJanusXmlLayoutsSupport
	{
		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x0600090A RID: 2314 RVA: 0x00034614 File Offset: 0x00032814
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return global::a.a("");
			}
		}

		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x0600090B RID: 2315 RVA: 0x00034620 File Offset: 0x00032820
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x0600090C RID: 2316 RVA: 0x00034623 File Offset: 0x00032823
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x0600090D RID: 2317 RVA: 0x00034628 File Offset: 0x00032828
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			this.d = (VisualStyle)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒫᓘᓝᓝᓘᓖᒽᓒᓎᓛᒼᓌᓊᓕᓎᒼᓝᓢᓕᓎ"), typeof(VisualStyle), VisualStyle.Default);
			this.f = (VisualStyle)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒬᓘᓗᓝᓛᓘᓕᒫᓘᓛᓍᓎᓛᒼᓝᓢᓕᓎ"), typeof(VisualStyle), VisualStyle.Default);
			this.e = (VisualStyle)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒭᓛᓘᓙᒭᓘᓠᓗᒬᓊᓕᓎᓗᓍᓊᓛᒼᓝᓢᓕᓎ"), typeof(VisualStyle), VisualStyle.Default);
			this.a = (VisualStyle)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒰᓛᓘᓞᓙᒻᓘᓠᓜᒼᓝᓢᓕᓎ"), typeof(VisualStyle), VisualStyle.Default);
			this.b = (VisualStyle)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒻᓘᓠᒱᓎᓊᓍᓎᓛᒼᓝᓢᓕᓎ"), typeof(VisualStyle), VisualStyle.Default);
			this.c = (VisualStyle)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒾᓙᓙᓎᓛᒽᓒᓎᓛᒼᓌᓊᓕᓎᒼᓝᓢᓕᓎ"), typeof(VisualStyle), VisualStyle.Default);
		}

		// Token: 0x0600090E RID: 2318 RVA: 0x00034738 File Offset: 0x00032938
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			if (this.d != VisualStyle.Default)
			{
				info.AddValue(global::a.a("ᒫᓘᓝᓝᓘᓖᒽᓒᓎᓛᒼᓌᓊᓕᓎᒼᓝᓢᓕᓎ"), this.d);
			}
			if (this.f != VisualStyle.Default)
			{
				info.AddValue(global::a.a("ᒬᓘᓗᓝᓛᓘᓕᒫᓘᓛᓍᓎᓛᒼᓝᓢᓕᓎ"), this.f);
			}
			if (this.e != VisualStyle.Default)
			{
				info.AddValue(global::a.a("ᒭᓛᓘᓙᒭᓘᓠᓗᒬᓊᓕᓎᓗᓍᓊᓛᒼᓝᓢᓕᓎ"), this.e);
			}
			if (this.a != VisualStyle.Default)
			{
				info.AddValue(global::a.a("ᒰᓛᓘᓞᓙᒻᓘᓠᓜᒼᓝᓢᓕᓎ"), this.a);
			}
			if (this.b != VisualStyle.Default)
			{
				info.AddValue(global::a.a("ᒻᓘᓠᒱᓎᓊᓍᓎᓛᒼᓝᓢᓕᓎ"), this.b);
			}
			if (this.c != VisualStyle.Default)
			{
				info.AddValue(global::a.a("ᒾᓙᓙᓎᓛᒽᓒᓎᓛᒼᓌᓊᓕᓎᒼᓝᓢᓕᓎ"), this.c);
			}
		}

		// Token: 0x0600090F RID: 2319 RVA: 0x00034817 File Offset: 0x00032A17
		internal bool a()
		{
			return this.d != VisualStyle.Default || this.f != VisualStyle.Default || this.e != VisualStyle.Default || this.a != VisualStyle.Default || this.b != VisualStyle.Default || this.c != VisualStyle.Default;
		}

		// Token: 0x06000910 RID: 2320 RVA: 0x00034856 File Offset: 0x00032A56
		internal TimeLineVisualStyleAreas(ScrollableBase owner)
		{
			this.a = owner;
		}

		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x06000911 RID: 2321 RVA: 0x00034865 File Offset: 0x00032A65
		// (set) Token: 0x06000912 RID: 2322 RVA: 0x0003486D File Offset: 0x00032A6D
		[Description("Specifies the style for the group rows in the TimeLine control.")]
		[DefaultValue(VisualStyle.Default)]
		public VisualStyle GroupRowsStyle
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
					this.a(ThemedArea.GroupRows);
				}
			}
		}

		// Token: 0x170001D9 RID: 473
		// (get) Token: 0x06000913 RID: 2323 RVA: 0x00034886 File Offset: 0x00032A86
		// (set) Token: 0x06000914 RID: 2324 RVA: 0x0003488E File Offset: 0x00032A8E
		[DefaultValue(VisualStyle.Default)]
		[Description("Specifies the style for the row headers in the TimeLine control.")]
		public VisualStyle RowHeaderStyle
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
					this.a(ThemedArea.RowHeader);
				}
			}
		}

		// Token: 0x170001DA RID: 474
		// (get) Token: 0x06000915 RID: 2325 RVA: 0x000348A8 File Offset: 0x00032AA8
		// (set) Token: 0x06000916 RID: 2326 RVA: 0x000348B0 File Offset: 0x00032AB0
		[Description("Specifies the style for the upper and middle tiers scale in the TimeLine control.")]
		[DefaultValue(VisualStyle.Default)]
		public VisualStyle UpperTierScaleStyle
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
					this.a(ThemedArea.UpperTierScale);
				}
			}
		}

		// Token: 0x170001DB RID: 475
		// (get) Token: 0x06000917 RID: 2327 RVA: 0x000348CA File Offset: 0x00032ACA
		// (set) Token: 0x06000918 RID: 2328 RVA: 0x000348D2 File Offset: 0x00032AD2
		[DefaultValue(VisualStyle.Default)]
		[Description("Specifies the style for the bottom tier scale in the TimeLine control.")]
		public VisualStyle BottomTierScaleStyle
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
					this.a(ThemedArea.LowerTierScale);
				}
			}
		}

		// Token: 0x170001DC RID: 476
		// (get) Token: 0x06000919 RID: 2329 RVA: 0x000348EB File Offset: 0x00032AEB
		// (set) Token: 0x0600091A RID: 2330 RVA: 0x000348F3 File Offset: 0x00032AF3
		[DefaultValue(VisualStyle.Default)]
		[Description("Specifies the style for the drop down calendar of the TimeLine control.")]
		public VisualStyle DropDownCalendarStyle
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
					this.a(ThemedArea.DropDownCalendar);
				}
			}
		}

		// Token: 0x170001DD RID: 477
		// (get) Token: 0x0600091B RID: 2331 RVA: 0x0003490D File Offset: 0x00032B0D
		// (set) Token: 0x0600091C RID: 2332 RVA: 0x00034915 File Offset: 0x00032B15
		[DefaultValue(VisualStyle.Default)]
		[Description("Specifies the style for the border of the TimeLine control.")]
		public VisualStyle ControlBorderStyle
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
					this.a(ThemedArea.Border);
				}
			}
		}

		// Token: 0x0600091D RID: 2333 RVA: 0x0003492E File Offset: 0x00032B2E
		internal void a(ThemedArea A_1)
		{
			if (this.a != null)
			{
				this.a.InvalidateAreasStyle(A_1);
			}
		}

		// Token: 0x040003C1 RID: 961
		private ScrollableBase a;

		// Token: 0x040003C2 RID: 962
		private VisualStyle a;

		// Token: 0x040003C3 RID: 963
		private VisualStyle b;

		// Token: 0x040003C4 RID: 964
		private VisualStyle c;

		// Token: 0x040003C5 RID: 965
		private VisualStyle d;

		// Token: 0x040003C6 RID: 966
		private VisualStyle e;

		// Token: 0x040003C7 RID: 967
		private VisualStyle f;
	}
}
