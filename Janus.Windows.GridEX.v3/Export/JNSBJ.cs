using System;
using System.Drawing;
using System.Globalization;
using System.Xml;

namespace Janus.Windows.GridEX.Export
{
	// Token: 0x020000B0 RID: 176
	internal class JNSBJ
	{
		// Token: 0x0600138C RID: 5004 RVA: 0x0007B714 File Offset: 0x00079914
		internal JNSBJ() : this(null)
		{
		}

		// Token: 0x0600138D RID: 5005 RVA: 0x0007B71D File Offset: 0x0007991D
		internal JNSBJ(string name)
		{
			this.c = name;
			this.a = Color.Empty;
			this.b = Color.Empty;
			this.a(null);
		}

		// Token: 0x0600138E RID: 5006 RVA: 0x0007B749 File Offset: 0x00079949
		internal bool a()
		{
			return this.a;
		}

		// Token: 0x0600138F RID: 5007 RVA: 0x0007B751 File Offset: 0x00079951
		internal void a(bool A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06001390 RID: 5008 RVA: 0x0007B75C File Offset: 0x0007995C
		internal void a(Font A_1)
		{
			if (A_1 == null)
			{
				this.a = InheritableBoolean.Default;
				this.b = InheritableBoolean.Default;
				this.d = InheritableBoolean.Default;
				this.c = InheritableBoolean.Default;
				this.a = 0m;
				this.a = null;
				return;
			}
			this.a = A_1.Name;
			this.a = (decimal)A_1.SizeInPoints;
			if (A_1.Bold)
			{
				this.a = InheritableBoolean.True;
			}
			else
			{
				this.a = InheritableBoolean.Default;
			}
			if (A_1.Italic)
			{
				this.b = InheritableBoolean.True;
			}
			else
			{
				this.b = InheritableBoolean.Default;
			}
			if (A_1.Underline)
			{
				this.c = InheritableBoolean.True;
			}
			else
			{
				this.c = InheritableBoolean.Default;
			}
			if (A_1.Strikeout)
			{
				this.d = InheritableBoolean.True;
				return;
			}
			this.d = InheritableBoolean.Default;
		}

		// Token: 0x06001391 RID: 5009 RVA: 0x0007B819 File Offset: 0x00079A19
		public string a()
		{
			return this.b;
		}

		// Token: 0x06001392 RID: 5010 RVA: 0x0007B821 File Offset: 0x00079A21
		public void a(string A_1)
		{
			this.b = A_1;
		}

		// Token: 0x06001393 RID: 5011 RVA: 0x0007B82A File Offset: 0x00079A2A
		public string b()
		{
			return this.c;
		}

		// Token: 0x06001394 RID: 5012 RVA: 0x0007B832 File Offset: 0x00079A32
		public void b(string A_1)
		{
			this.c = A_1;
		}

		// Token: 0x06001395 RID: 5013 RVA: 0x0007B83B File Offset: 0x00079A3B
		public Color a()
		{
			return this.a;
		}

		// Token: 0x06001396 RID: 5014 RVA: 0x0007B843 File Offset: 0x00079A43
		public void a(Color A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06001397 RID: 5015 RVA: 0x0007B84C File Offset: 0x00079A4C
		public Color b()
		{
			return this.b;
		}

		// Token: 0x06001398 RID: 5016 RVA: 0x0007B854 File Offset: 0x00079A54
		public void b(Color A_1)
		{
			this.b = A_1;
		}

		// Token: 0x06001399 RID: 5017 RVA: 0x0007B860 File Offset: 0x00079A60
		public bool a(JNSBJ A_1)
		{
			if (this.b != A_1.b)
			{
				return false;
			}
			if (this.a || A_1.a)
			{
				if (this.a != A_1.a)
				{
					return false;
				}
				if (this.b != A_1.b)
				{
					return false;
				}
				if (this.a != A_1.a)
				{
					return false;
				}
				if (this.b != A_1.b)
				{
					return false;
				}
				if (this.a != A_1.a)
				{
					return false;
				}
				if (this.a != A_1.a)
				{
					return false;
				}
				if (this.d != A_1.d)
				{
					return false;
				}
				if (this.c != A_1.c)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x0600139A RID: 5018 RVA: 0x0007B92C File Offset: 0x00079B2C
		internal bool b()
		{
			if (this.b != null && this.b.Length > 0)
			{
				return false;
			}
			if (this.a)
			{
				if (!this.a.IsEmpty)
				{
					return false;
				}
				if (!this.b.IsEmpty)
				{
					return false;
				}
				if (this.a != InheritableBoolean.Default)
				{
					return false;
				}
				if (this.b != InheritableBoolean.Default)
				{
					return false;
				}
				if (this.a != null && this.a.Length > 0)
				{
					return false;
				}
				if (this.a > 0m)
				{
					return false;
				}
				if (this.d != InheritableBoolean.Default)
				{
					return false;
				}
				if (this.c != InheritableBoolean.Default)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x0600139B RID: 5019 RVA: 0x0007B9D0 File Offset: 0x00079BD0
		internal void a(XmlWriter A_1, string A_2, string A_3)
		{
			if (!this.b())
			{
				A_1.WriteStartElement(global::a.a("ᒼᓝᓢᓕᓎ"));
				A_1.WriteStartAttribute(A_2, global::a.a("ᒲᒭ"), A_3);
				A_1.WriteString(this.c);
				A_1.WriteEndAttribute();
				if (this.b != null && this.b.Length > 0)
				{
					A_1.WriteStartElement(A_2, global::a.a("ᒷᓞᓖᓋᓎᓛᒯᓘᓛᓖᓊᓝ"), A_3);
					A_1.WriteAttributeString(A_2, global::a.a("ᒯᓘᓛᓖᓊᓝ"), A_3, this.b);
					A_1.WriteEndElement();
				}
				if (this.a)
				{
					if (!this.a.IsEmpty && this.a(this.a) != global::a.a("ᒌᓏᓏᓏᓏᓏᓏ"))
					{
						A_1.WriteStartElement(A_2, global::a.a("ᒲᓗᓝᓎᓛᓒᓘᓛ"), A_3);
						A_1.WriteAttributeString(A_2, global::a.a("ᒬᓘᓕᓘᓛ"), A_3, this.a(this.a));
						A_1.WriteAttributeString(A_2, global::a.a("ᒹᓊᓝᓝᓎᓛᓗ"), A_3, global::a.a("ᒼᓘᓕᓒᓍ"));
						A_1.WriteEndElement();
					}
					A_1.WriteStartElement(A_2, global::a.a("ᒯᓘᓗᓝ"), A_3);
					if (this.a != null)
					{
						A_1.WriteAttributeString(A_2, global::a.a("ᒯᓘᓗᓝᒷᓊᓖᓎ"), A_3, this.a);
					}
					if (this.a > 0m)
					{
						A_1.WriteAttributeString(A_2, global::a.a("ᒼᓒᓣᓎ"), A_3, this.a.ToString(CultureInfo.InvariantCulture));
					}
					if (this.a != InheritableBoolean.Default)
					{
						A_1.WriteAttributeString(A_2, global::a.a("ᒫᓘᓕᓍ"), A_3, global::a.a("ᒚ"));
					}
					if (this.b != InheritableBoolean.Default)
					{
						A_1.WriteAttributeString(A_2, global::a.a("ᒲᓝᓊᓕᓒᓌ"), A_3, global::a.a("ᒚ"));
					}
					if (this.c != InheritableBoolean.Default)
					{
						A_1.WriteAttributeString(A_2, global::a.a("ᒾᓗᓍᓎᓛᓕᓒᓗᓎ"), A_3, global::a.a("ᒼᓒᓗᓐᓕᓎ"));
					}
					if (this.d != InheritableBoolean.Default)
					{
						A_1.WriteAttributeString(A_2, global::a.a("ᒼᓝᓛᓒᓔᓎᒽᓑᓛᓘᓞᓐᓑ"), A_3, global::a.a("ᒚ"));
					}
					if (!this.b.IsEmpty)
					{
						A_1.WriteAttributeString(A_2, global::a.a("ᒬᓘᓕᓘᓛ"), A_3, this.a(this.b));
					}
					A_1.WriteEndElement();
				}
				A_1.WriteEndElement();
			}
		}

		// Token: 0x0600139C RID: 5020 RVA: 0x0007BC18 File Offset: 0x00079E18
		internal string a(Color A_1)
		{
			if (A_1.IsEmpty)
			{
				return global::a.a("");
			}
			A_1 = Color.FromArgb(A_1.ToArgb());
			return global::a.a("ᒌ") + this.a((int)A_1.R) + this.a((int)A_1.G) + this.a((int)A_1.B);
		}

		// Token: 0x0600139D RID: 5021 RVA: 0x0007BC80 File Offset: 0x00079E80
		private string a(int A_1)
		{
			string text = A_1.ToString(global::a.a("ᓡ"));
			if (text.Length == 0)
			{
				return global::a.a("ᒙᒙ");
			}
			if (text.Length == 1)
			{
				return global::a.a("ᒙ") + text;
			}
			if (text.Length == 2)
			{
				return text;
			}
			throw new ArgumentException();
		}

		// Token: 0x0600139E RID: 5022 RVA: 0x0007BCDC File Offset: 0x00079EDC
		internal void a(GridEXFormatStyle A_1, GridEX A_2)
		{
			this.a(A_1.a(A_2.Font));
			this.a = A_1.BackColor;
			this.b = A_1.ForeColor;
		}

		// Token: 0x040006DB RID: 1755
		private bool a;

		// Token: 0x040006DC RID: 1756
		private string a;

		// Token: 0x040006DD RID: 1757
		private InheritableBoolean a;

		// Token: 0x040006DE RID: 1758
		private InheritableBoolean b;

		// Token: 0x040006DF RID: 1759
		private InheritableBoolean c;

		// Token: 0x040006E0 RID: 1760
		private InheritableBoolean d;

		// Token: 0x040006E1 RID: 1761
		private decimal a;

		// Token: 0x040006E2 RID: 1762
		private string b;

		// Token: 0x040006E3 RID: 1763
		private string c;

		// Token: 0x040006E4 RID: 1764
		private Color a;

		// Token: 0x040006E5 RID: 1765
		private Color b;
	}
}
