using System;
using System.Collections;
using System.ComponentModel;
using Janus.Windows.Ribbon.Design;
using Microsoft.Win32;

namespace Janus.Windows.Ribbon
{
	// Token: 0x0200006B RID: 107
	public class RibbonLicenseProvider : LicenseProvider
	{
		// Token: 0x06000A6B RID: 2667 RVA: 0x00044DA0 File Offset: 0x00042FA0
		internal static void a(Type A_0)
		{
			if (RibbonLicenseProvider.a != null)
			{
				if (RibbonLicenseProvider.a.Contains(A_0))
				{
					return;
				}
			}
			else
			{
				RibbonLicenseProvider.a = new ArrayList();
			}
			new JNSAC().a(global::a.a("ᒽᓑᓒᓜᒉᓊᓙᓙᓕᓒᓌᓊᓝᓒᓘᓗᒉᓒᓜᒉᓞᓜᓒᓗᓐᒉᓊᓗᒉᓞᓗᓊᓞᓝᓑᓘᓛᓒᓣᓎᓍᒉᓌᓘᓙᓢᒉᓘᓏᒉᒳᓊᓗᓞᓜᒉ") + A_0.Name + global::a.a("ᒉᓌᓘᓗᓝᓛᓘᓕᒗ"));
			RibbonLicenseProvider.a.Add(A_0);
		}

		// Token: 0x06000A6C RID: 2668 RVA: 0x00044E01 File Offset: 0x00043001
		internal static void a(Type A_0, object A_1)
		{
			throw new LicenseException(A_0, A_1, global::a.a("ᒬᓘᓞᓕᓍᓗᒐᓝᒉᓐᓎᓝᒉᓍᓎᓜᓒᓐᓗᒖᓝᓒᓖᓎᒉᓕᓒᓌᓎᓗᓜᓎᒉᓏᓘᓛᒉᒐ") + A_0.FullName + global::a.a("ᒐᑳᑶᒽᓛᓒᓊᓕᒉᓙᓎᓛᓒᓘᓍᒉᓑᓊᓜᒉᓎᓡᓙᓒᓛᓎᓍᒗ"));
		}

		// Token: 0x06000A6D RID: 2669 RVA: 0x00044E2C File Offset: 0x0004302C
		private string a()
		{
			string str = global::a.a("ᓠᓓᓚᓔᓊᓙᓕᓜᓓ");
			string str2 = global::a.a("ᓐᓜᓋᓊᓑᓜᓗᓓᓔ");
			string str3 = global::a.a("ᓗᓍᓐᓏᓑᓠᓗᓎᓝ");
			string str4 = global::a.a("ᓊᓖᓜᓕᓚᓙᓊᓗᓜ");
			return str + str3 + str2 + str4;
		}

		// Token: 0x06000A6E RID: 2670 RVA: 0x00044E6E File Offset: 0x0004306E
		private string b()
		{
			return global::a.a("ᒯᒠᒫᒝᒞᒡᒙᒝᒖᒯᒜᒡᒙᒖᒝᒚᒡᒙᒖᒡᒚᒭᒙᒖᒜᒟᒠᒝᒝᒯᒟᒚᒫᒪᒮᒢ");
		}

		// Token: 0x06000A6F RID: 2671 RVA: 0x00044E7C File Offset: 0x0004307C
		public override License GetLicense(LicenseContext context, Type type, object instance, bool allowExceptions)
		{
			bool flag = context.UsageMode == LicenseUsageMode.Designtime;
			RibbonLicenseProvider.a a = new RibbonLicenseProvider.a(this, type, false, flag);
			if (a != null && a.b())
			{
				if (flag)
				{
					if (a.a().c())
					{
						if (allowExceptions)
						{
							RibbonLicenseProvider.a(type, this);
						}
						else
						{
							a = null;
						}
					}
					else if (a.a().d())
					{
						new JNSAC().a(a.a().b());
					}
				}
				else if (!a.a().b() || a.a().c() || a.a().d())
				{
					RibbonLicenseProvider.a(type);
				}
			}
			if (flag && a != null && !a.b())
			{
				context.SetSavedLicenseKey(type, a.LicenseKey);
			}
			return a;
		}

		// Token: 0x040005C1 RID: 1473
		private static ArrayList a;

		// Token: 0x0200006C RID: 108
		internal class a : License
		{
			// Token: 0x06000A70 RID: 2672 RVA: 0x00044F38 File Offset: 0x00043138
			internal RibbonLicenseProvider.b a()
			{
				return this.a;
			}

			// Token: 0x06000A71 RID: 2673 RVA: 0x00044F40 File Offset: 0x00043140
			public a(RibbonLicenseProvider owner, Type type, bool trial, bool designTime)
			{
				this.a = owner;
				this.a = type;
				this.b = trial;
				this.a = designTime;
				if (trial)
				{
					this.a = new RibbonLicenseProvider.b(designTime);
				}
			}

			// Token: 0x06000A72 RID: 2674 RVA: 0x00044F7C File Offset: 0x0004317C
			internal bool a()
			{
				return this.a;
			}

			// Token: 0x170001F9 RID: 505
			// (get) Token: 0x06000A73 RID: 2675 RVA: 0x00044F84 File Offset: 0x00043184
			public override string LicenseKey
			{
				get
				{
					if (this.b)
					{
						return global::a.a("");
					}
					string str = global::a.a("ᓠᓓᓚᓔᓊᓙᓕᓜᓓ");
					string str2 = global::a.a("ᓐᓜᓋᓊᓑᓜᓗᓓᓔ");
					string str3 = global::a.a("ᓗᓍᓐᓏᓑᓠᓗᓎᓝ");
					string str4 = global::a.a("ᓊᓖᓜᓕᓚᓙᓊᓗᓜ");
					return str + str3 + str2 + str4;
				}
			}

			// Token: 0x06000A74 RID: 2676 RVA: 0x00044FD9 File Offset: 0x000431D9
			public override void Dispose()
			{
			}

			// Token: 0x06000A75 RID: 2677 RVA: 0x00044FDB File Offset: 0x000431DB
			internal bool b()
			{
				return this.b;
			}

			// Token: 0x040005C2 RID: 1474
			private RibbonLicenseProvider a;

			// Token: 0x040005C3 RID: 1475
			private Type a;

			// Token: 0x040005C4 RID: 1476
			private RibbonLicenseProvider.b a;

			// Token: 0x040005C5 RID: 1477
			private bool a;

			// Token: 0x040005C6 RID: 1478
			private bool b = true;
		}

		// Token: 0x0200006D RID: 109
		internal class b
		{
			// Token: 0x06000A76 RID: 2678 RVA: 0x00044FE4 File Offset: 0x000431E4
			internal b(bool designTime)
			{
				this.a = designTime;
				this.b = false;
				this.c = false;
				this.a = DateTime.Today;
				this.b = DateTime.Today;
				this.a = 45;
				this.a();
			}

			// Token: 0x06000A77 RID: 2679 RVA: 0x00045038 File Offset: 0x00043238
			private string a()
			{
				string str = global::a.a("ᓏᓍᓋᓜᓗᓊᓙᓚᓠ");
				string str2 = global::a.a("ᓊᓑᓜᓗᓒᓜᓔᓊᓖ");
				string str3 = global::a.a("ᓊᓑᓜᓎᓛᓗᓊᓞᓢ");
				string str4 = global::a.a("ᓜᓚᓎᓓᓍᓗᓕᓊᓙ");
				return str + str3 + str2 + str4;
			}

			// Token: 0x06000A78 RID: 2680 RVA: 0x0004507A File Offset: 0x0004327A
			internal string b()
			{
				return global::a.a("ᓂᓘᓞᒉᓑᓊᓟᓎᒉ") + (31 - this.b) + global::a.a("ᒉᓌᓊᓕᓎᓗᓍᓊᓛᒉᓍᓊᓢᓜᒉᓕᓎᓏᓝᒉᓝᓘᒉᓝᓎᓜᓝᒉᓝᓑᓎᒉᓌᓘᓗᓝᓛᓘᓕᒗ");
			}

			// Token: 0x06000A79 RID: 2681 RVA: 0x000450A3 File Offset: 0x000432A3
			internal bool a()
			{
				return this.a;
			}

			// Token: 0x06000A7A RID: 2682 RVA: 0x000450AB File Offset: 0x000432AB
			internal bool b()
			{
				return this.b;
			}

			// Token: 0x06000A7B RID: 2683 RVA: 0x000450B3 File Offset: 0x000432B3
			internal bool c()
			{
				return this.c;
			}

			// Token: 0x06000A7C RID: 2684 RVA: 0x000450BB File Offset: 0x000432BB
			internal DateTime a()
			{
				return this.a;
			}

			// Token: 0x06000A7D RID: 2685 RVA: 0x000450C3 File Offset: 0x000432C3
			internal DateTime b()
			{
				return this.b;
			}

			// Token: 0x06000A7E RID: 2686 RVA: 0x000450CB File Offset: 0x000432CB
			internal int a()
			{
				return this.a;
			}

			// Token: 0x06000A7F RID: 2687 RVA: 0x000450D3 File Offset: 0x000432D3
			internal bool d()
			{
				return this.d;
			}

			// Token: 0x06000A80 RID: 2688 RVA: 0x000450DB File Offset: 0x000432DB
			internal int b()
			{
				return this.b;
			}

			// Token: 0x06000A81 RID: 2689 RVA: 0x000450E4 File Offset: 0x000432E4
			private void a(string A_1)
			{
				this.a = this.a(A_1, new int[]
				{
					12,
					25,
					3,
					8,
					33,
					11,
					28,
					5
				}, 99);
				this.b = this.a(A_1, new int[]
				{
					34,
					22,
					6,
					4,
					15,
					29,
					19,
					16
				}, 109);
				string text = A_1.Substring(10, 1) + A_1.Substring(23, 1);
				char[] array = text.ToCharArray();
				this.a = 46;
				try
				{
					int num = (int)(array[0] - 'f');
					int num2 = (int)(array[1] - 'f');
					this.a = num * 10 + num2;
				}
				catch
				{
				}
				if (A_1.Substring(30, 1) == global::a.a("ᓠ"))
				{
					this.c = false;
				}
				else
				{
					this.c = true;
				}
				this.d = (this.b != DateTime.Today);
				if (!this.c)
				{
					TimeSpan timeSpan = DateTime.Today.Subtract(this.a);
					this.b = 32;
					try
					{
						this.b = (int)timeSpan.TotalDays;
					}
					catch
					{
					}
					if (this.d)
					{
						this.a++;
					}
					if (this.b > 31)
					{
						this.c = true;
					}
				}
			}

			// Token: 0x06000A82 RID: 2690 RVA: 0x00045234 File Offset: 0x00043434
			private string a(string A_1)
			{
				char[] array = A_1.ToCharArray();
				array = this.a(array, this.a, new int[]
				{
					12,
					25,
					3,
					8,
					33,
					11,
					28,
					5
				}, 99);
				array = this.a(array, DateTime.Today, new int[]
				{
					34,
					22,
					6,
					4,
					15,
					29,
					19,
					16
				}, 109);
				int num = this.a / 10;
				int num2 = this.a - num * 10;
				array[10] = (char)(num + 102);
				array[23] = (char)(num2 + 102);
				if (this.c)
				{
					array[30] = 'm';
				}
				else
				{
					array[30] = 'w';
				}
				return new string(array);
			}

			// Token: 0x06000A83 RID: 2691 RVA: 0x000452D0 File Offset: 0x000434D0
			private DateTime a(string A_1, int[] A_2, int A_3)
			{
				string text = global::a.a("");
				for (int i = 0; i < A_2.Length; i++)
				{
					text += A_1.Substring(A_2[i], 1);
				}
				char[] array = text.ToCharArray();
				for (int j = 0; j < array.Length; j++)
				{
					array[j] = (char)((int)array[j] - A_3);
				}
				int year = 0;
				try
				{
					int num = (int)array[0];
					int num2 = (int)array[1];
					int num3 = (int)array[2];
					int num4 = (int)array[3];
					year = num * 1000 + num2 * 100 + num3 * 10 + num4;
				}
				catch
				{
				}
				int month = 0;
				try
				{
					int num5 = (int)array[4];
					int num6 = (int)array[5];
					month = num5 * 10 + num6;
				}
				catch
				{
				}
				int day = 0;
				try
				{
					int num7 = (int)array[6];
					int num8 = (int)array[7];
					day = num7 * 10 + num8;
				}
				catch
				{
				}
				DateTime result;
				try
				{
					result = new DateTime(year, month, day);
				}
				catch
				{
					result = new DateTime(1, 1, 1);
				}
				return result;
			}

			// Token: 0x06000A84 RID: 2692 RVA: 0x000453E4 File Offset: 0x000435E4
			private char[] a(char[] A_1, DateTime A_2, int[] A_3, int A_4)
			{
				string text = A_2.ToString(global::a.a("ᓢᓢᓢᓢᒶᒶᓍᓍ"));
				char[] array = text.ToCharArray();
				for (int i = 0; i < array.Length; i++)
				{
					int num = int.Parse(array[i].ToString());
					array[i] = (char)(num + A_4);
				}
				int num2 = 0;
				for (int j = 0; j < A_3.Length; j++)
				{
					A_1[A_3[j]] = array[num2];
					num2++;
				}
				return A_1;
			}

			// Token: 0x06000A85 RID: 2693 RVA: 0x00045458 File Offset: 0x00043658
			private void a()
			{
				string str = global::a.a("ᒡᒠᒜᒠᒭᒮᒟᒡᒖᒠᒞᒚᒪᒖᒝᓌᒙᓊᒖᒡᒛᒟᒛᒖᒯᒙᒠᒞᒝᒢᒮᒡᒟᒪᒪᒝ");
				RegistryKey registryKey = null;
				string text = this.a();
				try
				{
					registryKey = Registry.ClassesRoot.OpenSubKey(global::a.a("ᒵᓒᓌᓎᓗᓜᓎᓜᓅ") + str, true);
				}
				catch
				{
				}
				if (registryKey == null)
				{
					if (this.a)
					{
						this.c = false;
						this.a = DateTime.Today;
						this.b = DateTime.Today;
						this.a = 1;
						this.b = 1;
						this.d = true;
						this.b = true;
					}
					else
					{
						this.b = false;
					}
				}
				else
				{
					text = (string)registryKey.GetValue(global::a.a(""), this.a());
					if (text == null || text.Length != 36)
					{
						this.c = true;
					}
					else if (string.Compare(text, this.a(), true) == 0)
					{
						this.c = false;
						this.a = DateTime.Today;
						this.b = DateTime.Today;
						this.a = 1;
						this.b = 1;
						this.d = true;
						this.b = true;
					}
					else
					{
						this.a(text);
						this.b = true;
					}
				}
				if (this.a || this.b)
				{
					if (registryKey == null)
					{
						registryKey = Registry.ClassesRoot.CreateSubKey(global::a.a("ᒵᓒᓌᓎᓗᓜᓎᓜᓅ") + str);
					}
					if (registryKey != null)
					{
						try
						{
							registryKey.SetValue(null, this.a(text));
							registryKey.Flush();
						}
						catch
						{
						}
						finally
						{
							registryKey.Close();
						}
					}
				}
			}

			// Token: 0x040005C7 RID: 1479
			private const int _Deleted;

			// Token: 0x040005C8 RID: 1480
			private const int $FD$F1;

			// Token: 0x040005C9 RID: 1481
			private bool a;

			// Token: 0x040005CA RID: 1482
			private bool b;

			// Token: 0x040005CB RID: 1483
			private bool c;

			// Token: 0x040005CC RID: 1484
			private DateTime a;

			// Token: 0x040005CD RID: 1485
			private DateTime b;

			// Token: 0x040005CE RID: 1486
			private int a;

			// Token: 0x040005CF RID: 1487
			private bool d = true;

			// Token: 0x040005D0 RID: 1488
			private int b;
		}
	}
}
