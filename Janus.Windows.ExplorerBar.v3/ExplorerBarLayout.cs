using System;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.IO;
using System.Xml;
using Janus.Windows.Common;
using Janus.Windows.Common.Layouts;
using Janus.Windows.ExplorerBar.Design;

namespace Janus.Windows.ExplorerBar
{
	// Token: 0x0200000A RID: 10
	[DesignerSerializer(typeof(ExplorerBarLayoutSerializer), typeof(CodeDomSerializer))]
	[TypeConverter(typeof(ExplorerBarLayoutConverter))]
	public class ExplorerBarLayout : ICloneable, IJanusLayout, IJanusXmlLayoutsSupport
	{
		// Token: 0x060001DE RID: 478 RVA: 0x0000F5D4 File Offset: 0x0000D7D4
		public static ExplorerBarLayout FromStream(Stream stream)
		{
			ExplorerBarLayout explorerBarLayout = new ExplorerBarLayout();
			explorerBarLayout.a(stream);
			return explorerBarLayout;
		}

		// Token: 0x060001DF RID: 479 RVA: 0x0000F5F0 File Offset: 0x0000D7F0
		public static ExplorerBarLayout FromXMLString(string xmlString)
		{
			ExplorerBarLayout explorerBarLayout = new ExplorerBarLayout();
			JanusLayoutReader janusLayoutReader = JanusLayoutReader.FromString(xmlString);
			PropertyValue propertyValue = janusLayoutReader[global::a.a("ᒮᓡᓙᓕᓘᓛᓎᓛᒫᓊᓛᒵᓊᓢᓘᓞᓝ")];
			if (propertyValue == null)
			{
				throw new ArgumentException(global::a.a("ᒲᓗᓟᓊᓕᓒᓍᒉᓡᓖᓕᒉᓜᓝᓛᓒᓗᓐ"));
			}
			propertyValue.DeserializeObject(explorerBarLayout);
			return explorerBarLayout;
		}

		// Token: 0x060001E0 RID: 480 RVA: 0x0000F638 File Offset: 0x0000D838
		public static ExplorerBarLayout FromXMLReader(XmlReader xmlReader)
		{
			ExplorerBarLayout explorerBarLayout = new ExplorerBarLayout();
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.Load(xmlReader);
			JanusLayoutReader janusLayoutReader = JanusLayoutReader.FromParentNode(xmlDocument);
			PropertyValue propertyValue = janusLayoutReader[global::a.a("ᒮᓡᓙᓕᓘᓛᓎᓛᒫᓊᓛᒵᓊᓢᓘᓞᓝ")];
			if (propertyValue == null)
			{
				throw new ArgumentException(global::a.a("ᒲᓗᓟᓊᓕᓒᓍᒉᓡᓖᓕ"));
			}
			propertyValue.DeserializeObject(explorerBarLayout);
			return explorerBarLayout;
		}

		// Token: 0x060001E1 RID: 481 RVA: 0x0000F68C File Offset: 0x0000D88C
		public ExplorerBarLayout()
		{
			this.b = new ExplorerBarLayoutCollection(this);
			this.a = new JanusLayoutReferenceCollection();
		}

		// Token: 0x060001E2 RID: 482 RVA: 0x0000F6E6 File Offset: 0x0000D8E6
		internal ExplorerBar a()
		{
			if (this.a != null)
			{
				return this.a.a();
			}
			return null;
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x060001E3 RID: 483 RVA: 0x0000F6FD File Offset: 0x0000D8FD
		[Browsable(false)]
		public ExplorerBarLayout ParentLayout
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

		// Token: 0x060001E4 RID: 484 RVA: 0x0000F714 File Offset: 0x0000D914
		internal ExplorerBar b()
		{
			return this.a;
		}

		// Token: 0x060001E5 RID: 485 RVA: 0x0000F71C File Offset: 0x0000D91C
		internal void a(ExplorerBar A_1)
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

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x060001E6 RID: 486 RVA: 0x0000F747 File Offset: 0x0000D947
		// (set) Token: 0x060001E7 RID: 487 RVA: 0x0000F750 File Offset: 0x0000D950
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
					if (this.a != null && string.Compare(this.a, value, true) != 0 && this.a.Contains(value))
					{
						throw new InvalidOperationException(global::a.a("ᒽᓑᓎᓛᓎᒉᓒᓜᒉᓊᓕᓛᓎᓊᓍᓢᒉᓊᓗᓘᓝᓑᓎᓛᒉᓘᓋᓓᓎᓌᓝᒉᓒᓗᒉᓝᓑᓎᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒉᓠᓒᓝᓑᒉᓝᓑᓒᓜᒉᓔᓎᓢᒗ"));
					}
					this.a = value;
				}
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x060001E8 RID: 488 RVA: 0x0000F7A7 File Offset: 0x0000D9A7
		// (set) Token: 0x060001E9 RID: 489 RVA: 0x0000F7AF File Offset: 0x0000D9AF
		[DefaultValue(null)]
		[TypeConverter("System.ComponentModel.StringConverter")]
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

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x060001EA RID: 490 RVA: 0x0000F7B8 File Offset: 0x0000D9B8
		// (set) Token: 0x060001EB RID: 491 RVA: 0x0000F7C0 File Offset: 0x0000D9C0
		[DefaultValue("")]
		[Browsable(false)]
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

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x060001EC RID: 492 RVA: 0x0000F7C9 File Offset: 0x0000D9C9
		// (set) Token: 0x060001ED RID: 493 RVA: 0x0000F7EB File Offset: 0x0000D9EB
		[DefaultValue(false)]
		public bool IsCurrentLayout
		{
			get
			{
				if (this.a() != null)
				{
					return this.a().CurrentLayout == this;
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

		// Token: 0x060001EE RID: 494 RVA: 0x0000F824 File Offset: 0x0000DA24
		internal ExplorerBarLayout a()
		{
			if (this.ParentLayout == null)
			{
				return this;
			}
			JanusLayoutMerger janusLayoutMerger = new JanusLayoutMerger();
			ExplorerBarLayout parentLayout = this.ParentLayout.a();
			ExplorerBarLayout explorerBarLayout = new ExplorerBarLayout();
			janusLayoutMerger.MergeLayouts(explorerBarLayout, parentLayout, this);
			return explorerBarLayout;
		}

		// Token: 0x060001EF RID: 495 RVA: 0x0000F85D File Offset: 0x0000DA5D
		internal ExplorerBarLayoutCollection a()
		{
			return this.a;
		}

		// Token: 0x060001F0 RID: 496 RVA: 0x0000F865 File Offset: 0x0000DA65
		internal void a(ExplorerBarLayoutCollection A_1)
		{
			this.a = A_1;
		}

		// Token: 0x060001F1 RID: 497 RVA: 0x0000F870 File Offset: 0x0000DA70
		public void Update()
		{
			if (this.a != null)
			{
				if (this.ParentLayout == null)
				{
					ExplorerBarLayout layout = this.a.GetLayout();
					this.a = layout.LayoutReferences;
					this.b = layout.b;
					this.b = false;
					return;
				}
				this.ParentLayout.a();
				JanusLayoutMerger janusLayoutMerger = new JanusLayoutMerger();
				ExplorerBarLayout layout2 = this.a.GetLayout();
				janusLayoutMerger.CreateIncrementalLayout(this, this.ParentLayout.a(), layout2);
				this.b = false;
			}
		}

		// Token: 0x060001F2 RID: 498 RVA: 0x0000F8F4 File Offset: 0x0000DAF4
		public void Save(Stream stream)
		{
			JanusLayoutWriter janusLayoutWriter = new JanusLayoutWriter(new PropertyValue(global::a.a("ᒮᓡᓙᓕᓘᓛᓎᓛᒫᓊᓛᒵᓊᓢᓘᓞᓝ"), this)
			{
				LayoutType = global::a.a("ᒳᓊᓗᓞᓜᒗᓀᓒᓗᓍᓘᓠᓜᒗᒮᓡᓙᓕᓘᓛᓎᓛᒫᓊᓛᒗᒮᓡᓙᓕᓘᓛᓎᓛᒫᓊᓛ")
			}, true);
			janusLayoutWriter.FillStream(stream);
		}

		// Token: 0x060001F3 RID: 499 RVA: 0x0000F934 File Offset: 0x0000DB34
		public void Save(XmlWriter xmlWriter)
		{
			JanusLayoutWriter janusLayoutWriter = new JanusLayoutWriter(new PropertyValue(global::a.a("ᒮᓡᓙᓕᓘᓛᓎᓛᒫᓊᓛᒵᓊᓢᓘᓞᓝ"), this)
			{
				LayoutType = global::a.a("ᒳᓊᓗᓞᓜᒗᓀᓒᓗᓍᓘᓠᓜᒗᒮᓡᓙᓕᓘᓛᓎᓛᒫᓊᓛᒗᒮᓡᓙᓕᓘᓛᓎᓛᒫᓊᓛ")
			}, false);
			xmlWriter.WriteRaw(janusLayoutWriter.ToString());
		}

		// Token: 0x060001F4 RID: 500 RVA: 0x0000F978 File Offset: 0x0000DB78
		public string GetXmlString()
		{
			JanusLayoutWriter janusLayoutWriter = new JanusLayoutWriter(new PropertyValue(global::a.a("ᒮᓡᓙᓕᓘᓛᓎᓛᒫᓊᓛᒵᓊᓢᓘᓞᓝ"), this)
			{
				LayoutType = global::a.a("ᒳᓊᓗᓞᓜᒗᓀᓒᓗᓍᓘᓠᓜᒗᒮᓡᓙᓕᓘᓛᓎᓛᒫᓊᓛᒗᒮᓡᓙᓕᓘᓛᓎᓛᒫᓊᓛ")
			}, false);
			return janusLayoutWriter.ToString();
		}

		// Token: 0x060001F5 RID: 501 RVA: 0x0000F9B4 File Offset: 0x0000DBB4
		private void a(Stream A_1)
		{
			JanusLayoutReader janusLayoutReader = JanusLayoutReader.FromStream(A_1);
			if (janusLayoutReader[global::a.a("ᒮᓡᓙᓕᓘᓛᓎᓛᒫᓊᓛᒵᓊᓢᓘᓞᓝ")] == null)
			{
				throw new ArgumentException(global::a.a("ᒼᓝᓛᓎᓊᓖᒉᓏᓘᓛᓖᓊᓝᒉᓒᓜᒉᓗᓘᓝᒉᓛᓎᓌᓘᓐᓗᓒᓣᓊᓋᓕᓎ"));
			}
			janusLayoutReader.DeserializeObject(global::a.a("ᒮᓡᓙᓕᓘᓛᓎᓛᒫᓊᓛᒵᓊᓢᓘᓞᓝ"), this);
		}

		// Token: 0x060001F6 RID: 502 RVA: 0x0000FA00 File Offset: 0x0000DC00
		public object Clone()
		{
			ExplorerBarLayout explorerBarLayout = new ExplorerBarLayout();
			explorerBarLayout.a = this.a;
			explorerBarLayout.b = this.b;
			explorerBarLayout.c = this.c;
			explorerBarLayout.a = this.a;
			foreach (object obj in this.a)
			{
				JanusLayoutReference janusLayoutReference = (JanusLayoutReference)obj;
				explorerBarLayout.a.Add(new JanusLayoutReference(janusLayoutReference.ReferenceId, janusLayoutReference.Instance));
			}
			return explorerBarLayout;
		}

		// Token: 0x060001F7 RID: 503 RVA: 0x0000FAA8 File Offset: 0x0000DCA8
		public ExplorerBarLayout CloneLayout(bool includeChildren)
		{
			ExplorerBarLayout explorerBarLayout = (ExplorerBarLayout)this.Clone();
			if (includeChildren)
			{
				foreach (object obj in this.b)
				{
					ExplorerBarLayout explorerBarLayout2 = (ExplorerBarLayout)obj;
					explorerBarLayout.b.Add(explorerBarLayout2.CloneLayout(true));
				}
			}
			return explorerBarLayout;
		}

		// Token: 0x060001F8 RID: 504 RVA: 0x0000FB1C File Offset: 0x0000DD1C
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
			this.a.GetLayout();
			return !this.a(this.a());
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x060001F9 RID: 505 RVA: 0x0000FB5A File Offset: 0x0000DD5A
		// (set) Token: 0x060001FA RID: 506 RVA: 0x0000FB62 File Offset: 0x0000DD62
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

		// Token: 0x060001FB RID: 507 RVA: 0x0000FB6B File Offset: 0x0000DD6B
		private bool a(ExplorerBarLayout A_1)
		{
			return !(A_1.b != this.b) && A_1.LayoutReferences.Count <= 0 && this.LayoutReferences.Count <= 0;
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x060001FC RID: 508 RVA: 0x0000FBA3 File Offset: 0x0000DDA3
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x060001FD RID: 509 RVA: 0x0000FBAB File Offset: 0x0000DDAB
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x060001FE RID: 510 RVA: 0x0000FBAE File Offset: 0x0000DDAE
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060001FF RID: 511 RVA: 0x0000FBB4 File Offset: 0x0000DDB4
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader reader)
		{
			this.a = (string)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒴᓎᓢ"), typeof(string), global::a.a(""));
			this.a.Clear();
			reader.DeserializeObject(global::a.a("ᒵᓊᓢᓘᓞᓝᒻᓎᓏᓎᓛᓎᓗᓌᓎᓜ"), this.a);
			this.a = (bool)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒲᓜᒬᓞᓛᓛᓎᓗᓝᒵᓊᓢᓘᓞᓝ"), typeof(bool), false);
			this.c = (string)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒭᓎᓜᓌᓛᓒᓙᓝᓒᓘᓗ"), typeof(string), global::a.a(""));
			reader.DeserializeObject(global::a.a("ᒬᓑᓒᓕᓍᒵᓊᓢᓘᓞᓝᓜ"), this.b);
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

		// Token: 0x06000200 RID: 512 RVA: 0x0000FD40 File Offset: 0x0000DF40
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
			if (this.b != global::a.a(""))
			{
				writer.AddValue(global::a.a("ᒵᓊᓢᓘᓞᓝᒼᓝᓛᓒᓗᓐ"), new RawXML(this.b));
			}
			if (this.a)
			{
				writer.AddValue(global::a.a("ᒲᓜᒬᓞᓛᓛᓎᓗᓝᒵᓊᓢᓘᓞᓝ"), this.a);
			}
			if (this.a != null)
			{
				if (!(this.a is string))
				{
					writer.AddValue(global::a.a("ᒽᓊᓐᒽᓢᓙᓎᒷᓊᓖᓎ"), this.a.GetType().FullName);
				}
				writer.AddValue(global::a.a("ᒽᓊᓐ"), this.a);
			}
			if (this.b.Count > 0)
			{
				writer.AddValue(global::a.a("ᒬᓑᓒᓕᓍᒵᓊᓢᓘᓞᓝᓜ"), this.b);
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x06000201 RID: 513 RVA: 0x0000FE94 File Offset: 0x0000E094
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

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x06000202 RID: 514 RVA: 0x0000FEF4 File Offset: 0x0000E0F4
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
				return this.a().b();
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x06000203 RID: 515 RVA: 0x0000FF1A File Offset: 0x0000E11A
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public ExplorerBarLayoutCollection ChildLayouts
		{
			get
			{
				return this.b;
			}
		}

		// Token: 0x06000204 RID: 516 RVA: 0x0000FF24 File Offset: 0x0000E124
		internal void a()
		{
			if (this.ParentLayout != null && (this.b == global::a.a("") || !JanusLayoutMerger.IsIncrementalLayout(this.b)))
			{
				JanusLayoutMerger janusLayoutMerger = new JanusLayoutMerger();
				janusLayoutMerger.CreateIncrementalLayout(this, this.ParentLayout.a(), this);
			}
		}

		// Token: 0x06000205 RID: 517 RVA: 0x0000FF78 File Offset: 0x0000E178
		internal ExplorerBarLayout b()
		{
			if (this.a)
			{
				return this;
			}
			foreach (object obj in this.b)
			{
				ExplorerBarLayout explorerBarLayout = (ExplorerBarLayout)obj;
				ExplorerBarLayout explorerBarLayout2 = explorerBarLayout.b();
				if (explorerBarLayout2 != null)
				{
					return explorerBarLayout2;
				}
			}
			return null;
		}

		// Token: 0x06000206 RID: 518 RVA: 0x0000FFE8 File Offset: 0x0000E1E8
		internal bool a()
		{
			return !JanusLayoutMerger.IsIncrementalLayout(this.b) || (this.ParentLayout != null && this.ParentLayout.a());
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x06000207 RID: 519 RVA: 0x0001000E File Offset: 0x0000E20E
		[Browsable(false)]
		public bool StandAlone
		{
			get
			{
				return !(this.b != global::a.a("")) || !JanusLayoutMerger.IsIncrementalLayout(this.b);
			}
		}

		// Token: 0x06000208 RID: 520 RVA: 0x00010038 File Offset: 0x0000E238
		public ExplorerBarLayout ConvertToStandAlone()
		{
			if (this.StandAlone)
			{
				return this.CloneLayout(false);
			}
			ExplorerBarLayout explorerBarLayout = this.a();
			explorerBarLayout.a = false;
			explorerBarLayout.a = this.a;
			explorerBarLayout.a = this.a;
			explorerBarLayout.c = this.c;
			return explorerBarLayout;
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x06000209 RID: 521 RVA: 0x00010088 File Offset: 0x0000E288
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

		// Token: 0x040000B4 RID: 180
		private ExplorerBar a;

		// Token: 0x040000B5 RID: 181
		private string a = global::a.a("");

		// Token: 0x040000B6 RID: 182
		private object a;

		// Token: 0x040000B7 RID: 183
		private string b = global::a.a("");

		// Token: 0x040000B8 RID: 184
		internal bool a;

		// Token: 0x040000B9 RID: 185
		private ExplorerBarLayoutCollection a;

		// Token: 0x040000BA RID: 186
		private bool b;

		// Token: 0x040000BB RID: 187
		private string c = global::a.a("");

		// Token: 0x040000BC RID: 188
		private ExplorerBarLayoutCollection b;

		// Token: 0x040000BD RID: 189
		private JanusLayoutReferenceCollection a;
	}
}
