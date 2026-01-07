using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.IO;
using System.Windows.Forms;
using System.Xml;
using Janus.Windows.Common;
using Janus.Windows.Common.Layouts;
using Janus.Windows.GridEX.Design;

namespace Janus.Windows.GridEX
{
	// Token: 0x02000044 RID: 68
	[DesignerSerializer(typeof(GridEXLayoutSerializer), typeof(CodeDomSerializer))]
	[TypeConverter(typeof(GridEXLayoutConverter))]
	public class GridEXLayout : ICloneable, IJanusLayout, IJanusXmlLayoutsSupport
	{
		// Token: 0x06000D06 RID: 3334 RVA: 0x0005C22C File Offset: 0x0005A42C
		public static GridEXLayout FromStream(Stream stream)
		{
			GridEXLayout gridEXLayout = new GridEXLayout();
			gridEXLayout.a(stream);
			return gridEXLayout;
		}

		// Token: 0x06000D07 RID: 3335 RVA: 0x0005C248 File Offset: 0x0005A448
		public static GridEXLayout FromXMLString(string xmlString)
		{
			GridEXLayout gridEXLayout = new GridEXLayout();
			JanusLayoutReader janusLayoutReader = JanusLayoutReader.FromString(xmlString);
			PropertyValue propertyValue = janusLayoutReader[global::a.a("ᒰᓛᓒᓍᒮᓁᒵᓊᓢᓘᓞᓝ")];
			if (propertyValue == null)
			{
				throw new ArgumentException(global::a.a("ᒲᓗᓟᓊᓕᓒᓍᒉᓡᓖᓕᒉᓜᓝᓛᓒᓗᓐ"));
			}
			propertyValue.DeserializeObject(gridEXLayout);
			return gridEXLayout;
		}

		// Token: 0x06000D08 RID: 3336 RVA: 0x0005C290 File Offset: 0x0005A490
		public static GridEXLayout FromXMLReader(XmlReader xmlReader)
		{
			GridEXLayout gridEXLayout = new GridEXLayout();
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.Load(xmlReader);
			JanusLayoutReader janusLayoutReader = JanusLayoutReader.FromParentNode(xmlDocument);
			PropertyValue propertyValue = janusLayoutReader[global::a.a("ᒰᓛᓒᓍᒮᓁᒵᓊᓢᓘᓞᓝ")];
			if (propertyValue == null)
			{
				throw new ArgumentException(global::a.a("ᒲᓗᓟᓊᓕᓒᓍᒉᓡᓖᓕ"));
			}
			propertyValue.DeserializeObject(gridEXLayout);
			return gridEXLayout;
		}

		// Token: 0x06000D09 RID: 3337 RVA: 0x0005C2E4 File Offset: 0x0005A4E4
		public GridEXLayout()
		{
			this.b = new GridEXLayoutCollection(this);
			this.a = new JanusLayoutReferenceCollection();
		}

		// Token: 0x06000D0A RID: 3338 RVA: 0x0005C356 File Offset: 0x0005A556
		internal GridEX a()
		{
			if (this.a != null)
			{
				return this.a.a();
			}
			return null;
		}

		// Token: 0x06000D0B RID: 3339 RVA: 0x0005C36D File Offset: 0x0005A56D
		internal GridEX b()
		{
			return this.a;
		}

		// Token: 0x06000D0C RID: 3340 RVA: 0x0005C375 File Offset: 0x0005A575
		internal void a(GridEX A_1)
		{
			if (this.a != A_1)
			{
				if (A_1 == null)
				{
					this.b = false;
				}
				this.a = A_1;
				if (this.a != null)
				{
					this.b = true;
				}
			}
		}

		// Token: 0x170002E7 RID: 743
		// (get) Token: 0x06000D0D RID: 3341 RVA: 0x0005C3A0 File Offset: 0x0005A5A0
		[Browsable(false)]
		public GridEXLayout ParentLayout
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

		// Token: 0x170002E8 RID: 744
		// (get) Token: 0x06000D0E RID: 3342 RVA: 0x0005C3B7 File Offset: 0x0005A5B7
		// (set) Token: 0x06000D0F RID: 3343 RVA: 0x0005C3C0 File Offset: 0x0005A5C0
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

		// Token: 0x170002E9 RID: 745
		// (get) Token: 0x06000D10 RID: 3344 RVA: 0x0005C417 File Offset: 0x0005A617
		// (set) Token: 0x06000D11 RID: 3345 RVA: 0x0005C41F File Offset: 0x0005A61F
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

		// Token: 0x06000D12 RID: 3346 RVA: 0x0005C428 File Offset: 0x0005A628
		internal PersistenceMode a()
		{
			return this.a;
		}

		// Token: 0x06000D13 RID: 3347 RVA: 0x0005C430 File Offset: 0x0005A630
		internal void a(PersistenceMode A_1)
		{
			if (A_1 != this.a)
			{
				this.a = A_1;
			}
		}

		// Token: 0x170002EA RID: 746
		// (get) Token: 0x06000D14 RID: 3348 RVA: 0x0005C442 File Offset: 0x0005A642
		// (set) Token: 0x06000D15 RID: 3349 RVA: 0x0005C44A File Offset: 0x0005A64A
		[Localizable(true)]
		[DefaultValue("")]
		[Browsable(false)]
		public string LayoutString
		{
			get
			{
				return this.b;
			}
			set
			{
				if (value == null)
				{
					value = global::a.a("");
				}
				if (this.b != value)
				{
					this.b = value;
				}
			}
		}

		// Token: 0x170002EB RID: 747
		// (get) Token: 0x06000D16 RID: 3350 RVA: 0x0005C470 File Offset: 0x0005A670
		// (set) Token: 0x06000D17 RID: 3351 RVA: 0x0005C492 File Offset: 0x0005A692
		[DefaultValue(false)]
		[Browsable(false)]
		public bool IsCurrentLayout
		{
			get
			{
				if (this.a() != null)
				{
					return this.a().CurrentLayout == this;
				}
				return this.b;
			}
			set
			{
				if (this.a == null)
				{
					this.b = value;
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

		// Token: 0x06000D18 RID: 3352 RVA: 0x0005C4CA File Offset: 0x0005A6CA
		internal GridEXLayoutCollection a()
		{
			return this.a;
		}

		// Token: 0x06000D19 RID: 3353 RVA: 0x0005C4D2 File Offset: 0x0005A6D2
		internal void a(GridEXLayoutCollection A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06000D1A RID: 3354 RVA: 0x0005C4DC File Offset: 0x0005A6DC
		internal GridEXLayout a()
		{
			if (this.ParentLayout == null)
			{
				return this;
			}
			JanusLayoutMerger janusLayoutMerger = new JanusLayoutMerger();
			GridEXLayout parentLayout = this.ParentLayout.a();
			GridEXLayout gridEXLayout = new GridEXLayout();
			janusLayoutMerger.MergeLayouts(gridEXLayout, parentLayout, this);
			gridEXLayout.c = this.DataMember;
			gridEXLayout.b = this.b;
			return gridEXLayout;
		}

		// Token: 0x06000D1B RID: 3355 RVA: 0x0005C530 File Offset: 0x0005A730
		public void Update()
		{
			if (this.a != null)
			{
				if (this.ParentLayout == null)
				{
					GridEXLayout layout = this.a.GetLayout();
					this.b = layout.b;
					this.a = layout.LayoutReferences;
					this.b = layout.b;
					this.c = layout.c;
					this.a = false;
					if (this.b == null || this.b.Count <= 0)
					{
						return;
					}
					using (IEnumerator enumerator = this.b.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							object obj = enumerator.Current;
							GridEXLayout gridEXLayout = (GridEXLayout)obj;
						}
						return;
					}
				}
				JanusLayoutMerger janusLayoutMerger = new JanusLayoutMerger();
				GridEXLayout layout2 = this.a.GetLayout();
				this.b = layout2.b;
				this.c = layout2.c;
				janusLayoutMerger.CreateIncrementalLayout(this, this.ParentLayout.a(), layout2);
				this.a = false;
			}
		}

		// Token: 0x06000D1C RID: 3356 RVA: 0x0005C63C File Offset: 0x0005A83C
		public void Save(Stream stream)
		{
			JanusLayoutWriter janusLayoutWriter = new JanusLayoutWriter(new PropertyValue(global::a.a("ᒰᓛᓒᓍᒮᓁᒵᓊᓢᓘᓞᓝ"), this)
			{
				LayoutType = global::a.a("ᒳᓊᓗᓞᓜᒗᓀᓒᓗᓍᓘᓠᓜᒗᒰᓛᓒᓍᒮᓁᒗᒰᓛᓒᓍᒮᓁ")
			}, true);
			janusLayoutWriter.FillStream(stream);
		}

		// Token: 0x06000D1D RID: 3357 RVA: 0x0005C67C File Offset: 0x0005A87C
		public void Save(XmlWriter xmlWriter)
		{
			JanusLayoutWriter janusLayoutWriter = new JanusLayoutWriter(new PropertyValue(global::a.a("ᒰᓛᓒᓍᒮᓁᒵᓊᓢᓘᓞᓝ"), this)
			{
				LayoutType = global::a.a("ᒳᓊᓗᓞᓜᒗᓀᓒᓗᓍᓘᓠᓜᒗᒰᓛᓒᓍᒮᓁᒗᒰᓛᓒᓍᒮᓁ")
			}, false);
			xmlWriter.WriteRaw(janusLayoutWriter.ToString());
		}

		// Token: 0x06000D1E RID: 3358 RVA: 0x0005C6C0 File Offset: 0x0005A8C0
		public string GetXmlString()
		{
			JanusLayoutWriter janusLayoutWriter = new JanusLayoutWriter(new PropertyValue(global::a.a("ᒰᓛᓒᓍᒮᓁᒵᓊᓢᓘᓞᓝ"), this)
			{
				LayoutType = global::a.a("ᒳᓊᓗᓞᓜᒗᓀᓒᓗᓍᓘᓠᓜᒗᒰᓛᓒᓍᒮᓁᒗᒰᓛᓒᓍᒮᓁ")
			}, false);
			return janusLayoutWriter.ToString();
		}

		// Token: 0x06000D1F RID: 3359 RVA: 0x0005C6FC File Offset: 0x0005A8FC
		private void a(Stream A_1)
		{
			JanusLayoutReader janusLayoutReader = JanusLayoutReader.FromStream(A_1);
			if (janusLayoutReader[global::a.a("ᒰᓛᓒᓍᒮᓁᒵᓊᓢᓘᓞᓝ")] == null)
			{
				throw new ArgumentException(global::a.a("ᒼᓝᓛᓎᓊᓖᒉᓏᓘᓛᓖᓊᓝᒉᓒᓜᒉᓗᓘᓝᒉᓛᓎᓌᓘᓐᓗᓒᓣᓊᓋᓕᓎ"));
			}
			janusLayoutReader.DeserializeObject(global::a.a("ᒰᓛᓒᓍᒮᓁᒵᓊᓢᓘᓞᓝ"), this);
		}

		// Token: 0x06000D20 RID: 3360 RVA: 0x0005C748 File Offset: 0x0005A948
		public object Clone()
		{
			GridEXLayout gridEXLayout = new GridEXLayout();
			gridEXLayout.a = this.a;
			gridEXLayout.d = this.d;
			gridEXLayout.b = this.b;
			foreach (object obj in this.a)
			{
				JanusLayoutReference reference = (JanusLayoutReference)obj;
				gridEXLayout.LayoutReferences.Add(reference);
			}
			gridEXLayout.c = this.c;
			gridEXLayout.b = this.b;
			gridEXLayout.a = this.a;
			return gridEXLayout;
		}

		// Token: 0x06000D21 RID: 3361 RVA: 0x0005C7F8 File Offset: 0x0005A9F8
		public GridEXLayout CloneLayout(bool includeChildren)
		{
			GridEXLayout gridEXLayout = (GridEXLayout)this.Clone();
			if (includeChildren)
			{
				foreach (object obj in this.b)
				{
					GridEXLayout gridEXLayout2 = (GridEXLayout)obj;
					gridEXLayout.b.Add(gridEXLayout2.CloneLayout(true));
				}
			}
			return gridEXLayout;
		}

		// Token: 0x06000D22 RID: 3362 RVA: 0x0005C86C File Offset: 0x0005AA6C
		public bool IsDirty()
		{
			if (this.a == null)
			{
				return false;
			}
			if (this.a)
			{
				return true;
			}
			GridEXLayout layout = this.a.GetLayout();
			return !layout.a(this.a());
		}

		// Token: 0x06000D23 RID: 3363 RVA: 0x0005C8AC File Offset: 0x0005AAAC
		private bool a(GridEXLayout A_1)
		{
			return this.b == A_1.b && !(this.c != A_1.c) && !(A_1.b != this.b) && A_1.LayoutReferences.Count <= 0 && this.a.Count <= 0;
		}

		// Token: 0x170002EC RID: 748
		// (get) Token: 0x06000D24 RID: 3364 RVA: 0x0005C914 File Offset: 0x0005AB14
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170002ED RID: 749
		// (get) Token: 0x06000D25 RID: 3365 RVA: 0x0005C91C File Offset: 0x0005AB1C
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170002EE RID: 750
		// (get) Token: 0x06000D26 RID: 3366 RVA: 0x0005C91F File Offset: 0x0005AB1F
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06000D27 RID: 3367 RVA: 0x0005C924 File Offset: 0x0005AB24
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			this.a = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒴᓎᓢ"), typeof(string), global::a.a(""));
			this.a.Clear();
			info.DeserializeObject(global::a.a("ᒵᓊᓢᓘᓞᓝᒻᓎᓏᓎᓛᓎᓗᓌᓎᓜ"), this.a);
			this.b = (bool)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒲᓜᒬᓞᓛᓛᓎᓗᓝᒵᓊᓢᓘᓞᓝ"), typeof(bool), false);
			this.d = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒭᓎᓜᓌᓛᓒᓙᓝᓒᓘᓗ"), typeof(string), global::a.a(""));
			info.DeserializeObject(global::a.a("ᒬᓑᓒᓕᓍᒵᓊᓢᓘᓞᓝᓜ"), this.b);
			string text = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒽᓊᓐ"), typeof(string), null);
			if (text != null)
			{
				string text2 = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒽᓊᓐᒽᓢᓙᓎᒷᓊᓖᓎ"), typeof(string), null);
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
			this.b = ((RawXML)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒵᓊᓢᓘᓞᓝᒼᓝᓛᓒᓗᓐ"), typeof(RawXML), new RawXML(global::a.a("")))).XML;
		}

		// Token: 0x06000D28 RID: 3368 RVA: 0x0005CAB0 File Offset: 0x0005ACB0
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			if (this.a != global::a.a(""))
			{
				info.AddValue(global::a.a("ᒴᓎᓢ"), this.a);
			}
			if (this.a.Count > 0)
			{
				info.AddValue(global::a.a("ᒵᓊᓢᓘᓞᓝᒻᓎᓏᓎᓛᓎᓗᓌᓎᓜ"), this.a);
			}
			if (this.d != global::a.a(""))
			{
				info.AddValue(global::a.a("ᒭᓎᓜᓌᓛᓒᓙᓝᓒᓘᓗ"), this.d);
			}
			if (this.b != global::a.a(""))
			{
				PropertyValue propertyValue = new PropertyValue(global::a.a("ᒵᓊᓢᓘᓞᓝᒼᓝᓛᓒᓗᓐ"), new RawXML(this.b));
				info.AddValue(propertyValue);
			}
			if (this.b)
			{
				info.AddValue(global::a.a("ᒲᓜᒬᓞᓛᓛᓎᓗᓝᒵᓊᓢᓘᓞᓝ"), this.b);
			}
			if (this.a != null)
			{
				if (!(this.a is string))
				{
					info.AddValue(global::a.a("ᒽᓊᓐᒽᓢᓙᓎᒷᓊᓖᓎ"), this.a.GetType().FullName);
				}
				info.AddValue(global::a.a("ᒽᓊᓐ"), this.a);
			}
			if (this.b.Count > 0)
			{
				info.AddValue(global::a.a("ᒬᓑᓒᓕᓍᒵᓊᓢᓘᓞᓝᓜ"), this.b);
			}
		}

		// Token: 0x170002EF RID: 751
		// (get) Token: 0x06000D29 RID: 3369 RVA: 0x0005CC0B File Offset: 0x0005AE0B
		// (set) Token: 0x06000D2A RID: 3370 RVA: 0x0005CC14 File Offset: 0x0005AE14
		[Browsable(false)]
		[DefaultValue(null)]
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
					IComponent component = this.b as IComponent;
					if (component != null)
					{
						component.Disposed -= this.a;
					}
					this.b = value;
					component = (this.b as IComponent);
					if (component != null)
					{
						component.Disposed += this.a;
					}
					if (this.a != null)
					{
						this.a.SetDataBinding(this.b, this.c);
					}
				}
			}
		}

		// Token: 0x06000D2B RID: 3371 RVA: 0x0005CC92 File Offset: 0x0005AE92
		private void a(object A_1, EventArgs A_2)
		{
			this.DataSource = null;
		}

		// Token: 0x170002F0 RID: 752
		// (get) Token: 0x06000D2C RID: 3372 RVA: 0x0005CC9B File Offset: 0x0005AE9B
		// (set) Token: 0x06000D2D RID: 3373 RVA: 0x0005CCA3 File Offset: 0x0005AEA3
		[DefaultValue("")]
		[Browsable(false)]
		public string DataMember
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
					if (this.a != null)
					{
						this.a.SetDataBinding(this.b, this.c);
					}
				}
			}
		}

		// Token: 0x06000D2E RID: 3374 RVA: 0x0005CCD9 File Offset: 0x0005AED9
		public void SetDataBinding(object dataSource, string dataMember)
		{
			this.b = dataSource;
			this.c = dataMember;
			if (this.a != null)
			{
				this.a.SetDataBinding(this.b, this.c);
			}
		}

		// Token: 0x170002F1 RID: 753
		// (get) Token: 0x06000D2F RID: 3375 RVA: 0x0005CD08 File Offset: 0x0005AF08
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public GridEXLayoutCollection ChildLayouts
		{
			get
			{
				return this.b;
			}
		}

		// Token: 0x06000D30 RID: 3376 RVA: 0x0005CD10 File Offset: 0x0005AF10
		internal void a()
		{
			if (this.ParentLayout != null && (this.b == global::a.a("") || !JanusLayoutMerger.IsIncrementalLayout(this.b)))
			{
				JanusLayoutMerger janusLayoutMerger = new JanusLayoutMerger();
				janusLayoutMerger.CreateIncrementalLayout(this, this.ParentLayout.a(), this);
			}
		}

		// Token: 0x06000D31 RID: 3377 RVA: 0x0005CD64 File Offset: 0x0005AF64
		internal GridEXLayout b()
		{
			if (this.b)
			{
				return this;
			}
			foreach (object obj in this.b)
			{
				GridEXLayout gridEXLayout = (GridEXLayout)obj;
				GridEXLayout gridEXLayout2 = gridEXLayout.b();
				if (gridEXLayout2 != null)
				{
					return gridEXLayout2;
				}
			}
			return null;
		}

		// Token: 0x06000D32 RID: 3378 RVA: 0x0005CDD4 File Offset: 0x0005AFD4
		internal bool a()
		{
			return !JanusLayoutMerger.IsIncrementalLayout(this.b) || (this.ParentLayout != null && this.ParentLayout.a());
		}

		// Token: 0x170002F2 RID: 754
		// (get) Token: 0x06000D33 RID: 3379 RVA: 0x0005CDFA File Offset: 0x0005AFFA
		[Browsable(false)]
		public bool StandAlone
		{
			get
			{
				return !(this.b != global::a.a("")) || !JanusLayoutMerger.IsIncrementalLayout(this.b);
			}
		}

		// Token: 0x06000D34 RID: 3380 RVA: 0x0005CE24 File Offset: 0x0005B024
		public GridEXLayout ConvertToStandAlone()
		{
			if (this.StandAlone)
			{
				return this.CloneLayout(false);
			}
			GridEXLayout gridEXLayout = this.a();
			gridEXLayout.c = this.c;
			gridEXLayout.b = this.b;
			gridEXLayout.b = false;
			gridEXLayout.a = this.a;
			gridEXLayout.a = this.a;
			return gridEXLayout;
		}

		// Token: 0x170002F3 RID: 755
		// (get) Token: 0x06000D35 RID: 3381 RVA: 0x0005CE80 File Offset: 0x0005B080
		// (set) Token: 0x06000D36 RID: 3382 RVA: 0x0005CE88 File Offset: 0x0005B088
		[DefaultValue("")]
		public string Description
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

		// Token: 0x170002F4 RID: 756
		// (get) Token: 0x06000D37 RID: 3383 RVA: 0x0005CE91 File Offset: 0x0005B091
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

		// Token: 0x170002F5 RID: 757
		// (get) Token: 0x06000D38 RID: 3384 RVA: 0x0005CE9C File Offset: 0x0005B09C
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

		// Token: 0x170002F6 RID: 758
		// (get) Token: 0x06000D39 RID: 3385 RVA: 0x0005CEFC File Offset: 0x0005B0FC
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
					return this.a;
				}
				return this.a().b();
			}
		}

		// Token: 0x04000486 RID: 1158
		private GridEX a;

		// Token: 0x04000487 RID: 1159
		private string a = global::a.a("");

		// Token: 0x04000488 RID: 1160
		private object a;

		// Token: 0x04000489 RID: 1161
		private bool a;

		// Token: 0x0400048A RID: 1162
		private PersistenceMode a = PersistenceMode.All;

		// Token: 0x0400048B RID: 1163
		private string b = global::a.a("");

		// Token: 0x0400048C RID: 1164
		internal bool b;

		// Token: 0x0400048D RID: 1165
		private GridEXLayoutCollection a;

		// Token: 0x0400048E RID: 1166
		internal object b;

		// Token: 0x0400048F RID: 1167
		internal string c = global::a.a("");

		// Token: 0x04000490 RID: 1168
		private GridEXLayoutCollection b;

		// Token: 0x04000491 RID: 1169
		private string d = global::a.a("");

		// Token: 0x04000492 RID: 1170
		private JanusLayoutReferenceCollection a;

		// Token: 0x04000493 RID: 1171
		internal Control a;
	}
}
