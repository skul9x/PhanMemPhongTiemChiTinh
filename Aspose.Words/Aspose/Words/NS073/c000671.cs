using System;
using System.Collections;
using System.Collections.Specialized;
using System.Drawing;
using System.IO;
using System.Text;
using Aspose.Words.NS013;
using Microsoft.Win32;

namespace Aspose.Words.NS073
{
	// Token: 0x020005FA RID: 1530
	internal class c000671
	{
		// Token: 0x06003AA2 RID: 15010 RVA: 0x00138F10 File Offset: 0x00137110
		static c000671()
		{
			c000671.f001d01 = "C:\\Windows\\Fonts";
		}

		// Token: 0x06003AA4 RID: 15012 RVA: 0x00138FE0 File Offset: 0x001371E0
		internal static c00066d m00115e(string p0, FontStyle p1, bool p2)
		{
			c00067b c00067b;
			lock (c000671.f001d04.SyncRoot)
			{
				c00067b = (c00067b)c000671.f001d04[p0];
			}
			if (c00067b == null)
			{
				c00067b = c000671.m0011d8(p0);
				lock (c000671.f001d04.SyncRoot)
				{
					c000671.f001d04[p0] = c00067b;
				}
			}
			return c00067b.m00115e(p1, p2);
		}

		// Token: 0x06003AA5 RID: 15013 RVA: 0x0013906C File Offset: 0x0013726C
		internal static c00066d m000694(string p0, FontStyle p1, bool p2)
		{
			c00066d c00066d = c000671.m00115e(p0, p1, p2);
			if (c00066d == null)
			{
				c00066d = c000671.m00115e("Times New Roman", p1, p2);
			}
			if (c00066d == null)
			{
				throw new InvalidOperationException(string.Format("Cannot find the required font. Name:\"{0}\", Style:{1}, IsExactStyle:{2}.", p0, p1, p2));
			}
			return c00066d;
		}

		// Token: 0x06003AA6 RID: 15014 RVA: 0x001390B4 File Offset: 0x001372B4
		internal c00066d m00001a(string p0)
		{
			c00066d result;
			using (Stream stream = File.OpenRead(p0))
			{
				c00066d c00066d = this.m00001a(stream);
				if (c00066d != null)
				{
					c00066d.p00052f = p0;
				}
				result = c00066d;
			}
			return result;
		}

		// Token: 0x06003AA7 RID: 15015 RVA: 0x001390FC File Offset: 0x001372FC
		internal c00066d m00001a(Stream p0)
		{
			this.f000053 = new c000194(p0);
			if (!this.m0011d9())
			{
				return null;
			}
			this.m0011da();
			this.m0011dd();
			this.m0011de();
			this.m0011db();
			this.m0011dc();
			this.m0011df();
			this.m0011e0();
			return this.m0011e1();
		}

		// Token: 0x06003AA8 RID: 15016 RVA: 0x00139150 File Offset: 0x00137350
		internal string m0011d5(string p0)
		{
			string result;
			using (Stream stream = File.OpenRead(p0))
			{
				this.f000053 = new c000194(stream);
				if (!this.m0011d9())
				{
					result = null;
				}
				else
				{
					this.m0011da();
					this.m0011dd();
					result = this.m0011e6(enum00067d.f001d6c);
				}
			}
			return result;
		}

		// Token: 0x06003AA9 RID: 15017 RVA: 0x001391B0 File Offset: 0x001373B0
		internal void m0011d6(c00066d p0, c00002f p1, c00002f p2, Stream p3, bool p4)
		{
			if (p0 == null)
			{
				throw new ArgumentNullException("font");
			}
			if (p2 == null)
			{
				throw new ArgumentNullException("usedGlyphs");
			}
			if (p3 == null)
			{
				throw new ArgumentNullException("dstStream");
			}
			using (Stream stream = File.OpenRead(p0.p00052f))
			{
				this.f000053 = new c000194(stream);
				if (!this.m0011d9())
				{
					throw new InvalidOperationException("The font is not recognized as a true type font.");
				}
				this.m0011da();
				this.m0011db();
				this.m0011dc();
				this.m0011df();
				if (p4)
				{
					this.m0011e0();
					this.m0011d7();
				}
				bool isLocaShort = this.f001cf8.f001d0f == 0;
				c00067e c00067e = new c00067e(this.f000053, isLocaShort, this.f001cfc);
				ushort num = (ushort)c00067e.m0011fd(this.m0011e3("loca"), this.m0011e3("glyf"), p2);
				if ((int)num != p2.p000006)
				{
					throw new InvalidOperationException("Unexpected used glyphs count!");
				}
				this.f001cfe = c00067e.p000543;
				this.f001cff = c00067e.p000544;
				this.f001d00 = c00067e.p000545;
				this.f001cfa.f001d11 = num;
				this.f001cf9.f001f90 = num;
				if (p4)
				{
					this.f001bd8.m0011f4(p1);
					this.f001cfd.m0011f4(p2);
				}
				this.f0000c2 = new c0002f8(p3);
				int num2 = this.m0011e7(p4);
				this.f0000c2.p000110.Position = (long)num2;
				this.m0011e9(p4);
				this.f0000c2.p000110.Position = 0L;
				this.m0011e7(p4);
			}
		}

		// Token: 0x06003AAA RID: 15018 RVA: 0x00139360 File Offset: 0x00137560
		private void m0011d7()
		{
			this.m0011e2("post");
			this.f001cfd = new c00067a(this.f000053);
		}

		// Token: 0x06003AAB RID: 15019 RVA: 0x00139380 File Offset: 0x00137580
		internal static c00067b m0011d8(string p0)
		{
			c00067b c00067b = new c00067b(p0);
			string value = p0.ToLower();
			foreach (object obj in c000671.p000542)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				string text = (string)dictionaryEntry.Key;
				bool flag = text.IndexOf(value) >= 0;
				if (flag)
				{
					string text2 = (string)dictionaryEntry.Value;
					string extension = Path.GetExtension(text2);
					if (c0001c3.m000666(extension, ".ttf") || c0001c3.m000666(extension, ".otf"))
					{
						c000671 c = new c000671();
						c00066d c00066d = c.m00001a(text2);
						if (p0 == "SimSun" && c00066d.p00052b == "SimSun-ExtB")
						{
							c00066d.p00052b = "SimSun";
						}
						if (c00066d.p00052b == p0)
						{
							c00067b.m000063(c00066d);
						}
					}
				}
			}
			return c00067b;
		}

		// Token: 0x06003AAC RID: 15020 RVA: 0x00139498 File Offset: 0x00137698
		private bool m0011d9()
		{
			int num = this.f000053.m00053d();
			if (num != 65536 && num != 1330926671)
			{
				return false;
			}
			this.f001cf7 = new c00028d();
			int num2 = (int)this.f000053.m000540();
			this.f000053.m000540();
			this.f000053.m000540();
			this.f000053.m000540();
			for (int i = 0; i < num2; i++)
			{
				c00067c c00067c = new c00067c(this.f000053);
				this.f001cf7.Add(c00067c.f000034, c00067c);
			}
			return true;
		}

		// Token: 0x06003AAD RID: 15021 RVA: 0x0013952C File Offset: 0x0013772C
		private void m0011da()
		{
			this.m0011e2("head");
			this.f001cf8 = new c000672(this.f000053);
		}

		// Token: 0x06003AAE RID: 15022 RVA: 0x0013954C File Offset: 0x0013774C
		private void m0011db()
		{
			this.m0011e2("hhea");
			this.f001cf9 = new c000673(this.f000053);
		}

		// Token: 0x06003AAF RID: 15023 RVA: 0x0013956C File Offset: 0x0013776C
		private void m0011dc()
		{
			this.m0011e2("maxp");
			this.f001cfa = new c000675(this.f000053);
		}

		// Token: 0x06003AB0 RID: 15024 RVA: 0x0013958C File Offset: 0x0013778C
		private void m0011dd()
		{
			this.m0011e2("name");
			int num = (int)this.f000053.p000110.Position;
			ushort num2 = this.f000053.m000540();
			if (num2 != 0)
			{
				throw new NotSupportedException(string.Intern("Unknown name table format."));
			}
			ushort num3 = this.f000053.m000540();
			ushort num4 = this.f000053.m000540();
			this.f000038 = new Hashtable();
			for (int i = 0; i < (int)num3; i++)
			{
				ushort num5 = this.f000053.m000540();
				ushort num6 = this.f000053.m000540();
				ushort num7 = this.f000053.m000540();
				ushort num8 = this.f000053.m000540();
				ushort p = this.f000053.m000540();
				ushort num9 = this.f000053.m000540();
				if (num5 == 3 && (num6 == 1 || num6 == 0) && num7 == 1033)
				{
					int num10 = (int)this.f000053.p000110.Position;
					this.f000053.p000110.Position = (long)(num + (int)num4 + (int)num9);
					byte[] bytes = this.f000053.m000542((int)p);
					this.f000038[(int)num8] = Encoding.BigEndianUnicode.GetString(bytes);
					this.f000053.p000110.Position = (long)num10;
				}
			}
		}

		// Token: 0x06003AB1 RID: 15025 RVA: 0x001396E4 File Offset: 0x001378E4
		private void m0011de()
		{
			this.m0011e2("OS/2");
			this.f001cfb = new c000676(this.f000053);
		}

		// Token: 0x06003AB2 RID: 15026 RVA: 0x00139704 File Offset: 0x00137904
		private void m0011df()
		{
			if (this.f001cf9 == null)
			{
				throw new InvalidOperationException(string.Intern("Need to read horizontal header first."));
			}
			if (this.f001cfa == null)
			{
				throw new InvalidOperationException(string.Intern("Need to read maximum profile first."));
			}
			this.m0011e2("hmtx");
			this.f001cfc = new c000677(this.f000053, (int)this.f001cf9.f001f90, (int)this.f001cfa.f001d11);
		}

		// Token: 0x06003AB3 RID: 15027 RVA: 0x00139778 File Offset: 0x00137978
		private void m0011e0()
		{
			this.m0011e2("cmap");
			this.f001bd8 = new c000679(this.f000053);
		}

		// Token: 0x06003AB4 RID: 15028 RVA: 0x00139798 File Offset: 0x00137998
		private c00066d m0011e1()
		{
			c00066d c00066d = new c00066d();
			c00066d.p000531 = (int)this.f001cf8.f001d0b;
			c00066d.p000538 = (int)this.f001cf8.f0007e0;
			c00066d.p000539 = (int)this.f001cf8.f0007e2;
			c00066d.p00053a = (int)this.f001cf8.f0007e1;
			c00066d.p00053b = (int)this.f001cf8.f0007e3;
			c00066d.p00052b = this.m0011e6(enum00067d.f001d69);
			c00066d.p00052c = this.m0011e6(enum00067d.f001d6a);
			c00066d.p00052d = this.m0011e6(enum00067d.f001d6c);
			c00066d.p00052e = this.m000a76(enum00067d.f001d6d);
			c00066d.p000140 = (int)this.f001cf9.f001f81;
			c00066d.p000141 = (int)Math.Abs(this.f001cf9.f001f82);
			c00066d.p00013f = c00066d.p000140 + c00066d.p000141 + (int)this.f001cf9.f001f83;
			c00066d.p000508 = (float)(-(float)Math.Atan2((double)this.f001cf9.f001f89, (double)this.f001cf9.f001f88) * 180.0 / 3.141592653589793);
			c00066d.p000532 = (int)this.f001cfb.f001d2b;
			c00066d.p000537 = (int)this.f001cfb.f001d2c;
			c00066d.p000535 = (int)this.f001cfb.f001d24;
			c00066d.p000536 = (int)this.f001cfb.f001d26;
			c00066d.p000533 = (int)this.f001cfb.f001d28;
			c00066d.p000534 = (int)this.f001cfb.f001d2a;
			c00066d.p0000ce = this.f001cfb.p0000ce;
			c00066d.p000506 = (int)this.f001cfb.f001d3f;
			c00066d.p000530 = this.f001bd8.m0011f3(this.f001cfc);
			return c00066d;
		}

		// Token: 0x06003AB5 RID: 15029 RVA: 0x00139954 File Offset: 0x00137B54
		private void m0011e2(string p0)
		{
			c00067c c00067c = this.m0011e3(p0);
			this.f000053.p000110.Position = (long)c00067c.f0000e0;
		}

		// Token: 0x06003AB6 RID: 15030 RVA: 0x00139980 File Offset: 0x00137B80
		internal c00067c m0011e3(string p0)
		{
			c00067c c00067c = this.m0011e4(p0);
			if (c00067c == null)
			{
				throw new InvalidOperationException(string.Format(string.Intern("Cannot find table '{0}' in the font file."), p0));
			}
			return c00067c;
		}

		// Token: 0x06003AB7 RID: 15031 RVA: 0x001399B4 File Offset: 0x00137BB4
		internal c00067c m0011e4(string p0)
		{
			return (c00067c)this.f001cf7[p0];
		}

		// Token: 0x06003AB8 RID: 15032 RVA: 0x001399C8 File Offset: 0x00137BC8
		internal byte[] m0011e5(string p0)
		{
			c00067c c00067c = this.m0011e3(p0);
			this.f000053.p000110.Position = (long)c00067c.f0000e0;
			return this.f000053.m000542(c00067c.f000eca);
		}

		// Token: 0x06003AB9 RID: 15033 RVA: 0x00139A08 File Offset: 0x00137C08
		private string m000a76(enum00067d p0)
		{
			return (string)this.f000038[(int)p0];
		}

		// Token: 0x06003ABA RID: 15034 RVA: 0x00139A20 File Offset: 0x00137C20
		private string m0011e6(enum00067d p0)
		{
			string text = this.m000a76(p0);
			if (text == null)
			{
				throw new InvalidOperationException(string.Intern("Requested a name string that is not present in the font."));
			}
			return text;
		}

		// Token: 0x06003ABB RID: 15035 RVA: 0x00139A4C File Offset: 0x00137C4C
		private int m0011e7(bool p0)
		{
			this.f0000c2.m0000a9(65536);
			ArrayList arrayList = new ArrayList();
			this.m0011e8(c000671.f001d05, arrayList);
			if (p0)
			{
				this.m0011e8(c000671.f001d06, arrayList);
			}
			this.f0000c2.m000991((ushort)arrayList.Count);
			int num = c000671.f001d07[arrayList.Count];
			int num2 = (1 << num) * 16;
			this.f0000c2.m000991((ushort)num2);
			this.f0000c2.m000991((ushort)num);
			int num3 = arrayList.Count * 16 - num2;
			this.f0000c2.m000991((ushort)num3);
			int result = (int)this.f0000c2.p000110.Position + arrayList.Count * 16;
			foreach (object obj in arrayList)
			{
				c00067c c00067c = (c00067c)obj;
				c00067c.m000006(this.f0000c2);
			}
			return result;
		}

		// Token: 0x06003ABC RID: 15036 RVA: 0x00139B5C File Offset: 0x00137D5C
		private void m0011e8(string[] p0, ArrayList p1)
		{
			foreach (string p2 in p0)
			{
				c00067c c00067c = this.m0011e4(p2);
				if (c00067c != null)
				{
					p1.Add(c00067c);
				}
			}
		}

		// Token: 0x06003ABD RID: 15037 RVA: 0x00139B90 File Offset: 0x00137D90
		private void m0011e9(bool p0)
		{
			this.m0011eb("head");
			this.m0011ea("hhea", this.f001cf9.m0006ad());
			this.m0011ea("maxp", this.f001cfa.m0006ad());
			this.m0011ea("hmtx", this.f001d00);
			this.m0011eb("fpgm");
			this.m0011eb("prep");
			this.m0011eb("cvt ");
			this.m0011ea("loca", this.f001cfe);
			this.m0011ea("glyf", this.f001cff);
			if (p0)
			{
				this.m0011eb("OS/2");
				this.m0011eb("name");
				this.m0011ea("cmap", this.f001bd8.m0006ad());
				this.m0011ea("post", this.f001cfd.m0006ad());
			}
		}

		// Token: 0x06003ABE RID: 15038 RVA: 0x00139C70 File Offset: 0x00137E70
		private void m0011ea(string p0, MemoryStream p1)
		{
			c00067c c00067c = this.m0011e3(p0);
			c00067c.f0000e0 = (int)this.f0000c2.p000110.Position;
			this.f0000c2.m000992(p1.GetBuffer(), 0, (int)p1.Length);
			c00067c.f001d67 = c00067c.m0011fc(p1.GetBuffer(), 0, (int)p1.Length);
			c00067c.f000eca = (int)p1.Length;
			this.m0011ec();
		}

		// Token: 0x06003ABF RID: 15039 RVA: 0x00139CE4 File Offset: 0x00137EE4
		private void m0011eb(string p0)
		{
			c00067c c00067c = this.m0011e4(p0);
			if (c00067c == null)
			{
				return;
			}
			this.f000053.p000110.Position = (long)c00067c.f0000e0;
			byte[] array = this.f000053.m000542(c00067c.f000eca);
			c00067c.f0000e0 = (int)this.f0000c2.p000110.Position;
			this.f0000c2.m000992(array, 0, array.Length);
			this.m0011ec();
		}

		// Token: 0x06003AC0 RID: 15040 RVA: 0x00139D54 File Offset: 0x00137F54
		private void m0011ec()
		{
			c0001c3.m000642(this.f0000c2.p000110, 4);
		}

		// Token: 0x17000D77 RID: 3447
		// (get) Token: 0x06003AC1 RID: 15041 RVA: 0x00139D68 File Offset: 0x00137F68
		// (set) Token: 0x06003AC2 RID: 15042 RVA: 0x00139D70 File Offset: 0x00137F70
		public static string p000541
		{
			get
			{
				return c000671.f001d01;
			}
			set
			{
				if (!c0001c3.m00064e(value) || !Directory.Exists(value))
				{
					throw new ArgumentException("The fonts directory must exist and be accessible.");
				}
				if (value == c000671.f001d01)
				{
					return;
				}
				lock (c000671.f001d03)
				{
					c000671.f001d01 = value;
					c000671.f001d02 = null;
				}
			}
		}

		// Token: 0x17000D78 RID: 3448
		// (get) Token: 0x06003AC3 RID: 15043 RVA: 0x00139DD8 File Offset: 0x00137FD8
		private static Hashtable p000542
		{
			get
			{
				if (c000671.f001d02 == null)
				{
					lock (c000671.f001d03)
					{
						if (c000671.f001d02 == null)
						{
							c000671.f001d02 = c000671.m0011ed(c000671.f001d01);
						}
					}
				}
				return c000671.f001d02;
			}
		}

		// Token: 0x06003AC4 RID: 15044 RVA: 0x00139E2C File Offset: 0x0013802C
		private static Hashtable m0011ed(string p0)
		{
			Hashtable hashtable = CollectionsUtil.CreateCaseInsensitiveHashtable();
			c000671.m0011ee(p0, hashtable);
			c000671.m0011ef(hashtable);
			Hashtable hashtable2 = CollectionsUtil.CreateCaseInsensitiveHashtable();
			c000671 c = new c000671();
			foreach (object obj in hashtable.Keys)
			{
				string text = (string)obj;
				string text2 = c.m0011d5(text);
				if (c0001c3.m00064e(text2))
				{
					hashtable2[text2.ToLower()] = text;
				}
			}
			return hashtable2;
		}

		// Token: 0x06003AC5 RID: 15045 RVA: 0x00139EC8 File Offset: 0x001380C8
		private static void m0011ee(string p0, Hashtable p1)
		{
			string[] files = Directory.GetFiles(p0, "*.ttf");
			foreach (string text in files)
			{
				p1[text] = text;
			}
		}

		// Token: 0x06003AC6 RID: 15046 RVA: 0x00139F00 File Offset: 0x00138100
		private static void m0011ef(Hashtable p0)
		{
			string path = "C:\\Windows\\Fonts";
			using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion\\Fonts", false))
			{
				if (registryKey != null)
				{
					string[] valueNames = registryKey.GetValueNames();
					foreach (string name in valueNames)
					{
						string text = (string)registryKey.GetValue(name);
						if (!Path.IsPathRooted(text))
						{
							text = Path.Combine(path, text);
						}
						p0[text] = text;
					}
				}
			}
		}

		// Token: 0x06003AC7 RID: 15047 RVA: 0x00139F90 File Offset: 0x00138190
		private static string m0011f0()
		{
			string directoryName = Path.GetDirectoryName(Environment.SystemDirectory);
			return Path.Combine(directoryName, "Fonts");
		}

		// Token: 0x04002A43 RID: 10819
		private const string f001cf6 = "Times New Roman";

		// Token: 0x04002A44 RID: 10820
		private c000194 f000053;

		// Token: 0x04002A45 RID: 10821
		private c00028d f001cf7;

		// Token: 0x04002A46 RID: 10822
		private c000672 f001cf8;

		// Token: 0x04002A47 RID: 10823
		private c000673 f001cf9;

		// Token: 0x04002A48 RID: 10824
		private c000675 f001cfa;

		// Token: 0x04002A49 RID: 10825
		private Hashtable f000038;

		// Token: 0x04002A4A RID: 10826
		private c000676 f001cfb;

		// Token: 0x04002A4B RID: 10827
		private c000677 f001cfc;

		// Token: 0x04002A4C RID: 10828
		private c000679 f001bd8;

		// Token: 0x04002A4D RID: 10829
		private c00067a f001cfd;

		// Token: 0x04002A4E RID: 10830
		private c0002f8 f0000c2;

		// Token: 0x04002A4F RID: 10831
		private MemoryStream f001cfe;

		// Token: 0x04002A50 RID: 10832
		private MemoryStream f001cff;

		// Token: 0x04002A51 RID: 10833
		private MemoryStream f001d00;

		// Token: 0x04002A52 RID: 10834
		private static string f001d01;

		// Token: 0x04002A53 RID: 10835
		private static Hashtable f001d02;

		// Token: 0x04002A54 RID: 10836
		private static readonly object f001d03 = new object();

		// Token: 0x04002A55 RID: 10837
		private static readonly Hashtable f001d04 = CollectionsUtil.CreateCaseInsensitiveHashtable();

		// Token: 0x04002A56 RID: 10838
		private static readonly string[] f001d05 = new string[]
		{
			"head",
			"hhea",
			"maxp",
			"hmtx",
			"fpgm",
			"prep",
			"cvt ",
			"loca",
			"glyf"
		};

		// Token: 0x04002A57 RID: 10839
		private static readonly string[] f001d06 = new string[]
		{
			"OS/2",
			"name",
			"cmap",
			"post"
		};

		// Token: 0x04002A58 RID: 10840
		private static readonly int[] f001d07 = new int[]
		{
			0,
			0,
			1,
			1,
			2,
			2,
			2,
			2,
			3,
			3,
			3,
			3,
			3,
			3,
			3,
			3,
			4,
			4,
			4,
			4,
			4
		};
	}
}
