using System;
using System.Collections;
using System.ComponentModel;
using Janus.Windows.UI.Design;
using Microsoft.Win32;

namespace Janus.Windows.UI
{
	// Token: 0x02000047 RID: 71
	public class UIBarsLicenseProvider : LicenseProvider
	{
		// Token: 0x06000DE1 RID: 3553 RVA: 0x0004F954 File Offset: 0x0004DB54
		internal static void a(Type A_0)
		{
			if (UIBarsLicenseProvider.a != null)
			{
				if (UIBarsLicenseProvider.a.Contains(A_0))
				{
					return;
				}
			}
			else
			{
				UIBarsLicenseProvider.a = new ArrayList();
			}
			new JNSBT().a(global::a.a("ᒽᓑᓒᓜᒉᓊᓙᓙᓕᓒᓌᓊᓝᓒᓘᓗᒉᓒᓜᒉᓞᓜᓒᓗᓐᒉᓊᓗᒉᓞᓗᓊᓞᓝᓑᓘᓛᓒᓣᓎᓍᒉᓌᓘᓙᓢᒉᓘᓏᒉᒳᓊᓗᓞᓜᒉ") + A_0.Name + global::a.a("ᒉᓌᓘᓗᓝᓛᓘᓕᒗ"));
			UIBarsLicenseProvider.a.Add(A_0);
		}

		// Token: 0x06000DE2 RID: 3554 RVA: 0x0004F9B5 File Offset: 0x0004DBB5
		internal static void a(Type A_0, object A_1)
		{
			throw new LicenseException(A_0, A_1, global::a.a("ᒬᓘᓞᓕᓍᓗᒐᓝᒉᓐᓎᓝᒉᓍᓎᓜᓒᓐᓗᒖᓝᓒᓖᓎᒉᓕᓒᓌᓎᓗᓜᓎᒉᓏᓘᓛᒉᒐ") + A_0.FullName + global::a.a("ᒐᑳᑶᒽᓛᓒᓊᓕᒉᓙᓎᓛᓒᓘᓍᒉᓑᓊᓜᒉᓎᓡᓙᓒᓛᓎᓍᒗ"));
		}

		// Token: 0x06000DE3 RID: 3555 RVA: 0x0004F9E0 File Offset: 0x0004DBE0
		private string a()
		{
			string str = global::a.a("ᓠᓓᓚᓔᓊᓙᓕᓜᓓ");
			string str2 = global::a.a("ᓐᓜᓋᓊᓑᓜᓗᓓᓔ");
			string str3 = global::a.a("ᓗᓍᓐᓏᓑᓠᓗᓎᓝ");
			string str4 = global::a.a("ᓊᓖᓜᓕᓚᓙᓊᓗᓜ");
			return str + str3 + str2 + str4;
		}

		// Token: 0x06000DE4 RID: 3556 RVA: 0x0004FA22 File Offset: 0x0004DC22
		private string b()
		{
			return global::a.a("ᒯᒠᒫᒝᒞᒡᒙᒝᒖᒯᒜᒡᒙᒖᒝᒚᒡᒙᒖᒡᒚᒭᒙᒖᒜᒟᒠᒝᒝᒯᒟᒚᒫᒪᒮᒢ");
		}

		// Token: 0x06000DE5 RID: 3557 RVA: 0x0004FA30 File Offset: 0x0004DC30
		public override License GetLicense(LicenseContext context, Type type, object instance, bool allowExceptions)
		{
			bool flag = context.UsageMode == LicenseUsageMode.Designtime;
			UIBarsLicenseProvider.a a = new UIBarsLicenseProvider.a(this, type, false, flag);
			if (a != null && a.b())
			{
				if (flag)
				{
					if (a.a().c())
					{
						if (allowExceptions)
						{
							UIBarsLicenseProvider.a(type, this);
						}
						else
						{
							a = null;
						}
					}
					else if (a.a().d())
					{
						new JNSBT().a(a.a().b());
					}
				}
				else if (!a.a().b() || a.a().c() || a.a().d())
				{
					UIBarsLicenseProvider.a(type);
				}
			}
			if (flag && a != null && !a.b())
			{
				context.SetSavedLicenseKey(type, a.LicenseKey);
			}
			return a;
		}

		// Token: 0x040004F0 RID: 1264
		private static ArrayList a;

		// Token: 0x02000048 RID: 72
		internal class a : License
		{
			// Token: 0x06000DE6 RID: 3558 RVA: 0x0004FAEC File Offset: 0x0004DCEC
			internal UIBarsLicenseProvider.b a()
			{
				return this.a;
			}

			// Token: 0x06000DE7 RID: 3559 RVA: 0x0004FAF4 File Offset: 0x0004DCF4
			public a(UIBarsLicenseProvider owner, Type type, bool trial, bool designTime)
			{
				this.a = owner;
				this.a = type;
				this.b = trial;
				this.a = designTime;
				if (trial)
				{
					this.a = new UIBarsLicenseProvider.b(designTime);
				}
			}

			// Token: 0x06000DE8 RID: 3560 RVA: 0x0004FB30 File Offset: 0x0004DD30
			internal bool a()
			{
				return this.a;
			}

			// Token: 0x17000245 RID: 581
			// (get) Token: 0x06000DE9 RID: 3561 RVA: 0x0004FB38 File Offset: 0x0004DD38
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

			// Token: 0x06000DEA RID: 3562 RVA: 0x0004FB8D File Offset: 0x0004DD8D
			public override void Dispose()
			{
			}

			// Token: 0x06000DEB RID: 3563 RVA: 0x0004FB8F File Offset: 0x0004DD8F
			internal bool b()
			{
				return this.b;
			}

			// Token: 0x040004F1 RID: 1265
			private UIBarsLicenseProvider a;

			// Token: 0x040004F2 RID: 1266
			private Type a;

			// Token: 0x040004F3 RID: 1267
			private UIBarsLicenseProvider.b a;

			// Token: 0x040004F4 RID: 1268
			private bool a;

			// Token: 0x040004F5 RID: 1269
			private bool b = true;
		}

		// Token: 0x02000051 RID: 81
		internal class b
		{
			// Token: 0x06000EC1 RID: 3777 RVA: 0x00053C98 File Offset: 0x00051E98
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

			// Token: 0x06000EC2 RID: 3778 RVA: 0x00053CEC File Offset: 0x00051EEC
			private string a()
			{
				string str = global::a.a("ᓏᓍᓋᓜᓗᓊᓙᓚᓠ");
				string str2 = global::a.a("ᓊᓑᓜᓗᓒᓜᓔᓊᓖ");
				string str3 = global::a.a("ᓊᓑᓜᓎᓛᓗᓊᓞᓢ");
				string str4 = global::a.a("ᓜᓚᓎᓓᓍᓗᓕᓊᓙ");
				return str + str3 + str2 + str4;
			}

			// Token: 0x06000EC3 RID: 3779 RVA: 0x00053D2E File Offset: 0x00051F2E
			internal string b()
			{
				return global::a.a("ᓂᓘᓞᒉᓑᓊᓟᓎᒉ") + (31 - this.b) + global::a.a("ᒉᓌᓊᓕᓎᓗᓍᓊᓛᒉᓍᓊᓢᓜᒉᓕᓎᓏᓝᒉᓝᓘᒉᓝᓎᓜᓝᒉᓝᓑᓎᒉᓌᓘᓗᓝᓛᓘᓕᒗ");
			}

			// Token: 0x06000EC4 RID: 3780 RVA: 0x00053D57 File Offset: 0x00051F57
			internal bool a()
			{
				return this.a;
			}

			// Token: 0x06000EC5 RID: 3781 RVA: 0x00053D5F File Offset: 0x00051F5F
			internal bool b()
			{
				return this.b;
			}

			// Token: 0x06000EC6 RID: 3782 RVA: 0x00053D67 File Offset: 0x00051F67
			internal bool c()
			{
				return this.c;
			}

			// Token: 0x06000EC7 RID: 3783 RVA: 0x00053D6F File Offset: 0x00051F6F
			internal DateTime a()
			{
				return this.a;
			}

			// Token: 0x06000EC8 RID: 3784 RVA: 0x00053D77 File Offset: 0x00051F77
			internal DateTime b()
			{
				return this.b;
			}

			// Token: 0x06000EC9 RID: 3785 RVA: 0x00053D7F File Offset: 0x00051F7F
			internal int a()
			{
				return this.a;
			}

			// Token: 0x06000ECA RID: 3786 RVA: 0x00053D87 File Offset: 0x00051F87
			internal bool d()
			{
				return this.d;
			}

			// Token: 0x06000ECB RID: 3787 RVA: 0x00053D8F File Offset: 0x00051F8F
			internal int b()
			{
				return this.b;
			}

			// Token: 0x06000ECC RID: 3788 RVA: 0x00053D98 File Offset: 0x00051F98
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

			// Token: 0x06000ECD RID: 3789 RVA: 0x00053EE8 File Offset: 0x000520E8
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

			// Token: 0x06000ECE RID: 3790 RVA: 0x00053F84 File Offset: 0x00052184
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

			// Token: 0x06000ECF RID: 3791 RVA: 0x00054098 File Offset: 0x00052298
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

			// Token: 0x06000ED0 RID: 3792 RVA: 0x0005410C File Offset: 0x0005230C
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

			// Token: 0x04000541 RID: 1345
			private const int _Deleted;

			// Token: 0x04000542 RID: 1346
			private const int $FD$301;

			// Token: 0x04000543 RID: 1347
			private bool a;

			// Token: 0x04000544 RID: 1348
			private bool b;

			// Token: 0x04000545 RID: 1349
			private bool c;

			// Token: 0x04000546 RID: 1350
			private DateTime a;

			// Token: 0x04000547 RID: 1351
			private DateTime b;

			// Token: 0x04000548 RID: 1352
			private int a;

			// Token: 0x04000549 RID: 1353
			private bool d = true;

			// Token: 0x0400054A RID: 1354
			private int b;
		}
	}
}
