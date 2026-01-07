using System;
using System.Data;
using VietBaIT.HISLink.DataAccessLayer;

namespace VietBa.HISLink.Services
{
	// Token: 0x0200005A RID: 90
	public interface IExamService
	{
		// Token: 0x06000363 RID: 867
		DataSet getListDoctor();

		// Token: 0x06000364 RID: 868
		DataSet getListDiseaseType();

		// Token: 0x06000365 RID: 869
		DataSet getListDisease();

		// Token: 0x06000366 RID: 870
		bool updateDiag_Info(TDiagInfo objTDiagInfo);

		// Token: 0x06000367 RID: 871
		bool deleteDiag_Info(object intDiag);

		// Token: 0x06000368 RID: 872
		bool delExamAll(object ExamId, object[] DiagId);

		// Token: 0x06000369 RID: 873
		bool delExamAll(object ExamId);

		// Token: 0x0600036A RID: 874
		bool saveExamAll(TExamInfo objExamInfo, TExamFull objTExamFull, TExamDetail objTExamDetail, TExamOther objTExamOther, TDiagInfo[] objTDiagInfo, TAssignInfoCollection AssColl, TAssignDetailCollection AssDetailColl);

		// Token: 0x0600036B RID: 875
		bool saveExamAllPatientInfo(TExamInfo objExamInfo, TExamFull objTExamFull, TExamDetail objTExamDetail, TExamOther objTExamOther, TDiagInfo[] objTDiagInfo, DataTable AssColl, DataTable AssDetailColl, TPatientDept patientDept, DataTable exam, ref long Exam_ID);

		// Token: 0x0600036C RID: 876
		bool updateExamAllPatientInfo(TExamInfo objExamInfo, TExamFull objTExamFull, TExamDetail objTExamDetail, TExamOther objTExamOther, TDiagInfo[] ArrTDiagInfo, bool blnExamFull, bool blnExamDetail, bool blnExamOrther, bool blnDiagInfo, DataTable AssColl, DataTable AssDetailColl, TPatientDept objPatientDept, DataTable objRegExam);

		// Token: 0x0600036D RID: 877
		DataSet GetListPatientInDepts(DateTime FromDate, DateTime ToDate, int departId, int ObjectType_ID, int Sex, string Barcode, string PatientName);
	}
}
