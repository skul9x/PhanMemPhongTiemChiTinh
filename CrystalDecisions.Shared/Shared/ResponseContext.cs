using System;
using System.Data;
using System.Xml.Serialization;

namespace CrystalDecisions.Shared
{
	// Token: 0x020000EC RID: 236
	[CLSCompliant(true)]
	[XmlRoot]
	public class ResponseContext
	{
		// Token: 0x1700008A RID: 138
		// (get) Token: 0x0600033A RID: 826 RVA: 0x0000FBF8 File Offset: 0x0000EBF8
		// (set) Token: 0x0600033B RID: 827 RVA: 0x0000FC10 File Offset: 0x0000EC10
		[XmlIgnore]
		public ResponseContext.EnumReturnType ReturnedObjectType
		{
			get
			{
				return this.m_returnedObjectType;
			}
			set
			{
				this.m_returnedObjectType = value;
			}
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x0600033C RID: 828 RVA: 0x0000FC1C File Offset: 0x0000EC1C
		// (set) Token: 0x0600033D RID: 829 RVA: 0x0000FC34 File Offset: 0x0000EC34
		[XmlAttribute]
		public int ReturnedObjectTypeInt
		{
			get
			{
				return (int)this.m_returnedObjectType;
			}
			set
			{
				this.m_returnedObjectType = (ResponseContext.EnumReturnType)value;
			}
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x0600033E RID: 830 RVA: 0x0000FC40 File Offset: 0x0000EC40
		// (set) Token: 0x0600033F RID: 831 RVA: 0x0000FC58 File Offset: 0x0000EC58
		[XmlElement("ReturnedReportPartNavigationResult", typeof(ReportPartNavigationResult))]
		[XmlElement("ReturnedDataSet", typeof(DataSet))]
		[XmlElement("ReturnedString", typeof(string))]
		[XmlElement("ReturnedInt", typeof(int))]
		[XmlElement("ReturnedTotallerNodeID", typeof(TotallerNodeID))]
		[XmlElement("ReturnedReportInfo", typeof(ReportInfo))]
		[XmlElement("ReturnedReportPartIDsHolder", typeof(ReportPartIDsHolder))]
		public object ReturnedObject
		{
			get
			{
				return this.m_Object;
			}
			set
			{
				this.m_Object = value;
			}
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x06000340 RID: 832 RVA: 0x0000FC64 File Offset: 0x0000EC64
		// (set) Token: 0x06000341 RID: 833 RVA: 0x0000FC7C File Offset: 0x0000EC7C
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

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x06000342 RID: 834 RVA: 0x0000FC88 File Offset: 0x0000EC88
		// (set) Token: 0x06000343 RID: 835 RVA: 0x0000FCA0 File Offset: 0x0000ECA0
		[XmlAttribute]
		public string ExceptionTypeName
		{
			get
			{
				return this.m_sExceptionTypeName;
			}
			set
			{
				this.m_sExceptionTypeName = value;
			}
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x06000344 RID: 836 RVA: 0x0000FCAC File Offset: 0x0000ECAC
		// (set) Token: 0x06000345 RID: 837 RVA: 0x0000FCC4 File Offset: 0x0000ECC4
		[XmlElement(typeof(RequestErrorInfo))]
		public RequestErrorInfo ErrorInfo
		{
			get
			{
				return this.m_errorInfo;
			}
			set
			{
				this.m_errorInfo = value;
			}
		}

		// Token: 0x06000346 RID: 838 RVA: 0x0000FCD0 File Offset: 0x0000ECD0
		public void SetErrorInfo(string sErrorMsg)
		{
			if (this.ErrorInfo == null)
			{
				this.ErrorInfo = new RequestErrorInfo();
			}
			this.ErrorInfo.ErrorMsg = sErrorMsg;
		}

		// Token: 0x04000C08 RID: 3080
		protected RequestErrorInfo m_errorInfo = null;

		// Token: 0x04000C09 RID: 3081
		protected ResponseContext.EnumReturnType m_returnedObjectType = ResponseContext.EnumReturnType.NORMAL;

		// Token: 0x04000C0A RID: 3082
		protected object m_Object = null;

		// Token: 0x04000C0B RID: 3083
		protected NameValuePairs m_ExtraData = new NameValuePairs();

		// Token: 0x04000C0C RID: 3084
		protected string m_sExceptionTypeName = null;

		// Token: 0x020000ED RID: 237
		public enum EnumReturnType
		{
			// Token: 0x04000C0E RID: 3086
			[XmlEnum("normal")]
			NORMAL,
			// Token: 0x04000C0F RID: 3087
			[XmlEnum("byteArrayInString")]
			BYTEARRAYINSTRING
		}
	}
}
