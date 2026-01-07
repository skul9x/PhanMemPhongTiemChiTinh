using System;

namespace VNS.Libs
{
	// Token: 0x0200003A RID: 58
	public class FilterAssignStatff
	{
		// Token: 0x060001EF RID: 495 RVA: 0x00013D28 File Offset: 0x00011F28
		public static string FilterAssignDoctor()
		{
			return "Staff_ID=-1 or Staff_Type_Type_ID='DOCTOR'";
		}

		// Token: 0x060001F0 RID: 496 RVA: 0x00013D40 File Offset: 0x00011F40
		public static string FilterAssignNurse()
		{
			return "Staff_ID =-1 or Staff_Type_Type_ID='NURSE'";
		}
	}
}
