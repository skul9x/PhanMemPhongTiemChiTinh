using System;
using System.ComponentModel;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.Ribbon
{
	// Token: 0x02000091 RID: 145
	[Localizable(true)]
	public class BuiltInTextList : IJanusXmlLayoutsSupport
	{
		// Token: 0x06000CBB RID: 3259 RVA: 0x00053C02 File Offset: 0x00051E02
		internal BuiltInTextList(Ribbon ribbon)
		{
			this.a = ribbon;
			this.a();
			this.Reset();
		}

		// Token: 0x17000245 RID: 581
		public string this[RibbonBuiltInText textID]
		{
			get
			{
				if (!Enum.IsDefined(typeof(RibbonBuiltInText), textID))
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
				if (!Enum.IsDefined(typeof(RibbonBuiltInText), textID))
				{
					throw new InvalidEnumArgumentException();
				}
				this.b[(int)textID] = value;
				this.a.G();
			}
		}

		// Token: 0x06000CBE RID: 3262 RVA: 0x00053C98 File Offset: 0x00051E98
		internal string a(RibbonBuiltInText A_1)
		{
			return this.a[(int)A_1];
		}

		// Token: 0x06000CBF RID: 3263 RVA: 0x00053CB0 File Offset: 0x00051EB0
		internal string b(RibbonBuiltInText A_1)
		{
			return this.b[(int)A_1];
		}

		// Token: 0x06000CC0 RID: 3264 RVA: 0x00053CCC File Offset: 0x00051ECC
		public void Reset(RibbonBuiltInText textID)
		{
			if (!Enum.IsDefined(typeof(RibbonBuiltInText), textID))
			{
				throw new InvalidEnumArgumentException();
			}
			this.b[(int)textID] = null;
		}

		// Token: 0x06000CC1 RID: 3265 RVA: 0x00053D04 File Offset: 0x00051F04
		private void a()
		{
			int num = Enum.GetNames(typeof(RibbonBuiltInText)).Length;
			this.a = new string[num];
			this.a[0] = global::a.a("ᒶᓒᓗᓒᓖᓒᓣᓎ");
			this.a[1] = global::a.a("ᒶᓊᓡᓒᓖᓒᓣᓎ");
			this.a[2] = global::a.a("ᒬᓕᓘᓜᓎ");
			this.a[3] = global::a.a("ᒻᓎᓜᓝᓘᓛᓎ");
			this.a[4] = global::a.a("ᒬᓞᓜᓝᓘᓖᓒᓣᓎᒉᒺᓞᓒᓌᓔᒉᒪᓌᓌᓎᓜᓜᒉᒽᓘᓘᓕᓋᓊᓛ");
			this.a[5] = global::a.a("ᒏᒻᓎᓖᓘᓟᓎᒉᓏᓛᓘᓖᒉᒺᓞᓒᓌᓔᒉᒪᓌᓌᓎᓜᓜᒉᒽᓘᓘᓕᓋᓊᓛᒗᒗᒗ");
			this.a[6] = global::a.a("ᒏᒪᓍᓍᒉᓝᓘᒉᒺᓞᓒᓌᓔᒉᒪᓌᓌᓎᓜᓜᒉᒽᓘᓘᓕᓋᓊᓛ");
			this.a[7] = global::a.a("ᒏᒼᓑᓘᓠᒉᒫᓎᓕᓘᓠᒉᓝᓑᓎᒉᒻᓒᓋᓋᓘᓗ");
			this.a[8] = global::a.a("ᒏᒼᓑᓘᓠᒉᒪᓋᓘᓟᓎᒉᓝᓑᓎᒉᒻᓒᓋᓋᓘᓗ");
			this.a[9] = global::a.a("ᒶᓒᒏᓗᓒᓖᓒᓣᓎᒉᓝᓑᓎᒉᒻᓒᓋᓋᓘᓗ");
			this.a[10] = global::a.a("");
		}

		// Token: 0x06000CC2 RID: 3266 RVA: 0x00053DF8 File Offset: 0x00051FF8
		public void Reset()
		{
			int num = Enum.GetNames(typeof(RibbonBuiltInText)).Length;
			this.b = new string[num];
		}

		// Token: 0x06000CC3 RID: 3267 RVA: 0x00053E24 File Offset: 0x00052024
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

		// Token: 0x06000CC4 RID: 3268 RVA: 0x00053E54 File Offset: 0x00052054
		private string a()
		{
			PropertyValue root = new PropertyValue(global::a.a("ᒵᓘᓌᓊᓕᓒᓣᓊᓋᓕᓎᒭᓊᓝᓊ"), this);
			JanusLayoutWriter janusLayoutWriter = new JanusLayoutWriter(root, false);
			return janusLayoutWriter.ToString();
		}

		// Token: 0x06000CC5 RID: 3269 RVA: 0x00053E80 File Offset: 0x00052080
		internal string b()
		{
			if (!this.a())
			{
				return global::a.a("");
			}
			return this.a();
		}

		// Token: 0x06000CC6 RID: 3270 RVA: 0x00053E9C File Offset: 0x0005209C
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

		// Token: 0x17000246 RID: 582
		// (get) Token: 0x06000CC7 RID: 3271 RVA: 0x00053ED8 File Offset: 0x000520D8
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return global::a.a("ᒵᓘᓌᓊᓕᓒᓣᓊᓋᓕᓎᒼᓝᓛᓒᓗᓐᓜ");
			}
		}

		// Token: 0x17000247 RID: 583
		// (get) Token: 0x06000CC8 RID: 3272 RVA: 0x00053EE4 File Offset: 0x000520E4
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000248 RID: 584
		// (get) Token: 0x06000CC9 RID: 3273 RVA: 0x00053EE7 File Offset: 0x000520E7
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06000CCA RID: 3274 RVA: 0x00053EEC File Offset: 0x000520EC
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader reader)
		{
			int num = Enum.GetNames(typeof(RibbonBuiltInText)).Length;
			for (int i = 0; i < num; i++)
			{
				RibbonBuiltInText ribbonBuiltInText = (RibbonBuiltInText)i;
				this.b[i] = (string)JanusLayoutReader.GetPropertyValue(reader, ribbonBuiltInText.ToString(), typeof(string), null);
			}
		}

		// Token: 0x06000CCB RID: 3275 RVA: 0x00053F44 File Offset: 0x00052144
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			int num = Enum.GetNames(typeof(RibbonBuiltInText)).Length;
			for (int i = 0; i < num; i++)
			{
				if (this.b[i] != null)
				{
					RibbonBuiltInText ribbonBuiltInText = (RibbonBuiltInText)i;
					info.AddValue(ribbonBuiltInText.ToString(), this.b[i]);
				}
			}
		}

		// Token: 0x04000689 RID: 1673
		private string[] a;

		// Token: 0x0400068A RID: 1674
		internal Ribbon a;

		// Token: 0x0400068B RID: 1675
		private string[] b;
	}
}
