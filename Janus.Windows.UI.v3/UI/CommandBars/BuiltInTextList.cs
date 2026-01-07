using System;
using System.ComponentModel;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.UI.CommandBars
{
	// Token: 0x02000037 RID: 55
	[Localizable(true)]
	public class BuiltInTextList : IJanusXmlLayoutsSupport
	{
		// Token: 0x06000C66 RID: 3174 RVA: 0x00044553 File Offset: 0x00042753
		internal BuiltInTextList(UICommandManager manager)
		{
			this.a = manager;
			this.a();
			this.Reset();
		}

		// Token: 0x17000222 RID: 546
		public string this[CommandsBuiltInText textID]
		{
			get
			{
				if (!Enum.IsDefined(typeof(CommandsBuiltInText), textID))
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
				if (!Enum.IsDefined(typeof(CommandsBuiltInText), textID))
				{
					throw new InvalidEnumArgumentException();
				}
				this.b[(int)textID] = value;
				this.a.r();
			}
		}

		// Token: 0x06000C69 RID: 3177 RVA: 0x000445E8 File Offset: 0x000427E8
		internal string a(CommandsBuiltInText A_1)
		{
			return this.a[(int)A_1];
		}

		// Token: 0x06000C6A RID: 3178 RVA: 0x00044600 File Offset: 0x00042800
		internal string b(CommandsBuiltInText A_1)
		{
			return this.b[(int)A_1];
		}

		// Token: 0x06000C6B RID: 3179 RVA: 0x0004461C File Offset: 0x0004281C
		public void Reset(CommandsBuiltInText textID)
		{
			if (!Enum.IsDefined(typeof(CommandsBuiltInText), textID))
			{
				throw new InvalidEnumArgumentException();
			}
			this.b[(int)textID] = null;
		}

		// Token: 0x06000C6C RID: 3180 RVA: 0x00044654 File Offset: 0x00042854
		private void a()
		{
			int num = Enum.GetNames(typeof(CommandsBuiltInText)).Length;
			this.a = new string[num];
			this.a[0] = global::a.a("ᒶᓒᓗᓒᓖᓒᓣᓎ");
			this.a[1] = global::a.a("ᒶᓊᓡᓒᓖᓒᓣᓎ");
			this.a[2] = global::a.a("ᒬᓕᓘᓜᓎ");
			this.a[3] = global::a.a("ᒻᓎᓜᓝᓘᓛᓎ");
			this.a[4] = global::a.a("ᒼᓒᓣᓎ");
			this.a[5] = global::a.a("ᒶᓘᓟᓎ");
			this.a[6] = global::a.a("ᒷᓎᓡᓝ");
			this.a[7] = global::a.a("ᒽᓘᓘᓕᓋᓊᓛᒉᒸᓙᓝᓒᓘᓗᓜ");
			this.a[8] = global::a.a("ᒏᒻᓎᓜᓎᓝ");
			this.a[9] = global::a.a("ᒏᒭᓎᓕᓎᓝᓎ");
			this.a[10] = global::a.a("ᒏᒷᓊᓖᓎ");
			this.a[11] = global::a.a("ᒭᓎᓏᓊᒏᓞᓕᓝᒉᒼᓝᓢᓕᓎ");
			this.a[12] = global::a.a("ᒏᒽᓎᓡᓝᒉᒸᓗᓕᓢ");
			this.a[13] = global::a.a("ᒲᓖᓊᓐᓎᒉᒏᓊᓗᓍᒉᒽᓎᓡᓝ");
			this.a[14] = global::a.a("ᒫᓎᓐᓒᓗᒉᓊᒉᒏᒰᓛᓘᓞᓙ");
			this.a[15] = global::a.a("ᒏᒬᓞᓜᓝᓘᓖᓒᓣᓎᒗᒗᒗ");
			this.a[16] = global::a.a("ᒷᓘᒉᒱᓎᓕᓙᒉᓝᓘᓙᓒᓌᒉᓒᓜᒉᓊᓜᓜᓘᓌᓒᓊᓝᓎᓍᒉᓠᓒᓝᓑᒉᓝᓑᓒᓜᒉᓒᓝᓎᓖᒗ");
			this.a[17] = global::a.a("ᒪᓛᓎᒉᓢᓘᓞᒉᓜᓞᓛᓎᒉᓢᓘᓞᒉᓠᓊᓗᓝᒉᓝᓘᒉᓛᓎᓜᓎᓝᒉᓝᓑᓎᒉᓌᓑᓊᓗᓐᓎᓜᒉᓖᓊᓍᓎᒉᓝᓘᒉᓝᓑᓎᒉᒐᓤᒙᓦᒐᒉᓝᓘᓘᓕᓋᓊᓛᒨ");
			this.a[18] = global::a.a("ᒪᒉᓝᓘᓘᓕᓋᓊᓛᒉᓗᓊᓖᓎᓍᒉᒐᓤᒙᓦᒐᒉᓊᓕᓛᓎᓊᓍᓢᒉᓎᓡᓒᓜᓝᒗᒉᒽᓢᓙᓎᒉᓊᓗᓘᓝᓑᓎᓛᒉᓗᓊᓖᓎᒗ");
			this.a[19] = global::a.a("ᒽᓑᓎᒉᓝᓘᓘᓕᓋᓊᓛᒉᓗᓊᓖᓎᒉᓌᓊᓗᓗᓘᓝᒉᓋᓎᒉᓋᓕᓊᓗᓔᒗᒉᒽᓢᓙᓎᒉᓊᒉᓗᓊᓖᓎ");
			this.a[20] = global::a.a("ᒽᓑᓒᓜᒉᓠᓒᓕᓕᒉᓍᓎᓕᓎᓝᓎᒉᓝᓑᓎᒉᓛᓎᓌᓘᓛᓍᒉᓘᓏᒉᓌᓘᓖᓖᓊᓗᓍᓜᒉᓢᓘᓞᒐᓟᓎᒉᓞᓜᓎᓍᒉᓒᓗᒉᓝᓑᓒᓜᒉᓊᓙᓙᓕᓒᓌᓊᓝᓒᓘᓗᒉᓊᓗᓍᒉᓛᓎᓜᓝᓘᓛᓎᒉᓝᓑᓎᒉᓍᓎᓏᓊᓞᓕᓝᒉᓜᓎᓝᒉᓘᓏᒉᓟᓒᓜᓒᓋᓕᓎᒉᓌᓘᓖᓖᓊᓗᓍᓜᒉᓝᓘᒉᓝᓑᓎᒉᓖᓎᓗᓞᓜᒉᓊᓗᓍᒉᓝᓘᓘᓕᓋᓊᓛᓜᒗᑳᒲᓝᒉᓠᓒᓕᓕᒉᓗᓘᓝᒉᓞᓗᓍᓘᒉᓊᓗᓢᒉᓎᓡᓙᓕᓒᓌᓒᓝᒉᓌᓞᓜᓝᓘᓖᓒᓣᓊᓝᓒᓘᓗᓜᒗᒉᒪᓛᓎᒉᓢᓘᓞᒉᓜᓞᓛᓎᒉᓢᓘᓞᒉᓠᓊᓗᓝᒉᓝᓘᒉᓍᓘᒉᓝᓑᓒᓜᒨ");
			this.a[21] = global::a.a("ᒮᓡᓙᓊᓗᓍ");
			this.a[22] = global::a.a("ᒏᒪᓍᓍᒉᓘᓛᒉᒻᓎᓖᓘᓟᓎᒉᒫᓞᓝᓝᓘᓗᓜ");
			this.a[23] = global::a.a("ᒬᓞᒏᓝ");
			this.a[24] = global::a.a("ᒏᒬᓘᓙᓢ");
			this.a[25] = global::a.a("ᒏᒹᓊᓜᓝᓎ");
			this.a[26] = global::a.a("ᒏᒾᓗᓍᓘ");
			this.a[27] = global::a.a("ᒼᓎᓕᓎᓌᓝᒉᒪᒏᓕᓕ");
		}

		// Token: 0x06000C6D RID: 3181 RVA: 0x0004488C File Offset: 0x00042A8C
		public void Reset()
		{
			int num = Enum.GetNames(typeof(CommandsBuiltInText)).Length;
			this.b = new string[num];
		}

		// Token: 0x06000C6E RID: 3182 RVA: 0x000448B8 File Offset: 0x00042AB8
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

		// Token: 0x06000C6F RID: 3183 RVA: 0x000448E8 File Offset: 0x00042AE8
		private string a()
		{
			PropertyValue root = new PropertyValue(global::a.a("ᒵᓘᓌᓊᓕᓒᓣᓊᓋᓕᓎᒭᓊᓝᓊ"), this);
			JanusLayoutWriter janusLayoutWriter = new JanusLayoutWriter(root, false);
			return janusLayoutWriter.ToString();
		}

		// Token: 0x06000C70 RID: 3184 RVA: 0x00044914 File Offset: 0x00042B14
		internal string b()
		{
			if (!this.a())
			{
				return global::a.a("");
			}
			return this.a();
		}

		// Token: 0x06000C71 RID: 3185 RVA: 0x00044930 File Offset: 0x00042B30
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

		// Token: 0x17000223 RID: 547
		// (get) Token: 0x06000C72 RID: 3186 RVA: 0x0004496C File Offset: 0x00042B6C
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return global::a.a("ᒵᓘᓌᓊᓕᓒᓣᓊᓋᓕᓎᒼᓝᓛᓒᓗᓐᓜ");
			}
		}

		// Token: 0x17000224 RID: 548
		// (get) Token: 0x06000C73 RID: 3187 RVA: 0x00044978 File Offset: 0x00042B78
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000225 RID: 549
		// (get) Token: 0x06000C74 RID: 3188 RVA: 0x0004497B File Offset: 0x00042B7B
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06000C75 RID: 3189 RVA: 0x00044980 File Offset: 0x00042B80
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader reader)
		{
			int num = Enum.GetNames(typeof(CommandsBuiltInText)).Length;
			for (int i = 0; i < num; i++)
			{
				CommandsBuiltInText commandsBuiltInText = (CommandsBuiltInText)i;
				this.b[i] = (string)JanusLayoutReader.GetPropertyValue(reader, commandsBuiltInText.ToString(), typeof(string), null);
			}
		}

		// Token: 0x06000C76 RID: 3190 RVA: 0x000449D8 File Offset: 0x00042BD8
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			int num = Enum.GetNames(typeof(CommandsBuiltInText)).Length;
			for (int i = 0; i < num; i++)
			{
				if (this.b[i] != null)
				{
					CommandsBuiltInText commandsBuiltInText = (CommandsBuiltInText)i;
					info.AddValue(commandsBuiltInText.ToString(), this.b[i]);
				}
			}
		}

		// Token: 0x0400036F RID: 879
		private string[] a;

		// Token: 0x04000370 RID: 880
		internal UICommandManager a;

		// Token: 0x04000371 RID: 881
		private string[] b;
	}
}
