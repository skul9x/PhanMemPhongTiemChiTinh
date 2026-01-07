using System;
using System.Security;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Microsoft.Win32;

namespace clsRegistry
{
	// Token: 0x02000002 RID: 2
	public class clsRegistry
	{
		// Token: 0x06000002 RID: 2 RVA: 0x0000205C File Offset: 0x0000045C
		public bool SaveReg(short iType, string pSubKeyl1, string pSubKeyl2, string pValueKey, string pSubValue)
		{
			bool result;
			try
			{
				RegistryKey registryKey;
				switch (iType)
				{
				case 0:
					registryKey = Registry.ClassesRoot.OpenSubKey("SOFTWARE", true);
					break;
				case 1:
					registryKey = Registry.CurrentUser.OpenSubKey("SOFTWARE", true);
					break;
				case 2:
					registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE", true);
					break;
				case 3:
					registryKey = Registry.Users.OpenSubKey("SOFTWARE", true);
					break;
				case 4:
					registryKey = Registry.CurrentConfig.OpenSubKey("SOFTWARE", true);
					break;
				case 5:
					registryKey = Registry.DynData.OpenSubKey("SOFTWARE", true);
					break;
				}
				RegistryKey registryKey2 = registryKey.CreateSubKey(pSubKeyl1);
				RegistryKey registryKey3 = registryKey2.CreateSubKey(pSubKeyl2);
				registryKey3.SetValue(pValueKey, pSubValue);
				registryKey3.Close();
				registryKey2.Close();
				registryKey.Close();
				result = true;
			}
			catch (SecurityException ex)
			{
				SecurityException ex2 = (SecurityException)ex;
				Interaction.MsgBox(ex2.Message, MsgBoxStyle.OkOnly, null);
				result = false;
			}
			catch (UnauthorizedAccessException ex3)
			{
				UnauthorizedAccessException ex4 = (UnauthorizedAccessException)ex3;
				Interaction.MsgBox(ex4.Message, MsgBoxStyle.OkOnly, null);
				result = false;
			}
			catch (Exception ex5)
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06000003 RID: 3 RVA: 0x000021DC File Offset: 0x000005DC
		public string GetReg(short iType, string pSubKeyl1, string pSubKeyl2, string pValueKey)
		{
			string name = "SOFTWARE\\" + pSubKeyl1 + "\\" + pSubKeyl2;
			string result;
			try
			{
				RegistryKey registryKey;
				switch (iType)
				{
				case 0:
					registryKey = Registry.ClassesRoot.OpenSubKey(name, false);
					break;
				case 1:
					registryKey = Registry.CurrentUser.OpenSubKey(name, false);
					break;
				case 2:
					registryKey = Registry.LocalMachine.OpenSubKey(name, false);
					break;
				case 3:
					registryKey = Registry.Users.OpenSubKey(name, false);
					break;
				case 4:
					registryKey = Registry.CurrentConfig.OpenSubKey(name, false);
					break;
				case 5:
					registryKey = Registry.DynData.OpenSubKey(name, false);
					break;
				}
				string text = StringType.FromObject(registryKey.GetValue(pValueKey));
				registryKey.Close();
				result = text;
			}
			catch (SecurityException ex)
			{
				SecurityException ex2 = (SecurityException)ex;
				Interaction.MsgBox(ex2.Message, MsgBoxStyle.OkOnly, null);
				result = "";
			}
			catch (UnauthorizedAccessException ex3)
			{
				UnauthorizedAccessException ex4 = (UnauthorizedAccessException)ex3;
				Interaction.MsgBox(ex4.Message, MsgBoxStyle.OkOnly, null);
				result = "";
			}
			catch (Exception ex5)
			{
				result = "";
			}
			return result;
		}

		// Token: 0x04000001 RID: 1
		private const int iHKEY_CLASSES_ROOT = 0;

		// Token: 0x04000002 RID: 2
		private const int iHKEY_CURRENT_USER = 1;

		// Token: 0x04000003 RID: 3
		private const int iHKEY_LOCAL_MACHINE = 2;

		// Token: 0x04000004 RID: 4
		private const int iHKEY_USERS = 3;

		// Token: 0x04000005 RID: 5
		private const int iHKEY_CURRENT_CONFIG = 4;

		// Token: 0x04000006 RID: 6
		private const int iHKEY_DYN_DATA = 5;
	}
}
