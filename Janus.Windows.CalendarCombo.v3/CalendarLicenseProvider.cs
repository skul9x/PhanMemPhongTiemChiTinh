using System;
using System.ComponentModel;
using Microsoft.Win32;

namespace Janus.Windows.CalendarCombo
{
	// Token: 0x0200000B RID: 11
	public class CalendarLicenseProvider : LicenseProvider
	{
		// Token: 0x0600014B RID: 331 RVA: 0x00007FE8 File Offset: 0x000061E8
		internal static void a(Type A_0)
		{
			if (CalendarLicenseProvider.a)
			{
				return;
			}
			new JNSH().a(global::a.a("ᒽᓑᓒᓜᒉᓊᓙᓙᓕᓒᓌᓊᓝᓒᓘᓗᒉᓒᓜᒉᓞᓜᓒᓗᓐᒉᓊᓗᒉᓞᓗᓊᓞᓝᓑᓘᓛᓒᓣᓎᓍᒉᓌᓘᓙᓢᒉᓘᓏᒉᒳᓊᓗᓞᓜᒉ") + A_0.Name + global::a.a("ᒉᓌᓘᓗᓝᓛᓘᓕᒗ"));
			CalendarLicenseProvider.a = true;
		}

		// Token: 0x0600014C RID: 332 RVA: 0x00008021 File Offset: 0x00006221
		internal static void a(Type A_0, object A_1)
		{
			throw new LicenseException(A_0, A_1, global::a.a("ᒬᓘᓞᓕᓍᓗᒐᓝᒉᓐᓎᓝᒉᓍᓎᓜᓒᓐᓗᒖᓝᓒᓖᓎᒉᓕᓒᓌᓎᓗᓜᓎᒉᓏᓘᓛᒉᒐ") + A_0.FullName + global::a.a("ᒐᑳᑶᒽᓛᓒᓊᓕᒉᓙᓎᓛᓒᓘᓍᒉᓑᓊᓜᒉᓎᓡᓙᓒᓛᓎᓍᒗ"));
		}

		// Token: 0x0600014D RID: 333 RVA: 0x0000804C File Offset: 0x0000624C
		private string a()
		{
			string str = global::a.a("ᓓᓠᓊᓗᓔᓖᓒᓠᓊ");
			string str2 = global::a.a("ᓊᓜᓗᓓᓔᓠᓔᓐᓏ");
			string str3 = global::a.a("ᓣᓡᓌᓋᓗᓕᓙᓛᓠ");
			string str4 = global::a.a("ᓊᓜᓋᓗᓠᓝᓛᓒᓠ");
			return str + str3 + str2 + str4;
		}

		// Token: 0x0600014E RID: 334 RVA: 0x0000808E File Offset: 0x0000628E
		private string b()
		{
			return global::a.a("ᒮᒠᒟᒠᒛᒬᒝᒜᒖᒛᒭᒯᒜᒖᒝᓋᓍᒝᒖᒫᒭᒡᒚᒖᒯᒡᒪᒠᒫᒬᒬᒫᒮᒫᒢᒚ");
		}

		// Token: 0x0600014F RID: 335 RVA: 0x0000809C File Offset: 0x0000629C
		public override License GetLicense(LicenseContext context, Type type, object instance, bool allowExceptions)
		{
			bool flag = context.UsageMode == LicenseUsageMode.Designtime;
			CalendarLicenseProvider.a a = new CalendarLicenseProvider.a(this, type, false, flag);
			if (a != null && a.b())
			{
				if (flag)
				{
					if (a.a().c())
					{
						if (allowExceptions)
						{
							CalendarLicenseProvider.a(type, this);
						}
						else
						{
							a = null;
						}
					}
					else if (a.a().d())
					{
						new JNSH().a(a.a().b());
					}
				}
				else if (!a.a().b() || a.a().c() || a.a().d())
				{
					CalendarLicenseProvider.a(type);
				}
			}
			if (flag && a != null && !a.b())
			{
				context.SetSavedLicenseKey(type, a.LicenseKey);
			}
			return a;
		}

		// Token: 0x04000051 RID: 81
		private static bool a;

		// Token: 0x0200000C RID: 12
		internal class a : License
		{
			// Token: 0x06000151 RID: 337 RVA: 0x0000815A File Offset: 0x0000635A
			internal CalendarLicenseProvider.b a()
			{
				return this.a;
			}

			// Token: 0x06000152 RID: 338 RVA: 0x00008162 File Offset: 0x00006362
			public a(CalendarLicenseProvider owner, Type type, bool trial, bool designTime)
			{
				this.a = owner;
				this.a = type;
				this.b = trial;
				this.a = designTime;
				if (trial)
				{
					this.a = new CalendarLicenseProvider.b(designTime);
				}
			}

			// Token: 0x06000153 RID: 339 RVA: 0x0000819E File Offset: 0x0000639E
			internal bool a()
			{
				return this.a;
			}

			// Token: 0x17000045 RID: 69
			// (get) Token: 0x06000154 RID: 340 RVA: 0x000081A8 File Offset: 0x000063A8
			public override string LicenseKey
			{
				get
				{
					if (this.b)
					{
						return global::a.a("");
					}
					string str = global::a.a("ᓓᓠᓊᓗᓔᓖᓒᓠᓊ");
					string str2 = global::a.a("ᓊᓜᓗᓓᓔᓠᓔᓐᓏ");
					string str3 = global::a.a("ᓣᓡᓌᓋᓗᓕᓙᓛᓠ");
					string str4 = global::a.a("ᓊᓜᓋᓗᓠᓝᓛᓒᓠ");
					return str + str3 + str2 + str4;
				}
			}

			// Token: 0x06000155 RID: 341 RVA: 0x000081FD File Offset: 0x000063FD
			public override void Dispose()
			{
			}

			// Token: 0x06000156 RID: 342 RVA: 0x000081FF File Offset: 0x000063FF
			internal bool b()
			{
				return this.b;
			}

			// Token: 0x04000052 RID: 82
			private CalendarLicenseProvider a;

			// Token: 0x04000053 RID: 83
			private Type a;

			// Token: 0x04000054 RID: 84
			private CalendarLicenseProvider.b a;

			// Token: 0x04000055 RID: 85
			private bool a;

			// Token: 0x04000056 RID: 86
			private bool b = true;
		}

		// Token: 0x0200000D RID: 13
		internal class b
		{
			// Token: 0x06000157 RID: 343 RVA: 0x00008208 File Offset: 0x00006408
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

			// Token: 0x06000158 RID: 344 RVA: 0x0000825C File Offset: 0x0000645C
			private string a()
			{
				string str = global::a.a("ᓎᓠᓚᓊᓗᓓᓊᓔᓜ");
				string str2 = global::a.a("ᓎᓛᓝᓢᓓᓜᓗᓔᓕ");
				string str3 = global::a.a("ᓏᓍᓐᓌᓋᓡᓟᓣᓙ");
				string str4 = global::a.a("ᓙᓔᓊᓜᓍᓋᓌᓖᓗ");
				return str + str3 + str2 + str4;
			}

			// Token: 0x06000159 RID: 345 RVA: 0x0000829E File Offset: 0x0000649E
			internal string b()
			{
				return global::a.a("ᓂᓘᓞᒉᓑᓊᓟᓎᒉ") + (31 - this.b) + global::a.a("ᒉᓌᓊᓕᓎᓗᓍᓊᓛᒉᓍᓊᓢᓜᒉᓕᓎᓏᓝᒉᓝᓘᒉᓝᓎᓜᓝᒉᓝᓑᓎᒉᓌᓘᓗᓝᓛᓘᓕᒗ");
			}

			// Token: 0x0600015A RID: 346 RVA: 0x000082C7 File Offset: 0x000064C7
			internal bool a()
			{
				return this.a;
			}

			// Token: 0x0600015B RID: 347 RVA: 0x000082CF File Offset: 0x000064CF
			internal bool b()
			{
				return this.b;
			}

			// Token: 0x0600015C RID: 348 RVA: 0x000082D7 File Offset: 0x000064D7
			internal bool c()
			{
				return this.c;
			}

			// Token: 0x0600015D RID: 349 RVA: 0x000082DF File Offset: 0x000064DF
			internal DateTime a()
			{
				return this.a;
			}

			// Token: 0x0600015E RID: 350 RVA: 0x000082E7 File Offset: 0x000064E7
			internal DateTime b()
			{
				return this.b;
			}

			// Token: 0x0600015F RID: 351 RVA: 0x000082EF File Offset: 0x000064EF
			internal int a()
			{
				return this.a;
			}

			// Token: 0x06000160 RID: 352 RVA: 0x000082F7 File Offset: 0x000064F7
			internal bool d()
			{
				return this.d;
			}

			// Token: 0x06000161 RID: 353 RVA: 0x000082FF File Offset: 0x000064FF
			internal int b()
			{
				return this.b;
			}

			// Token: 0x06000162 RID: 354 RVA: 0x00008308 File Offset: 0x00006508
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

			// Token: 0x06000163 RID: 355 RVA: 0x00008458 File Offset: 0x00006658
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

			// Token: 0x06000164 RID: 356 RVA: 0x000084F4 File Offset: 0x000066F4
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

			// Token: 0x06000165 RID: 357 RVA: 0x00008608 File Offset: 0x00006808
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

			// Token: 0x06000166 RID: 358 RVA: 0x0000867C File Offset: 0x0000687C
			private void a()
			{
				string str = global::a.a("ᒜᒡᒮᒠᒝᒫᒛᒢᒖᒭᒮᒛᒝᒖᒝᒢᒙᒡᒖᒡᒢᒮᒞᒖᒮᒮᒛᒪᒯᒚᒟᒜᒟᒮᒝᒠ");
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

			// Token: 0x04000057 RID: 87
			private const int _Deleted;

			// Token: 0x04000058 RID: 88
			private const int $FD$E;

			// Token: 0x04000059 RID: 89
			private bool a;

			// Token: 0x0400005A RID: 90
			private bool b;

			// Token: 0x0400005B RID: 91
			private bool c;

			// Token: 0x0400005C RID: 92
			private DateTime a;

			// Token: 0x0400005D RID: 93
			private DateTime b;

			// Token: 0x0400005E RID: 94
			private int a;

			// Token: 0x0400005F RID: 95
			private bool d = true;

			// Token: 0x04000060 RID: 96
			private int b;
		}
	}
}
