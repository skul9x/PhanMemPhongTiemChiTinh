using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Windows.Forms;
using Janus.Windows.Common;
using Janus.Windows.Common.Design;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.Ribbon
{
	// Token: 0x02000092 RID: 146
	[TypeConverter("System.ComponentModel.ExpandableObjectConverter")]
	public class ControlBoxMenu : IJanusXmlLayoutsSupport, IImageListProvider
	{
		// Token: 0x06000CCC RID: 3276 RVA: 0x00053F94 File Offset: 0x00052194
		internal ControlBoxMenu(Ribbon ribbon)
		{
			this.a = ribbon;
			this.a = new CommandCollection(this.a, false);
			this.b = new CommandCollection(this.a, false);
			this.c = new CommandCollection(this.a, false);
			this.a = -1;
			this.b = -1;
			this.a = new SuperTipSettings();
			this.a.ImageListProvider = this;
			this.a = global::a.a("");
		}

		// Token: 0x17000249 RID: 585
		// (get) Token: 0x06000CCD RID: 3277 RVA: 0x00054019 File Offset: 0x00052219
		[Browsable(false)]
		public Ribbon Ribbon
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x1700024A RID: 586
		// (get) Token: 0x06000CCE RID: 3278 RVA: 0x00054021 File Offset: 0x00052221
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Browsable(false)]
		public CommandCollection LeftCommands
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x1700024B RID: 587
		// (get) Token: 0x06000CCF RID: 3279 RVA: 0x00054029 File Offset: 0x00052229
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public CommandCollection RightCommands
		{
			get
			{
				return this.b;
			}
		}

		// Token: 0x1700024C RID: 588
		// (get) Token: 0x06000CD0 RID: 3280 RVA: 0x00054031 File Offset: 0x00052231
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public CommandCollection BottomCommands
		{
			get
			{
				return this.c;
			}
		}

		// Token: 0x1700024D RID: 589
		// (get) Token: 0x06000CD1 RID: 3281 RVA: 0x00054039 File Offset: 0x00052239
		// (set) Token: 0x06000CD2 RID: 3282 RVA: 0x00054041 File Offset: 0x00052241
		[Description("Represents the letter to press after the Alt key to activate the command.")]
		[DefaultValue("")]
		public string KeyTip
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
				}
			}
		}

		// Token: 0x1700024E RID: 590
		// (get) Token: 0x06000CD3 RID: 3283 RVA: 0x0005406B File Offset: 0x0005226B
		// (set) Token: 0x06000CD4 RID: 3284 RVA: 0x00054073 File Offset: 0x00052273
		[Description("Specifies the width of the left panel.")]
		[DefaultValue(-1)]
		public int LeftPanelWidth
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

		// Token: 0x1700024F RID: 591
		// (get) Token: 0x06000CD5 RID: 3285 RVA: 0x00054085 File Offset: 0x00052285
		// (set) Token: 0x06000CD6 RID: 3286 RVA: 0x0005408D File Offset: 0x0005228D
		[Description("Specifies the width of the right panel.")]
		[DefaultValue(-1)]
		public int RightPanelWidth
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
				}
			}
		}

		// Token: 0x17000250 RID: 592
		// (get) Token: 0x06000CD7 RID: 3287 RVA: 0x0005409F File Offset: 0x0005229F
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[TypeConverter(typeof(SuperTipSettingsConverter))]
		[Description("Represents the settings used to customize the supertip of the ControlBox's button.")]
		[Editor(typeof(SuperTipSettingsEditor), typeof(UITypeEditor))]
		public SuperTipSettings SuperTipSettings
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x06000CD8 RID: 3288 RVA: 0x000540A8 File Offset: 0x000522A8
		internal void a(CommandBase A_1)
		{
			if (this.a.Contains(A_1))
			{
				this.a.Remove(A_1);
			}
			if (this.b.Contains(A_1))
			{
				this.b.Remove(A_1);
			}
			if (this.c.Contains(A_1))
			{
				this.c.Remove(A_1);
			}
		}

		// Token: 0x17000251 RID: 593
		// (get) Token: 0x06000CD9 RID: 3289 RVA: 0x00054103 File Offset: 0x00052303
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06000CDA RID: 3290 RVA: 0x00054108 File Offset: 0x00052308
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader reader)
		{
			this.a = (int)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒵᓎᓏᓝᒹᓊᓗᓎᓕᓀᓒᓍᓝᓑ"), typeof(int), -1);
			this.b = (int)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒻᓒᓐᓑᓝᒹᓊᓗᓎᓕᓀᓒᓍᓝᓑ"), typeof(int), -1);
			this.a = (string)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒴᓎᓢᒽᓒᓙ"), typeof(string), global::a.a(""));
			PropertyValue propertyValue = reader[global::a.a("ᒼᓞᓙᓎᓛᒽᓒᓙᒼᓎᓝᓝᓒᓗᓐᓜ")];
			if (propertyValue != null)
			{
				propertyValue.DeserializeObject(this.SuperTipSettings);
			}
			else
			{
				this.a = new SuperTipSettings();
				this.a.ImageListProvider = this;
			}
			propertyValue = reader[global::a.a("ᒵᓎᓏᓝᒬᓘᓖᓖᓊᓗᓍᓜ")];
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
			propertyValue = reader[global::a.a("ᒻᓒᓐᓑᓝᒬᓘᓖᓖᓊᓗᓍᓜ")];
			if (propertyValue != null)
			{
				propertyValue.DeserializeObject(this.b);
			}
			else
			{
				for (int j = 0; j < this.b.Count; j++)
				{
					this.b[j].Dispose();
					j--;
				}
			}
			propertyValue = reader[global::a.a("ᒫᓘᓝᓝᓘᓖᒬᓘᓖᓖᓊᓗᓍᓜ")];
			if (propertyValue != null)
			{
				propertyValue.DeserializeObject(this.c);
				return;
			}
			for (int k = 0; k < this.c.Count; k++)
			{
				this.c[k].Dispose();
				k--;
			}
		}

		// Token: 0x17000252 RID: 594
		// (get) Token: 0x06000CDB RID: 3291 RVA: 0x000542B9 File Offset: 0x000524B9
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000253 RID: 595
		// (get) Token: 0x06000CDC RID: 3292 RVA: 0x000542BC File Offset: 0x000524BC
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000CDD RID: 3293 RVA: 0x000542C0 File Offset: 0x000524C0
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter writer)
		{
			if (this.a != null && !this.a.IsEmpty)
			{
				writer.AddValue(global::a.a("ᒼᓞᓙᓎᓛᒽᓒᓙᒼᓎᓝᓝᓒᓗᓐᓜ"), this.a);
			}
			if (this.a.Length > 0)
			{
				writer.AddValue(global::a.a("ᒴᓎᓢᒽᓒᓙ"), this.a);
			}
			if (this.a != null && this.a.Count > 0)
			{
				writer.AddValue(global::a.a("ᒵᓎᓏᓝᒬᓘᓖᓖᓊᓗᓍᓜ"), this.a);
			}
			if (this.b != null && this.b.Count > 0)
			{
				writer.AddValue(global::a.a("ᒻᓒᓐᓑᓝᒬᓘᓖᓖᓊᓗᓍᓜ"), this.b);
			}
			if (this.c != null && this.c.Count > 0)
			{
				writer.AddValue(global::a.a("ᒫᓘᓝᓝᓘᓖᒬᓘᓖᓖᓊᓗᓍᓜ"), this.c);
			}
			if (this.a != -1)
			{
				writer.AddValue(global::a.a("ᒵᓎᓏᓝᒹᓊᓗᓎᓕᓀᓒᓍᓝᓑ"), this.a);
			}
			if (this.b != -1)
			{
				writer.AddValue(global::a.a("ᒻᓒᓐᓑᓝᒹᓊᓗᓎᓕᓀᓒᓍᓝᓑ"), this.b);
			}
		}

		// Token: 0x17000254 RID: 596
		// (get) Token: 0x06000CDE RID: 3294 RVA: 0x000543E8 File Offset: 0x000525E8
		ImageList IImageListProvider.ImageList
		{
			get
			{
				if (this.Ribbon != null)
				{
					return this.Ribbon.ImageList;
				}
				return null;
			}
		}

		// Token: 0x0400068C RID: 1676
		private CommandCollection a;

		// Token: 0x0400068D RID: 1677
		private CommandCollection b;

		// Token: 0x0400068E RID: 1678
		private CommandCollection c;

		// Token: 0x0400068F RID: 1679
		private Ribbon a;

		// Token: 0x04000690 RID: 1680
		private SuperTipSettings a;

		// Token: 0x04000691 RID: 1681
		private string a;

		// Token: 0x04000692 RID: 1682
		private int a;

		// Token: 0x04000693 RID: 1683
		private int b;
	}
}
