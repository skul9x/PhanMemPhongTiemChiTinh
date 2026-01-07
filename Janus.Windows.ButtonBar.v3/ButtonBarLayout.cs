using System;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.IO;
using System.Xml;
using Janus.Windows.ButtonBar.Design;
using Janus.Windows.Common;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.ButtonBar
{
	// Token: 0x02000006 RID: 6
	[TypeConverter(typeof(ButtonBarLayoutConverter))]
	[DesignerSerializer(typeof(ButtonBarLayoutSerializer), typeof(CodeDomSerializer))]
	public class ButtonBarLayout : ICloneable, IJanusLayout, IJanusXmlLayoutsSupport
	{
		// Token: 0x06000184 RID: 388 RVA: 0x0001078C File Offset: 0x0000E98C
		public static ButtonBarLayout FromStream(Stream stream)
		{
			ButtonBarLayout buttonBarLayout = new ButtonBarLayout();
			buttonBarLayout.a(stream);
			return buttonBarLayout;
		}

		// Token: 0x06000185 RID: 389 RVA: 0x000107A8 File Offset: 0x0000E9A8
		public static ButtonBarLayout FromXMLString(string xmlString)
		{
			ButtonBarLayout buttonBarLayout = new ButtonBarLayout();
			JanusLayoutReader janusLayoutReader = JanusLayoutReader.FromString(xmlString);
			PropertyValue propertyValue = janusLayoutReader[global::a.a("ᒫᓞᓝᓝᓘᓗᒫᓊᓛᒵᓊᓢᓘᓞᓝ")];
			if (propertyValue == null)
			{
				throw new ArgumentException(global::a.a("ᒲᓗᓟᓊᓕᓒᓍᒉᓡᓖᓕᒉᓜᓝᓛᓒᓗᓐ"));
			}
			propertyValue.DeserializeObject(buttonBarLayout);
			return buttonBarLayout;
		}

		// Token: 0x06000186 RID: 390 RVA: 0x000107F0 File Offset: 0x0000E9F0
		public static ButtonBarLayout FromXMLReader(XmlReader xmlReader)
		{
			ButtonBarLayout buttonBarLayout = new ButtonBarLayout();
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.Load(xmlReader);
			JanusLayoutReader janusLayoutReader = JanusLayoutReader.FromParentNode(xmlDocument);
			PropertyValue propertyValue = janusLayoutReader[global::a.a("ᒫᓞᓝᓝᓘᓗᒫᓊᓛᒵᓊᓢᓘᓞᓝ")];
			if (propertyValue == null)
			{
				throw new ArgumentException(global::a.a("ᒲᓗᓟᓊᓕᓒᓍᒉᓡᓖᓕ"));
			}
			propertyValue.DeserializeObject(buttonBarLayout);
			return buttonBarLayout;
		}

		// Token: 0x06000187 RID: 391 RVA: 0x00010844 File Offset: 0x0000EA44
		public ButtonBarLayout()
		{
			this.b = new ButtonBarLayoutCollection(this);
			this.a = new JanusLayoutReferenceCollection();
		}

		// Token: 0x06000188 RID: 392 RVA: 0x0001089E File Offset: 0x0000EA9E
		internal ButtonBar a()
		{
			if (this.a != null)
			{
				return this.a.a();
			}
			return null;
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x06000189 RID: 393 RVA: 0x000108B5 File Offset: 0x0000EAB5
		[Browsable(false)]
		public ButtonBarLayout ParentLayout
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

		// Token: 0x0600018A RID: 394 RVA: 0x000108CC File Offset: 0x0000EACC
		internal ButtonBar b()
		{
			return this.a;
		}

		// Token: 0x0600018B RID: 395 RVA: 0x000108D4 File Offset: 0x0000EAD4
		internal void a(ButtonBar A_1)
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

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x0600018C RID: 396 RVA: 0x000108FF File Offset: 0x0000EAFF
		// (set) Token: 0x0600018D RID: 397 RVA: 0x00010908 File Offset: 0x0000EB08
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

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x0600018E RID: 398 RVA: 0x0001095F File Offset: 0x0000EB5F
		// (set) Token: 0x0600018F RID: 399 RVA: 0x00010967 File Offset: 0x0000EB67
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

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x06000190 RID: 400 RVA: 0x00010970 File Offset: 0x0000EB70
		// (set) Token: 0x06000191 RID: 401 RVA: 0x00010978 File Offset: 0x0000EB78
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

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x06000192 RID: 402 RVA: 0x00010981 File Offset: 0x0000EB81
		// (set) Token: 0x06000193 RID: 403 RVA: 0x000109A3 File Offset: 0x0000EBA3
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

		// Token: 0x06000194 RID: 404 RVA: 0x000109DC File Offset: 0x0000EBDC
		internal ButtonBarLayout a()
		{
			if (this.ParentLayout == null)
			{
				return this;
			}
			JanusLayoutMerger janusLayoutMerger = new JanusLayoutMerger();
			ButtonBarLayout parentLayout = this.ParentLayout.a();
			ButtonBarLayout buttonBarLayout = new ButtonBarLayout();
			janusLayoutMerger.MergeLayouts(buttonBarLayout, parentLayout, this);
			return buttonBarLayout;
		}

		// Token: 0x06000195 RID: 405 RVA: 0x00010A15 File Offset: 0x0000EC15
		internal ButtonBarLayoutCollection a()
		{
			return this.a;
		}

		// Token: 0x06000196 RID: 406 RVA: 0x00010A1D File Offset: 0x0000EC1D
		internal void a(ButtonBarLayoutCollection A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06000197 RID: 407 RVA: 0x00010A28 File Offset: 0x0000EC28
		public void Update()
		{
			if (this.a != null)
			{
				if (this.ParentLayout == null)
				{
					ButtonBarLayout layout = this.a.GetLayout();
					this.b = layout.b;
					this.a = layout.LayoutReferences;
					this.b = false;
					return;
				}
				ButtonBarLayout parentLayout = this.ParentLayout.a();
				JanusLayoutMerger janusLayoutMerger = new JanusLayoutMerger();
				ButtonBarLayout layout2 = this.a.GetLayout();
				janusLayoutMerger.CreateIncrementalLayout(this, parentLayout, layout2);
				this.b = false;
			}
		}

		// Token: 0x06000198 RID: 408 RVA: 0x00010AA0 File Offset: 0x0000ECA0
		public void Save(Stream stream)
		{
			JanusLayoutWriter janusLayoutWriter = new JanusLayoutWriter(new PropertyValue(global::a.a("ᒫᓞᓝᓝᓘᓗᒫᓊᓛᒵᓊᓢᓘᓞᓝ"), this)
			{
				LayoutType = global::a.a("ᒳᓊᓗᓞᓜᒗᓀᓒᓗᓍᓘᓠᓜᒗᒫᓞᓝᓝᓘᓗᒫᓊᓛᒗᒫᓞᓝᓝᓘᓗᒫᓊᓛ")
			}, true);
			janusLayoutWriter.FillStream(stream);
		}

		// Token: 0x06000199 RID: 409 RVA: 0x00010AE0 File Offset: 0x0000ECE0
		public void Save(XmlWriter xmlWriter)
		{
			JanusLayoutWriter janusLayoutWriter = new JanusLayoutWriter(new PropertyValue(global::a.a("ᒫᓞᓝᓝᓘᓗᒫᓊᓛᒵᓊᓢᓘᓞᓝ"), this)
			{
				LayoutType = global::a.a("ᒳᓊᓗᓞᓜᒗᓀᓒᓗᓍᓘᓠᓜᒗᒫᓞᓝᓝᓘᓗᒫᓊᓛᒗᒫᓞᓝᓝᓘᓗᒫᓊᓛ")
			}, false);
			xmlWriter.WriteRaw(janusLayoutWriter.ToString());
		}

		// Token: 0x0600019A RID: 410 RVA: 0x00010B24 File Offset: 0x0000ED24
		public string GetXmlString()
		{
			JanusLayoutWriter janusLayoutWriter = new JanusLayoutWriter(new PropertyValue(global::a.a("ᒫᓞᓝᓝᓘᓗᒫᓊᓛᒵᓊᓢᓘᓞᓝ"), this)
			{
				LayoutType = global::a.a("ᒳᓊᓗᓞᓜᒗᓀᓒᓗᓍᓘᓠᓜᒗᒫᓞᓝᓝᓘᓗᒫᓊᓛᒗᒫᓞᓝᓝᓘᓗᒫᓊᓛ")
			}, false);
			return janusLayoutWriter.ToString();
		}

		// Token: 0x0600019B RID: 411 RVA: 0x00010B60 File Offset: 0x0000ED60
		private void a(Stream A_1)
		{
			JanusLayoutReader janusLayoutReader = JanusLayoutReader.FromStream(A_1);
			if (janusLayoutReader[global::a.a("ᒫᓞᓝᓝᓘᓗᒫᓊᓛᒵᓊᓢᓘᓞᓝ")] == null)
			{
				throw new ArgumentException(global::a.a("ᒼᓝᓛᓎᓊᓖᒉᓏᓘᓛᓖᓊᓝᒉᓒᓜᒉᓗᓘᓝᒉᓛᓎᓌᓘᓐᓗᓒᓣᓊᓋᓕᓎ"));
			}
			janusLayoutReader.DeserializeObject(global::a.a("ᒫᓞᓝᓝᓘᓗᒫᓊᓛᒵᓊᓢᓘᓞᓝ"), this);
		}

		// Token: 0x0600019C RID: 412 RVA: 0x00010BAC File Offset: 0x0000EDAC
		public object Clone()
		{
			ButtonBarLayout buttonBarLayout = new ButtonBarLayout();
			buttonBarLayout.a = this.a;
			buttonBarLayout.b = this.b;
			buttonBarLayout.c = this.c;
			buttonBarLayout.a = this.a;
			foreach (object obj in this.a)
			{
				JanusLayoutReference janusLayoutReference = (JanusLayoutReference)obj;
				buttonBarLayout.LayoutReferences.Add(new JanusLayoutReference(janusLayoutReference.ReferenceId, janusLayoutReference.Instance));
			}
			return buttonBarLayout;
		}

		// Token: 0x0600019D RID: 413 RVA: 0x00010C54 File Offset: 0x0000EE54
		public ButtonBarLayout CloneLayout(bool includeChildren)
		{
			ButtonBarLayout buttonBarLayout = (ButtonBarLayout)this.Clone();
			if (includeChildren)
			{
				foreach (object obj in this.b)
				{
					ButtonBarLayout buttonBarLayout2 = (ButtonBarLayout)obj;
					buttonBarLayout.b.Add(buttonBarLayout2.CloneLayout(true));
				}
			}
			return buttonBarLayout;
		}

		// Token: 0x0600019E RID: 414 RVA: 0x00010CC8 File Offset: 0x0000EEC8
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

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x0600019F RID: 415 RVA: 0x00010D06 File Offset: 0x0000EF06
		// (set) Token: 0x060001A0 RID: 416 RVA: 0x00010D0E File Offset: 0x0000EF0E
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

		// Token: 0x060001A1 RID: 417 RVA: 0x00010D17 File Offset: 0x0000EF17
		private bool a(ButtonBarLayout A_1)
		{
			return !(A_1.b != this.b) && A_1.a.Count <= 0 && this.a.Count <= 0;
		}

		// Token: 0x060001A2 RID: 418 RVA: 0x00010D50 File Offset: 0x0000EF50
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader reader)
		{
			this.a = (string)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒴᓎᓢ"), typeof(string), global::a.a(""));
			this.a.Clear();
			reader.DeserializeObject(global::a.a("ᒵᓊᓢᓘᓞᓝᒻᓎᓏᓎᓛᓎᓗᓌᓎᓜ"), this.a);
			this.c = (string)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒭᓎᓜᓌᓛᓒᓙᓝᓒᓘᓗ"), typeof(string), global::a.a(""));
			this.a = (bool)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒲᓜᒬᓞᓛᓛᓎᓗᓝᒵᓊᓢᓘᓞᓝ"), typeof(bool), false);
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

		// Token: 0x060001A3 RID: 419 RVA: 0x00010EDC File Offset: 0x0000F0DC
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

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x060001A4 RID: 420 RVA: 0x00011030 File Offset: 0x0000F230
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x060001A5 RID: 421 RVA: 0x00011038 File Offset: 0x0000F238
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x060001A6 RID: 422 RVA: 0x0001103B File Offset: 0x0000F23B
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x060001A7 RID: 423 RVA: 0x00011040 File Offset: 0x0000F240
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

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x060001A8 RID: 424 RVA: 0x000110A0 File Offset: 0x0000F2A0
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

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060001A9 RID: 425 RVA: 0x000110C6 File Offset: 0x0000F2C6
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Browsable(false)]
		public ButtonBarLayoutCollection ChildLayouts
		{
			get
			{
				return this.b;
			}
		}

		// Token: 0x060001AA RID: 426 RVA: 0x000110D0 File Offset: 0x0000F2D0
		internal void a()
		{
			if (this.ParentLayout != null && (this.b == global::a.a("") || !JanusLayoutMerger.IsIncrementalLayout(this.b)))
			{
				JanusLayoutMerger janusLayoutMerger = new JanusLayoutMerger();
				janusLayoutMerger.CreateIncrementalLayout(this, this.ParentLayout.a(), this);
			}
		}

		// Token: 0x060001AB RID: 427 RVA: 0x00011124 File Offset: 0x0000F324
		internal ButtonBarLayout b()
		{
			if (this.a)
			{
				return this;
			}
			foreach (object obj in this.b)
			{
				ButtonBarLayout buttonBarLayout = (ButtonBarLayout)obj;
				ButtonBarLayout buttonBarLayout2 = buttonBarLayout.b();
				if (buttonBarLayout2 != null)
				{
					return buttonBarLayout2;
				}
			}
			return null;
		}

		// Token: 0x060001AC RID: 428 RVA: 0x00011194 File Offset: 0x0000F394
		internal bool a()
		{
			return !JanusLayoutMerger.IsIncrementalLayout(this.b) || (this.ParentLayout != null && this.ParentLayout.a());
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060001AD RID: 429 RVA: 0x000111BA File Offset: 0x0000F3BA
		[Browsable(false)]
		public bool StandAlone
		{
			get
			{
				return !(this.b != global::a.a("")) || !JanusLayoutMerger.IsIncrementalLayout(this.b);
			}
		}

		// Token: 0x060001AE RID: 430 RVA: 0x000111E4 File Offset: 0x0000F3E4
		public ButtonBarLayout ConvertToStandAlone()
		{
			if (this.StandAlone)
			{
				return this.CloneLayout(false);
			}
			ButtonBarLayout buttonBarLayout = this.a();
			buttonBarLayout.a = false;
			buttonBarLayout.a = this.a;
			buttonBarLayout.a = this.a;
			buttonBarLayout.c = this.c;
			return buttonBarLayout;
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x060001AF RID: 431 RVA: 0x00011234 File Offset: 0x0000F434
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

		// Token: 0x04000096 RID: 150
		private ButtonBar a;

		// Token: 0x04000097 RID: 151
		private string a = global::a.a("");

		// Token: 0x04000098 RID: 152
		private object a;

		// Token: 0x04000099 RID: 153
		private string b = global::a.a("");

		// Token: 0x0400009A RID: 154
		internal bool a;

		// Token: 0x0400009B RID: 155
		private ButtonBarLayoutCollection a;

		// Token: 0x0400009C RID: 156
		private bool b;

		// Token: 0x0400009D RID: 157
		private string c = global::a.a("");

		// Token: 0x0400009E RID: 158
		private ButtonBarLayoutCollection b;

		// Token: 0x0400009F RID: 159
		private JanusLayoutReferenceCollection a;
	}
}
