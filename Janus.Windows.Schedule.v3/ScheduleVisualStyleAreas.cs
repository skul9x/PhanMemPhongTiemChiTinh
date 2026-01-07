using System;
using System.ComponentModel;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.Schedule
{
	// Token: 0x02000060 RID: 96
	[TypeConverter("System.ComponentModel.ExpandableObjectConverter")]
	[Localizable(true)]
	public class ScheduleVisualStyleAreas : IJanusXmlLayoutsSupport
	{
		// Token: 0x170001EB RID: 491
		// (get) Token: 0x06000A39 RID: 2617 RVA: 0x0004F21C File Offset: 0x0004D41C
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return global::a.a("");
			}
		}

		// Token: 0x170001EC RID: 492
		// (get) Token: 0x06000A3A RID: 2618 RVA: 0x0004F228 File Offset: 0x0004D428
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170001ED RID: 493
		// (get) Token: 0x06000A3B RID: 2619 RVA: 0x0004F22B File Offset: 0x0004D42B
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06000A3C RID: 2620 RVA: 0x0004F230 File Offset: 0x0004D430
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			this.c = (VisualStyle)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒪᓕᓕᒭᓊᓢᒪᓛᓎᓊᒼᓝᓢᓕᓎ"), typeof(VisualStyle), VisualStyle.Default);
			this.f = (VisualStyle)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒪᓙᓙᓘᓒᓗᓝᓖᓎᓗᓝᓜᒫᓘᓛᓍᓎᓛᒼᓝᓢᓕᓎ"), typeof(VisualStyle), VisualStyle.Default);
			this.e = (VisualStyle)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒬᓘᓗᓝᓛᓘᓕᒫᓘᓛᓍᓎᓛᒼᓝᓢᓕᓎ"), typeof(VisualStyle), VisualStyle.Default);
			this.d = (VisualStyle)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒰᓛᓒᓍᒵᓒᓗᓎᒼᓝᓢᓕᓎ"), typeof(VisualStyle), VisualStyle.Default);
			this.a = (VisualStyle)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒱᓎᓊᓍᓎᓛᓜᒼᓝᓢᓕᓎ"), typeof(VisualStyle), VisualStyle.Default);
			this.b = (VisualStyle)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒽᓒᓖᓎᒷᓊᓟᓒᓐᓊᓝᓘᓛᒼᓝᓢᓕᓎ"), typeof(VisualStyle), VisualStyle.Default);
		}

		// Token: 0x06000A3D RID: 2621 RVA: 0x0004F340 File Offset: 0x0004D540
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			if (this.c != VisualStyle.Default)
			{
				info.AddValue(global::a.a("ᒪᓕᓕᒭᓊᓢᒪᓛᓎᓊᒼᓝᓢᓕᓎ"), this.c);
			}
			if (this.f != VisualStyle.Default)
			{
				info.AddValue(global::a.a("ᒪᓙᓙᓘᓒᓗᓝᓖᓎᓗᓝᓜᒫᓘᓛᓍᓎᓛᒼᓝᓢᓕᓎ"), this.f);
			}
			if (this.e != VisualStyle.Default)
			{
				info.AddValue(global::a.a("ᒬᓘᓗᓝᓛᓘᓕᒫᓘᓛᓍᓎᓛᒼᓝᓢᓕᓎ"), this.e);
			}
			if (this.d != VisualStyle.Default)
			{
				info.AddValue(global::a.a("ᒰᓛᓒᓍᒵᓒᓗᓎᒼᓝᓢᓕᓎ"), this.d);
			}
			if (this.a != VisualStyle.Default)
			{
				info.AddValue(global::a.a("ᒱᓎᓊᓍᓎᓛᓜᒼᓝᓢᓕᓎ"), this.a);
			}
			if (this.b != VisualStyle.Default)
			{
				info.AddValue(global::a.a("ᒽᓒᓖᓎᒷᓊᓟᓒᓐᓊᓝᓘᓛᒼᓝᓢᓕᓎ"), this.b);
			}
		}

		// Token: 0x06000A3E RID: 2622 RVA: 0x0004F41F File Offset: 0x0004D61F
		internal ScheduleVisualStyleAreas(ScrollableBase owner)
		{
			this.a = owner;
		}

		// Token: 0x06000A3F RID: 2623 RVA: 0x0004F42E File Offset: 0x0004D62E
		internal bool a()
		{
			return this.c != VisualStyle.Default || this.f != VisualStyle.Default || this.e != VisualStyle.Default || this.d != VisualStyle.Default || this.a != VisualStyle.Default || this.b != VisualStyle.Default;
		}

		// Token: 0x170001EE RID: 494
		// (get) Token: 0x06000A40 RID: 2624 RVA: 0x0004F46D File Offset: 0x0004D66D
		// (set) Token: 0x06000A41 RID: 2625 RVA: 0x0004F475 File Offset: 0x0004D675
		[DefaultValue(VisualStyle.Default)]
		[Description("Specifies the style for the headers in the Schedule control.")]
		public VisualStyle HeadersStyle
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
					this.a(ScheduleArea.Headers);
				}
			}
		}

		// Token: 0x170001EF RID: 495
		// (get) Token: 0x06000A42 RID: 2626 RVA: 0x0004F48E File Offset: 0x0004D68E
		// (set) Token: 0x06000A43 RID: 2627 RVA: 0x0004F496 File Offset: 0x0004D696
		[Description("Specifies the style for the time bar in the Schedule control.")]
		[DefaultValue(VisualStyle.Default)]
		public VisualStyle TimeNavigatorStyle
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
					this.a(ScheduleArea.TimeNavigator);
				}
			}
		}

		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x06000A44 RID: 2628 RVA: 0x0004F4AF File Offset: 0x0004D6AF
		// (set) Token: 0x06000A45 RID: 2629 RVA: 0x0004F4B7 File Offset: 0x0004D6B7
		[Description("Specifies the style for the all-day area in the Schedule control.")]
		[DefaultValue(VisualStyle.Default)]
		public VisualStyle AllDayAreaStyle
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
					this.a(ScheduleArea.AllDayArea);
				}
			}
		}

		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x06000A46 RID: 2630 RVA: 0x0004F4D0 File Offset: 0x0004D6D0
		// (set) Token: 0x06000A47 RID: 2631 RVA: 0x0004F4D8 File Offset: 0x0004D6D8
		[DefaultValue(VisualStyle.Default)]
		[Description("Specifies the style for the grid lines in the Schedule control.")]
		public VisualStyle GridLineStyle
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
					this.a(ScheduleArea.GridLine);
				}
			}
		}

		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x06000A48 RID: 2632 RVA: 0x0004F4F1 File Offset: 0x0004D6F1
		// (set) Token: 0x06000A49 RID: 2633 RVA: 0x0004F4F9 File Offset: 0x0004D6F9
		[DefaultValue(VisualStyle.Default)]
		[Description("Specifies the style for the border of the Schedule control.")]
		public VisualStyle ControlBorderStyle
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
					this.a(ScheduleArea.ControlBorder);
				}
			}
		}

		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x06000A4A RID: 2634 RVA: 0x0004F512 File Offset: 0x0004D712
		// (set) Token: 0x06000A4B RID: 2635 RVA: 0x0004F51A File Offset: 0x0004D71A
		[Description("Specifies the style for the border of the appointments in the Schedule control.")]
		[DefaultValue(VisualStyle.Default)]
		public VisualStyle AppointmentsBorder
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
					this.a(ScheduleArea.AppointmetsBorder);
				}
			}
		}

		// Token: 0x06000A4C RID: 2636 RVA: 0x0004F533 File Offset: 0x0004D733
		internal void a(ScheduleArea A_1)
		{
			if (this.a != null)
			{
				this.a.InvalidateAreasStyle(A_1);
			}
		}

		// Token: 0x040004A9 RID: 1193
		private ScrollableBase a;

		// Token: 0x040004AA RID: 1194
		private VisualStyle a;

		// Token: 0x040004AB RID: 1195
		private VisualStyle b;

		// Token: 0x040004AC RID: 1196
		private VisualStyle c;

		// Token: 0x040004AD RID: 1197
		private VisualStyle d;

		// Token: 0x040004AE RID: 1198
		private VisualStyle e;

		// Token: 0x040004AF RID: 1199
		private VisualStyle f;
	}
}
