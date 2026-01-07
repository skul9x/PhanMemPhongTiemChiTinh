using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization;
using System.Security;
using System.Security.Permissions;
using System.Security.Principal;
using System.Threading;
using log4net.Repository;
using log4net.Util;

namespace log4net.Core
{
	// Token: 0x0200008B RID: 139
	[Serializable]
	public class LoggingEvent : ISerializable
	{
		// Token: 0x0600038E RID: 910 RVA: 0x0000B8FC File Offset: 0x0000A8FC
		public LoggingEvent(Type callerStackBoundaryDeclaringType, ILoggerRepository repository, string loggerName, Level level, object message, Exception exception)
		{
			this.m_callerStackBoundaryDeclaringType = callerStackBoundaryDeclaringType;
			this.m_message = message;
			this.m_repository = repository;
			this.m_thrownException = exception;
			this.m_data.LoggerName = loggerName;
			this.m_data.Level = level;
			this.m_data.TimeStamp = DateTime.Now;
		}

		// Token: 0x0600038F RID: 911 RVA: 0x0000B95D File Offset: 0x0000A95D
		public LoggingEvent(Type callerStackBoundaryDeclaringType, ILoggerRepository repository, LoggingEventData data, FixFlags fixedData)
		{
			this.m_callerStackBoundaryDeclaringType = callerStackBoundaryDeclaringType;
			this.m_repository = repository;
			this.m_data = data;
			this.m_fixFlags = fixedData;
		}

		// Token: 0x06000390 RID: 912 RVA: 0x0000B989 File Offset: 0x0000A989
		public LoggingEvent(Type callerStackBoundaryDeclaringType, ILoggerRepository repository, LoggingEventData data) : this(callerStackBoundaryDeclaringType, repository, data, FixFlags.All)
		{
		}

		// Token: 0x06000391 RID: 913 RVA: 0x0000B999 File Offset: 0x0000A999
		public LoggingEvent(LoggingEventData data) : this(null, null, data)
		{
		}

		// Token: 0x06000392 RID: 914 RVA: 0x0000B9A4 File Offset: 0x0000A9A4
		protected LoggingEvent(SerializationInfo info, StreamingContext context)
		{
			this.m_data.LoggerName = info.GetString("LoggerName");
			this.m_data.Level = (Level)info.GetValue("Level", typeof(Level));
			this.m_data.Message = info.GetString("Message");
			this.m_data.ThreadName = info.GetString("ThreadName");
			this.m_data.TimeStamp = info.GetDateTime("TimeStamp");
			this.m_data.LocationInfo = (LocationInfo)info.GetValue("LocationInfo", typeof(LocationInfo));
			this.m_data.UserName = info.GetString("UserName");
			this.m_data.ExceptionString = info.GetString("ExceptionString");
			this.m_data.Properties = (PropertiesDictionary)info.GetValue("Properties", typeof(PropertiesDictionary));
			this.m_data.Domain = info.GetString("Domain");
			this.m_data.Identity = info.GetString("Identity");
			this.m_fixFlags = FixFlags.All;
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x06000393 RID: 915 RVA: 0x0000BAE8 File Offset: 0x0000AAE8
		public static DateTime StartTime
		{
			get
			{
				return SystemInfo.ProcessStartTime;
			}
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x06000394 RID: 916 RVA: 0x0000BAEF File Offset: 0x0000AAEF
		public Level Level
		{
			get
			{
				return this.m_data.Level;
			}
		}

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x06000395 RID: 917 RVA: 0x0000BAFC File Offset: 0x0000AAFC
		public DateTime TimeStamp
		{
			get
			{
				return this.m_data.TimeStamp;
			}
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x06000396 RID: 918 RVA: 0x0000BB09 File Offset: 0x0000AB09
		public string LoggerName
		{
			get
			{
				return this.m_data.LoggerName;
			}
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x06000397 RID: 919 RVA: 0x0000BB16 File Offset: 0x0000AB16
		public LocationInfo LocationInformation
		{
			get
			{
				if (this.m_data.LocationInfo == null && this.m_cacheUpdatable)
				{
					this.m_data.LocationInfo = new LocationInfo(this.m_callerStackBoundaryDeclaringType);
				}
				return this.m_data.LocationInfo;
			}
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x06000398 RID: 920 RVA: 0x0000BB4E File Offset: 0x0000AB4E
		public object MessageObject
		{
			get
			{
				return this.m_message;
			}
		}

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x06000399 RID: 921 RVA: 0x0000BB56 File Offset: 0x0000AB56
		public Exception ExceptionObject
		{
			get
			{
				return this.m_thrownException;
			}
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x0600039A RID: 922 RVA: 0x0000BB5E File Offset: 0x0000AB5E
		public ILoggerRepository Repository
		{
			get
			{
				return this.m_repository;
			}
		}

		// Token: 0x0600039B RID: 923 RVA: 0x0000BB66 File Offset: 0x0000AB66
		internal void EnsureRepository(ILoggerRepository repository)
		{
			if (repository != null)
			{
				this.m_repository = repository;
			}
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x0600039C RID: 924 RVA: 0x0000BB74 File Offset: 0x0000AB74
		public string RenderedMessage
		{
			get
			{
				if (this.m_data.Message == null && this.m_cacheUpdatable)
				{
					if (this.m_message == null)
					{
						this.m_data.Message = "";
					}
					else if (this.m_message is string)
					{
						this.m_data.Message = (this.m_message as string);
					}
					else if (this.m_repository != null)
					{
						this.m_data.Message = this.m_repository.RendererMap.FindAndRender(this.m_message);
					}
					else
					{
						this.m_data.Message = this.m_message.ToString();
					}
				}
				return this.m_data.Message;
			}
		}

		// Token: 0x0600039D RID: 925 RVA: 0x0000BC28 File Offset: 0x0000AC28
		public void WriteRenderedMessage(TextWriter writer)
		{
			if (this.m_data.Message != null)
			{
				writer.Write(this.m_data.Message);
				return;
			}
			if (this.m_message != null)
			{
				if (this.m_message is string)
				{
					writer.Write(this.m_message as string);
					return;
				}
				if (this.m_repository != null)
				{
					this.m_repository.RendererMap.FindAndRender(this.m_message, writer);
					return;
				}
				writer.Write(this.m_message.ToString());
			}
		}

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x0600039E RID: 926 RVA: 0x0000BCAC File Offset: 0x0000ACAC
		public string ThreadName
		{
			get
			{
				if (this.m_data.ThreadName == null && this.m_cacheUpdatable)
				{
					this.m_data.ThreadName = Thread.CurrentThread.Name;
					if (this.m_data.ThreadName != null)
					{
						if (this.m_data.ThreadName.Length != 0)
						{
							goto IL_9D;
						}
					}
					try
					{
						this.m_data.ThreadName = SystemInfo.CurrentThreadId.ToString(NumberFormatInfo.InvariantInfo);
					}
					catch (SecurityException)
					{
						LogLog.Debug("LoggingEvent: Security exception while trying to get current thread ID. Error Ignored. Empty thread name.");
						this.m_data.ThreadName = Thread.CurrentThread.GetHashCode().ToString(CultureInfo.InvariantCulture);
					}
				}
				IL_9D:
				return this.m_data.ThreadName;
			}
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x0600039F RID: 927 RVA: 0x0000BD74 File Offset: 0x0000AD74
		public string UserName
		{
			get
			{
				if (this.m_data.UserName == null && this.m_cacheUpdatable)
				{
					try
					{
						WindowsIdentity current = WindowsIdentity.GetCurrent();
						if (current != null && current.Name != null)
						{
							this.m_data.UserName = current.Name;
						}
						else
						{
							this.m_data.UserName = "";
						}
					}
					catch (SecurityException)
					{
						LogLog.Debug("LoggingEvent: Security exception while trying to get current windows identity. Error Ignored. Empty user name.");
						this.m_data.UserName = "";
					}
				}
				return this.m_data.UserName;
			}
		}

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x060003A0 RID: 928 RVA: 0x0000BE04 File Offset: 0x0000AE04
		public string Identity
		{
			get
			{
				if (this.m_data.Identity == null && this.m_cacheUpdatable)
				{
					try
					{
						if (Thread.CurrentPrincipal != null && Thread.CurrentPrincipal.Identity != null && Thread.CurrentPrincipal.Identity.Name != null)
						{
							this.m_data.Identity = Thread.CurrentPrincipal.Identity.Name;
						}
						else
						{
							this.m_data.Identity = "";
						}
					}
					catch (SecurityException)
					{
						LogLog.Debug("LoggingEvent: Security exception while trying to get current thread principal. Error Ignored. Empty identity name.");
						this.m_data.Identity = "";
					}
				}
				return this.m_data.Identity;
			}
		}

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x060003A1 RID: 929 RVA: 0x0000BEB0 File Offset: 0x0000AEB0
		public string Domain
		{
			get
			{
				if (this.m_data.Domain == null && this.m_cacheUpdatable)
				{
					this.m_data.Domain = SystemInfo.ApplicationFriendlyName;
				}
				return this.m_data.Domain;
			}
		}

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x060003A2 RID: 930 RVA: 0x0000BEE2 File Offset: 0x0000AEE2
		public PropertiesDictionary Properties
		{
			get
			{
				if (this.m_data.Properties != null)
				{
					return this.m_data.Properties;
				}
				if (this.m_eventProperties == null)
				{
					this.m_eventProperties = new PropertiesDictionary();
				}
				return this.m_eventProperties;
			}
		}

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x060003A3 RID: 931 RVA: 0x0000BF16 File Offset: 0x0000AF16
		// (set) Token: 0x060003A4 RID: 932 RVA: 0x0000BF1E File Offset: 0x0000AF1E
		public FixFlags Fix
		{
			get
			{
				return this.m_fixFlags;
			}
			set
			{
				this.FixVolatileData(value);
			}
		}

		// Token: 0x060003A5 RID: 933 RVA: 0x0000BF28 File Offset: 0x0000AF28
		[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
		public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.AddValue("LoggerName", this.m_data.LoggerName);
			info.AddValue("Level", this.m_data.Level);
			info.AddValue("Message", this.m_data.Message);
			info.AddValue("ThreadName", this.m_data.ThreadName);
			info.AddValue("TimeStamp", this.m_data.TimeStamp);
			info.AddValue("LocationInfo", this.m_data.LocationInfo);
			info.AddValue("UserName", this.m_data.UserName);
			info.AddValue("ExceptionString", this.m_data.ExceptionString);
			info.AddValue("Properties", this.m_data.Properties);
			info.AddValue("Domain", this.m_data.Domain);
			info.AddValue("Identity", this.m_data.Identity);
		}

		// Token: 0x060003A6 RID: 934 RVA: 0x0000C027 File Offset: 0x0000B027
		public LoggingEventData GetLoggingEventData()
		{
			return this.GetLoggingEventData(FixFlags.Partial);
		}

		// Token: 0x060003A7 RID: 935 RVA: 0x0000C034 File Offset: 0x0000B034
		public LoggingEventData GetLoggingEventData(FixFlags fixFlags)
		{
			this.Fix = fixFlags;
			return this.m_data;
		}

		// Token: 0x060003A8 RID: 936 RVA: 0x0000C043 File Offset: 0x0000B043
		[Obsolete("Use GetExceptionString instead")]
		public string GetExceptionStrRep()
		{
			return this.GetExceptionString();
		}

		// Token: 0x060003A9 RID: 937 RVA: 0x0000C04C File Offset: 0x0000B04C
		public string GetExceptionString()
		{
			if (this.m_data.ExceptionString == null && this.m_cacheUpdatable)
			{
				if (this.m_thrownException != null)
				{
					if (this.m_repository != null)
					{
						this.m_data.ExceptionString = this.m_repository.RendererMap.FindAndRender(this.m_thrownException);
					}
					else
					{
						this.m_data.ExceptionString = this.m_thrownException.ToString();
					}
				}
				else
				{
					this.m_data.ExceptionString = "";
				}
			}
			return this.m_data.ExceptionString;
		}

		// Token: 0x060003AA RID: 938 RVA: 0x0000C0D4 File Offset: 0x0000B0D4
		[Obsolete("Use Fix property")]
		public void FixVolatileData()
		{
			this.Fix = FixFlags.All;
		}

		// Token: 0x060003AB RID: 939 RVA: 0x0000C0E1 File Offset: 0x0000B0E1
		[Obsolete("Use Fix property")]
		public void FixVolatileData(bool fastButLoose)
		{
			if (fastButLoose)
			{
				this.Fix = FixFlags.Partial;
				return;
			}
			this.Fix = FixFlags.All;
		}

		// Token: 0x060003AC RID: 940 RVA: 0x0000C100 File Offset: 0x0000B100
		protected void FixVolatileData(FixFlags flags)
		{
			this.m_cacheUpdatable = true;
			FixFlags fixFlags = (flags ^ this.m_fixFlags) & flags;
			if (fixFlags > FixFlags.None)
			{
				if ((fixFlags & FixFlags.Message) != FixFlags.None)
				{
					object obj = this.RenderedMessage;
					this.m_fixFlags |= FixFlags.Message;
				}
				if ((fixFlags & FixFlags.ThreadName) != FixFlags.None)
				{
					object obj = this.ThreadName;
					this.m_fixFlags |= FixFlags.ThreadName;
				}
				if ((fixFlags & FixFlags.LocationInfo) != FixFlags.None)
				{
					object obj = this.LocationInformation;
					this.m_fixFlags |= FixFlags.LocationInfo;
				}
				if ((fixFlags & FixFlags.UserName) != FixFlags.None)
				{
					object obj = this.UserName;
					this.m_fixFlags |= FixFlags.UserName;
				}
				if ((fixFlags & FixFlags.Domain) != FixFlags.None)
				{
					object obj = this.Domain;
					this.m_fixFlags |= FixFlags.Domain;
				}
				if ((fixFlags & FixFlags.Identity) != FixFlags.None)
				{
					object obj = this.Identity;
					this.m_fixFlags |= FixFlags.Identity;
				}
				if ((fixFlags & FixFlags.Exception) != FixFlags.None)
				{
					object obj = this.GetExceptionString();
					this.m_fixFlags |= FixFlags.Exception;
				}
				if ((fixFlags & FixFlags.Properties) != FixFlags.None)
				{
					this.CacheProperties();
					this.m_fixFlags |= FixFlags.Properties;
				}
			}
			this.m_cacheUpdatable = false;
		}

		// Token: 0x060003AD RID: 941 RVA: 0x0000C220 File Offset: 0x0000B220
		private void CreateCompositeProperties()
		{
			this.m_compositeProperties = new CompositeProperties();
			if (this.m_eventProperties != null)
			{
				this.m_compositeProperties.Add(this.m_eventProperties);
			}
			PropertiesDictionary properties = LogicalThreadContext.Properties.GetProperties(false);
			if (properties != null)
			{
				this.m_compositeProperties.Add(properties);
			}
			PropertiesDictionary properties2 = ThreadContext.Properties.GetProperties(false);
			if (properties2 != null)
			{
				this.m_compositeProperties.Add(properties2);
			}
			this.m_compositeProperties.Add(GlobalContext.Properties.GetReadOnlyProperties());
		}

		// Token: 0x060003AE RID: 942 RVA: 0x0000C29C File Offset: 0x0000B29C
		private void CacheProperties()
		{
			if (this.m_data.Properties == null && this.m_cacheUpdatable)
			{
				if (this.m_compositeProperties == null)
				{
					this.CreateCompositeProperties();
				}
				PropertiesDictionary propertiesDictionary = this.m_compositeProperties.Flatten();
				PropertiesDictionary propertiesDictionary2 = new PropertiesDictionary();
				foreach (object obj in ((IEnumerable)propertiesDictionary))
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					string text = dictionaryEntry.Key as string;
					if (text != null)
					{
						object obj2 = dictionaryEntry.Value;
						IFixingRequired fixingRequired = obj2 as IFixingRequired;
						if (fixingRequired != null)
						{
							obj2 = fixingRequired.GetFixedObject();
						}
						if (obj2 != null)
						{
							propertiesDictionary2[text] = obj2;
						}
					}
				}
				this.m_data.Properties = propertiesDictionary2;
			}
		}

		// Token: 0x060003AF RID: 943 RVA: 0x0000C374 File Offset: 0x0000B374
		public object LookupProperty(string key)
		{
			if (this.m_data.Properties != null)
			{
				return this.m_data.Properties[key];
			}
			if (this.m_compositeProperties == null)
			{
				this.CreateCompositeProperties();
			}
			return this.m_compositeProperties[key];
		}

		// Token: 0x060003B0 RID: 944 RVA: 0x0000C3AF File Offset: 0x0000B3AF
		public PropertiesDictionary GetProperties()
		{
			if (this.m_data.Properties != null)
			{
				return this.m_data.Properties;
			}
			if (this.m_compositeProperties == null)
			{
				this.CreateCompositeProperties();
			}
			return this.m_compositeProperties.Flatten();
		}

		// Token: 0x0400014A RID: 330
		public const string HostNameProperty = "log4net:HostName";

		// Token: 0x0400014B RID: 331
		public const string IdentityProperty = "log4net:Identity";

		// Token: 0x0400014C RID: 332
		public const string UserNameProperty = "log4net:UserName";

		// Token: 0x0400014D RID: 333
		private LoggingEventData m_data;

		// Token: 0x0400014E RID: 334
		private CompositeProperties m_compositeProperties;

		// Token: 0x0400014F RID: 335
		private PropertiesDictionary m_eventProperties;

		// Token: 0x04000150 RID: 336
		private readonly Type m_callerStackBoundaryDeclaringType;

		// Token: 0x04000151 RID: 337
		private readonly object m_message;

		// Token: 0x04000152 RID: 338
		private readonly Exception m_thrownException;

		// Token: 0x04000153 RID: 339
		private ILoggerRepository m_repository;

		// Token: 0x04000154 RID: 340
		private FixFlags m_fixFlags;

		// Token: 0x04000155 RID: 341
		private bool m_cacheUpdatable = true;
	}
}
