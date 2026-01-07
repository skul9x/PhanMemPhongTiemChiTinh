using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Windows.Forms;
using Janus.Windows.Common.Layouts;
using Janus.Windows.UI;
using Janus.Windows.UI.Design;

namespace Janus.Windows.EditControls
{
	// Token: 0x020000BB RID: 187
	public class UIComboBoxItem : IJanusXmlLayoutsSupport
	{
		// Token: 0x170003E5 RID: 997
		// (get) Token: 0x060016D6 RID: 5846 RVA: 0x00093DD7 File Offset: 0x00091FD7
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				if (JNSBD.a(this.b))
				{
					return null;
				}
				return this.b.ToString();
			}
		}

		// Token: 0x170003E6 RID: 998
		// (get) Token: 0x060016D7 RID: 5847 RVA: 0x00093DF3 File Offset: 0x00091FF3
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170003E7 RID: 999
		// (get) Token: 0x060016D8 RID: 5848 RVA: 0x00093DF6 File Offset: 0x00091FF6
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060016D9 RID: 5849 RVA: 0x00093DFC File Offset: 0x00091FFC
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			this.a = (Image)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒲᓖᓊᓐᓎ"), typeof(Image), null);
			this.d = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), typeof(int), -1);
			this.b = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒲᓖᓊᓐᓎᒴᓎᓢ"), typeof(string), global::a.a(""));
			this.a = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒽᓎᓡᓝ"), typeof(string), string.Empty);
			string text = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒿᓊᓕᓞᓎᒽᓢᓙᓎ"), typeof(string), global::a.a(""));
			this.c = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒲᓗᓍᓎᓗᓝᒵᓎᓟᓎᓕ"), typeof(int), 0);
			if (text.Length > 0)
			{
				this.b = JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒿᓊᓕᓞᓎ"), typeof(string), null);
				return;
			}
			this.b = JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒿᓊᓕᓞᓎ"), typeof(string), null);
			try
			{
				this.b = PropertyValue.ConvertValue((string)this.b, Type.GetType(text));
			}
			catch
			{
			}
		}

		// Token: 0x060016DA RID: 5850 RVA: 0x00093F88 File Offset: 0x00092188
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			if (this.a != null)
			{
				info.AddValue(global::a.a("ᒲᓖᓊᓐᓎ"), this.a);
			}
			if (this.d != -1)
			{
				info.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), this.d);
			}
			if (this.b.Length > 0)
			{
				info.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒴᓎᓢ"), this.b);
			}
			if (this.c != 0)
			{
				info.AddValue(global::a.a("ᒲᓗᓍᓎᓗᓝᒵᓎᓟᓎᓕ"), this.c);
			}
			if (this.a != string.Empty)
			{
				info.AddValue(global::a.a("ᒽᓎᓡᓝ"), this.a);
			}
			if (this.b != null)
			{
				if (!(this.b is string))
				{
					info.AddValue(global::a.a("ᒿᓊᓕᓞᓎᒽᓢᓙᓎ"), this.b.GetType().FullName);
				}
				info.AddValue(global::a.a("ᒿᓊᓕᓞᓎ"), this.b);
			}
		}

		// Token: 0x060016DB RID: 5851 RVA: 0x00094091 File Offset: 0x00092291
		public UIComboBoxItem(object value) : this(value, -1)
		{
		}

		// Token: 0x060016DC RID: 5852 RVA: 0x0009409B File Offset: 0x0009229B
		public UIComboBoxItem()
		{
			this.a = -1;
			this.b = -1;
			this.d = -1;
			this.b = global::a.a("");
			base..ctor();
		}

		// Token: 0x060016DD RID: 5853 RVA: 0x000940C8 File Offset: 0x000922C8
		public UIComboBoxItem(string text)
		{
			this.a = -1;
			this.b = -1;
			this.d = -1;
			this.b = global::a.a("");
			base..ctor();
			this.a = text;
		}

		// Token: 0x060016DE RID: 5854 RVA: 0x000940FC File Offset: 0x000922FC
		public UIComboBoxItem(string text, object value)
		{
			this.a = -1;
			this.b = -1;
			this.d = -1;
			this.b = global::a.a("");
			base..ctor();
			this.a = text;
			this.a = value;
		}

		// Token: 0x060016DF RID: 5855 RVA: 0x00094138 File Offset: 0x00092338
		public UIComboBoxItem(string text, object value, int imageIndex)
		{
			this.a = -1;
			this.b = -1;
			this.d = -1;
			this.b = global::a.a("");
			base..ctor();
			this.a = text;
			this.a = value;
			this.d = imageIndex;
		}

		// Token: 0x060016E0 RID: 5856 RVA: 0x00094185 File Offset: 0x00092385
		public UIComboBoxItem(object value, int imageIndex)
		{
			this.a = -1;
			this.b = -1;
			this.d = -1;
			this.b = global::a.a("");
			base..ctor();
			this.a = value;
			this.d = imageIndex;
		}

		// Token: 0x170003E8 RID: 1000
		// (get) Token: 0x060016E1 RID: 5857 RVA: 0x000941C0 File Offset: 0x000923C0
		[Browsable(false)]
		public int Index
		{
			get
			{
				return this.b;
			}
		}

		// Token: 0x060016E2 RID: 5858 RVA: 0x000941C8 File Offset: 0x000923C8
		internal UIComboBoxItemCollection a()
		{
			return this.a;
		}

		// Token: 0x060016E3 RID: 5859 RVA: 0x000941D0 File Offset: 0x000923D0
		internal void a(UIComboBoxItemCollection A_1)
		{
			if (A_1 != this.a)
			{
				this.a = A_1;
			}
		}

		// Token: 0x170003E9 RID: 1001
		// (get) Token: 0x060016E4 RID: 5860 RVA: 0x000941E2 File Offset: 0x000923E2
		// (set) Token: 0x060016E5 RID: 5861 RVA: 0x000941EA File Offset: 0x000923EA
		[DefaultValue(0)]
		[Description("Indicates the indent level of the item.")]
		public int IndentLevel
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
					this.a();
				}
			}
		}

		// Token: 0x170003EA RID: 1002
		// (get) Token: 0x060016E6 RID: 5862 RVA: 0x00094202 File Offset: 0x00092402
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("Represents the format style used to draw the item")]
		public UIFormatStyle FormatStyle
		{
			get
			{
				if (this.a == null)
				{
					this.a = new UIFormatStyle();
				}
				return this.a;
			}
		}

		// Token: 0x170003EB RID: 1003
		// (get) Token: 0x060016E7 RID: 5863 RVA: 0x00094220 File Offset: 0x00092420
		// (set) Token: 0x060016E8 RID: 5864 RVA: 0x00094285 File Offset: 0x00092485
		[Browsable(false)]
		[DefaultValue(null)]
		public object DataRow
		{
			get
			{
				if (this.a != null && this.a.a != null && !this.a.a.e() && this.a.a is UIComboBox)
				{
					UIComboBox uicomboBox = this.a.a as UIComboBox;
					return uicomboBox.a(this);
				}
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

		// Token: 0x170003EC RID: 1004
		// (get) Token: 0x060016E9 RID: 5865 RVA: 0x00094298 File Offset: 0x00092498
		// (set) Token: 0x060016EA RID: 5866 RVA: 0x0009434C File Offset: 0x0009254C
		[Localizable(true)]
		[Editor(typeof(ObjectTypeEditor), typeof(UITypeEditor))]
		[Description("The value associated to this UIComboBoxItem.")]
		[DefaultValue(null)]
		public object Value
		{
			get
			{
				if (this.b == null && this.DataRow != null)
				{
					if (this.a() != null && this.a() is UIComboBox)
					{
						UIComboBox uicomboBox = (UIComboBox)this.a();
						if (uicomboBox.d() != null)
						{
							return uicomboBox.b(this.DataRow);
						}
						if (uicomboBox.ValueMember.Length > 0)
						{
							try
							{
								PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(this.DataRow);
								PropertyDescriptor propertyDescriptor = properties.Find(uicomboBox.ValueMember, true);
								if (propertyDescriptor != null)
								{
									return propertyDescriptor.GetValue(this.DataRow);
								}
							}
							catch
							{
							}
						}
					}
					return this.DataRow;
				}
				return this.b;
			}
			set
			{
				if (this.a != null && value == null)
				{
					throw new ArgumentNullException();
				}
				if (this.a() != null && !this.a().e())
				{
					throw new InvalidOperationException(global::a.a("ᒬᓊᓗᒐᓝᒉᓖᓘᓍᓒᓏᓢᒉᓝᓑᓎᒉᒿᓊᓕᓞᓎᒉᓙᓛᓘᓙᓎᓛᓝᓢᒉᓠᓑᓎᓗᒉᓝᓑᓎᒉᒭᓊᓝᓊᒼᓘᓞᓛᓌᓎᒉᓙᓛᓘᓙᓎᓛᓝᓢᒉᓘᓏᒉᓝᓑᓎᒉᓘᓠᓗᓎᓛᒉᒾᒲᒬᓘᓖᓋᓘᒫᓘᓡᒉᓒᓜᒉᓜᓎᓝ"));
				}
				if (value != this.b)
				{
					this.b = value;
					this.a();
				}
			}
		}

		// Token: 0x170003ED RID: 1005
		// (get) Token: 0x060016EB RID: 5867 RVA: 0x000943A8 File Offset: 0x000925A8
		// (set) Token: 0x060016EC RID: 5868 RVA: 0x0009448C File Offset: 0x0009268C
		[Localizable(true)]
		[DefaultValue(null)]
		[Description("The text associated with a value in this UIComboBoxItem.")]
		public string Text
		{
			get
			{
				if (this.a != null)
				{
					return this.a;
				}
				if (this.DataRow != null)
				{
					if (this.a() != null && this.a() is UIComboBox)
					{
						UIComboBox uicomboBox = (UIComboBox)this.a();
						if (uicomboBox.d() != null)
						{
							return uicomboBox.a(this.DataRow);
						}
						if (uicomboBox.DisplayMember.Length > 0)
						{
							try
							{
								PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(this.DataRow);
								PropertyDescriptor propertyDescriptor = properties.Find(uicomboBox.DisplayMember, true);
								if (propertyDescriptor != null)
								{
									object value = propertyDescriptor.GetValue(this.DataRow);
									if (value != null)
									{
										return value.ToString();
									}
									return global::a.a("");
								}
							}
							catch
							{
							}
						}
					}
					return string.Concat(this.DataRow);
				}
				return global::a.a("");
			}
			set
			{
				if (this.a() != null && !this.a().e())
				{
					throw new InvalidOperationException(global::a.a("ᒬᓊᓗᒐᓝᒉᓖᓘᓍᓒᓏᓢᒉᓝᓑᓎᒉᒽᓎᓡᓝᒉᓙᓛᓘᓙᓎᓛᓝᓢᒉᓠᓑᓎᓗᒉᓝᓑᓎᒉᒭᓊᓝᓊᒼᓘᓞᓛᓌᓎᒉᓙᓛᓘᓙᓎᓛᓝᓢᒉᓘᓏᒉᓝᓑᓎᒉᓘᓠᓗᓎᓛᒉᒾᒲᒬᓘᓖᓋᓘᒫᓘᓡᒉᓒᓜᒉᓜᓎᓝ"));
				}
				if (value != this.a)
				{
					this.a = value;
					this.a();
				}
			}
		}

		// Token: 0x170003EE RID: 1006
		// (get) Token: 0x060016ED RID: 5869 RVA: 0x000944D9 File Offset: 0x000926D9
		// (set) Token: 0x060016EE RID: 5870 RVA: 0x000944E1 File Offset: 0x000926E1
		[DefaultValue(-1)]
		[Description("Represents the image list index value of the image displayed by the item.")]
		[Localizable(true)]
		public int ImageIndex
		{
			get
			{
				return this.d;
			}
			set
			{
				if (value != this.d)
				{
					this.d = value;
					this.b = global::a.a("");
					this.a();
				}
			}
		}

		// Token: 0x170003EF RID: 1007
		// (get) Token: 0x060016EF RID: 5871 RVA: 0x00094509 File Offset: 0x00092709
		// (set) Token: 0x060016F0 RID: 5872 RVA: 0x00094511 File Offset: 0x00092711
		[Localizable(true)]
		[DefaultValue("")]
		[Description("The key accessor for the image in the ImageList displayed by the item.")]
		public string ImageKey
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
				if (value != this.b)
				{
					this.b = value;
					this.d = -1;
					this.a();
				}
			}
		}

		// Token: 0x060016F1 RID: 5873 RVA: 0x00094544 File Offset: 0x00092744
		internal Image a(ImageList A_1)
		{
			if (this.a != null)
			{
				return this.a;
			}
			int num = this.a(A_1);
			if (num >= 0)
			{
				return A_1.Images[num];
			}
			return null;
		}

		// Token: 0x060016F2 RID: 5874 RVA: 0x0009457C File Offset: 0x0009277C
		internal int a(ImageList A_1)
		{
			if (this.a == null && A_1 != null)
			{
				if (this.b.Length > 0 && A_1.Images.ContainsKey(this.b))
				{
					return A_1.Images.IndexOfKey(this.b);
				}
				if (this.d >= 0 && this.d < A_1.Images.Count)
				{
					return this.d;
				}
			}
			return -1;
		}

		// Token: 0x170003F0 RID: 1008
		// (get) Token: 0x060016F3 RID: 5875 RVA: 0x000945EB File Offset: 0x000927EB
		// (set) Token: 0x060016F4 RID: 5876 RVA: 0x000945F3 File Offset: 0x000927F3
		[Description("The image that is displayed on the UICommand.")]
		[Localizable(true)]
		[DefaultValue(null)]
		[Editor(typeof(ImageEditor), typeof(UITypeEditor))]
		public Image Image
		{
			get
			{
				return this.a;
			}
			set
			{
				if (value != this.a)
				{
					this.a = value;
					this.a();
				}
			}
		}

		// Token: 0x170003F1 RID: 1009
		// (get) Token: 0x060016F5 RID: 5877 RVA: 0x0009460B File Offset: 0x0009280B
		// (set) Token: 0x060016F6 RID: 5878 RVA: 0x00094613 File Offset: 0x00092813
		[Description("Specifies whether the item should be presents as a separator line between two items")]
		public bool IsSeparator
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
					this.a();
				}
			}
		}

		// Token: 0x060016F7 RID: 5879 RVA: 0x0009462B File Offset: 0x0009282B
		internal AccessibleObject a()
		{
			if (this.a == null)
			{
				this.a = new JNSCW(this);
			}
			return this.a;
		}

		// Token: 0x060016F8 RID: 5880 RVA: 0x00094648 File Offset: 0x00092848
		internal void a()
		{
			UIComboBase uicomboBase = this.a();
			if (uicomboBase != null)
			{
				if (uicomboBase is UIComboBox)
				{
					UIComboBox uicomboBox = (UIComboBox)uicomboBase;
					if (uicomboBox.SelectedItem == this)
					{
						if (this.Image != null)
						{
							uicomboBox.a(this.Image);
						}
						else
						{
							uicomboBox.a(this.ImageIndex);
							uicomboBox.a(this.ImageKey);
						}
						uicomboBox.Text = this.Text;
					}
				}
				uicomboBase.C();
			}
		}

		// Token: 0x060016F9 RID: 5881 RVA: 0x000946B7 File Offset: 0x000928B7
		internal UIComboBase a()
		{
			if (this.a == null)
			{
				return null;
			}
			return this.a.a;
		}

		// Token: 0x040008C7 RID: 2247
		internal int a;

		// Token: 0x040008C8 RID: 2248
		internal int b;

		// Token: 0x040008C9 RID: 2249
		private UIComboBoxItemCollection a;

		// Token: 0x040008CA RID: 2250
		private int c;

		// Token: 0x040008CB RID: 2251
		private UIFormatStyle a;

		// Token: 0x040008CC RID: 2252
		private object a;

		// Token: 0x040008CD RID: 2253
		private object b;

		// Token: 0x040008CE RID: 2254
		private string a;

		// Token: 0x040008CF RID: 2255
		private int d;

		// Token: 0x040008D0 RID: 2256
		private string b;

		// Token: 0x040008D1 RID: 2257
		private Image a;

		// Token: 0x040008D2 RID: 2258
		private AccessibleObject a;

		// Token: 0x040008D3 RID: 2259
		internal bool a;

		// Token: 0x040008D4 RID: 2260
		internal FontFamily a;

		// Token: 0x040008D5 RID: 2261
		internal FontStyle a;

		// Token: 0x040008D6 RID: 2262
		internal bool b;
	}
}
