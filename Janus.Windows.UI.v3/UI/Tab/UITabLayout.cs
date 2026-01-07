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

namespace Janus.Windows.UI.Tab
{
	// Token: 0x020000A5 RID: 165
	[TypeConverter(typeof(UITabLayoutConverter))]
	[DesignerSerializer(typeof(UITabLayoutSerializer), typeof(CodeDomSerializer))]
	public class UITabLayout : ICloneable, IJanusLayout, IJanusXmlLayoutsSupport
	{
		// Token: 0x06001246 RID: 4678 RVA: 0x0006DF64 File Offset: 0x0006C164
		public static UITabLayout FromStream(Stream stream)
		{
			UITabLayout uitabLayout = new UITabLayout();
			uitabLayout.a(stream);
			return uitabLayout;
		}

		// Token: 0x06001247 RID: 4679 RVA: 0x0006DF80 File Offset: 0x0006C180
		public static UITabLayout FromXMLString(string xmlString)
		{
			UITabLayout uitabLayout = new UITabLayout();
			JanusLayoutReader janusLayoutReader = JanusLayoutReader.FromString(xmlString);
			PropertyValue propertyValue = janusLayoutReader[global::a.a("ᒾᒲᒽᓊᓋᒵᓊᓢᓘᓞᓝ")];
			if (propertyValue == null)
			{
				throw new ArgumentException(global::a.a("ᒲᓗᓟᓊᓕᓒᓍᒉᓡᓖᓕᒉᓜᓝᓛᓒᓗᓐ"));
			}
			propertyValue.DeserializeObject(uitabLayout);
			return uitabLayout;
		}

		// Token: 0x06001248 RID: 4680 RVA: 0x0006DFC8 File Offset: 0x0006C1C8
		public static UITabLayout FromXMLReader(XmlReader xmlReader)
		{
			UITabLayout uitabLayout = new UITabLayout();
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.Load(xmlReader);
			JanusLayoutReader janusLayoutReader = JanusLayoutReader.FromParentNode(xmlDocument);
			PropertyValue propertyValue = janusLayoutReader[global::a.a("ᒾᒲᒽᓊᓋᒵᓊᓢᓘᓞᓝ")];
			if (propertyValue == null)
			{
				throw new ArgumentException(global::a.a("ᒲᓗᓟᓊᓕᓒᓍᒉᓡᓖᓕ"));
			}
			propertyValue.DeserializeObject(uitabLayout);
			return uitabLayout;
		}

		// Token: 0x06001249 RID: 4681 RVA: 0x0006E01C File Offset: 0x0006C21C
		public UITabLayout()
		{
			this.b = new UITabLayoutCollection(this);
			this.a = new JanusLayoutReferenceCollection();
			this.a = new JanusCustomPropertyCollection();
		}

		// Token: 0x0600124A RID: 4682 RVA: 0x0006E081 File Offset: 0x0006C281
		internal UITab a()
		{
			return this.a;
		}

		// Token: 0x0600124B RID: 4683 RVA: 0x0006E089 File Offset: 0x0006C289
		internal void a(UITab A_1)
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

		// Token: 0x170002FB RID: 763
		// (get) Token: 0x0600124C RID: 4684 RVA: 0x0006E0B4 File Offset: 0x0006C2B4
		// (set) Token: 0x0600124D RID: 4685 RVA: 0x0006E0BC File Offset: 0x0006C2BC
		[DefaultValue("")]
		[Description("Represents the key used to identify the layout in a collection")]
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

		// Token: 0x170002FC RID: 764
		// (get) Token: 0x0600124E RID: 4686 RVA: 0x0006E118 File Offset: 0x0006C318
		// (set) Token: 0x0600124F RID: 4687 RVA: 0x0006E120 File Offset: 0x0006C320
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

		// Token: 0x170002FD RID: 765
		// (get) Token: 0x06001250 RID: 4688 RVA: 0x0006E129 File Offset: 0x0006C329
		public JanusCustomPropertyCollection CustomProperties
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170002FE RID: 766
		// (get) Token: 0x06001251 RID: 4689 RVA: 0x0006E131 File Offset: 0x0006C331
		// (set) Token: 0x06001252 RID: 4690 RVA: 0x0006E139 File Offset: 0x0006C339
		[Browsable(false)]
		[DefaultValue("")]
		[Localizable(true)]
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

		// Token: 0x170002FF RID: 767
		// (get) Token: 0x06001253 RID: 4691 RVA: 0x0006E142 File Offset: 0x0006C342
		// (set) Token: 0x06001254 RID: 4692 RVA: 0x0006E164 File Offset: 0x0006C364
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

		// Token: 0x06001255 RID: 4693 RVA: 0x0006E19C File Offset: 0x0006C39C
		internal UITabLayout a()
		{
			if (this.ParentLayout == null)
			{
				return this;
			}
			JanusLayoutMerger janusLayoutMerger = new JanusLayoutMerger();
			UITabLayout parentLayout = this.ParentLayout.a();
			UITabLayout uitabLayout = new UITabLayout();
			janusLayoutMerger.MergeLayouts(uitabLayout, parentLayout, this);
			return uitabLayout;
		}

		// Token: 0x06001256 RID: 4694 RVA: 0x0006E1D5 File Offset: 0x0006C3D5
		internal UITab b()
		{
			if (this.a != null)
			{
				return this.a.a();
			}
			return null;
		}

		// Token: 0x17000300 RID: 768
		// (get) Token: 0x06001257 RID: 4695 RVA: 0x0006E1EC File Offset: 0x0006C3EC
		[Browsable(false)]
		public UITabLayout ParentLayout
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

		// Token: 0x06001258 RID: 4696 RVA: 0x0006E203 File Offset: 0x0006C403
		internal UITabLayoutCollection a()
		{
			return this.a;
		}

		// Token: 0x06001259 RID: 4697 RVA: 0x0006E20B File Offset: 0x0006C40B
		internal void a(UITabLayoutCollection A_1)
		{
			this.a = A_1;
		}

		// Token: 0x0600125A RID: 4698 RVA: 0x0006E214 File Offset: 0x0006C414
		public void Update()
		{
			if (this.a != null)
			{
				if (this.ParentLayout == null)
				{
					UITabLayout layout = this.a.GetLayout();
					this.b = layout.b;
					this.a = layout.a;
					this.b = false;
					return;
				}
				JanusLayoutMerger janusLayoutMerger = new JanusLayoutMerger();
				UITabLayout layout2 = this.a.GetLayout();
				janusLayoutMerger.CreateIncrementalLayout(this, this.ParentLayout.a(), layout2);
				this.b = false;
			}
		}

		// Token: 0x0600125B RID: 4699 RVA: 0x0006E28C File Offset: 0x0006C48C
		public void Save(Stream stream)
		{
			JanusLayoutWriter janusLayoutWriter = new JanusLayoutWriter(new PropertyValue(global::a.a("ᒾᒲᒽᓊᓋᒵᓊᓢᓘᓞᓝ"), this)
			{
				LayoutType = global::a.a("ᒳᓊᓗᓞᓜᒗᓀᓒᓗᓍᓘᓠᓜᒗᒾᒲᒗᒽᓊᓋᒗᒾᒲᒽᓊᓋ")
			}, true);
			janusLayoutWriter.FillStream(stream);
		}

		// Token: 0x0600125C RID: 4700 RVA: 0x0006E2CC File Offset: 0x0006C4CC
		public void Save(XmlWriter xmlWriter)
		{
			JanusLayoutWriter janusLayoutWriter = new JanusLayoutWriter(new PropertyValue(global::a.a("ᒾᒲᒽᓊᓋᒵᓊᓢᓘᓞᓝ"), this)
			{
				LayoutType = global::a.a("ᒳᓊᓗᓞᓜᒗᓀᓒᓗᓍᓘᓠᓜᒗᒾᒲᒗᒽᓊᓋᒗᒾᒲᒽᓊᓋ")
			}, false);
			xmlWriter.WriteRaw(janusLayoutWriter.ToString());
		}

		// Token: 0x0600125D RID: 4701 RVA: 0x0006E310 File Offset: 0x0006C510
		public string GetXmlString()
		{
			JanusLayoutWriter janusLayoutWriter = new JanusLayoutWriter(new PropertyValue(global::a.a("ᒾᒲᒽᓊᓋᒵᓊᓢᓘᓞᓝ"), this)
			{
				LayoutType = global::a.a("ᒳᓊᓗᓞᓜᒗᓀᓒᓗᓍᓘᓠᓜᒗᒾᒲᒗᒽᓊᓋᒗᒾᒲᒽᓊᓋ")
			}, false);
			return janusLayoutWriter.ToString();
		}

		// Token: 0x0600125E RID: 4702 RVA: 0x0006E34C File Offset: 0x0006C54C
		private void a(Stream A_1)
		{
			JanusLayoutReader janusLayoutReader = JanusLayoutReader.FromStream(A_1);
			if (janusLayoutReader[global::a.a("ᒾᒲᒽᓊᓋᒵᓊᓢᓘᓞᓝ")] == null)
			{
				throw new ArgumentException(global::a.a("ᒼᓝᓛᓎᓊᓖᒉᓏᓘᓛᓖᓊᓝᒉᓒᓜᒉᓗᓘᓝᒉᓛᓎᓌᓘᓐᓗᓒᓣᓊᓋᓕᓎ"));
			}
			janusLayoutReader.DeserializeObject(global::a.a("ᒾᒲᒽᓊᓋᒵᓊᓢᓘᓞᓝ"), this);
		}

		// Token: 0x0600125F RID: 4703 RVA: 0x0006E398 File Offset: 0x0006C598
		public object Clone()
		{
			UITabLayout uitabLayout = new UITabLayout();
			uitabLayout.a = this.a;
			uitabLayout.b = this.b;
			foreach (object obj in this.a)
			{
				JanusLayoutReference reference = (JanusLayoutReference)obj;
				uitabLayout.LayoutReferences.Add(reference);
			}
			uitabLayout.a = this.a;
			uitabLayout.c = this.c;
			return uitabLayout;
		}

		// Token: 0x06001260 RID: 4704 RVA: 0x0006E430 File Offset: 0x0006C630
		public UITabLayout CloneLayout(bool includeChildren)
		{
			UITabLayout uitabLayout = (UITabLayout)this.Clone();
			if (includeChildren)
			{
				foreach (object obj in this.b)
				{
					UITabLayout uitabLayout2 = (UITabLayout)obj;
					uitabLayout.b.Add(uitabLayout2.CloneLayout(true));
				}
			}
			return uitabLayout;
		}

		// Token: 0x06001261 RID: 4705 RVA: 0x0006E4A4 File Offset: 0x0006C6A4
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
			UITabLayout layout = this.a.GetLayout();
			return !layout.a(this.a());
		}

		// Token: 0x06001262 RID: 4706 RVA: 0x0006E4E2 File Offset: 0x0006C6E2
		private bool a(UITabLayout A_1)
		{
			return !(A_1.b != this.b) && A_1.LayoutReferences.Count <= 0 && this.LayoutReferences.Count <= 0;
		}

		// Token: 0x17000301 RID: 769
		// (get) Token: 0x06001263 RID: 4707 RVA: 0x0006E518 File Offset: 0x0006C718
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000302 RID: 770
		// (get) Token: 0x06001264 RID: 4708 RVA: 0x0006E520 File Offset: 0x0006C720
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000303 RID: 771
		// (get) Token: 0x06001265 RID: 4709 RVA: 0x0006E523 File Offset: 0x0006C723
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06001266 RID: 4710 RVA: 0x0006E528 File Offset: 0x0006C728
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader reader)
		{
			this.a = (string)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒴᓎᓢ"), typeof(string), global::a.a(""));
			this.a.Clear();
			reader.DeserializeObject(global::a.a("ᒵᓊᓢᓘᓞᓝᒻᓎᓏᓎᓛᓎᓗᓌᓎᓜ"), this.a);
			this.a = (bool)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒲᓜᒬᓞᓛᓛᓎᓗᓝᒵᓊᓢᓘᓞᓝ"), typeof(bool), false);
			this.c = (string)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒭᓎᓜᓌᓛᓒᓙᓝᓒᓘᓗ"), typeof(string), global::a.a(""));
			reader.DeserializeObject(global::a.a("ᒬᓑᓒᓕᓍᒵᓊᓢᓘᓞᓝᓜ"), this.b);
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

		// Token: 0x06001267 RID: 4711 RVA: 0x0006E6E0 File Offset: 0x0006C8E0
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

		// Token: 0x17000304 RID: 772
		// (get) Token: 0x06001268 RID: 4712 RVA: 0x0006E858 File Offset: 0x0006CA58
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

		// Token: 0x17000305 RID: 773
		// (get) Token: 0x06001269 RID: 4713 RVA: 0x0006E8B8 File Offset: 0x0006CAB8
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
				return this.a().TabControl;
			}
		}

		// Token: 0x17000306 RID: 774
		// (get) Token: 0x0600126A RID: 4714 RVA: 0x0006E8DE File Offset: 0x0006CADE
		// (set) Token: 0x0600126B RID: 4715 RVA: 0x0006E8E6 File Offset: 0x0006CAE6
		[DefaultValue("")]
		[Description("Represents a string that can be used to store an informational description in the layout.")]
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

		// Token: 0x17000307 RID: 775
		// (get) Token: 0x0600126C RID: 4716 RVA: 0x0006E8EF File Offset: 0x0006CAEF
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public JanusLayoutReferenceCollection LayoutReferences
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000308 RID: 776
		// (get) Token: 0x0600126D RID: 4717 RVA: 0x0006E8F7 File Offset: 0x0006CAF7
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public UITabLayoutCollection ChildLayouts
		{
			get
			{
				return this.b;
			}
		}

		// Token: 0x0600126E RID: 4718 RVA: 0x0006E900 File Offset: 0x0006CB00
		internal void a()
		{
			if (this.ParentLayout != null && (this.b == global::a.a("") || !JanusLayoutMerger.IsIncrementalLayout(this.b)))
			{
				JanusLayoutMerger janusLayoutMerger = new JanusLayoutMerger();
				janusLayoutMerger.CreateIncrementalLayout(this, this.ParentLayout.a(), this);
			}
		}

		// Token: 0x0600126F RID: 4719 RVA: 0x0006E954 File Offset: 0x0006CB54
		internal UITabLayout b()
		{
			if (this.a)
			{
				return this;
			}
			foreach (object obj in this.b)
			{
				UITabLayout uitabLayout = (UITabLayout)obj;
				UITabLayout uitabLayout2 = uitabLayout.b();
				if (uitabLayout2 != null)
				{
					return uitabLayout2;
				}
			}
			return null;
		}

		// Token: 0x06001270 RID: 4720 RVA: 0x0006E9C4 File Offset: 0x0006CBC4
		internal bool a()
		{
			return !JanusLayoutMerger.IsIncrementalLayout(this.b) || (this.ParentLayout != null && this.ParentLayout.a());
		}

		// Token: 0x17000309 RID: 777
		// (get) Token: 0x06001271 RID: 4721 RVA: 0x0006E9EA File Offset: 0x0006CBEA
		[Browsable(false)]
		public bool StandAlone
		{
			get
			{
				return !(this.b != global::a.a("")) || !JanusLayoutMerger.IsIncrementalLayout(this.b);
			}
		}

		// Token: 0x06001272 RID: 4722 RVA: 0x0006EA14 File Offset: 0x0006CC14
		public UITabLayout ConvertToStandAlone()
		{
			if (this.StandAlone)
			{
				return this.CloneLayout(false);
			}
			UITabLayout uitabLayout = this.a();
			uitabLayout.a = false;
			uitabLayout.a = this.a;
			uitabLayout.a = this.a;
			uitabLayout.c = this.c;
			return uitabLayout;
		}

		// Token: 0x04000711 RID: 1809
		private UITab a;

		// Token: 0x04000712 RID: 1810
		private string a = global::a.a("");

		// Token: 0x04000713 RID: 1811
		private object a;

		// Token: 0x04000714 RID: 1812
		private JanusCustomPropertyCollection a;

		// Token: 0x04000715 RID: 1813
		private string b = global::a.a("");

		// Token: 0x04000716 RID: 1814
		internal bool a;

		// Token: 0x04000717 RID: 1815
		private UITabLayoutCollection a;

		// Token: 0x04000718 RID: 1816
		private bool b;

		// Token: 0x04000719 RID: 1817
		private string c = global::a.a("");

		// Token: 0x0400071A RID: 1818
		private JanusLayoutReferenceCollection a;

		// Token: 0x0400071B RID: 1819
		private UITabLayoutCollection b;
	}
}
