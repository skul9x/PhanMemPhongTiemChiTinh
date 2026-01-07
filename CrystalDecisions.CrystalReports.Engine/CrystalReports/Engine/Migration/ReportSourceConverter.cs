using System;
using System.Data;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Web;
using CrystalDecisions.ReportAppServer;
using CrystalDecisions.ReportAppServer.DataDefModel;
using CrystalDecisions.ReportAppServer.ReportDefModel;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.Engine.Migration
{
	// Token: 0x02000077 RID: 119
	[SecurityPermission(SecurityAction.Assert, UnmanagedCode = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand)]
	internal class ReportSourceConverter
	{
		// Token: 0x0600049B RID: 1179 RVA: 0x00015748 File Offset: 0x00014748
		public static PageRequestContext DotNetPageRequestToEromPageRequest(PageRequestContext pageReqContext)
		{
			RequestContext requestContext = ReportSourceConverter.DotNetReportPageRequestToEromRequest(pageReqContext);
			return new PageRequestContextClass
			{
				PageNumber = pageReqContext.PageNumber,
				RequestContext = requestContext
			};
		}

		// Token: 0x0600049C RID: 1180 RVA: 0x00015780 File Offset: 0x00014780
		public static RequestContext DotNetReportPageRequestToEromRequest(ReportPageRequestContext reqContext)
		{
			RequestContextClass requestContextClass = new RequestContextClass();
			ReportSourceConverter.DotNetRequestToEromRequest(reqContext, requestContextClass);
			requestContextClass.SubreportRequestContext = ReportSourceConverter.DotNetSubreportInfoToEromSubreportInfo(reqContext.SubreportContext);
			TotallerNodeID totallerNodeID = ReportSourceConverter.DotNetTotallerNodeToEromTotallerNode(reqContext.ViewContext);
			requestContextClass.TotallerNodeID = totallerNodeID;
			return requestContextClass;
		}

		// Token: 0x0600049D RID: 1181 RVA: 0x000157C7 File Offset: 0x000147C7
		public static void DotNetRequestToEromRequest(RequestContext reqContext, RequestContext eromRequest)
		{
			eromRequest.ReportStateInfo = ReportSourceConverter.DotNetReportStateToEromReportState(reqContext.ReportState);
		}

		// Token: 0x0600049E RID: 1182 RVA: 0x000157DC File Offset: 0x000147DC
		public static ReportPartRequestContext DotNetReportPartRequestToEromReportPartRequest(ReportPartRequestContext reqContext)
		{
			return new ReportPartRequestContextClass
			{
				ReportStateInfo = ReportSourceConverter.DotNetReportStateToEromReportState(reqContext.ReportState),
				ReportPartIDs = ReportSourceConverter.DotNetReportPartIDsToEromReportPartIDs(reqContext.ReportPartIDs),
				ReportPartFetchOptions = ReportSourceConverter.DotNetReportPartFetchOptionsToEromReportPartFetchOptions(reqContext)
			};
		}

		// Token: 0x0600049F RID: 1183 RVA: 0x00015828 File Offset: 0x00014828
		public static DrillReportPartRequestContext DotNetDrillReportPartRequestToEromDrillReportPartRequest(DrillReportPartRequestContext reqContext)
		{
			return new DrillReportPartRequestContextClass
			{
				ReportStateInfo = ReportSourceConverter.DotNetReportStateToEromReportState(reqContext.ReportState),
				ReportPartIDs = ReportSourceConverter.DotNetReportPartIDsToEromReportPartIDs(reqContext.ReportPartIDs),
				XOffset = reqContext.XOffset,
				YOffset = reqContext.YOffset
			};
		}

		// Token: 0x060004A0 RID: 1184 RVA: 0x00015880 File Offset: 0x00014880
		public static ReportPartIDs DotNetReportPartIDsToEromReportPartIDs(ReportPartIDs reportPartIDs)
		{
			ReportPartIDsClass reportPartIDsClass = new ReportPartIDsClass();
			ReportPartIDs result;
			if (reportPartIDs == null || reportPartIDs.Count == 0)
			{
				result = reportPartIDsClass;
			}
			else
			{
				reportPartIDsClass.EnsureCapacity(reportPartIDs.Count);
				for (int i = 0; i < reportPartIDs.Count; i++)
				{
					ReportPartID reportPartID = ReportSourceConverter.DotNetReportPartIDToEromReportPartID(reportPartIDs[i]);
					reportPartIDsClass.Add(reportPartID);
				}
				result = reportPartIDsClass;
			}
			return result;
		}

		// Token: 0x060004A1 RID: 1185 RVA: 0x000158F4 File Offset: 0x000148F4
		public static ReportPartID DotNetReportPartIDToEromReportPartID(ReportPartID reportPartID)
		{
			ReportPartID result;
			if (reportPartID == null)
			{
				result = null;
			}
			else
			{
				result = new ReportPartIDClass
				{
					DataContext = reportPartID.DataContext,
					Name = reportPartID.ObjectName
				};
			}
			return result;
		}

		// Token: 0x060004A2 RID: 1186 RVA: 0x00015938 File Offset: 0x00014938
		public static ReportPartFetchOptions DotNetReportPartFetchOptionsToEromReportPartFetchOptions(ReportPartRequestContext reqContext)
		{
			return new ReportPartFetchOptionsClass
			{
				BookmarkDataContext = reqContext.Bookmark,
				IsSearchForward = reqContext.SearchForward,
				PageNumber = reqContext.PageNumber,
				PageSize = reqContext.PageSize
			};
		}

		// Token: 0x060004A3 RID: 1187 RVA: 0x00015988 File Offset: 0x00014988
		internal static SubreportRequestContext DotNetSubreportInfoToEromSubreportInfo(SubreportContext subRptContext)
		{
			SubreportRequestContext result;
			if (subRptContext == null)
			{
				result = null;
			}
			else
			{
				result = new SubreportRequestContextClass
				{
					PageNumber = subRptContext.PageNumber,
					SubreportName = subRptContext.SubreportName,
					TotallerNodeID = ReportSourceConverter.DotNetTotallerNodeToEromTotallerNode(subRptContext.ContainingGroupInfo),
					XPosition = subRptContext.Position.X,
					YPosition = subRptContext.Position.Y
				};
			}
			return result;
		}

		// Token: 0x060004A4 RID: 1188 RVA: 0x00015A08 File Offset: 0x00014A08
		internal static TotallerNodeID DotNetTotallerNodeToEromTotallerNode(TotallerNodeID totallerNode)
		{
			TotallerNodeID result;
			if (totallerNode == null)
			{
				result = null;
			}
			else
			{
				result = new TotallerNodeIDClass
				{
					GroupName = totallerNode.GroupName,
					GroupNamePath = totallerNode.GroupNamePath,
					GroupPath = ReportSourceConverter.DotNetGroupPathToEromGroupPath(totallerNode.GroupPath)
				};
			}
			return result;
		}

		// Token: 0x060004A5 RID: 1189 RVA: 0x00015A60 File Offset: 0x00014A60
		public static GroupPathClass DotNetGroupPathToEromGroupPath(int[] groupPath)
		{
			GroupPathClass groupPathClass = new GroupPathClass();
			GroupPathClass result;
			if (groupPath == null || groupPath.Length == 0)
			{
				result = groupPathClass;
			}
			else
			{
				groupPathClass.EnsureCapacity(groupPath.Length);
				for (int i = 0; i < groupPath.Length; i++)
				{
					groupPathClass.Add(groupPath[i]);
				}
				result = groupPathClass;
			}
			return result;
		}

		// Token: 0x060004A6 RID: 1190 RVA: 0x00015AC0 File Offset: 0x00014AC0
		public static ReportStateInfo DotNetReportStateToEromReportState(ReportStateInfo rptStateInfo)
		{
			return new ReportStateInfoClass
			{
				DatabaseLogOnInfos = ReportSourceConverter.DotNetLogOnsToEromDatabaseLogOns(rptStateInfo.LogOnInfo),
				ParameterFields = ReportSourceConverter.DotNetParameterFieldsToEromParameterFields(rptStateInfo.ParameterFieldInfo),
				SelectionFormula = rptStateInfo.RecordSelectionFormula,
				ViewTimeSelectionFormula = rptStateInfo.ViewTimeSelectionFormula
			};
		}

		// Token: 0x060004A7 RID: 1191 RVA: 0x00015B18 File Offset: 0x00014B18
		public static ConnectionInfo DotNetLogOnToEromDatabaseLogOn(TableLogOnInfo logOnInfo)
		{
			ConnectionInfo result;
			if (logOnInfo == null)
			{
				result = null;
			}
			else
			{
				result = ConnectionConverter.DNETConnectionInfoToEROMConnectionInfo(logOnInfo.ConnectionInfo);
			}
			return result;
		}

		// Token: 0x060004A8 RID: 1192 RVA: 0x00015B48 File Offset: 0x00014B48
		internal static ConnectionInfos DotNetLogOnsToEromDatabaseLogOns(TableLogOnInfos logOnInfos)
		{
			ConnectionInfosClass connectionInfosClass = new ConnectionInfosClass();
			ConnectionInfos result;
			if (logOnInfos == null || logOnInfos.Count == 0)
			{
				result = connectionInfosClass;
			}
			else
			{
				connectionInfosClass.EnsureCapacity(logOnInfos.Count);
				for (int i = 0; i < logOnInfos.Count; i++)
				{
					ConnectionInfo connectionInfo = ReportSourceConverter.DotNetLogOnToEromDatabaseLogOn(logOnInfos[i]);
					connectionInfosClass.Add(connectionInfo);
				}
				result = connectionInfosClass;
			}
			return result;
		}

		// Token: 0x060004A9 RID: 1193 RVA: 0x00015BBC File Offset: 0x00014BBC
		internal static Fields DotNetParameterFieldsToEromParameterFields(ParameterFields paramFields)
		{
			Fields fields = new FieldsClass();
			Fields result;
			if (paramFields == null || paramFields.Count == 0)
			{
				result = fields;
			}
			else
			{
				fields.EnsureCapacity(paramFields.Count);
				for (int i = 0; i < paramFields.Count; i++)
				{
					ParameterField parameterField = new ParameterFieldClass();
					ParameterField parameterField2 = paramFields[i];
					parameterField.AllowCustomCurrentValues = parameterField2.EnableAllowEditingDefaultValue;
					parameterField.AllowMultiValue = parameterField2.EnableAllowMultipleValue;
					parameterField.AllowNullValue = parameterField2.EnableNullValue;
					parameterField.CurrentValues = ReportSourceConverter.DotNetParamValuesToEromParamValues(parameterField2.CurrentValues);
					int defaultValueDisplayType = (int)parameterField2.DefaultValueDisplayType;
					parameterField.DefaultValueDisplayType = ReportSourceConverter.sm_EromDefaultValueDisplayTypes[defaultValueDisplayType];
					int defaultValueSortMethod = (int)parameterField2.DefaultValueSortMethod;
					parameterField.DefaultValueSortMethod = ReportSourceConverter.sm_EromDefaultValueSortMethods[defaultValueSortMethod];
					int defaultValueSortOrder = (int)parameterField2.DefaultValueSortOrder;
					parameterField.DefaultValueSortOrder = ReportSourceConverter.sm_EromDefaultValueSortOrders[defaultValueSortOrder];
					parameterField.DefaultValues = ReportSourceConverter.DotNetParamValuesToEromParamValues(parameterField2.DefaultValues);
					parameterField.Description = parameterField2.PromptText;
					parameterField.EditMask = parameterField2.EditMask;
					if (parameterField2.MaximumValue != null)
					{
						parameterField.MaximumValue = new ParameterFieldDiscreteValueClass
						{
							Value = parameterField2.MaximumValue
						};
					}
					if (parameterField2.MinimumValue != null)
					{
						parameterField.MinimumValue = new ParameterFieldDiscreteValueClass
						{
							Value = parameterField2.MinimumValue
						};
					}
					parameterField.Name = parameterField2.ParameterFieldName;
					int parameterType = (int)parameterField2.ParameterType;
					parameterField.ParameterType = ReportSourceConverter.sm_EromParamTypes[parameterType];
					parameterField.ReportName = parameterField2.ReportName;
					int length = 0;
					parameterField.Type = ReportSourceConverter.DotNetParameterValueKindToEromFieldValueTypeEnum(parameterField2.ParameterValueKind, out length);
					parameterField.Length = length;
					int discreteOrRangeKind = (int)parameterField2.DiscreteOrRangeKind;
					parameterField.ValueRangeKind = ReportSourceConverter.sm_EromValueRangeKinds[discreteOrRangeKind];
					fields.Add(parameterField);
				}
				result = fields;
			}
			return result;
		}

		// Token: 0x060004AA RID: 1194 RVA: 0x00015DAC File Offset: 0x00014DAC
		internal static Values DotNetParamValuesToEromParamValues(ParameterValues paramValues)
		{
			Values values = new ValuesClass();
			Values result;
			if (paramValues == null || paramValues.Count == 0)
			{
				result = values;
			}
			else
			{
				int count = paramValues.Count;
				values.EnsureCapacity(count);
				for (int i = 0; i < count; i++)
				{
					ParameterValue paramValue = paramValues[i];
					ISCRValue iscrvalue = ReportSourceConverter.DotNetParamValueToEromParamValue(paramValue);
					values.Add(iscrvalue);
				}
				result = values;
			}
			return result;
		}

		// Token: 0x060004AB RID: 1195 RVA: 0x00015E24 File Offset: 0x00014E24
		internal static ISCRValue DotNetParamValueToEromParamValue(ParameterValue paramValue)
		{
			ISCRValue result;
			if (paramValue is ParameterDiscreteValue)
			{
				ParameterDiscreteValue parameterDiscreteValue = (ParameterDiscreteValue)paramValue;
				result = new ParameterFieldDiscreteValueClass
				{
					Description = parameterDiscreteValue.Description,
					Value = parameterDiscreteValue.Value
				};
			}
			else if (paramValue is ParameterRangeValue)
			{
				ParameterRangeValue parameterRangeValue = (ParameterRangeValue)paramValue;
				ParameterFieldRangeValueClass parameterFieldRangeValueClass = new ParameterFieldRangeValueClass();
				parameterFieldRangeValueClass.Description = parameterRangeValue.Description;
				parameterFieldRangeValueClass.BeginValue = parameterRangeValue.StartValue;
				parameterFieldRangeValueClass.EndValue = parameterRangeValue.EndValue;
				int lowerBoundType = (int)parameterRangeValue.LowerBoundType;
				parameterFieldRangeValueClass.LowerBoundType = ReportSourceConverter.sm_EromRangeBoundTypes[lowerBoundType];
				int upperBoundType = (int)parameterRangeValue.UpperBoundType;
				parameterFieldRangeValueClass.UpperBoundType = ReportSourceConverter.sm_EromRangeBoundTypes[upperBoundType];
				result = parameterFieldRangeValueClass;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060004AC RID: 1196 RVA: 0x00015EF4 File Offset: 0x00014EF4
		protected static object FindFirstParamValue(ParameterValues paramValues)
		{
			int i = 0;
			while (i < paramValues.Count)
			{
				ParameterValue parameterValue = paramValues[i];
				if (!(parameterValue is ParameterDiscreteValue))
				{
					if (parameterValue is ParameterRangeValue)
					{
						ParameterRangeValue parameterRangeValue = (ParameterRangeValue)parameterValue;
						if (parameterRangeValue.StartValue != null)
						{
							return parameterRangeValue.StartValue;
						}
						if (parameterRangeValue.EndValue != null)
						{
							return parameterRangeValue.EndValue;
						}
					}
					i++;
					continue;
				}
				ParameterDiscreteValue parameterDiscreteValue = (ParameterDiscreteValue)parameterValue;
				return parameterDiscreteValue.Value;
			}
			return null;
		}

		// Token: 0x060004AD RID: 1197 RVA: 0x00015FA4 File Offset: 0x00014FA4
		public static CrFieldValueTypeEnum DotNetParameterValueKindToEromFieldValueTypeEnum(ParameterValueKind paramValueKind, out int rnBytesInField)
		{
			rnBytesInField = 0;
			switch (paramValueKind)
			{
			case ParameterValueKind.NumberParameter:
				rnBytesInField = 8;
				break;
			case ParameterValueKind.CurrencyParameter:
				rnBytesInField = 8;
				break;
			case ParameterValueKind.BooleanParameter:
				rnBytesInField = 2;
				break;
			case ParameterValueKind.DateParameter:
				rnBytesInField = 4;
				break;
			case ParameterValueKind.StringParameter:
				rnBytesInField = ReportSourceConverter.MAXBYTES_CRPE_STRING;
				break;
			case ParameterValueKind.DateTimeParameter:
				rnBytesInField = 8;
				break;
			case ParameterValueKind.TimeParameter:
				rnBytesInField = 4;
				break;
			}
			return ReportSourceConverter.sm_EromParameterValueTypes[(int)paramValueKind];
		}

		// Token: 0x060004AE RID: 1198 RVA: 0x00016018 File Offset: 0x00015018
		public static CrSearchModeEnum DotNetSearchDirToEromSearchDir(SearchDirection searchDir)
		{
			CrSearchModeEnum result = 1;
			if (searchDir == SearchDirection.Forward)
			{
				result = 0;
			}
			return result;
		}

		// Token: 0x060004AF RID: 1199 RVA: 0x0001603C File Offset: 0x0001503C
		public static ExportOptions DotNetExportOptionsToEromExportOptions(ExportOptions exportOptions)
		{
			ExportOptionsClass exportOptionsClass = new ExportOptionsClass();
			ExportOptions result;
			if (exportOptions == null)
			{
				result = exportOptionsClass;
			}
			else
			{
				int exportFormatType = (int)exportOptions.ExportFormatType;
				exportOptionsClass.ExportFormatType = ReportSourceConverter.sm_EromExportFormats[exportFormatType];
				switch (exportOptions.ExportFormatType)
				{
				case ExportFormatType.RichText:
				case ExportFormatType.WordForWindows:
				{
					PdfRtfWordFormatOptions pdfRtfWordFormatOptions = (PdfRtfWordFormatOptions)exportOptions.FormatOptions;
					RTFWordExportFormatOptionsClass rtfwordExportFormatOptionsClass = new RTFWordExportFormatOptionsClass();
					if (pdfRtfWordFormatOptions != null)
					{
						rtfwordExportFormatOptionsClass.StartPageNumber = (pdfRtfWordFormatOptions.UsePageRange ? pdfRtfWordFormatOptions.FirstPageNumber : 0);
						rtfwordExportFormatOptionsClass.EndPageNumber = (pdfRtfWordFormatOptions.UsePageRange ? pdfRtfWordFormatOptions.LastPageNumber : 0);
					}
					exportOptionsClass.FormatOptions = rtfwordExportFormatOptionsClass;
					break;
				}
				case ExportFormatType.Excel:
				case ExportFormatType.ExcelRecord:
				{
					ExcelFormatOptions excelFormatOptions = (ExcelFormatOptions)exportOptions.FormatOptions;
					ExcelExportFormatOptionsClass excelExportFormatOptionsClass = new ExcelExportFormatOptionsClass();
					if (excelFormatOptions != null)
					{
						int excelAreaType = (int)excelFormatOptions.ExcelAreaType;
						excelExportFormatOptionsClass.BaseAreaType = ((excelFormatOptions.ExcelAreaType == AreaSectionKind.WholeReport) ? 255 : ReportSourceConverter.sm_EromBaseAreaTypes[excelAreaType]);
						excelExportFormatOptionsClass.BaseAreaGroupNumber = (int)excelFormatOptions.ExcelAreaGroupNumber;
						excelExportFormatOptionsClass.ConstantColWidth = (int)excelFormatOptions.ExcelConstantColumnWidth;
						excelExportFormatOptionsClass.UseConstantColWidth = excelFormatOptions.ExcelUseConstantColumnWidth;
						excelExportFormatOptionsClass.StartPageNumber = (excelFormatOptions.UsePageRange ? excelFormatOptions.FirstPageNumber : 0);
						excelExportFormatOptionsClass.EndPageNumber = (excelFormatOptions.UsePageRange ? excelFormatOptions.LastPageNumber : 0);
						excelExportFormatOptionsClass.ExcelTabHasColumnHeadings = excelFormatOptions.ExcelTabHasColumnHeadings;
					}
					exportOptionsClass.FormatOptions = excelExportFormatOptionsClass;
					break;
				}
				case ExportFormatType.PortableDocFormat:
				{
					PdfRtfWordFormatOptions pdfRtfWordFormatOptions = (PdfRtfWordFormatOptions)exportOptions.FormatOptions;
					PDFExportFormatOptionsClass pdfexportFormatOptionsClass = new PDFExportFormatOptionsClass();
					if (pdfRtfWordFormatOptions != null)
					{
						pdfexportFormatOptionsClass.StartPageNumber = (pdfRtfWordFormatOptions.UsePageRange ? pdfRtfWordFormatOptions.FirstPageNumber : 0);
						pdfexportFormatOptionsClass.EndPageNumber = (pdfRtfWordFormatOptions.UsePageRange ? pdfRtfWordFormatOptions.LastPageNumber : 0);
					}
					exportOptionsClass.FormatOptions = pdfexportFormatOptionsClass;
					break;
				}
				case ExportFormatType.HTML32:
				case ExportFormatType.HTML40:
				{
					HTMLFormatOptions htmlformatOptions = (HTMLFormatOptions)exportOptions.FormatOptions;
					HTMLExportFormatOptions htmlexportFormatOptions = new HTMLExportFormatOptionsClass();
					if (htmlformatOptions != null)
					{
						htmlexportFormatOptions.StartPageNumber = (htmlformatOptions.UsePageRange ? htmlformatOptions.FirstPageNumber : 0);
						htmlexportFormatOptions.EndPageNumber = (htmlformatOptions.UsePageRange ? htmlformatOptions.LastPageNumber : 0);
						htmlexportFormatOptions.BaseFile = Path.Combine(htmlformatOptions.HTMLBaseFolderName, htmlformatOptions.HTMLFileName);
						htmlexportFormatOptions.SeparatePages = htmlformatOptions.HTMLEnableSeparatedPages;
						htmlexportFormatOptions.PageNavigator = htmlformatOptions.HTMLHasPageNavigator;
					}
					exportOptionsClass.FormatOptions = htmlexportFormatOptions;
					break;
				}
				}
				result = exportOptionsClass;
			}
			return result;
		}

		// Token: 0x060004B0 RID: 1200 RVA: 0x000162F8 File Offset: 0x000152F8
		public static ReportPartNavigationRequestContext DotNetRptPartNavRequestToEromRptPartNavRequest(ReportPartNavigationRequest request)
		{
			ReportPartNavigationRequestContext result;
			if (request == null)
			{
				result = null;
			}
			else
			{
				result = new ReportPartNavigationRequestContextClass
				{
					ReportPart = ReportSourceConverter.DotNetReportPartIDToEromReportPartID(request.ReportPart),
					ReportStateInfo = ReportSourceConverter.DotNetReportStateToEromReportState(request.ReportState)
				};
			}
			return result;
		}

		// Token: 0x060004B1 RID: 1201 RVA: 0x00016348 File Offset: 0x00015348
		public static PromptingRequestInfo DotNetPromptingRequestInfoToEromPromptingRequestInfo(PromptingRequestInfo info)
		{
			PromptingRequestInfo result;
			if (info == null)
			{
				result = null;
			}
			else
			{
				result = new PromptingRequestInfoClass
				{
					All = info.All,
					IncludeOndemandSubreport = info.IncludeOnDemandSubreport,
					ReportName = info.ReportName
				};
			}
			return result;
		}

		// Token: 0x060004B2 RID: 1202 RVA: 0x00016398 File Offset: 0x00015398
		public static TotallerNodeID EromTotallerNodeToDotNetTotallerNode(TotallerNodeID eromTotallerNode)
		{
			TotallerNodeID result;
			if (eromTotallerNode == null)
			{
				result = null;
			}
			else
			{
				result = new TotallerNodeID
				{
					GroupName = eromTotallerNode.GroupName,
					GroupNamePath = eromTotallerNode.GroupNamePath,
					GroupPath = ReportSourceConverter.EromGroupPathToDotNetGroupPath(eromTotallerNode.GroupPath),
					GroupLevel = ((eromTotallerNode.GroupPath == null) ? 0 : ((short)eromTotallerNode.GroupPath.Count))
				};
			}
			return result;
		}

		// Token: 0x060004B3 RID: 1203 RVA: 0x0001640C File Offset: 0x0001540C
		internal static int[] EromGroupPathToDotNetGroupPath(ISCRGroupPath eromGroupPath)
		{
			int[] result;
			if (eromGroupPath == null || eromGroupPath.Count == 0)
			{
				result = null;
			}
			else
			{
				int count = eromGroupPath.Count;
				int[] array = new int[count];
				for (int i = 0; i < count; i++)
				{
					object obj = eromGroupPath[i];
					string s = obj.ToString();
					array[i] = int.Parse(s);
				}
				result = array;
			}
			return result;
		}

		// Token: 0x060004B4 RID: 1204 RVA: 0x0001647C File Offset: 0x0001547C
		public static TableLogOnInfo EromLogOnToDotNetDatabaseLogOn(ConnectionInfo eromConnectionInfo)
		{
			TableLogOnInfo result;
			if (eromConnectionInfo == null)
			{
				result = null;
			}
			else
			{
				result = new TableLogOnInfo
				{
					ConnectionInfo = ConnectionConverter.EROMConnectionInfoToDNETConnectionInfo(eromConnectionInfo)
				};
			}
			return result;
		}

		// Token: 0x060004B5 RID: 1205 RVA: 0x000164B4 File Offset: 0x000154B4
		public static TableLogOnInfos EromLogOnsToDotNetDatabaseLogOns(ConnectionInfos eromConnectionInfos)
		{
			TableLogOnInfos tableLogOnInfos = new TableLogOnInfos();
			TableLogOnInfos result;
			if (eromConnectionInfos == null)
			{
				result = null;
			}
			else
			{
				int count = eromConnectionInfos.Count;
				tableLogOnInfos.Capacity = count;
				for (int i = 0; i < count; i++)
				{
					TableLogOnInfo value = ReportSourceConverter.EromLogOnToDotNetDatabaseLogOn(eromConnectionInfos[i]);
					tableLogOnInfos.Add(value);
				}
				result = tableLogOnInfos;
			}
			return result;
		}

		// Token: 0x060004B6 RID: 1206 RVA: 0x0001651C File Offset: 0x0001551C
		public static ParameterFields EromParameterFieldsToDotNetParameterFields(Fields eromFields)
		{
			ParameterFields parameterFields = new ParameterFields();
			ParameterFields result;
			if (eromFields == null)
			{
				result = parameterFields;
			}
			else
			{
				int count = eromFields.Count;
				parameterFields.Capacity = count;
				for (int i = 0; i < count; i++)
				{
					ISCRParameterField iscrparameterField = (ISCRParameterField)eromFields[i];
					if ((iscrparameterField.Usage & 1) != 0)
					{
						ParameterField parameterField = new ParameterField();
						parameterField.EnableAllowEditingDefaultValue = iscrparameterField.AllowCustomCurrentValues;
						parameterField.EnableAllowMultipleValue = iscrparameterField.AllowMultiValue;
						parameterField.EnableNullValue = iscrparameterField.AllowNullValue;
						parameterField.CurrentValues = ReportSourceConverter.EromParamValuesToDotNetParamValues(iscrparameterField.CurrentValues);
						int defaultValueDisplayType = iscrparameterField.DefaultValueDisplayType;
						parameterField.DefaultValueDisplayType = ReportSourceConverter.sm_DotNetDefaultValueDisplayTypes[defaultValueDisplayType];
						int defaultValueSortMethod = iscrparameterField.DefaultValueSortMethod;
						parameterField.DefaultValueSortMethod = ReportSourceConverter.sm_DotNetDefaultValueSortMethods[defaultValueSortMethod];
						int defaultValueSortOrder = iscrparameterField.DefaultValueSortOrder;
						parameterField.DefaultValueSortOrder = ReportSourceConverter.sm_DotNetDefaultValueSortOrders[defaultValueSortOrder];
						parameterField.DefaultValues = ReportSourceConverter.EromParamValuesToDotNetParamValues(iscrparameterField.DefaultValues);
						parameterField.PromptText = iscrparameterField.Description;
						parameterField.EditMask = iscrparameterField.EditMask;
						ParameterValue parameterValue = ReportSourceConverter.EromParamValueToDotNetParamValue(iscrparameterField.MaximumValue);
						if (parameterValue is ParameterDiscreteValue)
						{
							ParameterDiscreteValue parameterDiscreteValue = parameterValue as ParameterDiscreteValue;
							parameterField.MaximumValue = parameterDiscreteValue.Value;
						}
						ParameterValue parameterValue2 = ReportSourceConverter.EromParamValueToDotNetParamValue(iscrparameterField.MinimumValue);
						if (parameterValue2 is ParameterDiscreteValue)
						{
							ParameterDiscreteValue parameterDiscreteValue2 = parameterValue2 as ParameterDiscreteValue;
							parameterField.MinimumValue = parameterDiscreteValue2.Value;
						}
						parameterField.ParameterFieldName = iscrparameterField.Name;
						parameterField.ParameterValueKind = ReportSourceConverter.EromFieldValueTypeEnumToDotNetParameterValueKind(iscrparameterField.Type);
						int parameterType = iscrparameterField.ParameterType;
						parameterField.ParameterType = ReportSourceConverter.sm_DotNetParamTypes[parameterType];
						parameterField.ReportName = iscrparameterField.ReportName;
						int valueRangeKind = iscrparameterField.ValueRangeKind;
						parameterField.DiscreteOrRangeKind = ReportSourceConverter.sm_DotNetValueRangeKinds[valueRangeKind];
						parameterFields.Add(parameterField);
					}
				}
				result = parameterFields;
			}
			return result;
		}

		// Token: 0x060004B7 RID: 1207 RVA: 0x00016734 File Offset: 0x00015734
		internal static ParameterValues EromParamValuesToDotNetParamValues(Values eromValues)
		{
			ParameterValues parameterValues = new ParameterValues();
			ParameterValues result;
			if (eromValues == null)
			{
				result = parameterValues;
			}
			else
			{
				int count = eromValues.Count;
				parameterValues.Capacity = count;
				for (int i = 0; i < count; i++)
				{
					ISCRValue eromValue = eromValues[i];
					ParameterValue parameterValue = ReportSourceConverter.EromParamValueToDotNetParamValue(eromValue);
					parameterValues.Add(parameterValue);
				}
				result = parameterValues;
			}
			return result;
		}

		// Token: 0x060004B8 RID: 1208 RVA: 0x000167A0 File Offset: 0x000157A0
		internal static ParameterValue EromParamValueToDotNetParamValue(ISCRValue eromValue)
		{
			ParameterValue result;
			if (eromValue is ISCRConstantValue)
			{
				ISCRConstantValue iscrconstantValue = (ISCRConstantValue)eromValue;
				result = new ParameterDiscreteValue
				{
					Value = iscrconstantValue.Value
				};
			}
			else if (eromValue is ISCRParameterFieldDiscreteValue)
			{
				ISCRParameterFieldDiscreteValue iscrparameterFieldDiscreteValue = (ISCRParameterFieldDiscreteValue)eromValue;
				result = new ParameterDiscreteValue
				{
					Description = iscrparameterFieldDiscreteValue.Description,
					Value = iscrparameterFieldDiscreteValue.Value
				};
			}
			else if (eromValue is ISCRParameterFieldRangeValue)
			{
				ISCRParameterFieldRangeValue iscrparameterFieldRangeValue = (ISCRParameterFieldRangeValue)eromValue;
				ParameterRangeValue parameterRangeValue = new ParameterRangeValue();
				parameterRangeValue.Description = iscrparameterFieldRangeValue.Description;
				parameterRangeValue.StartValue = iscrparameterFieldRangeValue.BeginValue;
				parameterRangeValue.EndValue = iscrparameterFieldRangeValue.EndValue;
				int lowerBoundType = iscrparameterFieldRangeValue.LowerBoundType;
				parameterRangeValue.LowerBoundType = ReportSourceConverter.sm_DotNetRangeBoundTypes[lowerBoundType];
				int upperBoundType = iscrparameterFieldRangeValue.UpperBoundType;
				parameterRangeValue.UpperBoundType = ReportSourceConverter.sm_DotNetRangeBoundTypes[upperBoundType];
				result = parameterRangeValue;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060004B9 RID: 1209 RVA: 0x000168B0 File Offset: 0x000158B0
		public static ReportPartNavigationResult EromRptPartNavResultToDotNetRptPartNavResult(ReportPartNavigationResult eromResult)
		{
			ReportPartNavigationResult result;
			if (eromResult == null)
			{
				result = null;
			}
			else
			{
				result = new ReportPartNavigationResult
				{
					PageNumber = eromResult.PageNumber,
					SectionNumber = eromResult.SectionNumber,
					DrillDownContext = ReportSourceConverter.EromTotallerNodeToDotNetTotallerNode(eromResult.DrillDownContext)
				};
			}
			return result;
		}

		// Token: 0x060004BA RID: 1210 RVA: 0x00016908 File Offset: 0x00015908
		public static ReportPartIDs EromReportPartIDsToDotNetReportPartIDs(ReportPartIDs eromReportPartIDs)
		{
			ReportPartIDs reportPartIDs = new ReportPartIDs();
			ReportPartIDs result;
			if (eromReportPartIDs == null || eromReportPartIDs.Count == 0)
			{
				result = reportPartIDs;
			}
			else
			{
				int count = eromReportPartIDs.Count;
				reportPartIDs.Capacity = count;
				for (int i = 0; i < count; i++)
				{
					ReportPartID value = ReportSourceConverter.EromReportPartIDToDotNetReportPartID(eromReportPartIDs[i]);
					reportPartIDs.Add(value);
				}
				result = reportPartIDs;
			}
			return result;
		}

		// Token: 0x060004BB RID: 1211 RVA: 0x00016980 File Offset: 0x00015980
		internal static ReportPartID EromReportPartIDToDotNetReportPartID(ReportPartID eromReportPartID)
		{
			ReportPartID result;
			if (eromReportPartID == null)
			{
				result = null;
			}
			else
			{
				result = new ReportPartID
				{
					DataContext = eromReportPartID.DataContext,
					ObjectName = eromReportPartID.Name
				};
			}
			return result;
		}

		// Token: 0x060004BC RID: 1212 RVA: 0x000169C4 File Offset: 0x000159C4
		public static Type EromFieldValueTypeToDotNetType(CrFieldValueTypeEnum crDataType, out int rnBytesInField)
		{
			rnBytesInField = 0;
			Type typeFromHandle = typeof(string);
			switch (crDataType)
			{
			case 0:
				typeFromHandle = typeof(sbyte);
				goto IL_16F;
			case 1:
				typeFromHandle = typeof(byte);
				goto IL_16F;
			case 2:
				typeFromHandle = typeof(short);
				goto IL_16F;
			case 3:
				typeFromHandle = typeof(ushort);
				goto IL_16F;
			case 4:
				typeFromHandle = typeof(int);
				goto IL_16F;
			case 5:
				typeFromHandle = typeof(uint);
				goto IL_16F;
			case 6:
				typeFromHandle = typeof(double);
				goto IL_16F;
			case 7:
				typeFromHandle = typeof(double);
				goto IL_16F;
			case 8:
				typeFromHandle = typeof(string);
				rnBytesInField = ReportSourceConverter.MAXBYTES_BOOL;
				goto IL_16F;
			case 9:
			case 15:
				typeFromHandle = typeof(DateTime);
				goto IL_16F;
			case 10:
				typeFromHandle = typeof(TimeSpan);
				goto IL_16F;
			case 11:
				typeFromHandle = typeof(string);
				rnBytesInField = -1;
				goto IL_16F;
			case 12:
			case 13:
				typeFromHandle = typeof(string);
				rnBytesInField = -1;
				goto IL_16F;
			case 14:
			case 16:
			case 17:
			case 18:
			case 19:
			case 20:
			case 21:
			case 22:
			case 23:
			case 24:
			case 25:
				break;
			default:
				if (crDataType != 255)
				{
				}
				break;
			}
			typeFromHandle = typeof(string);
			IL_16F:
			if (crDataType != 11 && crDataType != 9 && crDataType != 15 && crDataType != 8 && crDataType != 13 && crDataType != 12)
			{
				rnBytesInField = Marshal.SizeOf(typeFromHandle);
			}
			return typeFromHandle;
		}

		// Token: 0x060004BD RID: 1213 RVA: 0x00016B74 File Offset: 0x00015B74
		public static DataColumn EromFieldToDotNetDataColumn(ISCRField crField)
		{
			DataColumn dataColumn = new DataColumn();
			int maxLength = 0;
			dataColumn.ColumnName = crField.get_LongName(1024);
			Type type = ConvertDotNetToErom.EromFieldValueTypeToDotNetType(crField.Type, ref maxLength);
			dataColumn.DataType = type;
			if (type == typeof(string))
			{
				dataColumn.MaxLength = maxLength;
			}
			dataColumn.Caption = crField.Description;
			dataColumn.Expression = crField.HeadingText;
			return dataColumn;
		}

		// Token: 0x060004BE RID: 1214 RVA: 0x00016BF4 File Offset: 0x00015BF4
		public static AreaSectionKind EromAreaSectionKindEnumToDotNetAreaSectionKind(CrAreaSectionKindEnum eAreaSectionKind)
		{
			AreaSectionKind result;
			if (eAreaSectionKind == 255)
			{
				result = AreaSectionKind.WholeReport;
			}
			else
			{
				result = ReportSourceConverter.sm_DotNetAreaSectionKinds[eAreaSectionKind];
			}
			return result;
		}

		// Token: 0x060004BF RID: 1215 RVA: 0x00016C28 File Offset: 0x00015C28
		public static LinkJoinType EromTableJoinTypeEnumToDotNetLinkJoinType(CrTableJoinTypeEnum eTableJoinType)
		{
			return ReportSourceConverter.sm_DotNetLinkJoinTypes[eTableJoinType];
		}

		// Token: 0x060004C0 RID: 1216 RVA: 0x00016C44 File Offset: 0x00015C44
		public static FieldKind EromFieldKindEnumToDotNetFieldKind(CrFieldKindEnum eFieldKind)
		{
			return ReportSourceConverter.sm_DotNetFieldTypes[eFieldKind];
		}

		// Token: 0x060004C1 RID: 1217 RVA: 0x00016C60 File Offset: 0x00015C60
		public static FieldValueType EromFieldValueTypeEnumToDotNetFieldValueType(CrFieldValueTypeEnum eFieldValueType)
		{
			FieldValueType result;
			if (eFieldValueType == 255)
			{
				result = FieldValueType.UnknownField;
			}
			else
			{
				result = ReportSourceConverter.sm_DotNetFieldValueTypes[eFieldValueType];
			}
			return result;
		}

		// Token: 0x060004C2 RID: 1218 RVA: 0x00016C94 File Offset: 0x00015C94
		public static ParameterValueKind EromFieldValueTypeEnumToDotNetParameterValueKind(CrFieldValueTypeEnum eFieldValueType)
		{
			ParameterValueKind result;
			if (eFieldValueType == 255)
			{
				result = (ParameterValueKind)(-1);
			}
			else
			{
				result = ReportSourceConverter.sm_DotNetParameterValueTypes[eFieldValueType];
			}
			return result;
		}

		// Token: 0x060004C4 RID: 1220 RVA: 0x00016CC4 File Offset: 0x00015CC4
		// Note: this type is marked as 'beforefieldinit'.
		static ReportSourceConverter()
		{
			CrFieldKindEnum[] array = new CrFieldKindEnum[9];
			array[1] = 1;
			array[2] = 2;
			array[3] = 5;
			array[4] = 4;
			array[5] = 6;
			array[6] = 3;
			array[7] = 7;
			ReportSourceConverter.sm_EromFieldTypes = array;
			ReportSourceConverter.sm_EromFieldValueTypes = new CrFieldValueTypeEnum[]
			{
				default(CrFieldValueTypeEnum),
				1,
				2,
				3,
				4,
				5,
				6,
				7,
				8,
				9,
				10,
				11,
				12,
				13,
				14,
				15,
				255,
				255,
				255,
				255,
				20,
				21,
				22,
				23,
				24
			};
			ReportSourceConverter.sm_EromParameterValueTypes = new CrFieldValueTypeEnum[]
			{
				6,
				7,
				8,
				9,
				11,
				15,
				10
			};
			ReportSourceConverter.sm_DotNetDefaultValueDisplayTypes = new DefaultValueDisplayType[]
			{
				DefaultValueDisplayType.Description,
				DefaultValueDisplayType.DescriptionAndValue
			};
			ReportSourceConverter.sm_DotNetDefaultValueSortMethods = new DefaultValueSortMethod[]
			{
				DefaultValueSortMethod.BasedOnValue,
				DefaultValueSortMethod.BasedOnDescription
			};
			ReportSourceConverter.sm_DotNetDefaultValueSortOrders = new DefaultValueSortOrder[]
			{
				DefaultValueSortOrder.NoSort,
				DefaultValueSortOrder.AlphabeticalAscending,
				DefaultValueSortOrder.AlphabeticalDescending,
				DefaultValueSortOrder.NumericAscending,
				DefaultValueSortOrder.NumericDescending,
				DefaultValueSortOrder.DateTimeAscending,
				DefaultValueSortOrder.DateTimeDescending
			};
			ReportSourceConverter.sm_DotNetParamTypes = new ParameterType[]
			{
				ParameterType.ReportParameter,
				ParameterType.StoreProcedureParameter,
				ParameterType.QueryParameter,
				ParameterType.ConnectionParameter,
				ParameterType.MetaDataParameter
			};
			ReportSourceConverter.sm_DotNetValueRangeKinds = new DiscreteOrRangeKind[]
			{
				DiscreteOrRangeKind.RangeValue,
				DiscreteOrRangeKind.DiscreteValue,
				DiscreteOrRangeKind.DiscreteAndRangeValue
			};
			ReportSourceConverter.sm_DotNetRangeBoundTypes = new RangeBoundType[]
			{
				RangeBoundType.NoBound,
				RangeBoundType.BoundExclusive,
				RangeBoundType.BoundInclusive
			};
			ReportSourceConverter.sm_DotNetConnectionInfoTypes = new ConnectionInfoType[]
			{
				ConnectionInfoType.Unknown,
				ConnectionInfoType.SQL,
				ConnectionInfoType.Query,
				ConnectionInfoType.MetaData,
				ConnectionInfoType.DBFile,
				ConnectionInfoType.CRQE,
				ConnectionInfoType.OLAP
			};
			ReportSourceConverter.sm_DotNetAreaSectionKinds = new AreaSectionKind[]
			{
				AreaSectionKind.Invalid,
				AreaSectionKind.ReportHeader,
				AreaSectionKind.PageHeader,
				AreaSectionKind.GroupHeader,
				AreaSectionKind.Detail,
				AreaSectionKind.GroupFooter,
				AreaSectionKind.GroupFooter,
				AreaSectionKind.PageFooter,
				AreaSectionKind.ReportFooter
			};
			ReportSourceConverter.sm_DotNetLinkJoinTypes = new LinkJoinType[]
			{
				LinkJoinType.Equal,
				LinkJoinType.LeftOuter,
				LinkJoinType.RightOuter,
				LinkJoinType.Equal,
				LinkJoinType.GreaterThan,
				LinkJoinType.LessThan,
				LinkJoinType.GreaterOrEqual,
				LinkJoinType.LessOrEqual,
				LinkJoinType.NotEqual,
				LinkJoinType.Equal
			};
			ReportSourceConverter.sm_DotNetFieldTypes = new FieldKind[]
			{
				(FieldKind)(-1),
				FieldKind.DatabaseField,
				FieldKind.FormulaField,
				FieldKind.ParameterField,
				FieldKind.SpecialVarField,
				FieldKind.SummaryField,
				FieldKind.GroupNameField,
				FieldKind.RunningTotalField
			};
			ReportSourceConverter.sm_DotNetFieldValueTypes = new FieldValueType[]
			{
				FieldValueType.Int8sField,
				FieldValueType.Int8uField,
				FieldValueType.Int16sField,
				FieldValueType.Int16uField,
				FieldValueType.Int32sField,
				FieldValueType.Int32uField,
				FieldValueType.NumberField,
				FieldValueType.CurrencyField,
				FieldValueType.BooleanField,
				FieldValueType.DateField,
				FieldValueType.TimeField,
				FieldValueType.StringField,
				FieldValueType.TransientMemoField,
				FieldValueType.PersistentMemoField,
				FieldValueType.BlobField,
				FieldValueType.DateTimeField,
				FieldValueType.UnknownField,
				FieldValueType.UnknownField,
				FieldValueType.UnknownField,
				FieldValueType.UnknownField,
				FieldValueType.BitmapField,
				FieldValueType.IconField,
				FieldValueType.PictureField,
				FieldValueType.OleField,
				FieldValueType.ChartField,
				FieldValueType.SameAsInputField
			};
			ReportSourceConverter.sm_DotNetParameterValueTypes = new ParameterValueKind[]
			{
				ParameterValueKind.NumberParameter,
				ParameterValueKind.NumberParameter,
				ParameterValueKind.NumberParameter,
				ParameterValueKind.NumberParameter,
				ParameterValueKind.NumberParameter,
				ParameterValueKind.NumberParameter,
				ParameterValueKind.NumberParameter,
				ParameterValueKind.CurrencyParameter,
				ParameterValueKind.BooleanParameter,
				ParameterValueKind.DateParameter,
				ParameterValueKind.TimeParameter,
				ParameterValueKind.StringParameter,
				ParameterValueKind.StringParameter,
				ParameterValueKind.StringParameter,
				(ParameterValueKind)(-1),
				ParameterValueKind.DateTimeParameter,
				(ParameterValueKind)(-1),
				(ParameterValueKind)(-1),
				(ParameterValueKind)(-1),
				(ParameterValueKind)(-1),
				(ParameterValueKind)(-1),
				(ParameterValueKind)(-1),
				(ParameterValueKind)(-1),
				(ParameterValueKind)(-1),
				(ParameterValueKind)(-1),
				(ParameterValueKind)(-1)
			};
		}

		// Token: 0x040001A6 RID: 422
		private static int MAXBYTES_CRPE_STRING = 131070;

		// Token: 0x040001A7 RID: 423
		private static int MAXBYTES_GUID = 40 * Marshal.SizeOf(typeof(char));

		// Token: 0x040001A8 RID: 424
		private static int MAXBYTES_BOOL = 20 * Marshal.SizeOf(typeof(char));

		// Token: 0x040001A9 RID: 425
		protected static CrParameterDefaultValueDisplayTypeEnum[] sm_EromDefaultValueDisplayTypes = new CrParameterDefaultValueDisplayTypeEnum[]
		{
			default(CrParameterDefaultValueDisplayTypeEnum),
			1
		};

		// Token: 0x040001AA RID: 426
		protected static CrParameterSortMethodEnum[] sm_EromDefaultValueSortMethods = new CrParameterSortMethodEnum[]
		{
			default(CrParameterSortMethodEnum),
			1
		};

		// Token: 0x040001AB RID: 427
		protected static CrParameterSortOrderEnum[] sm_EromDefaultValueSortOrders = new CrParameterSortOrderEnum[]
		{
			default(CrParameterSortOrderEnum),
			1,
			2,
			3,
			4,
			3,
			4
		};

		// Token: 0x040001AC RID: 428
		protected static CrParameterFieldTypeEnum[] sm_EromParamTypes = new CrParameterFieldTypeEnum[]
		{
			default(CrParameterFieldTypeEnum),
			1,
			2,
			3,
			4
		};

		// Token: 0x040001AD RID: 429
		protected static CrParameterValueRangeKindEnum[] sm_EromValueRangeKinds = new CrParameterValueRangeKindEnum[]
		{
			1,
			default(CrParameterValueRangeKindEnum),
			2
		};

		// Token: 0x040001AE RID: 430
		protected static CrRangeValueBoundTypeEnum[] sm_EromRangeBoundTypes = new CrRangeValueBoundTypeEnum[]
		{
			default(CrRangeValueBoundTypeEnum),
			1,
			2
		};

		// Token: 0x040001AF RID: 431
		protected static CrReportExportFormatEnum[] sm_EromExportFormats = new CrReportExportFormatEnum[]
		{
			-1,
			default(CrReportExportFormatEnum),
			3,
			1,
			2,
			5,
			4,
			4,
			6,
			7
		};

		// Token: 0x040001B0 RID: 432
		protected static CrAreaSectionKindEnum[] sm_EromBaseAreaTypes = new CrAreaSectionKindEnum[]
		{
			default(CrAreaSectionKindEnum),
			1,
			2,
			3,
			4,
			5,
			default(CrAreaSectionKindEnum),
			7,
			8,
			255
		};

		// Token: 0x040001B1 RID: 433
		protected static CrConnectionInfoKindEnum[] sm_EromConnectionInfoTypes = new CrConnectionInfoKindEnum[]
		{
			1,
			1,
			2,
			3,
			4,
			5,
			6
		};

		// Token: 0x040001B2 RID: 434
		protected static CrTableJoinTypeEnum[] sm_EromTableJoinTypes = new CrTableJoinTypeEnum[]
		{
			default(CrTableJoinTypeEnum),
			default(CrTableJoinTypeEnum),
			default(CrTableJoinTypeEnum),
			default(CrTableJoinTypeEnum),
			default(CrTableJoinTypeEnum),
			1,
			2,
			default(CrTableJoinTypeEnum),
			4,
			5,
			6,
			7,
			8
		};

		// Token: 0x040001B3 RID: 435
		protected static CrFieldKindEnum[] sm_EromFieldTypes;

		// Token: 0x040001B4 RID: 436
		protected static CrFieldValueTypeEnum[] sm_EromFieldValueTypes;

		// Token: 0x040001B5 RID: 437
		protected static CrFieldValueTypeEnum[] sm_EromParameterValueTypes;

		// Token: 0x040001B6 RID: 438
		protected static DefaultValueDisplayType[] sm_DotNetDefaultValueDisplayTypes;

		// Token: 0x040001B7 RID: 439
		protected static DefaultValueSortMethod[] sm_DotNetDefaultValueSortMethods;

		// Token: 0x040001B8 RID: 440
		protected static DefaultValueSortOrder[] sm_DotNetDefaultValueSortOrders;

		// Token: 0x040001B9 RID: 441
		protected static ParameterType[] sm_DotNetParamTypes;

		// Token: 0x040001BA RID: 442
		protected static DiscreteOrRangeKind[] sm_DotNetValueRangeKinds;

		// Token: 0x040001BB RID: 443
		protected static RangeBoundType[] sm_DotNetRangeBoundTypes;

		// Token: 0x040001BC RID: 444
		protected static ConnectionInfoType[] sm_DotNetConnectionInfoTypes;

		// Token: 0x040001BD RID: 445
		protected static AreaSectionKind[] sm_DotNetAreaSectionKinds;

		// Token: 0x040001BE RID: 446
		protected static LinkJoinType[] sm_DotNetLinkJoinTypes;

		// Token: 0x040001BF RID: 447
		protected static FieldKind[] sm_DotNetFieldTypes;

		// Token: 0x040001C0 RID: 448
		protected static FieldValueType[] sm_DotNetFieldValueTypes;

		// Token: 0x040001C1 RID: 449
		protected static ParameterValueKind[] sm_DotNetParameterValueTypes;
	}
}
