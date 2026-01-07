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

namespace Janus.Windows.UI.Dock
{
	// Token: 0x02000049 RID: 73
	[DesignerSerializer(typeof(UIPanelLayoutSerializer), typeof(CodeDomSerializer))]
	[TypeConverter(typeof(UIPanelLayoutConverter))]
	public class UIPanelLayout : ICloneable, IJanusLayout, IJanusXmlLayoutsSupport
	{
		// Token: 0x06000DEC RID: 3564 RVA: 0x0004FB98 File Offset: 0x0004DD98
		public static UIPanelLayout FromStream(Stream stream)
		{
			UIPanelLayout uipanelLayout = new UIPanelLayout();
			uipanelLayout.a(stream);
			return uipanelLayout;
		}

		// Token: 0x06000DED RID: 3565 RVA: 0x0004FBB4 File Offset: 0x0004DDB4
		public static UIPanelLayout FromXMLString(string xmlString)
		{
			UIPanelLayout uipanelLayout = new UIPanelLayout();
			JanusLayoutReader janusLayoutReader = JanusLayoutReader.FromString(xmlString);
			PropertyValue propertyValue = janusLayoutReader[global::a.a("ᒾᒲᒹᓊᓗᓎᓕᒵᓊᓢᓘᓞᓝ")];
			if (propertyValue == null)
			{
				throw new ArgumentException(global::a.a("ᒲᓗᓟᓊᓕᓒᓍᒉᓡᓖᓕᒉᓜᓝᓛᓒᓗᓐ"));
			}
			propertyValue.DeserializeObject(uipanelLayout);
			return uipanelLayout;
		}

		// Token: 0x06000DEE RID: 3566 RVA: 0x0004FBFC File Offset: 0x0004DDFC
		public static UIPanelLayout FromXMLReader(XmlReader xmlReader)
		{
			UIPanelLayout uipanelLayout = new UIPanelLayout();
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.Load(xmlReader);
			JanusLayoutReader janusLayoutReader = JanusLayoutReader.FromParentNode(xmlDocument);
			PropertyValue propertyValue = janusLayoutReader[global::a.a("ᒾᒲᒹᓊᓗᓎᓕᒵᓊᓢᓘᓞᓝ")];
			if (propertyValue == null)
			{
				throw new ArgumentException(global::a.a("ᒲᓗᓟᓊᓕᓒᓍᒉᓡᓖᓕ"));
			}
			propertyValue.DeserializeObject(uipanelLayout);
			return uipanelLayout;
		}

		// Token: 0x06000DEF RID: 3567 RVA: 0x0004FC50 File Offset: 0x0004DE50
		public UIPanelLayout()
		{
			this.b = new UIPanelLayoutCollection(this);
			this.a = new JanusLayoutReferenceCollection();
			this.a = new JanusCustomPropertyCollection();
		}

		// Token: 0x06000DF0 RID: 3568 RVA: 0x0004FCB5 File Offset: 0x0004DEB5
		internal UIPanelManager a()
		{
			if (this.a != null)
			{
				return this.a.PanelManager;
			}
			return this.a;
		}

		// Token: 0x06000DF1 RID: 3569 RVA: 0x0004FCD1 File Offset: 0x0004DED1
		internal void a(UIPanelManager A_1)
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

		// Token: 0x17000246 RID: 582
		// (get) Token: 0x06000DF2 RID: 3570 RVA: 0x0004FCFC File Offset: 0x0004DEFC
		// (set) Token: 0x06000DF3 RID: 3571 RVA: 0x0004FD04 File Offset: 0x0004DF04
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

		// Token: 0x17000247 RID: 583
		// (get) Token: 0x06000DF4 RID: 3572 RVA: 0x0004FD60 File Offset: 0x0004DF60
		// (set) Token: 0x06000DF5 RID: 3573 RVA: 0x0004FD68 File Offset: 0x0004DF68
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

		// Token: 0x17000248 RID: 584
		// (get) Token: 0x06000DF6 RID: 3574 RVA: 0x0004FD71 File Offset: 0x0004DF71
		public JanusCustomPropertyCollection CustomProperties
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000249 RID: 585
		// (get) Token: 0x06000DF7 RID: 3575 RVA: 0x0004FD79 File Offset: 0x0004DF79
		// (set) Token: 0x06000DF8 RID: 3576 RVA: 0x0004FD81 File Offset: 0x0004DF81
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

		// Token: 0x1700024A RID: 586
		// (get) Token: 0x06000DF9 RID: 3577 RVA: 0x0004FD8A File Offset: 0x0004DF8A
		// (set) Token: 0x06000DFA RID: 3578 RVA: 0x0004FDAC File Offset: 0x0004DFAC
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
					this.a.PanelManager.CurrentLayout = this;
					return;
				}
				this.a.PanelManager.CurrentLayout = null;
			}
		}

		// Token: 0x06000DFB RID: 3579 RVA: 0x0004FDE4 File Offset: 0x0004DFE4
		internal UIPanelLayout a()
		{
			if (this.ParentLayout == null)
			{
				return this;
			}
			JanusLayoutMerger janusLayoutMerger = new JanusLayoutMerger();
			UIPanelLayout parentLayout = this.ParentLayout.a();
			UIPanelLayout uipanelLayout = new UIPanelLayout();
			janusLayoutMerger.MergeLayouts(uipanelLayout, parentLayout, this);
			return uipanelLayout;
		}

		// Token: 0x1700024B RID: 587
		// (get) Token: 0x06000DFC RID: 3580 RVA: 0x0004FE1D File Offset: 0x0004E01D
		[Browsable(false)]
		public UIPanelLayout ParentLayout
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

		// Token: 0x06000DFD RID: 3581 RVA: 0x0004FE34 File Offset: 0x0004E034
		internal UIPanelLayoutCollection a()
		{
			return this.a;
		}

		// Token: 0x06000DFE RID: 3582 RVA: 0x0004FE3C File Offset: 0x0004E03C
		internal void a(UIPanelLayoutCollection A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06000DFF RID: 3583 RVA: 0x0004FE48 File Offset: 0x0004E048
		public void Update()
		{
			if (this.IsCurrentLayout)
			{
				if (this.ParentLayout == null)
				{
					UIPanelLayout layout = this.a().GetLayout();
					this.b = layout.b;
					this.a = layout.a;
					this.b = false;
					return;
				}
				JanusLayoutMerger janusLayoutMerger = new JanusLayoutMerger();
				UIPanelLayout layout2 = this.a().GetLayout();
				janusLayoutMerger.CreateIncrementalLayout(this, this.ParentLayout.a(), layout2);
				this.b = false;
			}
		}

		// Token: 0x06000E00 RID: 3584 RVA: 0x0004FEC0 File Offset: 0x0004E0C0
		public void Save(Stream stream)
		{
			JanusLayoutWriter janusLayoutWriter = new JanusLayoutWriter(new PropertyValue(global::a.a("ᒾᒲᒹᓊᓗᓎᓕᒵᓊᓢᓘᓞᓝ"), this)
			{
				LayoutType = global::a.a("ᒳᓊᓗᓞᓜᒗᓀᓒᓗᓍᓘᓠᓜᒗᒾᒲᒗᒭᓘᓌᓔᒗᒾᒲᒹᓊᓗᓎᓕᒶᓊᓗᓊᓐᓎᓛ")
			}, true);
			janusLayoutWriter.FillStream(stream);
		}

		// Token: 0x06000E01 RID: 3585 RVA: 0x0004FF00 File Offset: 0x0004E100
		public void Save(XmlWriter xmlWriter)
		{
			JanusLayoutWriter janusLayoutWriter = new JanusLayoutWriter(new PropertyValue(global::a.a("ᒾᒲᒹᓊᓗᓎᓕᒵᓊᓢᓘᓞᓝ"), this)
			{
				LayoutType = global::a.a("ᒳᓊᓗᓞᓜᒗᓀᓒᓗᓍᓘᓠᓜᒗᒾᒲᒗᒭᓘᓌᓔᒗᒾᒲᒹᓊᓗᓎᓕᒶᓊᓗᓊᓐᓎᓛ")
			}, false);
			xmlWriter.WriteRaw(janusLayoutWriter.ToString());
		}

		// Token: 0x06000E02 RID: 3586 RVA: 0x0004FF44 File Offset: 0x0004E144
		public string GetXmlString()
		{
			JanusLayoutWriter janusLayoutWriter = new JanusLayoutWriter(new PropertyValue(global::a.a("ᒾᒲᒹᓊᓗᓎᓕᒵᓊᓢᓘᓞᓝ"), this)
			{
				LayoutType = global::a.a("ᒳᓊᓗᓞᓜᒗᓀᓒᓗᓍᓘᓠᓜᒗᒾᒲᒗᒭᓘᓌᓔᒗᒾᒲᒹᓊᓗᓎᓕᒶᓊᓗᓊᓐᓎᓛ")
			}, false);
			return janusLayoutWriter.ToString();
		}

		// Token: 0x06000E03 RID: 3587 RVA: 0x0004FF80 File Offset: 0x0004E180
		private void a(Stream A_1)
		{
			JanusLayoutReader janusLayoutReader = JanusLayoutReader.FromStream(A_1);
			if (janusLayoutReader[global::a.a("ᒾᒲᒹᓊᓗᓎᓕᒵᓊᓢᓘᓞᓝ")] == null)
			{
				throw new ArgumentException(global::a.a("ᒼᓝᓛᓎᓊᓖᒉᓏᓘᓛᓖᓊᓝᒉᓒᓜᒉᓗᓘᓝᒉᓛᓎᓌᓘᓐᓗᓒᓣᓊᓋᓕᓎ"));
			}
			janusLayoutReader.DeserializeObject(global::a.a("ᒾᒲᒹᓊᓗᓎᓕᒵᓊᓢᓘᓞᓝ"), this);
		}

		// Token: 0x06000E04 RID: 3588 RVA: 0x0004FFCC File Offset: 0x0004E1CC
		public object Clone()
		{
			UIPanelLayout uipanelLayout = new UIPanelLayout();
			uipanelLayout.a = this.a;
			uipanelLayout.b = this.b;
			foreach (object obj in this.a)
			{
				JanusLayoutReference reference = (JanusLayoutReference)obj;
				uipanelLayout.LayoutReferences.Add(reference);
			}
			uipanelLayout.a = this.a;
			uipanelLayout.c = this.c;
			return uipanelLayout;
		}

		// Token: 0x06000E05 RID: 3589 RVA: 0x00050064 File Offset: 0x0004E264
		public UIPanelLayout CloneLayout(bool includeChildren)
		{
			UIPanelLayout uipanelLayout = (UIPanelLayout)this.Clone();
			if (includeChildren)
			{
				foreach (object obj in this.b)
				{
					UIPanelLayout uipanelLayout2 = (UIPanelLayout)obj;
					uipanelLayout.b.Add(uipanelLayout2.CloneLayout(true));
				}
			}
			return uipanelLayout;
		}

		// Token: 0x06000E06 RID: 3590 RVA: 0x000500D8 File Offset: 0x0004E2D8
		public bool IsDirty()
		{
			if (!this.IsCurrentLayout)
			{
				return false;
			}
			if (this.b)
			{
				return true;
			}
			UIPanelLayout layout = this.a().GetLayout();
			return !layout.a(this.a());
		}

		// Token: 0x06000E07 RID: 3591 RVA: 0x00050116 File Offset: 0x0004E316
		private bool a(UIPanelLayout A_1)
		{
			return !(A_1.b != this.b) && A_1.LayoutReferences.Count <= 0 && this.LayoutReferences.Count <= 0;
		}

		// Token: 0x1700024C RID: 588
		// (get) Token: 0x06000E08 RID: 3592 RVA: 0x0005014C File Offset: 0x0004E34C
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x1700024D RID: 589
		// (get) Token: 0x06000E09 RID: 3593 RVA: 0x00050154 File Offset: 0x0004E354
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700024E RID: 590
		// (get) Token: 0x06000E0A RID: 3594 RVA: 0x00050157 File Offset: 0x0004E357
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06000E0B RID: 3595 RVA: 0x0005015C File Offset: 0x0004E35C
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

		// Token: 0x06000E0C RID: 3596 RVA: 0x00050314 File Offset: 0x0004E514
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

		// Token: 0x1700024F RID: 591
		// (get) Token: 0x06000E0D RID: 3597 RVA: 0x0005048C File Offset: 0x0004E68C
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

		// Token: 0x17000250 RID: 592
		// (get) Token: 0x06000E0E RID: 3598 RVA: 0x000504EC File Offset: 0x0004E6EC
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
				return this.a().PanelManager;
			}
		}

		// Token: 0x17000251 RID: 593
		// (get) Token: 0x06000E0F RID: 3599 RVA: 0x00050512 File Offset: 0x0004E712
		// (set) Token: 0x06000E10 RID: 3600 RVA: 0x0005051A File Offset: 0x0004E71A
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

		// Token: 0x17000252 RID: 594
		// (get) Token: 0x06000E11 RID: 3601 RVA: 0x00050523 File Offset: 0x0004E723
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public JanusLayoutReferenceCollection LayoutReferences
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000253 RID: 595
		// (get) Token: 0x06000E12 RID: 3602 RVA: 0x0005052B File Offset: 0x0004E72B
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public UIPanelLayoutCollection ChildLayouts
		{
			get
			{
				return this.b;
			}
		}

		// Token: 0x06000E13 RID: 3603 RVA: 0x00050534 File Offset: 0x0004E734
		internal void a()
		{
			if (this.ParentLayout != null && (this.b == global::a.a("") || !JanusLayoutMerger.IsIncrementalLayout(this.b)))
			{
				JanusLayoutMerger janusLayoutMerger = new JanusLayoutMerger();
				janusLayoutMerger.CreateIncrementalLayout(this, this.ParentLayout.a(), this);
			}
		}

		// Token: 0x06000E14 RID: 3604 RVA: 0x00050588 File Offset: 0x0004E788
		internal UIPanelLayout b()
		{
			if (this.a)
			{
				return this;
			}
			foreach (object obj in this.b)
			{
				UIPanelLayout uipanelLayout = (UIPanelLayout)obj;
				UIPanelLayout uipanelLayout2 = uipanelLayout.b();
				if (uipanelLayout2 != null)
				{
					return uipanelLayout2;
				}
			}
			return null;
		}

		// Token: 0x06000E15 RID: 3605 RVA: 0x000505F8 File Offset: 0x0004E7F8
		internal bool a()
		{
			return !JanusLayoutMerger.IsIncrementalLayout(this.b) || (this.ParentLayout != null && this.ParentLayout.a());
		}

		// Token: 0x17000254 RID: 596
		// (get) Token: 0x06000E16 RID: 3606 RVA: 0x0005061E File Offset: 0x0004E81E
		[Browsable(false)]
		public bool StandAlone
		{
			get
			{
				return !(this.b != global::a.a("")) || !JanusLayoutMerger.IsIncrementalLayout(this.b);
			}
		}

		// Token: 0x06000E17 RID: 3607 RVA: 0x00050648 File Offset: 0x0004E848
		public UIPanelLayout ConvertToStandAlone()
		{
			if (this.StandAlone)
			{
				return this.CloneLayout(false);
			}
			UIPanelLayout uipanelLayout = this.a();
			uipanelLayout.a = false;
			uipanelLayout.a = this.a;
			uipanelLayout.a = this.a;
			uipanelLayout.c = this.c;
			return uipanelLayout;
		}

		// Token: 0x040004F6 RID: 1270
		private UIPanelManager a;

		// Token: 0x040004F7 RID: 1271
		private string a = global::a.a("");

		// Token: 0x040004F8 RID: 1272
		private object a;

		// Token: 0x040004F9 RID: 1273
		private JanusCustomPropertyCollection a;

		// Token: 0x040004FA RID: 1274
		private string b = global::a.a("");

		// Token: 0x040004FB RID: 1275
		internal bool a;

		// Token: 0x040004FC RID: 1276
		private UIPanelLayoutCollection a;

		// Token: 0x040004FD RID: 1277
		private bool b;

		// Token: 0x040004FE RID: 1278
		private string c = global::a.a("");

		// Token: 0x040004FF RID: 1279
		private JanusLayoutReferenceCollection a;

		// Token: 0x04000500 RID: 1280
		private UIPanelLayoutCollection b;
	}
}
