using System;
using System.Collections;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Remoting;
using System.Runtime.Remoting.Channels;
using System.Runtime.Remoting.Channels.Tcp;
using System.Runtime.Remoting.Messaging;
using System.Security;
using System.Security.AccessControl;
using System.Security.Permissions;
using System.Security.Principal;
using System.Threading;
using System.Timers;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;
using Microsoft.VisualBasic.Devices;
using Microsoft.Win32.SafeHandles;

namespace Microsoft.VisualBasic.ApplicationServices
{
	/// <summary>
	///               Provides properties, methods, and events related to the current application.
	///           </summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x02000014 RID: 20
	[HostProtection(SecurityAction.LinkDemand, Resources = HostProtectionResource.ExternalProcessMgmt)]
	public class WindowsFormsApplicationBase : ConsoleApplicationBase
	{
		/// <summary>
		///               Occurs when the application starts.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x14000001 RID: 1
		// (add) Token: 0x06000050 RID: 80 RVA: 0x000028F0 File Offset: 0x000018F0
		// (remove) Token: 0x06000051 RID: 81 RVA: 0x0000290C File Offset: 0x0000190C
		public event StartupEventHandler Startup;

		/// <summary>
		///               Occurs when attempting to start a single-instance application and the application is already active.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x14000002 RID: 2
		// (add) Token: 0x06000052 RID: 82 RVA: 0x00002928 File Offset: 0x00001928
		// (remove) Token: 0x06000053 RID: 83 RVA: 0x00002944 File Offset: 0x00001944
		public event StartupNextInstanceEventHandler StartupNextInstance;

		/// <summary>
		///               Occurs when the application shuts down.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x14000003 RID: 3
		// (add) Token: 0x06000054 RID: 84 RVA: 0x00002960 File Offset: 0x00001960
		// (remove) Token: 0x06000055 RID: 85 RVA: 0x0000297C File Offset: 0x0000197C
		public event ShutdownEventHandler Shutdown;

		/// <summary>
		///               Occurs when the network availability changes.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x14000004 RID: 4
		// (add) Token: 0x06000056 RID: 86 RVA: 0x00002998 File Offset: 0x00001998
		// (remove) Token: 0x06000057 RID: 87 RVA: 0x00002A30 File Offset: 0x00001A30
		public event NetworkAvailableEventHandler NetworkAvailabilityChanged
		{
			add
			{
				object networkAvailChangeLock = this.m_NetworkAvailChangeLock;
				ObjectFlowControl.CheckForSyncLockOnValueType(networkAvailChangeLock);
				lock (networkAvailChangeLock)
				{
					if (this.m_NetworkAvailabilityEventHandlers == null)
					{
						this.m_NetworkAvailabilityEventHandlers = new ArrayList();
					}
					this.m_NetworkAvailabilityEventHandlers.Add(value);
					this.m_TurnOnNetworkListener = true;
					if (this.m_NetworkObject == null & this.m_FinishedOnInitilaize)
					{
						this.m_NetworkObject = new Network();
						this.m_NetworkObject.NetworkAvailabilityChanged += this.NetworkAvailableEventAdaptor;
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
						this.m_NetworkObject.NetworkAvailabilityChanged -= this.NetworkAvailableEventAdaptor;
						if (this.m_NetworkObject != null)
						{
							this.m_NetworkObject.DisconnectListener();
							this.m_NetworkObject = null;
						}
					}
				}
			}
		}

		/// <summary>
		///               Occurs when the application encounters an unhandled exception.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x14000005 RID: 5
		// (add) Token: 0x06000059 RID: 89 RVA: 0x00002B2C File Offset: 0x00001B2C
		// (remove) Token: 0x0600005A RID: 90 RVA: 0x00002B7C File Offset: 0x00001B7C
		public event UnhandledExceptionEventHandler UnhandledException
		{
			add
			{
				if (this.m_UnhandledExceptionHandlers == null)
				{
					this.m_UnhandledExceptionHandlers = new ArrayList();
				}
				this.m_UnhandledExceptionHandlers.Add(value);
				if (this.m_UnhandledExceptionHandlers.Count == 1)
				{
					Application.ThreadException += this.OnUnhandledExceptionEventAdaptor;
				}
			}
			remove
			{
				if (this.m_UnhandledExceptionHandlers != null && this.m_UnhandledExceptionHandlers.Count > 0)
				{
					this.m_UnhandledExceptionHandlers.Remove(value);
					if (this.m_UnhandledExceptionHandlers.Count == 0)
					{
						Application.ThreadException -= this.OnUnhandledExceptionEventAdaptor;
					}
				}
			}
		}

		/// <summary>
		///               Initializes a new instance of the <see cref="T:Microsoft.VisualBasic.ApplicationServices.WindowsFormsApplicationBase" /> class.
		///           </summary>
		// Token: 0x0600005C RID: 92 RVA: 0x00002C44 File Offset: 0x00001C44
		public WindowsFormsApplicationBase() : this(AuthenticationMode.Windows)
		{
		}

		/// <summary>
		///               Initializes a new instance of the <see cref="T:Microsoft.VisualBasic.ApplicationServices.WindowsFormsApplicationBase" /> class with the specified authentication mode.
		///           </summary>
		/// <param name="authenticationMode">
		///   <see cref="T:Microsoft.VisualBasic.ApplicationServices.AuthenticationMode" />. Specifies the application's authentication mode.
		///           </param>
		// Token: 0x0600005D RID: 93 RVA: 0x00002C50 File Offset: 0x00001C50
		public WindowsFormsApplicationBase(AuthenticationMode authenticationMode)
		{
			this.m_MinimumSplashExposure = 2000;
			this.m_SplashLock = new object();
			this.m_NetworkAvailChangeLock = new object();
			this.m_Ok2CloseSplashScreen = true;
			this.ValidateAuthenticationModeEnumValue(authenticationMode, "authenticationMode");
			if (authenticationMode == AuthenticationMode.Windows)
			{
				try
				{
					Thread.CurrentPrincipal = new WindowsPrincipal(WindowsIdentity.GetCurrent());
				}
				catch (SecurityException ex)
				{
				}
			}
			this.m_AppContext = new WindowsFormsApplicationBase.WinFormsAppContext(this);
			new UIPermission(UIPermissionWindow.AllWindows).Assert();
			this.m_AppSyncronizationContext = AsyncOperationManager.SynchronizationContext;
			AsyncOperationManager.SynchronizationContext = new WindowsFormsSynchronizationContext();
			PermissionSet.RevertAssert();
		}

		/// <summary>
		///               Sets up and starts the Visual Basic Application model. 
		///           </summary>
		/// <param name="commandLine">
		///               Array of type String. The command line from Sub Main.
		///           </param>
		/// <filterpriority>2</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.RegistryPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence, ControlPrincipal, RemotingConfiguration" />
		///   <IPermission class="System.Net.NetworkInformation.NetworkInformationPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Access="Read" />
		///   <IPermission class="System.Net.SocketPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x0600005E RID: 94 RVA: 0x00002CF0 File Offset: 0x00001CF0
		public void Run(string[] commandLine)
		{
			base.InternalCommandLine = new ReadOnlyCollection<string>(commandLine);
			if (!this.IsSingleInstance)
			{
				this.DoApplicationModel();
			}
			else
			{
				string applicationInstanceID = this.GetApplicationInstanceID(Assembly.GetCallingAssembly());
				this.m_MemoryMappedID = applicationInstanceID + "Map";
				string name = applicationInstanceID + "Event";
				string text = applicationInstanceID + "Event2";
				this.m_StartNextInstanceCallback = new SendOrPostCallback(this.OnStartupNextInstanceMarshallingAdaptor);
				new SecurityPermission(SecurityPermissionFlag.ControlPrincipal).Assert();
				string name2 = WindowsIdentity.GetCurrent().Name;
				bool flag = Operators.CompareString(name2, "", false) != 0;
				CodeAccessPermission.RevertAssert();
				bool flag2;
				if (flag)
				{
					EventWaitHandleAccessRule rule = new EventWaitHandleAccessRule(name2, EventWaitHandleRights.FullControl, AccessControlType.Allow);
					EventWaitHandleSecurity eventWaitHandleSecurity = new EventWaitHandleSecurity();
					eventWaitHandleSecurity.AddAccessRule(rule);
					this.m_FirstInstanceSemaphore = new EventWaitHandle(false, EventResetMode.ManualReset, name, ref flag2, eventWaitHandleSecurity);
					bool initialState = false;
					EventResetMode mode = EventResetMode.AutoReset;
					string name3 = text;
					bool flag3 = false;
					this.m_MessageRecievedSemaphore = new EventWaitHandle(initialState, mode, name3, ref flag3, eventWaitHandleSecurity);
				}
				else
				{
					this.m_FirstInstanceSemaphore = new EventWaitHandle(false, EventResetMode.ManualReset, name, ref flag2);
					this.m_MessageRecievedSemaphore = new EventWaitHandle(false, EventResetMode.AutoReset, text);
				}
				if (flag2)
				{
					try
					{
						TcpChannel tcpChannel = this.RegisterChannel(flag);
						WindowsFormsApplicationBase.RemoteCommunicator obj = new WindowsFormsApplicationBase.RemoteCommunicator(this, this.m_MessageRecievedSemaphore);
						string text2 = applicationInstanceID + ".rem";
						new SecurityPermission(SecurityPermissionFlag.RemotingConfiguration).Assert();
						RemotingServices.Marshal(obj, text2);
						CodeAccessPermission.RevertAssert();
						string url = tcpChannel.GetUrlsForUri(text2)[0];
						this.WriteUrlToMemoryMappedFile(url);
						this.m_FirstInstanceSemaphore.Set();
						this.DoApplicationModel();
						return;
					}
					finally
					{
						if (this.m_MessageRecievedSemaphore != null)
						{
							this.m_MessageRecievedSemaphore.Close();
						}
						if (this.m_FirstInstanceSemaphore != null)
						{
							this.m_FirstInstanceSemaphore.Close();
						}
						if (this.m_FirstInstanceMemoryMappedFileHandle != null && !this.m_FirstInstanceMemoryMappedFileHandle.IsInvalid)
						{
							this.m_FirstInstanceMemoryMappedFileHandle.Close();
						}
					}
				}
				if (!this.m_FirstInstanceSemaphore.WaitOne(1000, false))
				{
					throw new CantStartSingleInstanceException();
				}
				this.RegisterChannel(flag);
				string text3 = this.ReadUrlFromMemoryMappedFile();
				if (text3 == null)
				{
					throw new CantStartSingleInstanceException();
				}
				WindowsFormsApplicationBase.RemoteCommunicator remoteCommunicator = (WindowsFormsApplicationBase.RemoteCommunicator)RemotingServices.Connect(typeof(WindowsFormsApplicationBase.RemoteCommunicator), text3);
				PermissionSet permissionSet = new PermissionSet(PermissionState.None);
				permissionSet.AddPermission(new SecurityPermission(SecurityPermissionFlag.UnmanagedCode | SecurityPermissionFlag.SerializationFormatter | SecurityPermissionFlag.ControlPrincipal));
				permissionSet.AddPermission(new DnsPermission(PermissionState.Unrestricted));
				permissionSet.AddPermission(new SocketPermission(NetworkAccess.Connect, TransportType.Tcp, this.HostName, -1));
				permissionSet.AddPermission(new EnvironmentPermission(EnvironmentPermissionAccess.Read, "USERNAME"));
				permissionSet.Assert();
				remoteCommunicator.RunNextInstance(base.CommandLineArgs);
				PermissionSet.RevertAssert();
				if (!this.m_MessageRecievedSemaphore.WaitOne(2500, false))
				{
					throw new CantStartSingleInstanceException();
				}
			}
		}

		/// <summary>
		///               Gets a collection of all the application's open forms.
		///           </summary>
		/// <returns>
		///               A <see cref="T:System.Windows.Forms.FormCollection" /> object that contains all of the application's open forms.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.UIPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Window="AllWindows" />
		/// </PermissionSet>
		// Token: 0x1700001E RID: 30
		// (get) Token: 0x0600005F RID: 95 RVA: 0x00002FAC File Offset: 0x00001FAC
		public FormCollection OpenForms
		{
			get
			{
				return Application.OpenForms;
			}
		}

		/// <summary>
		///               Gets or sets the main form for this application.
		///           </summary>
		/// <returns>
		///               Gets or sets the main form for this application.
		///           </returns>
		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000060 RID: 96 RVA: 0x00002FC0 File Offset: 0x00001FC0
		// (set) Token: 0x06000061 RID: 97 RVA: 0x00002FEC File Offset: 0x00001FEC
		protected Form MainForm
		{
			get
			{
				return Interaction.IIf<Form>(this.m_AppContext != null, this.m_AppContext.MainForm, null);
			}
			set
			{
				if (value == null)
				{
					throw ExceptionUtils.GetArgumentNullException("MainForm", "General_PropertyNothing", new string[]
					{
						"MainForm"
					});
				}
				if (value == this.m_SplashScreen)
				{
					throw new ArgumentException(Utils.GetResourceString("AppModel_SplashAndMainFormTheSame"));
				}
				this.m_AppContext.MainForm = value;
			}
		}

		/// <summary>
		///               Gets or sets the splash screen for this application.
		///           </summary>
		/// <returns>
		///               A <see cref="T:System.Windows.Forms.Form" /> object that the application uses as the splash screen.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000062 RID: 98 RVA: 0x00003044 File Offset: 0x00002044
		// (set) Token: 0x06000063 RID: 99 RVA: 0x00003058 File Offset: 0x00002058
		public Form SplashScreen
		{
			get
			{
				return this.m_SplashScreen;
			}
			set
			{
				if (value != null && value == this.m_AppContext.MainForm)
				{
					throw new ArgumentException(Utils.GetResourceString("AppModel_SplashAndMainFormTheSame"));
				}
				this.m_SplashScreen = value;
			}
		}

		/// <summary>
		///               Determines the minimum length of time, in milliseconds, for which the splash screen is displayed.
		///           </summary>
		/// <returns>Integer. The minimum length of time, in milliseconds, for which the splash screen is displayed.
		///           </returns>
		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000064 RID: 100 RVA: 0x00003084 File Offset: 0x00002084
		// (set) Token: 0x06000065 RID: 101 RVA: 0x00003098 File Offset: 0x00002098
		public int MinimumSplashScreenDisplayTime
		{
			get
			{
				return this.m_MinimumSplashExposure;
			}
			set
			{
				this.m_MinimumSplashExposure = value;
			}
		}

		/// <summary>
		///               When overridden in a derived class, this property allows a designer to specify the default text rendering engine for the application's forms.
		///           </summary>
		/// <returns>Boolean. A value of False indicates that the application should use the default text rendering engine for Visual Basic 2005. A value of True indicates that the application should use the text rendering engine for Visual Basic .NET 2002 and Visual Basic .NET 2003.
		///           </returns>
		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000066 RID: 102 RVA: 0x000030A4 File Offset: 0x000020A4
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected static bool UseCompatibleTextRendering
		{
			get
			{
				return false;
			}
		}

		/// <summary>
		///               Gets the <see cref="T:System.Windows.Forms.ApplicationContext" /> object for the current thread of a Windows Forms application.
		///           </summary>
		/// <returns>
		///               This property returns the <see cref="T:System.Windows.Forms.ApplicationContext" /> object for the current thread. That object contains contextual information about the thread.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000067 RID: 103 RVA: 0x000030B4 File Offset: 0x000020B4
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public ApplicationContext ApplicationContext
		{
			get
			{
				return this.m_AppContext;
			}
		}

		/// <summary>
		///               Determines whether the application saves the user settings on exit.
		///           </summary>
		/// <returns>Boolean. True indicates that the application saves the user settings on exit. Otherwise, the settings are not implicitly saved.
		///           </returns>
		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000068 RID: 104 RVA: 0x000030C8 File Offset: 0x000020C8
		// (set) Token: 0x06000069 RID: 105 RVA: 0x000030DC File Offset: 0x000020DC
		public bool SaveMySettingsOnExit
		{
			get
			{
				return this.m_SaveMySettingsOnExit;
			}
			set
			{
				this.m_SaveMySettingsOnExit = value;
			}
		}

		/// <summary>
		///               Processes all Windows messages currently in the message queue.
		///           </summary>
		/// <filterpriority>2</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		/// </PermissionSet>
		// Token: 0x0600006A RID: 106 RVA: 0x000030E8 File Offset: 0x000020E8
		public void DoEvents()
		{
			Application.DoEvents();
		}

		/// <summary>
		///               Sets the visual styles, text display styles, and current principal for the main application thread (if the application uses Windows authentication), and initializes the splash screen, if defined.
		///           </summary>
		/// <returns>
		///               A <see cref="T:System.Boolean" /> indicating if application startup should continue.
		///           </returns>
		/// <param name="commandLineArgs">
		///               A <see cref="T:System.Collections.ObjectModel.ReadOnlyCollection`1" /> of String, containing the command-line arguments as strings for the current application.
		///           </param>
		// Token: 0x0600006B RID: 107 RVA: 0x000030F0 File Offset: 0x000020F0
		[STAThread]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected virtual bool OnInitialize(ReadOnlyCollection<string> commandLineArgs)
		{
			if (this.m_EnableVisualStyles)
			{
				Application.EnableVisualStyles();
			}
			if (!commandLineArgs.Contains("/nosplash") && !this.CommandLineArgs.Contains("-nosplash"))
			{
				this.ShowSplashScreen();
			}
			this.m_FinishedOnInitilaize = true;
			return true;
		}

		/// <summary>
		///               When overridden in a derived class, allows for code to run when the application starts.
		///           </summary>
		/// <returns>
		///               A <see cref="T:System.Boolean" /> that indicates if the application should continue starting up.
		///           </returns>
		/// <param name="eventArgs">
		///   <see cref="T:Microsoft.VisualBasic.ApplicationServices.StartupEventArgs" />. Contains the command-line arguments of the application and indicates whether the application startup should be canceled.
		///           </param>
		// Token: 0x0600006C RID: 108 RVA: 0x00003138 File Offset: 0x00002138
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected virtual bool OnStartup(StartupEventArgs eventArgs)
		{
			eventArgs.Cancel = false;
			if (this.m_TurnOnNetworkListener & this.m_NetworkObject == null)
			{
				this.m_NetworkObject = new Network();
				this.m_NetworkObject.NetworkAvailabilityChanged += this.NetworkAvailableEventAdaptor;
			}
			StartupEventHandler startupEvent = this.StartupEvent;
			if (startupEvent != null)
			{
				startupEvent(this, eventArgs);
			}
			return !eventArgs.Cancel;
		}

		/// <summary>
		///               When overridden in a derived class, allows for code to run when a subsequent instance of a single-instance application starts.
		///           </summary>
		/// <param name="eventArgs">
		///   <see cref="T:Microsoft.VisualBasic.ApplicationServices.StartupNextInstanceEventArgs" />. Contains the command-line arguments of the subsequent application instance and indicates whether the first application instance should be brought to the foreground upon exiting the exception handler.
		///           </param>
		// Token: 0x0600006D RID: 109 RVA: 0x0000319C File Offset: 0x0000219C
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected virtual void OnStartupNextInstance(StartupNextInstanceEventArgs eventArgs)
		{
			StartupNextInstanceEventHandler startupNextInstanceEvent = this.StartupNextInstanceEvent;
			if (startupNextInstanceEvent != null)
			{
				startupNextInstanceEvent(this, eventArgs);
			}
			new UIPermission(UIPermissionWindow.AllWindows).Assert();
			if (eventArgs.BringToForeground && this.MainForm != null)
			{
				if (this.MainForm.WindowState == FormWindowState.Minimized)
				{
					this.MainForm.WindowState = FormWindowState.Normal;
				}
				this.MainForm.Activate();
			}
		}

		/// <summary>
		///               Provides the starting point for when the main application is ready to start running, after the initialization is done.
		///           </summary>
		// Token: 0x0600006E RID: 110 RVA: 0x000031FC File Offset: 0x000021FC
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected virtual void OnRun()
		{
			if (this.MainForm == null)
			{
				this.OnCreateMainForm();
				if (this.MainForm == null)
				{
					throw new NoStartupFormException();
				}
				this.MainForm.Load += this.MainFormLoadingDone;
			}
			try
			{
				Application.Run(this.m_AppContext);
			}
			finally
			{
				if (this.m_NetworkObject != null)
				{
					this.m_NetworkObject.DisconnectListener();
				}
				if (this.m_FirstInstanceSemaphore != null)
				{
					this.m_FirstInstanceSemaphore.Close();
					this.m_FirstInstanceSemaphore = null;
				}
				AsyncOperationManager.SynchronizationContext = this.m_AppSyncronizationContext;
				this.m_AppSyncronizationContext = null;
			}
		}

		/// <summary>
		///               When overridden in a derived class, allows a designer to emit code that initializes the splash screen.
		///           </summary>
		// Token: 0x0600006F RID: 111 RVA: 0x0000329C File Offset: 0x0000229C
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected virtual void OnCreateSplashScreen()
		{
		}

		/// <summary>
		///               When overridden in a derived class, allows a designer to emit code that configures the splash screen and main form.
		///           </summary>
		// Token: 0x06000070 RID: 112 RVA: 0x000032A0 File Offset: 0x000022A0
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected virtual void OnCreateMainForm()
		{
		}

		/// <summary>
		///               When overridden in a derived class, allows for code to run when the application shuts down.
		///           </summary>
		// Token: 0x06000071 RID: 113 RVA: 0x000032A4 File Offset: 0x000022A4
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected virtual void OnShutdown()
		{
			ShutdownEventHandler shutdownEvent = this.ShutdownEvent;
			if (shutdownEvent != null)
			{
				shutdownEvent(this, EventArgs.Empty);
			}
		}

		/// <summary>
		///               When overridden in a derived class, allows for code to run when an unhandled exception occurs in the application.
		///           </summary>
		/// <returns>
		///               A <see cref="T:System.Boolean" /> indicating whether the UnhandledException event was raised.
		///           </returns>
		/// <param name="e">
		///   <see cref="T:Microsoft.VisualBasic.ApplicationServices.UnhandledExceptionEventArgs" />.
		///           </param>
		// Token: 0x06000072 RID: 114 RVA: 0x000032C8 File Offset: 0x000022C8
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected virtual bool OnUnhandledException(UnhandledExceptionEventArgs e)
		{
			if (this.m_UnhandledExceptionHandlers != null && this.m_UnhandledExceptionHandlers.Count > 0)
			{
				this.raise_UnhandledException(this, e);
				if (e.ExitApplication)
				{
					Application.Exit();
				}
				return true;
			}
			return false;
		}

		/// <summary>
		///               Determines if the application has a splash screen defined, and if it does, displays it.
		///           </summary>
		// Token: 0x06000073 RID: 115 RVA: 0x00003304 File Offset: 0x00002304
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected void ShowSplashScreen()
		{
			if (!this.m_DidSplashScreen)
			{
				this.m_DidSplashScreen = true;
				if (this.m_SplashScreen == null)
				{
					this.OnCreateSplashScreen();
				}
				if (this.m_SplashScreen != null)
				{
					if (this.m_MinimumSplashExposure > 0)
					{
						this.m_Ok2CloseSplashScreen = false;
						this.m_SplashTimer = new System.Timers.Timer((double)this.m_MinimumSplashExposure);
						this.m_SplashTimer.Elapsed += this.MinimumSplashExposureTimeIsUp;
						this.m_SplashTimer.AutoReset = false;
					}
					else
					{
						this.m_Ok2CloseSplashScreen = true;
					}
					Thread thread = new Thread(new ThreadStart(this.DisplaySplash));
					thread.Start();
				}
			}
		}

		/// <summary>
		///               Hides the application's splash screen.
		///           </summary>
		// Token: 0x06000074 RID: 116 RVA: 0x000033A4 File Offset: 0x000023A4
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected void HideSplashScreen()
		{
			object splashLock = this.m_SplashLock;
			ObjectFlowControl.CheckForSyncLockOnValueType(splashLock);
			lock (splashLock)
			{
				if (this.m_SplashScreen != null && !this.m_SplashScreen.IsDisposed)
				{
					WindowsFormsApplicationBase.DisposeDelegate method = new WindowsFormsApplicationBase.DisposeDelegate(this.m_SplashScreen.Dispose);
					this.m_SplashScreen.Invoke(method);
					this.m_SplashScreen = null;
				}
				if (this.MainForm != null)
				{
					new UIPermission(UIPermissionWindow.AllWindows).Assert();
					this.MainForm.Activate();
					PermissionSet.RevertAssert();
				}
			}
		}

		/// <summary>
		///               Determines what happens when the application's main form closes.
		///           </summary>
		/// <returns>
		///               A <see cref="T:Microsoft.VisualBasic.ApplicationServices.ShutdownMode" /> enumeration value, indicating what the application should do when the main form closes.
		///           </returns>
		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000075 RID: 117 RVA: 0x0000343C File Offset: 0x0000243C
		// (set) Token: 0x06000076 RID: 118 RVA: 0x00003450 File Offset: 0x00002450
		protected internal ShutdownMode ShutdownStyle
		{
			get
			{
				return this.m_ShutdownStyle;
			}
			set
			{
				this.ValidateShutdownModeEnumValue(value, "value");
				this.m_ShutdownStyle = value;
			}
		}

		/// <summary>
		///               Determines whether this application will use the XP Windows styles for windows, controls, and so on.
		///           </summary>
		/// <returns>
		///               A <see cref="T:System.Boolean" /> value that indicates whether this application will use the XP Windows styles for windows, controls, and so on.
		///           </returns>
		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000077 RID: 119 RVA: 0x00003468 File Offset: 0x00002468
		// (set) Token: 0x06000078 RID: 120 RVA: 0x0000347C File Offset: 0x0000247C
		protected bool EnableVisualStyles
		{
			get
			{
				return this.m_EnableVisualStyles;
			}
			set
			{
				this.m_EnableVisualStyles = value;
			}
		}

		/// <summary>
		///               Determines whether this application is a single-instance application.
		///           </summary>
		/// <returns>
		///               A <see cref="T:System.Boolean" /> value that indicates whether this application is a single-instance application.
		///           </returns>
		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000079 RID: 121 RVA: 0x00003488 File Offset: 0x00002488
		// (set) Token: 0x0600007A RID: 122 RVA: 0x0000349C File Offset: 0x0000249C
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected bool IsSingleInstance
		{
			get
			{
				return this.m_IsSingleInstance;
			}
			set
			{
				this.m_IsSingleInstance = value;
			}
		}

		// Token: 0x0600007B RID: 123 RVA: 0x000034A8 File Offset: 0x000024A8
		private void ValidateAuthenticationModeEnumValue(AuthenticationMode value, string paramName)
		{
			if (value < AuthenticationMode.Windows || value > AuthenticationMode.ApplicationDefined)
			{
				throw new InvalidEnumArgumentException(paramName, (int)value, typeof(AuthenticationMode));
			}
		}

		// Token: 0x0600007C RID: 124 RVA: 0x000034C4 File Offset: 0x000024C4
		private void ValidateShutdownModeEnumValue(ShutdownMode value, string paramName)
		{
			if (value < ShutdownMode.AfterMainFormCloses || value > ShutdownMode.AfterAllFormsClose)
			{
				throw new InvalidEnumArgumentException(paramName, (int)value, typeof(ShutdownMode));
			}
		}

		// Token: 0x0600007D RID: 125 RVA: 0x000034E0 File Offset: 0x000024E0
		private void DisplaySplash()
		{
			if (this.m_SplashTimer != null)
			{
				this.m_SplashTimer.Enabled = true;
			}
			Application.Run(this.m_SplashScreen);
		}

		// Token: 0x0600007E RID: 126 RVA: 0x00003504 File Offset: 0x00002504
		private void MinimumSplashExposureTimeIsUp(object sender, ElapsedEventArgs e)
		{
			if (this.m_SplashTimer != null)
			{
				this.m_SplashTimer.Dispose();
				this.m_SplashTimer = null;
			}
			this.m_Ok2CloseSplashScreen = true;
		}

		// Token: 0x0600007F RID: 127 RVA: 0x00003528 File Offset: 0x00002528
		private void MainFormLoadingDone(object sender, EventArgs e)
		{
			this.MainForm.Load -= this.MainFormLoadingDone;
			while (!this.m_Ok2CloseSplashScreen)
			{
				this.DoEvents();
			}
			this.HideSplashScreen();
		}

		// Token: 0x06000080 RID: 128 RVA: 0x00003558 File Offset: 0x00002558
		private void OnUnhandledExceptionEventAdaptor(object sender, ThreadExceptionEventArgs e)
		{
			this.OnUnhandledException(new UnhandledExceptionEventArgs(true, e.Exception));
		}

		// Token: 0x06000081 RID: 129 RVA: 0x00003570 File Offset: 0x00002570
		private void OnStartupNextInstanceMarshallingAdaptor(object args)
		{
			this.OnStartupNextInstance(new StartupNextInstanceEventArgs((ReadOnlyCollection<string>)args, true));
		}

		// Token: 0x06000082 RID: 130 RVA: 0x00003584 File Offset: 0x00002584
		private void NetworkAvailableEventAdaptor(object sender, NetworkAvailableEventArgs e)
		{
			this.raise_NetworkAvailabilityChanged(sender, e);
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000083 RID: 131 RVA: 0x00003590 File Offset: 0x00002590
		private string HostName
		{
			get
			{
				if (string.IsNullOrEmpty(this.m_HostName))
				{
					if (Socket.SupportsIPv4)
					{
						this.m_HostName = IPAddress.Loopback.ToString();
					}
					else
					{
						if (!Socket.OSSupportsIPv6)
						{
							throw new RemotingException();
						}
						this.m_HostName = IPAddress.IPv6Loopback.ToString();
					}
				}
				return this.m_HostName;
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000084 RID: 132 RVA: 0x000035E8 File Offset: 0x000025E8
		private SendOrPostCallback RunNextInstanceDelegate
		{
			get
			{
				return this.m_StartNextInstanceCallback;
			}
		}

		// Token: 0x06000085 RID: 133 RVA: 0x000035FC File Offset: 0x000025FC
		private string ReadUrlFromMemoryMappedFile()
		{
			string result;
			using (SafeHandleZeroOrMinusOneIsInvalid safeHandleZeroOrMinusOneIsInvalid = new SafeFileHandle(UnsafeNativeMethods.OpenFileMapping(4, false, this.m_MemoryMappedID), true))
			{
				if (safeHandleZeroOrMinusOneIsInvalid.IsInvalid)
				{
					return null;
				}
				try
				{
					HandleRef handleRef = new HandleRef(null, safeHandleZeroOrMinusOneIsInvalid.DangerousGetHandle());
					IntPtr intPtr = UnsafeNativeMethods.MapViewOfFile(handleRef, 4, 0, 0, 0);
					if (intPtr == IntPtr.Zero)
					{
						throw ExceptionUtils.GetWin32Exception("AppModel_CantGetMemoryMappedFile", new string[0]);
					}
					result = Marshal.PtrToStringUni(intPtr);
				}
				finally
				{
					IntPtr intPtr;
					if (intPtr != IntPtr.Zero)
					{
						HandleRef handleRef = new HandleRef(null, intPtr);
						UnsafeNativeMethods.UnmapViewOfFile(handleRef);
					}
				}
			}
			return result;
		}

		// Token: 0x06000086 RID: 134 RVA: 0x000036B4 File Offset: 0x000026B4
		private void WriteUrlToMemoryMappedFile(string URL)
		{
			HandleRef hFile = new HandleRef(null, (IntPtr)(-1));
			using (NativeTypes.SECURITY_ATTRIBUTES security_ATTRIBUTES = new NativeTypes.SECURITY_ATTRIBUTES())
			{
				security_ATTRIBUTES.bInheritHandle = false;
				bool flag;
				try
				{
					new SecurityPermission(SecurityPermissionFlag.UnmanagedCode).Assert();
					flag = NativeMethods.ConvertStringSecurityDescriptorToSecurityDescriptor("D:(A;;GA;;;CO)(A;;GR;;;AU)", 1U, ref security_ATTRIBUTES.lpSecurityDescriptor, IntPtr.Zero);
					CodeAccessPermission.RevertAssert();
				}
				catch (EntryPointNotFoundException ex)
				{
					security_ATTRIBUTES.lpSecurityDescriptor = IntPtr.Zero;
				}
				catch (DllNotFoundException ex2)
				{
					security_ATTRIBUTES.lpSecurityDescriptor = IntPtr.Zero;
				}
				if (!flag)
				{
					security_ATTRIBUTES.lpSecurityDescriptor = IntPtr.Zero;
				}
				this.m_FirstInstanceMemoryMappedFileHandle = new SafeFileHandle(UnsafeNativeMethods.CreateFileMapping(hFile, security_ATTRIBUTES, 4, 0, checked((URL.Length + 1) * 2), this.m_MemoryMappedID), true);
				if (this.m_FirstInstanceMemoryMappedFileHandle.IsInvalid)
				{
					throw ExceptionUtils.GetWin32Exception("AppModel_CantGetMemoryMappedFile", new string[0]);
				}
			}
			try
			{
				HandleRef handleRef = new HandleRef(null, this.m_FirstInstanceMemoryMappedFileHandle.DangerousGetHandle());
				IntPtr intPtr = UnsafeNativeMethods.MapViewOfFile(handleRef, 2, 0, 0, 0);
				if (intPtr == IntPtr.Zero)
				{
					throw ExceptionUtils.GetWin32Exception("AppModel_CantGetMemoryMappedFile", new string[0]);
				}
				char[] array = URL.ToCharArray();
				Marshal.Copy(array, 0, intPtr, array.Length);
			}
			finally
			{
				IntPtr intPtr;
				if (intPtr != IntPtr.Zero)
				{
					HandleRef handleRef = new HandleRef(null, intPtr);
					UnsafeNativeMethods.UnmapViewOfFile(handleRef);
				}
			}
		}

		// Token: 0x06000087 RID: 135 RVA: 0x00003828 File Offset: 0x00002828
		private TcpChannel RegisterChannel(bool SecureChannel)
		{
			PermissionSet permissionSet = new PermissionSet(PermissionState.None);
			permissionSet.AddPermission(new SecurityPermission(SecurityPermissionFlag.UnmanagedCode | SecurityPermissionFlag.SerializationFormatter | SecurityPermissionFlag.ControlPrincipal));
			permissionSet.AddPermission(new SocketPermission(NetworkAccess.Accept, TransportType.Tcp, this.HostName, 0));
			permissionSet.AddPermission(new EnvironmentPermission(EnvironmentPermissionAccess.Read, "USERNAME"));
			permissionSet.AddPermission(new SecurityPermission(SecurityPermissionFlag.RemotingConfiguration));
			permissionSet.Assert();
			IDictionary dictionary = new Hashtable(3);
			dictionary.Add("bindTo", this.HostName);
			dictionary.Add("port", 0);
			if (SecureChannel)
			{
				dictionary.Add("secure", true);
				dictionary.Add("tokenimpersonationlevel", TokenImpersonationLevel.Impersonation);
				dictionary.Add("impersonate", true);
			}
			TcpChannel tcpChannel = new TcpChannel(dictionary, null, null);
			ChannelServices.RegisterChannel(tcpChannel, false);
			PermissionSet.RevertAssert();
			return tcpChannel;
		}

		// Token: 0x06000088 RID: 136 RVA: 0x00003904 File Offset: 0x00002904
		private void DoApplicationModel()
		{
			StartupEventArgs eventArgs = new StartupEventArgs(base.CommandLineArgs);
			if (!Debugger.IsAttached)
			{
				try
				{
					if (this.OnInitialize(base.CommandLineArgs) && this.OnStartup(eventArgs))
					{
						this.OnRun();
						this.OnShutdown();
					}
					return;
				}
				catch (Exception exception)
				{
					if (this.m_ProcessingUnhandledExceptionEvent)
					{
						throw;
					}
					if (!this.OnUnhandledException(new UnhandledExceptionEventArgs(true, exception)))
					{
						throw;
					}
					return;
				}
			}
			if (this.OnInitialize(base.CommandLineArgs) && this.OnStartup(eventArgs))
			{
				this.OnRun();
				this.OnShutdown();
			}
		}

		// Token: 0x06000089 RID: 137 RVA: 0x0000399C File Offset: 0x0000299C
		private string GetApplicationInstanceID(Assembly Entry)
		{
			PermissionSet permissionSet = new PermissionSet(PermissionState.None);
			permissionSet.AddPermission(new FileIOPermission(PermissionState.Unrestricted));
			permissionSet.AddPermission(new SecurityPermission(SecurityPermissionFlag.UnmanagedCode));
			permissionSet.Assert();
			Guid typeLibGuidForAssembly = Marshal.GetTypeLibGuidForAssembly(Entry);
			string text = Entry.GetName().Version.ToString();
			string[] array = text.Split(Conversions.ToCharArrayRankOne("."));
			PermissionSet.RevertAssert();
			return typeLibGuidForAssembly.ToString() + array[0] + "." + array[1];
		}

		// Token: 0x04000022 RID: 34
		private const int SECOND_INSTANCE_TIMEOUT = 1000;

		// Token: 0x04000023 RID: 35
		private const int ATTACH_TIMEOUT = 2500;

		// Token: 0x04000024 RID: 36
		private ArrayList m_UnhandledExceptionHandlers;

		// Token: 0x04000025 RID: 37
		private bool m_ProcessingUnhandledExceptionEvent;

		// Token: 0x04000026 RID: 38
		private bool m_TurnOnNetworkListener;

		// Token: 0x04000027 RID: 39
		private bool m_FinishedOnInitilaize;

		// Token: 0x04000028 RID: 40
		private ArrayList m_NetworkAvailabilityEventHandlers;

		// Token: 0x04000029 RID: 41
		private EventWaitHandle m_FirstInstanceSemaphore;

		// Token: 0x0400002A RID: 42
		private EventWaitHandle m_MessageRecievedSemaphore;

		// Token: 0x0400002B RID: 43
		private Network m_NetworkObject;

		// Token: 0x0400002C RID: 44
		private string m_MemoryMappedID;

		// Token: 0x0400002D RID: 45
		private SafeFileHandle m_FirstInstanceMemoryMappedFileHandle;

		// Token: 0x0400002E RID: 46
		private bool m_IsSingleInstance;

		// Token: 0x0400002F RID: 47
		private ShutdownMode m_ShutdownStyle;

		// Token: 0x04000030 RID: 48
		private bool m_EnableVisualStyles;

		// Token: 0x04000031 RID: 49
		private bool m_DidSplashScreen;

		// Token: 0x04000032 RID: 50
		private bool m_Ok2CloseSplashScreen;

		// Token: 0x04000033 RID: 51
		private Form m_SplashScreen;

		// Token: 0x04000034 RID: 52
		private int m_MinimumSplashExposure;

		// Token: 0x04000035 RID: 53
		private System.Timers.Timer m_SplashTimer;

		// Token: 0x04000036 RID: 54
		private object m_SplashLock;

		// Token: 0x04000037 RID: 55
		private WindowsFormsApplicationBase.WinFormsAppContext m_AppContext;

		// Token: 0x04000038 RID: 56
		private SynchronizationContext m_AppSyncronizationContext;

		// Token: 0x04000039 RID: 57
		private object m_NetworkAvailChangeLock;

		// Token: 0x0400003A RID: 58
		private bool m_SaveMySettingsOnExit;

		// Token: 0x0400003B RID: 59
		private SendOrPostCallback m_StartNextInstanceCallback;

		// Token: 0x0400003C RID: 60
		private string m_HostName;

		// Token: 0x02000015 RID: 21
		private class WinFormsAppContext : ApplicationContext
		{
			// Token: 0x0600008A RID: 138 RVA: 0x00003A20 File Offset: 0x00002A20
			public WinFormsAppContext(WindowsFormsApplicationBase App)
			{
				this.m_App = App;
			}

			// Token: 0x0600008B RID: 139 RVA: 0x00003A30 File Offset: 0x00002A30
			protected override void OnMainFormClosed(object sender, EventArgs e)
			{
				if (this.m_App.ShutdownStyle == ShutdownMode.AfterMainFormCloses)
				{
					base.OnMainFormClosed(sender, e);
				}
				else
				{
					new UIPermission(UIPermissionWindow.AllWindows).Assert();
					FormCollection openForms = Application.OpenForms;
					PermissionSet.RevertAssert();
					if (openForms.Count > 0)
					{
						this.MainForm = openForms[0];
					}
					else
					{
						base.OnMainFormClosed(sender, e);
					}
				}
			}

			// Token: 0x0400003D RID: 61
			private WindowsFormsApplicationBase m_App;
		}

		// Token: 0x02000016 RID: 22
		// (Invoke) Token: 0x0600008F RID: 143
		private delegate void DisposeDelegate();

		// Token: 0x02000017 RID: 23
		private class RemoteCommunicator : MarshalByRefObject
		{
			// Token: 0x06000090 RID: 144 RVA: 0x00003A8C File Offset: 0x00002A8C
			internal RemoteCommunicator(WindowsFormsApplicationBase appObject, EventWaitHandle ConnectionMadeSemaphore)
			{
				new SecurityPermission(SecurityPermissionFlag.ControlPrincipal).Assert();
				this.m_OriginalUser = WindowsIdentity.GetCurrent();
				CodeAccessPermission.RevertAssert();
				this.m_AsyncOp = AsyncOperationManager.CreateOperation(null);
				this.m_StartNextInstanceDelegate = appObject.RunNextInstanceDelegate;
				this.m_ConnectionMadeSemaphore = ConnectionMadeSemaphore;
			}

			// Token: 0x06000091 RID: 145 RVA: 0x00003AE0 File Offset: 0x00002AE0
			[OneWay]
			public void RunNextInstance(ReadOnlyCollection<string> Args)
			{
				new SecurityPermission(SecurityPermissionFlag.ControlPrincipal).Assert();
				if (this.m_OriginalUser.User != WindowsIdentity.GetCurrent().User)
				{
					return;
				}
				this.m_ConnectionMadeSemaphore.Set();
				CodeAccessPermission.RevertAssert();
				this.m_AsyncOp.Post(this.m_StartNextInstanceDelegate, Args);
			}

			// Token: 0x06000092 RID: 146 RVA: 0x00003B3C File Offset: 0x00002B3C
			public override object InitializeLifetimeService()
			{
				return null;
			}

			// Token: 0x0400003E RID: 62
			private SendOrPostCallback m_StartNextInstanceDelegate;

			// Token: 0x0400003F RID: 63
			private AsyncOperation m_AsyncOp;

			// Token: 0x04000040 RID: 64
			private WindowsIdentity m_OriginalUser;

			// Token: 0x04000041 RID: 65
			private EventWaitHandle m_ConnectionMadeSemaphore;
		}
	}
}
