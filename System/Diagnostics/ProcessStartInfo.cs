using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.IO;
using System.Security;
using System.Security.Permissions;
using System.Text;
using Microsoft.Win32;

namespace System.Diagnostics
{
	/// <summary>Specifies a set of values that are used when you start a process.</summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x020004FD RID: 1277
	[TypeConverter(typeof(ExpandableObjectConverter))]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	[HostProtection(SecurityAction.LinkDemand, SharedState = true, SelfAffectingProcessMgmt = true)]
	public sealed class ProcessStartInfo
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Diagnostics.ProcessStartInfo" /> class without specifying a file name with which to start the process.</summary>
		// Token: 0x06003051 RID: 12369 RVA: 0x000DB083 File Offset: 0x000D9283
		public ProcessStartInfo()
		{
		}

		// Token: 0x06003052 RID: 12370 RVA: 0x000DB092 File Offset: 0x000D9292
		internal ProcessStartInfo(Process parent)
		{
			this.weakParentProcess = new WeakReference(parent);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Diagnostics.ProcessStartInfo" /> class and specifies a file name such as an application or document with which to start the process.</summary>
		/// <param name="fileName">An application or document with which to start a process. </param>
		// Token: 0x06003053 RID: 12371 RVA: 0x000DB0AD File Offset: 0x000D92AD
		public ProcessStartInfo(string fileName)
		{
			this.fileName = fileName;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Diagnostics.ProcessStartInfo" /> class, specifies an application file name with which to start the process, and specifies a set of command-line arguments to pass to the application.</summary>
		/// <param name="fileName">An application with which to start a process. </param>
		/// <param name="arguments">Command-line arguments to pass to the application when the process starts. </param>
		// Token: 0x06003054 RID: 12372 RVA: 0x000DB0C3 File Offset: 0x000D92C3
		public ProcessStartInfo(string fileName, string arguments)
		{
			this.fileName = fileName;
			this.arguments = arguments;
		}

		/// <summary>Gets or sets the verb to use when opening the application or document specified by the <see cref="P:System.Diagnostics.ProcessStartInfo.FileName" /> property.</summary>
		/// <returns>The action to take with the file that the process opens. The default is an empty string ("").</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x17000BCB RID: 3019
		// (get) Token: 0x06003055 RID: 12373 RVA: 0x000DB0E0 File Offset: 0x000D92E0
		// (set) Token: 0x06003056 RID: 12374 RVA: 0x000DB0F6 File Offset: 0x000D92F6
		[DefaultValue("")]
		[TypeConverter("System.Diagnostics.Design.VerbConverter, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[MonitoringDescription("ProcessVerb")]
		[NotifyParentProperty(true)]
		public string Verb
		{
			get
			{
				if (this.verb == null)
				{
					return string.Empty;
				}
				return this.verb;
			}
			set
			{
				this.verb = value;
			}
		}

		/// <summary>Gets or sets the set of command-line arguments to use when starting the application.</summary>
		/// <returns>File type–specific arguments that the system can associate with the application specified in the <see cref="P:System.Diagnostics.ProcessStartInfo.FileName" /> property. The default is an empty string (""). The length of the arguments added to the length of the full path to the process must be less than 2080.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000BCC RID: 3020
		// (get) Token: 0x06003057 RID: 12375 RVA: 0x000DB0FF File Offset: 0x000D92FF
		// (set) Token: 0x06003058 RID: 12376 RVA: 0x000DB115 File Offset: 0x000D9315
		[DefaultValue("")]
		[MonitoringDescription("ProcessArguments")]
		[SettingsBindable(true)]
		[TypeConverter("System.Diagnostics.Design.StringValueConverter, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[NotifyParentProperty(true)]
		public string Arguments
		{
			get
			{
				if (this.arguments == null)
				{
					return string.Empty;
				}
				return this.arguments;
			}
			set
			{
				this.arguments = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether to start the process in a new window.</summary>
		/// <returns>true to start the process without creating a new window to contain it; otherwise, false. The default is false.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x17000BCD RID: 3021
		// (get) Token: 0x06003059 RID: 12377 RVA: 0x000DB11E File Offset: 0x000D931E
		// (set) Token: 0x0600305A RID: 12378 RVA: 0x000DB126 File Offset: 0x000D9326
		[DefaultValue(false)]
		[MonitoringDescription("ProcessCreateNoWindow")]
		[NotifyParentProperty(true)]
		public bool CreateNoWindow
		{
			get
			{
				return this.createNoWindow;
			}
			set
			{
				this.createNoWindow = value;
			}
		}

		/// <summary>Gets search paths for files, directories for temporary files, application-specific options, and other similar information.</summary>
		/// <returns>A <see cref="T:System.Collections.Specialized.StringDictionary" /> that provides environment variables that apply to this process and child processes. The default is null.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000BCE RID: 3022
		// (get) Token: 0x0600305B RID: 12379 RVA: 0x000DB130 File Offset: 0x000D9330
		[Editor("System.Diagnostics.Design.StringDictionaryEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor, System.Drawing, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[DefaultValue(null)]
		[MonitoringDescription("ProcessEnvironmentVariables")]
		[NotifyParentProperty(true)]
		public StringDictionary EnvironmentVariables
		{
			get
			{
				if (this.environmentVariables == null)
				{
					this.environmentVariables = new StringDictionaryWithComparer();
					if (this.weakParentProcess == null || !this.weakParentProcess.IsAlive || ((Component)this.weakParentProcess.Target).Site == null || !((Component)this.weakParentProcess.Target).Site.DesignMode)
					{
						foreach (object obj in System.Environment.GetEnvironmentVariables())
						{
							DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
							this.environmentVariables.Add((string)dictionaryEntry.Key, (string)dictionaryEntry.Value);
						}
					}
				}
				return this.environmentVariables;
			}
		}

		// Token: 0x17000BCF RID: 3023
		// (get) Token: 0x0600305C RID: 12380 RVA: 0x000DB208 File Offset: 0x000D9408
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[DefaultValue(null)]
		[NotifyParentProperty(true)]
		public IDictionary<string, string> Environment
		{
			get
			{
				if (this.environment == null)
				{
					this.environment = this.EnvironmentVariables.AsGenericDictionary();
				}
				return this.environment;
			}
		}

		/// <summary>Gets or sets a value indicating whether the input for an application is read from the <see cref="P:System.Diagnostics.Process.StandardInput" /> stream.</summary>
		/// <returns>true to read input from <see cref="P:System.Diagnostics.Process.StandardInput" />; otherwise, false.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x17000BD0 RID: 3024
		// (get) Token: 0x0600305D RID: 12381 RVA: 0x000DB229 File Offset: 0x000D9429
		// (set) Token: 0x0600305E RID: 12382 RVA: 0x000DB231 File Offset: 0x000D9431
		[DefaultValue(false)]
		[MonitoringDescription("ProcessRedirectStandardInput")]
		[NotifyParentProperty(true)]
		public bool RedirectStandardInput
		{
			get
			{
				return this.redirectStandardInput;
			}
			set
			{
				this.redirectStandardInput = value;
			}
		}

		/// <summary>Gets or sets a value that indicates whether the output of an application is written to the <see cref="P:System.Diagnostics.Process.StandardOutput" /> stream.</summary>
		/// <returns>true to write output to <see cref="P:System.Diagnostics.Process.StandardOutput" />; otherwise, false.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x17000BD1 RID: 3025
		// (get) Token: 0x0600305F RID: 12383 RVA: 0x000DB23A File Offset: 0x000D943A
		// (set) Token: 0x06003060 RID: 12384 RVA: 0x000DB242 File Offset: 0x000D9442
		[DefaultValue(false)]
		[MonitoringDescription("ProcessRedirectStandardOutput")]
		[NotifyParentProperty(true)]
		public bool RedirectStandardOutput
		{
			get
			{
				return this.redirectStandardOutput;
			}
			set
			{
				this.redirectStandardOutput = value;
			}
		}

		/// <summary>Gets or sets a value that indicates whether the error output of an application is written to the <see cref="P:System.Diagnostics.Process.StandardError" /> stream.</summary>
		/// <returns>true to write error output to <see cref="P:System.Diagnostics.Process.StandardError" />; otherwise, false.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x17000BD2 RID: 3026
		// (get) Token: 0x06003061 RID: 12385 RVA: 0x000DB24B File Offset: 0x000D944B
		// (set) Token: 0x06003062 RID: 12386 RVA: 0x000DB253 File Offset: 0x000D9453
		[DefaultValue(false)]
		[MonitoringDescription("ProcessRedirectStandardError")]
		[NotifyParentProperty(true)]
		public bool RedirectStandardError
		{
			get
			{
				return this.redirectStandardError;
			}
			set
			{
				this.redirectStandardError = value;
			}
		}

		/// <summary>Gets or sets the preferred encoding for error output.</summary>
		/// <returns>An <see cref="T:System.Text.Encoding" /> object that represents the preferred encoding for error output. The default is null.</returns>
		// Token: 0x17000BD3 RID: 3027
		// (get) Token: 0x06003063 RID: 12387 RVA: 0x000DB25C File Offset: 0x000D945C
		// (set) Token: 0x06003064 RID: 12388 RVA: 0x000DB264 File Offset: 0x000D9464
		public Encoding StandardErrorEncoding
		{
			get
			{
				return this.standardErrorEncoding;
			}
			set
			{
				this.standardErrorEncoding = value;
			}
		}

		/// <summary>Gets or sets the preferred encoding for standard output.</summary>
		/// <returns>An <see cref="T:System.Text.Encoding" /> object that represents the preferred encoding for standard output. The default is null.</returns>
		// Token: 0x17000BD4 RID: 3028
		// (get) Token: 0x06003065 RID: 12389 RVA: 0x000DB26D File Offset: 0x000D946D
		// (set) Token: 0x06003066 RID: 12390 RVA: 0x000DB275 File Offset: 0x000D9475
		public Encoding StandardOutputEncoding
		{
			get
			{
				return this.standardOutputEncoding;
			}
			set
			{
				this.standardOutputEncoding = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether to use the operating system shell to start the process.</summary>
		/// <returns>true to use the shell when starting the process; otherwise, the process is created directly from the executable file. The default is true.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x17000BD5 RID: 3029
		// (get) Token: 0x06003067 RID: 12391 RVA: 0x000DB27E File Offset: 0x000D947E
		// (set) Token: 0x06003068 RID: 12392 RVA: 0x000DB286 File Offset: 0x000D9486
		[DefaultValue(true)]
		[MonitoringDescription("ProcessUseShellExecute")]
		[NotifyParentProperty(true)]
		public bool UseShellExecute
		{
			get
			{
				return this.useShellExecute;
			}
			set
			{
				this.useShellExecute = value;
			}
		}

		/// <summary>Gets the set of verbs associated with the type of file specified by the <see cref="P:System.Diagnostics.ProcessStartInfo.FileName" /> property.</summary>
		/// <returns>The actions that the system can apply to the file indicated by the <see cref="P:System.Diagnostics.ProcessStartInfo.FileName" /> property.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x17000BD6 RID: 3030
		// (get) Token: 0x06003069 RID: 12393 RVA: 0x000DB290 File Offset: 0x000D9490
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string[] Verbs
		{
			get
			{
				ArrayList arrayList = new ArrayList();
				RegistryKey registryKey = null;
				string extension = Path.GetExtension(this.FileName);
				try
				{
					if (extension != null && extension.Length > 0)
					{
						registryKey = Registry.ClassesRoot.OpenSubKey(extension);
						if (registryKey != null)
						{
							string str = (string)registryKey.GetValue(string.Empty);
							registryKey.Close();
							registryKey = Registry.ClassesRoot.OpenSubKey(str + "\\shell");
							if (registryKey != null)
							{
								string[] subKeyNames = registryKey.GetSubKeyNames();
								for (int i = 0; i < subKeyNames.Length; i++)
								{
									if (string.Compare(subKeyNames[i], "new", StringComparison.OrdinalIgnoreCase) != 0)
									{
										arrayList.Add(subKeyNames[i]);
									}
								}
								registryKey.Close();
								registryKey = null;
							}
						}
					}
				}
				finally
				{
					if (registryKey != null)
					{
						registryKey.Close();
					}
				}
				string[] array = new string[arrayList.Count];
				arrayList.CopyTo(array, 0);
				return array;
			}
		}

		/// <summary>Gets or sets the user name to be used when starting the process.</summary>
		/// <returns>The user name to use when starting the process.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000BD7 RID: 3031
		// (get) Token: 0x0600306A RID: 12394 RVA: 0x000DB378 File Offset: 0x000D9578
		// (set) Token: 0x0600306B RID: 12395 RVA: 0x000DB38E File Offset: 0x000D958E
		[NotifyParentProperty(true)]
		public string UserName
		{
			get
			{
				if (this.userName == null)
				{
					return string.Empty;
				}
				return this.userName;
			}
			set
			{
				this.userName = value;
			}
		}

		/// <summary>Gets or sets a secure string that contains the user password to use when starting the process.</summary>
		/// <returns>A <see cref="T:System.Security.SecureString" /> that contains the user password to use when starting the process.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000BD8 RID: 3032
		// (get) Token: 0x0600306C RID: 12396 RVA: 0x000DB397 File Offset: 0x000D9597
		// (set) Token: 0x0600306D RID: 12397 RVA: 0x000DB39F File Offset: 0x000D959F
		public SecureString Password
		{
			get
			{
				return this.password;
			}
			set
			{
				this.password = value;
			}
		}

		// Token: 0x17000BD9 RID: 3033
		// (get) Token: 0x0600306E RID: 12398 RVA: 0x000DB3A8 File Offset: 0x000D95A8
		// (set) Token: 0x0600306F RID: 12399 RVA: 0x000DB3B0 File Offset: 0x000D95B0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string PasswordInClearText
		{
			get
			{
				return this.passwordInClearText;
			}
			set
			{
				this.passwordInClearText = value;
			}
		}

		/// <summary>Gets or sets a value that identifies the domain to use when starting the process. </summary>
		/// <returns>The Active Directory domain to use when starting the process. The domain property is primarily of interest to users within enterprise environments that use Active Directory.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000BDA RID: 3034
		// (get) Token: 0x06003070 RID: 12400 RVA: 0x000DB3B9 File Offset: 0x000D95B9
		// (set) Token: 0x06003071 RID: 12401 RVA: 0x000DB3CF File Offset: 0x000D95CF
		[NotifyParentProperty(true)]
		public string Domain
		{
			get
			{
				if (this.domain == null)
				{
					return string.Empty;
				}
				return this.domain;
			}
			set
			{
				this.domain = value;
			}
		}

		/// <summary>Gets or sets a value that indicates whether the Windows user profile is to be loaded from the registry. </summary>
		/// <returns>true to load the Windows user profile; otherwise, false. </returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000BDB RID: 3035
		// (get) Token: 0x06003072 RID: 12402 RVA: 0x000DB3D8 File Offset: 0x000D95D8
		// (set) Token: 0x06003073 RID: 12403 RVA: 0x000DB3E0 File Offset: 0x000D95E0
		[NotifyParentProperty(true)]
		public bool LoadUserProfile
		{
			get
			{
				return this.loadUserProfile;
			}
			set
			{
				this.loadUserProfile = value;
			}
		}

		/// <summary>Gets or sets the application or document to start.</summary>
		/// <returns>The name of the application to start, or the name of a document of a file type that is associated with an application and that has a default open action available to it. The default is an empty string ("").</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000BDC RID: 3036
		// (get) Token: 0x06003074 RID: 12404 RVA: 0x000DB3E9 File Offset: 0x000D95E9
		// (set) Token: 0x06003075 RID: 12405 RVA: 0x000DB3FF File Offset: 0x000D95FF
		[DefaultValue("")]
		[Editor("System.Diagnostics.Design.StartFileNameEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor, System.Drawing, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[MonitoringDescription("ProcessFileName")]
		[SettingsBindable(true)]
		[TypeConverter("System.Diagnostics.Design.StringValueConverter, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[NotifyParentProperty(true)]
		public string FileName
		{
			get
			{
				if (this.fileName == null)
				{
					return string.Empty;
				}
				return this.fileName;
			}
			set
			{
				this.fileName = value;
			}
		}

		/// <summary>Gets or sets the initial directory for the process to be started.</summary>
		/// <returns>The fully qualified name of the directory that contains the process to be started. The default is an empty string ("").</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000BDD RID: 3037
		// (get) Token: 0x06003076 RID: 12406 RVA: 0x000DB408 File Offset: 0x000D9608
		// (set) Token: 0x06003077 RID: 12407 RVA: 0x000DB41E File Offset: 0x000D961E
		[DefaultValue("")]
		[MonitoringDescription("ProcessWorkingDirectory")]
		[Editor("System.Diagnostics.Design.WorkingDirectoryEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor, System.Drawing, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[SettingsBindable(true)]
		[TypeConverter("System.Diagnostics.Design.StringValueConverter, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[NotifyParentProperty(true)]
		public string WorkingDirectory
		{
			get
			{
				if (this.directory == null)
				{
					return string.Empty;
				}
				return this.directory;
			}
			set
			{
				this.directory = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether an error dialog box is displayed to the user if the process cannot be started.</summary>
		/// <returns>true to display an error dialog box on the screen if the process cannot be started; otherwise, false.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x17000BDE RID: 3038
		// (get) Token: 0x06003078 RID: 12408 RVA: 0x000DB427 File Offset: 0x000D9627
		// (set) Token: 0x06003079 RID: 12409 RVA: 0x000DB42F File Offset: 0x000D962F
		[DefaultValue(false)]
		[MonitoringDescription("ProcessErrorDialog")]
		[NotifyParentProperty(true)]
		public bool ErrorDialog
		{
			get
			{
				return this.errorDialog;
			}
			set
			{
				this.errorDialog = value;
			}
		}

		/// <summary>Gets or sets the window handle to use when an error dialog box is shown for a process that cannot be started.</summary>
		/// <returns>An <see cref="T:System.IntPtr" /> that identifies the handle of the error dialog box that results from a process start failure.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x17000BDF RID: 3039
		// (get) Token: 0x0600307A RID: 12410 RVA: 0x000DB438 File Offset: 0x000D9638
		// (set) Token: 0x0600307B RID: 12411 RVA: 0x000DB440 File Offset: 0x000D9640
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IntPtr ErrorDialogParentHandle
		{
			get
			{
				return this.errorDialogParentHandle;
			}
			set
			{
				this.errorDialogParentHandle = value;
			}
		}

		/// <summary>Gets or sets the window state to use when the process is started.</summary>
		/// <returns>A <see cref="T:System.Diagnostics.ProcessWindowStyle" /> that indicates whether the process is started in a window that is maximized, minimized, normal (neither maximized nor minimized), or not visible. The default is normal.</returns>
		/// <exception cref="T:System.ComponentModel.InvalidEnumArgumentException">The window style is not one of the <see cref="T:System.Diagnostics.ProcessWindowStyle" /> enumeration members. </exception>
		/// <filterpriority>2</filterpriority>
		// Token: 0x17000BE0 RID: 3040
		// (get) Token: 0x0600307C RID: 12412 RVA: 0x000DB449 File Offset: 0x000D9649
		// (set) Token: 0x0600307D RID: 12413 RVA: 0x000DB451 File Offset: 0x000D9651
		[DefaultValue(ProcessWindowStyle.Normal)]
		[MonitoringDescription("ProcessWindowStyle")]
		[NotifyParentProperty(true)]
		public ProcessWindowStyle WindowStyle
		{
			get
			{
				return this.windowStyle;
			}
			set
			{
				if (!Enum.IsDefined(typeof(ProcessWindowStyle), value))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(ProcessWindowStyle));
				}
				this.windowStyle = value;
			}
		}

		// Token: 0x0400287F RID: 10367
		private string fileName;

		// Token: 0x04002880 RID: 10368
		private string arguments;

		// Token: 0x04002881 RID: 10369
		private string directory;

		// Token: 0x04002882 RID: 10370
		private string verb;

		// Token: 0x04002883 RID: 10371
		private ProcessWindowStyle windowStyle;

		// Token: 0x04002884 RID: 10372
		private bool errorDialog;

		// Token: 0x04002885 RID: 10373
		private IntPtr errorDialogParentHandle;

		// Token: 0x04002886 RID: 10374
		private bool useShellExecute = true;

		// Token: 0x04002887 RID: 10375
		private string userName;

		// Token: 0x04002888 RID: 10376
		private string domain;

		// Token: 0x04002889 RID: 10377
		private SecureString password;

		// Token: 0x0400288A RID: 10378
		private string passwordInClearText;

		// Token: 0x0400288B RID: 10379
		private bool loadUserProfile;

		// Token: 0x0400288C RID: 10380
		private bool redirectStandardInput;

		// Token: 0x0400288D RID: 10381
		private bool redirectStandardOutput;

		// Token: 0x0400288E RID: 10382
		private bool redirectStandardError;

		// Token: 0x0400288F RID: 10383
		private Encoding standardOutputEncoding;

		// Token: 0x04002890 RID: 10384
		private Encoding standardErrorEncoding;

		// Token: 0x04002891 RID: 10385
		private bool createNoWindow;

		// Token: 0x04002892 RID: 10386
		private WeakReference weakParentProcess;

		// Token: 0x04002893 RID: 10387
		internal StringDictionary environmentVariables;

		// Token: 0x04002894 RID: 10388
		private IDictionary<string, string> environment;
	}
}
