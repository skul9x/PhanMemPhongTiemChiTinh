using System;
using System.Collections;
using Aspose.Words.NS012;
using Aspose.Words.NS016;
using Aspose.Words.NS067;

namespace Aspose.Words.NS027
{
	// Token: 0x020002E9 RID: 745
	internal class c00032f : IEnumerator, i000219
	{
		// Token: 0x06001A68 RID: 6760 RVA: 0x0007B758 File Offset: 0x00079958
		internal c00032f(Inline node, int start, int end)
		{
			c000222 c = new c000222(this);
			string[] array = c00032f.m0009d8(node.GetText(), node.Font.SmallCaps);
			string[] array2 = array;
			int i = 0;
			while (i < array2.Length)
			{
				string text = array2[i];
				char c2 = text[0];
				if (c2 == '\u0002' || c2 == ' ')
				{
					goto IL_66;
				}
				switch (c2)
				{
				case '‎':
				case '‏':
					goto IL_66;
				default:
					c.m000720(text, node.Font);
					break;
				}
				IL_85:
				i++;
				continue;
				IL_66:
				this.m0006fb(node.Font, text, enum0001bd.f000930);
				goto IL_85;
			}
			this.Reset();
		}

		// Token: 0x06001A69 RID: 6761 RVA: 0x0007B7FC File Offset: 0x000799FC
		public bool MoveNext()
		{
			return ++this.f000f96 < this.f0001e8.Count;
		}

		// Token: 0x06001A6A RID: 6762 RVA: 0x0007B828 File Offset: 0x00079A28
		public void Reset()
		{
			this.f000f96 = -1;
		}

		// Token: 0x170006AB RID: 1707
		// (get) Token: 0x06001A6B RID: 6763 RVA: 0x0007B834 File Offset: 0x00079A34
		public object Current
		{
			get
			{
				return this.f0001e8[this.f000f96];
			}
		}

		// Token: 0x170006AC RID: 1708
		// (get) Token: 0x06001A6C RID: 6764 RVA: 0x0007B848 File Offset: 0x00079A48
		internal enum0001bd p00023d
		{
			get
			{
				return this.p000264.f0011f5;
			}
		}

		// Token: 0x170006AD RID: 1709
		// (get) Token: 0x06001A6D RID: 6765 RVA: 0x0007B858 File Offset: 0x00079A58
		internal Font p000142
		{
			get
			{
				return this.p000264.f0007c4;
			}
		}

		// Token: 0x170006AE RID: 1710
		// (get) Token: 0x06001A6E RID: 6766 RVA: 0x0007B868 File Offset: 0x00079A68
		internal bool p000263
		{
			get
			{
				return this.p000264.f0011f6;
			}
		}

		// Token: 0x170006AF RID: 1711
		// (get) Token: 0x06001A6F RID: 6767 RVA: 0x0007B878 File Offset: 0x00079A78
		internal c00058a p000238
		{
			get
			{
				return this.p000264.f0011f4;
			}
		}

		// Token: 0x170006B0 RID: 1712
		// (get) Token: 0x06001A70 RID: 6768 RVA: 0x0007B888 File Offset: 0x00079A88
		internal string p00007c
		{
			get
			{
				return this.p000264.f000aba;
			}
		}

		// Token: 0x170006B1 RID: 1713
		// (get) Token: 0x06001A71 RID: 6769 RVA: 0x0007B898 File Offset: 0x00079A98
		internal c00032f.c000330 p000264
		{
			get
			{
				return (c00032f.c000330)this.Current;
			}
		}

		// Token: 0x06001A72 RID: 6770 RVA: 0x0007B8A8 File Offset: 0x00079AA8
		public void m0006fb(Font p0, string p1, enum0001bd p2)
		{
			char c = (1 == p1.Length) ? p1[0] : 'A';
			char c2 = c;
			if (c2 <= '\u2005')
			{
				if (c2 == ' ')
				{
					this.m000063(10754, p1, p2, p0, p0.SmallCaps);
					return;
				}
				switch (c2)
				{
				case '\u2002':
					this.m000063(10769, p1, p2, p0, false);
					return;
				case '\u2003':
					this.m000063(10768, p1, p2, p0, false);
					return;
				case '\u2005':
					this.m000063(10770, p1, p2, p0, false);
					return;
				}
			}
			else
			{
				switch (c2)
				{
				case '‌':
					this.m000063(9752, p1, p2, p0, false);
					return;
				case '‍':
					this.m000063(9753, p1, p2, p0, false);
					return;
				default:
					switch (c2)
					{
					case '–':
						this.m000063(11285, p1, p2, p0, false);
						return;
					case '—':
						this.m000063(11284, p1, p2, p0, false);
						return;
					}
					break;
				}
			}
			this.m000063(9217, p1, p2, p0, char.IsLower(c) && p0.SmallCaps);
		}

		// Token: 0x06001A73 RID: 6771 RVA: 0x0007B9FC File Offset: 0x00079BFC
		public void m0006fc(Font p0)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x06001A74 RID: 6772 RVA: 0x0007BA04 File Offset: 0x00079C04
		public void m0006fd(Font p0)
		{
			this.m000063(21514, ControlChar.LineBreak, enum0001bd.f000930, p0, false);
		}

		// Token: 0x06001A75 RID: 6773 RVA: 0x0007BA20 File Offset: 0x00079C20
		public void m0006fe(Font p0)
		{
			this.m000063(21788, ControlChar.PageBreak, enum0001bd.f000930, p0, false);
		}

		// Token: 0x06001A76 RID: 6774 RVA: 0x0007BA3C File Offset: 0x00079C3C
		public void m0006ff(Font p0)
		{
			this.m000063(21779, ControlChar.ColumnBreak, enum0001bd.f000930, p0, false);
		}

		// Token: 0x06001A77 RID: 6775 RVA: 0x0007BA58 File Offset: 0x00079C58
		public void m000700(Font p0)
		{
			this.m000063(12803, ControlChar.Tab, enum0001bd.f000930, p0, false);
		}

		// Token: 0x06001A78 RID: 6776 RVA: 0x0007BA74 File Offset: 0x00079C74
		public void m000701(Font p0)
		{
			this.m000063(9747, ControlChar.NonBreakingSpace, enum0001bd.f000930, p0, false);
		}

		// Token: 0x06001A79 RID: 6777 RVA: 0x0007BA90 File Offset: 0x00079C90
		public void m000702(Font p0)
		{
			this.m000063(9238, ControlChar.f000f26, enum0001bd.f000930, p0, false);
		}

		// Token: 0x06001A7A RID: 6778 RVA: 0x0007BAAC File Offset: 0x00079CAC
		public void m000703(Font p0)
		{
			this.m000063(11799, ControlChar.f000f27, enum0001bd.f000930, p0, false);
		}

		// Token: 0x06001A7B RID: 6779 RVA: 0x0007BAC8 File Offset: 0x00079CC8
		private static string[] m0009d8(string p0, bool p1)
		{
			if (1 >= p0.Length)
			{
				return new string[]
				{
					p0
				};
			}
			bool flag = false;
			int num = -1;
			ArrayList arrayList = new ArrayList();
			int i = 0;
			while (i < p0.Length)
			{
				char c = p0[i];
				char c2 = c;
				if (c2 <= ' ')
				{
					if (c2 == '\u0002')
					{
						goto IL_C6;
					}
					if (c2 != ' ')
					{
						goto IL_A0;
					}
					flag = true;
				}
				else
				{
					switch (c2)
					{
					case '\u2002':
					case '\u2003':
					case '\u2005':
						goto IL_C6;
					case '\u2004':
						goto IL_A0;
					default:
						switch (c2)
						{
						case '‌':
						case '‍':
						case '‎':
						case '‏':
						case '–':
						case '—':
							goto IL_C6;
						case '‐':
						case '‑':
						case '‒':
							goto IL_A0;
						default:
							goto IL_A0;
						}
						break;
					}
				}
				IL_D6:
				i++;
				continue;
				IL_A0:
				if (!flag)
				{
					if (!p1)
					{
						goto IL_D6;
					}
					bool flag2 = char.IsLower(c);
					if (0 > num)
					{
						num = (flag2 ? 1 : 0);
					}
					if (num == 1 == flag2)
					{
						goto IL_D6;
					}
					num = -1;
				}
				IL_C6:
				flag = false;
				arrayList.Add(i);
				goto IL_D6;
			}
			arrayList.Add(p0.Length);
			int num2 = 0;
			for (int j = 0; j < arrayList.Count; j++)
			{
				int num3 = (int)arrayList[j];
				arrayList[j] = p0.Substring(num2, num3 - num2);
				num2 = num3;
			}
			return arrayList.ToArray(typeof(string)) as string[];
		}

		// Token: 0x06001A7C RID: 6780 RVA: 0x0007BC28 File Offset: 0x00079E28
		private void m000063(c00058a p0, string p1, enum0001bd p2, Font p3, bool p4)
		{
			this.f0001e8.Add(new c00032f.c000330(p0, p1, p2, p3, p4));
		}

		// Token: 0x04001804 RID: 6148
		private readonly ArrayList f0001e8 = new ArrayList();

		// Token: 0x04001805 RID: 6149
		private int f000f96;

		// Token: 0x020002EA RID: 746
		internal class c000330
		{
			// Token: 0x06001A7D RID: 6781 RVA: 0x0007BC44 File Offset: 0x00079E44
			internal c000330(c00058a spanType, string text, enum0001bd category, Font font, bool isSmallCapsLower)
			{
				this.f0011f4 = spanType;
				this.f000aba = text;
				this.f0011f5 = category;
				this.f0007c4 = font;
				this.f0011f6 = isSmallCapsLower;
			}

			// Token: 0x04001806 RID: 6150
			internal readonly c00058a f0011f4;

			// Token: 0x04001807 RID: 6151
			internal readonly string f000aba;

			// Token: 0x04001808 RID: 6152
			internal readonly enum0001bd f0011f5;

			// Token: 0x04001809 RID: 6153
			internal readonly Font f0007c4;

			// Token: 0x0400180A RID: 6154
			internal readonly bool f0011f6;
		}
	}
}
