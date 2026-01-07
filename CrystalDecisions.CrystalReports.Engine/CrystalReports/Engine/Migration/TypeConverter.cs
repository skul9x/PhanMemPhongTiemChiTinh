using System;
using System.Security.Permissions;
using System.Web;
using CrystalDecisions.ReportAppServer.DataDefModel;
using CrystalDecisions.ReportAppServer.ReportDefModel;

namespace CrystalDecisions.CrystalReports.Engine.Migration
{
	// Token: 0x0200007A RID: 122
	[AspNetHostingPermission(SecurityAction.InheritanceDemand)]
	[AspNetHostingPermission(SecurityAction.LinkDemand)]
	internal class TypeConverter
	{
		// Token: 0x060004CF RID: 1231 RVA: 0x000174B8 File Offset: 0x000164B8
		public static Type EROMFieldToDNETFieldDefinition(ISCRField field)
		{
			Type typeFromHandle;
			if (field is ISCRDBField)
			{
				typeFromHandle = typeof(DatabaseFieldDefinition);
			}
			else if (field is ISCRFormulaField)
			{
				typeFromHandle = typeof(FormulaFieldDefinition);
			}
			else if (field is ISCRParameterField)
			{
				typeFromHandle = typeof(ParameterFieldDefinition);
			}
			else if (field is ISCRRunningTotalField)
			{
				typeFromHandle = typeof(RunningTotalFieldDefinition);
			}
			else if (field is ISCRSummaryField)
			{
				typeFromHandle = typeof(SummaryFieldDefinition);
			}
			else
			{
				if (!(field is ISCRSpecialField))
				{
					throw new NotImplementedException();
				}
				typeFromHandle = typeof(SpecialVarFieldDefinition);
			}
			return typeFromHandle;
		}

		// Token: 0x060004D0 RID: 1232 RVA: 0x00017588 File Offset: 0x00016588
		public static Type EROMSortToDNETSortField(ISCRSort sort)
		{
			Type typeFromHandle;
			if (sort is ISCRTopNSort)
			{
				typeFromHandle = typeof(TopBottomNSortField);
			}
			else
			{
				typeFromHandle = typeof(SortField);
			}
			return typeFromHandle;
		}

		// Token: 0x060004D1 RID: 1233 RVA: 0x000175C4 File Offset: 0x000165C4
		public static Type EROMReportObjectToDNETReportObject(ISCRReportObject obj)
		{
			Type typeFromHandle;
			if (obj is ISCRFieldObject)
			{
				typeFromHandle = typeof(FieldObject);
			}
			else if (obj is ISCRFieldHeadingObject)
			{
				typeFromHandle = typeof(FieldHeadingObject);
			}
			else if (obj is ISCRTextObject)
			{
				typeFromHandle = typeof(TextObject);
			}
			else if (obj is ISCRBoxObject)
			{
				typeFromHandle = typeof(BoxObject);
			}
			else if (obj is ISCRLineObject)
			{
				typeFromHandle = typeof(LineObject);
			}
			else if (obj is ISCRChartObject)
			{
				typeFromHandle = typeof(ChartObject);
			}
			else if (obj is ISCRSubreportObject)
			{
				typeFromHandle = typeof(SubreportObject);
			}
			else if (obj is ISCRPictureObject)
			{
				typeFromHandle = typeof(PictureObject);
			}
			else if (obj is ISCRCrossTabObject)
			{
				typeFromHandle = typeof(CrossTabObject);
			}
			else if (obj is ISCROlapGridObject)
			{
				typeFromHandle = typeof(OlapGridObject);
			}
			else if (obj is ISCRMapObject)
			{
				typeFromHandle = typeof(MapObject);
			}
			else if (obj is ISCRBlobFieldObject)
			{
				typeFromHandle = typeof(BlobFieldObject);
			}
			else
			{
				switch (obj.Kind)
				{
				case 10:
					typeFromHandle = typeof(MapObject);
					break;
				case 11:
					typeFromHandle = typeof(OlapGridObject);
					break;
				default:
					throw new NotImplementedException();
				}
			}
			return typeFromHandle;
		}
	}
}
