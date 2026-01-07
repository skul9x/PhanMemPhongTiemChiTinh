using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;
using System.Web;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportAppServer.Controllers;
using CrystalDecisions.ReportAppServer.DataDefModel;

namespace CrystalDecisions.ReportAppServer
{
	// Token: 0x0200008C RID: 140
	[DesignerCategory("Component")]
	[TypeConverter(typeof(ExpandableObjectConverter))]
	[ToolboxItem(false)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand)]
	[AspNetHostingPermission(SecurityAction.Demand)]
	[Serializable]
	public class CrystalReportDataView : Component, IList, ICollection, ICloneable, IEnumerable, ISupportInitialize, ICustomTypeDescriptor
	{
		// Token: 0x17000223 RID: 547
		// (get) Token: 0x0600065F RID: 1631 RVA: 0x0001EF48 File Offset: 0x0001DF48
		private static char FIELD_DELIMITER
		{
			get
			{
				return CrystalReportDataView.m_FIELD_DELIMITER;
			}
		}

		// Token: 0x17000224 RID: 548
		// (get) Token: 0x06000660 RID: 1632 RVA: 0x0001EF60 File Offset: 0x0001DF60
		public static string LOWER_RECORDNUMBER
		{
			get
			{
				return CrystalReportDataView.m_LOWER_RECORDNUMBER;
			}
		}

		// Token: 0x06000661 RID: 1633 RVA: 0x0001EF77 File Offset: 0x0001DF77
		protected void ResetTable()
		{
			this.ClearTable();
			this.EnsureTableIsCreated();
		}

		// Token: 0x06000662 RID: 1634 RVA: 0x0001EF88 File Offset: 0x0001DF88
		private void ClearTable()
		{
			if (this.m_dataTable != null)
			{
				this.m_dataTable.Rows.Clear();
			}
			this.m_dataView = null;
			this.m_RowIndex.Clear();
		}

		// Token: 0x06000663 RID: 1635 RVA: 0x0001EFCC File Offset: 0x0001DFCC
		private void EnsureTableIsCreated()
		{
			if (this.m_dataTable == null)
			{
				this.m_dataTable = new DataTable(CrystalReportDataView.TABLENAME);
			}
		}

		// Token: 0x06000664 RID: 1636 RVA: 0x0001EFFC File Offset: 0x0001DFFC
		protected void ResetColumns()
		{
			if (this.m_columns == null)
			{
				this.m_columns = new CrystalReportDataViewColumns();
			}
			else
			{
				this.m_columns.Clear();
			}
		}

		// Token: 0x06000665 RID: 1637 RVA: 0x0001F038 File Offset: 0x0001E038
		public CrystalReportDataView(ReportDocument entRptDocToUse)
		{
			this.m_entRptDoc = entRptDocToUse;
			this.ResetColumns();
			this.ResetTable();
		}

		// Token: 0x06000666 RID: 1638 RVA: 0x0001F0C7 File Offset: 0x0001E0C7
		public CrystalReportDataView(ReportDocument reportDoc, string groupPath, CrystalReportDataViewColumns columns, string toStringFormat) : this(reportDoc)
		{
			((ISupportInitialize)this).BeginInit();
			this.GroupPath = groupPath;
			this.Columns = columns;
			this.ToStringFormat = toStringFormat;
			this.m_entRptDoc.UriIsUserEditable = false;
			((ISupportInitialize)this).EndInit();
		}

		// Token: 0x06000667 RID: 1639 RVA: 0x0001F108 File Offset: 0x0001E108
		public CrystalReportDataView(CrystalReportDataView rptDataView) : this(rptDataView.ReportDocument)
		{
			this.GroupPath = rptDataView.GroupPath;
			this.ToStringFormat = rptDataView.ToStringFormat;
			this.Columns = (CrystalReportDataViewColumns)rptDataView.Columns.Clone();
		}

		// Token: 0x06000668 RID: 1640 RVA: 0x0001F158 File Offset: 0x0001E158
		internal static CrystalReportDataView CreateChild(CrystalReportDataView parentReportDataView)
		{
			return new CrystalReportDataView(parentReportDataView.m_entRptDoc)
			{
				InternalParent = parentReportDataView
			};
		}

		// Token: 0x17000225 RID: 549
		// (get) Token: 0x06000669 RID: 1641 RVA: 0x0001F180 File Offset: 0x0001E180
		// (set) Token: 0x0600066A RID: 1642 RVA: 0x0001F198 File Offset: 0x0001E198
		private CrystalReportDataView InternalParent
		{
			get
			{
				return this.m_parentReportDataView;
			}
			set
			{
				this.m_parentReportDataView = value;
			}
		}

		// Token: 0x17000226 RID: 550
		// (get) Token: 0x0600066B RID: 1643 RVA: 0x0001F1A4 File Offset: 0x0001E1A4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Always)]
		public CrystalReportDataView Parent
		{
			get
			{
				return this.m_parentReportDataView;
			}
		}

		// Token: 0x0600066C RID: 1644 RVA: 0x0001F1BC File Offset: 0x0001E1BC
		public virtual object Clone()
		{
			return new CrystalReportDataView(this);
		}

		// Token: 0x0600066D RID: 1645 RVA: 0x0001F1D4 File Offset: 0x0001E1D4
		protected override void Dispose(bool bDisposeManaged)
		{
			this.m_entRptDoc = null;
			base.Dispose(bDisposeManaged);
		}

		// Token: 0x17000227 RID: 551
		// (get) Token: 0x0600066E RID: 1646 RVA: 0x0001F1E8 File Offset: 0x0001E1E8
		// (set) Token: 0x0600066F RID: 1647 RVA: 0x0001F200 File Offset: 0x0001E200
		[DefaultValue("")]
		[CREngineResDescription("IDS_REPORTDATAVIEW_GROUPPATH")]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		public string GroupPath
		{
			get
			{
				return this.m_sGroupPath;
			}
			set
			{
				if (this.m_sGroupPath == null || !this.m_sGroupPath.Equals(value))
				{
					this.m_sGroupPath = value.TrimStart(null);
					this.Refresh();
				}
			}
		}

		// Token: 0x17000228 RID: 552
		// (get) Token: 0x06000670 RID: 1648 RVA: 0x0001F240 File Offset: 0x0001E240
		// (set) Token: 0x06000671 RID: 1649 RVA: 0x0001F258 File Offset: 0x0001E258
		[CREngineResDescription("IDS_REPORTDATAVIEW_TOSTRINGFORMAT")]
		[DefaultValue("")]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		public string ToStringFormat
		{
			get
			{
				return this.m_sToStringFormat;
			}
			set
			{
				this.m_sToStringFormat = value;
			}
		}

		// Token: 0x17000229 RID: 553
		// (get) Token: 0x06000672 RID: 1650 RVA: 0x0001F264 File Offset: 0x0001E264
		// (set) Token: 0x06000673 RID: 1651 RVA: 0x0001F27C File Offset: 0x0001E27C
		[CREngineResDescription("IDS_REPORTDATAVIEW_COLUMNS")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Browsable(false)]
		public CrystalReportDataViewColumns Columns
		{
			get
			{
				return this.m_columns;
			}
			set
			{
				this.m_columns = value;
			}
		}

		// Token: 0x1700022A RID: 554
		// (get) Token: 0x06000674 RID: 1652 RVA: 0x0001F288 File Offset: 0x0001E288
		// (set) Token: 0x06000675 RID: 1653 RVA: 0x0001F2AC File Offset: 0x0001E2AC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public ReportDocument InternalReportDocument
		{
			get
			{
				this.m_entRptDoc.EnsureReportIsLoaded();
				return this.m_entRptDoc;
			}
			set
			{
				this.m_entRptDoc = value;
			}
		}

		// Token: 0x1700022B RID: 555
		// (get) Token: 0x06000676 RID: 1654 RVA: 0x0001F2B8 File Offset: 0x0001E2B8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[EditorBrowsable(EditorBrowsableState.Always)]
		[Browsable(false)]
		public ReportDocument ReportDocument
		{
			get
			{
				return this.InternalReportDocument;
			}
		}

		// Token: 0x06000677 RID: 1655 RVA: 0x0001F2D0 File Offset: 0x0001E2D0
		public static explicit operator DataView(CrystalReportDataView rptDataView)
		{
			return rptDataView.DataView;
		}

		// Token: 0x1700022C RID: 556
		// (get) Token: 0x06000678 RID: 1656 RVA: 0x0001F2E8 File Offset: 0x0001E2E8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public DataView DataView
		{
			get
			{
				DataView dataView;
				if (this.m_dataView != null)
				{
					dataView = this.m_dataView;
				}
				else
				{
					this.EnsureDataTableIsFilled();
					this.m_dataView = this.m_dataTable.DefaultView;
					dataView = this.m_dataView;
				}
				return dataView;
			}
		}

		// Token: 0x1700022D RID: 557
		// (get) Token: 0x06000679 RID: 1657 RVA: 0x0001F330 File Offset: 0x0001E330
		protected IList InternalList
		{
			get
			{
				return this.DataView;
			}
		}

		// Token: 0x1700022E RID: 558
		// (get) Token: 0x0600067A RID: 1658 RVA: 0x0001F348 File Offset: 0x0001E348
		protected ICollection InternalCollection
		{
			get
			{
				return this.DataView;
			}
		}

		// Token: 0x1700022F RID: 559
		// (get) Token: 0x0600067B RID: 1659 RVA: 0x0001F360 File Offset: 0x0001E360
		protected IEnumerable InternalEnumerable
		{
			get
			{
				return this.DataView;
			}
		}

		// Token: 0x0600067C RID: 1660 RVA: 0x0001F378 File Offset: 0x0001E378
		private void EnsureDataTableIsFilled()
		{
			if (!this.m_bReEnteredThisObject)
			{
				if (this.m_bIsDirty)
				{
					if (!this.m_bInitializing)
					{
						this.EnsureTableIsCreated();
						ReportDocument internalReportDocument = this.InternalReportDocument;
						if (internalReportDocument != null)
						{
							ISite site = this.Site;
							if (site != null && site.DesignMode)
							{
								if (!internalReportDocument.HasSavedData)
								{
									internalReportDocument.ReportOptions.EnableUseDummyData = true;
								}
							}
							RowsetController rowsetController = internalReportDocument.InternalReportClientDocument.RowsetController;
							DataTable dataTable = new DataTable(CrystalReportDataView.TABLENAME);
							RowsetMetaData rowsetMetaData = null;
							Fields fields = null;
							ISCRGroupPath iscrgroupPath = null;
							ISCRRowsetCursor iscrrowsetCursor = null;
							ISCRFields iscrfields = null;
							ISCRField iscrfield = null;
							ISCRRecord iscrrecord = null;
							ISCRSummaryField iscrsummaryField = null;
							this.m_bReEnteredThisObject = true;
							try
							{
								iscrgroupPath = this.GetEromGroupPath();
								iscrrowsetCursor = rowsetController.CreateCursor(iscrgroupPath, null, 0);
								iscrfields = iscrrowsetCursor.Rowset.MetaData.DataFields;
								bool flag = false;
								this.GetVisibleFieldInfo(ref flag);
								int count;
								int i;
								if (flag)
								{
									count = iscrfields.Count;
									string normalizedGroupPath = this.NormalizedGroupPath;
									i = 0;
									while (i < count)
									{
										ISCRField iscrfield2 = iscrfields[i];
										if (normalizedGroupPath.Length != 0 || !(iscrfield2 is ISCRSummaryField))
										{
											goto IL_172;
										}
										iscrsummaryField = (iscrfield2 as ISCRSummaryField);
										if (iscrsummaryField.Group != null)
										{
											goto IL_172;
										}
										IL_196:
										i++;
										continue;
										IL_172:
										string formulaForm = iscrfield2.FormulaForm;
										string sDisplayName = iscrfield2.get_DisplayName(2, 1024);
										this.AddToVisibleFields(formulaForm, sDisplayName);
										goto IL_196;
									}
								}
								iscrfield = null;
								fields = new FieldsClass();
								i = 0;
								count = this.m_columns.Count;
								while (i < count)
								{
									if (this.m_columns[i] != null && this.m_columns[i].Name.Length != 0 && this.m_columns[i].Visible)
									{
										int num = iscrfields.Find(this.m_columns[i].Name, 4, 1024);
										if (num >= 0)
										{
											iscrfield = iscrfields[num];
											if (iscrfield != null)
											{
												fields.Add(iscrfield);
												DataColumn dataColumn = ConvertDotNetToErom.EromFieldToDotNetDataColumn(iscrfield);
												string text = this.m_columns[i].DisplayName;
												text = text.Replace(',', ';');
												dataColumn.ColumnName = text;
												dataTable.Columns.Add(dataColumn);
											}
										}
									}
									i++;
								}
								rowsetMetaData = new RowsetMetaDataClass();
								rowsetMetaData.DataFields = fields;
								iscrrowsetCursor = rowsetController.CreateCursor(iscrgroupPath, rowsetMetaData, 0);
								iscrrowsetCursor.MoveFirst();
								while (!iscrrowsetCursor.IsEOF)
								{
									iscrrecord = iscrrowsetCursor.CurrentRecord;
									DataRow dataRow = dataTable.NewRow();
									int count2 = dataTable.Columns.Count;
									for (i = 0; i < count2; i++)
									{
										object value = iscrrecord[i];
										dataRow[i] = value;
									}
									dataTable.Rows.Add(dataRow);
									iscrrowsetCursor.MoveNext();
								}
							}
							catch (COMException ex)
							{
								if (ex.ErrorCode == -2147483078)
								{
									throw new InvalidGroupException(CREngineRes.GetString("IDS_ERROR_INVALIDGROUP"), EngineExceptionErrorID.InvalidGroup, ex);
								}
								throw;
							}
							finally
							{
								this.m_bReEnteredThisObject = false;
								this.m_bIsDirty = false;
								if (iscrgroupPath != null && Marshal.IsComObject(iscrgroupPath))
								{
									Marshal.ReleaseComObject(iscrgroupPath);
									iscrgroupPath = null;
								}
								if (iscrrecord != null && Marshal.IsComObject(iscrrecord))
								{
									Marshal.ReleaseComObject(iscrrecord);
									iscrrecord = null;
								}
								if (iscrfield != null && Marshal.IsComObject(iscrfield))
								{
									Marshal.ReleaseComObject(iscrfield);
									iscrfield = null;
								}
								if (iscrsummaryField != null && Marshal.IsComObject(iscrsummaryField))
								{
									Marshal.ReleaseComObject(iscrsummaryField);
									iscrsummaryField = null;
								}
								if (fields != null && Marshal.IsComObject(fields))
								{
									Marshal.ReleaseComObject(fields);
									fields = null;
								}
								if (iscrfields != null && Marshal.IsComObject(iscrfields))
								{
									Marshal.ReleaseComObject(iscrfields);
									iscrfields = null;
								}
								if (rowsetMetaData != null && Marshal.IsComObject(rowsetMetaData))
								{
									Marshal.ReleaseComObject(rowsetMetaData);
									rowsetMetaData = null;
								}
								if (iscrrowsetCursor != null && Marshal.IsComObject(iscrrowsetCursor))
								{
									Marshal.ReleaseComObject(iscrrowsetCursor);
									iscrrowsetCursor = null;
								}
								this.m_dataTable = dataTable;
								this.m_dataView = this.m_dataTable.DefaultView;
								this.BuildRowIndex();
							}
						}
					}
				}
			}
		}

		// Token: 0x17000230 RID: 560
		// (get) Token: 0x0600067D RID: 1661 RVA: 0x0001F8AC File Offset: 0x0001E8AC
		private string NormalizedGroupPath
		{
			get
			{
				string text = this.GroupPath;
				if (text != null && text.Equals("/"))
				{
					text = "";
				}
				return text;
			}
		}

		// Token: 0x0600067E RID: 1662 RVA: 0x0001F8E8 File Offset: 0x0001E8E8
		private ISCRGroupPath GetEromGroupPath()
		{
			ISCRGroupPath iscrgroupPath = new GroupPathClass();
			string normalizedGroupPath = this.NormalizedGroupPath;
			if (this.InternalReportDocument.ReportOptions.EnableUseDummyData && base.DesignMode)
			{
				if (normalizedGroupPath.Length == 0 || normalizedGroupPath.StartsWith("/"))
				{
					int num = 0;
					foreach (char c in normalizedGroupPath)
					{
						if (c == '/')
						{
							num++;
						}
					}
					StringBuilder stringBuilder = new StringBuilder(num * 2);
					for (int j = 0; j < num; j++)
					{
						stringBuilder.Append("/*");
					}
					iscrgroupPath.FromString(stringBuilder.ToString());
				}
				else
				{
					StringBuilder stringBuilder = new StringBuilder("/*");
					int num = 0;
					foreach (char c in normalizedGroupPath)
					{
						if (c == '-')
						{
							num++;
						}
					}
					for (int j = 0; j < num; j++)
					{
						stringBuilder.Append("/*");
					}
					iscrgroupPath.FromString(stringBuilder.ToString());
				}
			}
			else
			{
				iscrgroupPath.FromString(normalizedGroupPath);
			}
			return iscrgroupPath;
		}

		// Token: 0x0600067F RID: 1663 RVA: 0x0001FA58 File Offset: 0x0001EA58
		public override string ToString()
		{
			string result;
			if (this.m_sParentGroupData != null && this.m_sParentGroupData.Length > 0)
			{
				result = this.m_sParentGroupData;
			}
			else
			{
				ReportDocument internalReportDocument = this.InternalReportDocument;
				if (!internalReportDocument.IsLoaded)
				{
					result = string.Empty;
				}
				else
				{
					ISCRDataDefinition iscrdataDefinition = null;
					ISCRGroup iscrgroup = null;
					ISCRField iscrfield = null;
					ISCRFields iscrfields = null;
					ISCRField iscrfield2 = null;
					RowsetMetaData rowsetMetaData = null;
					ISCRSummaryField iscrsummaryField = null;
					ISCRGroup iscrgroup2 = null;
					ISCRFields iscrfields2 = null;
					ISCRField iscrfield3 = null;
					ISCRGroupPath iscrgroupPath = null;
					ISCRRecord iscrrecord = null;
					RowsetController rowsetController = internalReportDocument.InternalReportClientDocument.RowsetController;
					ISCRRowsetCursor iscrrowsetCursor = null;
					try
					{
						iscrdataDefinition = internalReportDocument.InternalReportClientDocument.DataDefinition;
						char[] separator = new char[]
						{
							'-'
						};
						string[] array = this.NormalizedGroupPath.Split(separator);
						int num = array.Length - 1;
						iscrgroup = iscrdataDefinition.Groups[num];
						iscrfield = iscrgroup.ConditionField;
						iscrfields = iscrdataDefinition.ResultFields;
						int count = iscrfields.Count;
						rowsetMetaData = new RowsetMetaDataClass();
						if (this.NormalizedGroupPath.Length > 0)
						{
							rowsetMetaData.DataFields.Add(iscrfield);
						}
						for (int i = 0; i < count; i++)
						{
							iscrfield2 = iscrfields[i];
							if (iscrfield2 is ISCRSummaryField)
							{
								iscrsummaryField = (iscrfield2 as ISCRSummaryField);
								iscrgroup2 = iscrsummaryField.Group;
								if (iscrgroup2 == null && this.NormalizedGroupPath.Length == 0)
								{
									rowsetMetaData.DataFields.Add(iscrfield2);
								}
								if (iscrgroup2 != null && this.NormalizedGroupPath.Length > 0)
								{
									if (iscrfield.Equals(iscrgroup2.ConditionField))
									{
										rowsetMetaData.DataFields.Add(iscrfield2);
									}
								}
							}
						}
						iscrgroupPath = this.GetEromGroupPath();
						iscrrowsetCursor = rowsetController.CreateCursor(iscrgroupPath, rowsetMetaData, 0);
						iscrrowsetCursor.MoveFirst();
						if (!iscrrowsetCursor.IsEOF)
						{
							iscrrecord = iscrrowsetCursor.CurrentRecord;
							int num2 = iscrrecord.Count - 1;
							object[] array2 = new object[num2];
							for (int i = 0; i < num2; i++)
							{
								object obj = iscrrecord[i];
								array2[i] = obj;
							}
							this.m_sParentGroupData = this.FormatCellData(array2);
						}
					}
					finally
					{
						if (iscrrowsetCursor != null && Marshal.IsComObject(iscrrowsetCursor))
						{
							Marshal.ReleaseComObject(iscrrowsetCursor);
							iscrrowsetCursor = null;
						}
						if (rowsetController != null && Marshal.IsComObject(rowsetController))
						{
							Marshal.ReleaseComObject(rowsetController);
							rowsetController = null;
						}
						if (iscrrecord != null && Marshal.IsComObject(iscrrecord))
						{
							Marshal.ReleaseComObject(iscrrecord);
							iscrrecord = null;
						}
						if (iscrgroupPath != null && Marshal.IsComObject(iscrgroupPath))
						{
							Marshal.ReleaseComObject(iscrgroupPath);
							iscrgroupPath = null;
						}
						if (iscrfield3 != null && Marshal.IsComObject(iscrfield3))
						{
							Marshal.ReleaseComObject(iscrfield3);
							iscrfield3 = null;
						}
						if (iscrfields2 != null && Marshal.IsComObject(iscrfields2))
						{
							Marshal.ReleaseComObject(iscrfields2);
							iscrfields2 = null;
						}
						if (iscrgroup2 != null && Marshal.IsComObject(iscrgroup2))
						{
							Marshal.ReleaseComObject(iscrgroup2);
							iscrgroup2 = null;
						}
						if (iscrsummaryField != null && Marshal.IsComObject(iscrsummaryField))
						{
							Marshal.ReleaseComObject(iscrsummaryField);
							iscrsummaryField = null;
						}
						if (rowsetMetaData != null && Marshal.IsComObject(rowsetMetaData))
						{
							Marshal.ReleaseComObject(rowsetMetaData);
							rowsetMetaData = null;
						}
						if (iscrfield2 != null && Marshal.IsComObject(iscrfield2))
						{
							Marshal.ReleaseComObject(iscrfield2);
							iscrfield2 = null;
						}
						if (iscrfields != null && Marshal.IsComObject(iscrfields))
						{
							Marshal.ReleaseComObject(iscrfields);
							iscrfields = null;
						}
						if (iscrfield != null && Marshal.IsComObject(iscrfield))
						{
							Marshal.ReleaseComObject(iscrfield);
							iscrfield = null;
						}
						if (iscrgroup != null && Marshal.IsComObject(iscrgroup))
						{
							Marshal.ReleaseComObject(iscrgroup);
							iscrgroup = null;
						}
						if (iscrdataDefinition != null && Marshal.IsComObject(iscrdataDefinition))
						{
							Marshal.ReleaseComObject(iscrdataDefinition);
							iscrdataDefinition = null;
						}
					}
					result = this.m_sParentGroupData;
				}
			}
			return result;
		}

		// Token: 0x06000680 RID: 1664 RVA: 0x0001FEE0 File Offset: 0x0001EEE0
		private void BuildRowIndex()
		{
			DataView dataView = this.DataView;
			int count = dataView.Count;
			for (int i = 0; i < count; i++)
			{
				DataRowView dataRowView = dataView[i];
				string groupNameFromRow = CrystalReportDataRowView.GetGroupNameFromRow(dataRowView);
				this.m_RowIndex[groupNameFromRow] = dataRowView;
			}
		}

		// Token: 0x06000681 RID: 1665 RVA: 0x0001FF38 File Offset: 0x0001EF38
		internal string FormatCellData(object[] objCells)
		{
			string result = string.Empty;
			if (this.m_sToStringFormat != null && this.m_sToStringFormat.Length > 0)
			{
				result = string.Format(this.m_sToStringFormat, objCells);
			}
			else if (objCells.Length > 0)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(objCells[0]);
				for (int i = 1; i < objCells.Length; i++)
				{
					if (i == 1)
					{
						stringBuilder.Append(": ");
					}
					else
					{
						stringBuilder.Append(", ");
					}
					stringBuilder.Append(objCells[i]);
				}
				result = stringBuilder.ToString();
			}
			return result;
		}

		// Token: 0x06000682 RID: 1666 RVA: 0x0001FFFC File Offset: 0x0001EFFC
		protected void GetVisibleFieldInfo(ref bool bShowAllFields)
		{
			bShowAllFields = false;
			if (this.m_columns == null || this.m_columns.Count == 0)
			{
				bShowAllFields = true;
			}
		}

		// Token: 0x06000683 RID: 1667 RVA: 0x00020034 File Offset: 0x0001F034
		protected void AddToVisibleFields(string sName, string sDisplayName)
		{
			CrystalReportDataViewColumn crystalReportDataViewColumn = new CrystalReportDataViewColumn();
			crystalReportDataViewColumn.Name = sName;
			crystalReportDataViewColumn.DisplayName = sDisplayName;
			crystalReportDataViewColumn.Visible = true;
			this.m_columns.Add(crystalReportDataViewColumn);
		}

		// Token: 0x06000684 RID: 1668 RVA: 0x00020070 File Offset: 0x0001F070
		public void Refresh()
		{
			this.ResetColumns();
			this.ResetTable();
			if (this.InternalReportDocument != null && this.InternalReportDocument.IsLoaded)
			{
			}
			this.m_bIsDirty = true;
			this.m_dataView = null;
			if (!this.m_bInitializing)
			{
				this.EnsureDataTableIsFilled();
			}
		}

		// Token: 0x06000685 RID: 1669 RVA: 0x000200CC File Offset: 0x0001F0CC
		public virtual IEnumerator GetEnumerator()
		{
			this.EnsureDataTableIsFilled();
			IEnumerator enumerator = this.InternalEnumerable.GetEnumerator();
			return new CrystalReportDataViewEnumerator(this, enumerator);
		}

		// Token: 0x17000231 RID: 561
		object IList.this[int recordIndex]
		{
			get
			{
				object objDataRowView = this.InternalList[recordIndex];
				return new CrystalReportDataRowView(this, objDataRowView);
			}
			set
			{
				this.InternalList[recordIndex] = value;
			}
		}

		// Token: 0x17000232 RID: 562
		// (get) Token: 0x06000688 RID: 1672 RVA: 0x00020138 File Offset: 0x0001F138
		public virtual bool IsReadOnly
		{
			get
			{
				return this.InternalList.IsReadOnly;
			}
		}

		// Token: 0x17000233 RID: 563
		// (get) Token: 0x06000689 RID: 1673 RVA: 0x00020158 File Offset: 0x0001F158
		public virtual bool IsFixedSize
		{
			get
			{
				return this.InternalList.IsFixedSize;
			}
		}

		// Token: 0x0600068A RID: 1674 RVA: 0x00020178 File Offset: 0x0001F178
		public virtual int Add(object value)
		{
			return this.InternalList.Add(value);
		}

		// Token: 0x0600068B RID: 1675 RVA: 0x00020196 File Offset: 0x0001F196
		public virtual void Clear()
		{
			this.InternalList.Clear();
		}

		// Token: 0x0600068C RID: 1676 RVA: 0x000201A8 File Offset: 0x0001F1A8
		public virtual bool Contains(object value)
		{
			return this.InternalList.Contains(value);
		}

		// Token: 0x0600068D RID: 1677 RVA: 0x000201C8 File Offset: 0x0001F1C8
		public virtual int IndexOf(object value)
		{
			return this.InternalList.IndexOf(value);
		}

		// Token: 0x0600068E RID: 1678 RVA: 0x000201E6 File Offset: 0x0001F1E6
		public virtual void Insert(int index, object value)
		{
			this.InternalList.Insert(index, value);
		}

		// Token: 0x0600068F RID: 1679 RVA: 0x000201F7 File Offset: 0x0001F1F7
		public virtual void Remove(object value)
		{
			this.InternalList.Remove(value);
		}

		// Token: 0x06000690 RID: 1680 RVA: 0x00020207 File Offset: 0x0001F207
		public virtual void RemoveAt(int index)
		{
			this.InternalList.RemoveAt(index);
		}

		// Token: 0x17000234 RID: 564
		// (get) Token: 0x06000691 RID: 1681 RVA: 0x00020218 File Offset: 0x0001F218
		public virtual int Count
		{
			get
			{
				return this.InternalCollection.Count;
			}
		}

		// Token: 0x17000235 RID: 565
		// (get) Token: 0x06000692 RID: 1682 RVA: 0x00020238 File Offset: 0x0001F238
		public virtual bool IsSynchronized
		{
			get
			{
				return this.InternalCollection.IsSynchronized;
			}
		}

		// Token: 0x17000236 RID: 566
		// (get) Token: 0x06000693 RID: 1683 RVA: 0x00020258 File Offset: 0x0001F258
		public virtual object SyncRoot
		{
			get
			{
				return this.InternalCollection.SyncRoot;
			}
		}

		// Token: 0x06000694 RID: 1684 RVA: 0x00020278 File Offset: 0x0001F278
		public virtual void CopyTo(Array array, int index)
		{
			IList internalList = this.InternalList;
			for (int i = 0; i < this.Count; i++)
			{
				CrystalReportDataRowView value = new CrystalReportDataRowView(this, internalList[i]);
				array.SetValue(value, i + index);
			}
		}

		// Token: 0x06000695 RID: 1685 RVA: 0x000202BF File Offset: 0x0001F2BF
		public virtual void BeginInit()
		{
			this.m_bInitializing = true;
			this.m_dataTable.DefaultView.BeginInit();
		}

		// Token: 0x06000696 RID: 1686 RVA: 0x000202DC File Offset: 0x0001F2DC
		public virtual void EndInit()
		{
			this.m_bInitializing = false;
			this.m_dataTable.DefaultView.EndInit();
			if (this.m_dataTable == null)
			{
				this.ResetTable();
			}
			try
			{
				this.EnsureDataTableIsFilled();
			}
			catch
			{
				this.ResetTable();
			}
		}

		// Token: 0x06000697 RID: 1687 RVA: 0x00020344 File Offset: 0x0001F344
		public virtual AttributeCollection GetAttributes()
		{
			return TypeDescriptor.GetAttributes(this, true);
		}

		// Token: 0x06000698 RID: 1688 RVA: 0x00020360 File Offset: 0x0001F360
		public virtual string GetClassName()
		{
			return TypeDescriptor.GetClassName(this, true);
		}

		// Token: 0x06000699 RID: 1689 RVA: 0x0002037C File Offset: 0x0001F37C
		public virtual string GetComponentName()
		{
			return TypeDescriptor.GetComponentName(this, true);
		}

		// Token: 0x0600069A RID: 1690 RVA: 0x00020398 File Offset: 0x0001F398
		public virtual TypeConverter GetConverter()
		{
			return TypeDescriptor.GetConverter(this, true);
		}

		// Token: 0x0600069B RID: 1691 RVA: 0x000203B4 File Offset: 0x0001F3B4
		public virtual EventDescriptor GetDefaultEvent()
		{
			return TypeDescriptor.GetDefaultEvent(this, true);
		}

		// Token: 0x0600069C RID: 1692 RVA: 0x000203D0 File Offset: 0x0001F3D0
		public virtual PropertyDescriptor GetDefaultProperty()
		{
			return TypeDescriptor.GetDefaultProperty(this, true);
		}

		// Token: 0x0600069D RID: 1693 RVA: 0x000203EC File Offset: 0x0001F3EC
		public virtual object GetEditor(Type editorBaseType)
		{
			return TypeDescriptor.GetEditor(this, editorBaseType, true);
		}

		// Token: 0x0600069E RID: 1694 RVA: 0x00020408 File Offset: 0x0001F408
		public virtual EventDescriptorCollection GetEvents()
		{
			return TypeDescriptor.GetEvents(this, true);
		}

		// Token: 0x0600069F RID: 1695 RVA: 0x00020424 File Offset: 0x0001F424
		public virtual EventDescriptorCollection GetEvents(Attribute[] attributes)
		{
			return TypeDescriptor.GetEvents(this, attributes, true);
		}

		// Token: 0x060006A0 RID: 1696 RVA: 0x00020440 File Offset: 0x0001F440
		public virtual PropertyDescriptorCollection GetProperties()
		{
			return TypeDescriptor.GetProperties(this, true);
		}

		// Token: 0x060006A1 RID: 1697 RVA: 0x0002045C File Offset: 0x0001F45C
		public virtual PropertyDescriptorCollection GetProperties(Attribute[] attributes)
		{
			return TypeDescriptor.GetProperties(this, attributes, true);
		}

		// Token: 0x060006A2 RID: 1698 RVA: 0x00020478 File Offset: 0x0001F478
		public virtual object GetPropertyOwner(PropertyDescriptor pd)
		{
			return this;
		}

		// Token: 0x17000237 RID: 567
		public CrystalReportDataRowView this[int recordIndex]
		{
			get
			{
				object obj = ((IList)this)[recordIndex];
				return obj as CrystalReportDataRowView;
			}
			set
			{
				if (value == null)
				{
				}
				if (recordIndex == 0)
				{
				}
				throw new NotSupportedException();
			}
		}

		// Token: 0x17000238 RID: 568
		public CrystalReportDataRowView this[string groupName]
		{
			get
			{
				object obj = this.m_RowIndex[groupName];
				DataRowView dataRowView = obj as DataRowView;
				CrystalReportDataRowView result;
				if (dataRowView == null)
				{
					result = null;
				}
				else
				{
					CrystalReportDataRowView crystalReportDataRowView = new CrystalReportDataRowView(this, dataRowView);
					result = crystalReportDataRowView;
				}
				return result;
			}
		}

		// Token: 0x04000458 RID: 1112
		private static readonly char m_FIELD_DELIMITER = ';';

		// Token: 0x04000459 RID: 1113
		private static readonly string m_LOWER_RECORDNUMBER = "recordnumber";

		// Token: 0x0400045A RID: 1114
		private static readonly string TABLENAME = "Rowset";

		// Token: 0x0400045B RID: 1115
		private ReportDocument m_entRptDoc = null;

		// Token: 0x0400045C RID: 1116
		private DataTable m_dataTable = null;

		// Token: 0x0400045D RID: 1117
		private DataView m_dataView = null;

		// Token: 0x0400045E RID: 1118
		private CrystalReportDataView m_parentReportDataView = null;

		// Token: 0x0400045F RID: 1119
		private string m_sGroupPath = string.Empty;

		// Token: 0x04000460 RID: 1120
		private string m_sToStringFormat = string.Empty;

		// Token: 0x04000461 RID: 1121
		private string m_sParentGroupData = string.Empty;

		// Token: 0x04000462 RID: 1122
		private CrystalReportDataViewColumns m_columns = null;

		// Token: 0x04000463 RID: 1123
		private bool m_bReEnteredThisObject = false;

		// Token: 0x04000464 RID: 1124
		private bool m_bIsDirty = true;

		// Token: 0x04000465 RID: 1125
		private bool m_bInitializing = false;

		// Token: 0x04000466 RID: 1126
		private Hashtable m_RowIndex = new Hashtable();
	}
}
