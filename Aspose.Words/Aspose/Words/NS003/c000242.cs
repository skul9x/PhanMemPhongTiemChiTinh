using System;
using System.Collections;
using System.IO;
using Aspose.Words.NS013;
using Aspose.Words.NS025;
using Aspose.Words.NS053;
using Aspose.Words.Properties;

namespace Aspose.Words.NS003
{
	// Token: 0x020000B6 RID: 182
	internal class c000242
	{
		// Token: 0x0600085A RID: 2138 RVA: 0x0001ED90 File Offset: 0x0001CF90
		internal void m00001a(c0001b9 p0, BuiltInDocumentProperties p1, CustomDocumentProperties p2)
		{
			this.f000b71 = p1;
			this.f000b72 = p2;
			Stream stream = p0.m000602("\u0005SummaryInformation");
			if (stream != null)
			{
				this.m000774(stream);
			}
			Stream stream2 = p0.m000602("\u0005DocumentSummaryInformation");
			if (stream2 != null)
			{
				this.m000775(stream2);
			}
		}

		// Token: 0x0600085B RID: 2139 RVA: 0x0001EDD8 File Offset: 0x0001CFD8
		private void m000774(Stream p0)
		{
			c0004ba c0004ba = new c0004ba(p0);
			if (c0004ba.p000353.Count > 0)
			{
				this.f000b73 = c0004ba.p000353.get_p000013(0);
				c000242.m000776(this.f000b73, this.f000b71, enum0000a5.f000346);
			}
		}

		// Token: 0x0600085C RID: 2140 RVA: 0x0001EE20 File Offset: 0x0001D020
		private void m000775(Stream p0)
		{
			c0004ba c0004ba = new c0004ba(p0);
			if (c0004ba.p000353.Count > 0)
			{
				this.f000b74 = c0004ba.p000353.get_p000013(0);
				c000242.m000776(this.f000b74, this.f000b71, enum0000a5.f000347);
			}
			if (c0004ba.p000353.Count > 1)
			{
				this.f000b75 = c0004ba.p000353.get_p000013(1);
				c000242.m000776(this.f000b75, this.f000b72, enum0000a5.f000348);
			}
		}

		// Token: 0x0600085D RID: 2141 RVA: 0x0001EE98 File Offset: 0x0001D098
		private static void m000776(c0004bd p0, DocumentPropertyCollection p1, enum0000a5 p2)
		{
			Hashtable hashtable = new Hashtable();
			Hashtable hashtable2 = new Hashtable();
			c0004b8 p0001c = p0.p0001c7;
			for (int i = 0; i < p0001c.Count; i++)
			{
				c0004b6 c0004b = p0001c.get_p000013(i);
				string text;
				switch (p2)
				{
				case enum0000a5.f000346:
					text = BuiltInDocumentProperties.m000346(c0004b.f000012, p2);
					switch (c0004b.f000012)
					{
					case 9:
						if (c0004b.f00075f is string)
						{
							int num;
							if (c0001c3.m000657((string)c0004b.f00075f, out num))
							{
								c0004b.f00075f = num;
							}
							else
							{
								c0004b.f00075f = 0;
							}
						}
						break;
					case 10:
						if (c0004b.f00075f is DateTime)
						{
							c0004b.f00075f = c000242.m000778((DateTime)c0004b.f00075f);
						}
						else
						{
							c0004b.f00075f = 0.0;
						}
						break;
					}
					break;
				case enum0000a5.f000347:
					text = BuiltInDocumentProperties.m000346(c0004b.f000012, p2);
					break;
				case enum0000a5.f000348:
					text = c0004b.f000353;
					break;
				default:
					throw new InvalidOperationException(string.Intern("Unknown property group type."));
				}
				if ((c0004b.f000012 & 16777216) != 0)
				{
					int num2 = c0004b.f000012 & -16777217;
					hashtable2[num2] = c0004b.f00075f;
				}
				else if (c0001c3.m00064e(text))
				{
					DocumentProperty documentProperty = p1.m000063(p2, c0004b.f000012, text, c0004b.f00075f);
					if (p2 == enum0000a5.f000348)
					{
						hashtable[documentProperty.p0000a6] = documentProperty;
					}
				}
			}
			foreach (object obj in hashtable2)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				int num3 = (int)dictionaryEntry.Key;
				DocumentProperty documentProperty2 = (DocumentProperty)hashtable[num3];
				if (documentProperty2 != null)
				{
					documentProperty2.p00032c = (string)dictionaryEntry.Value;
				}
			}
		}

		// Token: 0x0600085E RID: 2142 RVA: 0x0001F0CC File Offset: 0x0001D2CC
		internal void m000006(BuiltInDocumentProperties p0, CustomDocumentProperties p1, c0001b9 p2)
		{
			this.f000b71 = p0;
			this.f000b72 = p1;
			c0004ba c0004ba = new c0004ba();
			this.f000b73 = new c0004bd(c0004bd.f00170c, 1200);
			c0004ba.p000353.Add(this.f000b73);
			c0004ba c0004ba2 = new c0004ba();
			this.f000b74 = new c0004bd(c0004bd.f00170d, 1200);
			c0004ba2.p000353.Add(this.f000b74);
			this.f000b75 = new c0004bd(c0004bd.f00170e, 1200);
			c0004ba2.p000353.Add(this.f000b75);
			this.m000777(this.f000b71);
			this.m000777(this.f000b72);
			if (this.f000b75.p0001c7.Count == 0)
			{
				c0004ba2.p000353.Remove(this.f000b75);
			}
			MemoryStream memoryStream = new MemoryStream();
			c0004ba.m00024e(memoryStream);
			p2["\u0005SummaryInformation"] = memoryStream;
			MemoryStream memoryStream2 = new MemoryStream();
			c0004ba2.m00024e(memoryStream2);
			p2["\u0005DocumentSummaryInformation"] = memoryStream2;
		}

		// Token: 0x0600085F RID: 2143 RVA: 0x0001F1D8 File Offset: 0x0001D3D8
		private void m000777(DocumentPropertyCollection p0)
		{
			foreach (object obj in p0)
			{
				DocumentProperty documentProperty = (DocumentProperty)obj;
				switch (documentProperty.p00032d)
				{
				case enum0000a5.f000346:
				{
					object obj2 = documentProperty.Value;
					switch (documentProperty.p0000a6)
					{
					case 9:
						obj2 = obj2.ToString();
						break;
					case 10:
						obj2 = c000242.m000779((double)obj2);
						break;
					}
					this.f000b73.p0001c7.Add(new c0004b6(documentProperty.p0000a6, null, obj2));
					break;
				}
				case enum0000a5.f000347:
					this.f000b74.p0001c7.Add(new c0004b6(documentProperty.p0000a6, null, documentProperty.Value));
					break;
				case enum0000a5.f000348:
					this.f000b75.p0001c7.Add(new c0004b6(documentProperty.p0000a6, documentProperty.Name, documentProperty.Value));
					if (c0001c3.m00064e(documentProperty.p00032c))
					{
						this.f000b75.p0001c7.Add(new c0004b6(16777216 | documentProperty.p0000a6, null, documentProperty.p00032c));
					}
					break;
				default:
					throw new InvalidOperationException(string.Intern("Unknown property group."));
				}
			}
		}

		// Token: 0x06000860 RID: 2144 RVA: 0x0001F354 File Offset: 0x0001D554
		private static double m000778(DateTime p0)
		{
			if (p0 == DateTime.MinValue)
			{
				return 0.0;
			}
			return (p0 - c000242.f000b76).TotalMinutes;
		}

		// Token: 0x06000861 RID: 2145 RVA: 0x0001F38C File Offset: 0x0001D58C
		private static DateTime m000779(double p0)
		{
			if (p0 == 0.0)
			{
				return DateTime.MinValue;
			}
			TimeSpan t = TimeSpan.FromMinutes(p0);
			return c000242.f000b76 + t;
		}

		// Token: 0x04000610 RID: 1552
		private const int f000b6f = 1200;

		// Token: 0x04000611 RID: 1553
		private const int f000b70 = 16777216;

		// Token: 0x04000612 RID: 1554
		private BuiltInDocumentProperties f000b71;

		// Token: 0x04000613 RID: 1555
		private CustomDocumentProperties f000b72;

		// Token: 0x04000614 RID: 1556
		private c0004bd f000b73;

		// Token: 0x04000615 RID: 1557
		private c0004bd f000b74;

		// Token: 0x04000616 RID: 1558
		private c0004bd f000b75;

		// Token: 0x04000617 RID: 1559
		private static readonly DateTime f000b76 = new DateTime(1601, 1, 1);
	}
}
