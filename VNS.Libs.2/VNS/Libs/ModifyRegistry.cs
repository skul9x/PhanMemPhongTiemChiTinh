using System;
using System.Windows.Forms;
using Microsoft.Win32;

namespace VNS.Libs
{
	// Token: 0x0200006E RID: 110
	public class ModifyRegistry
	{
		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x060005F1 RID: 1521 RVA: 0x0001F848 File Offset: 0x0001DA48
		// (set) Token: 0x060005F2 RID: 1522 RVA: 0x0001F860 File Offset: 0x0001DA60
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

		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x060005F3 RID: 1523 RVA: 0x0001F86C File Offset: 0x0001DA6C
		// (set) Token: 0x060005F4 RID: 1524 RVA: 0x0001F884 File Offset: 0x0001DA84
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

		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x060005F5 RID: 1525 RVA: 0x0001F890 File Offset: 0x0001DA90
		// (set) Token: 0x060005F6 RID: 1526 RVA: 0x0001F8A8 File Offset: 0x0001DAA8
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

		// Token: 0x060005F7 RID: 1527 RVA: 0x0001F8B4 File Offset: 0x0001DAB4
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

		// Token: 0x060005F8 RID: 1528 RVA: 0x0001F930 File Offset: 0x0001DB30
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

		// Token: 0x060005F9 RID: 1529 RVA: 0x0001F998 File Offset: 0x0001DB98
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

		// Token: 0x060005FA RID: 1530 RVA: 0x0001FA08 File Offset: 0x0001DC08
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

		// Token: 0x060005FB RID: 1531 RVA: 0x0001FA78 File Offset: 0x0001DC78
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

		// Token: 0x060005FC RID: 1532 RVA: 0x0001FAE4 File Offset: 0x0001DCE4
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

		// Token: 0x060005FD RID: 1533 RVA: 0x0001FB50 File Offset: 0x0001DD50
		private void ShowErrorMessage(Exception e, string Title)
		{
			if (this.showError)
			{
				MessageBox.Show(e.Message, Title, MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x040002FF RID: 767
		private bool showError = false;

		// Token: 0x04000300 RID: 768
		private string subKey = "SOFTWARE\\" + Application.ProductName.ToUpper();

		// Token: 0x04000301 RID: 769
		private RegistryKey baseRegistryKey = Registry.LocalMachine;
	}
}
