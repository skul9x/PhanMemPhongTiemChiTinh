using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Text.RegularExpressions;
using RestSharp.Serializers;

namespace RestSharp
{
	// Token: 0x02000044 RID: 68
	public class RestRequest : IRestRequest
	{
		// Token: 0x17000106 RID: 262
		// (get) Token: 0x06000401 RID: 1025 RVA: 0x0000C4A9 File Offset: 0x0000A6A9
		// (set) Token: 0x06000402 RID: 1026 RVA: 0x0000C4B1 File Offset: 0x0000A6B1
		public bool AlwaysMultipartFormData { get; set; }

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x06000403 RID: 1027 RVA: 0x0000C4BA File Offset: 0x0000A6BA
		// (set) Token: 0x06000404 RID: 1028 RVA: 0x0000C4C2 File Offset: 0x0000A6C2
		public ISerializer JsonSerializer { get; set; }

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x06000405 RID: 1029 RVA: 0x0000C4CB File Offset: 0x0000A6CB
		// (set) Token: 0x06000406 RID: 1030 RVA: 0x0000C4D3 File Offset: 0x0000A6D3
		public ISerializer XmlSerializer { get; set; }

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x06000407 RID: 1031 RVA: 0x0000C4DC File Offset: 0x0000A6DC
		// (set) Token: 0x06000408 RID: 1032 RVA: 0x0000C4E4 File Offset: 0x0000A6E4
		public Action<Stream> ResponseWriter { get; set; }

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x06000409 RID: 1033 RVA: 0x0000C4ED File Offset: 0x0000A6ED
		// (set) Token: 0x0600040A RID: 1034 RVA: 0x0000C4F5 File Offset: 0x0000A6F5
		public bool UseDefaultCredentials { get; set; }

		// Token: 0x0600040B RID: 1035 RVA: 0x0000C500 File Offset: 0x0000A700
		public RestRequest()
		{
			this.RequestFormat = DataFormat.Xml;
			this.Method = Method.GET;
			this.Parameters = new List<Parameter>();
			this.Files = new List<FileParameter>();
			this.XmlSerializer = new XmlSerializer();
			this.JsonSerializer = new JsonSerializer();
			this.OnBeforeDeserialization = delegate(IRestResponse r)
			{
			};
		}

		// Token: 0x0600040C RID: 1036 RVA: 0x0000C570 File Offset: 0x0000A770
		public RestRequest(Method method) : this()
		{
			this.Method = method;
		}

		// Token: 0x0600040D RID: 1037 RVA: 0x0000C57F File Offset: 0x0000A77F
		public RestRequest(string resource) : this(resource, Method.GET)
		{
		}

		// Token: 0x0600040E RID: 1038 RVA: 0x0000C589 File Offset: 0x0000A789
		public RestRequest(string resource, Method method) : this()
		{
			this.Resource = resource;
			this.Method = method;
		}

		// Token: 0x0600040F RID: 1039 RVA: 0x0000C59F File Offset: 0x0000A79F
		public RestRequest(Uri resource) : this(resource, Method.GET)
		{
		}

		// Token: 0x06000410 RID: 1040 RVA: 0x0000C5A9 File Offset: 0x0000A7A9
		public RestRequest(Uri resource, Method method) : this(resource.IsAbsoluteUri ? (resource.AbsolutePath + resource.Query) : resource.OriginalString, method)
		{
		}

		// Token: 0x06000411 RID: 1041 RVA: 0x0000C620 File Offset: 0x0000A820
		public IRestRequest AddFile(string name, string path, string contentType = null)
		{
			FileInfo fileInfo = new FileInfo(path);
			long length = fileInfo.Length;
			return this.AddFile(new FileParameter
			{
				Name = name,
				FileName = Path.GetFileName(path),
				ContentLength = length,
				Writer = delegate(Stream s)
				{
					using (StreamReader streamReader = new StreamReader(path))
					{
						streamReader.BaseStream.CopyTo(s);
					}
				},
				ContentType = contentType
			});
		}

		// Token: 0x06000412 RID: 1042 RVA: 0x0000C692 File Offset: 0x0000A892
		public IRestRequest AddFile(string name, byte[] bytes, string fileName, string contentType = null)
		{
			return this.AddFile(FileParameter.Create(name, bytes, fileName, contentType));
		}

		// Token: 0x06000413 RID: 1043 RVA: 0x0000C6A4 File Offset: 0x0000A8A4
		public IRestRequest AddFile(string name, Action<Stream> writer, string fileName, string contentType = null)
		{
			return this.AddFile(new FileParameter
			{
				Name = name,
				Writer = writer,
				FileName = fileName,
				ContentType = contentType
			});
		}

		// Token: 0x06000414 RID: 1044 RVA: 0x0000C6DB File Offset: 0x0000A8DB
		private IRestRequest AddFile(FileParameter file)
		{
			this.Files.Add(file);
			return this;
		}

		// Token: 0x06000415 RID: 1045 RVA: 0x0000C73C File Offset: 0x0000A93C
		public IRestRequest AddFileBytes(string name, byte[] bytes, string filename, string contentType = "application/x-gzip")
		{
			long contentLength = (long)bytes.Length;
			return this.AddFile(new FileParameter
			{
				Name = name,
				FileName = filename,
				ContentLength = contentLength,
				ContentType = contentType,
				Writer = delegate(Stream s)
				{
					using (StreamReader streamReader = new StreamReader(new MemoryStream(bytes)))
					{
						streamReader.BaseStream.CopyTo(s);
					}
				}
			});
		}

		// Token: 0x06000416 RID: 1046 RVA: 0x0000C79C File Offset: 0x0000A99C
		public IRestRequest AddBody(object obj, string xmlNamespace)
		{
			string value;
			string name;
			switch (this.RequestFormat)
			{
			case DataFormat.Json:
				value = this.JsonSerializer.Serialize(obj);
				name = this.JsonSerializer.ContentType;
				break;
			case DataFormat.Xml:
				this.XmlSerializer.Namespace = xmlNamespace;
				value = this.XmlSerializer.Serialize(obj);
				name = this.XmlSerializer.ContentType;
				break;
			default:
				value = "";
				name = "";
				break;
			}
			return this.AddParameter(name, value, ParameterType.RequestBody);
		}

		// Token: 0x06000417 RID: 1047 RVA: 0x0000C817 File Offset: 0x0000AA17
		public IRestRequest AddBody(object obj)
		{
			return this.AddBody(obj, "");
		}

		// Token: 0x06000418 RID: 1048 RVA: 0x0000C825 File Offset: 0x0000AA25
		public IRestRequest AddJsonBody(object obj)
		{
			this.RequestFormat = DataFormat.Json;
			return this.AddBody(obj, "");
		}

		// Token: 0x06000419 RID: 1049 RVA: 0x0000C83A File Offset: 0x0000AA3A
		public IRestRequest AddXmlBody(object obj)
		{
			this.RequestFormat = DataFormat.Xml;
			return this.AddBody(obj, "");
		}

		// Token: 0x0600041A RID: 1050 RVA: 0x0000C84F File Offset: 0x0000AA4F
		public IRestRequest AddXmlBody(object obj, string xmlNamespace)
		{
			this.RequestFormat = DataFormat.Xml;
			return this.AddBody(obj, xmlNamespace);
		}

		// Token: 0x0600041B RID: 1051 RVA: 0x0000C868 File Offset: 0x0000AA68
		public IRestRequest AddObject(object obj, params string[] includedProperties)
		{
			Type type = obj.GetType();
			PropertyInfo[] properties = type.GetProperties();
			foreach (PropertyInfo propertyInfo in properties)
			{
				bool flag = includedProperties.Length == 0 || (includedProperties.Length > 0 && includedProperties.Contains(propertyInfo.Name));
				if (flag)
				{
					Type propertyType = propertyInfo.PropertyType;
					object obj2 = propertyInfo.GetValue(obj, null);
					if (obj2 != null)
					{
						if (propertyType.IsArray)
						{
							Type elementType = propertyType.GetElementType();
							if (((Array)obj2).Length > 0 && elementType != null && (elementType.IsPrimitive || elementType.IsValueType || elementType == typeof(string)))
							{
								string[] value = (from object item in (Array)obj2
								select item.ToString()).ToArray<string>();
								obj2 = string.Join(",", value);
							}
							else
							{
								obj2 = string.Join(",", (string[])obj2);
							}
						}
						this.AddParameter(propertyInfo.Name, obj2);
					}
				}
			}
			return this;
		}

		// Token: 0x0600041C RID: 1052 RVA: 0x0000C99D File Offset: 0x0000AB9D
		public IRestRequest AddObject(object obj)
		{
			this.AddObject(obj, new string[0]);
			return this;
		}

		// Token: 0x0600041D RID: 1053 RVA: 0x0000C9AE File Offset: 0x0000ABAE
		public IRestRequest AddParameter(Parameter p)
		{
			this.Parameters.Add(p);
			return this;
		}

		// Token: 0x0600041E RID: 1054 RVA: 0x0000C9C0 File Offset: 0x0000ABC0
		public IRestRequest AddParameter(string name, object value)
		{
			return this.AddParameter(new Parameter
			{
				Name = name,
				Value = value,
				Type = ParameterType.GetOrPost
			});
		}

		// Token: 0x0600041F RID: 1055 RVA: 0x0000C9F0 File Offset: 0x0000ABF0
		public IRestRequest AddParameter(string name, object value, ParameterType type)
		{
			return this.AddParameter(new Parameter
			{
				Name = name,
				Value = value,
				Type = type
			});
		}

		// Token: 0x06000420 RID: 1056 RVA: 0x0000CA20 File Offset: 0x0000AC20
		public IRestRequest AddParameter(string name, object value, string contentType, ParameterType type)
		{
			return this.AddParameter(new Parameter
			{
				Name = name,
				Value = value,
				ContentType = contentType,
				Type = type
			});
		}

		// Token: 0x06000421 RID: 1057 RVA: 0x0000CA70 File Offset: 0x0000AC70
		public IRestRequest AddHeader(string name, string value)
		{
			Func<string, bool> func = (string host) => Uri.CheckHostName(Regex.Split(host, ":\\d+")[0]) == UriHostNameType.Unknown;
			if (name == "Host" && func(value))
			{
				throw new ArgumentException("The specified value is not a valid Host header string.", "value");
			}
			return this.AddParameter(name, value, ParameterType.HttpHeader);
		}

		// Token: 0x06000422 RID: 1058 RVA: 0x0000CACA File Offset: 0x0000ACCA
		public IRestRequest AddCookie(string name, string value)
		{
			return this.AddParameter(name, value, ParameterType.Cookie);
		}

		// Token: 0x06000423 RID: 1059 RVA: 0x0000CAD5 File Offset: 0x0000ACD5
		public IRestRequest AddUrlSegment(string name, string value)
		{
			return this.AddParameter(name, value, ParameterType.UrlSegment);
		}

		// Token: 0x06000424 RID: 1060 RVA: 0x0000CAE0 File Offset: 0x0000ACE0
		public IRestRequest AddQueryParameter(string name, string value)
		{
			return this.AddParameter(name, value, ParameterType.QueryString);
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x06000425 RID: 1061 RVA: 0x0000CAEB File Offset: 0x0000ACEB
		// (set) Token: 0x06000426 RID: 1062 RVA: 0x0000CAF3 File Offset: 0x0000ACF3
		public List<Parameter> Parameters { get; private set; }

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x06000427 RID: 1063 RVA: 0x0000CAFC File Offset: 0x0000ACFC
		// (set) Token: 0x06000428 RID: 1064 RVA: 0x0000CB04 File Offset: 0x0000AD04
		public List<FileParameter> Files { get; private set; }

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x06000429 RID: 1065 RVA: 0x0000CB0D File Offset: 0x0000AD0D
		// (set) Token: 0x0600042A RID: 1066 RVA: 0x0000CB15 File Offset: 0x0000AD15
		public Method Method { get; set; }

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x0600042B RID: 1067 RVA: 0x0000CB1E File Offset: 0x0000AD1E
		// (set) Token: 0x0600042C RID: 1068 RVA: 0x0000CB26 File Offset: 0x0000AD26
		public string Resource { get; set; }

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x0600042D RID: 1069 RVA: 0x0000CB2F File Offset: 0x0000AD2F
		// (set) Token: 0x0600042E RID: 1070 RVA: 0x0000CB37 File Offset: 0x0000AD37
		public DataFormat RequestFormat { get; set; }

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x0600042F RID: 1071 RVA: 0x0000CB40 File Offset: 0x0000AD40
		// (set) Token: 0x06000430 RID: 1072 RVA: 0x0000CB48 File Offset: 0x0000AD48
		public string RootElement { get; set; }

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x06000431 RID: 1073 RVA: 0x0000CB51 File Offset: 0x0000AD51
		// (set) Token: 0x06000432 RID: 1074 RVA: 0x0000CB59 File Offset: 0x0000AD59
		public Action<IRestResponse> OnBeforeDeserialization { get; set; }

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x06000433 RID: 1075 RVA: 0x0000CB62 File Offset: 0x0000AD62
		// (set) Token: 0x06000434 RID: 1076 RVA: 0x0000CB6A File Offset: 0x0000AD6A
		public string DateFormat { get; set; }

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x06000435 RID: 1077 RVA: 0x0000CB73 File Offset: 0x0000AD73
		// (set) Token: 0x06000436 RID: 1078 RVA: 0x0000CB7B File Offset: 0x0000AD7B
		public string XmlNamespace { get; set; }

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x06000437 RID: 1079 RVA: 0x0000CB84 File Offset: 0x0000AD84
		// (set) Token: 0x06000438 RID: 1080 RVA: 0x0000CB8C File Offset: 0x0000AD8C
		public ICredentials Credentials { get; set; }

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x06000439 RID: 1081 RVA: 0x0000CB95 File Offset: 0x0000AD95
		// (set) Token: 0x0600043A RID: 1082 RVA: 0x0000CB9D File Offset: 0x0000AD9D
		public object UserState { get; set; }

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x0600043B RID: 1083 RVA: 0x0000CBA6 File Offset: 0x0000ADA6
		// (set) Token: 0x0600043C RID: 1084 RVA: 0x0000CBAE File Offset: 0x0000ADAE
		public int Timeout { get; set; }

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x0600043D RID: 1085 RVA: 0x0000CBB7 File Offset: 0x0000ADB7
		// (set) Token: 0x0600043E RID: 1086 RVA: 0x0000CBBF File Offset: 0x0000ADBF
		public int ReadWriteTimeout { get; set; }

		// Token: 0x0600043F RID: 1087 RVA: 0x0000CBC8 File Offset: 0x0000ADC8
		public void IncreaseNumAttempts()
		{
			this.Attempts++;
		}

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x06000440 RID: 1088 RVA: 0x0000CBD8 File Offset: 0x0000ADD8
		// (set) Token: 0x06000441 RID: 1089 RVA: 0x0000CBE0 File Offset: 0x0000ADE0
		public int Attempts { get; private set; }
	}
}
