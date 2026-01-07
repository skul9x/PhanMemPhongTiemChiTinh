using System;
using Microsoft.Practices.EnterpriseLibrary.Common.Instrumentation;

namespace Microsoft.Practices.EnterpriseLibrary.Data.Instrumentation
{
	// Token: 0x0200001D RID: 29
	[InstrumentationListener(typeof(DataInstrumentationListener), typeof(DataInstrumentationListenerBinder))]
	public class DataInstrumentationProvider
	{
		// Token: 0x14000001 RID: 1
		// (add) Token: 0x06000087 RID: 135 RVA: 0x000036E3 File Offset: 0x000026E3
		// (remove) Token: 0x06000088 RID: 136 RVA: 0x000036FC File Offset: 0x000026FC
		[InstrumentationProvider("ConnectionOpened")]
		public event EventHandler<EventArgs> connectionOpened;

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x06000089 RID: 137 RVA: 0x00003715 File Offset: 0x00002715
		// (remove) Token: 0x0600008A RID: 138 RVA: 0x0000372E File Offset: 0x0000272E
		[InstrumentationProvider("ConnectionFailed")]
		public event EventHandler<ConnectionFailedEventArgs> connectionFailed;

		// Token: 0x14000003 RID: 3
		// (add) Token: 0x0600008B RID: 139 RVA: 0x00003747 File Offset: 0x00002747
		// (remove) Token: 0x0600008C RID: 140 RVA: 0x00003760 File Offset: 0x00002760
		[InstrumentationProvider("CommandExecuted")]
		public event EventHandler<CommandExecutedEventArgs> commandExecuted;

		// Token: 0x14000004 RID: 4
		// (add) Token: 0x0600008D RID: 141 RVA: 0x00003779 File Offset: 0x00002779
		// (remove) Token: 0x0600008E RID: 142 RVA: 0x00003792 File Offset: 0x00002792
		[InstrumentationProvider("CommandFailed")]
		public event EventHandler<CommandFailedEventArgs> commandFailed;

		// Token: 0x0600008F RID: 143 RVA: 0x000037AB File Offset: 0x000027AB
		public void FireCommandExecutedEvent(DateTime startTime)
		{
			if (this.commandExecuted != null)
			{
				this.commandExecuted(this, new CommandExecutedEventArgs(startTime));
			}
		}

		// Token: 0x06000090 RID: 144 RVA: 0x000037C7 File Offset: 0x000027C7
		public void FireCommandFailedEvent(string commandText, string connectionString, Exception exception)
		{
			if (this.commandFailed != null)
			{
				this.commandFailed(this, new CommandFailedEventArgs(commandText, connectionString, exception));
			}
		}

		// Token: 0x06000091 RID: 145 RVA: 0x000037E5 File Offset: 0x000027E5
		public void FireConnectionOpenedEvent()
		{
			if (this.connectionOpened != null)
			{
				this.connectionOpened(this, new EventArgs());
			}
		}

		// Token: 0x06000092 RID: 146 RVA: 0x00003800 File Offset: 0x00002800
		public void FireConnectionFailedEvent(string connectionString, Exception exception)
		{
			if (this.connectionFailed != null)
			{
				this.connectionFailed(this, new ConnectionFailedEventArgs(connectionString, exception));
			}
		}
	}
}
