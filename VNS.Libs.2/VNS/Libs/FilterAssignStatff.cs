using System;

namespace VNS.Libs
{
	// Token: 0x0200006F RID: 111
	public class FilterAssignStatff
	{
		// Token: 0x060005FF RID: 1535 RVA: 0x0001FBB0 File Offset: 0x0001DDB0
		public static string FilterAssignDoctor()
		{
			return "Staff_ID=-1 or Staff_Type_Type_ID='DOCTOR'";
		}

		// Token: 0x06000600 RID: 1536 RVA: 0x0001FBC8 File Offset: 0x0001DDC8
		public static string FilterAssignNurse()
		{
			return "Staff_ID =-1 or Staff_Type_Type_ID='NURSE'";
		}
	}
}
