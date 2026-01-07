using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Microsoft.Win32;

namespace Mabry.Core
{
	// Token: 0x02000004 RID: 4
	public class MabryLicenseProvider : LicenseProvider
	{
		// Token: 0x06000011 RID: 17 RVA: 0x00002F84 File Offset: 0x00001F84
		private bool b(string A_0)
		{
			MabryCoreDump.Write("MLP-MLCLN");
			MabryCoreDump.Indent();
			if (A_0 == null)
			{
				MabryCoreDump.Write("BCnull");
				MabryCoreDump.Write("Done");
				MabryCoreDump.Exdent();
				return false;
			}
			MabryCoreDump.Write("key=" + A_0);
			A_0.Trim();
			MabryCoreDump.Write("keyt=" + A_0);
			if (A_0.Length == 0)
			{
				MabryCoreDump.Write("BCNL");
				MabryCoreDump.Write("Done");
				MabryCoreDump.Exdent();
				return false;
			}
			string text = "";
			string text2 = "";
			int i = 0;
			int num = 0;
			while (i < A_0.Length)
			{
				if (num >= 16)
				{
					break;
				}
				if (this.a(A_0[i]) != -1)
				{
					if (num < 4)
					{
						text += A_0[i].ToString().ToUpper();
					}
					else
					{
						text2 += A_0[i].ToString().ToUpper();
					}
					num++;
				}
				i++;
			}
			long num2 = this.a(text);
			long num3 = this.a(text2);
			if (num2 == 0L)
			{
				MabryCoreDump.Write("BC0");
				MabryCoreDump.Write("Done");
				MabryCoreDump.Exdent();
				return false;
			}
			if (num3 / num2 * num2 != num3)
			{
				MabryCoreDump.Write("BC1");
				MabryCoreDump.Write("Done");
				MabryCoreDump.Exdent();
				return false;
			}
			num3 /= num2;
			MabryCoreDump.Write("T-" + num3.ToString());
			for (i = 0; i < MabryLicenseProvider.ValidLicenseKeys.Length; i++)
			{
				if (num2 == (long)MabryLicenseProvider.ValidLicenseKeys[i])
				{
					MabryCoreDump.Write("GC-" + MabryLicenseProvider.ValidLicenseKeys[i]);
					MabryCoreDump.Write("Done");
					MabryCoreDump.Exdent();
					return true;
				}
				if (num2 == (long)(MabryLicenseProvider.ValidLicenseKeys[i] * 8 + 1))
				{
					DateTime now = DateTime.Now;
					long num4 = (long)((now.Year - 1993) * 372 + (now.Month - 4) * 31 + now.Day);
					if (num4 <= num3 % 36828L)
					{
						MabryCoreDump.Write("GCTC");
						MabryCoreDump.Write("Done");
						MabryCoreDump.Exdent();
						return true;
					}
				}
			}
			MabryCoreDump.Write("GClast");
			MabryCoreDump.Write("Done");
			MabryCoreDump.Exdent();
			return false;
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00003248 File Offset: 0x00002248
		private char a(int A_0)
		{
			if (A_0 == 33)
			{
				return 'Z';
			}
			A_0 = A_0 * 13 % 33;
			if (A_0 < 10)
			{
				return (char)(48 + A_0);
			}
			if (A_0 < 18)
			{
				return (char)(65 + A_0 - 10);
			}
			if (A_0 < 23)
			{
				return (char)(74 + A_0 - 18);
			}
			if (A_0 < 33)
			{
				return (char)(80 + A_0 - 23);
			}
			return '\0';
		}

		// Token: 0x06000013 RID: 19 RVA: 0x000032B8 File Offset: 0x000022B8
		private int a(char A_0)
		{
			A_0 = A_0.ToString().ToUpper()[0];
			int num;
			if (A_0 >= '0' && A_0 <= '9')
			{
				num = (int)(A_0 - '0');
			}
			else if (A_0 >= 'A' && A_0 <= 'H')
			{
				num = (int)(A_0 - 'A' + '\n');
			}
			else if (A_0 >= 'J' && A_0 <= 'N')
			{
				num = (int)(A_0 - 'J' + '\u0012');
			}
			else
			{
				if (A_0 < 'P' || A_0 > 'Z')
				{
					return -1;
				}
				num = (int)(A_0 - 'P' + '\u0017');
			}
			while (num % 13 != 0)
			{
				num += 33;
			}
			return num / 13;
		}

		// Token: 0x06000014 RID: 20 RVA: 0x0000336C File Offset: 0x0000236C
		private long a(string A_0)
		{
			int[] array = new int[34];
			RuntimeHelpers.InitializeArray(array, fieldof(global::b.a).FieldHandle);
			int[] array2 = array;
			if (A_0.ToUpper()[0] == 'Z')
			{
				return 0L;
			}
			char[] array3 = new char[40];
			int num = array2[this.a(A_0[0])];
			int length = A_0.Length;
			array3[0] = A_0[0];
			array3[length] = '\0';
			int i;
			for (i = 1; i < length; i++)
			{
				int num2 = this.a(A_0[i]);
				num2 = (170 + num2 - num) % 34;
				array3[i * num % length] = this.a(num2);
			}
			i = 0;
			while (array3[i] != '\0')
			{
				if (array3[i] == 'Z')
				{
					array3[i] = '\0';
					IL_F4:
					long num3 = 1L;
					long num4 = 0L;
					i = 0;
					while (array3[i] != '\0')
					{
						num4 += (long)this.a(array3[i]) * num3;
						num3 *= 33L;
						i++;
					}
					return num4;
				}
				i++;
			}
			goto IL_F4;
		}

		// Token: 0x06000016 RID: 22 RVA: 0x000034A8 File Offset: 0x000024A8
		public override License GetLicense(LicenseContext context, Type type, object instance, bool allowExceptions)
		{
			License license = null;
			MabryCoreDump.Write("MLP-GL");
			MabryCoreDump.Indent();
			if (context != null)
			{
				string text = context.GetSavedLicenseKey(type, null);
				if (text != null)
				{
					MabryCoreDump.Write("Save Key:" + text);
				}
				if (text == null)
				{
					RegistryKey registryKey;
					try
					{
						registryKey = Registry.LocalMachine.OpenSubKey("Software\\Mabry Software, Inc.\\Licenses\\" + type.ToString());
						goto IL_135;
					}
					catch
					{
						registryKey = null;
						goto IL_135;
					}
					goto IL_D6;
					IL_135:
					if (registryKey != null)
					{
						text = registryKey.GetValue(null, "").ToString();
						MabryCoreDump.Write("reg-key:" + text);
					}
				}
				if (this.IsKeyValid(text, type))
				{
					MabryCoreDump.Write("key:" + text);
					license = new a(this, text);
					if (license != null)
					{
						context.SetSavedLicenseKey(type, license.LicenseKey);
					}
				}
				if (license != null || !this.IsKeyValid(MabryLicenseProvider.Key, type))
				{
					goto IL_140;
				}
				IL_D6:
				MabryCoreDump.Write("Key:" + MabryLicenseProvider.Key);
				license = new a(this, MabryLicenseProvider.Key);
				if (license != null)
				{
					context.SetSavedLicenseKey(type, license.LicenseKey);
				}
			}
			IL_140:
			MabryCoreDump.Write("Done");
			MabryCoreDump.Exdent();
			return license;
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00003618 File Offset: 0x00002618
		protected bool IsKeyValid(string key, Type type)
		{
			bool result = false;
			MabryCoreDump.Write("MLP-IKV");
			if (key != null)
			{
				MabryCoreDump.Write("key:" + key);
				result = this.b(key);
			}
			MabryCoreDump.Write(result.ToString());
			MabryCoreDump.Write("Done");
			MabryCoreDump.Exdent();
			return result;
		}

		// Token: 0x04000017 RID: 23
		public static int[] ValidLicenseKeys;

		// Token: 0x04000018 RID: 24
		public static string Key;
	}
}
