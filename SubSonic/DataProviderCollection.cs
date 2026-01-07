using System;
using System.Configuration.Provider;

namespace SubSonic
{
	/// <summary>
	/// Summary for the DataProviderCollection class
	/// </summary>
	// Token: 0x02000046 RID: 70
	public class DataProviderCollection : ProviderCollection
	{
		/// <summary>
		/// Gets the <see cref="T:SubSonic.DataProvider" /> with the specified name.
		/// </summary>
		/// <value></value>
		// Token: 0x170000B3 RID: 179
		public DataProvider this[string name]
		{
			get
			{
				return (DataProvider)base[name];
			}
		}

		/// <summary>
		/// Adds a provider to the collection.
		/// </summary>
		/// <param name="provider">The provider to be added.</param>
		/// <exception cref="T:System.NotSupportedException">The collection is read-only.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		/// 	<paramref name="provider" /> is null.</exception>
		/// <exception cref="T:System.ArgumentException">The <see cref="P:System.Configuration.Provider.ProviderBase.Name" /> of <paramref name="provider" /> is null.- or -The length of the <see cref="P:System.Configuration.Provider.ProviderBase.Name" /> of <paramref name="provider" /> is less than 1.</exception>
		/// <PermissionSet>
		/// 	<IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		/// </PermissionSet>
		// Token: 0x06000367 RID: 871 RVA: 0x0000E810 File Offset: 0x0000CA10
		public override void Add(ProviderBase provider)
		{
			if (provider == null)
			{
				throw new ArgumentNullException("provider");
			}
			if (!(provider is DataProvider))
			{
				throw new ArgumentException("Invalid provider type", "provider");
			}
			if (base[provider.Name] == null)
			{
				lock (DataProviderCollection._lockProvider)
				{
					if (base[provider.Name] == null)
					{
						base.Add(provider);
					}
				}
			}
		}

		// Token: 0x040001FC RID: 508
		private static readonly object _lockProvider = new object();
	}
}
