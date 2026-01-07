using System;
using System.Collections;
using System.Data;
using System.IO;
using System.Web;
using System.Xml;
using SubSonic.Parser;
using SubSonic.Sugar;

namespace SubSonic.WebUtility
{
	/// <summary>
	/// Summary for the RESTHandler class
	/// </summary>
	// Token: 0x02000072 RID: 114
	public class RESTHandler : IHttpHandler
	{
		/// <summary>
		/// Gets or sets the allowed table list.
		/// </summary>
		/// <value>The allowed table list.</value>
		// Token: 0x17000128 RID: 296
		// (get) Token: 0x0600066C RID: 1644 RVA: 0x0001E678 File Offset: 0x0001C878
		// (set) Token: 0x0600066D RID: 1645 RVA: 0x0001E680 File Offset: 0x0001C880
		public string AllowedTableList
		{
			get
			{
				return this._tableList;
			}
			set
			{
				this._tableList = value;
			}
		}

		/// <summary>
		/// Gets or sets the allowed view list.
		/// </summary>
		/// <value>The allowed view list.</value>
		// Token: 0x17000129 RID: 297
		// (get) Token: 0x0600066E RID: 1646 RVA: 0x0001E689 File Offset: 0x0001C889
		// (set) Token: 0x0600066F RID: 1647 RVA: 0x0001E691 File Offset: 0x0001C891
		public string AllowedViewList
		{
			get
			{
				return this._viewList;
			}
			set
			{
				this._viewList = value;
			}
		}

		/// <summary>
		/// Gets or sets the allowed sp list.
		/// </summary>
		/// <value>The allowed sp list.</value>
		// Token: 0x1700012A RID: 298
		// (get) Token: 0x06000670 RID: 1648 RVA: 0x0001E69A File Offset: 0x0001C89A
		// (set) Token: 0x06000671 RID: 1649 RVA: 0x0001E6A2 File Offset: 0x0001C8A2
		public string AllowedSpList
		{
			get
			{
				return this._spList;
			}
			set
			{
				this._spList = value;
			}
		}

		/// <summary>
		/// Gets or sets the context.
		/// </summary>
		/// <value>The context.</value>
		// Token: 0x1700012B RID: 299
		// (get) Token: 0x06000672 RID: 1650 RVA: 0x0001E6AB File Offset: 0x0001C8AB
		// (set) Token: 0x06000673 RID: 1651 RVA: 0x0001E6B3 File Offset: 0x0001C8B3
		public HttpContext Context
		{
			get
			{
				return this._context;
			}
			set
			{
				this._context = value;
			}
		}

		/// <summary>
		/// Gets or sets the output.
		/// </summary>
		/// <value>The output.</value>
		// Token: 0x1700012C RID: 300
		// (get) Token: 0x06000674 RID: 1652 RVA: 0x0001E6BC File Offset: 0x0001C8BC
		// (set) Token: 0x06000675 RID: 1653 RVA: 0x0001E6C4 File Offset: 0x0001C8C4
		public string Output
		{
			get
			{
				return this._output;
			}
			set
			{
				this._output = value;
			}
		}

		/// <summary>
		/// Gets or sets the output writer.
		/// </summary>
		/// <value>The output writer.</value>
		// Token: 0x1700012D RID: 301
		// (get) Token: 0x06000676 RID: 1654 RVA: 0x0001E6CD File Offset: 0x0001C8CD
		// (set) Token: 0x06000677 RID: 1655 RVA: 0x0001E6D5 File Offset: 0x0001C8D5
		public TextWriter OutputWriter
		{
			get
			{
				return this._outputWriter;
			}
			set
			{
				this._outputWriter = value;
			}
		}

		/// <summary>
		/// Gets a value indicating whether another request can use the <see cref="T:System.Web.IHttpHandler" /> instance.
		/// </summary>
		/// <value></value>
		/// <returns>true if the <see cref="T:System.Web.IHttpHandler" /> instance is reusable; otherwise, false.</returns>
		// Token: 0x1700012E RID: 302
		// (get) Token: 0x06000678 RID: 1656 RVA: 0x0001E6DE File Offset: 0x0001C8DE
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		/// <summary>
		/// Main entry point
		/// </summary>
		/// <param name="context">An <see cref="T:System.Web.HttpContext" /> object that provides references to the intrinsic server objects (for example, Request, Response, Session, and Server) used to service HTTP requests.</param>
		// Token: 0x06000679 RID: 1657 RVA: 0x0001E6E4 File Offset: 0x0001C8E4
		public void ProcessRequest(HttpContext context)
		{
			this._context = context;
			this._outputWriter = context.Response.Output;
			this._url = new RESTfullUrl(context);
			DataSet ds = this.GenerateReturnSet();
			this._output = this.FormatOutput(ds);
			this.RenderOutput();
		}

		/// <summary>
		/// A pre-execution call - you can override for your own processing calls
		/// if you return false, execution of the request stops
		/// </summary>
		/// <returns></returns>
		// Token: 0x0600067A RID: 1658 RVA: 0x0001E72F File Offset: 0x0001C92F
		public virtual bool PreProcessRequest()
		{
			return true;
		}

		/// <summary>
		/// Outputs the data to the response stream
		/// </summary>
		// Token: 0x0600067B RID: 1659 RVA: 0x0001E734 File Offset: 0x0001C934
		public virtual void RenderOutput()
		{
			if (this._url.ReturnType == RESTReturnType.xml)
			{
				this._context.Response.ContentType = "text/xml";
				this._outputWriter.Write(this._output);
				return;
			}
			if (this._url.ReturnType == RESTReturnType.json)
			{
				this._context.Response.ContentType = "text/json";
				XmlDocument xmlDocument = new XmlDocument();
				xmlDocument.LoadXml(this._output);
				string text = XmlToJSONParser.XmlToJSON(xmlDocument);
				text = text.Replace("\\", "\\\\");
				this._outputWriter.Write(XmlToJSONParser.SafeJSON(text));
			}
		}

		/// <summary>
		/// Renders the output based on the request (XML, JSON, RSS,etc)
		/// </summary>
		/// <param name="ds">The ds.</param>
		/// <returns></returns>
		// Token: 0x0600067C RID: 1660 RVA: 0x0001E7D4 File Offset: 0x0001C9D4
		private string FormatOutput(DataSet ds)
		{
			string text = string.Empty;
			if (this._url.ReturnType == RESTReturnType.xml || this._url.ReturnType == RESTReturnType.json)
			{
				text = ds.GetXml();
				string text2 = Strings.SingularToPlural(this._url.TableName);
				text2 = Strings.ToProper(text2);
				string str = Strings.PluralToSingular(text2);
				text = text.Replace("<NewDataSet>", "<" + text2 + ">").Replace("</NewDataSet>", "</" + text2 + ">");
				text = text.Replace("<NewDataSet />", "<" + text2 + "/>");
				text = text.Replace("<Table>", "<" + str + ">").Replace("</Table>", "</" + str + ">");
			}
			else
			{
				RESTReturnType returnType = this._url.ReturnType;
			}
			return text;
		}

		/// <summary>
		/// Helper method to evaluate the operator to use for the query
		/// </summary>
		/// <param name="originalParam">The original param.</param>
		/// <param name="paramName">Name of the param.</param>
		/// <param name="comp">The comp.</param>
		// Token: 0x0600067D RID: 1661 RVA: 0x0001E8C4 File Offset: 0x0001CAC4
		public static void EvalComparison(string originalParam, out string paramName, out Comparison comp)
		{
			string text = originalParam.ToLowerInvariant();
			comp = Comparison.Equals;
			paramName = originalParam;
			if (text.StartsWith("min_"))
			{
				comp = Comparison.GreaterThan;
				paramName = originalParam.Replace("min_", string.Empty);
				return;
			}
			if (text.StartsWith("minz_"))
			{
				comp = Comparison.GreaterOrEquals;
				paramName = originalParam.Replace("minz_", string.Empty);
				return;
			}
			if (text.StartsWith("max_"))
			{
				comp = Comparison.LessThan;
				paramName = originalParam.Replace("max_", string.Empty);
				return;
			}
			if (text.StartsWith("maxz_"))
			{
				comp = Comparison.LessOrEquals;
				paramName = originalParam.Replace("maxz_", string.Empty);
				return;
			}
			if (text.EndsWith("_not"))
			{
				comp = Comparison.IsNot;
				paramName = originalParam.Replace("_not", string.Empty);
				return;
			}
			if (text.EndsWith("_notequal"))
			{
				comp = Comparison.NotEquals;
				paramName = originalParam.Replace("_notequal", string.Empty);
				return;
			}
			if (text.EndsWith("_is"))
			{
				comp = Comparison.Is;
				paramName = originalParam.Replace("_is", string.Empty);
				return;
			}
			if (text.EndsWith("_like"))
			{
				comp = Comparison.Like;
				paramName = originalParam.Replace("_like", string.Empty);
				return;
			}
			if (text.EndsWith("_notlike"))
			{
				comp = Comparison.NotLike;
				paramName = originalParam.Replace("_notlike", string.Empty);
			}
		}

		/// <summary>
		/// Data retrieval
		/// </summary>
		/// <returns></returns>
		// Token: 0x0600067E RID: 1662 RVA: 0x0001EA1C File Offset: 0x0001CC1C
		private DataSet GenerateReturnSet()
		{
			DataSet result = null;
			if (this._url != null)
			{
				if (!string.IsNullOrEmpty(this._url.TableName))
				{
					Query query = new Query(this._url.TableName);
					TableSchema.Table schema = query.Schema;
					if (this._url.PrimaryKey != null)
					{
						query.WHERE(query.Schema.PrimaryKey.ParameterName, this._url.PrimaryKey);
					}
					if (this._url.Parameters != null)
					{
						IDictionaryEnumerator enumerator = this._url.Parameters.GetEnumerator();
						while (enumerator.MoveNext())
						{
							string text = enumerator.Key.ToString();
							object obj = enumerator.Value;
							if (text.ToLowerInvariant() == "pagesize" || text.ToLowerInvariant() == "pageindex")
							{
								if (text.ToLowerInvariant() == "pagesize")
								{
									query.PageSize = int.Parse(obj.ToString());
								}
								if (text.ToLowerInvariant() == "pageindex")
								{
									query.PageIndex = int.Parse(obj.ToString());
								}
							}
							else
							{
								Comparison comparison;
								RESTHandler.EvalComparison(text, out text, out comparison);
								TableSchema.TableColumn column = schema.GetColumn(text);
								if (comparison == Comparison.Like || column.IsString)
								{
									comparison = Comparison.Like;
									obj = "%" + obj + "%";
								}
								else if (obj.ToString().ToLower() == "null")
								{
									obj = DBNull.Value;
								}
								query.WHERE(column.ColumnName, comparison, obj);
							}
						}
					}
					result = query.ExecuteDataSet();
				}
				else if (!string.IsNullOrEmpty(this._url.SpName))
				{
					StoredProcedure storedProcedure = new StoredProcedure(this._url.SpName);
					if (this._url.Parameters != null)
					{
						IDictionaryEnumerator enumerator2 = this._url.Parameters.GetEnumerator();
						while (enumerator2.MoveNext())
						{
							storedProcedure.Command.AddParameter(enumerator2.Key.ToString(), enumerator2.Value, DbType.AnsiString);
						}
					}
					result = storedProcedure.GetDataSet();
				}
			}
			return result;
		}

		// Token: 0x040002F9 RID: 761
		private HttpContext _context;

		// Token: 0x040002FA RID: 762
		private string _output;

		// Token: 0x040002FB RID: 763
		private TextWriter _outputWriter;

		// Token: 0x040002FC RID: 764
		private string _spList = string.Empty;

		// Token: 0x040002FD RID: 765
		private string _tableList = string.Empty;

		// Token: 0x040002FE RID: 766
		private RESTfullUrl _url;

		// Token: 0x040002FF RID: 767
		private string _viewList = string.Empty;
	}
}
