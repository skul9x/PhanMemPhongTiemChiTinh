using System;
using System.Collections;
using System.ComponentModel;
using System.Text;
using System.Web.UI;
using CrystalDecisions.ReportAppServer;

namespace CrystalDecisions.Web
{
	// Token: 0x02000058 RID: 88
	public class ReportSourceHierarchicalEnumerable : IHierarchicalEnumerable, IEnumerable
	{
		// Token: 0x06000582 RID: 1410 RVA: 0x0001F2AC File Offset: 0x0001E2AC
		public ReportSourceHierarchicalEnumerable(ReportSourceHierarchicalView parentView, CrystalReportDataViewEnumerator rptDataViewEnumerator, CrystalReportSource rptSource)
		{
			this.m_ParentView = parentView;
			this.m_RptDVEnum = rptDataViewEnumerator;
			this.m_RptSourceControl = rptSource;
			this.m_MaxGroupLevel = this.m_RptSourceControl.ReportDocument.DataDefinition.Groups.Count;
			this.m_nodeIndex = 0;
		}

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x06000583 RID: 1411 RVA: 0x0001F334 File Offset: 0x0001E334
		// (set) Token: 0x06000584 RID: 1412 RVA: 0x0001F34C File Offset: 0x0001E34C
		public string CurrentPath
		{
			get
			{
				return this.m_CurrentPath;
			}
			set
			{
				this.m_CurrentPath = value;
				this.m_chPathSeparator = '-';
				if (this.m_CurrentPath != null)
				{
					int num = this.m_CurrentPath.IndexOf('/');
					if (num >= 0)
					{
						this.m_chPathSeparator = '/';
					}
				}
			}
		}

		// Token: 0x06000585 RID: 1413 RVA: 0x0001F398 File Offset: 0x0001E398
		public IHierarchyData GetHierarchyData(object enumeratedItem)
		{
			IHierarchyData result;
			if (this.m_RptSourceControl == null)
			{
				result = null;
			}
			else
			{
				ReportSourceHierarchicalData reportSourceHierarchicalData = new ReportSourceHierarchicalData(this.m_ParentView, enumeratedItem, this.m_RptSourceControl);
				reportSourceHierarchicalData.Path = this.buildNodePath(this.m_nodeIndex, enumeratedItem);
				reportSourceHierarchicalData.HasChildren = this.hasChildren(reportSourceHierarchicalData.Path);
				this.m_nodeIndex++;
				result = reportSourceHierarchicalData;
			}
			return result;
		}

		// Token: 0x06000586 RID: 1414 RVA: 0x0001F408 File Offset: 0x0001E408
		public IEnumerator GetEnumerator()
		{
			return this.m_RptDVEnum;
		}

		// Token: 0x06000587 RID: 1415 RVA: 0x0001F420 File Offset: 0x0001E420
		private string buildNodePath(int nodeIndex, object enumeratedItem)
		{
			string value = "";
			StringBuilder stringBuilder = new StringBuilder();
			if (this.m_chPathSeparator == '/')
			{
				CrystalReportDataRowView crystalReportDataRowView = enumeratedItem as CrystalReportDataRowView;
				ICustomTypeDescriptor customTypeDescriptor = crystalReportDataRowView;
				if (crystalReportDataRowView != null)
				{
					PropertyDescriptorCollection properties = customTypeDescriptor.GetProperties();
					if (properties.Count > 0)
					{
						object obj = crystalReportDataRowView[0];
						if (obj != null)
						{
							value = obj.ToString();
						}
					}
				}
			}
			else
			{
				value = nodeIndex.ToString();
			}
			if (this.m_CurrentPath == null || this.m_CurrentPath.Length <= 0)
			{
				if (this.m_chPathSeparator == '/')
				{
					stringBuilder.Append(this.m_chPathSeparator);
				}
			}
			else
			{
				stringBuilder.Append(this.m_CurrentPath);
				stringBuilder.Append(this.m_chPathSeparator);
			}
			stringBuilder.Append(value);
			return stringBuilder.ToString();
		}

		// Token: 0x06000588 RID: 1416 RVA: 0x0001F520 File Offset: 0x0001E520
		private bool hasChildren(string path)
		{
			bool result;
			if (this.m_MaxGroupLevel <= 1)
			{
				result = false;
			}
			else if (path == null)
			{
				result = false;
			}
			else
			{
				int num = 0;
				for (int i = 0; i < path.Length; i++)
				{
					if (path[i] == this.m_chPathSeparator)
					{
						num++;
					}
				}
				if (this.m_chPathSeparator == '-')
				{
					num++;
				}
				result = (num < this.m_MaxGroupLevel);
			}
			return result;
		}

		// Token: 0x040002CE RID: 718
		private ReportSourceHierarchicalView m_ParentView = null;

		// Token: 0x040002CF RID: 719
		private CrystalReportDataViewEnumerator m_RptDVEnum = null;

		// Token: 0x040002D0 RID: 720
		private string m_CurrentPath = string.Empty;

		// Token: 0x040002D1 RID: 721
		private CrystalReportSource m_RptSourceControl = null;

		// Token: 0x040002D2 RID: 722
		private int m_nodeIndex = 0;

		// Token: 0x040002D3 RID: 723
		private int m_MaxGroupLevel = 0;

		// Token: 0x040002D4 RID: 724
		private char m_chPathSeparator = '-';
	}
}
