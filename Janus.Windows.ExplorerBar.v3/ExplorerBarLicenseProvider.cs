using System;
using System.ComponentModel;
using Janus.Windows.ExplorerBar.Design;
using Microsoft.Win32;

namespace Janus.Windows.ExplorerBar
{
	// Token: 0x02000005 RID: 5
	public class ExplorerBarLicenseProvider : LicenseProvider
	{
		// Token: 0x060001B0 RID: 432 RVA: 0x0000E8BA File Offset: 0x0000CABA
		internal static void a(Type A_0)
		{
			if (ExplorerBarLicenseProvider.a)
			{
				return;
			}
			new JNSJ().a(global::a.a("ᒽᓑᓒᓜᒉᓊᓙᓙᓕᓒᓌᓊᓝᓒᓘᓗᒉᓒᓜᒉᓞᓜᓒᓗᓐᒉᓊᓗᒉᓞᓗᓊᓞᓝᓑᓘᓛᓒᓣᓎᓍᒉᓌᓘᓙᓢᒉᓘᓏᒉᒳᓊᓗᓞᓜᒉ") + A_0.Name + global::a.a("ᒉᓌᓘᓗᓝᓛᓘᓕᒗ"));
			ExplorerBarLicenseProvider.a = true;
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x0000E8F3 File Offset: 0x0000CAF3
		internal static void a(Type A_0, object A_1)
		{
			throw new LicenseException(A_0, A_1, global::a.a("ᒬᓘᓞᓕᓍᓗᒐᓝᒉᓐᓎᓝᒉᓍᓎᓜᓒᓐᓗᒖᓝᓒᓖᓎᒉᓕᓒᓌᓎᓗᓜᓎᒉᓏᓘᓛᒉᒐ") + A_0.FullName + global::a.a("ᒐᑳᑶᒽᓛᓒᓊᓕᒉᓙᓎᓛᓒᓘᓍᒉᓑᓊᓜᒉᓎᓡᓙᓒᓛᓎᓍᒗ"));
		}

		// Token: 0x060001B2 RID: 434 RVA: 0x0000E91C File Offset: 0x0000CB1C
		private string a()
		{
			string str = global::a.a("ᓙᓕᓔᓊᓗᓜᓓᓖᓎ");
			string str2 = global::a.a("ᓐᓜᓋᓍᓟᓏᓠᓝᓚ");
			string str3 = global::a.a("ᓛᓠᓝᓜᓑᓍᓗᓓᓊ");
			string str4 = global::a.a("ᓛᓊᓏᓎᓑᓏᓍᓍᓖ");
			return str + str3 + str2 + str4;
		}

		// Token: 0x060001B3 RID: 435 RVA: 0x0000E95E File Offset: 0x0000CB5E
		private string b()
		{
			return global::a.a("ᒪᒢᒢᒯᒬᒬᒜᒡᒖᒬᒞᒟᒜᒖᒝᓍᒢᒠᒖᒫᒫᒝᒛᒖᒫᒬᒫᒝᒞᒬᒜᒡᒯᒯᒯᒟ");
		}

		// Token: 0x060001B4 RID: 436 RVA: 0x0000E96C File Offset: 0x0000CB6C
		public override License GetLicense(LicenseContext context, Type type, object instance, bool allowExceptions)
		{
			bool flag = context.UsageMode == LicenseUsageMode.Designtime;
			ExplorerBarLicenseProvider.a a = new ExplorerBarLicenseProvider.a(this, type, false, flag);
			if (a != null && a.b())
			{
				if (flag)
				{
					if (a.a().c())
					{
						if (allowExceptions)
						{
							ExplorerBarLicenseProvider.a(type, this);
						}
						else
						{
							a = null;
						}
					}
					else if (a.a().d())
					{
						new JNSJ().a(a.a().b());
					}
				}
				else if (!a.a().b() || a.a().c() || a.a().d())
				{
					ExplorerBarLicenseProvider.a(type);
				}
			}
			if (flag && a != null && !a.b())
			{
				context.SetSavedLicenseKey(type, a.LicenseKey);
			}
			return a;
		}

		// Token: 0x04000092 RID: 146
		private static bool a;

		// Token: 0x02000006 RID: 6
		internal class a : License
		{
			// Token: 0x060001B6 RID: 438 RVA: 0x0000EA2A File Offset: 0x0000CC2A
			internal ExplorerBarLicenseProvider.b a()
			{
				return this.a;
			}

			// Token: 0x060001B7 RID: 439 RVA: 0x0000EA32 File Offset: 0x0000CC32
			public a(ExplorerBarLicenseProvider owner, Type type, bool trial, bool designTime)
			{
				this.a = owner;
				this.a = type;
				this.b = trial;
				this.a = designTime;
				if (trial)
				{
					this.a = new ExplorerBarLicenseProvider.b(designTime);
				}
			}

			// Token: 0x060001B8 RID: 440 RVA: 0x0000EA6E File Offset: 0x0000CC6E
			internal bool a()
			{
				return this.a;
			}

			// Token: 0x17000049 RID: 73
			// (get) Token: 0x060001B9 RID: 441 RVA: 0x0000EA78 File Offset: 0x0000CC78
			public override string LicenseKey
			{
				get
				{
					if (this.b)
					{
						return global::a.a("");
					}
					string str = global::a.a("ᓙᓕᓔᓊᓗᓜᓓᓖᓎ");
					string str2 = global::a.a("ᓐᓜᓋᓍᓟᓏᓠᓝᓚ");
					string str3 = global::a.a("ᓛᓠᓝᓜᓑᓍᓗᓓᓊ");
					string str4 = global::a.a("ᓛᓊᓏᓎᓑᓏᓍᓍᓖ");
					return str + str3 + str2 + str4;
				}
			}

			// Token: 0x060001BA RID: 442 RVA: 0x0000EACD File Offset: 0x0000CCCD
			public override void Dispose()
			{
			}

			// Token: 0x060001BB RID: 443 RVA: 0x0000EACF File Offset: 0x0000CCCF
			internal bool b()
			{
				return this.b;
			}

			// Token: 0x04000093 RID: 147
			private ExplorerBarLicenseProvider a;

			// Token: 0x04000094 RID: 148
			private Type a;

			// Token: 0x04000095 RID: 149
			private ExplorerBarLicenseProvider.b a;

			// Token: 0x04000096 RID: 150
			private bool a;

			// Token: 0x04000097 RID: 151
			private bool b = true;
		}

		// Token: 0x02000022 RID: 34
		internal class b
		{
			// Token: 0x0600042E RID: 1070 RVA: 0x00019700 File Offset: 0x00017900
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

			// Token: 0x0600042F RID: 1071 RVA: 0x00019754 File Offset: 0x00017954
			private string a()
			{
				string str = global::a.a("ᓔᓎᓕᓠᓖᓊᓑᓜᓗ");
				string str2 = global::a.a("ᓊᓕᓜᓖᓕᓊᓓᓜᓋ");
				string str3 = global::a.a("ᓛᓙᓚᓠᓎᓞᓝᓛᓗ");
				string str4 = global::a.a("ᓍᓑᓗᓛᓠᓊᓡᓓᓜ");
				return str + str3 + str2 + str4;
			}

			// Token: 0x06000430 RID: 1072 RVA: 0x00019796 File Offset: 0x00017996
			internal string b()
			{
				return global::a.a("ᓂᓘᓞᒉᓑᓊᓟᓎᒉ") + (31 - this.b) + global::a.a("ᒉᓌᓊᓕᓎᓗᓍᓊᓛᒉᓍᓊᓢᓜᒉᓕᓎᓏᓝᒉᓝᓘᒉᓝᓎᓜᓝᒉᓝᓑᓎᒉᓌᓘᓗᓝᓛᓘᓕᒗ");
			}

			// Token: 0x06000431 RID: 1073 RVA: 0x000197BF File Offset: 0x000179BF
			internal bool a()
			{
				return this.a;
			}

			// Token: 0x06000432 RID: 1074 RVA: 0x000197C7 File Offset: 0x000179C7
			internal bool b()
			{
				return this.b;
			}

			// Token: 0x06000433 RID: 1075 RVA: 0x000197CF File Offset: 0x000179CF
			internal bool c()
			{
				return this.c;
			}

			// Token: 0x06000434 RID: 1076 RVA: 0x000197D7 File Offset: 0x000179D7
			internal DateTime a()
			{
				return this.a;
			}

			// Token: 0x06000435 RID: 1077 RVA: 0x000197DF File Offset: 0x000179DF
			internal DateTime b()
			{
				return this.b;
			}

			// Token: 0x06000436 RID: 1078 RVA: 0x000197E7 File Offset: 0x000179E7
			internal int a()
			{
				return this.a;
			}

			// Token: 0x06000437 RID: 1079 RVA: 0x000197EF File Offset: 0x000179EF
			internal bool d()
			{
				return this.d;
			}

			// Token: 0x06000438 RID: 1080 RVA: 0x000197F7 File Offset: 0x000179F7
			internal int b()
			{
				return this.b;
			}

			// Token: 0x06000439 RID: 1081 RVA: 0x00019800 File Offset: 0x00017A00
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

			// Token: 0x0600043A RID: 1082 RVA: 0x00019950 File Offset: 0x00017B50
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

			// Token: 0x0600043B RID: 1083 RVA: 0x000199EC File Offset: 0x00017BEC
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

			// Token: 0x0600043C RID: 1084 RVA: 0x00019B00 File Offset: 0x00017D00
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

			// Token: 0x0600043D RID: 1085 RVA: 0x00019B74 File Offset: 0x00017D74
			private void a()
			{
				string str = global::a.a("ᒞᒮᒭᒜᒭᒢᒪᒜᒖᒙᒡᒢᒙᒖᒝᒜᒡᒞᒖᒪᒟᒫᒫᒖᒟᒯᒢᒚᒞᒮᒝᒡᒝᒭᒙᒢ");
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

			// Token: 0x040001ED RID: 493
			private const int _Deleted;

			// Token: 0x040001EE RID: 494
			private const int $FD$258;

			// Token: 0x040001EF RID: 495
			private bool a;

			// Token: 0x040001F0 RID: 496
			private bool b;

			// Token: 0x040001F1 RID: 497
			private bool c;

			// Token: 0x040001F2 RID: 498
			private DateTime a;

			// Token: 0x040001F3 RID: 499
			private DateTime b;

			// Token: 0x040001F4 RID: 500
			private int a;

			// Token: 0x040001F5 RID: 501
			private bool d = true;

			// Token: 0x040001F6 RID: 502
			private int b;
		}
	}
}
