using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace CrystalDecisions.VSDesigner.Util
{
	// Token: 0x02000038 RID: 56
	internal class FileNameValidator
	{
		// Token: 0x06000256 RID: 598 RVA: 0x000142EC File Offset: 0x000132EC
		internal static bool Validate(string filepath, bool bDirectoryPathIncluded, bool bShowMessage)
		{
			bool result;
			if (string.IsNullOrEmpty(filepath))
			{
				result = false;
			}
			else if (bDirectoryPathIncluded)
			{
				bool flag = FileNameValidator.ValidateFileName(filepath, bShowMessage);
				if (!flag)
				{
					result = flag;
				}
				else
				{
					result = FileNameValidator.ValidateFilePath(filepath, bShowMessage);
				}
			}
			else
			{
				try
				{
					string directoryName = Path.GetDirectoryName(filepath);
					if (!string.IsNullOrEmpty(directoryName))
					{
						if (bShowMessage)
						{
							FileNameValidator.ShowInvalidFileNameMessage();
						}
						result = false;
					}
					else
					{
						result = FileNameValidator.ValidateFileName(filepath, bShowMessage);
					}
				}
				catch (ArgumentException)
				{
					FileNameValidator.ShowInvalidFileNameMessage();
					result = false;
				}
			}
			return result;
		}

		// Token: 0x06000257 RID: 599 RVA: 0x00014380 File Offset: 0x00013380
		private static bool ValidateFileName(string str, bool bShowMessage)
		{
			bool result;
			if (string.IsNullOrEmpty(str))
			{
				result = false;
			}
			else
			{
				try
				{
					bool flag = true;
					string text = Path.GetFileName(str);
					if (text.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
					{
						flag = false;
					}
					if (text.IndexOf(Path.DirectorySeparatorChar) != -1 || text.IndexOf(Path.AltDirectorySeparatorChar) != -1 || text.IndexOf("*") != -1 || text.IndexOf("&") != -1)
					{
						flag = false;
					}
					else
					{
						if (Path.HasExtension(text))
						{
							text = Path.GetFileNameWithoutExtension(text);
						}
						text = text.ToLower(CultureInfo.InvariantCulture);
						if (string.Compare(text, "con", true, CultureInfo.InvariantCulture) == 0 || string.Compare(text, "aux", true, CultureInfo.InvariantCulture) == 0 || string.Compare(text, "prn", true, CultureInfo.InvariantCulture) == 0)
						{
							flag = false;
						}
						else if (Regex.IsMatch(text, "^com\\d$"))
						{
							flag = false;
						}
						else if (Regex.IsMatch(text, "^lpt\\d$"))
						{
							flag = false;
						}
					}
					if (!flag && bShowMessage)
					{
						FileNameValidator.ShowInvalidFileNameMessage();
					}
					result = flag;
				}
				catch (ArgumentException)
				{
					if (bShowMessage)
					{
						FileNameValidator.ShowInvalidFileNameMessage();
					}
					result = false;
				}
			}
			return result;
		}

		// Token: 0x06000258 RID: 600 RVA: 0x000144F4 File Offset: 0x000134F4
		private static bool ValidateFilePath(string str, bool bShowMessage)
		{
			bool result;
			if (string.IsNullOrEmpty(str))
			{
				result = true;
			}
			else
			{
				try
				{
					bool flag = true;
					string directoryName = Path.GetDirectoryName(str);
					if (directoryName.IndexOfAny(Path.GetInvalidPathChars()) >= 0)
					{
						if (bShowMessage)
						{
							FileNameValidator.ShowInvalidPathMessage();
						}
						flag = false;
					}
					result = flag;
				}
				catch (ArgumentException)
				{
					if (bShowMessage)
					{
						FileNameValidator.ShowInvalidPathMessage();
					}
					result = false;
				}
			}
			return result;
		}

		// Token: 0x06000259 RID: 601 RVA: 0x00014570 File Offset: 0x00013570
		private static void ShowInvalidFileNameMessage()
		{
			char[] invalidFileNameChars = Path.GetInvalidFileNameChars();
			StringBuilder stringBuilder = new StringBuilder();
			foreach (char c in invalidFileNameChars)
			{
				if (c >= ' ')
				{
					stringBuilder.Append(c);
				}
			}
			stringBuilder.Append('&');
			MessageBox.Show(string.Format(VSShellSys.GetString("IDS_INVALIDREPORTFILENAME", new object[]
			{
				stringBuilder.ToString()
			}), new object[0]), VSShellSys.GetString("IDS_INVALIDREPORTFILENAME_TITLE"), MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}

		// Token: 0x0600025A RID: 602 RVA: 0x00014604 File Offset: 0x00013604
		private static void ShowInvalidPathMessage()
		{
			char[] invalidPathChars = Path.GetInvalidPathChars();
			StringBuilder stringBuilder = new StringBuilder();
			foreach (char c in invalidPathChars)
			{
				if (c >= ' ')
				{
					stringBuilder.Append(c);
				}
			}
			MessageBox.Show(string.Format(VSShellSys.GetString("IDS_INVALIDREPORTFILENAME", new object[]
			{
				stringBuilder.ToString()
			}), new object[0]), VSShellSys.GetString("IDS_INVALIDREPORTFILENAME_TITLE"), MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
	}
}
