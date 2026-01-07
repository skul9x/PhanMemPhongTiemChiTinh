using System;
using System.Globalization;
using System.Text;
using System.Xml.Serialization;

namespace CrystalDecisions.Shared
{
	// Token: 0x0200000D RID: 13
	[CLSCompliant(true)]
	[XmlRoot]
	public abstract class RequestContext : ICloneable, ICacheKeyBuilder
	{
		// Token: 0x0600006A RID: 106 RVA: 0x00004678 File Offset: 0x00003678
		public RequestContext()
		{
		}

		// Token: 0x0600006B RID: 107 RVA: 0x000046D8 File Offset: 0x000036D8
		public RequestContext(RequestContext requestContext)
		{
			if (requestContext != null)
			{
				if (requestContext.ReportState != null)
				{
					this.m_ReportStateInfo = new ReportStateInfo(requestContext.ReportState);
				}
				this.isDesignMode = requestContext.IsForDesignMode;
				this.m_sReportUri = requestContext.m_sReportUri;
				this.m_sNavigateTargetReportUri = requestContext.m_sNavigateTargetReportUri;
				this.m_sEnterpriseLogonToken = requestContext.m_sEnterpriseLogonToken;
				this.m_sReportSourceFactoryClassName = requestContext.m_sReportSourceFactoryClassName;
				this.m_ExtraData = new NameValuePairs(requestContext.m_ExtraData);
				if (this.m_PromptingRequestInfo != null)
				{
					this.m_PromptingRequestInfo = new PromptingRequestInfo(requestContext.PromptingRequestInfo);
				}
				else
				{
					this.m_PromptingRequestInfo = null;
				}
			}
		}

		// Token: 0x0600006C RID: 108 RVA: 0x000047DC File Offset: 0x000037DC
		public virtual object Clone()
		{
			return null;
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x0600006D RID: 109 RVA: 0x000047F0 File Offset: 0x000037F0
		// (set) Token: 0x0600006E RID: 110 RVA: 0x00004808 File Offset: 0x00003808
		[XmlElement("ReportStateItem", typeof(ReportStateInfo), IsNullable = true)]
		public ReportStateInfo ReportState
		{
			get
			{
				return this.m_ReportStateInfo;
			}
			set
			{
				this.m_ReportStateInfo = value;
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600006F RID: 111 RVA: 0x00004814 File Offset: 0x00003814
		// (set) Token: 0x06000070 RID: 112 RVA: 0x0000482C File Offset: 0x0000382C
		[XmlAttribute]
		public bool IsForDesignMode
		{
			get
			{
				return this.isDesignMode;
			}
			set
			{
				this.isDesignMode = value;
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000071 RID: 113 RVA: 0x00004838 File Offset: 0x00003838
		// (set) Token: 0x06000072 RID: 114 RVA: 0x00004850 File Offset: 0x00003850
		[XmlAttribute]
		public string ReportUri
		{
			get
			{
				return this.m_sReportUri;
			}
			set
			{
				this.m_sReportUri = value;
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000073 RID: 115 RVA: 0x0000485C File Offset: 0x0000385C
		// (set) Token: 0x06000074 RID: 116 RVA: 0x00004874 File Offset: 0x00003874
		[XmlAttribute]
		public string NavigateTargetReportUri
		{
			get
			{
				return this.m_sNavigateTargetReportUri;
			}
			set
			{
				this.m_sNavigateTargetReportUri = value;
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000075 RID: 117 RVA: 0x00004880 File Offset: 0x00003880
		// (set) Token: 0x06000076 RID: 118 RVA: 0x00004898 File Offset: 0x00003898
		[XmlAttribute]
		public string ReportSourceFactoryClassName
		{
			get
			{
				return this.m_sReportSourceFactoryClassName;
			}
			set
			{
				this.m_sReportSourceFactoryClassName = value;
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000077 RID: 119 RVA: 0x000048A4 File Offset: 0x000038A4
		// (set) Token: 0x06000078 RID: 120 RVA: 0x000048BC File Offset: 0x000038BC
		[XmlAttribute]
		public string EnterpriseLogonToken
		{
			get
			{
				return this.m_sEnterpriseLogonToken;
			}
			set
			{
				this.m_sEnterpriseLogonToken = value;
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000079 RID: 121 RVA: 0x000048C8 File Offset: 0x000038C8
		// (set) Token: 0x0600007A RID: 122 RVA: 0x000048E0 File Offset: 0x000038E0
		[XmlElement("ExtraDataItem", typeof(NameValuePair), IsNullable = true)]
		public NameValuePairs ExtraData
		{
			get
			{
				return this.m_ExtraData;
			}
			set
			{
				this.m_ExtraData = value;
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x0600007B RID: 123 RVA: 0x000048EC File Offset: 0x000038EC
		// (set) Token: 0x0600007C RID: 124 RVA: 0x00004904 File Offset: 0x00003904
		[XmlElement("PromptingRequestInfo", typeof(PromptingRequestInfo))]
		public PromptingRequestInfo PromptingRequestInfo
		{
			get
			{
				return this.m_PromptingRequestInfo;
			}
			set
			{
				this.m_PromptingRequestInfo = value;
			}
		}

		// Token: 0x0600007D RID: 125 RVA: 0x00004910 File Offset: 0x00003910
		public static string BuildCompleteCacheKey(RequestContext request, string sReportFilename, Type rptCreatorType, bool bShareDbLogonInfo)
		{
			ReportStateInfo reportStateInfo = null;
			TableLogOnInfos logOnInfo = null;
			if (request != null)
			{
				reportStateInfo = request.ReportState;
				if (reportStateInfo != null)
				{
					logOnInfo = reportStateInfo.LogOnInfo;
				}
				if (bShareDbLogonInfo && reportStateInfo != null)
				{
					reportStateInfo.LogOnInfo = null;
				}
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(CacheKeyConstants.KEY_CR_PREFIX);
			if (sReportFilename != null && !sReportFilename.Equals(string.Empty))
			{
				stringBuilder.Append(CacheKeyConstants.SEMICOLON);
				stringBuilder.Append(RequestContext.BuildReportFileNameKey(sReportFilename));
			}
			else if (request != null && request.ReportUri != null && request.ReportUri.Length > 0)
			{
				stringBuilder.Append(CacheKeyConstants.SEMICOLON);
				stringBuilder.Append(request.ReportUri);
			}
			if (rptCreatorType != null)
			{
				stringBuilder.Append(CacheKeyConstants.SEMICOLON);
				stringBuilder.Append(RequestContext.BuildReportCreatorTypeKey(rptCreatorType));
			}
			if (request != null)
			{
				string text = request.BuildCacheKey();
				if (text != null && !text.Equals(string.Empty))
				{
					stringBuilder.Append(CacheKeyConstants.SEMICOLON);
					stringBuilder.Append(text);
				}
			}
			if (request != null)
			{
				if (bShareDbLogonInfo && reportStateInfo != null)
				{
					reportStateInfo.LogOnInfo = logOnInfo;
				}
			}
			stringBuilder.Append(CacheKeyConstants.SEMICOLON);
			stringBuilder.Append(CacheKeyConstants.KEY_LOCALE);
			stringBuilder.Append(CacheKeyConstants.EQUALS);
			CultureInfo clientCulture = SharedUtils.GetClientCulture();
			stringBuilder.Append(clientCulture.Name);
			return stringBuilder.ToString();
		}

		// Token: 0x0600007E RID: 126 RVA: 0x00004AB8 File Offset: 0x00003AB8
		public virtual string BuildCacheKey()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(RequestContext.BuildSelectionFormulaKey(this.ReportState.RecordSelectionFormula));
			ParameterFields parameterFieldInfo = this.ReportState.ParameterFieldInfo;
			stringBuilder.Append(RequestContext.BuildParameterFieldKey(parameterFieldInfo));
			TableLogOnInfos logOnInfo = this.ReportState.LogOnInfo;
			stringBuilder.Append(RequestContext.BuildLogOnKey(logOnInfo));
			return stringBuilder.ToString();
		}

		// Token: 0x0600007F RID: 127 RVA: 0x00004B20 File Offset: 0x00003B20
		public static string BuildReportFileNameKey(string sReportFilename)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (sReportFilename != null && !sReportFilename.Equals(string.Empty))
			{
				stringBuilder.Append(CacheKeyConstants.KEY_REPORTFILE);
				stringBuilder.Append(CacheKeyConstants.EQUALS);
				stringBuilder.Append(sReportFilename);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000080 RID: 128 RVA: 0x00004B78 File Offset: 0x00003B78
		public static string BuildReportCreatorTypeKey(Type rptCreatorType)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(CacheKeyConstants.KEY_REPORTCREATORTYPE);
			stringBuilder.Append(CacheKeyConstants.EQUALS);
			stringBuilder.Append(rptCreatorType.FullName);
			return stringBuilder.ToString();
		}

		// Token: 0x06000081 RID: 129 RVA: 0x00004BBC File Offset: 0x00003BBC
		public static string BuildSelectionFormulaKey(string selectionFormula)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (selectionFormula != null && selectionFormula != string.Empty)
			{
				stringBuilder.Append(CacheKeyConstants.COLON);
				stringBuilder.Append(CacheKeyConstants.KEY_SELECTIONFORMULA);
				stringBuilder.Append(CacheKeyConstants.EQUALS);
				stringBuilder.Append(selectionFormula);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000082 RID: 130 RVA: 0x00004C20 File Offset: 0x00003C20
		public static string BuildParameterFieldKey(ParameterFields parameterFieldInfo)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (parameterFieldInfo != null)
			{
				for (int i = 0; i < parameterFieldInfo.Count; i++)
				{
					ParameterField parameterField = parameterFieldInfo[i];
					if (parameterField != null)
					{
						if (parameterField.ReportName != null)
						{
							stringBuilder.Append(CacheKeyConstants.COLON);
							stringBuilder.Append(CacheKeyConstants.KEY_SUBREPORTNAME);
							stringBuilder.Append(CacheKeyConstants.EQUALS);
							stringBuilder.Append(parameterField.ReportName);
						}
						if (parameterField.ParameterFieldName == null)
						{
							parameterField.ParameterFieldName = string.Empty;
						}
						stringBuilder.Append(CacheKeyConstants.COLON);
						stringBuilder.Append(parameterField.ParameterFieldName);
						stringBuilder.Append(CacheKeyConstants.EQUALS);
						for (int j = 0; j < parameterField.CurrentValues.Count; j++)
						{
							object obj = parameterField.CurrentValues[j];
							if (obj != null)
							{
								if (obj is ParameterDiscreteValue)
								{
									ParameterDiscreteValue parameterDiscreteValue = (ParameterDiscreteValue)obj;
									if (parameterDiscreteValue.Value != null)
									{
										stringBuilder.Append(parameterDiscreteValue.Value.ToString());
										stringBuilder.Append(CacheKeyConstants.COMMA);
									}
								}
								else
								{
									if (!(obj is ParameterRangeValue))
									{
										throw new CrystalReportsException("RequestContext::BuildCacheKey() - Have not implemented beside discrete and range value yet");
									}
									ParameterRangeValue parameterRangeValue = (ParameterRangeValue)obj;
									if (parameterRangeValue.StartValue != null && parameterRangeValue.EndValue != null)
									{
										stringBuilder.Append(parameterRangeValue.StartValue.ToString());
										stringBuilder.Append(CacheKeyConstants.COMMA);
										stringBuilder.Append(parameterRangeValue.EndValue.ToString());
										stringBuilder.Append(CacheKeyConstants.COMMA);
									}
								}
							}
						}
					}
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000083 RID: 131 RVA: 0x00004E28 File Offset: 0x00003E28
		public static string BuildLogOnKey(TableLogOnInfos logOnInfos)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (logOnInfos != null)
			{
				for (int i = 0; i < logOnInfos.Count; i++)
				{
					TableLogOnInfo tableLogOnInfo = logOnInfos[i];
					if (tableLogOnInfo != null)
					{
						ConnectionInfo connectionInfo = tableLogOnInfo.ConnectionInfo;
						if (connectionInfo != null && connectionInfo.UserID != null)
						{
							stringBuilder.Append(CacheKeyConstants.COLON);
							stringBuilder.Append(CacheKeyConstants.KEY_DBUSERID);
							stringBuilder.Append(CacheKeyConstants.EQUALS);
							stringBuilder.Append(connectionInfo.UserID);
							int[] encodedPassword = connectionInfo.EncodedPassword;
							byte[] array = new byte[encodedPassword.Length];
							for (int j = 0; j < encodedPassword.Length; j++)
							{
								array[j] = (byte)encodedPassword[j];
							}
							string value = Convert.ToBase64String(array);
							stringBuilder.Append(CacheKeyConstants.COLON);
							stringBuilder.Append(CacheKeyConstants.KEY_PASSWORD);
							stringBuilder.Append(CacheKeyConstants.EQUALS);
							stringBuilder.Append(value);
						}
					}
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x04000042 RID: 66
		private ReportStateInfo m_ReportStateInfo = new ReportStateInfo();

		// Token: 0x04000043 RID: 67
		private NameValuePairs m_ExtraData = new NameValuePairs();

		// Token: 0x04000044 RID: 68
		private bool isDesignMode = false;

		// Token: 0x04000045 RID: 69
		private string m_sReportUri = string.Empty;

		// Token: 0x04000046 RID: 70
		private string m_sNavigateTargetReportUri = string.Empty;

		// Token: 0x04000047 RID: 71
		private string m_sEnterpriseLogonToken = null;

		// Token: 0x04000048 RID: 72
		private string m_sReportSourceFactoryClassName = null;

		// Token: 0x04000049 RID: 73
		private PromptingRequestInfo m_PromptingRequestInfo = null;
	}
}
