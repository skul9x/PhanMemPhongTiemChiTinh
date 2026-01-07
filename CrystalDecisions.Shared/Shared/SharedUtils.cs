using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Configuration;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Web;
using CrystalDecisions.Shared.Interop;
using Microsoft.Win32;

namespace CrystalDecisions.Shared
{
	// Token: 0x02000154 RID: 340
	[CLSCompliant(true)]
	public class SharedUtils
	{
		// Token: 0x06000578 RID: 1400 RVA: 0x0001608C File Offset: 0x0001508C
		private static string GetPropertyFromCustomSection(string property)
		{
			if (SharedUtils.nvc == null)
			{
				SharedUtils.nvc = (NameValueCollection)ConfigurationManager.GetSection(SharedUtils.CUSTOM_SECTION);
				if (SharedUtils.nvc == null)
				{
					SharedUtils.nvc = new NameValueCollection();
				}
			}
			return SharedUtils.nvc[property];
		}

		// Token: 0x06000579 RID: 1401 RVA: 0x000160F0 File Offset: 0x000150F0
		private static bool GetBrowserLocaleFromConfigFile()
		{
			bool result = false;
			string propertyFromCustomSection = SharedUtils.GetPropertyFromCustomSection(SharedUtils.USEBROWSERLOCALEFLAG);
			if (propertyFromCustomSection != null && propertyFromCustomSection.Length > 0)
			{
				if (propertyFromCustomSection[0] == 't' || propertyFromCustomSection[0] == 'T')
				{
					result = true;
				}
			}
			return result;
		}

		// Token: 0x0600057A RID: 1402 RVA: 0x0001614A File Offset: 0x0001514A
		public static void ResetThreadStaticMembers()
		{
			SharedUtils.sm_RequestLcid = 0;
			SharedUtils.nvc = null;
			SharedUtils.useBrowserLocale = false;
			SharedUtils.userSetBrowserLocale = false;
		}

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x0600057B RID: 1403 RVA: 0x00016168 File Offset: 0x00015168
		// (set) Token: 0x0600057C RID: 1404 RVA: 0x00016190 File Offset: 0x00015190
		public static bool UseBrowserLocale
		{
			get
			{
				bool browserLocaleFromConfigFile;
				if (!SharedUtils.userSetBrowserLocale)
				{
					browserLocaleFromConfigFile = SharedUtils.GetBrowserLocaleFromConfigFile();
				}
				else
				{
					browserLocaleFromConfigFile = SharedUtils.useBrowserLocale;
				}
				return browserLocaleFromConfigFile;
			}
			set
			{
				SharedUtils.useBrowserLocale = value;
				SharedUtils.userSetBrowserLocale = true;
			}
		}

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x0600057D RID: 1405 RVA: 0x000161A0 File Offset: 0x000151A0
		// (set) Token: 0x0600057E RID: 1406 RVA: 0x000161B7 File Offset: 0x000151B7
		public static int RequestLcid
		{
			get
			{
				return SharedUtils.sm_RequestLcid;
			}
			set
			{
				SharedUtils.sm_RequestLcid = value;
			}
		}

		// Token: 0x0600057F RID: 1407 RVA: 0x000161C0 File Offset: 0x000151C0
		public static DateTime ObjectToDateTime(object obj)
		{
			DateTimeConverter dateTimeConverter = new DateTimeConverter();
			DateTime dateTime = default(DateTime);
			return (DateTime)dateTimeConverter.ConvertFrom(obj);
		}

		// Token: 0x06000580 RID: 1408 RVA: 0x000161F0 File Offset: 0x000151F0
		public static byte[] GetAnsiBytes(string str)
		{
			byte[] result;
			if (str == null)
			{
				result = new byte[0];
			}
			else
			{
				byte[] bytes = Encoding.Default.GetBytes(str);
				result = bytes;
			}
			return result;
		}

		// Token: 0x06000581 RID: 1409 RVA: 0x00016224 File Offset: 0x00015224
		public static string GetBooleanString(bool bValue)
		{
			string result;
			if (bValue)
			{
				result = SharedUtils.trueString;
			}
			else
			{
				if (bValue)
				{
					throw new FormatException();
				}
				result = SharedUtils.falseString;
			}
			return result;
		}

		// Token: 0x06000582 RID: 1410 RVA: 0x00016258 File Offset: 0x00015258
		public static bool GetBooleanValue(string str)
		{
			bool result;
			if (SharedUtils.IsTrueString(str))
			{
				result = true;
			}
			else
			{
				if (!SharedUtils.IsFalseString(str))
				{
					throw new FormatException();
				}
				result = false;
			}
			return result;
		}

		// Token: 0x06000583 RID: 1411 RVA: 0x00016290 File Offset: 0x00015290
		public static string GetTrueString()
		{
			return SharedUtils.trueString;
		}

		// Token: 0x06000584 RID: 1412 RVA: 0x000162A8 File Offset: 0x000152A8
		public static string GetFalseString()
		{
			return SharedUtils.falseString;
		}

		// Token: 0x06000585 RID: 1413 RVA: 0x000162C0 File Offset: 0x000152C0
		public static bool IsTrueString(string str)
		{
			return str != null && string.Compare(SharedUtils.trueString, str.Trim(), true) == 0;
		}

		// Token: 0x06000586 RID: 1414 RVA: 0x000162EC File Offset: 0x000152EC
		public static bool IsFalseString(string str)
		{
			return str != null && string.Compare(SharedUtils.falseString, str.Trim(), true) == 0;
		}

		// Token: 0x06000587 RID: 1415 RVA: 0x00016318 File Offset: 0x00015318
		public static object ConvertToDecimal(object value)
		{
			object result;
			if (value == null || value is DBNull)
			{
				result = null;
			}
			else
			{
				object obj = null;
				if (value is DateTime || value is string || value is bool || value is decimal || value is double)
				{
					obj = value;
				}
				else
				{
					try
					{
						obj = Convert.ToDecimal(value);
					}
					catch
					{
						throw new ArgumentException();
					}
				}
				result = obj;
			}
			return result;
		}

		// Token: 0x06000588 RID: 1416 RVA: 0x000163AC File Offset: 0x000153AC
		public static string ConvertIntArrayToString(int[] arrValue)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (arrValue != null && arrValue.Length > 0)
			{
				for (int i = 0; i < arrValue.Length - 1; i++)
				{
					stringBuilder.Append(arrValue[i]);
					stringBuilder.Append(SharedUtils.DASH_CHAR);
				}
				stringBuilder.Append(arrValue[arrValue.Length - 1]);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000589 RID: 1417 RVA: 0x0001641C File Offset: 0x0001541C
		public static Hashtable DeepCopyHashtable(Hashtable hashtable)
		{
			Hashtable result;
			if (hashtable == null)
			{
				result = null;
			}
			else
			{
				Hashtable hashtable2 = new Hashtable();
				IDictionaryEnumerator enumerator = hashtable.GetEnumerator();
				enumerator.Reset();
				while (enumerator.MoveNext())
				{
					DictionaryEntry entry = enumerator.Entry;
					object obj = entry.Value;
					if (obj is Hashtable)
					{
						obj = SharedUtils.DeepCopyHashtable((Hashtable)obj);
					}
					hashtable2.Add(entry.Key, obj);
				}
				result = hashtable2;
			}
			return result;
		}

		// Token: 0x0600058A RID: 1418 RVA: 0x000164A8 File Offset: 0x000154A8
		public static DbConnectionAttributes ConvertHashtableToDbConnectionAttributes(Hashtable hashtable)
		{
			DbConnectionAttributes result;
			if (hashtable == null)
			{
				result = null;
			}
			else
			{
				int count = hashtable.Count;
				DbConnectionAttributes dbConnectionAttributes = new DbConnectionAttributes();
				if (count <= 0)
				{
					result = dbConnectionAttributes;
				}
				else
				{
					dbConnectionAttributes.Collection.Capacity = count;
					IDictionaryEnumerator enumerator = hashtable.GetEnumerator();
					enumerator.Reset();
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Value;
						if (obj is Hashtable)
						{
							Hashtable hashtable2 = (Hashtable)obj;
							obj = SharedUtils.ConvertHashtableToDbConnectionAttributes(hashtable2);
						}
						NameValuePair2 value = new NameValuePair2(enumerator.Key, obj);
						dbConnectionAttributes.Collection.Add(value);
					}
					result = dbConnectionAttributes;
				}
			}
			return result;
		}

		// Token: 0x0600058B RID: 1419 RVA: 0x0001656C File Offset: 0x0001556C
		public static Hashtable ConvertDbConnectionAttributesToHashtable(DbConnectionAttributes dbAttributes)
		{
			Hashtable result;
			if (dbAttributes == null)
			{
				result = null;
			}
			else
			{
				NameValuePairs2 collection = dbAttributes.Collection;
				int count = collection.Count;
				Hashtable hashtable = new Hashtable(count);
				if (count <= 0)
				{
					result = hashtable;
				}
				else
				{
					for (int i = 0; i < count; i++)
					{
						NameValuePair2 nameValuePair = (NameValuePair2)collection[i];
						object obj = nameValuePair.Value;
						if (obj is DbConnectionAttributes)
						{
							DbConnectionAttributes dbAttributes2 = (DbConnectionAttributes)obj;
							obj = SharedUtils.ConvertDbConnectionAttributesToHashtable(dbAttributes2);
						}
						hashtable[nameValuePair.Name] = obj;
					}
					result = hashtable;
				}
			}
			return result;
		}

		// Token: 0x0600058C RID: 1420 RVA: 0x00016624 File Offset: 0x00015624
		public static string EncodeWebServiceText(string sOriginalText)
		{
			string result;
			if (sOriginalText == null)
			{
				result = null;
			}
			else
			{
				string text = sOriginalText.Replace(SharedUtils.CRLF, SharedUtils.CRLF_WSENCODED);
				result = text;
			}
			return result;
		}

		// Token: 0x0600058D RID: 1421 RVA: 0x00016658 File Offset: 0x00015658
		public static string DecodeWebServiceText(string sEncodedText)
		{
			string result;
			if (sEncodedText == null)
			{
				result = null;
			}
			else
			{
				string text = sEncodedText.Replace(SharedUtils.CRLF_WSENCODED, SharedUtils.CRLF);
				result = text;
			}
			return result;
		}

		// Token: 0x0600058E RID: 1422 RVA: 0x0001668C File Offset: 0x0001568C
		public static ReportPartIDs SetCurrentPartsFromPartName(string sDataContext, string sDrilldownPartName, string sReportUri)
		{
			ReportPartIDs reportPartIDs = new ReportPartIDs();
			string[] array = sDrilldownPartName.Split(SharedUtils.RPTPART_SEPARATOR);
			for (int i = 0; i < array.Length; i++)
			{
				reportPartIDs.Add(new ReportPartID
				{
					ObjectName = array[i],
					DataContext = sDataContext,
					ReportUri = sReportUri
				});
			}
			return reportPartIDs;
		}

		// Token: 0x0600058F RID: 1423 RVA: 0x000166F4 File Offset: 0x000156F4
		public static void GetPartNameFromCurrentParts(ReportPartIDs currentPartIDs, ref string rsDataContext, ref string rsPartName, ref string rsReportUri)
		{
			rsDataContext = null;
			rsPartName = null;
			rsReportUri = null;
			StringBuilder stringBuilder = new StringBuilder();
			if (currentPartIDs != null && currentPartIDs.Count > 0)
			{
				stringBuilder.Append(currentPartIDs[0].ObjectName);
				rsDataContext = currentPartIDs[0].DataContext;
				rsReportUri = currentPartIDs[0].ReportUri;
			}
			for (int i = 1; i < currentPartIDs.Count; i++)
			{
				stringBuilder.Append(SharedUtils.RPTPART_SEPARATOR);
				stringBuilder.Append(currentPartIDs[i].ObjectName);
			}
			rsPartName = stringBuilder.ToString();
		}

		// Token: 0x06000590 RID: 1424 RVA: 0x00016798 File Offset: 0x00015798
		public static void SetToDefaultDrilldownIfNeeded(ref ReportPartIDs rptPartIDs, string sCurObjectName, string sDataContext, string sDrilldownPartName)
		{
			if ((rptPartIDs.Count == 0 || string.Equals(sCurObjectName, rptPartIDs[0].ObjectName)) && sDrilldownPartName != null && sDrilldownPartName.Length > 0)
			{
				rptPartIDs = SharedUtils.SetCurrentPartsFromPartName(sDataContext, sDrilldownPartName, null);
			}
		}

		// Token: 0x06000591 RID: 1425 RVA: 0x000167EC File Offset: 0x000157EC
		public static object Encode(object value)
		{
			object result;
			if (value is string)
			{
				result = HttpUtility.UrlEncode((string)value, Encoding.UTF8);
			}
			else
			{
				result = value;
			}
			return result;
		}

		// Token: 0x06000592 RID: 1426 RVA: 0x00016824 File Offset: 0x00015824
		public static object Decode(object value)
		{
			object result;
			if (value is string)
			{
				result = HttpUtility.UrlDecode((string)value, Encoding.UTF8);
			}
			else
			{
				result = value;
			}
			return result;
		}

		// Token: 0x06000593 RID: 1427 RVA: 0x0001685C File Offset: 0x0001585C
		public static string ScriptStringEncode(string sValue)
		{
			string result;
			if (sValue == null)
			{
				result = null;
			}
			else
			{
				StringBuilder stringBuilder = new StringBuilder(sValue);
				stringBuilder.Replace(SharedUtils.APOSTROPHE, SharedUtils.APOSTROPHE_ENCODED);
				stringBuilder.Replace(SharedUtils.BACKSLASH, SharedUtils.BACKSLASH_ENCODED);
				stringBuilder.Replace(SharedUtils.PERCENTAGE, SharedUtils.PERCENTAGE_ENCODED);
				result = stringBuilder.ToString();
			}
			return result;
		}

		// Token: 0x06000594 RID: 1428 RVA: 0x000168C0 File Offset: 0x000158C0
		public static string ScriptStringDecode(string sValue)
		{
			string result;
			if (sValue == null)
			{
				result = null;
			}
			else
			{
				StringBuilder stringBuilder = new StringBuilder(sValue);
				stringBuilder.Replace(SharedUtils.PERCENTAGE_ENCODED, SharedUtils.PERCENTAGE);
				stringBuilder.Replace(SharedUtils.BACKSLASH_ENCODED, SharedUtils.BACKSLASH);
				stringBuilder.Replace(SharedUtils.APOSTROPHE_ENCODED, SharedUtils.APOSTROPHE);
				result = stringBuilder.ToString();
			}
			return result;
		}

		// Token: 0x06000595 RID: 1429 RVA: 0x00016924 File Offset: 0x00015924
		public static string UrlEncodeDictionary(IDictionary arguments)
		{
			StringBuilder stringBuilder = new StringBuilder();
			bool flag = true;
			foreach (object obj in arguments.Keys)
			{
				string text = (string)obj;
				if (!flag)
				{
					stringBuilder.Append('&');
				}
				else
				{
					flag = false;
				}
				stringBuilder.Append(HttpUtility.UrlEncode(text));
				string text2 = arguments[text] as string;
				if (text2 != null)
				{
					stringBuilder.Append('=');
					stringBuilder.Append(HttpUtility.UrlEncode(text2));
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000596 RID: 1430 RVA: 0x000169F4 File Offset: 0x000159F4
		public static Hashtable UrlDecodeDictionary(string encodedArguments)
		{
			Hashtable hashtable = new Hashtable();
			string[] array = encodedArguments.Split(new char[]
			{
				'&'
			});
			for (int i = 0; i < array.Length; i++)
			{
				int num = array[i].IndexOf('=');
				if (num != -1)
				{
					string key = HttpUtility.UrlDecode(array[i].Substring(0, num));
					string value = HttpUtility.UrlDecode(array[i].Substring(num + 1));
					hashtable[key] = value;
				}
				else
				{
					string key = HttpUtility.UrlDecode(array[i]);
					hashtable[key] = null;
				}
			}
			return hashtable;
		}

		// Token: 0x06000597 RID: 1431 RVA: 0x00016A9C File Offset: 0x00015A9C
		public static string MakeDataContextForChildParts(string sDataContext)
		{
			if (sDataContext != null && sDataContext.Length > 0)
			{
				if (sDataContext[0] == '/')
				{
					sDataContext += "/*";
				}
				else
				{
					sDataContext += "-*";
				}
			}
			return sDataContext;
		}

		// Token: 0x06000598 RID: 1432 RVA: 0x00016AFC File Offset: 0x00015AFC
		public static bool IsEnterpriseUri(string sUri)
		{
			return string.Compare(sUri, 0, SharedUtils.ENTERPRISE_SCHEME, 0, SharedUtils.ENTERPRISE_SCHEME.Length, true, CultureInfo.InvariantCulture) == 0 || string.Compare(sUri, 0, SharedUtils.ENTERPRISE_CUID, 0, SharedUtils.ENTERPRISE_CUID.Length, true, CultureInfo.InvariantCulture) == 0 || string.Compare(sUri, 0, SharedUtils.ENTERPRISE_RUID, 0, SharedUtils.ENTERPRISE_RUID.Length, true, CultureInfo.InvariantCulture) == 0;
		}

		// Token: 0x06000599 RID: 1433 RVA: 0x00016B94 File Offset: 0x00015B94
		public static bool IsRasUri(string sUri)
		{
			int num = string.Compare(sUri, 0, SharedUtils.RAS_SCHEME, 0, SharedUtils.RAS_SCHEME.Length, true, CultureInfo.InvariantCulture);
			return num == 0;
		}

		// Token: 0x0600059A RID: 1434 RVA: 0x00016BC8 File Offset: 0x00015BC8
		public static bool IsRasSdkUri(string sUri)
		{
			int num = string.Compare(sUri, 0, SharedUtils.RASSDK_SCHEME, 0, SharedUtils.RASSDK_SCHEME.Length, true, CultureInfo.InvariantCulture);
			return num == 0;
		}

		// Token: 0x0600059B RID: 1435 RVA: 0x00016BFC File Offset: 0x00015BFC
		public static string GetFullTypeName(Type type)
		{
			StringBuilder stringBuilder = new StringBuilder(type.FullName);
			stringBuilder.Append(',');
			stringBuilder.Append(type.Assembly.FullName);
			return stringBuilder.ToString();
		}

		// Token: 0x0600059C RID: 1436 RVA: 0x00016C3C File Offset: 0x00015C3C
		public static bool StringIsEmpty(string s)
		{
			return s == null || s.Length == 0;
		}

		// Token: 0x0600059D RID: 1437 RVA: 0x00016C60 File Offset: 0x00015C60
		[DummyPermission(SecurityAction.Demand)]
		public static void ReleaseComObject(object obj)
		{
			if (obj != null && Marshal.IsComObject(obj))
			{
				Marshal.ReleaseComObject(obj);
			}
		}

		// Token: 0x0600059E RID: 1438 RVA: 0x00016C8C File Offset: 0x00015C8C
		public static string StripOffQueryString(string sUri)
		{
			string text = sUri;
			int num = text.IndexOf('?');
			if (num >= 0)
			{
				text = text.Substring(0, num);
			}
			return text;
		}

		// Token: 0x0600059F RID: 1439 RVA: 0x00016CC0 File Offset: 0x00015CC0
		internal static string RemoveSpecialCharacters(string s)
		{
			string result;
			if (s == null)
			{
				result = string.Empty;
			}
			else
			{
				StringBuilder stringBuilder = new StringBuilder(s.Length);
				for (int i = 0; i < s.Length; i++)
				{
					if (char.IsLetterOrDigit(s, i))
					{
						stringBuilder.Append(s[i]);
					}
				}
				result = stringBuilder.ToString();
			}
			return result;
		}

		// Token: 0x060005A0 RID: 1440 RVA: 0x00016D30 File Offset: 0x00015D30
		private static int GetSupportedLCID(CultureInfo culture)
		{
			return culture.LCID;
		}

		// Token: 0x060005A1 RID: 1441 RVA: 0x00016D48 File Offset: 0x00015D48
		private static CultureInfo GetBrowserCulture()
		{
			HttpContext httpContext = HttpContext.Current;
			CultureInfo result;
			if (httpContext == null)
			{
				result = null;
			}
			else
			{
				HttpRequest request = httpContext.Request;
				if (request == null)
				{
					result = null;
				}
				else
				{
					string[] userLanguages = request.UserLanguages;
					if (userLanguages == null || userLanguages.Length <= 0)
					{
						result = null;
					}
					else
					{
						string text = userLanguages[0];
						text = text.Trim();
						if (text == "zh")
						{
							result = CultureInfo.CreateSpecificCulture("zh-CN");
						}
						else
						{
							try
							{
								result = CultureInfo.CreateSpecificCulture(text);
							}
							catch
							{
								result = null;
							}
						}
					}
				}
			}
			return result;
		}

		// Token: 0x060005A2 RID: 1442 RVA: 0x00016DFC File Offset: 0x00015DFC
		private static CultureInfo GetEffectiveCulture()
		{
			if (SharedUtils.UseBrowserLocale)
			{
				CultureInfo browserCulture = SharedUtils.GetBrowserCulture();
				if (browserCulture != null)
				{
					return browserCulture;
				}
			}
			return Thread.CurrentThread.CurrentCulture;
		}

		// Token: 0x060005A3 RID: 1443 RVA: 0x00016E3C File Offset: 0x00015E3C
		public static int GetContentLocale()
		{
			CultureInfo effectiveCulture = SharedUtils.GetEffectiveCulture();
			return SharedUtils.GetSupportedLCID(effectiveCulture);
		}

		// Token: 0x060005A4 RID: 1444 RVA: 0x00016E5C File Offset: 0x00015E5C
		public static CultureInfo GetClientCulture()
		{
			return SharedUtils.GetEffectiveCulture();
		}

		// Token: 0x060005A5 RID: 1445 RVA: 0x00016E78 File Offset: 0x00015E78
		public static CultureInfo GetClientCultureForDesign()
		{
			try
			{
				RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\Microsoft\\VisualStudio\\9.0\\General");
				if (registryKey != null)
				{
					object value = registryKey.GetValue("UILanguage");
					if (value != null)
					{
						int culture = (int)value;
						return new CultureInfo(culture);
					}
				}
			}
			catch (Exception)
			{
			}
			return SharedUtils.GetEffectiveCulture();
		}

		// Token: 0x060005A6 RID: 1446 RVA: 0x00016EF8 File Offset: 0x00015EF8
		public static void WriteToResponse(HttpResponse response, Stream inputStream, bool exclusive)
		{
			if (inputStream != null)
			{
				Stream outputStream = response.OutputStream;
				byte[] buffer = new byte[4096];
				int count;
				while ((count = inputStream.Read(buffer, 0, 4096)) > 0)
				{
					outputStream.Write(buffer, 0, count);
				}
				outputStream.Flush();
				if (exclusive)
				{
					response.End();
				}
			}
		}

		// Token: 0x060005A7 RID: 1447 RVA: 0x00016F64 File Offset: 0x00015F64
		public static void SetResponseContent(HttpResponse response, ExportFormatType format, bool asAttachment, string attachmentName)
		{
			string contentType = "text/html";
			string value = ".html";
			switch (format)
			{
			case ExportFormatType.CrystalReport:
				value = ".rpt";
				contentType = "application/x-rpt";
				break;
			case ExportFormatType.RichText:
				value = ".rtf";
				contentType = "application/rtf";
				break;
			case ExportFormatType.WordForWindows:
				value = ".doc";
				contentType = "application/msword";
				break;
			case ExportFormatType.Excel:
			case ExportFormatType.ExcelRecord:
				value = ".xls";
				contentType = "application/vnd.ms-excel";
				break;
			case ExportFormatType.PortableDocFormat:
				value = ".pdf";
				contentType = "application/pdf";
				break;
			}
			response.ContentType = contentType;
			StringBuilder stringBuilder = new StringBuilder();
			if (asAttachment)
			{
				stringBuilder.Append("attachment; filename=");
			}
			else
			{
				stringBuilder.Append("inline; filename=");
			}
			if (attachmentName == null || attachmentName.Length == 0)
			{
				stringBuilder.Append(SharedSys.GetString("ID_UntitleFilename"));
			}
			else
			{
				stringBuilder.Append(attachmentName);
			}
			stringBuilder.Append(value);
			response.AddHeader("content-disposition", stringBuilder.ToString());
		}

		// Token: 0x060005A8 RID: 1448 RVA: 0x00017071 File Offset: 0x00016071
		public static void SetResponseContent(HttpResponse response, ExportFormatType format)
		{
			SharedUtils.SetResponseContent(response, format, false, null);
		}

		// Token: 0x060005A9 RID: 1449 RVA: 0x00017080 File Offset: 0x00016080
		public static string MakeRasSdkIfNeeded(string sFilename)
		{
			string result = sFilename;
			if (!SharedUtils.IsUri(sFilename))
			{
				result = SharedUtils.RASSDK_SCHEME + sFilename;
			}
			return result;
		}

		// Token: 0x060005AA RID: 1450 RVA: 0x000170B0 File Offset: 0x000160B0
		public static bool IsUri(string sUri)
		{
			int num = sUri.IndexOf("://");
			return num > 0;
		}

		// Token: 0x060005AB RID: 1451 RVA: 0x000170D4 File Offset: 0x000160D4
		public static bool IsHighSurrogateChar(char c)
		{
			return c >= '\ud800' && c <= '\udbff';
		}

		// Token: 0x060005AC RID: 1452 RVA: 0x000170FC File Offset: 0x000160FC
		public static bool IsLowSurrogateChar(char c)
		{
			return c >= '\udc00' && c <= '\udfff';
		}

		// Token: 0x060005AD RID: 1453 RVA: 0x00017124 File Offset: 0x00016124
		public static int GetCodePointCount(string sValue)
		{
			int length = sValue.Length;
			int num = 0;
			for (int i = 0; i < length; i++)
			{
				if (SharedUtils.IsHighSurrogateChar(sValue[i]) && i + 1 < length && SharedUtils.IsLowSurrogateChar(sValue[i + 1]))
				{
					i++;
				}
				num++;
			}
			return num;
		}

		// Token: 0x060005AE RID: 1454 RVA: 0x00017190 File Offset: 0x00016190
		[DummyPermission(SecurityAction.Demand)]
		public static Font GetSystemStatusFont(SharedUtils.NonClientMetricsFontType fontType)
		{
			NativeMethodsWindows.NONCLIENTMETRICS nonclientmetrics = new NativeMethodsWindows.NONCLIENTMETRICS();
			Font result = null;
			int cb = Marshal.SizeOf(typeof(NativeMethodsWindows.NONCLIENTMETRICS));
			IntPtr intPtr = Marshal.AllocHGlobal(cb);
			Marshal.StructureToPtr(nonclientmetrics, intPtr, false);
			uint cbSize = (uint)nonclientmetrics.cbSize;
			SafeNativeMethods.SystemParametersInfo(41U, cbSize, intPtr, 0U);
			Marshal.PtrToStructure(intPtr, nonclientmetrics);
			NativeMethodsWindows.LOGFONT logfont = null;
			switch (fontType)
			{
			case SharedUtils.NonClientMetricsFontType.StatusFont:
				logfont = nonclientmetrics.lfStatusFont;
				break;
			case SharedUtils.NonClientMetricsFontType.MessageFont:
				logfont = nonclientmetrics.lfMessageFont;
				break;
			}
			if (logfont != null)
			{
				try
				{
					SecurityPermission securityPermission = new SecurityPermission(SecurityPermissionFlag.UnmanagedCode);
					securityPermission.Assert();
					result = Font.FromLogFont(logfont);
				}
				catch
				{
					result = null;
				}
				finally
				{
					CodeAccessPermission.RevertAll();
				}
			}
			return result;
		}

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x060005AF RID: 1455 RVA: 0x00017278 File Offset: 0x00016278
		public static string CrystalInstallPath
		{
			get
			{
				string name = "SOFTWARE\\Microsoft\\VisualStudio\\9.0\\Setup\\VS";
				RegistryKey localMachine = Registry.LocalMachine;
				RegistryKey registryKey = localMachine.OpenSubKey(name, false);
				string result;
				if (registryKey == null)
				{
					result = string.Empty;
				}
				else
				{
					object value = registryKey.GetValue("ProductDir");
					string text = value as string;
					if (text == null || text.Length == 0)
					{
						result = string.Empty;
					}
					else
					{
						result = Path.Combine(text, "Crystal Reports");
					}
				}
				return result;
			}
		}

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x060005B0 RID: 1456 RVA: 0x000172FC File Offset: 0x000162FC
		public static Type ScriptManagerType
		{
			get
			{
				Type result = null;
				try
				{
					Assembly assembly = Assembly.Load("System.Web.Extensions, Version=2.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35");
					result = assembly.GetType("System.Web.UI.ScriptManager");
				}
				catch (FileNotFoundException)
				{
				}
				return result;
			}
		}

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x060005B1 RID: 1457 RVA: 0x00017344 File Offset: 0x00016344
		public static Type UpdatePanelType
		{
			get
			{
				Type result = null;
				try
				{
					Assembly assembly = Assembly.Load("System.Web.Extensions, Version=2.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35");
					result = assembly.GetType("System.Web.UI.UpdatePanel");
				}
				catch (FileNotFoundException)
				{
				}
				return result;
			}
		}

		// Token: 0x060005B2 RID: 1458 RVA: 0x0001738C File Offset: 0x0001638C
		public static string GetScriptRunAtStartUp(string scriptFunctionName, bool inUpdatePanel)
		{
			string result;
			if (inUpdatePanel)
			{
				result = string.Format("\r\n            var prm = Sys.WebForms.PageRequestManager.getInstance();\r\n            prm.add_endRequest({0});", scriptFunctionName);
			}
			else
			{
				result = string.Format("{0}();", scriptFunctionName);
			}
			return result;
		}

		// Token: 0x04000E91 RID: 3729
		private const string WebExtensionsAssemblyName = "System.Web.Extensions, Version=2.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35";

		// Token: 0x04000E92 RID: 3730
		private const string SCRIPT_RUNNORMAL = "{0}();";

		// Token: 0x04000E93 RID: 3731
		private const string SCRIPT_RUNINUPDATEPANEL = "\r\n            var prm = Sys.WebForms.PageRequestManager.getInstance();\r\n            prm.add_endRequest({0});";

		// Token: 0x04000E94 RID: 3732
		private const int BufferSize = 4096;

		// Token: 0x04000E95 RID: 3733
		private const string VSLANG_REGKEY = "Software\\Microsoft\\VisualStudio\\9.0\\General";

		// Token: 0x04000E96 RID: 3734
		private const string VSLOCALE_REGKEY = "UILanguage";

		// Token: 0x04000E97 RID: 3735
		public const string CRYSTAL_VIRTUAL_DIR = "/CrystalReportWebFormViewer4";

		// Token: 0x04000E98 RID: 3736
		[ThreadStatic]
		private static int sm_RequestLcid = 0;

		// Token: 0x04000E99 RID: 3737
		public static readonly string CRLF = "\r\n";

		// Token: 0x04000E9A RID: 3738
		public static readonly string CRLF_WSENCODED = "%0A%0D";

		// Token: 0x04000E9B RID: 3739
		private static char[] RPTPART_SEPARATOR = new char[]
		{
			';'
		};

		// Token: 0x04000E9C RID: 3740
		public static readonly string APOSTROPHE = "'";

		// Token: 0x04000E9D RID: 3741
		public static readonly string APOSTROPHE_ENCODED = "%27";

		// Token: 0x04000E9E RID: 3742
		public static readonly string PERCENTAGE = "%";

		// Token: 0x04000E9F RID: 3743
		public static readonly string PERCENTAGE_ENCODED = "%25";

		// Token: 0x04000EA0 RID: 3744
		public static readonly string BACKSLASH = "\\";

		// Token: 0x04000EA1 RID: 3745
		public static readonly string BACKSLASH_ENCODED = "\\\\";

		// Token: 0x04000EA2 RID: 3746
		public static readonly string RAS_SCHEME = "ras://";

		// Token: 0x04000EA3 RID: 3747
		public static readonly string RASSDK_SCHEME = "rassdk://";

		// Token: 0x04000EA4 RID: 3748
		public static readonly string ENTERPRISE_SCHEME = "ceis://";

		// Token: 0x04000EA5 RID: 3749
		public static readonly string ENTERPRISE_CUID = "cecuid:///";

		// Token: 0x04000EA6 RID: 3750
		public static readonly string ENTERPRISE_RUID = "ceruid:///";

		// Token: 0x04000EA7 RID: 3751
		private static readonly string CUSTOM_SECTION = "businessObjects/crystalReports/crystalReportViewer";

		// Token: 0x04000EA8 RID: 3752
		private static readonly string USEBROWSERLOCALEFLAG = "UseBrowserLocale";

		// Token: 0x04000EA9 RID: 3753
		[ThreadStatic]
		private static bool useBrowserLocale = false;

		// Token: 0x04000EAA RID: 3754
		[ThreadStatic]
		private static bool userSetBrowserLocale = false;

		// Token: 0x04000EAB RID: 3755
		[ThreadStatic]
		private static NameValueCollection nvc = null;

		// Token: 0x04000EAC RID: 3756
		private static string trueString = SharedSys.GetString("IDS_TRUE_STRING");

		// Token: 0x04000EAD RID: 3757
		private static string falseString = SharedSys.GetString("IDS_FALSE_STRING");

		// Token: 0x04000EAE RID: 3758
		private static char DASH_CHAR = '-';

		// Token: 0x02000155 RID: 341
		public enum NonClientMetricsFontType
		{
			// Token: 0x04000EB0 RID: 3760
			StatusFont = 1,
			// Token: 0x04000EB1 RID: 3761
			MessageFont
		}
	}
}
