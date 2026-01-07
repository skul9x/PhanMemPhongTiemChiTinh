using System;
using System.Security.Permissions;

namespace System.Diagnostics
{
	/// <summary>Allows control of code access permissions for event logging.</summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x020004CE RID: 1230
	[Serializable]
	public sealed class EventLogPermission : ResourcePermissionBase
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Diagnostics.EventLogPermission" /> class.</summary>
		// Token: 0x06002E5A RID: 11866 RVA: 0x000D1501 File Offset: 0x000CF701
		public EventLogPermission()
		{
			this.SetNames();
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Diagnostics.EventLogPermission" /> class with the specified permission state.</summary>
		/// <param name="state">One of the <see cref="T:System.Security.Permissions.PermissionState" /> values. </param>
		/// <exception cref="T:System.ArgumentException">The <paramref name="state" /> parameter is not a valid value of <see cref="T:System.Security.Permissions.PermissionState" />. </exception>
		// Token: 0x06002E5B RID: 11867 RVA: 0x000D150F File Offset: 0x000CF70F
		public EventLogPermission(PermissionState state) : base(state)
		{
			this.SetNames();
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Diagnostics.EventLogPermission" /> class with the specified access levels and the name of the computer to use.</summary>
		/// <param name="permissionAccess">One of the <see cref="T:System.Diagnostics.EventLogPermissionAccess" /> values. </param>
		/// <param name="machineName">The name of the computer on which to read or write events. </param>
		// Token: 0x06002E5C RID: 11868 RVA: 0x000D151E File Offset: 0x000CF71E
		public EventLogPermission(EventLogPermissionAccess permissionAccess, string machineName)
		{
			this.SetNames();
			this.AddPermissionAccess(new EventLogPermissionEntry(permissionAccess, machineName));
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Diagnostics.EventLogPermission" /> class with the specified permission access level entries.</summary>
		/// <param name="permissionAccessEntries">An array of <see cref="T:System.Diagnostics.EventLogPermissionEntry" /> objects. The <see cref="P:System.Diagnostics.EventLogPermission.PermissionEntries" /> property is set to this value. </param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="permissionAccessEntries" /> is null.</exception>
		// Token: 0x06002E5D RID: 11869 RVA: 0x000D153C File Offset: 0x000CF73C
		public EventLogPermission(EventLogPermissionEntry[] permissionAccessEntries)
		{
			if (permissionAccessEntries == null)
			{
				throw new ArgumentNullException("permissionAccessEntries");
			}
			this.SetNames();
			for (int i = 0; i < permissionAccessEntries.Length; i++)
			{
				this.AddPermissionAccess(permissionAccessEntries[i]);
			}
		}

		/// <summary>Gets the collection of permission entries for this permissions request.</summary>
		/// <returns>A <see cref="T:System.Diagnostics.EventLogPermissionEntryCollection" /> that contains the permission entries for this permissions request.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x17000B35 RID: 2869
		// (get) Token: 0x06002E5E RID: 11870 RVA: 0x000D157A File Offset: 0x000CF77A
		public EventLogPermissionEntryCollection PermissionEntries
		{
			get
			{
				if (this.innerCollection == null)
				{
					this.innerCollection = new EventLogPermissionEntryCollection(this, base.GetPermissionEntries());
				}
				return this.innerCollection;
			}
		}

		// Token: 0x06002E5F RID: 11871 RVA: 0x000D159C File Offset: 0x000CF79C
		internal void AddPermissionAccess(EventLogPermissionEntry entry)
		{
			base.AddPermissionAccess(entry.GetBaseEntry());
		}

		// Token: 0x06002E60 RID: 11872 RVA: 0x000D15AA File Offset: 0x000CF7AA
		internal new void Clear()
		{
			base.Clear();
		}

		// Token: 0x06002E61 RID: 11873 RVA: 0x000D15B2 File Offset: 0x000CF7B2
		internal void RemovePermissionAccess(EventLogPermissionEntry entry)
		{
			base.RemovePermissionAccess(entry.GetBaseEntry());
		}

		// Token: 0x06002E62 RID: 11874 RVA: 0x000D15C0 File Offset: 0x000CF7C0
		private void SetNames()
		{
			base.PermissionAccessType = typeof(EventLogPermissionAccess);
			base.TagNames = new string[]
			{
				"Machine"
			};
		}

		// Token: 0x04002757 RID: 10071
		private EventLogPermissionEntryCollection innerCollection;
	}
}
