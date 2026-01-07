using System;
using System.ComponentModel;
using System.Web.UI;
using System.Xml.Serialization;

namespace CrystalDecisions.Shared
{
	// Token: 0x02000158 RID: 344
	[CLSCompliant(true)]
	[XmlRoot]
	public class ConnectionInfo : ICloneable
	{
		// Token: 0x060005C2 RID: 1474 RVA: 0x00017694 File Offset: 0x00016694
		public ConnectionInfo()
		{
		}

		// Token: 0x060005C3 RID: 1475 RVA: 0x000176F4 File Offset: 0x000166F4
		public ConnectionInfo(ConnectionInfo connectionInfo)
		{
			this.ServerName = connectionInfo.ServerName;
			this.DatabaseName = connectionInfo.DatabaseName;
			this.UserID = connectionInfo.UserID;
			this.Password = connectionInfo.Password;
			this.Type = connectionInfo.Type;
			this.Attributes = new DbConnectionAttributes(connectionInfo.Attributes);
			this.m_AllowCustomConnection = connectionInfo.m_AllowCustomConnection;
			this.IntegratedSecurity = connectionInfo.IntegratedSecurity;
		}

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x060005C4 RID: 1476 RVA: 0x000177C0 File Offset: 0x000167C0
		// (set) Token: 0x060005C5 RID: 1477 RVA: 0x000177D8 File Offset: 0x000167D8
		[XmlAttribute]
		public virtual bool AllowCustomConnection
		{
			get
			{
				return this.m_AllowCustomConnection;
			}
			set
			{
				this.m_AllowCustomConnection = value;
			}
		}

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x060005C6 RID: 1478 RVA: 0x000177E4 File Offset: 0x000167E4
		// (set) Token: 0x060005C7 RID: 1479 RVA: 0x000177FC File Offset: 0x000167FC
		[XmlAttribute]
		public virtual bool IntegratedSecurity
		{
			get
			{
				return this.m_bIntegratedSecurity;
			}
			set
			{
				this.m_bIntegratedSecurity = value;
			}
		}

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x060005C8 RID: 1480 RVA: 0x00017808 File Offset: 0x00016808
		// (set) Token: 0x060005C9 RID: 1481 RVA: 0x00017820 File Offset: 0x00016820
		[XmlAttribute]
		public string ServerName
		{
			get
			{
				return this.m_ServerName;
			}
			set
			{
				this.m_ServerName = value;
			}
		}

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x060005CA RID: 1482 RVA: 0x0001782C File Offset: 0x0001682C
		// (set) Token: 0x060005CB RID: 1483 RVA: 0x00017844 File Offset: 0x00016844
		[XmlAttribute]
		public string DatabaseName
		{
			get
			{
				return this.m_DatabaseName;
			}
			set
			{
				this.m_DatabaseName = value;
			}
		}

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x060005CC RID: 1484 RVA: 0x00017850 File Offset: 0x00016850
		// (set) Token: 0x060005CD RID: 1485 RVA: 0x00017868 File Offset: 0x00016868
		[XmlAttribute]
		public string UserID
		{
			get
			{
				return this.m_UserID;
			}
			set
			{
				this.m_UserID = value;
			}
		}

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x060005CE RID: 1486 RVA: 0x00017874 File Offset: 0x00016874
		// (set) Token: 0x060005CF RID: 1487 RVA: 0x000178AA File Offset: 0x000168AA
		[XmlArray]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[XmlArrayItem(typeof(int))]
		public int[] EncodedPassword
		{
			get
			{
				if (this.m_Password == null)
				{
					this.m_Password = new int[0];
				}
				return this.m_Password;
			}
			set
			{
				this.m_Password = value;
			}
		}

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x060005D0 RID: 1488 RVA: 0x000178B4 File Offset: 0x000168B4
		// (set) Token: 0x060005D1 RID: 1489 RVA: 0x00017924 File Offset: 0x00016924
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
				if (string.Compare(value, string.Empty, true) != 0)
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
		}

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x060005D2 RID: 1490 RVA: 0x00017988 File Offset: 0x00016988
		// (set) Token: 0x060005D3 RID: 1491 RVA: 0x000179BD File Offset: 0x000169BD
		[XmlElement("Attributes", typeof(DbConnectionAttributes), IsNullable = true)]
		public DbConnectionAttributes Attributes
		{
			get
			{
				if (this.m_Attributes == null)
				{
					this.m_Attributes = new DbConnectionAttributes();
				}
				return this.m_Attributes;
			}
			set
			{
				this.m_Attributes = value;
			}
		}

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x060005D4 RID: 1492 RVA: 0x000179C8 File Offset: 0x000169C8
		// (set) Token: 0x060005D5 RID: 1493 RVA: 0x000179E0 File Offset: 0x000169E0
		[XmlIgnore]
		public ConnectionInfoType Type
		{
			get
			{
				return this.m_Type;
			}
			set
			{
				this.m_Type = value;
			}
		}

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x060005D6 RID: 1494 RVA: 0x000179EC File Offset: 0x000169EC
		// (set) Token: 0x060005D7 RID: 1495 RVA: 0x00017A04 File Offset: 0x00016A04
		[XmlAttribute]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public int UType
		{
			get
			{
				return (int)this.m_Type;
			}
			set
			{
				this.m_Type = (ConnectionInfoType)value;
			}
		}

		// Token: 0x060005D8 RID: 1496 RVA: 0x00017A10 File Offset: 0x00016A10
		public virtual object Clone()
		{
			return new ConnectionInfo(this);
		}

		// Token: 0x04000EBF RID: 3775
		private string m_ServerName = string.Empty;

		// Token: 0x04000EC0 RID: 3776
		private string m_DatabaseName = string.Empty;

		// Token: 0x04000EC1 RID: 3777
		private string m_UserID = string.Empty;

		// Token: 0x04000EC2 RID: 3778
		private int[] m_Password = new int[0];

		// Token: 0x04000EC3 RID: 3779
		private ConnectionInfoType m_Type = ConnectionInfoType.Unknown;

		// Token: 0x04000EC4 RID: 3780
		private DbConnectionAttributes m_Attributes = null;

		// Token: 0x04000EC5 RID: 3781
		private bool m_AllowCustomConnection = false;

		// Token: 0x04000EC6 RID: 3782
		private bool m_bIntegratedSecurity = false;
	}
}
