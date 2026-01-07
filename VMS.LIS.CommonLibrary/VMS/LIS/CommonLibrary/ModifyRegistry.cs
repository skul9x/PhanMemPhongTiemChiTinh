using System;
using System.Windows.Forms;
using Microsoft.Win32;

namespace VMS.LIS.CommonLibrary
{
	// Token: 0x02000040 RID: 64
	public class ModifyRegistry
	{
		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000203 RID: 515 RVA: 0x00013290 File Offset: 0x00011490
		// (set) Token: 0x06000204 RID: 516 RVA: 0x000132A8 File Offset: 0x000114A8
		public bool ShowError
		{
			get
			{
				return this.showError;
			}
			set
			{
				this.showError = value;
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000205 RID: 517 RVA: 0x000132B4 File Offset: 0x000114B4
		// (set) Token: 0x06000206 RID: 518 RVA: 0x000132CC File Offset: 0x000114CC
		public string SubKey
		{
			get
			{
				return this.subKey;
			}
			set
			{
				this.subKey = value;
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000207 RID: 519 RVA: 0x000132D8 File Offset: 0x000114D8
		// (set) Token: 0x06000208 RID: 520 RVA: 0x000132F0 File Offset: 0x000114F0
		public RegistryKey BaseRegistryKey
		{
			get
			{
				return this.baseRegistryKey;
			}
			set
			{
				this.baseRegistryKey = value;
			}
		}

		// Token: 0x06000209 RID: 521 RVA: 0x000132FC File Offset: 0x000114FC
		public string Read(string KeyName)
		{
			RegistryKey registryKey = this.baseRegistryKey;
			RegistryKey registryKey2 = registryKey.OpenSubKey(this.subKey);
			string result;
			if (registryKey2 == null)
			{
				result = null;
			}
			else
			{
				try
				{
					result = (string)registryKey2.GetValue(KeyName.ToUpper());
				}
				catch (Exception e)
				{
					this.ShowErrorMessage(e, "Reading registry " + KeyName.ToUpper());
					result = null;
				}
			}
			return result;
		}

		// Token: 0x0600020A RID: 522 RVA: 0x00013378 File Offset: 0x00011578
		public bool Write(string KeyName, object Value)
		{
			bool result;
			try
			{
				RegistryKey registryKey = this.baseRegistryKey;
				RegistryKey registryKey2 = registryKey.CreateSubKey(this.subKey);
				registryKey2.SetValue(KeyName.ToUpper(), Value);
				result = true;
			}
			catch (Exception e)
			{
				this.ShowErrorMessage(e, "Writing registry " + KeyName.ToUpper());
				result = false;
			}
			return result;
		}

		// Token: 0x0600020B RID: 523 RVA: 0x000133E0 File Offset: 0x000115E0
		public bool DeleteKey(string KeyName)
		{
			bool result;
			try
			{
				RegistryKey registryKey = this.baseRegistryKey;
				RegistryKey registryKey2 = registryKey.CreateSubKey(this.subKey);
				if (registryKey2 == null)
				{
					result = true;
				}
				else
				{
					registryKey2.DeleteValue(KeyName);
					result = true;
				}
			}
			catch (Exception e)
			{
				this.ShowErrorMessage(e, "Deleting SubKey " + this.subKey);
				result = false;
			}
			return result;
		}

		// Token: 0x0600020C RID: 524 RVA: 0x00013450 File Offset: 0x00011650
		public bool DeleteSubKeyTree()
		{
			bool result;
			try
			{
				RegistryKey registryKey = this.baseRegistryKey;
				RegistryKey registryKey2 = registryKey.OpenSubKey(this.subKey);
				if (registryKey2 != null)
				{
					registryKey.DeleteSubKeyTree(this.subKey);
				}
				result = true;
			}
			catch (Exception e)
			{
				this.ShowErrorMessage(e, "Deleting SubKey " + this.subKey);
				result = false;
			}
			return result;
		}

		// Token: 0x0600020D RID: 525 RVA: 0x000134C0 File Offset: 0x000116C0
		public int SubKeyCount()
		{
			int result;
			try
			{
				RegistryKey registryKey = this.baseRegistryKey;
				RegistryKey registryKey2 = registryKey.OpenSubKey(this.subKey);
				if (registryKey2 != null)
				{
					result = registryKey2.SubKeyCount;
				}
				else
				{
					result = 0;
				}
			}
			catch (Exception e)
			{
				this.ShowErrorMessage(e, "Retriving subkeys of " + this.subKey);
				result = 0;
			}
			return result;
		}

		// Token: 0x0600020E RID: 526 RVA: 0x0001352C File Offset: 0x0001172C
		public int ValueCount()
		{
			int result;
			try
			{
				RegistryKey registryKey = this.baseRegistryKey;
				RegistryKey registryKey2 = registryKey.OpenSubKey(this.subKey);
				if (registryKey2 != null)
				{
					result = registryKey2.ValueCount;
				}
				else
				{
					result = 0;
				}
			}
			catch (Exception e)
			{
				this.ShowErrorMessage(e, "Retriving keys of " + this.subKey);
				result = 0;
			}
			return result;
		}

		// Token: 0x0600020F RID: 527 RVA: 0x00013598 File Offset: 0x00011798
		private void ShowErrorMessage(Exception e, string Title)
		{
			if (this.showError)
			{
				MessageBox.Show(e.Message, Title, MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x040000B8 RID: 184
		private RegistryKey baseRegistryKey = Registry.LocalMachine;

		// Token: 0x040000B9 RID: 185
		private bool showError = false;

		// Token: 0x040000BA RID: 186
		private string subKey = "SOFTWARE\\" + Application.ProductName.ToUpper();
	}
}
