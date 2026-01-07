using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using System.Xml;
using Aspose.Words.NS022;

namespace Aspose.Words.NS012
{
	// Token: 0x02000146 RID: 326
	internal class c000077
	{
		// Token: 0x06000BE8 RID: 3048 RVA: 0x00031A18 File Offset: 0x0002FC18
		internal void m00011e(string p0, Assembly p1)
		{
			string text;
			switch (0)
			{
			case 0:
				text = string.Intern("Professional");
				break;
			case 1:
				text = string.Intern("Enterprise");
				break;
			default:
				throw new InvalidOperationException(string.Intern("Invalid edition type."));
			}
			string text2;
			switch (0)
			{
			case 0:
				text2 = string.Intern("Professional");
				break;
			case 1:
				text2 = string.Intern("Enterprise");
				break;
			default:
				throw new InvalidOperationException(string.Intern("Invalid edition type."));
			}
			if (!p0.Equals(""))
			{
				using (Stream stream = c000077.m000124(p0, p1))
				{
					this.m00011e(stream);
					goto IL_BE;
				}
			}
			c000077.f00016c = this;
			IL_BE:
			text = text2;
			text2 = text;
		}

		// Token: 0x06000BE9 RID: 3049 RVA: 0x00031AFC File Offset: 0x0002FCFC
		internal void m00011e(Stream p0)
		{
			if (p0 == null)
			{
				throw new ArgumentNullException("stream");
			}
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.Load(p0);
			this.m000121(xmlDocument);
			if (c000077.f00016d == null)
			{
				c000077.m000128();
			}
			for (int i = 0; i < c000077.f00016d.Count; i++)
			{
				string text = (string)c000077.f00016d[i];
				if (text.Equals(this.f000168))
				{
					throw new InvalidOperationException(string.Intern("This license is disabled, please contact Aspose to obtain a new license."));
				}
			}
			if (c000088.p00004a > 0)
			{
				return;
			}
			bool flag = false;
			foreach (string text2 in this.f000166)
			{
				if (text2.Equals(string.Intern("Aspose.Total")))
				{
					flag = true;
					break;
				}
				if (text2.Equals(string.Intern("Aspose.Words")))
				{
					flag = true;
					break;
				}
				if (text2.Equals(string.Intern("Aspose.Words for .NET")))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				throw new InvalidOperationException(string.Intern("The license is not valid for this product."));
			}
			DateTime t = DateTime.ParseExact("2009.06.30", string.Intern("yyyy.MM.dd"), CultureInfo.InvariantCulture);
			if (t > this.f000169)
			{
				throw new InvalidOperationException(string.Format(string.Intern("The subscription included in this license allows free upgrades until {0}, but this version of the product was released on {1}. Please renew the subscription or use a previous version of the product."), this.f000169.ToString("dd MMM yyyy", CultureInfo.InvariantCulture), t.ToString("dd MMM yyyy", CultureInfo.InvariantCulture)));
			}
			if (DateTime.Now > this.f00016a)
			{
				throw new InvalidOperationException(string.Intern("The license has expired."));
			}
			this.f00016b = enum000078.f000170;
			c000077.f00016c = this;
		}

		// Token: 0x06000BEA RID: 3050 RVA: 0x00031CAC File Offset: 0x0002FEAC
		internal static enum000078 m00011f()
		{
			return enum000078.f000170;
		}

		// Token: 0x06000BEB RID: 3051 RVA: 0x00031CBC File Offset: 0x0002FEBC
		internal static void m000120(enum000076 p0, string p1)
		{
			if (c000077.m00011f() == enum000078.f00016f)
			{
				return;
			}
			string arg;
			switch (p0)
			{
			case enum000076.f000163:
				arg = string.Intern("Professional");
				break;
			case enum000076.f000164:
				arg = string.Intern("Enterprise");
				break;
			default:
				throw new InvalidOperationException(string.Intern("Invalid edition type."));
			}
			string arg2;
			switch (c000077.f00016c.p000039)
			{
			case enum000076.f000163:
				arg2 = string.Intern("Professional");
				break;
			case enum000076.f000164:
				arg2 = string.Intern("Enterprise");
				break;
			default:
				throw new InvalidOperationException(string.Intern("Invalid edition type."));
			}
			if (p0 > c000077.f00016c.p000039)
			{
				throw new InvalidOperationException(string.Format(string.Intern("{0} Unfortunately, this feature is only available in {1} Edition, but your license is for {2} Edition. Please contact Aspose to upgrade your license."), p1, arg, arg2));
			}
		}

		// Token: 0x17000342 RID: 834
		// (get) Token: 0x06000BEC RID: 3052 RVA: 0x00031D88 File Offset: 0x0002FF88
		internal string[] p000038
		{
			get
			{
				return this.f000166;
			}
		}

		// Token: 0x17000343 RID: 835
		// (get) Token: 0x06000BED RID: 3053 RVA: 0x00031D90 File Offset: 0x0002FF90
		internal enum000076 p000039
		{
			get
			{
				return this.f000167;
			}
		}

		// Token: 0x17000344 RID: 836
		// (get) Token: 0x06000BEE RID: 3054 RVA: 0x00031D98 File Offset: 0x0002FF98
		internal string p00003a
		{
			get
			{
				return this.f000168;
			}
		}

		// Token: 0x17000345 RID: 837
		// (get) Token: 0x06000BEF RID: 3055 RVA: 0x00031DA0 File Offset: 0x0002FFA0
		internal DateTime p00003b
		{
			get
			{
				return this.f000169;
			}
		}

		// Token: 0x17000346 RID: 838
		// (get) Token: 0x06000BF0 RID: 3056 RVA: 0x00031DA8 File Offset: 0x0002FFA8
		internal DateTime p00003c
		{
			get
			{
				return this.f00016a;
			}
		}

		// Token: 0x06000BF1 RID: 3057 RVA: 0x00031DB0 File Offset: 0x0002FFB0
		internal void m000121(XmlDocument p0)
		{
			XmlElement documentElement = p0.DocumentElement;
			XmlElement p = c000077.m00012b(documentElement, "Data");
			XmlElement p2 = c000077.m00012b(documentElement, "Signature");
			c000077.m000123(p, p2);
			XmlElement xmlElement = c000077.m00012b(p, "Products");
			XmlNodeList elementsByTagName = xmlElement.GetElementsByTagName("Product");
			this.f000166 = new string[elementsByTagName.Count];
			for (int i = 0; i < elementsByTagName.Count; i++)
			{
				this.f000166[i] = c000077.m000122(elementsByTagName[i].InnerText);
			}
			string text = c000077.m000129(p, "EditionType");
			if (text.Equals(string.Intern("Professional")))
			{
				this.f000167 = enum000076.f000163;
			}
			else
			{
				if (!text.Equals(string.Intern("Enterprise")))
				{
					throw new InvalidOperationException(string.Intern("Invalid edition type."));
				}
				this.f000167 = enum000076.f000164;
			}
			this.f000168 = c000077.m000129(p, "SerialNumber");
			this.f000169 = c000077.m00012a(p, "SubscriptionExpiry");
			this.f00016a = c000077.m00012a(p, string.Intern("LicenseExpiry"));
		}

		// Token: 0x06000BF2 RID: 3058 RVA: 0x00031ED8 File Offset: 0x000300D8
		private static string m000122(string p0)
		{
			for (int i = 0; i < c000077.f00016e.Length; i++)
			{
				if (p0.Equals(c000077.f00016e[i].f000ac5))
				{
					return c000077.f00016e[i].f000ac6;
				}
			}
			return p0;
		}

		// Token: 0x06000BF3 RID: 3059 RVA: 0x00031F24 File Offset: 0x00030124
		internal void m000121(string p0)
		{
			switch (0)
			{
			case 0:
			{
				string text = string.Intern("Professional");
				break;
			}
			case 1:
			{
				string text = string.Intern("Enterprise");
				break;
			}
			default:
				throw new InvalidOperationException(string.Intern("Invalid edition type."));
			}
			switch (0)
			{
			case 0:
			{
				string text2 = string.Intern("Professional");
				break;
			}
			case 1:
			{
				string text2 = string.Intern("Enterprise");
				break;
			}
			default:
				throw new InvalidOperationException(string.Intern("Invalid edition type."));
			}
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.Load(p0);
			this.m000121(xmlDocument);
		}

		// Token: 0x06000BF4 RID: 3060 RVA: 0x00031FDC File Offset: 0x000301DC
		private static void m000123(XmlNode p0, XmlNode p1)
		{
			switch (0)
			{
			case 0:
			{
				string text = string.Intern("Professional");
				break;
			}
			case 1:
			{
				string text = string.Intern("Enterprise");
				break;
			}
			default:
				throw new InvalidOperationException(string.Intern("Invalid edition type."));
			}
			switch (0)
			{
			case 0:
			{
				string text2 = string.Intern("Professional");
				break;
			}
			case 1:
			{
				string text2 = string.Intern("Enterprise");
				break;
			}
			default:
				throw new InvalidOperationException(string.Intern("Invalid edition type."));
			}
			string s = (p0 != null) ? p0.OuterXml : "";
			byte[] bytes = Encoding.Unicode.GetBytes(s);
			string s2 = (p1 != null) ? p1.InnerText : "";
			byte[] p2 = Convert.FromBase64String(s2);
			string s3 = string.Intern("0nRuwNEddXwLfXB7pw66G71MS93gW8mNzJ7vuh3Sf4VAEOBfpxtHLCotymv1PoeukxYe31K441Ivq0Pkvx1yZZG4O1KCv3Omdbs7uqzUB4xXHlOub4VsTODzDJ5MWHqlRCB1HHcGjlyT2sVGiovLt0Grvqw5+QXBuinoBY0suX0=");
			string s4 = "AQAB";
			byte[] modulus = Convert.FromBase64String(s3);
			byte[] exponent = Convert.FromBase64String(s4);
			c00007a c00007a = new c00007a(modulus, exponent);
			c00007a.m000123(bytes, p2);
		}

		// Token: 0x06000BF5 RID: 3061 RVA: 0x000320F4 File Offset: 0x000302F4
		private static Stream m000124(string p0, Assembly p1)
		{
			if (File.Exists(p0))
			{
				return File.OpenRead(p0);
			}
			string path = c000077.m000125(p0, Assembly.GetExecutingAssembly());
			if (File.Exists(path))
			{
				return File.OpenRead(path);
			}
			path = c000077.m000125(p0, p1);
			if (File.Exists(path))
			{
				return File.OpenRead(path);
			}
			Assembly entryAssembly = Assembly.GetEntryAssembly();
			if (entryAssembly != null)
			{
				path = c000077.m000125(p0, entryAssembly);
				if (File.Exists(path))
				{
					return File.OpenRead(path);
				}
			}
			Stream stream = c000077.m000127(p1, p0);
			if (stream != null)
			{
				return stream;
			}
			throw new FileNotFoundException(string.Format(string.Intern("Cannot find license '{0}'."), p0));
		}

		// Token: 0x06000BF6 RID: 3062 RVA: 0x00032188 File Offset: 0x00030388
		internal static string m000125(string p0, Assembly p1)
		{
			return Path.Combine(c000077.m000126(p1), p0);
		}

		// Token: 0x06000BF7 RID: 3063 RVA: 0x00032198 File Offset: 0x00030398
		private static string m000126(Assembly p0)
		{
			Uri uri = new Uri(p0.CodeBase);
			return Path.GetDirectoryName(uri.LocalPath);
		}

		// Token: 0x06000BF8 RID: 3064 RVA: 0x000321BC File Offset: 0x000303BC
		private static Stream m000127(Assembly p0, string p1)
		{
			string[] manifestResourceNames = p0.GetManifestResourceNames();
			foreach (string text in manifestResourceNames)
			{
				if (text.IndexOf(p1) != -1)
				{
					return p0.GetManifestResourceStream(text);
				}
			}
			return null;
		}

		// Token: 0x06000BF9 RID: 3065 RVA: 0x00032200 File Offset: 0x00030400
		private static void m000128()
		{
			Stream stream = c000077.m000127(Assembly.GetExecutingAssembly(), string.Intern("Aspose.License.BlackList"));
			if (stream == null)
			{
				throw new InvalidOperationException(string.Intern("Cannot find black listed licenses resource. Please report this error to Aspose."));
			}
			try
			{
				XmlDocument xmlDocument = new XmlDocument();
				xmlDocument.Load(stream);
				XmlElement documentElement = xmlDocument.DocumentElement;
				XmlElement xmlElement = c000077.m00012b(documentElement, "Data");
				XmlNode p = c000077.m00012b(documentElement, "Signature");
				c000077.m000123(xmlElement, p);
				c000077.f00016d = new ArrayList();
				XmlNodeList elementsByTagName = xmlElement.GetElementsByTagName("SN");
				for (int i = 0; i < elementsByTagName.Count; i++)
				{
					c000077.f00016d.Add(elementsByTagName[i].InnerText);
				}
			}
			finally
			{
				stream.Close();
			}
		}

		// Token: 0x06000BFA RID: 3066 RVA: 0x000322D0 File Offset: 0x000304D0
		private static string m000129(XmlElement p0, string p1)
		{
			XmlElement xmlElement = c000077.m00012b(p0, p1);
			if (xmlElement == null)
			{
				return "";
			}
			return xmlElement.InnerText;
		}

		// Token: 0x06000BFB RID: 3067 RVA: 0x000322F4 File Offset: 0x000304F4
		private static DateTime m00012a(XmlElement p0, string p1)
		{
			string text = c000077.m000129(p0, p1);
			if (!text.Equals(""))
			{
				return DateTime.ParseExact(text, string.Intern("yyyyMMdd"), CultureInfo.InvariantCulture);
			}
			return DateTime.MaxValue;
		}

		// Token: 0x06000BFC RID: 3068 RVA: 0x00032334 File Offset: 0x00030534
		private static XmlElement m00012b(XmlElement p0, string p1)
		{
			XmlNodeList elementsByTagName = p0.GetElementsByTagName(p1);
			if (elementsByTagName.Count <= 0)
			{
				return null;
			}
			return (XmlElement)elementsByTagName[0];
		}

		// Token: 0x04000A39 RID: 2617
		private const string f000165 = "Aspose.";

		// Token: 0x04000A3A RID: 2618
		private string[] f000166;

		// Token: 0x04000A3B RID: 2619
		private enum000076 f000167;

		// Token: 0x04000A3C RID: 2620
		private string f000168;

		// Token: 0x04000A3D RID: 2621
		private DateTime f000169;

		// Token: 0x04000A3E RID: 2622
		private DateTime f00016a;

		// Token: 0x04000A3F RID: 2623
		private enum000078 f00016b;

		// Token: 0x04000A40 RID: 2624
		private static c000077 f00016c;

		// Token: 0x04000A41 RID: 2625
		private static ArrayList f00016d;

		// Token: 0x04000A42 RID: 2626
		private static c000077.c000203[] f00016e = new c000077.c000203[]
		{
			new c000077.c000203(string.Intern("Aspose.Word"), string.Intern("Aspose.Words")),
			new c000077.c000203(string.Intern("Aspose.Excel"), string.Intern("Aspose.Cells")),
			new c000077.c000203(string.Intern("Aspose.Excel.Web"), string.Intern("Aspose.Grid")),
			new c000077.c000203(string.Intern("Aspose.PowerPoint"), string.Intern("Aspose.Slides")),
			new c000077.c000203(string.Intern("Aspose.Project"), string.Intern("Aspose.Tasks"))
		};

		// Token: 0x02000147 RID: 327
		private struct c000203
		{
			// Token: 0x06000BFD RID: 3069 RVA: 0x00032360 File Offset: 0x00030560
			internal c000203(string oldName, string newName)
			{
				this.f000ac5 = oldName;
				this.f000ac6 = newName;
			}

			// Token: 0x04000A43 RID: 2627
			internal string f000ac5;

			// Token: 0x04000A44 RID: 2628
			internal string f000ac6;
		}
	}
}
