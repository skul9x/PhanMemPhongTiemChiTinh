using System;
using System.Globalization;
using System.Xml;

namespace Janus.Windows.GridEX.Export
{
	// Token: 0x020000FA RID: 250
	internal class JNSBL
	{
		// Token: 0x0600176D RID: 5997 RVA: 0x0008F693 File Offset: 0x0008D893
		internal JNSBL(float width)
		{
			if (width > 1000f)
			{
				width = 1000f;
			}
			this.a = width;
		}

		// Token: 0x0600176E RID: 5998 RVA: 0x0008F6B4 File Offset: 0x0008D8B4
		internal void a(XmlTextWriter A_1, string A_2, string A_3)
		{
			A_1.WriteStartElement(global::a.a("ᒬᓘᓕᓞᓖᓗ"));
			A_1.WriteAttributeString(A_2, global::a.a("ᒪᓞᓝᓘᒯᓒᓝ"), A_3, global::a.a("ᒙ"));
			A_1.WriteAttributeString(A_2, global::a.a("ᓀᓒᓍᓝᓑ"), A_3, this.a.ToString(global::a.a(""), CultureInfo.InvariantCulture));
			A_1.WriteEndElement();
		}

		// Token: 0x040008DC RID: 2268
		private float a;
	}
}
