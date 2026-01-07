using System;
using System.Collections;
using System.ComponentModel;
using Microsoft.Win32;

namespace Mabry.Core
{
	// Token: 0x02000005 RID: 5
	public class MabryLicenseManager : IDisposable
	{
		// Token: 0x06000018 RID: 24 RVA: 0x00003674 File Offset: 0x00002674
		private void a(string A_0, string A_1, string A_2, string A_3, int A_4, int[] A_5)
		{
			this.Key = "";
			this.e = A_0;
			this.f = A_1;
			this.g = A_2;
			this.h = A_3;
			this.i = A_4;
			this.j = A_5;
		}

		// Token: 0x06000019 RID: 25 RVA: 0x000036BC File Offset: 0x000026BC
		public MabryLicenseManager(string ProductName, string FolderName, string ProductID, string ProductSourceID, int CopyrightYear, int[] LicenseKeys)
		{
			this.a(ProductName, FolderName, ProductID, ProductSourceID, CopyrightYear, LicenseKeys);
		}

		// Token: 0x0600001A RID: 26 RVA: 0x000036E8 File Offset: 0x000026E8
		public MabryLicenseManager(string ProductName, string FolderName, string ProductID, string ProductSourceID, int CopyrightYear, int[] LicenseKeys, int[] Requires)
		{
			this.a(ProductName, FolderName, ProductID, ProductSourceID, CopyrightYear, LicenseKeys);
			foreach (int a_ in Requires)
			{
				this.a(Convert.ToInt32(ProductID), a_);
			}
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00003740 File Offset: 0x00002740
		~MabryLicenseManager()
		{
			this.Dispose(false);
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00003770 File Offset: 0x00002770
		private void a(int A_0, int A_1)
		{
			using (IEnumerator enumerator = MabryLicenseManager.a.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					c c = (c)obj;
					if (c.a() == A_0)
					{
						for (;;)
						{
							using (IEnumerator enumerator2 = c.b().GetEnumerator())
							{
								while (enumerator2.MoveNext())
								{
									object obj2 = enumerator2.Current;
									int num = (int)obj2;
									if (num == A_1)
									{
										return;
									}
								}
								break;
							}
						}
						c.b().Add(A_1);
						return;
					}
				}
				goto IL_10;
			}
			return;
			IL_10:
			c c2 = new c(A_0);
			c2.b().Add(A_1);
			MabryLicenseManager.a.Add(c2);
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00003894 File Offset: 0x00002894
		private string a()
		{
			DateTime now = DateTime.Now;
			char c = 'U';
			string text = ((long)(((((now.Year - 1000) * 12 + now.Month) * 31 + now.Day) * 24 + now.Hour) * 3600)).ToString();
			string text2 = "";
			if (this.f.Length == 0)
			{
				for (int i = 0; i < text.Length; i++)
				{
					text2 += (text[i] | c);
				}
			}
			else
			{
				for (int i = 0; i < text.Length; i++)
				{
					text2 += (text[i] | this.f[i % this.f.Length]);
				}
			}
			return text2;
		}

		// Token: 0x0600001E RID: 30 RVA: 0x0000398C File Offset: 0x0000298C
		private static License a(LicenseContext A_0, Type A_1, object A_2, bool A_3)
		{
			MabryLicenseProvider mabryLicenseProvider = new MabryLicenseProvider();
			return mabryLicenseProvider.GetLicense(A_0, A_1, A_2, A_3);
		}

		// Token: 0x0600001F RID: 31 RVA: 0x000039AC File Offset: 0x000029AC
		public License Validate(Type type, object instance)
		{
			MabryCoreDump.Write("mlm-Val: enter");
			MabryCoreDump.Indent();
			this.b = type;
			this.c = instance;
			MabryCoreDump.Write("Key: " + this.Key);
			MabryCoreDump.Write("Try");
			MabryLicenseProvider.Key = this.Key;
			MabryLicenseProvider.ValidLicenseKeys = this.j;
			this.d = MabryLicenseManager.a(LicenseManager.CurrentContext, this.b, this.c, false);
			if (this.d == null)
			{
				using (IEnumerator enumerator = MabryLicenseManager.a.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						c c = (c)obj;
						using (IEnumerator enumerator2 = c.b().GetEnumerator())
						{
							while (enumerator2.MoveNext())
							{
								object obj2 = enumerator2.Current;
								int num = (int)obj2;
								if (num == Convert.ToInt32(this.g))
								{
									this.d = new a(null, "");
									break;
								}
							}
							goto IL_137;
						}
						continue;
						IL_137:
						if (this.d != null)
						{
							IL_144:
							goto IL_24F;
						}
					}
					goto IL_144;
				}
				goto IL_168;
			}
			IL_24F:
			RegistryKey registryKey;
			while (this.d == null)
			{
				MabryCoreDump.Write("Catch");
				string text;
				try
				{
					registryKey = Registry.LocalMachine.CreateSubKey("SOFTWARE\\Mabry Software, Inc.\\Products\\" + this.f);
					MabryCoreDump.Write("Found");
					object value = registryKey.GetValue("CheckKey");
					if (value == null)
					{
						text = "";
					}
					else
					{
						text = value.ToString();
					}
					goto IL_26B;
				}
				catch
				{
					MabryCoreDump.Write("Not Found");
					registryKey = null;
					text = "";
					goto IL_26B;
				}
				continue;
				IL_26B:
				string value2 = this.a();
				if (value2 != text)
				{
					goto IL_168;
				}
				goto IL_25F;
			}
			goto IL_2A0;
			IL_168:
			MabryCoreDump.Write("Remind");
			MabryReminderForm mabryReminderForm = new MabryReminderForm(false);
			mabryReminderForm.MabryProductID = this.g;
			mabryReminderForm.MabryProductSourceID = this.h;
			mabryReminderForm.MabryProductName = this.e;
			mabryReminderForm.MabryProductFolder = this.f;
			mabryReminderForm.MabryCopyrightYear = this.i;
			mabryReminderForm.FormatForm();
			mabryReminderForm.ShowDialog();
			if (registryKey != null)
			{
				string value2;
				registryKey.SetValue("CheckKey", value2);
			}
			IL_25F:
			if (registryKey != null)
			{
				registryKey.Close();
			}
			MabryCoreDump.Write("Val:B");
			IL_2A0:
			MabryCoreDump.Write("Done");
			MabryCoreDump.Exdent();
			return this.d;
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00003C98 File Offset: 0x00002C98
		public void AboutBox()
		{
			MabryReminderForm mabryReminderForm = new MabryReminderForm(true);
			mabryReminderForm.MabryProductID = this.g;
			mabryReminderForm.MabryProductSourceID = this.h;
			mabryReminderForm.MabryProductName = this.e;
			mabryReminderForm.MabryProductFolder = this.f;
			mabryReminderForm.MabryCopyrightYear = this.i;
			mabryReminderForm.FormatForm();
			mabryReminderForm.ShowDialog();
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00003CF8 File Offset: 0x00002CF8
		protected void Dispose(bool disposing)
		{
			if (this.d != null)
			{
				this.d.Dispose();
				this.d = null;
			}
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00003D2C File Offset: 0x00002D2C
		public void Dispose()
		{
			this.Dispose(true);
		}

		// Token: 0x04000019 RID: 25
		private static ArrayList a = new ArrayList();

		// Token: 0x0400001A RID: 26
		public string Key;

		// Token: 0x0400001B RID: 27
		private Type b;

		// Token: 0x0400001C RID: 28
		private object c;

		// Token: 0x0400001D RID: 29
		private License d = null;

		// Token: 0x0400001E RID: 30
		private string e;

		// Token: 0x0400001F RID: 31
		private string f;

		// Token: 0x04000020 RID: 32
		private string g;

		// Token: 0x04000021 RID: 33
		private string h;

		// Token: 0x04000022 RID: 34
		private int i;

		// Token: 0x04000023 RID: 35
		private int[] j;
	}
}
