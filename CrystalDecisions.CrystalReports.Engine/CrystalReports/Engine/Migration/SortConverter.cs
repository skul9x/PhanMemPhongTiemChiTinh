using System;
using CrystalDecisions.ReportAppServer.DataDefModel;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.Engine.Migration
{
	// Token: 0x02000078 RID: 120
	internal class SortConverter
	{
		// Token: 0x060004C5 RID: 1221 RVA: 0x00017274 File Offset: 0x00016274
		public static SortDirection EROMSortDirectionToDNETSortDirection(CrSortDirectionEnum eSortDirection)
		{
			SortDirection sortDirection = SortConverter.sm_dnetSortDirections[eSortDirection];
			if (sortDirection < SortDirection.DescendingOrder)
			{
				throw new NotSupportedException();
			}
			return sortDirection;
		}

		// Token: 0x060004C6 RID: 1222 RVA: 0x000172A4 File Offset: 0x000162A4
		public static CrSortDirectionEnum DNETSortDirectionToEROMSortDirection(SortDirection eSortDirection)
		{
			return SortConverter.sm_eromSortDirections[(int)eSortDirection];
		}

		// Token: 0x040001C2 RID: 450
		private static CrSortDirectionEnum[] sm_eromSortDirections = new CrSortDirectionEnum[]
		{
			1,
			default(CrSortDirectionEnum),
			-1,
			-1,
			4,
			5
		};

		// Token: 0x040001C3 RID: 451
		private static SortDirection[] sm_dnetSortDirections = new SortDirection[]
		{
			SortDirection.AscendingOrder,
			SortDirection.DescendingOrder,
			(SortDirection)(-1),
			(SortDirection)(-1),
			SortDirection.TopNOrder,
			SortDirection.BottomNOrder,
			(SortDirection)(-1),
			(SortDirection)(-1)
		};
	}
}
