using System;
using System.IO;
using System.Text;
using System.Xml;

namespace Aspose.Words.NS013
{
	// Token: 0x020001B8 RID: 440
	internal class c00021c
	{
		// Token: 0x06001024 RID: 4132 RVA: 0x0003D490 File Offset: 0x0003B690
		public c00021c(Stream stream, Encoding encoding, bool isPrettyFormat)
		{
			if (encoding.CodePage == 65000)
			{
				byte[] array = encoding.GetPreamble();
				if (array.Length == 0)
				{
					array = c000287.p0001cf;
					stream.Write(array, 0, array.Length);
				}
			}
			this.f000aec = new XmlTextWriter(stream, encoding);
			this.f000aec.Namespaces = false;
			if (isPrettyFormat)
			{
				this.f000aec.Formatting = Formatting.Indented;
				this.f000aec.Indentation = 1;
				this.f000aec.IndentChar = '\t';
			}
		}

		// Token: 0x06001025 RID: 4133 RVA: 0x0003D51C File Offset: 0x0003B71C
		public c00021c(Stream stream, bool isPrettyFormat) : this(stream, Encoding.UTF8, isPrettyFormat)
		{
		}

		// Token: 0x17000465 RID: 1125
		// (get) Token: 0x06001026 RID: 4134 RVA: 0x0003D52C File Offset: 0x0003B72C
		public XmlTextWriter p000185
		{
			get
			{
				return this.f000aec;
			}
		}

		// Token: 0x06001027 RID: 4135 RVA: 0x0003D534 File Offset: 0x0003B734
		public void m000706(string p0)
		{
			this.f000aec.WriteStartDocument(true);
			this.f000aec.WriteStartElement(p0);
		}

		// Token: 0x06001028 RID: 4136 RVA: 0x0003D550 File Offset: 0x0003B750
		public void m000707()
		{
			this.f000aec.WriteEndElement();
			this.f000aec.WriteEndDocument();
			this.f000aec.Flush();
		}

		// Token: 0x06001029 RID: 4137 RVA: 0x0003D574 File Offset: 0x0003B774
		public void m000708(string p0)
		{
			this.f000aec.WriteStartElement(p0);
		}

		// Token: 0x0600102A RID: 4138 RVA: 0x0003D584 File Offset: 0x0003B784
		public void m000709()
		{
			this.f000aec.WriteEndElement();
		}

		// Token: 0x0600102B RID: 4139 RVA: 0x0003D594 File Offset: 0x0003B794
		public void m00070a()
		{
			this.f000aec.WriteFullEndElement();
		}

		// Token: 0x0600102C RID: 4140 RVA: 0x0003D5A4 File Offset: 0x0003B7A4
		public void m00070b(string p0)
		{
			this.f000aec.WriteRaw(p0);
		}

		// Token: 0x0600102D RID: 4141 RVA: 0x0003D5B4 File Offset: 0x0003B7B4
		public void m00070c(string p0)
		{
			this.m00070d(p0, null);
		}

		// Token: 0x0600102E RID: 4142 RVA: 0x0003D5C0 File Offset: 0x0003B7C0
		public void m00070d(string p0, string p1)
		{
			this.m000708(p0);
			this.m00070f(p1);
			this.m000709();
		}

		// Token: 0x0600102F RID: 4143 RVA: 0x0003D5D8 File Offset: 0x0003B7D8
		public void m00070e(string p0, string p1)
		{
			if (c0001c3.m00064e(p1))
			{
				this.m00070d(p0, p1);
			}
		}

		// Token: 0x06001030 RID: 4144 RVA: 0x0003D5EC File Offset: 0x0003B7EC
		public void m00070e(string p0, DateTime p1)
		{
			if (p1.Year > 1)
			{
				this.m00070d(p0, c000239.m000769(p1));
			}
		}

		// Token: 0x06001031 RID: 4145 RVA: 0x0003D608 File Offset: 0x0003B808
		public void m00070d(string p0, int p1)
		{
			this.m00070d(p0, c000239.m00076b(p1));
		}

		// Token: 0x06001032 RID: 4146 RVA: 0x0003D618 File Offset: 0x0003B818
		public void m00070f(string p0)
		{
			this.f000aec.WriteString(this.m000712(p0));
		}

		// Token: 0x06001033 RID: 4147 RVA: 0x0003D62C File Offset: 0x0003B82C
		public void m000710(string p0, string p1)
		{
			this.f000aec.WriteAttributeString(p0, this.m000712(p1));
		}

		// Token: 0x06001034 RID: 4148 RVA: 0x0003D644 File Offset: 0x0003B844
		public void m000711(MemoryStream p0)
		{
			this.m000711(p0.GetBuffer(), 0, (int)p0.Length);
		}

		// Token: 0x06001035 RID: 4149 RVA: 0x0003D65C File Offset: 0x0003B85C
		public void m000711(byte[] p0, int p1, int p2)
		{
			string text = Convert.ToBase64String(p0, 0, p2);
			int num = 76;
			for (int i = 0; i < text.Length; i += num)
			{
				if (i + num > text.Length)
				{
					num = text.Length - i;
				}
				this.m00070f(text.Substring(i, num));
				this.f000aec.WriteWhitespace("\r\n");
			}
		}

		// Token: 0x06001036 RID: 4150 RVA: 0x0003D6B8 File Offset: 0x0003B8B8
		public string m000712(string p0)
		{
			if (!c00021c.m000713(p0))
			{
				return p0;
			}
			this.f000aed.Length = 0;
			foreach (char c in p0)
			{
				if (c00021c.m000714(c))
				{
					this.f000aed.Append(c);
				}
			}
			return this.f000aed.ToString();
		}

		// Token: 0x06001037 RID: 4151 RVA: 0x0003D718 File Offset: 0x0003B918
		private static bool m000713(string p0)
		{
			if (!c0001c3.m00064e(p0))
			{
				return false;
			}
			foreach (char p in p0)
			{
				if (!c00021c.m000714(p))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001038 RID: 4152 RVA: 0x0003D75C File Offset: 0x0003B95C
		private static bool m000714(char p0)
		{
			return p0 == '\t' || p0 == '\n' || p0 == '\r' || (p0 >= ' ' && p0 <= '퟿') || (p0 >= '' && p0 <= '�');
		}

		// Token: 0x04000EDC RID: 3804
		private readonly XmlTextWriter f000aec;

		// Token: 0x04000EDD RID: 3805
		private readonly StringBuilder f000aed = new StringBuilder();
	}
}
