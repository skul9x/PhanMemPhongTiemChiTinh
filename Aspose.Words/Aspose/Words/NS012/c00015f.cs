using System;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using Aspose.Words.NS003;
using Aspose.Words.NS013;
using Aspose.Words.NS041;
using Aspose.Words.NS052;
using Aspose.Words.NS057;

namespace Aspose.Words.NS012
{
	// Token: 0x0200014F RID: 335
	internal class c00015f
	{
		// Token: 0x06000C3E RID: 3134 RVA: 0x00033A3C File Offset: 0x00031C3C
		internal LoadFormat m000480(Stream p0)
		{
			this.m0001af(p0);
			if (!this.m000482() && !this.m000483() && !this.m000487() && !this.m000488() && !this.m000489())
			{
				this.m000481();
			}
			return this.f00071a;
		}

		// Token: 0x06000C3F RID: 3135 RVA: 0x00033A7C File Offset: 0x00031C7C
		internal bool m000481(Stream p0)
		{
			this.m0001af(p0);
			return this.m000481();
		}

		// Token: 0x06000C40 RID: 3136 RVA: 0x00033A8C File Offset: 0x00031C8C
		private void m0001af(Stream p0)
		{
			this.f000560 = p0;
			this.f000719 = this.f000560.Position;
			this.f00071a = LoadFormat.Unknown;
			this.f00071b = null;
			this.f00071c = null;
			this.f00071d = new byte[512];
			this.f000560.Read(this.f00071d, 0, 512);
			this.f000560.Position = this.f000719;
		}

		// Token: 0x06000C41 RID: 3137 RVA: 0x00033B04 File Offset: 0x00031D04
		private bool m000482()
		{
			if (!c0001f5.m0006bd(this.f00071d))
			{
				return false;
			}
			bool result;
			try
			{
				this.f00071c = new c0001f5(this.f000560);
				if (this.f00071c.m000066("\u0006DataSpaces"))
				{
					this.f00071a = LoadFormat.OoxmlEncrypted;
					result = true;
				}
				else if (this.f00071c.m000066("WordDocument"))
				{
					c0000b1 c0000b = new c0000b1(new BinaryReader(this.f00071c.m0006c3("WordDocument")));
					if (c0000b.p000062)
					{
						this.f00071a = LoadFormat.DocPreWord97;
					}
					else if (c0000b.f000377)
					{
						this.f00071a = LoadFormat.DocEncrypted;
					}
					else
					{
						this.f00071a = LoadFormat.Doc;
					}
					result = true;
				}
				else
				{
					result = false;
				}
			}
			finally
			{
				this.f000560.Position = this.f000719;
			}
			return result;
		}

		// Token: 0x06000C42 RID: 3138 RVA: 0x00033BD8 File Offset: 0x00031DD8
		private bool m000483()
		{
			if (!this.m000484())
			{
				return false;
			}
			bool result;
			try
			{
				c000510 c = new c000510(this.f000560);
				c00050d c00050d;
				while ((c00050d = c.m000d67()) != null)
				{
					if (c00050d.p0000a1 == "[Content_Types].xml")
					{
						if (c00015f.m000485(c0002c0.m0008c7(c)))
						{
							this.f00071a = LoadFormat.Docx;
							return true;
						}
					}
					else if (c00050d.p0000a1.ToLower() == "mimetype" && c00015f.m000486(c0002c0.m0008c7(c)))
					{
						this.f00071a = LoadFormat.Odt;
						return true;
					}
				}
				result = false;
			}
			finally
			{
				this.f000560.Position = this.f000719;
			}
			return result;
		}

		// Token: 0x06000C43 RID: 3139 RVA: 0x00033C88 File Offset: 0x00031E88
		private bool m000484()
		{
			return this.f00071d.Length >= 2 && this.f00071d[0] == 80 && this.f00071d[1] == 75;
		}

		// Token: 0x06000C44 RID: 3140 RVA: 0x00033CB0 File Offset: 0x00031EB0
		private static bool m000485(Stream p0)
		{
			c00029c c00029c = new c00029c(p0);
			while (c00029c.m000238("Types"))
			{
				string p0001e;
				if ((p0001e = c00029c.p0001e3) != null && (p0001e == "Default" || p0001e == "Override"))
				{
					string a = c00029c.m00087e("ContentType", "");
					if (a == "application/vnd.openxmlformats-officedocument.wordprocessingml.document.main+xml" || a == "application/vnd.ms-word.document.macroEnabled.main+xml" || a == "application/vnd.openxmlformats-officedocument.wordprocessingml.template.main+xml" || a == "application/vnd.ms-word.template.macroEnabledTemplate.main+xml")
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06000C45 RID: 3141 RVA: 0x00033D48 File Offset: 0x00031F48
		private static bool m000486(Stream p0)
		{
			StreamReader streamReader = new StreamReader(p0);
			string a = streamReader.ReadLine();
			return a == "application/vnd.oasis.opendocument.text" || a == "application/vnd.oasis.opendocument.text-template";
		}

		// Token: 0x06000C46 RID: 3142 RVA: 0x00033D80 File Offset: 0x00031F80
		private bool m000487()
		{
			bool flag = this.f00071d.Length >= 5 && this.f00071d[0] == 123 && this.f00071d[1] == 92 && this.f00071d[2] == 114 && this.f00071d[3] == 116 && this.f00071d[4] == 102;
			if (flag)
			{
				this.f00071a = LoadFormat.Rtf;
			}
			return flag;
		}

		// Token: 0x06000C47 RID: 3143 RVA: 0x00033DE4 File Offset: 0x00031FE4
		private bool m000488()
		{
			foreach (Encoding encoding in c00015f.f00071e)
			{
				string @string = encoding.GetString(this.f00071d);
				if (@string.IndexOf("<w:wordDocument") != -1)
				{
					if (encoding == Encoding.UTF7)
					{
						c00015f.m00048a(this.f000560);
					}
					this.f00071a = LoadFormat.WordML;
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000C48 RID: 3144 RVA: 0x00033E48 File Offset: 0x00032048
		private bool m000489()
		{
			string @string = Encoding.ASCII.GetString(this.f00071d);
			Match match = c0003e5.f00152f.Match(@string);
			if (match.Success)
			{
				string value = match.Groups[1].Value;
				if (c0001c3.m000666(value, "text/html") || c0001c3.m000666(value, "multipart/related"))
				{
					this.f00071a = LoadFormat.Mhtml;
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000C49 RID: 3145 RVA: 0x00033EB0 File Offset: 0x000320B0
		private bool m000481()
		{
			foreach (Encoding encoding in c00015f.f00071e)
			{
				string @string = encoding.GetString(this.f00071d);
				if (Regex.IsMatch(@string, "\\<html", RegexOptions.IgnoreCase))
				{
					if (encoding == Encoding.UTF7)
					{
						c00015f.m00048a(this.f000560);
					}
					if (encoding.CodePage != 1201 && encoding.CodePage != 12001)
					{
						Match match = c00015f.f00071f.Match(@string);
						if (!match.Success)
						{
							match = c00015f.f000720.Match(@string);
						}
						if (match.Success)
						{
							string value = match.Groups[1].Value;
							if (string.Compare(value, encoding.HeaderName, true) != 0)
							{
								this.f00071b = Encoding.GetEncoding(value);
							}
						}
					}
					if (this.f00071b == null)
					{
						this.f00071b = encoding;
					}
					this.f00071a = LoadFormat.Html;
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000C4A RID: 3146 RVA: 0x00033FA4 File Offset: 0x000321A4
		private static void m00048a(Stream p0)
		{
			long position = p0.Position;
			for (int i = 0; i < c000287.p0001cf.Length; i++)
			{
				int num = p0.ReadByte();
				if (num != (int)c000287.p0001cf[i])
				{
					p0.Position = position;
					return;
				}
			}
		}

		// Token: 0x1700034F RID: 847
		// (get) Token: 0x06000C4B RID: 3147 RVA: 0x00033FE4 File Offset: 0x000321E4
		internal Encoding p0000dd
		{
			get
			{
				return this.f00071b;
			}
		}

		// Token: 0x17000350 RID: 848
		// (get) Token: 0x06000C4C RID: 3148 RVA: 0x00033FEC File Offset: 0x000321EC
		internal c0001f5 p0000de
		{
			get
			{
				return this.f00071c;
			}
		}

		// Token: 0x04000A59 RID: 2649
		private const int f000718 = 512;

		// Token: 0x04000A5A RID: 2650
		private Stream f000560;

		// Token: 0x04000A5B RID: 2651
		private long f000719;

		// Token: 0x04000A5C RID: 2652
		private LoadFormat f00071a;

		// Token: 0x04000A5D RID: 2653
		private Encoding f00071b;

		// Token: 0x04000A5E RID: 2654
		private c0001f5 f00071c;

		// Token: 0x04000A5F RID: 2655
		private byte[] f00071d;

		// Token: 0x04000A60 RID: 2656
		private static readonly Encoding[] f00071e = new Encoding[]
		{
			Encoding.Default,
			Encoding.UTF8,
			Encoding.Unicode,
			Encoding.UTF7,
			Encoding.BigEndianUnicode,
			Encoding.UTF32,
			Encoding.GetEncoding(12001),
			Encoding.ASCII
		};

		// Token: 0x04000A61 RID: 2657
		private static readonly Regex f00071f = new Regex("encoding=\"([^\"; ]*)\"");

		// Token: 0x04000A62 RID: 2658
		private static readonly Regex f000720 = new Regex("charset=([^\"; ]*)", RegexOptions.IgnoreCase);
	}
}
