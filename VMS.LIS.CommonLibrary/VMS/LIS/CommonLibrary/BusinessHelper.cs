using System;
using System.Data;
using System.Globalization;
using System.Net;
using System.Net.Sockets;
using SubSonic;
using VietBaIT.HISLink.DataAccessLayer;

namespace VMS.LIS.CommonLibrary
{
	// Token: 0x02000003 RID: 3
	[Serializable]
	public class BusinessHelper
	{
		// Token: 0x06000005 RID: 5 RVA: 0x00002234 File Offset: 0x00000434
		public static string GeneratePatientCode()
		{
			string arg = BusinessHelper.GetUTCDate().Year.ToString(CultureInfo.InvariantCulture);
			return string.Format("{0}-{1}", arg, BusinessHelper.GenerateCode(BusinessHelper.PatientCodeIncrement() + 1));
		}

		// Token: 0x06000006 RID: 6 RVA: 0x0000227C File Offset: 0x0000047C
		public static string GetIp4Address()
		{
			if (string.IsNullOrEmpty(GlobalVariables.GetStrIpAddress))
			{
				string getStrIpAddress = string.Empty;
				foreach (IPAddress ipaddress in Dns.GetHostAddresses(Dns.GetHostName()))
				{
					if (ipaddress.AddressFamily == AddressFamily.InterNetwork)
					{
						getStrIpAddress = ipaddress.ToString();
						break;
					}
				}
				GlobalVariables.GetStrIpAddress = getStrIpAddress;
			}
			return GlobalVariables.GetStrIpAddress;
		}

		// Token: 0x06000007 RID: 7 RVA: 0x000022F8 File Offset: 0x000004F8
		public static string BottomCondition()
		{
			return string.Format("Hệ thống quản lý phòng xét nghiệp LIS, Phiếu in lúc : {0} tại địa chỉ : {1}  in bởi : {2}", BusinessHelper.GetSysDateTime(), BusinessHelper.GetIp4Address(), (!string.IsNullOrEmpty(GlobalVariables.GvSStaffName)) ? GlobalVariables.GvSStaffName : GlobalVariables.UserName);
		}

		// Token: 0x06000008 RID: 8 RVA: 0x0000233C File Offset: 0x0000053C
		public static string GenerateInt(SqlQuery q)
		{
			int num = q.ExecuteScalar<int>();
			return (num + 1).ToString();
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002360 File Offset: 0x00000560
		public static string GenerateIdentity()
		{
			string str = BusinessHelper.GetUTCDate().Year.ToString();
			return str + "-" + BusinessHelper.GetIdentity();
		}

		// Token: 0x0600000A RID: 10 RVA: 0x0000239C File Offset: 0x0000059C
		public static string GeneratePatientID()
		{
			long num = Convert.ToInt64(SPs.GeneratePatientID().ExecuteScalar());
			return (num + 1L).ToString();
		}

		// Token: 0x0600000B RID: 11 RVA: 0x000023CC File Offset: 0x000005CC
		public static string GetIdentity()
		{
			long num = Convert.ToInt64(SPs.GetIdentity().ExecuteScalar());
			return (num + 1L).ToString();
		}

		// Token: 0x0600000C RID: 12 RVA: 0x000023FC File Offset: 0x000005FC
		public static string NoOfDay()
		{
			return (BusinessHelper.CurrentNumberOfDay() + 1).ToString();
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00002434 File Offset: 0x00000634
		public static DateTime GetUTCDate()
		{
			DateTime? dateTime = null;
			DateTime result = default(DateTime);
			StoredProcedure sqlserverUTCDate = SPs.GetSQLServerUTCDate(dateTime);
			sqlserverUTCDate.Execute();
			sqlserverUTCDate.OutputValues.ForEach(delegate(object objOutput)
			{
				result = (DateTime)objOutput;
			});
			return result;
		}

		// Token: 0x0600000E RID: 14 RVA: 0x000024A4 File Offset: 0x000006A4
		public static string OutParamaterValue(StoredProcedure sp)
		{
			DateTime? dateTime = null;
			decimal result = 0m;
			sp.Execute();
			sp.OutputValues.ForEach(delegate(object objOutput)
			{
				result = (decimal)objOutput;
			});
			return result.ToString();
		}

		// Token: 0x0600000F RID: 15 RVA: 0x000024FC File Offset: 0x000006FC
		public static DateTime GetSysDateTime()
		{
			DataTable dataTable = new DataTable();
			DateTime result = default(DateTime);
			result = DateTime.Now;
			dataTable = SPs.GetSYSDateTime().GetDataSet().Tables[0];
			if (dataTable.Rows.Count > 0)
			{
				result = Convert.ToDateTime(dataTable.Rows[0]["sysDateTime"]);
			}
			return result;
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00002584 File Offset: 0x00000784
		public static DateTime GetSysVNDateTime()
		{
			DateTime? dateTime = null;
			DateTime result = default(DateTime);
			StoredProcedure vndateTime = SPs.GetVNDateTime(dateTime);
			vndateTime.Execute();
			vndateTime.OutputValues.ForEach(delegate(object objOutput)
			{
				result = (DateTime)objOutput;
			});
			return result;
		}

		// Token: 0x06000011 RID: 17 RVA: 0x000025DC File Offset: 0x000007DC
		public static bool IsObjectNeedPayment(int objectTypeID)
		{
			bool result = false;
			LObjectType lobjectType = new Select().From<LObjectType>().Where(LObjectType.Columns.ObjectTypeId).IsEqualTo(objectTypeID).ExecuteSingle<LObjectType>();
			if (lobjectType != null)
			{
			}
			return result;
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00002638 File Offset: 0x00000838
		public static int CurrentNumberOfDay()
		{
			int maxNumberOfDay = 0;
			StoredProcedure numberOfRecordsByDate = SPs.GetNumberOfRecordsByDate(null);
			numberOfRecordsByDate.Execute();
			numberOfRecordsByDate.OutputValues.ForEach(delegate(object objOutput)
			{
				maxNumberOfDay = (int)objOutput;
			});
			return maxNumberOfDay;
		}

		// Token: 0x06000013 RID: 19 RVA: 0x000026A4 File Offset: 0x000008A4
		public static int CurrentNumberOfYear()
		{
			int maxNumberOfDay = 0;
			StoredProcedure numberOfRecordsByYear = SPs.GetNumberOfRecordsByYear(null);
			numberOfRecordsByYear.Execute();
			numberOfRecordsByYear.OutputValues.ForEach(delegate(object objOutput)
			{
				maxNumberOfDay = (int)objOutput;
			});
			return maxNumberOfDay;
		}

		// Token: 0x06000014 RID: 20 RVA: 0x000026F8 File Offset: 0x000008F8
		private static int PatientCodeIncrement()
		{
			return Convert.ToInt32(BusinessHelper.NumberPatientCode());
		}

		// Token: 0x06000015 RID: 21 RVA: 0x0000272C File Offset: 0x0000092C
		public static string NumberPatientCode()
		{
			string text = "";
			string result = "";
			StoredProcedure patientCode = SPs.GetPatientCode(text);
			patientCode.Execute();
			patientCode.OutputValues.ForEach(delegate(object objOutput)
			{
				result = (string)objOutput;
			});
			return result.Substring(result.IndexOf("-") + 1, result.Length - (result.IndexOf("-") + 1));
		}

		// Token: 0x06000016 RID: 22 RVA: 0x000027D8 File Offset: 0x000009D8
		public static string ToTalPatientExam(string OutpatientcCode)
		{
			decimal? num = null;
			decimal result = 0m;
			StoredProcedure storedProcedure = SPs.ProcTotalNgoaiTru(OutpatientcCode, num);
			storedProcedure.Execute();
			storedProcedure.OutputValues.ForEach(delegate(object objOutput)
			{
				result = (decimal)objOutput;
			});
			return result.ToString();
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00002838 File Offset: 0x00000A38
		private static string GenerateCode(int increment)
		{
			string empty = string.Empty;
			string text = string.Empty;
			char[] array = increment.ToString().ToCharArray();
			for (int i = array.Length; i < 5; i++)
			{
				text += "0";
			}
			return string.Format("{0}{1}", text, increment);
		}

		// Token: 0x06000018 RID: 24 RVA: 0x0000289C File Offset: 0x00000A9C
		private static string Generate_Service_Code(int increment)
		{
			string empty = string.Empty;
			string text = string.Empty;
			char[] array = increment.ToString().ToCharArray();
			for (int i = array.Length; i < 4; i++)
			{
				text += "0";
			}
			return string.Format("{0}{1}", text, increment);
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00002900 File Offset: 0x00000B00
		public static string OutPut_ID(StoredProcedure sp)
		{
			return sp.OutputValues[0].ToString();
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00002924 File Offset: 0x00000B24
		public static string GetStaffName(int v_Staff_Id)
		{
			LStaff lstaff = ReadOnlyRecord<LStaff>.FetchByID(v_Staff_Id);
			string result;
			if (lstaff != null)
			{
				result = lstaff.StaffName;
			}
			else
			{
				result = "";
			}
			return result;
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00002954 File Offset: 0x00000B54
		public static string GetDepartmentName(int v_Department_Id)
		{
			LDepartment ldepartment = ReadOnlyRecord<LDepartment>.FetchByID(v_Department_Id);
			string result;
			if (ldepartment != null)
			{
				result = ldepartment.DepartmentName;
			}
			else
			{
				result = "";
			}
			return result;
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00002984 File Offset: 0x00000B84
		public static string GetServiceName(int Service_Id)
		{
			LService lservice = ReadOnlyRecord<LService>.FetchByID(Service_Id);
			string result;
			if (lservice != null)
			{
				result = lservice.ServiceName;
			}
			else
			{
				result = "";
			}
			return result;
		}

		// Token: 0x0600001D RID: 29 RVA: 0x000029B4 File Offset: 0x00000BB4
		public static string GetExtendExamDoctorAssign()
		{
			return "Staff_Type_Type_ID=1 or Staff_ID=-1";
		}

		// Token: 0x0600001E RID: 30 RVA: 0x000029CC File Offset: 0x00000BCC
		public static bool DiscorrectLinePatientExam(string vClinicCode)
		{
			DataTable dataTable = new DataTable();
			dataTable = SPs.DetmayGetClinicCode(vClinicCode).GetDataSet().Tables[0];
			bool result;
			if (dataTable.Rows.Count > 0)
			{
				SqlQuery sqlQuery = new SqlQuery().From(SysSystemParameter.Schema).Where(SysSystemParameter.Columns.SName).IsEqualTo("ACCOUNTCLINIC");
				if (sqlQuery.GetRecordCount() > 0)
				{
					SysSystemParameter sysSystemParameter = sqlQuery.ExecuteSingle<SysSystemParameter>();
					result = !sysSystemParameter.SValue.Equals(vClinicCode);
				}
				else
				{
					result = true;
				}
			}
			else
			{
				result = true;
			}
			return result;
		}
	}
}
