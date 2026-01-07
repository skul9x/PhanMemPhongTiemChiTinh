using System;
using System.Windows.Forms;
using Microsoft.Win32;

namespace VNS.Libs.RegistryManager
{
	// Token: 0x0200009A RID: 154
	public class RegManager
	{
		// Token: 0x170001BA RID: 442
		// (get) Token: 0x06000662 RID: 1634 RVA: 0x00021ED8 File Offset: 0x000200D8
		// (set) Token: 0x06000663 RID: 1635 RVA: 0x00021EF0 File Offset: 0x000200F0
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

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x06000664 RID: 1636 RVA: 0x00021EFC File Offset: 0x000200FC
		// (set) Token: 0x06000665 RID: 1637 RVA: 0x00021F14 File Offset: 0x00020114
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

		// Token: 0x170001BC RID: 444
		// (get) Token: 0x06000666 RID: 1638 RVA: 0x00021F20 File Offset: 0x00020120
		// (set) Token: 0x06000667 RID: 1639 RVA: 0x00021F38 File Offset: 0x00020138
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

		// Token: 0x06000668 RID: 1640 RVA: 0x00021F44 File Offset: 0x00020144
		public string Read(string KeyName)
		{
			RegistryKey registryKey = this.baseRegistryKey;
			RegistryKey registryKey2 = registryKey.OpenSubKey(this.subKey);
			string result;
			if (registryKey2 == null)
			{
				result = "";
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
					result = "";
				}
			}
			return result;
		}

		// Token: 0x06000669 RID: 1641 RVA: 0x00021FC8 File Offset: 0x000201C8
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

		// Token: 0x0600066A RID: 1642 RVA: 0x00022030 File Offset: 0x00020230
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

		// Token: 0x0600066B RID: 1643 RVA: 0x000220A0 File Offset: 0x000202A0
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

		// Token: 0x0600066C RID: 1644 RVA: 0x00022110 File Offset: 0x00020310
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

		// Token: 0x0600066D RID: 1645 RVA: 0x0002217C File Offset: 0x0002037C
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

		// Token: 0x0600066E RID: 1646 RVA: 0x000221E8 File Offset: 0x000203E8
		private void ShowErrorMessage(Exception e, string Title)
		{
			if (this.showError)
			{
				MessageBox.Show(e.Message, Title, MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x04000371 RID: 881
		private bool showError = false;

		// Token: 0x04000372 RID: 882
		private string subKey = "SOFTWARE\\" + Application.ProductName.ToUpper();

		// Token: 0x04000373 RID: 883
		private RegistryKey baseRegistryKey = Registry.LocalMachine;
	}
}
