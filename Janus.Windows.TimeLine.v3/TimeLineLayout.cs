using System;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.IO;
using System.Xml;
using Janus.Windows.Common;
using Janus.Windows.Common.Layouts;
using Janus.Windows.TimeLine.Design;

namespace Janus.Windows.TimeLine
{
	// Token: 0x0200003F RID: 63
	[DesignerSerializer(typeof(TimeLineLayoutSerializer), typeof(CodeDomSerializer))]
	[TypeConverter(typeof(TimeLineLayoutConverter))]
	public class TimeLineLayout : ICloneable, IJanusLayout, IJanusXmlLayoutsSupport
	{
		// Token: 0x06000769 RID: 1897 RVA: 0x0002E0EC File Offset: 0x0002C2EC
		public static TimeLineLayout FromStream(Stream stream)
		{
			TimeLineLayout timeLineLayout = new TimeLineLayout();
			timeLineLayout.a(stream);
			return timeLineLayout;
		}

		// Token: 0x0600076A RID: 1898 RVA: 0x0002E108 File Offset: 0x0002C308
		public static TimeLineLayout FromXMLString(string xmlString)
		{
			TimeLineLayout timeLineLayout = new TimeLineLayout();
			JanusLayoutReader janusLayoutReader = JanusLayoutReader.FromString(xmlString);
			PropertyValue propertyValue = janusLayoutReader[global::a.a("ᒽᓒᓖᓎᒵᓒᓗᓎᒵᓊᓢᓘᓞᓝ")];
			if (propertyValue == null)
			{
				throw new ArgumentException(global::a.a("ᒲᓗᓟᓊᓕᓒᓍᒉᓡᓖᓕᒉᓜᓝᓛᓒᓗᓐ"));
			}
			propertyValue.DeserializeObject(timeLineLayout);
			return timeLineLayout;
		}

		// Token: 0x0600076B RID: 1899 RVA: 0x0002E150 File Offset: 0x0002C350
		public static TimeLineLayout FromXMLReader(XmlReader xmlReader)
		{
			TimeLineLayout timeLineLayout = new TimeLineLayout();
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.Load(xmlReader);
			JanusLayoutReader janusLayoutReader = JanusLayoutReader.FromParentNode(xmlDocument);
			PropertyValue propertyValue = janusLayoutReader[global::a.a("ᒽᓒᓖᓎᒵᓒᓗᓎᒵᓊᓢᓘᓞᓝ")];
			if (propertyValue == null)
			{
				throw new ArgumentException(global::a.a("ᒲᓗᓟᓊᓕᓒᓍᒉᓡᓖᓕ"));
			}
			propertyValue.DeserializeObject(timeLineLayout);
			return timeLineLayout;
		}

		// Token: 0x0600076C RID: 1900 RVA: 0x0002E1A4 File Offset: 0x0002C3A4
		public TimeLineLayout()
		{
			this.b = new TimeLineLayoutCollection(this);
			this.a = new JanusLayoutReferenceCollection();
		}

		// Token: 0x0600076D RID: 1901 RVA: 0x0002E219 File Offset: 0x0002C419
		internal TimeLine a()
		{
			if (this.a != null)
			{
				return this.a.a();
			}
			return null;
		}

		// Token: 0x17000178 RID: 376
		// (get) Token: 0x0600076E RID: 1902 RVA: 0x0002E230 File Offset: 0x0002C430
		[Browsable(false)]
		public TimeLineLayout ParentLayout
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

		// Token: 0x0600076F RID: 1903 RVA: 0x0002E247 File Offset: 0x0002C447
		internal TimeLine b()
		{
			return this.a;
		}

		// Token: 0x06000770 RID: 1904 RVA: 0x0002E24F File Offset: 0x0002C44F
		internal void a(TimeLine A_1)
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

		// Token: 0x17000179 RID: 377
		// (get) Token: 0x06000771 RID: 1905 RVA: 0x0002E27A File Offset: 0x0002C47A
		// (set) Token: 0x06000772 RID: 1906 RVA: 0x0002E284 File Offset: 0x0002C484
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

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x06000773 RID: 1907 RVA: 0x0002E2DB File Offset: 0x0002C4DB
		// (set) Token: 0x06000774 RID: 1908 RVA: 0x0002E2E3 File Offset: 0x0002C4E3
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

		// Token: 0x06000775 RID: 1909 RVA: 0x0002E2EC File Offset: 0x0002C4EC
		internal PersistenceMode a()
		{
			return this.a;
		}

		// Token: 0x06000776 RID: 1910 RVA: 0x0002E2F4 File Offset: 0x0002C4F4
		internal void a(PersistenceMode A_1)
		{
			this.a = A_1;
		}

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x06000777 RID: 1911 RVA: 0x0002E2FD File Offset: 0x0002C4FD
		// (set) Token: 0x06000778 RID: 1912 RVA: 0x0002E305 File Offset: 0x0002C505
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

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x06000779 RID: 1913 RVA: 0x0002E30E File Offset: 0x0002C50E
		// (set) Token: 0x0600077A RID: 1914 RVA: 0x0002E330 File Offset: 0x0002C530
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

		// Token: 0x0600077B RID: 1915 RVA: 0x0002E368 File Offset: 0x0002C568
		internal TimeLineLayout a()
		{
			if (this.ParentLayout == null)
			{
				return this;
			}
			JanusLayoutMerger janusLayoutMerger = new JanusLayoutMerger();
			TimeLineLayout parentLayout = this.ParentLayout.a();
			TimeLineLayout timeLineLayout = new TimeLineLayout();
			janusLayoutMerger.MergeLayouts(timeLineLayout, parentLayout, this);
			timeLineLayout.d = this.DataMember;
			timeLineLayout.b = this.b;
			return timeLineLayout;
		}

		// Token: 0x0600077C RID: 1916 RVA: 0x0002E3B9 File Offset: 0x0002C5B9
		internal TimeLineLayoutCollection a()
		{
			return this.a;
		}

		// Token: 0x0600077D RID: 1917 RVA: 0x0002E3C1 File Offset: 0x0002C5C1
		internal void a(TimeLineLayoutCollection A_1)
		{
			this.a = A_1;
		}

		// Token: 0x0600077E RID: 1918 RVA: 0x0002E3CC File Offset: 0x0002C5CC
		public void Update()
		{
			if (this.a != null)
			{
				if (this.ParentLayout == null)
				{
					TimeLineLayout layout = this.a.GetLayout();
					this.b = layout.b;
					this.a = layout.LayoutReferences;
					this.b = layout.b;
					this.d = layout.d;
					this.b = false;
					return;
				}
				JanusLayoutMerger janusLayoutMerger = new JanusLayoutMerger();
				TimeLineLayout layout2 = this.a.GetLayout();
				this.b = layout2.b;
				this.d = layout2.d;
				janusLayoutMerger.CreateIncrementalLayout(this, this.ParentLayout.a(), layout2);
				this.b = false;
			}
		}

		// Token: 0x0600077F RID: 1919 RVA: 0x0002E474 File Offset: 0x0002C674
		public void Save(Stream stream)
		{
			JanusLayoutWriter janusLayoutWriter = new JanusLayoutWriter(new PropertyValue(global::a.a("ᒽᓒᓖᓎᒵᓒᓗᓎᒵᓊᓢᓘᓞᓝ"), this)
			{
				LayoutType = global::a.a("ᒳᓊᓗᓞᓜᒗᓀᓒᓗᓍᓘᓠᓜᒗᒽᓒᓖᓎᒵᓒᓗᓎᒗᒽᓒᓖᓎᒵᓒᓗᓎ")
			}, true);
			janusLayoutWriter.FillStream(stream);
		}

		// Token: 0x06000780 RID: 1920 RVA: 0x0002E4B4 File Offset: 0x0002C6B4
		public void Save(XmlWriter xmlWriter)
		{
			JanusLayoutWriter janusLayoutWriter = new JanusLayoutWriter(new PropertyValue(global::a.a("ᒽᓒᓖᓎᒵᓒᓗᓎᒵᓊᓢᓘᓞᓝ"), this)
			{
				LayoutType = global::a.a("ᒳᓊᓗᓞᓜᒗᓀᓒᓗᓍᓘᓠᓜᒗᒽᓒᓖᓎᒵᓒᓗᓎᒗᒽᓒᓖᓎᒵᓒᓗᓎ")
			}, false);
			xmlWriter.WriteRaw(janusLayoutWriter.ToString());
		}

		// Token: 0x06000781 RID: 1921 RVA: 0x0002E4F8 File Offset: 0x0002C6F8
		public string GetXmlString()
		{
			JanusLayoutWriter janusLayoutWriter = new JanusLayoutWriter(new PropertyValue(global::a.a("ᒽᓒᓖᓎᒵᓒᓗᓎᒵᓊᓢᓘᓞᓝ"), this)
			{
				LayoutType = global::a.a("ᒳᓊᓗᓞᓜᒗᓀᓒᓗᓍᓘᓠᓜᒗᒽᓒᓖᓎᒵᓒᓗᓎᒗᒽᓒᓖᓎᒵᓒᓗᓎ")
			}, false);
			return janusLayoutWriter.ToString();
		}

		// Token: 0x06000782 RID: 1922 RVA: 0x0002E534 File Offset: 0x0002C734
		private void a(Stream A_1)
		{
			JanusLayoutReader janusLayoutReader = JanusLayoutReader.FromStream(A_1);
			if (janusLayoutReader[global::a.a("ᒽᓒᓖᓎᒵᓒᓗᓎᒵᓊᓢᓘᓞᓝ")] == null)
			{
				throw new ArgumentException(global::a.a("ᒼᓝᓛᓎᓊᓖᒉᓏᓘᓛᓖᓊᓝᒉᓒᓜᒉᓗᓘᓝᒉᓛᓎᓌᓘᓐᓗᓒᓣᓊᓋᓕᓎ"));
			}
			janusLayoutReader.DeserializeObject(global::a.a("ᒽᓒᓖᓎᒵᓒᓗᓎᒵᓊᓢᓘᓞᓝ"), this);
		}

		// Token: 0x06000783 RID: 1923 RVA: 0x0002E580 File Offset: 0x0002C780
		public object Clone()
		{
			TimeLineLayout timeLineLayout = new TimeLineLayout();
			timeLineLayout.a = this.a;
			foreach (object obj in this.a)
			{
				JanusLayoutReference reference = (JanusLayoutReference)obj;
				timeLineLayout.LayoutReferences.Add(reference);
			}
			timeLineLayout.b = this.b;
			timeLineLayout.d = this.d;
			timeLineLayout.b = this.b;
			timeLineLayout.c = this.c;
			timeLineLayout.a = this.a;
			return timeLineLayout;
		}

		// Token: 0x06000784 RID: 1924 RVA: 0x0002E630 File Offset: 0x0002C830
		public TimeLineLayout CloneLayout(bool includeChildren)
		{
			TimeLineLayout timeLineLayout = (TimeLineLayout)this.Clone();
			if (includeChildren)
			{
				foreach (object obj in this.b)
				{
					TimeLineLayout timeLineLayout2 = (TimeLineLayout)obj;
					timeLineLayout.b.Add(timeLineLayout2.CloneLayout(true));
				}
			}
			return timeLineLayout;
		}

		// Token: 0x06000785 RID: 1925 RVA: 0x0002E6A4 File Offset: 0x0002C8A4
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

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x06000786 RID: 1926 RVA: 0x0002E6E2 File Offset: 0x0002C8E2
		// (set) Token: 0x06000787 RID: 1927 RVA: 0x0002E6EA File Offset: 0x0002C8EA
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

		// Token: 0x06000788 RID: 1928 RVA: 0x0002E6F4 File Offset: 0x0002C8F4
		private bool a(TimeLineLayout A_1)
		{
			return this.b == A_1.b && !(this.d != A_1.d) && !(A_1.b != this.b) && A_1.LayoutReferences.Count <= 0 && this.a.Count <= 0;
		}

		// Token: 0x06000789 RID: 1929 RVA: 0x0002E75C File Offset: 0x0002C95C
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

		// Token: 0x0600078A RID: 1930 RVA: 0x0002E8E8 File Offset: 0x0002CAE8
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

		// Token: 0x1700017E RID: 382
		// (get) Token: 0x0600078B RID: 1931 RVA: 0x0002EA3C File Offset: 0x0002CC3C
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x1700017F RID: 383
		// (get) Token: 0x0600078C RID: 1932 RVA: 0x0002EA44 File Offset: 0x0002CC44
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000180 RID: 384
		// (get) Token: 0x0600078D RID: 1933 RVA: 0x0002EA47 File Offset: 0x0002CC47
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x0600078E RID: 1934 RVA: 0x0002EA4C File Offset: 0x0002CC4C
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

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x0600078F RID: 1935 RVA: 0x0002EAAC File Offset: 0x0002CCAC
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
				return this.a().b();
			}
		}

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x06000790 RID: 1936 RVA: 0x0002EAD7 File Offset: 0x0002CCD7
		// (set) Token: 0x06000791 RID: 1937 RVA: 0x0002EAE0 File Offset: 0x0002CCE0
		[DefaultValue(null)]
		[Description("Represents the data source from which the TimeLine control displays its data when this instance is the current layout.")]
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
					if (this.a != null)
					{
						this.a.SetDataBinding(this.b, this.d);
					}
				}
			}
		}

		// Token: 0x06000792 RID: 1938 RVA: 0x0002EB6E File Offset: 0x0002CD6E
		private void a(object A_1, EventArgs A_2)
		{
			this.DataSource = null;
		}

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x06000793 RID: 1939 RVA: 0x0002EB77 File Offset: 0x0002CD77
		// (set) Token: 0x06000794 RID: 1940 RVA: 0x0002EB7F File Offset: 0x0002CD7F
		[DefaultValue("")]
		[Description("The name of a list in a data source from which the control displays its data.")]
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
					if (this.a != null)
					{
						this.a.SetDataBinding(this.b, this.d);
					}
				}
			}
		}

		// Token: 0x06000795 RID: 1941 RVA: 0x0002EBB5 File Offset: 0x0002CDB5
		public void SetDataBinding(object dataSource, string dataMember)
		{
			this.b = dataSource;
			this.d = dataMember;
			if (this.a != null)
			{
				this.a.SetDataBinding(this.b, this.d);
			}
		}

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x06000796 RID: 1942 RVA: 0x0002EBE4 File Offset: 0x0002CDE4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public TimeLineLayoutCollection ChildLayouts
		{
			get
			{
				return this.b;
			}
		}

		// Token: 0x06000797 RID: 1943 RVA: 0x0002EBEC File Offset: 0x0002CDEC
		internal void a()
		{
			if (this.ParentLayout != null && (this.b == global::a.a("") || !JanusLayoutMerger.IsIncrementalLayout(this.b)))
			{
				JanusLayoutMerger janusLayoutMerger = new JanusLayoutMerger();
				janusLayoutMerger.CreateIncrementalLayout(this, this.ParentLayout.a(), this);
			}
		}

		// Token: 0x06000798 RID: 1944 RVA: 0x0002EC40 File Offset: 0x0002CE40
		internal TimeLineLayout b()
		{
			if (this.a)
			{
				return this;
			}
			foreach (object obj in this.b)
			{
				TimeLineLayout timeLineLayout = (TimeLineLayout)obj;
				TimeLineLayout timeLineLayout2 = timeLineLayout.b();
				if (timeLineLayout2 != null)
				{
					return timeLineLayout2;
				}
			}
			return null;
		}

		// Token: 0x06000799 RID: 1945 RVA: 0x0002ECB0 File Offset: 0x0002CEB0
		internal bool a()
		{
			return !JanusLayoutMerger.IsIncrementalLayout(this.b) || (this.ParentLayout != null && this.ParentLayout.a());
		}

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x0600079A RID: 1946 RVA: 0x0002ECD6 File Offset: 0x0002CED6
		[Browsable(false)]
		public bool StandAlone
		{
			get
			{
				return !(this.b != global::a.a("")) || !JanusLayoutMerger.IsIncrementalLayout(this.b);
			}
		}

		// Token: 0x0600079B RID: 1947 RVA: 0x0002ED00 File Offset: 0x0002CF00
		public TimeLineLayout ConvertToStandAlone()
		{
			if (this.StandAlone)
			{
				return this.CloneLayout(false);
			}
			TimeLineLayout timeLineLayout = this.a();
			timeLineLayout.d = this.d;
			timeLineLayout.b = this.b;
			timeLineLayout.a = false;
			timeLineLayout.a = this.a;
			timeLineLayout.a = this.a;
			timeLineLayout.c = this.c;
			return timeLineLayout;
		}

		// Token: 0x17000187 RID: 391
		// (get) Token: 0x0600079C RID: 1948 RVA: 0x0002ED68 File Offset: 0x0002CF68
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

		// Token: 0x0400031D RID: 797
		private TimeLine a;

		// Token: 0x0400031E RID: 798
		private string a = global::a.a("");

		// Token: 0x0400031F RID: 799
		private object a;

		// Token: 0x04000320 RID: 800
		private PersistenceMode a = PersistenceMode.All;

		// Token: 0x04000321 RID: 801
		private string b = global::a.a("");

		// Token: 0x04000322 RID: 802
		internal bool a;

		// Token: 0x04000323 RID: 803
		private TimeLineLayoutCollection a;

		// Token: 0x04000324 RID: 804
		private bool b;

		// Token: 0x04000325 RID: 805
		private string c = global::a.a("");

		// Token: 0x04000326 RID: 806
		internal TimeLine b;

		// Token: 0x04000327 RID: 807
		private object b;

		// Token: 0x04000328 RID: 808
		private string d = global::a.a("");

		// Token: 0x04000329 RID: 809
		private TimeLineLayoutCollection b;

		// Token: 0x0400032A RID: 810
		private JanusLayoutReferenceCollection a;
	}
}
