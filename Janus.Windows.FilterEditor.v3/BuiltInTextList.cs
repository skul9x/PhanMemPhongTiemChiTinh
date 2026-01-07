using System;
using System.ComponentModel;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.FilterEditor
{
	// Token: 0x02000008 RID: 8
	[Localizable(true)]
	public class BuiltInTextList : IJanusXmlLayoutsSupport
	{
		// Token: 0x060000A5 RID: 165 RVA: 0x00004F0D File Offset: 0x0000310D
		internal BuiltInTextList(FilterEditor filterEditor)
		{
			this.a = filterEditor;
			this.a();
			this.Reset();
		}

		// Token: 0x1700001F RID: 31
		public string this[BuiltInText textID]
		{
			get
			{
				if (!Enum.IsDefined(typeof(BuiltInText), textID))
				{
					throw new InvalidEnumArgumentException();
				}
				string text = this.b[(int)textID];
				if (text == null)
				{
					return this.a[(int)textID];
				}
				return text;
			}
			set
			{
				if (!Enum.IsDefined(typeof(BuiltInText), textID))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.a != null && this.a.FilterCondition != null && !this.a.g())
				{
					throw new InvalidOperationException(global::a.a("ᒽᓑᓎᒉᓋᓞᓒᓕᓝᒖᓒᓗᒉᓝᓎᓡᓝᓜᒉᓗᓎᓎᓍᒉᓝᓘᒉᓋᓎᒉᓜᓎᓝᒉᓋᓎᓏᓘᓛᓎᒉᓊᒉᒯᓒᓕᓝᓎᓛᒬᓘᓗᓍᓒᓝᓒᓘᓗᒉᓒᓜᒉᓊᓙᓙᓕᓒᓎᓍᒉᓝᓘᒉᓝᓑᓎᒉᒯᓒᓕᓝᓎᓛᒮᓍᓒᓝᓘᓛᒗ"));
				}
				this.b[(int)textID] = value;
				this.a.k();
			}
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x00004FDC File Offset: 0x000031DC
		internal string a(BuiltInText A_1)
		{
			return this.a[(int)A_1];
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x00004FF4 File Offset: 0x000031F4
		internal string b(BuiltInText A_1)
		{
			return this.b[(int)A_1];
		}

		// Token: 0x060000AA RID: 170 RVA: 0x00005010 File Offset: 0x00003210
		public void Reset(BuiltInText textID)
		{
			if (!Enum.IsDefined(typeof(BuiltInText), textID))
			{
				throw new InvalidEnumArgumentException();
			}
			this.b[(int)textID] = null;
		}

		// Token: 0x060000AB RID: 171 RVA: 0x00005048 File Offset: 0x00003248
		private void a()
		{
			int num = Enum.GetNames(typeof(BuiltInText)).Length;
			this.a = new string[num];
			this.a[0] = global::a.a("ᒬᓕᓒᓌᓔᒉᓑᓎᓛᓎᒉᓝᓘᒉᓊᓍᓍᒉᓏᓒᓕᓝᓎᓛᒉᓌᓛᓒᓝᓎᓛᓒᓊ");
			this.a[1] = global::a.a("ᒫᓎᓐᓒᓗᓜᒉᓠᓒᓝᓑ");
			this.a[2] = global::a.a("ᒫᓎᓝᓠᓎᓎᓗ");
			this.a[3] = global::a.a("ᒬᓘᓗᓝᓊᓒᓗᓜ");
			this.a[4] = global::a.a("ᒮᓗᓍᓜᒉᓠᓒᓝᓑ");
			this.a[5] = global::a.a("ᒮᓚᓞᓊᓕ");
			this.a[6] = global::a.a("ᒰᓛᓎᓊᓝᓎᓛᒉᓝᓑᓊᓗ");
			this.a[7] = global::a.a("ᒰᓛᓎᓊᓝᓎᓛᒉᓝᓑᓊᓗᒉᓘᓛᒉᓎᓚᓞᓊᓕᒉᓝᓘ");
			this.a[8] = global::a.a("ᒪᓗᓢᒉᓘᓏ");
			this.a[9] = global::a.a("ᒲᓜᒉᓎᓖᓙᓝᓢ");
			this.a[10] = global::a.a("ᒲᓜᒉᓗᓞᓕᓕ");
			this.a[11] = global::a.a("ᒵᓎᓜᓜᒉᓝᓑᓊᓗ");
			this.a[12] = global::a.a("ᒵᓎᓜᓜᒉᓝᓑᓊᓗᒉᓘᓛᒉᓎᓚᓞᓊᓕᒉᓝᓘ");
			this.a[13] = global::a.a("ᒷᓘᓝᒉᓋᓎᓝᓠᓎᓎᓗ");
			this.a[14] = global::a.a("ᒷᓘᓝᒉᓌᓘᓗᓝᓊᓒᓗᓜ");
			this.a[15] = global::a.a("ᒷᓘᓝᒉᓎᓚᓞᓊᓕ");
			this.a[16] = global::a.a("ᒷᓘᓗᓎᒉᓘᓏ");
			this.a[17] = global::a.a("ᒷᓘᓝᒉᓒᓜᒉᓎᓖᓙᓝᓢ");
			this.a[18] = global::a.a("ᒷᓘᓝᒉᓒᓜᒉᓗᓞᓕᓕ");
			this.a[19] = global::a.a("ᒪᓗᓍ");
			this.a[20] = global::a.a("ᒪᓗᓍᒉᓗᓘᓝ");
			this.a[21] = global::a.a("ᒸᓛ");
			this.a[22] = global::a.a("ᒸᓛᒉᓗᓘᓝ");
			this.a[23] = global::a.a("ᓁᓘᓛ");
			this.a[24] = global::a.a("ᓁᓘᓛᒉᓗᓘᓝ");
			this.a[25] = global::a.a("ᒪᓍᓍᒉᒬᓛᓒᓝᓎᓛᓒᓊ");
			this.a[26] = global::a.a("ᒻᓎᓖᓘᓟᓎᒉᒬᓛᓒᓝᓎᓛᓒᓊ");
			this.a[27] = global::a.a("ᒬᓑᓘᓘᓜᓎᒉᒯᓒᓎᓕᓍ");
			this.a[28] = global::a.a("ᒷᓘᓝ");
			this.a[29] = global::a.a("ᒽᓛᓞᓎ");
			this.a[30] = global::a.a("ᒯᓊᓕᓜᓎ");
			this.a[31] = global::a.a("ᒼᓑᓘᓠᒉᒯᓒᓎᓕᓍᓜᒉᓝᓘᒉᒬᓘᓖᓙᓊᓛᓎ");
			this.a[32] = global::a.a("ᒷᓎᓐᓊᓝᓎᒉᓝᓑᓒᓜᒉᒬᓛᓒᓝᓎᓛᓒᓊ");
			this.a[33] = global::a.a("ᒪᓜᓜᓎᓛᓝᒉᓝᓑᓒᓜᒉᒬᓛᓒᓝᓎᓛᓒᓊ");
			this.a[34] = global::a.a("ᒪᓍᓍᒉᒬᓛᓒᓝᓎᓛᓒᓊ");
			this.a[35] = global::a.a("ᒻᓎᓖᓘᓟᓎᒉᒬᓛᓒᓝᓎᓛᓒᓊ");
			this.a[36] = global::a.a("ᒽᓘᓍᓊᓢ");
		}

		// Token: 0x060000AC RID: 172 RVA: 0x0000532C File Offset: 0x0000352C
		public void Reset()
		{
			int num = Enum.GetNames(typeof(BuiltInText)).Length;
			this.b = new string[num];
		}

		// Token: 0x060000AD RID: 173 RVA: 0x00005358 File Offset: 0x00003558
		internal bool a()
		{
			for (int i = 0; i < this.b.Length; i++)
			{
				if (this.b[i] != null)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060000AE RID: 174 RVA: 0x00005388 File Offset: 0x00003588
		private string a()
		{
			PropertyValue root = new PropertyValue(global::a.a("ᒵᓘᓌᓊᓕᓒᓣᓊᓋᓕᓎᒭᓊᓝᓊ"), this);
			JanusLayoutWriter janusLayoutWriter = new JanusLayoutWriter(root, false);
			return janusLayoutWriter.ToString();
		}

		// Token: 0x060000AF RID: 175 RVA: 0x000053B4 File Offset: 0x000035B4
		internal string b()
		{
			if (!this.a())
			{
				return global::a.a("");
			}
			return this.a();
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x000053D0 File Offset: 0x000035D0
		internal void a(string A_1)
		{
			if (A_1 == null || A_1.Length == 0)
			{
				this.Reset();
				return;
			}
			JanusLayoutReader janusLayoutReader = JanusLayoutReader.FromString(A_1);
			janusLayoutReader[global::a.a("ᒵᓘᓌᓊᓕᓒᓣᓊᓋᓕᓎᒭᓊᓝᓊ")].DeserializeObject(this);
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x060000B1 RID: 177 RVA: 0x0000540C File Offset: 0x0000360C
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return global::a.a("ᒵᓘᓌᓊᓕᓒᓣᓊᓋᓕᓎᒼᓝᓛᓒᓗᓐᓜ");
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x060000B2 RID: 178 RVA: 0x00005418 File Offset: 0x00003618
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x060000B3 RID: 179 RVA: 0x0000541B File Offset: 0x0000361B
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x00005420 File Offset: 0x00003620
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader reader)
		{
			int num = Enum.GetNames(typeof(BuiltInText)).Length;
			for (int i = 0; i < num; i++)
			{
				BuiltInText builtInText = (BuiltInText)i;
				this.b[i] = (string)JanusLayoutReader.GetPropertyValue(reader, builtInText.ToString(), typeof(string), null);
			}
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x00005478 File Offset: 0x00003678
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			int num = Enum.GetNames(typeof(BuiltInText)).Length;
			for (int i = 0; i < num; i++)
			{
				if (this.b[i] != null)
				{
					BuiltInText builtInText = (BuiltInText)i;
					info.AddValue(builtInText.ToString(), this.b[i]);
				}
			}
		}

		// Token: 0x04000033 RID: 51
		private string[] a;

		// Token: 0x04000034 RID: 52
		internal FilterEditor a;

		// Token: 0x04000035 RID: 53
		private string[] b;
	}
}
