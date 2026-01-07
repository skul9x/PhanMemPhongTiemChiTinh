using System;
using System.ComponentModel;
using Janus.Windows.ButtonBar.Design;
using Microsoft.Win32;

namespace Janus.Windows.ButtonBar
{
	// Token: 0x0200000E RID: 14
	public class ButtonBarLicenseProvider : LicenseProvider
	{
		// Token: 0x060002AB RID: 683 RVA: 0x00015726 File Offset: 0x00013926
		internal static void a(Type A_0)
		{
			if (ButtonBarLicenseProvider.a)
			{
				return;
			}
			new JNSC().a(global::a.a("ᒽᓑᓒᓜᒉᓊᓙᓙᓕᓒᓌᓊᓝᓒᓘᓗᒉᓒᓜᒉᓞᓜᓒᓗᓐᒉᓊᓗᒉᓞᓗᓊᓞᓝᓑᓘᓛᓒᓣᓎᓍᒉᓌᓘᓙᓢᒉᓘᓏᒉᒳᓊᓗᓞᓜᒉ") + A_0.Name + global::a.a("ᒉᓌᓘᓗᓝᓛᓘᓕᒗ"));
			ButtonBarLicenseProvider.a = true;
		}

		// Token: 0x060002AC RID: 684 RVA: 0x0001575F File Offset: 0x0001395F
		internal static void a(Type A_0, object A_1)
		{
			throw new LicenseException(A_0, A_1, global::a.a("ᒬᓘᓞᓕᓍᓗᒐᓝᒉᓐᓎᓝᒉᓍᓎᓜᓒᓐᓗᒖᓝᓒᓖᓎᒉᓕᓒᓌᓎᓗᓜᓎᒉᓏᓘᓛᒉᒐ") + A_0.FullName + global::a.a("ᒐᑳᑶᒽᓛᓒᓊᓕᒉᓙᓎᓛᓒᓘᓍᒉᓑᓊᓜᒉᓎᓡᓙᓒᓛᓎᓍᒗ"));
		}

		// Token: 0x060002AD RID: 685 RVA: 0x00015788 File Offset: 0x00013988
		private string a()
		{
			string str = global::a.a("ᓝᓛᓢᓑᓝᓓᓔᓕᓊ");
			string str2 = global::a.a("ᓓᓣᓡᓗᓍᓊᓜᓟᓌ");
			string str3 = global::a.a("ᓗᓖᓠᓎᓠᓚᓝᓔᓕ");
			string str4 = global::a.a("ᓍᓛᓏᓓᓔᓠᓊᓜᓖ");
			return str + str3 + str2 + str4;
		}

		// Token: 0x060002AE RID: 686 RVA: 0x000157CA File Offset: 0x000139CA
		private string b()
		{
			return global::a.a("ᒠᒭᒠᒯᒙᒪᒪᒮᒖᒫᒚᒢᒚᒖᒝᓌᒜᒝᒖᒫᒙᒭᒡᒖᒟᒫᒛᒮᒬᒬᒡᒫᒟᒚᒪᒜ");
		}

		// Token: 0x060002AF RID: 687 RVA: 0x000157D8 File Offset: 0x000139D8
		public override License GetLicense(LicenseContext context, Type type, object instance, bool allowExceptions)
		{
			bool flag = context.UsageMode == LicenseUsageMode.Designtime;
			ButtonBarLicenseProvider.a a = new ButtonBarLicenseProvider.a(this, type, false, flag);
			if (a != null && a.b())
			{
				if (flag)
				{
					if (a.a().c())
					{
						if (allowExceptions)
						{
							ButtonBarLicenseProvider.a(type, this);
						}
						else
						{
							a = null;
						}
					}
					else if (a.a().d())
					{
						new JNSC().a(a.a().b());
					}
				}
				else if (!a.a().b() || a.a().c() || a.a().d())
				{
					ButtonBarLicenseProvider.a(type);
				}
			}
			if (flag && a != null && !a.b())
			{
				context.SetSavedLicenseKey(type, a.LicenseKey);
			}
			return a;
		}

		// Token: 0x0400010B RID: 267
		private static bool a;

		// Token: 0x0200000F RID: 15
		internal class b
		{
			// Token: 0x060002B1 RID: 689 RVA: 0x00015898 File Offset: 0x00013A98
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

			// Token: 0x060002B2 RID: 690 RVA: 0x000158EC File Offset: 0x00013AEC
			private string a()
			{
				string str = global::a.a("ᓛᓎᓠᓊᓑᓗᓜᓍᓏ");
				string str2 = global::a.a("ᓊᓜᓖᓕᓡᓣᓌᓟᓠ");
				string str3 = global::a.a("ᓔᓙᓕᓠᓝᓛᓑᓗᓔ");
				string str4 = global::a.a("ᓚᓊᓓᓜᓑᓝᓠᓜᓍ");
				return str + str3 + str2 + str4;
			}

			// Token: 0x060002B3 RID: 691 RVA: 0x0001592E File Offset: 0x00013B2E
			internal string b()
			{
				return global::a.a("ᓂᓘᓞᒉᓑᓊᓟᓎᒉ") + (31 - this.b) + global::a.a("ᒉᓌᓊᓕᓎᓗᓍᓊᓛᒉᓍᓊᓢᓜᒉᓕᓎᓏᓝᒉᓝᓘᒉᓝᓎᓜᓝᒉᓝᓑᓎᒉᓌᓘᓗᓝᓛᓘᓕᒗ");
			}

			// Token: 0x060002B4 RID: 692 RVA: 0x00015957 File Offset: 0x00013B57
			internal bool a()
			{
				return this.a;
			}

			// Token: 0x060002B5 RID: 693 RVA: 0x0001595F File Offset: 0x00013B5F
			internal bool b()
			{
				return this.b;
			}

			// Token: 0x060002B6 RID: 694 RVA: 0x00015967 File Offset: 0x00013B67
			internal bool c()
			{
				return this.c;
			}

			// Token: 0x060002B7 RID: 695 RVA: 0x0001596F File Offset: 0x00013B6F
			internal DateTime a()
			{
				return this.a;
			}

			// Token: 0x060002B8 RID: 696 RVA: 0x00015977 File Offset: 0x00013B77
			internal DateTime b()
			{
				return this.b;
			}

			// Token: 0x060002B9 RID: 697 RVA: 0x0001597F File Offset: 0x00013B7F
			internal int a()
			{
				return this.a;
			}

			// Token: 0x060002BA RID: 698 RVA: 0x00015987 File Offset: 0x00013B87
			internal bool d()
			{
				return this.d;
			}

			// Token: 0x060002BB RID: 699 RVA: 0x0001598F File Offset: 0x00013B8F
			internal int b()
			{
				return this.b;
			}

			// Token: 0x060002BC RID: 700 RVA: 0x00015998 File Offset: 0x00013B98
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

			// Token: 0x060002BD RID: 701 RVA: 0x00015AE8 File Offset: 0x00013CE8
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

			// Token: 0x060002BE RID: 702 RVA: 0x00015B84 File Offset: 0x00013D84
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

			// Token: 0x060002BF RID: 703 RVA: 0x00015C98 File Offset: 0x00013E98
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

			// Token: 0x060002C0 RID: 704 RVA: 0x00015D0C File Offset: 0x00013F0C
			private void a()
			{
				string str = global::a.a("ᒭᒯᒟᒭᒬᒜᒮᒬᒖᒭᒬᒠᒬᒖᒝᓍᒞᓎᒖᒪᒝᒫᒯᒖᒪᒯᒡᒡᒟᒢᒚᒯᒢᒢᒜᒭ");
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

			// Token: 0x0400010C RID: 268
			private const int _Deleted;

			// Token: 0x0400010D RID: 269
			private const int $FD$219;

			// Token: 0x0400010E RID: 270
			private bool a;

			// Token: 0x0400010F RID: 271
			private bool b;

			// Token: 0x04000110 RID: 272
			private bool c;

			// Token: 0x04000111 RID: 273
			private DateTime a;

			// Token: 0x04000112 RID: 274
			private DateTime b;

			// Token: 0x04000113 RID: 275
			private int a;

			// Token: 0x04000114 RID: 276
			private bool d = true;

			// Token: 0x04000115 RID: 277
			private int b;
		}

		// Token: 0x02000065 RID: 101
		internal class a : License
		{
			// Token: 0x0600051D RID: 1309 RVA: 0x00023A00 File Offset: 0x00021C00
			internal ButtonBarLicenseProvider.b a()
			{
				return this.a;
			}

			// Token: 0x0600051E RID: 1310 RVA: 0x00023A08 File Offset: 0x00021C08
			public a(ButtonBarLicenseProvider owner, Type type, bool trial, bool designTime)
			{
				this.a = owner;
				this.a = type;
				this.b = trial;
				this.a = designTime;
				if (trial)
				{
					this.a = new ButtonBarLicenseProvider.b(designTime);
				}
			}

			// Token: 0x0600051F RID: 1311 RVA: 0x00023A44 File Offset: 0x00021C44
			internal bool a()
			{
				return this.a;
			}

			// Token: 0x170000E6 RID: 230
			// (get) Token: 0x06000520 RID: 1312 RVA: 0x00023A4C File Offset: 0x00021C4C
			public override string LicenseKey
			{
				get
				{
					if (this.b)
					{
						return global::a.a("");
					}
					string str = global::a.a("ᓝᓛᓢᓑᓝᓓᓔᓕᓊ");
					string str2 = global::a.a("ᓓᓣᓡᓗᓍᓊᓜᓟᓌ");
					string str3 = global::a.a("ᓗᓖᓠᓎᓠᓚᓝᓔᓕ");
					string str4 = global::a.a("ᓍᓛᓏᓓᓔᓠᓊᓜᓖ");
					return str + str3 + str2 + str4;
				}
			}

			// Token: 0x06000521 RID: 1313 RVA: 0x00023AA1 File Offset: 0x00021CA1
			public override void Dispose()
			{
			}

			// Token: 0x06000522 RID: 1314 RVA: 0x00023AA3 File Offset: 0x00021CA3
			internal bool b()
			{
				return this.b;
			}

			// Token: 0x040002EC RID: 748
			private ButtonBarLicenseProvider a;

			// Token: 0x040002ED RID: 749
			private Type a;

			// Token: 0x040002EE RID: 750
			private ButtonBarLicenseProvider.b a;

			// Token: 0x040002EF RID: 751
			private bool a;

			// Token: 0x040002F0 RID: 752
			private bool b = true;
		}
	}
}
