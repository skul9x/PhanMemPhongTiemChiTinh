using System;
using System.Data;
using VietBaIT.HISLink.DataAccessLayer;
using VMS.LIS.CommonLibrary;

namespace VMS.LIS.HISLink.Business.ExternalExam
{
	// Token: 0x02000059 RID: 89
	internal interface IDepartExamService
	{
		// Token: 0x06000354 RID: 852
		DataTable GetAllPatientBySearchPatient(long varPatient_ID, string strPatientCode, string strPatientName, byte Sex, DateTime FromDate, DateTime ToDate, short varObject_Type_ID, byte Hos_Patient, string strInsurance_no, int Special_Id);

		// Token: 0x06000355 RID: 853
		ActionResult InsertPatientExam(TPatientInfo objPatientInfo, TPatientExam objPatientExam, TPatientDept patientDept);

		// Token: 0x06000356 RID: 854
		ActionResult UpdatePatientExam(TPatientInfo objPatientInfo, TPatientExam objPatientExam, TPatientDept objPatientDept, short Department_ID);

		// Token: 0x06000357 RID: 855
		ActionResult AddNewPatientExam(TPatientInfo objPatientInfo, TPatientExam objPatientExam);

		// Token: 0x06000358 RID: 856
		void UpdatePatientInfo(TPatientInfo objPatientInfo);

		// Token: 0x06000359 RID: 857
		ActionResult DeleteRegExam(int Reg_Id);

		// Token: 0x0600035A RID: 858
		long InsertRegExam(long Patient_ID, string strPatientCode, decimal Money, string UserName, short RoomDept_ID, short Doctor_ID);

		// Token: 0x0600035B RID: 859
		ActionResult AddAssignInfo(TAssignInfo objAssignInfo, TAssignDetail[] objAssignDetails);

		// Token: 0x0600035C RID: 860
		ActionResult DeleteAssInfo(int Assgin_Id);

		// Token: 0x0600035D RID: 861
		ActionResult InsertStaffList(LStaff objStaffList);

		// Token: 0x0600035E RID: 862
		ActionResult DeleteStaffList(int Staff_ID);

		// Token: 0x0600035F RID: 863
		ActionResult UpdateStaffList(LStaff objStaffList);

		// Token: 0x06000360 RID: 864
		DataTable GetDataDepartment();

		// Token: 0x06000361 RID: 865
		DataTable GetMeasureUnit();

		// Token: 0x06000362 RID: 866
		ActionResult InsertSurgery(LSurgery objSurgery);
	}
}
