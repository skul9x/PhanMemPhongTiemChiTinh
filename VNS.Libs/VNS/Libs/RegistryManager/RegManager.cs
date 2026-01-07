using System;
using System.Windows.Forms;
using Microsoft.Win32;

namespace VNS.Libs.RegistryManager
{
	// Token: 0x02000060 RID: 96
	public class RegManager
	{
		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000252 RID: 594 RVA: 0x00016054 File Offset: 0x00014254
		// (set) Token: 0x06000253 RID: 595 RVA: 0x0001606C File Offset: 0x0001426C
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

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000254 RID: 596 RVA: 0x00016078 File Offset: 0x00014278
		// (set) Token: 0x06000255 RID: 597 RVA: 0x00016090 File Offset: 0x00014290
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

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000256 RID: 598 RVA: 0x0001609C File Offset: 0x0001429C
		// (set) Token: 0x06000257 RID: 599 RVA: 0x000160B4 File Offset: 0x000142B4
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

		// Token: 0x06000258 RID: 600 RVA: 0x000160C0 File Offset: 0x000142C0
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

		// Token: 0x06000259 RID: 601 RVA: 0x00016144 File Offset: 0x00014344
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

		// Token: 0x0600025A RID: 602 RVA: 0x000161AC File Offset: 0x000143AC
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

		// Token: 0x0600025B RID: 603 RVA: 0x0001621C File Offset: 0x0001441C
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

		// Token: 0x0600025C RID: 604 RVA: 0x0001628C File Offset: 0x0001448C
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

		// Token: 0x0600025D RID: 605 RVA: 0x000162F8 File Offset: 0x000144F8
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

		// Token: 0x0600025E RID: 606 RVA: 0x00016364 File Offset: 0x00014564
		private void ShowErrorMessage(Exception e, string Title)
		{
			if (this.showError)
			{
				MessageBox.Show(e.Message, Title, MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x04000134 RID: 308
		private bool showError = false;

		// Token: 0x04000135 RID: 309
		private string subKey = "SOFTWARE\\" + Application.ProductName.ToUpper();

		// Token: 0x04000136 RID: 310
		private RegistryKey baseRegistryKey = Registry.LocalMachine;
	}
}
