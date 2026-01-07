using System;
using System.ComponentModel;

namespace Microsoft.VisualBasic.ApplicationServices
{
	/// <summary>
	///               Indicates the type of role to check when calling the My.User.IsInRole Method.
	///           </summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x02000006 RID: 6
	[TypeConverter(typeof(BuiltInRoleConverter))]
	public enum BuiltInRole
	{
		/// <summary>
		///               Account operators manage the user accounts on a computer or domain.
		///           </summary>
		// Token: 0x0400000C RID: 12
		AccountOperator = 548,
		/// <summary>
		///               Administrators have complete and unrestricted access to the computer or domain.
		///           </summary>
		// Token: 0x0400000D RID: 13
		Administrator = 544,
		/// <summary>
		///               Backup operators can override security restrictions for the sole purpose of backing up or restoring files.
		///           </summary>
		// Token: 0x0400000E RID: 14
		BackupOperator = 551,
		/// <summary>
		///               Guests are more restricted than users.
		///           </summary>
		// Token: 0x0400000F RID: 15
		Guest = 546,
		/// <summary>
		///               Power users possess most administrative permissions with some restrictions. Thus, power users can run legacy applications, in addition to certified applications.
		///           </summary>
		// Token: 0x04000010 RID: 16
		PowerUser,
		/// <summary>
		///               Print operators can take control of a printer.
		///           </summary>
		// Token: 0x04000011 RID: 17
		PrintOperator = 550,
		/// <summary>
		///               Replicators support file replication in a domain.
		///           </summary>
		// Token: 0x04000012 RID: 18
		Replicator = 552,
		/// <summary>
		///               System operators manage a particular computer.
		///           </summary>
		// Token: 0x04000013 RID: 19
		SystemOperator = 549,
		/// <summary>
		///               Users are prevented from making accidental or intentional system-wide changes. Thus, users can run certified applications, but not most legacy applications.
		///           </summary>
		// Token: 0x04000014 RID: 20
		User = 545
	}
}
