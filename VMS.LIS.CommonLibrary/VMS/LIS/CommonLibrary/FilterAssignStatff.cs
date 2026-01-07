using System;

namespace VMS.LIS.CommonLibrary
{
	// Token: 0x02000041 RID: 65
	public class FilterAssignStatff
	{
		// Token: 0x06000211 RID: 529 RVA: 0x000135F8 File Offset: 0x000117F8
		public static string FilterAssignDoctor()
		{
			return "Staff_ID=-1 or Staff_Type_Type_ID='DOCTOR'";
		}

		// Token: 0x06000212 RID: 530 RVA: 0x00013610 File Offset: 0x00011810
		public static string FilterAssignNurse()
		{
			return "Staff_ID =-1 or Staff_Type_Type_ID='NURSE'";
		}
	}
}
