using System;
using System.Globalization;
using System.Text;
using System.Xml;

namespace Janus.Windows.GridEX.Export
{
	// Token: 0x020000F9 RID: 249
	internal class JNSDE
	{
		// Token: 0x0600175A RID: 5978 RVA: 0x0008F12C File Offset: 0x0008D32C
		internal JNSDE()
		{
			this.a = new JNSBJ();
			this.a = 0;
			this.c = global::a.a("");
		}

		// Token: 0x0600175B RID: 5979 RVA: 0x0008F156 File Offset: 0x0008D356
		internal bool a()
		{
			return this.a;
		}

		// Token: 0x0600175C RID: 5980 RVA: 0x0008F15E File Offset: 0x0008D35E
		internal void a(bool A_1)
		{
			this.a = A_1;
		}

		// Token: 0x0600175D RID: 5981 RVA: 0x0008F167 File Offset: 0x0008D367
		internal TypeCode a()
		{
			return this.a;
		}

		// Token: 0x0600175E RID: 5982 RVA: 0x0008F16F File Offset: 0x0008D36F
		internal void a(TypeCode A_1)
		{
			this.a = A_1;
		}

		// Token: 0x0600175F RID: 5983 RVA: 0x0008F178 File Offset: 0x0008D378
		internal int a()
		{
			return this.a;
		}

		// Token: 0x06001760 RID: 5984 RVA: 0x0008F180 File Offset: 0x0008D380
		internal void a(int A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06001761 RID: 5985 RVA: 0x0008F189 File Offset: 0x0008D389
		internal JNSBJ a()
		{
			return this.a;
		}

		// Token: 0x06001762 RID: 5986 RVA: 0x0008F191 File Offset: 0x0008D391
		internal string a()
		{
			return this.b;
		}

		// Token: 0x06001763 RID: 5987 RVA: 0x0008F199 File Offset: 0x0008D399
		internal void a(string A_1)
		{
			this.b = A_1;
		}

		// Token: 0x06001764 RID: 5988 RVA: 0x0008F1A2 File Offset: 0x0008D3A2
		public string b()
		{
			return this.a;
		}

		// Token: 0x06001765 RID: 5989 RVA: 0x0008F1AA File Offset: 0x0008D3AA
		public void b(string A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06001766 RID: 5990 RVA: 0x0008F1B3 File Offset: 0x0008D3B3
		public object a()
		{
			return this.a;
		}

		// Token: 0x06001767 RID: 5991 RVA: 0x0008F1BB File Offset: 0x0008D3BB
		public void a(object A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06001768 RID: 5992 RVA: 0x0008F1C4 File Offset: 0x0008D3C4
		public string c()
		{
			return this.c;
		}

		// Token: 0x06001769 RID: 5993 RVA: 0x0008F1CC File Offset: 0x0008D3CC
		public void c(string A_1)
		{
			this.c = A_1;
		}

		// Token: 0x0600176A RID: 5994 RVA: 0x0008F1D8 File Offset: 0x0008D3D8
		internal void a()
		{
			if (this.a)
			{
				this.a.a(null);
				return;
			}
			if (this.c != null)
			{
				if (this.a == TypeCode.DateTime)
				{
					if (this.c.Length == 0)
					{
						this.a.a(global::a.a("ᓖᒘᓍᒘᓢᓢᓅᒉᓑᒣᓖᓖᒣᓜᓜᒤᒩ"));
						return;
					}
					this.a.a(global::a.a("ᒼᓑᓘᓛᓝᒉᒭᓊᓝᓎ"));
					return;
				}
				else
				{
					if (this.c.StartsWith(global::a.a("ᒬ")) || this.c.StartsWith(global::a.a("ᓌ")))
					{
						this.a.a(global::a.a("ᒬᓞᓛᓛᓎᓗᓌᓢ"));
						return;
					}
					if (this.c.StartsWith(global::a.a("ᒹ")) || this.c.StartsWith(global::a.a("ᓙ")))
					{
						this.a.a(global::a.a("ᒹᓎᓛᓌᓎᓗᓝ"));
						return;
					}
					if (!string.IsNullOrEmpty(this.c))
					{
						this.a.a(global::a.a("ᒼᓝᓊᓗᓍᓊᓛᓍ"));
						return;
					}
					this.a.a(global::a.a(""));
				}
			}
		}

		// Token: 0x0600176B RID: 5995 RVA: 0x0008F308 File Offset: 0x0008D508
		private string a(string A_1)
		{
			if (string.IsNullOrEmpty(A_1))
			{
				return global::a.a("");
			}
			StringBuilder stringBuilder = new StringBuilder(A_1.Length * 2);
			for (int i = 0; i < A_1.Length; i++)
			{
				stringBuilder.Append(global::a.a("ᓅ"));
				stringBuilder.Append(A_1[i]);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600176C RID: 5996 RVA: 0x0008F36C File Offset: 0x0008D56C
		internal void a(XmlTextWriter A_1, string A_2, string A_3, int A_4)
		{
			A_1.WriteStartElement(global::a.a("ᒬᓎᓕᓕ"));
			if (A_4 != 0)
			{
				A_1.WriteAttributeString(A_2, global::a.a("ᒲᓗᓍᓎᓡ"), A_3, string.Concat(A_4));
			}
			if (this.b != null && this.b.Length > 0)
			{
				A_1.WriteAttributeString(A_2, global::a.a("ᒼᓝᓢᓕᓎᒲᒭ"), A_3, this.b);
			}
			if (this.a > 0)
			{
				A_1.WriteAttributeString(A_2, global::a.a("ᒶᓎᓛᓐᓎᒪᓌᓛᓘᓜᓜ"), A_3, string.Concat(this.a));
			}
			if (this.a)
			{
				A_1.Formatting = Formatting.None;
				A_1.WriteStartElement(global::a.a("ᒭᓊᓝᓊ"));
				A_1.WriteAttributeString(A_2, global::a.a("ᒽᓢᓙᓎ"), A_3, global::a.a("ᒼᓝᓛᓒᓗᓐ"));
				A_1.WriteString(this.b());
				A_1.WriteEndElement();
			}
			else
			{
				A_1.Formatting = Formatting.None;
				object obj = this.a();
				if (obj != null && obj != DBNull.Value)
				{
					A_1.WriteStartElement(global::a.a("ᒭᓊᓝᓊ"));
					if (this.a)
					{
						A_1.WriteAttributeString(A_2, global::a.a("ᒽᓢᓙᓎ"), A_3, global::a.a("ᒼᓝᓛᓒᓗᓐ"));
						A_1.WriteString(this.b());
					}
					else
					{
						switch (this.a)
						{
						case TypeCode.Boolean:
							A_1.WriteAttributeString(A_2, global::a.a("ᒽᓢᓙᓎ"), A_3, global::a.a("ᒫᓘᓘᓕᓎᓊᓗ"));
							if (obj is bool)
							{
								if ((bool)obj)
								{
									A_1.WriteString(global::a.a("ᒚ"));
								}
								else
								{
									A_1.WriteString(global::a.a("ᒙ"));
								}
							}
							else
							{
								A_1.WriteString(global::a.a("ᒙ"));
							}
							this.a.a(null);
							goto IL_307;
						case TypeCode.SByte:
						case TypeCode.Byte:
						case TypeCode.Int16:
						case TypeCode.UInt16:
						case TypeCode.Int32:
						case TypeCode.UInt32:
						case TypeCode.Int64:
						case TypeCode.UInt64:
						case TypeCode.Single:
						case TypeCode.Double:
						case TypeCode.Decimal:
						{
							bool flag = false;
							if (obj is double)
							{
								flag = double.IsNaN((double)obj);
							}
							if (obj is float)
							{
								flag = float.IsNaN((float)obj);
							}
							if (obj is IFormattable && !flag)
							{
								A_1.WriteAttributeString(A_2, global::a.a("ᒽᓢᓙᓎ"), A_3, global::a.a("ᒷᓞᓖᓋᓎᓛ"));
								A_1.WriteString(((IFormattable)obj).ToString(global::a.a(""), CultureInfo.InvariantCulture));
								goto IL_307;
							}
							A_1.WriteAttributeString(A_2, global::a.a("ᒽᓢᓙᓎ"), A_3, global::a.a("ᒼᓝᓛᓒᓗᓐ"));
							A_1.WriteString(this.b());
							goto IL_307;
						}
						case TypeCode.DateTime:
							A_1.WriteAttributeString(A_2, global::a.a("ᒽᓢᓙᓎ"), A_3, global::a.a("ᒭᓊᓝᓎᒽᓒᓖᓎ"));
							A_1.WriteString(((DateTime)obj).ToString(global::a.a("ᓜ"), CultureInfo.InvariantCulture));
							goto IL_307;
						}
						A_1.WriteAttributeString(A_2, global::a.a("ᒽᓢᓙᓎ"), A_3, global::a.a("ᒼᓝᓛᓒᓗᓐ"));
						A_1.WriteString(this.b());
					}
					IL_307:
					A_1.WriteEndElement();
				}
			}
			A_1.WriteEndElement();
			A_1.Formatting = Formatting.Indented;
		}

		// Token: 0x040008D4 RID: 2260
		private string a;

		// Token: 0x040008D5 RID: 2261
		private object a;

		// Token: 0x040008D6 RID: 2262
		private JNSBJ a;

		// Token: 0x040008D7 RID: 2263
		private string b;

		// Token: 0x040008D8 RID: 2264
		private int a;

		// Token: 0x040008D9 RID: 2265
		private TypeCode a;

		// Token: 0x040008DA RID: 2266
		private bool a;

		// Token: 0x040008DB RID: 2267
		private string c;
	}
}
