using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Janus.Data;
using Janus.Windows.Common.Layouts;
using Janus.Windows.GridEX.Internal;

namespace Janus.Windows.GridEX
{
	// Token: 0x02000062 RID: 98
	[TypeConverter(typeof(ValueListItemConverter))]
	public class GridEXValueListItem : JanusValueItemBase, IJanusXmlLayoutsSupport
	{
		// Token: 0x17000354 RID: 852
		// (get) Token: 0x06000FC5 RID: 4037 RVA: 0x00068BC8 File Offset: 0x00066DC8
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				if (JNSDI.a(this.Value))
				{
					return global::a.a("");
				}
				return this.Value.ToString();
			}
		}

		// Token: 0x17000355 RID: 853
		// (get) Token: 0x06000FC6 RID: 4038 RVA: 0x00068BED File Offset: 0x00066DED
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000356 RID: 854
		// (get) Token: 0x06000FC7 RID: 4039 RVA: 0x00068BF0 File Offset: 0x00066DF0
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06000FC8 RID: 4040 RVA: 0x00068BF4 File Offset: 0x00066DF4
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			this.Image = (Image)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒲᓖᓊᓐᓎ"), typeof(Image), null);
			this.ImageIndex = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), typeof(int), -1);
			this.Text = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒽᓎᓡᓝ"), typeof(string), string.Empty);
			this.ImageKey = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒲᓖᓊᓐᓎᒴᓎᓢ"), typeof(string), string.Empty);
			string text = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒿᓊᓕᓞᓎᒽᓢᓙᓎ"), typeof(string), global::a.a(""));
			if (text == global::a.a(""))
			{
				this.Value = JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒿᓊᓕᓞᓎ"), typeof(string), null);
				return;
			}
			this.Value = JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒿᓊᓕᓞᓎ"), typeof(string), null);
			try
			{
				this.Value = PropertyValue.ConvertValue((string)this.Value, Type.GetType(text));
			}
			catch
			{
			}
		}

		// Token: 0x06000FC9 RID: 4041 RVA: 0x00068D58 File Offset: 0x00066F58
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
			if (this.Text != string.Empty)
			{
				info.AddValue(global::a.a("ᒽᓎᓡᓝ"), this.Text);
			}
			if (this.ImageKey.Length > 0)
			{
				info.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒴᓎᓢ"), this.ImageKey);
			}
			if (this.Value != null)
			{
				if (!(this.Value is string))
				{
					info.AddValue(global::a.a("ᒿᓊᓕᓞᓎᒽᓢᓙᓎ"), this.Value.GetType().FullName);
				}
				info.AddValue(global::a.a("ᒿᓊᓕᓞᓎ"), this.Value);
			}
		}

		// Token: 0x06000FCA RID: 4042 RVA: 0x00068E3E File Offset: 0x0006703E
		public GridEXValueListItem() : this(null, global::a.a(""), -1)
		{
		}

		// Token: 0x06000FCB RID: 4043 RVA: 0x00068E52 File Offset: 0x00067052
		public GridEXValueListItem(object value, string text) : this(value, text, -1)
		{
		}

		// Token: 0x06000FCC RID: 4044 RVA: 0x00068E5D File Offset: 0x0006705D
		public GridEXValueListItem(object value, string text, string imageKey) : base(value, text, imageKey)
		{
		}

		// Token: 0x06000FCD RID: 4045 RVA: 0x00068E68 File Offset: 0x00067068
		public GridEXValueListItem(object value, string text, int imageIndex) : base(value, text, imageIndex)
		{
		}

		// Token: 0x06000FCE RID: 4046 RVA: 0x00068E73 File Offset: 0x00067073
		internal GridEXValueListItemCollection a()
		{
			return (GridEXValueListItemCollection)base.BaseOwner;
		}

		// Token: 0x06000FCF RID: 4047 RVA: 0x00068E80 File Offset: 0x00067080
		internal GridEX a()
		{
			if (this.a() == null)
			{
				return null;
			}
			return this.a().a();
		}

		// Token: 0x17000357 RID: 855
		// (get) Token: 0x06000FD0 RID: 4048 RVA: 0x00068E97 File Offset: 0x00067097
		// (set) Token: 0x06000FD1 RID: 4049 RVA: 0x00068E9F File Offset: 0x0006709F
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

		// Token: 0x17000358 RID: 856
		// (get) Token: 0x06000FD2 RID: 4050 RVA: 0x00068EA8 File Offset: 0x000670A8
		// (set) Token: 0x06000FD3 RID: 4051 RVA: 0x00068EB0 File Offset: 0x000670B0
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

		// Token: 0x17000359 RID: 857
		// (get) Token: 0x06000FD4 RID: 4052 RVA: 0x00068EB9 File Offset: 0x000670B9
		// (set) Token: 0x06000FD5 RID: 4053 RVA: 0x00068EC1 File Offset: 0x000670C1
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

		// Token: 0x1700035A RID: 858
		// (get) Token: 0x06000FD6 RID: 4054 RVA: 0x00068ECA File Offset: 0x000670CA
		// (set) Token: 0x06000FD7 RID: 4055 RVA: 0x00068ED2 File Offset: 0x000670D2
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

		// Token: 0x06000FD8 RID: 4056 RVA: 0x00068EDC File Offset: 0x000670DC
		internal Image a(ImageList A_1)
		{
			if (this.Image != null)
			{
				return this.Image;
			}
			if (A_1 != null)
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
			return null;
		}

		// Token: 0x1700035B RID: 859
		// (get) Token: 0x06000FD9 RID: 4057 RVA: 0x00068F5D File Offset: 0x0006715D
		// (set) Token: 0x06000FDA RID: 4058 RVA: 0x00068F65 File Offset: 0x00067165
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
	}
}
