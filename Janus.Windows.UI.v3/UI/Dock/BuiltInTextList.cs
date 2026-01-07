using System;
using System.ComponentModel;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.UI.Dock
{
	// Token: 0x02000050 RID: 80
	[Localizable(true)]
	public class BuiltInTextList : IJanusXmlLayoutsSupport
	{
		// Token: 0x06000EB0 RID: 3760 RVA: 0x00053974 File Offset: 0x00051B74
		internal BuiltInTextList(UIPanelManager manager)
		{
			this.a = manager;
			this.a();
			this.Reset();
		}

		// Token: 0x17000284 RID: 644
		public string this[PanelsBuiltInText textID]
		{
			get
			{
				if (!Enum.IsDefined(typeof(PanelsBuiltInText), textID))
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
				if (!Enum.IsDefined(typeof(PanelsBuiltInText), textID))
				{
					throw new InvalidEnumArgumentException();
				}
				this.b[(int)textID] = value;
			}
		}

		// Token: 0x06000EB3 RID: 3763 RVA: 0x000539FC File Offset: 0x00051BFC
		internal string a(PanelsBuiltInText A_1)
		{
			return this.a[(int)A_1];
		}

		// Token: 0x06000EB4 RID: 3764 RVA: 0x00053A14 File Offset: 0x00051C14
		internal string b(PanelsBuiltInText A_1)
		{
			return this.b[(int)A_1];
		}

		// Token: 0x06000EB5 RID: 3765 RVA: 0x00053A30 File Offset: 0x00051C30
		public void Reset(PanelsBuiltInText textID)
		{
			if (!Enum.IsDefined(typeof(PanelsBuiltInText), textID))
			{
				throw new InvalidEnumArgumentException();
			}
			this.b[(int)textID] = null;
		}

		// Token: 0x06000EB6 RID: 3766 RVA: 0x00053A68 File Offset: 0x00051C68
		private void a()
		{
			this.a = new string[10];
			this.a[8] = global::a.a("ᒪᓍᓍᒉᓘᓛᒉᒻᓎᓖᓘᓟᓎᒉᒫᓞᓝᓝᓘᓗᓜ");
			this.a[1] = global::a.a("ᒪᓞᓝᓘᒉᒱᓒᓍᓎ");
			this.a[3] = global::a.a("ᒬᓕᓘᓜᓎ");
			this.a[0] = global::a.a("ᒬᓕᓘᓜᓎ");
			this.a[4] = global::a.a("ᒼᓌᓛᓘᓕᓕᒉᒵᓎᓏᓝ");
			this.a[5] = global::a.a("ᒼᓌᓛᓘᓕᓕᒉᒻᓒᓐᓑᓝ");
			this.a[6] = global::a.a("ᒼᓑᓘᓠᒉᒶᓘᓛᓎᒉᒫᓞᓝᓝᓘᓗᓜ");
			this.a[7] = global::a.a("ᒼᓑᓘᓠᒉᒯᓎᓠᓎᓛᒉᒫᓞᓝᓝᓘᓗᓜ");
			this.a[2] = global::a.a("ᒸᓝᓑᓎᓛᒉᒽᓊᓜᓔᒉᒹᓊᓗᓎᓜ");
			this.a[9] = global::a.a("ᒪᓌᓝᓒᓟᓎᒉᒯᓒᓕᓎᓜ");
		}

		// Token: 0x06000EB7 RID: 3767 RVA: 0x00053B37 File Offset: 0x00051D37
		public void Reset()
		{
			this.b = new string[10];
		}

		// Token: 0x06000EB8 RID: 3768 RVA: 0x00053B48 File Offset: 0x00051D48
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

		// Token: 0x06000EB9 RID: 3769 RVA: 0x00053B78 File Offset: 0x00051D78
		private string a()
		{
			PropertyValue root = new PropertyValue(global::a.a("ᒵᓘᓌᓊᓕᓒᓣᓊᓋᓕᓎᒭᓊᓝᓊ"), this);
			JanusLayoutWriter janusLayoutWriter = new JanusLayoutWriter(root, false);
			return janusLayoutWriter.ToString();
		}

		// Token: 0x06000EBA RID: 3770 RVA: 0x00053BA4 File Offset: 0x00051DA4
		internal string b()
		{
			if (!this.a())
			{
				return global::a.a("");
			}
			return this.a();
		}

		// Token: 0x06000EBB RID: 3771 RVA: 0x00053BC0 File Offset: 0x00051DC0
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

		// Token: 0x17000285 RID: 645
		// (get) Token: 0x06000EBC RID: 3772 RVA: 0x00053BFC File Offset: 0x00051DFC
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return global::a.a("ᒵᓘᓌᓊᓕᓒᓣᓊᓋᓕᓎᒼᓝᓛᓒᓗᓐᓜ");
			}
		}

		// Token: 0x17000286 RID: 646
		// (get) Token: 0x06000EBD RID: 3773 RVA: 0x00053C08 File Offset: 0x00051E08
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000287 RID: 647
		// (get) Token: 0x06000EBE RID: 3774 RVA: 0x00053C0B File Offset: 0x00051E0B
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06000EBF RID: 3775 RVA: 0x00053C10 File Offset: 0x00051E10
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader reader)
		{
			for (int i = 0; i < 10; i++)
			{
				PanelsBuiltInText panelsBuiltInText = (PanelsBuiltInText)i;
				this.b[i] = (string)JanusLayoutReader.GetPropertyValue(reader, panelsBuiltInText.ToString(), typeof(string), null);
			}
		}

		// Token: 0x06000EC0 RID: 3776 RVA: 0x00053C58 File Offset: 0x00051E58
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			for (int i = 0; i < 10; i++)
			{
				if (this.b[i] != null)
				{
					PanelsBuiltInText panelsBuiltInText = (PanelsBuiltInText)i;
					info.AddValue(panelsBuiltInText.ToString(), this.b[i]);
				}
			}
		}

		// Token: 0x0400053D RID: 1341
		private const int _Deleted;

		// Token: 0x0400053E RID: 1342
		private string[] a;

		// Token: 0x0400053F RID: 1343
		private UIPanelManager a;

		// Token: 0x04000540 RID: 1344
		private string[] b;
	}
}
