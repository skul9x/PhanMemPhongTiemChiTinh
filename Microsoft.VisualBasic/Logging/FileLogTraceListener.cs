using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Microsoft.VisualBasic.Logging
{
	/// <summary>
	///               Provides a simple listener that directs logging output to file.
	///           </summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x020000D5 RID: 213
	[ComVisible(false)]
	public class FileLogTraceListener : TraceListener
	{
		/// <summary>
		///               Initializes a new instance of the <see cref="T:Microsoft.VisualBasic.Logging.FileLogTraceListener" /> class with the supplied name.
		///           </summary>
		/// <param name="name">String. The name of the instance object.
		///           </param>
		// Token: 0x060007CF RID: 1999 RVA: 0x0003C2E0 File Offset: 0x0003B2E0
		[HostProtection(SecurityAction.LinkDemand, Resources = HostProtectionResource.ExternalProcessMgmt)]
		public FileLogTraceListener(string name) : base(name)
		{
			this.m_Location = LogFileLocation.LocalUserApplicationDirectory;
			this.m_AutoFlush = false;
			this.m_Append = true;
			this.m_IncludeHostName = false;
			this.m_DiskSpaceExhaustedBehavior = DiskSpaceExhaustedOption.DiscardMessages;
			this.m_BaseFileName = Path.GetFileNameWithoutExtension(Application.ExecutablePath);
			this.m_LogFileDateStamp = LogFileCreationScheduleOption.None;
			this.m_MaxFileSize = 5000000L;
			this.m_ReserveDiskSpace = 10000000L;
			this.m_Delimiter = "\t";
			this.m_Encoding = Encoding.UTF8;
			this.m_CustomLocation = Application.UserAppDataPath;
			this.m_Day = DateAndTime.Now.Date;
			this.m_FirstDayOfWeek = FileLogTraceListener.GetFirstDayOfWeek(DateAndTime.Now.Date);
			this.m_PropertiesSet = new BitArray(12, false);
			this.m_SupportedAttributes = new string[]
			{
				"append",
				"Append",
				"autoflush",
				"AutoFlush",
				"autoFlush",
				"basefilename",
				"BaseFilename",
				"baseFilename",
				"BaseFileName",
				"baseFileName",
				"customlocation",
				"CustomLocation",
				"customLocation",
				"delimiter",
				"Delimiter",
				"diskspaceexhaustedbehavior",
				"DiskSpaceExhaustedBehavior",
				"diskSpaceExhaustedBehavior",
				"encoding",
				"Encoding",
				"includehostname",
				"IncludeHostName",
				"includeHostName",
				"location",
				"Location",
				"logfilecreationschedule",
				"LogFileCreationSchedule",
				"logFileCreationSchedule",
				"maxfilesize",
				"MaxFileSize",
				"maxFileSize",
				"reservediskspace",
				"ReserveDiskSpace",
				"reserveDiskSpace"
			};
		}

		/// <summary>
		///               Initializes a new instance of the <see cref="T:Microsoft.VisualBasic.Logging.FileLogTraceListener" /> class with the default name.
		///           </summary>
		// Token: 0x060007D0 RID: 2000 RVA: 0x0003C4D8 File Offset: 0x0003B4D8
		[HostProtection(SecurityAction.LinkDemand, Resources = HostProtectionResource.ExternalProcessMgmt)]
		public FileLogTraceListener() : this("FileLogTraceListener")
		{
		}

		/// <summary>
		///               Gets or sets location for the log files.
		///           </summary>
		/// <returns>
		///   <see cref="T:Microsoft.VisualBasic.Logging.LogFileLocation" />, which is the location for the log file. The default value is <see cref="F:Microsoft.VisualBasic.Logging.LogFileLocation.LocalUserApplicationDirectory" />.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x170000BF RID: 191
		// (get) Token: 0x060007D1 RID: 2001 RVA: 0x0003C4E8 File Offset: 0x0003B4E8
		// (set) Token: 0x060007D2 RID: 2002 RVA: 0x0003C554 File Offset: 0x0003B554
		public LogFileLocation Location
		{
			get
			{
				if (!this.m_PropertiesSet[8] && this.Attributes.ContainsKey("location"))
				{
					TypeConverter converter = TypeDescriptor.GetConverter(typeof(LogFileLocation));
					this.Location = (LogFileLocation)converter.ConvertFromInvariantString(this.Attributes["location"]);
				}
				return this.m_Location;
			}
			set
			{
				this.ValidateLogFileLocationEnumValue(value, "value");
				if (this.m_Location != value)
				{
					this.CloseCurrentStream();
				}
				this.m_Location = value;
				this.m_PropertiesSet[8] = true;
			}
		}

		/// <summary>
		///               Indicates whether or not the writing to the log file stream flushes the buffer.
		///           </summary>
		/// <returns>Boolean, with True indicating that the stream is flushed after every write; otherwise the log entries are buffered and written more efficiently. The default setting for this property is False.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x060007D3 RID: 2003 RVA: 0x0003C588 File Offset: 0x0003B588
		// (set) Token: 0x060007D4 RID: 2004 RVA: 0x0003C5DC File Offset: 0x0003B5DC
		public bool AutoFlush
		{
			get
			{
				if (!this.m_PropertiesSet[1] && this.Attributes.ContainsKey("autoflush"))
				{
					this.AutoFlush = Convert.ToBoolean(this.Attributes["autoflush"], CultureInfo.InvariantCulture);
				}
				return this.m_AutoFlush;
			}
			set
			{
				this.DemandWritePermission();
				this.m_AutoFlush = value;
				this.m_PropertiesSet[1] = true;
			}
		}

		/// <summary>
		///               Indicates whether or not the host name of the logging machine should be included in the output.
		///           </summary>
		/// <returns>Boolean. Use True if the host identifier should be included; otherwise use False. The default value is False.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x060007D5 RID: 2005 RVA: 0x0003C5F8 File Offset: 0x0003B5F8
		// (set) Token: 0x060007D6 RID: 2006 RVA: 0x0003C64C File Offset: 0x0003B64C
		public bool IncludeHostName
		{
			get
			{
				if (!this.m_PropertiesSet[7] && this.Attributes.ContainsKey("includehostname"))
				{
					this.IncludeHostName = Convert.ToBoolean(this.Attributes["includehostname"], CultureInfo.InvariantCulture);
				}
				return this.m_IncludeHostName;
			}
			set
			{
				this.DemandWritePermission();
				this.m_IncludeHostName = value;
				this.m_PropertiesSet[7] = true;
			}
		}

		/// <summary>
		///               Determines whether to append the output to the current file or write it to a new file.
		///           </summary>
		/// <returns>Boolean, with True indicating that the output is appended to the current file, and False indicating that output is written to a new file. The default setting for this property is True.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x060007D7 RID: 2007 RVA: 0x0003C668 File Offset: 0x0003B668
		// (set) Token: 0x060007D8 RID: 2008 RVA: 0x0003C6BC File Offset: 0x0003B6BC
		public bool Append
		{
			get
			{
				if (!this.m_PropertiesSet[0] && this.Attributes.ContainsKey("append"))
				{
					this.Append = Convert.ToBoolean(this.Attributes["append"], CultureInfo.InvariantCulture);
				}
				return this.m_Append;
			}
			set
			{
				this.DemandWritePermission();
				if (value != this.m_Append)
				{
					this.CloseCurrentStream();
				}
				this.m_Append = value;
				this.m_PropertiesSet[0] = true;
			}
		}

		/// <summary>
		///               Determines what to do when writing to the log file and there is less free disk space available than specified by the <see cref="P:Microsoft.VisualBasic.Logging.FileLogTraceListener.ReserveDiskSpace" /> property.
		///           </summary>
		/// <returns>
		///   <see cref="T:Microsoft.VisualBasic.Logging.DiskSpaceExhaustedOption" />. Determines what to do when attempting to write to the log file and there is less free disk space available than specified by the <see cref="P:Microsoft.VisualBasic.Logging.FileLogTraceListener.ReserveDiskSpace" /> property, or if the log file size is greater than what the <see cref="P:Microsoft.VisualBasic.Logging.FileLogTraceListener.MaxFileSize" /> property allows. The default value is <see cref="F:Microsoft.VisualBasic.Logging.DiskSpaceExhaustedOption.DiscardMessages" />.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x060007D9 RID: 2009 RVA: 0x0003C6E8 File Offset: 0x0003B6E8
		// (set) Token: 0x060007DA RID: 2010 RVA: 0x0003C754 File Offset: 0x0003B754
		public DiskSpaceExhaustedOption DiskSpaceExhaustedBehavior
		{
			get
			{
				if (!this.m_PropertiesSet[5] && this.Attributes.ContainsKey("diskspaceexhaustedbehavior"))
				{
					TypeConverter converter = TypeDescriptor.GetConverter(typeof(DiskSpaceExhaustedOption));
					this.DiskSpaceExhaustedBehavior = (DiskSpaceExhaustedOption)converter.ConvertFromInvariantString(this.Attributes["diskspaceexhaustedbehavior"]);
				}
				return this.m_DiskSpaceExhaustedBehavior;
			}
			set
			{
				this.DemandWritePermission();
				this.ValidateDiskSpaceExhaustedOptionEnumValue(value, "value");
				this.m_DiskSpaceExhaustedBehavior = value;
				this.m_PropertiesSet[5] = true;
			}
		}

		/// <summary>
		///               Gets or sets the base name for the log files, which is used to create the full log-file name.
		///           </summary>
		/// <returns>String. The base name for the log files. The default is the application's product name.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x060007DB RID: 2011 RVA: 0x0003C77C File Offset: 0x0003B77C
		// (set) Token: 0x060007DC RID: 2012 RVA: 0x0003C7C8 File Offset: 0x0003B7C8
		public string BaseFileName
		{
			get
			{
				if (!this.m_PropertiesSet[2] && this.Attributes.ContainsKey("basefilename"))
				{
					this.BaseFileName = this.Attributes["basefilename"];
				}
				return this.m_BaseFileName;
			}
			set
			{
				if (Operators.CompareString(value, "", false) == 0)
				{
					throw ExceptionUtils.GetArgumentNullException("value", "ApplicationLogBaseNameNull", new string[0]);
				}
				Path.GetFullPath(value);
				if (string.Compare(value, this.m_BaseFileName, StringComparison.OrdinalIgnoreCase) != 0)
				{
					this.CloseCurrentStream();
					this.m_BaseFileName = value;
				}
				this.m_PropertiesSet[2] = true;
			}
		}

		/// <summary>
		///               Gets the current full log-file name.
		///           </summary>
		/// <returns>String, which is the current full log-file name.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x060007DD RID: 2013 RVA: 0x0003C82C File Offset: 0x0003B82C
		public string FullLogFileName
		{
			get
			{
				this.EnsureStreamIsOpen();
				string fullFileName = this.m_FullFileName;
				FileIOPermission fileIOPermission = new FileIOPermission(FileIOPermissionAccess.PathDiscovery, fullFileName);
				fileIOPermission.Demand();
				return fullFileName;
			}
		}

		/// <summary>
		///               Determines which date to include in the names of the log files.
		///           </summary>
		/// <returns>
		///   <see cref="T:Microsoft.VisualBasic.Logging.LogFileCreationScheduleOption" />. This indicates which date to include in the log-file names. The default value is <see cref="F:Microsoft.VisualBasic.Logging.LogFileCreationScheduleOption.None" />.
		///           </returns>
		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x060007DE RID: 2014 RVA: 0x0003C858 File Offset: 0x0003B858
		// (set) Token: 0x060007DF RID: 2015 RVA: 0x0003C8C4 File Offset: 0x0003B8C4
		public LogFileCreationScheduleOption LogFileCreationSchedule
		{
			get
			{
				if (!this.m_PropertiesSet[9] && this.Attributes.ContainsKey("logfilecreationschedule"))
				{
					TypeConverter converter = TypeDescriptor.GetConverter(typeof(LogFileCreationScheduleOption));
					this.LogFileCreationSchedule = (LogFileCreationScheduleOption)converter.ConvertFromInvariantString(this.Attributes["logfilecreationschedule"]);
				}
				return this.m_LogFileDateStamp;
			}
			set
			{
				this.ValidateLogFileCreationScheduleOptionEnumValue(value, "value");
				if (value != this.m_LogFileDateStamp)
				{
					this.CloseCurrentStream();
					this.m_LogFileDateStamp = value;
				}
				this.m_PropertiesSet[9] = true;
			}
		}

		/// <summary>
		///               Gets or sets the maximum allowed size of the log file, in bytes.
		///           </summary>
		/// <returns>Long. This is the maximum allowed log-file size, in bytes. The default value is 5000000.
		///           </returns>
		/// <exception cref="T:System.ArgumentException">
		///               When this property is set to a value less than 1000.
		///           </exception>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x060007E0 RID: 2016 RVA: 0x0003C8F8 File Offset: 0x0003B8F8
		// (set) Token: 0x060007E1 RID: 2017 RVA: 0x0003C94C File Offset: 0x0003B94C
		public long MaxFileSize
		{
			get
			{
				if (!this.m_PropertiesSet[10] && this.Attributes.ContainsKey("maxfilesize"))
				{
					this.MaxFileSize = Convert.ToInt64(this.Attributes["maxfilesize"], CultureInfo.InvariantCulture);
				}
				return this.m_MaxFileSize;
			}
			set
			{
				this.DemandWritePermission();
				if (value < 1000L)
				{
					throw ExceptionUtils.GetArgumentExceptionWithArgName("value", "ApplicationLogNumberTooSmall", new string[]
					{
						"MaxFileSize"
					});
				}
				this.m_MaxFileSize = value;
				this.m_PropertiesSet[10] = true;
			}
		}

		/// <summary>
		///               Gets or sets the amount of free disk space, in bytes, necessary before messages can be written to the log file.
		///           </summary>
		/// <returns>Long. This is the amount of free disk space necessary. The default value is 10000000.
		///           </returns>
		/// <exception cref="T:System.ArgumentException">
		///               When this property is set to a value less than 0.
		///           </exception>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x060007E2 RID: 2018 RVA: 0x0003C9A0 File Offset: 0x0003B9A0
		// (set) Token: 0x060007E3 RID: 2019 RVA: 0x0003C9F4 File Offset: 0x0003B9F4
		public long ReserveDiskSpace
		{
			get
			{
				if (!this.m_PropertiesSet[11] && this.Attributes.ContainsKey("reservediskspace"))
				{
					this.ReserveDiskSpace = Convert.ToInt64(this.Attributes["reservediskspace"], CultureInfo.InvariantCulture);
				}
				return this.m_ReserveDiskSpace;
			}
			set
			{
				this.DemandWritePermission();
				if (value < 0L)
				{
					throw ExceptionUtils.GetArgumentExceptionWithArgName("value", "ApplicationLog_NegativeNumber", new string[]
					{
						"ReserveDiskSpace"
					});
				}
				this.m_ReserveDiskSpace = value;
				this.m_PropertiesSet[11] = true;
			}
		}

		/// <summary>
		///               Gets or sets the delimiter used to delimit fields within a log message.
		///           </summary>
		/// <returns>String, which is the delimiter used for fields within a log message. The default setting for this property is the TAB character.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x060007E4 RID: 2020 RVA: 0x0003CA44 File Offset: 0x0003BA44
		// (set) Token: 0x060007E5 RID: 2021 RVA: 0x0003CA90 File Offset: 0x0003BA90
		public string Delimiter
		{
			get
			{
				if (!this.m_PropertiesSet[4] && this.Attributes.ContainsKey("delimiter"))
				{
					this.Delimiter = this.Attributes["delimiter"];
				}
				return this.m_Delimiter;
			}
			set
			{
				this.m_Delimiter = value;
				this.m_PropertiesSet[4] = true;
			}
		}

		/// <summary>
		///               Gets or sets the encoding to use when creating a new log file.
		///           </summary>
		/// <returns>
		///   <see cref="T:System.Text.Encoding" />, which is the encoding to use when creating a new log file. The default value of this property is <see cref="T:System.Text.UTF8Encoding" />.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x170000CA RID: 202
		// (get) Token: 0x060007E6 RID: 2022 RVA: 0x0003CAA8 File Offset: 0x0003BAA8
		// (set) Token: 0x060007E7 RID: 2023 RVA: 0x0003CAF8 File Offset: 0x0003BAF8
		public Encoding Encoding
		{
			get
			{
				if (!this.m_PropertiesSet[6] && this.Attributes.ContainsKey("encoding"))
				{
					this.Encoding = Encoding.GetEncoding(this.Attributes["encoding"]);
				}
				return this.m_Encoding;
			}
			set
			{
				if (value == null)
				{
					throw ExceptionUtils.GetArgumentNullException("value");
				}
				this.m_Encoding = value;
				this.m_PropertiesSet[6] = true;
			}
		}

		/// <summary>
		///               Gets or sets the log file directory when the <see cref="P:Microsoft.VisualBasic.Logging.FileLogTraceListener.Location" /> property is set to <see cref="F:Microsoft.VisualBasic.Logging.LogFileLocation.Custom" />.
		///           </summary>
		/// <returns>String, which is the name of the log-file directory. The default setting for this property is the user's directory for application data.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x170000CB RID: 203
		// (get) Token: 0x060007E8 RID: 2024 RVA: 0x0003CB1C File Offset: 0x0003BB1C
		// (set) Token: 0x060007E9 RID: 2025 RVA: 0x0003CB7C File Offset: 0x0003BB7C
		public string CustomLocation
		{
			get
			{
				if (!this.m_PropertiesSet[3] && this.Attributes.ContainsKey("customlocation"))
				{
					this.CustomLocation = this.Attributes["customlocation"];
				}
				string fullPath = Path.GetFullPath(this.m_CustomLocation);
				FileIOPermission fileIOPermission = new FileIOPermission(FileIOPermissionAccess.PathDiscovery, fullPath);
				fileIOPermission.Demand();
				return fullPath;
			}
			set
			{
				string fullPath = Path.GetFullPath(value);
				if (!Directory.Exists(fullPath))
				{
					Directory.CreateDirectory(fullPath);
				}
				if (this.Location == LogFileLocation.Custom & string.Compare(fullPath, this.m_CustomLocation, StringComparison.OrdinalIgnoreCase) != 0)
				{
					this.CloseCurrentStream();
				}
				this.Location = LogFileLocation.Custom;
				this.m_CustomLocation = fullPath;
				this.m_PropertiesSet[3] = true;
			}
		}

		/// <summary>
		///               Writes a verbatim message to disk, without any additional context information.
		///           </summary>
		/// <param name="message">String. The custom message to write.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x060007EA RID: 2026 RVA: 0x0003CBE0 File Offset: 0x0003BBE0
		[HostProtection(SecurityAction.LinkDemand, Synchronization = true)]
		public override void Write(string message)
		{
			try
			{
				this.HandleDateChange();
				long newEntrySize = (long)this.Encoding.GetByteCount(message);
				if (this.ResourcesAvailable(newEntrySize))
				{
					this.ListenerStream.Write(message);
					if (this.AutoFlush)
					{
						this.ListenerStream.Flush();
					}
				}
			}
			catch (Exception)
			{
				this.CloseCurrentStream();
				throw;
			}
		}

		/// <summary>
		///               Writes a verbatim message to disk, followed by the current line terminator, without any additional context information.
		///           </summary>
		/// <param name="message">String. The custom message to write.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x060007EB RID: 2027 RVA: 0x0003CC44 File Offset: 0x0003BC44
		[HostProtection(SecurityAction.LinkDemand, Synchronization = true)]
		public override void WriteLine(string message)
		{
			try
			{
				this.HandleDateChange();
				long newEntrySize = (long)this.Encoding.GetByteCount(message + "\r\n");
				if (this.ResourcesAvailable(newEntrySize))
				{
					this.ListenerStream.WriteLine(message);
					if (this.AutoFlush)
					{
						this.ListenerStream.Flush();
					}
				}
			}
			catch (Exception)
			{
				this.CloseCurrentStream();
				throw;
			}
		}

		/// <summary>
		///               Writes trace information, a message and event information to the output file or stream.
		///           </summary>
		/// <param name="eventCache">
		///               A <see cref="T:System.Diagnostics.TraceEventCache" /> object that contains the current process ID, thread ID, and stack trace information.
		///           </param>
		/// <param name="source">
		///               A name of the trace source that invoked this method. 
		///           </param>
		/// <param name="eventType">
		///               One of the <see cref="T:System.Diagnostics.TraceEventType" /> enumeration values.
		///           </param>
		/// <param name="id">
		///               A numeric identifier for the event.
		///           </param>
		/// <param name="message">
		///               A message to write.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x060007EC RID: 2028 RVA: 0x0003CCB4 File Offset: 0x0003BCB4
		[HostProtection(SecurityAction.LinkDemand, Synchronization = true)]
		public override void TraceEvent(TraceEventCache eventCache, string source, TraceEventType eventType, int id, string message)
		{
			if (this.Filter != null && !this.Filter.ShouldTrace(eventCache, source, eventType, id, message, null, null, null))
			{
				return;
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(source + this.Delimiter);
			stringBuilder.Append(Enum.GetName(typeof(TraceEventType), eventType) + this.Delimiter);
			stringBuilder.Append(id.ToString(CultureInfo.InvariantCulture) + this.Delimiter);
			stringBuilder.Append(message);
			if ((this.TraceOutputOptions & TraceOptions.Callstack) == TraceOptions.Callstack)
			{
				stringBuilder.Append(this.Delimiter + eventCache.Callstack);
			}
			if ((this.TraceOutputOptions & TraceOptions.LogicalOperationStack) == TraceOptions.LogicalOperationStack)
			{
				stringBuilder.Append(this.Delimiter + FileLogTraceListener.StackToString(eventCache.LogicalOperationStack));
			}
			if ((this.TraceOutputOptions & TraceOptions.DateTime) == TraceOptions.DateTime)
			{
				stringBuilder.Append(this.Delimiter + eventCache.DateTime.ToString("u", CultureInfo.InvariantCulture));
			}
			if ((this.TraceOutputOptions & TraceOptions.ProcessId) == TraceOptions.ProcessId)
			{
				stringBuilder.Append(this.Delimiter + eventCache.ProcessId.ToString(CultureInfo.InvariantCulture));
			}
			if ((this.TraceOutputOptions & TraceOptions.ThreadId) == TraceOptions.ThreadId)
			{
				stringBuilder.Append(this.Delimiter + eventCache.ThreadId);
			}
			if ((this.TraceOutputOptions & TraceOptions.Timestamp) == TraceOptions.Timestamp)
			{
				stringBuilder.Append(this.Delimiter + eventCache.Timestamp.ToString(CultureInfo.InvariantCulture));
			}
			if (this.IncludeHostName)
			{
				stringBuilder.Append(this.Delimiter + this.HostName);
			}
			this.WriteLine(stringBuilder.ToString());
		}

		/// <summary>
		///               Writes trace information, a formatted array of objects, and event information to the output file or stream.
		///           </summary>
		/// <param name="eventCache">
		///               A <see cref="T:System.Diagnostics.TraceEventCache" /> object that contains the current process ID, thread ID, and stack trace information.
		///           </param>
		/// <param name="source">
		///               A name of the trace source that invoked this method. 
		///           </param>
		/// <param name="eventType">
		///               One of the <see cref="T:System.Diagnostics.TraceEventType" /> enumeration values.
		///           </param>
		/// <param name="id">
		///               A numeric identifier for the event.
		///           </param>
		/// <param name="format">
		///               A format string that contains zero or more format items, which correspond to objects in the <paramref name="args" /> array.
		///           </param>
		/// <param name="args">
		///               An Object array containing zero or more objects to format.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x060007ED RID: 2029 RVA: 0x0003CE7C File Offset: 0x0003BE7C
		[HostProtection(SecurityAction.LinkDemand, Synchronization = true)]
		public override void TraceEvent(TraceEventCache eventCache, string source, TraceEventType eventType, int id, string format, params object[] args)
		{
			string message;
			if (args != null)
			{
				message = string.Format(CultureInfo.InvariantCulture, format, args);
			}
			else
			{
				message = format;
			}
			this.TraceEvent(eventCache, source, eventType, id, message);
		}

		/// <summary>
		///               Writes trace information, a data object, and event information to the output file or stream.
		///           </summary>
		/// <param name="eventCache">
		///               A <see cref="T:System.Diagnostics.TraceEventCache" /> object that contains the current process ID, thread ID, and stack trace information.
		///           </param>
		/// <param name="source">
		///               A name of the trace source that invoked this method. 
		///           </param>
		/// <param name="eventType">
		///               One of the <see cref="T:System.Diagnostics.TraceEventType" /> enumeration values.
		///           </param>
		/// <param name="id">
		///               A numeric identifier for the event.
		///           </param>
		/// <param name="data">
		///               The trace data to emit.
		///           </param>
		// Token: 0x060007EE RID: 2030 RVA: 0x0003CEB0 File Offset: 0x0003BEB0
		[HostProtection(SecurityAction.LinkDemand, Synchronization = true)]
		public override void TraceData(TraceEventCache eventCache, string source, TraceEventType eventType, int id, object data)
		{
			string message = "";
			if (data != null)
			{
				message = data.ToString();
			}
			this.TraceEvent(eventCache, source, eventType, id, message);
		}

		/// <summary>
		///               Writes trace information, an array of data objects, and event information to the output file or stream.
		///           </summary>
		/// <param name="eventCache">
		///               A <see cref="T:System.Diagnostics.TraceEventCache" /> object that contains the current process ID, thread ID, and stack trace information.
		///           </param>
		/// <param name="source">
		///               The name of the trace source that invoked this method. 
		///           </param>
		/// <param name="eventType">
		///               One of the <see cref="T:System.Diagnostics.TraceEventType" /> enumeration values.
		///           </param>
		/// <param name="id">
		///               A numeric identifier for the event.
		///           </param>
		/// <param name="data">
		///               An array of objects to emit as data.
		///           </param>
		// Token: 0x060007EF RID: 2031 RVA: 0x0003CEDC File Offset: 0x0003BEDC
		[HostProtection(SecurityAction.LinkDemand, Synchronization = true)]
		public override void TraceData(TraceEventCache eventCache, string source, TraceEventType eventType, int id, params object[] data)
		{
			StringBuilder stringBuilder = new StringBuilder();
			checked
			{
				if (data != null)
				{
					int num = data.Length - 1;
					int num2 = 0;
					int num3 = num;
					for (int i = num2; i <= num3; i++)
					{
						stringBuilder.Append(data[i].ToString());
						if (i != num)
						{
							stringBuilder.Append(this.Delimiter);
						}
					}
				}
				this.TraceEvent(eventCache, source, eventType, id, stringBuilder.ToString());
			}
		}

		/// <summary>
		///               Flushes the underlying stream that writes to the current log file.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x060007F0 RID: 2032 RVA: 0x0003CF3C File Offset: 0x0003BF3C
		[HostProtection(SecurityAction.LinkDemand, Synchronization = true)]
		public override void Flush()
		{
			if (this.m_Stream != null)
			{
				this.m_Stream.Flush();
			}
		}

		/// <summary>
		///               Closes the underlying stream for the current log file and releases any resources associated with the current stream.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x060007F1 RID: 2033 RVA: 0x0003CF54 File Offset: 0x0003BF54
		[HostProtection(SecurityAction.LinkDemand, Synchronization = true)]
		public override void Close()
		{
			this.Dispose(true);
		}

		/// <summary>
		///               Gets the custom XML configuration attributes supported by the trace listener.
		///           </summary>
		/// <returns>String array containing the XML configuration attributes recognized by this listener.
		///           </returns>
		// Token: 0x060007F2 RID: 2034 RVA: 0x0003CF60 File Offset: 0x0003BF60
		[HostProtection(SecurityAction.LinkDemand, Synchronization = true)]
		protected override string[] GetSupportedAttributes()
		{
			return this.m_SupportedAttributes;
		}

		/// <summary>
		///               Closes the underlying stream and optionally releases the managed resources.
		///           </summary>
		/// <param name="disposing">True releases both managed and unmanaged resources; False releases only unmanaged resources. 
		///           </param>
		// Token: 0x060007F3 RID: 2035 RVA: 0x0003CF74 File Offset: 0x0003BF74
		[HostProtection(SecurityAction.LinkDemand, Synchronization = true)]
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				this.CloseCurrentStream();
			}
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x060007F4 RID: 2036 RVA: 0x0003CF80 File Offset: 0x0003BF80
		private string LogFileName
		{
			get
			{
				string path;
				switch (this.Location)
				{
				case LogFileLocation.TempDirectory:
					path = Path.GetTempPath();
					break;
				case LogFileLocation.LocalUserApplicationDirectory:
					path = Application.UserAppDataPath;
					break;
				case LogFileLocation.CommonApplicationDirectory:
					path = Application.CommonAppDataPath;
					break;
				case LogFileLocation.ExecutableDirectory:
					path = Path.GetDirectoryName(Application.ExecutablePath);
					break;
				case LogFileLocation.Custom:
					if (Operators.CompareString(this.CustomLocation, "", false) == 0)
					{
						path = Application.UserAppDataPath;
					}
					else
					{
						path = this.CustomLocation;
					}
					break;
				default:
					path = Application.UserAppDataPath;
					break;
				}
				string text = this.BaseFileName;
				switch (this.LogFileCreationSchedule)
				{
				case LogFileCreationScheduleOption.Daily:
					text = text + "-" + DateAndTime.Now.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
					break;
				case LogFileCreationScheduleOption.Weekly:
					this.m_FirstDayOfWeek = DateAndTime.Now.AddDays((double)(checked(DayOfWeek.Sunday - DateAndTime.Now.DayOfWeek)));
					text = text + "-" + this.m_FirstDayOfWeek.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
					break;
				}
				return Path.Combine(path, text);
			}
		}

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x060007F5 RID: 2037 RVA: 0x0003D0A8 File Offset: 0x0003C0A8
		private FileLogTraceListener.ReferencedStream ListenerStream
		{
			get
			{
				this.EnsureStreamIsOpen();
				return this.m_Stream;
			}
		}

		// Token: 0x060007F6 RID: 2038 RVA: 0x0003D0C4 File Offset: 0x0003C0C4
		private FileLogTraceListener.ReferencedStream GetStream()
		{
			int num = 0;
			FileLogTraceListener.ReferencedStream referencedStream = null;
			string fullPath = Path.GetFullPath(this.LogFileName + ".log");
			checked
			{
				while (referencedStream == null && num < 2147483647)
				{
					string fullPath2;
					if (num == 0)
					{
						fullPath2 = Path.GetFullPath(this.LogFileName + ".log");
					}
					else
					{
						fullPath2 = Path.GetFullPath(this.LogFileName + "-" + num.ToString(CultureInfo.InvariantCulture) + ".log");
					}
					string key = fullPath2.ToUpper(CultureInfo.InvariantCulture);
					Dictionary<string, FileLogTraceListener.ReferencedStream> streams = FileLogTraceListener.m_Streams;
					lock (streams)
					{
						if (FileLogTraceListener.m_Streams.ContainsKey(key))
						{
							referencedStream = FileLogTraceListener.m_Streams[key];
							if (!referencedStream.IsInUse)
							{
								FileLogTraceListener.m_Streams.Remove(key);
								referencedStream = null;
							}
							else
							{
								if (this.Append)
								{
									FileIOPermission fileIOPermission = new FileIOPermission(FileIOPermissionAccess.Write, fullPath2);
									fileIOPermission.Demand();
									referencedStream.AddReference();
									this.m_FullFileName = fullPath2;
									return referencedStream;
								}
								num++;
								referencedStream = null;
								continue;
							}
						}
						Encoding encoding = this.Encoding;
						try
						{
							if (this.Append)
							{
								encoding = this.GetFileEncoding(fullPath2);
								if (encoding == null)
								{
									encoding = this.Encoding;
								}
							}
							StreamWriter stream = new StreamWriter(fullPath2, this.Append, encoding);
							referencedStream = new FileLogTraceListener.ReferencedStream(stream);
							referencedStream.AddReference();
							FileLogTraceListener.m_Streams.Add(key, referencedStream);
							this.m_FullFileName = fullPath2;
							return referencedStream;
						}
						catch (IOException ex)
						{
						}
						num++;
					}
				}
				throw ExceptionUtils.GetInvalidOperationException("ApplicationLog_ExhaustedPossibleStreamNames", new string[]
				{
					fullPath
				});
			}
		}

		// Token: 0x060007F7 RID: 2039 RVA: 0x0003D270 File Offset: 0x0003C270
		private void EnsureStreamIsOpen()
		{
			if (this.m_Stream == null)
			{
				this.m_Stream = this.GetStream();
			}
		}

		// Token: 0x060007F8 RID: 2040 RVA: 0x0003D288 File Offset: 0x0003C288
		private void CloseCurrentStream()
		{
			if (this.m_Stream != null)
			{
				Dictionary<string, FileLogTraceListener.ReferencedStream> streams = FileLogTraceListener.m_Streams;
				lock (streams)
				{
					this.m_Stream.CloseStream();
					if (!this.m_Stream.IsInUse)
					{
						FileLogTraceListener.m_Streams.Remove(this.m_FullFileName.ToUpper(CultureInfo.InvariantCulture));
					}
					this.m_Stream = null;
				}
			}
		}

		// Token: 0x060007F9 RID: 2041 RVA: 0x0003D2FC File Offset: 0x0003C2FC
		private bool DayChanged()
		{
			return DateTime.Compare(this.m_Day.Date, DateAndTime.Now.Date) != 0;
		}

		// Token: 0x060007FA RID: 2042 RVA: 0x0003D32C File Offset: 0x0003C32C
		private bool WeekChanged()
		{
			return DateTime.Compare(this.m_FirstDayOfWeek.Date, FileLogTraceListener.GetFirstDayOfWeek(DateAndTime.Now.Date)) != 0;
		}

		// Token: 0x060007FB RID: 2043 RVA: 0x0003D364 File Offset: 0x0003C364
		private static DateTime GetFirstDayOfWeek(DateTime checkDate)
		{
			return checkDate.AddDays((double)(checked(DayOfWeek.Sunday - checkDate.DayOfWeek))).Date;
		}

		// Token: 0x060007FC RID: 2044 RVA: 0x0003D38C File Offset: 0x0003C38C
		private void HandleDateChange()
		{
			if (this.LogFileCreationSchedule == LogFileCreationScheduleOption.Daily)
			{
				if (this.DayChanged())
				{
					this.CloseCurrentStream();
				}
			}
			else if (this.LogFileCreationSchedule == LogFileCreationScheduleOption.Weekly && this.WeekChanged())
			{
				this.CloseCurrentStream();
			}
		}

		// Token: 0x060007FD RID: 2045 RVA: 0x0003D3C0 File Offset: 0x0003C3C0
		private bool ResourcesAvailable(long newEntrySize)
		{
			checked
			{
				if (this.ListenerStream.FileSize + newEntrySize > this.MaxFileSize)
				{
					if (this.DiskSpaceExhaustedBehavior == DiskSpaceExhaustedOption.ThrowException)
					{
						throw new InvalidOperationException(Utils.GetResourceString("ApplicationLog_FileExceedsMaximumSize"));
					}
					return false;
				}
				else
				{
					if (this.GetFreeDiskSpace() - newEntrySize >= this.ReserveDiskSpace)
					{
						return true;
					}
					if (this.DiskSpaceExhaustedBehavior == DiskSpaceExhaustedOption.ThrowException)
					{
						throw new InvalidOperationException(Utils.GetResourceString("ApplicationLog_ReservedSpaceEncroached"));
					}
					return false;
				}
			}
		}

		// Token: 0x060007FE RID: 2046 RVA: 0x0003D42C File Offset: 0x0003C42C
		private long GetFreeDiskSpace()
		{
			string pathRoot = Path.GetPathRoot(Path.GetFullPath(this.FullLogFileName));
			long num = -1L;
			FileIOPermission fileIOPermission = new FileIOPermission(FileIOPermissionAccess.PathDiscovery, pathRoot);
			fileIOPermission.Demand();
			long num2;
			long num3;
			if (UnsafeNativeMethods.GetDiskFreeSpaceEx(pathRoot, ref num, ref num2, ref num3) && num > -1L)
			{
				return num;
			}
			throw ExceptionUtils.GetWin32Exception("ApplicationLog_FreeSpaceError", new string[0]);
		}

		// Token: 0x060007FF RID: 2047 RVA: 0x0003D480 File Offset: 0x0003C480
		private Encoding GetFileEncoding(string fileName)
		{
			if (File.Exists(fileName))
			{
				StreamReader streamReader = null;
				try
				{
					streamReader = new StreamReader(fileName, this.Encoding, true);
					if (streamReader.BaseStream.Length > 0L)
					{
						streamReader.ReadLine();
						return streamReader.CurrentEncoding;
					}
				}
				finally
				{
					if (streamReader != null)
					{
						streamReader.Close();
					}
				}
			}
			return null;
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x06000800 RID: 2048 RVA: 0x0003D4E4 File Offset: 0x0003C4E4
		private string HostName
		{
			get
			{
				if (Operators.CompareString(this.m_HostName, "", false) == 0)
				{
					this.m_HostName = Environment.MachineName;
				}
				return this.m_HostName;
			}
		}

		// Token: 0x06000801 RID: 2049 RVA: 0x0003D518 File Offset: 0x0003C518
		private void DemandWritePermission()
		{
			string directoryName = Path.GetDirectoryName(this.LogFileName);
			FileIOPermission fileIOPermission = new FileIOPermission(FileIOPermissionAccess.Write, directoryName);
			fileIOPermission.Demand();
		}

		// Token: 0x06000802 RID: 2050 RVA: 0x0003D540 File Offset: 0x0003C540
		private void ValidateLogFileLocationEnumValue(LogFileLocation value, string paramName)
		{
			if (value < LogFileLocation.TempDirectory || value > LogFileLocation.Custom)
			{
				throw new InvalidEnumArgumentException(paramName, (int)value, typeof(LogFileLocation));
			}
		}

		// Token: 0x06000803 RID: 2051 RVA: 0x0003D55C File Offset: 0x0003C55C
		private void ValidateDiskSpaceExhaustedOptionEnumValue(DiskSpaceExhaustedOption value, string paramName)
		{
			if (value < DiskSpaceExhaustedOption.ThrowException || value > DiskSpaceExhaustedOption.DiscardMessages)
			{
				throw new InvalidEnumArgumentException(paramName, (int)value, typeof(DiskSpaceExhaustedOption));
			}
		}

		// Token: 0x06000804 RID: 2052 RVA: 0x0003D578 File Offset: 0x0003C578
		private void ValidateLogFileCreationScheduleOptionEnumValue(LogFileCreationScheduleOption value, string paramName)
		{
			if (value < LogFileCreationScheduleOption.None || value > LogFileCreationScheduleOption.Weekly)
			{
				throw new InvalidEnumArgumentException(paramName, (int)value, typeof(LogFileCreationScheduleOption));
			}
		}

		// Token: 0x06000805 RID: 2053 RVA: 0x0003D594 File Offset: 0x0003C594
		private static string StackToString(Stack stack)
		{
			int length = ", ".Length;
			StringBuilder stringBuilder = new StringBuilder();
			try
			{
				foreach (object obj in stack)
				{
					stringBuilder.Append(obj.ToString() + ", ");
				}
			}
			finally
			{
				IEnumerator enumerator;
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
			stringBuilder.Replace("\"", "\"\"");
			if (stringBuilder.Length >= length)
			{
				stringBuilder.Remove(checked(stringBuilder.Length - length), length);
			}
			return "\"" + stringBuilder.ToString() + "\"";
		}

		// Token: 0x0400062B RID: 1579
		private LogFileLocation m_Location;

		// Token: 0x0400062C RID: 1580
		private bool m_AutoFlush;

		// Token: 0x0400062D RID: 1581
		private bool m_Append;

		// Token: 0x0400062E RID: 1582
		private bool m_IncludeHostName;

		// Token: 0x0400062F RID: 1583
		private DiskSpaceExhaustedOption m_DiskSpaceExhaustedBehavior;

		// Token: 0x04000630 RID: 1584
		private string m_BaseFileName;

		// Token: 0x04000631 RID: 1585
		private LogFileCreationScheduleOption m_LogFileDateStamp;

		// Token: 0x04000632 RID: 1586
		private long m_MaxFileSize;

		// Token: 0x04000633 RID: 1587
		private long m_ReserveDiskSpace;

		// Token: 0x04000634 RID: 1588
		private string m_Delimiter;

		// Token: 0x04000635 RID: 1589
		private Encoding m_Encoding;

		// Token: 0x04000636 RID: 1590
		private string m_FullFileName;

		// Token: 0x04000637 RID: 1591
		private string m_CustomLocation;

		// Token: 0x04000638 RID: 1592
		private FileLogTraceListener.ReferencedStream m_Stream;

		// Token: 0x04000639 RID: 1593
		private DateTime m_Day;

		// Token: 0x0400063A RID: 1594
		private DateTime m_FirstDayOfWeek;

		// Token: 0x0400063B RID: 1595
		private string m_HostName;

		// Token: 0x0400063C RID: 1596
		private BitArray m_PropertiesSet;

		// Token: 0x0400063D RID: 1597
		private static Dictionary<string, FileLogTraceListener.ReferencedStream> m_Streams = new Dictionary<string, FileLogTraceListener.ReferencedStream>();

		// Token: 0x0400063E RID: 1598
		private string[] m_SupportedAttributes;

		// Token: 0x0400063F RID: 1599
		private const int PROPERTY_COUNT = 12;

		// Token: 0x04000640 RID: 1600
		private const int APPEND_INDEX = 0;

		// Token: 0x04000641 RID: 1601
		private const int AUTOFLUSH_INDEX = 1;

		// Token: 0x04000642 RID: 1602
		private const int BASEFILENAME_INDEX = 2;

		// Token: 0x04000643 RID: 1603
		private const int CUSTOMLOCATION_INDEX = 3;

		// Token: 0x04000644 RID: 1604
		private const int DELIMITER_INDEX = 4;

		// Token: 0x04000645 RID: 1605
		private const int DISKSPACEEXHAUSTEDBEHAVIOR_INDEX = 5;

		// Token: 0x04000646 RID: 1606
		private const int ENCODING_INDEX = 6;

		// Token: 0x04000647 RID: 1607
		private const int INCLUDEHOSTNAME_INDEX = 7;

		// Token: 0x04000648 RID: 1608
		private const int LOCATION_INDEX = 8;

		// Token: 0x04000649 RID: 1609
		private const int LOGFILECREATIONSCHEDULE_INDEX = 9;

		// Token: 0x0400064A RID: 1610
		private const int MAXFILESIZE_INDEX = 10;

		// Token: 0x0400064B RID: 1611
		private const int RESERVEDISKSPACE_INDEX = 11;

		// Token: 0x0400064C RID: 1612
		private const string DATE_FORMAT = "yyyy-MM-dd";

		// Token: 0x0400064D RID: 1613
		private const string FILE_EXTENSION = ".log";

		// Token: 0x0400064E RID: 1614
		private const int MAX_OPEN_ATTEMPTS = 2147483647;

		// Token: 0x0400064F RID: 1615
		private const string DEFAULT_NAME = "FileLogTraceListener";

		// Token: 0x04000650 RID: 1616
		private const int MIN_FILE_SIZE = 1000;

		// Token: 0x04000651 RID: 1617
		private const string KEY_APPEND = "append";

		// Token: 0x04000652 RID: 1618
		private const string KEY_APPEND_PASCAL = "Append";

		// Token: 0x04000653 RID: 1619
		private const string KEY_AUTOFLUSH = "autoflush";

		// Token: 0x04000654 RID: 1620
		private const string KEY_AUTOFLUSH_PASCAL = "AutoFlush";

		// Token: 0x04000655 RID: 1621
		private const string KEY_AUTOFLUSH_CAMEL = "autoFlush";

		// Token: 0x04000656 RID: 1622
		private const string KEY_BASEFILENAME = "basefilename";

		// Token: 0x04000657 RID: 1623
		private const string KEY_BASEFILENAME_PASCAL = "BaseFilename";

		// Token: 0x04000658 RID: 1624
		private const string KEY_BASEFILENAME_CAMEL = "baseFilename";

		// Token: 0x04000659 RID: 1625
		private const string KEY_BASEFILENAME_PASCAL_ALT = "BaseFileName";

		// Token: 0x0400065A RID: 1626
		private const string KEY_BASEFILENAME_CAMEL_ALT = "baseFileName";

		// Token: 0x0400065B RID: 1627
		private const string KEY_CUSTOMLOCATION = "customlocation";

		// Token: 0x0400065C RID: 1628
		private const string KEY_CUSTOMLOCATION_PASCAL = "CustomLocation";

		// Token: 0x0400065D RID: 1629
		private const string KEY_CUSTOMLOCATION_CAMEL = "customLocation";

		// Token: 0x0400065E RID: 1630
		private const string KEY_DELIMITER = "delimiter";

		// Token: 0x0400065F RID: 1631
		private const string KEY_DELIMITER_PASCAL = "Delimiter";

		// Token: 0x04000660 RID: 1632
		private const string KEY_DISKSPACEEXHAUSTEDBEHAVIOR = "diskspaceexhaustedbehavior";

		// Token: 0x04000661 RID: 1633
		private const string KEY_DISKSPACEEXHAUSTEDBEHAVIOR_PASCAL = "DiskSpaceExhaustedBehavior";

		// Token: 0x04000662 RID: 1634
		private const string KEY_DISKSPACEEXHAUSTEDBEHAVIOR_CAMEL = "diskSpaceExhaustedBehavior";

		// Token: 0x04000663 RID: 1635
		private const string KEY_ENCODING = "encoding";

		// Token: 0x04000664 RID: 1636
		private const string KEY_ENCODING_PASCAL = "Encoding";

		// Token: 0x04000665 RID: 1637
		private const string KEY_INCLUDEHOSTNAME = "includehostname";

		// Token: 0x04000666 RID: 1638
		private const string KEY_INCLUDEHOSTNAME_PASCAL = "IncludeHostName";

		// Token: 0x04000667 RID: 1639
		private const string KEY_INCLUDEHOSTNAME_CAMEL = "includeHostName";

		// Token: 0x04000668 RID: 1640
		private const string KEY_LOCATION = "location";

		// Token: 0x04000669 RID: 1641
		private const string KEY_LOCATION_PASCAL = "Location";

		// Token: 0x0400066A RID: 1642
		private const string KEY_LOGFILECREATIONSCHEDULE = "logfilecreationschedule";

		// Token: 0x0400066B RID: 1643
		private const string KEY_LOGFILECREATIONSCHEDULE_PASCAL = "LogFileCreationSchedule";

		// Token: 0x0400066C RID: 1644
		private const string KEY_LOGFILECREATIONSCHEDULE_CAMEL = "logFileCreationSchedule";

		// Token: 0x0400066D RID: 1645
		private const string KEY_MAXFILESIZE = "maxfilesize";

		// Token: 0x0400066E RID: 1646
		private const string KEY_MAXFILESIZE_PASCAL = "MaxFileSize";

		// Token: 0x0400066F RID: 1647
		private const string KEY_MAXFILESIZE_CAMEL = "maxFileSize";

		// Token: 0x04000670 RID: 1648
		private const string KEY_RESERVEDISKSPACE = "reservediskspace";

		// Token: 0x04000671 RID: 1649
		private const string KEY_RESERVEDISKSPACE_PASCAL = "ReserveDiskSpace";

		// Token: 0x04000672 RID: 1650
		private const string KEY_RESERVEDISKSPACE_CAMEL = "reserveDiskSpace";

		// Token: 0x04000673 RID: 1651
		private const string STACK_DELIMITER = ", ";

		// Token: 0x020000D6 RID: 214
		internal class ReferencedStream : IDisposable
		{
			// Token: 0x06000806 RID: 2054 RVA: 0x0003D64C File Offset: 0x0003C64C
			internal ReferencedStream(StreamWriter stream)
			{
				this.m_ReferenceCount = 0;
				this.m_SyncObject = new object();
				this.m_Disposed = false;
				this.m_Stream = stream;
			}

			// Token: 0x06000807 RID: 2055 RVA: 0x0003D674 File Offset: 0x0003C674
			internal void Write(string message)
			{
				object syncObject = this.m_SyncObject;
				ObjectFlowControl.CheckForSyncLockOnValueType(syncObject);
				lock (syncObject)
				{
					this.m_Stream.Write(message);
				}
			}

			// Token: 0x06000808 RID: 2056 RVA: 0x0003D6BC File Offset: 0x0003C6BC
			internal void WriteLine(string message)
			{
				object syncObject = this.m_SyncObject;
				ObjectFlowControl.CheckForSyncLockOnValueType(syncObject);
				lock (syncObject)
				{
					this.m_Stream.WriteLine(message);
				}
			}

			// Token: 0x06000809 RID: 2057 RVA: 0x0003D704 File Offset: 0x0003C704
			internal void AddReference()
			{
				object syncObject = this.m_SyncObject;
				ObjectFlowControl.CheckForSyncLockOnValueType(syncObject);
				checked
				{
					lock (syncObject)
					{
						this.m_ReferenceCount++;
					}
				}
			}

			// Token: 0x0600080A RID: 2058 RVA: 0x0003D74C File Offset: 0x0003C74C
			internal void Flush()
			{
				object syncObject = this.m_SyncObject;
				ObjectFlowControl.CheckForSyncLockOnValueType(syncObject);
				lock (syncObject)
				{
					this.m_Stream.Flush();
				}
			}

			// Token: 0x0600080B RID: 2059 RVA: 0x0003D790 File Offset: 0x0003C790
			internal void CloseStream()
			{
				object syncObject = this.m_SyncObject;
				ObjectFlowControl.CheckForSyncLockOnValueType(syncObject);
				checked
				{
					lock (syncObject)
					{
						try
						{
							this.m_ReferenceCount--;
							this.m_Stream.Flush();
						}
						finally
						{
							if (this.m_ReferenceCount <= 0)
							{
								this.m_Stream.Close();
								this.m_Stream = null;
							}
						}
					}
				}
			}

			// Token: 0x170000CF RID: 207
			// (get) Token: 0x0600080C RID: 2060 RVA: 0x0003D80C File Offset: 0x0003C80C
			internal bool IsInUse
			{
				get
				{
					return this.m_Stream != null;
				}
			}

			// Token: 0x170000D0 RID: 208
			// (get) Token: 0x0600080D RID: 2061 RVA: 0x0003D828 File Offset: 0x0003C828
			internal long FileSize
			{
				get
				{
					return this.m_Stream.BaseStream.Length;
				}
			}

			// Token: 0x0600080E RID: 2062 RVA: 0x0003D848 File Offset: 0x0003C848
			private void Dispose(bool disposing)
			{
				if (disposing && !this.m_Disposed)
				{
					if (this.m_Stream != null)
					{
						this.m_Stream.Close();
					}
					this.m_Disposed = true;
				}
			}

			// Token: 0x0600080F RID: 2063 RVA: 0x0003D870 File Offset: 0x0003C870
			public void Dispose()
			{
				this.Dispose(true);
				GC.SuppressFinalize(this);
			}

			// Token: 0x06000810 RID: 2064 RVA: 0x0003D880 File Offset: 0x0003C880
			protected override void Finalize()
			{
				this.Dispose(false);
				base.Finalize();
			}

			// Token: 0x04000674 RID: 1652
			private StreamWriter m_Stream;

			// Token: 0x04000675 RID: 1653
			private int m_ReferenceCount;

			// Token: 0x04000676 RID: 1654
			private object m_SyncObject;

			// Token: 0x04000677 RID: 1655
			private bool m_Disposed;
		}
	}
}
