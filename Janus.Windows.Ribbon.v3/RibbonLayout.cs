using System;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Drawing.Design;
using System.Globalization;
using System.IO;
using System.Xml;
using Janus.Windows.Common;
using Janus.Windows.Common.Layouts;
using Janus.Windows.Ribbon.Design;

namespace Janus.Windows.Ribbon
{
	// Token: 0x02000047 RID: 71
	[DesignerSerializer(typeof(RibbonLayoutSerializer), typeof(CodeDomSerializer))]
	[TypeConverter(typeof(RibbonLayoutConverter))]
	public class RibbonLayout : ICloneable, IJanusLayout, IJanusXmlLayoutsSupport
	{
		// Token: 0x0600086C RID: 2156 RVA: 0x0003A2B0 File Offset: 0x000384B0
		public RibbonLayout()
		{
			this.a = new RibbonLayoutCollection(this);
			this.a = new JanusLayoutReferenceCollection();
			this.a = new JanusCustomPropertyCollection();
		}

		// Token: 0x0600086D RID: 2157 RVA: 0x0003A318 File Offset: 0x00038518
		public static RibbonLayout FromStream(Stream stream)
		{
			RibbonLayout ribbonLayout = new RibbonLayout();
			ribbonLayout.a(stream);
			return ribbonLayout;
		}

		// Token: 0x0600086E RID: 2158 RVA: 0x0003A334 File Offset: 0x00038534
		public static RibbonLayout FromXMLString(string xmlString)
		{
			RibbonLayout ribbonLayout = new RibbonLayout();
			JanusLayoutReader janusLayoutReader = JanusLayoutReader.FromString(xmlString);
			PropertyValue propertyValue = janusLayoutReader[global::a.a("ᒻᓒᓋᓋᓘᓗᒵᓊᓢᓘᓞᓝ")];
			if (propertyValue == null)
			{
				throw new ArgumentException(global::a.a("ᒲᓗᓟᓊᓕᓒᓍᒉᓡᓖᓕᒉᓜᓝᓛᓒᓗᓐ"));
			}
			propertyValue.DeserializeObject(ribbonLayout);
			return ribbonLayout;
		}

		// Token: 0x0600086F RID: 2159 RVA: 0x0003A37C File Offset: 0x0003857C
		public static RibbonLayout FromXMLReader(XmlReader xmlReader)
		{
			RibbonLayout ribbonLayout = new RibbonLayout();
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.Load(xmlReader);
			JanusLayoutReader janusLayoutReader = JanusLayoutReader.FromParentNode(xmlDocument);
			PropertyValue propertyValue = janusLayoutReader[global::a.a("ᒻᓒᓋᓋᓘᓗᒵᓊᓢᓘᓞᓝ")];
			if (propertyValue == null)
			{
				throw new ArgumentException(global::a.a("ᒲᓗᓟᓊᓕᓒᓍᒉᓡᓖᓕ"));
			}
			propertyValue.DeserializeObject(ribbonLayout);
			return ribbonLayout;
		}

		// Token: 0x06000870 RID: 2160 RVA: 0x0003A3CF File Offset: 0x000385CF
		internal Ribbon a()
		{
			return this.a;
		}

		// Token: 0x06000871 RID: 2161 RVA: 0x0003A3D7 File Offset: 0x000385D7
		internal void a(Ribbon A_1)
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

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x06000872 RID: 2162 RVA: 0x0003A402 File Offset: 0x00038602
		// (set) Token: 0x06000873 RID: 2163 RVA: 0x0003A40C File Offset: 0x0003860C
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
					if (this.b != null && string.Compare(this.a, value, true, CultureInfo.InvariantCulture) != 0 && this.b.Contains(value))
					{
						throw new InvalidOperationException(global::a.a("ᒽᓑᓎᓛᓎᒉᓒᓜᒉᓊᓕᓛᓎᓊᓍᓢᒉᓊᓗᓘᓝᓑᓎᓛᒉᓘᓋᓓᓎᓌᓝᒉᓒᓗᒉᓝᓑᓎᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒉᓠᓒᓝᓑᒉᓝᓑᓒᓜᒉᓔᓎᓢᒗ"));
					}
					this.a = value;
				}
			}
		}

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x06000874 RID: 2164 RVA: 0x0003A468 File Offset: 0x00038668
		// (set) Token: 0x06000875 RID: 2165 RVA: 0x0003A470 File Offset: 0x00038670
		[Editor(typeof(ObjectTypeEditor), typeof(UITypeEditor))]
		[DefaultValue(null)]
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

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x06000876 RID: 2166 RVA: 0x0003A479 File Offset: 0x00038679
		public JanusCustomPropertyCollection CustomProperties
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000198 RID: 408
		// (get) Token: 0x06000877 RID: 2167 RVA: 0x0003A481 File Offset: 0x00038681
		// (set) Token: 0x06000878 RID: 2168 RVA: 0x0003A489 File Offset: 0x00038689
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

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x06000879 RID: 2169 RVA: 0x0003A492 File Offset: 0x00038692
		// (set) Token: 0x0600087A RID: 2170 RVA: 0x0003A4B4 File Offset: 0x000386B4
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
				if (this.b == null)
				{
					this.a = value;
					return;
				}
				if (value)
				{
					this.b.a().CurrentLayout = this;
					return;
				}
				this.b.a().CurrentLayout = null;
			}
		}

		// Token: 0x0600087B RID: 2171 RVA: 0x0003A4EC File Offset: 0x000386EC
		internal RibbonLayout a()
		{
			if (this.ParentLayout == null)
			{
				return this;
			}
			JanusLayoutMerger janusLayoutMerger = new JanusLayoutMerger();
			RibbonLayout parentLayout = this.ParentLayout.a();
			RibbonLayout ribbonLayout = new RibbonLayout();
			janusLayoutMerger.MergeLayouts(ribbonLayout, parentLayout, this);
			return ribbonLayout;
		}

		// Token: 0x0600087C RID: 2172 RVA: 0x0003A525 File Offset: 0x00038725
		internal Ribbon b()
		{
			if (this.b != null)
			{
				return this.b.a();
			}
			return null;
		}

		// Token: 0x1700019A RID: 410
		// (get) Token: 0x0600087D RID: 2173 RVA: 0x0003A53C File Offset: 0x0003873C
		[Browsable(false)]
		public RibbonLayout ParentLayout
		{
			get
			{
				if (this.b != null)
				{
					return this.b.a();
				}
				return null;
			}
		}

		// Token: 0x0600087E RID: 2174 RVA: 0x0003A553 File Offset: 0x00038753
		internal RibbonLayoutCollection a()
		{
			return this.b;
		}

		// Token: 0x0600087F RID: 2175 RVA: 0x0003A55B File Offset: 0x0003875B
		internal void a(RibbonLayoutCollection A_1)
		{
			this.b = A_1;
		}

		// Token: 0x06000880 RID: 2176 RVA: 0x0003A564 File Offset: 0x00038764
		public void Update()
		{
			if (this.a != null)
			{
				if (this.ParentLayout == null)
				{
					RibbonLayout layout = this.a.GetLayout();
					this.b = layout.b;
					this.a = layout.a;
					this.b = false;
					return;
				}
				JanusLayoutMerger janusLayoutMerger = new JanusLayoutMerger();
				RibbonLayout layout2 = this.a.GetLayout();
				janusLayoutMerger.CreateIncrementalLayout(this, this.ParentLayout.a(), layout2);
				this.b = false;
			}
		}

		// Token: 0x06000881 RID: 2177 RVA: 0x0003A5DC File Offset: 0x000387DC
		public void Save(Stream stream)
		{
			JanusLayoutWriter janusLayoutWriter = new JanusLayoutWriter(new PropertyValue(global::a.a("ᒻᓒᓋᓋᓘᓗᒵᓊᓢᓘᓞᓝ"), this)
			{
				LayoutType = global::a.a("ᒳᓊᓗᓞᓜᒗᓀᓒᓗᓍᓘᓠᓜᒗᒻᓒᓋᓋᓘᓗᒗᒻᓒᓋᓋᓘᓗ")
			}, true);
			janusLayoutWriter.FillStream(stream);
		}

		// Token: 0x06000882 RID: 2178 RVA: 0x0003A61C File Offset: 0x0003881C
		public void Save(XmlWriter xmlWriter)
		{
			JanusLayoutWriter janusLayoutWriter = new JanusLayoutWriter(new PropertyValue(global::a.a("ᒻᓒᓋᓋᓘᓗᒵᓊᓢᓘᓞᓝ"), this)
			{
				LayoutType = global::a.a("ᒳᓊᓗᓞᓜᒗᓀᓒᓗᓍᓘᓠᓜᒗᒻᓒᓋᓋᓘᓗᒗᒻᓒᓋᓋᓘᓗ")
			}, false);
			xmlWriter.WriteRaw(janusLayoutWriter.ToString());
		}

		// Token: 0x06000883 RID: 2179 RVA: 0x0003A660 File Offset: 0x00038860
		public string GetXmlString()
		{
			JanusLayoutWriter janusLayoutWriter = new JanusLayoutWriter(new PropertyValue(global::a.a("ᒻᓒᓋᓋᓘᓗᒵᓊᓢᓘᓞᓝ"), this)
			{
				LayoutType = global::a.a("ᒳᓊᓗᓞᓜᒗᓀᓒᓗᓍᓘᓠᓜᒗᒻᓒᓋᓋᓘᓗᒗᒻᓒᓋᓋᓘᓗ")
			}, false);
			return janusLayoutWriter.ToString();
		}

		// Token: 0x06000884 RID: 2180 RVA: 0x0003A69C File Offset: 0x0003889C
		private void a(Stream A_1)
		{
			JanusLayoutReader janusLayoutReader = JanusLayoutReader.FromStream(A_1);
			if (janusLayoutReader[global::a.a("ᒻᓒᓋᓋᓘᓗᒵᓊᓢᓘᓞᓝ")] == null)
			{
				throw new ArgumentException(global::a.a("ᒼᓝᓛᓎᓊᓖᒉᓏᓘᓛᓖᓊᓝᒉᓒᓜᒉᓗᓘᓝᒉᓛᓎᓌᓘᓐᓗᓒᓣᓊᓋᓕᓎ"));
			}
			janusLayoutReader.DeserializeObject(global::a.a("ᒻᓒᓋᓋᓘᓗᒵᓊᓢᓘᓞᓝ"), this);
		}

		// Token: 0x06000885 RID: 2181 RVA: 0x0003A6E8 File Offset: 0x000388E8
		public object Clone()
		{
			RibbonLayout ribbonLayout = new RibbonLayout();
			ribbonLayout.a = this.a;
			ribbonLayout.b = this.b;
			foreach (object obj in this.a)
			{
				JanusLayoutReference reference = (JanusLayoutReference)obj;
				ribbonLayout.LayoutReferences.Add(reference);
			}
			ribbonLayout.a = this.a;
			ribbonLayout.c = this.c;
			return ribbonLayout;
		}

		// Token: 0x06000886 RID: 2182 RVA: 0x0003A780 File Offset: 0x00038980
		public RibbonLayout CloneLayout(bool includeChildren)
		{
			RibbonLayout ribbonLayout = (RibbonLayout)this.Clone();
			if (includeChildren)
			{
				foreach (object obj in this.a)
				{
					RibbonLayout ribbonLayout2 = (RibbonLayout)obj;
					ribbonLayout.a.Add(ribbonLayout2.CloneLayout(true));
				}
			}
			return ribbonLayout;
		}

		// Token: 0x06000887 RID: 2183 RVA: 0x0003A7F4 File Offset: 0x000389F4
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
			RibbonLayout layout = this.a.GetLayout();
			return !layout.a(this.a());
		}

		// Token: 0x06000888 RID: 2184 RVA: 0x0003A832 File Offset: 0x00038A32
		private bool a(RibbonLayout A_1)
		{
			return !(A_1.b != this.b) && A_1.LayoutReferences.Count <= 0 && this.LayoutReferences.Count <= 0;
		}

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x06000889 RID: 2185 RVA: 0x0003A868 File Offset: 0x00038A68
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x0600088A RID: 2186 RVA: 0x0003A870 File Offset: 0x00038A70
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600088B RID: 2187 RVA: 0x0003A874 File Offset: 0x00038A74
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader reader)
		{
			this.a = (string)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒴᓎᓢ"), typeof(string), global::a.a(""));
			this.a.Clear();
			reader.DeserializeObject(global::a.a("ᒵᓊᓢᓘᓞᓝᒻᓎᓏᓎᓛᓎᓗᓌᓎᓜ"), this.a);
			this.a = (bool)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒲᓜᒬᓞᓛᓛᓎᓗᓝᒵᓊᓢᓘᓞᓝ"), typeof(bool), false);
			this.c = (string)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒭᓎᓜᓌᓛᓒᓙᓝᓒᓘᓗ"), typeof(string), global::a.a(""));
			reader.DeserializeObject(global::a.a("ᒬᓑᓒᓕᓍᒵᓊᓢᓘᓞᓝ"), this.a);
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

		// Token: 0x0600088C RID: 2188 RVA: 0x0003AA2C File Offset: 0x00038C2C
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
			if (this.a.Count > 0)
			{
				writer.AddValue(global::a.a("ᒬᓑᓒᓕᓍᒵᓊᓢᓘᓞᓝ"), this.a);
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

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x0600088D RID: 2189 RVA: 0x0003ABA4 File Offset: 0x00038DA4
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x0600088E RID: 2190 RVA: 0x0003ABA8 File Offset: 0x00038DA8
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

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x0600088F RID: 2191 RVA: 0x0003AC08 File Offset: 0x00038E08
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
				return this.a().Ribbon;
			}
		}

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x06000890 RID: 2192 RVA: 0x0003AC2E File Offset: 0x00038E2E
		JanusLayoutReferenceCollection IJanusLayout.LayoutReferences
		{
			get
			{
				return this.LayoutReferences;
			}
		}

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x06000891 RID: 2193 RVA: 0x0003AC36 File Offset: 0x00038E36
		// (set) Token: 0x06000892 RID: 2194 RVA: 0x0003AC3E File Offset: 0x00038E3E
		string IJanusLayout.LayoutString
		{
			get
			{
				return this.LayoutString;
			}
			set
			{
				this.LayoutString = value;
			}
		}

		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x06000893 RID: 2195 RVA: 0x0003AC47 File Offset: 0x00038E47
		// (set) Token: 0x06000894 RID: 2196 RVA: 0x0003AC4F File Offset: 0x00038E4F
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

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x06000895 RID: 2197 RVA: 0x0003AC58 File Offset: 0x00038E58
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		[Browsable(false)]
		public JanusLayoutReferenceCollection LayoutReferences
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x06000896 RID: 2198 RVA: 0x0003AC60 File Offset: 0x00038E60
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Browsable(false)]
		public RibbonLayoutCollection ChildLayouts
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x06000897 RID: 2199 RVA: 0x0003AC68 File Offset: 0x00038E68
		internal void a()
		{
			if (this.ParentLayout != null && (this.b == global::a.a("") || !JanusLayoutMerger.IsIncrementalLayout(this.b)))
			{
				JanusLayoutMerger janusLayoutMerger = new JanusLayoutMerger();
				janusLayoutMerger.CreateIncrementalLayout(this, this.ParentLayout.a(), this);
			}
		}

		// Token: 0x06000898 RID: 2200 RVA: 0x0003ACBC File Offset: 0x00038EBC
		internal RibbonLayout b()
		{
			if (this.a)
			{
				return this;
			}
			foreach (object obj in this.a)
			{
				RibbonLayout ribbonLayout = (RibbonLayout)obj;
				RibbonLayout ribbonLayout2 = ribbonLayout.b();
				if (ribbonLayout2 != null)
				{
					return ribbonLayout2;
				}
			}
			return null;
		}

		// Token: 0x06000899 RID: 2201 RVA: 0x0003AD2C File Offset: 0x00038F2C
		internal bool a()
		{
			return !JanusLayoutMerger.IsIncrementalLayout(this.b) || (this.ParentLayout != null && this.ParentLayout.a());
		}

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x0600089A RID: 2202 RVA: 0x0003AD52 File Offset: 0x00038F52
		[Browsable(false)]
		public bool StandAlone
		{
			get
			{
				return !(this.b != global::a.a("")) || !JanusLayoutMerger.IsIncrementalLayout(this.b);
			}
		}

		// Token: 0x0600089B RID: 2203 RVA: 0x0003AD7C File Offset: 0x00038F7C
		public RibbonLayout ConvertToStandAlone()
		{
			if (this.StandAlone)
			{
				return this.CloneLayout(false);
			}
			RibbonLayout ribbonLayout = this.a();
			ribbonLayout.a = false;
			ribbonLayout.a = this.a;
			ribbonLayout.a = this.a;
			ribbonLayout.c = this.c;
			return ribbonLayout;
		}

		// Token: 0x040004F3 RID: 1267
		private Ribbon a;

		// Token: 0x040004F4 RID: 1268
		private string a = global::a.a("");

		// Token: 0x040004F5 RID: 1269
		private object a;

		// Token: 0x040004F6 RID: 1270
		private JanusCustomPropertyCollection a;

		// Token: 0x040004F7 RID: 1271
		private string b = global::a.a("");

		// Token: 0x040004F8 RID: 1272
		internal bool a;

		// Token: 0x040004F9 RID: 1273
		private string c = global::a.a("");

		// Token: 0x040004FA RID: 1274
		private JanusLayoutReferenceCollection a;

		// Token: 0x040004FB RID: 1275
		private RibbonLayoutCollection a;

		// Token: 0x040004FC RID: 1276
		private RibbonLayoutCollection b;

		// Token: 0x040004FD RID: 1277
		private bool b;
	}
}
