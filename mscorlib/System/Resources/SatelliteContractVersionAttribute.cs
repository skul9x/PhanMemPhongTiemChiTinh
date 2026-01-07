using System;
using System.Runtime.InteropServices;

namespace System.Resources
{
	/// <summary>Instructs the <see cref="T:System.Resources.ResourceManager" /> to ask for a particular version of a satellite assembly to simplify updates of the main assembly of an application.</summary>
	// Token: 0x02000371 RID: 881
	[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = false)]
	[ComVisible(true)]
	[__DynamicallyInvokable]
	public sealed class SatelliteContractVersionAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Resources.SatelliteContractVersionAttribute" /> class.</summary>
		/// <param name="version">A <see cref="T:System.String" /> with the version of the satellite assemblies to load. </param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="version" /> parameter is null. </exception>
		// Token: 0x06002C74 RID: 11380 RVA: 0x000AA010 File Offset: 0x000A8210
		[__DynamicallyInvokable]
		public SatelliteContractVersionAttribute(string version)
		{
			if (version == null)
			{
				throw new ArgumentNullException("version");
			}
			this._version = version;
		}

		/// <summary>Gets the version of the satellite assemblies with the required resources.</summary>
		/// <returns>A <see cref="T:System.String" /> containing the version of the satellite assemblies with the required resources.</returns>
		// Token: 0x170005D9 RID: 1497
		// (get) Token: 0x06002C75 RID: 11381 RVA: 0x000AA02D File Offset: 0x000A822D
		[__DynamicallyInvokable]
		public string Version
		{
			[__DynamicallyInvokable]
			get
			{
				return this._version;
			}
		}

		// Token: 0x040011D7 RID: 4567
		private string _version;
	}
}
