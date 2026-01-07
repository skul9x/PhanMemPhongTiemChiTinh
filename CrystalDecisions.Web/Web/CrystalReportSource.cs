using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.WebControls;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace CrystalDecisions.Web
{
	// Token: 0x02000053 RID: 83
	[Designer("CrystalDecisions.Web.Design.Microsoft.ReportSourceDesigner, CrystalDecisions.VSDesigner, Version=10.5.3700.0, Culture=neutral, PublicKeyToken=692fbea5521e1304")]
	[ViewerSysDescription("ID_CrystalReportSourceDescr")]
	[NonVisualControl]
	[ViewerSysDisplayName("ID_CrystalReportSourceDisplayName")]
	[DefaultProperty("Report")]
	[ParseChildren(true)]
	[PersistChildren(false)]
	public class CrystalReportSource : Control
	{
		// Token: 0x06000538 RID: 1336 RVA: 0x0001DBD8 File Offset: 0x0001CBD8
		public CrystalReportSource()
		{
			this.EnableCaching = true;
			this.CacheDuration = 60;
		}

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x06000539 RID: 1337 RVA: 0x0001DC44 File Offset: 0x0001CC44
		// (set) Token: 0x0600053A RID: 1338 RVA: 0x0001DC6A File Offset: 0x0001CC6A
		[ViewerSysDescription("ID_CacheDurationDescr")]
		[ViewerSysCategory("ID_Category_Cache")]
		[DefaultValue(60)]
		[Browsable(true)]
		public virtual int CacheDuration
		{
			get
			{
				return (int)this.m_cachedReport.CacheTimeOut.TotalSeconds;
			}
			set
			{
				this.m_cachedReport.CacheTimeOut = TimeSpan.FromSeconds((double)value);
			}
		}

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x0600053B RID: 1339 RVA: 0x0001DC80 File Offset: 0x0001CC80
		// (set) Token: 0x0600053C RID: 1340 RVA: 0x0001DC9D File Offset: 0x0001CC9D
		[Browsable(true)]
		[ViewerSysCategory("ID_Category_Cache")]
		[DefaultValue(true)]
		[ViewerSysDescription("ID_EnableCachingDescr")]
		public virtual bool EnableCaching
		{
			get
			{
				return this.m_cachedReport.IsCacheable;
			}
			set
			{
				this.m_cachedReport.IsCacheable = value;
			}
		}

		// Token: 0x1700015B RID: 347
		// (get) Token: 0x0600053D RID: 1341 RVA: 0x0001DCB0 File Offset: 0x0001CCB0
		private CachedObjectReportSource CachedObjectReportSource
		{
			get
			{
				if (this.m_cachedObjectReportSource == null)
				{
					bool designMode = base.DesignMode;
					this.m_cachedObjectReportSource = new CachedObjectReportSource(this.m_cachedReport, designMode, false);
				}
				return this.m_cachedObjectReportSource;
			}
		}

		// Token: 0x1700015C RID: 348
		// (get) Token: 0x0600053E RID: 1342 RVA: 0x0001DCF4 File Offset: 0x0001CCF4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual ReportDocument ReportDocument
		{
			get
			{
				ReportDocument reportDocument = null;
				ReportDocument result;
				if (!this.m_cachedReport.IsCacheable || base.DesignMode)
				{
					reportDocument = this.m_cachedReport.ReportDocument;
					result = reportDocument;
				}
				else
				{
					try
					{
						if (this.m_cachedReport.UniqueID == null || this.m_cachedReport.UniqueID.Length == 0)
						{
							this.m_cachedReport.UniqueID = this.GetUniqueID();
						}
						reportDocument = this.CachedObjectReportSource.InternalGetReport(null, false);
						lock (reportDocument)
						{
							if (reportDocument != null && (reportDocument.FileName == null || reportDocument.FileName.Length <= 0))
							{
								reportDocument.FileName = this.GetReportPath();
							}
							this.m_cachedReport.ReportDocument = reportDocument;
						}
						this.CachedObjectReportSource.InternalStoreReportInCache(null, reportDocument);
					}
					finally
					{
						if (reportDocument != null)
						{
							reportDocument.DecUseCount();
						}
					}
					result = reportDocument;
				}
				return result;
			}
		}

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x0600053F RID: 1343 RVA: 0x0001DE1C File Offset: 0x0001CE1C
		// (set) Token: 0x06000540 RID: 1344 RVA: 0x0001DE84 File Offset: 0x0001CE84
		[MergableProperty(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[ViewerSysDescription("ID_ReportPropertyDescr")]
		[ViewerSysCategory("ID_Category_Data")]
		[TypeConverter(typeof(ExpandableObjectConverter))]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public virtual Report Report
		{
			get
			{
				if (this.m_Report == null)
				{
					this.m_Report = new Report();
					this.m_Report.FileNameChanged += this.OnReportFileNameChanged;
					this.m_Report.ReportChanged += this.OnReportChanged;
				}
				return this.m_Report;
			}
			set
			{
				if (this.m_Report != null)
				{
					this.m_Report.FileNameChanged -= this.OnReportFileNameChanged;
					this.m_Report.ReportChanged -= this.OnReportChanged;
				}
				this.m_Report = value;
				this.m_Report.FileNameChanged += this.OnReportFileNameChanged;
				this.m_Report.ReportChanged += this.OnReportChanged;
				this.m_cachedReport.ReportDocument.FileName = this.GetReportPath();
				this.m_DataBound = false;
				this.m_ParametersBound = false;
			}
		}

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x06000541 RID: 1345 RVA: 0x0001DF30 File Offset: 0x0001CF30
		// (set) Token: 0x06000542 RID: 1346 RVA: 0x0001DF48 File Offset: 0x0001CF48
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public virtual string ProjectPath
		{
			get
			{
				return this.m_ProjectPath;
			}
			set
			{
				this.m_ProjectPath = value;
				this.m_cachedReport.ReportDocument.FileName = this.GetReportPath();
			}
		}

		// Token: 0x06000543 RID: 1347 RVA: 0x0001DF6C File Offset: 0x0001CF6C
		[DummyPermission(SecurityAction.Demand)]
		private string GetReportPath()
		{
			string fileName = this.Report.FileName;
			string result;
			if (Path.IsPathRooted(fileName))
			{
				result = fileName;
			}
			else if (!string.IsNullOrEmpty(this.ProjectPath))
			{
				result = Path.Combine(this.ProjectPath, fileName);
			}
			else if (HttpContext.Current != null)
			{
				FileIOPermission fileIOPermission = new FileIOPermission(PermissionState.Unrestricted);
				fileIOPermission.Assert();
				result = HttpContext.Current.Server.MapPath(fileName);
			}
			else
			{
				result = fileName;
			}
			return result;
		}

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x06000544 RID: 1348 RVA: 0x0001DFEC File Offset: 0x0001CFEC
		internal bool IsParameterChanged
		{
			get
			{
				return this.m_ParameterChanged;
			}
		}

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x06000545 RID: 1349 RVA: 0x0001E004 File Offset: 0x0001D004
		internal ParameterFields BoundParameterFields
		{
			get
			{
				return this.m_BoundParameterFields;
			}
		}

		// Token: 0x14000028 RID: 40
		// (add) Token: 0x06000546 RID: 1350 RVA: 0x0001E01C File Offset: 0x0001D01C
		// (remove) Token: 0x06000547 RID: 1351 RVA: 0x0001E035 File Offset: 0x0001D035
		[ViewerSysDescription("ID_OnDataSourceChangedDescr")]
		public event EventHandler DataSourceChanged;

		// Token: 0x06000548 RID: 1352 RVA: 0x0001E050 File Offset: 0x0001D050
		protected virtual void RaiseDataSourceChangedEvent(EventArgs e)
		{
			if (this.DataSourceChanged != null)
			{
				this.DataSourceChanged(this, e);
			}
		}

		// Token: 0x06000549 RID: 1353 RVA: 0x0001E079 File Offset: 0x0001D079
		private void OnReportFileNameChanged(object sender, EventArgs e)
		{
			this.m_cachedReport.ReportDocument.FileName = this.GetReportPath();
		}

		// Token: 0x0600054A RID: 1354 RVA: 0x0001E093 File Offset: 0x0001D093
		private void OnReportChanged(object sender, EventArgs e)
		{
			this.RaiseDataSourceChangedEvent(EventArgs.Empty);
		}

		// Token: 0x0600054B RID: 1355 RVA: 0x0001E0A4 File Offset: 0x0001D0A4
		private void BindControlParameter(Parameter parameter)
		{
			ParameterField parameterField = this.ReportDocument.ParameterFields[parameter.Name, parameter.ReportName];
			if (parameterField != null && parameterField.PromptingType != DiscreteOrRangeKind.RangeValue)
			{
				try
				{
					bool flag = false;
					ArrayList arrayList = null;
					if (!this.m_ParameterChanged)
					{
						arrayList = new ArrayList(parameter.CurrentValues.Count);
						foreach (object obj in parameter.CurrentValues)
						{
							arrayList.Add(obj);
						}
					}
					parameter.CurrentValues.Clear();
					parameterField.CurrentValues.Clear();
					object parameterValue = this.GetParameterValue(parameter);
					if (parameterValue is IEnumerable && !(parameterValue is string))
					{
						foreach (object valueObj in ((IEnumerable)parameterValue))
						{
							object obj = this.ConvertToValue(parameterField.ParameterValueType, valueObj, parameter.ConvertEmptyStringToNull);
							if (obj != null)
							{
								flag = true;
								parameter.CurrentValues.Add(obj);
								parameterField.CurrentValues.AddValue(obj);
								if (!parameterField.EnableAllowMultipleValue)
								{
									break;
								}
							}
						}
					}
					else
					{
						object obj = this.ConvertToValue(parameterField.ParameterValueType, parameterValue, parameter.ConvertEmptyStringToNull);
						if (obj != null || parameterField.EnableNullValue)
						{
							flag = true;
							parameter.CurrentValues.Add(obj);
							parameterField.CurrentValues.AddValue(obj);
						}
					}
					if (!this.m_ParameterChanged)
					{
						if (arrayList.Count != parameter.CurrentValues.Count)
						{
							this.m_ParameterChanged = true;
						}
						int num = 0;
						while (num < arrayList.Count && !this.m_ParameterChanged)
						{
							if (!object.Equals(arrayList[num], parameter.CurrentValues[num]))
							{
								this.m_ParameterChanged = true;
							}
							num++;
						}
					}
					if (flag)
					{
						this.m_BoundParameterFields.Add(parameterField);
					}
				}
				catch (FormatException)
				{
					parameter.CurrentValues.Clear();
					parameterField.CurrentValues.Clear();
				}
			}
		}

		// Token: 0x0600054C RID: 1356 RVA: 0x0001E37C File Offset: 0x0001D37C
		private object ConvertSpecialControlValue(object value)
		{
			object result;
			if (value is ListItemCollection)
			{
				ArrayList arrayList = new ArrayList();
				foreach (object obj in ((ListItemCollection)value))
				{
					ListItem listItem = (ListItem)obj;
					if (listItem.Selected)
					{
						arrayList.Add(listItem.Value);
					}
				}
				result = arrayList.ToArray();
			}
			else
			{
				result = value;
			}
			return result;
		}

		// Token: 0x0600054D RID: 1357 RVA: 0x0001E424 File Offset: 0x0001D424
		private object ConvertToValue(ParameterValueKind type, object valueObj, bool convertEmptyStringToNull)
		{
			object result;
			if (valueObj == null)
			{
				result = null;
			}
			else
			{
				string text = valueObj.ToString();
				switch (type)
				{
				case ParameterValueKind.NumberParameter:
					try
					{
						IConvertible convertible = (IConvertible)valueObj;
						return convertible.ToDouble(null);
					}
					catch
					{
						if (text.Length > 0)
						{
							return double.Parse(text);
						}
						if (convertEmptyStringToNull)
						{
							return null;
						}
						throw new FormatException();
					}
					break;
				case ParameterValueKind.CurrencyParameter:
					break;
				case ParameterValueKind.BooleanParameter:
					if (text.Length > 0)
					{
						return bool.Parse(text);
					}
					if (convertEmptyStringToNull)
					{
						return null;
					}
					throw new FormatException();
				case ParameterValueKind.DateParameter:
				case ParameterValueKind.DateTimeParameter:
				case ParameterValueKind.TimeParameter:
					goto IL_154;
				case ParameterValueKind.StringParameter:
					if (text.Length > 0)
					{
						return text;
					}
					if (convertEmptyStringToNull)
					{
						return null;
					}
					return text;
				default:
					throw new ArgumentException();
				}
				try
				{
					IConvertible convertible = (IConvertible)valueObj;
					return convertible.ToDecimal(null);
				}
				catch
				{
					if (text.Length > 0)
					{
						return decimal.Parse(text);
					}
					if (convertEmptyStringToNull)
					{
						return null;
					}
					throw new FormatException();
				}
				IL_154:
				if (text.Length > 0)
				{
					result = DateTime.Parse(text);
				}
				else
				{
					if (!convertEmptyStringToNull)
					{
						throw new FormatException();
					}
					result = null;
				}
			}
			return result;
		}

		// Token: 0x0600054E RID: 1358 RVA: 0x0001E5E0 File Offset: 0x0001D5E0
		private object GetParameterValue(Parameter parameter)
		{
			object result;
			if (parameter == null)
			{
				result = null;
			}
			else if (parameter is ControlParameter)
			{
				result = this.GetControlParameterValue((ControlParameter)parameter);
			}
			else
			{
				result = parameter.DefaultValue;
			}
			return result;
		}

		// Token: 0x0600054F RID: 1359 RVA: 0x0001E628 File Offset: 0x0001D628
		private object GetControlParameterValue(ControlParameter parameter)
		{
			Control control = ViewerGlobal.FindControlInNamingContainers(this, parameter.ControlID);
			object result;
			if (control == null)
			{
				result = parameter.DefaultValue;
			}
			else if (parameter.PropertyName == null || parameter.PropertyName.Length == 0)
			{
				result = parameter.DefaultValue;
			}
			else
			{
				if (!base.DesignMode && !this.Page.IsPostBack)
				{
					control.DataBind();
				}
				Type type = control.GetType();
				PropertyInfo property = type.GetProperty(parameter.PropertyName);
				if (property == null)
				{
					result = parameter.DefaultValue;
				}
				else
				{
					result = this.ConvertSpecialControlValue(property.GetValue(control, null));
				}
			}
			return result;
		}

		// Token: 0x06000550 RID: 1360 RVA: 0x0001E6EC File Offset: 0x0001D6EC
		internal void EnsureParameters(bool forceDataBind)
		{
			if (!this.m_ParametersBound || forceDataBind)
			{
				this.DataBindParameters();
				this.m_ParametersBound = true;
			}
		}

		// Token: 0x06000551 RID: 1361 RVA: 0x0001E720 File Offset: 0x0001D720
		internal virtual void ClearParameterCurrentValues()
		{
			if (this.Report != null)
			{
				foreach (object obj in this.Report.Parameters)
				{
					Parameter parameter = (Parameter)obj;
					parameter.CurrentValues.Clear();
				}
			}
		}

		// Token: 0x06000552 RID: 1362 RVA: 0x0001E7A0 File Offset: 0x0001D7A0
		internal virtual void DataBindParameters()
		{
			this.m_BoundParameterFields = new ParameterFields();
			foreach (object obj in this.Report.Parameters)
			{
				Parameter parameter = (Parameter)obj;
				this.BindControlParameter(parameter);
			}
		}

		// Token: 0x06000553 RID: 1363 RVA: 0x0001E818 File Offset: 0x0001D818
		internal virtual void DataBindDataSources()
		{
			foreach (object obj in this.Report.DataSources)
			{
				DataSourceRef dataSourceRef = (DataSourceRef)obj;
				Control control = ViewerGlobal.FindControlInNamingContainers(this, dataSourceRef.DataSourceID);
				if (control is IDataSource)
				{
					IDataSource dataSource = (IDataSource)control;
					ReportDocument reportDocument = this.ReportDocument;
					if (dataSourceRef.ReportName != null && dataSourceRef.ReportName.Length > 0)
					{
						reportDocument = reportDocument.Subreports[dataSourceRef.ReportName];
					}
					if (reportDocument != null)
					{
						if (dataSourceRef.TableName != null && dataSourceRef.TableName.Length > 0)
						{
							try
							{
								this.m_CurrentTable = reportDocument.Database.Tables[dataSourceRef.TableName];
							}
							catch (COMException e)
							{
								string @string = ViewerSys.GetString("ID_TableNotFound");
								throw new DataSourceException(string.Format(@string, dataSourceRef.TableName), EngineExceptionErrorID.TableNotFound, e);
							}
						}
					}
					if (this.m_CurrentTable != null)
					{
						control.DataBind();
						DataSourceView view = dataSource.GetView(string.Empty);
						view.Select(DataSourceSelectArguments.Empty, new DataSourceViewSelectCallback(this.OnDataSourceViewSelectCallback));
					}
				}
			}
			if (this.Report.DataSources != null && this.Report.DataSources.Count > 0)
			{
				try
				{
					this.ReportDocument.VerifyDatabase();
				}
				catch
				{
				}
			}
		}

		// Token: 0x06000554 RID: 1364 RVA: 0x0001EA30 File Offset: 0x0001DA30
		public override void DataBind()
		{
			base.DataBind();
			this.DataBindDataSources();
			this.m_DataBound = true;
		}

		// Token: 0x06000555 RID: 1365 RVA: 0x0001EA48 File Offset: 0x0001DA48
		private void LoadCompleteEventHandler(object sender, EventArgs e)
		{
			this.EnsureParameters(false);
		}

		// Token: 0x06000556 RID: 1366 RVA: 0x0001EA54 File Offset: 0x0001DA54
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			if (this.m_cachedReport.UniqueID == null || this.m_cachedReport.UniqueID.Length == 0)
			{
				this.m_cachedReport.UniqueID = this.GetUniqueID();
			}
			this.m_cachedReport.IsDesignMode = base.DesignMode;
			this.Page.LoadComplete += this.LoadCompleteEventHandler;
		}

		// Token: 0x06000557 RID: 1367 RVA: 0x0001EAD0 File Offset: 0x0001DAD0
		private string GetUniqueID()
		{
			string value = "";
			string value2 = "";
			HttpContext httpContext = HttpContext.Current;
			if (httpContext != null)
			{
				HttpRequest request = httpContext.Request;
				if (request != null)
				{
					value2 = request.RawUrl;
				}
				HttpSessionState session = httpContext.Session;
				if (session != null)
				{
					session[CrystalReportSource.DUMMY_SESSION_STATE_KEY] = true;
					value = session.SessionID;
				}
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(value);
			stringBuilder.Append(CacheKeyConstants.SEMICOLON);
			stringBuilder.Append(value2);
			stringBuilder.Append(CacheKeyConstants.SEMICOLON);
			stringBuilder.Append(this.UniqueID);
			string text = stringBuilder.ToString();
			return text.ToLower();
		}

		// Token: 0x06000558 RID: 1368 RVA: 0x0001EBA4 File Offset: 0x0001DBA4
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			if (!this.m_DataBound)
			{
				this.DataBind();
			}
		}

		// Token: 0x06000559 RID: 1369 RVA: 0x0001EBD0 File Offset: 0x0001DBD0
		private void OnDataSourceViewSelectCallback(IEnumerable data)
		{
			if (this.m_CurrentTable != null)
			{
				if (data is DataView)
				{
					this.m_CurrentTable.SetDataSource(((DataView)data).Table);
				}
				else
				{
					this.m_CurrentTable.SetDataSource(data);
				}
				this.m_CurrentTable = null;
			}
		}

		// Token: 0x0600055A RID: 1370 RVA: 0x0001EC2E File Offset: 0x0001DC2E
		protected override void OnUnload(EventArgs e)
		{
			this.Page.LoadComplete -= this.LoadCompleteEventHandler;
		}

		// Token: 0x0600055B RID: 1371 RVA: 0x0001EC4C File Offset: 0x0001DC4C
		public override void Dispose()
		{
			if (this.m_cachedReport != null)
			{
				this.m_cachedReport.Dispose();
				this.m_cachedReport = null;
			}
		}

		// Token: 0x0600055C RID: 1372 RVA: 0x0001EC7C File Offset: 0x0001DC7C
		protected override object SaveViewState()
		{
			Hashtable hashtable = new Hashtable();
			foreach (object obj in this.Report.Parameters)
			{
				Parameter parameter = (Parameter)obj;
				hashtable[parameter.ReportName + '\0' + parameter.Name] = parameter.CurrentValues;
			}
			return hashtable;
		}

		// Token: 0x0600055D RID: 1373 RVA: 0x0001ED14 File Offset: 0x0001DD14
		protected override void LoadViewState(object viewState)
		{
			Hashtable hashtable = viewState as Hashtable;
			if (hashtable != null)
			{
				foreach (object obj in this.Report.Parameters)
				{
					Parameter parameter = (Parameter)obj;
					ArrayList currentValues = hashtable[parameter.ReportName + '\0' + parameter.Name] as ArrayList;
					parameter.CurrentValues = currentValues;
				}
			}
		}

		// Token: 0x040002B4 RID: 692
		private const int DEFAULT_CACHE_TIMEOUT = 60;

		// Token: 0x040002B5 RID: 693
		private static readonly string DUMMY_SESSION_STATE_KEY = "____CrystalDecisions.Web.CrystalReportSource.DUMMY_SESSION_STATE_KEY";

		// Token: 0x040002B6 RID: 694
		private CachedReport m_cachedReport = new CachedReport();

		// Token: 0x040002B7 RID: 695
		private CachedObjectReportSource m_cachedObjectReportSource = null;

		// Token: 0x040002B8 RID: 696
		private string m_sSqlCacheDependency = string.Empty;

		// Token: 0x040002B9 RID: 697
		private Report m_Report;

		// Token: 0x040002BA RID: 698
		private string m_ProjectPath = string.Empty;

		// Token: 0x040002BB RID: 699
		private CrystalDecisions.CrystalReports.Engine.Table m_CurrentTable = null;

		// Token: 0x040002BC RID: 700
		private bool m_DataBound = false;

		// Token: 0x040002BD RID: 701
		private bool m_ParametersBound = false;

		// Token: 0x040002BE RID: 702
		private bool m_ParameterChanged = false;

		// Token: 0x040002BF RID: 703
		private ParameterFields m_BoundParameterFields;
	}
}
