using System;

namespace System.Web.Configuration
{
	/// <summary>Specifies whether stronger encryption methods introduced in .NET Framework version 2.0 Service Pack 2 can be used.</summary>
	// Token: 0x02000711 RID: 1809
	public enum MachineKeyCompatibilityMode
	{
		/// <summary>Use the encryption methods that were implemented in .NET Framework versions earlier than version 2.0 Service Pack 2.</summary>
		// Token: 0x04002E35 RID: 11829
		Framework20SP1,
		/// <summary>Use the encryption methods implemented in .NET Framework version 2.0 </summary>
		// Token: 0x04002E36 RID: 11830
		Framework20SP2,
		// Token: 0x04002E37 RID: 11831
		Framework45
	}
}
