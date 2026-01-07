using System;
using System.Collections;
using System.ComponentModel;
using Janus.Windows.TimeLine.Design;
using Microsoft.Win32;

namespace Janus.Windows.TimeLine
{
	// Token: 0x02000071 RID: 113
	public class TimeLineLicenseProvider : LicenseProvider
	{
		// Token: 0x0600097C RID: 2428 RVA: 0x00035C80 File Offset: 0x00033E80
		internal static void a(Type A_0)
		{
			if (TimeLineLicenseProvider.a != null)
			{
				if (TimeLineLicenseProvider.a.Contains(A_0))
				{
					return;
				}
			}
			else
			{
				TimeLineLicenseProvider.a = new ArrayList();
			}
			new JNSAS().a(global::a.a("ᒽᓑᓒᓜᒉᓊᓙᓙᓕᓒᓌᓊᓝᓒᓘᓗᒉᓒᓜᒉᓞᓜᓒᓗᓐᒉᓊᓗᒉᓞᓗᓊᓞᓝᓑᓘᓛᓒᓣᓎᓍᒉᓌᓘᓙᓢᒉᓘᓏᒉᒳᓊᓗᓞᓜᒉ") + A_0.Name + global::a.a("ᒉᓌᓘᓗᓝᓛᓘᓕᒗ"));
			TimeLineLicenseProvider.a.Add(A_0);
		}

		// Token: 0x0600097D RID: 2429 RVA: 0x00035CE1 File Offset: 0x00033EE1
		internal static void a(Type A_0, object A_1)
		{
			throw new LicenseException(A_0, A_1, global::a.a("ᒬᓘᓞᓕᓍᓗᒐᓝᒉᓐᓎᓝᒉᓍᓎᓜᓒᓐᓗᒖᓝᓒᓖᓎᒉᓕᓒᓌᓎᓗᓜᓎᒉᓏᓘᓛᒉᒐ") + A_0.FullName + global::a.a("ᒐᑳᑶᒽᓛᓒᓊᓕᒉᓙᓎᓛᓒᓘᓍᒉᓑᓊᓜᒉᓎᓡᓙᓒᓛᓎᓍᒗ"));
		}

		// Token: 0x0600097E RID: 2430 RVA: 0x00035D0C File Offset: 0x00033F0C
		private string a()
		{
			string str = global::a.a("ᓠᓔᓒᓙᓕᓊᓓᓜᓗ");
			string str2 = global::a.a("ᓖᓙᓠᓊᓜᓑᓗᓛᓑ");
			string str3 = global::a.a("ᓔᓗᓠᓗᓊᓑᓜᓖᓗ");
			string str4 = global::a.a("ᓠᓠᓔᓊᓜᓎᓍᓗᓏ");
			return str + str3 + str2 + str4;
		}

		// Token: 0x0600097F RID: 2431 RVA: 0x00035D4E File Offset: 0x00033F4E
		private string b()
		{
			return global::a.a("ᒬᒬᒞᒜᒬᒯᒞᒠᒖᒝᒫᒭᒯᒖᒝᒢᒛᒢᒖᒫᒬᒢᒪᒖᒡᒞᒠᒙᒛᒫᒜᒫᒯᒜᒝᒮ");
		}

		// Token: 0x06000980 RID: 2432 RVA: 0x00035D5C File Offset: 0x00033F5C
		public override License GetLicense(LicenseContext context, Type type, object instance, bool allowExceptions)
		{
			bool flag = context.UsageMode == LicenseUsageMode.Designtime;
			TimeLineLicenseProvider.a a = new TimeLineLicenseProvider.a(this, type, false, flag);
			if (a != null && a.b())
			{
				if (flag)
				{
					if (a.a().c())
					{
						if (allowExceptions)
						{
							TimeLineLicenseProvider.a(type, this);
						}
						else
						{
							a = null;
						}
					}
					else if (a.a().d())
					{
						new JNSAS().a(a.a().b());
					}
				}
				else if (!a.a().b() || a.a().c() || a.a().d())
				{
					TimeLineLicenseProvider.a(type);
				}
			}
			if (flag && a != null && !a.b())
			{
				context.SetSavedLicenseKey(type, a.LicenseKey);
			}
			return a;
		}

		// Token: 0x040003EE RID: 1006
		private static ArrayList a;

		// Token: 0x02000072 RID: 114
		internal class a : License
		{
			// Token: 0x06000981 RID: 2433 RVA: 0x00035E18 File Offset: 0x00034018
			internal TimeLineLicenseProvider.b a()
			{
				return this.a;
			}

			// Token: 0x06000982 RID: 2434 RVA: 0x00035E20 File Offset: 0x00034020
			public a(TimeLineLicenseProvider owner, Type type, bool trial, bool designTime)
			{
				this.a = owner;
				this.a = type;
				this.b = trial;
				this.a = designTime;
				if (trial)
				{
					this.a = new TimeLineLicenseProvider.b(designTime);
				}
			}

			// Token: 0x06000983 RID: 2435 RVA: 0x00035E5C File Offset: 0x0003405C
			internal bool a()
			{
				return this.a;
			}

			// Token: 0x17000202 RID: 514
			// (get) Token: 0x06000984 RID: 2436 RVA: 0x00035E64 File Offset: 0x00034064
			public override string LicenseKey
			{
				get
				{
					if (this.b)
					{
						return global::a.a("");
					}
					string str = global::a.a("ᓠᓔᓒᓙᓕᓊᓓᓜᓗ");
					string str2 = global::a.a("ᓖᓙᓠᓊᓜᓑᓗᓛᓑ");
					string str3 = global::a.a("ᓔᓗᓠᓗᓊᓑᓜᓖᓗ");
					string str4 = global::a.a("ᓠᓠᓔᓊᓜᓎᓍᓗᓏ");
					return str + str3 + str2 + str4;
				}
			}

			// Token: 0x06000985 RID: 2437 RVA: 0x00035EB9 File Offset: 0x000340B9
			public override void Dispose()
			{
			}

			// Token: 0x06000986 RID: 2438 RVA: 0x00035EBB File Offset: 0x000340BB
			internal bool b()
			{
				return this.b;
			}

			// Token: 0x040003EF RID: 1007
			private TimeLineLicenseProvider a;

			// Token: 0x040003F0 RID: 1008
			private Type a;

			// Token: 0x040003F1 RID: 1009
			private TimeLineLicenseProvider.b a;

			// Token: 0x040003F2 RID: 1010
			private bool a;

			// Token: 0x040003F3 RID: 1011
			private bool b = true;
		}

		// Token: 0x02000073 RID: 115
		internal class b
		{
			// Token: 0x06000987 RID: 2439 RVA: 0x00035EC4 File Offset: 0x000340C4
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

			// Token: 0x06000988 RID: 2440 RVA: 0x00035F18 File Offset: 0x00034118
			private string a()
			{
				string str = global::a.a("ᓡᓐᓜᓑᓊᓗᓜᓋᓎ");
				string str2 = global::a.a("ᓝᓎᓑᓠᓋᓊᓓᓜᓗ");
				string str3 = global::a.a("ᓝᓠᓓᓊᓔᓙᓕᓢᓛ");
				string str4 = global::a.a("ᓖᓜᓑᓚᓠᓊᓐᓜᓋ");
				return str + str3 + str2 + str4;
			}

			// Token: 0x06000989 RID: 2441 RVA: 0x00035F5A File Offset: 0x0003415A
			internal string b()
			{
				return global::a.a("ᓂᓘᓞᒉᓑᓊᓟᓎᒉ") + (31 - this.b) + global::a.a("ᒉᓌᓊᓕᓎᓗᓍᓊᓛᒉᓍᓊᓢᓜᒉᓕᓎᓏᓝᒉᓝᓘᒉᓝᓎᓜᓝᒉᓝᓑᓎᒉᓌᓘᓗᓝᓛᓘᓕᒗ");
			}

			// Token: 0x0600098A RID: 2442 RVA: 0x00035F83 File Offset: 0x00034183
			internal bool a()
			{
				return this.a;
			}

			// Token: 0x0600098B RID: 2443 RVA: 0x00035F8B File Offset: 0x0003418B
			internal bool b()
			{
				return this.b;
			}

			// Token: 0x0600098C RID: 2444 RVA: 0x00035F93 File Offset: 0x00034193
			internal bool c()
			{
				return this.c;
			}

			// Token: 0x0600098D RID: 2445 RVA: 0x00035F9B File Offset: 0x0003419B
			internal DateTime a()
			{
				return this.a;
			}

			// Token: 0x0600098E RID: 2446 RVA: 0x00035FA3 File Offset: 0x000341A3
			internal DateTime b()
			{
				return this.b;
			}

			// Token: 0x0600098F RID: 2447 RVA: 0x00035FAB File Offset: 0x000341AB
			internal int a()
			{
				return this.a;
			}

			// Token: 0x06000990 RID: 2448 RVA: 0x00035FB3 File Offset: 0x000341B3
			internal bool d()
			{
				return this.d;
			}

			// Token: 0x06000991 RID: 2449 RVA: 0x00035FBB File Offset: 0x000341BB
			internal int b()
			{
				return this.b;
			}

			// Token: 0x06000992 RID: 2450 RVA: 0x00035FC4 File Offset: 0x000341C4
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

			// Token: 0x06000993 RID: 2451 RVA: 0x00036114 File Offset: 0x00034314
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

			// Token: 0x06000994 RID: 2452 RVA: 0x000361B0 File Offset: 0x000343B0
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

			// Token: 0x06000995 RID: 2453 RVA: 0x000362C4 File Offset: 0x000344C4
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

			// Token: 0x06000996 RID: 2454 RVA: 0x00036338 File Offset: 0x00034538
			private void a()
			{
				string str = global::a.a("ᒭᒪᒯᒮᒯᒮᒡᒙᒖᒚᒝᒡᒪᒖᒝᒙᓌᒡᒖᒢᒭᒝᒠᒖᒜᒬᒞᒛᒡᒡᒞᒢᒜᒯᒙᒡ");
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

			// Token: 0x040003F4 RID: 1012
			private const int _Deleted;

			// Token: 0x040003F5 RID: 1013
			private const int $FD$110;

			// Token: 0x040003F6 RID: 1014
			private bool a;

			// Token: 0x040003F7 RID: 1015
			private bool b;

			// Token: 0x040003F8 RID: 1016
			private bool c;

			// Token: 0x040003F9 RID: 1017
			private DateTime a;

			// Token: 0x040003FA RID: 1018
			private DateTime b;

			// Token: 0x040003FB RID: 1019
			private int a;

			// Token: 0x040003FC RID: 1020
			private bool d = true;

			// Token: 0x040003FD RID: 1021
			private int b;
		}
	}
}
