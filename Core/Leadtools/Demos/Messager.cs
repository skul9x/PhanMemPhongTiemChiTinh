using System;
using System.Windows.Forms;

namespace Leadtools.Demos
{
	// Token: 0x0200000F RID: 15
	public static class Messager
	{
		// Token: 0x06000089 RID: 137 RVA: 0x00009F14 File Offset: 0x00008114
		static Messager()
		{
			if (DemosGlobalization.GetCurrentThreadLanguage() == GlobalizationLanguage.Japanese)
			{
				Messager._fileOpenErrorMessage = "Error opening file:";
				Messager._fileSaveErrorMessage = "Error saving file:";
			}
			else
			{
				Messager._fileOpenErrorMessage = "Error opening file:";
				Messager._fileSaveErrorMessage = "Error saving file:";
			}
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x0600008A RID: 138 RVA: 0x00009F60 File Offset: 0x00008160
		// (set) Token: 0x0600008B RID: 139 RVA: 0x00009F76 File Offset: 0x00008176
		public static string Caption { get; set; }

		// Token: 0x0600008C RID: 140 RVA: 0x00009F80 File Offset: 0x00008180
		public static void ShowError(IWin32Window owner, Exception ex)
		{
			string message = ex.Message;
			message = Messager.CheckIfSupportError(ex, false);
			Messager.Show(owner, message, MessageBoxIcon.Exclamation, MessageBoxButtons.OK);
		}

		// Token: 0x0600008D RID: 141 RVA: 0x00009FA8 File Offset: 0x000081A8
		public static void ShowError(IWin32Window owner, string message)
		{
			Messager.Show(owner, message, MessageBoxIcon.Exclamation, MessageBoxButtons.OK);
		}

		// Token: 0x0600008E RID: 142 RVA: 0x00009FB8 File Offset: 0x000081B8
		public static void ShowWarning(IWin32Window owner, Exception ex)
		{
			string message = ex.Message;
			message = Messager.CheckIfSupportError(ex, false);
			Messager.Show(owner, message, MessageBoxIcon.Exclamation, MessageBoxButtons.OK);
		}

		// Token: 0x0600008F RID: 143 RVA: 0x00009FE0 File Offset: 0x000081E0
		public static void ShowWarning(IWin32Window owner, string message)
		{
			Messager.Show(owner, message, MessageBoxIcon.Exclamation, MessageBoxButtons.OK);
		}

		// Token: 0x06000090 RID: 144 RVA: 0x00009FF0 File Offset: 0x000081F0
		public static DialogResult ShowQuestion(IWin32Window owner, string message, MessageBoxButtons buttons)
		{
			return Messager.Show(owner, message, MessageBoxIcon.Question, buttons);
		}

		// Token: 0x06000091 RID: 145 RVA: 0x0000A00C File Offset: 0x0000820C
		public static DialogResult ShowQuestion(IWin32Window owner, string message, MessageBoxIcon icon, MessageBoxButtons buttons)
		{
			return Messager.Show(owner, message, icon, buttons);
		}

		// Token: 0x06000092 RID: 146 RVA: 0x0000A027 File Offset: 0x00008227
		public static void ShowInformation(IWin32Window owner, string message)
		{
			Messager.Show(owner, message, MessageBoxIcon.Asterisk, MessageBoxButtons.OK);
		}

		// Token: 0x06000093 RID: 147 RVA: 0x0000A038 File Offset: 0x00008238
		public static void Show(IWin32Window owner, Exception ex, MessageBoxIcon icon)
		{
			string message = ex.Message;
			message = Messager.CheckIfSupportError(ex, false);
			Messager.Show(owner, message, icon, MessageBoxButtons.OK);
		}

		// Token: 0x06000094 RID: 148 RVA: 0x0000A060 File Offset: 0x00008260
		public static void ShowFileOpenError(IWin32Window owner, string fileName, Exception ex)
		{
			string text = ex.Message;
			text = Messager.CheckIfSupportError(ex, false);
			if (fileName != null && fileName != string.Empty)
			{
				if (ex != null)
				{
					Messager.Show(owner, string.Format("{0}{2}{1}{2}{2}{3}", new object[]
					{
						Messager._fileOpenErrorMessage,
						fileName,
						Environment.NewLine,
						text
					}), MessageBoxIcon.Exclamation, MessageBoxButtons.OK);
				}
				else
				{
					Messager.Show(owner, string.Format("{0}{1}", Messager._fileOpenErrorMessage, fileName), MessageBoxIcon.Exclamation, MessageBoxButtons.OK);
				}
			}
			else if (ex != null)
			{
				Messager.Show(owner, string.Format("{0}{1}{1}{2}", Messager._fileOpenErrorMessage, Environment.NewLine, text), MessageBoxIcon.Exclamation, MessageBoxButtons.OK);
			}
			else
			{
				Messager.Show(owner, Messager._fileOpenErrorMessage, MessageBoxIcon.Exclamation, MessageBoxButtons.OK);
			}
		}

		// Token: 0x06000095 RID: 149 RVA: 0x0000A12C File Offset: 0x0000832C
		public static void ShowFileSaveError(IWin32Window owner, string fileName, Exception ex)
		{
			string text = ex.Message;
			text = Messager.CheckIfSupportError(ex, false);
			if (fileName != null && fileName != string.Empty)
			{
				if (ex != null)
				{
					Messager.ShowError(owner, string.Format("{0}{2}{1}{2}{2}{3}", new object[]
					{
						Messager._fileSaveErrorMessage,
						fileName,
						Environment.NewLine,
						text
					}));
				}
				else
				{
					Messager.ShowError(owner, string.Format("{0}{1}", Messager._fileSaveErrorMessage, fileName));
				}
			}
			else if (ex != null)
			{
				Messager.ShowError(owner, string.Format("{0}{1}{1}{2}", Messager._fileSaveErrorMessage, Environment.NewLine, text));
			}
			else
			{
				Messager.ShowError(owner, Messager._fileSaveErrorMessage);
			}
		}

		// Token: 0x06000096 RID: 150 RVA: 0x0000A1EC File Offset: 0x000083EC
		public static string CheckIfSupportError(Exception ex, bool ignoreIfNotSupportError)
		{
			string text = ex.Message;
			string result;
			if (ignoreIfNotSupportError)
			{
				result = text;
			}
			else
			{
				RasterException ex2 = ex as RasterException;
				if (ex2 != null)
				{
					if (ex2.Code == RasterExceptionCode.FeatureNotSupported | ex2.Code == RasterExceptionCode.DicomNotEnabled | ex2.Code == RasterExceptionCode.DocumentNotEnabled | ex2.Code == RasterExceptionCode.MedicalNotEnabled | ex2.Code == RasterExceptionCode.ExtGrayNotEnabled | ex2.Code == RasterExceptionCode.ProNotEnabled | ex2.Code == RasterExceptionCode.LzwLocked | ex2.Code == RasterExceptionCode.JbigNotEnabled | ex2.Code == RasterExceptionCode.Jbig2Locked | ex2.Code == RasterExceptionCode.J2kLocked | ex2.Code == RasterExceptionCode.PdfNotEnabled | ex2.Code == RasterExceptionCode.CmwLocked | ex2.Code == RasterExceptionCode.AbcLocked | ex2.Code == RasterExceptionCode.MedicalNetNotEnabled | ex2.Code == RasterExceptionCode.NitfLocked | ex2.Code == RasterExceptionCode.JpipLocked | ex2.Code == RasterExceptionCode.FormsLocked | ex2.Code == RasterExceptionCode.DocumentWritersNotEnabled | ex2.Code == RasterExceptionCode.MediaWriterNotEnabled | ex2.Code == RasterExceptionCode.DocumentWritersPdfNotEnabled | ex2.Code == RasterExceptionCode.LeadPrinterNotEnabled | ex2.Code == RasterExceptionCode.LeadPrinterServerNotEnabled | ex2.Code == RasterExceptionCode.LeadPrinterNetworkNotEnabled | ex2.Code == RasterExceptionCode.AppStoreNotEnabled | ex2.Code == RasterExceptionCode.BasicNotEnabled | ex2.Code == RasterExceptionCode.NoServerLicense)
					{
						text = string.Format("Your runtime license does not include support for this functionality.\n* {0}\nPlease contact sales@leadtools.com to discuss options to include this feature set in your runtime license.", ex2.Message);
					}
				}
				result = text;
			}
			return result;
		}

		// Token: 0x06000097 RID: 151 RVA: 0x0000A3AC File Offset: 0x000085AC
		public static DialogResult Show(IWin32Window owner, string message, MessageBoxIcon icon, MessageBoxButtons buttons)
		{
			return MessageBox.Show(owner, message, Messager.Caption, buttons, icon);
		}

		// Token: 0x04000065 RID: 101
		private static readonly string _fileOpenErrorMessage;

		// Token: 0x04000066 RID: 102
		private static readonly string _fileSaveErrorMessage;
	}
}
