using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing;
using System.Drawing.Design;
using System.Windows.Forms;
using Janus.Windows.Common.Layouts;
using Janus.Windows.Ribbon.Design;

namespace Janus.Windows.Ribbon
{
	// Token: 0x02000066 RID: 102
	[ToolboxItem(false)]
	[DesignTimeVisible(false)]
	public class RibbonContextualTab : Component, JNSQ, JNSAD, IJanusXmlLayoutsSupport, JNSB
	{
		// Token: 0x060009F4 RID: 2548 RVA: 0x000434F8 File Offset: 0x000416F8
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.a != null)
			{
				this.a.Dispose();
			}
			if (disposing)
			{
				if (this.a != null)
				{
					this.a.ContextualTabs.Remove(this);
				}
				if (this.a != null)
				{
					for (int i = 0; i < this.a.Count; i++)
					{
						RibbonTab ribbonTab = this.a[i];
						ribbonTab.a(null);
						ribbonTab.Dispose();
					}
				}
				this.b = null;
			}
			this.n();
			base.Dispose(disposing);
		}

		// Token: 0x060009F5 RID: 2549 RVA: 0x00043583 File Offset: 0x00041783
		private void a()
		{
			this.a = new Container();
		}

		// Token: 0x060009F6 RID: 2550 RVA: 0x00043590 File Offset: 0x00041790
		public RibbonContextualTab()
		{
			this.a();
			this.b();
		}

		// Token: 0x060009F7 RID: 2551 RVA: 0x000435AB File Offset: 0x000417AB
		public RibbonContextualTab(string text) : this()
		{
			this.a = text;
		}

		// Token: 0x060009F8 RID: 2552 RVA: 0x000435BA File Offset: 0x000417BA
		void JNSQ.InsertCommand(int index, CommandBase command)
		{
		}

		// Token: 0x060009F9 RID: 2553 RVA: 0x000435BC File Offset: 0x000417BC
		void JNSQ.RemoveCore(CommandBase command)
		{
		}

		// Token: 0x060009FA RID: 2554 RVA: 0x000435BE File Offset: 0x000417BE
		void JNSQ.CommandAdded(CommandBase command)
		{
			if (this.a != null)
			{
				((JNSQ)this.a).CommandAdded(command);
			}
		}

		// Token: 0x060009FB RID: 2555 RVA: 0x000435D4 File Offset: 0x000417D4
		void JNSQ.CommandRemoved(CommandBase command)
		{
			if (this.a != null)
			{
				((JNSQ)this.a).CommandAdded(command);
			}
		}

		// Token: 0x060009FC RID: 2556 RVA: 0x000435EA File Offset: 0x000417EA
		void JNSQ.CommandClicked(CommandEventArgs e)
		{
			if (this.a != null)
			{
				((JNSQ)this.a).CommandClicked(e);
			}
		}

		// Token: 0x060009FD RID: 2557 RVA: 0x00043600 File Offset: 0x00041800
		bool JNSQ.CommandDropDownClosing(DropDownClosingEventArgs e)
		{
			if (this.a != null)
			{
				((JNSQ)this.a).CommandDropDownClosing(e);
			}
			return false;
		}

		// Token: 0x060009FE RID: 2558 RVA: 0x00043618 File Offset: 0x00041818
		void JNSQ.CommandDropDownClosed(CommandEventArgs e)
		{
			if (this.a != null)
			{
				((JNSQ)this.a).CommandDropDownClosed(e);
			}
		}

		// Token: 0x060009FF RID: 2559 RVA: 0x0004362E File Offset: 0x0004182E
		void JNSQ.CommandDropDownOpened(CommandEventArgs e)
		{
			if (this.a != null)
			{
				((JNSQ)this.a).CommandDropDownOpened(e);
			}
		}

		// Token: 0x06000A00 RID: 2560 RVA: 0x00043644 File Offset: 0x00041844
		bool JNSQ.CommandDropDownOpening(CommandCancelEventArgs e)
		{
			return this.a != null && ((JNSQ)this.a).CommandDropDownOpening(e);
		}

		// Token: 0x170001D9 RID: 473
		// (get) Token: 0x06000A01 RID: 2561 RVA: 0x0004365C File Offset: 0x0004185C
		Ribbon JNSQ.Ribbon
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170001DA RID: 474
		// (get) Token: 0x06000A02 RID: 2562 RVA: 0x00043664 File Offset: 0x00041864
		CommandType JNSQ.CommandType
		{
			get
			{
				return CommandType.RibbonTab;
			}
		}

		// Token: 0x170001DB RID: 475
		// (get) Token: 0x06000A03 RID: 2563 RVA: 0x00043667 File Offset: 0x00041867
		CommandSizeStyle JNSQ.DefaultSizeStyle
		{
			get
			{
				return CommandSizeStyle.Small;
			}
		}

		// Token: 0x170001DC RID: 476
		// (get) Token: 0x06000A04 RID: 2564 RVA: 0x0004366A File Offset: 0x0004186A
		bool JNSQ.IsEnabled
		{
			get
			{
				return this.d();
			}
		}

		// Token: 0x170001DD RID: 477
		// (get) Token: 0x06000A05 RID: 2565 RVA: 0x00043672 File Offset: 0x00041872
		BoxStyle JNSQ.LayoutDirection
		{
			get
			{
				return BoxStyle.Horizontal;
			}
		}

		// Token: 0x06000A06 RID: 2566 RVA: 0x00043675 File Offset: 0x00041875
		void JNSQ.CommandDisposed(CommandEventArgs e)
		{
		}

		// Token: 0x06000A07 RID: 2567 RVA: 0x00043677 File Offset: 0x00041877
		bool JNSQ.CanBeParentTo(CommandType commandType)
		{
			return false;
		}

		// Token: 0x170001DE RID: 478
		// (get) Token: 0x06000A08 RID: 2568 RVA: 0x0004367A File Offset: 0x0004187A
		CommandCollection JNSQ.Commands
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06000A09 RID: 2569 RVA: 0x0004367D File Offset: 0x0004187D
		void JNSQ.CommandCheckedChanged(CommandEventArgs e)
		{
		}

		// Token: 0x06000A0A RID: 2570 RVA: 0x0004367F File Offset: 0x0004187F
		void JNSAD.TabAdded(RibbonTab tab)
		{
			if (this.Ribbon != null)
			{
				((JNSAD)this.Ribbon).TabAdded(tab);
			}
		}

		// Token: 0x06000A0B RID: 2571 RVA: 0x00043695 File Offset: 0x00041895
		void JNSAD.TabRemoved(RibbonTab tab)
		{
			if (this.Ribbon != null)
			{
				((JNSAD)this.Ribbon).TabRemoved(tab);
			}
		}

		// Token: 0x06000A0C RID: 2572 RVA: 0x000436AB File Offset: 0x000418AB
		void JNSAD.TabDisposed(RibbonTab tab)
		{
			if (this.Tabs.Contains(tab))
			{
				this.Tabs.Remove(tab);
			}
		}

		// Token: 0x06000A0D RID: 2573 RVA: 0x000436C7 File Offset: 0x000418C7
		void JNSAD.RemoveCore(RibbonTab tab)
		{
			this.Tabs.a(tab);
		}

		// Token: 0x170001DF RID: 479
		// (get) Token: 0x06000A0E RID: 2574 RVA: 0x000436D5 File Offset: 0x000418D5
		Ribbon JNSAD.Ribbon
		{
			get
			{
				return this.Ribbon;
			}
		}

		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x06000A0F RID: 2575 RVA: 0x000436DD File Offset: 0x000418DD
		bool JNSAD.IsEnabled
		{
			get
			{
				return this.d();
			}
		}

		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x06000A10 RID: 2576 RVA: 0x000436E5 File Offset: 0x000418E5
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return this.b;
			}
		}

		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x06000A11 RID: 2577 RVA: 0x000436ED File Offset: 0x000418ED
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x06000A12 RID: 2578 RVA: 0x000436F0 File Offset: 0x000418F0
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06000A13 RID: 2579 RVA: 0x000436F4 File Offset: 0x000418F4
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader reader)
		{
			this.d = (string)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒷᓊᓖᓎ"), typeof(string), global::a.a(""));
			this.c = (bool)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒪᓕᓕᓘᓠᒶᓎᓛᓐᓎ"), typeof(bool), true);
			this.a = (Color)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒫᓊᓌᓔᒬᓘᓕᓘᓛ"), typeof(Color), Color.Empty);
			this.a = (Icon)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒲᓌᓘᓗ"), typeof(Icon), null);
			this.a = (Image)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒲᓖᓊᓐᓎ"), typeof(Image), null);
			this.a = (int)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), typeof(int), -1);
			this.c = (string)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒲᓖᓊᓐᓎᒴᓎᓢ"), typeof(string), null);
			this.b = (string)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒴᓎᓢ"), typeof(string), null);
			this.d = (int)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒶᓎᓛᓐᓎᒸᓛᓍᓎᓛ"), typeof(int), -1);
			this.a = (CommandMergeType)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒶᓎᓛᓐᓎᒽᓢᓙᓎ"), typeof(CommandMergeType), CommandMergeType.MergeItems);
			this.a = (bool)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒿᓒᓜᓒᓋᓕᓎ"), typeof(bool), true);
			this.a = (string)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒽᓎᓡᓝ"), typeof(string), global::a.a(""));
			PropertyValue propertyValue = reader[global::a.a("ᒯᓘᓛᓎᓐᓛᓘᓞᓗᓍᒼᓝᓢᓕᓎ")];
			if (propertyValue != null)
			{
				propertyValue.DeserializeObject(this.a);
			}
			else
			{
				this.a.c();
			}
			string text = (string)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒽᓊᓐ"), typeof(string), null);
			if (text != null)
			{
				string text2 = (string)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒽᓊᓐᒽᓢᓙᓎᒷᓊᓖᓎ"), typeof(string), null);
				if (text2 != null)
				{
					try
					{
						Type type = Type.GetType(text2);
						if (type != null)
						{
							this.a = PropertyValue.ConvertValue(text, type);
						}
						else
						{
							this.a = text;
						}
						goto IL_2AD;
					}
					catch
					{
						this.a = text;
						goto IL_2AD;
					}
				}
				this.a = text;
			}
			else
			{
				this.a = null;
			}
			IL_2AD:
			this.a(reader);
		}

		// Token: 0x06000A14 RID: 2580 RVA: 0x000439C8 File Offset: 0x00041BC8
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter writer)
		{
			if (!this.c)
			{
				writer.AddValue(global::a.a("ᒪᓕᓕᓘᓠᒶᓎᓛᓐᓎ"), this.c);
			}
			if (!this.a.IsEmpty)
			{
				writer.AddValue(global::a.a("ᒫᓊᓌᓔᒬᓘᓕᓘᓛ"), this.a);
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
			if (this.a != -1)
			{
				writer.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), this.a);
			}
			if (this.c != null)
			{
				writer.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒴᓎᓢ"), this.c);
			}
			if (this.b != null)
			{
				writer.AddValue(global::a.a("ᒴᓎᓢ"), this.b);
			}
			if (this.a != CommandMergeType.MergeItems)
			{
				writer.AddValue(global::a.a("ᒶᓎᓛᓐᓎᒽᓢᓙᓎ"), this.a);
			}
			if (this.d != -1)
			{
				writer.AddValue(global::a.a("ᒶᓎᓛᓐᓎᒸᓛᓍᓎᓛ"), this.d);
			}
			if (this.d != null && this.d.Length > 0)
			{
				writer.AddValue(global::a.a("ᒷᓊᓖᓎ"), this.Name);
			}
			if (this.a.Count > 0)
			{
				writer.AddValue(global::a.a("ᒽᓊᓋᒼᓎᓝ"), this.a);
			}
			if (this.a != null)
			{
				if (this.a.GetType() != typeof(string))
				{
					writer.AddValue(global::a.a("ᒽᓊᓐᒽᓢᓙᓎᒷᓊᓖᓎ"), this.a.GetType().FullName);
				}
				writer.AddValue(global::a.a("ᒽᓊᓐ"), this.a);
			}
			if (this.a.Length > 0)
			{
				writer.AddValue(global::a.a("ᒽᓎᓡᓝ"), this.a);
			}
			if (!this.a)
			{
				writer.AddValue(global::a.a("ᒿᓒᓜᓒᓋᓕᓎ"), this.a);
			}
		}

		// Token: 0x06000A15 RID: 2581 RVA: 0x00043C13 File Offset: 0x00041E13
		void JNSB.Invalidate()
		{
			if (this.a != null)
			{
				this.a.Invalidate();
			}
		}

		// Token: 0x06000A16 RID: 2582 RVA: 0x00043C28 File Offset: 0x00041E28
		internal void b()
		{
			this.b = global::a.a("");
			this.a = global::a.a("");
			this.a = true;
			this.a = Color.IndianRed;
			this.a = new RibbonTabCollection(this);
			this.a = new ControlCollection(this);
			this.c = true;
			this.d = -1;
			this.b = -1;
			this.c = -1;
			this.a = -1;
			this.a = CommandMergeType.MergeItems;
			this.a = new RibbonForegroundStyle(this);
		}

		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x06000A17 RID: 2583 RVA: 0x00043CB5 File Offset: 0x00041EB5
		// (set) Token: 0x06000A18 RID: 2584 RVA: 0x00043CBD File Offset: 0x00041EBD
		[Description("Specifies whether the ContextualTab should be merged when the its parent Ribbon gets merged.")]
		[DefaultValue(true)]
		public bool AllowMerge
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

		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x06000A19 RID: 2585 RVA: 0x00043CC6 File Offset: 0x00041EC6
		// (set) Token: 0x06000A1A RID: 2586 RVA: 0x00043CCE File Offset: 0x00041ECE
		[Localizable(true)]
		[Description("Determines the relative position of the Tab when the Ribbon is merged.")]
		[DefaultValue(-1)]
		public int MergeOrder
		{
			get
			{
				return this.d;
			}
			set
			{
				this.d = value;
			}
		}

		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x06000A1B RID: 2587 RVA: 0x00043CD7 File Offset: 0x00041ED7
		// (set) Token: 0x06000A1C RID: 2588 RVA: 0x00043CDF File Offset: 0x00041EDF
		[Description("The background color for the ContextualTab")]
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
					this.l();
				}
			}
		}

		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x06000A1D RID: 2589 RVA: 0x00043CFC File Offset: 0x00041EFC
		// (set) Token: 0x06000A1E RID: 2590 RVA: 0x00043D04 File Offset: 0x00041F04
		[Description("Determines how the ContextualTab is handled when merging the Ribbon")]
		[DefaultValue(CommandMergeType.MergeItems)]
		public CommandMergeType MergeType
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(CommandMergeType), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.a != value)
				{
					this.a = value;
				}
			}
		}

		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x06000A1F RID: 2591 RVA: 0x00043D33 File Offset: 0x00041F33
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public RibbonTabCollection Tabs
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x06000A20 RID: 2592 RVA: 0x00043D3B File Offset: 0x00041F3B
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Editor(typeof(ControlsEditor), typeof(UITypeEditor))]
		public ControlCollection Controls
		{
			get
			{
				if (this.a == null)
				{
					this.a = new ControlCollection(this);
				}
				return this.a;
			}
		}

		// Token: 0x170001EA RID: 490
		// (get) Token: 0x06000A21 RID: 2593 RVA: 0x00043D57 File Offset: 0x00041F57
		// (set) Token: 0x06000A22 RID: 2594 RVA: 0x00043D5F File Offset: 0x00041F5F
		[Localizable(true)]
		[Description("Represents the text displayed on the contextual tab.")]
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
					this.c(false);
				}
			}
		}

		// Token: 0x170001EB RID: 491
		// (get) Token: 0x06000A23 RID: 2595 RVA: 0x00043D90 File Offset: 0x00041F90
		// (set) Token: 0x06000A24 RID: 2596 RVA: 0x00043D98 File Offset: 0x00041F98
		[Description("Reppresents the image displayed on the tab header.")]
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
				}
			}
		}

		// Token: 0x170001EC RID: 492
		// (get) Token: 0x06000A25 RID: 2597 RVA: 0x00043DAA File Offset: 0x00041FAA
		// (set) Token: 0x06000A26 RID: 2598 RVA: 0x00043DB2 File Offset: 0x00041FB2
		[DefaultValue(null)]
		[Localizable(true)]
		[Description("Reppresents the icon displayed on the tab.")]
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
				}
			}
		}

		// Token: 0x170001ED RID: 493
		// (get) Token: 0x06000A27 RID: 2599 RVA: 0x00043DC4 File Offset: 0x00041FC4
		// (set) Token: 0x06000A28 RID: 2600 RVA: 0x00043DCC File Offset: 0x00041FCC
		[Description("Represents the image list index value of the image displayed on the tab.")]
		[TypeConverter(typeof(Janus.Windows.Ribbon.Design.ImageIndexConverter))]
		[Editor(typeof(ImageIndexEditor), typeof(UITypeEditor))]
		[DefaultValue(-1)]
		[Localizable(true)]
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
				}
			}
		}

		// Token: 0x170001EE RID: 494
		// (get) Token: 0x06000A29 RID: 2601 RVA: 0x00043DDE File Offset: 0x00041FDE
		// (set) Token: 0x06000A2A RID: 2602 RVA: 0x00043DE6 File Offset: 0x00041FE6
		[Editor(typeof(ImageKeyEditor), typeof(UITypeEditor))]
		[Description("Represents the key accessor for the image in the ImageList displayed on the tab.")]
		[TypeConverter(typeof(Janus.Windows.Ribbon.Design.ImageKeyConverter))]
		[DefaultValue(null)]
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
				}
			}
		}

		// Token: 0x170001EF RID: 495
		// (get) Token: 0x06000A2B RID: 2603 RVA: 0x00043DFD File Offset: 0x00041FFD
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("Represents the object that holds the the color and FontStyle used to draw the tab´s text.")]
		public RibbonForegroundStyle ForegroundStyle
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x06000A2C RID: 2604 RVA: 0x00043E05 File Offset: 0x00042005
		// (set) Token: 0x06000A2D RID: 2605 RVA: 0x00043E0D File Offset: 0x0004200D
		[DefaultValue(null)]
		[Browsable(false)]
		public object Tag
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x06000A2E RID: 2606 RVA: 0x00043E16 File Offset: 0x00042016
		// (set) Token: 0x06000A2F RID: 2607 RVA: 0x00043E28 File Offset: 0x00042028
		[DefaultValue(true)]
		[Description("Indicates whether the contextual tab is visible or hidded.")]
		public bool Visible
		{
			get
			{
				return this.e && this.a;
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
				}
			}
		}

		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x06000A30 RID: 2608 RVA: 0x00043E3A File Offset: 0x0004203A
		// (set) Token: 0x06000A31 RID: 2609 RVA: 0x00043E42 File Offset: 0x00042042
		[DefaultValue("")]
		[Description("Represents the key used to identify an object in a collection")]
		public string Key
		{
			get
			{
				return this.b;
			}
			set
			{
				if (value != null && value.Length <= 0)
				{
					throw new ArgumentException(global::a.a("ᒽᓑᓎᒉᒴᓎᓢᒉᓌᓊᓗᓗᓘᓝᒉᓋᓎᒉᓋᓕᓊᓗᓔᒗ"));
				}
				if (this.b != value)
				{
					this.b = value;
				}
			}
		}

		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x06000A32 RID: 2610 RVA: 0x00043E75 File Offset: 0x00042075
		[Browsable(false)]
		public Ribbon Ribbon
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x06000A33 RID: 2611 RVA: 0x00043E7D File Offset: 0x0004207D
		// (set) Token: 0x06000A34 RID: 2612 RVA: 0x00043E88 File Offset: 0x00042088
		[Browsable(false)]
		public bool Active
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
					if (this.b != null)
					{
						Ribbon ribbon = this.b;
						while (ribbon.b != null)
						{
							ribbon = ribbon.b;
						}
						ribbon.a(this);
						return;
					}
					if (this.a != null)
					{
						this.a.a(this);
					}
				}
			}
		}

		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x06000A35 RID: 2613 RVA: 0x00043EE1 File Offset: 0x000420E1
		// (set) Token: 0x06000A36 RID: 2614 RVA: 0x00043EE9 File Offset: 0x000420E9
		public override ISite Site
		{
			get
			{
				return base.Site;
			}
			set
			{
				base.Site = value;
				this.k();
			}
		}

		// Token: 0x06000A37 RID: 2615 RVA: 0x00043EF8 File Offset: 0x000420F8
		internal int c()
		{
			return this.b;
		}

		// Token: 0x06000A38 RID: 2616 RVA: 0x00043F00 File Offset: 0x00042100
		internal void a(int A_1)
		{
			this.b = A_1;
		}

		// Token: 0x06000A39 RID: 2617 RVA: 0x00043F09 File Offset: 0x00042109
		internal bool d()
		{
			return this.Ribbon == null || this.Ribbon.Enabled;
		}

		// Token: 0x06000A3A RID: 2618 RVA: 0x00043F20 File Offset: 0x00042120
		internal bool e()
		{
			return this.d;
		}

		// Token: 0x06000A3B RID: 2619 RVA: 0x00043F28 File Offset: 0x00042128
		internal void a(bool A_1)
		{
			this.d = A_1;
		}

		// Token: 0x06000A3C RID: 2620 RVA: 0x00043F31 File Offset: 0x00042131
		internal void a(Ribbon A_1, bool A_2)
		{
			if (this.d != A_2)
			{
				if (!A_2)
				{
					if (this.c != A_1)
					{
						return;
					}
				}
				else
				{
					this.c = A_1;
				}
				this.d = A_2;
			}
		}

		// Token: 0x06000A3D RID: 2621 RVA: 0x00043F57 File Offset: 0x00042157
		internal bool f()
		{
			return this.e;
		}

		// Token: 0x06000A3E RID: 2622 RVA: 0x00043F5F File Offset: 0x0004215F
		internal void b(bool A_1)
		{
			this.e = A_1;
		}

		// Token: 0x06000A3F RID: 2623 RVA: 0x00043F68 File Offset: 0x00042168
		internal int g()
		{
			return this.c;
		}

		// Token: 0x06000A40 RID: 2624 RVA: 0x00043F70 File Offset: 0x00042170
		internal void b(int A_1)
		{
			this.c = A_1;
		}

		// Token: 0x06000A41 RID: 2625 RVA: 0x00043F7C File Offset: 0x0004217C
		internal bool h()
		{
			if (base.Container == null)
			{
				return true;
			}
			IInheritanceService inheritanceService = (IInheritanceService)this.GetService(typeof(IInheritanceService));
			return inheritanceService != null && inheritanceService.GetInheritanceAttribute(this) == InheritanceAttribute.NotInherited;
		}

		// Token: 0x06000A42 RID: 2626 RVA: 0x00043FC0 File Offset: 0x000421C0
		internal bool i()
		{
			if (base.Container == null)
			{
				return true;
			}
			IInheritanceService inheritanceService = (IInheritanceService)this.GetService(typeof(IInheritanceService));
			return inheritanceService != null && inheritanceService.GetInheritanceAttribute(this) != InheritanceAttribute.InheritedReadOnly;
		}

		// Token: 0x170001F6 RID: 502
		// (get) Token: 0x06000A43 RID: 2627 RVA: 0x00044003 File Offset: 0x00042203
		// (set) Token: 0x06000A44 RID: 2628 RVA: 0x0004400B File Offset: 0x0004220B
		[DefaultValue("")]
		[Browsable(false)]
		public string Name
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
				}
			}
		}

		// Token: 0x06000A45 RID: 2629 RVA: 0x00044024 File Offset: 0x00042224
		internal bool a(Shortcut A_1)
		{
			if (!this.Visible)
			{
				return false;
			}
			foreach (object obj in this.Tabs)
			{
				RibbonTab ribbonTab = (RibbonTab)obj;
				if (ribbonTab.a(A_1))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000A46 RID: 2630 RVA: 0x00044090 File Offset: 0x00042290
		internal void j()
		{
			if (this.Site != null && this.Site.Name != null)
			{
				this.Name = this.Site.Name;
			}
		}

		// Token: 0x06000A47 RID: 2631 RVA: 0x000440B8 File Offset: 0x000422B8
		private void k()
		{
			if (this.Site != null)
			{
				if (this.b == null)
				{
					this.b = this.Site.Name;
				}
				if (base.Site.Name != null)
				{
					this.Name = base.Site.Name;
				}
			}
			if (this.Site != null)
			{
				if (this.b == null)
				{
					this.b = this.Site.Name;
				}
				if (base.Site.Name != null)
				{
					this.Name = base.Site.Name;
				}
			}
		}

		// Token: 0x06000A48 RID: 2632 RVA: 0x00044143 File Offset: 0x00042343
		internal void c(bool A_1)
		{
			if (this.Ribbon != null)
			{
				this.Ribbon.f(A_1);
			}
			if (this.b != null)
			{
				this.b.f(A_1);
			}
		}

		// Token: 0x06000A49 RID: 2633 RVA: 0x0004416D File Offset: 0x0004236D
		internal void l()
		{
			if (this.Ribbon != null)
			{
				this.Ribbon.Invalidate(true);
			}
			if (this.b != null)
			{
				this.b.Invalidate(true);
			}
		}

		// Token: 0x06000A4A RID: 2634 RVA: 0x00044198 File Offset: 0x00042398
		internal void m()
		{
			foreach (object obj in this.Controls)
			{
				Control control = (Control)obj;
				control.GotFocus += this.b;
				control.LostFocus += this.c;
				control.DoubleClick += this.a;
				control.Enter += this.b;
				control.Leave += this.c;
			}
		}

		// Token: 0x06000A4B RID: 2635 RVA: 0x00044244 File Offset: 0x00042444
		internal void n()
		{
			foreach (object obj in this.Controls)
			{
				Control control = (Control)obj;
				control.GotFocus -= this.b;
				control.LostFocus -= this.c;
				control.DoubleClick -= this.a;
				control.Enter -= this.b;
				control.Leave -= this.c;
			}
		}

		// Token: 0x06000A4C RID: 2636 RVA: 0x000442F0 File Offset: 0x000424F0
		internal void a(Control A_1)
		{
			if (this.a != null)
			{
				A_1.GotFocus += this.b;
				A_1.LostFocus += this.c;
				A_1.DoubleClick += this.a;
				A_1.Enter += this.b;
				A_1.Leave += this.c;
			}
		}

		// Token: 0x06000A4D RID: 2637 RVA: 0x00044360 File Offset: 0x00042560
		internal void b(Control A_1)
		{
			A_1.GotFocus -= this.b;
			A_1.LostFocus -= this.c;
			A_1.Enter -= this.b;
			A_1.Leave -= this.c;
			A_1.DoubleClick -= this.a;
		}

		// Token: 0x06000A4E RID: 2638 RVA: 0x000443C8 File Offset: 0x000425C8
		private void a(object A_1, EventArgs A_2)
		{
			this.Active = true;
			if (this.Active && this.a != null)
			{
				foreach (object obj in this.a)
				{
					RibbonTab ribbonTab = (RibbonTab)obj;
					if (ribbonTab.Enabled && ribbonTab.Visible)
					{
						this.a.SelectedTab = ribbonTab;
						break;
					}
				}
			}
		}

		// Token: 0x06000A4F RID: 2639 RVA: 0x00044450 File Offset: 0x00042650
		private void b(object A_1, EventArgs A_2)
		{
			this.Active = true;
		}

		// Token: 0x06000A50 RID: 2640 RVA: 0x0004445C File Offset: 0x0004265C
		private void c(object A_1, EventArgs A_2)
		{
			if (this.Active)
			{
				Control control = A_1 as Control;
				if (control != null && !control.ContainsFocus)
				{
					if (this.a != null)
					{
						this.Active = this.a.b(this);
						return;
					}
					this.Active = false;
				}
			}
		}

		// Token: 0x06000A51 RID: 2641 RVA: 0x000444A8 File Offset: 0x000426A8
		private void a(JanusLayoutReader A_1)
		{
			PropertyValue propertyValue = A_1[global::a.a("ᒽᓊᓋᒼᓎᓝ")];
			if (propertyValue != null)
			{
				propertyValue.DeserializeObject(this.a);
				return;
			}
			for (int i = 0; i < this.a.Count; i++)
			{
				this.a[i].Dispose();
				i--;
			}
		}

		// Token: 0x06000A52 RID: 2642 RVA: 0x00044504 File Offset: 0x00042704
		internal int o()
		{
			int num = 0;
			foreach (object obj in this.Tabs)
			{
				RibbonTab ribbonTab = (RibbonTab)obj;
				if (ribbonTab.Visible)
				{
					num++;
				}
			}
			return num;
		}

		// Token: 0x04000597 RID: 1431
		private IContainer a;

		// Token: 0x04000598 RID: 1432
		private string a;

		// Token: 0x04000599 RID: 1433
		private Image a;

		// Token: 0x0400059A RID: 1434
		private Icon a;

		// Token: 0x0400059B RID: 1435
		private int a;

		// Token: 0x0400059C RID: 1436
		private bool a;

		// Token: 0x0400059D RID: 1437
		private int b;

		// Token: 0x0400059E RID: 1438
		private string b;

		// Token: 0x0400059F RID: 1439
		private object a;

		// Token: 0x040005A0 RID: 1440
		internal Ribbon a;

		// Token: 0x040005A1 RID: 1441
		private bool b;

		// Token: 0x040005A2 RID: 1442
		private int c;

		// Token: 0x040005A3 RID: 1443
		private bool c;

		// Token: 0x040005A4 RID: 1444
		private int d = -1;

		// Token: 0x040005A5 RID: 1445
		private CommandMergeType a;

		// Token: 0x040005A6 RID: 1446
		private bool d;

		// Token: 0x040005A7 RID: 1447
		private bool e;

		// Token: 0x040005A8 RID: 1448
		internal RibbonContextualTab a;

		// Token: 0x040005A9 RID: 1449
		private string c;

		// Token: 0x040005AA RID: 1450
		private Color a;

		// Token: 0x040005AB RID: 1451
		private RibbonForegroundStyle a;

		// Token: 0x040005AC RID: 1452
		private string d;

		// Token: 0x040005AD RID: 1453
		private ControlCollection a;

		// Token: 0x040005AE RID: 1454
		private RibbonTabCollection a;

		// Token: 0x040005AF RID: 1455
		internal Ribbon b;

		// Token: 0x040005B0 RID: 1456
		internal Ribbon c;
	}
}
