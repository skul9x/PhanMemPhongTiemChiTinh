using System;
using Microsoft.Practices.EnterpriseLibrary.Common.Instrumentation;

namespace Microsoft.Practices.EnterpriseLibrary.Data.Instrumentation
{
	// Token: 0x0200001C RID: 28
	public class DataInstrumentationListenerBinder : IExplicitInstrumentationBinder
	{
		// Token: 0x06000085 RID: 133 RVA: 0x00003678 File Offset: 0x00002678
		public void Bind(object source, object listener)
		{
			DataInstrumentationListener @object = (DataInstrumentationListener)listener;
			DataInstrumentationProvider dataInstrumentationProvider = (DataInstrumentationProvider)source;
			dataInstrumentationProvider.commandExecuted += @object.CommandExecuted;
			dataInstrumentationProvider.commandFailed += @object.CommandFailed;
			dataInstrumentationProvider.connectionFailed += @object.ConnectionFailed;
			dataInstrumentationProvider.connectionOpened += @object.ConnectionOpened;
		}
	}
}
