using System;
using System.Collections;
using System.ComponentModel;
using Janus.Windows.Schedule.Design;
using Microsoft.Win32;

namespace Janus.Windows.Schedule
{
	// Token: 0x0200005D RID: 93
	public class ScheduleLicenseProvider : LicenseProvider
	{
		// Token: 0x060009E3 RID: 2531 RVA: 0x0004CD5C File Offset: 0x0004AF5C
		internal static void a(Type A_0)
		{
			if (ScheduleLicenseProvider.a != null)
			{
				if (ScheduleLicenseProvider.a.Contains(A_0))
				{
					return;
				}
			}
			else
			{
				ScheduleLicenseProvider.a = new ArrayList();
			}
			new JNSE().a(global::a.a("ᒽᓑᓒᓜᒉᓊᓙᓙᓕᓒᓌᓊᓝᓒᓘᓗᒉᓒᓜᒉᓞᓜᓒᓗᓐᒉᓊᓗᒉᓞᓗᓊᓞᓝᓑᓘᓛᓒᓣᓎᓍᒉᓌᓘᓙᓢᒉᓘᓏᒉᒳᓊᓗᓞᓜᒉ") + A_0.Name + global::a.a("ᒉᓌᓘᓗᓝᓛᓘᓕᒗ"));
			ScheduleLicenseProvider.a = new ArrayList();
		}

		// Token: 0x060009E4 RID: 2532 RVA: 0x0004CDBB File Offset: 0x0004AFBB
		internal static void a(Type A_0, object A_1)
		{
			throw new LicenseException(A_0, A_1, global::a.a("ᒬᓘᓞᓕᓍᓗᒐᓝᒉᓐᓎᓝᒉᓍᓎᓜᓒᓐᓗᒖᓝᓒᓖᓎᒉᓕᓒᓌᓎᓗᓜᓎᒉᓏᓘᓛᒉᒐ") + A_0.FullName + global::a.a("ᒐᑳᒽᓛᓒᓊᓕᒉᓙᓎᓛᓒᓘᓍᒉᓑᓊᓜᒉᓎᓡᓙᓒᓛᓎᓍᒗ"));
		}

		// Token: 0x060009E5 RID: 2533 RVA: 0x0004CDE4 File Offset: 0x0004AFE4
		private string a()
		{
			string str = global::a.a("ᓗᓑᓊᓐᓜᓋᓌᓗᓜ");
			string str2 = global::a.a("ᓖᓕᓙᓒᓛᓢᓠᓑᓜ");
			string str3 = global::a.a("ᓠᓚᓊᓜᓒᓓᓍᓑᓊ");
			string str4 = global::a.a("ᓗᓝᓐᓍᓗᓊᓔᓜᓖ");
			return str + str3 + str2 + str4;
		}

		// Token: 0x060009E6 RID: 2534 RVA: 0x0004CE26 File Offset: 0x0004B026
		private string b()
		{
			return global::a.a("ᒮᒞᒯᒡᒞᒭᒬᒫᒖᒞᒜᒪᒛᒖᒝᒢᓊᒚᒖᒢᒟᒡᒪᒖᒚᒬᒞᒜᒫᒠᒜᒢᒭᒭᒯᒢ");
		}

		// Token: 0x060009E7 RID: 2535 RVA: 0x0004CE34 File Offset: 0x0004B034
		public override License GetLicense(LicenseContext context, Type type, object instance, bool allowExceptions)
		{
			bool flag = context.UsageMode == LicenseUsageMode.Designtime;
			ScheduleLicenseProvider.a a = new ScheduleLicenseProvider.a(this, type, false, flag);
			if (a != null && a.b())
			{
				if (flag)
				{
					if (a.a().c())
					{
						if (allowExceptions)
						{
							ScheduleLicenseProvider.a(type, this);
						}
						else
						{
							a = null;
						}
					}
					else if (a.a().d())
					{
						new JNSE().a(a.a().b());
					}
				}
				else if (!a.a().b() || a.a().c() || a.a().d())
				{
					ScheduleLicenseProvider.a(type);
				}
			}
			if (flag && a != null && !a.b())
			{
				context.SetSavedLicenseKey(type, a.LicenseKey);
			}
			return a;
		}

		// Token: 0x04000482 RID: 1154
		private static ArrayList a;

		// Token: 0x0200005E RID: 94
		internal class b
		{
			// Token: 0x060009E8 RID: 2536 RVA: 0x0004CEF0 File Offset: 0x0004B0F0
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

			// Token: 0x060009E9 RID: 2537 RVA: 0x0004CF44 File Offset: 0x0004B144
			private string a()
			{
				string str = global::a.a("ᓐᓜᓑᓜᓍᓐᓋᓎᓝ");
				string str2 = global::a.a("ᓝᓞᓗᓊᓖᓣᓡᓟᓋ");
				string str3 = global::a.a("ᓠᓑᓊᓙᓕᓠᓒᓛᓢ");
				string str4 = global::a.a("ᓍᓏᓠᓝᓊᓏᓜᓕᓍ");
				return str + str3 + str2 + str4;
			}

			// Token: 0x060009EA RID: 2538 RVA: 0x0004CF86 File Offset: 0x0004B186
			internal string b()
			{
				return global::a.a("ᓂᓘᓞᒉᓑᓊᓟᓎᒉ") + (31 - this.b) + global::a.a("ᒉᓌᓊᓕᓎᓗᓍᓊᓛᒉᓍᓊᓢᓜᒉᓕᓎᓏᓝᒉᓝᓘᒉᓝᓎᓜᓝᒉᓝᓑᓎᒉᓌᓘᓗᓝᓛᓘᓕᒗ");
			}

			// Token: 0x060009EB RID: 2539 RVA: 0x0004CFAF File Offset: 0x0004B1AF
			internal bool a()
			{
				return this.a;
			}

			// Token: 0x060009EC RID: 2540 RVA: 0x0004CFB7 File Offset: 0x0004B1B7
			internal bool b()
			{
				return this.b;
			}

			// Token: 0x060009ED RID: 2541 RVA: 0x0004CFBF File Offset: 0x0004B1BF
			internal bool c()
			{
				return this.c;
			}

			// Token: 0x060009EE RID: 2542 RVA: 0x0004CFC7 File Offset: 0x0004B1C7
			internal DateTime a()
			{
				return this.a;
			}

			// Token: 0x060009EF RID: 2543 RVA: 0x0004CFCF File Offset: 0x0004B1CF
			internal DateTime b()
			{
				return this.b;
			}

			// Token: 0x060009F0 RID: 2544 RVA: 0x0004CFD7 File Offset: 0x0004B1D7
			internal int a()
			{
				return this.a;
			}

			// Token: 0x060009F1 RID: 2545 RVA: 0x0004CFDF File Offset: 0x0004B1DF
			internal bool d()
			{
				return this.d;
			}

			// Token: 0x060009F2 RID: 2546 RVA: 0x0004CFE7 File Offset: 0x0004B1E7
			internal int b()
			{
				return this.b;
			}

			// Token: 0x060009F3 RID: 2547 RVA: 0x0004CFF0 File Offset: 0x0004B1F0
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

			// Token: 0x060009F4 RID: 2548 RVA: 0x0004D140 File Offset: 0x0004B340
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

			// Token: 0x060009F5 RID: 2549 RVA: 0x0004D1DC File Offset: 0x0004B3DC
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

			// Token: 0x060009F6 RID: 2550 RVA: 0x0004D2F0 File Offset: 0x0004B4F0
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

			// Token: 0x060009F7 RID: 2551 RVA: 0x0004D364 File Offset: 0x0004B564
			private void a()
			{
				string str = global::a.a("ᒝᒮᒯᒬᒮᒫᒡᒞᒖᒪᒫᒞᒚᒖᒝᓌᒠᒛᒖᒪᒞᒠᒟᒖᒮᒠᒞᒙᒭᒬᒯᒛᒯᒜᒜᒜ");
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

			// Token: 0x04000483 RID: 1155
			private const int _Deleted;

			// Token: 0x04000484 RID: 1156
			private const int $FD$106;

			// Token: 0x04000485 RID: 1157
			private bool a;

			// Token: 0x04000486 RID: 1158
			private bool b;

			// Token: 0x04000487 RID: 1159
			private bool c;

			// Token: 0x04000488 RID: 1160
			private DateTime a;

			// Token: 0x04000489 RID: 1161
			private DateTime b;

			// Token: 0x0400048A RID: 1162
			private int a;

			// Token: 0x0400048B RID: 1163
			private bool d = true;

			// Token: 0x0400048C RID: 1164
			private int b;
		}

		// Token: 0x02000069 RID: 105
		internal class a : License
		{
			// Token: 0x06000A6F RID: 2671 RVA: 0x00050E8E File Offset: 0x0004F08E
			internal ScheduleLicenseProvider.b a()
			{
				return this.a;
			}

			// Token: 0x06000A70 RID: 2672 RVA: 0x00050E96 File Offset: 0x0004F096
			public a(ScheduleLicenseProvider owner, Type type, bool trial, bool designTime)
			{
				this.a = owner;
				this.a = type;
				this.b = trial;
				this.a = designTime;
				if (trial)
				{
					this.a = new ScheduleLicenseProvider.b(designTime);
				}
			}

			// Token: 0x06000A71 RID: 2673 RVA: 0x00050ED2 File Offset: 0x0004F0D2
			internal bool a()
			{
				return this.a;
			}

			// Token: 0x170001F4 RID: 500
			// (get) Token: 0x06000A72 RID: 2674 RVA: 0x00050EDC File Offset: 0x0004F0DC
			public override string LicenseKey
			{
				get
				{
					if (this.b)
					{
						return global::a.a("");
					}
					string str = global::a.a("ᓗᓑᓊᓐᓜᓋᓌᓗᓜ");
					string str2 = global::a.a("ᓖᓕᓙᓒᓛᓢᓠᓑᓜ");
					string str3 = global::a.a("ᓠᓚᓊᓜᓒᓓᓍᓑᓊ");
					string str4 = global::a.a("ᓗᓝᓐᓍᓗᓊᓔᓜᓖ");
					return str + str3 + str2 + str4;
				}
			}

			// Token: 0x06000A73 RID: 2675 RVA: 0x00050F31 File Offset: 0x0004F131
			public override void Dispose()
			{
			}

			// Token: 0x06000A74 RID: 2676 RVA: 0x00050F33 File Offset: 0x0004F133
			internal bool b()
			{
				return this.b;
			}

			// Token: 0x040004F6 RID: 1270
			private ScheduleLicenseProvider a;

			// Token: 0x040004F7 RID: 1271
			private Type a;

			// Token: 0x040004F8 RID: 1272
			private ScheduleLicenseProvider.b a;

			// Token: 0x040004F9 RID: 1273
			private bool a;

			// Token: 0x040004FA RID: 1274
			private bool b = true;
		}
	}
}
