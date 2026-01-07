using System;
using System.Windows.Forms;
using Microsoft.Win32;

namespace VNS.Libs
{
	// Token: 0x02000039 RID: 57
	public class ModifyRegistry
	{
		// Token: 0x17000014 RID: 20
		// (get) Token: 0x060001E1 RID: 481 RVA: 0x000139C0 File Offset: 0x00011BC0
		// (set) Token: 0x060001E2 RID: 482 RVA: 0x000139D8 File Offset: 0x00011BD8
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
		// (get) Token: 0x060001E3 RID: 483 RVA: 0x000139E4 File Offset: 0x00011BE4
		// (set) Token: 0x060001E4 RID: 484 RVA: 0x000139FC File Offset: 0x00011BFC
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
		// (get) Token: 0x060001E5 RID: 485 RVA: 0x00013A08 File Offset: 0x00011C08
		// (set) Token: 0x060001E6 RID: 486 RVA: 0x00013A20 File Offset: 0x00011C20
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

		// Token: 0x060001E7 RID: 487 RVA: 0x00013A2C File Offset: 0x00011C2C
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

		// Token: 0x060001E8 RID: 488 RVA: 0x00013AA8 File Offset: 0x00011CA8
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

		// Token: 0x060001E9 RID: 489 RVA: 0x00013B10 File Offset: 0x00011D10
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

		// Token: 0x060001EA RID: 490 RVA: 0x00013B80 File Offset: 0x00011D80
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

		// Token: 0x060001EB RID: 491 RVA: 0x00013BF0 File Offset: 0x00011DF0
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

		// Token: 0x060001EC RID: 492 RVA: 0x00013C5C File Offset: 0x00011E5C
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

		// Token: 0x060001ED RID: 493 RVA: 0x00013CC8 File Offset: 0x00011EC8
		private void ShowErrorMessage(Exception e, string Title)
		{
			if (this.showError)
			{
				MessageBox.Show(e.Message, Title, MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x040000E1 RID: 225
		private bool showError = false;

		// Token: 0x040000E2 RID: 226
		private string subKey = "SOFTWARE\\" + Application.ProductName.ToUpper();

		// Token: 0x040000E3 RID: 227
		private RegistryKey baseRegistryKey = Registry.LocalMachine;
	}
}
