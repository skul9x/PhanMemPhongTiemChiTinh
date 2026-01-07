using System;
using System.ComponentModel;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.Threading;

namespace NLog.LogReceiverService
{
	/// <summary>
	/// Log Receiver Client using WCF.
	/// </summary>
	// Token: 0x020000EE RID: 238
	public sealed class WcfLogReceiverClient : ClientBase<ILogReceiverClient>, ILogReceiverClient
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.LogReceiverService.WcfLogReceiverClient" /> class.
		/// </summary>
		// Token: 0x06000724 RID: 1828 RVA: 0x00013DFD File Offset: 0x00011FFD
		public WcfLogReceiverClient()
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.LogReceiverService.WcfLogReceiverClient" /> class.
		/// </summary>
		/// <param name="endpointConfigurationName">Name of the endpoint configuration.</param>
		// Token: 0x06000725 RID: 1829 RVA: 0x00013E05 File Offset: 0x00012005
		public WcfLogReceiverClient(string endpointConfigurationName) : base(endpointConfigurationName)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.LogReceiverService.WcfLogReceiverClient" /> class.
		/// </summary>
		/// <param name="endpointConfigurationName">Name of the endpoint configuration.</param>
		/// <param name="remoteAddress">The remote address.</param>
		// Token: 0x06000726 RID: 1830 RVA: 0x00013E0E File Offset: 0x0001200E
		public WcfLogReceiverClient(string endpointConfigurationName, string remoteAddress) : base(endpointConfigurationName, remoteAddress)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.LogReceiverService.WcfLogReceiverClient" /> class.
		/// </summary>
		/// <param name="endpointConfigurationName">Name of the endpoint configuration.</param>
		/// <param name="remoteAddress">The remote address.</param>
		// Token: 0x06000727 RID: 1831 RVA: 0x00013E18 File Offset: 0x00012018
		public WcfLogReceiverClient(string endpointConfigurationName, EndpointAddress remoteAddress) : base(endpointConfigurationName, remoteAddress)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.LogReceiverService.WcfLogReceiverClient" /> class.
		/// </summary>
		/// <param name="binding">The binding.</param>
		/// <param name="remoteAddress">The remote address.</param>
		// Token: 0x06000728 RID: 1832 RVA: 0x00013E22 File Offset: 0x00012022
		public WcfLogReceiverClient(Binding binding, EndpointAddress remoteAddress) : base(binding, remoteAddress)
		{
		}

		/// <summary>
		/// Occurs when the log message processing has completed.
		/// </summary>
		// Token: 0x14000007 RID: 7
		// (add) Token: 0x06000729 RID: 1833 RVA: 0x00013E2C File Offset: 0x0001202C
		// (remove) Token: 0x0600072A RID: 1834 RVA: 0x00013E45 File Offset: 0x00012045
		public event EventHandler<AsyncCompletedEventArgs> ProcessLogMessagesCompleted;

		/// <summary>
		/// Occurs when Open operation has completed.
		/// </summary>
		// Token: 0x14000008 RID: 8
		// (add) Token: 0x0600072B RID: 1835 RVA: 0x00013E5E File Offset: 0x0001205E
		// (remove) Token: 0x0600072C RID: 1836 RVA: 0x00013E77 File Offset: 0x00012077
		public event EventHandler<AsyncCompletedEventArgs> OpenCompleted;

		/// <summary>
		/// Occurs when Close operation has completed.
		/// </summary>
		// Token: 0x14000009 RID: 9
		// (add) Token: 0x0600072D RID: 1837 RVA: 0x00013E90 File Offset: 0x00012090
		// (remove) Token: 0x0600072E RID: 1838 RVA: 0x00013EA9 File Offset: 0x000120A9
		public event EventHandler<AsyncCompletedEventArgs> CloseCompleted;

		/// <summary>
		/// Opens the client asynchronously.
		/// </summary>
		// Token: 0x0600072F RID: 1839 RVA: 0x00013EC2 File Offset: 0x000120C2
		public void OpenAsync()
		{
			this.OpenAsync(null);
		}

		/// <summary>
		/// Opens the client asynchronously.
		/// </summary>
		/// <param name="userState">User-specific state.</param>
		// Token: 0x06000730 RID: 1840 RVA: 0x00013ECB File Offset: 0x000120CB
		public void OpenAsync(object userState)
		{
			base.InvokeAsync(new ClientBase<ILogReceiverClient>.BeginOperationDelegate(this.OnBeginOpen), null, new ClientBase<ILogReceiverClient>.EndOperationDelegate(this.OnEndOpen), new SendOrPostCallback(this.OnOpenCompleted), userState);
		}

		/// <summary>
		/// Closes the client asynchronously.
		/// </summary>
		// Token: 0x06000731 RID: 1841 RVA: 0x00013EF9 File Offset: 0x000120F9
		public void CloseAsync()
		{
			this.CloseAsync(null);
		}

		/// <summary>
		/// Closes the client asynchronously.
		/// </summary>
		/// <param name="userState">User-specific state.</param>
		// Token: 0x06000732 RID: 1842 RVA: 0x00013F02 File Offset: 0x00012102
		public void CloseAsync(object userState)
		{
			base.InvokeAsync(new ClientBase<ILogReceiverClient>.BeginOperationDelegate(this.OnBeginClose), null, new ClientBase<ILogReceiverClient>.EndOperationDelegate(this.OnEndClose), new SendOrPostCallback(this.OnCloseCompleted), userState);
		}

		/// <summary>
		/// Processes the log messages asynchronously.
		/// </summary>
		/// <param name="events">The events to send.</param>
		// Token: 0x06000733 RID: 1843 RVA: 0x00013F30 File Offset: 0x00012130
		public void ProcessLogMessagesAsync(NLogEvents events)
		{
			this.ProcessLogMessagesAsync(events, null);
		}

		/// <summary>
		/// Processes the log messages asynchronously.
		/// </summary>
		/// <param name="events">The events to send.</param>
		/// <param name="userState">User-specific state.</param>
		// Token: 0x06000734 RID: 1844 RVA: 0x00013F3C File Offset: 0x0001213C
		public void ProcessLogMessagesAsync(NLogEvents events, object userState)
		{
			base.InvokeAsync(new ClientBase<ILogReceiverClient>.BeginOperationDelegate(this.OnBeginProcessLogMessages), new object[]
			{
				events
			}, new ClientBase<ILogReceiverClient>.EndOperationDelegate(this.OnEndProcessLogMessages), new SendOrPostCallback(this.OnProcessLogMessagesCompleted), userState);
		}

		/// <summary>
		/// Begins processing of log messages.
		/// </summary>
		/// <param name="events">The events to send.</param>
		/// <param name="callback">The callback.</param>
		/// <param name="asyncState">Asynchronous state.</param>
		/// <returns>
		/// IAsyncResult value which can be passed to <see cref="M:NLog.LogReceiverService.ILogReceiverClient.EndProcessLogMessages(System.IAsyncResult)" />.
		/// </returns>
		// Token: 0x06000735 RID: 1845 RVA: 0x00013F80 File Offset: 0x00012180
		IAsyncResult ILogReceiverClient.BeginProcessLogMessages(NLogEvents events, AsyncCallback callback, object asyncState)
		{
			return base.Channel.BeginProcessLogMessages(events, callback, asyncState);
		}

		/// <summary>
		/// Ends asynchronous processing of log messages.
		/// </summary>
		/// <param name="result">The result.</param>
		// Token: 0x06000736 RID: 1846 RVA: 0x00013F90 File Offset: 0x00012190
		void ILogReceiverClient.EndProcessLogMessages(IAsyncResult result)
		{
			base.Channel.EndProcessLogMessages(result);
		}

		// Token: 0x06000737 RID: 1847 RVA: 0x00013FA0 File Offset: 0x000121A0
		private IAsyncResult OnBeginProcessLogMessages(object[] inValues, AsyncCallback callback, object asyncState)
		{
			NLogEvents events = (NLogEvents)inValues[0];
			return ((ILogReceiverClient)this).BeginProcessLogMessages(events, callback, asyncState);
		}

		// Token: 0x06000738 RID: 1848 RVA: 0x00013FBF File Offset: 0x000121BF
		private object[] OnEndProcessLogMessages(IAsyncResult result)
		{
			((ILogReceiverClient)this).EndProcessLogMessages(result);
			return null;
		}

		// Token: 0x06000739 RID: 1849 RVA: 0x00013FCC File Offset: 0x000121CC
		private void OnProcessLogMessagesCompleted(object state)
		{
			if (this.ProcessLogMessagesCompleted != null)
			{
				ClientBase<ILogReceiverClient>.InvokeAsyncCompletedEventArgs invokeAsyncCompletedEventArgs = (ClientBase<ILogReceiverClient>.InvokeAsyncCompletedEventArgs)state;
				this.ProcessLogMessagesCompleted(this, new AsyncCompletedEventArgs(invokeAsyncCompletedEventArgs.Error, invokeAsyncCompletedEventArgs.Cancelled, invokeAsyncCompletedEventArgs.UserState));
			}
		}

		// Token: 0x0600073A RID: 1850 RVA: 0x0001400B File Offset: 0x0001220B
		private IAsyncResult OnBeginOpen(object[] inValues, AsyncCallback callback, object asyncState)
		{
			return ((ICommunicationObject)this).BeginOpen(callback, asyncState);
		}

		// Token: 0x0600073B RID: 1851 RVA: 0x00014015 File Offset: 0x00012215
		private object[] OnEndOpen(IAsyncResult result)
		{
			((ICommunicationObject)this).EndOpen(result);
			return null;
		}

		// Token: 0x0600073C RID: 1852 RVA: 0x00014020 File Offset: 0x00012220
		private void OnOpenCompleted(object state)
		{
			if (this.OpenCompleted != null)
			{
				ClientBase<ILogReceiverClient>.InvokeAsyncCompletedEventArgs invokeAsyncCompletedEventArgs = (ClientBase<ILogReceiverClient>.InvokeAsyncCompletedEventArgs)state;
				this.OpenCompleted(this, new AsyncCompletedEventArgs(invokeAsyncCompletedEventArgs.Error, invokeAsyncCompletedEventArgs.Cancelled, invokeAsyncCompletedEventArgs.UserState));
			}
		}

		// Token: 0x0600073D RID: 1853 RVA: 0x0001405F File Offset: 0x0001225F
		private IAsyncResult OnBeginClose(object[] inValues, AsyncCallback callback, object asyncState)
		{
			return ((ICommunicationObject)this).BeginClose(callback, asyncState);
		}

		// Token: 0x0600073E RID: 1854 RVA: 0x00014069 File Offset: 0x00012269
		private object[] OnEndClose(IAsyncResult result)
		{
			((ICommunicationObject)this).EndClose(result);
			return null;
		}

		// Token: 0x0600073F RID: 1855 RVA: 0x00014074 File Offset: 0x00012274
		private void OnCloseCompleted(object state)
		{
			if (this.CloseCompleted != null)
			{
				ClientBase<ILogReceiverClient>.InvokeAsyncCompletedEventArgs invokeAsyncCompletedEventArgs = (ClientBase<ILogReceiverClient>.InvokeAsyncCompletedEventArgs)state;
				this.CloseCompleted(this, new AsyncCompletedEventArgs(invokeAsyncCompletedEventArgs.Error, invokeAsyncCompletedEventArgs.Cancelled, invokeAsyncCompletedEventArgs.UserState));
			}
		}
	}
}
