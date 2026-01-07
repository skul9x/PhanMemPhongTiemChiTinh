using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing.Design;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Soap;
using System.Security.Permissions;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace CrystalDecisions.ReportAppServer
{
	// Token: 0x02000088 RID: 136
	[DesignerCategory("Component")]
	[TypeConverter(typeof(ExpandableObjectConverter))]
	[Serializable]
	public class ReportID : ISerializable, ICustomTypeDescriptor, ICloneable
	{
		// Token: 0x06000609 RID: 1545 RVA: 0x0001E0E1 File Offset: 0x0001D0E1
		public ReportID()
		{
		}

		// Token: 0x0600060A RID: 1546 RVA: 0x0001E114 File Offset: 0x0001D114
		internal ReportID(ReportID reportID) : this()
		{
			this.DocumentUri = reportID.DocumentUri;
			this.LogonInfo = new InternalEnterpriseLogonInfo(reportID.LogonInfo);
			this.ReportAppServer = reportID.ReportAppServer;
			this.UriIsUserEditable = reportID.UriIsUserEditable;
		}

		// Token: 0x0600060B RID: 1547 RVA: 0x0001E163 File Offset: 0x0001D163
		[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
		public ReportID(SerializationInfo info, StreamingContext context) : this()
		{
			this.Deserialize(info, context);
		}

		// Token: 0x1700020F RID: 527
		// (get) Token: 0x0600060C RID: 1548 RVA: 0x0001E178 File Offset: 0x0001D178
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		internal bool IsEnterpriseManagedDoc
		{
			get
			{
				return SharedUtils.IsEnterpriseUri(this.DocumentUri);
			}
		}

		// Token: 0x17000210 RID: 528
		// (get) Token: 0x0600060D RID: 1549 RVA: 0x0001E198 File Offset: 0x0001D198
		// (set) Token: 0x0600060E RID: 1550 RVA: 0x0001E1B0 File Offset: 0x0001D1B0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[CREngineResDescription("IDS_ENTRPT_LOGONINFO")]
		[Browsable(true)]
		[TypeConverter(typeof(ExpandableObjectConverter))]
		public InternalEnterpriseLogonInfo LogonInfo
		{
			get
			{
				return this.m_logonInfo;
			}
			set
			{
				this.m_logonInfo = value;
			}
		}

		// Token: 0x17000211 RID: 529
		// (get) Token: 0x0600060F RID: 1551 RVA: 0x0001E1BC File Offset: 0x0001D1BC
		// (set) Token: 0x06000610 RID: 1552 RVA: 0x0001E1D4 File Offset: 0x0001D1D4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		[Browsable(true)]
		[Editor(typeof(DocumentUriEditor), typeof(UITypeEditor))]
		[CREngineResDescription("IDS_ENTRPT_DOCUMENTURI")]
		public string DocumentUri
		{
			get
			{
				return this.m_sDocumentUri;
			}
			set
			{
				this.m_sDocumentUri = SharedUtils.MakeRasSdkIfNeeded(value);
			}
		}

		// Token: 0x17000212 RID: 530
		// (get) Token: 0x06000611 RID: 1553 RVA: 0x0001E1E4 File Offset: 0x0001D1E4
		// (set) Token: 0x06000612 RID: 1554 RVA: 0x0001E1FC File Offset: 0x0001D1FC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool UriIsUserEditable
		{
			get
			{
				return this.m_bUriIsUserEditable;
			}
			set
			{
				this.m_bUriIsUserEditable = value;
			}
		}

		// Token: 0x17000213 RID: 531
		// (get) Token: 0x06000613 RID: 1555 RVA: 0x0001E208 File Offset: 0x0001D208
		// (set) Token: 0x06000614 RID: 1556 RVA: 0x0001E220 File Offset: 0x0001D220
		[Browsable(true)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		[CREngineResDescription("IDS_ENTRPT_RPTAPPSERVER")]
		public virtual string ReportAppServer
		{
			get
			{
				return this.m_sReportAppServer;
			}
			set
			{
				this.m_sReportAppServer = value;
			}
		}

		// Token: 0x06000615 RID: 1557 RVA: 0x0001E22C File Offset: 0x0001D22C
		public virtual AttributeCollection GetAttributes()
		{
			return TypeDescriptor.GetAttributes(this, true);
		}

		// Token: 0x06000616 RID: 1558 RVA: 0x0001E248 File Offset: 0x0001D248
		public virtual string GetClassName()
		{
			return TypeDescriptor.GetClassName(this, true);
		}

		// Token: 0x06000617 RID: 1559 RVA: 0x0001E264 File Offset: 0x0001D264
		public virtual string GetComponentName()
		{
			return TypeDescriptor.GetComponentName(this, true);
		}

		// Token: 0x06000618 RID: 1560 RVA: 0x0001E280 File Offset: 0x0001D280
		public virtual TypeConverter GetConverter()
		{
			return TypeDescriptor.GetConverter(this, true);
		}

		// Token: 0x06000619 RID: 1561 RVA: 0x0001E29C File Offset: 0x0001D29C
		public virtual EventDescriptor GetDefaultEvent()
		{
			return TypeDescriptor.GetDefaultEvent(this, true);
		}

		// Token: 0x0600061A RID: 1562 RVA: 0x0001E2B8 File Offset: 0x0001D2B8
		public virtual PropertyDescriptor GetDefaultProperty()
		{
			return TypeDescriptor.GetDefaultProperty(this, true);
		}

		// Token: 0x0600061B RID: 1563 RVA: 0x0001E2D4 File Offset: 0x0001D2D4
		public virtual object GetEditor(Type editorBaseType)
		{
			return TypeDescriptor.GetEditor(this, editorBaseType, true);
		}

		// Token: 0x0600061C RID: 1564 RVA: 0x0001E2F0 File Offset: 0x0001D2F0
		public virtual EventDescriptorCollection GetEvents()
		{
			return TypeDescriptor.GetEvents(this, true);
		}

		// Token: 0x0600061D RID: 1565 RVA: 0x0001E30C File Offset: 0x0001D30C
		public virtual EventDescriptorCollection GetEvents(Attribute[] attributes)
		{
			return TypeDescriptor.GetEvents(this, attributes, true);
		}

		// Token: 0x0600061E RID: 1566 RVA: 0x0001E328 File Offset: 0x0001D328
		public virtual PropertyDescriptorCollection GetProperties()
		{
			return this.GetPropertyDescriptorCollection(null, this);
		}

		// Token: 0x0600061F RID: 1567 RVA: 0x0001E344 File Offset: 0x0001D344
		public virtual PropertyDescriptorCollection GetProperties(Attribute[] attributes)
		{
			return this.GetPropertyDescriptorCollection(attributes, this);
		}

		// Token: 0x06000620 RID: 1568 RVA: 0x0001E360 File Offset: 0x0001D360
		internal PropertyDescriptorCollection GetPropertyDescriptorCollection(Attribute[] attributes, object propertyOwner)
		{
			PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(propertyOwner, attributes, true);
			bool uriIsUserEditable = this.UriIsUserEditable;
			PropertyDescriptorCollection result;
			if (uriIsUserEditable)
			{
				result = properties;
			}
			else
			{
				bool isEnterpriseManagedDoc = this.IsEnterpriseManagedDoc;
				ArrayList arrayList = new ArrayList();
				for (int i = 0; i < properties.Count; i++)
				{
					PropertyDescriptor propertyDescriptor = properties[i];
					if (string.Equals(propertyDescriptor.Name, "DocumentUri"))
					{
						DocumentUriPropertyDescriptor value = new DocumentUriPropertyDescriptor(propertyDescriptor);
						arrayList.Add(value);
					}
					else if (!isEnterpriseManagedDoc || !string.Equals(propertyDescriptor.Name, "ReportAppServer"))
					{
						if (isEnterpriseManagedDoc || !string.Equals(propertyDescriptor.Name, "LogonInfo"))
						{
							arrayList.Add(propertyDescriptor);
						}
					}
				}
				PropertyDescriptor[] properties2 = (PropertyDescriptor[])arrayList.ToArray(typeof(PropertyDescriptor));
				PropertyDescriptorCollection propertyDescriptorCollection = new PropertyDescriptorCollection(properties2);
				result = propertyDescriptorCollection;
			}
			return result;
		}

		// Token: 0x06000621 RID: 1569 RVA: 0x0001E478 File Offset: 0x0001D478
		public virtual object GetPropertyOwner(PropertyDescriptor pd)
		{
			return this;
		}

		// Token: 0x06000622 RID: 1570 RVA: 0x0001E48C File Offset: 0x0001D48C
		public virtual object Clone()
		{
			return new ReportID(this);
		}

		// Token: 0x06000623 RID: 1571 RVA: 0x0001E4A4 File Offset: 0x0001D4A4
		[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
		public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			this.Serialize(info, context);
		}

		// Token: 0x06000624 RID: 1572 RVA: 0x0001E4B0 File Offset: 0x0001D4B0
		[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
		internal void Serialize(SerializationInfo info, StreamingContext context)
		{
			if (context.GetHashCode() == 0)
			{
			}
			StreamReader streamReader = null;
			try
			{
				MemoryStream memoryStream = new MemoryStream();
				SoapFormatter soapFormatter = new SoapFormatter();
				soapFormatter.Serialize(memoryStream, this.LogonInfo);
				memoryStream.Seek(0L, SeekOrigin.Begin);
				streamReader = new StreamReader(memoryStream);
				string value = streamReader.ReadToEnd();
				info.AddValue(ReportID.TAG_ENTRPTDOC_DOCUMENTURI, this.DocumentUri);
				info.AddValue(ReportID.TAG_ENTRPTDOC_REPORTAPPSERVER, this.ReportAppServer);
				info.AddValue(ReportID.TAG_ENTRPTDOC_URIISUSEREDITABLE, this.UriIsUserEditable);
				info.AddValue(ReportID.TAG_ENTRPTDOC_LOGONINFO, value);
			}
			catch
			{
			}
			finally
			{
				if (streamReader != null)
				{
					streamReader.Close();
				}
			}
		}

		// Token: 0x06000625 RID: 1573 RVA: 0x0001E594 File Offset: 0x0001D594
		[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
		internal void Deserialize(SerializationInfo info, StreamingContext context)
		{
			if (context.GetHashCode() == 0)
			{
			}
			StreamWriter streamWriter = null;
			try
			{
				this.DocumentUri = info.GetString(ReportID.TAG_ENTRPTDOC_DOCUMENTURI);
				this.ReportAppServer = info.GetString(ReportID.TAG_ENTRPTDOC_REPORTAPPSERVER);
				this.UriIsUserEditable = info.GetBoolean(ReportID.TAG_ENTRPTDOC_URIISUSEREDITABLE);
				string @string = info.GetString(ReportID.TAG_ENTRPTDOC_LOGONINFO);
				MemoryStream memoryStream = new MemoryStream();
				streamWriter = new StreamWriter(memoryStream);
				streamWriter.Write(@string);
				streamWriter.Flush();
				memoryStream.Seek(0L, SeekOrigin.Begin);
				SoapFormatter soapFormatter = new SoapFormatter();
				this.LogonInfo = (InternalEnterpriseLogonInfo)soapFormatter.Deserialize(memoryStream);
			}
			catch
			{
			}
			finally
			{
				if (streamWriter != null)
				{
					streamWriter.Close();
				}
			}
		}

		// Token: 0x0400044A RID: 1098
		protected static readonly string TAG_ENTRPTDOC_DOCUMENTURI = "ENTRPTDOC_DOCUMENTURI";

		// Token: 0x0400044B RID: 1099
		protected static readonly string TAG_ENTRPTDOC_REPORTAPPSERVER = "ENTRPTDOC_REPORTAPPSERVER";

		// Token: 0x0400044C RID: 1100
		protected static readonly string TAG_ENTRPTDOC_LOGONINFO = "ENTRPTDOC_LOGONINFO";

		// Token: 0x0400044D RID: 1101
		protected static readonly string TAG_ENTRPTDOC_URIISUSEREDITABLE = "ENTRPTDOC_URIISUSEREDITABLE";

		// Token: 0x0400044E RID: 1102
		protected string m_sDocumentUri = string.Empty;

		// Token: 0x0400044F RID: 1103
		protected string m_sReportAppServer = string.Empty;

		// Token: 0x04000450 RID: 1104
		protected InternalEnterpriseLogonInfo m_logonInfo = new InternalEnterpriseLogonInfo();

		// Token: 0x04000451 RID: 1105
		protected bool m_bUriIsUserEditable = true;
	}
}
