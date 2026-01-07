using System;
using System.ComponentModel;
using System.Drawing.Design;
using Janus.Windows.Common.Layouts;
using Janus.Windows.UI.Design;

namespace Janus.Windows.UI.CommandBars
{
	// Token: 0x0200000F RID: 15
	[TypeConverter(typeof(UICommandCategoryConverter))]
	public class UICommandCategory : IJanusXmlLayoutsSupport
	{
		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x060003CA RID: 970 RVA: 0x00013CD8 File Offset: 0x00011ED8
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x060003CB RID: 971 RVA: 0x00013CE0 File Offset: 0x00011EE0
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x060003CC RID: 972 RVA: 0x00013CE3 File Offset: 0x00011EE3
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060003CD RID: 973 RVA: 0x00013CE8 File Offset: 0x00011EE8
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader reader)
		{
			string text = (string)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒽᓊᓐ"), typeof(string), null);
			if (text != null)
			{
				string text2 = (string)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒽᓊᓐᒽᓢᓙᓎᒷᓊᓖᓎ"), typeof(string), null);
				if (text2 != null)
				{
					try
					{
						Type type = Type.GetType(text2);
						this.a = PropertyValue.ConvertValue(text, type);
						goto IL_78;
					}
					catch
					{
						this.a = text;
						goto IL_78;
					}
				}
				this.a = text;
			}
			else
			{
				this.a = null;
			}
			IL_78:
			this.a = (string)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒬᓊᓝᓎᓐᓘᓛᓢᒷᓊᓖᓎ"), typeof(string), global::a.a(""));
		}

		// Token: 0x060003CE RID: 974 RVA: 0x00013DAC File Offset: 0x00011FAC
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			if (this.a.Length > 0)
			{
				info.AddValue(global::a.a("ᒬᓊᓝᓎᓐᓘᓛᓢᒷᓊᓖᓎ"), this.a);
			}
			if (this.a != null)
			{
				if (this.a.GetType() != typeof(string))
				{
					info.AddValue(global::a.a("ᒽᓊᓐᒽᓢᓙᓎᒷᓊᓖᓎ"), this.a.GetType().FullName);
				}
				info.AddValue(global::a.a("ᒽᓊᓐ"), this.a);
			}
		}

		// Token: 0x060003CF RID: 975 RVA: 0x00013E32 File Offset: 0x00012032
		public UICommandCategory()
		{
		}

		// Token: 0x060003D0 RID: 976 RVA: 0x00013E45 File Offset: 0x00012045
		public UICommandCategory(string category)
		{
			this.a = category;
		}

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x060003D1 RID: 977 RVA: 0x00013E5F File Offset: 0x0001205F
		// (set) Token: 0x060003D2 RID: 978 RVA: 0x00013E67 File Offset: 0x00012067
		[Description("Represents the name of the UICommandCategory.")]
		[Localizable(true)]
		[DefaultValue("")]
		public string CategoryName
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

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x060003D3 RID: 979 RVA: 0x00013E7E File Offset: 0x0001207E
		// (set) Token: 0x060003D4 RID: 980 RVA: 0x00013E86 File Offset: 0x00012086
		[Browsable(false)]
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
				if (this.a != value)
				{
					this.a = value;
				}
			}
		}

		// Token: 0x040000E6 RID: 230
		private string a = string.Empty;

		// Token: 0x040000E7 RID: 231
		private object a;
	}
}
