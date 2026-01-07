using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Janus.Data;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.TimeLine
{
	// Token: 0x0200004D RID: 77
	[TypeConverter(typeof(ValueListItemConverter))]
	public class TimeLineValueListItem : JanusValueItemBase, IJanusXmlLayoutsSupport
	{
		// Token: 0x170001AA RID: 426
		// (get) Token: 0x06000820 RID: 2080 RVA: 0x000307FE File Offset: 0x0002E9FE
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				if (JNSAP.b(this.Value))
				{
					return global::a.a("");
				}
				return this.Value.ToString();
			}
		}

		// Token: 0x170001AB RID: 427
		// (get) Token: 0x06000821 RID: 2081 RVA: 0x00030823 File Offset: 0x0002EA23
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x06000822 RID: 2082 RVA: 0x00030826 File Offset: 0x0002EA26
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06000823 RID: 2083 RVA: 0x0003082C File Offset: 0x0002EA2C
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			this.Image = (Image)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒲᓖᓊᓐᓎ"), typeof(Image), null);
			this.ImageIndex = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), typeof(int), -1);
			this.ImageKey = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒲᓖᓊᓐᓎᒴᓎᓢ"), typeof(string), global::a.a(""));
			this.Text = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒽᓎᓡᓝ"), typeof(string), string.Empty);
			string text = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒿᓊᓕᓞᓎ"), typeof(string), null);
			string text2 = global::a.a("");
			if (text != null)
			{
				text2 = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒽᓢᓙᓎᒷᓊᓖᓎᒿᓊᓕᓞᓎ"), typeof(string), null);
				if (text2 == null)
				{
					this.Value = text;
					return;
				}
				try
				{
					this.Value = PropertyValue.ConvertValue(text, Type.GetType(text2));
				}
				catch
				{
					this.Value = text;
				}
			}
		}

		// Token: 0x06000824 RID: 2084 RVA: 0x0003096C File Offset: 0x0002EB6C
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			if (this.Image != null)
			{
				info.AddValue(global::a.a("ᒲᓖᓊᓐᓎ"), this.Image);
			}
			if (this.ImageIndex != -1)
			{
				info.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), this.ImageIndex);
			}
			if (this.ImageKey.Length > 0)
			{
				info.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒴᓎᓢ"), this.ImageKey);
			}
			if (this.Text != string.Empty)
			{
				info.AddValue(global::a.a("ᒽᓎᓡᓝ"), this.Text);
			}
			if (this.Value != null)
			{
				if (!(this.Value is string))
				{
					info.AddValue(global::a.a("ᒽᓢᓙᓎᒷᓊᓖᓎᒿᓊᓕᓞᓎ"), this.Value.GetType().FullName);
				}
				info.AddValue(global::a.a("ᒿᓊᓕᓞᓎ"), this.Value);
			}
		}

		// Token: 0x06000825 RID: 2085 RVA: 0x00030A52 File Offset: 0x0002EC52
		public TimeLineValueListItem() : this(null, global::a.a(""), -1)
		{
		}

		// Token: 0x06000826 RID: 2086 RVA: 0x00030A66 File Offset: 0x0002EC66
		public TimeLineValueListItem(object value, string text) : this(value, text, -1)
		{
		}

		// Token: 0x06000827 RID: 2087 RVA: 0x00030A71 File Offset: 0x0002EC71
		public TimeLineValueListItem(object value, string text, int imageIndex) : base(value, text, imageIndex)
		{
		}

		// Token: 0x06000828 RID: 2088 RVA: 0x00030A7C File Offset: 0x0002EC7C
		internal TimeLineValueListItemCollection a()
		{
			return (TimeLineValueListItemCollection)base.BaseOwner;
		}

		// Token: 0x06000829 RID: 2089 RVA: 0x00030A89 File Offset: 0x0002EC89
		internal TimeLine a()
		{
			if (this.a() == null)
			{
				return null;
			}
			return this.a().a();
		}

		// Token: 0x170001AD RID: 429
		// (get) Token: 0x0600082A RID: 2090 RVA: 0x00030AA0 File Offset: 0x0002ECA0
		// (set) Token: 0x0600082B RID: 2091 RVA: 0x00030AA8 File Offset: 0x0002ECA8
		public object Value
		{
			get
			{
				return base.BaseValue;
			}
			set
			{
				base.BaseValue = value;
			}
		}

		// Token: 0x170001AE RID: 430
		// (get) Token: 0x0600082C RID: 2092 RVA: 0x00030AB1 File Offset: 0x0002ECB1
		// (set) Token: 0x0600082D RID: 2093 RVA: 0x00030AB9 File Offset: 0x0002ECB9
		public string Text
		{
			get
			{
				return base.BaseText;
			}
			set
			{
				base.BaseText = value;
			}
		}

		// Token: 0x170001AF RID: 431
		// (get) Token: 0x0600082E RID: 2094 RVA: 0x00030AC2 File Offset: 0x0002ECC2
		// (set) Token: 0x0600082F RID: 2095 RVA: 0x00030ACA File Offset: 0x0002ECCA
		public int ImageIndex
		{
			get
			{
				return base.BaseImageIndex;
			}
			set
			{
				base.BaseImageIndex = value;
			}
		}

		// Token: 0x06000830 RID: 2096 RVA: 0x00030AD3 File Offset: 0x0002ECD3
		protected override void OnPropertyChanged()
		{
			this.a();
		}

		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x06000831 RID: 2097 RVA: 0x00030ADB File Offset: 0x0002ECDB
		// (set) Token: 0x06000832 RID: 2098 RVA: 0x00030AE3 File Offset: 0x0002ECE3
		public string ImageKey
		{
			get
			{
				return base.BaseImageKey;
			}
			set
			{
				base.BaseImageKey = value;
			}
		}

		// Token: 0x06000833 RID: 2099 RVA: 0x00030AEC File Offset: 0x0002ECEC
		internal Image a(ImageList A_1)
		{
			if (this.Image != null)
			{
				return this.Image;
			}
			if (A_1 != null)
			{
				try
				{
					if (this.ImageKey.Length > 0 && A_1.Images.ContainsKey(this.ImageKey))
					{
						return A_1.Images[this.ImageKey];
					}
					if (this.ImageIndex >= 0 && this.ImageIndex < A_1.Images.Count)
					{
						return A_1.Images[this.ImageIndex];
					}
				}
				catch
				{
					return null;
				}
			}
			return null;
		}

		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x06000834 RID: 2100 RVA: 0x00030B8C File Offset: 0x0002ED8C
		// (set) Token: 0x06000835 RID: 2101 RVA: 0x00030B94 File Offset: 0x0002ED94
		public Image Image
		{
			get
			{
				return base.BaseImage;
			}
			set
			{
				base.BaseImage = value;
			}
		}

		// Token: 0x06000836 RID: 2102 RVA: 0x00030BA0 File Offset: 0x0002EDA0
		internal void a()
		{
			TimeLine timeLine = this.a();
			if (timeLine != null)
			{
				timeLine.Invalidate();
			}
		}
	}
}
