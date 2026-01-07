using System;
using System.Collections;
using System.Collections.Specialized;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.XPath;

namespace Aspose.Words.NS051
{
	// Token: 0x0200042A RID: 1066
	internal class c0003d4 : IXPathNavigable
	{
		// Token: 0x0600266C RID: 9836 RVA: 0x000D3788 File Offset: 0x000D1988
		static c0003d4()
		{
			c0003d4.f001500.Add("li", new c0003d4.c0003d6(new string[]
			{
				"li"
			}, new string[]
			{
				"ol",
				"ul"
			}));
			c0003d4.c0003d6 value = new c0003d4.c0003d6(new string[]
			{
				"dt",
				"dd"
			}, null);
			c0003d4.f001500.Add("dt", value);
			c0003d4.f001500.Add("dd", value);
			c0003d4.f001500.Add("tr", new c0003d4.c0003d6(new string[]
			{
				"tr"
			}, new string[]
			{
				"table"
			}));
			c0003d4.c0003d6 value2 = new c0003d4.c0003d6(new string[]
			{
				"th",
				"td"
			}, new string[]
			{
				"tr",
				"table"
			});
			c0003d4.f001500.Add("th", value2);
			c0003d4.f001500.Add("td", value2);
			c0003d4.c0003d6 value3 = new c0003d4.c0003d6(new string[]
			{
				"thead",
				"tfoot",
				"tbody",
				"tr"
			}, new string[]
			{
				"table"
			});
			c0003d4.f001500.Add("thead", value3);
			c0003d4.f001500.Add("tfoot", value3);
			c0003d4.f001500.Add("tbody", value3);
			c0003d4.f001500.Add("body", new c0003d4.c0003d6(new string[]
			{
				"head"
			}, null));
		}

		// Token: 0x0600266D RID: 9837 RVA: 0x000D397C File Offset: 0x000D1B7C
		internal c0003d4()
		{
			this.f0014f1 = this.m000b7e(enum0003d1.f000ade, 0);
		}

		// Token: 0x1700083B RID: 2107
		// (get) Token: 0x0600266E RID: 9838 RVA: 0x000D39CC File Offset: 0x000D1BCC
		internal string p0002b4
		{
			get
			{
				return this.f0014f3;
			}
		}

		// Token: 0x1700083C RID: 2108
		// (get) Token: 0x0600266F RID: 9839 RVA: 0x000D39D4 File Offset: 0x000D1BD4
		internal int p0002b5
		{
			get
			{
				return this.f0014f4;
			}
		}

		// Token: 0x1700083D RID: 2109
		// (get) Token: 0x06002670 RID: 9840 RVA: 0x000D39DC File Offset: 0x000D1BDC
		internal ArrayList p0002b6
		{
			get
			{
				return this.f0014fc;
			}
		}

		// Token: 0x1700083E RID: 2110
		// (get) Token: 0x06002671 RID: 9841 RVA: 0x000D39E4 File Offset: 0x000D1BE4
		internal Encoding p0002b7
		{
			get
			{
				return this.f0014ff;
			}
		}

		// Token: 0x06002672 RID: 9842 RVA: 0x000D39EC File Offset: 0x000D1BEC
		internal c0003d3 m000b94()
		{
			if (!this.f0014f1.p0002b1)
			{
				return null;
			}
			foreach (object obj in this.f0014f1.f0014d9)
			{
				c0003d3 c0003d = (c0003d3)obj;
				if (c0003d.p0000a1 == "?xml")
				{
					return c0003d;
				}
			}
			return null;
		}

		// Token: 0x06002673 RID: 9843 RVA: 0x000D3A6C File Offset: 0x000D1C6C
		internal static string m000b95(string p0)
		{
			if (p0 == null)
			{
				throw new ArgumentNullException("html");
			}
			Regex regex = new Regex("&(?!(amp;)|(lt;)|(gt;)|(quot;))", RegexOptions.IgnoreCase);
			return regex.Replace(p0, "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("\"", "&quot;");
		}

		// Token: 0x06002674 RID: 9844 RVA: 0x000D3ACC File Offset: 0x000D1CCC
		internal void m0006be(Stream p0, Encoding p1)
		{
			this.m0006be(new StreamReader(p0, p1));
		}

		// Token: 0x06002675 RID: 9845 RVA: 0x000D3ADC File Offset: 0x000D1CDC
		internal void m0006be(string p0)
		{
			if (p0 == null)
			{
				throw new ArgumentNullException("path");
			}
			using (StreamReader streamReader = new StreamReader(p0))
			{
				this.m0006be(streamReader);
			}
		}

		// Token: 0x06002676 RID: 9846 RVA: 0x000D3B24 File Offset: 0x000D1D24
		internal void m000b96(string p0)
		{
			if (p0 == null)
			{
				throw new ArgumentNullException("html");
			}
			using (StringReader stringReader = new StringReader(p0))
			{
				this.m0006be(stringReader);
			}
		}

		// Token: 0x06002677 RID: 9847 RVA: 0x000D3B6C File Offset: 0x000D1D6C
		internal void m0006be(TextReader p0)
		{
			if (p0 == null)
			{
				throw new ArgumentNullException("reader");
			}
			if (this.f001501)
			{
				this.f0014ee = new Hashtable();
			}
			else
			{
				this.f0014ee = null;
			}
			if (this.f001502)
			{
				this.f0014f0 = CollectionsUtil.CreateCaseInsensitiveHashtable();
			}
			else
			{
				this.f0014f0 = null;
			}
			this.f0014f2 = p0.ReadToEnd();
			this.f0014f1 = this.m000b7e(enum0003d1.f000ade, 0);
			this.m000171();
			if (this.f001501)
			{
				foreach (object obj in this.f0014ee.Values)
				{
					c0003d3 c0003d = (c0003d3)obj;
					if (c0003d.f0014e4)
					{
						string text;
						if (this.f001508)
						{
							text = c0003d.p0002a6;
							if (text.Length > this.f00150b)
							{
								text = text.Substring(0, this.f00150b);
							}
						}
						else
						{
							text = string.Empty;
						}
						this.m000b9e(enum0003d2.f0014cb, c0003d.f0014db, c0003d.f0014dc, c0003d.f0014dd, text, string.Intern("End tag </") + c0003d.p0000a1 + string.Intern("> was not found"));
					}
				}
				this.f0014ee.Clear();
			}
		}

		// Token: 0x06002678 RID: 9848 RVA: 0x000D3CC0 File Offset: 0x000D1EC0
		internal void m00024e(Stream p0, Encoding p1)
		{
			if (p0 == null)
			{
				throw new ArgumentNullException("outStream");
			}
			if (p1 == null)
			{
				throw new ArgumentNullException("encoding");
			}
			this.f0014ff = p1;
			this.m00024e(new StreamWriter(p0, this.f0014ff));
		}

		// Token: 0x06002679 RID: 9849 RVA: 0x000D3CF8 File Offset: 0x000D1EF8
		internal void m00024e(string p0)
		{
			using (StreamWriter streamWriter = new StreamWriter(p0, false, this.f0014ff))
			{
				this.m00024e(streamWriter);
			}
		}

		// Token: 0x0600267A RID: 9850 RVA: 0x000D3D38 File Offset: 0x000D1F38
		internal void m00024e(StreamWriter p0)
		{
			this.m00024e(p0);
		}

		// Token: 0x0600267B RID: 9851 RVA: 0x000D3D44 File Offset: 0x000D1F44
		internal void m00024e(TextWriter p0)
		{
			if (p0 == null)
			{
				throw new ArgumentNullException("writer");
			}
			this.p0002b8.m000b92(p0);
			p0.Flush();
		}

		// Token: 0x0600267C RID: 9852 RVA: 0x000D3D68 File Offset: 0x000D1F68
		XPathNavigator IXPathNavigable.CreateNavigator()
		{
			return new c0003dc(this, this.f0014f1);
		}

		// Token: 0x0600267D RID: 9853 RVA: 0x000D3D78 File Offset: 0x000D1F78
		internal static string m000b97(string p0)
		{
			string text = string.Empty;
			bool flag = true;
			for (int i = 0; i < p0.Length; i++)
			{
				if ((p0[i] >= 'a' && p0[i] <= 'z') || (p0[i] >= '0' && p0[i] <= '9') || p0[i] == '_' || p0[i] == '-' || p0[i] == '.')
				{
					text += p0[i];
				}
				else
				{
					flag = false;
					byte[] bytes = Encoding.UTF8.GetBytes(new char[]
					{
						p0[i]
					});
					for (int j = 0; j < bytes.Length; j++)
					{
						text += bytes[j].ToString("x2");
					}
					text += "_";
				}
			}
			if (flag)
			{
				return text;
			}
			return "_" + text;
		}

		// Token: 0x0600267E RID: 9854 RVA: 0x000D3E70 File Offset: 0x000D2070
		internal void m000b98(c0003d3 p0, string p1)
		{
			if (!this.f001502)
			{
				return;
			}
			if (this.f0014f0 == null || p1 == null)
			{
				return;
			}
			if (p0 == null)
			{
				this.f0014f0.Remove(p1);
				return;
			}
			this.f0014f0[p1] = p0;
		}

		// Token: 0x0600267F RID: 9855 RVA: 0x000D3EA4 File Offset: 0x000D20A4
		internal c0003d3 m000b99(string p0)
		{
			if (p0 == null)
			{
				throw new ArgumentNullException("id");
			}
			if (this.f0014f0 == null)
			{
				throw new Exception(c0003d4.f0014ed);
			}
			return this.f0014f0[p0] as c0003d3;
		}

		// Token: 0x06002680 RID: 9856 RVA: 0x000D3ED8 File Offset: 0x000D20D8
		internal c0003d3 m000b9a(string p0)
		{
			if (p0 == null)
			{
				throw new ArgumentNullException("name");
			}
			c0003d3 c0003d = this.m000b7e(enum0003d1.f000a4b);
			c0003d.f0014e5 = p0;
			return c0003d;
		}

		// Token: 0x06002681 RID: 9857 RVA: 0x000D3F04 File Offset: 0x000D2104
		internal c0003de m000b9b()
		{
			return (c0003de)this.m000b7e(enum0003d1.f00008f);
		}

		// Token: 0x06002682 RID: 9858 RVA: 0x000D3F14 File Offset: 0x000D2114
		internal c0003de m000b9b(string p0)
		{
			if (p0 == null)
			{
				throw new ArgumentNullException("comment");
			}
			c0003de c0003de = this.m000b9b();
			c0003de.p0002c2 = p0;
			return c0003de;
		}

		// Token: 0x06002683 RID: 9859 RVA: 0x000D3F40 File Offset: 0x000D2140
		internal c0003db m000b9c()
		{
			return (c0003db)this.m000b7e(enum0003d1.f000aba);
		}

		// Token: 0x06002684 RID: 9860 RVA: 0x000D3F50 File Offset: 0x000D2150
		internal c0003db m000b9c(string p0)
		{
			if (p0 == null)
			{
				throw new ArgumentNullException("text");
			}
			c0003db c0003db = this.m000b9c();
			c0003db.p00007c = p0;
			return c0003db;
		}

		// Token: 0x06002685 RID: 9861 RVA: 0x000D3F7C File Offset: 0x000D217C
		internal c0003d3 m000b7e(enum0003d1 p0)
		{
			return this.m000b7e(p0, -1);
		}

		// Token: 0x06002686 RID: 9862 RVA: 0x000D3F88 File Offset: 0x000D2188
		internal c0003d3 m000b7e(enum0003d1 p0, int p1)
		{
			switch (p0)
			{
			case enum0003d1.f00008f:
				return new c0003de(this, p1);
			case enum0003d1.f000aba:
				return new c0003db(this, p1);
			default:
				return new c0003d3(p0, this, p1);
			}
		}

		// Token: 0x06002687 RID: 9863 RVA: 0x000D3FC4 File Offset: 0x000D21C4
		internal c0003da m000b9d()
		{
			return new c0003da(this);
		}

		// Token: 0x06002688 RID: 9864 RVA: 0x000D3FCC File Offset: 0x000D21CC
		internal c0003da m000b9d(string p0)
		{
			if (p0 == null)
			{
				throw new ArgumentNullException("name");
			}
			c0003da c0003da = this.m000b9d();
			c0003da.p0000a1 = p0;
			return c0003da;
		}

		// Token: 0x06002689 RID: 9865 RVA: 0x000D3FF8 File Offset: 0x000D21F8
		internal c0003da m000b9d(string p0, string p1)
		{
			if (p0 == null)
			{
				throw new ArgumentNullException("name");
			}
			c0003da c0003da = this.m000b9d(p0);
			c0003da.p000158 = p1;
			return c0003da;
		}

		// Token: 0x1700083F RID: 2111
		// (get) Token: 0x0600268A RID: 9866 RVA: 0x000D4024 File Offset: 0x000D2224
		internal c0003d3 p0002b8
		{
			get
			{
				return this.f0014f1;
			}
		}

		// Token: 0x0600268B RID: 9867 RVA: 0x000D402C File Offset: 0x000D222C
		private void m000b9e(enum0003d2 p0, int p1, int p2, int p3, string p4, string p5)
		{
			c0003d9 value = new c0003d9(p0, p1, p2, p3, p4, p5);
			this.f0014fc.Add(value);
		}

		// Token: 0x0600268C RID: 9868 RVA: 0x000D4058 File Offset: 0x000D2258
		private void m000b9f()
		{
			this.f0014f8++;
			this.f0014f9 = this.f0014dc;
			if (this.f0014fa == 10)
			{
				this.f0014dc = 1;
				this.f0014db++;
				return;
			}
			this.f0014dc++;
		}

		// Token: 0x0600268D RID: 9869 RVA: 0x000D40B0 File Offset: 0x000D22B0
		private void m000ba0()
		{
			this.f0014f8--;
			if (this.f0014dc == 1)
			{
				this.f0014dc = this.f0014f9;
				this.f0014db--;
				return;
			}
			this.f0014dc--;
		}

		// Token: 0x0600268E RID: 9870 RVA: 0x000D4100 File Offset: 0x000D2300
		private void m000171()
		{
			int num = 0;
			this.f0014ef = new Hashtable();
			this.f0014fa = 0;
			this.f0014fb = false;
			this.f0014fc.Clear();
			this.f0014db = 1;
			this.f0014dc = 1;
			this.f0014f9 = 1;
			this.f0014fd = c0003d4.enum0003d7.f000aba;
			this.f0014fe = this.f0014fd;
			this.f0014f1.f0014df = this.f0014f2.Length;
			this.f0014f1.f0014e1 = this.f0014f2.Length;
			this.f0014f4 = this.f0014f2.Length;
			this.f0014f6 = this.f0014f1;
			this.f0014f5 = this.m000b7e(enum0003d1.f000aba, 0);
			this.f0014f7 = null;
			this.f0014f8 = 0;
			this.m000ba6(enum0003d1.f000aba, 0);
			while (this.f0014f8 < this.f0014f2.Length)
			{
				this.f0014fa = (int)this.f0014f2[this.f0014f8];
				this.m000b9f();
				switch (this.f0014fd)
				{
				case c0003d4.enum0003d7.f000aba:
					if (this.m000ba1())
					{
					}
					break;
				case c0003d4.enum0003d7.f001512:
					if (!this.m000ba1())
					{
						if (this.f0014fa == 47)
						{
							this.m000ba8(false, this.f0014f8);
						}
						else
						{
							this.m000ba8(true, this.f0014f8 - 1);
							this.m000ba0();
						}
						this.f0014fd = c0003d4.enum0003d7.f000034;
					}
					break;
				case c0003d4.enum0003d7.f000034:
					if (!this.m000ba1())
					{
						if (c0003d4.m000bb1(this.f0014fa))
						{
							this.m000bad(this.f0014f8 - 1);
							if (this.f0014fd == c0003d4.enum0003d7.f000034)
							{
								this.f0014fd = c0003d4.enum0003d7.f001513;
							}
						}
						else if (this.f0014fa == 47)
						{
							this.m000bad(this.f0014f8 - 1);
							if (this.f0014fd == c0003d4.enum0003d7.f000034)
							{
								this.f0014fd = c0003d4.enum0003d7.f001514;
							}
						}
						else if (this.f0014fa == 62)
						{
							this.m000bad(this.f0014f8 - 1);
							if (this.f0014fd == c0003d4.enum0003d7.f000034)
							{
								if (!this.m000ba7(this.f0014f8, false))
								{
									this.f0014f8 = this.f0014f2.Length;
								}
								else if (this.f0014fd == c0003d4.enum0003d7.f000034)
								{
									this.f0014fd = c0003d4.enum0003d7.f000aba;
									this.m000ba6(enum0003d1.f000aba, this.f0014f8);
								}
							}
						}
					}
					break;
				case c0003d4.enum0003d7.f001513:
					if (!this.m000ba1() && !c0003d4.m000bb1(this.f0014fa))
					{
						if (this.f0014fa == 47 || this.f0014fa == 63)
						{
							this.f0014fd = c0003d4.enum0003d7.f001514;
						}
						else if (this.f0014fa == 62)
						{
							if (!this.m000ba7(this.f0014f8, false))
							{
								this.f0014f8 = this.f0014f2.Length;
							}
							else if (this.f0014fd == c0003d4.enum0003d7.f001513)
							{
								this.f0014fd = c0003d4.enum0003d7.f000aba;
								this.m000ba6(enum0003d1.f000aba, this.f0014f8);
							}
						}
						else
						{
							this.m000ba2(this.f0014f8 - 1);
							this.f0014fd = c0003d4.enum0003d7.f001515;
						}
					}
					break;
				case c0003d4.enum0003d7.f001514:
					if (!this.m000ba1())
					{
						if (this.f0014fa == 62)
						{
							if (!this.m000ba7(this.f0014f8, true))
							{
								this.f0014f8 = this.f0014f2.Length;
							}
							else if (this.f0014fd == c0003d4.enum0003d7.f001514)
							{
								this.f0014fd = c0003d4.enum0003d7.f000aba;
								this.m000ba6(enum0003d1.f000aba, this.f0014f8);
							}
						}
						else
						{
							this.f0014fd = c0003d4.enum0003d7.f001513;
						}
					}
					break;
				case c0003d4.enum0003d7.f001515:
					if (!this.m000ba1())
					{
						if (c0003d4.m000bb1(this.f0014fa))
						{
							this.m000ba3(this.f0014f8 - 1);
							this.f0014fd = c0003d4.enum0003d7.f001516;
						}
						else if (this.f0014fa == 61)
						{
							this.m000ba3(this.f0014f8 - 1);
							this.f0014fd = c0003d4.enum0003d7.f001517;
						}
						else if (this.f0014fa == 62)
						{
							this.m000ba3(this.f0014f8 - 1);
							if (!this.m000ba7(this.f0014f8, false))
							{
								this.f0014f8 = this.f0014f2.Length;
							}
							else if (this.f0014fd == c0003d4.enum0003d7.f001515)
							{
								this.f0014fd = c0003d4.enum0003d7.f000aba;
								this.m000ba6(enum0003d1.f000aba, this.f0014f8);
							}
						}
					}
					break;
				case c0003d4.enum0003d7.f001516:
					if (!this.m000ba1() && !c0003d4.m000bb1(this.f0014fa))
					{
						if (this.f0014fa == 62)
						{
							if (!this.m000ba7(this.f0014f8, false))
							{
								this.f0014f8 = this.f0014f2.Length;
							}
							else if (this.f0014fd == c0003d4.enum0003d7.f001516)
							{
								this.f0014fd = c0003d4.enum0003d7.f000aba;
								this.m000ba6(enum0003d1.f000aba, this.f0014f8);
							}
						}
						else if (this.f0014fa == 61)
						{
							this.f0014fd = c0003d4.enum0003d7.f001517;
						}
						else
						{
							this.f0014fd = c0003d4.enum0003d7.f001513;
							this.m000ba0();
						}
					}
					break;
				case c0003d4.enum0003d7.f001517:
					if (!this.m000ba1() && !c0003d4.m000bb1(this.f0014fa))
					{
						if (this.f0014fa == 39 || this.f0014fa == 34)
						{
							this.f0014fd = c0003d4.enum0003d7.f001519;
							this.m000ba4(this.f0014f8);
							num = this.f0014fa;
						}
						else if (this.f0014fa == 62)
						{
							if (!this.m000ba7(this.f0014f8, false))
							{
								this.f0014f8 = this.f0014f2.Length;
							}
							else if (this.f0014fd == c0003d4.enum0003d7.f001517)
							{
								this.f0014fd = c0003d4.enum0003d7.f000aba;
								this.m000ba6(enum0003d1.f000aba, this.f0014f8);
							}
						}
						else
						{
							this.m000ba4(this.f0014f8 - 1);
							this.f0014fd = c0003d4.enum0003d7.f001518;
						}
					}
					break;
				case c0003d4.enum0003d7.f001518:
					if (!this.m000ba1())
					{
						if (c0003d4.m000bb1(this.f0014fa))
						{
							this.m000ba5(this.f0014f8 - 1);
							this.f0014fd = c0003d4.enum0003d7.f001513;
						}
						else if (this.f0014fa == 62)
						{
							this.m000ba5(this.f0014f8 - 1);
							if (!this.m000ba7(this.f0014f8, false))
							{
								this.f0014f8 = this.f0014f2.Length;
							}
							else if (this.f0014fd == c0003d4.enum0003d7.f001518)
							{
								this.f0014fd = c0003d4.enum0003d7.f000aba;
								this.m000ba6(enum0003d1.f000aba, this.f0014f8);
							}
						}
					}
					break;
				case c0003d4.enum0003d7.f00008f:
					if (this.f0014fa == 62 && (!this.f0014fb || (this.f0014f2[this.f0014f8 - 2] == '-' && this.f0014f2[this.f0014f8 - 3] == '-')))
					{
						if (!this.m000ba7(this.f0014f8, false))
						{
							this.f0014f8 = this.f0014f2.Length;
						}
						else
						{
							this.f0014fd = c0003d4.enum0003d7.f000aba;
							this.m000ba6(enum0003d1.f000aba, this.f0014f8);
						}
					}
					break;
				case c0003d4.enum0003d7.f001519:
					if (this.f0014fa == num)
					{
						this.m000ba5(this.f0014f8 - 1);
						this.f0014fd = c0003d4.enum0003d7.f001513;
					}
					else if (this.f0014fa == 60 && this.f0014f8 < this.f0014f2.Length && this.f0014f2[this.f0014f8] == '%')
					{
						this.f0014fe = this.f0014fd;
						this.f0014fd = c0003d4.enum0003d7.f00151a;
					}
					break;
				case c0003d4.enum0003d7.f00151a:
					if (this.f0014fa == 37 && this.f0014f8 < this.f0014f2.Length && this.f0014f2[this.f0014f8] == '>')
					{
						c0003d4.enum0003d7 enum0003d = this.f0014fe;
						if (enum0003d != c0003d4.enum0003d7.f001513)
						{
							if (enum0003d == c0003d4.enum0003d7.f001517)
							{
								this.f0014fd = c0003d4.enum0003d7.f001518;
							}
							else
							{
								this.f0014fd = this.f0014fe;
							}
						}
						else
						{
							this.m000ba3(this.f0014f8 + 1);
							this.f0014fd = c0003d4.enum0003d7.f001513;
						}
						this.m000b9f();
					}
					break;
				case c0003d4.enum0003d7.f00151b:
					if (this.f0014f5.f0014e3 + 3 <= this.f0014f2.Length - (this.f0014f8 - 1) && string.Compare(this.f0014f2.Substring(this.f0014f8 - 1, this.f0014f5.f0014e3 + 2), "</" + this.f0014f5.p0000a1, true) == 0)
					{
						int num2 = (int)this.f0014f2[this.f0014f8 - 1 + 2 + this.f0014f5.p0000a1.Length];
						if (num2 == 62 || c0003d4.m000bb1(num2))
						{
							c0003d3 c0003d = this.m000b7e(enum0003d1.f000aba, this.f0014f5.f0014e0 + this.f0014f5.f0014e1);
							c0003d.f0014e1 = this.f0014f8 - 1 - c0003d.f0014e0;
							this.f0014f5.m000b8d(c0003d);
							this.m000ba6(enum0003d1.f000a4b, this.f0014f8 - 1);
							this.m000ba8(false, this.f0014f8 - 1 + 2);
							this.f0014fd = c0003d4.enum0003d7.f000034;
							this.m000b9f();
						}
					}
					break;
				}
			}
			if (this.f0014f5.f0014e2 > 0)
			{
				this.m000bad(this.f0014f8);
			}
			this.m000ba7(this.f0014f8, false);
			this.f0014ef.Clear();
		}

		// Token: 0x0600268F RID: 9871 RVA: 0x000D49F4 File Offset: 0x000D2BF4
		private bool m000ba1()
		{
			if (this.f0014fa != 60)
			{
				return false;
			}
			if (this.f0014f8 < this.f0014f2.Length)
			{
				if (this.f0014f2[this.f0014f8] == '%')
				{
					c0003d4.enum0003d7 enum0003d = this.f0014fd;
					switch (enum0003d)
					{
					case c0003d4.enum0003d7.f001512:
						this.m000ba8(true, this.f0014f8 - 1);
						this.f0014fd = c0003d4.enum0003d7.f000034;
						break;
					case c0003d4.enum0003d7.f000034:
						break;
					case c0003d4.enum0003d7.f001513:
						this.m000ba2(this.f0014f8 - 1);
						break;
					default:
						if (enum0003d == c0003d4.enum0003d7.f001517)
						{
							this.m000ba4(this.f0014f8 - 1);
						}
						break;
					}
					this.f0014fe = this.f0014fd;
					this.f0014fd = c0003d4.enum0003d7.f00151a;
					return true;
				}
				if (this.f0014f2[this.f0014f8] == ' ')
				{
					return true;
				}
			}
			if (!this.m000ba7(this.f0014f8 - 1, true))
			{
				this.f0014f8 = this.f0014f2.Length;
				return true;
			}
			this.f0014fd = c0003d4.enum0003d7.f001512;
			if (this.f0014f8 - 1 <= this.f0014f2.Length - 2 && this.f0014f2[this.f0014f8] == '!')
			{
				this.m000ba6(enum0003d1.f00008f, this.f0014f8 - 1);
				this.m000ba8(true, this.f0014f8);
				this.m000bad(this.f0014f8 + 1);
				this.f0014fd = c0003d4.enum0003d7.f00008f;
				if (this.f0014f8 < this.f0014f2.Length - 2)
				{
					if (this.f0014f2[this.f0014f8 + 1] == '-' && this.f0014f2[this.f0014f8 + 2] == '-')
					{
						this.f0014fb = true;
					}
					else
					{
						this.f0014fb = false;
					}
				}
				return true;
			}
			this.m000ba6(enum0003d1.f000a4b, this.f0014f8 - 1);
			return true;
		}

		// Token: 0x06002690 RID: 9872 RVA: 0x000D4BB0 File Offset: 0x000D2DB0
		private void m000ba2(int p0)
		{
			this.f0014f7 = this.m000b9d();
			this.f0014f7.f0014e2 = p0;
			this.f0014f7.f0014db = this.f0014db;
			this.f0014f7.f0014dc = this.f0014dc;
			this.f0014f7.f0014dd = p0;
		}

		// Token: 0x06002691 RID: 9873 RVA: 0x000D4C04 File Offset: 0x000D2E04
		private void m000ba3(int p0)
		{
			this.f0014f7.f0014e3 = p0 - this.f0014f7.f0014e2;
			this.f0014f5.p0002b2.m0001d8(this.f0014f7);
		}

		// Token: 0x06002692 RID: 9874 RVA: 0x000D4C38 File Offset: 0x000D2E38
		private void m000ba4(int p0)
		{
			this.f0014f7.f001522 = p0;
		}

		// Token: 0x06002693 RID: 9875 RVA: 0x000D4C48 File Offset: 0x000D2E48
		private void m000ba5(int p0)
		{
			this.f0014f7.f001523 = p0 - this.f0014f7.f001522;
		}

		// Token: 0x06002694 RID: 9876 RVA: 0x000D4C64 File Offset: 0x000D2E64
		private void m000ba6(enum0003d1 p0, int p1)
		{
			this.f0014f5 = this.m000b7e(p0, p1);
			this.f0014f5.f0014db = this.f0014db;
			this.f0014f5.f0014dc = this.f0014dc;
			if (p0 == enum0003d1.f000a4b)
			{
				this.f0014f5.f0014dc--;
			}
			this.f0014f5.f0014dd = p1;
		}

		// Token: 0x06002695 RID: 9877 RVA: 0x000D4CC4 File Offset: 0x000D2EC4
		private bool m000ba7(int p0, bool p1)
		{
			this.f0014f5.f0014e1 = p0 - this.f0014f5.f0014e0;
			if (this.f0014f5.f0014d4 == enum0003d1.f000aba || this.f0014f5.f0014d4 == enum0003d1.f00008f)
			{
				if (this.f0014f5.f0014e1 > 0)
				{
					this.f0014f5.f0014df = this.f0014f5.f0014e1;
					this.f0014f5.f0014de = this.f0014f5.f0014e0;
					if (this.f0014f6 != null)
					{
						this.f0014f6.m000b8d(this.f0014f5);
					}
				}
			}
			else if (this.f0014f5.f0014e4 && this.f0014f6 != this.f0014f5)
			{
				if (this.f0014f6 != null)
				{
					this.f0014f6.m000b8d(this.f0014f5);
				}
				c0003d3 f0014e = (c0003d3)this.f0014ef[this.f0014f5.p0000a1];
				this.f0014f5.f0014e6 = f0014e;
				this.f0014ef[this.f0014f5.p0000a1] = this.f0014f5;
				if (this.f0014f5.p0002ab == enum0003d1.f000ade || this.f0014f5.p0002ab == enum0003d1.f000a4b)
				{
					this.f0014f6 = this.f0014f5;
				}
				if (c0003d3.m000b7c(this.m000bb0()))
				{
					this.f0014fd = c0003d4.enum0003d7.f00151b;
					return true;
				}
				if (c0003d3.m000b79(this.f0014f5.p0000a1) || c0003d3.m000b7d(this.f0014f5.p0000a1))
				{
					p1 = true;
				}
			}
			if (p1 || !this.f0014f5.f0014e4)
			{
				if (this.f00150c != null && this.f0014f3 == null && string.Compare(this.f0014f5.p0000a1, this.f00150c, true) == 0)
				{
					this.f0014f4 = p0;
					this.f0014f3 = this.f0014f2.Substring(this.f0014f4);
					this.m000bae();
					return false;
				}
				this.m000bae();
			}
			return true;
		}

		// Token: 0x06002696 RID: 9878 RVA: 0x000D4EB0 File Offset: 0x000D30B0
		private void m000ba8(bool p0, int p1)
		{
			this.f0014f5.f0014e4 = p0;
			this.f0014f5.f0014e2 = p1;
		}

		// Token: 0x06002697 RID: 9879 RVA: 0x000D4ECC File Offset: 0x000D30CC
		private static string[] m000ba9(string p0)
		{
			c0003d4.c0003d6 c0003d = (c0003d4.c0003d6)c0003d4.f001500[p0];
			if (c0003d == null)
			{
				return null;
			}
			return c0003d.f001511;
		}

		// Token: 0x06002698 RID: 9880 RVA: 0x000D4EF8 File Offset: 0x000D30F8
		private void m000baa()
		{
			if (this.f0014f5.f0014e4)
			{
				string key = this.m000bb0().ToLower();
				c0003d4.c0003d6 c0003d = (c0003d4.c0003d6)c0003d4.f001500[key];
				if (c0003d != null)
				{
					foreach (string key2 in c0003d.f001510)
					{
						c0003d3 c0003d2 = (c0003d3)this.f0014ef[key2];
						if (c0003d2 != null && !c0003d2.p000265 && !this.m000bab(c0003d2, c0003d.f001511))
						{
							c0003d3 c0003d3 = new c0003d3(c0003d2.p0002ab, this, -1);
							c0003d3.f0014e7 = c0003d3;
							c0003d2.m000b80(c0003d3);
						}
					}
				}
			}
		}

		// Token: 0x06002699 RID: 9881 RVA: 0x000D4FA4 File Offset: 0x000D31A4
		private bool m000bab(c0003d3 p0, string[] p1)
		{
			if (p1 == null)
			{
				return false;
			}
			for (int i = 0; i < p1.Length; i++)
			{
				if (this.m000bac(p0, p1[i]) != null)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600269A RID: 9882 RVA: 0x000D4FD4 File Offset: 0x000D31D4
		private c0003d3 m000bac(c0003d3 p0, string p1)
		{
			c0003d3 c0003d = (c0003d3)this.f0014ef[p1];
			if (c0003d == null)
			{
				return null;
			}
			if (c0003d.p000265)
			{
				return null;
			}
			if (c0003d.f0014dd < p0.f0014dd)
			{
				return null;
			}
			return c0003d;
		}

		// Token: 0x0600269B RID: 9883 RVA: 0x000D5014 File Offset: 0x000D3214
		private void m000bad(int p0)
		{
			this.f0014f5.f0014e3 = p0 - this.f0014f5.f0014e2;
			if (this.f00150a)
			{
				this.m000baa();
			}
		}

		// Token: 0x0600269C RID: 9884 RVA: 0x000D503C File Offset: 0x000D323C
		private void m000bae()
		{
			if (this.f0014f5.p000265)
			{
				return;
			}
			bool flag = false;
			c0003d3 c0003d = (c0003d3)this.f0014ef[this.f0014f5.p0000a1];
			if (c0003d == null)
			{
				if (c0003d3.m000b79(this.f0014f5.p0000a1))
				{
					this.f0014f5.m000b80(this.f0014f5);
					if (this.f0014f6 != null)
					{
						c0003d3 c0003d2 = null;
						Stack stack = new Stack();
						for (c0003d3 c0003d3 = this.f0014f6.p0002aa; c0003d3 != null; c0003d3 = c0003d3.p0002a8)
						{
							if (c0003d3.p0000a1 == this.f0014f5.p0000a1 && !c0003d3.p0002b1)
							{
								c0003d2 = c0003d3;
								break;
							}
							stack.Push(c0003d3);
						}
						if (c0003d2 != null)
						{
							while (stack.Count != 0)
							{
								c0003d3 p = (c0003d3)stack.Pop();
								this.f0014f6.m000b87(p);
								c0003d2.m000b8d(p);
							}
						}
						else
						{
							this.f0014f6.m000b8d(this.f0014f5);
						}
					}
				}
				else if (c0003d3.m000b7a(this.f0014f5.p0000a1))
				{
					c0003d3 c0003d4 = this.m000b7e(enum0003d1.f000aba, this.f0014f5.f0014e0);
					c0003d4.f0014e1 = this.f0014f5.f0014e1;
					((c0003db)c0003d4).p00007c = ((c0003db)c0003d4).p00007c.ToLower();
					if (this.f0014f6 != null)
					{
						this.f0014f6.m000b8d(c0003d4);
					}
				}
				else if (c0003d3.m000b7d(this.f0014f5.p0000a1))
				{
					this.m000b9e(enum0003d2.f0014ce, this.f0014f5.f0014db, this.f0014f5.f0014dc, this.f0014f5.f0014dd, this.f0014f5.p0002a6, string.Intern("End tag </") + this.f0014f5.p0000a1 + string.Intern("> is not required"));
				}
				else
				{
					this.m000b9e(enum0003d2.f0014cc, this.f0014f5.f0014db, this.f0014f5.f0014dc, this.f0014f5.f0014dd, this.f0014f5.p0002a6, "Start tag <" + this.f0014f5.p0000a1 + string.Intern("> was not found"));
					flag = true;
				}
			}
			else
			{
				if (this.f00150a && this.m000bab(c0003d, c0003d4.m000ba9(this.f0014f5.p0000a1)))
				{
					this.m000b9e(enum0003d2.f0014cf, this.f0014f5.f0014db, this.f0014f5.f0014dc, this.f0014f5.f0014dd, this.f0014f5.p0002a6, string.Intern("End tag </") + this.f0014f5.p0000a1 + string.Intern("> invalid here"));
					flag = true;
				}
				if (!flag)
				{
					this.f0014ef[this.f0014f5.p0000a1] = c0003d.f0014e6;
					c0003d.m000b80(this.f0014f5);
				}
			}
			if (!flag && this.f0014f6 != null && (!c0003d3.m000b79(this.f0014f5.p0000a1) || this.f0014f5.f0014e4))
			{
				this.m000baf();
			}
		}

		// Token: 0x0600269D RID: 9885 RVA: 0x000D5368 File Offset: 0x000D3568
		internal void m000baf()
		{
			do
			{
				if (this.f0014f6.p000265)
				{
					this.f0014f6 = this.f0014f6.p0002ac;
				}
			}
			while (this.f0014f6 != null && this.f0014f6.p000265);
			if (this.f0014f6 == null)
			{
				this.f0014f6 = this.f0014f1;
			}
		}

		// Token: 0x0600269E RID: 9886 RVA: 0x000D53BC File Offset: 0x000D35BC
		private string m000bb0()
		{
			return this.f0014f2.Substring(this.f0014f5.f0014e2, this.f0014f5.f0014e3);
		}

		// Token: 0x0600269F RID: 9887 RVA: 0x000D53E0 File Offset: 0x000D35E0
		internal static bool m000bb1(int p0)
		{
			return p0 == 10 || p0 == 13 || p0 == 32 || p0 == 9;
		}

		// Token: 0x04001FDA RID: 8154
		internal static readonly string f0014ec = string.Intern("Reference node must be a child of this node");

		// Token: 0x04001FDB RID: 8155
		internal static readonly string f0014ed = string.Intern("You need to set UseIdAttribute property to true to enable this feature");

		// Token: 0x04001FDC RID: 8156
		internal Hashtable f0014ee;

		// Token: 0x04001FDD RID: 8157
		internal Hashtable f0014ef;

		// Token: 0x04001FDE RID: 8158
		internal Hashtable f0014f0;

		// Token: 0x04001FDF RID: 8159
		internal c0003d3 f0014f1;

		// Token: 0x04001FE0 RID: 8160
		internal string f0014f2;

		// Token: 0x04001FE1 RID: 8161
		private string f0014f3;

		// Token: 0x04001FE2 RID: 8162
		private int f0014f4;

		// Token: 0x04001FE3 RID: 8163
		private c0003d3 f0014f5;

		// Token: 0x04001FE4 RID: 8164
		private c0003d3 f0014f6;

		// Token: 0x04001FE5 RID: 8165
		private c0003da f0014f7;

		// Token: 0x04001FE6 RID: 8166
		private int f0014f8;

		// Token: 0x04001FE7 RID: 8167
		private int f0014db;

		// Token: 0x04001FE8 RID: 8168
		private int f0014dc;

		// Token: 0x04001FE9 RID: 8169
		private int f0014f9;

		// Token: 0x04001FEA RID: 8170
		private int f0014fa;

		// Token: 0x04001FEB RID: 8171
		private bool f0014fb;

		// Token: 0x04001FEC RID: 8172
		private readonly ArrayList f0014fc = new ArrayList();

		// Token: 0x04001FED RID: 8173
		private c0003d4.enum0003d7 f0014fd;

		// Token: 0x04001FEE RID: 8174
		private c0003d4.enum0003d7 f0014fe;

		// Token: 0x04001FEF RID: 8175
		private Encoding f0014ff = Encoding.UTF8;

		// Token: 0x04001FF0 RID: 8176
		private static readonly Hashtable f001500 = new Hashtable(16);

		// Token: 0x04001FF1 RID: 8177
		internal bool f001501 = true;

		// Token: 0x04001FF2 RID: 8178
		internal bool f001502 = true;

		// Token: 0x04001FF3 RID: 8179
		internal bool f001503;

		// Token: 0x04001FF4 RID: 8180
		internal bool f001504;

		// Token: 0x04001FF5 RID: 8181
		internal bool f001505;

		// Token: 0x04001FF6 RID: 8182
		internal bool f001506;

		// Token: 0x04001FF7 RID: 8183
		internal bool f001507;

		// Token: 0x04001FF8 RID: 8184
		internal bool f001508;

		// Token: 0x04001FF9 RID: 8185
		internal bool f001509;

		// Token: 0x04001FFA RID: 8186
		internal bool f00150a;

		// Token: 0x04001FFB RID: 8187
		internal int f00150b = 100;

		// Token: 0x04001FFC RID: 8188
		internal string f00150c;

		// Token: 0x0200042B RID: 1067
		private class c0003d6
		{
			// Token: 0x060026A0 RID: 9888 RVA: 0x000D53F8 File Offset: 0x000D35F8
			internal c0003d6(string[] whatToClose, string[] resetters)
			{
				this.f001510 = whatToClose;
				this.f001511 = resetters;
			}

			// Token: 0x04001FFD RID: 8189
			internal readonly string[] f001510;

			// Token: 0x04001FFE RID: 8190
			internal readonly string[] f001511;
		}

		// Token: 0x0200042C RID: 1068
		private enum enum0003d7
		{
			// Token: 0x04002000 RID: 8192
			f000aba,
			// Token: 0x04002001 RID: 8193
			f001512,
			// Token: 0x04002002 RID: 8194
			f000034,
			// Token: 0x04002003 RID: 8195
			f001513,
			// Token: 0x04002004 RID: 8196
			f001514,
			// Token: 0x04002005 RID: 8197
			f001515,
			// Token: 0x04002006 RID: 8198
			f001516,
			// Token: 0x04002007 RID: 8199
			f001517,
			// Token: 0x04002008 RID: 8200
			f001518,
			// Token: 0x04002009 RID: 8201
			f00008f,
			// Token: 0x0400200A RID: 8202
			f001519,
			// Token: 0x0400200B RID: 8203
			f00151a,
			// Token: 0x0400200C RID: 8204
			f00151b
		}
	}
}
