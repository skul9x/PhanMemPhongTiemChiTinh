using System;
using System.ComponentModel;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.GridEX
{
	// Token: 0x02000078 RID: 120
	[Localizable(true)]
	public class GridEXBuiltInTextList : IJanusXmlLayoutsSupport
	{
		// Token: 0x060010DB RID: 4315 RVA: 0x0006CF11 File Offset: 0x0006B111
		internal GridEXBuiltInTextList(GridEX gridOwner)
		{
			this.a = gridOwner;
			this.a();
			this.Reset();
		}

		// Token: 0x1700039F RID: 927
		public string this[GridEXBuiltInText textID]
		{
			get
			{
				if (!Enum.IsDefined(typeof(GridEXBuiltInText), textID))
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
				if (!Enum.IsDefined(typeof(GridEXBuiltInText), textID))
				{
					throw new InvalidEnumArgumentException();
				}
				this.b[(int)textID] = value;
				this.a.bf();
			}
		}

		// Token: 0x060010DE RID: 4318 RVA: 0x0006CFA4 File Offset: 0x0006B1A4
		internal string a(GridEXBuiltInText A_1)
		{
			return this.a[(int)A_1];
		}

		// Token: 0x060010DF RID: 4319 RVA: 0x0006CFBC File Offset: 0x0006B1BC
		internal string b(GridEXBuiltInText A_1)
		{
			return this.b[(int)A_1];
		}

		// Token: 0x060010E0 RID: 4320 RVA: 0x0006CFD8 File Offset: 0x0006B1D8
		public void Reset(GridEXBuiltInText textID)
		{
			if (!Enum.IsDefined(typeof(GridEXBuiltInText), textID))
			{
				throw new InvalidEnumArgumentException();
			}
			this.b[(int)textID] = null;
			this.a.bf();
		}

		// Token: 0x060010E1 RID: 4321 RVA: 0x0006D018 File Offset: 0x0006B218
		private void a()
		{
			this.a = new string[38];
			this.a[0] = global::a.a("ᒭᓛᓊᓐᒉᓊᒉᓌᓘᓕᓞᓖᓗᒉᓑᓎᓊᓍᓎᓛᒉᓑᓎᓛᓎᒉᓝᓘᒉᓐᓛᓘᓞᓙᒉᓋᓢᒉᓝᓑᓊᓝᒉᓌᓘᓕᓞᓖᓗᒗ");
			this.a[1] = global::a.a("ᒷᓘᓗᓎ");
			this.a[2] = global::a.a("ᒽᓘᓍᓊᓢ");
			this.a[3] = global::a.a("ᒻᓎᓌᓘᓛᓍᒣᓥᒸᓏ");
			this.a[4] = global::a.a("ᓂᓘᓞᒉᓌᓊᓗᒐᓝᒉᓐᓘᒉᓝᓘᒉᓝᓑᓎᒉᓜᓙᓎᓌᓒᓏᓒᓎᓍᒉᓛᓎᓌᓘᓛᓍ");
			this.a[5] = string.Empty;
			this.a[21] = global::a.a("ᒫᓎᓢᓘᓗᓍᒉᒷᓎᓡᓝᒉᒶᓘᓗᓝᓑ");
			this.a[9] = global::a.a("ᒮᓊᓛᓕᓒᓎᓛᒉᒽᓑᓒᓜᒉᒶᓘᓗᓝᓑ");
			this.a[6] = global::a.a("ᒷᓘᓗᓎ");
			this.a[8] = global::a.a("ᒵᓊᓜᓝᒉᒶᓘᓗᓝᓑ");
			this.a[12] = global::a.a("ᒵᓊᓜᓝᒉᓀᓎᓎᓔ");
			this.a[19] = global::a.a("ᒵᓊᓝᓎᓛᒉᒽᓑᓒᓜᒉᒶᓘᓗᓝᓑ");
			this.a[20] = global::a.a("ᒷᓎᓡᓝᒉᒶᓘᓗᓝᓑ");
			this.a[16] = global::a.a("ᒷᓎᓡᓝᒉᓀᓎᓎᓔ");
			this.a[7] = global::a.a("ᒸᓕᓍᓎᓛ");
			this.a[10] = global::a.a("ᒽᓑᓛᓎᓎᒉᓀᓎᓎᓔᓜᒉᒪᓐᓘ");
			this.a[18] = global::a.a("ᒽᓑᓛᓎᓎᒉᓀᓎᓎᓔᓜᒉᒪᓠᓊᓢ");
			this.a[14] = global::a.a("ᒽᓘᓍᓊᓢ");
			this.a[15] = global::a.a("ᒽᓘᓖᓘᓛᓛᓘᓠ");
			this.a[11] = global::a.a("ᒽᓠᓘᒉᓀᓎᓎᓔᓜᒉᒪᓐᓘ");
			this.a[17] = global::a.a("ᒽᓠᓘᒉᓀᓎᓎᓔᓜᒉᒪᓠᓊᓢ");
			this.a[13] = global::a.a("ᓂᓎᓜᓝᓎᓛᓍᓊᓢ");
			this.a[22] = global::a.a("ᒸᒴ");
			this.a[23] = global::a.a("ᒬᓊᓗᓌᓎᓕ");
			this.a[24] = string.Empty;
			this.a[34] = global::a.a("ᒫᓎᓐᓒᓗᓜᒉᓀᓒᓝᓑ");
			this.a[25] = global::a.a("ᒮᓚᓞᓊᓕ");
			this.a[27] = global::a.a("ᒰᓛᓎᓊᓝᓎᓛᒉᒽᓑᓊᓗ");
			this.a[28] = global::a.a("ᒰᓛᓎᓊᓝᓎᓛᒉᒽᓑᓊᓗᒉᒸᓛᒉᒮᓚᓞᓊᓕ");
			this.a[29] = global::a.a("ᒵᓎᓜᓜᒉᒽᓑᓊᓗ");
			this.a[26] = global::a.a("ᒷᓘᓝᒉᒮᓚᓞᓊᓕ");
			this.a[31] = global::a.a("ᒬᓘᓗᓝᓊᓒᓗᓜ");
			this.a[33] = global::a.a("ᒮᓗᓍᓜᒉᓀᓒᓝᓑ");
			this.a[35] = global::a.a("ᓤᒮᓖᓙᓝᓢᓦ");
			this.a[30] = global::a.a("ᒵᓎᓜᓜᒉᒽᓑᓊᓗᒉᒸᓛᒉᒮᓚᓞᓊᓕ");
			this.a[29] = global::a.a("ᒵᓎᓜᓜᒉᒽᓑᓊᓗ");
			this.a[32] = global::a.a("ᒭᓘᓎᓜᒉᒷᓘᓝᒉᒬᓘᓗᓝᓊᓒᓗ");
			this.a[36] = global::a.a("ᓤᒷᓘᓝᒉᒮᓖᓙᓝᓢᓦ");
			this.a[37] = global::a.a("ᒬᓕᓎᓊᓛ");
		}

		// Token: 0x060010E2 RID: 4322 RVA: 0x0006D304 File Offset: 0x0006B504
		public void Reset()
		{
			this.b = new string[38];
			this.a.bf();
		}

		// Token: 0x060010E3 RID: 4323 RVA: 0x0006D320 File Offset: 0x0006B520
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

		// Token: 0x060010E4 RID: 4324 RVA: 0x0006D350 File Offset: 0x0006B550
		private string a()
		{
			PropertyValue root = new PropertyValue(global::a.a("ᒵᓘᓌᓊᓕᓒᓣᓊᓋᓕᓎᒭᓊᓝᓊ"), this);
			JanusLayoutWriter janusLayoutWriter = new JanusLayoutWriter(root, false);
			return janusLayoutWriter.ToString();
		}

		// Token: 0x060010E5 RID: 4325 RVA: 0x0006D37C File Offset: 0x0006B57C
		internal string b()
		{
			if (!this.a())
			{
				return global::a.a("");
			}
			return this.a();
		}

		// Token: 0x060010E6 RID: 4326 RVA: 0x0006D398 File Offset: 0x0006B598
		internal void a(string A_1)
		{
			if (A_1 == null || A_1.Length == 0)
			{
				this.Reset();
				return;
			}
			JanusLayoutReader janusLayoutReader = JanusLayoutReader.FromString(A_1);
			janusLayoutReader[global::a.a("ᒵᓘᓌᓊᓕᓒᓣᓊᓋᓕᓎᒭᓊᓝᓊ")].DeserializeObject(this);
			this.a.bf();
		}

		// Token: 0x170003A0 RID: 928
		// (get) Token: 0x060010E7 RID: 4327 RVA: 0x0006D3DF File Offset: 0x0006B5DF
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return global::a.a("ᒵᓘᓌᓊᓕᓒᓣᓊᓋᓕᓎᒼᓝᓛᓒᓗᓐᓜ");
			}
		}

		// Token: 0x170003A1 RID: 929
		// (get) Token: 0x060010E8 RID: 4328 RVA: 0x0006D3EB File Offset: 0x0006B5EB
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170003A2 RID: 930
		// (get) Token: 0x060010E9 RID: 4329 RVA: 0x0006D3EE File Offset: 0x0006B5EE
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060010EA RID: 4330 RVA: 0x0006D3F4 File Offset: 0x0006B5F4
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader reader)
		{
			for (int i = 0; i < 38; i++)
			{
				GridEXBuiltInText gridEXBuiltInText = (GridEXBuiltInText)i;
				this.b[i] = (string)JanusLayoutReader.GetPropertyValue(reader, gridEXBuiltInText.ToString(), typeof(string), null);
			}
		}

		// Token: 0x060010EB RID: 4331 RVA: 0x0006D43C File Offset: 0x0006B63C
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			for (int i = 0; i < 38; i++)
			{
				if (this.b[i] != null)
				{
					GridEXBuiltInText gridEXBuiltInText = (GridEXBuiltInText)i;
					info.AddValue(gridEXBuiltInText.ToString(), this.b[i]);
				}
			}
		}

		// Token: 0x040005D8 RID: 1496
		private const int _Deleted;

		// Token: 0x040005D9 RID: 1497
		private string[] a;

		// Token: 0x040005DA RID: 1498
		private GridEX a;

		// Token: 0x040005DB RID: 1499
		private string[] b;
	}
}
