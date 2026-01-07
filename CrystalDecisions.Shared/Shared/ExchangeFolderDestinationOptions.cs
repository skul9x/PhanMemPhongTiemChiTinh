using System;
using System.ComponentModel;
using System.Xml.Serialization;

namespace CrystalDecisions.Shared
{
	// Token: 0x02000139 RID: 313
	[XmlRoot]
	[CLSCompliant(true)]
	public class ExchangeFolderDestinationOptions : ExportDestinationOptions
	{
		// Token: 0x060003ED RID: 1005 RVA: 0x00010A54 File Offset: 0x0000FA54
		public ExchangeFolderDestinationOptions()
		{
		}

		// Token: 0x060003EE RID: 1006 RVA: 0x00010A8C File Offset: 0x0000FA8C
		public ExchangeFolderDestinationOptions(ExchangeFolderDestinationOptions destOption)
		{
			this.Profile = destOption.Profile;
			this.FolderPath = destOption.FolderPath;
			this.Password = destOption.Password;
			this.UDestinationType = destOption.UDestinationType;
		}

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x060003EF RID: 1007 RVA: 0x00010B04 File Offset: 0x0000FB04
		// (set) Token: 0x060003F0 RID: 1008 RVA: 0x00010B1C File Offset: 0x0000FB1C
		[XmlAttribute]
		public string Profile
		{
			get
			{
				return this.m_Profile;
			}
			set
			{
				this.m_Profile = value;
			}
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x060003F1 RID: 1009 RVA: 0x00010B28 File Offset: 0x0000FB28
		// (set) Token: 0x060003F2 RID: 1010 RVA: 0x00010B40 File Offset: 0x0000FB40
		[XmlAttribute]
		public string FolderPath
		{
			get
			{
				return this.m_FolderPath;
			}
			set
			{
				this.m_FolderPath = value;
			}
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x060003F3 RID: 1011 RVA: 0x00010B4C File Offset: 0x0000FB4C
		// (set) Token: 0x060003F4 RID: 1012 RVA: 0x00010B64 File Offset: 0x0000FB64
		[EditorBrowsable(EditorBrowsableState.Never)]
		[XmlAttribute]
		public int UDestinationType
		{
			get
			{
				return (int)this.m_DestinationType;
			}
			set
			{
				this.m_DestinationType = (ExchangeDestinationType)value;
			}
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x060003F5 RID: 1013 RVA: 0x00010B70 File Offset: 0x0000FB70
		// (set) Token: 0x060003F6 RID: 1014 RVA: 0x00010B88 File Offset: 0x0000FB88
		[XmlIgnore]
		public ExchangeDestinationType DestinationType
		{
			get
			{
				return this.m_DestinationType;
			}
			set
			{
				this.m_DestinationType = value;
			}
		}

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x060003F7 RID: 1015 RVA: 0x00010B94 File Offset: 0x0000FB94
		// (set) Token: 0x060003F8 RID: 1016 RVA: 0x00010BAC File Offset: 0x0000FBAC
		[XmlArrayItem(typeof(int))]
		[XmlArray]
		public int[] EncodedPassword
		{
			get
			{
				return this.m_Password;
			}
			set
			{
				this.m_Password = value;
			}
		}

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x060003F9 RID: 1017 RVA: 0x00010BB8 File Offset: 0x0000FBB8
		// (set) Token: 0x060003FA RID: 1018 RVA: 0x00010C28 File Offset: 0x0000FC28
		[XmlIgnore]
		public string Password
		{
			get
			{
				string result;
				if (this.EncodedPassword.Length == 0)
				{
					result = string.Empty;
				}
				else
				{
					EncryptionManager2 encryptionManager = new EncryptionManager2();
					byte[] array = new byte[this.m_Password.Length];
					for (int i = 0; i < this.m_Password.Length; i++)
					{
						array[i] = (byte)this.m_Password[i];
					}
					result = encryptionManager.DecryptData(array);
				}
				return result;
			}
			set
			{
				EncryptionManager2 encryptionManager = new EncryptionManager2();
				byte[] array = encryptionManager.EncryptData(value);
				this.m_Password = new int[array.Length];
				for (int i = 0; i < array.Length; i++)
				{
					this.m_Password[i] = (int)array[i];
				}
			}
		}

		// Token: 0x060003FB RID: 1019 RVA: 0x00010C74 File Offset: 0x0000FC74
		public override object Clone()
		{
			return new ExchangeFolderDestinationOptions(this);
		}

		// Token: 0x04000E18 RID: 3608
		private string m_Profile = string.Empty;

		// Token: 0x04000E19 RID: 3609
		private string m_FolderPath = string.Empty;

		// Token: 0x04000E1A RID: 3610
		private ExchangeDestinationType m_DestinationType = ExchangeDestinationType.ExchangePostDocMessage;

		// Token: 0x04000E1B RID: 3611
		private int[] m_Password = new int[0];
	}
}
