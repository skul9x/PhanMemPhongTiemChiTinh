using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Text;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.NS016;
using Aspose.Words.NS049;

namespace Aspose.Words.NS060
{
	// Token: 0x020004BD RID: 1213
	internal class c000534 : i000218
	{
		// Token: 0x06002BCA RID: 11210 RVA: 0x000FBF3C File Offset: 0x000FA13C
		void i000218.m0006fa(c000216 p0)
		{
			this.f000c89 = p0.f000ade;
			this.f001933 = new StreamWriter(p0.f000a71, c000534.f001935);
			this.f001934 = new c000535(this.f001933);
			ArrayList p00060f;
			bool flag;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				c0003c0 c0003c = new c0003c0();
				c0003c.m0006fa(this.f000c89, memoryStream, null, true);
				memoryStream.Seek(0L, SeekOrigin.Begin);
				p00060f = c0003c.p00060f;
				flag = (p00060f != null && p00060f.Count != 0);
				this.m000dd1(flag);
				Encoding htmlExportEncoding = this.f000c89.SaveOptions.HtmlExportEncoding;
				if (c000534.m000dd2(htmlExportEncoding.CodePage))
				{
					this.m000dd3(flag, "text/html", htmlExportEncoding.HeaderName, "base64", "document.html");
					this.f001934.m000711(memoryStream);
				}
				else
				{
					this.m000dd3(flag, "text/html", htmlExportEncoding.HeaderName, "quoted-printable", "document.html");
					this.f001934.m000dd8(memoryStream);
				}
			}
			if (flag)
			{
				foreach (object obj in p00060f)
				{
					c00021b p = (c00021b)obj;
					this.m000dd5(p);
				}
				this.m000dd4();
			}
			this.f001933.Flush();
		}

		// Token: 0x06002BCB RID: 11211 RVA: 0x000FC0B4 File Offset: 0x000FA2B4
		private void m000dd1(bool p0)
		{
			SaveOptions saveOptions = this.f000c89.SaveOptions;
			string arg = null;
			string text = null;
			string text2 = null;
			if (!saveOptions.p000338)
			{
				arg = (saveOptions.p000333 ? "Aspose.Words for .NET 6.5.0.0" : "MHTML Document");
				arg = string.Format("From: <{0}>\r\n", arg);
				text = this.f000c89.BuiltInDocumentProperties.Title;
				text = (c0001c3.m00064e(text) ? c000534.m000dd6(text) : "Untitled");
				text = string.Format("Subject: {0}\r\n", text);
				if (saveOptions.p000334)
				{
					text2 = DateTime.Now.ToString("ddd, d MMM yyyy HH':'mm':'ss zzzz", DateTimeFormatInfo.InvariantInfo);
					text2 = text2.Remove(text2.LastIndexOf(':'), 1);
					text2 = string.Format("Date: {0}\r\n", text2);
				}
			}
			this.f001933.Write("{0}{1}{2}MIME-Version: 1.0\r\n", arg, text, text2);
			if (p0)
			{
				this.f001933.Write("Content-Type: multipart/related;\r\n\ttype=\"text/html\";\r\n\tboundary=\"{0}\"\r\n\r\nThis is a multi-part message in MIME format.\r\n", c000534.f001936);
			}
		}

		// Token: 0x06002BCC RID: 11212 RVA: 0x000FC19C File Offset: 0x000FA39C
		private static bool m000dd2(int p0)
		{
			return p0 == 1200 || p0 == 1201 || p0 == 12000 || p0 == 12001;
		}

		// Token: 0x06002BCD RID: 11213 RVA: 0x000FC1C0 File Offset: 0x000FA3C0
		private void m000dd3(bool p0, string p1, string p2, string p3, string p4)
		{
			string text = c0001c3.m00064e(p2) ? string.Format(";\r\n\tcharset=\"{0}\"", p2) : null;
			if (p0)
			{
				this.f001933.Write("\r\n--{0}\r\n", c000534.f001936);
			}
			this.f001933.Write("Content-Disposition: inline;\r\n\tfilename=\"{3}\"\r\nContent-Type: {0}{1}\r\nContent-Transfer-Encoding: {2}\r\nContent-Location: {3}\r\n\r\n", new object[]
			{
				p1,
				text,
				p3,
				p4
			});
		}

		// Token: 0x06002BCE RID: 11214 RVA: 0x000FC228 File Offset: 0x000FA428
		private void m000dd4()
		{
			this.f001933.Write("\r\n--{0}--\r\n", c000534.f001936);
		}

		// Token: 0x06002BCF RID: 11215 RVA: 0x000FC240 File Offset: 0x000FA440
		private void m000dd5(c00021b p0)
		{
			using (Stream stream = p0.m000705())
			{
				if (p0.p000182 && !c000534.m000dd2(p0.p000183.CodePage))
				{
					this.m000dd3(true, p0.p00016a, p0.p000183.HeaderName, "quoted-printable", p0.p000184);
					this.f001934.m000dd8(stream);
				}
				else
				{
					this.m000dd3(true, p0.p00016a, null, "base64", p0.p000184);
					this.f001934.m000711(stream);
				}
			}
		}

		// Token: 0x06002BD0 RID: 11216 RVA: 0x000FC2E0 File Offset: 0x000FA4E0
		private static string m000dd6(string p0)
		{
			int length = p0.Length;
			for (int i = 0; i < length; i++)
			{
				if (p0[i] > '\u007f')
				{
					return c000534.m000dd7(p0);
				}
			}
			return p0;
		}

		// Token: 0x06002BD1 RID: 11217 RVA: 0x000FC314 File Offset: 0x000FA514
		private static string m000dd7(string p0)
		{
			string result;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				using (StreamWriter streamWriter = new StreamWriter(memoryStream))
				{
					streamWriter.Write(p0);
					streamWriter.Flush();
					memoryStream.Position = 0L;
					int num = (int)memoryStream.Length;
					byte[] array = new byte[num];
					int num2 = 0;
					int num3 = num;
					int num4;
					while ((num4 = memoryStream.Read(array, num2, num3)) != 0)
					{
						num2 += num4;
						num3 -= num4;
					}
					string arg = Convert.ToBase64String(array);
					result = string.Format("=?utf-8?B?{0}?=", arg);
				}
			}
			return result;
		}

		// Token: 0x040023B3 RID: 9139
		private Document f000c89;

		// Token: 0x040023B4 RID: 9140
		private StreamWriter f001933;

		// Token: 0x040023B5 RID: 9141
		private c000535 f001934;

		// Token: 0x040023B6 RID: 9142
		private static readonly Encoding f001935 = Encoding.ASCII;

		// Token: 0x040023B7 RID: 9143
		private static readonly string f001936 = "=boundary.Aspose.Words=--";
	}
}
