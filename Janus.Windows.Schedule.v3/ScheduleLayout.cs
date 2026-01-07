using System;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.IO;
using System.Xml;
using Janus.Windows.Common;
using Janus.Windows.Common.Layouts;
using Janus.Windows.Schedule.Design;

namespace Janus.Windows.Schedule
{
	// Token: 0x02000089 RID: 137
	[DesignerSerializer(typeof(ScheduleLayoutSerializer), typeof(CodeDomSerializer))]
	[TypeConverter(typeof(ScheduleLayoutConverter))]
	public class ScheduleLayout : ICloneable, IJanusLayout, IJanusXmlLayoutsSupport
	{
		// Token: 0x06000C77 RID: 3191 RVA: 0x0005E3B0 File Offset: 0x0005C5B0
		public static ScheduleLayout FromStream(Stream stream)
		{
			ScheduleLayout scheduleLayout = new ScheduleLayout();
			scheduleLayout.a(stream);
			return scheduleLayout;
		}

		// Token: 0x06000C78 RID: 3192 RVA: 0x0005E3CC File Offset: 0x0005C5CC
		public static ScheduleLayout FromXMLString(string xmlString)
		{
			ScheduleLayout scheduleLayout = new ScheduleLayout();
			JanusLayoutReader janusLayoutReader = JanusLayoutReader.FromString(xmlString);
			PropertyValue propertyValue = janusLayoutReader[global::a.a("ᒼᓌᓑᓎᓍᓞᓕᓎᒵᓊᓢᓘᓞᓝ")];
			if (propertyValue == null)
			{
				throw new ArgumentException(global::a.a("ᒲᓗᓟᓊᓕᓒᓍᒉᓡᓖᓕᒉᓜᓝᓛᓒᓗᓐ"));
			}
			propertyValue.DeserializeObject(scheduleLayout);
			return scheduleLayout;
		}

		// Token: 0x06000C79 RID: 3193 RVA: 0x0005E414 File Offset: 0x0005C614
		public static ScheduleLayout FromXMLReader(XmlReader xmlReader)
		{
			ScheduleLayout scheduleLayout = new ScheduleLayout();
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.Load(xmlReader);
			JanusLayoutReader janusLayoutReader = JanusLayoutReader.FromParentNode(xmlDocument);
			PropertyValue propertyValue = janusLayoutReader[global::a.a("ᒼᓌᓑᓎᓍᓞᓕᓎᒵᓊᓢᓘᓞᓝ")];
			if (propertyValue == null)
			{
				throw new ArgumentException(global::a.a("ᒲᓗᓟᓊᓕᓒᓍᒉᓡᓖᓕ"));
			}
			propertyValue.DeserializeObject(scheduleLayout);
			return scheduleLayout;
		}

		// Token: 0x06000C7A RID: 3194 RVA: 0x0005E468 File Offset: 0x0005C668
		public ScheduleLayout()
		{
			this.b = new ScheduleLayoutCollection(this);
			this.a = new JanusLayoutReferenceCollection();
			this.b = null;
		}

		// Token: 0x06000C7B RID: 3195 RVA: 0x0005E4E4 File Offset: 0x0005C6E4
		internal Schedule a()
		{
			return this.a;
		}

		// Token: 0x06000C7C RID: 3196 RVA: 0x0005E4EC File Offset: 0x0005C6EC
		internal void a(Schedule A_1)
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

		// Token: 0x1700024F RID: 591
		// (get) Token: 0x06000C7D RID: 3197 RVA: 0x0005E517 File Offset: 0x0005C717
		// (set) Token: 0x06000C7E RID: 3198 RVA: 0x0005E520 File Offset: 0x0005C720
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

		// Token: 0x17000250 RID: 592
		// (get) Token: 0x06000C7F RID: 3199 RVA: 0x0005E577 File Offset: 0x0005C777
		// (set) Token: 0x06000C80 RID: 3200 RVA: 0x0005E57F File Offset: 0x0005C77F
		[TypeConverter("System.ComponentModel.StringConverter")]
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

		// Token: 0x06000C81 RID: 3201 RVA: 0x0005E588 File Offset: 0x0005C788
		internal PersistenceMode a()
		{
			return this.a;
		}

		// Token: 0x06000C82 RID: 3202 RVA: 0x0005E590 File Offset: 0x0005C790
		internal void a(PersistenceMode A_1)
		{
			this.a = A_1;
		}

		// Token: 0x17000251 RID: 593
		// (get) Token: 0x06000C83 RID: 3203 RVA: 0x0005E599 File Offset: 0x0005C799
		// (set) Token: 0x06000C84 RID: 3204 RVA: 0x0005E5A1 File Offset: 0x0005C7A1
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

		// Token: 0x17000252 RID: 594
		// (get) Token: 0x06000C85 RID: 3205 RVA: 0x0005E5AA File Offset: 0x0005C7AA
		// (set) Token: 0x06000C86 RID: 3206 RVA: 0x0005E5CC File Offset: 0x0005C7CC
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

		// Token: 0x06000C87 RID: 3207 RVA: 0x0005E604 File Offset: 0x0005C804
		internal ScheduleLayout a()
		{
			if (this.ParentLayout == null)
			{
				return this;
			}
			JanusLayoutMerger janusLayoutMerger = new JanusLayoutMerger();
			ScheduleLayout parentLayout = this.ParentLayout.a();
			ScheduleLayout scheduleLayout = new ScheduleLayout();
			janusLayoutMerger.MergeLayouts(scheduleLayout, parentLayout, this);
			scheduleLayout.d = this.DataMember;
			scheduleLayout.b = this.b;
			return scheduleLayout;
		}

		// Token: 0x06000C88 RID: 3208 RVA: 0x0005E655 File Offset: 0x0005C855
		internal Schedule b()
		{
			if (this.a != null)
			{
				return this.a.a();
			}
			return null;
		}

		// Token: 0x17000253 RID: 595
		// (get) Token: 0x06000C89 RID: 3209 RVA: 0x0005E66C File Offset: 0x0005C86C
		[Browsable(false)]
		public ScheduleLayout ParentLayout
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

		// Token: 0x06000C8A RID: 3210 RVA: 0x0005E683 File Offset: 0x0005C883
		internal ScheduleLayoutCollection a()
		{
			return this.a;
		}

		// Token: 0x06000C8B RID: 3211 RVA: 0x0005E68B File Offset: 0x0005C88B
		internal void a(ScheduleLayoutCollection A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06000C8C RID: 3212 RVA: 0x0005E694 File Offset: 0x0005C894
		public void Update()
		{
			if (this.a != null)
			{
				if (this.ParentLayout == null)
				{
					ScheduleLayout layout = this.a.GetLayout();
					this.b = layout.b;
					this.a = layout.a;
					this.b = layout.b;
					this.d = layout.d;
					this.b = false;
					return;
				}
				JanusLayoutMerger janusLayoutMerger = new JanusLayoutMerger();
				ScheduleLayout layout2 = this.a.GetLayout();
				this.b = layout2.b;
				this.d = layout2.d;
				janusLayoutMerger.CreateIncrementalLayout(this, this.ParentLayout.a(), layout2);
				this.b = false;
			}
		}

		// Token: 0x06000C8D RID: 3213 RVA: 0x0005E73C File Offset: 0x0005C93C
		public void Save(Stream stream)
		{
			JanusLayoutWriter janusLayoutWriter = new JanusLayoutWriter(new PropertyValue(global::a.a("ᒼᓌᓑᓎᓍᓞᓕᓎᒵᓊᓢᓘᓞᓝ"), this)
			{
				LayoutType = global::a.a("ᒳᓊᓗᓞᓜᒗᓀᓒᓗᓍᓘᓠᓜᒗᒼᓌᓑᓎᓍᓞᓕᓎᒗᒼᓌᓑᓎᓍᓞᓕᓎ")
			}, true);
			janusLayoutWriter.FillStream(stream);
		}

		// Token: 0x06000C8E RID: 3214 RVA: 0x0005E77C File Offset: 0x0005C97C
		public void Save(XmlWriter xmlWriter)
		{
			JanusLayoutWriter janusLayoutWriter = new JanusLayoutWriter(new PropertyValue(global::a.a("ᒼᓌᓑᓎᓍᓞᓕᓎᒵᓊᓢᓘᓞᓝ"), this)
			{
				LayoutType = global::a.a("ᒳᓊᓗᓞᓜᒗᓀᓒᓗᓍᓘᓠᓜᒗᒼᓌᓑᓎᓍᓞᓕᓎᒗᒼᓌᓑᓎᓍᓞᓕᓎ")
			}, false);
			xmlWriter.WriteRaw(janusLayoutWriter.ToString());
		}

		// Token: 0x06000C8F RID: 3215 RVA: 0x0005E7C0 File Offset: 0x0005C9C0
		public string GetXmlString()
		{
			JanusLayoutWriter janusLayoutWriter = new JanusLayoutWriter(new PropertyValue(global::a.a("ᒼᓌᓑᓎᓍᓞᓕᓎᒵᓊᓢᓘᓞᓝ"), this)
			{
				LayoutType = global::a.a("ᒳᓊᓗᓞᓜᒗᓀᓒᓗᓍᓘᓠᓜᒗᒼᓌᓑᓎᓍᓞᓕᓎᒗᒼᓌᓑᓎᓍᓞᓕᓎ")
			}, false);
			return janusLayoutWriter.ToString();
		}

		// Token: 0x06000C90 RID: 3216 RVA: 0x0005E7FC File Offset: 0x0005C9FC
		private void a(Stream A_1)
		{
			JanusLayoutReader janusLayoutReader = JanusLayoutReader.FromStream(A_1);
			if (janusLayoutReader[global::a.a("ᒼᓌᓑᓎᓍᓞᓕᓎᒵᓊᓢᓘᓞᓝ")] == null)
			{
				throw new ArgumentException(global::a.a("ᒼᓝᓛᓎᓊᓖᒉᓏᓘᓛᓖᓊᓝᒉᓒᓜᒉᓗᓘᓝᒉᓛᓎᓌᓘᓐᓗᓒᓣᓊᓋᓕᓎ"));
			}
			janusLayoutReader.DeserializeObject(global::a.a("ᒼᓌᓑᓎᓍᓞᓕᓎᒵᓊᓢᓘᓞᓝ"), this);
		}

		// Token: 0x06000C91 RID: 3217 RVA: 0x0005E848 File Offset: 0x0005CA48
		public object Clone()
		{
			ScheduleLayout scheduleLayout = new ScheduleLayout();
			scheduleLayout.a = this.a;
			scheduleLayout.b = this.b;
			foreach (object obj in this.a)
			{
				JanusLayoutReference reference = (JanusLayoutReference)obj;
				scheduleLayout.LayoutReferences.Add(reference);
			}
			scheduleLayout.d = this.d;
			scheduleLayout.b = this.b;
			scheduleLayout.a = this.a;
			scheduleLayout.c = this.c;
			return scheduleLayout;
		}

		// Token: 0x06000C92 RID: 3218 RVA: 0x0005E8F8 File Offset: 0x0005CAF8
		public ScheduleLayout CloneLayout(bool includeChildren)
		{
			ScheduleLayout scheduleLayout = (ScheduleLayout)this.Clone();
			if (includeChildren)
			{
				foreach (object obj in this.b)
				{
					ScheduleLayout scheduleLayout2 = (ScheduleLayout)obj;
					scheduleLayout.b.Add(scheduleLayout2.CloneLayout(true));
				}
			}
			return scheduleLayout;
		}

		// Token: 0x06000C93 RID: 3219 RVA: 0x0005E96C File Offset: 0x0005CB6C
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

		// Token: 0x06000C94 RID: 3220 RVA: 0x0005E9AC File Offset: 0x0005CBAC
		private bool a(ScheduleLayout A_1)
		{
			return this.b == A_1.b && !(this.d != A_1.d) && !(A_1.b != this.b) && A_1.LayoutReferences.Count <= 0 && this.LayoutReferences.Count <= 0;
		}

		// Token: 0x17000254 RID: 596
		// (get) Token: 0x06000C95 RID: 3221 RVA: 0x0005EA12 File Offset: 0x0005CC12
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000255 RID: 597
		// (get) Token: 0x06000C96 RID: 3222 RVA: 0x0005EA1A File Offset: 0x0005CC1A
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000256 RID: 598
		// (get) Token: 0x06000C97 RID: 3223 RVA: 0x0005EA1D File Offset: 0x0005CC1D
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06000C98 RID: 3224 RVA: 0x0005EA20 File Offset: 0x0005CC20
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

		// Token: 0x06000C99 RID: 3225 RVA: 0x0005EBAC File Offset: 0x0005CDAC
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
			if (this.a != null)
			{
				if (!(this.a is string))
				{
					writer.AddValue(global::a.a("ᒽᓊᓐᒽᓢᓙᓎᒷᓊᓖᓎ"), this.a.GetType().FullName);
				}
				writer.AddValue(global::a.a("ᒽᓊᓐ"), this.a);
			}
		}

		// Token: 0x17000257 RID: 599
		// (get) Token: 0x06000C9A RID: 3226 RVA: 0x0005ED00 File Offset: 0x0005CF00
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

		// Token: 0x17000258 RID: 600
		// (get) Token: 0x06000C9B RID: 3227 RVA: 0x0005ED60 File Offset: 0x0005CF60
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
					return this.b;
				}
				return this.a().Schedule;
			}
		}

		// Token: 0x17000259 RID: 601
		// (get) Token: 0x06000C9C RID: 3228 RVA: 0x0005ED8B File Offset: 0x0005CF8B
		// (set) Token: 0x06000C9D RID: 3229 RVA: 0x0005ED93 File Offset: 0x0005CF93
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

		// Token: 0x1700025A RID: 602
		// (get) Token: 0x06000C9E RID: 3230 RVA: 0x0005ED9C File Offset: 0x0005CF9C
		// (set) Token: 0x06000C9F RID: 3231 RVA: 0x0005EDA4 File Offset: 0x0005CFA4
		[Browsable(false)]
		[DefaultValue(null)]
		[Description("Represents the data source from which the Schedule control displays its data when this instance is the current layout.")]
		public object DataSource
		{
			get
			{
				return this.b;
			}
			set
			{
				if (this.b != value)
				{
					if (this.b is IComponent)
					{
						((IComponent)this.b).Disposed -= this.a;
					}
					this.b = value;
					if (this.b is IComponent)
					{
						((IComponent)this.b).Disposed += this.a;
					}
					if (this.a() != null)
					{
						this.a().SetDataBinding(this.b, this.d);
					}
				}
			}
		}

		// Token: 0x06000CA0 RID: 3232 RVA: 0x0005EE32 File Offset: 0x0005D032
		private void a(object A_1, EventArgs A_2)
		{
			this.DataSource = null;
		}

		// Token: 0x1700025B RID: 603
		// (get) Token: 0x06000CA1 RID: 3233 RVA: 0x0005EE3B File Offset: 0x0005D03B
		// (set) Token: 0x06000CA2 RID: 3234 RVA: 0x0005EE43 File Offset: 0x0005D043
		[Description("The name of a list in a data source from which the control displays its data.")]
		[DefaultValue("")]
		public string DataMember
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
					if (this.a() != null)
					{
						this.a().SetDataBinding(this.b, this.d);
					}
				}
			}
		}

		// Token: 0x06000CA3 RID: 3235 RVA: 0x0005EE79 File Offset: 0x0005D079
		public void SetDataBinding(object dataSource, string dataMember)
		{
			this.b = dataSource;
			this.d = dataMember;
			if (this.a != null)
			{
				this.a.SetDataBinding(this.b, this.d);
			}
		}

		// Token: 0x1700025C RID: 604
		// (get) Token: 0x06000CA4 RID: 3236 RVA: 0x0005EEA8 File Offset: 0x0005D0A8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public JanusLayoutReferenceCollection LayoutReferences
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x1700025D RID: 605
		// (get) Token: 0x06000CA5 RID: 3237 RVA: 0x0005EEB0 File Offset: 0x0005D0B0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Browsable(false)]
		public ScheduleLayoutCollection ChildLayouts
		{
			get
			{
				return this.b;
			}
		}

		// Token: 0x06000CA6 RID: 3238 RVA: 0x0005EEB8 File Offset: 0x0005D0B8
		internal void a()
		{
			if (this.ParentLayout != null && (this.b == global::a.a("") || !JanusLayoutMerger.IsIncrementalLayout(this.b)))
			{
				JanusLayoutMerger janusLayoutMerger = new JanusLayoutMerger();
				janusLayoutMerger.CreateIncrementalLayout(this, this.ParentLayout.a(), this);
			}
		}

		// Token: 0x06000CA7 RID: 3239 RVA: 0x0005EF0C File Offset: 0x0005D10C
		internal ScheduleLayout b()
		{
			if (this.a)
			{
				return this;
			}
			foreach (object obj in this.b)
			{
				ScheduleLayout scheduleLayout = (ScheduleLayout)obj;
				ScheduleLayout scheduleLayout2 = scheduleLayout.b();
				if (scheduleLayout2 != null)
				{
					return scheduleLayout2;
				}
			}
			return null;
		}

		// Token: 0x06000CA8 RID: 3240 RVA: 0x0005EF7C File Offset: 0x0005D17C
		internal bool a()
		{
			return !JanusLayoutMerger.IsIncrementalLayout(this.b) || (this.ParentLayout != null && this.ParentLayout.a());
		}

		// Token: 0x1700025E RID: 606
		// (get) Token: 0x06000CA9 RID: 3241 RVA: 0x0005EFA2 File Offset: 0x0005D1A2
		[Browsable(false)]
		public bool StandAlone
		{
			get
			{
				return !(this.b != global::a.a("")) || !JanusLayoutMerger.IsIncrementalLayout(this.b);
			}
		}

		// Token: 0x06000CAA RID: 3242 RVA: 0x0005EFCC File Offset: 0x0005D1CC
		public ScheduleLayout ConvertToStandAlone()
		{
			if (this.StandAlone)
			{
				return this.CloneLayout(false);
			}
			ScheduleLayout scheduleLayout = this.a();
			scheduleLayout.d = this.d;
			scheduleLayout.b = this.b;
			scheduleLayout.a = false;
			scheduleLayout.a = this.a;
			scheduleLayout.a = this.a;
			scheduleLayout.c = this.c;
			return scheduleLayout;
		}

		// Token: 0x040005EA RID: 1514
		private Schedule a;

		// Token: 0x040005EB RID: 1515
		private string a = global::a.a("");

		// Token: 0x040005EC RID: 1516
		private object a;

		// Token: 0x040005ED RID: 1517
		private PersistenceMode a = PersistenceMode.All;

		// Token: 0x040005EE RID: 1518
		private string b = global::a.a("");

		// Token: 0x040005EF RID: 1519
		internal bool a;

		// Token: 0x040005F0 RID: 1520
		private ScheduleLayoutCollection a;

		// Token: 0x040005F1 RID: 1521
		private bool b;

		// Token: 0x040005F2 RID: 1522
		internal Schedule b;

		// Token: 0x040005F3 RID: 1523
		private string c = global::a.a("");

		// Token: 0x040005F4 RID: 1524
		private object b;

		// Token: 0x040005F5 RID: 1525
		private string d = global::a.a("");

		// Token: 0x040005F6 RID: 1526
		private JanusLayoutReferenceCollection a;

		// Token: 0x040005F7 RID: 1527
		private ScheduleLayoutCollection b;
	}
}
