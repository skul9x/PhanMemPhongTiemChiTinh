using System;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Drawing.Design;
using System.Globalization;
using System.IO;
using System.Xml;
using Janus.Windows.Common;
using Janus.Windows.Common.Layouts;
using Janus.Windows.UI.Design;

namespace Janus.Windows.UI.CommandBars
{
	// Token: 0x020000A3 RID: 163
	[DesignerSerializer(typeof(UICommandBarsLayoutSerializer), typeof(CodeDomSerializer))]
	[TypeConverter(typeof(UICommandBarsLayoutConverter))]
	public class UICommandBarsLayout : ICloneable, IJanusLayout, IJanusXmlLayoutsSupport
	{
		// Token: 0x06001202 RID: 4610 RVA: 0x0006CFF0 File Offset: 0x0006B1F0
		public static UICommandBarsLayout FromStream(Stream stream)
		{
			UICommandBarsLayout uicommandBarsLayout = new UICommandBarsLayout();
			uicommandBarsLayout.a(stream);
			return uicommandBarsLayout;
		}

		// Token: 0x06001203 RID: 4611 RVA: 0x0006D00C File Offset: 0x0006B20C
		public static UICommandBarsLayout FromXMLString(string xmlString)
		{
			UICommandBarsLayout uicommandBarsLayout = new UICommandBarsLayout();
			JanusLayoutReader janusLayoutReader = JanusLayoutReader.FromString(xmlString);
			PropertyValue propertyValue = janusLayoutReader[global::a.a("ᒾᒲᒬᓘᓖᓖᓊᓗᓍᒫᓊᓛᓜᒵᓊᓢᓘᓞᓝ")];
			if (propertyValue == null)
			{
				throw new ArgumentException(global::a.a("ᒲᓗᓟᓊᓕᓒᓍᒉᓡᓖᓕᒉᓜᓝᓛᓒᓗᓐ"));
			}
			propertyValue.DeserializeObject(uicommandBarsLayout);
			return uicommandBarsLayout;
		}

		// Token: 0x06001204 RID: 4612 RVA: 0x0006D054 File Offset: 0x0006B254
		public static UICommandBarsLayout FromXMLReader(XmlReader xmlReader)
		{
			UICommandBarsLayout uicommandBarsLayout = new UICommandBarsLayout();
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.Load(xmlReader);
			JanusLayoutReader janusLayoutReader = JanusLayoutReader.FromParentNode(xmlDocument);
			PropertyValue propertyValue = janusLayoutReader[global::a.a("ᒾᒲᒬᓘᓖᓖᓊᓗᓍᒫᓊᓛᓜᒵᓊᓢᓘᓞᓝ")];
			if (propertyValue == null)
			{
				throw new ArgumentException(global::a.a("ᒲᓗᓟᓊᓕᓒᓍᒉᓡᓖᓕ"));
			}
			propertyValue.DeserializeObject(uicommandBarsLayout);
			return uicommandBarsLayout;
		}

		// Token: 0x06001205 RID: 4613 RVA: 0x0006D0A8 File Offset: 0x0006B2A8
		public UICommandBarsLayout()
		{
			this.b = new UICommandBarsLayoutCollection(this);
			this.a = new JanusLayoutReferenceCollection();
			this.a = new JanusCustomPropertyCollection();
		}

		// Token: 0x06001206 RID: 4614 RVA: 0x0006D10D File Offset: 0x0006B30D
		internal UICommandManager a()
		{
			return this.a;
		}

		// Token: 0x06001207 RID: 4615 RVA: 0x0006D115 File Offset: 0x0006B315
		internal void a(UICommandManager A_1)
		{
			if (this.a != A_1)
			{
				if (A_1 == null)
				{
					this.a = false;
				}
				this.a = A_1;
				if (this.a != null)
				{
					this.a = true;
				}
			}
		}

		// Token: 0x170002E6 RID: 742
		// (get) Token: 0x06001208 RID: 4616 RVA: 0x0006D140 File Offset: 0x0006B340
		// (set) Token: 0x06001209 RID: 4617 RVA: 0x0006D148 File Offset: 0x0006B348
		[Description("Represents the key used to identify the layout in a collection")]
		[DefaultValue("")]
		public string Key
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					if (this.a != null && string.Compare(this.a, value, true, CultureInfo.InvariantCulture) != 0 && this.a.Contains(value))
					{
						throw new InvalidOperationException(global::a.a("ᒽᓑᓎᓛᓎᒉᓒᓜᒉᓊᓕᓛᓎᓊᓍᓢᒉᓊᓗᓘᓝᓑᓎᓛᒉᓘᓋᓓᓎᓌᓝᒉᓒᓗᒉᓝᓑᓎᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒉᓠᓒᓝᓑᒉᓝᓑᓒᓜᒉᓔᓎᓢᒗ"));
					}
					this.a = value;
				}
			}
		}

		// Token: 0x170002E7 RID: 743
		// (get) Token: 0x0600120A RID: 4618 RVA: 0x0006D1A4 File Offset: 0x0006B3A4
		// (set) Token: 0x0600120B RID: 4619 RVA: 0x0006D1AC File Offset: 0x0006B3AC
		[DefaultValue(null)]
		[Editor(typeof(ObjectTypeEditor), typeof(UITypeEditor))]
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

		// Token: 0x170002E8 RID: 744
		// (get) Token: 0x0600120C RID: 4620 RVA: 0x0006D1B5 File Offset: 0x0006B3B5
		public JanusCustomPropertyCollection CustomProperties
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170002E9 RID: 745
		// (get) Token: 0x0600120D RID: 4621 RVA: 0x0006D1BD File Offset: 0x0006B3BD
		// (set) Token: 0x0600120E RID: 4622 RVA: 0x0006D1C5 File Offset: 0x0006B3C5
		[DefaultValue("")]
		[Localizable(true)]
		[Browsable(false)]
		public string LayoutString
		{
			get
			{
				return this.b;
			}
			set
			{
				this.b = value;
			}
		}

		// Token: 0x170002EA RID: 746
		// (get) Token: 0x0600120F RID: 4623 RVA: 0x0006D1CE File Offset: 0x0006B3CE
		// (set) Token: 0x06001210 RID: 4624 RVA: 0x0006D1F0 File Offset: 0x0006B3F0
		[DefaultValue(false)]
		public bool IsCurrentLayout
		{
			get
			{
				if (this.b() != null)
				{
					return this.b().CurrentLayout == this;
				}
				return this.a;
			}
			set
			{
				if (this.a == null)
				{
					this.a = value;
					return;
				}
				if (value)
				{
					this.a.a().CurrentLayout = this;
					return;
				}
				this.a.a().CurrentLayout = null;
			}
		}

		// Token: 0x06001211 RID: 4625 RVA: 0x0006D228 File Offset: 0x0006B428
		internal UICommandBarsLayout a()
		{
			if (this.ParentLayout == null)
			{
				return this;
			}
			JanusLayoutMerger janusLayoutMerger = new JanusLayoutMerger();
			UICommandBarsLayout parentLayout = this.ParentLayout.a();
			UICommandBarsLayout uicommandBarsLayout = new UICommandBarsLayout();
			janusLayoutMerger.MergeLayouts(uicommandBarsLayout, parentLayout, this);
			return uicommandBarsLayout;
		}

		// Token: 0x06001212 RID: 4626 RVA: 0x0006D261 File Offset: 0x0006B461
		internal UICommandManager b()
		{
			if (this.a != null)
			{
				return this.a.a();
			}
			return null;
		}

		// Token: 0x170002EB RID: 747
		// (get) Token: 0x06001213 RID: 4627 RVA: 0x0006D278 File Offset: 0x0006B478
		[Browsable(false)]
		public UICommandBarsLayout ParentLayout
		{
			get
			{
				if (this.a != null)
				{
					return this.a.a();
				}
				return null;
			}
		}

		// Token: 0x06001214 RID: 4628 RVA: 0x0006D28F File Offset: 0x0006B48F
		internal UICommandBarsLayoutCollection a()
		{
			return this.a;
		}

		// Token: 0x06001215 RID: 4629 RVA: 0x0006D297 File Offset: 0x0006B497
		internal void a(UICommandBarsLayoutCollection A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06001216 RID: 4630 RVA: 0x0006D2A0 File Offset: 0x0006B4A0
		public void Update()
		{
			if (this.a != null)
			{
				if (this.ParentLayout == null)
				{
					UICommandBarsLayout layout = this.a.GetLayout();
					this.b = layout.b;
					this.a = layout.a;
					this.b = false;
					return;
				}
				JanusLayoutMerger janusLayoutMerger = new JanusLayoutMerger();
				UICommandBarsLayout layout2 = this.a.GetLayout();
				janusLayoutMerger.CreateIncrementalLayout(this, this.ParentLayout.a(), layout2);
				this.b = false;
			}
		}

		// Token: 0x06001217 RID: 4631 RVA: 0x0006D318 File Offset: 0x0006B518
		public void Save(Stream stream)
		{
			JanusLayoutWriter janusLayoutWriter = new JanusLayoutWriter(new PropertyValue(global::a.a("ᒾᒲᒬᓘᓖᓖᓊᓗᓍᒫᓊᓛᓜᒵᓊᓢᓘᓞᓝ"), this)
			{
				LayoutType = global::a.a("ᒳᓊᓗᓞᓜᒗᓀᓒᓗᓍᓘᓠᓜᒗᒾᒲᒗᒬᓘᓖᓖᓊᓗᓍᒫᓊᓛᓜᒗᒾᒲᒬᓘᓖᓖᓊᓗᓍᒶᓊᓗᓊᓐᓎᓛ")
			}, true);
			janusLayoutWriter.FillStream(stream);
		}

		// Token: 0x06001218 RID: 4632 RVA: 0x0006D358 File Offset: 0x0006B558
		public void Save(XmlWriter xmlWriter)
		{
			JanusLayoutWriter janusLayoutWriter = new JanusLayoutWriter(new PropertyValue(global::a.a("ᒾᒲᒬᓘᓖᓖᓊᓗᓍᒫᓊᓛᓜᒵᓊᓢᓘᓞᓝ"), this)
			{
				LayoutType = global::a.a("ᒳᓊᓗᓞᓜᒗᓀᓒᓗᓍᓘᓠᓜᒗᒾᒲᒗᒬᓘᓖᓖᓊᓗᓍᒫᓊᓛᓜᒗᒾᒲᒬᓘᓖᓖᓊᓗᓍᒶᓊᓗᓊᓐᓎᓛ")
			}, false);
			xmlWriter.WriteRaw(janusLayoutWriter.ToString());
		}

		// Token: 0x06001219 RID: 4633 RVA: 0x0006D39C File Offset: 0x0006B59C
		public string GetXmlString()
		{
			JanusLayoutWriter janusLayoutWriter = new JanusLayoutWriter(new PropertyValue(global::a.a("ᒾᒲᒬᓘᓖᓖᓊᓗᓍᒫᓊᓛᓜᒵᓊᓢᓘᓞᓝ"), this)
			{
				LayoutType = global::a.a("ᒳᓊᓗᓞᓜᒗᓀᓒᓗᓍᓘᓠᓜᒗᒾᒲᒗᒬᓘᓖᓖᓊᓗᓍᒫᓊᓛᓜᒗᒾᒲᒬᓘᓖᓖᓊᓗᓍᒶᓊᓗᓊᓐᓎᓛ")
			}, false);
			return janusLayoutWriter.ToString();
		}

		// Token: 0x0600121A RID: 4634 RVA: 0x0006D3D8 File Offset: 0x0006B5D8
		private void a(Stream A_1)
		{
			JanusLayoutReader janusLayoutReader = JanusLayoutReader.FromStream(A_1);
			if (janusLayoutReader[global::a.a("ᒾᒲᒬᓘᓖᓖᓊᓗᓍᒫᓊᓛᓜᒵᓊᓢᓘᓞᓝ")] == null)
			{
				throw new ArgumentException(global::a.a("ᒼᓝᓛᓎᓊᓖᒉᓏᓘᓛᓖᓊᓝᒉᓒᓜᒉᓗᓘᓝᒉᓛᓎᓌᓘᓐᓗᓒᓣᓊᓋᓕᓎ"));
			}
			janusLayoutReader.DeserializeObject(global::a.a("ᒾᒲᒬᓘᓖᓖᓊᓗᓍᒫᓊᓛᓜᒵᓊᓢᓘᓞᓝ"), this);
		}

		// Token: 0x0600121B RID: 4635 RVA: 0x0006D424 File Offset: 0x0006B624
		public object Clone()
		{
			UICommandBarsLayout uicommandBarsLayout = new UICommandBarsLayout();
			uicommandBarsLayout.a = this.a;
			uicommandBarsLayout.b = this.b;
			foreach (object obj in this.a)
			{
				JanusLayoutReference reference = (JanusLayoutReference)obj;
				uicommandBarsLayout.LayoutReferences.Add(reference);
			}
			uicommandBarsLayout.a = this.a;
			uicommandBarsLayout.c = this.c;
			return uicommandBarsLayout;
		}

		// Token: 0x0600121C RID: 4636 RVA: 0x0006D4BC File Offset: 0x0006B6BC
		public UICommandBarsLayout CloneLayout(bool includeChildren)
		{
			UICommandBarsLayout uicommandBarsLayout = (UICommandBarsLayout)this.Clone();
			if (includeChildren)
			{
				foreach (object obj in this.b)
				{
					UICommandBarsLayout uicommandBarsLayout2 = (UICommandBarsLayout)obj;
					uicommandBarsLayout.b.Add(uicommandBarsLayout2.CloneLayout(true));
				}
			}
			return uicommandBarsLayout;
		}

		// Token: 0x0600121D RID: 4637 RVA: 0x0006D530 File Offset: 0x0006B730
		public bool IsDirty()
		{
			if (this.a == null)
			{
				return false;
			}
			if (this.b)
			{
				return true;
			}
			UICommandBarsLayout layout = this.a.GetLayout();
			return !layout.a(this.a());
		}

		// Token: 0x0600121E RID: 4638 RVA: 0x0006D56E File Offset: 0x0006B76E
		private bool a(UICommandBarsLayout A_1)
		{
			return !(A_1.b != this.b) && A_1.LayoutReferences.Count <= 0 && this.LayoutReferences.Count <= 0;
		}

		// Token: 0x170002EC RID: 748
		// (get) Token: 0x0600121F RID: 4639 RVA: 0x0006D5A4 File Offset: 0x0006B7A4
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170002ED RID: 749
		// (get) Token: 0x06001220 RID: 4640 RVA: 0x0006D5AC File Offset: 0x0006B7AC
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06001221 RID: 4641 RVA: 0x0006D5B0 File Offset: 0x0006B7B0
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader reader)
		{
			this.a = (string)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒴᓎᓢ"), typeof(string), global::a.a(""));
			this.a.Clear();
			reader.DeserializeObject(global::a.a("ᒵᓊᓢᓘᓞᓝᒻᓎᓏᓎᓛᓎᓗᓌᓎᓜ"), this.a);
			this.a = (bool)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒲᓜᒬᓞᓛᓛᓎᓗᓝᒵᓊᓢᓘᓞᓝ"), typeof(bool), false);
			this.c = (string)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒭᓎᓜᓌᓛᓒᓙᓝᓒᓘᓗ"), typeof(string), global::a.a(""));
			reader.DeserializeObject(global::a.a("ᒬᓑᓒᓕᓍᒵᓊᓢᓘᓞᓝ"), this.b);
			PropertyValue propertyValue = reader[global::a.a("ᒬᓞᓜᓝᓘᓖᒹᓛᓘᓙᓎᓛᓝᓒᓎᓜ")];
			if (propertyValue != null)
			{
				propertyValue.DeserializeObject(this.a);
			}
			else
			{
				this.a.Clear();
			}
			string text = (string)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒽᓊᓐ"), typeof(string), null);
			if (text != null)
			{
				string text2 = (string)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒽᓊᓐᒽᓢᓙᓎᒷᓊᓖᓎ"), typeof(string), null);
				if (text2 == null)
				{
					this.a = text;
				}
				else
				{
					try
					{
						PropertyValue.ConvertValue(text, Type.GetType(text2));
					}
					catch
					{
						this.a = text;
					}
				}
			}
			this.b = ((RawXML)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒵᓊᓢᓘᓞᓝᒼᓝᓛᓒᓗᓐ"), typeof(RawXML), new RawXML(global::a.a("")))).XML;
		}

		// Token: 0x06001222 RID: 4642 RVA: 0x0006D768 File Offset: 0x0006B968
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter writer)
		{
			if (this.a != global::a.a(""))
			{
				writer.AddValue(global::a.a("ᒴᓎᓢ"), this.a);
			}
			if (this.a.Count > 0)
			{
				writer.AddValue(global::a.a("ᒵᓊᓢᓘᓞᓝᒻᓎᓏᓎᓛᓎᓗᓌᓎᓜ"), this.a);
			}
			if (this.c != global::a.a(""))
			{
				writer.AddValue(global::a.a("ᒭᓎᓜᓌᓛᓒᓙᓝᓒᓘᓗ"), this.c);
			}
			if (this.b.Count > 0)
			{
				writer.AddValue(global::a.a("ᒬᓑᓒᓕᓍᒵᓊᓢᓘᓞᓝ"), this.b);
			}
			if (this.b != global::a.a(""))
			{
				writer.AddValue(global::a.a("ᒵᓊᓢᓘᓞᓝᒼᓝᓛᓒᓗᓐ"), new RawXML(this.b));
			}
			if (this.a)
			{
				writer.AddValue(global::a.a("ᒲᓜᒬᓞᓛᓛᓎᓗᓝᒵᓊᓢᓘᓞᓝ"), this.a);
			}
			if (this.a.Count > 0)
			{
				writer.AddValue(global::a.a("ᒬᓞᓜᓝᓘᓖᒹᓛᓘᓙᓎᓛᓝᓒᓎᓜ"), this.a);
			}
			if (this.a != null)
			{
				if (!(this.a is string))
				{
					writer.AddValue(global::a.a("ᒽᓊᓐᒽᓢᓙᓎᒷᓊᓖᓎ"), this.a.GetType().FullName);
				}
				writer.AddValue(global::a.a("ᒽᓊᓐ"), this.a);
			}
		}

		// Token: 0x170002EE RID: 750
		// (get) Token: 0x06001223 RID: 4643 RVA: 0x0006D8E0 File Offset: 0x0006BAE0
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170002EF RID: 751
		// (get) Token: 0x06001224 RID: 4644 RVA: 0x0006D8E4 File Offset: 0x0006BAE4
		string IJanusLayout.DesignTimeName
		{
			get
			{
				if (this.a() == null)
				{
					return global::a.a("ᒭᓎᓜᓒᓐᓗᒽᓒᓖᓎᒵᓊᓢᓘᓞᓝ");
				}
				if (this.ParentLayout == null)
				{
					return global::a.a("ᒵᓊᓢᓘᓞᓝᓈ") + this.a().IndexOf(this).ToString();
				}
				return this.a().IndexOf(this).ToString();
			}
		}

		// Token: 0x170002F0 RID: 752
		// (get) Token: 0x06001225 RID: 4645 RVA: 0x0006D944 File Offset: 0x0006BB44
		object IJanusLayout.Owner
		{
			get
			{
				if (this.ParentLayout != null)
				{
					return this.ParentLayout;
				}
				if (this.a() == null)
				{
					return null;
				}
				return this.a().CommandManager;
			}
		}

		// Token: 0x170002F1 RID: 753
		// (get) Token: 0x06001226 RID: 4646 RVA: 0x0006D96A File Offset: 0x0006BB6A
		// (set) Token: 0x06001227 RID: 4647 RVA: 0x0006D972 File Offset: 0x0006BB72
		[Description("Represents a string that can be used to store an informational description in the layout.")]
		[DefaultValue("")]
		public string Description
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

		// Token: 0x170002F2 RID: 754
		// (get) Token: 0x06001228 RID: 4648 RVA: 0x0006D97B File Offset: 0x0006BB7B
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public JanusLayoutReferenceCollection LayoutReferences
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170002F3 RID: 755
		// (get) Token: 0x06001229 RID: 4649 RVA: 0x0006D983 File Offset: 0x0006BB83
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Browsable(false)]
		public UICommandBarsLayoutCollection ChildLayouts
		{
			get
			{
				return this.b;
			}
		}

		// Token: 0x0600122A RID: 4650 RVA: 0x0006D98C File Offset: 0x0006BB8C
		internal void a()
		{
			if (this.ParentLayout != null && (this.b == global::a.a("") || !JanusLayoutMerger.IsIncrementalLayout(this.b)))
			{
				JanusLayoutMerger janusLayoutMerger = new JanusLayoutMerger();
				janusLayoutMerger.CreateIncrementalLayout(this, this.ParentLayout.a(), this);
			}
		}

		// Token: 0x0600122B RID: 4651 RVA: 0x0006D9E0 File Offset: 0x0006BBE0
		internal UICommandBarsLayout b()
		{
			if (this.a)
			{
				return this;
			}
			foreach (object obj in this.b)
			{
				UICommandBarsLayout uicommandBarsLayout = (UICommandBarsLayout)obj;
				UICommandBarsLayout uicommandBarsLayout2 = uicommandBarsLayout.b();
				if (uicommandBarsLayout2 != null)
				{
					return uicommandBarsLayout2;
				}
			}
			return null;
		}

		// Token: 0x0600122C RID: 4652 RVA: 0x0006DA50 File Offset: 0x0006BC50
		internal bool a()
		{
			return !JanusLayoutMerger.IsIncrementalLayout(this.b) || (this.ParentLayout != null && this.ParentLayout.a());
		}

		// Token: 0x170002F4 RID: 756
		// (get) Token: 0x0600122D RID: 4653 RVA: 0x0006DA76 File Offset: 0x0006BC76
		[Browsable(false)]
		public bool StandAlone
		{
			get
			{
				return !(this.b != global::a.a("")) || !JanusLayoutMerger.IsIncrementalLayout(this.b);
			}
		}

		// Token: 0x0600122E RID: 4654 RVA: 0x0006DAA0 File Offset: 0x0006BCA0
		public UICommandBarsLayout ConvertToStandAlone()
		{
			if (this.StandAlone)
			{
				return this.CloneLayout(false);
			}
			UICommandBarsLayout uicommandBarsLayout = this.a();
			uicommandBarsLayout.a = false;
			uicommandBarsLayout.a = this.a;
			uicommandBarsLayout.a = this.a;
			uicommandBarsLayout.c = this.c;
			return uicommandBarsLayout;
		}

		// Token: 0x04000704 RID: 1796
		private UICommandManager a;

		// Token: 0x04000705 RID: 1797
		private string a = global::a.a("");

		// Token: 0x04000706 RID: 1798
		private object a;

		// Token: 0x04000707 RID: 1799
		private JanusCustomPropertyCollection a;

		// Token: 0x04000708 RID: 1800
		private string b = global::a.a("");

		// Token: 0x04000709 RID: 1801
		internal bool a;

		// Token: 0x0400070A RID: 1802
		private UICommandBarsLayoutCollection a;

		// Token: 0x0400070B RID: 1803
		private bool b;

		// Token: 0x0400070C RID: 1804
		private string c = global::a.a("");

		// Token: 0x0400070D RID: 1805
		private JanusLayoutReferenceCollection a;

		// Token: 0x0400070E RID: 1806
		private UICommandBarsLayoutCollection b;
	}
}
