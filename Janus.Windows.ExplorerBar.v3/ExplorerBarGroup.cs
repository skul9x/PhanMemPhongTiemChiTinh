using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Windows.Forms;
using Janus.Windows.Common.Layouts;
using Janus.Windows.ExplorerBar.Design;

namespace Janus.Windows.ExplorerBar
{
	// Token: 0x02000017 RID: 23
	[DefaultProperty("Text")]
	[TypeConverter(typeof(ExplorerBarGroupConverter))]
	public class ExplorerBarGroup : JNSA, IJanusXmlLayoutsSupport
	{
		// Token: 0x170000BA RID: 186
		// (get) Token: 0x0600034E RID: 846 RVA: 0x00015524 File Offset: 0x00013724
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return this.b;
			}
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x0600034F RID: 847 RVA: 0x0001552C File Offset: 0x0001372C
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x06000350 RID: 848 RVA: 0x0001552F File Offset: 0x0001372F
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06000351 RID: 849 RVA: 0x00015532 File Offset: 0x00013732
		private void a(JanusLayoutReader A_1, string A_2, ExplorerBarFormatStyle A_3)
		{
			A_3.Reset();
			A_1.DeserializeObject(A_2, A_3);
		}

		// Token: 0x06000352 RID: 850 RVA: 0x00015544 File Offset: 0x00013744
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			this.e = (bool)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒼᓑᓘᓠᒬᓕᓘᓜᓎᒫᓞᓝᓝᓘᓗ"), typeof(bool), false);
			this.b = (Image)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒫᓊᓌᓔᓐᓛᓘᓞᓗᓍᒲᓖᓊᓐᓎ"), typeof(Image), null);
			this.a = (ImageDrawMode)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒫᓊᓌᓔᓐᓛᓘᓞᓗᓍᒲᓖᓊᓐᓎᒭᓛᓊᓠᒶᓘᓍᓎ"), typeof(ImageDrawMode), ImageDrawMode.Stretched);
			this.a = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒬᓘᓕᓞᓖᓗᒼᓙᓊᓗ"), typeof(int), 1);
			this.Container = (bool)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒬᓘᓗᓝᓊᓒᓗᓎᓛ"), typeof(bool), false);
			this.c = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒬᓘᓗᓝᓛᓘᓕᒱᓎᓒᓐᓑᓝ"), typeof(int), -1);
			this.c = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒬᓘᓕᓕᓊᓙᓜᓎᓍᒫᓞᓝᓝᓘᓗᒲᓖᓊᓐᓎᒴᓎᓢ"), typeof(string), global::a.a(""));
			this.e = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒬᓘᓕᓕᓊᓙᓜᓎᓍᒫᓞᓝᓝᓘᓗᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), typeof(int), -1);
			this.d = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒮᓡᓙᓊᓗᓍᒫᓞᓝᓝᓘᓗᒲᓖᓊᓐᓎᒴᓎᓢ"), typeof(string), global::a.a(""));
			this.f = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒮᓡᓙᓊᓗᓍᒫᓞᓝᓝᓘᓗᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), typeof(int), -1);
			this.a = (Cursor)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒬᓞᓛᓜᓘᓛ"), typeof(Cursor), null);
			this.h = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒭᓒᓜᓊᓋᓕᓎᓍᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), typeof(int), -1);
			this.f = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒭᓒᓜᓊᓋᓕᓎᓍᒲᓖᓊᓐᓎᒴᓎᓢ"), typeof(string), global::a.a(""));
			this.b = (bool)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒮᓗᓊᓋᓕᓎᓍ"), typeof(bool), true);
			this.d = (bool)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒮᓡᓙᓊᓗᓍᓊᓋᓕᓎ"), typeof(bool), true);
			this.a = (ButtonAlignment)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒫᓞᓝᓝᓘᓗᒪᓕᓒᓐᓗᓖᓎᓗᓝ"), typeof(ButtonAlignment), ButtonAlignment.Default);
			this.c = (ButtonAlignment)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒮᓡᓙᓊᓗᓍᒫᓞᓝᓝᓘᓗᒪᓕᓒᓐᓗᓖᓎᓗᓝ"), typeof(ButtonAlignment), ButtonAlignment.Default);
			this.b = (ButtonAlignment)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒬᓕᓘᓜᓎᒫᓞᓝᓝᓘᓗᒪᓕᓒᓐᓗᓖᓎᓗᓝ"), typeof(ButtonAlignment), ButtonAlignment.Default);
			this.i = (bool)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒮᓡᓙᓊᓗᓍᓎᓍ"), typeof(bool), true);
			this.a.Reset();
			this.b.Reset();
			info.DeserializeObject(global::a.a("ᒲᓝᓎᓖᓜᒼᓝᓊᓝᓎᒼᓝᓢᓕᓎᓜ"), this.a);
			info.DeserializeObject(global::a.a("ᒼᓝᓊᓝᓎᒼᓝᓢᓕᓎᓜ"), this.b);
			PropertyValue propertyValue = info[global::a.a("ᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ")];
			if (propertyValue != null)
			{
				propertyValue.DeserializeObject(this.b.FormatStyle);
			}
			propertyValue = info[global::a.a("ᒲᓝᓎᓖᓜᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ")];
			if (propertyValue != null)
			{
				propertyValue.DeserializeObject(this.ItemsStateStyles.FormatStyle);
			}
			this.g = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒯᓘᓌᓞᓜᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), typeof(int), -1);
			this.e = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒯᓘᓌᓞᓜᒲᓖᓊᓐᓎᒴᓎᓢ"), typeof(string), global::a.a(""));
			this.b = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒱᓎᓊᓍᓎᓛᒱᓎᓒᓐᓑᓝ"), typeof(int), -1);
			this.a = (Icon)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒲᓌᓘᓗ"), typeof(Icon), null);
			this.a = (Image)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒲᓖᓊᓐᓎ"), typeof(Image), null);
			this.b = (Alignment)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒲᓖᓊᓐᓎᒪᓕᓒᓐᓗᓖᓎᓗᓝ"), typeof(Alignment), Alignment.Near);
			this.i = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), typeof(int), -1);
			this.g = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒲᓖᓊᓐᓎᒴᓎᓢ"), typeof(string), global::a.a(""));
			PropertyValue propertyValue2 = info[global::a.a("ᒲᓝᓎᓖᓜ")];
			this.a = new ExplorerBarItemCollection(this);
			if (propertyValue2 != null)
			{
				propertyValue2.DeserializeObject(this.a);
			}
			this.b = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒴᓎᓢ"), typeof(string), global::a.a(""));
			this.j = (bool)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒼᓑᓘᓠᒰᓛᓘᓞᓙᒬᓊᓙᓝᓒᓘᓗ"), typeof(bool), true);
			this.h = (bool)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒼᓙᓎᓌᓒᓊᓕᒰᓛᓘᓞᓙ"), typeof(bool), false);
			string text = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒽᓊᓐ"), typeof(string), null);
			if (text != null)
			{
				string text2 = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒽᓊᓐᒽᓢᓙᓎᒷᓊᓖᓎ"), typeof(string), null);
				if (text2 != null)
				{
					try
					{
						Type type = Type.GetType(text2);
						this.a = PropertyValue.ConvertValue(text, type);
						goto IL_642;
					}
					catch
					{
						this.a = text;
						goto IL_642;
					}
				}
				this.a = text;
			}
			else
			{
				this.a = null;
			}
			IL_642:
			this.a = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒽᓊᓐᒼᓝᓛᓒᓗᓐ"), typeof(string), global::a.a(""));
			this.h = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒽᓎᓡᓝ"), typeof(string), global::a.a(""));
			this.a = (Alignment)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒽᓎᓡᓝᒪᓕᓒᓐᓗᓖᓎᓗᓝ"), typeof(Alignment), Alignment.Near);
			this.i = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒽᓘᓘᓕᒽᓒᓙᒽᓎᓡᓝ"), typeof(string), global::a.a(""));
			this.c = (bool)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒿᓒᓜᓒᓋᓕᓎ"), typeof(bool), true);
		}

		// Token: 0x06000353 RID: 851 RVA: 0x00015C88 File Offset: 0x00013E88
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			if (this.e)
			{
				info.AddValue(global::a.a("ᒼᓑᓘᓠᒬᓕᓘᓜᓎᒫᓞᓝᓝᓘᓗ"), this.e);
			}
			if (this.b != null)
			{
				info.AddValue(global::a.a("ᒫᓊᓌᓔᓐᓛᓘᓞᓗᓍᒲᓖᓊᓐᓎ"), this.b);
			}
			if (this.a != ImageDrawMode.Stretched)
			{
				info.AddValue(global::a.a("ᒫᓊᓌᓔᓐᓛᓘᓞᓗᓍᒲᓖᓊᓐᓎᒭᓛᓊᓠᒶᓘᓍᓎ"), this.a);
			}
			if (this.a != 1)
			{
				info.AddValue(global::a.a("ᒬᓘᓕᓞᓖᓗᒼᓙᓊᓗ"), this.a);
			}
			if (this.a)
			{
				info.AddValue(global::a.a("ᒬᓘᓗᓝᓊᓒᓗᓎᓛ"), this.a);
			}
			if (this.c != -1)
			{
				info.AddValue(global::a.a("ᒬᓘᓗᓝᓛᓘᓕᒱᓎᓒᓐᓑᓝ"), this.c);
			}
			if (this.a != null)
			{
				info.AddValue(global::a.a("ᒬᓞᓛᓜᓘᓛ"), this.a);
			}
			if (this.h != -1)
			{
				info.AddValue(global::a.a("ᒭᓒᓜᓊᓋᓕᓎᓍᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), this.h);
			}
			if (this.f.Length > 0)
			{
				info.AddValue(global::a.a("ᒭᓒᓜᓊᓋᓕᓎᓍᒲᓖᓊᓐᓎᒴᓎᓢ"), this.f);
			}
			if (!this.b)
			{
				info.AddValue(global::a.a("ᒮᓗᓊᓋᓕᓎᓍ"), this.b);
			}
			if (!this.d)
			{
				info.AddValue(global::a.a("ᒮᓡᓙᓊᓗᓍᓊᓋᓕᓎ"), this.d);
			}
			if (this.a != ButtonAlignment.Default)
			{
				info.AddValue(global::a.a("ᒫᓞᓝᓝᓘᓗᒪᓕᓒᓐᓗᓖᓎᓗᓝ"), this.a);
			}
			if (this.c != ButtonAlignment.Default)
			{
				info.AddValue(global::a.a("ᒮᓡᓙᓊᓗᓍᒫᓞᓝᓝᓘᓗᒪᓕᓒᓐᓗᓖᓎᓗᓝ"), this.c);
			}
			if (this.b != ButtonAlignment.Default)
			{
				info.AddValue(global::a.a("ᒬᓕᓘᓜᓎᒫᓞᓝᓝᓘᓗᒪᓕᓒᓐᓗᓖᓎᓗᓝ"), this.b);
			}
			if (this.e != -1)
			{
				info.AddValue(global::a.a("ᒬᓘᓕᓕᓊᓙᓜᓎᓍᒫᓞᓝᓝᓘᓗᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), this.e);
			}
			if (this.c.Length > 0)
			{
				info.AddValue(global::a.a("ᒬᓘᓕᓕᓊᓙᓜᓎᓍᒫᓞᓝᓝᓘᓗᒲᓖᓊᓐᓎᒴᓎᓢ"), this.c);
			}
			if (this.f != -1)
			{
				info.AddValue(global::a.a("ᒮᓡᓙᓊᓗᓍᒫᓞᓝᓝᓘᓗᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), this.f);
			}
			if (this.d.Length > 0)
			{
				info.AddValue(global::a.a("ᒮᓡᓙᓊᓗᓍᒫᓞᓝᓝᓘᓗᒲᓖᓊᓐᓎᒴᓎᓢ"), this.d);
			}
			if (!this.i)
			{
				info.AddValue(global::a.a("ᒮᓡᓙᓊᓗᓍᓎᓍ"), this.i);
			}
			if (this.g != -1)
			{
				info.AddValue(global::a.a("ᒯᓘᓌᓞᓜᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), this.g);
			}
			if (this.e.Length > 0)
			{
				info.AddValue(global::a.a("ᒯᓘᓌᓞᓜᒲᓖᓊᓐᓎᒴᓎᓢ"), this.e);
			}
			if (this.b != -1)
			{
				info.AddValue(global::a.a("ᒱᓎᓊᓍᓎᓛᒱᓎᓒᓐᓑᓝ"), this.b);
			}
			if (this.a != null)
			{
				info.AddValue(global::a.a("ᒲᓌᓘᓗ"), this.a);
			}
			if (this.a != null)
			{
				info.AddValue(global::a.a("ᒲᓖᓊᓐᓎ"), this.a);
			}
			if (this.b != Alignment.Near)
			{
				info.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒪᓕᓒᓐᓗᓖᓎᓗᓝ"), this.b);
			}
			if (this.i != -1)
			{
				info.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), this.i);
			}
			if (this.g.Length > 0)
			{
				info.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒴᓎᓢ"), this.g);
			}
			if (this.a.Count > 0)
			{
				info.AddValue(global::a.a("ᒲᓝᓎᓖᓜ"), this.a);
			}
			if (this.a.ShouldSerialize())
			{
				info.AddValue(global::a.a("ᒲᓝᓎᓖᓜᒼᓝᓊᓝᓎᒼᓝᓢᓕᓎᓜ"), this.a);
			}
			if (this.b.ShouldSerialize())
			{
				info.AddValue(global::a.a("ᒼᓝᓊᓝᓎᒼᓝᓢᓕᓎᓜ"), this.b);
			}
			if (this.b != global::a.a(""))
			{
				info.AddValue(global::a.a("ᒴᓎᓢ"), this.b);
			}
			if (!this.j)
			{
				info.AddValue(global::a.a("ᒼᓑᓘᓠᒰᓛᓘᓞᓙᒬᓊᓙᓝᓒᓘᓗ"), this.j);
			}
			if (this.h)
			{
				info.AddValue(global::a.a("ᒼᓙᓎᓌᓒᓊᓕᒰᓛᓘᓞᓙ"), this.h);
			}
			if (this.a != null)
			{
				if (this.a.GetType() != typeof(string))
				{
					info.AddValue(global::a.a("ᒽᓊᓐᒽᓢᓙᓎᒷᓊᓖᓎ"), this.a.GetType().FullName);
				}
				if (this.a.GetType().IsEnum)
				{
					int num = (int)this.a;
					info.AddValue(global::a.a("ᒽᓊᓐ"), this.a);
				}
				else
				{
					if (this.a.GetType() != typeof(string))
					{
						info.AddValue(global::a.a("ᒽᓊᓐᒽᓢᓙᓎᒷᓊᓖᓎ"), this.a.GetType().FullName);
					}
					info.AddValue(global::a.a("ᒽᓊᓐ"), this.a);
				}
			}
			if (this.a != global::a.a(""))
			{
				info.AddValue(global::a.a("ᒽᓊᓐᒼᓝᓛᓒᓗᓐ"), this.a);
			}
			if (this.h != global::a.a(""))
			{
				info.AddValue(global::a.a("ᒽᓎᓡᓝ"), this.h);
			}
			if (this.a != Alignment.Near)
			{
				info.AddValue(global::a.a("ᒽᓎᓡᓝᒪᓕᓒᓐᓗᓖᓎᓗᓝ"), this.a);
			}
			if (this.i != global::a.a(""))
			{
				info.AddValue(global::a.a("ᒽᓘᓘᓕᒽᓒᓙᒽᓎᓡᓝ"), this.i);
			}
			if (!this.c)
			{
				info.AddValue(global::a.a("ᒿᓒᓜᓒᓋᓕᓎ"), this.c);
			}
		}

		// Token: 0x06000354 RID: 852 RVA: 0x000162B4 File Offset: 0x000144B4
		public ExplorerBarGroup(string text)
		{
			this.h = text;
			this.a = new ExplorerBarItemCollection(this);
			this.a = Alignment.Near;
			this.b = new ExplorerBarStateStyles(this, this.FormatStyle, null, null);
			this.a = new ExplorerBarStateStyles(this, this.ItemsFormatStyle, null, null);
		}

		// Token: 0x06000355 RID: 853 RVA: 0x00016417 File Offset: 0x00014617
		public ExplorerBarGroup() : this(global::a.a(""))
		{
		}

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x06000356 RID: 854 RVA: 0x00016429 File Offset: 0x00014629
		// (set) Token: 0x06000357 RID: 855 RVA: 0x00016431 File Offset: 0x00014631
		[Description("Indicates the number of columns in the ExplorerBar control that the group spans.")]
		[DefaultValue(1)]
		public int ColumnSpan
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					if (value < 1)
					{
						throw new InvalidOperationException();
					}
					this.a = value;
					this.a();
				}
			}
		}

		// Token: 0x06000358 RID: 856 RVA: 0x00016453 File Offset: 0x00014653
		internal void a()
		{
			if (this.a != null && this.a.a() != null)
			{
				this.a.e();
			}
		}

		// Token: 0x06000359 RID: 857 RVA: 0x00016475 File Offset: 0x00014675
		internal void b()
		{
			if (this.a != null)
			{
				this.a.f();
			}
		}

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x0600035A RID: 858 RVA: 0x0001648A File Offset: 0x0001468A
		// (set) Token: 0x0600035B RID: 859 RVA: 0x00016492 File Offset: 0x00014692
		[DefaultValue(false)]
		public bool Container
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
					if (this.a != null)
					{
						this.a.c(this);
					}
				}
			}
		}

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x0600035C RID: 860 RVA: 0x000164B8 File Offset: 0x000146B8
		// (set) Token: 0x0600035D RID: 861 RVA: 0x000164C0 File Offset: 0x000146C0
		[Localizable(true)]
		[DefaultValue(-1)]
		[Description("The height of the header of the ExplorerBarGroup in pixels.")]
		public int HeaderHeight
		{
			get
			{
				return this.b;
			}
			set
			{
				if (this.b != value)
				{
					this.b = value;
					this.a();
				}
			}
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x0600035E RID: 862 RVA: 0x000164D8 File Offset: 0x000146D8
		// (set) Token: 0x0600035F RID: 863 RVA: 0x000164E0 File Offset: 0x000146E0
		[DefaultValue(-1)]
		[Localizable(true)]
		[Description("The height of the ExplorerBarContainerControl in pixels.")]
		public int ContainerHeight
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
					if (this.a)
					{
						this.a();
					}
				}
			}
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x06000360 RID: 864 RVA: 0x00016500 File Offset: 0x00014700
		// (set) Token: 0x06000361 RID: 865 RVA: 0x00016508 File Offset: 0x00014708
		[DefaultValue(null)]
		public ExplorerBarContainerControl ContainerControl
		{
			get
			{
				return this.a;
			}
			set
			{
				if (value != this.a)
				{
					if (this.a && value == null)
					{
						this.Container = false;
					}
					this.a = value;
					if (this.a != null && this.a != null)
					{
						this.a.b = this.a.a();
						this.a.c = this;
					}
					if (this.a != null)
					{
						this.a.c = this;
					}
					this.a();
				}
			}
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x06000362 RID: 866 RVA: 0x00016583 File Offset: 0x00014783
		// (set) Token: 0x06000363 RID: 867 RVA: 0x0001658B File Offset: 0x0001478B
		[Description("An object that contains data to associate with the ExplorerBarGroup.")]
		[Browsable(false)]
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

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x06000364 RID: 868 RVA: 0x00016594 File Offset: 0x00014794
		// (set) Token: 0x06000365 RID: 869 RVA: 0x0001659C File Offset: 0x0001479C
		[Description("The icon that is displayed on the ExplorerBarGroup.")]
		[Localizable(true)]
		[DefaultValue(null)]
		public Icon Icon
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

		// Token: 0x06000366 RID: 870 RVA: 0x000165B4 File Offset: 0x000147B4
		internal Rectangle a()
		{
			return this.a;
		}

		// Token: 0x06000367 RID: 871 RVA: 0x000165BC File Offset: 0x000147BC
		internal void a(Rectangle A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06000368 RID: 872 RVA: 0x000165C5 File Offset: 0x000147C5
		internal Rectangle b()
		{
			return this.b;
		}

		// Token: 0x06000369 RID: 873 RVA: 0x000165CD File Offset: 0x000147CD
		internal void b(Rectangle A_1)
		{
			this.b = A_1;
		}

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x0600036A RID: 874 RVA: 0x000165D6 File Offset: 0x000147D6
		// (set) Token: 0x0600036B RID: 875 RVA: 0x000165DE File Offset: 0x000147DE
		[Description("A string that contains data to associate with the ExplorerBarGroup.")]
		[DefaultValue("")]
		public string TagString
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

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x0600036C RID: 876 RVA: 0x000165E7 File Offset: 0x000147E7
		[Browsable(false)]
		public int Index
		{
			get
			{
				return this.d;
			}
		}

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x0600036D RID: 877 RVA: 0x000165EF File Offset: 0x000147EF
		// (set) Token: 0x0600036E RID: 878 RVA: 0x000165F7 File Offset: 0x000147F7
		[DefaultValue("")]
		[Description("A string that uniquely identifies this ExplorerBarGroup in a collection.")]
		public string Key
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

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x0600036F RID: 879 RVA: 0x00016600 File Offset: 0x00014800
		// (set) Token: 0x06000370 RID: 880 RVA: 0x00016608 File Offset: 0x00014808
		[DefaultValue(Alignment.Near)]
		[Description("The alignment of the text in the ExplorerBarGroup.")]
		[Localizable(true)]
		public Alignment TextAlignment
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(Alignment), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.a != value)
				{
					this.a = value;
					this.b();
				}
			}
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x06000371 RID: 881 RVA: 0x0001663D File Offset: 0x0001483D
		// (set) Token: 0x06000372 RID: 882 RVA: 0x00016645 File Offset: 0x00014845
		[Description("The alignment of the image in the ExplorerBarGroup.")]
		[Localizable(true)]
		[DefaultValue(Alignment.Near)]
		public Alignment ImageAlignment
		{
			get
			{
				return this.b;
			}
			set
			{
				if (!Enum.IsDefined(typeof(Alignment), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.b != value)
				{
					this.b = value;
					this.b();
				}
			}
		}

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x06000373 RID: 883 RVA: 0x0001667A File Offset: 0x0001487A
		// (set) Token: 0x06000374 RID: 884 RVA: 0x00016682 File Offset: 0x00014882
		[Description("Indicates whether the ExplorerBarGroup is enabled.")]
		[Localizable(true)]
		[DefaultValue(true)]
		public bool Enabled
		{
			get
			{
				return this.b;
			}
			set
			{
				if (this.b != value)
				{
					this.b = value;
					if (this.a != null)
					{
						this.a.Enabled = value;
					}
					this.b();
				}
			}
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x06000375 RID: 885 RVA: 0x000166AE File Offset: 0x000148AE
		// (set) Token: 0x06000376 RID: 886 RVA: 0x000166B6 File Offset: 0x000148B6
		[DefaultValue(true)]
		[Description("A value indicating whether the ExplorerBarGroup is visble.")]
		[Localizable(true)]
		public bool Visible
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
						this.a.Visible = value;
					}
					this.a();
				}
			}
		}

		// Token: 0x06000377 RID: 887 RVA: 0x000166E2 File Offset: 0x000148E2
		internal ItemState a()
		{
			return this.a;
		}

		// Token: 0x06000378 RID: 888 RVA: 0x000166EA File Offset: 0x000148EA
		internal void a(ItemState A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06000379 RID: 889 RVA: 0x000166F3 File Offset: 0x000148F3
		internal Rectangle c()
		{
			return this.c;
		}

		// Token: 0x0600037A RID: 890 RVA: 0x000166FB File Offset: 0x000148FB
		internal void c(Rectangle A_1)
		{
			this.c = A_1;
			this.c();
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x0600037B RID: 891 RVA: 0x0001670A File Offset: 0x0001490A
		[Browsable(false)]
		public Rectangle HeaderBounds
		{
			get
			{
				return this.c;
			}
		}

		// Token: 0x0600037C RID: 892 RVA: 0x00016714 File Offset: 0x00014914
		internal ButtonAlignment a()
		{
			ButtonAlignment buttonAlignment = this.CloseButtonAlignment;
			if (buttonAlignment == ButtonAlignment.Default)
			{
				buttonAlignment = ButtonAlignment.Right;
			}
			if (this.ExplorerBar != null && this.ExplorerBar.RightToLeft == RightToLeft.Yes)
			{
				if (buttonAlignment == ButtonAlignment.Right)
				{
					return ButtonAlignment.Left;
				}
				if (buttonAlignment == ButtonAlignment.Left)
				{
					return ButtonAlignment.Right;
				}
			}
			return buttonAlignment;
		}

		// Token: 0x0600037D RID: 893 RVA: 0x00016750 File Offset: 0x00014950
		internal ButtonAlignment b()
		{
			ButtonAlignment buttonAlignment = this.ExpandButtonAlignment;
			if (buttonAlignment == ButtonAlignment.Default)
			{
				if (this.ExplorerBar != null)
				{
					if (this.ExplorerBar.VisualStyle == VisualStyle.VS2005)
					{
						buttonAlignment = ButtonAlignment.Left;
					}
					else
					{
						buttonAlignment = ButtonAlignment.Right;
					}
				}
				else
				{
					buttonAlignment = ButtonAlignment.Right;
				}
			}
			if (this.ExplorerBar != null && this.ExplorerBar.RightToLeft == RightToLeft.Yes)
			{
				if (buttonAlignment == ButtonAlignment.Right)
				{
					return ButtonAlignment.Left;
				}
				if (buttonAlignment == ButtonAlignment.Left)
				{
					return ButtonAlignment.Right;
				}
			}
			return buttonAlignment;
		}

		// Token: 0x0600037E RID: 894 RVA: 0x000167AC File Offset: 0x000149AC
		private void c()
		{
			if (this.c.Height > 0 && this.c.Width > this.a() + 8)
			{
				int num = (this.c.Height - this.a()) / 2;
				int num2 = 0;
				if (this.e)
				{
					if (this.a() == ButtonAlignment.Right)
					{
						num2 = this.c.Right - this.a() - 6;
					}
					else
					{
						num2 = this.c.Left + 4;
					}
					this.a = new Rectangle(num2, num + this.c.Top, this.a(), this.a());
					if (this.a.Right + 6 > this.c.Right)
					{
						this.a = Rectangle.Empty;
					}
				}
				else
				{
					this.a = Rectangle.Empty;
				}
				if (this.d)
				{
					int x;
					if (this.b() == ButtonAlignment.Right)
					{
						if (this.e && this.a() == ButtonAlignment.Right)
						{
							x = num2 - this.a() - 2;
						}
						else
						{
							x = this.c.Right - this.a() - 6;
						}
					}
					else if (this.e && this.a() == ButtonAlignment.Left)
					{
						x = num2 + this.a() + 2;
					}
					else
					{
						x = this.c.Left + 4;
					}
					this.b = new Rectangle(x, num + this.c.Top, this.a(), this.a());
					if (this.b.Right + 6 > this.c.Right)
					{
						this.b = Rectangle.Empty;
						return;
					}
				}
				else
				{
					this.b = Rectangle.Empty;
				}
			}
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x0600037F RID: 895 RVA: 0x00016953 File Offset: 0x00014B53
		// (set) Token: 0x06000380 RID: 896 RVA: 0x0001695B File Offset: 0x00014B5B
		[Localizable(true)]
		[Obsolete("'ButtonAlignment' is obsolete: This property has been deprecated. Use the CloseButtonAlignment and ExpandButtonAlignment properties instead")]
		[Browsable(false)]
		[Description("Indicates the default alignment of the expand and close buttons on the ExplorerBarGroup.")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public ButtonAlignment ButtonAlignment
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
					this.c();
					this.b();
				}
			}
		}

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x06000381 RID: 897 RVA: 0x00016979 File Offset: 0x00014B79
		// (set) Token: 0x06000382 RID: 898 RVA: 0x00016981 File Offset: 0x00014B81
		[Description("Indicates the default alignment of the close button on the ExplorerBarGroup.")]
		[DefaultValue(ButtonAlignment.Default)]
		[Localizable(true)]
		public ButtonAlignment CloseButtonAlignment
		{
			get
			{
				return this.b;
			}
			set
			{
				if (this.b != value)
				{
					this.b = value;
					if (this.e)
					{
						this.c();
						this.b();
					}
				}
			}
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x06000383 RID: 899 RVA: 0x000169A7 File Offset: 0x00014BA7
		// (set) Token: 0x06000384 RID: 900 RVA: 0x000169AF File Offset: 0x00014BAF
		[Description("Indicates the default alignment of the expand button on the ExplorerBarGroup.")]
		[Localizable(true)]
		[DefaultValue(ButtonAlignment.Default)]
		public ButtonAlignment ExpandButtonAlignment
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
					if (this.d)
					{
						this.c();
						this.b();
					}
				}
			}
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x06000385 RID: 901 RVA: 0x000169D5 File Offset: 0x00014BD5
		// (set) Token: 0x06000386 RID: 902 RVA: 0x000169DD File Offset: 0x00014BDD
		[Localizable(true)]
		[DefaultValue(null)]
		[Description("The cursor that is displayed when the mouse pointer is over the group.")]
		public Cursor Cursor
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

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x06000387 RID: 903 RVA: 0x000169E6 File Offset: 0x00014BE6
		// (set) Token: 0x06000388 RID: 904 RVA: 0x000169EE File Offset: 0x00014BEE
		[DefaultValue(true)]
		[Description("Indicates whether the expand button is displayed on the group.")]
		public bool Expandable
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
					this.c = Rectangle.Empty;
					this.a();
				}
			}
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x06000389 RID: 905 RVA: 0x00016A11 File Offset: 0x00014C11
		// (set) Token: 0x0600038A RID: 906 RVA: 0x00016A19 File Offset: 0x00014C19
		[TypeConverter(typeof(Janus.Windows.ExplorerBar.Design.ImageIndexConverter))]
		[Editor(typeof(ImageIndexEditor), typeof(UITypeEditor))]
		[Description("Represents the image list index value of the image displayed instead of the default collapsed button image.")]
		[DefaultValue(-1)]
		public int CollapsedButtonImageIndex
		{
			get
			{
				return this.e;
			}
			set
			{
				if (this.e != value)
				{
					this.e = value;
					this.c = global::a.a("");
					this.b();
				}
			}
		}

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x0600038B RID: 907 RVA: 0x00016A41 File Offset: 0x00014C41
		// (set) Token: 0x0600038C RID: 908 RVA: 0x00016A49 File Offset: 0x00014C49
		[Description("The key accessor for the image in the ImageList displayed instead of the default collapsed button image.")]
		[Editor(typeof(ImageKeyEditor), typeof(UITypeEditor))]
		[DefaultValue("")]
		[TypeConverter(typeof(Janus.Windows.ExplorerBar.Design.ImageKeyConverter))]
		public string CollapsedButtonImageKey
		{
			get
			{
				return this.c;
			}
			set
			{
				if (value == null)
				{
					value = global::a.a("");
				}
				if (this.c != value)
				{
					this.c = value;
					this.e = -1;
					this.b();
				}
			}
		}

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x0600038D RID: 909 RVA: 0x00016A7C File Offset: 0x00014C7C
		// (set) Token: 0x0600038E RID: 910 RVA: 0x00016A84 File Offset: 0x00014C84
		[TypeConverter(typeof(Janus.Windows.ExplorerBar.Design.ImageIndexConverter))]
		[Description("Represents the image list index value of the image displayed instead of the default expand button image.")]
		[Editor(typeof(ImageIndexEditor), typeof(UITypeEditor))]
		[DefaultValue(-1)]
		public int ExpandButtonImageIndex
		{
			get
			{
				return this.f;
			}
			set
			{
				if (this.f != value)
				{
					this.f = value;
					this.d = global::a.a("");
					this.b();
				}
			}
		}

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x0600038F RID: 911 RVA: 0x00016AAC File Offset: 0x00014CAC
		// (set) Token: 0x06000390 RID: 912 RVA: 0x00016AB4 File Offset: 0x00014CB4
		[TypeConverter(typeof(Janus.Windows.ExplorerBar.Design.ImageKeyConverter))]
		[Description("Represents the key accessor for the image in the ImageList displayed instead of the default expand button image.")]
		[Editor(typeof(ImageKeyEditor), typeof(UITypeEditor))]
		[DefaultValue("")]
		public string ExpandButtonImageKey
		{
			get
			{
				return this.d;
			}
			set
			{
				if (value == null)
				{
					value = global::a.a("");
				}
				if (this.d != value)
				{
					this.d = value;
					this.f = -1;
					this.b();
				}
			}
		}

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x06000391 RID: 913 RVA: 0x00016AE7 File Offset: 0x00014CE7
		// (set) Token: 0x06000392 RID: 914 RVA: 0x00016AEF File Offset: 0x00014CEF
		[Description("Indicates whether the close button is displayed on the group.")]
		[DefaultValue(false)]
		public bool ShowCloseButton
		{
			get
			{
				return this.e;
			}
			set
			{
				if (this.e != value)
				{
					this.e = value;
					this.c = Rectangle.Empty;
					this.a();
				}
			}
		}

		// Token: 0x06000393 RID: 915 RVA: 0x00016B12 File Offset: 0x00014D12
		internal bool a()
		{
			return this.f;
		}

		// Token: 0x06000394 RID: 916 RVA: 0x00016B1A File Offset: 0x00014D1A
		internal void a(bool A_1)
		{
			if (this.f != A_1)
			{
				this.f = A_1;
				if (this.ExplorerBar != null)
				{
					this.ExplorerBar.Invalidate(this.c);
				}
			}
		}

		// Token: 0x06000395 RID: 917 RVA: 0x00016B45 File Offset: 0x00014D45
		internal bool b()
		{
			return this.g;
		}

		// Token: 0x06000396 RID: 918 RVA: 0x00016B4D File Offset: 0x00014D4D
		internal void b(bool A_1)
		{
			if (this.g != A_1)
			{
				this.g = A_1;
				if (this.ExplorerBar != null)
				{
					this.ExplorerBar.Invalidate(this.c);
				}
			}
		}

		// Token: 0x06000397 RID: 919 RVA: 0x00016B78 File Offset: 0x00014D78
		internal ExplorerBarGroup a()
		{
			ExplorerBarGroup explorerBarGroup = (ExplorerBarGroup)base.MemberwiseClone();
			explorerBarGroup.a = new ExplorerBarItemCollection(explorerBarGroup);
			explorerBarGroup.a = null;
			explorerBarGroup.a = this.a;
			return explorerBarGroup;
		}

		// Token: 0x06000398 RID: 920 RVA: 0x00016BB4 File Offset: 0x00014DB4
		internal int a()
		{
			if (this.ExplorerBar == null)
			{
				return 18;
			}
			switch (this.ExplorerBar.VisualStyle)
			{
			case VisualStyle.Office2003:
				return 15;
			case VisualStyle.VS2005:
				return 13;
			default:
				return 18;
			}
		}

		// Token: 0x06000399 RID: 921 RVA: 0x00016BF2 File Offset: 0x00014DF2
		internal Rectangle d()
		{
			return this.d;
		}

		// Token: 0x0600039A RID: 922 RVA: 0x00016BFC File Offset: 0x00014DFC
		internal void d(Rectangle A_1)
		{
			this.d = A_1;
			if (this.a != null)
			{
				Rectangle bounds = A_1;
				if (this.ExplorerBar != null && this.ExplorerBar.d(this))
				{
					bounds.X++;
					bounds.Height--;
					bounds.Width -= 2;
				}
				if (!A_1.IsEmpty)
				{
					this.a.Bounds = bounds;
				}
			}
		}

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x0600039B RID: 923 RVA: 0x00016C72 File Offset: 0x00014E72
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Browsable(false)]
		[Description("A collection containing all the items in this group.")]
		public ExplorerBarItemCollection Items
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x0600039C RID: 924 RVA: 0x00016C7A File Offset: 0x00014E7A
		// (set) Token: 0x0600039D RID: 925 RVA: 0x00016C82 File Offset: 0x00014E82
		[Editor(typeof(ImageEditor), typeof(UITypeEditor))]
		[DefaultValue(null)]
		[Localizable(true)]
		[Description("The image displayed on the ExplorerBarGroup.")]
		public Image Image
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

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x0600039E RID: 926 RVA: 0x00016C9A File Offset: 0x00014E9A
		// (set) Token: 0x0600039F RID: 927 RVA: 0x00016CA2 File Offset: 0x00014EA2
		[Editor(typeof(ImageIndexEditor), typeof(UITypeEditor))]
		[DefaultValue(-1)]
		[Description("The index value of the image displayed by the ExplorerBarGroup when the mouse moves over it.")]
		[TypeConverter(typeof(Janus.Windows.ExplorerBar.Design.ImageIndexConverter))]
		public int FocusImageIndex
		{
			get
			{
				return this.g;
			}
			set
			{
				if (this.g != value)
				{
					this.g = value;
					this.e = global::a.a("");
					this.a();
				}
			}
		}

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x060003A0 RID: 928 RVA: 0x00016CCA File Offset: 0x00014ECA
		// (set) Token: 0x060003A1 RID: 929 RVA: 0x00016CD2 File Offset: 0x00014ED2
		[Description("The key accessor for the image in the ImageList displayed by the ExplorerBarGroup when the mouse moves over it.")]
		[DefaultValue("")]
		[Editor(typeof(ImageKeyEditor), typeof(UITypeEditor))]
		[TypeConverter(typeof(Janus.Windows.ExplorerBar.Design.ImageKeyConverter))]
		public string FocusImageKey
		{
			get
			{
				return this.e;
			}
			set
			{
				if (value == null)
				{
					value = global::a.a("");
				}
				if (this.e != value)
				{
					this.e = value;
					this.g = -1;
					this.a();
				}
			}
		}

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x060003A2 RID: 930 RVA: 0x00016D05 File Offset: 0x00014F05
		// (set) Token: 0x060003A3 RID: 931 RVA: 0x00016D0D File Offset: 0x00014F0D
		[Description("The index value of the image displayed by the ExplorerBarGroup when it is disabled.")]
		[Editor(typeof(ImageIndexEditor), typeof(UITypeEditor))]
		[DefaultValue(-1)]
		[TypeConverter(typeof(Janus.Windows.ExplorerBar.Design.ImageIndexConverter))]
		public int DisabledImageIndex
		{
			get
			{
				return this.h;
			}
			set
			{
				if (this.h != value)
				{
					this.h = value;
					this.f = global::a.a("");
					this.a();
				}
			}
		}

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x060003A4 RID: 932 RVA: 0x00016D35 File Offset: 0x00014F35
		// (set) Token: 0x060003A5 RID: 933 RVA: 0x00016D3D File Offset: 0x00014F3D
		[Description("The key accessor for the image in the ImageList displayed by the ExplorerBarGroup when it is disabled.")]
		[Editor(typeof(ImageKeyEditor), typeof(UITypeEditor))]
		[TypeConverter(typeof(Janus.Windows.ExplorerBar.Design.ImageKeyConverter))]
		[DefaultValue("")]
		public string DisabledImageKey
		{
			get
			{
				return this.f;
			}
			set
			{
				if (value == null)
				{
					value = global::a.a("");
				}
				if (this.f != value)
				{
					this.f = value;
					this.h = -1;
					this.a();
				}
			}
		}

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x060003A6 RID: 934 RVA: 0x00016D70 File Offset: 0x00014F70
		// (set) Token: 0x060003A7 RID: 935 RVA: 0x00016D78 File Offset: 0x00014F78
		[Editor(typeof(ImageIndexEditor), typeof(UITypeEditor))]
		[TypeConverter(typeof(Janus.Windows.ExplorerBar.Design.ImageIndexConverter))]
		[DefaultValue(-1)]
		[Description("The index value of the image displayed by the ExplorerBarGroup.")]
		public int ImageIndex
		{
			get
			{
				return this.i;
			}
			set
			{
				if (this.i != value)
				{
					this.i = value;
					this.g = global::a.a("");
					this.a();
				}
			}
		}

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x060003A8 RID: 936 RVA: 0x00016DA0 File Offset: 0x00014FA0
		// (set) Token: 0x060003A9 RID: 937 RVA: 0x00016DA8 File Offset: 0x00014FA8
		[TypeConverter(typeof(Janus.Windows.ExplorerBar.Design.ImageKeyConverter))]
		[DefaultValue("")]
		[Description("The key accessor for the image in the ImageList displayed by the ExplorerBarGroup.")]
		[Editor(typeof(ImageKeyEditor), typeof(UITypeEditor))]
		public string ImageKey
		{
			get
			{
				return this.g;
			}
			set
			{
				if (value == null)
				{
					value = global::a.a("");
				}
				if (this.g != value)
				{
					this.g = value;
					this.i = -1;
					this.a();
				}
			}
		}

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x060003AA RID: 938 RVA: 0x00016DDB File Offset: 0x00014FDB
		// (set) Token: 0x060003AB RID: 939 RVA: 0x00016DE3 File Offset: 0x00014FE3
		[DefaultValue(TriState.Empty)]
		[Description("Indicates whether a border is drawn around the group.")]
		public TriState ShowGroupBorder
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

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x060003AC RID: 940 RVA: 0x00016DFB File Offset: 0x00014FFB
		[Description("Indicates how to draw a watermark image in the background.")]
		[TypeConverter(typeof(ExpandableObjectConverter))]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public ExplorerBarWatermarkImage WatermarkImage
		{
			get
			{
				if (this.a == null)
				{
					this.a = new ExplorerBarWatermarkImage(this);
				}
				return this.a;
			}
		}

		// Token: 0x060003AD RID: 941 RVA: 0x00016E17 File Offset: 0x00015017
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeWatermarkImage()
		{
			return this.a != null && this.a.ShouldSerialize();
		}

		// Token: 0x060003AE RID: 942 RVA: 0x00016E2E File Offset: 0x0001502E
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetWatermarkImage()
		{
			this.WatermarkImage.Reset();
		}

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x060003AF RID: 943 RVA: 0x00016E3B File Offset: 0x0001503B
		// (set) Token: 0x060003B0 RID: 944 RVA: 0x00016E43 File Offset: 0x00015043
		[Localizable(true)]
		[Description("The text displayed on the ExplorerBarGroup.")]
		[DefaultValue("")]
		public string Text
		{
			get
			{
				return this.h;
			}
			set
			{
				if (this.h != value)
				{
					this.h = value;
					this.b();
				}
			}
		}

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x060003B1 RID: 945 RVA: 0x00016E60 File Offset: 0x00015060
		// (set) Token: 0x060003B2 RID: 946 RVA: 0x00016E68 File Offset: 0x00015068
		[Localizable(true)]
		[DefaultValue("")]
		[Description("The text that appears as a ToolTip for the ExplorerBarGroup.")]
		public string ToolTipText
		{
			get
			{
				return this.i;
			}
			set
			{
				if (this.i != value)
				{
					this.i = value;
				}
			}
		}

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x060003B3 RID: 947 RVA: 0x00016E7F File Offset: 0x0001507F
		// (set) Token: 0x060003B4 RID: 948 RVA: 0x00016E87 File Offset: 0x00015087
		[DefaultValue(false)]
		[Description("Indicates whether the group should be displayed as a special group.")]
		public bool SpecialGroup
		{
			get
			{
				return this.h;
			}
			set
			{
				if (this.h != value)
				{
					this.h = value;
					this.b();
				}
			}
		}

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x060003B5 RID: 949 RVA: 0x00016E9F File Offset: 0x0001509F
		// (set) Token: 0x060003B6 RID: 950 RVA: 0x00016EA7 File Offset: 0x000150A7
		[DefaultValue(null)]
		[Description("The background image displayed in the background of the group.")]
		[Editor(typeof(ImageEditor), typeof(UITypeEditor))]
		public Image BackgroundImage
		{
			get
			{
				return this.b;
			}
			set
			{
				if (this.b != value)
				{
					this.b = value;
					this.b();
				}
			}
		}

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x060003B7 RID: 951 RVA: 0x00016EBF File Offset: 0x000150BF
		// (set) Token: 0x060003B8 RID: 952 RVA: 0x00016EC7 File Offset: 0x000150C7
		[DefaultValue(ImageDrawMode.Stretched)]
		[Description("Specifies how the background image is draw in the ExplorerBar.")]
		public ImageDrawMode BackgroundImageDrawMode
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
					this.b();
				}
			}
		}

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x060003B9 RID: 953 RVA: 0x00016EDF File Offset: 0x000150DF
		[Browsable(false)]
		public ExplorerBar ExplorerBar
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

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x060003BA RID: 954 RVA: 0x00016EF6 File Offset: 0x000150F6
		[Obsolete("'FormatStyle' is obsolete: This property has been deprecated. Use the StateStyles.FormatStyle property instead")]
		[TypeConverter(typeof(ExpandableObjectConverter))]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Description("The ExplorerBarFormatStyle used to draw this ExplorerBarGroup in the ExplorerBar control.")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public ExplorerBarFormatStyle FormatStyle
		{
			get
			{
				if (this.a == null)
				{
					this.a = new ExplorerBarFormatStyle(this);
				}
				return this.a;
			}
		}

		// Token: 0x060003BB RID: 955 RVA: 0x00016F12 File Offset: 0x00015112
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetFormatStyle()
		{
			if (this.a != null)
			{
				this.a.a = null;
			}
			this.a = null;
		}

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x060003BC RID: 956 RVA: 0x00016F2F File Offset: 0x0001512F
		// (set) Token: 0x060003BD RID: 957 RVA: 0x00016F37 File Offset: 0x00015137
		[DefaultValue(true)]
		[Description("Indicates whether the ExplorerBarGroup is expanded.")]
		public bool Expanded
		{
			get
			{
				return this.i;
			}
			set
			{
				if (this.i != value)
				{
					if (this.a != null)
					{
						this.a.d(this);
						return;
					}
					this.i = value;
				}
			}
		}

		// Token: 0x060003BE RID: 958 RVA: 0x00016F5E File Offset: 0x0001515E
		internal void c(bool A_1)
		{
			this.i = A_1;
		}

		// Token: 0x060003BF RID: 959 RVA: 0x00016F67 File Offset: 0x00015167
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeFormatStyle()
		{
			return this.a != null && !this.a.a();
		}

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x060003C0 RID: 960 RVA: 0x00016F81 File Offset: 0x00015181
		// (set) Token: 0x060003C1 RID: 961 RVA: 0x00016F89 File Offset: 0x00015189
		[Description("Indicates whether the header section is displayed in the ExplorerBar control.")]
		[DefaultValue(true)]
		public bool ShowGroupCaption
		{
			get
			{
				return this.j;
			}
			set
			{
				if (this.j != value)
				{
					this.j = value;
					this.a();
				}
			}
		}

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x060003C2 RID: 962 RVA: 0x00016FA1 File Offset: 0x000151A1
		[Description("Represents the object that holds the format styles used to draw the items whitin this group in their different states.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public ExplorerBarStateStyles ItemsStateStyles
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x060003C3 RID: 963 RVA: 0x00016FA9 File Offset: 0x000151A9
		[Description("Represents the object that holds the format styles used to draw the header in its different states.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public ExplorerBarStateStyles StateStyles
		{
			get
			{
				return this.b;
			}
		}

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x060003C4 RID: 964 RVA: 0x00016FB1 File Offset: 0x000151B1
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		[Description("The ExplorerBarFormatStyle used to draw the ExplorerBarItem objects whitin this group.")]
		[Obsolete("'ItemsFormatStyle' is obsolete: This property has been deprecated. Use the ItemsStateStyles.FormatStyle property instead")]
		[TypeConverter(typeof(ExpandableObjectConverter))]
		public ExplorerBarFormatStyle ItemsFormatStyle
		{
			get
			{
				if (this.b == null)
				{
					this.b = new ExplorerBarFormatStyle(this);
				}
				return this.b;
			}
		}

		// Token: 0x060003C5 RID: 965 RVA: 0x00016FCD File Offset: 0x000151CD
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetItemsFormatStyle()
		{
			if (this.b != null)
			{
				this.b.a = null;
			}
			this.b = null;
		}

		// Token: 0x060003C6 RID: 966 RVA: 0x00016FEA File Offset: 0x000151EA
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeItemsFormatStyle()
		{
			return this.b != null && !this.b.a();
		}

		// Token: 0x0400014F RID: 335
		private int a = 1;

		// Token: 0x04000150 RID: 336
		internal ExplorerBarGroupCollection a;

		// Token: 0x04000151 RID: 337
		internal bool a;

		// Token: 0x04000152 RID: 338
		private int b = -1;

		// Token: 0x04000153 RID: 339
		private int c = -1;

		// Token: 0x04000154 RID: 340
		internal ExplorerBarContainerControl a;

		// Token: 0x04000155 RID: 341
		private object a;

		// Token: 0x04000156 RID: 342
		private Icon a;

		// Token: 0x04000157 RID: 343
		private Rectangle a = Rectangle.Empty;

		// Token: 0x04000158 RID: 344
		private Rectangle b = Rectangle.Empty;

		// Token: 0x04000159 RID: 345
		private string a = global::a.a("");

		// Token: 0x0400015A RID: 346
		internal int d;

		// Token: 0x0400015B RID: 347
		private string b = string.Empty;

		// Token: 0x0400015C RID: 348
		private Alignment a;

		// Token: 0x0400015D RID: 349
		private Alignment b;

		// Token: 0x0400015E RID: 350
		private bool b = true;

		// Token: 0x0400015F RID: 351
		private bool c = true;

		// Token: 0x04000160 RID: 352
		private ItemState a;

		// Token: 0x04000161 RID: 353
		private Rectangle c = Rectangle.Empty;

		// Token: 0x04000162 RID: 354
		private ButtonAlignment a;

		// Token: 0x04000163 RID: 355
		private ButtonAlignment b;

		// Token: 0x04000164 RID: 356
		private ButtonAlignment c;

		// Token: 0x04000165 RID: 357
		private Cursor a;

		// Token: 0x04000166 RID: 358
		private bool d = true;

		// Token: 0x04000167 RID: 359
		private int e = -1;

		// Token: 0x04000168 RID: 360
		private string c = global::a.a("");

		// Token: 0x04000169 RID: 361
		private int f = -1;

		// Token: 0x0400016A RID: 362
		private string d = global::a.a("");

		// Token: 0x0400016B RID: 363
		private bool e;

		// Token: 0x0400016C RID: 364
		private bool f;

		// Token: 0x0400016D RID: 365
		private bool g;

		// Token: 0x0400016E RID: 366
		private Rectangle d;

		// Token: 0x0400016F RID: 367
		private ExplorerBarItemCollection a;

		// Token: 0x04000170 RID: 368
		private Image a;

		// Token: 0x04000171 RID: 369
		private int g = -1;

		// Token: 0x04000172 RID: 370
		private string e = global::a.a("");

		// Token: 0x04000173 RID: 371
		private int h = -1;

		// Token: 0x04000174 RID: 372
		private string f = global::a.a("");

		// Token: 0x04000175 RID: 373
		private int i = -1;

		// Token: 0x04000176 RID: 374
		private string g = global::a.a("");

		// Token: 0x04000177 RID: 375
		private TriState a;

		// Token: 0x04000178 RID: 376
		private ExplorerBarWatermarkImage a;

		// Token: 0x04000179 RID: 377
		private string h = global::a.a("");

		// Token: 0x0400017A RID: 378
		private string i = global::a.a("");

		// Token: 0x0400017B RID: 379
		private bool h;

		// Token: 0x0400017C RID: 380
		private Image b;

		// Token: 0x0400017D RID: 381
		private ImageDrawMode a;

		// Token: 0x0400017E RID: 382
		private ExplorerBarFormatStyle a;

		// Token: 0x0400017F RID: 383
		internal bool i = true;

		// Token: 0x04000180 RID: 384
		private bool j = true;

		// Token: 0x04000181 RID: 385
		internal int j = 1;

		// Token: 0x04000182 RID: 386
		private ExplorerBarStateStyles a;

		// Token: 0x04000183 RID: 387
		private ExplorerBarStateStyles b;

		// Token: 0x04000184 RID: 388
		private ExplorerBarFormatStyle b;
	}
}
