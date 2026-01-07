using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Microsoft.Win32;

namespace \u0007\u0004\u0002
{
	// Token: 0x020000A4 RID: 164
	internal class \u000F\u0004\u0002 : License
	{
		// Token: 0x06000666 RID: 1638 RVA: 0x0003422C File Offset: 0x00030A2C
		public override void Dispose()
		{
		}

		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x06000667 RID: 1639 RVA: 0x00034230 File Offset: 0x00030A30
		public override string LicenseKey
		{
			get
			{
				return this.LicenseKey;
			}
		}

		// Token: 0x06000668 RID: 1640 RVA: 0x00034238 File Offset: 0x00030A38
		internal \u000F\u0004\u0002(Type type, \u0008\u0004\u0002 licenseStatus, \u001A\u0004\u0002 license)
		{
			this.Type = type;
			this.LicenseStatus = licenseStatus;
			this.License = license;
		}

		// Token: 0x06000669 RID: 1641 RVA: 0x00034258 File Offset: 0x00030A58
		internal \u000F\u0004\u0002(Type type, \u0008\u0004\u0002 licenseStatus) : this(type, licenseStatus, null)
		{
		}

		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x0600066A RID: 1642 RVA: 0x00034264 File Offset: 0x00030A64
		// (set) Token: 0x0600066B RID: 1643 RVA: 0x0003426C File Offset: 0x00030A6C
		internal \u0008\u0004\u0002 LicenseStatus { get; set; }

		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x0600066C RID: 1644 RVA: 0x00034278 File Offset: 0x00030A78
		// (set) Token: 0x0600066D RID: 1645 RVA: 0x00034280 File Offset: 0x00030A80
		internal \u001A\u0004\u0002 License { get; set; }

		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x0600066E RID: 1646 RVA: 0x0003428C File Offset: 0x00030A8C
		// (set) Token: 0x0600066F RID: 1647 RVA: 0x00034294 File Offset: 0x00030A94
		internal Type Type { get; set; }

		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x06000670 RID: 1648 RVA: 0x000342A0 File Offset: 0x00030AA0
		internal int EvaluationDaysElapsed
		{
			get
			{
				if (this.LicenseStatus == \u0008\u0004\u0002.\u0001)
				{
					return -1;
				}
				DateTime value = DateTime.Today;
				try
				{
					RegistryKey registryKey = Registry.CurrentUser.CreateSubKey("Software\\ComponentOne\\UsageData");
					if (registryKey != null)
					{
						string name = this.Type.ToString().GetHashCode().ToString();
						object value2 = registryKey.GetValue(name);
						if (value2 == null)
						{
							registryKey.SetValue(name, DateTime.Today.ToBinary().ToString());
						}
						else if (value2 is string)
						{
							value = DateTime.FromBinary(long.Parse((string)value2));
						}
					}
				}
				catch
				{
				}
				return (int)DateTime.Today.Subtract(value).TotalDays;
			}
		}

		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x06000671 RID: 1649 RVA: 0x0003435C File Offset: 0x00030B5C
		internal int EvaluationDaysLeft
		{
			get
			{
				return 30 - this.EvaluationDaysElapsed;
			}
		}

		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x06000672 RID: 1650 RVA: 0x00034368 File Offset: 0x00030B68
		// (set) Token: 0x06000673 RID: 1651 RVA: 0x00034370 File Offset: 0x00030B70
		internal bool ShouldNag { get; set; }

		// Token: 0x170001D9 RID: 473
		// (get) Token: 0x06000674 RID: 1652 RVA: 0x0003437C File Offset: 0x00030B7C
		internal bool IsValid
		{
			get
			{
				return this.LicenseStatus == \u0008\u0004\u0002.\u0001;
			}
		}

		// Token: 0x170001DA RID: 474
		// (get) Token: 0x06000675 RID: 1653 RVA: 0x00034388 File Offset: 0x00030B88
		internal bool IsExpired
		{
			get
			{
				return this.LicenseStatus == \u0008\u0004\u0002.\u0002;
			}
		}

		// Token: 0x170001DB RID: 475
		// (get) Token: 0x06000676 RID: 1654 RVA: 0x00034394 File Offset: 0x00030B94
		// (set) Token: 0x06000677 RID: 1655 RVA: 0x0003439C File Offset: 0x00030B9C
		internal bool IsLocalHost { get; set; }

		// Token: 0x170001DC RID: 476
		// (get) Token: 0x06000678 RID: 1656 RVA: 0x000343A8 File Offset: 0x00030BA8
		[Obsolete("Use 'IsValid' or 'LicenseStatus' instead.")]
		internal bool Full
		{
			get
			{
				return this.IsValid;
			}
		}

		// Token: 0x170001DD RID: 477
		// (get) Token: 0x06000679 RID: 1657 RVA: 0x000343B0 File Offset: 0x00030BB0
		[Obsolete("Use 'IsExpired' or 'LicenseStatus' instead.")]
		internal bool Expired
		{
			get
			{
				return this.IsExpired;
			}
		}

		// Token: 0x0400061F RID: 1567
		private const int \u0001 = 30;

		// Token: 0x04000620 RID: 1568
		[CompilerGenerated]
		private \u0008\u0004\u0002 \u0002;

		// Token: 0x04000621 RID: 1569
		[CompilerGenerated]
		private \u001A\u0004\u0002 \u0003;

		// Token: 0x04000622 RID: 1570
		[CompilerGenerated]
		private Type \u0004;

		// Token: 0x04000623 RID: 1571
		[CompilerGenerated]
		private bool \u0005;

		// Token: 0x04000624 RID: 1572
		[CompilerGenerated]
		private bool \u0006;
	}
}
