using System;
using System.Collections;
using System.Collections.Specialized;
using System.IO;
using System.Web;
using SubSonic.Sugar;
using SubSonic.Utilities;

namespace SubSonic.WebUtility
{
	/// <summary>
	/// Summary for the RESTfullUrl class
	/// </summary>
	// Token: 0x02000022 RID: 34
	public class RESTfullUrl
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:SubSonic.WebUtility.RESTfullUrl" /> class.
		/// </summary>
		/// <param name="url">The URL.</param>
		// Token: 0x06000245 RID: 581 RVA: 0x0000AC8B File Offset: 0x00008E8B
		public RESTfullUrl(string url)
		{
			this._rawUrl = url;
			this.ParseUrl();
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:SubSonic.WebUtility.RESTfullUrl" /> class.
		/// </summary>
		/// <param name="context">The context.</param>
		// Token: 0x06000246 RID: 582 RVA: 0x0000ACB8 File Offset: 0x00008EB8
		public RESTfullUrl(HttpContext context)
		{
			this._rawUrl = context.Request.Url.AbsoluteUri;
			string format = Path.GetExtension(context.Request.CurrentExecutionFilePath).Replace(".", string.Empty);
			this.ReturnType = RESTfullUrl.DecideReturnType(format);
			this.ParseUrl();
		}

		/// <summary>
		/// Gets or sets the rest command.
		/// </summary>
		/// <value>The rest command.</value>
		// Token: 0x1700008B RID: 139
		// (get) Token: 0x06000247 RID: 583 RVA: 0x0000AD29 File Offset: 0x00008F29
		// (set) Token: 0x06000248 RID: 584 RVA: 0x0000AD31 File Offset: 0x00008F31
		public RESTCommand RestCommand
		{
			get
			{
				return this._restCommand;
			}
			set
			{
				this._restCommand = value;
			}
		}

		/// <summary>
		/// Gets or sets the type of the return.
		/// </summary>
		/// <value>The type of the return.</value>
		// Token: 0x1700008C RID: 140
		// (get) Token: 0x06000249 RID: 585 RVA: 0x0000AD3A File Offset: 0x00008F3A
		// (set) Token: 0x0600024A RID: 586 RVA: 0x0000AD42 File Offset: 0x00008F42
		public RESTReturnType ReturnType
		{
			get
			{
				return this._returnType;
			}
			set
			{
				this._returnType = value;
			}
		}

		/// <summary>
		/// Gets or sets the raw URL.
		/// </summary>
		/// <value>The raw URL.</value>
		// Token: 0x1700008D RID: 141
		// (get) Token: 0x0600024B RID: 587 RVA: 0x0000AD4B File Offset: 0x00008F4B
		// (set) Token: 0x0600024C RID: 588 RVA: 0x0000AD53 File Offset: 0x00008F53
		public string RawUrl
		{
			get
			{
				return this._rawUrl;
			}
			set
			{
				this._rawUrl = value;
			}
		}

		/// <summary>
		/// Gets or sets the primary key.
		/// </summary>
		/// <value>The primary key.</value>
		// Token: 0x1700008E RID: 142
		// (get) Token: 0x0600024D RID: 589 RVA: 0x0000AD5C File Offset: 0x00008F5C
		// (set) Token: 0x0600024E RID: 590 RVA: 0x0000AD64 File Offset: 0x00008F64
		public object PrimaryKey
		{
			get
			{
				return this._key;
			}
			set
			{
				this._key = value;
			}
		}

		/// <summary>
		/// Gets or sets the name of the table.
		/// </summary>
		/// <value>The name of the table.</value>
		// Token: 0x1700008F RID: 143
		// (get) Token: 0x0600024F RID: 591 RVA: 0x0000AD6D File Offset: 0x00008F6D
		// (set) Token: 0x06000250 RID: 592 RVA: 0x0000AD75 File Offset: 0x00008F75
		public string TableName
		{
			get
			{
				return this._tableName;
			}
			set
			{
				this._tableName = value;
			}
		}

		/// <summary>
		/// Gets or sets the name of the sp.
		/// </summary>
		/// <value>The name of the sp.</value>
		// Token: 0x17000090 RID: 144
		// (get) Token: 0x06000251 RID: 593 RVA: 0x0000AD7E File Offset: 0x00008F7E
		// (set) Token: 0x06000252 RID: 594 RVA: 0x0000AD86 File Offset: 0x00008F86
		public string SpName
		{
			get
			{
				return this._spName;
			}
			set
			{
				this._spName = value;
			}
		}

		/// <summary>
		/// Gets or sets the parameters.
		/// </summary>
		/// <value>The parameters.</value>
		// Token: 0x17000091 RID: 145
		// (get) Token: 0x06000253 RID: 595 RVA: 0x0000AD8F File Offset: 0x00008F8F
		// (set) Token: 0x06000254 RID: 596 RVA: 0x0000AD97 File Offset: 0x00008F97
		public Hashtable Parameters
		{
			get
			{
				return this._params;
			}
			set
			{
				this._params = value;
			}
		}

		/// <summary>
		/// Determines whether [is non key command] [the specified URL].
		/// </summary>
		/// <param name="url">The URL.</param>
		/// <returns>
		/// 	<c>true</c> if [is non key command] [the specified URL]; otherwise, <c>false</c>.
		/// </returns>
		// Token: 0x06000255 RID: 597 RVA: 0x0000ADA0 File Offset: 0x00008FA0
		private static bool IsNonKeyCommand(string url)
		{
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(url);
			return Numbers.IsNumber(fileNameWithoutExtension);
		}

		/// <summary>
		/// Decides the command.
		/// </summary>
		/// <param name="command">The command.</param>
		/// <returns></returns>
		// Token: 0x06000256 RID: 598 RVA: 0x0000ADBA File Offset: 0x00008FBA
		private static RESTCommand DecideCommand(string command)
		{
			return (RESTCommand)Utility.StringToEnum(typeof(RESTCommand), command);
		}

		/// <summary>
		/// Decides the type of the return.
		/// </summary>
		/// <param name="format">The format.</param>
		/// <returns></returns>
		// Token: 0x06000257 RID: 599 RVA: 0x0000ADD1 File Offset: 0x00008FD1
		private static RESTReturnType DecideReturnType(string format)
		{
			return (RESTReturnType)Utility.StringToEnum(typeof(RESTReturnType), format);
		}

		/// <summary>
		/// load, parse, and format
		/// the URL must be in the format
		/// http://domain/service_directory/table_or_view/[key].[format]
		/// or with a REST command
		/// http://domain/service_directory/table_or_view/[command].[format]?[params]
		/// for search, this is
		/// http://domain/service_directory/table_or_view/search.[format]?paramname=paramvalue
		/// SPs use
		/// http://domain/service_directory/spname/exec.[format]?[params]
		/// Parses the URL.
		/// </summary>
		// Token: 0x06000258 RID: 600 RVA: 0x0000ADE8 File Offset: 0x00008FE8
		private void ParseUrl()
		{
			string text = this._rawUrl;
			if (text.Contains("?"))
			{
				text = Strings.Chop(text, "?");
			}
			string[] array = text.Split(new char[]
			{
				'/'
			}, StringSplitOptions.RemoveEmptyEntries);
			int num = array.Length - 1;
			int num2 = array.Length - 2;
			if (RESTfullUrl.IsNonKeyCommand(text))
			{
				this._key = Path.GetFileNameWithoutExtension(array[array.Length - 1]);
				num--;
				num2--;
			}
			this._restCommand = RESTfullUrl.DecideCommand(Path.GetFileNameWithoutExtension(array[num]));
			if (this._restCommand == RESTCommand.Exec)
			{
				this._spName = array[num2];
			}
			else
			{
				this._tableName = array[num2];
			}
			this.ParseQueryString();
		}

		/// <summary>
		/// Parses the query string.
		/// </summary>
		// Token: 0x06000259 RID: 601 RVA: 0x0000AE94 File Offset: 0x00009094
		private void ParseQueryString()
		{
			int num = this._rawUrl.IndexOf("?");
			if (num > 0)
			{
				string query = Strings.Clip(this._rawUrl, num);
				NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(query);
				this._params = new Hashtable();
				for (int i = 0; i < nameValueCollection.Count; i++)
				{
					this._params.Add(nameValueCollection.GetKey(i), nameValueCollection[i]);
				}
			}
		}

		// Token: 0x040000B1 RID: 177
		private object _key;

		// Token: 0x040000B2 RID: 178
		private Hashtable _params;

		// Token: 0x040000B3 RID: 179
		private string _rawUrl;

		// Token: 0x040000B4 RID: 180
		private RESTCommand _restCommand;

		// Token: 0x040000B5 RID: 181
		private RESTReturnType _returnType;

		// Token: 0x040000B6 RID: 182
		private string _spName = string.Empty;

		// Token: 0x040000B7 RID: 183
		private string _tableName = string.Empty;
	}
}
