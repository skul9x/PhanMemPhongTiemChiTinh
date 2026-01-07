using System;
using System.Collections;
using System.ComponentModel;
using Janus.Windows.GridEX.Design;
using Microsoft.Win32;

namespace Janus.Windows.GridEX
{
	// Token: 0x02000014 RID: 20
	public class GridEXLicenseProvider : LicenseProvider
	{
		// Token: 0x0600082F RID: 2095 RVA: 0x00044A70 File Offset: 0x00042C70
		internal static void a(Type A_0)
		{
			if (GridEXLicenseProvider.a != null)
			{
				if (GridEXLicenseProvider.a.Contains(A_0))
				{
					return;
				}
			}
			else
			{
				GridEXLicenseProvider.a = new ArrayList();
			}
			new JNSDY().a(global::a.a("ᒽᓑᓒᓜᒉᓊᓙᓙᓕᓒᓌᓊᓝᓒᓘᓗᒉᓒᓜᒉᓞᓜᓒᓗᓐᒉᓊᓗᒉᓞᓗᓊᓞᓝᓑᓘᓛᓒᓣᓎᓍᒉᓌᓘᓙᓢᒉᓘᓏᒉᒳᓊᓗᓞᓜᒉ") + A_0.Name + global::a.a("ᒉᓌᓘᓗᓝᓛᓘᓕᒗ"));
			GridEXLicenseProvider.a.Add(A_0);
		}

		// Token: 0x06000830 RID: 2096 RVA: 0x00044AD1 File Offset: 0x00042CD1
		internal static void a(Type A_0, object A_1)
		{
			throw new LicenseException(A_0, A_1, global::a.a("ᒬᓘᓞᓕᓍᓗᒐᓝᒉᓐᓎᓝᒉᓍᓎᓜᓒᓐᓗᒖᓝᓒᓖᓎᒉᓕᓒᓌᓎᓗᓜᓎᒉᓏᓘᓛᒉᒐ") + A_0.FullName + global::a.a("ᒐᑳᑶᒽᓛᓒᓊᓕᒉᓙᓎᓛᓒᓘᓍᒉᓑᓊᓜᒉᓎᓡᓙᓒᓛᓎᓍᒗᑳᑶᑳᒲᓏᒉᓢᓘᓞᒉᓘᓠᓗᒉᓊᒉᓕᓒᓌᓎᓗᓜᓎᓍᒉᓟᓎᓛᓜᓒᓘᓗᒉᓘᓏᒉᓝᓑᓎᒉᓌᓘᓗᓝᓛᓘᓕᒉᓊᓗᓍᒉᓢᓘᓞᒉᓐᓎᓝᒉᓝᓑᓒᓜᒉᓖᓎᓜᓜᓊᓐᓎᒉᓙᓕᓎᓊᓜᓎᒉᓌᓘᓗᓝᓊᓌᓝᒉᓞᓜᒉᓊᓝᒉᓜᓞᓙᓙᓘᓛᓝᒩᓓᓊᓗᓞᓜᓢᓜᒗᓌᓘᓖᒉᓠᓒᓝᓑᒉᓝᓑᓎᒉᓜᓎᓛᓒᓊᓕᒉᓗᓞᓖᓋᓎᓛᒉᓘᓏᒉᓢᓘᓞᓛᒉᓌᓘᓙᓢ"));
		}

		// Token: 0x06000831 RID: 2097 RVA: 0x00044AFC File Offset: 0x00042CFC
		private string a()
		{
			string str = global::a.a("ᓚᓙᓘᓏᓓᓐᓒᓝᓍ");
			string str2 = global::a.a("ᓏᓕᓠᓎᓔᓡᓖᓚᓒ");
			string str3 = global::a.a("ᓔᓋᓞᓍᓏᓗᓗᓋᓒ");
			string str4 = global::a.a("ᓒᓕᓖᓗᓍᓒᓏᓔᓞ");
			return str + str3 + str2 + str4;
		}

		// Token: 0x06000832 RID: 2098 RVA: 0x00044B3E File Offset: 0x00042D3E
		private string b()
		{
			return global::a.a("ᒯᒡᒪᒪᒚᒭᒝᒡᒖᒮᒜᒜᒛᒖᒝᒞᒚᒝᒖᒢᒮᒞᒛᒖᒝᒜᒙᒠᒢᒪᒜᒝᒟᒭᒚᒠ");
		}

		// Token: 0x06000833 RID: 2099 RVA: 0x00044B4C File Offset: 0x00042D4C
		public override License GetLicense(LicenseContext context, Type type, object instance, bool allowExceptions)
		{
			bool flag = context.UsageMode == LicenseUsageMode.Designtime;
			GridEXLicenseProvider.a a = new GridEXLicenseProvider.a(this, type, false, flag);
			if (a != null && a.b())
			{
				if (flag)
				{
					if (a.a().c())
					{
						if (allowExceptions)
						{
							GridEXLicenseProvider.a(type, this);
						}
						else
						{
							a = null;
						}
					}
					else if (a.a().d())
					{
						new JNSDY().a(a.a().b());
					}
				}
				else if (!a.a().b() || a.a().c() || a.a().d())
				{
					GridEXLicenseProvider.a(type);
				}
			}
			if (flag && a != null && !a.b())
			{
				context.SetSavedLicenseKey(type, a.LicenseKey);
			}
			return a;
		}

		// Token: 0x0400028B RID: 651
		private static ArrayList a;

		// Token: 0x02000015 RID: 21
		internal class a : License
		{
			// Token: 0x06000834 RID: 2100 RVA: 0x00044C08 File Offset: 0x00042E08
			internal GridEXLicenseProvider.b a()
			{
				return this.a;
			}

			// Token: 0x06000835 RID: 2101 RVA: 0x00044C10 File Offset: 0x00042E10
			public a(GridEXLicenseProvider owner, Type type, bool trial, bool designTime)
			{
				this.a = owner;
				this.a = type;
				this.b = trial;
				this.a = designTime;
				if (trial)
				{
					this.a = new GridEXLicenseProvider.b(designTime);
				}
			}

			// Token: 0x06000836 RID: 2102 RVA: 0x00044C4C File Offset: 0x00042E4C
			internal bool a()
			{
				return this.a;
			}

			// Token: 0x17000188 RID: 392
			// (get) Token: 0x06000837 RID: 2103 RVA: 0x00044C54 File Offset: 0x00042E54
			public override string LicenseKey
			{
				get
				{
					if (this.b)
					{
						return global::a.a("");
					}
					string str = global::a.a("ᓚᓙᓘᓏᓓᓐᓒᓝᓍ");
					string str2 = global::a.a("ᓏᓕᓠᓎᓔᓡᓖᓚᓒ");
					string str3 = global::a.a("ᓔᓋᓞᓍᓏᓗᓗᓋᓒ");
					string str4 = global::a.a("ᓒᓕᓖᓗᓍᓒᓏᓔᓞ");
					return str + str3 + str2 + str4;
				}
			}

			// Token: 0x06000838 RID: 2104 RVA: 0x00044CA9 File Offset: 0x00042EA9
			public override void Dispose()
			{
			}

			// Token: 0x06000839 RID: 2105 RVA: 0x00044CAB File Offset: 0x00042EAB
			internal bool b()
			{
				return this.b;
			}

			// Token: 0x0400028C RID: 652
			private GridEXLicenseProvider a;

			// Token: 0x0400028D RID: 653
			private Type a;

			// Token: 0x0400028E RID: 654
			private GridEXLicenseProvider.b a;

			// Token: 0x0400028F RID: 655
			private bool a;

			// Token: 0x04000290 RID: 656
			private bool b = true;
		}

		// Token: 0x0200012C RID: 300
		internal class b
		{
			// Token: 0x060018EE RID: 6382 RVA: 0x00099A80 File Offset: 0x00097C80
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

			// Token: 0x060018EF RID: 6383 RVA: 0x00099AD4 File Offset: 0x00097CD4
			private string a()
			{
				string str = global::a.a("ᓙᓘᓠᓎᓑᓓᓏᓒᓛ");
				string str2 = global::a.a("ᓘᓔᓕᓒᓓᓠᓎᓖᓘ");
				string str3 = global::a.a("ᓔᓒᓐᓕᓜᓒᓋᓗᓚ");
				string str4 = global::a.a("ᓙᓊᓚᓖᓌᓏᓒᓛᓔ");
				return str + str3 + str2 + str4;
			}

			// Token: 0x060018F0 RID: 6384 RVA: 0x00099B16 File Offset: 0x00097D16
			internal string b()
			{
				return global::a.a("ᓂᓘᓞᒉᓑᓊᓟᓎᒉ") + (31 - this.b) + global::a.a("ᒉᓌᓊᓕᓎᓗᓍᓊᓛᒉᓍᓊᓢᓜᒉᓕᓎᓏᓝᒉᓝᓘᒉᓝᓎᓜᓝᒉᓝᓑᓎᒉᓌᓘᓗᓝᓛᓘᓕᒗ");
			}

			// Token: 0x060018F1 RID: 6385 RVA: 0x00099B3F File Offset: 0x00097D3F
			internal bool a()
			{
				return this.a;
			}

			// Token: 0x060018F2 RID: 6386 RVA: 0x00099B47 File Offset: 0x00097D47
			internal bool b()
			{
				return this.b;
			}

			// Token: 0x060018F3 RID: 6387 RVA: 0x00099B4F File Offset: 0x00097D4F
			internal bool c()
			{
				return this.c;
			}

			// Token: 0x060018F4 RID: 6388 RVA: 0x00099B57 File Offset: 0x00097D57
			internal DateTime a()
			{
				return this.a;
			}

			// Token: 0x060018F5 RID: 6389 RVA: 0x00099B5F File Offset: 0x00097D5F
			internal DateTime b()
			{
				return this.b;
			}

			// Token: 0x060018F6 RID: 6390 RVA: 0x00099B67 File Offset: 0x00097D67
			internal int a()
			{
				return this.a;
			}

			// Token: 0x060018F7 RID: 6391 RVA: 0x00099B6F File Offset: 0x00097D6F
			internal bool d()
			{
				return this.d;
			}

			// Token: 0x060018F8 RID: 6392 RVA: 0x00099B77 File Offset: 0x00097D77
			internal int b()
			{
				return this.b;
			}

			// Token: 0x060018F9 RID: 6393 RVA: 0x00099B80 File Offset: 0x00097D80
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

			// Token: 0x060018FA RID: 6394 RVA: 0x00099CD0 File Offset: 0x00097ED0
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

			// Token: 0x060018FB RID: 6395 RVA: 0x00099D6C File Offset: 0x00097F6C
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

			// Token: 0x060018FC RID: 6396 RVA: 0x00099E80 File Offset: 0x00098080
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

			// Token: 0x060018FD RID: 6397 RVA: 0x00099EF4 File Offset: 0x000980F4
			private void a()
			{
				string str = global::a.a("ᒝᒜᒪᒚᒬᒬᒛᒠᒖᒟᒪᒠᒪᒖᒝᒟᓌᒚᒖᒢᒬᒝᒠᒖᒢᒛᒫᒚᒡᒭᒝᒬᒭᒯᒠᒡ");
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

			// Token: 0x040009FA RID: 2554
			private const int _Deleted;

			// Token: 0x040009FB RID: 2555
			private const int $FD$A20;

			// Token: 0x040009FC RID: 2556
			private bool a;

			// Token: 0x040009FD RID: 2557
			private bool b;

			// Token: 0x040009FE RID: 2558
			private bool c;

			// Token: 0x040009FF RID: 2559
			private DateTime a;

			// Token: 0x04000A00 RID: 2560
			private DateTime b;

			// Token: 0x04000A01 RID: 2561
			private int a;

			// Token: 0x04000A02 RID: 2562
			private bool d = true;

			// Token: 0x04000A03 RID: 2563
			private int b;
		}
	}
}
