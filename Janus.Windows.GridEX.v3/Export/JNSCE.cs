using System;
using System.Collections;
using System.Collections.Generic;
using System.Xml;

namespace Janus.Windows.GridEX.Export
{
	// Token: 0x0200017B RID: 379
	internal class JNSCE
	{
		// Token: 0x06001A8D RID: 6797 RVA: 0x0009CFA8 File Offset: 0x0009B1A8
		internal JNSCE()
		{
			this.a = new List<JNSBK>();
			this.a = new JNSS();
			this.a = new List<JNSBL>();
			this.a = global::a.a("ᓜᓜ");
			this.b = global::a.a("ᓞᓛᓗᒣᓜᓌᓑᓎᓖᓊᓜᒖᓖᓒᓌᓛᓘᓜᓘᓏᓝᒖᓌᓘᓖᒣᓘᓏᓏᓒᓌᓎᒣᓜᓙᓛᓎᓊᓍᓜᓑᓎᓎᓝ");
		}

		// Token: 0x06001A8E RID: 6798 RVA: 0x0009CFFC File Offset: 0x0009B1FC
		internal List<JNSBK> a()
		{
			return this.a;
		}

		// Token: 0x06001A8F RID: 6799 RVA: 0x0009D004 File Offset: 0x0009B204
		internal JNSS a()
		{
			return this.a;
		}

		// Token: 0x06001A90 RID: 6800 RVA: 0x0009D00C File Offset: 0x0009B20C
		internal List<JNSBL> a()
		{
			return this.a;
		}

		// Token: 0x06001A91 RID: 6801 RVA: 0x0009D014 File Offset: 0x0009B214
		internal void a(XmlTextWriter A_1, GridEXExporter A_2)
		{
			foreach (JNSBK jnsbk in this.a)
			{
				jnsbk.a(this.a, A_2.IncludeFormatStyle);
			}
			Hashtable hashtable = new Hashtable();
			foreach (object obj in this.a.a())
			{
				JNSBJ jnsbj = (JNSBJ)obj;
				if (jnsbj.a())
				{
					string text = jnsbj.a(jnsbj.a());
					if (text.Length > 0 && !hashtable.Contains(text))
					{
						hashtable.Add(text, text);
					}
					text = jnsbj.a(jnsbj.b());
					if (text.Length > 0 && !hashtable.Contains(text))
					{
						hashtable.Add(text, text);
					}
				}
			}
			A_1.Indentation = 1;
			A_1.Formatting = Formatting.Indented;
			A_1.Namespaces = true;
			A_1.WriteStartDocument();
			if (A_2.IncludeExcelProcessingInstruction)
			{
				string text2 = global::a.a("ᓙᓛᓘᓐᓒᓍᒦᒐᒮᓡᓌᓎᓕᒗᒼᓑᓎᓎᓝᒐ");
				A_1.WriteProcessingInstruction(global::a.a("ᓖᓜᓘᒖᓊᓙᓙᓕᓒᓌᓊᓝᓒᓘᓗ"), text2);
			}
			A_1.WriteStartElement(global::a.a(""), global::a.a("ᓀᓘᓛᓔᓋᓘᓘᓔ"), this.b);
			A_1.WriteAttributeString(global::a.a("ᓡᓖᓕᓗᓜ"), this.a, null, this.b);
			if (hashtable.Count > 0)
			{
				A_1.WriteStartElement(global::a.a("ᒸᓏᓏᓒᓌᓎᒭᓘᓌᓞᓖᓎᓗᓝᒼᓎᓝᓝᓒᓗᓐᓜ"), global::a.a("ᓞᓛᓗᒣᓜᓌᓑᓎᓖᓊᓜᒖᓖᓒᓌᓛᓘᓜᓘᓏᓝᒖᓌᓘᓖᒣᓘᓏᓏᓒᓌᓎᒣᓘᓏᓏᓒᓌᓎ"));
				A_1.WriteStartElement(global::a.a("ᒬᓘᓕᓘᓛᓜ"));
				int count = hashtable.Count;
				int num = 0;
				foreach (object obj2 in hashtable.Values)
				{
					string value = (string)obj2;
					num++;
					if (num > 40)
					{
						break;
					}
					A_1.WriteStartElement(global::a.a("ᒬᓘᓕᓘᓛ"));
					A_1.WriteElementString(global::a.a("ᒲᓗᓍᓎᓡ"), string.Concat(num));
					A_1.WriteElementString(global::a.a("ᒻᒰᒫ"), value);
					A_1.WriteEndElement();
				}
				A_1.WriteEndElement();
				A_1.WriteEndElement();
			}
			this.a(A_1, A_2.SheetName);
			A_1.WriteEndElement();
			A_1.WriteEndDocument();
			A_1.Flush();
		}

		// Token: 0x06001A92 RID: 6802 RVA: 0x0009D2A0 File Offset: 0x0009B4A0
		private void a(XmlTextWriter A_1, string A_2)
		{
			this.a(A_1);
			A_1.WriteStartElement(this.a, global::a.a("ᓀᓘᓛᓔᓜᓑᓎᓎᓝ"), this.b);
			A_1.WriteStartAttribute(this.a, global::a.a("ᒷᓊᓖᓎ"), this.b);
			A_1.WriteString(A_2);
			A_1.WriteEndAttribute();
			this.b(A_1);
			A_1.WriteEndElement();
		}

		// Token: 0x06001A93 RID: 6803 RVA: 0x0009D308 File Offset: 0x0009B508
		private void a(XmlTextWriter A_1)
		{
			if (this.a.a().Count > 0)
			{
				A_1.WriteStartElement(global::a.a("ᒼᓝᓢᓕᓎᓜ"));
				foreach (object obj in this.a.a())
				{
					JNSBJ jnsbj = (JNSBJ)obj;
					jnsbj.a(A_1, this.a, this.b);
				}
				A_1.WriteEndElement();
			}
		}

		// Token: 0x06001A94 RID: 6804 RVA: 0x0009D39C File Offset: 0x0009B59C
		private void b(XmlTextWriter A_1)
		{
			if (this.a.Count > 0)
			{
				A_1.WriteStartElement(global::a.a("ᒽᓊᓋᓕᓎ"));
				foreach (JNSBL jnsbl in this.a)
				{
					jnsbl.a(A_1, this.a, this.b);
				}
				foreach (JNSBK jnsbk in this.a)
				{
					jnsbk.a(A_1, this.a, this.b);
				}
				A_1.WriteEndElement();
			}
		}

		// Token: 0x04000AEF RID: 2799
		private List<JNSBK> a;

		// Token: 0x04000AF0 RID: 2800
		private List<JNSBL> a;

		// Token: 0x04000AF1 RID: 2801
		private JNSS a;

		// Token: 0x04000AF2 RID: 2802
		private string a;

		// Token: 0x04000AF3 RID: 2803
		private string b;
	}
}
