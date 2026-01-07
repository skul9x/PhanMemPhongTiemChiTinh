using System;
using System.Collections;
using System.Collections.Specialized;
using System.Runtime.Serialization;
using System.Text;

namespace Castle.MicroKernel.SubSystems.Naming
{
	// Token: 0x02000081 RID: 129
	[Serializable]
	public class ComponentName : ISerializable
	{
		// Token: 0x0600027C RID: 636 RVA: 0x000098E0 File Offset: 0x000088E0
		public ComponentName(string name)
		{
			this.Setup(name);
		}

		// Token: 0x0600027D RID: 637 RVA: 0x000098FA File Offset: 0x000088FA
		public ComponentName(string service, string properties)
		{
			this.SetupService(service);
			this.SetupProperties(properties);
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x0600027E RID: 638 RVA: 0x0000991B File Offset: 0x0000891B
		internal IDictionary Properties
		{
			get
			{
				return this.internalproperties;
			}
		}

		// Token: 0x0600027F RID: 639 RVA: 0x00009924 File Offset: 0x00008924
		public ComponentName(SerializationInfo info, StreamingContext context)
		{
			string @string = info.GetString("service");
			string string2 = info.GetString("props");
			this.SetupService(@string);
			if (string2 != string.Empty)
			{
				this.SetupProperties(string2);
			}
		}

		// Token: 0x06000280 RID: 640 RVA: 0x00009978 File Offset: 0x00008978
		protected virtual void Setup(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (name.IndexOf(':') != -1)
			{
				string[] array = name.Split(new char[]
				{
					':'
				});
				this.SetupService(array[0]);
				this.SetupProperties(array[1]);
				return;
			}
			this.SetupService(name);
			this.SetupProperties(string.Empty);
		}

		// Token: 0x06000281 RID: 641 RVA: 0x000099D7 File Offset: 0x000089D7
		protected virtual void SetupService(string service)
		{
			if (service == null)
			{
				throw new ArgumentNullException("service");
			}
			this.internalService = service;
		}

		// Token: 0x06000282 RID: 642 RVA: 0x000099F0 File Offset: 0x000089F0
		protected virtual void SetupProperties(string properties)
		{
			if (properties == null)
			{
				throw new ArgumentNullException("properties");
			}
			if (properties.Equals("*"))
			{
				this.internalliteralProperties = "*";
				this.allProperties = true;
				return;
			}
			if (properties == string.Empty)
			{
				this.internalliteralProperties = "";
				this.SetupProperties(new HybridDictionary(true));
				return;
			}
			string[] array = properties.Split(new char[]
			{
				','
			});
			HybridDictionary hybridDictionary = new HybridDictionary(true);
			foreach (string text in array)
			{
				if (text.IndexOf('=') == -1)
				{
					throw new ArgumentException("Invalid properties.");
				}
				string[] array3 = text.Split(new char[]
				{
					'='
				});
				string key = array3[0];
				string value = array3[1];
				hybridDictionary.Add(key, value);
			}
			this.SetupProperties(hybridDictionary);
		}

		// Token: 0x06000283 RID: 643 RVA: 0x00009AD4 File Offset: 0x00008AD4
		protected virtual void SetupProperties(IDictionary properties)
		{
			this.internalproperties = new HybridDictionary(true);
			StringBuilder stringBuilder = new StringBuilder();
			foreach (object obj in properties)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				if (stringBuilder.Length != 0)
				{
					stringBuilder.Append(",");
				}
				string text = null;
				try
				{
					text = (string)dictionaryEntry.Key;
				}
				catch (InvalidCastException)
				{
					throw new ApplicationException("Key is not a String.");
				}
				string text2 = null;
				try
				{
					text2 = (string)dictionaryEntry.Value;
				}
				catch (InvalidCastException)
				{
					throw new ApplicationException("Value is not a String.");
				}
				stringBuilder.AppendFormat("{0}={1}", text, text2);
				this.Properties[text] = text2;
			}
			this.internalliteralProperties = stringBuilder.ToString();
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06000284 RID: 644 RVA: 0x00009BC8 File Offset: 0x00008BC8
		public string Service
		{
			get
			{
				return this.internalService;
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x06000285 RID: 645 RVA: 0x00009BD0 File Offset: 0x00008BD0
		public string LiteralProperties
		{
			get
			{
				return this.internalliteralProperties;
			}
		}

		// Token: 0x17000049 RID: 73
		public string this[string key]
		{
			get
			{
				if (key == null)
				{
					throw new ArgumentNullException("key");
				}
				return (string)this.internalproperties[key];
			}
		}

		// Token: 0x06000287 RID: 647 RVA: 0x00009BFC File Offset: 0x00008BFC
		public override bool Equals(object obj)
		{
			ComponentName componentName = obj as ComponentName;
			return componentName != null && componentName.internalService.Equals(this.internalService) && componentName.internalliteralProperties.Equals(this.internalliteralProperties);
		}

		// Token: 0x06000288 RID: 648 RVA: 0x00009C3B File Offset: 0x00008C3B
		public override int GetHashCode()
		{
			return this.internalService.GetHashCode() ^ this.internalliteralProperties.GetHashCode();
		}

		// Token: 0x06000289 RID: 649 RVA: 0x00009C54 File Offset: 0x00008C54
		public override string ToString()
		{
			return string.Format("Service: {0} Properties: {1}", this.internalService, this.internalliteralProperties);
		}

		// Token: 0x0600028A RID: 650 RVA: 0x00009C6C File Offset: 0x00008C6C
		public void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.AddValue("service", this.internalService);
			info.AddValue("props", this.internalliteralProperties);
		}

		// Token: 0x0400008F RID: 143
		protected string internalService;

		// Token: 0x04000090 RID: 144
		protected string internalliteralProperties = string.Empty;

		// Token: 0x04000091 RID: 145
		protected HybridDictionary internalproperties;

		// Token: 0x04000092 RID: 146
		protected bool allProperties;
	}
}
