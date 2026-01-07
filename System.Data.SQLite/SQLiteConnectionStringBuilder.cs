using System;
using System.Collections;
using System.ComponentModel;
using System.Data.Common;
using System.Globalization;
using System.Reflection;

namespace System.Data.SQLite
{
	// Token: 0x02000022 RID: 34
	[DefaultProperty("DataSource")]
	[DefaultMember("Item")]
	public sealed class SQLiteConnectionStringBuilder : DbConnectionStringBuilder
	{
		// Token: 0x06000199 RID: 409 RVA: 0x000AFFBC File Offset: 0x000AB3BC
		public SQLiteConnectionStringBuilder()
		{
			this.Initialize(null);
		}

		// Token: 0x0600019A RID: 410 RVA: 0x000AFFCB File Offset: 0x000AB3CB
		public SQLiteConnectionStringBuilder(string connectionString)
		{
			this.Initialize(connectionString);
		}

		// Token: 0x0600019B RID: 411 RVA: 0x000AFFDC File Offset: 0x000AB3DC
		private void Initialize(string cnnString)
		{
			this._properties = new Hashtable();
			try
			{
				base.GetProperties(this._properties);
			}
			catch (NotImplementedException)
			{
				this.FallbackGetProperties(this._properties);
			}
			if (!string.IsNullOrEmpty(cnnString))
			{
				base.ConnectionString = cnnString;
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x0600019C RID: 412 RVA: 0x000B0030 File Offset: 0x000AB430
		// (set) Token: 0x0600019D RID: 413 RVA: 0x000B0056 File Offset: 0x000AB456
		[Browsable(true)]
		[DefaultValue(3)]
		public int Version
		{
			get
			{
				object value;
				this.TryGetValue("version", out value);
				return Convert.ToInt32(value, CultureInfo.CurrentCulture);
			}
			set
			{
				if (value != 3)
				{
					throw new NotSupportedException();
				}
				this["version"] = value;
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x0600019E RID: 414 RVA: 0x000B0074 File Offset: 0x000AB474
		// (set) Token: 0x0600019F RID: 415 RVA: 0x000B00B8 File Offset: 0x000AB4B8
		[Browsable(true)]
		[DefaultValue(SynchronizationModes.Normal)]
		[DisplayName("Synchronous")]
		public SynchronizationModes SyncMode
		{
			get
			{
				object obj;
				this.TryGetValue("synchronous", out obj);
				if (obj is string)
				{
					return (SynchronizationModes)TypeDescriptor.GetConverter(typeof(SynchronizationModes)).ConvertFrom(obj);
				}
				return (SynchronizationModes)obj;
			}
			set
			{
				this["synchronous"] = value;
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x060001A0 RID: 416 RVA: 0x000B00CC File Offset: 0x000AB4CC
		// (set) Token: 0x060001A1 RID: 417 RVA: 0x000B00ED File Offset: 0x000AB4ED
		[Browsable(true)]
		[DefaultValue(false)]
		public bool UseUTF16Encoding
		{
			get
			{
				object source;
				this.TryGetValue("useutf16encoding", out source);
				return SQLiteConvert.ToBoolean(source);
			}
			set
			{
				this["useutf16encoding"] = value;
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x060001A2 RID: 418 RVA: 0x000B0100 File Offset: 0x000AB500
		// (set) Token: 0x060001A3 RID: 419 RVA: 0x000B0121 File Offset: 0x000AB521
		[DefaultValue(false)]
		[Browsable(true)]
		public bool Pooling
		{
			get
			{
				object source;
				this.TryGetValue("pooling", out source);
				return SQLiteConvert.ToBoolean(source);
			}
			set
			{
				this["pooling"] = value;
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x060001A4 RID: 420 RVA: 0x000B0134 File Offset: 0x000AB534
		// (set) Token: 0x060001A5 RID: 421 RVA: 0x000B0155 File Offset: 0x000AB555
		[Browsable(true)]
		[DefaultValue(true)]
		public bool BinaryGUID
		{
			get
			{
				object source;
				this.TryGetValue("binaryguid", out source);
				return SQLiteConvert.ToBoolean(source);
			}
			set
			{
				this["binaryguid"] = value;
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x060001A6 RID: 422 RVA: 0x000B0168 File Offset: 0x000AB568
		// (set) Token: 0x060001A7 RID: 423 RVA: 0x000B0189 File Offset: 0x000AB589
		[DisplayName("Data Source")]
		[Browsable(true)]
		[DefaultValue("")]
		public string DataSource
		{
			get
			{
				object obj;
				this.TryGetValue("data source", out obj);
				return obj.ToString();
			}
			set
			{
				this["data source"] = value;
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x060001A8 RID: 424 RVA: 0x000B0198 File Offset: 0x000AB598
		// (set) Token: 0x060001A9 RID: 425 RVA: 0x000B01B9 File Offset: 0x000AB5B9
		[Browsable(false)]
		public string Uri
		{
			get
			{
				object obj;
				this.TryGetValue("uri", out obj);
				return obj.ToString();
			}
			set
			{
				this["uri"] = value;
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060001AA RID: 426 RVA: 0x000B01C8 File Offset: 0x000AB5C8
		// (set) Token: 0x060001AB RID: 427 RVA: 0x000B01EE File Offset: 0x000AB5EE
		[DefaultValue(30)]
		[Browsable(true)]
		[DisplayName("Default Timeout")]
		public int DefaultTimeout
		{
			get
			{
				object value;
				this.TryGetValue("default timeout", out value);
				return Convert.ToInt32(value, CultureInfo.CurrentCulture);
			}
			set
			{
				this["default timeout"] = value;
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060001AC RID: 428 RVA: 0x000B0204 File Offset: 0x000AB604
		// (set) Token: 0x060001AD RID: 429 RVA: 0x000B0225 File Offset: 0x000AB625
		[Browsable(true)]
		[DefaultValue(true)]
		public bool Enlist
		{
			get
			{
				object source;
				this.TryGetValue("enlist", out source);
				return SQLiteConvert.ToBoolean(source);
			}
			set
			{
				this["enlist"] = value;
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060001AE RID: 430 RVA: 0x000B0238 File Offset: 0x000AB638
		// (set) Token: 0x060001AF RID: 431 RVA: 0x000B0259 File Offset: 0x000AB659
		[DefaultValue(false)]
		[Browsable(true)]
		public bool FailIfMissing
		{
			get
			{
				object source;
				this.TryGetValue("failifmissing", out source);
				return SQLiteConvert.ToBoolean(source);
			}
			set
			{
				this["failifmissing"] = value;
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060001B0 RID: 432 RVA: 0x000B026C File Offset: 0x000AB66C
		// (set) Token: 0x060001B1 RID: 433 RVA: 0x000B028D File Offset: 0x000AB68D
		[DisplayName("Legacy Format")]
		[DefaultValue(false)]
		[Browsable(true)]
		public bool LegacyFormat
		{
			get
			{
				object source;
				this.TryGetValue("legacy format", out source);
				return SQLiteConvert.ToBoolean(source);
			}
			set
			{
				this["legacy format"] = value;
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060001B2 RID: 434 RVA: 0x000B02A0 File Offset: 0x000AB6A0
		// (set) Token: 0x060001B3 RID: 435 RVA: 0x000B02C1 File Offset: 0x000AB6C1
		[DefaultValue(false)]
		[DisplayName("Read Only")]
		[Browsable(true)]
		public bool ReadOnly
		{
			get
			{
				object source;
				this.TryGetValue("read only", out source);
				return SQLiteConvert.ToBoolean(source);
			}
			set
			{
				this["read only"] = value;
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060001B4 RID: 436 RVA: 0x000B02D4 File Offset: 0x000AB6D4
		// (set) Token: 0x060001B5 RID: 437 RVA: 0x000B02F5 File Offset: 0x000AB6F5
		[DefaultValue("")]
		[PasswordPropertyText(true)]
		[Browsable(true)]
		public string Password
		{
			get
			{
				object obj;
				this.TryGetValue("password", out obj);
				return obj.ToString();
			}
			set
			{
				this["password"] = value;
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x060001B6 RID: 438 RVA: 0x000B0304 File Offset: 0x000AB704
		// (set) Token: 0x060001B7 RID: 439 RVA: 0x000B032A File Offset: 0x000AB72A
		[DisplayName("Page Size")]
		[DefaultValue(1024)]
		[Browsable(true)]
		public int PageSize
		{
			get
			{
				object value;
				this.TryGetValue("page size", out value);
				return Convert.ToInt32(value, CultureInfo.CurrentCulture);
			}
			set
			{
				this["page size"] = value;
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x060001B8 RID: 440 RVA: 0x000B0340 File Offset: 0x000AB740
		// (set) Token: 0x060001B9 RID: 441 RVA: 0x000B0366 File Offset: 0x000AB766
		[Browsable(true)]
		[DefaultValue(0)]
		[DisplayName("Max Page Count")]
		public int MaxPageCount
		{
			get
			{
				object value;
				this.TryGetValue("max page count", out value);
				return Convert.ToInt32(value, CultureInfo.CurrentCulture);
			}
			set
			{
				this["max page count"] = value;
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x060001BA RID: 442 RVA: 0x000B037C File Offset: 0x000AB77C
		// (set) Token: 0x060001BB RID: 443 RVA: 0x000B03A2 File Offset: 0x000AB7A2
		[DisplayName("Cache Size")]
		[DefaultValue(2000)]
		[Browsable(true)]
		public int CacheSize
		{
			get
			{
				object value;
				this.TryGetValue("cache size", out value);
				return Convert.ToInt32(value, CultureInfo.CurrentCulture);
			}
			set
			{
				this["cache size"] = value;
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x060001BC RID: 444 RVA: 0x000B03B8 File Offset: 0x000AB7B8
		// (set) Token: 0x060001BD RID: 445 RVA: 0x000B03FC File Offset: 0x000AB7FC
		[DefaultValue(SQLiteDateFormats.ISO8601)]
		[Browsable(true)]
		public SQLiteDateFormats DateTimeFormat
		{
			get
			{
				object obj;
				this.TryGetValue("datetimeformat", out obj);
				if (obj is string)
				{
					return (SQLiteDateFormats)TypeDescriptor.GetConverter(typeof(SQLiteDateFormats)).ConvertFrom(obj);
				}
				return (SQLiteDateFormats)obj;
			}
			set
			{
				this["datetimeformat"] = value;
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x060001BE RID: 446 RVA: 0x000B0410 File Offset: 0x000AB810
		// (set) Token: 0x060001BF RID: 447 RVA: 0x000B0454 File Offset: 0x000AB854
		[DefaultValue(SQLiteJournalModeEnum.Delete)]
		[DisplayName("Journal Mode")]
		[Browsable(true)]
		public SQLiteJournalModeEnum JournalMode
		{
			get
			{
				object obj;
				this.TryGetValue("journal mode", out obj);
				if (obj is string)
				{
					return (SQLiteJournalModeEnum)TypeDescriptor.GetConverter(typeof(SQLiteJournalModeEnum)).ConvertFrom(obj);
				}
				return (SQLiteJournalModeEnum)obj;
			}
			set
			{
				this["journal mode"] = value;
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x060001C0 RID: 448 RVA: 0x000B0468 File Offset: 0x000AB868
		// (set) Token: 0x060001C1 RID: 449 RVA: 0x000B04AC File Offset: 0x000AB8AC
		[DisplayName("Default Isolation Level")]
		[Browsable(true)]
		[DefaultValue(IsolationLevel.Serializable)]
		public IsolationLevel DefaultIsolationLevel
		{
			get
			{
				object obj;
				this.TryGetValue("default isolationlevel", out obj);
				if (obj is string)
				{
					return (IsolationLevel)TypeDescriptor.GetConverter(typeof(IsolationLevel)).ConvertFrom(obj);
				}
				return (IsolationLevel)obj;
			}
			set
			{
				this["default isolationlevel"] = value;
			}
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x000B04C0 File Offset: 0x000AB8C0
		public override bool TryGetValue(string keyword, out object value)
		{
			bool flag = base.TryGetValue(keyword, out value);
			if (!this._properties.ContainsKey(keyword))
			{
				return flag;
			}
			PropertyDescriptor propertyDescriptor = this._properties[keyword] as PropertyDescriptor;
			if (propertyDescriptor == null)
			{
				return flag;
			}
			if (flag)
			{
				if (propertyDescriptor.PropertyType == typeof(bool))
				{
					value = SQLiteConvert.ToBoolean(value);
				}
				else
				{
					value = TypeDescriptor.GetConverter(propertyDescriptor.PropertyType).ConvertFrom(value);
				}
			}
			else
			{
				DefaultValueAttribute defaultValueAttribute = propertyDescriptor.Attributes[typeof(DefaultValueAttribute)] as DefaultValueAttribute;
				if (defaultValueAttribute != null)
				{
					value = defaultValueAttribute.Value;
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x060001C3 RID: 451 RVA: 0x000B0564 File Offset: 0x000AB964
		private void FallbackGetProperties(Hashtable propertyList)
		{
			foreach (object obj in TypeDescriptor.GetProperties(this, true))
			{
				PropertyDescriptor propertyDescriptor = (PropertyDescriptor)obj;
				if (propertyDescriptor.Name != "ConnectionString" && !propertyList.ContainsKey(propertyDescriptor.DisplayName))
				{
					propertyList.Add(propertyDescriptor.DisplayName, propertyDescriptor);
				}
			}
		}

		// Token: 0x0400009C RID: 156
		private Hashtable _properties;
	}
}
