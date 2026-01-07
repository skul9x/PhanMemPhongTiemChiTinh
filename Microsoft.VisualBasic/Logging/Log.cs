using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.Security.Permissions;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;

namespace Microsoft.VisualBasic.Logging
{
	/// <summary>
	///               Provides a property and methods for writing event and exception information to the application's log listeners.
	///           </summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x020000D7 RID: 215
	[HostProtection(SecurityAction.LinkDemand, Resources = HostProtectionResource.ExternalProcessMgmt)]
	public class Log
	{
		/// <summary>
		///               Initializes a new instance of the <see cref="T:Microsoft.VisualBasic.Logging.Log" /> class. 
		///           </summary>
		// Token: 0x06000812 RID: 2066 RVA: 0x0003D89C File Offset: 0x0003C89C
		public Log()
		{
			this.m_TraceSource = new Log.DefaultTraceSource("DefaultSource");
			if (!this.m_TraceSource.HasBeenConfigured)
			{
				this.InitializeWithDefaultsSinceNoConfigExists();
			}
			AppDomain.CurrentDomain.ProcessExit += this.CloseOnProcessExit;
		}

		/// <summary>
		///               Initializes a new instance of the <see cref="T:Microsoft.VisualBasic.Logging.Log" /> class. 
		///           </summary>
		/// <param name="name">
		///   <see cref="T:System.String" />. The name to give to the <see cref="P:Microsoft.VisualBasic.Logging.Log.TraceSource" /> property object.
		///           </param>
		// Token: 0x06000813 RID: 2067 RVA: 0x0003D8EC File Offset: 0x0003C8EC
		public Log(string name)
		{
			this.m_TraceSource = new Log.DefaultTraceSource(name);
			if (!this.m_TraceSource.HasBeenConfigured)
			{
				this.InitializeWithDefaultsSinceNoConfigExists();
			}
		}

		/// <summary>
		///               Writes a message to the application's log listeners.
		///           </summary>
		/// <param name="message">
		///               Required. The message to log. If <paramref name="message" /> is Nothing, an empty string is used.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" PathDiscovery="*AllFiles*" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x06000814 RID: 2068 RVA: 0x0003D914 File Offset: 0x0003C914
		public void WriteEntry(string message)
		{
			this.WriteEntry(message, TraceEventType.Information, this.TraceEventTypeToId(TraceEventType.Information));
		}

		/// <summary>
		///               Writes a message to the application's log listeners.
		///           </summary>
		/// <param name="message">
		///               Required. The message to log. If <paramref name="message" /> is Nothing, an empty string is used.
		///           </param>
		/// <param name="severity">
		///               The type of message. By default, TraceEventType.Information.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" PathDiscovery="*AllFiles*" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x06000815 RID: 2069 RVA: 0x0003D928 File Offset: 0x0003C928
		public void WriteEntry(string message, TraceEventType severity)
		{
			this.WriteEntry(message, severity, this.TraceEventTypeToId(severity));
		}

		/// <summary>
		///               Writes a message to the application's log listeners.
		///           </summary>
		/// <param name="message">
		///               Required. The message to log. If <paramref name="message" /> is Nothing, an empty string is used.
		///           </param>
		/// <param name="severity">
		///               The type of message. By default, TraceEventType.Information.
		///           </param>
		/// <param name="id">
		///               Message identifier, typically used for correlation. By default, related to <paramref name="entryType" /> as described in the table.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" PathDiscovery="*AllFiles*" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x06000816 RID: 2070 RVA: 0x0003D93C File Offset: 0x0003C93C
		public void WriteEntry(string message, TraceEventType severity, int id)
		{
			if (message == null)
			{
				message = "";
			}
			this.m_TraceSource.TraceEvent(severity, id, message);
		}

		/// <summary>
		///               Writes exception information to the application's log listeners.
		///           </summary>
		/// <param name="ex">
		///               Required. Exception to log.
		///           </param>
		// Token: 0x06000817 RID: 2071 RVA: 0x0003D958 File Offset: 0x0003C958
		public void WriteException(Exception ex)
		{
			this.WriteException(ex, TraceEventType.Error, "", this.TraceEventTypeToId(TraceEventType.Error));
		}

		/// <summary>
		///               Writes exception information to the application's log listeners.
		///           </summary>
		/// <param name="ex">
		///               Required. Exception to log.
		///           </param>
		/// <param name="severity">
		///               The type of message. By default, <see cref="F:System.Diagnostics.TraceEventType.Error" />.
		///           </param>
		/// <param name="additionalInfo">
		///               String to append to the message. By default, this is an empty string.
		///           </param>
		// Token: 0x06000818 RID: 2072 RVA: 0x0003D970 File Offset: 0x0003C970
		public void WriteException(Exception ex, TraceEventType severity, string additionalInfo)
		{
			this.WriteException(ex, severity, additionalInfo, this.TraceEventTypeToId(severity));
		}

		/// <summary>
		///               Writes exception information to the application's log listeners.
		///           </summary>
		/// <param name="ex">
		///               Required. Exception to log.
		///           </param>
		/// <param name="severity">
		///               The type of message. By default, <see cref="F:System.Diagnostics.TraceEventType.Error" />.
		///           </param>
		/// <param name="additionalInfo">
		///               String to append to the message. By default, this is an empty string.
		///           </param>
		/// <param name="id">
		///               Message identifier, typically used for correlation. By default, related to <paramref name="entryType" /> as described in the table in the Remarks section.
		///           </param>
		// Token: 0x06000819 RID: 2073 RVA: 0x0003D984 File Offset: 0x0003C984
		public void WriteException(Exception ex, TraceEventType severity, string additionalInfo, int id)
		{
			if (ex == null)
			{
				throw ExceptionUtils.GetArgumentNullException("ex");
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(ex.Message);
			if (Operators.CompareString(additionalInfo, "", false) != 0)
			{
				stringBuilder.Append(" ");
				stringBuilder.Append(additionalInfo);
			}
			this.m_TraceSource.TraceEvent(severity, id, stringBuilder.ToString());
		}

		/// <summary>
		///               Gets to the <see cref="T:System.Diagnostics.TraceSource" /> object that underlies the Log object.
		///           </summary>
		/// <returns>
		///               Returns the <see cref="T:System.Diagnostics.TraceSource" /> object that underlies the Log object.
		///           </returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x0600081A RID: 2074 RVA: 0x0003D9EC File Offset: 0x0003C9EC
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public TraceSource TraceSource
		{
			get
			{
				return this.m_TraceSource;
			}
		}

		/// <summary>
		///               Gets the file the <see cref="T:Microsoft.VisualBasic.Logging.FileLogTraceListener" /> object that underlies the Log object. 
		///           </summary>
		/// <returns>
		///               Returns the <see cref="T:Microsoft.VisualBasic.Logging.FileLogTraceListener" /> object that underlies the Log object.
		///           </returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x0600081B RID: 2075 RVA: 0x0003DA00 File Offset: 0x0003CA00
		public FileLogTraceListener DefaultFileLogWriter
		{
			get
			{
				return (FileLogTraceListener)this.TraceSource.Listeners["FileLog"];
			}
		}

		/// <summary>
		///               Creates a new <see cref="T:Microsoft.VisualBasic.Logging.FileLogTraceListener" /> object and adds it to the <see cref="P:System.Diagnostics.TraceSource.Listeners" /> collection.
		///           </summary>
		// Token: 0x0600081C RID: 2076 RVA: 0x0003DA28 File Offset: 0x0003CA28
		protected internal virtual void InitializeWithDefaultsSinceNoConfigExists()
		{
			this.m_TraceSource.Listeners.Add(new FileLogTraceListener("FileLog"));
			this.m_TraceSource.Switch.Level = SourceLevels.Information;
		}

		// Token: 0x0600081D RID: 2077 RVA: 0x0003DA58 File Offset: 0x0003CA58
		private void CloseOnProcessExit(object sender, EventArgs e)
		{
			AppDomain.CurrentDomain.ProcessExit -= this.CloseOnProcessExit;
			this.TraceSource.Close();
		}

		// Token: 0x0600081E RID: 2078 RVA: 0x0003DA7C File Offset: 0x0003CA7C
		private static Dictionary<TraceEventType, int> InitializeIDHash()
		{
			Dictionary<TraceEventType, int> dictionary = new Dictionary<TraceEventType, int>(10);
			Dictionary<TraceEventType, int> dictionary2 = dictionary;
			dictionary2.Add(TraceEventType.Information, 0);
			dictionary2.Add(TraceEventType.Warning, 1);
			dictionary2.Add(TraceEventType.Error, 2);
			dictionary2.Add(TraceEventType.Critical, 3);
			dictionary2.Add(TraceEventType.Start, 4);
			dictionary2.Add(TraceEventType.Stop, 5);
			dictionary2.Add(TraceEventType.Suspend, 6);
			dictionary2.Add(TraceEventType.Resume, 7);
			dictionary2.Add(TraceEventType.Verbose, 8);
			dictionary2.Add(TraceEventType.Transfer, 9);
			return dictionary;
		}

		// Token: 0x0600081F RID: 2079 RVA: 0x0003DAFC File Offset: 0x0003CAFC
		private int TraceEventTypeToId(TraceEventType traceEventValue)
		{
			if (Log.m_IdHash.ContainsKey(traceEventValue))
			{
				return Log.m_IdHash[traceEventValue];
			}
			return 0;
		}

		// Token: 0x04000678 RID: 1656
		private Log.DefaultTraceSource m_TraceSource;

		// Token: 0x04000679 RID: 1657
		private static Dictionary<TraceEventType, int> m_IdHash = Log.InitializeIDHash();

		// Token: 0x0400067A RID: 1658
		private const string WINAPP_SOURCE_NAME = "DefaultSource";

		// Token: 0x0400067B RID: 1659
		private const string DEFAULT_FILE_LOG_TRACE_LISTENER_NAME = "FileLog";

		// Token: 0x020000D9 RID: 217
		internal sealed class DefaultTraceSource : TraceSource
		{
			// Token: 0x06000823 RID: 2083 RVA: 0x0003DB24 File Offset: 0x0003CB24
			public DefaultTraceSource(string name) : base(name)
			{
			}

			// Token: 0x170000D3 RID: 211
			// (get) Token: 0x06000824 RID: 2084 RVA: 0x0003DB30 File Offset: 0x0003CB30
			public bool HasBeenConfigured
			{
				get
				{
					if (this.listenerAttributes == null)
					{
						this.listenerAttributes = this.Attributes;
					}
					return this.m_HasBeenInitializedFromConfigFile;
				}
			}

			// Token: 0x06000825 RID: 2085 RVA: 0x0003DB58 File Offset: 0x0003CB58
			protected override string[] GetSupportedAttributes()
			{
				this.m_HasBeenInitializedFromConfigFile = true;
				return base.GetSupportedAttributes();
			}

			// Token: 0x0400067C RID: 1660
			private bool m_HasBeenInitializedFromConfigFile;

			// Token: 0x0400067D RID: 1661
			private StringDictionary listenerAttributes;
		}
	}
}
