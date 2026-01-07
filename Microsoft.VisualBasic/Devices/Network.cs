using System;
using System.Collections;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.NetworkInformation;
using System.Security;
using System.Security.Permissions;
using System.Threading;
using Microsoft.VisualBasic.CompilerServices;
using Microsoft.VisualBasic.FileIO;
using Microsoft.VisualBasic.MyServices.Internal;

namespace Microsoft.VisualBasic.Devices
{
	/// <summary>
	///               Provides a property, event, and methods for interacting with the network to which the computer is connected.
	///           </summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x0200002C RID: 44
	[HostProtection(SecurityAction.LinkDemand, Resources = HostProtectionResource.ExternalProcessMgmt)]
	public class Network
	{
		/// <summary>
		///               Occurs when the network availability changes.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x14000006 RID: 6
		// (add) Token: 0x06000160 RID: 352 RVA: 0x000074E0 File Offset: 0x000064E0
		// (remove) Token: 0x06000161 RID: 353 RVA: 0x000075D4 File Offset: 0x000065D4
		public event NetworkAvailableEventHandler NetworkAvailabilityChanged
		{
			add
			{
				try
				{
					this.m_Connected = this.IsAvailable;
				}
				catch (SecurityException ex)
				{
					return;
				}
				catch (PlatformNotSupportedException ex2)
				{
					return;
				}
				object syncObject = this.m_SyncObject;
				ObjectFlowControl.CheckForSyncLockOnValueType(syncObject);
				lock (syncObject)
				{
					if (this.m_NetworkAvailabilityEventHandlers == null)
					{
						this.m_NetworkAvailabilityEventHandlers = new ArrayList();
					}
					this.m_NetworkAvailabilityEventHandlers.Add(value);
					if (this.m_NetworkAvailabilityEventHandlers.Count == 1)
					{
						this.m_NetworkAvailabilityChangedCallback = new SendOrPostCallback(this.NetworkAvailabilityChangedHandler);
						if (AsyncOperationManager.SynchronizationContext != null)
						{
							this.m_SynchronizationContext = AsyncOperationManager.SynchronizationContext;
							try
							{
								NetworkChange.NetworkAddressChanged += this.OS_NetworkAvailabilityChangedListener;
							}
							catch (PlatformNotSupportedException ex3)
							{
							}
							catch (NetworkInformationException ex4)
							{
							}
						}
					}
				}
			}
			remove
			{
				if (this.m_NetworkAvailabilityEventHandlers != null && this.m_NetworkAvailabilityEventHandlers.Count > 0)
				{
					this.m_NetworkAvailabilityEventHandlers.Remove(value);
					if (this.m_NetworkAvailabilityEventHandlers.Count == 0)
					{
						NetworkChange.NetworkAddressChanged -= this.OS_NetworkAvailabilityChangedListener;
						this.DisconnectListener();
					}
				}
			}
		}

		/// <summary>
		///               Initializes a new instance of the <see cref="T:Microsoft.VisualBasic.Devices.Network" /> class. 
		///           </summary>
		// Token: 0x06000163 RID: 355 RVA: 0x00007694 File Offset: 0x00006694
		public Network()
		{
			this.m_SyncObject = new object();
		}

		/// <summary>
		///               Indicates whether a computer is connected to a network.
		///           </summary>
		/// <returns>Boolean.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" PathDiscovery="*AllFiles*" />
		///   <IPermission class="System.Security.Permissions.RegistryPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		///   <IPermission class="System.Net.NetworkInformation.NetworkInformationPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Access="Read" />
		/// </PermissionSet>
		// Token: 0x17000067 RID: 103
		// (get) Token: 0x06000164 RID: 356 RVA: 0x000076A8 File Offset: 0x000066A8
		public bool IsAvailable
		{
			get
			{
				return NetworkInterface.GetIsNetworkAvailable();
			}
		}

		/// <summary>
		///               Pings the specified server.
		///           </summary>
		/// <returns>Boolean indicating whether or not the operation was successful.
		///           </returns>
		/// <param name="hostNameOrAddress">String. The URL, computer name, or IP number of the server to ping. Required. 
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.RegistryPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		///   <IPermission class="System.Net.NetworkInformation.NetworkInformationPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Access="Read" />
		///   <IPermission class="System.Net.SocketPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x06000165 RID: 357 RVA: 0x000076BC File Offset: 0x000066BC
		public bool Ping(string hostNameOrAddress)
		{
			return this.Ping(hostNameOrAddress, 1000);
		}

		/// <summary>
		///               Pings the specified server.
		///           </summary>
		/// <returns>Boolean indicating whether or not the operation was successful.
		///           </returns>
		/// <param name="address">
		///   <see cref="T:System.Uri" />. The URI of the server to ping. Required.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.RegistryPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		///   <IPermission class="System.Net.NetworkInformation.NetworkInformationPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Access="Read" />
		///   <IPermission class="System.Net.SocketPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x06000166 RID: 358 RVA: 0x000076D8 File Offset: 0x000066D8
		public bool Ping(Uri address)
		{
			if (address == null)
			{
				throw ExceptionUtils.GetArgumentNullException("address");
			}
			return this.Ping(address.Host, 1000);
		}

		/// <summary>
		///               Pings the specified server.
		///           </summary>
		/// <returns>Boolean indicating whether or not the operation was successful.
		///           </returns>
		/// <param name="hostNameOrAddress">String. The URL, computer name, or IP number of the server to ping. Required. 
		///           </param>
		/// <param name="timeout">
		///   <see cref="T:System.Int32" />. Time threshold in milliseconds for contacting the destination. Default is 500. Required. 
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.RegistryPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		///   <IPermission class="System.Net.NetworkInformation.NetworkInformationPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Access="Read" />
		///   <IPermission class="System.Net.SocketPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x06000167 RID: 359 RVA: 0x00007704 File Offset: 0x00006704
		public bool Ping(string hostNameOrAddress, int timeout)
		{
			if (!this.IsAvailable)
			{
				throw ExceptionUtils.GetInvalidOperationException("Network_NetworkNotAvailable", new string[0]);
			}
			Ping ping = new Ping();
			PingReply pingReply = ping.Send(hostNameOrAddress, timeout, this.PingBuffer);
			return pingReply.Status == IPStatus.Success;
		}

		/// <summary>
		///               Pings the specified server.
		///           </summary>
		/// <returns>Boolean indicating whether or not the operation was successful.
		///           </returns>
		/// <param name="address">
		///   <see cref="T:System.Uri" />. The URI of the server to ping. Required.
		///           </param>
		/// <param name="timeout">
		///   <see cref="T:System.Int32" />. Time threshold in milliseconds for contacting the destination. Default is 500. Required. 
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.RegistryPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		///   <IPermission class="System.Net.NetworkInformation.NetworkInformationPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Access="Read" />
		///   <IPermission class="System.Net.SocketPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x06000168 RID: 360 RVA: 0x0000774C File Offset: 0x0000674C
		public bool Ping(Uri address, int timeout)
		{
			if (address == null)
			{
				throw ExceptionUtils.GetArgumentNullException("address");
			}
			return this.Ping(address.Host, timeout);
		}

		/// <summary>
		///               Downloads the specified remote file and saves it in the specified location.
		///           </summary>
		/// <param name="address">String or <see cref="T:System.Uri" />. Path of the file to download, including file name and host address. Required. 
		///           </param>
		/// <param name="destinationFileName">String. File name and path of the downloaded file. Required. 
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		/// </PermissionSet>
		// Token: 0x06000169 RID: 361 RVA: 0x00007774 File Offset: 0x00006774
		public void DownloadFile(string address, string destinationFileName)
		{
			this.DownloadFile(address, destinationFileName, "", "", false, 100000, false);
		}

		/// <summary>
		///               Downloads the specified remote file and saves it in the specified location.
		///           </summary>
		/// <param name="address">String or <see cref="T:System.Uri" />. Path of the file to download, including file name and host address. Required. 
		///           </param>
		/// <param name="destinationFileName">String. File name and path of the downloaded file. Required. 
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		/// </PermissionSet>
		// Token: 0x0600016A RID: 362 RVA: 0x00007790 File Offset: 0x00006790
		public void DownloadFile(Uri address, string destinationFileName)
		{
			this.DownloadFile(address, destinationFileName, "", "", false, 100000, false);
		}

		/// <summary>
		///               Downloads the specified remote file and saves it in the specified location.
		///           </summary>
		/// <param name="address">String or <see cref="T:System.Uri" />. Path of the file to download, including file name and host address. Required. 
		///           </param>
		/// <param name="destinationFileName">String. File name and path of the downloaded file. Required. 
		///           </param>
		/// <param name="userName">String. User name to authenticate. Default is an empty string, "". 
		///           </param>
		/// <param name="password">String.Password to authenticate. Default is an empty string, "". 
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		/// </PermissionSet>
		// Token: 0x0600016B RID: 363 RVA: 0x000077AC File Offset: 0x000067AC
		public void DownloadFile(string address, string destinationFileName, string userName, string password)
		{
			this.DownloadFile(address, destinationFileName, userName, password, false, 100000, false);
		}

		/// <summary>
		///               Downloads the specified remote file and saves it in the specified location.
		///           </summary>
		/// <param name="address">String or <see cref="T:System.Uri" />. Path of the file to download, including file name and host address. Required. 
		///           </param>
		/// <param name="destinationFileName">String. File name and path of the downloaded file. Required. 
		///           </param>
		/// <param name="userName">String. User name to authenticate. Default is an empty string, "". 
		///           </param>
		/// <param name="password">String.Password to authenticate. Default is an empty string, "". 
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		/// </PermissionSet>
		// Token: 0x0600016C RID: 364 RVA: 0x000077C0 File Offset: 0x000067C0
		public void DownloadFile(Uri address, string destinationFileName, string userName, string password)
		{
			this.DownloadFile(address, destinationFileName, userName, password, false, 100000, false);
		}

		/// <summary>
		///               Downloads the specified remote file and saves it in the specified location.
		///           </summary>
		/// <param name="address">String or <see cref="T:System.Uri" />. Path of the file to download, including file name and host address. Required. 
		///           </param>
		/// <param name="destinationFileName">String. File name and path of the downloaded file. Required. 
		///           </param>
		/// <param name="userName">String. User name to authenticate. Default is an empty string, "". 
		///           </param>
		/// <param name="password">String.Password to authenticate. Default is an empty string, "". 
		///           </param>
		/// <param name="showUI">Boolean. Specifies whether to display the progress of the operation. Default is False. 
		///           </param>
		/// <param name="connectionTimeout">
		///   <see cref="T:System.Int32" />. Timeout interval, in milliseconds. Default is 100 seconds. 
		///           </param>
		/// <param name="overwrite">Boolean. Specifies whether to overwrite existing files. Default is False. 
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		/// </PermissionSet>
		// Token: 0x0600016D RID: 365 RVA: 0x000077D4 File Offset: 0x000067D4
		public void DownloadFile(string address, string destinationFileName, string userName, string password, bool showUI, int connectionTimeout, bool overwrite)
		{
			this.DownloadFile(address, destinationFileName, userName, password, showUI, connectionTimeout, overwrite, UICancelOption.ThrowException);
		}

		/// <summary>
		///               Downloads the specified remote file and saves it in the specified location.
		///           </summary>
		/// <param name="address">String or <see cref="T:System.Uri" />. Path of the file to download, including file name and host address. Required. 
		///           </param>
		/// <param name="destinationFileName">String. File name and path of the downloaded file. Required. 
		///           </param>
		/// <param name="userName">String. User name to authenticate. Default is an empty string, "". 
		///           </param>
		/// <param name="password">String.Password to authenticate. Default is an empty string, "". 
		///           </param>
		/// <param name="showUI">Boolean. Specifies whether to display the progress of the operation. Default is False. 
		///           </param>
		/// <param name="connectionTimeout">
		///   <see cref="T:System.Int32" />. Timeout interval, in milliseconds. Default is 100 seconds. 
		///           </param>
		/// <param name="overwrite">Boolean. Specifies whether to overwrite existing files. Default is False. 
		///           </param>
		/// <param name="onUserCancel">
		///   <see cref="T:Microsoft.VisualBasic.FileIO.UICancelOption" />. Specifies behavior when the user clicks Cancel or No on the dialog box shown as a result of <paramref name="ShowUI" /> set to True. Default is <see cref="F:Microsoft.VisualBasic.FileIO.UICancelOption.ThrowException" />. 
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		/// </PermissionSet>
		// Token: 0x0600016E RID: 366 RVA: 0x000077F4 File Offset: 0x000067F4
		public void DownloadFile(string address, string destinationFileName, string userName, string password, bool showUI, int connectionTimeout, bool overwrite, UICancelOption onUserCancel)
		{
			if (string.IsNullOrEmpty(address) || Operators.CompareString(address.Trim(), "", false) == 0)
			{
				throw ExceptionUtils.GetArgumentNullException("address");
			}
			Uri uri = this.GetUri(address.Trim());
			ICredentials networkCredentials = this.GetNetworkCredentials(userName, password);
			this.DownloadFile(uri, destinationFileName, networkCredentials, showUI, connectionTimeout, overwrite, onUserCancel);
		}

		/// <summary>
		///               Downloads the specified remote file and saves it in the specified location.
		///           </summary>
		/// <param name="address">String or <see cref="T:System.Uri" />. Path of the file to download, including file name and host address. Required. 
		///           </param>
		/// <param name="destinationFileName">String. File name and path of the downloaded file. Required. 
		///           </param>
		/// <param name="userName">String. User name to authenticate. Default is an empty string, "". 
		///           </param>
		/// <param name="password">String.Password to authenticate. Default is an empty string, "". 
		///           </param>
		/// <param name="showUI">Boolean. Specifies whether to display the progress of the operation. Default is False. 
		///           </param>
		/// <param name="connectionTimeout">
		///   <see cref="T:System.Int32" />. Timeout interval, in milliseconds. Default is 100 seconds. 
		///           </param>
		/// <param name="overwrite">Boolean. Specifies whether to overwrite existing files. Default is False. 
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		/// </PermissionSet>
		// Token: 0x0600016F RID: 367 RVA: 0x00007850 File Offset: 0x00006850
		public void DownloadFile(Uri address, string destinationFileName, string userName, string password, bool showUI, int connectionTimeout, bool overwrite)
		{
			this.DownloadFile(address, destinationFileName, userName, password, showUI, connectionTimeout, overwrite, UICancelOption.ThrowException);
		}

		/// <summary>
		///               Downloads the specified remote file and saves it in the specified location.
		///           </summary>
		/// <param name="address">String or <see cref="T:System.Uri" />. Path of the file to download, including file name and host address. Required. 
		///           </param>
		/// <param name="destinationFileName">String. File name and path of the downloaded file. Required. 
		///           </param>
		/// <param name="userName">String. User name to authenticate. Default is an empty string, "". 
		///           </param>
		/// <param name="password">String.Password to authenticate. Default is an empty string, "". 
		///           </param>
		/// <param name="showUI">Boolean. Specifies whether to display the progress of the operation. Default is False. 
		///           </param>
		/// <param name="connectionTimeout">
		///   <see cref="T:System.Int32" />. Timeout interval, in milliseconds. Default is 100 seconds. 
		///           </param>
		/// <param name="overwrite">Boolean. Specifies whether to overwrite existing files. Default is False. 
		///           </param>
		/// <param name="onUserCancel">
		///   <see cref="T:Microsoft.VisualBasic.FileIO.UICancelOption" />. Specifies behavior when the user clicks Cancel or No on the dialog box shown as a result of <paramref name="ShowUI" /> set to True. Default is <see cref="F:Microsoft.VisualBasic.FileIO.UICancelOption.ThrowException" />. 
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		/// </PermissionSet>
		// Token: 0x06000170 RID: 368 RVA: 0x00007870 File Offset: 0x00006870
		public void DownloadFile(Uri address, string destinationFileName, string userName, string password, bool showUI, int connectionTimeout, bool overwrite, UICancelOption onUserCancel)
		{
			ICredentials networkCredentials = this.GetNetworkCredentials(userName, password);
			this.DownloadFile(address, destinationFileName, networkCredentials, showUI, connectionTimeout, overwrite, onUserCancel);
		}

		/// <summary>
		///               Downloads the specified remote file and saves it in the specified location.
		///           </summary>
		/// <param name="address">String or <see cref="T:System.Uri" />. Path of the file to download, including file name and host address. Required. 
		///           </param>
		/// <param name="destinationFileName">String. File name and path of the downloaded file. Required. 
		///           </param>
		/// <param name="networkCredentials">
		///   <see cref="T:System.Net.ICredentials" />. Credentials to be supplied. 
		///           </param>
		/// <param name="showUI">Boolean. Specifies whether to display the progress of the operation. Default is False. 
		///           </param>
		/// <param name="connectionTimeout">
		///   <see cref="T:System.Int32" />. Timeout interval, in milliseconds. Default is 100 seconds. 
		///           </param>
		/// <param name="overwrite">Boolean. Specifies whether to overwrite existing files. Default is False. 
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		/// </PermissionSet>
		// Token: 0x06000171 RID: 369 RVA: 0x00007898 File Offset: 0x00006898
		public void DownloadFile(Uri address, string destinationFileName, ICredentials networkCredentials, bool showUI, int connectionTimeout, bool overwrite)
		{
			this.DownloadFile(address, destinationFileName, networkCredentials, showUI, connectionTimeout, overwrite, UICancelOption.ThrowException);
		}

		/// <summary>
		///               Downloads the specified remote file and saves it in the specified location.
		///           </summary>
		/// <param name="address">String or <see cref="T:System.Uri" />. Path of the file to download, including file name and host address. Required. 
		///           </param>
		/// <param name="destinationFileName">String. File name and path of the downloaded file. Required. 
		///           </param>
		/// <param name="networkCredentials">
		///   <see cref="T:System.Net.ICredentials" />. Credentials to be supplied. 
		///           </param>
		/// <param name="showUI">Boolean. Specifies whether to display the progress of the operation. Default is False. 
		///           </param>
		/// <param name="connectionTimeout">
		///   <see cref="T:System.Int32" />. Timeout interval, in milliseconds. Default is 100 seconds. 
		///           </param>
		/// <param name="overwrite">Boolean. Specifies whether to overwrite existing files. Default is False. 
		///           </param>
		/// <param name="onUserCancel">
		///   <see cref="T:Microsoft.VisualBasic.FileIO.UICancelOption" />. Specifies behavior when the user clicks Cancel or No on the dialog box shown as a result of <paramref name="ShowUI" /> set to True. Default is <see cref="F:Microsoft.VisualBasic.FileIO.UICancelOption.ThrowException" />. 
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		/// </PermissionSet>
		// Token: 0x06000172 RID: 370 RVA: 0x000078AC File Offset: 0x000068AC
		public void DownloadFile(Uri address, string destinationFileName, ICredentials networkCredentials, bool showUI, int connectionTimeout, bool overwrite, UICancelOption onUserCancel)
		{
			if (connectionTimeout <= 0)
			{
				throw ExceptionUtils.GetArgumentExceptionWithArgName("connectionTimeOut", "Network_BadConnectionTimeout", new string[0]);
			}
			if (address == null)
			{
				throw ExceptionUtils.GetArgumentNullException("address");
			}
			using (WebClientExtended webClientExtended = new WebClientExtended())
			{
				webClientExtended.Timeout = connectionTimeout;
				webClientExtended.UseNonPassiveFtp = showUI;
				string text = FileSystem.NormalizeFilePath(destinationFileName, "destinationFileName");
				if (Directory.Exists(text))
				{
					throw ExceptionUtils.GetInvalidOperationException("Network_DownloadNeedsFilename", new string[0]);
				}
				if (File.Exists(text) & !overwrite)
				{
					throw new IOException(Utils.GetResourceString("IO_FileExists_Path", new string[]
					{
						destinationFileName
					}));
				}
				if (networkCredentials != null)
				{
					webClientExtended.Credentials = networkCredentials;
				}
				ProgressDialog progressDialog = null;
				if (showUI && Environment.UserInteractive)
				{
					UIPermission uipermission = new UIPermission(UIPermissionWindow.SafeSubWindows);
					uipermission.Demand();
					progressDialog = new ProgressDialog();
					progressDialog.Text = Utils.GetResourceString("ProgressDialogDownloadingTitle", new string[]
					{
						address.AbsolutePath
					});
					progressDialog.LabelText = Utils.GetResourceString("ProgressDialogDownloadingLabel", new string[]
					{
						address.AbsolutePath,
						text
					});
				}
				string directoryName = Path.GetDirectoryName(text);
				if (Operators.CompareString(directoryName, "", false) == 0)
				{
					throw ExceptionUtils.GetInvalidOperationException("Network_DownloadNeedsFilename", new string[0]);
				}
				if (!Directory.Exists(directoryName))
				{
					Directory.CreateDirectory(directoryName);
				}
				WebClientCopy webClientCopy = new WebClientCopy(webClientExtended, progressDialog);
				webClientCopy.DownloadFile(address, text);
				if (showUI && Environment.UserInteractive && (onUserCancel == UICancelOption.ThrowException & progressDialog.UserCanceledTheDialog))
				{
					throw new OperationCanceledException();
				}
			}
		}

		/// <summary>
		///               Sends the specified file to the specified host address.
		///           </summary>
		/// <param name="sourceFileName">String. Path and name of file to upload. Required. 
		///           </param>
		/// <param name="address">String or <see cref="T:System.Uri" />. URL, IP address, or URI of destination server. Required. 
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		/// </PermissionSet>
		// Token: 0x06000173 RID: 371 RVA: 0x00007A54 File Offset: 0x00006A54
		public void UploadFile(string sourceFileName, string address)
		{
			this.UploadFile(sourceFileName, address, "", "", false, 100000);
		}

		/// <summary>
		///               Sends the specified file to the specified host address.
		///           </summary>
		/// <param name="sourceFileName">String. Path and name of file to upload. Required. 
		///           </param>
		/// <param name="address">String or <see cref="T:System.Uri" />. URL, IP address, or URI of destination server. Required. 
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		/// </PermissionSet>
		// Token: 0x06000174 RID: 372 RVA: 0x00007A70 File Offset: 0x00006A70
		public void UploadFile(string sourceFileName, Uri address)
		{
			this.UploadFile(sourceFileName, address, "", "", false, 100000);
		}

		/// <summary>
		///               Sends the specified file to the specified host address.
		///           </summary>
		/// <param name="sourceFileName">String. Path and name of file to upload. Required. 
		///           </param>
		/// <param name="address">String or <see cref="T:System.Uri" />. URL, IP address, or URI of destination server. Required. 
		///           </param>
		/// <param name="userName">String. User name to authenticate. Default is an empty string: "".
		///           </param>
		/// <param name="password">String. Password to authenticate. Default is an empty string: "".
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		/// </PermissionSet>
		// Token: 0x06000175 RID: 373 RVA: 0x00007A8C File Offset: 0x00006A8C
		public void UploadFile(string sourceFileName, string address, string userName, string password)
		{
			this.UploadFile(sourceFileName, address, userName, password, false, 100000);
		}

		/// <summary>
		///               Sends the specified file to the specified host address.
		///           </summary>
		/// <param name="sourceFileName">String. Path and name of file to upload. Required. 
		///           </param>
		/// <param name="address">String or <see cref="T:System.Uri" />. URL, IP address, or URI of destination server. Required. 
		///           </param>
		/// <param name="userName">String. User name to authenticate. Default is an empty string: "".
		///           </param>
		/// <param name="password">String. Password to authenticate. Default is an empty string: "".
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		/// </PermissionSet>
		// Token: 0x06000176 RID: 374 RVA: 0x00007AA0 File Offset: 0x00006AA0
		public void UploadFile(string sourceFileName, Uri address, string userName, string password)
		{
			this.UploadFile(sourceFileName, address, userName, password, false, 100000);
		}

		/// <summary>
		///               Sends the specified file to the specified host address.
		///           </summary>
		/// <param name="sourceFileName">String. Path and name of file to upload. Required. 
		///           </param>
		/// <param name="address">String or <see cref="T:System.Uri" />. URL, IP address, or URI of destination server. Required. 
		///           </param>
		/// <param name="userName">String. User name to authenticate. Default is an empty string: "".
		///           </param>
		/// <param name="password">String. Password to authenticate. Default is an empty string: "".
		///           </param>
		/// <param name="showUI">Boolean. Whether to display progress of the operation. Default is False. 
		///           </param>
		/// <param name="connectionTimeout">
		///   <see cref="T:System.Int32" />. Timeout interval in milliseconds. Default is 100 seconds. 
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		/// </PermissionSet>
		// Token: 0x06000177 RID: 375 RVA: 0x00007AB4 File Offset: 0x00006AB4
		public void UploadFile(string sourceFileName, string address, string userName, string password, bool showUI, int connectionTimeout)
		{
			this.UploadFile(sourceFileName, address, userName, password, showUI, connectionTimeout, UICancelOption.ThrowException);
		}

		/// <summary>
		///               Sends the specified file to the specified host address.
		///           </summary>
		/// <param name="sourceFileName">String. Path and name of file to upload. Required. 
		///           </param>
		/// <param name="address">String or <see cref="T:System.Uri" />. URL, IP address, or URI of destination server. Required. 
		///           </param>
		/// <param name="userName">String. User name to authenticate. Default is an empty string: "".
		///           </param>
		/// <param name="password">String. Password to authenticate. Default is an empty string: "".
		///           </param>
		/// <param name="showUI">Boolean. Whether to display progress of the operation. Default is False. 
		///           </param>
		/// <param name="connectionTimeout">
		///   <see cref="T:System.Int32" />. Timeout interval in milliseconds. Default is 100 seconds. 
		///           </param>
		/// <param name="onUserCancel">
		///   <see cref="T:Microsoft.VisualBasic.FileIO.UICancelOption" />. Action to be taken when the user clicks Cancel. Default is <see cref="F:Microsoft.VisualBasic.FileIO.UICancelOption.ThrowException" />.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		/// </PermissionSet>
		// Token: 0x06000178 RID: 376 RVA: 0x00007AC8 File Offset: 0x00006AC8
		public void UploadFile(string sourceFileName, string address, string userName, string password, bool showUI, int connectionTimeout, UICancelOption onUserCancel)
		{
			if (string.IsNullOrEmpty(address) || Operators.CompareString(address.Trim(), "", false) == 0)
			{
				throw ExceptionUtils.GetArgumentNullException("address");
			}
			Uri uri = this.GetUri(address.Trim());
			if (Operators.CompareString(Path.GetFileName(uri.AbsolutePath), "", false) == 0)
			{
				throw ExceptionUtils.GetInvalidOperationException("Network_UploadAddressNeedsFilename", new string[0]);
			}
			this.UploadFile(sourceFileName, uri, userName, password, showUI, connectionTimeout, onUserCancel);
		}

		/// <summary>
		///               Sends the specified file to the specified host address.
		///           </summary>
		/// <param name="sourceFileName">String. Path and name of file to upload. Required. 
		///           </param>
		/// <param name="address">String or <see cref="T:System.Uri" />. URL, IP address, or URI of destination server. Required. 
		///           </param>
		/// <param name="userName">String. User name to authenticate. Default is an empty string: "".
		///           </param>
		/// <param name="password">String. Password to authenticate. Default is an empty string: "".
		///           </param>
		/// <param name="showUI">Boolean. Whether to display progress of the operation. Default is False. 
		///           </param>
		/// <param name="connectionTimeout">
		///   <see cref="T:System.Int32" />. Timeout interval in milliseconds. Default is 100 seconds. 
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		/// </PermissionSet>
		// Token: 0x06000179 RID: 377 RVA: 0x00007B44 File Offset: 0x00006B44
		public void UploadFile(string sourceFileName, Uri address, string userName, string password, bool showUI, int connectionTimeout)
		{
			this.UploadFile(sourceFileName, address, userName, password, showUI, connectionTimeout, UICancelOption.ThrowException);
		}

		/// <summary>
		///               Sends the specified file to the specified host address.
		///           </summary>
		/// <param name="sourceFileName">String. Path and name of file to upload. Required. 
		///           </param>
		/// <param name="address">String or <see cref="T:System.Uri" />. URL, IP address, or URI of destination server. Required. 
		///           </param>
		/// <param name="userName">String. User name to authenticate. Default is an empty string: "".
		///           </param>
		/// <param name="password">String. Password to authenticate. Default is an empty string: "".
		///           </param>
		/// <param name="showUI">Boolean. Whether to display progress of the operation. Default is False. 
		///           </param>
		/// <param name="connectionTimeout">
		///   <see cref="T:System.Int32" />. Timeout interval in milliseconds. Default is 100 seconds. 
		///           </param>
		/// <param name="onUserCancel">
		///   <see cref="T:Microsoft.VisualBasic.FileIO.UICancelOption" />. Action to be taken when the user clicks Cancel. Default is <see cref="F:Microsoft.VisualBasic.FileIO.UICancelOption.ThrowException" />.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		/// </PermissionSet>
		// Token: 0x0600017A RID: 378 RVA: 0x00007B58 File Offset: 0x00006B58
		public void UploadFile(string sourceFileName, Uri address, string userName, string password, bool showUI, int connectionTimeout, UICancelOption onUserCancel)
		{
			ICredentials networkCredentials = this.GetNetworkCredentials(userName, password);
			this.UploadFile(sourceFileName, address, networkCredentials, showUI, connectionTimeout, onUserCancel);
		}

		/// <summary>
		///               Sends the specified file to the specified host address.
		///           </summary>
		/// <param name="sourceFileName">String. Path and name of file to upload. Required. 
		///           </param>
		/// <param name="address">String or <see cref="T:System.Uri" />. URL, IP address, or URI of destination server. Required. 
		///           </param>
		/// <param name="networkCredentials">
		///   <see cref="T:System.Net.ICredentials" />. Credentials for authentication. 
		///           </param>
		/// <param name="showUI">Boolean. Whether to display progress of the operation. Default is False. 
		///           </param>
		/// <param name="connectionTimeout">
		///   <see cref="T:System.Int32" />. Timeout interval in milliseconds. Default is 100 seconds. 
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		/// </PermissionSet>
		// Token: 0x0600017B RID: 379 RVA: 0x00007B80 File Offset: 0x00006B80
		public void UploadFile(string sourceFileName, Uri address, ICredentials networkCredentials, bool showUI, int connectionTimeout)
		{
			this.UploadFile(sourceFileName, address, networkCredentials, showUI, connectionTimeout, UICancelOption.ThrowException);
		}

		/// <summary>
		///               Sends the specified file to the specified host address.
		///           </summary>
		/// <param name="sourceFileName">String. Path and name of file to upload. Required. 
		///           </param>
		/// <param name="address">String or <see cref="T:System.Uri" />. URL, IP address, or URI of destination server. Required. 
		///           </param>
		/// <param name="networkCredentials">
		///   <see cref="T:System.Net.ICredentials" />. Credentials for authentication. 
		///           </param>
		/// <param name="showUI">Boolean. Whether to display progress of the operation. Default is False. 
		///           </param>
		/// <param name="connectionTimeout">
		///   <see cref="T:System.Int32" />. Timeout interval in milliseconds. Default is 100 seconds. 
		///           </param>
		/// <param name="onUserCancel">
		///   <see cref="T:Microsoft.VisualBasic.FileIO.UICancelOption" />. Action to be taken when the user clicks Cancel. Default is <see cref="F:Microsoft.VisualBasic.FileIO.UICancelOption.ThrowException" />.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		/// </PermissionSet>
		// Token: 0x0600017C RID: 380 RVA: 0x00007B90 File Offset: 0x00006B90
		public void UploadFile(string sourceFileName, Uri address, ICredentials networkCredentials, bool showUI, int connectionTimeout, UICancelOption onUserCancel)
		{
			sourceFileName = FileSystem.NormalizeFilePath(sourceFileName, "sourceFileName");
			if (!File.Exists(sourceFileName))
			{
				throw new FileNotFoundException(Utils.GetResourceString("IO_FileNotFound_Path", new string[]
				{
					sourceFileName
				}));
			}
			if (connectionTimeout <= 0)
			{
				throw ExceptionUtils.GetArgumentExceptionWithArgName("connectionTimeout", "Network_BadConnectionTimeout", new string[0]);
			}
			if (address == null)
			{
				throw ExceptionUtils.GetArgumentNullException("address");
			}
			using (WebClientExtended webClientExtended = new WebClientExtended())
			{
				webClientExtended.Timeout = connectionTimeout;
				if (networkCredentials != null)
				{
					webClientExtended.Credentials = networkCredentials;
				}
				ProgressDialog progressDialog = null;
				if (showUI && Environment.UserInteractive)
				{
					progressDialog = new ProgressDialog();
					progressDialog.Text = Utils.GetResourceString("ProgressDialogUploadingTitle", new string[]
					{
						sourceFileName
					});
					progressDialog.LabelText = Utils.GetResourceString("ProgressDialogUploadingLabel", new string[]
					{
						sourceFileName,
						address.AbsolutePath
					});
				}
				WebClientCopy webClientCopy = new WebClientCopy(webClientExtended, progressDialog);
				webClientCopy.UploadFile(sourceFileName, address);
				if (showUI && Environment.UserInteractive && (onUserCancel == UICancelOption.ThrowException & progressDialog.UserCanceledTheDialog))
				{
					throw new OperationCanceledException();
				}
			}
		}

		// Token: 0x0600017D RID: 381 RVA: 0x00007CB0 File Offset: 0x00006CB0
		internal void DisconnectListener()
		{
			NetworkChange.NetworkAddressChanged -= this.OS_NetworkAvailabilityChangedListener;
		}

		// Token: 0x0600017E RID: 382 RVA: 0x00007CC4 File Offset: 0x00006CC4
		private void OS_NetworkAvailabilityChangedListener(object sender, EventArgs e)
		{
			object syncObject = this.m_SyncObject;
			ObjectFlowControl.CheckForSyncLockOnValueType(syncObject);
			lock (syncObject)
			{
				this.m_SynchronizationContext.Post(this.m_NetworkAvailabilityChangedCallback, null);
			}
		}

		// Token: 0x0600017F RID: 383 RVA: 0x00007D10 File Offset: 0x00006D10
		private void NetworkAvailabilityChangedHandler(object state)
		{
			bool isAvailable = this.IsAvailable;
			if (this.m_Connected != isAvailable)
			{
				this.m_Connected = isAvailable;
				this.raise_NetworkAvailabilityChanged(this, new NetworkAvailableEventArgs(isAvailable));
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x06000180 RID: 384 RVA: 0x00007D44 File Offset: 0x00006D44
		private byte[] PingBuffer
		{
			get
			{
				checked
				{
					if (this.m_PingBuffer == null)
					{
						this.m_PingBuffer = new byte[32];
						int num = 0;
						do
						{
							this.m_PingBuffer[num] = Convert.ToByte(97 + num % 23, CultureInfo.InvariantCulture);
							num++;
						}
						while (num <= 31);
					}
					return this.m_PingBuffer;
				}
			}
		}

		// Token: 0x06000181 RID: 385 RVA: 0x00007D98 File Offset: 0x00006D98
		private Uri GetUri(string address)
		{
			Uri result;
			try
			{
				result = new Uri(address);
			}
			catch (UriFormatException ex)
			{
				throw ExceptionUtils.GetArgumentExceptionWithArgName("address", "Network_InvalidUriString", new string[]
				{
					address
				});
			}
			return result;
		}

		// Token: 0x06000182 RID: 386 RVA: 0x00007DDC File Offset: 0x00006DDC
		private ICredentials GetNetworkCredentials(string userName, string password)
		{
			if (userName == null)
			{
				userName = "";
			}
			if (password == null)
			{
				password = "";
			}
			if (Operators.CompareString(userName, "", false) == 0 & Operators.CompareString(password, "", false) == 0)
			{
				return null;
			}
			return new NetworkCredential(userName, password);
		}

		// Token: 0x04000103 RID: 259
		private byte[] m_PingBuffer;

		// Token: 0x04000104 RID: 260
		private const int BUFFER_SIZE = 32;

		// Token: 0x04000105 RID: 261
		private const int DEFAULT_TIMEOUT = 100000;

		// Token: 0x04000106 RID: 262
		private const int DEFAULT_PING_TIMEOUT = 1000;

		// Token: 0x04000107 RID: 263
		private const string DEFAULT_USERNAME = "";

		// Token: 0x04000108 RID: 264
		private const string DEFAULT_PASSWORD = "";

		// Token: 0x04000109 RID: 265
		private bool m_Connected;

		// Token: 0x0400010A RID: 266
		private object m_SyncObject;

		// Token: 0x0400010B RID: 267
		private ArrayList m_NetworkAvailabilityEventHandlers;

		// Token: 0x0400010C RID: 268
		private SynchronizationContext m_SynchronizationContext;

		// Token: 0x0400010D RID: 269
		private SendOrPostCallback m_NetworkAvailabilityChangedCallback;
	}
}
